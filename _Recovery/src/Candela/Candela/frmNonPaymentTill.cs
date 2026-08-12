using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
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
public class frmNonPaymentTill : Form, IGeneral
{
	private enum EnumTabPages
	{
		SaleAndReturn,
		Search
	}

	private enum EnumGridSaleItems
	{
		SrNo,
		SaleLineItemID,
		DiscountID,
		SalesPersonId,
		SalesPersonCode,
		SalesPersonName,
		ProductItemID,
		ProductCode,
		ProductName,
		BatchNo,
		ConUnit,
		ConversionFactor,
		UnitRate,
		VAT,
		Qty,
		UnitDiscount,
		TotalDiscount,
		Total,
		DeleteButton,
		AvgCost,
		LineItem,
		CustomerDisc,
		Addtional_Vat_Percent,
		IsLoyaltyClubItem,
		IsOneLoadItem,
		VatFactor,
		PriceIncludeVat,
		DiscountFromTagPrice,
		VatOnRetailPrice,
		PriceForDiscount,
		PriceAfterDiscount,
		VatChargedPerUnit,
		PrintStatus,
		VendorId,
		GrossTotal,
		VatValue
	}

	private enum EnumNegativeInventoryStatus
	{
		Allow,
		Warning,
		Block
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnReturn")]
	private Button _btnReturn;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("grdSaleReturn")]
	private GridEX _grdSaleReturn;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("chkShowPicture")]
	private CheckBox _chkShowPicture;

	[AccessedThroughProperty("chkHold")]
	private CheckBox _chkHold;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("grpProductSKU")]
	private GroupBox _grpProductSKU;

	[AccessedThroughProperty("txtProductQty")]
	private TextBox _txtProductQty;

	[AccessedThroughProperty("lblNetTotal")]
	private Label _lblNetTotal;

	[AccessedThroughProperty("txtNetTotal")]
	private TextBox _txtNetTotal;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("dtpSearchTo")]
	private DateTimePicker _dtpSearchTo;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("dtpSearchFrom")]
	private DateTimePicker _dtpSearchFrom;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("GroupBox18")]
	private GroupBox _GroupBox18;

	[AccessedThroughProperty("txtSearchInvoiceNo")]
	private TextBox _txtSearchInvoiceNo;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("txtEmployeeCode")]
	private uiCtrlEmployeeCode _txtEmployeeCode;

	[AccessedThroughProperty("txtEmployeeName")]
	private TextBox _txtEmployeeName;

	[AccessedThroughProperty("grpSalePerson")]
	private GroupBox _grpSalePerson;

	[AccessedThroughProperty("grpInvoiceNo")]
	private GroupBox _grpInvoiceNo;

	[AccessedThroughProperty("txtPOSInvoiceNo")]
	private TextBox _txtPOSInvoiceNo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("TabPgSearch")]
	private TabPage _TabPgSearch;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("chkCPDiscount")]
	private CheckBox _chkCPDiscount;

	[AccessedThroughProperty("TabPgSaleAndReturn")]
	private TabPage _TabPgSaleAndReturn;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("picTitle")]
	private PictureBox _picTitle;

	[AccessedThroughProperty("grpDateTime")]
	private GroupBox _grpDateTime;

	[AccessedThroughProperty("dtSaleTime")]
	private DateTimePicker _dtSaleTime;

	[AccessedThroughProperty("dtSaleDate")]
	private DateTimePicker _dtSaleDate;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("UiCtrlScreenLock1")]
	private uiCtrlScreenLock _UiCtrlScreenLock1;

	[AccessedThroughProperty("lblCopies")]
	private Label _lblCopies;

	[AccessedThroughProperty("txtNoofCopies")]
	private TextBox _txtNoofCopies;

	[AccessedThroughProperty("btnSearchInvoice")]
	private Button _btnSearchInvoice;

	[AccessedThroughProperty("chkPrintInvoice")]
	private CheckBox _chkPrintInvoice;

	[AccessedThroughProperty("grpComments")]
	private GroupBox _grpComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("TabSaleAndReturn")]
	private TabControl _TabSaleAndReturn;

	[AccessedThroughProperty("SerialPort1")]
	private SerialPort _SerialPort1;

	[AccessedThroughProperty("BackgroundWorker1")]
	private BackgroundWorker _BackgroundWorker1;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("mscCustomerDisplay")]
	private SerialPort _mscCustomerDisplay;

	[AccessedThroughProperty("btnDeleteLoaded")]
	private Button _btnDeleteLoaded;

	[AccessedThroughProperty("pnlLoaders")]
	private Panel _pnlLoaders;

	[AccessedThroughProperty("lnkHideLoader")]
	private LinkLabel _lnkHideLoader;

	[AccessedThroughProperty("btnSalesLoader")]
	private Button _btnSalesLoader;

	[AccessedThroughProperty("FlowLayoutPanel4")]
	private FlowLayoutPanel _FlowLayoutPanel4;

	[AccessedThroughProperty("Button27")]
	private Button _Button27;

	[AccessedThroughProperty("Button38")]
	private Button _Button38;

	[AccessedThroughProperty("FlowLayoutPanel2")]
	private FlowLayoutPanel _FlowLayoutPanel2;

	[AccessedThroughProperty("Button17")]
	private Button _Button17;

	[AccessedThroughProperty("Button18")]
	private Button _Button18;

	[AccessedThroughProperty("Button19")]
	private Button _Button19;

	[AccessedThroughProperty("Button20")]
	private Button _Button20;

	[AccessedThroughProperty("Button21")]
	private Button _Button21;

	[AccessedThroughProperty("Button22")]
	private Button _Button22;

	[AccessedThroughProperty("Button23")]
	private Button _Button23;

	[AccessedThroughProperty("Button24")]
	private Button _Button24;

	[AccessedThroughProperty("Button25")]
	private Button _Button25;

	[AccessedThroughProperty("Button26")]
	private Button _Button26;

	[AccessedThroughProperty("Button28")]
	private Button _Button28;

	[AccessedThroughProperty("Button29")]
	private Button _Button29;

	[AccessedThroughProperty("Button30")]
	private Button _Button30;

	[AccessedThroughProperty("Button31")]
	private Button _Button31;

	[AccessedThroughProperty("Button32")]
	private Button _Button32;

	[AccessedThroughProperty("Button33")]
	private Button _Button33;

	[AccessedThroughProperty("Button34")]
	private Button _Button34;

	[AccessedThroughProperty("Button35")]
	private Button _Button35;

	[AccessedThroughProperty("Button36")]
	private Button _Button36;

	[AccessedThroughProperty("Button37")]
	private Button _Button37;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button10")]
	private Button _Button10;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("Button12")]
	private Button _Button12;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("pnlGridSettings")]
	private Panel _pnlGridSettings;

	[AccessedThroughProperty("lnkHideGridSettings")]
	private LinkLabel _lnkHideGridSettings;

	[AccessedThroughProperty("btnResetGridSettings")]
	private Button _btnResetGridSettings;

	[AccessedThroughProperty("btnSaveGridSettings")]
	private Button _btnSaveGridSettings;

	[AccessedThroughProperty("btnLastInv")]
	private Button _btnLastInv;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnHelpForKeys")]
	private Button _btnHelpForKeys;

	[AccessedThroughProperty("lnkSaveGridStructure")]
	private LinkLabel _lnkSaveGridStructure;

	[AccessedThroughProperty("lnkLoader")]
	private LinkLabel _lnkLoader;

	[AccessedThroughProperty("btnTouchScreen")]
	private Button _btnTouchScreen;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chkCancel")]
	private CheckBox _chkCancel;

	[AccessedThroughProperty("btnCancelAll")]
	private Button _btnCancelAll;

	private StringBuilder strProdNotFound;

	private ArrayList objArrlistParamter;

	private Hashtable objHashTableParamter;

	private Hashtable objReportViewOption;

	private int intLoopIndex;

	private string strCriteriaList;

	private string mstrHoldingFrameCaption;

	private double dblSearchInvoiceQty;

	private bool blnShowNoRecordFoundMsg;

	private bool IsSalesPersonAttached;

	private DataView dvForDeleteButon;

	private bool blnIsFormLoaded;

	private NameValueCollection mobjControlList;

	private SaleAndReturn mobjModel;

	private int mintPkId;

	private int mintPkHoldingId;

	private DataTable mobjDTSales;

	private DataTable mobjDTSalesHoldings;

	private DataTable mobjDTSaleItems;

	private DataTable mobjDTSaleItemsCopy;

	private DataTable mobjDTMaxSales;

	private DataTable dtTouchGroup;

	private DataTable dtTouchProducts;

	private DataTable dtTouchLoadedProducts;

	private int mIntMoveOnRow;

	private int mIntMoveOnRowForHolding;

	private NameValueCollection mobjConfigVariablesList;

	private bool mblnIsReturnON;

	private int mViewableInvoiceCount;

	private bool mblnClickedFromCheckedBox;

	private string DefaultSalesUnit;

	private bool IsEnableQty;

	private bool IsCustomerDisplay;

	private int RetailPriceMethodology;

	private bool Distinct_items_in_Sales;

	private bool DiscountExist;

	private DateTime ServerDate;

	private int TouchType;

	private global::Utility.Utility.EnumDataMode ModeStatus;

	private EnumNegativeInventoryStatus NegativeInventoryCheck;

	private DataTable dtLineItemNegativeInventoryStatus;

	internal virtual Button btnReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReturn_Click;
			if (_btnReturn != null)
			{
				_btnReturn.Click -= value2;
			}
			_btnReturn = value;
			if (_btnReturn != null)
			{
				_btnReturn.Click += value2;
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
			EventHandler value2 = btnSave_Click;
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
			UpdatingCellEventHandler value2 = grdSaleReturn_UpdatingCell;
			ColumnActionEventHandler value3 = grdSaleReturn_CellUpdated;
			KeyEventHandler value4 = grdSaleReturn_KeyUp;
			EventHandler value5 = grdSaleReturn_SelectionChanged;
			RowLoadEventHandler value6 = grdSaleReturn_FormattingRow;
			EventHandler value7 = grdSaleReturn_RecordsDeleted;
			RowActionEventHandler value8 = grdDtlRecords_RowDoubleClick;
			ColumnActionEventHandler value9 = grdSaleReturn_LinkClicked;
			CancelEventHandler value10 = grdSaleReturn_AddingRecord;
			if (_grdSaleReturn != null)
			{
				_grdSaleReturn.UpdatingCell -= value2;
				_grdSaleReturn.CellUpdated -= value3;
				_grdSaleReturn.KeyUp -= value4;
				_grdSaleReturn.SelectionChanged -= value5;
				_grdSaleReturn.FormattingRow -= value6;
				_grdSaleReturn.RecordsDeleted -= value7;
				_grdSaleReturn.RowDoubleClick -= value8;
				_grdSaleReturn.LinkClicked -= value9;
				_grdSaleReturn.AddingRecord -= value10;
			}
			_grdSaleReturn = value;
			if (_grdSaleReturn != null)
			{
				_grdSaleReturn.UpdatingCell += value2;
				_grdSaleReturn.CellUpdated += value3;
				_grdSaleReturn.KeyUp += value4;
				_grdSaleReturn.SelectionChanged += value5;
				_grdSaleReturn.FormattingRow += value6;
				_grdSaleReturn.RecordsDeleted += value7;
				_grdSaleReturn.RowDoubleClick += value8;
				_grdSaleReturn.LinkClicked += value9;
				_grdSaleReturn.AddingRecord += value10;
			}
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

	internal virtual CheckBox chkShowPicture
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowPicture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowPicture = value;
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
			uiCtrlProductCode.KeyDownEventHandler obj2 = txtProductCode_KeyDown;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct -= obj;
				_txtProductCode.KeyDown -= obj2;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct += obj;
				_txtProductCode.KeyDown += obj2;
			}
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

	internal virtual TextBox txtProductQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtEmployeeCode_Enter;
			CancelEventHandler value3 = txtProductQty_Validating;
			KeyEventHandler value4 = txtEmployeeCode_KeyDown;
			if (_txtProductQty != null)
			{
				_txtProductQty.Enter -= value2;
				_txtProductQty.Validating -= value3;
				_txtProductQty.KeyDown -= value4;
			}
			_txtProductQty = value;
			if (_txtProductQty != null)
			{
				_txtProductQty.Enter += value2;
				_txtProductQty.Validating += value3;
				_txtProductQty.KeyDown += value4;
			}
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
			EventHandler value2 = txtEmployeeCode_Enter;
			EventHandler value3 = txtNetTotal_TextChanged;
			KeyEventHandler value4 = txtNetTotal_KeyDown;
			if (_txtNetTotal != null)
			{
				_txtNetTotal.Enter -= value2;
				_txtNetTotal.TextChanged -= value3;
				_txtNetTotal.KeyDown -= value4;
			}
			_txtNetTotal = value;
			if (_txtNetTotal != null)
			{
				_txtNetTotal.Enter += value2;
				_txtNetTotal.TextChanged += value3;
				_txtNetTotal.KeyDown += value4;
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
			ColumnActionEventHandler value3 = GridEX1_ColumnButtonClick;
			EventHandler value4 = GridEX1_SelectionChanged;
			RowLoadEventHandler value5 = GridEX1_FormattingRow;
			if (_GridEX1 != null)
			{
				_GridEX1.DoubleClick -= value2;
				_GridEX1.ColumnButtonClick -= value3;
				_GridEX1.SelectionChanged -= value4;
				_GridEX1.FormattingRow -= value5;
			}
			_GridEX1 = value;
			if (_GridEX1 != null)
			{
				_GridEX1.DoubleClick += value2;
				_GridEX1.ColumnButtonClick += value3;
				_GridEX1.SelectionChanged += value4;
				_GridEX1.FormattingRow += value5;
			}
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
			CancelEventHandler value2 = txtSearchInvoiceNo_Validating;
			if (_txtSearchInvoiceNo != null)
			{
				_txtSearchInvoiceNo.Validating -= value2;
			}
			_txtSearchInvoiceNo = value;
			if (_txtSearchInvoiceNo != null)
			{
				_txtSearchInvoiceNo.Validating += value2;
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
			EventHandler value2 = txtEmployeeCode_Enter;
			uiCtrlEmployeeCode.KeyDownEventHandler obj2 = txtEmployeeCode_KeyDown;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.GetEmployee -= obj;
				_txtEmployeeCode.Enter -= value2;
				_txtEmployeeCode.KeyDown -= obj2;
			}
			_txtEmployeeCode = value;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.GetEmployee += obj;
				_txtEmployeeCode.Enter += value2;
				_txtEmployeeCode.KeyDown += obj2;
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
			EventHandler value2 = txtEmployeeCode_Enter;
			if (_txtEmployeeName != null)
			{
				_txtEmployeeName.Enter -= value2;
			}
			_txtEmployeeName = value;
			if (_txtEmployeeName != null)
			{
				_txtEmployeeName.Enter += value2;
			}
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
			EventHandler value2 = txtEmployeeCode_Enter;
			if (_txtPOSInvoiceNo != null)
			{
				_txtPOSInvoiceNo.Enter -= value2;
			}
			_txtPOSInvoiceNo = value;
			if (_txtPOSInvoiceNo != null)
			{
				_txtPOSInvoiceNo.Enter += value2;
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

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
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
			EventHandler value2 = chkCPDiscount_CheckedChanged;
			if (_chkCPDiscount != null)
			{
				_chkCPDiscount.CheckedChanged -= value2;
			}
			_chkCPDiscount = value;
			if (_chkCPDiscount != null)
			{
				_chkCPDiscount.CheckedChanged += value2;
			}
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

	internal virtual PictureBox picTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _picTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PaintEventHandler value2 = picTitle_Paint;
			if (_picTitle != null)
			{
				_picTitle.Paint -= value2;
			}
			_picTitle = value;
			if (_picTitle != null)
			{
				_picTitle.Paint += value2;
			}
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

	internal virtual uiCtrlScreenLock UiCtrlScreenLock1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlScreenLock1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlScreenLock.OnLogin obj = UiCtrlScreenLock1_GetLogIn;
			if (_UiCtrlScreenLock1 != null)
			{
				_UiCtrlScreenLock1.GetLogIn -= obj;
			}
			_UiCtrlScreenLock1 = value;
			if (_UiCtrlScreenLock1 != null)
			{
				_UiCtrlScreenLock1.GetLogIn += obj;
			}
		}
	}

	internal virtual Label lblCopies
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCopies;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCopies = value;
		}
	}

	internal virtual TextBox txtNoofCopies
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoofCopies;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNoofCopies = value;
		}
	}

	internal virtual Button btnSearchInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchInvoice_Click;
			if (_btnSearchInvoice != null)
			{
				_btnSearchInvoice.Click -= value2;
			}
			_btnSearchInvoice = value;
			if (_btnSearchInvoice != null)
			{
				_btnSearchInvoice.Click += value2;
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
			EventHandler value2 = txtEmployeeCode_Enter;
			if (_txtComments != null)
			{
				_txtComments.Enter -= value2;
			}
			_txtComments = value;
			if (_txtComments != null)
			{
				_txtComments.Enter += value2;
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

	internal virtual SerialPort SerialPort1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SerialPort1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SerialPort1 = value;
		}
	}

	internal virtual BackgroundWorker BackgroundWorker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackgroundWorker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = BackgroundWorker1_DoWork;
			if (_BackgroundWorker1 != null)
			{
				_BackgroundWorker1.DoWork -= value2;
			}
			_BackgroundWorker1 = value;
			if (_BackgroundWorker1 != null)
			{
				_BackgroundWorker1.DoWork += value2;
			}
		}
	}

	internal virtual Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Timer1 = value;
		}
	}

	internal virtual SerialPort mscCustomerDisplay
	{
		[DebuggerNonUserCode]
		get
		{
			return _mscCustomerDisplay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mscCustomerDisplay = value;
		}
	}

	internal virtual Button btnDeleteLoaded
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteLoaded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteLoaded_Click;
			if (_btnDeleteLoaded != null)
			{
				_btnDeleteLoaded.Click -= value2;
			}
			_btnDeleteLoaded = value;
			if (_btnDeleteLoaded != null)
			{
				_btnDeleteLoaded.Click += value2;
			}
		}
	}

	internal virtual Panel pnlLoaders
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlLoaders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlLoaders = value;
		}
	}

	internal virtual LinkLabel lnkHideLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkHideLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkHideLoader_LinkClicked;
			if (_lnkHideLoader != null)
			{
				_lnkHideLoader.LinkClicked -= value2;
			}
			_lnkHideLoader = value;
			if (_lnkHideLoader != null)
			{
				_lnkHideLoader.LinkClicked += value2;
			}
		}
	}

	internal virtual Button btnSalesLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSalesLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSalesLoader_Click;
			if (_btnSalesLoader != null)
			{
				_btnSalesLoader.Click -= value2;
			}
			_btnSalesLoader = value;
			if (_btnSalesLoader != null)
			{
				_btnSalesLoader.Click += value2;
			}
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel4 = value;
		}
	}

	internal virtual Button Button27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button27_Click;
			if (_Button27 != null)
			{
				_Button27.Click -= value2;
			}
			_Button27 = value;
			if (_Button27 != null)
			{
				_Button27.Click += value2;
			}
		}
	}

	internal virtual Button Button38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button38_Click;
			if (_Button38 != null)
			{
				_Button38.Click -= value2;
			}
			_Button38 = value;
			if (_Button38 != null)
			{
				_Button38.Click += value2;
			}
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel2 = value;
		}
	}

	internal virtual Button Button17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button17 != null)
			{
				_Button17.Click -= value2;
			}
			_Button17 = value;
			if (_Button17 != null)
			{
				_Button17.Click += value2;
			}
		}
	}

	internal virtual Button Button18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button18 != null)
			{
				_Button18.Click -= value2;
			}
			_Button18 = value;
			if (_Button18 != null)
			{
				_Button18.Click += value2;
			}
		}
	}

	internal virtual Button Button19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button19 != null)
			{
				_Button19.Click -= value2;
			}
			_Button19 = value;
			if (_Button19 != null)
			{
				_Button19.Click += value2;
			}
		}
	}

	internal virtual Button Button20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button20 != null)
			{
				_Button20.Click -= value2;
			}
			_Button20 = value;
			if (_Button20 != null)
			{
				_Button20.Click += value2;
			}
		}
	}

	internal virtual Button Button21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button21 != null)
			{
				_Button21.Click -= value2;
			}
			_Button21 = value;
			if (_Button21 != null)
			{
				_Button21.Click += value2;
			}
		}
	}

	internal virtual Button Button22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button22 != null)
			{
				_Button22.Click -= value2;
			}
			_Button22 = value;
			if (_Button22 != null)
			{
				_Button22.Click += value2;
			}
		}
	}

	internal virtual Button Button23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button23 != null)
			{
				_Button23.Click -= value2;
			}
			_Button23 = value;
			if (_Button23 != null)
			{
				_Button23.Click += value2;
			}
		}
	}

	internal virtual Button Button24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button24 != null)
			{
				_Button24.Click -= value2;
			}
			_Button24 = value;
			if (_Button24 != null)
			{
				_Button24.Click += value2;
			}
		}
	}

	internal virtual Button Button25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button25 != null)
			{
				_Button25.Click -= value2;
			}
			_Button25 = value;
			if (_Button25 != null)
			{
				_Button25.Click += value2;
			}
		}
	}

	internal virtual Button Button26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button26 != null)
			{
				_Button26.Click -= value2;
			}
			_Button26 = value;
			if (_Button26 != null)
			{
				_Button26.Click += value2;
			}
		}
	}

	internal virtual Button Button28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button28 != null)
			{
				_Button28.Click -= value2;
			}
			_Button28 = value;
			if (_Button28 != null)
			{
				_Button28.Click += value2;
			}
		}
	}

	internal virtual Button Button29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button29 != null)
			{
				_Button29.Click -= value2;
			}
			_Button29 = value;
			if (_Button29 != null)
			{
				_Button29.Click += value2;
			}
		}
	}

	internal virtual Button Button30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button30 != null)
			{
				_Button30.Click -= value2;
			}
			_Button30 = value;
			if (_Button30 != null)
			{
				_Button30.Click += value2;
			}
		}
	}

	internal virtual Button Button31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button31 != null)
			{
				_Button31.Click -= value2;
			}
			_Button31 = value;
			if (_Button31 != null)
			{
				_Button31.Click += value2;
			}
		}
	}

	internal virtual Button Button32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button32 != null)
			{
				_Button32.Click -= value2;
			}
			_Button32 = value;
			if (_Button32 != null)
			{
				_Button32.Click += value2;
			}
		}
	}

	internal virtual Button Button33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button33 != null)
			{
				_Button33.Click -= value2;
			}
			_Button33 = value;
			if (_Button33 != null)
			{
				_Button33.Click += value2;
			}
		}
	}

	internal virtual Button Button34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button34 != null)
			{
				_Button34.Click -= value2;
			}
			_Button34 = value;
			if (_Button34 != null)
			{
				_Button34.Click += value2;
			}
		}
	}

	internal virtual Button Button35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button35 != null)
			{
				_Button35.Click -= value2;
			}
			_Button35 = value;
			if (_Button35 != null)
			{
				_Button35.Click += value2;
			}
		}
	}

	internal virtual Button Button36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button36 != null)
			{
				_Button36.Click -= value2;
			}
			_Button36 = value;
			if (_Button36 != null)
			{
				_Button36.Click += value2;
			}
		}
	}

	internal virtual Button Button37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductsButton_Click;
			if (_Button37 != null)
			{
				_Button37.Click -= value2;
			}
			_Button37 = value;
			if (_Button37 != null)
			{
				_Button37.Click += value2;
			}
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
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button3 != null)
			{
				_Button3.Click -= value2;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.Click += value2;
			}
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button4 != null)
			{
				_Button4.Click -= value2;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.Click += value2;
			}
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button5 != null)
			{
				_Button5.Click -= value2;
			}
			_Button5 = value;
			if (_Button5 != null)
			{
				_Button5.Click += value2;
			}
		}
	}

	internal virtual Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button6 != null)
			{
				_Button6.Click -= value2;
			}
			_Button6 = value;
			if (_Button6 != null)
			{
				_Button6.Click += value2;
			}
		}
	}

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button7 != null)
			{
				_Button7.Click -= value2;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				_Button7.Click += value2;
			}
		}
	}

	internal virtual Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button8 != null)
			{
				_Button8.Click -= value2;
			}
			_Button8 = value;
			if (_Button8 != null)
			{
				_Button8.Click += value2;
			}
		}
	}

	internal virtual Button Button9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button9 != null)
			{
				_Button9.Click -= value2;
			}
			_Button9 = value;
			if (_Button9 != null)
			{
				_Button9.Click += value2;
			}
		}
	}

	internal virtual Button Button10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = GroupButtons_Click;
			if (_Button10 != null)
			{
				_Button10.Click -= value2;
			}
			_Button10 = value;
			if (_Button10 != null)
			{
				_Button10.Click += value2;
			}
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
			EventHandler value2 = GroupButtons_Click;
			if (_Button11 != null)
			{
				_Button11.Click -= value2;
			}
			_Button11 = value;
			if (_Button11 != null)
			{
				_Button11.Click += value2;
			}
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
			EventHandler value2 = Button13_Click;
			if (_Button12 != null)
			{
				_Button12.Click -= value2;
			}
			_Button12 = value;
			if (_Button12 != null)
			{
				_Button12.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual Panel pnlGridSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlGridSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlGridSettings = value;
		}
	}

	internal virtual LinkLabel lnkHideGridSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkHideGridSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkHideGridSettings_LinkClicked;
			if (_lnkHideGridSettings != null)
			{
				_lnkHideGridSettings.LinkClicked -= value2;
			}
			_lnkHideGridSettings = value;
			if (_lnkHideGridSettings != null)
			{
				_lnkHideGridSettings.LinkClicked += value2;
			}
		}
	}

	internal virtual Button btnResetGridSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResetGridSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResetGridSettings_Click;
			if (_btnResetGridSettings != null)
			{
				_btnResetGridSettings.Click -= value2;
			}
			_btnResetGridSettings = value;
			if (_btnResetGridSettings != null)
			{
				_btnResetGridSettings.Click += value2;
			}
		}
	}

	internal virtual Button btnSaveGridSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveGridSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveGridSettings_Click;
			if (_btnSaveGridSettings != null)
			{
				_btnSaveGridSettings.Click -= value2;
			}
			_btnSaveGridSettings = value;
			if (_btnSaveGridSettings != null)
			{
				_btnSaveGridSettings.Click += value2;
			}
		}
	}

	internal virtual Button btnLastInv
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLastInv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLastInv_Click;
			if (_btnLastInv != null)
			{
				_btnLastInv.Click -= value2;
			}
			_btnLastInv = value;
			if (_btnLastInv != null)
			{
				_btnLastInv.Click += value2;
			}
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

	internal virtual Button btnHelpForKeys
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpForKeys;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnKeysHelp_Click;
			if (_btnHelpForKeys != null)
			{
				_btnHelpForKeys.Click -= value2;
			}
			_btnHelpForKeys = value;
			if (_btnHelpForKeys != null)
			{
				_btnHelpForKeys.Click += value2;
			}
		}
	}

	internal virtual LinkLabel lnkSaveGridStructure
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkSaveGridStructure;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkSaveGridStructure_LinkClicked;
			if (_lnkSaveGridStructure != null)
			{
				_lnkSaveGridStructure.LinkClicked -= value2;
			}
			_lnkSaveGridStructure = value;
			if (_lnkSaveGridStructure != null)
			{
				_lnkSaveGridStructure.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel lnkLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _lnkLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lnkLoader_LinkClicked;
			if (_lnkLoader != null)
			{
				_lnkLoader.LinkClicked -= value2;
			}
			_lnkLoader = value;
			if (_lnkLoader != null)
			{
				_lnkLoader.LinkClicked += value2;
			}
		}
	}

	internal virtual Button btnTouchScreen
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTouchScreen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTouchScreen_Click;
			if (_btnTouchScreen != null)
			{
				_btnTouchScreen.Click -= value2;
			}
			_btnTouchScreen = value;
			if (_btnTouchScreen != null)
			{
				_btnTouchScreen.Click += value2;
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

	internal virtual CheckBox chkCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCancel = value;
		}
	}

	internal virtual Button btnCancelAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelAll_Click;
			if (_btnCancelAll != null)
			{
				_btnCancelAll.Click -= value2;
			}
			_btnCancelAll = value;
			if (_btnCancelAll != null)
			{
				_btnCancelAll.Click += value2;
			}
		}
	}

	public frmNonPaymentTill()
	{
		base.Activated += frmSaleAndReturn_Activated;
		base.Resize += frmSaleAndReturn_Resize;
		base.Load += frmSaleAndReturn_Load;
		base.KeyDown += frmSaleAndReturn_KeyDown;
		__ENCAddToList(this);
		strProdNotFound = new StringBuilder();
		mstrHoldingFrameCaption = "";
		dblSearchInvoiceQty = 0.0;
		blnShowNoRecordFoundMsg = true;
		IsSalesPersonAttached = false;
		blnIsFormLoaded = false;
		mIntMoveOnRow = -1;
		mIntMoveOnRowForHolding = -1;
		mblnIsReturnON = true;
		mViewableInvoiceCount = 0;
		mblnClickedFromCheckedBox = false;
		DefaultSalesUnit = string.Empty;
		IsEnableQty = false;
		IsCustomerDisplay = false;
		RetailPriceMethodology = 0;
		Distinct_items_in_Sales = false;
		DiscountExist = true;
		ServerDate = DateTime.Now.Date;
		TouchType = 20;
		NegativeInventoryCheck = EnumNegativeInventoryStatus.Allow;
		dtLineItemNegativeInventoryStatus = new DataTable();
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmNonPaymentTill));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.btnReturn = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.grdSaleReturn = new Janus.Windows.GridEX.GridEX();
		this.btnExit = new System.Windows.Forms.Button();
		this.chkShowPicture = new System.Windows.Forms.CheckBox();
		this.chkHold = new System.Windows.Forms.CheckBox();
		this.grpProductSKU = new System.Windows.Forms.GroupBox();
		this.chkCPDiscount = new System.Windows.Forms.CheckBox();
		this.txtProductCode = new Candela.uiCtrlProductCode();
		this.txtProductQty = new System.Windows.Forms.TextBox();
		this.lblNetTotal = new System.Windows.Forms.Label();
		this.txtNetTotal = new System.Windows.Forms.TextBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.dtpSearchTo = new System.Windows.Forms.DateTimePicker();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.dtpSearchFrom = new System.Windows.Forms.DateTimePicker();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnLastInv = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.GroupBox18 = new System.Windows.Forms.GroupBox();
		this.txtSearchInvoiceNo = new System.Windows.Forms.TextBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.txtEmployeeName = new System.Windows.Forms.TextBox();
		this.grpSalePerson = new System.Windows.Forms.GroupBox();
		this.txtEmployeeCode = new Candela.uiCtrlEmployeeCode();
		this.grpInvoiceNo = new System.Windows.Forms.GroupBox();
		this.txtPOSInvoiceNo = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnCancelAll = new System.Windows.Forms.Button();
		this.chkCancel = new System.Windows.Forms.CheckBox();
		this.btnDeleteLoaded = new System.Windows.Forms.Button();
		this.btnSearch = new System.Windows.Forms.Button();
		this.TabPgSearch = new System.Windows.Forms.TabPage();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.TabPgSaleAndReturn = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.pnlGridSettings = new System.Windows.Forms.Panel();
		this.lnkHideGridSettings = new System.Windows.Forms.LinkLabel();
		this.btnResetGridSettings = new System.Windows.Forms.Button();
		this.btnSaveGridSettings = new System.Windows.Forms.Button();
		this.FlowLayoutPanel4 = new System.Windows.Forms.FlowLayoutPanel();
		this.Button27 = new System.Windows.Forms.Button();
		this.Button38 = new System.Windows.Forms.Button();
		this.FlowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
		this.Button17 = new System.Windows.Forms.Button();
		this.Button18 = new System.Windows.Forms.Button();
		this.Button19 = new System.Windows.Forms.Button();
		this.Button20 = new System.Windows.Forms.Button();
		this.Button21 = new System.Windows.Forms.Button();
		this.Button22 = new System.Windows.Forms.Button();
		this.Button23 = new System.Windows.Forms.Button();
		this.Button24 = new System.Windows.Forms.Button();
		this.Button25 = new System.Windows.Forms.Button();
		this.Button26 = new System.Windows.Forms.Button();
		this.Button28 = new System.Windows.Forms.Button();
		this.Button29 = new System.Windows.Forms.Button();
		this.Button30 = new System.Windows.Forms.Button();
		this.Button31 = new System.Windows.Forms.Button();
		this.Button32 = new System.Windows.Forms.Button();
		this.Button33 = new System.Windows.Forms.Button();
		this.Button34 = new System.Windows.Forms.Button();
		this.Button35 = new System.Windows.Forms.Button();
		this.Button36 = new System.Windows.Forms.Button();
		this.Button37 = new System.Windows.Forms.Button();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.picTitle = new System.Windows.Forms.PictureBox();
		this.grpDateTime = new System.Windows.Forms.GroupBox();
		this.dtSaleTime = new System.Windows.Forms.DateTimePicker();
		this.dtSaleDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.UiCtrlScreenLock1 = new Candela.uiCtrlScreenLock();
		this.lblCopies = new System.Windows.Forms.Label();
		this.txtNoofCopies = new System.Windows.Forms.TextBox();
		this.btnSearchInvoice = new System.Windows.Forms.Button();
		this.chkPrintInvoice = new System.Windows.Forms.CheckBox();
		this.grpComments = new System.Windows.Forms.GroupBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.pnlLoaders = new System.Windows.Forms.Panel();
		this.lnkHideLoader = new System.Windows.Forms.LinkLabel();
		this.btnSalesLoader = new System.Windows.Forms.Button();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.Button8 = new System.Windows.Forms.Button();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button10 = new System.Windows.Forms.Button();
		this.Button11 = new System.Windows.Forms.Button();
		this.Button12 = new System.Windows.Forms.Button();
		this.TabSaleAndReturn = new System.Windows.Forms.TabControl();
		this.SerialPort1 = new System.IO.Ports.SerialPort(this.components);
		this.BackgroundWorker1 = new System.ComponentModel.BackgroundWorker();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.mscCustomerDisplay = new System.IO.Ports.SerialPort(this.components);
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnHelpForKeys = new System.Windows.Forms.Button();
		this.lnkSaveGridStructure = new System.Windows.Forms.LinkLabel();
		this.lnkLoader = new System.Windows.Forms.LinkLabel();
		this.btnTouchScreen = new System.Windows.Forms.Button();
		this.GroupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSaleReturn).BeginInit();
		this.grpProductSKU.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox14.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox18.SuspendLayout();
		this.grpSalePerson.SuspendLayout();
		this.grpInvoiceNo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgSearch.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.TabPgSaleAndReturn.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.pnlGridSettings.SuspendLayout();
		this.FlowLayoutPanel4.SuspendLayout();
		this.FlowLayoutPanel2.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picTitle).BeginInit();
		this.grpDateTime.SuspendLayout();
		this.GroupBox15.SuspendLayout();
		this.grpComments.SuspendLayout();
		this.pnlLoaders.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.TabSaleAndReturn.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.btnReturn.BackColor = System.Drawing.Color.LightSkyBlue;
		System.Windows.Forms.Button button = this.btnReturn;
		System.Drawing.Point location = new System.Drawing.Point(367, 10);
		button.Location = location;
		this.btnReturn.Name = "btnReturn";
		System.Windows.Forms.Button button2 = this.btnReturn;
		System.Drawing.Size size = new System.Drawing.Size(47, 25);
		button2.Size = size;
		this.btnReturn.TabIndex = 4;
		this.btnReturn.TabStop = false;
		this.btnReturn.Tag = "";
		this.btnReturn.Text = "&Return";
		this.btnReturn.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button button3 = this.btnPrint;
		location = new System.Drawing.Point(911, 3);
		button3.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button4 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrint.TabIndex = 9;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.grdSaleReturn);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(6, 155);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(777, 259);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 4;
		this.GroupBox6.TabStop = false;
		this.grdSaleReturn.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdSaleReturn.AutomaticSort = false;
		gridEXLayout.LayoutString = resources.GetString("grdSaleReturn_DesignTimeLayout.LayoutString");
		this.grdSaleReturn.DesignTimeLayout = gridEXLayout;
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
		size = new System.Drawing.Size(760, 242);
		gridEX2.Size = size;
		this.grdSaleReturn.TabIndex = 0;
		this.grdSaleReturn.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSaleReturn.TabStop = false;
		this.grdSaleReturn.Tag = "NotSearchScreen";
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 3);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox = this.chkShowPicture;
		location = new System.Drawing.Point(274, 17);
		checkBox.Location = location;
		this.chkShowPicture.Name = "chkShowPicture";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowPicture;
		size = new System.Drawing.Size(98, 17);
		checkBox2.Size = size;
		this.chkShowPicture.TabIndex = 3;
		this.chkShowPicture.TabStop = false;
		this.chkShowPicture.Text = "Show Pic.";
		this.chkShowPicture.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHold;
		location = new System.Drawing.Point(210, 17);
		checkBox3.Location = location;
		this.chkHold.Name = "chkHold";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHold;
		size = new System.Drawing.Size(58, 17);
		checkBox4.Size = size;
		this.chkHold.TabIndex = 2;
		this.chkHold.TabStop = false;
		this.chkHold.Text = "Hold";
		this.chkHold.UseVisualStyleBackColor = true;
		this.grpProductSKU.Controls.Add(this.chkCPDiscount);
		this.grpProductSKU.Controls.Add(this.btnReturn);
		this.grpProductSKU.Controls.Add(this.chkShowPicture);
		this.grpProductSKU.Controls.Add(this.chkHold);
		this.grpProductSKU.Controls.Add(this.txtProductCode);
		this.grpProductSKU.Controls.Add(this.txtProductQty);
		this.grpProductSKU.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpProductSKU;
		location = new System.Drawing.Point(6, 121);
		groupBox3.Location = location;
		this.grpProductSKU.Name = "grpProductSKU";
		System.Windows.Forms.GroupBox groupBox4 = this.grpProductSKU;
		size = new System.Drawing.Size(609, 39);
		groupBox4.Size = size;
		this.grpProductSKU.TabIndex = 3;
		this.grpProductSKU.TabStop = false;
		this.grpProductSKU.Text = "Qty/ Product (SKU)";
		this.chkCPDiscount.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCPDiscount;
		location = new System.Drawing.Point(470, 17);
		checkBox5.Location = location;
		System.Windows.Forms.CheckBox checkBox6 = this.chkCPDiscount;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		checkBox6.Margin = margin;
		this.chkCPDiscount.Name = "chkCPDiscount";
		System.Windows.Forms.CheckBox checkBox7 = this.chkCPDiscount;
		size = new System.Drawing.Size(98, 17);
		checkBox7.Size = size;
		this.chkCPDiscount.TabIndex = 5;
		this.chkCPDiscount.Text = "Cut-Piece Dist";
		this.chkCPDiscount.UseVisualStyleBackColor = true;
		this.txtProductCode.AllowHold = false;
		this.txtProductCode.AllowiWeightBarCodeScanning = true;
		this.txtProductCode.ApplyLineItemFilter = false;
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
		location = new System.Drawing.Point(66, 15);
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
		size = new System.Drawing.Size(138, 20);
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
		System.Windows.Forms.TextBox textBox = this.txtProductQty;
		location = new System.Drawing.Point(10, 15);
		textBox.Location = location;
		this.txtProductQty.MaxLength = 5;
		this.txtProductQty.Name = "txtProductQty";
		System.Windows.Forms.TextBox textBox2 = this.txtProductQty;
		size = new System.Drawing.Size(52, 20);
		textBox2.Size = size;
		this.txtProductQty.TabIndex = 0;
		this.txtProductQty.Tag = "IsRequired";
		this.txtProductQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblNetTotal;
		location = new System.Drawing.Point(3, 11);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.lblNetTotal;
		margin = new System.Windows.Forms.Padding(0);
		label2.Margin = margin;
		this.lblNetTotal.Name = "lblNetTotal";
		System.Windows.Forms.Label label3 = this.lblNetTotal;
		size = new System.Drawing.Size(116, 25);
		label3.Size = size;
		this.lblNetTotal.TabIndex = 0;
		this.lblNetTotal.Text = "Net Total";
		this.lblNetTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtNetTotal;
		location = new System.Drawing.Point(134, 12);
		textBox3.Location = location;
		this.txtNetTotal.MaxLength = 10;
		this.txtNetTotal.Multiline = true;
		this.txtNetTotal.Name = "txtNetTotal";
		System.Windows.Forms.TextBox textBox4 = this.txtNetTotal;
		size = new System.Drawing.Size(216, 65);
		textBox4.Size = size;
		this.txtNetTotal.TabIndex = 1;
		this.txtNetTotal.Tag = "ReadOnly";
		this.txtNetTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(457, 3);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnLast;
		location = new System.Drawing.Point(174, 3);
		button9.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button10 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnSave;
		location = new System.Drawing.Point(403, 3);
		button11.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnSave.TabIndex = 3;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnFirst;
		location = new System.Drawing.Point(12, 3);
		button13.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button14 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 3);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(565, 3);
		button17.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button18 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnPrevious;
		location = new System.Drawing.Point(66, 3);
		button19.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button20 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnDelete;
		location = new System.Drawing.Point(511, 3);
		button21.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button22 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.dtpSearchTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpSearchTo;
		location = new System.Drawing.Point(126, 15);
		dateTimePicker.Location = location;
		this.dtpSearchTo.Name = "dtpSearchTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpSearchTo;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker2.Size = size;
		this.dtpSearchTo.TabIndex = 1;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout2.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.GridEX1.DesignTimeLayout = gridEXLayout2;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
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
		size = new System.Drawing.Size(974, 396);
		gridEX4.Size = size;
		this.GridEX1.TabIndex = 0;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TabStop = false;
		this.GroupBox14.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox14.Controls.Add(this.GridEX1);
		this.GroupBox14.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox14;
		location = new System.Drawing.Point(6, 56);
		groupBox5.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox14;
		size = new System.Drawing.Size(990, 450);
		groupBox6.Size = size;
		this.GroupBox14.TabIndex = 4;
		this.GroupBox14.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = null;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(979, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 2;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox17.Controls.Add(this.dtpSearchTo);
		this.GroupBox17.Controls.Add(this.dtpSearchFrom);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox17;
		location = new System.Drawing.Point(131, 11);
		groupBox7.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox17;
		size = new System.Drawing.Size(244, 39);
		groupBox8.Size = size;
		this.GroupBox17.TabIndex = 1;
		this.GroupBox17.TabStop = false;
		this.GroupBox17.Text = "From / To Date";
		this.dtpSearchFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpSearchFrom;
		location = new System.Drawing.Point(6, 15);
		dateTimePicker3.Location = location;
		this.dtpSearchFrom.Name = "dtpSearchFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpSearchFrom;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker4.Size = size;
		this.dtpSearchFrom.TabIndex = 0;
		this.Panel1.Controls.Add(this.btnLastInv);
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
		location = new System.Drawing.Point(0, 548);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1023, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		this.btnLastInv.FlatAppearance.BorderSize = 0;
		this.btnLastInv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnLastInv.Image = Candela.My.Resources.Resources.last_invoice1;
		System.Windows.Forms.Button button23 = this.btnLastInv;
		location = new System.Drawing.Point(228, 2);
		button23.Location = location;
		this.btnLastInv.Name = "btnLastInv";
		System.Windows.Forms.Button button24 = this.btnLastInv;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLastInv.TabIndex = 63;
		this.btnLastInv.TabStop = false;
		this.btnLastInv.Tag = "HideText";
		this.btnLastInv.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 3);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox18.Controls.Add(this.txtSearchInvoiceNo);
		this.GroupBox18.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox18;
		location = new System.Drawing.Point(7, 11);
		groupBox9.Location = location;
		this.GroupBox18.Name = "GroupBox18";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox18;
		size = new System.Drawing.Size(117, 39);
		groupBox10.Size = size;
		this.GroupBox18.TabIndex = 0;
		this.GroupBox18.TabStop = false;
		this.GroupBox18.Text = "Bill ID";
		System.Windows.Forms.TextBox textBox5 = this.txtSearchInvoiceNo;
		location = new System.Drawing.Point(10, 15);
		textBox5.Location = location;
		this.txtSearchInvoiceNo.MaxLength = 5;
		this.txtSearchInvoiceNo.Name = "txtSearchInvoiceNo";
		System.Windows.Forms.TextBox textBox6 = this.txtSearchInvoiceNo;
		size = new System.Drawing.Size(101, 20);
		textBox6.Size = size;
		this.txtSearchInvoiceNo.TabIndex = 0;
		this.txtSearchInvoiceNo.Tag = "IsRequired";
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox8 = this.CheckBox1;
		location = new System.Drawing.Point(380, 30);
		checkBox8.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox9 = this.CheckBox1;
		size = new System.Drawing.Size(62, 17);
		checkBox9.Size = size;
		this.CheckBox1.TabIndex = 2;
		this.CheckBox1.Text = "All POS";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.CheckBox1.Visible = false;
		System.Windows.Forms.TextBox textBox7 = this.txtEmployeeName;
		location = new System.Drawing.Point(120, 15);
		textBox7.Location = location;
		this.txtEmployeeName.MaxLength = 50;
		this.txtEmployeeName.Name = "txtEmployeeName";
		System.Windows.Forms.TextBox textBox8 = this.txtEmployeeName;
		size = new System.Drawing.Size(143, 20);
		textBox8.Size = size;
		this.txtEmployeeName.TabIndex = 1;
		this.txtEmployeeName.Tag = "ReadOnly";
		this.grpSalePerson.Controls.Add(this.txtEmployeeCode);
		this.grpSalePerson.Controls.Add(this.txtEmployeeName);
		this.grpSalePerson.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.grpSalePerson;
		location = new System.Drawing.Point(6, 81);
		groupBox11.Location = location;
		this.grpSalePerson.Name = "grpSalePerson";
		System.Windows.Forms.GroupBox groupBox12 = this.grpSalePerson;
		size = new System.Drawing.Size(267, 39);
		groupBox12.Size = size;
		this.grpSalePerson.TabIndex = 0;
		this.grpSalePerson.TabStop = false;
		this.grpSalePerson.Text = "Sale &Person";
		this.txtEmployeeCode.EmployeeID = 0;
		this.txtEmployeeCode.EmployeeName = null;
		this.txtEmployeeCode.EmployeeType = null;
		this.txtEmployeeCode.FilterByShopID = 0;
		Candela.uiCtrlEmployeeCode obj3 = this.txtEmployeeCode;
		location = new System.Drawing.Point(10, 15);
		obj3.Location = location;
		this.txtEmployeeCode.Name = "txtEmployeeCode";
		this.txtEmployeeCode.SelectedCustomerShopID = 0;
		this.txtEmployeeCode.ShowSalesPersonOnly = false;
		Candela.uiCtrlEmployeeCode obj4 = this.txtEmployeeCode;
		size = new System.Drawing.Size(103, 20);
		obj4.Size = size;
		this.txtEmployeeCode.TabIndex = 0;
		this.txtEmployeeCode.Tag = null;
		this.grpInvoiceNo.Controls.Add(this.txtPOSInvoiceNo);
		this.grpInvoiceNo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.grpInvoiceNo;
		location = new System.Drawing.Point(289, 81);
		groupBox13.Location = location;
		this.grpInvoiceNo.Name = "grpInvoiceNo";
		System.Windows.Forms.GroupBox groupBox14 = this.grpInvoiceNo;
		size = new System.Drawing.Size(80, 39);
		groupBox14.Size = size;
		this.grpInvoiceNo.TabIndex = 1;
		this.grpInvoiceNo.TabStop = false;
		this.grpInvoiceNo.Text = "Bill ID";
		System.Windows.Forms.TextBox textBox9 = this.txtPOSInvoiceNo;
		location = new System.Drawing.Point(6, 15);
		textBox9.Location = location;
		this.txtPOSInvoiceNo.MaxLength = 5;
		this.txtPOSInvoiceNo.Name = "txtPOSInvoiceNo";
		this.txtPOSInvoiceNo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox10 = this.txtPOSInvoiceNo;
		size = new System.Drawing.Size(69, 20);
		textBox10.Size = size;
		this.txtPOSInvoiceNo.TabIndex = 0;
		this.txtPOSInvoiceNo.TabStop = false;
		this.txtPOSInvoiceNo.Tag = "ReadOnly";
		this.GroupBox3.Controls.Add(this.btnCancelAll);
		this.GroupBox3.Controls.Add(this.chkCancel);
		this.GroupBox3.Controls.Add(this.btnDeleteLoaded);
		this.GroupBox3.Controls.Add(this.btnSearch);
		this.GroupBox3.Controls.Add(this.CheckBox1);
		this.GroupBox3.Controls.Add(this.GroupBox14);
		this.GroupBox3.Controls.Add(this.GroupBox17);
		this.GroupBox3.Controls.Add(this.GroupBox18);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		location = new System.Drawing.Point(12, 6);
		groupBox15.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		size = new System.Drawing.Size(1002, 512);
		groupBox16.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button27 = this.btnCancelAll;
		location = new System.Drawing.Point(798, 17);
		button27.Location = location;
		this.btnCancelAll.Name = "btnCancelAll";
		System.Windows.Forms.Button button28 = this.btnCancelAll;
		size = new System.Drawing.Size(91, 37);
		button28.Size = size;
		this.btnCancelAll.TabIndex = 7;
		this.btnCancelAll.TabStop = false;
		this.btnCancelAll.Tag = "";
		this.btnCancelAll.Text = "Cancel All Loaded";
		this.btnCancelAll.UseVisualStyleBackColor = true;
		this.chkCancel.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox10 = this.chkCancel;
		location = new System.Drawing.Point(448, 30);
		checkBox10.Location = location;
		this.chkCancel.Name = "chkCancel";
		System.Windows.Forms.CheckBox checkBox11 = this.chkCancel;
		size = new System.Drawing.Size(114, 17);
		checkBox11.Size = size;
		this.chkCancel.TabIndex = 6;
		this.chkCancel.Text = "Canceled Invoices";
		this.chkCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnDeleteLoaded;
		location = new System.Drawing.Point(895, 17);
		button29.Location = location;
		this.btnDeleteLoaded.Name = "btnDeleteLoaded";
		System.Windows.Forms.Button button30 = this.btnDeleteLoaded;
		size = new System.Drawing.Size(91, 37);
		button30.Size = size;
		this.btnDeleteLoaded.TabIndex = 5;
		this.btnDeleteLoaded.TabStop = false;
		this.btnDeleteLoaded.Tag = "";
		this.btnDeleteLoaded.Text = "Delete All Loaded";
		this.btnDeleteLoaded.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnSearch;
		location = new System.Drawing.Point(566, 18);
		button31.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button32 = this.btnSearch;
		size = new System.Drawing.Size(91, 37);
		button32.Size = size;
		this.btnSearch.TabIndex = 3;
		this.btnSearch.TabStop = false;
		this.btnSearch.Tag = "";
		this.btnSearch.Text = "Search Bill";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.TabPgSearch.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgSearch = this.TabPgSearch;
		location = new System.Drawing.Point(4, 22);
		tabPgSearch.Location = location;
		this.TabPgSearch.Name = "TabPgSearch";
		System.Windows.Forms.TabPage tabPgSearch2 = this.TabPgSearch;
		margin = new System.Windows.Forms.Padding(3);
		tabPgSearch2.Padding = margin;
		System.Windows.Forms.TabPage tabPgSearch3 = this.TabPgSearch;
		size = new System.Drawing.Size(1020, 520);
		tabPgSearch3.Size = size;
		this.TabPgSearch.TabIndex = 1;
		this.TabPgSearch.Text = "Search";
		this.TabPgSearch.UseVisualStyleBackColor = true;
		this.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(621, 10);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(162, 141);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 42;
		this.PictureBox1.TabStop = false;
		this.TabPgSaleAndReturn.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSaleAndReturn = this.TabPgSaleAndReturn;
		location = new System.Drawing.Point(4, 22);
		tabPgSaleAndReturn.Location = location;
		this.TabPgSaleAndReturn.Name = "TabPgSaleAndReturn";
		System.Windows.Forms.TabPage tabPgSaleAndReturn2 = this.TabPgSaleAndReturn;
		margin = new System.Windows.Forms.Padding(3);
		tabPgSaleAndReturn2.Padding = margin;
		System.Windows.Forms.TabPage tabPgSaleAndReturn3 = this.TabPgSaleAndReturn;
		size = new System.Drawing.Size(1020, 520);
		tabPgSaleAndReturn3.Size = size;
		this.TabPgSaleAndReturn.TabIndex = 0;
		this.TabPgSaleAndReturn.Text = "Non Payment Till";
		this.TabPgSaleAndReturn.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.pnlGridSettings);
		this.GroupBox1.Controls.Add(this.PictureBox1);
		this.GroupBox1.Controls.Add(this.FlowLayoutPanel4);
		this.GroupBox1.Controls.Add(this.FlowLayoutPanel2);
		this.GroupBox1.Controls.Add(this.GroupBox10);
		this.GroupBox1.Controls.Add(this.picTitle);
		this.GroupBox1.Controls.Add(this.grpDateTime);
		this.GroupBox1.Controls.Add(this.GroupBox15);
		this.GroupBox1.Controls.Add(this.grpComments);
		this.GroupBox1.Controls.Add(this.grpProductSKU);
		this.GroupBox1.Controls.Add(this.grpSalePerson);
		this.GroupBox1.Controls.Add(this.grpInvoiceNo);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.pnlLoaders);
		this.GroupBox1.Controls.Add(this.FlowLayoutPanel1);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox1;
		location = new System.Drawing.Point(0, 6);
		groupBox17.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox1;
		size = new System.Drawing.Size(1006, 522);
		groupBox18.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.pnlGridSettings.Controls.Add(this.lnkHideGridSettings);
		this.pnlGridSettings.Controls.Add(this.btnResetGridSettings);
		this.pnlGridSettings.Controls.Add(this.btnSaveGridSettings);
		System.Windows.Forms.Panel panel3 = this.pnlGridSettings;
		location = new System.Drawing.Point(726, 0);
		panel3.Location = location;
		this.pnlGridSettings.Name = "pnlGridSettings";
		System.Windows.Forms.Panel panel4 = this.pnlGridSettings;
		size = new System.Drawing.Size(268, 155);
		panel4.Size = size;
		this.pnlGridSettings.TabIndex = 56;
		this.pnlGridSettings.Visible = false;
		this.lnkHideGridSettings.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lnkHideGridSettings;
		location = new System.Drawing.Point(210, 9);
		linkLabel.Location = location;
		this.lnkHideGridSettings.Name = "lnkHideGridSettings";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lnkHideGridSettings;
		size = new System.Drawing.Size(50, 13);
		linkLabel2.Size = size;
		this.lnkHideGridSettings.TabIndex = 55;
		this.lnkHideGridSettings.TabStop = true;
		this.lnkHideGridSettings.Text = "<<< Hide";
		System.Windows.Forms.Button button33 = this.btnResetGridSettings;
		location = new System.Drawing.Point(106, 10);
		button33.Location = location;
		this.btnResetGridSettings.Name = "btnResetGridSettings";
		System.Windows.Forms.Button button34 = this.btnResetGridSettings;
		size = new System.Drawing.Size(90, 36);
		button34.Size = size;
		this.btnResetGridSettings.TabIndex = 0;
		this.btnResetGridSettings.Text = "Reset Default Settings";
		this.btnResetGridSettings.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnSaveGridSettings;
		location = new System.Drawing.Point(10, 10);
		button35.Location = location;
		this.btnSaveGridSettings.Name = "btnSaveGridSettings";
		System.Windows.Forms.Button button36 = this.btnSaveGridSettings;
		size = new System.Drawing.Size(90, 36);
		button36.Size = size;
		this.btnSaveGridSettings.TabIndex = 0;
		this.btnSaveGridSettings.Text = "Save Current Settings";
		this.btnSaveGridSettings.UseVisualStyleBackColor = true;
		this.FlowLayoutPanel4.Controls.Add(this.Button27);
		this.FlowLayoutPanel4.Controls.Add(this.Button38);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel4;
		location = new System.Drawing.Point(644, 0);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel4.Name = "FlowLayoutPanel4";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel4;
		size = new System.Drawing.Size(74, 83);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel4.TabIndex = 53;
		System.Windows.Forms.Button button37 = this.Button27;
		location = new System.Drawing.Point(3, 3);
		button37.Location = location;
		System.Windows.Forms.Button button38 = this.Button27;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button38.Margin = margin;
		this.Button27.Name = "Button27";
		System.Windows.Forms.Button button39 = this.Button27;
		size = new System.Drawing.Size(60, 38);
		button39.Size = size;
		this.Button27.TabIndex = 50;
		this.Button27.Text = "<<";
		this.Button27.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button40 = this.Button38;
		location = new System.Drawing.Point(3, 44);
		button40.Location = location;
		System.Windows.Forms.Button button41 = this.Button38;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button41.Margin = margin;
		this.Button38.Name = "Button38";
		System.Windows.Forms.Button button42 = this.Button38;
		size = new System.Drawing.Size(60, 38);
		button42.Size = size;
		this.Button38.TabIndex = 51;
		this.Button38.Text = ">>";
		this.Button38.UseVisualStyleBackColor = true;
		this.FlowLayoutPanel2.Controls.Add(this.Button17);
		this.FlowLayoutPanel2.Controls.Add(this.Button18);
		this.FlowLayoutPanel2.Controls.Add(this.Button19);
		this.FlowLayoutPanel2.Controls.Add(this.Button20);
		this.FlowLayoutPanel2.Controls.Add(this.Button21);
		this.FlowLayoutPanel2.Controls.Add(this.Button22);
		this.FlowLayoutPanel2.Controls.Add(this.Button23);
		this.FlowLayoutPanel2.Controls.Add(this.Button24);
		this.FlowLayoutPanel2.Controls.Add(this.Button25);
		this.FlowLayoutPanel2.Controls.Add(this.Button26);
		this.FlowLayoutPanel2.Controls.Add(this.Button28);
		this.FlowLayoutPanel2.Controls.Add(this.Button29);
		this.FlowLayoutPanel2.Controls.Add(this.Button30);
		this.FlowLayoutPanel2.Controls.Add(this.Button31);
		this.FlowLayoutPanel2.Controls.Add(this.Button32);
		this.FlowLayoutPanel2.Controls.Add(this.Button33);
		this.FlowLayoutPanel2.Controls.Add(this.Button34);
		this.FlowLayoutPanel2.Controls.Add(this.Button35);
		this.FlowLayoutPanel2.Controls.Add(this.Button36);
		this.FlowLayoutPanel2.Controls.Add(this.Button37);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3 = this.FlowLayoutPanel2;
		location = new System.Drawing.Point(3, 0);
		flowLayoutPanel3.Location = location;
		this.FlowLayoutPanel2.Name = "FlowLayoutPanel2";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4 = this.FlowLayoutPanel2;
		size = new System.Drawing.Size(656, 83);
		flowLayoutPanel4.Size = size;
		this.FlowLayoutPanel2.TabIndex = 52;
		System.Windows.Forms.Button button43 = this.Button17;
		location = new System.Drawing.Point(3, 3);
		button43.Location = location;
		System.Windows.Forms.Button button44 = this.Button17;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button44.Margin = margin;
		this.Button17.Name = "Button17";
		System.Windows.Forms.Button button45 = this.Button17;
		size = new System.Drawing.Size(60, 38);
		button45.Size = size;
		this.Button17.TabIndex = 0;
		this.Button17.Text = "Buton1";
		this.Button17.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button46 = this.Button18;
		location = new System.Drawing.Point(67, 3);
		button46.Location = location;
		System.Windows.Forms.Button button47 = this.Button18;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button47.Margin = margin;
		this.Button18.Name = "Button18";
		System.Windows.Forms.Button button48 = this.Button18;
		size = new System.Drawing.Size(60, 38);
		button48.Size = size;
		this.Button18.TabIndex = 0;
		this.Button18.Text = "Button1";
		this.Button18.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button49 = this.Button19;
		location = new System.Drawing.Point(131, 3);
		button49.Location = location;
		System.Windows.Forms.Button button50 = this.Button19;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button50.Margin = margin;
		this.Button19.Name = "Button19";
		System.Windows.Forms.Button button51 = this.Button19;
		size = new System.Drawing.Size(60, 38);
		button51.Size = size;
		this.Button19.TabIndex = 0;
		this.Button19.Text = "Button1";
		this.Button19.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button52 = this.Button20;
		location = new System.Drawing.Point(195, 3);
		button52.Location = location;
		System.Windows.Forms.Button button53 = this.Button20;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button53.Margin = margin;
		this.Button20.Name = "Button20";
		System.Windows.Forms.Button button54 = this.Button20;
		size = new System.Drawing.Size(60, 38);
		button54.Size = size;
		this.Button20.TabIndex = 0;
		this.Button20.Text = "Button1";
		this.Button20.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button55 = this.Button21;
		location = new System.Drawing.Point(259, 3);
		button55.Location = location;
		System.Windows.Forms.Button button56 = this.Button21;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button56.Margin = margin;
		this.Button21.Name = "Button21";
		System.Windows.Forms.Button button57 = this.Button21;
		size = new System.Drawing.Size(60, 38);
		button57.Size = size;
		this.Button21.TabIndex = 0;
		this.Button21.Text = "Button1";
		this.Button21.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button58 = this.Button22;
		location = new System.Drawing.Point(323, 3);
		button58.Location = location;
		System.Windows.Forms.Button button59 = this.Button22;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button59.Margin = margin;
		this.Button22.Name = "Button22";
		System.Windows.Forms.Button button60 = this.Button22;
		size = new System.Drawing.Size(60, 38);
		button60.Size = size;
		this.Button22.TabIndex = 0;
		this.Button22.Text = "Button1";
		this.Button22.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button61 = this.Button23;
		location = new System.Drawing.Point(387, 3);
		button61.Location = location;
		System.Windows.Forms.Button button62 = this.Button23;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button62.Margin = margin;
		this.Button23.Name = "Button23";
		System.Windows.Forms.Button button63 = this.Button23;
		size = new System.Drawing.Size(60, 38);
		button63.Size = size;
		this.Button23.TabIndex = 0;
		this.Button23.Text = "Button1";
		this.Button23.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button64 = this.Button24;
		location = new System.Drawing.Point(451, 3);
		button64.Location = location;
		System.Windows.Forms.Button button65 = this.Button24;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button65.Margin = margin;
		this.Button24.Name = "Button24";
		System.Windows.Forms.Button button66 = this.Button24;
		size = new System.Drawing.Size(60, 38);
		button66.Size = size;
		this.Button24.TabIndex = 0;
		this.Button24.Text = "Button1";
		this.Button24.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button67 = this.Button25;
		location = new System.Drawing.Point(515, 3);
		button67.Location = location;
		System.Windows.Forms.Button button68 = this.Button25;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button68.Margin = margin;
		this.Button25.Name = "Button25";
		System.Windows.Forms.Button button69 = this.Button25;
		size = new System.Drawing.Size(60, 38);
		button69.Size = size;
		this.Button25.TabIndex = 0;
		this.Button25.Text = "Button1";
		this.Button25.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button70 = this.Button26;
		location = new System.Drawing.Point(579, 3);
		button70.Location = location;
		System.Windows.Forms.Button button71 = this.Button26;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button71.Margin = margin;
		this.Button26.Name = "Button26";
		System.Windows.Forms.Button button72 = this.Button26;
		size = new System.Drawing.Size(60, 38);
		button72.Size = size;
		this.Button26.TabIndex = 0;
		this.Button26.Text = "Button1";
		this.Button26.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button73 = this.Button28;
		location = new System.Drawing.Point(3, 44);
		button73.Location = location;
		System.Windows.Forms.Button button74 = this.Button28;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button74.Margin = margin;
		this.Button28.Name = "Button28";
		System.Windows.Forms.Button button75 = this.Button28;
		size = new System.Drawing.Size(60, 38);
		button75.Size = size;
		this.Button28.TabIndex = 0;
		this.Button28.Text = "Button1";
		this.Button28.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button76 = this.Button29;
		location = new System.Drawing.Point(67, 44);
		button76.Location = location;
		System.Windows.Forms.Button button77 = this.Button29;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button77.Margin = margin;
		this.Button29.Name = "Button29";
		System.Windows.Forms.Button button78 = this.Button29;
		size = new System.Drawing.Size(60, 38);
		button78.Size = size;
		this.Button29.TabIndex = 0;
		this.Button29.Text = "Button1";
		this.Button29.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button79 = this.Button30;
		location = new System.Drawing.Point(131, 44);
		button79.Location = location;
		System.Windows.Forms.Button button80 = this.Button30;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button80.Margin = margin;
		this.Button30.Name = "Button30";
		System.Windows.Forms.Button button81 = this.Button30;
		size = new System.Drawing.Size(60, 38);
		button81.Size = size;
		this.Button30.TabIndex = 0;
		this.Button30.Text = "Button1";
		this.Button30.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button82 = this.Button31;
		location = new System.Drawing.Point(195, 44);
		button82.Location = location;
		System.Windows.Forms.Button button83 = this.Button31;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button83.Margin = margin;
		this.Button31.Name = "Button31";
		System.Windows.Forms.Button button84 = this.Button31;
		size = new System.Drawing.Size(60, 38);
		button84.Size = size;
		this.Button31.TabIndex = 0;
		this.Button31.Text = "Button1";
		this.Button31.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button85 = this.Button32;
		location = new System.Drawing.Point(259, 44);
		button85.Location = location;
		System.Windows.Forms.Button button86 = this.Button32;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button86.Margin = margin;
		this.Button32.Name = "Button32";
		System.Windows.Forms.Button button87 = this.Button32;
		size = new System.Drawing.Size(60, 38);
		button87.Size = size;
		this.Button32.TabIndex = 0;
		this.Button32.Text = "Button1";
		this.Button32.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button88 = this.Button33;
		location = new System.Drawing.Point(323, 44);
		button88.Location = location;
		System.Windows.Forms.Button button89 = this.Button33;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button89.Margin = margin;
		this.Button33.Name = "Button33";
		System.Windows.Forms.Button button90 = this.Button33;
		size = new System.Drawing.Size(60, 38);
		button90.Size = size;
		this.Button33.TabIndex = 0;
		this.Button33.Text = "Button1";
		this.Button33.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button91 = this.Button34;
		location = new System.Drawing.Point(387, 44);
		button91.Location = location;
		System.Windows.Forms.Button button92 = this.Button34;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button92.Margin = margin;
		this.Button34.Name = "Button34";
		System.Windows.Forms.Button button93 = this.Button34;
		size = new System.Drawing.Size(60, 38);
		button93.Size = size;
		this.Button34.TabIndex = 0;
		this.Button34.Text = "Button1";
		this.Button34.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button94 = this.Button35;
		location = new System.Drawing.Point(451, 44);
		button94.Location = location;
		System.Windows.Forms.Button button95 = this.Button35;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button95.Margin = margin;
		this.Button35.Name = "Button35";
		System.Windows.Forms.Button button96 = this.Button35;
		size = new System.Drawing.Size(60, 38);
		button96.Size = size;
		this.Button35.TabIndex = 0;
		this.Button35.Text = "Button1";
		this.Button35.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button97 = this.Button36;
		location = new System.Drawing.Point(515, 44);
		button97.Location = location;
		System.Windows.Forms.Button button98 = this.Button36;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button98.Margin = margin;
		this.Button36.Name = "Button36";
		System.Windows.Forms.Button button99 = this.Button36;
		size = new System.Drawing.Size(60, 38);
		button99.Size = size;
		this.Button36.TabIndex = 0;
		this.Button36.Text = "Button1";
		this.Button36.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button100 = this.Button37;
		location = new System.Drawing.Point(579, 44);
		button100.Location = location;
		System.Windows.Forms.Button button101 = this.Button37;
		margin = new System.Windows.Forms.Padding(3, 3, 1, 0);
		button101.Margin = margin;
		this.Button37.Name = "Button37";
		System.Windows.Forms.Button button102 = this.Button37;
		size = new System.Drawing.Size(60, 38);
		button102.Size = size;
		this.Button37.TabIndex = 0;
		this.Button37.Text = "Button1";
		this.Button37.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.txtNetTotal);
		this.GroupBox10.Controls.Add(this.lblNetTotal);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox10;
		location = new System.Drawing.Point(427, 420);
		groupBox19.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox10;
		size = new System.Drawing.Size(356, 86);
		groupBox20.Size = size;
		this.GroupBox10.TabIndex = 7;
		this.GroupBox10.TabStop = false;
		this.picTitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Windows.Forms.PictureBox pictureBox3 = this.picTitle;
		location = new System.Drawing.Point(6, 10);
		pictureBox3.Location = location;
		this.picTitle.Name = "picTitle";
		System.Windows.Forms.PictureBox pictureBox4 = this.picTitle;
		size = new System.Drawing.Size(609, 55);
		pictureBox4.Size = size;
		this.picTitle.TabIndex = 45;
		this.picTitle.TabStop = false;
		this.grpDateTime.Controls.Add(this.dtSaleTime);
		this.grpDateTime.Controls.Add(this.dtSaleDate);
		this.grpDateTime.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.grpDateTime;
		location = new System.Drawing.Point(373, 81);
		groupBox21.Location = location;
		this.grpDateTime.Name = "grpDateTime";
		System.Windows.Forms.GroupBox groupBox22 = this.grpDateTime;
		size = new System.Drawing.Size(242, 39);
		groupBox22.Size = size;
		this.grpDateTime.TabIndex = 2;
		this.grpDateTime.TabStop = false;
		this.grpDateTime.Text = "Date/Time";
		this.dtSaleTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtSaleTime;
		location = new System.Drawing.Point(132, 15);
		dateTimePicker5.Location = location;
		this.dtSaleTime.Name = "dtSaleTime";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtSaleTime;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker6.Size = size;
		this.dtSaleTime.TabIndex = 1;
		this.dtSaleTime.TabStop = false;
		this.dtSaleDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtSaleDate;
		location = new System.Drawing.Point(6, 15);
		dateTimePicker7.Location = location;
		this.dtSaleDate.Name = "dtSaleDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtSaleDate;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker8.Size = size;
		this.dtSaleDate.TabIndex = 0;
		this.dtSaleDate.TabStop = false;
		this.GroupBox15.Controls.Add(this.UiCtrlScreenLock1);
		this.GroupBox15.Controls.Add(this.lblCopies);
		this.GroupBox15.Controls.Add(this.txtNoofCopies);
		this.GroupBox15.Controls.Add(this.btnSearchInvoice);
		this.GroupBox15.Controls.Add(this.chkPrintInvoice);
		this.GroupBox15.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox15;
		location = new System.Drawing.Point(221, 420);
		groupBox23.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox15;
		size = new System.Drawing.Size(147, 85);
		groupBox24.Size = size;
		this.GroupBox15.TabIndex = 6;
		this.GroupBox15.TabStop = false;
		this.UiCtrlScreenLock1.FormName = Candela.uiCtrlScreenLock.EnumFormName.Sales;
		Candela.uiCtrlScreenLock uiCtrlScreenLock2 = this.UiCtrlScreenLock1;
		location = new System.Drawing.Point(83, 44);
		uiCtrlScreenLock2.Location = location;
		this.UiCtrlScreenLock1.Name = "UiCtrlScreenLock1";
		Candela.uiCtrlScreenLock uiCtrlScreenLock3 = this.UiCtrlScreenLock1;
		size = new System.Drawing.Size(46, 37);
		uiCtrlScreenLock3.Size = size;
		this.UiCtrlScreenLock1.TabIndex = 4;
		this.UiCtrlScreenLock1.TabStop = false;
		this.UiCtrlScreenLock1.Tag = "HideText";
		this.UiCtrlScreenLock1.Visible = false;
		System.Windows.Forms.Label label4 = this.lblCopies;
		location = new System.Drawing.Point(6, 20);
		label4.Location = location;
		this.lblCopies.Name = "lblCopies";
		System.Windows.Forms.Label label5 = this.lblCopies;
		size = new System.Drawing.Size(89, 15);
		label5.Size = size;
		this.lblCopies.TabIndex = 1;
		this.lblCopies.Text = "No. Of Copies";
		this.txtNoofCopies.BackColor = System.Drawing.SystemColors.HotTrack;
		System.Windows.Forms.TextBox textBox11 = this.txtNoofCopies;
		location = new System.Drawing.Point(109, 18);
		textBox11.Location = location;
		this.txtNoofCopies.MaxLength = 3;
		this.txtNoofCopies.Name = "txtNoofCopies";
		System.Windows.Forms.TextBox textBox12 = this.txtNoofCopies;
		size = new System.Drawing.Size(32, 20);
		textBox12.Size = size;
		this.txtNoofCopies.TabIndex = 2;
		this.txtNoofCopies.TabStop = false;
		this.txtNoofCopies.Tag = "IsRequired";
		System.Windows.Forms.Button button103 = this.btnSearchInvoice;
		location = new System.Drawing.Point(6, 44);
		button103.Location = location;
		this.btnSearchInvoice.Name = "btnSearchInvoice";
		System.Windows.Forms.Button button104 = this.btnSearchInvoice;
		size = new System.Drawing.Size(68, 37);
		button104.Size = size;
		this.btnSearchInvoice.TabIndex = 3;
		this.btnSearchInvoice.TabStop = false;
		this.btnSearchInvoice.Tag = "";
		this.btnSearchInvoice.Text = "Search Bill";
		this.btnSearchInvoice.UseVisualStyleBackColor = true;
		this.chkPrintInvoice.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox12 = this.chkPrintInvoice;
		location = new System.Drawing.Point(5, 0);
		checkBox12.Location = location;
		this.chkPrintInvoice.Name = "chkPrintInvoice";
		System.Windows.Forms.CheckBox checkBox13 = this.chkPrintInvoice;
		size = new System.Drawing.Size(63, 17);
		checkBox13.Size = size;
		this.chkPrintInvoice.TabIndex = 0;
		this.chkPrintInvoice.TabStop = false;
		this.chkPrintInvoice.Text = "Print Bill";
		this.chkPrintInvoice.UseVisualStyleBackColor = true;
		this.grpComments.Controls.Add(this.txtComments);
		this.grpComments.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.grpComments;
		location = new System.Drawing.Point(6, 420);
		groupBox25.Location = location;
		this.grpComments.Name = "grpComments";
		System.Windows.Forms.GroupBox groupBox26 = this.grpComments;
		size = new System.Drawing.Size(209, 86);
		groupBox26.Size = size;
		this.grpComments.TabIndex = 5;
		this.grpComments.TabStop = false;
		this.grpComments.Text = "Com&ments";
		System.Windows.Forms.TextBox textBox13 = this.txtComments;
		location = new System.Drawing.Point(6, 14);
		textBox13.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox14 = this.txtComments;
		size = new System.Drawing.Size(197, 66);
		textBox14.Size = size;
		this.txtComments.TabIndex = 0;
		this.pnlLoaders.Controls.Add(this.lnkHideLoader);
		this.pnlLoaders.Controls.Add(this.btnSalesLoader);
		System.Windows.Forms.Panel panel5 = this.pnlLoaders;
		location = new System.Drawing.Point(726, 0);
		panel5.Location = location;
		this.pnlLoaders.Name = "pnlLoaders";
		System.Windows.Forms.Panel panel6 = this.pnlLoaders;
		size = new System.Drawing.Size(268, 155);
		panel6.Size = size;
		this.pnlLoaders.TabIndex = 51;
		this.pnlLoaders.Visible = false;
		this.lnkHideLoader.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.lnkHideLoader;
		location = new System.Drawing.Point(212, 9);
		linkLabel3.Location = location;
		this.lnkHideLoader.Name = "lnkHideLoader";
		System.Windows.Forms.LinkLabel linkLabel4 = this.lnkHideLoader;
		size = new System.Drawing.Size(50, 13);
		linkLabel4.Size = size;
		this.lnkHideLoader.TabIndex = 54;
		this.lnkHideLoader.TabStop = true;
		this.lnkHideLoader.Text = "<<< Hide";
		System.Windows.Forms.Button button105 = this.btnSalesLoader;
		location = new System.Drawing.Point(64, 3);
		button105.Location = location;
		this.btnSalesLoader.Name = "btnSalesLoader";
		System.Windows.Forms.Button button106 = this.btnSalesLoader;
		size = new System.Drawing.Size(134, 24);
		button106.Size = size;
		this.btnSalesLoader.TabIndex = 52;
		this.btnSalesLoader.Text = "Load Sales";
		this.btnSalesLoader.UseVisualStyleBackColor = true;
		this.FlowLayoutPanel1.Controls.Add(this.Button1);
		this.FlowLayoutPanel1.Controls.Add(this.Button2);
		this.FlowLayoutPanel1.Controls.Add(this.Button3);
		this.FlowLayoutPanel1.Controls.Add(this.Button4);
		this.FlowLayoutPanel1.Controls.Add(this.Button5);
		this.FlowLayoutPanel1.Controls.Add(this.Button6);
		this.FlowLayoutPanel1.Controls.Add(this.Button7);
		this.FlowLayoutPanel1.Controls.Add(this.Button8);
		this.FlowLayoutPanel1.Controls.Add(this.Button9);
		this.FlowLayoutPanel1.Controls.Add(this.Button10);
		this.FlowLayoutPanel1.Controls.Add(this.Button11);
		this.FlowLayoutPanel1.Controls.Add(this.Button12);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel5 = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(726, 0);
		flowLayoutPanel5.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel6 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(268, 155);
		flowLayoutPanel6.Size = size;
		this.FlowLayoutPanel1.TabIndex = 54;
		System.Windows.Forms.Button button107 = this.Button1;
		location = new System.Drawing.Point(3, 3);
		button107.Location = location;
		System.Windows.Forms.Button button108 = this.Button1;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button108.Margin = margin;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button109 = this.Button1;
		size = new System.Drawing.Size(60, 43);
		button109.Size = size;
		this.Button1.TabIndex = 0;
		this.Button1.Text = "<<";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button110 = this.Button2;
		location = new System.Drawing.Point(69, 3);
		button110.Location = location;
		System.Windows.Forms.Button button111 = this.Button2;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button111.Margin = margin;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button112 = this.Button2;
		size = new System.Drawing.Size(60, 43);
		button112.Size = size;
		this.Button2.TabIndex = 0;
		this.Button2.Text = "Button1";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button113 = this.Button3;
		location = new System.Drawing.Point(135, 3);
		button113.Location = location;
		System.Windows.Forms.Button button114 = this.Button3;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button114.Margin = margin;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button115 = this.Button3;
		size = new System.Drawing.Size(60, 43);
		button115.Size = size;
		this.Button3.TabIndex = 0;
		this.Button3.Text = "Button1";
		this.Button3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button116 = this.Button4;
		location = new System.Drawing.Point(201, 3);
		button116.Location = location;
		System.Windows.Forms.Button button117 = this.Button4;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button117.Margin = margin;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button118 = this.Button4;
		size = new System.Drawing.Size(60, 43);
		button118.Size = size;
		this.Button4.TabIndex = 0;
		this.Button4.Text = "Button1";
		this.Button4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button119 = this.Button5;
		location = new System.Drawing.Point(3, 49);
		button119.Location = location;
		System.Windows.Forms.Button button120 = this.Button5;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button120.Margin = margin;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button121 = this.Button5;
		size = new System.Drawing.Size(60, 43);
		button121.Size = size;
		this.Button5.TabIndex = 0;
		this.Button5.Text = "Button1";
		this.Button5.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button122 = this.Button6;
		location = new System.Drawing.Point(69, 49);
		button122.Location = location;
		System.Windows.Forms.Button button123 = this.Button6;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button123.Margin = margin;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button124 = this.Button6;
		size = new System.Drawing.Size(60, 43);
		button124.Size = size;
		this.Button6.TabIndex = 0;
		this.Button6.Text = "Button1";
		this.Button6.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button125 = this.Button7;
		location = new System.Drawing.Point(135, 49);
		button125.Location = location;
		System.Windows.Forms.Button button126 = this.Button7;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button126.Margin = margin;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button127 = this.Button7;
		size = new System.Drawing.Size(60, 43);
		button127.Size = size;
		this.Button7.TabIndex = 0;
		this.Button7.Text = "Button1";
		this.Button7.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button128 = this.Button8;
		location = new System.Drawing.Point(201, 49);
		button128.Location = location;
		System.Windows.Forms.Button button129 = this.Button8;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button129.Margin = margin;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button130 = this.Button8;
		size = new System.Drawing.Size(60, 43);
		button130.Size = size;
		this.Button8.TabIndex = 0;
		this.Button8.Text = "Button1";
		this.Button8.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button131 = this.Button9;
		location = new System.Drawing.Point(3, 95);
		button131.Location = location;
		System.Windows.Forms.Button button132 = this.Button9;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button132.Margin = margin;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button133 = this.Button9;
		size = new System.Drawing.Size(60, 43);
		button133.Size = size;
		this.Button9.TabIndex = 0;
		this.Button9.Text = "Button1";
		this.Button9.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button134 = this.Button10;
		location = new System.Drawing.Point(69, 95);
		button134.Location = location;
		System.Windows.Forms.Button button135 = this.Button10;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button135.Margin = margin;
		this.Button10.Name = "Button10";
		System.Windows.Forms.Button button136 = this.Button10;
		size = new System.Drawing.Size(60, 43);
		button136.Size = size;
		this.Button10.TabIndex = 0;
		this.Button10.Text = "Button1";
		this.Button10.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button137 = this.Button11;
		location = new System.Drawing.Point(135, 95);
		button137.Location = location;
		System.Windows.Forms.Button button138 = this.Button11;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button138.Margin = margin;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button139 = this.Button11;
		size = new System.Drawing.Size(60, 43);
		button139.Size = size;
		this.Button11.TabIndex = 0;
		this.Button11.Text = "Button1";
		this.Button11.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button140 = this.Button12;
		location = new System.Drawing.Point(201, 95);
		button140.Location = location;
		System.Windows.Forms.Button button141 = this.Button12;
		margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
		button141.Margin = margin;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button142 = this.Button12;
		size = new System.Drawing.Size(60, 43);
		button142.Size = size;
		this.Button12.TabIndex = 0;
		this.Button12.Text = ">>";
		this.Button12.UseVisualStyleBackColor = true;
		this.TabSaleAndReturn.Controls.Add(this.TabPgSaleAndReturn);
		this.TabSaleAndReturn.Controls.Add(this.TabPgSearch);
		System.Windows.Forms.TabControl tabSaleAndReturn = this.TabSaleAndReturn;
		location = new System.Drawing.Point(0, 0);
		tabSaleAndReturn.Location = location;
		System.Windows.Forms.TabControl tabSaleAndReturn2 = this.TabSaleAndReturn;
		margin = new System.Windows.Forms.Padding(0);
		tabSaleAndReturn2.Margin = margin;
		this.TabSaleAndReturn.Name = "TabSaleAndReturn";
		System.Windows.Forms.TabControl tabSaleAndReturn3 = this.TabSaleAndReturn;
		location = new System.Drawing.Point(0, 0);
		tabSaleAndReturn3.Padding = location;
		this.TabSaleAndReturn.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSaleAndReturn4 = this.TabSaleAndReturn;
		size = new System.Drawing.Size(1028, 546);
		tabSaleAndReturn4.Size = size;
		this.TabSaleAndReturn.TabIndex = 0;
		this.TabSaleAndReturn.TabStop = false;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.Panel2.Controls.Add(this.btnHelpForKeys);
		this.Panel2.Controls.Add(this.lnkSaveGridStructure);
		this.Panel2.Controls.Add(this.lnkLoader);
		this.Panel2.Controls.Add(this.btnTouchScreen);
		this.Panel2.Controls.Add(this.TabSaleAndReturn);
		System.Windows.Forms.Panel panel7 = this.Panel2;
		location = new System.Drawing.Point(6, 0);
		panel7.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel8 = this.Panel2;
		size = new System.Drawing.Size(1017, 550);
		panel8.Size = size;
		this.Panel2.TabIndex = 56;
		this.btnHelpForKeys.Image = (System.Drawing.Image)resources.GetObject("btnHelpForKeys.Image");
		System.Windows.Forms.Button button143 = this.btnHelpForKeys;
		location = new System.Drawing.Point(976, 3);
		button143.Location = location;
		this.btnHelpForKeys.Name = "btnHelpForKeys";
		System.Windows.Forms.Button button144 = this.btnHelpForKeys;
		size = new System.Drawing.Size(21, 22);
		button144.Size = size;
		this.btnHelpForKeys.TabIndex = 56;
		this.btnHelpForKeys.TabStop = false;
		this.btnHelpForKeys.UseVisualStyleBackColor = true;
		this.lnkSaveGridStructure.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel5 = this.lnkSaveGridStructure;
		location = new System.Drawing.Point(780, 8);
		linkLabel5.Location = location;
		this.lnkSaveGridStructure.Name = "lnkSaveGridStructure";
		System.Windows.Forms.LinkLabel linkLabel6 = this.lnkSaveGridStructure;
		size = new System.Drawing.Size(100, 13);
		linkLabel6.Size = size;
		this.lnkSaveGridStructure.TabIndex = 59;
		this.lnkSaveGridStructure.TabStop = true;
		this.lnkSaveGridStructure.Text = "Save Grid Structure";
		this.lnkLoader.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel7 = this.lnkLoader;
		location = new System.Drawing.Point(709, 8);
		linkLabel7.Location = location;
		this.lnkLoader.Name = "lnkLoader";
		System.Windows.Forms.LinkLabel linkLabel8 = this.lnkLoader;
		size = new System.Drawing.Size(66, 13);
		linkLabel8.Size = size;
		this.lnkLoader.TabIndex = 58;
		this.lnkLoader.TabStop = true;
		this.lnkLoader.Text = "Loaders >>>";
		System.Windows.Forms.Button button145 = this.btnTouchScreen;
		location = new System.Drawing.Point(886, 3);
		button145.Location = location;
		this.btnTouchScreen.Name = "btnTouchScreen";
		System.Windows.Forms.Button button146 = this.btnTouchScreen;
		size = new System.Drawing.Size(89, 22);
		button146.Size = size;
		this.btnTouchScreen.TabIndex = 57;
		this.btnTouchScreen.TabStop = false;
		this.btnTouchScreen.Text = "Change View";
		this.btnTouchScreen.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 600);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmNonPaymentTill";
		this.Text = "Non Payment Till (POS)";
		this.GroupBox6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSaleReturn).EndInit();
		this.grpProductSKU.ResumeLayout(false);
		this.grpProductSKU.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.GroupBox18.ResumeLayout(false);
		this.GroupBox18.PerformLayout();
		this.grpSalePerson.ResumeLayout(false);
		this.grpSalePerson.PerformLayout();
		this.grpInvoiceNo.ResumeLayout(false);
		this.grpInvoiceNo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgSearch.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.TabPgSaleAndReturn.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.pnlGridSettings.ResumeLayout(false);
		this.pnlGridSettings.PerformLayout();
		this.FlowLayoutPanel4.ResumeLayout(false);
		this.FlowLayoutPanel2.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.picTitle).EndInit();
		this.grpDateTime.ResumeLayout(false);
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.grpComments.ResumeLayout(false);
		this.grpComments.PerformLayout();
		this.pnlLoaders.ResumeLayout(false);
		this.pnlLoaders.PerformLayout();
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.TabSaleAndReturn.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		btnPrint.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnPrint.ImageKey = "Print";
		try
		{
			btnLastInv.Image = Image.FromFile(Application.StartupPath + "\\Images\\Last_Invoice.ico");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			switch (Condition)
			{
			case null:
			case "":
				mobjDTSales = NonPaymentTillDAL.GetAll(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.POSCode, mViewableInvoiceCount);
				GridEX1.DataSource = mobjDTSales;
				GridEX1.RetrieveStructure();
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, GridEX1.Name, GridEX1);
				Application.DoEvents();
				if (mobjDTSales.Rows.Count > 0)
				{
					mobjDTSales.Constraints.Add(new UniqueConstraint("UK", mobjDTSales.Columns[0], isPrimaryKey: true));
				}
				break;
			case "MaxInv":
				mobjDTMaxSales = NonPaymentTillDAL.Maxinvoice(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.POSCode);
				break;
			case "Search":
				if (!chkCancel.Checked)
				{
					mobjDTSales = NonPaymentTillDAL.SearchInvoices(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToString(Interaction.IIf(CheckBox1.Checked, "", ModUtlVariables.gObjUserInfo.POSCode)), txtSearchInvoiceNo.Text.Trim(), dtpSearchFrom.Value, dtpSearchTo.Value);
				}
				else if (chkCancel.Checked)
				{
					mobjDTSales = NonPaymentTillDAL.SearchInvoices(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToString(Interaction.IIf(CheckBox1.Checked, "", ModUtlVariables.gObjUserInfo.POSCode)), txtSearchInvoiceNo.Text.Trim(), dtpSearchFrom.Value, dtpSearchTo.Value, "", IsCanceled: true);
				}
				GridEX1.DataSource = mobjDTSales;
				GridEX1.RetrieveStructure();
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, GridEX1.Name, GridEX1);
				break;
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Search", TextCompare: false) == 0)))
			{
				return;
			}
			foreach (GridEXColumn column in GridEX1.RootTable.Columns)
			{
				column.Visible = false;
			}
			GridEX1.RootTable.Columns[8].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			GridEX1.RootTable.Columns[8].Visible = true;
			GridEX1.RootTable.Columns[8].Width = 150;
			GridEX1.RootTable.Columns[0].Visible = true;
			GridEX1.RootTable.Columns[13].Visible = true;
			GridEX1.RootTable.Columns[28].Visible = true;
			GridEX1.RootTable.Columns[29].Visible = true;
			GridEX1.RootTable.Columns[30].Visible = true;
			GridEX1.RootTable.Columns[28].HeaderAlignment = TextAlignment.Far;
			GridEX1.RootTable.Columns[0].FormatString = "";
			GridEX1.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
			GridEX1.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "########0", "#########." + new string('0', global::Utility.Utility.gintQtyRound)));
			if (mobjControlList["btnDeleteLoaded"] == null)
			{
				GridEX1.RootTable.Columns[30].Visible = false;
			}
			else
			{
				GridEX1.RootTable.Columns[30].Visible = true;
				GridEX1.RootTable.Columns[30].Selectable = true;
				GridEX1.RootTable.Columns[30].ButtonStyle = ButtonStyle.ButtonCell;
			}
			if (!chkCancel.Checked)
			{
				GridEX1.RootTable.Columns[29].Visible = true;
				GridEX1.RootTable.Columns[29].Selectable = true;
				GridEX1.RootTable.Columns[29].ButtonStyle = ButtonStyle.ButtonCell;
			}
			else
			{
				GridEX1.RootTable.Columns[29].Visible = false;
			}
			try
			{
				if (dvForDeleteButon.Count > 0)
				{
					GridEX1.RootTable.Columns[30].ButtonText = dvForDeleteButon[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Search", TextCompare: false) != 0 || GridEX1.RowCount > 0) && 0 == 0)
			{
				double num = 0.0;
				num = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[13], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
				GridEX1.GetTotalRow().Cells[13].Text = Strings.Format(Math.Round(num, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdSaleReturn.RootTable.RowHeight = 25;
			grdSaleReturn.EmptyRows = false;
			grdSaleReturn.RootTable.Columns[0].FormatString = "";
			grdSaleReturn.RootTable.Columns[1].FormatString = "";
			grdSaleReturn.RootTable.Columns[2].FormatString = "";
			grdSaleReturn.RootTable.Columns[6].FormatString = "";
			grdSaleReturn.RootTable.Columns[7].FormatString = "";
			grdSaleReturn.RootTable.Columns[8].FormatString = "";
			grdSaleReturn.RootTable.Columns[9].FormatString = "";
			grdSaleReturn.RootTable.Columns[9].MaxLength = 25;
			grdSaleReturn.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "#########." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdSaleReturn.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdSaleReturn.RootTable.Columns[18].FormatString = "";
			grdSaleReturn.RootTable.Columns[0].Selectable = false;
			grdSaleReturn.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[18].TextAlignment = TextAlignment.Center;
			grdSaleReturn.RootTable.Columns[18].ColumnType = ColumnType.Link;
			grdSaleReturn.RootTable.Columns[10].ColumnType = ColumnType.Link;
			grdSaleReturn.RootTable.Columns[4].ColumnType = ColumnType.Link;
			grdSaleReturn.RootTable.Columns[1].Visible = false;
			grdSaleReturn.RootTable.Columns[2].Visible = false;
			grdSaleReturn.RootTable.Columns[6].Visible = false;
			grdSaleReturn.RootTable.Columns[13].Visible = false;
			grdSaleReturn.RootTable.Columns[35].Visible = false;
			grdSaleReturn.RootTable.Columns[19].Visible = false;
			grdSaleReturn.RootTable.Columns[20].Visible = false;
			grdSaleReturn.RootTable.Columns[11].Visible = false;
			grdSaleReturn.RootTable.Columns[3].Visible = false;
			grdSaleReturn.RootTable.Columns[32].Visible = false;
			grdSaleReturn.RootTable.Columns[33].Visible = false;
			grdSaleReturn.RootTable.Columns[5].Visible = false;
			grdSaleReturn.RootTable.Columns[24].Visible = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ItemWiseSalesPersonOnSales").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				grdSaleReturn.RootTable.Columns[4].Visible = false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DefaultSalesUnit.ToString(), "0", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DefaultSalesUnit.ToString(), "", TextCompare: false) == 0))
			{
				grdSaleReturn.RootTable.Columns[10].Visible = false;
			}
			if (ModUtlVariables.gObjUserInfo.AllowPOSDiscountEditing)
			{
				grdSaleReturn.RootTable.Columns[15].Caption = "U.Dist";
				grdSaleReturn.RootTable.Columns[16].Caption = "T.Dist";
				grdSaleReturn.RootTable.Columns[4].Caption = "SP Code";
				grdSaleReturn.RootTable.Columns[15].Visible = false;
				grdSaleReturn.RootTable.Columns[0].Width = 30;
				grdSaleReturn.RootTable.Columns[7].Width = 120;
				grdSaleReturn.RootTable.Columns[8].Width = 120;
				grdSaleReturn.RootTable.Columns[9].Width = 60;
				grdSaleReturn.RootTable.Columns[15].Width = 50;
				grdSaleReturn.RootTable.Columns[16].Width = 60;
				grdSaleReturn.RootTable.Columns[15].Selectable = true;
				grdSaleReturn.RootTable.Columns[15].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			}
			else
			{
				grdSaleReturn.RootTable.Columns[0].Width = 50;
				grdSaleReturn.RootTable.Columns[15].Selectable = false;
				grdSaleReturn.RootTable.Columns[15].Visible = false;
			}
			grdSaleReturn.RootTable.Columns[21].Visible = false;
			grdSaleReturn.RootTable.Columns[22].Visible = false;
			grdSaleReturn.RootTable.Columns[23].Visible = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableBatchOnSale").ToString(), "True", TextCompare: false) == 0)
			{
				grdSaleReturn.RootTable.Columns[9].Visible = true;
				grdSaleReturn.RootTable.Columns[9].Selectable = true;
				grdSaleReturn.RootTable.Columns[9].Width = 60;
			}
			else
			{
				grdSaleReturn.RootTable.Columns[9].Visible = false;
			}
			grdSaleReturn.RootTable.Columns[4].Width = 60;
			grdSaleReturn.RootTable.Columns[18].Width = 50;
			grdSaleReturn.RootTable.Columns[14].Width = 60;
			grdSaleReturn.RootTable.Columns[12].Width = 60;
			grdSaleReturn.RootTable.Columns[7].Width = 140;
			grdSaleReturn.RootTable.Columns[8].Width = 150;
			grdSaleReturn.RootTable.Columns[17].Width = 80;
			grdSaleReturn.RootTable.Columns[10].Width = 40;
			grdSaleReturn.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
			grdSaleReturn.RootTable.Columns[1].Selectable = false;
			grdSaleReturn.RootTable.Columns[2].Selectable = false;
			grdSaleReturn.RootTable.Columns[6].Selectable = false;
			grdSaleReturn.RootTable.Columns[7].Selectable = false;
			grdSaleReturn.RootTable.Columns[8].Selectable = false;
			grdSaleReturn.RootTable.Columns[13].Selectable = false;
			grdSaleReturn.RootTable.Columns[25].Visible = false;
			grdSaleReturn.RootTable.Columns[26].Visible = false;
			grdSaleReturn.RootTable.Columns[27].Visible = false;
			grdSaleReturn.RootTable.Columns[28].Visible = false;
			grdSaleReturn.RootTable.Columns[29].Visible = false;
			grdSaleReturn.RootTable.Columns[30].Visible = false;
			grdSaleReturn.RootTable.Columns[31].Visible = false;
			grdSaleReturn.RootTable.Columns[34].Visible = false;
			if (!ModUtlVariables.gObjUserInfo.AllowPOSPriceEditing)
			{
				grdSaleReturn.RootTable.Columns[12].CellStyle.BackColor = Color.White;
				grdSaleReturn.RootTable.Columns[12].Selectable = false;
			}
			else
			{
				grdSaleReturn.RootTable.Columns[12].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			}
			grdSaleReturn.RootTable.Columns[16].Selectable = false;
			grdSaleReturn.RootTable.Columns[16].Visible = false;
			grdSaleReturn.RootTable.Columns[17].Selectable = false;
			grdSaleReturn.RootTable.Columns[14].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdSaleReturn.AllowRemoveColumns = InheritableBoolean.False;
			grdSaleReturn.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			grdSaleReturn.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
			grdSaleReturn.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdSaleReturn.EnterKeyBehavior = EnterKeyBehavior.NextCell;
			txtNetTotal.Font = new Font(txtNetTotal.Font.FontFamily, 32f, FontStyle.Bold);
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSaleReturn", grdSaleReturn);
			try
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("NPTillGridColSettings");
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
				dataTable.Columns[17].Expression = "([Rate]*[Qty])-[Discount]";
				dataTable.Columns[16].Expression = "[Unit Discount]*[Qty]";
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		checked
		{
			try
			{
				if (!Information.IsNothing(mobjConfigVariablesList))
				{
					mobjConfigVariablesList = null;
				}
				mobjConfigVariablesList = new NameValueCollection();
				mobjConfigVariablesList.Add("IsEnableQty", global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty"));
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsCustomerDisplay")))
				{
					mobjConfigVariablesList.Add("DisplayUnitPort", global::Utility.Utility.GetSystemConfigurationValue("DisplayUnitPort"));
				}
				mobjConfigVariablesList.Add("IsShowPictureOnPOS", global::Utility.Utility.GetSystemConfigurationValue("IsShowPictureOnPOS"));
				chkShowPicture.Checked = Conversions.ToBoolean(mobjConfigVariablesList["IsShowPictureOnPOS"]);
				if (global::Utility.Utility.gblnIsReplicatedShop)
				{
					mobjConfigVariablesList.Add("Show Sales Search Button for shops", global::Utility.Utility.GetSystemConfigurationValue("Show Sales Search Button for shops"));
					btnSearchInvoice.Visible = Conversions.ToBoolean(mobjConfigVariablesList.Get("Show Sales Search Button for shops"));
					mobjConfigVariablesList.Add("Invoice Navigation For Replecated Shop", global::Utility.Utility.GetSystemConfigurationValue("Invoice Navigation For Replecated Shop"));
					mViewableInvoiceCount = (int)Math.Round(Conversion.Val("" + mobjConfigVariablesList["Invoice Navigation For Replecated Shop"]));
				}
				else
				{
					mobjConfigVariablesList.Add("Invoice Navigation On SalesAndReturns", global::Utility.Utility.GetSystemConfigurationValue("Invoice Navigation On SalesAndReturns"));
					mViewableInvoiceCount = (int)Math.Round(Conversion.Val("" + mobjConfigVariablesList["Invoice Navigation On SalesAndReturns"]));
				}
				mobjConfigVariablesList.Add("EnablePrintInvoice", global::Utility.Utility.GetSystemConfigurationValue("EnablePrintInvoice"));
				if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mobjConfigVariablesList["EnablePrintInvoice"].Trim(), "", TextCompare: false) == 0, false, mobjConfigVariablesList["EnablePrintInvoice"])))
				{
					chkPrintInvoice.Checked = true;
				}
				else
				{
					chkPrintInvoice.Checked = false;
				}
				mobjConfigVariablesList.Add("NoofInvoiceCopies", global::Utility.Utility.GetSystemConfigurationValue("NoofInvoiceCopies"));
				if (Conversion.Val("" + mobjConfigVariablesList["NoofInvoiceCopies"]) == 0.0)
				{
					txtNoofCopies.Text = "2";
				}
				else
				{
					txtNoofCopies.Text = Conversions.ToString(Conversion.Val("" + mobjConfigVariablesList["NoofInvoiceCopies"]));
				}
				mobjConfigVariablesList.Add("IsShowSalePerson", global::Utility.Utility.GetSystemConfigurationValue("IsShowSalePerson"));
				if (Conversions.ToBoolean(mobjConfigVariablesList["IsShowSalePerson"]))
				{
					grpSalePerson.Enabled = true;
				}
				else
				{
					grpSalePerson.Enabled = false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowCutPieceDiscount").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					chkCPDiscount.Enabled = true;
				}
				else
				{
					chkCPDiscount.Enabled = false;
				}
				txtProductCode.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
				txtEmployeeCode.FilterByShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				txtEmployeeCode.ShowSalesPersonOnly = true;
				chkCPDiscount.Visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowCutPieceDiscount"), "True", TextCompare: false) == 0, true, false));
				lblNetTotal.Font = new Font(lblNetTotal.Font.Name, 16f, FontStyle.Bold);
				try
				{
					string text = Application.StartupPath + "\\Images\\banner.jpg";
					if (File.Exists(text))
					{
						picTitle.SizeMode = PictureBoxSizeMode.StretchImage;
						picTitle.Load(text);
						picTitle.Paint -= picTitle_Paint;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				DataTable dataTable = new DataTable();
				DataView dataView = new DataView();
				dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()];
				dataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[is sales person]='1' and [Read Only]='" + Strings.Trim(Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID)) + "'").ToTable("Emp");
				if (dataTable.Rows.Count > 0)
				{
					txtEmployeeCode.txtEmployeeCode.Text = dataTable.Rows[0]["Shop Employee Code"].ToString().Trim();
					txtEmployeeCode.EmployeeID = Conversions.ToInteger(dataTable.Rows[0]["Shop Employee Id"].ToString().Trim());
					txtEmployeeCode.EmployeeName = dataTable.Rows[0]["Shop Employee Name"].ToString().Trim();
					txtEmployeeCode_Enter(txtEmployeeCode, null);
					txtEmployeeCode_GetEmployee(txtEmployeeCode);
					IsSalesPersonAttached = true;
					txtEmployeeCode.Enabled = false;
				}
				try
				{
					dvForDeleteButon = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ProjectData.ClearProjectError();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableTouchScreen").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
				{
					FlowLayoutPanel1.Visible = false;
					FlowLayoutPanel2.Visible = false;
					FlowLayoutPanel4.Visible = false;
					PictureBox1.Visible = true;
				}
				else
				{
					FlowLayoutPanel1.Visible = true;
					FlowLayoutPanel2.Visible = true;
					FlowLayoutPanel4.Visible = true;
					PictureBox1.Visible = false;
				}
				lnkLoader.Visible = ShopDAL.IsWholeSalesAllowed(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				lnkLoader.Tag = lnkLoader.Visible.ToString();
				DefaultSalesUnit = global::Utility.Utility.GetSystemConfigurationValue("DefultSaleUnit").ToString();
				DefaultSalesUnit = global::Utility.Utility.GetSystemConfigurationValue("DefultSaleUnit").ToString();
				IsEnableQty = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				IsCustomerDisplay = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCustomerDisplay").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				RetailPriceMethodology = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology").ToString()));
				Distinct_items_in_Sales = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Distinct_items_in_Sales").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				TouchType = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("TouchScreenButton").ToString()));
				if (global::Utility.Utility.GetSystemConfigurationValue("weight_barcode_pattern").ToString().Length == 0)
				{
					txtProductCode.AllowiWeightBarCodeScanning = false;
				}
				switch ((int)Math.Round(Conversion.Val(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "ShopBasedNegativeInventory").ToString())))
				{
				case 1:
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Block_Negative_Inventory_Sale").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						NegativeInventoryCheck = EnumNegativeInventoryStatus.Block;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsShowShopInvMsg").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						NegativeInventoryCheck = EnumNegativeInventoryStatus.Warning;
					}
					else
					{
						NegativeInventoryCheck = EnumNegativeInventoryStatus.Allow;
					}
					break;
				case 2:
					NegativeInventoryCheck = EnumNegativeInventoryStatus.Allow;
					break;
				case 3:
					NegativeInventoryCheck = EnumNegativeInventoryStatus.Block;
					break;
				case 4:
					NegativeInventoryCheck = EnumNegativeInventoryStatus.Warning;
					break;
				}
				dtLineItemNegativeInventoryStatus = new ShopDAL().GetLineItemsWithNegativeInventoryStatus("frmSaleAndReturn", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			if ((mode == global::Utility.Utility.EnumDataMode.Edit) & (GridEX1.RowCount > 0))
			{
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
			}
			else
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			TabSaleAndReturn.TabPages.Remove(TabPgSearch);
			mintPkId = 0;
			mintPkHoldingId = 0;
			mobjDTSaleItemsCopy = null;
			txtPOSInvoiceNo.Text = "";
			txtPOSInvoiceNo.Tag = 0;
			dtSaleDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtSaleTime.Value = dtSaleDate.Value;
			dtSaleTime.Enabled = false;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsClearSalesPerson"), "False", TextCompare: false) != 0 && !IsSalesPersonAttached) ? true : false)
			{
				txtEmployeeCode.EmployeeID = 0;
				txtEmployeeCode.Text = "";
				txtEmployeeName.Text = "";
			}
			txtProductQty.MaxLength = checked(6 + global::Utility.Utility.gintQtyRound);
			txtProductCode.ScanningMode = uiCtrlProductCode.BarCodeStyles.StandardBarCode;
			txtProductCode.Text = "";
			txtProductCode.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			txtProductQty.Text = Strings.Format(Math.Round(1m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			bool isApplicableOnAllSales = false;
			NonPaymentTillDAL.GetMarketingDiscountValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, DateTime.Now, 0.0, ref isApplicableOnAllSales);
			GetSaleItems();
			txtNetTotal.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtComments.Text = "";
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsCustomerDisplay")))
			{
				Timer1.Enabled = true;
			}
			else
			{
				Timer1.Enabled = false;
			}
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsShowSalePerson")) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsClearSalesPerson"), "True", TextCompare: false) == 0))
			{
				txtEmployeeCode.Focus();
			}
			else if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty")) == 1.0)
			{
				txtProductQty.Focus();
				txtProductQty.SelectionStart = 0;
				txtProductQty.SelectionLength = txtProductQty.Text.Length;
			}
			else if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty")) == 2.0)
			{
				txtProductCode.Focus();
				txtProductCode.txtProductCode.SelectionStart = 0;
			}
			btnReturn.BackColor = Color.LightBlue;
			mblnIsReturnON = false;
			chkCPDiscount.Checked = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			PictureBox1.Image = null;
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			ModeStatus = Mode;
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) & (Conversions.ToDouble(value) != 1.0))
			{
				if (Mode != global::Utility.Utility.EnumDataMode.Disabled)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					return;
				}
			}
			else if (ModUtlVariables.gObjUserInfo.ShopInfo.shopGroup.ShopGroupID == 1)
			{
				if (Mode != global::Utility.Utility.EnumDataMode.Disabled)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					return;
				}
			}
			else if (global::Utility.Utility.IsTrialVersion && NonPaymentTillDAL.GetAll(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.POSCode, 0L).Rows.Count >= 50 && Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.gObjUserInfo.POSType, "Terminal", TextCompare: false) == 0)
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
				btnLastInv.Enabled = false;
				btnPrint.Enabled = true;
				if (mobjControlList["btnPrint"] == null)
				{
					btnPrint.Enabled = false;
				}
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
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
				btnPrint.Enabled = false;
				btnLastInv.Enabled = true;
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBar1.btnPrint.Enabled = false;
				}
				else
				{
					UiCtrlGridBar1.btnPrint.Enabled = true;
				}
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBar1.btnExport.Enabled = false;
					UiCtrlGridBar1.btnCSV.Enabled = false;
				}
				else
				{
					UiCtrlGridBar1.btnExport.Enabled = true;
					UiCtrlGridBar1.btnCSV.Enabled = true;
				}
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
				btnPrint.Enabled = true;
				if (mobjControlList["btnPrint"] == null)
				{
					btnPrint.Enabled = false;
				}
				btnLastInv.Enabled = true;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			if (mobjControlList["btnExport"] == null)
			{
			}
			if (mobjControlList["btnPrint"] == null)
			{
				btnPrint.Enabled = false;
			}
			if (mobjControlList["btnSearchInvoice"] == null)
			{
				btnSearchInvoice.Enabled = false;
			}
			else
			{
				btnSearchInvoice.Enabled = true;
			}
			if (mobjControlList["btnDeleteLoaded"] == null)
			{
				btnDeleteLoaded.Enabled = false;
			}
			else
			{
				btnDeleteLoaded.Enabled = true;
			}
			if (mobjControlList["txtNoofCopies"] == null)
			{
				txtNoofCopies.Enabled = false;
			}
			else
			{
				txtNoofCopies.Enabled = true;
			}
			if (ModUtlVariables.gblnIsTrainingMode)
			{
				chkPrintInvoice.Checked = false;
				chkPrintInvoice.Enabled = false;
				btnPrint.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) && grdSaleReturn.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneItem"));
				txtProductCode.Focus();
				return false;
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SalesPersonRequire").ToString(), "True", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "For Holding", TextCompare: false) != 0) ? true : false) && txtEmployeeCode.txtEmployeeCode.Text.Trim().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRSPersonRequire"));
				txtEmployeeCode.Focus();
				return false;
			}
			FillModel();
			if (mobjModel.ListOfSaleItems.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneItem"));
				txtProductCode.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0)
			{
				return new NonPaymentTillDAL().IsValidateForUpdate(mobjModel);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				return new NonPaymentTillDAL().IsValidateForDelete(mobjModel);
			}
			new NonPaymentTillDAL().IsValidateForSave(mobjModel);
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

	public void FillModel(string Condition = "")
	{
		try
		{
			grdSaleReturn.UpdateData();
			mobjModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjModel;
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			saleAndReturn.SaleID = mintPkId;
			saleAndReturn.POSInvoiceNo = txtPOSInvoiceNo.Text;
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleDateTime = Conversions.ToDate(Conversions.ToString(dtSaleDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			saleAndReturn.Customer.MemberID = 0;
			saleAndReturn.Customer.MemberName = "";
			saleAndReturn.GrossTotal = Conversions.ToDouble(txtNetTotal.Text.Replace(",", ""));
			saleAndReturn.CustomerDiscount = 0.0;
			saleAndReturn.MarketingDiscount = 0.0;
			saleAndReturn.AdjustmentAmount = 0.0;
			saleAndReturn.VATAmount = 0.0;
			saleAndReturn.CreditCard.CreditCardID = 0;
			saleAndReturn.NetTotal = Conversions.ToDouble(txtNetTotal.Text.Replace(",", ""));
			saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			saleAndReturn.HoldingSaleID = mintPkHoldingId;
			saleAndReturn.AllowCutPieceDiscount = chkCPDiscount.Checked;
			saleAndReturn.Employee.ShopEmployeeID = txtEmployeeCode.EmployeeID;
			saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
			saleAndReturn.CreditCardAmount = 0.0;
			saleAndReturn.BalanceAmount = 0.0;
			saleAndReturn.CashAmount = 0.0;
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				saleAndReturn.ExchangeRate = ModUtlVariables.ExchangeRate;
			}
			saleAndReturn.Comments = txtComments.Text;
			saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
			saleAndReturn.ActivityLog.ScreenTitle = "Sales and Return";
			saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.ActivityLog.Source = "Offline Till";
			saleAndReturn.CustomerShopID = 0;
			saleAndReturn.NoOfCopies = checked((int)Math.Round(Conversion.Val(txtNoofCopies.Text.Trim())));
			DataTable dataTable = (DataTable)grdSaleReturn.DataSource;
			dataTable.AcceptChanges();
			double num = default(double);
			double qty = default(double);
			foreach (DataRow row in dataTable.Rows)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[10].ToString(), "Single", TextCompare: false) == 0) | (Conversion.Val(RuntimeHelpers.GetObjectValue(row[11])) == 0.0))
				{
					num = Conversions.ToDouble(row[12]);
					qty = Math.Round(Conversion.Val(row[14].ToString().Replace(",", "")), global::Utility.Utility.gintQtyRound);
				}
				else
				{
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(row[11])) != 0.0)
					{
						num = Math.Round(Conversion.Val(Conversions.ToDouble(row[12].ToString().Replace(",", "")) / Conversions.ToDouble(row[11].ToString().Replace(",", ""))), global::Utility.Utility.gintAmountRound);
					}
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(row[11])) != 0.0)
					{
						qty = Math.Round(Conversion.Val(Conversions.ToDouble(row[14].ToString().Replace(",", "")) * Conversions.ToDouble(row[11].ToString().Replace(",", ""))), global::Utility.Utility.gintQtyRound);
					}
				}
				double unitPrice;
				object[] array3;
				DataRow dataRow2;
				EnumGridSaleItems columnIndex;
				object[] array;
				bool[] array4;
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT")))
				{
					unitPrice = num;
				}
				else
				{
					object left = num;
					Type typeFromHandle = typeof(Math);
					array = new object[2];
					object[] array2 = array;
					dataRow2 = row;
					DataRow dataRow3 = dataRow2;
					columnIndex = EnumGridSaleItems.VAT;
					array2[0] = RuntimeHelpers.GetObjectValue(dataRow3[(int)columnIndex]);
					array[1] = global::Utility.Utility.gintAmountRound;
					array3 = array;
					object[] arguments = array3;
					array4 = new bool[2] { true, true };
					object right = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
					if (array4[0])
					{
						dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					if (array4[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
					}
					unitPrice = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(left, right));
				}
				SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(checked((int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", row[1])))), Conversions.ToInteger(row[6]), qty, unitPrice);
				double num2 = 0.0;
				SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
				num2 = 0.0;
				SaleAndReturnItems saleAndReturnItems3 = saleAndReturnItems2;
				Type typeFromHandle2 = typeof(Math);
				array3 = new object[2];
				object[] array5 = array3;
				dataRow2 = row;
				DataRow dataRow4 = dataRow2;
				columnIndex = EnumGridSaleItems.UnitDiscount;
				array5[0] = RuntimeHelpers.GetObjectValue(dataRow4[(int)columnIndex]);
				array3[1] = global::Utility.Utility.gintAmountRound;
				array = array3;
				object[] arguments2 = array;
				array4 = new bool[2] { true, true };
				object value = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
				if (array4[0])
				{
					dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array[0]);
				}
				if (array4[1])
				{
					global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
				}
				saleAndReturnItems3.ProductUnitDiscount = Conversions.ToDouble(value);
				SaleAndReturnItems saleAndReturnItems4 = saleAndReturnItems2;
				Type typeFromHandle3 = typeof(Math);
				array3 = new object[2];
				object[] array6 = array3;
				dataRow2 = row;
				DataRow dataRow5 = dataRow2;
				columnIndex = EnumGridSaleItems.VAT;
				array6[0] = RuntimeHelpers.GetObjectValue(dataRow5[(int)columnIndex]);
				array3[1] = global::Utility.Utility.gintAmountRound;
				array = array3;
				object[] arguments3 = array;
				array4 = new bool[2] { true, true };
				object value2 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array4);
				if (array4[0])
				{
					dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array[0]);
				}
				if (array4[1])
				{
					global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
				}
				saleAndReturnItems4.VATValue = Conversions.ToDouble(value2);
				saleAndReturnItems2.ProductDiscountID = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", row[2]));
				saleAndReturnItems2.ProductBatchNo = row[9].ToString();
				saleAndReturnItems2.CustomerDiscountPerUnit = 0.0;
				saleAndReturnItems2.MarketingDiscountOnProduct = 0.0;
				saleAndReturnItems2.AdjustmentOnProduct = 0.0;
				saleAndReturnItems2.PackSize = Conversion.Val(row[11].ToString());
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[10].ToString(), "Single", TextCompare: false) == 0) | (Conversion.Val(RuntimeHelpers.GetObjectValue(row[11])) == 0.0))
				{
					saleAndReturnItems2.Con_Factor = 0.0;
				}
				else
				{
					saleAndReturnItems2.Con_Factor = Conversions.ToDouble(row[11].ToString());
					saleAndReturnItems2.ProductUnitDiscount = Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row[15], row[11])), global::Utility.Utility.gintAmountRound);
				}
				checked
				{
					saleAndReturnItems2.VendorId = (int)Math.Round(Conversion.Val(row[33].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ItemWiseSalesPersonOnSales").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						saleAndReturnItems2.Employee.ShopEmployeeID = (int)Math.Round(Conversion.Val(row[3].ToString()));
					}
					else
					{
						saleAndReturnItems2.Employee.ShopEmployeeID = txtEmployeeCode.EmployeeID;
					}
					saleAndReturnItems2 = null;
					if (saleAndReturnItems.Qty != 0.0)
					{
						saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
					}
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSaveConfirmMessage").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						string strMsgIfPhyAuditExists = "";
						if (new NonPaymentTillDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists))
						{
							try
							{
								if (chkPrintInvoice.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSQLServer2005Reporting"), "True", TextCompare: false) == 0)
								{
									bool flag = false;
									if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))))
									{
										flag = true;
									}
									ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
									reportViewerFor.InvoiceId = mobjModel.SaleID;
									reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
									reportViewerFor.InvoiceType = "NPBill";
									reportViewerFor.Copies = checked((int)Math.Round(Conversion.Val(txtNoofCopies.Text.ToString())));
									if (!flag)
									{
										reportViewerFor.Print = true;
									}
									reportViewerFor.ShowDialog();
									reportViewerFor.InvoiceType = "";
									reportViewerFor.HideDetail = false;
									reportViewerFor.Dispose();
								}
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
								ex2 = null;
								ProjectData.ClearProjectError();
							}
							mobjDTSales = null;
							GridEX1.DataSource = mobjDTSales;
							GridEX1.Refresh();
							GetAllRecords("For Holding");
							if (strMsgIfPhyAuditExists.Trim().Length > 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(strMsgIfPhyAuditExists);
							}
							ReSetControls();
							result = true;
							return result;
						}
						if (strMsgIfPhyAuditExists.Trim().Length > 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(strMsgIfPhyAuditExists);
						}
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					}
				}
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) != 0)
			{
				txtProductCode.Focus();
				throw ex4;
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			txtProductCode.Focus();
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndUpdateValidation"))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						string strMsgIfPhyAuditExists = "";
						if (new NonPaymentTillDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Update, ref strMsgIfPhyAuditExists))
						{
							mobjDTSales = null;
							GridEX1.DataSource = mobjDTSales;
							GridEX1.Refresh();
							if (strMsgIfPhyAuditExists.Trim().Length > 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(strMsgIfPhyAuditExists);
							}
							ReSetControls();
							result = true;
							return result;
						}
						if (strMsgIfPhyAuditExists.Trim().Length > 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(strMsgIfPhyAuditExists);
						}
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					}
				}
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) != 0)
			{
				txtProductCode.Focus();
				throw ex2;
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			txtProductCode.Focus();
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					}
					if (dialogResult == DialogResult.Yes)
					{
						string strMsgIfPhyAuditExists = "";
						if (new NonPaymentTillDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Delete, ref strMsgIfPhyAuditExists))
						{
							mobjDTSales = null;
							GridEX1.DataSource = mobjDTSales;
							GridEX1.Refresh();
							if (strMsgIfPhyAuditExists.Trim().Length > 0)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(strMsgIfPhyAuditExists);
							}
							ReSetControls();
							result = true;
							return result;
						}
						if (strMsgIfPhyAuditExists.Trim().Length > 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(strMsgIfPhyAuditExists);
						}
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					}
				}
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) != 0)
			{
				txtProductCode.Focus();
				throw ex2;
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			txtProductCode.Focus();
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private double GetNetTotalValue()
	{
		grdSaleReturn.UpdateData();
		double value = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		if (grdSaleReturn.RowCount > 0)
		{
			num = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[14], AggregateFunction.Sum))), global::Utility.Utility.gintQtyRound);
			num2 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[16], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
			value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetTotal(grdSaleReturn.RootTable.Columns[17], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
			grdSaleReturn.GetTotalRow().Cells[14].Text = Strings.Format(Math.Round(num, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			grdSaleReturn.GetTotalRow().Cells[16].Text = Strings.Format(Math.Round(num2, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			grdSaleReturn.GetTotalRow().Cells[17].Text = Strings.Format(Math.Round(value, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		}
		txtNetTotal.Text = Strings.Format(Math.Round(value, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
		double result = default(double);
		return result;
	}

	private void ShowSalesMasterInfo(ref DataRow objSaleInfoRow, string Condition = "")
	{
		try
		{
			if (!Information.IsNothing(objSaleInfoRow))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
				{
					txtPOSInvoiceNo.Text = Conversions.ToString(objSaleInfoRow["Invoice #"]);
				}
				mintPkId = Conversions.ToInteger(objSaleInfoRow["Invoice #"]);
				dtSaleDate.Text = Conversions.ToString(Conversions.ToDate(objSaleInfoRow["Sale Date"]).Date);
				dtSaleTime.Text = Strings.Format(Conversions.ToDate(objSaleInfoRow["Sale Date"]), "hh:mm:ss tt");
				txtEmployeeCode.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Code"]));
				txtEmployeeName.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Name"]));
				txtEmployeeCode.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Code"]));
				txtEmployeeName.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Name"]));
				txtEmployeeCode.EmployeeID = checked((int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", objSaleInfoRow["Sale Person ID"]))));
				txtEmployeeCode.EmployeeName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", objSaleInfoRow["Sale Person Name"]));
				txtNetTotal.Text = Strings.Format(Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", objSaleInfoRow["Net Total"])), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtComments.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", objSaleInfoRow["Comments"]));
				chkCPDiscount.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString("" + objSaleInfoRow["Invoice Type"].ToString(), "", TextCompare: false) == 0, false, RuntimeHelpers.GetObjectValue(objSaleInfoRow["Invoice Type"])));
				GetSaleItems(Condition);
			}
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
		try
		{
			grdSaleReturn.DataSource = null;
			grdSaleReturn.RetrieveStructure();
			if (mintPkId == 0)
			{
				mobjDTSaleItems = null;
				mobjDTSaleItems = new DataTable();
				mobjDTSaleItems.Columns.Add("Sr#", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Sale Line Item ID", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Discount ID", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("SalesPersonId", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("SalesPersonCode", Type.GetType("System.String"), "");
				mobjDTSaleItems.Columns.Add("SalesPersonName", Type.GetType("System.String"), "");
				mobjDTSaleItems.Columns.Add("Product Item ID", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Product Code", Type.GetType("System.String"), "");
				mobjDTSaleItems.Columns.Add("Product Name", Type.GetType("System.String"), "");
				mobjDTSaleItems.Columns.Add("Batch No", Type.GetType("System.String"), "");
				mobjDTSaleItems.Columns.Add("Unit", Type.GetType("System.String"), "");
				mobjDTSaleItems.Columns.Add("Con_Factor", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Rate", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("VAT", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Qty", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Unit Discount", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Discount", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Total", Type.GetType("System.Double"), "");
				mobjDTSaleItems.Columns.Add("Delete", Type.GetType("System.String"), "");
				mobjDTSaleItems.Columns.Add("AvgCost", typeof(double), "");
				mobjDTSaleItems.Columns.Add("Line Item", typeof(double), "");
				mobjDTSaleItems.Columns.Add("Customer Disc", typeof(double), "");
				mobjDTSaleItems.Columns.Add("Addtional_Vat_Percent", typeof(double));
				mobjDTSaleItems.Columns.Add("IsLoyaltyClubItem", typeof(bool));
				mobjDTSaleItems.Columns.Add("IsOneLoadItem", typeof(bool));
				mobjDTSaleItems.Columns.Add("VatFactor", typeof(double));
				mobjDTSaleItems.Columns.Add("PriceIncludeVat", typeof(bool));
				mobjDTSaleItems.Columns.Add("DiscountFromTagPrice", typeof(bool));
				mobjDTSaleItems.Columns.Add("VatOnRetailPrice", typeof(double));
				mobjDTSaleItems.Columns.Add("PriceForDiscount", typeof(double));
				mobjDTSaleItems.Columns.Add("PriceAfterDiscount", typeof(double));
				mobjDTSaleItems.Columns.Add("VatChargedPerUnit", typeof(double));
				mobjDTSaleItems.Columns.Add("PrintStatus", typeof(bool));
				mobjDTSaleItems.Columns.Add("VendorId", typeof(double));
				mobjDTSaleItems.Columns.Add("GrossTotal", typeof(double));
				mobjDTSaleItems.Columns.Add("VatValue", typeof(double), "iif([Unit] ='Pack',iif([Con_Factor] > 0 ,[VAT]*[QTY]*[Con_Factor],[VAT]*[QTY]),[VAT]*[QTY])");
				grdSaleReturn.DataSource = mobjDTSaleItems;
				grdSaleReturn.RetrieveStructure();
			}
			else if (mintPkId > 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
				{
					mobjDTSaleItems = NonPaymentTillDAL.GetSaleItems(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, mintPkId);
					mobjDTSaleItemsCopy = mobjDTSaleItems.Copy();
				}
				mobjDTSaleItems.Columns.Add("GrossTotal", typeof(double));
				mobjDTSaleItems.Columns.Add("VatValue", typeof(double), "iif([Unit] ='Pack',iif([Con_Factor] > 0 ,[VAT]*[QTY]*[Con_Factor],[VAT]*[QTY]),[VAT]*[QTY])");
				grdSaleReturn.ClearStructure();
				grdSaleReturn.DataSource = mobjDTSaleItems;
				grdSaleReturn.RetrieveStructure();
				grdSaleReturn.MoveLast();
				lnkLoader.Visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lnkLoader.Tag.ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				lnkSaveGridStructure.Visible = true;
				btnTouchScreen.Visible = true;
			}
			ApplyGridSettings();
			GetNetTotalValue();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool checkStock(int skuId, double QtyToAdd, EnumNegativeInventoryStatus InventoryStatus, int LineItemID)
	{
		try
		{
			if (QtyToAdd < 0.0)
			{
				return true;
			}
			int num = 0;
			if (dtLineItemNegativeInventoryStatus.Rows.Count > 0)
			{
				DataView dataView = new DataView();
				dataView = global::Utility.Utility.GetFilterDataFromDataTable(dtLineItemNegativeInventoryStatus, "lineitem_id = " + Conversions.ToString(LineItemID));
				if (dataView.ToTable().Rows.Count > 0)
				{
					num = checked((int)Math.Round(Conversion.Val(dataView.ToTable().Rows[0]["config_value"].ToString())));
				}
			}
			switch (num)
			{
			case 2:
				return true;
			case 3:
				InventoryStatus = EnumNegativeInventoryStatus.Block;
				break;
			case 4:
				InventoryStatus = EnumNegativeInventoryStatus.Warning;
				break;
			}
			if (InventoryStatus == EnumNegativeInventoryStatus.Allow)
			{
				return true;
			}
			double num2 = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, skuId);
			double num3 = 0.0;
			GridEXRow[] rows = grdSaleReturn.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells[6].Value, skuId, TextCompare: false))
				{
					num3 = ((!Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreater(gridEXRow.Cells[11].Value, 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[10].Text, "Pack", TextCompare: false) == 0))) ? (num3 + Conversions.ToDouble(gridEXRow.Cells[14].Text)) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridEXRow.Cells[14].Text, gridEXRow.Cells[11].Value))));
				}
			}
			if ((mobjDTSaleItemsCopy != null && mobjDTSaleItemsCopy.Rows.Count > 0) ? true : false)
			{
				foreach (DataRow row in mobjDTSaleItemsCopy.Rows)
				{
					if (Conversions.ToDouble(row[6].ToString()) == (double)skuId)
					{
						num2 = ((!Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Conversion.Val(row[11].ToString()) > 0.0, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row[10], "Pack", TextCompare: false)))) ? (num2 + Conversion.Val(row[14].ToString())) : (num2 + Conversion.Val(row[14].ToString()) * Conversion.Val(row[11].ToString())));
					}
				}
			}
			if (num2 < num3 + QtyToAdd)
			{
				switch (InventoryStatus)
				{
				case EnumNegativeInventoryStatus.Block:
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockNegitiveInventorySale"));
					return false;
				case EnumNegativeInventoryStatus.Warning:
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRequiredQtyNotAvailable") + Conversions.ToString(num2 - Conversion.Val(num3 + QtyToAdd)));
					break;
				}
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

	private void frmSaleAndReturn_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.Enabled = false;
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate.Enabled = false;
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					btnDelete.Enabled = false;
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
					btnSave_Click(btnNew, e);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					EventArgs e2 = new EventArgs();
					btnSave_Click(btnExit, e2);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.L))
			{
				if (btnLastInv.Enabled)
				{
					EventArgs e3 = new EventArgs();
					btnLastInv_Click(btnLastInv, e3);
				}
			}
			else if (e.KeyCode == Keys.F9)
			{
				grdSaleReturn.Focus();
				grdSaleReturn.Col = 14;
				grdSaleReturn.MoveLast();
			}
			else if (e.KeyCode == Keys.F1)
			{
				txtProductCode.Focus();
				txtProductCode.txtProductCode.SelectAll();
			}
			else if (e.Control & (e.KeyCode == Keys.H))
			{
				if (grdSaleReturn.RecordCount > 0)
				{
					grdDtlRecords_RowDoubleClick(grdSaleReturn, null);
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.P)) && btnPrint.Enabled)
			{
				EventArgs e4 = new EventArgs();
				btnSave_Click(btnPrint, e4);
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

	private void frmSaleAndReturn_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSaleAndReturn_Resize(object sender, EventArgs e)
	{
	}

	private void frmSaleAndReturn_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name.ToString());
				SetButtonImages();
				SetConfigurationBaseSetting();
				FillCombos();
				TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
				dtTouchGroup = touchScreenDAL.GetTuchGroups();
				dtTouchProducts = touchScreenDAL.GetDetailByGroups();
				FlowLayoutPanel flowLayoutPanel = FlowLayoutPanel2;
				int num = FlowLayoutPanel2.Controls.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (FlowLayoutPanel2.Controls[num2] is Button)
					{
						if (TouchType == 10)
						{
							flowLayoutPanel.Controls[num2].Width = 124;
						}
						flowLayoutPanel.Controls[num2].Enabled = false;
						flowLayoutPanel.Controls[num2].Text = string.Empty;
						flowLayoutPanel.Controls[num2].BackColor = Color.FromArgb(255, 153, 51);
					}
					num2++;
				}
				flowLayoutPanel = null;
				Button38.Enabled = false;
				Button27.Enabled = false;
				Button1.BackColor = Color.FromArgb(95, 141, 211);
				Button12.BackColor = Color.FromArgb(95, 141, 211);
				Button38.BackColor = Color.FromArgb(95, 141, 211);
				Button27.BackColor = Color.FromArgb(95, 141, 211);
				LoadGroups();
				if (Button2.Enabled)
				{
					GroupButtons_Click(Button2, new EventArgs());
				}
				GetAllRecords("For Holding");
				UiCtrlGridBar1.MyGrid = GridEX1;
				btnSave_Click(btnNew, null);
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
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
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
				btnSave.Enabled = false;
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabSaleAndReturn.SelectedTab.Name, TabPgSaleAndReturn.Name, TextCompare: false) == 0)
				{
					Close();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabSaleAndReturn.SelectedTab.Name, TabPgSearch.Name, TextCompare: false) == 0)
				{
					TabSaleAndReturn.TabPages.Remove(TabPgSearch);
					TabSaleAndReturn.TabPages.Add(TabPgSaleAndReturn);
					TabSaleAndReturn.SelectTab(TabPgSaleAndReturn.Name);
					lnkLoader.Visible = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lnkLoader.Tag.ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
					lnkSaveGridStructure.Visible = true;
					btnTouchScreen.Visible = true;
					btnSave_Click(btnNew, e);
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrint.Name, TextCompare: false) != 0)
				{
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabSaleAndReturn.SelectedTab.Name, TabPgSearch.Name, TextCompare: false) == 0)
				{
					if (GridEX1.RowCount <= 0)
					{
						return;
					}
				}
				else if (!(Conversion.Val(txtPOSInvoiceNo.Text) > 0.0))
				{
					return;
				}
				Cursor = Cursors.WaitCursor;
				bool blnCanExport = Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnExport"] == null, false, true));
				bool flag = Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnPrint"] == null, false, true));
				string left = "";
				InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
				DataTable dataTable = invoicePageSettingsDal.GetAll(Environment.MachineName.ToString()).Copy();
				if (dataTable.Rows.Count > 0)
				{
					left = dataTable.Rows[0]["InvoiceType"].ToString();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "SS Invoice", TextCompare: false) == 0)
				{
					NonPaymentTillDAL nonPaymentTillDAL = new NonPaymentTillDAL();
					nonPaymentTillDAL.GenerateSSInvoice(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, mintPkId, Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnPrint"] == null, false, true)), Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnExport"] == null, false, true)));
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
					return;
				}
				SaleAndReturn saleAndReturn = new SaleAndReturn();
				saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabSaleAndReturn.SelectedTab.Name, TabPgSearch.Name, TextCompare: false) == 0)
				{
					saleAndReturn.SaleID = Conversions.ToInteger(GridEX1.GetRow().Cells[0].Value);
				}
				else
				{
					saleAndReturn.SaleID = Conversions.ToInteger(txtPOSInvoiceNo.Text);
				}
				bool flag2 = false;
				flag2 = (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))) ? true : false);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSQLServer2005Reporting"), "True", TextCompare: false) == 0)
				{
					ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabSaleAndReturn.SelectedTab.Name, TabPgSearch.Name, TextCompare: false) == 0)
					{
						reportViewerFor.InvoiceId = Conversions.ToInteger(GridEX1.GetRow().Cells[0].Value);
					}
					else
					{
						reportViewerFor.InvoiceId = Conversions.ToInteger(txtPOSInvoiceNo.Text);
					}
					reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					reportViewerFor.InvoiceType = "NPBill";
					if (!flag2)
					{
						reportViewerFor.Print = true;
					}
					reportViewerFor.ShowDialog();
					reportViewerFor.InvoiceType = "";
					reportViewerFor.Dispose();
				}
				else if (flag2)
				{
					NonPaymentTillDAL.proPrintInvoiceNew(saleAndReturn, flag, blnCanExport, chkPrintInvoice.Checked);
					rptViewer rptViewer3 = new rptViewer();
					rptViewer3.Text = Text;
					rptViewer3.Show();
				}
				else if (flag)
				{
					BackgroundWorker1.RunWorkerAsync();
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
			Cursor = Cursors.Default;
		}
	}

	private void txtProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			double value = 0.0;
			double num = 0.0;
			if ((txtProductCode.WhichKeyPressed == txtProductCode.SKUShopWiseHelpKeyWithQty) | (txtProductCode.WhichKeyPressed == txtProductCode.SKUHelpKeyWithPackQty) | (txtProductCode.ScanningMode == uiCtrlProductCode.BarCodeStyles.WeightBarCode))
			{
				num = Math.Round(txtProductCode.Qty, global::Utility.Utility.gintQtyRound);
			}
			else
			{
				Type typeFromHandle = typeof(Math);
				object[] array = new object[2]
				{
					RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversion.Val(txtProductQty.Text.Trim()) == 0.0, 1, Conversion.Val(txtProductQty.Text.Trim()))),
					global::Utility.Utility.gintQtyRound
				};
				object[] arguments = array;
				bool[] array2 = new bool[2] { false, true };
				object value2 = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
				if (array2[1])
				{
					global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
				}
				num = Conversions.ToDouble(value2);
			}
			if (btnReturn.BackColor == Color.Red)
			{
				if (num > 0.0)
				{
					num = Math.Round(num * -1.0, global::Utility.Utility.gintQtyRound);
				}
				txtProductQty.Text = Conversions.ToString(-1);
			}
			else
			{
				txtProductQty.Text = Conversions.ToString(1);
			}
			if (!(btnReturn.BackColor == Color.Red) && !checkStock(txtProductCode.ProductItemID, num, NegativeInventoryCheck, txtProductCode.LineItemID))
			{
				return;
			}
			if ((Distinct_items_in_Sales && txtProductCode.ScanningMode == uiCtrlProductCode.BarCodeStyles.StandardBarCode) ? true : false)
			{
				DataTable objDataTable = (DataTable)grdSaleReturn.DataSource;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product Item ID] = " + Conversions.ToString(txtProductCode.ProductItemID));
				if ((filterDataFromDataTable.Count > 0) & !txtProductCode.IsUserDefine)
				{
					filterDataFromDataTable[0]["Qty"] = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Qty"])) + Conversion.Val(num), global::Utility.Utility.gintQtyRound);
					filterDataFromDataTable.Table.AcceptChanges();
					grdSaleReturn.Refetch();
					grdSaleReturn.MoveLast();
					goto IL_0add;
				}
			}
			DataRow dataRow = mobjDTSaleItems.NewRow();
			dataRow["SalesPersonId"] = txtEmployeeCode.EmployeeID;
			dataRow["SalesPersonCode"] = txtEmployeeCode.txtEmployeeCode.Text;
			dataRow["SalesPersonName"] = txtEmployeeCode.EmployeeName;
			dataRow["VendorId"] = 0;
			dataRow["Product Code"] = txtProductCode.ProductCode;
			dataRow["Sale Line Item ID"] = 0;
			dataRow["Line Item"] = txtProductCode.LineItemID;
			dataRow["Product Item ID"] = txtProductCode.ProductItemID;
			dataRow["Product Code"] = txtProductCode.ProductCode;
			dataRow["Product Name"] = txtProductCode.ProductName;
			dataRow["Batch No"] = "";
			dataRow["Qty"] = num;
			dataRow["VAT"] = Math.Round(txtProductCode.VatValue, global::Utility.Utility.gintAmountRound);
			dataRow["AvgCost"] = Math.Round(txtProductCode.CostPrice, global::Utility.Utility.gintAmountRound);
			if (txtProductCode.IsUserDefine)
			{
				frmUserPrice frmUserPrice2 = new frmUserPrice();
				frmUserPrice2.ShowInTaskbar = false;
				frmUserPrice2.BackColor = BackColor;
				frmUserPrice2.ShowDialog();
				if (!checkStock(txtProductCode.ProductItemID, frmUserPrice2.Qty, NegativeInventoryCheck, txtProductCode.LineItemID))
				{
					frmUserPrice2 = null;
					return;
				}
				dataRow["Rate"] = Math.Round(frmUserPrice2.SalePrice, global::Utility.Utility.gintAmountRound);
				Type typeFromHandle2 = typeof(Math);
				object[] array3 = new object[2]
				{
					RuntimeHelpers.GetObjectValue(Interaction.IIf(Conversion.Val(frmUserPrice2.Qty) == 0.0, num, RuntimeHelpers.GetObjectValue(Interaction.IIf(btnReturn.BackColor == Color.Red, Conversion.Val(frmUserPrice2.Qty) * -1.0, Conversion.Val(frmUserPrice2.Qty))))),
					global::Utility.Utility.gintQtyRound
				};
				object[] arguments2 = array3;
				bool[] array2 = new bool[2] { false, true };
				object obj = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
				if (array2[1])
				{
					global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
				}
				dataRow["Qty"] = RuntimeHelpers.GetObjectValue(obj);
				frmUserPrice2 = null;
			}
			else
			{
				dataRow["Rate"] = Math.Round(txtProductCode.Price, global::Utility.Utility.gintAmountRound);
				if (RetailPriceMethodology == 2)
				{
					double num2 = Math.Round(SaleAndReturnDAL.GetSKURate(Conversions.ToInteger(dataRow["Product Item ID"]), Conversions.ToDate(Strings.Format(dtSaleDate.Value.Date, "dd/MMM/yyyy") + " " + Strings.Format(dtSaleTime.Value, "hh:m tt")), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), global::Utility.Utility.gintAmountRound);
					if (num2 != 0.0)
					{
						dataRow["Rate"] = Math.Round(num2, global::Utility.Utility.gintAmountRound);
					}
				}
				else if (DateTime.Compare(dtSaleDate.Value.Date, ServerDate.Date) != 0)
				{
					dataRow["Rate"] = Math.Round(SaleAndReturnDAL.GetSKURate(Conversions.ToInteger(dataRow["Product Item ID"]), Conversions.ToDate(Strings.Format(dtSaleDate.Value.Date, "dd/MMM/yyyy") + " " + Strings.Format(dtSaleTime.Value, "hh:m tt"))), global::Utility.Utility.gintAmountRound);
				}
				else
				{
					dataRow["Rate"] = Math.Round(txtProductCode.Price, global::Utility.Utility.gintAmountRound);
				}
			}
			double num3 = num;
			if (Conversion.Val(DefaultSalesUnit.ToString()) == 0.0)
			{
				dataRow["Con_Factor"] = 0;
			}
			else
			{
				dataRow["Con_Factor"] = SaleAndReturnDAL.GetConFactor(txtProductCode.ProductItemID);
				dataRow["Unit"] = "Single";
				if ((Conversion.Val(DefaultSalesUnit.ToString()) == 2.0 && Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[11])) != 0.0) ? true : false)
				{
					dataRow["Unit"] = "Pack";
					Type typeFromHandle3 = typeof(Math);
					object[] array3 = new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow["Rate"], dataRow["Con_Factor"]),
						global::Utility.Utility.gintAmountRound
					};
					object[] arguments3 = array3;
					bool[] array2 = new bool[2] { false, true };
					object obj2 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array2);
					if (array2[1])
					{
						global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
					}
					dataRow["Rate"] = RuntimeHelpers.GetObjectValue(obj2);
					num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num3, dataRow["Con_Factor"]));
				}
			}
			if (DiscountExist)
			{
				int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				int productItemID = Conversions.ToInteger(dataRow["Product Item ID"]);
				DateTime saleDateTime = Conversions.ToDate(Strings.Format(dtSaleDate.Value.Date, "dd/MMM/yyyy") + " " + Strings.Format(dtSaleTime.Value, "hh:m tt"));
				double dblItemPrice = Conversions.ToDouble(dataRow["Rate"]);
				double dblQty = num3;
				bool applyCutPieceDiscount = chkCPDiscount.Checked;
				int QtyofX = 0;
				bool IsBuyXGetYFreeDisc = false;
				int DiscountType = 0;
				int _DiscountID = default(int);
				dataRow["Unit Discount"] = Math.Round(SaleAndReturnDAL.GetSKUDiscountValue(shopID, productItemID, saleDateTime, dblItemPrice, dblQty, ref _DiscountID, applyCutPieceDiscount, IsLoyalityClub: false, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, 0.0, ref DiscountType), global::Utility.Utility.gintAmountRound);
				dataRow["Discount Id"] = _DiscountID;
			}
			else
			{
				dataRow["Unit Discount"] = 0;
			}
			value = 0.0;
			mobjDTSaleItems.Rows.Add(dataRow);
			grdSaleReturn.DataSource = mobjDTSaleItems;
			grdSaleReturn.Refetch();
			grdSaleReturn.MoveLast();
			goto IL_0add;
			IL_0add:
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCustomerDisplay"), true.ToString(), TextCompare: false) == 0)
				{
					string text = "";
					string text2 = "";
					text = "  " + Math.Round(value, 0);
					text2 = checked((txtProductCode.ProductName.Length + text.Length >= 20) ? txtProductCode.ProductName.ToString().Substring(0, 20 - text.Length) : (txtProductCode.ProductName.ToString() + new string(' ', 20 - (txtProductCode.ProductName.Length + text.Length))));
					text = text2 + text;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			txtProductQty.Text = "1";
			if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty")) == 1.0)
			{
				txtProductQty.Focus();
				txtProductQty.SelectionStart = 0;
				txtProductQty.SelectionLength = txtProductQty.Text.Length;
				txtProductQty.SelectAll();
			}
			else if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty")) == 2.0)
			{
				txtProductCode.Focus();
				txtProductCode.txtProductCode.SelectionStart = 0;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void grdSaleReturn_AddingRecord(object sender, CancelEventArgs e)
	{
	}

	private void grdSaleReturn_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index != 9)
			{
				UpdateItemCalculations(grdSaleReturn.GetRow(), e.Column.Index, Conversions.ToBoolean(Interaction.IIf(e.Column.Index == 15, true, false)));
			}
			GetNetTotalValue();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		checked
		{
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
				if (!Information.IsNothing(button))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
					{
						mIntMoveOnRow = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
					{
						if (mIntMoveOnRow <= 0)
						{
							return;
						}
						mIntMoveOnRow--;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
					{
						if ((mIntMoveOnRow < 0 || mIntMoveOnRow >= mobjDTSales.Rows.Count - 1) && 0 == 0)
						{
							return;
						}
						mIntMoveOnRow++;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
					{
						mIntMoveOnRow = mobjDTSales.Rows.Count - 1;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TabSaleAndReturn.SelectedTab.Name, TabPgSearch.Name, TextCompare: false) == 0)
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
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
	}

	private void grdSaleReturn_FormattingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				txtNetTotal.Text = Strings.Format(Math.Round(Conversion.Val(e.Row.Cells[17].Text.Replace(",", "")), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[17].Text = Strings.Format(Conversion.Val(e.Row.Cells[17].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[14].Text = Strings.Format(Conversion.Val(e.Row.Cells[14].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				e.Row.Cells[16].Text = Strings.Format(Conversion.Val(e.Row.Cells[16].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else
			{
				if (e.Row.RowType != RowType.Record)
				{
					return;
				}
				e.Row.Cells[17].Text = Strings.Format(Conversion.Val(e.Row.Cells[17].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[0].Text = Conversions.ToString(checked(e.Row.RowIndex + 1));
				try
				{
					if (dvForDeleteButon.Count > 0)
					{
						e.Row.Cells[18].Text = dvForDeleteButon[0][global::Utility.Utility.gstrSystemLanguage].ToString();
					}
					else
					{
						e.Row.Cells[18].Text = "Delete";
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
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

	private void txtEmployeeCode_GetEmployee(uiCtrlEmployeeCode sender)
	{
		try
		{
			if (txtEmployeeCode.EmployeeID > 0)
			{
				txtEmployeeName.Text = txtEmployeeCode.EmployeeName;
			}
			else
			{
				txtEmployeeName.Text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductQty_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			txtProductQty.Text = Strings.Format(Math.Round(Conversion.Val(txtProductQty.Text.Replace(",", "")), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "########0." + new string('0', global::Utility.Utility.gintQtyRound))));
			if (!Versioned.IsNumeric(txtProductQty.Text))
			{
				e.Cancel = true;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyNumericValidation"));
				txtProductQty.Text = Conversions.ToString(1);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			ProjectData.ClearProjectError();
		}
	}

	private void picTitle_Paint(object sender, PaintEventArgs e)
	{
		try
		{
			Font font = new Font("Arial", 25f, FontStyle.Bold);
			e.Graphics.DrawString(global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), font, Brushes.Blue, 10f, 10f);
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
			if (DateTime.Compare(dtpSearchFrom.Value.Date, dtpSearchTo.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDateValidation"));
				return;
			}
			GetAllRecords("Search");
			if (GridEX1.RowCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecord"));
			}
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GridEX1_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (GridEX1.RowCount != 0)
			{
				int num = 0;
				if (GridEX1.RowCount > 0)
				{
					num = GridEX1.Row;
				}
				if (TabSaleAndReturn.Contains(TabPgSearch))
				{
					TabSaleAndReturn.TabPages.Remove(TabPgSearch);
				}
				TabSaleAndReturn.TabPages.Add(TabPgSaleAndReturn);
				TabSaleAndReturn.SelectTab(TabPgSaleAndReturn.Name);
				mIntMoveOnRow = num;
				btnFirst_Click(null, null);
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

	private void btnSearchInvoice_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabSaleAndReturn.Contains(TabPgSaleAndReturn))
			{
				TabSaleAndReturn.TabPages.Remove(TabPgSaleAndReturn);
			}
			TabSaleAndReturn.TabPages.Add(TabPgSearch);
			TabSaleAndReturn.SelectTab(TabPgSearch.Name);
			if (chkCancel.Checked)
			{
				btnCancelAll.Enabled = false;
			}
			else
			{
				btnCancelAll.Enabled = true;
			}
			lnkLoader.Visible = false;
			lnkSaveGridStructure.Visible = false;
			btnTouchScreen.Visible = false;
			txtSearchInvoiceNo.Focus();
			if (GridEX1.RowCount > 0)
			{
				GridEX1.Row = mIntMoveOnRow;
			}
			else
			{
				GetAllRecords("Search");
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlGridBar1.txtGridTitle.Text = "Non Paymeny Till";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GridEX1_FormattingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				double num = 0.0;
				num = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[13], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
				GridEX1.GetTotalRow().Cells[13].Text = Strings.Format(Math.Round(num, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				double num2 = 0.0;
				num2 = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetTotal(GridEX1.RootTable.Columns[28], AggregateFunction.Sum))), global::Utility.Utility.gintQtyRound);
				GridEX1.GetTotalRow().Cells[28].Text = Strings.Format(Math.Round(num2, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void GridEX1_SelectionChanged(object sender, EventArgs e)
	{
		if (GridEX1.RowCount > 0)
		{
			mIntMoveOnRow = GridEX1.Row;
		}
		else
		{
			mIntMoveOnRow = 0;
		}
	}

	private void grdSaleReturn_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (grdSaleReturn.RowCount <= 0 || grdSaleReturn.GetRow().RowType != RowType.Record || 1 == 0)
			{
				return;
			}
			if (e.Column.Index == 18)
			{
				grdSaleReturn.Delete();
				grdSaleReturn.Update();
				grdSaleReturn.Refetch();
			}
			else if (e.Column.Index == 10)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSaleReturn.GetRow().Cells[10].Value.ToString(), "Single", TextCompare: false) == 0)
				{
					grdSaleReturn.GetRow().Cells[10].Value = "Pack";
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetRow().Cells[11].Value)) != 0.0)
					{
						grdSaleReturn.GetRow().Cells[12].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdSaleReturn.GetRow().Cells[12].Value, grdSaleReturn.GetRow().Cells[11].Value);
					}
				}
				else
				{
					grdSaleReturn.GetRow().Cells[10].Value = "Single";
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetRow().Cells[11].Value)) != 0.0)
					{
						grdSaleReturn.GetRow().Cells[12].Value = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdSaleReturn.GetRow().Cells[12].Value, grdSaleReturn.GetRow().Cells[11].Value);
					}
				}
				grdSaleReturn.UpdateData();
				UpdateItemCalculations(grdSaleReturn.GetRow(), e.Column.Index);
			}
			else if (e.Column.Index == 4)
			{
				frmEmployeeHelp frmEmployeeHelp2 = new frmEmployeeHelp();
				frmEmployeeHelp2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmEmployeeHelp2, frmEmployeeHelp2.Name);
				frmEmployeeHelp2.FilterByShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				frmEmployeeHelp2.ShowSalesPersonOnly = true;
				frmEmployeeHelp2.ShowDialog();
				if (frmEmployeeHelp2.Tag != null)
				{
					grdSaleReturn.GetRow().Cells[4].Value = RuntimeHelpers.GetObjectValue(((GridEXRow)frmEmployeeHelp2.Tag).Cells["Shop Employee Code"].Value);
					grdSaleReturn.GetRow().Cells[3].Value = RuntimeHelpers.GetObjectValue(((GridEXRow)frmEmployeeHelp2.Tag).Cells["Shop Employee ID"].Value);
					grdSaleReturn.GetRow().Cells[5].Value = RuntimeHelpers.GetObjectValue(((GridEXRow)frmEmployeeHelp2.Tag).Cells["Shop Employee Name"].Value);
				}
				grdSaleReturn.UpdateData();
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

	private void txtSearchInvoiceNo_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtSearchInvoiceNo.Text.Trim()))
			{
				txtSearchInvoiceNo.Text = "";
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

	private void grdSaleReturn_RecordsDeleted(object sender, EventArgs e)
	{
		try
		{
			if (grdSaleReturn.RowCount == 0)
			{
				txtNetTotal.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			GetNetTotalValue();
			if (grdSaleReturn.RowCount > 0 && grdSaleReturn.GetRow().RowType == RowType.TotalRow)
			{
				grdSaleReturn.MoveLast();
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

	private void btnReturn_Click(object sender, EventArgs e)
	{
		try
		{
			if (!mblnIsReturnON)
			{
				btnReturn.BackColor = Color.Red;
				mblnIsReturnON = true;
				txtProductQty.Text = Strings.Format(Math.Round(Math.Abs(Conversion.Val(txtProductQty.Text)) * -1.0, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			}
			else
			{
				btnReturn.BackColor = Color.LightBlue;
				mblnIsReturnON = false;
				txtProductQty.Text = Strings.Format(Math.Round(Math.Abs(Conversion.Val(txtProductQty.Text)), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			}
			txtProductCode.txtProductCode.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductQty_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtNetTotal_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				if (btnSave.Enabled)
				{
					btnSave.Focus();
				}
				else if (btnUpdate.Enabled)
				{
					btnUpdate.Focus();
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

	private void txtNetTotal_TextChanged(object sender, EventArgs e)
	{
		try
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void chkCPDiscount_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GridEXRow[] rows = grdSaleReturn.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				grdSaleReturn.Row = gridEXRow.RowIndex;
				UpdateItemCalculations(gridEXRow, 0);
			}
			GetNetTotalValue();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateItemCalculations(GridEXRow CurrentRow, int ColumnIndexBeingUpdted, bool UnitDiscountByPack = false)
	{
		try
		{
			int productItemID = Conversions.ToInteger(CurrentRow.Cells[6].Value);
			double num = Conversions.ToDouble(CurrentRow.Cells[12].Value);
			double num2 = Conversion.Val(CurrentRow.Cells[14].Text.Replace(",", ""));
			double num3 = Conversions.ToDouble(CurrentRow.Cells[15].Value);
			CurrentRow.BeginEdit();
			CurrentRow.Cells[12].Value = num;
			if (btnReturn.BackColor == Color.Red)
			{
				CurrentRow.Cells[14].Value = Strings.Format(num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "########0", "########0." + new string('0', global::Utility.Utility.gintQtyRound))));
			}
			else
			{
				CurrentRow.Cells[14].Value = Strings.Format(num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "########0", "########0." + new string('0', global::Utility.Utility.gintQtyRound))));
			}
			double num4 = num2;
			if (((!UnitDiscountByPack && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSaleReturn.GetRow().Cells[10].Value.ToString(), "Single", TextCompare: false) != 0) ? true : false) && Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetRow().Cells[11].Value)) != 0.0)
			{
				num4 *= Conversion.Val(RuntimeHelpers.GetObjectValue(grdSaleReturn.GetRow().Cells[11].Value));
			}
			int _DiscountID = default(int);
			CurrentRow.Cells[15].Value = Strings.Format(Math.Round(NonPaymentTillDAL.GetSKUDiscountValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, productItemID, dtSaleDate.Value, num, num4, ref _DiscountID, chkCPDiscount.Checked), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			if (ColumnIndexBeingUpdted == 15)
			{
				CurrentRow.Cells[15].Value = num3;
			}
			CurrentRow.Cells[2].Value = _DiscountID;
			CurrentRow.EndEdit();
			GetNetTotalValue();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtEmployeeCode_Enter(object sender, EventArgs e)
	{
		try
		{
			if (!blnIsFormLoaded)
			{
				blnIsFormLoaded = false;
				if (!grpSalePerson.Enabled)
				{
					if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty")) == 1.0)
					{
						txtProductQty.Focus();
						txtProductQty.SelectionStart = 0;
						txtProductQty.SelectionLength = txtProductQty.Text.Length;
						txtProductQty.SelectAll();
					}
					else if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty")) == 2.0)
					{
						txtProductQty.Focus();
					}
				}
			}
			else if (sender is uiCtrlEmployeeCode)
			{
				((uiCtrlEmployeeCode)sender).txtEmployeeCode.SelectAll();
			}
			else if (sender is TextBox)
			{
				((TextBox)sender).SelectAll();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtEmployeeCode_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (((e.KeyCode != Keys.Tab) & (e.KeyCode != Keys.Return) & (e.KeyCode != Keys.Add)) || sender is uiCtrlCustomerCode)
			{
				return;
			}
			if (sender is MaskedTextBox)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((MaskedTextBox)sender).Name, txtProductCode.txtProductCode.Name, TextCompare: false) == 0)
				{
					if (e.KeyCode == Keys.Add)
					{
						txtProductQty.Focus();
					}
					else if (!(e.Control & (e.KeyCode == Keys.Return)))
					{
					}
				}
			}
			else
			{
				if (!(sender is TextBox))
				{
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((TextBox)sender).Name, txtProductQty.Name, TextCompare: false) == 0)
				{
					if (e.KeyCode == Keys.Return)
					{
						txtProductCode.txtProductCode.Focus();
						txtProductCode.txtProductCode.SelectAll();
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((TextBox)sender).Name, txtEmployeeCode.txtEmployeeCode.Name, TextCompare: false) == 0 && e.KeyCode == Keys.Return)
				{
					txtProductCode.Focus();
				}
				Application.DoEvents();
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

	private void txtCustomer_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void txtProductCode_KeyDown(object sender, KeyEventArgs e)
	{
		txtEmployeeCode_KeyDown(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void grdSaleReturn_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkShowPicture.Checked)
			{
				string filename = Application.StartupPath + "\\" + NonPaymentTillDAL.funGetPicPath(Conversions.ToInteger(grdSaleReturn.GetRow().Cells[6].Value));
				Image image = Image.FromFile(filename);
				PictureBox1.Image = image;
			}
			else
			{
				PictureBox1.Image = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			PictureBox1.Image = null;
			ProjectData.ClearProjectError();
		}
	}

	private void grdSaleReturn_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty")) == 1.0)
				{
					txtProductQty.Focus();
					txtProductQty.SelectAll();
				}
				else if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("IsEnableQty")) == 2.0)
				{
					txtProductCode.Focus();
					txtProductCode.txtProductCode.SelectAll();
				}
			}
			else if (e.KeyCode == Keys.F12)
			{
				if (grdSaleReturn.Col == 15)
				{
					grdSaleReturn.UpdateData();
					GridEXRow row = grdSaleReturn.GetRow();
					row.BeginEdit();
					double num = 0.0;
					num = Conversion.Val(row.Cells[15].Text);
					row.Cells[15].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row.Cells[12].Value, num / 100.0);
					row.EndEdit();
					UpdateItemCalculations(grdSaleReturn.GetRow(), 15);
				}
			}
			else if (e.KeyCode != Keys.F11)
			{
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

	private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
	{
		bool blnCanExport = Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnExport"] == null, false, true));
		bool blnCanPrint = Conversions.ToBoolean(Interaction.IIf(mobjControlList["btnPrint"] == null, false, true));
		SaleAndReturn saleAndReturn = new SaleAndReturn();
		saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
		if (!btnPrint.Enabled)
		{
			saleAndReturn.SaleID = mobjModel.SaleID;
		}
		else
		{
			DataRow dataRow = mobjDTSales.Rows[mIntMoveOnRow];
			saleAndReturn.SaleID = Conversions.ToInteger(dataRow["Invoice #"]);
		}
		NonPaymentTillDAL.proPrintInvoiceNew(saleAndReturn, blnCanPrint, blnCanExport);
		strCriteriaList = Conversions.ToString(global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.SetReportCriteria]);
		objHashTableParamter = (Hashtable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList];
		objReportViewOption = (Hashtable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption];
		global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
		global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption);
		ReportDocument reportDocument = new ReportDocument();
		string text = ConfigurationManager.AppSettings["StrUserName"];
		string text2 = ConfigurationManager.AppSettings["StrPassword"];
		string text3 = ConfigurationManager.AppSettings["StrDBServerName"];
		string text4 = ConfigurationManager.AppSettings["StrDBName"];
		string text5 = ConfigurationManager.AppSettings["ReportPath"];
		if (!text.Contains("sa"))
		{
			text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
		}
		if (!text2.Contains("lumensoft"))
		{
			text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
		}
		text5 = ModUtlVariables.gstrReportPath;
		ConnectionInfo connectionInfo = new ConnectionInfo();
		reportDocument.Load(text5 + Conversions.ToString(objHashTableParamter["ReportPath"]), text3);
		reportDocument.DataSourceConnections[0].SetConnection(text3, text4, Conversions.ToString(Value: false), text2);
		reportDocument.DataSourceConnections[0].SetLogon(text, text2);
		if (objHashTableParamter["DataTable"] != null)
		{
			reportDocument.SetDataSource(global::Utility.Utility.gReportDataTable);
		}
		ConnectionInfo connectionInfo2 = connectionInfo;
		connectionInfo2.UserID = text;
		connectionInfo2.Password = text2;
		connectionInfo2.ServerName = text3;
		connectionInfo2.DatabaseName = text4;
		connectionInfo2 = null;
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
		foreach (object key in objHashTableParamter.Keys)
		{
			string text6 = Conversions.ToString(key);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "ReportPath", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "ExportRights", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "PrintRights", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "DataTable", TextCompare: false) != 0))
			{
				parameterDiscreteValue.Value = RuntimeHelpers.GetObjectValue(objHashTableParamter[text6]);
				ParameterFieldDefinitions parameterFields = reportDocument.DataDefinition.ParameterFields;
				ParameterFieldDefinition parameterFieldDefinition = parameterFields[text6];
				parameterValues.Add(parameterDiscreteValue);
				parameterFieldDefinition.ApplyCurrentValues(parameterValues);
			}
		}
		if (objHashTableParamter["ShowHeader"] != null)
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
			string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address");
			reportDocument.SetParameterValue("ShowAddress", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue2, "", TextCompare: false) == 0, true, systemConfigurationValue2)), "ReportHeader.rpt");
			reportDocument.SetParameterValue("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"), "ReportHeader.rpt");
			reportDocument.SetParameterValue("strCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"), "ReportHeader.rpt");
		}
		reportDocument.PrintToPrinter(checked((int)Math.Round(Conversion.Val("" + txtNoofCopies.Text))), collated: false, 1, 1);
		reportDocument = null;
	}

	private void btnKeysHelp_Click(object sender, EventArgs e)
	{
		try
		{
			frmSaleAndReturnKeysHelp frmSaleAndReturnKeysHelp2 = new frmSaleAndReturnKeysHelp();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSaleAndReturnKeysHelp2, frmSaleAndReturnKeysHelp2.Name);
			frmSaleAndReturnKeysHelp2.ShowDialog();
			frmSaleAndReturnKeysHelp2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void UiCtrlScreenLock1_GetLogIn()
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(ModeStatus);
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GridEX1_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (GridEX1.RowCount > 0)
			{
				List<SaleAndReturn> list = new List<SaleAndReturn>();
				SaleAndReturn saleAndReturn = new SaleAndReturn();
				saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				saleAndReturn.SaleID = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(GridEX1.GetRow().Cells["Invoice #"].Value))));
				list.Add(saleAndReturn);
				if (e.Column.Index == 30)
				{
					NonPaymentTillDAL.DeleteSearched(list, global::Utility.Utility.EnumActions.Delete);
					blnShowNoRecordFoundMsg = false;
					GetAllRecords("Search");
					blnShowNoRecordFoundMsg = true;
				}
				else if (e.Column.Index == 29)
				{
					NonPaymentTillDAL nonPaymentTillDAL = new NonPaymentTillDAL();
					nonPaymentTillDAL.CancelBill(list);
					GetAllRecords("Search");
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
			blnShowNoRecordFoundMsg = true;
		}
	}

	private void btnDeleteLoaded_Click(object sender, EventArgs e)
	{
		try
		{
			if (GridEX1.RowCount != 0 && ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure to delete all loaded bills?", MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				List<SaleAndReturn> list = new List<SaleAndReturn>();
				GridEXRow[] rows = GridEX1.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					SaleAndReturn saleAndReturn = new SaleAndReturn();
					saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					saleAndReturn.SaleID = Conversions.ToInteger(gridEXRow.Cells["Invoice #"].Value);
					list.Add(saleAndReturn);
				}
				NonPaymentTillDAL.DeleteSearched(list, global::Utility.Utility.EnumActions.Delete);
				blnShowNoRecordFoundMsg = false;
				GetAllRecords("Search");
				blnShowNoRecordFoundMsg = true;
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
			blnShowNoRecordFoundMsg = true;
		}
	}

	private void grdSaleReturn_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index == 14)
			{
				double result = 0.0;
				double.TryParse(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)), 0, RuntimeHelpers.GetObjectValue(e.Value))), out result);
				if (result == 0.0)
				{
					e.Cancel = true;
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					return;
				}
				if (!checkStock(Conversions.ToInteger(grdSaleReturn.GetRow().Cells[6].Value), Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)), 0.0, RuntimeHelpers.GetObjectValue(e.Value)), e.InitialValue)), NegativeInventoryCheck, Conversions.ToInteger(grdSaleReturn.GetRow().Cells[20].Value)))
				{
					e.Cancel = true;
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
			}
			if (e.Column.Index == 12)
			{
				e.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)), RuntimeHelpers.GetObjectValue(e.InitialValue), RuntimeHelpers.GetObjectValue(e.Value)));
			}
			if (e.Column.Index == 15)
			{
				e.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)), 0, RuntimeHelpers.GetObjectValue(e.Value)));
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

	public void LoadGroups(bool OldPage = false)
	{
		checked
		{
			try
			{
				int num = 0;
				FlowLayoutPanel flowLayoutPanel = FlowLayoutPanel1;
				int num2 = FlowLayoutPanel1.Controls.Count - 1;
				num = 0;
				while (true)
				{
					int num3 = num;
					int num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					if (FlowLayoutPanel1.Controls[num] is Button)
					{
						if ((num > 0) & (num < 11))
						{
							flowLayoutPanel.Controls[num].Enabled = false;
							flowLayoutPanel.Controls[num].Text = string.Empty;
							flowLayoutPanel.Controls[num].BackColor = Color.FromArgb(95, 188, 211);
						}
						else
						{
							flowLayoutPanel.Controls[num].Enabled = false;
						}
					}
					num++;
				}
				flowLayoutPanel = null;
				if (dtTouchGroup.Rows.Count <= 0)
				{
					return;
				}
				int num5 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Button12.Tag)));
				int num6 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Button1.Tag)));
				Button12.Enabled = true;
				if (OldPage)
				{
					num5 = (int)Math.Round(Conversion.Val(num5) - Conversion.Val(num6 + 10));
					if (num5 <= 0)
					{
						Button1.Enabled = false;
					}
					else
					{
						Button1.Enabled = true;
					}
					Button1.Tag = 0;
				}
				else
				{
					if (num5 >= 10)
					{
						Button1.Enabled = true;
					}
					else
					{
						Button1.Enabled = false;
					}
					Button1.Tag = 0;
				}
				FlowLayoutPanel flowLayoutPanel2 = FlowLayoutPanel1;
				int num7 = FlowLayoutPanel1.Controls.Count - 1;
				num = 0;
				while (true)
				{
					int num8 = num;
					int num4 = num7;
					if (num8 > num4)
					{
						break;
					}
					if (FlowLayoutPanel1.Controls[num] is Button && ((num > 0) & (num < 11)))
					{
						flowLayoutPanel2.Controls[num].Enabled = false;
						flowLayoutPanel2.Controls[num].Text = string.Empty;
						if (dtTouchGroup.Rows.Count > num + num5 - 1)
						{
							flowLayoutPanel2.Controls[num].Enabled = true;
							flowLayoutPanel2.Controls[num].Text = dtTouchGroup.Rows[num + num5 - 1][1].ToString();
							flowLayoutPanel2.Controls[num].Tag = dtTouchGroup.Rows[num + num5 - 1][0].ToString();
							Button12.Tag = num + num5;
							Button1.Tag = Conversion.Val(RuntimeHelpers.GetObjectValue(Button1.Tag)) + 1.0;
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(flowLayoutPanel2.Controls[num].Tag, FlowLayoutPanel1.Tag, TextCompare: false))
							{
								flowLayoutPanel2.Controls[num].BackColor = Color.FromArgb(255, 153, 51);
							}
						}
					}
					num++;
				}
				flowLayoutPanel2 = null;
				if ((double)dtTouchGroup.Rows.Count == Conversion.Val(RuntimeHelpers.GetObjectValue(Button12.Tag)))
				{
					Button12.Enabled = false;
				}
				else
				{
					Button12.Enabled = true;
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

	private void TouchProductsButton_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (button.Tag.ToString().Length > 0)
			{
				txtProductCode.Focus();
				txtProductCode.txtProductCode.Text = button.Tag.ToString();
				button.Focus();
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

	private void Button13_Click(object sender, EventArgs e)
	{
		LoadGroups();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		LoadGroups(OldPage: true);
		Button12.Enabled = true;
	}

	private void Button27_Click(object sender, EventArgs e)
	{
		if (TouchType == 10)
		{
			LoadTouchItems10(0, OldPage: true);
		}
		else
		{
			LoadTouchItems(0, OldPage: true);
		}
		Button38.Enabled = true;
	}

	private void Button38_Click(object sender, EventArgs e)
	{
		if (TouchType == 10)
		{
			LoadTouchItems10(0);
		}
		else
		{
			LoadTouchItems(0);
		}
	}

	private void GroupButtons_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (TouchType == 10)
				{
					LoadTouchItems10(Conversions.ToInteger(button.Tag));
				}
				else
				{
					LoadTouchItems(Conversions.ToInteger(button.Tag));
				}
				FlowLayoutPanel1.Tag = RuntimeHelpers.GetObjectValue(button.Tag);
				FlowLayoutPanel flowLayoutPanel = FlowLayoutPanel1;
				int num = FlowLayoutPanel1.Controls.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (FlowLayoutPanel1.Controls[num2] is Button && ((num2 > 0) & (num2 < 11)))
					{
						flowLayoutPanel.Controls[num2].BackColor = Color.FromArgb(95, 188, 211);
					}
					num2++;
				}
				flowLayoutPanel = null;
				button.BackColor = Color.FromArgb(255, 153, 51);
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

	public void LoadTouchItems(int GroupId, bool OldPage = false)
	{
		checked
		{
			try
			{
				if (GroupId > 0)
				{
					Button38.Tag = 0;
					Button38.Enabled = true;
					dtTouchLoadedProducts = global::Utility.Utility.GetFilterDataFromDataTable(dtTouchProducts, "touch_group_id=" + Conversions.ToString(GroupId), "Touch Product Order").ToTable("Prod");
				}
				int num = 0;
				if (dtTouchLoadedProducts.Rows.Count <= 0)
				{
					FlowLayoutPanel flowLayoutPanel = FlowLayoutPanel2;
					int num2 = FlowLayoutPanel2.Controls.Count - 1;
					num = 0;
					while (true)
					{
						int num3 = num;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						if (FlowLayoutPanel2.Controls[num] is Button)
						{
							flowLayoutPanel.Controls[num].Enabled = false;
							flowLayoutPanel.Controls[num].Text = string.Empty;
						}
						num++;
					}
					flowLayoutPanel = null;
					Button38.Enabled = false;
					return;
				}
				int num5 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Button38.Tag)));
				int num6 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Button27.Tag)));
				if (OldPage)
				{
					num5 = (int)Math.Round(Conversion.Val(num5) - Conversion.Val(num6 + 18));
					if (num5 <= 0)
					{
						Button27.Enabled = false;
					}
					Button27.Tag = 0;
				}
				else
				{
					if (num5 >= 19)
					{
						Button27.Enabled = true;
					}
					else
					{
						Button27.Enabled = false;
					}
					Button27.Tag = 0;
				}
				FlowLayoutPanel flowLayoutPanel2 = FlowLayoutPanel2;
				int num7 = FlowLayoutPanel2.Controls.Count - 1;
				num = 0;
				while (true)
				{
					int num8 = num;
					int num4 = num7;
					if (num8 > num4)
					{
						break;
					}
					if (FlowLayoutPanel2.Controls[num] is Button)
					{
						flowLayoutPanel2.Controls[num].Enabled = false;
						flowLayoutPanel2.Controls[num].Text = string.Empty;
						if (dtTouchLoadedProducts.Rows.Count > num + num5)
						{
							flowLayoutPanel2.Controls[num].Enabled = true;
							flowLayoutPanel2.Controls[num].Text = dtTouchLoadedProducts.Rows[num + num5][3].ToString();
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTouchLoadedProducts.Rows[num + num5][6].ToString(), "False", TextCompare: false) == 0)
							{
								flowLayoutPanel2.Controls[num].Tag = dtTouchLoadedProducts.Rows[num + num5][0].ToString();
							}
							else
							{
								flowLayoutPanel2.Controls[num].Tag = dtTouchLoadedProducts.Rows[num + num5][1].ToString();
							}
							Button38.Tag = num + num5;
							Button27.Tag = Conversion.Val(RuntimeHelpers.GetObjectValue(Button27.Tag)) + 1.0;
						}
						else
						{
							Button38.Enabled = false;
						}
					}
					num++;
				}
				flowLayoutPanel2 = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public void LoadTouchItems10(int GroupId, bool OldPage = false)
	{
		checked
		{
			try
			{
				if (GroupId > 0)
				{
					Button38.Tag = 0;
					Button38.Enabled = true;
					dtTouchLoadedProducts = global::Utility.Utility.GetFilterDataFromDataTable(dtTouchProducts, "touch_group_id=" + Conversions.ToString(GroupId), "Touch Product Order").ToTable("Prod");
				}
				int num = 0;
				if (dtTouchLoadedProducts.Rows.Count <= 0)
				{
					FlowLayoutPanel flowLayoutPanel = FlowLayoutPanel2;
					int num2 = FlowLayoutPanel2.Controls.Count - 1;
					num = 0;
					while (true)
					{
						int num3 = num;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						if (FlowLayoutPanel2.Controls[num] is Button)
						{
							flowLayoutPanel.Controls[num].Enabled = false;
							flowLayoutPanel.Controls[num].Text = string.Empty;
						}
						num++;
					}
					flowLayoutPanel = null;
					Button38.Enabled = false;
					return;
				}
				int num5 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Button38.Tag)));
				int num6 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Button27.Tag)));
				if (OldPage)
				{
					num5 = (int)Math.Round(Conversion.Val(num5) - Conversion.Val(num6 + 10));
					if (num5 <= 0)
					{
						Button27.Enabled = false;
					}
					Button27.Tag = 0;
				}
				else
				{
					if (num5 >= 10)
					{
						Button27.Enabled = true;
					}
					else
					{
						Button27.Enabled = false;
					}
					Button27.Tag = 0;
				}
				FlowLayoutPanel flowLayoutPanel2 = FlowLayoutPanel2;
				int num7 = FlowLayoutPanel2.Controls.Count - 1;
				num = 0;
				while (true)
				{
					int num8 = num;
					int num4 = num7;
					if (num8 > num4)
					{
						break;
					}
					if (FlowLayoutPanel2.Controls[num] is Button)
					{
						flowLayoutPanel2.Controls[num].Enabled = false;
						flowLayoutPanel2.Controls[num].Text = string.Empty;
						if (dtTouchLoadedProducts.Rows.Count > num + num5)
						{
							if (num + 1 <= 10)
							{
								flowLayoutPanel2.Controls[num].Enabled = true;
								flowLayoutPanel2.Controls[num].Text = dtTouchLoadedProducts.Rows[num + num5][3].ToString();
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTouchLoadedProducts.Rows[num + num5][6].ToString(), "False", TextCompare: false) == 0)
								{
									flowLayoutPanel2.Controls[num].Tag = dtTouchLoadedProducts.Rows[num + num5][0].ToString();
								}
								else
								{
									flowLayoutPanel2.Controls[num].Tag = dtTouchLoadedProducts.Rows[num + num5][1].ToString();
								}
								Button38.Tag = num + 1 + num5;
								Button27.Tag = Conversion.Val(RuntimeHelpers.GetObjectValue(Button27.Tag)) + 1.0;
							}
						}
						else if (num + 1 <= 10)
						{
							Button38.Enabled = false;
						}
					}
					num++;
				}
				flowLayoutPanel2 = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void btnTouchScreen_Click(object sender, EventArgs e)
	{
		if (FlowLayoutPanel1.Visible)
		{
			FlowLayoutPanel1.Visible = false;
			FlowLayoutPanel2.Visible = false;
			FlowLayoutPanel4.Visible = false;
			PictureBox1.Visible = true;
		}
		else
		{
			FlowLayoutPanel1.Visible = true;
			FlowLayoutPanel2.Visible = true;
			FlowLayoutPanel4.Visible = true;
			PictureBox1.Visible = false;
		}
	}

	private void btnSalesLoader_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				string[] array = new string[4];
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				string[] array2 = File.ReadAllLines(OpenFileDialog1.FileName);
				Application.DoEvents();
				if (strProdNotFound == null)
				{
					strProdNotFound = new StringBuilder();
				}
				int num = array2.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					string[] array3 = array2[num2].Split(',');
					txtProductCode.txtProductCode.Text = array3[0].ToString();
					if (array3.Length > 1)
					{
						txtProductQty.Text = array3[1].ToString();
					}
					else
					{
						txtProductQty.Text = Conversions.ToString(1);
					}
					if (array3[0].Length > 0)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product code] = '" + Strings.Replace(array3[0].ToString(), "'", "''") + "'  ");
						if (filterDataFromDataTable.Count > 0)
						{
							txtProductCode.Focus();
							txtProductQty.Focus();
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled"), "True", TextCompare: false) == 0)
						{
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code] = '" + Strings.Replace(array3[0].ToString(), "'", "''") + "'  ");
							if (filterDataFromDataTable.Count > 0)
							{
								txtProductCode.Focus();
								txtProductQty.Focus();
							}
							else
							{
								strProdNotFound.AppendLine(array3[0].ToString());
							}
						}
						else
						{
							strProdNotFound.AppendLine(array3[0].ToString());
						}
					}
					num2++;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strProdNotFound.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\Products_Not_Defined_Sales.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Products_Not_Defined_Sales.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Products_Not_Defined_Sales.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(strProdNotFound.ToString());
					streamWriter.AutoFlush = true;
					strProdNotFound = null;
					streamWriter.Close();
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductNotFoundOnSales"));
					txtProductCode.Text = "";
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

	private void lnkLoader_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (pnlLoaders.Visible)
		{
			pnlLoaders.BringToFront();
			return;
		}
		pnlLoaders.Visible = true;
		pnlLoaders.BringToFront();
	}

	private void lnkHideLoader_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		pnlLoaders.Visible = false;
	}

	private void grdDtlRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmProductPurchaseHistory.Name);
			if ((formSecurityControls["Purchase"] != null) | (formSecurityControls["Sale"] != null) | (formSecurityControls["ProductInfo"] != null))
			{
				frmProductPurchaseHistory frmProductPurchaseHistory2 = new frmProductPurchaseHistory();
				frmProductPurchaseHistory2.ItemID = Conversions.ToInteger(grdSaleReturn.GetRow().Cells[6].Text);
				frmProductPurchaseHistory2.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				frmProductPurchaseHistory2.CustomerID = 0;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmProductPurchaseHistory2, frmProductPurchaseHistory2.Name);
				frmProductPurchaseHistory2.tabProductHistory.SelectedTab = frmProductPurchaseHistory2.tabpgSales;
				if (formSecurityControls["Purchase"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgPurchase);
				}
				if (formSecurityControls["Sale"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgSales);
				}
				if (formSecurityControls["ProductInfo"] == null)
				{
					frmProductPurchaseHistory2.tabProductHistory.TabPages.Remove(frmProductPurchaseHistory2.tabpgProduct);
				}
				frmProductPurchaseHistory2.ShowDialog();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lnkSaveGridStructure_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			if (pnlGridSettings.Visible)
			{
				pnlGridSettings.BringToFront();
				return;
			}
			pnlGridSettings.Visible = true;
			pnlGridSettings.BringToFront();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lnkHideGridSettings_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		pnlGridSettings.Visible = false;
	}

	private void btnSaveGridSettings_Click(object sender, EventArgs e)
	{
		try
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				return;
			}
			string text = string.Empty;
			foreach (GridEXColumn column in grdSaleReturn.RootTable.Columns)
			{
				if (column.Visible)
				{
					string empty = string.Empty;
					empty = column.Key + "|" + Conversions.ToString(column.Width);
					if (checked(text.Length + empty.Length) < 250)
					{
						text = Conversions.ToString(Interaction.IIf(text.Length > 0, text + "," + empty, empty));
					}
				}
			}
			SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
			systemConfigurationDAL.UpdateRCMSKey("NPTillGridColSettings", text);
			ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnResetGridSettings_Click(object sender, EventArgs e)
	{
		try
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgResetDefaultSettings"), MessageBoxDefaultButton.Button1) == DialogResult.Yes)
			{
				string empty = string.Empty;
				SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
				systemConfigurationDAL.UpdateRCMSKey("NPTillGridColSettings", empty);
				ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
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

	private void btnLastInv_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords("MaxInv");
			if (mobjDTMaxSales.Rows.Count > 0)
			{
				DataRow objSaleInfoRow = mobjDTMaxSales.Rows[0];
				ShowSalesMasterInfo(ref objSaleInfoRow);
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

	private void btnCancelAll_Click(object sender, EventArgs e)
	{
		try
		{
			try
			{
				if (GridEX1.RowCount != 0 && ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure to cancel all loaded bills?", MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					List<SaleAndReturn> list = new List<SaleAndReturn>();
					GridEXRow[] rows = GridEX1.GetRows();
					foreach (GridEXRow gridEXRow in rows)
					{
						SaleAndReturn saleAndReturn = new SaleAndReturn();
						saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						saleAndReturn.SaleID = Conversions.ToInteger(gridEXRow.Cells["Invoice #"].Value);
						list.Add(saleAndReturn);
					}
					NonPaymentTillDAL nonPaymentTillDAL = new NonPaymentTillDAL();
					nonPaymentTillDAL.CancelBill(list);
					GetAllRecords("Search");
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
				blnShowNoRecordFoundMsg = true;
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
}
