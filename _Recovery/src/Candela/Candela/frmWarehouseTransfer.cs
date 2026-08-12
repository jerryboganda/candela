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
public class frmWarehouseTransfer : Form, IGeneral, IReportsInterface
{
	private enum EnumGridAll
	{
		ShopID,
		Shop,
		TransferID,
		TransferDate,
		TransferNo,
		Qty,
		Value,
		Comments
	}

	private enum EnumDtlGrid
	{
		TransferDetailID,
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Color,
		ProductRate,
		WHQty,
		ShopQty,
		Qty,
		Total,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("dtpTransferDate")]
	private DateTimePicker _dtpTransferDate;

	[AccessedThroughProperty("lblTransferDate")]
	private Label _lblTransferDate;

	[AccessedThroughProperty("tabPgRecords")]
	private TabPage _tabPgRecords;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("grdAllRecord")]
	private GridEX _grdAllRecord;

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

	[AccessedThroughProperty("TabTransfer")]
	private TabControl _TabTransfer;

	[AccessedThroughProperty("TabPgTransfer")]
	private TabPage _TabPgTransfer;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdDtlRecord")]
	private GridEX _grdDtlRecord;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("grpPrint")]
	private GroupBox _grpPrint;

	[AccessedThroughProperty("btnPrintTransfer")]
	private Button _btnPrintTransfer;

	[AccessedThroughProperty("chkProductPrice")]
	private CheckBox _chkProductPrice;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lblTransferNo")]
	private Label _lblTransferNo;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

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

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("chkKeepFocus")]
	private CheckBox _chkKeepFocus;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	private NameValueCollection mobjControlList;

	private WarehouseTransfer mobjModel;

	private string strDeletedIds;

	private int intPkId;

	private int Mode;

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComments = value;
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

	internal virtual DateTimePicker dtpTransferDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTransferDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTransferDate = value;
		}
	}

	internal virtual Label lblTransferDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTransferDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTransferDate = value;
		}
	}

	internal virtual TabPage tabPgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgRecords = value;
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
			KeyEventHandler value2 = grdAllRecord_KeyDown;
			EventHandler value3 = grdAllRecord_DoubleClick;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.KeyDown -= value2;
				_grdAllRecord.DoubleClick -= value3;
			}
			_grdAllRecord = value;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.KeyDown += value2;
				_grdAllRecord.DoubleClick += value3;
			}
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
			_dtpEnd = value;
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
			_dtpFirst = value;
		}
	}

	internal virtual TabControl TabTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabTransfer = value;
		}
	}

	internal virtual TabPage TabPgTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgTransfer = value;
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
			UpdatingCellEventHandler value2 = grdDtlRecord_UpdatingCell;
			ColumnActionEventHandler value3 = grdDtlRecord_ColumnButtonClick;
			ColumnActionEventHandler value4 = grdDtlRecord_CellUpdated;
			if (_grdDtlRecord != null)
			{
				_grdDtlRecord.UpdatingCell -= value2;
				_grdDtlRecord.ColumnButtonClick -= value3;
				_grdDtlRecord.CellUpdated -= value4;
			}
			_grdDtlRecord = value;
			if (_grdDtlRecord != null)
			{
				_grdDtlRecord.UpdatingCell += value2;
				_grdDtlRecord.ColumnButtonClick += value3;
				_grdDtlRecord.CellUpdated += value4;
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

	internal virtual Button btnPrintTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintTransfer_Click;
			if (_btnPrintTransfer != null)
			{
				_btnPrintTransfer.Click -= value2;
			}
			_btnPrintTransfer = value;
			if (_btnPrintTransfer != null)
			{
				_btnPrintTransfer.Click += value2;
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

	internal virtual Label lblTransferNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTransferNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTransferNo = value;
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

	[DebuggerNonUserCode]
	public frmWarehouseTransfer()
	{
		base.Activated += frmWarehouseTransfer_Activated;
		base.KeyDown += frmWarehouseTransfer_KeyDown;
		base.Load += frmWarehouseTransfer_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmWarehouseTransfer));
		this.lblComments = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.dtpTransferDate = new System.Windows.Forms.DateTimePicker();
		this.lblTransferDate = new System.Windows.Forms.Label();
		this.tabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.grdAllRecord = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBarRecord = new Candela.uiCtrlGridBar();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.grpAllDates = new System.Windows.Forms.GroupBox();
		this.chkAllDates = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpEnd = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFirst = new System.Windows.Forms.DateTimePicker();
		this.TabTransfer = new System.Windows.Forms.TabControl();
		this.TabPgTransfer = new System.Windows.Forms.TabPage();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdDtlRecord = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.btnPrintTransfer = new System.Windows.Forms.Button();
		this.chkProductPrice = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lblTransferNo = new System.Windows.Forms.Label();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		this.tabPgRecords.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).BeginInit();
		this.GroupBox15.SuspendLayout();
		this.grpAllDates.SuspendLayout();
		this.TabTransfer.SuspendLayout();
		this.TabPgTransfer.SuspendLayout();
		this.grpSearchLoader.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecord).BeginInit();
		this.gboxProduct.SuspendLayout();
		this.grpPrint.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Label label = this.lblComments;
		System.Drawing.Point location = new System.Drawing.Point(358, 21);
		label.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label2 = this.lblComments;
		System.Drawing.Size size = new System.Drawing.Size(61, 16);
		label2.Size = size;
		this.lblComments.TabIndex = 4;
		this.lblComments.Text = "Comments";
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.dtpTransferDate);
		this.GroupBox1.Controls.Add(this.lblTransferDate);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(12, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(677, 67);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(425, 19);
		textBox.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(246, 39);
		textBox2.Size = size;
		this.txtComments.TabIndex = 5;
		this.dtpTransferDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpTransferDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTransferDate;
		location = new System.Drawing.Point(102, 19);
		dateTimePicker.Location = location;
		this.dtpTransferDate.Name = "dtpTransferDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTransferDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker2.Size = size;
		this.dtpTransferDate.TabIndex = 1;
		System.Windows.Forms.Label label3 = this.lblTransferDate;
		location = new System.Drawing.Point(6, 22);
		label3.Location = location;
		this.lblTransferDate.Name = "lblTransferDate";
		System.Windows.Forms.Label label4 = this.lblTransferDate;
		size = new System.Drawing.Size(77, 15);
		label4.Size = size;
		this.lblTransferDate.TabIndex = 0;
		this.lblTransferDate.Text = "Transfer Date";
		this.tabPgRecords.Controls.Add(this.GroupBox17);
		this.tabPgRecords.Controls.Add(this.GroupBox15);
		System.Windows.Forms.TabPage tabPage = this.tabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabPgRecords.Name = "tabPgRecords";
		System.Windows.Forms.TabPage tabPage2 = this.tabPgRecords;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabPgRecords;
		size = new System.Drawing.Size(1020, 522);
		tabPage3.Size = size;
		this.tabPgRecords.TabIndex = 1;
		this.tabPgRecords.Text = "Records";
		this.tabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox17.Controls.Add(this.grdAllRecord);
		this.GroupBox17.Controls.Add(this.UiCtrlGridBarRecord);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox17;
		location = new System.Drawing.Point(7, 95);
		groupBox3.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox17;
		size = new System.Drawing.Size(1006, 420);
		groupBox4.Size = size;
		this.GroupBox17.TabIndex = 7;
		this.GroupBox17.TabStop = false;
		this.grdAllRecord.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecord.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdAllRecord.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecord;
		location = new System.Drawing.Point(6, 50);
		gridEX.Location = location;
		this.grdAllRecord.Name = "grdAllRecord";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecord;
		size = new System.Drawing.Size(994, 365);
		gridEX2.Size = size;
		this.grdAllRecord.TabIndex = 1;
		Candela.uiCtrlGridBar uiCtrlGridBarRecord = this.UiCtrlGridBarRecord;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBarRecord.Location = location;
		this.UiCtrlGridBarRecord.MyGrid = this.grdAllRecord;
		this.UiCtrlGridBarRecord.Name = "UiCtrlGridBarRecord";
		Candela.uiCtrlGridBar uiCtrlGridBarRecord2 = this.UiCtrlGridBarRecord;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBarRecord2.Size = size;
		this.UiCtrlGridBarRecord.TabIndex = 0;
		this.GroupBox15.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox15.Controls.Add(this.btnSearch);
		this.GroupBox15.Controls.Add(this.grpAllDates);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox15;
		location = new System.Drawing.Point(7, 7);
		groupBox5.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox15;
		size = new System.Drawing.Size(1006, 83);
		groupBox6.Size = size;
		this.GroupBox15.TabIndex = 6;
		this.GroupBox15.TabStop = false;
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(324, 31);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(67, 46);
		button2.Size = size;
		this.btnSearch.TabIndex = 35;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.grpAllDates.BackColor = System.Drawing.SystemColors.Control;
		this.grpAllDates.Controls.Add(this.chkAllDates);
		this.grpAllDates.Controls.Add(this.Label3);
		this.grpAllDates.Controls.Add(this.Label2);
		this.grpAllDates.Controls.Add(this.dtpEnd);
		this.grpAllDates.Controls.Add(this.Label1);
		this.grpAllDates.Controls.Add(this.dtpFirst);
		System.Windows.Forms.GroupBox groupBox7 = this.grpAllDates;
		location = new System.Drawing.Point(6, 11);
		groupBox7.Location = location;
		this.grpAllDates.Name = "grpAllDates";
		System.Windows.Forms.GroupBox groupBox8 = this.grpAllDates;
		size = new System.Drawing.Size(291, 66);
		groupBox8.Size = size;
		this.grpAllDates.TabIndex = 0;
		this.grpAllDates.TabStop = false;
		this.chkAllDates.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkAllDates;
		location = new System.Drawing.Point(12, -1);
		checkBox.Location = location;
		this.chkAllDates.Name = "chkAllDates";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAllDates;
		size = new System.Drawing.Size(63, 17);
		checkBox2.Size = size;
		this.chkAllDates.TabIndex = 0;
		this.chkAllDates.Text = "All Date";
		this.chkAllDates.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(139, 34);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "_";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(169, 18);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label8.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "End Date";
		this.dtpEnd.CustomFormat = "dd/MMM/yyyy";
		this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpEnd;
		location = new System.Drawing.Point(172, 36);
		dateTimePicker3.Location = location;
		this.dtpEnd.Name = "dtpEnd";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpEnd;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker4.Size = size;
		this.dtpEnd.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(3, 18);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(52, 13);
		label10.Size = size;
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
		this.TabTransfer.Controls.Add(this.TabPgTransfer);
		this.TabTransfer.Controls.Add(this.tabPgRecords);
		System.Windows.Forms.TabControl tabTransfer = this.TabTransfer;
		location = new System.Drawing.Point(1, 0);
		tabTransfer.Location = location;
		System.Windows.Forms.TabControl tabTransfer2 = this.TabTransfer;
		padding = new System.Windows.Forms.Padding(0);
		tabTransfer2.Margin = padding;
		this.TabTransfer.Name = "TabTransfer";
		System.Windows.Forms.TabControl tabTransfer3 = this.TabTransfer;
		location = new System.Drawing.Point(0, 0);
		tabTransfer3.Padding = location;
		this.TabTransfer.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabTransfer4 = this.TabTransfer;
		size = new System.Drawing.Size(1028, 548);
		tabTransfer4.Size = size;
		this.TabTransfer.TabIndex = 0;
		this.TabPgTransfer.Controls.Add(this.grpSearchLoader);
		this.TabPgTransfer.Controls.Add(this.GroupBox3);
		this.TabPgTransfer.Controls.Add(this.GroupBox2);
		this.TabPgTransfer.Controls.Add(this.gboxProduct);
		this.TabPgTransfer.Controls.Add(this.grpPrint);
		this.TabPgTransfer.Controls.Add(this.GroupBox4);
		this.TabPgTransfer.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgTransfer = this.TabPgTransfer;
		location = new System.Drawing.Point(4, 22);
		tabPgTransfer.Location = location;
		System.Windows.Forms.TabPage tabPgTransfer2 = this.TabPgTransfer;
		padding = new System.Windows.Forms.Padding(0);
		tabPgTransfer2.Margin = padding;
		this.TabPgTransfer.Name = "TabPgTransfer";
		System.Windows.Forms.TabPage tabPgTransfer3 = this.TabPgTransfer;
		size = new System.Drawing.Size(1020, 522);
		tabPgTransfer3.Size = size;
		this.TabPgTransfer.TabIndex = 0;
		this.TabPgTransfer.Text = "Transfer";
		this.TabPgTransfer.UseVisualStyleBackColor = true;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.ctrlProductSelection);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSearchLoader;
		location = new System.Drawing.Point(102, 137);
		groupBox9.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSearchLoader;
		size = new System.Drawing.Size(766, 367);
		groupBox10.Size = size;
		this.grpSearchLoader.TabIndex = 26;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button3 = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button3.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button4 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnExecute;
		location = new System.Drawing.Point(646, 15);
		button5.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button6 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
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
		this.GroupBox3.Controls.Add(this.chkProductDetail);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(854, 6);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(154, 54);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 5;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductDetail;
		location = new System.Drawing.Point(12, 23);
		checkBox3.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductDetail;
		size = new System.Drawing.Size(136, 17);
		checkBox4.Size = size;
		this.chkProductDetail.TabIndex = 0;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdDtlRecord);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox2;
		location = new System.Drawing.Point(12, 146);
		groupBox13.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox2;
		size = new System.Drawing.Size(996, 369);
		groupBox14.Size = size;
		this.GroupBox2.TabIndex = 3;
		this.GroupBox2.TabStop = false;
		this.grdDtlRecord.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecord.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdDtlRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDtlRecord.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdDtlRecord;
		location = new System.Drawing.Point(8, 41);
		gridEX3.Location = location;
		this.grdDtlRecord.Name = "grdDtlRecord";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDtlRecord;
		size = new System.Drawing.Size(982, 322);
		gridEX4.Size = size;
		this.grdDtlRecord.TabIndex = 1;
		this.grdDtlRecord.Tag = "NotSearchScreen";
		this.grdDtlRecord.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
		Candela.uiCtrlGridBar obj3 = this.UiCtrlGridBar;
		location = new System.Drawing.Point(4, 10);
		obj3.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdDtlRecord;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj4 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(987, 25);
		obj4.Size = size;
		this.UiCtrlGridBar.TabIndex = 0;
		this.UiCtrlGridBar.TabStop = false;
		this.gboxProduct.Controls.Add(this.btnCriteriaLoader);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.gboxProduct;
		location = new System.Drawing.Point(12, 78);
		groupBox15.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox16 = this.gboxProduct;
		size = new System.Drawing.Size(677, 60);
		groupBox16.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button7 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(633, 17);
		button7.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button8 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(38, 34);
		button8.Size = size;
		this.btnCriteriaLoader.TabIndex = 20;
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
		location = new System.Drawing.Point(88, 24);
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
		size = new System.Drawing.Size(235, 20);
		obj6.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.TabIndex = 1;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.chkKeepFocus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkKeepFocus;
		location = new System.Drawing.Point(494, 26);
		checkBox5.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox6 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox6.Size = size;
		this.chkKeepFocus.TabIndex = 3;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkHoldProduct;
		location = new System.Drawing.Point(352, 26);
		checkBox7.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox8 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox8.Size = size;
		this.chkHoldProduct.TabIndex = 2;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label11 = this.lblProduct;
		location = new System.Drawing.Point(5, 27);
		label11.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label12 = this.lblProduct;
		size = new System.Drawing.Size(77, 15);
		label12.Size = size;
		this.lblProduct.TabIndex = 0;
		this.lblProduct.Text = "Product Code";
		this.grpPrint.Controls.Add(this.btnPrintTransfer);
		this.grpPrint.Controls.Add(this.chkProductPrice);
		this.grpPrint.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.grpPrint;
		location = new System.Drawing.Point(695, 66);
		groupBox17.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox18 = this.grpPrint;
		size = new System.Drawing.Size(313, 72);
		groupBox18.Size = size;
		this.grpPrint.TabIndex = 0;
		this.grpPrint.TabStop = false;
		System.Windows.Forms.Button button9 = this.btnPrintTransfer;
		location = new System.Drawing.Point(247, 15);
		button9.Location = location;
		this.btnPrintTransfer.Name = "btnPrintTransfer";
		System.Windows.Forms.Button button10 = this.btnPrintTransfer;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrintTransfer.TabIndex = 1;
		this.btnPrintTransfer.Tag = "HideText";
		this.btnPrintTransfer.Text = " ";
		this.btnPrintTransfer.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkProductPrice;
		location = new System.Drawing.Point(10, 32);
		checkBox9.Location = location;
		this.chkProductPrice.Name = "chkProductPrice";
		System.Windows.Forms.CheckBox checkBox10 = this.chkProductPrice;
		size = new System.Drawing.Size(149, 19);
		checkBox10.Size = size;
		this.chkProductPrice.TabIndex = 0;
		this.chkProductPrice.Text = "Print Product Price";
		this.chkProductPrice.UseVisualStyleBackColor = true;
		this.chkProductPrice.Visible = false;
		this.GroupBox4.Controls.Add(this.lblTransferNo);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox4;
		location = new System.Drawing.Point(695, 6);
		groupBox19.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox4;
		size = new System.Drawing.Size(153, 54);
		groupBox20.Size = size;
		this.GroupBox4.TabIndex = 4;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Transfer No.";
		System.Windows.Forms.Label label13 = this.lblTransferNo;
		location = new System.Drawing.Point(7, 23);
		label13.Location = location;
		this.lblTransferNo.Name = "lblTransferNo";
		System.Windows.Forms.Label label14 = this.lblTransferNo;
		size = new System.Drawing.Size(140, 17);
		label14.Size = size;
		this.lblTransferNo.TabIndex = 0;
		this.lblTransferNo.Text = "0";
		this.lblTransferNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
		System.Windows.Forms.Button button13 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button13.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button14 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button15.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button16 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button17.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		System.Windows.Forms.Button button19 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button19.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button20 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button21.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button22 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button23.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button24 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button25.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button26 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button27.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button28 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button29.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button30 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.TabTransfer);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmWarehouseTransfer";
		this.Text = "Warehouse Transfer";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.tabPgRecords.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).EndInit();
		this.GroupBox15.ResumeLayout(false);
		this.grpAllDates.ResumeLayout(false);
		this.grpAllDates.PerformLayout();
		this.TabTransfer.ResumeLayout(false);
		this.TabPgTransfer.ResumeLayout(false);
		this.grpSearchLoader.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecord).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		this.grpPrint.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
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
			rootTable.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.TotalRow = InheritableBoolean.True;
			rootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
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
				TabTransfer.SelectedTab = TabPgTransfer;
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
				if (TabTransfer.SelectedIndex == 0)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new WarehouseTransferDAL().Deleted(mobjModel))
					{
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
			mobjModel = new WarehouseTransfer();
			WarehouseTransfer warehouseTransfer = mobjModel;
			if (Mode == 0)
			{
				warehouseTransfer.WarehouseTransferNo = checked((int)Math.Round(WarehouseTransferDAL.GetTransferNo()));
			}
			else
			{
				warehouseTransfer.WarehouseTransferNo = Convert.ToInt32(lblTransferNo.Text);
				warehouseTransfer.WarehouseTransferID = intPkId;
			}
			warehouseTransfer.WarehouseTransferDate = Conversions.ToDate(Conversions.ToString(dtpTransferDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			warehouseTransfer.Comments = txtComments.Text;
			warehouseTransfer.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			if ((Mode == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIds, "", TextCompare: false) != 0))
			{
				warehouseTransfer.DeletedIDs = strDeletedIds;
			}
			warehouseTransfer.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			warehouseTransfer.ActivityLog.ScreenTitle = Text;
			warehouseTransfer.ActivityLog.LogGroup = "Shop Activities";
			warehouseTransfer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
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
			warehouseTransfer = null;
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
			text = " Where (wt.shop_id='" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "')";
			if (!chkAllDates.Checked)
			{
				text = text + " And wt.warehouse_transfer_date >= '" + dtpFirst.Value.Date.ToString("yyyy-MM-dd") + " 12:00 AM' And wt.warehouse_transfer_date <= '" + dtpEnd.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM'";
			}
			DataTable all = new WarehouseTransferDAL().GetAll(text);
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
		checked
		{
			bool result;
			try
			{
				if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
				{
					goto IL_015b;
				}
				if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					result = false;
				}
				else if (grdDtlRecord.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					uiCtrlProductCode.txtProductCode.Focus();
					result = false;
				}
				else if ((int)Math.Round(Conversion.Val(grdDtlRecord.GetTotalRow().Cells[9].Text)) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyZeroValidation"));
					grdDtlRecord.Focus();
					grdDtlRecord.Row = 0;
					grdDtlRecord.Col = 9;
					result = false;
				}
				else
				{
					if ((int)Math.Round(Conversion.Val(grdDtlRecord.GetTotalRow().Cells[9].Text)) >= 0)
					{
						goto IL_015b;
					}
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyMustGreaterThanZero"));
					grdDtlRecord.Focus();
					grdDtlRecord.Row = 0;
					grdDtlRecord.Col = 9;
					result = false;
				}
				goto end_IL_0002;
				IL_015b:
				FillModel();
				result = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndValidation", TextCompare: false) != 0 || new WarehouseTransferDAL().IsValidateForEditDelete(mobjModel);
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
			strDeletedIds = string.Empty;
			grdDtlRecord.DataSource = null;
			txtComments.Text = string.Empty;
			lblTransferNo.Text = string.Empty;
			dtpTransferDate.Value = CBOCollectionDAL.GetServerDateTime();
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
			dtpTransferDate.Focus();
			GetDetailRecords();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			if (TabTransfer.SelectedIndex != 0)
			{
				TabTransfer.SelectTab(0);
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes && new WarehouseTransferDAL().Add(mobjModel))
					{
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[2].Value, mobjModel.WarehouseTransferID, TextCompare: false))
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
		btnPrintTransfer.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnPrintTransfer.ImageKey = "Print";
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
				if (TabTransfer.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new WarehouseTransferDAL().Update(mobjModel))
					{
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[2].Value, mobjModel.WarehouseTransferID, TextCompare: false))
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
			hashtable.Add("ReportPath", "\\Shop Activiites\\crptWarehouseTransfer.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@TransferId", mobjModel.WarehouseTransferID);
			hashtable.Add("@ShopID", mobjModel.ShopID);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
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
			DataTable detail = new WarehouseTransferDAL().GetDetail(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ctrlProductSelection.WhereString);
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

	private void btnPrintTransfer_Click(object sender, EventArgs e)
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

	private void frmWarehouseTransfer_Activated(object sender, EventArgs e)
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

	private void frmWarehouseTransfer_KeyDown(object sender, KeyEventArgs e)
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
					TabTransfer.SelectedTab = TabPgTransfer;
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.P)) && btnPrintTransfer.Enabled)
			{
				EventArgs e2 = new EventArgs();
				btnPrintTransfer_Click(btnPrintTransfer, e2);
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

	private void frmWarehouseTransfer_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			ReSetControls();
			dtpFirst.Value = CBOCollectionDAL.GetServerDateTime();
			dtpEnd.Value = CBOCollectionDAL.GetServerDateTime();
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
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
			TabTransfer.SelectedIndex = 0;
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
				TabTransfer.SelectedIndex = 0;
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
			int columnIndex = 10;
			if (e.Column.Index == 9)
			{
				GridEX gridEX = grdDtlRecord;
				gridEX.SetValue(columnIndex, Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(9))) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(6))));
				gridEX = null;
			}
			grdDtlRecord.UpdateData();
		}
		catch (DataException ex)
		{
			ProjectData.SetProjectError(ex);
			DataException ex2 = ex;
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message.ToString());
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
			int num = 9;
			int columnIndex = 7;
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
			GridEX gridEX = grdDtlRecord;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(e.Value, gridEX.GetValue(columnIndex), TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyMustLessEqlToWarehouse"));
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				e.Cancel = true;
			}
			gridEX = null;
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
			if (grdDtlRecord.RecordCount > 0)
			{
				DataTable dataTable = (DataTable)grdDtlRecord.DataSource;
				DialogResult dialogResult = default(DialogResult);
				foreach (DataRow row in dataTable.Rows)
				{
					if (row.RowState == DataRowState.Deleted || uiCtrlProductCode.ProductItemID != Conversions.ToInteger(row["Product Item ID"].ToString()))
					{
						continue;
					}
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry")))
					{
						dialogResult = MessageBox.Show("This product is already entered. Current Qty is " + row["Transfer Qty"].ToString() + ", Do you want to add more quantity?", "Confirmation", MessageBoxButtons.YesNo);
					}
					switch (dialogResult)
					{
					case DialogResult.Yes:
						row["Transfer Qty"] = checked(Conversions.ToInteger(row["Transfer Qty"].ToString()) + 1);
						row["Total"] = (double)Convert.ToInt32(row["Transfer Qty"].ToString()) * Convert.ToDouble(row["Product Rate"].ToString());
						if (chkKeepFocus.Checked)
						{
							uiCtrlProductCode.Focus();
						}
						grdDtlRecord.Refresh();
						return;
					case DialogResult.No:
						if (chkKeepFocus.Checked)
						{
							uiCtrlProductCode.Focus();
						}
						return;
					}
				}
			}
			DataTable detail = new WarehouseTransferDAL().GetDetail(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, uiCtrlProductCode.ProductItemID);
			if (detail.Rows.Count > 0)
			{
				if (uiCtrlProductCode.WhichKeyPressed == uiCtrlProductCode.SKUShopWiseHelpKeyWithQty)
				{
					detail.Rows[0][9] = uiCtrlProductCode.Qty;
					detail.Rows[0][10] = (double)Convert.ToInt32(RuntimeHelpers.GetObjectValue(detail.Rows[0][9])) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(detail.Rows[0][6]));
				}
				else
				{
					detail.Rows[0][9] = 0;
					detail.Rows[0][10] = (double)Convert.ToInt32(RuntimeHelpers.GetObjectValue(detail.Rows[0][9])) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(detail.Rows[0][6]));
				}
			}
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
				DataTable dataTable2 = new DataTable();
				dataTable2 = (DataTable)grdDtlRecord.DataSource;
				dataTable2.ImportRow(detail.Rows[0]);
				grdDtlRecord.DataSource = dataTable2;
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
			rootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[8].TextAlignment = TextAlignment.Far;
			rootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[9].TextAlignment = TextAlignment.Far;
			rootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[9].MaxLength = 9;
			rootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[6].TextAlignment = TextAlignment.Far;
			rootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[10].TextAlignment = TextAlignment.Far;
			rootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[1].Selectable = false;
			rootTable.Columns[2].Selectable = false;
			rootTable.Columns[3].Selectable = false;
			rootTable.Columns[5].Selectable = false;
			rootTable.Columns[4].Selectable = false;
			rootTable.Columns[10].Selectable = false;
			rootTable.Columns[6].Selectable = false;
			rootTable.Columns[7].Selectable = false;
			rootTable.Columns[8].Selectable = false;
			rootTable.Columns[9].Selectable = true;
			rootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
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
			grdDtlRecord.RootTable.Columns[8].Caption = systemConfigurationValue + " Qty ";
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillModelDetail(ref WarehouseTransfer mObjModel, DataTable dtSet, string RowState)
	{
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			WarehouseTransfer warehouseTransfer = mObjModel;
			foreach (DataRow row in dtSet.Rows)
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Transfer Qty"])) != 0)
				{
					warehouseTransfer.TransferDetail = new WarehouseTransferDetail();
					if (Mode == 1)
					{
						warehouseTransfer.TransferDetail.TransferDetailID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["TransferDetailID"])), 0, RuntimeHelpers.GetObjectValue(row["TransferDetailID"])));
					}
					warehouseTransfer.TransferDetail.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product Item ID"]));
					warehouseTransfer.TransferDetail.ProductRate = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Product Rate"]));
					warehouseTransfer.TransferDetail.WarehouseQty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["WH Qty"]));
					warehouseTransfer.TransferDetail.ShopQty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Shop Qty"]));
					warehouseTransfer.TransferDetail.TransferQty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Transfer Qty"]));
					warehouseTransfer.TransferDetail.shop_ID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					warehouseTransfer.TransferDetail.RowState = RowState;
					warehouseTransfer.TransferDetailList.Add(warehouseTransfer.TransferDetail);
				}
				else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Mode == 1, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreater(row["TransferDetailID"], 0, TextCompare: false))))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(warehouseTransfer.DeletedIDs, string.Empty, TextCompare: false) == 0)
					{
						warehouseTransfer.DeletedIDs = row["TransferDetailID"].ToString();
					}
					else
					{
						warehouseTransfer.DeletedIDs = warehouseTransfer.DeletedIDs + "," + row["TransferDetailID"].ToString();
					}
				}
			}
			warehouseTransfer = null;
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
			if ((TabTransfer.SelectedIndex == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "ButtonClick", TextCompare: false) != 0))
			{
				return;
			}
			if (grdAllRecord.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecord.Row = checked(grdAllRecord.Row - 1);
				return;
			}
			intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(2).ToString()), 0, Convert.ToInt32(grdAllRecord.GetValue(2).ToString())));
			dtpTransferDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(3).ToString()), " ", grdAllRecord.GetValue(3).ToString()));
			lblTransferNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(4).ToString()), " ", grdAllRecord.GetValue(4).ToString()));
			txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(7).ToString()), "", grdAllRecord.GetValue(7).ToString()));
			strDeletedIds = string.Empty;
			DataTable dataSource = new WarehouseTransferDAL().RetrieveRecord(intPkId, Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(0))));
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFirst.Value.Date, dtpEnd.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFirst.Focus();
			}
			else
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
}
