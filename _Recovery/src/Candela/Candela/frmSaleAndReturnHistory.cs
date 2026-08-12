using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSaleAndReturnHistory : Form, IGeneral
{
	private enum EnumGridSearch
	{
		id,
		invoice_id,
		shop_id,
		Customer_id,
		Customer_code,
		Customer_name,
		Sale_Person_ID,
		Sale_Person_Code,
		Sale_person_name,
		Sale_Date,
		Invoice_no,
		Gross_total,
		Markt_Disc_Total,
		Adj_total,
		Net_total,
		Comments,
		Customer_Cash,
		Customer_Balance,
		Is_Credit_sale,
		Is_mix_sale,
		Cash_amnt,
		Card_amnt,
		VAT,
		Credit_card_id,
		Customer_Disc,
		Markt_Disc,
		Adjustment,
		Customer_shop_id,
		Invoice_Type,
		Qty,
		External_ref_id,
		Action,
		Shop_Name,
		POS,
		Action_date,
		ShowTagPrice
	}

	private enum EnumGridSaleItems
	{
		SrNo,
		SaleLineItemID,
		DiscountID,
		ProductItemID,
		ProductCode,
		ProductName,
		BatchNo,
		ConUnit,
		ConversionFactor,
		UnitRate,
		VAT,
		VatType,
		VatRatio,
		Qty,
		UnitDiscount,
		TotalDiscount,
		Total,
		DeleteButton,
		AvgCost,
		LineItem,
		CustDisc,
		Addtional_Vat_Percent,
		AdjustmentValue,
		MarketDiscValue,
		VatRate,
		VatValue,
		CustDiscValue,
		Total_WO_Vat,
		Addtional_Vat_value,
		VatChargedPerUnit,
		PriceIncludeVat
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabSaleAndReturn")]
	private TabControl _TabSaleAndReturn;

	[AccessedThroughProperty("TabPgSaleAndReturn")]
	private TabPage _TabPgSaleAndReturn;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpDateTime")]
	private GroupBox _grpDateTime;

	[AccessedThroughProperty("dtSaleTime")]
	private DateTimePicker _dtSaleTime;

	[AccessedThroughProperty("dtSaleDate")]
	private DateTimePicker _dtSaleDate;

	[AccessedThroughProperty("grpInvoice")]
	private GroupBox _grpInvoice;

	[AccessedThroughProperty("lblBalance")]
	private Label _lblBalance;

	[AccessedThroughProperty("lblCash")]
	private Label _lblCash;

	[AccessedThroughProperty("txtBalance")]
	private TextBox _txtBalance;

	[AccessedThroughProperty("txtCash")]
	private TextBox _txtCash;

	[AccessedThroughProperty("grpCustomerMember")]
	private GroupBox _grpCustomerMember;

	[AccessedThroughProperty("txtCustomer")]
	private uiCtrlCustomerCode _txtCustomer;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("grpComments")]
	private GroupBox _grpComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("grpPaymentMode")]
	private GroupBox _grpPaymentMode;

	[AccessedThroughProperty("ddlCreditCard")]
	private ComboBox _ddlCreditCard;

	[AccessedThroughProperty("optCreditCard")]
	private RadioButton _optCreditCard;

	[AccessedThroughProperty("optCashCredit")]
	private RadioButton _optCashCredit;

	[AccessedThroughProperty("optCredit")]
	private RadioButton _optCredit;

	[AccessedThroughProperty("optCash")]
	private RadioButton _optCash;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("lblPlus")]
	private Label _lblPlus;

	[AccessedThroughProperty("txtVATValue")]
	private TextBox _txtVATValue;

	[AccessedThroughProperty("txtadditionalVat")]
	private TextBox _txtadditionalVat;

	[AccessedThroughProperty("chkCPDiscount")]
	private CheckBox _chkCPDiscount;

	[AccessedThroughProperty("txtVAT")]
	private TextBox _txtVAT;

	[AccessedThroughProperty("lblVAT")]
	private Label _lblVAT;

	[AccessedThroughProperty("lblCustomerDiscount")]
	private Label _lblCustomerDiscount;

	[AccessedThroughProperty("chkMarketDiscount")]
	private CheckBox _chkMarketDiscount;

	[AccessedThroughProperty("txtNetTotal")]
	private TextBox _txtNetTotal;

	[AccessedThroughProperty("txtAdjustment")]
	private TextBox _txtAdjustment;

	[AccessedThroughProperty("lblNetGrossTotal")]
	private Label _lblNetGrossTotal;

	[AccessedThroughProperty("txtNetGrossTotal")]
	private TextBox _txtNetGrossTotal;

	[AccessedThroughProperty("lblNetTotal")]
	private Label _lblNetTotal;

	[AccessedThroughProperty("txtCustomerDiscount")]
	private TextBox _txtCustomerDiscount;

	[AccessedThroughProperty("lblAdjustment")]
	private Label _lblAdjustment;

	[AccessedThroughProperty("txtMarketingDiscount")]
	private TextBox _txtMarketingDiscount;

	[AccessedThroughProperty("lblGrossTotal")]
	private Label _lblGrossTotal;

	[AccessedThroughProperty("txtGrossTotal")]
	private TextBox _txtGrossTotal;

	[AccessedThroughProperty("grpSalePerson")]
	private GroupBox _grpSalePerson;

	[AccessedThroughProperty("txtEmployeeName")]
	private TextBox _txtEmployeeName;

	[AccessedThroughProperty("txtEmployeeCode")]
	private uiCtrlEmployeeCode _txtEmployeeCode;

	[AccessedThroughProperty("grpInvoiceNo")]
	private GroupBox _grpInvoiceNo;

	[AccessedThroughProperty("txtPOSInvoiceNo")]
	private TextBox _txtPOSInvoiceNo;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("grdSaleReturn")]
	private GridEX _grdSaleReturn;

	[AccessedThroughProperty("TabPgSearch")]
	private TabPage _TabPgSearch;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("grpBoxPrice")]
	private GroupBox _grpBoxPrice;

	[AccessedThroughProperty("txtTovalue")]
	private TextBox _txtTovalue;

	[AccessedThroughProperty("txtFromValue")]
	private TextBox _txtFromValue;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("dtpSearchTo")]
	private DateTimePicker _dtpSearchTo;

	[AccessedThroughProperty("dtpSearchFrom")]
	private DateTimePicker _dtpSearchFrom;

	[AccessedThroughProperty("grpProductCode")]
	private GroupBox _grpProductCode;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("txtSearchInvoiceNo")]
	private TextBox _txtSearchInvoiceNo;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("CboShop")]
	private ComboBox _CboShop;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("CboAction")]
	private ComboBox _CboAction;

	private NameValueCollection mobjControllist;

	private double percentvat;

	private int mIntMoveOnRow;

	private DataTable mobjDTSales;

	private DataTable mobjDTSaleItems;

	private DataTable mobjDTSaleItemsCopy;

	private int mintPkId;

	private int id;

	private bool PriceIncludeVat;

	private string DefaultSalesUnit;

	private bool DiscountFromTagPrice;

	private int shop_id;

	private bool ShowTagPrice;

	private double NetTotal;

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

	internal virtual TabControl TabSaleAndReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSaleAndReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSaleAndReturn = value;
		}
	}

	internal virtual TabPage TabPgSaleAndReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSaleAndReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSaleAndReturn = value;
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

	internal virtual GroupBox grpDateTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDateTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDateTime = value;
		}
	}

	internal virtual DateTimePicker dtSaleTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSaleTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtSaleTime = value;
		}
	}

	internal virtual DateTimePicker dtSaleDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSaleDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtSaleDate = value;
		}
	}

	internal virtual GroupBox grpInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvoice = value;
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

	internal virtual Label lblCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCash = value;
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

	internal virtual GroupBox grpCustomerMember
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerMember = value;
		}
	}

	internal virtual uiCtrlCustomerCode txtCustomer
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

	internal virtual GroupBox grpComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpComments = value;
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

	internal virtual GroupBox grpPaymentMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPaymentMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPaymentMode = value;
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
			_optCreditCard = value;
		}
	}

	internal virtual RadioButton optCashCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCashCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCashCredit = value;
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

	internal virtual TextBox txtVATValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVATValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVATValue = value;
		}
	}

	internal virtual TextBox txtadditionalVat
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtadditionalVat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtadditionalVat = value;
		}
	}

	internal virtual CheckBox chkCPDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCPDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCPDiscount = value;
		}
	}

	internal virtual TextBox txtVAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVAT = value;
		}
	}

	internal virtual Label lblVAT
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVAT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVAT = value;
		}
	}

	internal virtual Label lblCustomerDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerDiscount = value;
		}
	}

	internal virtual CheckBox chkMarketDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMarketDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMarketDiscount = value;
		}
	}

	internal virtual TextBox txtNetTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtNetTotal_TextChanged;
			if (_txtNetTotal != null)
			{
				_txtNetTotal.TextChanged -= value2;
			}
			_txtNetTotal = value;
			if (_txtNetTotal != null)
			{
				_txtNetTotal.TextChanged += value2;
			}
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

	internal virtual Label lblNetGrossTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNetGrossTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNetGrossTotal = value;
		}
	}

	internal virtual TextBox txtNetGrossTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetGrossTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetGrossTotal = value;
		}
	}

	internal virtual Label lblNetTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNetTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNetTotal = value;
		}
	}

	internal virtual TextBox txtCustomerDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerDiscount = value;
		}
	}

	internal virtual Label lblAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdjustment = value;
		}
	}

	internal virtual TextBox txtMarketingDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMarketingDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMarketingDiscount = value;
		}
	}

	internal virtual Label lblGrossTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGrossTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGrossTotal = value;
		}
	}

	internal virtual TextBox txtGrossTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGrossTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGrossTotal = value;
		}
	}

	internal virtual GroupBox grpSalePerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSalePerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSalePerson = value;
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
			_txtEmployeeCode = value;
		}
	}

	internal virtual GroupBox grpInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvoiceNo = value;
		}
	}

	internal virtual TextBox txtPOSInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPOSInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPOSInvoiceNo = value;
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

	internal virtual GridEX grdSaleReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSaleReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowLoadEventHandler value2 = grdSaleReturn_FormattingRow;
			if (_grdSaleReturn != null)
			{
				_grdSaleReturn.FormattingRow -= value2;
			}
			_grdSaleReturn = value;
			if (_grdSaleReturn != null)
			{
				_grdSaleReturn.FormattingRow += value2;
			}
		}
	}

	internal virtual TabPage TabPgSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSearch = value;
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

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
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
			EventHandler value2 = GridEX1_DoubleClick;
			if (_GridEX1 != null)
			{
				_GridEX1.DoubleClick -= value2;
			}
			_GridEX1 = value;
			if (_GridEX1 != null)
			{
				_GridEX1.DoubleClick += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxPrice = value;
		}
	}

	internal virtual TextBox txtTovalue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTovalue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTovalue = value;
		}
	}

	internal virtual TextBox txtFromValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFromValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFromValue = value;
		}
	}

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual DateTimePicker dtpSearchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchTo = value;
		}
	}

	internal virtual DateTimePicker dtpSearchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchFrom = value;
		}
	}

	internal virtual GroupBox grpProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProductCode = value;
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

	internal virtual GroupBox GroupBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox18 = value;
		}
	}

	internal virtual TextBox txtSearchInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchInvoiceNo = value;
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

	internal virtual ComboBox CboShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _CboShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CboShop = value;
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

	internal virtual ComboBox CboAction
	{
		[DebuggerNonUserCode]
		get
		{
			return _CboAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CboAction = value;
		}
	}

	public frmSaleAndReturnHistory()
	{
		base.KeyDown += frmSaleAndReturnHistory_KeyDown;
		base.Load += frmSaleAndReturnHistory_Load;
		__ENCAddToList(this);
		percentvat = 0.0;
		mIntMoveOnRow = -1;
		PriceIncludeVat = false;
		DefaultSalesUnit = string.Empty;
		DiscountFromTagPrice = false;
		ShowTagPrice = false;
		NetTotal = 0.0;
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
		this.TabSaleAndReturn = new System.Windows.Forms.TabControl();
		this.TabPgSaleAndReturn = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpDateTime = new System.Windows.Forms.GroupBox();
		this.dtSaleTime = new System.Windows.Forms.DateTimePicker();
		this.dtSaleDate = new System.Windows.Forms.DateTimePicker();
		this.grpInvoice = new System.Windows.Forms.GroupBox();
		this.lblBalance = new System.Windows.Forms.Label();
		this.lblCash = new System.Windows.Forms.Label();
		this.txtBalance = new System.Windows.Forms.TextBox();
		this.txtCash = new System.Windows.Forms.TextBox();
		this.grpCustomerMember = new System.Windows.Forms.GroupBox();
		this.txtCustomer = new Candela.uiCtrlCustomerCode();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.grpComments = new System.Windows.Forms.GroupBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.grpPaymentMode = new System.Windows.Forms.GroupBox();
		this.ddlCreditCard = new System.Windows.Forms.ComboBox();
		this.optCreditCard = new System.Windows.Forms.RadioButton();
		this.optCashCredit = new System.Windows.Forms.RadioButton();
		this.optCredit = new System.Windows.Forms.RadioButton();
		this.optCash = new System.Windows.Forms.RadioButton();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.lblPlus = new System.Windows.Forms.Label();
		this.txtVATValue = new System.Windows.Forms.TextBox();
		this.txtadditionalVat = new System.Windows.Forms.TextBox();
		this.chkCPDiscount = new System.Windows.Forms.CheckBox();
		this.txtVAT = new System.Windows.Forms.TextBox();
		this.lblVAT = new System.Windows.Forms.Label();
		this.lblCustomerDiscount = new System.Windows.Forms.Label();
		this.chkMarketDiscount = new System.Windows.Forms.CheckBox();
		this.txtNetTotal = new System.Windows.Forms.TextBox();
		this.txtAdjustment = new System.Windows.Forms.TextBox();
		this.lblNetGrossTotal = new System.Windows.Forms.Label();
		this.txtNetGrossTotal = new System.Windows.Forms.TextBox();
		this.lblNetTotal = new System.Windows.Forms.Label();
		this.txtCustomerDiscount = new System.Windows.Forms.TextBox();
		this.lblAdjustment = new System.Windows.Forms.Label();
		this.txtMarketingDiscount = new System.Windows.Forms.TextBox();
		this.lblGrossTotal = new System.Windows.Forms.Label();
		this.txtGrossTotal = new System.Windows.Forms.TextBox();
		this.grpSalePerson = new System.Windows.Forms.GroupBox();
		this.txtEmployeeName = new System.Windows.Forms.TextBox();
		this.txtEmployeeCode = new Candela.uiCtrlEmployeeCode();
		this.grpInvoiceNo = new System.Windows.Forms.GroupBox();
		this.txtPOSInvoiceNo = new System.Windows.Forms.TextBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.grdSaleReturn = new Janus.Windows.GridEX.GridEX();
		this.TabPgSearch = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.CboShop = new System.Windows.Forms.ComboBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.CboAction = new System.Windows.Forms.ComboBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.grpBoxPrice = new System.Windows.Forms.GroupBox();
		this.txtTovalue = new System.Windows.Forms.TextBox();
		this.txtFromValue = new System.Windows.Forms.TextBox();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.dtpSearchTo = new System.Windows.Forms.DateTimePicker();
		this.dtpSearchFrom = new System.Windows.Forms.DateTimePicker();
		this.grpProductCode = new System.Windows.Forms.GroupBox();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.txtSearchInvoiceNo = new System.Windows.Forms.TextBox();
		this.Panel1.SuspendLayout();
		this.TabSaleAndReturn.SuspendLayout();
		this.TabPgSaleAndReturn.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpDateTime.SuspendLayout();
		this.grpInvoice.SuspendLayout();
		this.grpCustomerMember.SuspendLayout();
		this.grpComments.SuspendLayout();
		this.grpPaymentMode.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.grpSalePerson.SuspendLayout();
		this.grpInvoiceNo.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSaleReturn).BeginInit();
		this.TabPgSearch.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.grpBoxPrice.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		this.grpProductCode.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(4, 559);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1024, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 2;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 3);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 58;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 3);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 59;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 3);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 56;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 3);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 60;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 3);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 55;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 3);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 61;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 3);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 54;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 3);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 62;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 3);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 4;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 3);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 5;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabSaleAndReturn.Controls.Add(this.TabPgSaleAndReturn);
		this.TabSaleAndReturn.Controls.Add(this.TabPgSearch);
		System.Windows.Forms.TabControl tabSaleAndReturn = this.TabSaleAndReturn;
		location = new System.Drawing.Point(4, 3);
		tabSaleAndReturn.Location = location;
		System.Windows.Forms.TabControl tabSaleAndReturn2 = this.TabSaleAndReturn;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSaleAndReturn2.Margin = margin;
		this.TabSaleAndReturn.Name = "TabSaleAndReturn";
		System.Windows.Forms.TabControl tabSaleAndReturn3 = this.TabSaleAndReturn;
		location = new System.Drawing.Point(0, 0);
		tabSaleAndReturn3.Padding = location;
		this.TabSaleAndReturn.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSaleAndReturn4 = this.TabSaleAndReturn;
		size = new System.Drawing.Size(1028, 553);
		tabSaleAndReturn4.Size = size;
		this.TabSaleAndReturn.TabIndex = 3;
		this.TabSaleAndReturn.TabStop = false;
		this.TabPgSaleAndReturn.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSaleAndReturn = this.TabPgSaleAndReturn;
		location = new System.Drawing.Point(4, 22);
		tabPgSaleAndReturn.Location = location;
		this.TabPgSaleAndReturn.Name = "TabPgSaleAndReturn";
		System.Windows.Forms.TabPage tabPgSaleAndReturn2 = this.TabPgSaleAndReturn;
		margin = new System.Windows.Forms.Padding(3);
		tabPgSaleAndReturn2.Padding = margin;
		System.Windows.Forms.TabPage tabPgSaleAndReturn3 = this.TabPgSaleAndReturn;
		size = new System.Drawing.Size(1020, 527);
		tabPgSaleAndReturn3.Size = size;
		this.TabPgSaleAndReturn.TabIndex = 0;
		this.TabPgSaleAndReturn.Text = "Sales and Returns";
		this.TabPgSaleAndReturn.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpDateTime);
		this.GroupBox1.Controls.Add(this.grpInvoice);
		this.GroupBox1.Controls.Add(this.grpCustomerMember);
		this.GroupBox1.Controls.Add(this.grpComments);
		this.GroupBox1.Controls.Add(this.grpPaymentMode);
		this.GroupBox1.Controls.Add(this.GroupBox10);
		this.GroupBox1.Controls.Add(this.grpSalePerson);
		this.GroupBox1.Controls.Add(this.grpInvoiceNo);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(997, 512);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpDateTime.Controls.Add(this.dtSaleTime);
		this.grpDateTime.Controls.Add(this.dtSaleDate);
		this.grpDateTime.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpDateTime;
		location = new System.Drawing.Point(94, 53);
		groupBox3.Location = location;
		this.grpDateTime.Name = "grpDateTime";
		System.Windows.Forms.GroupBox groupBox4 = this.grpDateTime;
		size = new System.Drawing.Size(229, 39);
		groupBox4.Size = size;
		this.grpDateTime.TabIndex = 17;
		this.grpDateTime.TabStop = false;
		this.grpDateTime.Text = "Date/Time";
		this.dtSaleTime.Enabled = false;
		this.dtSaleTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtSaleTime;
		location = new System.Drawing.Point(119, 15);
		dateTimePicker.Location = location;
		this.dtSaleTime.Name = "dtSaleTime";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtSaleTime;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker2.Size = size;
		this.dtSaleTime.TabIndex = 19;
		this.dtSaleTime.TabStop = false;
		this.dtSaleDate.Enabled = false;
		this.dtSaleDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtSaleDate;
		location = new System.Drawing.Point(5, 15);
		dateTimePicker3.Location = location;
		this.dtSaleDate.Name = "dtSaleDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtSaleDate;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker4.Size = size;
		this.dtSaleDate.TabIndex = 18;
		this.dtSaleDate.TabStop = false;
		this.grpInvoice.Controls.Add(this.lblBalance);
		this.grpInvoice.Controls.Add(this.lblCash);
		this.grpInvoice.Controls.Add(this.txtBalance);
		this.grpInvoice.Controls.Add(this.txtCash);
		this.grpInvoice.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpInvoice;
		location = new System.Drawing.Point(733, 295);
		groupBox5.Location = location;
		this.grpInvoice.Name = "grpInvoice";
		System.Windows.Forms.GroupBox groupBox6 = this.grpInvoice;
		size = new System.Drawing.Size(258, 86);
		groupBox6.Size = size;
		this.grpInvoice.TabIndex = 12;
		this.grpInvoice.TabStop = false;
		System.Windows.Forms.Label label = this.lblBalance;
		location = new System.Drawing.Point(6, 55);
		label.Location = location;
		this.lblBalance.Name = "lblBalance";
		System.Windows.Forms.Label label2 = this.lblBalance;
		size = new System.Drawing.Size(89, 15);
		label2.Size = size;
		this.lblBalance.TabIndex = 16;
		this.lblBalance.Text = "Balance";
		System.Windows.Forms.Label label3 = this.lblCash;
		location = new System.Drawing.Point(6, 19);
		label3.Location = location;
		this.lblCash.Name = "lblCash";
		System.Windows.Forms.Label label4 = this.lblCash;
		size = new System.Drawing.Size(89, 15);
		label4.Size = size;
		this.lblCash.TabIndex = 14;
		this.lblCash.Text = "C&ash";
		System.Windows.Forms.TextBox textBox = this.txtBalance;
		location = new System.Drawing.Point(101, 51);
		textBox.Location = location;
		this.txtBalance.MaxLength = 10;
		this.txtBalance.Name = "txtBalance";
		this.txtBalance.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtBalance;
		size = new System.Drawing.Size(145, 20);
		textBox2.Size = size;
		this.txtBalance.TabIndex = 17;
		this.txtBalance.Tag = "ReadOnly";
		this.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox3 = this.txtCash;
		location = new System.Drawing.Point(101, 15);
		textBox3.Location = location;
		this.txtCash.MaxLength = 10;
		this.txtCash.Name = "txtCash";
		this.txtCash.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtCash;
		size = new System.Drawing.Size(145, 20);
		textBox4.Size = size;
		this.txtCash.TabIndex = 15;
		this.txtCash.Tag = "";
		this.txtCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.grpCustomerMember.Controls.Add(this.txtCustomer);
		this.grpCustomerMember.Controls.Add(this.txtCustomerName);
		this.grpCustomerMember.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpCustomerMember;
		location = new System.Drawing.Point(220, 8);
		groupBox7.Location = location;
		this.grpCustomerMember.Name = "grpCustomerMember";
		System.Windows.Forms.GroupBox groupBox8 = this.grpCustomerMember;
		size = new System.Drawing.Size(498, 39);
		groupBox8.Size = size;
		this.grpCustomerMember.TabIndex = 4;
		this.grpCustomerMember.TabStop = false;
		this.grpCustomerMember.Text = "Customer/Member";
		this.txtCustomer.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomer.Alternate_Card_No = null;
		this.txtCustomer.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.txtCustomer;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.txtCustomer.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomer.Card_Status = false;
		this.txtCustomer.CustomerAddress = null;
		this.txtCustomer.CustomerCreditLimit = 0L;
		this.txtCustomer.CustomerID = 0;
		this.txtCustomer.CustomerName = null;
		this.txtCustomer.CustomerTypeID = 0;
		this.txtCustomer.DiscountPercentage = 0.0;
		this.txtCustomer.EnableSecurity = false;
		this.txtCustomer.FilterByShopID = 0;
		this.txtCustomer.HaveEndDate = false;
		this.txtCustomer.HelpKeyPressed = false;
		this.txtCustomer.isCreditAllow = false;
		this.txtCustomer.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj2 = this.txtCustomer;
		location = new System.Drawing.Point(6, 15);
		obj2.Location = location;
		this.txtCustomer.Min_PointFor_Redemption = 0;
		this.txtCustomer.MobilePhone = null;
		this.txtCustomer.Name = "txtCustomer";
		card_Cash_Discount = (this.txtCustomer.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomer.Pin_Code = null;
		this.txtCustomer.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.NewCards;
		this.txtCustomer.SelectedCustomerShopID = 0;
		this.txtCustomer.ShowAddCustomer = true;
		this.txtCustomer.ShowOnlyCreditCustomers = false;
		this.txtCustomer.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomer;
		size = new System.Drawing.Size(81, 20);
		obj3.Size = size;
		this.txtCustomer.TabIndex = 5;
		this.txtCustomer.Tag = null;
		this.txtCustomer.ValidateByIds = false;
		System.Windows.Forms.TextBox textBox5 = this.txtCustomerName;
		location = new System.Drawing.Point(93, 15);
		textBox5.Location = location;
		this.txtCustomerName.MaxLength = 50;
		this.txtCustomerName.Name = "txtCustomerName";
		this.txtCustomerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtCustomerName;
		size = new System.Drawing.Size(131, 20);
		textBox6.Size = size;
		this.txtCustomerName.TabIndex = 6;
		this.txtCustomerName.TabStop = false;
		this.txtCustomerName.Tag = "ReadOnly";
		this.grpComments.Controls.Add(this.txtComments);
		this.grpComments.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.grpComments;
		location = new System.Drawing.Point(226, 420);
		groupBox9.Location = location;
		this.grpComments.Name = "grpComments";
		System.Windows.Forms.GroupBox groupBox10 = this.grpComments;
		size = new System.Drawing.Size(209, 86);
		groupBox10.Size = size;
		this.grpComments.TabIndex = 48;
		this.grpComments.TabStop = false;
		this.grpComments.Text = "Com&ments";
		System.Windows.Forms.TextBox textBox7 = this.txtComments;
		location = new System.Drawing.Point(6, 14);
		textBox7.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		this.txtComments.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtComments;
		size = new System.Drawing.Size(197, 66);
		textBox8.Size = size;
		this.txtComments.TabIndex = 49;
		this.grpPaymentMode.Controls.Add(this.ddlCreditCard);
		this.grpPaymentMode.Controls.Add(this.optCreditCard);
		this.grpPaymentMode.Controls.Add(this.optCashCredit);
		this.grpPaymentMode.Controls.Add(this.optCredit);
		this.grpPaymentMode.Controls.Add(this.optCash);
		this.grpPaymentMode.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.grpPaymentMode;
		location = new System.Drawing.Point(9, 420);
		groupBox11.Location = location;
		this.grpPaymentMode.Name = "grpPaymentMode";
		System.Windows.Forms.GroupBox groupBox12 = this.grpPaymentMode;
		size = new System.Drawing.Size(211, 85);
		groupBox12.Size = size;
		this.grpPaymentMode.TabIndex = 26;
		this.grpPaymentMode.TabStop = false;
		this.grpPaymentMode.Text = "Payment Mode";
		this.ddlCreditCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlCreditCard.Enabled = false;
		this.ddlCreditCard.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlCreditCard;
		location = new System.Drawing.Point(109, 57);
		comboBox.Location = location;
		this.ddlCreditCard.Name = "ddlCreditCard";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlCreditCard;
		size = new System.Drawing.Size(97, 21);
		comboBox2.Size = size;
		this.ddlCreditCard.TabIndex = 32;
		this.optCreditCard.Enabled = false;
		System.Windows.Forms.RadioButton radioButton = this.optCreditCard;
		location = new System.Drawing.Point(9, 61);
		radioButton.Location = location;
		System.Windows.Forms.RadioButton radioButton2 = this.optCreditCard;
		margin = new System.Windows.Forms.Padding(0);
		radioButton2.Margin = margin;
		this.optCreditCard.Name = "optCreditCard";
		System.Windows.Forms.RadioButton radioButton3 = this.optCreditCard;
		size = new System.Drawing.Size(98, 17);
		radioButton3.Size = size;
		this.optCreditCard.TabIndex = 30;
		this.optCreditCard.TabStop = true;
		this.optCreditCard.Text = "Credi&t Card";
		this.optCreditCard.UseVisualStyleBackColor = true;
		this.optCashCredit.Enabled = false;
		System.Windows.Forms.RadioButton radioButton4 = this.optCashCredit;
		location = new System.Drawing.Point(9, 37);
		radioButton4.Location = location;
		System.Windows.Forms.RadioButton radioButton5 = this.optCashCredit;
		margin = new System.Windows.Forms.Padding(0);
		radioButton5.Margin = margin;
		this.optCashCredit.Name = "optCashCredit";
		System.Windows.Forms.RadioButton radioButton6 = this.optCashCredit;
		size = new System.Drawing.Size(116, 17);
		radioButton6.Size = size;
		this.optCashCredit.TabIndex = 29;
		this.optCashCredit.TabStop = true;
		this.optCashCredit.Text = "Cash && Credit";
		this.optCashCredit.UseVisualStyleBackColor = true;
		this.optCredit.Enabled = false;
		System.Windows.Forms.RadioButton radioButton7 = this.optCredit;
		location = new System.Drawing.Point(109, 15);
		radioButton7.Location = location;
		System.Windows.Forms.RadioButton radioButton8 = this.optCredit;
		margin = new System.Windows.Forms.Padding(0);
		radioButton8.Margin = margin;
		this.optCredit.Name = "optCredit";
		System.Windows.Forms.RadioButton radioButton9 = this.optCredit;
		size = new System.Drawing.Size(98, 17);
		radioButton9.Size = size;
		this.optCredit.TabIndex = 28;
		this.optCredit.TabStop = true;
		this.optCredit.Text = "Cr&edit";
		this.optCredit.UseVisualStyleBackColor = true;
		this.optCash.Checked = true;
		this.optCash.Enabled = false;
		System.Windows.Forms.RadioButton radioButton10 = this.optCash;
		location = new System.Drawing.Point(9, 15);
		radioButton10.Location = location;
		System.Windows.Forms.RadioButton radioButton11 = this.optCash;
		margin = new System.Windows.Forms.Padding(0);
		radioButton11.Margin = margin;
		this.optCash.Name = "optCash";
		System.Windows.Forms.RadioButton radioButton12 = this.optCash;
		size = new System.Drawing.Size(98, 17);
		radioButton12.Size = size;
		this.optCash.TabIndex = 27;
		this.optCash.TabStop = true;
		this.optCash.Text = "Cas&h";
		this.optCash.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.lblPlus);
		this.GroupBox10.Controls.Add(this.txtVATValue);
		this.GroupBox10.Controls.Add(this.txtadditionalVat);
		this.GroupBox10.Controls.Add(this.chkCPDiscount);
		this.GroupBox10.Controls.Add(this.txtVAT);
		this.GroupBox10.Controls.Add(this.lblVAT);
		this.GroupBox10.Controls.Add(this.lblCustomerDiscount);
		this.GroupBox10.Controls.Add(this.chkMarketDiscount);
		this.GroupBox10.Controls.Add(this.txtNetTotal);
		this.GroupBox10.Controls.Add(this.txtAdjustment);
		this.GroupBox10.Controls.Add(this.lblNetGrossTotal);
		this.GroupBox10.Controls.Add(this.txtNetGrossTotal);
		this.GroupBox10.Controls.Add(this.lblNetTotal);
		this.GroupBox10.Controls.Add(this.txtCustomerDiscount);
		this.GroupBox10.Controls.Add(this.lblAdjustment);
		this.GroupBox10.Controls.Add(this.txtMarketingDiscount);
		this.GroupBox10.Controls.Add(this.lblGrossTotal);
		this.GroupBox10.Controls.Add(this.txtGrossTotal);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox10;
		location = new System.Drawing.Point(729, 26);
		groupBox13.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox10;
		size = new System.Drawing.Size(258, 263);
		groupBox14.Size = size;
		this.GroupBox10.TabIndex = 33;
		this.GroupBox10.TabStop = false;
		this.lblPlus.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblPlus;
		location = new System.Drawing.Point(173, 142);
		label5.Location = location;
		this.lblPlus.Name = "lblPlus";
		System.Windows.Forms.Label label6 = this.lblPlus;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.lblPlus.TabIndex = 22;
		this.lblPlus.Text = "+";
		this.lblPlus.Visible = false;
		System.Windows.Forms.TextBox textBox9 = this.txtVATValue;
		location = new System.Drawing.Point(107, 140);
		textBox9.Location = location;
		this.txtVATValue.MaxLength = 10;
		this.txtVATValue.Name = "txtVATValue";
		this.txtVATValue.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtVATValue;
		size = new System.Drawing.Size(66, 20);
		textBox10.Size = size;
		this.txtVATValue.TabIndex = 21;
		this.txtVATValue.Tag = "ReadOnly";
		this.txtVATValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtVATValue.Visible = false;
		System.Windows.Forms.TextBox textBox11 = this.txtadditionalVat;
		location = new System.Drawing.Point(186, 140);
		textBox11.Location = location;
		this.txtadditionalVat.MaxLength = 10;
		this.txtadditionalVat.Name = "txtadditionalVat";
		this.txtadditionalVat.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtadditionalVat;
		size = new System.Drawing.Size(66, 20);
		textBox12.Size = size;
		this.txtadditionalVat.TabIndex = 20;
		this.txtadditionalVat.Tag = "ReadOnly";
		this.txtadditionalVat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtadditionalVat.Visible = false;
		this.chkCPDiscount.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkCPDiscount;
		location = new System.Drawing.Point(5, 168);
		checkBox.Location = location;
		System.Windows.Forms.CheckBox checkBox2 = this.chkCPDiscount;
		margin = new System.Windows.Forms.Padding(0);
		checkBox2.Margin = margin;
		this.chkCPDiscount.Name = "chkCPDiscount";
		System.Windows.Forms.CheckBox checkBox3 = this.chkCPDiscount;
		size = new System.Drawing.Size(98, 17);
		checkBox3.Size = size;
		this.chkCPDiscount.TabIndex = 12;
		this.chkCPDiscount.Text = "Cut-Piece Dist";
		this.chkCPDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox13 = this.txtVAT;
		location = new System.Drawing.Point(107, 140);
		textBox13.Location = location;
		this.txtVAT.MaxLength = 10;
		this.txtVAT.Name = "txtVAT";
		System.Windows.Forms.TextBox textBox14 = this.txtVAT;
		size = new System.Drawing.Size(145, 20);
		textBox14.Size = size;
		this.txtVAT.TabIndex = 11;
		this.txtVAT.Tag = "ReadOnly";
		this.txtVAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label7 = this.lblVAT;
		location = new System.Drawing.Point(6, 143);
		label7.Location = location;
		this.lblVAT.Name = "lblVAT";
		System.Windows.Forms.Label label8 = this.lblVAT;
		size = new System.Drawing.Size(98, 15);
		label8.Size = size;
		this.lblVAT.TabIndex = 10;
		this.lblVAT.Text = "VAT";
		System.Windows.Forms.Label label9 = this.lblCustomerDiscount;
		location = new System.Drawing.Point(6, 41);
		label9.Location = location;
		this.lblCustomerDiscount.Name = "lblCustomerDiscount";
		System.Windows.Forms.Label label10 = this.lblCustomerDiscount;
		size = new System.Drawing.Size(97, 15);
		label10.Size = size;
		this.lblCustomerDiscount.TabIndex = 2;
		this.lblCustomerDiscount.Text = "Customer Discount";
		this.chkMarketDiscount.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox4 = this.chkMarketDiscount;
		location = new System.Drawing.Point(3, 65);
		checkBox4.Location = location;
		this.chkMarketDiscount.Name = "chkMarketDiscount";
		System.Windows.Forms.CheckBox checkBox5 = this.chkMarketDiscount;
		size = new System.Drawing.Size(100, 17);
		checkBox5.Size = size;
		this.chkMarketDiscount.TabIndex = 4;
		this.chkMarketDiscount.Text = "M&kt Discount";
		this.chkMarketDiscount.UseVisualStyleBackColor = true;
		this.txtNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtNetTotal;
		location = new System.Drawing.Point(8, 191);
		textBox15.Location = location;
		this.txtNetTotal.MaxLength = 10;
		this.txtNetTotal.Multiline = true;
		this.txtNetTotal.Name = "txtNetTotal";
		System.Windows.Forms.TextBox textBox16 = this.txtNetTotal;
		size = new System.Drawing.Size(242, 62);
		textBox16.Size = size;
		this.txtNetTotal.TabIndex = 14;
		this.txtNetTotal.Tag = "ReadOnly";
		this.txtNetTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox17 = this.txtAdjustment;
		location = new System.Drawing.Point(107, 116);
		textBox17.Location = location;
		this.txtAdjustment.MaxLength = 10;
		this.txtAdjustment.Name = "txtAdjustment";
		this.txtAdjustment.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtAdjustment;
		size = new System.Drawing.Size(145, 20);
		textBox18.Size = size;
		this.txtAdjustment.TabIndex = 9;
		this.txtAdjustment.Tag = "";
		this.txtAdjustment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label11 = this.lblNetGrossTotal;
		location = new System.Drawing.Point(6, 93);
		label11.Location = location;
		this.lblNetGrossTotal.Name = "lblNetGrossTotal";
		System.Windows.Forms.Label label12 = this.lblNetGrossTotal;
		size = new System.Drawing.Size(89, 15);
		label12.Size = size;
		this.lblNetGrossTotal.TabIndex = 6;
		this.lblNetGrossTotal.Text = "Net Gross Total";
		System.Windows.Forms.TextBox textBox19 = this.txtNetGrossTotal;
		location = new System.Drawing.Point(107, 90);
		textBox19.Location = location;
		this.txtNetGrossTotal.MaxLength = 10;
		this.txtNetGrossTotal.Name = "txtNetGrossTotal";
		this.txtNetGrossTotal.ReadOnly = true;
		System.Windows.Forms.TextBox textBox20 = this.txtNetGrossTotal;
		size = new System.Drawing.Size(145, 20);
		textBox20.Size = size;
		this.txtNetGrossTotal.TabIndex = 7;
		this.txtNetGrossTotal.Tag = "ReadOnly";
		this.txtNetGrossTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lblNetTotal;
		location = new System.Drawing.Point(101, 163);
		label13.Location = location;
		System.Windows.Forms.Label label14 = this.lblNetTotal;
		margin = new System.Windows.Forms.Padding(0);
		label14.Margin = margin;
		this.lblNetTotal.Name = "lblNetTotal";
		System.Windows.Forms.Label label15 = this.lblNetTotal;
		size = new System.Drawing.Size(145, 25);
		label15.Size = size;
		this.lblNetTotal.TabIndex = 13;
		this.lblNetTotal.Text = "Net Total";
		this.lblNetTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.TextBox textBox21 = this.txtCustomerDiscount;
		location = new System.Drawing.Point(107, 38);
		textBox21.Location = location;
		this.txtCustomerDiscount.MaxLength = 10;
		this.txtCustomerDiscount.Name = "txtCustomerDiscount";
		this.txtCustomerDiscount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox22 = this.txtCustomerDiscount;
		size = new System.Drawing.Size(145, 20);
		textBox22.Size = size;
		this.txtCustomerDiscount.TabIndex = 3;
		this.txtCustomerDiscount.Tag = "ReadOnly";
		this.txtCustomerDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label16 = this.lblAdjustment;
		location = new System.Drawing.Point(6, 119);
		label16.Location = location;
		this.lblAdjustment.Name = "lblAdjustment";
		System.Windows.Forms.Label label17 = this.lblAdjustment;
		size = new System.Drawing.Size(98, 15);
		label17.Size = size;
		this.lblAdjustment.TabIndex = 8;
		this.lblAdjustment.Text = "Ad&justment";
		System.Windows.Forms.TextBox textBox23 = this.txtMarketingDiscount;
		location = new System.Drawing.Point(107, 63);
		textBox23.Location = location;
		this.txtMarketingDiscount.MaxLength = 10;
		this.txtMarketingDiscount.Name = "txtMarketingDiscount";
		this.txtMarketingDiscount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox24 = this.txtMarketingDiscount;
		size = new System.Drawing.Size(145, 20);
		textBox24.Size = size;
		this.txtMarketingDiscount.TabIndex = 5;
		this.txtMarketingDiscount.Tag = "ReadOnly";
		this.txtMarketingDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label18 = this.lblGrossTotal;
		location = new System.Drawing.Point(6, 16);
		label18.Location = location;
		this.lblGrossTotal.Name = "lblGrossTotal";
		System.Windows.Forms.Label label19 = this.lblGrossTotal;
		size = new System.Drawing.Size(89, 15);
		label19.Size = size;
		this.lblGrossTotal.TabIndex = 0;
		this.lblGrossTotal.Text = "Gross Total";
		System.Windows.Forms.TextBox textBox25 = this.txtGrossTotal;
		location = new System.Drawing.Point(107, 13);
		textBox25.Location = location;
		this.txtGrossTotal.MaxLength = 10;
		this.txtGrossTotal.Name = "txtGrossTotal";
		this.txtGrossTotal.ReadOnly = true;
		System.Windows.Forms.TextBox textBox26 = this.txtGrossTotal;
		size = new System.Drawing.Size(145, 20);
		textBox26.Size = size;
		this.txtGrossTotal.TabIndex = 1;
		this.txtGrossTotal.Tag = "ReadOnly";
		this.txtGrossTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grpSalePerson.Controls.Add(this.txtEmployeeName);
		this.grpSalePerson.Controls.Add(this.txtEmployeeCode);
		this.grpSalePerson.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.grpSalePerson;
		location = new System.Drawing.Point(6, 8);
		groupBox15.Location = location;
		this.grpSalePerson.Name = "grpSalePerson";
		System.Windows.Forms.GroupBox groupBox16 = this.grpSalePerson;
		size = new System.Drawing.Size(208, 39);
		groupBox16.Size = size;
		this.grpSalePerson.TabIndex = 1;
		this.grpSalePerson.TabStop = false;
		this.grpSalePerson.Text = "Sale &Person";
		System.Windows.Forms.TextBox textBox27 = this.txtEmployeeName;
		location = new System.Drawing.Point(88, 15);
		textBox27.Location = location;
		this.txtEmployeeName.MaxLength = 50;
		this.txtEmployeeName.Name = "txtEmployeeName";
		this.txtEmployeeName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox28 = this.txtEmployeeName;
		size = new System.Drawing.Size(116, 20);
		textBox28.Size = size;
		this.txtEmployeeName.TabIndex = 3;
		this.txtEmployeeName.Tag = "ReadOnly";
		this.txtEmployeeCode.EmployeeID = 0;
		this.txtEmployeeCode.EmployeeName = null;
		this.txtEmployeeCode.EmployeeType = null;
		this.txtEmployeeCode.FilterByShopID = 0;
		Candela.uiCtrlEmployeeCode obj4 = this.txtEmployeeCode;
		location = new System.Drawing.Point(6, 15);
		obj4.Location = location;
		this.txtEmployeeCode.Name = "txtEmployeeCode";
		this.txtEmployeeCode.SelectedCustomerShopID = 0;
		this.txtEmployeeCode.ShowSalesPersonOnly = false;
		Candela.uiCtrlEmployeeCode obj5 = this.txtEmployeeCode;
		size = new System.Drawing.Size(81, 20);
		obj5.Size = size;
		this.txtEmployeeCode.TabIndex = 2;
		this.txtEmployeeCode.Tag = null;
		this.grpInvoiceNo.Controls.Add(this.txtPOSInvoiceNo);
		this.grpInvoiceNo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.grpInvoiceNo;
		location = new System.Drawing.Point(16, 53);
		groupBox17.Location = location;
		this.grpInvoiceNo.Name = "grpInvoiceNo";
		System.Windows.Forms.GroupBox groupBox18 = this.grpInvoiceNo;
		size = new System.Drawing.Size(74, 39);
		groupBox18.Size = size;
		this.grpInvoiceNo.TabIndex = 15;
		this.grpInvoiceNo.TabStop = false;
		this.grpInvoiceNo.Text = "Invoice #";
		System.Windows.Forms.TextBox textBox29 = this.txtPOSInvoiceNo;
		location = new System.Drawing.Point(7, 15);
		textBox29.Location = location;
		this.txtPOSInvoiceNo.MaxLength = 5;
		this.txtPOSInvoiceNo.Name = "txtPOSInvoiceNo";
		this.txtPOSInvoiceNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox30 = this.txtPOSInvoiceNo;
		size = new System.Drawing.Size(63, 20);
		textBox30.Size = size;
		this.txtPOSInvoiceNo.TabIndex = 16;
		this.txtPOSInvoiceNo.TabStop = false;
		this.txtPOSInvoiceNo.Tag = "ReadOnly";
		this.GroupBox6.Controls.Add(this.grdSaleReturn);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox6;
		location = new System.Drawing.Point(6, 93);
		groupBox19.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox6;
		size = new System.Drawing.Size(715, 321);
		groupBox20.Size = size;
		this.GroupBox6.TabIndex = 21;
		this.GroupBox6.TabStop = false;
		this.grdSaleReturn.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdSaleReturn.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSaleReturn.EmptyRows = true;
		this.grdSaleReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSaleReturn.GroupByBoxVisible = false;
		this.grdSaleReturn.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdSaleReturn;
		location = new System.Drawing.Point(10, 11);
		gridEX.Location = location;
		this.grdSaleReturn.Name = "grdSaleReturn";
		this.grdSaleReturn.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdSaleReturn;
		size = new System.Drawing.Size(702, 303);
		gridEX2.Size = size;
		this.grdSaleReturn.TabIndex = 22;
		this.grdSaleReturn.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSaleReturn.TabStop = false;
		this.grdSaleReturn.Tag = "NotSearchScreen";
		this.grdSaleReturn.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgSearch.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgSearch = this.TabPgSearch;
		location = new System.Drawing.Point(4, 22);
		tabPgSearch.Location = location;
		this.TabPgSearch.Name = "TabPgSearch";
		System.Windows.Forms.TabPage tabPgSearch2 = this.TabPgSearch;
		margin = new System.Windows.Forms.Padding(3);
		tabPgSearch2.Padding = margin;
		System.Windows.Forms.TabPage tabPgSearch3 = this.TabPgSearch;
		size = new System.Drawing.Size(1020, 527);
		tabPgSearch3.Size = size;
		this.TabPgSearch.TabIndex = 1;
		this.TabPgSearch.Text = "Search";
		this.TabPgSearch.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.GroupBox2);
		this.GroupBox3.Controls.Add(this.btnSearch);
		this.GroupBox3.Controls.Add(this.CheckBox1);
		this.GroupBox3.Controls.Add(this.GroupBox14);
		this.GroupBox3.Controls.Add(this.grpBoxPrice);
		this.GroupBox3.Controls.Add(this.GroupBox17);
		this.GroupBox3.Controls.Add(this.grpProductCode);
		this.GroupBox3.Controls.Add(this.GroupBox18);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox3;
		location = new System.Drawing.Point(12, 6);
		groupBox21.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox3;
		size = new System.Drawing.Size(1002, 512);
		groupBox22.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox4.Controls.Add(this.CboShop);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox4;
		location = new System.Drawing.Point(160, 56);
		groupBox23.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox4;
		size = new System.Drawing.Size(117, 44);
		groupBox24.Size = size;
		this.GroupBox4.TabIndex = 23;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Shop";
		this.CboShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cboShop = this.CboShop;
		location = new System.Drawing.Point(4, 17);
		cboShop.Location = location;
		this.CboShop.Name = "CboShop";
		System.Windows.Forms.ComboBox cboShop2 = this.CboShop;
		size = new System.Drawing.Size(107, 21);
		cboShop2.Size = size;
		this.CboShop.TabIndex = 21;
		this.GroupBox2.Controls.Add(this.CboAction);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox2;
		location = new System.Drawing.Point(12, 56);
		groupBox25.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox2;
		size = new System.Drawing.Size(138, 44);
		groupBox26.Size = size;
		this.GroupBox2.TabIndex = 22;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Action";
		this.CboAction.FormattingEnabled = true;
		this.CboAction.Items.AddRange(new object[3] { "---Select---", "Update", "Delete" });
		System.Windows.Forms.ComboBox cboAction = this.CboAction;
		location = new System.Drawing.Point(4, 17);
		cboAction.Location = location;
		this.CboAction.Name = "CboAction";
		System.Windows.Forms.ComboBox cboAction2 = this.CboAction;
		size = new System.Drawing.Size(121, 21);
		cboAction2.Size = size;
		this.CboAction.TabIndex = 21;
		System.Windows.Forms.Button button21 = this.btnSearch;
		location = new System.Drawing.Point(875, 17);
		button21.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button22 = this.btnSearch;
		size = new System.Drawing.Size(91, 37);
		button22.Size = size;
		this.btnSearch.TabIndex = 20;
		this.btnSearch.TabStop = false;
		this.btnSearch.Tag = "";
		this.btnSearch.Text = "Search In&voice";
		this.btnSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox1;
		location = new System.Drawing.Point(776, 22);
		checkBox6.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox7 = this.CheckBox1;
		size = new System.Drawing.Size(93, 24);
		checkBox7.Size = size;
		this.CheckBox1.TabIndex = 7;
		this.CheckBox1.Text = "All POS";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.GroupBox14.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox14.Controls.Add(this.GridEX1);
		this.GroupBox14.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox14;
		location = new System.Drawing.Point(6, 106);
		groupBox27.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox14;
		size = new System.Drawing.Size(990, 404);
		groupBox28.Size = size;
		this.GroupBox14.TabIndex = 4;
		this.GroupBox14.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(1, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.GridEX1;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(983, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 2;
		this.UiCtrlGridBar1.TabStop = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX1;
		location = new System.Drawing.Point(10, 44);
		gridEX3.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX1;
		size = new System.Drawing.Size(974, 354);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 0;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grpBoxPrice.Controls.Add(this.txtTovalue);
		this.grpBoxPrice.Controls.Add(this.txtFromValue);
		this.grpBoxPrice.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox29 = this.grpBoxPrice;
		location = new System.Drawing.Point(529, 11);
		groupBox29.Location = location;
		this.grpBoxPrice.Name = "grpBoxPrice";
		System.Windows.Forms.GroupBox groupBox30 = this.grpBoxPrice;
		size = new System.Drawing.Size(234, 39);
		groupBox30.Size = size;
		this.grpBoxPrice.TabIndex = 1;
		this.grpBoxPrice.TabStop = false;
		this.grpBoxPrice.Text = "Invoice Value Range";
		System.Windows.Forms.TextBox textBox31 = this.txtTovalue;
		location = new System.Drawing.Point(118, 14);
		textBox31.Location = location;
		this.txtTovalue.Name = "txtTovalue";
		System.Windows.Forms.TextBox textBox32 = this.txtTovalue;
		size = new System.Drawing.Size(101, 20);
		textBox32.Size = size;
		this.txtTovalue.TabIndex = 6;
		System.Windows.Forms.TextBox textBox33 = this.txtFromValue;
		location = new System.Drawing.Point(6, 14);
		textBox33.Location = location;
		this.txtFromValue.Name = "txtFromValue";
		System.Windows.Forms.TextBox textBox34 = this.txtFromValue;
		size = new System.Drawing.Size(101, 20);
		textBox34.Size = size;
		this.txtFromValue.TabIndex = 5;
		this.GroupBox17.Controls.Add(this.dtpSearchTo);
		this.GroupBox17.Controls.Add(this.dtpSearchFrom);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox17;
		location = new System.Drawing.Point(282, 11);
		groupBox31.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox17;
		size = new System.Drawing.Size(241, 39);
		groupBox32.Size = size;
		this.GroupBox17.TabIndex = 1;
		this.GroupBox17.TabStop = false;
		this.GroupBox17.Text = "From / To Date";
		this.dtpSearchTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpSearchTo;
		location = new System.Drawing.Point(126, 15);
		dateTimePicker5.Location = location;
		this.dtpSearchTo.Name = "dtpSearchTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpSearchTo;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker6.Size = size;
		this.dtpSearchTo.TabIndex = 4;
		this.dtpSearchFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpSearchFrom;
		location = new System.Drawing.Point(6, 15);
		dateTimePicker7.Location = location;
		this.dtpSearchFrom.Name = "dtpSearchFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpSearchFrom;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker8.Size = size;
		this.dtpSearchFrom.TabIndex = 3;
		this.grpProductCode.Controls.Add(this.UiCtrlProductCode1);
		this.grpProductCode.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox33 = this.grpProductCode;
		location = new System.Drawing.Point(6, 11);
		groupBox33.Location = location;
		this.grpProductCode.Name = "grpProductCode";
		System.Windows.Forms.GroupBox groupBox34 = this.grpProductCode;
		size = new System.Drawing.Size(148, 39);
		groupBox34.Size = size;
		this.grpProductCode.TabIndex = 0;
		this.grpProductCode.TabStop = false;
		this.grpProductCode.Text = "Product Code";
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = true;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = false;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 0.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = true;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(6, 15);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(138, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 1;
		this.UiCtrlProductCode1.Tag = "IsRequired";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.GroupBox18.Controls.Add(this.txtSearchInvoiceNo);
		this.GroupBox18.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox18;
		location = new System.Drawing.Point(160, 11);
		groupBox35.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox18;
		size = new System.Drawing.Size(117, 39);
		groupBox36.Size = size;
		this.GroupBox18.TabIndex = 0;
		this.GroupBox18.TabStop = false;
		this.GroupBox18.Text = "Invoice No";
		System.Windows.Forms.TextBox textBox35 = this.txtSearchInvoiceNo;
		location = new System.Drawing.Point(10, 15);
		textBox35.Location = location;
		this.txtSearchInvoiceNo.MaxLength = 10;
		this.txtSearchInvoiceNo.Name = "txtSearchInvoiceNo";
		System.Windows.Forms.TextBox textBox36 = this.txtSearchInvoiceNo;
		size = new System.Drawing.Size(101, 20);
		textBox36.Size = size;
		this.txtSearchInvoiceNo.TabIndex = 2;
		this.txtSearchInvoiceNo.Tag = "IsRequired";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 611);
		this.ClientSize = size;
		this.Controls.Add(this.TabSaleAndReturn);
		this.Controls.Add(this.Panel1);
		this.Name = "frmSaleAndReturnHistory";
		this.Text = "Sale And Return History";
		this.Panel1.ResumeLayout(false);
		this.TabSaleAndReturn.ResumeLayout(false);
		this.TabPgSaleAndReturn.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpDateTime.ResumeLayout(false);
		this.grpInvoice.ResumeLayout(false);
		this.grpInvoice.PerformLayout();
		this.grpCustomerMember.ResumeLayout(false);
		this.grpCustomerMember.PerformLayout();
		this.grpComments.ResumeLayout(false);
		this.grpComments.PerformLayout();
		this.grpPaymentMode.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.grpSalePerson.ResumeLayout(false);
		this.grpSalePerson.PerformLayout();
		this.grpInvoiceNo.ResumeLayout(false);
		this.grpInvoiceNo.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSaleReturn).EndInit();
		this.TabPgSearch.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox14.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.grpBoxPrice.ResumeLayout(false);
		this.grpBoxPrice.PerformLayout();
		this.GroupBox17.ResumeLayout(false);
		this.grpProductCode.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		this.GroupBox18.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			GridEX1.RootTable.Columns[0].FormatString = "";
			GridEX1.RootTable.Columns[1].FormatString = "";
			GridEX1.RootTable.Columns[10].FormatString = "";
			GridEX1.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			GridEX1.RootTable.Columns[29].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			GridEX1.RootTable.Columns[6].FormatString = "";
			GridEX1.RootTable.Columns[2].FormatString = "";
			GridEX1.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[13].FormatString = "";
			GridEX1.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[23].FormatString = "";
			GridEX1.RootTable.Columns[17].FormatString = "";
			GridEX1.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[3].FormatString = "";
			GridEX1.RootTable.Columns[27].FormatString = "";
			GridEX1.RootTable.Columns[30].FormatString = "";
			GridEX1.RootTable.Columns[30].FormatString = "";
			GridEX1.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[9].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt "));
			GridEX1.RootTable.Columns[34].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt "));
			GridEX1.RootTable.Columns[0].Caption = "Invoice No";
			GridEX1.RootTable.Columns[0].Visible = false;
			GridEX1.RootTable.Columns[10].Visible = false;
			GridEX1.RootTable.Columns[28].Visible = false;
			GridEX1.RootTable.Columns[18].Visible = false;
			GridEX1.RootTable.Columns[19].Visible = false;
			GridEX1.RootTable.Columns[25].Visible = false;
			GridEX1.RootTable.Columns[12].Visible = false;
			GridEX1.RootTable.Columns[14].Visible = true;
			GridEX1.RootTable.Columns[7].Visible = false;
			GridEX1.RootTable.Columns[6].Visible = false;
			GridEX1.RootTable.Columns[8].Visible = false;
			GridEX1.RootTable.Columns[2].Visible = false;
			GridEX1.RootTable.Columns[22].Visible = false;
			GridEX1.RootTable.Columns[13].Visible = false;
			GridEX1.RootTable.Columns[26].Visible = false;
			GridEX1.RootTable.Columns[21].Visible = false;
			GridEX1.RootTable.Columns[20].Visible = false;
			GridEX1.RootTable.Columns[15].Visible = false;
			GridEX1.RootTable.Columns[23].Visible = false;
			GridEX1.RootTable.Columns[17].Visible = false;
			GridEX1.RootTable.Columns[16].Visible = false;
			GridEX1.RootTable.Columns[4].Visible = false;
			GridEX1.RootTable.Columns[24].Visible = false;
			GridEX1.RootTable.Columns[3].Visible = false;
			GridEX1.RootTable.Columns[5].Visible = false;
			GridEX1.RootTable.Columns[27].Visible = false;
			GridEX1.RootTable.Columns[30].Visible = false;
			GridEX1.RootTable.Columns[11].Visible = false;
			GridEX1.RootTable.Columns[35].Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
		if (mobjControllist["btnExport"] == null)
		{
			UiCtrlGridBar1.btnExport.Enabled = false;
			UiCtrlGridBar1.btnCSV.Enabled = false;
		}
		if (mobjControllist["btnPrint"] == null)
		{
			UiCtrlGridBar1.btnPrint.Enabled = false;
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
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				CboShop.DisplayMember = "Shop";
				CboShop.ValueMember = "Shop ID";
				CboShop.DataSource = dataSource;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataSource, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				CboShop.DisplayMember = "Shop";
				CboShop.ValueMember = "Shop ID";
				CboShop.DataSource = filterDataFromDataTable2;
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
		try
		{
			if (DateTime.Compare(dtpSearchFrom.Value.Date, dtpSearchTo.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpSearchFrom.Focus();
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			txtCustomer.txtCustomerCode.Enabled = false;
			txtEmployeeCode.txtEmployeeCode.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		try
		{
			DefaultSalesUnit = global::Utility.Utility.GetSystemConfigurationValue("DefultSaleUnit").ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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

	private void frmSaleAndReturnHistory_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmSaleAndReturnHistory_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControllist = ModUtlGlobalFunctions.GetFormSecurityControls(Name.ToString());
			SetButtonImages();
			FillCombos();
			CboAction.SelectedIndex = 0;
			percentvat = Conversion.Val(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Addtional_Sale_Tax"));
			if (percentvat > 0.0)
			{
				txtadditionalVat.Visible = true;
				txtVAT.Visible = false;
				txtVATValue.Visible = true;
				lblPlus.Visible = true;
			}
			SetConfigurationBaseSetting();
			KeyPreview = true;
			btnSearch_Click(null, null);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			ReSetControls();
			UiCtrlGridBar1.txtGridTitle.Text = "Sale And Return History";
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
			if (!IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly))
			{
				return;
			}
			double endPrice = 0.0;
			double startPrice = 0.0;
			try
			{
				if (Operators.CompareString(txtFromValue.Text.Trim(), "", TextCompare: false) != 0)
				{
					startPrice = Convert.ToDouble(txtFromValue.Text.Trim());
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				if (Operators.CompareString(txtTovalue.Text.Trim(), "", TextCompare: false) != 0)
				{
					endPrice = Convert.ToDouble(txtTovalue.Text.Trim());
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			mobjDTSales = new SaleAndReturnDAL().SearchSaleHistory(Conversions.ToInteger(CboShop.SelectedValue), Conversions.ToString(Interaction.IIf(CheckBox1.Checked, "", ModUtlVariables.gObjUserInfo.POSCode)), txtSearchInvoiceNo.Text.Trim(), dtpSearchFrom.Value, dtpSearchTo.Value, Conversions.ToString(Interaction.IIf(UiCtrlProductCode1.txtProductCode.Text.Length > 0, UiCtrlProductCode1.ProductItemID, "")), "", startPrice, endPrice, CboAction.Text);
			GridEX1.DataSource = mobjDTSales;
			GridEX1.RetrieveStructure();
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, GridEX1.Name, GridEX1);
			ApplyGridSettings();
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GridEX1_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (GridEX1.RowCount != 0 && GridEX1.GetRow().RowType == RowType.Record)
			{
				int num = 0;
				if (GridEX1.RowCount > 0)
				{
					num = GridEX1.Row;
				}
				TabSaleAndReturn.SelectedIndex = 0;
				mIntMoveOnRow = num;
				btnFirst_Click(null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		try
		{
			if (Information.IsNothing(mobjDTSales))
			{
				ReSetControls();
				return;
			}
			if (mobjDTSales.Rows.Count == 0)
			{
				ReSetControls();
				return;
			}
			Button button = (Button)sender;
			if (Operators.CompareString(TabSaleAndReturn.SelectedTab.Name, TabPgSearch.Name, TextCompare: false) == 0)
			{
				GridEX1.Row = mIntMoveOnRow;
				return;
			}
			GridEX1.Row = mIntMoveOnRow;
			DataTable dataTable = (DataTable)GridEX1.DataSource;
			if (dataTable.Constraints.Count == 0)
			{
				mobjDTSales.Constraints.Add(new UniqueConstraint("UK", mobjDTSales.Columns[0], isPrimaryKey: true));
			}
			DataRow objSaleInfoRow = dataTable.Rows.Find(GridEX1.GetRow().Cells[0].Text);
			ShowSalesMasterInfo(ref objSaleInfoRow);
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objSaleInfoRow["External RefID"])))
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				return;
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			btnNew.Enabled = true;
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

	private void ShowSalesMasterInfo(ref DataRow objSaleInfoRow, string Condition = "")
	{
		try
		{
			if (Information.IsNothing(objSaleInfoRow))
			{
				return;
			}
			if (Operators.CompareString(Condition, "", TextCompare: false) == 0)
			{
				txtPOSInvoiceNo.Text = Conversions.ToString(objSaleInfoRow["Invoice #"]);
			}
			ShowTagPrice = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objSaleInfoRow["Showtagprice"])), false, Convert.ToBoolean(RuntimeHelpers.GetObjectValue(objSaleInfoRow["Showtagprice"]))));
			NetTotal = Convert.ToDouble(RuntimeHelpers.GetObjectValue(objSaleInfoRow["Net Total"]));
			id = Conversions.ToInteger(objSaleInfoRow[0]);
			mintPkId = Conversions.ToInteger(objSaleInfoRow["Invoice #"]);
			shop_id = Conversions.ToInteger(objSaleInfoRow[2]);
			string left = ((ShopDAL.GetShopConfigurationValue(shop_id, "PriceIncludesVAT") != null) ? ShopDAL.GetShopConfigurationValue(shop_id, "PriceIncludesVAT").ToString() : "0");
			if (Operators.CompareString(left, "0", TextCompare: false) == 0)
			{
				PriceIncludeVat = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
			}
			else if (Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				PriceIncludeVat = true;
			}
			else
			{
				PriceIncludeVat = false;
			}
			if (ShopDAL.GetShopConfigurationValue(shop_id, "IsDiscountTAGPrice") == null)
			{
				string text = "False";
			}
			else
			{
				string text = ShopDAL.GetShopConfigurationValue(shop_id, "IsDiscountTAGPrice").ToString();
			}
			dtSaleDate.Text = Conversions.ToString(Conversions.ToDate(objSaleInfoRow["Sale Date"]).Date);
			dtSaleTime.Text = Strings.Format(Conversions.ToDate(objSaleInfoRow["Sale Date"]), "hh:mm:ss tt");
			txtEmployeeCode.Text = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Code"]));
			txtEmployeeName.Text = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Name"]));
			txtCustomer.Text = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Customer Code"]));
			txtCustomerName.Text = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Customer Name"]));
			checked
			{
				txtCustomer.CustomerID = (int)Math.Round(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Customer ID"])));
				txtCustomer.CustomerName = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Customer Name"]));
				txtCustomer.SelectedCustomerShopID = (int)Math.Round(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Customer Shop ID"])));
				txtEmployeeCode.Text = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Code"]));
				txtEmployeeName.Text = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Name"]));
				txtEmployeeCode.EmployeeID = (int)Math.Round(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Sale Person ID"])));
				txtEmployeeCode.EmployeeName = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Name"]));
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ExcludeCustomerCollection").ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()], "[Customer ID]='" + Conversions.ToString(txtCustomer.CustomerID) + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						txtCustomer.DiscountPercentage = Math.Round(Conversion.Val(Operators.ConcatenateObject("", filterDataFromDataTable[0]["Discount Percentage"])), global::Utility.Utility.gintAmountRound);
					}
					else
					{
						txtCustomer.DiscountPercentage = Convert.ToDouble(Math.Round(0m, global::Utility.Utility.gintAmountRound));
					}
				}
				txtCustomerDiscount.Text = Strings.Format(Math.Round(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Customer Discount"])), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtMarketingDiscount.Text = Strings.Format(Math.Round(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Marketing Discount Total"])), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				chkMarketDiscount.Checked = Conversions.ToBoolean(Interaction.IIf(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Marketing Discount Total"])) == 0.0, false, true));
				txtAdjustment.Text = Strings.Format(Math.Round(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Adjustment Total"])), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtVAT.Text = Strings.Format(Math.Round(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["VAT"])), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtNetTotal.Text = Strings.Format(Math.Round(Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Net Total"])), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtComments.Text = Conversions.ToString(Operators.ConcatenateObject("", objSaleInfoRow["Comments"]));
				chkCPDiscount.Checked = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString("" + objSaleInfoRow["Invoice Type"].ToString(), "", TextCompare: false) == 0, false, RuntimeHelpers.GetObjectValue(objSaleInfoRow["Invoice Type"])));
				ddlCreditCard.SelectedValue = 0;
			}
			if (Operators.CompareString(Condition, "", TextCompare: false) == 0)
			{
				grpPaymentMode.Enabled = true;
				if (((Information.IsDBNull(RuntimeHelpers.GetObjectValue(objSaleInfoRow["Credit Card ID"])) ? 1u : 0u) & (uint)((Information.IsDBNull(RuntimeHelpers.GetObjectValue(objSaleInfoRow["Is Credit Sale"])) || !Conversions.ToBoolean(objSaleInfoRow["Is Credit Sale"])) ? 1 : 0)) != 0)
				{
					optCash.Checked = true;
					txtCash.Text = Strings.Format(Math.Round(Conversion.Val(objSaleInfoRow["Customer Cash"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtBalance.Text = Strings.Format(Math.Round(Conversion.Val(objSaleInfoRow["Customer Balance"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else if ((Conversion.Val(Operators.ConcatenateObject("", objSaleInfoRow["Credit Card ID"])) > 0.0 && (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objSaleInfoRow["Is mix Sale"])) || !Conversions.ToBoolean(objSaleInfoRow["Is mix Sale"]))) ? true : false)
				{
					optCreditCard.Checked = true;
					ddlCreditCard.SelectedValue = RuntimeHelpers.GetObjectValue(objSaleInfoRow["Credit Card ID"]);
					txtCash.Text = Strings.Format(Math.Round(Conversion.Val(objSaleInfoRow["Customer Cash"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtBalance.Text = Strings.Format(Math.Round(Conversion.Val(objSaleInfoRow["Customer Balance"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtCash.Enabled = false;
				}
				else if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(objSaleInfoRow["Is Credit Sale"])) && Conversions.ToBoolean(objSaleInfoRow["Is Credit Sale"])) ? true : false)
				{
					optCredit.Checked = true;
					txtCash.Text = Strings.Format(Math.Round(Conversion.Val(objSaleInfoRow["Customer Cash"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtBalance.Text = Strings.Format(Math.Round(Conversion.Val(objSaleInfoRow["Customer Balance"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtCash.Enabled = false;
				}
				else if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(objSaleInfoRow["Is mix Sale"])) && Conversions.ToBoolean(objSaleInfoRow["Is mix Sale"])) ? true : false)
				{
					optCashCredit.Checked = true;
					ddlCreditCard.SelectedValue = RuntimeHelpers.GetObjectValue(objSaleInfoRow["Credit Card ID"]);
					txtCash.Text = Strings.Format(Math.Round(Conversion.Val(objSaleInfoRow["Cash Amount"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtBalance.Text = Strings.Format(Math.Round(Conversion.Val(objSaleInfoRow["Card Amount"].ToString()), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					grpPaymentMode.Enabled = false;
					object filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + Name.ToString() + "' AND [Control Type] = 'Label' AND [Control Name] = '" + lblCash.Name + "'");
					string gstrSystemLanguage = default(string);
					if (Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(filterDataFromDataTable2, null, "Count", new object[0], null, null, null), 0, TextCompare: false))
					{
						Label label = lblCash;
						object instance = NewLateBinding.LateGet(filterDataFromDataTable2, null, "Item", new object[1] { 0 }, null, null, null);
						object[] array = new object[1];
						object[] array2 = array;
						object obj = filterDataFromDataTable2;
						object instance2 = obj;
						object[] array3 = new object[0];
						object[] arguments = array3;
						string[] argumentNames = null;
						object instance3 = NewLateBinding.LateGet(instance2, null, "Table", arguments, argumentNames, null, null);
						object[] array4 = new object[1] { global::Utility.Utility.gstrSystemLanguage };
						object[] arguments2 = array4;
						string[] array5 = null;
						string[] argumentNames2 = array5;
						bool[] array6 = new bool[1] { true };
						object instance4 = NewLateBinding.LateGet(instance3, null, "Columns", arguments2, argumentNames2, null, array6);
						bool[] array7 = array6;
						bool[] array8 = array7;
						int num = 0;
						if (array8[num])
						{
							gstrSystemLanguage = (global::Utility.Utility.gstrSystemLanguage = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string)));
						}
						array2[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance4, null, "ColumnName", new object[0], null, null, null));
						object[] array9 = array;
						object[] arguments3 = array9;
						bool[] array10 = new bool[1] { true };
						object obj2 = NewLateBinding.LateGet(instance, null, "Item", arguments3, null, null, array10);
						if (array10[0])
						{
							object instance5 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Table", array3, argumentNames, null, null), null, "Columns", array4, array5, null, new bool[1] { true });
							if (array7[num])
							{
								global::Utility.Utility.gstrSystemLanguage = gstrSystemLanguage;
							}
							NewLateBinding.LateSetComplex(instance5, null, "ColumnName", new object[1] { RuntimeHelpers.GetObjectValue(array9[0]) }, null, null, OptimisticSet: true, RValueBase: true);
						}
						label.Text = Conversions.ToString(obj2);
					}
					filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + Name.ToString() + "' AND [Control Type] = 'Label' AND [Control Name] = 'lblCreditCard'");
					if (Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(filterDataFromDataTable2, null, "Count", new object[0], null, null, null), 0, TextCompare: false))
					{
						Label label2 = lblBalance;
						object instance6 = NewLateBinding.LateGet(filterDataFromDataTable2, null, "Item", new object[1] { 0 }, null, null, null);
						object[] array4 = new object[1];
						object[] array11 = array4;
						object obj = filterDataFromDataTable2;
						object instance7 = obj;
						object[] array3 = new object[0];
						object[] arguments4 = array3;
						string[] array5 = null;
						object instance8 = NewLateBinding.LateGet(instance7, null, "Table", arguments4, array5, null, null);
						object[] array = new object[1] { global::Utility.Utility.gstrSystemLanguage };
						object[] arguments5 = array;
						string[] argumentNames = null;
						string[] argumentNames3 = argumentNames;
						bool[] array10 = new bool[1] { true };
						object instance9 = NewLateBinding.LateGet(instance8, null, "Columns", arguments5, argumentNames3, null, array10);
						bool[] array7 = array10;
						bool[] array12 = array7;
						int num = 0;
						if (array12[num])
						{
							gstrSystemLanguage = (global::Utility.Utility.gstrSystemLanguage = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string)));
						}
						array11[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance9, null, "ColumnName", new object[0], null, null, null));
						object[] array13 = array4;
						object[] arguments6 = array13;
						bool[] array6 = new bool[1] { true };
						object obj3 = NewLateBinding.LateGet(instance6, null, "Item", arguments6, null, null, array6);
						if (array6[0])
						{
							object instance10 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Table", array3, array5, null, null), null, "Columns", array, argumentNames, null, new bool[1] { true });
							if (array7[num])
							{
								global::Utility.Utility.gstrSystemLanguage = gstrSystemLanguage;
							}
							NewLateBinding.LateSetComplex(instance10, null, "ColumnName", new object[1] { RuntimeHelpers.GetObjectValue(array13[0]) }, null, null, OptimisticSet: true, RValueBase: true);
						}
						label2.Text = Conversions.ToString(obj3);
					}
				}
			}
			if (txtCustomer.Text.Length > 0)
			{
				string text2 = txtCustomer.Text;
				txtCustomer.Text = string.Empty;
				txtCustomer.txtCustomerCode.Text = text2;
				txtCustomer.Focus();
				if (Strings.Len(txtCustomer.txtCustomerCode.Text) > 13 && Operators.ConditionalCompareObjectEqual(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMembershipSecurity"), "True", TextCompare: false) == 0, true, false), true, TextCompare: false))
				{
					txtCustomer.txtCustomerCode.Text = Strings.Left(txtCustomer.txtCustomerCode.Text, 13);
					txtCustomer.Text = Strings.Left(txtCustomer.txtCustomerCode.Text, 13);
				}
			}
			GetSaleItems(Condition);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetSaleItems(string Condition = "")
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				string empty4 = string.Empty;
				string empty5 = string.Empty;
				string empty6 = string.Empty;
				empty2 = "[VAT]";
				empty4 = "[Vat]";
				empty6 = " - [Unit Discount]";
				empty6 += " - [Customer Disc]";
				empty6 += " + [AdjValue]";
				empty6 += " - [MarketDiscValue]";
				empty5 = "[Rate]" + empty6;
				empty3 = "((([VAT]/[Rate]) * 100)/100)*( " + empty5 + " )";
				empty5 = "[Rate]-[Vat]" + empty6;
				empty3 = "(([VatRatio])/100)*( " + empty5 + " )";
				empty = "iif([Rate]=0,0,iif([Sale Line Item ID]>0," + empty2 + ",iif([VatType]='Percentage'," + empty3 + "," + empty4 + ")))";
				empty2 = "[VAT]";
				empty4 = "[Vat]";
				empty6 = " - [Unit Discount]";
				empty6 += " - [Customer Disc]";
				empty6 += " + [AdjValue]";
				empty6 += " - [MarketDiscValue]";
				empty5 = "[Rate]" + empty6;
				empty3 = "(([VatRatio])/100)*( " + empty5 + " )";
				empty = ((!ShowTagPrice) ? "VatChargedPerUnit" : ("iif([Sale Line Item ID]>0," + empty2 + ",iif([VatType]='Percentage'," + empty3 + "," + empty4 + "))"));
				grdSaleReturn.DataSource = null;
				grdSaleReturn.RetrieveStructure();
				if (mintPkId == 0)
				{
					mobjDTSaleItems = null;
					mobjDTSaleItems = new DataTable();
					mobjDTSaleItems.Columns.Add("Sr#", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Sale Line Item ID", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Discount ID", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Product Item ID", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Product Code", Type.GetType("System.String"), "");
					mobjDTSaleItems.Columns.Add("Product Name", Type.GetType("System.String"), "");
					mobjDTSaleItems.Columns.Add("Batch No", Type.GetType("System.String"), "");
					mobjDTSaleItems.Columns.Add("Unit", Type.GetType("System.String"), "");
					mobjDTSaleItems.Columns.Add("Con_Factor", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Rate", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("VAT", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("VatType", Type.GetType("System.String"), "");
					mobjDTSaleItems.Columns.Add("VatRatio", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Qty", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Unit Discount", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Discount", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Total", Type.GetType("System.Double"), "");
					mobjDTSaleItems.Columns.Add("Delete", Type.GetType("System.String"), "");
					mobjDTSaleItems.Columns.Add("AvgCost", typeof(double), "");
					mobjDTSaleItems.Columns.Add("Line Item", typeof(double), "");
					mobjDTSaleItems.Columns.Add("Customer Disc", typeof(double), "");
					mobjDTSaleItems.Columns.Add("Addtional_Vat_Percent", typeof(double));
					mobjDTSaleItems.Columns.Add("AdjValue", typeof(double), "");
					mobjDTSaleItems.Columns.Add("MarketDiscValue", typeof(double), "");
					mobjDTSaleItems.Columns.Add("VatRate", typeof(double), empty);
					mobjDTSaleItems.Columns.Add("VatValue", typeof(double));
					mobjDTSaleItems.Columns.Add("Cust Disc Value", typeof(double), "iif([Unit] ='Pack',iif([Con_Factor] > 0 ,[Customer Disc]*[QTY]*[Con_Factor],[Customer Disc]*[QTY]),[Customer Disc]*[QTY])");
					mobjDTSaleItems.Columns.Add("Total_WO_Vat", typeof(double), "");
					mobjDTSaleItems.Columns.Add("Addtional_Vat_value", typeof(double), "([Addtional_Vat_Percent]/100)*(([Qty]*[Rate])+[VatValue])");
					grdSaleReturn.DataSource = mobjDTSaleItems;
					grdSaleReturn.RetrieveStructure();
				}
				else if (mintPkId > 0)
				{
					if (Operators.CompareString(Condition, "", TextCompare: false) == 0)
					{
						mobjDTSaleItems = new SaleAndReturnDAL().SearchSalesDetailHistory(shop_id, mintPkId, PriceIncludeVat, id, TagedPrice: false);
						mobjDTSaleItemsCopy = mobjDTSaleItems.Copy();
					}
					mobjDTSaleItems.Columns.Add("AdjValue", typeof(double), "");
					mobjDTSaleItems.Columns.Add("MarketDiscValue", typeof(double), "");
					mobjDTSaleItems.Columns.Add("VatRate", typeof(double), empty);
					mobjDTSaleItems.Columns.Add("VatValue", typeof(double));
					mobjDTSaleItems.Columns.Add("Cust Disc Value", typeof(double), "iif([Unit] ='Pack',iif([Con_Factor] > 0 ,[Customer Disc]*[QTY]*[Con_Factor],[Customer Disc]*[QTY]),[Customer Disc]*[QTY])");
					mobjDTSaleItems.Columns.Add("Total_WO_Vat", typeof(double), "");
					mobjDTSaleItems.Columns.Add("Addtional_Vat_value", typeof(double), "([Addtional_Vat_Percent]/100)*(([Qty]*[Rate])+[VatValue])");
					grdSaleReturn.ClearStructure();
					mobjDTSaleItems.Columns["VatChargedPerUnit"].SetOrdinal(mobjDTSaleItems.Columns.Count - 1);
					mobjDTSaleItems.Columns["PriceIncludeVat"].SetOrdinal(mobjDTSaleItems.Columns.Count - 1);
					grdSaleReturn.DataSource = mobjDTSaleItems;
					grdSaleReturn.RetrieveStructure();
					grdSaleReturn.MoveLast();
				}
				ApplyDetailGridSettings();
				GetNetTotalValue();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public void ApplyDetailGridSettings(string Condition = "")
	{
		try
		{
			grdSaleReturn.RootTable.RowHeight = 25;
			grdSaleReturn.EmptyRows = false;
			grdSaleReturn.RootTable.Columns[0].FormatString = "";
			grdSaleReturn.RootTable.Columns[1].FormatString = "";
			grdSaleReturn.RootTable.Columns[2].FormatString = "";
			grdSaleReturn.RootTable.Columns[3].FormatString = "";
			grdSaleReturn.RootTable.Columns[4].FormatString = "";
			grdSaleReturn.RootTable.Columns[5].FormatString = "";
			grdSaleReturn.RootTable.Columns[6].FormatString = "";
			grdSaleReturn.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdSaleReturn.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "#########." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSaleReturn.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSaleReturn.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[14].EditType = EditType.NoEdit;
			grdSaleReturn.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[17].FormatString = "";
			grdSaleReturn.RootTable.Columns[0].Selectable = false;
			grdSaleReturn.RootTable.Columns[6].MaxLength = 25;
			grdSaleReturn.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdSaleReturn.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[14].EditType = EditType.NoEdit;
			grdSaleReturn.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[17].ColumnType = ColumnType.Link;
			grdSaleReturn.RootTable.Columns[7].ColumnType = ColumnType.Link;
			grdSaleReturn.RootTable.Columns[1].Visible = false;
			grdSaleReturn.RootTable.Columns[2].Visible = false;
			grdSaleReturn.RootTable.Columns[3].Visible = false;
			grdSaleReturn.RootTable.Columns[10].Visible = false;
			grdSaleReturn.RootTable.Columns[12].Visible = false;
			grdSaleReturn.RootTable.Columns[27].Visible = false;
			grdSaleReturn.RootTable.Columns[11].Visible = false;
			grdSaleReturn.RootTable.Columns[25].Visible = false;
			grdSaleReturn.RootTable.Columns[18].Visible = false;
			grdSaleReturn.RootTable.Columns[19].Visible = false;
			grdSaleReturn.RootTable.Columns[8].Visible = false;
			grdSaleReturn.RootTable.Columns[24].Visible = false;
			grdSaleReturn.RootTable.Columns[20].Visible = false;
			grdSaleReturn.RootTable.Columns[26].Visible = false;
			grdSaleReturn.RootTable.Columns[22].Visible = false;
			grdSaleReturn.RootTable.Columns[23].Visible = false;
			grdSaleReturn.RootTable.Columns[21].Visible = false;
			grdSaleReturn.RootTable.Columns[28].Visible = false;
			if ((Operators.CompareString(DefaultSalesUnit.ToString(), "0", TextCompare: false) == 0) | (Operators.CompareString(DefaultSalesUnit.ToString(), "", TextCompare: false) == 0))
			{
				grdSaleReturn.RootTable.Columns[7].Visible = false;
			}
			if (ModUtlVariables.gObjUserInfo.AllowPOSDiscountEditing)
			{
				grdSaleReturn.RootTable.Columns[14].Caption = "U.Dist";
				grdSaleReturn.RootTable.Columns[15].Caption = "Discount";
				grdSaleReturn.RootTable.Columns[14].Visible = true;
				grdSaleReturn.RootTable.Columns[0].Width = 30;
				grdSaleReturn.RootTable.Columns[5].Width = 120;
				grdSaleReturn.RootTable.Columns[14].Width = 50;
				grdSaleReturn.RootTable.Columns[15].Width = 60;
				grdSaleReturn.RootTable.Columns[14].Selectable = true;
				grdSaleReturn.RootTable.Columns[14].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			}
			else
			{
				grdSaleReturn.RootTable.Columns[0].Width = 50;
				grdSaleReturn.RootTable.Columns[14].Selectable = false;
				grdSaleReturn.RootTable.Columns[14].Visible = false;
			}
			grdSaleReturn.RootTable.Columns[14].MaxLength = 12;
			grdSaleReturn.RootTable.Columns[9].MaxLength = 12;
			grdSaleReturn.RootTable.Columns[13].MaxLength = 12;
			grdSaleReturn.RootTable.Columns[17].Width = 50;
			grdSaleReturn.RootTable.Columns[13].Width = 60;
			grdSaleReturn.RootTable.Columns[9].Width = 60;
			grdSaleReturn.RootTable.Columns[4].Width = 110;
			grdSaleReturn.RootTable.Columns[5].Width = 150;
			grdSaleReturn.RootTable.Columns[16].Width = 80;
			grdSaleReturn.RootTable.Columns[7].Width = 40;
			grdSaleReturn.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[1].Selectable = false;
			grdSaleReturn.RootTable.Columns[2].Selectable = false;
			grdSaleReturn.RootTable.Columns[3].Selectable = false;
			grdSaleReturn.RootTable.Columns[4].Selectable = false;
			grdSaleReturn.RootTable.Columns[5].Selectable = false;
			grdSaleReturn.RootTable.Columns[10].Selectable = false;
			grdSaleReturn.RootTable.Columns[13].Selectable = false;
			if (!ModUtlVariables.gObjUserInfo.AllowPOSPriceEditing)
			{
				grdSaleReturn.RootTable.Columns[9].CellStyle.BackColor = Color.White;
				grdSaleReturn.RootTable.Columns[9].Selectable = false;
			}
			else
			{
				grdSaleReturn.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdSaleReturn.RootTable.Columns[9].Selectable = true;
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableBatchOnSale").ToString(), "True", TextCompare: false) == 0)
			{
				grdSaleReturn.RootTable.Columns[6].Visible = true;
				grdSaleReturn.RootTable.Columns[6].Selectable = true;
				grdSaleReturn.RootTable.Columns[6].Width = 60;
			}
			else
			{
				grdSaleReturn.RootTable.Columns[6].Visible = false;
			}
			grdSaleReturn.RootTable.Columns[15].Selectable = false;
			grdSaleReturn.RootTable.Columns[16].Selectable = false;
			grdSaleReturn.RootTable.Columns[13].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdSaleReturn.AllowRemoveColumns = InheritableBoolean.False;
			grdSaleReturn.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdSaleReturn.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			grdSaleReturn.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
			grdSaleReturn.RootTable.Columns[25].AggregateFunction = AggregateFunction.Sum;
			grdSaleReturn.EnterKeyBehavior = EnterKeyBehavior.NextCell;
			txtNetTotal.Font = new Font(txtNetTotal.Font.FontFamily, 32f, FontStyle.Bold);
			txtCash.Font = new Font(txtCash.Font.FontFamily, 16f, FontStyle.Bold);
			txtBalance.Font = new Font(txtBalance.Font.FontFamily, 16f, FontStyle.Bold);
			if (mobjControllist["btnGridDelete"] == null)
			{
				grdSaleReturn.RootTable.Columns[17].Visible = false;
				grdSaleReturn.AllowDelete = InheritableBoolean.False;
			}
			else
			{
				grdSaleReturn.RootTable.Columns[17].Visible = true;
				grdSaleReturn.AllowDelete = InheritableBoolean.True;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSaleReturn", grdSaleReturn);
			grdSaleReturn.RootTable.Columns[29].Visible = false;
			grdSaleReturn.RootTable.Columns[30].Visible = false;
			try
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("SaleGridColSettings");
				if (systemConfigurationValue.Length > 0)
				{
					string[] array = systemConfigurationValue.Split(',');
					string[] array2 = array;
					foreach (string text in array2)
					{
						string[] array3 = text.Split('|');
						grdSaleReturn.RootTable.Columns[array3[0].ToString()].Width = Conversions.ToInteger(array3[1].ToString());
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			DataTable dataTable = (DataTable)grdSaleReturn.DataSource;
			if (dataTable != null)
			{
				dataTable.Columns[16].Expression = "([Rate]*[Qty])-[Discount]";
				dataTable.Columns[15].Expression = "[Unit Discount]*[Qty]";
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private double GetNetTotalValue()
	{
		txtCustomerDiscount.Text = Strings.Format(Math.Round(Conversion.Val(Conversions.ToString(GetCustomerDiscountValue()).ToString().Replace("'", "")), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		grdSaleReturn.Update();
		grdSaleReturn.UpdateData();
		bool flag = false;
		DataTable dataTable = (DataTable)grdSaleReturn.DataSource;
		dataTable.AcceptChanges();
		double num = 0.0;
		double num2 = 0.0;
		foreach (DataRow row in dataTable.Rows)
		{
			row[25] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(row["Unit"].ToString().ToString(), "Pack", TextCompare: false) == 0, RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversion.Val(row["Con_Factor"].ToString()) > 0.0, Math.Round(Conversion.Val(row["VatRate"].ToString()), global::Utility.Utility.gintAmountRound) * Conversion.Val(row["QTY"].ToString()) * Conversion.Val(row["Con_Factor"].ToString()), Math.Round(Conversion.Val(row["VatRate"].ToString()), global::Utility.Utility.gintAmountRound) * Conversion.Val(row["QTY"].ToString()))), Math.Round(Conversion.Val(row["VatRate"].ToString()), global::Utility.Utility.gintAmountRound) * Conversion.Val(row["QTY"].ToString())));
			if ((PriceIncludeVat && !DiscountFromTagPrice) ? true : false)
			{
				num2 = Math.Round(Math.Round(Conversion.Val(row[9].ToString()), global::Utility.Utility.gintAmountRound) * Conversion.Val(row[13].ToString()), global::Utility.Utility.gintAmountRound) - Math.Round(Conversion.Val(row[15].ToString()), global::Utility.Utility.gintAmountRound);
				num = Conversion.Val(row[9].ToString()) * Conversion.Val(row[13].ToString()) - Conversion.Val(row[15].ToString());
				row[27] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(row[11].ToString(), "Value", TextCompare: false) == 0, Math.Round(num, global::Utility.Utility.gintAmountRound), Math.Round(num2, global::Utility.Utility.gintAmountRound)));
			}
			else
			{
				num = Conversion.Val(row[9].ToString()) * Conversion.Val(row[13].ToString()) - Conversion.Val(row[15].ToString());
				row[27] = Math.Round(num, global::Utility.Utility.gintAmountRound);
			}
			if (Math.Round(Conversion.Val(row["VatRate"].ToString()), global::Utility.Utility.gintAmountRound) != 0.0)
			{
				flag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(row["priceincludevat"]));
			}
			dataTable.AcceptChanges();
		}
		grdSaleReturn.Update();
		grdSaleReturn.UpdateData();
		txtCustomerDiscount.Text = Strings.Format(Math.Round(Conversion.Val(Conversions.ToString(GetCustomerDiscountValue()).ToString().Replace("'", "")), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		if (grdSaleReturn.RowCount > 0)
		{
			num4 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[13], AggregateFunction.Sum))), global::Utility.Utility.gintQtyRound);
			num5 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[15], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
			num3 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[16], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
			num6 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[25], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
			if (double.IsNaN(num6))
			{
				num6 = 0.0;
			}
			if ((PriceIncludeVat && !DiscountFromTagPrice) ? true : false)
			{
				num3 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[27], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
			}
			grdSaleReturn.GetTotalRow().Cells[13].Text = Strings.Format(Math.Round(num4, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdSaleReturn.GetTotalRow().Cells[15].Text = Strings.Format(Math.Round(num5, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			grdSaleReturn.GetTotalRow().Cells[16].Text = Strings.Format(Math.Round(num3, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			grdSaleReturn.GetTotalRow().Cells[25].Text = Strings.Format(Math.Round(num6, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		if (num6 != 0.0)
		{
			txtVAT.Text = Strings.Format(Math.Round(num6, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		txtGrossTotal.Text = Strings.Format(Math.Round(num3, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		double num7 = Math.Round(Conversion.Val(txtCustomerDiscount.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound);
		bool isApplicableOnAllSales = false;
		if (grdSaleReturn.RowCount > 0)
		{
			txtMarketingDiscount.Text = Strings.Format(Math.Round(SaleAndReturnDAL.GetMarketingDiscountValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDate(Conversions.ToString(dtSaleDate.Value.Date) + " " + dtSaleTime.Text), Conversion.Val(txtGrossTotal.Text.Replace(",", "")) - Conversion.Val(txtCustomerDiscount.Text.Replace(",", "")), ref isApplicableOnAllSales), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		else
		{
			txtMarketingDiscount.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		UpdateExpressions();
		dataTable.AcceptChanges();
		grdSaleReturn.Update();
		grdSaleReturn.UpdateData();
		num6 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[25], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
		if (double.IsNaN(num6))
		{
			num6 = 0.0;
		}
		if ((PriceIncludeVat && !DiscountFromTagPrice) ? true : false)
		{
			num3 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[27], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
		}
		num6 = Conversions.ToDouble(Operators.AddObject(num6, grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[28], AggregateFunction.Sum)));
		if ((Conversion.Val(txtVAT.Text) != 0.0 && num6 != 0.0) ? true : false)
		{
			txtVAT.Text = Strings.Format(Math.Round(num6, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		double num8 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(chkMarketDiscount.Checked, txtMarketingDiscount.Text.Replace(",", ""), 0))), global::Utility.Utility.gintAmountRound);
		Type typeFromHandle = typeof(Math);
		object[] array = new object[2]
		{
			Operators.SubtractObject(num3, Operators.AddObject(Interaction.IIf(chkMarketDiscount.Checked, num8, 0), num7)),
			global::Utility.Utility.gintAmountRound
		};
		object[] arguments = array;
		bool[] array2 = new bool[2] { false, true };
		object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
		if (array2[1])
		{
			global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
		}
		object objectValue = RuntimeHelpers.GetObjectValue(obj);
		TextBox textBox = txtNetGrossTotal;
		Type typeFromHandle2 = typeof(Math);
		object[] array3 = new object[2]
		{
			Operators.SubtractObject(num3, Operators.AddObject(Interaction.IIf(chkMarketDiscount.Checked, num8, 0), num7)),
			global::Utility.Utility.gintAmountRound
		};
		object[] arguments2 = array3;
		array2 = new bool[2] { false, true };
		object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
		if (array2[1])
		{
			global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
		}
		textBox.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj2), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		double num9 = Math.Round(Conversion.Val(txtAdjustment.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound);
		double num10 = Math.Round(Conversion.Val(txtVAT.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound);
		bool priceIncludeVat = PriceIncludeVat;
		TextBox textBox2 = txtNetTotal;
		Type typeFromHandle3 = typeof(Math);
		array3 = new object[2]
		{
			Operators.AddObject(objectValue, Operators.AddObject(num9, Interaction.IIf(priceIncludeVat, 0, num10))),
			global::Utility.Utility.gintAmountRound
		};
		object[] arguments3 = array3;
		array2 = new bool[2] { false, true };
		object obj3 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array2);
		if (array2[1])
		{
			global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
		}
		textBox2.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj3), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		if ((PriceIncludeVat && !DiscountFromTagPrice) ? true : false)
		{
			if (ShowTagPrice)
			{
				TextBox textBox3 = txtNetTotal;
				Type typeFromHandle4 = typeof(Math);
				array3 = new object[2]
				{
					Operators.AddObject(objectValue, num9),
					global::Utility.Utility.gintAmountRound
				};
				object[] arguments4 = array3;
				array2 = new bool[2] { false, true };
				object obj4 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array2);
				if (array2[1])
				{
					global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
				}
				textBox3.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj4), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else
			{
				TextBox textBox4 = txtNetTotal;
				Type typeFromHandle5 = typeof(Math);
				array3 = new object[2]
				{
					Operators.AddObject(objectValue, num9 + num10),
					global::Utility.Utility.gintAmountRound
				};
				object[] arguments5 = array3;
				array2 = new bool[2] { false, true };
				object obj5 = NewLateBinding.LateGet(null, typeFromHandle5, "Round", arguments5, null, null, array2);
				if (array2[1])
				{
					global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
				}
				textBox4.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj5), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
		}
		else if (!flag)
		{
			TextBox textBox5 = txtNetTotal;
			Type typeFromHandle6 = typeof(Math);
			array3 = new object[2]
			{
				Operators.AddObject(objectValue, num9),
				global::Utility.Utility.gintAmountRound
			};
			object[] arguments6 = array3;
			array2 = new bool[2] { false, true };
			object obj6 = NewLateBinding.LateGet(null, typeFromHandle6, "Round", arguments6, null, null, array2);
			if (array2[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
			}
			textBox5.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj6), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		txtNetTotal.Text = Strings.Format(Math.Round(NetTotal, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		chkMarketDiscount.Enabled = !isApplicableOnAllSales;
		if (txtadditionalVat.Visible)
		{
			double num11 = 0.0;
			double num12 = 0.0;
			num11 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[28], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
			num12 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[25], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
			txtadditionalVat.Text = Strings.Format(Math.Round(num11, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtVATValue.Text = Strings.Format(Math.Round(num12, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		txtCash_TextChanged(txtCash, null);
		double result = default(double);
		return result;
	}

	private double GetCustomerDiscountValue()
	{
		double result = default(double);
		try
		{
			grdSaleReturn.UpdateData();
			double num = 0.0;
			if (grdSaleReturn != null && grdSaleReturn.RowCount > 0)
			{
				GridEXRow[] rows = grdSaleReturn.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					DataTable dataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMultipleLineItemDisCounts.ToString()], "[Customer Type ID]=" + Conversions.ToString(txtCustomer.CustomerTypeID) + " and [Line Item ID]=" + gridEXRow.Cells["Line Item"].Value.ToString() + "").ToTable("Itesm");
					if (dataTable.Rows.Count > 0)
					{
						if (!(Conversion.Val(txtCustomer.CustomerTypeID) > 0.0))
						{
							continue;
						}
						num = ((!PriceIncludeVat) ? (num + Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[9].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[14].Value))) * Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Discount Percentage"])) / 100.0, global::Utility.Utility.gintAmountRound), global::Utility.Utility.gintAmountRound) * Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[13].Value))) : (num + Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[9].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[14].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[10].Value))) * Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Discount Percentage"])) / 100.0, global::Utility.Utility.gintAmountRound), global::Utility.Utility.gintAmountRound) * Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[13].Value))));
						if (!(Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[1].Value)) > 0.0))
						{
							gridEXRow.BeginEdit();
							if (PriceIncludeVat)
							{
								gridEXRow.Cells[20].Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[9].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[14].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[10].Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Discount Percentage"])) / 100.0, global::Utility.Utility.gintAmountRound);
							}
							else
							{
								gridEXRow.Cells[20].Value = Math.Round((Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[9].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[14].Value))) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Discount Percentage"])) / 100.0, global::Utility.Utility.gintAmountRound);
							}
							gridEXRow.EndEdit();
						}
					}
					else if (Conversion.Val(gridEXRow.Cells[20].Value.ToString()) != 0.0)
					{
						gridEXRow.BeginEdit();
						gridEXRow.Cells[20].Value = 0;
						gridEXRow.EndEdit();
					}
				}
				num = Conversions.ToDouble(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[26], AggregateFunction.Sum));
				grdSaleReturn.UpdateData();
				grdSaleReturn.Update();
				((DataTable)grdSaleReturn.DataSource).AcceptChanges();
				result = num;
				return result;
			}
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

	private void UpdateExpressions()
	{
		DataTable dataTable = (DataTable)grdSaleReturn.DataSource;
		double num = Conversions.ToDouble(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[16], AggregateFunction.Sum));
		if (num == 0.0)
		{
			num = 1.0;
		}
		dataTable.Columns[22].Expression = "(([Total]/" + Conversions.ToString(num) + ")*" + Conversions.ToString(Conversion.Val(txtAdjustment.Text.ToString().Replace(",", ""))) + ")/iif([Qty]=0,1,[Qty])";
		dataTable.Columns[23].Expression = Conversions.ToString(Interaction.IIf(chkMarketDiscount.Checked, "(([Total]/" + Conversions.ToString(num) + ")*" + Conversions.ToString(Conversion.Val(txtMarketingDiscount.Text.ToString().Replace(",", ""))) + ")/iif([Qty]=0,1,[Qty])", "0"));
		dataTable.AcceptChanges();
		grdSaleReturn.UpdateData();
	}

	private void txtCash_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtCash.Text.Trim()))
			{
				txtCash.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			if (Conversion.Val(txtCash.Text.Replace(",", "")) <= 0.0)
			{
				txtCash.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtBalance.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtCash.SelectAll();
				return;
			}
			double num = Math.Round(Conversion.Val(txtCash.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound) - Math.Round(Conversion.Val(txtNetTotal.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound);
			if (grdSaleReturn.RowCount > 0)
			{
				if (optCashCredit.Checked)
				{
					txtBalance.Text = Strings.Format(Math.Abs(num), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				else
				{
					txtBalance.Text = Strings.Format(num, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				if (Conversion.Val(txtBalance.Text) < 0.0)
				{
					txtBalance.ForeColor = Color.Red;
				}
				else
				{
					txtBalance.ForeColor = Color.Blue;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void grdSaleReturn_FormattingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[16].Text = Strings.Format(Conversion.Val(e.Row.Cells[16].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[13].Text = Strings.Format(Conversion.Val(e.Row.Cells[13].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				e.Row.Cells[15].Text = Strings.Format(Conversion.Val(e.Row.Cells[15].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else if (e.Row.RowType == RowType.Record)
			{
				e.Row.Cells[16].Text = Strings.Format(Conversion.Val(e.Row.Cells[16].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[0].Text = Conversions.ToString(checked(e.Row.RowIndex + 1));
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

	private void txtNetTotal_TextChanged(object sender, EventArgs e)
	{
		if (Conversion.Val(txtNetTotal.Text) >= 0.0)
		{
			txtNetTotal.ForeColor = Color.Black;
		}
		else
		{
			txtNetTotal.ForeColor = Color.Red;
		}
	}

	public void DoNothing(ref object item)
	{
	}
}
