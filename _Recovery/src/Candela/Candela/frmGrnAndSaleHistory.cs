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
public class frmGrnAndSaleHistory : Form, IGeneral
{
	private enum EnumGridMasterSaleAndReturn
	{
		sale_id,
		invoice_no,
		sale_date,
		Action,
		Action_date
	}

	private enum EnumGridGRNAllRecords
	{
		id,
		invoice_id,
		invoiceNO,
		Invoice_date,
		Qty,
		InvoiceAmount,
		Bill_no,
		Bill_date,
		BatchNO,
		PO_id,
		Supplier,
		Due_date,
		Payment_mode,
		GRN_comment,
		LoadingExp,
		FreighExp,
		OtherExp,
		Adjustment_amount,
		Sales_tax,
		Supplier_id,
		Action,
		Action_date,
		Shop_id,
		PO,
		Shop_name
	}

	private enum EnumGridGRNDetailrecords
	{
		id,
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
		GrossRate,
		DiscPercent,
		Disc_Amt,
		STPercent,
		ST_Amt,
		N_Rate,
		Total_OtherExpance_PU,
		Net_Cost_PU,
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
		Comments,
		Delete,
		FOC_Qty,
		Product_Cost_Type,
		Tax_At_Retail_Price,
		Count
	}

	private enum EnumGridDetailSaleAndReturn
	{
		sale_id,
		Product_name,
		Qty,
		Action,
		Action_date,
		Shop_name
	}

	public enum EnumSaleTransactionType
	{
		Cash = 1,
		CreditCard,
		Credit,
		Mixed
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabGRNAndSaleHistory")]
	private TabControl _TabGRNAndSaleHistory;

