using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using FPAX_TAN2000;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPOS : Form, IGeneral
{
	public enum EnumProducts
	{
		SaleDetailID,
		ProductCode,
		TouchName,
		Qty,
		Price,
		TPrice,
		ID,
		DiscP,
		Discount,
		NPriceWithDiscount,
		TPriceWithDisc,
		VatAmt,
		Vat,
		VatType,
		VatChargedPerUnit,
		VatValue,
		ConFactor,
		AvgCost,
		VatOnRetailPrice,
		PriceForDiscount,
		PriceAfterDiscount,
		MarketDiscValue,
		DiscountCategory,
		DiscountID,
		UDiscount,
		Delete
	}

	public enum EnumDisc
	{
		AmountDisc,
		PercentDisc,
		SetPrice,
		ClearDisc
	}

	public enum EnumSalesHolding
	{
		SaleID,
		Total,
		Time,
		MarkDisc,
		AdjustmentDiscount,
		TableName,
		UnPark,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GrpMain")]
	private GroupBox _GrpMain;

	[AccessedThroughProperty("GrpDetail")]
	private GroupBox _GrpDetail;

	[AccessedThroughProperty("PanelProducts")]
	private Panel _PanelProducts;

	[AccessedThroughProperty("PanelDetail")]
	private Panel _PanelDetail;

	[AccessedThroughProperty("PanelTotal")]
	private Panel _PanelTotal;

	[AccessedThroughProperty("btnRefund")]
	private Button _btnRefund;

	[AccessedThroughProperty("btnloadtables")]
	private Button _btnloadtables;

	[AccessedThroughProperty("btnParkedSales")]
	private Button _btnParkedSales;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("PanelHeader")]
	private Panel _PanelHeader;

	[AccessedThroughProperty("PanelHeaderLabel")]
	private Panel _PanelHeaderLabel;

	[AccessedThroughProperty("LabelHeader")]
	private Label _LabelHeader;

	[AccessedThroughProperty("PanelSearch")]
	private Panel _PanelSearch;

	[AccessedThroughProperty("FlowLayoutPanelProducts")]
	private FlowLayoutPanel _FlowLayoutPanelProducts;

	[AccessedThroughProperty("PanelRightSearch")]
	private Panel _PanelRightSearch;

	[AccessedThroughProperty("btnExchange")]
	private Button _btnExchange;

	[AccessedThroughProperty("PanelLeftSearch")]
	private Panel _PanelLeftSearch;

	[AccessedThroughProperty("btnHome")]
	private Button _btnHome;

	[AccessedThroughProperty("lblLineTotal")]
	private Label _lblLineTotal;

	[AccessedThroughProperty("lblSub")]
	private Label _lblSub;

	[AccessedThroughProperty("lblTax")]
	private Label _lblTax;

	[AccessedThroughProperty("lblNetTotal")]
	private Label _lblNetTotal;

	[AccessedThroughProperty("btnTendered")]
	private Button _btnTendered;

	[AccessedThroughProperty("btnPark")]
	private Button _btnPark;

	[AccessedThroughProperty("btnDiscount")]
	private Button _btnDiscount;

	[AccessedThroughProperty("LblLineTotalText")]
	private Label _LblLineTotalText;

	[AccessedThroughProperty("lblSubText")]
	private Label _lblSubText;

	[AccessedThroughProperty("lblTaxText")]
	private Label _lblTaxText;

	[AccessedThroughProperty("gridProducts")]
	private DataGridView _gridProducts;

	[AccessedThroughProperty("LabelDisc")]
	private Label _LabelDisc;

	[AccessedThroughProperty("LabelDiscAmt")]
	private Label _LabelDiscAmt;

	[AccessedThroughProperty("BtnRefunded")]
	private Button _BtnRefunded;

	[AccessedThroughProperty("PanelPark")]
	private Panel _PanelPark;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnBackPark")]
	private Button _btnBackPark;

	[AccessedThroughProperty("gridParkedSales")]
	private DataGridView _gridParkedSales;

	[AccessedThroughProperty("btnServiceCharges")]
	private Button _btnServiceCharges;

	[AccessedThroughProperty("LblServiceCharges")]
	private Label _LblServiceCharges;

	[AccessedThroughProperty("lblService")]
	private Label _lblService;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("PanelButtons")]
	private Panel _PanelButtons;

	[AccessedThroughProperty("PrintTextControl")]
	private PrintDocument _PrintTextControl;

	[AccessedThroughProperty("BtnSave")]
	private Button _BtnSave;

	[AccessedThroughProperty("BtnProvisionalBill")]
	private Button _BtnProvisionalBill;

	[AccessedThroughProperty("PrintDialog1")]
	private PrintDialog _PrintDialog1;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnManagerMenu")]
	private Button _btnManagerMenu;

	[AccessedThroughProperty("btnPOSClosing")]
	private Button _btnPOSClosing;

	[AccessedThroughProperty("LabelTotal")]
	private Label _LabelTotal;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("PanelProductsNew")]
	private Panel _PanelProductsNew;

	[AccessedThroughProperty("PanelRightButtons")]
	private Panel _PanelRightButtons;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("PanelLabelPG")]
	private Panel _PanelLabelPG;

	[AccessedThroughProperty("LabelProductGroup")]
	private Label _LabelProductGroup;

	[AccessedThroughProperty("PanelTableInfo")]
	private Panel _PanelTableInfo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label")]
	private Label _Label;

	[AccessedThroughProperty("txtSearchProducts")]
	private TextBox _txtSearchProducts;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnShopClosing")]
	private Button _btnShopClosing;

	[AccessedThroughProperty("lblWaiter")]
	private Label _lblWaiter;

	[AccessedThroughProperty("txtWaiter")]
	private Label _txtWaiter;

	[AccessedThroughProperty("txtStatus")]
	private Label _txtStatus;

	[AccessedThroughProperty("txtTableName")]
	private Label _txtTableName;

	[AccessedThroughProperty("txtCustomerName")]
	private Label _txtCustomerName;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("lblVat")]
	private Label _lblVat;

	[AccessedThroughProperty("LblQty")]
	private Label _LblQty;

	[AccessedThroughProperty("lblDiscount")]
	private Label _lblDiscount;

	private int productsLimit;

	private DataTable dtTouchGroup;

	private DataTable dtTouchProducts;

	private DataTable dtTouchLoadedProducts;

	private int RowCount;

	private DataTable dtProducts;

	private double InvoiceLevelDisc;

	private double InvoiceLevelDiscValue;

	private double InvoiceServiceCharges;

	private double LineItemTotal;

	private double SubTotal;

	private bool IsInvoiceLevelDiscPercentage;

	private double CashAmount;

	private double CreditAmount;

	private SaleAndReturn mobjModel;

	private int mintPkId;

	private int mintPkHoldingId;

	private int pvtUnitDiscountRounding;

	private bool blnRefund;

	private int SaleReturnID;

	public NameValueCollection mobjControlList;

	public DataTable dtTenderPaymentDetails;

	public bool IsMultiPayment;

	public double BalanceAmt;

	private Process OSK;

	private int PrintSaleId;

	private string strInvoice;

	private string FP_Port;

	private bool IsProvisionalBill;

	private bool DiscountExist;

	private bool blnBlockUnitDiscOnCustDisc;

	private Color color;

	private bool IsServiceChargesPercentage;

	private double ServiceCharges;

	private double flatDiscount;

	private frmPOSProductCodeHelp frmProductHelp;

	private int SelectedSalePersonId;

	private string SelectedSalePersonCode;

	private int TicketNumber;

	private string allowedWaiteraddition;

	private object PriceIncludesVATVal;

	private object PriceIncludeVat;

	private bool RefundedSale;

	private bool isSaleRefundAble;

	internal virtual GroupBox GrpMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpMain = value;
		}
	}

	internal virtual GroupBox GrpDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpDetail = value;
		}
	}

	internal virtual Panel PanelProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelProducts = value;
		}
	}

	internal virtual Panel PanelDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelDetail = value;
		}
	}

	internal virtual Panel PanelTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelTotal = value;
		}
	}

	internal virtual Button btnRefund
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefund;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefund_Click;
			if (_btnRefund != null)
			{
				_btnRefund.Click -= value2;
			}
			_btnRefund = value;
			if (_btnRefund != null)
			{
				_btnRefund.Click += value2;
			}
		}
	}

	internal virtual Button btnloadtables
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnloadtables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnloadtables_Click;
			if (_btnloadtables != null)
			{
				_btnloadtables.Click -= value2;
			}
			_btnloadtables = value;
			if (_btnloadtables != null)
			{
				_btnloadtables.Click += value2;
			}
		}
	}

	internal virtual Button btnParkedSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnParkedSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnParkedSales_Click;
			if (_btnParkedSales != null)
			{
				_btnParkedSales.Click -= value2;
			}
			_btnParkedSales = value;
			if (_btnParkedSales != null)
			{
				_btnParkedSales.Click += value2;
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

	internal virtual Panel PanelHeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelHeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelHeader = value;
		}
	}

	internal virtual Panel PanelHeaderLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelHeaderLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelHeaderLabel = value;
		}
	}

	internal virtual Label LabelHeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelHeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelHeader = value;
		}
	}

	internal virtual Panel PanelSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelSearch = value;
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanelProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanelProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PaintEventHandler value2 = FlowLayoutPanelProducts_Paint;
			if (_FlowLayoutPanelProducts != null)
			{
				_FlowLayoutPanelProducts.Paint -= value2;
			}
			_FlowLayoutPanelProducts = value;
			if (_FlowLayoutPanelProducts != null)
			{
				_FlowLayoutPanelProducts.Paint += value2;
			}
		}
	}

	internal virtual Panel PanelRightSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelRightSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelRightSearch = value;
		}
	}

	internal virtual Button btnExchange
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExchange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExchange_Click;
			if (_btnExchange != null)
			{
				_btnExchange.Click -= value2;
			}
			_btnExchange = value;
			if (_btnExchange != null)
			{
				_btnExchange.Click += value2;
			}
		}
	}

	internal virtual Panel PanelLeftSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelLeftSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelLeftSearch = value;
		}
	}

	internal virtual Button btnHome
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHome;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHome_Click;
			if (_btnHome != null)
			{
				_btnHome.Click -= value2;
			}
			_btnHome = value;
			if (_btnHome != null)
			{
				_btnHome.Click += value2;
			}
		}
	}

	internal virtual Label lblLineTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineTotal = value;
		}
	}

	internal virtual Label lblSub
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSub = value;
		}
	}

	internal virtual Label lblTax
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTax = value;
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
			EventHandler value2 = lblNetTotal_VisibleChanged;
			if (_lblNetTotal != null)
			{
				_lblNetTotal.VisibleChanged -= value2;
			}
			_lblNetTotal = value;
			if (_lblNetTotal != null)
			{
				_lblNetTotal.VisibleChanged += value2;
			}
		}
	}

	internal virtual Button btnTendered
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTendered;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTendered_Click;
			if (_btnTendered != null)
			{
				_btnTendered.Click -= value2;
			}
			_btnTendered = value;
			if (_btnTendered != null)
			{
				_btnTendered.Click += value2;
			}
		}
	}

	internal virtual Button btnPark
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPark_Click;
			if (_btnPark != null)
			{
				_btnPark.Click -= value2;
			}
			_btnPark = value;
			if (_btnPark != null)
			{
				_btnPark.Click += value2;
			}
		}
	}

	internal virtual Button btnDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDiscount_Click;
			if (_btnDiscount != null)
			{
				_btnDiscount.Click -= value2;
			}
			_btnDiscount = value;
			if (_btnDiscount != null)
			{
				_btnDiscount.Click += value2;
			}
		}
	}

	internal virtual Label LblLineTotalText
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblLineTotalText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblLineTotalText = value;
		}
	}

	internal virtual Label lblSubText
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubText = value;
		}
	}

	internal virtual Label lblTaxText
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTaxText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTaxText = value;
		}
	}

	internal virtual DataGridView gridProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DataGridViewCellEventHandler value2 = gridProducts_CellClick;
			DataGridViewBindingCompleteEventHandler value3 = gridProducts_DataBindingComplete;
			KeyEventHandler value4 = gridProducts_KeyDown;
			if (_gridProducts != null)
			{
				_gridProducts.CellClick -= value2;
				_gridProducts.DataBindingComplete -= value3;
				_gridProducts.KeyDown -= value4;
			}
			_gridProducts = value;
			if (_gridProducts != null)
			{
				_gridProducts.CellClick += value2;
				_gridProducts.DataBindingComplete += value3;
				_gridProducts.KeyDown += value4;
			}
		}
	}

	internal virtual Label LabelDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelDisc = value;
		}
	}

	internal virtual Label LabelDiscAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelDiscAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelDiscAmt = value;
		}
	}

	internal virtual Button BtnRefunded
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnRefunded;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnRefunded_Click;
			if (_BtnRefunded != null)
			{
				_BtnRefunded.Click -= value2;
			}
			_BtnRefunded = value;
			if (_BtnRefunded != null)
			{
				_BtnRefunded.Click += value2;
			}
		}
	}

	internal virtual Panel PanelPark
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelPark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelPark = value;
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

	internal virtual Button btnBackPark
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBackPark;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBackPark_Click;
			if (_btnBackPark != null)
			{
				_btnBackPark.Click -= value2;
			}
			_btnBackPark = value;
			if (_btnBackPark != null)
			{
				_btnBackPark.Click += value2;
			}
		}
	}

	internal virtual DataGridView gridParkedSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridParkedSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DataGridViewCellEventHandler value2 = gridParkedSales_CellClick;
			if (_gridParkedSales != null)
			{
				_gridParkedSales.CellClick -= value2;
			}
			_gridParkedSales = value;
			if (_gridParkedSales != null)
			{
				_gridParkedSales.CellClick += value2;
			}
		}
	}

	internal virtual Button btnServiceCharges
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnServiceCharges;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnServiceCharges_Click;
			if (_btnServiceCharges != null)
			{
				_btnServiceCharges.Click -= value2;
			}
			_btnServiceCharges = value;
			if (_btnServiceCharges != null)
			{
				_btnServiceCharges.Click += value2;
			}
		}
	}

	internal virtual Label LblServiceCharges
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblServiceCharges;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblServiceCharges = value;
		}
	}

	internal virtual Label lblService
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblService;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblService = value;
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

	internal virtual Panel PanelButtons
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelButtons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelButtons = value;
		}
	}

	internal virtual PrintDocument PrintTextControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintTextControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintTextControl = value;
		}
	}

	internal virtual Button BtnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnSave_Click;
			if (_BtnSave != null)
			{
				_BtnSave.Click -= value2;
			}
			_BtnSave = value;
			if (_BtnSave != null)
			{
				_BtnSave.Click += value2;
			}
		}
	}

	internal virtual Button BtnProvisionalBill
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnProvisionalBill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnProvisionalBill_Click;
			if (_BtnProvisionalBill != null)
			{
				_BtnProvisionalBill.Click -= value2;
			}
			_BtnProvisionalBill = value;
			if (_BtnProvisionalBill != null)
			{
				_BtnProvisionalBill.Click += value2;
			}
		}
	}

	internal virtual PrintDialog PrintDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintDialog1 = value;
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

	internal virtual Button btnManagerMenu
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnManagerMenu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnManagerMenu_Click;
			if (_btnManagerMenu != null)
			{
				_btnManagerMenu.Click -= value2;
			}
			_btnManagerMenu = value;
			if (_btnManagerMenu != null)
			{
				_btnManagerMenu.Click += value2;
			}
		}
	}

	internal virtual Button btnPOSClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPOSClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPOSClosing_Click;
			if (_btnPOSClosing != null)
			{
				_btnPOSClosing.Click -= value2;
			}
			_btnPOSClosing = value;
			if (_btnPOSClosing != null)
			{
				_btnPOSClosing.Click += value2;
			}
		}
	}

	internal virtual Label LabelTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelTotal = value;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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

	internal virtual Panel PanelProductsNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelProductsNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelProductsNew = value;
		}
	}

	internal virtual Panel PanelRightButtons
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelRightButtons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelRightButtons = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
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

	internal virtual Panel PanelLabelPG
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelLabelPG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelLabelPG = value;
		}
	}

	internal virtual Label LabelProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelProductGroup = value;
		}
	}

	internal virtual Panel PanelTableInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelTableInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelTableInfo = value;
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

	internal virtual Label Label
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label = value;
		}
	}

	internal virtual TextBox txtSearchProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSearchProducts_KeyDown;
			if (_txtSearchProducts != null)
			{
				_txtSearchProducts.KeyDown -= value2;
			}
			_txtSearchProducts = value;
			if (_txtSearchProducts != null)
			{
				_txtSearchProducts.KeyDown += value2;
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

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShopClosing_Click;
			if (_btnShopClosing != null)
			{
				_btnShopClosing.Click -= value2;
			}
			_btnShopClosing = value;
			if (_btnShopClosing != null)
			{
				_btnShopClosing.Click += value2;
			}
		}
	}

	internal virtual Label lblWaiter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWaiter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblWaiter_Click;
			if (_lblWaiter != null)
			{
				_lblWaiter.Click -= value2;
			}
			_lblWaiter = value;
			if (_lblWaiter != null)
			{
				_lblWaiter.Click += value2;
			}
		}
	}

	internal virtual Label txtWaiter
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWaiter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWaiter = value;
		}
	}

	internal virtual Label txtStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtStatus = value;
		}
	}

	internal virtual Label txtTableName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTableName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtTableName_Click;
			if (_txtTableName != null)
			{
				_txtTableName.Click -= value2;
			}
			_txtTableName = value;
			if (_txtTableName != null)
			{
				_txtTableName.Click += value2;
			}
		}
	}

	internal virtual Label txtCustomerName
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
			EventHandler value2 = Button1_Click_1;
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

	internal virtual Label lblVat
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblVat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblVat = value;
		}
	}

	internal virtual Label LblQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblQty = value;
		}
	}

	internal virtual Label lblDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscount = value;
		}
	}

	public frmPOS()
	{
		base.KeyDown += frmPOS_KeyDown;
		base.Load += frmPOS_Load;
		__ENCAddToList(this);
		RowCount = 0;
		InvoiceLevelDisc = 0.0;
		InvoiceLevelDiscValue = 0.0;
		InvoiceServiceCharges = 0.0;
		LineItemTotal = 0.0;
		SubTotal = 0.0;
		IsInvoiceLevelDiscPercentage = true;
		CashAmount = 0.0;
		CreditAmount = 0.0;
		pvtUnitDiscountRounding = 6;
		blnRefund = false;
		SaleReturnID = 0;
		IsMultiPayment = false;
		BalanceAmt = 0.0;
		PrintSaleId = 0;
		FP_Port = string.Empty;
		IsProvisionalBill = false;
		DiscountExist = true;
		blnBlockUnitDiscOnCustDisc = false;
		IsServiceChargesPercentage = true;
		ServiceCharges = 0.0;
		flatDiscount = 0.0;
		frmProductHelp = new frmPOSProductCodeHelp();
		PriceIncludesVATVal = 0;
		PriceIncludeVat = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
		RefundedSale = false;
		isSaleRefundAble = true;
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
		this.GrpMain = new System.Windows.Forms.GroupBox();
		this.PanelRightButtons = new System.Windows.Forms.Panel();
		this.btnShopClosing = new System.Windows.Forms.Button();
		this.BtnProvisionalBill = new System.Windows.Forms.Button();
		this.btnExchange = new System.Windows.Forms.Button();
		this.BtnSave = new System.Windows.Forms.Button();
		this.btnPOSClosing = new System.Windows.Forms.Button();
		this.btnManagerMenu = new System.Windows.Forms.Button();
		this.btnloadtables = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnParkedSales = new System.Windows.Forms.Button();
		this.btnRefund = new System.Windows.Forms.Button();
		this.GrpDetail = new System.Windows.Forms.GroupBox();
		this.PanelButtons = new System.Windows.Forms.Panel();
		this.btnPrint = new System.Windows.Forms.Button();
		this.btnPark = new System.Windows.Forms.Button();
		this.btnTendered = new System.Windows.Forms.Button();
		this.btnDiscount = new System.Windows.Forms.Button();
		this.btnServiceCharges = new System.Windows.Forms.Button();
		this.BtnRefunded = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.PanelProductsNew = new System.Windows.Forms.Panel();
		this.FlowLayoutPanelProducts = new System.Windows.Forms.FlowLayoutPanel();
		this.PanelTableInfo = new System.Windows.Forms.Panel();
		this.Button1 = new System.Windows.Forms.Button();
		this.txtWaiter = new System.Windows.Forms.Label();
		this.txtStatus = new System.Windows.Forms.Label();
		this.txtTableName = new System.Windows.Forms.Label();
		this.txtCustomerName = new System.Windows.Forms.Label();
		this.lblWaiter = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label = new System.Windows.Forms.Label();
		this.PanelDetail = new System.Windows.Forms.Panel();
		this.gridProducts = new System.Windows.Forms.DataGridView();
		this.PanelTotal = new System.Windows.Forms.Panel();
		this.lblDiscount = new System.Windows.Forms.Label();
		this.LblQty = new System.Windows.Forms.Label();
		this.lblVat = new System.Windows.Forms.Label();
		this.LabelTotal = new System.Windows.Forms.Label();
		this.LblServiceCharges = new System.Windows.Forms.Label();
		this.lblService = new System.Windows.Forms.Label();
		this.LabelDiscAmt = new System.Windows.Forms.Label();
		this.LabelDisc = new System.Windows.Forms.Label();
		this.lblTaxText = new System.Windows.Forms.Label();
		this.lblSubText = new System.Windows.Forms.Label();
		this.LblLineTotalText = new System.Windows.Forms.Label();
		this.lblNetTotal = new System.Windows.Forms.Label();
		this.lblTax = new System.Windows.Forms.Label();
		this.lblSub = new System.Windows.Forms.Label();
		this.lblLineTotal = new System.Windows.Forms.Label();
		this.PanelSearch = new System.Windows.Forms.Panel();
		this.PanelLeftSearch = new System.Windows.Forms.Panel();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnHome = new System.Windows.Forms.Button();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.btnOSK = new System.Windows.Forms.Button();
		this.PanelLabelPG = new System.Windows.Forms.Panel();
		this.LabelProductGroup = new System.Windows.Forms.Label();
		this.PanelRightSearch = new System.Windows.Forms.Panel();
		this.btnHelp = new System.Windows.Forms.Button();
		this.txtSearchProducts = new System.Windows.Forms.TextBox();
		this.PanelProducts = new System.Windows.Forms.Panel();
		this.PanelPark = new System.Windows.Forms.Panel();
		this.gridParkedSales = new System.Windows.Forms.DataGridView();
		this.btnBackPark = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.PanelHeader = new System.Windows.Forms.Panel();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnClose = new System.Windows.Forms.Button();
		this.PanelHeaderLabel = new System.Windows.Forms.Panel();
		this.LabelHeader = new System.Windows.Forms.Label();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.PrintTextControl = new System.Drawing.Printing.PrintDocument();
		this.PrintDialog1 = new System.Windows.Forms.PrintDialog();
		this.GrpMain.SuspendLayout();
		this.PanelRightButtons.SuspendLayout();
		this.GrpDetail.SuspendLayout();
		this.PanelButtons.SuspendLayout();
		this.PanelProductsNew.SuspendLayout();
		this.PanelTableInfo.SuspendLayout();
		this.PanelDetail.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.gridProducts).BeginInit();
		this.PanelTotal.SuspendLayout();
		this.PanelSearch.SuspendLayout();
		this.PanelLeftSearch.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.PanelLabelPG.SuspendLayout();
		this.PanelRightSearch.SuspendLayout();
		this.PanelProducts.SuspendLayout();
		this.PanelPark.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.gridParkedSales).BeginInit();
		this.PanelHeader.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.PanelHeaderLabel.SuspendLayout();
		this.SuspendLayout();
		this.GrpMain.Controls.Add(this.PanelRightButtons);
		this.GrpMain.Controls.Add(this.GrpDetail);
		this.GrpMain.Controls.Add(this.PanelHeader);
		this.GrpMain.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.GroupBox grpMain = this.GrpMain;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		grpMain.Location = location;
		this.GrpMain.Name = "GrpMain";
		System.Windows.Forms.GroupBox grpMain2 = this.GrpMain;
		System.Drawing.Size size = new System.Drawing.Size(1080, 681);
		grpMain2.Size = size;
		this.GrpMain.TabIndex = 1;
		this.GrpMain.TabStop = false;
		this.PanelRightButtons.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.PanelRightButtons.BackColor = System.Drawing.SystemColors.ControlDark;
		this.PanelRightButtons.Controls.Add(this.btnShopClosing);
		this.PanelRightButtons.Controls.Add(this.BtnProvisionalBill);
		this.PanelRightButtons.Controls.Add(this.btnExchange);
		this.PanelRightButtons.Controls.Add(this.BtnSave);
		this.PanelRightButtons.Controls.Add(this.btnPOSClosing);
		this.PanelRightButtons.Controls.Add(this.btnManagerMenu);
		this.PanelRightButtons.Controls.Add(this.btnloadtables);
		this.PanelRightButtons.Controls.Add(this.btnNew);
		this.PanelRightButtons.Controls.Add(this.btnParkedSales);
		this.PanelRightButtons.Controls.Add(this.btnRefund);
		System.Windows.Forms.Panel panelRightButtons = this.PanelRightButtons;
		location = new System.Drawing.Point(914, 140);
		panelRightButtons.Location = location;
		this.PanelRightButtons.Name = "PanelRightButtons";
		System.Windows.Forms.Panel panelRightButtons2 = this.PanelRightButtons;
		size = new System.Drawing.Size(165, 470);
		panelRightButtons2.Size = size;
		this.PanelRightButtons.TabIndex = 1;
		this.btnShopClosing.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnShopClosing.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnShopClosing.FlatAppearance.BorderSize = 0;
		this.btnShopClosing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnShopClosing.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnShopClosing.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Button button = this.btnShopClosing;
		location = new System.Drawing.Point(29, 311);
		button.Location = location;
		this.btnShopClosing.Name = "btnShopClosing";
		System.Windows.Forms.Button button2 = this.btnShopClosing;
		size = new System.Drawing.Size(111, 44);
		button2.Size = size;
		this.btnShopClosing.TabIndex = 10;
		this.ToolTip1.SetToolTip(this.btnShopClosing, "POS Closing");
		this.btnShopClosing.UseVisualStyleBackColor = false;
		this.BtnProvisionalBill.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.BtnProvisionalBill.BackColor = System.Drawing.SystemColors.Highlight;
		this.BtnProvisionalBill.FlatAppearance.BorderSize = 0;
		this.BtnProvisionalBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.BtnProvisionalBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnProvisionalBill.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Button btnProvisionalBill = this.BtnProvisionalBill;
		location = new System.Drawing.Point(29, 462);
		btnProvisionalBill.Location = location;
		this.BtnProvisionalBill.Name = "BtnProvisionalBill";
		System.Windows.Forms.Button btnProvisionalBill2 = this.BtnProvisionalBill;
		size = new System.Drawing.Size(111, 44);
		btnProvisionalBill2.Size = size;
		this.BtnProvisionalBill.TabIndex = 7;
		this.ToolTip1.SetToolTip(this.BtnProvisionalBill, "Provisional Bill");
		this.BtnProvisionalBill.UseVisualStyleBackColor = false;
		this.btnExchange.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnExchange.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnExchange.FlatAppearance.BorderSize = 0;
		this.btnExchange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnExchange.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnExchange.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button3 = this.btnExchange;
		location = new System.Drawing.Point(29, 161);
		button3.Location = location;
		this.btnExchange.Name = "btnExchange";
		System.Windows.Forms.Button button4 = this.btnExchange;
		size = new System.Drawing.Size(111, 44);
		button4.Size = size;
		this.btnExchange.TabIndex = 0;
		this.ToolTip1.SetToolTip(this.btnExchange, "Exchange Product");
		this.btnExchange.UseVisualStyleBackColor = false;
		this.BtnSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.BtnSave.BackColor = System.Drawing.SystemColors.Highlight;
		this.BtnSave.FlatAppearance.BorderSize = 0;
		this.BtnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.BtnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnSave.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Button btnSave = this.BtnSave;
		location = new System.Drawing.Point(29, 412);
		btnSave.Location = location;
		this.BtnSave.Name = "BtnSave";
		System.Windows.Forms.Button btnSave2 = this.BtnSave;
		size = new System.Drawing.Size(111, 44);
		btnSave2.Size = size;
		this.BtnSave.TabIndex = 6;
		this.ToolTip1.SetToolTip(this.BtnSave, "Kitchen Receipt");
		this.BtnSave.UseVisualStyleBackColor = false;
		this.btnPOSClosing.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnPOSClosing.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnPOSClosing.FlatAppearance.BorderSize = 0;
		this.btnPOSClosing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnPOSClosing.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnPOSClosing.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Button button5 = this.btnPOSClosing;
		location = new System.Drawing.Point(29, 261);
		button5.Location = location;
		this.btnPOSClosing.Name = "btnPOSClosing";
		System.Windows.Forms.Button button6 = this.btnPOSClosing;
		size = new System.Drawing.Size(111, 44);
		button6.Size = size;
		this.btnPOSClosing.TabIndex = 8;
		this.ToolTip1.SetToolTip(this.btnPOSClosing, "POS Closing");
		this.btnPOSClosing.UseVisualStyleBackColor = false;
		this.btnManagerMenu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnManagerMenu.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnManagerMenu.FlatAppearance.BorderSize = 0;
		this.btnManagerMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnManagerMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnManagerMenu.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Button button7 = this.btnManagerMenu;
		location = new System.Drawing.Point(29, 211);
		button7.Location = location;
		this.btnManagerMenu.Name = "btnManagerMenu";
		System.Windows.Forms.Button button8 = this.btnManagerMenu;
		size = new System.Drawing.Size(111, 44);
		button8.Size = size;
		this.btnManagerMenu.TabIndex = 9;
		this.ToolTip1.SetToolTip(this.btnManagerMenu, "Manager Menu");
		this.btnManagerMenu.UseVisualStyleBackColor = false;
		this.btnloadtables.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnloadtables.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnloadtables.FlatAppearance.BorderSize = 0;
		this.btnloadtables.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnloadtables.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnloadtables.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Button button9 = this.btnloadtables;
		location = new System.Drawing.Point(29, 362);
		button9.Location = location;
		this.btnloadtables.Name = "btnloadtables";
		System.Windows.Forms.Button button10 = this.btnloadtables;
		size = new System.Drawing.Size(111, 44);
		button10.Size = size;
		this.btnloadtables.TabIndex = 3;
		this.ToolTip1.SetToolTip(this.btnloadtables, "Choose Table");
		this.btnloadtables.UseVisualStyleBackColor = false;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnNew.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnNew.FlatAppearance.BorderSize = 0;
		this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnNew.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button11 = this.btnNew;
		location = new System.Drawing.Point(29, 11);
		button11.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button12 = this.btnNew;
		size = new System.Drawing.Size(111, 44);
		button12.Size = size;
		this.btnNew.TabIndex = 1;
		this.ToolTip1.SetToolTip(this.btnNew, "New");
		this.btnNew.UseVisualStyleBackColor = false;
		this.btnParkedSales.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnParkedSales.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnParkedSales.FlatAppearance.BorderSize = 0;
		this.btnParkedSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button13 = this.btnParkedSales;
		location = new System.Drawing.Point(29, 61);
		button13.Location = location;
		this.btnParkedSales.Name = "btnParkedSales";
		System.Windows.Forms.Button button14 = this.btnParkedSales;
		size = new System.Drawing.Size(111, 44);
		button14.Size = size;
		this.btnParkedSales.TabIndex = 2;
		this.ToolTip1.SetToolTip(this.btnParkedSales, "Held Sales");
		this.btnParkedSales.UseVisualStyleBackColor = false;
		this.btnRefund.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnRefund.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnRefund.FlatAppearance.BorderSize = 0;
		this.btnRefund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button15 = this.btnRefund;
		location = new System.Drawing.Point(29, 111);
		button15.Location = location;
		this.btnRefund.Name = "btnRefund";
		System.Windows.Forms.Button button16 = this.btnRefund;
		size = new System.Drawing.Size(111, 44);
		button16.Size = size;
		this.btnRefund.TabIndex = 5;
		this.ToolTip1.SetToolTip(this.btnRefund, "Search Receipt");
		this.btnRefund.UseVisualStyleBackColor = false;
		this.GrpDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GrpDetail.Controls.Add(this.PanelButtons);
		this.GrpDetail.Controls.Add(this.PanelProductsNew);
		this.GrpDetail.Controls.Add(this.PanelTableInfo);
		this.GrpDetail.Controls.Add(this.PanelDetail);
		this.GrpDetail.Controls.Add(this.PanelTotal);
		this.GrpDetail.Controls.Add(this.PanelSearch);
		this.GrpDetail.Controls.Add(this.PanelProducts);
		System.Windows.Forms.GroupBox grpDetail = this.GrpDetail;
		location = new System.Drawing.Point(0, 74);
		grpDetail.Location = location;
		this.GrpDetail.Name = "GrpDetail";
		System.Windows.Forms.GroupBox grpDetail2 = this.GrpDetail;
		size = new System.Drawing.Size(1080, 601);
		grpDetail2.Size = size;
		this.GrpDetail.TabIndex = 1;
		this.GrpDetail.TabStop = false;
		this.PanelButtons.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.PanelButtons.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
		this.PanelButtons.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelButtons.Controls.Add(this.btnPrint);
		this.PanelButtons.Controls.Add(this.btnPark);
		this.PanelButtons.Controls.Add(this.btnTendered);
		this.PanelButtons.Controls.Add(this.btnDiscount);
		this.PanelButtons.Controls.Add(this.btnServiceCharges);
		this.PanelButtons.Controls.Add(this.BtnRefunded);
		this.PanelButtons.Controls.Add(this.btnDelete);
		System.Windows.Forms.Panel panelButtons = this.PanelButtons;
		location = new System.Drawing.Point(391, 535);
		panelButtons.Location = location;
		this.PanelButtons.Name = "PanelButtons";
		System.Windows.Forms.Panel panelButtons2 = this.PanelButtons;
		size = new System.Drawing.Size(689, 67);
		panelButtons2.Size = size;
		this.PanelButtons.TabIndex = 3;
		this.btnPrint.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Button button17 = this.btnPrint;
		location = new System.Drawing.Point(625, 8);
		button17.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button18 = this.btnPrint;
		size = new System.Drawing.Size(46, 46);
		button18.Size = size;
		this.btnPrint.TabIndex = 21;
		this.ToolTip1.SetToolTip(this.btnPrint, "Print");
		this.btnPrint.UseVisualStyleBackColor = false;
		this.btnPrint.Visible = false;
		this.btnPark.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.btnPark.FlatAppearance.BorderSize = 0;
		this.btnPark.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button19 = this.btnPark;
		location = new System.Drawing.Point(435, 10);
		button19.Location = location;
		this.btnPark.Name = "btnPark";
		System.Windows.Forms.Button button20 = this.btnPark;
		size = new System.Drawing.Size(111, 44);
		button20.Size = size;
		this.btnPark.TabIndex = 7;
		this.ToolTip1.SetToolTip(this.btnPark, "Hold Sale");
		this.btnPark.UseVisualStyleBackColor = false;
		this.btnTendered.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.btnTendered.FlatAppearance.BorderSize = 0;
		this.btnTendered.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button21 = this.btnTendered;
		location = new System.Drawing.Point(553, 10);
		button21.Location = location;
		this.btnTendered.Name = "btnTendered";
		System.Windows.Forms.Button button22 = this.btnTendered;
		size = new System.Drawing.Size(111, 44);
		button22.Size = size;
		this.btnTendered.TabIndex = 9;
		this.ToolTip1.SetToolTip(this.btnTendered, "Payment");
		this.btnTendered.UseVisualStyleBackColor = false;
		this.btnDiscount.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.btnDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDiscount.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Button button23 = this.btnDiscount;
		location = new System.Drawing.Point(318, 10);
		button23.Location = location;
		this.btnDiscount.Name = "btnDiscount";
		System.Windows.Forms.Button button24 = this.btnDiscount;
		size = new System.Drawing.Size(111, 44);
		button24.Size = size;
		this.btnDiscount.TabIndex = 6;
		this.ToolTip1.SetToolTip(this.btnDiscount, "Apply Discount");
		this.btnDiscount.UseVisualStyleBackColor = false;
		this.btnServiceCharges.BackColor = System.Drawing.SystemColors.InactiveCaption;
		this.btnServiceCharges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnServiceCharges.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnServiceCharges.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
		System.Windows.Forms.Button button25 = this.btnServiceCharges;
		location = new System.Drawing.Point(201, 10);
		button25.Location = location;
		this.btnServiceCharges.Name = "btnServiceCharges";
		System.Windows.Forms.Button button26 = this.btnServiceCharges;
		size = new System.Drawing.Size(111, 44);
		button26.Size = size;
		this.btnServiceCharges.TabIndex = 16;
		this.ToolTip1.SetToolTip(this.btnServiceCharges, "Apply Service Charges");
		this.btnServiceCharges.UseVisualStyleBackColor = false;
		this.BtnRefunded.FlatAppearance.BorderSize = 0;
		this.BtnRefunded.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button btnRefunded = this.BtnRefunded;
		location = new System.Drawing.Point(323, 8);
		btnRefunded.Location = location;
		this.BtnRefunded.Name = "BtnRefunded";
		System.Windows.Forms.Button btnRefunded2 = this.BtnRefunded;
		size = new System.Drawing.Size(287, 46);
		btnRefunded2.Size = size;
		this.BtnRefunded.TabIndex = 15;
		this.ToolTip1.SetToolTip(this.BtnRefunded, "Refund");
		this.BtnRefunded.UseVisualStyleBackColor = true;
		this.BtnRefunded.Visible = false;
		this.btnDelete.FlatAppearance.BorderSize = 0;
		this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button27 = this.btnDelete;
		location = new System.Drawing.Point(27, 9);
		button27.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button28 = this.btnDelete;
		size = new System.Drawing.Size(287, 46);
		button28.Size = size;
		this.btnDelete.TabIndex = 19;
		this.ToolTip1.SetToolTip(this.btnDelete, "Delete");
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnDelete.Visible = false;
		this.PanelProductsNew.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.PanelProductsNew.BackColor = System.Drawing.SystemColors.ControlDark;
		this.PanelProductsNew.Controls.Add(this.FlowLayoutPanelProducts);
		System.Windows.Forms.Panel panelProductsNew = this.PanelProductsNew;
		location = new System.Drawing.Point(391, 66);
		panelProductsNew.Location = location;
		this.PanelProductsNew.Name = "PanelProductsNew";
		System.Windows.Forms.Panel panelProductsNew2 = this.PanelProductsNew;
		size = new System.Drawing.Size(530, 472);
		panelProductsNew2.Size = size;
		this.PanelProductsNew.TabIndex = 4;
		this.FlowLayoutPanelProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.FlowLayoutPanelProducts.BackColor = System.Drawing.SystemColors.ControlDark;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanelProducts = this.FlowLayoutPanelProducts;
		location = new System.Drawing.Point(3, 3);
		flowLayoutPanelProducts.Location = location;
		this.FlowLayoutPanelProducts.Name = "FlowLayoutPanelProducts";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanelProducts2 = this.FlowLayoutPanelProducts;
		size = new System.Drawing.Size(530, 466);
		flowLayoutPanelProducts2.Size = size;
		this.FlowLayoutPanelProducts.TabIndex = 1;
		this.PanelTableInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.PanelTableInfo.BackColor = System.Drawing.SystemColors.Control;
		this.PanelTableInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelTableInfo.Controls.Add(this.Button1);
		this.PanelTableInfo.Controls.Add(this.txtWaiter);
		this.PanelTableInfo.Controls.Add(this.txtStatus);
		this.PanelTableInfo.Controls.Add(this.txtTableName);
		this.PanelTableInfo.Controls.Add(this.txtCustomerName);
		this.PanelTableInfo.Controls.Add(this.lblWaiter);
		this.PanelTableInfo.Controls.Add(this.Label3);
		this.PanelTableInfo.Controls.Add(this.Label2);
		this.PanelTableInfo.Controls.Add(this.Label);
		System.Windows.Forms.Panel panelTableInfo = this.PanelTableInfo;
		location = new System.Drawing.Point(0, 535);
		panelTableInfo.Location = location;
		this.PanelTableInfo.Name = "PanelTableInfo";
		System.Windows.Forms.Panel panelTableInfo2 = this.PanelTableInfo;
		size = new System.Drawing.Size(391, 67);
		panelTableInfo2.Size = size;
		this.PanelTableInfo.TabIndex = 5;
		this.Button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.Button1.BackColor = System.Drawing.SystemColors.Highlight;
		this.Button1.FlatAppearance.BorderSize = 0;
		this.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Button1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button29 = this.Button1;
		location = new System.Drawing.Point(338, 12);
		button29.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button30 = this.Button1;
		size = new System.Drawing.Size(39, 44);
		button30.Size = size;
		this.Button1.TabIndex = 32;
		this.ToolTip1.SetToolTip(this.Button1, "Add Waiter");
		this.Button1.UseVisualStyleBackColor = false;
		this.txtWaiter.AutoSize = true;
		this.txtWaiter.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.txtWaiter.ForeColor = System.Drawing.SystemColors.HighlightText;
		System.Windows.Forms.Label label = this.txtWaiter;
		location = new System.Drawing.Point(446, 38);
		label.Location = location;
		this.txtWaiter.Name = "txtWaiter";
		System.Windows.Forms.Label label2 = this.txtWaiter;
		size = new System.Drawing.Size(0, 16);
		label2.Size = size;
		this.txtWaiter.TabIndex = 31;
		this.txtStatus.AutoSize = true;
		this.txtStatus.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.txtStatus.ForeColor = System.Drawing.SystemColors.HighlightText;
		System.Windows.Forms.Label label3 = this.txtStatus;
		location = new System.Drawing.Point(438, 10);
		label3.Location = location;
		this.txtStatus.Name = "txtStatus";
		System.Windows.Forms.Label label4 = this.txtStatus;
		size = new System.Drawing.Size(0, 16);
		label4.Size = size;
		this.txtStatus.TabIndex = 31;
		this.txtTableName.AutoSize = true;
		this.txtTableName.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.txtTableName.ForeColor = System.Drawing.SystemColors.HighlightText;
		System.Windows.Forms.Label label5 = this.txtTableName;
		location = new System.Drawing.Point(87, 38);
		label5.Location = location;
		this.txtTableName.Name = "txtTableName";
		System.Windows.Forms.Label label6 = this.txtTableName;
		size = new System.Drawing.Size(0, 16);
		label6.Size = size;
		this.txtTableName.TabIndex = 31;
		this.txtCustomerName.AutoSize = true;
		this.txtCustomerName.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCustomerName.ForeColor = System.Drawing.SystemColors.HighlightText;
		System.Windows.Forms.Label label7 = this.txtCustomerName;
		location = new System.Drawing.Point(87, 9);
		label7.Location = location;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.Label label8 = this.txtCustomerName;
		size = new System.Drawing.Size(0, 16);
		label8.Size = size;
		this.txtCustomerName.TabIndex = 31;
		this.lblWaiter.AutoSize = true;
		this.lblWaiter.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWaiter.ForeColor = System.Drawing.SystemColors.Info;
		System.Windows.Forms.Label label9 = this.lblWaiter;
		location = new System.Drawing.Point(352, 38);
		label9.Location = location;
		this.lblWaiter.Name = "lblWaiter";
		System.Windows.Forms.Label label10 = this.lblWaiter;
		size = new System.Drawing.Size(95, 16);
		label10.Size = size;
		this.lblWaiter.TabIndex = 30;
		this.lblWaiter.Text = "Waiter Name :";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Info;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(350, 10);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(92, 16);
		label12.Size = size;
		this.Label3.TabIndex = 30;
		this.Label3.Text = "Table Status :";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Info;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(11, 38);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(50, 16);
		label14.Size = size;
		this.Label2.TabIndex = 29;
		this.Label2.Text = "Table :";
		this.Label.AutoSize = true;
		this.Label.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.Label.ForeColor = System.Drawing.SystemColors.Info;
		System.Windows.Forms.Label label15 = this.Label;
		location = new System.Drawing.Point(11, 10);
		label15.Location = location;
		this.Label.Name = "Label";
		System.Windows.Forms.Label label16 = this.Label;
		size = new System.Drawing.Size(75, 16);
		label16.Size = size;
		this.Label.TabIndex = 28;
		this.Label.Text = "Customer :";
		this.PanelDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.PanelDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelDetail.Controls.Add(this.gridProducts);
		System.Windows.Forms.Panel panelDetail = this.PanelDetail;
		location = new System.Drawing.Point(0, 0);
		panelDetail.Location = location;
		this.PanelDetail.Name = "PanelDetail";
		System.Windows.Forms.Panel panelDetail2 = this.PanelDetail;
		size = new System.Drawing.Size(389, 408);
		panelDetail2.Size = size;
		this.PanelDetail.TabIndex = 1;
		this.gridProducts.AllowUserToAddRows = false;
		this.gridProducts.AllowUserToResizeColumns = false;
		this.gridProducts.AllowUserToResizeRows = false;
		this.gridProducts.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.gridProducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.gridProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.gridProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.gridProducts.ColumnHeadersVisible = false;
		this.gridProducts.Dock = System.Windows.Forms.DockStyle.Fill;
		this.gridProducts.EnableHeadersVisualStyles = false;
		System.Windows.Forms.DataGridView dataGridView = this.gridProducts;
		location = new System.Drawing.Point(0, 0);
		dataGridView.Location = location;
		this.gridProducts.Name = "gridProducts";
		this.gridProducts.RowHeadersVisible = false;
		this.gridProducts.RowTemplate.Height = 50;
		this.gridProducts.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.gridProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView2 = this.gridProducts;
		size = new System.Drawing.Size(387, 406);
		dataGridView2.Size = size;
		this.gridProducts.TabIndex = 0;
		this.PanelTotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.PanelTotal.BackColor = System.Drawing.SystemColors.Control;
		this.PanelTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelTotal.Controls.Add(this.lblDiscount);
		this.PanelTotal.Controls.Add(this.LblQty);
		this.PanelTotal.Controls.Add(this.lblVat);
		this.PanelTotal.Controls.Add(this.LabelTotal);
		this.PanelTotal.Controls.Add(this.LblServiceCharges);
		this.PanelTotal.Controls.Add(this.lblService);
		this.PanelTotal.Controls.Add(this.LabelDiscAmt);
		this.PanelTotal.Controls.Add(this.LabelDisc);
		this.PanelTotal.Controls.Add(this.lblTaxText);
		this.PanelTotal.Controls.Add(this.lblSubText);
		this.PanelTotal.Controls.Add(this.LblLineTotalText);
		this.PanelTotal.Controls.Add(this.lblNetTotal);
		this.PanelTotal.Controls.Add(this.lblTax);
		this.PanelTotal.Controls.Add(this.lblSub);
		this.PanelTotal.Controls.Add(this.lblLineTotal);
		System.Windows.Forms.Panel panelTotal = this.PanelTotal;
		location = new System.Drawing.Point(0, 410);
		panelTotal.Location = location;
		this.PanelTotal.Name = "PanelTotal";
		System.Windows.Forms.Panel panelTotal2 = this.PanelTotal;
		size = new System.Drawing.Size(391, 126);
		panelTotal2.Size = size;
		this.PanelTotal.TabIndex = 2;
		this.lblDiscount.AutoSize = true;
		this.lblDiscount.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label17 = this.lblDiscount;
		location = new System.Drawing.Point(184, 48);
		label17.Location = location;
		this.lblDiscount.Name = "lblDiscount";
		System.Windows.Forms.Label label18 = this.lblDiscount;
		size = new System.Drawing.Size(49, 13);
		label18.Size = size;
		this.lblDiscount.TabIndex = 23;
		this.lblDiscount.Text = "Discount";
		this.LblQty.AutoSize = true;
		this.LblQty.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label lblQty = this.LblQty;
		location = new System.Drawing.Point(184, 7);
		lblQty.Location = location;
		this.LblQty.Name = "LblQty";
		System.Windows.Forms.Label lblQty2 = this.LblQty;
		size = new System.Drawing.Size(23, 13);
		lblQty2.Size = size;
		this.LblQty.TabIndex = 22;
		this.LblQty.Text = "Qty";
		this.LblQty.Visible = false;
		this.lblVat.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblVat;
		location = new System.Drawing.Point(7, 103);
		label19.Location = location;
		this.lblVat.Name = "lblVat";
		System.Windows.Forms.Label label20 = this.lblVat;
		size = new System.Drawing.Size(189, 13);
		label20.Size = size;
		this.lblVat.TabIndex = 21;
		this.lblVat.Text = "(GST is already included in items price)";
		this.LabelTotal.AutoSize = true;
		this.LabelTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelTotal.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label labelTotal = this.LabelTotal;
		location = new System.Drawing.Point(3, 70);
		labelTotal.Location = location;
		this.LabelTotal.Name = "LabelTotal";
		System.Windows.Forms.Label labelTotal2 = this.LabelTotal;
		size = new System.Drawing.Size(80, 31);
		labelTotal2.Size = size;
		this.LabelTotal.TabIndex = 20;
		this.LabelTotal.Text = "Total";
		this.LblServiceCharges.AutoSize = true;
		this.LblServiceCharges.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LblServiceCharges.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label lblServiceCharges = this.LblServiceCharges;
		location = new System.Drawing.Point(260, 48);
		lblServiceCharges.Location = location;
		this.LblServiceCharges.Name = "LblServiceCharges";
		System.Windows.Forms.Label lblServiceCharges2 = this.LblServiceCharges;
		size = new System.Drawing.Size(125, 20);
		lblServiceCharges2.Size = size;
		this.LblServiceCharges.TabIndex = 18;
		this.LblServiceCharges.Text = "Service Charges";
		this.LblServiceCharges.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LblServiceCharges.Visible = false;
		this.lblService.AutoSize = true;
		this.lblService.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label21 = this.lblService;
		location = new System.Drawing.Point(260, 18);
		label21.Location = location;
		this.lblService.Name = "lblService";
		System.Windows.Forms.Label label22 = this.lblService;
		size = new System.Drawing.Size(85, 13);
		label22.Size = size;
		this.lblService.TabIndex = 17;
		this.lblService.Text = "Service Charges";
		this.lblService.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblService.Visible = false;
		this.LabelDiscAmt.AutoSize = true;
		this.LabelDiscAmt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelDiscAmt.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label labelDiscAmt = this.LabelDiscAmt;
		location = new System.Drawing.Point(351, 48);
		labelDiscAmt.Location = location;
		this.LabelDiscAmt.Name = "LabelDiscAmt";
		System.Windows.Forms.Label labelDiscAmt2 = this.LabelDiscAmt;
		size = new System.Drawing.Size(72, 20);
		labelDiscAmt2.Size = size;
		this.LabelDiscAmt.TabIndex = 14;
		this.LabelDiscAmt.Text = "Discount";
		this.LabelDiscAmt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LabelDiscAmt.Visible = false;
		this.LabelDisc.AutoSize = true;
		this.LabelDisc.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label labelDisc = this.LabelDisc;
		location = new System.Drawing.Point(351, 18);
		labelDisc.Location = location;
		this.LabelDisc.Name = "LabelDisc";
		System.Windows.Forms.Label labelDisc2 = this.LabelDisc;
		size = new System.Drawing.Size(49, 13);
		labelDisc2.Size = size;
		this.LabelDisc.TabIndex = 13;
		this.LabelDisc.Text = "Discount";
		this.LabelDisc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.LabelDisc.Visible = false;
		this.lblTaxText.AutoSize = true;
		this.lblTaxText.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label23 = this.lblTaxText;
		location = new System.Drawing.Point(107, 32);
		label23.Location = location;
		this.lblTaxText.Name = "lblTaxText";
		System.Windows.Forms.Label label24 = this.lblTaxText;
		size = new System.Drawing.Size(25, 13);
		label24.Size = size;
		this.lblTaxText.TabIndex = 12;
		this.lblTaxText.Text = "Tax";
		this.lblTaxText.Visible = false;
		this.lblSubText.AutoSize = true;
		this.lblSubText.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label25 = this.lblSubText;
		location = new System.Drawing.Point(107, 54);
		label25.Location = location;
		this.lblSubText.Name = "lblSubText";
		System.Windows.Forms.Label label26 = this.lblSubText;
		size = new System.Drawing.Size(26, 13);
		label26.Size = size;
		this.lblSubText.TabIndex = 11;
		this.lblSubText.Text = "Sub";
		this.lblSubText.Visible = false;
		this.LblLineTotalText.AutoSize = true;
		this.LblLineTotalText.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label lblLineTotalText = this.LblLineTotalText;
		location = new System.Drawing.Point(107, 8);
		lblLineTotalText.Location = location;
		this.LblLineTotalText.Name = "LblLineTotalText";
		System.Windows.Forms.Label lblLineTotalText2 = this.LblLineTotalText;
		size = new System.Drawing.Size(54, 13);
		lblLineTotalText2.Size = size;
		this.LblLineTotalText.TabIndex = 10;
		this.LblLineTotalText.Text = "Line Total";
		this.LblLineTotalText.Visible = false;
		this.lblNetTotal.AutoSize = true;
		this.lblNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNetTotal.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label27 = this.lblNetTotal;
		location = new System.Drawing.Point(518, 0);
		label27.Location = location;
		this.lblNetTotal.Name = "lblNetTotal";
		System.Windows.Forms.Label label28 = this.lblNetTotal;
		size = new System.Drawing.Size(145, 31);
		label28.Size = size;
		this.lblNetTotal.TabIndex = 3;
		this.lblNetTotal.Text = "lblNetTotal";
		this.lblNetTotal.Visible = false;
		this.lblTax.AutoSize = true;
		this.lblTax.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label29 = this.lblTax;
		location = new System.Drawing.Point(7, 32);
		label29.Location = location;
		this.lblTax.Name = "lblTax";
		System.Windows.Forms.Label label30 = this.lblTax;
		size = new System.Drawing.Size(25, 13);
		label30.Size = size;
		this.lblTax.TabIndex = 2;
		this.lblTax.Text = "Tax";
		this.lblTax.Visible = false;
		this.lblSub.AutoSize = true;
		this.lblSub.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSub.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label31 = this.lblSub;
		location = new System.Drawing.Point(7, 54);
		label31.Location = location;
		this.lblSub.Name = "lblSub";
		System.Windows.Forms.Label label32 = this.lblSub;
		size = new System.Drawing.Size(62, 13);
		label32.Size = size;
		this.lblSub.TabIndex = 1;
		this.lblSub.Text = "Sub Total";
		this.lblSub.Visible = false;
		this.lblLineTotal.AutoSize = true;
		this.lblLineTotal.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label33 = this.lblLineTotal;
		location = new System.Drawing.Point(7, 8);
		label33.Location = location;
		this.lblLineTotal.Name = "lblLineTotal";
		System.Windows.Forms.Label label34 = this.lblLineTotal;
		size = new System.Drawing.Size(61, 13);
		label34.Size = size;
		this.lblLineTotal.TabIndex = 0;
		this.lblLineTotal.Text = "Gross Total";
		this.lblLineTotal.Visible = false;
		this.PanelSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.PanelSearch.BackColor = System.Drawing.Color.Transparent;
		this.PanelSearch.Controls.Add(this.PanelLeftSearch);
		this.PanelSearch.Controls.Add(this.PanelRightSearch);
		System.Windows.Forms.Panel panelSearch = this.PanelSearch;
		location = new System.Drawing.Point(390, -2);
		panelSearch.Location = location;
		this.PanelSearch.Name = "PanelSearch";
		System.Windows.Forms.Panel panelSearch2 = this.PanelSearch;
		size = new System.Drawing.Size(690, 70);
		panelSearch2.Size = size;
		this.PanelSearch.TabIndex = 0;
		this.PanelLeftSearch.BackColor = System.Drawing.Color.Transparent;
		this.PanelLeftSearch.Controls.Add(this.FlowLayoutPanel1);
		this.PanelLeftSearch.Dock = System.Windows.Forms.DockStyle.Left;
		System.Windows.Forms.Panel panelLeftSearch = this.PanelLeftSearch;
		location = new System.Drawing.Point(0, 0);
		panelLeftSearch.Location = location;
		this.PanelLeftSearch.Name = "PanelLeftSearch";
		System.Windows.Forms.Panel panelLeftSearch2 = this.PanelLeftSearch;
		size = new System.Drawing.Size(297, 70);
		panelLeftSearch2.Size = size;
		this.PanelLeftSearch.TabIndex = 3;
		this.FlowLayoutPanel1.Controls.Add(this.Panel3);
		this.FlowLayoutPanel1.Controls.Add(this.Panel4);
		this.FlowLayoutPanel1.Controls.Add(this.PanelLabelPG);
		this.FlowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(0, 0);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(370, 70);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 4;
		this.Panel3.Controls.Add(this.btnHome);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(3, 3);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(61, 67);
		panel2.Size = size;
		this.Panel3.TabIndex = 1;
		this.btnHome.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnHome.FlatAppearance.BorderSize = 0;
		this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button31 = this.btnHome;
		location = new System.Drawing.Point(4, 10);
		button31.Location = location;
		this.btnHome.Name = "btnHome";
		System.Windows.Forms.Button button32 = this.btnHome;
		size = new System.Drawing.Size(46, 47);
		button32.Size = size;
		this.btnHome.TabIndex = 6;
		this.ToolTip1.SetToolTip(this.btnHome, "Home");
		this.btnHome.UseVisualStyleBackColor = true;
		this.Panel4.Controls.Add(this.btnOSK);
		this.Panel4.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Panel panel3 = this.Panel4;
		location = new System.Drawing.Point(70, 3);
		panel3.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel4 = this.Panel4;
		size = new System.Drawing.Size(61, 67);
		panel4.Size = size;
		this.Panel4.TabIndex = 2;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOSK.FlatAppearance.BorderSize = 0;
		this.btnOSK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button33 = this.btnOSK;
		location = new System.Drawing.Point(5, 10);
		button33.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button34 = this.btnOSK;
		size = new System.Drawing.Size(46, 47);
		button34.Size = size;
		this.btnOSK.TabIndex = 7;
		this.ToolTip1.SetToolTip(this.btnOSK, "Display On-Screen Keyboard");
		this.btnOSK.UseVisualStyleBackColor = true;
		this.PanelLabelPG.AutoSize = true;
		this.PanelLabelPG.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.PanelLabelPG.Controls.Add(this.LabelProductGroup);
		this.PanelLabelPG.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.Panel panelLabelPG = this.PanelLabelPG;
		location = new System.Drawing.Point(137, 3);
		panelLabelPG.Location = location;
		this.PanelLabelPG.Name = "PanelLabelPG";
		System.Windows.Forms.Panel panelLabelPG2 = this.PanelLabelPG;
		size = new System.Drawing.Size(10, 67);
		panelLabelPG2.Size = size;
		this.PanelLabelPG.TabIndex = 3;
		this.LabelProductGroup.AutoSize = true;
		this.LabelProductGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LabelProductGroup.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label labelProductGroup = this.LabelProductGroup;
		location = new System.Drawing.Point(7, 22);
		labelProductGroup.Location = location;
		this.LabelProductGroup.Name = "LabelProductGroup";
		System.Windows.Forms.Label labelProductGroup2 = this.LabelProductGroup;
		size = new System.Drawing.Size(0, 24);
		labelProductGroup2.Size = size;
		this.LabelProductGroup.TabIndex = 1;
		this.PanelRightSearch.BackColor = System.Drawing.Color.Transparent;
		this.PanelRightSearch.Controls.Add(this.btnHelp);
		this.PanelRightSearch.Controls.Add(this.txtSearchProducts);
		this.PanelRightSearch.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Panel panelRightSearch = this.PanelRightSearch;
		location = new System.Drawing.Point(315, 0);
		panelRightSearch.Location = location;
		this.PanelRightSearch.Name = "PanelRightSearch";
		System.Windows.Forms.Panel panelRightSearch2 = this.PanelRightSearch;
		size = new System.Drawing.Size(375, 70);
		panelRightSearch2.Size = size;
		this.PanelRightSearch.TabIndex = 2;
		System.Windows.Forms.Button button35 = this.btnHelp;
		location = new System.Drawing.Point(321, 14);
		button35.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button36 = this.btnHelp;
		size = new System.Drawing.Size(51, 35);
		button36.Size = size;
		this.btnHelp.TabIndex = 4;
		this.ToolTip1.SetToolTip(this.btnHelp, "Press F1");
		this.btnHelp.UseVisualStyleBackColor = true;
		this.txtSearchProducts.Font = new System.Drawing.Font("Century Gothic", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSearchProducts.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.TextBox textBox = this.txtSearchProducts;
		location = new System.Drawing.Point(3, 14);
		textBox.Location = location;
		this.txtSearchProducts.Name = "txtSearchProducts";
		System.Windows.Forms.TextBox textBox2 = this.txtSearchProducts;
		size = new System.Drawing.Size(312, 35);
		textBox2.Size = size;
		this.txtSearchProducts.TabIndex = 0;
		this.PanelProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.PanelProducts.Controls.Add(this.PanelPark);
		System.Windows.Forms.Panel panelProducts = this.PanelProducts;
		location = new System.Drawing.Point(-2, 0);
		panelProducts.Location = location;
		this.PanelProducts.Name = "PanelProducts";
		System.Windows.Forms.Panel panelProducts2 = this.PanelProducts;
		size = new System.Drawing.Size(387, 535);
		panelProducts2.Size = size;
		this.PanelProducts.TabIndex = 0;
		this.PanelPark.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.PanelPark.Controls.Add(this.gridParkedSales);
		this.PanelPark.Controls.Add(this.btnBackPark);
		this.PanelPark.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panelPark = this.PanelPark;
		location = new System.Drawing.Point(0, 0);
		panelPark.Location = location;
		this.PanelPark.Name = "PanelPark";
		System.Windows.Forms.Panel panelPark2 = this.PanelPark;
		size = new System.Drawing.Size(910, 613);
		panelPark2.Size = size;
		this.PanelPark.TabIndex = 0;
		this.PanelPark.Visible = false;
		this.gridParkedSales.AllowUserToAddRows = false;
		this.gridParkedSales.AllowUserToDeleteRows = false;
		this.gridParkedSales.AllowUserToResizeColumns = false;
		this.gridParkedSales.AllowUserToResizeRows = false;
		this.gridParkedSales.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.gridParkedSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this.gridParkedSales.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.gridParkedSales.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.gridParkedSales.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.gridParkedSales.ColumnHeadersHeight = 20;
		this.gridParkedSales.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.DataGridView dataGridView3 = this.gridParkedSales;
		location = new System.Drawing.Point(26, 76);
		dataGridView3.Location = location;
		this.gridParkedSales.Name = "gridParkedSales";
		this.gridParkedSales.RowHeadersVisible = false;
		this.gridParkedSales.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.gridParkedSales.RowTemplate.Height = 50;
		this.gridParkedSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.gridParkedSales;
		size = new System.Drawing.Size(877, 518);
		dataGridView4.Size = size;
		this.gridParkedSales.TabIndex = 2;
		this.btnBackPark.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button37 = this.btnBackPark;
		location = new System.Drawing.Point(26, 12);
		button37.Location = location;
		this.btnBackPark.Name = "btnBackPark";
		System.Windows.Forms.Button button38 = this.btnBackPark;
		size = new System.Drawing.Size(46, 47);
		button38.Size = size;
		this.btnBackPark.TabIndex = 0;
		this.ToolTip1.SetToolTip(this.btnBackPark, "Home");
		this.btnBackPark.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label35 = this.Label1;
		location = new System.Drawing.Point(80, 29);
		label35.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label36 = this.Label1;
		size = new System.Drawing.Size(101, 24);
		label36.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Held Sales";
		this.PanelHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.PanelHeader.Controls.Add(this.Panel1);
		this.PanelHeader.Controls.Add(this.PanelHeaderLabel);
		System.Windows.Forms.Panel panelHeader = this.PanelHeader;
		location = new System.Drawing.Point(-2, 10);
		panelHeader.Location = location;
		this.PanelHeader.Name = "PanelHeader";
		System.Windows.Forms.Panel panelHeader2 = this.PanelHeader;
		size = new System.Drawing.Size(1082, 66);
		panelHeader2.Size = size;
		this.PanelHeader.TabIndex = 2;
		this.Panel1.Controls.Add(this.btnClose);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(5, 0);
		panel5.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel6 = this.Panel1;
		size = new System.Drawing.Size(1077, 66);
		panel6.Size = size;
		this.Panel1.TabIndex = 0;
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnClose.FlatAppearance.BorderSize = 0;
		this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button39 = this.btnClose;
		location = new System.Drawing.Point(1029, 8);
		button39.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button40 = this.btnClose;
		size = new System.Drawing.Size(45, 44);
		button40.Size = size;
		this.btnClose.TabIndex = 0;
		this.ToolTip1.SetToolTip(this.btnClose, "Exit");
		this.btnClose.UseVisualStyleBackColor = false;
		this.PanelHeaderLabel.Controls.Add(this.LabelHeader);
		this.PanelHeaderLabel.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Panel panelHeaderLabel = this.PanelHeaderLabel;
		location = new System.Drawing.Point(3, 0);
		panelHeaderLabel.Location = location;
		this.PanelHeaderLabel.Name = "PanelHeaderLabel";
		System.Windows.Forms.Panel panelHeaderLabel2 = this.PanelHeaderLabel;
		size = new System.Drawing.Size(209, 66);
		panelHeaderLabel2.Size = size;
		this.PanelHeaderLabel.TabIndex = 0;
		this.LabelHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.LabelHeader.AutoSize = true;
		this.LabelHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 24f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label labelHeader = this.LabelHeader;
		location = new System.Drawing.Point(4, 8);
		labelHeader.Location = location;
		this.LabelHeader.Name = "LabelHeader";
		System.Windows.Forms.Label labelHeader2 = this.LabelHeader;
		size = new System.Drawing.Size(186, 44);
		labelHeader2.Size = size;
		this.LabelHeader.TabIndex = 0;
		this.LabelHeader.Text = "Touch POS";
		this.LabelHeader.UseCompatibleTextRendering = true;
		this.PrintTextControl.DocumentName = "Invoice Text Print";
		this.PrintDialog1.UseEXDialog = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Control;
		size = new System.Drawing.Size(1080, 681);
		this.ClientSize = size;
		this.Controls.Add(this.GrpMain);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.IsMdiContainer = true;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPOS";
		this.ShowInTaskbar = false;
		this.Text = "POS";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GrpMain.ResumeLayout(false);
		this.PanelRightButtons.ResumeLayout(false);
		this.GrpDetail.ResumeLayout(false);
		this.PanelButtons.ResumeLayout(false);
		this.PanelProductsNew.ResumeLayout(false);
		this.PanelTableInfo.ResumeLayout(false);
		this.PanelTableInfo.PerformLayout();
		this.PanelDetail.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.gridProducts).EndInit();
		this.PanelTotal.ResumeLayout(false);
		this.PanelTotal.PerformLayout();
		this.PanelSearch.ResumeLayout(false);
		this.PanelLeftSearch.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel4.ResumeLayout(false);
		this.PanelLabelPG.ResumeLayout(false);
		this.PanelLabelPG.PerformLayout();
		this.PanelRightSearch.ResumeLayout(false);
		this.PanelRightSearch.PerformLayout();
		this.PanelProducts.ResumeLayout(false);
		this.PanelPark.ResumeLayout(false);
		this.PanelPark.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.gridParkedSales).EndInit();
		this.PanelHeader.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.PanelHeaderLabel.ResumeLayout(false);
		this.PanelHeaderLabel.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmPOS_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
				Dispose();
			}
			if (e.KeyCode == Keys.Escape)
			{
				OSK.Kill();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmPOS_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				try
				{
					LabelHeader.Text = global::Utility.Utility.GetSystemConfigurationValue("Touch_POS_Name");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				PanelProducts.Visible = true;
				PanelDetail.Visible = true;
				PanelTotal.Visible = true;
				lblVat.Visible = false;
				PanelPark.Visible = false;
				SetColors();
				TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
				dtTouchGroup = touchScreenDAL.GetTuchGroups();
				dtTouchProducts = GetDetailByGroups();
				FlowLayoutPanelProducts.Controls.Clear();
				int num = Screen.PrimaryScreen.Bounds.Height;
				if (num <= 768)
				{
					productsLimit = 18;
				}
				else if (num == 900)
				{
					productsLimit = 24;
				}
				else if (num > 900)
				{
					productsLimit = 27;
				}
				int num2 = dtTouchGroup.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5 || num3 > productsLimit)
					{
						break;
					}
					if (num3 == productsLimit)
					{
						Label label = new Label();
						label.Text = "";
						System.Drawing.Size size = new System.Drawing.Size(276, 73);
						label.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label);
						Button button = new Button();
						button.Text = "<";
						button.Tag = "0";
						button.BackColor = Color.WhiteSmoke;
						button.Enabled = false;
						size = new System.Drawing.Size(46, 47);
						button.Size = size;
						button.FlatStyle = FlatStyle.Flat;
						button.FlatAppearance.BorderSize = 0;
						button.Click += btnNavigateGroups_Click;
						FlowLayoutPanelProducts.Controls.Add(button);
						Button button2 = new Button();
						button2.Text = ">";
						button2.Tag = productsLimit;
						button2.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button2.Size = size;
						button2.FlatStyle = FlatStyle.Flat;
						button2.FlatAppearance.BorderSize = 0;
						button2.Click += btnNavigateGroups_Click;
						FlowLayoutPanelProducts.Controls.Add(button2);
						Label label2 = new Label();
						label2.Text = "";
						size = new System.Drawing.Size(276, 73);
						label2.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label2.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label2.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label2);
					}
					else
					{
						Button button3 = new Button();
						button3.Text = dtTouchGroup.Rows[num3]["Touch_Group_Name"].ToString();
						button3.AccessibleDescription = dtTouchGroup.Rows[num3]["Touch_Group_Name"].ToString();
						button3.Tag = dtTouchGroup.Rows[num3]["Touch_Group_ID"].ToString();
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num3]["Color"])))
						{
							button3.BackColor = Color.FromArgb(36, 99, 163);
						}
						else
						{
							string str = Strings.Replace(Conversions.ToString(dtTouchGroup.Rows[num3]["Color"]), "#", "");
							string value = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 1, 2)));
							string value2 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 3, 2)));
							string value3 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 5, 2)));
							button3.BackColor = Color.FromArgb(Conversions.ToInteger(value), Conversions.ToInteger(value2), Conversions.ToInteger(value3));
						}
						System.Drawing.Size size = new System.Drawing.Size(111, 100);
						button3.Size = size;
						button3.FlatStyle = FlatStyle.Flat;
						button3.FlatAppearance.BorderSize = 0;
						button3.ForeColor = Color.White;
						button3.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num3]["Product_pic"])) && dtTouchGroup.Rows[num3]["product_pic"].ToString().Length > 0)
						{
							try
							{
								button3.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Groups\\" + dtTouchGroup.Rows[num3]["product_pic"].ToString() + "");
								button3.BackgroundImageLayout = ImageLayout.Stretch;
								button3.Text = string.Empty;
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								ProjectData.ClearProjectError();
							}
						}
						button3.Click += btnLoadGroupProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button3);
					}
					num3++;
				}
				GetProducts();
				gridProducts.DataSource = null;
				ReSetControls();
				SetButtonImages();
				btnDiscount.FlatAppearance.BorderSize = 0;
				mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name.ToString());
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				txtSearchProducts.Visible = true;
				btnHelp.Visible = true;
				string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3")))
				{
					if (ModUtlVariables.gblnRestaurant_Sales)
					{
						btnloadtables.Visible = true;
						PanelTableInfo.Visible = true;
						btnServiceCharges.Visible = true;
					}
					else
					{
						btnloadtables.Visible = false;
						PanelTableInfo.Visible = false;
						btnServiceCharges.Visible = false;
					}
				}
				else
				{
					btnloadtables.Visible = false;
					PanelTableInfo.Visible = false;
					btnServiceCharges.Visible = false;
					BtnSave.Visible = false;
					BtnProvisionalBill.Visible = false;
				}
				gridProducts.DataSource = null;
				gridProducts.Columns.Clear();
				BtnSave.Visible = false;
				BtnProvisionalBill.Visible = false;
				if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
				{
					if (ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PriceIncludesVAT") == null)
					{
						PriceIncludesVATVal = "0";
					}
					else
					{
						PriceIncludesVATVal = ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "PriceIncludesVAT").ToString();
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludesVATVal, "0", TextCompare: false))
					{
						PriceIncludeVat = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludesVATVal, "1", TextCompare: false))
					{
						PriceIncludeVat = true;
					}
					else
					{
						PriceIncludeVat = false;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					ApplyStyleSheetForItemPanel();
				}
				try
				{
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3")))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "isShopAutoClosing").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						btnPOSClosing.Enabled = false;
					}
				}
				else
				{
					btnPOSClosing.Enabled = false;
				}
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
			Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadGroupProducts_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				int num = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(button.Tag));
				if (num <= 0)
				{
					return;
				}
				dtTouchLoadedProducts = global::Utility.Utility.GetFilterDataFromDataTable(dtTouchProducts, "touch_group_id=" + Conversions.ToString(num), "Touch Product Order").ToTable("Prod");
				FlowLayoutPanelProducts.Controls.Clear();
				LabelProductGroup.Text = button.AccessibleDescription;
				PanelLeftSearch.Visible = true;
				color = button.BackColor;
				int num2 = dtTouchLoadedProducts.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5 || num3 > productsLimit)
					{
						break;
					}
					if (num3 == productsLimit)
					{
						Label label = new Label();
						label.Text = "";
						System.Drawing.Size size = new System.Drawing.Size(276, 73);
						label.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label);
						Button button2 = new Button();
						button2.Text = "<";
						button2.Tag = "0";
						button2.BackColor = Color.WhiteSmoke;
						button2.Enabled = false;
						size = new System.Drawing.Size(46, 47);
						button2.Size = size;
						button2.FlatStyle = FlatStyle.Flat;
						button2.FlatAppearance.BorderSize = 0;
						button2.Click += btnNavigateProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button2);
						Button button3 = new Button();
						button3.Text = ">";
						button3.Tag = productsLimit;
						button3.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button3.Size = size;
						button3.FlatStyle = FlatStyle.Flat;
						button3.FlatAppearance.BorderSize = 0;
						button3.Click += btnNavigateProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button3);
						Label label2 = new Label();
						label2.Text = "";
						size = new System.Drawing.Size(276, 73);
						label2.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label2.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label2.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label2);
					}
					else
					{
						Button button4 = new Button();
						DataRow[] array = dtProducts.Select("[ID]=" + dtTouchLoadedProducts.Rows[num3]["ID"].ToString() + "");
						button4.Text = dtTouchLoadedProducts.Rows[num3]["Touch Product Name"].ToString() + "\r\n" + Strings.Format(RuntimeHelpers.GetObjectValue(array[0]["Price"]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						button4.AccessibleDescription = dtTouchLoadedProducts.Rows[num3]["Touch Product Name"].ToString() + "\r\n" + Strings.Format(RuntimeHelpers.GetObjectValue(array[0]["Price"]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						button4.Tag = dtTouchLoadedProducts.Rows[num3]["ID"].ToString();
						if (button.BackColor == Color.FromArgb(36, 99, 163))
						{
							button4.BackColor = Color.WhiteSmoke;
						}
						else
						{
							button4.BackColor = button.BackColor;
						}
						string text = array[0]["Product Code"].ToString().Split('-')[0];
						if (File.Exists(Application.StartupPath + "\\Images\\Products\\" + text + ".jpg"))
						{
							button4.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Products\\" + text + ".jpg");
							button4.BackgroundImageLayout = ImageLayout.Stretch;
							button4.Text = string.Empty;
						}
						else if (File.Exists(Application.StartupPath + "\\Images\\Products\\" + text + ".gif"))
						{
							button4.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Products\\" + text + ".gif");
							button4.BackgroundImageLayout = ImageLayout.Stretch;
							button4.Text = string.Empty;
						}
						else if (File.Exists(Application.StartupPath + "\\Images\\Products\\" + text + ".BMP"))
						{
							button4.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Products\\" + text + ".BMP");
							button4.BackgroundImageLayout = ImageLayout.Stretch;
							button4.Text = string.Empty;
						}
						System.Drawing.Size size = new System.Drawing.Size(161, 73);
						button4.Size = size;
						button4.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
						button4.FlatStyle = FlatStyle.Flat;
						button4.FlatAppearance.BorderSize = 0;
						button4.Click += btnLoadProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button4);
					}
					num3++;
				}
				btnHome.Text = string.Empty;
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

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			int iD = Conversions.ToInteger(Convert.ToString(RuntimeHelpers.GetObjectValue(button.Tag)));
			string touchName = button.AccessibleDescription.Split('\r')[0];
			LoadProductDetail(iD, touchName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowItemsHeaderOnPOS").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "HOLDING", TextCompare: false) != 0))
			{
				gridProducts.ColumnHeadersVisible = true;
				gridProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				gridProducts.ColumnHeadersHeight = 40;
				gridProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 173, 167);
				gridProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;
				gridProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
				gridProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
				gridProducts.Columns[25].HeaderText = "Delete";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "REFUND", TextCompare: false) == 0)
				{
					gridProducts.Columns[9].HeaderText = "Price";
					gridProducts.Columns[9].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
				}
				gridProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 12f, FontStyle.Bold, GraphicsUnit.Point);
				gridProducts.Columns[3].HeaderText = "Quantity";
				gridProducts.Columns[10].HeaderText = "Price";
				gridProducts.Columns[10].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
				gridProducts.Columns[2].HeaderText = "Item Description";
			}
			else
			{
				gridProducts.ColumnHeadersVisible = false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, string.Empty, TextCompare: false) == 0)
			{
				gridProducts.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				gridProducts.Columns[3].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridProducts.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				gridProducts.Columns[5].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridProducts.Columns[10].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridProducts.Columns[6].Visible = false;
				gridProducts.Columns[8].Visible = false;
				gridProducts.Columns[7].Visible = false;
				gridProducts.Columns[4].Visible = false;
				gridProducts.Columns[5].Visible = false;
				gridProducts.Columns[3].Width = 90;
				gridProducts.Columns[10].Width = 140;
				gridProducts.Columns[2].Width = 350;
				gridProducts.Columns[2].ReadOnly = true;
				gridProducts.Columns[3].ReadOnly = true;
				gridProducts.Columns[10].ReadOnly = true;
				gridProducts.DefaultCellStyle.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
				gridProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
				gridProducts.RowTemplate.Height = 50;
				gridProducts.Columns[12].Visible = false;
				gridProducts.Columns[13].Visible = false;
				gridProducts.Columns[9].Visible = false;
				gridProducts.Columns[11].Visible = false;
				gridProducts.Columns[0].Visible = false;
				gridProducts.Columns[1].Visible = false;
				gridProducts.Columns[17].Visible = false;
				gridProducts.Columns[20].Visible = false;
				gridProducts.Columns[19].Visible = false;
				gridProducts.Columns[16].Visible = false;
				gridProducts.Columns[14].Visible = false;
				gridProducts.Columns[15].Visible = false;
				gridProducts.Columns[21].Visible = false;
				gridProducts.Columns[18].Visible = false;
				if (mobjControlList["btnDel"] == null)
				{
					gridProducts.Columns[25].Visible = false;
					gridProducts.Columns[10].Width = checked(gridProducts.Columns[10].Width + gridProducts.Columns[25].Width - 20);
				}
				else
				{
					gridProducts.Columns[25].Visible = true;
					gridProducts.Columns[10].Width = 140;
					gridProducts.Columns[25].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				}
				gridProducts.Columns[22].Visible = false;
				gridProducts.Columns[23].Visible = false;
				gridProducts.Columns[24].Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "REFUND", TextCompare: false) == 0)
			{
				gridProducts.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				gridProducts.Columns[3].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridProducts.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				gridProducts.Columns[5].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridProducts.Columns[6].Visible = false;
				gridProducts.Columns[8].Visible = false;
				gridProducts.Columns[7].Visible = false;
				gridProducts.Columns[4].Visible = false;
				gridProducts.Columns[5].Visible = false;
				gridProducts.Columns[3].Width = 90;
				gridProducts.Columns[2].Width = 350;
				gridProducts.Columns[2].ReadOnly = true;
				gridProducts.Columns[3].ReadOnly = true;
				gridProducts.Columns[10].Width = 190;
				gridProducts.Columns[10].ReadOnly = true;
				gridProducts.Columns[10].Visible = true;
				gridProducts.DefaultCellStyle.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
				gridProducts.RowsDefaultCellStyle.BackColor = Color.FromArgb(67, 74, 83);
				gridProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
				gridProducts.RowTemplate.Height = 50;
				gridProducts.Columns[12].Visible = false;
				gridProducts.Columns[13].Visible = false;
				gridProducts.Columns[9].Visible = false;
				gridProducts.Columns[9].ReadOnly = true;
				gridProducts.Columns[9].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridProducts.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				gridProducts.Columns[11].Visible = false;
				gridProducts.Columns[0].Visible = false;
				gridProducts.Columns[1].Visible = false;
				gridProducts.Columns[17].Visible = false;
				gridProducts.Columns[20].Visible = false;
				gridProducts.Columns[19].Visible = false;
				gridProducts.Columns[16].Visible = false;
				gridProducts.Columns[14].Visible = false;
				gridProducts.Columns[15].Visible = false;
				gridProducts.Columns[21].Visible = false;
				gridProducts.Columns[18].Visible = false;
				if (mobjControlList["btnDel"] == null)
				{
					gridProducts.Columns[25].Visible = false;
					gridProducts.Columns[9].Width = 220;
				}
				else
				{
					gridProducts.Columns[25].Visible = true;
					gridProducts.Columns[10].Width = 140;
				}
				gridProducts.Columns[22].Visible = false;
				gridProducts.Columns[23].Visible = false;
				gridProducts.Columns[24].Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "HOLDING", TextCompare: false) == 0)
			{
				gridParkedSales.ColumnHeadersHeight = 50;
				gridParkedSales.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 14f, FontStyle.Regular, GraphicsUnit.Point);
				gridParkedSales.Columns[0].Visible = false;
				gridParkedSales.Columns[1].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridParkedSales.Columns[2].DefaultCellStyle.Format = "dd-MM-yyyy HH:mm:ss";
				gridParkedSales.RowsDefaultCellStyle.BackColor = Color.FromArgb(67, 74, 83);
				gridParkedSales.DefaultCellStyle.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
				gridParkedSales.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
				gridParkedSales.RowTemplate.Height = 50;
				gridParkedSales.Columns[0].ReadOnly = true;
				gridParkedSales.Columns[2].ReadOnly = true;
				gridParkedSales.Columns[1].ReadOnly = true;
				gridParkedSales.Columns[3].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridParkedSales.Columns[3].Visible = false;
				gridParkedSales.Columns[5].Visible = ModUtlVariables.gblnRestaurant_Sales;
				gridParkedSales.Columns[5].HeaderText = "Table #";
				gridParkedSales.Columns[5].ReadOnly = true;
				gridParkedSales.Columns[4].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridParkedSales.Columns[4].Visible = false;
				gridParkedSales.Columns[7].Visible = true;
				gridParkedSales.Columns[7].Width = 50;
				gridParkedSales.Columns[7].ToolTipText = "Delete";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				gridProducts.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f7f7f7");
				gridProducts.ColumnHeadersDefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#333333");
				gridProducts.ColumnHeadersDefaultCellStyle.Font = new Font(gridProducts.ColumnHeadersDefaultCellStyle.Font, FontStyle.Bold);
				gridProducts.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f7f7f7");
				gridProducts.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#333333");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "REFUND", TextCompare: false) == 0)
				{
					gridProducts.RowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f7f7f7");
				}
			}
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

	private void btnNavigateProducts_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				int num = 0;
				int num2 = 0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Text, "<", TextCompare: false) == 0)
				{
					num = (int)(Convert.ToInt64(RuntimeHelpers.GetObjectValue(button.Tag)) - productsLimit);
					num2 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(button.Tag));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Text, ">", TextCompare: false) == 0)
				{
					num = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(button.Tag));
					num2 = num + productsLimit;
				}
				FlowLayoutPanelProducts.Controls.Clear();
				int num3 = num;
				int num4 = dtTouchLoadedProducts.Rows.Count - 1;
				int num5 = num3;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7 || num5 > num2)
					{
						break;
					}
					if (num5 == num2)
					{
						Label label = new Label();
						label.Text = "";
						System.Drawing.Size size = new System.Drawing.Size(276, 73);
						label.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label);
						Button button2 = new Button();
						button2.Text = "<";
						button2.Tag = num;
						button2.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button2.Size = size;
						button2.FlatStyle = FlatStyle.Flat;
						button2.FlatAppearance.BorderSize = 0;
						if (num == 0)
						{
							button2.Enabled = false;
						}
						button2.Click += btnNavigateProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button2);
						Button button3 = new Button();
						button3.Text = ">";
						button3.Tag = num2;
						button3.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button3.Size = size;
						button3.FlatStyle = FlatStyle.Flat;
						button3.FlatAppearance.BorderSize = 0;
						button3.Click += btnNavigateProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button3);
						Label label2 = new Label();
						label2.Text = "";
						size = new System.Drawing.Size(276, 73);
						label2.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label2.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label2.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label2);
					}
					else
					{
						Button button4 = new Button();
						DataRow[] array = dtProducts.Select("[ID]=" + dtTouchLoadedProducts.Rows[num5]["ID"].ToString() + "");
						button4.Text = dtTouchLoadedProducts.Rows[num5]["Touch Product Name"].ToString() + "\r\n" + Strings.Format(RuntimeHelpers.GetObjectValue(array[0]["Price"]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						button4.AccessibleDescription = dtTouchLoadedProducts.Rows[num5]["Touch Product Name"].ToString() + "\r\n" + Strings.Format(RuntimeHelpers.GetObjectValue(array[0]["Price"]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						button4.Tag = dtTouchLoadedProducts.Rows[num5]["ID"].ToString();
						try
						{
							if (color == Color.FromArgb(36, 99, 163))
							{
								button4.BackColor = Color.WhiteSmoke;
							}
							else
							{
								button4.BackColor = color;
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							button4.BackColor = Color.WhiteSmoke;
							ProjectData.ClearProjectError();
						}
						string text = array[0]["Product Code"].ToString().Split('-')[0];
						if (File.Exists(Application.StartupPath + "\\Images\\Products\\" + text + ".jpg"))
						{
							button4.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Products\\" + text + ".jpg");
							button4.BackgroundImageLayout = ImageLayout.Stretch;
							button4.Text = string.Empty;
						}
						else if (File.Exists(Application.StartupPath + "\\Images\\Products\\" + text + ".gif"))
						{
							button4.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Products\\" + text + ".gif");
							button4.BackgroundImageLayout = ImageLayout.Stretch;
							button4.Text = string.Empty;
						}
						else if (File.Exists(Application.StartupPath + "\\Images\\Products\\" + text + ".BMP"))
						{
							button4.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Products\\" + text + ".BMP");
							button4.BackgroundImageLayout = ImageLayout.Stretch;
							button4.Text = string.Empty;
						}
						System.Drawing.Size size = new System.Drawing.Size(161, 73);
						button4.Size = size;
						button4.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
						button4.FlatStyle = FlatStyle.Flat;
						button4.FlatAppearance.BorderSize = 0;
						button4.Click += btnLoadProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button4);
					}
					num5++;
				}
				if (num2 < dtTouchLoadedProducts.Rows.Count)
				{
					return;
				}
				int count = dtTouchLoadedProducts.Rows.Count;
				int num8 = num2;
				int num9 = count;
				while (true)
				{
					int num10 = num9;
					int num7 = num8;
					if (num10 > num7)
					{
						break;
					}
					if (num9 == num2)
					{
						Label label3 = new Label();
						label3.Text = "";
						System.Drawing.Size size = new System.Drawing.Size(276, 73);
						label3.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label3.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label3.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label3);
						Button button5 = new Button();
						button5.Text = "<";
						button5.Tag = num;
						button5.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button5.Size = size;
						button5.FlatStyle = FlatStyle.Flat;
						button5.FlatAppearance.BorderSize = 0;
						button5.Click += btnNavigateProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button5);
						Button button6 = new Button();
						button6.Text = ">";
						button6.Tag = num2;
						button6.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button6.Size = size;
						button6.Enabled = false;
						button6.FlatStyle = FlatStyle.Flat;
						button6.FlatAppearance.BorderSize = 0;
						button6.Click += btnNavigateProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button6);
						Label label4 = new Label();
						label4.Text = "";
						size = new System.Drawing.Size(276, 73);
						label4.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label4.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label4.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label4);
					}
					else
					{
						Button button7 = new Button();
						button7.Text = "";
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							button7.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							button7.BackColor = Color.FromArgb(39, 43, 48);
						}
						System.Drawing.Size size = new System.Drawing.Size(161, 73);
						button7.Size = size;
						button7.FlatStyle = FlatStyle.Flat;
						button7.FlatAppearance.BorderSize = 0;
						button7.Enabled = false;
						button7.Click += btnLoadProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button7);
					}
					num9++;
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

	private void btnNavigateGroups_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				int num = 0;
				int num2 = 0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Text, "<", TextCompare: false) == 0)
				{
					num = (int)(Convert.ToInt64(RuntimeHelpers.GetObjectValue(button.Tag)) - 28);
					num2 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(button.Tag));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Text, ">", TextCompare: false) == 0)
				{
					num = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(button.Tag));
					num2 = num + 28;
				}
				FlowLayoutPanelProducts.Controls.Clear();
				int num3 = num;
				int num4 = dtTouchGroup.Rows.Count - 1;
				int num5 = num3;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7 || num5 > num2)
					{
						break;
					}
					if (num5 == num2)
					{
						Label label = new Label();
						label.Text = "";
						System.Drawing.Size size = new System.Drawing.Size(276, 73);
						label.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label);
						Button button2 = new Button();
						button2.Text = "<";
						button2.Tag = num;
						button2.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button2.Size = size;
						button2.FlatStyle = FlatStyle.Flat;
						button2.FlatAppearance.BorderSize = 0;
						if (num == 0)
						{
							button2.Enabled = false;
						}
						button2.Click += btnNavigateGroups_Click;
						FlowLayoutPanelProducts.Controls.Add(button2);
						Button button3 = new Button();
						button3.Text = ">";
						button3.Tag = num2;
						button3.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button3.Size = size;
						button3.FlatStyle = FlatStyle.Flat;
						button3.FlatAppearance.BorderSize = 0;
						button3.Click += btnNavigateGroups_Click;
						FlowLayoutPanelProducts.Controls.Add(button3);
						Label label2 = new Label();
						label2.Text = "";
						size = new System.Drawing.Size(276, 73);
						label2.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label2.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label2.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label2);
					}
					else
					{
						Button button4 = new Button();
						button4.Text = dtTouchGroup.Rows[num5]["Touch_Group_Name"].ToString();
						button4.AccessibleDescription = dtTouchGroup.Rows[num5]["Touch_Group_Name"].ToString();
						button4.Tag = dtTouchGroup.Rows[num5]["Touch_Group_ID"].ToString();
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num5]["Color"])))
						{
							button4.BackColor = Color.FromArgb(36, 99, 163);
						}
						else
						{
							string str = Strings.Replace(Conversions.ToString(dtTouchGroup.Rows[num5]["Color"]), "#", "");
							string value = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 1, 2)));
							string value2 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 3, 2)));
							string value3 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 5, 2)));
							button4.BackColor = Color.FromArgb(Conversions.ToInteger(value), Conversions.ToInteger(value2), Conversions.ToInteger(value3));
						}
						System.Drawing.Size size = new System.Drawing.Size(111, 100);
						button4.Size = size;
						button4.FlatStyle = FlatStyle.Flat;
						button4.FlatAppearance.BorderSize = 0;
						button4.ForeColor = Color.White;
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num5]["Product_pic"])) && dtTouchGroup.Rows[num5]["product_pic"].ToString().Length > 0)
						{
							try
							{
								button4.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Groups\\" + dtTouchGroup.Rows[num5]["product_pic"].ToString() + "");
								button4.BackgroundImageLayout = ImageLayout.Stretch;
								button4.Text = string.Empty;
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ProjectData.ClearProjectError();
							}
						}
						button4.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
						button4.Click += btnLoadGroupProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button4);
					}
					num5++;
				}
				if (num2 < dtTouchGroup.Rows.Count)
				{
					return;
				}
				int count = dtTouchGroup.Rows.Count;
				int num8 = num2;
				int num9 = count;
				while (true)
				{
					int num10 = num9;
					int num7 = num8;
					if (num10 > num7)
					{
						break;
					}
					if (num9 == num2)
					{
						Label label3 = new Label();
						label3.Text = "";
						System.Drawing.Size size = new System.Drawing.Size(276, 73);
						label3.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label3.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label3.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label3);
						Button button5 = new Button();
						button5.Text = "<";
						button5.Tag = num;
						button5.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button5.Size = size;
						button5.FlatStyle = FlatStyle.Flat;
						button5.FlatAppearance.BorderSize = 0;
						button5.Click += btnNavigateGroups_Click;
						FlowLayoutPanelProducts.Controls.Add(button5);
						Button button6 = new Button();
						button6.Text = ">";
						button6.Tag = num2;
						button6.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button6.Size = size;
						button6.Enabled = false;
						button6.FlatStyle = FlatStyle.Flat;
						button6.FlatAppearance.BorderSize = 0;
						button6.Click += btnNavigateGroups_Click;
						FlowLayoutPanelProducts.Controls.Add(button6);
						Label label4 = new Label();
						label4.Text = "";
						size = new System.Drawing.Size(276, 73);
						label4.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label4.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label4.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label4);
					}
					else
					{
						Button button7 = new Button();
						button7.Text = "";
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							button7.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							button7.BackColor = Color.FromArgb(39, 43, 48);
						}
						System.Drawing.Size size = new System.Drawing.Size(161, 73);
						button7.Size = size;
						button7.FlatStyle = FlatStyle.Flat;
						button7.FlatAppearance.BorderSize = 0;
						button7.Enabled = false;
						button7.Click += btnLoadGroupProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button7);
					}
					num9++;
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

	private void SetColors()
	{
		try
		{
			PanelDetail.BackColor = Color.FromArgb(47, 51, 57);
			PanelProductsNew.BackColor = Color.FromArgb(47, 51, 57);
			PanelRightButtons.BackColor = Color.FromArgb(30, 33, 37);
			FlowLayoutPanelProducts.BackColor = Color.FromArgb(47, 51, 57);
			txtSearchProducts.BackColor = Color.FromArgb(30, 33, 37);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				gridProducts.BackgroundColor = Color.FromArgb(47, 51, 57);
				gridProducts.DefaultCellStyle.BackColor = Color.FromArgb(47, 51, 57);
				gridProducts.DefaultCellStyle.ForeColor = Color.White;
			}
			gridParkedSales.BackgroundColor = Color.FromArgb(47, 51, 57);
			gridParkedSales.DefaultCellStyle.BackColor = Color.FromArgb(47, 51, 57);
			gridParkedSales.DefaultCellStyle.ForeColor = Color.White;
			btnServiceCharges.BackColor = Color.FromArgb(62, 108, 164);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				PanelTableInfo.BackColor = ColorTranslator.FromHtml("#44505f");
				PanelHeader.BackColor = ColorTranslator.FromHtml("#536378");
				PanelProducts.BackColor = ColorTranslator.FromHtml("#536378");
				PanelSearch.BackColor = ColorTranslator.FromHtml("#44505f");
				PanelRightSearch.BackColor = ColorTranslator.FromHtml("#44505f");
				PanelLeftSearch.BackColor = ColorTranslator.FromHtml("#44505f");
				txtSearchProducts.BackColor = ColorTranslator.FromHtml("#536378");
				LabelHeader.ForeColor = ColorTranslator.FromHtml("#27B060");
			}
			else
			{
				PanelProducts.BackColor = Color.FromArgb(39, 43, 48);
				PanelHeader.BackColor = Color.FromArgb(62, 108, 164);
				PanelTotal.BackColor = Color.FromArgb(30, 33, 37);
				PanelTableInfo.BackColor = ColorTranslator.FromHtml("#0E4C92");
				PanelSearch.BackColor = Color.FromArgb(30, 33, 37);
				PanelRightSearch.BackColor = Color.FromArgb(30, 33, 37);
				PanelLeftSearch.BackColor = Color.FromArgb(30, 33, 37);
				txtSearchProducts.BackColor = ColorTranslator.FromHtml("#536378");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnHome_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnHome.Text, "", TextCompare: false) == 0)
				{
					LabelProductGroup.Text = "";
					if (dtTouchGroup != null)
					{
						FlowLayoutPanelProducts.Controls.Clear();
						int num = dtTouchGroup.Rows.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4 || num2 > 28)
							{
								break;
							}
							if (num2 == 28)
							{
								Label label = new Label();
								label.Text = "";
								System.Drawing.Size size = new System.Drawing.Size(276, 73);
								label.Size = size;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									label.BackColor = ColorTranslator.FromHtml("#536378");
								}
								else
								{
									label.BackColor = Color.FromArgb(39, 43, 48);
								}
								FlowLayoutPanelProducts.Controls.Add(label);
								Button button = new Button();
								button.Text = "<";
								button.Tag = "0";
								button.BackColor = Color.WhiteSmoke;
								button.Enabled = false;
								size = new System.Drawing.Size(46, 47);
								button.Size = size;
								button.FlatStyle = FlatStyle.Flat;
								button.FlatAppearance.BorderSize = 0;
								button.Click += btnNavigateGroups_Click;
								FlowLayoutPanelProducts.Controls.Add(button);
								Button button2 = new Button();
								button2.Text = ">";
								button2.Tag = "28";
								button2.BackColor = Color.WhiteSmoke;
								size = new System.Drawing.Size(46, 47);
								button2.Size = size;
								button2.FlatStyle = FlatStyle.Flat;
								button2.FlatAppearance.BorderSize = 0;
								button2.Click += btnNavigateGroups_Click;
								FlowLayoutPanelProducts.Controls.Add(button2);
								Label label2 = new Label();
								label2.Text = "";
								size = new System.Drawing.Size(276, 73);
								label2.Size = size;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									label2.BackColor = ColorTranslator.FromHtml("#536378");
								}
								else
								{
									label2.BackColor = Color.FromArgb(39, 43, 48);
								}
								FlowLayoutPanelProducts.Controls.Add(label2);
							}
							else
							{
								Button button3 = new Button();
								button3.Text = dtTouchGroup.Rows[num2]["Touch_Group_Name"].ToString();
								button3.AccessibleDescription = dtTouchGroup.Rows[num2]["Touch_Group_Name"].ToString();
								button3.Tag = dtTouchGroup.Rows[num2]["Touch_Group_ID"].ToString();
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num2]["Color"])))
								{
									button3.BackColor = Color.FromArgb(36, 99, 163);
								}
								else
								{
									string str = Strings.Replace(Conversions.ToString(dtTouchGroup.Rows[num2]["Color"]), "#", "");
									string value = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 1, 2)));
									string value2 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 3, 2)));
									string value3 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 5, 2)));
									button3.BackColor = Color.FromArgb(Conversions.ToInteger(value), Conversions.ToInteger(value2), Conversions.ToInteger(value3));
								}
								System.Drawing.Size size = new System.Drawing.Size(111, 100);
								button3.Size = size;
								button3.FlatStyle = FlatStyle.Flat;
								button3.FlatAppearance.BorderSize = 0;
								button3.ForeColor = Color.White;
								button3.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
								if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num2]["Product_pic"])) && dtTouchGroup.Rows[num2]["product_pic"].ToString().Length > 0)
								{
									try
									{
										button3.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Groups\\" + dtTouchGroup.Rows[num2]["product_pic"].ToString() + "");
										button3.BackgroundImageLayout = ImageLayout.Stretch;
										button3.Text = string.Empty;
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										ProjectData.ClearProjectError();
									}
								}
								button3.Click += btnLoadGroupProducts_Click;
								FlowLayoutPanelProducts.Controls.Add(button3);
							}
							num2++;
						}
					}
				}
				else
				{
					txtSearchProducts.Visible = true;
					btnHelp.Visible = true;
					btnHome.Text = "";
					LabelProductGroup.Text = "";
					SetColors();
					TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
					dtTouchGroup = touchScreenDAL.GetTuchGroups();
					dtTouchProducts = GetDetailByGroups();
					FlowLayoutPanelProducts.Controls.Clear();
					int num5 = dtTouchGroup.Rows.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						Button button4 = new Button();
						button4.Text = dtTouchGroup.Rows[num6]["Touch_Group_Name"].ToString();
						button4.AccessibleDescription = dtTouchGroup.Rows[num6]["Touch_Group_Name"].ToString();
						button4.Tag = dtTouchGroup.Rows[num6]["Touch_Group_ID"].ToString();
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num6]["Color"])))
						{
							button4.BackColor = Color.FromArgb(36, 99, 163);
						}
						else
						{
							string str2 = Strings.Replace(Conversions.ToString(dtTouchGroup.Rows[num6]["Color"]), "#", "");
							string value4 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str2, 1, 2)));
							string value5 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str2, 3, 2)));
							string value6 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str2, 5, 2)));
							button4.BackColor = Color.FromArgb(Conversions.ToInteger(value4), Conversions.ToInteger(value5), Conversions.ToInteger(value6));
						}
						System.Drawing.Size size = new System.Drawing.Size(111, 100);
						button4.Size = size;
						button4.FlatStyle = FlatStyle.Flat;
						button4.FlatAppearance.BorderSize = 0;
						button4.ForeColor = Color.White;
						button4.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num6]["Product_pic"])) && dtTouchGroup.Rows[num6]["product_pic"].ToString().Length > 0)
						{
							try
							{
								button4.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Groups\\" + dtTouchGroup.Rows[num6]["product_pic"].ToString() + "");
								button4.BackgroundImageLayout = ImageLayout.Stretch;
								button4.Text = string.Empty;
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								ProjectData.ClearProjectError();
							}
						}
						button4.Click += btnLoadGroupProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button4);
						num6++;
					}
					GetProducts();
					gridProducts.DataSource = null;
					ReSetControls();
				}
				SetColors();
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void GetProducts()
	{
		try
		{
			string empty = string.Empty;
			empty = " Select  CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code],  TouchProduct_Name [Product Name], tblDefProductPrice.product_price [Price], tblProductItem.Product_Item_Id [ID], Vat, Vat_type, Pur_Con_Factor as [Con_Factor]  from tblDefProducts inner join tblProductItem on tblDefProducts.product_id = tblProductItem.product_id  inner join tblDefproductPrice  on tblDefproductPrice.product_item_id = tblProductItem.product_item_id  inner join tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID  inner join tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  Inner Join tblDefTouchGroupProduct on tblDefTouchGroupProduct.TouchProduct_Item_ID = tblProductItem.Product_item_id  where tblDefProductPrice.End_Date is null ";
			dtProducts = new DAL.DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public DataTable GetDetailByGroups(int GroupId = 0)
	{
		DataTable dataTable = new DataTable();
		DataTable result = default(DataTable);
		try
		{
			string strSql = "SELECT     tblDefProducts.Product_code AS [Product Code],  tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code Full],  tblDefProducts.item_name AS [Product Name], tblDefTouchGroupProduct.TouchProduct_Name AS [Touch Product Name],  tblDefTouchGroupProduct.Touch_Product_order AS [Touch Product Order], tblDefTouchGroupProduct.touch_group_id, tblDefLineItems.IsAssortmentEnabled, tblProductItem.Product_item_id [ID] FROM         tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefTouchGroupProduct ON tblProductItem.Product_Item_ID = tblDefTouchGroupProduct.TouchProduct_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id";
			dataTable = new DAL.DALReports().GetDataTable(strSql);
			result = dataTable;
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

	private void CalculateNetValues()
	{
		try
		{
			DataTable dataTable = (DataTable)gridProducts.DataSource;
			dataTable.AcceptChanges();
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					lblVat.Visible = true;
				}
				num = Conversions.ToDouble(dataTable.Compute("Sum(NPriceWithDiscount)", "1=1"));
				num3 = Conversions.ToDouble(dataTable.Compute("Sum(Qty)", "1=1"));
				lblNetTotal.Visible = true;
			}
			else
			{
				InvoiceLevelDisc = 0.0;
				ServiceCharges = 0.0;
				lblNetTotal.Visible = false;
				num3 = 0.0;
				lblVat.Visible = false;
				lblLineTotal.Visible = false;
				LblLineTotalText.Visible = false;
			}
			LineItemTotal = num;
			if (isSaleRefundAble)
			{
				InvoiceLevelDiscValue = 0.0;
			}
			if (InvoiceLevelDisc != 0.0)
			{
				if (isSaleRefundAble)
				{
					if (IsInvoiceLevelDiscPercentage)
					{
						if (InvoiceLevelDisc >= 0.0)
						{
							InvoiceLevelDiscValue = num * InvoiceLevelDisc / 100.0;
						}
						else
						{
							InvoiceLevelDiscValue = InvoiceLevelDisc;
						}
					}
					else
					{
						InvoiceLevelDiscValue = flatDiscount;
					}
				}
				lblDiscount.Visible = true;
				LabelDiscAmt.Visible = true;
			}
			else
			{
				lblDiscount.Visible = false;
				LabelDiscAmt.Visible = false;
			}
			if (dataTable.Rows.Count > 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, true, TextCompare: false))
				{
					num2 = Conversions.ToDouble(dataTable.Compute("Sum(VatValue)", "1=1"));
				}
				else
				{
					num2 = 0.0;
					if (!IsInvoiceLevelDiscPercentage)
					{
						foreach (DataRow row in dataTable.Rows)
						{
							num2 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["VatType"], "Percentage", TextCompare: false)) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Vat"], row["Qty"]))) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["Vat"], 100), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["NPriceWithDiscount"], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["MarketDiscValue"], row["Qty"]))))));
						}
					}
					else
					{
						foreach (DataRow row2 in dataTable.Rows)
						{
							num2 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["VatType"], "Percentage", TextCompare: false)) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2["Vat"], row2["Qty"]))) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row2["Vat"], 100), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row2["NPriceWithDiscount"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2["NPriceWithDiscount"], InvoiceLevelDisc), 100))))));
						}
					}
				}
			}
			if ((ServiceCharges != 0.0 && ModUtlVariables.gblnRestaurant_Sales) ? true : false)
			{
				if (IsServiceChargesPercentage)
				{
					InvoiceServiceCharges = num * ServiceCharges / 100.0;
				}
				else
				{
					InvoiceServiceCharges = ServiceCharges;
				}
				lblService.Visible = true;
				LblServiceCharges.Visible = true;
			}
			else
			{
				InvoiceServiceCharges = 0.0;
				lblService.Visible = false;
				LblServiceCharges.Visible = false;
			}
			num = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, false, TextCompare: false)) ? (num + InvoiceServiceCharges - InvoiceLevelDiscValue) : (num + InvoiceServiceCharges + num2 - InvoiceLevelDiscValue));
			lblNetTotal.Text = Strings.Format(num, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			LblLineTotalText.Text = Strings.Format(LineItemTotal, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			if (LineItemTotal != 0.0)
			{
				lblLineTotal.Visible = true;
				LblLineTotalText.Visible = true;
			}
			lblSub.Visible = true;
			lblSubText.Visible = true;
			LblQty.Text = Strings.Format(num3, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			LblQty.Visible = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				lblSub.Visible = false;
				lblSubText.Visible = false;
				if (num3 != 0.0)
				{
					LblQty.Visible = true;
				}
				else
				{
					LblQty.Visible = false;
				}
			}
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(PriceIncludeVat, false, TextCompare: false), num2 != 0.0)))
			{
				lblTax.Visible = true;
				lblTaxText.Visible = true;
			}
			else
			{
				lblTax.Visible = false;
				lblTaxText.Visible = false;
			}
			lblTaxText.Text = Strings.Format(num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			LabelDiscAmt.Text = Strings.Format(InvoiceLevelDiscValue, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			LabelDisc.Text = "Discount(" + Strings.Format(InvoiceLevelDisc, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "%)";
			lblSubText.Text = Strings.Format(num - num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			LblServiceCharges.Text = Strings.Format(InvoiceServiceCharges, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			if (num2 == 0.0)
			{
				lblVat.Visible = false;
			}
			else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(PriceIncludeVat, true, TextCompare: false), num2 != 0.0)))
			{
				lblVat.Visible = true;
				lblVat.Text = "(Tax of Rs. " + Strings.Format(num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " is already included in items price)";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void CalculateNetValuesforParkedSales()
	{
		try
		{
			DataTable dataTable = (DataTable)gridProducts.DataSource;
			dataTable.AcceptChanges();
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, true, TextCompare: false)) ? true : false)
				{
					lblVat.Visible = true;
				}
				num = Conversions.ToDouble(dataTable.Compute("Sum(NPriceWithDiscount)", "1=1"));
				lblNetTotal.Visible = true;
				num3 = Conversions.ToDouble(dataTable.Compute("Sum(Qty)", "1=1"));
			}
			else
			{
				InvoiceLevelDisc = 0.0;
				lblNetTotal.Visible = false;
				num3 = 0.0;
				lblVat.Visible = false;
			}
			LineItemTotal = num;
			double invoiceLevelDisc = InvoiceLevelDisc;
			InvoiceLevelDisc = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(InvoiceLevelDisc, Interaction.IIf(num == 0.0, 1, num)), 100));
			if (InvoiceLevelDisc != 0.0)
			{
				lblDiscount.Visible = true;
				LabelDiscAmt.Visible = true;
			}
			else
			{
				lblDiscount.Visible = false;
				LabelDiscAmt.Visible = false;
			}
			if (dataTable.Rows.Count > 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, true, TextCompare: false))
				{
					num2 = Conversions.ToDouble(dataTable.Compute("Sum(VatValue)", "1=1"));
				}
				else
				{
					num2 = 0.0;
					if (!IsInvoiceLevelDiscPercentage)
					{
						foreach (DataRow row in dataTable.Rows)
						{
							num2 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["VatType"], "Percentage", TextCompare: false)) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Vat"], row["Qty"]))) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["Vat"], 100), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["NPriceWithDiscount"], row["MarketDiscValue"])))));
						}
					}
					else
					{
						foreach (DataRow row2 in dataTable.Rows)
						{
							num2 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["VatType"], "Percentage", TextCompare: false)) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2["Vat"], row2["Qty"]))) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row2["Vat"], 100), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row2["NPriceWithDiscount"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row2["NPriceWithDiscount"], InvoiceLevelDisc), 100))))));
						}
					}
				}
			}
			if ((InvoiceServiceCharges != 0.0 && ModUtlVariables.gblnRestaurant_Sales) ? true : false)
			{
				lblService.Visible = true;
				LblServiceCharges.Visible = true;
			}
			else
			{
				lblService.Visible = false;
				LblServiceCharges.Visible = false;
			}
			num = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, false, TextCompare: false)) ? (num + InvoiceServiceCharges - invoiceLevelDisc) : (num + InvoiceServiceCharges + num2 - invoiceLevelDisc));
			LblQty.Text = Strings.Format(num3, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			lblNetTotal.Text = Strings.Format(num, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			LblLineTotalText.Text = Strings.Format(LineItemTotal, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			if (LineItemTotal != 0.0)
			{
				lblLineTotal.Visible = true;
				LblLineTotalText.Visible = true;
			}
			lblSub.Visible = true;
			lblSubText.Visible = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				lblSub.Visible = false;
				lblSubText.Visible = false;
				if (num3 != 0.0)
				{
					LblQty.Visible = true;
				}
				else
				{
					LblQty.Visible = false;
				}
			}
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(PriceIncludeVat, false, TextCompare: false), num2 != 0.0)))
			{
				lblTax.Visible = true;
				lblTaxText.Visible = true;
			}
			else
			{
				lblTax.Visible = false;
				lblTaxText.Visible = false;
			}
			lblTaxText.Text = Strings.Format(num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			LabelDiscAmt.Text = Strings.Format(invoiceLevelDisc, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			LabelDisc.Text = "Discount(" + Strings.Format(InvoiceLevelDisc, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "%)";
			lblSubText.Text = Strings.Format(num - num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			LblServiceCharges.Text = Strings.Format(InvoiceServiceCharges, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			if (num2 == 0.0)
			{
				lblVat.Visible = false;
			}
			else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(PriceIncludeVat, true, TextCompare: false), num2 != 0.0)))
			{
				lblVat.Visible = true;
				lblVat.Text = "(Tax of Rs. " + Strings.Format(num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " is already included in items price)";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillCombos()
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

	private void ComboBox1_LostFocus(object sender, EventArgs e)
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

	private void LoadProductDetail(int ID, string TouchName)
	{
		try
		{
			int QtyofX = 0;
			double num = 0.0;
			bool IsBuyXGetYFreeDisc = false;
			bool flag = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BlockSaleOfAssemblyItemWithoutChildItem").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && ProductItemDAL.IsAssemblyProduct(ID) != 0.0)
			{
				string strSql = "Select count(Product_Assembly_ID) as ChildCount from tblDefProductAssembly where Product_Item_ID_Assembly =" + Conversions.ToString(ID) + "";
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["ChildCount"], 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgValidateAssemblyLoad"));
					return;
				}
			}
			DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()];
			DataRow[] array = dataTable.Select("[Product Item ID]=" + Conversions.ToString(ID) + "");
			if (gridProducts.DataSource == null)
			{
				gridProducts.Columns.Clear();
			}
			DataTable dataTable2 = (DataTable)gridProducts.DataSource;
			int num2 = -1;
			if (dataTable2 == null)
			{
				dataTable2 = new DataTable();
				if (dataTable2.Columns.Count == 0)
				{
					DataColumn column = new DataColumn("SaleDetailID", typeof(int));
					dataTable2.Columns.Add(column);
					DataColumn column2 = new DataColumn("ProductCode", typeof(string));
					dataTable2.Columns.Add(column2);
					DataColumn column3 = new DataColumn("TouchName", typeof(string));
					dataTable2.Columns.Add(column3);
					DataColumn column4 = new DataColumn("Qty", typeof(int));
					dataTable2.Columns.Add(column4);
					DataColumn column5 = new DataColumn("Price", typeof(double));
					dataTable2.Columns.Add(column5);
					DataColumn column6 = new DataColumn("TPrice", typeof(double));
					dataTable2.Columns.Add(column6);
					DataColumn column7 = new DataColumn("ID", typeof(int));
					dataTable2.Columns.Add(column7);
					DataColumn column8 = new DataColumn("DiscP", typeof(double));
					dataTable2.Columns.Add(column8);
					DataColumn column9 = new DataColumn("Discount", typeof(double));
					dataTable2.Columns.Add(column9);
					DataColumn column10 = new DataColumn("NPriceWithDiscount", typeof(double));
					dataTable2.Columns.Add(column10);
					DataColumn column11 = new DataColumn("TPriceWithDisc", typeof(string));
					dataTable2.Columns.Add(column11);
					DataColumn column12 = new DataColumn("VatAmount", typeof(double));
					dataTable2.Columns.Add(column12);
					DataColumn column13 = new DataColumn("Vat", typeof(double));
					dataTable2.Columns.Add(column13);
					DataColumn column14 = new DataColumn("VatType", typeof(string));
					dataTable2.Columns.Add(column14);
					DataColumn column15 = new DataColumn("VatChargedPerUnit", typeof(double));
					dataTable2.Columns.Add(column15);
					DataColumn column16 = new DataColumn("VatValue", typeof(double));
					dataTable2.Columns.Add(column16);
					DataColumn column17 = new DataColumn("Con_Factor", typeof(double));
					dataTable2.Columns.Add(column17);
					DataColumn column18 = new DataColumn("AvgCost", typeof(double));
					dataTable2.Columns.Add(column18);
					DataColumn column19 = new DataColumn("VatOnRetailPrice", typeof(double));
					dataTable2.Columns.Add(column19);
					DataColumn column20 = new DataColumn("PriceForDiscount", typeof(double));
					dataTable2.Columns.Add(column20);
					DataColumn column21 = new DataColumn("PriceAfterDiscount", typeof(double));
					dataTable2.Columns.Add(column21);
					DataColumn column22 = new DataColumn("MarketDiscValue", typeof(double));
					dataTable2.Columns.Add(column22);
					dataTable2.Columns.Add("DiscountCategory", typeof(string));
					dataTable2.Columns.Add("Discount ID", Type.GetType("System.Double"), "");
					dataTable2.Columns.Add("UDiscount", Type.GetType("System.Double"), "");
				}
			}
			DataRow[] array2 = default(DataRow[]);
			if (ID > 0)
			{
				int _DiscountID = default(int);
				int DiscountType = default(int);
				if (PanelHeader.BackColor == Color.FromArgb(231, 76, 60))
				{
					array2 = dataTable2.Select("ID=" + Conversions.ToString(ID) + " AND Qty<0");
					if (array2.Length == 0)
					{
						DataRow dataRow2 = dataTable2.NewRow();
						dataRow2[0] = 0;
						DataRow[] array3 = dataTable.Select("[Product Item ID]=" + Conversions.ToString(ID) + "");
						if (array3.Length == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("This product has been deactivated.");
							return;
						}
						dataRow2[1] = RuntimeHelpers.GetObjectValue(array3[0]["Product Code"]);
						dataRow2[2] = RuntimeHelpers.GetObjectValue(array3[0]["Product Name"]);
						dataRow2[3] = -1;
						dataRow2[4] = RuntimeHelpers.GetObjectValue(array[0]["Price"]);
						dataRow2[5] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2[4], dataRow2[3]);
						dataRow2[6] = RuntimeHelpers.GetObjectValue(array[0]["Product Item ID"]);
						dataRow2[7] = 0.0;
						dataRow2[8] = 0.0;
						DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
						num = Math.Round(SaleAndReturnDAL.GetSKUDiscountValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ID, Conversions.ToDate(Strings.Format(serverDateTime.Date, "dd/MMM/yyyy") + " " + Strings.Format(serverDateTime, "hh:m tt")), Conversions.ToDouble(array[0]["Price"]), Conversions.ToDouble(dataRow2[3]), ref _DiscountID, _ApplyCutPieceDiscount: false, global::Utility.Utility.blnIsLoyaltyClubOn, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, Conversions.ToDouble(array[0]["conFactor"]), ref DiscountType), pvtUnitDiscountRounding, MidpointRounding.AwayFromZero);
						if ((IsBuyXGetYFreeDisc && DiscountType == 9) ? true : false)
						{
							dataRow2[22] = "N";
							dataRow2[23] = _DiscountID;
						}
						else if ((IsBuyXGetYFreeDisc && DiscountType == 8) ? true : false)
						{
							dataRow2[22] = RuntimeHelpers.GetObjectValue(Interaction.IIf(QtyofX > 0, "X", "Y"));
							dataRow2[23] = _DiscountID;
						}
						else if (DiscountType == 3)
						{
							dataRow2[24] = num;
							dataRow2[8] = num;
							dataRow2[23] = _DiscountID;
							dataRow2[7] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num, array[0]["Price"]), 100);
						}
						dataRow2[9] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[5], dataRow2[8]);
						dataRow2[12] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[0]["Vat"])), 0, RuntimeHelpers.GetObjectValue(array[0]["Vat"])));
						dataRow2[13] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[0]["Vat type"])), "", RuntimeHelpers.GetObjectValue(array[0]["Vat type"])));
						dataRow2[16] = RuntimeHelpers.GetObjectValue(array[0]["ConFactor"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow2[13], "Percentage", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, false, TextCompare: false))
							{
								dataRow2[11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2[12], 100), dataRow2[9]);
							}
							else
							{
								dataRow2[11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2[9], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2[9], Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2[12], 100))));
							}
						}
						else
						{
							dataRow2[11] = RuntimeHelpers.GetObjectValue(dataRow2[12]);
						}
						dataRow2[18] = RuntimeHelpers.GetObjectValue(dataRow2[11]);
						if (num == 0.0)
						{
							dataRow2[10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2[5]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						}
						else
						{
							dataRow2[10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2[9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow2[7]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " % off)";
						}
						dataRow2[17] = ProductDAL.GetAverageCostByProductItem(ID);
						dataTable2.Rows.Add(dataRow2);
						num2 = dataTable2.Rows.IndexOf(dataRow2);
					}
					else
					{
						DataRow obj = array2[0];
						Type typeFromHandle = typeof(Math);
						object[] array4 = new object[1];
						DataRow[] array5 = array2;
						int num3 = 0;
						DataRow obj2 = array5[num3];
						EnumProducts columnIndex = EnumProducts.Qty;
						array4[0] = RuntimeHelpers.GetObjectValue(obj2[(int)columnIndex]);
						object[] array6 = array4;
						bool[] array7 = new bool[1] { true };
						object left = NewLateBinding.LateGet(null, typeFromHandle, "Abs", array6, null, null, array7);
						if (array7[0])
						{
							array5[num3][(int)columnIndex] = RuntimeHelpers.GetObjectValue(array6[0]);
						}
						obj[3] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(left, 1), -1);
						array2[0][5] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array2[0][4], array2[0][3]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(array2[0][7], 0, TextCompare: false))
						{
							array2[0][9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(array2[0][5], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array2[0][5], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array2[0][7], 100)));
							array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][7]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " % off)";
						}
						else
						{
							array2[0][9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(array2[0][5], array2[0][8]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(array2[0][8], 0, TextCompare: false))
							{
								array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][8]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(array2[0][8], 0, TextCompare: false))
							{
								array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(-1, array2[0][8]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " extra)";
							}
							else
							{
								array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array2[0][13], "Percentage", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, false, TextCompare: false))
							{
								array2[0][11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array2[0][12], 100), array2[0][9]);
							}
							else
							{
								array2[0][11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(array2[0][9], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array2[0][9], Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array2[0][12], 100))));
							}
						}
						else
						{
							array2[0][11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array2[0][12], array2[0][3]);
						}
					}
				}
				else
				{
					array2 = dataTable2.Select("ID=" + Conversions.ToString(ID) + " AND Qty>0");
					if (array2.Length == 0)
					{
						DataRow dataRow3 = dataTable2.NewRow();
						dataRow3[0] = 0;
						DataRow[] array8 = dataTable.Select("[Product Item ID]=" + Conversions.ToString(ID) + "");
						if (array8.Length == 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("This product has been deactivated.");
							return;
						}
						dataRow3[1] = RuntimeHelpers.GetObjectValue(array8[0]["Product Code"]);
						dataRow3[2] = RuntimeHelpers.GetObjectValue(array8[0]["Product Name"]);
						dataRow3[3] = 1;
						dataRow3[4] = RuntimeHelpers.GetObjectValue(array[0]["Price"]);
						dataRow3[5] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow3[4], dataRow3[3]);
						dataRow3[6] = RuntimeHelpers.GetObjectValue(array[0]["Product Item ID"]);
						dataRow3[8] = 0.0;
						dataRow3[7] = 0.0;
						dataRow3[23] = 0;
						DateTime serverDateTime2 = CBOCollectionDAL.GetServerDateTime();
						num = Math.Round(SaleAndReturnDAL.GetSKUDiscountValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ID, Conversions.ToDate(Strings.Format(serverDateTime2.Date, "dd/MMM/yyyy") + " " + Strings.Format(serverDateTime2, "hh:m tt")), Conversions.ToDouble(array[0]["Price"]), Conversions.ToDouble(dataRow3[3]), ref _DiscountID, _ApplyCutPieceDiscount: false, global::Utility.Utility.blnIsLoyaltyClubOn, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, Conversions.ToDouble(array[0]["conFactor"]), ref DiscountType), pvtUnitDiscountRounding, MidpointRounding.AwayFromZero);
						if ((IsBuyXGetYFreeDisc && DiscountType == 9) ? true : false)
						{
							dataRow3[22] = "N";
							dataRow3[23] = _DiscountID;
						}
						else if ((IsBuyXGetYFreeDisc && DiscountType == 8) ? true : false)
						{
							dataRow3[22] = RuntimeHelpers.GetObjectValue(Interaction.IIf(QtyofX > 0, "X", "Y"));
							dataRow3[23] = _DiscountID;
						}
						else if (DiscountType == 3)
						{
							dataRow3[24] = num;
							dataRow3[8] = num;
							dataRow3[23] = _DiscountID;
							dataRow3[7] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num, array[0]["Price"]), 100);
						}
						dataRow3[9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow3[5], dataRow3[8]);
						dataRow3[12] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[0]["Vat"])), 0, RuntimeHelpers.GetObjectValue(array[0]["Vat"])));
						dataRow3[13] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[0]["Vat type"])), "", RuntimeHelpers.GetObjectValue(array[0]["Vat type"])));
						dataRow3[16] = RuntimeHelpers.GetObjectValue(array[0]["ConFactor"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow3[13], "Percentage", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, false, TextCompare: false))
							{
								dataRow3[11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[12], 100), dataRow3[9]);
							}
							else
							{
								dataRow3[11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow3[9], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[9], Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[12], 100))));
							}
						}
						else
						{
							dataRow3[11] = RuntimeHelpers.GetObjectValue(dataRow3[12]);
						}
						dataRow3[18] = RuntimeHelpers.GetObjectValue(dataRow3[11]);
						if (num == 0.0)
						{
							dataRow3[10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow3[5]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						}
						else
						{
							dataRow3[10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataRow3[9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(dataRow3[7]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " % off)";
						}
						dataRow3[17] = ProductDAL.GetAverageCostByProductItem(ID);
						dataTable2.Rows.Add(dataRow3);
						num2 = dataTable2.Rows.IndexOf(dataRow3);
					}
					else
					{
						array2[0][3] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(array2[0][3], 1);
						array2[0][5] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array2[0][4], array2[0][3]);
						DateTime serverDateTime3 = CBOCollectionDAL.GetServerDateTime();
						num = Math.Round(SaleAndReturnDAL.GetSKUDiscountValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ID, Conversions.ToDate(Strings.Format(serverDateTime3.Date, "dd/MMM/yyyy") + " " + Strings.Format(serverDateTime3, "hh:m tt")), Conversions.ToDouble(array[0]["Price"]), Conversions.ToDouble(array2[0][3]), ref _DiscountID, _ApplyCutPieceDiscount: false, global::Utility.Utility.blnIsLoyaltyClubOn, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, Conversions.ToDouble(array[0]["ConFactor"]), ref DiscountType), pvtUnitDiscountRounding, MidpointRounding.AwayFromZero);
						if ((IsBuyXGetYFreeDisc && DiscountType == 9) ? true : false)
						{
							array2[0][22] = "N";
							array2[0][23] = _DiscountID;
						}
						else if ((IsBuyXGetYFreeDisc && DiscountType == 8) ? true : false)
						{
							array2[0][22] = RuntimeHelpers.GetObjectValue(Interaction.IIf(QtyofX > 0, "X", "Y"));
							array2[0][23] = _DiscountID;
						}
						else if (DiscountType == 3)
						{
							array2[0][24] = num;
							array2[0][8] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num, array2[0][3]);
							array2[0][7] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num, array[0]["Price"]), 100);
							array2[0][23] = _DiscountID;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array2[0][23], 0, TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(array2[0][7], 0, TextCompare: false))
							{
								array2[0][9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(array2[0][5], Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array2[0][5], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array2[0][7], 100)));
								array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][7]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " % off)";
							}
							else
							{
								array2[0][9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(array2[0][5], array2[0][8]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(array2[0][8], 0, TextCompare: false))
								{
									array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][8]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(array2[0][8], 0, TextCompare: false))
								{
									array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(-1, array2[0][8]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " extra)";
								}
								else
								{
									array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
								}
							}
						}
						else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array2[0][22])))
						{
							array2[0][9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(array2[0][5], array2[0][8]);
							array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][7]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " % off)";
						}
						else
						{
							array2[0][9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(array2[0][5], array2[0][8]);
							array2[0][10] = Strings.Format(RuntimeHelpers.GetObjectValue(array2[0][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array2[0][13], "Percentage", TextCompare: false))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, false, TextCompare: false))
							{
								array2[0][11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array2[0][12], 100), array2[0][9]);
							}
							else
							{
								array2[0][11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(array2[0][9], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array2[0][9], Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array2[0][12], 100))));
							}
						}
						else
						{
							array2[0][11] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array2[0][12], array2[0][3]);
						}
					}
				}
			}
			dataTable2.Columns[19].Expression = "[Price]";
			string empty = string.Empty;
			empty = " - ((isnull([Discount],0)/Qty)/(1+(Vat/100)))";
			dataTable2.Columns[20].Expression = "([Price] / (1 + (Vat / 100))) " + empty + " ";
			dataTable2.Columns[15].Expression = "[VatChargedPerUnit]*[QTY]";
			double num4 = Conversions.ToDouble(dataTable2.Compute("SUM(NPriceWithDiscount)", "1=1"));
			if (num4 == 0.0)
			{
				num4 = 1.0;
			}
			dataTable2.Columns[21].Expression = "(([NPriceWithDiscount]/" + Conversions.ToString(num4) + ")*" + Conversions.ToString(InvoiceLevelDisc) + ")/iif([Qty]=0,1,[Qty])";
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, true, TextCompare: false))
			{
				dataTable2.Columns[14].Expression = "iif([VatType]='Percentage',(([Vat])/100)*([PriceAfterDiscount]) ,[Vat])";
			}
			else if (IsInvoiceLevelDiscPercentage)
			{
				dataTable2.Columns[14].Expression = "iif([VatType]='Percentage',(([Vat])/100)*([NPriceWithDiscount]/iif([Qty]=0,1,[Qty]) - (([NPriceWithDiscount]/iif([Qty]=0,1,[Qty])) * " + Conversions.ToString(InvoiceLevelDisc / 100.0) + ")) ,[Vat])";
			}
			else
			{
				dataTable2.Columns[14].Expression = "iif([VatType]='Percentage',(([Vat])/100)*(([NPriceWithDiscount]/Qty) - MarketDiscValue) ,[Vat])";
			}
			dataTable2.AcceptChanges();
			gridProducts.DataSource = dataTable2;
			if ((dataTable2.Rows.Count == 1 && num2 == 0) ? true : false)
			{
				DataGridViewImageColumn dataGridViewImageColumn = new DataGridViewImageColumn();
				Image image = Image.FromFile(Application.StartupPath + "\\Images\\btnDelete.png");
				dataGridViewImageColumn.Image = image;
				gridProducts.Columns.Add(dataGridViewImageColumn);
			}
			ApplyGridSettings();
			Apply_Buy2Get1FreeDiscount();
			Apply_MarketingDiscount();
			UpdateExpressions();
			CalculateNetValues();
			gridProducts.ClearSelection();
			checked
			{
				if (gridProducts.RowCount != 0)
				{
					if (array2.Length == 0)
					{
						gridProducts.Rows[gridProducts.RowCount - 1].Selected = true;
						gridProducts.FirstDisplayedScrollingRowIndex = gridProducts.RowCount - 1;
					}
					else
					{
						int num5 = dataTable2.Rows.IndexOf(array2[0]);
						gridProducts.Rows[num5].Selected = true;
						gridProducts.FirstDisplayedScrollingRowIndex = num5;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbSearchProducts_MouseDown(object sender, MouseEventArgs e)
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

	private void gridProducts_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			bool flag = false;
			if (gridProducts.RowCount == 0)
			{
				return;
			}
			if (e.ColumnIndex == 25)
			{
				int rowIndex = gridProducts.CurrentCell.RowIndex;
				gridProducts.Rows.RemoveAt(rowIndex);
				Apply_Buy2Get1FreeDiscount();
			}
			else if (!blnRefund)
			{
				MyProject.Forms.frmDiscPOSPopUp.StartPosition = FormStartPosition.CenterParent;
				MyProject.Forms.frmDiscPOSPopUp.WindowState = FormWindowState.Normal;
				MyProject.Forms.frmDiscPOSPopUp.TouchName = Conversions.ToString(gridProducts.CurrentRow.Cells[2].Value);
				MyProject.Forms.frmDiscPOSPopUp.Qty = Conversions.ToDouble(gridProducts.CurrentRow.Cells[3].Value);
				MyProject.Forms.frmDiscPOSPopUp.Price = Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				MyProject.Forms.frmDiscPOSPopUp.IsProductDiscount = true;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridProducts.CurrentRow.Cells[7].Value, 0, TextCompare: false))
				{
					MyProject.Forms.frmDiscPOSPopUp.DiscAmt = Conversions.ToDouble(Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[8].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
					MyProject.Forms.frmDiscPOSPopUp.DiscType = EnumDisc.AmountDisc.ToString();
				}
				else
				{
					MyProject.Forms.frmDiscPOSPopUp.DiscAmt = Conversions.ToDouble(Strings.Format(0, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
					MyProject.Forms.frmDiscPOSPopUp.DiscType = EnumDisc.PercentDisc.ToString();
				}
				MyProject.Forms.frmDiscPOSPopUp.DiscP = Conversions.ToDouble(gridProducts.CurrentRow.Cells[7].Value);
				MyProject.Forms.frmDiscPOSPopUp.IsAdjustmentDiscount = false;
				MyProject.Forms.frmDiscPOSPopUp.CalledFrom = string.Empty;
				MyProject.Forms.frmDiscPOSPopUp.ShowDialog();
				string discType = MyProject.Forms.frmDiscPOSPopUp.DiscType;
				if ((!MyProject.Forms.frmDiscPOSPopUp.ApplyDiscChange && !MyProject.Forms.frmDiscPOSPopUp.ApplyQtyChange) ? true : false)
				{
					return;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(MyProject.Forms.frmDiscPOSPopUp.Qty, gridProducts.CurrentRow.Cells[3].Value, TextCompare: false) && MyProject.Forms.frmDiscPOSPopUp.ApplyQtyChange) ? true : false)
				{
					flag = true;
					gridProducts.CurrentRow.Cells[3].Value = MyProject.Forms.frmDiscPOSPopUp.Qty;
					gridProducts.CurrentRow.Cells[5].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridProducts.CurrentRow.Cells[4].Value, gridProducts.CurrentRow.Cells[3].Value);
				}
				double num = Conversions.ToDouble(Strings.Format(Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MyProject.Forms.frmDiscPOSPopUp.TextBoxValue.Text, "", TextCompare: false) == 0, 0, MyProject.Forms.frmDiscPOSPopUp.TextBoxValue.Text))), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				if ((num > 0.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.SetPrice.ToString(), TextCompare: false) != 0) ? true : false)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.AmountDisc.ToString(), TextCompare: false) == 0)
					{
						gridProducts.CurrentRow.Cells[8].Value = num;
						num = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(gridProducts.CurrentRow.Cells[3].Value, 0, TextCompare: false), -1.0 * num, num));
						gridProducts.CurrentRow.Cells[7].Value = 0;
						gridProducts.CurrentRow.Cells[9].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[5].Value, num);
						gridProducts.CurrentRow.Cells[10].Value = Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[8].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.PercentDisc.ToString(), TextCompare: false) == 0)
					{
						gridProducts.CurrentRow.Cells[7].Value = num;
						gridProducts.CurrentRow.Cells[8].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridProducts.CurrentRow.Cells[5].Value, num / 100.0);
						gridProducts.CurrentRow.Cells[9].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[5].Value, gridProducts.CurrentRow.Cells[8].Value);
						gridProducts.CurrentRow.Cells[10].Value = Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[7].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " % off)";
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.SetPrice.ToString(), TextCompare: false) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(gridProducts.CurrentRow.Cells[3].Value, 0, TextCompare: false))
					{
						double num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[5].Value, num));
						if (num2 < 0.0)
						{
							gridProducts.CurrentRow.Cells[8].Value = num2;
							gridProducts.CurrentRow.Cells[7].Value = 0;
							gridProducts.CurrentRow.Cells[9].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[5].Value, num2);
							gridProducts.CurrentRow.Cells[10].Value = Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(-1.0 * num2, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " extra)";
						}
						else if (num2 > 0.0)
						{
							gridProducts.CurrentRow.Cells[8].Value = num2;
							gridProducts.CurrentRow.Cells[7].Value = 0;
							gridProducts.CurrentRow.Cells[9].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[5].Value, num2);
							gridProducts.CurrentRow.Cells[10].Value = Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[8].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
						}
					}
					else
					{
						double num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[5].Value, num));
						if (num3 > 0.0)
						{
							gridProducts.CurrentRow.Cells[8].Value = num3 * -1.0;
							gridProducts.CurrentRow.Cells[9].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[5].Value, num3);
							gridProducts.CurrentRow.Cells[10].Value = Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(num3, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " extra)";
						}
						else if (num3 < 0.0)
						{
							gridProducts.CurrentRow.Cells[8].Value = num3 * -1.0;
							gridProducts.CurrentRow.Cells[9].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[5].Value, num3);
							gridProducts.CurrentRow.Cells[10].Value = Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[8].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
						}
					}
				}
				else if (((uint)((num == 0.0 && MyProject.Forms.frmDiscPOSPopUp.DiscP == 0.0 && MyProject.Forms.frmDiscPOSPopUp.DiscAmt == 0.0) ? 1 : 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.ClearDisc.ToString(), TextCompare: false) == 0) ? 1u : 0u)) != 0)
				{
					gridProducts.CurrentRow.Cells[8].Value = 0;
					gridProducts.CurrentRow.Cells[7].Value = 0;
					gridProducts.CurrentRow.Cells[9].Value = RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[5].Value);
					gridProducts.CurrentRow.Cells[10].Value = Strings.Format(RuntimeHelpers.GetObjectValue(gridProducts.CurrentRow.Cells[9].Value), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridProducts.CurrentRow.Cells[13].Value, "Percentage", TextCompare: false))
				{
					gridProducts.CurrentRow.Cells[11].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(gridProducts.CurrentRow.Cells[9].Value, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(gridProducts.CurrentRow.Cells[9].Value, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(gridProducts.CurrentRow.Cells[12].Value, 100))));
				}
				else
				{
					gridProducts.CurrentRow.Cells[11].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridProducts.CurrentRow.Cells[12].Value, gridProducts.CurrentRow.Cells[3].Value);
				}
			}
			else
			{
				MyProject.Forms.frmQtyChangeRefund.StartPosition = FormStartPosition.CenterParent;
				MyProject.Forms.frmQtyChangeRefund.WindowState = FormWindowState.Normal;
				MyProject.Forms.frmQtyChangeRefund.Qty = Conversions.ToInteger(gridProducts.CurrentRow.Cells[3].Value);
				MyProject.Forms.frmQtyChangeRefund.ShowDialog();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(MyProject.Forms.frmQtyChangeRefund.Qty, gridProducts.CurrentRow.Cells[3].Value, TextCompare: false))
				{
					gridProducts.CurrentRow.Cells[3].Value = MyProject.Forms.frmQtyChangeRefund.Qty;
					gridProducts.CurrentRow.Cells[5].Value = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridProducts.CurrentRow.Cells[4].Value, gridProducts.CurrentRow.Cells[3].Value), Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridProducts.CurrentRow.Cells[3].Value, gridProducts.CurrentRow.Cells[7].Value));
					gridProducts.CurrentRow.Cells[8].Value = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridProducts.CurrentRow.Cells[3].Value, gridProducts.CurrentRow.Cells[7].Value);
				}
			}
			if (flag)
			{
				Apply_Buy2Get1FreeDiscount();
			}
			Apply_MarketingDiscount();
			CalculateNetValues();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDiscount_Click(object sender, EventArgs e)
	{
		try
		{
			if (gridProducts.RowCount > 0)
			{
				double num = 0.0;
				DataTable dataTable = (DataTable)gridProducts.DataSource;
				if (dataTable.Rows.Count > 0)
				{
					num = Conversions.ToDouble(dataTable.Compute("Sum(NPriceWithDiscount)", "1=1"));
				}
				MyProject.Forms.frmDiscPOSPopUp.StartPosition = FormStartPosition.CenterParent;
				MyProject.Forms.frmDiscPOSPopUp.WindowState = FormWindowState.Normal;
				MyProject.Forms.frmDiscPOSPopUp.IsProductDiscount = false;
				MyProject.Forms.frmDiscPOSPopUp.Price = 0.0;
				MyProject.Forms.frmDiscPOSPopUp.Qty = 1.0;
				if (InvoiceLevelDisc != 0.0)
				{
					if (IsInvoiceLevelDiscPercentage)
					{
						string value = LabelDisc.Text;
						MyProject.Forms.frmDiscPOSPopUp.DiscP = Convert.ToDouble(Between(value, "(", "%"));
						MyProject.Forms.frmDiscPOSPopUp.DiscAmt = 0.0;
					}
					else
					{
						MyProject.Forms.frmDiscPOSPopUp.DiscAmt = Convert.ToDouble(LabelDiscAmt.Text);
						MyProject.Forms.frmDiscPOSPopUp.DiscP = 0.0;
					}
				}
				else
				{
					MyProject.Forms.frmDiscPOSPopUp.DiscAmt = 0.0;
					MyProject.Forms.frmDiscPOSPopUp.DiscP = 0.0;
				}
				MyProject.Forms.frmDiscPOSPopUp.IsAdjustmentDiscount = true;
				MyProject.Forms.frmDiscPOSPopUp.CalledFrom = string.Empty;
				MyProject.Forms.frmDiscPOSPopUp.ShowDialog();
				if (MyProject.Forms.frmDiscPOSPopUp.ApplyDiscChange)
				{
					string discType = MyProject.Forms.frmDiscPOSPopUp.DiscType;
					double num2 = Convert.ToDouble(MyProject.Forms.frmDiscPOSPopUp.TextBoxValue.Text);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.AmountDisc.ToString(), TextCompare: false) == 0)
					{
						InvoiceLevelDisc = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num2 * 100.0, Interaction.IIf(num == 0.0, 1, num)));
						flatDiscount = num2;
						IsInvoiceLevelDiscPercentage = false;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.PercentDisc.ToString(), TextCompare: false) == 0)
					{
						InvoiceLevelDisc = num2;
						IsInvoiceLevelDiscPercentage = true;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.ClearDisc.ToString(), TextCompare: false) == 0)
					{
						InvoiceLevelDisc = 0.0;
						IsInvoiceLevelDiscPercentage = true;
					}
					UpdateExpressions();
					CalculateNetValues();
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneItem"));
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

	public string Between(string value, string a, string b)
	{
		checked
		{
			try
			{
				int num = value.IndexOf(a);
				int num2 = value.LastIndexOf(b);
				if (num == -1)
				{
					return "";
				}
				if (num2 == -1)
				{
					return "";
				}
				int num3 = num + a.Length;
				if (num3 >= num2)
				{
					return "";
				}
				return value.Substring(num3, num2 - num3);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void btnTendered_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string commandText = "Select isnull(max(cast (additional_comments as int)),0) as comments from tblsales where isnumeric(additional_comments)=1 and shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "  group by convert(VARCHAR(10),sale_date,111) having convert(VARCHAR(10),sale_date,111)=convert(VARCHAR(10),getdate(),111)";
				TicketNumber = 0;
				try
				{
					TicketNumber = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					TicketNumber = 0;
					ProjectData.ClearProjectError();
				}
				TicketNumber++;
				if (gridProducts.RowCount > 0)
				{
					frmTenderPOSPopUp frmTenderPOSPopUp2 = new frmTenderPOSPopUp();
					frmTenderPOSPopUp2.StartPosition = FormStartPosition.CenterParent;
					frmTenderPOSPopUp2.WindowState = FormWindowState.Normal;
					frmTenderPOSPopUp2.SaleType = true;
					frmTenderPOSPopUp2.TotalAmount = Convert.ToDouble(lblNetTotal.Text);
					frmTenderPOSPopUp2.ShowDialog();
					if (!IsMultiPayment)
					{
						CashAmount = frmTenderPOSPopUp2.CashAmount;
						if (!(Convert.ToDouble(lblNetTotal.Text) <= CashAmount))
						{
							return;
						}
						FillModel();
						string strMsgIfPhyAuditExists = "";
						if (!new SaleAndReturnDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists, "", null, IsTouchPOS: true))
						{
							return;
						}
						PrintInvoice(mobjModel.SaleID);
						ReSetControls();
						btnHome_Click(null, null);
						if (PanelHeader.BackColor == Color.FromArgb(231, 76, 60))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								PanelHeader.BackColor = ColorTranslator.FromHtml("#536378");
							}
							else
							{
								PanelHeader.BackColor = Color.FromArgb(62, 108, 164);
							}
						}
						return;
					}
					frmMultiPaymentOptionsPOS frmMultiPaymentOptionsPOS2 = new frmMultiPaymentOptionsPOS();
					frmMultiPaymentOptionsPOS2.StartPosition = FormStartPosition.CenterParent;
					frmMultiPaymentOptionsPOS2.WindowState = FormWindowState.Normal;
					frmMultiPaymentOptionsPOS2.txtBillAmount.Text = lblNetTotal.Text;
					frmMultiPaymentOptionsPOS2.txtCashPayment.Text = Conversions.ToString(0.0);
					frmMultiPaymentOptionsPOS2.txtCreditPayment.Text = Conversions.ToString(0.0);
					frmMultiPaymentOptionsPOS2.ShowDialog();
					if (frmMultiPaymentOptionsPOS2.DialogResult != DialogResult.Cancel)
					{
						CashAmount = Convert.ToDouble(frmMultiPaymentOptionsPOS2.txtCashPayment.Text);
						CreditAmount = Convert.ToDouble(frmMultiPaymentOptionsPOS2.txtCreditPayment.Text);
						BalanceAmt = Convert.ToDouble(frmMultiPaymentOptionsPOS2.txtBalance.Text);
						FillModel();
						string strMsgIfPhyAuditExists2 = "";
						if (new SaleAndReturnDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists2))
						{
							PrintInvoice(mobjModel.SaleID);
							ReSetControls();
							btnHome_Click(null, null);
						}
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneItem"));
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(value) != 1.0) ? true : false)
			{
				btnTendered.Enabled = false;
			}
			else if (mobjControlList["btnTendered"] == null)
			{
				btnTendered.Enabled = false;
			}
			else
			{
				btnTendered.Enabled = true;
			}
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(value) != 1.0) ? true : false)
			{
				btnPark.Enabled = false;
				if (mobjControlList["btnPark"] == null)
				{
					btnParkedSales.Enabled = false;
				}
				else
				{
					btnParkedSales.Enabled = true;
				}
			}
			else if (mobjControlList["btnPark"] == null)
			{
				btnPark.Enabled = false;
				btnParkedSales.Enabled = false;
			}
			else
			{
				btnPark.Enabled = true;
				btnParkedSales.Enabled = true;
			}
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(value) != 1.0) ? true : false)
			{
				btnExchange.Enabled = false;
				BtnRefunded.Enabled = false;
			}
			else if (mobjControlList["btnExchange"] == null)
			{
				btnExchange.Enabled = false;
				BtnRefunded.Enabled = false;
			}
			else
			{
				btnExchange.Enabled = true;
				BtnRefunded.Enabled = true;
			}
			if ((((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) && Conversions.ToDouble(value) != 1.0) ? true : false)
			{
				btnDelete.Enabled = false;
			}
			else if (mobjControlList["btnDelete"] == null)
			{
				btnDelete.Enabled = false;
			}
			else
			{
				btnDelete.Enabled = true;
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				btnManagerMenu.Enabled = true;
			}
			else
			{
				btnManagerMenu.Enabled = false;
			}
			if (ModUtlVariables.gObjUserInfo.AllowPOSDiscountEditing)
			{
				btnDiscount.Enabled = true;
			}
			else
			{
				btnDiscount.Enabled = false;
			}
			if (global::Utility.Utility.IsTrialVersion && SaleAndReturnDAL.GetAll(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.POSCode, 0L).Rows.Count >= 50)
			{
				btnTendered.Enabled = false;
				BtnRefunded.Enabled = false;
				btnDelete.Enabled = false;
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

	public void FillCombos1(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos1
		this.FillCombos1(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjModel;
			saleAndReturn.SaleID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0, 0, mintPkId));
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable dataTable;
			double num;
			checked
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTableName.Text, string.Empty, TextCompare: false) != 0)
				{
					saleAndReturn.TableDesc = txtTableName.Text.ToString();
					saleAndReturn.TableId = (int)Math.Round(Conversion.Val(txtTableName.Tag.ToString()));
					saleAndReturn.TableStatus = txtStatus.Text.ToString();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text, string.Empty, TextCompare: false) != 0)
					{
						saleAndReturn.Customer.MemberID = 0;
						saleAndReturn.Customer.MemberName = txtCustomerName.Text;
					}
					else
					{
						saleAndReturn.Customer.MemberName = string.Empty;
					}
				}
				else
				{
					saleAndReturn.TableDesc = string.Empty;
					saleAndReturn.TableId = 0;
					saleAndReturn.TableStatus = string.Empty;
					saleAndReturn.Customer.MemberName = string.Empty;
				}
				saleAndReturn.ShowTagPrice = false;
				saleAndReturn.SaleDateTime = CBOCollectionDAL.GetServerDateTime();
				saleAndReturn.IsWebSale = false;
				saleAndReturn.CouponNO = string.Empty;
				saleAndReturn.GrossTotal = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0, Convert.ToDouble(LblLineTotalText.Text) * -1.0, Convert.ToDouble(LblLineTotalText.Text)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0)
				{
					saleAndReturn.MarketingDiscount = Convert.ToDouble(LblServiceCharges.Text);
				}
				else
				{
					saleAndReturn.MarketingDiscount = 0.0 - Convert.ToDouble(LblServiceCharges.Text);
				}
				saleAndReturn.AdjustmentAmount = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0, Convert.ToDouble(LabelDiscAmt.Text), 0.0 - Convert.ToDouble(LabelDiscAmt.Text)));
				saleAndReturn.VATAmount = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0, Convert.ToDouble(lblTaxText.Text) * -1.0, Convert.ToDouble(lblTaxText.Text)));
				saleAndReturn.NetTotal = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0, Convert.ToDouble(lblNetTotal.Text) * -1.0, Convert.ToDouble(lblNetTotal.Text)));
				saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
				saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
				saleAndReturn.HoldingSaleID = mintPkHoldingId;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0)
				{
					saleAndReturn.SaleReturningNo = SaleReturnID;
				}
				if (IsMultiPayment)
				{
					saleAndReturn.BalanceAmount = BalanceAmt;
				}
				if (IsMultiPayment)
				{
					if (dtTenderPaymentDetails != null)
					{
						saleAndReturn.CreditCardAmount = Conversions.ToDouble(dtTenderPaymentDetails.Compute("Sum(Amount)", "1=1"));
						saleAndReturn.CreditCard.CreditCardID = Conversions.ToInteger(dtTenderPaymentDetails.Rows[0]["CreditCardID"]);
					}
					saleAndReturn.IsMultiplePyaments = true;
				}
				else
				{
					saleAndReturn.CreditCardAmount = 0.0;
				}
				saleAndReturn.CashAmount = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0, CashAmount * -1.0, CashAmount));
				saleAndReturn.Comments = string.Empty;
				if (SelectedSalePersonId != 0)
				{
					saleAndReturn.Employee.ShopEmployeeID = SelectedSalePersonId;
				}
				saleAndReturn.CustomerEmployee.EmployeeName = txtWaiter.Text;
				saleAndReturn.AdditionalComments = TicketNumber.ToString();
				saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
				saleAndReturn.ActivityLog.ScreenTitle = "Sales and Return";
				saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				saleAndReturn.CustomerEmployee.DMNO = string.Empty;
				saleAndReturn.CustomerEmployee.DNO = string.Empty;
				if (IsMultiPayment)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Mixed;
				}
				else
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
				}
				if (IsMultiPayment)
				{
					if (dtTenderPaymentDetails != null)
					{
						foreach (DataRow row in dtTenderPaymentDetails.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Amount"])), 0, RuntimeHelpers.GetObjectValue(row["Amount"])), 0, TextCompare: false))
							{
								saleAndReturn.CreditCard.CreditCardID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["CreditCardId"])));
							}
						}
					}
				}
				else
				{
					saleAndReturn.CreditCard.CreditCardID = 0;
				}
				dataTable = (DataTable)gridProducts.DataSource;
				dataTable.AcceptChanges();
				num = 0.0;
				if (Conversion.Val(LblLineTotalText.Text.Replace(",", "")) == 0.0)
				{
					foreach (DataRow row2 in dataTable.Rows)
					{
						num += Math.Abs(Math.Round(Conversion.Val(row2[9].ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound));
					}
				}
			}
			foreach (DataRow row3 in dataTable.Rows)
			{
				double num2 = Conversion.Val(RuntimeHelpers.GetObjectValue(row3[4]));
				double qty = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) != 0, Conversion.Val(RuntimeHelpers.GetObjectValue(row3[3])), Conversion.Val(RuntimeHelpers.GetObjectValue(row3[3])) * -1.0));
				double unitPrice = num2;
				double tagedPrice = num2;
				SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(Conversions.ToInteger(row3[0]), Conversions.ToInteger(row3[6]), qty, unitPrice, tagedPrice);
				double num3 = 0.0;
				SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
				num3 = 0.0;
				saleAndReturnItems2.ProductCode = row3[1].ToString();
				SaleAndReturnItems saleAndReturnItems3 = saleAndReturnItems2;
				Type typeFromHandle = typeof(Math);
				object[] array = new object[3];
				object left = row3[8];
				Type typeFromHandle2 = typeof(Math);
				object[] array2 = new object[1];
				DataRow dataRow4 = row3;
				EnumProducts columnIndex = EnumProducts.Qty;
				array2[0] = RuntimeHelpers.GetObjectValue(dataRow4[(int)columnIndex]);
				object[] array3 = array2;
				bool[] array4 = new bool[1] { true };
				object right = NewLateBinding.LateGet(null, typeFromHandle2, "Abs", array3, null, null, array4);
				if (array4[0])
				{
					dataRow4[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				array[0] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(left, right);
				array[1] = pvtUnitDiscountRounding;
				array[2] = MidpointRounding.AwayFromZero;
				object[] array5 = array;
				bool[] array6 = new bool[3] { false, true, false };
				object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array5, null, null, array6);
				if (array6[1])
				{
					pvtUnitDiscountRounding = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[1]), typeof(int));
				}
				saleAndReturnItems3.ProductUnitDiscount = Conversions.ToDouble(value);
				saleAndReturnItems2.CouponDisc = 0m;
				try
				{
					if (double.IsNaN(Conversions.ToDouble(row3[11])))
					{
						saleAndReturnItems2.VATValue = 0.0;
					}
					else
					{
						saleAndReturnItems2.VATValue = Conversions.ToDouble(row3[11]);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					saleAndReturnItems2.VATValue = 0.0;
					ProjectData.ClearProjectError();
				}
				num3 = ((Conversion.Val(LblLineTotalText.Text.Replace(",", "")) != 0.0) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row3[9], Conversion.Val(LblLineTotalText.Text.Replace(",", "")))) : Conversions.ToDouble(Interaction.IIf(Conversion.Val(num) == 0.0, 0, Math.Abs(Conversion.Val(row3[9].ToString().Replace(",", ""))) / Conversion.Val(num))));
				saleAndReturnItems2.AvgCost = Conversions.ToDouble(row3[17]);
				saleAndReturnItems2.CustomerDiscountPerUnit = 0.0;
				saleAndReturnItems2.CustomerDiscount = 0.0;
				saleAndReturnItems2.LoyalityCashDiscount = 0.0;
				saleAndReturnItems2.LoyalityEarnedPoints = 0.0;
				saleAndReturnItems2.MarketingDiscountOnProduct = 0.0;
				saleAndReturnItems2.AdjustmentOnProduct = 0.0;
				saleAndReturnItems2.ProductBatchNo = "";
				saleAndReturnItems2.PackSize = Conversions.ToDouble(row3[16]);
				saleAndReturnItems2.Con_Unit = "Single";
				saleAndReturnItems2.Con_Factor = 0.0;
				saleAndReturnItems2.AdditionalTax = 0.0;
				saleAndReturnItems2.AdditionalTaxpercent = 0.0;
				saleAndReturnItems2.PriceForDiscount = Conversions.ToDouble(row3[19]);
				saleAndReturnItems2.PriceAfterDiscount = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3[20])), 0, RuntimeHelpers.GetObjectValue(row3[20])));
				saleAndReturnItems2.VatOnRetailPrice = Conversions.ToDouble(row3[18]);
				saleAndReturnItems2.VatChargedPerUnit = Conversions.ToDouble(row3[14]);
				saleAndReturnItems2.VATValue = Conversions.ToDouble(row3[14]);
				saleAndReturnItems2.VatFactor = Conversions.ToDouble(row3[12]);
				saleAndReturnItems2.VatType = Conversions.ToString(row3[13]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0)
				{
					saleAndReturnItems2.MarketingDiscountOnProduct = Math.Round(num3 * Conversion.Val(LblServiceCharges.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
				}
				else
				{
					saleAndReturnItems2.MarketingDiscountOnProduct = 0.0 - Math.Round(num3 * Conversion.Val(LblServiceCharges.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Refund", TextCompare: false) == 0)
				{
					saleAndReturnItems2.AdjustmentOnProduct = Math.Round(num3 * Conversion.Val(LabelDiscAmt.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
				}
				else
				{
					saleAndReturnItems2.AdjustmentOnProduct = 0.0 - Math.Round(num3 * Conversion.Val(LabelDiscAmt.Text.Replace(",", "")), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3[23])))
				{
					saleAndReturnItems2.ProductDiscountID = Conversion.Val(RuntimeHelpers.GetObjectValue(row3[23]));
				}
				else
				{
					saleAndReturnItems2.ProductDiscountID = 0.0;
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3[22])))
				{
					saleAndReturnItems2.DiscCategory = Conversions.ToString(row3[22]);
				}
				else
				{
					saleAndReturnItems2.DiscCategory = "";
				}
				saleAndReturnItems2 = null;
				if (saleAndReturnItems.Qty != 0.0)
				{
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
				}
			}
			if ((dtTenderPaymentDetails != null && IsMultiPayment) ? true : false)
			{
				foreach (DataRow row4 in dtTenderPaymentDetails.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row4["Amount"])), 0, RuntimeHelpers.GetObjectValue(row4["Amount"])), 0, TextCompare: false))
					{
						TenderPaymentDetails tenderPaymentDetails = new TenderPaymentDetails();
						TenderPaymentDetails tenderPaymentDetails2 = tenderPaymentDetails;
						tenderPaymentDetails2.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						tenderPaymentDetails2.TenderId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row4["CreditCardId"]));
						tenderPaymentDetails2.TenderAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row4["Amount"]));
						tenderPaymentDetails2.RefNo = Convert.ToString(RuntimeHelpers.GetObjectValue(row4["Ref No"]));
						tenderPaymentDetails2.CardNo = row4["CardNo"].ToString();
						tenderPaymentDetails2.CardHolderName = row4["CardHolderName"].ToString();
						tenderPaymentDetails2 = null;
						saleAndReturn.ListOfTenderPaymentDetails.Add(tenderPaymentDetails);
					}
				}
			}
			saleAndReturn = null;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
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
		try
		{
			lblNetTotal.Visible = false;
			LabelTotal.Visible = false;
			lblLineTotal.Visible = false;
			LblLineTotalText.Visible = false;
			lblSub.Visible = false;
			lblSubText.Visible = false;
			lblTax.Visible = false;
			lblVat.Visible = false;
			LblQty.Visible = false;
			lblTaxText.Visible = false;
			LblLineTotalText.Text = "";
			lblNetTotal.Text = "";
			lblSubText.Text = "";
			lblTaxText.Text = "";
			LineItemTotal = 0.0;
			SubTotal = 0.0;
			IsInvoiceLevelDiscPercentage = true;
			ServiceCharges = 0.0;
			InvoiceLevelDisc = 0.0;
			lblDiscount.Visible = false;
			LabelDisc.Visible = false;
			LabelDisc.Text = "";
			LabelDiscAmt.Visible = false;
			LabelDiscAmt.Text = "";
			FillCombos();
			CashAmount = 0.0;
			CreditAmount = 0.0;
			mintPkId = 0;
			mintPkHoldingId = 0;
			gridProducts.DataSource = null;
			gridProducts.Columns.Clear();
			blnRefund = false;
			btnDiscount.Visible = true;
			btnTendered.Visible = true;
			btnPark.Visible = true;
			BtnRefunded.Visible = false;
			dtTenderPaymentDetails = null;
			IsMultiPayment = false;
			lblService.Visible = false;
			LblServiceCharges.Visible = false;
			InvoiceServiceCharges = 0.0;
			BalanceAmt = 0.0;
			txtSearchProducts.Text = string.Empty;
			if (ModUtlVariables.gblnRestaurant_Sales)
			{
				txtTableName.Text = string.Empty;
				txtTableName.Tag = 0;
				txtStatus.Text = string.Empty;
				txtCustomerName.Text = string.Empty;
				txtWaiter.Text = string.Empty;
				SelectedSalePersonId = 0;
				allowedWaiteraddition = "True";
				BtnSave.Visible = false;
				BtnProvisionalBill.Visible = false;
				string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3")))
				{
					btnloadtables.Visible = true;
					btnServiceCharges.Visible = true;
				}
				else
				{
					btnloadtables.Visible = false;
					btnServiceCharges.Visible = false;
				}
				gridProducts.DataSource = null;
				gridProducts.Columns.Clear();
			}
			btnDelete.Visible = false;
			btnPrint.Visible = false;
			LabelProductGroup.Text = "";
			RefundedSale = false;
			isSaleRefundAble = true;
			txtSearchProducts.Focus();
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
		try
		{
			try
			{
				btnRefund.Image = Image.FromFile(Application.StartupPath + "\\Images\\refund.png");
				BtnRefunded.Image = Image.FromFile(Application.StartupPath + "\\Images\\Refunded.png");
				btnClose.Image = Image.FromFile(Application.StartupPath + "\\Images\\Logout.png");
				btnPark.Image = Image.FromFile(Application.StartupPath + "\\Images\\Hold.png");
				btnParkedSales.Image = Image.FromFile(Application.StartupPath + "\\Images\\hold_sale.png");
				btnTendered.Image = Image.FromFile(Application.StartupPath + "\\Images\\Tender.png");
				btnHome.Image = Image.FromFile(Application.StartupPath + "\\Images\\PosHome.png");
				btnBackPark.Image = Image.FromFile(Application.StartupPath + "\\Images\\PosHome.png");
				btnloadtables.Image = Image.FromFile(Application.StartupPath + "\\Images\\select_table.png");
				BtnSave.Image = Image.FromFile(Application.StartupPath + "\\Images\\Kitchen Receipt.png");
				BtnProvisionalBill.Image = Image.FromFile(Application.StartupPath + "\\Images\\provisional_bill.png");
				btnExchange.Image = Image.FromFile(Application.StartupPath + "\\Images\\exchange.png");
				btnRefund.Image = Image.FromFile(Application.StartupPath + "\\Images\\search_pos.png");
				btnDelete.Image = Image.FromFile(Application.StartupPath + "\\Images\\deleted_pos.png");
				btnDiscount.Image = Image.FromFile(Application.StartupPath + "\\Images\\Discount.png");
				btnServiceCharges.Image = Image.FromFile(Application.StartupPath + "\\Images\\Service Charges.png");
				btnPark.Image = Image.FromFile(Application.StartupPath + "\\Images\\hold.jpg");
				btnTendered.Image = Image.FromFile(Application.StartupPath + "\\Images\\tender_new.png");
				btnManagerMenu.Image = Image.FromFile(Application.StartupPath + "\\Images\\Manager.jpg");
				try
				{
					btnShopClosing.Image = Image.FromFile(Application.StartupPath + "\\Images\\Day_End_Closing.png");
					object obj = "Day End Closing";
					ToolTip1.SetToolTip(btnShopClosing, Conversions.ToString(obj));
					btnPOSClosing.Image = Image.FromFile(Application.StartupPath + "\\Images\\pos.jpg");
					string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3))
					{
						btnPOSClosing.Enabled = true;
						btnShopClosing.Enabled = true;
					}
					else
					{
						btnPOSClosing.Enabled = false;
						btnShopClosing.Enabled = false;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					btnPOSClosing.Image = Image.FromFile(Application.StartupPath + "\\Images\\pos.jpg");
					ProjectData.ClearProjectError();
				}
				btnNew.Image = Image.FromFile(Application.StartupPath + "\\Images\\newbtn.png");
				btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard icon.png");
				btnHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\helpSmall.png");
				Button1.Image = Image.FromFile(Application.StartupPath + "\\Images\\servant-outline.png");
				btnHelp.FlatStyle = FlatStyle.Flat;
				btnHelp.FlatAppearance.BorderSize = 0;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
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

	private void UpdateExpressions()
	{
		try
		{
			DataTable dataTable = (DataTable)gridProducts.DataSource;
			dataTable.AcceptChanges();
			double num = 0.0;
			double num2 = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				num = Conversions.ToDouble(dataTable.Compute("Sum(NPriceWithDiscount)", "1=1"));
			}
			if (InvoiceLevelDisc != 0.0)
			{
				num2 = num * InvoiceLevelDisc / 100.0;
			}
			if (InvoiceServiceCharges != 0.0 && !IsInvoiceLevelDiscPercentage)
			{
				InvoiceServiceCharges = num * InvoiceServiceCharges / 100.0;
			}
			string empty = string.Empty;
			empty = " - (isnull([Discount],0)/(1+(Vat/100)))";
			empty += " - (isnull([MarketDiscValue],0)/(1+(Vat/100)))";
			double num3 = 1.0;
			if (dataTable.Rows.Count > 0)
			{
				num3 = Conversions.ToDouble(dataTable.Compute("SUM(NPriceWithDiscount)", "1=1"));
			}
			if (num3 == 0.0)
			{
				num3 = 1.0;
			}
			dataTable.Columns[19].Expression = "[Price]";
			dataTable.Columns[21].Expression = "(([NPriceWithDiscount]/" + Conversions.ToString(num3) + ")*" + Conversions.ToString(Conversion.Val(num2)) + ")/iif([Qty]=0,1,[Qty])";
			dataTable.Columns[20].Expression = "([Price] / (1 + (Vat / 100))) " + empty + " ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, true, TextCompare: false))
			{
				dataTable.Columns[14].Expression = "iif([VatType]='Percentage',(([Vat])/100)*([PriceAfterDiscount]) ,[Vat])";
			}
			else if (IsInvoiceLevelDiscPercentage)
			{
				dataTable.Columns[14].Expression = "iif([VatType]='Percentage',(([Vat])/100)*([NPriceWithDiscount]/Qty - (([NPriceWithDiscount]/Qty) * " + Conversions.ToString(InvoiceLevelDisc / 100.0) + ")) ,[Vat])";
			}
			else
			{
				dataTable.Columns[14].Expression = "iif([VatType]='Percentage',(([Vat])/100)*(([NPriceWithDiscount]/Qty) - MarketDiscValue) ,[Vat])";
			}
			dataTable.AcceptChanges();
			gridProducts.Update();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnRefund_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				frmPOS_Load(this, null);
				LabelProductGroup.Visible = true;
				btnHome.Text = " ";
				LabelProductGroup.Text = "Refund Sale";
				btnloadtables.Visible = false;
				LabelProductGroup.Text = "";
				txtSearchProducts.Visible = false;
				btnHelp.Visible = false;
				FlowLayoutPanelProducts.Controls.Clear();
				TextBox textBox = new TextBox();
				System.Drawing.Size size = new System.Drawing.Size(210, 47);
				textBox.Size = size;
				textBox.Name = "TextBoxID";
				textBox.Visible = false;
				textBox.Font = new Font("Microsoft Sans Serif", 22f);
				textBox.Leave += RefundSaleSearch_Click;
				textBox.KeyPress += RefundSaleSearch_KeyPress;
				FlowLayoutPanelProducts.Controls.Add(textBox);
				Button button = new Button();
				button.Click += RefundSaleSearch_Click;
				size = new System.Drawing.Size(46, 40);
				button.Size = size;
				button.FlatStyle = FlatStyle.Flat;
				button.FlatAppearance.BorderSize = 0;
				button.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSsearch.png");
				button.Visible = false;
				FlowLayoutPanelProducts.Controls.Add(button);
				Button button2 = new Button();
				button2.Click += btnOSK_Click;
				size = new System.Drawing.Size(46, 40);
				button2.Size = size;
				button2.FlatStyle = FlatStyle.Flat;
				button2.FlatAppearance.BorderSize = 0;
				button2.Visible = false;
				button2.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard icon.png");
				ToolTip1.SetToolTip(button2, "Display On-Screen Keyboard");
				FlowLayoutPanelProducts.Controls.Add(button2);
				btnExchange.Enabled = false;
				frmSearchReceiptPopup frmSearchReceiptPopup2 = new frmSearchReceiptPopup();
				frmSearchReceiptPopup2.StartPosition = FormStartPosition.Manual;
				frmSearchReceiptPopup2.Width = PanelProductsNew.Width;
				frmSearchReceiptPopup2.Height = PanelProductsNew.Height - 4;
				Point location = new Point(PanelProductsNew.Location.X, PanelProductsNew.Location.Y + 75);
				frmSearchReceiptPopup2.Location = location;
				frmSearchReceiptPopup2.WindowState = FormWindowState.Normal;
				frmSearchReceiptPopup2.ShowDialog();
				if (frmSearchReceiptPopup2.SaleId > 0)
				{
					textBox.Text = Conversions.ToString(frmSearchReceiptPopup2.SaleId);
					RefundSaleSearch_Click(textBox, new EventArgs());
					btnPrint.Enabled = true;
				}
				else
				{
					btnPrint.Enabled = true;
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

	private void RefundSaleSearch_Click(object sender, EventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)FlowLayoutPanelProducts.Controls["TextBoxID"];
			SaleReturnID = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(textBox.Text, string.Empty, TextCompare: false) == 0, 0, textBox.Text))));
			mintPkId = SaleReturnID;
			if (SaleReturnID == 0)
			{
				return;
			}
			DataTable pOSSaleItems = SaleAndReturnDAL.GetPOSSaleItems(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SaleReturnID);
			pOSSaleItems.Columns[0].Expression = "0";
			pOSSaleItems.AcceptChanges();
			if (pOSSaleItems.Rows.Count > 0)
			{
				InvoiceLevelDisc = 0.0;
				InvoiceServiceCharges = 0.0;
				double num = 0.0;
				foreach (DataRow row in pOSSaleItems.Rows)
				{
					InvoiceLevelDisc = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(InvoiceLevelDisc, row["InvoiceLevelDiscount"]));
					InvoiceServiceCharges = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(InvoiceServiceCharges, row["MarketDiscValue"]));
					num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, row["TPrice"]));
				}
				foreach (DataRow row2 in pOSSaleItems.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row2["Tprice"], 0, TextCompare: false))
					{
						RefundedSale = true;
						continue;
					}
					RefundedSale = false;
					break;
				}
				foreach (DataRow row3 in pOSSaleItems.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3["Tprice"], 0, TextCompare: false))
					{
						isSaleRefundAble = false;
						break;
					}
				}
				InvoiceServiceCharges = 0.0 - InvoiceServiceCharges;
				ServiceCharges = InvoiceServiceCharges;
				IsServiceChargesPercentage = false;
				if (isSaleRefundAble)
				{
					InvoiceLevelDisc = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(InvoiceLevelDisc, Interaction.IIf(num > 0.0, num, 1)), 100)));
				}
				else if (RefundedSale)
				{
					InvoiceLevelDiscValue = 0.0 - InvoiceLevelDisc;
					InvoiceLevelDisc = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(InvoiceLevelDisc, Interaction.IIf(num == 0.0, 1, num)), 100)));
				}
				else
				{
					InvoiceLevelDiscValue = 0.0 - InvoiceLevelDisc;
					InvoiceLevelDisc = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(InvoiceLevelDisc, Interaction.IIf(num == 0.0, 1, num)), 100)));
				}
				pOSSaleItems.Columns.Remove("InvoiceLevelDiscount");
				gridProducts.DataSource = null;
				gridProducts.Columns.Clear();
				gridProducts.DataSource = pOSSaleItems;
				DataGridViewImageColumn dataGridViewImageColumn = new DataGridViewImageColumn();
				Image image = Image.FromFile(Application.StartupPath + "\\Images\\btnDelete.png");
				dataGridViewImageColumn.Image = image;
				gridProducts.Columns.Add(dataGridViewImageColumn);
				if (ModUtlVariables.gblnRestaurant_Sales)
				{
					string strSql = "select EmployeeName,employee_id,TableStatus,Cust_name,TableDesc from tblSales where sale_id= " + Conversions.ToString(mintPkId) + " and shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
					if (dataTable.Rows.Count > 0)
					{
						txtWaiter.Text = Conversions.ToString(dataTable.Rows[0]["EmployeeName"]);
						if (!string.IsNullOrEmpty(Conversions.ToString(dataTable.Rows[0]["TableDesc"])))
						{
							txtStatus.Text = "Free";
						}
						txtTableName.Text = Conversions.ToString(dataTable.Rows[0]["TableDesc"]);
						txtCustomerName.Text = Conversions.ToString(dataTable.Rows[0]["Cust_name"]);
					}
				}
				ApplyGridSettings("REFUND");
				blnRefund = true;
				CalculateNetValues();
				UpdateExpressions();
				gridProducts.ClearSelection();
				BtnRefunded.Visible = true;
				BtnRefunded.BringToFront();
				btnDiscount.Visible = false;
				btnTendered.Visible = false;
				btnPark.Visible = false;
				btnServiceCharges.Visible = false;
				btnDelete.Visible = true;
				btnDelete.BringToFront();
				btnPrint.FlatAppearance.BorderSize = 0;
				btnPrint.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
				btnPrint.ImageKey = "Print";
				btnPrint.Visible = true;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Transaction not found");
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

	private void RefundSaleSearch_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar == Convert.ToChar(13))
			{
				RefundSaleSearch_Click(null, null);
			}
			TextBox textBox = (TextBox)FlowLayoutPanelProducts.Controls["TextBoxID"];
			if (!char.IsDigit(e.KeyChar) & (e.KeyChar != Convert.ToChar(8)))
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

	private void BtnRefunded_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (gridProducts.RowCount <= 0)
				{
					return;
				}
				if (!isSaleRefundAble)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("System cannot refund this receipt because some items have already been refunded.");
					return;
				}
				FillModel("Refund");
				string strMsgIfPhyAuditExists = "";
				if (!new SaleAndReturnDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists))
				{
					return;
				}
				PrintInvoice(mobjModel.SaleID);
				ReSetControls();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				btnHome.Text = string.Empty;
				LabelProductGroup.Text = string.Empty;
				txtSearchProducts.Visible = true;
				btnHelp.Visible = true;
				FlowLayoutPanelProducts.Controls.Clear();
				int num = dtTouchGroup.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4 || num2 > 28)
					{
						break;
					}
					if (num2 == 28)
					{
						Label label = new Label();
						label.Text = "";
						System.Drawing.Size size = new System.Drawing.Size(276, 73);
						label.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label);
						Button button = new Button();
						button.Text = "<";
						button.Tag = "0";
						button.BackColor = Color.WhiteSmoke;
						button.Enabled = false;
						size = new System.Drawing.Size(46, 47);
						button.Size = size;
						button.FlatStyle = FlatStyle.Flat;
						button.FlatAppearance.BorderSize = 0;
						button.Click += btnNavigateGroups_Click;
						FlowLayoutPanelProducts.Controls.Add(button);
						Button button2 = new Button();
						button2.Text = ">";
						button2.Tag = "28";
						button2.BackColor = Color.WhiteSmoke;
						size = new System.Drawing.Size(46, 47);
						button2.Size = size;
						button2.FlatStyle = FlatStyle.Flat;
						button2.FlatAppearance.BorderSize = 0;
						button2.Click += btnNavigateGroups_Click;
						FlowLayoutPanelProducts.Controls.Add(button2);
						Label label2 = new Label();
						label2.Text = "";
						size = new System.Drawing.Size(276, 73);
						label2.Size = size;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							label2.BackColor = ColorTranslator.FromHtml("#536378");
						}
						else
						{
							label2.BackColor = Color.FromArgb(39, 43, 48);
						}
						FlowLayoutPanelProducts.Controls.Add(label2);
					}
					else
					{
						Button button3 = new Button();
						button3.Text = dtTouchGroup.Rows[num2]["Touch_Group_Name"].ToString();
						button3.AccessibleDescription = dtTouchGroup.Rows[num2]["Touch_Group_Name"].ToString();
						button3.Tag = dtTouchGroup.Rows[num2]["Touch_Group_ID"].ToString();
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num2]["Color"])))
						{
							button3.BackColor = Color.FromArgb(36, 99, 163);
						}
						else
						{
							string str = Strings.Replace(Conversions.ToString(dtTouchGroup.Rows[num2]["Color"]), "#", "");
							string value = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 1, 2)));
							string value2 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 3, 2)));
							string value3 = Conversions.ToString(Conversion.Val("&H" + Strings.Mid(str, 5, 2)));
							button3.BackColor = Color.FromArgb(Conversions.ToInteger(value), Conversions.ToInteger(value2), Conversions.ToInteger(value3));
						}
						System.Drawing.Size size = new System.Drawing.Size(111, 100);
						button3.Size = size;
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTouchGroup.Rows[num2]["Product_pic"])) && dtTouchGroup.Rows[num2]["product_pic"].ToString().Length > 0)
						{
							try
							{
								button3.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\Groups\\" + dtTouchGroup.Rows[num2]["product_pic"].ToString() + "");
								button3.BackgroundImageLayout = ImageLayout.Stretch;
								button3.Text = string.Empty;
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ProjectData.ClearProjectError();
							}
						}
						button3.FlatStyle = FlatStyle.Flat;
						button3.FlatAppearance.BorderSize = 0;
						button3.ForeColor = Color.White;
						button3.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
						button3.Click += btnLoadGroupProducts_Click;
						FlowLayoutPanelProducts.Controls.Add(button3);
					}
					num2++;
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

	private void btnExchange_Click(object sender, EventArgs e)
	{
		try
		{
			if ((PanelHeader.BackColor == Color.FromArgb(62, 108, 164)) | (PanelHeader.BackColor == ColorTranslator.FromHtml("#536378")))
			{
				PanelHeader.BackColor = Color.FromArgb(231, 76, 60);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				PanelHeader.BackColor = ColorTranslator.FromHtml("#536378");
			}
			else
			{
				PanelHeader.BackColor = Color.FromArgb(62, 108, 164);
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

	private void btnParkedSales_Click(object sender, EventArgs e)
	{
		try
		{
			gridParkedSales.DataSource = null;
			gridParkedSales.Columns.Clear();
			PanelPark.BackColor = Color.FromArgb(39, 43, 48);
			PanelProducts.Hide();
			PanelDetail.Hide();
			PanelTotal.Hide();
			GrpDetail.Controls.Add(PanelPark);
			PanelPark.BringToFront();
			PanelPark.Visible = true;
			txtSearchProducts.Visible = false;
			btnHelp.Visible = false;
			DataTable pOSholdingSales = SaleAndReturnDAL.GetPOSholdingSales(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (pOSholdingSales.Rows.Count > 0)
			{
				gridParkedSales.Columns.Clear();
				gridParkedSales.DataSource = pOSholdingSales;
				DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
				dataGridViewButtonColumn.HeaderText = "";
				dataGridViewButtonColumn.Text = "Retrieve";
				dataGridViewButtonColumn.UseColumnTextForButtonValue = true;
				dataGridViewButtonColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
				dataGridViewButtonColumn.FlatStyle = FlatStyle.Popup;
				dataGridViewButtonColumn.CellTemplate.Style.BackColor = Color.FromArgb(26, 188, 156);
				dataGridViewButtonColumn.CellTemplate.Style.ForeColor = Color.White;
				DataGridViewImageColumn dataGridViewImageColumn = new DataGridViewImageColumn();
				Image image = ((mobjControlList["btnDeleteHold"] == null) ? Image.FromFile(Application.StartupPath + "\\Images\\btnDeleteHold_gray.png") : Image.FromFile(Application.StartupPath + "\\Images\\btnDeleteHold.png"));
				dataGridViewImageColumn.Image = image;
				gridParkedSales.Columns.Add(dataGridViewButtonColumn);
				gridParkedSales.Columns.Add(dataGridViewImageColumn);
				ApplyGridSettings("HOLDING");
				gridParkedSales.ClearSelection();
			}
			btnExchange.Enabled = false;
			SetColors();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnPark_Click(object sender, EventArgs e)
	{
		try
		{
			if (gridProducts.RowCount > 0)
			{
				FillModel();
				if (mobjModel.HoldingSaleID == 0)
				{
					if (new SaleAndReturnDAL().AddToHold(mobjModel, global::Utility.Utility.EnumActions.Save))
					{
						ReSetControls();
					}
				}
				else if (new SaleAndReturnDAL().AddToHold(mobjModel, global::Utility.Utility.EnumActions.Update))
				{
					ReSetControls();
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneItem"));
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

	private void btnBackPark_Click(object sender, EventArgs e)
	{
		try
		{
			frmPOS_Load(this, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void gridParkedSales_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (e.ColumnIndex == 6)
			{
				frmPOS_Load(this, null);
				string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				mintPkHoldingId = Conversions.ToInteger(gridParkedSales.CurrentRow.Cells[0].Value);
				string text = "";
				string text2 = "";
				int num = 0;
				if (ModUtlVariables.gblnRestaurant_Sales)
				{
					if (!string.IsNullOrEmpty(Conversions.ToString(gridParkedSales.CurrentRow.Cells[5].Value)))
					{
						string strSql = "select EmployeeName,employee_id,TableStatus,Cust_name,TableId from tblSalesHolding where sale_id=" + Conversions.ToString(mintPkHoldingId);
						DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
						if (dataTable.Rows.Count > 0)
						{
							txtWaiter.Text = Conversions.ToString(dataTable.Rows[0]["EmployeeName"]);
							txtStatus.Text = Conversions.ToString(dataTable.Rows[0]["TableStatus"]);
							txtTableName.Text = Conversions.ToString(gridParkedSales.CurrentRow.Cells[5].Value);
							txtCustomerName.Text = Conversions.ToString(dataTable.Rows[0]["Cust_name"]);
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0) | ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3")))
							{
								BtnSave.Visible = true;
								BtnProvisionalBill.Visible = true;
							}
							txtTableName.Tag = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["TableId"]);
						}
					}
					else
					{
						string strSql2 = "select EmployeeName,employee_id from tblSalesHolding where sale_id=" + Conversions.ToString(mintPkHoldingId);
						DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql2);
						try
						{
							if (dataTable2.Rows.Count > 0)
							{
								txtWaiter.Text = Conversions.ToString(dataTable2.Rows[0]["EmployeeName"]);
								SelectedSalePersonId = Conversions.ToInteger(dataTable2.Rows[0]["employee_id"]);
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							text2 = "";
							txtWaiter.Text = text2;
							SelectedSalePersonId = 0;
							ProjectData.ClearProjectError();
						}
					}
				}
				DataTable pOSholdingSaleItems = SaleAndReturnDAL.GetPOSholdingSaleItems(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, mintPkHoldingId);
				pOSholdingSaleItems.Columns[0].Expression = "0";
				InvoiceLevelDisc = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridParkedSales.CurrentRow.Cells[4].Value)), 0, RuntimeHelpers.GetObjectValue(gridParkedSales.CurrentRow.Cells[4].Value))));
				InvoiceServiceCharges = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridParkedSales.CurrentRow.Cells[3].Value)), 0, RuntimeHelpers.GetObjectValue(gridParkedSales.CurrentRow.Cells[3].Value))));
				IsServiceChargesPercentage = false;
				ServiceCharges = InvoiceServiceCharges;
				pOSholdingSaleItems.AcceptChanges();
				gridProducts.DataSource = null;
				gridProducts.Columns.Clear();
				gridProducts.DataSource = pOSholdingSaleItems;
				pOSholdingSaleItems.Columns[14].Expression = "iif([VatType]='Percentage',(([Vat])/100)*([PriceAfterDiscount]) , [Vat])";
				pOSholdingSaleItems.Columns[15].Expression = "[VatChargedPerUnit]*[QTY]";
				DataGridViewImageColumn dataGridViewImageColumn = new DataGridViewImageColumn();
				Image image = Image.FromFile(Application.StartupPath + "\\Images\\btnDelete.png");
				dataGridViewImageColumn.Image = image;
				gridProducts.Columns.Add(dataGridViewImageColumn);
				ApplyGridSettings();
				PanelProducts.Visible = true;
				PanelDetail.Visible = true;
				PanelTotal.Visible = true;
				GrpDetail.Controls.Remove(PanelPark);
				PanelPark.SendToBack();
				PanelPark.Visible = false;
				CalculateNetValuesforParkedSales();
				UpdateExpressions();
				gridProducts.ClearSelection();
				txtSearchProducts.Visible = true;
				btnHelp.Visible = true;
			}
			if (e.ColumnIndex == 7 && mobjControlList["btnDeleteHold"] != null)
			{
				mobjModel = new SaleAndReturn();
				SaleAndReturn saleAndReturn = mobjModel;
				saleAndReturn.HoldingSaleID = Conversions.ToInteger(gridParkedSales.CurrentRow.Cells[0].Value);
				saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				saleAndReturn.TableDesc = string.Empty;
				saleAndReturn.TableId = 0;
				saleAndReturn = null;
				if (new SaleAndReturnDAL().AddToHold(mobjModel, global::Utility.Utility.EnumActions.Delete))
				{
					btnParkedSales_Click(null, null);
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

	private void btnServiceCharges_Click(object sender, EventArgs e)
	{
		try
		{
			if (gridProducts.RowCount > 0)
			{
				double num = 0.0;
				DataTable dataTable = (DataTable)gridProducts.DataSource;
				if (dataTable.Rows.Count > 0)
				{
					num = Conversions.ToDouble(dataTable.Compute("Sum(NPriceWithDiscount)", "1=1"));
				}
				MyProject.Forms.frmDiscPOSPopUp.StartPosition = FormStartPosition.CenterParent;
				MyProject.Forms.frmDiscPOSPopUp.WindowState = FormWindowState.Normal;
				MyProject.Forms.frmDiscPOSPopUp.IsProductDiscount = false;
				MyProject.Forms.frmDiscPOSPopUp.Price = 0.0;
				MyProject.Forms.frmDiscPOSPopUp.Qty = 1.0;
				MyProject.Forms.frmDiscPOSPopUp.SrviceCharges = true;
				if (InvoiceServiceCharges != 0.0)
				{
					if (IsServiceChargesPercentage)
					{
						string text = LblServiceCharges.Text;
						MyProject.Forms.frmDiscPOSPopUp.DiscP = ServiceCharges;
						MyProject.Forms.frmDiscPOSPopUp.DiscAmt = 0.0;
					}
					else
					{
						MyProject.Forms.frmDiscPOSPopUp.DiscAmt = Convert.ToDouble(LblServiceCharges.Text);
						MyProject.Forms.frmDiscPOSPopUp.DiscP = 0.0;
					}
				}
				else
				{
					MyProject.Forms.frmDiscPOSPopUp.DiscAmt = 0.0;
					MyProject.Forms.frmDiscPOSPopUp.DiscP = 0.0;
				}
				MyProject.Forms.frmDiscPOSPopUp.CalledFrom = string.Empty;
				MyProject.Forms.frmDiscPOSPopUp.IsAdjustmentDiscount = false;
				MyProject.Forms.frmDiscPOSPopUp.ShowDialog();
				if (MyProject.Forms.frmDiscPOSPopUp.ApplyDiscChange)
				{
					string discType = MyProject.Forms.frmDiscPOSPopUp.DiscType;
					double num2 = Convert.ToDouble(MyProject.Forms.frmDiscPOSPopUp.TextBoxValue.Text);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.AmountDisc.ToString(), TextCompare: false) == 0)
					{
						ServiceCharges = num2;
						InvoiceServiceCharges = num2;
						IsServiceChargesPercentage = false;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.PercentDisc.ToString(), TextCompare: false) == 0)
					{
						ServiceCharges = num2;
						InvoiceServiceCharges = num2;
						IsServiceChargesPercentage = true;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(discType, EnumDisc.ClearDisc.ToString(), TextCompare: false) == 0)
					{
						ServiceCharges = 0.0;
						InvoiceServiceCharges = 0.0;
						IsServiceChargesPercentage = true;
					}
					UpdateExpressions();
					CalculateNetValues();
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneItem"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnloadtables_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmTablesHelp.ParentForm = 2;
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmTablesHelp, MyProject.Forms.frmTablesHelp.Name.ToString());
			MyProject.Forms.frmTablesHelp.ShowDialog();
			ReSetControls();
			int tableId = MyProject.Forms.frmTablesHelp.TableId;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(MyProject.Forms.frmTablesHelp.TableStatus.ToString(), "Vacant", TextCompare: false) == 0)
			{
				txtStatus.Text = "Busy";
			}
			else
			{
				txtStatus.Text = MyProject.Forms.frmTablesHelp.TableStatus.ToString();
			}
			txtTableName.Text = MyProject.Forms.frmTablesHelp.TableDesc;
			txtTableName.Tag = MyProject.Forms.frmTablesHelp.TableId;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(txtTableName.Tag, 0, TextCompare: false))
			{
				DataTable allHoldings = SaleAndReturnDAL.GetAllHoldings(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, tableId);
				if (allHoldings.Rows.Count > 0)
				{
					txtCustomerName.Text = Conversions.ToString(allHoldings.Rows[0]["Customer Name"]);
					try
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(allHoldings.Rows[0]["Sale Person Name"])))
						{
							if (!string.IsNullOrEmpty(Conversions.ToString(allHoldings.Rows[0]["Sale Person Name"])))
							{
								txtWaiter.Text = Conversions.ToString(allHoldings.Rows[0]["Sale Person Name"]);
							}
							else
							{
								txtWaiter.Text = Conversions.ToString(allHoldings.Rows[0]["EmployeeName"]);
							}
						}
						else
						{
							txtWaiter.Text = Conversions.ToString(allHoldings.Rows[0]["EmployeeName"]);
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						txtWaiter.Text = string.Empty;
						ProjectData.ClearProjectError();
					}
					SelectedSalePersonId = 0;
					mintPkHoldingId = Conversions.ToInteger(allHoldings.Rows[0]["Invoice #"]);
					InvoiceServiceCharges = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(allHoldings.Rows[0]["Marketing Discount Total"])), 0, RuntimeHelpers.GetObjectValue(allHoldings.Rows[0]["Marketing Discount Total"]))));
					InvoiceLevelDisc = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(allHoldings.Rows[0]["Adjustment Total"])), 0, RuntimeHelpers.GetObjectValue(allHoldings.Rows[0]["Adjustment Total"]))));
					if (allHoldings.Rows.Count > 0)
					{
						DataTable pOSholdingSaleItems = SaleAndReturnDAL.GetPOSholdingSaleItems(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(allHoldings.Rows[0]["Invoice #"]));
						pOSholdingSaleItems.Columns[0].Expression = "0";
						gridProducts.DataSource = null;
						gridProducts.Columns.Clear();
						gridProducts.DataSource = pOSholdingSaleItems;
						DataGridViewImageColumn dataGridViewImageColumn = new DataGridViewImageColumn();
						Image image = Image.FromFile(Application.StartupPath + "\\Images\\btnDelete.png");
						dataGridViewImageColumn.Image = image;
						gridProducts.Columns.Add(dataGridViewImageColumn);
						ApplyGridSettings();
						PanelProducts.Visible = true;
						PanelDetail.Visible = true;
						PanelTotal.Visible = true;
						GrpDetail.Controls.Remove(PanelPark);
						PanelPark.SendToBack();
						PanelPark.Visible = false;
						CalculateNetValuesforParkedSales();
						gridProducts.ClearSelection();
					}
				}
				BtnSave.Visible = true;
				BtnProvisionalBill.Visible = true;
			}
			else
			{
				BtnSave.Visible = false;
				BtnProvisionalBill.Visible = false;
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

	private void PrintInvoice(int SalesId)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-08 Small (3 Inch) text Receipt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "XR-01 Text Receipt for South Africa", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName.ToUpper(), "XR-02 Fiscal Print".ToUpper(), TextCompare: false) == 0))
			{
				try
				{
					string empty = string.Empty;
					SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-08 Small (3 Inch) text Receipt", TextCompare: false) == 0)
					{
						strInvoice = saleAndReturnDAL.GetOposInvoice(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, 0);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName.ToUpper(), "XR-02 Fiscal Print".ToUpper(), TextCompare: false) == 0)
					{
						PrintFiscalInvoice(SalesId);
					}
					else
					{
						strInvoice = saleAndReturnDAL.GetOposInvoiceforAfrica(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, Conversions.ToString(CashAmount), 0);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoicePrinter.ToString(), string.Empty, TextCompare: false) != 0)
					{
						PrintTextControl.PrinterSettings.PrinterName = ModUtlVariables.InvoicePrinter;
					}
					PrintTextControl.PrintPage += TextPrint;
					PrintTextControl.Print();
					strInvoice = string.Empty;
					Cursor = Cursors.Default;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage("An error occured while printing\n" + ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			string left = "";
			InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
			DataTable dataTable = invoicePageSettingsDal.GetAll(Environment.MachineName.ToString()).Copy();
			if (dataTable.Rows.Count > 0)
			{
				left = dataTable.Rows[0]["InvoiceType"].ToString();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSQLServer2005Reporting"), "True", TextCompare: false) == 0)
			{
				bool flag = false;
				if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))))
				{
					flag = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "SR-02 SS Receipt", TextCompare: false) == 0)
				{
					new SaleAndReturnDAL().GenerateSSInvoice(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, blnCanPrint: true, blnCanExport: true, 0);
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "SR-02 SS Receipt", TextCompare: false) != 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "XR-03 Tax Receipt for Malaysia", TextCompare: false) == 0)
					{
					}
					if (!flag)
					{
						PrintSaleId = SalesId;
						BW_Crpt2005_DoWork(this, null);
					}
					else
					{
						decimal pointsLedger = 0m;
						ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
						reportViewerFor.InvoiceId = SalesId;
						reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						reportViewerFor.HideDetail = false;
						reportViewerFor.PointsLedger = pointsLedger;
						reportViewerFor.Mode = 0;
						reportViewerFor.ShowDialog();
						reportViewerFor.InvoiceType = "";
						reportViewerFor.HideDetail = false;
						reportViewerFor.Dispose();
					}
				}
			}
			else if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))))
			{
				SaleAndReturn saleAndReturn = new SaleAndReturn();
				saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				saleAndReturn.SaleID = SalesId;
				saleAndReturn.NoOfCopies = 1;
				SaleAndReturnDAL.proPrintInvoiceNew(saleAndReturn, blnCanPrint: true, blnCanExport: true);
				rptViewer rptViewer3 = new rptViewer();
				rptViewer3.Text = Text;
				rptViewer3.ShowDialog();
			}
			try
			{
				Application.DoEvents();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ex6 = null;
			ProjectData.ClearProjectError();
		}
	}

	private void BW_Crpt2005_DoWork(object sender, DoWorkEventArgs e)
	{
		ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
		reportViewerFor.PointsLedger = 0m;
		reportViewerFor.InvoiceId = PrintSaleId;
		reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
		reportViewerFor.HideDetail = false;
		reportViewerFor.Mode = 0;
		reportViewerFor.Copies = 1;
		reportViewerFor.Print = true;
		reportViewerFor.Show();
		reportViewerFor.InvoiceType = "";
		reportViewerFor.HideDetail = false;
		reportViewerFor.Dispose();
		PrintSaleId = 0;
	}

	private void TextPrint(object sender, PrintPageEventArgs e)
	{
		e.Graphics.DrawString(strInvoice.ToString(), new Font(new FontFamily("Lucida Console"), 8f, FontStyle.Regular), Brushes.Black, 0f, 0f);
		e.HasMorePages = false;
	}

	public void PrintFiscalInvoice(int Sale_id)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FP_Port, string.Empty, TextCompare: false) == 0)
			{
				MessageBox.Show("Please select a valid port for printer");
				return;
			}
			DataTable dataTable = new DataTable("Sales");
			string empty = string.Empty;
			string empty2 = string.Empty;
			string SubTotal = "";
			Guid clsid = new Guid("19114B12-FBF4-42A4-A0A2-8318880416E5");
			FPAX_TAN200 fPAX_TAN = (FPAX_TAN200)Activator.CreateInstance(Marshal.GetTypeFromCLSID(clsid));
			dataTable = new SaleAndReturnDAL().GetSales(Sale_id, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (dataTable.Rows.Count > 0)
			{
				int num = 0;
				num = 2000;
				string fP_Port = FP_Port;
				string value = fP_Port.TrimStart('C', 'O', 'M');
				string value2 = "115200";
				int num2 = fPAX_TAN.INIT_MY_FP(Convert.ToInt32(value), Convert.ToInt32(value2), SET_DTR_TO: false, SET_RTS_TO: false, num);
				if (num2 != 0)
				{
					MessageBox.Show("INIT_MY_FP Failed with error code: " + num2);
					return;
				}
				num2 = fPAX_TAN.CONNECT_TO_PRINTER();
				if (num2 != 0)
				{
					MessageBox.Show("CONNECT_TO_PRINTER Failed with error code: " + num2);
					return;
				}
				string PrinterName = "";
				string FwRev_FwDate = "";
				string Chk = "";
				string ConfigSwitches = "";
				string Serial = "";
				num2 = fPAX_TAN.CMD_90_0_0(ref PrinterName, ref FwRev_FwDate, ref Chk, ref ConfigSwitches, ref Serial);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_90_0_0 Failed with error code: " + num2);
					return;
				}
				string RecCnt = "";
				string GlobRecCnt = "";
				num2 = fPAX_TAN.CMD_48_0_0("1", "0000", "1", ref RecCnt, ref GlobRecCnt);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_48_0_0 Failed with error code: " + num2);
				}
				num2 = fPAX_TAN.CMD_54_0_0("Invoice #" + dataTable.Rows[0]["Sale_id"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("Customer:" + dataTable.Rows[0]["member_name"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("Sale Person:" + dataTable.Rows[0]["SalePerson"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("...............................");
				if (num2 != 0)
				{
					MessageBox.Show("CMD_54_0_0 Failed with error code: " + num2);
				}
				int num3 = 1;
				decimal num4 = 0m;
				decimal num5 = 0m;
				foreach (DataRow row in dataTable.Rows)
				{
					string empty3 = string.Empty;
					empty3 = Conversions.ToString(row["item_name"]);
					if (empty3.Length > 13)
					{
						empty3 = empty3.Substring(0, 14);
					}
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					object[] array2 = array;
					DataRow dataRow2 = row;
					DataRow dataRow3 = dataRow2;
					string columnName = "Taged_price";
					array2[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
					array[1] = 0;
					object[] array3 = array;
					object[] arguments = array3;
					bool[] array4 = new bool[2] { true, false };
					object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
					if (array4[0])
					{
						dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					string text = obj.ToString();
					Type typeFromHandle2 = typeof(Math);
					array3 = new object[2];
					object[] array5 = array3;
					dataRow2 = row;
					DataRow dataRow4 = dataRow2;
					columnName = "qty";
					array5[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
					array3[1] = 0;
					array = array3;
					object[] arguments2 = array;
					array4 = new bool[2] { true, false };
					object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
					if (array4[0])
					{
						dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
					}
					string text2 = obj2.ToString();
					num2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Vat_type"].ToString(), "Percentage", TextCompare: false) == 0) ? ((Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["vatfactor"])) == 18.0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "A", text.ToString(), text2.ToString(), " ") : ((Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["vatfactor"])) != 10.0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "C", text.ToString(), text2.ToString(), " ") : fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " "))) : ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product_discount_amount"])) <= 0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " ") : fPAX_TAN.CMD_49_0_1(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " ", NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Product_discount_amount"], row["qty"]),
						0
					}, null, null, null).ToString())));
					num4 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Taged_Price"], row["qty"])));
					if (num2 != 0)
					{
						MessageBox.Show("CMD_49_0_1 Failed with error code: " + num2);
					}
				}
				num5 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[0]["Mark_discount"], dataTable.Rows[0]["mem_discount_amount"]), dataTable.Rows[0]["adjustment_amount"]));
				empty = Math.Round(num4, 0).ToString();
				empty2 = Math.Round(num5, 0).ToString();
				string[] array6 = new string[7];
				num2 = fPAX_TAN.CMD_51_0_2("1", "1", "-" + empty2.ToString(), ref SubTotal, ref array6[0], ref array6[1], ref array6[2], ref array6[3], ref array6[4], ref array6[5]);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_51_0_2 Failed with error code: " + num2);
				}
				int num6 = Convert.ToInt32(SubTotal);
				string PaidCode = "P";
				string Amount_Out = string.Empty;
				string paidMode = string.Empty;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Cash Sales".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "P";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Credit Sales".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "N";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Credit Card".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "D";
				}
				num2 = fPAX_TAN.CMD_53_0_0(paidMode, Math.Round((double)num6 / 100.0, 0).ToString(), ref PaidCode, ref Amount_Out);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_53_0_0 Failed with error code: " + num2);
				}
				string RecCnt2 = "";
				string GlobRecCnt2 = "";
				num2 = fPAX_TAN.CMD_56_0_0(ref RecCnt2, ref GlobRecCnt2);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_56_0_0 Failed with error code: " + num2);
				}
				num2 = fPAX_TAN.CLOSE_CONNECTION();
				if (num2 != 0)
				{
					MessageBox.Show("CLOSE_CONNECTION Failed with error code: " + num2);
				}
				else
				{
					MessageBox.Show("Invoice has been printed successfuly.");
				}
			}
			else
			{
				MessageBox.Show("Invalid invoice number");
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

	private void BtnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (gridProducts.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneItem"));
				return;
			}
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			if (gridProducts.RowCount <= 0)
			{
				return;
			}
			FillModel();
			mobjModel.TableStatus = "Busy";
			if (mintPkHoldingId == 0)
			{
				saleAndReturnDAL.AddToHold(mobjModel, global::Utility.Utility.EnumActions.Save);
			}
			else
			{
				saleAndReturnDAL.AddToHold(mobjModel, global::Utility.Utility.EnumActions.Update);
			}
			if (IsProvisionalBill)
			{
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "update tblsalesHolding set tablestatus = 'Billing' where tableid = " + txtTableName.Tag.ToString(), null);
				try
				{
					ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
					reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					reportViewerFor.InvoiceType = "ProvisionalBill";
					reportViewerFor.TableID = Conversions.ToInteger(txtTableName.Tag);
					reportViewerFor.TableName = txtTableName.Text.Trim();
					reportViewerFor.Print = true;
					reportViewerFor.ShowDialog();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			else
			{
				frmSaleAndReturn frmSaleAndReturn2 = new frmSaleAndReturn();
				frmSaleAndReturn2.PrintReport(checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(txtTableName.Tag)))));
			}
			ReSetControls();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
			}
			if (dialogResult == DialogResult.Yes)
			{
				FlowLayoutPanelProducts.Controls.Clear();
				FillModel();
				string strMsgIfPhyAuditExists = "";
				if (new SaleAndReturnDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Delete, ref strMsgIfPhyAuditExists))
				{
					ReSetControls();
					btnNew_Click(null, null);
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

	private void BtnProvisionalBill_Click(object sender, EventArgs e)
	{
		try
		{
			if (gridProducts.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectOneItem"));
				return;
			}
			IsProvisionalBill = true;
			BtnSave_Click(null, null);
			IsProvisionalBill = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyStyleSheetForItemPanel()
	{
		PanelTotal.Controls.Clear();
		PanelTotal.Controls.Add(lblNetTotal);
		gridProducts.BackgroundColor = ColorTranslator.FromHtml("#f7f7f7");
		PanelTotal.BackColor = ColorTranslator.FromHtml("#f7f7f7");
		PanelTotal.ForeColor = ColorTranslator.FromHtml("#333333");
		lblNetTotal.ForeColor = ColorTranslator.FromHtml("#333333");
		lblLineTotal.ForeColor = ColorTranslator.FromHtml("#333333");
		LblLineTotalText.ForeColor = ColorTranslator.FromHtml("#333333");
		lblTax.ForeColor = ColorTranslator.FromHtml("#333333");
		lblTaxText.ForeColor = ColorTranslator.FromHtml("#333333");
		lblSub.ForeColor = ColorTranslator.FromHtml("#333333");
		lblSubText.ForeColor = ColorTranslator.FromHtml("#333333");
		lblService.ForeColor = ColorTranslator.FromHtml("#333333");
		LblServiceCharges.ForeColor = ColorTranslator.FromHtml("#333333");
		LabelDisc.ForeColor = ColorTranslator.FromHtml("#333333");
		LabelDiscAmt.ForeColor = ColorTranslator.FromHtml("#333333");
		lblDiscount.ForeColor = ColorTranslator.FromHtml("#333333");
		LblQty.ForeColor = ColorTranslator.FromHtml("#333333");
		LblQty.Font = new Font("Century Gothic", 12f, FontStyle.Bold, GraphicsUnit.Point);
		lblNetTotal.Font = new Font("Century Gothic", 20f, FontStyle.Bold, GraphicsUnit.Point);
		lblLineTotal.Font = new Font("Century Gothic", 12f, FontStyle.Bold, GraphicsUnit.Point);
		LblLineTotalText.Font = new Font("Century Gothic", 12f, FontStyle.Bold, GraphicsUnit.Point);
		lblTax.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		lblTaxText.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		lblSub.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		lblSubText.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		lblService.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		LblServiceCharges.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		LabelDisc.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		LabelDiscAmt.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		lblDiscount.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
		lblSub.Visible = false;
		lblSubText.Visible = false;
		Label label = lblLineTotal;
		Point location = new Point(7, 6);
		label.Location = location;
		Label lblLineTotalText = LblLineTotalText;
		location = new Point(512, 6);
		lblLineTotalText.Location = location;
		lblVat.Font = new Font("Times New Roman", 12f, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
		Label label2 = lblTax;
		location = new Point(245, 6);
		label2.Location = location;
		Label label3 = lblTaxText;
		location = new Point(300, 6);
		label3.Location = location;
		Label lblQty = LblQty;
		location = new Point(410, 6);
		lblQty.Location = location;
		Label label4 = lblDiscount;
		location = new Point(7, 6);
		label4.Location = location;
		Label labelDiscAmt = LabelDiscAmt;
		location = new Point(100, 6);
		labelDiscAmt.Location = location;
		Label label5 = lblService;
		location = new Point(430, 6);
		label5.Location = location;
		Label lblServiceCharges = LblServiceCharges;
		location = new Point(585, 6);
		lblServiceCharges.Location = location;
		Label label6 = lblNetTotal;
		location = new Point(480, 60);
		label6.Location = location;
		Panel panel = new Panel();
		if (!PanelTotal.Controls.Contains(panel))
		{
			panel.BorderStyle = BorderStyle.FixedSingle;
			System.Drawing.Size size = new System.Drawing.Size(665, 30);
			panel.Size = size;
			location = new Point(-1, 1);
			panel.Location = location;
			panel.Controls.Add(lblLineTotal);
			panel.Controls.Add(LblLineTotalText);
			panel.Controls.Add(lblSub);
			panel.Controls.Add(lblSubText);
			panel.Controls.Add(LblQty);
			PanelTotal.Controls.Add(panel);
		}
		Panel panel2 = new Panel();
		if (!PanelButtons.Controls.Contains(panel2))
		{
			panel2.BorderStyle = BorderStyle.FixedSingle;
			System.Drawing.Size size = new System.Drawing.Size(665, 30);
			panel2.Size = size;
			location = new Point(-1, 30);
			panel2.Location = location;
			panel2.Controls.Add(lblDiscount);
			panel2.Controls.Add(LabelDiscAmt);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, false, TextCompare: false))
			{
				panel2.Controls.Add(lblTax);
				panel2.Controls.Add(lblTaxText);
			}
			panel2.Controls.Add(lblService);
			panel2.Controls.Add(LblServiceCharges);
			PanelTotal.Controls.Add(panel2);
		}
		LabelTotal.ForeColor = ColorTranslator.FromHtml("#333333");
		LabelTotal.Font = new Font("Century Gothic", 20f, FontStyle.Bold, GraphicsUnit.Point);
		Label labelTotal = LabelTotal;
		location = new Point(7, 60);
		labelTotal.Location = location;
		PanelTotal.Controls.Add(LabelTotal);
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(PriceIncludeVat, true, TextCompare: false))
		{
			Label label7 = lblVat;
			location = new Point(7, 100);
			label7.Location = location;
			PanelTotal.Controls.Add(lblVat);
		}
	}

	private void btnPOSClosing_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mdiParent = default(MDIParent1);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhance_Closing").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				MyProject.Forms.frmPOSCashManagement.Name = MyProject.Forms.frmPOSCashFlow.Name;
				NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmPOSCashFlow");
				if (formSecurityControls["View"] != null)
				{
					Close();
					foreach (Form openForm in Application.OpenForms)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
						{
							mdiParent = (MDIParent1)openForm;
						}
					}
					ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmPOSCashManagement, MyProject.Forms.frmPOSCashManagement.Name);
					MyProject.Forms.frmPOSCashManagement.ControlBox = true;
					MyProject.Forms.frmPOSCashManagement.FormBorderStyle = FormBorderStyle.Sizable;
					MyProject.Forms.frmPOSCashManagement.MaximizeBox = true;
					MyProject.Forms.frmPOSCashManagement.WindowState = FormWindowState.Maximized;
					MyProject.Forms.frmPOSCashManagement.MdiParent = mdiParent;
					MyProject.Forms.frmPOSCashManagement.Show();
				}
				else
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
				}
				return;
			}
			NameValueCollection formSecurityControls2 = ModUtlGlobalFunctions.GetFormSecurityControls("frmPOSCashFlow");
			if (formSecurityControls2["View"] != null)
			{
				Close();
				foreach (Form openForm2 in Application.OpenForms)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
					{
						mdiParent = (MDIParent1)openForm2;
					}
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmPOSCashFlow, MyProject.Forms.frmPOSCashFlow.Name);
				MyProject.Forms.frmPOSCashFlow.ControlBox = true;
				MyProject.Forms.frmPOSCashFlow.FormBorderStyle = FormBorderStyle.Sizable;
				MyProject.Forms.frmPOSCashFlow.MaximizeBox = true;
				MyProject.Forms.frmPOSCashFlow.WindowState = FormWindowState.Maximized;
				MyProject.Forms.frmPOSCashFlow.MdiParent = mdiParent;
				MyProject.Forms.frmPOSCashFlow.Show();
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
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

	private void btnManagerMenu_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
			MDIParent1 mdiParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mdiParent = (MDIParent1)openForm;
				}
			}
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.FrmGroupRights, MyProject.Forms.FrmGroupRights.Name);
			MyProject.Forms.FrmGroupRights.ControlBox = true;
			MyProject.Forms.FrmGroupRights.FormBorderStyle = FormBorderStyle.Sizable;
			MyProject.Forms.FrmGroupRights.MaximizeBox = true;
			MyProject.Forms.FrmGroupRights.WindowState = FormWindowState.Maximized;
			MyProject.Forms.FrmGroupRights.MdiParent = mdiParent;
			MyProject.Forms.FrmGroupRights.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lblNetTotal_VisibleChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			if (lblNetTotal.Visible)
			{
				LabelTotal.Visible = true;
			}
			else
			{
				LabelTotal.Visible = false;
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
			if (txtSearchProducts.Visible)
			{
				txtSearchProducts.Focus();
				return;
			}
			TextBox textBox = (TextBox)FlowLayoutPanelProducts.Controls["TextBoxID"];
			textBox.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Apply_Buy2Get1FreeDiscount()
	{
		string text = "";
		try
		{
			DataTable dataTable = (DataTable)gridProducts.DataSource;
			text = "  [Discount Id],[Price] Asc";
			string filterExpression = " DiscountCategory='N'";
			DataRow[] array = dataTable.Select(filterExpression, text);
			if (array.Length == 0)
			{
				return;
			}
			DataRow[] array2 = array;
			foreach (DataRow dataRow in array2)
			{
				dataTable.Rows[dataRow.Table.Rows.IndexOf(dataRow)]["Discount"] = 0;
				dataTable.Rows[dataRow.Table.Rows.IndexOf(dataRow)]["UDiscount"] = 0;
				dataTable.Rows[dataRow.Table.Rows.IndexOf(dataRow)]["DiscP"] = 0;
				dataTable.Rows[dataRow.Table.Rows.IndexOf(dataRow)][9] = RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow.Table.Rows.IndexOf(dataRow)][5]);
				dataTable.Rows[dataRow.Table.Rows.IndexOf(dataRow)][10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow.Table.Rows.IndexOf(dataRow)][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			dataTable.AcceptChanges();
			DataRow[] array3 = dataTable.DefaultView.ToTable(true, "Discount Id").Select("[Discount Id]<>0");
			DataRow[] array4 = array3;
			foreach (DataRow dataRow2 in array4)
			{
				filterExpression = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" [Discount Id]=", dataRow2["Discount Id"]), " and DiscountCategory='N'"));
				text = "  [Discount Id],[Price] Asc";
				DataRow[] array5 = dataTable.Select(filterExpression, text);
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Compute("Sum(Qty)", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Discount Id]=", dataRow2["Discount Id"]), " and DiscountCategory='N'"))))))
				{
					continue;
				}
				double value = Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Abs", new object[1] { RuntimeHelpers.GetObjectValue(dataTable.Compute("Sum(Qty)", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Discount Id]=", dataRow2["Discount Id"]), " and DiscountCategory='N'")))) }, null, null, null));
				double num = new SaleAndReturnDAL().ReadQuantityOfX(Conversions.ToInteger(dataRow2["Discount Id"]));
				double num2 = 100.0;
				if (!(Math.Abs(value) >= num))
				{
					continue;
				}
				double num3 = Math.Abs(Math.Floor(Math.Abs(value) / (num + 1.0)));
				int num4 = 1;
				DataRow[] array6 = array5;
				foreach (DataRow dataRow3 in array6)
				{
					if (!(num3 > 0.0))
					{
						break;
					}
					if ((txtCustomerName.Text.Length > 0 && blnBlockUnitDiscOnCustDisc && global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMultipleLineItemDisCounts.ToString()], "[Customer Type ID]=0").ToTable("Itesm").Rows.Count > 0) || 1 == 0)
					{
						continue;
					}
					DataRow[] array7 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[ID]=", dataRow3["ID"]), "")));
					Type typeFromHandle = typeof(Math);
					object[] array8 = new object[1];
					object[] array9 = array8;
					DataRow[] array10 = array7;
					int num5 = 0;
					DataRow obj = array10[num5];
					string columnName = "Qty";
					array9[0] = RuntimeHelpers.GetObjectValue(obj[columnName]);
					object[] array11 = array8;
					bool[] array12 = new bool[1] { true };
					object left = NewLateBinding.LateGet(null, typeFromHandle, "Abs", array11, null, null, array12);
					if (array12[0])
					{
						array10[num5][columnName] = RuntimeHelpers.GetObjectValue(array11[0]);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(left, num3, TextCompare: false))
					{
						DataRow dataRow4 = dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)];
						object left2 = num2;
						object left3 = array7[0]["Price"];
						Type typeFromHandle2 = typeof(Math);
						object[] array13 = new object[1];
						object[] array14 = array13;
						DataRow[] array15 = array7;
						DataRow[] array16 = array15;
						int num6 = 0;
						DataRow obj2 = array16[num6];
						string columnName2 = "Qty";
						array14[0] = RuntimeHelpers.GetObjectValue(obj2[columnName2]);
						object[] array17 = array13;
						object[] arguments = array17;
						bool[] array18 = new bool[1] { true };
						object right = NewLateBinding.LateGet(null, typeFromHandle2, "Abs", arguments, null, null, array18);
						if (array18[0])
						{
							array15[num6][columnName2] = RuntimeHelpers.GetObjectValue(array17[0]);
						}
						dataRow4["Discount"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(left2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(left3, right)), 100);
						DataRow dataRow5 = dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)];
						object left4 = num2;
						object left5 = array7[0]["Price"];
						Type typeFromHandle3 = typeof(Math);
						array17 = new object[1];
						object[] array19 = array17;
						array15 = array7;
						DataRow[] array20 = array15;
						num6 = 0;
						DataRow obj3 = array20[num6];
						columnName2 = "Qty";
						array19[0] = RuntimeHelpers.GetObjectValue(obj3[columnName2]);
						array13 = array17;
						object[] arguments2 = array13;
						array18 = new bool[1] { true };
						object right2 = NewLateBinding.LateGet(null, typeFromHandle3, "Abs", arguments2, null, null, array18);
						if (array18[0])
						{
							array15[num6][columnName2] = RuntimeHelpers.GetObjectValue(array13[0]);
						}
						dataRow5["UDiscount"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(left4, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(left5, right2)), 100);
						if (PanelHeader.BackColor == Color.FromArgb(231, 76, 60))
						{
							dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][9] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][5], dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][8]);
							dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][8]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
						}
						else
						{
							dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][5], dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][8]);
							dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][8]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
						}
						object left6 = num4;
						Type typeFromHandle4 = typeof(Math);
						array17 = new object[1];
						object[] array21 = array17;
						array15 = array7;
						DataRow[] array22 = array15;
						num6 = 0;
						DataRow obj4 = array22[num6];
						columnName2 = "Qty";
						array21[0] = RuntimeHelpers.GetObjectValue(obj4[columnName2]);
						array13 = array17;
						object[] arguments3 = array13;
						array18 = new bool[1] { true };
						object right3 = NewLateBinding.LateGet(null, typeFromHandle4, "Abs", arguments3, null, null, array18);
						if (array18[0])
						{
							array15[num6][columnName2] = RuntimeHelpers.GetObjectValue(array13[0]);
						}
						num4 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(left6, right3));
						object left7 = num3;
						Type typeFromHandle5 = typeof(Math);
						array17 = new object[1];
						object[] array23 = array17;
						array15 = array7;
						DataRow[] array24 = array15;
						num6 = 0;
						DataRow obj5 = array24[num6];
						columnName2 = "Qty";
						array23[0] = RuntimeHelpers.GetObjectValue(obj5[columnName2]);
						array13 = array17;
						object[] arguments4 = array13;
						array18 = new bool[1] { true };
						object right4 = NewLateBinding.LateGet(null, typeFromHandle5, "Abs", arguments4, null, null, array18);
						if (array18[0])
						{
							array15[num6][columnName2] = RuntimeHelpers.GetObjectValue(array13[0]);
						}
						num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(left7, right4));
					}
					else
					{
						dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)]["Discount"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array7[0]["Price"], num3)), 100);
						dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)]["UDiscount"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num2, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array7[0]["Price"], num3)), 100);
						if (PanelHeader.BackColor == Color.FromArgb(231, 76, 60))
						{
							dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][9] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][5], dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][8]);
							dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][8]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
						}
						else
						{
							dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][9] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][5], dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][8]);
							dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][10] = Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][9]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + "\r\n(" + Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataRow3.Table.Rows.IndexOf(dataRow3)][8]), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))) + " off)";
						}
						num4 = checked((int)Math.Round((double)num4 + Math.Abs(num3)));
						num3 -= Math.Abs(num3);
					}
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

	private void Apply_MarketingDiscount()
	{
		try
		{
			if (InvoiceLevelDisc != 0.0)
			{
				return;
			}
			DataTable dataTable = (DataTable)gridProducts.DataSource;
			dataTable.AcceptChanges();
			if (dataTable.Rows.Count != 0)
			{
				double num = 0.0;
				num = Conversions.ToDouble(dataTable.Compute("Sum(NPriceWithDiscount)", "1=1"));
				double num2 = 0.0;
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				bool isApplicableOnAllSales = false;
				int DiscountType = 0;
				double DiscountFigure = 0.0;
				num2 = SaleAndReturnDAL.GetMarketingDiscountValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, serverDateTime, num, ref isApplicableOnAllSales, ref DiscountType, ref DiscountFigure);
				if (DiscountType == 3)
				{
					IsInvoiceLevelDiscPercentage = true;
					InvoiceLevelDisc = DiscountFigure;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
			btnHome.PerformClick();
			btnBackPark.PerformClick();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtSearchProducts_KeyDown(object sender, KeyEventArgs e)
	{
		checked
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					if (txtSearchProducts.Text.Trim().Length == 0)
					{
						return;
					}
					DataTable dataTable = new DataTable();
					DataView dataView = new DataView();
					DataView dataView2 = new DataView();
					if (Information.IsDBNull(txtSearchProducts.Text))
					{
						return;
					}
					string text = "";
					string[] array = txtSearchProducts.Text.ToString().Split('=');
					text = $"[Product Code] = '{RuntimeHelpers.GetObjectValue(Interaction.IIf(array.Length > 1, array[0].ToString().Trim(), txtSearchProducts.Text.Trim()))}'";
					dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()];
					dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, text);
					if (dataView.Count > 0)
					{
						LoadProductDetail((int)Math.Round(Conversion.Val("" + Conversions.ToString(Convert.ToInt32(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][1])))))), Conversions.ToString(dataView[0][7]));
					}
					else
					{
						string recordFilterCriteria = "[Customer SKU Code]  = '" + txtSearchProducts.Text.Trim() + "' OR [Customer SKU Code 2]  = '" + txtSearchProducts.Text.Trim() + "' OR [Customer SKU Code 3]  = '" + txtSearchProducts.Text.Trim() + "' OR [Customer SKU Code 4]  = '" + txtSearchProducts.Text.Trim() + "' OR [Customer SKU Code 5]  = '" + txtSearchProducts.Text.Trim() + "'  ";
						dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, recordFilterCriteria);
						if (dataView.Count > 0)
						{
							LoadProductDetail((int)Math.Round(Conversion.Val("" + Conversions.ToString(Convert.ToInt32(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][1])))))), Conversions.ToString(dataView[0][7]));
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage("Invalid product code");
						}
					}
					txtSearchProducts.Text = string.Empty;
				}
				else if (e.KeyCode == Keys.F1)
				{
					frmProductHelp.StartPosition = FormStartPosition.CenterParent;
					frmProductHelp.SelectedLineItemChanged = true;
					frmProductHelp.ProductSelected -= ProductSelected;
					frmProductHelp.ProductSelected += ProductSelected;
					ModUtlGlobalFunctions.ApplyStyleSheet(frmProductHelp, frmProductHelp.Name);
					frmProductHelp.ShowDialog();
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			if (mintPkId > 0)
			{
				PrintInvoice(mintPkId);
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

	private void ProductSelected(object sender, EventArgs e)
	{
		checked
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmProductHelp.productCode, string.Empty, TextCompare: false) != 0)
			{
				string productCode = frmProductHelp.productCode;
				if (productCode.Trim().Length == 0)
				{
					return;
				}
				DataTable dataTable = new DataTable();
				DataView dataView = new DataView();
				DataView dataView2 = new DataView();
				if (Information.IsDBNull(productCode))
				{
					return;
				}
				string text = "";
				string[] array = productCode.ToString().Split('=');
				text = $"[Product Code] = '{RuntimeHelpers.GetObjectValue(Interaction.IIf(array.Length > 1, array[0].ToString().Trim(), productCode.Trim()))}'";
				dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()];
				dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, text);
				if (dataView.Count > 0)
				{
					LoadProductDetail((int)Math.Round(Conversion.Val("" + Conversions.ToString(Convert.ToInt32(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][1])))))), Conversions.ToString(dataView[0][7]));
				}
				else
				{
					string recordFilterCriteria = "[Customer SKU Code]  = '" + productCode.Trim() + "' OR [Customer SKU Code 2]  = '" + productCode.Trim() + "' OR [Customer SKU Code 3]  = '" + productCode.Trim() + "' OR [Customer SKU Code 4]  = '" + productCode.Trim() + "' OR [Customer SKU Code 5]  = '" + productCode.Trim() + "'  ";
					dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, recordFilterCriteria);
					if (dataView.Count > 0)
					{
						LoadProductDetail((int)Math.Round(Conversion.Val("" + Conversions.ToString(Convert.ToInt32(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][1])))))), Conversions.ToString(dataView[0][7]));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Invalid product code");
					}
				}
				productCode = string.Empty;
			}
			else
			{
				frmProductHelp.Close();
			}
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			txtSearchProducts.Focus();
			SendKeys.Send("{F1}");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnShopClosing_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mdiParent = default(MDIParent1);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhance_Closing").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				MyProject.Forms.frmShopCashManagment.Name = MyProject.Forms.frmShopDailyPOSClosing.Name;
				NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmShopCashManagment.Name);
				if (formSecurityControls["View"] != null)
				{
					Close();
					foreach (Form openForm in Application.OpenForms)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
						{
							mdiParent = (MDIParent1)openForm;
						}
					}
					ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmShopCashManagment, MyProject.Forms.frmShopCashManagment.Name);
					MyProject.Forms.frmShopCashManagment.ControlBox = true;
					MyProject.Forms.frmShopCashManagment.FormBorderStyle = FormBorderStyle.Sizable;
					MyProject.Forms.frmShopCashManagment.MaximizeBox = true;
					MyProject.Forms.frmShopCashManagment.WindowState = FormWindowState.Maximized;
					MyProject.Forms.frmShopCashManagment.MdiParent = mdiParent;
					MyProject.Forms.frmShopCashManagment.Show();
				}
				else
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
				}
				return;
			}
			NameValueCollection formSecurityControls2 = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmShopDailyPOSClosing.Name);
			if (formSecurityControls2["View"] != null)
			{
				Close();
				foreach (Form openForm2 in Application.OpenForms)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
					{
						mdiParent = (MDIParent1)openForm2;
					}
				}
				ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmShopDailyPOSClosing, MyProject.Forms.frmShopDailyPOSClosing.Name);
				MyProject.Forms.frmShopDailyPOSClosing.ControlBox = true;
				MyProject.Forms.frmShopDailyPOSClosing.FormBorderStyle = FormBorderStyle.Sizable;
				MyProject.Forms.frmShopDailyPOSClosing.MaximizeBox = true;
				MyProject.Forms.frmShopDailyPOSClosing.WindowState = FormWindowState.Maximized;
				MyProject.Forms.frmShopDailyPOSClosing.MdiParent = mdiParent;
				MyProject.Forms.frmShopDailyPOSClosing.Show();
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlVariables.gstrMsgRightToViewOption);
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

	private void Button1_Click_1(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.FrmWaiterSelection, MyProject.Forms.frmTablesHelp.Name.ToString());
			MyProject.Forms.FrmWaiterSelection.StartPosition = FormStartPosition.CenterParent;
			MyProject.Forms.FrmWaiterSelection.ShowDialog();
			string text = MyProject.Forms.FrmWaiterSelection.lstWaiters.Text;
			SelectedSalePersonId = Conversions.ToInteger(MyProject.Forms.FrmWaiterSelection.lstWaiters.SelectedValue);
			if (SelectedSalePersonId != 0)
			{
				txtWaiter.Text = text;
			}
			else
			{
				txtWaiter.Text = string.Empty;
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

	private void gridProducts_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.End)
		{
			e.Handled = true;
		}
	}

	private void FlowLayoutPanelProducts_Paint(object sender, PaintEventArgs e)
	{
	}

	private void lblWaiter_Click(object sender, EventArgs e)
	{
	}

	private void txtTableName_Click(object sender, EventArgs e)
	{
	}

	private void gridProducts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
	{
		gridProducts = (DataGridView)sender;
		gridProducts.ClearSelection();
	}
}
