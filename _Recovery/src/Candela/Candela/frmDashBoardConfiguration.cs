using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDashBoardConfiguration : Form, IGeneral
{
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

	[AccessedThroughProperty("grpMaster")]
	private GroupBox _grpMaster;

	[AccessedThroughProperty("chkMaster")]
	private CheckBox _chkMaster;

	[AccessedThroughProperty("chkMasterCustomers")]
	private CheckBox _chkMasterCustomers;

	[AccessedThroughProperty("chkMasterSuppliers")]
	private CheckBox _chkMasterSuppliers;

	[AccessedThroughProperty("chkMasterSKUs")]
	private CheckBox _chkMasterSKUs;

	[AccessedThroughProperty("chkMasterProducts")]
	private CheckBox _chkMasterProducts;

	[AccessedThroughProperty("grpSales")]
	private GroupBox _grpSales;

	[AccessedThroughProperty("chkSalesWeeklySalesGraph")]
	private CheckBox _chkSalesWeeklySalesGraph;

	[AccessedThroughProperty("chkSalesBestSaleShop")]
	private CheckBox _chkSalesBestSaleShop;

	[AccessedThroughProperty("chkSalesLastWeekSale")]
	private CheckBox _chkSalesLastWeekSale;

	[AccessedThroughProperty("chkSalesBestProducts")]
	private CheckBox _chkSalesBestProducts;

	[AccessedThroughProperty("chkSales")]
	private CheckBox _chkSales;

	[AccessedThroughProperty("chkSalesMonthlySalesGraph")]
	private CheckBox _chkSalesMonthlySalesGraph;

	[AccessedThroughProperty("chkSalesLastMonthSales")]
	private CheckBox _chkSalesLastMonthSales;

	[AccessedThroughProperty("grpPurchase")]
	private GroupBox _grpPurchase;

	[AccessedThroughProperty("chkPurchaseMonthlyPurchaseGraph")]
	private CheckBox _chkPurchaseMonthlyPurchaseGraph;

	[AccessedThroughProperty("chkPurchaseWeeklyPurchaseGraph")]
	private CheckBox _chkPurchaseWeeklyPurchaseGraph;

	[AccessedThroughProperty("chkPurchaseBestPurchaseShop")]
	private CheckBox _chkPurchaseBestPurchaseShop;

	[AccessedThroughProperty("chkPurchaseLastMonthPurchase")]
	private CheckBox _chkPurchaseLastMonthPurchase;

	[AccessedThroughProperty("chkPurchaseLastWeekPurchase")]
	private CheckBox _chkPurchaseLastWeekPurchase;

	[AccessedThroughProperty("chkPurchaseBestProducts")]
	private CheckBox _chkPurchaseBestProducts;

	[AccessedThroughProperty("chkPurchase")]
	private CheckBox _chkPurchase;

	[AccessedThroughProperty("grpInventory")]
	private GroupBox _grpInventory;

	[AccessedThroughProperty("chkInventoryAtCost")]
	private CheckBox _chkInventoryAtCost;

	[AccessedThroughProperty("chkInventoryAtRetail")]
	private CheckBox _chkInventoryAtRetail;

	[AccessedThroughProperty("chkInventoryTotalInventory")]
	private CheckBox _chkInventoryTotalInventory;

	[AccessedThroughProperty("chkInventory")]
	private CheckBox _chkInventory;

	[AccessedThroughProperty("chkInventoryTurns")]
	private CheckBox _chkInventoryTurns;

	[AccessedThroughProperty("chkSalesToStockRatio")]
	private CheckBox _chkSalesToStockRatio;

	[AccessedThroughProperty("grpAccounts")]
	private GroupBox _grpAccounts;

	[AccessedThroughProperty("chkAccountsReceivables")]
	private CheckBox _chkAccountsReceivables;

	[AccessedThroughProperty("chkAccountsCreditCardReceivables")]
	private CheckBox _chkAccountsCreditCardReceivables;

	[AccessedThroughProperty("chkAccountsPayables")]
	private CheckBox _chkAccountsPayables;

	[AccessedThroughProperty("chkAccounts")]
	private CheckBox _chkAccounts;

	[AccessedThroughProperty("grpCustomerClub")]
	private GroupBox _grpCustomerClub;

	[AccessedThroughProperty("chkCustomerClubBestCustomers")]
	private CheckBox _chkCustomerClubBestCustomers;

	[AccessedThroughProperty("chkCustomerClub")]
	private CheckBox _chkCustomerClub;

	[AccessedThroughProperty("grpInventoryTurns")]
	private GroupBox _grpInventoryTurns;

	[AccessedThroughProperty("grpStockRatio")]
	private GroupBox _grpStockRatio;

	[AccessedThroughProperty("optRatioYear")]
	private RadioButton _optRatioYear;

	[AccessedThroughProperty("optRatioQuarter")]
	private RadioButton _optRatioQuarter;

	[AccessedThroughProperty("optRatioMonth")]
	private RadioButton _optRatioMonth;

	[AccessedThroughProperty("optInventoryTurnYear")]
	private RadioButton _optInventoryTurnYear;

	[AccessedThroughProperty("optInventoryTurnQuarter")]
	private RadioButton _optInventoryTurnQuarter;

	[AccessedThroughProperty("optInventoryTurnMonth")]
	private RadioButton _optInventoryTurnMonth;

	[AccessedThroughProperty("txtNoOfCustomersSort")]
	private TextBox _txtNoOfCustomersSort;

	[AccessedThroughProperty("txtNoOfSuppliersSort")]
	private TextBox _txtNoOfSuppliersSort;

	[AccessedThroughProperty("txtNoOfSKUsSort")]
	private TextBox _txtNoOfSKUsSort;

	[AccessedThroughProperty("txtMasterSort")]
	private TextBox _txtMasterSort;

	[AccessedThroughProperty("txtNoOfProductsSort")]
	private TextBox _txtNoOfProductsSort;

	[AccessedThroughProperty("txtLastMonthSalesSort")]
	private TextBox _txtLastMonthSalesSort;

	[AccessedThroughProperty("txtLastWeekSalesSort")]
	private TextBox _txtLastWeekSalesSort;

	[AccessedThroughProperty("txtBestProductsSalesSort")]
	private TextBox _txtBestProductsSalesSort;

	[AccessedThroughProperty("txtMonthlySalesGraphSort")]
	private TextBox _txtMonthlySalesGraphSort;

	[AccessedThroughProperty("txtWeeklySalesGraphSort")]
	private TextBox _txtWeeklySalesGraphSort;

	[AccessedThroughProperty("txtBestSalesShopSort")]
	private TextBox _txtBestSalesShopSort;

	[AccessedThroughProperty("txtInventoryTurnsSort")]
	private TextBox _txtInventoryTurnsSort;

	[AccessedThroughProperty("txtInventoryAtRetailSort")]
	private TextBox _txtInventoryAtRetailSort;

	[AccessedThroughProperty("txtTotalInventorySort")]
	private TextBox _txtTotalInventorySort;

	[AccessedThroughProperty("txtMonthlyPurchaseGraphSort")]
	private TextBox _txtMonthlyPurchaseGraphSort;

	[AccessedThroughProperty("txtWeeklyPurchaseGraphSort")]
	private TextBox _txtWeeklyPurchaseGraphSort;

	[AccessedThroughProperty("txtBestPurchaseShopSort")]
	private TextBox _txtBestPurchaseShopSort;

	[AccessedThroughProperty("txtSalesToStockRatioSort")]
	private TextBox _txtSalesToStockRatioSort;

	[AccessedThroughProperty("txtInventoryAtCostSort")]
	private TextBox _txtInventoryAtCostSort;

	[AccessedThroughProperty("txtSalesSort")]
	private TextBox _txtSalesSort;

	[AccessedThroughProperty("txtRatioMonthSort")]
	private TextBox _txtRatioMonthSort;

	[AccessedThroughProperty("txtRatioQuarterSort")]
	private TextBox _txtRatioQuarterSort;

	[AccessedThroughProperty("txtRatioYearSort")]
	private TextBox _txtRatioYearSort;

	[AccessedThroughProperty("txtInventoryTurnsMonthSort")]
	private TextBox _txtInventoryTurnsMonthSort;

	[AccessedThroughProperty("txtInventoryTrunsYearSort")]
	private TextBox _txtInventoryTrunsYearSort;

	[AccessedThroughProperty("txtInventoryTurnsQuarterSort")]
	private TextBox _txtInventoryTurnsQuarterSort;

	[AccessedThroughProperty("txtPurchaseSort")]
	private TextBox _txtPurchaseSort;

	[AccessedThroughProperty("txtInventorySort")]
	private TextBox _txtInventorySort;

	[AccessedThroughProperty("txtReceivablesSort")]
	private TextBox _txtReceivablesSort;

	[AccessedThroughProperty("txtAccountSort")]
	private TextBox _txtAccountSort;

	[AccessedThroughProperty("txtPayablesSort")]
	private TextBox _txtPayablesSort;

	[AccessedThroughProperty("txtCreditCardSort")]
	private TextBox _txtCreditCardSort;

	[AccessedThroughProperty("txtCustomerClubSort")]
	private TextBox _txtCustomerClubSort;

	[AccessedThroughProperty("txtBestCustomersSort")]
	private TextBox _txtBestCustomersSort;

	[AccessedThroughProperty("txtLastMonthPurchaseSort")]
	private TextBox _txtLastMonthPurchaseSort;

	[AccessedThroughProperty("txtLastWeekPurchaseSort")]
	private TextBox _txtLastWeekPurchaseSort;

	[AccessedThroughProperty("txtBestProductsPurchaseSort")]
	private TextBox _txtBestProductsPurchaseSort;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	private NameValueCollection mobjControlList;

	private SystemConfiguration mobjSysConfg;

	private ArrayList objModelArray;

	private bool BlnIntgValidation;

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

	internal virtual GroupBox grpMaster
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMaster;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMaster = value;
		}
	}

	internal virtual CheckBox chkMaster
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMaster;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMaster = value;
		}
	}

	internal virtual CheckBox chkMasterCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMasterCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMasterCustomers = value;
		}
	}

	internal virtual CheckBox chkMasterSuppliers
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMasterSuppliers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMasterSuppliers = value;
		}
	}

	internal virtual CheckBox chkMasterSKUs
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMasterSKUs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMasterSKUs = value;
		}
	}

	internal virtual CheckBox chkMasterProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMasterProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMasterProducts = value;
		}
	}

	internal virtual GroupBox grpSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSales = value;
		}
	}

	internal virtual CheckBox chkSalesWeeklySalesGraph
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesWeeklySalesGraph;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSalesWeeklySalesGraph = value;
		}
	}

	internal virtual CheckBox chkSalesBestSaleShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesBestSaleShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSalesBestSaleShop = value;
		}
	}

	internal virtual CheckBox chkSalesLastWeekSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesLastWeekSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSalesLastWeekSale = value;
		}
	}

	internal virtual CheckBox chkSalesBestProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesBestProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSalesBestProducts = value;
		}
	}

	internal virtual CheckBox chkSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSales = value;
		}
	}

	internal virtual CheckBox chkSalesMonthlySalesGraph
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesMonthlySalesGraph;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSalesMonthlySalesGraph = value;
		}
	}

	internal virtual CheckBox chkSalesLastMonthSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesLastMonthSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSalesLastMonthSales = value;
		}
	}

	internal virtual GroupBox grpPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPurchase = value;
		}
	}

	internal virtual CheckBox chkPurchaseMonthlyPurchaseGraph
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseMonthlyPurchaseGraph;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchaseMonthlyPurchaseGraph = value;
		}
	}

	internal virtual CheckBox chkPurchaseWeeklyPurchaseGraph
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseWeeklyPurchaseGraph;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchaseWeeklyPurchaseGraph = value;
		}
	}

	internal virtual CheckBox chkPurchaseBestPurchaseShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseBestPurchaseShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchaseBestPurchaseShop = value;
		}
	}

	internal virtual CheckBox chkPurchaseLastMonthPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseLastMonthPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchaseLastMonthPurchase = value;
		}
	}

	internal virtual CheckBox chkPurchaseLastWeekPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseLastWeekPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchaseLastWeekPurchase = value;
		}
	}

	internal virtual CheckBox chkPurchaseBestProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchaseBestProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchaseBestProducts = value;
		}
	}

	internal virtual CheckBox chkPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPurchase = value;
		}
	}

	internal virtual GroupBox grpInventory
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInventory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInventory = value;
		}
	}

	internal virtual CheckBox chkInventoryAtCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInventoryAtCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInventoryAtCost = value;
		}
	}

	internal virtual CheckBox chkInventoryAtRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInventoryAtRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInventoryAtRetail = value;
		}
	}

	internal virtual CheckBox chkInventoryTotalInventory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInventoryTotalInventory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInventoryTotalInventory = value;
		}
	}

	internal virtual CheckBox chkInventory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInventory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInventory = value;
		}
	}

	internal virtual CheckBox chkInventoryTurns
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInventoryTurns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInventoryTurns = value;
		}
	}

	internal virtual CheckBox chkSalesToStockRatio
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSalesToStockRatio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSalesToStockRatio = value;
		}
	}

	internal virtual GroupBox grpAccounts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAccounts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAccounts = value;
		}
	}

	internal virtual CheckBox chkAccountsReceivables
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAccountsReceivables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAccountsReceivables = value;
		}
	}

	internal virtual CheckBox chkAccountsCreditCardReceivables
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAccountsCreditCardReceivables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAccountsCreditCardReceivables = value;
		}
	}

	internal virtual CheckBox chkAccountsPayables
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAccountsPayables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAccountsPayables = value;
		}
	}

	internal virtual CheckBox chkAccounts
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAccounts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAccounts = value;
		}
	}

	internal virtual GroupBox grpCustomerClub
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerClub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerClub = value;
		}
	}

	internal virtual CheckBox chkCustomerClubBestCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCustomerClubBestCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCustomerClubBestCustomers = value;
		}
	}

	internal virtual CheckBox chkCustomerClub
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCustomerClub;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCustomerClub = value;
		}
	}

	internal virtual GroupBox grpInventoryTurns
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpInventoryTurns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpInventoryTurns = value;
		}
	}

	internal virtual GroupBox grpStockRatio
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpStockRatio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpStockRatio = value;
		}
	}

	internal virtual RadioButton optRatioYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRatioYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRatioYear = value;
		}
	}

	internal virtual RadioButton optRatioQuarter
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRatioQuarter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRatioQuarter = value;
		}
	}

	internal virtual RadioButton optRatioMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRatioMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRatioMonth = value;
		}
	}

	internal virtual RadioButton optInventoryTurnYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _optInventoryTurnYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optInventoryTurnYear = value;
		}
	}

	internal virtual RadioButton optInventoryTurnQuarter
	{
		[DebuggerNonUserCode]
		get
		{
			return _optInventoryTurnQuarter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optInventoryTurnQuarter = value;
		}
	}

	internal virtual RadioButton optInventoryTurnMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optInventoryTurnMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optInventoryTurnMonth = value;
		}
	}

	internal virtual TextBox txtNoOfCustomersSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfCustomersSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtNoOfCustomersSort != null)
			{
				_txtNoOfCustomersSort.Leave -= value2;
			}
			_txtNoOfCustomersSort = value;
			if (_txtNoOfCustomersSort != null)
			{
				_txtNoOfCustomersSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtNoOfSuppliersSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfSuppliersSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtNoOfSuppliersSort != null)
			{
				_txtNoOfSuppliersSort.Leave -= value2;
			}
			_txtNoOfSuppliersSort = value;
			if (_txtNoOfSuppliersSort != null)
			{
				_txtNoOfSuppliersSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtNoOfSKUsSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfSKUsSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtNoOfSKUsSort != null)
			{
				_txtNoOfSKUsSort.Leave -= value2;
			}
			_txtNoOfSKUsSort = value;
			if (_txtNoOfSKUsSort != null)
			{
				_txtNoOfSKUsSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtMasterSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMasterSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtMasterSort != null)
			{
				_txtMasterSort.Leave -= value2;
			}
			_txtMasterSort = value;
			if (_txtMasterSort != null)
			{
				_txtMasterSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtNoOfProductsSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfProductsSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtNoOfProductsSort != null)
			{
				_txtNoOfProductsSort.Leave -= value2;
			}
			_txtNoOfProductsSort = value;
			if (_txtNoOfProductsSort != null)
			{
				_txtNoOfProductsSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtLastMonthSalesSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLastMonthSalesSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtLastMonthSalesSort != null)
			{
				_txtLastMonthSalesSort.Leave -= value2;
			}
			_txtLastMonthSalesSort = value;
			if (_txtLastMonthSalesSort != null)
			{
				_txtLastMonthSalesSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtLastWeekSalesSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLastWeekSalesSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtLastWeekSalesSort != null)
			{
				_txtLastWeekSalesSort.Leave -= value2;
			}
			_txtLastWeekSalesSort = value;
			if (_txtLastWeekSalesSort != null)
			{
				_txtLastWeekSalesSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtBestProductsSalesSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBestProductsSalesSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtBestProductsSalesSort != null)
			{
				_txtBestProductsSalesSort.Leave -= value2;
			}
			_txtBestProductsSalesSort = value;
			if (_txtBestProductsSalesSort != null)
			{
				_txtBestProductsSalesSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtMonthlySalesGraphSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthlySalesGraphSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtMonthlySalesGraphSort != null)
			{
				_txtMonthlySalesGraphSort.Leave -= value2;
			}
			_txtMonthlySalesGraphSort = value;
			if (_txtMonthlySalesGraphSort != null)
			{
				_txtMonthlySalesGraphSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtWeeklySalesGraphSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWeeklySalesGraphSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtWeeklySalesGraphSort != null)
			{
				_txtWeeklySalesGraphSort.Leave -= value2;
			}
			_txtWeeklySalesGraphSort = value;
			if (_txtWeeklySalesGraphSort != null)
			{
				_txtWeeklySalesGraphSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtBestSalesShopSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBestSalesShopSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtBestSalesShopSort != null)
			{
				_txtBestSalesShopSort.Leave -= value2;
			}
			_txtBestSalesShopSort = value;
			if (_txtBestSalesShopSort != null)
			{
				_txtBestSalesShopSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtInventoryTurnsSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInventoryTurnsSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtInventoryTurnsSort != null)
			{
				_txtInventoryTurnsSort.Leave -= value2;
			}
			_txtInventoryTurnsSort = value;
			if (_txtInventoryTurnsSort != null)
			{
				_txtInventoryTurnsSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtInventoryAtRetailSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInventoryAtRetailSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtInventoryAtRetailSort != null)
			{
				_txtInventoryAtRetailSort.Leave -= value2;
			}
			_txtInventoryAtRetailSort = value;
			if (_txtInventoryAtRetailSort != null)
			{
				_txtInventoryAtRetailSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtTotalInventorySort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTotalInventorySort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtTotalInventorySort != null)
			{
				_txtTotalInventorySort.Leave -= value2;
			}
			_txtTotalInventorySort = value;
			if (_txtTotalInventorySort != null)
			{
				_txtTotalInventorySort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtMonthlyPurchaseGraphSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthlyPurchaseGraphSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtMonthlyPurchaseGraphSort != null)
			{
				_txtMonthlyPurchaseGraphSort.Leave -= value2;
			}
			_txtMonthlyPurchaseGraphSort = value;
			if (_txtMonthlyPurchaseGraphSort != null)
			{
				_txtMonthlyPurchaseGraphSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtWeeklyPurchaseGraphSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWeeklyPurchaseGraphSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtWeeklyPurchaseGraphSort != null)
			{
				_txtWeeklyPurchaseGraphSort.Leave -= value2;
			}
			_txtWeeklyPurchaseGraphSort = value;
			if (_txtWeeklyPurchaseGraphSort != null)
			{
				_txtWeeklyPurchaseGraphSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtBestPurchaseShopSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBestPurchaseShopSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtBestPurchaseShopSort != null)
			{
				_txtBestPurchaseShopSort.Leave -= value2;
			}
			_txtBestPurchaseShopSort = value;
			if (_txtBestPurchaseShopSort != null)
			{
				_txtBestPurchaseShopSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtSalesToStockRatioSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalesToStockRatioSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtSalesToStockRatioSort != null)
			{
				_txtSalesToStockRatioSort.Leave -= value2;
			}
			_txtSalesToStockRatioSort = value;
			if (_txtSalesToStockRatioSort != null)
			{
				_txtSalesToStockRatioSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtInventoryAtCostSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInventoryAtCostSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtInventoryAtCostSort != null)
			{
				_txtInventoryAtCostSort.Leave -= value2;
			}
			_txtInventoryAtCostSort = value;
			if (_txtInventoryAtCostSort != null)
			{
				_txtInventoryAtCostSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtSalesSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalesSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtSalesSort != null)
			{
				_txtSalesSort.Leave -= value2;
			}
			_txtSalesSort = value;
			if (_txtSalesSort != null)
			{
				_txtSalesSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtRatioMonthSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRatioMonthSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtRatioMonthSort != null)
			{
				_txtRatioMonthSort.Leave -= value2;
			}
			_txtRatioMonthSort = value;
			if (_txtRatioMonthSort != null)
			{
				_txtRatioMonthSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtRatioQuarterSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRatioQuarterSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtRatioQuarterSort != null)
			{
				_txtRatioQuarterSort.Leave -= value2;
			}
			_txtRatioQuarterSort = value;
			if (_txtRatioQuarterSort != null)
			{
				_txtRatioQuarterSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtRatioYearSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRatioYearSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtRatioYearSort != null)
			{
				_txtRatioYearSort.Leave -= value2;
			}
			_txtRatioYearSort = value;
			if (_txtRatioYearSort != null)
			{
				_txtRatioYearSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtInventoryTurnsMonthSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInventoryTurnsMonthSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtInventoryTurnsMonthSort != null)
			{
				_txtInventoryTurnsMonthSort.Leave -= value2;
			}
			_txtInventoryTurnsMonthSort = value;
			if (_txtInventoryTurnsMonthSort != null)
			{
				_txtInventoryTurnsMonthSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtInventoryTrunsYearSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInventoryTrunsYearSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtInventoryTrunsYearSort != null)
			{
				_txtInventoryTrunsYearSort.Leave -= value2;
			}
			_txtInventoryTrunsYearSort = value;
			if (_txtInventoryTrunsYearSort != null)
			{
				_txtInventoryTrunsYearSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtInventoryTurnsQuarterSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInventoryTurnsQuarterSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtInventoryTurnsQuarterSort != null)
			{
				_txtInventoryTurnsQuarterSort.Leave -= value2;
			}
			_txtInventoryTurnsQuarterSort = value;
			if (_txtInventoryTurnsQuarterSort != null)
			{
				_txtInventoryTurnsQuarterSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtPurchaseSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPurchaseSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtPurchaseSort != null)
			{
				_txtPurchaseSort.Leave -= value2;
			}
			_txtPurchaseSort = value;
			if (_txtPurchaseSort != null)
			{
				_txtPurchaseSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtInventorySort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInventorySort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtInventorySort != null)
			{
				_txtInventorySort.Leave -= value2;
			}
			_txtInventorySort = value;
			if (_txtInventorySort != null)
			{
				_txtInventorySort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtReceivablesSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReceivablesSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtReceivablesSort != null)
			{
				_txtReceivablesSort.Leave -= value2;
			}
			_txtReceivablesSort = value;
			if (_txtReceivablesSort != null)
			{
				_txtReceivablesSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtAccountSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccountSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtAccountSort != null)
			{
				_txtAccountSort.Leave -= value2;
			}
			_txtAccountSort = value;
			if (_txtAccountSort != null)
			{
				_txtAccountSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtPayablesSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPayablesSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtPayablesSort != null)
			{
				_txtPayablesSort.Leave -= value2;
			}
			_txtPayablesSort = value;
			if (_txtPayablesSort != null)
			{
				_txtPayablesSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtCreditCardSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditCardSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtCreditCardSort != null)
			{
				_txtCreditCardSort.Leave -= value2;
			}
			_txtCreditCardSort = value;
			if (_txtCreditCardSort != null)
			{
				_txtCreditCardSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtCustomerClubSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerClubSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtCustomerClubSort != null)
			{
				_txtCustomerClubSort.Leave -= value2;
			}
			_txtCustomerClubSort = value;
			if (_txtCustomerClubSort != null)
			{
				_txtCustomerClubSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtBestCustomersSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBestCustomersSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtBestCustomersSort != null)
			{
				_txtBestCustomersSort.Leave -= value2;
			}
			_txtBestCustomersSort = value;
			if (_txtBestCustomersSort != null)
			{
				_txtBestCustomersSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtLastMonthPurchaseSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLastMonthPurchaseSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtLastMonthPurchaseSort != null)
			{
				_txtLastMonthPurchaseSort.Leave -= value2;
			}
			_txtLastMonthPurchaseSort = value;
			if (_txtLastMonthPurchaseSort != null)
			{
				_txtLastMonthPurchaseSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtLastWeekPurchaseSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLastWeekPurchaseSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtLastWeekPurchaseSort != null)
			{
				_txtLastWeekPurchaseSort.Leave -= value2;
			}
			_txtLastWeekPurchaseSort = value;
			if (_txtLastWeekPurchaseSort != null)
			{
				_txtLastWeekPurchaseSort.Leave += value2;
			}
		}
	}

	internal virtual TextBox txtBestProductsPurchaseSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBestProductsPurchaseSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMasterSort_Leave;
			if (_txtBestProductsPurchaseSort != null)
			{
				_txtBestProductsPurchaseSort.Leave -= value2;
			}
			_txtBestProductsPurchaseSort = value;
			if (_txtBestProductsPurchaseSort != null)
			{
				_txtBestProductsPurchaseSort.Leave += value2;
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

	public frmDashBoardConfiguration()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmSystemConfiguration_Load;
		base.Resize += frmSystemConfiguration_Resize;
		base.KeyDown += frmSystemConfiguration_KeyDown;
		__ENCAddToList(this);
		objModelArray = new ArrayList();
		BlnIntgValidation = true;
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
		this.grpMaster = new System.Windows.Forms.GroupBox();
		this.txtNoOfSKUsSort = new System.Windows.Forms.TextBox();
		this.txtNoOfSuppliersSort = new System.Windows.Forms.TextBox();
		this.txtMasterSort = new System.Windows.Forms.TextBox();
		this.txtNoOfProductsSort = new System.Windows.Forms.TextBox();
		this.txtNoOfCustomersSort = new System.Windows.Forms.TextBox();
		this.chkMasterSKUs = new System.Windows.Forms.CheckBox();
		this.chkMasterProducts = new System.Windows.Forms.CheckBox();
		this.chkMasterSuppliers = new System.Windows.Forms.CheckBox();
		this.chkMasterCustomers = new System.Windows.Forms.CheckBox();
		this.chkMaster = new System.Windows.Forms.CheckBox();
		this.grpSales = new System.Windows.Forms.GroupBox();
		this.chkSalesMonthlySalesGraph = new System.Windows.Forms.CheckBox();
		this.txtMonthlySalesGraphSort = new System.Windows.Forms.TextBox();
		this.txtSalesSort = new System.Windows.Forms.TextBox();
		this.txtLastMonthSalesSort = new System.Windows.Forms.TextBox();
		this.txtWeeklySalesGraphSort = new System.Windows.Forms.TextBox();
		this.txtLastWeekSalesSort = new System.Windows.Forms.TextBox();
		this.txtBestSalesShopSort = new System.Windows.Forms.TextBox();
		this.txtBestProductsSalesSort = new System.Windows.Forms.TextBox();
		this.chkSalesWeeklySalesGraph = new System.Windows.Forms.CheckBox();
		this.chkSalesBestSaleShop = new System.Windows.Forms.CheckBox();
		this.chkSalesLastMonthSales = new System.Windows.Forms.CheckBox();
		this.chkSalesLastWeekSale = new System.Windows.Forms.CheckBox();
		this.chkSalesBestProducts = new System.Windows.Forms.CheckBox();
		this.chkSales = new System.Windows.Forms.CheckBox();
		this.grpPurchase = new System.Windows.Forms.GroupBox();
		this.chkPurchaseMonthlyPurchaseGraph = new System.Windows.Forms.CheckBox();
		this.chkPurchaseWeeklyPurchaseGraph = new System.Windows.Forms.CheckBox();
		this.txtMonthlyPurchaseGraphSort = new System.Windows.Forms.TextBox();
		this.txtLastMonthPurchaseSort = new System.Windows.Forms.TextBox();
		this.txtPurchaseSort = new System.Windows.Forms.TextBox();
		this.chkPurchaseBestPurchaseShop = new System.Windows.Forms.CheckBox();
		this.txtLastWeekPurchaseSort = new System.Windows.Forms.TextBox();
		this.chkPurchaseLastMonthPurchase = new System.Windows.Forms.CheckBox();
		this.txtWeeklyPurchaseGraphSort = new System.Windows.Forms.TextBox();
		this.txtBestProductsPurchaseSort = new System.Windows.Forms.TextBox();
		this.txtBestPurchaseShopSort = new System.Windows.Forms.TextBox();
		this.chkPurchaseLastWeekPurchase = new System.Windows.Forms.CheckBox();
		this.chkPurchaseBestProducts = new System.Windows.Forms.CheckBox();
		this.chkPurchase = new System.Windows.Forms.CheckBox();
		this.grpInventory = new System.Windows.Forms.GroupBox();
		this.grpStockRatio = new System.Windows.Forms.GroupBox();
		this.optRatioYear = new System.Windows.Forms.RadioButton();
		this.optRatioQuarter = new System.Windows.Forms.RadioButton();
		this.optRatioMonth = new System.Windows.Forms.RadioButton();
		this.txtRatioMonthSort = new System.Windows.Forms.TextBox();
		this.txtRatioQuarterSort = new System.Windows.Forms.TextBox();
		this.txtRatioYearSort = new System.Windows.Forms.TextBox();
		this.grpInventoryTurns = new System.Windows.Forms.GroupBox();
		this.optInventoryTurnYear = new System.Windows.Forms.RadioButton();
		this.optInventoryTurnQuarter = new System.Windows.Forms.RadioButton();
		this.optInventoryTurnMonth = new System.Windows.Forms.RadioButton();
		this.txtInventoryTurnsMonthSort = new System.Windows.Forms.TextBox();
		this.txtInventoryTrunsYearSort = new System.Windows.Forms.TextBox();
		this.txtInventoryTurnsQuarterSort = new System.Windows.Forms.TextBox();
		this.chkInventoryAtCost = new System.Windows.Forms.CheckBox();
		this.txtSalesToStockRatioSort = new System.Windows.Forms.TextBox();
		this.txtInventoryTurnsSort = new System.Windows.Forms.TextBox();
		this.chkInventoryAtRetail = new System.Windows.Forms.CheckBox();
		this.chkSalesToStockRatio = new System.Windows.Forms.CheckBox();
		this.chkInventoryTurns = new System.Windows.Forms.CheckBox();
		this.chkInventoryTotalInventory = new System.Windows.Forms.CheckBox();
		this.txtInventoryAtRetailSort = new System.Windows.Forms.TextBox();
		this.txtInventorySort = new System.Windows.Forms.TextBox();
		this.txtInventoryAtCostSort = new System.Windows.Forms.TextBox();
		this.chkInventory = new System.Windows.Forms.CheckBox();
		this.txtTotalInventorySort = new System.Windows.Forms.TextBox();
		this.grpAccounts = new System.Windows.Forms.GroupBox();
		this.chkAccountsReceivables = new System.Windows.Forms.CheckBox();
		this.chkAccountsCreditCardReceivables = new System.Windows.Forms.CheckBox();
		this.txtReceivablesSort = new System.Windows.Forms.TextBox();
		this.txtAccountSort = new System.Windows.Forms.TextBox();
		this.chkAccountsPayables = new System.Windows.Forms.CheckBox();
		this.txtPayablesSort = new System.Windows.Forms.TextBox();
		this.txtCreditCardSort = new System.Windows.Forms.TextBox();
		this.chkAccounts = new System.Windows.Forms.CheckBox();
		this.grpCustomerClub = new System.Windows.Forms.GroupBox();
		this.chkCustomerClubBestCustomers = new System.Windows.Forms.CheckBox();
		this.chkCustomerClub = new System.Windows.Forms.CheckBox();
		this.txtCustomerClubSort = new System.Windows.Forms.TextBox();
		this.txtBestCustomersSort = new System.Windows.Forms.TextBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.Panel1.SuspendLayout();
		this.grpMaster.SuspendLayout();
		this.grpSales.SuspendLayout();
		this.grpPurchase.SuspendLayout();
		this.grpInventory.SuspendLayout();
		this.grpStockRatio.SuspendLayout();
		this.grpInventoryTurns.SuspendLayout();
		this.grpAccounts.SuspendLayout();
		this.grpCustomerClub.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnNext.TabIndex = 2;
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
		this.btnLast.TabIndex = 3;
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
		this.grpMaster.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.grpMaster.Controls.Add(this.txtNoOfSKUsSort);
		this.grpMaster.Controls.Add(this.txtNoOfSuppliersSort);
		this.grpMaster.Controls.Add(this.txtMasterSort);
		this.grpMaster.Controls.Add(this.txtNoOfProductsSort);
		this.grpMaster.Controls.Add(this.txtNoOfCustomersSort);
		this.grpMaster.Controls.Add(this.chkMasterSKUs);
		this.grpMaster.Controls.Add(this.chkMasterProducts);
		this.grpMaster.Controls.Add(this.chkMasterSuppliers);
		this.grpMaster.Controls.Add(this.chkMasterCustomers);
		this.grpMaster.Controls.Add(this.chkMaster);
		System.Windows.Forms.GroupBox groupBox = this.grpMaster;
		location = new System.Drawing.Point(12, 31);
		groupBox.Location = location;
		this.grpMaster.Name = "grpMaster";
		System.Windows.Forms.GroupBox groupBox2 = this.grpMaster;
		size = new System.Drawing.Size(419, 102);
		groupBox2.Size = size;
		this.grpMaster.TabIndex = 8;
		this.grpMaster.TabStop = false;
		this.grpMaster.Text = "Master Statistics";
		System.Windows.Forms.TextBox textBox = this.txtNoOfSKUsSort;
		location = new System.Drawing.Point(373, 61);
		textBox.Location = location;
		this.txtNoOfSKUsSort.Name = "txtNoOfSKUsSort";
		System.Windows.Forms.TextBox textBox2 = this.txtNoOfSKUsSort;
		size = new System.Drawing.Size(35, 20);
		textBox2.Size = size;
		this.txtNoOfSKUsSort.TabIndex = 11;
		this.txtNoOfSKUsSort.Tag = "NoOfSKUs";
		this.txtNoOfSKUsSort.Text = "0";
		this.txtNoOfSKUsSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtNoOfSuppliersSort;
		location = new System.Drawing.Point(147, 59);
		textBox3.Location = location;
		this.txtNoOfSuppliersSort.Name = "txtNoOfSuppliersSort";
		System.Windows.Forms.TextBox textBox4 = this.txtNoOfSuppliersSort;
		size = new System.Drawing.Size(35, 20);
		textBox4.Size = size;
		this.txtNoOfSuppliersSort.TabIndex = 11;
		this.txtNoOfSuppliersSort.Tag = "NoOfSuppliers";
		this.txtNoOfSuppliersSort.Text = "0";
		this.txtNoOfSuppliersSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox5 = this.txtMasterSort;
		location = new System.Drawing.Point(119, 0);
		textBox5.Location = location;
		this.txtMasterSort.Name = "txtMasterSort";
		System.Windows.Forms.TextBox textBox6 = this.txtMasterSort;
		size = new System.Drawing.Size(35, 20);
		textBox6.Size = size;
		this.txtMasterSort.TabIndex = 11;
		this.txtMasterSort.Tag = "MasterStatistics";
		this.txtMasterSort.Text = "0";
		this.txtMasterSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox7 = this.txtNoOfProductsSort;
		location = new System.Drawing.Point(373, 33);
		textBox7.Location = location;
		this.txtNoOfProductsSort.Name = "txtNoOfProductsSort";
		System.Windows.Forms.TextBox textBox8 = this.txtNoOfProductsSort;
		size = new System.Drawing.Size(35, 20);
		textBox8.Size = size;
		this.txtNoOfProductsSort.TabIndex = 11;
		this.txtNoOfProductsSort.Tag = "NoOfProducts";
		this.txtNoOfProductsSort.Text = "0";
		this.txtNoOfProductsSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox9 = this.txtNoOfCustomersSort;
		location = new System.Drawing.Point(147, 32);
		textBox9.Location = location;
		this.txtNoOfCustomersSort.Name = "txtNoOfCustomersSort";
		System.Windows.Forms.TextBox textBox10 = this.txtNoOfCustomersSort;
		size = new System.Drawing.Size(35, 20);
		textBox10.Size = size;
		this.txtNoOfCustomersSort.TabIndex = 11;
		this.txtNoOfCustomersSort.Tag = "NoOfCustomers";
		this.txtNoOfCustomersSort.Text = "0";
		this.txtNoOfCustomersSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.CheckBox checkBox = this.chkMasterSKUs;
		location = new System.Drawing.Point(210, 60);
		checkBox.Location = location;
		this.chkMasterSKUs.Name = "chkMasterSKUs";
		System.Windows.Forms.CheckBox checkBox2 = this.chkMasterSKUs;
		size = new System.Drawing.Size(131, 19);
		checkBox2.Size = size;
		this.chkMasterSKUs.TabIndex = 10;
		this.chkMasterSKUs.Tag = "NoOfSKUs";
		this.chkMasterSKUs.Text = "No. of SKUs";
		this.chkMasterSKUs.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkMasterProducts;
		location = new System.Drawing.Point(210, 33);
		checkBox3.Location = location;
		this.chkMasterProducts.Name = "chkMasterProducts";
		System.Windows.Forms.CheckBox checkBox4 = this.chkMasterProducts;
		size = new System.Drawing.Size(145, 19);
		checkBox4.Size = size;
		this.chkMasterProducts.TabIndex = 10;
		this.chkMasterProducts.Tag = "NoOfProducts";
		this.chkMasterProducts.Text = "No. of products";
		this.chkMasterProducts.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkMasterSuppliers;
		location = new System.Drawing.Point(6, 62);
		checkBox5.Location = location;
		this.chkMasterSuppliers.Name = "chkMasterSuppliers";
		System.Windows.Forms.CheckBox checkBox6 = this.chkMasterSuppliers;
		size = new System.Drawing.Size(134, 18);
		checkBox6.Size = size;
		this.chkMasterSuppliers.TabIndex = 10;
		this.chkMasterSuppliers.Tag = "NoOfSuppliers";
		this.chkMasterSuppliers.Text = "No. of suppliers";
		this.chkMasterSuppliers.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkMasterCustomers;
		location = new System.Drawing.Point(6, 35);
		checkBox7.Location = location;
		this.chkMasterCustomers.Name = "chkMasterCustomers";
		System.Windows.Forms.CheckBox checkBox8 = this.chkMasterCustomers;
		size = new System.Drawing.Size(134, 17);
		checkBox8.Size = size;
		this.chkMasterCustomers.TabIndex = 10;
		this.chkMasterCustomers.Tag = "NoOfCustomers";
		this.chkMasterCustomers.Text = "No. of customers";
		this.chkMasterCustomers.UseVisualStyleBackColor = true;
		this.chkMaster.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkMaster;
		location = new System.Drawing.Point(98, 0);
		checkBox9.Location = location;
		this.chkMaster.Name = "chkMaster";
		System.Windows.Forms.CheckBox checkBox10 = this.chkMaster;
		size = new System.Drawing.Size(15, 14);
		checkBox10.Size = size;
		this.chkMaster.TabIndex = 9;
		this.chkMaster.Tag = "MasterStatistics";
		this.chkMaster.UseVisualStyleBackColor = true;
		this.grpSales.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.grpSales.Controls.Add(this.chkSalesMonthlySalesGraph);
		this.grpSales.Controls.Add(this.txtMonthlySalesGraphSort);
		this.grpSales.Controls.Add(this.txtSalesSort);
		this.grpSales.Controls.Add(this.txtLastMonthSalesSort);
		this.grpSales.Controls.Add(this.txtWeeklySalesGraphSort);
		this.grpSales.Controls.Add(this.txtLastWeekSalesSort);
		this.grpSales.Controls.Add(this.txtBestSalesShopSort);
		this.grpSales.Controls.Add(this.txtBestProductsSalesSort);
		this.grpSales.Controls.Add(this.chkSalesWeeklySalesGraph);
		this.grpSales.Controls.Add(this.chkSalesBestSaleShop);
		this.grpSales.Controls.Add(this.chkSalesLastMonthSales);
		this.grpSales.Controls.Add(this.chkSalesLastWeekSale);
		this.grpSales.Controls.Add(this.chkSalesBestProducts);
		this.grpSales.Controls.Add(this.chkSales);
		System.Windows.Forms.GroupBox groupBox3 = this.grpSales;
		location = new System.Drawing.Point(8, 118);
		groupBox3.Location = location;
		this.grpSales.Name = "grpSales";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSales;
		size = new System.Drawing.Size(419, 128);
		groupBox4.Size = size;
		this.grpSales.TabIndex = 8;
		this.grpSales.TabStop = false;
		this.grpSales.Text = "Sales";
		System.Windows.Forms.CheckBox checkBox11 = this.chkSalesMonthlySalesGraph;
		location = new System.Drawing.Point(210, 87);
		checkBox11.Location = location;
		this.chkSalesMonthlySalesGraph.Name = "chkSalesMonthlySalesGraph";
		System.Windows.Forms.CheckBox checkBox12 = this.chkSalesMonthlySalesGraph;
		size = new System.Drawing.Size(158, 19);
		checkBox12.Size = size;
		this.chkSalesMonthlySalesGraph.TabIndex = 10;
		this.chkSalesMonthlySalesGraph.Tag = "MonthlySalesGraph";
		this.chkSalesMonthlySalesGraph.Text = "Monthly sales graph";
		this.chkSalesMonthlySalesGraph.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox11 = this.txtMonthlySalesGraphSort;
		location = new System.Drawing.Point(373, 89);
		textBox11.Location = location;
		this.txtMonthlySalesGraphSort.Name = "txtMonthlySalesGraphSort";
		System.Windows.Forms.TextBox textBox12 = this.txtMonthlySalesGraphSort;
		size = new System.Drawing.Size(35, 20);
		textBox12.Size = size;
		this.txtMonthlySalesGraphSort.TabIndex = 11;
		this.txtMonthlySalesGraphSort.Tag = "MonthlySalesGraph";
		this.txtMonthlySalesGraphSort.Text = "0";
		this.txtMonthlySalesGraphSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox13 = this.txtSalesSort;
		location = new System.Drawing.Point(67, 0);
		textBox13.Location = location;
		this.txtSalesSort.Name = "txtSalesSort";
		System.Windows.Forms.TextBox textBox14 = this.txtSalesSort;
		size = new System.Drawing.Size(35, 20);
		textBox14.Size = size;
		this.txtSalesSort.TabIndex = 11;
		this.txtSalesSort.Tag = "Sales";
		this.txtSalesSort.Text = "0";
		this.txtSalesSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox15 = this.txtLastMonthSalesSort;
		location = new System.Drawing.Point(146, 86);
		textBox15.Location = location;
		this.txtLastMonthSalesSort.Name = "txtLastMonthSalesSort";
		System.Windows.Forms.TextBox textBox16 = this.txtLastMonthSalesSort;
		size = new System.Drawing.Size(35, 20);
		textBox16.Size = size;
		this.txtLastMonthSalesSort.TabIndex = 11;
		this.txtLastMonthSalesSort.Tag = "LastMonthSales";
		this.txtLastMonthSalesSort.Text = "0";
		this.txtLastMonthSalesSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox17 = this.txtWeeklySalesGraphSort;
		location = new System.Drawing.Point(373, 61);
		textBox17.Location = location;
		this.txtWeeklySalesGraphSort.Name = "txtWeeklySalesGraphSort";
		System.Windows.Forms.TextBox textBox18 = this.txtWeeklySalesGraphSort;
		size = new System.Drawing.Size(35, 20);
		textBox18.Size = size;
		this.txtWeeklySalesGraphSort.TabIndex = 11;
		this.txtWeeklySalesGraphSort.Tag = "WeeklySalesGraph";
		this.txtWeeklySalesGraphSort.Text = "0";
		this.txtWeeklySalesGraphSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox19 = this.txtLastWeekSalesSort;
		location = new System.Drawing.Point(146, 58);
		textBox19.Location = location;
		this.txtLastWeekSalesSort.Name = "txtLastWeekSalesSort";
		System.Windows.Forms.TextBox textBox20 = this.txtLastWeekSalesSort;
		size = new System.Drawing.Size(35, 20);
		textBox20.Size = size;
		this.txtLastWeekSalesSort.TabIndex = 11;
		this.txtLastWeekSalesSort.Tag = "LastWeekSales";
		this.txtLastWeekSalesSort.Text = "0";
		this.txtLastWeekSalesSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox21 = this.txtBestSalesShopSort;
		location = new System.Drawing.Point(373, 33);
		textBox21.Location = location;
		this.txtBestSalesShopSort.Name = "txtBestSalesShopSort";
		System.Windows.Forms.TextBox textBox22 = this.txtBestSalesShopSort;
		size = new System.Drawing.Size(35, 20);
		textBox22.Size = size;
		this.txtBestSalesShopSort.TabIndex = 11;
		this.txtBestSalesShopSort.Tag = "BestSalesShop";
		this.txtBestSalesShopSort.Text = "0";
		this.txtBestSalesShopSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox23 = this.txtBestProductsSalesSort;
		location = new System.Drawing.Point(146, 30);
		textBox23.Location = location;
		this.txtBestProductsSalesSort.Name = "txtBestProductsSalesSort";
		System.Windows.Forms.TextBox textBox24 = this.txtBestProductsSalesSort;
		size = new System.Drawing.Size(35, 20);
		textBox24.Size = size;
		this.txtBestProductsSalesSort.TabIndex = 11;
		this.txtBestProductsSalesSort.Tag = "BestProductsSales";
		this.txtBestProductsSalesSort.Text = "0";
		this.txtBestProductsSalesSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.CheckBox checkBox13 = this.chkSalesWeeklySalesGraph;
		location = new System.Drawing.Point(210, 59);
		checkBox13.Location = location;
		this.chkSalesWeeklySalesGraph.Name = "chkSalesWeeklySalesGraph";
		System.Windows.Forms.CheckBox checkBox14 = this.chkSalesWeeklySalesGraph;
		size = new System.Drawing.Size(157, 19);
		checkBox14.Size = size;
		this.chkSalesWeeklySalesGraph.TabIndex = 10;
		this.chkSalesWeeklySalesGraph.Tag = "WeeklySalesGraph";
		this.chkSalesWeeklySalesGraph.Text = "Weekly sales graph";
		this.chkSalesWeeklySalesGraph.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox15 = this.chkSalesBestSaleShop;
		location = new System.Drawing.Point(210, 32);
		checkBox15.Location = location;
		this.chkSalesBestSaleShop.Name = "chkSalesBestSaleShop";
		System.Windows.Forms.CheckBox checkBox16 = this.chkSalesBestSaleShop;
		size = new System.Drawing.Size(138, 19);
		checkBox16.Size = size;
		this.chkSalesBestSaleShop.TabIndex = 10;
		this.chkSalesBestSaleShop.Tag = "BestSalesShop";
		this.chkSalesBestSaleShop.Text = "Best sales shop";
		this.chkSalesBestSaleShop.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkSalesLastMonthSales;
		location = new System.Drawing.Point(6, 89);
		checkBox17.Location = location;
		this.chkSalesLastMonthSales.Name = "chkSalesLastMonthSales";
		System.Windows.Forms.CheckBox checkBox18 = this.chkSalesLastMonthSales;
		size = new System.Drawing.Size(128, 17);
		checkBox18.Size = size;
		this.chkSalesLastMonthSales.TabIndex = 10;
		this.chkSalesLastMonthSales.Tag = "LastMonthSales";
		this.chkSalesLastMonthSales.Text = "Last month sales";
		this.chkSalesLastMonthSales.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox19 = this.chkSalesLastWeekSale;
		location = new System.Drawing.Point(6, 61);
		checkBox19.Location = location;
		this.chkSalesLastWeekSale.Name = "chkSalesLastWeekSale";
		System.Windows.Forms.CheckBox checkBox20 = this.chkSalesLastWeekSale;
		size = new System.Drawing.Size(125, 17);
		checkBox20.Size = size;
		this.chkSalesLastWeekSale.TabIndex = 10;
		this.chkSalesLastWeekSale.Tag = "LastWeekSales";
		this.chkSalesLastWeekSale.Text = "Last week sales";
		this.chkSalesLastWeekSale.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox21 = this.chkSalesBestProducts;
		location = new System.Drawing.Point(6, 34);
		checkBox21.Location = location;
		this.chkSalesBestProducts.Name = "chkSalesBestProducts";
		System.Windows.Forms.CheckBox checkBox22 = this.chkSalesBestProducts;
		size = new System.Drawing.Size(126, 17);
		checkBox22.Size = size;
		this.chkSalesBestProducts.TabIndex = 10;
		this.chkSalesBestProducts.Tag = "BestProductsSales";
		this.chkSalesBestProducts.Text = "Best10 products";
		this.chkSalesBestProducts.UseVisualStyleBackColor = true;
		this.chkSales.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox23 = this.chkSales;
		location = new System.Drawing.Point(44, 1);
		checkBox23.Location = location;
		this.chkSales.Name = "chkSales";
		System.Windows.Forms.CheckBox checkBox24 = this.chkSales;
		size = new System.Drawing.Size(15, 14);
		checkBox24.Size = size;
		this.chkSales.TabIndex = 9;
		this.chkSales.Tag = "Sales";
		this.chkSales.UseVisualStyleBackColor = true;
		this.grpPurchase.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.grpPurchase.Controls.Add(this.chkPurchaseMonthlyPurchaseGraph);
		this.grpPurchase.Controls.Add(this.chkPurchaseWeeklyPurchaseGraph);
		this.grpPurchase.Controls.Add(this.txtMonthlyPurchaseGraphSort);
		this.grpPurchase.Controls.Add(this.txtLastMonthPurchaseSort);
		this.grpPurchase.Controls.Add(this.txtPurchaseSort);
		this.grpPurchase.Controls.Add(this.chkPurchaseBestPurchaseShop);
		this.grpPurchase.Controls.Add(this.txtLastWeekPurchaseSort);
		this.grpPurchase.Controls.Add(this.chkPurchaseLastMonthPurchase);
		this.grpPurchase.Controls.Add(this.txtWeeklyPurchaseGraphSort);
		this.grpPurchase.Controls.Add(this.txtBestProductsPurchaseSort);
		this.grpPurchase.Controls.Add(this.txtBestPurchaseShopSort);
		this.grpPurchase.Controls.Add(this.chkPurchaseLastWeekPurchase);
		this.grpPurchase.Controls.Add(this.chkPurchaseBestProducts);
		this.grpPurchase.Controls.Add(this.chkPurchase);
		System.Windows.Forms.GroupBox groupBox5 = this.grpPurchase;
		location = new System.Drawing.Point(8, 252);
		groupBox5.Location = location;
		this.grpPurchase.Name = "grpPurchase";
		System.Windows.Forms.GroupBox groupBox6 = this.grpPurchase;
		size = new System.Drawing.Size(419, 166);
		groupBox6.Size = size;
		this.grpPurchase.TabIndex = 8;
		this.grpPurchase.TabStop = false;
		this.grpPurchase.Text = "Purchase";
		System.Windows.Forms.CheckBox checkBox25 = this.chkPurchaseMonthlyPurchaseGraph;
		location = new System.Drawing.Point(210, 108);
		checkBox25.Location = location;
		this.chkPurchaseMonthlyPurchaseGraph.Name = "chkPurchaseMonthlyPurchaseGraph";
		System.Windows.Forms.CheckBox checkBox26 = this.chkPurchaseMonthlyPurchaseGraph;
		size = new System.Drawing.Size(158, 19);
		checkBox26.Size = size;
		this.chkPurchaseMonthlyPurchaseGraph.TabIndex = 10;
		this.chkPurchaseMonthlyPurchaseGraph.Tag = "MonthlyPurchaseGraph";
		this.chkPurchaseMonthlyPurchaseGraph.Text = "Monthly purchase graph";
		this.chkPurchaseMonthlyPurchaseGraph.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox27 = this.chkPurchaseWeeklyPurchaseGraph;
		location = new System.Drawing.Point(210, 78);
		checkBox27.Location = location;
		this.chkPurchaseWeeklyPurchaseGraph.Name = "chkPurchaseWeeklyPurchaseGraph";
		System.Windows.Forms.CheckBox checkBox28 = this.chkPurchaseWeeklyPurchaseGraph;
		size = new System.Drawing.Size(157, 19);
		checkBox28.Size = size;
		this.chkPurchaseWeeklyPurchaseGraph.TabIndex = 10;
		this.chkPurchaseWeeklyPurchaseGraph.Tag = "WeeklyPurchaseGraph";
		this.chkPurchaseWeeklyPurchaseGraph.Text = "Weekly purchase graph";
		this.chkPurchaseWeeklyPurchaseGraph.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox25 = this.txtMonthlyPurchaseGraphSort;
		location = new System.Drawing.Point(373, 109);
		textBox25.Location = location;
		this.txtMonthlyPurchaseGraphSort.Name = "txtMonthlyPurchaseGraphSort";
		System.Windows.Forms.TextBox textBox26 = this.txtMonthlyPurchaseGraphSort;
		size = new System.Drawing.Size(35, 20);
		textBox26.Size = size;
		this.txtMonthlyPurchaseGraphSort.TabIndex = 11;
		this.txtMonthlyPurchaseGraphSort.Tag = "MonthlyPurchaseGraph";
		this.txtMonthlyPurchaseGraphSort.Text = "0";
		this.txtMonthlyPurchaseGraphSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox27 = this.txtLastMonthPurchaseSort;
		location = new System.Drawing.Point(146, 107);
		textBox27.Location = location;
		this.txtLastMonthPurchaseSort.Name = "txtLastMonthPurchaseSort";
		System.Windows.Forms.TextBox textBox28 = this.txtLastMonthPurchaseSort;
		size = new System.Drawing.Size(35, 20);
		textBox28.Size = size;
		this.txtLastMonthPurchaseSort.TabIndex = 11;
		this.txtLastMonthPurchaseSort.Tag = "LastMonthPurchase";
		this.txtLastMonthPurchaseSort.Text = "0";
		this.txtLastMonthPurchaseSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox29 = this.txtPurchaseSort;
		location = new System.Drawing.Point(88, 1);
		textBox29.Location = location;
		this.txtPurchaseSort.Name = "txtPurchaseSort";
		System.Windows.Forms.TextBox textBox30 = this.txtPurchaseSort;
		size = new System.Drawing.Size(35, 20);
		textBox30.Size = size;
		this.txtPurchaseSort.TabIndex = 11;
		this.txtPurchaseSort.Tag = "Purchase";
		this.txtPurchaseSort.Text = "0";
		this.txtPurchaseSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.CheckBox checkBox29 = this.chkPurchaseBestPurchaseShop;
		location = new System.Drawing.Point(210, 48);
		checkBox29.Location = location;
		this.chkPurchaseBestPurchaseShop.Name = "chkPurchaseBestPurchaseShop";
		System.Windows.Forms.CheckBox checkBox30 = this.chkPurchaseBestPurchaseShop;
		size = new System.Drawing.Size(138, 19);
		checkBox30.Size = size;
		this.chkPurchaseBestPurchaseShop.TabIndex = 10;
		this.chkPurchaseBestPurchaseShop.Tag = "BestPurchaseShop";
		this.chkPurchaseBestPurchaseShop.Text = "Best purchase shop";
		this.chkPurchaseBestPurchaseShop.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox31 = this.txtLastWeekPurchaseSort;
		location = new System.Drawing.Point(146, 77);
		textBox31.Location = location;
		this.txtLastWeekPurchaseSort.Name = "txtLastWeekPurchaseSort";
		System.Windows.Forms.TextBox textBox32 = this.txtLastWeekPurchaseSort;
		size = new System.Drawing.Size(35, 20);
		textBox32.Size = size;
		this.txtLastWeekPurchaseSort.TabIndex = 11;
		this.txtLastWeekPurchaseSort.Tag = "LastWeekPurchase";
		this.txtLastWeekPurchaseSort.Text = "0";
		this.txtLastWeekPurchaseSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.CheckBox checkBox31 = this.chkPurchaseLastMonthPurchase;
		location = new System.Drawing.Point(6, 109);
		checkBox31.Location = location;
		this.chkPurchaseLastMonthPurchase.Name = "chkPurchaseLastMonthPurchase";
		System.Windows.Forms.CheckBox checkBox32 = this.chkPurchaseLastMonthPurchase;
		size = new System.Drawing.Size(134, 17);
		checkBox32.Size = size;
		this.chkPurchaseLastMonthPurchase.TabIndex = 10;
		this.chkPurchaseLastMonthPurchase.Tag = "LastMonthPurchase";
		this.chkPurchaseLastMonthPurchase.Text = "Last month purchase";
		this.chkPurchaseLastMonthPurchase.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox33 = this.txtWeeklyPurchaseGraphSort;
		location = new System.Drawing.Point(373, 79);
		textBox33.Location = location;
		this.txtWeeklyPurchaseGraphSort.Name = "txtWeeklyPurchaseGraphSort";
		System.Windows.Forms.TextBox textBox34 = this.txtWeeklyPurchaseGraphSort;
		size = new System.Drawing.Size(35, 20);
		textBox34.Size = size;
		this.txtWeeklyPurchaseGraphSort.TabIndex = 11;
		this.txtWeeklyPurchaseGraphSort.Tag = "WeeklyPurchaseGraph";
		this.txtWeeklyPurchaseGraphSort.Text = "0";
		this.txtWeeklyPurchaseGraphSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox35 = this.txtBestProductsPurchaseSort;
		location = new System.Drawing.Point(146, 46);
		textBox35.Location = location;
		this.txtBestProductsPurchaseSort.Name = "txtBestProductsPurchaseSort";
		System.Windows.Forms.TextBox textBox36 = this.txtBestProductsPurchaseSort;
		size = new System.Drawing.Size(35, 20);
		textBox36.Size = size;
		this.txtBestProductsPurchaseSort.TabIndex = 11;
		this.txtBestProductsPurchaseSort.Tag = "BestProductsPurchase";
		this.txtBestProductsPurchaseSort.Text = "0";
		this.txtBestProductsPurchaseSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox37 = this.txtBestPurchaseShopSort;
		location = new System.Drawing.Point(373, 48);
		textBox37.Location = location;
		this.txtBestPurchaseShopSort.Name = "txtBestPurchaseShopSort";
		System.Windows.Forms.TextBox textBox38 = this.txtBestPurchaseShopSort;
		size = new System.Drawing.Size(35, 20);
		textBox38.Size = size;
		this.txtBestPurchaseShopSort.TabIndex = 11;
		this.txtBestPurchaseShopSort.Tag = "BestPurchaseShop";
		this.txtBestPurchaseShopSort.Text = "0";
		this.txtBestPurchaseShopSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.CheckBox checkBox33 = this.chkPurchaseLastWeekPurchase;
		location = new System.Drawing.Point(6, 79);
		checkBox33.Location = location;
		this.chkPurchaseLastWeekPurchase.Name = "chkPurchaseLastWeekPurchase";
		System.Windows.Forms.CheckBox checkBox34 = this.chkPurchaseLastWeekPurchase;
		size = new System.Drawing.Size(131, 17);
		checkBox34.Size = size;
		this.chkPurchaseLastWeekPurchase.TabIndex = 10;
		this.chkPurchaseLastWeekPurchase.Tag = "LastWeekPurchase";
		this.chkPurchaseLastWeekPurchase.Text = "Last week purchase";
		this.chkPurchaseLastWeekPurchase.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox35 = this.chkPurchaseBestProducts;
		location = new System.Drawing.Point(6, 49);
		checkBox35.Location = location;
		this.chkPurchaseBestProducts.Name = "chkPurchaseBestProducts";
		System.Windows.Forms.CheckBox checkBox36 = this.chkPurchaseBestProducts;
		size = new System.Drawing.Size(112, 17);
		checkBox36.Size = size;
		this.chkPurchaseBestProducts.TabIndex = 10;
		this.chkPurchaseBestProducts.Tag = "BestProductsPurchase";
		this.chkPurchaseBestProducts.Text = "Best10 products";
		this.chkPurchaseBestProducts.UseVisualStyleBackColor = true;
		this.chkPurchase.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox37 = this.chkPurchase;
		location = new System.Drawing.Point(63, 2);
		checkBox37.Location = location;
		this.chkPurchase.Name = "chkPurchase";
		System.Windows.Forms.CheckBox checkBox38 = this.chkPurchase;
		size = new System.Drawing.Size(15, 14);
		checkBox38.Size = size;
		this.chkPurchase.TabIndex = 9;
		this.chkPurchase.Tag = "Purchase";
		this.chkPurchase.UseVisualStyleBackColor = true;
		this.grpInventory.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.grpInventory.Controls.Add(this.grpStockRatio);
		this.grpInventory.Controls.Add(this.grpInventoryTurns);
		this.grpInventory.Controls.Add(this.chkInventoryAtCost);
		this.grpInventory.Controls.Add(this.txtSalesToStockRatioSort);
		this.grpInventory.Controls.Add(this.txtInventoryTurnsSort);
		this.grpInventory.Controls.Add(this.chkInventoryAtRetail);
		this.grpInventory.Controls.Add(this.chkSalesToStockRatio);
		this.grpInventory.Controls.Add(this.chkInventoryTurns);
		this.grpInventory.Controls.Add(this.chkInventoryTotalInventory);
		this.grpInventory.Controls.Add(this.txtInventoryAtRetailSort);
		this.grpInventory.Controls.Add(this.txtInventorySort);
		this.grpInventory.Controls.Add(this.txtInventoryAtCostSort);
		this.grpInventory.Controls.Add(this.chkInventory);
		this.grpInventory.Controls.Add(this.txtTotalInventorySort);
		System.Windows.Forms.GroupBox groupBox7 = this.grpInventory;
		location = new System.Drawing.Point(435, 10);
		groupBox7.Location = location;
		this.grpInventory.Name = "grpInventory";
		System.Windows.Forms.GroupBox groupBox8 = this.grpInventory;
		size = new System.Drawing.Size(460, 236);
		groupBox8.Size = size;
		this.grpInventory.TabIndex = 8;
		this.grpInventory.TabStop = false;
		this.grpInventory.Text = "Inventory";
		this.grpStockRatio.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
		this.grpStockRatio.Controls.Add(this.optRatioYear);
		this.grpStockRatio.Controls.Add(this.optRatioQuarter);
		this.grpStockRatio.Controls.Add(this.optRatioMonth);
		this.grpStockRatio.Controls.Add(this.txtRatioMonthSort);
		this.grpStockRatio.Controls.Add(this.txtRatioQuarterSort);
		this.grpStockRatio.Controls.Add(this.txtRatioYearSort);
		System.Windows.Forms.GroupBox groupBox9 = this.grpStockRatio;
		location = new System.Drawing.Point(232, 108);
		groupBox9.Location = location;
		this.grpStockRatio.Name = "grpStockRatio";
		System.Windows.Forms.GroupBox groupBox10 = this.grpStockRatio;
		size = new System.Drawing.Size(222, 117);
		groupBox10.Size = size;
		this.grpStockRatio.TabIndex = 11;
		this.grpStockRatio.TabStop = false;
		System.Windows.Forms.RadioButton radioButton = this.optRatioYear;
		location = new System.Drawing.Point(9, 79);
		radioButton.Location = location;
		this.optRatioYear.Name = "optRatioYear";
		System.Windows.Forms.RadioButton radioButton2 = this.optRatioYear;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.optRatioYear.TabIndex = 0;
		this.optRatioYear.TabStop = true;
		this.optRatioYear.Tag = "StockRatioYear";
		this.optRatioYear.Text = "Year";
		this.optRatioYear.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optRatioQuarter;
		location = new System.Drawing.Point(9, 54);
		radioButton3.Location = location;
		this.optRatioQuarter.Name = "optRatioQuarter";
		System.Windows.Forms.RadioButton radioButton4 = this.optRatioQuarter;
		size = new System.Drawing.Size(60, 17);
		radioButton4.Size = size;
		this.optRatioQuarter.TabIndex = 0;
		this.optRatioQuarter.TabStop = true;
		this.optRatioQuarter.Tag = "StockRatioQuarter";
		this.optRatioQuarter.Text = "Quarter";
		this.optRatioQuarter.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optRatioMonth;
		location = new System.Drawing.Point(9, 24);
		radioButton5.Location = location;
		this.optRatioMonth.Name = "optRatioMonth";
		System.Windows.Forms.RadioButton radioButton6 = this.optRatioMonth;
		size = new System.Drawing.Size(55, 17);
		radioButton6.Size = size;
		this.optRatioMonth.TabIndex = 0;
		this.optRatioMonth.TabStop = true;
		this.optRatioMonth.Tag = "SalesToStockRatio";
		this.optRatioMonth.Text = "Month";
		this.optRatioMonth.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox39 = this.txtRatioMonthSort;
		location = new System.Drawing.Point(175, 23);
		textBox39.Location = location;
		this.txtRatioMonthSort.Name = "txtRatioMonthSort";
		System.Windows.Forms.TextBox textBox40 = this.txtRatioMonthSort;
		size = new System.Drawing.Size(35, 20);
		textBox40.Size = size;
		this.txtRatioMonthSort.TabIndex = 11;
		this.txtRatioMonthSort.Tag = "SalesToStockRatio";
		this.txtRatioMonthSort.Text = "0";
		this.txtRatioMonthSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox41 = this.txtRatioQuarterSort;
		location = new System.Drawing.Point(175, 49);
		textBox41.Location = location;
		this.txtRatioQuarterSort.Name = "txtRatioQuarterSort";
		System.Windows.Forms.TextBox textBox42 = this.txtRatioQuarterSort;
		size = new System.Drawing.Size(35, 20);
		textBox42.Size = size;
		this.txtRatioQuarterSort.TabIndex = 11;
		this.txtRatioQuarterSort.Tag = "StockRatioQuarter";
		this.txtRatioQuarterSort.Text = "0";
		this.txtRatioQuarterSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox43 = this.txtRatioYearSort;
		location = new System.Drawing.Point(175, 78);
		textBox43.Location = location;
		this.txtRatioYearSort.Name = "txtRatioYearSort";
		System.Windows.Forms.TextBox textBox44 = this.txtRatioYearSort;
		size = new System.Drawing.Size(35, 20);
		textBox44.Size = size;
		this.txtRatioYearSort.TabIndex = 11;
		this.txtRatioYearSort.Tag = "StockRatioYear";
		this.txtRatioYearSort.Text = "0";
		this.txtRatioYearSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grpInventoryTurns.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
		this.grpInventoryTurns.Controls.Add(this.optInventoryTurnYear);
		this.grpInventoryTurns.Controls.Add(this.optInventoryTurnQuarter);
		this.grpInventoryTurns.Controls.Add(this.optInventoryTurnMonth);
		this.grpInventoryTurns.Controls.Add(this.txtInventoryTurnsMonthSort);
		this.grpInventoryTurns.Controls.Add(this.txtInventoryTrunsYearSort);
		this.grpInventoryTurns.Controls.Add(this.txtInventoryTurnsQuarterSort);
		System.Windows.Forms.GroupBox groupBox11 = this.grpInventoryTurns;
		location = new System.Drawing.Point(2, 108);
		groupBox11.Location = location;
		this.grpInventoryTurns.Name = "grpInventoryTurns";
		System.Windows.Forms.GroupBox groupBox12 = this.grpInventoryTurns;
		size = new System.Drawing.Size(211, 117);
		groupBox12.Size = size;
		this.grpInventoryTurns.TabIndex = 11;
		this.grpInventoryTurns.TabStop = false;
		System.Windows.Forms.RadioButton radioButton7 = this.optInventoryTurnYear;
		location = new System.Drawing.Point(4, 83);
		radioButton7.Location = location;
		this.optInventoryTurnYear.Name = "optInventoryTurnYear";
		System.Windows.Forms.RadioButton radioButton8 = this.optInventoryTurnYear;
		size = new System.Drawing.Size(84, 15);
		radioButton8.Size = size;
		this.optInventoryTurnYear.TabIndex = 0;
		this.optInventoryTurnYear.TabStop = true;
		this.optInventoryTurnYear.Tag = "InventoryTurnsYear";
		this.optInventoryTurnYear.Text = "Year";
		this.optInventoryTurnYear.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optInventoryTurnQuarter;
		location = new System.Drawing.Point(4, 56);
		radioButton9.Location = location;
		this.optInventoryTurnQuarter.Name = "optInventoryTurnQuarter";
		System.Windows.Forms.RadioButton radioButton10 = this.optInventoryTurnQuarter;
		size = new System.Drawing.Size(97, 15);
		radioButton10.Size = size;
		this.optInventoryTurnQuarter.TabIndex = 0;
		this.optInventoryTurnQuarter.TabStop = true;
		this.optInventoryTurnQuarter.Tag = "InventoryTrunsQuarter";
		this.optInventoryTurnQuarter.Text = "Quarter";
		this.optInventoryTurnQuarter.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optInventoryTurnMonth;
		location = new System.Drawing.Point(4, 30);
		radioButton11.Location = location;
		this.optInventoryTurnMonth.Name = "optInventoryTurnMonth";
		System.Windows.Forms.RadioButton radioButton12 = this.optInventoryTurnMonth;
		size = new System.Drawing.Size(92, 15);
		radioButton12.Size = size;
		this.optInventoryTurnMonth.TabIndex = 0;
		this.optInventoryTurnMonth.TabStop = true;
		this.optInventoryTurnMonth.Tag = "InventoryTrunsMonth";
		this.optInventoryTurnMonth.Text = "Month";
		this.optInventoryTurnMonth.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox45 = this.txtInventoryTurnsMonthSort;
		location = new System.Drawing.Point(162, 25);
		textBox45.Location = location;
		this.txtInventoryTurnsMonthSort.Name = "txtInventoryTurnsMonthSort";
		System.Windows.Forms.TextBox textBox46 = this.txtInventoryTurnsMonthSort;
		size = new System.Drawing.Size(35, 20);
		textBox46.Size = size;
		this.txtInventoryTurnsMonthSort.TabIndex = 11;
		this.txtInventoryTurnsMonthSort.Tag = "InventoryTrunsMonth";
		this.txtInventoryTurnsMonthSort.Text = "0";
		this.txtInventoryTurnsMonthSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox47 = this.txtInventoryTrunsYearSort;
		location = new System.Drawing.Point(162, 79);
		textBox47.Location = location;
		this.txtInventoryTrunsYearSort.Name = "txtInventoryTrunsYearSort";
		System.Windows.Forms.TextBox textBox48 = this.txtInventoryTrunsYearSort;
		size = new System.Drawing.Size(35, 20);
		textBox48.Size = size;
		this.txtInventoryTrunsYearSort.TabIndex = 11;
		this.txtInventoryTrunsYearSort.Tag = "InventoryTurnsYear";
		this.txtInventoryTrunsYearSort.Text = "0";
		this.txtInventoryTrunsYearSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox49 = this.txtInventoryTurnsQuarterSort;
		location = new System.Drawing.Point(162, 53);
		textBox49.Location = location;
		this.txtInventoryTurnsQuarterSort.Name = "txtInventoryTurnsQuarterSort";
		System.Windows.Forms.TextBox textBox50 = this.txtInventoryTurnsQuarterSort;
		size = new System.Drawing.Size(35, 20);
		textBox50.Size = size;
		this.txtInventoryTurnsQuarterSort.TabIndex = 11;
		this.txtInventoryTurnsQuarterSort.Tag = "InventoryTrunsQuarter";
		this.txtInventoryTurnsQuarterSort.Text = "0";
		this.txtInventoryTurnsQuarterSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.CheckBox checkBox39 = this.chkInventoryAtCost;
		location = new System.Drawing.Point(243, 31);
		checkBox39.Location = location;
		this.chkInventoryAtCost.Name = "chkInventoryAtCost";
		System.Windows.Forms.CheckBox checkBox40 = this.chkInventoryAtCost;
		size = new System.Drawing.Size(147, 17);
		checkBox40.Size = size;
		this.chkInventoryAtCost.TabIndex = 10;
		this.chkInventoryAtCost.Tag = "InventoryAtCost";
		this.chkInventoryAtCost.Text = "Inventory at cost";
		this.chkInventoryAtCost.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox51 = this.txtSalesToStockRatioSort;
		location = new System.Drawing.Point(407, 58);
		textBox51.Location = location;
		this.txtSalesToStockRatioSort.Name = "txtSalesToStockRatioSort";
		System.Windows.Forms.TextBox textBox52 = this.txtSalesToStockRatioSort;
		size = new System.Drawing.Size(35, 20);
		textBox52.Size = size;
		this.txtSalesToStockRatioSort.TabIndex = 11;
		this.txtSalesToStockRatioSort.Tag = "SalesToStockRatio";
		this.txtSalesToStockRatioSort.Text = "0";
		this.txtSalesToStockRatioSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox53 = this.txtInventoryTurnsSort;
		location = new System.Drawing.Point(162, 83);
		textBox53.Location = location;
		this.txtInventoryTurnsSort.Name = "txtInventoryTurnsSort";
		System.Windows.Forms.TextBox textBox54 = this.txtInventoryTurnsSort;
		size = new System.Drawing.Size(35, 20);
		textBox54.Size = size;
		this.txtInventoryTurnsSort.TabIndex = 11;
		this.txtInventoryTurnsSort.Tag = "InventoryTurns";
		this.txtInventoryTurnsSort.Text = "0";
		this.txtInventoryTurnsSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.CheckBox checkBox41 = this.chkInventoryAtRetail;
		location = new System.Drawing.Point(6, 53);
		checkBox41.Location = location;
		this.chkInventoryAtRetail.Name = "chkInventoryAtRetail";
		System.Windows.Forms.CheckBox checkBox42 = this.chkInventoryAtRetail;
		size = new System.Drawing.Size(150, 22);
		checkBox42.Size = size;
		this.chkInventoryAtRetail.TabIndex = 10;
		this.chkInventoryAtRetail.Tag = "InventoryAtRetail";
		this.chkInventoryAtRetail.Text = "Inventory at retail";
		this.chkInventoryAtRetail.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox43 = this.chkSalesToStockRatio;
		location = new System.Drawing.Point(243, 56);
		checkBox43.Location = location;
		this.chkSalesToStockRatio.Name = "chkSalesToStockRatio";
		System.Windows.Forms.CheckBox checkBox44 = this.chkSalesToStockRatio;
		size = new System.Drawing.Size(147, 17);
		checkBox44.Size = size;
		this.chkSalesToStockRatio.TabIndex = 10;
		this.chkSalesToStockRatio.Tag = "SalesToStockRatio";
		this.chkSalesToStockRatio.Text = "Sales to stock ratio of last";
		this.chkSalesToStockRatio.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox45 = this.chkInventoryTurns;
		location = new System.Drawing.Point(6, 80);
		checkBox45.Location = location;
		this.chkInventoryTurns.Name = "chkInventoryTurns";
		System.Windows.Forms.CheckBox checkBox46 = this.chkInventoryTurns;
		size = new System.Drawing.Size(150, 22);
		checkBox46.Size = size;
		this.chkInventoryTurns.TabIndex = 10;
		this.chkInventoryTurns.Tag = "InventoryTurns";
		this.chkInventoryTurns.Text = "Inventory truns";
		this.chkInventoryTurns.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox47 = this.chkInventoryTotalInventory;
		location = new System.Drawing.Point(6, 26);
		checkBox47.Location = location;
		this.chkInventoryTotalInventory.Name = "chkInventoryTotalInventory";
		System.Windows.Forms.CheckBox checkBox48 = this.chkInventoryTotalInventory;
		size = new System.Drawing.Size(150, 22);
		checkBox48.Size = size;
		this.chkInventoryTotalInventory.TabIndex = 10;
		this.chkInventoryTotalInventory.Tag = "TotalInventory";
		this.chkInventoryTotalInventory.Text = "Total inventory";
		this.chkInventoryTotalInventory.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox55 = this.txtInventoryAtRetailSort;
		location = new System.Drawing.Point(162, 56);
		textBox55.Location = location;
		this.txtInventoryAtRetailSort.Name = "txtInventoryAtRetailSort";
		System.Windows.Forms.TextBox textBox56 = this.txtInventoryAtRetailSort;
		size = new System.Drawing.Size(35, 20);
		textBox56.Size = size;
		this.txtInventoryAtRetailSort.TabIndex = 11;
		this.txtInventoryAtRetailSort.Tag = "InventoryAtRetail";
		this.txtInventoryAtRetailSort.Text = "0";
		this.txtInventoryAtRetailSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox57 = this.txtInventorySort;
		location = new System.Drawing.Point(84, 0);
		textBox57.Location = location;
		this.txtInventorySort.Name = "txtInventorySort";
		System.Windows.Forms.TextBox textBox58 = this.txtInventorySort;
		size = new System.Drawing.Size(35, 20);
		textBox58.Size = size;
		this.txtInventorySort.TabIndex = 11;
		this.txtInventorySort.Tag = "Inventory";
		this.txtInventorySort.Text = "0";
		this.txtInventorySort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox59 = this.txtInventoryAtCostSort;
		location = new System.Drawing.Point(407, 28);
		textBox59.Location = location;
		this.txtInventoryAtCostSort.Name = "txtInventoryAtCostSort";
		System.Windows.Forms.TextBox textBox60 = this.txtInventoryAtCostSort;
		size = new System.Drawing.Size(35, 20);
		textBox60.Size = size;
		this.txtInventoryAtCostSort.TabIndex = 11;
		this.txtInventoryAtCostSort.Tag = "InventoryAtCost";
		this.txtInventoryAtCostSort.Text = "0";
		this.txtInventoryAtCostSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.chkInventory.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox49 = this.chkInventory;
		location = new System.Drawing.Point(63, 0);
		checkBox49.Location = location;
		this.chkInventory.Name = "chkInventory";
		System.Windows.Forms.CheckBox checkBox50 = this.chkInventory;
		size = new System.Drawing.Size(15, 14);
		checkBox50.Size = size;
		this.chkInventory.TabIndex = 9;
		this.chkInventory.Tag = "Inventory";
		this.chkInventory.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox61 = this.txtTotalInventorySort;
		location = new System.Drawing.Point(162, 28);
		textBox61.Location = location;
		this.txtTotalInventorySort.Name = "txtTotalInventorySort";
		System.Windows.Forms.TextBox textBox62 = this.txtTotalInventorySort;
		size = new System.Drawing.Size(35, 20);
		textBox62.Size = size;
		this.txtTotalInventorySort.TabIndex = 11;
		this.txtTotalInventorySort.Tag = "TotalInventory";
		this.txtTotalInventorySort.Text = "0";
		this.txtTotalInventorySort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grpAccounts.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.grpAccounts.Controls.Add(this.chkAccountsReceivables);
		this.grpAccounts.Controls.Add(this.chkAccountsCreditCardReceivables);
		this.grpAccounts.Controls.Add(this.txtReceivablesSort);
		this.grpAccounts.Controls.Add(this.txtAccountSort);
		this.grpAccounts.Controls.Add(this.chkAccountsPayables);
		this.grpAccounts.Controls.Add(this.txtPayablesSort);
		this.grpAccounts.Controls.Add(this.txtCreditCardSort);
		this.grpAccounts.Controls.Add(this.chkAccounts);
		System.Windows.Forms.GroupBox groupBox13 = this.grpAccounts;
		location = new System.Drawing.Point(435, 326);
		groupBox13.Location = location;
		this.grpAccounts.Name = "grpAccounts";
		System.Windows.Forms.GroupBox groupBox14 = this.grpAccounts;
		size = new System.Drawing.Size(460, 92);
		groupBox14.Size = size;
		this.grpAccounts.TabIndex = 8;
		this.grpAccounts.TabStop = false;
		this.grpAccounts.Text = "Accounts";
		System.Windows.Forms.CheckBox checkBox51 = this.chkAccountsReceivables;
		location = new System.Drawing.Point(246, 29);
		checkBox51.Location = location;
		this.chkAccountsReceivables.Name = "chkAccountsReceivables";
		System.Windows.Forms.CheckBox checkBox52 = this.chkAccountsReceivables;
		size = new System.Drawing.Size(144, 18);
		checkBox52.Size = size;
		this.chkAccountsReceivables.TabIndex = 10;
		this.chkAccountsReceivables.Tag = "Receivables";
		this.chkAccountsReceivables.Text = "Receivables";
		this.chkAccountsReceivables.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox53 = this.chkAccountsCreditCardReceivables;
		location = new System.Drawing.Point(6, 56);
		checkBox53.Location = location;
		this.chkAccountsCreditCardReceivables.Name = "chkAccountsCreditCardReceivables";
		System.Windows.Forms.CheckBox checkBox54 = this.chkAccountsCreditCardReceivables;
		size = new System.Drawing.Size(137, 17);
		checkBox54.Size = size;
		this.chkAccountsCreditCardReceivables.TabIndex = 10;
		this.chkAccountsCreditCardReceivables.Tag = "CreditCardReceivables";
		this.chkAccountsCreditCardReceivables.Text = "Credit card receivables";
		this.chkAccountsCreditCardReceivables.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox63 = this.txtReceivablesSort;
		location = new System.Drawing.Point(407, 25);
		textBox63.Location = location;
		this.txtReceivablesSort.Name = "txtReceivablesSort";
		System.Windows.Forms.TextBox textBox64 = this.txtReceivablesSort;
		size = new System.Drawing.Size(35, 20);
		textBox64.Size = size;
		this.txtReceivablesSort.TabIndex = 11;
		this.txtReceivablesSort.Tag = "Receivables";
		this.txtReceivablesSort.Text = "0";
		this.txtReceivablesSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox65 = this.txtAccountSort;
		location = new System.Drawing.Point(88, 1);
		textBox65.Location = location;
		this.txtAccountSort.Name = "txtAccountSort";
		System.Windows.Forms.TextBox textBox66 = this.txtAccountSort;
		size = new System.Drawing.Size(35, 20);
		textBox66.Size = size;
		this.txtAccountSort.TabIndex = 11;
		this.txtAccountSort.Tag = "Accounts";
		this.txtAccountSort.Text = "0";
		this.txtAccountSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.CheckBox checkBox55 = this.chkAccountsPayables;
		location = new System.Drawing.Point(6, 27);
		checkBox55.Location = location;
		this.chkAccountsPayables.Name = "chkAccountsPayables";
		System.Windows.Forms.CheckBox checkBox56 = this.chkAccountsPayables;
		size = new System.Drawing.Size(137, 18);
		checkBox56.Size = size;
		this.chkAccountsPayables.TabIndex = 10;
		this.chkAccountsPayables.Tag = "Payables";
		this.chkAccountsPayables.Text = "Payables";
		this.chkAccountsPayables.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox67 = this.txtPayablesSort;
		location = new System.Drawing.Point(162, 25);
		textBox67.Location = location;
		this.txtPayablesSort.Name = "txtPayablesSort";
		System.Windows.Forms.TextBox textBox68 = this.txtPayablesSort;
		size = new System.Drawing.Size(35, 20);
		textBox68.Size = size;
		this.txtPayablesSort.TabIndex = 11;
		this.txtPayablesSort.Tag = "Payables";
		this.txtPayablesSort.Text = "0";
		this.txtPayablesSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox69 = this.txtCreditCardSort;
		location = new System.Drawing.Point(162, 54);
		textBox69.Location = location;
		this.txtCreditCardSort.Name = "txtCreditCardSort";
		System.Windows.Forms.TextBox textBox70 = this.txtCreditCardSort;
		size = new System.Drawing.Size(35, 20);
		textBox70.Size = size;
		this.txtCreditCardSort.TabIndex = 11;
		this.txtCreditCardSort.Tag = "CreditCardReceivables";
		this.txtCreditCardSort.Text = "0";
		this.txtCreditCardSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.chkAccounts.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox57 = this.chkAccounts;
		location = new System.Drawing.Point(63, 0);
		checkBox57.Location = location;
		this.chkAccounts.Name = "chkAccounts";
		System.Windows.Forms.CheckBox checkBox58 = this.chkAccounts;
		size = new System.Drawing.Size(15, 14);
		checkBox58.Size = size;
		this.chkAccounts.TabIndex = 9;
		this.chkAccounts.Tag = "Accounts";
		this.chkAccounts.UseVisualStyleBackColor = true;
		this.grpCustomerClub.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.grpCustomerClub.Controls.Add(this.chkCustomerClubBestCustomers);
		this.grpCustomerClub.Controls.Add(this.chkCustomerClub);
		this.grpCustomerClub.Controls.Add(this.txtCustomerClubSort);
		this.grpCustomerClub.Controls.Add(this.txtBestCustomersSort);
		System.Windows.Forms.GroupBox groupBox15 = this.grpCustomerClub;
		location = new System.Drawing.Point(435, 256);
		groupBox15.Location = location;
		this.grpCustomerClub.Name = "grpCustomerClub";
		System.Windows.Forms.GroupBox groupBox16 = this.grpCustomerClub;
		size = new System.Drawing.Size(460, 64);
		groupBox16.Size = size;
		this.grpCustomerClub.TabIndex = 8;
		this.grpCustomerClub.TabStop = false;
		this.grpCustomerClub.Text = "Customer club";
		System.Windows.Forms.CheckBox checkBox59 = this.chkCustomerClubBestCustomers;
		location = new System.Drawing.Point(6, 28);
		checkBox59.Location = location;
		this.chkCustomerClubBestCustomers.Name = "chkCustomerClubBestCustomers";
		System.Windows.Forms.CheckBox checkBox60 = this.chkCustomerClubBestCustomers;
		size = new System.Drawing.Size(143, 17);
		checkBox60.Size = size;
		this.chkCustomerClubBestCustomers.TabIndex = 10;
		this.chkCustomerClubBestCustomers.Tag = "BestCustomers";
		this.chkCustomerClubBestCustomers.Text = "Best 10 customers";
		this.chkCustomerClubBestCustomers.UseVisualStyleBackColor = true;
		this.chkCustomerClub.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox61 = this.chkCustomerClub;
		location = new System.Drawing.Point(87, 0);
		checkBox61.Location = location;
		this.chkCustomerClub.Name = "chkCustomerClub";
		System.Windows.Forms.CheckBox checkBox62 = this.chkCustomerClub;
		size = new System.Drawing.Size(15, 14);
		checkBox62.Size = size;
		this.chkCustomerClub.TabIndex = 9;
		this.chkCustomerClub.Tag = "CustomerClub";
		this.chkCustomerClub.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox71 = this.txtCustomerClubSort;
		location = new System.Drawing.Point(108, 0);
		textBox71.Location = location;
		this.txtCustomerClubSort.Name = "txtCustomerClubSort";
		System.Windows.Forms.TextBox textBox72 = this.txtCustomerClubSort;
		size = new System.Drawing.Size(35, 20);
		textBox72.Size = size;
		this.txtCustomerClubSort.TabIndex = 11;
		this.txtCustomerClubSort.Tag = "CustomerClub";
		this.txtCustomerClubSort.Text = "0";
		this.txtCustomerClubSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox73 = this.txtBestCustomersSort;
		location = new System.Drawing.Point(162, 25);
		textBox73.Location = location;
		this.txtBestCustomersSort.Name = "txtBestCustomersSort";
		System.Windows.Forms.TextBox textBox74 = this.txtBestCustomersSort;
		size = new System.Drawing.Size(35, 20);
		textBox74.Size = size;
		this.txtBestCustomersSort.TabIndex = 11;
		this.txtBestCustomersSort.Tag = "BestCustomers";
		this.txtBestCustomersSort.Text = "0";
		this.txtBestCustomersSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1030, 550);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 12;
		this.TabPage1.Controls.Add(this.grpAccounts);
		this.TabPage1.Controls.Add(this.grpCustomerClub);
		this.TabPage1.Controls.Add(this.grpInventory);
		this.TabPage1.Controls.Add(this.grpSales);
		this.TabPage1.Controls.Add(this.grpPurchase);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1022, 524);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Dashboard Configuration";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.grpMaster);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.Name = "frmDashBoardConfiguration";
		this.Text = "Dashboard Configuration";
		this.Panel1.ResumeLayout(false);
		this.grpMaster.ResumeLayout(false);
		this.grpMaster.PerformLayout();
		this.grpSales.ResumeLayout(false);
		this.grpSales.PerformLayout();
		this.grpPurchase.ResumeLayout(false);
		this.grpPurchase.PerformLayout();
		this.grpInventory.ResumeLayout(false);
		this.grpInventory.PerformLayout();
		this.grpStockRatio.ResumeLayout(false);
		this.grpStockRatio.PerformLayout();
		this.grpInventoryTurns.ResumeLayout(false);
		this.grpInventoryTurns.PerformLayout();
		this.grpAccounts.ResumeLayout(false);
		this.grpAccounts.PerformLayout();
		this.grpCustomerClub.ResumeLayout(false);
		this.grpCustomerClub.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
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
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		return true;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		btnFirst.Enabled = false;
		btnNext.Enabled = false;
		btnPrevious.Enabled = false;
		btnLast.Enabled = false;
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnNew.Enabled = false;
		btnCancel.Enabled = false;
		if (mobjControlList["btnUpdate"] == null)
		{
			btnUpdate.Enabled = false;
		}
		else
		{
			btnUpdate.Enabled = true;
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

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void FillModelLocal(Control obj)
	{
		foreach (Control control in obj.Controls)
		{
			if (control.HasChildren)
			{
				FillModelLocal(control);
			}
			mobjSysConfg = new SystemConfiguration();
			if (control is TextBox)
			{
				mobjSysConfg.Config_Name = Conversions.ToString(control.Tag);
				mobjSysConfg.Config_Value = Strings.Replace(control.Text, "'", "''");
				mobjSysConfg.Saved_In = "SortOrder";
				objModelArray.Add(mobjSysConfg);
			}
			else if (control is CheckBox)
			{
				CheckBox checkBox = (CheckBox)control;
				mobjSysConfg.Config_Name = Conversions.ToString(checkBox.Tag);
				mobjSysConfg.Config_Value = Conversions.ToString(checkBox.Checked);
				mobjSysConfg.Saved_In = "Value";
				objModelArray.Add(mobjSysConfg);
			}
			else if (control is RadioButton)
			{
				RadioButton radioButton = (RadioButton)control;
				mobjSysConfg.Config_Name = Conversions.ToString(radioButton.Tag);
				mobjSysConfg.Config_Value = Conversions.ToString(radioButton.Checked);
				mobjSysConfg.Saved_In = "Value";
				objModelArray.Add(mobjSysConfg);
			}
		}
		mobjSysConfg.SELECTEDRECORD_ARRAYLIST = objModelArray;
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.U))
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

	private void DisplayRecord()
	{
		try
		{
			DataView dashboardConfiguration = GetDashboardConfiguration();
			dashboardConfiguration.RowFilter = "Key = '" + chkMaster.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkMaster.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtMasterSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkMasterCustomers.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkMasterCustomers.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtNoOfCustomersSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkMasterSuppliers.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkMasterSuppliers.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtNoOfSuppliersSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkMasterProducts.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkMasterProducts.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtNoOfProductsSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkMasterSKUs.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkMasterSKUs.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtNoOfSKUsSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkSales.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkSales.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtSalesSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkSalesBestProducts.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkSalesBestProducts.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtBestProductsSalesSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkSalesLastWeekSale.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkSalesLastWeekSale.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtLastWeekSalesSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkSalesLastMonthSales.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkSalesLastMonthSales.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtLastMonthSalesSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkSalesBestSaleShop.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkSalesBestSaleShop.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtBestSalesShopSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkSalesWeeklySalesGraph.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkSalesWeeklySalesGraph.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtWeeklySalesGraphSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkSalesMonthlySalesGraph.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkSalesMonthlySalesGraph.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtMonthlySalesGraphSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkPurchase.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkPurchase.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtPurchaseSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkPurchaseBestProducts.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkPurchaseBestProducts.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtBestProductsPurchaseSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkPurchaseLastWeekPurchase.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkPurchaseLastWeekPurchase.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtLastWeekPurchaseSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkPurchaseLastMonthPurchase.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkPurchaseLastMonthPurchase.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtLastMonthPurchaseSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkPurchaseBestPurchaseShop.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkPurchaseBestPurchaseShop.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtBestPurchaseShopSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkPurchaseWeeklyPurchaseGraph.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkPurchaseWeeklyPurchaseGraph.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtWeeklyPurchaseGraphSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkPurchaseMonthlyPurchaseGraph.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkPurchaseMonthlyPurchaseGraph.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtMonthlyPurchaseGraphSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkInventory.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkInventory.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtInventorySort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkInventoryTotalInventory.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkInventoryTotalInventory.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtTotalInventorySort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkInventoryAtCost.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkInventoryAtCost.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtInventoryAtCostSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkInventoryAtRetail.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkInventoryAtRetail.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtInventoryAtRetailSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkInventoryTurns.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkInventoryTurns.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtInventoryTurnsSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + optInventoryTurnMonth.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				optInventoryTurnMonth.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtInventoryTurnsMonthSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + optInventoryTurnQuarter.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				optInventoryTurnQuarter.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtInventoryTurnsQuarterSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + optInventoryTurnYear.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				optInventoryTurnYear.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtInventoryTrunsYearSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkSalesToStockRatio.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkSalesToStockRatio.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtSalesToStockRatioSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + optRatioMonth.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				optRatioMonth.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtRatioMonthSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + optRatioQuarter.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				optRatioQuarter.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtRatioQuarterSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + optRatioYear.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				optRatioYear.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtRatioYearSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkAccounts.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkAccounts.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtAccountSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkAccountsPayables.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkAccountsPayables.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtPayablesSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkAccountsReceivables.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkAccountsReceivables.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtReceivablesSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkAccountsCreditCardReceivables.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkAccountsCreditCardReceivables.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtCreditCardSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkCustomerClub.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkCustomerClub.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtCustomerClubSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
			dashboardConfiguration.RowFilter = "Key = '" + chkCustomerClubBestCustomers.Tag.ToString() + "'";
			if (dashboardConfiguration.Count != 0)
			{
				chkCustomerClubBestCustomers.Checked = Conversions.ToBoolean(dashboardConfiguration[0][1]);
				txtBestCustomersSort.Text = Conversions.ToString(dashboardConfiguration[0][2]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmSystemConfiguration_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.U))
		{
			if (btnUpdate.Enabled)
			{
				Update();
			}
		}
		else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
		{
			Close();
		}
	}

	private void frmSystemConfiguration_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		FillCombos();
		DisplayRecord();
		ReSetControls();
	}

	private void frmSystemConfiguration_Resize(object sender, EventArgs e)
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
				DisplayRecord();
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
			mobjSysConfg = null;
		}
	}

	public static DataView GetDashboardConfiguration()
	{
		DataView result = default(DataView);
		return result;
	}

	private void txtMasterSort_Leave(object sender, EventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			double result = 0.0;
			double.TryParse(textBox.Text.Trim(), out result);
			textBox.Text = result.ToString("###,###,##0.00");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowValidationMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
