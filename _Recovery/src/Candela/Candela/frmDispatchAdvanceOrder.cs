using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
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
using Janus.Windows.GridEX.EditControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDispatchAdvanceOrder : Form, IGeneral, IReportsInterface
{
	private enum EnumGridAll
	{
		ShopID,
		Shop,
		DispatchID,
		DispatchDate,
		DispatchNo,
		RefNo,
		MemberId,
		MemberName,
		MemberNo,
		OrderNo,
		Qty,
		Value,
		Status,
		Comments,
		MemberShopID
	}

	private enum EnumDtlGrid
	{
		DispatchDetailID,
		ProductItemID,
		ProductID,
		ProductCode,
		ProductName,
		Size,
		Color,
		ProductRate,
		OrderQty,
		DispatchQty,
		BalQty,
		Qty,
		Total,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("UiCtrlScreenLock1")]
	private uiCtrlScreenLock _UiCtrlScreenLock1;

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

	[AccessedThroughProperty("TabDispatchOrder")]
	private TabControl _TabDispatchOrder;

	[AccessedThroughProperty("TabPgDispatchOrder")]
	private TabPage _TabPgDispatchOrder;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkDispatchStatus")]
	private CheckBox _chkDispatchStatus;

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

	[AccessedThroughProperty("chkDispatchAllOrder")]
	private CheckBox _chkDispatchAllOrder;

	[AccessedThroughProperty("lblOrders")]
	private Label _lblOrders;

	[AccessedThroughProperty("grpPrint")]
	private GroupBox _grpPrint;

	[AccessedThroughProperty("btnPrintDispatchNew")]
	private Button _btnPrintDispatchNew;

	[AccessedThroughProperty("btnPrintDispatch")]
	private Button _btnPrintDispatch;

	[AccessedThroughProperty("ChkProductPicture")]
	private CheckBox _ChkProductPicture;

	[AccessedThroughProperty("chkProductPrice")]
	private CheckBox _chkProductPrice;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lblDispatchNo")]
	private Label _lblDispatchNo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("dtpDispatchDate")]
	private DateTimePicker _dtpDispatchDate;

	[AccessedThroughProperty("lblCustomer")]
	private Label _lblCustomer;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("lblDispatchDate")]
	private Label _lblDispatchDate;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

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

	[AccessedThroughProperty("cboOrder")]
	private MultiColumnCombo _cboOrder;

	[AccessedThroughProperty("chkOrderHistory")]
	private CheckBox _chkOrderHistory;

	[AccessedThroughProperty("btnExportDispatch")]
	private Button _btnExportDispatch;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("btnSearc")]
	private Button _btnSearc;

	[AccessedThroughProperty("lblCustomerNo")]
	private Label _lblCustomerNo;

	private NameValueCollection mobjControlList;

	private DispatchAdvanceOrder mobjModel;

	private string strDeletedIds;

	private int intPkId;

	private int Mode;

	private DataTable dtOrder;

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

	internal virtual TabControl TabDispatchOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDispatchOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabDispatchOrder_Selecting;
			if (_TabDispatchOrder != null)
			{
				_TabDispatchOrder.Selecting -= value2;
			}
			_TabDispatchOrder = value;
			if (_TabDispatchOrder != null)
			{
				_TabDispatchOrder.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgDispatchOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgDispatchOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgDispatchOrder = value;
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

	internal virtual CheckBox chkDispatchStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDispatchStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDispatchStatus = value;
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

	internal virtual CheckBox chkDispatchAllOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDispatchAllOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDispatchAllOrder_CheckedChanged;
			if (_chkDispatchAllOrder != null)
			{
				_chkDispatchAllOrder.CheckedChanged -= value2;
			}
			_chkDispatchAllOrder = value;
			if (_chkDispatchAllOrder != null)
			{
				_chkDispatchAllOrder.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOrders = value;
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

	internal virtual Button btnPrintDispatchNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintDispatchNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnPrintDispatchNew = value;
		}
	}

	internal virtual Button btnPrintDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintDispatch_Click;
			if (_btnPrintDispatch != null)
			{
				_btnPrintDispatch.Click -= value2;
			}
			_btnPrintDispatch = value;
			if (_btnPrintDispatch != null)
			{
				_btnPrintDispatch.Click += value2;
			}
		}
	}

	internal virtual CheckBox ChkProductPicture
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkProductPicture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkProductPicture = value;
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

	internal virtual Label lblDispatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchNo = value;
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

	internal virtual DateTimePicker dtpDispatchDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDispatchDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDispatchDate = value;
		}
	}

	internal virtual Label lblCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomer = value;
		}
	}

	internal virtual TextBox txtRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRefNo = value;
		}
	}

	internal virtual Label lblDispatchDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDispatchDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDispatchDate = value;
		}
	}

	internal virtual Label lblRefNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRefNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRefNo = value;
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
			EventHandler value2 = grdAllRecord_SelectionChanged;
			EventHandler value3 = grdAllRecord_DoubleClick;
			KeyEventHandler value4 = grdAllRecord_KeyDown;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.SelectionChanged -= value2;
				_grdAllRecord.DoubleClick -= value3;
				_grdAllRecord.KeyDown -= value4;
			}
			_grdAllRecord = value;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.SelectionChanged += value2;
				_grdAllRecord.DoubleClick += value3;
				_grdAllRecord.KeyDown += value4;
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
			_chkAllDates = value;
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

	internal virtual MultiColumnCombo cboOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboOrder_LostFocus;
			if (_cboOrder != null)
			{
				_cboOrder.LostFocus -= value2;
			}
			_cboOrder = value;
			if (_cboOrder != null)
			{
				_cboOrder.LostFocus += value2;
			}
		}
	}

	internal virtual CheckBox chkOrderHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOrderHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkOrderHistory_CheckedChanged;
			if (_chkOrderHistory != null)
			{
				_chkOrderHistory.CheckedChanged -= value2;
			}
			_chkOrderHistory = value;
			if (_chkOrderHistory != null)
			{
				_chkOrderHistory.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnExportDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExportDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExportDispatch_Click;
			if (_btnExportDispatch != null)
			{
				_btnExportDispatch.Click -= value2;
			}
			_btnExportDispatch = value;
			if (_btnExportDispatch != null)
			{
				_btnExportDispatch.Click += value2;
			}
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlCustomerCode.Customer obj = UiCtrlCustomerCode1_GetCustomer;
			if (_UiCtrlCustomerCode1 != null)
			{
				_UiCtrlCustomerCode1.GetCustomer -= obj;
			}
			_UiCtrlCustomerCode1 = value;
			if (_UiCtrlCustomerCode1 != null)
			{
				_UiCtrlCustomerCode1.GetCustomer += obj;
			}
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
			EventHandler value2 = btnHelp_Click;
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

	internal virtual uiCtrlCustomerCode txtCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerCode = value;
		}
	}

	internal virtual Button btnSearc
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearc_Click;
			if (_btnSearc != null)
			{
				_btnSearc.Click -= value2;
			}
			_btnSearc = value;
			if (_btnSearc != null)
			{
				_btnSearc.Click += value2;
			}
		}
	}

	internal virtual Label lblCustomerNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerNo = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDispatchAdvanceOrder()
	{
		base.Activated += frmDispatchAdvanceOrder_Activated;
		base.KeyDown += frmDispatchAdvanceOrder_KeyDown;
		base.Load += frmDispatchAdvanceOrder_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDispatchAdvanceOrder));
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
		this.TabDispatchOrder = new System.Windows.Forms.TabControl();
		this.TabPgDispatchOrder = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkDispatchStatus = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdDtlRecord = new Janus.Windows.GridEX.GridEX();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.btnExportDispatch = new System.Windows.Forms.Button();
		this.chkOrderHistory = new System.Windows.Forms.CheckBox();
		this.cboOrder = new Janus.Windows.GridEX.EditControls.MultiColumnCombo();
		this.chkDispatchAllOrder = new System.Windows.Forms.CheckBox();
		this.lblOrders = new System.Windows.Forms.Label();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.btnPrintDispatchNew = new System.Windows.Forms.Button();
		this.btnPrintDispatch = new System.Windows.Forms.Button();
		this.ChkProductPicture = new System.Windows.Forms.CheckBox();
		this.chkProductPrice = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lblDispatchNo = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.dtpDispatchDate = new System.Windows.Forms.DateTimePicker();
		this.lblCustomer = new System.Windows.Forms.Label();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.lblDispatchDate = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.tabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.grdAllRecord = new Janus.Windows.GridEX.GridEX();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.grpAllDates = new System.Windows.Forms.GroupBox();
		this.chkAllDates = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpEnd = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFirst = new System.Windows.Forms.DateTimePicker();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.btnSearc = new System.Windows.Forms.Button();
		this.UiCtrlScreenLock1 = new Candela.uiCtrlScreenLock();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
		this.UiCtrlGridBarRecord = new Candela.uiCtrlGridBar();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.lblCustomerNo = new System.Windows.Forms.Label();
		this.Panel1.SuspendLayout();
		this.TabDispatchOrder.SuspendLayout();
		this.TabPgDispatchOrder.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecord).BeginInit();
		this.gboxProduct.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.cboOrder).BeginInit();
		this.grpPrint.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.tabPgRecords.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).BeginInit();
		this.GroupBox15.SuspendLayout();
		this.grpAllDates.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.UiCtrlScreenLock1);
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 694);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(963, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnSave.TabIndex = 5;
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
		this.TabDispatchOrder.Controls.Add(this.TabPgDispatchOrder);
		this.TabDispatchOrder.Controls.Add(this.tabPgRecords);
		this.TabDispatchOrder.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TabControl tabDispatchOrder = this.TabDispatchOrder;
		location = new System.Drawing.Point(0, 0);
		tabDispatchOrder.Location = location;
		System.Windows.Forms.TabControl tabDispatchOrder2 = this.TabDispatchOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabDispatchOrder2.Margin = margin;
		this.TabDispatchOrder.Name = "TabDispatchOrder";
		System.Windows.Forms.TabControl tabDispatchOrder3 = this.TabDispatchOrder;
		location = new System.Drawing.Point(0, 0);
		tabDispatchOrder3.Padding = location;
		this.TabDispatchOrder.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDispatchOrder4 = this.TabDispatchOrder;
		size = new System.Drawing.Size(1028, 744);
		tabDispatchOrder4.Size = size;
		this.TabDispatchOrder.TabIndex = 0;
		this.TabPgDispatchOrder.Controls.Add(this.GroupBox3);
		this.TabPgDispatchOrder.Controls.Add(this.GroupBox2);
		this.TabPgDispatchOrder.Controls.Add(this.gboxProduct);
		this.TabPgDispatchOrder.Controls.Add(this.grpPrint);
		this.TabPgDispatchOrder.Controls.Add(this.GroupBox4);
		this.TabPgDispatchOrder.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgDispatchOrder = this.TabPgDispatchOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgDispatchOrder.Location = location;
		System.Windows.Forms.TabPage tabPgDispatchOrder2 = this.TabPgDispatchOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabPgDispatchOrder2.Margin = margin;
		this.TabPgDispatchOrder.Name = "TabPgDispatchOrder";
		System.Windows.Forms.TabPage tabPgDispatchOrder3 = this.TabPgDispatchOrder;
		size = new System.Drawing.Size(1020, 718);
		tabPgDispatchOrder3.Size = size;
		this.TabPgDispatchOrder.TabIndex = 0;
		this.TabPgDispatchOrder.Text = "Dispatch Advance Order";
		this.TabPgDispatchOrder.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.chkDispatchStatus);
		this.GroupBox3.Controls.Add(this.chkProductDetail);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(854, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(154, 72);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkDispatchStatus;
		location = new System.Drawing.Point(6, 43);
		checkBox.Location = location;
		this.chkDispatchStatus.Name = "chkDispatchStatus";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDispatchStatus;
		size = new System.Drawing.Size(141, 18);
		checkBox2.Size = size;
		this.chkDispatchStatus.TabIndex = 1;
		this.chkDispatchStatus.Text = "Close Dispatch Status";
		this.chkDispatchStatus.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductDetail;
		location = new System.Drawing.Point(6, 20);
		checkBox3.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductDetail;
		size = new System.Drawing.Size(142, 17);
		checkBox4.Size = size;
		this.chkProductDetail.TabIndex = 0;
		this.chkProductDetail.Text = "Show Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdDtlRecord);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(12, 181);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(996, 485);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 5;
		this.GroupBox2.TabStop = false;
		this.grdDtlRecord.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdDtlRecord.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecord.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdDtlRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDtlRecord.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDtlRecord;
		location = new System.Drawing.Point(8, 41);
		gridEX.Location = location;
		this.grdDtlRecord.Name = "grdDtlRecord";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDtlRecord;
		size = new System.Drawing.Size(982, 438);
		gridEX2.Size = size;
		this.grdDtlRecord.TabIndex = 1;
		this.grdDtlRecord.Tag = "NotSearchScreen";
		this.grdDtlRecord.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
		this.gboxProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.gboxProduct.Controls.Add(this.btnExportDispatch);
		this.gboxProduct.Controls.Add(this.chkOrderHistory);
		this.gboxProduct.Controls.Add(this.cboOrder);
		this.gboxProduct.Controls.Add(this.chkDispatchAllOrder);
		this.gboxProduct.Controls.Add(this.lblOrders);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.gboxProduct;
		location = new System.Drawing.Point(12, 107);
		groupBox5.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox6 = this.gboxProduct;
		size = new System.Drawing.Size(677, 68);
		groupBox6.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		this.btnExportDispatch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button21 = this.btnExportDispatch;
		location = new System.Drawing.Point(610, 14);
		button21.Location = location;
		this.btnExportDispatch.Name = "btnExportDispatch";
		System.Windows.Forms.Button button22 = this.btnExportDispatch;
		size = new System.Drawing.Size(61, 48);
		button22.Size = size;
		this.btnExportDispatch.TabIndex = 4;
		this.btnExportDispatch.Tag = "";
		this.btnExportDispatch.Text = " Export Dispatch";
		this.btnExportDispatch.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkOrderHistory;
		location = new System.Drawing.Point(361, 41);
		checkBox5.Location = location;
		this.chkOrderHistory.Name = "chkOrderHistory";
		System.Windows.Forms.CheckBox checkBox6 = this.chkOrderHistory;
		size = new System.Drawing.Size(122, 18);
		checkBox6.Size = size;
		this.chkOrderHistory.TabIndex = 3;
		this.chkOrderHistory.Text = "Show Order History";
		this.chkOrderHistory.UseVisualStyleBackColor = true;
		gridEXLayout.LayoutString = resources.GetString("cboOrder_DesignTimeLayout.LayoutString");
		this.cboOrder.DesignTimeLayout = gridEXLayout;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo = this.cboOrder;
		location = new System.Drawing.Point(102, 17);
		multiColumnCombo.Location = location;
		this.cboOrder.Name = "cboOrder";
		this.cboOrder.SelectedIndex = -1;
		this.cboOrder.SelectedItem = null;
		Janus.Windows.GridEX.EditControls.MultiColumnCombo multiColumnCombo2 = this.cboOrder;
		size = new System.Drawing.Size(246, 20);
		multiColumnCombo2.Size = size;
		this.cboOrder.TabIndex = 1;
		this.cboOrder.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
		this.chkDispatchAllOrder.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkDispatchAllOrder;
		location = new System.Drawing.Point(361, 19);
		checkBox7.Location = location;
		this.chkDispatchAllOrder.Name = "chkDispatchAllOrder";
		System.Windows.Forms.CheckBox checkBox8 = this.chkDispatchAllOrder;
		size = new System.Drawing.Size(122, 17);
		checkBox8.Size = size;
		this.chkDispatchAllOrder.TabIndex = 2;
		this.chkDispatchAllOrder.Text = "Dispatch All Order(s)";
		this.chkDispatchAllOrder.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblOrders;
		location = new System.Drawing.Point(6, 20);
		label.Location = location;
		this.lblOrders.Name = "lblOrders";
		System.Windows.Forms.Label label2 = this.lblOrders;
		size = new System.Drawing.Size(91, 15);
		label2.Size = size;
		this.lblOrders.TabIndex = 0;
		this.lblOrders.Text = "Advance Order(s)";
		this.grpPrint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpPrint.Controls.Add(this.btnPrintDispatchNew);
		this.grpPrint.Controls.Add(this.btnPrintDispatch);
		this.grpPrint.Controls.Add(this.ChkProductPicture);
		this.grpPrint.Controls.Add(this.chkProductPrice);
		this.grpPrint.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrint;
		location = new System.Drawing.Point(695, 84);
		groupBox7.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrint;
		size = new System.Drawing.Size(313, 91);
		groupBox8.Size = size;
		this.grpPrint.TabIndex = 4;
		this.grpPrint.TabStop = false;
		System.Windows.Forms.Button button23 = this.btnPrintDispatchNew;
		location = new System.Drawing.Point(219, 26);
		button23.Location = location;
		this.btnPrintDispatchNew.Name = "btnPrintDispatchNew";
		System.Windows.Forms.Button button24 = this.btnPrintDispatchNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnPrintDispatchNew.TabIndex = 3;
		this.btnPrintDispatchNew.Tag = "HideText";
		this.btnPrintDispatchNew.Text = " ";
		this.btnPrintDispatchNew.UseVisualStyleBackColor = true;
		this.btnPrintDispatchNew.Visible = false;
		System.Windows.Forms.Button button25 = this.btnPrintDispatch;
		location = new System.Drawing.Point(165, 26);
		button25.Location = location;
		this.btnPrintDispatch.Name = "btnPrintDispatch";
		System.Windows.Forms.Button button26 = this.btnPrintDispatch;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnPrintDispatch.TabIndex = 2;
		this.btnPrintDispatch.Tag = "HideText";
		this.btnPrintDispatch.Text = " ";
		this.btnPrintDispatch.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox chkProductPicture = this.ChkProductPicture;
		location = new System.Drawing.Point(10, 55);
		chkProductPicture.Location = location;
		this.ChkProductPicture.Name = "ChkProductPicture";
		System.Windows.Forms.CheckBox chkProductPicture2 = this.ChkProductPicture;
		size = new System.Drawing.Size(152, 19);
		chkProductPicture2.Size = size;
		this.ChkProductPicture.TabIndex = 1;
		this.ChkProductPicture.Text = "Print Product Picture";
		this.ChkProductPicture.UseVisualStyleBackColor = true;
		this.ChkProductPicture.Visible = false;
		System.Windows.Forms.CheckBox checkBox9 = this.chkProductPrice;
		location = new System.Drawing.Point(10, 26);
		checkBox9.Location = location;
		this.chkProductPrice.Name = "chkProductPrice";
		System.Windows.Forms.CheckBox checkBox10 = this.chkProductPrice;
		size = new System.Drawing.Size(149, 19);
		checkBox10.Size = size;
		this.chkProductPrice.TabIndex = 0;
		this.chkProductPrice.Text = "Print Product Price";
		this.chkProductPrice.UseVisualStyleBackColor = true;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.lblDispatchNo);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(695, 6);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(153, 71);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Dispatch No.";
		System.Windows.Forms.Label label3 = this.lblDispatchNo;
		location = new System.Drawing.Point(7, 32);
		label3.Location = location;
		this.lblDispatchNo.Name = "lblDispatchNo";
		System.Windows.Forms.Label label4 = this.lblDispatchNo;
		size = new System.Drawing.Size(140, 17);
		label4.Size = size;
		this.lblDispatchNo.TabIndex = 0;
		this.lblDispatchNo.Text = "0";
		this.lblDispatchNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.UiCtrlCustomerCode1);
		this.GroupBox1.Controls.Add(this.lblAddress);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.dtpDispatchDate);
		this.GroupBox1.Controls.Add(this.lblCustomer);
		this.GroupBox1.Controls.Add(this.txtRefNo);
		this.GroupBox1.Controls.Add(this.lblDispatchDate);
		this.GroupBox1.Controls.Add(this.lblRefNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(12, 6);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(677, 94);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.btnHelp.ImageKey = "Help.ico";
		System.Windows.Forms.Button button27 = this.btnHelp;
		location = new System.Drawing.Point(224, 17);
		button27.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button28 = this.btnHelp;
		size = new System.Drawing.Size(19, 20);
		button28.Size = size;
		this.btnHelp.TabIndex = 13;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtName;
		location = new System.Drawing.Point(245, 17);
		textBox.Location = location;
		this.txtName.Name = "txtName";
		this.txtName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtName;
		size = new System.Drawing.Size(146, 20);
		textBox2.Size = size;
		this.txtName.TabIndex = 12;
		System.Windows.Forms.Label label5 = this.lblAddress;
		location = new System.Drawing.Point(396, 48);
		label5.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label6 = this.lblAddress;
		size = new System.Drawing.Size(61, 16);
		label6.Size = size;
		this.lblAddress.TabIndex = 6;
		this.lblAddress.Text = "Comments";
		System.Windows.Forms.TextBox textBox3 = this.txtComments;
		location = new System.Drawing.Point(460, 46);
		textBox3.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox4 = this.txtComments;
		size = new System.Drawing.Size(213, 39);
		textBox4.Size = size;
		this.txtComments.TabIndex = 7;
		this.dtpDispatchDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpDispatchDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDispatchDate;
		location = new System.Drawing.Point(102, 46);
		dateTimePicker.Location = location;
		this.dtpDispatchDate.Name = "dtpDispatchDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDispatchDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker2.Size = size;
		this.dtpDispatchDate.TabIndex = 3;
		System.Windows.Forms.Label label7 = this.lblCustomer;
		location = new System.Drawing.Point(6, 22);
		label7.Location = location;
		this.lblCustomer.Name = "lblCustomer";
		System.Windows.Forms.Label label8 = this.lblCustomer;
		size = new System.Drawing.Size(77, 15);
		label8.Size = size;
		this.lblCustomer.TabIndex = 0;
		this.lblCustomer.Text = "Customer";
		System.Windows.Forms.TextBox textBox5 = this.txtRefNo;
		location = new System.Drawing.Point(460, 19);
		textBox5.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		System.Windows.Forms.TextBox textBox6 = this.txtRefNo;
		size = new System.Drawing.Size(213, 20);
		textBox6.Size = size;
		this.txtRefNo.TabIndex = 5;
		this.txtRefNo.Tag = "";
		System.Windows.Forms.Label label9 = this.lblDispatchDate;
		location = new System.Drawing.Point(6, 49);
		label9.Location = location;
		this.lblDispatchDate.Name = "lblDispatchDate";
		System.Windows.Forms.Label label10 = this.lblDispatchDate;
		size = new System.Drawing.Size(77, 15);
		label10.Size = size;
		this.lblDispatchDate.TabIndex = 2;
		this.lblDispatchDate.Text = "Dispatch Date";
		System.Windows.Forms.Label label11 = this.lblRefNo;
		location = new System.Drawing.Point(396, 22);
		label11.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label12 = this.lblRefNo;
		size = new System.Drawing.Size(61, 15);
		label12.Size = size;
		this.lblRefNo.TabIndex = 4;
		this.lblRefNo.Text = "Ref No.";
		this.tabPgRecords.Controls.Add(this.GroupBox17);
		this.tabPgRecords.Controls.Add(this.GroupBox15);
		System.Windows.Forms.TabPage tabPage = this.tabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabPgRecords.Name = "tabPgRecords";
		System.Windows.Forms.TabPage tabPage2 = this.tabPgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabPgRecords;
		size = new System.Drawing.Size(1020, 718);
		tabPage3.Size = size;
		this.tabPgRecords.TabIndex = 1;
		this.tabPgRecords.Text = "Records";
		this.tabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox17.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox17.Controls.Add(this.grdAllRecord);
		this.GroupBox17.Controls.Add(this.UiCtrlGridBarRecord);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox17;
		location = new System.Drawing.Point(7, 95);
		groupBox13.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox17;
		size = new System.Drawing.Size(1006, 573);
		groupBox14.Size = size;
		this.GroupBox17.TabIndex = 7;
		this.GroupBox17.TabStop = false;
		this.grdAllRecord.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecord.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecord.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdAllRecord.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecord;
		location = new System.Drawing.Point(6, 50);
		gridEX3.Location = location;
		this.grdAllRecord.Name = "grdAllRecord";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecord;
		size = new System.Drawing.Size(994, 518);
		gridEX4.Size = size;
		this.grdAllRecord.TabIndex = 1;
		this.GroupBox15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox15.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox15.Controls.Add(this.btnSearc);
		this.GroupBox15.Controls.Add(this.GroupBox9);
		this.GroupBox15.Controls.Add(this.grpAllDates);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox15;
		location = new System.Drawing.Point(7, 7);
		groupBox15.Location = location;
		this.GroupBox15.Name = "GroupBox15";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox15;
		size = new System.Drawing.Size(1006, 83);
		groupBox16.Size = size;
		this.GroupBox15.TabIndex = 6;
		this.GroupBox15.TabStop = false;
		this.grpAllDates.BackColor = System.Drawing.SystemColors.Control;
		this.grpAllDates.Controls.Add(this.chkAllDates);
		this.grpAllDates.Controls.Add(this.Label3);
		this.grpAllDates.Controls.Add(this.Label2);
		this.grpAllDates.Controls.Add(this.dtpEnd);
		this.grpAllDates.Controls.Add(this.Label1);
		this.grpAllDates.Controls.Add(this.dtpFirst);
		System.Windows.Forms.GroupBox groupBox17 = this.grpAllDates;
		location = new System.Drawing.Point(6, 11);
		groupBox17.Location = location;
		this.grpAllDates.Name = "grpAllDates";
		System.Windows.Forms.GroupBox groupBox18 = this.grpAllDates;
		size = new System.Drawing.Size(265, 66);
		groupBox18.Size = size;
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
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(124, 34);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label14.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "_";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label2;
		location = new System.Drawing.Point(146, 18);
		label15.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label16 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label16.Size = size;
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
		System.Windows.Forms.Label label17 = this.Label1;
		location = new System.Drawing.Point(9, 18);
		label17.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label18 = this.Label1;
		size = new System.Drawing.Size(52, 13);
		label18.Size = size;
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
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.lblCustomerNo);
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox9;
		location = new System.Drawing.Point(289, 11);
		groupBox19.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox9;
		size = new System.Drawing.Size(159, 66);
		groupBox20.Size = size;
		this.GroupBox9.TabIndex = 3;
		this.GroupBox9.TabStop = false;
		System.Windows.Forms.Button button29 = this.btnSearc;
		location = new System.Drawing.Point(481, 25);
		button29.Location = location;
		this.btnSearc.Name = "btnSearc";
		System.Windows.Forms.Button button30 = this.btnSearc;
		size = new System.Drawing.Size(67, 45);
		button30.Size = size;
		this.btnSearc.TabIndex = 4;
		this.btnSearc.Text = "Search";
		this.btnSearc.UseVisualStyleBackColor = true;
		this.UiCtrlScreenLock1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlScreenLock1.FormName = Candela.uiCtrlScreenLock.EnumFormName.Sales;
		Candela.uiCtrlScreenLock uiCtrlScreenLock2 = this.UiCtrlScreenLock1;
		location = new System.Drawing.Point(903, 2);
		uiCtrlScreenLock2.Location = location;
		this.UiCtrlScreenLock1.Name = "UiCtrlScreenLock1";
		Candela.uiCtrlScreenLock uiCtrlScreenLock3 = this.UiCtrlScreenLock1;
		size = new System.Drawing.Size(54, 44);
		uiCtrlScreenLock3.Size = size;
		this.UiCtrlScreenLock1.TabIndex = 9;
		this.UiCtrlScreenLock1.Tag = "HideText";
		this.UiCtrlGridBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar obj = this.UiCtrlGridBar;
		location = new System.Drawing.Point(4, 10);
		obj.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdDtlRecord;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj2 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(987, 25);
		obj2.Size = size;
		this.UiCtrlGridBar.TabIndex = 0;
		this.UiCtrlGridBar.TabStop = false;
		this.UiCtrlCustomerCode1.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode1.Alternate_Card_No = null;
		this.UiCtrlCustomerCode1.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode2 = this.UiCtrlCustomerCode1;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		uiCtrlCustomerCode2.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Card_Status = false;
		this.UiCtrlCustomerCode1.CustomerAddress = null;
		this.UiCtrlCustomerCode1.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode1.CustomerID = 0;
		this.UiCtrlCustomerCode1.CustomerName = null;
		this.UiCtrlCustomerCode1.CustomerTypeID = 0;
		this.UiCtrlCustomerCode1.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode1.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode1.EnableSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode3 = this.UiCtrlCustomerCode1;
		System.DateTime expiryDate = new System.DateTime(0L);
		uiCtrlCustomerCode3.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode1.FilterByShopID = 0;
		this.UiCtrlCustomerCode1.HaveEndDate = false;
		this.UiCtrlCustomerCode1.HelpKeyPressed = false;
		this.UiCtrlCustomerCode1.isCreditAllow = false;
		this.UiCtrlCustomerCode1.IsHomeDelivery = false;
		this.UiCtrlCustomerCode1.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode4 = this.UiCtrlCustomerCode1;
		location = new System.Drawing.Point(103, 17);
		uiCtrlCustomerCode4.Location = location;
		this.UiCtrlCustomerCode1.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode1.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode1.Mobile_Network = 0;
		this.UiCtrlCustomerCode1.MobilePhone = null;
		this.UiCtrlCustomerCode1.Name = "UiCtrlCustomerCode1";
		this.UiCtrlCustomerCode1.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode1.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode1.Pin_Code = null;
		this.UiCtrlCustomerCode1.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode1.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode1.ShowAddCustomer = true;
		this.UiCtrlCustomerCode1.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode1.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode5 = this.UiCtrlCustomerCode1;
		size = new System.Drawing.Size(122, 20);
		uiCtrlCustomerCode5.Size = size;
		this.UiCtrlCustomerCode1.TabIndex = 11;
		this.UiCtrlCustomerCode1.Tag = "";
		this.UiCtrlCustomerCode1.ValidateByIds = false;
		this.UiCtrlGridBarRecord.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBarRecord = this.UiCtrlGridBarRecord;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBarRecord.Location = location;
		this.UiCtrlGridBarRecord.MyGrid = this.grdAllRecord;
		this.UiCtrlGridBarRecord.Name = "UiCtrlGridBarRecord";
		Candela.uiCtrlGridBar uiCtrlGridBarRecord2 = this.UiCtrlGridBarRecord;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBarRecord2.Size = size;
		this.UiCtrlGridBarRecord.TabIndex = 0;
		this.txtCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomerCode.Alternate_Card_No = null;
		this.txtCustomerCode.ApplyCustomerTypeSecurity = false;
		card_Cash_Discount = (this.txtCustomerCode.Card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 }));
		card_Cash_Discount = (this.txtCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Card_Status = false;
		this.txtCustomerCode.CustomerAddress = null;
		this.txtCustomerCode.CustomerCreditLimit = 0L;
		this.txtCustomerCode.CustomerID = 0;
		this.txtCustomerCode.CustomerName = null;
		this.txtCustomerCode.CustomerTypeID = 0;
		this.txtCustomerCode.DiscountPercentage = 0.0;
		this.txtCustomerCode.EnableCustomerCardSecurity = false;
		this.txtCustomerCode.EnableSecurity = false;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomerCode;
		expiryDate = new System.DateTime(0L);
		obj3.ExpiryDate = expiryDate;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsHomeDelivery = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj4 = this.txtCustomerCode;
		location = new System.Drawing.Point(8, 36);
		obj4.Location = location;
		this.txtCustomerCode.MAKCustomer_discount = 0.0;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.Mobile_Network = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		this.txtCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj5 = this.txtCustomerCode;
		size = new System.Drawing.Size(144, 20);
		obj5.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		System.Windows.Forms.Label label19 = this.lblCustomerNo;
		location = new System.Drawing.Point(5, 18);
		label19.Location = location;
		this.lblCustomerNo.Name = "lblCustomerNo";
		System.Windows.Forms.Label label20 = this.lblCustomerNo;
		size = new System.Drawing.Size(79, 13);
		label20.Size = size;
		this.lblCustomerNo.TabIndex = 5;
		this.lblCustomerNo.Text = "Customer No";
		this.AccessibleDescription = "";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.AutoSize = true;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDispatchOrder);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmDispatchAdvanceOrder";
		this.Text = "Dispatch Advance Order";
		this.Panel1.ResumeLayout(false);
		this.TabDispatchOrder.ResumeLayout(false);
		this.TabPgDispatchOrder.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecord).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.cboOrder).EndInit();
		this.grpPrint.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.tabPgRecords.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).EndInit();
		this.GroupBox15.ResumeLayout(false);
		this.grpAllDates.ResumeLayout(false);
		this.grpAllDates.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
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
			rootTable.Columns[6].Visible = false;
			rootTable.Columns[6].FormatString = "";
			rootTable.Columns[13].Visible = false;
			rootTable.Columns[14].Visible = false;
			rootTable.Columns[1].Width = 160;
			rootTable.Columns[3].Width = 150;
			rootTable.Columns[3].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			rootTable.Columns[4].Width = 80;
			rootTable.Columns[4].FormatString = "";
			rootTable.Columns[4].TextAlignment = TextAlignment.Far;
			rootTable.Columns[9].FormatString = "";
			rootTable.Columns[5].Width = 70;
			rootTable.Columns[5].FormatString = "";
			rootTable.Columns[7].Width = 220;
			rootTable.Columns[9].Width = 60;
			rootTable.Columns[10].Width = 80;
			rootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[11].Width = 100;
			rootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[12].Width = 50;
			rootTable.TotalRow = InheritableBoolean.False;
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
				btnExportDispatch.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
				TabDispatchOrder.SelectedTab = TabPgDispatchOrder;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
				grpPrint.Enabled = true;
				btnExportDispatch.Enabled = true;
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
					UiCtrlGridBarRecord.btnCSV.Enabled = false;
					UiCtrlGridBar.btnExport.Enabled = false;
					UiCtrlGridBar.btnCSV.Enabled = false;
				}
				else
				{
					UiCtrlGridBarRecord.btnExport.Enabled = true;
					UiCtrlGridBarRecord.btnCSV.Enabled = true;
					UiCtrlGridBar.btnExport.Enabled = true;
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
				UiCtrlGridBarRecord.btnCSV.Enabled = false;
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBarRecord.btnExport.Enabled = true;
				UiCtrlGridBarRecord.btnCSV.Enabled = true;
				UiCtrlGridBar.btnExport.Enabled = true;
				UiCtrlGridBar.btnCSV.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBarRecord.btnPrint.Enabled = false;
				UiCtrlGridBar.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBarRecord.btnPrint.Enabled = true;
				UiCtrlGridBar.btnPrint.Enabled = true;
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
				if (TabDispatchOrder.SelectedIndex == 0)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new DispatchAdvanceOrderDAL().Deleted(mobjModel))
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
				txtRefNo.Focus();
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
			mobjModel = new DispatchAdvanceOrder();
			DispatchAdvanceOrder dispatchAdvanceOrder = mobjModel;
			if (Mode == 0)
			{
				dispatchAdvanceOrder.DispatchNo = checked((int)Math.Round(DispatchAdvanceOrderDAL.GetDispatchNo()));
			}
			else
			{
				dispatchAdvanceOrder.DispatchNo = Convert.ToInt32(lblDispatchNo.Text);
				dispatchAdvanceOrder.DispatchID = intPkId;
			}
			dispatchAdvanceOrder.DispatchDate = Conversions.ToDate(Conversions.ToString(dtpDispatchDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			dispatchAdvanceOrder.MemberID = UiCtrlCustomerCode1.CustomerID;
			dispatchAdvanceOrder.MemberShopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
			if (chkDispatchAllOrder.Checked)
			{
				dispatchAdvanceOrder.orderID = 0;
			}
			else
			{
				dispatchAdvanceOrder.orderID = Convert.ToInt32(cboOrder.Text);
			}
			dispatchAdvanceOrder.RefNo = txtRefNo.Text;
			dispatchAdvanceOrder.Comments = txtComments.Text;
			dispatchAdvanceOrder.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			dispatchAdvanceOrder.Status = chkDispatchStatus.Checked;
			if ((Mode == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIds, "", TextCompare: false) != 0))
			{
				dispatchAdvanceOrder.DeleteIds = strDeletedIds;
			}
			dispatchAdvanceOrder.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			dispatchAdvanceOrder.ActivityLog.ScreenTitle = TabPgDispatchOrder.Text;
			dispatchAdvanceOrder.ActivityLog.LogGroup = "Shop Activities";
			dispatchAdvanceOrder.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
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
			dispatchAdvanceOrder = null;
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
			text = " Where (tblDispatchOrder.shop_id='" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "')";
			if (!chkAllDates.Checked)
			{
				text = text + " And tblDispatchOrder.dispatch_date >= '" + dtpFirst.Value.Date.ToString("yyyy-MM-dd") + " 12:00 AM' And tblDispatchOrder.dispatch_date <= '" + dtpEnd.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM'";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerCode.Text, "", TextCompare: false) != 0)
			{
				text = text + " And (tblDispatchOrder.Member_ID=" + Conversions.ToString(txtCustomerCode.CustomerID) + ")";
			}
			DataTable all = new DispatchAdvanceOrderDAL().GetAll(text);
			grdAllRecord.DataSource = all;
			grdAllRecord.RetrieveStructure();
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
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | ((Mode == global::Utility.Utility.EnumDataMode.Edit) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)))
			{
				if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					result = false;
					return result;
				}
				if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerValidation"));
					UiCtrlCustomerCode1.txtCustomerCode.Focus();
					result = false;
					return result;
				}
				if (grdDtlRecord.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					if (cboOrder.Enabled)
					{
						cboOrder.Focus();
					}
					result = false;
					return result;
				}
				if (Conversion.Val(grdDtlRecord.GetTotalRow().Cells[11].Text) <= 0.0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyZeroValidation"));
					grdDtlRecord.Focus();
					grdDtlRecord.Row = 0;
					grdDtlRecord.Col = 11;
					result = false;
					return result;
				}
				if ((Mode == global::Utility.Utility.EnumDataMode.Edit && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecord.GetValue(12).ToString(), "Close", TextCompare: false) == 0 && chkDispatchStatus.Checked) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntUpdClosedDispatch"));
					result = false;
					return result;
				}
				if (!chkDispatchAllOrder.Checked & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboOrder.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntUpdClosedDispatch"));
					result = false;
					return result;
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetValue(12), "Close", TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntDelClosedDispatch"));
					result = false;
					return result;
				}
				if (chkDispatchAllOrder.Checked)
				{
					MessageBoxButtons messageBoxButtons = (MessageBoxButtons)ModUtlGlobalFunctions.ShowConfirmationMessage("Dispatch without order, therefore so no orders are Open. Do you want to continue", MessageBoxDefaultButton.Button2);
					if (messageBoxButtons == (MessageBoxButtons)7)
					{
						result = false;
						return result;
					}
				}
				result = new DispatchAdvanceOrderDAL().IsValidateForDelete(mobjModel);
				return result;
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
			strDeletedIds = string.Empty;
			grdDtlRecord.DataSource = null;
			UiCtrlCustomerCode1.txtCustomerCode.Text = string.Empty;
			txtName.Text = string.Empty;
			txtRefNo.Text = string.Empty;
			txtComments.Text = string.Empty;
			lblDispatchNo.Text = string.Empty;
			dtpDispatchDate.Value = CBOCollectionDAL.GetServerDateTime();
			UiCtrlCustomerCode1.btnAddCustomer.Enabled = false;
			chkDispatchStatus.Checked = false;
			chkDispatchAllOrder.Checked = false;
			chkOrderHistory.Checked = false;
			cboOrder.Enabled = true;
			cboOrder.Text = ModUtlVariables.gstrComboZeroIndexString;
			chkDispatchAllOrder.Enabled = true;
			chkOrderHistory.Enabled = true;
			gboxProduct.Enabled = true;
			UiCtrlCustomerCode1.txtCustomerCode.Focus();
			GetDetailRecords();
			GetOrder();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			if (TabDispatchOrder.SelectedIndex != 0)
			{
				TabDispatchOrder.SelectTab(0);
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
					if (dialogResult == DialogResult.Yes && new DispatchAdvanceOrderDAL().Add(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[2].Value, mobjModel.DispatchID, TextCompare: false))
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
					txtRefNo.Focus();
				}
				else
				{
					txtRefNo.Focus();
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
		btnPrintDispatch.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnPrintDispatch.ImageKey = "Print";
		btnPrintDispatchNew.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnPrintDispatchNew.ImageKey = "Print";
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
				if (TabDispatchOrder.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new DispatchAdvanceOrderDAL().Update(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[2].Value, mobjModel.DispatchID, TextCompare: false))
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
					txtRefNo.Focus();
				}
				else
				{
					txtRefNo.Focus();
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
		string result = default(string);
		return result;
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
			hashtable.Add("ReportPath", "\\Shop Activiites\\crptDispatchOrder.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@DispatchId", mobjModel.DispatchID);
			hashtable.Add("@ShopID", mobjModel.ShopID);
			hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
			hashtable.Add("IsShowPriceCLM", chkProductPrice.Checked);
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

	private void btnExportDispatch_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (Mode == 0)
				{
					return;
				}
				if (grdDtlRecord.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
					return;
				}
				if ((Mode == 1 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecord.GetValue(12).ToString(), "Close", TextCompare: false) == 0 && chkDispatchStatus.Checked) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgExportClosedDispatch"));
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("Exporting Dispatch Order", this);
				StringBuilder stringBuilder = new StringBuilder();
				DataTable dataTable = (DataTable)grdDtlRecord.DataSource;
				foreach (DataRow row in dataTable.Rows)
				{
					if ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Qty"])) > 0) | (row.RowState != DataRowState.Deleted))
					{
						string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT tblDefProducts.Product_code,tblDefLineItems.IsAssortmentEnabled IsSizeColor FROM tblDefLineItems INNER JOIN tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id WHERE tblDefProducts.product_id = ", row["Product_id"]));
						DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
						string value = ((!Conversions.ToBoolean(dataRow2["IsSizeColor"])) ? (dataRow2["Product_Code"].ToString() + "," + row["Qty"].ToString()) : (row["Product Code"].ToString() + "," + row["Qty"].ToString()));
						stringBuilder.AppendLine(value);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
					folderBrowserDialog.RootFolder = Environment.SpecialFolder.MyComputer;
					folderBrowserDialog.SelectedPath = Application.StartupPath + "\\Dispatch";
					folderBrowserDialog.Description = "Select Application Configeration Files Path";
					string selectedPath = default(string);
					if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
					{
						selectedPath = folderBrowserDialog.SelectedPath;
					}
					StreamWriter streamWriter;
					if (!File.Exists(selectedPath + "\\Dispatch\\Dispatch_" + lblDispatchNo.Text.Trim() + " .txt"))
					{
						MyProject.Computer.FileSystem.CreateDirectory(selectedPath + "\\Dispatch");
						streamWriter = new StreamWriter(selectedPath + "\\Dispatch\\Dispatch_" + lblDispatchNo.Text.Trim() + " .txt");
					}
					else
					{
						streamWriter = new StreamWriter(selectedPath + "\\Dispatch\\Dispatch_" + lblDispatchNo.Text.Trim() + " .txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.AutoFlush = true;
					streamWriter.Close();
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage("Dispatch Order exported complete at " + selectedPath + "\\Dispatch\\Dispatch_" + lblDispatchNo.Text.Trim() + " .txt");
				}
				bool flag = new DALReports().ExecuteQuery("Update tblDispatchOrder Set dispatch_status = 1 Where dispatch_id=" + Conversions.ToString(intPkId) + " And shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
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
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[2].Value, intPkId, TextCompare: false))
					{
						grdAllRecord.Row = num2;
						break;
					}
					num2 = (short)unchecked(num2 + 1);
				}
				ReSetControls(Conversions.ToString(0));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ModUtlGlobalFunctions.EndProgressBar(this);
				ProjectData.ClearProjectError();
			}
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

	private void btnPrintDispatch_Click(object sender, EventArgs e)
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

	private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (dtOrder != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboOrder.Text, "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboOrder.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0))
				{
					grdDtlRecord.DataSource = null;
				}
				DataRow dataRow = dtOrder.NewRow();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtOrder, "(member_id=" + Conversions.ToString(UiCtrlCustomerCode1.CustomerID) + ") and membershopid=" + Conversions.ToString(UiCtrlCustomerCode1.SelectedCustomerShopID) + " And shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "");
				cboOrder.DataSource = filterDataFromDataTable;
				ModUtlGlobalFunctions.ApplyMultiComboCaptions(Name, cboOrder.Name, cboOrder);
				cboOrder.Text = ModUtlVariables.gstrComboZeroIndexString;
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

	private void cboOrder_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboOrder.Text, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboOrder.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0)))
			{
				if (!Versioned.IsNumeric(cboOrder.Text))
				{
					cboOrder.Text = "";
				}
				else
				{
					GetDetailRecords();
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

	private void chkDispatchAllOrder_CheckedChanged(object sender, EventArgs e)
	{
		if (chkDispatchAllOrder.Checked)
		{
			if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerValidation"));
				UiCtrlCustomerCode1.txtCustomerCode.Focus();
			}
			else
			{
				cboOrder.Enabled = false;
				GetDetailRecords();
			}
		}
		else
		{
			cboOrder.Enabled = true;
			cboOrder.Focus();
			cboOrder.Text = ModUtlVariables.gstrComboZeroIndexString;
			grdDtlRecord.DataSource = null;
		}
	}

	private void chkOrderHistory_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GridEXTable rootTable = grdDtlRecord.RootTable;
			rootTable.Columns[8].Visible = chkOrderHistory.Checked;
			rootTable.Columns[9].Visible = chkOrderHistory.Checked;
			rootTable.Columns[10].Visible = chkOrderHistory.Checked;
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdDtlRecord.RootTable.Columns[4].Visible = chkProductDetail.Checked;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
			{
				grdDtlRecord.RootTable.Columns[5].Visible = chkProductDetail.Checked;
				grdDtlRecord.RootTable.Columns[6].Visible = chkProductDetail.Checked;
			}
			else
			{
				grdDtlRecord.RootTable.Columns[5].Visible = false;
				grdDtlRecord.RootTable.Columns[6].Visible = false;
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

	private void dtpFirst_LostFocus(object sender, EventArgs e)
	{
		if (!chkAllDates.Checked & (DateTime.Compare(dtpFirst.Value.Date, dtpEnd.Value.Date) < 0))
		{
			GetAllRecords();
		}
	}

	private void frmDispatchAdvanceOrder_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
				((MDIParent1)MdiParent).ddlShop.Visible = true;
				((MDIParent1)MdiParent).ddlShop.Focus();
				BeginInvoke(new MethodInvoker(Close));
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

	private void frmDispatchAdvanceOrder_KeyDown(object sender, KeyEventArgs e)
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
					if (TabDispatchOrder.SelectedIndex == 1)
					{
						TabDispatchOrder.SelectedTab = TabPgDispatchOrder;
					}
					else
					{
						ShowDetail();
					}
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.P))
			{
				FillModel();
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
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

	private void frmDispatchAdvanceOrder_Load(object sender, EventArgs e)
	{
		try
		{
			UiCtrlScreenLock1.Visible = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			ReSetControls();
			dtpFirst.Value = CBOCollectionDAL.GetServerDateTime();
			dtpEnd.Value = CBOCollectionDAL.GetServerDateTime();
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			GetAllRecords();
			btnHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\Help.ico");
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
			if (grdAllRecord.GetRow().RowType != RowType.FilterRow)
			{
				TabDispatchOrder.SelectedIndex = 0;
				ShowDetail();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecord_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return && grdAllRecord.GetRow().RowType != RowType.FilterRow)
			{
				ShowDetail();
				TabDispatchOrder.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecord_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabDispatchOrder.SelectedIndex == 2)
			{
				if (grdAllRecord.RecordCount == 0)
				{
					grdDtlRecord.DataSource = null;
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					ShowDetail();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecord_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			int columnIndex = 12;
			if (e.Column.Index == 11)
			{
				GridEX gridEX = grdDtlRecord;
				gridEX.SetValue(columnIndex, (double)Convert.ToInt16(RuntimeHelpers.GetObjectValue(gridEX.GetValue(11))) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(7))));
				gridEX = null;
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
			int num = 11;
			int columnIndex = 10;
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
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyMustLessEqlToBalanceQty"));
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

	private void TabDispatchOrder_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (e.TabPage == tabPgRecords)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else if (grdAllRecord.RecordCount == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else if (grdAllRecord.GetRow().RowType != RowType.FilterRow)
			{
				ShowDetail();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetDetailRecords(string Condition = "")
	{
		try
		{
			int num = Conversions.ToInteger(Interaction.IIf(Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(cboOrder.Value)), RuntimeHelpers.GetObjectValue(cboOrder.Value), 0));
			int orderSKUs = new DispatchAdvanceOrderDAL().GetOrderSKUs(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, UiCtrlCustomerCode1.CustomerID, UiCtrlCustomerCode1.SelectedCustomerShopID, num, chkDispatchAllOrder.Checked);
			if (orderSKUs <= 0)
			{
				if (num != 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOrderDispatchValidation"));
				}
				if (chkDispatchAllOrder.Checked)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAllOrderDispatchValidation"));
				}
				cboOrder.Text = "";
				grdDtlRecord.DataSource = null;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboOrder.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) != 0)
			{
				grdDtlRecord.ClearStructure();
			}
			if (grdDtlRecord.RecordCount > 0)
			{
				grdDtlRecord.MoveFirst();
			}
			DataTable dataTable = (chkDispatchAllOrder.Checked ? new DispatchAdvanceOrderDAL().GetDetail(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, orderSKUs, UiCtrlCustomerCode1.CustomerID, UiCtrlCustomerCode1.SelectedCustomerShopID, GetAllOrder: true) : new DispatchAdvanceOrderDAL().GetDetail(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, orderSKUs, num));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gstrSystemLanguage, global::Utility.Utility.EnumLanguagConstants.ENGL_US.ToString(), TextCompare: false) != 0 && dataTable.Rows.Count > 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				foreach (DataRow row in dataTable.Rows)
				{
					row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				}
			}
			DataTable dataTable2 = new DataTable();
			if (grdDtlRecord.RowCount == 0)
			{
				grdDtlRecord.DataSource = dataTable;
			}
			else
			{
				if (dataTable.Rows.Count == 0)
				{
					return;
				}
				dataTable2 = (DataTable)grdDtlRecord.DataSource;
				dataTable2.ImportRow(dataTable.Rows[0]);
				grdDtlRecord.DataSource = dataTable2;
			}
			grdDtlRecord.RetrieveStructure();
			ApplyDetailGridSettings();
			if (grdDtlRecord.RecordCount > 1)
			{
				grdDtlRecord.MoveLast();
			}
			grdDtlRecord.Focus();
			grdDtlRecord.Col = 11;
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
			rootTable.Columns[2].FormatString = "";
			rootTable.Columns[2].Visible = false;
			rootTable.Columns[8].FormatString = "";
			rootTable.Columns[8].Visible = chkOrderHistory.Checked;
			rootTable.Columns[8].TextAlignment = TextAlignment.Far;
			rootTable.Columns[9].FormatString = "";
			rootTable.Columns[9].Visible = chkOrderHistory.Checked;
			rootTable.Columns[9].TextAlignment = TextAlignment.Far;
			rootTable.Columns[10].FormatString = "";
			rootTable.Columns[10].Visible = chkOrderHistory.Checked;
			rootTable.Columns[10].TextAlignment = TextAlignment.Far;
			rootTable.Columns[4].Visible = chkProductDetail.Checked;
			rootTable.Columns[5].Visible = chkProductDetail.Checked;
			rootTable.Columns[6].Visible = chkProductDetail.Checked;
			rootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[3].Width = 130;
			rootTable.Columns[4].Width = 250;
			rootTable.Columns[5].Width = 80;
			rootTable.Columns[6].Width = 80;
			rootTable.Columns[7].Width = 80;
			rootTable.Columns[8].Width = 60;
			rootTable.Columns[9].Width = 75;
			rootTable.Columns[10].Width = 70;
			rootTable.Columns[11].Width = 50;
			rootTable.Columns[12].Width = 100;
			rootTable.Columns[1].Selectable = false;
			rootTable.Columns[3].Selectable = false;
			rootTable.Columns[4].Selectable = false;
			rootTable.Columns[6].Selectable = false;
			rootTable.Columns[5].Selectable = false;
			rootTable.Columns[12].Selectable = false;
			rootTable.Columns[7].Selectable = false;
			rootTable.Columns[8].Selectable = false;
			rootTable.Columns[9].Selectable = false;
			rootTable.Columns[10].Selectable = false;
			rootTable.Columns[11].Selectable = true;
			rootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[13].ButtonStyle = ButtonStyle.ButtonCell;
			rootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDtlRecord.Name, grdDtlRecord);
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

	private void GetOrder()
	{
		try
		{
			dtOrder = null;
			dtOrder = new DispatchAdvanceOrderDAL().GetOrder();
			DataRow dataRow = dtOrder.NewRow();
			cboOrder.DisplayMember = "order_no";
			cboOrder.ValueMember = "order_id";
			dataRow["order_id"] = 0;
			dataRow["order_no"] = ModUtlVariables.gstrComboZeroIndexString;
			dtOrder.Rows.InsertAt(dataRow, 0);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtOrder, "(member_id=" + Conversions.ToString(UiCtrlCustomerCode1.CustomerID) + " or order_id = 0) and membershopID=" + Conversions.ToString(UiCtrlCustomerCode1.SelectedCustomerShopID) + " And shop_id=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "");
			cboOrder.DataSource = filterDataFromDataTable;
			ModUtlGlobalFunctions.ApplyMultiComboCaptions(Name, cboOrder.Name, cboOrder);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillModelDetail(ref DispatchAdvanceOrder mObjModel, DataTable dtSet, string RowState)
	{
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			DispatchAdvanceOrder dispatchAdvanceOrder = mObjModel;
			foreach (DataRow row in dtSet.Rows)
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Qty"])) > 0)
				{
					dispatchAdvanceOrder.DODetail = new DispatchAdvanceOrderDetail();
					if (Mode == 1)
					{
						dispatchAdvanceOrder.DODetail.Dispatch_Detail_ID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["DispatchDetailID"])), 0, RuntimeHelpers.GetObjectValue(row["DispatchDetailID"])));
					}
					dispatchAdvanceOrder.DODetail.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
					dispatchAdvanceOrder.DODetail.Qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Qty"]));
					dispatchAdvanceOrder.DODetail.Price = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["R Price"]));
					dispatchAdvanceOrder.DODetail.shop_ID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					dispatchAdvanceOrder.DODetail.RowState = RowState;
					dispatchAdvanceOrder.DispatchAdvanceOrderDetail.Add(dispatchAdvanceOrder.DODetail);
				}
				else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Mode == 1, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreater(row["DispatchDetailID"], 0, TextCompare: false))))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dispatchAdvanceOrder.DeleteIds, string.Empty, TextCompare: false) == 0)
					{
						dispatchAdvanceOrder.DeleteIds = row["DispatchDetailID"].ToString();
					}
					else
					{
						dispatchAdvanceOrder.DeleteIds = dispatchAdvanceOrder.DeleteIds + "," + row["DispatchDetailID"].ToString();
					}
				}
			}
			dispatchAdvanceOrder = null;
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
			if (((DataTable)grdAllRecord.DataSource).Rows.Count == 0)
			{
				ReSetControls();
				return;
			}
			Mode = 1;
			if (grdAllRecord.GetRow() == null)
			{
				return;
			}
			if (grdAllRecord.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecord.Row = checked(grdAllRecord.Row - 1);
			}
			else if (grdAllRecord.GetRow().RowType != RowType.FilterRow)
			{
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(2).ToString()), 0, Convert.ToInt32(grdAllRecord.GetValue(2).ToString())));
				txtRefNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(5).ToString()), " ", grdAllRecord.GetValue(5).ToString()));
				txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(7).ToString()), " ", grdAllRecord.GetValue(7).ToString()));
				UiCtrlCustomerCode1.txtCustomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(8).ToString()), " ", grdAllRecord.GetValue(8).ToString()));
				UiCtrlCustomerCode1.CustomerID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(6))), 0, RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(6))));
				UiCtrlCustomerCode1.SelectedCustomerShopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(14))), 0, RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(14))));
				dtpDispatchDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(3).ToString()), " ", grdAllRecord.GetValue(3).ToString()));
				chkDispatchAllOrder.Enabled = false;
				cboOrder.Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(9).ToString()), ModUtlVariables.gstrComboZeroIndexString, grdAllRecord.GetValue(9).ToString()));
				cboOrder.Enabled = false;
				chkDispatchStatus.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecord.GetValue(12).ToString(), "Open", TextCompare: false) == 0, false, true));
				lblDispatchNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(4).ToString()), " ", grdAllRecord.GetValue(4).ToString()));
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(13).ToString()), "", grdAllRecord.GetValue(13).ToString()));
				chkOrderHistory.Checked = false;
				chkOrderHistory.Enabled = false;
				strDeletedIds = string.Empty;
				DataTable dataSource = new DispatchAdvanceOrderDAL().RetrieveRecord(intPkId, Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(0))));
				grdDtlRecord.DataSource = dataSource;
				grdDtlRecord.RetrieveStructure();
				ApplyDetailGridSettings();
				if (grdDtlRecord.RecordCount > 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	public void UiCtrlScreenLock1_GetLogIn()
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlCustomerCode1_GetCustomer(uiCtrlCustomerCode sender)
	{
		try
		{
			txtName.Text = UiCtrlCustomerCode1.CustomerName;
			cboCustomer_SelectedIndexChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			if (!UiCtrlCustomerCode1.txtCustomerCode.Focused)
			{
				UiCtrlCustomerCode1.txtCustomerCode.Focus();
				UiCtrlCustomerCode1.txtCustomerCode.Focus();
				SendKeys.Send("{F1}");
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

	private void btnSearc_Click(object sender, EventArgs e)
	{
		try
		{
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
}
