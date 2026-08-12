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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAdvanceOrdering : Form, IGeneral, IReportsInterface
{
	private enum EnumGridAll
	{
		Shop,
		orderID,
		orderDate,
		OrderNo,
		RefNo,
		MemberId,
		MemberName,
		MemberCode,
		DueDate,
		OrderQty,
		OrderValue,
		Status,
		Comments,
		memberShopID,
		employeeId,
		SalePersonCode,
		SalePersonName
	}

	private enum EnumDtlGrid
	{
		OrderDetailID,
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Color,
		ProductRate,
		OrderQty,
		Total,
		ProductType
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabAdvanceOrdering")]
	private TabControl _TabAdvanceOrdering;

	[AccessedThroughProperty("TabPgAdvanceOrdering")]
	private TabPage _TabPgAdvanceOrdering;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkOrderStatus")]
	private CheckBox _chkOrderStatus;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("chkKeepFocus")]
	private CheckBox _chkKeepFocus;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("grpPrint")]
	private GroupBox _grpPrint;

	[AccessedThroughProperty("btnPrintOrderNew")]
	private Button _btnPrintOrderNew;

	[AccessedThroughProperty("btnPrintOrder")]
	private Button _btnPrintOrder;

	[AccessedThroughProperty("ChkProductPicture")]
	private CheckBox _ChkProductPicture;

	[AccessedThroughProperty("chkProductPrice")]
	private CheckBox _chkProductPrice;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("dtpDeliveryDate")]
	private DateTimePicker _dtpDeliveryDate;

	[AccessedThroughProperty("dtpOrderDate")]
	private DateTimePicker _dtpOrderDate;

	[AccessedThroughProperty("lblCustomer")]
	private Label _lblCustomer;

	[AccessedThroughProperty("txtRefNo")]
	private TextBox _txtRefNo;

	[AccessedThroughProperty("lblDeliveryDate")]
	private Label _lblDeliveryDate;

	[AccessedThroughProperty("lblOrderDate")]
	private Label _lblOrderDate;

	[AccessedThroughProperty("lblRefNo")]
	private Label _lblRefNo;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("UiCtrlScreenLock")]
	private uiCtrlScreenLock _UiCtrlScreenLock;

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

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lblOrderNo")]
	private Label _lblOrderNo;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("grdDtlRecord")]
	private GridEX _grdDtlRecord;

	[AccessedThroughProperty("tabPgRecord")]
	private TabPage _tabPgRecord;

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

	[AccessedThroughProperty("btnSearc")]
	private Button _btnSearc;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("btnLoadData")]
	private Button _btnLoadData;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("chkViewAll")]
	private CheckBox _chkViewAll;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	[AccessedThroughProperty("grpSalePerson")]
	private GroupBox _grpSalePerson;

	[AccessedThroughProperty("txtEmployeeName")]
	private TextBox _txtEmployeeName;

	[AccessedThroughProperty("txtEmployeeCode")]
	private uiCtrlEmployeeCode _txtEmployeeCode;

	private NameValueCollection mobjControlList;

	private AdvanceOrdering mobjModel;

	private string strDeletedIds;

	private int intPkId;

	private int Mode;

	internal virtual TabControl TabAdvanceOrdering
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAdvanceOrdering;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabAdvanceOrdering_Selecting;
			if (_TabAdvanceOrdering != null)
			{
				_TabAdvanceOrdering.Selecting -= value2;
			}
			_TabAdvanceOrdering = value;
			if (_TabAdvanceOrdering != null)
			{
				_TabAdvanceOrdering.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgAdvanceOrdering
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAdvanceOrdering;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAdvanceOrdering = value;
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

	internal virtual CheckBox chkOrderStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOrderStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkOrderStatus = value;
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

	internal virtual Button btnPrintOrderNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintOrderNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintOrderNew_Click;
			if (_btnPrintOrderNew != null)
			{
				_btnPrintOrderNew.Click -= value2;
			}
			_btnPrintOrderNew = value;
			if (_btnPrintOrderNew != null)
			{
				_btnPrintOrderNew.Click += value2;
			}
		}
	}

	internal virtual Button btnPrintOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintOrder_Click;
			if (_btnPrintOrder != null)
			{
				_btnPrintOrder.Click -= value2;
			}
			_btnPrintOrder = value;
			if (_btnPrintOrder != null)
			{
				_btnPrintOrder.Click += value2;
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

	internal virtual DateTimePicker dtpDeliveryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeliveryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeliveryDate = value;
		}
	}

	internal virtual DateTimePicker dtpOrderDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpOrderDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpOrderDate = value;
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

	internal virtual Label lblDeliveryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDeliveryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDeliveryDate = value;
		}
	}

	internal virtual Label lblOrderDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOrderDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOrderDate = value;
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

	internal virtual uiCtrlScreenLock UiCtrlScreenLock
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlScreenLock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlScreenLock.OnLogin obj = UiCtrlScreenLock_GetLogIn;
			if (_UiCtrlScreenLock != null)
			{
				_UiCtrlScreenLock.GetLogIn -= obj;
			}
			_UiCtrlScreenLock = value;
			if (_UiCtrlScreenLock != null)
			{
				_UiCtrlScreenLock.GetLogIn += obj;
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

	internal virtual Label lblOrderNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOrderNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOrderNo = value;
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
			KeyPressEventHandler value3 = grdDtlRecord_KeyPress;
			ColumnActionEventHandler value4 = grdDtlRecord_ColumnButtonClick;
			ColumnActionEventHandler value5 = grdDtlRecord_CellUpdated;
			if (_grdDtlRecord != null)
			{
				_grdDtlRecord.UpdatingCell -= value2;
				_grdDtlRecord.KeyPress -= value3;
				_grdDtlRecord.ColumnButtonClick -= value4;
				_grdDtlRecord.CellUpdated -= value5;
			}
			_grdDtlRecord = value;
			if (_grdDtlRecord != null)
			{
				_grdDtlRecord.UpdatingCell += value2;
				_grdDtlRecord.KeyPress += value3;
				_grdDtlRecord.ColumnButtonClick += value4;
				_grdDtlRecord.CellUpdated += value5;
			}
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
			if (_grdAllRecord != null)
			{
				_grdAllRecord.SelectionChanged -= value2;
				_grdAllRecord.DoubleClick -= value3;
			}
			_grdAllRecord = value;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.SelectionChanged += value2;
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
			EventHandler value2 = chkViewAll_CheckedChanged;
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
			EventHandler value2 = dtpEnd_LostFocus;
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

	internal virtual Button btnLoadData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadData_Click;
			if (_btnLoadData != null)
			{
				_btnLoadData.Click -= value2;
			}
			_btnLoadData = value;
			if (_btnLoadData != null)
			{
				_btnLoadData.Click += value2;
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
			_chkViewAll = value;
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

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual ComboBox cmbStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbStatus = value;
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
			_txtEmployeeName = value;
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
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.GetEmployee -= obj;
			}
			_txtEmployeeCode = value;
			if (_txtEmployeeCode != null)
			{
				_txtEmployeeCode.GetEmployee += obj;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmAdvanceOrdering()
	{
		base.Activated += frmAdvanceOrdering_Activated;
		base.KeyDown += frmAdvanceOrdering_KeyDown;
		base.Load += frmAdvanceOrdering_Load;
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
		this.TabAdvanceOrdering = new System.Windows.Forms.TabControl();
		this.TabPgAdvanceOrdering = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkOrderStatus = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdDtlRecord = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.btnLoadData = new System.Windows.Forms.Button();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.chkKeepFocus = new System.Windows.Forms.CheckBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.grpPrint = new System.Windows.Forms.GroupBox();
		this.btnPrintOrderNew = new System.Windows.Forms.Button();
		this.btnPrintOrder = new System.Windows.Forms.Button();
		this.ChkProductPicture = new System.Windows.Forms.CheckBox();
		this.chkProductPrice = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lblOrderNo = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpSalePerson = new System.Windows.Forms.GroupBox();
		this.txtEmployeeName = new System.Windows.Forms.TextBox();
		this.txtEmployeeCode = new Candela.uiCtrlEmployeeCode();
		this.btnHelp = new System.Windows.Forms.Button();
		this.txtName = new System.Windows.Forms.TextBox();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
		this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
		this.lblCustomer = new System.Windows.Forms.Label();
		this.txtRefNo = new System.Windows.Forms.TextBox();
		this.lblDeliveryDate = new System.Windows.Forms.Label();
		this.lblOrderDate = new System.Windows.Forms.Label();
		this.lblRefNo = new System.Windows.Forms.Label();
		this.tabPgRecord = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.grdAllRecord = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBarRecord = new Candela.uiCtrlGridBar();
		this.GroupBox15 = new System.Windows.Forms.GroupBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.btnSearc = new System.Windows.Forms.Button();
		this.chkViewAll = new System.Windows.Forms.CheckBox();
		this.grpAllDates = new System.Windows.Forms.GroupBox();
		this.chkAllDates = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpEnd = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFirst = new System.Windows.Forms.DateTimePicker();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.UiCtrlScreenLock = new Candela.uiCtrlScreenLock();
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
		this.TabAdvanceOrdering.SuspendLayout();
		this.TabPgAdvanceOrdering.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecord).BeginInit();
		this.gboxProduct.SuspendLayout();
		this.grpPrint.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpSalePerson.SuspendLayout();
		this.tabPgRecord.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).BeginInit();
		this.GroupBox15.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.grpAllDates.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabAdvanceOrdering.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabAdvanceOrdering.Controls.Add(this.TabPgAdvanceOrdering);
		this.TabAdvanceOrdering.Controls.Add(this.tabPgRecord);
		System.Windows.Forms.TabControl tabAdvanceOrdering = this.TabAdvanceOrdering;
		System.Drawing.Point location = new System.Drawing.Point(-1, 1);
		tabAdvanceOrdering.Location = location;
		System.Windows.Forms.TabControl tabAdvanceOrdering2 = this.TabAdvanceOrdering;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabAdvanceOrdering2.Margin = margin;
		this.TabAdvanceOrdering.Name = "TabAdvanceOrdering";
		System.Windows.Forms.TabControl tabAdvanceOrdering3 = this.TabAdvanceOrdering;
		location = new System.Drawing.Point(0, 0);
		tabAdvanceOrdering3.Padding = location;
		this.TabAdvanceOrdering.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAdvanceOrdering4 = this.TabAdvanceOrdering;
		System.Drawing.Size size = new System.Drawing.Size(1028, 419);
		tabAdvanceOrdering4.Size = size;
		this.TabAdvanceOrdering.TabIndex = 0;
		this.TabPgAdvanceOrdering.Controls.Add(this.GroupBox3);
		this.TabPgAdvanceOrdering.Controls.Add(this.GroupBox2);
		this.TabPgAdvanceOrdering.Controls.Add(this.gboxProduct);
		this.TabPgAdvanceOrdering.Controls.Add(this.grpPrint);
		this.TabPgAdvanceOrdering.Controls.Add(this.GroupBox4);
		this.TabPgAdvanceOrdering.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgAdvanceOrdering = this.TabPgAdvanceOrdering;
		location = new System.Drawing.Point(4, 22);
		tabPgAdvanceOrdering.Location = location;
		System.Windows.Forms.TabPage tabPgAdvanceOrdering2 = this.TabPgAdvanceOrdering;
		margin = new System.Windows.Forms.Padding(0);
		tabPgAdvanceOrdering2.Margin = margin;
		this.TabPgAdvanceOrdering.Name = "TabPgAdvanceOrdering";
		System.Windows.Forms.TabPage tabPgAdvanceOrdering3 = this.TabPgAdvanceOrdering;
		size = new System.Drawing.Size(1020, 393);
		tabPgAdvanceOrdering3.Size = size;
		this.TabPgAdvanceOrdering.TabIndex = 0;
		this.TabPgAdvanceOrdering.Text = "Advance Ordering";
		this.TabPgAdvanceOrdering.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.chkOrderStatus);
		this.GroupBox3.Controls.Add(this.chkProductDetail);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(854, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(154, 75);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkOrderStatus;
		location = new System.Drawing.Point(6, 45);
		checkBox.Location = location;
		this.chkOrderStatus.Name = "chkOrderStatus";
		System.Windows.Forms.CheckBox checkBox2 = this.chkOrderStatus;
		size = new System.Drawing.Size(141, 18);
		checkBox2.Size = size;
		this.chkOrderStatus.TabIndex = 1;
		this.chkOrderStatus.Text = "Close Order Status";
		this.chkOrderStatus.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductDetail;
		location = new System.Drawing.Point(6, 22);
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
		location = new System.Drawing.Point(12, 207);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(996, 178);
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
		size = new System.Drawing.Size(982, 131);
		gridEX2.Size = size;
		this.grdDtlRecord.TabIndex = 1;
		this.grdDtlRecord.Tag = "NotSearchScreen";
		this.grdDtlRecord.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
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
		this.gboxProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.gboxProduct.Controls.Add(this.btnLoadData);
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode);
		this.gboxProduct.Controls.Add(this.chkKeepFocus);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.gboxProduct;
		location = new System.Drawing.Point(12, 118);
		groupBox5.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox6 = this.gboxProduct;
		size = new System.Drawing.Size(677, 59);
		groupBox6.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		System.Windows.Forms.Button button = this.btnLoadData;
		location = new System.Drawing.Point(560, 15);
		button.Location = location;
		this.btnLoadData.Name = "btnLoadData";
		System.Windows.Forms.Button button2 = this.btnLoadData;
		size = new System.Drawing.Size(113, 23);
		button2.Size = size;
		this.btnLoadData.TabIndex = 6;
		this.btnLoadData.Text = "Load Data From File";
		this.btnLoadData.UseVisualStyleBackColor = true;
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableMissedSale = false;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.HSCode = "";
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.uiCtrlProductCode;
		location = new System.Drawing.Point(89, 17);
		obj3.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDScanned = true;
		this.uiCtrlProductCode.RFIDWhere = false;
		this.uiCtrlProductCode.RRP = 0.0;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(235, 20);
		obj4.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 3;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.Tax_at_Retail_Price = false;
		this.uiCtrlProductCode.Unit = "";
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.chkKeepFocus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkKeepFocus;
		location = new System.Drawing.Point(467, 19);
		checkBox5.Location = location;
		this.chkKeepFocus.Name = "chkKeepFocus";
		System.Windows.Forms.CheckBox checkBox6 = this.chkKeepFocus;
		size = new System.Drawing.Size(83, 17);
		checkBox6.Size = size;
		this.chkKeepFocus.TabIndex = 5;
		this.chkKeepFocus.Text = "Keep Focus";
		this.chkKeepFocus.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkHoldProduct;
		location = new System.Drawing.Point(342, 19);
		checkBox7.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox8 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox8.Size = size;
		this.chkHoldProduct.TabIndex = 4;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblProduct;
		location = new System.Drawing.Point(6, 20);
		label.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label2 = this.lblProduct;
		size = new System.Drawing.Size(77, 15);
		label2.Size = size;
		this.lblProduct.TabIndex = 2;
		this.lblProduct.Text = "Product Code";
		this.grpPrint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpPrint.Controls.Add(this.btnPrintOrderNew);
		this.grpPrint.Controls.Add(this.btnPrintOrder);
		this.grpPrint.Controls.Add(this.ChkProductPicture);
		this.grpPrint.Controls.Add(this.chkProductPrice);
		this.grpPrint.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpPrint;
		location = new System.Drawing.Point(695, 86);
		groupBox7.Location = location;
		this.grpPrint.Name = "grpPrint";
		System.Windows.Forms.GroupBox groupBox8 = this.grpPrint;
		size = new System.Drawing.Size(313, 91);
		groupBox8.Size = size;
		this.grpPrint.TabIndex = 4;
		this.grpPrint.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnPrintOrderNew;
		location = new System.Drawing.Point(219, 26);
		button3.Location = location;
		this.btnPrintOrderNew.Name = "btnPrintOrderNew";
		System.Windows.Forms.Button button4 = this.btnPrintOrderNew;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnPrintOrderNew.TabIndex = 3;
		this.btnPrintOrderNew.Tag = "HideText";
		this.btnPrintOrderNew.Text = " ";
		this.btnPrintOrderNew.UseVisualStyleBackColor = true;
		this.btnPrintOrderNew.Visible = false;
		System.Windows.Forms.Button button5 = this.btnPrintOrder;
		location = new System.Drawing.Point(165, 26);
		button5.Location = location;
		this.btnPrintOrder.Name = "btnPrintOrder";
		System.Windows.Forms.Button button6 = this.btnPrintOrder;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnPrintOrder.TabIndex = 2;
		this.btnPrintOrder.Tag = "HideText";
		this.btnPrintOrder.Text = " ";
		this.btnPrintOrder.UseVisualStyleBackColor = true;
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
		this.GroupBox4.Controls.Add(this.lblOrderNo);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(695, 6);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(153, 75);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Order No";
		System.Windows.Forms.Label label3 = this.lblOrderNo;
		location = new System.Drawing.Point(7, 33);
		label3.Location = location;
		this.lblOrderNo.Name = "lblOrderNo";
		System.Windows.Forms.Label label4 = this.lblOrderNo;
		size = new System.Drawing.Size(140, 17);
		label4.Size = size;
		this.lblOrderNo.TabIndex = 0;
		this.lblOrderNo.Text = "0";
		this.lblOrderNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.grpSalePerson);
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.UiCtrlCustomerCode1);
		this.GroupBox1.Controls.Add(this.lblAddress);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.dtpDeliveryDate);
		this.GroupBox1.Controls.Add(this.dtpOrderDate);
		this.GroupBox1.Controls.Add(this.lblCustomer);
		this.GroupBox1.Controls.Add(this.txtRefNo);
		this.GroupBox1.Controls.Add(this.lblDeliveryDate);
		this.GroupBox1.Controls.Add(this.lblOrderDate);
		this.GroupBox1.Controls.Add(this.lblRefNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(12, 6);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(677, 110);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpSalePerson.Controls.Add(this.txtEmployeeName);
		this.grpSalePerson.Controls.Add(this.txtEmployeeCode);
		this.grpSalePerson.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.grpSalePerson;
		location = new System.Drawing.Point(228, 47);
		groupBox13.Location = location;
		this.grpSalePerson.Name = "grpSalePerson";
		System.Windows.Forms.GroupBox groupBox14 = this.grpSalePerson;
		size = new System.Drawing.Size(178, 39);
		groupBox14.Size = size;
		this.grpSalePerson.TabIndex = 15;
		this.grpSalePerson.TabStop = false;
		this.grpSalePerson.Text = "Salesperson";
		System.Windows.Forms.TextBox textBox = this.txtEmployeeName;
		location = new System.Drawing.Point(77, 15);
		textBox.Location = location;
		this.txtEmployeeName.MaxLength = 50;
		this.txtEmployeeName.Name = "txtEmployeeName";
		System.Windows.Forms.TextBox textBox2 = this.txtEmployeeName;
		size = new System.Drawing.Size(95, 20);
		textBox2.Size = size;
		this.txtEmployeeName.TabIndex = 3;
		this.txtEmployeeName.Tag = "ReadOnly";
		this.txtEmployeeCode.EmployeeID = 0;
		this.txtEmployeeCode.EmployeeName = null;
		this.txtEmployeeCode.EmployeeShopID = 0;
		this.txtEmployeeCode.EmployeeType = null;
		this.txtEmployeeCode.FilterByShopID = 0;
		Candela.uiCtrlEmployeeCode obj5 = this.txtEmployeeCode;
		location = new System.Drawing.Point(6, 15);
		obj5.Location = location;
		Candela.uiCtrlEmployeeCode obj6 = this.txtEmployeeCode;
		margin = new System.Windows.Forms.Padding(4);
		obj6.Margin = margin;
		this.txtEmployeeCode.Name = "txtEmployeeCode";
		this.txtEmployeeCode.SelectedCustomerShopID = 0;
		this.txtEmployeeCode.ShowSalesPersonOnly = true;
		Candela.uiCtrlEmployeeCode obj7 = this.txtEmployeeCode;
		size = new System.Drawing.Size(68, 20);
		obj7.Size = size;
		this.txtEmployeeCode.TabIndex = 2;
		this.txtEmployeeCode.Tag = null;
		this.btnHelp.ImageKey = "Help.ico";
		System.Windows.Forms.Button button7 = this.btnHelp;
		location = new System.Drawing.Point(209, 20);
		button7.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button8 = this.btnHelp;
		size = new System.Drawing.Size(19, 20);
		button8.Size = size;
		this.btnHelp.TabIndex = 12;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtName;
		location = new System.Drawing.Point(228, 21);
		textBox3.Location = location;
		this.txtName.Name = "txtName";
		this.txtName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtName;
		size = new System.Drawing.Size(179, 20);
		textBox4.Size = size;
		this.txtName.TabIndex = 11;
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
		location = new System.Drawing.Point(89, 20);
		uiCtrlCustomerCode4.Location = location;
		this.UiCtrlCustomerCode1.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode1.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode1.Mobile_Network = 0;
		this.UiCtrlCustomerCode1.MobilePhone = null;
		this.UiCtrlCustomerCode1.Name = "UiCtrlCustomerCode1";
		this.UiCtrlCustomerCode1.NICNO = null;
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
		this.UiCtrlCustomerCode1.TabIndex = 10;
		this.UiCtrlCustomerCode1.Tag = "";
		this.UiCtrlCustomerCode1.ValidateByIds = false;
		System.Windows.Forms.Label label5 = this.lblAddress;
		location = new System.Drawing.Point(412, 50);
		label5.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label6 = this.lblAddress;
		size = new System.Drawing.Size(52, 16);
		label6.Size = size;
		this.lblAddress.TabIndex = 8;
		this.lblAddress.Text = "Comments";
		System.Windows.Forms.TextBox textBox5 = this.txtComments;
		location = new System.Drawing.Point(467, 48);
		textBox5.Location = location;
		this.txtComments.MaxLength = 100;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox6 = this.txtComments;
		size = new System.Drawing.Size(208, 53);
		textBox6.Size = size;
		this.txtComments.TabIndex = 9;
		this.dtpDeliveryDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDeliveryDate;
		location = new System.Drawing.Point(89, 73);
		dateTimePicker.Location = location;
		this.dtpDeliveryDate.Name = "dtpDeliveryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDeliveryDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker2.Size = size;
		this.dtpDeliveryDate.TabIndex = 7;
		this.dtpOrderDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpOrderDate;
		location = new System.Drawing.Point(89, 46);
		dateTimePicker3.Location = location;
		this.dtpOrderDate.Name = "dtpOrderDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpOrderDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker4.Size = size;
		this.dtpOrderDate.TabIndex = 5;
		System.Windows.Forms.Label label7 = this.lblCustomer;
		location = new System.Drawing.Point(6, 22);
		label7.Location = location;
		this.lblCustomer.Name = "lblCustomer";
		System.Windows.Forms.Label label8 = this.lblCustomer;
		size = new System.Drawing.Size(77, 15);
		label8.Size = size;
		this.lblCustomer.TabIndex = 0;
		this.lblCustomer.Text = "Customer";
		System.Windows.Forms.TextBox textBox7 = this.txtRefNo;
		location = new System.Drawing.Point(467, 19);
		textBox7.Location = location;
		this.txtRefNo.MaxLength = 50;
		this.txtRefNo.Name = "txtRefNo";
		System.Windows.Forms.TextBox textBox8 = this.txtRefNo;
		size = new System.Drawing.Size(208, 20);
		textBox8.Size = size;
		this.txtRefNo.TabIndex = 3;
		this.txtRefNo.Tag = "";
		System.Windows.Forms.Label label9 = this.lblDeliveryDate;
		location = new System.Drawing.Point(6, 76);
		label9.Location = location;
		this.lblDeliveryDate.Name = "lblDeliveryDate";
		System.Windows.Forms.Label label10 = this.lblDeliveryDate;
		size = new System.Drawing.Size(77, 15);
		label10.Size = size;
		this.lblDeliveryDate.TabIndex = 6;
		this.lblDeliveryDate.Text = "Delivery Date";
		System.Windows.Forms.Label label11 = this.lblOrderDate;
		location = new System.Drawing.Point(6, 49);
		label11.Location = location;
		this.lblOrderDate.Name = "lblOrderDate";
		System.Windows.Forms.Label label12 = this.lblOrderDate;
		size = new System.Drawing.Size(77, 15);
		label12.Size = size;
		this.lblOrderDate.TabIndex = 4;
		this.lblOrderDate.Text = "Order Date";
		System.Windows.Forms.Label label13 = this.lblRefNo;
		location = new System.Drawing.Point(412, 22);
		label13.Location = location;
		this.lblRefNo.Name = "lblRefNo";
		System.Windows.Forms.Label label14 = this.lblRefNo;
		size = new System.Drawing.Size(52, 15);
		label14.Size = size;
		this.lblRefNo.TabIndex = 2;
		this.lblRefNo.Text = "Ref No.";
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
		size = new System.Drawing.Size(1020, 393);
		tabPage3.Size = size;
		this.tabPgRecord.TabIndex = 1;
		this.tabPgRecord.Text = "Records";
		this.tabPgRecord.UseVisualStyleBackColor = true;
		this.GroupBox17.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox17.Controls.Add(this.grdAllRecord);
		this.GroupBox17.Controls.Add(this.UiCtrlGridBarRecord);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox17;
		location = new System.Drawing.Point(7, 97);
		groupBox15.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox17;
		size = new System.Drawing.Size(1006, 289);
		groupBox16.Size = size;
		this.GroupBox17.TabIndex = 7;
		this.GroupBox17.TabStop = false;
		this.grdAllRecord.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecord.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecord.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdAllRecord.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecord;
		location = new System.Drawing.Point(6, 52);
		gridEX3.Location = location;
		this.grdAllRecord.Name = "grdAllRecord";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecord;
		size = new System.Drawing.Size(994, 231);
		gridEX4.Size = size;
		this.grdAllRecord.TabIndex = 1;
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
		this.GroupBox15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox15.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox15.Controls.Add(this.GroupBox9);
		this.GroupBox15.Controls.Add(this.GroupBox5);
		this.GroupBox15.Controls.Add(this.btnSearc);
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
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox9;
		location = new System.Drawing.Point(278, 14);
		groupBox19.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox9;
		size = new System.Drawing.Size(218, 62);
		groupBox20.Size = size;
		this.GroupBox9.TabIndex = 5;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Customer No";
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
		Candela.uiCtrlCustomerCode obj8 = this.txtCustomerCode;
		expiryDate = new System.DateTime(0L);
		obj8.ExpiryDate = expiryDate;
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsHomeDelivery = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj9 = this.txtCustomerCode;
		location = new System.Drawing.Point(7, 31);
		obj9.Location = location;
		this.txtCustomerCode.MAKCustomer_discount = 0.0;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.Mobile_Network = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		this.txtCustomerCode.NICNO = null;
		this.txtCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj10 = this.txtCustomerCode;
		size = new System.Drawing.Size(205, 20);
		obj10.Size = size;
		this.txtCustomerCode.TabIndex = 0;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.cmbStatus);
		this.GroupBox5.Controls.Add(this.lblStatus);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox5;
		location = new System.Drawing.Point(503, 14);
		groupBox21.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox5;
		size = new System.Drawing.Size(159, 62);
		groupBox22.Size = size;
		this.GroupBox5.TabIndex = 4;
		this.GroupBox5.TabStop = false;
		this.cmbStatus.AccessibleDescription = "Text";
		this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbStatus.FormattingEnabled = true;
		this.cmbStatus.Items.AddRange(new object[2] { "Open", "Close" });
		System.Windows.Forms.ComboBox comboBox = this.cmbStatus;
		location = new System.Drawing.Point(15, 31);
		comboBox.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbStatus;
		size = new System.Drawing.Size(129, 21);
		comboBox2.Size = size;
		this.cmbStatus.TabIndex = 1;
		this.lblStatus.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblStatus;
		location = new System.Drawing.Point(9, 16);
		label15.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label16 = this.lblStatus;
		size = new System.Drawing.Size(37, 13);
		label16.Size = size;
		this.lblStatus.TabIndex = 0;
		this.lblStatus.Text = "Status";
		System.Windows.Forms.Button button9 = this.btnSearc;
		location = new System.Drawing.Point(709, 25);
		button9.Location = location;
		this.btnSearc.Name = "btnSearc";
		System.Windows.Forms.Button button10 = this.btnSearc;
		size = new System.Drawing.Size(67, 45);
		button10.Size = size;
		this.btnSearc.TabIndex = 3;
		this.btnSearc.Text = "Search";
		this.btnSearc.UseVisualStyleBackColor = true;
		this.chkViewAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkViewAll;
		location = new System.Drawing.Point(937, 60);
		checkBox11.Location = location;
		this.chkViewAll.Name = "chkViewAll";
		System.Windows.Forms.CheckBox checkBox12 = this.chkViewAll;
		size = new System.Drawing.Size(63, 17);
		checkBox12.Size = size;
		this.chkViewAll.TabIndex = 2;
		this.chkViewAll.Text = "View All";
		this.chkViewAll.UseVisualStyleBackColor = true;
		this.chkViewAll.Visible = false;
		this.grpAllDates.BackColor = System.Drawing.SystemColors.Control;
		this.grpAllDates.Controls.Add(this.chkAllDates);
		this.grpAllDates.Controls.Add(this.Label3);
		this.grpAllDates.Controls.Add(this.Label2);
		this.grpAllDates.Controls.Add(this.dtpEnd);
		this.grpAllDates.Controls.Add(this.Label1);
		this.grpAllDates.Controls.Add(this.dtpFirst);
		System.Windows.Forms.GroupBox groupBox23 = this.grpAllDates;
		location = new System.Drawing.Point(6, 15);
		groupBox23.Location = location;
		this.grpAllDates.Name = "grpAllDates";
		System.Windows.Forms.GroupBox groupBox24 = this.grpAllDates;
		size = new System.Drawing.Size(265, 62);
		groupBox24.Size = size;
		this.grpAllDates.TabIndex = 0;
		this.grpAllDates.TabStop = false;
		this.chkAllDates.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox13 = this.chkAllDates;
		location = new System.Drawing.Point(12, -1);
		checkBox13.Location = location;
		this.chkAllDates.Name = "chkAllDates";
		System.Windows.Forms.CheckBox checkBox14 = this.chkAllDates;
		size = new System.Drawing.Size(63, 17);
		checkBox14.Size = size;
		this.chkAllDates.TabIndex = 0;
		this.chkAllDates.Text = "All Date";
		this.chkAllDates.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label3;
		location = new System.Drawing.Point(124, 32);
		label17.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label18 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label18.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "_";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(146, 18);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label20.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "End Date";
		this.dtpEnd.CustomFormat = "dd/MMM/yyyy";
		this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpEnd;
		location = new System.Drawing.Point(143, 34);
		dateTimePicker5.Location = location;
		this.dtpEnd.Name = "dtpEnd";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpEnd;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker6.Size = size;
		this.dtpEnd.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label1;
		location = new System.Drawing.Point(9, 18);
		label21.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label22 = this.Label1;
		size = new System.Drawing.Size(55, 13);
		label22.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Start Date";
		this.dtpFirst.CustomFormat = "dd/MMM/yyyy";
		this.dtpFirst.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFirst;
		location = new System.Drawing.Point(6, 34);
		dateTimePicker7.Location = location;
		this.dtpFirst.Name = "dtpFirst";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFirst;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker8.Size = size;
		this.dtpFirst.TabIndex = 2;
		this.Panel1.Controls.Add(this.UiCtrlScreenLock);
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
		location = new System.Drawing.Point(0, 415);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		this.UiCtrlScreenLock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlScreenLock.FormName = Candela.uiCtrlScreenLock.EnumFormName.Sales;
		Candela.uiCtrlScreenLock obj11 = this.UiCtrlScreenLock;
		location = new System.Drawing.Point(905, 2);
		obj11.Location = location;
		this.UiCtrlScreenLock.Name = "UiCtrlScreenLock";
		Candela.uiCtrlScreenLock obj12 = this.UiCtrlScreenLock;
		size = new System.Drawing.Size(54, 44);
		obj12.Size = size;
		this.UiCtrlScreenLock.TabIndex = 9;
		this.UiCtrlScreenLock.Tag = "HideText";
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button13.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button14 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1028, 465);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabAdvanceOrdering);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmAdvanceOrdering";
		this.Text = "Advance Ordering";
		this.TabAdvanceOrdering.ResumeLayout(false);
		this.TabPgAdvanceOrdering.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecord).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		this.grpPrint.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpSalePerson.ResumeLayout(false);
		this.grpSalePerson.PerformLayout();
		this.tabPgRecord.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).EndInit();
		this.GroupBox15.ResumeLayout(false);
		this.GroupBox15.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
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
			rootTable.Columns[1].Visible = false;
			rootTable.Columns[1].FormatString = "";
			rootTable.Columns[5].Visible = false;
			rootTable.Columns[5].FormatString = "";
			rootTable.Columns[12].Visible = false;
			rootTable.Columns[0].Width = 160;
			rootTable.Columns[2].Width = 150;
			rootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			rootTable.Columns[3].Width = 70;
			rootTable.Columns[3].TextAlignment = TextAlignment.Far;
			rootTable.Columns[3].FormatString = "";
			rootTable.Columns[4].Width = 60;
			rootTable.Columns[4].FormatString = "";
			rootTable.Columns[6].Width = 230;
			rootTable.Columns[8].Width = 90;
			rootTable.Columns[9].Width = 70;
			rootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[10].Width = 80;
			rootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[11].Width = 60;
			rootTable.TotalRow = InheritableBoolean.False;
			rootTable.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[13].Visible = false;
			rootTable.Columns[14].Visible = false;
			rootTable.Columns[14].FormatString = "";
			rootTable.Columns[15].Visible = false;
			rootTable.Columns[15].FormatString = "";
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
					UiCtrlGridBarRecord.btnCSV.Enabled = false;
				}
				else
				{
					UiCtrlGridBarRecord.btnExport.Enabled = true;
					UiCtrlGridBarRecord.btnCSV.Enabled = true;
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
				if (TabAdvanceOrdering.SelectedIndex == 1)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new AdvanceOrderingDAL().Deleted(mobjModel))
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
			grdAllRecord.UpdateData();
			grdAllRecord.Update();
			btnUpdate.Focus();
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			mobjModel = new AdvanceOrdering();
			AdvanceOrdering advanceOrdering = mobjModel;
			if (Mode == 0)
			{
				advanceOrdering.OrderNo = checked((int)Math.Round(AdvanceOrderingDAL.GetOrderNo()));
			}
			else
			{
				advanceOrdering.OrderNo = Convert.ToInt32(lblOrderNo.Text);
				advanceOrdering.OrderID = intPkId;
			}
			advanceOrdering.OrderDate = Conversions.ToDate(Conversions.ToString(dtpOrderDate.Value.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
			advanceOrdering.DueDate = dtpDeliveryDate.Value.Date;
			advanceOrdering.MemberID = UiCtrlCustomerCode1.CustomerID;
			advanceOrdering.RefNo = txtRefNo.Text;
			advanceOrdering.Comments = txtComments.Text;
			advanceOrdering.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			advanceOrdering.Status = chkOrderStatus.Checked;
			advanceOrdering.membershopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
			advanceOrdering.employeeID = txtEmployeeCode.EmployeeID;
			if ((Mode == 1) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strDeletedIds, "", TextCompare: false) != 0))
			{
				advanceOrdering.DeletedIDs = strDeletedIds;
			}
			advanceOrdering.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			advanceOrdering.ActivityLog.ScreenTitle = TabPgAdvanceOrdering.Text;
			advanceOrdering.ActivityLog.LogGroup = "Shop Activities";
			advanceOrdering.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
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
			advanceOrdering = null;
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
			text = " Where (tblAdvanceOrder.shop_id='" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "')";
			if (!chkAllDates.Checked)
			{
				text = text + " And tblAdvanceOrder.order_date >= '" + dtpFirst.Value.Date.ToString("yyyy-MM-dd") + " 12:00 AM' And tblAdvanceOrder.Order_date <= '" + dtpEnd.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM'";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerCode.txtCustomerCode.Text, string.Empty, TextCompare: false) != 0)
			{
				text = text + " And (tblAdvanceOrder.Member_ID=" + Conversions.ToString(txtCustomerCode.CustomerID) + ")";
			}
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbStatus.Text, "Open", TextCompare: false) != 0) ? (text + " And (tblAdvanceOrder.order_status = " + Conversions.ToString(1) + ")") : (text + " And (tblAdvanceOrder.order_status = " + Conversions.ToString(0) + ")"));
			DataTable all = new AdvanceOrderingDAL().GetAll(text);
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
		bool result;
		try
		{
			if (!(((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) & ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0))))
			{
				goto IL_01fd;
			}
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				result = false;
			}
			else if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerValidation"));
				UiCtrlCustomerCode1.txtCustomerCode.Focus();
				result = false;
			}
			else if (grdDtlRecord.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				uiCtrlProductCode.Focus();
				result = false;
			}
			else if (checked((int)Math.Round(Conversion.Val(grdDtlRecord.GetTotalRow().Cells[7].Text))) <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyZeroValidation"));
				grdDtlRecord.Row = 0;
				grdDtlRecord.Col = 7;
				result = false;
			}
			else if ((Mode == global::Utility.Utility.EnumDataMode.Edit && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecord.GetValue(11).ToString(), "Close", TextCompare: false) == 0 && chkOrderStatus.Checked) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntUpdClosedOrder"));
				result = false;
			}
			else
			{
				if (DateTime.Compare(dtpOrderDate.Value.Date, dtpDeliveryDate.Value) <= 0)
				{
					goto IL_01fd;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDeliveryDateMustGrtThenOrderDate"));
				dtpDeliveryDate.Focus();
				result = false;
			}
			goto end_IL_0002;
			IL_01fd:
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetValue(11), "Close", TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCntDelClosedOrder"));
					result = false;
				}
				else
				{
					result = new AdvanceOrderingDAL().IsValidateForDelete(mobjModel);
				}
			}
			else
			{
				result = true;
			}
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
			strDeletedIds = string.Empty;
			grdDtlRecord.DataSource = null;
			txtName.Text = string.Empty;
			UiCtrlCustomerCode1.txtCustomerCode.Text = string.Empty;
			UiCtrlCustomerCode1.SelectedCustomerShopID = 0;
			UiCtrlCustomerCode1.CustomerID = 0;
			txtRefNo.Text = string.Empty;
			txtComments.Text = string.Empty;
			lblOrderNo.Text = string.Empty;
			dtpOrderDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpDeliveryDate.Value = CBOCollectionDAL.GetServerDateTime();
			chkOrderStatus.Checked = false;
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
			txtEmployeeCode.EmployeeID = 0;
			txtEmployeeCode.Text = "";
			txtEmployeeCode.EmployeeType = "";
			txtEmployeeName.Text = "";
			GetDetailRecords();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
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
					if (dialogResult == DialogResult.Yes && new AdvanceOrderingDAL().Add(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[1].Value, mobjModel.OrderID, TextCompare: false))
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
		btnPrintOrder.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnPrintOrder.ImageKey = "Print";
		btnPrintOrderNew.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnPrintOrderNew.ImageKey = "Print";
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
				if (TabAdvanceOrdering.SelectedIndex == 2)
				{
					ShowDetail("ButtonClick");
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndUpdateValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new AdvanceOrderingDAL().Update(mobjModel))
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[1].Value, mobjModel.OrderID, TextCompare: false))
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
			hashtable.Add("ReportPath", "\\Shop Activiites\\crptAdvanceOrder.rpt");
			hashtable.Add("@Flag", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0, 0, 1)));
			hashtable.Add("@OrderId", mobjModel.OrderID);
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

	private void btnPrintOrder_Click(object sender, EventArgs e)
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

	private void chkViewAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(checkBox.Text, "All Date", TextCompare: false) == 0)
			{
				if (checkBox.Checked)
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

	private void dtpFirst_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFirst.Value.Date, dtpEnd.Value.Date) <= 0 && TabAdvanceOrdering.SelectedIndex == 2)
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

	private void dtpEnd_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFirst.Value.Date, dtpEnd.Value.Date) <= 0 && TabAdvanceOrdering.SelectedIndex == 2)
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

	private void frmAdvanceOrdering_Activated(object sender, EventArgs e)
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

	private void frmAdvanceOrdering_KeyDown(object sender, KeyEventArgs e)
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
					if (TabAdvanceOrdering.SelectedIndex == 0)
					{
						TabAdvanceOrdering.SelectedTab = TabPgAdvanceOrdering;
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
			else if (e.KeyCode == Keys.F9)
			{
				grdDtlRecord.Focus();
				grdDtlRecord.Col = 7;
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

	private void frmAdvanceOrdering_Load(object sender, EventArgs e)
	{
		try
		{
			cmbStatus.SelectedIndex = 0;
			UiCtrlScreenLock.Visible = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			uiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			ReSetControls();
			dtpFirst.Value = CBOCollectionDAL.GetServerDateTime();
			dtpEnd.Value = CBOCollectionDAL.GetServerDateTime();
			chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
			GetAllRecords();
			bool result = default(bool);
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
			btnHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\Help.ico");
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				UiCtrlCustomerCode1.btnAddCustomer.Enabled = true;
			}
			txtEmployeeCode.ShowSalesPersonOnly = true;
			txtEmployeeCode.FilterByShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecord_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			TabAdvanceOrdering.SelectedIndex = 0;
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

	private void grdAllRecord_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabAdvanceOrdering.SelectedIndex == 2)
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
			int columnIndex = 8;
			if ((e.Column.Index == 7) | (e.Column.Index == 6))
			{
				GridEX gridEX = grdDtlRecord;
				gridEX.SetValue(columnIndex, Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(7))) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(gridEX.GetValue(6))));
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
			if (Mode == 1 && Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdDtlRecord.GetValue(0))) > 0 && !new AdvanceOrderingDAL().IsValidateForDeleteItem(intPkId, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToDouble(grdDtlRecord.GetValue(1))))
			{
				return;
			}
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

	private void grdDtlRecord_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.Asc(e.KeyChar) != 8)
		{
			string @string = "0123456789.";
			if (Strings.InStr(1, @string, Conversions.ToString(e.KeyChar)) == 0)
			{
				e.Handled = true;
			}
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

	private void TabAdvanceOrdering_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (e.TabPage == tabPgRecord)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else if (grdAllRecord.RecordCount == 0)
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GetDetailRecords();
			if (chkKeepFocus.Checked)
			{
				ActiveControl = lblProduct;
				SendKeys.Send("{Tab}");
			}
			else
			{
				SendKeys.Send("{F9}");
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

	public void UiCtrlScreenLock_GetLogIn()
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

	private void GetDetailRecords(string Condition = "")
	{
		try
		{
			if (grdDtlRecord.RecordCount > 0)
			{
				DataTable dataTable = (DataTable)grdDtlRecord.DataSource;
				MessageBoxButtons messageBoxButtons = default(MessageBoxButtons);
				foreach (DataRow row in dataTable.Rows)
				{
					if (row.RowState != DataRowState.Deleted && uiCtrlProductCode.ProductItemID == Conversions.ToInteger(row["Product Item ID"].ToString()))
					{
						if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsShowMessageonduplicateEntry")))
						{
							messageBoxButtons = (MessageBoxButtons)MessageBox.Show("This product is already entered. Current Qty is " + row["Order Qty"].ToString() + ", Do you want to add more quantity?", "Confirmation", MessageBoxButtons.YesNo);
						}
						if (messageBoxButtons == (MessageBoxButtons)6)
						{
							row["Order Qty"] = checked(Conversions.ToInteger(row["Order Qty"].ToString()) + 1);
							row["Total"] = Convert.ToDouble(row["Order Qty"].ToString()) * Convert.ToDouble(row["Product Rate"].ToString());
							grdDtlRecord.Refresh();
							return;
						}
						break;
					}
				}
			}
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			DataTable detail = new AdvanceOrderingDAL().GetDetail(shopID, uiCtrlProductCode.ProductItemID);
			if (detail.Rows.Count > 0)
			{
				if (uiCtrlProductCode.WhichKeyPressed == uiCtrlProductCode.SKUShopWiseHelpKeyWithQty)
				{
					detail.Rows[0][7] = uiCtrlProductCode.Qty;
					detail.Rows[0][8] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(detail.Rows[0][7])) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(detail.Rows[0][6]));
				}
				else
				{
					detail.Rows[0][7] = 1;
					detail.Rows[0][8] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(detail.Rows[0][7])) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(detail.Rows[0][6]));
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
			rootTable.Columns[9].FormatString = "";
			rootTable.Columns[9].Visible = false;
			rootTable.Columns[3].Visible = chkProductDetail.Checked;
			rootTable.Columns[4].Visible = chkProductDetail.Checked;
			rootTable.Columns[5].Visible = chkProductDetail.Checked;
			rootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[7].TextAlignment = TextAlignment.Far;
			rootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[7].MaxLength = 8;
			rootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[6].TextAlignment = TextAlignment.Far;
			rootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			rootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
			rootTable.Columns[8].TextAlignment = TextAlignment.Far;
			rootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			rootTable.Columns[1].Selectable = false;
			rootTable.Columns[2].Selectable = false;
			rootTable.Columns[3].Selectable = false;
			rootTable.Columns[5].Selectable = false;
			rootTable.Columns[4].Selectable = false;
			rootTable.Columns[8].Selectable = false;
			rootTable.Columns[6].Selectable = false;
			rootTable.Columns[7].Selectable = true;
			rootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			rootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			rootTable.Columns[6].Selectable = true;
			rootTable.Columns[6].EditType = EditType.TextBox;
			rootTable.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
			if (grdAllRecord.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecord.Row = checked(grdAllRecord.Row - 1);
			}
			else if (grdAllRecord.GetRow().RowType != RowType.FilterRow)
			{
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(1).ToString()), 0, Convert.ToInt32(grdAllRecord.GetValue(1).ToString())));
				txtRefNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(4).ToString()), " ", grdAllRecord.GetValue(4).ToString()));
				txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(12).ToString()), " ", grdAllRecord.GetValue(12).ToString()));
				txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(6).ToString()), " ", grdAllRecord.GetValue(6).ToString()));
				UiCtrlCustomerCode1.txtCustomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(7).ToString()), " ", grdAllRecord.GetValue(7).ToString()));
				UiCtrlCustomerCode1.CustomerID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(5))), 0, RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(5))));
				UiCtrlCustomerCode1.SelectedCustomerShopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(13))), 0, RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(13))));
				txtEmployeeCode.txtEmployeeCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(15).ToString()), " ", grdAllRecord.GetValue(15).ToString()));
				txtEmployeeCode.EmployeeID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(14))), 0, RuntimeHelpers.GetObjectValue(grdAllRecord.GetValue(14))));
				txtEmployeeName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(16).ToString()), " ", grdAllRecord.GetValue(16).ToString()));
				dtpOrderDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(2).ToString()), " ", grdAllRecord.GetValue(2).ToString()));
				dtpDeliveryDate.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(8).ToString()), " ", grdAllRecord.GetValue(8).ToString()));
				chkOrderStatus.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecord.GetValue(11).ToString(), "Open", TextCompare: false) == 0, false, true));
				lblOrderNo.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(3).ToString()), " ", grdAllRecord.GetValue(3).ToString()));
				uiCtrlProductCode.ProductCode = string.Empty;
				uiCtrlProductCode.Text = string.Empty;
				strDeletedIds = string.Empty;
				DataTable dataSource = new AdvanceOrderingDAL().RetrieveRecord(intPkId, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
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

	private void LoadProducts()
	{
		try
		{
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			AdvanceOrderingDAL instance = new AdvanceOrderingDAL();
			object[] array = new object[2] { shopID, null };
			object instance2 = ctrlProductSelection();
			array[1] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance2, null, "WhereString", new object[0], null, null, null));
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, true };
			object obj = NewLateBinding.LateGet(instance, null, "GetDetail", array2, null, null, array3);
			if (array3[0])
			{
				shopID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
			}
			if (array3[1])
			{
				NewLateBinding.LateSetComplex(instance2, null, "WhereString", new object[1] { RuntimeHelpers.GetObjectValue(array2[1]) }, null, null, OptimisticSet: true, RValueBase: true);
			}
			DataTable dataTable = (DataTable)obj;
			if (dataTable.Rows.Count == 0)
			{
				grdDtlRecord.DataSource = dataTable;
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				Cursor = Cursors.Default;
			}
			else
			{
				grdDtlRecord.DataSource = dataTable;
				Cursor = Cursors.Default;
				TabAdvanceOrdering.SelectedIndex = 1;
			}
			grdDtlRecord.RetrieveStructure();
			ApplyDetailGridSettings();
			if (grdDtlRecord.RecordCount > 1)
			{
				grdDtlRecord.MoveLast();
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
	}

	private void FillModelDetail(ref AdvanceOrdering mObjModel, DataTable dtSet, string RowState)
	{
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			AdvanceOrdering advanceOrdering = mObjModel;
			foreach (DataRow row in dtSet.Rows)
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Order Qty"])) > 0)
				{
					advanceOrdering.AODetail = new AdvanceOrderingDetail();
					if (Mode == 1)
					{
						advanceOrdering.AODetail.Order_Detail_ID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["OrderDetailID"])), 0, RuntimeHelpers.GetObjectValue(row["OrderDetailID"])));
					}
					advanceOrdering.AODetail.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product Item ID"]));
					advanceOrdering.AODetail.order_Qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Order Qty"]));
					advanceOrdering.AODetail.Product_Unit_Price = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Product Rate"]));
					advanceOrdering.AODetail.shop_ID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					advanceOrdering.AODetail.RowState = RowState;
					advanceOrdering.AdvanceOrderDetail.Add(advanceOrdering.AODetail);
				}
				else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Mode == 1, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreater(row["OrderDetailID"], 0, TextCompare: false))))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(advanceOrdering.DeletedIDs, string.Empty, TextCompare: false) == 0)
					{
						advanceOrdering.DeletedIDs = row["OrderDetailID"].ToString();
					}
					else
					{
						advanceOrdering.DeletedIDs = advanceOrdering.DeletedIDs + "," + row["OrderDetailID"].ToString();
					}
				}
			}
			advanceOrdering = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnAddCustomer_Click(object sender, EventArgs e)
	{
		try
		{
			frmHelpAddNewCustomer frmHelpAddNewCustomer2 = new frmHelpAddNewCustomer();
			frmHelpAddNewCustomer2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpAddNewCustomer2, frmHelpAddNewCustomer2.Name);
			frmHelpAddNewCustomer2.ShowDialog();
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Refreshing Customer's collection", this);
				Application.DoEvents();
				ModUtlGlobalFunctions.AddCustomersListToHashTable();
				ModUtlGlobalFunctions.AddCustomersSecurityListToHashTable();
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
				FillCombos();
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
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

	private void cboCustomer_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F2)
			{
				btnAddCustomer_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			else if (e.KeyCode == Keys.F9)
			{
				grdDtlRecord.Focus();
				grdDtlRecord.Col = 7;
				grdDtlRecord.MoveLast();
			}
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
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadData_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("OrderDetailId", typeof(long));
				dataTable.Columns.Add("Product Item Id", typeof(long));
				dataTable.Columns.Add("ProductCode", typeof(string));
				dataTable.Columns.Add("ProductName", typeof(string));
				dataTable.Columns.Add("Size", typeof(string));
				dataTable.Columns.Add("Color", typeof(string));
				dataTable.Columns.Add("Product Rate", typeof(double));
				dataTable.Columns.Add("Order Qty", typeof(double));
				dataTable.Columns.Add("Total", typeof(double));
				dataTable.Columns.Add("ProductType", typeof(long));
				grdDtlRecord.DataSource = null;
				StringBuilder stringBuilder = new StringBuilder();
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "Text (*.txt)|*.txt";
				openFileDialog.FilterIndex = 0;
				openFileDialog.ShowDialog();
				string fileName = openFileDialog.FileName;
				int num = 0;
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(fileName, "", TextCompare: false) == 0)
				{
					return;
				}
				StreamReader streamReader = File.OpenText(fileName);
				string[] array = null;
				string[] array2 = null;
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
				while (streamReader.Peek() != -1)
				{
					string text = streamReader.ReadLine().Trim();
					if (Strings.Len(text.ToString()) <= 0)
					{
						continue;
					}
					array = text.Split(',');
					int num2 = array.Length - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Information.UBound(array) == 1 && num3 == 0 && Conversions.ToDouble(array[1]) > 0.0)
						{
							DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product code] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
							if (filterDataFromDataTable.Count <= 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled"), "True", TextCompare: false) == 0)
								{
									filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
									if (filterDataFromDataTable.Count == 0)
									{
										filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code 2] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
									}
									if (filterDataFromDataTable.Count == 0)
									{
										filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code 3] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
									}
									if (filterDataFromDataTable.Count == 0)
									{
										filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code 4] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
									}
									if (filterDataFromDataTable.Count == 0)
									{
										filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Customer SKU code 5] = '" + Strings.Replace(array[0].ToString(), "'", "''") + "'  ");
									}
									if (filterDataFromDataTable.Count > 0)
									{
										AdvanceOrderingDAL instance = new AdvanceOrderingDAL();
										object[] array3 = new object[2];
										Shop shopInfo = ModUtlVariables.gObjUserInfo.ShopInfo;
										array3[0] = shopInfo.ShopID;
										DataRow dataRow = filterDataFromDataTable.ToTable().Rows[0];
										int columnIndex = 1;
										array3[1] = RuntimeHelpers.GetObjectValue(dataRow[columnIndex]);
										object[] array4 = array3;
										bool[] array5 = new bool[2] { true, true };
										object obj = NewLateBinding.LateGet(instance, null, "GetDetail", array4, null, null, array5);
										if (array5[0])
										{
											shopInfo.ShopID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(int));
										}
										if (array5[1])
										{
											dataRow[columnIndex] = RuntimeHelpers.GetObjectValue(array4[1]);
										}
										DataTable dataTable2 = (DataTable)obj;
										if (dataTable2.Rows.Count <= 0)
										{
										}
									}
									else
									{
										stringBuilder.AppendLine(array[0].ToString());
									}
								}
								else
								{
									stringBuilder.AppendLine(array[0].ToString());
								}
							}
							if (filterDataFromDataTable.Count > 0)
							{
								DataTable detail = new AdvanceOrderingDAL().GetDetail(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(filterDataFromDataTable.ToTable().Rows[0][1]));
								if (detail.Rows.Count > 0)
								{
									DataRow dataRow2 = dataTable.NewRow();
									dataRow2[0] = RuntimeHelpers.GetObjectValue(detail.Rows[0][0]);
									dataRow2[1] = RuntimeHelpers.GetObjectValue(detail.Rows[0][1]);
									dataRow2[2] = RuntimeHelpers.GetObjectValue(detail.Rows[0][2]);
									dataRow2[3] = RuntimeHelpers.GetObjectValue(detail.Rows[0][3]);
									dataRow2[4] = RuntimeHelpers.GetObjectValue(detail.Rows[0][4]);
									dataRow2[5] = RuntimeHelpers.GetObjectValue(detail.Rows[0][5]);
									dataRow2[6] = RuntimeHelpers.GetObjectValue(detail.Rows[0][6]);
									dataRow2[7] = RuntimeHelpers.GetObjectValue(detail.Rows[0][7]);
									dataRow2[8] = RuntimeHelpers.GetObjectValue(detail.Rows[0][8]);
									dataRow2[9] = RuntimeHelpers.GetObjectValue(detail.Rows[0][9]);
									dataRow2[7] = array[1].ToString();
									dataRow2[8] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2[7], dataRow2[6]);
									dataTable.Rows.Add(dataRow2);
								}
							}
						}
						num3++;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\ProductsNotFound.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\ProductsNotFound.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\ProductsNotFound.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.AutoFlush = true;
					stringBuilder = null;
					streamWriter.Close();
					ModUtlGlobalFunctions.ShowInformationMessage("Some products are not found. Please read 'ProductsNotFound.txt' file at the following path:  " + Application.StartupPath);
				}
				grdDtlRecord.DataSource = null;
				grdDtlRecord.DataSource = dataTable;
				grdDtlRecord.RetrieveStructure();
				ApplyDetailGridSettings();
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

	private object ctrlProductSelection()
	{
		throw new NotImplementedException();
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

	private void btnPrintOrderNew_Click(object sender, EventArgs e)
	{
	}

	private void txtEmployeeCode_GetEmployee(uiCtrlEmployeeCode sender)
	{
		try
		{
			if ((txtEmployeeCode.EmployeeID > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmployeeCode.EmployeeType, "Salesperson", TextCompare: false) == 0) ? true : false)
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
}
