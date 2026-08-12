using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductPurchaseHistory : Form, IGeneral
{
	public enum EnumGrid
	{
		Code,
		Name,
		Color,
		Size,
		Supplier,
		BatchNo,
		Date,
		FOC,
		Qty,
		Rate,
		isAssortment,
		Discount
	}

	public enum EnumGridSales
	{
		Code,
		Name,
		Color,
		Size,
		Customer,
		InvoiceNo,
		Date,
		Qty,
		Price,
		isAssortment
	}

	public enum EnumGridProductInfo
	{
		Code,
		Name,
		Size,
		Color
	}

	public enum EnumGridSearch
	{
		InvoiceNo,
		InvoiceDate,
		InvBatchNo,
		SupplierID,
		SupplierName,
		ProductCode,
		ProductName,
		ProdBatchNo,
		Qty,
		ProdUnitPrice
	}

	public enum EnumCustomerSaleMaster
	{
		InvoiceNo,
		SaleDate,
		NTAmount,
		Qty,
		PosCode,
		MemberId,
		MemberShopID,
		ShopId
	}

	public enum EnumCustomerSaleDetail
	{
		RefNo,
		SaleDate,
		ShopID,
		MemberID,
		Code,
		Name,
		SizeName,
		ColorName,
		Price,
		Qty,
		GrossTotal,
		Discount,
		Tax,
		NetTotal,
		Type
	}

	public enum EnumGridReturn
	{
		Code,
		Name,
		Color,
		Size,
		Supplier,
		ReturnBatchNo,
		Date,
		Qty,
		Rate,
		isAssortment,
		Discount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdPurchase")]
	private GridEX _grdPurchase;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("tabProductHistory")]
	private TabControl _tabProductHistory;

	[AccessedThroughProperty("tabpgPurchase")]
	private TabPage _tabpgPurchase;

	[AccessedThroughProperty("tabpgSales")]
	private TabPage _tabpgSales;

	[AccessedThroughProperty("tabpgProduct")]
	private TabPage _tabpgProduct;

	[AccessedThroughProperty("grdSales")]
	private GridEX _grdSales;

	[AccessedThroughProperty("GridBarSales")]
	private uiCtrlGridBar _GridBarSales;

	[AccessedThroughProperty("chkSalesProductDetail")]
	private CheckBox _chkSalesProductDetail;

	[AccessedThroughProperty("lblLineItem")]
	private Label _lblLineItem;

	[AccessedThroughProperty("txtLineItem")]
	private TextBox _txtLineItem;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblProductName")]
	private Label _lblProductName;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblProductVariable2")]
	private Label _lblProductVariable2;

	[AccessedThroughProperty("lblProductVariable1")]
	private Label _lblProductVariable1;

	[AccessedThroughProperty("lblProductGroup")]
	private Label _lblProductGroup;

	[AccessedThroughProperty("lblSubCategory")]
	private Label _lblSubCategory;

	[AccessedThroughProperty("lblCategory")]
	private Label _lblCategory;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("grpInvoiceOptions")]
	private GroupBox _grpInvoiceOptions;

	[AccessedThroughProperty("lblProductVariable3")]
	private Label _lblProductVariable3;

	[AccessedThroughProperty("lblProductVariable5")]
	private Label _lblProductVariable5;

	[AccessedThroughProperty("lblProductVariable4")]
	private Label _lblProductVariable4;

	[AccessedThroughProperty("lblCalendarSeason")]
	private Label _lblCalendarSeason;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("txtVar5")]
	private TextBox _txtVar5;

	[AccessedThroughProperty("txtVar4")]
	private TextBox _txtVar4;

	[AccessedThroughProperty("txtCalSeason")]
	private TextBox _txtCalSeason;

	[AccessedThroughProperty("txtvar2")]
	private TextBox _txtvar2;

	[AccessedThroughProperty("txtvar1")]
	private TextBox _txtvar1;

	[AccessedThroughProperty("txtPGroup")]
	private TextBox _txtPGroup;

	[AccessedThroughProperty("txtSubCate")]
	private TextBox _txtSubCate;

	[AccessedThroughProperty("txtCategory")]
	private TextBox _txtCategory;

	[AccessedThroughProperty("txtVar3")]
	private TextBox _txtVar3;

	[AccessedThroughProperty("txtAvgCost")]
	private TextBox _txtAvgCost;

	[AccessedThroughProperty("lblAverageCost")]
	private Label _lblAverageCost;

	[AccessedThroughProperty("txtQty")]
	private TextBox _txtQty;

	[AccessedThroughProperty("lblOpeningQty")]
	private Label _lblOpeningQty;

	[AccessedThroughProperty("txtPrice")]
	private TextBox _txtPrice;

	[AccessedThroughProperty("lblPrice")]
	private Label _lblPrice;

	[AccessedThroughProperty("lblProductCreationDate")]
	private Label _lblProductCreationDate;

	[AccessedThroughProperty("lblTechnicalDetail")]
	private Label _lblTechnicalDetail;

	[AccessedThroughProperty("txtTechDetails")]
	private TextBox _txtTechDetails;

	[AccessedThroughProperty("grpBoxInvLevel")]
	private GroupBox _grpBoxInvLevel;

	[AccessedThroughProperty("txtMaximum")]
	private TextBox _txtMaximum;

	[AccessedThroughProperty("lblMax")]
	private Label _lblMax;

	[AccessedThroughProperty("txtOptimal")]
	private TextBox _txtOptimal;

	[AccessedThroughProperty("lblOpt")]
	private Label _lblOpt;

	[AccessedThroughProperty("txtMinimum")]
	private TextBox _txtMinimum;

	[AccessedThroughProperty("lblMin")]
	private Label _lblMin;

	[AccessedThroughProperty("chkNoBarcodePrint")]
	private CheckBox _chkNoBarcodePrint;

	[AccessedThroughProperty("chkUserDefined")]
	private CheckBox _chkUserDefined;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtColor")]
	private TextBox _txtColor;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtSize")]
	private TextBox _txtSize;

	[AccessedThroughProperty("txtCreationDate")]
	private TextBox _txtCreationDate;

	[AccessedThroughProperty("txtFactor")]
	private TextBox _txtFactor;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtUnit")]
	private TextBox _txtUnit;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtSupplier")]
	private TextBox _txtSupplier;

	[AccessedThroughProperty("pnlAssortment")]
	private Panel _pnlAssortment;

	[AccessedThroughProperty("optAllSales")]
	private RadioButton _optAllSales;

	[AccessedThroughProperty("optCustomerSales")]
	private RadioButton _optCustomerSales;

	[AccessedThroughProperty("pnlSales")]
	private Panel _pnlSales;

	[AccessedThroughProperty("pnlPurchase")]
	private Panel _pnlPurchase;

	[AccessedThroughProperty("optCustomerSpecific")]
	private RadioButton _optCustomerSpecific;

	[AccessedThroughProperty("optAllPurchases")]
	private RadioButton _optAllPurchases;

	[AccessedThroughProperty("tabpgSearch")]
	private TabPage _tabpgSearch;

	[AccessedThroughProperty("grdSearch")]
	private GridEX _grdSearch;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("txtProdBatchNo")]
	private TextBox _txtProdBatchNo;

	[AccessedThroughProperty("lblProdBatchNo")]
	private Label _lblProdBatchNo;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("btnOsk")]
	private Button _btnOsk;

	[AccessedThroughProperty("tabCustomerSales")]
	private TabPage _tabCustomerSales;

	[AccessedThroughProperty("grdCustomerSales")]
	private GridEX _grdCustomerSales;

	[AccessedThroughProperty("tabpgPurchaseRetrun")]
	private TabPage _tabpgPurchaseRetrun;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("optSpecificReturns")]
	private RadioButton _optSpecificReturns;

	[AccessedThroughProperty("optAllReturns")]
	private RadioButton _optAllReturns;

	[AccessedThroughProperty("grdReturn")]
	private GridEX _grdReturn;

	[AccessedThroughProperty("chkReturnProduct")]
	private CheckBox _chkReturnProduct;

	private Process OSK;

	private int _ItemID;

	private int _ShopID;

	private int _SupplierID;

	private int _CustomerID;

	private bool _Condition;

	private int _MemberShopId;

	private string _FormCallName;

	internal virtual GridEX grdPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdPurchase = value;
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

	internal virtual TabControl tabProductHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabProductHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = tabProductHistory_Selecting;
			if (_tabProductHistory != null)
			{
				_tabProductHistory.Selecting -= value2;
			}
			_tabProductHistory = value;
			if (_tabProductHistory != null)
			{
				_tabProductHistory.Selecting += value2;
			}
		}
	}

	internal virtual TabPage tabpgPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgPurchase = value;
		}
	}

	internal virtual TabPage tabpgSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgSales = value;
		}
	}

	internal virtual TabPage tabpgProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgProduct = value;
		}
	}

	internal virtual GridEX grdSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSales = value;
		}
	}

	internal virtual uiCtrlGridBar GridBarSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridBarSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridBarSales = value;
		}
	}

	internal virtual CheckBox chkSalesProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkSalesProductDetail != null)
			{
				_chkSalesProductDetail.CheckedChanged -= value2;
			}
			_chkSalesProductDetail = value;
			if (_chkSalesProductDetail != null)
			{
				_chkSalesProductDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineItem = value;
		}
	}

	internal virtual TextBox txtLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLineItem = value;
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName = value;
		}
	}

	internal virtual Label lblProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductName = value;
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

	internal virtual Label lblProductVariable2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable2 = value;
		}
	}

	internal virtual Label lblProductVariable1
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable1 = value;
		}
	}

	internal virtual Label lblProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductGroup = value;
		}
	}

	internal virtual Label lblSubCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSubCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSubCategory = value;
		}
	}

	internal virtual Label lblCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCategory = value;
		}
	}

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
		}
	}

	internal virtual GroupBox grpInvoiceOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInvoiceOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInvoiceOptions = value;
		}
	}

	internal virtual Label lblProductVariable3
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable3 = value;
		}
	}

	internal virtual Label lblProductVariable5
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable5 = value;
		}
	}

	internal virtual Label lblProductVariable4
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductVariable4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductVariable4 = value;
		}
	}

	internal virtual Label lblCalendarSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCalendarSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCalendarSeason = value;
		}
	}

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
		}
	}

	internal virtual TextBox txtVar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVar5 = value;
		}
	}

	internal virtual TextBox txtVar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVar4 = value;
		}
	}

	internal virtual TextBox txtCalSeason
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCalSeason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCalSeason = value;
		}
	}

	internal virtual TextBox txtvar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtvar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtvar2 = value;
		}
	}

	internal virtual TextBox txtvar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtvar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtvar1 = value;
		}
	}

	internal virtual TextBox txtPGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPGroup = value;
		}
	}

	internal virtual TextBox txtSubCate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSubCate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSubCate = value;
		}
	}

	internal virtual TextBox txtCategory
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCategory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCategory = value;
		}
	}

	internal virtual TextBox txtVar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVar3 = value;
		}
	}

	internal virtual TextBox txtAvgCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAvgCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAvgCost = value;
		}
	}

	internal virtual Label lblAverageCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAverageCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAverageCost = value;
		}
	}

	internal virtual TextBox txtQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtQty = value;
		}
	}

	internal virtual Label lblOpeningQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpeningQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpeningQty = value;
		}
	}

	internal virtual TextBox txtPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrice = value;
		}
	}

	internal virtual Label lblPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPrice = value;
		}
	}

	internal virtual Label lblProductCreationDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCreationDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCreationDate = value;
		}
	}

	internal virtual Label lblTechnicalDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTechnicalDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTechnicalDetail = value;
		}
	}

	internal virtual TextBox txtTechDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTechDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTechDetails = value;
		}
	}

	internal virtual GroupBox grpBoxInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxInvLevel = value;
		}
	}

	internal virtual TextBox txtMaximum
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaximum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMaximum = value;
		}
	}

	internal virtual Label lblMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMax = value;
		}
	}

	internal virtual TextBox txtOptimal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOptimal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOptimal = value;
		}
	}

	internal virtual Label lblOpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOpt = value;
		}
	}

	internal virtual TextBox txtMinimum
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMinimum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMinimum = value;
		}
	}

	internal virtual Label lblMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMin = value;
		}
	}

	internal virtual CheckBox chkNoBarcodePrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNoBarcodePrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNoBarcodePrint = value;
		}
	}

	internal virtual CheckBox chkUserDefined
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkUserDefined;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkUserDefined = value;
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

	internal virtual TextBox txtColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtColor = value;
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

	internal virtual TextBox txtSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSize = value;
		}
	}

	internal virtual TextBox txtCreationDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreationDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCreationDate = value;
		}
	}

	internal virtual TextBox txtFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFactor = value;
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

	internal virtual TextBox txtUnit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUnit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUnit = value;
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

	internal virtual TextBox txtSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSupplier = value;
		}
	}

	internal virtual Panel pnlAssortment
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlAssortment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlAssortment = value;
		}
	}

	internal virtual RadioButton optAllSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAllSales = value;
		}
	}

	internal virtual RadioButton optCustomerSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCustomerSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCustomerSales = value;
		}
	}

	internal virtual Panel pnlSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlSales = value;
		}
	}

	internal virtual Panel pnlPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlPurchase = value;
		}
	}

	internal virtual RadioButton optCustomerSpecific
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCustomerSpecific;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCustomerSpecific = value;
		}
	}

	internal virtual RadioButton optAllPurchases
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllPurchases;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAllPurchases = value;
		}
	}

	internal virtual TabPage tabpgSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgSearch = value;
		}
	}

	internal virtual GridEX grdSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSearch = value;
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

	internal virtual TextBox txtProdBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProdBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProdBatchNo = value;
		}
	}

	internal virtual Label lblProdBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProdBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProdBatchNo = value;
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

	internal virtual Button btnOsk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOsk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOsk_Click;
			if (_btnOsk != null)
			{
				_btnOsk.Click -= value2;
			}
			_btnOsk = value;
			if (_btnOsk != null)
			{
				_btnOsk.Click += value2;
			}
		}
	}

	internal virtual TabPage tabCustomerSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabCustomerSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabCustomerSales = value;
		}
	}

	internal virtual GridEX grdCustomerSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCustomerSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdCustomerSales = value;
		}
	}

	internal virtual TabPage tabpgPurchaseRetrun
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgPurchaseRetrun;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgPurchaseRetrun = value;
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

	internal virtual RadioButton optSpecificReturns
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSpecificReturns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSpecificReturns = value;
		}
	}

	internal virtual RadioButton optAllReturns
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllReturns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAllReturns = value;
		}
	}

	internal virtual GridEX grdReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdReturn = value;
		}
	}

	internal virtual CheckBox chkReturnProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkReturnProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkReturnProduct != null)
			{
				_chkReturnProduct.CheckedChanged -= value2;
			}
			_chkReturnProduct = value;
			if (_chkReturnProduct != null)
			{
				_chkReturnProduct.CheckedChanged += value2;
			}
		}
	}

	public int ItemID
	{
		set
		{
			_ItemID = value;
		}
	}

	public int ShopID
	{
		set
		{
			_ShopID = value;
		}
	}

	public int SupplierID
	{
		set
		{
			_SupplierID = value;
		}
	}

	public int CustomerID
	{
		set
		{
			_CustomerID = value;
		}
	}

	public bool Condition
	{
		set
		{
			_Condition = value;
		}
	}

	public int MemberShopId
	{
		set
		{
			_MemberShopId = value;
		}
	}

	public string FormCallName
	{
		set
		{
			_FormCallName = value;
		}
	}

	public frmProductPurchaseHistory()
	{
		base.KeyUp += frmProductPurchaseHistory_KeyPress;
		base.Load += frmProductPurchaseHistory_Load;
		__ENCAddToList(this);
		_ShopID = 0;
		_SupplierID = 0;
		_CustomerID = 0;
		_Condition = false;
		_MemberShopId = 0;
		_FormCallName = "";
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
		this.grdPurchase = new Janus.Windows.GridEX.GridEX();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.tabProductHistory = new System.Windows.Forms.TabControl();
		this.tabpgPurchase = new System.Windows.Forms.TabPage();
		this.pnlPurchase = new System.Windows.Forms.Panel();
		this.optCustomerSpecific = new System.Windows.Forms.RadioButton();
		this.optAllPurchases = new System.Windows.Forms.RadioButton();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.tabpgPurchaseRetrun = new System.Windows.Forms.TabPage();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.optSpecificReturns = new System.Windows.Forms.RadioButton();
		this.optAllReturns = new System.Windows.Forms.RadioButton();
		this.grdReturn = new Janus.Windows.GridEX.GridEX();
		this.chkReturnProduct = new System.Windows.Forms.CheckBox();
		this.tabpgSales = new System.Windows.Forms.TabPage();
		this.pnlSales = new System.Windows.Forms.Panel();
		this.optCustomerSales = new System.Windows.Forms.RadioButton();
		this.optAllSales = new System.Windows.Forms.RadioButton();
		this.grdSales = new Janus.Windows.GridEX.GridEX();
		this.chkSalesProductDetail = new System.Windows.Forms.CheckBox();
		this.GridBarSales = new Candela.uiCtrlGridBar();
		this.tabpgProduct = new System.Windows.Forms.TabPage();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtSupplier = new System.Windows.Forms.TextBox();
		this.txtFactor = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtUnit = new System.Windows.Forms.TextBox();
		this.txtCreationDate = new System.Windows.Forms.TextBox();
		this.chkUserDefined = new System.Windows.Forms.CheckBox();
		this.chkNoBarcodePrint = new System.Windows.Forms.CheckBox();
		this.grpBoxInvLevel = new System.Windows.Forms.GroupBox();
		this.txtMaximum = new System.Windows.Forms.TextBox();
		this.lblMax = new System.Windows.Forms.Label();
		this.txtOptimal = new System.Windows.Forms.TextBox();
		this.lblOpt = new System.Windows.Forms.Label();
		this.txtMinimum = new System.Windows.Forms.TextBox();
		this.lblMin = new System.Windows.Forms.Label();
		this.lblTechnicalDetail = new System.Windows.Forms.Label();
		this.txtTechDetails = new System.Windows.Forms.TextBox();
		this.lblProductCreationDate = new System.Windows.Forms.Label();
		this.txtQty = new System.Windows.Forms.TextBox();
		this.lblOpeningQty = new System.Windows.Forms.Label();
		this.txtPrice = new System.Windows.Forms.TextBox();
		this.lblPrice = new System.Windows.Forms.Label();
		this.txtAvgCost = new System.Windows.Forms.TextBox();
		this.lblAverageCost = new System.Windows.Forms.Label();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.grpInvoiceOptions = new System.Windows.Forms.GroupBox();
		this.txtVar3 = new System.Windows.Forms.TextBox();
		this.txtVar5 = new System.Windows.Forms.TextBox();
		this.txtVar4 = new System.Windows.Forms.TextBox();
		this.txtCalSeason = new System.Windows.Forms.TextBox();
		this.lblProductVariable3 = new System.Windows.Forms.Label();
		this.lblProductVariable5 = new System.Windows.Forms.Label();
		this.lblProductVariable4 = new System.Windows.Forms.Label();
		this.lblCalendarSeason = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtvar2 = new System.Windows.Forms.TextBox();
		this.txtvar1 = new System.Windows.Forms.TextBox();
		this.txtPGroup = new System.Windows.Forms.TextBox();
		this.txtSubCate = new System.Windows.Forms.TextBox();
		this.txtCategory = new System.Windows.Forms.TextBox();
		this.lblProductVariable2 = new System.Windows.Forms.Label();
		this.lblProductVariable1 = new System.Windows.Forms.Label();
		this.lblProductGroup = new System.Windows.Forms.Label();
		this.lblSubCategory = new System.Windows.Forms.Label();
		this.lblCategory = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblProductName = new System.Windows.Forms.Label();
		this.txtLineItem = new System.Windows.Forms.TextBox();
		this.lblLineItem = new System.Windows.Forms.Label();
		this.pnlAssortment = new System.Windows.Forms.Panel();
		this.txtSize = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtColor = new System.Windows.Forms.TextBox();
		this.tabpgSearch = new System.Windows.Forms.TabPage();
		this.btnOsk = new System.Windows.Forms.Button();
		this.btnSearch = new System.Windows.Forms.Button();
		this.grdSearch = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.txtProdBatchNo = new System.Windows.Forms.TextBox();
		this.lblProdBatchNo = new System.Windows.Forms.Label();
		this.tabCustomerSales = new System.Windows.Forms.TabPage();
		this.grdCustomerSales = new Janus.Windows.GridEX.GridEX();
		((System.ComponentModel.ISupportInitialize)this.grdPurchase).BeginInit();
		this.tabProductHistory.SuspendLayout();
		this.tabpgPurchase.SuspendLayout();
		this.pnlPurchase.SuspendLayout();
		this.tabpgPurchaseRetrun.SuspendLayout();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdReturn).BeginInit();
		this.tabpgSales.SuspendLayout();
		this.pnlSales.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSales).BeginInit();
		this.tabpgProduct.SuspendLayout();
		this.grpBoxInvLevel.SuspendLayout();
		this.grpInvoiceOptions.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.pnlAssortment.SuspendLayout();
		this.tabpgSearch.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearch).BeginInit();
		this.tabCustomerSales.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerSales).BeginInit();
		this.SuspendLayout();
		this.grdPurchase.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdPurchase.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdPurchase;
		System.Drawing.Point location = new System.Drawing.Point(8, 95);
		gridEX.Location = location;
		this.grdPurchase.Name = "grdPurchase";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdPurchase;
		System.Drawing.Size size = new System.Drawing.Size(796, 323);
		gridEX2.Size = size;
		this.grdPurchase.TabIndex = 0;
		this.chkProductDetail.AutoSize = true;
		this.chkProductDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox = this.chkProductDetail;
		location = new System.Drawing.Point(73, 12);
		checkBox.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductDetail;
		size = new System.Drawing.Size(152, 29);
		checkBox2.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.tabProductHistory.Controls.Add(this.tabpgPurchase);
		this.tabProductHistory.Controls.Add(this.tabpgPurchaseRetrun);
		this.tabProductHistory.Controls.Add(this.tabpgSales);
		this.tabProductHistory.Controls.Add(this.tabpgProduct);
		this.tabProductHistory.Controls.Add(this.tabpgSearch);
		this.tabProductHistory.Controls.Add(this.tabCustomerSales);
		this.tabProductHistory.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TabControl tabControl = this.tabProductHistory;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.tabProductHistory.Name = "tabProductHistory";
		this.tabProductHistory.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabProductHistory;
		size = new System.Drawing.Size(820, 452);
		tabControl2.Size = size;
		this.tabProductHistory.TabIndex = 3;
		this.tabpgPurchase.Controls.Add(this.pnlPurchase);
		this.tabpgPurchase.Controls.Add(this.grdPurchase);
		this.tabpgPurchase.Controls.Add(this.UiCtrlGridBar1);
		this.tabpgPurchase.Controls.Add(this.chkProductDetail);
		System.Windows.Forms.TabPage tabPage = this.tabpgPurchase;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgPurchase.Name = "tabpgPurchase";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgPurchase;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgPurchase;
		size = new System.Drawing.Size(812, 426);
		tabPage3.Size = size;
		this.tabpgPurchase.TabIndex = 0;
		this.tabpgPurchase.Text = "Purchases";
		this.tabpgPurchase.UseVisualStyleBackColor = true;
		this.pnlPurchase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlPurchase.Controls.Add(this.optCustomerSpecific);
		this.pnlPurchase.Controls.Add(this.optAllPurchases);
		System.Windows.Forms.Panel panel = this.pnlPurchase;
		location = new System.Drawing.Point(273, 12);
		panel.Location = location;
		this.pnlPurchase.Name = "pnlPurchase";
		System.Windows.Forms.Panel panel2 = this.pnlPurchase;
		size = new System.Drawing.Size(401, 38);
		panel2.Size = size;
		this.pnlPurchase.TabIndex = 9;
		this.optCustomerSpecific.AutoSize = true;
		this.optCustomerSpecific.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton = this.optCustomerSpecific;
		location = new System.Drawing.Point(157, 5);
		radioButton.Location = location;
		this.optCustomerSpecific.Name = "optCustomerSpecific";
		System.Windows.Forms.RadioButton radioButton2 = this.optCustomerSpecific;
		size = new System.Drawing.Size(176, 29);
		radioButton2.Size = size;
		this.optCustomerSpecific.TabIndex = 6;
		this.optCustomerSpecific.Text = "Supplier Specific";
		this.optCustomerSpecific.UseVisualStyleBackColor = true;
		this.optAllPurchases.AutoSize = true;
		this.optAllPurchases.Checked = true;
		this.optAllPurchases.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton3 = this.optAllPurchases;
		location = new System.Drawing.Point(3, 5);
		radioButton3.Location = location;
		this.optAllPurchases.Name = "optAllPurchases";
		System.Windows.Forms.RadioButton radioButton4 = this.optAllPurchases;
		size = new System.Drawing.Size(150, 29);
		radioButton4.Size = size;
		this.optAllPurchases.TabIndex = 7;
		this.optAllPurchases.TabStop = true;
		this.optAllPurchases.Text = "All Purchases";
		this.optAllPurchases.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 63);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdPurchase;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(798, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.tabpgPurchaseRetrun.Controls.Add(this.UiCtrlGridBar3);
		this.tabpgPurchaseRetrun.Controls.Add(this.Panel1);
		this.tabpgPurchaseRetrun.Controls.Add(this.grdReturn);
		this.tabpgPurchaseRetrun.Controls.Add(this.chkReturnProduct);
		System.Windows.Forms.TabPage tabPage4 = this.tabpgPurchaseRetrun;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabpgPurchaseRetrun.Name = "tabpgPurchaseRetrun";
		System.Windows.Forms.TabPage tabPage5 = this.tabpgPurchaseRetrun;
		size = new System.Drawing.Size(812, 426);
		tabPage5.Size = size;
		this.tabpgPurchaseRetrun.TabIndex = 5;
		this.tabpgPurchaseRetrun.Text = "Purchase Returns";
		this.tabpgPurchaseRetrun.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 55);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdReturn;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(798, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 13;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.optSpecificReturns);
		this.Panel1.Controls.Add(this.optAllReturns);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(258, 12);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(373, 38);
		panel4.Size = size;
		this.Panel1.TabIndex = 12;
		this.optSpecificReturns.AutoSize = true;
		this.optSpecificReturns.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton5 = this.optSpecificReturns;
		location = new System.Drawing.Point(157, 5);
		radioButton5.Location = location;
		this.optSpecificReturns.Name = "optSpecificReturns";
		System.Windows.Forms.RadioButton radioButton6 = this.optSpecificReturns;
		size = new System.Drawing.Size(176, 29);
		radioButton6.Size = size;
		this.optSpecificReturns.TabIndex = 6;
		this.optSpecificReturns.Text = "Supplier Specific";
		this.optSpecificReturns.UseVisualStyleBackColor = true;
		this.optAllReturns.AutoSize = true;
		this.optAllReturns.Checked = true;
		this.optAllReturns.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton7 = this.optAllReturns;
		location = new System.Drawing.Point(3, 5);
		radioButton7.Location = location;
		this.optAllReturns.Name = "optAllReturns";
		System.Windows.Forms.RadioButton radioButton8 = this.optAllReturns;
		size = new System.Drawing.Size(124, 29);
		radioButton8.Size = size;
		this.optAllReturns.TabIndex = 7;
		this.optAllReturns.TabStop = true;
		this.optAllReturns.Text = "All Returns";
		this.optAllReturns.UseVisualStyleBackColor = true;
		this.grdReturn.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdReturn.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdReturn;
		location = new System.Drawing.Point(8, 95);
		gridEX3.Location = location;
		this.grdReturn.Name = "grdReturn";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdReturn;
		size = new System.Drawing.Size(796, 323);
		gridEX4.Size = size;
		this.grdReturn.TabIndex = 10;
		this.chkReturnProduct.AutoSize = true;
		this.chkReturnProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox3 = this.chkReturnProduct;
		location = new System.Drawing.Point(91, 12);
		checkBox3.Location = location;
		this.chkReturnProduct.Name = "chkReturnProduct";
		System.Windows.Forms.CheckBox checkBox4 = this.chkReturnProduct;
		size = new System.Drawing.Size(152, 29);
		checkBox4.Size = size;
		this.chkReturnProduct.TabIndex = 11;
		this.chkReturnProduct.Text = "Product Detail";
		this.chkReturnProduct.UseVisualStyleBackColor = true;
		this.tabpgSales.Controls.Add(this.pnlSales);
		this.tabpgSales.Controls.Add(this.grdSales);
		this.tabpgSales.Controls.Add(this.chkSalesProductDetail);
		this.tabpgSales.Controls.Add(this.GridBarSales);
		System.Windows.Forms.TabPage tabPage6 = this.tabpgSales;
		location = new System.Drawing.Point(4, 22);
		tabPage6.Location = location;
		this.tabpgSales.Name = "tabpgSales";
		System.Windows.Forms.TabPage tabPage7 = this.tabpgSales;
		padding = new System.Windows.Forms.Padding(3);
		tabPage7.Padding = padding;
		System.Windows.Forms.TabPage tabPage8 = this.tabpgSales;
		size = new System.Drawing.Size(812, 426);
		tabPage8.Size = size;
		this.tabpgSales.TabIndex = 1;
		this.tabpgSales.Text = "Sales";
		this.tabpgSales.UseVisualStyleBackColor = true;
		this.pnlSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlSales.Controls.Add(this.optCustomerSales);
		this.pnlSales.Controls.Add(this.optAllSales);
		System.Windows.Forms.Panel panel5 = this.pnlSales;
		location = new System.Drawing.Point(270, 19);
		panel5.Location = location;
		this.pnlSales.Name = "pnlSales";
		System.Windows.Forms.Panel panel6 = this.pnlSales;
		size = new System.Drawing.Size(374, 38);
		panel6.Size = size;
		this.pnlSales.TabIndex = 8;
		this.optCustomerSales.AutoSize = true;
		this.optCustomerSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton9 = this.optCustomerSales;
		location = new System.Drawing.Point(138, 5);
		radioButton9.Location = location;
		this.optCustomerSales.Name = "optCustomerSales";
		System.Windows.Forms.RadioButton radioButton10 = this.optCustomerSales;
		size = new System.Drawing.Size(189, 29);
		radioButton10.Size = size;
		this.optCustomerSales.TabIndex = 6;
		this.optCustomerSales.Text = "Customer Specific";
		this.optCustomerSales.UseVisualStyleBackColor = true;
		this.optAllSales.AutoSize = true;
		this.optAllSales.Checked = true;
		this.optAllSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton11 = this.optAllSales;
		location = new System.Drawing.Point(3, 5);
		radioButton11.Location = location;
		this.optAllSales.Name = "optAllSales";
		System.Windows.Forms.RadioButton radioButton12 = this.optAllSales;
		size = new System.Drawing.Size(107, 29);
		radioButton12.Size = size;
		this.optAllSales.TabIndex = 7;
		this.optAllSales.TabStop = true;
		this.optAllSales.Text = "All Sales";
		this.optAllSales.UseVisualStyleBackColor = true;
		this.grdSales.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSales.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdSales;
		location = new System.Drawing.Point(8, 95);
		gridEX5.Location = location;
		this.grdSales.Name = "grdSales";
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdSales;
		size = new System.Drawing.Size(796, 323);
		gridEX6.Size = size;
		this.grdSales.TabIndex = 3;
		this.chkSalesProductDetail.AutoSize = true;
		this.chkSalesProductDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox5 = this.chkSalesProductDetail;
		location = new System.Drawing.Point(64, 19);
		checkBox5.Location = location;
		this.chkSalesProductDetail.Name = "chkSalesProductDetail";
		System.Windows.Forms.CheckBox checkBox6 = this.chkSalesProductDetail;
		size = new System.Drawing.Size(152, 29);
		checkBox6.Size = size;
		this.chkSalesProductDetail.TabIndex = 5;
		this.chkSalesProductDetail.Text = "Product Detail";
		this.chkSalesProductDetail.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar gridBarSales = this.GridBarSales;
		location = new System.Drawing.Point(6, 63);
		gridBarSales.Location = location;
		this.GridBarSales.MyGrid = this.grdSales;
		this.GridBarSales.Name = "GridBarSales";
		Candela.uiCtrlGridBar gridBarSales2 = this.GridBarSales;
		size = new System.Drawing.Size(784, 25);
		gridBarSales2.Size = size;
		this.GridBarSales.TabIndex = 4;
		this.tabpgProduct.Controls.Add(this.Label5);
		this.tabpgProduct.Controls.Add(this.txtSupplier);
		this.tabpgProduct.Controls.Add(this.txtFactor);
		this.tabpgProduct.Controls.Add(this.Label4);
		this.tabpgProduct.Controls.Add(this.Label3);
		this.tabpgProduct.Controls.Add(this.txtUnit);
		this.tabpgProduct.Controls.Add(this.txtCreationDate);
		this.tabpgProduct.Controls.Add(this.chkUserDefined);
		this.tabpgProduct.Controls.Add(this.chkNoBarcodePrint);
		this.tabpgProduct.Controls.Add(this.grpBoxInvLevel);
		this.tabpgProduct.Controls.Add(this.lblTechnicalDetail);
		this.tabpgProduct.Controls.Add(this.txtTechDetails);
		this.tabpgProduct.Controls.Add(this.lblProductCreationDate);
		this.tabpgProduct.Controls.Add(this.txtQty);
		this.tabpgProduct.Controls.Add(this.lblOpeningQty);
		this.tabpgProduct.Controls.Add(this.txtPrice);
		this.tabpgProduct.Controls.Add(this.lblPrice);
		this.tabpgProduct.Controls.Add(this.txtAvgCost);
		this.tabpgProduct.Controls.Add(this.lblAverageCost);
		this.tabpgProduct.Controls.Add(this.lblProductCode);
		this.tabpgProduct.Controls.Add(this.txtCode);
		this.tabpgProduct.Controls.Add(this.grpInvoiceOptions);
		this.tabpgProduct.Controls.Add(this.GroupBox1);
		this.tabpgProduct.Controls.Add(this.txtName);
		this.tabpgProduct.Controls.Add(this.lblProductName);
		this.tabpgProduct.Controls.Add(this.txtLineItem);
		this.tabpgProduct.Controls.Add(this.lblLineItem);
		this.tabpgProduct.Controls.Add(this.pnlAssortment);
		System.Windows.Forms.TabPage tabPage9 = this.tabpgProduct;
		location = new System.Drawing.Point(4, 22);
		tabPage9.Location = location;
		this.tabpgProduct.Name = "tabpgProduct";
		System.Windows.Forms.TabPage tabPage10 = this.tabpgProduct;
		size = new System.Drawing.Size(812, 426);
		tabPage10.Size = size;
		this.tabpgProduct.TabIndex = 2;
		this.tabpgProduct.Text = "Product Information";
		this.tabpgProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(367, 300);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(107, 16);
		label2.Size = size;
		this.Label5.TabIndex = 36;
		this.Label5.Text = "Supplier";
		System.Windows.Forms.TextBox textBox = this.txtSupplier;
		location = new System.Drawing.Point(480, 298);
		textBox.Location = location;
		this.txtSupplier.MaxLength = 250;
		this.txtSupplier.Name = "txtSupplier";
		System.Windows.Forms.TextBox textBox2 = this.txtSupplier;
		size = new System.Drawing.Size(234, 20);
		textBox2.Size = size;
		this.txtSupplier.TabIndex = 35;
		this.txtSupplier.Tag = "";
		System.Windows.Forms.TextBox textBox3 = this.txtFactor;
		location = new System.Drawing.Point(633, 242);
		textBox3.Location = location;
		this.txtFactor.MaxLength = 8;
		this.txtFactor.Name = "txtFactor";
		System.Windows.Forms.TextBox textBox4 = this.txtFactor;
		size = new System.Drawing.Size(81, 20);
		textBox4.Size = size;
		this.txtFactor.TabIndex = 34;
		this.txtFactor.Tag = "";
		this.txtFactor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(530, 245);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(97, 13);
		label4.Size = size;
		this.Label4.TabIndex = 33;
		this.Label4.Text = "Conversion Factor";
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(367, 242);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(42, 16);
		label6.Size = size;
		this.Label3.TabIndex = 32;
		this.Label3.Text = "Unit";
		System.Windows.Forms.TextBox textBox5 = this.txtUnit;
		location = new System.Drawing.Point(415, 242);
		textBox5.Location = location;
		this.txtUnit.MaxLength = 250;
		this.txtUnit.Name = "txtUnit";
		System.Windows.Forms.TextBox textBox6 = this.txtUnit;
		size = new System.Drawing.Size(109, 20);
		textBox6.Size = size;
		this.txtUnit.TabIndex = 31;
		this.txtUnit.Tag = "";
		System.Windows.Forms.TextBox textBox7 = this.txtCreationDate;
		location = new System.Drawing.Point(480, 6);
		textBox7.Location = location;
		this.txtCreationDate.MaxLength = 8;
		this.txtCreationDate.Name = "txtCreationDate";
		System.Windows.Forms.TextBox textBox8 = this.txtCreationDate;
		size = new System.Drawing.Size(120, 20);
		textBox8.Size = size;
		this.txtCreationDate.TabIndex = 30;
		this.txtCreationDate.Tag = "";
		this.txtCreationDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.chkUserDefined.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkUserDefined;
		location = new System.Drawing.Point(585, 274);
		checkBox7.Location = location;
		this.chkUserDefined.Name = "chkUserDefined";
		System.Windows.Forms.CheckBox checkBox8 = this.chkUserDefined;
		size = new System.Drawing.Size(129, 17);
		checkBox8.Size = size;
		this.chkUserDefined.TabIndex = 4;
		this.chkUserDefined.Text = "User Defined";
		this.chkUserDefined.UseVisualStyleBackColor = true;
		this.chkNoBarcodePrint.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox9 = this.chkNoBarcodePrint;
		location = new System.Drawing.Point(367, 274);
		checkBox9.Location = location;
		this.chkNoBarcodePrint.Name = "chkNoBarcodePrint";
		System.Windows.Forms.CheckBox checkBox10 = this.chkNoBarcodePrint;
		size = new System.Drawing.Size(129, 17);
		checkBox10.Size = size;
		this.chkNoBarcodePrint.TabIndex = 4;
		this.chkNoBarcodePrint.Text = "No Barcode Print";
		this.chkNoBarcodePrint.UseVisualStyleBackColor = true;
		this.grpBoxInvLevel.Controls.Add(this.txtMaximum);
		this.grpBoxInvLevel.Controls.Add(this.lblMax);
		this.grpBoxInvLevel.Controls.Add(this.txtOptimal);
		this.grpBoxInvLevel.Controls.Add(this.lblOpt);
		this.grpBoxInvLevel.Controls.Add(this.txtMinimum);
		this.grpBoxInvLevel.Controls.Add(this.lblMin);
		System.Windows.Forms.GroupBox groupBox = this.grpBoxInvLevel;
		location = new System.Drawing.Point(369, 161);
		groupBox.Location = location;
		this.grpBoxInvLevel.Name = "grpBoxInvLevel";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBoxInvLevel;
		size = new System.Drawing.Size(355, 75);
		groupBox2.Size = size;
		this.grpBoxInvLevel.TabIndex = 25;
		this.grpBoxInvLevel.TabStop = false;
		this.grpBoxInvLevel.Text = "Inventory Level";
		System.Windows.Forms.TextBox textBox9 = this.txtMaximum;
		location = new System.Drawing.Point(238, 44);
		textBox9.Location = location;
		this.txtMaximum.MaxLength = 250;
		this.txtMaximum.Name = "txtMaximum";
		System.Windows.Forms.TextBox textBox10 = this.txtMaximum;
		size = new System.Drawing.Size(107, 20);
		textBox10.Size = size;
		this.txtMaximum.TabIndex = 43;
		this.txtMaximum.Tag = "";
		this.txtMaximum.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label7 = this.lblMax;
		location = new System.Drawing.Point(238, 22);
		label7.Location = location;
		this.lblMax.Name = "lblMax";
		System.Windows.Forms.Label label8 = this.lblMax;
		size = new System.Drawing.Size(107, 15);
		label8.Size = size;
		this.lblMax.TabIndex = 42;
		this.lblMax.Text = "Maximum";
		System.Windows.Forms.TextBox textBox11 = this.txtOptimal;
		location = new System.Drawing.Point(125, 44);
		textBox11.Location = location;
		this.txtOptimal.MaxLength = 250;
		this.txtOptimal.Name = "txtOptimal";
		System.Windows.Forms.TextBox textBox12 = this.txtOptimal;
		size = new System.Drawing.Size(107, 20);
		textBox12.Size = size;
		this.txtOptimal.TabIndex = 41;
		this.txtOptimal.Tag = "";
		this.txtOptimal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label9 = this.lblOpt;
		location = new System.Drawing.Point(122, 22);
		label9.Location = location;
		this.lblOpt.Name = "lblOpt";
		System.Windows.Forms.Label label10 = this.lblOpt;
		size = new System.Drawing.Size(107, 15);
		label10.Size = size;
		this.lblOpt.TabIndex = 40;
		this.lblOpt.Text = "Optimal";
		System.Windows.Forms.TextBox textBox13 = this.txtMinimum;
		location = new System.Drawing.Point(12, 44);
		textBox13.Location = location;
		this.txtMinimum.MaxLength = 250;
		this.txtMinimum.Name = "txtMinimum";
		System.Windows.Forms.TextBox textBox14 = this.txtMinimum;
		size = new System.Drawing.Size(107, 20);
		textBox14.Size = size;
		this.txtMinimum.TabIndex = 39;
		this.txtMinimum.Tag = "";
		this.txtMinimum.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label11 = this.lblMin;
		location = new System.Drawing.Point(9, 22);
		label11.Location = location;
		this.lblMin.Name = "lblMin";
		System.Windows.Forms.Label label12 = this.lblMin;
		size = new System.Drawing.Size(107, 15);
		label12.Size = size;
		this.lblMin.TabIndex = 38;
		this.lblMin.Text = "Minimum";
		System.Windows.Forms.Label label13 = this.lblTechnicalDetail;
		location = new System.Drawing.Point(374, 106);
		label13.Location = location;
		this.lblTechnicalDetail.Name = "lblTechnicalDetail";
		System.Windows.Forms.Label label14 = this.lblTechnicalDetail;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblTechnicalDetail.TabIndex = 23;
		this.lblTechnicalDetail.Text = "Technical Detail";
		System.Windows.Forms.TextBox textBox15 = this.txtTechDetails;
		location = new System.Drawing.Point(480, 106);
		textBox15.Location = location;
		this.txtTechDetails.MaxLength = 250;
		this.txtTechDetails.Multiline = true;
		this.txtTechDetails.Name = "txtTechDetails";
		System.Windows.Forms.TextBox textBox16 = this.txtTechDetails;
		size = new System.Drawing.Size(244, 49);
		textBox16.Size = size;
		this.txtTechDetails.TabIndex = 24;
		this.txtTechDetails.Tag = "";
		System.Windows.Forms.Label label15 = this.lblProductCreationDate;
		location = new System.Drawing.Point(375, 8);
		label15.Location = location;
		this.lblProductCreationDate.Name = "lblProductCreationDate";
		System.Windows.Forms.Label label16 = this.lblProductCreationDate;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblProductCreationDate.TabIndex = 22;
		this.lblProductCreationDate.Text = "Creation Date";
		System.Windows.Forms.TextBox textBox17 = this.txtQty;
		location = new System.Drawing.Point(480, 80);
		textBox17.Location = location;
		this.txtQty.MaxLength = 9;
		this.txtQty.Name = "txtQty";
		System.Windows.Forms.TextBox textBox18 = this.txtQty;
		size = new System.Drawing.Size(120, 20);
		textBox18.Size = size;
		this.txtQty.TabIndex = 21;
		this.txtQty.Tag = "";
		this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label17 = this.lblOpeningQty;
		location = new System.Drawing.Point(378, 83);
		label17.Location = location;
		this.lblOpeningQty.Name = "lblOpeningQty";
		System.Windows.Forms.Label label18 = this.lblOpeningQty;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblOpeningQty.TabIndex = 20;
		this.lblOpeningQty.Text = "Inventory";
		System.Windows.Forms.TextBox textBox19 = this.txtPrice;
		location = new System.Drawing.Point(480, 56);
		textBox19.Location = location;
		this.txtPrice.MaxLength = 9;
		this.txtPrice.Name = "txtPrice";
		System.Windows.Forms.TextBox textBox20 = this.txtPrice;
		size = new System.Drawing.Size(120, 20);
		textBox20.Size = size;
		this.txtPrice.TabIndex = 19;
		this.txtPrice.Tag = "";
		this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label19 = this.lblPrice;
		location = new System.Drawing.Point(378, 59);
		label19.Location = location;
		this.lblPrice.Name = "lblPrice";
		System.Windows.Forms.Label label20 = this.lblPrice;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.lblPrice.TabIndex = 18;
		this.lblPrice.Text = "Price";
		System.Windows.Forms.TextBox textBox21 = this.txtAvgCost;
		location = new System.Drawing.Point(480, 32);
		textBox21.Location = location;
		this.txtAvgCost.MaxLength = 8;
		this.txtAvgCost.Name = "txtAvgCost";
		System.Windows.Forms.TextBox textBox22 = this.txtAvgCost;
		size = new System.Drawing.Size(120, 20);
		textBox22.Size = size;
		this.txtAvgCost.TabIndex = 15;
		this.txtAvgCost.Tag = "";
		this.txtAvgCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Label label21 = this.lblAverageCost;
		location = new System.Drawing.Point(377, 34);
		label21.Location = location;
		this.lblAverageCost.Name = "lblAverageCost";
		System.Windows.Forms.Label label22 = this.lblAverageCost;
		size = new System.Drawing.Size(100, 15);
		label22.Size = size;
		this.lblAverageCost.TabIndex = 14;
		this.lblAverageCost.Text = "Average Cost";
		System.Windows.Forms.Label label23 = this.lblProductCode;
		location = new System.Drawing.Point(5, 32);
		label23.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label24 = this.lblProductCode;
		size = new System.Drawing.Size(100, 15);
		label24.Size = size;
		this.lblProductCode.TabIndex = 13;
		this.lblProductCode.Text = "Product Code";
		System.Windows.Forms.TextBox textBox23 = this.txtCode;
		location = new System.Drawing.Point(111, 32);
		textBox23.Location = location;
		this.txtCode.MaxLength = 250;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox24 = this.txtCode;
		size = new System.Drawing.Size(236, 20);
		textBox24.Size = size;
		this.txtCode.TabIndex = 12;
		this.txtCode.Tag = "";
		this.grpInvoiceOptions.BackColor = System.Drawing.SystemColors.Control;
		this.grpInvoiceOptions.Controls.Add(this.txtVar3);
		this.grpInvoiceOptions.Controls.Add(this.txtVar5);
		this.grpInvoiceOptions.Controls.Add(this.txtVar4);
		this.grpInvoiceOptions.Controls.Add(this.txtCalSeason);
		this.grpInvoiceOptions.Controls.Add(this.lblProductVariable3);
		this.grpInvoiceOptions.Controls.Add(this.lblProductVariable5);
		this.grpInvoiceOptions.Controls.Add(this.lblProductVariable4);
		this.grpInvoiceOptions.Controls.Add(this.lblCalendarSeason);
		this.grpInvoiceOptions.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpInvoiceOptions;
		location = new System.Drawing.Point(6, 231);
		groupBox3.Location = location;
		this.grpInvoiceOptions.Name = "grpInvoiceOptions";
		System.Windows.Forms.GroupBox groupBox4 = this.grpInvoiceOptions;
		size = new System.Drawing.Size(341, 120);
		groupBox4.Size = size;
		this.grpInvoiceOptions.TabIndex = 4;
		this.grpInvoiceOptions.TabStop = false;
		this.grpInvoiceOptions.Text = "Product Based";
		System.Windows.Forms.TextBox textBox25 = this.txtVar3;
		location = new System.Drawing.Point(105, 92);
		textBox25.Location = location;
		this.txtVar3.MaxLength = 250;
		this.txtVar3.Name = "txtVar3";
		System.Windows.Forms.TextBox textBox26 = this.txtVar3;
		size = new System.Drawing.Size(230, 20);
		textBox26.Size = size;
		this.txtVar3.TabIndex = 22;
		this.txtVar3.Tag = "";
		System.Windows.Forms.TextBox textBox27 = this.txtVar5;
		location = new System.Drawing.Point(105, 67);
		textBox27.Location = location;
		this.txtVar5.MaxLength = 250;
		this.txtVar5.Name = "txtVar5";
		System.Windows.Forms.TextBox textBox28 = this.txtVar5;
		size = new System.Drawing.Size(230, 20);
		textBox28.Size = size;
		this.txtVar5.TabIndex = 21;
		this.txtVar5.Tag = "";
		System.Windows.Forms.TextBox textBox29 = this.txtVar4;
		location = new System.Drawing.Point(105, 41);
		textBox29.Location = location;
		this.txtVar4.MaxLength = 250;
		this.txtVar4.Name = "txtVar4";
		System.Windows.Forms.TextBox textBox30 = this.txtVar4;
		size = new System.Drawing.Size(230, 20);
		textBox30.Size = size;
		this.txtVar4.TabIndex = 20;
		this.txtVar4.Tag = "";
		System.Windows.Forms.TextBox textBox31 = this.txtCalSeason;
		location = new System.Drawing.Point(105, 15);
		textBox31.Location = location;
		this.txtCalSeason.MaxLength = 250;
		this.txtCalSeason.Name = "txtCalSeason";
		System.Windows.Forms.TextBox textBox32 = this.txtCalSeason;
		size = new System.Drawing.Size(230, 20);
		textBox32.Size = size;
		this.txtCalSeason.TabIndex = 19;
		this.txtCalSeason.Tag = "";
		this.lblProductVariable3.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label25 = this.lblProductVariable3;
		location = new System.Drawing.Point(7, 95);
		label25.Location = location;
		this.lblProductVariable3.Name = "lblProductVariable3";
		System.Windows.Forms.Label label26 = this.lblProductVariable3;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblProductVariable3.TabIndex = 9;
		this.lblProductVariable3.Text = "Product Variable 3";
		this.lblProductVariable5.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label27 = this.lblProductVariable5;
		location = new System.Drawing.Point(7, 70);
		label27.Location = location;
		this.lblProductVariable5.Name = "lblProductVariable5";
		System.Windows.Forms.Label label28 = this.lblProductVariable5;
		size = new System.Drawing.Size(100, 15);
		label28.Size = size;
		this.lblProductVariable5.TabIndex = 6;
		this.lblProductVariable5.Text = "Product Variable 5";
		this.lblProductVariable4.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label29 = this.lblProductVariable4;
		location = new System.Drawing.Point(7, 45);
		label29.Location = location;
		this.lblProductVariable4.Name = "lblProductVariable4";
		System.Windows.Forms.Label label30 = this.lblProductVariable4;
		size = new System.Drawing.Size(100, 15);
		label30.Size = size;
		this.lblProductVariable4.TabIndex = 3;
		this.lblProductVariable4.Text = "Product Variable 4";
		System.Windows.Forms.Label label31 = this.lblCalendarSeason;
		location = new System.Drawing.Point(7, 20);
		label31.Location = location;
		this.lblCalendarSeason.Name = "lblCalendarSeason";
		System.Windows.Forms.Label label32 = this.lblCalendarSeason;
		size = new System.Drawing.Size(100, 15);
		label32.Size = size;
		this.lblCalendarSeason.TabIndex = 0;
		this.lblCalendarSeason.Text = "Cal. Season";
		this.GroupBox1.Controls.Add(this.txtvar2);
		this.GroupBox1.Controls.Add(this.txtvar1);
		this.GroupBox1.Controls.Add(this.txtPGroup);
		this.GroupBox1.Controls.Add(this.txtSubCate);
		this.GroupBox1.Controls.Add(this.txtCategory);
		this.GroupBox1.Controls.Add(this.lblProductVariable2);
		this.GroupBox1.Controls.Add(this.lblProductVariable1);
		this.GroupBox1.Controls.Add(this.lblProductGroup);
		this.GroupBox1.Controls.Add(this.lblSubCategory);
		this.GroupBox1.Controls.Add(this.lblCategory);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(8, 84);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(341, 141);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 10;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Line Item Based";
		System.Windows.Forms.TextBox textBox33 = this.txtvar2;
		location = new System.Drawing.Point(103, 116);
		textBox33.Location = location;
		this.txtvar2.MaxLength = 250;
		this.txtvar2.Name = "txtvar2";
		System.Windows.Forms.TextBox textBox34 = this.txtvar2;
		size = new System.Drawing.Size(232, 20);
		textBox34.Size = size;
		this.txtvar2.TabIndex = 18;
		this.txtvar2.Tag = "";
		System.Windows.Forms.TextBox textBox35 = this.txtvar1;
		location = new System.Drawing.Point(103, 90);
		textBox35.Location = location;
		this.txtvar1.MaxLength = 250;
		this.txtvar1.Name = "txtvar1";
		System.Windows.Forms.TextBox textBox36 = this.txtvar1;
		size = new System.Drawing.Size(232, 20);
		textBox36.Size = size;
		this.txtvar1.TabIndex = 17;
		this.txtvar1.Tag = "";
		System.Windows.Forms.TextBox textBox37 = this.txtPGroup;
		location = new System.Drawing.Point(103, 64);
		textBox37.Location = location;
		this.txtPGroup.MaxLength = 250;
		this.txtPGroup.Name = "txtPGroup";
		System.Windows.Forms.TextBox textBox38 = this.txtPGroup;
		size = new System.Drawing.Size(232, 20);
		textBox38.Size = size;
		this.txtPGroup.TabIndex = 16;
		this.txtPGroup.Tag = "";
		System.Windows.Forms.TextBox textBox39 = this.txtSubCate;
		location = new System.Drawing.Point(103, 38);
		textBox39.Location = location;
		this.txtSubCate.MaxLength = 250;
		this.txtSubCate.Name = "txtSubCate";
		System.Windows.Forms.TextBox textBox40 = this.txtSubCate;
		size = new System.Drawing.Size(232, 20);
		textBox40.Size = size;
		this.txtSubCate.TabIndex = 15;
		this.txtSubCate.Tag = "";
		System.Windows.Forms.TextBox textBox41 = this.txtCategory;
		location = new System.Drawing.Point(103, 12);
		textBox41.Location = location;
		this.txtCategory.MaxLength = 250;
		this.txtCategory.Name = "txtCategory";
		System.Windows.Forms.TextBox textBox42 = this.txtCategory;
		size = new System.Drawing.Size(232, 20);
		textBox42.Size = size;
		this.txtCategory.TabIndex = 14;
		this.txtCategory.Tag = "";
		this.lblProductVariable2.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label33 = this.lblProductVariable2;
		location = new System.Drawing.Point(7, 117);
		label33.Location = location;
		this.lblProductVariable2.Name = "lblProductVariable2";
		System.Windows.Forms.Label label34 = this.lblProductVariable2;
		size = new System.Drawing.Size(100, 15);
		label34.Size = size;
		this.lblProductVariable2.TabIndex = 12;
		this.lblProductVariable2.Text = "Product Variable 2";
		this.lblProductVariable1.ForeColor = System.Drawing.Color.Brown;
		System.Windows.Forms.Label label35 = this.lblProductVariable1;
		location = new System.Drawing.Point(7, 91);
		label35.Location = location;
		this.lblProductVariable1.Name = "lblProductVariable1";
		System.Windows.Forms.Label label36 = this.lblProductVariable1;
		size = new System.Drawing.Size(100, 15);
		label36.Size = size;
		this.lblProductVariable1.TabIndex = 9;
		this.lblProductVariable1.Text = "Product Variable 1";
		System.Windows.Forms.Label label37 = this.lblProductGroup;
		location = new System.Drawing.Point(7, 66);
		label37.Location = location;
		this.lblProductGroup.Name = "lblProductGroup";
		System.Windows.Forms.Label label38 = this.lblProductGroup;
		size = new System.Drawing.Size(100, 15);
		label38.Size = size;
		this.lblProductGroup.TabIndex = 6;
		this.lblProductGroup.Text = "Product Group";
		System.Windows.Forms.Label label39 = this.lblSubCategory;
		location = new System.Drawing.Point(7, 41);
		label39.Location = location;
		this.lblSubCategory.Name = "lblSubCategory";
		System.Windows.Forms.Label label40 = this.lblSubCategory;
		size = new System.Drawing.Size(100, 15);
		label40.Size = size;
		this.lblSubCategory.TabIndex = 3;
		this.lblSubCategory.Text = "Sub Category";
		System.Windows.Forms.Label label41 = this.lblCategory;
		location = new System.Drawing.Point(7, 17);
		label41.Location = location;
		this.lblCategory.Name = "lblCategory";
		System.Windows.Forms.Label label42 = this.lblCategory;
		size = new System.Drawing.Size(100, 15);
		label42.Size = size;
		this.lblCategory.TabIndex = 0;
		this.lblCategory.Text = "Category";
		System.Windows.Forms.TextBox textBox43 = this.txtName;
		location = new System.Drawing.Point(111, 58);
		textBox43.Location = location;
		this.txtName.MaxLength = 250;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox44 = this.txtName;
		size = new System.Drawing.Size(236, 20);
		textBox44.Size = size;
		this.txtName.TabIndex = 9;
		this.txtName.Tag = "";
		System.Windows.Forms.Label label43 = this.lblProductName;
		location = new System.Drawing.Point(5, 61);
		label43.Location = location;
		this.lblProductName.Name = "lblProductName";
		System.Windows.Forms.Label label44 = this.lblProductName;
		size = new System.Drawing.Size(100, 15);
		label44.Size = size;
		this.lblProductName.TabIndex = 8;
		this.lblProductName.Text = "Product Name";
		System.Windows.Forms.TextBox textBox45 = this.txtLineItem;
		location = new System.Drawing.Point(111, 6);
		textBox45.Location = location;
		this.txtLineItem.MaxLength = 250;
		this.txtLineItem.Name = "txtLineItem";
		System.Windows.Forms.TextBox textBox46 = this.txtLineItem;
		size = new System.Drawing.Size(236, 20);
		textBox46.Size = size;
		this.txtLineItem.TabIndex = 6;
		this.txtLineItem.Tag = "";
		System.Windows.Forms.Label label45 = this.lblLineItem;
		location = new System.Drawing.Point(3, 9);
		label45.Location = location;
		this.lblLineItem.Name = "lblLineItem";
		System.Windows.Forms.Label label46 = this.lblLineItem;
		size = new System.Drawing.Size(100, 15);
		label46.Size = size;
		this.lblLineItem.TabIndex = 4;
		this.lblLineItem.Text = "Line Item";
		this.pnlAssortment.Controls.Add(this.txtSize);
		this.pnlAssortment.Controls.Add(this.Label1);
		this.pnlAssortment.Controls.Add(this.Label2);
		this.pnlAssortment.Controls.Add(this.txtColor);
		System.Windows.Forms.Panel panel7 = this.pnlAssortment;
		location = new System.Drawing.Point(365, 322);
		panel7.Location = location;
		this.pnlAssortment.Name = "pnlAssortment";
		System.Windows.Forms.Panel panel8 = this.pnlAssortment;
		size = new System.Drawing.Size(355, 27);
		panel8.Size = size;
		this.pnlAssortment.TabIndex = 37;
		System.Windows.Forms.TextBox textBox47 = this.txtSize;
		location = new System.Drawing.Point(50, 4);
		textBox47.Location = location;
		this.txtSize.MaxLength = 250;
		this.txtSize.Name = "txtSize";
		System.Windows.Forms.TextBox textBox48 = this.txtSize;
		size = new System.Drawing.Size(109, 20);
		textBox48.Size = size;
		this.txtSize.TabIndex = 26;
		this.txtSize.Tag = "";
		System.Windows.Forms.Label label47 = this.Label1;
		location = new System.Drawing.Point(2, 7);
		label47.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label48 = this.Label1;
		size = new System.Drawing.Size(45, 16);
		label48.Size = size;
		this.Label1.TabIndex = 27;
		this.Label1.Text = "Size";
		System.Windows.Forms.Label label49 = this.Label2;
		location = new System.Drawing.Point(165, 7);
		label49.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label50 = this.Label2;
		size = new System.Drawing.Size(54, 15);
		label50.Size = size;
		this.Label2.TabIndex = 29;
		this.Label2.Text = "Color";
		System.Windows.Forms.TextBox textBox49 = this.txtColor;
		location = new System.Drawing.Point(225, 4);
		textBox49.Location = location;
		this.txtColor.MaxLength = 250;
		this.txtColor.Name = "txtColor";
		System.Windows.Forms.TextBox textBox50 = this.txtColor;
		size = new System.Drawing.Size(124, 20);
		textBox50.Size = size;
		this.txtColor.TabIndex = 28;
		this.txtColor.Tag = "";
		this.tabpgSearch.Controls.Add(this.btnOsk);
		this.tabpgSearch.Controls.Add(this.btnSearch);
		this.tabpgSearch.Controls.Add(this.grdSearch);
		this.tabpgSearch.Controls.Add(this.UiCtrlGridBar2);
		this.tabpgSearch.Controls.Add(this.txtProdBatchNo);
		this.tabpgSearch.Controls.Add(this.lblProdBatchNo);
		System.Windows.Forms.TabPage tabPage11 = this.tabpgSearch;
		location = new System.Drawing.Point(4, 22);
		tabPage11.Location = location;
		this.tabpgSearch.Name = "tabpgSearch";
		System.Windows.Forms.TabPage tabPage12 = this.tabpgSearch;
		padding = new System.Windows.Forms.Padding(3);
		tabPage12.Padding = padding;
		System.Windows.Forms.TabPage tabPage13 = this.tabpgSearch;
		size = new System.Drawing.Size(812, 426);
		tabPage13.Size = size;
		this.tabpgSearch.TabIndex = 3;
		this.tabpgSearch.Text = "Product Batch Wise Search";
		this.tabpgSearch.UseVisualStyleBackColor = true;
		this.btnOsk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnOsk.FlatAppearance.BorderSize = 0;
		System.Windows.Forms.Button button = this.btnOsk;
		location = new System.Drawing.Point(699, 17);
		button.Location = location;
		this.btnOsk.Name = "btnOsk";
		System.Windows.Forms.Button button2 = this.btnOsk;
		size = new System.Drawing.Size(100, 33);
		button2.Size = size;
		this.btnOsk.TabIndex = 65;
		this.btnOsk.UseVisualStyleBackColor = true;
		this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSearch;
		location = new System.Drawing.Point(434, 17);
		button3.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button4 = this.btnSearch;
		size = new System.Drawing.Size(100, 33);
		button4.Size = size;
		this.btnSearch.TabIndex = 35;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.grdSearch.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSearch.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdSearch;
		location = new System.Drawing.Point(8, 95);
		gridEX7.Location = location;
		this.grdSearch.Name = "grdSearch";
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdSearch;
		size = new System.Drawing.Size(791, 312);
		gridEX8.Size = size;
		this.grdSearch.TabIndex = 33;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 63);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdSearch;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(793, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar2.TabIndex = 34;
		this.txtProdBatchNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtProdBatchNo.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.TextBox textBox51 = this.txtProdBatchNo;
		location = new System.Drawing.Point(177, 17);
		textBox51.Location = location;
		this.txtProdBatchNo.MaxLength = 20;
		this.txtProdBatchNo.Name = "txtProdBatchNo";
		System.Windows.Forms.TextBox textBox52 = this.txtProdBatchNo;
		size = new System.Drawing.Size(245, 30);
		textBox52.Size = size;
		this.txtProdBatchNo.TabIndex = 32;
		this.txtProdBatchNo.Tag = "";
		this.lblProdBatchNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.lblProdBatchNo;
		location = new System.Drawing.Point(10, 18);
		label51.Location = location;
		this.lblProdBatchNo.Name = "lblProdBatchNo";
		System.Windows.Forms.Label label52 = this.lblProdBatchNo;
		size = new System.Drawing.Size(172, 27);
		label52.Size = size;
		this.lblProdBatchNo.TabIndex = 31;
		this.lblProdBatchNo.Text = "Product Batch No.";
		this.tabCustomerSales.Controls.Add(this.grdCustomerSales);
		System.Windows.Forms.TabPage tabPage14 = this.tabCustomerSales;
		location = new System.Drawing.Point(4, 22);
		tabPage14.Location = location;
		this.tabCustomerSales.Name = "tabCustomerSales";
		System.Windows.Forms.TabPage tabPage15 = this.tabCustomerSales;
		size = new System.Drawing.Size(812, 426);
		tabPage15.Size = size;
		this.tabCustomerSales.TabIndex = 4;
		this.tabCustomerSales.Text = "Customer Sales";
		this.tabCustomerSales.UseVisualStyleBackColor = true;
		this.grdCustomerSales.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdCustomerSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCustomerSales.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdCustomerSales;
		location = new System.Drawing.Point(8, 9);
		gridEX9.Location = location;
		this.grdCustomerSales.Name = "grdCustomerSales";
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdCustomerSales;
		size = new System.Drawing.Size(796, 396);
		gridEX10.Size = size;
		this.grdCustomerSales.TabIndex = 4;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(820, 452);
		this.ClientSize = size;
		this.Controls.Add(this.tabProductHistory);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductPurchaseHistory";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Product Purchase/Sale History";
		((System.ComponentModel.ISupportInitialize)this.grdPurchase).EndInit();
		this.tabProductHistory.ResumeLayout(false);
		this.tabpgPurchase.ResumeLayout(false);
		this.tabpgPurchase.PerformLayout();
		this.pnlPurchase.ResumeLayout(false);
		this.pnlPurchase.PerformLayout();
		this.tabpgPurchaseRetrun.ResumeLayout(false);
		this.tabpgPurchaseRetrun.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdReturn).EndInit();
		this.tabpgSales.ResumeLayout(false);
		this.tabpgSales.PerformLayout();
		this.pnlSales.ResumeLayout(false);
		this.pnlSales.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSales).EndInit();
		this.tabpgProduct.ResumeLayout(false);
		this.tabpgProduct.PerformLayout();
		this.grpBoxInvLevel.ResumeLayout(false);
		this.grpBoxInvLevel.PerformLayout();
		this.grpInvoiceOptions.ResumeLayout(false);
		this.grpInvoiceOptions.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.pnlAssortment.ResumeLayout(false);
		this.pnlAssortment.PerformLayout();
		this.tabpgSearch.ResumeLayout(false);
		this.tabpgSearch.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearch).EndInit();
		this.tabCustomerSales.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdCustomerSales).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Operators.CompareString(Condition, grdPurchase.Name, TextCompare: false) == 0)
			{
				grdPurchase.RootTable.Columns[10].Visible = false;
				grdPurchase.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdPurchase.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdPurchase.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdPurchase.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdPurchase.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdPurchase.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdPurchase.RootTable.Columns[5].FormatString = string.Empty;
				grdPurchase.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdPurchase.RootTable.Columns[9].Visible = true;
				}
				else
				{
					grdPurchase.RootTable.Columns[9].Visible = false;
				}
				grdPurchase.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdPurchase.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				UiCtrlGridBar1.txtGridTitle.Text = "Product Purchase History";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdPurchase.Name, grdPurchase);
				grdPurchase.RootTable.RowHeight = 25;
				grdPurchase.HeaderFormatStyle.FontSize = 13f;
				grdPurchase.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdPurchase.ScrollBarWidth = 25;
			}
			else if (Operators.CompareString(Condition, grdSales.Name, TextCompare: false) == 0)
			{
				grdSales.RootTable.Columns[9].Visible = false;
				grdSales.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdSales.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdSales.RootTable.Columns[5].FormatString = string.Empty;
				grdSales.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdSales.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridBarSales.txtGridTitle.Text = "Product Sales History";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdSales.Name, grdSales);
				grdSales.RootTable.RowHeight = 25;
				grdSales.HeaderFormatStyle.FontSize = 13f;
				grdSales.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdSales.ScrollBarWidth = 25;
			}
			else if (Operators.CompareString(Condition, grdSearch.Name, TextCompare: false) == 0)
			{
				grdSearch.RootTable.Columns[3].Visible = false;
				grdSearch.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdSearch.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSearch.RootTable.Columns[2].FormatString = string.Empty;
				grdSearch.RootTable.Columns[2].TextAlignment = TextAlignment.Near;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdSearch.RootTable.Columns[9].Visible = true;
				}
				else
				{
					grdSearch.RootTable.Columns[9].Visible = false;
				}
				UiCtrlGridBar2.txtGridTitle.Text = "Product Batch No Search";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdSearch.Name, grdSearch);
				grdSearch.RootTable.RowHeight = 25;
				grdSearch.HeaderFormatStyle.FontSize = 13f;
				grdSearch.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdSearch.ScrollBarWidth = 25;
			}
			else if (Operators.CompareString(Condition, grdCustomerSales.Name, TextCompare: false) == 0)
			{
				grdCustomerSales.AllowEdit = InheritableBoolean.False;
				grdCustomerSales.AllowDelete = InheritableBoolean.False;
				grdCustomerSales.FilterMode = FilterMode.Automatic;
				grdCustomerSales.FilterRowInfoText = "Search here....";
				grdCustomerSales.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				grdCustomerSales.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.Columns[2].Width = 130;
				grdCustomerSales.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdCustomerSales.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdCustomerSales.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdCustomerSales.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.Columns[3].Width = 120;
				grdCustomerSales.RootTable.Columns[7].Visible = false;
				grdCustomerSales.RootTable.Columns[5].Visible = false;
				grdCustomerSales.RootTable.Columns[6].Visible = false;
				grdCustomerSales.RootTable.Columns[0].Width = 120;
				grdCustomerSales.RootTable.Columns[1].Width = 130;
				grdCustomerSales.RootTable.Columns[4].Width = 120;
				grdCustomerSales.RootTable.Columns[0].Caption = "Receipt #";
				grdCustomerSales.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.Columns[1].Caption = "Sale Date";
				grdCustomerSales.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.Columns[2].Caption = "Net Total";
				grdCustomerSales.RootTable.Columns[3].Caption = "Quantity";
				grdCustomerSales.RootTable.Columns[4].Caption = "POS Code";
				grdCustomerSales.RootTable.RowHeight = 25;
				grdCustomerSales.HeaderFormatStyle.FontSize = 13f;
				grdCustomerSales.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdCustomerSales.ScrollBarWidth = 25;
				grdCustomerSales.RootTable.ChildTables[0].Columns[1].Visible = false;
				grdCustomerSales.RootTable.ChildTables[0].Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[9].AggregateFunction = AggregateFunction.Sum;
				grdCustomerSales.RootTable.ChildTables[0].Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdCustomerSales.RootTable.ChildTables[0].Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdCustomerSales.RootTable.ChildTables[0].Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[13].AggregateFunction = AggregateFunction.Sum;
				grdCustomerSales.RootTable.ChildTables[0].Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCustomerSales.RootTable.ChildTables[0].Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdCustomerSales.RootTable.ChildTables[0].Columns[2].Visible = false;
				grdCustomerSales.RootTable.ChildTables[0].Columns[3].Visible = false;
				grdCustomerSales.RootTable.ChildTables[0].Columns[1].Visible = false;
				grdCustomerSales.RootTable.ChildTables[0].Columns[14].Visible = false;
				grdCustomerSales.RootTable.ChildTables[0].Columns[0].Visible = false;
				grdCustomerSales.RootTable.ChildTables[0].Columns[6].Caption = "Size";
				grdCustomerSales.RootTable.ChildTables[0].Columns[9].Caption = "Qty";
				grdCustomerSales.RootTable.ChildTables[0].Columns[7].Caption = "Color";
				grdCustomerSales.RootTable.ChildTables[0].Columns[8].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.ChildTables[0].Columns[9].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.ChildTables[0].Columns[10].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.ChildTables[0].Columns[11].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.ChildTables[0].Columns[12].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.ChildTables[0].Columns[13].TextAlignment = TextAlignment.Far;
				grdCustomerSales.RootTable.ChildTables[0].TableHeader = InheritableBoolean.True;
			}
			else if (Operators.CompareString(Condition, grdReturn.Name, TextCompare: false) == 0)
			{
				grdReturn.RootTable.Columns[9].Visible = false;
				grdReturn.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdReturn.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdReturn.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdReturn.RootTable.Columns[5].FormatString = string.Empty;
				grdReturn.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdReturn.RootTable.Columns[8].Visible = true;
				}
				else
				{
					grdReturn.RootTable.Columns[8].Visible = false;
				}
				grdReturn.RootTable.Columns[10].Visible = false;
				grdReturn.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdReturn.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				UiCtrlGridBar1.txtGridTitle.Text = "Product Purchase History";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdReturn.Name, grdReturn);
				grdReturn.RootTable.RowHeight = 25;
				grdReturn.HeaderFormatStyle.FontSize = 13f;
				grdReturn.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
				grdReturn.ScrollBarWidth = 25;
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Operators.CompareString(Condition, grdPurchase.Name, TextCompare: false) == 0)
			{
				stringBuilder.AppendLine(" SELECT     TOP (10) CASE WHEN (tbldeflineitems.isassortmentenabled = 1) ");
				stringBuilder.AppendLine(" THEN tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_code END AS [Product Code], ");
				stringBuilder.AppendLine(" tblDefProducts.item_name AS [Product Name], tblDefCombinitions.field_name AS Color, tblDefSizes.field_name AS Size,  ");
				stringBuilder.AppendLine(" tblDefSuppliers.field_name AS Supplier, tblSupplierInvoice.batch_no as [Batch No], tblSupplierInvoice.invoice_date AS [GRN Date], tblProductionInventory.Purchase_qty AS Qty,  ");
				stringBuilder.AppendLine(" tblProductionInventory.Product_Sampling+tblProductionInventory.Product_scheme as FOC, tblProductionInventory.Gross_Unit_Price AS Rate, tbldeflineitems.isassortmentenabled, tblProductionInventory.Product_discount_amount AS Discount ");
				stringBuilder.AppendLine(" FROM         tblSupplierInvoice INNER JOIN ");
				stringBuilder.AppendLine("   tblProductionInventory ON tblSupplierInvoice.shop_id = tblProductionInventory.shop_id AND  ");
				stringBuilder.AppendLine(" tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ");
				if (!_Condition)
				{
					stringBuilder.AppendLine(" WHERE     (tblProductionInventory.Product_Item_ID = " + Conversions.ToString(_ItemID) + " and tblProductionInventory.Shop_id = " + Conversions.ToString(_ShopID) + ") ");
				}
				else
				{
					stringBuilder.AppendLine(" WHERE     (tblProductionInventory.Product_Item_ID = " + Conversions.ToString(_ItemID) + " ) ");
				}
				stringBuilder.AppendLine(" AND  tblProductionInventory.batch_Type = 'Purchase' AND tblSupplierInvoice.invoice_no <> 'ClosingInv'  ");
				if (optCustomerSpecific.Checked)
				{
					stringBuilder.AppendLine(" and tblDefSuppliers.Supplier_ID = " + Conversions.ToString(_SupplierID));
				}
				stringBuilder.AppendLine("ORDER BY [GRN Date] DESC ");
				grdPurchase.DataSource = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				grdPurchase.RetrieveStructure();
				ApplyGridSettings(grdPurchase.Name);
				chkProductDetail_CheckedChanged(chkProductDetail, null);
			}
			else if (Operators.CompareString(Condition, grdSales.Name, TextCompare: false) == 0)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" Select top 10 case when(tblDefLineItems.isAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number  end AS [Product Code], ");
				stringBuilder.AppendLine(" tbldefproducts.item_name as [Product Name],  ");
				stringBuilder.AppendLine(" tbldefCombinitions.field_name as Color, ");
				stringBuilder.AppendLine(" tbldefsizes.field_name as Size,  ");
				stringBuilder.AppendLine(" member_name as Customer,");
				stringBuilder.AppendLine(" tblsales.sale_id as Invoice , ");
				stringBuilder.AppendLine(" tblsales.sale_date  as Date, ");
				stringBuilder.AppendLine(" isnull(tblsaleslineitems.qty,0) as Quantity, ");
				stringBuilder.AppendLine(" isnull(tblsaleslineitems.unit_price,0) - isnull(product_discount_amount,0) - isnull(mem_discount_amount,0) - ");
				string shopConfigurationValue = ShopDAL.GetShopConfigurationValue(_ShopID, "IsShowTagPrice");
				if (Operators.CompareString(shopConfigurationValue, "True", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" isnull(product_mkt_discount, 0) +  isnull(product_adj_discount,0) / case when (tblsaleslineitems.qty is null OR tblsaleslineitems.qty = 0 ) then 1 else tblsaleslineitems.qty end  as [Price], ");
				}
				else
				{
					stringBuilder.AppendLine(" isnull(product_mkt_discount, 0) +  isnull(product_adj_discount,0) / case when (tblsaleslineitems.qty is null OR tblsaleslineitems.qty = 0 ) then 1 else tblsaleslineitems.qty end  + isnull(vatChargedPerUnit,0) as [Price], ");
				}
				stringBuilder.AppendLine("     tblDefLineItems.isAssortmentEnabled ");
				if (_Condition)
				{
					stringBuilder.AppendLine(" , tbldefshops.shop_name ");
				}
				stringBuilder.AppendLine(" FROM         tblDefProducts INNER JOIN ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN ");
				stringBuilder.AppendLine(" tblSales INNER JOIN ");
				stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON ");
				stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN ");
				stringBuilder.AppendLine(" tblMemberInfo ON tblSales.memberShopID = tblMemberInfo.shop_id AND tblSales.member_id = tblMemberInfo.member_id ");
				stringBuilder.AppendLine(" inner join tbldefshops ON tblSales.shop_id = tbldefshops.shop_id ");
				if (_ShopID > 0)
				{
					stringBuilder.AppendLine("     Where(tblsales.shop_id = " + Conversions.ToString(_ShopID) + " And tblSalesLineItems.Product_Item_ID =  " + Conversions.ToString(_ItemID) + ") ");
				}
				else
				{
					stringBuilder.AppendLine("     Where(tblSalesLineItems.Product_Item_ID =  " + Conversions.ToString(_ItemID) + ") ");
				}
				if (optCustomerSales.Checked)
				{
					stringBuilder.AppendLine(" and tblSales.member_ID = " + Conversions.ToString(_CustomerID));
				}
				stringBuilder.AppendLine(" Order By tblsales.sale_Date desc ");
				grdSales.DataSource = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				grdSales.RetrieveStructure();
				ApplyGridSettings(grdSales.Name);
				chkProductDetail_CheckedChanged(chkSalesProductDetail, null);
			}
			else if (Operators.CompareString(Condition, "Product", TextCompare: false) == 0)
			{
				string strSql = "SELECT  case when ( tblDefLineItems.isassortmentEnabled = 1) then tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code  else tblDefProducts.Product_code end  AS [Product Code], tblDefProducts.item_name AS [Product Name], tblDefCategory.field_code AS Category, tblDefDefects.field_name AS SubCategory ,cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "], tblDefCalendarSeasons.field_code AS Season, tblDefProductGroups.field_name AS [Product Group], tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "], tblDefProducts.number_of_pieces AS Pieces, tblDefProducts.Creation_Date AS [Creation Date], cboDesignType.Design , case when (tblDefProducts.status = 1) then 'Yes' else 'No' end  AS Active, tblProductItem.Avg_Cost_Price AS [Average Cost], cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "], cboPurchaseType.[Purchase Type], cboManufactureType.[Manufacture Type] , cboAcquire.[Acquire Type], tblDefSuppliers.field_name AS Supplier, tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "], tblDefProductValueAdditionBy.Field_Name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "], tblDefProducts.Technical_details AS [Technical Details], tblDefProducts.sort_order AS [Sort Order], cboCostType.[Cost Type],IsUserDefine as [Is User Define],Other_Code as [Other Code] ,  cboDiscountTypes.field_name AS Unit, tblDefProducts.Pur_Con_factor as [Pur Con Factor] ,tblDefProducts.Sale_Tax as [Sale Tax],Tax_At_Retail_Price, ISNULL(tblDefProducts.Barcode_Print, 0) as [Barcode Print], tblDefProducts.Product_ID as [Product ID], tblDefLineItems.Field_name as LineItem, tblDefSizes.Field_Name as [Size] , tbldefcombinitions.field_name as Color, tblDefLineItems.isassortmentEnabled  FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID LEFT OUTER JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT  OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.Packaging_code_id LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN tblDefDefects ON  tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN    cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id  left outer join cboProductGender  on tblDefProducts.Gender = cboProductGender.Product_Gender_ID left outer join cboProductLifeType  on tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Manufacture Type]          FROM          dbo.cboTableCollection AS cboManuType        WHERE      (CboTableName = 'cboProductManufacturedBy')) AS cboManufactureType ON   dbo.tblDefProducts.Manufacture_type = cboManufactureType.CboID  left outer join   (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Acquire Type]        FROM          dbo.cboTableCollection AS cboAcq        WHERE      (CboTableName = 'cboProductAcquireType')) AS cboAcquire ON dbo.tblDefProducts.Acquire_type = cboAcquire.CboID   left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Purchase Type]        FROM          dbo.cboTableCollection AS cboPurType        WHERE      (CboTableName = 'cboProductPurchaseType')) AS cboPurchaseType ON   dbo.tblDefProducts.Purchase_type = cboPurchaseType.CboID   left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Cost Type]        FROM          dbo.cboTableCollection AS cboCost        WHERE      (CboTableName = 'cboCostType')) AS cboCostType ON dbo.tblDefProducts.Cost_Type = cboCostType.CboID left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Design]        FROM          dbo.cboTableCollection AS cboDesign        WHERE      (CboTableName = 'cboDesign')) AS cboDesignType ON dbo.tblDefProducts.Basic_Designed = cboDesignType.CboID inner join tblProductItem on tblProductItem.Product_iD = tbldefproducts.Product_ID  inner join tblDefSizes on tblDefSizes.Size_ID = tblProductItem.Size_ID inner join tblDefCombinitions on tblDefCombinitions.Combinition_Id = tblproductItem.Combinition_ID  WHERE tblProductItem.Product_Item_ID =  " + Conversions.ToString(_ItemID) + "  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefProducts.item_name";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count > 0)
				{
					txtLineItem.Text = Conversions.ToString(dataTable.Rows[0]["LineItem"]);
					txtName.Text = Conversions.ToString(dataTable.Rows[0]["Product Name"]);
					txtCode.Text = Conversions.ToString(dataTable.Rows[0]["Product Code"]);
					txtCategory.Text = dataTable.Rows[0]["Category"].ToString();
					txtSubCate.Text = dataTable.Rows[0]["SubCategory"].ToString();
					txtPGroup.Text = dataTable.Rows[0]["Product Group"].ToString();
					txtvar1.Text = dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Product Gender")].ToString();
					txtvar2.Text = dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Age Group")].ToString();
					txtCalSeason.Text = dataTable.Rows[0]["Season"].ToString();
					txtVar3.Text = dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Life Type")].ToString();
					txtVar4.Text = dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")].ToString();
					txtVar5.Text = dataTable.Rows[0][global::Utility.Utility.GetSystemConfigurationValue("Value Addition")].ToString();
					txtAvgCost.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Average Cost"]), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					txtCreationDate.Text = Conversions.ToString(dataTable.Rows[0]["Creation Date"]);
					txtSupplier.Text = dataTable.Rows[0]["Supplier"].ToString();
					txtTechDetails.Text = dataTable.Rows[0]["Technical Details"].ToString();
					chkNoBarcodePrint.Checked = Conversions.ToBoolean(dataTable.Rows[0]["Barcode Print"]);
					chkUserDefined.Checked = Conversion.Val(dataTable.Rows[0]["Is User Define"].ToString()) != 0.0;
					txtSize.Text = Conversions.ToString(dataTable.Rows[0]["Size"]);
					txtColor.Text = Conversions.ToString(dataTable.Rows[0]["Color"]);
					txtFactor.Text = dataTable.Rows[0]["Pur Con Factor"].ToString();
					txtUnit.Text = dataTable.Rows[0]["Unit"].ToString();
					pnlAssortment.Visible = Conversions.ToBoolean(dataTable.Rows[0]["isassortmentEnabled"]);
					string strSql2 = " select isnull(Product_price,0) from tbldefproductPrice where Product_Item_ID = " + Conversions.ToString(_ItemID) + " And end_Date Is null";
					DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql2);
					if (dataRow == null)
					{
						txtPrice.Text = Conversions.ToString(0);
					}
					else
					{
						txtPrice.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(dataRow[0]), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					}
					strSql2 = "select quantity from tblshopProductInventory where Product_Item_ID  = " + Conversions.ToString(_ItemID) + "  and shop_id = " + Conversions.ToString(_ShopID);
					dataRow = new DAL.DALReports().ReturnDataRow(strSql2);
					if (dataRow == null)
					{
						txtQty.Text = Conversions.ToString(0);
					}
					else
					{
						txtQty.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(dataRow[0]), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					}
					strSql2 = "select isnull(min_Level,0) as min, isnull(opt_level,0) as opt, isnull(Max_level,0) as max from tblDefProductInvLevelNBlock where Product_Item_ID  = " + Conversions.ToString(_ItemID) + "  and shop_id = " + Conversions.ToString(_ShopID);
					dataRow = new DAL.DALReports().ReturnDataRow(strSql2);
					if (dataRow == null)
					{
						txtMinimum.Text = Conversions.ToString(0);
						txtOptimal.Text = Conversions.ToString(0);
						txtMaximum.Text = Conversions.ToString(0);
					}
					else
					{
						txtMinimum.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(dataRow[0]), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
						txtOptimal.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(dataRow[1]), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
						txtMaximum.Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(dataRow[2]), global::Utility.Utility.gintQtyRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True);
					}
					DisableFields(disable: false);
				}
			}
			else if (Operators.CompareString(Condition, grdSearch.Name, TextCompare: false) == 0)
			{
				stringBuilder.AppendLine("SELECT     tblSupplierInvoice.invoice_no AS [Invoice No], tblSupplierInvoice.invoice_date AS [Invoice Date], tblSupplierInvoice.batch_no AS [Inv Batch No], ");
				stringBuilder.AppendLine("tblDefSuppliers.supplier_id AS [Supp ID], tblDefSuppliers.field_name AS [Supplier Name], tblDefProducts.Product_number AS [Product Code], tblDefProducts.item_name AS [Product Name], ");
				stringBuilder.AppendLine("tblProductionInventory.product_batch_no AS [Product Batch No], tblProductionInventory.transfer_quantity AS Quantity, ");
				stringBuilder.AppendLine("tblProductionInventory.Product_Unit_Price AS Rate FROM         tblProductionInventory INNER JOIN ");
				stringBuilder.AppendLine("tblSupplierInvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND ");
				stringBuilder.AppendLine("tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no INNER JOIN ");
				stringBuilder.AppendLine("tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id INNER JOIN ");
				stringBuilder.AppendLine("tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine("tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id ");
				stringBuilder.AppendLine("WHERE     (tblProductionInventory.product_batch_no LIKE '%" + txtProdBatchNo.Text + "%') AND (tblProductionInventory.shop_id = " + Conversions.ToString(_ShopID) + ") AND ");
				stringBuilder.AppendLine("(tblProductionInventory.batch_type = N'Purchase')");
				grdSearch.DataSource = new DALReports().GetDataTable(stringBuilder.ToString());
				grdSearch.RetrieveStructure();
				ApplyGridSettings(grdSearch.Name);
			}
			else if (Operators.CompareString(Condition, grdReturn.Name, TextCompare: false) == 0)
			{
				stringBuilder.AppendLine(" SELECT     TOP (10) CASE WHEN (tbldeflineitems.isassortmentenabled = 1)  ");
				stringBuilder.AppendLine(" THEN tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_code END AS [Product Code],  ");
				stringBuilder.AppendLine(" tblDefProducts.item_name AS [Product Name], tblDefCombinitions.field_name AS Color, tblDefSizes.field_name AS Size,    ");
				stringBuilder.AppendLine(" tblDefSuppliers.field_name AS Supplier, tblSuppPurchaseReturn.return_batchno as [Batch No], tblSuppPurchaseReturn.return_date AS [Return Date], abs(tblProductionInventory.transfer_quantity) AS Qty,    ");
				stringBuilder.AppendLine(" tblProductionInventory.Gross_Unit_Price AS Rate, tbldeflineitems.isassortmentenabled, tblProductionInventory.Product_discount_amount AS Discount  ");
				stringBuilder.AppendLine(" FROM tblSuppPurchaseReturn INNER JOIN  ");
				stringBuilder.AppendLine(" tblProductionInventory ON tblSuppPurchaseReturn.shop_id = tblProductionInventory.shop_id AND   ");
				stringBuilder.AppendLine(" tblSuppPurchaseReturn.return_batchno = tblProductionInventory.Batch_No INNER JOIN  ");
				stringBuilder.AppendLine(" tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ");
				if (!_Condition)
				{
					stringBuilder.AppendLine(" WHERE     (tblProductionInventory.Product_Item_ID = " + Conversions.ToString(_ItemID) + " and tblProductionInventory.Shop_id = " + Conversions.ToString(_ShopID) + ") ");
				}
				else
				{
					stringBuilder.AppendLine(" WHERE     (tblProductionInventory.Product_Item_ID = " + Conversions.ToString(_ItemID) + " ) ");
				}
				stringBuilder.AppendLine(" AND  tblProductionInventory.batch_Type = 'Return'");
				if (optSpecificReturns.Checked)
				{
					stringBuilder.AppendLine(" and tblDefSuppliers.Supplier_ID = " + Conversions.ToString(_SupplierID));
				}
				stringBuilder.AppendLine("ORDER BY [Return Date] DESC ");
				grdReturn.DataSource = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				grdReturn.RetrieveStructure();
				ApplyGridSettings(grdReturn.Name);
				chkProductDetail_CheckedChanged(chkReturnProduct, null);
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
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			chkSalesProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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

	private void DisableFields(bool disable)
	{
		try
		{
			txtLineItem.Enabled = disable;
			txtName.Enabled = disable;
			txtCode.Enabled = disable;
			txtCategory.Enabled = disable;
			txtSubCate.Enabled = disable;
			txtPGroup.Enabled = disable;
			txtvar1.Enabled = disable;
			txtvar2.Enabled = disable;
			txtCalSeason.Enabled = disable;
			txtVar3.Enabled = disable;
			txtVar4.Enabled = disable;
			txtVar5.Enabled = disable;
			txtAvgCost.Enabled = disable;
			txtCreationDate.Enabled = disable;
			txtSupplier.Enabled = disable;
			txtTechDetails.Enabled = disable;
			chkNoBarcodePrint.Enabled = disable;
			chkUserDefined.Enabled = disable;
			txtSize.Enabled = disable;
			txtColor.Enabled = disable;
			txtFactor.Enabled = disable;
			txtUnit.Enabled = disable;
			pnlAssortment.Enabled = disable;
			txtPrice.Enabled = disable;
			txtQty.Enabled = disable;
			txtMinimum.Enabled = disable;
			txtOptimal.Enabled = disable;
			txtMaximum.Enabled = disable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductPurchaseHistory_KeyPress(object sender, KeyEventArgs e)
	{
		try
		{
			if (OSK != null)
			{
				if ((!OSK.HasExited && e.KeyCode == Keys.Escape) ? true : false)
				{
					try
					{
						OSK.Kill();
						OSK.Close();
						OSK = null;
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
			else if (e.KeyCode == Keys.Escape)
			{
				Close();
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

	private void frmProductPurchaseHistory_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			SetConfigurationBaseSetting();
			GetAllRecords(grdPurchase.Name);
			GetAllRecords(grdSales.Name);
			GetAllRecords(grdReturn.Name);
			GetAllRecords("Product");
			lblProductVariable1.Text = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
			lblProductVariable2.Text = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
			lblProductVariable3.Text = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
			lblProductVariable4.Text = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
			lblProductVariable5.Text = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
			pnlPurchase.Enabled = Conversions.ToBoolean(Interaction.IIf(_SupplierID == 0, false, true));
			Panel1.Enabled = Conversions.ToBoolean(Interaction.IIf(_SupplierID == 0, false, true));
			pnlSales.Enabled = Conversions.ToBoolean(Interaction.IIf(_CustomerID == 0, false, true));
			optAllPurchases.CheckedChanged += optAllPurchases_CheckedChanged;
			optCustomerSpecific.CheckedChanged += optAllPurchases_CheckedChanged;
			optAllSales.CheckedChanged += optAllSales_CheckedChanged;
			optCustomerSales.CheckedChanged += optAllSales_CheckedChanged;
			optAllReturns.CheckedChanged += optAllReturns_CheckedChanged;
			optSpecificReturns.CheckedChanged += optAllReturns_CheckedChanged;
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				lblAverageCost.Visible = true;
				txtAvgCost.Visible = true;
			}
			else
			{
				lblAverageCost.Visible = false;
				txtAvgCost.Visible = false;
			}
			chkProductDetail.Font = new Font(chkProductDetail.Font.FontFamily, 15f, FontStyle.Regular);
			optAllPurchases.Font = new Font(optAllPurchases.Font.FontFamily, 15f, FontStyle.Regular);
			optCustomerSpecific.Font = new Font(optCustomerSpecific.Font.FontFamily, 15f, FontStyle.Regular);
			chkSalesProductDetail.Font = new Font(chkSalesProductDetail.Font.FontFamily, 15f, FontStyle.Regular);
			optAllSales.Font = new Font(optAllSales.Font.FontFamily, 15f, FontStyle.Regular);
			optCustomerSales.Font = new Font(optCustomerSales.Font.FontFamily, 15f, FontStyle.Regular);
			lblProdBatchNo.Font = new Font(lblProdBatchNo.Font.FontFamily, 15f, FontStyle.Regular);
			txtProdBatchNo.Font = new Font(txtProdBatchNo.Font.FontFamily, 15f, FontStyle.Regular);
			btnSearch.Font = new Font(btnSearch.Font.FontFamily, 15f, FontStyle.Regular);
			btnOsk.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			btnOsk.BackgroundImageLayout = ImageLayout.Zoom;
			chkReturnProduct.Font = new Font(chkReturnProduct.Font.FontFamily, 15f, FontStyle.Regular);
			optAllReturns.Font = new Font(optAllReturns.Font.FontFamily, 15f, FontStyle.Regular);
			optSpecificReturns.Font = new Font(optSpecificReturns.Font.FontFamily, 15f, FontStyle.Regular);
			if (string.IsNullOrEmpty(_FormCallName))
			{
				tabProductHistory.TabPages.Remove(tabCustomerSales);
			}
			if ((_CustomerID == 0) | (_MemberShopId == 0))
			{
				foreach (Control control in tabCustomerSales.Controls)
				{
					control.Enabled = false;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select top 10 convert(nvarchar(50),  s.sale_id ) invoice_no,sale_date,NT_amount,sum(qty) qty,pos_code,member_id,memberShopID,s.shop_id from tblsales s ");
			stringBuilder.AppendLine(" inner join tblSalesLineItems sl on s.sale_id = sl.sale_id and s.shop_id = sl.shop_id ");
			stringBuilder.AppendLine(" where  member_id = " + Conversions.ToString(_CustomerID) + " and memberShopID = " + Conversions.ToString(_MemberShopId) + "  ");
			stringBuilder.AppendLine(" group by s.sale_id, sale_date, NT_amount,pos_code,member_id,memberShopID,s.shop_id order by s.sale_date desc");
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			dataTable.TableName = "Sales Master";
			if (dataTable.Rows.Count != 0)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" SELECT    convert(nvarchar(50), tblSales.sale_id) as invoice_no, tblSales.membershopid as shop_id, tblSales.member_id, CONVERT(datetime, CONVERT(varchar, LEFT(tblSales.sale_date, 11), 102), 102) as SaleDate ,  ");
				stringBuilder.AppendLine(" case when(tblDefLineItems.IsAssortmentEnabled = 0) then  tblDefProducts.Product_code else tblDefProducts.Product_code + '-'+ tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end as [Product Code], ");
				stringBuilder.AppendLine(" tblDefProducts.item_name [Product Name],  tblDefSizes.field_name [Size Name],  ");
				stringBuilder.AppendLine(" tblDefCombinitions.field_name AS [Color Name], tblSalesLineItems.Unit_price Price, tblSalesLineItems.qty Qty,  ");
				stringBuilder.AppendLine(" qty * Unit_Price  as [Gross Total], ((tblSalesLineItems.product_discount_amount * tblsaleslineitems.qty)+  (tblSalesLineItems.mem_discount_amount* tblsaleslineitems.qty/case when isnull(tblsaleslineitems.Pro_weight,0) > 0 then tblsaleslineitems.pro_weight else 1 end ) - tblSalesLineItems.product_adj_Discount + tblSalesLineItems.product_mkt_Discount) as Discount, (vatchargedPerunit * qty/case when isnull(tblsaleslineitems.Pro_weight,0) > 0 then tblsaleslineitems.pro_weight else 1 end ) as Tax , (qty * Unit_Price) - ((tblSalesLineItems.product_discount_amount * qty) +  (tblSalesLineItems.mem_discount_amount* qty/case when isnull(tblsaleslineitems.Pro_weight,0) > 0 then tblsaleslineitems.pro_weight else 1 end ) - tblSalesLineItems.product_adj_Discount + tblSalesLineItems.product_mkt_Discount) + (vatchargedPerunit * qty/case when isnull(tblsaleslineitems.Pro_weight,0) > 0 then tblsaleslineitems.pro_weight else 1 end ) as [Net Total] , 1 as Type ");
				stringBuilder.AppendLine(" FROM         tblSales INNER JOIN ");
				stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ");
				stringBuilder.AppendLine(" WHERE  tblsales.sale_id in(select top 10 sale_id from tblSales where  member_id = " + Conversions.ToString(_CustomerID) + " and memberShopID = " + Conversions.ToString(_MemberShopId) + " order by sale_date desc) ");
				stringBuilder.AppendLine(" and tblSales.member_id is not null  ");
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				dataTable2.TableName = "Sale Detail";
				DataSet dataSet = new DataSet();
				dataSet.Tables.Add(dataTable);
				dataSet.Tables.Add(dataTable2);
				DataColumn[] parentColumns = new DataColumn[3]
				{
					dataTable.Columns["invoice_no"],
					dataTable.Columns["memberShopID"],
					dataTable.Columns["member_id"]
				};
				DataColumn[] childColumns = new DataColumn[3]
				{
					dataTable2.Columns["invoice_no"],
					dataTable2.Columns["shop_id"],
					dataTable2.Columns["member_id"]
				};
				dataSet.Relations.Add("Sale Detail", parentColumns, childColumns, createConstraints: false);
				grdCustomerSales.DataSource = dataTable;
				grdCustomerSales.RetrieveStructure(retrieveChildTables: true);
				ApplyGridSettings(grdCustomerSales.Name);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			if (Operators.CompareString(checkBox.Name, chkProductDetail.Name, TextCompare: false) == 0)
			{
				if (grdPurchase.RecordCount == 0)
				{
					return;
				}
				grdPurchase.RootTable.Columns[1].Visible = chkProductDetail.Checked;
				if (chkProductDetail.Checked)
				{
					if (Convert.ToBoolean(grdPurchase.GetRow(0).Cells[10].Text))
					{
						grdPurchase.RootTable.Columns[2].Visible = true;
						grdPurchase.RootTable.Columns[3].Visible = true;
					}
					else
					{
						grdPurchase.RootTable.Columns[2].Visible = false;
						grdPurchase.RootTable.Columns[3].Visible = false;
					}
				}
				else
				{
					grdPurchase.RootTable.Columns[2].Visible = false;
					grdPurchase.RootTable.Columns[3].Visible = false;
				}
			}
			else if (Operators.CompareString(checkBox.Name, chkSalesProductDetail.Name, TextCompare: false) == 0)
			{
				if (grdSales.RecordCount == 0)
				{
					return;
				}
				grdSales.RootTable.Columns[1].Visible = chkSalesProductDetail.Checked;
				if (chkSalesProductDetail.Checked)
				{
					if (Convert.ToBoolean(grdSales.GetRow(0).Cells[10].Text))
					{
						grdSales.RootTable.Columns[2].Visible = true;
						grdSales.RootTable.Columns[3].Visible = true;
					}
					else
					{
						grdSales.RootTable.Columns[2].Visible = false;
						grdSales.RootTable.Columns[3].Visible = false;
					}
				}
				else
				{
					grdSales.RootTable.Columns[2].Visible = false;
					grdSales.RootTable.Columns[3].Visible = false;
				}
			}
			else
			{
				if (Operators.CompareString(checkBox.Name, chkReturnProduct.Name, TextCompare: false) != 0 || grdReturn.RecordCount == 0)
				{
					return;
				}
				grdReturn.RootTable.Columns[1].Visible = chkReturnProduct.Checked;
				if (chkReturnProduct.Checked)
				{
					if (Convert.ToBoolean(grdReturn.GetRow(0).Cells[9].Text))
					{
						grdReturn.RootTable.Columns[2].Visible = true;
						grdReturn.RootTable.Columns[3].Visible = true;
					}
					else
					{
						grdReturn.RootTable.Columns[2].Visible = false;
						grdReturn.RootTable.Columns[3].Visible = false;
					}
				}
				else
				{
					grdReturn.RootTable.Columns[2].Visible = false;
					grdReturn.RootTable.Columns[3].Visible = false;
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

	private void Button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void optAllPurchases_CheckedChanged(object sender, EventArgs e)
	{
		if (((RadioButton)sender).Checked)
		{
			GetAllRecords(grdPurchase.Name);
		}
	}

	private void optAllSales_CheckedChanged(object sender, EventArgs e)
	{
		if (((RadioButton)sender).Checked)
		{
			GetAllRecords(grdSales.Name);
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(txtProdBatchNo.Text, string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
			txtProdBatchNo.Focus();
		}
		else
		{
			GetAllRecords(grdSearch.Name);
		}
	}

	private void btnOsk_Click(object sender, EventArgs e)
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
			txtProdBatchNo.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void tabProductHistory_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (Operators.CompareString(tabProductHistory.SelectedTab.Name, tabCustomerSales.Name, TextCompare: false) == 0 && ((_CustomerID == 0) | (_MemberShopId == 0)))
		{
			e.Cancel = true;
		}
	}

	private void optAllReturns_CheckedChanged(object sender, EventArgs e)
	{
		if (((RadioButton)sender).Checked)
		{
			GetAllRecords(grdReturn.Name);
		}
	}
}
