using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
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
public class frmLaywaymgmt : Form, IGeneral
{
	private enum EnumGrdCustomDetails
	{
		CustomFieldID,
		LabelName,
		LabelGroup,
		Sort_Order,
		CustomFieldText
	}

	private enum EnumGridSearch
	{
		SaleId,
		ShopID,
		OrderDate,
		TryDate,
		DeliveryDate,
		CustomerName,
		CustomerAddress,
		CustomerContactNo,
		TotalAmount,
		RefType,
		status,
		TechnicalDetail,
		CreditCardIssuer,
		Cancel_Amount,
		Remarks
	}

	private enum EnumTabPages
	{
		pgCustomerAlter,
		pgCustomerSearch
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

	[AccessedThroughProperty("grdDetailEntry")]
	private GridEX _grdDetailEntry;

	[AccessedThroughProperty("TabOrderSearch")]
	private TabControl _TabOrderSearch;

	[AccessedThroughProperty("TabPgNewOrderAlteration")]
	private TabPage _TabPgNewOrderAlteration;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("rdbCancel")]
	private RadioButton _rdbCancel;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("rdbTimeBarred")]
	private RadioButton _rdbTimeBarred;

	[AccessedThroughProperty("rdbDelivered")]
	private RadioButton _rdbDelivered;

	[AccessedThroughProperty("rdbOpen")]
	private RadioButton _rdbOpen;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("dtpClosingDate")]
	private DateTimePicker _dtpClosingDate;

	[AccessedThroughProperty("chkPrintInvoice")]
	private CheckBox _chkPrintInvoice;

	[AccessedThroughProperty("grpClosing")]
	private GroupBox _grpClosing;

	[AccessedThroughProperty("txtAdjustment")]
	private TextBox _txtAdjustment;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtPayment")]
	private TextBox _txtPayment;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtBalance")]
	private TextBox _txtBalance;

	[AccessedThroughProperty("lblBalance")]
	private Label _lblBalance;

	[AccessedThroughProperty("txtPaid")]
	private TextBox _txtPaid;

	[AccessedThroughProperty("txtTotal")]
	private TextBox _txtTotal;

	[AccessedThroughProperty("lblClosingTotal")]
	private Label _lblClosingTotal;

	[AccessedThroughProperty("lblClosingAdvance")]
	private Label _lblClosingAdvance;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("txtCustomer")]
	private TextBox _txtCustomer;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("lblDeliveryDate")]
	private Label _lblDeliveryDate;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("dtpDeliveryDate")]
	private DateTimePicker _dtpDeliveryDate;

	[AccessedThroughProperty("lblOrderDate")]
	private Label _lblOrderDate;

	[AccessedThroughProperty("dtpTryDate")]
	private DateTimePicker _dtpTryDate;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("lblTryDate")]
	private Label _lblTryDate;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("dtpOrderDate")]
	private DateTimePicker _dtpOrderDate;

	[AccessedThroughProperty("grpAlteration")]
	private GroupBox _grpAlteration;

	[AccessedThroughProperty("optLayway")]
	private RadioButton _optLayway;

	[AccessedThroughProperty("optAdvanceOrder")]
	private RadioButton _optAdvanceOrder;

	[AccessedThroughProperty("lblNewOrder")]
	private Label _lblNewOrder;

	[AccessedThroughProperty("lblAlteration")]
	private Label _lblAlteration;

	[AccessedThroughProperty("lblCustomer")]
	private Label _lblCustomer;

	[AccessedThroughProperty("txtPhone")]
	private TextBox _txtPhone;

	[AccessedThroughProperty("lblPhone")]
	private Label _lblPhone;

	[AccessedThroughProperty("grpTechDtl")]
	private GroupBox _grpTechDtl;

	[AccessedThroughProperty("lnkCustomDetails")]
	private LinkLabel _lnkCustomDetails;

	[AccessedThroughProperty("grdCustomDetails")]
	private GridEX _grdCustomDetails;

	[AccessedThroughProperty("txtDescription")]
	private TextBox _txtDescription;

	[AccessedThroughProperty("grpClosingPaymentMode")]
	private GroupBox _grpClosingPaymentMode;

	[AccessedThroughProperty("optCredit")]
	private RadioButton _optCredit;

	[AccessedThroughProperty("optCashAndCredit")]
	private RadioButton _optCashAndCredit;

	[AccessedThroughProperty("optCreditCard")]
	private RadioButton _optCreditCard;

	[AccessedThroughProperty("optCash")]
	private RadioButton _optCash;

	[AccessedThroughProperty("ddlCreditCard")]
	private ComboBox _ddlCreditCard;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtCancelAmount")]
	private TextBox _txtCancelAmount;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("chkShowOpenOrder")]
	private CheckBox _chkShowOpenOrder;

	[AccessedThroughProperty("txtSearchCustomer")]
	private TextBox _txtSearchCustomer;

	[AccessedThroughProperty("txtSearchPhone")]
	private TextBox _txtSearchPhone;

	[AccessedThroughProperty("grpOrderStatus")]
	private GroupBox _grpOrderStatus;

	[AccessedThroughProperty("ddlSearchStatus")]
	private ComboBox _ddlSearchStatus;

	[AccessedThroughProperty("grpRefRange")]
	private GroupBox _grpRefRange;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtRange2")]
	private TextBox _txtRange2;

	[AccessedThroughProperty("txtRange1")]
	private TextBox _txtRange1;

	[AccessedThroughProperty("grpOrderType")]
	private GroupBox _grpOrderType;

	[AccessedThroughProperty("optSearchLayway")]
	private RadioButton _optSearchLayway;

	[AccessedThroughProperty("optSearchNewOrder")]
	private RadioButton _optSearchNewOrder;

	[AccessedThroughProperty("grpDO")]
	private GroupBox _grpDO;

	[AccessedThroughProperty("optAllDO")]
	private RadioButton _optAllDO;

	[AccessedThroughProperty("optUnDelivered")]
	private RadioButton _optUnDelivered;

	[AccessedThroughProperty("optDelivered")]
	private RadioButton _optDelivered;

	[AccessedThroughProperty("grpSearchDates")]
	private GroupBox _grpSearchDates;

	[AccessedThroughProperty("optSearchAllDates")]
	private RadioButton _optSearchAllDates;

	[AccessedThroughProperty("optTryDates")]
	private RadioButton _optTryDates;

	[AccessedThroughProperty("optSearchOrderDates")]
	private RadioButton _optSearchOrderDates;

	[AccessedThroughProperty("optDeliveryDates")]
	private RadioButton _optDeliveryDates;

	[AccessedThroughProperty("dtpSearchStartDate")]
	private DateTimePicker _dtpSearchStartDate;

	[AccessedThroughProperty("dtpSearchEndDate")]
	private DateTimePicker _dtpSearchEndDate;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("btnReset")]
	private Button _btnReset;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnUpdateTechnicalDetails")]
	private Button _btnUpdateTechnicalDetails;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("rdbCompleted")]
	private RadioButton _rdbCompleted;

	[AccessedThroughProperty("optMultiPaym")]
	private RadioButton _optMultiPaym;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnPaymDetails")]
	private Button _btnPaymDetails;

	[AccessedThroughProperty("txtPaymentComments")]
	private TextBox _txtPaymentComments;

	[AccessedThroughProperty("lblPaymentcomment")]
	private Label _lblPaymentcomment;

	[AccessedThroughProperty("btnClearTechnicalDetail")]
	private Button _btnClearTechnicalDetail;

	[AccessedThroughProperty("btnLoadPreviousTechincalDetail")]
	private Button _btnLoadPreviousTechincalDetail;

	public DataTable dtTenderPaymentDetails;

	public bool isMultiPaymentSaveClick;

	public double tendorCashAmt;

	public double tendorCreditAmt;

	public bool AllowOrderDeliveryWOPayment;

	private int intShopID;

	private int mintPkId;

	private NameValueCollection mobjControlList;

	private int ByPassUserId;

	private DialogResult Validationresult;

	public object IsUpdateMode;

	public CustomerAlteration mobjModel;

	private object MemberId;

	private int _intPKID;

	private double _Adjustment;

	internal virtual GridEX grdDetailEntry
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDetailEntry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDetailEntry = value;
		}
	}

	internal virtual TabControl TabOrderSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabOrderSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabOrderSearch = value;
		}
	}

	internal virtual TabPage TabPgNewOrderAlteration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgNewOrderAlteration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPgNewOrderAlteration_Click;
			if (_TabPgNewOrderAlteration != null)
			{
				_TabPgNewOrderAlteration.Click -= value2;
			}
			_TabPgNewOrderAlteration = value;
			if (_TabPgNewOrderAlteration != null)
			{
				_TabPgNewOrderAlteration.Click += value2;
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
			EventHandler value2 = btnExit_Click;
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
			EventHandler value2 = btnExit_Click;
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

	internal virtual RadioButton rdbCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbCancel_CheckedChanged;
			if (_rdbCancel != null)
			{
				_rdbCancel.CheckedChanged -= value2;
			}
			_rdbCancel = value;
			if (_rdbCancel != null)
			{
				_rdbCancel.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox2 = value;
		}
	}

	internal virtual RadioButton rdbTimeBarred
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbTimeBarred;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbTimeBarred_CheckedChanged;
			if (_rdbTimeBarred != null)
			{
				_rdbTimeBarred.CheckedChanged -= value2;
			}
			_rdbTimeBarred = value;
			if (_rdbTimeBarred != null)
			{
				_rdbTimeBarred.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdbDelivered
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbDelivered;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbDelivered_CheckedChanged;
			if (_rdbDelivered != null)
			{
				_rdbDelivered.CheckedChanged -= value2;
			}
			_rdbDelivered = value;
			if (_rdbDelivered != null)
			{
				_rdbDelivered.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdbOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbOpen_CheckedChanged;
			if (_rdbOpen != null)
			{
				_rdbOpen.CheckedChanged -= value2;
			}
			_rdbOpen = value;
			if (_rdbOpen != null)
			{
				_rdbOpen.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarks = value;
		}
	}

	internal virtual DateTimePicker dtpClosingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClosingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpClosingDate = value;
		}
	}

	internal virtual CheckBox chkPrintInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintInvoice = value;
		}
	}

	internal virtual GroupBox grpClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpClosing = value;
		}
	}

	internal virtual TextBox txtAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAdjustment = value;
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

	internal virtual TextBox txtPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtPayment_Leave;
			KeyPressEventHandler value3 = txtPayment_KeyPress;
			EventHandler value4 = txtPayment_TextChanged;
			if (_txtPayment != null)
			{
				_txtPayment.Leave -= value2;
				_txtPayment.KeyPress -= value3;
				_txtPayment.TextChanged -= value4;
			}
			_txtPayment = value;
			if (_txtPayment != null)
			{
				_txtPayment.Leave += value2;
				_txtPayment.KeyPress += value3;
				_txtPayment.TextChanged += value4;
			}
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

	internal virtual TextBox txtBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBalance = value;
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

	internal virtual TextBox txtPaid
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPaid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPaid = value;
		}
	}

	internal virtual TextBox txtTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTotal = value;
		}
	}

	internal virtual Label lblClosingTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingTotal = value;
		}
	}

	internal virtual Label lblClosingAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingAdvance = value;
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

	internal virtual TextBox txtCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomer = value;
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

	internal virtual Label lblOrderDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOrderDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOrderDate = value;
		}
	}

	internal virtual DateTimePicker dtpTryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTryDate = value;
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

	internal virtual Label lblTryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTryDate = value;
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

	internal virtual DateTimePicker dtpOrderDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpOrderDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpOrderDate = value;
		}
	}

	internal virtual GroupBox grpAlteration
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAlteration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAlteration = value;
		}
	}

	internal virtual RadioButton optLayway
	{
		[DebuggerNonUserCode]
		get
		{
			return _optLayway;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optLayway_CheckedChanged;
			if (_optLayway != null)
			{
				_optLayway.CheckedChanged -= value2;
			}
			_optLayway = value;
			if (_optLayway != null)
			{
				_optLayway.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAdvanceOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAdvanceOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAdvanceOrder = value;
		}
	}

	internal virtual Label lblNewOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNewOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNewOrder = value;
		}
	}

	internal virtual Label lblAlteration
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAlteration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAlteration = value;
		}
	}

	internal virtual Label lblCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomer = value;
		}
	}

	internal virtual TextBox txtPhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPhone_KeyPress;
			if (_txtPhone != null)
			{
				_txtPhone.KeyPress -= value2;
			}
			_txtPhone = value;
			if (_txtPhone != null)
			{
				_txtPhone.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblPhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhone = value;
		}
	}

	internal virtual GroupBox grpTechDtl
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTechDtl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTechDtl = value;
		}
	}

	internal virtual LinkLabel lnkCustomDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkCustomDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkCustomDetails_LinkClicked;
			if (_lnkCustomDetails != null)
			{
				_lnkCustomDetails.LinkClicked -= value2;
			}
			_lnkCustomDetails = value;
			if (_lnkCustomDetails != null)
			{
				_lnkCustomDetails.LinkClicked += value2;
			}
		}
	}

	internal virtual GridEX grdCustomDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCustomDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdCustomDetails_UpdatingCell;
			if (_grdCustomDetails != null)
			{
				_grdCustomDetails.UpdatingCell -= value2;
			}
			_grdCustomDetails = value;
			if (_grdCustomDetails != null)
			{
				_grdCustomDetails.UpdatingCell += value2;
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

	internal virtual GroupBox grpClosingPaymentMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpClosingPaymentMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpClosingPaymentMode = value;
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
			EventHandler value2 = optCredit_CheckedChanged;
			if (_optCredit != null)
			{
				_optCredit.CheckedChanged -= value2;
			}
			_optCredit = value;
			if (_optCredit != null)
			{
				_optCredit.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optCashAndCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCashAndCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optCredit_CheckedChanged;
			if (_optCashAndCredit != null)
			{
				_optCashAndCredit.CheckedChanged -= value2;
			}
			_optCashAndCredit = value;
			if (_optCashAndCredit != null)
			{
				_optCashAndCredit.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optCredit_CheckedChanged;
			if (_optCreditCard != null)
			{
				_optCreditCard.CheckedChanged -= value2;
			}
			_optCreditCard = value;
			if (_optCreditCard != null)
			{
				_optCreditCard.CheckedChanged += value2;
			}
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
			EventHandler value2 = optCredit_CheckedChanged;
			if (_optCash != null)
			{
				_optCash.CheckedChanged -= value2;
			}
			_optCash = value;
			if (_optCash != null)
			{
				_optCash.CheckedChanged += value2;
			}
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

	internal virtual TextBox txtCancelAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCancelAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtCancelAmount_KeyPress;
			EventHandler value3 = txtCancelAmount_TextChanged;
			if (_txtCancelAmount != null)
			{
				_txtCancelAmount.KeyPress -= value2;
				_txtCancelAmount.TextChanged -= value3;
			}
			_txtCancelAmount = value;
			if (_txtCancelAmount != null)
			{
				_txtCancelAmount.KeyPress += value2;
				_txtCancelAmount.TextChanged += value3;
			}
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

	internal virtual CheckBox chkShowOpenOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowOpenOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowOpenOrder = value;
		}
	}

	internal virtual TextBox txtSearchCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchCustomer = value;
		}
	}

	internal virtual TextBox txtSearchPhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchPhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchPhone = value;
		}
	}

	internal virtual GroupBox grpOrderStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOrderStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOrderStatus = value;
		}
	}

	internal virtual ComboBox ddlSearchStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSearchStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlSearchStatus = value;
		}
	}

	internal virtual GroupBox grpRefRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpRefRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpRefRange = value;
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

	internal virtual TextBox txtRange2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRange2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRange2 = value;
		}
	}

	internal virtual TextBox txtRange1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRange1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRange1 = value;
		}
	}

	internal virtual GroupBox grpOrderType
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpOrderType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpOrderType = value;
		}
	}

	internal virtual RadioButton optSearchLayway
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchLayway;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSearchLayway = value;
		}
	}

	internal virtual RadioButton optSearchNewOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchNewOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSearchNewOrder = value;
		}
	}

	internal virtual GroupBox grpDO
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDO = value;
		}
	}

	internal virtual RadioButton optAllDO
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllDO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAllDO = value;
		}
	}

	internal virtual RadioButton optUnDelivered
	{
		[DebuggerNonUserCode]
		get
		{
			return _optUnDelivered;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optUnDelivered = value;
		}
	}

	internal virtual RadioButton optDelivered
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDelivered;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDelivered = value;
		}
	}

	internal virtual GroupBox grpSearchDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchDates = value;
		}
	}

	internal virtual RadioButton optSearchAllDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchAllDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSearchAllDates = value;
		}
	}

	internal virtual RadioButton optTryDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _optTryDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optTryDates = value;
		}
	}

	internal virtual RadioButton optSearchOrderDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchOrderDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSearchOrderDates = value;
		}
	}

	internal virtual RadioButton optDeliveryDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDeliveryDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDeliveryDates = value;
		}
	}

	internal virtual DateTimePicker dtpSearchStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchStartDate = value;
		}
	}

	internal virtual DateTimePicker dtpSearchEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchEndDate = value;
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

	internal virtual Button btnReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReset_Click;
			if (_btnReset != null)
			{
				_btnReset.Click -= value2;
			}
			_btnReset = value;
			if (_btnReset != null)
			{
				_btnReset.Click += value2;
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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
			}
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
			EventHandler value2 = btnExit_Click;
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

	internal virtual Button btnUpdateTechnicalDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateTechnicalDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateTechnicalDetails_Click;
			if (_btnUpdateTechnicalDetails != null)
			{
				_btnUpdateTechnicalDetails.Click -= value2;
			}
			_btnUpdateTechnicalDetails = value;
			if (_btnUpdateTechnicalDetails != null)
			{
				_btnUpdateTechnicalDetails.Click += value2;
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

	internal virtual RadioButton rdbCompleted
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbCompleted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbCompleted_CheckedChanged;
			if (_rdbCompleted != null)
			{
				_rdbCompleted.CheckedChanged -= value2;
			}
			_rdbCompleted = value;
			if (_rdbCompleted != null)
			{
				_rdbCompleted.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optMultiPaym
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMultiPaym;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optMultiPaym_CheckedChanged;
			if (_optMultiPaym != null)
			{
				_optMultiPaym.CheckedChanged -= value2;
			}
			_optMultiPaym = value;
			if (_optMultiPaym != null)
			{
				_optMultiPaym.CheckedChanged += value2;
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

	internal virtual TextBox txtPaymentComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPaymentComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPaymentComments = value;
		}
	}

	internal virtual Label lblPaymentcomment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPaymentcomment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPaymentcomment = value;
		}
	}

	internal virtual Button btnClearTechnicalDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearTechnicalDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnClearTechnicalDetail != null)
			{
				_btnClearTechnicalDetail.Click -= value2;
			}
			_btnClearTechnicalDetail = value;
			if (_btnClearTechnicalDetail != null)
			{
				_btnClearTechnicalDetail.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadPreviousTechincalDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadPreviousTechincalDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadPreviousTechincalDetail_Click;
			if (_btnLoadPreviousTechincalDetail != null)
			{
				_btnLoadPreviousTechincalDetail.Click -= value2;
			}
			_btnLoadPreviousTechincalDetail = value;
			if (_btnLoadPreviousTechincalDetail != null)
			{
				_btnLoadPreviousTechincalDetail.Click += value2;
			}
		}
	}

	public int CustomerId
	{
		get
		{
			return Conversions.ToInteger(MemberId);
		}
		set
		{
			MemberId = value;
		}
	}

	public string CustomerName
	{
		set
		{
			txtCustomer.Text = value;
		}
	}

	public string PhoneNumber
	{
		set
		{
			txtPhone.Text = value;
		}
	}

	public string Address
	{
		set
		{
			txtAddress.Text = value;
		}
	}

	public int intPKID
	{
		set
		{
			_intPKID = value;
		}
	}

	public double Adjustment
	{
		get
		{
			return _Adjustment;
		}
		set
		{
			_Adjustment = value;
		}
	}

	public frmLaywaymgmt()
	{
		base.Load += frmLaywaymgmt_Load;
		base.KeyDown += frmCustomerPayment_KeyDown;
		__ENCAddToList(this);
		isMultiPaymentSaveClick = false;
		tendorCashAmt = 0.0;
		tendorCreditAmt = 0.0;
		AllowOrderDeliveryWOPayment = false;
		intShopID = 0;
		mintPkId = 0;
		ByPassUserId = 0;
		Validationresult = DialogResult.No;
		IsUpdateMode = false;
		_intPKID = 0;
		_Adjustment = 0.0;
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
		this.grdDetailEntry = new Janus.Windows.GridEX.GridEX();
		this.TabOrderSearch = new System.Windows.Forms.TabControl();
		this.TabPgNewOrderAlteration = new System.Windows.Forms.TabPage();
		this.chkPrintInvoice = new System.Windows.Forms.CheckBox();
		this.grpClosingPaymentMode = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnPaymDetails = new System.Windows.Forms.Button();
		this.optMultiPaym = new System.Windows.Forms.RadioButton();
		this.Label2 = new System.Windows.Forms.Label();
		this.optCredit = new System.Windows.Forms.RadioButton();
		this.optCashAndCredit = new System.Windows.Forms.RadioButton();
		this.optCreditCard = new System.Windows.Forms.RadioButton();
		this.optCash = new System.Windows.Forms.RadioButton();
		this.ddlCreditCard = new System.Windows.Forms.ComboBox();
		this.grpTechDtl = new System.Windows.Forms.GroupBox();
		this.lnkCustomDetails = new System.Windows.Forms.LinkLabel();
		this.grdCustomDetails = new Janus.Windows.GridEX.GridEX();
		this.txtDescription = new System.Windows.Forms.TextBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtCustomer = new System.Windows.Forms.TextBox();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.lblDeliveryDate = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
		this.lblOrderDate = new System.Windows.Forms.Label();
		this.dtpTryDate = new System.Windows.Forms.DateTimePicker();
		this.lblAddress = new System.Windows.Forms.Label();
		this.lblTryDate = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
		this.grpAlteration = new System.Windows.Forms.GroupBox();
		this.optLayway = new System.Windows.Forms.RadioButton();
		this.optAdvanceOrder = new System.Windows.Forms.RadioButton();
		this.lblNewOrder = new System.Windows.Forms.Label();
		this.lblAlteration = new System.Windows.Forms.Label();
		this.lblCustomer = new System.Windows.Forms.Label();
		this.txtPhone = new System.Windows.Forms.TextBox();
		this.lblPhone = new System.Windows.Forms.Label();
		this.grpClosing = new System.Windows.Forms.GroupBox();
		this.txtPaymentComments = new System.Windows.Forms.TextBox();
		this.lblPaymentcomment = new System.Windows.Forms.Label();
		this.txtPayment = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtBalance = new System.Windows.Forms.TextBox();
		this.lblBalance = new System.Windows.Forms.Label();
		this.txtPaid = new System.Windows.Forms.TextBox();
		this.txtTotal = new System.Windows.Forms.TextBox();
		this.lblClosingTotal = new System.Windows.Forms.Label();
		this.lblClosingAdvance = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.rdbCompleted = new System.Windows.Forms.RadioButton();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtAdjustment = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.rdbCancel = new System.Windows.Forms.RadioButton();
		this.txtCancelAmount = new System.Windows.Forms.TextBox();
		this.rdbTimeBarred = new System.Windows.Forms.RadioButton();
		this.rdbDelivered = new System.Windows.Forms.RadioButton();
		this.rdbOpen = new System.Windows.Forms.RadioButton();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.dtpClosingDate = new System.Windows.Forms.DateTimePicker();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnReset = new System.Windows.Forms.Button();
		this.btnSearch = new System.Windows.Forms.Button();
		this.grpSearchDates = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.optSearchAllDates = new System.Windows.Forms.RadioButton();
		this.optTryDates = new System.Windows.Forms.RadioButton();
		this.optSearchOrderDates = new System.Windows.Forms.RadioButton();
		this.optDeliveryDates = new System.Windows.Forms.RadioButton();
		this.dtpSearchStartDate = new System.Windows.Forms.DateTimePicker();
		this.dtpSearchEndDate = new System.Windows.Forms.DateTimePicker();
		this.grpDO = new System.Windows.Forms.GroupBox();
		this.optAllDO = new System.Windows.Forms.RadioButton();
		this.optUnDelivered = new System.Windows.Forms.RadioButton();
		this.optDelivered = new System.Windows.Forms.RadioButton();
		this.grpOrderType = new System.Windows.Forms.GroupBox();
		this.optSearchLayway = new System.Windows.Forms.RadioButton();
		this.optSearchNewOrder = new System.Windows.Forms.RadioButton();
		this.grpRefRange = new System.Windows.Forms.GroupBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtRange2 = new System.Windows.Forms.TextBox();
		this.txtRange1 = new System.Windows.Forms.TextBox();
		this.grpOrderStatus = new System.Windows.Forms.GroupBox();
		this.ddlSearchStatus = new System.Windows.Forms.ComboBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnUpdateTechnicalDetails = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.chkShowOpenOrder = new System.Windows.Forms.CheckBox();
		this.txtSearchCustomer = new System.Windows.Forms.TextBox();
		this.txtSearchPhone = new System.Windows.Forms.TextBox();
		this.btnLoadPreviousTechincalDetail = new System.Windows.Forms.Button();
		this.btnClearTechnicalDetail = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.grdDetailEntry).BeginInit();
		this.TabOrderSearch.SuspendLayout();
		this.TabPgNewOrderAlteration.SuspendLayout();
		this.grpClosingPaymentMode.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpTechDtl.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomDetails).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.grpAlteration.SuspendLayout();
		this.grpClosing.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpSearchDates.SuspendLayout();
		this.grpDO.SuspendLayout();
		this.grpOrderType.SuspendLayout();
		this.grpRefRange.SuspendLayout();
		this.grpOrderStatus.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		Janus.Windows.GridEX.GridEX gridEX = this.grdDetailEntry;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		gridEX.Location = location;
		this.grdDetailEntry.Name = "grdDetailEntry";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDetailEntry;
		System.Drawing.Size size = new System.Drawing.Size(400, 376);
		gridEX2.Size = size;
		this.grdDetailEntry.TabIndex = 0;
		this.TabOrderSearch.Controls.Add(this.TabPgNewOrderAlteration);
		this.TabOrderSearch.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabOrderSearch = this.TabOrderSearch;
		location = new System.Drawing.Point(0, 0);
		tabOrderSearch.Location = location;
		System.Windows.Forms.TabControl tabOrderSearch2 = this.TabOrderSearch;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabOrderSearch2.Margin = margin;
		this.TabOrderSearch.Name = "TabOrderSearch";
		System.Windows.Forms.TabControl tabOrderSearch3 = this.TabOrderSearch;
		location = new System.Drawing.Point(0, 0);
		tabOrderSearch3.Padding = location;
		this.TabOrderSearch.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabOrderSearch4 = this.TabOrderSearch;
		size = new System.Drawing.Size(1036, 542);
		tabOrderSearch4.Size = size;
		this.TabOrderSearch.TabIndex = 1;
		this.TabPgNewOrderAlteration.Controls.Add(this.chkPrintInvoice);
		this.TabPgNewOrderAlteration.Controls.Add(this.grpClosingPaymentMode);
		this.TabPgNewOrderAlteration.Controls.Add(this.grpTechDtl);
		this.TabPgNewOrderAlteration.Controls.Add(this.GroupBox4);
		this.TabPgNewOrderAlteration.Controls.Add(this.grpClosing);
		this.TabPgNewOrderAlteration.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgNewOrderAlteration = this.TabPgNewOrderAlteration;
		location = new System.Drawing.Point(4, 22);
		tabPgNewOrderAlteration.Location = location;
		System.Windows.Forms.TabPage tabPgNewOrderAlteration2 = this.TabPgNewOrderAlteration;
		margin = new System.Windows.Forms.Padding(0);
		tabPgNewOrderAlteration2.Margin = margin;
		this.TabPgNewOrderAlteration.Name = "TabPgNewOrderAlteration";
		System.Windows.Forms.TabPage tabPgNewOrderAlteration3 = this.TabPgNewOrderAlteration;
		size = new System.Drawing.Size(1028, 516);
		tabPgNewOrderAlteration3.Size = size;
		this.TabPgNewOrderAlteration.TabIndex = 0;
		this.TabPgNewOrderAlteration.Text = "Customer Orders";
		this.TabPgNewOrderAlteration.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox = this.chkPrintInvoice;
		location = new System.Drawing.Point(516, 492);
		checkBox.Location = location;
		this.chkPrintInvoice.Name = "chkPrintInvoice";
		System.Windows.Forms.CheckBox checkBox2 = this.chkPrintInvoice;
		size = new System.Drawing.Size(85, 17);
		checkBox2.Size = size;
		this.chkPrintInvoice.TabIndex = 3;
		this.chkPrintInvoice.Text = "Print Invoice";
		this.chkPrintInvoice.UseVisualStyleBackColor = true;
		this.chkPrintInvoice.Visible = false;
		this.grpClosingPaymentMode.Controls.Add(this.GroupBox1);
		this.grpClosingPaymentMode.Controls.Add(this.optMultiPaym);
		this.grpClosingPaymentMode.Controls.Add(this.Label2);
		this.grpClosingPaymentMode.Controls.Add(this.optCredit);
		this.grpClosingPaymentMode.Controls.Add(this.optCashAndCredit);
		this.grpClosingPaymentMode.Controls.Add(this.optCreditCard);
		this.grpClosingPaymentMode.Controls.Add(this.optCash);
		this.grpClosingPaymentMode.Controls.Add(this.ddlCreditCard);
		System.Windows.Forms.GroupBox groupBox = this.grpClosingPaymentMode;
		location = new System.Drawing.Point(516, 3);
		groupBox.Location = location;
		this.grpClosingPaymentMode.Name = "grpClosingPaymentMode";
		System.Windows.Forms.GroupBox groupBox2 = this.grpClosingPaymentMode;
		size = new System.Drawing.Size(453, 118);
		groupBox2.Size = size;
		this.grpClosingPaymentMode.TabIndex = 9;
		this.grpClosingPaymentMode.TabStop = false;
		this.grpClosingPaymentMode.Text = "Mode of Payment";
		this.GroupBox1.Controls.Add(this.btnPaymDetails);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(299, 59);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(146, 50);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 11;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnPaymDetails;
		location = new System.Drawing.Point(6, 14);
		button.Location = location;
		this.btnPaymDetails.Name = "btnPaymDetails";
		System.Windows.Forms.Button button2 = this.btnPaymDetails;
		size = new System.Drawing.Size(132, 30);
		button2.Size = size;
		this.btnPaymDetails.TabIndex = 0;
		this.btnPaymDetails.Text = "Multi Payments";
		this.btnPaymDetails.UseVisualStyleBackColor = true;
		this.optMultiPaym.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton = this.optMultiPaym;
		location = new System.Drawing.Point(125, 56);
		radioButton.Location = location;
		this.optMultiPaym.Name = "optMultiPaym";
		System.Windows.Forms.RadioButton radioButton2 = this.optMultiPaym;
		size = new System.Drawing.Size(110, 24);
		radioButton2.Size = size;
		this.optMultiPaym.TabIndex = 10;
		this.optMultiPaym.TabStop = true;
		this.optMultiPaym.Text = "Multi Payments";
		this.optMultiPaym.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(296, 11);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(124, 23);
		label2.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "Select Card Type";
		this.optCredit.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCredit.Enabled = false;
		System.Windows.Forms.RadioButton radioButton3 = this.optCredit;
		location = new System.Drawing.Point(12, 52);
		radioButton3.Location = location;
		this.optCredit.Name = "optCredit";
		System.Windows.Forms.RadioButton radioButton4 = this.optCredit;
		size = new System.Drawing.Size(62, 19);
		radioButton4.Size = size;
		this.optCredit.TabIndex = 8;
		this.optCredit.Text = "Credit";
		this.optCredit.UseVisualStyleBackColor = true;
		this.optCredit.Visible = false;
		this.optCashAndCredit.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton5 = this.optCashAndCredit;
		location = new System.Drawing.Point(14, 81);
		radioButton5.Location = location;
		this.optCashAndCredit.Name = "optCashAndCredit";
		System.Windows.Forms.RadioButton radioButton6 = this.optCashAndCredit;
		size = new System.Drawing.Size(113, 19);
		radioButton6.Size = size;
		this.optCashAndCredit.TabIndex = 6;
		this.optCashAndCredit.Tag = "Alteration";
		this.optCashAndCredit.Text = "Cash && Credit Card";
		this.optCashAndCredit.UseVisualStyleBackColor = true;
		this.optCashAndCredit.Visible = false;
		this.optCreditCard.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton7 = this.optCreditCard;
		location = new System.Drawing.Point(125, 23);
		radioButton7.Location = location;
		this.optCreditCard.Name = "optCreditCard";
		System.Windows.Forms.RadioButton radioButton8 = this.optCreditCard;
		size = new System.Drawing.Size(110, 27);
		radioButton8.Size = size;
		this.optCreditCard.TabIndex = 3;
		this.optCreditCard.Text = "Credit Card";
		this.optCreditCard.UseVisualStyleBackColor = true;
		this.optCash.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.RadioButton radioButton9 = this.optCash;
		location = new System.Drawing.Point(12, 22);
		radioButton9.Location = location;
		this.optCash.Name = "optCash";
		System.Windows.Forms.RadioButton radioButton10 = this.optCash;
		size = new System.Drawing.Size(62, 27);
		radioButton10.Size = size;
		this.optCash.TabIndex = 1;
		this.optCash.Tag = "Alteration";
		this.optCash.Text = "Cash";
		this.optCash.UseVisualStyleBackColor = true;
		this.ddlCreditCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlCreditCard.Enabled = false;
		this.ddlCreditCard.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlCreditCard;
		location = new System.Drawing.Point(299, 34);
		comboBox.Location = location;
		this.ddlCreditCard.Name = "ddlCreditCard";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlCreditCard;
		size = new System.Drawing.Size(148, 21);
		comboBox2.Size = size;
		this.ddlCreditCard.TabIndex = 4;
		this.ddlCreditCard.Tag = "IsRequired";
		this.grpTechDtl.Controls.Add(this.btnClearTechnicalDetail);
		this.grpTechDtl.Controls.Add(this.btnLoadPreviousTechincalDetail);
		this.grpTechDtl.Controls.Add(this.lnkCustomDetails);
		this.grpTechDtl.Controls.Add(this.grdCustomDetails);
		this.grpTechDtl.Controls.Add(this.txtDescription);
		System.Windows.Forms.GroupBox groupBox5 = this.grpTechDtl;
		location = new System.Drawing.Point(6, 196);
		groupBox5.Location = location;
		this.grpTechDtl.Name = "grpTechDtl";
		System.Windows.Forms.GroupBox groupBox6 = this.grpTechDtl;
		size = new System.Drawing.Size(502, 287);
		groupBox6.Size = size;
		this.grpTechDtl.TabIndex = 4;
		this.grpTechDtl.TabStop = false;
		this.grpTechDtl.Text = "Technical Detail";
		this.lnkCustomDetails.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lnkCustomDetails;
		location = new System.Drawing.Point(419, -2);
		linkLabel.Location = location;
		this.lnkCustomDetails.Name = "lnkCustomDetails";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lnkCustomDetails;
		size = new System.Drawing.Size(77, 13);
		linkLabel2.Size = size;
		this.lnkCustomDetails.TabIndex = 2;
		this.lnkCustomDetails.TabStop = true;
		this.lnkCustomDetails.Text = "Custom Details";
		this.grdCustomDetails.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCustomDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCustomDetails.GroupByBoxVisible = false;
		this.grdCustomDetails.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdCustomDetails;
		location = new System.Drawing.Point(254, 19);
		gridEX3.Location = location;
		this.grdCustomDetails.Name = "grdCustomDetails";
		this.grdCustomDetails.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdCustomDetails;
		size = new System.Drawing.Size(235, 125);
		gridEX4.Size = size;
		this.grdCustomDetails.TabIndex = 1;
		this.grdCustomDetails.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCustomDetails.Tag = "NotSearchScreen";
		this.grdCustomDetails.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdCustomDetails.Visible = false;
		System.Windows.Forms.TextBox textBox = this.txtDescription;
		location = new System.Drawing.Point(7, 19);
		textBox.Location = location;
		this.txtDescription.MaxLength = 2000;
		this.txtDescription.Multiline = true;
		this.txtDescription.Name = "txtDescription";
		System.Windows.Forms.TextBox textBox2 = this.txtDescription;
		size = new System.Drawing.Size(241, 128);
		textBox2.Size = size;
		this.txtDescription.TabIndex = 0;
		this.txtDescription.Tag = "";
		this.GroupBox4.Controls.Add(this.txtCustomer);
		this.GroupBox4.Controls.Add(this.txtRefNo);
		this.GroupBox4.Controls.Add(this.lblDeliveryDate);
		this.GroupBox4.Controls.Add(this.lblRefNo);
		this.GroupBox4.Controls.Add(this.dtpDeliveryDate);
		this.GroupBox4.Controls.Add(this.lblOrderDate);
		this.GroupBox4.Controls.Add(this.dtpTryDate);
		this.GroupBox4.Controls.Add(this.lblAddress);
		this.GroupBox4.Controls.Add(this.lblTryDate);
		this.GroupBox4.Controls.Add(this.txtAddress);
		this.GroupBox4.Controls.Add(this.dtpOrderDate);
		this.GroupBox4.Controls.Add(this.grpAlteration);
		this.GroupBox4.Controls.Add(this.lblCustomer);
		this.GroupBox4.Controls.Add(this.txtPhone);
		this.GroupBox4.Controls.Add(this.lblPhone);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(6, 3);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(500, 188);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.TextBox textBox3 = this.txtCustomer;
		location = new System.Drawing.Point(90, 45);
		textBox3.Location = location;
		this.txtCustomer.MaxLength = 15;
		this.txtCustomer.Name = "txtCustomer";
		this.txtCustomer.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtCustomer;
		size = new System.Drawing.Size(218, 20);
		textBox4.Size = size;
		this.txtCustomer.TabIndex = 4;
		this.txtCustomer.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox5 = this.txtRefNo;
		location = new System.Drawing.Point(90, 19);
		textBox5.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		this.txtRefNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtRefNo;
		size = new System.Drawing.Size(118, 20);
		textBox6.Size = size;
		this.txtRefNo.TabIndex = 1;
		this.txtRefNo.Tag = "";
		this.txtRefNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label3 = this.lblDeliveryDate;
		location = new System.Drawing.Point(331, 156);
		label3.Location = location;
		this.lblDeliveryDate.Name = "lblDeliveryDate";
		System.Windows.Forms.Label label4 = this.lblDeliveryDate;
		size = new System.Drawing.Size(71, 17);
		label4.Size = size;
		this.lblDeliveryDate.TabIndex = 12;
		this.lblDeliveryDate.Text = "Delivery Date";
		System.Windows.Forms.Label label5 = this.lblRefNo;
		location = new System.Drawing.Point(6, 20);
		label5.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label6 = this.lblRefNo;
		size = new System.Drawing.Size(78, 15);
		label6.Size = size;
		this.lblRefNo.TabIndex = 0;
		this.lblRefNo.Text = "Ref #";
		this.dtpDeliveryDate.CustomFormat = "dd/MM/yyyy";
		this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDeliveryDate;
		location = new System.Drawing.Point(404, 153);
		dateTimePicker.Location = location;
		this.dtpDeliveryDate.Name = "dtpDeliveryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDeliveryDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpDeliveryDate.TabIndex = 9;
		System.Windows.Forms.Label label7 = this.lblOrderDate;
		location = new System.Drawing.Point(6, 156);
		label7.Location = location;
		this.lblOrderDate.Name = "lblOrderDate";
		System.Windows.Forms.Label label8 = this.lblOrderDate;
		size = new System.Drawing.Size(72, 17);
		label8.Size = size;
		this.lblOrderDate.TabIndex = 8;
		this.lblOrderDate.Text = "Order Date";
		this.dtpTryDate.CustomFormat = "dd/MM/yyyy";
		this.dtpTryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTryDate;
		location = new System.Drawing.Point(234, 153);
		dateTimePicker3.Location = location;
		this.dtpTryDate.Name = "dtpTryDate";
		this.dtpTryDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpTryDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpTryDate.TabIndex = 8;
		System.Windows.Forms.Label label9 = this.lblAddress;
		location = new System.Drawing.Point(6, 74);
		label9.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label10 = this.lblAddress;
		size = new System.Drawing.Size(66, 15);
		label10.Size = size;
		this.lblAddress.TabIndex = 6;
		this.lblAddress.Text = "Address";
		System.Windows.Forms.Label label11 = this.lblTryDate;
		location = new System.Drawing.Point(187, 156);
		label11.Location = location;
		this.lblTryDate.Name = "lblTryDate";
		System.Windows.Forms.Label label12 = this.lblTryDate;
		size = new System.Drawing.Size(52, 17);
		label12.Size = size;
		this.lblTryDate.TabIndex = 10;
		this.lblTryDate.Text = "Try Date";
		System.Windows.Forms.TextBox textBox7 = this.txtAddress;
		location = new System.Drawing.Point(90, 71);
		textBox7.Location = location;
		this.txtAddress.MaxLength = 250;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox8 = this.txtAddress;
		size = new System.Drawing.Size(406, 76);
		textBox8.Size = size;
		this.txtAddress.TabIndex = 6;
		this.txtAddress.Tag = "";
		this.dtpOrderDate.CustomFormat = "dd/MM/yyyy";
		this.dtpOrderDate.Enabled = false;
		this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpOrderDate;
		location = new System.Drawing.Point(90, 153);
		dateTimePicker5.Location = location;
		this.dtpOrderDate.Name = "dtpOrderDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpOrderDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker6.Size = size;
		this.dtpOrderDate.TabIndex = 7;
		this.grpAlteration.Controls.Add(this.optLayway);
		this.grpAlteration.Controls.Add(this.optAdvanceOrder);
		this.grpAlteration.Controls.Add(this.lblNewOrder);
		this.grpAlteration.Controls.Add(this.lblAlteration);
		System.Windows.Forms.GroupBox groupBox9 = this.grpAlteration;
		location = new System.Drawing.Point(214, 11);
		groupBox9.Location = location;
		this.grpAlteration.Name = "grpAlteration";
		System.Windows.Forms.GroupBox groupBox10 = this.grpAlteration;
		size = new System.Drawing.Size(282, 28);
		groupBox10.Size = size;
		this.grpAlteration.TabIndex = 2;
		this.grpAlteration.TabStop = false;
		this.grpAlteration.Visible = false;
		this.optLayway.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optLayway;
		location = new System.Drawing.Point(225, 11);
		radioButton11.Location = location;
		this.optLayway.Name = "optLayway";
		System.Windows.Forms.RadioButton radioButton12 = this.optLayway;
		size = new System.Drawing.Size(14, 13);
		radioButton12.Size = size;
		this.optLayway.TabIndex = 2;
		this.optLayway.UseVisualStyleBackColor = true;
		this.optAdvanceOrder.AutoSize = true;
		this.optAdvanceOrder.Checked = true;
		System.Windows.Forms.RadioButton radioButton13 = this.optAdvanceOrder;
		location = new System.Drawing.Point(109, 11);
		radioButton13.Location = location;
		this.optAdvanceOrder.Name = "optAdvanceOrder";
		System.Windows.Forms.RadioButton radioButton14 = this.optAdvanceOrder;
		size = new System.Drawing.Size(14, 13);
		radioButton14.Size = size;
		this.optAdvanceOrder.TabIndex = 1;
		this.optAdvanceOrder.TabStop = true;
		this.optAdvanceOrder.Tag = "Alteration";
		this.optAdvanceOrder.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label13 = this.lblNewOrder;
		location = new System.Drawing.Point(164, 10);
		label13.Location = location;
		this.lblNewOrder.Name = "lblNewOrder";
		System.Windows.Forms.Label label14 = this.lblNewOrder;
		size = new System.Drawing.Size(71, 15);
		label14.Size = size;
		this.lblNewOrder.TabIndex = 1;
		this.lblNewOrder.Text = "Layaway";
		System.Windows.Forms.Label label15 = this.lblAlteration;
		location = new System.Drawing.Point(19, 9);
		label15.Location = location;
		this.lblAlteration.Name = "lblAlteration";
		System.Windows.Forms.Label label16 = this.lblAlteration;
		size = new System.Drawing.Size(84, 17);
		label16.Size = size;
		this.lblAlteration.TabIndex = 0;
		this.lblAlteration.Text = "Advance Order";
		System.Windows.Forms.Label label17 = this.lblCustomer;
		location = new System.Drawing.Point(6, 47);
		label17.Location = location;
		this.lblCustomer.Name = "lblCustomer";
		System.Windows.Forms.Label label18 = this.lblCustomer;
		size = new System.Drawing.Size(90, 15);
		label18.Size = size;
		this.lblCustomer.TabIndex = 2;
		this.lblCustomer.Text = "Customer Name";
		System.Windows.Forms.TextBox textBox9 = this.txtPhone;
		location = new System.Drawing.Point(376, 44);
		textBox9.Location = location;
		this.txtPhone.MaxLength = 15;
		this.txtPhone.Name = "txtPhone";
		System.Windows.Forms.TextBox textBox10 = this.txtPhone;
		size = new System.Drawing.Size(120, 20);
		textBox10.Size = size;
		this.txtPhone.TabIndex = 5;
		this.txtPhone.Tag = "IsRequired";
		this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label19 = this.lblPhone;
		location = new System.Drawing.Point(314, 47);
		label19.Location = location;
		this.lblPhone.Name = "lblPhone";
		System.Windows.Forms.Label label20 = this.lblPhone;
		size = new System.Drawing.Size(48, 15);
		label20.Size = size;
		this.lblPhone.TabIndex = 4;
		this.lblPhone.Text = "Phone #";
		this.grpClosing.Controls.Add(this.txtPaymentComments);
		this.grpClosing.Controls.Add(this.lblPaymentcomment);
		this.grpClosing.Controls.Add(this.txtPayment);
		this.grpClosing.Controls.Add(this.Label9);
		this.grpClosing.Controls.Add(this.txtBalance);
		this.grpClosing.Controls.Add(this.lblBalance);
		this.grpClosing.Controls.Add(this.txtPaid);
		this.grpClosing.Controls.Add(this.txtTotal);
		this.grpClosing.Controls.Add(this.lblClosingTotal);
		this.grpClosing.Controls.Add(this.lblClosingAdvance);
		this.grpClosing.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.grpClosing;
		location = new System.Drawing.Point(516, 124);
		groupBox11.Location = location;
		this.grpClosing.Name = "grpClosing";
		System.Windows.Forms.GroupBox groupBox12 = this.grpClosing;
		size = new System.Drawing.Size(453, 169);
		groupBox12.Size = size;
		this.grpClosing.TabIndex = 5;
		this.grpClosing.TabStop = false;
		this.grpClosing.Text = "Closing";
		System.Windows.Forms.TextBox textBox11 = this.txtPaymentComments;
		location = new System.Drawing.Point(80, 70);
		textBox11.Location = location;
		this.txtPaymentComments.MaxLength = 250;
		this.txtPaymentComments.Multiline = true;
		this.txtPaymentComments.Name = "txtPaymentComments";
		System.Windows.Forms.TextBox textBox12 = this.txtPaymentComments;
		size = new System.Drawing.Size(367, 91);
		textBox12.Size = size;
		this.txtPaymentComments.TabIndex = 18;
		this.txtPaymentComments.Tag = "";
		System.Windows.Forms.Label label21 = this.lblPaymentcomment;
		location = new System.Drawing.Point(11, 70);
		label21.Location = location;
		this.lblPaymentcomment.Name = "lblPaymentcomment";
		System.Windows.Forms.Label label22 = this.lblPaymentcomment;
		size = new System.Drawing.Size(81, 48);
		label22.Size = size;
		this.lblPaymentcomment.TabIndex = 25;
		this.lblPaymentcomment.Text = "Payment Comments";
		System.Windows.Forms.TextBox textBox13 = this.txtPayment;
		location = new System.Drawing.Point(80, 15);
		textBox13.Location = location;
		this.txtPayment.MaxLength = 15;
		this.txtPayment.Name = "txtPayment";
		System.Windows.Forms.TextBox textBox14 = this.txtPayment;
		size = new System.Drawing.Size(120, 20);
		textBox14.Size = size;
		this.txtPayment.TabIndex = 7;
		this.txtPayment.Tag = "";
		this.txtPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label23 = this.Label9;
		location = new System.Drawing.Point(11, 18);
		label23.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label24 = this.Label9;
		size = new System.Drawing.Size(75, 17);
		label24.Size = size;
		this.Label9.TabIndex = 6;
		this.Label9.Text = "Payment";
		System.Windows.Forms.TextBox textBox15 = this.txtBalance;
		location = new System.Drawing.Point(325, 41);
		textBox15.Location = location;
		this.txtBalance.MaxLength = 5;
		this.txtBalance.Name = "txtBalance";
		this.txtBalance.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtBalance;
		size = new System.Drawing.Size(120, 20);
		textBox16.Size = size;
		this.txtBalance.TabIndex = 5;
		this.txtBalance.Tag = "";
		this.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label25 = this.lblBalance;
		location = new System.Drawing.Point(230, 44);
		label25.Location = location;
		this.lblBalance.Name = "lblBalance";
		System.Windows.Forms.Label label26 = this.lblBalance;
		size = new System.Drawing.Size(77, 15);
		label26.Size = size;
		this.lblBalance.TabIndex = 4;
		this.lblBalance.Text = "Balance Due";
		System.Windows.Forms.TextBox textBox17 = this.txtPaid;
		location = new System.Drawing.Point(80, 41);
		textBox17.Location = location;
		this.txtPaid.MaxLength = 5;
		this.txtPaid.Name = "txtPaid";
		this.txtPaid.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtPaid;
		size = new System.Drawing.Size(120, 20);
		textBox18.Size = size;
		this.txtPaid.TabIndex = 3;
		this.txtPaid.Tag = "";
		this.txtPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox19 = this.txtTotal;
		location = new System.Drawing.Point(325, 15);
		textBox19.Location = location;
		this.txtTotal.MaxLength = 5;
		this.txtTotal.Name = "txtTotal";
		this.txtTotal.ReadOnly = true;
		System.Windows.Forms.TextBox textBox20 = this.txtTotal;
		size = new System.Drawing.Size(120, 20);
		textBox20.Size = size;
		this.txtTotal.TabIndex = 1;
		this.txtTotal.Tag = "";
		this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label27 = this.lblClosingTotal;
		location = new System.Drawing.Point(230, 18);
		label27.Location = location;
		this.lblClosingTotal.Name = "lblClosingTotal";
		System.Windows.Forms.Label label28 = this.lblClosingTotal;
		size = new System.Drawing.Size(99, 20);
		label28.Size = size;
		this.lblClosingTotal.TabIndex = 0;
		this.lblClosingTotal.Text = "Total Amount";
		System.Windows.Forms.Label label29 = this.lblClosingAdvance;
		location = new System.Drawing.Point(12, 44);
		label29.Location = location;
		this.lblClosingAdvance.Name = "lblClosingAdvance";
		System.Windows.Forms.Label label30 = this.lblClosingAdvance;
		size = new System.Drawing.Size(69, 17);
		label30.Size = size;
		this.lblClosingAdvance.TabIndex = 2;
		this.lblClosingAdvance.Text = "Amount Paid";
		this.GroupBox2.Controls.Add(this.rdbCompleted);
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.txtAdjustment);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.rdbCancel);
		this.GroupBox2.Controls.Add(this.txtCancelAmount);
		this.GroupBox2.Controls.Add(this.rdbTimeBarred);
		this.GroupBox2.Controls.Add(this.rdbDelivered);
		this.GroupBox2.Controls.Add(this.rdbOpen);
		this.GroupBox2.Controls.Add(this.txtRemarks);
		this.GroupBox2.Controls.Add(this.dtpClosingDate);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox2;
		location = new System.Drawing.Point(514, 291);
		groupBox13.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox2;
		size = new System.Drawing.Size(453, 192);
		groupBox14.Size = size;
		this.GroupBox2.TabIndex = 21;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Order Status";
		this.rdbCompleted.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.rdbCompleted;
		location = new System.Drawing.Point(288, 19);
		radioButton15.Location = location;
		this.rdbCompleted.Name = "rdbCompleted";
		System.Windows.Forms.RadioButton radioButton16 = this.rdbCompleted;
		size = new System.Drawing.Size(75, 17);
		radioButton16.Size = size;
		this.rdbCompleted.TabIndex = 25;
		this.rdbCompleted.TabStop = true;
		this.rdbCompleted.Text = "Completed";
		this.rdbCompleted.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label31 = this.Label6;
		location = new System.Drawing.Point(8, 115);
		label31.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label32 = this.Label6;
		size = new System.Drawing.Size(81, 16);
		label32.Size = size;
		this.Label6.TabIndex = 24;
		this.Label6.Text = "Remarks";
		System.Windows.Forms.TextBox textBox21 = this.txtAdjustment;
		location = new System.Drawing.Point(319, 51);
		textBox21.Location = location;
		this.txtAdjustment.MaxLength = 8;
		this.txtAdjustment.Name = "txtAdjustment";
		System.Windows.Forms.TextBox textBox22 = this.txtAdjustment;
		size = new System.Drawing.Size(120, 20);
		textBox22.Size = size;
		this.txtAdjustment.TabIndex = 17;
		this.txtAdjustment.Tag = "";
		this.txtAdjustment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtAdjustment.Visible = false;
		System.Windows.Forms.Label label33 = this.Label1;
		location = new System.Drawing.Point(250, 54);
		label33.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label34 = this.Label1;
		size = new System.Drawing.Size(75, 28);
		label34.Size = size;
		this.Label1.TabIndex = 16;
		this.Label1.Text = "Adjustment";
		this.Label1.Visible = false;
		System.Windows.Forms.Label label35 = this.Label5;
		location = new System.Drawing.Point(6, 74);
		label35.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label36 = this.Label5;
		size = new System.Drawing.Size(81, 16);
		label36.Size = size;
		this.Label5.TabIndex = 23;
		this.Label5.Text = "Status Date";
		System.Windows.Forms.Label label37 = this.Label4;
		location = new System.Drawing.Point(6, 51);
		label37.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label38 = this.Label4;
		size = new System.Drawing.Size(81, 16);
		label38.Size = size;
		this.Label4.TabIndex = 22;
		this.Label4.Text = "Cancel Amount";
		this.rdbCancel.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.rdbCancel;
		location = new System.Drawing.Point(389, 19);
		radioButton17.Location = location;
		this.rdbCancel.Name = "rdbCancel";
		System.Windows.Forms.RadioButton radioButton18 = this.rdbCancel;
		size = new System.Drawing.Size(58, 17);
		radioButton18.Size = size;
		this.rdbCancel.TabIndex = 15;
		this.rdbCancel.TabStop = true;
		this.rdbCancel.Text = "Cancel";
		this.rdbCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox23 = this.txtCancelAmount;
		location = new System.Drawing.Point(93, 47);
		textBox23.Location = location;
		this.txtCancelAmount.MaxLength = 8;
		this.txtCancelAmount.Name = "txtCancelAmount";
		System.Windows.Forms.TextBox textBox24 = this.txtCancelAmount;
		size = new System.Drawing.Size(142, 20);
		textBox24.Size = size;
		this.txtCancelAmount.TabIndex = 21;
		this.txtCancelAmount.Tag = "";
		this.txtCancelAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.rdbTimeBarred.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.rdbTimeBarred;
		location = new System.Drawing.Point(175, 19);
		radioButton19.Location = location;
		this.rdbTimeBarred.Name = "rdbTimeBarred";
		System.Windows.Forms.RadioButton radioButton20 = this.rdbTimeBarred;
		size = new System.Drawing.Size(82, 17);
		radioButton20.Size = size;
		this.rdbTimeBarred.TabIndex = 14;
		this.rdbTimeBarred.Text = "Time Barred";
		this.rdbTimeBarred.UseVisualStyleBackColor = true;
		this.rdbDelivered.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton21 = this.rdbDelivered;
		location = new System.Drawing.Point(86, 19);
		radioButton21.Location = location;
		this.rdbDelivered.Name = "rdbDelivered";
		System.Windows.Forms.RadioButton radioButton22 = this.rdbDelivered;
		size = new System.Drawing.Size(58, 17);
		radioButton22.Size = size;
		this.rdbDelivered.TabIndex = 13;
		this.rdbDelivered.TabStop = true;
		this.rdbDelivered.Text = "Deliver";
		this.rdbDelivered.UseVisualStyleBackColor = true;
		this.rdbOpen.AutoSize = true;
		this.rdbOpen.Checked = true;
		System.Windows.Forms.RadioButton radioButton23 = this.rdbOpen;
		location = new System.Drawing.Point(9, 19);
		radioButton23.Location = location;
		this.rdbOpen.Name = "rdbOpen";
		System.Windows.Forms.RadioButton radioButton24 = this.rdbOpen;
		size = new System.Drawing.Size(51, 17);
		radioButton24.Size = size;
		this.rdbOpen.TabIndex = 12;
		this.rdbOpen.TabStop = true;
		this.rdbOpen.Text = "Open";
		this.rdbOpen.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox25 = this.txtRemarks;
		location = new System.Drawing.Point(93, 113);
		textBox25.Location = location;
		this.txtRemarks.MaxLength = 2000;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox26 = this.txtRemarks;
		size = new System.Drawing.Size(354, 72);
		textBox26.Size = size;
		this.txtRemarks.TabIndex = 11;
		this.txtRemarks.Tag = "";
		this.dtpClosingDate.CustomFormat = "dd/MM/yyyy";
		this.dtpClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpClosingDate;
		location = new System.Drawing.Point(93, 73);
		dateTimePicker7.Location = location;
		this.dtpClosingDate.Name = "dtpClosingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpClosingDate;
		size = new System.Drawing.Size(142, 20);
		dateTimePicker8.Size = size;
		this.dtpClosingDate.TabIndex = 10;
		this.TabPage1.Controls.Add(this.GroupBox10);
		this.TabPage1.Controls.Add(this.btnReset);
		this.TabPage1.Controls.Add(this.btnSearch);
		this.TabPage1.Controls.Add(this.grpSearchDates);
		this.TabPage1.Controls.Add(this.grpDO);
		this.TabPage1.Controls.Add(this.grpOrderType);
		this.TabPage1.Controls.Add(this.grpRefRange);
		this.TabPage1.Controls.Add(this.grpOrderStatus);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1028, 516);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Search Result";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox10.Controls.Add(this.grdAllRecords);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox10;
		location = new System.Drawing.Point(8, 185);
		groupBox15.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox10;
		size = new System.Drawing.Size(967, 304);
		groupBox16.Size = size;
		this.GroupBox10.TabIndex = 16;
		this.GroupBox10.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(957, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 7;
		this.UiCtrlGridBar3.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAllRecords;
		location = new System.Drawing.Point(4, 40);
		gridEX5.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdAllRecords;
		size = new System.Drawing.Size(957, 258);
		gridEX6.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button3 = this.btnReset;
		location = new System.Drawing.Point(659, 151);
		button3.Location = location;
		this.btnReset.Name = "btnReset";
		System.Windows.Forms.Button button4 = this.btnReset;
		size = new System.Drawing.Size(103, 25);
		button4.Size = size;
		this.btnReset.TabIndex = 15;
		this.btnReset.Tag = "HideText";
		this.btnReset.Text = "Reset";
		this.btnReset.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnSearch;
		location = new System.Drawing.Point(550, 152);
		button5.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button6 = this.btnSearch;
		size = new System.Drawing.Size(103, 25);
		button6.Size = size;
		this.btnSearch.TabIndex = 14;
		this.btnSearch.Tag = "HideText";
		this.btnSearch.Text = " Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.grpSearchDates.Controls.Add(this.Label3);
		this.grpSearchDates.Controls.Add(this.optSearchAllDates);
		this.grpSearchDates.Controls.Add(this.optTryDates);
		this.grpSearchDates.Controls.Add(this.optSearchOrderDates);
		this.grpSearchDates.Controls.Add(this.optDeliveryDates);
		this.grpSearchDates.Controls.Add(this.dtpSearchStartDate);
		this.grpSearchDates.Controls.Add(this.dtpSearchEndDate);
		System.Windows.Forms.GroupBox groupBox17 = this.grpSearchDates;
		location = new System.Drawing.Point(8, 6);
		groupBox17.Location = location;
		this.grpSearchDates.Name = "grpSearchDates";
		System.Windows.Forms.GroupBox groupBox18 = this.grpSearchDates;
		size = new System.Drawing.Size(279, 89);
		groupBox18.Size = size;
		this.grpSearchDates.TabIndex = 13;
		this.grpSearchDates.TabStop = false;
		this.grpSearchDates.Text = "Date Range";
		System.Windows.Forms.Label label39 = this.Label3;
		location = new System.Drawing.Point(135, 25);
		label39.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label40 = this.Label3;
		size = new System.Drawing.Size(10, 15);
		label40.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "-";
		this.optSearchAllDates.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton25 = this.optSearchAllDates;
		location = new System.Drawing.Point(13, 58);
		radioButton25.Location = location;
		this.optSearchAllDates.Name = "optSearchAllDates";
		System.Windows.Forms.RadioButton radioButton26 = this.optSearchAllDates;
		size = new System.Drawing.Size(36, 17);
		radioButton26.Size = size;
		this.optSearchAllDates.TabIndex = 2;
		this.optSearchAllDates.TabStop = true;
		this.optSearchAllDates.Tag = "Alteration";
		this.optSearchAllDates.Text = "All";
		this.optSearchAllDates.UseVisualStyleBackColor = true;
		this.optTryDates.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton27 = this.optTryDates;
		location = new System.Drawing.Point(138, 58);
		radioButton27.Location = location;
		this.optTryDates.Name = "optTryDates";
		System.Windows.Forms.RadioButton radioButton28 = this.optTryDates;
		size = new System.Drawing.Size(40, 17);
		radioButton28.Size = size;
		this.optTryDates.TabIndex = 4;
		this.optTryDates.TabStop = true;
		this.optTryDates.Tag = "Alteration";
		this.optTryDates.Text = "Try";
		this.optTryDates.UseVisualStyleBackColor = true;
		this.optSearchOrderDates.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton29 = this.optSearchOrderDates;
		location = new System.Drawing.Point(69, 57);
		radioButton29.Location = location;
		this.optSearchOrderDates.Name = "optSearchOrderDates";
		System.Windows.Forms.RadioButton radioButton30 = this.optSearchOrderDates;
		size = new System.Drawing.Size(51, 17);
		radioButton30.Size = size;
		this.optSearchOrderDates.TabIndex = 3;
		this.optSearchOrderDates.TabStop = true;
		this.optSearchOrderDates.Tag = "Alteration";
		this.optSearchOrderDates.Text = "Order";
		this.optSearchOrderDates.UseVisualStyleBackColor = true;
		this.optDeliveryDates.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton31 = this.optDeliveryDates;
		location = new System.Drawing.Point(194, 57);
		radioButton31.Location = location;
		this.optDeliveryDates.Name = "optDeliveryDates";
		System.Windows.Forms.RadioButton radioButton32 = this.optDeliveryDates;
		size = new System.Drawing.Size(63, 17);
		radioButton32.Size = size;
		this.optDeliveryDates.TabIndex = 5;
		this.optDeliveryDates.TabStop = true;
		this.optDeliveryDates.Tag = "Alteration";
		this.optDeliveryDates.Text = "Delivery";
		this.optDeliveryDates.UseVisualStyleBackColor = true;
		this.dtpSearchStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpSearchStartDate;
		location = new System.Drawing.Point(16, 23);
		dateTimePicker9.Location = location;
		this.dtpSearchStartDate.Name = "dtpSearchStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpSearchStartDate;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker10.Size = size;
		this.dtpSearchStartDate.TabIndex = 0;
		this.dtpSearchEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpSearchEndDate;
		location = new System.Drawing.Point(153, 23);
		dateTimePicker11.Location = location;
		this.dtpSearchEndDate.Name = "dtpSearchEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpSearchEndDate;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker12.Size = size;
		this.dtpSearchEndDate.TabIndex = 1;
		this.grpDO.Controls.Add(this.optAllDO);
		this.grpDO.Controls.Add(this.optUnDelivered);
		this.grpDO.Controls.Add(this.optDelivered);
		System.Windows.Forms.GroupBox groupBox19 = this.grpDO;
		location = new System.Drawing.Point(293, 54);
		groupBox19.Location = location;
		this.grpDO.Name = "grpDO";
		System.Windows.Forms.GroupBox groupBox20 = this.grpDO;
		size = new System.Drawing.Size(223, 41);
		groupBox20.Size = size;
		this.grpDO.TabIndex = 12;
		this.grpDO.TabStop = false;
		this.grpDO.Text = "Order Delivery";
		this.grpDO.Visible = false;
		this.optAllDO.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton33 = this.optAllDO;
		location = new System.Drawing.Point(187, 18);
		radioButton33.Location = location;
		this.optAllDO.Name = "optAllDO";
		System.Windows.Forms.RadioButton radioButton34 = this.optAllDO;
		size = new System.Drawing.Size(36, 17);
		radioButton34.Size = size;
		this.optAllDO.TabIndex = 2;
		this.optAllDO.TabStop = true;
		this.optAllDO.Tag = "";
		this.optAllDO.Text = "All";
		this.optAllDO.UseVisualStyleBackColor = true;
		this.optUnDelivered.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton35 = this.optUnDelivered;
		location = new System.Drawing.Point(88, 19);
		radioButton35.Location = location;
		this.optUnDelivered.Name = "optUnDelivered";
		System.Windows.Forms.RadioButton radioButton36 = this.optUnDelivered;
		size = new System.Drawing.Size(84, 17);
		radioButton36.Size = size;
		this.optUnDelivered.TabIndex = 1;
		this.optUnDelivered.TabStop = true;
		this.optUnDelivered.Tag = "";
		this.optUnDelivered.Text = "UnDelivered";
		this.optUnDelivered.UseVisualStyleBackColor = true;
		this.optDelivered.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton37 = this.optDelivered;
		location = new System.Drawing.Point(7, 18);
		radioButton37.Location = location;
		this.optDelivered.Name = "optDelivered";
		System.Windows.Forms.RadioButton radioButton38 = this.optDelivered;
		size = new System.Drawing.Size(70, 17);
		radioButton38.Size = size;
		this.optDelivered.TabIndex = 0;
		this.optDelivered.TabStop = true;
		this.optDelivered.Tag = "";
		this.optDelivered.Text = "Delivered";
		this.optDelivered.UseVisualStyleBackColor = true;
		this.grpOrderType.Controls.Add(this.optSearchLayway);
		this.grpOrderType.Controls.Add(this.optSearchNewOrder);
		System.Windows.Forms.GroupBox groupBox21 = this.grpOrderType;
		location = new System.Drawing.Point(293, 6);
		groupBox21.Location = location;
		this.grpOrderType.Name = "grpOrderType";
		System.Windows.Forms.GroupBox groupBox22 = this.grpOrderType;
		size = new System.Drawing.Size(223, 45);
		groupBox22.Size = size;
		this.grpOrderType.TabIndex = 4;
		this.grpOrderType.TabStop = false;
		this.grpOrderType.Text = "Order Type";
		this.optSearchLayway.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton39 = this.optSearchLayway;
		location = new System.Drawing.Point(95, 17);
		radioButton39.Location = location;
		this.optSearchLayway.Name = "optSearchLayway";
		System.Windows.Forms.RadioButton radioButton40 = this.optSearchLayway;
		size = new System.Drawing.Size(67, 17);
		radioButton40.Size = size;
		this.optSearchLayway.TabIndex = 1;
		this.optSearchLayway.TabStop = true;
		this.optSearchLayway.Tag = "Alteration";
		this.optSearchLayway.Text = "Layaway";
		this.optSearchLayway.UseVisualStyleBackColor = true;
		this.optSearchNewOrder.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton41 = this.optSearchNewOrder;
		location = new System.Drawing.Point(7, 18);
		radioButton41.Location = location;
		this.optSearchNewOrder.Name = "optSearchNewOrder";
		System.Windows.Forms.RadioButton radioButton42 = this.optSearchNewOrder;
		size = new System.Drawing.Size(51, 17);
		radioButton42.Size = size;
		this.optSearchNewOrder.TabIndex = 0;
		this.optSearchNewOrder.TabStop = true;
		this.optSearchNewOrder.Tag = "Alteration";
		this.optSearchNewOrder.Text = "Order";
		this.optSearchNewOrder.UseVisualStyleBackColor = true;
		this.grpRefRange.Controls.Add(this.Label12);
		this.grpRefRange.Controls.Add(this.txtRange2);
		this.grpRefRange.Controls.Add(this.txtRange1);
		System.Windows.Forms.GroupBox groupBox23 = this.grpRefRange;
		location = new System.Drawing.Point(550, 91);
		groupBox23.Location = location;
		this.grpRefRange.Name = "grpRefRange";
		System.Windows.Forms.GroupBox groupBox24 = this.grpRefRange;
		size = new System.Drawing.Size(210, 41);
		groupBox24.Size = size;
		this.grpRefRange.TabIndex = 3;
		this.grpRefRange.TabStop = false;
		this.grpRefRange.Text = "Ref.# Range";
		System.Windows.Forms.Label label41 = this.Label12;
		location = new System.Drawing.Point(94, 19);
		label41.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label42 = this.Label12;
		size = new System.Drawing.Size(10, 15);
		label42.Size = size;
		this.Label12.TabIndex = 1;
		this.Label12.Text = "-";
		System.Windows.Forms.TextBox textBox27 = this.txtRange2;
		location = new System.Drawing.Point(110, 15);
		textBox27.Location = location;
		this.txtRange2.MaxLength = 15;
		this.txtRange2.Name = "txtRange2";
		System.Windows.Forms.TextBox textBox28 = this.txtRange2;
		size = new System.Drawing.Size(78, 20);
		textBox28.Size = size;
		this.txtRange2.TabIndex = 2;
		this.txtRange2.Tag = "IsRequired";
		this.txtRange2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox29 = this.txtRange1;
		location = new System.Drawing.Point(9, 16);
		textBox29.Location = location;
		this.txtRange1.MaxLength = 15;
		this.txtRange1.Name = "txtRange1";
		System.Windows.Forms.TextBox textBox30 = this.txtRange1;
		size = new System.Drawing.Size(79, 20);
		textBox30.Size = size;
		this.txtRange1.TabIndex = 0;
		this.txtRange1.Tag = "IsRequired";
		this.txtRange1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grpOrderStatus.Controls.Add(this.ddlSearchStatus);
		System.Windows.Forms.GroupBox groupBox25 = this.grpOrderStatus;
		location = new System.Drawing.Point(550, 16);
		groupBox25.Location = location;
		this.grpOrderStatus.Name = "grpOrderStatus";
		System.Windows.Forms.GroupBox groupBox26 = this.grpOrderStatus;
		size = new System.Drawing.Size(210, 68);
		groupBox26.Size = size;
		this.grpOrderStatus.TabIndex = 2;
		this.grpOrderStatus.TabStop = false;
		this.grpOrderStatus.Text = "Order Status";
		this.ddlSearchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlSearchStatus.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlSearchStatus;
		location = new System.Drawing.Point(77, 19);
		comboBox3.Location = location;
		this.ddlSearchStatus.Name = "ddlSearchStatus";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlSearchStatus;
		size = new System.Drawing.Size(111, 21);
		comboBox4.Size = size;
		this.ddlSearchStatus.TabIndex = 1;
		this.ddlSearchStatus.Tag = "IsRequired";
		this.Panel1.Controls.Add(this.btnUpdateTechnicalDetails);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 533);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 68);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		System.Windows.Forms.Button button7 = this.btnUpdateTechnicalDetails;
		location = new System.Drawing.Point(722, 14);
		button7.Location = location;
		this.btnUpdateTechnicalDetails.Name = "btnUpdateTechnicalDetails";
		System.Windows.Forms.Button button8 = this.btnUpdateTechnicalDetails;
		size = new System.Drawing.Size(135, 46);
		button8.Size = size;
		this.btnUpdateTechnicalDetails.TabIndex = 7;
		this.btnUpdateTechnicalDetails.Text = "Update Technical Details";
		this.btnUpdateTechnicalDetails.UseVisualStyleBackColor = true;
		this.btnUpdateTechnicalDetails.Visible = false;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(511, 11);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 6;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(925, 12);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 11);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnSave;
		location = new System.Drawing.Point(403, 11);
		button15.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button16 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.chkShowOpenOrder.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowOpenOrder;
		location = new System.Drawing.Point(10, 45);
		checkBox3.Location = location;
		this.chkShowOpenOrder.Name = "chkShowOpenOrder";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowOpenOrder;
		size = new System.Drawing.Size(222, 17);
		checkBox4.Size = size;
		this.chkShowOpenOrder.TabIndex = 10;
		this.chkShowOpenOrder.Text = "Show All Open Orders With Zero Balance";
		this.chkShowOpenOrder.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox31 = this.txtSearchCustomer;
		location = new System.Drawing.Point(123, 18);
		textBox31.Location = location;
		this.txtSearchCustomer.MaxLength = 50;
		this.txtSearchCustomer.Name = "txtSearchCustomer";
		System.Windows.Forms.TextBox textBox32 = this.txtSearchCustomer;
		size = new System.Drawing.Size(204, 20);
		textBox32.Size = size;
		this.txtSearchCustomer.TabIndex = 1;
		this.txtSearchCustomer.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox33 = this.txtSearchPhone;
		location = new System.Drawing.Point(9, 18);
		textBox33.Location = location;
		this.txtSearchPhone.MaxLength = 15;
		this.txtSearchPhone.Name = "txtSearchPhone";
		System.Windows.Forms.TextBox textBox34 = this.txtSearchPhone;
		size = new System.Drawing.Size(108, 20);
		textBox34.Size = size;
		this.txtSearchPhone.TabIndex = 0;
		this.txtSearchPhone.Tag = "IsRequired";
		System.Windows.Forms.Button button17 = this.btnLoadPreviousTechincalDetail;
		location = new System.Drawing.Point(311, 252);
		button17.Location = location;
		this.btnLoadPreviousTechincalDetail.Name = "btnLoadPreviousTechincalDetail";
		System.Windows.Forms.Button button18 = this.btnLoadPreviousTechincalDetail;
		size = new System.Drawing.Size(115, 29);
		button18.Size = size;
		this.btnLoadPreviousTechincalDetail.TabIndex = 3;
		this.btnLoadPreviousTechincalDetail.Text = "Load Previous Detail";
		this.btnLoadPreviousTechincalDetail.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnClearTechnicalDetail;
		location = new System.Drawing.Point(439, 252);
		button19.Location = location;
		this.btnClearTechnicalDetail.Name = "btnClearTechnicalDetail";
		System.Windows.Forms.Button button20 = this.btnClearTechnicalDetail;
		size = new System.Drawing.Size(56, 29);
		button20.Size = size;
		this.btnClearTechnicalDetail.TabIndex = 4;
		this.btnClearTechnicalDetail.Text = "Clear";
		this.btnClearTechnicalDetail.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 601);
		this.ClientSize = size;
		this.Controls.Add(this.TabOrderSearch);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(1044, 640);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(1044, 640);
		this.MinimumSize = size;
		this.Name = "frmLaywaymgmt";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Customer Orders";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		((System.ComponentModel.ISupportInitialize)this.grdDetailEntry).EndInit();
		this.TabOrderSearch.ResumeLayout(false);
		this.TabPgNewOrderAlteration.ResumeLayout(false);
		this.grpClosingPaymentMode.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpTechDtl.ResumeLayout(false);
		this.grpTechDtl.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomDetails).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.grpAlteration.ResumeLayout(false);
		this.grpAlteration.PerformLayout();
		this.grpClosing.ResumeLayout(false);
		this.grpClosing.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpSearchDates.ResumeLayout(false);
		this.grpSearchDates.PerformLayout();
		this.grpDO.ResumeLayout(false);
		this.grpDO.PerformLayout();
		this.grpOrderType.ResumeLayout(false);
		this.grpOrderType.PerformLayout();
		this.grpRefRange.ResumeLayout(false);
		this.grpRefRange.PerformLayout();
		this.grpOrderStatus.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[13].FormatString = "";
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnCancel.Enabled = false;
				rdbDelivered.Enabled = false;
				rdbTimeBarred.Enabled = false;
				rdbCancel.Enabled = false;
				rdbOpen.Enabled = false;
				rdbCompleted.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnSave.Enabled = true;
				btnUpdate.Enabled = false;
				btnCancel.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnSave.Enabled = false;
				btnUpdate.Enabled = true;
				btnCancel.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnCancel.Enabled = false;
			}
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnCancel.Enabled = false;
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString()], "");
			ddlCreditCard.DisplayMember = "Credit Card Name";
			ddlCreditCard.ValueMember = "Credit Card ID";
			ddlCreditCard.DataSource = filterDataFromDataTable;
			filterDataFromDataTable = null;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetOrderStatus.ToString()], "");
			DataTable dataTable = filterDataFromDataTable2.ToTable();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Status ID"] = 5;
			dataRow["Status Name"] = "Completed";
			dataTable.Rows.InsertAt(dataRow, 5);
			dataRow = dataTable.NewRow();
			dataRow["Status ID"] = 4;
			dataRow["Status Name"] = "Cancel";
			dataTable.Rows.InsertAt(dataRow, 6);
			ddlSearchStatus.ValueMember = "Status ID";
			ddlSearchStatus.DisplayMember = "Status Name";
			ddlSearchStatus.DataSource = dataTable;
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
			mobjModel = new CustomerAlteration();
			CustomerAlteration customerAlteration = mobjModel;
			customerAlteration.OrderAltrationID = _intPKID;
			customerAlteration.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerAlteration.RefNo = Conversions.ToInteger(txtRefNo.Text);
			customerAlteration.CustomerName = txtCustomer.Text.Trim();
			customerAlteration.CustomerAddress = txtAddress.Text.Trim();
			customerAlteration.CustomerContactNo = txtPhone.Text.Trim();
			customerAlteration.Remarks = txtRemarks.Text.Trim();
			customerAlteration.Comments = txtDescription.Text;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			customerAlteration.OrderDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpOrderDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			customerAlteration.DeliveryDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpDeliveryDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			customerAlteration.TryDate = Conversions.ToDate(Interaction.IIf(!dtpTryDate.Checked, dtpTryDate.MinDate, Strings.Format(Conversions.ToDate(Conversions.ToString(dtpTryDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt")));
			customerAlteration.StatusDate = dtpClosingDate.Value;
			customerAlteration.SuperUserId = ByPassUserId;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPayment.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				customerAlteration.AdvanceReceived = 0.0;
			}
			else
			{
				customerAlteration.AdvanceReceived = Convert.ToDouble(txtPayment.Text);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCancelAmount.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				customerAlteration.CancelAmount = 0.0;
			}
			else
			{
				customerAlteration.CancelAmount = Convert.ToDouble(txtCancelAmount.Text);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPaid.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				customerAlteration.AmountPaid = 0.0;
			}
			else
			{
				customerAlteration.AmountPaid = Convert.ToDouble(txtPaid.Text);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBalance.Text, string.Empty, TextCompare: false) == 0)
			{
				customerAlteration.BalanceAmount = 0.0;
			}
			else
			{
				customerAlteration.BalanceAmount = Convert.ToDouble(txtBalance.Text);
			}
			customerAlteration.AdjustmentAmount = _Adjustment;
			customerAlteration.RefType = Conversions.ToString(Interaction.IIf(optAdvanceOrder.Checked, "AdvanceOrder", "Layway"));
			customerAlteration.Status = GetOrderStatus();
			customerAlteration.EmployeeID = ModUtlVariables.gObjUserInfo.UserID;
			if (optCash.Checked)
			{
				customerAlteration.PaymentModeforAdvance = "Cash";
			}
			else if (optCashAndCredit.Checked)
			{
				customerAlteration.PaymentModeforAdvance = "Cash & Credit";
			}
			else if (optCredit.Checked)
			{
				customerAlteration.PaymentModeforAdvance = "Credit";
			}
			else if (optCreditCard.Checked)
			{
				customerAlteration.PaymentModeforAdvance = "Credit Card";
			}
			else if (optMultiPaym.Checked)
			{
				customerAlteration.PaymentModeforAdvance = "MultiPayments";
			}
			customerAlteration.CreditCardIDForAdvance = Conversions.ToInteger(ddlCreditCard.SelectedValue);
			customerAlteration.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				customerAlteration.ActivityLog.ShopID = -1;
			}
			else
			{
				customerAlteration.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			if (grdCustomDetails.RecordCount > 0)
			{
				DataTable dataTable = (DataTable)grdCustomDetails.DataSource;
				dataTable.AcceptChanges();
				foreach (DataRow row in dataTable.Rows)
				{
					CustomOrderDetailsDtItems customOrderDetailsDtItems = new CustomOrderDetailsDtItems();
					CustomOrderDetailsDtItems customOrderDetailsDtItems2 = customOrderDetailsDtItems;
					customOrderDetailsDtItems2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					customOrderDetailsDtItems2.CustomFieldID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[0].ToString(), string.Empty, TextCompare: false) == 0, 0, Conversion.Val(row[0].ToString())));
					customOrderDetailsDtItems2.Text = row[4].ToString().Trim();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customOrderDetailsDtItems2.Text, null, TextCompare: false) == 0)
					{
						customOrderDetailsDtItems2.Text = "";
					}
					customOrderDetailsDtItems2.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					customOrderDetailsDtItems2.ActivityLog.ScreenTitle = Text;
					customOrderDetailsDtItems2.ActivityLog.LogGroup = "Shop Activities";
					customOrderDetailsDtItems2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					customOrderDetailsDtItems2 = null;
					customerAlteration.Listoforders.Add(customOrderDetailsDtItems);
				}
			}
			customerAlteration.ActivityLog.ScreenTitle = Text;
			customerAlteration.ActivityLog.LogGroup = "Shop Activities";
			customerAlteration.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customerAlteration.ActivityLog.Source = "Cust. Order Layaway (Sales)";
			customerAlteration.CashAmount = tendorCashAmt;
			customerAlteration.CreditAmount = tendorCreditAmt;
			if (dtTenderPaymentDetails != null)
			{
				foreach (DataRow row2 in dtTenderPaymentDetails.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[2])), 0, RuntimeHelpers.GetObjectValue(row2[2])), 0, TextCompare: false))
					{
						TenderPaymentDetails tenderPaymentDetails = new TenderPaymentDetails();
						TenderPaymentDetails tenderPaymentDetails2 = tenderPaymentDetails;
						tenderPaymentDetails2.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						tenderPaymentDetails2.TenderId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2[0]));
						tenderPaymentDetails2.TenderAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row2[2]));
						tenderPaymentDetails2.RefNo = Convert.ToString(RuntimeHelpers.GetObjectValue(row2[3]));
						tenderPaymentDetails2.CardNo = row2["CardNo"].ToString();
						tenderPaymentDetails2.CardHolderName = row2["CardHolderName"].ToString();
						tenderPaymentDetails2 = null;
						customerAlteration.ListOfTenderPaymentDetails.Add(tenderPaymentDetails);
					}
				}
			}
			customerAlteration.SaleComments = txtPaymentComments.Text;
			customerAlteration = null;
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
			if (_intPKID != 0)
			{
				string strSql = "select * from tblSalesAdvanceOrders where Sale_ID = " + Conversions.ToString(_intPKID) + " and Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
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
		bool flag = false;
		CommonDAL commonDAL = new CommonDAL();
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpOrderDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				txtRefNo.Text = Conversions.ToString(GetNewRefNo());
			}
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPayment.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPayment.Text, "-", TextCompare: false) == 0))
				{
					txtPayment.Text = Conversions.ToString(0.0);
				}
				if (DateTime.Compare(dtpDeliveryDate.Value.Date, dtpOrderDate.Value.Date) < 0)
				{
					dtpDeliveryDate.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeliveryDtCntLesThnOrdDt"));
					return false;
				}
				if (((uint)((dtpTryDate.Checked && Information.IsDate(dtpTryDate.Value)) ? 1 : 0) & (((DateTime.Compare(dtpTryDate.Value.Date, dtpDeliveryDate.Value.Date) > 0) | (DateTime.Compare(dtpTryDate.Value.Date, dtpOrderDate.Value.Date) < 0)) ? 1u : 0u)) != 0)
				{
					dtpTryDate.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTryDateValidation"));
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomer.Text, string.Empty, TextCompare: false) == 0)
				{
					txtCustomer.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPhone.Text, string.Empty, TextCompare: false) == 0)
				{
					txtPhone.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPhoneRequired"));
					return false;
				}
				if (optLayway.Checked)
				{
					if (optCreditCard.Checked && ddlCreditCard.SelectedIndex == 0)
					{
						ddlCreditCard.Focus();
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMustSelectCC"));
						return false;
					}
				}
				else if (optAdvanceOrder.Checked && optCreditCard.Checked && ddlCreditCard.SelectedIndex == 0)
				{
					ddlCreditCard.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMustSelectCC"));
					return false;
				}
			}
			if (Mode != global::Utility.Utility.EnumDataMode.New || commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
			{
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 || commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
			{
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
			ByPassUserId = 0;
			if (((Mode == global::Utility.Utility.EnumDataMode.New && Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Advance_Order_Limit")) > 0) ? true : false) && Convert.ToDouble(txtPayment.Text) < Convert.ToDouble(txtTotal.Text) * (double)Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Advance_Order_Limit")) / 100.0)
			{
				if (mobjControlList["btnAdvOrderSecOff"] == null)
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnforceAdvanceOrderlimit1") + global::Utility.Utility.GetSystemConfigurationValue("Advance_Order_Limit") + ModUtlGlobalFunctions.GetMessageString("gMsgEnforceAdvanceOrderlimit2") + ", do you want to avail super user authority to bypass this security?", MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						frmSkipLimitOfCustomerAdvOrder frmSkipLimitOfCustomerAdvOrder2 = new frmSkipLimitOfCustomerAdvOrder();
						frmSkipLimitOfCustomerAdvOrder2.isValidPinCode = false;
						frmSkipLimitOfCustomerAdvOrder2.Tag = "frmSalesAndReturns";
						frmSkipLimitOfCustomerAdvOrder2.StartPosition = FormStartPosition.CenterParent;
						frmSkipLimitOfCustomerAdvOrder2.ShowDialog();
						ByPassUserId = frmSkipLimitOfCustomerAdvOrder2.ByPassUserId;
					}
				}
				else
				{
					DialogResult dialogResult2 = DialogResult.Yes;
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnforceAdvanceOrderlimit1") + global::Utility.Utility.GetSystemConfigurationValue("Advance_Order_Limit") + ModUtlGlobalFunctions.GetMessageString("gMsgEnforceAdvanceOrderlimit2") + ", do you still want to proceed this order?", MessageBoxDefaultButton.Button1);
					if (dialogResult2 == DialogResult.No)
					{
						return false;
					}
					ByPassUserId = ModUtlVariables.gObjUserInfo.UserID;
				}
				if (ByPassUserId == 0)
				{
					return false;
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0)
			{
				serverDateTime = CBOCollectionDAL.GetServerDateTime();
				serverDateTime = Conversions.ToDate(Strings.Format(serverDateTime, "dd/MMM/yyyy hh:mm:ss tt"));
				if (!commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
				{
				}
			}
			if (rdbDelivered.Checked & (Conversions.ToDouble(txtBalance.Text) > 0.0))
			{
				double adjustment = _Adjustment;
				double num = Conversions.ToDouble(Strings.Format(Math.Round(Conversion.Val(txtBalance.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				double num2 = Conversions.ToDouble(Strings.Format(Math.Round(Conversion.Val(txtPayment.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				double value = num2 - num;
				double num3 = Conversions.ToDouble(Strings.Format(Math.Round(value, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				if (num3 != 0.0)
				{
					if (!AllowOrderDeliveryWOPayment)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSpecialOrderRemainigBalanceValidation"));
						txtPayment.Focus();
						return false;
					}
					Validationresult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAllowOrderWOPayment"), MessageBoxDefaultButton.Button1);
					if (Validationresult == DialogResult.No)
					{
						txtPayment.Focus();
						return false;
					}
				}
			}
			if ((rdbOpen.Checked | rdbTimeBarred.Checked) && ((Math.Abs(Convert.ToDouble(txtPayment.Text)) > Math.Abs(Convert.ToDouble(txtTotal.Text))) | (Convert.ToDouble(txtBalance.Text) < 0.0)))
			{
				txtPayment.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstradvanceamount"));
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "POS is closed before the requested Transaction Date", TextCompare: false) == 0)
			{
				FillModelForTechnicalDetails();
			}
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
			lnkCustomDetails_LinkClicked(null, null);
			grdCustomDetails.Hide();
			TextBox textBox = txtDescription;
			System.Drawing.Size size = new System.Drawing.Size(488, 230);
			textBox.Size = size;
			lnkCustomDetails.Show();
			intPKID = 0;
			txtRefNo.Text = Conversions.ToString(GetNewRefNo());
			txtPhone.Text = string.Empty;
			txtAddress.Text = string.Empty;
			txtCustomer.Text = string.Empty;
			dtpOrderDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpTryDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpDeliveryDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
			optCash.Checked = true;
			txtDescription.Text = string.Empty;
			txtPayment.Text = string.Empty;
			txtPaid.Text = Conversions.ToString(0);
			txtBalance.Text = Conversions.ToString(0);
			txtTotal.Text = Conversions.ToString(0);
			dtpTryDate.Checked = false;
			txtCustomer.Text = "";
			grdDetailEntry.DataSource = null;
			txtCancelAmount.Text = Conversions.ToString(0.0);
			txtRemarks.Text = string.Empty;
			rdbOpen.Checked = true;
			optAdvanceOrder.Checked = true;
			rdbOpen.Enabled = true;
			rdbDelivered.Enabled = true;
			rdbTimeBarred.Enabled = true;
			rdbCancel.Enabled = true;
			btnUpdateTechnicalDetails.Visible = false;
			optAdvanceOrder.Enabled = true;
			optLayway.Enabled = true;
			rdbCompleted.Enabled = true;
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			ByPassUserId = 0;
			dtTenderPaymentDetails = null;
			isMultiPaymentSaveClick = false;
			tendorCashAmt = 0.0;
			tendorCreditAmt = 0.0;
			txtPaymentComments.Text = string.Empty;
			Adjustment = 0.0;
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
				if (ModUtlVariables.gblnShowSaveConfirmationMessages & (Validationresult == DialogResult.No))
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					Close();
				}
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

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Update"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					Close();
				}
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
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public object GetCustomOrderDetail(int RefNo, int ShopID)
	{
		try
		{
			DataTable allCustomFields = new CustomerAlterationDAL().GetAllCustomFields(RefNo, ShopID);
			grdCustomDetails.DataSource = allCustomFields;
			grdCustomDetails.RetrieveStructure();
			ApplyCustomDetailsGirdSettings();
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

	private void lnkCustomDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			TextBox textBox = txtDescription;
			System.Drawing.Size size = new System.Drawing.Size(250, 230);
			textBox.Size = size;
			GridEX gridEX = grdCustomDetails;
			size = new System.Drawing.Size(240, 230);
			gridEX.Size = size;
			grdCustomDetails.Visible = true;
			DataTable customDetails = new CustomerAlterationDAL().GetCustomDetails();
			customDetails.Columns.Add("Text");
			grdCustomDetails.DataSource = customDetails;
			grdCustomDetails.RetrieveStructure();
			ApplyCustomDetailsGirdSettings();
			lnkCustomDetails.Hide();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyCustomDetailsGirdSettings(string Condition = "")
	{
		try
		{
			grdCustomDetails.RootTable.Columns[0].Visible = false;
			grdCustomDetails.RootTable.Columns[3].Visible = false;
			grdCustomDetails.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdCustomDetails.RootTable.Columns[4].MaxLength = 250;
			if (grdCustomDetails.RootTable.Groups.Count == 0)
			{
				GridEXColumn column = grdCustomDetails.RootTable.Columns[2];
				GridEXGroup gridEXGroup = new GridEXGroup(column, Janus.Windows.GridEX.SortOrder.Ascending);
				grdCustomDetails.RootTable.Groups.Add(gridEXGroup);
				grdCustomDetails.RootTable.Columns[2].HideWhenGrouped = InheritableBoolean.True;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmLaywaymgmt_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			FillCombos();
			if (optMultiPaym.Checked)
			{
				txtPayment.Enabled = false;
			}
			if (Conversions.ToBoolean(IsUpdateMode))
			{
				btnCancel.Enabled = false;
				btnSave.Enabled = false;
				if (rdbOpen.Enabled | rdbCompleted.Enabled)
				{
					btnUpdate.Enabled = true;
				}
				TabOrderSearch.TabPages.Remove(TabPage1);
				TextBox textBox = txtDescription;
				System.Drawing.Size size = new System.Drawing.Size(250, 230);
				textBox.Size = size;
				GridEX gridEX = grdCustomDetails;
				size = new System.Drawing.Size(240, 230);
				gridEX.Size = size;
				optAdvanceOrder.Enabled = false;
				optLayway.Enabled = false;
				txtCancelAmount.Enabled = false;
			}
			else
			{
				btnCancel.Enabled = true;
				btnSave.Enabled = true;
				btnUpdate.Enabled = false;
				if (!TabOrderSearch.Contains(TabPage1))
				{
					TabOrderSearch.TabPages.Add(TabPage1);
				}
				if ((rdbCancel.Checked && rdbCancel.Enabled) ? true : false)
				{
					txtCancelAmount.Enabled = true;
				}
				else
				{
					txtCancelAmount.Enabled = false;
				}
			}
			if (Versioned.IsNumeric(txtPayment.Text.Trim()))
			{
				txtBalance.Text = Strings.Format(Math.Round(Conversion.Val(Conversions.ToDouble(txtTotal.Text.Replace(",", "")) - Conversions.ToDouble(txtPaid.Text)) - Conversions.ToDouble(txtPayment.Text), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			optCredit.Enabled = MyProject.Forms.frmSaleAndReturn.optCredit.Enabled;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optCredit_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			RadioButton radioButton = (RadioButton)sender;
			if (radioButton.Checked)
			{
				radioButton.Font = new Font(optCredit.Font.FontFamily, optCredit.Font.Size, FontStyle.Bold);
			}
			else
			{
				radioButton.Font = new Font(optCredit.Font.FontFamily, optCredit.Font.Size, FontStyle.Regular);
			}
			if (optCreditCard.Checked | optCashAndCredit.Checked)
			{
				ddlCreditCard.Enabled = true;
				if (ddlCreditCard.SelectedIndex == 0)
				{
					ddlCreditCard.SelectedIndex = 1;
				}
			}
			else
			{
				ddlCreditCard.Enabled = false;
			}
			if (optCash.Checked & (ddlCreditCard.SelectedIndex > 0))
			{
				ddlCreditCard.SelectedIndex = 0;
			}
			GroupBox1.Visible = false;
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
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ReSetControls();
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
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private string GetOrderStatus()
	{
		try
		{
			if (rdbOpen.Checked)
			{
				return "Open";
			}
			if (rdbDelivered.Checked)
			{
				return "Delivered";
			}
			if (rdbTimeBarred.Checked)
			{
				return "Time Barred";
			}
			if (rdbCancel.Checked)
			{
				return "Cancelled";
			}
			if (rdbCompleted.Checked)
			{
				return "Completed";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		string result = default(string);
		return result;
	}

	private int GetNewRefNo()
	{
		try
		{
			CustomerAlterationDAL customerAlterationDAL = new CustomerAlterationDAL();
			return customerAlterationDAL.GetNextRefNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillModelForTechnicalDetails()
	{
		try
		{
			mobjModel = new CustomerAlteration();
			CustomerAlteration customerAlteration = mobjModel;
			customerAlteration.OrderAltrationID = _intPKID;
			customerAlteration.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerAlteration.Comments = txtDescription.Text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customerAlteration.Comments, string.Empty, TextCompare: false) == 0)
			{
				customerAlteration.Comments = "";
			}
			customerAlteration.ActivityLog.LogGroup = "Shop Activities";
			customerAlteration.ActivityLog.ScreenTitle = "Order And Alteration";
			customerAlteration.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customerAlteration.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			if (grdCustomDetails.RecordCount > 0)
			{
				DataTable dataTable = (DataTable)grdCustomDetails.DataSource;
				dataTable.AcceptChanges();
				foreach (DataRow row in dataTable.Rows)
				{
					CustomOrderDetailsDtItems customOrderDetailsDtItems = new CustomOrderDetailsDtItems();
					CustomOrderDetailsDtItems customOrderDetailsDtItems2 = customOrderDetailsDtItems;
					customOrderDetailsDtItems2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					customOrderDetailsDtItems2.CustomFieldID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[0].ToString(), string.Empty, TextCompare: false) == 0, 0, Conversion.Val(row[0].ToString())));
					customOrderDetailsDtItems2.Text = row[4].ToString();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customOrderDetailsDtItems2.Text, null, TextCompare: false) == 0)
					{
						customOrderDetailsDtItems2.Text = "";
					}
					customOrderDetailsDtItems2.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					customOrderDetailsDtItems2.ActivityLog.ScreenTitle = Text;
					customOrderDetailsDtItems2.ActivityLog.LogGroup = "Shop Activities";
					customOrderDetailsDtItems2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					customOrderDetailsDtItems2 = null;
					customerAlteration.Listoforders.Add(customOrderDetailsDtItems);
				}
			}
			customerAlteration = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		try
		{
			chkShowOpenOrder.Checked = false;
			ddlSearchStatus.SelectedIndex = 0;
			txtRange1.Text = string.Empty;
			txtRange2.Text = string.Empty;
			optSearchNewOrder.Checked = true;
			dtpSearchStartDate.Value = DateAndTime.Now.Date;
			dtpSearchEndDate.Value = DateAndTime.Now.Date;
			optSearchAllDates.Checked = false;
			optSearchLayway.Checked = false;
			optDelivered.Checked = false;
			optUnDelivered.Checked = false;
			optAllDO.Checked = false;
			optDeliveryDates.Checked = false;
			optSearchAllDates.Checked = false;
			optSearchOrderDates.Checked = false;
			optTryDates.Checked = false;
			grdAllRecords.DataSource = null;
			grdAllRecords.RetrieveStructure();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			string text = " Where 1=1 ";
			if (DateTime.Compare(dtpSearchStartDate.Value.Date, dtpSearchEndDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateLessEqlFromDate"));
				return;
			}
			if (optSearchLayway.Checked)
			{
				text += " AND ref_type = 'Layway'";
			}
			else if (optSearchNewOrder.Checked)
			{
				text += " AND ref_type = 'AdvanceOrder'";
			}
			if ((txtRange1.Text.Length > 0) & (txtRange2.Text.Length > 0))
			{
				text = text + " AND sale_id Between " + txtRange1.Text + " and " + txtRange2.Text;
			}
			else if (txtRange1.Text.Length > 0)
			{
				text = text + " AND sale_id = " + txtRange1.Text;
			}
			if (!optSearchAllDates.Checked)
			{
				if (optSearchOrderDates.Checked)
				{
					if (Information.IsDate(dtpSearchStartDate.Value.Date) & Information.IsDate(dtpSearchEndDate.Value.Date))
					{
						text = text + " AND REPLACE(CONVERT(VARCHAR(11),order_date, 106),' ', '/') Between Convert(DateTime,'" + Strings.Format(dtpSearchStartDate.Value.Date, "dd/MMM/yyyy") + "', 108) and CONVERT(DATETIME,'" + Strings.Format(dtpSearchEndDate.Value.Date, "dd/MMM/yyyy") + "', 108)";
					}
				}
				else if (optTryDates.Checked)
				{
					if (Information.IsDate(dtpSearchStartDate.Value.Date) & Information.IsDate(dtpSearchEndDate.Value.Date))
					{
						text = text + " AND REPLACE(CONVERT(VARCHAR(11),Try_Date, 106),' ', '/') Between Convert(DateTime,'" + Strings.Format(dtpSearchStartDate.Value.Date, "dd/MMM/yyyy") + "', 108) and CONVERT(DATETIME,'" + Strings.Format(dtpSearchEndDate.Value.Date, "dd/MMM/yyyy") + "', 108)";
					}
				}
				else if (optDeliveryDates.Checked && (Information.IsDate(dtpSearchStartDate.Value.Date) & Information.IsDate(dtpSearchEndDate.Value.Date)))
				{
					text = text + " AND REPLACE(CONVERT(VARCHAR(11),delivery_date, 106),' ', '/') Between Convert(DateTime,'" + Strings.Format(dtpSearchStartDate.Value.Date, "dd/MMM/yyyy") + "', 108) and CONVERT(DATETIME,'" + Strings.Format(dtpSearchEndDate.Value.Date, "dd/MMM/yyyy") + "', 108)";
				}
			}
			else
			{
				text = text + " AND (REPLACE(CONVERT(VARCHAR(11),order_date, 106),' ', '/') Between Convert(DateTime,'" + Strings.Format(dtpSearchStartDate.Value.Date, "dd/MMM/yyyy") + "', 108) and CONVERT(DATETIME,'" + Strings.Format(dtpSearchEndDate.Value.Date, "dd/MMM/yyyy") + "', 108) OR REPLACE(CONVERT(VARCHAR(11),Try_Date, 106),' ', '/') Between Convert(DateTime,'" + Strings.Format(dtpSearchStartDate.Value.Date, "dd/MMM/yyyy") + "', 108) and CONVERT(DATETIME,'" + Strings.Format(dtpSearchEndDate.Value.Date, "dd/MMM/yyyy") + "', 108) OR REPLACE(CONVERT(VARCHAR(11),delivery_date, 106),' ', '/') Between Convert(DateTime,'" + Strings.Format(dtpSearchStartDate.Value.Date, "dd/MMM/yyyy") + "', 108) and CONVERT(DATETIME,'" + Strings.Format(dtpSearchEndDate.Value.Date, "dd/MMM/yyyy") + "', 108))";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSearchStatus.Text, "Closed", TextCompare: false) == 0)
			{
				text += " AND Status  ='Delivered' ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSearchStatus.Text, "Open", TextCompare: false) == 0)
			{
				text += " AND Status  ='Open' ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSearchStatus.Text, "Time Barred", TextCompare: false) == 0)
			{
				text += " AND Status  ='Time Barred' ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSearchStatus.Text, "Cancel", TextCompare: false) == 0)
			{
				text += " AND Status  ='Cancelled' ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSearchStatus.Text, "Completed", TextCompare: false) == 0)
			{
				text += " AND Status  ='Completed' ";
			}
			if (optDelivered.Checked)
			{
				text += " and delivery_date is not null";
			}
			else if (optUnDelivered.Checked)
			{
				text += " and delivery_date is null";
			}
			text = text + " AND sales.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			text = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(MemberId, 0, TextCompare: false)) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " And member_id =  '", MemberId), "' ")) : (text + " And cust_name =  '" + txtCustomer.Text + "' "));
			string text2 = "Select sales.sale_id as [Ref No], sales.shop_id, sales.order_date as [Order Date], sales.try_date as [Try Date], sales.delivery_date as [Delivery Date], sales.cust_name as Customer, sales.customer_address as [Customer Address], sales.customer_contact_no as [Customer Number], sales.NT_amount as [Total Amount], sales.ref_type as [Ref Type],sales.status as Status, sales.SaleOrderTechnicalDetail as [Technical Detail], credit.field_name as [Credit Card Company], cancel_amount as [Cancel Amount], saleorderRemarks as [Remarks] from tblSalesAdvanceOrders as sales left join tbldefcreditcards as credit on sales.credit_card_id=credit.credit_card_id ";
			text2 += text;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
			sqlDataAdapter.Fill(dataTable);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	private void grdAllRecords_Load()
	{
		if (grdAllRecords.RootTable == null)
		{
			return;
		}
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
					return;
				}
				string[] array = grdAllRecords.GetValue(5).ToString().Split(',');
				if (array.Length > 1)
				{
					txtCustomer.Text = array[1];
				}
				else
				{
					txtCustomer.Text = array[0];
				}
				txtRefNo.Text = grdAllRecords.GetValue(0).ToString();
				txtAddress.Text = grdAllRecords.GetValue(6).ToString();
				txtPhone.Text = grdAllRecords.GetValue(7).ToString();
				txtDescription.Text = grdAllRecords.GetValue(11).ToString();
				mintPkId = Conversions.ToInteger(grdAllRecords.GetValue(0));
				intShopID = Conversions.ToInteger(grdAllRecords.GetValue(1));
				SetCustomDetails(mintPkId, intShopID);
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void TabPgNewOrderAlteration_Click(object sender, EventArgs e)
	{
	}

	public void SetCustomDetails(int pk_id, int shop_id)
	{
		try
		{
			DataTable customFieldsDetail = new SaleAndReturnDAL().GetCustomFieldsDetail(pk_id, shop_id);
			grdCustomDetails.DataSource = customFieldsDetail;
			grdCustomDetails.RetrieveStructure();
			ApplyCustomDetailsGirdSettings();
			grdCustomDetails.Show();
			lnkCustomDetails.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ShowDataInControls(DataRow dr)
	{
		try
		{
			ReSetControls();
			txtRefNo.Text = dr["Invoice #"].ToString();
			_intPKID = Convert.ToInt32(txtRefNo.Text);
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Order Date"])))
			{
				dtpOrderDate.Value = DateTime.Today.Date;
			}
			else
			{
				dtpOrderDate.Value = Conversions.ToDate(dr["Order Date"]);
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Customer Name"])))
			{
				txtCustomer.Text = "";
			}
			else
			{
				txtCustomer.Text = Conversions.ToString(dr["Customer Name"]);
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Contact No"])))
			{
				txtPhone.Text = "";
			}
			else
			{
				txtPhone.Text = Conversions.ToString(dr["Contact No"]);
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Customer Address"])))
			{
				txtAddress.Text = "";
			}
			else
			{
				txtAddress.Text = dr["Customer Address"].ToString();
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Try Date"])))
			{
				dtpTryDate.Checked = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["Try Date"], dtpTryDate.MinDate, TextCompare: false))
			{
				dtpTryDate.Checked = false;
			}
			else
			{
				dtpTryDate.Value = Conversions.ToDate(dr["Try Date"]);
				dtpTryDate.Checked = true;
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Delivery Date"])))
			{
				dtpDeliveryDate.Value = DateTime.Today.Date;
			}
			else
			{
				dtpDeliveryDate.Value = Conversions.ToDate(dr["Delivery Date"]);
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Technical Details"])))
			{
				txtDescription.Text = "";
			}
			else
			{
				txtDescription.Text = dr["Technical Details"].ToString();
			}
			txtTotal.Text = dr["Net Total"].ToString();
			txtPaid.Text = dr["Amount Paid"].ToString();
			_Adjustment = Conversions.ToDouble(dr["AdjustedAmount"].ToString());
			switch (dr["status"].ToString())
			{
			case "Open":
				rdbOpen.Checked = true;
				break;
			case "Delivered":
				rdbDelivered.Checked = true;
				break;
			case "Time Barred":
				rdbTimeBarred.Checked = true;
				break;
			case "Cancelled":
				rdbCancel.Checked = true;
				break;
			case "Completed":
				rdbCompleted.Checked = true;
				break;
			}
			if (!rdbOpen.Checked & !rdbCompleted.Checked)
			{
				btnUpdateTechnicalDetails.Visible = true;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else
			{
				btnUpdateTechnicalDetails.Visible = false;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Status Date"])))
			{
				dtpClosingDate.Value = DateTime.Today.Date;
			}
			else
			{
				dtpClosingDate.Value = Conversions.ToDate(dr["Status Date"]);
			}
			txtRemarks.Text = dr["Remarks"].ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dr["Ref Type"].ToString(), "AdvanceOrder", TextCompare: false) == 0)
			{
				optAdvanceOrder.Checked = true;
			}
			else
			{
				optLayway.Checked = true;
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Balance"])))
			{
				txtBalance.Text = "0.0";
			}
			else
			{
				txtBalance.Text = Conversions.ToString(dr["Balance"]);
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr["Cancel Amount"])))
			{
				txtCancelAmount.Text = "0.0";
			}
			else
			{
				txtCancelAmount.Text = dr["Cancel Amount"].ToString();
			}
			SetCustomDetails(_intPKID, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			FillModel();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (LikeOperator.LikeString(Conversions.ToString(e.KeyChar), "-", CompareMethod.Binary) | Versioned.IsNumeric(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0) | char.IsControl(e.KeyChar))
			{
				e.Handled = false;
			}
			else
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

	private void txtPayment_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPayment.Text.Trim(), "", TextCompare: false) == 0)
			{
				txtPayment.Text = Conversions.ToString(0);
			}
			else if (Versioned.IsNumeric(txtPayment.Text.Trim()))
			{
				txtBalance.Text = Strings.Format(Math.Round(Conversion.Val(Conversions.ToDouble(txtTotal.Text.Replace(",", "")) - Conversions.ToDouble(txtPaid.Text)) - Conversions.ToDouble(txtPayment.Text), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void rdbCancel_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtCancelAmount.Enabled = true;
			txtPayment.Text = Conversions.ToString(0);
			txtPayment.Enabled = false;
			dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdbDelivered_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtPayment.Enabled = true;
			txtCancelAmount.Text = Conversions.ToString(0);
			txtCancelAmount.Enabled = false;
			optCredit.Visible = rdbDelivered.Checked;
			dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdbTimeBarred_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtPayment.Enabled = true;
			txtCancelAmount.Text = Conversions.ToString(0);
			txtCancelAmount.Enabled = false;
			dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdbOpen_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtPayment.Enabled = true;
			txtCancelAmount.Enabled = false;
			txtCancelAmount.Text = Conversions.ToString(0);
			dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCancelAmount_TextChanged(object sender, EventArgs e)
	{
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			TabOrderSearch.SelectTab(0);
			TextBox textBox = txtDescription;
			System.Drawing.Size size = new System.Drawing.Size(250, 230);
			textBox.Size = size;
			GridEX gridEX = grdCustomDetails;
			size = new System.Drawing.Size(240, 230);
			gridEX.Size = size;
			grdAllRecords_Load();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtPayment_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "0", TextCompare: false) == 0)) & (txtPayment.Text.Length == 0))
		{
			txtPayment.Text = "0.";
			e.Handled = true;
			txtPayment.Select(txtPayment.Text.Length, 0);
			return;
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & !txtPayment.Text.Contains("."))
		{
			e.Handled = false;
			return;
		}
		if (Convert.ToDouble(txtBalance.Text) < 0.0)
		{
			if ((txtPayment.Text.Length == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "-", TextCompare: false) == 0) ? true : false)
			{
				e.Handled = false;
				return;
			}
			if ((txtPayment.SelectionLength == txtPayment.Text.Length && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) == 0) ? true : false)
			{
				e.Handled = false;
				return;
			}
		}
		if (!char.IsDigit(e.KeyChar) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) != 0) & !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void txtCancelAmount_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsControl(e.KeyChar) & !char.IsDigit(e.KeyChar) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.KeyChar.ToString(), ".", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) != 0))
			{
				e.Handled = true;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) == 0) & (txtCancelAmount.Text.Length > 0))
			{
				e.Handled = true;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.KeyChar.ToString(), ".", TextCompare: false) == 0) & (txtCancelAmount.Text.IndexOf(".") > -1))
			{
				e.Handled = true;
			}
			if ((txtCancelAmount.SelectionLength == txtCancelAmount.Text.Length && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.KeyChar.ToString(), "-", TextCompare: false) == 0) ? true : false)
			{
				e.Handled = false;
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "0", TextCompare: false) == 0)) & (txtCancelAmount.Text.Length == 0))
			{
				txtCancelAmount.Text = "0.";
				txtCancelAmount.Select(txtCancelAmount.Text.Length, 0);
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

	private void btnUpdateTechnicalDetails_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable changes = ((DataTable)grdCustomDetails.DataSource).GetChanges(DataRowState.Modified);
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes && new SaleAndReturnDAL().UpdateTechnicalDetails(Convert.ToInt32(txtRefNo.Text), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, txtRemarks.Text, txtDescription.Text, changes))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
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

	private void grdCustomDetails_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), string.Empty, TextCompare: false) == 0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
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

	private void optLayway_CheckedChanged(object sender, EventArgs e)
	{
		if (optLayway.Checked)
		{
			rdbDelivered.Text = "Close";
			txtCancelAmount.Visible = true;
			rdbCancel.Visible = true;
			Label4.Visible = true;
			Label6.Visible = true;
			txtRemarks.Visible = true;
		}
		else
		{
			rdbCancel.Visible = true;
			Label4.Visible = true;
			txtCancelAmount.Visible = true;
			Label6.Visible = true;
			txtRemarks.Visible = true;
			rdbDelivered.Text = "Deliver";
		}
	}

	private void rdbCompleted_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtPayment.Enabled = true;
			txtCancelAmount.Text = Conversions.ToString(0);
			txtCancelAmount.Enabled = false;
			optCredit.Visible = false;
			dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optMultiPaym_CheckedChanged(object sender, EventArgs e)
	{
		if (optMultiPaym.Checked)
		{
			GroupBox1.Visible = true;
			txtPayment.Enabled = false;
		}
		else
		{
			GroupBox1.Visible = false;
			txtPayment.Enabled = true;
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
		frmPaymetOptions2.formLoadName = "CustomerAdvanceOrder";
		frmPaymetOptions2.ShowDialog();
		if (frmPaymetOptions2.DialogResult != DialogResult.Cancel)
		{
			tendorCashAmt = Conversions.ToDouble(frmPaymetOptions2.txtCashPayment.Text);
			tendorCreditAmt = Conversions.ToDouble(frmPaymetOptions2.txtCreditPayment.Text);
			txtPayment.Text = frmPaymetOptions2.TextBox1.Text;
			frmPaymetOptions2.formLoadName = " ";
		}
	}

	private void txtPayment_Leave(object sender, EventArgs e)
	{
		try
		{
			if (txtPayment.Text.Length != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPayment.Text, "-", TextCompare: false) == 0)
				{
					txtPayment.Text = Conversions.ToString(0.0);
				}
				if (Convert.ToDouble(txtPayment.Text) < 0.0 && Math.Abs(Convert.ToDouble(txtPayment.Text)) > Math.Abs(Convert.ToDouble(txtBalance.Text)))
				{
					txtPayment.Text = Conversions.ToString(0.0);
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

	private void Button2_Click(object sender, EventArgs e)
	{
		txtDescription.Text = string.Empty;
		if (grdCustomDetails.Visible)
		{
			DataTable customDetails = new CustomerAlterationDAL().GetCustomDetails();
			customDetails.Columns.Add("Text");
			grdCustomDetails.DataSource = customDetails;
			grdCustomDetails.RetrieveStructure();
			ApplyCustomDetailsGirdSettings();
		}
	}

	private void btnLoadPreviousTechincalDetail_Click(object sender, EventArgs e)
	{
		DataTable latestAdvanceOrderTechnicalDetail = new CustomerAlterationDAL().GetLatestAdvanceOrderTechnicalDetail(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(MemberId));
		if (latestAdvanceOrderTechnicalDetail.Rows.Count > 0)
		{
			txtDescription.Text = latestAdvanceOrderTechnicalDetail.Rows[0]["Technical Detail"].ToString();
			SetCustomDetails(Conversions.ToInteger(latestAdvanceOrderTechnicalDetail.Rows[0]["Sale_id"]), Conversions.ToInteger(latestAdvanceOrderTechnicalDetail.Rows[0]["Shop_id"].ToString()));
		}
	}
}
