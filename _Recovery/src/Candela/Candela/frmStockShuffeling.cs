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
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmStockShuffeling : Form, IGeneral
{
	private enum enumTabPage
	{
		pgTbProductSearch,
		pgTbShowRroduct,
		pgTbProductProcessing
	}

	private enum EnumGridProductStockDetail
	{
		ShopId,
		ShopGroupId,
		ShopCode,
		ShopName,
		Colors,
		Count
	}

	private enum EnumProductActions
	{
		Null,
		Dispatch,
		Receive
	}

	private enum EnumProductActionStatus
	{
		Awaited,
		InProgress,
		OK
	}

	private enum EnumShopWeigtage
	{
		ShopId,
		ShopCode,
		ShopName,
		Weightage,
		Percentage
	}

	private enum EnumDataProcessGrid
	{
		SKUId,
		SKUCode,
		ProductId,
		ProductCode,
		ProductName,
		DispatchQty,
		ReceiveQty,
		RecieveShopCount,
		ColCount
	}

	private enum EnumResultantDispRecShops
	{
		DispShopId,
		DispShopCode,
		RecShopId,
		RecShopCode,
		DispReceiptShopPair
	}

	private enum EnumProcessedProducts
	{
		ProdId,
		ProdCode,
		Quantity
	}

	private enum EnumSTRProducts
	{
		DispShopId,
		DispShopCode,
		DispShopName,
		ReceiveShopId,
		ReceiveShopCode,
		ReceiveShopName,
		ProdId,
		ProductCode,
		ProductName,
		ProductItemId,
		SizeId,
		SizeCode,
		SizeName,
		ColorId,
		ColorCode,
		ColorName,
		DispShopQty,
		ReceiveShopCurrentQty,
		ReceiveShopTargetQty,
		ReceiveShopNetQty,
		DispShopRemainingQty
	}

	private enum EnumSTRSelection
	{
		UnProcessed,
		Processed
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabStockShuffeling")]
	private TabControl _TabStockShuffeling;

	[AccessedThroughProperty("TabPgSearchProduct")]
	private TabPage _TabPgSearchProduct;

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

	[AccessedThroughProperty("TabPgShowProduct")]
	private TabPage _TabPgShowProduct;

	[AccessedThroughProperty("HelpProvider1")]
	private HelpProvider _HelpProvider1;

	[AccessedThroughProperty("btnProduct")]
	private Button _btnProduct;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("grpAlgorithmDate")]
	private GroupBox _grpAlgorithmDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cboAlgorithm")]
	private ComboBox _cboAlgorithm;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("pnlProduct")]
	private Panel _pnlProduct;

	[AccessedThroughProperty("lblAddProduct")]
	private Label _lblAddProduct;

	[AccessedThroughProperty("pnlGridView")]
	private Panel _pnlGridView;

	[AccessedThroughProperty("lstRankedProducts")]
	private uiListControl _lstRankedProducts;

	[AccessedThroughProperty("btnProcess")]
	private Button _btnProcess;

	[AccessedThroughProperty("txtProductCount")]
	private TextBox _txtProductCount;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdProductStockDtl")]
	private GridEX _grdProductStockDtl;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("btnRemoveProduct")]
	private Button _btnRemoveProduct;

	[AccessedThroughProperty("btnShowProductStock")]
	private Button _btnShowProductStock;

	[AccessedThroughProperty("lblSelectedProdName")]
	private Label _lblSelectedProdName;

	[AccessedThroughProperty("btnSetReceiveShops")]
	private Button _btnSetReceiveShops;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("lblSelectedProductName")]
	private Label _lblSelectedProductName;

	[AccessedThroughProperty("btnSetReceivingShops")]
	private Button _btnSetReceivingShops;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("dtpSelectedSaleTo")]
	private DateTimePicker _dtpSelectedSaleTo;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("dtpSelectedSaleFrom")]
	private DateTimePicker _dtpSelectedSaleFrom;

	[AccessedThroughProperty("txtTotalReceiveShops")]
	private TextBox _txtTotalReceiveShops;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("dtpSelectedSaleDateTo")]
	private DateTimePicker _dtpSelectedSaleDateTo;

	[AccessedThroughProperty("dtpSelectedSaleDateFrom")]
	private DateTimePicker _dtpSelectedSaleDateFrom;

	[AccessedThroughProperty("TabPgProcessProduct")]
	private TabPage _TabPgProcessProduct;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("grdProcessProduct")]
	private GridEX _grdProcessProduct;

	[AccessedThroughProperty("UilstProcessedProducts")]
	private uiListControl _UilstProcessedProducts;

	[AccessedThroughProperty("grdShopsWeightage")]
	private GridEX _grdShopsWeightage;

	[AccessedThroughProperty("grdBarDataProcess")]
	private uiCtrlGridBar _grdBarDataProcess;

	[AccessedThroughProperty("grpFinalProcessingDetail")]
	private GroupBox _grpFinalProcessingDetail;

	[AccessedThroughProperty("grpShopsWieghtage")]
	private GroupBox _grpShopsWieghtage;

	[AccessedThroughProperty("btnApplyShopweightage")]
	private Button _btnApplyShopweightage;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GrdUnProcessedProducts")]
	private GridEX _GrdUnProcessedProducts;

	[AccessedThroughProperty("grdUnProcessedSTRShops")]
	private GridEX _grdUnProcessedSTRShops;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cboShopPriority")]
	private ComboBox _cboShopPriority;

	[AccessedThroughProperty("btnFillReceiveShops")]
	private Button _btnFillReceiveShops;

	[AccessedThroughProperty("lblSelectedProductName2")]
	private Label _lblSelectedProductName2;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("chkShowTargetReceiveQtyCols")]
	private CheckBox _chkShowTargetReceiveQtyCols;

	[AccessedThroughProperty("chkDispatchQty")]
	private CheckBox _chkDispatchQty;

	[AccessedThroughProperty("btnGenerateSTR")]
	private Button _btnGenerateSTR;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("cboColorSelected")]
	private ComboBox _cboColorSelected;

	[AccessedThroughProperty("btnColors")]
	private Button _btnColors;

	[AccessedThroughProperty("grdProcessedSTRShops")]
	private GridEX _grdProcessedSTRShops;

	[AccessedThroughProperty("ddlLineItem")]
	private ComboBox _ddlLineItem;

	[AccessedThroughProperty("txtNewProduct")]
	private uiCtrlProductCode _txtNewProduct;

	private string strSQL;

	private DataTable DTActionsOnProducts;

	private DataTable DTActionStatus;

	private string strExpression;

	private string strOrder;

	private int intCounter;

	private string strPrevShop;

	private DataTable DTSKUProcessing;

	private DataTable DTProductData;

	private DataTable DTProcessProductColors;

	private DataTable DTProcessingOnProductData;

	private DataTable DTShopsWithNullSatus;

	private DataTable DtSTRData;

	private DataTable DtResultantDispatchRecShops;

	private DataTable DtProcessedDispatchRecShops;

	private DataTable DtDispacthShopWithStock;

	private bool blnSelectedColorApplied;

	private bool blnInitialStep;

	private bool blnProductWiseStockShuff;

	private Color gobjReceiveShopBKColor;

	private Color gobjReceiveShopTargetBKColor;

	private Color gobjDispatchShopBKColor;

	private string strColorSelected;

	private string PvtStrDispReceiveShopToBeRemove;

	internal virtual TabControl TabStockShuffeling
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabStockShuffeling;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabStockShuffeling_SelectedIndexChanged;
			if (_TabStockShuffeling != null)
			{
				_TabStockShuffeling.SelectedIndexChanged -= value2;
			}
			_TabStockShuffeling = value;
			if (_TabStockShuffeling != null)
			{
				_TabStockShuffeling.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgSearchProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSearchProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSearchProduct = value;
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
			EventHandler value2 = btnExit_Click;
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
			EventHandler value2 = btnExit_Click;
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

	internal virtual TabPage TabPgShowProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShowProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShowProduct = value;
		}
	}

	internal virtual HelpProvider HelpProvider1
	{
		[DebuggerNonUserCode]
		get
		{
			return _HelpProvider1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HelpProvider1 = value;
		}
	}

	internal virtual Button btnProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProduct_Click;
			if (_btnProduct != null)
			{
				_btnProduct.Click -= value2;
			}
			_btnProduct = value;
			if (_btnProduct != null)
			{
				_btnProduct.Click += value2;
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

	internal virtual GroupBox grpShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopInfo = value;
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
			_lstShopInfo = value;
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelection = value;
		}
	}

	internal virtual GroupBox grpAlgorithmDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAlgorithmDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAlgorithmDate = value;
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

	internal virtual ComboBox cboAlgorithm
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboAlgorithm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboAlgorithm = value;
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

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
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

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
		}
	}

	internal virtual Panel pnlProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlProduct = value;
		}
	}

	internal virtual Label lblAddProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAddProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAddProduct = value;
		}
	}

	internal virtual Panel pnlGridView
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlGridView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlGridView = value;
		}
	}

	internal virtual uiListControl lstRankedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstRankedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstRankedProducts = value;
		}
	}

	internal virtual Button btnProcess
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProcess_Click;
			if (_btnProcess != null)
			{
				_btnProcess.Click -= value2;
			}
			_btnProcess = value;
			if (_btnProcess != null)
			{
				_btnProcess.Click += value2;
			}
		}
	}

	internal virtual TextBox txtProductCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtProductCount_KeyPress;
			if (_txtProductCount != null)
			{
				_txtProductCount.KeyPress -= value2;
			}
			_txtProductCount = value;
			if (_txtProductCount != null)
			{
				_txtProductCount.KeyPress += value2;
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

	internal virtual GridEX grdProductStockDtl
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductStockDtl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdProductStockDtl_CellValueChanged;
			if (_grdProductStockDtl != null)
			{
				_grdProductStockDtl.CellValueChanged -= value2;
			}
			_grdProductStockDtl = value;
			if (_grdProductStockDtl != null)
			{
				_grdProductStockDtl.CellValueChanged += value2;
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

	internal virtual Button btnRemoveProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRemoveProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRemoveProduct_Click;
			if (_btnRemoveProduct != null)
			{
				_btnRemoveProduct.Click -= value2;
			}
			_btnRemoveProduct = value;
			if (_btnRemoveProduct != null)
			{
				_btnRemoveProduct.Click += value2;
			}
		}
	}

	internal virtual Button btnShowProductStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowProductStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowProductStock_Click;
			if (_btnShowProductStock != null)
			{
				_btnShowProductStock.Click -= value2;
			}
			_btnShowProductStock = value;
			if (_btnShowProductStock != null)
			{
				_btnShowProductStock.Click += value2;
			}
		}
	}

	internal virtual Label lblSelectedProdName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectedProdName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectedProdName = value;
		}
	}

	internal virtual Button btnSetReceiveShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSetReceiveShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnSetReceiveShops = value;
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

	internal virtual Label lblSelectedProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectedProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectedProductName = value;
		}
	}

	internal virtual Button btnSetReceivingShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSetReceivingShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click_1;
			if (_btnSetReceivingShops != null)
			{
				_btnSetReceivingShops.Click -= value2;
			}
			_btnSetReceivingShops = value;
			if (_btnSetReceivingShops != null)
			{
				_btnSetReceivingShops.Click += value2;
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

	internal virtual DateTimePicker dtpSelectedSaleTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSelectedSaleTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSelectedSaleTo = value;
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

	internal virtual DateTimePicker dtpSelectedSaleFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSelectedSaleFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSelectedSaleFrom = value;
		}
	}

	internal virtual TextBox txtTotalReceiveShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalReceiveShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtTotalReceiveShops_KeyPress;
			if (_txtTotalReceiveShops != null)
			{
				_txtTotalReceiveShops.KeyPress -= value2;
			}
			_txtTotalReceiveShops = value;
			if (_txtTotalReceiveShops != null)
			{
				_txtTotalReceiveShops.KeyPress += value2;
			}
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

	internal virtual DateTimePicker dtpSelectedSaleDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSelectedSaleDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSelectedSaleDateTo = value;
		}
	}

	internal virtual DateTimePicker dtpSelectedSaleDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSelectedSaleDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSelectedSaleDateFrom = value;
		}
	}

	internal virtual TabPage TabPgProcessProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgProcessProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgProcessProduct = value;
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

	internal virtual GridEX grdProcessProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProcessProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = grdProcessProduct_UpdatingRecord;
			if (_grdProcessProduct != null)
			{
				_grdProcessProduct.UpdatingRecord -= value2;
			}
			_grdProcessProduct = value;
			if (_grdProcessProduct != null)
			{
				_grdProcessProduct.UpdatingRecord += value2;
			}
		}
	}

	internal virtual uiListControl UilstProcessedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _UilstProcessedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UilstProcessedProducts = value;
		}
	}

	internal virtual GridEX grdShopsWeightage
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShopsWeightage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdShopsWeightage = value;
		}
	}

	internal virtual uiCtrlGridBar grdBarDataProcess
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdBarDataProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdBarDataProcess = value;
		}
	}

	internal virtual GroupBox grpFinalProcessingDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFinalProcessingDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpFinalProcessingDetail = value;
		}
	}

	internal virtual GroupBox grpShopsWieghtage
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopsWieghtage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopsWieghtage = value;
		}
	}

	internal virtual Button btnApplyShopweightage
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApplyShopweightage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnApplyShopweightage != null)
			{
				_btnApplyShopweightage.Click -= value2;
			}
			_btnApplyShopweightage = value;
			if (_btnApplyShopweightage != null)
			{
				_btnApplyShopweightage.Click += value2;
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

	internal virtual GridEX GrdUnProcessedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdUnProcessedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdUnProcessedProducts = value;
		}
	}

	internal virtual GridEX grdUnProcessedSTRShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdUnProcessedSTRShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdUnProcessedSTRShops_SelectionChanged;
			EventHandler value3 = grdUnProcessedSTRShops_DoubleClick;
			if (_grdUnProcessedSTRShops != null)
			{
				_grdUnProcessedSTRShops.SelectionChanged -= value2;
				_grdUnProcessedSTRShops.DoubleClick -= value3;
			}
			_grdUnProcessedSTRShops = value;
			if (_grdUnProcessedSTRShops != null)
			{
				_grdUnProcessedSTRShops.SelectionChanged += value2;
				_grdUnProcessedSTRShops.DoubleClick += value3;
			}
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

	internal virtual ComboBox cboShopPriority
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShopPriority;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboShopPriority = value;
		}
	}

	internal virtual Button btnFillReceiveShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFillReceiveShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnFillReceiveShops != null)
			{
				_btnFillReceiveShops.Click -= value2;
			}
			_btnFillReceiveShops = value;
			if (_btnFillReceiveShops != null)
			{
				_btnFillReceiveShops.Click += value2;
			}
		}
	}

	internal virtual Label lblSelectedProductName2
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectedProductName2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectedProductName2 = value;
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

	internal virtual CheckBox chkShowTargetReceiveQtyCols
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowTargetReceiveQtyCols;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowTargetReceiveQtyCols_CheckedChanged;
			if (_chkShowTargetReceiveQtyCols != null)
			{
				_chkShowTargetReceiveQtyCols.CheckedChanged -= value2;
			}
			_chkShowTargetReceiveQtyCols = value;
			if (_chkShowTargetReceiveQtyCols != null)
			{
				_chkShowTargetReceiveQtyCols.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkDispatchQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDispatchQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDispatchQty_CheckedChanged;
			if (_chkDispatchQty != null)
			{
				_chkDispatchQty.CheckedChanged -= value2;
			}
			_chkDispatchQty = value;
			if (_chkDispatchQty != null)
			{
				_chkDispatchQty.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnGenerateSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateSTR_Click;
			if (_btnGenerateSTR != null)
			{
				_btnGenerateSTR.Click -= value2;
			}
			_btnGenerateSTR = value;
			if (_btnGenerateSTR != null)
			{
				_btnGenerateSTR.Click += value2;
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

	internal virtual ComboBox cboColorSelected
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboColorSelected;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboColorSelected = value;
		}
	}

	internal virtual Button btnColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnColors_Click;
			if (_btnColors != null)
			{
				_btnColors.Click -= value2;
			}
			_btnColors = value;
			if (_btnColors != null)
			{
				_btnColors.Click += value2;
			}
		}
	}

	internal virtual GridEX grdProcessedSTRShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProcessedSTRShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdProcessedSTRShops_SelectionChanged;
			EventHandler value3 = grdProcessedSTRShops_DoubleClick;
			if (_grdProcessedSTRShops != null)
			{
				_grdProcessedSTRShops.SelectionChanged -= value2;
				_grdProcessedSTRShops.DoubleClick -= value3;
			}
			_grdProcessedSTRShops = value;
			if (_grdProcessedSTRShops != null)
			{
				_grdProcessedSTRShops.SelectionChanged += value2;
				_grdProcessedSTRShops.DoubleClick += value3;
			}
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

	internal virtual uiCtrlProductCode txtNewProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNewProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtNewProduct_GetProduct_1;
			if (_txtNewProduct != null)
			{
				_txtNewProduct.GetProduct -= obj;
			}
			_txtNewProduct = value;
			if (_txtNewProduct != null)
			{
				_txtNewProduct.GetProduct += obj;
			}
		}
	}

	public frmStockShuffeling()
	{
		base.FormClosing += frmStockShuffeling_FormClosing;
		base.KeyDown += frmStockShuffeling_KeyDown;
		base.Load += frmStockShuffeling_Load;
		__ENCAddToList(this);
		strSQL = string.Empty;
		strPrevShop = string.Empty;
		blnSelectedColorApplied = false;
		blnInitialStep = true;
		blnProductWiseStockShuff = false;
		gobjReceiveShopBKColor = Color.FromArgb(173, 216, 230);
		gobjReceiveShopTargetBKColor = Color.FromArgb(255, 255, 224);
		gobjDispatchShopBKColor = Color.FromArgb(250, 128, 114);
		PvtStrDispReceiveShopToBeRemove = string.Empty;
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
		this.TabStockShuffeling = new System.Windows.Forms.TabControl();
		this.TabPgSearchProduct = new System.Windows.Forms.TabPage();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ddlLineItem = new System.Windows.Forms.ComboBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.btnProduct = new System.Windows.Forms.Button();
		this.grpAlgorithmDate = new System.Windows.Forms.GroupBox();
		this.txtProductCount = new System.Windows.Forms.TextBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cboAlgorithm = new System.Windows.Forms.ComboBox();
		this.TabPgShowProduct = new System.Windows.Forms.TabPage();
		this.pnlGridView = new System.Windows.Forms.Panel();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.btnColors = new System.Windows.Forms.Button();
		this.Label9 = new System.Windows.Forms.Label();
		this.lblSelectedProductName = new System.Windows.Forms.Label();
		this.btnSetReceivingShops = new System.Windows.Forms.Button();
		this.cboColorSelected = new System.Windows.Forms.ComboBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.dtpSelectedSaleTo = new System.Windows.Forms.DateTimePicker();
		this.Label7 = new System.Windows.Forms.Label();
		this.dtpSelectedSaleFrom = new System.Windows.Forms.DateTimePicker();
		this.txtTotalReceiveShops = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdProductStockDtl = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.btnProcess = new System.Windows.Forms.Button();
		this.pnlProduct = new System.Windows.Forms.Panel();
		this.txtNewProduct = new Candela.uiCtrlProductCode();
		this.btnShowProductStock = new System.Windows.Forms.Button();
		this.btnRemoveProduct = new System.Windows.Forms.Button();
		this.lstRankedProducts = new Candela.uiListControl();
		this.lblAddProduct = new System.Windows.Forms.Label();
		this.TabPgProcessProduct = new System.Windows.Forms.TabPage();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.grdProcessedSTRShops = new Janus.Windows.GridEX.GridEX();
		this.UilstProcessedProducts = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnGenerateSTR = new System.Windows.Forms.Button();
		this.GrdUnProcessedProducts = new Janus.Windows.GridEX.GridEX();
		this.grdUnProcessedSTRShops = new Janus.Windows.GridEX.GridEX();
		this.grpShopsWieghtage = new System.Windows.Forms.GroupBox();
		this.grdShopsWeightage = new Janus.Windows.GridEX.GridEX();
		this.cboShopPriority = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.grpFinalProcessingDetail = new System.Windows.Forms.GroupBox();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.chkDispatchQty = new System.Windows.Forms.CheckBox();
		this.chkShowTargetReceiveQtyCols = new System.Windows.Forms.CheckBox();
		this.lblSelectedProductName2 = new System.Windows.Forms.Label();
		this.btnFillReceiveShops = new System.Windows.Forms.Button();
		this.btnApplyShopweightage = new System.Windows.Forms.Button();
		this.grdProcessProduct = new Janus.Windows.GridEX.GridEX();
		this.grdBarDataProcess = new Candela.uiCtrlGridBar();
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
		this.HelpProvider1 = new System.Windows.Forms.HelpProvider();
		this.lblSelectedProdName = new System.Windows.Forms.Label();
		this.btnSetReceiveShops = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.dtpSelectedSaleDateTo = new System.Windows.Forms.DateTimePicker();
		this.Label6 = new System.Windows.Forms.Label();
		this.dtpSelectedSaleDateFrom = new System.Windows.Forms.DateTimePicker();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TabStockShuffeling.SuspendLayout();
		this.TabPgSearchProduct.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpAlgorithmDate.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgShowProduct.SuspendLayout();
		this.pnlGridView.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductStockDtl).BeginInit();
		this.pnlProduct.SuspendLayout();
		this.TabPgProcessProduct.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProcessedSTRShops).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdUnProcessedProducts).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdUnProcessedSTRShops).BeginInit();
		this.grpShopsWieghtage.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShopsWeightage).BeginInit();
		this.grpFinalProcessingDetail.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProcessProduct).BeginInit();
		this.Panel1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.SuspendLayout();
		this.TabStockShuffeling.Controls.Add(this.TabPgSearchProduct);
		this.TabStockShuffeling.Controls.Add(this.TabPgShowProduct);
		this.TabStockShuffeling.Controls.Add(this.TabPgProcessProduct);
		System.Windows.Forms.TabControl tabStockShuffeling = this.TabStockShuffeling;
		System.Drawing.Point location = new System.Drawing.Point(1, 1);
		tabStockShuffeling.Location = location;
		System.Windows.Forms.TabControl tabStockShuffeling2 = this.TabStockShuffeling;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabStockShuffeling2.Margin = margin;
		this.TabStockShuffeling.Name = "TabStockShuffeling";
		System.Windows.Forms.TabControl tabStockShuffeling3 = this.TabStockShuffeling;
		location = new System.Drawing.Point(0, 0);
		tabStockShuffeling3.Padding = location;
		this.TabStockShuffeling.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabStockShuffeling4 = this.TabStockShuffeling;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		tabStockShuffeling4.Size = size;
		this.TabStockShuffeling.TabIndex = 7;
		this.TabPgSearchProduct.Controls.Add(this.grpShopInfo);
		this.TabPgSearchProduct.Controls.Add(this.GroupBox1);
		this.TabPgSearchProduct.Controls.Add(this.btnProduct);
		this.TabPgSearchProduct.Controls.Add(this.grpAlgorithmDate);
		System.Windows.Forms.TabPage tabPgSearchProduct = this.TabPgSearchProduct;
		location = new System.Drawing.Point(4, 22);
		tabPgSearchProduct.Location = location;
		System.Windows.Forms.TabPage tabPgSearchProduct2 = this.TabPgSearchProduct;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSearchProduct2.Margin = margin;
		this.TabPgSearchProduct.Name = "TabPgSearchProduct";
		System.Windows.Forms.TabPage tabPgSearchProduct3 = this.TabPgSearchProduct;
		size = new System.Drawing.Size(1020, 535);
		tabPgSearchProduct3.Size = size;
		this.TabPgSearchProduct.TabIndex = 0;
		this.TabPgSearchProduct.Text = "Search Product";
		this.TabPgSearchProduct.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(779, 80);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(234, 406);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 17;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(224, 388);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox1.Controls.Add(this.ddlLineItem);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(1, 80);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(777, 445);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 16;
		this.GroupBox1.TabStop = false;
		this.ddlLineItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlLineItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlLineItem;
		location = new System.Drawing.Point(559, 19);
		comboBox.Location = location;
		this.ddlLineItem.Name = "ddlLineItem";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlLineItem;
		size = new System.Drawing.Size(133, 21);
		comboBox2.Size = size;
		this.ddlLineItem.TabIndex = 9;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(5, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(755, 415);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		System.Windows.Forms.Button button = this.btnProduct;
		location = new System.Drawing.Point(780, 491);
		button.Location = location;
		this.btnProduct.Name = "btnProduct";
		System.Windows.Forms.Button button2 = this.btnProduct;
		size = new System.Drawing.Size(233, 37);
		button2.Size = size;
		this.btnProduct.TabIndex = 15;
		this.btnProduct.Text = "Find Products";
		this.btnProduct.UseVisualStyleBackColor = true;
		this.grpAlgorithmDate.BackColor = System.Drawing.SystemColors.Control;
		this.grpAlgorithmDate.Controls.Add(this.txtProductCount);
		this.grpAlgorithmDate.Controls.Add(this.GroupBox4);
		this.grpAlgorithmDate.Controls.Add(this.Label1);
		this.grpAlgorithmDate.Controls.Add(this.GroupBox3);
		System.Windows.Forms.GroupBox groupBox5 = this.grpAlgorithmDate;
		location = new System.Drawing.Point(0, 3);
		groupBox5.Location = location;
		this.grpAlgorithmDate.Name = "grpAlgorithmDate";
		System.Windows.Forms.GroupBox groupBox6 = this.grpAlgorithmDate;
		size = new System.Drawing.Size(1013, 76);
		groupBox6.Size = size;
		this.grpAlgorithmDate.TabIndex = 26;
		this.grpAlgorithmDate.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtProductCount;
		location = new System.Drawing.Point(659, 35);
		textBox.Location = location;
		this.txtProductCount.Name = "txtProductCount";
		System.Windows.Forms.TextBox textBox2 = this.txtProductCount;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtProductCount.TabIndex = 30;
		this.txtProductCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(780, 16);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(229, 51);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 29;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Sale Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(122, 19);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(95, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(108, 19);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(10, 19);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(95, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(577, 39);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(75, 13);
		label4.Size = size;
		this.Label1.TabIndex = 27;
		this.Label1.Text = "Product Count";
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.cboAlgorithm);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(7, 16);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(547, 54);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 26;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Algorithm Selection";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(16, 22);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(83, 13);
		label6.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Select Algorithm";
		this.cboAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboAlgorithm.FormattingEnabled = true;
		this.cboAlgorithm.Items.AddRange(new object[2] { "---Select Algorithm---", "1) Find Products which are spread on max shops with minimum available sizes" });
		System.Windows.Forms.ComboBox comboBox3 = this.cboAlgorithm;
		location = new System.Drawing.Point(108, 19);
		comboBox3.Location = location;
		this.cboAlgorithm.Name = "cboAlgorithm";
		System.Windows.Forms.ComboBox comboBox4 = this.cboAlgorithm;
		size = new System.Drawing.Size(433, 21);
		comboBox4.Size = size;
		this.cboAlgorithm.TabIndex = 2;
		this.TabPgShowProduct.Controls.Add(this.pnlGridView);
		this.TabPgShowProduct.Controls.Add(this.pnlProduct);
		System.Windows.Forms.TabPage tabPgShowProduct = this.TabPgShowProduct;
		location = new System.Drawing.Point(4, 22);
		tabPgShowProduct.Location = location;
		this.TabPgShowProduct.Name = "TabPgShowProduct";
		System.Windows.Forms.TabPage tabPgShowProduct2 = this.TabPgShowProduct;
		margin = new System.Windows.Forms.Padding(3);
		tabPgShowProduct2.Padding = margin;
		System.Windows.Forms.TabPage tabPgShowProduct3 = this.TabPgShowProduct;
		size = new System.Drawing.Size(1020, 535);
		tabPgShowProduct3.Size = size;
		this.TabPgShowProduct.TabIndex = 1;
		this.TabPgShowProduct.Text = "Show Product";
		this.TabPgShowProduct.UseVisualStyleBackColor = true;
		this.pnlGridView.BackColor = System.Drawing.Color.Transparent;
		this.pnlGridView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlGridView.Controls.Add(this.GroupBox5);
		this.pnlGridView.Controls.Add(this.GroupBox7);
		this.pnlGridView.Controls.Add(this.btnProcess);
		System.Windows.Forms.Panel panel = this.pnlGridView;
		location = new System.Drawing.Point(208, 0);
		panel.Location = location;
		this.pnlGridView.Name = "pnlGridView";
		System.Windows.Forms.Panel panel2 = this.pnlGridView;
		size = new System.Drawing.Size(808, 531);
		panel2.Size = size;
		this.pnlGridView.TabIndex = 1;
		this.GroupBox5.Controls.Add(this.btnColors);
		this.GroupBox5.Controls.Add(this.Label9);
		this.GroupBox5.Controls.Add(this.lblSelectedProductName);
		this.GroupBox5.Controls.Add(this.btnSetReceivingShops);
		this.GroupBox5.Controls.Add(this.cboColorSelected);
		this.GroupBox5.Controls.Add(this.GroupBox8);
		this.GroupBox5.Controls.Add(this.txtTotalReceiveShops);
		this.GroupBox5.Controls.Add(this.Label8);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(3, 1);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(800, 77);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 25;
		this.GroupBox5.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnColors;
		location = new System.Drawing.Point(687, 12);
		button3.Location = location;
		this.btnColors.Name = "btnColors";
		System.Windows.Forms.Button button4 = this.btnColors;
		size = new System.Drawing.Size(106, 27);
		button4.Size = size;
		this.btnColors.TabIndex = 38;
		this.btnColors.Text = "Filter by Color";
		this.btnColors.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label9;
		location = new System.Drawing.Point(518, 21);
		label7.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label8 = this.Label9;
		size = new System.Drawing.Size(31, 13);
		label8.Size = size;
		this.Label9.TabIndex = 37;
		this.Label9.Text = "Color";
		this.lblSelectedProductName.AutoSize = true;
		this.lblSelectedProductName.BackColor = System.Drawing.Color.Transparent;
		this.lblSelectedProductName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.lblSelectedProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblSelectedProductName;
		location = new System.Drawing.Point(6, 16);
		label9.Location = location;
		this.lblSelectedProductName.Name = "lblSelectedProductName";
		System.Windows.Forms.Label label10 = this.lblSelectedProductName;
		size = new System.Drawing.Size(104, 18);
		label10.Size = size;
		this.lblSelectedProductName.TabIndex = 35;
		this.lblSelectedProductName.Text = "ProductName";
		System.Windows.Forms.Button button5 = this.btnSetReceivingShops;
		location = new System.Drawing.Point(687, 44);
		button5.Location = location;
		this.btnSetReceivingShops.Name = "btnSetReceivingShops";
		System.Windows.Forms.Button button6 = this.btnSetReceivingShops;
		size = new System.Drawing.Size(107, 27);
		button6.Size = size;
		this.btnSetReceivingShops.TabIndex = 34;
		this.btnSetReceivingShops.Text = "Set Receive Shops";
		this.btnSetReceivingShops.UseVisualStyleBackColor = true;
		this.cboColorSelected.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboColorSelected.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboColorSelected;
		location = new System.Drawing.Point(567, 16);
		comboBox5.Location = location;
		this.cboColorSelected.Name = "cboColorSelected";
		System.Windows.Forms.ComboBox comboBox6 = this.cboColorSelected;
		size = new System.Drawing.Size(113, 21);
		comboBox6.Size = size;
		this.cboColorSelected.TabIndex = 36;
		this.GroupBox8.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox8.Controls.Add(this.dtpSelectedSaleTo);
		this.GroupBox8.Controls.Add(this.Label7);
		this.GroupBox8.Controls.Add(this.dtpSelectedSaleFrom);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox8;
		location = new System.Drawing.Point(290, 16);
		groupBox13.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox8;
		size = new System.Drawing.Size(226, 50);
		groupBox14.Size = size;
		this.GroupBox8.TabIndex = 33;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Selected Sale Date Range";
		this.dtpSelectedSaleTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpSelectedSaleTo;
		location = new System.Drawing.Point(125, 22);
		dateTimePicker5.Location = location;
		this.dtpSelectedSaleTo.Name = "dtpSelectedSaleTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpSelectedSaleTo;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker6.Size = size;
		this.dtpSelectedSaleTo.TabIndex = 2;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(109, 24);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(13, 13);
		label12.Size = size;
		this.Label7.TabIndex = 1;
		this.Label7.Text = "_";
		this.dtpSelectedSaleFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpSelectedSaleFrom;
		location = new System.Drawing.Point(5, 22);
		dateTimePicker7.Location = location;
		this.dtpSelectedSaleFrom.Name = "dtpSelectedSaleFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpSelectedSaleFrom;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker8.Size = size;
		this.dtpSelectedSaleFrom.TabIndex = 0;
		System.Windows.Forms.TextBox textBox3 = this.txtTotalReceiveShops;
		location = new System.Drawing.Point(629, 47);
		textBox3.Location = location;
		this.txtTotalReceiveShops.Name = "txtTotalReceiveShops";
		System.Windows.Forms.TextBox textBox4 = this.txtTotalReceiveShops;
		size = new System.Drawing.Size(53, 20);
		textBox4.Size = size;
		this.txtTotalReceiveShops.TabIndex = 32;
		this.txtTotalReceiveShops.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(518, 50);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(106, 13);
		label14.Size = size;
		this.Label8.TabIndex = 31;
		this.Label8.Text = "Receive Shop Count";
		this.GroupBox7.Controls.Add(this.grdProductStockDtl);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox7;
		location = new System.Drawing.Point(3, 82);
		groupBox15.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox7;
		size = new System.Drawing.Size(799, 398);
		groupBox16.Size = size;
		this.GroupBox7.TabIndex = 22;
		this.GroupBox7.TabStop = false;
		this.grdProductStockDtl.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProductStockDtl.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductStockDtl.EmptyRows = true;
		this.grdProductStockDtl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProductStockDtl.GroupByBoxVisible = false;
		this.grdProductStockDtl.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdProductStockDtl;
		location = new System.Drawing.Point(4, 41);
		gridEX.Location = location;
		this.grdProductStockDtl.Name = "grdProductStockDtl";
		this.grdProductStockDtl.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProductStockDtl;
		size = new System.Drawing.Size(791, 351);
		gridEX2.Size = size;
		this.grdProductStockDtl.TabIndex = 0;
		this.grdProductStockDtl.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductStockDtl.Tag = "NotSearchScreen";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdProductStockDtl;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(791, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		System.Windows.Forms.Button button7 = this.btnProcess;
		location = new System.Drawing.Point(609, 487);
		button7.Location = location;
		this.btnProcess.Name = "btnProcess";
		System.Windows.Forms.Button button8 = this.btnProcess;
		size = new System.Drawing.Size(191, 38);
		button8.Size = size;
		this.btnProcess.TabIndex = 21;
		this.btnProcess.Text = "Process Products";
		this.btnProcess.UseVisualStyleBackColor = true;
		this.pnlProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlProduct.Controls.Add(this.txtNewProduct);
		this.pnlProduct.Controls.Add(this.btnShowProductStock);
		this.pnlProduct.Controls.Add(this.btnRemoveProduct);
		this.pnlProduct.Controls.Add(this.lstRankedProducts);
		this.pnlProduct.Controls.Add(this.lblAddProduct);
		System.Windows.Forms.Panel panel3 = this.pnlProduct;
		location = new System.Drawing.Point(0, 0);
		panel3.Location = location;
		this.pnlProduct.Name = "pnlProduct";
		System.Windows.Forms.Panel panel4 = this.pnlProduct;
		size = new System.Drawing.Size(205, 530);
		panel4.Size = size;
		this.pnlProduct.TabIndex = 0;
		this.txtNewProduct.AllowHold = false;
		this.txtNewProduct.AllowiWeightBarCodeScanning = false;
		this.txtNewProduct.ApplyLineItemFilter = false;
		this.txtNewProduct.BarcodeType = "";
		this.txtNewProduct.batchNo = "";
		this.txtNewProduct.ClearAfterSelection = true;
		this.txtNewProduct.CombinitionCode = "";
		this.txtNewProduct.CombinitionID = 0;
		this.txtNewProduct.CombinitionName = "";
		this.txtNewProduct.CompleteLengthWhenEmpty = false;
		this.txtNewProduct.ConFactor = 1.0;
		this.txtNewProduct.CostPrice = 0.0;
		this.txtNewProduct.CustomerBarCodeEnabled = false;
		this.txtNewProduct.EditMask = "";
		this.txtNewProduct.EnableMissedSale = false;
		this.txtNewProduct.EnableProductCodeSecurity = false;
		this.txtNewProduct.FilterByLineItemCombo = this.ddlLineItem;
		this.txtNewProduct.IsLoyaltyClubItem = false;
		this.txtNewProduct.IsNestedBarcode = false;
		this.txtNewProduct.IsNewRecord = false;
		this.txtNewProduct.IsOneLoadLineItem = false;
		this.txtNewProduct.IsWeightedBarcode = false;
		this.txtNewProduct.KeepFocus = true;
		this.txtNewProduct.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtNewProduct.LastSelectedLineItem = null;
		this.txtNewProduct.LineItemID = 0;
		this.txtNewProduct.LineItemName = "";
		Candela.uiCtrlProductCode obj5 = this.txtNewProduct;
		location = new System.Drawing.Point(75, 13);
		obj5.Location = location;
		this.txtNewProduct.Name = "txtNewProduct";
		this.txtNewProduct.NestedBarcodeID = 0L;
		this.txtNewProduct.NestedBarcodePackQty = 0.0;
		this.txtNewProduct.NewMode = false;
		this.txtNewProduct.Price = 0.0;
		this.txtNewProduct.ProdControl = null;
		this.txtNewProduct.ProductCode = "";
		this.txtNewProduct.ProductCombinitionID = 0;
		this.txtNewProduct.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtNewProduct.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtNewProduct.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtNewProduct.ProductID = 0;
		this.txtNewProduct.ProductItemID = 0;
		this.txtNewProduct.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtNewProduct.Remarks = "";
		this.txtNewProduct.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtNewProduct.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj6 = this.txtNewProduct;
		size = new System.Drawing.Size(120, 20);
		obj6.Size = size;
		this.txtNewProduct.SizeCode = "";
		this.txtNewProduct.SizeID = 0;
		this.txtNewProduct.SizeName = "";
		this.txtNewProduct.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtNewProduct.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtNewProduct.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtNewProduct.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtNewProduct.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtNewProduct.Stock = 0.0;
		this.txtNewProduct.SupplierID = "";
		this.txtNewProduct.TabIndex = 39;
		this.txtNewProduct.Tag = "";
		this.txtNewProduct.UsingForSessions = false;
		this.txtNewProduct.VAT = 0.0;
		this.txtNewProduct.VatType = "";
		this.txtNewProduct.VatValue = 0.0;
		this.txtNewProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Button button9 = this.btnShowProductStock;
		location = new System.Drawing.Point(7, 491);
		button9.Location = location;
		this.btnShowProductStock.Name = "btnShowProductStock";
		System.Windows.Forms.Button button10 = this.btnShowProductStock;
		size = new System.Drawing.Size(184, 30);
		button10.Size = size;
		this.btnShowProductStock.TabIndex = 23;
		this.btnShowProductStock.Text = "Show Stock";
		this.btnShowProductStock.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnRemoveProduct;
		location = new System.Drawing.Point(74, 41);
		button11.Location = location;
		this.btnRemoveProduct.Name = "btnRemoveProduct";
		System.Windows.Forms.Button button12 = this.btnRemoveProduct;
		size = new System.Drawing.Size(117, 25);
		button12.Size = size;
		this.btnRemoveProduct.TabIndex = 22;
		this.btnRemoveProduct.Text = "Remove Product";
		this.btnRemoveProduct.UseVisualStyleBackColor = true;
		this.lstRankedProducts.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstRankedProducts.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstRankedProducts.BackColor = System.Drawing.Color.Transparent;
		this.lstRankedProducts.disableWhenChecked = false;
		this.lstRankedProducts.HeadingLabelName = null;
		this.lstRankedProducts.HeadingText = "Product Info";
		Candela.uiListControl obj7 = this.lstRankedProducts;
		location = new System.Drawing.Point(6, 70);
		obj7.Location = location;
		this.lstRankedProducts.Name = "lstRankedProducts";
		this.lstRankedProducts.OnlyActiveShops = false;
		this.lstRankedProducts.ShopOwnerID = null;
		this.lstRankedProducts.ShowAddNewButton = false;
		this.lstRankedProducts.ShowFilterButton = true;
		this.lstRankedProducts.ShowInverse = false;
		this.lstRankedProducts.ShowMagnifierButton = false;
		this.lstRankedProducts.ShowNoCheck = false;
		this.lstRankedProducts.ShowResetAllButton = false;
		this.lstRankedProducts.ShowSelectall = false;
		Candela.uiListControl obj8 = this.lstRankedProducts;
		size = new System.Drawing.Size(210, 413);
		obj8.Size = size;
		this.lstRankedProducts.TabIndex = 15;
		this.lstRankedProducts.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lblAddProduct.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblAddProduct;
		location = new System.Drawing.Point(4, 14);
		label15.Location = location;
		this.lblAddProduct.Name = "lblAddProduct";
		System.Windows.Forms.Label label16 = this.lblAddProduct;
		size = new System.Drawing.Size(66, 13);
		label16.Size = size;
		this.lblAddProduct.TabIndex = 0;
		this.lblAddProduct.Text = "Add Product";
		this.TabPgProcessProduct.Controls.Add(this.Panel3);
		System.Windows.Forms.TabPage tabPgProcessProduct = this.TabPgProcessProduct;
		location = new System.Drawing.Point(4, 22);
		tabPgProcessProduct.Location = location;
		this.TabPgProcessProduct.Name = "TabPgProcessProduct";
		System.Windows.Forms.TabPage tabPgProcessProduct2 = this.TabPgProcessProduct;
		margin = new System.Windows.Forms.Padding(3);
		tabPgProcessProduct2.Padding = margin;
		System.Windows.Forms.TabPage tabPgProcessProduct3 = this.TabPgProcessProduct;
		size = new System.Drawing.Size(1020, 535);
		tabPgProcessProduct3.Size = size;
		this.TabPgProcessProduct.TabIndex = 2;
		this.TabPgProcessProduct.Text = "Processing";
		this.TabPgProcessProduct.UseVisualStyleBackColor = true;
		this.Panel3.BackColor = System.Drawing.Color.Transparent;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.GroupBox10);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(2, 2);
		panel5.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel6 = this.Panel3;
		size = new System.Drawing.Size(1015, 531);
		panel6.Size = size;
		this.Panel3.TabIndex = 2;
		this.GroupBox10.Controls.Add(this.GroupBox9);
		this.GroupBox10.Controls.Add(this.GroupBox2);
		this.GroupBox10.Controls.Add(this.grpShopsWieghtage);
		this.GroupBox10.Controls.Add(this.grpFinalProcessingDetail);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox10;
		location = new System.Drawing.Point(3, -1);
		groupBox17.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox10;
		size = new System.Drawing.Size(1007, 527);
		groupBox18.Size = size;
		this.GroupBox10.TabIndex = 22;
		this.GroupBox10.TabStop = false;
		this.GroupBox9.Controls.Add(this.grdProcessedSTRShops);
		this.GroupBox9.Controls.Add(this.UilstProcessedProducts);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox9;
		location = new System.Drawing.Point(513, 326);
		groupBox19.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox9;
		size = new System.Drawing.Size(490, 195);
		groupBox20.Size = size;
		this.GroupBox9.TabIndex = 12;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Processed STRs";
		this.grdProcessedSTRShops.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProcessedSTRShops.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProcessedSTRShops.EmptyRows = true;
		this.grdProcessedSTRShops.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProcessedSTRShops.GroupByBoxVisible = false;
		this.grdProcessedSTRShops.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdProcessedSTRShops;
		location = new System.Drawing.Point(6, 17);
		gridEX3.Location = location;
		this.grdProcessedSTRShops.Name = "grdProcessedSTRShops";
		this.grdProcessedSTRShops.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdProcessedSTRShops;
		size = new System.Drawing.Size(185, 171);
		gridEX4.Size = size;
		this.grdProcessedSTRShops.TabIndex = 25;
		this.grdProcessedSTRShops.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProcessedSTRShops.Tag = "NotSearchScreen";
		this.UilstProcessedProducts.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UilstProcessedProducts.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UilstProcessedProducts.BackColor = System.Drawing.Color.Transparent;
		this.UilstProcessedProducts.disableWhenChecked = false;
		this.UilstProcessedProducts.HeadingLabelName = null;
		this.UilstProcessedProducts.HeadingText = "Processed Product";
		Candela.uiListControl uilstProcessedProducts = this.UilstProcessedProducts;
		location = new System.Drawing.Point(196, 11);
		uilstProcessedProducts.Location = location;
		this.UilstProcessedProducts.Name = "UilstProcessedProducts";
		this.UilstProcessedProducts.OnlyActiveShops = false;
		this.UilstProcessedProducts.ShopOwnerID = null;
		this.UilstProcessedProducts.ShowAddNewButton = false;
		this.UilstProcessedProducts.ShowFilterButton = true;
		this.UilstProcessedProducts.ShowInverse = false;
		this.UilstProcessedProducts.ShowMagnifierButton = false;
		this.UilstProcessedProducts.ShowNoCheck = false;
		this.UilstProcessedProducts.ShowResetAllButton = false;
		this.UilstProcessedProducts.ShowSelectall = false;
		Candela.uiListControl uilstProcessedProducts2 = this.UilstProcessedProducts;
		size = new System.Drawing.Size(290, 179);
		uilstProcessedProducts2.Size = size;
		this.UilstProcessedProducts.TabIndex = 24;
		this.UilstProcessedProducts.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox2.Controls.Add(this.btnGenerateSTR);
		this.GroupBox2.Controls.Add(this.GrdUnProcessedProducts);
		this.GroupBox2.Controls.Add(this.grdUnProcessedSTRShops);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox2;
		location = new System.Drawing.Point(6, 325);
		groupBox21.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox2;
		size = new System.Drawing.Size(501, 196);
		groupBox22.Size = size;
		this.GroupBox2.TabIndex = 11;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "UnProcessed STRs";
		System.Windows.Forms.Button button13 = this.btnGenerateSTR;
		location = new System.Drawing.Point(7, 162);
		button13.Location = location;
		this.btnGenerateSTR.Name = "btnGenerateSTR";
		System.Windows.Forms.Button button14 = this.btnGenerateSTR;
		size = new System.Drawing.Size(203, 30);
		button14.Size = size;
		this.btnGenerateSTR.TabIndex = 24;
		this.btnGenerateSTR.Text = "Generate STR";
		this.btnGenerateSTR.UseVisualStyleBackColor = true;
		this.GrdUnProcessedProducts.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GrdUnProcessedProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GrdUnProcessedProducts.EmptyRows = true;
		this.GrdUnProcessedProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GrdUnProcessedProducts.GroupByBoxVisible = false;
		this.GrdUnProcessedProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX grdUnProcessedProducts = this.GrdUnProcessedProducts;
		location = new System.Drawing.Point(217, 14);
		grdUnProcessedProducts.Location = location;
		this.GrdUnProcessedProducts.Name = "GrdUnProcessedProducts";
		this.GrdUnProcessedProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX grdUnProcessedProducts2 = this.GrdUnProcessedProducts;
		size = new System.Drawing.Size(274, 178);
		grdUnProcessedProducts2.Size = size;
		this.GrdUnProcessedProducts.TabIndex = 8;
		this.GrdUnProcessedProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GrdUnProcessedProducts.Tag = "NotSearchScreen";
		this.grdUnProcessedSTRShops.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdUnProcessedSTRShops.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdUnProcessedSTRShops.EmptyRows = true;
		this.grdUnProcessedSTRShops.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdUnProcessedSTRShops.GroupByBoxVisible = false;
		this.grdUnProcessedSTRShops.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdUnProcessedSTRShops;
		location = new System.Drawing.Point(7, 15);
		gridEX5.Location = location;
		this.grdUnProcessedSTRShops.Name = "grdUnProcessedSTRShops";
		this.grdUnProcessedSTRShops.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdUnProcessedSTRShops;
		size = new System.Drawing.Size(203, 140);
		gridEX6.Size = size;
		this.grdUnProcessedSTRShops.TabIndex = 7;
		this.grdUnProcessedSTRShops.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdUnProcessedSTRShops.Tag = "NotSearchScreen";
		this.grpShopsWieghtage.Controls.Add(this.grdShopsWeightage);
		this.grpShopsWieghtage.Controls.Add(this.cboShopPriority);
		this.grpShopsWieghtage.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox23 = this.grpShopsWieghtage;
		location = new System.Drawing.Point(5, 7);
		groupBox23.Location = location;
		this.grpShopsWieghtage.Name = "grpShopsWieghtage";
		System.Windows.Forms.GroupBox groupBox24 = this.grpShopsWieghtage;
		size = new System.Drawing.Size(172, 312);
		groupBox24.Size = size;
		this.grpShopsWieghtage.TabIndex = 9;
		this.grpShopsWieghtage.TabStop = false;
		this.grpShopsWieghtage.Text = "Shop's wieghtage";
		this.grdShopsWeightage.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdShopsWeightage.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShopsWeightage.EmptyRows = true;
		this.grdShopsWeightage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdShopsWeightage.GroupByBoxVisible = false;
		this.grdShopsWeightage.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdShopsWeightage;
		location = new System.Drawing.Point(5, 17);
		gridEX7.Location = location;
		this.grdShopsWeightage.Name = "grdShopsWeightage";
		this.grdShopsWeightage.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdShopsWeightage;
		size = new System.Drawing.Size(163, 256);
		gridEX8.Size = size;
		this.grdShopsWeightage.TabIndex = 7;
		this.grdShopsWeightage.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShopsWeightage.Tag = "NotSearchScreen";
		this.cboShopPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShopPriority.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cboShopPriority;
		location = new System.Drawing.Point(71, 281);
		comboBox7.Location = location;
		this.cboShopPriority.Name = "cboShopPriority";
		System.Windows.Forms.ComboBox comboBox8 = this.cboShopPriority;
		size = new System.Drawing.Size(96, 21);
		comboBox8.Size = size;
		this.cboShopPriority.TabIndex = 49;
		this.cboShopPriority.Tag = "IsRequired";
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label4;
		location = new System.Drawing.Point(5, 284);
		label17.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label18 = this.Label4;
		size = new System.Drawing.Size(69, 15);
		label18.Size = size;
		this.Label4.TabIndex = 50;
		this.Label4.Text = "Shop Priority";
		this.grpFinalProcessingDetail.Controls.Add(this.GroupBox11);
		this.grpFinalProcessingDetail.Controls.Add(this.lblSelectedProductName2);
		this.grpFinalProcessingDetail.Controls.Add(this.btnFillReceiveShops);
		this.grpFinalProcessingDetail.Controls.Add(this.btnApplyShopweightage);
		this.grpFinalProcessingDetail.Controls.Add(this.grdProcessProduct);
		this.grpFinalProcessingDetail.Controls.Add(this.grdBarDataProcess);
		System.Windows.Forms.GroupBox groupBox25 = this.grpFinalProcessingDetail;
		location = new System.Drawing.Point(180, 7);
		groupBox25.Location = location;
		this.grpFinalProcessingDetail.Name = "grpFinalProcessingDetail";
		System.Windows.Forms.GroupBox groupBox26 = this.grpFinalProcessingDetail;
		size = new System.Drawing.Size(823, 316);
		groupBox26.Size = size;
		this.grpFinalProcessingDetail.TabIndex = 10;
		this.grpFinalProcessingDetail.TabStop = false;
		this.GroupBox11.Controls.Add(this.chkDispatchQty);
		this.GroupBox11.Controls.Add(this.chkShowTargetReceiveQtyCols);
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox11;
		location = new System.Drawing.Point(267, 7);
		groupBox27.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox11;
		size = new System.Drawing.Size(183, 37);
		groupBox28.Size = size;
		this.GroupBox11.TabIndex = 53;
		this.GroupBox11.TabStop = false;
		this.GroupBox11.Text = "Show Columns";
		this.chkDispatchQty.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDispatchQty;
		location = new System.Drawing.Point(95, 16);
		checkBox.Location = location;
		this.chkDispatchQty.Name = "chkDispatchQty";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDispatchQty;
		size = new System.Drawing.Size(87, 17);
		checkBox2.Size = size;
		this.chkDispatchQty.TabIndex = 1;
		this.chkDispatchQty.Text = "Dispatch Qty";
		this.chkDispatchQty.UseVisualStyleBackColor = true;
		this.chkShowTargetReceiveQtyCols.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShowTargetReceiveQtyCols;
		location = new System.Drawing.Point(5, 17);
		checkBox3.Location = location;
		this.chkShowTargetReceiveQtyCols.Name = "chkShowTargetReceiveQtyCols";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShowTargetReceiveQtyCols;
		size = new System.Drawing.Size(91, 17);
		checkBox4.Size = size;
		this.chkShowTargetReceiveQtyCols.TabIndex = 0;
		this.chkShowTargetReceiveQtyCols.Text = "Received Qty";
		this.chkShowTargetReceiveQtyCols.UseVisualStyleBackColor = true;
		this.lblSelectedProductName2.AutoSize = true;
		this.lblSelectedProductName2.BackColor = System.Drawing.Color.Transparent;
		this.lblSelectedProductName2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.lblSelectedProductName2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.lblSelectedProductName2;
		location = new System.Drawing.Point(6, 14);
		label19.Location = location;
		this.lblSelectedProductName2.Name = "lblSelectedProductName2";
		System.Windows.Forms.Label label20 = this.lblSelectedProductName2;
		size = new System.Drawing.Size(104, 18);
		label20.Size = size;
		this.lblSelectedProductName2.TabIndex = 52;
		this.lblSelectedProductName2.Text = "ProductName";
		System.Windows.Forms.Button button15 = this.btnFillReceiveShops;
		location = new System.Drawing.Point(679, 284);
		button15.Location = location;
		this.btnFillReceiveShops.Name = "btnFillReceiveShops";
		System.Windows.Forms.Button button16 = this.btnFillReceiveShops;
		size = new System.Drawing.Size(140, 27);
		button16.Size = size;
		this.btnFillReceiveShops.TabIndex = 51;
		this.btnFillReceiveShops.Text = "Step2: Fill Receive Shops";
		this.btnFillReceiveShops.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnApplyShopweightage;
		location = new System.Drawing.Point(519, 284);
		button17.Location = location;
		this.btnApplyShopweightage.Name = "btnApplyShopweightage";
		System.Windows.Forms.Button button18 = this.btnApplyShopweightage;
		size = new System.Drawing.Size(145, 27);
		button18.Size = size;
		this.btnApplyShopweightage.TabIndex = 23;
		this.btnApplyShopweightage.Text = "Step1: Show Dispatch Plan";
		this.btnApplyShopweightage.UseVisualStyleBackColor = true;
		this.grdProcessProduct.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProcessProduct.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProcessProduct.EmptyRows = true;
		this.grdProcessProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProcessProduct.GroupByBoxVisible = false;
		this.grdProcessProduct.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX9 = this.grdProcessProduct;
		location = new System.Drawing.Point(5, 48);
		gridEX9.Location = location;
		this.grdProcessProduct.Name = "grdProcessProduct";
		this.grdProcessProduct.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX10 = this.grdProcessProduct;
		size = new System.Drawing.Size(814, 233);
		gridEX10.Size = size;
		this.grdProcessProduct.TabIndex = 0;
		this.grdProcessProduct.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProcessProduct.Tag = "NotSearchScreen";
		Candela.uiCtrlGridBar obj9 = this.grdBarDataProcess;
		location = new System.Drawing.Point(450, 15);
		obj9.Location = location;
		this.grdBarDataProcess.MyGrid = this.grdProcessProduct;
		this.grdBarDataProcess.Name = "grdBarDataProcess";
		Candela.uiCtrlGridBar obj10 = this.grdBarDataProcess;
		size = new System.Drawing.Size(367, 25);
		obj10.Size = size;
		this.grdBarDataProcess.TabIndex = 8;
		this.grdBarDataProcess.TabStop = false;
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
		System.Windows.Forms.Panel panel7 = this.Panel1;
		location = new System.Drawing.Point(0, 560);
		panel7.Location = location;
		System.Windows.Forms.Panel panel8 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel8.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel9 = this.Panel1;
		size = new System.Drawing.Size(1025, 50);
		panel9.Size = size;
		this.Panel1.TabIndex = 8;
		System.Windows.Forms.Button button19 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button19.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button20 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button21.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button22 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button23.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button24 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button25.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button26 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button27.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button28 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button29.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button30 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button31 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button31.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button32 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button33.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button34 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button35 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button35.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button36 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button36.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button37.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button38 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.lblSelectedProdName.AutoSize = true;
		this.lblSelectedProdName.BackColor = System.Drawing.Color.Silver;
		this.lblSelectedProdName.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.lblSelectedProdName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.lblSelectedProdName;
		location = new System.Drawing.Point(6, 32);
		label21.Location = location;
		this.lblSelectedProdName.Name = "lblSelectedProdName";
		System.Windows.Forms.Label label22 = this.lblSelectedProdName;
		size = new System.Drawing.Size(139, 26);
		label22.Size = size;
		this.lblSelectedProdName.TabIndex = 35;
		this.lblSelectedProdName.Text = "ProductName";
		System.Windows.Forms.Button button39 = this.btnSetReceiveShops;
		location = new System.Drawing.Point(513, 35);
		button39.Location = location;
		this.btnSetReceiveShops.Name = "btnSetReceiveShops";
		System.Windows.Forms.Button button40 = this.btnSetReceiveShops;
		size = new System.Drawing.Size(172, 33);
		button40.Size = size;
		this.btnSetReceiveShops.TabIndex = 34;
		this.btnSetReceiveShops.Text = "Set Receive Shops";
		this.btnSetReceiveShops.UseVisualStyleBackColor = true;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.dtpSelectedSaleDateTo);
		this.GroupBox6.Controls.Add(this.Label6);
		this.GroupBox6.Controls.Add(this.dtpSelectedSaleDateFrom);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox6;
		location = new System.Drawing.Point(279, 11);
		groupBox29.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox6;
		size = new System.Drawing.Size(216, 60);
		groupBox30.Size = size;
		this.GroupBox6.TabIndex = 33;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Selected Sale Date Range";
		this.dtpSelectedSaleDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpSelectedSaleDateTo;
		location = new System.Drawing.Point(115, 22);
		dateTimePicker9.Location = location;
		this.dtpSelectedSaleDateTo.Name = "dtpSelectedSaleDateTo";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpSelectedSaleDateTo;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker10.Size = size;
		this.dtpSelectedSaleDateTo.TabIndex = 2;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(99, 21);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		size = new System.Drawing.Size(13, 13);
		label24.Size = size;
		this.Label6.TabIndex = 1;
		this.Label6.Text = "_";
		this.dtpSelectedSaleDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpSelectedSaleDateFrom;
		location = new System.Drawing.Point(5, 22);
		dateTimePicker11.Location = location;
		this.dtpSelectedSaleDateFrom.Name = "dtpSelectedSaleDateFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpSelectedSaleDateFrom;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker12.Size = size;
		this.dtpSelectedSaleDateFrom.TabIndex = 0;
		System.Windows.Forms.TextBox textBox5 = this.TextBox1;
		location = new System.Drawing.Point(620, 11);
		textBox5.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox6 = this.TextBox1;
		size = new System.Drawing.Size(61, 20);
		textBox6.Size = size;
		this.TextBox1.TabIndex = 32;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label5;
		location = new System.Drawing.Point(510, 15);
		label25.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label26 = this.Label5;
		size = new System.Drawing.Size(106, 13);
		label26.Size = size;
		this.Label5.TabIndex = 31;
		this.Label5.Text = "Receive Shop Count";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1026, 610);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabStockShuffeling);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmStockShuffeling";
		this.Text = "Stock Shuffeling";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabStockShuffeling.ResumeLayout(false);
		this.TabPgSearchProduct.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpAlgorithmDate.ResumeLayout(false);
		this.grpAlgorithmDate.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgShowProduct.ResumeLayout(false);
		this.pnlGridView.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdProductStockDtl).EndInit();
		this.pnlProduct.ResumeLayout(false);
		this.pnlProduct.PerformLayout();
		this.TabPgProcessProduct.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdProcessedSTRShops).EndInit();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdUnProcessedProducts).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdUnProcessedSTRShops).EndInit();
		this.grpShopsWieghtage.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShopsWeightage).EndInit();
		this.grpFinalProcessingDetail.ResumeLayout(false);
		this.grpFinalProcessingDetail.PerformLayout();
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox11.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProcessProduct).EndInit();
		this.Panel1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdProductStockDtl.RootTable.Columns[0].Visible = false;
				grdProductStockDtl.RootTable.Columns[1].Visible = false;
				grdProductStockDtl.RootTable.Columns[2].Visible = false;
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 1].Visible = false;
				grdProductStockDtl.FrozenColumns = 5;
				foreach (GridEXColumn column in grdProductStockDtl.RootTable.Columns)
				{
					if ((column.Index != 3 && column.Index != 4) ? true : false)
					{
						column.Width = 35;
					}
					else if (column.Index == 4)
					{
						column.Width = 60;
					}
					else if (column.Index == 3)
					{
						column.Width = 90;
					}
					if ((column.Index == grdProductStockDtl.RootTable.Columns.Count - 1) | (column.Index == grdProductStockDtl.RootTable.Columns.Count - 2))
					{
						column.Width = 70;
					}
					if ((column.Index > 4 && column.Index < grdProductStockDtl.RootTable.Columns.Count - 2) ? true : false)
					{
						column.AggregateFunction = AggregateFunction.Sum;
						column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						column.TextAlignment = TextAlignment.Far;
					}
				}
				grdProductStockDtl.AllowEdit = InheritableBoolean.True;
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 2].EditType = EditType.DropDownList;
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 2].FilterEditType = FilterEditType.DropDownList;
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 2].HasValueList = true;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(DTActionsOnProducts, "");
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 2].ValueList.PopulateValueList(filterDataFromDataTable, "PId", "PText");
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 1].EditType = EditType.DropDownList;
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 1].FilterEditType = FilterEditType.DropDownList;
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 1].HasValueList = true;
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(DTActionStatus, "");
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 1].ValueList.PopulateValueList(filterDataFromDataTable2, "Id", "Text");
				foreach (GridEXColumn column2 in grdProductStockDtl.RootTable.Columns)
				{
					if ((column2.Index != grdProductStockDtl.RootTable.Columns.Count - 1 && column2.Index != grdProductStockDtl.RootTable.Columns.Count - 2) ? true : false)
					{
						column2.EditType = EditType.NoEdit;
					}
				}
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 3].HeaderToolTip = "Sale";
				grdProductStockDtl.RootTable.Columns[grdProductStockDtl.RootTable.Columns.Count - 4].HeaderToolTip = "To be received";
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyDataProcessingGridSettings()
	{
		try
		{
			grdProcessProduct.RootTable.Columns[0].Visible = false;
			grdProcessProduct.RootTable.Columns[2].Visible = false;
			grdProcessProduct.RootTable.Columns[3].Visible = false;
			grdProcessProduct.RootTable.Columns[7].Visible = false;
			grdProcessProduct.RootTable.Columns[6].Visible = false;
			grdProcessProduct.FrozenColumns = 5;
			grdProcessProduct.AllowEdit = InheritableBoolean.True;
			foreach (GridEXColumn column in grdProcessProduct.RootTable.Columns)
			{
				if ((column.Index != 1 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Caption, "Rec. Shop Count", TextCompare: false) != 0) ? true : false)
				{
					column.Width = 80;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Caption, "Rec. Shop Count", TextCompare: false) == 0)
				{
					column.Width = 95;
				}
				if (column.Caption.ToString().Contains("*Dis"))
				{
					column.HeaderToolTip = Strings.Left(column.Caption.ToString(), column.Caption.ToString().IndexOf("*")) + " (Dispatch Qty)";
					column.Caption = Strings.Left(column.Caption.ToString(), column.Caption.ToString().IndexOf("*")) + " (disp.)";
					column.CellStyle.BackColor = gobjDispatchShopBKColor;
				}
				else if (column.Caption.Contains("*Rec"))
				{
					column.HeaderToolTip = Strings.Left(column.Caption.ToString(), column.Caption.ToString().IndexOf("*Rec")) + " (Current Qty)";
					column.Caption = Strings.Left(column.Caption.ToString(), column.Caption.ToString().IndexOf("*Rec")) + " (current)";
					column.CellStyle.BackColor = gobjReceiveShopBKColor;
				}
				else if (column.Caption.Contains("*Qty Rec"))
				{
					column.HeaderToolTip = Strings.Left(column.Caption.ToString(), column.Caption.ToString().IndexOf("*")) + " (To be received)";
					column.CellStyle.BackColor = gobjReceiveShopTargetBKColor;
					column.Caption = Strings.Left(column.Caption.ToString(), column.Caption.ToString().IndexOf("*")) + " (to be rec.)";
				}
				if (column.Index > 4)
				{
					column.AggregateFunction = AggregateFunction.Sum;
					column.TextAlignment = TextAlignment.Far;
				}
				if (!column.DataMember.ToString().Contains("*QtyRec"))
				{
					column.EditType = EditType.NoEdit;
				}
				if (column.Key.ToString().Contains("*QtyToBeRec"))
				{
					column.Visible = false;
				}
			}
			grdProcessProduct.RootTable.Columns[1].Caption = "SKU";
			grdProcessProduct.RootTable.Columns[7].Caption = "Rec. Shop Count";
			grdProcessProduct.RootTable.Columns[7].HeaderToolTip = "Receive Shop Count";
			grdProcessProduct.RootTable.Columns[6].Caption = "Rec. Qty";
			grdProcessProduct.RootTable.Columns[6].HeaderToolTip = "Receive Qty";
			grdProcessProduct.RootTable.Columns[5].Caption = "Total Disp. Qty";
			grdProcessProduct.RootTable.Columns[5].HeaderToolTip = "Dispatch Qty";
			grdBarDataProcess.btnGridReSize.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGrdUnProcessedProducts()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyShopWightageGridSettings(string Condition = "")
	{
		try
		{
			grdShopsWeightage.RootTable.Columns[0].Visible = false;
			grdShopsWeightage.RootTable.Columns[1].Visible = false;
			grdShopsWeightage.RootTable.Columns[2].Caption = "Shop";
			grdShopsWeightage.RootTable.Columns[3].Caption = "weightage";
			grdShopsWeightage.RootTable.Columns[3].FormatString = "";
			grdShopsWeightage.RootTable.Columns[4].Visible = false;
			grdShopsWeightage.RootTable.Columns[2].Width = 85;
			grdShopsWeightage.RootTable.Columns[3].Width = 80;
			grdShopsWeightage.AllowEdit = InheritableBoolean.True;
			grdShopsWeightage.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdShopsWeightage.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdShopsWeightage.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyResultantShopGridSettings(string Condition = "")
	{
		try
		{
			grdUnProcessedSTRShops.RootTable.Columns[0].Visible = false;
			grdUnProcessedSTRShops.RootTable.Columns[2].Visible = false;
			grdUnProcessedSTRShops.RootTable.Columns[4].Visible = false;
			grdUnProcessedSTRShops.RootTable.Columns[1].Caption = "Disp. Shop";
			grdUnProcessedSTRShops.RootTable.Columns[3].Caption = "Rec. Shop";
			grdUnProcessedSTRShops.RootTable.Columns[1].Width = 75;
			grdUnProcessedSTRShops.RootTable.Columns[3].Width = 85;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyProcessedShopGridSettings(string Condition = "")
	{
		try
		{
			grdProcessedSTRShops.RootTable.Columns[0].Visible = false;
			grdProcessedSTRShops.RootTable.Columns[2].Visible = false;
			grdProcessedSTRShops.RootTable.Columns[1].Caption = "Disp. Shop";
			grdProcessedSTRShops.RootTable.Columns[3].Caption = "Rec. Shop";
			grdProcessedSTRShops.RootTable.Columns[1].Width = 75;
			grdProcessedSTRShops.RootTable.Columns[3].Width = 85;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyProcessedProductGridSettings(string Condition = "")
	{
		try
		{
			GrdUnProcessedProducts.RootTable.Columns[0].Visible = false;
			GrdUnProcessedProducts.RootTable.Columns[1].Width = 160;
			GrdUnProcessedProducts.RootTable.Columns[2].Width = 50;
			GrdUnProcessedProducts.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			GrdUnProcessedProducts.RootTable.Columns[1].Caption = "Product";
			GrdUnProcessedProducts.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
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
			STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
			DataTable dataTable = new DataTable();
			dataTable = sTROneToManyDAL.GetAll();
			DataRow dataRow = dataTable.NewRow();
			dataRow["template_name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cboShopPriority.DataSource = dataTable;
			cboShopPriority.DisplayMember = "template_name";
			DataTable dataTable2 = new DataTable();
			dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[Line Item ID] <> '0'");
			ddlLineItem.DisplayMember = "Line Item Name";
			ddlLineItem.ValueMember = "Line Item ID";
			ddlLineItem.DataSource = filterDataFromDataTable;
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
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedIDs, "", TextCompare: false) == 0 && !ctrlProductSelection.WhereString.Contains("Product_number")) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_SelectProductPrompt"));
				result = false;
				return result;
			}
			if (cboAlgorithm.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_SelectAlgoPrompt"));
				result = false;
				return result;
			}
			if (lstShopInfo.SelectedIDs.ToString().Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_SelectShopPrompt"));
				result = false;
				return result;
			}
			if (DateTime.Compare(dtpFromDate.Value, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStratEndDateValidation"));
				result = false;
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

	private void frmStockShuffeling_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmStockShuffeling_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Stock Consolidation");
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

	private void frmStockShuffeling_Load(object sender, EventArgs e)
	{
		FillDataTables();
		FillCombos();
		SetDefaultValues();
		DtResultantDispatchRecShops = new DataTable();
		ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
	}

	private void SetDefaultValues()
	{
		try
		{
			ddlLineItem.Visible = false;
			dtpFromDate.Value = DateTime.Now.AddMonths(-3);
			dtpToDate.Value = DateAndTime.Now.Date;
			lblSelectedProductName.Font = new Font("Verdana", 10f, FontStyle.Bold);
			lblSelectedProductName2.Font = new Font("Verdana", 10f, FontStyle.Bold);
			cboAlgorithm.SelectedIndex = 1;
			txtProductCount.Text = Conversions.ToString(30);
			ctrlProductSelection.ConfigureControl();
			ctrlProductSelection.lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstShopInfo.ConfigureControl();
			lstRankedProducts.ShowSelectall = false;
			lstRankedProducts.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstRankedProducts.lblHeading.Text = "Product Code-Product Name";
			ctrlProductSelection.lstLineItems.ShowSelectall = false;
			ctrlProductSelection.lstLineItems.btnInverse.Visible = false;
			DtSTRData = new DataTable();
			DtProcessedDispatchRecShops = new DataTable();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnProduct_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				DALReports dALReports = new DALReports();
				string text = string.Empty;
				if (txtProductCount.Text.ToString().Trim().Length == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_productcount"));
				}
				else
				{
					if (!IsValidate())
					{
						return;
					}
					frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 10, "Fecthing Data against selected criteria");
					Cursor = Cursors.WaitCursor;
					DataTable dataTable = new DataTable();
					DataTable dataTable2 = new DataTable();
					frmProgressBar_Dynamic2.PB.Value++;
					stringBuilder.AppendLine(" SELECT dbo.tblShopProductInventory.shop_Id as [Shop Id],dbo.tblDefProducts.Product_Id as [Product Id] ,dbo.tblDefProducts.Product_code as [Product Code], dbo.tblDefProducts.item_name as [Product Name],dbo.tblDefCombinitions.field_code AS Color, dbo.tblShopProductInventory.quantity  , dbo.tblShopProductInventory.Product_Item_ID,  tblDefsizes.field_code as [Size] ");
					stringBuilder.AppendLine(" FROM  dbo.tblShopProductInventory INNER JOIN ");
					stringBuilder.AppendLine(" dbo.tblProductItem ON dbo.tblShopProductInventory.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN ");
					stringBuilder.AppendLine(" dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN ");
					stringBuilder.AppendLine(" dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN  ");
					stringBuilder.AppendLine(" dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id  ");
					stringBuilder.AppendLine(" inner join tblDefsizes on  tbldefsizes.size_id\t= tblproductItem.Size_ID ");
					stringBuilder.AppendLine(" inner Join");
					stringBuilder.AppendLine(" (SELECT TOP (100) PERCENT dbo.tblDefProducts.Product_code, dbo.tblProductItem.Combinition_id, COUNT(dbo.tblProductItem.Size_ID) AS Size,  ");
					stringBuilder.AppendLine(" dbo.tblDefCombinitions.field_code AS ColorCode ");
					stringBuilder.AppendLine(" FROM dbo.tblDefProducts INNER JOIN ");
					stringBuilder.AppendLine(" dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN ");
					stringBuilder.AppendLine(" dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN ");
					stringBuilder.AppendLine(" dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN ");
					stringBuilder.AppendLine(" dbo.tblShopProductInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblShopProductInventory.Product_Item_ID ");
					stringBuilder.AppendLine(" WHERE (dbo.tblShopProductInventory.shop_id in(" + lstShopInfo.SelectedIDs + "))");
					stringBuilder.AppendLine(" AND  " + ctrlProductSelection.WhereString);
					stringBuilder.AppendLine(" GROUP BY dbo.tblDefProducts.Product_code, dbo.tblProductItem.Combinition_id, dbo.tblDefCombinitions.field_code ");
					stringBuilder.AppendLine(" ) sizecount ");
					stringBuilder.AppendLine(" on dbo.tblDefProducts.Product_code = sizecount.product_code and dbo.tblDefCombinitions.field_code = sizecount.colorcode ");
					stringBuilder.AppendLine(" WHERE dbo.tblShopProductInventory.shop_id in (" + lstShopInfo.SelectedIDs + ")");
					stringBuilder.AppendLine(" AND  " + ctrlProductSelection.WhereString);
					stringBuilder.AppendLine(" ORDER BY dbo.tblDefProducts.product_id,dbo.tblShopProductInventory.shop_Id");
					if (dataTable.Rows.Count > 0)
					{
						dataTable.Rows.Clear();
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.PB.Value++;
					dataTable = dALReports.GetDataTable(stringBuilder.ToString());
					if (dataTable.Rows.Count == 0)
					{
						frmProgressBar_Dynamic2.Dispose();
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_NoRecordFound"));
						Cursor = Cursors.Default;
						return;
					}
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Applying filter removing those products available in all sizes at all shops";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 0;
					bool flag = true;
					int num = 0;
					int num2 = 0;
					int num3 = default(int);
					foreach (DataRow row in dataTable.Rows)
					{
						frmProgressBar_Dynamic2.PB.Value++;
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num3, row["Product Id"], TextCompare: false))
						{
							continue;
						}
						strExpression = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" [Product Id]=", row["Product Id"]));
						strOrder = " [Shop Id] Asc";
						if ((num3 != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num3, row["Product Id"], TextCompare: false)) ? true : false)
						{
							if (CompleteProductItemExistsAtAllShops(dataTable.Select(strExpression, strOrder), (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row["Product Id"]))))
							{
								text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, row["Product Id"]), ","));
							}
						}
						else if (num3 == 0 && CompleteProductItemExistsAtAllShops(dataTable.Select(strExpression, strOrder), (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row["Product Id"]))))
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, row["Product Id"]), ","));
						}
						num3 = Conversions.ToInteger(row["Product Id"]);
					}
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Applying filter removing those products which are not available at any of shop";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 0;
					foreach (DataRow row2 in dataTable.Rows)
					{
						frmProgressBar_Dynamic2.PB.Value++;
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num3, row2["Product Id"], TextCompare: false))
						{
							continue;
						}
						strExpression = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" [Product Id]=", row2["Product Id"]));
						strOrder = " [Shop Id] Asc";
						if ((num3 != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num3, row2["Product Id"], TextCompare: false)) ? true : false)
						{
							if (NoProductItemExistsAtAllShops(dataTable.Select(strExpression, strOrder), (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2["Product Id"]))))
							{
								text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, row2["Product Id"]), ","));
							}
						}
						else if (num3 == 0 && NoProductItemExistsAtAllShops(dataTable.Select(strExpression, strOrder), (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2["Product Id"]))))
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, row2["Product Id"]), ","));
						}
						num3 = Conversions.ToInteger(row2["Product Id"]);
					}
					if (text.ToString().Length > 0)
					{
						text = Strings.Left(text.ToString(), text.ToString().Length - 1);
					}
					List<DataRow> list = new List<DataRow>();
					intCounter = -1;
					string[] array = text.Split(',');
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Filtering Products";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 0;
					if (array.Length != 1)
					{
						string[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							int num4 = Conversions.ToInteger(array2[i]);
							frmProgressBar_Dynamic2.PB.Value++;
							foreach (DataRow row3 in dataTable.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3["Product Id"], num4, TextCompare: false))
								{
									intCounter++;
									list.Add(row3);
								}
							}
						}
						foreach (DataRow item in list)
						{
							dataTable.Rows.Remove(item);
						}
					}
					dataTable.AcceptChanges();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Calculating Ratio of each product shop wise";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 0;
					DataTable dataTable3 = new DataTable();
					dataTable3.Columns.Add("Shop Id", typeof(int));
					dataTable3.Columns.Add("Product Id", typeof(long));
					dataTable3.Columns.Add("Product Code", typeof(string));
					dataTable3.Columns.Add("Product Name", typeof(string));
					dataTable3.Columns.Add("Product Available SKUs", typeof(decimal));
					num3 = 0;
					num = 0;
					intCounter = 0;
					foreach (DataRow row4 in dataTable.Rows)
					{
						frmProgressBar_Dynamic2.PB.Value++;
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(num3 == 0, Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num3, row4["Product Id"], TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num, row4["Shop Id"], TextCompare: false)))))
						{
							strExpression = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" [Product Id]=", row4["Product Id"]), " and [Shop Id]="), row4["Shop Id"]), " and quantity>0"));
							strOrder = " [Shop Id] Asc";
							DataRow[] array3 = dataTable.Select(strExpression, strOrder);
							if (array3.Length > 0)
							{
								DataRow dataRow5 = dataTable3.NewRow();
								dataRow5["Shop Id"] = RuntimeHelpers.GetObjectValue(row4["Shop Id"]);
								dataRow5["Product Id"] = RuntimeHelpers.GetObjectValue(row4["Product Id"]);
								dataRow5["Product Code"] = RuntimeHelpers.GetObjectValue(row4["Product Code"]);
								dataRow5["Product Name"] = RuntimeHelpers.GetObjectValue(row4["Product Name"]);
								dataRow5["Product Available SKUs"] = array3.Length;
								dataTable3.Rows.Add(dataRow5);
							}
						}
						num3 = Conversions.ToInteger(row4["Product Id"]);
						num = Conversions.ToInteger(row4["Shop Id"]);
					}
					dataTable3.AcceptChanges();
					num3 = 0;
					num = 0;
					DataTable dataTable4 = new DataTable();
					dataTable4.Columns.Add("Product Id", typeof(long));
					dataTable4.Columns.Add("Product Code", typeof(string));
					dataTable4.Columns.Add("Product Name", typeof(string));
					dataTable4.Columns.Add("Product Rank", typeof(decimal));
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Calculating product rank";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 0;
					string value = default(string);
					string value2 = default(string);
					decimal num5 = default(decimal);
					DataRow dataRow7;
					long productSizeColorCount;
					foreach (DataRow row5 in dataTable3.Rows)
					{
						frmProgressBar_Dynamic2.PB.Value++;
						if ((num3 != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num3, row5["Product Id"], TextCompare: false)) ? true : false)
						{
							dataRow7 = dataTable4.NewRow();
							productSizeColorCount = GetProductSizeColorCount(num3);
							dataRow7["Product Id"] = num3;
							dataRow7["Product Code"] = value;
							dataRow7["Product Name"] = value2;
							dataRow7["Product Rank"] = Math.Round(decimal.Divide(num5, new decimal(productSizeColorCount * intCounter)), 5);
							dataTable4.Rows.Add(dataRow7);
							num5 = 0m;
							intCounter = 0;
						}
						num3 = Conversions.ToInteger(row5["Product Id"]);
						value = Conversions.ToString(row5["Product Code"]);
						value2 = Conversions.ToString(row5["Product Name"]);
						num = Conversions.ToInteger(row5["Shop Id"]);
						num5 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num5, row5["Product Available SKUs"]));
						intCounter++;
					}
					dataRow7 = dataTable4.NewRow();
					productSizeColorCount = GetProductSizeColorCount(num3);
					dataRow7["Product Id"] = num3;
					dataRow7["Product Code"] = value;
					dataRow7["Product Name"] = value2;
					if (productSizeColorCount * intCounter != 0)
					{
						dataRow7["Product Rank"] = Math.Round(decimal.Divide(num5, new decimal(productSizeColorCount * intCounter)), 5);
					}
					else
					{
						dataRow7["Product Rank"] = 0;
					}
					dataTable4.Rows.Add(dataRow7);
					dataTable4.AcceptChanges();
					DataTable dataTable5 = new DataTable();
					dataTable5.Columns.Add("Product Id", typeof(long));
					dataTable5.Columns.Add("Product Code", typeof(string));
					dataTable5.Columns.Add("Product Name", typeof(string));
					dataTable5.Columns.Add("Product Rank", typeof(decimal));
					dataTable5.Columns.Add("Product Display", typeof(string));
					DataRow[] array4 = dataTable4.Select("", " Product Rank");
					intCounter = 0;
					long num6 = Conversions.ToInteger(txtProductCount.Text);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Fetchging products for display";
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 0;
					DataRow[] array5 = array4;
					foreach (DataRow dataRow8 in array5)
					{
						frmProgressBar_Dynamic2.PB.Value++;
						if (intCounter < num6)
						{
							DataRow dataRow9 = dataTable5.NewRow();
							dataRow9["Product Id"] = RuntimeHelpers.GetObjectValue(dataRow8["Product Id"]);
							dataRow9["Product Code"] = RuntimeHelpers.GetObjectValue(dataRow8["Product Code"]);
							dataRow9["Product Name"] = RuntimeHelpers.GetObjectValue(dataRow8["Product Name"]);
							dataRow9["Product Rank"] = RuntimeHelpers.GetObjectValue(dataRow8["Product Rank"]);
							dataRow9["Product Display"] = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow8["Product Code"], " - "), dataRow8["Product Name"]);
							dataTable5.Rows.Add(dataRow9);
						}
						intCounter++;
					}
					dataTable5.AcceptChanges();
					lstRankedProducts.ListItem.DisplayMember = "Product Display";
					lstRankedProducts.ListItem.ValueMember = "Product Id";
					lstRankedProducts.ListItem.DataSource = dataTable5;
					frmProgressBar_Dynamic2.Dispose();
					TabStockShuffeling.SelectTab(1);
					dtpSelectedSaleFrom.Value = dtpFromDate.Value;
					dtpSelectedSaleTo.Value = dtpToDate.Value;
					dtpSelectedSaleFrom.Enabled = false;
					dtpSelectedSaleTo.Enabled = false;
					strColorSelected = "";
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
				Cursor = Cursors.Default;
			}
		}
	}

	private long GetProductSizeColorCount(int ProdId)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			DALReports dALReports = new DALReports();
			stringBuilder.AppendLine("select isnull(count(*),0) as ItemsCount from tblProductItem where product_id=" + Conversions.ToString(ProdId));
			DataRow dataRow = dALReports.ReturnDataRow(stringBuilder.ToString());
			return Conversions.ToLong(dataRow["ItemsCount"]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private long GetAvailableProductItemOnShop(int ShopId, int ProductId)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			DALReports dALReports = new DALReports();
			stringBuilder.AppendLine("select count(*) as AvailableItems from tblshopproductinventory where product_item_id in (select Product_item_Id from tblProductItem where Product_id=" + Conversions.ToString(ProductId) + " and shop_id=" + Conversions.ToString(ShopId) + ")");
			DataRow dataRow = dALReports.ReturnDataRow(stringBuilder.ToString());
			return Conversions.ToLong(dataRow["AvailableItems"]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool CompleteProductItemExistsAtAllShops(DataRow[] DRProdList, int ProdId)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			long productSizeColorCount = GetProductSizeColorCount(ProdId);
			foreach (DataRow dataRow in DRProdList)
			{
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num2, dataRow["Shop Id"], TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num, dataRow["Product Id"], TextCompare: false)), (num2 == 0 && num == 0) ? true : false), num2 == 0)))
				{
					long availableProductItemOnShop = GetAvailableProductItemOnShop(Conversions.ToInteger(dataRow["Shop Id"]), Conversions.ToInteger(dataRow["Product Id"]));
					if (availableProductItemOnShop != productSizeColorCount)
					{
						return false;
					}
					num = Conversions.ToInteger(dataRow["Product Id"]);
					num2 = Conversions.ToInteger(dataRow["Shop Id"]);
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

	private bool NoProductItemExistsAtAllShops(DataRow[] DRProdList, int ProdId)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			long productSizeColorCount = GetProductSizeColorCount(ProdId);
			foreach (DataRow dataRow in DRProdList)
			{
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num2, dataRow["Shop Id"], TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num, dataRow["Product Id"], TextCompare: false)), (num2 == 0 && num == 0) ? true : false)))
				{
					long availableProductItemOnShop = GetAvailableProductItemOnShop(Conversions.ToInteger(dataRow["Shop Id"]), Conversions.ToInteger(dataRow["Product Id"]));
					num = Conversions.ToInteger(dataRow["Product Id"]);
					num2 = Conversions.ToInteger(dataRow["Shop Id"]);
					if ((productSizeColorCount > 0 && availableProductItemOnShop <= 0) ? true : false)
					{
						return true;
					}
					num = Conversions.ToInteger(dataRow["Product Id"]);
					num2 = Conversions.ToInteger(dataRow["Shop Id"]);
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

	private void btnRemoveProduct_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = (DataTable)lstRankedProducts.ListItem.DataSource;
			if (dataTable.Rows.Count <= 0)
			{
				return;
			}
			string right = lstRankedProducts.ListItem.SelectedValue.ToString();
			DataRow row = default(DataRow);
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Product Id"], right, TextCompare: false))
				{
					row = row2;
					break;
				}
			}
			dataTable.Rows.Remove(row);
			dataTable.AcceptChanges();
			lstRankedProducts.ListItem.DisplayMember = "Product Display";
			lstRankedProducts.ListItem.ValueMember = "Product Id";
			lstRankedProducts.ListItem.DataSource = dataTable;
			lstRankedProducts.lblCount.Text = checked(lstRankedProducts.lblCount.Text.ToString().Substring(0, lstRankedProducts.lblCount.Text.Length - 2).Split('/')[0] + "/" + Conversions.ToString(Convert.ToInt64(lstRankedProducts.lblCount.Text.ToString().Substring(1, lstRankedProducts.lblCount.Text.Length - 2).Split('/')[1]) - 1)) + "]";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private DataTable GetProductSizes(int ProductId)
	{
		DALReports dALReports = new DALReports();
		try
		{
			strSQL = "SELECT    distinct dbo.tblDefSizes.field_code AS SizeCode  FROM         dbo.tblDefSizes INNER JOIN  dbo.tblProductItem ON dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID  WHERE     (dbo.tblDefSizes.line_item_id IN  (SELECT     line_item_id FROM dbo.tblDefProducts   WHERE    product_id = " + Conversions.ToString(ProductId) + " ))";
			return dALReports.GetDataTable(strSQL.ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetProductColors(int ProductId)
	{
		DALReports dALReports = new DALReports();
		string text = "";
		try
		{
			strSQL = "SELECT    distinct dbo.tblDefCombinitions.field_code AS ColorCode,dbo.tblDefCombinitions.field_Name as ColorName   FROM    dbo.tblDefCombinitions INNER JOIN  dbo.tblProductItem  ON dbo.tblDefCombinitions.combinition_id = dbo.tblProductItem.combinition_id  WHERE  (dbo.tblDefCombinitions.Combinition_Id IN  (select Combinition_Id  from tblProductItem  where product_id= " + Conversions.ToString(ProductId) + ")) ";
			return dALReports.GetDataTable(strSQL.ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable ReadProdDetail(int ProductId, string OrderBy, string ColorCode = "")
	{
		DALReports dALReports = new DALReports();
		string text = "";
		DataTable dataTable = default(DataTable);
		try
		{
			text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ColorCode, "", TextCompare: false) == 0, "", " and dbo.tblDefCombinitions.field_code='" + ColorCode + "'"));
			strSQL = "select Stock.shopid,Stock.ShopGroupId,Stock.shopname,Stock.shopcode,Stock.ColorId,Stock.ColorName,Stock.ColorCode,  Stock.SizeId,Stock.SizeCode,Stock.SizeName,Stock.ProductId,Stock.ProductCode,stock.ProductName,stock.stock,stock.Action,stock.status,Sales.SaleQty as Sales, Stock.Product_Item_ID from  (SELECT dbo.tblShopProductInventory.shop_id AS shopid,tblDefShops.shop_Group_Id AS ShopGroupId, dbo.tblDefShops.shop_name AS shopname, dbo.tblDefShops.shop_code AS shopcode, dbo.tblDefCombinitions.combinition_id AS ColorId,  dbo.tblDefCombinitions.field_name AS ColorName,dbo.tblDefCombinitions.field_code AS ColorCode, IsNull(dbo.tblDefSizes.size_id,0) AS SizeId,dbo.tblDefSizes.field_code  AS SizeCode,             IsNull(dbo.tblDefSizes.field_name,0) AS SizeName, dbo.tblDefProducts.product_id AS ProductId,dbo.tblDefProducts.product_Code AS ProductCode,dbo.tblDefProducts.Item_Name AS ProductName,  (case when  (dbo.tblShopProductInventory.quantity>0) then (dbo.tblShopProductInventory.quantity) ELSE Null end) AS stock,  'Null' as Action,'Awaited' as Status,dbo.tblShopProductInventory.Product_Item_ID    FROM   dbo.tblShopProductInventory INNER JOIN            dbo.tblProductItem ON dbo.tblShopProductInventory.Product_Item_ID = dbo.tblProductItem.Product_Item_ID  INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  INNER JOIN dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id  INNER JOIN dbo.tblDefShops ON dbo.tblShopProductInventory.shop_id = dbo.tblDefShops.shop_id  where dbo.tblDefProducts.product_id = " + Conversions.ToString(ProductId) + " and dbo.tblShopProductInventory.shop_id in (" + lstShopInfo.SelectedIDs + ") " + text + "  ) Stock  Left outer join  (SELECT dbo.tblSalesLineItems.Product_Item_ID,  dbo.tblSales.shop_id,SUM(isnull(dbo.tblSalesLineItems.Qty,0)) as SaleQty  FROM  dbo.tblSales INNER JOIN  dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND  dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id INNER JOIN  dbo.tblProductItem ON dbo.tblSalesLineItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  where dbo.tblDefProducts.product_id = " + Conversions.ToString(ProductId) + " and dbo.tblSales.shop_id in (" + lstShopInfo.SelectedIDs + ") and convert(datetime,left(dbo.tblSales.sale_date,11)) between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "' and  '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + "' Group by dbo.tblSalesLineItems.Product_Item_ID,  dbo.tblSales.shop_id ) sales  On Stock.Product_Item_ID=sales.Product_Item_ID and Stock.ShopId=sales.Shop_Id  " + OrderBy;
			dataTable = dALReports.GetDataTable(strSQL);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return dataTable;
	}

	private DataTable ReadProdDetailForEachshop(int ProductId, string OrderBy, int ShopID, string ColorCode = "")
	{
		DALReports dALReports = new DALReports();
		string text = "";
		DataTable dataTable = default(DataTable);
		try
		{
			text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ColorCode, "", TextCompare: false) == 0, "", " and Stock.ColorCode='" + ColorCode + "'"));
			strSQL = " select Stock.shopid,Stock.ShopGroupId,Stock.shopname,Stock.shopcode,Stock.ColorId,Stock.ColorName,Stock.ColorCode,   Stock.SizeId,Stock.SizeCode,Stock.SizeName,Stock.ProductId,Stock.ProductCode,stock.ProductName,stock.stock,  stock.Action,stock.status,Sales.SaleQty as Sales, Stock.Product_Item_ID from   (SELECT tblDefShops.shop_id AS shopid,tblDefShops.shop_Group_Id AS ShopGroupId,  dbo.tblDefShops.shop_name AS shopname, dbo.tblDefShops.shop_code AS shopcode,  dbo.tblDefCombinitions.combinition_id AS ColorId,  dbo.tblDefCombinitions.field_name   AS ColorName,dbo.tblDefCombinitions.field_code AS ColorCode, IsNull(dbo.tblDefSizes.size_id,0)  AS SizeId,dbo.tblDefSizes.field_code  AS SizeCode,            IsNull(dbo.tblDefSizes.field_name,0) AS SizeName, dbo.tblDefProducts.product_id AS  ProductId,dbo.tblDefProducts.product_Code AS ProductCode,dbo.tblDefProducts.Item_Name AS ProductName,   (case when  (tblShopProductInventory.quantity>0) then (tblShopProductInventory.quantity)  ELSE Null end) AS stock,  'Null' as Action,'Awaited' as Status,tblShopProductInventory.Product_Item_ID    FROM         tblDefSizes INNER JOIN  tblDefProducts INNER JOIN (SELECT     Product_Item_ID, Product_ID, Size_ID, Product_Combinition_ID,  Avg_Cost_Price, CustomerSKUCode, Combinition_id FROM          tblProductItem ) AS tblProductItem  ON tblDefProducts.product_id = tblProductItem.Product_ID ON  tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN  tblDefShops INNER JOIN  (SELECT     shop_inventory_id, shop_id, quantity, Product_Item_ID, closing_inv  FROM          tblShopProductInventory AS tblShopProductInventory_1  where   (shop_id IN (" + Conversions.ToString(ShopID) + "))  ) AS tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id ON  tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID  ) Stock  Left outer join  (SELECT dbo.tblSalesLineItems.Product_Item_ID,  dbo.tblSales.shop_id,  SUM(isnull(dbo.tblSalesLineItems.Qty,0)) as SaleQty  FROM  dbo.tblSales  INNER JOIN  dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND   dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id  INNER JOIN  dbo.tblProductItem ON dbo.tblSalesLineItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID  INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  where dbo.tblSales.shop_id in (" + lstShopInfo.SelectedIDs + ") and convert(datetime,left(dbo.tblSales.sale_date,11)) between '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "' and  '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + "' Group by dbo.tblSalesLineItems.Product_Item_ID,  dbo.tblSales.shop_id ) sales   On Stock.Product_Item_ID=sales.Product_Item_ID and Stock.ShopId=sales.Shop_Id   where Stock.ProductId=" + Conversions.ToString(ProductId) + " " + text + "  ORDER BY Stock.shopid, Stock.ColorId ";
			dataTable = dALReports.GetDataTable(strSQL);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return dataTable;
	}

	private void btnShowProductStock_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		try
		{
			if (lstRankedProducts.ListItem.SelectedValue == null)
			{
				return;
			}
			DataTable productSizes = GetProductSizes(Conversions.ToInteger(lstRankedProducts.ListItem.SelectedValue.ToString()));
			dataTable.Columns.Add(new DataColumn("ShopId", typeof(string)));
			dataTable.Columns.Add(new DataColumn("ShopGroupId", typeof(string)));
			dataTable.Columns.Add(new DataColumn("ShopCode", typeof(string)));
			dataTable.Columns.Add(new DataColumn("Shop", typeof(string)));
			dataTable.Columns.Add(new DataColumn("Colors", typeof(string)));
			foreach (DataRow row in productSizes.Rows)
			{
				dataTable.Columns.Add(new DataColumn(Conversions.ToString(row["SizeCode"]), typeof(double)));
			}
			dataTable.Columns.Add(new DataColumn("Total Sizes", typeof(double)));
			dataTable.Columns.Add(new DataColumn("Sales", typeof(double)));
			dataTable.Columns.Add(new DataColumn("Action", typeof(string)));
			dataTable.Columns.Add(new DataColumn("Status", typeof(string)));
			DTProductData = new DataTable();
			DTProductData = ReadProdDetail(Conversions.ToInteger(lstRankedProducts.ListItem.SelectedValue.ToString()), " ORDER BY Stock.shopid, Stock.ColorId ");
			int num = 0;
			int num2 = 0;
			DataRow dataRow3 = default(DataRow);
			double num3 = default(double);
			double num4 = default(double);
			int num5 = default(int);
			string value = default(string);
			foreach (DataRow row2 in DTProductData.Rows)
			{
				if (Conversions.ToBoolean((!Conversions.ToBoolean((num2 != 0 && num != 0) ? true : false) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num, row2["ColorId"], TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num2, row2["shopId"], TextCompare: false)))) ? ((object)false) : ((object)true)))
				{
					dataRow3["Total Sizes"] = num3;
					dataRow3["Sales"] = num4;
					dataRow3["Action"] = "Null";
					dataRow3["Status"] = "Awaited";
					dataRow3["ShopId"] = num2;
					dataRow3["ShopGroupId"] = num5;
					dataRow3["ShopCode"] = value;
					dataTable.Rows.Add(dataRow3);
					dataRow3 = dataTable.NewRow();
					num3 = 0.0;
					num4 = 0.0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num2, row2["shopid"], TextCompare: false))
					{
						dataRow3["Shop"] = RuntimeHelpers.GetObjectValue(row2["shopname"]);
					}
					dataRow3["Colors"] = RuntimeHelpers.GetObjectValue(row2["ColorName"]);
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["stock"])))
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							DBNull.Value
						}, null, null);
					}
					else
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"])))
						}, null, null);
						num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"]))));
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Sales"])))
					{
						num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, row2["Sales"]));
					}
				}
				else if ((num2 == 0) & (num == 0))
				{
					dataRow3 = dataTable.NewRow();
					dataRow3["Shop"] = RuntimeHelpers.GetObjectValue(row2["shopname"]);
					dataRow3["Colors"] = RuntimeHelpers.GetObjectValue(row2["ColorName"]);
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["stock"])))
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							DBNull.Value
						}, null, null);
					}
					else
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"])))
						}, null, null);
						num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"]))));
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Sales"])))
					{
						num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, row2["Sales"]));
					}
				}
				else if ((((num2 != 0) & (num != 0)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num, row2["ColorId"], TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num2, row2["shopId"], TextCompare: false)) ? true : false)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["stock"])))
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							DBNull.Value
						}, null, null);
					}
					else
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"])))
						}, null, null);
						num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"]))));
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Sales"])))
					{
						num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, row2["Sales"]));
					}
				}
				num2 = Conversions.ToInteger(row2["shopId"]);
				num5 = Conversions.ToInteger(row2["ShopGroupId"]);
				num = Conversions.ToInteger(row2["ColorId"]);
				value = Conversions.ToString(row2["shopcode"]);
			}
			dataRow3["Total Sizes"] = num3;
			dataRow3["Sales"] = num4;
			dataRow3["ShopId"] = num2;
			dataRow3["ShopGroupId"] = num5;
			dataRow3["ShopCode"] = value;
			dataRow3["Action"] = "Null";
			dataRow3["Status"] = "Awaited";
			dataTable.Rows.Add(dataRow3);
			foreach (DataRow row3 in dataTable.Rows)
			{
				foreach (DataRow row4 in productSizes.Rows)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(row3, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row4["SizeCode"]) }, null, null, null))) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(NewLateBinding.LateGet(row3, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row4["SizeCode"]) }, null, null, null), 1, TextCompare: false))
					{
						NewLateBinding.LateSet(row3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row4["SizeCode"]),
							DBNull.Value
						}, null, null);
					}
				}
			}
			dataTable.AcceptChanges();
			grdProductStockDtl.DataSource = dataTable;
			grdProductStockDtl.RetrieveStructure();
			ApplyGridSettings();
			lblSelectedProductName.Text = lstRankedProducts.ListItem.Text.ToString();
			lblSelectedProductName2.Text = lstRankedProducts.ListItem.Text.ToString();
			DataTable productColors = GetProductColors(Conversions.ToInteger(lstRankedProducts.ListItem.SelectedValue.ToString()));
			DataRow dataRow5 = productColors.NewRow();
			dataRow5["ColorCode"] = "00";
			dataRow5["ColorName"] = "---Select any color---";
			productColors.Rows.InsertAt(dataRow5, 0);
			productColors.AcceptChanges();
			cboColorSelected.DisplayMember = "ColorName";
			cboColorSelected.ValueMember = "ColorCode";
			cboColorSelected.DataSource = productColors;
			blnSelectedColorApplied = false;
			btnProcess.Enabled = true;
			strColorSelected = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillDataTables()
	{
		try
		{
			DTActionsOnProducts = new DataTable();
			DTActionsOnProducts.Columns.Add(new DataColumn("PId", typeof(int)));
			DTActionsOnProducts.Columns.Add(new DataColumn("PText", typeof(string)));
			DataRow dataRow = DTActionsOnProducts.NewRow();
			dataRow["PId"] = 0;
			dataRow["PText"] = EnumProductActions.Null.ToString();
			DTActionsOnProducts.Rows.Add(dataRow);
			dataRow = DTActionsOnProducts.NewRow();
			dataRow["PId"] = 1;
			dataRow["PText"] = EnumProductActions.Dispatch.ToString();
			DTActionsOnProducts.Rows.Add(dataRow);
			dataRow = DTActionsOnProducts.NewRow();
			dataRow["PId"] = 2;
			dataRow["PText"] = EnumProductActions.Receive.ToString();
			DTActionsOnProducts.Rows.Add(dataRow);
			DTActionsOnProducts.AcceptChanges();
			DTActionStatus = new DataTable();
			DTActionStatus.Columns.Add(new DataColumn("Id", typeof(int)));
			DTActionStatus.Columns.Add(new DataColumn("Text", typeof(string)));
			dataRow = DTActionStatus.NewRow();
			dataRow["Id"] = 0;
			dataRow["Text"] = "Awaited";
			DTActionStatus.Rows.Add(dataRow);
			dataRow = DTActionStatus.NewRow();
			dataRow["Id"] = 1;
			dataRow["Text"] = "In Progress";
			DTActionStatus.Rows.Add(dataRow);
			dataRow = DTActionStatus.NewRow();
			dataRow["Id"] = 2;
			dataRow["Text"] = "OK";
			DTActionStatus.Rows.Add(dataRow);
			DTActionStatus.AcceptChanges();
			DTProcessProductColors = new DataTable();
			DTProcessProductColors.Columns.Add(new DataColumn("ItemId", typeof(int)));
			DTProcessProductColors.Columns.Add(new DataColumn("ItemText", typeof(string)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTotalReceiveShops.Text.ToString(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_ReceiveShopCount"));
					return;
				}
				DataTable dataTable = new DataTable();
				int num = 0;
				dataTable = (DataTable)grdProductStockDtl.DataSource;
				foreach (DataRow row in dataTable.Rows)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["shop"])) && row["shop"].ToString().Length > 0)
					{
						num++;
					}
				}
				if (Convert.ToInt64(txtTotalReceiveShops.Text) >= num)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_ReceiveShopValidation"));
					txtTotalReceiveShops.Focus();
					return;
				}
				strExpression = " ShopGroupId<>1";
				strOrder = "";
				DataRow[] array = dataTable.Select(strExpression, strOrder);
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add(new DataColumn("Shop", typeof(string)));
				dataTable2.Columns.Add(new DataColumn("Sales", typeof(decimal)));
				decimal num2 = 0m;
				int num3 = 0;
				strPrevShop = "";
				intCounter = 0;
				DataRow[] array2 = array;
				DataRow dataRow3 = default(DataRow);
				foreach (DataRow dataRow2 in array2)
				{
					if ((intCounter == 0) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Shop"])) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPrevShop, dataRow2["Shop"].ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow2["Shop"].ToString(), "", TextCompare: false) == 0))
					{
						if (intCounter == 0)
						{
							dataRow3 = dataTable2.NewRow();
						}
						num2 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, dataRow2["Sales"]));
						strPrevShop = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Shop"])), strPrevShop, RuntimeHelpers.GetObjectValue(dataRow2["Shop"])));
					}
					else if ((intCounter > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPrevShop, dataRow2["Shop"].ToString(), TextCompare: false) != 0) ? true : false)
					{
						dataRow3["Sales"] = num2;
						dataRow3["Shop"] = strPrevShop;
						dataTable2.Rows.Add(dataRow3);
						num3++;
						dataRow3 = dataTable2.NewRow();
						strPrevShop = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Shop"])), strPrevShop, RuntimeHelpers.GetObjectValue(dataRow2["Shop"])));
						num2 = Conversions.ToDecimal(dataRow2["Sales"]);
					}
					intCounter++;
				}
				if (num3 != 0)
				{
					dataRow3["Sales"] = num2;
					dataRow3["Shop"] = strPrevShop;
					dataTable2.Rows.Add(dataRow3);
				}
				dataTable2 = SortDataTable(dataTable2, "Sales", OrderByAsc: false);
				dataTable2.AcceptChanges();
				intCounter = 0;
				bool flag = false;
				strPrevShop = string.Empty;
				num3 = 0;
				foreach (DataRow row2 in dataTable2.Rows)
				{
					if (num3 >= Conversions.ToInteger(txtTotalReceiveShops.Text))
					{
						continue;
					}
					foreach (DataRow row3 in dataTable.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3["ShopGroupId"], 1, TextCompare: false))
						{
							continue;
						}
						if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3["Shop"])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPrevShop, "", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(strPrevShop, row3["Shop"], TextCompare: false)) ? true : false)
						{
							flag = false;
							if (num3 >= Convert.ToInt64(txtTotalReceiveShops.Text))
							{
								break;
							}
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3["Shop"])))
						{
							if (flag)
							{
								row3["Action"] = 2;
							}
							continue;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3["Shop"], "", TextCompare: false))
						{
							if (flag)
							{
								row3["Action"] = 2;
							}
							continue;
						}
						strPrevShop = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3["Shop"])), strPrevShop, RuntimeHelpers.GetObjectValue(row3["Shop"])));
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Shop"], row3["Shop"], TextCompare: false))
						{
							flag = true;
							row3["Action"] = 2;
							num3++;
						}
					}
				}
				dataTable.AcceptChanges();
				foreach (DataRow row4 in dataTable.Rows)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row4["Action"], "Null", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row4["ShopGroupId"], 1, TextCompare: false)) ? true : false)
					{
						row4["Action"] = 1;
					}
				}
				dataTable.AcceptChanges();
				grdProductStockDtl.Refetch();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnProcess_Click(object sender, EventArgs e)
	{
		try
		{
			if (!blnSelectedColorApplied & (cboColorSelected.SelectedIndex > 0))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_ColorValidation"));
				cboColorSelected.SelectedIndex = 0;
				return;
			}
			if (!blnInitialStep)
			{
				if ((!blnSelectedColorApplied && !blnProductWiseStockShuff) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_ColorWiseShufeling"));
					return;
				}
				if ((blnSelectedColorApplied && blnProductWiseStockShuff) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_ProductWiseShufeling"));
					return;
				}
			}
			else if (!blnSelectedColorApplied)
			{
				blnProductWiseStockShuff = true;
			}
			else
			{
				blnProductWiseStockShuff = false;
			}
			grdProcessProduct.DataSource = null;
			BindReceiveShops();
			BindShopsWithNullStatus();
			TabStockShuffeling.SelectTab(2);
			btnProcess.Enabled = false;
			btnApplyShopweightage.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void CreateDataTable()
	{
		try
		{
			DTSKUProcessing.Columns.Add("SKU_Id", typeof(long));
			DTSKUProcessing.Columns.Add("SKU_Dispatch_Qty", typeof(long));
			DTSKUProcessing.Columns.Add("SKU_Receive_Qty", typeof(long));
			DTSKUProcessing.Columns.Add("Receive_Shop_Count", typeof(long));
			DTSKUProcessing.Columns.Add("Target_Qty", typeof(long));
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdProductStockDtl.DataSource;
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("Shop", typeof(string));
			dataTable2.Columns.Add("Status", typeof(string));
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Shop"])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Shop"], "", TextCompare: false))
				{
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["Shop"] = RuntimeHelpers.GetObjectValue(row["Shop"]);
					dataRow2["Status"] = RuntimeHelpers.GetObjectValue(row["Action"]);
					dataTable2.Rows.Add(dataRow2);
				}
			}
			dataTable2.AcceptChanges();
			foreach (DataRow row2 in dataTable2.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Status"], EnumProductActions.Receive, TextCompare: false))
				{
					DTSKUProcessing.Columns.Add(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row2["Shop"], " (R)")), typeof(string));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Status"], EnumProductActions.Dispatch, TextCompare: false))
				{
					DTSKUProcessing.Columns.Add(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row2["Shop"], " (D)")), typeof(string));
				}
			}
			DTSKUProcessing.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void BindReceiveShops()
	{
		DataTable dataTable = new DataTable();
		try
		{
			dataTable = (DataTable)grdProductStockDtl.DataSource;
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("ShopId", typeof(int));
			dataTable2.Columns.Add("ShopCode", typeof(string));
			dataTable2.Columns.Add("ShopName", typeof(string));
			dataTable2.Columns.Add("Weightage", typeof(decimal));
			dataTable2.Columns.Add("Percentage", typeof(decimal));
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Shop"])) && ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Shop"], "", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Action"], "Null", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Receive, TextCompare: false)) ? true : false))
				{
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["ShopId"] = RuntimeHelpers.GetObjectValue(row["shopid"]);
					dataRow2["ShopCode"] = RuntimeHelpers.GetObjectValue(row["shopcode"]);
					dataRow2["ShopName"] = RuntimeHelpers.GetObjectValue(row["Shop"]);
					dataRow2["Weightage"] = 1;
					dataTable2.Rows.Add(dataRow2);
				}
			}
			dataTable2.AcceptChanges();
			grdShopsWeightage.DataSource = dataTable2;
			grdShopsWeightage.RetrieveStructure();
			ApplyShopWightageGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BindShopsWithNullStatus()
	{
		DataTable dataTable = new DataTable();
		try
		{
			dataTable = (DataTable)grdProductStockDtl.DataSource;
			DTShopsWithNullSatus = new DataTable();
			DTShopsWithNullSatus.Columns.Add("ShopId", typeof(int));
			DTShopsWithNullSatus.Columns.Add("ShopCode", typeof(string));
			DTShopsWithNullSatus.Columns.Add("ShopName", typeof(string));
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Shop"])) && ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Shop"], "", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Action"], "Null", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Null, TextCompare: false)) ? true : false))
				{
					DataRow dataRow2 = DTShopsWithNullSatus.NewRow();
					dataRow2["ShopId"] = RuntimeHelpers.GetObjectValue(row["shopid"]);
					dataRow2["ShopCode"] = RuntimeHelpers.GetObjectValue(row["shopcode"]);
					dataRow2["ShopName"] = RuntimeHelpers.GetObjectValue(row["Shop"]);
					DTShopsWithNullSatus.Rows.Add(dataRow2);
				}
			}
			DTShopsWithNullSatus.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			int num = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(grdShopsWeightage.GetTotal(grdShopsWeightage.RootTable.Columns[3], AggregateFunction.Sum))));
			dataTable = (DataTable)grdShopsWeightage.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				row["Percentage"] = Math.Round((double)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row["weightage"])) / (double)num * 100.0, 0);
			}
			dataTable.AcceptChanges();
			grdShopsWeightage.DataSource = dataTable;
			grdShopsWeightage.RetrieveStructure();
			ApplyShopWightageGridSettings();
			string[] array = lstShopInfo.SelectedIDs.Split(',');
			DataTable dataTable2 = new DataTable();
			DTProcessingOnProductData = new DataTable();
			string[] array2 = array;
			foreach (string text in array2)
			{
				dataTable2 = ReadProdDetailForEachshop(Conversions.ToInteger(lstRankedProducts.ListItem.SelectedValue.ToString()), " order by Product_Item_ID", Conversions.ToInteger(text), strColorSelected.ToString());
				foreach (DataRow row2 in dataTable2.Rows)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["ShopId"])))
					{
						row2["ShopId"] = text;
						DataRow dataRow3 = ReadShopById(text);
						row2["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRow3["shop_code"]);
						row2["ShopName"] = RuntimeHelpers.GetObjectValue(dataRow3["shop_name"]);
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["stock"])))
					{
						row2["stock"] = 0;
					}
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Product_Item_ID"])))
					{
						DataRow dataRow4 = ReadProductItem(lstRankedProducts.ListItem.SelectedValue.ToString(), row2["Sizeid"].ToString(), row2["ColorId"].ToString());
						row2["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(dataRow4["Product_Item_ID"]);
					}
				}
				dataTable2.AcceptChanges();
				if (DTProcessingOnProductData.Rows.Count > 0)
				{
					DTProcessingOnProductData.Merge(dataTable2);
				}
				else
				{
					DTProcessingOnProductData = dataTable2;
				}
			}
			strExpression = "";
			strOrder = " Product_item_Id asc";
			DataRow[] array3 = DTProcessingOnProductData.Select(strExpression, strOrder);
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add(new DataColumn("shopid", typeof(int)));
			dataTable3.Columns.Add(new DataColumn("ShopGroupId", typeof(int)));
			dataTable3.Columns.Add(new DataColumn("shopname", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("shopcode", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("ColorId", typeof(int)));
			dataTable3.Columns.Add(new DataColumn("ColorName", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("ColorCode", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("SizeId", typeof(int)));
			dataTable3.Columns.Add(new DataColumn("SizeCode", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("SizeName", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("ProductId", typeof(int)));
			dataTable3.Columns.Add(new DataColumn("ProductCode", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("ProductName", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("stock", typeof(long)));
			dataTable3.Columns.Add(new DataColumn("Action", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("status", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("sales", typeof(int)));
			dataTable3.Columns.Add(new DataColumn("Product_Item_ID", typeof(int)));
			DataRow[] array4 = array3;
			foreach (DataRow dataRow5 in array4)
			{
				DataRow dataRow6 = dataTable3.NewRow();
				dataRow6["shopid"] = RuntimeHelpers.GetObjectValue(dataRow5["shopid"]);
				dataRow6["ShopGroupId"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow5["ShopGroupId"])), 0, RuntimeHelpers.GetObjectValue(dataRow5["ShopGroupId"])));
				dataRow6["shopname"] = RuntimeHelpers.GetObjectValue(dataRow5["shopname"]);
				dataRow6["shopcode"] = RuntimeHelpers.GetObjectValue(dataRow5["shopcode"]);
				dataRow6["ColorId"] = RuntimeHelpers.GetObjectValue(dataRow5["ColorId"]);
				dataRow6["ColorName"] = RuntimeHelpers.GetObjectValue(dataRow5["ColorName"]);
				dataRow6["ColorCode"] = RuntimeHelpers.GetObjectValue(dataRow5["ColorCode"]);
				dataRow6["SizeId"] = RuntimeHelpers.GetObjectValue(dataRow5["SizeId"]);
				dataRow6["SizeCode"] = RuntimeHelpers.GetObjectValue(dataRow5["SizeCode"]);
				dataRow6["SizeName"] = RuntimeHelpers.GetObjectValue(dataRow5["SizeName"]);
				dataRow6["ProductId"] = RuntimeHelpers.GetObjectValue(dataRow5["ProductId"]);
				dataRow6["ProductCode"] = RuntimeHelpers.GetObjectValue(dataRow5["ProductCode"]);
				dataRow6["ProductName"] = RuntimeHelpers.GetObjectValue(dataRow5["ProductName"]);
				dataRow6["stock"] = RuntimeHelpers.GetObjectValue(dataRow5["stock"]);
				dataRow6["Action"] = RuntimeHelpers.GetObjectValue(dataRow5["Action"]);
				dataRow6["status"] = RuntimeHelpers.GetObjectValue(dataRow5["status"]);
				dataRow6["sales"] = RuntimeHelpers.GetObjectValue(dataRow5["sales"]);
				dataRow6["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(dataRow5["Product_Item_ID"]);
				dataTable3.Rows.Add(dataRow6);
			}
			dataTable3.AcceptChanges();
			DTProcessingOnProductData = null;
			DTProcessingOnProductData = dataTable3;
			SetShopAction(dataTable);
			RemoveNullActionSKUs();
			DataTable DTProcessing = default(DataTable);
			ReturnProcessingStructure(DTProcessingOnProductData, ref DTProcessing);
			if (DtDispacthShopWithStock.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_InvalidDispatchShop"));
				return;
			}
			SetProcessingAsByShopPriority(ref DTProcessing);
			PopulateInitialDataOfProcessing(ref DTProcessing);
			btnApplyShopweightage.Enabled = false;
			btnFillReceiveShops.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetShopAction(DataTable dtSKUsDtl)
	{
		try
		{
			bool flag = false;
			foreach (DataRow row in DTProcessingOnProductData.Rows)
			{
				flag = false;
				foreach (DataRow row2 in dtSKUsDtl.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["shopid"].ToString(), row["shopid"].ToString(), TextCompare: false) == 0)
					{
						row["Action"] = EnumProductActions.Receive;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					row["Action"] = EnumProductActions.Dispatch;
				}
			}
			DTProcessingOnProductData.AcceptChanges();
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdProductStockDtl.DataSource;
			List<DataRow> list = new List<DataRow>();
			strExpression = " Action='Null' or Action=0";
			strOrder = " ShopId Asc";
			DataRow[] drCollection = dataTable.Select(strExpression, "");
			foreach (DataRow row3 in DTProcessingOnProductData.Rows)
			{
				if (RowExistsInNullCollection(drCollection, Conversions.ToInteger(row3["shopId"])))
				{
					list.Add(row3);
				}
			}
			DTProcessingOnProductData.AcceptChanges();
			foreach (DataRow item in list)
			{
				DTProcessingOnProductData.Rows.Remove(item);
			}
			DTProcessingOnProductData.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool RowExistsInNullCollection(DataRow[] DrCollection, int ShopId)
	{
		bool result = default(bool);
		try
		{
			foreach (DataRow dataRow in DrCollection)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["ShopId"], ShopId, TextCompare: false))
				{
					result = true;
					return result;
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

	private void RemoveNullActionSKUs()
	{
		try
		{
			bool flag = false;
			List<DataRow> list = new List<DataRow>();
			foreach (DataRow row in DTProcessingOnProductData.Rows)
			{
				flag = false;
				foreach (DataRow row2 in DTShopsWithNullSatus.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["shopid"].ToString(), row["shopid"].ToString(), TextCompare: false) == 0)
					{
						list.Add(row);
						break;
					}
				}
			}
			foreach (DataRow item in list)
			{
				DTProcessingOnProductData.Rows.Remove(item);
			}
			DTProcessingOnProductData.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ReturnProcessingStructure(DataTable dtSKUsDtl, ref DataTable DTProcessing)
	{
		try
		{
			DTProcessing = new DataTable();
			DTProcessing.Columns.Add(new DataColumn("SKU_Id", typeof(long)));
			DTProcessing.Columns.Add(new DataColumn("SKU_Code", typeof(string)));
			DTProcessing.Columns.Add(new DataColumn("Product_Id", typeof(int)));
			DTProcessing.Columns.Add(new DataColumn("Product_Code", typeof(string)));
			DTProcessing.Columns.Add(new DataColumn("Product_Name", typeof(string)));
			DTProcessing.Columns.Add(new DataColumn("Disp_Qty", typeof(int)));
			DTProcessing.Columns.Add(new DataColumn("Rec_Qty", typeof(int)));
			DTProcessing.Columns.Add(new DataColumn("Rec_Count", typeof(int)));
			foreach (DataRow row in dtSKUsDtl.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Receive.ToString(), TextCompare: false) && !DTProcessing.Columns.Contains(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["shopcode"], "*Rec"))))
				{
					DTProcessing.Columns.Add(new DataColumn(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["shopcode"], "*Rec")), typeof(int)));
					DTProcessing.Columns.Add(new DataColumn(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["shopcode"], "*QtyRec")), typeof(int)));
				}
			}
			BuildListOfEachDispacthShopWithStock(dtSKUsDtl);
			foreach (DataRow row2 in dtSKUsDtl.Rows)
			{
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2["Action"], EnumProductActions.Dispatch.ToString(), TextCompare: false), IsValidDispacthShop(Conversions.ToInteger(row2["shopId"])))) && !DTProcessing.Columns.Contains(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row2["shopcode"], "*Dis"))))
				{
					DTProcessing.Columns.Add(new DataColumn(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row2["shopcode"], "*Dis")), typeof(int)));
				}
			}
			DTProcessing.AcceptChanges();
			DataTable dataTable = ReadDisptachShops(DTProcessing);
			DataTable dataTable2 = ReadReceiveShops(DTProcessing);
			foreach (DataRow row3 in dataTable2.Rows)
			{
				foreach (DataRow row4 in dataTable.Rows)
				{
					if (!DTProcessing.Columns.Contains(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row4["ShopCode"], "*"), row3["ShopCode"]), "*QtyToBeRec"))))
					{
						DTProcessing.Columns.Add(new DataColumn(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row4["ShopCode"], "*"), row3["ShopCode"]), "*QtyToBeRec")), typeof(int)));
					}
				}
			}
			DTProcessing.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetProcessingAsByShopPriority(ref DataTable DTProcessing)
	{
		checked
		{
			try
			{
				if (cboShopPriority.SelectedIndex <= 0)
				{
					return;
				}
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				dataTable = sTROneToManyDAL.GetShop_ShopPriority(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType, ModUtlVariables.gObjUserInfo.UserID, 1, cboShopPriority.Text);
				dataTable2 = (DataTable)grdShopsWeightage.DataSource;
				if (dataTable2.Rows.Count < 2 || dataTable.Rows.Count < 2)
				{
					return;
				}
				bool flag = false;
				List<DataRow> list = new List<DataRow>();
				foreach (DataRow row in dataTable.Rows)
				{
					flag = false;
					foreach (DataRow row2 in dataTable2.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["shopcode"], row["shop code"], TextCompare: false))
						{
							flag = true;
						}
					}
					if (!flag)
					{
						list.Add(row);
					}
				}
				foreach (DataRow item in list)
				{
					dataTable.Rows.Remove(item);
				}
				dataTable.AcceptChanges();
				DataTable dataTable3 = new DataTable();
				dataTable3.Columns.Add(new DataColumn("ColName", typeof(string)));
				dataTable3.Columns.Add(new DataColumn("ColIndex", typeof(int)));
				foreach (DataRow row3 in dataTable.Rows)
				{
					num2++;
					foreach (DataColumn column in DTProcessing.Columns)
					{
						if (num3 > 0)
						{
							DataRow dataRow4 = dataTable3.NewRow();
							dataRow4["ColName"] = column.ColumnName.ToString();
							dataRow4["ColIndex"] = num3;
							dataTable3.Rows.Add(dataRow4);
							num2++;
							num3 = 0;
						}
						if (column.ColumnName.Contains("*Rec") && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3["shop code"], Strings.Left(column.ColumnName.ToString(), column.ColumnName.ToString().IndexOf("*")), TextCompare: false) && num2 != column.Ordinal - 7)
						{
							DataRow dataRow4 = dataTable3.NewRow();
							dataRow4["ColName"] = column.ColumnName.ToString();
							dataRow4["ColIndex"] = 7 + num2;
							dataTable3.Rows.Add(dataRow4);
							num3 = 7 + num2 + 1;
						}
					}
				}
				foreach (DataRow row4 in dataTable3.Rows)
				{
					object instance = NewLateBinding.LateGet(DTProcessing.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row4["ColName"]) }, null, null, null);
					object[] array = new object[1];
					DataRow dataRow6 = row4;
					string columnName = "ColIndex";
					array[0] = RuntimeHelpers.GetObjectValue(dataRow6[columnName]);
					object[] array2 = array;
					bool[] array3 = new bool[1] { true };
					NewLateBinding.LateCall(instance, null, "setordinal", array2, null, null, array3, IgnoreReturn: true);
					if (array3[0])
					{
						dataRow6[columnName] = RuntimeHelpers.GetObjectValue(array2[0]);
					}
				}
				DTProcessing.AcceptChanges();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void PopulateInitialDataOfProcessing(ref DataTable DTProcessing)
	{
		int num = 0;
		string value = "";
		checked
		{
			try
			{
				decimal num2 = 0m;
				decimal num3 = 0m;
				DataTable dataTable = (DataTable)grdShopsWeightage.DataSource;
				int count = dataTable.Rows.Count;
				int num4 = default(int);
				string value2 = default(string);
				string value3 = default(string);
				DataRow dataRow2 = default(DataRow);
				foreach (DataRow row in DTProcessingOnProductData.Rows)
				{
					if (num == 0)
					{
						dataRow2 = DTProcessing.NewRow();
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Dispatch.ToString(), TextCompare: false))
						{
							num2 = Conversions.ToDecimal(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["stock"])), 0, RuntimeHelpers.GetObjectValue(row["stock"])));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Receive.ToString(), TextCompare: false))
						{
							num3 = Conversions.ToDecimal(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["stock"])), 0, RuntimeHelpers.GetObjectValue(row["stock"])));
						}
					}
					else if ((num != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num, row["Product_Item_Id"], TextCompare: false)) ? true : false)
					{
						dataRow2["SKU_Id"] = num;
						dataRow2["SKU_Code"] = value;
						dataRow2["Disp_Qty"] = num2;
						dataRow2["Rec_Qty"] = num3;
						dataRow2["Rec_Count"] = count;
						dataRow2["Product_Id"] = num4;
						dataRow2["Product_Code"] = value2;
						dataRow2["Product_Name"] = value3;
						if (decimal.Compare(num2, 0m) > 0)
						{
							DTProcessing.Rows.Add(dataRow2);
						}
						dataRow2 = DTProcessing.NewRow();
						num2 = 0m;
						num3 = 0m;
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Dispatch.ToString(), TextCompare: false))
						{
							num2 = Conversions.ToDecimal(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["stock"])), 0, RuntimeHelpers.GetObjectValue(row["stock"])));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Receive.ToString(), TextCompare: false))
						{
							num3 = Conversions.ToDecimal(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["stock"])), 0, RuntimeHelpers.GetObjectValue(row["stock"])));
						}
					}
					else if ((num != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num, row["Product_Item_Id"], TextCompare: false)) ? true : false)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Dispatch.ToString(), TextCompare: false))
						{
							num2 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["stock"])), 0, RuntimeHelpers.GetObjectValue(row["stock"]))));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Receive.ToString(), TextCompare: false))
						{
							num3 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["stock"])), 0, RuntimeHelpers.GetObjectValue(row["stock"]))));
						}
					}
					num = Conversions.ToInteger(row["Product_Item_Id"]);
					value = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["Sizecode"], "-"), row["colorcode"]));
					num4 = Conversions.ToInteger(row["ProductId"]);
					value2 = Conversions.ToString(row["ProductCode"]);
					value3 = Conversions.ToString(row["ProductName"]);
				}
				dataRow2 = DTProcessing.NewRow();
				dataRow2["SKU_Id"] = num;
				dataRow2["SKU_Code"] = value;
				dataRow2["Disp_Qty"] = num2;
				dataRow2["Rec_Qty"] = num3;
				dataRow2["Rec_Count"] = count;
				dataRow2["Product_Id"] = num4;
				dataRow2["Product_Code"] = value2;
				dataRow2["Product_Name"] = value3;
				DTProcessing.Rows.Add(dataRow2);
				DTProcessing.AcceptChanges();
				long num5 = 0L;
				long num6 = 0L;
				int num7 = 0;
				foreach (DataRow row2 in DTProcessing.Rows)
				{
					num5 = 0L;
					num7 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2["Disp_Qty"]));
					foreach (DataColumn column in DTProcessing.Columns)
					{
						if (column.ToString().Contains("*Dis"))
						{
							row2[column.ColumnName.ToString()] = ReadDisptachOrReceiptValue(Strings.Left(column.ColumnName.ToString(), column.ColumnName.ToString().IndexOf("*")), (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2["SKU_Id"])));
						}
						else if (column.ColumnName.Contains("*Rec"))
						{
							row2[column.ColumnName.ToString()] = ReadDisptachOrReceiptValue(Strings.Left(column.ColumnName.ToString(), column.ColumnName.ToString().IndexOf("*")), (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2["SKU_Id"])));
						}
						else if (column.ColumnName.Contains("*QtyRec"))
						{
							num6 = ReadTargetDispatchQtyForShop(Strings.Left(column.ColumnName.ToString(), column.ColumnName.ToString().IndexOf("*")), new decimal(num7), Conversions.ToInteger(row2[column.Ordinal - 1]), (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2["SKU_Id"])));
							row2[column.ColumnName.ToString()] = num6;
							num5 += num6;
						}
					}
					int num8 = 0;
					while (num7 - num5 > 0)
					{
						num8++;
						foreach (DataColumn column2 in DTProcessing.Columns)
						{
							if (column2.ColumnName.Contains("*QtyRec"))
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[column2.Ordinal - 1])))
								{
									row2[column2.Ordinal - 1] = 0;
								}
								if (Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2[column2.Ordinal - 1])) + Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2[column2.Ordinal])) < num8)
								{
									row2[column2.ColumnName.ToString()] = Convert.ToInt64(RuntimeHelpers.GetObjectValue(row2[column2.ColumnName.ToString()])) + 1;
									num5++;
								}
							}
							if (num7 - num5 == 0)
							{
								break;
							}
						}
					}
				}
				DataTable dataTable2 = ReadDisptachShops(DTProcessing);
				DataTable dataTable3 = ReadReceiveShops(DTProcessing);
				foreach (DataRow row3 in DTProcessing.Rows)
				{
					foreach (DataRow row4 in dataTable2.Rows)
					{
						num5 = 0L;
						num7 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(row3, null, "Item", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row4["ShopCode"], "*Dis") }, null, null, null)));
						foreach (DataRow row5 in dataTable3.Rows)
						{
							num6 = ReadTargetDispatchQtyForShop(Conversions.ToString(row5["ShopCode"]), new decimal(num7), Conversions.ToInteger(NewLateBinding.LateGet(row3, null, "Item", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row5["ShopCode"], "*Rec") }, null, null, null)), Conversions.ToInteger(row3["SKU_ID"]));
							NewLateBinding.LateSet(row3, null, "Item", new object[2]
							{
								Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row4["ShopCode"], "*"), row5["ShopCode"]), "*"), "QtyToBeRec"),
								num6
							}, null, null);
							num5 += num6;
						}
						int num9 = 0;
						while (num7 - num5 > 0)
						{
							num9++;
							foreach (DataColumn column3 in DTProcessing.Columns)
							{
								if ((column3.ColumnName.Contains(Conversions.ToString(row4["ShopCode"])) && column3.ColumnName.Contains("*QtyToBeRec")) ? true : false)
								{
									if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3[column3.ColumnName.ToString()])))
									{
										row3[column3.ColumnName.ToString()] = 0;
									}
									if (Convert.ToInt64(RuntimeHelpers.GetObjectValue(row3[column3.ColumnName.ToString().Split('*')[1] + "*Rec"])) + Convert.ToInt64(RuntimeHelpers.GetObjectValue(row3[column3.ColumnName.ToString()])) < num9)
									{
										row3[column3.ColumnName.ToString()] = Convert.ToInt64(RuntimeHelpers.GetObjectValue(row3[column3.ColumnName.ToString()])) + 1;
										num5++;
									}
								}
								if (num7 - num5 == 0)
								{
									break;
								}
							}
						}
					}
				}
				DTProcessing.AcceptChanges();
				grdProcessProduct.DataSource = DTProcessing;
				grdProcessProduct.RetrieveStructure();
				ApplyDataProcessingGridSettings();
				chkShowTargetReceiveQtyCols.Checked = true;
				chkDispatchQty.Checked = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private int QtyAssignedToRecShop(string DispShop, DataRow dr)
	{
		int num = 0;
		try
		{
			foreach (DataColumn column in dr.Table.Columns)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dr[column.ColumnName.ToString()])) && column.ColumnName.ToString().Contains(DispShop + "*QtyToBeRec"))
				{
					num = checked((int)(num + Convert.ToInt64(RuntimeHelpers.GetObjectValue(dr[column.ColumnName.ToString()]))));
				}
			}
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private int CalculateTargetReceiveQty(int SKUId, int ShopId)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			DataRow[] array = DTProcessingOnProductData.Select("  Product_item_id=" + Conversions.ToString(SKUId) + " and Action='" + EnumProductActions.Dispatch.ToString() + "'", "");
			DataRow[] array2 = array;
			foreach (DataRow dataRow in array2)
			{
				num = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["stock"])), 0, RuntimeHelpers.GetObjectValue(dataRow["stock"]))));
			}
			DataTable dataTable = (DataTable)grdShopsWeightage.DataSource;
			int num3 = default(int);
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["shopid"], ShopId, TextCompare: false))
				{
					num3 = Conversions.ToInteger(row["Percentage"]);
					break;
				}
			}
			return checked((int)Math.Round(Math.Round((double)(num3 * num) / 100.0, 0)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private decimal ReadDisptachOrReceiptValue(string ShopCode, int SKUId)
	{
		try
		{
			DataRow[] array = DTProcessingOnProductData.Select(" shopcode='" + ShopCode + "' and product_item_id='" + Conversions.ToString(SKUId) + "'");
			DataRow[] array2 = array;
			decimal result = default(decimal);
			foreach (DataRow dataRow in array2)
			{
				result = Conversions.ToDecimal(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["stock"])), 0, RuntimeHelpers.GetObjectValue(dataRow["stock"])));
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private long ReadTargetDispatchQtyForShop(string ShopCode, decimal NetDispatchQty, int CurrentStockofThisShop, int SKUId)
	{
		try
		{
			DataTable dataTable = (DataTable)grdShopsWeightage.DataSource;
			DataRow[] array = dataTable.Select(" ShopCode='" + ShopCode + "'");
			DataRow[] array2 = array;
			decimal d = default(decimal);
			foreach (DataRow dataRow in array2)
			{
				d = Conversions.ToDecimal(dataRow["percentage"]);
			}
			int num = 0;
			DataRow[] array3 = DTProcessingOnProductData.Select(" shopcode<>'" + ShopCode + "' and product_item_id='" + Conversions.ToString(SKUId) + "'");
			DataRow[] array4 = array3;
			foreach (DataRow dataRow2 in array4)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["ShopId"], dataRow2["ShopId"], TextCompare: false))
					{
						num = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["stock"])), 0, RuntimeHelpers.GetObjectValue(dataRow2["stock"])), Math.Ceiling(decimal.Divide(decimal.Multiply(d, NetDispatchQty), 100m)), TextCompare: false)) ? Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["stock"])), 0, RuntimeHelpers.GetObjectValue(dataRow2["stock"])))) : Convert.ToInt32(decimal.Add(new decimal(num), Math.Ceiling(decimal.Divide(decimal.Multiply(d, NetDispatchQty), 100m)))));
					}
				}
			}
			long num2 = Convert.ToInt64(Math.Floor(decimal.Divide(decimal.Multiply(d, decimal.Add(NetDispatchQty, new decimal(num))), 100m)));
			if (decimal.Compare(decimal.Subtract(new decimal(num2), Math.Ceiling(decimal.Divide(decimal.Multiply(d, NetDispatchQty), 100m))), 0m) < 0)
			{
				return num2;
			}
			return Convert.ToInt64(decimal.Subtract(new decimal(num2), Math.Ceiling(decimal.Divide(decimal.Multiply(d, NetDispatchQty), 100m))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		string text = "";
		try
		{
			DataTable dataTable3 = (DataTable)grdProcessProduct.DataSource;
			PvtStrDispReceiveShopToBeRemove = string.Empty;
			DataTable changes = dataTable3.GetChanges();
			dataTable3.AcceptChanges();
			if ((changes != null && changes.Rows.Count > 0) ? true : false)
			{
				TrackDispatchFromTo(dataTable3, changes);
				return;
			}
			dataTable = ReadDisptachShops();
			dataTable2 = ReadReceiveShops();
			AddDataForSTR(dataTable, dataTable2);
			ReadResultantDispReceiveShops(dataTable, dataTable2);
			grdUnProcessedSTRShops.DataSource = DtResultantDispatchRecShops;
			grdUnProcessedSTRShops.RetrieveStructure();
			ApplyResultantShopGridSettings();
			btnFillReceiveShops.Enabled = false;
			btnRemoveProduct_Click(null, null);
			blnInitialStep = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void TrackDispatchFromTo(DataTable DTProcessing, DataTable DTProcessingEdited)
	{
		checked
		{
			try
			{
				foreach (DataRow row in DTProcessing.Rows)
				{
					if (!ValueExistInDataTable(DTProcessingEdited, "SKU_Id", Conversions.ToString(row["SKU_Id"])))
					{
						continue;
					}
					foreach (DataColumn column in DTProcessing.Columns)
					{
						if (!column.ColumnName.Contains("*QtyRec"))
						{
							continue;
						}
						long num = Conversions.ToLong(row[column.ColumnName]);
						string text = Strings.Left(column.ColumnName, Strings.InStr(column.ColumnName, "*") - 1);
						long num2 = 0L;
						foreach (DataColumn column2 in DTProcessing.Columns)
						{
							if ((column2.ColumnName.Contains(text + "*QtyToBeRec") && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[Strings.Left(column2.ColumnName, Strings.InStr(column2.ColumnName, "*") - 1) + "*Dis"], 0, TextCompare: false)) ? true : false)
							{
								long num3 = Conversions.ToLong(row[column2.ColumnName]);
								long num4 = num - num3;
								if (num4 != 0)
								{
									row[column2.ColumnName] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row[column2.ColumnName], num4);
									num2 += num4 * -1;
									num4 = 0L;
								}
							}
						}
					}
				}
				DTProcessing.AcceptChanges();
				grdProcessProduct.DataSource = DTProcessing;
				grdProcessProduct.RetrieveStructure();
				ApplyDataProcessingGridSettings();
				chkShowTargetReceiveQtyCols.Checked = true;
				chkDispatchQty.Checked = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private bool ValueExistInDataTable(DataTable DTEdited, string ColumnsName, string Value)
	{
		try
		{
			foreach (DataRow row in DTEdited.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[ColumnsName.ToString()], Value, TextCompare: false))
				{
					return true;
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

	private void chkShowTargetReceiveQtyCols_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdProcessProduct.DataSource == null)
			{
				return;
			}
			foreach (GridEXColumn column in grdProcessProduct.RootTable.Columns)
			{
				if (column.DataMember.ToString().Contains("*QtyRec"))
				{
					column.Visible = chkShowTargetReceiveQtyCols.Checked;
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

	private void chkDispatchQty_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdProcessProduct.DataSource == null)
			{
				return;
			}
			foreach (GridEXColumn column in grdProcessProduct.RootTable.Columns)
			{
				if (column.DataMember.ToString().Contains("*Dis"))
				{
					column.Visible = chkDispatchQty.Checked;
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

	private void grdProcessProduct_UpdatingRecord(object sender, CancelEventArgs e)
	{
		try
		{
			int num = 0;
			int num2 = 0;
			int rowIndex = grdProcessProduct.CurrentRow.RowIndex;
			int index = default(int);
			if (grdProcessProduct.Row != -1)
			{
				foreach (GridEXColumn column in grdProcessProduct.RootTable.Columns)
				{
					if (column.DataMember.ToString().Contains("*Dis"))
					{
						num2 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, grdProcessProduct.GetValue(column.Index)));
					}
					else if (column.DataMember.ToString().Contains("*QtyRec"))
					{
						num = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, grdProcessProduct.GetValue(column.Index)));
						index = column.Index;
					}
				}
			}
			if (num2 != num)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_TargetRecQty"));
				grdProcessProduct.Focus();
				grdProcessProduct.Col = index;
				grdProcessProduct.Row = rowIndex;
				e.Cancel = true;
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

	private DataTable ReadDisptachShops(DataTable DT = null)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		try
		{
			dataTable2.Columns.Add(new DataColumn("ShopCode", typeof(string)));
			dataTable = ((grdProcessProduct.DataSource == null) ? DT : ((DataTable)grdProcessProduct.DataSource));
			foreach (DataColumn column in dataTable.Columns)
			{
				if (column.ToString().Contains("*Dis"))
				{
					DataRow dataRow = dataTable2.NewRow();
					dataRow["ShopCode"] = Strings.Left(column.ColumnName.ToString(), column.ColumnName.ToString().IndexOf("*"));
					dataTable2.Rows.Add(dataRow);
				}
			}
			return dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable ReadFinalDisptachShops(DataTable DT = null)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		try
		{
			dataTable2.Columns.Add(new DataColumn("ShopCode", typeof(string)));
			dataTable = ((grdProcessProduct.DataSource == null) ? DT : ((DataTable)grdProcessProduct.DataSource));
			foreach (DataColumn column in dataTable.Columns)
			{
				if (column.ColumnName.Contains("*QtyToBeRec"))
				{
					Strings.Left(column.ColumnName, checked(Strings.InStr(column.ColumnName, "*") - 1));
				}
				if (column.ToString().Contains("*Dis"))
				{
					DataRow dataRow = dataTable2.NewRow();
					dataRow["ShopCode"] = Strings.Left(column.ColumnName.ToString(), column.ColumnName.ToString().IndexOf("*"));
					dataTable2.Rows.Add(dataRow);
				}
			}
			return dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable ReadReceiveShops(DataTable DT = null)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		try
		{
			dataTable2.Columns.Add(new DataColumn("ShopCode", typeof(string)));
			dataTable = ((grdProcessProduct.DataSource == null) ? DT : ((DataTable)grdProcessProduct.DataSource));
			foreach (DataColumn column in dataTable.Columns)
			{
				if (column.ToString().Contains("*Rec"))
				{
					DataRow dataRow = dataTable2.NewRow();
					dataRow["ShopCode"] = Strings.Left(column.ColumnName.ToString(), column.ColumnName.ToString().IndexOf("*"));
					dataTable2.Rows.Add(dataRow);
				}
			}
			return dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void AddDataForSTR(DataTable DispShops, DataTable RecShops)
	{
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				string text = string.Empty;
				long num5 = 0L;
				if (!DtSTRData.Columns.Contains("DispShopId"))
				{
					DtSTRData.Columns.Add(new DataColumn("DispShopId", typeof(int)));
				}
				if (!DtSTRData.Columns.Contains("DispShopCode"))
				{
					DtSTRData.Columns.Add(new DataColumn("DispShopCode", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("DispShopName"))
				{
					DtSTRData.Columns.Add(new DataColumn("DispShopName", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("ReceiveShopId"))
				{
					DtSTRData.Columns.Add(new DataColumn("ReceiveShopId", typeof(int)));
				}
				if (!DtSTRData.Columns.Contains("ReceiveShopCode"))
				{
					DtSTRData.Columns.Add(new DataColumn("ReceiveShopCode", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("ReceiveShopName"))
				{
					DtSTRData.Columns.Add(new DataColumn("ReceiveShopName", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("ProdId"))
				{
					DtSTRData.Columns.Add(new DataColumn("ProdId", typeof(int)));
				}
				if (!DtSTRData.Columns.Contains("ProductCode"))
				{
					DtSTRData.Columns.Add(new DataColumn("ProductCode", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("ProductName"))
				{
					DtSTRData.Columns.Add(new DataColumn("ProductName", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("ProductItemId"))
				{
					DtSTRData.Columns.Add(new DataColumn("ProductItemId", typeof(int)));
				}
				if (!DtSTRData.Columns.Contains("SizeId"))
				{
					DtSTRData.Columns.Add(new DataColumn("SizeId", typeof(int)));
				}
				if (!DtSTRData.Columns.Contains("SizeCode"))
				{
					DtSTRData.Columns.Add(new DataColumn("SizeCode", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("SizeName"))
				{
					DtSTRData.Columns.Add(new DataColumn("SizeName", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("ColorId"))
				{
					DtSTRData.Columns.Add(new DataColumn("ColorId", typeof(int)));
				}
				if (!DtSTRData.Columns.Contains("ColorCode"))
				{
					DtSTRData.Columns.Add(new DataColumn("ColorCode", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("ColorName"))
				{
					DtSTRData.Columns.Add(new DataColumn("ColorName", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("DispShopQty"))
				{
					DtSTRData.Columns.Add(new DataColumn("DispShopQty", typeof(long)));
				}
				if (!DtSTRData.Columns.Contains("RecShopCurrQty"))
				{
					DtSTRData.Columns.Add(new DataColumn("RecShopCurrQty", typeof(long)));
				}
				if (!DtSTRData.Columns.Contains("RecShopTargetQty"))
				{
					DtSTRData.Columns.Add(new DataColumn("RecShopTargetQty", typeof(long)));
				}
				if (!DtSTRData.Columns.Contains("ReceiveShopNetQty"))
				{
					DtSTRData.Columns.Add(new DataColumn("ReceiveShopNetQty", typeof(long)));
				}
				if (!DtSTRData.Columns.Contains("DispatchShopRemainingQty"))
				{
					DtSTRData.Columns.Add(new DataColumn("DispatchShopRemainingQty", typeof(long)));
				}
				if (!DtSTRData.Columns.Contains("DispReceiveShopPair"))
				{
					DtSTRData.Columns.Add(new DataColumn("DispReceiveShopPair", typeof(string)));
				}
				if (!DtSTRData.Columns.Contains("IsProcessed"))
				{
					DtSTRData.Columns.Add(new DataColumn("IsProcessed", typeof(bool)));
				}
				dataTable = (DataTable)grdProcessProduct.DataSource;
				num5 = DispShops.Rows.Count * RecShops.Rows.Count * dataTable.Rows.Count;
				foreach (DataRow row in DispShops.Rows)
				{
					num = num3;
					num3 = ReadShopIdByShopCode(Conversions.ToString(row["ShopCode"]));
					foreach (DataRow row2 in RecShops.Rows)
					{
						num2 = num4;
						num4 = ReadShopIdByShopCode(Conversions.ToString(row2["ShopCode"]));
						long num6 = 0L;
						foreach (DataRow row3 in dataTable.Rows)
						{
							long num7 = 0L;
							DataRow dataRow4 = DtSTRData.NewRow();
							DataRow dataRow5 = ReadShop(Conversions.ToString(row["ShopCode"]));
							dataRow4["DispShopId"] = RuntimeHelpers.GetObjectValue(dataRow5["Shop_Id"]);
							dataRow4["DispShopCode"] = RuntimeHelpers.GetObjectValue(row["ShopCode"]);
							dataRow4["DispShopName"] = RuntimeHelpers.GetObjectValue(dataRow5["Shop_Name"]);
							dataRow5 = ReadShop(Conversions.ToString(row2["ShopCode"]));
							dataRow4["ReceiveShopId"] = RuntimeHelpers.GetObjectValue(dataRow5["Shop_Id"]);
							dataRow4["ReceiveShopCode"] = RuntimeHelpers.GetObjectValue(row2["ShopCode"]);
							dataRow4["ReceiveShopName"] = RuntimeHelpers.GetObjectValue(dataRow5["Shop_Name"]);
							dataRow4["ProdId"] = RuntimeHelpers.GetObjectValue(row3[2]);
							dataRow4["ProductCode"] = RuntimeHelpers.GetObjectValue(row3[3]);
							dataRow4["ProductName"] = RuntimeHelpers.GetObjectValue(row3[4]);
							dataRow4["ProductItemId"] = RuntimeHelpers.GetObjectValue(row3[0]);
							dataRow4["SizeId"] = 0;
							dataRow4["SizeCode"] = Strings.Left(row3[1].ToString(), row3[1].ToString().IndexOf("-"));
							dataRow4["SizeName"] = row3[1].ToString().Substring(0, row3[1].ToString().IndexOf("-"));
							dataRow4["ColorId"] = 0;
							dataRow4["ColorCode"] = "";
							dataRow4["ColorName"] = Strings.Right(row3[1].ToString(), row3[1].ToString().Length - (row3[1].ToString().IndexOf("-") + 1));
							dataRow4["DispShopQty"] = RuntimeHelpers.GetObjectValue(row3[row["ShopCode"].ToString() + "*Dis"]);
							dataRow4["RecShopCurrQty"] = RuntimeHelpers.GetObjectValue(row3[row2["ShopCode"].ToString() + "*Rec"]);
							num7 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3[row["ShopCode"].ToString() + "*" + row2["ShopCode"].ToString() + "*QtyToBeRec"])) ? 0 : Conversions.ToLong(row3[row["ShopCode"].ToString() + "*" + row2["ShopCode"].ToString() + "*QtyToBeRec"]));
							num6 += num7;
							dataRow4["RecShopTargetQty"] = num7;
							dataRow4["ReceiveShopNetQty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow4["RecShopCurrQty"], num7);
							dataRow4["DispatchShopRemainingQty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow4["DispShopQty"], dataRow4["RecShopTargetQty"]);
							dataRow4["DispReceiveShopPair"] = row["ShopCode"].ToString() + "*" + row2["ShopCode"].ToString();
							dataRow4["IsProcessed"] = 0;
							DtSTRData.Rows.Add(dataRow4);
						}
						if ((((num2 != num4 && num6 == 0) ? 1 : 0) | ((num2 == 0 && num6 == 0) ? 1 : 0)) != 0)
						{
							text = text + " DispReceiveShopPair<>('" + num3 + "-" + num4 + "') ";
							text += " AND ";
						}
						num6 = 0L;
					}
				}
				if (text.Length > 0)
				{
					text = (PvtStrDispReceiveShopToBeRemove = Strings.Left(text, text.Length - 4));
				}
				DtSTRData.AcceptChanges();
				DtSTRData = global::Utility.Utility.GetFilterDataFromDataTable(DtSTRData, text).ToTable();
				GrdUnProcessedProducts.DataSource = DtSTRData;
				GrdUnProcessedProducts.RetrieveStructure();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private DataRow ReadShop(string ShopCode)
	{
		string text = "";
		DALReports dALReports = new DALReports();
		try
		{
			text = "Select * from tbldefshops where Shop_code='" + ShopCode + "'";
			return dALReports.ReturnDataRow(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataRow ReadShopById(string ShopID)
	{
		string text = "";
		DALReports dALReports = new DALReports();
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

	private int ReadShopIdByShopCode(string ShopCode)
	{
		string text = "";
		DALReports dALReports = new DALReports();
		try
		{
			text = "Select * from tbldefshops where Shop_code='" + ShopCode + "'";
			DataRow dataRow = dALReports.ReturnDataRow(text);
			return Conversions.ToInteger(dataRow["Shop_Id"]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataRow ReadProductItem(string ProductId, string SizeID, string ColorId)
	{
		string text = "";
		DALReports dALReports = new DALReports();
		try
		{
			text = "select * from tblproductItem where size_id=" + SizeID + " and combinition_Id=" + ColorId + " and product_id='" + ProductId + "'";
			return dALReports.ReturnDataRow(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ReadResultantDispReceiveShops(DataTable DispShops, DataTable RecShops)
	{
		try
		{
			if (!DtResultantDispatchRecShops.Columns.Contains("DispShopId"))
			{
				DtResultantDispatchRecShops.Columns.Add(new DataColumn("DispShopId", typeof(int)));
			}
			if (!DtResultantDispatchRecShops.Columns.Contains("DispShopCode"))
			{
				DtResultantDispatchRecShops.Columns.Add(new DataColumn("DispShopCode", typeof(string)));
			}
			if (!DtResultantDispatchRecShops.Columns.Contains("RecShopId"))
			{
				DtResultantDispatchRecShops.Columns.Add(new DataColumn("RecShopId", typeof(int)));
			}
			if (!DtResultantDispatchRecShops.Columns.Contains("RecShopCode"))
			{
				DtResultantDispatchRecShops.Columns.Add(new DataColumn("RecShopCode", typeof(string)));
			}
			if (!DtResultantDispatchRecShops.Columns.Contains("DispReceiveShopPair"))
			{
				DtResultantDispatchRecShops.Columns.Add(new DataColumn("DispReceiveShopPair", typeof(string)));
			}
			DtResultantDispatchRecShops.AcceptChanges();
			foreach (DataRow row in DispShops.Rows)
			{
				foreach (DataRow row2 in RecShops.Rows)
				{
					DataRow dataRow3 = DtResultantDispatchRecShops.NewRow();
					DataRow dataRow4 = ReadShop(Conversions.ToString(row["ShopCode"]));
					dataRow3["DispShopId"] = RuntimeHelpers.GetObjectValue(dataRow4["Shop_Id"]);
					dataRow3["DispShopCode"] = RuntimeHelpers.GetObjectValue(row["ShopCode"]);
					dataRow4 = ReadShop(Conversions.ToString(row2["ShopCode"]));
					dataRow3["RecShopId"] = RuntimeHelpers.GetObjectValue(dataRow4["Shop_Id"]);
					dataRow3["RecShopCode"] = RuntimeHelpers.GetObjectValue(row2["ShopCode"]);
					dataRow3["DispReceiveShopPair"] = dataRow3["DispShopId"].ToString() + "-" + dataRow3["RecShopId"].ToString();
					if (!IsDataRowAlreadyExists(DtResultantDispatchRecShops, dataRow3))
					{
						DtResultantDispatchRecShops.Rows.Add(dataRow3);
					}
				}
			}
			DtResultantDispatchRecShops.AcceptChanges();
			DtResultantDispatchRecShops = global::Utility.Utility.GetFilterDataFromDataTable(DtResultantDispatchRecShops, PvtStrDispReceiveShopToBeRemove).ToTable();
			DtResultantDispatchRecShops.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool IsDataRowAlreadyExists(DataTable dt, DataRow drn)
	{
		bool flag = false;
		try
		{
			foreach (DataRow row in dt.Rows)
			{
				flag = false;
				foreach (DataColumn column in dt.Columns)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(drn[column.ToString()])))
					{
						if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[column.ToString()], drn[column.ToString()], TextCompare: false))
						{
							flag = false;
							break;
						}
						flag = true;
					}
				}
				if (flag)
				{
					break;
				}
			}
			return flag;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGenerateSTR_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		try
		{
			if (grdUnProcessedSTRShops.RecordCount == 0)
			{
				return;
			}
			DataTable dataTable2 = new DataTable();
			if (!dataTable2.Columns.Contains("Sr No"))
			{
				dataTable2.Columns.Add(new DataColumn("Sr No", typeof(int)));
			}
			if (!dataTable2.Columns.Contains("Product_Pic"))
			{
				dataTable2.Columns.Add(new DataColumn("Product_Pic"));
			}
			if (!dataTable2.Columns.Contains("PrdCode"))
			{
				dataTable2.Columns.Add(new DataColumn("PrdCode", typeof(string)));
			}
			if (!dataTable2.Columns.Contains("PrdName"))
			{
				dataTable2.Columns.Add(new DataColumn("PrdName", typeof(string)));
			}
			if (!dataTable2.Columns.Contains("PrdItemID"))
			{
				dataTable2.Columns.Add(new DataColumn("PrdItemID", typeof(int)));
			}
			if (!dataTable2.Columns.Contains("SizeCode"))
			{
				dataTable2.Columns.Add(new DataColumn("SizeCode", typeof(string)));
			}
			if (!dataTable2.Columns.Contains("SizeName"))
			{
				dataTable2.Columns.Add(new DataColumn("SizeName", typeof(string)));
			}
			if (!dataTable2.Columns.Contains("SizeID"))
			{
				dataTable2.Columns.Add(new DataColumn("SizeID", typeof(int)));
			}
			if (!dataTable2.Columns.Contains("ColorID"))
			{
				dataTable2.Columns.Add(new DataColumn("ColorID", typeof(int)));
			}
			if (!dataTable2.Columns.Contains("ColorCode"))
			{
				dataTable2.Columns.Add(new DataColumn("ColorCode", typeof(string)));
			}
			if (!dataTable2.Columns.Contains("ColorName"))
			{
				dataTable2.Columns.Add(new DataColumn("ColorName", typeof(string)));
			}
			if (!dataTable2.Columns.Contains("Source Qty"))
			{
				dataTable2.Columns.Add(new DataColumn("Source Qty", typeof(double)));
			}
			if (!dataTable2.Columns.Contains(grdUnProcessedSTRShops.GetValue(3).ToString()))
			{
				dataTable2.Columns.Add(new DataColumn(grdUnProcessedSTRShops.GetValue(3).ToString(), typeof(double)));
			}
			if (!dataTable2.Columns.Contains(grdUnProcessedSTRShops.GetValue(3).ToString() + "-Prev Bal"))
			{
				dataTable2.Columns.Add(new DataColumn(grdUnProcessedSTRShops.GetValue(3).ToString() + "-Prev Bal", typeof(double)));
			}
			if (!dataTable2.Columns.Contains("Total Order Qty"))
			{
				dataTable2.Columns.Add(new DataColumn("Total Order Qty", typeof(double)));
			}
			if (!dataTable2.Columns.Contains("Src.Bal Qty"))
			{
				dataTable2.Columns.Add(new DataColumn("Src.Bal Qty", typeof(double)));
			}
			DataRow[] array = DtSTRData.Select(" DispShopId=" + grdUnProcessedSTRShops.GetValue(0).ToString() + " and ReceiveShopId=" + grdUnProcessedSTRShops.GetValue(2).ToString() + " and IsProcessed=0");
			UniqueConstraint constraint = new UniqueConstraint("PrdItemID", dataTable2.Columns["PrdItemID"], isPrimaryKey: true);
			dataTable2.Constraints.Add(constraint);
			int num = 0;
			DataRow[] array2 = array;
			foreach (DataRow dataRow in array2)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow["RecShopTargetQty"], 0, TextCompare: false))
				{
					num = checked(num + 1);
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["Sr No"] = num;
					dataRow2["PrdCode"] = RuntimeHelpers.GetObjectValue(dataRow[7]);
					dataRow2["PrdName"] = RuntimeHelpers.GetObjectValue(dataRow[8]);
					dataRow2["PrdItemID"] = RuntimeHelpers.GetObjectValue(dataRow[9]);
					dataRow2["SizeCode"] = RuntimeHelpers.GetObjectValue(dataRow[11]);
					dataRow2["SizeName"] = RuntimeHelpers.GetObjectValue(dataRow[12]);
					dataRow2["SizeID"] = RuntimeHelpers.GetObjectValue(dataRow[10]);
					dataRow2["ColorID"] = RuntimeHelpers.GetObjectValue(dataRow[13]);
					dataRow2["ColorCode"] = RuntimeHelpers.GetObjectValue(dataRow[14]);
					dataRow2["ColorName"] = RuntimeHelpers.GetObjectValue(dataRow[15]);
					dataRow2["Source Qty"] = RuntimeHelpers.GetObjectValue(dataRow[16]);
					dataRow2[grdUnProcessedSTRShops.GetValue(3).ToString()] = RuntimeHelpers.GetObjectValue(dataRow[18]);
					dataRow2[grdUnProcessedSTRShops.GetValue(3).ToString() + "-Prev Bal"] = RuntimeHelpers.GetObjectValue(dataRow[17]);
					dataRow2["Total Order Qty"] = RuntimeHelpers.GetObjectValue(dataRow[18]);
					dataRow2["Src.Bal Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow[16], dataRow[18]);
					dataRow["IsProcessed"] = 1;
					dataTable2.Rows.Add(dataRow2);
				}
			}
			dataTable2.AcceptChanges();
			dataTable = (DataTable)grdShopsWeightage.DataSource;
			DataTable dataTable3 = new DataTable();
			dataTable3.Columns.Add(new DataColumn("ShopID", typeof(int)));
			dataTable3.Columns.Add(new DataColumn("ShopCode", typeof(string)));
			dataTable3.Columns.Add(new DataColumn("ShopName", typeof(string)));
			UniqueConstraint constraint2 = new UniqueConstraint("ShopCode", dataTable3.Columns["ShopCode"], isPrimaryKey: true);
			dataTable3.Constraints.Add(constraint2);
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdUnProcessedSTRShops.GetValue(2).ToString(), row[0], TextCompare: false))
				{
					DataRow dataRow4 = dataTable3.NewRow();
					dataRow4["ShopID"] = RuntimeHelpers.GetObjectValue(row[0]);
					dataRow4["ShopCode"] = RuntimeHelpers.GetObjectValue(row[1]);
					dataRow4["ShopName"] = RuntimeHelpers.GetObjectValue(row[2]);
					dataTable3.Rows.Add(dataRow4);
				}
			}
			dataTable3.AcceptChanges();
			Shop shop = new Shop();
			shop.ShopID = Conversions.ToInteger(grdUnProcessedSTRShops.GetValue(0).ToString());
			shop.ShopName = grdUnProcessedSTRShops.GetValue(1).ToString();
			shop.ShopCode = grdUnProcessedSTRShops.GetValue(1).ToString();
			shop.IncludeSourceQty = true;
			shop.STRMode = "OneToOne";
			shop.Comments = "Called from Stock Shuffling";
			MDIParent1 mdiParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mdiParent = (MDIParent1)openForm;
				}
			}
			foreach (Form openForm2 in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.frmSTRBeforeGeneration.Name, TextCompare: false) == 0)
				{
					openForm2.BringToFront();
					return;
				}
			}
			frmSTRBeforeGeneration frmSTRBeforeGeneration2 = new frmSTRBeforeGeneration(dataTable2, dataTable3, shop);
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRBeforeGeneration2, "frmSTRBeforeGeneration");
			frmSTRBeforeGeneration2.ControlBox = true;
			frmSTRBeforeGeneration2.FormBorderStyle = FormBorderStyle.Sizable;
			frmSTRBeforeGeneration2.MaximizeBox = true;
			frmSTRBeforeGeneration2.WindowState = FormWindowState.Maximized;
			frmSTRBeforeGeneration2.MdiParent = mdiParent;
			frmSTRBeforeGeneration2.Show();
			if (!DtProcessedDispatchRecShops.Columns.Contains("DispShopId"))
			{
				DtProcessedDispatchRecShops.Columns.Add(new DataColumn("DispShopId", typeof(int)));
			}
			if (!DtProcessedDispatchRecShops.Columns.Contains("DispShopCode"))
			{
				DtProcessedDispatchRecShops.Columns.Add(new DataColumn("DispShopCode", typeof(string)));
			}
			if (!DtProcessedDispatchRecShops.Columns.Contains("RecShopId"))
			{
				DtProcessedDispatchRecShops.Columns.Add(new DataColumn("RecShopId", typeof(int)));
			}
			if (!DtProcessedDispatchRecShops.Columns.Contains("RecShopCode"))
			{
				DtProcessedDispatchRecShops.Columns.Add(new DataColumn("RecShopCode", typeof(string)));
			}
			DataTable dataTable4 = new DataTable();
			dataTable4 = (DataTable)grdProcessedSTRShops.DataSource;
			DataRow[] array3 = DtProcessedDispatchRecShops.Select(" DispShopId=" + grdUnProcessedSTRShops.GetValue(0).ToString() + " and RecShopId=" + grdUnProcessedSTRShops.GetValue(2).ToString());
			if (array3.Length <= 0)
			{
				DataRow dataRow5 = DtProcessedDispatchRecShops.NewRow();
				dataRow5["DispShopId"] = grdUnProcessedSTRShops.GetValue(0).ToString();
				dataRow5["DispShopCode"] = grdUnProcessedSTRShops.GetValue(1).ToString();
				dataRow5["RecShopId"] = grdUnProcessedSTRShops.GetValue(2).ToString();
				dataRow5["RecShopCode"] = grdUnProcessedSTRShops.GetValue(3).ToString();
				DtProcessedDispatchRecShops.Rows.Add(dataRow5);
			}
			DtProcessedDispatchRecShops.AcceptChanges();
			grdProcessedSTRShops.DataSource = DtProcessedDispatchRecShops;
			grdProcessedSTRShops.RetrieveStructure();
			ApplyProcessedShopGridSettings();
			grdUnProcessedSTRShops.CurrentRow.Delete();
			grdUnProcessedSTRShops.Refetch();
			grdUnProcessedSTRShops.RetrieveStructure();
			ApplyResultantShopGridSettings();
			DataTable dataTable5 = (DataTable)UilstProcessedProducts.ListItem.DataSource;
			if (dataTable5 != null)
			{
				foreach (DataRow row2 in dataTable2.Rows)
				{
					DataRow dataRow2 = dataTable5.NewRow();
					dataRow2["ItemText"] = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row2["PrdCode"], "-"), row2["PrdName"]);
					if (!IsDataRowAlreadyExists(dataTable5, dataRow2))
					{
						dataTable5.Rows.Add(dataRow2);
						dataTable5.AcceptChanges();
					}
				}
				UilstProcessedProducts.ListItem.DataSource = null;
				UilstProcessedProducts.ListItem.DisplayMember = "ItemText";
				UilstProcessedProducts.ListItem.ValueMember = "ItemText";
				UilstProcessedProducts.ListItem.DataSource = dataTable5;
			}
			else
			{
				foreach (DataRow row3 in dataTable2.Rows)
				{
					DataRow dataRow2 = DTProcessProductColors.NewRow();
					dataRow2["ItemText"] = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3["PrdCode"], "-"), row3["PrdName"]);
					if (!IsDataRowAlreadyExists(DTProcessProductColors, dataRow2))
					{
						DTProcessProductColors.Rows.Add(dataRow2);
						DTProcessProductColors.AcceptChanges();
					}
				}
				UilstProcessedProducts.ListItem.DataSource = null;
				UilstProcessedProducts.ListItem.DisplayMember = "ItemText";
				UilstProcessedProducts.ListItem.ValueMember = "ItemText";
				UilstProcessedProducts.ListItem.DataSource = DTProcessProductColors;
			}
			if (grdUnProcessedSTRShops.RecordCount == 0)
			{
				RefereshData();
			}
			UilstProcessedProducts.ListItem.ValueMember = "ItemText";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void RefereshData()
	{
		try
		{
			btnApplyShopweightage.Enabled = false;
			btnProcess.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnColors_Click(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable();
		try
		{
			if (cboColorSelected.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStockShuf_SelectColorFirst"));
				return;
			}
			if (cboColorSelected.SelectedIndex > 0)
			{
				strColorSelected = cboColorSelected.SelectedValue.ToString();
			}
			else
			{
				strColorSelected = "";
			}
			DataTable dataTable2 = new DataTable();
			if (lstRankedProducts.ListItem.SelectedValue == null)
			{
				return;
			}
			DataTable productSizes = GetProductSizes(Conversions.ToInteger(lstRankedProducts.ListItem.SelectedValue.ToString()));
			dataTable2.Columns.Add(new DataColumn("ShopId", typeof(string)));
			dataTable2.Columns.Add(new DataColumn("ShopGroupId", typeof(string)));
			dataTable2.Columns.Add(new DataColumn("ShopCode", typeof(string)));
			dataTable2.Columns.Add(new DataColumn("Shop", typeof(string)));
			dataTable2.Columns.Add(new DataColumn("Colors", typeof(string)));
			foreach (DataRow row in productSizes.Rows)
			{
				dataTable2.Columns.Add(new DataColumn(Conversions.ToString(row["SizeCode"]), typeof(int)));
			}
			dataTable2.Columns.Add(new DataColumn("Total Sizes", typeof(long)));
			dataTable2.Columns.Add(new DataColumn("Sales", typeof(long)));
			dataTable2.Columns.Add(new DataColumn("Action", typeof(string)));
			dataTable2.Columns.Add(new DataColumn("Status", typeof(string)));
			DTProductData = new DataTable();
			DTProductData = ReadProdDetail(Conversions.ToInteger(lstRankedProducts.ListItem.SelectedValue.ToString()), " ORDER BY Stock.shopid, Stock.ColorId ", NewLateBinding.LateGet(cboColorSelected.SelectedItem, null, "Item", new object[1] { "ColorCode" }, null, null, null).ToString());
			int num = 0;
			int num2 = 0;
			if (DTProductData.Rows.Count == 0)
			{
				grdProductStockDtl.DataSource = null;
				return;
			}
			DataRow dataRow3 = default(DataRow);
			int num3 = default(int);
			int num4 = default(int);
			int num5 = default(int);
			string value = default(string);
			foreach (DataRow row2 in DTProductData.Rows)
			{
				if (Conversions.ToBoolean((!Conversions.ToBoolean((num2 != 0 && num != 0) ? true : false) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num, row2["ColorId"], TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(num2, row2["shopId"], TextCompare: false)))) ? ((object)false) : ((object)true)))
				{
					dataRow3["Total Sizes"] = num3;
					dataRow3["Sales"] = num4;
					dataRow3["Action"] = "Null";
					dataRow3["Status"] = "Awaited";
					dataRow3["ShopId"] = num2;
					dataRow3["ShopGroupId"] = num5;
					dataRow3["ShopCode"] = value;
					dataTable2.Rows.Add(dataRow3);
					dataRow3 = dataTable2.NewRow();
					num3 = 0;
					num4 = 0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num2, row2["shopid"], TextCompare: false))
					{
						dataRow3["Shop"] = RuntimeHelpers.GetObjectValue(row2["shopname"]);
					}
					dataRow3["Colors"] = RuntimeHelpers.GetObjectValue(row2["ColorName"]);
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["stock"])))
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							DBNull.Value
						}, null, null);
					}
					else
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"])))
						}, null, null);
						num3 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"]))));
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Sales"])))
					{
						num4 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, row2["Sales"]));
					}
				}
				else if ((num2 == 0) & (num == 0))
				{
					dataRow3 = dataTable2.NewRow();
					dataRow3["Shop"] = RuntimeHelpers.GetObjectValue(row2["shopname"]);
					dataRow3["Colors"] = RuntimeHelpers.GetObjectValue(row2["ColorName"]);
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["stock"])))
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							DBNull.Value
						}, null, null);
					}
					else
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"])))
						}, null, null);
						num3 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"]))));
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Sales"])))
					{
						num4 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, row2["Sales"]));
					}
				}
				else if ((((num2 != 0) & (num != 0)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num, row2["ColorId"], TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num2, row2["shopId"], TextCompare: false)) ? true : false)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["stock"])))
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							DBNull.Value
						}, null, null);
					}
					else
					{
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row2["SizeCode"]),
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"])))
						}, null, null);
						num3 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num3, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(row2["stock"], 0, TextCompare: false), 0, RuntimeHelpers.GetObjectValue(row2["stock"]))));
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Sales"])))
					{
						num4 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, row2["Sales"]));
					}
				}
				num2 = Conversions.ToInteger(row2["shopId"]);
				num5 = Conversions.ToInteger(row2["ShopGroupId"]);
				num = Conversions.ToInteger(row2["ColorId"]);
				value = Conversions.ToString(row2["shopcode"]);
			}
			dataRow3["Total Sizes"] = num3;
			dataRow3["Sales"] = num4;
			dataRow3["ShopId"] = num2;
			dataRow3["ShopGroupId"] = num5;
			dataRow3["ShopCode"] = value;
			dataRow3["Action"] = "Null";
			dataRow3["Status"] = "Awaited";
			dataTable2.Rows.Add(dataRow3);
			foreach (DataRow row3 in dataTable2.Rows)
			{
				foreach (DataRow row4 in productSizes.Rows)
				{
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(row3, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row4["SizeCode"]) }, null, null, null))) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(NewLateBinding.LateGet(row3, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(row4["SizeCode"]) }, null, null, null), 1, TextCompare: false))
					{
						NewLateBinding.LateSet(row3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row4["SizeCode"]),
							DBNull.Value
						}, null, null);
					}
				}
			}
			dataTable2.AcceptChanges();
			grdProductStockDtl.DataSource = dataTable2;
			grdProductStockDtl.RetrieveStructure();
			ApplyGridSettings();
			lblSelectedProductName.Text = lstRankedProducts.ListItem.Text.ToString();
			lblSelectedProductName2.Text = lstRankedProducts.ListItem.Text.ToString();
			DataTable productColors = GetProductColors(Conversions.ToInteger(lstRankedProducts.ListItem.SelectedValue.ToString()));
			DataRow dataRow5 = productColors.NewRow();
			dataRow5["ColorCode"] = "00";
			dataRow5["ColorName"] = "---Select any color---";
			productColors.Rows.InsertAt(dataRow5, 0);
			productColors.AcceptChanges();
			cboColorSelected.DisplayMember = "ColorName";
			cboColorSelected.ValueMember = "ColorCode";
			cboColorSelected.DataSource = productColors;
			blnSelectedColorApplied = true;
			btnProcess.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdProductStockDtl_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
		DataTable dataTable = new DataTable();
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Column.Key, "Action", TextCompare: false) != 0)
			{
				return;
			}
			dataTable = (DataTable)grdProductStockDtl.DataSource;
			int num = Conversions.ToInteger(grdProductStockDtl.GetValue(0));
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[0], num, TextCompare: false))
				{
					row[e.Column.Key.ToString()] = RuntimeHelpers.GetObjectValue(grdProductStockDtl.GetValue("Action"));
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

	private void ShopsSelectionChanged(int SelectedSTRType)
	{
		DataRow[] array;
		if (SelectedSTRType == 0)
		{
			if (grdUnProcessedSTRShops.GetValue(0) == null)
			{
				return;
			}
			array = DtSTRData.Select(" DispShopId=" + grdUnProcessedSTRShops.GetValue(0).ToString() + " and ReceiveShopId=" + grdUnProcessedSTRShops.GetValue(2).ToString() + " and IsProcessed=0");
		}
		else
		{
			if (grdProcessedSTRShops.GetValue(0) == null)
			{
				return;
			}
			array = DtSTRData.Select(" DispShopId=" + grdProcessedSTRShops.GetValue(0).ToString() + " and ReceiveShopId=" + grdProcessedSTRShops.GetValue(2).ToString() + "  and IsProcessed=1");
		}
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("ProdId", typeof(int)));
		dataTable.Columns.Add(new DataColumn("ProdCode", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Quantity", typeof(long)));
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow["RecShopTargetQty"], 0, TextCompare: false))
			{
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["ProdId"] = RuntimeHelpers.GetObjectValue(dataRow["ProdId"]);
				dataRow2["ProdCode"] = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow["ProductCode"], "-"), dataRow["SizeCode"]), "-"), dataRow["ColorName"]);
				dataRow2["Quantity"] = RuntimeHelpers.GetObjectValue(dataRow["RecShopTargetQty"]);
				dataTable.Rows.Add(dataRow2);
			}
		}
		dataTable.AcceptChanges();
		GrdUnProcessedProducts.DataSource = dataTable;
		GrdUnProcessedProducts.RetrieveStructure();
		ApplyProcessedProductGridSettings();
	}

	private void grdProcessedSTRShops_DoubleClick(object sender, EventArgs e)
	{
		if (grdProcessedSTRShops.RecordCount <= 1)
		{
			ShopsSelectionChanged(1);
		}
	}

	private void grdProcessedSTRShops_SelectionChanged(object sender, EventArgs e)
	{
		ShopsSelectionChanged(1);
	}

	private void grdUnProcessedSTRShops_DoubleClick(object sender, EventArgs e)
	{
		if (grdUnProcessedSTRShops.RecordCount <= 1)
		{
			ShopsSelectionChanged(0);
		}
	}

	private void grdUnProcessedSTRShops_SelectionChanged(object sender, EventArgs e)
	{
		ShopsSelectionChanged(0);
	}

	private void txtTotalReceiveShops_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.Asc(e.KeyChar) != 8 && ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57)))
		{
			e.Handled = true;
		}
	}

	private void txtProductCount_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.Asc(e.KeyChar) != 8 && ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57)))
		{
			e.Handled = true;
		}
	}

	private DataTable SortDataTable(DataTable dTable, string ColumnName, bool OrderByAsc = true)
	{
		DataTable result = default(DataTable);
		try
		{
			DataView dataView = new DataView(dTable);
			if (OrderByAsc)
			{
				dataView.Sort = ColumnName + " ASC";
			}
			else
			{
				dataView.Sort = ColumnName + " DESC";
			}
			result = dataView.ToTable();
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

	private DataTable RemoveLineItemWhithNoSizeColor()
	{
		DALReports dALReports = new DALReports();
		try
		{
			DataTable dataTable = new DataTable();
			strSQL = "select * from tbldeflineitems where IsAssortmentEnabled=0";
			dataTable = dALReports.GetDataTable(strSQL);
			string empty = string.Empty;
			foreach (object item in ctrlProductSelection.lstLineItems.ListItem.Items)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(item);
				if (objectValue is DataRowView)
				{
					DataRowView dataRowView = (DataRowView)objectValue;
					empty = dataRowView.Row["Name"].ToString();
				}
			}
			if (dataTable.Rows.Count > 0)
			{
				bool flag = false;
				foreach (DataRow row in dataTable.Rows)
				{
					foreach (object item2 in ctrlProductSelection.lstLineItems.ListItem.Items)
					{
						object objectValue2 = RuntimeHelpers.GetObjectValue(item2);
						if (objectValue2 is DataRowView)
						{
							DataRowView dataRowView2 = (DataRowView)objectValue2;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["line_item_id"].ToString(), dataRowView2.Row["Line Item"].ToString(), TextCompare: false) == 0)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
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
		DataTable result = default(DataTable);
		return result;
	}

	private object BuildListOfEachDispacthShopWithStock(DataTable dtAllItemsList)
	{
		int num = 0;
		double num2 = 0.0;
		DtDispacthShopWithStock = new DataTable();
		if (!DtDispacthShopWithStock.Columns.Contains("ShopId"))
		{
			DtDispacthShopWithStock.Columns.Add(new DataColumn("ShopId", typeof(int)));
		}
		if (!DtDispacthShopWithStock.Columns.Contains("NetStock"))
		{
			DtDispacthShopWithStock.Columns.Add(new DataColumn("NetStock", typeof(string)));
		}
		DataTable dataTable = SortDataTable(dtAllItemsList, "ShopId");
		foreach (DataRow row in dataTable.Rows)
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Action"], EnumProductActions.Dispatch.ToString(), TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row["stock"], 0, TextCompare: false)) ? true : false)
			{
				if ((num != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num, row["ShopId"], TextCompare: false)) ? true : false)
				{
					DataRow dataRow2 = DtDispacthShopWithStock.NewRow();
					dataRow2["ShopId"] = num;
					dataRow2["NetStock"] = num2;
					DtDispacthShopWithStock.Rows.Add(dataRow2);
				}
				num = Conversions.ToInteger(row["ShopId"]);
				num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num2, row["stock"]));
			}
		}
		if (num2 > 0.0)
		{
			DataRow dataRow2 = DtDispacthShopWithStock.NewRow();
			dataRow2["ShopId"] = num;
			dataRow2["NetStock"] = num2;
			DtDispacthShopWithStock.Rows.Add(dataRow2);
			DtDispacthShopWithStock.AcceptChanges();
		}
		object result = default(object);
		return result;
	}

	private bool IsValidDispacthShop(int ShopId)
	{
		try
		{
			foreach (DataRow row in DtDispacthShopWithStock.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["shopid"], ShopId, TextCompare: false))
				{
					return true;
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

	private void TabStockShuffeling_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedIDs, "", TextCompare: false) == 0)
			{
				txtNewProduct.ApplyLineItemFilter = false;
				return;
			}
			txtNewProduct.ApplyLineItemFilter = true;
			ddlLineItem.SelectedValue = ctrlProductSelection.lstLineItems.SelectedIDs;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtNewProduct_GetProduct_1(uiCtrlProductCode sender)
	{
		try
		{
			DataTable dataTable = (DataTable)lstRankedProducts.ListItem.DataSource;
			if (dataTable == null)
			{
				dataTable = new DataTable();
				dataTable.Columns.Add(new DataColumn("Product Id", typeof(int)));
				dataTable.Columns.Add(new DataColumn("Product Code", typeof(string)));
				dataTable.Columns.Add(new DataColumn("Product Name", typeof(string)));
				dataTable.Columns.Add(new DataColumn("Product Rank", typeof(int)));
				dataTable.Columns.Add(new DataColumn("Product Display", typeof(string)));
			}
			DataRow dataRow = dataTable.NewRow();
			dataRow["Product Id"] = txtNewProduct.ProductID;
			dataRow["Product Code"] = txtNewProduct.ProductCode;
			dataRow["Product Name"] = txtNewProduct.ProductName;
			dataRow["Product Rank"] = 0;
			dataRow["Product Display"] = txtNewProduct.ProductCode + " - " + txtNewProduct.ProductName;
			dataTable.Rows.Add(dataRow);
			dataTable.AcceptChanges();
			lstRankedProducts.ListItem.DisplayMember = "Product Display";
			lstRankedProducts.ListItem.ValueMember = "Product Id";
			lstRankedProducts.ListItem.DataSource = dataTable;
			lstRankedProducts.lblCount.Text = checked(lstRankedProducts.lblCount.Text.ToString().Substring(0, lstRankedProducts.lblCount.Text.Length - 2).Split('/')[0] + "/" + Conversions.ToString(Convert.ToInt64(lstRankedProducts.lblCount.Text.ToString().Substring(1, lstRankedProducts.lblCount.Text.Length - 2).Split('/')[1]) + 1)) + "]";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}
}
