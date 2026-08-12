using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmWelcome : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("pnlDefProduct")]
	private Panel _pnlDefProduct;

	[AccessedThroughProperty("pnlProductBarcodes")]
	private Panel _pnlProductBarcodes;

	[AccessedThroughProperty("pnlClose")]
	private Panel _pnlClose;

	[AccessedThroughProperty("pbClientImage")]
	private PictureBox _pbClientImage;

	[AccessedThroughProperty("pnlA06ShopExpRpt")]
	private Panel _pnlA06ShopExpRpt;

	[AccessedThroughProperty("pnlPO")]
	private Panel _pnlPO;

	[AccessedThroughProperty("pnlGRN")]
	private Panel _pnlGRN;

	[AccessedThroughProperty("pnlC11ShopSalesRpt")]
	private Panel _pnlC11ShopSalesRpt;

	[AccessedThroughProperty("pnlC31DayWiseSalesRpt")]
	private Panel _pnlC31DayWiseSalesRpt;

	[AccessedThroughProperty("pnlC22SalesStockRpt")]
	private Panel _pnlC22SalesStockRpt;

	[AccessedThroughProperty("pnlD07ShopInvRpt")]
	private Panel _pnlD07ShopInvRpt;

	[AccessedThroughProperty("pnlD26InvSnapshotRpt")]
	private Panel _pnlD26InvSnapshotRpt;

	[AccessedThroughProperty("pnlB11BinCardRpt")]
	private Panel _pnlB11BinCardRpt;

	[AccessedThroughProperty("pnlE06DayWiseMovRpt")]
	private Panel _pnlE06DayWiseMovRpt;

	[AccessedThroughProperty("pnlE17ArticleMovRpt")]
	private Panel _pnlE17ArticleMovRpt;

	[AccessedThroughProperty("pnlIncomeStmtRpt")]
	private Panel _pnlIncomeStmtRpt;

	[AccessedThroughProperty("pnlF02GRNInvoiceWise")]
	private Panel _pnlF02GRNInvoiceWise;

	[AccessedThroughProperty("pnlF04GRNDateWise")]
	private Panel _pnlF04GRNDateWise;

	[AccessedThroughProperty("pnlSalesNReturn")]
	private Panel _pnlSalesNReturn;

	[AccessedThroughProperty("pnlDefSupplier")]
	private Panel _pnlDefSupplier;

	[AccessedThroughProperty("pnlSupplierPayments")]
	private Panel _pnlSupplierPayments;

	[AccessedThroughProperty("pnlA04AccountLedger")]
	private Panel _pnlA04AccountLedger;

	[AccessedThroughProperty("pnlDefAcctHeads")]
	private Panel _pnlDefAcctHeads;

	[AccessedThroughProperty("pnlAcctTransactions")]
	private Panel _pnlAcctTransactions;

	[AccessedThroughProperty("pnlReorderLevel")]
	private Panel _pnlReorderLevel;

	[AccessedThroughProperty("pnlStockAudit")]
	private Panel _pnlStockAudit;

	[AccessedThroughProperty("pnlCreateCustomer")]
	private Panel _pnlCreateCustomer;

	[AccessedThroughProperty("pnlCustomerOpeningBal")]
	private Panel _pnlCustomerOpeningBal;

	[AccessedThroughProperty("pnlCustomerReceipt")]
	private Panel _pnlCustomerReceipt;

	[AccessedThroughProperty("pnlA03CustomerLedger")]
	private Panel _pnlA03CustomerLedger;

	[AccessedThroughProperty("pnlPOSClosing")]
	private Panel _pnlPOSClosing;

	[AccessedThroughProperty("pnlShopClosing")]
	private Panel _pnlShopClosing;

	[AccessedThroughProperty("pnlSupplierOpeningBal")]
	private Panel _pnlSupplierOpeningBal;

	internal virtual Panel pnlDefProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlDefProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlDefProduct != null)
			{
				_pnlDefProduct.Click -= value2;
				_pnlDefProduct.MouseLeave -= value3;
				_pnlDefProduct.MouseHover -= value4;
			}
			_pnlDefProduct = value;
			if (_pnlDefProduct != null)
			{
				_pnlDefProduct.Click += value2;
				_pnlDefProduct.MouseLeave += value3;
				_pnlDefProduct.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlProductBarcodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlProductBarcodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlProductBarcodes != null)
			{
				_pnlProductBarcodes.Click -= value2;
				_pnlProductBarcodes.MouseLeave -= value3;
				_pnlProductBarcodes.MouseHover -= value4;
			}
			_pnlProductBarcodes = value;
			if (_pnlProductBarcodes != null)
			{
				_pnlProductBarcodes.Click += value2;
				_pnlProductBarcodes.MouseLeave += value3;
				_pnlProductBarcodes.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnlClose_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlClose != null)
			{
				_pnlClose.Click -= value2;
				_pnlClose.MouseLeave -= value3;
				_pnlClose.MouseHover -= value4;
			}
			_pnlClose = value;
			if (_pnlClose != null)
			{
				_pnlClose.Click += value2;
				_pnlClose.MouseLeave += value3;
				_pnlClose.MouseHover += value4;
			}
		}
	}

	internal virtual PictureBox pbClientImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbClientImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbClientImage = value;
		}
	}

	internal virtual Panel pnlA06ShopExpRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlA06ShopExpRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlA06ShopExpRpt != null)
			{
				_pnlA06ShopExpRpt.Click -= value2;
				_pnlA06ShopExpRpt.MouseLeave -= value3;
				_pnlA06ShopExpRpt.MouseHover -= value4;
			}
			_pnlA06ShopExpRpt = value;
			if (_pnlA06ShopExpRpt != null)
			{
				_pnlA06ShopExpRpt.Click += value2;
				_pnlA06ShopExpRpt.MouseLeave += value3;
				_pnlA06ShopExpRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlPO != null)
			{
				_pnlPO.Click -= value2;
				_pnlPO.MouseLeave -= value3;
				_pnlPO.MouseHover -= value4;
			}
			_pnlPO = value;
			if (_pnlPO != null)
			{
				_pnlPO.Click += value2;
				_pnlPO.MouseLeave += value3;
				_pnlPO.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlGRN != null)
			{
				_pnlGRN.Click -= value2;
				_pnlGRN.MouseLeave -= value3;
				_pnlGRN.MouseHover -= value4;
			}
			_pnlGRN = value;
			if (_pnlGRN != null)
			{
				_pnlGRN.Click += value2;
				_pnlGRN.MouseLeave += value3;
				_pnlGRN.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlC11ShopSalesRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlC11ShopSalesRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlC11ShopSalesRpt != null)
			{
				_pnlC11ShopSalesRpt.Click -= value2;
				_pnlC11ShopSalesRpt.MouseLeave -= value3;
				_pnlC11ShopSalesRpt.MouseHover -= value4;
			}
			_pnlC11ShopSalesRpt = value;
			if (_pnlC11ShopSalesRpt != null)
			{
				_pnlC11ShopSalesRpt.Click += value2;
				_pnlC11ShopSalesRpt.MouseLeave += value3;
				_pnlC11ShopSalesRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlC31DayWiseSalesRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlC31DayWiseSalesRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlC31DayWiseSalesRpt != null)
			{
				_pnlC31DayWiseSalesRpt.Click -= value2;
				_pnlC31DayWiseSalesRpt.MouseLeave -= value3;
				_pnlC31DayWiseSalesRpt.MouseHover -= value4;
			}
			_pnlC31DayWiseSalesRpt = value;
			if (_pnlC31DayWiseSalesRpt != null)
			{
				_pnlC31DayWiseSalesRpt.Click += value2;
				_pnlC31DayWiseSalesRpt.MouseLeave += value3;
				_pnlC31DayWiseSalesRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlC22SalesStockRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlC22SalesStockRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlC22SalesStockRpt != null)
			{
				_pnlC22SalesStockRpt.Click -= value2;
				_pnlC22SalesStockRpt.MouseLeave -= value3;
				_pnlC22SalesStockRpt.MouseHover -= value4;
			}
			_pnlC22SalesStockRpt = value;
			if (_pnlC22SalesStockRpt != null)
			{
				_pnlC22SalesStockRpt.Click += value2;
				_pnlC22SalesStockRpt.MouseLeave += value3;
				_pnlC22SalesStockRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlD07ShopInvRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlD07ShopInvRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlD07ShopInvRpt != null)
			{
				_pnlD07ShopInvRpt.Click -= value2;
				_pnlD07ShopInvRpt.MouseLeave -= value3;
				_pnlD07ShopInvRpt.MouseHover -= value4;
			}
			_pnlD07ShopInvRpt = value;
			if (_pnlD07ShopInvRpt != null)
			{
				_pnlD07ShopInvRpt.Click += value2;
				_pnlD07ShopInvRpt.MouseLeave += value3;
				_pnlD07ShopInvRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlD26InvSnapshotRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlD26InvSnapshotRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlD26InvSnapshotRpt != null)
			{
				_pnlD26InvSnapshotRpt.Click -= value2;
				_pnlD26InvSnapshotRpt.MouseLeave -= value3;
				_pnlD26InvSnapshotRpt.MouseHover -= value4;
			}
			_pnlD26InvSnapshotRpt = value;
			if (_pnlD26InvSnapshotRpt != null)
			{
				_pnlD26InvSnapshotRpt.Click += value2;
				_pnlD26InvSnapshotRpt.MouseLeave += value3;
				_pnlD26InvSnapshotRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlB11BinCardRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlB11BinCardRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlB11BinCardRpt != null)
			{
				_pnlB11BinCardRpt.Click -= value2;
				_pnlB11BinCardRpt.MouseLeave -= value3;
				_pnlB11BinCardRpt.MouseHover -= value4;
			}
			_pnlB11BinCardRpt = value;
			if (_pnlB11BinCardRpt != null)
			{
				_pnlB11BinCardRpt.Click += value2;
				_pnlB11BinCardRpt.MouseLeave += value3;
				_pnlB11BinCardRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlE06DayWiseMovRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlE06DayWiseMovRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlE06DayWiseMovRpt != null)
			{
				_pnlE06DayWiseMovRpt.Click -= value2;
				_pnlE06DayWiseMovRpt.MouseLeave -= value3;
				_pnlE06DayWiseMovRpt.MouseHover -= value4;
			}
			_pnlE06DayWiseMovRpt = value;
			if (_pnlE06DayWiseMovRpt != null)
			{
				_pnlE06DayWiseMovRpt.Click += value2;
				_pnlE06DayWiseMovRpt.MouseLeave += value3;
				_pnlE06DayWiseMovRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlE17ArticleMovRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlE17ArticleMovRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlE17ArticleMovRpt != null)
			{
				_pnlE17ArticleMovRpt.Click -= value2;
				_pnlE17ArticleMovRpt.MouseLeave -= value3;
				_pnlE17ArticleMovRpt.MouseHover -= value4;
			}
			_pnlE17ArticleMovRpt = value;
			if (_pnlE17ArticleMovRpt != null)
			{
				_pnlE17ArticleMovRpt.Click += value2;
				_pnlE17ArticleMovRpt.MouseLeave += value3;
				_pnlE17ArticleMovRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlIncomeStmtRpt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlIncomeStmtRpt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlIncomeStmtRpt != null)
			{
				_pnlIncomeStmtRpt.Click -= value2;
				_pnlIncomeStmtRpt.MouseLeave -= value3;
				_pnlIncomeStmtRpt.MouseHover -= value4;
			}
			_pnlIncomeStmtRpt = value;
			if (_pnlIncomeStmtRpt != null)
			{
				_pnlIncomeStmtRpt.Click += value2;
				_pnlIncomeStmtRpt.MouseLeave += value3;
				_pnlIncomeStmtRpt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlF02GRNInvoiceWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlF02GRNInvoiceWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlF02GRNInvoiceWise != null)
			{
				_pnlF02GRNInvoiceWise.Click -= value2;
				_pnlF02GRNInvoiceWise.MouseLeave -= value3;
				_pnlF02GRNInvoiceWise.MouseHover -= value4;
			}
			_pnlF02GRNInvoiceWise = value;
			if (_pnlF02GRNInvoiceWise != null)
			{
				_pnlF02GRNInvoiceWise.Click += value2;
				_pnlF02GRNInvoiceWise.MouseLeave += value3;
				_pnlF02GRNInvoiceWise.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlF04GRNDateWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlF04GRNDateWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlF04GRNDateWise != null)
			{
				_pnlF04GRNDateWise.Click -= value2;
				_pnlF04GRNDateWise.MouseLeave -= value3;
				_pnlF04GRNDateWise.MouseHover -= value4;
			}
			_pnlF04GRNDateWise = value;
			if (_pnlF04GRNDateWise != null)
			{
				_pnlF04GRNDateWise.Click += value2;
				_pnlF04GRNDateWise.MouseLeave += value3;
				_pnlF04GRNDateWise.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlSalesNReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlSalesNReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlSalesNReturn != null)
			{
				_pnlSalesNReturn.Click -= value2;
				_pnlSalesNReturn.MouseLeave -= value3;
				_pnlSalesNReturn.MouseHover -= value4;
			}
			_pnlSalesNReturn = value;
			if (_pnlSalesNReturn != null)
			{
				_pnlSalesNReturn.Click += value2;
				_pnlSalesNReturn.MouseLeave += value3;
				_pnlSalesNReturn.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlDefSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlDefSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlDefSupplier != null)
			{
				_pnlDefSupplier.Click -= value2;
				_pnlDefSupplier.MouseLeave -= value3;
				_pnlDefSupplier.MouseHover -= value4;
			}
			_pnlDefSupplier = value;
			if (_pnlDefSupplier != null)
			{
				_pnlDefSupplier.Click += value2;
				_pnlDefSupplier.MouseLeave += value3;
				_pnlDefSupplier.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlSupplierPayments
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlSupplierPayments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlSupplierPayments != null)
			{
				_pnlSupplierPayments.Click -= value2;
				_pnlSupplierPayments.MouseLeave -= value3;
				_pnlSupplierPayments.MouseHover -= value4;
			}
			_pnlSupplierPayments = value;
			if (_pnlSupplierPayments != null)
			{
				_pnlSupplierPayments.Click += value2;
				_pnlSupplierPayments.MouseLeave += value3;
				_pnlSupplierPayments.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlA04AccountLedger
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlA04AccountLedger;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlA04AccountLedger != null)
			{
				_pnlA04AccountLedger.Click -= value2;
				_pnlA04AccountLedger.MouseLeave -= value3;
				_pnlA04AccountLedger.MouseHover -= value4;
			}
			_pnlA04AccountLedger = value;
			if (_pnlA04AccountLedger != null)
			{
				_pnlA04AccountLedger.Click += value2;
				_pnlA04AccountLedger.MouseLeave += value3;
				_pnlA04AccountLedger.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlDefAcctHeads
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlDefAcctHeads;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlDefAcctHeads != null)
			{
				_pnlDefAcctHeads.Click -= value2;
				_pnlDefAcctHeads.MouseLeave -= value3;
				_pnlDefAcctHeads.MouseHover -= value4;
			}
			_pnlDefAcctHeads = value;
			if (_pnlDefAcctHeads != null)
			{
				_pnlDefAcctHeads.Click += value2;
				_pnlDefAcctHeads.MouseLeave += value3;
				_pnlDefAcctHeads.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlAcctTransactions
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlAcctTransactions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlAcctTransactions != null)
			{
				_pnlAcctTransactions.Click -= value2;
				_pnlAcctTransactions.MouseLeave -= value3;
				_pnlAcctTransactions.MouseHover -= value4;
			}
			_pnlAcctTransactions = value;
			if (_pnlAcctTransactions != null)
			{
				_pnlAcctTransactions.Click += value2;
				_pnlAcctTransactions.MouseLeave += value3;
				_pnlAcctTransactions.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlReorderLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlReorderLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlReorderLevel != null)
			{
				_pnlReorderLevel.Click -= value2;
				_pnlReorderLevel.MouseLeave -= value3;
				_pnlReorderLevel.MouseHover -= value4;
			}
			_pnlReorderLevel = value;
			if (_pnlReorderLevel != null)
			{
				_pnlReorderLevel.Click += value2;
				_pnlReorderLevel.MouseLeave += value3;
				_pnlReorderLevel.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlStockAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlStockAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlStockAudit != null)
			{
				_pnlStockAudit.Click -= value2;
				_pnlStockAudit.MouseLeave -= value3;
				_pnlStockAudit.MouseHover -= value4;
			}
			_pnlStockAudit = value;
			if (_pnlStockAudit != null)
			{
				_pnlStockAudit.Click += value2;
				_pnlStockAudit.MouseLeave += value3;
				_pnlStockAudit.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlCreateCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlCreateCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlCreateCustomer != null)
			{
				_pnlCreateCustomer.Click -= value2;
				_pnlCreateCustomer.MouseLeave -= value3;
				_pnlCreateCustomer.MouseHover -= value4;
			}
			_pnlCreateCustomer = value;
			if (_pnlCreateCustomer != null)
			{
				_pnlCreateCustomer.Click += value2;
				_pnlCreateCustomer.MouseLeave += value3;
				_pnlCreateCustomer.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlCustomerOpeningBal
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlCustomerOpeningBal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlCustomerOpeningBal != null)
			{
				_pnlCustomerOpeningBal.Click -= value2;
				_pnlCustomerOpeningBal.MouseLeave -= value3;
				_pnlCustomerOpeningBal.MouseHover -= value4;
			}
			_pnlCustomerOpeningBal = value;
			if (_pnlCustomerOpeningBal != null)
			{
				_pnlCustomerOpeningBal.Click += value2;
				_pnlCustomerOpeningBal.MouseLeave += value3;
				_pnlCustomerOpeningBal.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlCustomerReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlCustomerReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlCustomerReceipt != null)
			{
				_pnlCustomerReceipt.Click -= value2;
				_pnlCustomerReceipt.MouseLeave -= value3;
				_pnlCustomerReceipt.MouseHover -= value4;
			}
			_pnlCustomerReceipt = value;
			if (_pnlCustomerReceipt != null)
			{
				_pnlCustomerReceipt.Click += value2;
				_pnlCustomerReceipt.MouseLeave += value3;
				_pnlCustomerReceipt.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlA03CustomerLedger
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlA03CustomerLedger;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlA03CustomerLedger != null)
			{
				_pnlA03CustomerLedger.Click -= value2;
				_pnlA03CustomerLedger.MouseLeave -= value3;
				_pnlA03CustomerLedger.MouseHover -= value4;
			}
			_pnlA03CustomerLedger = value;
			if (_pnlA03CustomerLedger != null)
			{
				_pnlA03CustomerLedger.Click += value2;
				_pnlA03CustomerLedger.MouseLeave += value3;
				_pnlA03CustomerLedger.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlPOSClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlPOSClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlPOSClosing != null)
			{
				_pnlPOSClosing.Click -= value2;
				_pnlPOSClosing.MouseLeave -= value3;
				_pnlPOSClosing.MouseHover -= value4;
			}
			_pnlPOSClosing = value;
			if (_pnlPOSClosing != null)
			{
				_pnlPOSClosing.Click += value2;
				_pnlPOSClosing.MouseLeave += value3;
				_pnlPOSClosing.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlShopClosing
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlShopClosing;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlShopClosing != null)
			{
				_pnlShopClosing.Click -= value2;
				_pnlShopClosing.MouseLeave -= value3;
				_pnlShopClosing.MouseHover -= value4;
			}
			_pnlShopClosing = value;
			if (_pnlShopClosing != null)
			{
				_pnlShopClosing.Click += value2;
				_pnlShopClosing.MouseLeave += value3;
				_pnlShopClosing.MouseHover += value4;
			}
		}
	}

	internal virtual Panel pnlSupplierOpeningBal
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlSupplierOpeningBal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pnl_Click;
			EventHandler value3 = pnlClose_MouseLeave;
			EventHandler value4 = pnl_MouseHover;
			if (_pnlSupplierOpeningBal != null)
			{
				_pnlSupplierOpeningBal.Click -= value2;
				_pnlSupplierOpeningBal.MouseLeave -= value3;
				_pnlSupplierOpeningBal.MouseHover -= value4;
			}
			_pnlSupplierOpeningBal = value;
			if (_pnlSupplierOpeningBal != null)
			{
				_pnlSupplierOpeningBal.Click += value2;
				_pnlSupplierOpeningBal.MouseLeave += value3;
				_pnlSupplierOpeningBal.MouseHover += value4;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmWelcome));
		this.pnlDefProduct = new System.Windows.Forms.Panel();
		this.pnlProductBarcodes = new System.Windows.Forms.Panel();
		this.pnlClose = new System.Windows.Forms.Panel();
		this.pbClientImage = new System.Windows.Forms.PictureBox();
		this.pnlA06ShopExpRpt = new System.Windows.Forms.Panel();
		this.pnlPO = new System.Windows.Forms.Panel();
		this.pnlGRN = new System.Windows.Forms.Panel();
		this.pnlC11ShopSalesRpt = new System.Windows.Forms.Panel();
		this.pnlC31DayWiseSalesRpt = new System.Windows.Forms.Panel();
		this.pnlC22SalesStockRpt = new System.Windows.Forms.Panel();
		this.pnlD07ShopInvRpt = new System.Windows.Forms.Panel();
		this.pnlD26InvSnapshotRpt = new System.Windows.Forms.Panel();
		this.pnlB11BinCardRpt = new System.Windows.Forms.Panel();
		this.pnlE06DayWiseMovRpt = new System.Windows.Forms.Panel();
		this.pnlE17ArticleMovRpt = new System.Windows.Forms.Panel();
		this.pnlIncomeStmtRpt = new System.Windows.Forms.Panel();
		this.pnlF02GRNInvoiceWise = new System.Windows.Forms.Panel();
		this.pnlF04GRNDateWise = new System.Windows.Forms.Panel();
		this.pnlSalesNReturn = new System.Windows.Forms.Panel();
		this.pnlDefSupplier = new System.Windows.Forms.Panel();
		this.pnlSupplierPayments = new System.Windows.Forms.Panel();
		this.pnlA04AccountLedger = new System.Windows.Forms.Panel();
		this.pnlDefAcctHeads = new System.Windows.Forms.Panel();
		this.pnlAcctTransactions = new System.Windows.Forms.Panel();
		this.pnlReorderLevel = new System.Windows.Forms.Panel();
		this.pnlStockAudit = new System.Windows.Forms.Panel();
		this.pnlCreateCustomer = new System.Windows.Forms.Panel();
		this.pnlCustomerOpeningBal = new System.Windows.Forms.Panel();
		this.pnlCustomerReceipt = new System.Windows.Forms.Panel();
		this.pnlA03CustomerLedger = new System.Windows.Forms.Panel();
		this.pnlPOSClosing = new System.Windows.Forms.Panel();
		this.pnlShopClosing = new System.Windows.Forms.Panel();
		this.pnlSupplierOpeningBal = new System.Windows.Forms.Panel();
		((System.ComponentModel.ISupportInitialize)this.pbClientImage).BeginInit();
		this.SuspendLayout();
		this.pnlDefProduct.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlDefProduct.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel = this.pnlDefProduct;
		System.Drawing.Point location = new System.Drawing.Point(263, 223);
		panel.Location = location;
		this.pnlDefProduct.Name = "pnlDefProduct";
		System.Windows.Forms.Panel panel2 = this.pnlDefProduct;
		System.Drawing.Size size = new System.Drawing.Size(131, 19);
		panel2.Size = size;
		this.pnlDefProduct.TabIndex = 2;
		this.pnlProductBarcodes.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlProductBarcodes.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel3 = this.pnlProductBarcodes;
		location = new System.Drawing.Point(263, 242);
		panel3.Location = location;
		this.pnlProductBarcodes.Name = "pnlProductBarcodes";
		System.Windows.Forms.Panel panel4 = this.pnlProductBarcodes;
		size = new System.Drawing.Size(110, 19);
		panel4.Size = size;
		this.pnlProductBarcodes.TabIndex = 3;
		this.pnlClose.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlClose.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel5 = this.pnlClose;
		location = new System.Drawing.Point(863, 119);
		panel5.Location = location;
		this.pnlClose.Name = "pnlClose";
		System.Windows.Forms.Panel panel6 = this.pnlClose;
		size = new System.Drawing.Size(14, 14);
		panel6.Size = size;
		this.pnlClose.TabIndex = 5;
		this.pbClientImage.Anchor = System.Windows.Forms.AnchorStyles.None;
		System.Windows.Forms.PictureBox pictureBox = this.pbClientImage;
		location = new System.Drawing.Point(652, 178);
		pictureBox.Location = location;
		this.pbClientImage.Name = "pbClientImage";
		System.Windows.Forms.PictureBox pictureBox2 = this.pbClientImage;
		size = new System.Drawing.Size(214, 334);
		pictureBox2.Size = size;
		this.pbClientImage.TabIndex = 6;
		this.pbClientImage.TabStop = false;
		this.pnlA06ShopExpRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlA06ShopExpRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel7 = this.pnlA06ShopExpRpt;
		location = new System.Drawing.Point(292, 555);
		panel7.Location = location;
		this.pnlA06ShopExpRpt.Name = "pnlA06ShopExpRpt";
		System.Windows.Forms.Panel panel8 = this.pnlA06ShopExpRpt;
		size = new System.Drawing.Size(78, 19);
		panel8.Size = size;
		this.pnlA06ShopExpRpt.TabIndex = 4;
		this.pnlPO.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlPO.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel9 = this.pnlPO;
		location = new System.Drawing.Point(487, 287);
		panel9.Location = location;
		this.pnlPO.Name = "pnlPO";
		System.Windows.Forms.Panel panel10 = this.pnlPO;
		size = new System.Drawing.Size(130, 19);
		panel10.Size = size;
		this.pnlPO.TabIndex = 7;
		this.pnlGRN.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlGRN.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel11 = this.pnlGRN;
		location = new System.Drawing.Point(488, 307);
		panel11.Location = location;
		this.pnlGRN.Name = "pnlGRN";
		System.Windows.Forms.Panel panel12 = this.pnlGRN;
		size = new System.Drawing.Size(129, 19);
		panel12.Size = size;
		this.pnlGRN.TabIndex = 8;
		this.pnlC11ShopSalesRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlC11ShopSalesRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel13 = this.pnlC11ShopSalesRpt;
		location = new System.Drawing.Point(499, 385);
		panel13.Location = location;
		this.pnlC11ShopSalesRpt.Name = "pnlC11ShopSalesRpt";
		System.Windows.Forms.Panel panel14 = this.pnlC11ShopSalesRpt;
		size = new System.Drawing.Size(124, 18);
		panel14.Size = size;
		this.pnlC11ShopSalesRpt.TabIndex = 9;
		this.pnlC31DayWiseSalesRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlC31DayWiseSalesRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel15 = this.pnlC31DayWiseSalesRpt;
		location = new System.Drawing.Point(499, 400);
		panel15.Location = location;
		this.pnlC31DayWiseSalesRpt.Name = "pnlC31DayWiseSalesRpt";
		System.Windows.Forms.Panel panel16 = this.pnlC31DayWiseSalesRpt;
		size = new System.Drawing.Size(147, 19);
		panel16.Size = size;
		this.pnlC31DayWiseSalesRpt.TabIndex = 10;
		this.pnlC22SalesStockRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlC22SalesStockRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel17 = this.pnlC22SalesStockRpt;
		location = new System.Drawing.Point(499, 419);
		panel17.Location = location;
		this.pnlC22SalesStockRpt.Name = "pnlC22SalesStockRpt";
		System.Windows.Forms.Panel panel18 = this.pnlC22SalesStockRpt;
		size = new System.Drawing.Size(147, 17);
		panel18.Size = size;
		this.pnlC22SalesStockRpt.TabIndex = 11;
		this.pnlD07ShopInvRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlD07ShopInvRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel19 = this.pnlD07ShopInvRpt;
		location = new System.Drawing.Point(499, 457);
		panel19.Location = location;
		this.pnlD07ShopInvRpt.Name = "pnlD07ShopInvRpt";
		System.Windows.Forms.Panel panel20 = this.pnlD07ShopInvRpt;
		size = new System.Drawing.Size(147, 17);
		panel20.Size = size;
		this.pnlD07ShopInvRpt.TabIndex = 12;
		this.pnlD26InvSnapshotRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlD26InvSnapshotRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel21 = this.pnlD26InvSnapshotRpt;
		location = new System.Drawing.Point(499, 474);
		panel21.Location = location;
		this.pnlD26InvSnapshotRpt.Name = "pnlD26InvSnapshotRpt";
		System.Windows.Forms.Panel panel22 = this.pnlD26InvSnapshotRpt;
		size = new System.Drawing.Size(147, 16);
		panel22.Size = size;
		this.pnlD26InvSnapshotRpt.TabIndex = 13;
		this.pnlB11BinCardRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlB11BinCardRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel23 = this.pnlB11BinCardRpt;
		location = new System.Drawing.Point(499, 490);
		panel23.Location = location;
		this.pnlB11BinCardRpt.Name = "pnlB11BinCardRpt";
		System.Windows.Forms.Panel panel24 = this.pnlB11BinCardRpt;
		size = new System.Drawing.Size(147, 17);
		panel24.Size = size;
		this.pnlB11BinCardRpt.TabIndex = 14;
		this.pnlE06DayWiseMovRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlE06DayWiseMovRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel25 = this.pnlE06DayWiseMovRpt;
		location = new System.Drawing.Point(499, 528);
		panel25.Location = location;
		this.pnlE06DayWiseMovRpt.Name = "pnlE06DayWiseMovRpt";
		System.Windows.Forms.Panel panel26 = this.pnlE06DayWiseMovRpt;
		size = new System.Drawing.Size(147, 17);
		panel26.Size = size;
		this.pnlE06DayWiseMovRpt.TabIndex = 15;
		this.pnlE17ArticleMovRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlE17ArticleMovRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel27 = this.pnlE17ArticleMovRpt;
		location = new System.Drawing.Point(498, 545);
		panel27.Location = location;
		this.pnlE17ArticleMovRpt.Name = "pnlE17ArticleMovRpt";
		System.Windows.Forms.Panel panel28 = this.pnlE17ArticleMovRpt;
		size = new System.Drawing.Size(148, 16);
		panel28.Size = size;
		this.pnlE17ArticleMovRpt.TabIndex = 15;
		this.pnlIncomeStmtRpt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlIncomeStmtRpt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel29 = this.pnlIncomeStmtRpt;
		location = new System.Drawing.Point(465, 563);
		panel29.Location = location;
		this.pnlIncomeStmtRpt.Name = "pnlIncomeStmtRpt";
		System.Windows.Forms.Panel panel30 = this.pnlIncomeStmtRpt;
		size = new System.Drawing.Size(115, 17);
		panel30.Size = size;
		this.pnlIncomeStmtRpt.TabIndex = 16;
		this.pnlF02GRNInvoiceWise.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlF02GRNInvoiceWise.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel31 = this.pnlF02GRNInvoiceWise;
		location = new System.Drawing.Point(496, 600);
		panel31.Location = location;
		this.pnlF02GRNInvoiceWise.Name = "pnlF02GRNInvoiceWise";
		System.Windows.Forms.Panel panel32 = this.pnlF02GRNInvoiceWise;
		size = new System.Drawing.Size(127, 17);
		panel32.Size = size;
		this.pnlF02GRNInvoiceWise.TabIndex = 17;
		this.pnlF04GRNDateWise.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlF04GRNDateWise.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel33 = this.pnlF04GRNDateWise;
		location = new System.Drawing.Point(496, 617);
		panel33.Location = location;
		this.pnlF04GRNDateWise.Name = "pnlF04GRNDateWise";
		System.Windows.Forms.Panel panel34 = this.pnlF04GRNDateWise;
		size = new System.Drawing.Size(127, 17);
		panel34.Size = size;
		this.pnlF04GRNDateWise.TabIndex = 19;
		this.pnlSalesNReturn.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlSalesNReturn.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel35 = this.pnlSalesNReturn;
		location = new System.Drawing.Point(241, 344);
		panel35.Location = location;
		this.pnlSalesNReturn.Name = "pnlSalesNReturn";
		System.Windows.Forms.Panel panel36 = this.pnlSalesNReturn;
		size = new System.Drawing.Size(98, 17);
		panel36.Size = size;
		this.pnlSalesNReturn.TabIndex = 20;
		this.pnlDefSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlDefSupplier.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel37 = this.pnlDefSupplier;
		location = new System.Drawing.Point(519, 218);
		panel37.Location = location;
		this.pnlDefSupplier.Name = "pnlDefSupplier";
		System.Windows.Forms.Panel panel38 = this.pnlDefSupplier;
		size = new System.Drawing.Size(86, 18);
		panel38.Size = size;
		this.pnlDefSupplier.TabIndex = 21;
		this.pnlSupplierPayments.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlSupplierPayments.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel39 = this.pnlSupplierPayments;
		location = new System.Drawing.Point(519, 252);
		panel39.Location = location;
		this.pnlSupplierPayments.Name = "pnlSupplierPayments";
		System.Windows.Forms.Panel panel40 = this.pnlSupplierPayments;
		size = new System.Drawing.Size(86, 18);
		panel40.Size = size;
		this.pnlSupplierPayments.TabIndex = 22;
		this.pnlA04AccountLedger.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlA04AccountLedger.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel41 = this.pnlA04AccountLedger;
		location = new System.Drawing.Point(519, 270);
		panel41.Location = location;
		this.pnlA04AccountLedger.Name = "pnlA04AccountLedger";
		System.Windows.Forms.Panel panel42 = this.pnlA04AccountLedger;
		size = new System.Drawing.Size(86, 16);
		panel42.Size = size;
		this.pnlA04AccountLedger.TabIndex = 23;
		this.pnlDefAcctHeads.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlDefAcctHeads.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel43 = this.pnlDefAcctHeads;
		location = new System.Drawing.Point(293, 525);
		panel43.Location = location;
		this.pnlDefAcctHeads.Name = "pnlDefAcctHeads";
		System.Windows.Forms.Panel panel44 = this.pnlDefAcctHeads;
		size = new System.Drawing.Size(78, 14);
		panel44.Size = size;
		this.pnlDefAcctHeads.TabIndex = 24;
		this.pnlAcctTransactions.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlAcctTransactions.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel45 = this.pnlAcctTransactions;
		location = new System.Drawing.Point(293, 539);
		panel45.Location = location;
		this.pnlAcctTransactions.Name = "pnlAcctTransactions";
		System.Windows.Forms.Panel panel46 = this.pnlAcctTransactions;
		size = new System.Drawing.Size(78, 19);
		panel46.Size = size;
		this.pnlAcctTransactions.TabIndex = 25;
		this.pnlReorderLevel.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlReorderLevel.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel47 = this.pnlReorderLevel;
		location = new System.Drawing.Point(263, 261);
		panel47.Location = location;
		this.pnlReorderLevel.Name = "pnlReorderLevel";
		System.Windows.Forms.Panel panel48 = this.pnlReorderLevel;
		size = new System.Drawing.Size(110, 19);
		panel48.Size = size;
		this.pnlReorderLevel.TabIndex = 26;
		this.pnlStockAudit.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlStockAudit.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel49 = this.pnlStockAudit;
		location = new System.Drawing.Point(263, 280);
		panel49.Location = location;
		this.pnlStockAudit.Name = "pnlStockAudit";
		System.Windows.Forms.Panel panel50 = this.pnlStockAudit;
		size = new System.Drawing.Size(110, 20);
		panel50.Size = size;
		this.pnlStockAudit.TabIndex = 27;
		this.pnlCreateCustomer.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlCreateCustomer.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel51 = this.pnlCreateCustomer;
		location = new System.Drawing.Point(274, 384);
		panel51.Location = location;
		this.pnlCreateCustomer.Name = "pnlCreateCustomer";
		System.Windows.Forms.Panel panel52 = this.pnlCreateCustomer;
		size = new System.Drawing.Size(87, 16);
		panel52.Size = size;
		this.pnlCreateCustomer.TabIndex = 28;
		this.pnlCustomerOpeningBal.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlCustomerOpeningBal.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel53 = this.pnlCustomerOpeningBal;
		location = new System.Drawing.Point(274, 400);
		panel53.Location = location;
		this.pnlCustomerOpeningBal.Name = "pnlCustomerOpeningBal";
		System.Windows.Forms.Panel panel54 = this.pnlCustomerOpeningBal;
		size = new System.Drawing.Size(87, 16);
		panel54.Size = size;
		this.pnlCustomerOpeningBal.TabIndex = 29;
		this.pnlCustomerReceipt.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlCustomerReceipt.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel55 = this.pnlCustomerReceipt;
		location = new System.Drawing.Point(274, 415);
		panel55.Location = location;
		this.pnlCustomerReceipt.Name = "pnlCustomerReceipt";
		System.Windows.Forms.Panel panel56 = this.pnlCustomerReceipt;
		size = new System.Drawing.Size(87, 19);
		panel56.Size = size;
		this.pnlCustomerReceipt.TabIndex = 30;
		this.pnlA03CustomerLedger.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlA03CustomerLedger.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel57 = this.pnlA03CustomerLedger;
		location = new System.Drawing.Point(274, 433);
		panel57.Location = location;
		this.pnlA03CustomerLedger.Name = "pnlA03CustomerLedger";
		System.Windows.Forms.Panel panel58 = this.pnlA03CustomerLedger;
		size = new System.Drawing.Size(87, 16);
		panel58.Size = size;
		this.pnlA03CustomerLedger.TabIndex = 31;
		this.pnlPOSClosing.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlPOSClosing.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel59 = this.pnlPOSClosing;
		location = new System.Drawing.Point(293, 594);
		panel59.Location = location;
		this.pnlPOSClosing.Name = "pnlPOSClosing";
		System.Windows.Forms.Panel panel60 = this.pnlPOSClosing;
		size = new System.Drawing.Size(77, 16);
		panel60.Size = size;
		this.pnlPOSClosing.TabIndex = 32;
		this.pnlShopClosing.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlShopClosing.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel61 = this.pnlShopClosing;
		location = new System.Drawing.Point(293, 610);
		panel61.Location = location;
		this.pnlShopClosing.Name = "pnlShopClosing";
		System.Windows.Forms.Panel panel62 = this.pnlShopClosing;
		size = new System.Drawing.Size(77, 16);
		panel62.Size = size;
		this.pnlShopClosing.TabIndex = 33;
		this.pnlSupplierOpeningBal.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlSupplierOpeningBal.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Panel panel63 = this.pnlSupplierOpeningBal;
		location = new System.Drawing.Point(519, 235);
		panel63.Location = location;
		this.pnlSupplierOpeningBal.Name = "pnlSupplierOpeningBal";
		System.Windows.Forms.Panel panel64 = this.pnlSupplierOpeningBal;
		size = new System.Drawing.Size(86, 18);
		panel64.Size = size;
		this.pnlSupplierOpeningBal.TabIndex = 34;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.ScrollBar;
		this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		size = new System.Drawing.Size(1036, 770);
		this.ClientSize = size;
		this.Controls.Add(this.pnlSupplierOpeningBal);
		this.Controls.Add(this.pnlShopClosing);
		this.Controls.Add(this.pnlPOSClosing);
		this.Controls.Add(this.pnlA03CustomerLedger);
		this.Controls.Add(this.pnlCustomerReceipt);
		this.Controls.Add(this.pnlCustomerOpeningBal);
		this.Controls.Add(this.pnlCreateCustomer);
		this.Controls.Add(this.pnlStockAudit);
		this.Controls.Add(this.pnlReorderLevel);
		this.Controls.Add(this.pnlAcctTransactions);
		this.Controls.Add(this.pnlDefAcctHeads);
		this.Controls.Add(this.pnlA04AccountLedger);
		this.Controls.Add(this.pnlSupplierPayments);
		this.Controls.Add(this.pnlDefSupplier);
		this.Controls.Add(this.pnlSalesNReturn);
		this.Controls.Add(this.pnlF04GRNDateWise);
		this.Controls.Add(this.pnlF02GRNInvoiceWise);
		this.Controls.Add(this.pnlIncomeStmtRpt);
		this.Controls.Add(this.pnlE17ArticleMovRpt);
		this.Controls.Add(this.pnlE06DayWiseMovRpt);
		this.Controls.Add(this.pnlB11BinCardRpt);
		this.Controls.Add(this.pnlD26InvSnapshotRpt);
		this.Controls.Add(this.pnlD07ShopInvRpt);
		this.Controls.Add(this.pnlC22SalesStockRpt);
		this.Controls.Add(this.pnlC31DayWiseSalesRpt);
		this.Controls.Add(this.pnlC11ShopSalesRpt);
		this.Controls.Add(this.pnlGRN);
		this.Controls.Add(this.pnlPO);
		this.Controls.Add(this.pnlA06ShopExpRpt);
		this.Controls.Add(this.pbClientImage);
		this.Controls.Add(this.pnlProductBarcodes);
		this.Controls.Add(this.pnlDefProduct);
		this.Controls.Add(this.pnlClose);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmWelcome";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Welcome";
		((System.ComponentModel.ISupportInitialize)this.pbClientImage).EndInit();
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

	public frmWelcome()
	{
		base.Load += frmWelcome_Load;
		base.Resize += frmWelcome_Resize;
		__ENCAddToList(this);
		InitializeComponent();
		BackgroundImage = null;
	}

	private void frmWelcome_Load(object sender, EventArgs e)
	{
		try
		{
			if (File.Exists(Application.StartupPath + "\\Images\\ClientImage\\ClientImage.jpg"))
			{
				pbClientImage.Image = Image.FromFile(Application.StartupPath + "\\Images\\ClientImage\\ClientImage.jpg");
				pbClientImage.Show();
			}
			else
			{
				pbClientImage.Hide();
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
			BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\welcome.png");
		}
	}

	private void frmWelcome_Resize(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Maximized;
	}

	private void pnlClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void pnl_Click(object sender, EventArgs e)
	{
		try
		{
			Panel panel = (Panel)sender;
			MDIParent1 mDIParent = (MDIParent1)MdiParent;
			ModUtlGlobalFunctions.ShowProgressBar("Loading...", this);
			switch (panel.Name)
			{
			case "pnlDefProduct":
				mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
				break;
			case "pnlProductBarcodes":
				mDIParent.ShowForm(MyProject.Forms.frmProductBarcodes);
				break;
			case "pnlReorderLevel":
				mDIParent.ShowForm(MyProject.Forms.frmProductInventoryLevelAndBlock);
				break;
			case "pnlStockAudit":
				mDIParent.ShowForm(MyProject.Forms.frmPhysicalAudit);
				break;
			case "pnlSalesNReturn":
				mDIParent.mnuSalesAndReturn.PerformClick();
				break;
			case "pnlCreateCustomer":
				mDIParent.ShowForm(MyProject.Forms.frmCustomerInfo);
				break;
			case "pnlCustomerOpeningBal":
				mDIParent.ShowForm(MyProject.Forms.frmCustomerAccountClosing);
				break;
			case "pnlCustomerReceipt":
				mDIParent.ShowForm(MyProject.Forms.frmCustomerReceipt);
				break;
			case "pnlA03CustomerLedger":
				mDIParent.ShowForm(MyProject.Forms.rptCustomerLedger);
				break;
			case "pnlDefAcctHeads":
				mDIParent.ShowForm(MyProject.Forms.frmDefAccountHeads);
				break;
			case "pnlAcctTransactions":
				mDIParent.ShowForm(MyProject.Forms.frmShopAccountingTransaction);
				break;
			case "pnlA06ShopExpRpt":
				mDIParent.ShowForm(MyProject.Forms.frmShopExpenseReport);
				break;
			case "pnlPOSClosing":
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhance_Closing").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
					{
						MyProject.Forms.frmPOSCashManagement.Name = MyProject.Forms.frmPOSCashFlow.Name;
						mDIParent.ShowForm(MyProject.Forms.frmPOSCashManagement);
					}
					else if (Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "isShopAutoClosing").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
					{
						MyProject.Forms.frmPOSCashManagement.Name = MyProject.Forms.frmPOSCashFlow.Name;
						mDIParent.ShowForm(MyProject.Forms.frmPOSCashManagement);
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("In case of auto shop closing, this screen cannot be opened.");
					}
				}
				else
				{
					mDIParent.ShowForm(MyProject.Forms.frmPOSCashFlow);
				}
				break;
			case "pnlShopClosing":
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhance_Closing").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					MyProject.Forms.frmShopCashManagment.Name = MyProject.Forms.frmShopDailyPOSClosing.Name;
					mDIParent.ShowForm(MyProject.Forms.frmShopCashManagment, checkShopSelection: true);
				}
				else
				{
					mDIParent.ShowForm(MyProject.Forms.frmShopDailyPOSClosing);
				}
				break;
			case "pnlDefSupplier":
				mDIParent.ShowForm(MyProject.Forms.frmDefSupplier);
				break;
			case "pnlSupplierOpeningBal":
				mDIParent.ShowForm(MyProject.Forms.frmSuppAccountClosing);
				break;
			case "pnlSupplierPayments":
				mDIParent.ShowForm(MyProject.Forms.frmSupplierPayments);
				break;
			case "pnlA04AccountLedger":
				mDIParent.ShowForm(MyProject.Forms.rptSupplierLedger);
				break;
			case "pnlPO":
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0)
				{
					mDIParent.ShowForm(MyProject.Forms.frmPurchaseOrder);
				}
				else
				{
					mDIParent.ShowForm(MyProject.Forms.frmPOMatrix);
				}
				break;
			case "pnlGRN":
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) == 0)
				{
					mDIParent.ShowForm(MyProject.Forms.frmGRN);
				}
				else
				{
					mDIParent.ShowForm(MyProject.Forms.frmGRNMatrix);
				}
				break;
			case "pnlC11ShopSalesRpt":
				mDIParent.ShowForm(MyProject.Forms.rptShopSalesReport);
				break;
			case "pnlC31DayWiseSalesRpt":
				mDIParent.ShowForm(MyProject.Forms.rptDayWiseSaleReport);
				break;
			case "pnlC22SalesStockRpt":
				mDIParent.ShowForm(MyProject.Forms.rptSalesAndStock);
				break;
			case "pnlD07ShopInvRpt":
				mDIParent.ShowForm(MyProject.Forms.frmAtsShopInventory);
				break;
			case "pnlD26InvSnapshotRpt":
				mDIParent.ShowForm(MyProject.Forms.frmAtsInventorySnapshot);
				break;
			case "pnlB11BinCardRpt":
				mDIParent.ShowForm(MyProject.Forms.frmGrdRptBinCard);
				break;
			case "pnlE06DayWiseMovRpt":
				mDIParent.ShowForm(MyProject.Forms.rptShopDayWiseMovement);
				break;
			case "pnlE17ArticleMovRpt":
				mDIParent.ShowForm(MyProject.Forms.frmArticleMovementReportMultipleShop);
				break;
			case "pnlIncomeStmtRpt":
				mDIParent.ShowForm(MyProject.Forms.rptShopIncomeStatement);
				break;
			case "pnlF02GRNInvoiceWise":
				mDIParent.ShowForm(MyProject.Forms.rptPurchaseAndReturn);
				break;
			case "pnlF04GRNDateWise":
				mDIParent.ShowForm(MyProject.Forms.frmRptGrnDateWiseReport);
				break;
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void pnl_MouseHover(object sender, EventArgs e)
	{
		Cursor = Cursors.Hand;
	}

	private void pnlClose_MouseLeave(object sender, EventArgs e)
	{
		Cursor = Cursors.Arrow;
	}
}
