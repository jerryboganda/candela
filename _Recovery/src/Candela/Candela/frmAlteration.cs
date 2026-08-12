using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAlteration : Form, IGeneral, IReportsInterface
{
	private enum EnumTabPages
	{
		pgCustomerAlter,
		pgCustomerSearch
	}

	private enum OrderType
	{
		Alteration,
		Order
	}

	private enum EnumGridSearch
	{
		OrderAltrationID,
		ShopName,
		RefNo,
		OrderNo,
		OrderDate,
		TryDate,
		DeliveryDate,
		CustomerName,
		CustomerAddress,
		CustomerContactNo,
		TotalAmount,
		AdvanceReceived,
		RefType,
		status,
		Comments,
		BalanceAmount,
		RemainingBalance,
		PaymentModeForAdvance,
		CreditCardIDForAdvance,
		PaymentModeForBalance,
		CreditCardIDForBalance,
		ClearAtShopDate,
		ClearAtShopComments,
		TimeBarredDate,
		TimeBarredComments,
		Delivered,
		IsLayWayOrder,
		Cancel_Amount,
		Remarks
	}

	private enum EnumGrdCustomDetails
	{
		CustomFieldID,
		LabelName,
		LabelGroup,
		Sort_Order,
		CustomFieldText
	}

	private enum EnumGridDtlEntry
	{
		SalelinetemID,
		OrderAltrationDtlID,
		ShopID,
		OrderAltrationID,
		ItemName,
		Qty,
		UnitPrice,
		Garment,
		Fabric,
		Occasion,
		Embroidery,
		Instructions,
		TotalPrice,
		Sale_Item_ID,
		Sale_Disc_ID,
		Sale_Unit_Disc,
		Delete
	}

	private enum EnumFillModalFor
	{
		UPDATEBALANCE,
		CLOSEORDER,
		TIMEBARRED
	}

	public enum EnumSaleTransactionType
	{
		Cash = 1,
		CreditCard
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

	[AccessedThroughProperty("TabOrderSearch")]
	private TabControl _TabOrderSearch;

	[AccessedThroughProperty("TabPgNewOrderAlteration")]
	private TabPage _TabPgNewOrderAlteration;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpMultipleMemberSearch")]
	private GroupBox _grpMultipleMemberSearch;

	[AccessedThroughProperty("grpClosing")]
	private GroupBox _grpClosing;

	[AccessedThroughProperty("btnTimeBarred")]
	private Button _btnTimeBarred;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("txtTimeBarredComments")]
	private TextBox _txtTimeBarredComments;

	[AccessedThroughProperty("txtClosingComments")]
	private TextBox _txtClosingComments;

	[AccessedThroughProperty("dtpTimeBarred")]
	private DateTimePicker _dtpTimeBarred;

	[AccessedThroughProperty("dtpClosingDate")]
	private DateTimePicker _dtpClosingDate;

	[AccessedThroughProperty("grpClosingPaymentMode")]
	private GroupBox _grpClosingPaymentMode;

	[AccessedThroughProperty("optClosingCreditCard")]
	private RadioButton _optClosingCreditCard;

	[AccessedThroughProperty("optClosingCash")]
	private RadioButton _optClosingCash;

	[AccessedThroughProperty("lblClosingCreditCard")]
	private Label _lblClosingCreditCard;

	[AccessedThroughProperty("lblClosingCash")]
	private Label _lblClosingCash;

	[AccessedThroughProperty("ddlClosingPayMode")]
	private ComboBox _ddlClosingPayMode;

	[AccessedThroughProperty("btnBalanceUpdate")]
	private Button _btnBalanceUpdate;

	[AccessedThroughProperty("txtNewReceipt")]
	private TextBox _txtNewReceipt;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtClosingBalance")]
	private TextBox _txtClosingBalance;

	[AccessedThroughProperty("lblBalance")]
	private Label _lblBalance;

	[AccessedThroughProperty("txtClosingAdvance")]
	private TextBox _txtClosingAdvance;

	[AccessedThroughProperty("txtClosingTotal")]
	private TextBox _txtClosingTotal;

	[AccessedThroughProperty("lblClosingTotal")]
	private Label _lblClosingTotal;

	[AccessedThroughProperty("lblClosingAdvance")]
	private Label _lblClosingAdvance;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("grpPaymentMode")]
	private GroupBox _grpPaymentMode;

	[AccessedThroughProperty("optCreditCard")]
	private RadioButton _optCreditCard;

	[AccessedThroughProperty("optCash")]
	private RadioButton _optCash;

	[AccessedThroughProperty("lblCreditCard")]
	private Label _lblCreditCard;

	[AccessedThroughProperty("lblCredit")]
	private Label _lblCredit;

	[AccessedThroughProperty("cboCreditCard")]
	private ComboBox _cboCreditCard;

	[AccessedThroughProperty("txtAdvance")]
	private TextBox _txtAdvance;

	[AccessedThroughProperty("lblTotal")]
	private Label _lblTotal;

	[AccessedThroughProperty("lblAdvance")]
	private Label _lblAdvance;

	[AccessedThroughProperty("txtTotal")]
	private TextBox _txtTotal;

	[AccessedThroughProperty("grdDtlInput")]
	private GroupBox _grdDtlInput;

	[AccessedThroughProperty("grdDetailEntry")]
	private GridEX _grdDetailEntry;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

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

	[AccessedThroughProperty("optNewOrder")]
	private RadioButton _optNewOrder;

	[AccessedThroughProperty("optAlteration")]
	private RadioButton _optAlteration;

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

	[AccessedThroughProperty("txtDescription")]
	private TextBox _txtDescription;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("btnReset")]
	private Button _btnReset;

	[AccessedThroughProperty("grpOrderStatus")]
	private GroupBox _grpOrderStatus;

	[AccessedThroughProperty("ddlSearchStatus")]
	private ComboBox _ddlSearchStatus;

	[AccessedThroughProperty("lblSearchMobile")]
	private Label _lblSearchMobile;

	[AccessedThroughProperty("grpOrderType")]
	private GroupBox _grpOrderType;

	[AccessedThroughProperty("optSearchBoth")]
	private RadioButton _optSearchBoth;

	[AccessedThroughProperty("optSearchAlteration")]
	private RadioButton _optSearchAlteration;

	[AccessedThroughProperty("optSearchNewOrder")]
	private RadioButton _optSearchNewOrder;

	[AccessedThroughProperty("grpRefRange")]
	private GroupBox _grpRefRange;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtRange2")]
	private TextBox _txtRange2;

	[AccessedThroughProperty("txtRange1")]
	private TextBox _txtRange1;

	[AccessedThroughProperty("grpSeacrhPhoneCustomer")]
	private GroupBox _grpSeacrhPhoneCustomer;

	[AccessedThroughProperty("txtSearchCustomer")]
	private TextBox _txtSearchCustomer;

	[AccessedThroughProperty("txtSearchPhone")]
	private TextBox _txtSearchPhone;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("chkPrintInvoice")]
	private CheckBox _chkPrintInvoice;

	[AccessedThroughProperty("grpProductSKU")]
	private GroupBox _grpProductSKU;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("chkHold")]
	private CheckBox _chkHold;

	[AccessedThroughProperty("btnCopyNew")]
	private Button _btnCopyNew;

	[AccessedThroughProperty("chkShowOpenOrder")]
	private CheckBox _chkShowOpenOrder;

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

	[AccessedThroughProperty("ddlLineItem")]
	private ComboBox _ddlLineItem;

	[AccessedThroughProperty("btn3Print")]
	private Button _btn3Print;

	[AccessedThroughProperty("txtCustomer")]
	private TextBox _txtCustomer;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("btnDeliverOrder")]
	private Button _btnDeliverOrder;

	[AccessedThroughProperty("grpDO")]
	private GroupBox _grpDO;

	[AccessedThroughProperty("optAllDO")]
	private RadioButton _optAllDO;

	[AccessedThroughProperty("optUnDelivered")]
	private RadioButton _optUnDelivered;

	[AccessedThroughProperty("optDelivered")]
	private RadioButton _optDelivered;

	[AccessedThroughProperty("chkLayWay")]
	private CheckBox _chkLayWay;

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

	[AccessedThroughProperty("btnReportNewWitOutCost")]
	private ToolStripMenuItem _btnReportNewWitOutCost;

	[AccessedThroughProperty("ToolStripMenuItem1")]
	private ToolStripMenuItem _ToolStripMenuItem1;

	[AccessedThroughProperty("ToolStripMenuItem2")]
	private ToolStripMenuItem _ToolStripMenuItem2;

	[AccessedThroughProperty("ToolStripMenuItem3")]
	private ToolStripMenuItem _ToolStripMenuItem3;

	[AccessedThroughProperty("ToolStripMenuItem4")]
	private ToolStripMenuItem _ToolStripMenuItem4;

	[AccessedThroughProperty("ToolStripMenuItem5")]
	private ToolStripMenuItem _ToolStripMenuItem5;

	[AccessedThroughProperty("ToolStripMenuItem6")]
	private ToolStripMenuItem _ToolStripMenuItem6;

	[AccessedThroughProperty("ToolStripMenuItem7")]
	private ToolStripMenuItem _ToolStripMenuItem7;

	[AccessedThroughProperty("ToolStripMenuItem8")]
	private ToolStripMenuItem _ToolStripMenuItem8;

	[AccessedThroughProperty("ToolStripMenuItem9")]
	private ToolStripMenuItem _ToolStripMenuItem9;

	[AccessedThroughProperty("ToolStripMenuItem10")]
	private ToolStripMenuItem _ToolStripMenuItem10;

	[AccessedThroughProperty("ToolStripMenuItem11")]
	private ToolStripMenuItem _ToolStripMenuItem11;

	[AccessedThroughProperty("ToolStripMenuItem12")]
	private ToolStripMenuItem _ToolStripMenuItem12;

	[AccessedThroughProperty("ToolStripMenuItem13")]
	private ToolStripMenuItem _ToolStripMenuItem13;

	[AccessedThroughProperty("ToolStripMenuItem14")]
	private ToolStripMenuItem _ToolStripMenuItem14;

	[AccessedThroughProperty("ToolStripMenuItem15")]
	private ToolStripMenuItem _ToolStripMenuItem15;

	[AccessedThroughProperty("ToolStripMenuItem16")]
	private ToolStripMenuItem _ToolStripMenuItem16;

	[AccessedThroughProperty("ToolStripMenuItem17")]
	private ToolStripMenuItem _ToolStripMenuItem17;

	[AccessedThroughProperty("ToolStripMenuItem18")]
	private ToolStripMenuItem _ToolStripMenuItem18;

	[AccessedThroughProperty("ToolStripMenuItem19")]
	private ToolStripMenuItem _ToolStripMenuItem19;

	[AccessedThroughProperty("ToolStripMenuItem20")]
	private ToolStripMenuItem _ToolStripMenuItem20;

	[AccessedThroughProperty("ToolStripMenuItem21")]
	private ToolStripMenuItem _ToolStripMenuItem21;

	[AccessedThroughProperty("ToolStripMenuItem22")]
	private ToolStripMenuItem _ToolStripMenuItem22;

	[AccessedThroughProperty("ToolStripMenuItem23")]
	private ToolStripMenuItem _ToolStripMenuItem23;

	[AccessedThroughProperty("ToolStripMenuItem24")]
	private ToolStripMenuItem _ToolStripMenuItem24;

	[AccessedThroughProperty("ToolStripMenuItem25")]
	private ToolStripMenuItem _ToolStripMenuItem25;

	[AccessedThroughProperty("ToolStripMenuItem26")]
	private ToolStripMenuItem _ToolStripMenuItem26;

	[AccessedThroughProperty("ToolStripMenuItem27")]
	private ToolStripMenuItem _ToolStripMenuItem27;

	[AccessedThroughProperty("ToolStripMenuItem28")]
	private ToolStripMenuItem _ToolStripMenuItem28;

	[AccessedThroughProperty("ToolStripMenuItem29")]
	private ToolStripMenuItem _ToolStripMenuItem29;

	[AccessedThroughProperty("ToolStripMenuItem30")]
	private ToolStripMenuItem _ToolStripMenuItem30;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("ToolStrip1")]
	private ToolStrip _ToolStrip1;

	[AccessedThroughProperty("btnReports")]
	private ToolStripSplitButton _btnReports;

	[AccessedThroughProperty("btnPrintCustmerSpecialOrder")]
	private ToolStripMenuItem _btnPrintCustmerSpecialOrder;

	[AccessedThroughProperty("btnPrint3Inch")]
	private ToolStripMenuItem _btnPrint3Inch;

	[AccessedThroughProperty("lnkCustomDetails")]
	private LinkLabel _lnkCustomDetails;

	[AccessedThroughProperty("CandelaKELDataSetBindingSource")]
	private BindingSource _CandelaKELDataSetBindingSource;

	[AccessedThroughProperty("CandelaKELDataSet")]
	private CandelaKELDataSet _CandelaKELDataSet;

	[AccessedThroughProperty("grdCustomDetails")]
	private GridEX _grdCustomDetails;

	[AccessedThroughProperty("grpCancelOrder")]
	private GroupBox _grpCancelOrder;

	[AccessedThroughProperty("btnCancelOrder")]
	private Button _btnCancelOrder;

	[AccessedThroughProperty("lblRemarks")]
	private Label _lblRemarks;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("lblAmount")]
	private Label _lblAmount;

	[AccessedThroughProperty("txtCancelAmount")]
	private TextBox _txtCancelAmount;

	[AccessedThroughProperty("btnDetailsUpdate")]
	private Button _btnDetailsUpdate;

	private NameValueCollection mobjControlList;

	private CustomerAlteration mobjModel;

	private CustomerAlterationDtlItems mObjDtlModal;

	private int intPKID;

	private string StrStatus;

	private string ListOfDeletedIDs;

	private string StrGeneralCond;

	private DateTime DBTransDate;

	private SaleAndReturn mobjSaleModel;

	private int mintPkId;

	private int intShopID;

	private int intSaleID;

	private string strSaleID;

	private bool isEnabledDeliverOrder;

	private bool isBalanceUpdated;

	private double Remaining_Balance;

	private SMSConfigurationDAL objdall;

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
			TabControlEventHandler value2 = TabOrderSearch_Selected;
			if (_TabOrderSearch != null)
			{
				_TabOrderSearch.Selected -= value2;
			}
			_TabOrderSearch = value;
			if (_TabOrderSearch != null)
			{
				_TabOrderSearch.Selected += value2;
			}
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
			_TabPgNewOrderAlteration = value;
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

	internal virtual GroupBox grpMultipleMemberSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMultipleMemberSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMultipleMemberSearch = value;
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

	internal virtual Button btnTimeBarred
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTimeBarred;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTimeBarred_Click;
			if (_btnTimeBarred != null)
			{
				_btnTimeBarred.Click -= value2;
			}
			_btnTimeBarred = value;
			if (_btnTimeBarred != null)
			{
				_btnTimeBarred.Click += value2;
			}
		}
	}

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
		}
	}

	internal virtual TextBox txtTimeBarredComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTimeBarredComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTimeBarredComments = value;
		}
	}

	internal virtual TextBox txtClosingComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosingComments = value;
		}
	}

	internal virtual DateTimePicker dtpTimeBarred
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTimeBarred;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTimeBarred = value;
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

	internal virtual RadioButton optClosingCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _optClosingCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optClosingCreditCard_CheckedChanged;
			if (_optClosingCreditCard != null)
			{
				_optClosingCreditCard.CheckedChanged -= value2;
			}
			_optClosingCreditCard = value;
			if (_optClosingCreditCard != null)
			{
				_optClosingCreditCard.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optClosingCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _optClosingCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optClosingCash = value;
		}
	}

	internal virtual Label lblClosingCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingCreditCard = value;
		}
	}

	internal virtual Label lblClosingCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblClosingCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblClosingCash = value;
		}
	}

	internal virtual ComboBox ddlClosingPayMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlClosingPayMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlClosingPayMode = value;
		}
	}

	internal virtual Button btnBalanceUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBalanceUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBalanceUpdate_Click;
			if (_btnBalanceUpdate != null)
			{
				_btnBalanceUpdate.Click -= value2;
			}
			_btnBalanceUpdate = value;
			if (_btnBalanceUpdate != null)
			{
				_btnBalanceUpdate.Click += value2;
			}
		}
	}

	internal virtual TextBox txtNewReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNewReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtNewReceipt_KeyPress;
			EventHandler value3 = txtNewReceipt_TextChanged;
			if (_txtNewReceipt != null)
			{
				_txtNewReceipt.KeyPress -= value2;
				_txtNewReceipt.TextChanged -= value3;
			}
			_txtNewReceipt = value;
			if (_txtNewReceipt != null)
			{
				_txtNewReceipt.KeyPress += value2;
				_txtNewReceipt.TextChanged += value3;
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

	internal virtual TextBox txtClosingBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosingBalance = value;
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

	internal virtual TextBox txtClosingAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosingAdvance = value;
		}
	}

	internal virtual TextBox txtClosingTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtClosingTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtClosingTotal = value;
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
			EventHandler value2 = optCreditCard_CheckedChanged;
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
			_optCash = value;
		}
	}

	internal virtual Label lblCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCreditCard = value;
		}
	}

	internal virtual Label lblCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCredit = value;
		}
	}

	internal virtual ComboBox cboCreditCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCreditCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCreditCard = value;
		}
	}

	internal virtual TextBox txtAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtAdvance_TextChanged;
			if (_txtAdvance != null)
			{
				_txtAdvance.TextChanged -= value2;
			}
			_txtAdvance = value;
			if (_txtAdvance != null)
			{
				_txtAdvance.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotal = value;
		}
	}

	internal virtual Label lblAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdvance = value;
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

	internal virtual GroupBox grdDtlInput
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDtlInput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDtlInput = value;
		}
	}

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
			EventHandler value2 = grdDetailEntry_RecordsDeleted;
			EventHandler value3 = grdDetailEntry_RecordAdded;
			EventHandler value4 = grdDetailEntry_GotFocus;
			CancelEventHandler value5 = grdDetailEntry_DeletingRecords;
			ColumnActionEventHandler value6 = grdDetailEntry_ColumnButtonClick;
			ColumnActionEventHandler value7 = grdDetailEntry_CellUpdated;
			CancelEventHandler value8 = grdDetailEntry_AddingRecord;
			if (_grdDetailEntry != null)
			{
				_grdDetailEntry.RecordsDeleted -= value2;
				_grdDetailEntry.RecordAdded -= value3;
				_grdDetailEntry.GotFocus -= value4;
				_grdDetailEntry.DeletingRecords -= value5;
				_grdDetailEntry.ColumnButtonClick -= value6;
				_grdDetailEntry.CellUpdated -= value7;
				_grdDetailEntry.AddingRecord -= value8;
			}
			_grdDetailEntry = value;
			if (_grdDetailEntry != null)
			{
				_grdDetailEntry.RecordsDeleted += value2;
				_grdDetailEntry.RecordAdded += value3;
				_grdDetailEntry.GotFocus += value4;
				_grdDetailEntry.DeletingRecords += value5;
				_grdDetailEntry.ColumnButtonClick += value6;
				_grdDetailEntry.CellUpdated += value7;
				_grdDetailEntry.AddingRecord += value8;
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

	internal virtual RadioButton optNewOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _optNewOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optNewOrder = value;
		}
	}

	internal virtual RadioButton optAlteration
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAlteration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAlteration = value;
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
			EventHandler value2 = GroupBox10_Enter;
			if (_GroupBox10 != null)
			{
				_GroupBox10.Enter -= value2;
			}
			_GroupBox10 = value;
			if (_GroupBox10 != null)
			{
				_GroupBox10.Enter += value2;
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
			EventHandler value2 = grdAllRecords_DoubleClick;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			EventHandler value4 = grdAllRecords_RowCountChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
				_grdAllRecords.RowCountChanged -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.SelectionChanged += value3;
				_grdAllRecords.RowCountChanged += value4;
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

	internal virtual Label lblSearchMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSearchMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSearchMobile = value;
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

	internal virtual RadioButton optSearchBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSearchBoth = value;
		}
	}

	internal virtual RadioButton optSearchAlteration
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchAlteration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSearchAlteration = value;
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
			EventHandler value2 = txtRange2_TextChanged;
			if (_txtRange2 != null)
			{
				_txtRange2.TextChanged -= value2;
			}
			_txtRange2 = value;
			if (_txtRange2 != null)
			{
				_txtRange2.TextChanged += value2;
			}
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
			EventHandler value2 = txtRange1_TextChanged;
			if (_txtRange1 != null)
			{
				_txtRange1.TextChanged -= value2;
			}
			_txtRange1 = value;
			if (_txtRange1 != null)
			{
				_txtRange1.TextChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpSeacrhPhoneCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSeacrhPhoneCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSeacrhPhoneCustomer = value;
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

	internal virtual GroupBox grpProductSKU
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProductSKU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProductSKU = value;
		}
	}

	internal virtual uiCtrlProductCode txtProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProductCode_GetProduct;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct -= obj;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual CheckBox chkHold
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHold_CheckedChanged;
			if (_chkHold != null)
			{
				_chkHold.CheckedChanged -= value2;
			}
			_chkHold = value;
			if (_chkHold != null)
			{
				_chkHold.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnCopyNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCopyNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopyNew_Click;
			if (_btnCopyNew != null)
			{
				_btnCopyNew.Click -= value2;
			}
			_btnCopyNew = value;
			if (_btnCopyNew != null)
			{
				_btnCopyNew.Click += value2;
			}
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
			EventHandler value2 = CheckBox1_CheckedChanged;
			if (_chkShowOpenOrder != null)
			{
				_chkShowOpenOrder.CheckedChanged -= value2;
			}
			_chkShowOpenOrder = value;
			if (_chkShowOpenOrder != null)
			{
				_chkShowOpenOrder.CheckedChanged += value2;
			}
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

	internal virtual ComboBox ddlLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlLineItem = value;
		}
	}

	internal virtual Button btn3Print
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn3Print;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn3Print_Click;
			if (_btn3Print != null)
			{
				_btn3Print.Click -= value2;
			}
			_btn3Print = value;
			if (_btn3Print != null)
			{
				_btn3Print.Click += value2;
			}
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

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlCustomerCode.Customer obj = UiCtrlCustomerCode1_GetCustomer;
			uiCtrlCustomerCode.KeyDownEventHandler obj2 = UiCtrlCustomerCode1_KeyDown;
			if (_UiCtrlCustomerCode1 != null)
			{
				_UiCtrlCustomerCode1.GetCustomer -= obj;
				_UiCtrlCustomerCode1.KeyDown -= obj2;
			}
			_UiCtrlCustomerCode1 = value;
			if (_UiCtrlCustomerCode1 != null)
			{
				_UiCtrlCustomerCode1.GetCustomer += obj;
				_UiCtrlCustomerCode1.KeyDown += obj2;
			}
		}
	}

	internal virtual Button btnDeliverOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeliverOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeliverOrder_Click;
			if (_btnDeliverOrder != null)
			{
				_btnDeliverOrder.Click -= value2;
			}
			_btnDeliverOrder = value;
			if (_btnDeliverOrder != null)
			{
				_btnDeliverOrder.Click += value2;
			}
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

	internal virtual CheckBox chkLayWay
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLayWay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkLayWay_CheckedChanged;
			if (_chkLayWay != null)
			{
				_chkLayWay.CheckedChanged -= value2;
			}
			_chkLayWay = value;
			if (_chkLayWay != null)
			{
				_chkLayWay.CheckedChanged += value2;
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
			_btnReport = value;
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
			_btnNewReport = value;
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
			_btnReportNew = value;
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
			_btnPrevCostReport = value;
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
			_btnReport3Inch = value;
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
			_btnReportNewWitOutCost = value;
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

	internal virtual ToolStripMenuItem ToolStripMenuItem2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem2 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem3 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem4 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem5 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem6 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem7
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem7 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem8
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem8 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem9
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem9 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem10
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem10 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem11 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem12
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem12 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem13
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem13 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem14
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem14 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem15
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem15 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem16
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem16 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem17
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem17 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem18
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem18 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem19
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem19 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem20
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem20 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem21
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem21 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem22
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem22 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem23
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem23 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem24
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem24 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem25
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem25 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem26
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem26 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem27
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem27 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem28
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem28 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem29
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem29 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem30
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripMenuItem30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripMenuItem30 = value;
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

	internal virtual ToolStripMenuItem btnPrintCustmerSpecialOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintCustmerSpecialOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintCustmerSpecialOrder_Click;
			if (_btnPrintCustmerSpecialOrder != null)
			{
				_btnPrintCustmerSpecialOrder.Click -= value2;
			}
			_btnPrintCustmerSpecialOrder = value;
			if (_btnPrintCustmerSpecialOrder != null)
			{
				_btnPrintCustmerSpecialOrder.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnPrint3Inch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint3Inch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintCustmerSpecialOrder_Click;
			if (_btnPrint3Inch != null)
			{
				_btnPrint3Inch.Click -= value2;
			}
			_btnPrint3Inch = value;
			if (_btnPrint3Inch != null)
			{
				_btnPrint3Inch.Click += value2;
			}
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

	internal virtual BindingSource CandelaKELDataSetBindingSource
	{
		[DebuggerNonUserCode]
		get
		{
			return _CandelaKELDataSetBindingSource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CandelaKELDataSetBindingSource = value;
		}
	}

	internal virtual CandelaKELDataSet CandelaKELDataSet
	{
		[DebuggerNonUserCode]
		get
		{
			return _CandelaKELDataSet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CandelaKELDataSet = value;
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
			_grdCustomDetails = value;
		}
	}

	internal virtual GroupBox grpCancelOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCancelOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCancelOrder = value;
		}
	}

	internal virtual Button btnCancelOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelOrder_Click;
			if (_btnCancelOrder != null)
			{
				_btnCancelOrder.Click -= value2;
			}
			_btnCancelOrder = value;
			if (_btnCancelOrder != null)
			{
				_btnCancelOrder.Click += value2;
			}
		}
	}

	internal virtual Label lblRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRemarks = value;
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

	internal virtual Label lblAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAmount = value;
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
			EventHandler value2 = txtCancelAmount_TextChanged;
			if (_txtCancelAmount != null)
			{
				_txtCancelAmount.TextChanged -= value2;
			}
			_txtCancelAmount = value;
			if (_txtCancelAmount != null)
			{
				_txtCancelAmount.TextChanged += value2;
			}
		}
	}

	internal virtual Button btnDetailsUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDetailsUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDetailsUpdate_Click;
			if (_btnDetailsUpdate != null)
			{
				_btnDetailsUpdate.Click -= value2;
			}
			_btnDetailsUpdate = value;
			if (_btnDetailsUpdate != null)
			{
				_btnDetailsUpdate.Click += value2;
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
		this.components = new System.ComponentModel.Container();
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
		this.btnCopyNew = new System.Windows.Forms.Button();
		this.TabOrderSearch = new System.Windows.Forms.TabControl();
		this.TabPgNewOrderAlteration = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpMultipleMemberSearch = new System.Windows.Forms.GroupBox();
		this.lnkCustomDetails = new System.Windows.Forms.LinkLabel();
		this.grpProductSKU = new System.Windows.Forms.GroupBox();
		this.chkLayWay = new System.Windows.Forms.CheckBox();
		this.ddlLineItem = new System.Windows.Forms.ComboBox();
		this.chkHold = new System.Windows.Forms.CheckBox();
		this.txtProductCode = new Candela.uiCtrlProductCode();
		this.chkPrintInvoice = new System.Windows.Forms.CheckBox();
		this.grpClosing = new System.Windows.Forms.GroupBox();
		this.btnTimeBarred = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.txtTimeBarredComments = new System.Windows.Forms.TextBox();
		this.txtClosingComments = new System.Windows.Forms.TextBox();
		this.dtpTimeBarred = new System.Windows.Forms.DateTimePicker();
		this.dtpClosingDate = new System.Windows.Forms.DateTimePicker();
		this.grpClosingPaymentMode = new System.Windows.Forms.GroupBox();
		this.optClosingCreditCard = new System.Windows.Forms.RadioButton();
		this.optClosingCash = new System.Windows.Forms.RadioButton();
		this.lblClosingCreditCard = new System.Windows.Forms.Label();
		this.lblClosingCash = new System.Windows.Forms.Label();
		this.ddlClosingPayMode = new System.Windows.Forms.ComboBox();
		this.btnBalanceUpdate = new System.Windows.Forms.Button();
		this.txtNewReceipt = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtClosingBalance = new System.Windows.Forms.TextBox();
		this.lblBalance = new System.Windows.Forms.Label();
		this.txtClosingAdvance = new System.Windows.Forms.TextBox();
		this.txtClosingTotal = new System.Windows.Forms.TextBox();
		this.lblClosingTotal = new System.Windows.Forms.Label();
		this.lblClosingAdvance = new System.Windows.Forms.Label();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.grpCancelOrder = new System.Windows.Forms.GroupBox();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.lblAmount = new System.Windows.Forms.Label();
		this.txtCancelAmount = new System.Windows.Forms.TextBox();
		this.btnCancelOrder = new System.Windows.Forms.Button();
		this.lblRemarks = new System.Windows.Forms.Label();
		this.btnDeliverOrder = new System.Windows.Forms.Button();
		this.grpPaymentMode = new System.Windows.Forms.GroupBox();
		this.optCreditCard = new System.Windows.Forms.RadioButton();
		this.optCash = new System.Windows.Forms.RadioButton();
		this.lblCreditCard = new System.Windows.Forms.Label();
		this.lblCredit = new System.Windows.Forms.Label();
		this.cboCreditCard = new System.Windows.Forms.ComboBox();
		this.txtAdvance = new System.Windows.Forms.TextBox();
		this.lblTotal = new System.Windows.Forms.Label();
		this.lblAdvance = new System.Windows.Forms.Label();
		this.txtTotal = new System.Windows.Forms.TextBox();
		this.grdDtlInput = new System.Windows.Forms.GroupBox();
		this.grdDetailEntry = new Janus.Windows.GridEX.GridEX();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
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
		this.optNewOrder = new System.Windows.Forms.RadioButton();
		this.optAlteration = new System.Windows.Forms.RadioButton();
		this.lblNewOrder = new System.Windows.Forms.Label();
		this.lblAlteration = new System.Windows.Forms.Label();
		this.lblCustomer = new System.Windows.Forms.Label();
		this.txtPhone = new System.Windows.Forms.TextBox();
		this.lblPhone = new System.Windows.Forms.Label();
		this.grpTechDtl = new System.Windows.Forms.GroupBox();
		this.btnDetailsUpdate = new System.Windows.Forms.Button();
		this.grdCustomDetails = new Janus.Windows.GridEX.GridEX();
		this.txtDescription = new System.Windows.Forms.TextBox();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.ToolStrip1 = new System.Windows.Forms.ToolStrip();
		this.btnReports = new System.Windows.Forms.ToolStripSplitButton();
		this.btnPrintCustmerSpecialOrder = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrint3Inch = new System.Windows.Forms.ToolStripMenuItem();
		this.grpDO = new System.Windows.Forms.GroupBox();
		this.optAllDO = new System.Windows.Forms.RadioButton();
		this.optUnDelivered = new System.Windows.Forms.RadioButton();
		this.optDelivered = new System.Windows.Forms.RadioButton();
		this.btn3Print = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.btnReset = new System.Windows.Forms.Button();
		this.grpOrderStatus = new System.Windows.Forms.GroupBox();
		this.ddlSearchStatus = new System.Windows.Forms.ComboBox();
		this.lblSearchMobile = new System.Windows.Forms.Label();
		this.grpOrderType = new System.Windows.Forms.GroupBox();
		this.optSearchBoth = new System.Windows.Forms.RadioButton();
		this.optSearchAlteration = new System.Windows.Forms.RadioButton();
		this.optSearchNewOrder = new System.Windows.Forms.RadioButton();
		this.grpRefRange = new System.Windows.Forms.GroupBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtRange2 = new System.Windows.Forms.TextBox();
		this.txtRange1 = new System.Windows.Forms.TextBox();
		this.grpSearchDates = new System.Windows.Forms.GroupBox();
		this.optSearchAllDates = new System.Windows.Forms.RadioButton();
		this.optTryDates = new System.Windows.Forms.RadioButton();
		this.optSearchOrderDates = new System.Windows.Forms.RadioButton();
		this.optDeliveryDates = new System.Windows.Forms.RadioButton();
		this.dtpSearchStartDate = new System.Windows.Forms.DateTimePicker();
		this.dtpSearchEndDate = new System.Windows.Forms.DateTimePicker();
		this.grpSeacrhPhoneCustomer = new System.Windows.Forms.GroupBox();
		this.chkShowOpenOrder = new System.Windows.Forms.CheckBox();
		this.txtSearchCustomer = new System.Windows.Forms.TextBox();
		this.txtSearchPhone = new System.Windows.Forms.TextBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.CandelaKELDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
		this.CandelaKELDataSet = new Candela.CandelaKELDataSet();
		this.btnReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnNewReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnReportNew = new System.Windows.Forms.ToolStripMenuItem();
		this.btnPrevCostReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnReport3Inch = new System.Windows.Forms.ToolStripMenuItem();
		this.btnReportNewWitOutCost = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem9 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem10 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem11 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem12 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem13 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem14 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem15 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem16 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem17 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem18 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem19 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem20 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem21 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem22 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem23 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem24 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem25 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem26 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem27 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem28 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem29 = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripMenuItem30 = new System.Windows.Forms.ToolStripMenuItem();
		this.Panel1.SuspendLayout();
		this.TabOrderSearch.SuspendLayout();
		this.TabPgNewOrderAlteration.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpMultipleMemberSearch.SuspendLayout();
		this.grpProductSKU.SuspendLayout();
		this.grpClosing.SuspendLayout();
		this.grpClosingPaymentMode.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.grpCancelOrder.SuspendLayout();
		this.grpPaymentMode.SuspendLayout();
		this.grdDtlInput.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDetailEntry).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.grpAlteration.SuspendLayout();
		this.grpTechDtl.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomDetails).BeginInit();
		this.TabPage1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox9.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.ToolStrip1.SuspendLayout();
		this.grpDO.SuspendLayout();
		this.grpOrderStatus.SuspendLayout();
		this.grpOrderType.SuspendLayout();
		this.grpRefRange.SuspendLayout();
		this.grpSearchDates.SuspendLayout();
		this.grpSeacrhPhoneCustomer.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.CandelaKELDataSetBindingSource).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CandelaKELDataSet).BeginInit();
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
		System.Drawing.Point location = new System.Drawing.Point(3, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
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
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 2;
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
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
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
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.btnCopyNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCopyNew.Image = Candela.My.Resources.Resources.Cancel;
		System.Windows.Forms.Button button21 = this.btnCopyNew;
		location = new System.Drawing.Point(718, 140);
		button21.Location = location;
		this.btnCopyNew.Name = "btnCopyNew";
		System.Windows.Forms.Button button22 = this.btnCopyNew;
		size = new System.Drawing.Size(80, 25);
		button22.Size = size;
		this.btnCopyNew.TabIndex = 9;
		this.btnCopyNew.Tag = "HideText";
		this.btnCopyNew.Text = " ";
		this.btnCopyNew.UseVisualStyleBackColor = true;
		this.TabOrderSearch.Controls.Add(this.TabPgNewOrderAlteration);
		this.TabOrderSearch.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabOrderSearch = this.TabOrderSearch;
		location = new System.Drawing.Point(-1, 0);
		tabOrderSearch.Location = location;
		System.Windows.Forms.TabControl tabOrderSearch2 = this.TabOrderSearch;
		margin = new System.Windows.Forms.Padding(0);
		tabOrderSearch2.Margin = margin;
		this.TabOrderSearch.Name = "TabOrderSearch";
		System.Windows.Forms.TabControl tabOrderSearch3 = this.TabOrderSearch;
		location = new System.Drawing.Point(0, 0);
		tabOrderSearch3.Padding = location;
		this.TabOrderSearch.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabOrderSearch4 = this.TabOrderSearch;
		size = new System.Drawing.Size(1028, 555);
		tabOrderSearch4.Size = size;
		this.TabOrderSearch.TabIndex = 0;
		this.TabPgNewOrderAlteration.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgNewOrderAlteration = this.TabPgNewOrderAlteration;
		location = new System.Drawing.Point(4, 22);
		tabPgNewOrderAlteration.Location = location;
		System.Windows.Forms.TabPage tabPgNewOrderAlteration2 = this.TabPgNewOrderAlteration;
		margin = new System.Windows.Forms.Padding(0);
		tabPgNewOrderAlteration2.Margin = margin;
		this.TabPgNewOrderAlteration.Name = "TabPgNewOrderAlteration";
		System.Windows.Forms.TabPage tabPgNewOrderAlteration3 = this.TabPgNewOrderAlteration;
		size = new System.Drawing.Size(1020, 529);
		tabPgNewOrderAlteration3.Size = size;
		this.TabPgNewOrderAlteration.TabIndex = 0;
		this.TabPgNewOrderAlteration.Text = "Customer Special Orders";
		this.TabPgNewOrderAlteration.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpMultipleMemberSearch);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 5);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 522);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpMultipleMemberSearch.Controls.Add(this.lnkCustomDetails);
		this.grpMultipleMemberSearch.Controls.Add(this.grpProductSKU);
		this.grpMultipleMemberSearch.Controls.Add(this.chkPrintInvoice);
		this.grpMultipleMemberSearch.Controls.Add(this.grpClosing);
		this.grpMultipleMemberSearch.Controls.Add(this.GroupBox6);
		this.grpMultipleMemberSearch.Controls.Add(this.grdDtlInput);
		this.grpMultipleMemberSearch.Controls.Add(this.GroupBox4);
		this.grpMultipleMemberSearch.Controls.Add(this.grpTechDtl);
		System.Windows.Forms.GroupBox groupBox3 = this.grpMultipleMemberSearch;
		location = new System.Drawing.Point(6, 8);
		groupBox3.Location = location;
		this.grpMultipleMemberSearch.Name = "grpMultipleMemberSearch";
		System.Windows.Forms.GroupBox groupBox4 = this.grpMultipleMemberSearch;
		size = new System.Drawing.Size(998, 510);
		groupBox4.Size = size;
		this.grpMultipleMemberSearch.TabIndex = 0;
		this.grpMultipleMemberSearch.TabStop = false;
		this.lnkCustomDetails.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lnkCustomDetails;
		location = new System.Drawing.Point(900, 8);
		linkLabel.Location = location;
		this.lnkCustomDetails.Name = "lnkCustomDetails";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lnkCustomDetails;
		size = new System.Drawing.Size(77, 13);
		linkLabel2.Size = size;
		this.lnkCustomDetails.TabIndex = 1;
		this.lnkCustomDetails.TabStop = true;
		this.lnkCustomDetails.Text = "Custom Details";
		this.grpProductSKU.Controls.Add(this.chkLayWay);
		this.grpProductSKU.Controls.Add(this.ddlLineItem);
		this.grpProductSKU.Controls.Add(this.chkHold);
		this.grpProductSKU.Controls.Add(this.txtProductCode);
		this.grpProductSKU.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpProductSKU;
		location = new System.Drawing.Point(7, 171);
		groupBox5.Location = location;
		this.grpProductSKU.Name = "grpProductSKU";
		System.Windows.Forms.GroupBox groupBox6 = this.grpProductSKU;
		size = new System.Drawing.Size(500, 39);
		groupBox6.Size = size;
		this.grpProductSKU.TabIndex = 1;
		this.grpProductSKU.TabStop = false;
		this.grpProductSKU.Text = "Qty/ Product (SKU)";
		this.chkLayWay.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkLayWay;
		location = new System.Drawing.Point(270, 18);
		checkBox.Location = location;
		this.chkLayWay.Name = "chkLayWay";
		System.Windows.Forms.CheckBox checkBox2 = this.chkLayWay;
		size = new System.Drawing.Size(68, 17);
		checkBox2.Size = size;
		this.chkLayWay.TabIndex = 51;
		this.chkLayWay.TabStop = false;
		this.chkLayWay.Text = "Lay Way";
		this.chkLayWay.UseVisualStyleBackColor = true;
		this.ddlLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlLineItem;
		location = new System.Drawing.Point(344, 14);
		comboBox.Location = location;
		this.ddlLineItem.Name = "ddlLineItem";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlLineItem;
		size = new System.Drawing.Size(150, 21);
		comboBox2.Size = size;
		this.ddlLineItem.TabIndex = 50;
		this.ddlLineItem.Tag = "";
		this.ddlLineItem.Visible = false;
		this.chkHold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHold;
		location = new System.Drawing.Point(219, 18);
		checkBox3.Location = location;
		this.chkHold.Name = "chkHold";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHold;
		size = new System.Drawing.Size(48, 17);
		checkBox4.Size = size;
		this.chkHold.TabIndex = 2;
		this.chkHold.TabStop = false;
		this.chkHold.Text = "Hold";
		this.chkHold.UseVisualStyleBackColor = true;
		this.txtProductCode.AllowHold = false;
		this.txtProductCode.AllowiWeightBarCodeScanning = true;
		this.txtProductCode.ApplyLineItemFilter = true;
		this.txtProductCode.BarcodeType = "";
		this.txtProductCode.batchNo = "";
		this.txtProductCode.ClearAfterSelection = true;
		this.txtProductCode.CombinitionCode = "";
		this.txtProductCode.CombinitionID = 0;
		this.txtProductCode.CombinitionName = "";
		this.txtProductCode.CompleteLengthWhenEmpty = true;
		this.txtProductCode.ConFactor = 1.0;
		this.txtProductCode.CostPrice = 0.0;
		this.txtProductCode.CustomerBarCodeEnabled = true;
		this.txtProductCode.EditMask = null;
		this.txtProductCode.FilterByLineItemCombo = null;
		this.txtProductCode.IsLoyaltyClubItem = false;
		this.txtProductCode.IsNestedBarcode = false;
		this.txtProductCode.IsNewRecord = false;
		this.txtProductCode.IsOneLoadLineItem = false;
		this.txtProductCode.IsWeightedBarcode = false;
		this.txtProductCode.KeepFocus = true;
		this.txtProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductCode.LastSelectedLineItem = null;
		this.txtProductCode.LineItemID = 0;
		this.txtProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.txtProductCode;
		location = new System.Drawing.Point(7, 15);
		obj.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		this.txtProductCode.NestedBarcodeID = 0L;
		this.txtProductCode.NestedBarcodePackQty = 0.0;
		this.txtProductCode.NewMode = false;
		this.txtProductCode.Price = 0.0;
		this.txtProductCode.ProdControl = null;
		this.txtProductCode.ProductCode = "";
		this.txtProductCode.ProductCombinitionID = 0;
		this.txtProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductID = 0;
		this.txtProductCode.ProductItemID = 0;
		this.txtProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtProductCode;
		size = new System.Drawing.Size(197, 20);
		obj2.Size = size;
		this.txtProductCode.SizeCode = "";
		this.txtProductCode.SizeID = 0;
		this.txtProductCode.SizeName = "";
		this.txtProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.txtProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.txtProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.txtProductCode.Stock = 0.0;
		this.txtProductCode.SupplierID = "";
		this.txtProductCode.TabIndex = 1;
		this.txtProductCode.Tag = "IsRequired";
		this.txtProductCode.UsingForSessions = false;
		this.txtProductCode.VAT = 0.0;
		this.txtProductCode.VatType = "";
		this.txtProductCode.VatValue = 0.0;
		this.txtProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.chkPrintInvoice.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkPrintInvoice;
		location = new System.Drawing.Point(4, 488);
		checkBox5.Location = location;
		this.chkPrintInvoice.Name = "chkPrintInvoice";
		System.Windows.Forms.CheckBox checkBox6 = this.chkPrintInvoice;
		size = new System.Drawing.Size(85, 17);
		checkBox6.Size = size;
		this.chkPrintInvoice.TabIndex = 3;
		this.chkPrintInvoice.Text = "Print Invoice";
		this.chkPrintInvoice.UseVisualStyleBackColor = true;
		this.grpClosing.Controls.Add(this.btnTimeBarred);
		this.grpClosing.Controls.Add(this.btnClose);
		this.grpClosing.Controls.Add(this.txtTimeBarredComments);
		this.grpClosing.Controls.Add(this.txtClosingComments);
		this.grpClosing.Controls.Add(this.dtpTimeBarred);
		this.grpClosing.Controls.Add(this.dtpClosingDate);
		this.grpClosing.Controls.Add(this.grpClosingPaymentMode);
		this.grpClosing.Controls.Add(this.btnBalanceUpdate);
		this.grpClosing.Controls.Add(this.txtNewReceipt);
		this.grpClosing.Controls.Add(this.Label9);
		this.grpClosing.Controls.Add(this.txtClosingBalance);
		this.grpClosing.Controls.Add(this.lblBalance);
		this.grpClosing.Controls.Add(this.txtClosingAdvance);
		this.grpClosing.Controls.Add(this.txtClosingTotal);
		this.grpClosing.Controls.Add(this.lblClosingTotal);
		this.grpClosing.Controls.Add(this.lblClosingAdvance);
		this.grpClosing.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpClosing;
		location = new System.Drawing.Point(514, 178);
		groupBox7.Location = location;
		this.grpClosing.Name = "grpClosing";
		System.Windows.Forms.GroupBox groupBox8 = this.grpClosing;
		size = new System.Drawing.Size(475, 222);
		groupBox8.Size = size;
		this.grpClosing.TabIndex = 5;
		this.grpClosing.TabStop = false;
		this.grpClosing.Text = "Closing";
		System.Windows.Forms.Button button23 = this.btnTimeBarred;
		location = new System.Drawing.Point(379, 158);
		button23.Location = location;
		this.btnTimeBarred.Name = "btnTimeBarred";
		System.Windows.Forms.Button button24 = this.btnTimeBarred;
		size = new System.Drawing.Size(81, 22);
		button24.Size = size;
		this.btnTimeBarred.TabIndex = 15;
		this.btnTimeBarred.Tag = "HideText";
		this.btnTimeBarred.Text = "Time Barred";
		this.btnTimeBarred.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnClose;
		location = new System.Drawing.Point(379, 129);
		button25.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button26 = this.btnClose;
		size = new System.Drawing.Size(81, 22);
		button26.Size = size;
		this.btnClose.TabIndex = 12;
		this.btnClose.Tag = "HideText";
		this.btnClose.Text = "Close";
		this.btnClose.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtTimeBarredComments;
		location = new System.Drawing.Point(112, 159);
		textBox.Location = location;
		this.txtTimeBarredComments.MaxLength = 250;
		this.txtTimeBarredComments.Name = "txtTimeBarredComments";
		System.Windows.Forms.TextBox textBox2 = this.txtTimeBarredComments;
		size = new System.Drawing.Size(255, 20);
		textBox2.Size = size;
		this.txtTimeBarredComments.TabIndex = 14;
		this.txtTimeBarredComments.Tag = "";
		this.txtTimeBarredComments.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtClosingComments;
		location = new System.Drawing.Point(112, 130);
		textBox3.Location = location;
		this.txtClosingComments.MaxLength = 250;
		this.txtClosingComments.Name = "txtClosingComments";
		System.Windows.Forms.TextBox textBox4 = this.txtClosingComments;
		size = new System.Drawing.Size(255, 20);
		textBox4.Size = size;
		this.txtClosingComments.TabIndex = 11;
		this.txtClosingComments.Tag = "";
		this.txtClosingComments.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.dtpTimeBarred.CustomFormat = "dd/MM/yyyy";
		this.dtpTimeBarred.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTimeBarred;
		location = new System.Drawing.Point(9, 159);
		dateTimePicker.Location = location;
		this.dtpTimeBarred.Name = "dtpTimeBarred";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTimeBarred;
		size = new System.Drawing.Size(100, 20);
		dateTimePicker2.Size = size;
		this.dtpTimeBarred.TabIndex = 13;
		this.dtpClosingDate.CustomFormat = "dd/MM/yyyy";
		this.dtpClosingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpClosingDate;
		location = new System.Drawing.Point(9, 130);
		dateTimePicker3.Location = location;
		this.dtpClosingDate.Name = "dtpClosingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpClosingDate;
		size = new System.Drawing.Size(100, 20);
		dateTimePicker4.Size = size;
		this.dtpClosingDate.TabIndex = 10;
		this.grpClosingPaymentMode.Controls.Add(this.optClosingCreditCard);
		this.grpClosingPaymentMode.Controls.Add(this.optClosingCash);
		this.grpClosingPaymentMode.Controls.Add(this.lblClosingCreditCard);
		this.grpClosingPaymentMode.Controls.Add(this.lblClosingCash);
		this.grpClosingPaymentMode.Controls.Add(this.ddlClosingPayMode);
		System.Windows.Forms.GroupBox groupBox9 = this.grpClosingPaymentMode;
		location = new System.Drawing.Point(239, 19);
		groupBox9.Location = location;
		this.grpClosingPaymentMode.Name = "grpClosingPaymentMode";
		System.Windows.Forms.GroupBox groupBox10 = this.grpClosingPaymentMode;
		size = new System.Drawing.Size(224, 68);
		groupBox10.Size = size;
		this.grpClosingPaymentMode.TabIndex = 9;
		this.grpClosingPaymentMode.TabStop = false;
		this.grpClosingPaymentMode.Text = "Mode of Payment";
		this.optClosingCreditCard.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optClosingCreditCard;
		location = new System.Drawing.Point(201, 20);
		radioButton.Location = location;
		this.optClosingCreditCard.Name = "optClosingCreditCard";
		System.Windows.Forms.RadioButton radioButton2 = this.optClosingCreditCard;
		size = new System.Drawing.Size(14, 13);
		radioButton2.Size = size;
		this.optClosingCreditCard.TabIndex = 3;
		this.optClosingCreditCard.TabStop = true;
		this.optClosingCreditCard.UseVisualStyleBackColor = true;
		this.optClosingCash.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optClosingCash;
		location = new System.Drawing.Point(53, 20);
		radioButton3.Location = location;
		this.optClosingCash.Name = "optClosingCash";
		System.Windows.Forms.RadioButton radioButton4 = this.optClosingCash;
		size = new System.Drawing.Size(14, 13);
		radioButton4.Size = size;
		this.optClosingCash.TabIndex = 1;
		this.optClosingCash.TabStop = true;
		this.optClosingCash.Tag = "Alteration";
		this.optClosingCash.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblClosingCreditCard;
		location = new System.Drawing.Point(129, 19);
		label.Location = location;
		this.lblClosingCreditCard.Name = "lblClosingCreditCard";
		System.Windows.Forms.Label label2 = this.lblClosingCreditCard;
		size = new System.Drawing.Size(71, 15);
		label2.Size = size;
		this.lblClosingCreditCard.TabIndex = 2;
		this.lblClosingCreditCard.Text = "Credit Card";
		System.Windows.Forms.Label label3 = this.lblClosingCash;
		location = new System.Drawing.Point(5, 19);
		label3.Location = location;
		this.lblClosingCash.Name = "lblClosingCash";
		System.Windows.Forms.Label label4 = this.lblClosingCash;
		size = new System.Drawing.Size(42, 15);
		label4.Size = size;
		this.lblClosingCash.TabIndex = 0;
		this.lblClosingCash.Text = "Cash";
		this.ddlClosingPayMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlClosingPayMode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlClosingPayMode;
		location = new System.Drawing.Point(8, 41);
		comboBox3.Location = location;
		this.ddlClosingPayMode.Name = "ddlClosingPayMode";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlClosingPayMode;
		size = new System.Drawing.Size(207, 21);
		comboBox4.Size = size;
		this.ddlClosingPayMode.TabIndex = 4;
		this.ddlClosingPayMode.Tag = "IsRequired";
		System.Windows.Forms.Button button27 = this.btnBalanceUpdate;
		location = new System.Drawing.Point(240, 101);
		button27.Location = location;
		this.btnBalanceUpdate.Name = "btnBalanceUpdate";
		System.Windows.Forms.Button button28 = this.btnBalanceUpdate;
		size = new System.Drawing.Size(92, 22);
		button28.Size = size;
		this.btnBalanceUpdate.TabIndex = 8;
		this.btnBalanceUpdate.Tag = "HideText";
		this.btnBalanceUpdate.Text = "Balance Update";
		this.btnBalanceUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtNewReceipt;
		location = new System.Drawing.Point(80, 102);
		textBox5.Location = location;
		this.txtNewReceipt.MaxLength = 8;
		this.txtNewReceipt.Name = "txtNewReceipt";
		System.Windows.Forms.TextBox textBox6 = this.txtNewReceipt;
		size = new System.Drawing.Size(148, 20);
		textBox6.Size = size;
		this.txtNewReceipt.TabIndex = 7;
		this.txtNewReceipt.Tag = "";
		this.txtNewReceipt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label5 = this.Label9;
		location = new System.Drawing.Point(11, 105);
		label5.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label6 = this.Label9;
		size = new System.Drawing.Size(75, 15);
		label6.Size = size;
		this.Label9.TabIndex = 6;
		this.Label9.Text = "New Receipt";
		System.Windows.Forms.TextBox textBox7 = this.txtClosingBalance;
		location = new System.Drawing.Point(80, 76);
		textBox7.Location = location;
		this.txtClosingBalance.MaxLength = 5;
		this.txtClosingBalance.Name = "txtClosingBalance";
		this.txtClosingBalance.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtClosingBalance;
		size = new System.Drawing.Size(148, 20);
		textBox8.Size = size;
		this.txtClosingBalance.TabIndex = 5;
		this.txtClosingBalance.Tag = "";
		this.txtClosingBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label7 = this.lblBalance;
		location = new System.Drawing.Point(11, 79);
		label7.Location = location;
		this.lblBalance.Name = "lblBalance";
		System.Windows.Forms.Label label8 = this.lblBalance;
		size = new System.Drawing.Size(50, 15);
		label8.Size = size;
		this.lblBalance.TabIndex = 4;
		this.lblBalance.Text = "Balance Due";
		System.Windows.Forms.TextBox textBox9 = this.txtClosingAdvance;
		location = new System.Drawing.Point(80, 50);
		textBox9.Location = location;
		this.txtClosingAdvance.MaxLength = 5;
		this.txtClosingAdvance.Name = "txtClosingAdvance";
		this.txtClosingAdvance.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtClosingAdvance;
		size = new System.Drawing.Size(148, 20);
		textBox10.Size = size;
		this.txtClosingAdvance.TabIndex = 3;
		this.txtClosingAdvance.Tag = "";
		this.txtClosingAdvance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox11 = this.txtClosingTotal;
		location = new System.Drawing.Point(80, 21);
		textBox11.Location = location;
		this.txtClosingTotal.MaxLength = 5;
		this.txtClosingTotal.Name = "txtClosingTotal";
		this.txtClosingTotal.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtClosingTotal;
		size = new System.Drawing.Size(148, 20);
		textBox12.Size = size;
		this.txtClosingTotal.TabIndex = 1;
		this.txtClosingTotal.Tag = "";
		this.txtClosingTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label9 = this.lblClosingTotal;
		location = new System.Drawing.Point(11, 26);
		label9.Location = location;
		this.lblClosingTotal.Name = "lblClosingTotal";
		System.Windows.Forms.Label label10 = this.lblClosingTotal;
		size = new System.Drawing.Size(48, 15);
		label10.Size = size;
		this.lblClosingTotal.TabIndex = 0;
		this.lblClosingTotal.Text = "Total Amount";
		System.Windows.Forms.Label label11 = this.lblClosingAdvance;
		location = new System.Drawing.Point(11, 53);
		label11.Location = location;
		this.lblClosingAdvance.Name = "lblClosingAdvance";
		System.Windows.Forms.Label label12 = this.lblClosingAdvance;
		size = new System.Drawing.Size(56, 15);
		label12.Size = size;
		this.lblClosingAdvance.TabIndex = 2;
		this.lblClosingAdvance.Text = "Advance";
		this.GroupBox6.Controls.Add(this.grpCancelOrder);
		this.GroupBox6.Controls.Add(this.btnDeliverOrder);
		this.GroupBox6.Controls.Add(this.grpPaymentMode);
		this.GroupBox6.Controls.Add(this.txtAdvance);
		this.GroupBox6.Controls.Add(this.lblTotal);
		this.GroupBox6.Controls.Add(this.lblAdvance);
		this.GroupBox6.Controls.Add(this.txtTotal);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(6, 400);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(986, 82);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		this.grpCancelOrder.Controls.Add(this.txtRemarks);
		this.grpCancelOrder.Controls.Add(this.lblAmount);
		this.grpCancelOrder.Controls.Add(this.txtCancelAmount);
		this.grpCancelOrder.Controls.Add(this.btnCancelOrder);
		this.grpCancelOrder.Controls.Add(this.lblRemarks);
		System.Windows.Forms.GroupBox groupBox13 = this.grpCancelOrder;
		location = new System.Drawing.Point(508, 13);
		groupBox13.Location = location;
		this.grpCancelOrder.Name = "grpCancelOrder";
		System.Windows.Forms.GroupBox groupBox14 = this.grpCancelOrder;
		size = new System.Drawing.Size(472, 62);
		groupBox14.Size = size;
		this.grpCancelOrder.TabIndex = 17;
		this.grpCancelOrder.TabStop = false;
		this.grpCancelOrder.Text = "Cancel Order";
		System.Windows.Forms.TextBox textBox13 = this.txtRemarks;
		location = new System.Drawing.Point(98, 37);
		textBox13.Location = location;
		this.txtRemarks.MaxLength = 1500;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox14 = this.txtRemarks;
		size = new System.Drawing.Size(269, 20);
		textBox14.Size = size;
		this.txtRemarks.TabIndex = 20;
		this.txtRemarks.Tag = "";
		this.txtRemarks.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label13 = this.lblAmount;
		location = new System.Drawing.Point(11, 15);
		label13.Location = location;
		this.lblAmount.Name = "lblAmount";
		System.Windows.Forms.Label label14 = this.lblAmount;
		size = new System.Drawing.Size(57, 15);
		label14.Size = size;
		this.lblAmount.TabIndex = 19;
		this.lblAmount.Text = "Amount";
		System.Windows.Forms.TextBox textBox15 = this.txtCancelAmount;
		location = new System.Drawing.Point(98, 11);
		textBox15.Location = location;
		this.txtCancelAmount.MaxLength = 8;
		this.txtCancelAmount.Name = "txtCancelAmount";
		System.Windows.Forms.TextBox textBox16 = this.txtCancelAmount;
		size = new System.Drawing.Size(269, 20);
		textBox16.Size = size;
		this.txtCancelAmount.TabIndex = 18;
		this.txtCancelAmount.Tag = "";
		this.txtCancelAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button29 = this.btnCancelOrder;
		location = new System.Drawing.Point(379, 9);
		button29.Location = location;
		this.btnCancelOrder.Name = "btnCancelOrder";
		System.Windows.Forms.Button button30 = this.btnCancelOrder;
		size = new System.Drawing.Size(81, 22);
		button30.Size = size;
		this.btnCancelOrder.TabIndex = 16;
		this.btnCancelOrder.Tag = "HideText";
		this.btnCancelOrder.Text = "Cancel Order";
		this.btnCancelOrder.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label15 = this.lblRemarks;
		location = new System.Drawing.Point(11, 38);
		label15.Location = location;
		this.lblRemarks.Name = "lblRemarks";
		System.Windows.Forms.Label label16 = this.lblRemarks;
		size = new System.Drawing.Size(57, 15);
		label16.Size = size;
		this.lblRemarks.TabIndex = 16;
		this.lblRemarks.Text = "Remarks";
		System.Windows.Forms.Button button31 = this.btnDeliverOrder;
		location = new System.Drawing.Point(876, 51);
		button31.Location = location;
		this.btnDeliverOrder.Name = "btnDeliverOrder";
		System.Windows.Forms.Button button32 = this.btnDeliverOrder;
		size = new System.Drawing.Size(92, 22);
		button32.Size = size;
		this.btnDeliverOrder.TabIndex = 16;
		this.btnDeliverOrder.Tag = "";
		this.btnDeliverOrder.Text = "Deliver Order";
		this.btnDeliverOrder.UseVisualStyleBackColor = true;
		this.btnDeliverOrder.Visible = false;
		this.grpPaymentMode.Controls.Add(this.optCreditCard);
		this.grpPaymentMode.Controls.Add(this.optCash);
		this.grpPaymentMode.Controls.Add(this.lblCreditCard);
		this.grpPaymentMode.Controls.Add(this.lblCredit);
		this.grpPaymentMode.Controls.Add(this.cboCreditCard);
		System.Windows.Forms.GroupBox groupBox15 = this.grpPaymentMode;
		location = new System.Drawing.Point(6, 10);
		groupBox15.Location = location;
		this.grpPaymentMode.Name = "grpPaymentMode";
		System.Windows.Forms.GroupBox groupBox16 = this.grpPaymentMode;
		size = new System.Drawing.Size(224, 68);
		groupBox16.Size = size;
		this.grpPaymentMode.TabIndex = 0;
		this.grpPaymentMode.TabStop = false;
		this.grpPaymentMode.Text = "Mode of Payment";
		this.optCreditCard.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optCreditCard;
		location = new System.Drawing.Point(201, 17);
		radioButton5.Location = location;
		this.optCreditCard.Name = "optCreditCard";
		System.Windows.Forms.RadioButton radioButton6 = this.optCreditCard;
		size = new System.Drawing.Size(14, 13);
		radioButton6.Size = size;
		this.optCreditCard.TabIndex = 4;
		this.optCreditCard.TabStop = true;
		this.optCreditCard.UseVisualStyleBackColor = true;
		this.optCash.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optCash;
		location = new System.Drawing.Point(63, 20);
		radioButton7.Location = location;
		this.optCash.Name = "optCash";
		System.Windows.Forms.RadioButton radioButton8 = this.optCash;
		size = new System.Drawing.Size(14, 13);
		radioButton8.Size = size;
		this.optCash.TabIndex = 1;
		this.optCash.TabStop = true;
		this.optCash.Tag = "Alteration";
		this.optCash.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label17 = this.lblCreditCard;
		location = new System.Drawing.Point(129, 16);
		label17.Location = location;
		this.lblCreditCard.Name = "lblCreditCard";
		System.Windows.Forms.Label label18 = this.lblCreditCard;
		size = new System.Drawing.Size(71, 15);
		label18.Size = size;
		this.lblCreditCard.TabIndex = 2;
		this.lblCreditCard.Text = "Credit Card";
		System.Windows.Forms.Label label19 = this.lblCredit;
		location = new System.Drawing.Point(5, 19);
		label19.Location = location;
		this.lblCredit.Name = "lblCredit";
		System.Windows.Forms.Label label20 = this.lblCredit;
		size = new System.Drawing.Size(55, 15);
		label20.Size = size;
		this.lblCredit.TabIndex = 0;
		this.lblCredit.Text = "Cash";
		this.cboCreditCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCreditCard.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboCreditCard;
		location = new System.Drawing.Point(8, 39);
		comboBox5.Location = location;
		this.cboCreditCard.Name = "cboCreditCard";
		System.Windows.Forms.ComboBox comboBox6 = this.cboCreditCard;
		size = new System.Drawing.Size(207, 21);
		comboBox6.Size = size;
		this.cboCreditCard.TabIndex = 3;
		this.cboCreditCard.Tag = "";
		System.Windows.Forms.TextBox textBox17 = this.txtAdvance;
		location = new System.Drawing.Point(302, 53);
		textBox17.Location = location;
		this.txtAdvance.MaxLength = 8;
		this.txtAdvance.Name = "txtAdvance";
		System.Windows.Forms.TextBox textBox18 = this.txtAdvance;
		size = new System.Drawing.Size(148, 20);
		textBox18.Size = size;
		this.txtAdvance.TabIndex = 7;
		this.txtAdvance.Tag = "";
		this.txtAdvance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label21 = this.lblTotal;
		location = new System.Drawing.Point(240, 29);
		label21.Location = location;
		this.lblTotal.Name = "lblTotal";
		System.Windows.Forms.Label label22 = this.lblTotal;
		size = new System.Drawing.Size(48, 15);
		label22.Size = size;
		this.lblTotal.TabIndex = 1;
		this.lblTotal.Text = "Total Amount";
		System.Windows.Forms.Label label23 = this.lblAdvance;
		location = new System.Drawing.Point(239, 56);
		label23.Location = location;
		this.lblAdvance.Name = "lblAdvance";
		System.Windows.Forms.Label label24 = this.lblAdvance;
		size = new System.Drawing.Size(56, 15);
		label24.Size = size;
		this.lblAdvance.TabIndex = 3;
		this.lblAdvance.Text = "Advance";
		System.Windows.Forms.TextBox textBox19 = this.txtTotal;
		location = new System.Drawing.Point(302, 24);
		textBox19.Location = location;
		this.txtTotal.MaxLength = 5;
		this.txtTotal.Name = "txtTotal";
		this.txtTotal.ReadOnly = true;
		System.Windows.Forms.TextBox textBox20 = this.txtTotal;
		size = new System.Drawing.Size(148, 20);
		textBox20.Size = size;
		this.txtTotal.TabIndex = 2;
		this.txtTotal.Tag = "";
		this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grdDtlInput.Controls.Add(this.grdDetailEntry);
		this.grdDtlInput.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.grdDtlInput;
		location = new System.Drawing.Point(6, 208);
		groupBox17.Location = location;
		this.grdDtlInput.Name = "grdDtlInput";
		System.Windows.Forms.GroupBox groupBox18 = this.grdDtlInput;
		size = new System.Drawing.Size(501, 192);
		groupBox18.Size = size;
		this.grdDtlInput.TabIndex = 2;
		this.grdDtlInput.TabStop = false;
		this.grdDetailEntry.AllowAddNew = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDetailEntry.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDetailEntry.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDetailEntry.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDetailEntry.GroupByBoxVisible = false;
		this.grdDetailEntry.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDetailEntry;
		location = new System.Drawing.Point(8, 11);
		gridEX.Location = location;
		this.grdDetailEntry.Name = "grdDetailEntry";
		this.grdDetailEntry.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDetailEntry;
		size = new System.Drawing.Size(479, 177);
		gridEX2.Size = size;
		this.grdDetailEntry.TabIndex = 0;
		this.grdDetailEntry.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDetailEntry.Tag = "NotSearchScreen";
		this.grdDetailEntry.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox4.Controls.Add(this.UiCtrlCustomerCode1);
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
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox4;
		location = new System.Drawing.Point(6, 8);
		groupBox19.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox4;
		size = new System.Drawing.Size(502, 159);
		groupBox20.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.UiCtrlCustomerCode1.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode1.Alternate_Card_No = null;
		this.UiCtrlCustomerCode1.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode2 = this.UiCtrlCustomerCode1;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		uiCtrlCustomerCode2.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Card_Status = false;
		this.UiCtrlCustomerCode1.CustomerAddress = null;
		this.UiCtrlCustomerCode1.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode1.CustomerID = 0;
		this.UiCtrlCustomerCode1.CustomerName = null;
		this.UiCtrlCustomerCode1.CustomerTypeID = 0;
		this.UiCtrlCustomerCode1.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode1.EnableSecurity = false;
		this.UiCtrlCustomerCode1.FilterByShopID = 0;
		this.UiCtrlCustomerCode1.HaveEndDate = false;
		this.UiCtrlCustomerCode1.HelpKeyPressed = false;
		this.UiCtrlCustomerCode1.isCreditAllow = false;
		this.UiCtrlCustomerCode1.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode3 = this.UiCtrlCustomerCode1;
		location = new System.Drawing.Point(78, 46);
		uiCtrlCustomerCode3.Location = location;
		this.UiCtrlCustomerCode1.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode1.MobilePhone = null;
		this.UiCtrlCustomerCode1.Name = "UiCtrlCustomerCode1";
		card_Cash_Discount = (this.UiCtrlCustomerCode1.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Pin_Code = null;
		this.UiCtrlCustomerCode1.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode1.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode1.ShowAddCustomer = true;
		this.UiCtrlCustomerCode1.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode1.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode4 = this.UiCtrlCustomerCode1;
		size = new System.Drawing.Size(130, 20);
		uiCtrlCustomerCode4.Size = size;
		this.UiCtrlCustomerCode1.TabIndex = 3;
		this.UiCtrlCustomerCode1.Tag = "";
		this.UiCtrlCustomerCode1.ValidateByIds = false;
		System.Windows.Forms.TextBox textBox21 = this.txtCustomer;
		location = new System.Drawing.Point(214, 44);
		textBox21.Location = location;
		this.txtCustomer.MaxLength = 15;
		this.txtCustomer.Name = "txtCustomer";
		this.txtCustomer.ReadOnly = true;
		System.Windows.Forms.TextBox textBox22 = this.txtCustomer;
		size = new System.Drawing.Size(101, 20);
		textBox22.Size = size;
		this.txtCustomer.TabIndex = 4;
		this.txtCustomer.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox23 = this.txtRefNo;
		location = new System.Drawing.Point(78, 19);
		textBox23.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		this.txtRefNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox24 = this.txtRefNo;
		size = new System.Drawing.Size(130, 20);
		textBox24.Size = size;
		this.txtRefNo.TabIndex = 1;
		this.txtRefNo.Tag = "";
		System.Windows.Forms.Label label25 = this.lblDeliveryDate;
		location = new System.Drawing.Point(331, 138);
		label25.Location = location;
		this.lblDeliveryDate.Name = "lblDeliveryDate";
		System.Windows.Forms.Label label26 = this.lblDeliveryDate;
		size = new System.Drawing.Size(71, 17);
		label26.Size = size;
		this.lblDeliveryDate.TabIndex = 12;
		this.lblDeliveryDate.Text = "Delivery Date";
		System.Windows.Forms.Label label27 = this.lblRefNo;
		location = new System.Drawing.Point(6, 20);
		label27.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label28 = this.lblRefNo;
		size = new System.Drawing.Size(78, 15);
		label28.Size = size;
		this.lblRefNo.TabIndex = 0;
		this.lblRefNo.Text = "Ref #";
		this.dtpDeliveryDate.CustomFormat = "dd/MM/yyyy";
		this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpDeliveryDate;
		location = new System.Drawing.Point(404, 135);
		dateTimePicker5.Location = location;
		this.dtpDeliveryDate.Name = "dtpDeliveryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpDeliveryDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker6.Size = size;
		this.dtpDeliveryDate.TabIndex = 9;
		System.Windows.Forms.Label label29 = this.lblOrderDate;
		location = new System.Drawing.Point(6, 138);
		label29.Location = location;
		this.lblOrderDate.Name = "lblOrderDate";
		System.Windows.Forms.Label label30 = this.lblOrderDate;
		size = new System.Drawing.Size(72, 17);
		label30.Size = size;
		this.lblOrderDate.TabIndex = 8;
		this.lblOrderDate.Text = "Order Date";
		this.dtpTryDate.CustomFormat = "dd/MM/yyyy";
		this.dtpTryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpTryDate;
		location = new System.Drawing.Point(224, 135);
		dateTimePicker7.Location = location;
		this.dtpTryDate.Name = "dtpTryDate";
		this.dtpTryDate.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpTryDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker8.Size = size;
		this.dtpTryDate.TabIndex = 8;
		System.Windows.Forms.Label label31 = this.lblAddress;
		location = new System.Drawing.Point(6, 74);
		label31.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label32 = this.lblAddress;
		size = new System.Drawing.Size(66, 15);
		label32.Size = size;
		this.lblAddress.TabIndex = 6;
		this.lblAddress.Text = "Address";
		System.Windows.Forms.Label label33 = this.lblTryDate;
		location = new System.Drawing.Point(175, 138);
		label33.Location = location;
		this.lblTryDate.Name = "lblTryDate";
		System.Windows.Forms.Label label34 = this.lblTryDate;
		size = new System.Drawing.Size(52, 17);
		label34.Size = size;
		this.lblTryDate.TabIndex = 10;
		this.lblTryDate.Text = "Try Date";
		System.Windows.Forms.TextBox textBox25 = this.txtAddress;
		location = new System.Drawing.Point(78, 71);
		textBox25.Location = location;
		this.txtAddress.MaxLength = 250;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox26 = this.txtAddress;
		size = new System.Drawing.Size(418, 59);
		textBox26.Size = size;
		this.txtAddress.TabIndex = 6;
		this.txtAddress.Tag = "";
		this.dtpOrderDate.CustomFormat = "dd/MM/yyyy";
		this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpOrderDate;
		location = new System.Drawing.Point(78, 135);
		dateTimePicker9.Location = location;
		this.dtpOrderDate.Name = "dtpOrderDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpOrderDate;
		size = new System.Drawing.Size(93, 20);
		dateTimePicker10.Size = size;
		this.dtpOrderDate.TabIndex = 7;
		this.grpAlteration.Controls.Add(this.optNewOrder);
		this.grpAlteration.Controls.Add(this.optAlteration);
		this.grpAlteration.Controls.Add(this.lblNewOrder);
		this.grpAlteration.Controls.Add(this.lblAlteration);
		System.Windows.Forms.GroupBox groupBox21 = this.grpAlteration;
		location = new System.Drawing.Point(214, 11);
		groupBox21.Location = location;
		this.grpAlteration.Name = "grpAlteration";
		System.Windows.Forms.GroupBox groupBox22 = this.grpAlteration;
		size = new System.Drawing.Size(282, 28);
		groupBox22.Size = size;
		this.grpAlteration.TabIndex = 2;
		this.grpAlteration.TabStop = false;
		this.optNewOrder.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optNewOrder;
		location = new System.Drawing.Point(216, 11);
		radioButton9.Location = location;
		this.optNewOrder.Name = "optNewOrder";
		System.Windows.Forms.RadioButton radioButton10 = this.optNewOrder;
		size = new System.Drawing.Size(14, 13);
		radioButton10.Size = size;
		this.optNewOrder.TabIndex = 2;
		this.optNewOrder.TabStop = true;
		this.optNewOrder.UseVisualStyleBackColor = true;
		this.optAlteration.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optAlteration;
		location = new System.Drawing.Point(77, 11);
		radioButton11.Location = location;
		this.optAlteration.Name = "optAlteration";
		System.Windows.Forms.RadioButton radioButton12 = this.optAlteration;
		size = new System.Drawing.Size(14, 13);
		radioButton12.Size = size;
		this.optAlteration.TabIndex = 1;
		this.optAlteration.TabStop = true;
		this.optAlteration.Tag = "Alteration";
		this.optAlteration.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label35 = this.lblNewOrder;
		location = new System.Drawing.Point(144, 10);
		label35.Location = location;
		this.lblNewOrder.Name = "lblNewOrder";
		System.Windows.Forms.Label label36 = this.lblNewOrder;
		size = new System.Drawing.Size(71, 15);
		label36.Size = size;
		this.lblNewOrder.TabIndex = 1;
		this.lblNewOrder.Text = "New Order";
		System.Windows.Forms.Label label37 = this.lblAlteration;
		location = new System.Drawing.Point(19, 10);
		label37.Location = location;
		this.lblAlteration.Name = "lblAlteration";
		System.Windows.Forms.Label label38 = this.lblAlteration;
		size = new System.Drawing.Size(55, 15);
		label38.Size = size;
		this.lblAlteration.TabIndex = 0;
		this.lblAlteration.Text = "Alteration";
		System.Windows.Forms.Label label39 = this.lblCustomer;
		location = new System.Drawing.Point(6, 47);
		label39.Location = location;
		this.lblCustomer.Name = "lblCustomer";
		System.Windows.Forms.Label label40 = this.lblCustomer;
		size = new System.Drawing.Size(66, 15);
		label40.Size = size;
		this.lblCustomer.TabIndex = 2;
		this.lblCustomer.Text = "Customer";
		System.Windows.Forms.TextBox textBox27 = this.txtPhone;
		location = new System.Drawing.Point(376, 44);
		textBox27.Location = location;
		this.txtPhone.MaxLength = 15;
		this.txtPhone.Name = "txtPhone";
		System.Windows.Forms.TextBox textBox28 = this.txtPhone;
		size = new System.Drawing.Size(120, 20);
		textBox28.Size = size;
		this.txtPhone.TabIndex = 5;
		this.txtPhone.Tag = "IsRequired";
		this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label41 = this.lblPhone;
		location = new System.Drawing.Point(314, 47);
		label41.Location = location;
		this.lblPhone.Name = "lblPhone";
		System.Windows.Forms.Label label42 = this.lblPhone;
		size = new System.Drawing.Size(48, 15);
		label42.Size = size;
		this.lblPhone.TabIndex = 4;
		this.lblPhone.Text = "Phone #";
		this.grpTechDtl.Controls.Add(this.btnDetailsUpdate);
		this.grpTechDtl.Controls.Add(this.grdCustomDetails);
		this.grpTechDtl.Controls.Add(this.txtDescription);
		System.Windows.Forms.GroupBox groupBox23 = this.grpTechDtl;
		location = new System.Drawing.Point(514, 19);
		groupBox23.Location = location;
		this.grpTechDtl.Name = "grpTechDtl";
		System.Windows.Forms.GroupBox groupBox24 = this.grpTechDtl;
		size = new System.Drawing.Size(478, 153);
		groupBox24.Size = size;
		this.grpTechDtl.TabIndex = 4;
		this.grpTechDtl.TabStop = false;
		this.grpTechDtl.Text = "Technical Detail";
		System.Windows.Forms.Button button33 = this.btnDetailsUpdate;
		location = new System.Drawing.Point(71, 124);
		button33.Location = location;
		this.btnDetailsUpdate.Name = "btnDetailsUpdate";
		System.Windows.Forms.Button button34 = this.btnDetailsUpdate;
		size = new System.Drawing.Size(92, 22);
		button34.Size = size;
		this.btnDetailsUpdate.TabIndex = 16;
		this.btnDetailsUpdate.Tag = "HideText";
		this.btnDetailsUpdate.Text = "Update";
		this.btnDetailsUpdate.UseVisualStyleBackColor = true;
		this.grdCustomDetails.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCustomDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCustomDetails.GroupByBoxVisible = false;
		this.grdCustomDetails.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdCustomDetails;
		location = new System.Drawing.Point(240, 19);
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
		System.Windows.Forms.TextBox textBox29 = this.txtDescription;
		location = new System.Drawing.Point(7, 19);
		textBox29.Location = location;
		this.txtDescription.MaxLength = 800;
		this.txtDescription.Multiline = true;
		this.txtDescription.Name = "txtDescription";
		System.Windows.Forms.TextBox textBox30 = this.txtDescription;
		size = new System.Drawing.Size(465, 128);
		textBox30.Size = size;
		this.txtDescription.TabIndex = 0;
		this.txtDescription.Tag = "";
		this.TabPage1.Controls.Add(this.GroupBox10);
		this.TabPage1.Controls.Add(this.GroupBox9);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 529);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Search Result";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.grdAllRecords);
		this.GroupBox10.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox10;
		location = new System.Drawing.Point(3, 182);
		groupBox25.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox10;
		size = new System.Drawing.Size(1010, 341);
		groupBox26.Size = size;
		this.GroupBox10.TabIndex = 4;
		this.GroupBox10.TabStop = false;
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
		size = new System.Drawing.Size(998, 295);
		gridEX6.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(1001, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		this.GroupBox9.Controls.Add(this.Panel2);
		this.GroupBox9.Controls.Add(this.grpDO);
		this.GroupBox9.Controls.Add(this.btn3Print);
		this.GroupBox9.Controls.Add(this.btnCopyNew);
		this.GroupBox9.Controls.Add(this.btnPrint);
		this.GroupBox9.Controls.Add(this.btnReset);
		this.GroupBox9.Controls.Add(this.grpOrderStatus);
		this.GroupBox9.Controls.Add(this.grpOrderType);
		this.GroupBox9.Controls.Add(this.grpRefRange);
		this.GroupBox9.Controls.Add(this.grpSearchDates);
		this.GroupBox9.Controls.Add(this.grpSeacrhPhoneCustomer);
		this.GroupBox9.Controls.Add(this.btnSearch);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox9;
		location = new System.Drawing.Point(4, 4);
		groupBox27.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox9;
		size = new System.Drawing.Size(1010, 175);
		groupBox28.Size = size;
		this.GroupBox9.TabIndex = 0;
		this.GroupBox9.TabStop = false;
		this.Panel2.Controls.Add(this.ToolStrip1);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(804, 116);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(102, 50);
		panel5.Size = size;
		this.Panel2.TabIndex = 13;
		this.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnReports });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip1;
		location = new System.Drawing.Point(0, 8);
		toolStrip.Location = location;
		this.ToolStrip1.Name = "ToolStrip1";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip1;
		size = new System.Drawing.Size(63, 39);
		toolStrip2.Size = size;
		this.ToolStrip1.TabIndex = 55;
		this.ToolStrip1.Text = "ToolStrip1";
		this.btnReports.AutoSize = false;
		this.btnReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.btnReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnPrintCustmerSpecialOrder, this.btnPrint3Inch });
		this.btnReports.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReports.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.btnReports.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.btnReports.Name = "btnReports";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.btnReports;
		size = new System.Drawing.Size(60, 36);
		toolStripSplitButton.Size = size;
		this.btnReports.Text = "ToolStripSplitButton1";
		this.btnPrintCustmerSpecialOrder.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrintCustmerSpecialOrder.Name = "btnPrintCustmerSpecialOrder";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnPrintCustmerSpecialOrder;
		size = new System.Drawing.Size(129, 22);
		toolStripMenuItem.Size = size;
		this.btnPrintCustmerSpecialOrder.Tag = "";
		this.btnPrintCustmerSpecialOrder.Text = "Print";
		this.btnPrint3Inch.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrint3Inch.Name = "btnPrint3Inch";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnPrint3Inch;
		size = new System.Drawing.Size(129, 22);
		toolStripMenuItem2.Size = size;
		this.btnPrint3Inch.Tag = "";
		this.btnPrint3Inch.Text = "Print 3 Inch";
		this.grpDO.Controls.Add(this.optAllDO);
		this.grpDO.Controls.Add(this.optUnDelivered);
		this.grpDO.Controls.Add(this.optDelivered);
		System.Windows.Forms.GroupBox groupBox29 = this.grpDO;
		location = new System.Drawing.Point(539, 83);
		groupBox29.Location = location;
		this.grpDO.Name = "grpDO";
		System.Windows.Forms.GroupBox groupBox30 = this.grpDO;
		size = new System.Drawing.Size(256, 41);
		groupBox30.Size = size;
		this.grpDO.TabIndex = 11;
		this.grpDO.TabStop = false;
		this.grpDO.Text = "Order Delivery";
		this.grpDO.Visible = false;
		this.optAllDO.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.optAllDO;
		location = new System.Drawing.Point(210, 17);
		radioButton13.Location = location;
		this.optAllDO.Name = "optAllDO";
		System.Windows.Forms.RadioButton radioButton14 = this.optAllDO;
		size = new System.Drawing.Size(36, 17);
		radioButton14.Size = size;
		this.optAllDO.TabIndex = 2;
		this.optAllDO.TabStop = true;
		this.optAllDO.Tag = "";
		this.optAllDO.Text = "All";
		this.optAllDO.UseVisualStyleBackColor = true;
		this.optUnDelivered.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optUnDelivered;
		location = new System.Drawing.Point(98, 17);
		radioButton15.Location = location;
		this.optUnDelivered.Name = "optUnDelivered";
		System.Windows.Forms.RadioButton radioButton16 = this.optUnDelivered;
		size = new System.Drawing.Size(84, 17);
		radioButton16.Size = size;
		this.optUnDelivered.TabIndex = 1;
		this.optUnDelivered.TabStop = true;
		this.optUnDelivered.Tag = "";
		this.optUnDelivered.Text = "UnDelivered";
		this.optUnDelivered.UseVisualStyleBackColor = true;
		this.optDelivered.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.optDelivered;
		location = new System.Drawing.Point(7, 18);
		radioButton17.Location = location;
		this.optDelivered.Name = "optDelivered";
		System.Windows.Forms.RadioButton radioButton18 = this.optDelivered;
		size = new System.Drawing.Size(70, 17);
		radioButton18.Size = size;
		this.optDelivered.TabIndex = 0;
		this.optDelivered.TabStop = true;
		this.optDelivered.Tag = "";
		this.optDelivered.Text = "Delivered";
		this.optDelivered.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btn3Print;
		location = new System.Drawing.Point(922, 19);
		button35.Location = location;
		this.btn3Print.Name = "btn3Print";
		System.Windows.Forms.Button button36 = this.btn3Print;
		size = new System.Drawing.Size(80, 25);
		button36.Size = size;
		this.btn3Print.TabIndex = 10;
		this.btn3Print.Tag = "HideText";
		this.btn3Print.Text = "Print 3 inch";
		this.btn3Print.UseVisualStyleBackColor = true;
		this.btn3Print.Visible = false;
		System.Windows.Forms.Button button37 = this.btnPrint;
		location = new System.Drawing.Point(922, 54);
		button37.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button38 = this.btnPrint;
		size = new System.Drawing.Size(80, 25);
		button38.Size = size;
		this.btnPrint.TabIndex = 7;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = "Print";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.btnPrint.Visible = false;
		System.Windows.Forms.Button button39 = this.btnReset;
		location = new System.Drawing.Point(627, 141);
		button39.Location = location;
		this.btnReset.Name = "btnReset";
		System.Windows.Forms.Button button40 = this.btnReset;
		size = new System.Drawing.Size(80, 25);
		button40.Size = size;
		this.btnReset.TabIndex = 6;
		this.btnReset.Tag = "HideText";
		this.btnReset.Text = "Reset";
		this.btnReset.UseVisualStyleBackColor = true;
		this.grpOrderStatus.Controls.Add(this.ddlSearchStatus);
		this.grpOrderStatus.Controls.Add(this.lblSearchMobile);
		System.Windows.Forms.GroupBox groupBox31 = this.grpOrderStatus;
		location = new System.Drawing.Point(339, 9);
		groupBox31.Location = location;
		this.grpOrderStatus.Name = "grpOrderStatus";
		System.Windows.Forms.GroupBox groupBox32 = this.grpOrderStatus;
		size = new System.Drawing.Size(189, 68);
		groupBox32.Size = size;
		this.grpOrderStatus.TabIndex = 1;
		this.grpOrderStatus.TabStop = false;
		this.grpOrderStatus.Text = "Order Status";
		this.ddlSearchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlSearchStatus.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.ddlSearchStatus;
		location = new System.Drawing.Point(77, 19);
		comboBox7.Location = location;
		this.ddlSearchStatus.Name = "ddlSearchStatus";
		System.Windows.Forms.ComboBox comboBox8 = this.ddlSearchStatus;
		size = new System.Drawing.Size(111, 21);
		comboBox8.Size = size;
		this.ddlSearchStatus.TabIndex = 1;
		this.ddlSearchStatus.Tag = "IsRequired";
		System.Windows.Forms.Label label43 = this.lblSearchMobile;
		location = new System.Drawing.Point(6, 22);
		label43.Location = location;
		this.lblSearchMobile.Name = "lblSearchMobile";
		System.Windows.Forms.Label label44 = this.lblSearchMobile;
		size = new System.Drawing.Size(72, 15);
		label44.Size = size;
		this.lblSearchMobile.TabIndex = 0;
		this.lblSearchMobile.Text = "Order Status";
		this.grpOrderType.Controls.Add(this.optSearchBoth);
		this.grpOrderType.Controls.Add(this.optSearchAlteration);
		this.grpOrderType.Controls.Add(this.optSearchNewOrder);
		System.Windows.Forms.GroupBox groupBox33 = this.grpOrderType;
		location = new System.Drawing.Point(272, 83);
		groupBox33.Location = location;
		this.grpOrderType.Name = "grpOrderType";
		System.Windows.Forms.GroupBox groupBox34 = this.grpOrderType;
		size = new System.Drawing.Size(256, 41);
		groupBox34.Size = size;
		this.grpOrderType.TabIndex = 3;
		this.grpOrderType.TabStop = false;
		this.grpOrderType.Text = "Order Type";
		this.optSearchBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton19 = this.optSearchBoth;
		location = new System.Drawing.Point(183, 17);
		radioButton19.Location = location;
		this.optSearchBoth.Name = "optSearchBoth";
		System.Windows.Forms.RadioButton radioButton20 = this.optSearchBoth;
		size = new System.Drawing.Size(47, 17);
		radioButton20.Size = size;
		this.optSearchBoth.TabIndex = 2;
		this.optSearchBoth.TabStop = true;
		this.optSearchBoth.Tag = "Alteration";
		this.optSearchBoth.Text = "Both";
		this.optSearchBoth.UseVisualStyleBackColor = true;
		this.optSearchAlteration.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton21 = this.optSearchAlteration;
		location = new System.Drawing.Point(98, 17);
		radioButton21.Location = location;
		this.optSearchAlteration.Name = "optSearchAlteration";
		System.Windows.Forms.RadioButton radioButton22 = this.optSearchAlteration;
		size = new System.Drawing.Size(69, 17);
		radioButton22.Size = size;
		this.optSearchAlteration.TabIndex = 1;
		this.optSearchAlteration.TabStop = true;
		this.optSearchAlteration.Tag = "Alteration";
		this.optSearchAlteration.Text = "Alteration";
		this.optSearchAlteration.UseVisualStyleBackColor = true;
		this.optSearchNewOrder.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton23 = this.optSearchNewOrder;
		location = new System.Drawing.Point(7, 18);
		radioButton23.Location = location;
		this.optSearchNewOrder.Name = "optSearchNewOrder";
		System.Windows.Forms.RadioButton radioButton24 = this.optSearchNewOrder;
		size = new System.Drawing.Size(76, 17);
		radioButton24.Size = size;
		this.optSearchNewOrder.TabIndex = 0;
		this.optSearchNewOrder.TabStop = true;
		this.optSearchNewOrder.Tag = "Alteration";
		this.optSearchNewOrder.Text = "New Order";
		this.optSearchNewOrder.UseVisualStyleBackColor = true;
		this.grpRefRange.Controls.Add(this.Label12);
		this.grpRefRange.Controls.Add(this.txtRange2);
		this.grpRefRange.Controls.Add(this.txtRange1);
		System.Windows.Forms.GroupBox groupBox35 = this.grpRefRange;
		location = new System.Drawing.Point(6, 83);
		groupBox35.Location = location;
		this.grpRefRange.Name = "grpRefRange";
		System.Windows.Forms.GroupBox groupBox36 = this.grpRefRange;
		size = new System.Drawing.Size(260, 41);
		groupBox36.Size = size;
		this.grpRefRange.TabIndex = 2;
		this.grpRefRange.TabStop = false;
		this.grpRefRange.Text = "Ref.# Range";
		System.Windows.Forms.Label label45 = this.Label12;
		location = new System.Drawing.Point(124, 19);
		label45.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label46 = this.Label12;
		size = new System.Drawing.Size(10, 15);
		label46.Size = size;
		this.Label12.TabIndex = 1;
		this.Label12.Text = "-";
		System.Windows.Forms.TextBox textBox31 = this.txtRange2;
		location = new System.Drawing.Point(134, 16);
		textBox31.Location = location;
		this.txtRange2.MaxLength = 15;
		this.txtRange2.Name = "txtRange2";
		System.Windows.Forms.TextBox textBox32 = this.txtRange2;
		size = new System.Drawing.Size(113, 20);
		textBox32.Size = size;
		this.txtRange2.TabIndex = 2;
		this.txtRange2.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox33 = this.txtRange1;
		location = new System.Drawing.Point(9, 16);
		textBox33.Location = location;
		this.txtRange1.MaxLength = 15;
		this.txtRange1.Name = "txtRange1";
		System.Windows.Forms.TextBox textBox34 = this.txtRange1;
		size = new System.Drawing.Size(113, 20);
		textBox34.Size = size;
		this.txtRange1.TabIndex = 0;
		this.txtRange1.Tag = "IsRequired";
		this.grpSearchDates.Controls.Add(this.optSearchAllDates);
		this.grpSearchDates.Controls.Add(this.optTryDates);
		this.grpSearchDates.Controls.Add(this.optSearchOrderDates);
		this.grpSearchDates.Controls.Add(this.optDeliveryDates);
		this.grpSearchDates.Controls.Add(this.dtpSearchStartDate);
		this.grpSearchDates.Controls.Add(this.dtpSearchEndDate);
		System.Windows.Forms.GroupBox groupBox37 = this.grpSearchDates;
		location = new System.Drawing.Point(6, 126);
		groupBox37.Location = location;
		this.grpSearchDates.Name = "grpSearchDates";
		System.Windows.Forms.GroupBox groupBox38 = this.grpSearchDates;
		size = new System.Drawing.Size(522, 42);
		groupBox38.Size = size;
		this.grpSearchDates.TabIndex = 4;
		this.grpSearchDates.TabStop = false;
		this.grpSearchDates.Text = "Date Range";
		this.optSearchAllDates.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton25 = this.optSearchAllDates;
		location = new System.Drawing.Point(236, 19);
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
		location = new System.Drawing.Point(358, 19);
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
		location = new System.Drawing.Point(287, 19);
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
		location = new System.Drawing.Point(426, 18);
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
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpSearchStartDate;
		location = new System.Drawing.Point(34, 16);
		dateTimePicker11.Location = location;
		this.dtpSearchStartDate.Name = "dtpSearchStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpSearchStartDate;
		size = new System.Drawing.Size(84, 20);
		dateTimePicker12.Size = size;
		this.dtpSearchStartDate.TabIndex = 0;
		this.dtpSearchEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpSearchEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpSearchEndDate;
		location = new System.Drawing.Point(124, 16);
		dateTimePicker13.Location = location;
		this.dtpSearchEndDate.Name = "dtpSearchEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpSearchEndDate;
		size = new System.Drawing.Size(84, 20);
		dateTimePicker14.Size = size;
		this.dtpSearchEndDate.TabIndex = 1;
		this.grpSeacrhPhoneCustomer.Controls.Add(this.chkShowOpenOrder);
		this.grpSeacrhPhoneCustomer.Controls.Add(this.txtSearchCustomer);
		this.grpSeacrhPhoneCustomer.Controls.Add(this.txtSearchPhone);
		System.Windows.Forms.GroupBox groupBox39 = this.grpSeacrhPhoneCustomer;
		location = new System.Drawing.Point(6, 9);
		groupBox39.Location = location;
		this.grpSeacrhPhoneCustomer.Name = "grpSeacrhPhoneCustomer";
		System.Windows.Forms.GroupBox groupBox40 = this.grpSeacrhPhoneCustomer;
		size = new System.Drawing.Size(330, 68);
		groupBox40.Size = size;
		this.grpSeacrhPhoneCustomer.TabIndex = 0;
		this.grpSeacrhPhoneCustomer.TabStop = false;
		this.grpSeacrhPhoneCustomer.Text = "Phone #/Customer Name";
		this.chkShowOpenOrder.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkShowOpenOrder;
		location = new System.Drawing.Point(10, 45);
		checkBox7.Location = location;
		this.chkShowOpenOrder.Name = "chkShowOpenOrder";
		System.Windows.Forms.CheckBox checkBox8 = this.chkShowOpenOrder;
		size = new System.Drawing.Size(222, 17);
		checkBox8.Size = size;
		this.chkShowOpenOrder.TabIndex = 10;
		this.chkShowOpenOrder.Text = "Show All Open Orders With Zero Balance";
		this.chkShowOpenOrder.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox35 = this.txtSearchCustomer;
		location = new System.Drawing.Point(123, 18);
		textBox35.Location = location;
		this.txtSearchCustomer.MaxLength = 50;
		this.txtSearchCustomer.Name = "txtSearchCustomer";
		System.Windows.Forms.TextBox textBox36 = this.txtSearchCustomer;
		size = new System.Drawing.Size(204, 20);
		textBox36.Size = size;
		this.txtSearchCustomer.TabIndex = 1;
		this.txtSearchCustomer.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox37 = this.txtSearchPhone;
		location = new System.Drawing.Point(9, 18);
		textBox37.Location = location;
		this.txtSearchPhone.MaxLength = 15;
		this.txtSearchPhone.Name = "txtSearchPhone";
		System.Windows.Forms.TextBox textBox38 = this.txtSearchPhone;
		size = new System.Drawing.Size(108, 20);
		textBox38.Size = size;
		this.txtSearchPhone.TabIndex = 0;
		this.txtSearchPhone.Tag = "IsRequired";
		System.Windows.Forms.Button button41 = this.btnSearch;
		location = new System.Drawing.Point(539, 141);
		button41.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button42 = this.btnSearch;
		size = new System.Drawing.Size(80, 25);
		button42.Size = size;
		this.btnSearch.TabIndex = 5;
		this.btnSearch.Tag = "HideText";
		this.btnSearch.Text = " Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.CandelaKELDataSetBindingSource.DataSource = this.CandelaKELDataSet;
		this.CandelaKELDataSetBindingSource.Position = 0;
		this.CandelaKELDataSet.DataSetName = "CandelaKELDataSet";
		this.CandelaKELDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
		this.btnReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReport.Name = "btnReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnReport;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem3.Size = size;
		this.btnReport.Text = "Linear Reports";
		this.btnNewReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnNewReport.Name = "btnNewReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnNewReport;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem4.Size = size;
		this.btnNewReport.Text = "Matrix Report";
		this.btnReportNew.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReportNew.Name = "btnReportNew";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnReportNew;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem5.Size = size;
		this.btnReportNew.Text = "Landscape Report";
		this.btnPrevCostReport.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnPrevCostReport.Name = "btnPrevCostReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnPrevCostReport;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem6.Size = size;
		this.btnPrevCostReport.Text = "Previous Cost Report";
		this.btnReport3Inch.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReport3Inch.Name = "btnReport3Inch";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnReport3Inch;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem7.Size = size;
		this.btnReport3Inch.Text = "3 Inch Report";
		this.btnReportNewWitOutCost.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.btnReportNewWitOutCost.Name = "btnReportNewWitOutCost";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem8 = this.btnReportNewWitOutCost;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem8.Size = size;
		this.btnReportNewWitOutCost.Text = "Matrix Report With Out Cost";
		this.ToolStripMenuItem1.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem1.Name = "ToolStripMenuItem1";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem9 = this.ToolStripMenuItem1;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem9.Size = size;
		this.ToolStripMenuItem1.Text = "Linear Reports";
		this.ToolStripMenuItem2.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem2.Name = "ToolStripMenuItem2";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem10 = this.ToolStripMenuItem2;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem10.Size = size;
		this.ToolStripMenuItem2.Text = "Matrix Report";
		this.ToolStripMenuItem3.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem3.Name = "ToolStripMenuItem3";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem11 = this.ToolStripMenuItem3;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem11.Size = size;
		this.ToolStripMenuItem3.Text = "Landscape Report";
		this.ToolStripMenuItem4.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem4.Name = "ToolStripMenuItem4";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem12 = this.ToolStripMenuItem4;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem12.Size = size;
		this.ToolStripMenuItem4.Text = "Previous Cost Report";
		this.ToolStripMenuItem5.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem5.Name = "ToolStripMenuItem5";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem13 = this.ToolStripMenuItem5;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem13.Size = size;
		this.ToolStripMenuItem5.Text = "3 Inch Report";
		this.ToolStripMenuItem6.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem6.Name = "ToolStripMenuItem6";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem14 = this.ToolStripMenuItem6;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem14.Size = size;
		this.ToolStripMenuItem6.Text = "Matrix Report With Out Cost";
		this.ToolStripMenuItem7.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem7.Name = "ToolStripMenuItem7";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem15 = this.ToolStripMenuItem7;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem15.Size = size;
		this.ToolStripMenuItem7.Text = "Linear Reports";
		this.ToolStripMenuItem8.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem8.Name = "ToolStripMenuItem8";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem16 = this.ToolStripMenuItem8;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem16.Size = size;
		this.ToolStripMenuItem8.Text = "Matrix Report";
		this.ToolStripMenuItem9.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem9.Name = "ToolStripMenuItem9";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem17 = this.ToolStripMenuItem9;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem17.Size = size;
		this.ToolStripMenuItem9.Text = "Landscape Report";
		this.ToolStripMenuItem10.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem10.Name = "ToolStripMenuItem10";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem18 = this.ToolStripMenuItem10;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem18.Size = size;
		this.ToolStripMenuItem10.Text = "Previous Cost Report";
		this.ToolStripMenuItem11.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem11.Name = "ToolStripMenuItem11";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem19 = this.ToolStripMenuItem11;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem19.Size = size;
		this.ToolStripMenuItem11.Text = "3 Inch Report";
		this.ToolStripMenuItem12.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem12.Name = "ToolStripMenuItem12";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem20 = this.ToolStripMenuItem12;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem20.Size = size;
		this.ToolStripMenuItem12.Text = "Matrix Report With Out Cost";
		this.ToolStripMenuItem13.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem13.Name = "ToolStripMenuItem13";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem21 = this.ToolStripMenuItem13;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem21.Size = size;
		this.ToolStripMenuItem13.Text = "Linear Reports";
		this.ToolStripMenuItem14.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem14.Name = "ToolStripMenuItem14";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem22 = this.ToolStripMenuItem14;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem22.Size = size;
		this.ToolStripMenuItem14.Text = "Matrix Report";
		this.ToolStripMenuItem15.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem15.Name = "ToolStripMenuItem15";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem23 = this.ToolStripMenuItem15;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem23.Size = size;
		this.ToolStripMenuItem15.Text = "Landscape Report";
		this.ToolStripMenuItem16.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem16.Name = "ToolStripMenuItem16";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem24 = this.ToolStripMenuItem16;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem24.Size = size;
		this.ToolStripMenuItem16.Text = "Previous Cost Report";
		this.ToolStripMenuItem17.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem17.Name = "ToolStripMenuItem17";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem25 = this.ToolStripMenuItem17;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem25.Size = size;
		this.ToolStripMenuItem17.Text = "3 Inch Report";
		this.ToolStripMenuItem18.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem18.Name = "ToolStripMenuItem18";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem26 = this.ToolStripMenuItem18;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem26.Size = size;
		this.ToolStripMenuItem18.Text = "Matrix Report With Out Cost";
		this.ToolStripMenuItem19.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem19.Name = "ToolStripMenuItem19";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem27 = this.ToolStripMenuItem19;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem27.Size = size;
		this.ToolStripMenuItem19.Text = "Linear Reports";
		this.ToolStripMenuItem20.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem20.Name = "ToolStripMenuItem20";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem28 = this.ToolStripMenuItem20;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem28.Size = size;
		this.ToolStripMenuItem20.Text = "Matrix Report";
		this.ToolStripMenuItem21.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem21.Name = "ToolStripMenuItem21";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem29 = this.ToolStripMenuItem21;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem29.Size = size;
		this.ToolStripMenuItem21.Text = "Landscape Report";
		this.ToolStripMenuItem22.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem22.Name = "ToolStripMenuItem22";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem30 = this.ToolStripMenuItem22;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem30.Size = size;
		this.ToolStripMenuItem22.Text = "Previous Cost Report";
		this.ToolStripMenuItem23.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem23.Name = "ToolStripMenuItem23";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem31 = this.ToolStripMenuItem23;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem31.Size = size;
		this.ToolStripMenuItem23.Text = "3 Inch Report";
		this.ToolStripMenuItem24.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem24.Name = "ToolStripMenuItem24";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem32 = this.ToolStripMenuItem24;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem32.Size = size;
		this.ToolStripMenuItem24.Text = "Matrix Report With Out Cost";
		this.ToolStripMenuItem25.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem25.Name = "ToolStripMenuItem25";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem33 = this.ToolStripMenuItem25;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem33.Size = size;
		this.ToolStripMenuItem25.Text = "Linear Reports";
		this.ToolStripMenuItem26.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem26.Name = "ToolStripMenuItem26";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem34 = this.ToolStripMenuItem26;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem34.Size = size;
		this.ToolStripMenuItem26.Text = "Matrix Report";
		this.ToolStripMenuItem27.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem27.Name = "ToolStripMenuItem27";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem35 = this.ToolStripMenuItem27;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem35.Size = size;
		this.ToolStripMenuItem27.Text = "Landscape Report";
		this.ToolStripMenuItem28.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem28.Name = "ToolStripMenuItem28";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem36 = this.ToolStripMenuItem28;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem36.Size = size;
		this.ToolStripMenuItem28.Text = "Previous Cost Report";
		this.ToolStripMenuItem29.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem29.Name = "ToolStripMenuItem29";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem37 = this.ToolStripMenuItem29;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem37.Size = size;
		this.ToolStripMenuItem29.Text = "3 Inch Report";
		this.ToolStripMenuItem30.Image = Candela.My.Resources.Resources.Print_Coupans;
		this.ToolStripMenuItem30.Name = "ToolStripMenuItem30";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem38 = this.ToolStripMenuItem30;
		size = new System.Drawing.Size(222, 22);
		toolStripMenuItem38.Size = size;
		this.ToolStripMenuItem30.Text = "Matrix Report With Out Cost";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabOrderSearch);
		this.KeyPreview = true;
		this.Name = "frmAlteration";
		this.Text = "Customer Special Orders";
		this.Panel1.ResumeLayout(false);
		this.TabOrderSearch.ResumeLayout(false);
		this.TabPgNewOrderAlteration.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpMultipleMemberSearch.ResumeLayout(false);
		this.grpMultipleMemberSearch.PerformLayout();
		this.grpProductSKU.ResumeLayout(false);
		this.grpProductSKU.PerformLayout();
		this.grpClosing.ResumeLayout(false);
		this.grpClosing.PerformLayout();
		this.grpClosingPaymentMode.ResumeLayout(false);
		this.grpClosingPaymentMode.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.grpCancelOrder.ResumeLayout(false);
		this.grpCancelOrder.PerformLayout();
		this.grpPaymentMode.ResumeLayout(false);
		this.grpPaymentMode.PerformLayout();
		this.grdDtlInput.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDetailEntry).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.grpAlteration.ResumeLayout(false);
		this.grpAlteration.PerformLayout();
		this.grpTechDtl.ResumeLayout(false);
		this.grpTechDtl.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomDetails).EndInit();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox9.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ToolStrip1.ResumeLayout(false);
		this.ToolStrip1.PerformLayout();
		this.grpDO.ResumeLayout(false);
		this.grpDO.PerformLayout();
		this.grpOrderStatus.ResumeLayout(false);
		this.grpOrderType.ResumeLayout(false);
		this.grpOrderType.PerformLayout();
		this.grpRefRange.ResumeLayout(false);
		this.grpRefRange.PerformLayout();
		this.grpSearchDates.ResumeLayout(false);
		this.grpSearchDates.PerformLayout();
		this.grpSeacrhPhoneCustomer.ResumeLayout(false);
		this.grpSeacrhPhoneCustomer.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.CandelaKELDataSetBindingSource).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CandelaKELDataSet).EndInit();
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
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[10].FormatString = "";
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			grdAllRecords.RootTable.Columns[15].FormatString = "";
			grdAllRecords.RootTable.Columns[27].FormatString = "";
			grdAllRecords.RootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].FormatString = "";
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[3].Width = 20;
			grdAllRecords.RootTable.Columns[2].Width = 60;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[20].Visible = false;
			grdAllRecords.RootTable.Columns[21].Visible = false;
			grdAllRecords.RootTable.Columns[22].Visible = false;
			grdAllRecords.RootTable.Columns[23].Visible = false;
			grdAllRecords.RootTable.Columns[24].Visible = false;
			grdAllRecords.RootTable.Columns[25].Visible = isEnabledDeliverOrder;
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
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyDetailGridSettings(string Condition = "")
	{
		try
		{
			grdDetailEntry.RootTable.Columns[5].FormatString = "";
			grdDetailEntry.RootTable.Columns[6].FormatString = "";
			grdDetailEntry.RootTable.Columns[12].FormatString = "";
			grdDetailEntry.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdDetailEntry.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdDetailEntry.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdDetailEntry.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdDetailEntry.RootTable.Columns[0].Visible = false;
			grdDetailEntry.RootTable.Columns[10].Visible = false;
			grdDetailEntry.RootTable.Columns[8].Visible = false;
			grdDetailEntry.RootTable.Columns[7].Visible = false;
			grdDetailEntry.RootTable.Columns[11].Visible = false;
			grdDetailEntry.RootTable.Columns[9].Visible = false;
			grdDetailEntry.RootTable.Columns[1].Visible = false;
			grdDetailEntry.RootTable.Columns[3].Visible = false;
			grdDetailEntry.RootTable.Columns[2].Visible = false;
			grdDetailEntry.RootTable.Columns[13].Visible = false;
			grdDetailEntry.RootTable.Columns[14].Visible = false;
			grdDetailEntry.RootTable.Columns[4].Width = 180;
			grdDetailEntry.RootTable.Columns[5].Width = 65;
			grdDetailEntry.RootTable.Columns[6].Width = 65;
			grdDetailEntry.RootTable.Columns[12].Width = 70;
			grdDetailEntry.RootTable.Columns[16].Width = 70;
			grdDetailEntry.RootTable.Columns[16].Selectable = true;
			grdDetailEntry.RootTable.Columns[16].ButtonStyle = ButtonStyle.ButtonCell;
			grdDetailEntry.RootTable.Columns[12].EditType = EditType.NoEdit;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + global::Utility.Utility.EnumProjectForms.frmAlteration.ToString() + "' AND [Control Name] like 'grdDetailEntry%'");
			grdDetailEntry.RootTable.Columns[12].EditType = EditType.NoEdit;
			grdDetailEntry.RootTable.Columns[15].EditType = EditType.NoEdit;
			grdDetailEntry.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdDetailEntry.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdDetailEntry.RootTable.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type]= 'DataDictionary'  AND [Control Name] = 'GridRowCount'");
			string empty = string.Empty;
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				empty = Conversions.ToString(filterDataFromDataTable[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
			}
			grdDetailEntry.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdDetailEntry.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdDetailEntry.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdDetailEntry.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdDetailEntry.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdDetailEntry.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdDetailEntry.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdDetailEntry.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDetailEntry.Name, grdDetailEntry);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
				btnDeliverOrder.Enabled = false;
				btnCancelOrder.Enabled = false;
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
				btnDetailsUpdate.Enabled = false;
				btnDetailsUpdate.Visible = false;
				btnDeliverOrder.Enabled = false;
				btnCancelOrder.Enabled = false;
				if (mobjControlList["chkLayWay"] == null)
				{
					chkLayWay.Enabled = false;
				}
				else
				{
					chkLayWay.Enabled = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSpecialOrderDelivery").ToString(), "True", TextCompare: false) == 0)
				{
					chkLayWay.Checked = false;
				}
				else
				{
					chkLayWay.Checked = true;
				}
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
				if (mobjControlList["btnDeliverOrder"] == null)
				{
					btnDeliverOrder.Enabled = false;
				}
				else
				{
					btnDeliverOrder.Enabled = true;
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
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar3.btnExport.Enabled = false;
				UiCtrlGridBar3.btnCSV.Enabled = false;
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
					if (dialogResult == DialogResult.Yes)
					{
						if (!((global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "0", TextCompare: false) == 0) | ((global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"), "0", TextCompare: false) == 0))) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "", TextCompare: false) != 0)
						{
							if (optNewOrder.Checked)
							{
								int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"));
								if (!Information.IsDBNull(num) && num != 0)
								{
									string[] array = Strings.Split(strSaleID, ",");
									int num2 = array.Length - 1;
									int num3 = 0;
									while (true)
									{
										int num4 = num3;
										int num5 = num2;
										if (num4 > num5 || array[0].Length == 0)
										{
											break;
										}
										intSaleID = Conversions.ToInteger(array[num3]);
										MarkSale(mobjModel, global::Utility.Utility.EnumActions.Delete);
										num3++;
									}
								}
							}
							else
							{
								int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"));
								if (!Information.IsDBNull(num) & (num != 0))
								{
									string[] array2 = Strings.Split(strSaleID, ",");
									int num6 = array2.Length - 1;
									int num3 = 0;
									while (true)
									{
										int num7 = num3;
										int num5 = num6;
										if (num7 > num5 || array2[0].Length == 0)
										{
											break;
										}
										intSaleID = Conversions.ToInteger(array2[num3]);
										MarkSale(mobjModel, global::Utility.Utility.EnumActions.Delete);
										num3++;
									}
								}
							}
						}
						if (new CustomerAlterationDAL().Delete(mobjModel))
						{
							try
							{
								objdall.SendSMS("SMS-CSO-002;SMS-SR-004", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?CustomerName?=" + mobjModel.CustomerName + ";?Amount?=" + Conversions.ToString(mobjModel.TotalAmount) + ";?Time?=" + Conversions.ToString(mobjModel.OrderDate) + ";?Advance?=" + Conversions.ToString(mobjModel.AdvanceReceived) + ";?Remaining?=" + Conversions.ToString(mobjModel.BalanceAmount) + "", Conversions.ToInteger(UiCtrlCustomerCode1.CustomerID.ToString()), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), UiCtrlCustomerCode1.Text);
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ProjectData.ClearProjectError();
							}
							int num8 = grdAllRecords.Row;
							GetAllRecords(StrGeneralCond);
							grdAllRecords_SelectionChanged(null, null);
							if (num8 > grdAllRecords.RowCount - 1)
							{
								num8 = grdAllRecords.RowCount - 1;
							}
							if (num8 >= 0)
							{
								grdAllRecords.Row = num8;
							}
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
			cboCreditCard.DisplayMember = "Credit Card Name";
			cboCreditCard.ValueMember = "Credit Card ID";
			cboCreditCard.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString()], "");
			ddlClosingPayMode.DisplayMember = "Credit Card Name";
			ddlClosingPayMode.ValueMember = "Credit Card ID";
			ddlClosingPayMode.DataSource = filterDataFromDataTable2;
			DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetOrderStatus.ToString()], "");
			ddlSearchStatus.ValueMember = "Status ID";
			ddlSearchStatus.DisplayMember = "Status Name";
			ddlSearchStatus.DataSource = filterDataFromDataTable3;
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
		MDIParent1 mDIParent = new MDIParent1();
		try
		{
			if (optCash.Checked)
			{
				int num = -1;
			}
			else if (optCreditCard.Checked)
			{
				int num = 0;
			}
			GetTotal();
			string txt = ConcatString();
			mobjModel = new CustomerAlteration();
			CustomerAlteration customerAlteration = mobjModel;
			customerAlteration.OrderAltrationID = intPKID;
			customerAlteration.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerAlteration.RefNo = Conversions.ToInteger(txtRefNo.Text);
			customerAlteration.CustomerName = funFilterReserveText(txt);
			customerAlteration.CustomerAddress = funFilterReserveText(txtAddress.Text);
			customerAlteration.CustomerContactNo = funFilterReserveText(txtPhone.Text);
			customerAlteration.RefNo = Conversions.ToInteger(txtRefNo.Text);
			customerAlteration.Comments = funFilterReserveText(txtDescription.Text);
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			customerAlteration.OrderDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpOrderDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			if (intPKID != 0)
			{
				customerAlteration.DBDateForUpdate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(DBTransDate.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			}
			customerAlteration.DeliveryDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpDeliveryDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			customerAlteration.TryDate = Conversions.ToDate(Interaction.IIf(!dtpTryDate.Checked, dtpTryDate.MinDate, Strings.Format(Conversions.ToDate(Conversions.ToString(dtpTryDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt")));
			customerAlteration.TotalAmount = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTotal.Text, string.Empty, TextCompare: false) == 0, 0, Convert.ToDouble(txtTotal.Text)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdvance.Text, string.Empty, TextCompare: false) == 0)
			{
				customerAlteration.AdvanceReceived = 0.0;
			}
			else
			{
				customerAlteration.AdvanceReceived = Convert.ToDouble(txtAdvance.Text);
			}
			customerAlteration.RefType = Conversions.ToString(Interaction.IIf(optAlteration.Checked, "Alteration", "Order"));
			customerAlteration.Status = StrStatus;
			customerAlteration.EmployeeID = ModUtlVariables.gObjUserInfo.UserID;
			customerAlteration.PaymentModeforAdvance = Conversions.ToString(Interaction.IIf(optCash.Checked, "Cash", "Credit Card"));
			customerAlteration.CreditCardIDForAdvance = Conversions.ToInteger(cboCreditCard.SelectedValue);
			customerAlteration.DispToHoDate = CBOCollectionDAL.GetServerDateTime();
			customerAlteration.RecvAtHoDate = CBOCollectionDAL.GetServerDateTime();
			customerAlteration.SendToShopDate = CBOCollectionDAL.GetServerDateTime();
			customerAlteration.RecvAtShopFromHoDate = CBOCollectionDAL.GetServerDateTime();
			customerAlteration.ListOfDeletedIDs = ListOfDeletedIDs;
			customerAlteration.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			customerAlteration.BlnUpdatingBalance = false;
			customerAlteration.BlnIsLayWayOrder = chkLayWay.Checked;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
			{
				customerAlteration.ActivityLog.ShopID = -1;
			}
			else
			{
				customerAlteration.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			customerAlteration.ActivityLog.ScreenTitle = Text;
			customerAlteration.ActivityLog.LogGroup = "Shop Activities";
			customerAlteration.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customerAlteration.ActivityLog.Source = "Cust. Order Layaway";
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
					customOrderDetailsDtItems2.Text = funFilterReserveText(row[4].ToString());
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
			DataTable dataTable2 = (DataTable)grdDetailEntry.DataSource;
			dataTable2.AcceptChanges();
			foreach (DataRow row2 in dataTable2.Rows)
			{
				CustomerAlterationDtlItems customerAlterationDtlItems = new CustomerAlterationDtlItems();
				CustomerAlterationDtlItems customerAlterationDtlItems2 = customerAlterationDtlItems;
				customerAlterationDtlItems2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				customerAlterationDtlItems2.OrderAltrationDtlID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[1].ToString(), string.Empty, TextCompare: false) == 0, 0, Conversion.Val(row2[1].ToString())));
				customerAlterationDtlItems2.ItemName = funFilterReserveText(row2[4].ToString());
				customerAlterationDtlItems2.Qty = Conversions.ToDouble(row2[5].ToString());
				customerAlterationDtlItems2.UnitPrice = Conversions.ToDouble(row2[6].ToString());
				customerAlterationDtlItems2.UnitDiscAmt = Conversions.ToDouble(row2[15].ToString());
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[13].ToString(), "", TextCompare: false) == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[13]))))
				{
					customerAlterationDtlItems2.Garment = row2[13].ToString();
				}
				else
				{
					customerAlterationDtlItems2.Garment = Conversions.ToString(0);
				}
				customerAlterationDtlItems2.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				customerAlterationDtlItems2.ActivityLog.ScreenTitle = Text;
				customerAlterationDtlItems2.ActivityLog.LogGroup = "Shop Activities";
				customerAlterationDtlItems2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				customerAlterationDtlItems2.ActivityLog.Source = "Cust. Order Layaway";
				customerAlterationDtlItems2 = null;
				customerAlteration.ListofAlterations.Add(customerAlterationDtlItems);
			}
			customerAlteration = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			mDIParent = null;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	private void FillModelForTechnicalDetails()
	{
		try
		{
			mobjModel = new CustomerAlteration();
			CustomerAlteration customerAlteration = mobjModel;
			customerAlteration.OrderAltrationID = intPKID;
			customerAlteration.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerAlteration.Comments = funFilterReserveText(txtDescription.Text);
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
					customOrderDetailsDtItems2.Text = funFilterReserveText(row[4].ToString());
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			DataTable all = new CustomerAlterationDAL().GetAll(Condition);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
			serverDateTime = ((intPKID == 0) ? Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpOrderDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt")) : Conversions.ToDate(Strings.Format(Conversions.ToDate(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToUpper(), btnDeliverOrder.Name.ToUpper(), TextCompare: false) == 0, dtpClosingDate.Value, DBTransDate)), "dd/MMM/yyyy hh:mm:ss tt")));
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				txtRefNo.Text = Conversions.ToString(GetNewRefNo());
			}
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdvance.Text, string.Empty, TextCompare: false) == 0)
				{
					txtAdvance.Text = Conversions.ToString(0.0);
				}
				if ((dtpTryDate.Checked && !Information.IsDate(dtpTryDate.Value)) ? true : false)
				{
					dtpTryDate.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
					return false;
				}
				if (!Information.IsDate(dtpDeliveryDate.Value))
				{
					dtpDeliveryDate.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
					return false;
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
				if (Convert.ToDouble(txtAdvance.Text) > Convert.ToDouble(txtTotal.Text))
				{
					txtAdvance.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstradvanceamount"));
					return false;
				}
				if (optNewOrder.Checked)
				{
					if (optCreditCard.Checked && cboCreditCard.SelectedIndex == 0)
					{
						cboCreditCard.Focus();
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMustSelectCC"));
						return false;
					}
				}
				else if (optAlteration.Checked && optCreditCard.Checked && cboCreditCard.SelectedIndex == 0)
				{
					cboCreditCard.Focus();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMustSelectCC"));
					return false;
				}
				if (grdDetailEntry.RecordCount < 1)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAlterationDetailValidation"));
					grdDetailEntry.Col = 0;
					grdDetailEntry.Row = -1;
					return false;
				}
			}
			if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit) | (Mode == global::Utility.Utility.EnumDataMode.Disabled)) && !new CustomerAlterationDAL().CheckForPhysicalAudit(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDate(Strings.Format(Conversions.ToDate(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToUpper(), btnDeliverOrder.Name.ToUpper(), TextCompare: false) == 0, dtpClosingDate.Value.Date, dtpOrderDate.Value.Date), " "), Strings.Format(serverDateTime, "hh:mm:ss tt"))), "dd/MMM/yyyy hh:mm:ss tt")), serverDateTime))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPhyAuditExistValidation"));
				dtpOrderDate.Focus();
				return false;
			}
			if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) || commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
			{
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 || commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
			{
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0)
			{
				serverDateTime = CBOCollectionDAL.GetServerDateTime();
				serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dtpOrderDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
				if (!commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
				{
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				FillModel();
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
			grdCustomDetails.Hide();
			TextBox textBox = txtDescription;
			System.Drawing.Size size = new System.Drawing.Size(465, 128);
			textBox.Size = size;
			lnkCustomDetails.Show();
			intPKID = 0;
			intSaleID = 0;
			intShopID = 0;
			strSaleID = "";
			txtRefNo.Text = Conversions.ToString(GetNewRefNo());
			grpAlteration.Enabled = true;
			optNewOrder.Checked = true;
			txtPhone.Text = string.Empty;
			txtRange1.Text = string.Empty;
			txtRange2.Text = string.Empty;
			txtAddress.Text = string.Empty;
			dtpOrderDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpTryDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpDeliveryDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpClosingDate.Value = CBOCollectionDAL.GetServerDateTime();
			optCash.Checked = true;
			txtDescription.Text = string.Empty;
			txtTotal.Text = string.Empty;
			txtAdvance.Text = string.Empty;
			txtClosingAdvance.Text = Conversions.ToString(0);
			txtClosingBalance.Text = Conversions.ToString(0);
			txtClosingTotal.Text = Conversions.ToString(0);
			txtNewReceipt.Text = Conversions.ToString(0);
			btnBalanceUpdate.Enabled = false;
			btnClose.Enabled = false;
			btnTimeBarred.Enabled = false;
			ListOfDeletedIDs = string.Empty;
			dtpTryDate.Checked = false;
			UiCtrlCustomerCode1.txtCustomerCode_Validating(UiCtrlCustomerCode1, null);
			UiCtrlCustomerCode1.Text = "";
			txtCustomer.Text = "";
			grdDetailEntry.DataSource = null;
			GetDetail(-9999, 0, 0);
			optCreditCard_CheckedChanged(null, null);
			txtCancelAmount.Text = Conversions.ToString(0.0);
			txtRemarks.Text = string.Empty;
			btnCancelOrder.Enabled = false;
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			optSearchBoth.Checked = true;
			optSearchOrderDates.Checked = true;
			dtpSearchStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpSearchEndDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			optClosingCreditCard_CheckedChanged(null, null);
			txtCustomer.Focus();
			btnBalanceUpdate.Enabled = false;
			btnClose.Enabled = false;
			btnTimeBarred.Enabled = false;
			optClosingCash.Checked = true;
			grdDetailEntry.AllowDelete = InheritableBoolean.False;
			grdAllRecords.AllowDelete = InheritableBoolean.False;
			FillCombos();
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
		checked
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
					if (dialogResult == DialogResult.Yes && new CustomerAlterationDAL().Add(ref mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-CSO-001;SMS-SR-003", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?CustomerName?=" + mobjModel.CustomerName + ";?Amount?=" + Conversions.ToString(mobjModel.TotalAmount) + ";?Time?=" + Conversions.ToString(mobjModel.OrderDate) + ";?Advance?=" + Conversions.ToString(mobjModel.AdvanceReceived) + ";?Remaining?=" + Conversions.ToString(mobjModel.BalanceAmount) + "", Conversions.ToInteger(UiCtrlCustomerCode1.CustomerID.ToString()), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), UiCtrlCustomerCode1.Text);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						if (!((global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "0", TextCompare: false) == 0) | ((global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"), "0", TextCompare: false) == 0))) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "", TextCompare: false) != 0)
						{
							int result;
							if (optNewOrder.Checked)
							{
								int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"), out result);
							}
							else
							{
								int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), out result);
							}
							if (result != 0)
							{
								if (!isEnabledDeliverOrder)
								{
									MarkSale(mobjModel, global::Utility.Utility.EnumActions.Save);
								}
								else
								{
									MarkSaleForAdvancePayment(mobjModel, global::Utility.Utility.EnumActions.Save);
								}
							}
						}
						GetAllRecords(StrGeneralCond);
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[2].Value, mobjModel.RefNo, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						if (chkPrintInvoice.Checked)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(btnReports.Tag, "btnPrintCustmerSpecialOrder", TextCompare: false))
							{
								PrintReport(printoption: false);
							}
							else
							{
								PrintReport(printoption: true);
							}
						}
						ReSetControls();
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
			bool result2 = default(bool);
			return result2;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			DataTable all = new LineItemDAL().GetAll();
			ddlLineItem.DisplayMember = "Line Item Name";
			ddlLineItem.ValueMember = "Line Item ID";
			ddlLineItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(all, "[Line Item ID] = " + Conversions.ToString(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("OrderAlterationLineItem")))).ToTable();
			if (Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("OrderAlterationLineItem").ToString()) == Conversions.ToDouble("0"))
			{
				txtProductCode.ApplyLineItemFilter = false;
				txtProductCode.FilterByLineItemCombo = null;
			}
			else
			{
				txtProductCode.ApplyLineItemFilter = true;
				ddlLineItem.SelectedIndex = 0;
				txtProductCode.FilterByLineItemCombo = ddlLineItem;
			}
			if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3"))
			{
				UiCtrlCustomerCode1.IsShopUser = true;
			}
			else
			{
				UiCtrlCustomerCode1.IsShopUser = false;
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("EnableSpecialOrderDelivery");
			Button button = btnDeliverOrder;
			bool result = button.Visible;
			bool.TryParse(systemConfigurationValue, out result);
			button.Visible = result;
			grpDO.Visible = btnDeliverOrder.Visible;
			isEnabledDeliverOrder = btnDeliverOrder.Visible;
			if (isEnabledDeliverOrder)
			{
				chkLayWay.Checked = false;
			}
			else
			{
				chkLayWay.Checked = true;
			}
			if (btnDeliverOrder.Visible)
			{
				btnClose.Visible = false;
				btnDeliverOrder.Parent = btnClose.Parent;
				btnDeliverOrder.Location = btnClose.Location;
				Button button2 = btnDeliverOrder;
				System.Drawing.Size size = new System.Drawing.Size(82, 23);
				button2.Size = size;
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
				if (btnUpdate.Enabled && IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Update"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new CustomerAlterationDAL().Update(mobjModel))
					{
						try
						{
							objdall.SendSMS("SMS-CSO-003;SMS-SR-006", "?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ";?CustomerName?=" + mobjModel.CustomerName + ";?Amount?=" + Conversions.ToString(mobjModel.TotalAmount) + ";?Time?=" + Conversions.ToString(mobjModel.OrderDate) + ";?Advance?=" + Conversions.ToString(mobjModel.AdvanceReceived) + ";?Remaining?=" + Conversions.ToString(mobjModel.BalanceAmount) + "", Conversions.ToInteger(UiCtrlCustomerCode1.CustomerID.ToString()), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), UiCtrlCustomerCode1.Text);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						if (!((global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "0", TextCompare: false) == 0) | ((global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"), "0", TextCompare: false) == 0))) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "", TextCompare: false) != 0)
						{
							int num = ((!optNewOrder.Checked) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
							if (!Information.IsDBNull(num) && num != 0)
							{
								if (!isEnabledDeliverOrder)
								{
									MarkSale(mobjModel, global::Utility.Utility.EnumActions.Update);
								}
								else
								{
									MarkSaleForAdvancePayment(mobjModel, global::Utility.Utility.EnumActions.Update);
								}
							}
						}
						GetAllRecords(StrGeneralCond);
						short num2 = (short)(grdAllRecords.RowCount - 1);
						short num3 = 0;
						while (true)
						{
							short num4 = num3;
							short num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num3).Cells[0].Value, mobjModel.OrderAltrationID, TextCompare: false))
							{
								grdAllRecords.Row = num3;
								break;
							}
							num3 = (short)unchecked(num3 + 1);
						}
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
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
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, "POS is closed before the requested Transaction Date", TextCompare: false) != 0)
					{
						throw ex4;
					}
					try
					{
						ModUtlGlobalFunctions.ShowInformationMessage("POS is closed but you can update Technical and Custom Label details.");
						DialogResult dialogResult2 = DialogResult.Yes;
						dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
						if (dialogResult2 == DialogResult.Yes)
						{
							if (new CustomerAlterationDAL().UpdateOnClosing(mobjModel))
							{
								GetAllRecords(StrGeneralCond);
								short num6 = (short)(grdAllRecords.RowCount - 1);
								short num7 = 0;
								while (true)
								{
									short num8 = num7;
									short num5 = num6;
									if (num8 > num5)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num7).Cells[0].Value, mobjModel.OrderAltrationID, TextCompare: false))
									{
										grdAllRecords.Row = num7;
										break;
									}
									num7 = (short)unchecked(num7 + 1);
								}
							}
							if (ModUtlVariables.gblnShowAfterUpdateMessages)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
							}
						}
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						Interaction.MsgBox(ex6.Message);
						ProjectData.ClearProjectError();
					}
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
		string result = default(string);
		try
		{
			result = Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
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

	private object GetDetail(int PKID, int SaleID, int ShopID)
	{
		try
		{
			DataTable detail = new CustomerAlterationDAL().GetDetail(PKID, SaleID, ShopID);
			grdDetailEntry.DataSource = detail;
			if (detail.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				foreach (DataRow row in detail.Rows)
				{
					row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
			}
			grdDetailEntry.RetrieveStructure();
			ApplyDetailGridSettings();
			GetTotal();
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

	private int GetSaleID(int PKID, int shopId)
	{
		try
		{
			return new CustomerAlterationDAL().GetSaleID(PKID, shopId);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string GetSaleIDString(int PKID, int shopId)
	{
		try
		{
			return new CustomerAlterationDAL().GetSaleIDsString(PKID, shopId);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	private int funGetNewAlterationID()
	{
		try
		{
			CustomerAlterationDAL customerAlterationDAL = new CustomerAlterationDAL();
			return customerAlterationDAL.funGetNewAlterationID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetTotal()
	{
		try
		{
			grdDetailEntry.UpdateData();
			if (grdDetailEntry.RowCount > 0)
			{
				double num = Conversion.Val(Conversion.Val(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetTotal(grdDetailEntry.RootTable.Columns[12], AggregateFunction.Sum))));
				if (num > 0.0)
				{
					txtTotal.Text = Strings.FormatNumber(num, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
				}
				else
				{
					txtTotal.Text = Strings.FormatNumber(0, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.True, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
				}
			}
			if (grdDetailEntry.RowCount == 0)
			{
				txtTotal.Text = Strings.FormatNumber(0, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.True, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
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

	private void UpdateBalance()
	{
		CommonDAL commonDAL = new CommonDAL();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNewReceipt.Text, "", TextCompare: false) == 0)
				{
					txtNewReceipt.Text = Conversions.ToString(0);
				}
				if (Convert.ToDouble(txtNewReceipt.Text) > Remaining_Balance)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("Amntremaining"));
					txtNewReceipt.Text = Conversions.ToString(Remaining_Balance);
					txtNewReceipt.Focus();
					return;
				}
				if (optClosingCreditCard.Checked && ddlClosingPayMode.SelectedIndex == 0)
				{
					ddlClosingPayMode.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMustSelectCC"));
					return;
				}
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				serverDateTime = Conversions.ToDate(Strings.Format(serverDateTime, "dd/MMM/yyyy hh:mm:ss tt"));
				if (commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
				{
				}
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					isBalanceUpdated = true;
					FillModelForBalance(Conversions.ToString(0));
					if (!new CustomerAlterationDAL().UpdateBalance(mobjModel))
					{
						return;
					}
					if (!((global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "0", TextCompare: false) == 0) | ((global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"), "0", TextCompare: false) == 0))) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "", TextCompare: false) != 0)
					{
						int num = ((!optNewOrder.Checked) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
						if (!Information.IsDBNull(num) && num != 0)
						{
							MarkNewSale(mobjModel);
						}
					}
					GetAllRecords(StrGeneralCond);
					short num2 = (short)(grdAllRecords.RowCount - 1);
					short num3 = 0;
					while (true)
					{
						short num4 = num3;
						short num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num3).Cells[0].Value, mobjModel.OrderAltrationID, TextCompare: false))
						{
							grdAllRecords.Row = num3;
							break;
						}
						num3 = (short)unchecked(num3 + 1);
					}
					if (ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					}
					return;
				}
				throw new Exception("DO NOt Update");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void FillModelForCancelOrder()
	{
		try
		{
			mobjModel = new CustomerAlteration();
			CustomerAlteration customerAlteration = mobjModel;
			customerAlteration.OrderAltrationID = intPKID;
			customerAlteration.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerAlteration.CancelAmount = Conversion.Val(txtCancelAmount.Text);
			customerAlteration.Remarks = funFilterReserveText(txtRemarks.Text);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customerAlteration.Remarks, string.Empty, TextCompare: false) == 0)
			{
				customerAlteration.Remarks = "";
			}
			customerAlteration.ActivityLog.LogGroup = "Shop Activities";
			customerAlteration.ActivityLog.ScreenTitle = "Order And Alteration";
			customerAlteration.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customerAlteration.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			customerAlteration = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillModelForBalance(string UPDATEFOR)
	{
		MDIParent1 mDIParent = new MDIParent1();
		try
		{
			if ((!optClosingCash.Checked && !optClosingCreditCard.Checked) ? true : false)
			{
				optClosingCash.Checked = true;
			}
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(serverDateTime.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			int creditCardIDforBalance = default(int);
			if (optClosingCash.Checked)
			{
				creditCardIDforBalance = -1;
			}
			else if (optClosingCreditCard.Checked)
			{
				creditCardIDforBalance = Conversions.ToInteger(Interaction.IIf(ddlClosingPayMode.SelectedIndex == 0, "NULL", RuntimeHelpers.GetObjectValue(ddlClosingPayMode.SelectedValue)));
			}
			mobjModel = new CustomerAlteration();
			if (Conversions.ToDouble(UPDATEFOR) == 0.0)
			{
				CustomerAlteration customerAlteration = mobjModel;
				customerAlteration.OrderAltrationID = intPKID;
				customerAlteration.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				customerAlteration.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
				customerAlteration.RefNo = Conversions.ToInteger(txtRefNo.Text);
				customerAlteration.RefType = Conversions.ToString(Interaction.IIf(optAlteration.Checked, "Alteration", "Order"));
				customerAlteration.PaymentModeForBalance = Conversions.ToString(Interaction.IIf(optClosingCash.Checked, "Cash", "Credit Card"));
				customerAlteration.CreditCardIDforBalance = creditCardIDforBalance;
				customerAlteration.AdvanceReceived = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTotal.Text, string.Empty, TextCompare: false) == 0, 0, Conversion.Val(txtNewReceipt.Text)));
				customerAlteration.BalanceAmount = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTotal.Text, string.Empty, TextCompare: false) == 0, 0, Conversion.Val(txtNewReceipt.Text)));
				customerAlteration.OrderDate = serverDateTime;
				customerAlteration.BlnUpdatingBalance = true;
				customerAlteration = null;
			}
			else if (Conversions.ToDouble(UPDATEFOR) == 1.0)
			{
				CustomerAlteration customerAlteration2 = mobjModel;
				customerAlteration2.OrderAltrationID = intPKID;
				customerAlteration2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				customerAlteration2.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
				customerAlteration2.RefNo = Conversions.ToInteger(txtRefNo.Text);
				customerAlteration2.RefType = Conversions.ToString(Interaction.IIf(optAlteration.Checked, "Alteration", "Order"));
				customerAlteration2.Status = "Closed";
				customerAlteration2.ClearAtShopDate = dtpClosingDate.Value;
				customerAlteration2.ClearAtShopComments = funFilterReserveText(txtClosingComments.Text);
				customerAlteration2.OrderDate = serverDateTime.Date;
				customerAlteration2.BlnUpdatingBalance = false;
				customerAlteration2 = null;
			}
			else if (Conversions.ToDouble(UPDATEFOR) == 2.0)
			{
				CustomerAlteration customerAlteration3 = mobjModel;
				customerAlteration3.OrderAltrationID = intPKID;
				customerAlteration3.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				customerAlteration3.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
				customerAlteration3.RefNo = Conversions.ToInteger(txtRefNo.Text);
				customerAlteration3.RefType = Conversions.ToString(Interaction.IIf(optAlteration.Checked, "Alteration", "Order"));
				customerAlteration3.Status = "Time Barred";
				customerAlteration3.TimeBarredDate = dtpTimeBarred.Value;
				customerAlteration3.TimeBarredComments = funFilterReserveText(txtTimeBarredComments.Text);
				customerAlteration3.OrderDate = serverDateTime;
				customerAlteration3.BlnUpdatingBalance = false;
				customerAlteration3 = null;
			}
			mobjModel.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			mobjModel.ActivityLog.ScreenTitle = Text;
			mobjModel.ActivityLog.LogGroup = "Shop Activities";
			mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			mDIParent = null;
		}
	}

	private void TimeBarred()
	{
		try
		{
			if (!Information.IsDate(dtpTimeBarred.Value))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidBarredDate"));
				dtpTimeBarred.Focus();
			}
			FillModelForBalance(Conversions.ToString(2));
			if (new CustomerAlterationDAL().TimeBarred(mobjModel))
			{
				GetAllRecords(StrGeneralCond);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool CheckCustomDetails()
	{
		try
		{
			if (grdCustomDetails.RecordCount > 0)
			{
				DataTable dataTable = (DataTable)grdCustomDetails.DataSource;
				dataTable.AcceptChanges();
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[4].ToString(), "", TextCompare: false) != 0)
					{
						return true;
					}
				}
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

	private void PrintReport(bool printoption)
	{
		try
		{
			if (!printoption)
			{
				FunAddReportCriteria();
			}
			FunAddReportPramaters(printoption);
			if (!printoption)
			{
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddReportPramaters(bool printoption)
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			int num = default(int);
			if (!printoption)
			{
				hashtable.Add("ReportPath", "\\Customer Reports\\RptCustomerOrder.rpt");
				hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
				hashtable.Add("pm_CompanyAddress", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
				hashtable.Add("@ShopId", num);
				hashtable.Add("@RefNo", grdAllRecords.GetValue(2).ToString());
				hashtable.Add("ShowDetail", CheckCustomDetails());
				hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
				hashtable.Add("blnEnablePointInAmount", global::Utility.Utility.gintAmountRound);
			}
			else
			{
				hashtable.Add("ReportPath", "\\Customer Reports\\CustomerOrderNew.rdlc");
			}
			hashtable.Add("CompanyNameCustOrder", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("CompanyAddressCustOrder", ModUtlVariables.gObjUserInfo.ShopInfo.shopAddress);
			hashtable.Add("PointInQtyCustOrder", global::Utility.Utility.gintQtyRound);
			hashtable.Add("PointInAmountCustOrder", global::Utility.Utility.gintAmountRound);
			hashtable.Add("RefNoCustOrder", grdAllRecords.GetValue(2).ToString());
			num = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			hashtable.Add("ShopIDCustOrder", num);
			hashtable.Add("ShowDetailCustOrder", CheckCustomDetails());
			hashtable.Add("PrintRights", "True");
			if (!printoption)
			{
				global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			}
			if (printoption)
			{
				ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
				reportViewerFor.Print = false;
				reportViewerFor.paramlist = hashtable;
				reportViewerFor.InvoiceType = "CustomerOrderNew";
				reportViewerFor.ShowDialog();
				reportViewerFor.HideDetail = false;
				reportViewerFor.Dispose();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddReportPramaters()
	{
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	public string FunAddReportCriteria()
	{
		try
		{
			if (intPKID == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
			}
			string text = "{vwCustomerOrderAndAlterationPrintInfo.ref_no} = " + Conversions.ToString(intPKID) + "";
			text = text + " and {vwCustomerOrderAndAlterationPrintInfo.shop_id} = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportCriteria, text);
			string result = default(string);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	private void frmCustomerPayment_Resize(object sender, EventArgs e)
	{
	}

	private void frmCustomerPayment_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(global::Utility.Utility.EnumProjectForms.frmAlteration.ToString());
			StrGeneralCond = " Where tblShopOrderAlteration.shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			SetConfigurationBaseSetting();
			StrStatus = "Open";
			grdCustomDetails.Show();
			TextBox textBox = txtDescription;
			System.Drawing.Size size = new System.Drawing.Size(225, 128);
			textBox.Size = size;
			GetAllRecords(StrGeneralCond);
			grdAllRecords_SelectionChanged(null, null);
			grpTechDtl.Text = "Technical Detail";
			if (!((global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "0", TextCompare: false) == 0) | ((global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"), "0", TextCompare: false) == 0))))
			{
				txtProductCode.Enabled = true;
			}
			else
			{
				txtProductCode.Enabled = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMembershipSecurity"), "True", TextCompare: false) == 0, true, false), true, TextCompare: false))
			{
				UiCtrlCustomerCode1.EnableSecurity = true;
			}
			else
			{
				UiCtrlCustomerCode1.EnableSecurity = false;
			}
			ActiveControl = UiCtrlCustomerCode1.txtCustomerCode;
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHold.Checked = result;
			UiCtrlCustomerCode1.ShowTerminatedCustomers = false;
			UiCtrlCustomerCode1.ApplyCustomerTypeSecurity = true;
			ApplyScreenCustomization();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerPayment_Activated(object sender, EventArgs e)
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
				StrStatus = "Open";
				grdCustomDetails.Hide();
				grdCustomDetails.DataSource = null;
				TextBox textBox = txtDescription;
				System.Drawing.Size size = new System.Drawing.Size(465, 128);
				textBox.Size = size;
				txtCustomer.ReadOnly = false;
				if (TabOrderSearch.SelectedIndex == 1)
				{
					TabOrderSearch.SelectTab(0);
				}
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
				grpAlteration.Enabled = false;
				string[] array = grdAllRecords.GetValue(7).ToString().Split(',');
				intPKID = Conversions.ToInteger(grdAllRecords.GetValue(0).ToString());
				intShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				intSaleID = 0;
				intSaleID = GetSaleID(intPKID, intShopID);
				strSaleID = GetSaleIDString(intPKID, intShopID);
				txtRefNo.Text = grdAllRecords.GetValue(2).ToString();
				if (array.Length > 1)
				{
					UiCtrlCustomerCode1.Text = array[0];
					txtCustomer.Text = array[1];
					string customer = new CustomerAlterationDAL().GetCustomer(intSaleID, intShopID);
					UiCtrlCustomerCode1.CustomerID = Conversions.ToInteger(customer.Split(',')[0]);
					UiCtrlCustomerCode1.SelectedCustomerShopID = Conversions.ToInteger(customer.Split(',')[1]);
				}
				else
				{
					UiCtrlCustomerCode1.Text = "";
					txtCustomer.Text = array[0];
					UiCtrlCustomerCode1.CustomerID = 0;
					UiCtrlCustomerCode1.SelectedCustomerShopID = 0;
				}
				chkLayWay.Checked = Conversions.ToBoolean(grdAllRecords.GetValue(26).ToString());
				chkLayWay.Enabled = false;
				txtAddress.Text = grdAllRecords.GetValue(8).ToString();
				txtPhone.Text = grdAllRecords.GetValue(9).ToString();
				txtDescription.Text = grdAllRecords.GetValue(14).ToString();
				txtAddress.Text = grdAllRecords.GetValue(8).ToString();
				txtCancelAmount.Text = Strings.FormatNumber(Conversion.Val(grdAllRecords.GetValue(27).ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.True, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
				txtRemarks.Text = grdAllRecords.GetValue(28).ToString();
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(4))))
				{
					dtpOrderDate.Value = Convert.ToDateTime(CBOCollectionDAL.GetServerDateTime().Date);
					DBTransDate = Convert.ToDateTime(CBOCollectionDAL.GetServerDateTime().Date);
				}
				else
				{
					dtpOrderDate.Value = Convert.ToDateTime(grdAllRecords.GetValue(4).ToString());
					DBTransDate = Convert.ToDateTime(grdAllRecords.GetValue(4).ToString());
				}
				if (!Information.IsDate(grdAllRecords.GetValue(5).ToString()))
				{
					dtpTryDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
					dtpTryDate.Checked = false;
				}
				else
				{
					dtpTryDate.Value = Conversions.ToDate(grdAllRecords.GetValue(5).ToString());
					dtpTryDate.Checked = true;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6))))
				{
					dtpDeliveryDate.Value = Convert.ToDateTime(CBOCollectionDAL.GetServerDateTime().Date);
				}
				else
				{
					dtpDeliveryDate.Value = Convert.ToDateTime(grdAllRecords.GetValue(6).ToString());
				}
				optNewOrder.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(12).ToString(), OrderType.Order.ToString(), TextCompare: false) == 0, true, false));
				optAlteration.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(12).ToString(), OrderType.Alteration.ToString(), TextCompare: false) == 0, true, false));
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))))
				{
					cboCreditCard.SelectedValue = 0;
				}
				else
				{
					cboCreditCard.SelectedValue = grdAllRecords.GetValue(18).ToString();
				}
				txtAdvance.Text = Strings.FormatNumber(Conversion.Val(grdAllRecords.GetValue(11).ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.True, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
				txtNewReceipt.Text = Strings.FormatNumber(Conversion.Val(grdAllRecords.GetValue(10).ToString()) - (Conversion.Val(grdAllRecords.GetValue(11).ToString()) + Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(15).ToString()), 0, grdAllRecords.GetValue(15).ToString())))), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.True, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
				Remaining_Balance = Convert.ToDouble(txtNewReceipt.Text);
				txtClosingTotal.Text = Strings.FormatNumber(Conversions.ToDouble(grdAllRecords.GetValue(10).ToString()), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.True, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
				txtClosingAdvance.Text = Strings.FormatNumber(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), 0, grdAllRecords.GetValue(11).ToString()))) + Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(15).ToString()), 0, grdAllRecords.GetValue(15).ToString()))), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.True, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
				txtClosingBalance.Text = Strings.FormatNumber(Conversion.Val(txtClosingTotal.Text) - Conversion.Val(txtClosingAdvance.Text), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.True, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False);
				optCash.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(17).ToString(), "Cash", TextCompare: false) == 0, true, false));
				optCreditCard.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(17).ToString(), "Credit Card", TextCompare: false) == 0, true, false));
				if (optCreditCard.Checked)
				{
					cboCreditCard.Enabled = true;
					cboCreditCard.SelectedValue = grdAllRecords.GetValue(18).ToString();
				}
				optClosingCash.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(19).ToString(), "Cash", TextCompare: false) == 0, true, false));
				optClosingCreditCard.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(19).ToString(), "Credit Card", TextCompare: false) == 0, true, false));
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))))
				{
					ddlClosingPayMode.SelectedValue = 0;
				}
				else
				{
					ddlClosingPayMode.SelectedValue = grdAllRecords.GetValue(20).ToString();
				}
				btnBalanceUpdate.Enabled = false;
				if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
				{
					btnClose.Enabled = false;
					btnBalanceUpdate.Enabled = false;
					btnTimeBarred.Enabled = false;
				}
				else
				{
					if (((Information.IsDBNull(grdAllRecords.GetValue(21).ToString()) | (grdAllRecords.GetValue(21).ToString().Length == 0)) && (Information.IsDBNull(grdAllRecords.GetValue(23).ToString()) | (grdAllRecords.GetValue(23).ToString().Length == 0))) ? true : false)
					{
						btnClose.Enabled = true;
					}
					else
					{
						btnClose.Enabled = false;
					}
					if (btnClose.Enabled)
					{
						btnBalanceUpdate.Enabled = Conversions.ToBoolean(Interaction.IIf(Conversion.Val(txtNewReceipt.Text) == 0.0, false, true));
						btnCancelOrder.Enabled = true;
					}
					if (((Information.IsDBNull(grdAllRecords.GetValue(21).ToString()) | (grdAllRecords.GetValue(21).ToString().Length == 0)) && (Information.IsDBNull(grdAllRecords.GetValue(23).ToString()) | (grdAllRecords.GetValue(23).ToString().Length == 0))) ? true : false)
					{
						btnTimeBarred.Enabled = true;
					}
					else
					{
						btnTimeBarred.Enabled = false;
					}
				}
				GetDetail(intPKID, intSaleID, intShopID);
				GetCustomOrderDetail(intPKID, intShopID);
				grdCustomDetails.Show();
				TextBox textBox = txtDescription;
				System.Drawing.Size size = new System.Drawing.Size(225, 128);
				textBox.Size = size;
				lnkCustomDetails.Hide();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit, Conversions.ToString(0));
				ListOfDeletedIDs = string.Empty;
				if ((!optClosingCash.Checked && !optClosingCreditCard.Checked) ? true : false)
				{
					optClosingCash.Checked = true;
					ddlClosingPayMode.Enabled = false;
				}
				if (new CustomerAlterationDAL().IsBalanceActPerformed(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, intPKID))
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
				}
				ReCalc_TotalPrice();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode1.txtCustomerCode.Text, string.Empty, TextCompare: false) == 0)
				{
					txtCustomer.ReadOnly = false;
					UiCtrlCustomerCode1.txtCustomerCode.Focus();
				}
				else
				{
					txtCustomer.ReadOnly = true;
					UiCtrlCustomerCode1.txtCustomerCode.Focus();
				}
				if (isEnabledDeliverOrder)
				{
					bool result = false;
					bool.TryParse(grdAllRecords.GetRow().Cells[25].Text, out result);
					if (btnDeliverOrder.Enabled)
					{
						btnDeliverOrder.Enabled = !result;
						if (!btnDeliverOrder.Enabled)
						{
							btnCancelOrder.Enabled = false;
							btnUpdate.Enabled = false;
						}
						else
						{
							btnCancelOrder.Enabled = true;
							btnUpdate.Enabled = true;
						}
					}
					else
					{
						btnDeliverOrder.Enabled = false;
					}
				}
				if (!btnClose.Enabled & !isEnabledDeliverOrder)
				{
					btnCancelOrder.Enabled = false;
					btnUpdate.Enabled = false;
				}
				TextBox textBox2 = txtDescription;
				size = new System.Drawing.Size(225, 100);
				textBox2.Size = size;
				btnDetailsUpdate.Enabled = true;
				btnDetailsUpdate.Visible = true;
				if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)) && Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0) ? true : false)
				{
					btnDeliverOrder.Enabled = false;
					btnClose.Enabled = false;
					btnUpdate.Enabled = false;
					btnCancelOrder.Enabled = false;
					btnDetailsUpdate.Visible = false;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdvance.Text, txtClosingAdvance.Text, TextCompare: false) == 0) & (btnClose.Enabled | btnDeliverOrder.Enabled))
				{
					btnUpdate.Enabled = true;
				}
				else
				{
					btnUpdate.Enabled = false;
					TextBox textBox3 = txtDescription;
					size = new System.Drawing.Size(225, 100);
					textBox3.Size = size;
					btnDetailsUpdate.Enabled = true;
					btnDetailsUpdate.Visible = true;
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
			CustomerAlteration customerAlteration = null;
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

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			TabOrderSearch.SelectTab(0);
			grdAllRecords_SelectionChanged(null, null);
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
		string text = " Where 1=1 ";
		if (DateTime.Compare(dtpSearchStartDate.Value.Date, dtpSearchEndDate.Value.Date) > 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateLessEqlFromDate"));
			return;
		}
		if (!chkShowOpenOrder.Checked)
		{
			if (optSearchAlteration.Checked)
			{
				text += " AND ref_type = 'Alteration'";
			}
			else if (optSearchNewOrder.Checked)
			{
				text += " AND ref_type = 'Order'";
			}
			else if (optSearchBoth.Checked)
			{
				text = "";
			}
			if (txtSearchPhone.Text.Length > 0)
			{
				text = text + " AND customer_contact_no Like '" + Strings.Replace(txtSearchPhone.Text, "'", "''", 1, -1, CompareMethod.Text) + "%'";
			}
			if (txtSearchCustomer.Text.Length > 0)
			{
				text = text + " AND customer_name Like '" + Strings.Replace(txtSearchCustomer.Text, "'", "''", 1, -1, CompareMethod.Text) + "%'";
			}
			if ((txtRange1.Text.Length > 0) & (txtRange2.Text.Length > 0))
			{
				text = text + " AND ref_No Between " + txtRange1.Text + " and " + txtRange2.Text;
			}
			else if (txtRange1.Text.Length > 0)
			{
				text = text + " AND ref_No = " + txtRange1.Text;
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
						text = text + " AND REPLACE(CONVERT(VARCHAR(11),Try_date, 106),' ', '/') Between Convert(DateTime,'" + Strings.Format(dtpSearchStartDate.Value.Date, "dd/MMM/yyyy") + "', 108) and CONVERT(DATETIME,'" + Strings.Format(dtpSearchEndDate.Value.Date, "dd/MMM/yyyy") + "', 108)";
					}
				}
				else if (optDeliveryDates.Checked && (Information.IsDate(dtpSearchStartDate.Value.Date) & Information.IsDate(dtpSearchEndDate.Value.Date)))
				{
					text = text + " AND REPLACE(CONVERT(VARCHAR(11),delivery_date, 106),' ', '/') Between Convert(DateTime,'" + Strings.Format(dtpSearchStartDate.Value.Date, "dd/MMM/yyyy") + "', 108) and CONVERT(DATETIME,'" + Strings.Format(dtpSearchEndDate.Value.Date, "dd/MMM/yyyy") + "', 108)";
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSearchStatus.Text, "Closed", TextCompare: false) == 0)
			{
				text += " AND clear_at_shop_date IS Not NULL ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSearchStatus.Text, "Time Barred", TextCompare: false) == 0)
			{
				text += " AND time_barred_date IS Not NULL ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlSearchStatus.Text, "Open", TextCompare: false) == 0)
			{
				text += " AND Status  ='Open' ";
			}
			text = text + " AND tblShopOrderAlteration.Shop_Id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			if (optDelivered.Checked)
			{
				text += " and Delivered = 1";
			}
			else if (optUnDelivered.Checked)
			{
				text += " and Delivered = 0";
			}
			text += " ORDER BY tblShopOrderAlteration.order_altration_id Desc";
		}
		else
		{
			if (txtSearchPhone.Text.Length > 0)
			{
				text = text + " AND customer_contact_no Like '" + Strings.Replace(txtSearchPhone.Text, "'", "''", 1, -1, CompareMethod.Text) + "%'";
			}
			if (txtSearchCustomer.Text.Length > 0)
			{
				text = text + " AND customer_name Like '" + Strings.Replace(txtSearchCustomer.Text, "'", "''", 1, -1, CompareMethod.Text) + "%'";
			}
			text = text + " AND tblShopOrderAlteration.Shop_Id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			text += " AND (tblShopOrderAlteration.total_amount-tblShopOrderAlteration.advance_received)=0 and tblShopOrderAlteration.status='open' ";
			text += " ORDER BY tblShopOrderAlteration.order_altration_id Desc";
		}
		GetAllRecords(text);
		if (grdAllRecords.RecordCount == 0)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
		}
	}

	private void CloseOrder()
	{
		try
		{
			if (!Information.IsDate(dtpClosingDate.Value))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidClosingDate"));
				dtpClosingDate.Focus();
			}
			else if ((Conversion.Val(txtNewReceipt.Text) > 0.0) & btnBalanceUpdate.Enabled)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDueBalanceValidation"));
				btnBalanceUpdate.Focus();
				return;
			}
			FillModelForBalance(Conversions.ToString(1));
			if (new CustomerAlterationDAL().CloseOrder(mobjModel))
			{
				GetAllRecords(StrGeneralCond);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void optCreditCard_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!optCreditCard.Checked)
			{
				cboCreditCard.SelectedValue = 0;
				cboCreditCard.Enabled = false;
			}
			else
			{
				cboCreditCard.Enabled = true;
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

	private void grdDetailEntry_AddingRecord(object sender, CancelEventArgs e)
	{
		try
		{
			grdDetailEntry.SetValue(16, "Delete");
			if ((grdDetailEntry.GetValue(4) == null) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetValue(4))) | (grdDetailEntry.GetValue(5) == null) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetValue(5))) | (grdDetailEntry.GetValue(6) == null) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetValue(6))))
			{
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

	private void grdDetailEntry_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 5 && ((!((global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "0", TextCompare: false) == 0) | ((global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"), "0", TextCompare: false) == 0))) && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetRow().Cells[13].Value))) ? true : false))
			{
				GridEXCell gridEXCell = grdDetailEntry.GetRow().Cells[15];
				int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				int productItemID = Conversions.ToInteger(grdDetailEntry.GetRow().Cells[13].Value);
				DateTime value = dtpOrderDate.Value;
				double dblItemPrice = Conversions.ToDouble(grdDetailEntry.GetRow().Cells[6].Value);
				double dblQty = Conversions.ToDouble(grdDetailEntry.GetRow().Cells[5].Value);
				int QtyofX = 0;
				bool IsBuyXGetYFreeDisc = false;
				int DiscountType = 0;
				int _DiscountID = default(int);
				gridEXCell.Value = SaleAndReturnDAL.GetSKUDiscountValue(shopID, productItemID, value, dblItemPrice, dblQty, ref _DiscountID, _ApplyCutPieceDiscount: false, IsLoyalityClub: false, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, 0.0, ref DiscountType);
			}
			if ((e.Column.Index == 5) | (e.Column.Index == 6))
			{
				if (Convert.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetRow().Cells[6].Value)))
				{
					grdDetailEntry.GetRow().Cells[6].Value = 0;
				}
				if (Convert.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetRow().Cells[5].Value)))
				{
					grdDetailEntry.GetRow().Cells[5].Value = 0;
				}
				if (Convert.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetRow().Cells[15].Value)))
				{
					grdDetailEntry.GetRow().Cells[15].Value = 0;
				}
				if (Convert.IsDBNull(RuntimeHelpers.GetObjectValue(grdDetailEntry.GetRow().Cells[6].Value)) | (grdDetailEntry.GetRow().Cells[6].Value == null))
				{
					grdDetailEntry.GetRow().Cells[6].Value = 0;
				}
				double num = Conversions.ToDouble(grdDetailEntry.GetRow().Cells[6].Value);
				double num2 = Conversions.ToDouble(grdDetailEntry.GetRow().Cells[5].Value);
				double num3 = Conversions.ToDouble(grdDetailEntry.GetRow().Cells[15].Value);
				if (grdDetailEntry.GetRow().Cells[13].Value != null)
				{
					grdDetailEntry.GetRow().Cells[12].Value = (num - num3) * num2;
				}
				else
				{
					grdDetailEntry.GetRow().Cells[12].Value = Conversion.Val(Conversion.Val(grdDetailEntry.GetRow().Cells[6].Text.Replace(",", "")) * Conversion.Val(grdDetailEntry.GetRow().Cells[5].Text.Replace(",", "")));
				}
				grdDetailEntry.Refresh();
				GetTotal();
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

	private void grdDetailEntry_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdDetailEntry.AllowDelete = InheritableBoolean.True;
			grdDetailEntry.Delete();
			DataTable dataTable = (DataTable)grdDetailEntry.DataSource;
			if (dataTable.Rows.Count == 0)
			{
				grdDetailEntry.Refetch();
				return;
			}
			dataTable.AcceptChanges();
			grdDetailEntry.AllowDelete = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDetailEntry_DeletingRecords(object sender, CancelEventArgs e)
	{
		try
		{
			ListOfDeletedIDs = ListOfDeletedIDs + "," + grdDetailEntry.GetValue(1).ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDetailEntry_GotFocus(object sender, EventArgs e)
	{
		grdDetailEntry.Col = 0;
		grdDetailEntry.Row = -1;
		grdAllRecords.EditMode = EditMode.EditOn;
	}

	private void grdDetailEntry_RecordAdded(object sender, EventArgs e)
	{
		try
		{
			grdDetailEntry.SetValue(16, "Delete");
			GetTotal();
			grdDetailEntry.Col = 0;
			grdDetailEntry.Row = -1;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDetailEntry_RecordsDeleted(object sender, EventArgs e)
	{
		try
		{
			GetTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnBalanceUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			UpdateBalance();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message.ToString(), "DO NOt Update", TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		try
		{
			CloseOrder();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnTimeBarred_Click(object sender, EventArgs e)
	{
		try
		{
			TimeBarred();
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
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoRecordFoundForPrint"));
			}
			else
			{
				PrintReport(printoption: false);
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

	private void txtRange1_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtRange1.Text.Trim()))
			{
				txtRange1.Text = "";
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

	private void txtRange2_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtRange2.Text.Trim()))
			{
				txtRange2.Text = "";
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

	private void txtAdvance_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtAdvance.Text.Trim()))
			{
				txtAdvance.Text = "";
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

	private void txtNewReceipt_TextChanged(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optClosingCreditCard_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!optClosingCreditCard.Checked)
			{
				ddlClosingPayMode.SelectedValue = 0;
				ddlClosingPayMode.Enabled = false;
			}
			else
			{
				ddlClosingPayMode.Enabled = true;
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

	private void TabOrderSearch_Selected(object sender, TabControlEventArgs e)
	{
		if (e.TabPageIndex != 0)
		{
			txtSearchPhone.Focus();
		}
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		try
		{
			chkShowOpenOrder.Checked = false;
			txtSearchPhone.Text = string.Empty;
			txtSearchCustomer.Text = string.Empty;
			ddlSearchStatus.SelectedIndex = 0;
			txtRange1.Text = string.Empty;
			txtRange2.Text = string.Empty;
			optSearchNewOrder.Checked = true;
			dtpSearchStartDate.Value = DateAndTime.Now.Date;
			dtpSearchEndDate.Value = DateAndTime.Now.Date;
			optSearchAllDates.Checked = true;
			optAllDO.Checked = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHold_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.AllowHold = chkHold.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_GetProduct(uiCtrlProductCode sender)
	{
		int num = 6;
		int num2 = 0;
		try
		{
			num2 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("OrderAlterationLineItem"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			DataTable dataTable = (DataTable)grdDetailEntry.DataSource;
			if (num2 != 0 && txtProductCode.Text.Length > 0 && (double)txtProductCode.LineItemID != Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("OrderAlterationLineItem")))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgunMappedLineitem"));
				txtProductCode.Text = string.Empty;
				return;
			}
			if (grdDetailEntry.RecordCount > 0)
			{
				grdDetailEntry.MoveFirst();
			}
			int num3 = checked(grdDetailEntry.RecordCount - 1);
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				int result = 0;
				try
				{
					int.TryParse(grdDetailEntry.GetValue(13).ToString(), out result);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				if (txtProductCode.ProductItemID == result)
				{
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry")))
					{
						num = (int)MessageBox.Show(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgPrdAlreadyExistsGRN"), grdDetailEntry.GetValue(5)), ","), ModUtlGlobalFunctions.GetMessageString("gMsgAddMoreQty"))), ModUtlGlobalFunctions.GetMessageString("gMsgConfirmation"), MessageBoxButtons.YesNo);
					}
					if (num == 6)
					{
						grdDetailEntry.SetValue(5, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(grdDetailEntry.GetValue(5), Interaction.IIf(txtProductCode.Qty > 0.0, txtProductCode.Qty, 1)));
						grdDetailEntry.SetValue(12, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdDetailEntry.GetValue(5), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(grdDetailEntry.GetValue(6), grdDetailEntry.GetValue(15))));
						grdDetailEntry.UpdateData();
						grdDetailEntry.Refresh();
						txtTotal.Text = grdDetailEntry.GetTotalRow().Cells[12].Text;
					}
					return;
				}
				grdDetailEntry.MoveNext();
				num4 = checked(num4 + 1);
			}
			double num7 = 0.0;
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsShowShopInvMsg")))
			{
				double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, txtProductCode.ProductItemID);
			}
			string value = Conversions.ToString(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")));
			string value2 = Conversions.ToString(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
			if ((Conversions.ToDouble(value) == (double)txtProductCode.ProductItemID) | (Conversions.ToDouble(value2) == (double)txtProductCode.ProductItemID))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSKUValidation"));
				return;
			}
			DataRow dataRow = dataTable.NewRow();
			dataRow[13] = txtProductCode.ProductItemID;
			dataRow[4] = txtProductCode.ProductName;
			if (txtProductCode.IsUserDefine)
			{
				frmUserPrice frmUserPrice2 = new frmUserPrice();
				frmUserPrice2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmUserPrice2, frmUserPrice2.Name);
				frmUserPrice2.ShowDialog();
				dataRow[6] = frmUserPrice2.SalePrice;
				dataRow[5] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversion.Val(frmUserPrice2.Qty) == 0.0, 1, Conversion.Val(frmUserPrice2.Qty)));
				frmUserPrice2 = null;
			}
			else
			{
				dataRow[6] = txtProductCode.Price;
				dataRow[5] = 1;
			}
			dataRow[0] = 0;
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			int productItemID = Conversions.ToInteger(dataRow[13]);
			DateTime saleDateTime = Conversions.ToDate(Strings.Format(dtpOrderDate.Value.Date, "dd/MMM/yyyy") + " " + Strings.Format(dtpOrderDate.Value, "hh:m tt"));
			double dblItemPrice = Conversions.ToDouble(dataRow[6]);
			double dblQty = Conversions.ToDouble(dataRow[5]);
			int QtyofX = 0;
			bool IsBuyXGetYFreeDisc = false;
			int DiscountType = 0;
			int _DiscountID = default(int);
			dataRow[15] = SaleAndReturnDAL.GetSKUDiscountValue(shopID, productItemID, saleDateTime, dblItemPrice, dblQty, ref _DiscountID, _ApplyCutPieceDiscount: false, IsLoyalityClub: false, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, 0.0, ref DiscountType);
			double num8 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow[15], dataRow[5]));
			dataRow[14] = _DiscountID;
			dataRow[12] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[6])) * Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[5])) - Conversion.Val(num8);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			if (filterDataFromDataTable.Count > 0)
			{
				dataRow[16] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				num7 = Conversions.ToDouble(dataRow[12]);
			}
			dataTable.Rows.Add(dataRow);
			grdDetailEntry.DataSource = dataTable;
			grdDetailEntry.Refetch();
			GetTotal();
			grdDetailEntry.Col = 0;
			grdDetailEntry.Row = -1;
			ApplyGridSettings();
			grdDetailEntry.MoveLast();
			txtProductCode.Focus();
			txtProductCode.txtProductCode.SelectionStart = 0;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
	}

	/// <summary>
	///  this function will use when order delivery is enable
	///  this function only save invoice with advance payment
	///  </summary>
	/// <param name="objAlteration"></param>
	/// <param name="MyAction"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	private bool MarkSaleForAdvancePayment(CustomerAlteration objAlteration, global::Utility.Utility.EnumActions MyAction)
	{
		try
		{
			mobjSaleModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjSaleModel;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			saleAndReturn.SaleID = intSaleID;
			saleAndReturn.POSInvoiceNo = Conversions.ToString(0);
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleDateTime = Conversions.ToDate(Conversions.ToString(dtpOrderDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			saleAndReturn.CreditCard.CreditCardID = Conversions.ToInteger(cboCreditCard.SelectedValue);
			saleAndReturn.NetTotal = Conversion.Val(txtAdvance.Text.Replace(",", ""));
			saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			saleAndReturn.Customer.MemberName = "";
			saleAndReturn.ExternalRefID = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-" + Conversions.ToString(objAlteration.OrderAltrationID);
			saleAndReturn.ExternalRefType = Conversions.ToString(Interaction.IIf(optNewOrder.Checked, "Order", "Alteration"));
			if (optCash.Checked)
			{
				saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
			}
			else if (optCreditCard.Checked)
			{
				saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.CreditCard;
			}
			if (optCreditCard.Checked)
			{
				saleAndReturn.BalanceAmount = 0.0;
				saleAndReturn.CreditCardAmount = Conversion.Val(txtAdvance.Text.Replace(",", ""));
				saleAndReturn.CashAmount = 0.0;
			}
			else
			{
				saleAndReturn.CreditCardAmount = 0.0;
				saleAndReturn.BalanceAmount = 0.0;
				saleAndReturn.CashAmount = Conversion.Val(txtAdvance.Text.Replace(",", ""));
			}
			saleAndReturn.Comments = Strings.Left(txtDescription.Text, 250);
			saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
			saleAndReturn.ActivityLog.ScreenTitle = "Order And Alteration";
			saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			double num = 0.0;
			double num2 = 0.0;
			double result = 0.0;
			DataTable dataTable = (DataTable)grdDetailEntry.DataSource;
			dataTable.AcceptChanges();
			int num3 = ((!optNewOrder.Checked) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
			ProductDAL productDAL = new ProductDAL();
			string productCodeAgainstItemID = ProductDAL.GetProductCodeAgainstItemID(num3);
			double.TryParse(txtAdvance.Text, out result);
			SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(0, num3, 1.0, result, 0.0, productCodeAgainstItemID);
			double num4 = 0.0;
			SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
			saleAndReturnItems2.ProductBatchNo = Conversions.ToString(0.0);
			saleAndReturnItems2.ProductUnitDiscount = 0.0;
			saleAndReturnItems2.ProductDiscountID = 0.0;
			saleAndReturnItems2.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(num3), global::Utility.Utility.gintAmountRound);
			saleAndReturnItems2 = null;
			saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
			saleAndReturn.Customer.MemberID = UiCtrlCustomerCode1.CustomerID;
			saleAndReturn.CustomerShopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
			saleAndReturn = null;
			string strMsgIfPhyAuditExists = "";
			if (new SaleAndReturnDAL().Add(mobjSaleModel, MyAction, ref strMsgIfPhyAuditExists))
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

	private bool MarkSale(CustomerAlteration objAlteration, global::Utility.Utility.EnumActions MyAction)
	{
		try
		{
			mobjSaleModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjSaleModel;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			saleAndReturn.SaleID = intSaleID;
			saleAndReturn.POSInvoiceNo = Conversions.ToString(0);
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleDateTime = Conversions.ToDate(Conversions.ToString(dtpOrderDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			saleAndReturn.CreditCard.CreditCardID = Conversions.ToInteger(cboCreditCard.SelectedValue);
			saleAndReturn.NetTotal = Conversion.Val(txtAdvance.Text.Replace(",", ""));
			saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			saleAndReturn.Customer.MemberName = "";
			saleAndReturn.ExternalRefID = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-" + Conversions.ToString(objAlteration.OrderAltrationID);
			saleAndReturn.ExternalRefType = Conversions.ToString(Interaction.IIf(optNewOrder.Checked, "Order", "Alteration"));
			if (optCash.Checked)
			{
				saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
			}
			else if (optCreditCard.Checked)
			{
				saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.CreditCard;
			}
			if (optCreditCard.Checked)
			{
				saleAndReturn.BalanceAmount = 0.0;
				saleAndReturn.CreditCardAmount = Conversion.Val(txtAdvance.Text.Replace(",", ""));
				saleAndReturn.CashAmount = 0.0;
			}
			else
			{
				saleAndReturn.CreditCardAmount = 0.0;
				saleAndReturn.BalanceAmount = 0.0;
				saleAndReturn.CashAmount = Conversion.Val(txtAdvance.Text.Replace(",", ""));
			}
			saleAndReturn.Comments = Strings.Left(txtDescription.Text, 250);
			saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
			saleAndReturn.ActivityLog.ScreenTitle = "Order And Alteration";
			saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			DataTable dataTable = (DataTable)grdDetailEntry.DataSource;
			dataTable.AcceptChanges();
			int num4 = ((!optNewOrder.Checked) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[13])) && ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[13], 0, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[13], num4, TextCompare: false)) ? true : false))
				{
					SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(Conversions.ToInteger(row[0].ToString()), Conversions.ToInteger(row[13].ToString()), Conversions.ToDouble(row[5].ToString()), Conversions.ToDouble(row[6].ToString()));
					double num5 = 0.0;
					SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
					saleAndReturnItems2.ProductBatchNo = Conversions.ToString(0.0);
					SaleAndReturnItems saleAndReturnItems3 = saleAndReturnItems2;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					DataRow dataRow2 = row;
					EnumGridDtlEntry columnIndex = EnumGridDtlEntry.Sale_Unit_Disc;
					array[0] = RuntimeHelpers.GetObjectValue(dataRow2[(int)columnIndex]);
					array[1] = global::Utility.Utility.gintAmountRound;
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
					if (array3[0])
					{
						dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array3[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
					}
					saleAndReturnItems3.ProductUnitDiscount = Conversions.ToDouble(value);
					saleAndReturnItems2.ProductDiscountID = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", row[14]));
					saleAndReturnItems2.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(Conversions.ToInteger(row[13])), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2 = null;
					num += Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[5])) * (Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[6])) - saleAndReturnItems.ProductUnitDiscount);
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
				}
			}
			num3 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdvance.Text, string.Empty, TextCompare: false) != 0) ? Convert.ToDouble(txtAdvance.Text) : 0.0);
			num2 = num3 - num;
			if (num2 != 0.0)
			{
				if (num2 > 0.0)
				{
					SaleAndReturnItems saleAndReturnItems4 = new SaleAndReturnItems(0, num4, 1.0, num2);
					double num6 = 0.0;
					SaleAndReturnItems saleAndReturnItems5 = saleAndReturnItems4;
					saleAndReturnItems5.ProductBatchNo = Conversions.ToString(0.0);
					saleAndReturnItems5.ProductUnitDiscount = 0.0;
					saleAndReturnItems5.ProductDiscountID = 0.0;
					saleAndReturnItems5 = null;
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems4);
				}
				else if (num2 < 0.0)
				{
					SaleAndReturnItems saleAndReturnItems6 = new SaleAndReturnItems(0, num4, -1.0, -1.0 * num2);
					double num7 = 0.0;
					SaleAndReturnItems saleAndReturnItems7 = saleAndReturnItems6;
					saleAndReturnItems7.ProductBatchNo = Conversions.ToString(0.0);
					num7 = 0.0;
					saleAndReturnItems7.ProductUnitDiscount = 0.0;
					saleAndReturnItems7.ProductDiscountID = 0.0;
					saleAndReturnItems7.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(num4), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems7 = null;
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems6);
				}
			}
			saleAndReturn.Customer.MemberID = UiCtrlCustomerCode1.CustomerID;
			saleAndReturn.CustomerShopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
			saleAndReturn = null;
			string strMsgIfPhyAuditExists = "";
			if (new SaleAndReturnDAL().Add(mobjSaleModel, MyAction, ref strMsgIfPhyAuditExists))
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

	private bool MarkSaleForOrderDelivery(CustomerAlteration objAlteration, global::Utility.Utility.EnumActions MyAction)
	{
		try
		{
			mobjSaleModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjSaleModel;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			saleAndReturn.SaleID = 0;
			saleAndReturn.POSInvoiceNo = Conversions.ToString(0);
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleDateTime = Conversions.ToDate(Conversions.ToString(dtpClosingDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			saleAndReturn.CreditCard.CreditCardID = Conversions.ToInteger(cboCreditCard.SelectedValue);
			saleAndReturn.NetTotal = 0.0;
			saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			saleAndReturn.Customer.MemberName = "";
			saleAndReturn.ExternalRefID = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-" + Conversions.ToString(objAlteration.OrderAltrationID);
			saleAndReturn.ExternalRefType = Conversions.ToString(Interaction.IIf(optNewOrder.Checked, "Order", "Alteration"));
			if (optCash.Checked)
			{
				saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
			}
			else if (optCreditCard.Checked)
			{
				saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.CreditCard;
			}
			if (optCreditCard.Checked)
			{
				saleAndReturn.BalanceAmount = 0.0;
				saleAndReturn.CreditCardAmount = 0.0;
				saleAndReturn.CashAmount = 0.0;
			}
			else
			{
				saleAndReturn.CreditCardAmount = 0.0;
				saleAndReturn.BalanceAmount = 0.0;
				saleAndReturn.CashAmount = 0.0;
			}
			saleAndReturn.Comments = Strings.Left(txtDescription.Text, 250);
			saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
			saleAndReturn.ActivityLog.ScreenTitle = "Order And Alteration";
			saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			DataTable dataTable = (DataTable)grdDetailEntry.DataSource;
			dataTable.AcceptChanges();
			int num4 = ((!optNewOrder.Checked) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[13])) && ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[13], 0, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[13], num4, TextCompare: false)) ? true : false))
				{
					SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(Conversions.ToInteger(row[0].ToString()), Conversions.ToInteger(row[13].ToString()), Conversions.ToDouble(row[5].ToString()), Conversions.ToDouble(row[6].ToString()));
					double num5 = 0.0;
					SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
					saleAndReturnItems2.ProductBatchNo = Conversions.ToString(0.0);
					SaleAndReturnItems saleAndReturnItems3 = saleAndReturnItems2;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					DataRow dataRow2 = row;
					EnumGridDtlEntry columnIndex = EnumGridDtlEntry.Sale_Unit_Disc;
					array[0] = RuntimeHelpers.GetObjectValue(dataRow2[(int)columnIndex]);
					array[1] = global::Utility.Utility.gintAmountRound;
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
					if (array3[0])
					{
						dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array3[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
					}
					saleAndReturnItems3.ProductUnitDiscount = Conversions.ToDouble(value);
					saleAndReturnItems2.ProductDiscountID = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", row[14]));
					saleAndReturnItems2.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(Conversions.ToInteger(row[13])), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2 = null;
					num += Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[5])) * (Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[6])) - saleAndReturnItems.ProductUnitDiscount);
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
				}
			}
			SaleAndReturnItems saleAndReturnItems4 = new SaleAndReturnItems(0, num4, -1.0, num);
			SaleAndReturnItems saleAndReturnItems5 = saleAndReturnItems4;
			saleAndReturnItems5.ProductBatchNo = Conversions.ToString(0.0);
			saleAndReturnItems5.ProductUnitDiscount = 0.0;
			saleAndReturnItems5.ProductDiscountID = 0.0;
			saleAndReturnItems5.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(num4), global::Utility.Utility.gintAmountRound);
			saleAndReturnItems5 = null;
			saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems4);
			saleAndReturn.Customer.MemberID = UiCtrlCustomerCode1.CustomerID;
			saleAndReturn.CustomerShopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
			saleAndReturn = null;
			string strMsgIfPhyAuditExists = "";
			if (new SaleAndReturnDAL().Add(mobjSaleModel, MyAction, ref strMsgIfPhyAuditExists))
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

	private bool MarkNewSale(CustomerAlteration objAlteration)
	{
		try
		{
			mobjSaleModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjSaleModel;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			saleAndReturn.SaleID = 0;
			saleAndReturn.POSInvoiceNo = Conversions.ToString(0);
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleDateTime = serverDateTime;
			saleAndReturn.CreditCard.CreditCardID = Conversions.ToInteger(ddlClosingPayMode.SelectedValue);
			saleAndReturn.NetTotal = Conversion.Val(txtNewReceipt.Text.Replace(",", ""));
			saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			saleAndReturn.Customer.MemberName = "";
			saleAndReturn.ExternalRefID = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-" + Conversions.ToString(objAlteration.OrderAltrationID);
			saleAndReturn.ExternalRefType = Conversions.ToString(Interaction.IIf(optNewOrder.Checked, "Order", "Alteration"));
			if (optClosingCash.Checked)
			{
				saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
			}
			else if (optClosingCreditCard.Checked)
			{
				saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.CreditCard;
			}
			if (optClosingCreditCard.Checked)
			{
				saleAndReturn.BalanceAmount = 0.0;
				saleAndReturn.CreditCardAmount = Conversion.Val(txtNewReceipt.Text.Replace(",", ""));
				saleAndReturn.CashAmount = 0.0;
			}
			else
			{
				saleAndReturn.CreditCardAmount = 0.0;
				saleAndReturn.BalanceAmount = 0.0;
				saleAndReturn.CashAmount = Conversion.Val(txtNewReceipt.Text.Replace(",", ""));
			}
			saleAndReturn.Comments = Strings.Left(txtDescription.Text, 250);
			saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
			saleAndReturn.ActivityLog.ScreenTitle = "Order And Alteration";
			saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			double num = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNewReceipt.Text, "", TextCompare: false) == 0) ? 0.0 : Conversions.ToDouble(txtNewReceipt.Text));
			int num2 = ((!optNewOrder.Checked) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
			if (num > 0.0)
			{
				SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(0, num2, 1.0, num);
				double num3 = 0.0;
				SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
				saleAndReturnItems2.ProductBatchNo = Conversions.ToString(0.0);
				num3 = 0.0;
				saleAndReturnItems2.ProductUnitDiscount = 0.0;
				saleAndReturnItems2.ProductDiscountID = 0.0;
				saleAndReturnItems2.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(num2), global::Utility.Utility.gintAmountRound);
				saleAndReturnItems2 = null;
				saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
			}
			else if (num < 0.0)
			{
				SaleAndReturnItems saleAndReturnItems3 = new SaleAndReturnItems(0, num2, -1.0, num);
				double num4 = 0.0;
				SaleAndReturnItems saleAndReturnItems4 = saleAndReturnItems3;
				saleAndReturnItems4.ProductBatchNo = Conversions.ToString(0.0);
				num4 = 0.0;
				saleAndReturnItems4.ProductUnitDiscount = 0.0;
				saleAndReturnItems4.ProductDiscountID = 0.0;
				saleAndReturnItems4.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(num2), global::Utility.Utility.gintAmountRound);
				saleAndReturnItems4 = null;
				saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems3);
			}
			saleAndReturn.Customer.MemberID = UiCtrlCustomerCode1.CustomerID;
			saleAndReturn.CustomerShopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
			saleAndReturn = null;
			string strMsgIfPhyAuditExists = "";
			if (new SaleAndReturnDAL().Add(mobjSaleModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists))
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

	private void ReCalc_TotalPrice()
	{
		try
		{
			DataTable dataTable = (DataTable)grdDetailEntry.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				row[12] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Conversions.ToDouble(row[6]) - Conversions.ToDouble(row[15]), row[5]);
			}
			GetTotal();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCopyNew_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRow().RowType != RowType.FilterRow && grdAllRecords.RowCount != 0 && grdAllRecords.GetRow().RowType != RowType.TotalRow)
			{
				TabOrderSearch.SelectTab(0);
				ReSetControls();
				StrStatus = "Open";
				txtCustomer.Text = grdAllRecords.GetValue(7).ToString();
				txtAddress.Text = grdAllRecords.GetValue(8).ToString();
				txtPhone.Text = grdAllRecords.GetValue(9).ToString();
				txtDescription.Text = grdAllRecords.GetValue(14).ToString();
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

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkShowOpenOrder.Checked)
			{
				grpOrderStatus.Enabled = false;
				grpOrderStatus.Enabled = false;
				grpRefRange.Enabled = false;
				grpOrderType.Enabled = false;
				grpSearchDates.Enabled = false;
			}
			else
			{
				grpOrderStatus.Enabled = true;
				grpOrderStatus.Enabled = true;
				grpRefRange.Enabled = true;
				grpOrderType.Enabled = true;
				grpSearchDates.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btn3Print_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoRecordFoundForPrint"));
			}
			else
			{
				PrintReport(printoption: true);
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

	private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar != '\b' && !Regex.IsMatch(Conversions.ToString(e.KeyChar), "^\\d$"))
			{
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlCustomerCode1_GetCustomer(uiCtrlCustomerCode sender)
	{
		try
		{
			if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length >= 1)
			{
				txtCustomer.Text = UiCtrlCustomerCode1.CustomerName;
				txtCustomer.ReadOnly = true;
			}
			else
			{
				UiCtrlCustomerCode1.CustomerID = 0;
				txtCustomer.ReadOnly = false;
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

	public string ConcatString()
	{
		string result = default(string);
		try
		{
			string text = "";
			text = UiCtrlCustomerCode1.Text;
			text = text + "," + txtCustomer.Text;
			result = text;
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

	private void grdAllRecords_RowCountChanged(object sender, EventArgs e)
	{
	}

	private void btnDeliverOrder_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				double result = 0.0;
				double.TryParse(txtClosingBalance.Text, out result);
				double result2 = 0.0;
				double.TryParse(txtNewReceipt.Text, out result2);
				if ((result > 0.0 && result != result2) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSpecialOrderRemainigBalanceValidation"));
					txtNewReceipt.Focus();
					txtNewReceipt.SelectAll();
				}
				else
				{
					if (!IsValidate(global::Utility.Utility.EnumDataMode.Disabled, btnDeliverOrder.Name))
					{
						return;
					}
					bool flag = true;
					if (result > 0.0)
					{
						bool gblnShowAfterUpdateMessages = ModUtlVariables.gblnShowAfterUpdateMessages;
						ModUtlVariables.gblnShowAfterUpdateMessages = false;
						UpdateBalance();
						ModUtlVariables.gblnShowAfterUpdateMessages = gblnShowAfterUpdateMessages;
						flag = false;
					}
					if ((!flag && !isBalanceUpdated) ? true : false)
					{
						return;
					}
					if (flag)
					{
						DialogResult dialogResult = DialogResult.Yes;
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
						if (dialogResult != DialogResult.Yes)
						{
							return;
						}
					}
					MarkSaleForOrderDelivery(mobjModel, global::Utility.Utility.EnumActions.Save);
					FillModelForBalance(Conversions.ToString(1));
					new CustomerAlterationDAL().CloseOrder(mobjModel, DeliverStatus: true);
					GetAllRecords(StrGeneralCond);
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
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[2].Value, mobjModel.RefNo, TextCompare: false))
						{
							grdAllRecords.Row = num2;
							break;
						}
						num2 = (short)unchecked(num2 + 1);
					}
					ReSetControls();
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message.ToString(), "DO NOt Update", TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				isBalanceUpdated = false;
			}
		}
	}

	public frmAlteration()
	{
		base.Resize += frmCustomerPayment_Resize;
		base.Load += frmCustomerPayment_Load;
		base.Activated += frmCustomerPayment_Activated;
		base.KeyDown += frmCustomerPayment_KeyDown;
		__ENCAddToList(this);
		isEnabledDeliverOrder = false;
		isBalanceUpdated = false;
		objdall = new SMSConfigurationDAL();
		InitializeComponent();
	}

	private void chkLayWay_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkLayWay.Checked)
			{
				isEnabledDeliverOrder = false;
			}
			else
			{
				isEnabledDeliverOrder = true;
			}
			btnDeliverOrder.Visible = isEnabledDeliverOrder;
			grpDO.Visible = btnDeliverOrder.Visible;
			if (btnDeliverOrder.Visible)
			{
				btnClose.Visible = false;
				btnDeliverOrder.Parent = btnClose.Parent;
				btnDeliverOrder.Location = btnClose.Location;
			}
			else
			{
				btnClose.Visible = true;
			}
			if (chkLayWay.Checked)
			{
				txtCancelAmount.Visible = false;
				txtRemarks.Visible = false;
				btnCancelOrder.Visible = false;
				lblAmount.Visible = false;
				lblRemarks.Visible = false;
				grpCancelOrder.Visible = false;
			}
			else
			{
				txtCancelAmount.Visible = true;
				txtRemarks.Visible = true;
				btnCancelOrder.Visible = true;
				lblAmount.Visible = true;
				lblRemarks.Visible = true;
				grpCancelOrder.Visible = true;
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

	private void UiCtrlCustomerCode1_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (!((e.KeyCode != Keys.Tab) & (e.KeyCode != Keys.Return) & (e.KeyCode != Keys.Add)) && sender is MaskedTextBox && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((MaskedTextBox)sender).Name, UiCtrlCustomerCode1.txtCustomerCode.Name, TextCompare: false) == 0 && e.KeyCode == Keys.Return)
			{
				txtProductCode.Focus();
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

	private void GroupBox10_Enter(object sender, EventArgs e)
	{
	}

	private void btnReports_ButtonClick(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnPrintCustmerSpecialOrder.Name, TextCompare: false) == 0)
			{
				btnPrint_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnReports.Tag.ToString(), btnPrint3Inch.Name, TextCompare: false) == 0)
			{
				btn3Print_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void btnPrintCustmerSpecialOrder_Click(object sender, EventArgs e)
	{
		try
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrintCustmerSpecialOrder.Name, TextCompare: false) == 0)
			{
				btnPrint_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(toolStripMenuItem.Name, btnPrint3Inch.Name, TextCompare: false) == 0)
			{
				btn3Print_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void ApplyScreenCustomization()
	{
		try
		{
			string commandText = "SELECT    tblDefScreenCustomization.ControlName  FROM     tblDefScreenCustomization INNER JOIN tblSecurityForm ON   tblDefScreenCustomization.FormID= tblSecurityForm.Form_ID   WHERE tblSecurityForm.FORM_NAME_new='" + Name + "'  AND tblDefScreenCustomization.Hidden=1";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				text = "btnPrintCustmerSpecialOrder";
			}
			btnReports.Tag = text;
			btnReports.DropDownItems[text].Visible = false;
			btnReports.Text = btnReports.DropDownItems[text].Text;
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
			System.Drawing.Size size = new System.Drawing.Size(225, 128);
			textBox.Size = size;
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

	private void btnCancelOrder_Click(object sender, EventArgs e)
	{
		CancelOrder();
	}

	private bool MarkSaleForCancelOrder(CustomerAlteration objAlteration, global::Utility.Utility.EnumActions MyAction)
	{
		try
		{
			mobjSaleModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjSaleModel;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			saleAndReturn.SaleID = 0;
			saleAndReturn.POSInvoiceNo = Conversions.ToString(0);
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleDateTime = Conversions.ToDate(Conversions.ToString(dtpClosingDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			saleAndReturn.NetTotal = Conversion.Val(txtCancelAmount.Text);
			saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			saleAndReturn.Customer.MemberName = "";
			saleAndReturn.ExternalRefID = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-" + Conversions.ToString(objAlteration.OrderAltrationID);
			saleAndReturn.ExternalRefType = Conversions.ToString(Interaction.IIf(optNewOrder.Checked, "Order", "Alteration"));
			saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
			saleAndReturn.Comments = funFilterReserveText(txtRemarks.Text);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(saleAndReturn.Comments, string.Empty, TextCompare: false) == 0)
			{
				saleAndReturn.Comments = "";
			}
			saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
			saleAndReturn.ActivityLog.ScreenTitle = "Order And Alteration";
			saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			DataTable dataTable = (DataTable)grdDetailEntry.DataSource;
			dataTable.AcceptChanges();
			int num4 = ((!optNewOrder.Checked) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[13])) && ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[13], 0, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[13], num4, TextCompare: false)) ? true : false))
				{
					SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(Conversions.ToInteger(row[0].ToString()), Conversions.ToInteger(row[13].ToString()), Conversions.ToDouble(row[5].ToString()), Conversions.ToDouble(row[6].ToString()));
					double num5 = 0.0;
					SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
					saleAndReturnItems2.ProductBatchNo = Conversions.ToString(0.0);
					SaleAndReturnItems saleAndReturnItems3 = saleAndReturnItems2;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					DataRow dataRow2 = row;
					EnumGridDtlEntry columnIndex = EnumGridDtlEntry.Sale_Unit_Disc;
					array[0] = RuntimeHelpers.GetObjectValue(dataRow2[(int)columnIndex]);
					array[1] = global::Utility.Utility.gintAmountRound;
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
					if (array3[0])
					{
						dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array3[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
					}
					saleAndReturnItems3.ProductUnitDiscount = Conversions.ToDouble(value);
					saleAndReturnItems2.ProductDiscountID = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", row[14]));
					saleAndReturnItems2.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(Conversions.ToInteger(row[13])), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2 = null;
					num += Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[5])) * (Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[6])) - saleAndReturnItems.ProductUnitDiscount);
				}
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNewReceipt.Text, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNewReceipt.Text, string.Empty, TextCompare: false) == 0))
			{
				txtNewReceipt.Text = Conversions.ToString(0.0);
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtClosingAdvance.Text, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtClosingAdvance.Text, string.Empty, TextCompare: false) == 0))
			{
				txtClosingAdvance.Text = Conversions.ToString(0.0);
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtClosingTotal.Text, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtClosingTotal.Text, string.Empty, TextCompare: false) == 0))
			{
				txtClosingTotal.Text = Conversions.ToString(0.0);
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCancelAmount.Text, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCancelAmount.Text, string.Empty, TextCompare: false) == 0))
			{
				txtCancelAmount.Text = Conversions.ToString(0.0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSpecialOrderDelivery").ToString(), "False", TextCompare: false) == 0)
			{
				num2 = num + Convert.ToDouble(txtCancelAmount.Text);
			}
			else
			{
				Remaining_Balance = Convert.ToDouble(txtClosingTotal.Text) - Convert.ToDouble(txtClosingAdvance.Text);
				if (Remaining_Balance == Convert.ToDouble(txtNewReceipt.Text))
				{
					num2 = Convert.ToDouble(txtClosingTotal.Text) + Convert.ToDouble(txtCancelAmount.Text);
					num2 = (Convert.ToDouble(txtClosingAdvance.Text) - (num2 - Remaining_Balance)) * -1.0;
				}
			}
			if (num2 != 0.0)
			{
				if (num2 > 0.0)
				{
					SaleAndReturnItems saleAndReturnItems4 = new SaleAndReturnItems(0, num4, 1.0, num2);
					double num6 = 0.0;
					SaleAndReturnItems saleAndReturnItems5 = saleAndReturnItems4;
					saleAndReturnItems5.ProductBatchNo = Conversions.ToString(0.0);
					saleAndReturnItems5.ProductUnitDiscount = 0.0;
					saleAndReturnItems5.ProductDiscountID = 0.0;
					saleAndReturnItems5 = null;
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems4);
				}
				else if (num2 < 0.0)
				{
					SaleAndReturnItems saleAndReturnItems6 = new SaleAndReturnItems(0, num4, -1.0, -1.0 * num2);
					double num7 = 0.0;
					SaleAndReturnItems saleAndReturnItems7 = saleAndReturnItems6;
					saleAndReturnItems7.ProductBatchNo = Conversions.ToString(0.0);
					num7 = 0.0;
					saleAndReturnItems7.ProductUnitDiscount = 0.0;
					saleAndReturnItems7.ProductDiscountID = 0.0;
					saleAndReturnItems7.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(num4), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems7 = null;
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems6);
				}
			}
			saleAndReturn.Customer.MemberID = UiCtrlCustomerCode1.CustomerID;
			saleAndReturn.CustomerShopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
			saleAndReturn = null;
			string strMsgIfPhyAuditExists = "";
			if (new SaleAndReturnDAL().Add(mobjSaleModel, MyAction, ref strMsgIfPhyAuditExists))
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

	private void FillModelForLineItems()
	{
		try
		{
			mobjSaleModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjSaleModel;
			intPKID = Conversions.ToInteger(grdAllRecords.GetValue(0).ToString());
			intSaleID = GetSaleID(intPKID, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleID = intSaleID;
			DataTable dataTable = (DataTable)grdDetailEntry.DataSource;
			dataTable.AcceptChanges();
			int num = default(int);
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[13])) && ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[13], 0, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[13], num, TextCompare: false)) ? true : false))
				{
					SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(Conversions.ToInteger(row[0].ToString()), Conversions.ToInteger(row[13].ToString()), Conversions.ToDouble(row[5].ToString()), Conversions.ToDouble(row[6].ToString()));
					double num2 = 0.0;
					SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
					saleAndReturnItems2.ProductBatchNo = Conversions.ToString(0.0);
					SaleAndReturnItems saleAndReturnItems3 = saleAndReturnItems2;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					DataRow dataRow2 = row;
					EnumGridDtlEntry columnIndex = EnumGridDtlEntry.Sale_Unit_Disc;
					array[0] = RuntimeHelpers.GetObjectValue(dataRow2[(int)columnIndex]);
					array[1] = global::Utility.Utility.gintAmountRound;
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
					if (array3[0])
					{
						dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array3[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
					}
					saleAndReturnItems3.ProductUnitDiscount = Conversions.ToDouble(value);
					saleAndReturnItems2.ProductDiscountID = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", row[14]));
					saleAndReturnItems2.AvgCost = Math.Round(ProductDAL.GetAverageCostByProductItem(Conversions.ToInteger(row[13])), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2 = null;
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
				}
			}
			saleAndReturn = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool CancelOrder()
	{
		CommonDAL commonDAL = new CommonDAL();
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCancelAmount.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrAmountReq"));
					txtCancelAmount.Focus();
				}
				else if ((Conversions.ToDouble(txtCancelAmount.Text) >= 0.0) | (Conversions.ToDouble(txtCancelAmount.Text) <= 0.0))
				{
					if (optClosingCreditCard.Checked && ddlClosingPayMode.SelectedIndex == 0)
					{
						ddlClosingPayMode.Focus();
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMustSelectCC"));
					}
					else
					{
						DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
						serverDateTime = Conversions.ToDate(Strings.Format(serverDateTime, "dd/MMM/yyyy hh:mm:ss tt"));
						if (commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ModUtlVariables.gObjUserInfo.POSCode, serverDateTime))
						{
						}
						FillModelForCancelOrder();
						DialogResult dialogResult = DialogResult.Yes;
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
						}
						if (dialogResult == DialogResult.Yes)
						{
							if (new CustomerAlterationDAL().CancelOrder(ref mobjModel))
							{
								FillModelForBalance(Conversions.ToString(1));
								new CustomerAlterationDAL().CloseOrder(mobjModel, DeliverStatus: true);
								if (!((global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "0", TextCompare: false) == 0) | ((global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID") == null) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID"), "0", TextCompare: false) == 0))) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID"), "", TextCompare: false) != 0)
								{
									int num = ((!optNewOrder.Checked) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Alteration_SKUID")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Customer_Order_SKUID")));
									if (!Information.IsDBNull(num) && num != 0)
									{
										MarkSaleForCancelOrder(mobjModel, global::Utility.Utility.EnumActions.Save);
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSpecialOrderDelivery").ToString(), "False", TextCompare: false) == 0)
										{
											FillModelForLineItems();
											if (!new SaleAndReturnDAL().CancelOrderImpactOnLineItems(mobjSaleModel))
											{
											}
										}
									}
								}
							}
							GetAllRecords(StrGeneralCond);
							short num2 = (short)(grdAllRecords.RowCount - 1);
							short num3 = 0;
							while (true)
							{
								short num4 = num3;
								short num5 = num2;
								if (num4 > num5)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num3).Cells[2].Value, mobjModel.RefNo, TextCompare: false))
								{
									grdAllRecords.Row = num3;
									break;
								}
								num3 = (short)unchecked(num3 + 1);
							}
							ReSetControls();
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (ex2.Message.Contains("Conversion from string"))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrdigits"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				isBalanceUpdated = false;
			}
			bool result = default(bool);
			return result;
		}
	}

	private void txtCancelAmount_TextChanged(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtNewReceipt_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "0", TextCompare: false) == 0)) & (txtNewReceipt.Text.Length == 0))
		{
			txtNewReceipt.Text = "0.";
			e.Handled = true;
			txtNewReceipt.Select(txtNewReceipt.Text.Length, 0);
		}
		else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & !txtNewReceipt.Text.Contains("."))
		{
			e.Handled = false;
		}
		else if (!char.IsDigit(e.KeyChar) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) != 0) & !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void btnDetailsUpdate_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				ModUtlGlobalFunctions.ShowInformationMessage("You can only update Technical and Custom details");
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				FillModelForTechnicalDetails();
				if (new CustomerAlterationDAL().UpdateOnClosing(mobjModel))
				{
					GetAllRecords(StrGeneralCond);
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
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.OrderAltrationID, TextCompare: false))
						{
							grdAllRecords.Row = num2;
							break;
						}
						num2 = (short)unchecked(num2 + 1);
					}
				}
				if (ModUtlVariables.gblnShowAfterUpdateMessages)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}
}
