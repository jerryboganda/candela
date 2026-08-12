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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShopStockAudit : Form, IGeneral, IReportsInterface
{
	private enum EnumGridAll
	{
		ShopID,
		Shop,
		AuditID,
		AuditDate,
		AuditNo,
		Qty,
		Value,
		Comments
	}

	private enum EnumDtlGrid
	{
		AuditDetailID,
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Color,
		ProductRate,
		SystemQty,
		Inv1,
		Inv2,
		Inv3,
		Inv4,
		TotalQty,
		Difference,
		Total,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("chkViewAll")]
	private CheckBox _chkViewAll;

	[AccessedThroughProperty("TabShopStockAduit")]
	private TabControl _TabShopStockAduit;

	[AccessedThroughProperty("TabPgShopStockAudit")]
	private TabPage _TabPgShopStockAudit;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lblAuditNo")]
	private Label _lblAuditNo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("dtpAuditDate")]
	private DateTimePicker _dtpAuditDate;

	[AccessedThroughProperty("lblAuditDate")]
	private Label _lblAuditDate;

	[AccessedThroughProperty("tabPgRecord")]
	private TabPage _tabPgRecord;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("UiCtrlGridBarRecord")]
	private uiCtrlGridBar _UiCtrlGridBarRecord;

	[AccessedThroughProperty("GroupBox15")]
	private GroupBox _GroupBox15;

	[AccessedThroughProperty("grpAllDates")]
	private GroupBox _grpAllDates;

	[AccessedThroughProperty("chkAllDates")]
	private CheckBox _chkAllDates;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpEnd")]
	private DateTimePicker _dtpEnd;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFirst")]
	private DateTimePicker _dtpFirst;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdDtlRecord")]
	private GridEX _grdDtlRecord;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("grpPrint")]
	private GroupBox _grpPrint;

	[AccessedThroughProperty("btnPrintAudit")]
	private Button _btnPrintAudit;

	[AccessedThroughProperty("chkProductPrice")]
	private CheckBox _chkProductPrice;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("chkKeepFocus")]
	private CheckBox _chkKeepFocus;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("grdAllRecord")]
	private GridEX _grdAllRecord;

	private NameValueCollection mobjControlList;

	private ShopStockAudit mobjModel;

	private SaleAndReturn mobjSaleModel;

	private string strDeletedIds;

	private int intPkId;

	private int intSaleID;

	private int Mode;

	private bool blnDistinctItem;

	internal virtual CheckBox chkViewAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkViewAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkViewAll_CheckedChanged;
			if (_chkViewAll != null)
			{
				_chkViewAll.CheckedChanged -= value2;
			}
			_chkViewAll = value;
			if (_chkViewAll != null)
			{
				_chkViewAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabControl TabShopStockAduit
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopStockAduit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopStockAduit = value;
		}
	}

	internal virtual TabPage TabPgShopStockAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopStockAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopStockAudit = value;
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

	internal virtual Label lblAuditNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAuditNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAuditNo = value;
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

	internal virtual DateTimePicker dtpAuditDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAuditDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAuditDate = value;
		}
	}

	internal virtual Label lblAuditDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAuditDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAuditDate = value;
		}
	}

	internal virtual TabPage tabPgRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgRecord = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBarRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBarRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBarRecord = value;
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

	internal virtual GroupBox grpAllDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAllDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAllDates = value;
		}
	}

	internal virtual CheckBox chkAllDates
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllDates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllDates_CheckedChanged;
			if (_chkAllDates != null)
			{
				_chkAllDates.CheckedChanged -= value2;
			}
			_chkAllDates = value;
			if (_chkAllDates != null)
			{
				_chkAllDates.CheckedChanged += value2;
			}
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

	internal virtual DateTimePicker dtpEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpFirst_LostFocus;
			if (_dtpEnd != null)
			{
				_dtpEnd.LostFocus -= value2;
			}
			_dtpEnd = value;
			if (_dtpEnd != null)
			{
				_dtpEnd.LostFocus += value2;
			}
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

	internal virtual DateTimePicker dtpFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpFirst_LostFocus;
			if (_dtpFirst != null)
			{
				_dtpFirst.LostFocus -= value2;
			}
			_dtpFirst = value;
			if (_dtpFirst != null)
			{
				_dtpFirst.LostFocus += value2;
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

	internal virtual GridEX grdDtlRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDtlRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdDtlRecord_ColumnButtonClick;
			ColumnActionEventHandler value3 = grdDtlRecord_CellUpdated;
			UpdatingCellEventHandler value4 = grdDtlRecord_UpdatingCell;
			if (_grdDtlRecord != null)
			{
				_grdDtlRecord.ColumnButtonClick -= value2;
				_grdDtlRecord.CellUpdated -= value3;
				_grdDtlRecord.UpdatingCell -= value4;
			}
			_grdDtlRecord = value;
			if (_grdDtlRecord != null)
			{
				_grdDtlRecord.ColumnButtonClick += value2;
				_grdDtlRecord.CellUpdated += value3;
				_grdDtlRecord.UpdatingCell += value4;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
		}
	}

	internal virtual GroupBox grpPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPrint = value;
		}
	}

	internal virtual Button btnPrintAudit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintAudit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintAudit_Click;
			if (_btnPrintAudit != null)
			{
				_btnPrintAudit.Click -= value2;
			}
			_btnPrintAudit = value;
			if (_btnPrintAudit != null)
			{
				_btnPrintAudit.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkProductPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductPrice = value;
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

	internal virtual GroupBox gboxProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _gboxProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gboxProduct = value;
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

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual CheckBox chkKeepFocus
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkKeepFocus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkKeepFocus_CheckedChanged;
			if (_chkKeepFocus != null)
			{
				_chkKeepFocus.CheckedChanged -= value2;
			}
			_chkKeepFocus = value;
			if (_chkKeepFocus != null)
			{
				_chkKeepFocus.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual GridEX grdAllRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdAllRecord_DoubleClick;
			KeyEventHandler value3 = grdAllRecord_KeyDown;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.DoubleClick -= value2;
				_grdAllRecord.KeyDown -= value3;
			}
			_grdAllRecord = value;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.DoubleClick += value2;
				_grdAllRecord.KeyDown += value3;
			}
		}
	}

	public frmShopStockAudit()
	{
		base.Activated += frmShopStockAudit_Activated;
		base.KeyDown += frmShopStockAudit_KeyDown;
		base.Load += frmShopStockAudit_Load;
		__ENCAddToList(this);
		blnDistinctItem = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmShopStockAudit));
		this.chkViewAll = new System.Windows.Forms.CheckBox();
		this.TabShopStockAduit = new System.Windows.Forms.TabControl();
		this.TabPgShopStockAudit = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.grdDtlRecord = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.btnPrintAudit = new System.Windows.Forms.Button();
		this.chkProductPrice = new System.Windows.Forms.CheckBox();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lblAuditNo = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.dtpAuditDate = new System.Windows.Forms.DateTimePicker();
		this.lblAuditDate = new System.Windows.Forms.Label();
		this.tabPgRecord = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.grdAllRecord = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBarRecord = new Candela.uiCtrlGridBar();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.grpAllDates = new System.Windows.Forms.GroupBox();
		this.chkAllDates = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpEnd = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFirst = new System.Windows.Forms.DateTimePicker();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabShopStockAduit.SuspendLayout();
		this.TabPgShopStockAudit.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecord).BeginInit();
		this.grpPrint.SuspendLayout();
		this.gboxProduct.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.tabPgRecord.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).BeginInit();
		this.GroupBox15.SuspendLayout();
		this.grpAllDates.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.chkViewAll.AutoSize = true;
		this.chkViewAll.Checked = true;
		this.chkViewAll.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkViewAll;
		System.Drawing.Point location = new System.Drawing.Point(937, 60);
		checkBox.Location = location;
		this.chkViewAll.Name = "chkViewAll";
		System.Windows.Forms.CheckBox checkBox2 = this.chkViewAll;
		System.Drawing.Size size = new System.Drawing.Size(63, 17);
		checkBox2.Size = size;
		this.chkViewAll.TabIndex = 2;
		this.chkViewAll.Text = "View All";
		this.chkViewAll.UseVisualStyleBackColor = true;
		this.TabShopStockAduit.Controls.Add(this.TabPgShopStockAudit);
		this.TabShopStockAduit.Controls.Add(this.tabPgRecord);
		System.Windows.Forms.TabControl tabShopStockAduit = this.TabShopStockAduit;
		location = new System.Drawing.Point(1, 0);
		tabShopStockAduit.Location = location;
		System.Windows.Forms.TabControl tabShopStockAduit2 = this.TabShopStockAduit;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabShopStockAduit2.Margin = margin;
		this.TabShopStockAduit.Name = "TabShopStockAduit";
		System.Windows.Forms.TabControl tabShopStockAduit3 = this.TabShopStockAduit;
		location = new System.Drawing.Point(0, 0);
		tabShopStockAduit3.Padding = location;
		this.TabShopStockAduit.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopStockAduit4 = this.TabShopStockAduit;
		size = new System.Drawing.Size(1028, 548);
		tabShopStockAduit4.Size = size;
		this.TabShopStockAduit.TabIndex = 2;
		this.TabPgShopStockAudit.Controls.Add(this.GroupBox2);
		this.TabPgShopStockAudit.Controls.Add(this.grpPrint);
		this.TabPgShopStockAudit.Controls.Add(this.gboxProduct);
		this.TabPgShopStockAudit.Controls.Add(this.GroupBox3);
		this.TabPgShopStockAudit.Controls.Add(this.GroupBox4);
		this.TabPgShopStockAudit.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgShopStockAudit = this.TabPgShopStockAudit;
		location = new System.Drawing.Point(4, 22);
		tabPgShopStockAudit.Location = location;
		System.Windows.Forms.TabPage tabPgShopStockAudit2 = this.TabPgShopStockAudit;
		margin = new System.Windows.Forms.Padding(0);
		tabPgShopStockAudit2.Margin = margin;
		this.TabPgShopStockAudit.Name = "TabPgShopStockAudit";
		System.Windows.Forms.TabPage tabPgShopStockAudit3 = this.TabPgShopStockAudit;
		size = new System.Drawing.Size(1020, 522);
		tabPgShopStockAudit3.Size = size;
		this.TabPgShopStockAudit.TabIndex = 0;
		this.TabPgShopStockAudit.Text = "Stock Audit";
		this.TabPgShopStockAudit.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grpSearchLoader);
		this.GroupBox2.Controls.Add(this.grdDtlRecord);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(12, 146);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 369);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 24;
		this.GroupBox2.TabStop = false;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.ctrlProductSelection);
		System.Windows.Forms.GroupBox groupBox3 = this.grpSearchLoader;
		location = new System.Drawing.Point(89, -5);
		groupBox3.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSearchLoader;
		size = new System.Drawing.Size(766, 367);
		groupBox4.Size = size;
		this.grpSearchLoader.TabIndex = 25;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button2 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExecute;
		location = new System.Drawing.Point(646, 15);
		button3.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button4 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.Dock = System.Windows.Forms.DockStyle.Fill;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(3, 16);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(760, 348);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.grdDtlRecord.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecord.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDtlRecord.GroupByBoxVisible = false;
		this.grdDtlRecord.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDtlRecord;
		location = new System.Drawing.Point(6, 44);
		gridEX.Location = location;
		this.grdDtlRecord.Name = "grdDtlRecord";
		this.grdDtlRecord.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDtlRecord;
		size = new System.Drawing.Size(983, 318);
		gridEX2.Size = size;
		this.grdDtlRecord.TabIndex = 4;
		this.grdDtlRecord.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecord.Tag = "NotSearchScreen";
		this.grdDtlRecord.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar obj3 = this.UiCtrlGridBar;
		location = new System.Drawing.Point(6, 13);
		obj3.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdDtlRecord;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj4 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(987, 25);
		obj4.Size = size;
		this.UiCtrlGridBar.TabIndex = 6;
		this.UiCtrlGridBar.TabStop = false;
		this.grpPrint.Controls.Add(this.btnPrintAudit);
		this.grpPrint.Controls.Add(this.chkProductPrice);
		this.grpPrint.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpPrint;
		location = new System.Drawing.Point(695, 66);
		groupBox5.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox6 = this.grpPrint;
		size = new System.Drawing.Size(313, 74);
		groupBox6.Size = size;
		this.grpPrint.TabIndex = 23;
		this.grpPrint.TabStop = false;
		System.Windows.Forms.Button button5 = this.btnPrintAudit;
		location = new System.Drawing.Point(247, 16);
		button5.Location = location;
		this.btnPrintAudit.Name = "btnPrintAudit";
		System.Windows.Forms.Button button6 = this.btnPrintAudit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnPrintAudit.TabIndex = 58;
		this.btnPrintAudit.Tag = "HideText";
		this.btnPrintAudit.Text = " ";
		this.btnPrintAudit.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductPrice;
		location = new System.Drawing.Point(10, 31);
		checkBox3.Location = location;
		this.chkProductPrice.Name = "chkProductPrice";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductPrice;
		size = new System.Drawing.Size(149, 19);
		checkBox4.Size = size;
		this.chkProductPrice.TabIndex = 0;
		this.chkProductPrice.Text = "Print Product Price";
		this.chkProductPrice.UseVisualStyleBackColor = true;
		this.chkProductPrice.Visible = false;
		this.gboxProduct.Controls.Add(this.btnCriteriaLoader);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.gboxProduct;
		location = new System.Drawing.Point(12, 88);
		groupBox7.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox8 = this.gboxProduct;
		size = new System.Drawing.Size(677, 52);
		groupBox8.Size = size;
		this.gboxProduct.TabIndex = 22;
		this.gboxProduct.TabStop = false;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button7 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(633, 12);
		button7.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button8 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(38, 34);
		button8.Size = size;
		this.btnCriteriaLoader.TabIndex = 19;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj5 = this.uiCtrlProductCode;
		location = new System.Drawing.Point(89, 19);
		obj5.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj6 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(208, 20);
		obj6.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.TabIndex = 0;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.chkKeepFocus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkKeepFocus;
		location = new System.Drawing.Point(450, 21);
		checkBox5.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox6 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox6.Size = size;
		this.chkKeepFocus.TabIndex = 2;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkHoldProduct;
		location = new System.Drawing.Point(317, 21);
		checkBox7.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox8 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox8.Size = size;
		this.chkHoldProduct.TabIndex = 1;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblProduct;
		location = new System.Drawing.Point(6, 22);
		label.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label2 = this.lblProduct;
		size = new System.Drawing.Size(77, 15);
		label2.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.GroupBox3.Controls.Add(this.chkProductDetail);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(854, 6);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(154, 54);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.CheckBox checkBox9 = this.chkProductDetail;
		location = new System.Drawing.Point(6, 22);
		checkBox9.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox10 = this.chkProductDetail;
		size = new System.Drawing.Size(142, 17);
		checkBox10.Size = size;
		this.chkProductDetail.TabIndex = 0;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.lblAuditNo);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(695, 6);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(153, 54);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Audit No.";
		System.Windows.Forms.Label label3 = this.lblAuditNo;
		location = new System.Drawing.Point(6, 22);
		label3.Location = location;
		this.lblAuditNo.Name = "lblAuditNo";
		System.Windows.Forms.Label label4 = this.lblAuditNo;
		size = new System.Drawing.Size(140, 17);
		label4.Size = size;
		this.lblAuditNo.TabIndex = 0;
		this.lblAuditNo.Text = "0";
		this.lblAuditNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.GroupBox1.Controls.Add(this.lblAddress);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.dtpAuditDate);
		this.GroupBox1.Controls.Add(this.lblAuditDate);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(12, 6);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(677, 75);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label5 = this.lblAddress;
		location = new System.Drawing.Point(358, 22);
		label5.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label6 = this.lblAddress;
		size = new System.Drawing.Size(61, 16);
		label6.Size = size;
		this.lblAddress.TabIndex = 8;
		this.lblAddress.Text = "Comments";
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(425, 19);
		textBox.Location = location;
		this.txtComments.MaxLength = 50;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(246, 44);
		textBox2.Size = size;
		this.txtComments.TabIndex = 9;
		this.dtpAuditDate.CustomFormat = "dd/MMM/yyyy hh:mm tt";
		this.dtpAuditDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpAuditDate;
		location = new System.Drawing.Point(89, 19);
		dateTimePicker.Location = location;
		this.dtpAuditDate.Name = "dtpAuditDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpAuditDate;
		size = new System.Drawing.Size(168, 20);
		dateTimePicker2.Size = size;
		this.dtpAuditDate.TabIndex = 5;
		System.Windows.Forms.Label label7 = this.lblAuditDate;
		location = new System.Drawing.Point(6, 22);
		label7.Location = location;
		this.lblAuditDate.Name = "lblAuditDate";
		System.Windows.Forms.Label label8 = this.lblAuditDate;
		size = new System.Drawing.Size(77, 15);
		label8.Size = size;
		this.lblAuditDate.TabIndex = 4;
		this.lblAuditDate.Text = "Audit Date";
		this.tabPgRecord.Controls.Add(this.GroupBox17);
		this.tabPgRecord.Controls.Add(this.GroupBox15);
		System.Windows.Forms.TabPage tabPage = this.tabPgRecord;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabPgRecord.Name = "tabPgRecord";
		System.Windows.Forms.TabPage tabPage2 = this.tabPgRecord;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabPgRecord;
		size = new System.Drawing.Size(1020, 522);
		tabPage3.Size = size;
		this.tabPgRecord.TabIndex = 1;
		this.tabPgRecord.Text = "Records";
		this.tabPgRecord.UseVisualStyleBackColor = true;
		this.GroupBox17.Controls.Add(this.grdAllRecord);
		this.GroupBox17.Controls.Add(this.UiCtrlGridBarRecord);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox17;
		location = new System.Drawing.Point(7, 95);
		groupBox15.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox17;
		size = new System.Drawing.Size(1006, 420);
		groupBox16.Size = size;
		this.GroupBox17.TabIndex = 7;
		this.GroupBox17.TabStop = false;
		this.grdAllRecord.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecord.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdAllRecord.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecord;
		location = new System.Drawing.Point(6, 54);
		gridEX3.Location = location;
		this.grdAllRecord.Name = "grdAllRecord";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecord;
		size = new System.Drawing.Size(994, 364);
		gridEX4.Size = size;
		this.grdAllRecord.TabIndex = 2;
		this.grdAllRecord.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBarRecord = this.UiCtrlGridBarRecord;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBarRecord.Location = location;
		this.UiCtrlGridBarRecord.MyGrid = null;
		this.UiCtrlGridBarRecord.Name = "UiCtrlGridBarRecord";
		Candela.uiCtrlGridBar uiCtrlGridBarRecord2 = this.UiCtrlGridBarRecord;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBarRecord2.Size = size;
		this.UiCtrlGridBarRecord.TabIndex = 0;
		this.GroupBox15.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox15.Controls.Add(this.chkViewAll);
		this.GroupBox15.Controls.Add(this.grpAllDates);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox15;
		location = new System.Drawing.Point(7, 7);
		groupBox17.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox15;
		size = new System.Drawing.Size(1006, 83);
		groupBox18.Size = size;
		this.GroupBox15.TabIndex = 6;
		this.GroupBox15.TabStop = false;
		this.grpAllDates.BackColor = System.Drawing.SystemColors.Control;
		this.grpAllDates.Controls.Add(this.chkAllDates);
		this.grpAllDates.Controls.Add(this.Label3);
		this.grpAllDates.Controls.Add(this.Label2);
		this.grpAllDates.Controls.Add(this.dtpEnd);
		this.grpAllDates.Controls.Add(this.Label1);
		this.grpAllDates.Controls.Add(this.dtpFirst);
		System.Windows.Forms.GroupBox groupBox19 = this.grpAllDates;
		location = new System.Drawing.Point(6, 11);
		groupBox19.Location = location;
		this.grpAllDates.Name = "grpAllDates";
		System.Windows.Forms.GroupBox groupBox20 = this.grpAllDates;
		size = new System.Drawing.Size(265, 66);
		groupBox20.Size = size;
		this.grpAllDates.TabIndex = 0;
		this.grpAllDates.TabStop = false;
		this.chkAllDates.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkAllDates;
		location = new System.Drawing.Point(12, -1);
		checkBox11.Location = location;
		this.chkAllDates.Name = "chkAllDates";
		System.Windows.Forms.CheckBox checkBox12 = this.chkAllDates;
		size = new System.Drawing.Size(63, 17);
		checkBox12.Size = size;
		this.chkAllDates.TabIndex = 0;
		this.chkAllDates.Text = "All Date";
		this.chkAllDates.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(124, 34);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label10.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "_";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(146, 18);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label12.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "End Date";
		this.dtpEnd.CustomFormat = "dd/MMM/yyyy";
		this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpEnd;
		location = new System.Drawing.Point(143, 36);
		dateTimePicker3.Location = location;
		this.dtpEnd.Name = "dtpEnd";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpEnd;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker4.Size = size;
		this.dtpEnd.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label1;
		location = new System.Drawing.Point(9, 18);
		label13.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label14 = this.Label1;
		size = new System.Drawing.Size(52, 13);
		label14.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "First Date";
		this.dtpFirst.CustomFormat = "dd/MMM/yyyy";
		this.dtpFirst.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFirst;
		location = new System.Drawing.Point(6, 36);
		dateTimePicker5.Location = location;
		this.dtpFirst.Name = "dtpFirst";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFirst;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker6.Size = size;
		this.dtpFirst.TabIndex = 2;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 550);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 3;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button23.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button27.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button28 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.TabShopStockAduit);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmShopStockAudit";
		this.Text = "Shop Stock Audit";
		this.TabShopStockAduit.ResumeLayout(false);
		this.TabPgShopStockAudit.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.grpSearchLoader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecord).EndInit();
		this.grpPrint.ResumeLayout(false);
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.tabPgRecord.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).EndInit();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.grpAllDates.ResumeLayout(false);
		this.grpAllDates.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecord", grdAllRecord);
			GridEXTable rootTable = grdAllRecord.RootTable;
			rootTable.Columns[0].Visible = false;
			rootTable.Columns[0].FormatString = "";
			rootTable.Columns[2].Visible = false;
			rootTable.Columns[2].FormatString = "";
			rootTable.Columns[1].Width = 160;
			rootTable.Columns[3].Width = 160;
			rootTable.Columns[3].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			rootTable.Columns[4].Width = 80;
			rootTable.Columns[4].FormatString = "";
			rootTable.Columns[5].Width = 80;
			rootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[6].Width = 100;
			rootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[7].Width = 200;
			rootTable.TotalRow = InheritableBoolean.True;
			rootTable.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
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
				grpPrint.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
				TabShopStockAduit.SelectedTab = TabPgShopStockAudit;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
				grpPrint.Enabled = true;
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBarRecord.btnPrint.Enabled = false;
				}
				else
				{
					UiCtrlGridBarRecord.btnPrint.Enabled = true;
				}
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBarRecord.btnExport.Enabled = false;
					UiCtrlGridBar.btnCSV.Enabled = false;
				}
				else
				{
					UiCtrlGridBarRecord.btnExport.Enabled = true;
					UiCtrlGridBar.btnCSV.Enabled = true;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBarRecord.btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBarRecord.btnPrint.Enabled = false;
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
				Mode = 1;
				if (TabShopStockAduit.SelectedIndex == 0)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new ShopStockAuditDAL().Deleted(mobjModel))
					{
						procMarkSales(mobjModel, global::Utility.Utility.EnumActions.Delete);
						int num = grdDtlRecord.Row;
						GetAllRecords();
						ShowDetail();
						if (num > grdDtlRecord.RowCount - 1)
						{
							num = grdDtlRecord.RowCount - 1;
						}
						if (num >= 0)
						{
							grdDtlRecord.Row = num;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				txtComments.Focus();
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			mobjModel = new ShopStockAudit();
			ShopStockAudit shopStockAudit = mobjModel;
			if (Mode == 0)
			{
				shopStockAudit.ShopStockAuditNo = checked((int)Math.Round(ShopStockAuditDAL.GetStockAuditNo()));
			}
			else
			{
				shopStockAudit.ShopStockAuditNo = Convert.ToInt32(lblAuditNo.Text);
				shopStockAudit.ShopStockAuditID = intPkId;
			}
			shopStockAudit.ShopStockAuditDate = Conversions.ToDate(Conversions.ToString(dtpAuditDate.Value.Date) + " " + Strings.Format(dtpAuditDate.Value, "hh:mm:ss tt"));
			shopStockAudit.Comments = txtComments.Text;
			shopStockAudit.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			shopStockAudit.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			if ((Mode == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIds, "", TextCompare: false) != 0))
			{
				shopStockAudit.DeletedIDs = strDeletedIds;
			}
			shopStockAudit.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			shopStockAudit.ActivityLog.ScreenTitle = Text;
			shopStockAudit.ActivityLog.LogGroup = "Shop Activities";
			shopStockAudit.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			DataTable dataTable = (DataTable)grdDtlRecord.DataSource;
			if (Mode == 0)
			{
				FillModelDetail(ref mobjModel, dataTable, "Add");
			}
			else
			{
				DataTable changes = dataTable.GetChanges(DataRowState.Modified);
				DataTable changes2 = dataTable.GetChanges(DataRowState.Added);
				if ((changes != null && changes.Rows.Count != 0) ? true : false)
				{
					FillModelDetail(ref mobjModel, changes, "Edit");
				}
				if ((changes2 != null && changes2.Rows.Count != 0) ? true : false)
				{
					FillModelDetail(ref mobjModel, changes2, "Add");
				}
			}
			shopStockAudit = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		string text = "";
		try
		{
			text = " Where (SSA.shop_id='" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "')";
			if (!chkViewAll.Checked && !chkAllDates.Checked)
			{
				text = text + " And SSA.shop_stock_audit_date >= '" + dtpFirst.Value.Date.ToString("yyyy-MM-dd") + " 12:00 AM' And SSA.shop_stock_audit_date <= '" + dtpEnd.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM'";
			}
			DataTable all = new ShopStockAuditDAL().GetAll(text);
			grdAllRecord.DataSource = all;
			grdAllRecord.RetrieveStructure();
			ApplyGridSettings();
			if (grdAllRecord.RowCount > 0)
			{
				grdAllRecord.MoveLast();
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
		bool result;
		try
		{
			if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
			{
				goto IL_0079;
			}
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				result = false;
			}
			else
			{
				if (grdDtlRecord.RecordCount != 0)
				{
					goto IL_0079;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				uiCtrlProductCode.txtProductCode.Focus();
				result = false;
			}
			goto end_IL_0002;
			IL_0079:
			FillModel();
			new ShopStockAuditDAL().AuditValidation(ref mobjModel);
			result = Condition switch
			{
				"BackEndInsertValidation" => new ShopStockAuditDAL().IsValidateForInsert(mobjModel), 
				"BackEndUpdateValidation" => new ShopStockAuditDAL().IsValidateForUpdate(mobjModel), 
				"BackEndDeleteValidation" => new ShopStockAuditDAL().IsValidateForDelete(mobjModel), 
				_ => true, 
			};
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			result = false;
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
		try
		{
			Mode = 0;
			intPkId = 0;
			intSaleID = 0;
			strDeletedIds = string.Empty;
			grdDtlRecord.DataSource = null;
			txtComments.Text = string.Empty;
			lblAuditNo.Text = string.Empty;
			dtpAuditDate.Value = CBOCollectionDAL.GetServerDateTime();
			uiCtrlProductCode uiCtrlProductCode2 = uiCtrlProductCode;
			uiCtrlProductCode2.Text = string.Empty;
			uiCtrlProductCode2.ProductCode = string.Empty;
			uiCtrlProductCode2.ProductID = 0;
			uiCtrlProductCode2.SizeID = 0;
			uiCtrlProductCode2.CombinitionID = 0;
			uiCtrlProductCode2.ProductItemID = 0;
			uiCtrlProductCode2.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			uiCtrlProductCode2 = null;
			gboxProduct.Enabled = true;
			dtpAuditDate.Focus();
			GetDetailRecords();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			if (TabShopStockAduit.SelectedIndex != 0)
			{
				TabShopStockAduit.SelectTab(0);
			}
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
			chkHoldProduct.Checked = result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.New, "BackEndInsertValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes && new ShopStockAuditDAL().Add(mobjModel))
					{
						procMarkSales(mobjModel, global::Utility.Utility.EnumActions.Save);
						GetAllRecords();
						short num = (short)(grdAllRecord.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[2].Value, mobjModel.ShopStockAuditID, TextCompare: false))
							{
								grdAllRecord.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ShowDetail();
						ReSetControls(Conversions.ToString(0));
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtComments.Focus();
				}
				else
				{
					txtComments.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
		btnPrintAudit.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnPrintAudit.ImageKey = "Print";
		btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnCriteriaLoader.ImageKey = "OpenPopUP";
		btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnExecute.ImageKey = "Eexecute";
		btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnCancelSearch.ImageKey = "Exit";
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
		blnDistinctItem = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Distinct_items_in_Sales"));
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		checked
		{
			try
			{
				if (TabShopStockAduit.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndUpdateValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new ShopStockAuditDAL().Update(mobjModel))
					{
						procMarkSales(mobjModel, global::Utility.Utility.EnumActions.Update);
						GetAllRecords();
						short num = (short)(grdAllRecord.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[2].Value, mobjModel.ShopStockAuditID, TextCompare: false))
							{
								grdAllRecord.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ShowDetail();
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtComments.Focus();
				}
				else
				{
					txtComments.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	public string FunAddReportCriteria()
	{
		return string.Empty;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Shop Activiites\\crptShopStockAudit.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@AuditId", mobjModel.ShopStockAuditID);
			hashtable.Add("@ShopID", mobjModel.ShopID);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("LogicalShop", global::Utility.Utility.GetSystemConfigurationValue("LogicalShopName"));
			if (chkProductPrice.Checked)
			{
				hashtable.Add("ShowPrice", true);
			}
			else
			{
				hashtable.Add("ShowPrice", false);
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
			{
				hashtable.Add("ShowAddress", true);
			}
			else
			{
				hashtable.Add("ShowAddress", false);
			}
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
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
			uiCtrlReportCriteria uiCtrlReportCriteria2 = ctrlProductSelection;
			uiCtrlReportCriteria2.ConfigureControl();
			uiCtrlReportCriteria2.lstLineItems.ListItem.SelectedIndex = 0;
			uiCtrlReportCriteria2 = null;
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
			grpSearchLoader.Visible = false;
			ModUtlGlobalFunctions.ShowProgressBar("Loading Data.......", this);
			Application.DoEvents();
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
			}
			Application.DoEvents();
			object waitCursor = Cursors.WaitCursor;
			Application.DoEvents();
			Application.DoEvents();
			DataTable detail = new ShopStockAuditDAL().GetDetail(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ctrlProductSelection.WhereString);
			if (detail.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("No data found");
				ModUtlGlobalFunctions.EndProgressBar(this);
				return;
			}
			grdDtlRecord.DataSource = null;
			grdDtlRecord.DataSource = detail;
			grdDtlRecord.RetrieveStructure();
			ApplyDetailGridSettings();
			waitCursor = Cursors.Arrow;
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecord.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecord.Row > 0)
					{
						grdAllRecord.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecord.Row < grdAllRecord.RowCount - 1)
					{
						grdAllRecord.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecord.Row = grdAllRecord.RowCount - 1;
				}
				ShowDetail();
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
				if (grdAllRecord.RecordCount != 0)
				{
					Update1();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				if (grdAllRecord.RecordCount != 0)
				{
					Delete();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ShowDetail();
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
		}
	}

	private void btnPrintAudit_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdDtlRecord.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				return;
			}
			FillModel();
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllDates_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllDates.Checked)
			{
				dtpFirst.Enabled = false;
				dtpEnd.Enabled = false;
			}
			else
			{
				dtpFirst.Enabled = true;
				dtpEnd.Enabled = true;
			}
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkKeepFocus_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkKeepFocus.Checked)
			{
				uiCtrlProductCode.Focus();
			}
			uiCtrlProductCode.KeepFocus = chkKeepFocus.Checked;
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
			grdDtlRecord.RootTable.Columns[3].Visible = chkProductDetail.Checked;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
			{
				grdDtlRecord.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				grdDtlRecord.RootTable.Columns[5].Visible = chkProductDetail.Checked;
			}
			else
			{
				grdDtlRecord.RootTable.Columns[4].Visible = false;
				grdDtlRecord.RootTable.Columns[5].Visible = false;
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

	private void chkViewAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkViewAll.Checked)
			{
				chkAllDates.Checked = true;
			}
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dtpFirst_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFirst.Value.Date, dtpEnd.Value.Date) <= 0)
			{
				GetAllRecords();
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

	private void frmShopStockAudit_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
				((MDIParent1)MdiParent).ddlShop.Visible = true;
				((MDIParent1)MdiParent).ddlShop.Focus();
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

	private void frmShopStockAudit_KeyDown(object sender, KeyEventArgs e)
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
					Update1();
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
					TabShopStockAduit.SelectedTab = TabPgShopStockAudit;
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.P)) && btnPrintAudit.Enabled)
			{
				EventArgs e2 = new EventArgs();
				btnPrintAudit_Click(btnPrintAudit, e2);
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

	private void frmShopStockAudit_Load(object sender, EventArgs e)
	{
		try
		{
			SetConfigurationBaseSetting();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			ctrlProductSelection.ConfigureControl();
			uiListControl lstLineItems = ctrlProductSelection.lstLineItems;
			lstLineItems.ShowResetAllButton = false;
			lstLineItems.ShowAddNewButton = false;
			lstLineItems = null;
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			ReSetControls();
			dtpFirst.Value = CBOCollectionDAL.GetServerDateTime();
			dtpEnd.Value = CBOCollectionDAL.GetServerDateTime();
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecord_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			TabShopStockAduit.SelectedIndex = 0;
			ShowDetail();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecord_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			try
			{
				TabShopStockAduit.SelectedIndex = 0;
				ShowDetail();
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

	private void grdDtlRecord_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			int columnIndex = 14;
			int columnIndex2 = 12;
			int columnIndex3 = 13;
			if ((e.Column.Index == 8) | (e.Column.Index == 9) | (e.Column.Index == 10) | (e.Column.Index == 11))
			{
				GridEX gridEX = grdDtlRecord;
				gridEX.SetValue(columnIndex2, Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(8))) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(9))) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(10))) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(11))));
				gridEX.SetValue(columnIndex3, Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(12))) - Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(7))));
				gridEX.SetValue(columnIndex, Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(13))) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(6))));
				gridEX = null;
			}
			grdDtlRecord.UpdateData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecord_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdDtlRecord.AllowDelete = InheritableBoolean.True;
			if ((Mode == 1) & (Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdDtlRecord.GetValue(0))) != 0))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIds, string.Empty, TextCompare: false) == 0)
				{
					strDeletedIds = grdDtlRecord.GetValue(0).ToString();
				}
				else
				{
					strDeletedIds = strDeletedIds + "," + grdDtlRecord.GetValue(0).ToString();
				}
			}
			grdDtlRecord.Delete();
			DataTable dataTable = (DataTable)grdDtlRecord.DataSource;
			if (Mode == 0)
			{
				dataTable.AcceptChanges();
			}
			grdDtlRecord.AllowDelete = InheritableBoolean.False;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecord_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), " ", TextCompare: false) == 0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				e.Cancel = true;
			}
			else if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				e.Cancel = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GetDetailRecords();
			if (!chkKeepFocus.Checked)
			{
				chkHoldProduct.Focus();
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

	private void GetDetailRecords(string Condition = "")
	{
		try
		{
			DataTable detail = new ShopStockAuditDAL().GetDetail(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, uiCtrlProductCode.ProductItemID);
			if (grdDtlRecord.RowCount == 0)
			{
				grdDtlRecord.DataSource = detail;
			}
			else
			{
				if (detail.Rows.Count == 0)
				{
					return;
				}
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdDtlRecord.DataSource;
				if (blnDistinctItem)
				{
					DataRow[] array = dataTable.Select("[" + dataTable.Columns[1].ColumnName + "] = " + Conversions.ToString(uiCtrlProductCode.ProductItemID));
					if (array.Length > 0)
					{
						DataRow[] array2 = array;
						int num = 0;
						DataRow obj = array2[num];
						EnumDtlGrid columnIndex = EnumDtlGrid.SystemQty;
						obj[(int)columnIndex] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(array2[num][(int)columnIndex], 1);
						grdDtlRecord.Refetch();
						return;
					}
				}
				dataTable.ImportRow(detail.Rows[0]);
				grdDtlRecord.DataSource = dataTable;
			}
			grdDtlRecord.RetrieveStructure();
			ApplyDetailGridSettings();
			if (grdDtlRecord.RecordCount > 1)
			{
				grdDtlRecord.MoveLast();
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

	private void ApplyDetailGridSettings(string Condition = "")
	{
		try
		{
			GridEXTable rootTable = grdDtlRecord.RootTable;
			rootTable.Columns[0].FormatString = "";
			rootTable.Columns[0].Visible = false;
			rootTable.Columns[1].FormatString = "";
			rootTable.Columns[1].Visible = false;
			rootTable.Columns[3].Visible = chkProductDetail.Checked;
			rootTable.Columns[4].Visible = chkProductDetail.Checked;
			rootTable.Columns[5].Visible = chkProductDetail.Checked;
			rootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[7].TextAlignment = TextAlignment.Far;
			rootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[8].TextAlignment = TextAlignment.Far;
			rootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[8].MaxLength = 9;
			rootTable.Columns[8].Caption = "Cooked";
			rootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[9].TextAlignment = TextAlignment.Far;
			rootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[9].MaxLength = 9;
			rootTable.Columns[9].Caption = "UnCooked";
			rootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[10].TextAlignment = TextAlignment.Far;
			rootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[10].MaxLength = 9;
			rootTable.Columns[10].Caption = "Shred";
			rootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[11].TextAlignment = TextAlignment.Far;
			rootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[11].MaxLength = 9;
			rootTable.Columns[11].Caption = "Other";
			rootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[12].TextAlignment = TextAlignment.Far;
			rootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[13].TextAlignment = TextAlignment.Far;
			rootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[6].TextAlignment = TextAlignment.Far;
			rootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[14].TextAlignment = TextAlignment.Far;
			rootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[1].Selectable = false;
			rootTable.Columns[2].Selectable = false;
			rootTable.Columns[3].Selectable = false;
			rootTable.Columns[5].Selectable = false;
			rootTable.Columns[4].Selectable = false;
			rootTable.Columns[6].Selectable = false;
			rootTable.Columns[7].Selectable = false;
			rootTable.Columns[13].Selectable = false;
			rootTable.Columns[12].Selectable = false;
			rootTable.Columns[14].Selectable = false;
			rootTable.Columns[8].Selectable = true;
			rootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[9].Selectable = true;
			rootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[10].Selectable = true;
			rootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[11].Selectable = true;
			rootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns.Add("Delete", ColumnType.Text);
			rootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			try
			{
				rootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			rootTable = null;
			grdDtlRecord.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
			{
				grdDtlRecord.RootTable.Columns[4].Visible = true;
				grdDtlRecord.RootTable.Columns[5].Visible = true;
			}
			else
			{
				grdDtlRecord.RootTable.Columns[4].Visible = false;
				grdDtlRecord.RootTable.Columns[5].Visible = false;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDtlRecord.Name, grdDtlRecord);
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("LogicalShopName");
			grdDtlRecord.RootTable.Columns[7].Caption = systemConfigurationValue + " Qty";
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillModelDetail(ref ShopStockAudit mObjModel, DataTable dtSet, string RowState)
	{
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			ShopStockAudit shopStockAudit = mObjModel;
			foreach (DataRow row in dtSet.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					shopStockAudit.StockAuditDetail = new ShopStockAuditDetail();
					ShopStockAuditDetail stockAuditDetail = shopStockAudit.StockAuditDetail;
					if (Mode == 1)
					{
						stockAuditDetail.ShopStockDetailID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ShopAuditDetailID"])), 0, RuntimeHelpers.GetObjectValue(row["ShopAuditDetailID"])));
					}
					stockAuditDetail.ProductItemID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product Item ID"]));
					stockAuditDetail.ProductRate = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Product Rate"]));
					stockAuditDetail.SystemQty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["System Qty"]));
					stockAuditDetail.Inventory1 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Inv1"]));
					stockAuditDetail.Inventory2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Inv2"]));
					stockAuditDetail.Inventory3 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Inv3"]));
					stockAuditDetail.Inventory4 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Inv4"]));
					stockAuditDetail.TotalQty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Total Qty"]));
					stockAuditDetail.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					stockAuditDetail = null;
					shopStockAudit.StockAuditDetailList.Add(shopStockAudit.StockAuditDetail);
				}
			}
			shopStockAudit = null;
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
			if (grdAllRecord.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			Mode = 1;
			if ((TabShopStockAduit.SelectedIndex == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ButtonClick", TextCompare: false) != 0))
			{
				return;
			}
			if (grdAllRecord.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecord.Row = checked(grdAllRecord.Row - 1);
				return;
			}
			intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(2).ToString()), 0, Convert.ToInt32(grdAllRecord.GetValue(2).ToString())));
			intSaleID = GetSaleID(intPkId, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			dtpAuditDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(3).ToString()), " ", grdAllRecord.GetValue(3).ToString()));
			lblAuditNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(4).ToString()), " ", grdAllRecord.GetValue(4).ToString()));
			txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(7).ToString()), "", grdAllRecord.GetValue(7).ToString()));
			strDeletedIds = string.Empty;
			DataTable dataSource = new ShopStockAuditDAL().RetrieveRecord(intPkId, Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(0))));
			grdDtlRecord.DataSource = dataSource;
			grdDtlRecord.RetrieveStructure();
			ApplyDetailGridSettings();
			if (grdDtlRecord.RecordCount > 0)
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

	private int GetSaleID(int AuditID, int ShopID)
	{
		try
		{
			return new ShopStockAuditDAL().GetSaleID(AuditID, ShopID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool procMarkSales(ShopStockAudit objSSA, global::Utility.Utility.EnumActions MyAction)
	{
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			mobjSaleModel = new SaleAndReturn();
			SaleAndReturn saleAndReturn = mobjSaleModel;
			saleAndReturn.SaleID = intSaleID;
			saleAndReturn.POSInvoiceNo = Conversions.ToString(0);
			saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			saleAndReturn.SaleDateTime = Conversions.ToDate(Conversions.ToString(dtpAuditDate.Value.Date) + " " + Strings.Format(dtpAuditDate.Value, "hh:mm:ss tt"));
			saleAndReturn.CreditCard.CreditCardID = 0;
			SaleAndReturn saleAndReturn2 = saleAndReturn;
			Type typeFromHandle = typeof(Math);
			object[] array = new object[2]
			{
				RuntimeHelpers.GetObjectValue(grdDtlRecord.GetTotal(grdDtlRecord.RootTable.Columns[14], AggregateFunction.Sum)),
				global::Utility.Utility.gintAmountRound
			};
			object[] arguments = array;
			bool[] array2 = new bool[2] { false, true };
			object left = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
			if (array2[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
			}
			saleAndReturn2.NetTotal = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(left, -1));
			SaleAndReturn saleAndReturn3 = saleAndReturn;
			Type typeFromHandle2 = typeof(Math);
			object[] array3 = new object[2]
			{
				RuntimeHelpers.GetObjectValue(grdDtlRecord.GetTotal(grdDtlRecord.RootTable.Columns[14], AggregateFunction.Sum)),
				global::Utility.Utility.gintAmountRound
			};
			object[] arguments2 = array3;
			array2 = new bool[2] { false, true };
			object left2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
			if (array2[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
			}
			saleAndReturn3.GrossTotal = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(left2, -1));
			saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			saleAndReturn.Customer.MemberName = "";
			saleAndReturn.ExternalRefID = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "-" + Conversions.ToString(objSSA.ShopStockAuditID);
			saleAndReturn.ExternalRefType = "Shop Audit";
			saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
			saleAndReturn.CreditCardAmount = 0.0;
			saleAndReturn.BalanceAmount = 0.0;
			saleAndReturn.CashAmount = 0.0;
			saleAndReturn.Comments = txtComments.Text;
			SaleAndReturn saleAndReturn4 = saleAndReturn;
			Type typeFromHandle3 = typeof(Math);
			array3 = new object[2]
			{
				RuntimeHelpers.GetObjectValue(grdDtlRecord.GetTotal(grdDtlRecord.RootTable.Columns[14], AggregateFunction.Sum)),
				global::Utility.Utility.gintAmountRound
			};
			object[] arguments3 = array3;
			array2 = new bool[2] { false, true };
			object value = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array2);
			if (array2[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
			}
			saleAndReturn4.AdjustmentAmount = Conversions.ToDouble(value);
			saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
			saleAndReturn.ActivityLog.ScreenTitle = Text;
			saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable dataTable = (DataTable)grdDtlRecord.DataSource;
			dataTable.AcceptChanges();
			foreach (DataRow row in dataTable.Rows)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[0])) && Convert.ToDouble(row[13].ToString()) != 0.0)
				{
					double qty = Convert.ToDouble(row[13].ToString()) * -1.0;
					SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(Conversions.ToInteger(row[0].ToString()), Conversions.ToInteger(row[1].ToString()), qty, Conversions.ToDouble(row[6].ToString()));
					double num = 0.0;
					SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
					saleAndReturnItems2.ProductUnitDiscount = 0.0;
					saleAndReturnItems2.ProductDiscountID = 0.0;
					saleAndReturnItems2.ProductBatchNo = string.Empty;
					saleAndReturnItems2 = null;
					saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
				}
			}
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
}