	[AccessedThroughProperty("TabpgGRN")]
	private TabPage _TabpgGRN;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("btnSearchGRN")]
	private Button _btnSearchGRN;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("cmbActionGRn")]
	private ComboBox _cmbActionGRn;

	[AccessedThroughProperty("lblAction")]
	private Label _lblAction;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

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

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("rdbBoth")]
	private RadioButton _rdbBoth;

	[AccessedThroughProperty("optCredit")]
	private RadioButton _optCredit;

	[AccessedThroughProperty("optCash")]
	private RadioButton _optCash;

	[AccessedThroughProperty("txtInvNo")]
	private TextBox _txtInvNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("txtBatchFrom")]
	private TextBox _txtBatchFrom;

	[AccessedThroughProperty("txtBatchTo")]
	private TextBox _txtBatchTo;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("dtpInvTo")]
	private DateTimePicker _dtpInvTo;

	[AccessedThroughProperty("dtpInvFrom")]
	private DateTimePicker _dtpInvFrom;

	[AccessedThroughProperty("lblSupplierRecords")]
	private Label _lblSupplierRecords;

	[AccessedThroughProperty("cboSupplierGRN")]
	private ComboBox _cboSupplierGRN;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("rdoCredit")]
	private RadioButton _rdoCredit;

	[AccessedThroughProperty("rdoCash")]
	private RadioButton _rdoCash;

	[AccessedThroughProperty("dtpDueDate")]
	private DateTimePicker _dtpDueDate;

	[AccessedThroughProperty("dtpBillDate")]
	private DateTimePicker _dtpBillDate;

	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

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

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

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

	[AccessedThroughProperty("txtOtherExpense")]
	private TextBox _txtOtherExpense;

	[AccessedThroughProperty("txtInvoiceNo")]
	private TextBox _txtInvoiceNo;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lblIssueDate")]
	private Label _lblIssueDate;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("chkDiscount")]
	private CheckBox _chkDiscount;

	[AccessedThroughProperty("chkFOC")]
	private CheckBox _chkFOC;

	[AccessedThroughProperty("chkConversionDetail")]
	private CheckBox _chkConversionDetail;

	[AccessedThroughProperty("cboShop")]
	private ComboBox _cboShop;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("grdDtlRecords")]
	private GridEX _grdDtlRecords;

	private int intPKid;

	private NameValueCollection mobjControlList;

	private bool blnEditablePrice;

	private bool blnShowProductExpiry;

	private bool blnIsEnblePurchaseAtReplicatedShop;

	internal virtual TabControl TabGRNAndSaleHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGRNAndSaleHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabGRNAndSaleHistory = value;
		}
	}

	internal virtual TabPage TabpgGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgGRN = value;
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

	internal virtual Button btnSearchGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchGRN_Click;
			if (_btnSearchGRN != null)
			{
				_btnSearchGRN.Click -= value2;
			}
			_btnSearchGRN = value;
			if (_btnSearchGRN != null)
			{
				_btnSearchGRN.Click += value2;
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
			EventHandler value2 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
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

	internal virtual ComboBox cmbActionGRn
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbActionGRn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbActionGRn = value;
		}
	}

	internal virtual Label lblAction
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAction = value;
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
			_Button1 = value;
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
			_GridEX1 = value;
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

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual TextBox txtBatchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchFrom = value;
		}
	}

	internal virtual TextBox txtBatchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchTo = value;
		}
	}

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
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

	internal virtual ComboBox cboSupplierGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplierGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplierGRN = value;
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

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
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
			_cboSupplier = value;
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
			_txtSalesTax = value;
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
			_txtFreightExpense = value;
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
			_txtSalesTaxPercent = value;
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
			_txtLoadingExpense = value;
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
			_txtAdjustmentAmount = value;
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
			_txtOtherExpense = value;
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

	internal virtual GroupBox GroupBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox15 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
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

	internal virtual ComboBox cboShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShop = value;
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
			_grdDtlRecords = value;
		}
	}

	[DebuggerNonUserCode]
	public frmGrnAndSaleHistory()
	{
		base.KeyDown += frmGrnAndSaleHistory_KeyDown;
		base.Load += frmGrnAndSaleHistory_Load;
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
		this.TabGRNAndSaleHistory = new System.Windows.Forms.TabControl();
		this.TabpgGRN = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.cboShop = new System.Windows.Forms.ComboBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.rdbBoth = new System.Windows.Forms.RadioButton();
		this.optCredit = new System.Windows.Forms.RadioButton();
		this.optCash = new System.Windows.Forms.RadioButton();
		this.txtInvNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.txtBatchFrom = new System.Windows.Forms.TextBox();
		this.txtBatchTo = new System.Windows.Forms.TextBox();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.dtpInvTo = new System.Windows.Forms.DateTimePicker();
		this.dtpInvFrom = new System.Windows.Forms.DateTimePicker();
		this.lblSupplierRecords = new System.Windows.Forms.Label();
		this.cboSupplierGRN = new System.Windows.Forms.ComboBox();
		this.cmbActionGRn = new System.Windows.Forms.ComboBox();
		this.lblAction = new System.Windows.Forms.Label();
		this.btnSearchGRN = new System.Windows.Forms.Button();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.chkDiscount = new System.Windows.Forms.CheckBox();
		this.chkFOC = new System.Windows.Forms.CheckBox();
		this.chkConversionDetail = new System.Windows.Forms.CheckBox();
		this.rdoCredit = new System.Windows.Forms.RadioButton();
		this.rdoCash = new System.Windows.Forms.RadioButton();
		this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
		this.dtpBillDate = new System.Windows.Forms.DateTimePicker();
		this.dtpDate = new System.Windows.Forms.DateTimePicker();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtTotalAmount = new System.Windows.Forms.TextBox();
		this.txtSalesTax = new System.Windows.Forms.TextBox();
		this.txtFreightExpense = new System.Windows.Forms.TextBox();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.txtSalesTaxPercent = new System.Windows.Forms.TextBox();
		this.txtLoadingExpense = new System.Windows.Forms.TextBox();
		this.txtAdjustmentAmount = new System.Windows.Forms.TextBox();
		this.txtInvoiceAmount = new System.Windows.Forms.TextBox();
		this.txtOtherExpense = new System.Windows.Forms.TextBox();
		this.txtInvoiceNo = new System.Windows.Forms.TextBox();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblIssueDate = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Button1 = new System.Windows.Forms.Button();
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
		this.TabGRNAndSaleHistory.SuspendLayout();
		this.TabpgGRN.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPage1.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.GroupBox13.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.grpBoxPrice.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		this.grpProductCode.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabGRNAndSaleHistory.Controls.Add(this.TabpgGRN);
		this.TabGRNAndSaleHistory.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabGRNAndSaleHistory = this.TabGRNAndSaleHistory;
		System.Drawing.Point location = new System.Drawing.Point(0, -1);
		tabGRNAndSaleHistory.Location = location;
		System.Windows.Forms.TabControl tabGRNAndSaleHistory2 = this.TabGRNAndSaleHistory;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabGRNAndSaleHistory2.Margin = margin;
		this.TabGRNAndSaleHistory.Name = "TabGRNAndSaleHistory";
		System.Windows.Forms.TabControl tabGRNAndSaleHistory3 = this.TabGRNAndSaleHistory;
		location = new System.Drawing.Point(0, 0);
		tabGRNAndSaleHistory3.Padding = location;
		this.TabGRNAndSaleHistory.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGRNAndSaleHistory4 = this.TabGRNAndSaleHistory;
		System.Drawing.Size size = new System.Drawing.Size(1028, 550);
		tabGRNAndSaleHistory4.Size = size;
		this.TabGRNAndSaleHistory.TabIndex = 1;
		this.TabpgGRN.Controls.Add(this.GroupBox6);
		this.TabpgGRN.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgGRN = this.TabpgGRN;
		location = new System.Drawing.Point(4, 22);
		tabpgGRN.Location = location;
		this.TabpgGRN.Name = "TabpgGRN";
		System.Windows.Forms.TabPage tabpgGRN2 = this.TabpgGRN;
		margin = new System.Windows.Forms.Padding(3);
		tabpgGRN2.Padding = margin;
		System.Windows.Forms.TabPage tabpgGRN3 = this.TabpgGRN;
		size = new System.Drawing.Size(1020, 524);
		tabpgGRN3.Size = size;
		this.TabpgGRN.TabIndex = 1;
		this.TabpgGRN.Text = "Records History";
		this.TabpgGRN.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.cboShop);
		this.GroupBox6.Controls.Add(this.Label15);
		this.GroupBox6.Controls.Add(this.GroupBox4);
		this.GroupBox6.Controls.Add(this.txtInvNo);
		this.GroupBox6.Controls.Add(this.Label1);
		this.GroupBox6.Controls.Add(this.GroupBox11);
		this.GroupBox6.Controls.Add(this.GroupBox12);
		this.GroupBox6.Controls.Add(this.lblSupplierRecords);
		this.GroupBox6.Controls.Add(this.cboSupplierGRN);
		this.GroupBox6.Controls.Add(this.cmbActionGRn);
		this.GroupBox6.Controls.Add(this.lblAction);
		this.GroupBox6.Controls.Add(this.btnSearchGRN);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(8, 6);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 106);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		this.cboShop.FormattingEnabled = true;
		this.cboShop.Items.AddRange(new object[4] { "---Select---", "Insert", "Update", "Delete" });
		System.Windows.Forms.ComboBox comboBox = this.cboShop;
		location = new System.Drawing.Point(58, 67);
		comboBox.Location = location;
		this.cboShop.Name = "cboShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cboShop;
		size = new System.Drawing.Size(90, 21);
		comboBox2.Size = size;
		this.cboShop.TabIndex = 47;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label = this.Label15;
		location = new System.Drawing.Point(9, 70);
		label.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label2 = this.Label15;
		size = new System.Drawing.Size(32, 13);
		label2.Size = size;
		this.Label15.TabIndex = 46;
		this.Label15.Text = "Shop";
		this.GroupBox4.Controls.Add(this.rdbBoth);
		this.GroupBox4.Controls.Add(this.optCredit);
		this.GroupBox4.Controls.Add(this.optCash);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(757, 13);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(173, 44);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 44;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Mode of Payment";
		this.rdbBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbBoth;
		location = new System.Drawing.Point(117, 17);
		radioButton.Location = location;
		this.rdbBoth.Name = "rdbBoth";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbBoth;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.rdbBoth.TabIndex = 39;
		this.rdbBoth.Text = "Both";
		this.rdbBoth.UseVisualStyleBackColor = true;
		this.optCredit.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optCredit;
		location = new System.Drawing.Point(64, 18);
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
		location = new System.Drawing.Point(6, 19);
		radioButton5.Location = location;
		this.optCash.Name = "optCash";
		System.Windows.Forms.RadioButton radioButton6 = this.optCash;
		size = new System.Drawing.Size(49, 17);
		radioButton6.Size = size;
		this.optCash.TabIndex = 37;
		this.optCash.TabStop = true;
		this.optCash.Text = "Cash";
		this.optCash.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtInvNo;
		location = new System.Drawing.Point(675, 30);
		textBox.Location = location;
		this.txtInvNo.Name = "txtInvNo";
		System.Windows.Forms.TextBox textBox2 = this.txtInvNo;
		size = new System.Drawing.Size(78, 20);
		textBox2.Size = size;
		this.txtInvNo.TabIndex = 40;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(675, 15);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(59, 13);
		label4.Size = size;
		this.Label1.TabIndex = 45;
		this.Label1.Text = "Invoice No";
		this.GroupBox11.Controls.Add(this.txtBatchFrom);
		this.GroupBox11.Controls.Add(this.txtBatchTo);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox11;
		location = new System.Drawing.Point(490, 9);
		groupBox5.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox11;
		size = new System.Drawing.Size(179, 48);
		groupBox6.Size = size;
		this.GroupBox11.TabIndex = 43;
		this.GroupBox11.TabStop = false;
		this.GroupBox11.Text = "Batch Range";
		System.Windows.Forms.TextBox textBox3 = this.txtBatchFrom;
		location = new System.Drawing.Point(8, 22);
		textBox3.Location = location;
		this.txtBatchFrom.MaxLength = 0;
		this.txtBatchFrom.Name = "txtBatchFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtBatchFrom;
		size = new System.Drawing.Size(78, 20);
		textBox4.Size = size;
		this.txtBatchFrom.TabIndex = 37;
		this.txtBatchFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox5 = this.txtBatchTo;
		location = new System.Drawing.Point(92, 22);
		textBox5.Location = location;
		this.txtBatchTo.MaxLength = 0;
		this.txtBatchTo.Name = "txtBatchTo";
		System.Windows.Forms.TextBox textBox6 = this.txtBatchTo;
		size = new System.Drawing.Size(78, 20);
		textBox6.Size = size;
		this.txtBatchTo.TabIndex = 38;
		this.txtBatchTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox12.Controls.Add(this.dtpInvTo);
		this.GroupBox12.Controls.Add(this.dtpInvFrom);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox12;
		location = new System.Drawing.Point(252, 9);
		groupBox7.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox12;
		size = new System.Drawing.Size(228, 48);
		groupBox8.Size = size;
		this.GroupBox12.TabIndex = 42;
		this.GroupBox12.TabStop = false;
		this.GroupBox12.Text = "Date Range";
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
		this.lblSupplierRecords.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblSupplierRecords;
		location = new System.Drawing.Point(7, 16);
		label5.Location = location;
		this.lblSupplierRecords.Name = "lblSupplierRecords";
		System.Windows.Forms.Label label6 = this.lblSupplierRecords;
		size = new System.Drawing.Size(45, 13);
		label6.Size = size;
		this.lblSupplierRecords.TabIndex = 41;
		this.lblSupplierRecords.Text = "Supplier";
		this.cboSupplierGRN.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierGRN.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierGRN.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboSupplierGRN;
		location = new System.Drawing.Point(58, 13);
		comboBox3.Location = location;
		this.cboSupplierGRN.Name = "cboSupplierGRN";
		System.Windows.Forms.ComboBox comboBox4 = this.cboSupplierGRN;
		size = new System.Drawing.Size(188, 21);
		comboBox4.Size = size;
		this.cboSupplierGRN.TabIndex = 39;
		this.cmbActionGRn.FormattingEnabled = true;
		this.cmbActionGRn.Items.AddRange(new object[3] { "---Select---", "Update", "Delete" });
		System.Windows.Forms.ComboBox comboBox5 = this.cmbActionGRn;
		location = new System.Drawing.Point(58, 40);
		comboBox5.Location = location;
		this.cmbActionGRn.Name = "cmbActionGRn";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbActionGRn;
		size = new System.Drawing.Size(90, 21);
		comboBox6.Size = size;
		this.cmbActionGRn.TabIndex = 38;
		this.lblAction.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblAction;
		location = new System.Drawing.Point(9, 43);
		label7.Location = location;
		this.lblAction.Name = "lblAction";
		System.Windows.Forms.Label label8 = this.lblAction;
		size = new System.Drawing.Size(37, 13);
		label8.Size = size;
		this.lblAction.TabIndex = 37;
		this.lblAction.Text = "Action";
		System.Windows.Forms.Button button = this.btnSearchGRN;
		location = new System.Drawing.Point(933, 17);
		button.Location = location;
		this.btnSearchGRN.Name = "btnSearchGRN";
		System.Windows.Forms.Button button2 = this.btnSearchGRN;
		size = new System.Drawing.Size(67, 46);
		button2.Size = size;
		this.btnSearchGRN.TabIndex = 9;
		this.btnSearchGRN.Text = "Search";
		this.btnSearchGRN.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox7;
		location = new System.Drawing.Point(8, 118);
		groupBox9.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox7;
		size = new System.Drawing.Size(1006, 391);
		groupBox10.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1001, 345);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(997, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.TabPage1.Controls.Add(this.GroupBox15);
		this.TabPage1.Controls.Add(this.GroupBox13);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 524);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 2;
		this.TabPage1.Text = "GRN History";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox15.Controls.Add(this.grdDtlRecords);
		this.GroupBox15.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox15.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox15;
		location = new System.Drawing.Point(5, 240);
		groupBox11.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox15;
		size = new System.Drawing.Size(1005, 278);
		groupBox12.Size = size;
		this.GroupBox15.TabIndex = 10;
		this.GroupBox15.TabStop = false;
		this.grdDtlRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdDtlRecords;
		location = new System.Drawing.Point(1, 50);
		gridEX3.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDtlRecords;
		size = new System.Drawing.Size(1001, 222);
		gridEX4.Size = size;
		this.grdDtlRecords.TabIndex = 7;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.grdDtlRecords;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(993, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar4.TabIndex = 6;
		this.UiCtrlGridBar4.TabStop = false;
		this.GroupBox13.Controls.Add(this.chkProductDetail);
		this.GroupBox13.Controls.Add(this.chkDiscount);
		this.GroupBox13.Controls.Add(this.chkFOC);
		this.GroupBox13.Controls.Add(this.chkConversionDetail);
		this.GroupBox13.Controls.Add(this.rdoCredit);
		this.GroupBox13.Controls.Add(this.rdoCash);
		this.GroupBox13.Controls.Add(this.dtpDueDate);
		this.GroupBox13.Controls.Add(this.dtpBillDate);
		this.GroupBox13.Controls.Add(this.dtpDate);
		this.GroupBox13.Controls.Add(this.cboSupplier);
		this.GroupBox13.Controls.Add(this.Label6);
		this.GroupBox13.Controls.Add(this.Label5);
		this.GroupBox13.Controls.Add(this.Label4);
		this.GroupBox13.Controls.Add(this.Label11);
		this.GroupBox13.Controls.Add(this.Label10);
		this.GroupBox13.Controls.Add(this.Label9);
		this.GroupBox13.Controls.Add(this.Label8);
		this.GroupBox13.Controls.Add(this.Label7);
		this.GroupBox13.Controls.Add(this.Label3);
		this.GroupBox13.Controls.Add(this.lblSupplier);
		this.GroupBox13.Controls.Add(this.Label14);
		this.GroupBox13.Controls.Add(this.Label13);
		this.GroupBox13.Controls.Add(this.Label12);
		this.GroupBox13.Controls.Add(this.lblAddress);
		this.GroupBox13.Controls.Add(this.txtComments);
		this.GroupBox13.Controls.Add(this.txtTotalAmount);
		this.GroupBox13.Controls.Add(this.txtSalesTax);
		this.GroupBox13.Controls.Add(this.txtFreightExpense);
		this.GroupBox13.Controls.Add(this.txtBillNo);
		this.GroupBox13.Controls.Add(this.txtSalesTaxPercent);
		this.GroupBox13.Controls.Add(this.txtLoadingExpense);
		this.GroupBox13.Controls.Add(this.txtAdjustmentAmount);
		this.GroupBox13.Controls.Add(this.txtInvoiceAmount);
		this.GroupBox13.Controls.Add(this.txtOtherExpense);
		this.GroupBox13.Controls.Add(this.txtInvoiceNo);
		this.GroupBox13.Controls.Add(this.txtBatchNo);
		this.GroupBox13.Controls.Add(this.Label2);
		this.GroupBox13.Controls.Add(this.lblIssueDate);
		this.GroupBox13.Controls.Add(this.lblRefNo);
		this.GroupBox13.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox13;
		location = new System.Drawing.Point(3, 6);
		groupBox13.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox13;
		size = new System.Drawing.Size(1004, 234);
		groupBox14.Size = size;
		this.GroupBox13.TabIndex = 1;
		this.GroupBox13.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkProductDetail;
		location = new System.Drawing.Point(539, 177);
		checkBox.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductDetail;
		size = new System.Drawing.Size(187, 18);
		checkBox2.Size = size;
		this.chkProductDetail.TabIndex = 20;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDiscount;
		location = new System.Drawing.Point(745, 177);
		checkBox3.Location = location;
		this.chkDiscount.Name = "chkDiscount";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDiscount;
		size = new System.Drawing.Size(226, 17);
		checkBox4.Size = size;
		this.chkDiscount.TabIndex = 23;
		this.chkDiscount.Text = "Show Discount and Sales Tax Detail";
		this.chkDiscount.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkFOC;
		location = new System.Drawing.Point(539, 201);
		checkBox5.Location = location;
		this.chkFOC.Name = "chkFOC";
		System.Windows.Forms.CheckBox checkBox6 = this.chkFOC;
		size = new System.Drawing.Size(176, 17);
		checkBox6.Size = size;
		this.chkFOC.TabIndex = 22;
		this.chkFOC.Text = "Show FOC Column";
		this.chkFOC.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkConversionDetail;
		location = new System.Drawing.Point(745, 200);
		checkBox7.Location = location;
		this.chkConversionDetail.Name = "chkConversionDetail";
		System.Windows.Forms.CheckBox checkBox8 = this.chkConversionDetail;
		size = new System.Drawing.Size(226, 17);
		checkBox8.Size = size;
		this.chkConversionDetail.TabIndex = 24;
		this.chkConversionDetail.Text = "Show Conversion Detail";
		this.chkConversionDetail.UseVisualStyleBackColor = true;
		this.rdoCredit.AutoSize = true;
		this.rdoCredit.Enabled = false;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoCredit;
		location = new System.Drawing.Point(426, 47);
		radioButton7.Location = location;
		this.rdoCredit.Name = "rdoCredit";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoCredit;
		size = new System.Drawing.Size(52, 17);
		radioButton8.Size = size;
		this.rdoCredit.TabIndex = 7;
		this.rdoCredit.Text = "Credit";
		this.rdoCredit.UseVisualStyleBackColor = true;
		this.rdoCash.AutoSize = true;
		this.rdoCash.Checked = true;
		this.rdoCash.Cursor = System.Windows.Forms.Cursors.Default;
		this.rdoCash.Enabled = false;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoCash;
		location = new System.Drawing.Point(337, 46);
		radioButton9.Location = location;
		this.rdoCash.Name = "rdoCash";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoCash;
		size = new System.Drawing.Size(49, 17);
		radioButton10.Size = size;
		this.rdoCash.TabIndex = 6;
		this.rdoCash.TabStop = true;
		this.rdoCash.Text = "Cash";
		this.rdoCash.UseVisualStyleBackColor = true;
		this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpDueDate;
		location = new System.Drawing.Point(333, 17);
		dateTimePicker5.Location = location;
		this.dtpDueDate.Name = "dtpDueDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpDueDate;
		size = new System.Drawing.Size(146, 20);
		dateTimePicker6.Size = size;
		this.dtpDueDate.TabIndex = 5;
		this.dtpBillDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpBillDate;
		location = new System.Drawing.Point(66, 122);
		dateTimePicker7.Location = location;
		this.dtpBillDate.Name = "dtpBillDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpBillDate;
		size = new System.Drawing.Size(156, 20);
		dateTimePicker8.Size = size;
		this.dtpBillDate.TabIndex = 4;
		this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpDate;
		location = new System.Drawing.Point(66, 71);
		dateTimePicker9.Location = location;
		this.dtpDate.Name = "dtpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpDate;
		size = new System.Drawing.Size(156, 20);
		dateTimePicker10.Size = size;
		this.dtpDate.TabIndex = 2;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboSupplier;
		location = new System.Drawing.Point(66, 18);
		comboBox7.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox8 = this.cboSupplier;
		size = new System.Drawing.Size(156, 21);
		comboBox8.Size = size;
		this.cboSupplier.TabIndex = 0;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(484, 102);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(93, 13);
		label10.Size = size;
		this.Label6.TabIndex = 19;
		this.Label6.Text = "Freight Expense";
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(484, 75);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(92, 13);
		label12.Size = size;
		this.Label5.TabIndex = 19;
		this.Label5.Text = "Loading Expense";
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(484, 49);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(91, 13);
		label14.Size = size;
		this.Label4.TabIndex = 19;
		this.Label4.Text = "Invoice Amount";
		System.Windows.Forms.Label label15 = this.Label11;
		location = new System.Drawing.Point(739, 130);
		label15.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label16 = this.Label11;
		size = new System.Drawing.Size(83, 20);
		label16.Size = size;
		this.Label11.TabIndex = 19;
		this.Label11.Text = "Total Amount";
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(738, 102);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(84, 14);
		label18.Size = size;
		this.Label10.TabIndex = 19;
		this.Label10.Text = "Sales Tax";
		System.Windows.Forms.Label label19 = this.Label9;
		location = new System.Drawing.Point(738, 75);
		label19.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label20 = this.Label9;
		size = new System.Drawing.Size(87, 13);
		label20.Size = size;
		this.Label9.TabIndex = 19;
		this.Label9.Text = "Sales Tax(%)";
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(736, 49);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(89, 13);
		label22.Size = size;
		this.Label8.TabIndex = 19;
		this.Label8.Text = "Adj Amount";
		System.Windows.Forms.Label label23 = this.Label7;
		location = new System.Drawing.Point(736, 22);
		label23.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label24 = this.Label7;
		size = new System.Drawing.Size(89, 13);
		label24.Size = size;
		this.Label7.TabIndex = 19;
		this.Label7.Text = "Other Expense";
		System.Windows.Forms.Label label25 = this.Label3;
		location = new System.Drawing.Point(484, 22);
		label25.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label26 = this.Label3;
		size = new System.Drawing.Size(90, 13);
		label26.Size = size;
		this.Label3.TabIndex = 19;
		this.Label3.Text = "Invoice No";
		System.Windows.Forms.Label label27 = this.lblSupplier;
		location = new System.Drawing.Point(5, 21);
		label27.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label28 = this.lblSupplier;
		size = new System.Drawing.Size(51, 13);
		label28.Size = size;
		this.lblSupplier.TabIndex = 19;
		this.lblSupplier.Text = "Supplier";
		System.Windows.Forms.Label label29 = this.Label14;
		location = new System.Drawing.Point(5, 125);
		label29.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label30 = this.Label14;
		size = new System.Drawing.Size(64, 13);
		label30.Size = size;
		this.Label14.TabIndex = 18;
		this.Label14.Text = "Bill Date";
		System.Windows.Forms.Label label31 = this.Label13;
		location = new System.Drawing.Point(249, 21);
		label31.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label32 = this.Label13;
		size = new System.Drawing.Size(80, 13);
		label32.Size = size;
		this.Label13.TabIndex = 18;
		this.Label13.Text = "Due Date";
		System.Windows.Forms.Label label33 = this.Label12;
		location = new System.Drawing.Point(5, 99);
		label33.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label34 = this.Label12;
		size = new System.Drawing.Size(57, 13);
		label34.Size = size;
		this.Label12.TabIndex = 18;
		this.Label12.Text = "Bill No";
		System.Windows.Forms.Label label35 = this.lblAddress;
		location = new System.Drawing.Point(249, 72);
		label35.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label36 = this.lblAddress;
		size = new System.Drawing.Size(80, 16);
		label36.Size = size;
		this.lblAddress.TabIndex = 18;
		this.lblAddress.Text = "Comments";
		System.Windows.Forms.TextBox textBox7 = this.txtComments;
		location = new System.Drawing.Point(333, 72);
		textBox7.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		this.txtComments.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtComments;
		size = new System.Drawing.Size(146, 70);
		textBox8.Size = size;
		this.txtComments.TabIndex = 8;
		System.Windows.Forms.TextBox textBox9 = this.txtTotalAmount;
		location = new System.Drawing.Point(825, 125);
		textBox9.Location = location;
		this.txtTotalAmount.MaxLength = 50;
		this.txtTotalAmount.Name = "txtTotalAmount";
		this.txtTotalAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtTotalAmount;
		size = new System.Drawing.Size(146, 20);
		textBox10.Size = size;
		this.txtTotalAmount.TabIndex = 17;
		this.txtTotalAmount.Tag = "ReadOnly";
		this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox11 = this.txtSalesTax;
		location = new System.Drawing.Point(825, 99);
		textBox11.Location = location;
		this.txtSalesTax.MaxLength = 50;
		this.txtSalesTax.Name = "txtSalesTax";
		this.txtSalesTax.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtSalesTax;
		size = new System.Drawing.Size(146, 20);
		textBox12.Size = size;
		this.txtSalesTax.TabIndex = 18;
		this.txtSalesTax.Tag = "ReadOnly";
		this.txtSalesTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox13 = this.txtFreightExpense;
		location = new System.Drawing.Point(580, 98);
		textBox13.Location = location;
		this.txtFreightExpense.MaxLength = 50;
		this.txtFreightExpense.Name = "txtFreightExpense";
		this.txtFreightExpense.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtFreightExpense;
		size = new System.Drawing.Size(146, 20);
		textBox14.Size = size;
		this.txtFreightExpense.TabIndex = 12;
		this.txtFreightExpense.Tag = "";
		this.txtFreightExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox15 = this.txtBillNo;
		location = new System.Drawing.Point(66, 96);
		textBox15.Location = location;
		this.txtBillNo.MaxLength = 25;
		this.txtBillNo.Name = "txtBillNo";
		this.txtBillNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.txtBillNo;
		size = new System.Drawing.Size(156, 20);
		textBox16.Size = size;
		this.txtBillNo.TabIndex = 3;
		this.txtBillNo.Tag = "";
		System.Windows.Forms.TextBox textBox17 = this.txtSalesTaxPercent;
		location = new System.Drawing.Point(825, 72);
		textBox17.Location = location;
		this.txtSalesTaxPercent.MaxLength = 50;
		this.txtSalesTaxPercent.Name = "txtSalesTaxPercent";
		this.txtSalesTaxPercent.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.txtSalesTaxPercent;
		size = new System.Drawing.Size(146, 20);
		textBox18.Size = size;
		this.txtSalesTaxPercent.TabIndex = 16;
		this.txtSalesTaxPercent.Tag = "";
		this.txtSalesTaxPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox19 = this.txtLoadingExpense;
		location = new System.Drawing.Point(580, 72);
		textBox19.Location = location;
		this.txtLoadingExpense.MaxLength = 50;
		this.txtLoadingExpense.Name = "txtLoadingExpense";
		this.txtLoadingExpense.ReadOnly = true;
		System.Windows.Forms.TextBox textBox20 = this.txtLoadingExpense;
		size = new System.Drawing.Size(146, 20);
		textBox20.Size = size;
		this.txtLoadingExpense.TabIndex = 11;
		this.txtLoadingExpense.Tag = "";
		this.txtLoadingExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox21 = this.txtAdjustmentAmount;
		location = new System.Drawing.Point(825, 46);
		textBox21.Location = location;
		this.txtAdjustmentAmount.MaxLength = 50;
		this.txtAdjustmentAmount.Name = "txtAdjustmentAmount";
		this.txtAdjustmentAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox22 = this.txtAdjustmentAmount;
		size = new System.Drawing.Size(146, 20);
		textBox22.Size = size;
		this.txtAdjustmentAmount.TabIndex = 14;
		this.txtAdjustmentAmount.Tag = "";
		this.txtAdjustmentAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox23 = this.txtInvoiceAmount;
		location = new System.Drawing.Point(580, 45);
		textBox23.Location = location;
		this.txtInvoiceAmount.MaxLength = 50;
		this.txtInvoiceAmount.Name = "txtInvoiceAmount";
		this.txtInvoiceAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox24 = this.txtInvoiceAmount;
		size = new System.Drawing.Size(146, 20);
		textBox24.Size = size;
		this.txtInvoiceAmount.TabIndex = 10;
		this.txtInvoiceAmount.Tag = "ReadOnly";
		this.txtInvoiceAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox25 = this.txtOtherExpense;
		location = new System.Drawing.Point(825, 19);
		textBox25.Location = location;
		this.txtOtherExpense.MaxLength = 50;
		this.txtOtherExpense.Name = "txtOtherExpense";
		this.txtOtherExpense.ReadOnly = true;
		System.Windows.Forms.TextBox textBox26 = this.txtOtherExpense;
		size = new System.Drawing.Size(146, 20);
		textBox26.Size = size;
		this.txtOtherExpense.TabIndex = 13;
		this.txtOtherExpense.Tag = "";
		this.txtOtherExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox27 = this.txtInvoiceNo;
		location = new System.Drawing.Point(580, 19);
		textBox27.Location = location;
		this.txtInvoiceNo.MaxLength = 10;
		this.txtInvoiceNo.Name = "txtInvoiceNo";
		this.txtInvoiceNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox28 = this.txtInvoiceNo;
		size = new System.Drawing.Size(146, 20);
		textBox28.Size = size;
		this.txtInvoiceNo.TabIndex = 9;
		this.txtInvoiceNo.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox29 = this.txtBatchNo;
		location = new System.Drawing.Point(66, 45);
		textBox29.Location = location;
		this.txtBatchNo.MaxLength = 50;
		this.txtBatchNo.Name = "txtBatchNo";
		this.txtBatchNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox30 = this.txtBatchNo;
		size = new System.Drawing.Size(156, 20);
		textBox30.Size = size;
		this.txtBatchNo.TabIndex = 1;
		this.txtBatchNo.Tag = "ReadOnly";
		System.Windows.Forms.Label label37 = this.Label2;
		location = new System.Drawing.Point(249, 45);
		label37.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label38 = this.Label2;
		size = new System.Drawing.Size(80, 16);
		label38.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "Payment Mode";
		System.Windows.Forms.Label label39 = this.lblIssueDate;
		location = new System.Drawing.Point(5, 73);
		label39.Location = location;
		this.lblIssueDate.Name = "lblIssueDate";
		System.Windows.Forms.Label label40 = this.lblIssueDate;
		size = new System.Drawing.Size(61, 13);
		label40.Size = size;
		this.lblIssueDate.TabIndex = 10;
		this.lblIssueDate.Text = "Date";
		System.Windows.Forms.Label label41 = this.lblRefNo;
		location = new System.Drawing.Point(5, 48);
		label41.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label42 = this.lblRefNo;
		size = new System.Drawing.Size(65, 13);
		label42.Size = size;
		this.lblRefNo.TabIndex = 10;
		this.lblRefNo.Text = "Batch No";
		this.GroupBox1.Controls.Add(this.Button1);
		this.GroupBox1.Controls.Add(this.CheckBox1);
		this.GroupBox1.Controls.Add(this.GroupBox14);
		this.GroupBox1.Controls.Add(this.grpBoxPrice);
		this.GroupBox1.Controls.Add(this.GroupBox17);
		this.GroupBox1.Controls.Add(this.grpProductCode);
		this.GroupBox1.Controls.Add(this.GroupBox18);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox1;
		location = new System.Drawing.Point(12, 6);
		groupBox15.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox1;
		size = new System.Drawing.Size(1002, 512);
		groupBox16.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(875, 17);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(91, 37);
		button4.Size = size;
		this.Button1.TabIndex = 20;
		this.Button1.TabStop = false;
		this.Button1.Tag = "";
		this.Button1.Text = "Search In&voice";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox9 = this.CheckBox1;
		location = new System.Drawing.Point(776, 22);
		checkBox9.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox10 = this.CheckBox1;
		size = new System.Drawing.Size(93, 24);
		checkBox10.Size = size;
		this.CheckBox1.TabIndex = 7;
		this.CheckBox1.Text = "All POS";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.GroupBox14.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox14.Controls.Add(this.GridEX1);
		this.GroupBox14.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox14;
		location = new System.Drawing.Point(6, 52);
		groupBox17.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox14;
		size = new System.Drawing.Size(990, 458);
		groupBox18.Size = size;
		this.GroupBox14.TabIndex = 4;
		this.GroupBox14.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(1, 10);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar1.MyGrid = null;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(983, 28);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar1.TabIndex = 2;
		this.UiCtrlGridBar1.TabStop = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.GridEX1;
		location = new System.Drawing.Point(10, 44);
		gridEX5.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.GridEX1;
		size = new System.Drawing.Size(974, 400);
		gridEX6.Size = size;
		this.GridEX1.TabIndex = 0;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grpBoxPrice.Controls.Add(this.txtTovalue);
		this.grpBoxPrice.Controls.Add(this.txtFromValue);
		this.grpBoxPrice.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.grpBoxPrice;
		location = new System.Drawing.Point(529, 11);
		groupBox19.Location = location;
		this.grpBoxPrice.Name = "grpBoxPrice";
		System.Windows.Forms.GroupBox groupBox20 = this.grpBoxPrice;
		size = new System.Drawing.Size(234, 39);
		groupBox20.Size = size;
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
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox17;
		location = new System.Drawing.Point(282, 11);
		groupBox21.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox17;
		size = new System.Drawing.Size(241, 39);
		groupBox22.Size = size;
		this.GroupBox17.TabIndex = 1;
		this.GroupBox17.TabStop = false;
		this.GroupBox17.Text = "From / To Date";
		this.dtpSearchTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpSearchTo;
		location = new System.Drawing.Point(126, 15);
		dateTimePicker11.Location = location;
		this.dtpSearchTo.Name = "dtpSearchTo";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpSearchTo;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker12.Size = size;
		this.dtpSearchTo.TabIndex = 4;
		this.dtpSearchFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpSearchFrom;
		location = new System.Drawing.Point(6, 15);
		dateTimePicker13.Location = location;
		this.dtpSearchFrom.Name = "dtpSearchFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpSearchFrom;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker14.Size = size;
		this.dtpSearchFrom.TabIndex = 3;
		this.grpProductCode.Controls.Add(this.UiCtrlProductCode1);
		this.grpProductCode.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.grpProductCode;
		location = new System.Drawing.Point(6, 11);
		groupBox23.Location = location;
		this.grpProductCode.Name = "grpProductCode";
		System.Windows.Forms.GroupBox groupBox24 = this.grpProductCode;
		size = new System.Drawing.Size(148, 39);
		groupBox24.Size = size;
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
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox18;
		location = new System.Drawing.Point(160, 11);
		groupBox25.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox18;
		size = new System.Drawing.Size(117, 39);
		groupBox26.Size = size;
		this.GroupBox18.TabIndex = 0;
		this.GroupBox18.TabStop = false;
		this.GroupBox18.Text = "Sale ID";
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
		location = new System.Drawing.Point(4, 552);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 2;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 3);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 58;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 3);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 59;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 3);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 56;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 3);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 60;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 3);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 55;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 3);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 61;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 3);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 54;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 3);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 62;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 3);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 4;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 3);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 5;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 604);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGRNAndSaleHistory);
		this.Name = "frmGrnAndSaleHistory";
		this.Text = "GRN and Sale History";
		this.TabGRNAndSaleHistory.ResumeLayout(false);
		this.TabpgGRN.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox11.PerformLayout();
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox15.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox13.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox14.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.grpBoxPrice.ResumeLayout(false);
		this.grpBoxPrice.PerformLayout();
		this.GroupBox17.ResumeLayout(false);
		this.grpProductCode.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		this.GroupBox18.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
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
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnNew.Enabled = false;
			btnFirst.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnLast.Enabled = false;
			cboSupplier.Enabled = false;
			dtpBillDate.Enabled = false;
			dtpDate.Enabled = false;
			dtpDueDate.Enabled = false;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar4.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar4.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar4.btnPrint.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			DataTable all = new SupplierDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplierGRN.DisplayMember = "Supplier Name";
			cboSupplierGRN.ValueMember = "Supplier ID";
			cboSupplierGRN.DataSource = all;
			DataTable all2 = new SupplierDAL().GetAll();
			DataRow dataRow2 = all2.NewRow();
			dataRow2["Supplier ID"] = 0;
			dataRow2["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all2.Rows.InsertAt(dataRow2, 0);
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DataSource = all2;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				cboShop.DisplayMember = "Shop";
				cboShop.ValueMember = "Shop ID";
				cboShop.DataSource = dataSource;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataSource, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				cboShop.DisplayMember = "Shop";
				cboShop.ValueMember = "Shop ID";
				cboShop.DataSource = filterDataFromDataTable;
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
			if (DateTime.Compare(dtpInvFrom.Value.Date, dtpInvTo.Value.Date) > 0)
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
			cboSupplier.SelectedIndex = 0;
			txtBatchNo.Text = string.Empty;
			txtFreightExpense.Text = string.Empty;
			txtBillNo.Text = string.Empty;
			txtComments.Text = string.Empty;
			txtInvoiceNo.Text = string.Empty;
			txtInvoiceAmount.Text = string.Empty;
			txtLoadingExpense.Text = string.Empty;
			txtOtherExpense.Text = string.Empty;
			txtAdjustmentAmount.Text = string.Empty;
			txtSalesTaxPercent.Text = string.Empty;
			txtSalesTax.Text = string.Empty;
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

	private void btnSearchGRN_Click(object sender, EventArgs e)
	{
		string text = string.Empty;
		string empty = string.Empty;
		string empty2 = string.Empty;
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly))
			{
				if (cboSupplierGRN.SelectedIndex > 0)
				{
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("tblsupplierInvoiceHistory.supplier_id =", cboSupplierGRN.SelectedValue), ""));
				}
				if (cmbActionGRn.SelectedIndex > 0)
				{
					text = ((Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? (text + " AND tblsupplierInvoiceHistory.Action='" + cmbActionGRn.Text + "'") : ("tblsupplierInvoiceHistory.Action='" + cmbActionGRn.Text + "'"));
				}
				text = ((Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? (text + " AND  convert(datetime, convert(varchar , left(tblSupplierInvoiceHistory.invoice_date,11),102),102) between '" + dtpInvFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpInvTo.Value.ToString("yyyy-MM-dd") + "'") : (text + "  convert(datetime, convert(varchar , left(tblSupplierInvoiceHistory.invoice_date,11),102),102) between '" + dtpInvFrom.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpInvTo.Value.ToString("yyyy-MM-dd") + "'"));
				if (Operators.CompareString(txtBatchFrom.Text, string.Empty, TextCompare: false) != 0)
				{
					text = ((Operators.CompareString(text, string.Empty, TextCompare: false) == 0) ? (text + " tblSupplierInvoiceHistory.batch_No  >= " + txtBatchFrom.Text) : (text + " AND tblSupplierInvoiceHistory.batch_No  >= " + txtBatchFrom.Text));
				}
				if (Operators.CompareString(txtBatchTo.Text, string.Empty, TextCompare: false) != 0)
				{
					text = ((Operators.CompareString(text, string.Empty, TextCompare: false) == 0) ? (text + " tblSupplierInvoiceHistory.batch_No  <= " + txtBatchTo.Text) : (text + " AND tblSupplierInvoiceHistory.batch_No  <= " + txtBatchTo.Text));
				}
				if (Operators.CompareString(txtInvNo.Text.Trim(), string.Empty, TextCompare: false) != 0)
				{
					text = ((Operators.CompareString(text, string.Empty, TextCompare: false) == 0) ? (text + " tblSupplierInvoiceHistory.invoice_no  = '" + txtInvNo.Text.Trim() + "'") : (text + " AND tblSupplierInvoiceHistory.invoice_no  = '" + txtInvNo.Text.Trim() + "'"));
				}
				if (cboShop.SelectedIndex > 0)
				{
					text = ((Operators.CompareString(text, string.Empty, TextCompare: false) == 0) ? Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(" tblSupplierInvoiceHistory.shop_id  = '", cboShop.SelectedValue), "'"))) : Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(" AND tblSupplierInvoiceHistory.shop_id  = '", cboShop.SelectedValue), "'"))));
				}
				if (Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					text = "Where " + text;
				}
				DataTable gRNHistory = new GRNDAL().GetGRNHistory(text);
				grdAllRecords.DataSource = gRNHistory;
				grdAllRecords.RetrieveStructure();
				ApplyAllGRNGridSetting();
				grdDtlRecords.DataSource = null;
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

	private void btnSaleAndReturnSearch_Click(object sender, EventArgs e)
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

	private void frmGrnAndSaleHistory_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmGrnAndSaleHistory_Load(object sender, EventArgs e)
	{
		try
		{
			KeyPreview = true;
			TabGRNAndSaleHistory.TabPages.Remove(TabpgGRN);
			TabGRNAndSaleHistory.TabPages.Remove(TabPage1);
			TabGRNAndSaleHistory.TabPages.Add(TabPage1);
			TabGRNAndSaleHistory.TabPages.Add(TabpgGRN);
			blnEditablePrice = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price"), "True", TextCompare: false) == 0, true, false));
			blnShowProductExpiry = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Batch_Expiry"), "True", TextCompare: false) == 0, true, false));
			FillCombos();
			cmbActionGRn.SelectedIndex = 0;
			btnSearchGRN_Click(null, null);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			UiCtrlGridBar2.txtGridTitle.Text = "GRN History";
			UiCtrlGridBar4.txtGridTitle.Text = "GRN History";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyAllGRNGridSetting()
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[16].Visible = false;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[16].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[17].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].Caption = "Supplier";
			grdAllRecords.RootTable.Columns[22].FormatString = "";
			grdAllRecords.RootTable.Columns[22].Visible = false;
			grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt "));
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt "));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[23].FormatString = "";
			grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyGrnDetailGridSettings()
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
					grdDtlRecords.RootTable.Columns[num2].FormatString = "";
					grdDtlRecords.RootTable.Columns[num2].Visible = false;
					num2++;
				}
				grdDtlRecords.RootTable.Columns[4].Visible = true;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0)
				{
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
				{
					grdDtlRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[12].Visible = true;
					grdDtlRecords.RootTable.Columns[23].Visible = true;
					grdDtlRecords.RootTable.Columns[23].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[24].Visible = true;
					grdDtlRecords.RootTable.Columns[9].Visible = true;
					grdDtlRecords.RootTable.Columns[34].Visible = false;
					grdDtlRecords.RootTable.Columns[23].Visible = true;
					grdDtlRecords.RootTable.Columns[12].Visible = true;
					grdDtlRecords.RootTable.Columns[23].EditType = EditType.TextBox;
					grdDtlRecords.RootTable.Columns[24].Visible = true;
					grdDtlRecords.RootTable.Columns[9].Visible = true;
					grdDtlRecords.RootTable.Columns[34].Visible = false;
					grdDtlRecords.RootTable.Columns[12].Visible = false;
					grdDtlRecords.RootTable.Columns[23].Visible = true;
					grdDtlRecords.RootTable.Columns[23].EditType = EditType.TextBox;
					grdDtlRecords.RootTable.Columns[24].Visible = true;
					grdDtlRecords.RootTable.Columns[9].Visible = true;
					grdDtlRecords.RootTable.Columns[34].Visible = false;
					grdDtlRecords.RootTable.Columns[13].Visible = false;
					grdDtlRecords.RootTable.Columns[14].Visible = false;
					grdDtlRecords.RootTable.Columns[15].Visible = false;
					grdDtlRecords.RootTable.Columns[16].Visible = false;
					grdDtlRecords.RootTable.Columns[17].Visible = true;
					grdDtlRecords.RootTable.Columns[11].Visible = false;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[23].Visible = true;
					grdDtlRecords.RootTable.Columns[12].Visible = true;
					grdDtlRecords.RootTable.Columns[23].EditType = EditType.TextBox;
					grdDtlRecords.RootTable.Columns[24].Visible = true;
					grdDtlRecords.RootTable.Columns[9].Visible = true;
					grdDtlRecords.RootTable.Columns[34].Visible = false;
				}
				grdDtlRecords.RootTable.Columns[20].Visible = false;
				grdDtlRecords.RootTable.Columns[21].Visible = false;
				grdDtlRecords.RootTable.Columns[22].Visible = false;
				grdDtlRecords.RootTable.Columns[8].Visible = true;
				grdDtlRecords.RootTable.Columns[30].Visible = true;
				grdDtlRecords.RootTable.Columns[33].Visible = true;
				grdDtlRecords.RootTable.Columns[34].Visible = false;
				grdDtlRecords.RootTable.Columns[4].Width = 130;
				grdDtlRecords.RootTable.Columns[5].Width = 220;
				grdDtlRecords.RootTable.Columns[6].Width = 60;
				grdDtlRecords.RootTable.Columns[7].Width = 75;
				grdDtlRecords.RootTable.Columns[8].Width = 50;
				grdDtlRecords.RootTable.Columns[9].Width = 50;
				grdDtlRecords.RootTable.Columns[10].Width = 50;
				grdDtlRecords.RootTable.Columns[11].Width = 50;
				grdDtlRecords.RootTable.Columns[12].Width = 50;
				grdDtlRecords.RootTable.Columns[13].Width = 50;
				grdDtlRecords.RootTable.Columns[14].Width = 50;
				grdDtlRecords.RootTable.Columns[17].Width = 50;
				grdDtlRecords.RootTable.Columns[20].Width = 50;
				grdDtlRecords.RootTable.Columns[21].Width = 50;
				grdDtlRecords.RootTable.Columns[22].Width = 50;
				grdDtlRecords.RootTable.Columns[23].Width = 50;
				grdDtlRecords.RootTable.Columns[24].Width = 80;
				grdDtlRecords.RootTable.Columns[25].Width = 50;
				grdDtlRecords.RootTable.Columns[26].Width = 50;
				grdDtlRecords.RootTable.Columns[27].Width = 50;
				grdDtlRecords.RootTable.Columns[28].Width = 50;
				grdDtlRecords.RootTable.Columns[29].Width = 80;
				grdDtlRecords.RootTable.Columns[30].Width = 50;
				grdDtlRecords.RootTable.Columns[33].Width = 150;
				grdDtlRecords.RootTable.Columns[34].Width = 75;
				grdDtlRecords.RootTable.Columns[16].Width = 50;
				grdDtlRecords.RootTable.Columns[15].Width = 50;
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
					grdDtlRecords.RootTable.Columns[num2].Selectable = false;
					num2++;
				}
				grdDtlRecords.RootTable.Columns[10].Selectable = true;
				grdDtlRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[23].Selectable = true;
				grdDtlRecords.RootTable.Columns[23].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[33].Selectable = true;
				grdDtlRecords.RootTable.Columns[33].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[13].Selectable = true;
				grdDtlRecords.RootTable.Columns[13].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[14].Selectable = true;
				grdDtlRecords.RootTable.Columns[14].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[15].Selectable = true;
				grdDtlRecords.RootTable.Columns[15].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[16].Selectable = true;
				grdDtlRecords.RootTable.Columns[16].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[25].Selectable = true;
				grdDtlRecords.RootTable.Columns[25].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[26].Selectable = true;
				grdDtlRecords.RootTable.Columns[26].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[30].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[30].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
				{
					if (!ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdDtlRecords.RootTable.Columns[29].Visible = false;
					}
					else
					{
						grdDtlRecords.RootTable.Columns[25].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[27].EditType = EditType.NoEdit;
						grdDtlRecords.RootTable.Columns[28].EditType = EditType.NoEdit;
					}
				}
				grdDtlRecords.RootTable.Columns[12].Selectable = true;
				grdDtlRecords.RootTable.Columns[12].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[9].Selectable = true;
				grdDtlRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				if (blnShowProductExpiry)
				{
					grdDtlRecords.RootTable.Columns[32].Visible = true;
					grdDtlRecords.RootTable.Columns[32].Selectable = true;
					grdDtlRecords.RootTable.Columns[32].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdDtlRecords.RootTable.Columns[32].EditType = EditType.CalendarCombo;
					grdDtlRecords.RootTable.Columns[32].FormatString = "dd/MM/yyyy";
					grdDtlRecords.RootTable.Columns[31].Visible = true;
					grdDtlRecords.RootTable.Columns[31].Selectable = true;
					grdDtlRecords.RootTable.Columns[31].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				grdDtlRecords.RootTable.Columns[34].Selectable = true;
				grdDtlRecords.RootTable.Columns[34].ButtonStyle = ButtonStyle.ButtonCell;
				grdDtlRecords.GetValue(2);
				grdDtlRecords.RootTable.Columns[24].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[30].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[28].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[10].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				grdDtlRecords.RootTable.Columns[23].MaxLength = 8 + global::Utility.Utility.gintQtyRound;
				grdDtlRecords.RootTable.Columns[12].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				grdDtlRecords.RootTable.Columns[9].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				grdDtlRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[32].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[37].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[27].TextAlignment = TextAlignment.Far;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grddtlRecords", grdDtlRecords);
				grdDtlRecords.RootTable.Columns[32].FormatString = "dd/MM/yyyy";
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[17].Visible = true;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[17].Visible = false;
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

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0)
			{
				if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					TabGRNAndSaleHistory.SelectedIndex = TabGRNAndSaleHistory.TabPages.IndexOf(TabPage1);
					ShowDetail();
					cboSupplierGRN.SelectedIndex = 0;
				}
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

	private void ShowDetail(string Condition = "")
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
			}
			int num = Conversions.ToInteger(grdAllRecords.GetValue(22));
			if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				intPKid = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				cboSupplier.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(19).ToString()), "", grdAllRecords.GetValue(19).ToString()));
				txtBatchNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(8).ToString()), "", grdAllRecords.GetValue(8).ToString()));
				txtBillNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), "", grdAllRecords.GetValue(6).ToString()));
				dtpDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), "", grdAllRecords.GetValue(3).ToString()));
				dtpBillDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(7).ToString()), "", grdAllRecords.GetValue(7).ToString()));
				dtpDueDate.Value = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(11).ToString()), "", grdAllRecords.GetValue(11).ToString()));
				if (Operators.CompareString(Strings.Trim(grdAllRecords.GetValue(12).ToString()), EnumSaleTransactionType.Cash.ToString(), TextCompare: false) == 0)
				{
					rdoCash.Checked = true;
				}
				else
				{
					rdoCredit.Checked = true;
				}
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(13).ToString()), "", grdAllRecords.GetValue(13).ToString()));
				txtInvoiceNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), "", grdAllRecords.GetValue(2).ToString()));
				txtInvoiceAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), "", grdAllRecords.GetValue(5).ToString()))), 2));
				txtLoadingExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(14).ToString()), "", grdAllRecords.GetValue(14).ToString()))), 2));
				txtFreightExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(15).ToString()), "", grdAllRecords.GetValue(15).ToString()))), 2));
				txtOtherExpense.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(16).ToString()), "", grdAllRecords.GetValue(16).ToString()))), 2));
				txtAdjustmentAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(17).ToString()), "", grdAllRecords.GetValue(17).ToString()))), 2));
				double num2 = Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text);
				txtSalesTaxPercent.Text = Conversions.ToString(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
				{
					RuntimeHelpers.GetObjectValue(Interaction.IIf(num2 == 0.0, 0, Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), "", grdAllRecords.GetValue(18).ToString()))), 2) * (100.0 / num2))),
					2
				}, null, null, null));
				txtSalesTax.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(18).ToString()), "", grdAllRecords.GetValue(18).ToString()))), 2));
				txtTotalAmount.Text = Conversions.ToString(Math.Round(Conversion.Val(txtInvoiceAmount.Text) + Conversion.Val(txtLoadingExpense.Text) + Conversion.Val(txtFreightExpense.Text) + Conversion.Val(txtOtherExpense.Text) + Conversion.Val(txtAdjustmentAmount.Text) + Conversion.Val(txtSalesTax.Text), global::Utility.Utility.gintAmountRound));
				DataTable gRNDetailHistory = new GRNDAL().GetGRNDetailHistory(" Where dbo.tblProductionInventoryHistory.id=" + Conversions.ToString(intPKid) + " AND dbo.tblProductionInventoryHistory.Shop_id=" + Conversions.ToString(num) + "");
				grdDtlRecords.DataSource = gRNDetailHistory;
				grdDtlRecords.RetrieveStructure(retrieveChildTables: true);
				ApplyGrnDetailGridSettings();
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount > 0)
			{
				grdDtlRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0)
				{
					grdDtlRecords.RootTable.Columns[6].Visible = chkProductDetail.Checked;
					grdDtlRecords.RootTable.Columns[7].Visible = chkProductDetail.Checked;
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

	private void chkDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecords.RowCount <= 0)
			{
				return;
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
			{
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[13].Visible = false;
					grdDtlRecords.RootTable.Columns[14].Visible = false;
					grdDtlRecords.RootTable.Columns[15].Visible = false;
					grdDtlRecords.RootTable.Columns[16].Visible = false;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[13].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[14].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[15].Visible = chkDiscount.Checked;
					grdDtlRecords.RootTable.Columns[16].Visible = chkDiscount.Checked;
				}
			}
			else
			{
				grdDtlRecords.RootTable.Columns[13].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[14].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[15].Visible = chkDiscount.Checked;
				grdDtlRecords.RootTable.Columns[16].Visible = chkDiscount.Checked;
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
			if (grdDtlRecords.RowCount <= 0)
			{
				return;
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
			{
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[25].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[27].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[29].Visible = chkFOC.Checked;
					grdDtlRecords.RootTable.Columns[28].EditType = EditType.NoEdit;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[29].Visible = false;
				}
			}
			else
			{
				grdDtlRecords.RootTable.Columns[29].Visible = chkFOC.Checked;
			}
			grdDtlRecords.RootTable.Columns[25].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[26].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[27].Visible = chkFOC.Checked;
			grdDtlRecords.RootTable.Columns[28].Visible = chkFOC.Checked;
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
			if (grdDtlRecords.RowCount <= 0)
			{
				return;
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "True", TextCompare: false) == 0)
			{
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
					grdDtlRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
					grdDtlRecords.RootTable.Columns[11].Visible = chkConversionDetail.Checked;
				}
				else
				{
					grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
					grdDtlRecords.RootTable.Columns[10].EditType = (EditType)Conversions.ToInteger(Interaction.IIf(chkConversionDetail.Checked, EditType.TextBox, EditType.NoEdit));
					grdDtlRecords.RootTable.Columns[11].Visible = false;
				}
			}
			else
			{
				grdDtlRecords.RootTable.Columns[10].Visible = chkConversionDetail.Checked;
				grdDtlRecords.RootTable.Columns[10].EditType = (EditType)Conversions.ToInteger(Interaction.IIf(chkConversionDetail.Checked, EditType.TextBox, EditType.NoEdit));
				grdDtlRecords.RootTable.Columns[11].Visible = chkConversionDetail.Checked;
			}
			grdDtlRecords.RootTable.Columns[10].Selectable = chkConversionDetail.Checked;
			grdDtlRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
}
