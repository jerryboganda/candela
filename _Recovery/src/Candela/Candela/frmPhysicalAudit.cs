using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPhysicalAudit : Form, IGeneral
{
	public enum EnumGridLineItems
	{
		Selector,
		LineItemID,
		LineItemName,
		LineItemCode,
		ProductCode,
		SortOrder,
		Comments,
		IsReadOnly,
		GLAccountID,
		GLAccountCode,
		GLAccountTitle
	}

	public enum EnumGridPhyInvChecks
	{
		ID,
		ProductItemCode,
		ProductName,
		Size,
		Colour,
		SystemInvInPacks,
		SystemInvInUnits,
		SystemInventory,
		PhyInvInPacks,
		PhyInvInUnits,
		PhysicalInventory,
		QtyDifference,
		Curr_System_inv,
		ChargeTo,
		Rate,
		Amount,
		Remarks,
		ProductItemID,
		ProductNo,
		PCheckID,
		PCheckItemsID,
		ActionType,
		Action,
		RFIDProduct
	}

	public enum EnumGridInvDifference
	{
		ProductId,
		ProductName,
		QtyDifference,
		QtyShop,
		Difference
	}

	public enum EnumGridDaySummaryReport
	{
		ProductItemId,
		ProductNumber,
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity,
		Amount,
		ProductPrice,
		StockInQty,
		StockInAmt,
		StockOutQty,
		StockOutAmt,
		SaleQty,
		SaleAmt,
		ReturnQty,
		ReturnAmt,
		Discount,
		ProductionInQty,
		ProductionInAmt,
		ProductionOutQty,
		ProductionOutAmt,
		NetSalesQty,
		NetSalesAmt
	}

	public enum EnumTabPages
	{
		PhyiscalAudit,
		InventoryDifference,
		DaySummaryReport
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPhysicalAudit")]
	private TabControl _TabPhysicalAudit;

	[AccessedThroughProperty("TabPgPhysicalAudit")]
	private TabPage _TabPgPhysicalAudit;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("btnCopyQuantity")]
	private Button _btnCopyQuantity;

	[AccessedThroughProperty("btnFillAllProducts")]
	private Button _btnFillAllProducts;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("grpBoxLineItems")]
	private GroupBox _grpBoxLineItems;

	[AccessedThroughProperty("btnAllLineItems")]
	private Button _btnAllLineItems;

	[AccessedThroughProperty("btnInvertLineItems")]
	private Button _btnInvertLineItems;

	[AccessedThroughProperty("grdLineItems")]
	private GridEX _grdLineItems;

	[AccessedThroughProperty("lblPhysicalAuditDate")]
	private Label _lblPhysicalAuditDate;

	[AccessedThroughProperty("dtPhysicalAuditDate")]
	private DateTimePicker _dtPhysicalAuditDate;

	[AccessedThroughProperty("grpBoxMiscOperations")]
	private GroupBox _grpBoxMiscOperations;

	[AccessedThroughProperty("btnInvDifference")]
	private Button _btnInvDifference;

	[AccessedThroughProperty("btnDaySummary")]
	private Button _btnDaySummary;

	[AccessedThroughProperty("btnShopReindex")]
	private Button _btnShopReindex;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("btnImplementAudit")]
	private Button _btnImplementAudit;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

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

	[AccessedThroughProperty("TabPgPhyInvDiff")]
	private TabPage _TabPgPhyInvDiff;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdInvDifference")]
	private GridEX _grdInvDifference;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("lblNotInShops")]
	private Label _lblNotInShops;

	[AccessedThroughProperty("lstViewNotInPhy")]
	private ListView _lstViewNotInPhy;

	[AccessedThroughProperty("lblNotInPhyInv")]
	private Label _lblNotInPhyInv;

	[AccessedThroughProperty("lstViewNotInShops")]
	private ListView _lstViewNotInShops;

	[AccessedThroughProperty("ColumnHeader1")]
	private ColumnHeader _ColumnHeader1;

	[AccessedThroughProperty("grpBoxReIndex")]
	private GroupBox _grpBoxReIndex;

	[AccessedThroughProperty("lblPassword")]
	private Label _lblPassword;

	[AccessedThroughProperty("btnCancelReIndex")]
	private Button _btnCancelReIndex;

	[AccessedThroughProperty("btnReIndex")]
	private Button _btnReIndex;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	[AccessedThroughProperty("lblShopReIndex")]
	private Label _lblShopReIndex;

	[AccessedThroughProperty("UiCtrlSessions1")]
	private uiCtrlSessions _UiCtrlSessions1;

	[AccessedThroughProperty("cboOptions")]
	private ComboBox _cboOptions;

	[AccessedThroughProperty("TabPageDaySummary")]
	private TabPage _TabPageDaySummary;

	[AccessedThroughProperty("grpBoxShopInfo")]
	private GroupBox _grpBoxShopInfo;

	[AccessedThroughProperty("lstBoxShops")]
	private ListBox _lstBoxShops;

	[AccessedThroughProperty("dtToDate")]
	private DateTimePicker _dtToDate;

	[AccessedThroughProperty("lblSeparator")]
	private Label _lblSeparator;

	[AccessedThroughProperty("dtFromDate")]
	private DateTimePicker _dtFromDate;

	[AccessedThroughProperty("lblDateRange")]
	private Label _lblDateRange;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnHighlightProduct")]
	private Button _btnHighlightProduct;

	[AccessedThroughProperty("btnResetPhysicalQty")]
	private Button _btnResetPhysicalQty;

	[AccessedThroughProperty("chkShowDetail")]
	private CheckBox _chkShowDetail;

	[AccessedThroughProperty("grpBoxReportDetail")]
	private GroupBox _grpBoxReportDetail;

	[AccessedThroughProperty("optBoth")]
	private RadioButton _optBoth;

	[AccessedThroughProperty("optOnlyAmt")]
	private RadioButton _optOnlyAmt;

	[AccessedThroughProperty("optOnlyQty")]
	private RadioButton _optOnlyQty;

	[AccessedThroughProperty("grdDaySummaryReport")]
	private GridEX _grdDaySummaryReport;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("ColumnHeader2")]
	private ColumnHeader _ColumnHeader2;

	[AccessedThroughProperty("lblTotalNotInPhysical")]
	private Label _lblTotalNotInPhysical;

	[AccessedThroughProperty("lblTotalNotInShop")]
	private Label _lblTotalNotInShop;

	[AccessedThroughProperty("lblCurrentDateValue")]
	private Label _lblCurrentDateValue;

	[AccessedThroughProperty("lblCurrentDate")]
	private Label _lblCurrentDate;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnCheckSum")]
	private Button _btnCheckSum;

	[AccessedThroughProperty("btnFirstLoad")]
	private Button _btnFirstLoad;

	[AccessedThroughProperty("chkAlertNewItem")]
	private CheckBox _chkAlertNewItem;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("chkCurrSysInv")]
	private CheckBox _chkCurrSysInv;

	[AccessedThroughProperty("btnRefreshSysQty")]
	private Button _btnRefreshSysQty;

	[AccessedThroughProperty("btnLoadRFID")]
	private Button _btnLoadRFID;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnStockAuditReversal")]
	private ToolStripMenuItem _btnStockAuditReversal;

	[AccessedThroughProperty("btnStockAuditReport")]
	private ToolStripMenuItem _btnStockAuditReport;

	private NameValueCollection mobjControlList;

	private PhysicalInventoryChecks mobjModel;

	private bool blnImplementPhysicalAudit;

	private bool blnInvDiffClicked;

	private int mPKID;

	private double dblSessionQty;

	private bool blnHighlightCell;

	private bool blnResetPhysicalQty;

	private string strDeletedIDs;

	private DataTable dt_SP_Stock;

	private StringBuilder strProdNotFound;

	private SMSConfigurationDAL objdall;

	private string Gridcndtn;

	private DateTime dtvPhysicalDate;

	private DataTable dtRFIDs;

	private bool isRFIDShop;

	private bool BypassRFIDRestriction;

	internal virtual TabControl TabPhysicalAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPhysicalAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabPhysicalAudit_Selecting;
			if (_TabPhysicalAudit != null)
			{
				_TabPhysicalAudit.Selecting -= value2;
			}
			_TabPhysicalAudit = value;
			if (_TabPhysicalAudit != null)
			{
				_TabPhysicalAudit.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgPhysicalAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPhysicalAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPhysicalAudit = value;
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
			UpdatingCellEventHandler value2 = grdAllRecords_UpdatingCell;
			EventHandler value3 = grdAllRecords_RecordsDeleted;
			ColumnActionEventHandler value4 = grdAllRecords_CellUpdated;
			CancelEventHandler value5 = grdAllRecords_DeletingRecords;
			RowLoadEventHandler value6 = grdAllRecords_LoadingRow;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell -= value2;
				_grdAllRecords.RecordsDeleted -= value3;
				_grdAllRecords.CellUpdated -= value4;
				_grdAllRecords.DeletingRecords -= value5;
				_grdAllRecords.LoadingRow -= value6;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell += value2;
				_grdAllRecords.RecordsDeleted += value3;
				_grdAllRecords.CellUpdated += value4;
				_grdAllRecords.DeletingRecords += value5;
				_grdAllRecords.LoadingRow += value6;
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

	internal virtual Button btnCopyQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCopyQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopyQuantity_Click;
			if (_btnCopyQuantity != null)
			{
				_btnCopyQuantity.Click -= value2;
			}
			_btnCopyQuantity = value;
			if (_btnCopyQuantity != null)
			{
				_btnCopyQuantity.Click += value2;
			}
		}
	}

	internal virtual Button btnFillAllProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFillAllProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFillAllProducts_Click;
			if (_btnFillAllProducts != null)
			{
				_btnFillAllProducts.Click -= value2;
			}
			_btnFillAllProducts = value;
			if (_btnFillAllProducts != null)
			{
				_btnFillAllProducts.Click += value2;
			}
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
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
			}
		}
	}

	internal virtual GroupBox grpBoxLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxLineItems = value;
		}
	}

	internal virtual Button btnAllLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAllLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAllLineItems_Click;
			if (_btnAllLineItems != null)
			{
				_btnAllLineItems.Click -= value2;
			}
			_btnAllLineItems = value;
			if (_btnAllLineItems != null)
			{
				_btnAllLineItems.Click += value2;
			}
		}
	}

	internal virtual Button btnInvertLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvertLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvertLineItems_Click;
			if (_btnInvertLineItems != null)
			{
				_btnInvertLineItems.Click -= value2;
			}
			_btnInvertLineItems = value;
			if (_btnInvertLineItems != null)
			{
				_btnInvertLineItems.Click += value2;
			}
		}
	}

	internal virtual GridEX grdLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdLineItems = value;
		}
	}

	internal virtual Label lblPhysicalAuditDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhysicalAuditDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhysicalAuditDate = value;
		}
	}

	internal virtual DateTimePicker dtPhysicalAuditDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtPhysicalAuditDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = dtPhysicalAuditDate_Validating;
			if (_dtPhysicalAuditDate != null)
			{
				_dtPhysicalAuditDate.Validating -= value2;
			}
			_dtPhysicalAuditDate = value;
			if (_dtPhysicalAuditDate != null)
			{
				_dtPhysicalAuditDate.Validating += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxMiscOperations
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxMiscOperations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxMiscOperations = value;
		}
	}

	internal virtual Button btnInvDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInvDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInvDifference_Click;
			if (_btnInvDifference != null)
			{
				_btnInvDifference.Click -= value2;
			}
			_btnInvDifference = value;
			if (_btnInvDifference != null)
			{
				_btnInvDifference.Click += value2;
			}
		}
	}

	internal virtual Button btnDaySummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDaySummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDaySummary_Click;
			if (_btnDaySummary != null)
			{
				_btnDaySummary.Click -= value2;
			}
			_btnDaySummary = value;
			if (_btnDaySummary != null)
			{
				_btnDaySummary.Click += value2;
			}
		}
	}

	internal virtual Button btnShopReindex
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShopReindex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShopReindex_Click;
			if (_btnShopReindex != null)
			{
				_btnShopReindex.Click -= value2;
			}
			_btnShopReindex = value;
			if (_btnShopReindex != null)
			{
				_btnShopReindex.Click += value2;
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

	internal virtual Button btnImplementAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnImplementAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnImplementAudit_Click;
			if (_btnImplementAudit != null)
			{
				_btnImplementAudit.Click -= value2;
			}
			_btnImplementAudit = value;
			if (_btnImplementAudit != null)
			{
				_btnImplementAudit.Click += value2;
			}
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

	internal virtual TabPage TabPgPhyInvDiff
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPhyInvDiff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPhyInvDiff = value;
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

	internal virtual GridEX grdInvDifference
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdInvDifference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdInvDifference = value;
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

	internal virtual Label lblNotInShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNotInShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNotInShops = value;
		}
	}

	internal virtual ListView lstViewNotInPhy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstViewNotInPhy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstViewNotInPhy = value;
		}
	}

	internal virtual Label lblNotInPhyInv
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNotInPhyInv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNotInPhyInv = value;
		}
	}

	internal virtual ListView lstViewNotInShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstViewNotInShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstViewNotInShops = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ColumnHeader1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ColumnHeader1 = value;
		}
	}

	internal virtual GroupBox grpBoxReIndex
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxReIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxReIndex = value;
		}
	}

	internal virtual Label lblPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPassword = value;
		}
	}

	internal virtual Button btnCancelReIndex
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelReIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelReIndex_Click;
			if (_btnCancelReIndex != null)
			{
				_btnCancelReIndex.Click -= value2;
			}
			_btnCancelReIndex = value;
			if (_btnCancelReIndex != null)
			{
				_btnCancelReIndex.Click += value2;
			}
		}
	}

	internal virtual Button btnReIndex
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReIndex_Click;
			if (_btnReIndex != null)
			{
				_btnReIndex.Click -= value2;
			}
			_btnReIndex = value;
			if (_btnReIndex != null)
			{
				_btnReIndex.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPassword = value;
		}
	}

	internal virtual Label lblShopReIndex
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopReIndex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopReIndex = value;
		}
	}

	internal virtual uiCtrlSessions UiCtrlSessions1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlSessions1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlSessions.UpdateData obj = UiCtrlSessions1_GetUpdatedData;
			if (_UiCtrlSessions1 != null)
			{
				_UiCtrlSessions1.GetUpdatedData -= obj;
			}
			_UiCtrlSessions1 = value;
			if (_UiCtrlSessions1 != null)
			{
				_UiCtrlSessions1.GetUpdatedData += obj;
			}
		}
	}

	internal virtual ComboBox cboOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboOptions_SelectedIndexChanged;
			if (_cboOptions != null)
			{
				_cboOptions.SelectedIndexChanged -= value2;
			}
			_cboOptions = value;
			if (_cboOptions != null)
			{
				_cboOptions.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPageDaySummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPageDaySummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPageDaySummary = value;
		}
	}

	internal virtual GroupBox grpBoxShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxShopInfo = value;
		}
	}

	internal virtual ListBox lstBoxShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstBoxShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstBoxShops = value;
		}
	}

	internal virtual DateTimePicker dtToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtToDate = value;
		}
	}

	internal virtual Label lblSeparator
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSeparator;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSeparator = value;
		}
	}

	internal virtual DateTimePicker dtFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtFromDate = value;
		}
	}

	internal virtual Label lblDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDateRange = value;
		}
	}

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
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

	internal virtual Button btnHighlightProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHighlightProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHighlightProduct_Click;
			if (_btnHighlightProduct != null)
			{
				_btnHighlightProduct.Click -= value2;
			}
			_btnHighlightProduct = value;
			if (_btnHighlightProduct != null)
			{
				_btnHighlightProduct.Click += value2;
			}
		}
	}

	internal virtual Button btnResetPhysicalQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResetPhysicalQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnResetPhysicalQty_Click;
			if (_btnResetPhysicalQty != null)
			{
				_btnResetPhysicalQty.Click -= value2;
			}
			_btnResetPhysicalQty = value;
			if (_btnResetPhysicalQty != null)
			{
				_btnResetPhysicalQty.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowDetail_CheckedChanged;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged -= value2;
			}
			_chkShowDetail = value;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpBoxReportDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxReportDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxReportDetail = value;
		}
	}

	internal virtual RadioButton optBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optOnlyAmt_Click;
			if (_optBoth != null)
			{
				_optBoth.Click -= value2;
			}
			_optBoth = value;
			if (_optBoth != null)
			{
				_optBoth.Click += value2;
			}
		}
	}

	internal virtual RadioButton optOnlyAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOnlyAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optOnlyAmt_Click;
			if (_optOnlyAmt != null)
			{
				_optOnlyAmt.Click -= value2;
			}
			_optOnlyAmt = value;
			if (_optOnlyAmt != null)
			{
				_optOnlyAmt.Click += value2;
			}
		}
	}

	internal virtual RadioButton optOnlyQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOnlyQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optOnlyAmt_Click;
			if (_optOnlyQty != null)
			{
				_optOnlyQty.Click -= value2;
			}
			_optOnlyQty = value;
			if (_optOnlyQty != null)
			{
				_optOnlyQty.Click += value2;
			}
		}
	}

	internal virtual GridEX grdDaySummaryReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDaySummaryReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDaySummaryReport = value;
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

	internal virtual ColumnHeader ColumnHeader2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ColumnHeader2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ColumnHeader2 = value;
		}
	}

	internal virtual Label lblTotalNotInPhysical
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalNotInPhysical;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalNotInPhysical = value;
		}
	}

	internal virtual Label lblTotalNotInShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTotalNotInShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTotalNotInShop = value;
		}
	}

	internal virtual Label lblCurrentDateValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCurrentDateValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCurrentDateValue = value;
		}
	}

	internal virtual Label lblCurrentDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCurrentDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCurrentDate = value;
		}
	}

	internal virtual Button btnCriteriaLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCriteriaLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCriteriaLoader_Click;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click -= value2;
			}
			_btnCriteriaLoader = value;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpSearchLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchLoader = value;
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExecute_Click;
			if (_btnExecute != null)
			{
				_btnExecute.Click -= value2;
			}
			_btnExecute = value;
			if (_btnExecute != null)
			{
				_btnExecute.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
		}
	}

	internal virtual Button btnCancelSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSearch_Click;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click -= value2;
			}
			_btnCancelSearch = value;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click += value2;
			}
		}
	}

	internal virtual Button btnCheckSum
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheckSum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheckSum_Click;
			if (_btnCheckSum != null)
			{
				_btnCheckSum.Click -= value2;
			}
			_btnCheckSum = value;
			if (_btnCheckSum != null)
			{
				_btnCheckSum.Click += value2;
			}
		}
	}

	internal virtual Button btnFirstLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirstLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirstLoad_Click;
			if (_btnFirstLoad != null)
			{
				_btnFirstLoad.Click -= value2;
			}
			_btnFirstLoad = value;
			if (_btnFirstLoad != null)
			{
				_btnFirstLoad.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkAlertNewItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAlertNewItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAlertNewItem = value;
		}
	}

	internal virtual CheckBox chkProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductGroup_CheckedChanged;
			if (_chkProductGroup != null)
			{
				_chkProductGroup.CheckedChanged -= value2;
			}
			_chkProductGroup = value;
			if (_chkProductGroup != null)
			{
				_chkProductGroup.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkCurrSysInv
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCurrSysInv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCurrSysInv_CheckedChanged;
			if (_chkCurrSysInv != null)
			{
				_chkCurrSysInv.CheckedChanged -= value2;
			}
			_chkCurrSysInv = value;
			if (_chkCurrSysInv != null)
			{
				_chkCurrSysInv.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnRefreshSysQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefreshSysQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefreshSysQty_Click;
			if (_btnRefreshSysQty != null)
			{
				_btnRefreshSysQty.Click -= value2;
			}
			_btnRefreshSysQty = value;
			if (_btnRefreshSysQty != null)
			{
				_btnRefreshSysQty.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadRFID_Click;
			if (_btnLoadRFID != null)
			{
				_btnLoadRFID.Click -= value2;
			}
			_btnLoadRFID = value;
			if (_btnLoadRFID != null)
			{
				_btnLoadRFID.Click += value2;
			}
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ToolStripSplitButton1_ButtonClick;
			if (_ToolStripSplitButton1 != null)
			{
				_ToolStripSplitButton1.ButtonClick -= value2;
			}
			_ToolStripSplitButton1 = value;
			if (_ToolStripSplitButton1 != null)
			{
				_ToolStripSplitButton1.ButtonClick += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnStockAuditReversal
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStockAuditReversal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStockAuditReversal_Click;
			if (_btnStockAuditReversal != null)
			{
				_btnStockAuditReversal.Click -= value2;
			}
			_btnStockAuditReversal = value;
			if (_btnStockAuditReversal != null)
			{
				_btnStockAuditReversal.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnStockAuditReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStockAuditReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStockAuditReport_Click;
			if (_btnStockAuditReport != null)
			{
				_btnStockAuditReport.Click -= value2;
			}
			_btnStockAuditReport = value;
			if (_btnStockAuditReport != null)
			{
				_btnStockAuditReport.Click += value2;
			}
		}
	}

	public frmPhysicalAudit()
	{
		base.FormClosing += frmPhysicalAudit_FormClosing;
		base.LocationChanged += frmPhysicalAudit_LocationChanged;
		base.Resize += frmPhysicalAudit_Resize;
		base.Load += frmPhysicalAudit_Load;
		base.KeyDown += frmPhysicalAudit_KeyDown;
		__ENCAddToList(this);
		blnImplementPhysicalAudit = false;
		blnInvDiffClicked = false;
		dblSessionQty = 0.0;
		blnHighlightCell = false;
		blnResetPhysicalQty = false;
		strDeletedIDs = "";
		strProdNotFound = new StringBuilder();
		objdall = new SMSConfigurationDAL();
		Gridcndtn = string.Empty;
		dtRFIDs = new DataTable();
		isRFIDShop = false;
		BypassRFIDRestriction = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPhysicalAudit));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		this.TabPhysicalAudit = new System.Windows.Forms.TabControl();
		this.TabPgPhysicalAudit = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkCurrSysInv = new System.Windows.Forms.CheckBox();
		this.chkAlertNewItem = new System.Windows.Forms.CheckBox();
		this.btnCheckSum = new System.Windows.Forms.Button();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.cboOptions = new System.Windows.Forms.ComboBox();
		this.btnCopyQuantity = new System.Windows.Forms.Button();
		this.btnFillAllProducts = new System.Windows.Forms.Button();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.grpBoxReIndex = new System.Windows.Forms.GroupBox();
		this.lblShopReIndex = new System.Windows.Forms.Label();
		this.btnCancelReIndex = new System.Windows.Forms.Button();
		this.btnReIndex = new System.Windows.Forms.Button();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.lblPassword = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnRefreshSysQty = new System.Windows.Forms.Button();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.btnFirstLoad = new System.Windows.Forms.Button();
		this.lblCurrentDateValue = new System.Windows.Forms.Label();
		this.lblCurrentDate = new System.Windows.Forms.Label();
		this.UiCtrlSessions1 = new Candela.uiCtrlSessions();
		this.dtPhysicalAuditDate = new System.Windows.Forms.DateTimePicker();
		this.lblPhysicalAuditDate = new System.Windows.Forms.Label();
		this.grpBoxMiscOperations = new System.Windows.Forms.GroupBox();
		this.btnInvDifference = new System.Windows.Forms.Button();
		this.btnDaySummary = new System.Windows.Forms.Button();
		this.btnSearch = new System.Windows.Forms.Button();
		this.btnShopReindex = new System.Windows.Forms.Button();
		this.btnImplementAudit = new System.Windows.Forms.Button();
		this.grdLineItems = new Janus.Windows.GridEX.GridEX();
		this.grpBoxLineItems = new System.Windows.Forms.GroupBox();
		this.btnInvertLineItems = new System.Windows.Forms.Button();
		this.btnAllLineItems = new System.Windows.Forms.Button();
		this.TabPgPhyInvDiff = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lblTotalNotInPhysical = new System.Windows.Forms.Label();
		this.lblTotalNotInShop = new System.Windows.Forms.Label();
		this.lstViewNotInPhy = new System.Windows.Forms.ListView();
		this.ColumnHeader1 = new System.Windows.Forms.ColumnHeader();
		this.lblNotInPhyInv = new System.Windows.Forms.Label();
		this.lstViewNotInShops = new System.Windows.Forms.ListView();
		this.ColumnHeader2 = new System.Windows.Forms.ColumnHeader();
		this.lblNotInShops = new System.Windows.Forms.Label();
		this.grdInvDifference = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabPageDaySummary = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.btnHighlightProduct = new System.Windows.Forms.Button();
		this.btnResetPhysicalQty = new System.Windows.Forms.Button();
		this.chkShowDetail = new System.Windows.Forms.CheckBox();
		this.grpBoxReportDetail = new System.Windows.Forms.GroupBox();
		this.optBoth = new System.Windows.Forms.RadioButton();
		this.optOnlyAmt = new System.Windows.Forms.RadioButton();
		this.optOnlyQty = new System.Windows.Forms.RadioButton();
		this.grdDaySummaryReport = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grpBoxShopInfo = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.dtToDate = new System.Windows.Forms.DateTimePicker();
		this.lblSeparator = new System.Windows.Forms.Label();
		this.lstBoxShops = new System.Windows.Forms.ListBox();
		this.dtFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblDateRange = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnStockAuditReversal = new System.Windows.Forms.ToolStripMenuItem();
		this.btnStockAuditReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnLoadRFID = new System.Windows.Forms.Button();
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
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.TabPhysicalAudit.SuspendLayout();
		this.TabPgPhysicalAudit.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpBoxReIndex.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpBoxMiscOperations.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdLineItems).BeginInit();
		this.grpBoxLineItems.SuspendLayout();
		this.TabPgPhyInvDiff.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdInvDifference).BeginInit();
		this.TabPageDaySummary.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.grpBoxReportDetail.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDaySummaryReport).BeginInit();
		this.grpBoxShopInfo.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		this.SuspendLayout();
		this.TabPhysicalAudit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabPhysicalAudit.Controls.Add(this.TabPgPhysicalAudit);
		this.TabPhysicalAudit.Controls.Add(this.TabPgPhyInvDiff);
		this.TabPhysicalAudit.Controls.Add(this.TabPageDaySummary);
		System.Windows.Forms.TabControl tabPhysicalAudit = this.TabPhysicalAudit;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabPhysicalAudit.Location = location;
		System.Windows.Forms.TabControl tabPhysicalAudit2 = this.TabPhysicalAudit;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPhysicalAudit2.Margin = margin;
		this.TabPhysicalAudit.Name = "TabPhysicalAudit";
		System.Windows.Forms.TabControl tabPhysicalAudit3 = this.TabPhysicalAudit;
		location = new System.Drawing.Point(0, 0);
		tabPhysicalAudit3.Padding = location;
		this.TabPhysicalAudit.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPhysicalAudit4 = this.TabPhysicalAudit;
		System.Drawing.Size size = new System.Drawing.Size(1028, 560);
		tabPhysicalAudit4.Size = size;
		this.TabPhysicalAudit.TabIndex = 1;
		this.TabPgPhysicalAudit.Controls.Add(this.GroupBox2);
		this.TabPgPhysicalAudit.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgPhysicalAudit = this.TabPgPhysicalAudit;
		location = new System.Drawing.Point(4, 22);
		tabPgPhysicalAudit.Location = location;
		System.Windows.Forms.TabPage tabPgPhysicalAudit2 = this.TabPgPhysicalAudit;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPhysicalAudit2.Margin = margin;
		this.TabPgPhysicalAudit.Name = "TabPgPhysicalAudit";
		System.Windows.Forms.TabPage tabPgPhysicalAudit3 = this.TabPgPhysicalAudit;
		size = new System.Drawing.Size(1020, 534);
		tabPgPhysicalAudit3.Size = size;
		this.TabPgPhysicalAudit.TabIndex = 0;
		this.TabPgPhysicalAudit.Text = "Physical Audit";
		this.TabPgPhysicalAudit.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.chkCurrSysInv);
		this.GroupBox2.Controls.Add(this.chkAlertNewItem);
		this.GroupBox2.Controls.Add(this.btnCheckSum);
		this.GroupBox2.Controls.Add(this.btnCriteriaLoader);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.cboOptions);
		this.GroupBox2.Controls.Add(this.btnCopyQuantity);
		this.GroupBox2.Controls.Add(this.btnFillAllProducts);
		this.GroupBox2.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox2.Controls.Add(this.lblProductCode);
		this.GroupBox2.Controls.Add(this.grpBoxReIndex);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(243, 6);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(768, 571);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.chkCurrSysInv.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkCurrSysInv;
		location = new System.Drawing.Point(260, 8);
		checkBox.Location = location;
		this.chkCurrSysInv.Name = "chkCurrSysInv";
		this.chkCurrSysInv.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox2 = this.chkCurrSysInv;
		size = new System.Drawing.Size(118, 17);
		checkBox2.Size = size;
		this.chkCurrSysInv.TabIndex = 21;
		this.chkCurrSysInv.Text = " Current System Inv";
		this.chkCurrSysInv.UseVisualStyleBackColor = true;
		this.chkAlertNewItem.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkAlertNewItem;
		location = new System.Drawing.Point(382, 8);
		checkBox3.Location = location;
		this.chkAlertNewItem.Name = "chkAlertNewItem";
		System.Windows.Forms.CheckBox checkBox4 = this.chkAlertNewItem;
		size = new System.Drawing.Size(155, 17);
		checkBox4.Size = size;
		this.chkAlertNewItem.TabIndex = 20;
		this.chkAlertNewItem.Text = "Alert for New Item in Grid";
		this.chkAlertNewItem.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnCheckSum;
		location = new System.Drawing.Point(263, 30);
		button.Location = location;
		this.btnCheckSum.Name = "btnCheckSum";
		System.Windows.Forms.Button button2 = this.btnCheckSum;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnCheckSum.TabIndex = 19;
		this.btnCheckSum.Text = "CheckSum";
		this.btnCheckSum.UseVisualStyleBackColor = true;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button3 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(222, 23);
		button3.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button4 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button4.Size = size;
		this.btnCriteriaLoader.TabIndex = 18;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.chkProductDetail.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkProductDetail;
		location = new System.Drawing.Point(538, 7);
		checkBox5.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox6 = this.chkProductDetail;
		size = new System.Drawing.Size(105, 17);
		checkBox6.Size = size;
		this.chkProductDetail.TabIndex = 15;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.cboOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboOptions.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboOptions;
		location = new System.Drawing.Point(646, 7);
		comboBox.Location = location;
		this.cboOptions.Name = "cboOptions";
		System.Windows.Forms.ComboBox comboBox2 = this.cboOptions;
		size = new System.Drawing.Size(116, 21);
		comboBox2.Size = size;
		this.cboOptions.TabIndex = 16;
		this.btnCopyQuantity.Image = (System.Drawing.Image)resources.GetObject("btnCopyQuantity.Image");
		System.Windows.Forms.Button button5 = this.btnCopyQuantity;
		location = new System.Drawing.Point(182, 23);
		button5.Location = location;
		this.btnCopyQuantity.Name = "btnCopyQuantity";
		System.Windows.Forms.Button button6 = this.btnCopyQuantity;
		size = new System.Drawing.Size(36, 30);
		button6.Size = size;
		this.btnCopyQuantity.TabIndex = 6;
		this.btnCopyQuantity.Tag = "HideText";
		this.btnCopyQuantity.UseVisualStyleBackColor = true;
		this.btnFillAllProducts.Image = (System.Drawing.Image)resources.GetObject("btnFillAllProducts.Image");
		System.Windows.Forms.Button button7 = this.btnFillAllProducts;
		location = new System.Drawing.Point(145, 23);
		button7.Location = location;
		this.btnFillAllProducts.Name = "btnFillAllProducts";
		System.Windows.Forms.Button button8 = this.btnFillAllProducts;
		size = new System.Drawing.Size(36, 30);
		button8.Size = size;
		this.btnFillAllProducts.TabIndex = 5;
		this.btnFillAllProducts.Tag = "HideText";
		this.btnFillAllProducts.UseVisualStyleBackColor = true;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.HSCode = "";
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = false;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(9, 33);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.NotForDiscount = false;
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
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.RFIDProduct = false;
		this.UiCtrlProductCode1.RFIDScanned = true;
		this.UiCtrlProductCode1.RFIDWhere = false;
		this.UiCtrlProductCode1.RRP = 0.0;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(133, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 13;
		this.UiCtrlProductCode1.Tag = "IsRequired";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Label label = this.lblProductCode;
		location = new System.Drawing.Point(6, 13);
		label.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label2 = this.lblProductCode;
		size = new System.Drawing.Size(74, 15);
		label2.Size = size;
		this.lblProductCode.TabIndex = 0;
		this.lblProductCode.Text = "Product Code";
		this.grpBoxReIndex.Controls.Add(this.lblShopReIndex);
		this.grpBoxReIndex.Controls.Add(this.btnCancelReIndex);
		this.grpBoxReIndex.Controls.Add(this.btnReIndex);
		this.grpBoxReIndex.Controls.Add(this.txtPassword);
		this.grpBoxReIndex.Controls.Add(this.lblPassword);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxReIndex;
		location = new System.Drawing.Point(263, 237);
		groupBox3.Location = location;
		this.grpBoxReIndex.Name = "grpBoxReIndex";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxReIndex;
		size = new System.Drawing.Size(176, 77);
		groupBox4.Size = size;
		this.grpBoxReIndex.TabIndex = 17;
		this.grpBoxReIndex.TabStop = false;
		this.grpBoxReIndex.Visible = false;
		this.lblShopReIndex.AutoSize = true;
		this.lblShopReIndex.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblShopReIndex;
		location = new System.Drawing.Point(6, 3);
		label3.Location = location;
		this.lblShopReIndex.Name = "lblShopReIndex";
		System.Windows.Forms.Label label4 = this.lblShopReIndex;
		size = new System.Drawing.Size(129, 20);
		label4.Size = size;
		this.lblShopReIndex.TabIndex = 1;
		this.lblShopReIndex.Text = "Shop Re-Index";
		System.Windows.Forms.Button button9 = this.btnCancelReIndex;
		location = new System.Drawing.Point(94, 46);
		button9.Location = location;
		this.btnCancelReIndex.Name = "btnCancelReIndex";
		System.Windows.Forms.Button button10 = this.btnCancelReIndex;
		size = new System.Drawing.Size(75, 23);
		button10.Size = size;
		this.btnCancelReIndex.TabIndex = 20;
		this.btnCancelReIndex.Text = "Cancel";
		this.btnCancelReIndex.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnReIndex;
		location = new System.Drawing.Point(18, 46);
		button11.Location = location;
		this.btnReIndex.Name = "btnReIndex";
		System.Windows.Forms.Button button12 = this.btnReIndex;
		size = new System.Drawing.Size(75, 23);
		button12.Size = size;
		this.btnReIndex.TabIndex = 19;
		this.btnReIndex.Text = "Ok";
		this.btnReIndex.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtPassword;
		location = new System.Drawing.Point(94, 25);
		textBox.Location = location;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtPassword;
		size = new System.Drawing.Size(75, 20);
		textBox2.Size = size;
		this.txtPassword.TabIndex = 18;
		this.lblPassword.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblPassword;
		location = new System.Drawing.Point(7, 26);
		label5.Location = location;
		this.lblPassword.Name = "lblPassword";
		System.Windows.Forms.Label label6 = this.lblPassword;
		size = new System.Drawing.Size(81, 13);
		label6.Size = size;
		this.lblPassword.TabIndex = 2;
		this.lblPassword.Text = "Enter Password";
		this.grdAllRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 59);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(759, 465);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(346, 30);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(416, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 14;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.GroupBox1.Controls.Add(this.btnRefreshSysQty);
		this.GroupBox1.Controls.Add(this.chkProductGroup);
		this.GroupBox1.Controls.Add(this.btnFirstLoad);
		this.GroupBox1.Controls.Add(this.lblCurrentDateValue);
		this.GroupBox1.Controls.Add(this.lblCurrentDate);
		this.GroupBox1.Controls.Add(this.UiCtrlSessions1);
		this.GroupBox1.Controls.Add(this.dtPhysicalAuditDate);
		this.GroupBox1.Controls.Add(this.lblPhysicalAuditDate);
		this.GroupBox1.Controls.Add(this.grpBoxMiscOperations);
		this.GroupBox1.Controls.Add(this.grdLineItems);
		this.GroupBox1.Controls.Add(this.grpBoxLineItems);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(226, 521);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button13 = this.btnRefreshSysQty;
		location = new System.Drawing.Point(15, 66);
		button13.Location = location;
		this.btnRefreshSysQty.Name = "btnRefreshSysQty";
		System.Windows.Forms.Button button14 = this.btnRefreshSysQty;
		size = new System.Drawing.Size(205, 23);
		button14.Size = size;
		this.btnRefreshSysQty.TabIndex = 16;
		this.btnRefreshSysQty.Text = "Refresh System Qty";
		this.btnRefreshSysQty.UseVisualStyleBackColor = true;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkProductGroup;
		location = new System.Drawing.Point(7, 497);
		checkBox7.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox8 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox8.Size = size;
		this.chkProductGroup.TabIndex = 15;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.btnFirstLoad.BackColor = System.Drawing.Color.Red;
		this.btnFirstLoad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button15 = this.btnFirstLoad;
		location = new System.Drawing.Point(163, 37);
		button15.Location = location;
		this.btnFirstLoad.Name = "btnFirstLoad";
		System.Windows.Forms.Button button16 = this.btnFirstLoad;
		size = new System.Drawing.Size(57, 23);
		button16.Size = size;
		this.btnFirstLoad.TabIndex = 10;
		this.btnFirstLoad.Text = "Load Inv";
		this.btnFirstLoad.UseVisualStyleBackColor = false;
		this.lblCurrentDateValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblCurrentDateValue;
		location = new System.Drawing.Point(88, 42);
		label7.Location = location;
		this.lblCurrentDateValue.Name = "lblCurrentDateValue";
		System.Windows.Forms.Label label8 = this.lblCurrentDateValue;
		size = new System.Drawing.Size(97, 20);
		label8.Size = size;
		this.lblCurrentDateValue.TabIndex = 9;
		this.lblCurrentDateValue.Text = "Date.Now";
		System.Windows.Forms.Label label9 = this.lblCurrentDate;
		location = new System.Drawing.Point(6, 42);
		label9.Location = location;
		this.lblCurrentDate.Name = "lblCurrentDate";
		System.Windows.Forms.Label label10 = this.lblCurrentDate;
		size = new System.Drawing.Size(88, 20);
		label10.Size = size;
		this.lblCurrentDate.TabIndex = 8;
		this.lblCurrentDate.Text = "Current Date >>";
		this.UiCtrlSessions1.Action = null;
		this.UiCtrlSessions1.DispatchProducts = null;
		Candela.uiCtrlSessions uiCtrlSessions2 = this.UiCtrlSessions1;
		location = new System.Drawing.Point(38, 348);
		uiCtrlSessions2.Location = location;
		this.UiCtrlSessions1.Name = "UiCtrlSessions1";
		this.UiCtrlSessions1.PhysicalInvChecks = null;
		this.UiCtrlSessions1.ResetPhysical = false;
		Candela.uiCtrlSessions uiCtrlSessions3 = this.UiCtrlSessions1;
		size = new System.Drawing.Size(147, 29);
		uiCtrlSessions3.Size = size;
		this.UiCtrlSessions1.STRAction = null;
		this.UiCtrlSessions1.SupplierInvoice = null;
		this.UiCtrlSessions1.TabIndex = 7;
		this.UiCtrlSessions1.TblUpdates = null;
		this.UiCtrlSessions1.UseFor = "Physical Audit";
		this.dtPhysicalAuditDate.CustomFormat = "";
		this.dtPhysicalAuditDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtPhysicalAuditDate;
		location = new System.Drawing.Point(91, 13);
		dateTimePicker.Location = location;
		this.dtPhysicalAuditDate.Name = "dtPhysicalAuditDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtPhysicalAuditDate;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker2.Size = size;
		this.dtPhysicalAuditDate.TabIndex = 1;
		System.Windows.Forms.Label label11 = this.lblPhysicalAuditDate;
		location = new System.Drawing.Point(6, 16);
		label11.Location = location;
		this.lblPhysicalAuditDate.Name = "lblPhysicalAuditDate";
		System.Windows.Forms.Label label12 = this.lblPhysicalAuditDate;
		size = new System.Drawing.Size(73, 20);
		label12.Size = size;
		this.lblPhysicalAuditDate.TabIndex = 0;
		this.lblPhysicalAuditDate.Text = "Audit Date";
		this.grpBoxMiscOperations.Controls.Add(this.btnInvDifference);
		this.grpBoxMiscOperations.Controls.Add(this.btnDaySummary);
		this.grpBoxMiscOperations.Controls.Add(this.btnSearch);
		this.grpBoxMiscOperations.Controls.Add(this.btnShopReindex);
		this.grpBoxMiscOperations.Controls.Add(this.btnImplementAudit);
		System.Windows.Forms.GroupBox groupBox7 = this.grpBoxMiscOperations;
		location = new System.Drawing.Point(6, 381);
		groupBox7.Location = location;
		this.grpBoxMiscOperations.Name = "grpBoxMiscOperations";
		System.Windows.Forms.GroupBox groupBox8 = this.grpBoxMiscOperations;
		size = new System.Drawing.Size(211, 108);
		groupBox8.Size = size;
		this.grpBoxMiscOperations.TabIndex = 4;
		this.grpBoxMiscOperations.TabStop = false;
		System.Windows.Forms.Button button17 = this.btnInvDifference;
		location = new System.Drawing.Point(109, 11);
		button17.Location = location;
		this.btnInvDifference.Name = "btnInvDifference";
		System.Windows.Forms.Button button18 = this.btnInvDifference;
		size = new System.Drawing.Size(93, 27);
		button18.Size = size;
		this.btnInvDifference.TabIndex = 9;
		this.btnInvDifference.Text = "Inv. Difference";
		this.btnInvDifference.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnDaySummary;
		location = new System.Drawing.Point(48, 78);
		button19.Location = location;
		this.btnDaySummary.Name = "btnDaySummary";
		System.Windows.Forms.Button button20 = this.btnDaySummary;
		size = new System.Drawing.Size(117, 27);
		button20.Size = size;
		this.btnDaySummary.TabIndex = 12;
		this.btnDaySummary.Text = "Day Summary Report";
		this.btnDaySummary.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSearch;
		location = new System.Drawing.Point(109, 45);
		button21.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button22 = this.btnSearch;
		size = new System.Drawing.Size(92, 27);
		button22.Size = size;
		this.btnSearch.TabIndex = 11;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnShopReindex;
		location = new System.Drawing.Point(9, 45);
		button23.Location = location;
		this.btnShopReindex.Name = "btnShopReindex";
		System.Windows.Forms.Button button24 = this.btnShopReindex;
		size = new System.Drawing.Size(94, 27);
		button24.Size = size;
		this.btnShopReindex.TabIndex = 10;
		this.btnShopReindex.Text = "Shop Re-Index";
		this.btnShopReindex.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnImplementAudit;
		location = new System.Drawing.Point(9, 11);
		button25.Location = location;
		this.btnImplementAudit.Name = "btnImplementAudit";
		System.Windows.Forms.Button button26 = this.btnImplementAudit;
		size = new System.Drawing.Size(94, 27);
		button26.Size = size;
		this.btnImplementAudit.TabIndex = 8;
		this.btnImplementAudit.Text = "Implement Audit";
		this.btnImplementAudit.UseVisualStyleBackColor = true;
		this.grdLineItems.AutomaticSort = false;
		this.grdLineItems.ColumnHeaders = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdLineItems_DesignTimeLayout.LayoutString");
		this.grdLineItems.DesignTimeLayout = gridEXLayout;
		this.grdLineItems.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdLineItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdLineItems.GroupByBoxVisible = false;
		this.grdLineItems.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdLineItems;
		location = new System.Drawing.Point(15, 110);
		gridEX3.Location = location;
		this.grdLineItems.Name = "grdLineItems";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdLineItems;
		size = new System.Drawing.Size(170, 220);
		gridEX4.Size = size;
		this.grdLineItems.TabIndex = 2;
		this.grpBoxLineItems.Controls.Add(this.btnInvertLineItems);
		this.grpBoxLineItems.Controls.Add(this.btnAllLineItems);
		System.Windows.Forms.GroupBox groupBox9 = this.grpBoxLineItems;
		location = new System.Drawing.Point(9, 96);
		groupBox9.Location = location;
		this.grpBoxLineItems.Name = "grpBoxLineItems";
		System.Windows.Forms.GroupBox groupBox10 = this.grpBoxLineItems;
		size = new System.Drawing.Size(208, 242);
		groupBox10.Size = size;
		this.grpBoxLineItems.TabIndex = 2;
		this.grpBoxLineItems.TabStop = false;
		this.grpBoxLineItems.Text = "Line Items";
		this.btnInvertLineItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this.btnInvertLineItems;
		location = new System.Drawing.Point(182, 37);
		button27.Location = location;
		System.Windows.Forms.Button button28 = this.btnInvertLineItems;
		margin = new System.Windows.Forms.Padding(0);
		button28.Margin = margin;
		this.btnInvertLineItems.Name = "btnInvertLineItems";
		System.Windows.Forms.Button button29 = this.btnInvertLineItems;
		size = new System.Drawing.Size(20, 22);
		button29.Size = size;
		this.btnInvertLineItems.TabIndex = 4;
		this.btnInvertLineItems.Tag = "HideText";
		this.btnInvertLineItems.Text = "I";
		this.btnInvertLineItems.UseVisualStyleBackColor = true;
		this.btnAllLineItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button30 = this.btnAllLineItems;
		location = new System.Drawing.Point(182, 13);
		button30.Location = location;
		System.Windows.Forms.Button button31 = this.btnAllLineItems;
		margin = new System.Windows.Forms.Padding(0);
		button31.Margin = margin;
		this.btnAllLineItems.Name = "btnAllLineItems";
		System.Windows.Forms.Button button32 = this.btnAllLineItems;
		size = new System.Drawing.Size(20, 22);
		button32.Size = size;
		this.btnAllLineItems.TabIndex = 3;
		this.btnAllLineItems.Tag = "HideText";
		this.btnAllLineItems.Text = "A";
		this.btnAllLineItems.UseVisualStyleBackColor = true;
		this.TabPgPhyInvDiff.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgPhyInvDiff = this.TabPgPhyInvDiff;
		location = new System.Drawing.Point(4, 22);
		tabPgPhyInvDiff.Location = location;
		this.TabPgPhyInvDiff.Name = "TabPgPhyInvDiff";
		System.Windows.Forms.TabPage tabPgPhyInvDiff2 = this.TabPgPhyInvDiff;
		size = new System.Drawing.Size(1020, 534);
		tabPgPhyInvDiff2.Size = size;
		this.TabPgPhyInvDiff.TabIndex = 1;
		this.TabPgPhyInvDiff.Text = "Inventory Difference";
		this.TabPgPhyInvDiff.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.lblTotalNotInPhysical);
		this.GroupBox3.Controls.Add(this.lblTotalNotInShop);
		this.GroupBox3.Controls.Add(this.lstViewNotInPhy);
		this.GroupBox3.Controls.Add(this.lblNotInPhyInv);
		this.GroupBox3.Controls.Add(this.lstViewNotInShops);
		this.GroupBox3.Controls.Add(this.lblNotInShops);
		this.GroupBox3.Controls.Add(this.grdInvDifference);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 523);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.lblTotalNotInPhysical.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblTotalNotInPhysical.AutoSize = true;
		this.lblTotalNotInPhysical.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lblTotalNotInPhysical;
		location = new System.Drawing.Point(830, 502);
		label13.Location = location;
		this.lblTotalNotInPhysical.Name = "lblTotalNotInPhysical";
		System.Windows.Forms.Label label14 = this.lblTotalNotInPhysical;
		size = new System.Drawing.Size(71, 15);
		label14.Size = size;
		this.lblTotalNotInPhysical.TabIndex = 7;
		this.lblTotalNotInPhysical.Text = "Products: ";
		this.lblTotalNotInShop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblTotalNotInShop.AutoSize = true;
		this.lblTotalNotInShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.lblTotalNotInShop;
		location = new System.Drawing.Point(830, 249);
		label15.Location = location;
		this.lblTotalNotInShop.Name = "lblTotalNotInShop";
		System.Windows.Forms.Label label16 = this.lblTotalNotInShop;
		size = new System.Drawing.Size(71, 15);
		label16.Size = size;
		this.lblTotalNotInShop.TabIndex = 5;
		this.lblTotalNotInShop.Text = "Products: ";
		this.lstViewNotInPhy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lstViewNotInPhy.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.ColumnHeader1 });
		this.lstViewNotInPhy.GridLines = true;
		this.lstViewNotInPhy.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
		this.lstViewNotInPhy.HideSelection = false;
		System.Windows.Forms.ListView listView = this.lstViewNotInPhy;
		location = new System.Drawing.Point(830, 311);
		listView.Location = location;
		this.lstViewNotInPhy.MultiSelect = false;
		this.lstViewNotInPhy.Name = "lstViewNotInPhy";
		System.Windows.Forms.ListView listView2 = this.lstViewNotInPhy;
		size = new System.Drawing.Size(156, 188);
		listView2.Size = size;
		this.lstViewNotInPhy.TabIndex = 7;
		this.lstViewNotInPhy.UseCompatibleStateImageBehavior = false;
		this.lstViewNotInPhy.View = System.Windows.Forms.View.Details;
		this.ColumnHeader1.Text = "Product Code";
		this.ColumnHeader1.Width = 151;
		this.lblNotInPhyInv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Label label17 = this.lblNotInPhyInv;
		location = new System.Drawing.Point(830, 294);
		label17.Location = location;
		this.lblNotInPhyInv.Name = "lblNotInPhyInv";
		System.Windows.Forms.Label label18 = this.lblNotInPhyInv;
		size = new System.Drawing.Size(88, 14);
		label18.Size = size;
		this.lblNotInPhyInv.TabIndex = 6;
		this.lblNotInPhyInv.Text = "Not In Physical";
		this.lstViewNotInShops.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lstViewNotInShops.Columns.AddRange(new System.Windows.Forms.ColumnHeader[1] { this.ColumnHeader2 });
		this.lstViewNotInShops.GridLines = true;
		this.lstViewNotInShops.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
		this.lstViewNotInShops.HideSelection = false;
		System.Windows.Forms.ListView listView3 = this.lstViewNotInShops;
		location = new System.Drawing.Point(830, 60);
		listView3.Location = location;
		this.lstViewNotInShops.Name = "lstViewNotInShops";
		System.Windows.Forms.ListView listView4 = this.lstViewNotInShops;
		size = new System.Drawing.Size(156, 186);
		listView4.Size = size;
		this.lstViewNotInShops.TabIndex = 4;
		this.lstViewNotInShops.UseCompatibleStateImageBehavior = false;
		this.lstViewNotInShops.View = System.Windows.Forms.View.Details;
		this.ColumnHeader2.Width = 151;
		this.lblNotInShops.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Label label19 = this.lblNotInShops;
		location = new System.Drawing.Point(830, 40);
		label19.Location = location;
		this.lblNotInShops.Name = "lblNotInShops";
		System.Windows.Forms.Label label20 = this.lblNotInShops;
		size = new System.Drawing.Size(77, 14);
		label20.Size = size;
		this.lblNotInShops.TabIndex = 3;
		this.lblNotInShops.Text = "Not In Shops";
		this.grdInvDifference.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdInvDifference.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdInvDifference.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdInvDifference.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdInvDifference.GroupByBoxVisible = false;
		this.grdInvDifference.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdInvDifference;
		location = new System.Drawing.Point(3, 40);
		gridEX5.Location = location;
		this.grdInvDifference.Name = "grdInvDifference";
		this.grdInvDifference.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdInvDifference;
		size = new System.Drawing.Size(808, 477);
		gridEX6.Size = size;
		this.grdInvDifference.TabIndex = 2;
		this.grdInvDifference.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdInvDifference.Tag = "NotSearchScreen";
		this.grdInvDifference.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdInvDifference;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(807, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 1;
		this.UiCtrlGridBar2.TabStop = false;
		this.TabPageDaySummary.Controls.Add(this.GroupBox4);
		this.TabPageDaySummary.Controls.Add(this.grpBoxShopInfo);
		System.Windows.Forms.TabPage tabPageDaySummary = this.TabPageDaySummary;
		location = new System.Drawing.Point(4, 22);
		tabPageDaySummary.Location = location;
		this.TabPageDaySummary.Name = "TabPageDaySummary";
		System.Windows.Forms.TabPage tabPageDaySummary2 = this.TabPageDaySummary;
		margin = new System.Windows.Forms.Padding(3);
		tabPageDaySummary2.Padding = margin;
		System.Windows.Forms.TabPage tabPageDaySummary3 = this.TabPageDaySummary;
		size = new System.Drawing.Size(1020, 534);
		tabPageDaySummary3.Size = size;
		this.TabPageDaySummary.TabIndex = 2;
		this.TabPageDaySummary.Text = "Day Summary Report";
		this.TabPageDaySummary.UseVisualStyleBackColor = true;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.btnHighlightProduct);
		this.GroupBox4.Controls.Add(this.btnResetPhysicalQty);
		this.GroupBox4.Controls.Add(this.chkShowDetail);
		this.GroupBox4.Controls.Add(this.grpBoxReportDetail);
		this.GroupBox4.Controls.Add(this.grdDaySummaryReport);
		this.GroupBox4.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox4;
		location = new System.Drawing.Point(192, 9);
		groupBox13.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox4;
		size = new System.Drawing.Size(822, 519);
		groupBox14.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.btnHighlightProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnHighlightProduct.BackColor = System.Drawing.Color.MediumPurple;
		this.btnHighlightProduct.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button33 = this.btnHighlightProduct;
		location = new System.Drawing.Point(709, 17);
		button33.Location = location;
		this.btnHighlightProduct.Name = "btnHighlightProduct";
		System.Windows.Forms.Button button34 = this.btnHighlightProduct;
		size = new System.Drawing.Size(105, 23);
		button34.Size = size;
		this.btnHighlightProduct.TabIndex = 5;
		this.btnHighlightProduct.Text = "Highlight Product";
		this.btnHighlightProduct.UseVisualStyleBackColor = false;
		this.btnResetPhysicalQty.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnResetPhysicalQty.BackColor = System.Drawing.Color.Red;
		this.btnResetPhysicalQty.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button35 = this.btnResetPhysicalQty;
		location = new System.Drawing.Point(606, 17);
		button35.Location = location;
		this.btnResetPhysicalQty.Name = "btnResetPhysicalQty";
		System.Windows.Forms.Button button36 = this.btnResetPhysicalQty;
		size = new System.Drawing.Size(89, 23);
		button36.Size = size;
		this.btnResetPhysicalQty.TabIndex = 5;
		this.btnResetPhysicalQty.Text = "Reset Phy Qty";
		this.btnResetPhysicalQty.UseVisualStyleBackColor = false;
		this.chkShowDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkShowDetail;
		location = new System.Drawing.Point(183, 17);
		checkBox9.Location = location;
		this.chkShowDetail.Name = "chkShowDetail";
		System.Windows.Forms.CheckBox checkBox10 = this.chkShowDetail;
		size = new System.Drawing.Size(93, 17);
		checkBox10.Size = size;
		this.chkShowDetail.TabIndex = 4;
		this.chkShowDetail.Text = "Product Detail";
		this.chkShowDetail.UseVisualStyleBackColor = true;
		this.grpBoxReportDetail.Controls.Add(this.optBoth);
		this.grpBoxReportDetail.Controls.Add(this.optOnlyAmt);
		this.grpBoxReportDetail.Controls.Add(this.optOnlyQty);
		System.Windows.Forms.GroupBox groupBox15 = this.grpBoxReportDetail;
		location = new System.Drawing.Point(3, 8);
		groupBox15.Location = location;
		this.grpBoxReportDetail.Name = "grpBoxReportDetail";
		System.Windows.Forms.GroupBox groupBox16 = this.grpBoxReportDetail;
		size = new System.Drawing.Size(162, 34);
		groupBox16.Size = size;
		this.grpBoxReportDetail.TabIndex = 0;
		this.grpBoxReportDetail.TabStop = false;
		this.grpBoxReportDetail.Text = "Report Detail";
		this.optBoth.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optBoth;
		location = new System.Drawing.Point(111, 12);
		radioButton.Location = location;
		this.optBoth.Name = "optBoth";
		System.Windows.Forms.RadioButton radioButton2 = this.optBoth;
		size = new System.Drawing.Size(47, 17);
		radioButton2.Size = size;
		this.optBoth.TabIndex = 3;
		this.optBoth.TabStop = true;
		this.optBoth.Text = "Both";
		this.optBoth.UseVisualStyleBackColor = true;
		this.optOnlyAmt.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optOnlyAmt;
		location = new System.Drawing.Point(50, 12);
		radioButton3.Location = location;
		this.optOnlyAmt.Name = "optOnlyAmt";
		System.Windows.Forms.RadioButton radioButton4 = this.optOnlyAmt;
		size = new System.Drawing.Size(61, 17);
		radioButton4.Size = size;
		this.optOnlyAmt.TabIndex = 2;
		this.optOnlyAmt.TabStop = true;
		this.optOnlyAmt.Text = "Amount";
		this.optOnlyAmt.UseVisualStyleBackColor = true;
		this.optOnlyQty.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optOnlyQty;
		location = new System.Drawing.Point(6, 12);
		radioButton5.Location = location;
		this.optOnlyQty.Name = "optOnlyQty";
		System.Windows.Forms.RadioButton radioButton6 = this.optOnlyQty;
		size = new System.Drawing.Size(41, 17);
		radioButton6.Size = size;
		this.optOnlyQty.TabIndex = 1;
		this.optOnlyQty.TabStop = true;
		this.optOnlyQty.Text = "Qty";
		this.optOnlyQty.UseVisualStyleBackColor = true;
		this.grdDaySummaryReport.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdDaySummaryReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdDaySummaryReport.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDaySummaryReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDaySummaryReport.GroupByBoxVisible = false;
		this.grdDaySummaryReport.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdDaySummaryReport;
		location = new System.Drawing.Point(3, 68);
		gridEX7.Location = location;
		this.grdDaySummaryReport.Name = "grdDaySummaryReport";
		this.grdDaySummaryReport.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdDaySummaryReport;
		size = new System.Drawing.Size(813, 443);
		gridEX8.Size = size;
		this.grdDaySummaryReport.TabIndex = 5;
		this.grdDaySummaryReport.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDaySummaryReport.Tag = "";
		this.grdDaySummaryReport.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(3, 43);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdDaySummaryReport;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(813, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 5;
		this.UiCtrlGridBar3.TabStop = false;
		this.grpBoxShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grpBoxShopInfo.Controls.Add(this.btnGenerateReport);
		this.grpBoxShopInfo.Controls.Add(this.dtToDate);
		this.grpBoxShopInfo.Controls.Add(this.lblSeparator);
		this.grpBoxShopInfo.Controls.Add(this.lstBoxShops);
		this.grpBoxShopInfo.Controls.Add(this.dtFromDate);
		this.grpBoxShopInfo.Controls.Add(this.lblDateRange);
		System.Windows.Forms.GroupBox groupBox17 = this.grpBoxShopInfo;
		location = new System.Drawing.Point(7, 6);
		groupBox17.Location = location;
		this.grpBoxShopInfo.Name = "grpBoxShopInfo";
		System.Windows.Forms.GroupBox groupBox18 = this.grpBoxShopInfo;
		size = new System.Drawing.Size(179, 509);
		groupBox18.Size = size;
		this.grpBoxShopInfo.TabIndex = 0;
		this.grpBoxShopInfo.TabStop = false;
		this.grpBoxShopInfo.Text = "Shop Info";
		this.btnGenerateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this.btnGenerateReport;
		location = new System.Drawing.Point(20, 259);
		button37.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button38 = this.btnGenerateReport;
		size = new System.Drawing.Size(150, 23);
		button38.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtToDate;
		location = new System.Drawing.Point(54, 215);
		dateTimePicker3.Location = location;
		this.dtToDate.Name = "dtToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtToDate;
		size = new System.Drawing.Size(116, 20);
		dateTimePicker4.Size = size;
		this.dtToDate.TabIndex = 4;
		this.lblSeparator.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblSeparator;
		location = new System.Drawing.Point(18, 219);
		label21.Location = location;
		this.lblSeparator.Name = "lblSeparator";
		System.Windows.Forms.Label label22 = this.lblSeparator;
		size = new System.Drawing.Size(20, 13);
		label22.Size = size;
		this.lblSeparator.TabIndex = 4;
		this.lblSeparator.Text = "To";
		this.lstBoxShops.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstBoxShops;
		location = new System.Drawing.Point(15, 23);
		listBox.Location = location;
		this.lstBoxShops.Name = "lstBoxShops";
		System.Windows.Forms.ListBox listBox2 = this.lstBoxShops;
		size = new System.Drawing.Size(155, 160);
		listBox2.Size = size;
		this.lstBoxShops.TabIndex = 1;
		this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtFromDate;
		location = new System.Drawing.Point(54, 189);
		dateTimePicker5.Location = location;
		this.dtFromDate.Name = "dtFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtFromDate;
		size = new System.Drawing.Size(116, 20);
		dateTimePicker6.Size = size;
		this.dtFromDate.TabIndex = 2;
		this.lblDateRange.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblDateRange;
		location = new System.Drawing.Point(18, 193);
		label23.Location = location;
		this.lblDateRange.Name = "lblDateRange";
		System.Windows.Forms.Label label24 = this.lblDateRange;
		size = new System.Drawing.Size(30, 13);
		label24.Size = size;
		this.lblDateRange.TabIndex = 3;
		this.lblDateRange.Text = "Date";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.btnLoadRFID);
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(921, 4);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 56;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.btnStockAuditReversal, this.btnStockAuditReport });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnStockAuditReversal.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnStockAuditReversal.Name = "btnStockAuditReversal";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnStockAuditReversal;
		size = new System.Drawing.Size(200, 22);
		toolStripMenuItem.Size = size;
		this.btnStockAuditReversal.Text = "Stock Audit Reversal";
		this.btnStockAuditReport.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnStockAuditReport.Name = "btnStockAuditReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnStockAuditReport;
		size = new System.Drawing.Size(200, 22);
		toolStripMenuItem2.Size = size;
		this.btnStockAuditReport.Text = "B-06 Stock Audit Report";
		this.btnLoadRFID.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button39 = this.btnLoadRFID;
		location = new System.Drawing.Point(619, 0);
		button39.Location = location;
		this.btnLoadRFID.Name = "btnLoadRFID";
		System.Windows.Forms.Button button40 = this.btnLoadRFID;
		size = new System.Drawing.Size(75, 48);
		button40.Size = size;
		this.btnLoadRFID.TabIndex = 10;
		this.btnLoadRFID.Text = "Load Items from RFID";
		this.btnLoadRFID.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button41 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button41.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button42 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button43 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button43.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button44 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button44.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button45 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button45.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button46 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button46.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button47 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button47.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button48 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button48.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button49 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button49.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button50 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button50.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button51 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button51.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button52 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button52.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button53 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button53.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button54 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button54.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button55 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button55.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button56 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button56.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button57 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button57.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button58 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button58.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top;
		System.Windows.Forms.Button button59 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button59.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button60 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button60.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.grpSearchLoader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox19 = this.grpSearchLoader;
		location = new System.Drawing.Point(246, 89);
		groupBox19.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox20 = this.grpSearchLoader;
		size = new System.Drawing.Size(499, 328);
		groupBox20.Size = size;
		this.grpSearchLoader.TabIndex = 20;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button61 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button61.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button62 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button62.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button63 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button63.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button64 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button64.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		this.UiCtrlReportCriteria1.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(4, 13);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		this.UiCtrlReportCriteria1.SelectedProduct = "";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(495, 309);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 604);
		this.ClientSize = size;
		this.Controls.Add(this.grpSearchLoader);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPhysicalAudit);
		this.KeyPreview = true;
		this.Name = "frmPhysicalAudit";
		this.Text = "Physical Audit";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPhysicalAudit.ResumeLayout(false);
		this.TabPgPhysicalAudit.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpBoxReIndex.ResumeLayout(false);
		this.grpBoxReIndex.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpBoxMiscOperations.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdLineItems).EndInit();
		this.grpBoxLineItems.ResumeLayout(false);
		this.TabPgPhyInvDiff.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdInvDifference).EndInit();
		this.TabPageDaySummary.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.grpBoxReportDetail.ResumeLayout(false);
		this.grpBoxReportDetail.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDaySummaryReport).EndInit();
		this.grpBoxShopInfo.ResumeLayout(false);
		this.grpBoxShopInfo.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.grpSearchLoader.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				switch (Condition)
				{
				case "All Records":
				{
					grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[0].FormatString = "";
					grdAllRecords.RootTable.Columns[0].Visible = false;
					grdAllRecords.RootTable.Columns[17].FormatString = "";
					grdAllRecords.RootTable.Columns[21].FormatString = "";
					grdAllRecords.RootTable.Columns[23].Visible = false;
					grdAllRecords.RootTable.Columns[21].Visible = false;
					grdAllRecords.RootTable.Columns[17].Visible = false;
					grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdAllRecords.RootTable.Columns[19].FormatString = "";
					grdAllRecords.RootTable.Columns[19].Visible = false;
					grdAllRecords.RootTable.Columns[20].FormatString = "";
					grdAllRecords.RootTable.Columns[20].Visible = false;
					grdAllRecords.RootTable.Columns[22].FormatString = "";
					grdAllRecords.RootTable.Columns[22].Visible = false;
					grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[10].EditType = EditType.TextBox;
					grdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[13].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[14].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[15].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[16].EditType = EditType.TextBox;
					grdAllRecords.RootTable.Columns[17].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[18].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[19].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[21].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[12].EditType = EditType.NoEdit;
					grdAllRecords.RootTable.Columns[8].EditType = EditType.TextBox;
					grdAllRecords.RootTable.Columns[9].EditType = EditType.TextBox;
					grdAllRecords.RootTable.Columns[9].MaxLength = 7;
					grdAllRecords.RootTable.Columns[8].MaxLength = 6;
					grdAllRecords.RootTable.Columns[2].Width = 300;
					grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdAllRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[10].MaxLength = 8;
					grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(0);
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(0);
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(0);
					grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(0);
					grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = Color.Cyan;
					grdAllRecords.RootTable.Columns[6].CellStyle.BackColor = Color.LightGreen;
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
					grdAllRecords.RootTable.Columns[13].Visible = false;
					grdAllRecords.RootTable.Columns[18].Visible = false;
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
					{
						grdAllRecords.RootTable.Columns[3].Visible = false;
						grdAllRecords.RootTable.Columns[4].Visible = false;
					}
					else
					{
						grdAllRecords.RootTable.Columns[3].Visible = true;
						grdAllRecords.RootTable.Columns[4].Visible = true;
					}
					if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
					{
						if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv")))
						{
							grdAllRecords.RootTable.Columns[7].Visible = true;
							grdAllRecords.RootTable.Columns[11].Visible = true;
							grdAllRecords.RootTable.Columns[15].Visible = true;
							if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_in_phy_Audit")))
							{
								grdAllRecords.RootTable.Columns[5].Visible = true;
								grdAllRecords.RootTable.Columns[6].Visible = true;
							}
							else
							{
								grdAllRecords.RootTable.Columns[5].Visible = false;
								grdAllRecords.RootTable.Columns[6].Visible = false;
							}
						}
						else
						{
							grdAllRecords.RootTable.Columns[7].Visible = false;
							grdAllRecords.RootTable.Columns[11].Visible = false;
							grdAllRecords.RootTable.Columns[15].Visible = false;
							grdAllRecords.RootTable.Columns[5].Visible = false;
							grdAllRecords.RootTable.Columns[6].Visible = false;
						}
					}
					else
					{
						grdAllRecords.RootTable.Columns[7].Visible = true;
						if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_in_phy_Audit")))
						{
							grdAllRecords.RootTable.Columns[5].Visible = true;
							grdAllRecords.RootTable.Columns[6].Visible = true;
						}
						else
						{
							grdAllRecords.RootTable.Columns[5].Visible = false;
							grdAllRecords.RootTable.Columns[6].Visible = false;
						}
					}
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_in_phy_Audit")))
					{
						grdAllRecords.RootTable.Columns[8].Visible = true;
						grdAllRecords.RootTable.Columns[9].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[8].Visible = false;
						grdAllRecords.RootTable.Columns[9].Visible = false;
					}
					chkProductDetail_CheckedChanged(chkProductDetail, null);
					int num = grdAllRecords.RootTable.Columns.Count - 1;
					int num2 = 22;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						grdAllRecords.RootTable.Columns[num2].Visible = false;
						num2++;
					}
					chkCurrSysInv_CheckedChanged(chkCurrSysInv, null);
					break;
				}
				case "Line Items":
					grdLineItems.RootTable.Columns[2].EditType = EditType.NoEdit;
					grdLineItems.RecordNavigator = false;
					break;
				case "Inventory Difference":
				{
					grdInvDifference.RootTable.Columns[0].Visible = false;
					grdInvDifference.RootTable.Columns[2].Caption = "System Inventory";
					grdInvDifference.RootTable.Columns[3].Caption = "Shop Inventory";
					grdInvDifference.RootTable.Columns[4].Caption = "Difference";
					grdInvDifference.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
					grdInvDifference.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdInvDifference.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdInvDifference.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
					grdInvDifference.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdInvDifference.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdInvDifference.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
					grdInvDifference.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdInvDifference.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					int num5 = Screen.PrimaryScreen.Bounds.Width;
					int num6 = Screen.PrimaryScreen.Bounds.Height;
					if (num5 > 1024)
					{
						grdAllRecords.RootTable.Columns[0].Width = 150;
						grdAllRecords.RootTable.Columns[1].Width = 250;
						grdAllRecords.RootTable.Columns[2].Width = 250;
						grdAllRecords.RootTable.Columns[3].Width = 250;
					}
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdInvDifference", grdInvDifference);
					break;
				}
				case "Day Summary Report":
					grdDaySummaryReport.RootTable.Columns[0].FormatString = "";
					grdDaySummaryReport.RootTable.Columns[0].Visible = false;
					grdDaySummaryReport.RootTable.Columns[1].FormatString = "";
					grdDaySummaryReport.RootTable.Columns[1].Visible = false;
					grdDaySummaryReport.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[6].Visible = false;
					grdDaySummaryReport.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[7].Visible = false;
					grdDaySummaryReport.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[8].Visible = false;
					grdDaySummaryReport.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdDaySummaryReport.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdDaySummaryReport.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
					grdDaySummaryReport.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
					{
						grdDaySummaryReport.RootTable.Columns[4].Visible = false;
						grdDaySummaryReport.RootTable.Columns[5].Visible = false;
					}
					else
					{
						grdDaySummaryReport.RootTable.Columns[4].Visible = true;
						grdDaySummaryReport.RootTable.Columns[5].Visible = true;
					}
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdDaySummaryReport", grdDaySummaryReport);
					chkShowDetail_CheckedChanged(chkShowDetail, null);
					optOnlyQty.Checked = true;
					optOnlyAmt_Click(optOnlyQty, null);
					foreach (GridEXColumn column in grdDaySummaryReport.RootTable.Columns)
					{
						column.AutoSize();
					}
					break;
				}
				if (!chkProductGroup.Checked || grdAllRecords.RowCount <= 0 || 1 == 0)
				{
					return;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num7 = array.Length - 1;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						int num4 = num7;
						if (num9 <= num4)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num8].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num8].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num8++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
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
				btnImplementAudit.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
				chkCurrSysInv.Checked = false;
				chkCurrSysInv.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				chkCurrSysInv.Checked = false;
				chkCurrSysInv.Enabled = false;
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
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
					{
						if (mobjControlList["btnImplementAudit"] == null)
						{
							btnImplementAudit.Enabled = false;
						}
						else
						{
							btnImplementAudit.Enabled = true;
						}
					}
					else
					{
						btnImplementAudit.Enabled = false;
					}
				}
				else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					btnImplementAudit.Enabled = new PhysicalAuditDAL().CanImplementPhysicalAudit(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					if (mobjControlList["btnImplementAudit"] == null)
					{
						btnImplementAudit.Enabled = false;
					}
					else
					{
						btnImplementAudit.Enabled = true;
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				chkCurrSysInv.Checked = false;
				chkCurrSysInv.Enabled = true;
				btnNew.Enabled = false;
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
					{
						if (mobjControlList["btnImplementAudit"] == null)
						{
							btnImplementAudit.Enabled = false;
						}
						else
						{
							btnImplementAudit.Enabled = true;
						}
					}
					else
					{
						btnImplementAudit.Enabled = false;
					}
				}
				else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv"), "False", TextCompare: false) == 0)
					{
						chkCurrSysInv.Enabled = false;
					}
					btnImplementAudit.Enabled = new PhysicalAuditDAL().CanImplementPhysicalAudit(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					if (mobjControlList["btnImplementAudit"] == null)
					{
						btnImplementAudit.Enabled = false;
					}
					else
					{
						btnImplementAudit.Enabled = true;
					}
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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

	public bool IsValidateForDelete()
	{
		try
		{
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) != 1.0)
			{
				if (global::Utility.Utility.gblnIsReplicatedShop)
				{
					if (new PhysicalAuditDAL().PhysicalAuditCount(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
					{
						if (mPKID == 1)
						{
							return true;
						}
						return false;
					}
					return true;
				}
				return true;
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

	public bool Delete(string Condition = "")
	{
		try
		{
			if (IsValidateForDelete())
			{
				if (grdAllRecords.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoValidRecInGridValidation"));
					blnImplementPhysicalAudit = false;
				}
				else
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						Cursor = Cursors.WaitCursor;
						FillModel();
						PhysicalAuditDAL physicalAuditDAL = new PhysicalAuditDAL();
						physicalAuditDAL.Deleted(mobjModel);
						dtRFIDs = new DataTable();
						GetAllRecords();
					}
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLastPhysicalAuditDeletion"));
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
			Cursor = Cursors.Arrow;
		}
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
			cboOptions.Items.Insert(0, "---Select---");
			cboOptions.Items.Insert(1, "Delete Empty Rows");
			cboOptions.Items.Insert(2, "Show Difference Only");
			cboOptions.SelectedIndex = 0;
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			DataView dataView = new DataView();
			dataView = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Line Item ID] <> 0");
			dataView.Sort = "[Sort Order]";
			grdLineItems.RootTable.SortKeys.Clear();
			grdLineItems.DataSource = dataView;
			lstBoxShops.Items.Insert(0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		try
		{
			if (blnImplementPhysicalAudit)
			{
				btnRefreshSysQty_Click(null, null);
			}
			grdAllRecords.UpdateData();
			List<PhysicalInventoryItems> list = new List<PhysicalInventoryItems>();
			List<PhysicalInventoryItems> list2 = new List<PhysicalInventoryItems>();
			mobjModel = new PhysicalInventoryChecks();
			grdAllRecords.UpdateData();
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			PhysicalInventoryChecks physicalInventoryChecks = mobjModel;
			if (ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
			{
				DataRow dataRow = new DALReports().ReturnDataRow("select distinct shop_id from tblsecurityuser where shop_id <> 0");
				if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow[0], ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, TextCompare: false))
				{
					ModUtlVariables.gObjUserInfo.ShopInfo.ShopID = Conversions.ToInteger(dataRow[0]);
				}
			}
			physicalInventoryChecks.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			physicalInventoryChecks.UserID = ModUtlVariables.gObjUserInfo.UserID;
			if (!(dtPhysicalAuditDate.Value.ToString().Contains("11:59:59 PM") | dtPhysicalAuditDate.Value.ToString().Contains("23:59:59")))
			{
				physicalInventoryChecks.CheckDate = Conversions.ToDate(Strings.Format(dtPhysicalAuditDate.Value, "dd/MMM/yyyy") + " 11:59:59 PM");
			}
			else
			{
				physicalInventoryChecks.CheckDate = dtPhysicalAuditDate.Value;
			}
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				physicalInventoryChecks.ExchanageRate = ModUtlVariables.ExchangeRate;
			}
			physicalInventoryChecks.DetailTable = ((DataTable)grdAllRecords.DataSource).Copy();
			physicalInventoryChecks.PhysicalInvItemsList = list;
			physicalInventoryChecks.ImplementPhysicalAudit = blnImplementPhysicalAudit;
			physicalInventoryChecks.SessionPath = Application.StartupPath + "\\PhysicalSession";
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false) && dtRFIDs.Rows.Count > 0)
			{
				DataRow[] array = dtRFIDs.Select("Status='New' OR Status='Update'");
				if (array.Length > 0)
				{
					physicalInventoryChecks.dtScannedRFIDs = array.CopyToDataTable();
				}
			}
			physicalInventoryChecks.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			physicalInventoryChecks.ActivityLog.ScreenTitle = "Physical Audit";
			physicalInventoryChecks.ActivityLog.LogGroup = "Shop Activities";
			physicalInventoryChecks.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			physicalInventoryChecks = null;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(0).Cells[19].Text, "0", TextCompare: false) != 0)
			{
				string strSql = " select Product_item_id, System_Quantity from tblPhysicalInventoryItems  where pcheck_id = " + Conversions.ToString(mPKID) + " and shop_id = " + Conversions.ToString(mobjModel.ShopID);
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(strSql);
				if (dataTable2.Rows.Count > 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("Item_ID", dataTable2.Columns[0], isPrimaryKey: true);
					dataTable2.Constraints.Add(constraint);
					foreach (DataRow row in dataTable.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[20], "0", TextCompare: false))
						{
							DataRow dataRow3 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row[17]));
							if (dataRow3 != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.FormatNumber(RuntimeHelpers.GetObjectValue(dataRow3["System_Quantity"]), -1, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.False), Strings.FormatNumber(RuntimeHelpers.GetObjectValue(row[7]), -1, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.False), TextCompare: false) != 0)
							{
								row[21] = "Update";
							}
						}
					}
				}
			}
			dataTable.AcceptChanges();
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2[21], "Add", TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2[21], "Update", TextCompare: false))))
				{
					PhysicalInventoryItems physicalInventoryItems = new PhysicalInventoryItems();
					physicalInventoryItems.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					physicalInventoryItems.ProductItemID = Conversions.ToInteger(row2[17]);
					physicalInventoryItems.SystemQuantity = Conversions.ToDouble(row2[7]);
					physicalInventoryItems.PhysicalQuantity = Conversions.ToDouble(row2[10]);
					physicalInventoryItems.Amount = Conversion.Val(row2[15].ToString());
					physicalInventoryItems.ChargedTo = row2[13].ToString();
					physicalInventoryItems.Comments = row2[16].ToString();
					physicalInventoryItems.PCheckID = Conversions.ToInteger(row2[19]);
					physicalInventoryItems.PCheckItemsID = Conversions.ToLong(row2[20]);
					list.Add(physicalInventoryItems);
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row2[20], "0", TextCompare: false))
					{
						physicalInventoryItems.Flag = "Update";
					}
					else
					{
						physicalInventoryItems.Flag = "Add";
					}
				}
			}
			if (strDeletedIDs == null)
			{
				mobjModel.PhyCheckIdsList = "";
			}
			else
			{
				mobjModel.PhyCheckIdsList = strDeletedIDs;
			}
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			switch (Condition)
			{
			case null:
			case "":
			{
				dtPhysicalAuditDate.Value = PhysicalAuditDAL.GetPhysicalAuditDate(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				DataTable dataTable2 = new DataTable();
				dataTable2 = new PhysicalAuditDAL().GetExistingPhysicalInventory(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtPhysicalAuditDate.Value);
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop && dataTable2.Rows.Count > 0) ? true : false)
				{
					dtRFIDs = PhysicalAuditDAL.GetRFIDs(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(dataTable2.Rows[0][19]));
				}
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("All Records");
				Gridcndtn = "All Records";
				if (dataTable2.Rows.Count == 0)
				{
					ReSetControls();
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					mPKID = 0;
					UiCtrlSessions1.PhysicalInvChecks = null;
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					UiCtrlSessions1.PhysicalInvChecks = new PhysicalInventoryChecks();
					UiCtrlSessions1.PhysicalInvChecks.PCheckID = Conversions.ToInteger(dataTable2.Rows[0][19]);
					mPKID = Conversions.ToInteger(dataTable2.Rows[0][19]);
					UiCtrlSessions1.PhysicalInvChecks.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					UiCtrlSessions1.PhysicalInvChecks.CheckDate = dtPhysicalAuditDate.Value;
				}
				if (dataTable2.Rows.Count > 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					btnRefreshSysQty_Click(null, null);
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					chkProductDetail_CheckedChanged(chkProductDetail, null);
				}
				break;
			}
			case "Day Summary Report":
			{
				DataTable dataTable = new DataTable();
				dataTable = new DaySummaryReportDAL().DisplaySearch(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtFromDate.Value, dtToDate.Value);
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[NetSales] <> 0");
				grdDaySummaryReport.DataSource = filterDataFromDataTable.ToTable();
				grdDaySummaryReport.RetrieveStructure();
				ApplyGridSettings(Condition);
				Gridcndtn = Condition;
				break;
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoValidRecInGridValidation"));
				blnImplementPhysicalAudit = false;
				return false;
			}
			FillModel();
			if (!new PhysicalAuditDAL().IsValidateForSave(mobjModel))
			{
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
			dblSessionQty = 0.0;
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
		try
		{
			DialogResult dialogResult;
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ((mPKID <= 0) ? ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1) : ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1));
				}
				if (dialogResult == DialogResult.Yes)
				{
					Cursor = Cursors.WaitCursor;
					if (blnImplementPhysicalAudit)
					{
						if (new PhysicalAuditDAL().IsValidForImplementation(ref mobjModel))
						{
							try
							{
								objdall.SendSMS("SMS-PA-001", Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("?ShopName?=" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName, ";?SystemQty?="), grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[7], AggregateFunction.Sum)), ";?PhysicalQty?="), grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[10], AggregateFunction.Sum)), ";?QtyDifference?="), grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[11], AggregateFunction.Sum)), ";?Amount?="), grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[15], AggregateFunction.Sum)), "")));
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ProjectData.ClearProjectError();
							}
							PhysicalAuditDAL physicalAuditDAL = new PhysicalAuditDAL();
							ref PhysicalInventoryChecks objPhysicalInventoryChecks = ref mobjModel;
							bool fromAudit = true;
							DataTable dataTable = physicalAuditDAL.IsValidateForOpenStrsAtReceiveShop(ref objPhysicalInventoryChecks, ref fromAudit);
							if (dataTable.Rows.Count <= 0)
							{
								goto IL_0276;
							}
							frmPendingSTRs frmPendingSTRs2 = new frmPendingSTRs();
							frmPendingSTRs2.STRsCollection = dataTable;
							ModUtlGlobalFunctions.ApplyStyleSheet(frmPendingSTRs2, frmPendingSTRs2.Name);
							frmPendingSTRs2.ShowDialog();
							blnImplementPhysicalAudit = false;
							bool result = false;
							bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("Res_Audit_ReceiveShop").ToString(), out result);
							if (!result)
							{
								dialogResult = DialogResult.Yes;
								dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgIsAuditProceed"), MessageBoxDefaultButton.Button1);
								if (dialogResult == DialogResult.Yes)
								{
									goto IL_0276;
								}
							}
						}
						else
						{
							frmPendingSTRs frmPendingSTRs3 = new frmPendingSTRs();
							frmPendingSTRs3.STRsCollection = mobjModel.STRsCollection;
							ModUtlGlobalFunctions.ApplyStyleSheet(frmPendingSTRs3, frmPendingSTRs3.Name);
							frmPendingSTRs3.ShowDialog();
							blnImplementPhysicalAudit = false;
						}
					}
					else if (new PhysicalAuditDAL().Add(mobjModel))
					{
						dtRFIDs = new DataTable();
						GetAllRecords();
						ReSetControls();
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					}
				}
			}
			goto end_IL_0002;
			IL_0276:
			if (new PhysicalAuditDAL().IsAllItemsAddedInPhysicalAudit(mobjModel))
			{
				goto IL_02b4;
			}
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgIsAllItemsInAudit"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				goto IL_02b4;
			}
			goto end_IL_0002;
			IL_02b4:
			if (new PhysicalAuditDAL().Add(mobjModel, ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop))
			{
				dtRFIDs = new DataTable();
				GetAllRecords();
				ReSetControls();
			}
			end_IL_0002:;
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
		finally
		{
			Cursor = Cursors.Arrow;
		}
		bool result2 = default(bool);
		return result2;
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
			btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCriteriaLoader.ImageKey = "OpenPopUP";
			btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecute.ImageKey = "Eexecute";
			btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCancelSearch.ImageKey = "Exit";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			chkShowDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isShowSystemInv")))
				{
					btnInvDifference.Enabled = true;
					btnCopyQuantity.Enabled = true;
				}
				else
				{
					btnInvDifference.Enabled = false;
					btnCopyQuantity.Enabled = false;
				}
			}
			else
			{
				btnInvDifference.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			}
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
		Save();
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmPhysicalAudit_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmPhysicalAudit_LocationChanged(object sender, EventArgs e)
	{
	}

	private void frmPhysicalAudit_Resize(object sender, EventArgs e)
	{
	}

	private void frmPhysicalAudit_Load(object sender, EventArgs e)
	{
		try
		{
			btnFirstLoad.BackColor = Color.Red;
			btnFirstLoad.Visible = false;
			SetButtonImages();
			Visible = true;
			Application.DoEvents();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(global::Utility.Utility.EnumProjectForms.frmPhysicalAudit.ToString());
			FillCombos();
			ApplyGridSettings("Line Items");
			Gridcndtn = "Line Items";
			UiCtrlProductCode1.RFIDScanned = false;
			string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				isRFIDShop = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
			}
			string strSql2 = "Select isnull(ByPassRFIDRestriction,0) ByPassRFIDRestriction from tblsecurityuser where User_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "";
			DataRow dataRow2 = new DALReports().ReturnDataRow(strSql2);
			if (dataRow2 != null)
			{
				BypassRFIDRestriction = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow2["ByPassRFIDRestriction"]));
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false)
			{
				btnLoadRFID.Visible = true;
			}
			else
			{
				btnLoadRFID.Visible = false;
			}
			GetAllRecords();
			SetConfigurationBaseSetting();
			chkProductDetail_CheckedChanged(chkProductDetail, null);
			btnResetPhysicalQty.BackColor = Color.Red;
			btnHighlightProduct.BackColor = Color.BlueViolet;
			UiCtrlProductCode1.txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				if (mPKID == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				if (mPKID == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			lblCurrentDateValue.Text = Strings.Format(CBOCollectionDAL.GetServerDateTime().Date, Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat));
			dtFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			ModUtlVariables.gstrSelectedAttribute = "";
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
		try
		{
			ModUtlVariables.gstrSelectedAttribute = "";
			if (chkProductGroup.Checked)
			{
				chkProductGroup.Checked = false;
			}
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				GetAllRecords();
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				if ((TabPhysicalAudit.SelectedIndex == 1) | (TabPhysicalAudit.SelectedIndex == 2))
				{
					TabPhysicalAudit.SelectedIndex = 0;
				}
				else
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
		finally
		{
			mobjModel = null;
		}
	}

	private void frmPhysicalAudit_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					grdAllRecords.UpdateData();
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					grdAllRecords.UpdateData();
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
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.X))
				{
					if (btnExit.Enabled)
					{
						Close();
					}
				}
				else if (e.KeyCode == Keys.F9)
				{
					grdAllRecords.Focus();
					grdAllRecords.Col = 10;
					grdAllRecords.MoveLast();
				}
				else if (e.KeyCode == Keys.F1)
				{
					UiCtrlProductCode1.Focus();
					UiCtrlProductCode1.txtProductCode.SelectAll();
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Physical Audit");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnFillAllProducts_Click(object sender, EventArgs e)
	{
		try
		{
			string text = string.Empty;
			GridEXRow[] rows = grdLineItems.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (gridEXRow.IsChecked)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(text.Length == 0, RuntimeHelpers.GetObjectValue(gridEXRow.Cells[1].Value), Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(",", gridEXRow.Cells[1].Value))));
				}
			}
			if (text.Trim().Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssPrdGrdPopulate"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			grdAllRecords.ClearStructure();
			DataTable dataTable = new DataTable();
			dataTable = new PhysicalAuditDAL().GetAllProducts(text, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			string text2 = string.Empty;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false)
			{
				DataRow[] array = dataTable.Select("RFIDProduct=True");
				if (array.Length > 0)
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow in array2)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) == 0)
						{
							text2 = Conversions.ToString(dataRow[1]);
						}
						else if (!text2.Contains(Conversions.ToString(dataRow[1])))
						{
							text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + "\r\n", dataRow[1]));
						}
						dataRow.Delete();
					}
					dataTable.AcceptChanges();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowedOtherways") + "\r\n" + text2);
				}
				dataTable.AcceptChanges();
				dtRFIDs = new DataTable();
			}
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoPrdFoundatSelectedShop"));
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			else
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("All Records");
				Gridcndtn = "All Records";
				btnRefreshSysQty_Click(null, null);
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
			Cursor = Cursors.Arrow;
		}
	}

	private void btnImplementAudit_Click(object sender, EventArgs e)
	{
		try
		{
			blnImplementPhysicalAudit = true;
			if (mobjControlList["AuditWithDifference"] == null)
			{
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				DataRow[] array = dataTable.Select("[Qty Difference] <> 0 ");
				if (array.Length > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("AllowAuditwithDifference"));
					return;
				}
			}
			DateTime auditDate = ((dtPhysicalAuditDate.Value.ToString().Contains("11:59:59 PM") | dtPhysicalAuditDate.Value.ToString().Contains("23:59:59")) ? dtPhysicalAuditDate.Value : Conversions.ToDate(Strings.Format(dtPhysicalAuditDate.Value, "dd/MMM/yyyy") + " 11:59:59 PM"));
			new OfflinePOSConfigDAL().CheckPendingSalesBeforeClosings("", auditDate);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			Save();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowValidationMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			blnImplementPhysicalAudit = false;
		}
	}

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if ((e.Column.Index == 8) | (e.Column.Index == 9))
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(8))))
				{
					grdAllRecords.SetValue(8, 0);
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(9))))
				{
					grdAllRecords.SetValue(9, 0);
				}
				DataRow[] array = dt_SP_Stock.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_item_id=", grdAllRecords.GetValue(17)), "")));
				DataRow[] array2 = array;
				foreach (DataRow dataRow in array2)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow["Pur_con_factor"], 0, TextCompare: false))
					{
						grdAllRecords.SetValue(8, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(8)) }, null, null, null)));
						int num = Conversions.ToInteger(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdAllRecords.GetValue(8), dataRow["Pur_con_factor"]) }, null, null, null));
						grdAllRecords.SetValue(10, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(9)) }, null, null, null), num));
					}
					else
					{
						grdAllRecords.SetValue(10, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(8)) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(9)) }, null, null, null)));
						grdAllRecords.SetValue(9, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10)));
						grdAllRecords.SetValue(8, 0);
					}
				}
			}
			double value = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(7)))) ? (Conversions.ToDouble(grdAllRecords.GetValue(10)) - Conversions.ToDouble(grdAllRecords.GetValue(7))) : Conversions.ToDouble(grdAllRecords.GetValue(10)));
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10))))
			{
				grdAllRecords.SetValue(11, Strings.Format(Math.Round(value, global::Utility.Utility.gintQtyRound), "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			}
			else
			{
				grdAllRecords.SetValue(11, Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			}
			double value2 = Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(11))) * Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14)));
			grdAllRecords.SetValue(15, Strings.Format(Math.Round(value2, global::Utility.Utility.gintAmountRound), "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdAllRecords.GetValue(20), "0", TextCompare: false))
			{
				grdAllRecords.SetValue(21, "Update");
			}
			else
			{
				grdAllRecords.SetValue(21, "Add");
			}
			if (e.Column.Index == 10)
			{
				DataRow[] array3 = dt_SP_Stock.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_item_id=", grdAllRecords.GetValue(17)), "")));
				DataRow[] array4 = array3;
				foreach (DataRow dataRow2 in array4)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow2["Pur_con_factor"], 0, TextCompare: false))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(grdAllRecords.GetValue(10), dataRow2["Pur_con_factor"], TextCompare: false))
						{
							grdAllRecords.SetValue(8, RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdAllRecords.GetValue(10), dataRow2["Pur_con_factor"]) }, null, null, null)));
							grdAllRecords.SetValue(9, Microsoft.VisualBasic.CompilerServices.Operators.ModObject(grdAllRecords.GetValue(10), dataRow2["Pur_con_factor"]));
						}
						else
						{
							grdAllRecords.SetValue(9, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10)));
							grdAllRecords.SetValue(8, 0);
						}
					}
					else
					{
						grdAllRecords.SetValue(9, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10)));
						grdAllRecords.SetValue(8, 0);
					}
				}
			}
			grdAllRecords.Refresh();
			grdAllRecords.UpdateData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dtPhysicalAuditDate_Validating(object sender, CancelEventArgs e)
	{
	}

	private void btnInvDifference_Click(object sender, EventArgs e)
	{
		string text = "";
		GridEXRow[] rows = grdLineItems.GetRows();
		foreach (GridEXRow gridEXRow in rows)
		{
			if (gridEXRow.IsChecked)
			{
				text = ((text.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", gridEXRow.Cells[1].Value))) : Conversions.ToString(gridEXRow.Cells[1].Value));
			}
		}
		if (grdAllRecords.RowCount == 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoValidRecInGridValidation"));
			return;
		}
		blnInvDiffClicked = true;
		TabPhysicalAudit.SelectedIndex = 1;
		Cursor = Cursors.WaitCursor;
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			DataSet dataSet = new DataSet();
			dataSet = new PhysicalAuditDAL().DisplayPhysicalInvDifference(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, text, dataTable);
			grdInvDifference.DataSource = dataSet.Tables["Inv_Difference"];
			grdInvDifference.RetrieveStructure();
			lstViewNotInShops.Items.Clear();
			foreach (DataRow row in dataSet.Tables["Not_In_Shop"].Rows)
			{
				lstViewNotInShops.Items.Add(Conversions.ToString(row["Product_Item_Id"]), Conversions.ToString(row["Product Code"]), "");
			}
			lblTotalNotInShop.Text = "Products: " + Conversions.ToString(lstViewNotInShops.Items.Count);
			lstViewNotInPhy.Items.Clear();
			foreach (DataRow row2 in dataSet.Tables["Not_In_PhyAudit"].Rows)
			{
				ListViewItem value = new ListViewItem(new string[1] { Conversions.ToString(row2["Product Code"]) });
				lstViewNotInPhy.Items.Add(value);
			}
			lblTotalNotInPhysical.Text = "Products: " + Conversions.ToString(lstViewNotInPhy.Items.Count);
			ApplyGridSettings("Inventory Difference");
			Gridcndtn = "Inventory Difference";
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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
			Cursor = Cursors.Arrow;
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		frmPhysicalAuditSearch frmPhysicalAuditSearch2 = new frmPhysicalAuditSearch();
		foreach (Form openForm in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				frmPhysicalAuditSearch2.TopLevel = false;
				frmPhysicalAuditSearch2.MdiParent = MdiParent;
				Application.DoEvents();
				ModUtlGlobalFunctions.ApplyStyleSheet(frmPhysicalAuditSearch2, frmPhysicalAuditSearch2.Name);
				frmPhysicalAuditSearch2.FormBorderStyle = FormBorderStyle.Sizable;
				frmPhysicalAuditSearch2.WindowState = FormWindowState.Maximized;
				frmPhysicalAuditSearch2.Show();
				break;
			}
		}
	}

	private void btnCancelReIndex_Click(object sender, EventArgs e)
	{
		txtPassword.Text = "";
		grpBoxReIndex.Visible = false;
		AcceptButton = null;
		CancelButton = null;
	}

	private void btnShopReindex_Click(object sender, EventArgs e)
	{
		grpBoxReIndex.Visible = true;
		txtPassword.Focus();
		AcceptButton = btnReIndex;
		CancelButton = btnCancelReIndex;
	}

	private void btnReIndex_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPassword.Text, "pizzatime48", TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidPasswordTryAgain"));
				return;
			}
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPhAuditReindex"));
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			bool flag = new PhysicalAuditDAL().ReIndexShop(dataTable, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopInvUpdatedConfirm"));
			grpBoxReIndex.Visible = false;
			txtPassword.Text = string.Empty;
			AcceptButton = null;
			CancelButton = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType != RowType.Record)
			{
				return;
			}
			if (blnResetPhysicalQty)
			{
				GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle();
				gridEXFormatStyle.BackColor = Color.Pink;
				DataTable dataTable = (DataTable)grdDaySummaryReport.DataSource;
				if (dataTable.Constraints.Count == 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("PKItemID", dataTable.Columns[0], isPrimaryKey: true);
					dataTable.Constraints.Add(constraint);
				}
				DataRow dataRow = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value));
				if (dataRow != null)
				{
					e.Row.Cells[10].FormatStyle = gridEXFormatStyle;
				}
			}
			if (blnHighlightCell)
			{
				GridEXFormatStyle gridEXFormatStyle2 = new GridEXFormatStyle();
				gridEXFormatStyle2.BackColor = Color.MediumPurple;
				DataTable dataTable2 = (DataTable)grdDaySummaryReport.DataSource;
				if (dataTable2.Constraints.Count == 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("PKItemID", dataTable2.Columns[0], isPrimaryKey: true);
					dataTable2.Constraints.Add(constraint2);
				}
				DataRow dataRow2 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(e.Row.Cells[17].Value));
				if (dataRow2 != null)
				{
					e.Row.RowStyle = gridEXFormatStyle2;
					e.Row.BeginEdit();
					e.Row.Cells[10].Value = 0;
					e.Row.Cells[11].Value = Conversion.Val(RuntimeHelpers.GetObjectValue(e.Row.Cells[10].Value)) - Conversion.Val(RuntimeHelpers.GetObjectValue(e.Row.Cells[7].Value));
					e.Row.EndEdit();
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

	private void btnNewSession_Click(object sender, EventArgs e)
	{
		frmPhysicalAuditSession frmPhysicalAuditSession2 = new frmPhysicalAuditSession();
		foreach (Form openForm in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				frmPhysicalAuditSession2.MdiParent = openForm;
				Application.DoEvents();
				ModUtlGlobalFunctions.ApplyStyleSheet(frmPhysicalAuditSession2, Conversions.ToString(55));
				frmPhysicalAuditSession2.Show();
				break;
			}
		}
	}

	private void btnDaySummary_Click(object sender, EventArgs e)
	{
		try
		{
			TabPhysicalAudit.SelectedIndex = 2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCopyQuantity_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoValidRecInGridValidation"));
				return;
			}
			Cursor = Cursors.WaitCursor;
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			foreach (DataRow row in dataTable.Rows)
			{
				if (Conversion.Val(row[7].ToString()) != 0.0 && (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) != 0 || !isRFIDShop || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[23], true, TextCompare: false)) && 0 == 0)
				{
					row[10] = Conversion.Val(row[7].ToString());
					row[11] = Conversion.Val(row[10].ToString()) - Conversion.Val(row[7].ToString());
					double value = Conversion.Val(RuntimeHelpers.GetObjectValue(row[11])) * Conversion.Val(RuntimeHelpers.GetObjectValue(row[14]));
					row[15] = Strings.Format(Math.Round(value, global::Utility.Utility.gintAmountRound), "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[20], "0", TextCompare: false))
					{
						row[21] = "Update";
					}
					else
					{
						row[21] = "Add";
					}
				}
			}
			grdAllRecords.Refetch();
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
			Cursor = Cursors.Arrow;
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (Conversions.ToDouble(row2[17].ToString()) == (double)UiCtrlProductCode1.ProductItemID)
				{
					if (dblSessionQty != 0.0)
					{
						row2[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(row2[10])) + dblSessionQty;
					}
					else if (!UiCtrlProductCode1.UsingForSessions)
					{
						DataRow dataRow2 = row2;
						EnumGridPhyInvChecks columnIndex = EnumGridPhyInvChecks.PhysicalInventory;
						dataRow2[(int)columnIndex] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[(int)columnIndex], 1);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row2[20], "0", TextCompare: false))
					{
						row2[21] = "Update";
					}
					else
					{
						row2[21] = "Add";
					}
					row2[11] = Conversion.Val(RuntimeHelpers.GetObjectValue(row2[10])) - Conversion.Val(RuntimeHelpers.GetObjectValue(row2[7]));
					row2[15] = Conversion.Val(RuntimeHelpers.GetObjectValue(row2[14])) * Conversion.Val(RuntimeHelpers.GetObjectValue(row2[11]));
					int row = dataTable.Rows.IndexOf(row2);
					grdAllRecords.Row = row;
					chkProductDetail_CheckedChanged(chkProductDetail, null);
					dblSessionQty = 0.0;
					return;
				}
			}
			if (Information.IsNothing(dt_SP_Stock))
			{
				btnFirstLoad.Visible = true;
				ModUtlGlobalFunctions.ShowInformationMessage("Please click on 'Load Inventory' button to prepare inventory");
				return;
			}
			if (!Information.IsNothing(dt_SP_Stock))
			{
				DataRow[] array = dt_SP_Stock.Select("Product_item_id ='" + Conversions.ToString(UiCtrlProductCode1.ProductItemID) + "'");
				if (array.Length > 0)
				{
					if (chkAlertNewItem.Checked && ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgItemNotExistInGrid"), MessageBoxDefaultButton.Button2) != DialogResult.Yes)
					{
						return;
					}
					DataRow dataRow3 = dataTable.NewRow();
					dataRow3[0] = RuntimeHelpers.GetObjectValue(array[0]["Product_Item_ID"]);
					dataRow3[1] = RuntimeHelpers.GetObjectValue(array[0]["ProductCode"]);
					dataRow3[2] = RuntimeHelpers.GetObjectValue(array[0]["Item_Name"]);
					dataRow3[3] = RuntimeHelpers.GetObjectValue(array[0]["SizeName"]);
					dataRow3[4] = RuntimeHelpers.GetObjectValue(array[0]["ColorName"]);
					dataRow3[7] = RuntimeHelpers.GetObjectValue(array[0]["ClosingStock"]);
					if (dblSessionQty != 0.0)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[10])))
						{
							dataRow3[10] = dblSessionQty;
						}
						else
						{
							dataRow3[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow3[10])) + dblSessionQty;
						}
					}
					else if (!UiCtrlProductCode1.UsingForSessions)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[10])))
						{
							dataRow3[10] = 1;
						}
						else
						{
							dataRow3[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow3[10])) + 1.0;
						}
					}
					else
					{
						dataRow3[10] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataRow3[10]));
					}
					dataRow3[11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(1, array[0]["ClosingStock"]);
					dataRow3[13] = "PhyInv Wastage";
					dataRow3[14] = RuntimeHelpers.GetObjectValue(array[0]["Price"]);
					dataRow3[15] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array[0]["Price"], Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(1, array[0]["ClosingStock"]));
					dataRow3[16] = "";
					dataRow3[17] = RuntimeHelpers.GetObjectValue(array[0]["Product_Item_ID"]);
					dataRow3[18] = RuntimeHelpers.GetObjectValue(array[0]["Product_Number"]);
					dataRow3[19] = "0";
					dataRow3[20] = "0";
					dataRow3[21] = "Add";
					dataRow3[22] = "0";
					dataRow3[23] = 0;
					dblSessionQty = 0.0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(array[0]["Pur_con_factor"], 0, TextCompare: false))
					{
						dataRow3[5] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array[0]["ClosingStock"], array[0]["Pur_con_factor"]) }, null, null, null));
						dataRow3[6] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(array[0]["ClosingStock"], array[0]["Pur_con_factor"]);
						dataRow3[8] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow3[10], array[0]["Pur_con_factor"]) }, null, null, null));
						dataRow3[9] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(dataRow3[10], array[0]["Pur_con_factor"]);
					}
					else
					{
						dataRow3[5] = 0;
						dataRow3[6] = RuntimeHelpers.GetObjectValue(array[0]["ClosingStock"]);
						dataRow3[8] = 0;
						dataRow3[9] = RuntimeHelpers.GetObjectValue(dataRow3[10]);
					}
					dataRow3[12] = RuntimeHelpers.GetObjectValue(dataRow3[7]);
					dataTable.Rows.Add(dataRow3);
					Application.DoEvents();
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings("All Records");
					Gridcndtn = "All Records";
				}
			}
			chkProductDetail_CheckedChanged(chkProductDetail, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnAllLineItems_Click(object sender, EventArgs e)
	{
		GridEXRow[] rows = grdLineItems.GetRows();
		foreach (GridEXRow gridEXRow in rows)
		{
			gridEXRow.IsChecked = true;
		}
	}

	private void btnInvertLineItems_Click(object sender, EventArgs e)
	{
		GridEXRow[] rows = grdLineItems.GetRows();
		foreach (GridEXRow gridEXRow in rows)
		{
			gridEXRow.IsChecked = !gridEXRow.IsChecked;
		}
	}

	private void TabPhysicalAudit_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if ((TabPhysicalAudit.SelectedIndex == 1) & !blnInvDiffClicked)
		{
			e.Cancel = true;
		}
		if (TabPhysicalAudit.SelectedIndex == 0)
		{
			blnInvDiffClicked = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				if (mPKID == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				if (mPKID == 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
		}
		if (TabPhysicalAudit.SelectedIndex == 2)
		{
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSavePhysicalAudit"));
				e.Cancel = true;
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row--;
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.Columns[2].Visible = chkProductDetail.Checked;
			if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdAllRecords.RootTable.Columns[3].Visible = chkProductDetail.Checked;
				grdAllRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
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

	private void cboOptions_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if ((cboOptions.SelectedIndex > 0) & (grdAllRecords.RecordCount == 0))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoValidRecInGridValidation"));
				}
				else if (cboOptions.SelectedIndex != 0)
				{
					DataTable dataTable = new DataTable("SearchResults");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.DataSource.GetType().Name, "DataTable", TextCompare: false) == 0)
					{
						dataTable = ((DataTable)grdAllRecords.DataSource).Copy();
						dataTable.TableName = "SearchResults";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.DataSource.GetType().Name, "DataView", TextCompare: false) == 0)
					{
						dataTable = ((DataView)grdAllRecords.DataSource).Table.Copy();
						dataTable.TableName = "SearchResults";
					}
					DataView filterDataFromDataTable = default(DataView);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboOptions.Text, "Delete Empty Rows", TextCompare: false) == 0)
					{
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[System Qty] <> 0 or [Physical Qty] <> 0 ");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboOptions.Text, "Show Difference Only", TextCompare: false) == 0)
					{
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Qty Difference] <> 0");
					}
					grdAllRecords.DataSource = filterDataFromDataTable.ToTable();
					grdAllRecords.Refetch();
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings("All Records");
					Gridcndtn = "All Records";
					if (grdAllRecords.RecordCount > 0 && grdAllRecords.GetRow().RowType == RowType.TotalRow)
					{
						grdAllRecords.Row--;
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
	}

	private void UiCtrlSessions1_GetUpdatedData(uiCtrlSessions sender)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				if (chkProductGroup.Checked)
				{
					chkProductGroup.Checked = false;
				}
				if (strProdNotFound == null)
				{
					strProdNotFound = new StringBuilder();
				}
				DataTable dataTable = new DataTable();
				dataTable = sender.TblUpdates;
				if (dataTable == null)
				{
					return;
				}
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				dataTable2 = (DataTable)grdAllRecords.DataSource;
				dataTable2.AcceptChanges();
				PhysicalAuditDAL physicalAuditDAL = new PhysicalAuditDAL();
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPhysicalAudit", dataTable.Rows.Count, "Gathering Product Details..");
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sender.Action, "Sessions opened successfully", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(dataTable.Rows[num2]["Quantity"], 0, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowNegativePhysicalQuantityInAudit").ToUpper(), "FALSE", TextCompare: false) == 0)
					{
						dataTable.Rows[num2]["Quantity"] = 0;
					}
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
					frmProgressBar_Dynamic2.lblStatus.Text = "Processing  " + Conversions.ToString(frmProgressBar_Dynamic2.PB.Value) + " Records of " + Conversions.ToString(dataTable.Rows.Count);
					Application.DoEvents();
					dblSessionQty = Conversion.Val(dataTable.Rows[num2]["Quantity"].ToString() + "");
					UiCtrlProductCode1.UsingForSessions = true;
					if (!Information.IsNothing(dt_SP_Stock))
					{
						if ((!dataTable.Rows[num2][0].ToString().Contains("-") & !Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) && PhysicalAuditDAL.GetLineItemAttribute(dataTable.Rows[num2][0].ToString()))
						{
							dataTable.Rows[num2][0] = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataTable.Rows[num2][0], "-999-999");
						}
						DataRow[] array = dt_SP_Stock.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_item_id ='", dataTable.Rows[num2][3]), "'")));
						bool flag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(array[0]["Status"]));
						if (array.Length > 0)
						{
							if (flag)
							{
								DataRow[] array2 = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product_item_id]='", dataTable.Rows[num2][3]), "'")));
								if (array2.Length > 0)
								{
									DataRow[] array3 = array2;
									foreach (DataRow dataRow in array3)
									{
										if (sender.ResetPhysical)
										{
											dataRow[10] = 0;
										}
										else
										{
											dataRow[10] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[10])), dataTable.Rows[num2]["Quantity"]);
										}
										dataRow[11] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[10])) - Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[7]));
										dataRow[15] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[14])), dataRow[11]);
										if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow[20], "0", TextCompare: false))
										{
											dataRow[21] = "Update";
										}
										else
										{
											dataRow[21] = "Add";
										}
										if (Conversion.Val(array[0]["Pur_con_factor"].ToString()) > 0.0)
										{
											dataRow[5] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array[0]["ClosingStock"], Conversion.Val(array[0]["Pur_con_factor"].ToString())) }, null, null, null));
											dataRow[6] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(array[0]["ClosingStock"], Conversion.Val(array[0]["Pur_con_factor"].ToString()));
											dataRow[8] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow[10], Conversion.Val(array[0]["Pur_con_factor"].ToString())) }, null, null, null));
											dataRow[9] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(dataRow[10], Conversion.Val(array[0]["Pur_con_factor"].ToString()));
										}
										else
										{
											dataRow[5] = 0;
											dataRow[6] = RuntimeHelpers.GetObjectValue(array[0]["ClosingStock"]);
											dataRow[8] = 0;
											dataRow[9] = RuntimeHelpers.GetObjectValue(dataRow[10]);
										}
									}
									goto IL_0b36;
								}
								DataRow dataRow2 = dataTable2.NewRow();
								dataRow2[0] = RuntimeHelpers.GetObjectValue(array[0]["Product_Item_ID"]);
								dataRow2[1] = RuntimeHelpers.GetObjectValue(array[0]["ProductCode"]);
								dataRow2[2] = RuntimeHelpers.GetObjectValue(array[0]["Item_Name"]);
								dataRow2[3] = RuntimeHelpers.GetObjectValue(array[0]["SizeName"]);
								dataRow2[4] = RuntimeHelpers.GetObjectValue(array[0]["ColorName"]);
								dataRow2[7] = RuntimeHelpers.GetObjectValue(array[0]["ClosingStock"]);
								if (dblSessionQty != 0.0)
								{
									if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2[10])))
									{
										dataRow2[10] = dblSessionQty;
									}
									else
									{
										dataRow2[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow2[10])) + dblSessionQty;
									}
								}
								else if (!UiCtrlProductCode1.UsingForSessions)
								{
									if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2[10])))
									{
										dataRow2[10] = 1;
									}
									else
									{
										dataRow2[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow2[10])) + 1.0;
									}
								}
								else
								{
									dataRow2[10] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataRow2[10]));
								}
								if (Conversion.Val(array[0]["Pur_con_factor"].ToString()) > 0.0)
								{
									dataRow2[5] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array[0]["ClosingStock"], Conversion.Val(array[0]["Pur_con_factor"].ToString())) }, null, null, null));
									dataRow2[6] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(array[0]["ClosingStock"], Conversion.Val(array[0]["Pur_con_factor"].ToString()));
									dataRow2[8] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2[10], Conversion.Val(array[0]["Pur_con_factor"].ToString())) }, null, null, null));
									dataRow2[9] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(dataRow2[10], Conversion.Val(array[0]["Pur_con_factor"].ToString()));
								}
								else
								{
									dataRow2[5] = 0;
									dataRow2[6] = RuntimeHelpers.GetObjectValue(array[0]["ClosingStock"]);
									dataRow2[8] = 0;
									dataRow2[9] = RuntimeHelpers.GetObjectValue(dataRow2[10]);
								}
								dataRow2[11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num2]["Quantity"], array[0]["ClosingStock"]);
								dataRow2[13] = "PhyInv Wastage";
								dataRow2[14] = RuntimeHelpers.GetObjectValue(array[0]["Price"]);
								dataRow2[15] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array[0]["Price"], Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num2]["Quantity"], array[0]["ClosingStock"]));
								dataRow2[16] = "";
								dataRow2[17] = RuntimeHelpers.GetObjectValue(array[0]["Product_Item_ID"]);
								dataRow2[18] = RuntimeHelpers.GetObjectValue(array[0]["Product_Number"]);
								dataRow2[19] = "0";
								dataRow2[20] = "0";
								dataRow2[21] = "Add";
								dataRow2[22] = "0";
								dblSessionQty = 0.0;
								UiCtrlProductCode1.UsingForSessions = false;
								dataTable2.Rows.Add(dataRow2);
								Application.DoEvents();
							}
						}
						else
						{
							strProdNotFound.AppendLine(Conversions.ToString(dataTable.Rows[num2][0]));
						}
					}
					chkProductDetail_CheckedChanged(chkProductDetail, null);
					goto IL_0b36;
					IL_0b36:
					num2++;
				}
				dblSessionQty = 0.0;
				UiCtrlProductCode1.UsingForSessions = false;
				UiCtrlProductCode1.txtProductCode.Text = "";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sender.Action.Trim(), "", TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(sender.Action);
					sender.Action = "";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strProdNotFound.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\Session_FileException.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Session_FileException.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Session_FileException.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(strProdNotFound.ToString());
					streamWriter.AutoFlush = true;
					strProdNotFound = null;
					streamWriter.Close();
				}
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings("All Records");
				Gridcndtn = "All Records";
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw new Exception("File Name : frmPhysicalAudit.vb   Function Name : UiCtrlSessions1_GetUpdatedData  Exception : " + ex2.Message);
			}
			finally
			{
				frmProgressBar_Dynamic2?.Dispose();
			}
		}
	}

	private void chkShowDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (grdDaySummaryReport.RecordCount != 0)
		{
			grdDaySummaryReport.RootTable.Columns[3].Visible = chkShowDetail.Checked;
			if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdDaySummaryReport.RootTable.Columns[4].Visible = chkShowDetail.Checked;
				grdDaySummaryReport.RootTable.Columns[5].Visible = chkShowDetail.Checked;
			}
		}
	}

	private void optOnlyAmt_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount != 0 && grdDaySummaryReport.RecordCount != 0)
		{
			RadioButton radioButton = (RadioButton)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optOnlyAmt", TextCompare: false) == 0)
			{
				grdDaySummaryReport.RootTable.Columns[9].Visible = false;
				grdDaySummaryReport.RootTable.Columns[11].Visible = false;
				grdDaySummaryReport.RootTable.Columns[13].Visible = false;
				grdDaySummaryReport.RootTable.Columns[15].Visible = false;
				grdDaySummaryReport.RootTable.Columns[18].Visible = false;
				grdDaySummaryReport.RootTable.Columns[20].Visible = false;
				grdDaySummaryReport.RootTable.Columns[22].Visible = false;
				grdDaySummaryReport.RootTable.Columns[10].Visible = true;
				grdDaySummaryReport.RootTable.Columns[12].Visible = true;
				grdDaySummaryReport.RootTable.Columns[14].Visible = true;
				grdDaySummaryReport.RootTable.Columns[16].Visible = true;
				grdDaySummaryReport.RootTable.Columns[19].Visible = true;
				grdDaySummaryReport.RootTable.Columns[21].Visible = true;
				grdDaySummaryReport.RootTable.Columns[23].Visible = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optOnlyQty", TextCompare: false) == 0)
			{
				grdDaySummaryReport.RootTable.Columns[9].Visible = true;
				grdDaySummaryReport.RootTable.Columns[11].Visible = true;
				grdDaySummaryReport.RootTable.Columns[13].Visible = true;
				grdDaySummaryReport.RootTable.Columns[15].Visible = true;
				grdDaySummaryReport.RootTable.Columns[18].Visible = true;
				grdDaySummaryReport.RootTable.Columns[20].Visible = true;
				grdDaySummaryReport.RootTable.Columns[22].Visible = true;
				grdDaySummaryReport.RootTable.Columns[10].Visible = false;
				grdDaySummaryReport.RootTable.Columns[12].Visible = false;
				grdDaySummaryReport.RootTable.Columns[14].Visible = false;
				grdDaySummaryReport.RootTable.Columns[16].Visible = false;
				grdDaySummaryReport.RootTable.Columns[19].Visible = false;
				grdDaySummaryReport.RootTable.Columns[21].Visible = false;
				grdDaySummaryReport.RootTable.Columns[23].Visible = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(radioButton.Name, "optBoth", TextCompare: false) == 0)
			{
				grdDaySummaryReport.RootTable.Columns[9].Visible = true;
				grdDaySummaryReport.RootTable.Columns[11].Visible = true;
				grdDaySummaryReport.RootTable.Columns[13].Visible = true;
				grdDaySummaryReport.RootTable.Columns[15].Visible = true;
				grdDaySummaryReport.RootTable.Columns[18].Visible = true;
				grdDaySummaryReport.RootTable.Columns[20].Visible = true;
				grdDaySummaryReport.RootTable.Columns[22].Visible = true;
				grdDaySummaryReport.RootTable.Columns[10].Visible = true;
				grdDaySummaryReport.RootTable.Columns[12].Visible = true;
				grdDaySummaryReport.RootTable.Columns[14].Visible = true;
				grdDaySummaryReport.RootTable.Columns[16].Visible = true;
				grdDaySummaryReport.RootTable.Columns[19].Visible = true;
				grdDaySummaryReport.RootTable.Columns[21].Visible = true;
				grdDaySummaryReport.RootTable.Columns[23].Visible = true;
			}
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords("Day Summary Report");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHighlightProduct_Click(object sender, EventArgs e)
	{
		if (grdDaySummaryReport.RecordCount != 0)
		{
			blnHighlightCell = true;
			grdAllRecords.Refetch();
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRowsHighlighted"));
		}
	}

	private void btnResetPhysicalQty_Click(object sender, EventArgs e)
	{
		if (grdDaySummaryReport.RecordCount != 0)
		{
			blnResetPhysicalQty = true;
			grdAllRecords.Refetch();
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPhyQtySetZero"));
		}
	}

	private void grdAllRecords_RecordsDeleted(object sender, EventArgs e)
	{
	}

	private void grdAllRecords_DeletingRecords(object sender, CancelEventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRow().Cells[20].Value != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIDs.Trim(), "", TextCompare: false) == 0)
				{
					strDeletedIDs = Conversions.ToString(grdAllRecords.GetRow().Cells[20].Value);
				}
				else
				{
					strDeletedIDs = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strDeletedIDs, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", grdAllRecords.GetRow().Cells[20].Value)));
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

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index == 10 && Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			if (((e.Column.Index == 10) | (e.Column.Index == 8) | (e.Column.Index == 9)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(e.Value, 0, TextCompare: false))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowNegativePhysicalQuantityInAudit").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					return;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNegativeValueinPhy"));
				e.Value = 0;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) != 0 || !isRFIDShop || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(23), true, TextCompare: false) || 1 == 0)
			{
				return;
			}
			if (BypassRFIDRestriction)
			{
				if (dtRFIDs.Rows.Count <= 0)
				{
					return;
				}
				DataRow[] array = dtRFIDs.Select("ProductItemID=" + grdAllRecords.GetValue(17).ToString() + " And Status <> 'Delete'");
				if (array.Length > 0)
				{
					DataTable dataTable = ((DataTable)grdAllRecords.DataSource).Copy();
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(e.Value, array.Length, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNotAllowedQtyChangeRFID"));
						e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
					}
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNotAllowedQtyChangeIfNoRightsRFID"));
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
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

	private void btnCriteriaLoader_Click(object sender, EventArgs e)
	{
		try
		{
			TabPhysicalAudit.Enabled = false;
			Panel1.Enabled = false;
			UiCtrlReportCriteria1.ConfigureControl();
			grpSearchLoader.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				UiCtrlReportCriteria1.lstLineItems.ListItem.Focus();
				return;
			}
			object waitCursor = Cursors.WaitCursor;
			grdAllRecords.ClearStructure();
			DataTable dataTable = new DataTable();
			dataTable = new PhysicalAuditDAL().GetAllProductsFromSearchLoader(UiCtrlReportCriteria1.WhereString, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			string text = string.Empty;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && isRFIDShop) ? true : false)
			{
				DataRow[] array = dataTable.Select("RFIDProduct=True");
				if (array.Length > 0)
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow in array2)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
						{
							text = Conversions.ToString(dataRow[1]);
						}
						else if (!text.Contains(Conversions.ToString(dataRow[1])))
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "\r\n", dataRow[1]));
						}
						dataRow.Delete();
					}
					dataTable.AcceptChanges();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowedOtherways") + "\r\n" + text);
				}
				dataTable.AcceptChanges();
				dtRFIDs = new DataTable();
			}
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoPrdFoundatSelectedShop"));
				return;
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			btnRefreshSysQty_Click(null, null);
			ApplyGridSettings("All Records");
			Gridcndtn = "All Records";
			waitCursor = Cursors.Arrow;
			grpSearchLoader.Visible = false;
			TabPhysicalAudit.Enabled = true;
			Panel1.Enabled = true;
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
		}
	}

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
			TabPhysicalAudit.Enabled = true;
			Panel1.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCheckSum_Click(object sender, EventArgs e)
	{
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		dataTable.AcceptChanges();
		DataTable dataTable2 = dataTable.Copy();
		int num = 0;
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		Application.DoEvents();
		Application.DoEvents();
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Applying CheckSum");
		Application.DoEvents();
		Application.DoEvents();
		string text = "Duplicate Record Found at ";
		checked
		{
			int num2 = dataTable.Rows.Count - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				int num6 = 0;
				Application.DoEvents();
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value = num3;
				Application.DoEvents();
				frmProgressBar_Dynamic2.lblStatus.Text = "Processing  " + Conversions.ToString(frmProgressBar_Dynamic2.PB.Value) + " Records of " + Conversions.ToString(dataTable.Rows.Count);
				Application.DoEvents();
				DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_Item_ID =", dataTable.Rows[num3]["Product_Item_ID"])));
				int num7 = 0;
				if (array.Length != 0)
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow in array2)
					{
						if (num7 > 0)
						{
							if (text.Contains(Conversions.ToString(dataRow["Product_Item_ID"])))
							{
								break;
							}
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" ", dataRow["Product_Item_ID"]), " ")));
							num++;
						}
						num7++;
					}
				}
				num3++;
			}
			frmProgressBar_Dynamic2.Close();
			if (num == 0)
			{
				Interaction.MsgBox("No Duplicate Record Found", MsgBoxStyle.Information, "CheckSum Validation");
			}
			else
			{
				Interaction.MsgBox(text, MsgBoxStyle.Information, "CheckSum Validation");
			}
		}
	}

	private void btnFirstLoad_Click(object sender, EventArgs e)
	{
		checked
		{
			if (Information.IsNothing(dt_SP_Stock))
			{
				Cursor = Cursors.WaitCursor;
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPhysicalAudit", 4, "Loading system inventory");
				try
				{
					btnExit.Enabled = false;
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Thread.Sleep(1000);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("GetLiveInventory").ToString(), "True", TextCompare: false) == 0)
					{
						dt_SP_Stock = GetLiveInventory();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(dtPhysicalAuditDate.Value, "yyyy-MM-dd"), Strings.Format(DateTime.Now, "yyyy-MM-dd"), TextCompare: false) < 0)
						{
							DataTable liveInventory = GetLiveInventory(UpdateCurrentInv: true);
						}
					}
					else
					{
						dt_SP_Stock = new PhysicalAuditDAL().GetClosingStockByDate_SP_Stock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtPhysicalAuditDate.Value);
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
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
					btnExit.Enabled = true;
					Cursor = Cursors.Arrow;
				}
			}
			btnFirstLoad.Visible = false;
		}
	}

	private void chkProductGroup_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if ((chkProductGroup.Checked && grdAllRecords.RowCount > 0) ? true : false)
			{
				frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
				frmAttributeSelection2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
				frmAttributeSelection2.ShowDialog();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				if (grdAllRecords.RowCount > 0 && Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = "";
			}
			ApplyGridSettings(Gridcndtn);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkCurrSysInv_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkCurrSysInv.Checked)
			{
				grdAllRecords.RootTable.Columns[12].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[12].Visible = false;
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

	private DataTable GetLiveInventory(bool UpdateCurrentInv = false)
	{
		DataTable result;
		try
		{
			if (UpdateCurrentInv)
			{
				string commandText = "Exec usp_GetLiveInventory '" + Conversions.ToString(DateTime.Now) + "'," + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ;";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				result = null;
			}
			else
			{
				string commandText = "Exec usp_GetLiveInventory '" + Conversions.ToString(dtPhysicalAuditDate.Value) + "'," + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " ;";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				string strSql = "Select Pit.product_item_id, case when tbldeflineitems.isassortmentenabled=1 then P.Product_code +'-'+ S.field_code +'-'+ C.field_code else  P.Product_code end as ProductCode, Isnull(Sh.Quantity,0) as ClosingStock   , P.Item_Name, S.Field_Name SizeName, C.Field_Name ColorName, P.Product_Number, P.Pur_Con_Factor, Isnull(PriceInfo.product_price,0) as Price, P.Status From tblProductItem Pit inner join tblDefProducts P on P.Product_Id = Pit.Product_Id  Inner join tbldeflineitems on tbldeflineitems.line_item_id= P.line_item_id inner join tbldefcombinitions C on c.Combinition_id = Pit.Combinition_id inner join  tblDefSizes S on S.Size_id = Pit.Size_ID LEFT OUTER JOIN (Select tblDefProductPrice.product_item_id, tblDefProductPrice.product_price From tblDefProductPrice,  ( Select Max(start_date) start_date, Product_Item_ID From tblDefProductPrice  WHERE ( CONVERT (datetime, CONVERT(varchar, LEFT(start_date, 11), 102), 102) <=   '" + Strings.Format(dtPhysicalAuditDate.Value, "yyyy-MM-dd") + "')  Group By Product_Item_ID) Pricee Where Pricee.Product_Item_Id = tblDefProductPrice.Product_Item_ID And tblDefProductPrice.start_date = Pricee.start_date  ) PriceInfo on Priceinfo.product_item_id = Pit.product_item_id left outer join (Select Quantity, product_item_id from tblShopProductInventory where shop_id= " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ") Sh  on sh.product_item_id = Pit.product_item_id order by Pit.product_item_id option (FORCE ORDER)";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				result = dataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnRefreshSysQty_Click(object sender, EventArgs e)
	{
		int num = 0;
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPhysicalAudit", 4, "Loading system inventory");
				try
				{
					btnExit.Enabled = false;
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Thread.Sleep(1000);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("GetLiveInventory").ToString(), "True", TextCompare: false) == 0)
					{
						dt_SP_Stock = GetLiveInventory();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(dtPhysicalAuditDate.Value, "yyyy-MM-dd"), Strings.Format(DateTime.Now, "yyyy-MM-dd"), TextCompare: false) < 0)
						{
							DataTable liveInventory = GetLiveInventory(UpdateCurrentInv: true);
						}
					}
					else
					{
						dt_SP_Stock = new PhysicalAuditDAL().GetClosingStockByDate_SP_Stock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtPhysicalAuditDate.Value);
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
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
					btnExit.Enabled = true;
				}
				if (grdAllRecords.RowCount == 0)
				{
					return;
				}
				Cursor = Cursors.WaitCursor;
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				if (dt_SP_Stock.Constraints.Count == 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("PKItemID", dt_SP_Stock.Columns[0], isPrimaryKey: true);
					dt_SP_Stock.Constraints.Add(constraint);
				}
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow dataRow2 = dt_SP_Stock.Rows.Find(RuntimeHelpers.GetObjectValue(row["product_item_id"]));
					if (dataRow2 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row[7], dataRow2["ClosingStock"], TextCompare: false))
					{
						row[7] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingStock"]);
						if (Conversion.Val(dataRow2["Pur_con_Factor"].ToString()) > 0.0)
						{
							row[5] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2["ClosingStock"], Conversion.Val(dataRow2["Pur_con_factor"].ToString())) }, null, null, null));
							row[6] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(dataRow2["ClosingStock"], Conversion.Val(dataRow2["Pur_con_factor"].ToString()));
						}
						else
						{
							row[5] = 0;
							row[6] = RuntimeHelpers.GetObjectValue(dataRow2["ClosingStock"]);
						}
						row[11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row[10], row[7]);
						num++;
					}
				}
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.Refetch();
				ApplyGridSettings("All Records");
				Gridcndtn = "All Records";
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex4.Source, "System.Data", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUnexpectedError"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Arrow;
			}
		}
	}

	private void btnLoadRFID_Click(object sender, EventArgs e)
	{
		try
		{
			if (Information.IsNothing(dt_SP_Stock))
			{
				btnFirstLoad.Visible = true;
				ModUtlGlobalFunctions.ShowInformationMessage("Please click on 'Load Inventory' button to prepare inventory");
				return;
			}
			frmRFIDControl frmRFIDControl2 = new frmRFIDControl();
			frmRFIDControl2.FilterTags = " And isnull(ShopId,0) >= 0 ";
			ModUtlGlobalFunctions.ApplyStyleSheet(frmRFIDControl2, frmRFIDControl2.Name);
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			if (frmRFIDControl2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			dtRFIDs.PrimaryKey = new DataColumn[1] { dtRFIDs.Columns["RFID"] };
			if (dtRFIDs.Rows.Count == 0)
			{
				dtRFIDs = (DataTable)frmRFIDControl2.Tag;
				{
					foreach (DataRow row in dtRFIDs.Rows)
					{
						if (Information.IsNothing(dt_SP_Stock))
						{
							continue;
						}
						DataRow[] array = dt_SP_Stock.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_item_id ='", row["ProductItemID"]), "'")));
						if (array.Length <= 0)
						{
							continue;
						}
						DataRow[] array2 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_Item_ID=", row["ProductItemID"])));
						if (array2.Length == 0)
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2[0] = RuntimeHelpers.GetObjectValue(array[0]["Product_Item_ID"]);
							dataRow2[1] = RuntimeHelpers.GetObjectValue(array[0]["ProductCode"]);
							dataRow2[2] = RuntimeHelpers.GetObjectValue(array[0]["Item_Name"]);
							dataRow2[3] = RuntimeHelpers.GetObjectValue(array[0]["SizeName"]);
							dataRow2[4] = RuntimeHelpers.GetObjectValue(array[0]["ColorName"]);
							dataRow2[7] = RuntimeHelpers.GetObjectValue(array[0]["ClosingStock"]);
							if (dblSessionQty != 0.0)
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2[10])))
								{
									dataRow2[10] = dblSessionQty;
								}
								else
								{
									dataRow2[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow2[10])) + dblSessionQty;
								}
							}
							else if (!UiCtrlProductCode1.UsingForSessions)
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2[10])))
								{
									dataRow2[10] = 1;
								}
								else
								{
									dataRow2[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow2[10])) + 1.0;
								}
							}
							else
							{
								dataRow2[10] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataRow2[10]));
							}
							dataRow2[11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(1, array[0]["ClosingStock"]);
							dataRow2[13] = "PhyInv Wastage";
							dataRow2[14] = RuntimeHelpers.GetObjectValue(array[0]["Price"]);
							dataRow2[15] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array[0]["Price"], Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(1, array[0]["ClosingStock"]));
							dataRow2[16] = "";
							dataRow2[17] = RuntimeHelpers.GetObjectValue(array[0]["Product_Item_ID"]);
							dataRow2[18] = RuntimeHelpers.GetObjectValue(array[0]["Product_Number"]);
							dataRow2[19] = "0";
							dataRow2[20] = "0";
							dataRow2[21] = "Add";
							dataRow2[22] = "0";
							dataRow2[23] = 1;
							dblSessionQty = 0.0;
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(array[0]["Pur_con_factor"], 0, TextCompare: false))
							{
								dataRow2[5] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array[0]["ClosingStock"], array[0]["Pur_con_factor"]) }, null, null, null));
								dataRow2[6] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(array[0]["ClosingStock"], array[0]["Pur_con_factor"]);
								dataRow2[8] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2[10], array[0]["Pur_con_factor"]) }, null, null, null));
								dataRow2[9] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(dataRow2[10], array[0]["Pur_con_factor"]);
							}
							else
							{
								dataRow2[5] = 0;
								dataRow2[6] = RuntimeHelpers.GetObjectValue(array[0]["ClosingStock"]);
								dataRow2[8] = 0;
								dataRow2[9] = RuntimeHelpers.GetObjectValue(dataRow2[10]);
							}
							dataRow2[12] = RuntimeHelpers.GetObjectValue(dataRow2[7]);
							dataTable.Rows.Add(dataRow2);
							Application.DoEvents();
							grdAllRecords.RetrieveStructure();
							ApplyGridSettings("All Records");
							Gridcndtn = "All Records";
						}
						else
						{
							if (dblSessionQty != 0.0)
							{
								array2[0][10] = Conversion.Val(RuntimeHelpers.GetObjectValue(array2[0][10])) + dblSessionQty;
							}
							else if (!UiCtrlProductCode1.UsingForSessions)
							{
								DataRow[] array3 = array2;
								DataRow[] array4 = array3;
								int num = 0;
								DataRow obj = array4[num];
								EnumGridPhyInvChecks columnIndex = EnumGridPhyInvChecks.PhysicalInventory;
								obj[(int)columnIndex] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(array3[num][(int)columnIndex], 1);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(array2[0][20], "0", TextCompare: false))
							{
								array2[0][21] = "Update";
							}
							else
							{
								array2[0][21] = "Add";
							}
							array2[0][11] = Conversion.Val(RuntimeHelpers.GetObjectValue(array2[0][10])) - Conversion.Val(RuntimeHelpers.GetObjectValue(array2[0][7]));
							array2[0][15] = Conversion.Val(RuntimeHelpers.GetObjectValue(array2[0][14])) * Conversion.Val(RuntimeHelpers.GetObjectValue(array2[0][11]));
							dblSessionQty = 0.0;
						}
					}
					return;
				}
			}
			DataTable dataTable2 = (DataTable)frmRFIDControl2.Tag;
			foreach (DataRow row2 in dataTable2.Rows)
			{
				DataRow[] array5 = dtRFIDs.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("RFID='", row2["RFID"]), "' And ProductItemID="), row2["ProductItemID"])));
				if (array5.Length > 0)
				{
					continue;
				}
				DataRow[] array6 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_Item_ID=", row2["ProductItemID"])));
				if (array6.Length == 0)
				{
					if (!Information.IsNothing(dt_SP_Stock))
					{
						DataRow[] array7 = dt_SP_Stock.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_item_id ='", row2["ProductItemID"]), "'")));
						if (array7.Length > 0)
						{
							DataRow dataRow4 = dataTable.NewRow();
							dataRow4[0] = RuntimeHelpers.GetObjectValue(array7[0]["Product_Item_ID"]);
							dataRow4[1] = RuntimeHelpers.GetObjectValue(array7[0]["ProductCode"]);
							dataRow4[2] = RuntimeHelpers.GetObjectValue(array7[0]["Item_Name"]);
							dataRow4[3] = RuntimeHelpers.GetObjectValue(array7[0]["SizeName"]);
							dataRow4[4] = RuntimeHelpers.GetObjectValue(array7[0]["ColorName"]);
							dataRow4[7] = RuntimeHelpers.GetObjectValue(array7[0]["ClosingStock"]);
							if (dblSessionQty != 0.0)
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow4[10])))
								{
									dataRow4[10] = dblSessionQty;
								}
								else
								{
									dataRow4[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow4[10])) + dblSessionQty;
								}
							}
							else if (!UiCtrlProductCode1.UsingForSessions)
							{
								if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow4[10])))
								{
									dataRow4[10] = 1;
								}
								else
								{
									dataRow4[10] = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow4[10])) + 1.0;
								}
							}
							else
							{
								dataRow4[10] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataRow4[10]));
							}
							dataRow4[11] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(1, array7[0]["ClosingStock"]);
							dataRow4[13] = "PhyInv Wastage";
							dataRow4[14] = RuntimeHelpers.GetObjectValue(array7[0]["Price"]);
							dataRow4[15] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(array7[0]["Price"], Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(1, array7[0]["ClosingStock"]));
							dataRow4[16] = "";
							dataRow4[17] = RuntimeHelpers.GetObjectValue(array7[0]["Product_Item_ID"]);
							dataRow4[18] = RuntimeHelpers.GetObjectValue(array7[0]["Product_Number"]);
							dataRow4[19] = "0";
							dataRow4[20] = "0";
							dataRow4[21] = "Add";
							dataRow4[22] = "0";
							dataRow4[23] = 1;
							dblSessionQty = 0.0;
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(array7[0]["Pur_con_factor"], 0, TextCompare: false))
							{
								dataRow4[5] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(array7[0]["ClosingStock"], array7[0]["Pur_con_factor"]) }, null, null, null));
								dataRow4[6] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(array7[0]["ClosingStock"], array7[0]["Pur_con_factor"]);
								dataRow4[8] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Truncate", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow4[10], array7[0]["Pur_con_factor"]) }, null, null, null));
								dataRow4[9] = Microsoft.VisualBasic.CompilerServices.Operators.ModObject(dataRow4[10], array7[0]["Pur_con_factor"]);
							}
							else
							{
								dataRow4[5] = 0;
								dataRow4[6] = RuntimeHelpers.GetObjectValue(array7[0]["ClosingStock"]);
								dataRow4[8] = 0;
								dataRow4[9] = RuntimeHelpers.GetObjectValue(dataRow4[10]);
							}
							dataRow4[12] = RuntimeHelpers.GetObjectValue(dataRow4[7]);
							dataTable.Rows.Add(dataRow4);
							Application.DoEvents();
							grdAllRecords.RetrieveStructure();
							ApplyGridSettings("All Records");
							Gridcndtn = "All Records";
						}
					}
				}
				else
				{
					if (dblSessionQty != 0.0)
					{
						array6[0][10] = Conversion.Val(RuntimeHelpers.GetObjectValue(array6[0][10])) + dblSessionQty;
					}
					else if (!UiCtrlProductCode1.UsingForSessions)
					{
						DataRow[] array3 = array6;
						DataRow[] array8 = array3;
						int num = 0;
						DataRow obj2 = array8[num];
						EnumGridPhyInvChecks columnIndex = EnumGridPhyInvChecks.PhysicalInventory;
						obj2[(int)columnIndex] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(array3[num][(int)columnIndex], 1);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(array6[0][20], "0", TextCompare: false))
					{
						array6[0][21] = "Update";
					}
					else
					{
						array6[0][21] = "Add";
					}
					array6[0][11] = Conversion.Val(RuntimeHelpers.GetObjectValue(array6[0][10])) - Conversion.Val(RuntimeHelpers.GetObjectValue(array6[0][7]));
					array6[0][15] = Conversion.Val(RuntimeHelpers.GetObjectValue(array6[0][14])) * Conversion.Val(RuntimeHelpers.GetObjectValue(array6[0][11]));
					dblSessionQty = 0.0;
				}
				dtRFIDs.ImportRow(row2);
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

	private void btnStockAuditReversal_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmPhysicalAuditReversal);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnStockAuditReport_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmPhysicalAduitReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void ToolStripSplitButton1_ButtonClick(object sender, EventArgs e)
	{
	}
}
