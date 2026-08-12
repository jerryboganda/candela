using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShopVoucherGeneration : Form, IGeneral
{
	private enum EnumGridPendingVoucher
	{
		SNo,
		ShopId,
		ShopCode,
		ShopName,
		PostingFrom,
		PostingTo,
		NoOfClosings,
		Remarks,
		ClosingInfo
	}

	private enum EnumGridSearchVoucher
	{
		Id,
		ShopId,
		ShopCode,
		ShopName,
		ShopClosingId,
		shopclosingDate,
		VoucherDate,
		Remarks,
		VoucherReferenceCode,
		ShowVoucher,
		IsDeleted,
		RowNumber
	}

	private enum EnumTabPages
	{
		pgPostingTab,
		pgSearchTab,
		pgPVPosting,
		pgPVSearch,
		pgSPPosting,
		pgSPSearch
	}

	private enum EnumPurchaseGrid
	{
		PurchaseType,
		SupplierName,
		InvoiceId,
		ShopId,
		SupplierId,
		InvoiceNo,
		BatchNo,
		InvoiceDate,
		Qty,
		AdjustmentAmt,
		SaleTax,
		NetAmount,
		Comments,
		ShopName
	}

	private enum EnumPurchaseType
	{
		Purchase,
		PurchaseReturn
	}

	private enum EnumGridPVSearchVoucher
	{
		Selected,
		Id,
		PurchaseType,
		ShopId,
		ShopName,
		SupplierName,
		BatchNo,
		InvoiceNo,
		PurchaseDate,
		VoucherDate,
		InvoiceAmount,
		StockVoucherCode,
		CashPaymentVoucherCode,
		ShowVoucher,
		IsDeleted,
		rowNo
	}

	private enum EnumSupplierPaymentGrid
	{
		SupplierAccountID,
		SupplierPaymentID,
		ShopID,
		ShopName,
		ShopCode,
		SupplierID,
		SupplierName,
		SupplierCode,
		Amount,
		TransactionDate,
		BankName,
		ChequeNo
	}

	private enum EnumGridSPSearchVoucher
	{
		Selected,
		Id,
		SupplierPaymentId,
		SupplierAccountId,
		SupplierId,
		ShopId,
		SupplierName,
		BankName,
		PaymentType,
		PaymentDate,
		VoucherDate,
		Amount,
		VoucherCode,
		IsDeleted
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("GridEX2")]
	private GridEX _GridEX2;

	[AccessedThroughProperty("TabShopClosingVoucher")]
	private TabControl _TabShopClosingVoucher;

	[AccessedThroughProperty("TabVoucherPosting")]
	private TabPage _TabVoucherPosting;

	[AccessedThroughProperty("TabSearch")]
	private TabPage _TabSearch;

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

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("grpBoxDateRange")]
	private GroupBox _grpBoxDateRange;

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("dtpClosingFrom")]
	private DateTimePicker _dtpClosingFrom;

	[AccessedThroughProperty("btnGenerateVouchers")]
	private Button _btnGenerateVouchers;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("dtClosingUpto")]
	private DateTimePicker _dtClosingUpto;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("grdPendingClosings")]
	private GridEX _grdPendingClosings;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("optSearchAll")]
	private RadioButton _optSearchAll;

	[AccessedThroughProperty("optSearchTopMost")]
	private RadioButton _optSearchTopMost;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("dtpSearchFrom")]
	private DateTimePicker _dtpSearchFrom;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("optTopMost")]
	private RadioButton _optTopMost;

	[AccessedThroughProperty("Button12")]
	private Button _Button12;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("DateTimePicker4")]
	private DateTimePicker _DateTimePicker4;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("lstSearchShops")]
	private uiListControl _lstSearchShops;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("optshopVoucher")]
	private RadioButton _optshopVoucher;

	[AccessedThroughProperty("optShopClosing")]
	private RadioButton _optShopClosing;

	[AccessedThroughProperty("TPPurchaseVPosting")]
	private TabPage _TPPurchaseVPosting;

	[AccessedThroughProperty("PGSearchPurchase")]
	private TabPage _PGSearchPurchase;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("grdPostPurchaseV")]
	private GridEX _grdPostPurchaseV;

	[AccessedThroughProperty("grpPostPurchaseV")]
	private GroupBox _grpPostPurchaseV;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("btnGeneratePV")]
	private Button _btnGeneratePV;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("grdSearchPostedPV")]
	private GridEX _grdSearchPostedPV;

	[AccessedThroughProperty("GroupBox16")]
	private GroupBox _GroupBox16;

	[AccessedThroughProperty("btnSearchPostedPV")]
	private Button _btnSearchPostedPV;

	[AccessedThroughProperty("dtpSearchGRNfrom")]
	private DateTimePicker _dtpSearchGRNfrom;

	[AccessedThroughProperty("GroupBox20")]
	private GroupBox _GroupBox20;

	[AccessedThroughProperty("RadioButton3")]
	private RadioButton _RadioButton3;

	[AccessedThroughProperty("RadioButton4")]
	private RadioButton _RadioButton4;

	[AccessedThroughProperty("RadioButton5")]
	private RadioButton _RadioButton5;

	[AccessedThroughProperty("RadioButton6")]
	private RadioButton _RadioButton6;

	[AccessedThroughProperty("DateTimePicker5")]
	private DateTimePicker _DateTimePicker5;

	[AccessedThroughProperty("optGRNPostingDate")]
	private RadioButton _optGRNPostingDate;

	[AccessedThroughProperty("optGrnDate")]
	private RadioButton _optGrnDate;

	[AccessedThroughProperty("dtPurchaseTo")]
	private DateTimePicker _dtPurchaseTo;

	[AccessedThroughProperty("dtPurchaseFrom")]
	private DateTimePicker _dtPurchaseFrom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpSearchGRNTo")]
	private DateTimePicker _dtpSearchGRNTo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TabSupplierPosting")]
	private TabPage _TabSupplierPosting;

	[AccessedThroughProperty("TabSupplierSearch")]
	private TabPage _TabSupplierSearch;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("dtSupplierFrom")]
	private DateTimePicker _dtSupplierFrom;

	[AccessedThroughProperty("btnGenerateSupplierVoucher")]
	private Button _btnGenerateSupplierVoucher;

	[AccessedThroughProperty("GroupBox19")]
	private GroupBox _GroupBox19;

	[AccessedThroughProperty("dtSupplierTo")]
	private DateTimePicker _dtSupplierTo;

	[AccessedThroughProperty("GroupBox21")]
	private GroupBox _GroupBox21;

	[AccessedThroughProperty("UiCtrlGridBar5")]
	private uiCtrlGridBar _UiCtrlGridBar5;

	[AccessedThroughProperty("grdPostSupplierV")]
	private GridEX _grdPostSupplierV;

	[AccessedThroughProperty("GroupBox25")]
	private GroupBox _GroupBox25;

	[AccessedThroughProperty("UiCtrlGridBar6")]
	private uiCtrlGridBar _UiCtrlGridBar6;

	[AccessedThroughProperty("grdSearchSupplierV")]
	private GridEX _grdSearchSupplierV;

	[AccessedThroughProperty("GroupBox22")]
	private GroupBox _GroupBox22;

	[AccessedThroughProperty("GroupBox23")]
	private GroupBox _GroupBox23;

	[AccessedThroughProperty("dtSupplierSearchFrom")]
	private DateTimePicker _dtSupplierSearchFrom;

	[AccessedThroughProperty("btnGenerateSupplierSearchVoucher")]
	private Button _btnGenerateSupplierSearchVoucher;

	[AccessedThroughProperty("GroupBox24")]
	private GroupBox _GroupBox24;

	[AccessedThroughProperty("dtSupplierSearchTo")]
	private DateTimePicker _dtSupplierSearchTo;

	private NameValueCollection mobjControlList;

	private int intPKID;

	private IntegrationDAL objIntegration;

	private string m_Voucher_Code1;

	private string m_Voucher_Code2;

	private SupplierInvoice mobjModel;

	private SuppPurchaseReturn mobjReturnModel;

	private bool blnIsAssemblySuppKey;

	private string SplitR;

	private string SplitL;

	private bool CheckGtnButton;

	private SupplierAccounts SupplierAccountsModel;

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

	internal virtual Button Button11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button11 = value;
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

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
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

	internal virtual TabControl TabShopClosingVoucher
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopClosingVoucher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabShopClosingVoucher_SelectedIndexChanged;
			if (_TabShopClosingVoucher != null)
			{
				_TabShopClosingVoucher.SelectedIndexChanged -= value2;
			}
			_TabShopClosingVoucher = value;
			if (_TabShopClosingVoucher != null)
			{
				_TabShopClosingVoucher.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabVoucherPosting
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabVoucherPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabVoucherPosting_Click;
			if (_TabVoucherPosting != null)
			{
				_TabVoucherPosting.Click -= value2;
			}
			_TabVoucherPosting = value;
			if (_TabVoucherPosting != null)
			{
				_TabVoucherPosting.Click += value2;
			}
		}
	}

	internal virtual TabPage TabSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSearch = value;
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
			EventHandler value2 = btnDelete_Click;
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
			EventHandler value2 = btnUpdate_Click;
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
			_btnNew = value;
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

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnGenerate = value;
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

	internal virtual DateTimePicker dtpClosingFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpClosingFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpClosingFrom = value;
		}
	}

	internal virtual Button btnGenerateVouchers
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateVouchers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerate_Click;
			if (_btnGenerateVouchers != null)
			{
				_btnGenerateVouchers.Click -= value2;
			}
			_btnGenerateVouchers = value;
			if (_btnGenerateVouchers != null)
			{
				_btnGenerateVouchers.Click += value2;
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

	internal virtual DateTimePicker dtClosingUpto
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtClosingUpto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtClosingUpto_CloseUp;
			EventHandler value3 = dtClosingUpto_DropDown;
			EventHandler value4 = dtClosingUpto_ValueChanged;
			if (_dtClosingUpto != null)
			{
				_dtClosingUpto.CloseUp -= value2;
				_dtClosingUpto.DropDown -= value3;
				_dtClosingUpto.ValueChanged -= value4;
			}
			_dtClosingUpto = value;
			if (_dtClosingUpto != null)
			{
				_dtClosingUpto.CloseUp += value2;
				_dtClosingUpto.DropDown += value3;
				_dtClosingUpto.ValueChanged += value4;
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

	internal virtual GridEX grdPendingClosings
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPendingClosings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdPendingClosings_ColumnHeaderClick;
			if (_grdPendingClosings != null)
			{
				_grdPendingClosings.ColumnHeaderClick -= value2;
			}
			_grdPendingClosings = value;
			if (_grdPendingClosings != null)
			{
				_grdPendingClosings.ColumnHeaderClick += value2;
			}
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

	internal virtual RadioButton optSearchAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSearchAll_Click;
			if (_optSearchAll != null)
			{
				_optSearchAll.Click -= value2;
			}
			_optSearchAll = value;
			if (_optSearchAll != null)
			{
				_optSearchAll.Click += value2;
			}
		}
	}

	internal virtual RadioButton optSearchTopMost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSearchTopMost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSearchTopMost_Click;
			if (_optSearchTopMost != null)
			{
				_optSearchTopMost.Click -= value2;
			}
			_optSearchTopMost = value;
			if (_optSearchTopMost != null)
			{
				_optSearchTopMost.Click += value2;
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
			EventHandler value2 = btnSearch_Click_1;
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

	internal virtual RadioButton optAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAll = value;
		}
	}

	internal virtual RadioButton optTopMost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optTopMost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optTopMost = value;
		}
	}

	internal virtual Button Button12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button12 = value;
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

	internal virtual DateTimePicker DateTimePicker4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker4 = value;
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
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
			}
		}
	}

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstSearchShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSearchShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSearchShops = value;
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

	internal virtual RadioButton optshopVoucher
	{
		[DebuggerNonUserCode]
		get
		{
			return _optshopVoucher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optshopVoucher = value;
		}
	}

	internal virtual RadioButton optShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _optShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optShopClosing = value;
		}
	}

	internal virtual TabPage TPPurchaseVPosting
	{
		[DebuggerNonUserCode]
		get
		{
			return _TPPurchaseVPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TPPurchaseVPosting = value;
		}
	}

	internal virtual TabPage PGSearchPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _PGSearchPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PGSearchPurchase = value;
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

	internal virtual GridEX grdPostPurchaseV
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPostPurchaseV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdPostPurchaseV = value;
		}
	}

	internal virtual GroupBox grpPostPurchaseV
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPostPurchaseV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPostPurchaseV = value;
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

	internal virtual Button btnGeneratePV
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGeneratePV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGeneratePV_Click;
			if (_btnGeneratePV != null)
			{
				_btnGeneratePV.Click -= value2;
			}
			_btnGeneratePV = value;
			if (_btnGeneratePV != null)
			{
				_btnGeneratePV.Click += value2;
			}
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

	internal virtual GridEX grdSearchPostedPV
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearchPostedPV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdSearchPostedPV_ColumnButtonClick;
			if (_grdSearchPostedPV != null)
			{
				_grdSearchPostedPV.ColumnButtonClick -= value2;
			}
			_grdSearchPostedPV = value;
			if (_grdSearchPostedPV != null)
			{
				_grdSearchPostedPV.ColumnButtonClick += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox16 = value;
		}
	}

	internal virtual Button btnSearchPostedPV
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchPostedPV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchPostedPV_Click;
			if (_btnSearchPostedPV != null)
			{
				_btnSearchPostedPV.Click -= value2;
			}
			_btnSearchPostedPV = value;
			if (_btnSearchPostedPV != null)
			{
				_btnSearchPostedPV.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpSearchGRNfrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchGRNfrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchGRNfrom = value;
		}
	}

	internal virtual GroupBox GroupBox20
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox20 = value;
		}
	}

	internal virtual RadioButton RadioButton3
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton3 = value;
		}
	}

	internal virtual RadioButton RadioButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton4 = value;
		}
	}

	internal virtual RadioButton RadioButton5
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton5 = value;
		}
	}

	internal virtual RadioButton RadioButton6
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton6 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker5 = value;
		}
	}

	internal virtual RadioButton optGRNPostingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _optGRNPostingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optGRNPostingDate = value;
		}
	}

	internal virtual RadioButton optGrnDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _optGrnDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optGrnDate = value;
		}
	}

	internal virtual DateTimePicker dtPurchaseTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtPurchaseTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtPurchaseTo_ValueChanged;
			if (_dtPurchaseTo != null)
			{
				_dtPurchaseTo.ValueChanged -= value2;
			}
			_dtPurchaseTo = value;
			if (_dtPurchaseTo != null)
			{
				_dtPurchaseTo.ValueChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtPurchaseFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtPurchaseFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtPurchaseFrom_ValueChanged;
			if (_dtPurchaseFrom != null)
			{
				_dtPurchaseFrom.ValueChanged -= value2;
			}
			_dtPurchaseFrom = value;
			if (_dtPurchaseFrom != null)
			{
				_dtPurchaseFrom.ValueChanged += value2;
			}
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

	internal virtual DateTimePicker dtpSearchGRNTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSearchGRNTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSearchGRNTo = value;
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
			EventHandler value2 = Label3_Click;
			if (_Label3 != null)
			{
				_Label3.Click -= value2;
			}
			_Label3 = value;
			if (_Label3 != null)
			{
				_Label3.Click += value2;
			}
		}
	}

	internal virtual TabPage TabSupplierPosting
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSupplierPosting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSupplierPosting = value;
		}
	}

	internal virtual TabPage TabSupplierSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSupplierSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSupplierSearch = value;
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

	internal virtual DateTimePicker dtSupplierFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSupplierFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtSupplierFrom = value;
		}
	}

	internal virtual Button btnGenerateSupplierVoucher
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateSupplierVoucher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateSupplierVoucher_Click;
			if (_btnGenerateSupplierVoucher != null)
			{
				_btnGenerateSupplierVoucher.Click -= value2;
			}
			_btnGenerateSupplierVoucher = value;
			if (_btnGenerateSupplierVoucher != null)
			{
				_btnGenerateSupplierVoucher.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox19 = value;
		}
	}

	internal virtual DateTimePicker dtSupplierTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSupplierTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtSupplierTo = value;
		}
	}

	internal virtual GroupBox GroupBox21
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox21 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar5 = value;
		}
	}

	internal virtual GridEX grdPostSupplierV
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPostSupplierV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdPostSupplierV = value;
		}
	}

	internal virtual GroupBox GroupBox25
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox25 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar6
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar6 = value;
		}
	}

	internal virtual GridEX grdSearchSupplierV
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearchSupplierV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSearchSupplierV = value;
		}
	}

	internal virtual GroupBox GroupBox22
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox22 = value;
		}
	}

	internal virtual GroupBox GroupBox23
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox23 = value;
		}
	}

	internal virtual DateTimePicker dtSupplierSearchFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSupplierSearchFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtSupplierSearchFrom = value;
		}
	}

	internal virtual Button btnGenerateSupplierSearchVoucher
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateSupplierSearchVoucher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateSupplierSearchVoucher_Click;
			if (_btnGenerateSupplierSearchVoucher != null)
			{
				_btnGenerateSupplierSearchVoucher.Click -= value2;
			}
			_btnGenerateSupplierSearchVoucher = value;
			if (_btnGenerateSupplierSearchVoucher != null)
			{
				_btnGenerateSupplierSearchVoucher.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox24
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox24 = value;
		}
	}

	internal virtual DateTimePicker dtSupplierSearchTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSupplierSearchTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtSupplierSearchTo = value;
		}
	}

	public frmShopVoucherGeneration()
	{
		base.KeyDown += frmShopVoucherGeneration_KeyDown;
		base.Load += frmShopVoucherGeneration_Load;
		__ENCAddToList(this);
		blnIsAssemblySuppKey = false;
		CheckGtnButton = true;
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
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.Button11 = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.GridEX2 = new Janus.Windows.GridEX.GridEX();
		this.TabShopClosingVoucher = new System.Windows.Forms.TabControl();
		this.TabVoucherPosting = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.grdPendingClosings = new Janus.Windows.GridEX.GridEX();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.dtpClosingFrom = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateVouchers = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.dtClosingUpto = new System.Windows.Forms.DateTimePicker();
		this.TabSearch = new System.Windows.Forms.TabPage();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.optSearchAll = new System.Windows.Forms.RadioButton();
		this.optSearchTopMost = new System.Windows.Forms.RadioButton();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.optshopVoucher = new System.Windows.Forms.RadioButton();
		this.optShopClosing = new System.Windows.Forms.RadioButton();
		this.dtpSearchFrom = new System.Windows.Forms.DateTimePicker();
		this.TPPurchaseVPosting = new System.Windows.Forms.TabPage();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.grdPostPurchaseV = new Janus.Windows.GridEX.GridEX();
		this.grpPostPurchaseV = new System.Windows.Forms.GroupBox();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.dtPurchaseFrom = new System.Windows.Forms.DateTimePicker();
		this.btnGeneratePV = new System.Windows.Forms.Button();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.dtPurchaseTo = new System.Windows.Forms.DateTimePicker();
		this.PGSearchPurchase = new System.Windows.Forms.TabPage();
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.grdSearchPostedPV = new Janus.Windows.GridEX.GridEX();
		this.GroupBox16 = new System.Windows.Forms.GroupBox();
		this.GroupBox20 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpSearchGRNTo = new System.Windows.Forms.DateTimePicker();
		this.dtpSearchGRNfrom = new System.Windows.Forms.DateTimePicker();
		this.optGRNPostingDate = new System.Windows.Forms.RadioButton();
		this.optGrnDate = new System.Windows.Forms.RadioButton();
		this.btnSearchPostedPV = new System.Windows.Forms.Button();
		this.TabSupplierPosting = new System.Windows.Forms.TabPage();
		this.GroupBox21 = new System.Windows.Forms.GroupBox();
		this.grdPostSupplierV = new Janus.Windows.GridEX.GridEX();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.dtSupplierFrom = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateSupplierVoucher = new System.Windows.Forms.Button();
		this.GroupBox19 = new System.Windows.Forms.GroupBox();
		this.dtSupplierTo = new System.Windows.Forms.DateTimePicker();
		this.TabSupplierSearch = new System.Windows.Forms.TabPage();
		this.GroupBox25 = new System.Windows.Forms.GroupBox();
		this.grdSearchSupplierV = new Janus.Windows.GridEX.GridEX();
		this.GroupBox22 = new System.Windows.Forms.GroupBox();
		this.GroupBox23 = new System.Windows.Forms.GroupBox();
		this.dtSupplierSearchFrom = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateSupplierSearchVoucher = new System.Windows.Forms.Button();
		this.GroupBox24 = new System.Windows.Forms.GroupBox();
		this.dtSupplierSearchTo = new System.Windows.Forms.DateTimePicker();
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
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.btnGenerate = new System.Windows.Forms.Button();
		this.grpBoxDateRange = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.optTopMost = new System.Windows.Forms.RadioButton();
		this.Button12 = new System.Windows.Forms.Button();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.DateTimePicker4 = new System.Windows.Forms.DateTimePicker();
		this.RadioButton3 = new System.Windows.Forms.RadioButton();
		this.RadioButton4 = new System.Windows.Forms.RadioButton();
		this.RadioButton5 = new System.Windows.Forms.RadioButton();
		this.RadioButton6 = new System.Windows.Forms.RadioButton();
		this.DateTimePicker5 = new System.Windows.Forms.DateTimePicker();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.lstShopInfo = new Candela.uiListControl();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.lstSearchShops = new Candela.uiListControl();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar5 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar6 = new Candela.uiCtrlGridBar();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX2).BeginInit();
		this.TabShopClosingVoucher.SuspendLayout();
		this.TabVoucherPosting.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPendingClosings).BeginInit();
		this.grpBoxSearchCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.TabSearch.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.TPPurchaseVPosting.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPostPurchaseV).BeginInit();
		this.grpPostPurchaseV.SuspendLayout();
		this.GroupBox14.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.PGSearchPurchase.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearchPostedPV).BeginInit();
		this.GroupBox16.SuspendLayout();
		this.GroupBox20.SuspendLayout();
		this.TabSupplierPosting.SuspendLayout();
		this.GroupBox21.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPostSupplierV).BeginInit();
		this.GroupBox17.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		this.GroupBox19.SuspendLayout();
		this.TabSupplierSearch.SuspendLayout();
		this.GroupBox25.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearchSupplierV).BeginInit();
		this.GroupBox22.SuspendLayout();
		this.GroupBox23.SuspendLayout();
		this.GroupBox24.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.SuspendLayout();
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX1;
		System.Drawing.Point location = new System.Drawing.Point(6, 38);
		gridEX.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX1;
		System.Drawing.Size size = new System.Drawing.Size(999, 205);
		gridEX2.Size = size;
		this.GridEX1.TabIndex = 4;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button = this.Button11;
		location = new System.Drawing.Point(294, 97);
		button.Location = location;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button2 = this.Button11;
		size = new System.Drawing.Size(148, 29);
		button2.Size = size;
		this.Button11.TabIndex = 14;
		this.Button11.Text = "Generate >>>>";
		this.Button11.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.DateTimePicker1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(294, 27);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(194, 53);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 7;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Voucher Posting Date";
		this.DateTimePicker1.CustomFormat = "dd-MMM-yyyy";
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.DateTimePicker1;
		location = new System.Drawing.Point(15, 20);
		dateTimePicker.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.DateTimePicker1;
		size = new System.Drawing.Size(167, 20);
		dateTimePicker2.Size = size;
		this.DateTimePicker1.TabIndex = 0;
		this.GridEX2.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX2.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX2.EmptyRows = true;
		this.GridEX2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX2.GroupByBoxVisible = false;
		this.GridEX2.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.GridEX2;
		location = new System.Drawing.Point(6, 38);
		gridEX3.Location = location;
		this.GridEX2.Name = "GridEX2";
		this.GridEX2.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.GridEX2;
		size = new System.Drawing.Size(999, 205);
		gridEX4.Size = size;
		this.GridEX2.TabIndex = 4;
		this.GridEX2.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX2.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabShopClosingVoucher.Controls.Add(this.TabVoucherPosting);
		this.TabShopClosingVoucher.Controls.Add(this.TabSearch);
		this.TabShopClosingVoucher.Controls.Add(this.TPPurchaseVPosting);
		this.TabShopClosingVoucher.Controls.Add(this.PGSearchPurchase);
		this.TabShopClosingVoucher.Controls.Add(this.TabSupplierPosting);
		this.TabShopClosingVoucher.Controls.Add(this.TabSupplierSearch);
		System.Windows.Forms.TabControl tabShopClosingVoucher = this.TabShopClosingVoucher;
		location = new System.Drawing.Point(2, 1);
		tabShopClosingVoucher.Location = location;
		this.TabShopClosingVoucher.Name = "TabShopClosingVoucher";
		this.TabShopClosingVoucher.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopClosingVoucher2 = this.TabShopClosingVoucher;
		size = new System.Drawing.Size(1268, 545);
		tabShopClosingVoucher2.Size = size;
		this.TabShopClosingVoucher.TabIndex = 0;
		this.TabVoucherPosting.Controls.Add(this.GroupBox4);
		this.TabVoucherPosting.Controls.Add(this.grpBoxSearchCriteria);
		System.Windows.Forms.TabPage tabVoucherPosting = this.TabVoucherPosting;
		location = new System.Drawing.Point(4, 22);
		tabVoucherPosting.Location = location;
		this.TabVoucherPosting.Name = "TabVoucherPosting";
		System.Windows.Forms.TabPage tabVoucherPosting2 = this.TabVoucherPosting;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabVoucherPosting2.Padding = padding;
		System.Windows.Forms.TabPage tabVoucherPosting3 = this.TabVoucherPosting;
		size = new System.Drawing.Size(1260, 519);
		tabVoucherPosting3.Size = size;
		this.TabVoucherPosting.TabIndex = 0;
		this.TabVoucherPosting.Text = "Save Closing Vouchers";
		this.TabVoucherPosting.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox4.Controls.Add(this.grdPendingClosings);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(4, 241);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(1254, 276);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 17;
		this.GroupBox4.TabStop = false;
		this.grdPendingClosings.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdPendingClosings.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPendingClosings.EmptyRows = true;
		this.grdPendingClosings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdPendingClosings.GroupByBoxVisible = false;
		this.grdPendingClosings.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdPendingClosings;
		location = new System.Drawing.Point(6, 40);
		gridEX5.Location = location;
		this.grdPendingClosings.Name = "grdPendingClosings";
		this.grdPendingClosings.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdPendingClosings;
		size = new System.Drawing.Size(1242, 234);
		gridEX6.Size = size;
		this.grdPendingClosings.TabIndex = 4;
		this.grdPendingClosings.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdPendingClosings.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grpBoxSearchCriteria.BackColor = System.Drawing.SystemColors.Control;
		this.grpBoxSearchCriteria.Controls.Add(this.Label3);
		this.grpBoxSearchCriteria.Controls.Add(this.lstShopInfo);
		this.grpBoxSearchCriteria.Controls.Add(this.GroupBox1);
		this.grpBoxSearchCriteria.Controls.Add(this.btnGenerateVouchers);
		this.grpBoxSearchCriteria.Controls.Add(this.GroupBox2);
		this.grpBoxSearchCriteria.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.grpBoxSearchCriteria;
		location = new System.Drawing.Point(3, 5);
		groupBox5.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBoxSearchCriteria;
		size = new System.Drawing.Size(1254, 235);
		groupBox6.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 0;
		this.grpBoxSearchCriteria.TabStop = false;
		this.grpBoxSearchCriteria.Text = "Filter Criteria";
		this.Label3.Font = new System.Drawing.Font("Verdana", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(823, 187);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(425, 43);
		label2.Size = size;
		this.Label3.TabIndex = 4;
		this.GroupBox1.Controls.Add(this.dtpClosingFrom);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(334, 38);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(194, 53);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Closing From";
		this.dtpClosingFrom.Checked = false;
		this.dtpClosingFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpClosingFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpClosingFrom;
		location = new System.Drawing.Point(15, 23);
		dateTimePicker3.Location = location;
		this.dtpClosingFrom.Name = "dtpClosingFrom";
		this.dtpClosingFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpClosingFrom;
		size = new System.Drawing.Size(164, 21);
		dateTimePicker4.Size = size;
		this.dtpClosingFrom.TabIndex = 0;
		System.Windows.Forms.Button button3 = this.btnGenerateVouchers;
		location = new System.Drawing.Point(334, 163);
		button3.Location = location;
		this.btnGenerateVouchers.Name = "btnGenerateVouchers";
		System.Windows.Forms.Button button4 = this.btnGenerateVouchers;
		size = new System.Drawing.Size(144, 29);
		button4.Size = size;
		this.btnGenerateVouchers.TabIndex = 3;
		this.btnGenerateVouchers.Text = "Generate >>>>";
		this.btnGenerateVouchers.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.dtClosingUpto);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(334, 96);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(194, 53);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Shop Closing upto";
		this.dtClosingUpto.CustomFormat = "dd-MMM-yyyy";
		this.dtClosingUpto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtClosingUpto;
		location = new System.Drawing.Point(12, 24);
		dateTimePicker5.Location = location;
		this.dtClosingUpto.Name = "dtClosingUpto";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtClosingUpto;
		size = new System.Drawing.Size(167, 21);
		dateTimePicker6.Size = size;
		this.dtClosingUpto.TabIndex = 0;
		this.TabSearch.Controls.Add(this.GroupBox11);
		this.TabSearch.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabSearch = this.TabSearch;
		location = new System.Drawing.Point(4, 22);
		tabSearch.Location = location;
		this.TabSearch.Name = "TabSearch";
		System.Windows.Forms.TabPage tabSearch2 = this.TabSearch;
		padding = new System.Windows.Forms.Padding(3);
		tabSearch2.Padding = padding;
		System.Windows.Forms.TabPage tabSearch3 = this.TabSearch;
		size = new System.Drawing.Size(1260, 519);
		tabSearch3.Size = size;
		this.TabSearch.TabIndex = 1;
		this.TabSearch.Text = "Search Closing Vouchers";
		this.TabSearch.UseVisualStyleBackColor = true;
		this.GroupBox11.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox11.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox11.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox11;
		location = new System.Drawing.Point(5, 241);
		groupBox11.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox11;
		size = new System.Drawing.Size(1251, 274);
		groupBox12.Size = size;
		this.GroupBox11.TabIndex = 1;
		this.GroupBox11.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 45);
		gridEX7.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdAllRecords;
		size = new System.Drawing.Size(1239, 224);
		gridEX8.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.lstSearchShops);
		this.GroupBox5.Controls.Add(this.GroupBox9);
		this.GroupBox5.Controls.Add(this.btnSearch);
		this.GroupBox5.Controls.Add(this.GroupBox10);
		this.GroupBox5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox5;
		location = new System.Drawing.Point(6, 5);
		groupBox13.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox5;
		size = new System.Drawing.Size(1251, 234);
		groupBox14.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Filter Criteria";
		this.GroupBox9.Controls.Add(this.optSearchAll);
		this.GroupBox9.Controls.Add(this.optSearchTopMost);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox9;
		location = new System.Drawing.Point(373, 147);
		groupBox15.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox9;
		size = new System.Drawing.Size(258, 44);
		groupBox16.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Visible = false;
		this.optSearchAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optSearchAll;
		location = new System.Drawing.Point(118, 20);
		radioButton.Location = location;
		this.optSearchAll.Name = "optSearchAll";
		System.Windows.Forms.RadioButton radioButton2 = this.optSearchAll;
		size = new System.Drawing.Size(39, 17);
		radioButton2.Size = size;
		this.optSearchAll.TabIndex = 1;
		this.optSearchAll.Text = "All";
		this.optSearchAll.UseVisualStyleBackColor = true;
		this.optSearchTopMost.AutoSize = true;
		this.optSearchTopMost.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optSearchTopMost;
		location = new System.Drawing.Point(19, 20);
		radioButton3.Location = location;
		this.optSearchTopMost.Name = "optSearchTopMost";
		System.Windows.Forms.RadioButton radioButton4 = this.optSearchTopMost;
		size = new System.Drawing.Size(75, 17);
		radioButton4.Size = size;
		this.optSearchTopMost.TabIndex = 0;
		this.optSearchTopMost.TabStop = true;
		this.optSearchTopMost.Text = "Top Most";
		this.optSearchTopMost.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnSearch;
		location = new System.Drawing.Point(506, 112);
		button5.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button6 = this.btnSearch;
		size = new System.Drawing.Size(125, 29);
		button6.Size = size;
		this.btnSearch.TabIndex = 3;
		this.btnSearch.Text = "Search >>>>";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.optshopVoucher);
		this.GroupBox10.Controls.Add(this.optShopClosing);
		this.GroupBox10.Controls.Add(this.dtpSearchFrom);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox10;
		location = new System.Drawing.Point(373, 16);
		groupBox17.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox10;
		size = new System.Drawing.Size(258, 79);
		groupBox18.Size = size;
		this.GroupBox10.TabIndex = 1;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "From Date";
		this.optshopVoucher.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optshopVoucher;
		location = new System.Drawing.Point(118, 20);
		radioButton5.Location = location;
		this.optshopVoucher.Name = "optshopVoucher";
		System.Windows.Forms.RadioButton radioButton6 = this.optshopVoucher;
		size = new System.Drawing.Size(104, 17);
		radioButton6.Size = size;
		this.optshopVoucher.TabIndex = 1;
		this.optshopVoucher.Text = "Shop Voucher";
		this.optshopVoucher.UseVisualStyleBackColor = true;
		this.optShopClosing.AutoSize = true;
		this.optShopClosing.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optShopClosing;
		location = new System.Drawing.Point(12, 20);
		radioButton7.Location = location;
		this.optShopClosing.Name = "optShopClosing";
		System.Windows.Forms.RadioButton radioButton8 = this.optShopClosing;
		size = new System.Drawing.Size(100, 17);
		radioButton8.Size = size;
		this.optShopClosing.TabIndex = 0;
		this.optShopClosing.TabStop = true;
		this.optShopClosing.Text = "Shop Closing";
		this.optShopClosing.UseVisualStyleBackColor = true;
		this.dtpSearchFrom.CustomFormat = "dd-MMM-yyyy";
		this.dtpSearchFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpSearchFrom;
		location = new System.Drawing.Point(12, 49);
		dateTimePicker7.Location = location;
		this.dtpSearchFrom.Name = "dtpSearchFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpSearchFrom;
		size = new System.Drawing.Size(198, 21);
		dateTimePicker8.Size = size;
		this.dtpSearchFrom.TabIndex = 2;
		this.TPPurchaseVPosting.Controls.Add(this.GroupBox12);
		this.TPPurchaseVPosting.Controls.Add(this.grpPostPurchaseV);
		System.Windows.Forms.TabPage tPPurchaseVPosting = this.TPPurchaseVPosting;
		location = new System.Drawing.Point(4, 22);
		tPPurchaseVPosting.Location = location;
		this.TPPurchaseVPosting.Name = "TPPurchaseVPosting";
		System.Windows.Forms.TabPage tPPurchaseVPosting2 = this.TPPurchaseVPosting;
		padding = new System.Windows.Forms.Padding(3);
		tPPurchaseVPosting2.Padding = padding;
		System.Windows.Forms.TabPage tPPurchaseVPosting3 = this.TPPurchaseVPosting;
		size = new System.Drawing.Size(1260, 519);
		tPPurchaseVPosting3.Size = size;
		this.TPPurchaseVPosting.TabIndex = 2;
		this.TPPurchaseVPosting.Text = "Post Purchase Vouchers";
		this.TPPurchaseVPosting.UseVisualStyleBackColor = true;
		this.GroupBox12.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox12.Controls.Add(this.grdPostPurchaseV);
		this.GroupBox12.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox12;
		location = new System.Drawing.Point(4, 239);
		groupBox19.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox12;
		size = new System.Drawing.Size(1254, 276);
		groupBox20.Size = size;
		this.GroupBox12.TabIndex = 19;
		this.GroupBox12.TabStop = false;
		this.grdPostPurchaseV.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdPostPurchaseV.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPostPurchaseV.EmptyRows = true;
		this.grdPostPurchaseV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdPostPurchaseV.GroupByBoxVisible = false;
		this.grdPostPurchaseV.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdPostPurchaseV;
		location = new System.Drawing.Point(6, 40);
		gridEX9.Location = location;
		this.grdPostPurchaseV.Name = "grdPostPurchaseV";
		this.grdPostPurchaseV.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdPostPurchaseV;
		size = new System.Drawing.Size(1242, 234);
		gridEX10.Size = size;
		this.grdPostPurchaseV.TabIndex = 1;
		this.grdPostPurchaseV.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdPostPurchaseV.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grpPostPurchaseV.BackColor = System.Drawing.SystemColors.Control;
		this.grpPostPurchaseV.Controls.Add(this.GroupBox14);
		this.grpPostPurchaseV.Controls.Add(this.btnGeneratePV);
		this.grpPostPurchaseV.Controls.Add(this.GroupBox15);
		this.grpPostPurchaseV.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox21 = this.grpPostPurchaseV;
		location = new System.Drawing.Point(3, 3);
		groupBox21.Location = location;
		this.grpPostPurchaseV.Name = "grpPostPurchaseV";
		System.Windows.Forms.GroupBox groupBox22 = this.grpPostPurchaseV;
		size = new System.Drawing.Size(1254, 235);
		groupBox22.Size = size;
		this.grpPostPurchaseV.TabIndex = 1;
		this.grpPostPurchaseV.TabStop = false;
		this.grpPostPurchaseV.Text = "Filter Criteria";
		this.GroupBox14.Controls.Add(this.dtPurchaseFrom);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox14;
		location = new System.Drawing.Point(12, 26);
		groupBox23.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox14;
		size = new System.Drawing.Size(219, 53);
		groupBox24.Size = size;
		this.GroupBox14.TabIndex = 0;
		this.GroupBox14.TabStop = false;
		this.GroupBox14.Text = "Purchase/Return From";
		this.dtPurchaseFrom.CustomFormat = "dd-MMM-yyyy hh:mm:ss tt";
		this.dtPurchaseFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtPurchaseFrom;
		location = new System.Drawing.Point(12, 20);
		dateTimePicker9.Location = location;
		this.dtPurchaseFrom.Name = "dtPurchaseFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtPurchaseFrom;
		size = new System.Drawing.Size(198, 21);
		dateTimePicker10.Size = size;
		this.dtPurchaseFrom.TabIndex = 0;
		System.Windows.Forms.Button button7 = this.btnGeneratePV;
		location = new System.Drawing.Point(89, 144);
		button7.Location = location;
		this.btnGeneratePV.Name = "btnGeneratePV";
		System.Windows.Forms.Button button8 = this.btnGeneratePV;
		size = new System.Drawing.Size(139, 30);
		button8.Size = size;
		this.btnGeneratePV.TabIndex = 2;
		this.btnGeneratePV.Text = "Generate >>>>";
		this.btnGeneratePV.UseVisualStyleBackColor = true;
		this.GroupBox15.Controls.Add(this.dtPurchaseTo);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox15;
		location = new System.Drawing.Point(12, 81);
		groupBox25.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox15;
		size = new System.Drawing.Size(219, 53);
		groupBox26.Size = size;
		this.GroupBox15.TabIndex = 1;
		this.GroupBox15.TabStop = false;
		this.GroupBox15.Text = "Purchase/Return Upto";
		this.dtPurchaseTo.CustomFormat = "dd-MMM-yyyy hh:mm:ss tt";
		this.dtPurchaseTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtPurchaseTo;
		location = new System.Drawing.Point(12, 20);
		dateTimePicker11.Location = location;
		this.dtPurchaseTo.Name = "dtPurchaseTo";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtPurchaseTo;
		size = new System.Drawing.Size(198, 21);
		dateTimePicker12.Size = size;
		this.dtPurchaseTo.TabIndex = 0;
		this.PGSearchPurchase.Controls.Add(this.GroupBox13);
		this.PGSearchPurchase.Controls.Add(this.GroupBox16);
		System.Windows.Forms.TabPage pGSearchPurchase = this.PGSearchPurchase;
		location = new System.Drawing.Point(4, 22);
		pGSearchPurchase.Location = location;
		this.PGSearchPurchase.Name = "PGSearchPurchase";
		System.Windows.Forms.TabPage pGSearchPurchase2 = this.PGSearchPurchase;
		padding = new System.Windows.Forms.Padding(3);
		pGSearchPurchase2.Padding = padding;
		System.Windows.Forms.TabPage pGSearchPurchase3 = this.PGSearchPurchase;
		size = new System.Drawing.Size(1260, 519);
		pGSearchPurchase3.Size = size;
		this.PGSearchPurchase.TabIndex = 3;
		this.PGSearchPurchase.Text = "Search Purchase Vouchers";
		this.PGSearchPurchase.UseVisualStyleBackColor = true;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox13.Controls.Add(this.grdSearchPostedPV);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox13;
		location = new System.Drawing.Point(4, 187);
		groupBox27.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox13;
		size = new System.Drawing.Size(1251, 330);
		groupBox28.Size = size;
		this.GroupBox13.TabIndex = 1;
		this.GroupBox13.TabStop = false;
		this.grdSearchPostedPV.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSearchPostedPV.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSearchPostedPV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSearchPostedPV.GroupByBoxVisible = false;
		this.grdSearchPostedPV.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX11 = this.grdSearchPostedPV;
		location = new System.Drawing.Point(6, 45);
		gridEX11.Location = location;
		this.grdSearchPostedPV.Name = "grdSearchPostedPV";
		this.grdSearchPostedPV.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX12 = this.grdSearchPostedPV;
		size = new System.Drawing.Size(1239, 280);
		gridEX12.Size = size;
		this.grdSearchPostedPV.TabIndex = 1;
		this.grdSearchPostedPV.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSearchPostedPV.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox16.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox16.Controls.Add(this.GroupBox20);
		this.GroupBox16.Controls.Add(this.btnSearchPostedPV);
		this.GroupBox16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox16;
		location = new System.Drawing.Point(5, 4);
		groupBox29.Location = location;
		this.GroupBox16.Name = "GroupBox16";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox16;
		size = new System.Drawing.Size(1251, 183);
		groupBox30.Size = size;
		this.GroupBox16.TabIndex = 0;
		this.GroupBox16.TabStop = false;
		this.GroupBox16.Text = "Filter Criteria";
		this.GroupBox20.Controls.Add(this.Label2);
		this.GroupBox20.Controls.Add(this.Label1);
		this.GroupBox20.Controls.Add(this.dtpSearchGRNTo);
		this.GroupBox20.Controls.Add(this.dtpSearchGRNfrom);
		this.GroupBox20.Controls.Add(this.optGRNPostingDate);
		this.GroupBox20.Controls.Add(this.optGrnDate);
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox20;
		location = new System.Drawing.Point(13, 32);
		groupBox31.Location = location;
		this.GroupBox20.Name = "GroupBox20";
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox20;
		size = new System.Drawing.Size(224, 126);
		groupBox32.Size = size;
		this.GroupBox20.TabIndex = 0;
		this.GroupBox20.TabStop = false;
		this.GroupBox20.Text = "Search Posted Vouchers By";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(20, 102);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(20, 13);
		label4.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "To";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(20, 76);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(36, 13);
		label6.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "From";
		this.dtpSearchGRNTo.CustomFormat = "dd-MMM-yyyy";
		this.dtpSearchGRNTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker13 = this.dtpSearchGRNTo;
		location = new System.Drawing.Point(66, 99);
		dateTimePicker13.Location = location;
		this.dtpSearchGRNTo.Name = "dtpSearchGRNTo";
		System.Windows.Forms.DateTimePicker dateTimePicker14 = this.dtpSearchGRNTo;
		size = new System.Drawing.Size(142, 21);
		dateTimePicker14.Size = size;
		this.dtpSearchGRNTo.TabIndex = 5;
		this.dtpSearchGRNfrom.CustomFormat = "dd-MMM-yyyy";
		this.dtpSearchGRNfrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker15 = this.dtpSearchGRNfrom;
		location = new System.Drawing.Point(66, 73);
		dateTimePicker15.Location = location;
		this.dtpSearchGRNfrom.Name = "dtpSearchGRNfrom";
		System.Windows.Forms.DateTimePicker dateTimePicker16 = this.dtpSearchGRNfrom;
		size = new System.Drawing.Size(142, 21);
		dateTimePicker16.Size = size;
		this.dtpSearchGRNfrom.TabIndex = 3;
		this.optGRNPostingDate.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optGRNPostingDate;
		location = new System.Drawing.Point(21, 21);
		radioButton9.Location = location;
		this.optGRNPostingDate.Name = "optGRNPostingDate";
		System.Windows.Forms.RadioButton radioButton10 = this.optGRNPostingDate;
		size = new System.Drawing.Size(156, 17);
		radioButton10.Size = size;
		this.optGRNPostingDate.TabIndex = 0;
		this.optGRNPostingDate.Text = "Voucher's Posting Date";
		this.optGRNPostingDate.UseVisualStyleBackColor = true;
		this.optGrnDate.AutoSize = true;
		this.optGrnDate.Checked = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optGrnDate;
		location = new System.Drawing.Point(21, 44);
		radioButton11.Location = location;
		this.optGrnDate.Name = "optGrnDate";
		System.Windows.Forms.RadioButton radioButton12 = this.optGrnDate;
		size = new System.Drawing.Size(81, 17);
		radioButton12.Size = size;
		this.optGrnDate.TabIndex = 1;
		this.optGrnDate.TabStop = true;
		this.optGrnDate.Text = "GRN Date";
		this.optGrnDate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnSearchPostedPV;
		location = new System.Drawing.Point(244, 130);
		button9.Location = location;
		this.btnSearchPostedPV.Name = "btnSearchPostedPV";
		System.Windows.Forms.Button button10 = this.btnSearchPostedPV;
		size = new System.Drawing.Size(133, 29);
		button10.Size = size;
		this.btnSearchPostedPV.TabIndex = 1;
		this.btnSearchPostedPV.Text = "Search >>>>";
		this.btnSearchPostedPV.UseVisualStyleBackColor = true;
		this.TabSupplierPosting.Controls.Add(this.GroupBox21);
		this.TabSupplierPosting.Controls.Add(this.GroupBox17);
		System.Windows.Forms.TabPage tabSupplierPosting = this.TabSupplierPosting;
		location = new System.Drawing.Point(4, 22);
		tabSupplierPosting.Location = location;
		this.TabSupplierPosting.Name = "TabSupplierPosting";
		System.Windows.Forms.TabPage tabSupplierPosting2 = this.TabSupplierPosting;
		size = new System.Drawing.Size(1260, 519);
		tabSupplierPosting2.Size = size;
		this.TabSupplierPosting.TabIndex = 4;
		this.TabSupplierPosting.Text = "Post Supplier Vouchers";
		this.TabSupplierPosting.UseVisualStyleBackColor = true;
		this.GroupBox21.Controls.Add(this.UiCtrlGridBar5);
		this.GroupBox21.Controls.Add(this.grdPostSupplierV);
		this.GroupBox21.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox33 = this.GroupBox21;
		location = new System.Drawing.Point(3, 240);
		groupBox33.Location = location;
		this.GroupBox21.Name = "GroupBox21";
		System.Windows.Forms.GroupBox groupBox34 = this.GroupBox21;
		size = new System.Drawing.Size(1254, 276);
		groupBox34.Size = size;
		this.GroupBox21.TabIndex = 20;
		this.GroupBox21.TabStop = false;
		this.grdPostSupplierV.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdPostSupplierV.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPostSupplierV.EmptyRows = true;
		this.grdPostSupplierV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdPostSupplierV.GroupByBoxVisible = false;
		this.grdPostSupplierV.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX13 = this.grdPostSupplierV;
		location = new System.Drawing.Point(6, 40);
		gridEX13.Location = location;
		this.grdPostSupplierV.Name = "grdPostSupplierV";
		this.grdPostSupplierV.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX14 = this.grdPostSupplierV;
		size = new System.Drawing.Size(1242, 234);
		gridEX14.Size = size;
		this.grdPostSupplierV.TabIndex = 1;
		this.grdPostSupplierV.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdPostSupplierV.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox17.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox17.Controls.Add(this.GroupBox18);
		this.GroupBox17.Controls.Add(this.btnGenerateSupplierVoucher);
		this.GroupBox17.Controls.Add(this.GroupBox19);
		this.GroupBox17.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox35 = this.GroupBox17;
		location = new System.Drawing.Point(3, 3);
		groupBox35.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox36 = this.GroupBox17;
		size = new System.Drawing.Size(1254, 235);
		groupBox36.Size = size;
		this.GroupBox17.TabIndex = 2;
		this.GroupBox17.TabStop = false;
		this.GroupBox17.Text = "Filter Criteria";
		this.GroupBox18.Controls.Add(this.dtSupplierFrom);
		System.Windows.Forms.GroupBox groupBox37 = this.GroupBox18;
		location = new System.Drawing.Point(12, 26);
		groupBox37.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox38 = this.GroupBox18;
		size = new System.Drawing.Size(219, 53);
		groupBox38.Size = size;
		this.GroupBox18.TabIndex = 0;
		this.GroupBox18.TabStop = false;
		this.GroupBox18.Text = "Supplier Payment From";
		this.dtSupplierFrom.CustomFormat = "dd-MMM-yyyy hh:mm:ss tt";
		this.dtSupplierFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker17 = this.dtSupplierFrom;
		location = new System.Drawing.Point(12, 20);
		dateTimePicker17.Location = location;
		this.dtSupplierFrom.Name = "dtSupplierFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker18 = this.dtSupplierFrom;
		size = new System.Drawing.Size(198, 21);
		dateTimePicker18.Size = size;
		this.dtSupplierFrom.TabIndex = 0;
		System.Windows.Forms.Button button11 = this.btnGenerateSupplierVoucher;
		location = new System.Drawing.Point(89, 144);
		button11.Location = location;
		this.btnGenerateSupplierVoucher.Name = "btnGenerateSupplierVoucher";
		System.Windows.Forms.Button button12 = this.btnGenerateSupplierVoucher;
		size = new System.Drawing.Size(139, 30);
		button12.Size = size;
		this.btnGenerateSupplierVoucher.TabIndex = 2;
		this.btnGenerateSupplierVoucher.Text = "Generate >>>>";
		this.btnGenerateSupplierVoucher.UseVisualStyleBackColor = true;
		this.GroupBox19.Controls.Add(this.dtSupplierTo);
		System.Windows.Forms.GroupBox groupBox39 = this.GroupBox19;
		location = new System.Drawing.Point(12, 81);
		groupBox39.Location = location;
		this.GroupBox19.Name = "GroupBox19";
		System.Windows.Forms.GroupBox groupBox40 = this.GroupBox19;
		size = new System.Drawing.Size(219, 53);
		groupBox40.Size = size;
		this.GroupBox19.TabIndex = 1;
		this.GroupBox19.TabStop = false;
		this.GroupBox19.Text = "Supplier Payment Upto";
		this.dtSupplierTo.CustomFormat = "dd-MMM-yyyy hh:mm:ss tt";
		this.dtSupplierTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker19 = this.dtSupplierTo;
		location = new System.Drawing.Point(12, 20);
		dateTimePicker19.Location = location;
		this.dtSupplierTo.Name = "dtSupplierTo";
		System.Windows.Forms.DateTimePicker dateTimePicker20 = this.dtSupplierTo;
		size = new System.Drawing.Size(198, 21);
		dateTimePicker20.Size = size;
		this.dtSupplierTo.TabIndex = 0;
		this.TabSupplierSearch.Controls.Add(this.GroupBox25);
		this.TabSupplierSearch.Controls.Add(this.GroupBox22);
		System.Windows.Forms.TabPage tabSupplierSearch = this.TabSupplierSearch;
		location = new System.Drawing.Point(4, 22);
		tabSupplierSearch.Location = location;
		this.TabSupplierSearch.Name = "TabSupplierSearch";
		System.Windows.Forms.TabPage tabSupplierSearch2 = this.TabSupplierSearch;
		size = new System.Drawing.Size(1260, 519);
		tabSupplierSearch2.Size = size;
		this.TabSupplierSearch.TabIndex = 5;
		this.TabSupplierSearch.Text = "Search Supplier Vouchers";
		this.TabSupplierSearch.UseVisualStyleBackColor = true;
		this.GroupBox25.Controls.Add(this.UiCtrlGridBar6);
		this.GroupBox25.Controls.Add(this.grdSearchSupplierV);
		this.GroupBox25.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox41 = this.GroupBox25;
		location = new System.Drawing.Point(3, 240);
		groupBox41.Location = location;
		this.GroupBox25.Name = "GroupBox25";
		System.Windows.Forms.GroupBox groupBox42 = this.GroupBox25;
		size = new System.Drawing.Size(1254, 276);
		groupBox42.Size = size;
		this.GroupBox25.TabIndex = 21;
		this.GroupBox25.TabStop = false;
		this.grdSearchSupplierV.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSearchSupplierV.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSearchSupplierV.EmptyRows = true;
		this.grdSearchSupplierV.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSearchSupplierV.GroupByBoxVisible = false;
		this.grdSearchSupplierV.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX15 = this.grdSearchSupplierV;
		location = new System.Drawing.Point(6, 40);
		gridEX15.Location = location;
		this.grdSearchSupplierV.Name = "grdSearchSupplierV";
		this.grdSearchSupplierV.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX16 = this.grdSearchSupplierV;
		size = new System.Drawing.Size(1242, 234);
		gridEX16.Size = size;
		this.grdSearchSupplierV.TabIndex = 1;
		this.grdSearchSupplierV.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSearchSupplierV.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox22.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox22.Controls.Add(this.GroupBox23);
		this.GroupBox22.Controls.Add(this.btnGenerateSupplierSearchVoucher);
		this.GroupBox22.Controls.Add(this.GroupBox24);
		this.GroupBox22.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox43 = this.GroupBox22;
		location = new System.Drawing.Point(3, 3);
		groupBox43.Location = location;
		this.GroupBox22.Name = "GroupBox22";
		System.Windows.Forms.GroupBox groupBox44 = this.GroupBox22;
		size = new System.Drawing.Size(1254, 235);
		groupBox44.Size = size;
		this.GroupBox22.TabIndex = 3;
		this.GroupBox22.TabStop = false;
		this.GroupBox22.Text = "Filter Criteria";
		this.GroupBox23.Controls.Add(this.dtSupplierSearchFrom);
		System.Windows.Forms.GroupBox groupBox45 = this.GroupBox23;
		location = new System.Drawing.Point(12, 26);
		groupBox45.Location = location;
		this.GroupBox23.Name = "GroupBox23";
		System.Windows.Forms.GroupBox groupBox46 = this.GroupBox23;
		size = new System.Drawing.Size(219, 53);
		groupBox46.Size = size;
		this.GroupBox23.TabIndex = 0;
		this.GroupBox23.TabStop = false;
		this.GroupBox23.Text = "Supplier Voucher Posted From";
		this.dtSupplierSearchFrom.CustomFormat = "dd-MMM-yyyy hh:mm:ss tt";
		this.dtSupplierSearchFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker21 = this.dtSupplierSearchFrom;
		location = new System.Drawing.Point(12, 20);
		dateTimePicker21.Location = location;
		this.dtSupplierSearchFrom.Name = "dtSupplierSearchFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker22 = this.dtSupplierSearchFrom;
		size = new System.Drawing.Size(198, 21);
		dateTimePicker22.Size = size;
		this.dtSupplierSearchFrom.TabIndex = 0;
		System.Windows.Forms.Button button13 = this.btnGenerateSupplierSearchVoucher;
		location = new System.Drawing.Point(89, 144);
		button13.Location = location;
		this.btnGenerateSupplierSearchVoucher.Name = "btnGenerateSupplierSearchVoucher";
		System.Windows.Forms.Button button14 = this.btnGenerateSupplierSearchVoucher;
		size = new System.Drawing.Size(139, 30);
		button14.Size = size;
		this.btnGenerateSupplierSearchVoucher.TabIndex = 2;
		this.btnGenerateSupplierSearchVoucher.Text = "Generate >>>>";
		this.btnGenerateSupplierSearchVoucher.UseVisualStyleBackColor = true;
		this.GroupBox24.Controls.Add(this.dtSupplierSearchTo);
		System.Windows.Forms.GroupBox groupBox47 = this.GroupBox24;
		location = new System.Drawing.Point(12, 81);
		groupBox47.Location = location;
		this.GroupBox24.Name = "GroupBox24";
		System.Windows.Forms.GroupBox groupBox48 = this.GroupBox24;
		size = new System.Drawing.Size(219, 53);
		groupBox48.Size = size;
		this.GroupBox24.TabIndex = 1;
		this.GroupBox24.TabStop = false;
		this.GroupBox24.Text = "Supplier Voucher Posted Upto";
		this.dtSupplierSearchTo.CustomFormat = "dd-MMM-yyyy hh:mm:ss tt";
		this.dtSupplierSearchTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker23 = this.dtSupplierSearchTo;
		location = new System.Drawing.Point(12, 20);
		dateTimePicker23.Location = location;
		this.dtSupplierSearchTo.Name = "dtSupplierSearchTo";
		System.Windows.Forms.DateTimePicker dateTimePicker24 = this.dtSupplierSearchTo;
		size = new System.Drawing.Size(198, 21);
		dateTimePicker24.Size = size;
		this.dtSupplierSearchTo.TabIndex = 0;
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
		location = new System.Drawing.Point(5, 549);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1264, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(1189, 2);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnFirst;
		location = new System.Drawing.Point(6, 0);
		button17.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnCancel;
		location = new System.Drawing.Point(634, 0);
		button19.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button20 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		location = new System.Drawing.Point(60, 0);
		button21.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnDelete;
		location = new System.Drawing.Point(580, 0);
		button23.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button24 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNext;
		location = new System.Drawing.Point(114, 0);
		button25.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button26 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnUpdate;
		location = new System.Drawing.Point(526, 0);
		button27.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button28 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnLast;
		location = new System.Drawing.Point(168, 0);
		button29.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button30 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnSave;
		location = new System.Drawing.Point(472, 0);
		button31.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button32 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnNew;
		location = new System.Drawing.Point(418, 0);
		button33.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button34 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.GroupBox groupBox49 = this.GroupBox7;
		location = new System.Drawing.Point(340, 94);
		groupBox49.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox50 = this.GroupBox7;
		size = new System.Drawing.Size(194, 53);
		groupBox50.Size = size;
		this.GroupBox7.TabIndex = 15;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Closing From";
		System.Windows.Forms.Button button35 = this.btnGenerate;
		location = new System.Drawing.Point(340, 166);
		button35.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button36 = this.btnGenerate;
		size = new System.Drawing.Size(148, 29);
		button36.Size = size;
		this.btnGenerate.TabIndex = 14;
		this.btnGenerate.Text = "Generate >>>>";
		this.btnGenerate.UseVisualStyleBackColor = true;
		System.Windows.Forms.GroupBox groupBox51 = this.grpBoxDateRange;
		location = new System.Drawing.Point(340, 32);
		groupBox51.Location = location;
		this.grpBoxDateRange.Name = "grpBoxDateRange";
		System.Windows.Forms.GroupBox groupBox52 = this.grpBoxDateRange;
		size = new System.Drawing.Size(194, 53);
		groupBox52.Size = size;
		this.grpBoxDateRange.TabIndex = 7;
		this.grpBoxDateRange.TabStop = false;
		this.grpBoxDateRange.Text = "Voucher Posting Date";
		this.GroupBox6.Controls.Add(this.optAll);
		this.GroupBox6.Controls.Add(this.optTopMost);
		System.Windows.Forms.GroupBox groupBox53 = this.GroupBox6;
		location = new System.Drawing.Point(294, 82);
		groupBox53.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox54 = this.GroupBox6;
		size = new System.Drawing.Size(194, 66);
		groupBox54.Size = size;
		this.GroupBox6.TabIndex = 15;
		this.GroupBox6.TabStop = false;
		this.optAll.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton13 = this.optAll;
		location = new System.Drawing.Point(19, 43);
		radioButton13.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton14 = this.optAll;
		size = new System.Drawing.Size(36, 17);
		radioButton14.Size = size;
		this.optAll.TabIndex = 1;
		this.optAll.TabStop = true;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		this.optTopMost.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optTopMost;
		location = new System.Drawing.Point(19, 20);
		radioButton15.Location = location;
		this.optTopMost.Name = "optTopMost";
		System.Windows.Forms.RadioButton radioButton16 = this.optTopMost;
		size = new System.Drawing.Size(70, 17);
		radioButton16.Size = size;
		this.optTopMost.TabIndex = 0;
		this.optTopMost.TabStop = true;
		this.optTopMost.Text = "Top Most";
		this.optTopMost.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.Button12;
		location = new System.Drawing.Point(294, 160);
		button37.Location = location;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button38 = this.Button12;
		size = new System.Drawing.Size(120, 29);
		button38.Size = size;
		this.Button12.TabIndex = 14;
		this.Button12.Text = "Search >>>>";
		this.Button12.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.DateTimePicker4);
		System.Windows.Forms.GroupBox groupBox55 = this.GroupBox8;
		location = new System.Drawing.Point(294, 27);
		groupBox55.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox56 = this.GroupBox8;
		size = new System.Drawing.Size(194, 53);
		groupBox56.Size = size;
		this.GroupBox8.TabIndex = 7;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "From Date";
		this.DateTimePicker4.CustomFormat = "dd-MMM-yyyy";
		this.DateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker25 = this.DateTimePicker4;
		location = new System.Drawing.Point(15, 20);
		dateTimePicker25.Location = location;
		this.DateTimePicker4.Name = "DateTimePicker4";
		System.Windows.Forms.DateTimePicker dateTimePicker26 = this.DateTimePicker4;
		size = new System.Drawing.Size(167, 20);
		dateTimePicker26.Size = size;
		this.DateTimePicker4.TabIndex = 0;
		this.RadioButton3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton17 = this.RadioButton3;
		location = new System.Drawing.Point(118, 20);
		radioButton17.Location = location;
		this.RadioButton3.Name = "RadioButton3";
		System.Windows.Forms.RadioButton radioButton18 = this.RadioButton3;
		size = new System.Drawing.Size(36, 17);
		radioButton18.Size = size;
		this.RadioButton3.TabIndex = 1;
		this.RadioButton3.Text = "All";
		this.RadioButton3.UseVisualStyleBackColor = true;
		this.RadioButton4.AutoSize = true;
		this.RadioButton4.Checked = true;
		System.Windows.Forms.RadioButton radioButton19 = this.RadioButton4;
		location = new System.Drawing.Point(19, 20);
		radioButton19.Location = location;
		this.RadioButton4.Name = "RadioButton4";
		System.Windows.Forms.RadioButton radioButton20 = this.RadioButton4;
		size = new System.Drawing.Size(70, 17);
		radioButton20.Size = size;
		this.RadioButton4.TabIndex = 0;
		this.RadioButton4.TabStop = true;
		this.RadioButton4.Text = "Top Most";
		this.RadioButton4.UseVisualStyleBackColor = true;
		this.RadioButton5.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton21 = this.RadioButton5;
		location = new System.Drawing.Point(118, 20);
		radioButton21.Location = location;
		this.RadioButton5.Name = "RadioButton5";
		System.Windows.Forms.RadioButton radioButton22 = this.RadioButton5;
		size = new System.Drawing.Size(93, 17);
		radioButton22.Size = size;
		this.RadioButton5.TabIndex = 3;
		this.RadioButton5.Text = "Shop Voucher";
		this.RadioButton5.UseVisualStyleBackColor = true;
		this.RadioButton6.AutoSize = true;
		this.RadioButton6.Checked = true;
		System.Windows.Forms.RadioButton radioButton23 = this.RadioButton6;
		location = new System.Drawing.Point(12, 20);
		radioButton23.Location = location;
		this.RadioButton6.Name = "RadioButton6";
		System.Windows.Forms.RadioButton radioButton24 = this.RadioButton6;
		size = new System.Drawing.Size(87, 17);
		radioButton24.Size = size;
		this.RadioButton6.TabIndex = 2;
		this.RadioButton6.TabStop = true;
		this.RadioButton6.Text = "Shop Closing";
		this.RadioButton6.UseVisualStyleBackColor = true;
		this.DateTimePicker5.CustomFormat = "dd-MMM-yyyy";
		this.DateTimePicker5.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker27 = this.DateTimePicker5;
		location = new System.Drawing.Point(12, 49);
		dateTimePicker27.Location = location;
		this.DateTimePicker5.Name = "DateTimePicker5";
		System.Windows.Forms.DateTimePicker dateTimePicker28 = this.DateTimePicker5;
		size = new System.Drawing.Size(198, 20);
		dateTimePicker28.Size = size;
		this.DateTimePicker5.TabIndex = 0;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 8);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdPendingClosings;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1242, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(10, 15);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(302, 215);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 13);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1238, 28);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 0;
		this.UiCtrlGridBar2.TabStop = false;
		this.lstSearchShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSearchShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSearchShops.BackColor = System.Drawing.Color.Transparent;
		this.lstSearchShops.disableWhenChecked = false;
		this.lstSearchShops.FBREnabled = false;
		this.lstSearchShops.HeadingLabelName = null;
		this.lstSearchShops.HeadingText = "Shop Info";
		Candela.uiListControl obj3 = this.lstSearchShops;
		location = new System.Drawing.Point(6, 15);
		obj3.Location = location;
		this.lstSearchShops.Name = "lstSearchShops";
		this.lstSearchShops.OnlyActiveShops = false;
		this.lstSearchShops.OnlyReplicatedShops = false;
		this.lstSearchShops.ShopOwnerID = null;
		this.lstSearchShops.ShowAddNewButton = false;
		this.lstSearchShops.ShowFilterButton = true;
		this.lstSearchShops.ShowInverse = true;
		this.lstSearchShops.ShowMagnifierButton = false;
		this.lstSearchShops.ShowNoCheck = false;
		this.lstSearchShops.ShowResetAllButton = false;
		this.lstSearchShops.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstSearchShops;
		size = new System.Drawing.Size(306, 213);
		obj4.Size = size;
		this.lstSearchShops.TabIndex = 0;
		this.lstSearchShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 8);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdPostPurchaseV;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(1242, 28);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 0;
		this.UiCtrlGridBar3.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar8 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(6, 13);
		uiCtrlGridBar8.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.grdSearchPostedPV;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar9 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(1238, 28);
		uiCtrlGridBar9.Size = size;
		this.UiCtrlGridBar4.TabIndex = 0;
		this.UiCtrlGridBar4.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar10 = this.UiCtrlGridBar5;
		location = new System.Drawing.Point(6, 8);
		uiCtrlGridBar10.Location = location;
		this.UiCtrlGridBar5.MyGrid = this.grdPostSupplierV;
		this.UiCtrlGridBar5.Name = "UiCtrlGridBar5";
		Candela.uiCtrlGridBar uiCtrlGridBar11 = this.UiCtrlGridBar5;
		size = new System.Drawing.Size(1242, 28);
		uiCtrlGridBar11.Size = size;
		this.UiCtrlGridBar5.TabIndex = 0;
		this.UiCtrlGridBar5.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar12 = this.UiCtrlGridBar6;
		location = new System.Drawing.Point(6, 8);
		uiCtrlGridBar12.Location = location;
		this.UiCtrlGridBar6.MyGrid = this.grdSearchSupplierV;
		this.UiCtrlGridBar6.Name = "UiCtrlGridBar6";
		Candela.uiCtrlGridBar uiCtrlGridBar13 = this.UiCtrlGridBar6;
		size = new System.Drawing.Size(1242, 28);
		uiCtrlGridBar13.Size = size;
		this.UiCtrlGridBar6.TabIndex = 0;
		this.UiCtrlGridBar6.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1279, 746);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopClosingVoucher);
		this.KeyPreview = true;
		this.Name = "frmShopVoucherGeneration";
		this.Text = "Shop Closing Voucher Generation";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX2).EndInit();
		this.TabShopClosingVoucher.ResumeLayout(false);
		this.TabVoucherPosting.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdPendingClosings).EndInit();
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.TabSearch.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.TPPurchaseVPosting.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdPostPurchaseV).EndInit();
		this.grpPostPurchaseV.ResumeLayout(false);
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox15.ResumeLayout(false);
		this.PGSearchPurchase.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSearchPostedPV).EndInit();
		this.GroupBox16.ResumeLayout(false);
		this.GroupBox20.ResumeLayout(false);
		this.GroupBox20.PerformLayout();
		this.TabSupplierPosting.ResumeLayout(false);
		this.GroupBox21.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdPostSupplierV).EndInit();
		this.GroupBox17.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		this.GroupBox19.ResumeLayout(false);
		this.TabSupplierSearch.ResumeLayout(false);
		this.GroupBox25.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSearchSupplierV).EndInit();
		this.GroupBox22.ResumeLayout(false);
		this.GroupBox23.ResumeLayout(false);
		this.GroupBox24.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmShopVoucherGeneration_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					btnDelete_Click(null, null);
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

	private void frmShopVoucherGeneration_Load(object sender, EventArgs e)
	{
		try
		{
			Label3.Visible = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillShops();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			dtPurchaseFrom.Value = GetFromDateForVPosting();
			dtPurchaseTo.Value = GetLastGRNPostingDate();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DateTime GetLastGRNPostingDate(SqlTransaction trans = null)
	{
		string text = "";
		DateTime result = default(DateTime);
		try
		{
			text = "SELECT top 1 Posting_Date [Posting Date] FROM tblGRNPosting order by GRN_CostPosting_ID desc";
			SqlDataReader sqlDataReader = ((trans == null) ? SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null) : SQLHelper.ExecuteReader(trans, CommandType.Text, text, null));
			DateTime dateTime = default(DateTime);
			if (!sqlDataReader.HasRows)
			{
				dateTime = ((trans == null) ? CBOCollectionDAL.GetServerDateTime() : CBOCollectionDAL.GetCurrentDateTime(trans));
			}
			else
			{
				while (sqlDataReader.Read())
				{
					dateTime = ((sqlDataReader["Posting Date"] == null) ? ((trans == null) ? CBOCollectionDAL.GetServerDateTime() : CBOCollectionDAL.GetCurrentDateTime(trans)) : Conversions.ToDate(sqlDataReader["Posting Date"]));
				}
			}
			if (mobjControlList["AllowPosting"] == null)
			{
				dtPurchaseTo.MaxDate = dateTime;
				dtPurchaseTo.KeyDown -= ModUtlGlobalFunctions.Dtp_KeyDown;
			}
			else
			{
				dtPurchaseTo.MaxDate = DateTime.ParseExact("12/31/9998", "dd/mm/yyyy", DateTimeFormatInfo.InvariantInfo);
			}
			result = dateTime;
			return result;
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
			text = null;
		}
		return result;
	}

	private bool GRNPostingExists()
	{
		string text = "";
		bool flag = false;
		bool result = default(bool);
		try
		{
			text = "SELECT top 1 Posting_Date [Posting Date] FROM tblGRNPosting order by GRN_CostPosting_ID desc";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					flag = sqlDataReader["Posting Date"] != null;
				}
			}
			else
			{
				flag = false;
			}
			result = flag;
			return result;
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
			text = null;
		}
		return result;
	}

	private DateTime GetFromDateForVPosting(SqlTransaction trans = null)
	{
		string text = "";
		DateTime result = default(DateTime);
		try
		{
			dtPurchaseFrom.Enabled = true;
			text = "select top 1 purchase_Date as  LastVPosted from tblPurchaseVoucherPosted order by Purchase_date asc";
			DateTime dateTime;
			try
			{
				dateTime = ((trans == null) ? Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null)) : Conversions.ToDate(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
				if (DateTime.Compare(dateTime, Conversions.ToDate("#12:00:00 AM#")) != 0)
				{
					dtPurchaseFrom.Enabled = false;
					goto end_IL_001e;
				}
				dateTime = ((trans == null) ? CBOCollectionDAL.GetServerDateTime() : CBOCollectionDAL.GetCurrentDateTime(trans)).AddYears(-1);
				dtPurchaseFrom.Enabled = true;
				result = dateTime;
				goto end_IL_0009;
				end_IL_001e:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dateTime = ((trans == null) ? CBOCollectionDAL.GetServerDateTime() : CBOCollectionDAL.GetCurrentDateTime(trans)).AddYears(-1);
				dtPurchaseFrom.Enabled = true;
				result = dateTime;
				ProjectData.ClearProjectError();
				goto end_IL_0009;
			}
			text = "select top 1 invoice_date from tblsupplierinvoice where (voucher_code1 is null or voucher_code1='')  and invoice_date>'" + Conversions.ToString(dateTime) + "' and invoice_no<>'ClosingInv' and invoice_amount<>0  order by invoice_date asc ";
			DateTime? dateTime2;
			DateTime? dateTime3 = default(DateTime?);
			if (trans != null)
			{
				object obj = SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null);
				dateTime2 = ((obj != null) ? ((DateTime?)obj) : dateTime3);
			}
			else
			{
				object obj2 = SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null);
				dateTime2 = ((obj2 != null) ? ((DateTime?)obj2) : dateTime3);
			}
			text = "select top 1 return_date  from tblsupppurchasereturn where (voucher_code is null or voucher_code='')  and return_date>'" + Conversions.ToString(dateTime) + "' order by return_date asc ";
			DateTime? dateTime4;
			if (trans != null)
			{
				object obj3 = SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null);
				dateTime4 = ((obj3 != null) ? ((DateTime?)obj3) : dateTime3);
			}
			else
			{
				object obj4 = SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null);
				dateTime4 = ((obj4 != null) ? ((DateTime?)obj4) : dateTime3);
			}
			if (dateTime2.HasValue)
			{
				dateTime = (DateTime)dateTime2;
			}
			if ((dateTime2.HasValue && dateTime4.HasValue) ? true : false)
			{
				DateTime t = Conversions.ToDate("#12:00:00 AM#");
				bool? flag;
				if (!dateTime4.HasValue)
				{
					flag = null;
				}
				else
				{
					bool? flag2 = DateTime.Compare(dateTime4.GetValueOrDefault(), t) != 0;
					flag = flag2;
				}
				bool? flag3 = flag;
				if ((flag3 == true && DateTime.Compare(dateTime4.Value, dateTime2.Value) < 0) ? true : false)
				{
					dateTime = (DateTime)dateTime4;
				}
			}
			else if ((dateTime4.HasValue && !dateTime2.HasValue) ? true : false)
			{
				dateTime = (DateTime)dateTime4;
			}
			if ((!dateTime2.HasValue && !dateTime4.HasValue) ? true : false)
			{
				text = "select top 1 case When purchase_Date is not null then Purchase_date Else Getdate() End as  LastVPosted from tblPurchaseVoucherPosted order by Purchase_date desc";
				dateTime = ((trans == null) ? Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null)) : Conversions.ToDate(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			}
			result = dateTime;
			end_IL_0009:;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			text = null;
		}
		return result;
	}

	private DateTime GetFromDateForSupplierPosting()
	{
		string text = "";
		DateTime result = default(DateTime);
		try
		{
			dtPurchaseFrom.Enabled = true;
			text = " DECLARE @IsVoucherPostingExists nvarchar(max)  select @IsVoucherPostingExists = count(*) from tblSupplierPayments where Voucher_Code is not null AND len(Voucher_Code)>0 and shop_id <>-99 if @IsVoucherPostingExists > 0  begin  SELECT top 1 tblSupplierAccounts.tranaction_date FROM tblSupplierAccounts  INNER JOIN tblSupplierPayments ON supplier_payment_id=transaction_id  WHERE tblSupplierAccounts.transaction_type='Payment' and tblSupplierAccounts.shop_id <> -99 and tblSupplierPayments.payment_type_id=3 and tblSupplierPayments.voucher_code is not null  order by tblSupplierAccounts.tranaction_date asc  End  else  begin  SELECT top 1 tblSupplierAccounts.tranaction_date FROM tblSupplierAccounts  INNER JOIN tblSupplierPayments ON supplier_payment_id=transaction_id  WHERE tblSupplierAccounts.transaction_type='Payment' and tblSupplierAccounts.shop_id <> -99 and tblSupplierPayments.payment_type_id=3  order by tblSupplierAccounts.tranaction_date asc End ";
			DateTime dateTime;
			try
			{
				dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
				if (DateTime.Compare(dateTime, Conversions.ToDate("#12:00:00 AM#")) != 0)
				{
					dtSupplierFrom.Enabled = false;
					goto end_IL_001e;
				}
				dateTime = CBOCollectionDAL.GetServerDateTime().AddYears(-1);
				dtSupplierFrom.Enabled = true;
				result = dateTime;
				goto end_IL_0009;
				end_IL_001e:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dateTime = CBOCollectionDAL.GetServerDateTime().AddYears(-1);
				dtSupplierFrom.Enabled = true;
				result = dateTime;
				ProjectData.ClearProjectError();
				goto end_IL_0009;
			}
			result = dateTime;
			end_IL_0009:;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			text = null;
		}
		return result;
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdPendingClosings.RootTable.Columns[0].Width = 40;
			grdPendingClosings.RootTable.Columns[1].Visible = false;
			grdPendingClosings.RootTable.Columns[8].Visible = false;
			grdPendingClosings.RootTable.Columns[2].Width = 100;
			grdPendingClosings.RootTable.Columns[3].Width = 140;
			grdPendingClosings.RootTable.Columns[4].Width = 185;
			grdPendingClosings.RootTable.Columns[5].Width = 185;
			grdPendingClosings.RootTable.Columns[6].Width = 100;
			grdPendingClosings.RootTable.Columns[7].Width = 425;
			grdPendingClosings.RootTable.Columns[7].EditType = EditType.TextBox;
			grdPendingClosings.AllowEdit = InheritableBoolean.True;
			foreach (GridEXColumn column in grdPendingClosings.RootTable.Columns)
			{
				if (column.Index != 7)
				{
					column.EditType = EditType.NoEdit;
				}
			}
			ApplyGridCaptions(Name, "grdAllRecords", grdPendingClosings);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyGridCaptions(string FormName, string grdName, GridEX grd, string KeyString = "")
	{
		foreach (GridEXColumn column in grd.RootTable.Columns)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Type.ToString(), "System.DateTime", TextCompare: false) == 0)
			{
				column.FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				column.HeaderAlignment = TextAlignment.Far;
				column.TextAlignment = TextAlignment.Far;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Type.ToString(), "System.Double", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Type.ToString(), "System.Decimal", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Type.ToString(), "System.Integer", TextCompare: false) == 0))
			{
				column.HeaderAlignment = TextAlignment.Far;
				column.TextAlignment = TextAlignment.Far;
			}
		}
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Form Name] = '" + FormName + "' AND [Control Name] like '" + grdName + "%'");
		if (filterDataFromDataTable == null || filterDataFromDataTable.Count == 0)
		{
			return;
		}
		checked
		{
			int num = filterDataFromDataTable.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				foreach (GridEXColumn column2 in grd.RootTable.Columns)
				{
					if ((object)column2.Type == typeof(DateTime))
					{
						column2.FilterEditType = FilterEditType.CalendarCombo;
					}
					else
					{
						column2.FilterEditType = FilterEditType.TextBox;
					}
					column2.ButtonDisplayMode = CellButtonDisplayMode.Always;
					string[] array = (string[])NewLateBinding.LateGet(filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns["Control Name"].ColumnName], null, "Split", new object[1] { "." }, null, null, null);
					if (array.Length > 2)
					{
						array[1] = string.Join(".", array, 1, array.Length - 1);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column2.Key, array[1], TextCompare: false) == 0)
					{
						column2.Caption = filterDataFromDataTable[num2][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName].ToString();
						column2.HeaderStyle.Font = ModUtlVariables.gobjDefaultFontSettingForLables;
						break;
					}
				}
				num2++;
			}
			grd.Font = ModUtlVariables.gobjDefaultFontSettingForInput;
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SupplierPaymentIntegrationforStores").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 0, 1)))
			{
				TabShopClosingVoucher.TabPages.Remove(TabSupplierPosting);
				TabShopClosingVoucher.TabPages.Remove(TabSupplierSearch);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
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
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnCancel.Enabled = false;
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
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
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		ActivityLog activityLog = new ActivityLog();
		string empty = string.Empty;
		SqlTransaction sqlTransaction = default(SqlTransaction);
		bool result = default(bool);
		try
		{
			sqlConnection.Open();
			if (grdAllRecords.RecordCount > 0)
			{
				sqlTransaction = sqlConnection.BeginTransaction();
				if (string.IsNullOrEmpty(Condition))
				{
					num = Conversions.ToInteger(grdAllRecords.GetValue(0).ToString());
					num2 = Conversions.ToInteger(grdAllRecords.GetValue(1).ToString());
					num3 = Conversions.ToInteger(grdAllRecords.GetValue(4).ToString());
				}
				else
				{
					num = Conversions.ToInteger(Condition.Split(',')[0]);
					num2 = Conversions.ToInteger(Condition.Split(',')[1]);
					num3 = Conversions.ToInteger(Condition.Split(',')[2]);
				}
				IntegrationDAL integrationDAL = new IntegrationDAL();
				integrationDAL.ShopId = num2;
				string commandText = "Select isNull(voucherCode_ref,0) as Voucher_Code_lst From tblshopvouchergeneration where shop_id='" + Conversions.ToString(num2) + "' and Id='" + Conversions.ToString(num) + "'";
				empty = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				if (!integrationDAL.funDelDetailEntry(sqlTransaction, empty, ShopVoucherDel: true))
				{
					result = false;
					return result;
				}
				if (!integrationDAL.funDelMasterEntry(sqlTransaction, empty, ShopVoucherDel: true))
				{
					result = false;
					return result;
				}
				commandText = "Delete from tblShopVoucherGeneration where Id=" + Conversions.ToString(num) + " and Shop_Id=" + Conversions.ToString(num2) + " ";
				SqlTransaction trans = sqlTransaction;
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				activityLog.FormAction = "DELETE";
				activityLog.LogRef = Conversions.ToString(num);
				activityLog.RefType = "tblShopVoucherGeneration";
				SqlTransaction trans2 = sqlTransaction;
				string commandText3 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText3, null, ref RecrodAffected);
				commandText = "Update tblDefShopOpenBalance set Voucher_Code_lst = Null where shop_open_balance_id = " + Conversions.ToString(num3) + " and shop_id = " + Conversions.ToString(num2) + "";
				SqlTransaction trans3 = sqlTransaction;
				string commandText4 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText4, null, ref RecrodAffected);
				activityLog.FormAction = "DELETE";
				activityLog.LogRef = Conversions.ToString(num3);
				activityLog.RefType = "tblShopVoucherGeneration";
				SqlTransaction trans4 = sqlTransaction;
				string commandText5 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText5, null, ref RecrodAffected);
				sqlTransaction.Commit();
				SearchSavedVouchers();
				if (string.IsNullOrEmpty(Condition))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public bool DeletePV(string Condition = "")
	{
		int num = 0;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		ActivityLog activityLog = new ActivityLog();
		bool result = default(bool);
		try
		{
			grdSearchPostedPV.UpdateData();
			if (grdSearchPostedPV.RecordCount > 0)
			{
				GridEXRow[] checkedRows = grdSearchPostedPV.GetCheckedRows();
				GridEXRow[] array = checkedRows;
				SqlTransaction sqlTransaction = default(SqlTransaction);
				foreach (GridEXRow gridEXRow in array)
				{
					m_Voucher_Code1 = "";
					m_Voucher_Code2 = "";
					num = Conversions.ToInteger(gridEXRow.Cells[3].Value.ToString());
					string logRef = gridEXRow.Cells[7].Value.ToString().Trim();
					string text = gridEXRow.Cells[6].Value.ToString();
					string text2 = gridEXRow.Cells[2].Value.ToString();
					m_Voucher_Code1 = gridEXRow.Cells[11].Value.ToString();
					m_Voucher_Code2 = gridEXRow.Cells[12].Value.ToString();
					try
					{
						sqlConnection.Open();
						sqlTransaction = sqlConnection.BeginTransaction();
						int configuredGLCompany = GetConfiguredGLCompany(sqlTransaction, num);
						if (!funValidateGLFyear(sqlTransaction, Strings.Trim(m_Voucher_Code1), configuredGLCompany))
						{
							result = false;
							return result;
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(m_Voucher_Code1, "", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(m_Voucher_Code2, "", TextCompare: false) != 0) ? true : false)
						{
							m_Voucher_Code1 = m_Voucher_Code1 + "," + m_Voucher_Code2;
						}
						string[] array2 = m_Voucher_Code1.Split(',');
						string text3 = "";
						string[] array3 = array2;
						foreach (string str in array3)
						{
							text3 = text3 + "'" + Strings.Trim(str) + "',";
						}
						text3 = Strings.Left(text3, checked(text3.Length - 1));
						text3 = " (select voucher_id from tblglvoucher where voucher_code in (" + text3 + "))";
						string text4 = "Delete from TblGlVoucherDetail Where shop_id=" + Conversions.ToString(num) + "  and voucher_id in (" + text3 + ")";
						SqlTransaction trans = sqlTransaction;
						string commandText = text4;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
						text4 = "Delete from TblGlVoucher Where shop_id=" + Conversions.ToString(num) + "  and voucher_id in (" + text3 + ")";
						SqlTransaction trans2 = sqlTransaction;
						string commandText2 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
						text4 = "delete from tblpurchasevoucherposted  where Batch_No='" + text + "' and shop_id=" + Conversions.ToString(num) + " and Purchase_Type='" + text2 + "'";
						SqlTransaction trans3 = sqlTransaction;
						string commandText3 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
						activityLog.FormAction = "DELETE";
						activityLog.LogRef = logRef;
						activityLog.RefType = "tblpurchasevoucherposted";
						SqlTransaction trans4 = sqlTransaction;
						string commandText4 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText4, null, ref RecrodAffected);
						text4 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, EnumPurchaseType.Purchase.ToString(), TextCompare: false) != 0) ? ("Update tblsupppurchasereturn set voucher_code = '' where shop_id=" + Conversions.ToString(num) + "  and return_batchno='" + text + "'") : ("update tblsupplierinvoice set voucher_code1='',voucher_code2='' where shop_id=" + Conversions.ToString(num) + " and batch_no= '" + text + "'"));
						SqlTransaction trans5 = sqlTransaction;
						string commandText5 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans5, CommandType.Text, commandText5, null, ref RecrodAffected);
						activityLog.FormAction = "DELETE";
						activityLog.LogRef = logRef;
						Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, EnumPurchaseType.Purchase.ToString(), TextCompare: false) == 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(activityLog.RefType, "tblsupplierinvoice", TextCompare: false) == 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(activityLog.RefType, "tblsupppurchasereturn", TextCompare: false) == 0);
						SqlTransaction trans6 = sqlTransaction;
						string commandText6 = text4;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans6, CommandType.Text, commandText6, null, ref RecrodAffected);
						sqlTransaction.Commit();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						sqlTransaction.Rollback();
						throw ex2;
					}
					finally
					{
						sqlConnection.Close();
					}
				}
				SearchSavedPVVouchers();
			}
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
		return result;
	}

	public bool DeleteSV(string Condition = "")
	{
		int num = 0;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		ActivityLog activityLog = new ActivityLog();
		bool result = default(bool);
		try
		{
			grdSearchSupplierV.UpdateData();
			if (grdSearchSupplierV.RecordCount > 0)
			{
				GridEXRow[] checkedRows = grdSearchSupplierV.GetCheckedRows();
				GridEXRow[] array = checkedRows;
				SqlTransaction sqlTransaction = default(SqlTransaction);
				foreach (GridEXRow gridEXRow in array)
				{
					string text = gridEXRow.Cells[1].Value.ToString();
					num = Conversions.ToInteger(gridEXRow.Cells[5].Value.ToString());
					m_Voucher_Code1 = gridEXRow.Cells[12].Value.ToString();
					string text2 = gridEXRow.Cells[2].Value.ToString();
					try
					{
						sqlConnection.Open();
						sqlTransaction = sqlConnection.BeginTransaction();
						int configuredGLCompany = GetConfiguredGLCompany(sqlTransaction, num);
						if (!funValidateGLFyear(sqlTransaction, Strings.Trim(m_Voucher_Code1), configuredGLCompany))
						{
							result = false;
							return result;
						}
						string text3 = "Delete from TblGlVoucherDetail Where shop_id=" + Conversions.ToString(num) + "  and voucher_id = (select voucher_id from tblglvoucher where voucher_code = '" + m_Voucher_Code1 + "')";
						SqlTransaction trans = sqlTransaction;
						string commandText = text3;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
						text3 = "Delete from TblGlVoucher Where shop_id=" + Conversions.ToString(num) + "  and voucher_id = (select voucher_id from tblglvoucher where voucher_code = '" + m_Voucher_Code1 + "')";
						SqlTransaction trans2 = sqlTransaction;
						string commandText2 = text3;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
						text3 = "delete from tblSuppliervoucherposted where Id='" + text + "'";
						SqlTransaction trans3 = sqlTransaction;
						string commandText3 = text3;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
						text3 = "Update tblSupplierPayments set Voucher_Code = '' where shop_id=" + Conversions.ToString(num) + " and supplier_payment_id=" + text2;
						SqlTransaction trans4 = sqlTransaction;
						string commandText4 = text3;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText4, null, ref RecrodAffected);
						sqlTransaction.Commit();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						sqlTransaction.Rollback();
						throw ex2;
					}
					finally
					{
						sqlConnection.Close();
					}
				}
			}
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
		return result;
	}

	public bool funValidateGLFyear(SqlTransaction trans, string vouchercode, int locationId)
	{
		bool result;
		try
		{
			string commandText = "select status from tblGlDefFinancialYearstatus where financial_year_id = (select finiancial_year_id from tblGlVoucher where voucher_code='" + vouchercode + "') and location_id=" + Conversions.ToString(locationId) + "";
			string left = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Closed", TextCompare: false) == 0)
			{
				Interaction.MsgBox("This voucher belongs to a closed GL financial year", MsgBoxStyle.Critical);
				result = false;
			}
			else
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillShops()
	{
		try
		{
			lstShopInfo.ListItem.ValueMember = "ShopId";
			lstShopInfo.ListItem.DisplayMember = "ShopName";
			lstShopInfo.ListItem.DataSource = ReadShops(onyActive: true);
			lstSearchShops.ListItem.ValueMember = "ShopId";
			lstSearchShops.ListItem.DisplayMember = "ShopName";
			lstSearchShops.ListItem.DataSource = ReadShops();
			if (ReadShops().Rows.Count < 1)
			{
				btnGenerateVouchers.Enabled = false;
				btnSearch.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable ReadShops(bool onyActive = false)
	{
		string text = "";
		DAL.DALReports dALReports = new DAL.DALReports();
		string empty = string.Empty;
		DataTable result = default(DataTable);
		try
		{
			text = "SELECT  distinct dbo.tblDefShops.shop_name as ShopName, dbo.tblDefShops.shop_code as ShopCode, dbo.tblDefShops.shop_id as ShopId  FROM  dbo.tblDefShops INNER JOIN dbo.tblShopConfiguration ON  dbo.tblDefShops.shop_id = dbo.tblShopConfiguration.shop_id  where config_name='isGLIntegratedForShop' and config_value='True'";
			if (onyActive)
			{
				text += " and Closing_date is null ";
			}
			DataTable dataTable = dALReports.GetDataTable(text);
			result = dataTable;
			return result;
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
			DataTable dataTable = null;
			text = null;
			dALReports = null;
		}
		return result;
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		int num = 0;
		bool flag = false;
		string text = "";
		Cursor = Cursors.WaitCursor;
		checked
		{
			bool result = default(bool);
			try
			{
				if (TabShopClosingVoucher.SelectedIndex == 0)
				{
					if ((grdPendingClosings.DataSource != null && grdPendingClosings.RecordCount > 0) ? true : false)
					{
						GridEXRow[] rows = grdPendingClosings.GetRows();
						int num2 = 0;
						while (true)
						{
							if (num2 < rows.Length)
							{
								GridEXRow gridEXRow = rows[num2];
								string[] array = gridEXRow.Cells["strShopClosingInfo"].Text.Trim().Split(',');
								if (array.Length > 0)
								{
									string[] array2 = array;
									int num3 = 0;
									if (num3 < array2.Length)
									{
										string text2 = array2[num3];
										IntegrationDAL integrationDAL = new IntegrationDAL();
										if (!integrationDAL.ValidateGLAcc(Conversions.ToInteger(gridEXRow.Cells["ShopId"].Text.ToString())))
										{
											break;
										}
										text = integrationDAL.funValidateCrCustomerMapping(Conversions.ToInteger(gridEXRow.Cells["ShopId"].Text.ToString()), Conversions.ToDate(Interaction.IIf(dtpClosingFrom.Checked, Conversions.ToString(dtpClosingFrom.Value.Date) + " 12:00:00 AM", ReadLastClosingDate(gridEXRow.Cells["ShopId"].Text.ToString()))), Conversions.ToDate(Conversions.ToString(dtClosingUpto.Value.Date) + " 12:00:00 AM"));
										if (text.ToString().Length > 0)
										{
											text = ModUtlGlobalFunctions.GetMessageString("gstrMsgUnMapppedCust1") + "\r\n" + text + ModUtlGlobalFunctions.GetMessageString("gstrMsgUnMapppedCust2");
											ModUtlGlobalFunctions.ShowValidationMessage(text);
											break;
										}
										text = integrationDAL.funValidateCustReceiptMapping(Conversions.ToInteger(gridEXRow.Cells["ShopId"].Text.ToString()), Conversions.ToDate(Interaction.IIf(dtpClosingFrom.Checked, Conversions.ToString(dtpClosingFrom.Value.Date) + " 12:00:00 AM", ReadLastClosingDate(gridEXRow.Cells["ShopId"].Text.ToString()))), Conversions.ToDate(text2.Split('|')[1]));
										if (text.ToString().Length > 0)
										{
											text = ModUtlGlobalFunctions.GetMessageString("gstrMsgUnMapppedCust1") + "\r\n" + text + ModUtlGlobalFunctions.GetMessageString("gstrMsgUnMapppedCust2");
											ModUtlGlobalFunctions.ShowValidationMessage(text);
											break;
										}
										SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
										int num4;
										try
										{
											sqlConnection.Open();
											SqlTransaction trans = sqlConnection.BeginTransaction();
											string commandText = "select count(*) from tblGiftCardLedger where Sale_Shop_id=" + gridEXRow.Cells["ShopId"].Text.ToString() + " and sale_date between'" + gridEXRow.Cells["PostingFrom"].Text + "'and'" + gridEXRow.Cells["PostingTo"].Text + "'";
											num4 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
											sqlConnection.Close();
										}
										catch (Exception ex)
										{
											ProjectData.SetProjectError(ex);
											Exception ex2 = ex;
											Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
											result = Conversions.ToBoolean("");
											ProjectData.ClearProjectError();
											break;
										}
										if ((num4 > 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("gl_giftcardAmount").ToString(), "", TextCompare: false) == 0))
										{
											ModUtlGlobalFunctions.ShowInformationMessage("'Gift Card Account' is not mapped at 'System Configuration > GL Integration' tab");
											break;
										}
										if (integrationDAL.funGetCreditCardSale(Conversions.ToInteger(gridEXRow.Cells["ShopId"].Text.ToString()), Conversions.ToDate(Interaction.IIf(dtpClosingFrom.Checked, Conversions.ToString(dtpClosingFrom.Value.Date) + " 12:00:00 AM", ReadLastClosingDate(gridEXRow.Cells["ShopId"].Text.ToString())))))
										{
											string empty = string.Empty;
											empty = integrationDAL.funGetShopConfigValue("gl_acc_cr_card_rec", Conversions.ToInteger(gridEXRow.Cells["ShopId"].Text.ToString()));
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "0", TextCompare: false) == 0)
											{
												empty = "";
											}
											if (empty == null)
											{
												ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCreditCardAccReq"));
												break;
											}
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty.ToString().Trim(), string.Empty, TextCompare: false) == 0)
											{
												ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCreditCardAccReq"));
												break;
											}
										}
										if ((!dtpClosingFrom.Checked && !ValidateNoPendingClosingExists(Conversions.ToInteger(gridEXRow.Cells["ShopId"].Text.ToString()), Conversions.ToDate(text2.Split('|')[0]))) ? true : false)
										{
											ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPendingClosing1") + "'" + Conversions.ToString(ReadLastClosingDate(gridEXRow.Cells["ShopId"].Text.ToString()).Date) + "'" + ModUtlGlobalFunctions.GetMessageString("gMsgPendingClosing2"));
											break;
										}
										if (IsSomeDeletedClosingExists(gridEXRow.Cells["ShopId"].Text.ToString()))
										{
											ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeletedClosing1") + "'" + gridEXRow.Cells["ShopName"].Text.ToString() + "'" + ModUtlGlobalFunctions.GetMessageString("gMsgDeletedClosing2"));
											TabShopClosingVoucher.SelectTab(1);
											break;
										}
									}
								}
								num2++;
								continue;
							}
							DialogResult dialogResult = DialogResult.Yes;
							if (ModUtlVariables.gblnShowSaveConfirmationMessages)
							{
								dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
							}
							if (dialogResult != DialogResult.Yes)
							{
								break;
							}
							object obj = "";
							GridEXRow[] rows2 = grdPendingClosings.GetRows();
							foreach (GridEXRow gridEXRow2 in rows2)
							{
								string[] array3 = gridEXRow2.Cells["strShopClosingInfo"].Text.Trim().Split(',');
								if (array3.Length <= 0)
								{
									continue;
								}
								string[] array4 = array3;
								foreach (string text3 in array4)
								{
									obj = (((!dtpClosingFrom.Checked || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false)) && 0 == 0) ? ((object)ReadLastClosingDate(gridEXRow2.Cells["ShopId"].Text.ToString())) : ((object)ReadLastClosingStartDate(gridEXRow2.Cells["ShopId"].Text.ToString(), text3.Split('|')[2])));
									IntegrationDAL integrationDAL2 = new IntegrationDAL();
									if (integrationDAL2.funMarkGLShopClosingVoucher(Conversions.ToInteger(gridEXRow2.Cells["ShopId"].Text.ToString()), Conversions.ToInteger(text3.Split('|')[2]), Conversions.ToDate(text3.Split('|')[1]), Conversions.ToDate(obj), gridEXRow2.Cells["Remarks"].Text.ToString(), gridEXRow2.Cells["ShopName"].Text.ToString()))
									{
										flag = true;
										dtpClosingFrom.Checked = false;
										continue;
									}
									break;
								}
							}
							if (flag)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gStrMsgShopVoucherGenerated"));
								grdPendingClosings.DataSource = null;
							}
							break;
						}
					}
					else
					{
						MessageBox.Show("There is no shop closing to save", "No data", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
				else if (TabShopClosingVoucher.SelectedIndex == 2)
				{
					if ((grdPostPurchaseV.DataSource != null && grdPostPurchaseV.RecordCount > 0) ? true : false)
					{
						if (!GRNPostingExists())
						{
							ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoGRNPostingExist"));
						}
						else if (new IntegrationDAL().ValidatePurchaseFixAccountsMapping())
						{
							if (dtPurchaseFrom.Enabled && !IsPreviousGRNExists())
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPendingPurchase"));
							}
							else
							{
								DataTable dataTable = (DataTable)grdPostPurchaseV.DataSource;
								SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR);
								sqlConnection2.Open();
								SqlTransaction sqlTransaction = sqlConnection2.BeginTransaction();
								frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
								try
								{
									frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Saving Purchase\\Return Vouchers, Please Wait...");
									frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
									frmProgressBar_Dynamic2.PB.Style = ProgressBarStyle.Blocks;
									frmProgressBar_Dynamic2.lblStatus.Text = "Saving Purchase\\Return Vouchers";
									Application.DoEvents();
									try
									{
										if ((global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID") != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID").Trim(), "", TextCompare: false) != 0) ? true : false)
										{
											blnIsAssemblySuppKey = true;
										}
										else
										{
											blnIsAssemblySuppKey = false;
										}
									}
									catch (Exception ex3)
									{
										ProjectData.SetProjectError(ex3);
										Exception ex4 = ex3;
										blnIsAssemblySuppKey = false;
										ProjectData.ClearProjectError();
									}
									if (IsModifiedPurchaseExists())
									{
										ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourcePurchaseModified"));
										TabShopClosingVoucher.SelectTab(3);
									}
									else
									{
										foreach (DataRow row in dataTable.Rows)
										{
											frmProgressBar_Dynamic2.PB.Value++;
											Application.DoEvents();
											if (!IsThisPurchaseAlreadyExists(Conversions.ToString(row[5]), Conversions.ToInteger(row[6]), Conversions.ToInteger(row[3]), Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[0], "Purchase", TextCompare: false), "Purchase", "Purchase Return")), sqlTransaction))
											{
												SavePV(Conversions.ToInteger(row[2]), Conversions.ToInteger(row[6]), Conversions.ToInteger(row[3]), Conversions.ToString(row[1]), Conversions.ToDouble(row[11]), Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[0], "Purchase", TextCompare: false), EnumPurchaseType.Purchase, EnumPurchaseType.PurchaseReturn)), sqlTransaction);
											}
										}
										sqlTransaction.Commit();
										grdPostPurchaseV.DataSource = null;
										dtPurchaseFrom.Value = GetFromDateForVPosting();
										dtPurchaseTo.Value = GetLastGRNPostingDate();
										frmProgressBar_Dynamic2.PB.Value = frmProgressBar_Dynamic2.PB.Maximum;
									}
								}
								catch (SqlException ex5)
								{
									ProjectData.SetProjectError(ex5);
									SqlException ex6 = ex5;
									sqlTransaction.Rollback();
									throw ex6;
								}
								catch (Exception ex7)
								{
									ProjectData.SetProjectError(ex7);
									Exception ex8 = ex7;
									sqlTransaction.Rollback();
									throw ex8;
								}
								finally
								{
									sqlConnection2.Close();
									frmProgressBar_Dynamic2.Close();
								}
							}
						}
					}
					else
					{
						MessageBox.Show("There is no Purchase Voucher to save", "No data", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
				else if (TabShopClosingVoucher.SelectedIndex == 4)
				{
					if ((grdPostSupplierV.DataSource != null && grdPostSupplierV.RecordCount < 1) ? true : false)
					{
						MessageBox.Show("There is no Supplier Voucher to save", "No data", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						DataTable dataTable2 = (DataTable)grdPostSupplierV.DataSource;
						SqlConnection sqlConnection3 = new SqlConnection(SQLHelper.CON_STR);
						sqlConnection3.Open();
						frmProgressBar_Dynamic frmProgressBar_Dynamic3 = default(frmProgressBar_Dynamic);
						SqlTransaction sqlTransaction2 = default(SqlTransaction);
						try
						{
							frmProgressBar_Dynamic3 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable2.Rows.Count, "Saving Supplier Vouchers, Please Wait...");
							frmProgressBar_Dynamic3.PB.Maximum = dataTable2.Rows.Count;
							frmProgressBar_Dynamic3.PB.Style = ProgressBarStyle.Blocks;
							frmProgressBar_Dynamic3.lblStatus.Text = "Saving Supplier Vouchers";
							Application.DoEvents();
							if (IsModifiedSupplierPaymentExists())
							{
								MessageBox.Show("There are few Supplier Payments which have been modified/deleted.   Please go to Search Supplier Vouchers tab of this screen and delete their posted entry first and post again.", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								TabShopClosingVoucher.SelectTab(5);
							}
							else
							{
								foreach (DataRow row2 in dataTable2.Rows)
								{
									sqlTransaction2 = sqlConnection3.BeginTransaction();
									frmProgressBar_Dynamic3.PB.Value++;
									Application.DoEvents();
									if (!IsThisSupplierPaymentAlreadyExists(Conversions.ToString(row2[0]), Conversions.ToInteger(row2[5]), Conversions.ToInteger(row2[2]), sqlTransaction2))
									{
										SaveSV(Conversions.ToInteger(row2[0]), Conversions.ToInteger(row2[2]), sqlTransaction2);
									}
									sqlTransaction2.Commit();
								}
								grdPostSupplierV.DataSource = null;
								dtSupplierFrom.Value = GetFromDateForSupplierPosting();
								dtSupplierTo.Value = CBOCollectionDAL.GetServerDateTime();
							}
						}
						catch (SqlException ex9)
						{
							ProjectData.SetProjectError(ex9);
							SqlException ex10 = ex9;
							sqlTransaction2.Rollback();
							throw ex10;
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							sqlTransaction2.Rollback();
							throw ex12;
						}
						finally
						{
							sqlConnection3.Close();
							frmProgressBar_Dynamic3.Close();
						}
					}
				}
			}
			catch (Exception ex13)
			{
				ProjectData.SetProjectError(ex13);
				Exception ex14 = ex13;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "01", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCashInHandUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "02", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSaleAccUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "04", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgShopExpAccUnMapped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "05", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCostofGoodsSoldAccUnMapped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "06", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgStockValAccUnMapped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "001", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSuppUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "002", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSTaxUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "003", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgLoadExpUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "004", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgFrieghtExpUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "005", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgOtherExpUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "006", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrStockAccUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "007", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrCashInHandUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "008", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrLineItemAccUnMappped"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "009", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("MapSaleTaxCode"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "100", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("MapSaleAdvanceTaxCode"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "101", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("CreditCheckBoxIsUnchecked"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex14.Message, "There is already an open DataReader associated with this Command which must be closed first.", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Posting has already been done by some other user");
				}
				else
				{
					SplitL = ex14.Message.Split('|')[0];
					if (Strings.InStr(ex14.Message, "|") != 0)
					{
						SplitR = ex14.Message.Substring(ex14.Message.IndexOf('|') + 1);
					}
					else
					{
						SplitR = "";
					}
					Label3.Font = new Font(Label3.Font, FontStyle.Bold);
					Label3.Visible = true;
					Label3.Text = SplitR;
					ModUtlGlobalFunctions.ShowErrorMessage(SplitL);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Default;
			}
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	private void SaveSV(int SupplierAccountID, int shopId, SqlTransaction trans)
	{
		try
		{
			DataTable dataTable = FetchSupplierPaymentRecord(SupplierAccountID, shopId);
			SupplierAccountsModel = new SupplierAccounts();
			SupplierAccounts supplierAccountsModel = SupplierAccountsModel;
			supplierAccountsModel.amount = Conversions.ToDouble(dataTable.Rows[0]["Amount"]);
			supplierAccountsModel.shop_id = Conversions.ToInteger(dataTable.Rows[0]["ShopID"]);
			supplierAccountsModel.supp_account_id = Conversions.ToInteger(dataTable.Rows[0]["SupplierAccountID"]);
			supplierAccountsModel.supplier_id = Conversions.ToInteger(dataTable.Rows[0]["SupplierID"]);
			supplierAccountsModel.tranaction_date = Conversions.ToDate(dataTable.Rows[0]["TransactionDate"]);
			supplierAccountsModel.transaction_id = Conversions.ToInteger(dataTable.Rows[0]["SupplierPaymentID"]);
			supplierAccountsModel = null;
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0 && new IntegrationDAL().IsIntegratedWithGL(trans, SupplierAccountsModel.shop_id)) ? true : false) && !SupplierPaymentGLEntry(SupplierAccountsModel, Conversions.ToString(dataTable.Rows[0]["ShopName"]), funFilterReserveText(Conversions.ToString(dataTable.Rows[0]["SupplierName"])), Conversions.ToString(dataTable.Rows[0]["PaymentType"]), Conversions.ToString(dataTable.Rows[0]["BankName"]), trans))
			{
				throw new Exception("Transaction Failed");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SavePV(int invoiceId, int BatchNo, int shopId, string SupplierName, double TotalAmount, int PurchaseType, SqlTransaction trans)
	{
		try
		{
			double num = 0.0;
			DataTable dataTable;
			DataTable dataTable2;
			if (PurchaseType == 0)
			{
				dataTable = FetchGRNMaster(invoiceId, BatchNo, shopId, trans);
				dataTable2 = FetchGRNDetail(invoiceId, BatchNo, shopId, trans);
				if (!new IntegrationDAL().ValidatePurchaseVariableAccountsMapping(Conversions.ToInteger(dataTable.Rows[0]["supplier_id"]), shopId, Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["LoadingExp"], 0, TextCompare: false), false, true)), Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["FreightExp"], 0, TextCompare: false), false, true)), Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["OtherExp"], 0, TextCompare: false), false, true)), trans, Conversions.ToString(Interaction.IIf(PurchaseType == 0, "Purchase", "PurchaseReturn")), Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[0]["sales_tax"], 0, TextCompare: false), true, false))))
				{
					return;
				}
				mobjModel = new SupplierInvoice();
				SupplierInvoice supplierInvoice = mobjModel;
				supplierInvoice.shop_id = shopId;
				supplierInvoice.invoice_id = invoiceId;
				supplierInvoice.batch_no = BatchNo;
				supplierInvoice.total_amount = TotalAmount;
				supplierInvoice.transaction_time = Conversions.ToDate(dataTable.Rows[0]["transaction_time"]);
				supplierInvoice.Supp_Account_id = Conversions.ToInteger(dataTable.Rows[0]["supplier_id"]);
				supplierInvoice.invoice_no = funFilterReserveText(dataTable.Rows[0]["invoice_no"].ToString().Trim());
				supplierInvoice.invoice_date = Conversions.ToDate(dataTable.Rows[0]["invoice_date"]);
				supplierInvoice.supplier_id = Conversions.ToInteger(dataTable.Rows[0]["supplier_id"]);
				supplierInvoice.invoice_amount = Conversions.ToDouble(dataTable.Rows[0]["invoice_amount"]);
				supplierInvoice.payment_mode = Conversions.ToString(dataTable.Rows[0]["payment_mode"]);
				supplierInvoice.due_date = Conversions.ToDate(dataTable.Rows[0]["due_date"]);
				supplierInvoice.bill_no = Conversions.ToString(dataTable.Rows[0]["bill_no"]);
				supplierInvoice.adjustment_amount = Conversions.ToDouble(dataTable.Rows[0]["adjustment_amount"]);
				supplierInvoice.advance_tax = Conversions.ToDouble(dataTable.Rows[0]["sales_tax"]);
				supplierInvoice.LoadingExp = Conversions.ToDouble(dataTable.Rows[0]["LoadingExp"]);
				supplierInvoice.FreightExp = Conversions.ToDouble(dataTable.Rows[0]["FreightExp"]);
				supplierInvoice.OtherExp = Conversions.ToDouble(dataTable.Rows[0]["OtherExp"]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["GRN_Comment"].ToString().Trim(), "", TextCompare: false) == 0)
				{
					supplierInvoice.GRN_Comment = " Supplier:" + funFilterReserveText(SupplierName);
				}
				else
				{
					supplierInvoice.GRN_Comment = "Supplier:" + funFilterReserveText(SupplierName) + ", " + funFilterReserveText(dataTable.Rows[0]["GRN_Comment"].ToString().Trim());
				}
				foreach (DataRow row in dataTable2.Rows)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["SaleTaxAmount"])))
					{
						num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["SaleTaxAmount"], row["PurchaseFactor"]), row["transferQty"])));
					}
				}
				if (num > 0.0)
				{
					supplierInvoice.sales_tax += num;
				}
				FillPurchaseDetail(ref mobjModel, dataTable2);
				supplierInvoice = null;
				if (blnIsAssemblySuppKey)
				{
					if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0 && Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID")) != (double)mobjModel.supplier_id && new IntegrationDAL().IsIntegratedWithGL(trans, mobjModel.shop_id)) ? true : false) && !funNewGLEntry(mobjModel, "Purchase", funFilterReserveText(SupplierName), trans))
					{
						throw new Exception("Transaction Failed");
					}
				}
				else if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0 && new IntegrationDAL().IsIntegratedWithGL(trans, mobjModel.shop_id)) ? true : false) && !funNewGLEntry(mobjModel, "Purchase", funFilterReserveText(SupplierName), trans))
				{
					throw new Exception("Transaction Failed");
				}
				return;
			}
			dataTable = FetchReturnMaster(invoiceId, BatchNo, shopId, trans);
			dataTable2 = FetchPurchaseReturnDetail(invoiceId, BatchNo, shopId, trans);
			if (!new IntegrationDAL().ValidatePurchaseVariableAccountsMapping(Conversions.ToInteger(dataTable.Rows[0]["supplier_id"]), shopId, LoadingExpense: false, FreightExpense: false, OtherExpense: false, trans, Conversions.ToString(Interaction.IIf(PurchaseType == 0, "Purchase", "PurchaseReturn"))))
			{
				return;
			}
			mobjReturnModel = new SuppPurchaseReturn();
			SuppPurchaseReturn suppPurchaseReturn = mobjReturnModel;
			suppPurchaseReturn.shop_id = shopId;
			suppPurchaseReturn.return_id = invoiceId;
			suppPurchaseReturn.return_batchno = BatchNo;
			suppPurchaseReturn.return_amount = Conversions.ToDouble(dataTable.Rows[0]["Return Amount"]);
			suppPurchaseReturn.return_date = Conversions.ToDate(dataTable.Rows[0]["Return Date"]);
			suppPurchaseReturn.supplier_id = Conversions.ToInteger(dataTable.Rows[0]["supplier_id"]);
			suppPurchaseReturn.return_no = funFilterReserveText(dataTable.Rows[0]["Return No"].ToString().Trim());
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["comments"].ToString().Trim(), "", TextCompare: false) == 0)
			{
				suppPurchaseReturn.comments = " Supplier:" + funFilterReserveText(SupplierName);
			}
			else
			{
				suppPurchaseReturn.comments = funFilterReserveText(dataTable.Rows[0]["comments"].ToString().Trim()) + ",Supplier:" + funFilterReserveText(SupplierName);
			}
			foreach (DataRow row2 in dataTable2.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Sale Tax Amount"])))
				{
					num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row2["Sale Tax Amount"], row2["factor"]), row2["Transfer Qty"])));
				}
			}
			suppPurchaseReturn.sales_tax += num;
			FillPurchaseReturnDetail(ref mobjReturnModel, dataTable2);
			suppPurchaseReturn = null;
			if (blnIsAssemblySuppKey)
			{
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0 && Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID")) != (double)mobjReturnModel.supplier_id && new IntegrationDAL().IsIntegratedWithGL(trans, mobjReturnModel.shop_id)) ? true : false) && !funNewGLEntryReturn(mobjReturnModel, "Purchase Return", funFilterReserveText(SupplierName), trans))
				{
					trans.Rollback();
					throw new Exception("Transaction Failed");
				}
			}
			else if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0 && Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID")) != (double)mobjReturnModel.supplier_id && new IntegrationDAL().IsIntegratedWithGL(trans, mobjReturnModel.shop_id)) ? true : false) && !funNewGLEntryReturn(mobjReturnModel, "Purchase Return", funFilterReserveText(SupplierName), trans))
			{
				trans.Rollback();
				throw new Exception("Transaction Failed");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable FetchSupplierPaymentRecord(int SupplierAccountID, int shopId)
	{
		DataTable result = default(DataTable);
		try
		{
			string text = "";
			DAL.DALReports dALReports = new DAL.DALReports();
			try
			{
				text = " SELECT tblSupplierAccounts.supp_account_id AS SupplierAccountID,tblSupplierAccounts.transaction_id AS SupplierPaymentID, tblSupplierAccounts.shop_id AS ShopID ,tblDefShops.shop_name AS ShopName,tblDefShops.shop_code AS ShopCode,tblSupplierAccounts.supplier_id AS SupplierID, tblDefSuppliers.field_name AS SupplierName,tblDefSuppliers.field_code AS SupplierCode,tblSupplierAccounts.amount AS Amount,tblSupplierAccounts.tranaction_date AS TransactionDate,tblSupplierPayments.bank_name AS BankName,tblSupplierPayments.cheque_no AS ChequeNo,tblPaymentType.payment_type_id, tblPaymentType.payment_type AS PaymentType   FROM tblSupplierAccounts   INNER JOIN tblSupplierPayments ON tblSupplierPayments.supplier_payment_id=tblSupplierAccounts.transaction_id and tblSupplierPayments.shop_id=tblSupplierAccounts.shop_id  INNER JOIN tblDefSuppliers ON tblDefSuppliers.supplier_id=tblSupplierAccounts.supplier_id   INNER JOIN tblDefShops ON tblDefShops.shop_id=tblSupplierAccounts.shop_id   INNER JOIN tblPaymentType ON tblPaymentType.payment_type_id=tblSupplierPayments.payment_type_id and tblPaymentType.payment_type_id=3  WHERE tblSupplierAccounts.supp_account_id =" + Conversions.ToString(SupplierAccountID) + "  and tblSupplierAccounts.shop_id=" + Conversions.ToString(shopId) + "";
				DataTable dataTable = dALReports.GetDataTable(text);
				result = dataTable;
				return result;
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
				DataTable dataTable = null;
				text = null;
				dALReports = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		return result;
	}

	private DataTable FetchGRNMaster(int invoiceId, int BatchNo, int shopId, SqlTransaction trans)
	{
		DataTable result = default(DataTable);
		try
		{
			string text = "";
			DAL.DALReports dALReports = new DAL.DALReports();
			string empty = string.Empty;
			try
			{
				text = "select invoice_date, supplier_id, invoice_amount, payment_mode, due_date, isnull(bill_no,0) as bill_no, bill_date, batch_no, isnull(adjustment_amount,0) as adjustment_amount  , isnull(sales_tax,0) as sales_tax, isnull(GRN_Comment,'') as GRN_Comment, transaction_time, isnull(LoadingExp,0) as LoadingExp,   isnull(FreightExp,0) as FreightExp, isnull(OtherExp,0) as OtherExp,invoice_no from tblsupplierinvoice  where shop_id=" + Conversions.ToString(shopId) + " and batch_no='" + Conversions.ToString(BatchNo) + "' and Invoice_Id=" + Conversions.ToString(invoiceId) + " ";
				DataTable dataTable = dALReports.GetDataTable(text, trans);
				result = dataTable;
				return result;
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
				DataTable dataTable = null;
				text = null;
				dALReports = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		return result;
	}

	private DataTable FetchGRNDetail(int invoiceId, int BatchNo, int shopId, SqlTransaction trans)
	{
		DataTable result = default(DataTable);
		try
		{
			string text = "";
			DAL.DALReports dALReports = new DAL.DALReports();
			string empty = string.Empty;
			try
			{
				text = "select Product_Item_ID, isnull(transfer_quantity,0) as transferQty, isnull(Product_Unit_Price,0) as ProductUnitPrice,  Sale_tax_amount as SaleTaxAmount,Case isnull(Purchase_Factor,0) When 0 Then 1 else  Purchase_Factor end as PurchaseFactor  from tblproductioninventory where shop_id=" + Conversions.ToString(shopId) + " and batch_no=" + Conversions.ToString(BatchNo) + " and batch_type='Purchase'";
				DataTable dataTable = dALReports.GetDataTable(text, trans);
				result = dataTable;
				return result;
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
				DataTable dataTable = null;
				text = null;
				dALReports = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		return result;
	}

	private DataTable FetchReturnMaster(int ReturnNo, int ReturnBatchNo, int ReturnshopId, SqlTransaction trans)
	{
		DataTable result = default(DataTable);
		try
		{
			string text = "";
			DAL.DALReports dALReports = new DAL.DALReports();
			string empty = string.Empty;
			try
			{
				text = " SELECT tblSuppPurchaseReturn.return_date AS [Return Date],tblSupplierAccounts.amount AS [Return Amount],tblSuppPurchaseReturn.return_batchno AS [Ret. Batch No],  tblSuppPurchaseReturn.return_id, tblSuppPurchaseReturn.return_no AS [Return No],  tblSuppPurchaseReturn.supplier_id,   tblSuppPurchaseReturn.comments, tblSuppPurchaseReturn.IsAssembly,tblSuppPurchaseReturn.shop_id    FROM  tblDefSuppliers INNER JOIN  tblSuppPurchaseReturn INNER JOIN  tblSupplierAccounts ON tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id   AND   tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id ON tblDefSuppliers.supplier_id = tblSuppPurchaseReturn.supplier_id  LEFT OUTER JOIN  tblSupplierInvoice ON tblSuppPurchaseReturn.invoice_id = tblSupplierInvoice.invoice_id and   tblSuppPurchaseReturn.shop_id = tblSupplierInvoice.shop_id Where (tblSuppPurchaseReturn.shop_id = '" + Conversions.ToString(ReturnshopId) + "')  AND (tblSupplierAccounts.transaction_type = 'Return')  AND   tblSuppPurchaseReturn.return_id=" + Conversions.ToString(ReturnNo) + " and tblSuppPurchaseReturn.return_batchno=" + Conversions.ToString(ReturnBatchNo) + "";
				DataTable dataTable = dALReports.GetDataTable(text, trans);
				result = dataTable;
				return result;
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
				DataTable dataTable = null;
				text = null;
				dALReports = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		return result;
	}

	public void FillPurchaseDetail(ref SupplierInvoice mObjModel, DataTable dtPurchaseDetail)
	{
		checked
		{
			try
			{
				SupplierInvoice supplierInvoice = mObjModel;
				int num = dtPurchaseDetail.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = mObjModel.invoice_date;
					supplierInvoice.ProInv.shop_id = mObjModel.shop_id;
					supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtPurchaseDetail.Rows[num2]["Product_Item_ID"]));
					supplierInvoice.ProInv.Product_Unit_Price = Conversions.ToDouble(dtPurchaseDetail.Rows[num2]["ProductUnitPrice"]);
					supplierInvoice.ProInv.Purchase_qty = Conversions.ToDouble(dtPurchaseDetail.Rows[num2]["transferQty"]);
					supplierInvoice.ProInv.N_Rate = Conversions.ToDouble(dtPurchaseDetail.Rows[num2]["ProductUnitPrice"]);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtPurchaseDetail.Rows[num2]["SaleTaxAmount"])))
					{
						supplierInvoice.ProInv.Total_Amount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
						{
							Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dtPurchaseDetail.Rows[num2]["ProductUnitPrice"], dtPurchaseDetail.Rows[num2]["transferQty"]),
							6
						}, null, null, null), Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dtPurchaseDetail.Rows[num2]["SaleTaxAmount"], dtPurchaseDetail.Rows[num2]["PurchaseFactor"]), dtPurchaseDetail.Rows[num2]["transferQty"])));
					}
					else
					{
						supplierInvoice.ProInv.Total_Amount = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
						{
							Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dtPurchaseDetail.Rows[num2]["ProductUnitPrice"], dtPurchaseDetail.Rows[num2]["transferQty"]),
							6
						}, null, null, null));
					}
					supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
					num2++;
				}
				supplierInvoice = null;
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

	private DataTable FetchPurchaseReturnDetail(int invoiceId, int BatchNo, int shopId, SqlTransaction trans)
	{
		DataTable result = default(DataTable);
		try
		{
			string text = "";
			DAL.DALReports dALReports = new DAL.DALReports();
			string empty = string.Empty;
			try
			{
				text = "Select Product_Item_ID as [Product Item ID], isnull(transfer_quantity,0) as [Transfer Qty], isnull(Product_Unit_Price,0) as [Product Unit Price] ,batch_type   ,Gross_Unit_Price as [Gross Unit Price],Product_Discount_amount as [Product Discount Amount],Sale_Tax_Amount as [Sale Tax Amount],Case isnull(Purchase_Factor,0) When 0 Then 1 else  Purchase_Factor end as [factor]  from tblproductioninventory  where shop_id=" + Conversions.ToString(shopId) + " and batch_no=" + Conversions.ToString(BatchNo) + " and batch_type='Return'";
				DataTable dataTable = dALReports.GetDataTable(text, trans);
				result = dataTable;
				return result;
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
				DataTable dataTable = null;
				text = null;
				dALReports = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		return result;
	}

	private bool ValidateNoPendingClosingExists(int shopId, DateTime dtpCurrentClosingDate)
	{
		string empty = string.Empty;
		bool result = default(bool);
		try
		{
			DateTime? dateTime = ReadLastClosingDate(Conversions.ToString(shopId));
			empty = "SELECT count(*) from tblDefShopOpenBalance  where shop_Id='" + Conversions.ToString(shopId) + "' and (voucher_code_lst is null OR voucher_code_lst ='')  and CONVERT(VARCHAR(20),transaction_time ,120)>'" + dateTime.Value.ToString("yyyy-MM-dd HH:mm:ss") + "' and  CONVERT(VARCHAR(20),transaction_time ,120)<'" + dtpCurrentClosingDate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if (Convert.ToInt16(RuntimeHelpers.GetObjectValue(sqlDataReader[0])) > 0)
					{
						result = false;
						return result;
					}
				}
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool IsSomeDeletedClosingExists(string ShopId)
	{
		string empty = string.Empty;
		bool result = default(bool);
		try
		{
			empty = "SELECT count(*) from tblshopvouchergeneration  Where IsDeleted='True' and  shop_Id='" + ShopId + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if (Convert.ToInt16(RuntimeHelpers.GetObjectValue(sqlDataReader[0])) > 0)
					{
						result = true;
						return result;
					}
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool IsModifiedSupplierPaymentExists()
	{
		string empty = string.Empty;
		bool result = default(bool);
		try
		{
			empty = "SELECT count(*) from tblSuppliervoucherposted  Where IsDeleted='True'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if (Convert.ToInt16(RuntimeHelpers.GetObjectValue(sqlDataReader[0])) > 0)
					{
						result = true;
						return result;
					}
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool IsModifiedPurchaseExists()
	{
		string empty = string.Empty;
		bool result = default(bool);
		try
		{
			empty = "SELECT count(*) from tblpurchasevoucherposted  Where IsDeleted='True'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if (Convert.ToInt16(RuntimeHelpers.GetObjectValue(sqlDataReader[0])) > 0)
					{
						result = true;
						return result;
					}
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool IsThisSupplierPaymentAlreadyExists(string SupplierAccountID, int SupplierID, int ShopId, SqlTransaction trans)
	{
		try
		{
			string commandText = "SELECT count(*)  from tblSupplierVoucherPosted  where Supplier_Account_Id=" + SupplierAccountID + " and shop_id=" + Conversions.ToString(ShopId) + " and supplier_id= " + Conversions.ToString(SupplierID) + "";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			if (Conversions.ToInteger(objectValue) > 0)
			{
				grdPostSupplierV.DataSource = null;
				dtSupplierFrom.Value = GetFromDateForSupplierPosting();
				dtSupplierTo.Value = CBOCollectionDAL.GetServerDateTime();
				throw new Exception("Posting has already been done by some other user");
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

	public bool IsThisPurchaseAlreadyExists(string InvoiceNo, int BatchNo, int ShopId, string PType, SqlTransaction trans)
	{
		try
		{
			string commandText = "SELECT count(*) as ItemsCount from tblpurchasevoucherposted  where invoice_no='" + InvoiceNo + "' and shop_id=" + Conversions.ToString(ShopId) + " and batch_no= " + Conversions.ToString(BatchNo) + " and purchase_Type='" + PType + "'";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			if (Conversions.ToInteger(objectValue) > 0)
			{
				grdPostPurchaseV.DataSource = null;
				dtPurchaseFrom.Value = GetFromDateForVPosting(trans);
				dtPurchaseTo.Value = GetLastGRNPostingDate(trans);
				throw new Exception("Posting has already been done by some other user");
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

	public void FillPurchaseReturnDetail(ref SuppPurchaseReturn mObjModel, DataTable dtSet)
	{
		checked
		{
			try
			{
				SuppPurchaseReturn suppPurchaseReturn = mObjModel;
				int num = dtSet.Rows.Count - 1;
				int num2 = 0;
				DateTime? expiry_date = default(DateTime?);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					suppPurchaseReturn.ProInv = new ProductionInventory();
					suppPurchaseReturn.ProInv.transaction_date = suppPurchaseReturn.return_date;
					suppPurchaseReturn.ProInv.shop_id = suppPurchaseReturn.shop_id;
					suppPurchaseReturn.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product Item ID"]));
					suppPurchaseReturn.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Transfer Qty"])), 6);
					suppPurchaseReturn.ProInv.Batch_No = suppPurchaseReturn.return_batchno;
					suppPurchaseReturn.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
					suppPurchaseReturn.ProInv.Product_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product Unit Price"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product Unit Price"])))), 6);
					suppPurchaseReturn.ProInv.Gross_Unit_Price = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Gross Unit Price"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Gross Unit Price"])))), 6);
					suppPurchaseReturn.ProInv.Product_Discount_amount = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product Discount Amount"])), 0, RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Product Discount Amount"])))), 6);
					suppPurchaseReturn.ProInv.product_ref_no = "";
					suppPurchaseReturn.ProInv.expiry_date = expiry_date;
					suppPurchaseReturn.ProInv.Purchase_qty = Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Transfer Qty"]));
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Sale Tax Amount"])))
					{
						suppPurchaseReturn.ProInv.Total_Amount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(suppPurchaseReturn.ProInv.Purchase_qty, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(suppPurchaseReturn.ProInv.Product_Unit_Price, dtSet.Rows[num2]["factor"])), Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dtSet.Rows[num2]["Sale Tax Amount"], dtSet.Rows[num2]["factor"]), suppPurchaseReturn.ProInv.Purchase_qty)));
					}
					else
					{
						suppPurchaseReturn.ProInv.Total_Amount = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(suppPurchaseReturn.ProInv.Purchase_qty, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(suppPurchaseReturn.ProInv.Product_Unit_Price, dtSet.Rows[num2]["factor"])));
					}
					suppPurchaseReturn.lstProInventory.Add(suppPurchaseReturn.ProInv);
					num2++;
				}
				suppPurchaseReturn = null;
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

	private void btnGenerate_Click(object sender, EventArgs e)
	{
		Label3.Visible = false;
		CheckGtnButton = true;
		ModUtlGlobalFunctions.ShowProgressBar("Generating Voucher. Please wait.....");
		int num = 0;
		string text = "";
		string text2 = "";
		DataTable dataTable = new DataTable();
		int num2 = 0;
		checked
		{
			try
			{
				dataTable.Columns.Add("SNo", typeof(int));
				dataTable.Columns.Add("ShopId", typeof(int));
				dataTable.Columns.Add("ShopCode", typeof(string));
				dataTable.Columns.Add("ShopName", typeof(string));
				dataTable.Columns.Add("PostingFrom", typeof(string));
				dataTable.Columns.Add("PostingTo", typeof(string));
				dataTable.Columns.Add("NoOfClosings", typeof(int));
				dataTable.Columns.Add("Remarks", typeof(string));
				dataTable.Columns.Add("strShopClosingInfo", typeof(string));
				string[] array = lstShopInfo.SelectedIDs.ToString().Trim().Split(',');
				if (array.Length == 0)
				{
					MessageBox.Show("Please select atleast one shop", "No shop selected", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (lstShopInfo.SelectedItems.Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_ShopPrice"));
					lstShopInfo.Focus();
					return;
				}
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					DateTime? dateTime = ReadLastClosingDate(text3);
					if ((DateTime.Compare(dateTime.Value, Conversions.ToDate("#12:00:00 AM#")) == 0 && lstShopInfo.SelectedIDs.Split(',').Length == 1 && dtpClosingFrom.Checked) ? true : false)
					{
						dateTime = Conversions.ToDate(Conversions.ToString(dtpClosingFrom.Value.Date) + " 12:00:00 AM");
					}
					if (DateTime.Compare(dateTime.Value, Conversions.ToDate("#12:00:00 AM#")) != 0)
					{
						string text4 = string.Empty;
						DataTable dataTable2 = ReadPendingClosings(text3, dateTime.Value);
						if (dataTable2 == null)
						{
							continue;
						}
						int num3 = dataTable2.Rows.Count - 1;
						while (true)
						{
							int num4 = num3;
							int num5 = 0;
							if (num4 < num5)
							{
								break;
							}
							text4 = ((!dtpClosingFrom.Checked) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text4, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataTable2.Rows[num3]["ClosingFrom"], "|"), dataTable2.Rows[num3]["ClosingTo"]), "|"), dataTable2.Rows[num3]["Shop_Open_Balance_Id"]), ","))) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text4, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Conversions.ToDate(dataTable2.Rows[num3]["ClosingFrom"]).Date.ToString() + "|", dataTable2.Rows[num3]["ClosingTo"]), "|"), dataTable2.Rows[num3]["Shop_Open_Balance_Id"]), ","))));
							num3 += -1;
						}
						if (text4.Length > 0)
						{
							text4 = Strings.Left(text4, text4.Length - 1);
						}
						if (dataTable2 == null)
						{
							continue;
						}
						num = dataTable2.Rows.Count;
						if (num != 0)
						{
							text2 = dataTable2.Rows[0]["ClosingTo"].ToString();
							text = dataTable2.Rows[num - 1]["ClosingFrom"].ToString();
							DataRow dataRow = dataTable.NewRow();
							num2++;
							dataRow["SNo"] = num2;
							dataRow["ShopId"] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Shop_Id"]);
							dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Shop_Code"]);
							dataRow["ShopName"] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Shop_Name"]);
							if (dtpClosingFrom.Checked)
							{
								dataRow["PostingFrom"] = Conversions.ToDate(text).Date.ToString();
							}
							else
							{
								dataRow["PostingFrom"] = text;
							}
							dataRow["PostingTo"] = text2;
							dataRow["NoOfClosings"] = num;
							dataRow["Remarks"] = "";
							dataRow["strShopClosingInfo"] = text4;
							dataTable.Rows.Add(dataRow);
						}
						continue;
					}
					DataRow dataRow2 = ReadShopById(text3);
					if (lstShopInfo.SelectedIDs.Split(',').Length > 1)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgTreatShopSeperately1") + "'", dataRow2["shop_name"]), "'"), ModUtlGlobalFunctions.GetMessageString("gMsgTreatShopSeperately2"))));
						grdPendingClosings.ClearStructure();
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgTreatShopSeperately1") + "'", dataRow2["shop_name"]), "'"), ModUtlGlobalFunctions.GetMessageString("gMsgTreatShopSeperately3"))));
						grdPendingClosings.ClearStructure();
					}
					return;
				}
				dataTable.AcceptChanges();
				grdPendingClosings.DataSource = dataTable;
				grdPendingClosings.RetrieveStructure();
				ApplyGridSettings();
				if ((lstShopInfo.SelectedIDs.ToString().Split(',').Length == 1 && dtpClosingFrom.Enabled && dtpClosingFrom.Checked) ? true : false)
				{
					DateTime? dateTime = ReadLastClosingDate(lstShopInfo.SelectedIDs.ToString());
					if (DateTime.Compare(dateTime.Value, Conversions.ToDate("#12:00:00 AM#")) == 0)
					{
						dtpClosingFrom.Enabled = true;
						dtpClosingFrom.Checked = true;
					}
					else
					{
						dtpClosingFrom.Value = dateTime.Value;
						dtpClosingFrom.Enabled = false;
						dtpClosingFrom.Checked = false;
					}
				}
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
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private DataRow ReadShopById(string ShopID)
	{
		string text = "";
		DAL.DALReports dALReports = new DAL.DALReports();
		try
		{
			text = "Select * from tbldefshops where Shop_Id='" + ShopID + "'";
			return dALReports.ReturnDataRow(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DateTime ReadLastClosingDate(string shopId)
	{
		string text = "";
		DateTime result = default(DateTime);
		try
		{
			text = "SELECT top 1 CONVERT(datetime, tblDefShopOpenBalance.transaction_time, 110) as lastclosingposted FROM tblDefShopOpenBalance  where tblDefShopOpenBalance.shop_Id='" + shopId + "' and (voucher_code_lst is not null and voucher_code_lst <>'')  order by tblDefShopOpenBalance.transaction_time desc ";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			DateTime dateTime = default(DateTime);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					dateTime = ((sqlDataReader["lastclosingposted"] == null) ? default(DateTime) : Conversions.ToDate(sqlDataReader["lastclosingposted"]).AddSeconds(1.0));
				}
			}
			else
			{
				dateTime = default(DateTime);
			}
			result = dateTime;
			return result;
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
			text = null;
		}
		return result;
	}

	private DateTime ReadLastClosingStartDate(string shopId, string sdr_ref_id)
	{
		string text = "";
		DateTime result = default(DateTime);
		try
		{
			text = "select top 1  CONVERT(datetime, tblShopCashManagement.Start_time, 110) as LastClosingStartDate from tblShopCashManagement   where tblShopCashManagement.Shopcashid = '" + sdr_ref_id + "' and tblShopCashManagement.shopid = '" + shopId + "'  order by tblShopCashManagement.Start_time ";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			DateTime dateTime = default(DateTime);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					dateTime = ((sqlDataReader["LastClosingStartDate"] == null) ? default(DateTime) : Conversions.ToDate(sqlDataReader["LastClosingStartDate"]));
				}
			}
			else
			{
				dateTime = default(DateTime);
			}
			result = dateTime;
			return result;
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
			text = null;
		}
		return result;
	}

	private DataTable ReadPendingClosings(string shopId, DateTime LastClosingDate)
	{
		DataTable result = default(DataTable);
		try
		{
			string text = "";
			DAL.DALReports dALReports = new DAL.DALReports();
			string empty = string.Empty;
			try
			{
				text = (dtpClosingFrom.Checked ? ("SELECT     tblDefShopOpenBalance.shop_open_balance_id, tblDefShopOpenBalance.shop_id AS Shop_Id, tblDefShops.shop_code as Shop_Code, tblDefShops.shop_name as Shop_Name, CONVERT(datetime, tblDefShopOpenBalance.dated, 110) AS ClosingFrom, CONVERT(datetime, tblDefShopOpenBalance.transaction_time, 110) AS ClosingTo, tblDefShopOpenBalance.Voucher_Code_lst FROM  tblDefShopOpenBalance INNER JOIN tblShopConfiguration ON tblDefShopOpenBalance.shop_id = tblShopConfiguration.shop_id INNER JOIN tblDefShops ON tblDefShopOpenBalance.shop_id = tblDefShops.shop_id WHERE   (tblDefShopOpenBalance.Shop_ID='" + shopId + "')   AND (convert(datetime, convert(varchar, left(tblDefShopOpenBalance.transaction_time,11),102),102) between  '" + dtpClosingFrom.Value.Date.ToString("yyyy-MM-dd") + "' and  '" + dtClosingUpto.Value.Date.ToString("yyyy-MM-dd") + "')  and tblDefShopOpenBalance.transaction_time  >='" + Conversions.ToString(LastClosingDate) + "' and tblShopConfiguration.config_name='isGLIntegratedForShop'  and tblShopConfiguration.config_value='TRUE'   and (voucher_code_lst is null or voucher_code_lst='')   ORDER BY tblDefShopOpenBalance.shop_open_balance_id DESC") : ("SELECT tblDefShopOpenBalance.shop_open_balance_id, tblDefShopOpenBalance.shop_id AS Shop_Id, tblDefShops.shop_code as Shop_Code, tblDefShops.shop_name as Shop_Name, CONVERT(datetime, tblDefShopOpenBalance.dated, 110) AS ClosingFrom, CONVERT(datetime, tblDefShopOpenBalance.transaction_time, 110) AS ClosingTo, tblDefShopOpenBalance.Voucher_Code_lst FROM         tblDefShopOpenBalance INNER JOIN tblShopConfiguration ON tblDefShopOpenBalance.shop_id = tblShopConfiguration.shop_id INNER JOIN tblDefShops ON tblDefShopOpenBalance.shop_id = tblDefShops.shop_id  WHERE   (tblDefShopOpenBalance.Shop_ID='" + shopId + "')   AND (CONVERT(datetime, CONVERT(varchar, LEFT(tblDefShopOpenBalance.transaction_time, 11), 102), 102) <= '" + dtClosingUpto.Value.Date.ToString("yyyy-MM-dd") + "')  and tblShopConfiguration.config_name='isGLIntegratedForShop'  and tblShopConfiguration.config_value='TRUE'   and (voucher_code_lst is null or voucher_code_lst='')   and tblDefShopOpenBalance.transaction_time  >='" + Conversions.ToString(LastClosingDate) + "' ORDER BY tblDefShopOpenBalance.shop_open_balance_id DESC"));
				DataTable dataTable = dALReports.GetDataTable(text);
				result = dataTable;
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
				DataTable dataTable = null;
				text = null;
				dALReports = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		return result;
	}

	public void proEnableShops(uiListControl lstShop)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f").ToString(), "1", TextCompare: false) == 0)
		{
			lstShop.Visible = false;
			lstShop.ListItem.SelectedIndex = 0;
		}
		else
		{
			lstShop.Visible = true;
			lstShop.ListItem.SelectedIndex = 0;
		}
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		string empty = string.Empty;
		try
		{
			if ((lstShopInfo.SelectedIDs.ToString().Split(',').Length == 0) | (lstShopInfo.SelectedIDs.ToString().Split(',').Length > 1))
			{
				dtpClosingFrom.Enabled = false;
				dtpClosingFrom.Checked = false;
			}
			else if (lstShopInfo.SelectedIDs.ToString().Split(',').Length == 1)
			{
				DateTime? dateTime = ReadLastClosingDate(lstShopInfo.SelectedIDs.ToString());
				if (DateTime.Compare(dateTime.Value, Conversions.ToDate("#12:00:00 AM#")) == 0)
				{
					dtpClosingFrom.Enabled = true;
					dtpClosingFrom.Checked = false;
				}
				else
				{
					dtpClosingFrom.Value = dateTime.Value;
					dtpClosingFrom.Enabled = false;
					dtpClosingFrom.Checked = false;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdPendingClosings_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
	{
		string empty = string.Empty;
		try
		{
			if (grdPendingClosings.RecordCount > 0 && e.Column != null && e.Column.Index == 7)
			{
				int row = grdPendingClosings.Row;
				grdPendingClosings.MoveFirst();
				empty = grdPendingClosings.GetValue(7).ToString();
				GridEXRow[] rows = grdPendingClosings.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					gridEXRow.BeginEdit();
					gridEXRow.Cells[7].Value = empty;
					gridEXRow.EndEdit();
				}
				grdPendingClosings.Update();
				grdPendingClosings.Refresh();
				grdPendingClosings.Row = row;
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

	private void TabShopClosingVoucher_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabShopClosingVoucher.SelectedIndex == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else if (TabShopClosingVoucher.SelectedIndex == 1)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			else if (TabShopClosingVoucher.SelectedIndex == 2)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				dtPurchaseFrom.Value = GetFromDateForVPosting();
				dtPurchaseTo.Value = GetLastGRNPostingDate();
			}
			else if (TabShopClosingVoucher.SelectedIndex == 3)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			else if (TabShopClosingVoucher.SelectedIndex == 4)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				dtSupplierFrom.Value = GetFromDateForSupplierPosting();
				dtSupplierTo.Value = CBOCollectionDAL.GetServerDateTime();
			}
			else if (TabShopClosingVoucher.SelectedIndex == 5)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
		if (!CheckGtnButton)
		{
			MessageBox.Show("Since 'Shop Closing upto' date has been changed. Kindly click 'Generate' button again.", "Load data", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return;
		}
		Label3.Visible = false;
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
				{
					Save();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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

	private void SearchSavedVouchers()
	{
		string text = "";
		DAL.DALReports dALReports = new DAL.DALReports();
		string empty = string.Empty;
		string text2 = string.Empty;
		try
		{
			if (optShopClosing.Checked)
			{
				text2 = " and CONVERT(datetime, CONVERT(varchar, LEFT(tblShopVoucherGeneration.Closing_Date, 11), 102), 102) >= '" + dtpSearchFrom.Value.Date.ToString("yyyy-MM-dd") + "'";
			}
			else if (optshopVoucher.Checked)
			{
				text2 = " and CONVERT(datetime, CONVERT(varchar, LEFT(tblShopVoucherGeneration.Voucher_Date, 11), 102), 102) >= '" + dtpSearchFrom.Value.Date.ToString("yyyy-MM-dd") + "'";
			}
			text = "SELECT tblShopVoucherGeneration.Id, tblShopVoucherGeneration.Shop_Id AS [Shop Id], tblDefShops.shop_code as [Shop Code],  tblDefShops.shop_name as [Shop Name],tblShopVoucherGeneration.Shop_Closing_Id AS [Shop Closing Id],  tblShopVoucherGeneration.Closing_Date AS [shop closing Date], tblShopVoucherGeneration.Voucher_Date AS [Voucher Date],  tblShopVoucherGeneration.Remarks, tblShopVoucherGeneration.VoucherCode_Ref AS [Voucher Reference Code],'Show Voucher' as [Show Voucher],IsNull(IsDeleted,0) as IsDeleted ,1 as RowN FROM   tblShopVoucherGeneration INNER JOIN  tblDefShops ON tblShopVoucherGeneration.Shop_Id = tblDefShops.shop_id Where tblShopVoucherGeneration.Shop_Id in (" + lstSearchShops.SelectedIDs + ") " + text2 + " ";
			DataTable dataTable = dALReports.GetDataTable(text);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplySearchGridSettings();
			grdAllRecords.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			DataTable dataTable = null;
			text = null;
			dALReports = null;
		}
	}

	private void ApplySearchGridSettings()
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[2].Width = 100;
			grdAllRecords.RootTable.Columns[3].Width = 180;
			grdAllRecords.RootTable.Columns[5].Width = 160;
			grdAllRecords.RootTable.Columns[6].Width = 160;
			grdAllRecords.RootTable.Columns[7].Width = 450;
			grdAllRecords.RootTable.Columns[10].Width = 80;
			grdAllRecords.RootTable.Columns[10].Caption = "Modified";
			grdAllRecords.RootTable.Columns[8].Width = 100;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.TextBox;
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) == 0 && mobjControlList["grdAllRecords.SVchr"] != null) ? true : false)
			{
				grdAllRecords.RootTable.Columns[9].Visible = true;
				grdAllRecords.RootTable.Columns[9].ButtonStyle = ButtonStyle.ButtonCell;
				grdAllRecords.RootTable.Columns[9].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdAllRecords.RootTable.Columns[9].ButtonText = grdAllRecords.RootTable.Columns[9].Caption;
			}
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				if (column.Index != 7)
				{
					column.EditType = EditType.NoEdit;
				}
			}
			if (grdAllRecords.RootTable != null)
			{
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns[10], ConditionOperator.Equal, "True");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
			}
			ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.ShowEmptyFields = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click_1(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Searching. Please wait.....");
			if (lstSearchShops.SelectedItems.Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_ShopPrice"));
				lstSearchShops.Focus();
			}
			else
			{
				SearchSavedVouchers();
			}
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			frmShowVoucherHelp frmShowVoucherHelp2 = new frmShowVoucherHelp();
			string text = Conversions.ToString(grdAllRecords.GetValue(8));
			switch (text)
			{
			case "0":
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoVoucherFound"));
				return;
			case null:
			case "''":
				if (0 == 0)
				{
					break;
				}
				goto default;
			default:
			{
				ModUtlGlobalFunctions.ApplyStyleSheet(frmShowVoucherHelp2, frmShowVoucherHelp2.Name);
				IntegrationDAL integrationDAL = new IntegrationDAL();
				string[] array = text.Split(',');
				string text2 = string.Empty;
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					text2 = text2 + "'" + text3 + "',";
				}
				if (text2.Length > 0)
				{
					text2 = Strings.Left(text2, checked(text2.Length - 1));
				}
				DataTable voucherDetail = integrationDAL.GetVoucherDetail(text2);
				if (voucherDetail.Rows.Count > 0)
				{
					frmShowVoucherHelp2.objDT = voucherDetail;
					frmShowVoucherHelp2.ShowDialog();
					return;
				}
				break;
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

	public bool GetGLFinancialYearStatus(string vouchercode, int locationId)
	{
		bool result;
		try
		{
			string commandText = "select status from tblGlDefFinancialYearstatus where financial_year_id = (select finiancial_year_id from tblGlVoucher where voucher_code='" + vouchercode + "') and location_id=" + Conversions.ToString(locationId) + "";
			string left = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			result = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Closed", TextCompare: false) != 0) ? true : false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabShopClosingVoucher.SelectedIndex == 1)
			{
				if (grdAllRecords.RecordCount <= 0)
				{
					return;
				}
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				foreach (DataRow item in (IEnumerable)NewLateBinding.LateGet(grdAllRecords.DataSource, null, "Rows", new object[0], null, null, null))
				{
					int configuredGLCompany = GetConfiguredGLCompany(sqlTransaction, Conversions.ToInteger(item.ItemArray[1]));
					if (!GetGLFinancialYearStatus(Strings.Trim(Conversions.ToString(Interaction.IIf(Conversions.ToBoolean(NewLateBinding.LateGet(item.ItemArray[8], null, "Contains", new object[1] { "," }, null, null, null)), ((string[])NewLateBinding.LateGet(item.ItemArray[8], null, "split", new object[1] { "," }, null, null, null))[0], RuntimeHelpers.GetObjectValue(item.ItemArray[8])))), configuredGLCompany))
					{
						Interaction.MsgBox("Deletion of voucher can't be processed as some financial years have been closed in Lightwave. Please change financial year status to open first and then retry", MsgBoxStyle.Critical);
						return;
					}
				}
				sqlTransaction.Commit();
				string text = "";
				text = ((grdAllRecords.RecordCount <= 1) ? ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete") : "You are going to delete the vouchers against all the records showing in grid. Are you sure to delete?");
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = MessageBox.Show(text, "Candela", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button2);
				}
				if (dialogResult != DialogResult.Yes)
				{
					return;
				}
				if (grdAllRecords.RecordCount > 1)
				{
					DataTable dataTable = (DataTable)grdAllRecords.DataSource;
					{
						foreach (DataRow row in dataTable.Rows)
						{
							string condition = row[0].ToString() + "," + row[1].ToString() + "," + row[4].ToString();
							Delete(condition);
						}
						return;
					}
				}
				Delete();
			}
			else if (TabShopClosingVoucher.SelectedIndex == 3)
			{
				if (grdSearchPostedPV.RecordCount > 0)
				{
					DialogResult dialogResult2 = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					}
					if (dialogResult2 == DialogResult.Yes)
					{
						DeletePV();
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
					}
				}
			}
			else if (TabShopClosingVoucher.SelectedIndex == 5 && grdSearchSupplierV.RecordCount > 0)
			{
				DialogResult dialogResult3 = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult3 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				}
				if (dialogResult3 == DialogResult.Yes)
				{
					DeleteSV();
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
					GetAllSupplierVoucher();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optSearchAll_Click(object sender, EventArgs e)
	{
		btnSearch_Click_1(null, null);
	}

	private void optSearchTopMost_Click(object sender, EventArgs e)
	{
		btnSearch_Click_1(null, null);
	}

	private void btnGenerateSupplierSearchVoucher_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Searching. Please wait.....");
			GetAllSupplierVoucher();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnGenerateSupplierVoucher_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Searching. Please wait.....");
			Application.DoEvents();
			DataTable allSupplierPayment = GetAllSupplierPayment();
			Application.DoEvents();
			grdPostSupplierV.DataSource = allSupplierPayment;
			Application.DoEvents();
			grdPostSupplierV.RetrieveStructure();
			Application.DoEvents();
			ApplySVGridSettings();
			Application.DoEvents();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnGeneratePV_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Searching. Please wait.....");
			Application.DoEvents();
			DataTable allPendingPurchases = GetAllPendingPurchases();
			Application.DoEvents();
			grdPostPurchaseV.DataSource = allPendingPurchases;
			Application.DoEvents();
			grdPostPurchaseV.RetrieveStructure();
			Application.DoEvents();
			ApplyPVGridSettings();
			Application.DoEvents();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private DataTable GetAllSupplierVoucher()
	{
		string text = "";
		DAL.DALReports dALReports = new DAL.DALReports();
		try
		{
			text = "select CONVERT(bit, 0) AS Selected,Id,\tSupplier_Payment_Id,    Supplier_Account_Id,\tSupplier_Id,\tShop_Id,\tSupplier_Name,\tBank_Name,\tPayment_Type,\tPayment_Date,\tVoucher_Date,\tAmount,\tVoucherCode,\tIsDeleted from tblSuppliervoucherposted where CONVERT(datetime, CONVERT(varchar, LEFT(Voucher_Date, 11), 102), 102) between  '" + dtSupplierSearchFrom.Value.Date.ToString("yyyy-MM-dd") + "' and '" + dtSupplierSearchTo.Value.Date.ToString("yyyy-MM-dd") + "'";
			DataTable dataTable = dALReports.GetDataTable(text);
			Application.DoEvents();
			grdSearchSupplierV.DataSource = dataTable;
			Application.DoEvents();
			grdSearchSupplierV.RetrieveStructure();
			Application.DoEvents();
			ApplySearchSVGridSettings();
			Application.DoEvents();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		DataTable result = default(DataTable);
		return result;
	}

	private DataTable GetAllSupplierPayment()
	{
		string text = "";
		DAL.DALReports dALReports = new DAL.DALReports();
		DataTable result = default(DataTable);
		try
		{
			text = "SELECT tblSupplierAccounts.supp_account_id AS SupplierAccountID,tblSupplierAccounts.transaction_id AS SupplierPaymentID, tblSupplierAccounts.shop_id AS ShopID ,tblDefShops.shop_name AS ShopName,tblDefShops.shop_code AS ShopCode,tblSupplierAccounts.supplier_id AS SupplierID, tblDefSuppliers.field_name AS SupplierName,tblDefSuppliers.field_code AS SupplierCode,tblSupplierAccounts.amount AS Amount,tblSupplierAccounts.tranaction_date AS TransactionDate,tblSupplierPayments.bank_name AS BankName,tblSupplierPayments.cheque_no AS ChequeNo  FROM tblSupplierAccounts  INNER JOIN tblSupplierPayments ON tblSupplierPayments.supplier_payment_id=tblSupplierAccounts.transaction_id AND tblSupplierPayments.shop_id=tblSupplierAccounts.shop_id  INNER JOIN tblDefSuppliers ON tblDefSuppliers.supplier_id=tblSupplierAccounts.supplier_id  INNER JOIN tblDefShops ON tblDefShops.shop_id=tblSupplierAccounts.shop_id  LEFT JOIN tblShopConfiguration ON tblShopConfiguration.shop_id = tblSupplierAccounts.shop_id and config_name ='isGLIntegratedForShop' WHERE tblSupplierAccounts.transaction_type='Payment' AND tblSupplierAccounts.shop_id <> -99 and tblSupplierPayments.payment_type_id=3 AND tblSupplierAccounts.supp_account_id  NOT IN (select Supplier_Account_Id from tblSuppliervoucherposted where tblSuppliervoucherposted.Supplier_Account_Id=tblSupplierAccounts.supp_account_id and tblSuppliervoucherposted.Shop_Id=tblSupplierAccounts.shop_id) AND tblSupplierAccounts.tranaction_date BETWEEN '" + dtSupplierFrom.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + dtSupplierTo.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and UPPER(tblShopConfiguration.config_value)='TRUE' ORDER BY tblSupplierAccounts.shop_id,tblSupplierAccounts.transaction_id DESC ";
			DataTable dataTable = dALReports.GetDataTable(text);
			result = dataTable;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private DataTable GetAllPendingPurchases()
	{
		string text = "";
		DAL.DALReports dALReports = new DAL.DALReports();
		string empty = string.Empty;
		string empty2 = string.Empty;
		DataTable result = default(DataTable);
		try
		{
			text = "SELECT     'Purchase' as PurchaseType,tblDefSuppliers.field_name AS [Supplier Name], tblSupplierInvoice.invoice_id as [Invoice Id], tblSupplierInvoice.shop_id as [Shop Id], tblSupplierInvoice.supplier_id as [Supplier Id],  \trtrim(tblSupplierInvoice.invoice_no) AS [Invoice No],tblSupplierInvoice.batch_no AS [Batch No], tblSupplierInvoice.invoice_date AS [Invoice Date], \tA.Qty as [Qty],Isnull(tblSupplierInvoice.Adjustment_amount,0)  as AdjustmentAmt,Isnull(tblSupplierInvoice.sales_tax,0) as SaleTax, ISNULL(tblSupplierInvoice.invoice_amount, 0) + ISNULL(tblSupplierInvoice.LoadingExp, 0) + ISNULL(tblSupplierInvoice.FreightExp, 0) + ISNULL(tblSupplierInvoice.OtherExp, 0)     + ISNULL(tblSupplierInvoice.sales_tax, 0) + ISNULL(tblSupplierInvoice.adjustment_amount, 0) AS [Net Amount], tblSupplierInvoice.GRN_Comment as [Comments],      tblDefShops.shop_name as [Shop Name]    FROM         tblSupplierInvoice INNER JOIN    tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id INNER JOIN    tblDefShops ON tblSupplierInvoice.shop_id = tblDefShops.shop_id LEFT OUTER JOIN    (SELECT     shop_id, Batch_No, SUM(transfer_quantity) AS Qty    FROM          tblProductionInventory    WHERE      (batch_type = 'Purchase')    GROUP BY shop_id, Batch_No) AS A ON A.shop_id = tblSupplierInvoice.shop_id AND A.Batch_No = tblSupplierInvoice.batch_no LEFT OUTER JOIN    tblSupplierAccounts ON tblSupplierInvoice.invoice_id = tblSupplierAccounts.transaction_id AND tblSupplierInvoice.shop_id = tblSupplierAccounts.shop_id AND     tblSupplierAccounts.transaction_type = 'Purchase' LEFT OUTER JOIN    tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id AND tblSupplierInvoice.shop_id = tblPurchaseOrders.shop_id AND     tblSupplierInvoice.UserType = tblPurchaseOrders.UserType    WHERE     (tblSupplierInvoice.invoice_no <> 'ClosingInv') AND (ISNULL(tblSupplierInvoice.IsAssembly, 0) <> 1) AND   ((ISNULL(tblSupplierInvoice.invoice_amount, 0) + ISNULL(tblSupplierInvoice.LoadingExp, 0) + ISNULL(tblSupplierInvoice.FreightExp, 0) + ISNULL(tblSupplierInvoice.OtherExp, 0) + ISNULL(tblSupplierInvoice.sales_tax, 0) + ISNULL(tblSupplierInvoice.adjustment_amount, 0)) <> 0) AND    tblSupplierInvoice.invoice_date  BETWEEN '" + dtPurchaseFrom.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + dtPurchaseTo.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "'   and (tblSupplierInvoice.voucher_code1 is null or tblSupplierInvoice.voucher_code1='')    AND tblSupplierInvoice.shop_id not in (select distinct shop_id from tblshopconfiguration where config_name='isGLIntegratedForShop' and config_value='False' )    AND tblSupplierInvoice.supplier_id not in (select isnull(config_value,0) from tblrcmsconfiguration where config_name='AssemblySupplierID')    union ALL    SELECT     'Return' as [PurchaseType],tblDefSuppliers.field_name AS [Supplier Name],tblSuppPurchaseReturn.return_id as [Invoice Id], tblSuppPurchaseReturn.shop_id as [Shop Id],tblSuppPurchaseReturn.supplier_id as [Supplier Id], \ttblSuppPurchaseReturn.return_no AS [Invoice No], tblSuppPurchaseReturn.return_batchno AS [Batch No],tblSuppPurchaseReturn.return_date AS [Invoice Date],  \tRetQty.ReturnQty as [Qty], 0 as SaleTax,0  as AdjustmentAmt,tblSupplierAccounts.amount AS [Net Amount], tblSuppPurchaseReturn.comments as [Comments], \t tblDefShops.shop_name as [Shop Name]    FROM         tblDefSuppliers INNER JOIN    tblSuppPurchaseReturn INNER JOIN    tblSupplierAccounts ON tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id AND tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id ON     tblDefSuppliers.supplier_id = tblSuppPurchaseReturn.supplier_id INNER JOIN    tblDefShops ON tblSuppPurchaseReturn.shop_id = tblDefShops.shop_id LEFT OUTER JOIN    tblSupplierInvoice ON tblSuppPurchaseReturn.invoice_id = tblSupplierInvoice.invoice_id AND    tblSuppPurchaseReturn.shop_id = tblSupplierInvoice.shop_id LEFT OUTER JOIN    (SELECT     shop_id, Batch_No, SUM(transfer_quantity) AS ReturnQty    FROM          tblProductionInventory    WHERE      (batch_type = 'Return')    GROUP BY shop_id, Batch_No) AS RetQty ON tblSuppPurchaseReturn.return_batchno = RetQty.Batch_No AND     tblSuppPurchaseReturn.shop_id = RetQty.shop_id    WHERE     (tblSupplierAccounts.transaction_type = 'Return') AND   tblSuppPurchaseReturn.return_date between '" + dtPurchaseFrom.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + dtPurchaseTo.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and (tblSuppPurchaseReturn.voucher_code is null or tblSuppPurchaseReturn.voucher_code='')  AND tblSuppPurchaseReturn.shop_id not in (select distinct shop_id from tblshopconfiguration where config_name='isGLIntegratedForShop' and config_value='False' )  AND tblSuppPurchaseReturn.supplier_id not in (select isnull(config_value,0) from tblrcmsconfiguration where config_name='AssemblySupplierID')  ORDER BY [Shop Id],[Invoice Id] DESC ";
			DataTable dataTable = dALReports.GetDataTable(text);
			result = dataTable;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void ApplySearchSVGridSettings()
	{
		checked
		{
			try
			{
				int num = grdSearchSupplierV.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdSearchSupplierV.RootTable.Columns[num2].FormatString = "";
					num2++;
				}
				grdSearchSupplierV.RootTable.Columns[0].ActAsSelector = true;
				grdSearchSupplierV.RootTable.Columns[2].Visible = false;
				grdSearchSupplierV.RootTable.Columns[3].Visible = false;
				grdSearchSupplierV.RootTable.Columns[1].Visible = false;
				grdSearchSupplierV.RootTable.Columns[4].Visible = false;
				grdSearchSupplierV.RootTable.Columns[5].Visible = false;
				grdSearchSupplierV.RootTable.Columns[6].Width = 171;
				grdSearchSupplierV.RootTable.Columns[7].Width = 171;
				grdSearchSupplierV.RootTable.Columns[8].Width = 100;
				grdSearchSupplierV.RootTable.Columns[9].Width = 120;
				grdSearchSupplierV.RootTable.Columns[10].Width = 120;
				grdSearchSupplierV.RootTable.Columns[11].Width = 120;
				grdSearchSupplierV.RootTable.Columns[12].Width = 200;
				grdSearchSupplierV.RootTable.Columns[13].Width = 120;
				grdSearchSupplierV.AllowEdit = InheritableBoolean.True;
				foreach (GridEXColumn column in grdSearchSupplierV.RootTable.Columns)
				{
					if (column.Index != 0)
					{
						column.EditType = EditType.NoEdit;
					}
				}
				if (grdSearchSupplierV.RootTable != null)
				{
					GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdSearchSupplierV.RootTable.Columns[13], ConditionOperator.Equal, "True");
					gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
					grdSearchSupplierV.RootTable.FormatConditions.Add(gridEXFormatCondition);
				}
				ApplyGridCaptions(Name, "Supplier Voucher", grdSearchSupplierV);
				grdSearchSupplierV.ShowEmptyFields = false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void ApplySVGridSettings()
	{
		checked
		{
			try
			{
				int num = grdPostSupplierV.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdPostSupplierV.RootTable.Columns[num2].FormatString = "";
					num2++;
				}
				grdPostSupplierV.RootTable.Columns[0].Visible = false;
				grdPostSupplierV.RootTable.Columns[1].Visible = false;
				grdPostSupplierV.RootTable.Columns[2].Visible = false;
				grdPostSupplierV.RootTable.Columns[4].Visible = false;
				grdPostSupplierV.RootTable.Columns[5].Visible = false;
				grdPostSupplierV.RootTable.Columns[7].Visible = false;
				grdPostSupplierV.RootTable.Columns[3].Width = 180;
				grdPostSupplierV.RootTable.Columns[6].Width = 180;
				grdPostSupplierV.RootTable.Columns[8].Width = 150;
				grdPostSupplierV.RootTable.Columns[9].Width = 200;
				grdPostSupplierV.RootTable.Columns[10].Width = 250;
				grdPostSupplierV.RootTable.Columns[11].Width = 262;
				grdPostSupplierV.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				foreach (GridEXColumn column in grdPostSupplierV.RootTable.Columns)
				{
					column.EditType = EditType.NoEdit;
				}
				ApplyGridCaptions(Name, "Supplier Payment", grdPostSupplierV);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void ApplyPVGridSettings()
	{
		checked
		{
			try
			{
				int num = grdPostPurchaseV.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdPostPurchaseV.RootTable.Columns[num2].FormatString = "";
					num2++;
				}
				grdPostPurchaseV.RootTable.Columns[2].Visible = false;
				grdPostPurchaseV.RootTable.Columns[3].Visible = false;
				grdPostPurchaseV.RootTable.Columns[4].Visible = false;
				grdPostPurchaseV.RootTable.Columns[7].Width = 90;
				grdPostPurchaseV.RootTable.Columns[5].Width = 65;
				grdPostPurchaseV.RootTable.Columns[12].Width = 260;
				grdPostPurchaseV.RootTable.Columns[1].Width = 120;
				grdPostPurchaseV.RootTable.Columns[8].Width = 80;
				grdPostPurchaseV.RootTable.Columns[6].Width = 80;
				grdPostPurchaseV.RootTable.Columns[13].Width = 110;
				grdPostPurchaseV.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				foreach (GridEXColumn column in grdPostPurchaseV.RootTable.Columns)
				{
					column.EditType = EditType.NoEdit;
				}
				ApplyGridCaptions(Name, "grdPostPurchaseV", grdPostPurchaseV);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool SupplierPaymentGLEntry(SupplierAccounts objSI, string ShopName, string SupplierName, string PaymentType, string BankName, SqlTransaction trans)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		try
		{
			objIntegration = new IntegrationDAL();
			objIntegration.ShopId = objSI.shop_id;
			objIntegration.Mode = "Save";
			objIntegration.DetailMode = "Save";
			objIntegration.DueDate = objSI.tranaction_date;
			empty = objIntegration.funGetShopConfigValue("gl_acc_cash_in_hand");
			if (empty != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "0", TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Cash in hand account is not mapped for " + ShopName);
				}
				else
				{
					empty2 = objIntegration.funGetShopConfigValue("gl_acc_Bank");
					if (empty2 != null)
					{
						if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "0", TextCompare: false) == 0)))
						{
							objIntegration.strVType = "CPV";
							objIntegration.VoucherDate = objSI.tranaction_date;
							objIntegration.Comments = "Paid to " + SupplierName.Trim() + ", Transaction Date:" + Conversions.ToString(objSI.tranaction_date) + "";
							objIntegration.master_dtlCode = Conversions.ToInteger(empty);
							if (!objIntegration.funSaveVoucherMaster(trans))
							{
								return false;
							}
							m_Voucher_Code1 = objIntegration.Voucher_Code;
							objIntegration.dtlCode = empty;
							objIntegration.dr_Amount = 0.0;
							objIntegration.cr_Amount = objSI.amount;
							objIntegration.Comments = "Paid to " + SupplierName.Trim() + ", Transaction Date:" + Conversions.ToString(objSI.tranaction_date) + "";
							objIntegration.Mode = "Save";
							if (!objIntegration.funSaveVoucherDetail(trans))
							{
								return false;
							}
							objIntegration.dtlCode = empty2;
							objIntegration.dr_Amount = objSI.amount;
							objIntegration.cr_Amount = 0.0;
							objIntegration.Comments = "Paid to " + SupplierName.Trim() + ", Transaction Date:" + Conversions.ToString(objSI.tranaction_date) + "";
							objIntegration.Mode = "Save";
							if (!objIntegration.funSaveVoucherDetail(trans))
							{
								return false;
							}
							ActivityLog activityLog = new ActivityLog();
							if (global::Utility.Utility.gblnDataLogEntry)
							{
								string mode = objIntegration.Mode;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Save", TextCompare: false) == 0)
								{
									objIntegration.strCompleteVoucher = objIntegration.strVoucherMaster + objIntegration.strEachVoucherDetail;
									activityLog.TableName = "tblGlVoucher";
									activityLog.SQL = objIntegration.strCompleteVoucher;
									activityLog.ShopID = objSI.shop_id;
									activityLog.SQLType = "INSERT";
									UtilityDAL.BuildSQLLog(activityLog, trans);
									objIntegration.strVoucherMaster = "";
									objIntegration.strEachVoucherDetail = "";
									objIntegration.strCompleteVoucher = "";
								}
							}
							if (!objIntegration.Update_SupplierPayment(m_Voucher_Code1, Conversions.ToString(objSI.transaction_id), Conversions.ToString(objSI.shop_id), trans))
							{
								return false;
							}
							string empty3 = string.Empty;
							empty3 = "INSERT INTO [tblSupplierVoucherPosted]([Supplier_Payment_Id],[Supplier_Account_Id],[Supplier_Id],[Shop_Id],[Supplier_Name],[Bank_Name],[Payment_Type],[Payment_Date],[Voucher_Date],[Amount],[VoucherCode],[IsDeleted]) values('" + Conversions.ToString(objSI.transaction_id) + "','" + Conversions.ToString(objSI.supp_account_id) + "'," + Conversions.ToString(objSI.supplier_id) + ",'" + Conversions.ToString(objSI.shop_id) + "','" + SupplierName + "','" + BankName + "','" + PaymentType + "','" + Conversions.ToString(objSI.tranaction_date) + "',getdate(),'" + Conversions.ToString(objSI.amount) + "','" + m_Voucher_Code1 + "',0)";
							string commandText = empty3;
							long RecrodAffected = 0L;
							if (!SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected))
							{
								return false;
							}
							activityLog = new ActivityLog();
							activityLog.SQLType = "Insert";
							activityLog.TableName = "tblSupplierVoucherPosted";
							activityLog.SQL = empty3;
							activityLog.ShopID = objSI.shop_id;
							UtilityDAL.BuildSQLLog(activityLog, trans);
							return true;
						}
						ModUtlGlobalFunctions.ShowValidationMessage("Supplier Payment Bank Account is not mapped for " + ShopName);
					}
					else
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Supplier Payment Bank Account is not mapped for " + ShopName);
					}
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Cash in hand account is not mapped for " + ShopName);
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

	private bool funNewGLEntry(SupplierInvoice objSI, string PurchaseType, string SupplierName, SqlTransaction trans)
	{
		try
		{
			m_Voucher_Code1 = "";
			m_Voucher_Code2 = "";
			objIntegration = new IntegrationDAL();
			if (Conversion.Val(objSI.invoice_amount) == 0.0)
			{
				return true;
			}
			objIntegration.strVType = "PV";
			objIntegration.ShopId = objSI.shop_id;
			objIntegration.VoucherDate = objSI.invoice_date;
			objIntegration.DueDate = objSI.due_date;
			objIntegration.Comments = "Purchase from " + objSI.GRN_Comment.Trim();
			objIntegration.Mode = "Save";
			objIntegration.DetailMode = "Save";
			if (!objIntegration.funSaveVoucherMaster(trans))
			{
				return false;
			}
			m_Voucher_Code1 = objIntegration.Voucher_Code;
			if (!funDetailInsertion(objSI, trans))
			{
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode.ToString().Trim(), global::Utility.Utility.EnumSaleTransactionType.Cash.ToString().Trim(), TextCompare: false) == 0)
			{
				int num = Conversions.ToInteger(objIntegration.funGetShopConfigValue("gl_acc_cash_in_hand"));
				if (num <= 0)
				{
					Interaction.MsgBox("GL Shop Cash in Hand Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				int num2 = objIntegration.funGetSupplierID(trans, objSI.supplier_id);
				if (num2 <= 0)
				{
					Interaction.MsgBox("GL Supplier Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				objIntegration.strVType = "CPV";
				objIntegration.VoucherDate = objSI.invoice_date;
				objIntegration.DueDate = objSI.due_date;
				objIntegration.Mode = "Save";
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = "Paid to " + objSI.GRN_Comment.Trim() + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				else
				{
					objIntegration.Comments = "Paid to " + objSI.GRN_Comment.Trim();
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
				}
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString().Trim();
				}
				objIntegration.master_dtlCode = num;
				if (!objIntegration.funSaveVoucherMaster(trans))
				{
					return false;
				}
				m_Voucher_Code2 = objIntegration.Voucher_Code;
				objIntegration.dtlCode = Conversions.ToString(num);
				objIntegration.dr_Amount = 0.0;
				objIntegration.cr_Amount = objSI.total_amount;
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = "Paid to " + objSI.GRN_Comment.Trim() + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				else
				{
					objIntegration.Comments = "Paid to " + objSI.GRN_Comment.Trim();
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no.ToString().Trim();
				}
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString().Trim();
				}
				objIntegration.Mode = "Save";
				if (!objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
				objIntegration.dtlCode = Conversions.ToString(num2);
				objIntegration.dr_Amount = objSI.total_amount;
				objIntegration.cr_Amount = 0.0;
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = "Paid to " + objSI.GRN_Comment.Trim() + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				else
				{
					objIntegration.Comments = "Paid to " + objSI.GRN_Comment.Trim();
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
				}
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
				}
				objIntegration.Mode = "Save";
				if (!objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			ActivityLog activityLog = new ActivityLog();
			if (global::Utility.Utility.gblnDataLogEntry)
			{
				string mode = objIntegration.Mode;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Save", TextCompare: false) == 0)
				{
					objIntegration.strCompleteVoucher = objIntegration.strVoucherMaster + objIntegration.strEachVoucherDetail;
					activityLog.TableName = "tblGlVoucher";
					activityLog.SQL = objIntegration.strCompleteVoucher;
					activityLog.ShopID = objSI.shop_id;
					activityLog.SQLType = "INSERT";
					UtilityDAL.BuildSQLLog(activityLog, trans);
					objIntegration.strVoucherMaster = "";
					objIntegration.strEachVoucherDetail = "";
					objIntegration.strCompleteVoucher = "";
				}
			}
			if (!objIntegration.Update_SuppInv(m_Voucher_Code1, m_Voucher_Code2, objSI.shop_id, trans, objSI.invoice_id))
			{
				return false;
			}
			string empty = string.Empty;
			empty = "INSERT INTO [tblPurchaseVoucherPosted]([Invoice_No],[Batch_No],[Shop_Id],[Supplier_Name],[Purchase_Type],[Purchase_Date],[Voucher_Date],[VoucherCode_Stock],[VoucherCode_CashPay],[Invoice_Amount],[IsDeleted]) values('" + objSI.invoice_no + "'," + Conversions.ToString(objSI.batch_no) + ",'" + Conversions.ToString(objSI.shop_id) + "','" + SupplierName + "','" + PurchaseType + "','" + Conversions.ToString(objSI.invoice_date) + "',getdate(),'" + m_Voucher_Code1 + "','" + m_Voucher_Code2 + "'," + Conversions.ToString(objSI.total_amount) + ",0)";
			string commandText = empty;
			long RecrodAffected = 0L;
			if (!SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected))
			{
				return false;
			}
			activityLog = new ActivityLog();
			activityLog.SQLType = "Insert";
			activityLog.TableName = "tblShopVoucherGeneration";
			activityLog.SQL = empty;
			activityLog.ShopID = objSI.shop_id;
			UtilityDAL.BuildSQLLog(activityLog, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funDetailInsertion(SupplierInvoice objSI, SqlTransaction trans, string VCode = "")
	{
		int num = 0;
		string text = string.Empty;
		string empty = string.Empty;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		checked
		{
			try
			{
				int num6 = objIntegration.funGetSupplierID(trans, objSI.supplier_id);
				int num7 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_deducted"));
				int num8 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_loading_expense"));
				int num9 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_freight_expense"));
				int num10 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_other_expense"));
				int num11 = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account")));
				int num12 = objIntegration.funGetAdvanceTaxSupplierID(trans, objSI.supplier_id);
				if (num6 <= 0)
				{
					Interaction.MsgBox("GL Supplier Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				objIntegration.dtlCode = Conversions.ToString(num6);
				objIntegration.dr_Amount = 0.0;
				objIntegration.cr_Amount = objSI.total_amount;
				objIntegration.Comments = "GRN Entry";
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString().Trim();
				}
				if (objSI.invoice_date.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice Date:" + Conversions.ToString(objSI.invoice_date);
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
				}
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				if (objSI.GRN_Comment.Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
				}
				SupplierInvoice supplierInvoice = objSI;
				empty = Conversions.ToString(Interaction.IIf(supplierInvoice.LoadingExp != 0.0, "Loading Expense:" + Conversions.ToString(supplierInvoice.LoadingExp), ""));
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, string.Empty, TextCompare: false) == 0) ? Conversions.ToString(Interaction.IIf(supplierInvoice.FreightExp != 0.0, "Freight Expense:" + Conversions.ToString(supplierInvoice.FreightExp), "")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, Interaction.IIf(supplierInvoice.FreightExp != 0.0, ",Freight Expense:" + Conversions.ToString(supplierInvoice.FreightExp), ""))));
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, string.Empty, TextCompare: false) == 0) ? Conversions.ToString(Interaction.IIf(supplierInvoice.OtherExp != 0.0, "Other Expense:" + Conversions.ToString(supplierInvoice.OtherExp), "")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, Interaction.IIf(supplierInvoice.OtherExp != 0.0, ",Other Expense:" + Conversions.ToString(supplierInvoice.OtherExp), ""))));
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, string.Empty, TextCompare: false) == 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(",", Interaction.IIf(supplierInvoice.sales_tax != 0.0, "Sale Tax:" + Conversions.ToString(supplierInvoice.sales_tax), ""))) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, Interaction.IIf(supplierInvoice.sales_tax != 0.0, ",Sale Tax:" + Conversions.ToString(supplierInvoice.sales_tax), ""))));
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, string.Empty, TextCompare: false) == 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(",", Interaction.IIf(supplierInvoice.advance_tax != 0.0, "Advance Tax:" + Conversions.ToString(supplierInvoice.advance_tax), ""))) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, Interaction.IIf(supplierInvoice.advance_tax != 0.0, ",Advance Tax:" + Conversions.ToString(supplierInvoice.advance_tax), ""))));
				objIntegration.Comments = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(objIntegration.Comments, Interaction.IIf(empty.Trim().Length > 0, ",[" + empty + "]", "")));
				supplierInvoice = null;
				objIntegration.Mode = "Save";
				num3 += Math.Round(objIntegration.cr_Amount, global::Utility.Utility.gintAmountRound);
				if (!objIntegration.funSaveVoucherDetail(trans, VCode))
				{
					return false;
				}
				double num14;
				double advance_tax;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "False", TextCompare: false) == 0)
				{
					if (num11 <= 0)
					{
						Interaction.MsgBox("GL Stock Value Account is invalid", MsgBoxStyle.Information);
						return false;
					}
					double num13 = objIntegration.funGetStockValue(trans, objSI.batch_no) + Conversion.Val(objSI.adjustment_amount);
					objIntegration.dtlCode = Conversions.ToString(num11);
					objIntegration.dr_Amount = objSI.total_amount - (Conversion.Val(objSI.sales_tax) + Conversion.Val(objSI.advance_tax));
					num14 = objIntegration.funGetSalesTax(trans, objSI.batch_no) + Conversion.Val(objSI.sales_tax);
					advance_tax = objSI.advance_tax;
					num5 = objIntegration.dr_Amount;
					if (objSI.FreightExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.FreightExp;
					}
					if (objSI.LoadingExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.LoadingExp;
					}
					if (objSI.OtherExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.OtherExp;
					}
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "GRN Entry";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString().Trim();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					bool flag = objIntegration.funSaveVoucherDetail(trans, VCode);
					num4 = objIntegration.dr_Amount;
					if (!flag)
					{
						return false;
					}
				}
				else
				{
					int num15 = 0;
					int num16 = 0;
					num = 0;
					foreach (ProductionInventory item in objSI.lstProInventory)
					{
						num15 = GetLineItem(trans, item.Product_Item_ID);
						if (Conversion.Val(LItemMapping(trans, num15)) <= 0.0)
						{
							Interaction.MsgBox("Line Item '" + GetLItemName(trans, num15) + "' is not mapped", MsgBoxStyle.Information);
							return false;
						}
						text = text + "," + Conversions.ToString(num15);
					}
					text = Strings.Right(text, Strings.Len(text) - 1);
					string[] array = Strings.Split(text, ",");
					ArrayList arrayList = new ArrayList();
					int num17 = array.Length - 1;
					int num18 = 0;
					while (true)
					{
						int num19 = num18;
						int num20 = num17;
						if (num19 > num20)
						{
							break;
						}
						if (!arrayList.Contains(array[num18].Trim()))
						{
							arrayList.Add(array[num18].Trim());
						}
						num18++;
					}
					string[] array2 = new string[arrayList.Count - 1 + 1];
					arrayList.CopyTo(array2);
					int num21 = array2.Length - 1;
					num18 = 0;
					while (true)
					{
						int num22 = num18;
						int num20 = num21;
						if (num22 > num20)
						{
							break;
						}
						num16 = Conversions.ToInteger(array2[num18]);
						double num23 = 0.0;
						foreach (ProductionInventory item2 in objSI.lstProInventory)
						{
							num15 = GetLineItem(trans, item2.Product_Item_ID);
							if (num15 == num16)
							{
								if (item2.quantity_perunit == 0.0)
								{
									item2.quantity_perunit = 1.0;
								}
								num23 += item2.Total_Amount;
							}
							objIntegration.dtlCode = Conversions.ToString(Conversion.Val(LItemMapping(trans, num16)));
							objIntegration.dr_Amount = num23;
							objIntegration.cr_Amount = 0.0;
							objIntegration.Comments = "GRN Entry";
							if (objSI.bill_no.Trim().Length > 0)
							{
								objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
							}
							if (objSI.batch_no.ToString().Trim().Length > 0)
							{
								objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
							}
							if (objSI.invoice_no.ToString().Trim().Length > 0)
							{
								objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
							}
							if (objSI.GRN_Comment.Trim().Length > 0)
							{
								objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
							}
							objIntegration.Mode = "Save";
						}
						if (num18 == 0)
						{
							objIntegration.dr_Amount = num23 + objSI.adjustment_amount;
						}
						else
						{
							objIntegration.dr_Amount = num23;
						}
						num2 += objIntegration.dr_Amount;
						num5 += Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound);
						if ((num18 == array2.Length - 1 && Conversion.Val(objSI.sales_tax) <= 0.0) ? true : false)
						{
							double num24 = 0.0;
							num24 = Math.Round(Math.Round(num5 + objSI.LoadingExp + objSI.FreightExp + objSI.OtherExp + objSI.advance_tax, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero) - Math.Round(num3, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero), global::Utility.Utility.gintAmountRound);
							if (num24 > 0.0)
							{
								objIntegration.dr_Amount -= Math.Round(Math.Abs(num24), global::Utility.Utility.gintAmountRound);
								num5 -= Math.Round(Math.Abs(num24), global::Utility.Utility.gintAmountRound);
							}
							else if (num24 < 0.0)
							{
								objIntegration.dr_Amount += Math.Round(Math.Abs(num24), global::Utility.Utility.gintAmountRound);
								num5 += Math.Round(Math.Abs(num24), global::Utility.Utility.gintAmountRound);
							}
						}
						if (!objIntegration.funSaveVoucherDetail(trans, VCode))
						{
							return false;
						}
						num18++;
					}
					num4 = num5;
				}
				if (objSI.LoadingExp != 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num8);
					objIntegration.dr_Amount = objSI.LoadingExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Loading Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString().Trim();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num2 += objIntegration.dr_Amount;
					num4 += Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound);
					if (!objIntegration.funSaveVoucherDetail(trans, VCode))
					{
						return false;
					}
				}
				if (objSI.FreightExp != 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num9);
					objIntegration.dr_Amount = objSI.FreightExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Freight Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num2 += objIntegration.dr_Amount;
					num4 += Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound);
					if (!objIntegration.funSaveVoucherDetail(trans, VCode))
					{
						return false;
					}
				}
				if (objSI.OtherExp != 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num10);
					objIntegration.dr_Amount = objSI.OtherExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Other Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString().Trim();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num2 += objIntegration.dr_Amount;
					num4 += Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound);
					if (!objIntegration.funSaveVoucherDetail(trans, VCode))
					{
						return false;
					}
				}
				num14 = Conversion.Val(objSI.sales_tax);
				advance_tax = Conversion.Val(objSI.advance_tax);
				if (num14 > 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num7);
					objIntegration.dr_Amount = num14;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Sale Tax against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString().Trim();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num2 += objIntegration.dr_Amount;
					num4 += Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound);
					double num25 = Math.Abs(num4);
					if ((num25 - Math.Floor(num25)).ToString().Length - 2 >= 4)
					{
						num4 = Math.Round(num4, global::Utility.Utility.gintAmountRound);
					}
				}
				if (num5 == 0.0)
				{
					bool flag2 = false;
					throw new Exception("Critical failure, some problem exist, may be unit_price is zero, please contact Lumensoft");
				}
				objIntegration.dr_Amount = Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound);
				num4 += Math.Round(Conversion.Val(objSI.advance_tax), global::Utility.Utility.gintAmountRound);
				double num26 = Math.Abs(num4);
				if ((num26 - Math.Floor(num26)).ToString().Length - 2 >= 4)
				{
					num4 = Math.Round(num4, global::Utility.Utility.gintAmountRound);
				}
				double num27 = 0.0;
				num27 = Math.Round(Math.Round(num4, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero) - Math.Round(num3, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero), global::Utility.Utility.gintAmountRound);
				if (num27 < 0.0)
				{
					objIntegration.dr_Amount = Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound) + Math.Round(Math.Abs(num27), global::Utility.Utility.gintAmountRound);
					num4 = Math.Round(num4, global::Utility.Utility.gintAmountRound) + Math.Round(Math.Abs(num27), global::Utility.Utility.gintAmountRound);
				}
				else if (num27 > 0.0)
				{
					objIntegration.dr_Amount = Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound) - Math.Round(num27, global::Utility.Utility.gintAmountRound);
					num4 = Math.Round(num4, global::Utility.Utility.gintAmountRound) - Math.Round(Math.Abs(num27), global::Utility.Utility.gintAmountRound);
				}
				if (num14 > 0.0 && !objIntegration.funSaveVoucherDetail(trans, VCode))
				{
					return false;
				}
				num2 = ((!(Conversion.Val(objSI.sales_tax) > 0.0)) ? objSI.total_amount : (objSI.total_amount - Conversion.Val(objSI.sales_tax) + objSI.FreightExp + objSI.LoadingExp + objSI.OtherExp));
				if (advance_tax > 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num12);
					objIntegration.dr_Amount = advance_tax;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Advance Tax against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString().Trim();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
				}
				if (advance_tax > 0.0 && !objIntegration.funSaveVoucherDetail(trans, VCode))
				{
					return false;
				}
				if ((objSI.total_amount == num3 && num2 != num3) ? true : false)
				{
					num2 = objSI.total_amount;
				}
				num2 = ((!(Conversion.Val(objSI.advance_tax) > 0.0)) ? objSI.total_amount : (objSI.total_amount - Conversion.Val(objSI.advance_tax) + objSI.FreightExp + objSI.LoadingExp + objSI.OtherExp));
				if ((objSI.total_amount == num3 && num2 != num3) ? true : false)
				{
					num2 = objSI.total_amount;
				}
				if ((global::Utility.Utility.gintAmountRound == 0) | (global::Utility.Utility.gintAmountRound == 1))
				{
					if (Math.Round(num4, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero) != Math.Round(num3, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero))
					{
						bool flag2 = false;
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason, Please try again");
					}
				}
				else if (Math.Round(num4, 2, MidpointRounding.AwayFromZero) != Math.Round(num3, 2, MidpointRounding.AwayFromZero))
				{
					bool flag2 = false;
					throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason, Please try again");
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

	public int GetLineItem(SqlTransaction trans, int ProdItemID)
	{
		int num = 1;
		try
		{
			string commandText = "SELECT Line_Item_ID  FROM tblDefPRODUCTS where  PRODUCT_ID=  (select PRODUCT_ID from tblproductitem where product_item_Id=" + Conversions.ToString(ProdItemID) + ") ";
			ProdItemID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			return ProdItemID;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetLItemName(SqlTransaction trans, int LItem)
	{
		string result = default(string);
		try
		{
			string commandText = "select field_name from tblDefLineItems where Line_Item_id=" + Conversions.ToString(LItem) + "";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			result = text;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public int LItemMapping(SqlTransaction trans, int LItem)
	{
		int result = default(int);
		try
		{
			string commandText = "select gl_acc_LineItem from tblDefLineItems where Line_Item_id=" + Conversions.ToString(LItem) + "";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			result = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)), 0, RuntimeHelpers.GetObjectValue(objectValue)));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void dtpPVUpto_ValueChanged(object sender, EventArgs e)
	{
	}

	private void TabVoucherPosting_Click(object sender, EventArgs e)
	{
	}

	private void dtPurchaseTo_ValueChanged(object sender, EventArgs e)
	{
	}

	private void dtpPVFromdate_ValueChanged(object sender, EventArgs e)
	{
	}

	private void dtPurchaseFrom_ValueChanged(object sender, EventArgs e)
	{
	}

	private void btnSearchPostedPV_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Searching. Please wait.....");
			SearchSavedPVVouchers();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void SearchSavedPVVouchers()
	{
		string text = "";
		DAL.DALReports dALReports = new DAL.DALReports();
		string empty = string.Empty;
		string text2 = string.Empty;
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 6, "Searching Purchase\\Return posted vouchers, Please Wait...");
				frmProgressBar_Dynamic2.PB.Maximum = 6;
				frmProgressBar_Dynamic2.PB.Style = ProgressBarStyle.Blocks;
				frmProgressBar_Dynamic2.PB.Value++;
				Application.DoEvents();
				if (optGrnDate.Checked)
				{
					text2 = " Where CONVERT(datetime, CONVERT(varchar, LEFT(tblPurchaseVoucherPosted.Purchase_Date, 11), 102), 102) between  '" + dtpSearchGRNfrom.Value.Date.ToString("yyyy-MM-dd") + "' and '" + dtpSearchGRNTo.Value.Date.ToString("yyyy-MM-dd") + "'";
				}
				else if (optGRNPostingDate.Checked)
				{
					text2 = " Where CONVERT(datetime, CONVERT(varchar, LEFT(tblPurchaseVoucherPosted.Voucher_Date, 11), 102), 102) between  '" + dtpSearchGRNfrom.Value.Date.ToString("yyyy-MM-dd") + "' and '" + dtpSearchGRNTo.Value.Date.ToString("yyyy-MM-dd") + "'";
				}
				text = " SELECT CONVERT(bit, 0) AS Selected, tblPurchaseVoucherPosted.Id, tblPurchaseVoucherPosted.Purchase_Type,tblPurchaseVoucherPosted.Shop_Id AS [Shop Id],tblDefShops.shop_name as [Shop Name],  tblPurchaseVoucherPosted.Supplier_Name as [Supplier Name],tblPurchaseVoucherPosted.Batch_No as [Batch No], tblPurchaseVoucherPosted.Invoice_No as [Invoice No], tblPurchaseVoucherPosted.Purchase_Date AS [Purchase Date],  tblPurchaseVoucherPosted.Voucher_Date AS [Voucher Date],tblPurchaseVoucherPosted.Invoice_Amount  as [Invoice Amount],  tblPurchaseVoucherPosted.VoucherCode_Stock AS [Stock Voucher Code],tblPurchaseVoucherPosted.VoucherCode_CashPay AS [Cash Payment Voucher Code],  'Show Voucher' as [Show Voucher],IsNull(tblPurchaseVoucherPosted.isDeleted,0)  as IsDeleted  ,row_number() over(partition by tblPurchaseVoucherPosted.shop_id  order by tblPurchaseVoucherPosted.Purchase_Date desc) RowN FROM   tblPurchaseVoucherPosted INNER JOIN  tblDefShops ON tblPurchaseVoucherPosted.Shop_Id = tblDefShops.shop_id  " + text2 + " ";
				text += " order by tblPurchaseVoucherPosted.Purchase_Date desc ";
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value++;
				Application.DoEvents();
				DataTable dataTable = dALReports.GetDataTable(text);
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Populating Purchase\\Return posted Vouchers...";
				grdSearchPostedPV.DataSource = dataTable;
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value++;
				grdSearchPostedPV.RetrieveStructure();
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value++;
				ApplySearchPVGridSettings();
				frmProgressBar_Dynamic2.PB.Value++;
				Application.DoEvents();
				grdSearchPostedPV.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				frmProgressBar_Dynamic2.Close();
				DataTable dataTable = null;
				text = null;
				dALReports = null;
			}
		}
	}

	private void ApplySearchPVGridSettings()
	{
		try
		{
			grdSearchPostedPV.RootTable.Columns[1].Visible = false;
			grdSearchPostedPV.RootTable.Columns[3].Visible = false;
			grdSearchPostedPV.RootTable.Columns[11].Visible = false;
			grdSearchPostedPV.RootTable.Columns[12].Visible = false;
			grdSearchPostedPV.RootTable.Columns[15].Visible = false;
			grdSearchPostedPV.RootTable.Columns[0].ActAsSelector = true;
			grdSearchPostedPV.RootTable.Columns[6].Width = 80;
			grdSearchPostedPV.RootTable.Columns[0].Width = 40;
			grdSearchPostedPV.RootTable.Columns[4].Width = 120;
			grdSearchPostedPV.RootTable.Columns[5].Width = 160;
			grdSearchPostedPV.RootTable.Columns[7].Width = 90;
			grdSearchPostedPV.RootTable.Columns[8].Width = 100;
			grdSearchPostedPV.RootTable.Columns[9].Width = 100;
			grdSearchPostedPV.RootTable.Columns[10].Width = 90;
			grdSearchPostedPV.RootTable.Columns[6].FormatString = "";
			grdSearchPostedPV.RootTable.Columns[7].FormatString = "";
			grdSearchPostedPV.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSearchPostedPV.AllowEdit = InheritableBoolean.True;
			grdSearchPostedPV.RootTable.Columns[13].Visible = true;
			grdSearchPostedPV.RootTable.Columns[13].ButtonStyle = ButtonStyle.ButtonCell;
			grdSearchPostedPV.RootTable.Columns[13].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdSearchPostedPV.RootTable.Columns[13].ButtonText = grdSearchPostedPV.RootTable.Columns[13].Caption;
			grdSearchPostedPV.AllowEdit = InheritableBoolean.True;
			foreach (GridEXColumn column in grdSearchPostedPV.RootTable.Columns)
			{
				if (column.Index != 0)
				{
					column.EditType = EditType.NoEdit;
				}
			}
			if (grdSearchPostedPV.RootTable != null)
			{
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdSearchPostedPV.RootTable.Columns[14], ConditionOperator.Equal, "True");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdSearchPostedPV.RootTable.FormatConditions.Add(gridEXFormatCondition);
			}
			ApplyGridCaptions(Name, "grdSearchPostedPV", grdSearchPostedPV);
			grdSearchPostedPV.ShowEmptyFields = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdSearchPostedPV_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			frmShowVoucherHelp frmShowVoucherHelp2 = new frmShowVoucherHelp();
			int num = Conversions.ToInteger(grdSearchPostedPV.CurrentRow.Cells[3].Value);
			string text = Conversions.ToString(grdSearchPostedPV.CurrentRow.Cells[7].Value);
			string text2 = Conversions.ToString(grdSearchPostedPV.CurrentRow.Cells[6].Value);
			string strcondition = " and shop_id=" + Conversions.ToString(num);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSearchPostedPV.CurrentRow.Cells[2].Value.ToString(), "Purchase Return", TextCompare: false) == 0)
			{
				string voucherCode = new PurchaseReturnDAL().GetVoucherCode(num, text2, strcondition);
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
			}
			else
			{
				string voucherCode2 = new GRNDAL().GetVoucherCode(num, text2, strcondition);
				if ((voucherCode2 != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(voucherCode2, "''", TextCompare: false) != 0) ? true : false)
				{
					ModUtlGlobalFunctions.ApplyStyleSheet(frmShowVoucherHelp2, frmShowVoucherHelp2.Name);
					DataTable voucherDetail = new GRNDAL().GetVoucherDetail(voucherCode2);
					if (voucherDetail.Rows.Count > 0)
					{
						frmShowVoucherHelp2.objDT = voucherDetail;
						frmShowVoucherHelp2.ShowDialog();
						return;
					}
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

	private bool funNewGLEntryReturn(SuppPurchaseReturn objPR, string PurchaseType, string SupplierName, SqlTransaction trans)
	{
		try
		{
			m_Voucher_Code1 = "";
			m_Voucher_Code2 = "";
			objIntegration = new IntegrationDAL();
			if (objPR.return_amount == 0.0)
			{
				return true;
			}
			objIntegration.strVType = "PV";
			objIntegration.ShopId = objPR.shop_id;
			objIntegration.GLShopCode = objIntegration.funGetShopConfigValue("gl_shop_code");
			objIntegration.VoucherDate = objPR.return_date;
			objIntegration.DueDate = objPR.return_date;
			objIntegration.Mode = "Save";
			objIntegration.Comments = "Purchase Return No: " + objPR.return_no.Replace("'", "''") + ", Description: " + objPR.comments;
			if (!objIntegration.funSaveVoucherMaster(trans))
			{
				return false;
			}
			if (!funDetailInsertionReturn(objPR, trans))
			{
				return false;
			}
			ActivityLog activityLog = new ActivityLog();
			objIntegration.strCompleteVoucher = objIntegration.strVoucherMaster + objIntegration.strEachVoucherDetail;
			activityLog.TableName = "tblGlVoucher";
			activityLog.SQL = objIntegration.strCompleteVoucher;
			activityLog.ShopID = objPR.shop_id;
			activityLog.SQLType = "INSERT";
			UtilityDAL.BuildSQLLog(activityLog, trans);
			objIntegration.strVoucherMaster = "";
			objIntegration.strEachVoucherDetail = "";
			objIntegration.strCompleteVoucher = "";
			m_Voucher_Code1 = objIntegration.Voucher_Code;
			if (!objIntegration.Update_SuppPurRet(trans, objPR.return_id))
			{
				return false;
			}
			string empty = string.Empty;
			empty = "INSERT INTO [tblPurchaseVoucherPosted]([Invoice_No],[Batch_No],[Shop_Id],[Supplier_Name],[Purchase_Type],[Purchase_Date],[Voucher_Date],[VoucherCode_Stock],[VoucherCode_CashPay],[Invoice_Amount],[IsDeleted]) values('" + objPR.return_no + "'," + Conversions.ToString(objPR.return_batchno) + ",'" + Conversions.ToString(objPR.shop_id) + "','" + SupplierName + "','" + PurchaseType + "','" + Conversions.ToString(objPR.return_date) + "',getdate(),'" + m_Voucher_Code1 + "','" + m_Voucher_Code2 + "'," + Conversions.ToString(objPR.return_amount) + ",0)";
			string commandText = empty;
			long RecrodAffected = 0L;
			if (!SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected))
			{
				return false;
			}
			activityLog = new ActivityLog();
			activityLog.SQLType = "Insert";
			activityLog.TableName = "tblShopVoucherGeneration";
			activityLog.SQL = empty;
			activityLog.ShopID = objPR.shop_id;
			UtilityDAL.BuildSQLLog(activityLog, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funDetailInsertionReturn(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		int num = 0;
		string text = string.Empty;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		checked
		{
			try
			{
				int num6 = objIntegration.funGetSupplierID(trans, objPR.supplier_id);
				int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account"), out var result);
				if (num6 <= 0)
				{
					Interaction.MsgBox("GL Supplier Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				objIntegration.dtlCode = Conversions.ToString(num6);
				objIntegration.dr_Amount = Math.Round(Math.Abs(objPR.return_amount), global::Utility.Utility.gintAmountRound);
				objIntegration.cr_Amount = 0.0;
				if (objPR.comments.Trim().Length > 0)
				{
					objIntegration.Comments = objPR.comments.Trim().Replace("'", "''") + ",PR#: " + objPR.return_no.Replace("'", "''").Trim();
				}
				else
				{
					objIntegration.Comments = "PR#:" + objPR.return_no.Replace("'", "''").Trim();
				}
				objIntegration.Mode = "Save";
				num2 += Math.Round(objIntegration.dr_Amount, global::Utility.Utility.gintAmountRound);
				if (!objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "False", TextCompare: false) == 0)
				{
					double num7 = objIntegration.funGetStockValue(trans, objPR.return_batchno);
					objIntegration.dtlCode = Conversions.ToString(result);
					objIntegration.dr_Amount = 0.0;
					objIntegration.cr_Amount = Math.Round(Math.Abs(objPR.return_amount) - Math.Abs(Conversion.Val(objPR.sales_tax)), global::Utility.Utility.gintAmountRound);
					if (objPR.comments.Trim().Length > 0)
					{
						objIntegration.Comments = objPR.comments.Trim().Replace("'", "''") + ",PR#: " + objPR.return_no.Replace("'", "''");
					}
					else
					{
						objIntegration.Comments = "PR#:" + objPR.return_no.Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num3 += objIntegration.cr_Amount;
					num5 += Math.Round(objIntegration.cr_Amount, global::Utility.Utility.gintAmountRound);
					if (!objIntegration.funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					int num8 = 0;
					int num9 = 0;
					num = 0;
					foreach (ProductionInventory item in objPR.lstProInventory)
					{
						num8 = GetLineItem(trans, item.Product_Item_ID);
						text = text + "," + Conversions.ToString(num8);
					}
					text = Strings.Right(text, Strings.Len(text) - 1);
					string[] array = Strings.Split(text, ",");
					ArrayList arrayList = new ArrayList();
					int num10 = array.Length - 1;
					int num11 = 0;
					while (true)
					{
						int num12 = num11;
						int num13 = num10;
						if (num12 > num13)
						{
							break;
						}
						if (!arrayList.Contains(array[num11].Trim()))
						{
							arrayList.Add(array[num11].Trim());
						}
						num11++;
					}
					string[] array2 = new string[arrayList.Count - 1 + 1];
					arrayList.CopyTo(array2);
					int num14 = array2.Length - 1;
					num11 = 0;
					while (true)
					{
						int num15 = num11;
						int num13 = num14;
						if (num15 > num13)
						{
							break;
						}
						num9 = Conversions.ToInteger(array2[num11]);
						double num16 = 0.0;
						foreach (ProductionInventory item2 in objPR.lstProInventory)
						{
							num8 = GetLineItem(trans, item2.Product_Item_ID);
							if (num8 == num9)
							{
								num16 += item2.Total_Amount;
							}
							objIntegration.dtlCode = Conversions.ToString(Conversion.Val(LItemMapping(trans, num9)));
							objIntegration.dr_Amount = 0.0;
							if (objPR.comments.Trim().Length > 0)
							{
								objIntegration.Comments = objPR.comments.Trim().Replace("'", "''") + ",PR#: " + objPR.return_no.Replace("'", "''");
							}
							else
							{
								objIntegration.Comments = "PR#:" + objPR.return_no.Replace("'", "''");
							}
							objIntegration.Mode = "Save";
						}
						objIntegration.cr_Amount = Math.Abs(num16);
						num3 += Math.Round(objIntegration.cr_Amount, global::Utility.Utility.gintAmountRound);
						if ((num11 == array2.Length - 1 && Conversion.Val(Math.Abs(objPR.sales_tax)) <= 0.0) ? true : false)
						{
							double num17 = 0.0;
							num17 = Math.Round(Math.Round(num2, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero) - Math.Round(num3, global::Utility.Utility.gintAmountRound), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
							if (num17 < 0.0)
							{
								objIntegration.cr_Amount -= Math.Round(Math.Abs(num17), global::Utility.Utility.gintAmountRound);
								num3 = Math.Round(num3, global::Utility.Utility.gintAmountRound) - Math.Round(Math.Abs(num17), global::Utility.Utility.gintAmountRound);
							}
							else if (num17 > 0.0)
							{
								objIntegration.cr_Amount += Math.Round(Math.Abs(num17), global::Utility.Utility.gintAmountRound);
								num3 = Math.Round(num3, global::Utility.Utility.gintAmountRound) + Math.Round(Math.Abs(num17), global::Utility.Utility.gintAmountRound);
							}
						}
						if (!objIntegration.funSaveVoucherDetail(trans))
						{
							return false;
						}
						num11++;
					}
				}
				num4 = Math.Abs(Conversion.Val(objPR.sales_tax));
				int num18 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_deducted"));
				if (num4 > 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num18);
					objIntegration.cr_Amount = num4;
					objIntegration.dr_Amount = 0.0;
					objIntegration.Comments = "Sale Tax against Purchase Return";
					if (objPR.comments.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ",PR#: " + objPR.return_no.Replace("'", "''");
					}
					else
					{
						objIntegration.Comments = "PR#:" + objPR.return_no.Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num3 += Math.Round(objIntegration.cr_Amount, global::Utility.Utility.gintAmountRound);
				}
				objIntegration.cr_Amount = Math.Round(objIntegration.cr_Amount, global::Utility.Utility.gintAmountRound);
				double num19 = 0.0;
				num19 = Math.Round(Math.Round(num3, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero) - Math.Round(num2, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero), global::Utility.Utility.gintAmountRound);
				if (num19 > 0.0)
				{
					objIntegration.cr_Amount = Math.Round(objIntegration.cr_Amount, global::Utility.Utility.gintAmountRound) - Math.Round(Math.Abs(num19), global::Utility.Utility.gintAmountRound);
					num3 = Math.Round(num3, global::Utility.Utility.gintAmountRound) - Math.Round(Math.Abs(num19), global::Utility.Utility.gintAmountRound);
				}
				else if (num19 < 0.0)
				{
					objIntegration.cr_Amount = Math.Round(objIntegration.cr_Amount, global::Utility.Utility.gintAmountRound) + Math.Round(Math.Abs(num19), global::Utility.Utility.gintAmountRound);
					num3 = Math.Round(num3, global::Utility.Utility.gintAmountRound) + Math.Round(Math.Abs(num19), global::Utility.Utility.gintAmountRound);
				}
				if (num4 > 0.0 && !objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
				if ((global::Utility.Utility.gintAmountRound == 0) | (global::Utility.Utility.gintAmountRound == 1))
				{
					if (Math.Round(num2, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero) != Math.Round(num3, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero))
					{
						bool flag = false;
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason, Please try again");
					}
				}
				else if (Math.Round(num2, 2, MidpointRounding.AwayFromZero) != Math.Round(num3, 2, MidpointRounding.AwayFromZero))
				{
					bool flag = false;
					throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason, Please try again");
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

	public int GetConfiguredGLCompany(SqlTransaction trans, int SelectedShopId)
	{
		try
		{
			string commandText = "Select config_value from tblShopConfiguration  WHERE Config_Name ='GL_Company'  and shop_id= " + Conversions.ToString(SelectedShopId) + "";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			if (num != 0)
			{
				commandText = "select location_id from tblGlDefLocation where location_id=" + Conversions.ToString(num) + "";
				return Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			}
			commandText = "select location_id, location_code from tblGlDefLocation where location_id=" + global::Utility.Utility.GetSystemConfigurationValue("gl_location_code") + "";
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsPreviousGRNExists()
	{
		bool result = default(bool);
		try
		{
			string commandText = "select  top 1 Purchase_Date from  tblpurchasevoucherposted order by Purchase_date asc";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (objectValue != null)
			{
				DateTime dateTime = Conversions.ToDate(objectValue);
				commandText = "select invoice_id,invoice_no,batch_no,shop_id from tblsupplierinvoice  where voucher_code1 is null and invoice_no<>'ClosingInv' and invoice_date>'" + Conversions.ToString(dateTime) + "'";
				SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						int num = Conversions.ToInteger(sqlDataReader["shop_id"]);
						string text = Conversions.ToString(sqlDataReader["invoice_no"]);
						string text2 = Conversions.ToString(sqlDataReader["batch_no"]);
						commandText = "select count(*) from tblpurchasevoucherposted  where invoice_no='" + text.Trim() + "' and batch_no='" + text2 + "' and shop_id=" + Conversions.ToString(num) + " and Purchase_Type='Purchase'";
						if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)) == 0)
						{
							result = false;
							return result;
						}
					}
				}
				commandText = "select return_no,return_batchno,shop_id from tblsupppurchasereturn where voucher_code Is null and return_date>'" + Conversions.ToString(dateTime) + "'";
				sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						int num = Conversions.ToInteger(sqlDataReader["shop_id"]);
						string text = Conversions.ToString(sqlDataReader["return_no"]);
						string text2 = Conversions.ToString(sqlDataReader["return_batchno"]);
						commandText = "select count(*) from tblpurchasevoucherposted  where invoice_no='" + text.Trim() + "' and batch_no='" + text2 + "' and shop_id=" + Conversions.ToString(num) + " and Purchase_Type='Purchase Return'";
						if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)) == 0)
						{
							result = false;
							return result;
						}
					}
				}
				result = true;
				return result;
			}
			result = true;
			return result;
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
		}
		return result;
	}

	private string funFilterReserveText(string Txt)
	{
		string text = "";
		text = Strings.Replace(Txt.ToString(), "'", "''");
		if (text == null)
		{
			text = "";
		}
		return text;
	}

	private void Label3_Click(object sender, EventArgs e)
	{
	}

	private void dtClosingUpto_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			CheckGtnButton = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void dtClosingUpto_DropDown(object sender, EventArgs e)
	{
		try
		{
			dtClosingUpto.ValueChanged -= dtClosingUpto_ValueChanged;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void dtClosingUpto_CloseUp(object sender, EventArgs e)
	{
		try
		{
			dtClosingUpto.ValueChanged += dtClosingUpto_ValueChanged;
			if (CheckGtnButton)
			{
				dtClosingUpto_ValueChanged(RuntimeHelpers.GetObjectValue(sender), EventArgs.Empty);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
	}
}
