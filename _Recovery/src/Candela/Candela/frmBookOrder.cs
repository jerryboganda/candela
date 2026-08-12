using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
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
public class frmBookOrder : Form, IGeneral
{
	private enum EnumGridProducts
	{
		ProductItemId,
		ProductCode,
		ProductName,
		Stock,
		Qty,
		Price,
		Total,
		Delete
	}

	public enum EnumGridRgularOrderMaster
	{
		OrderID,
		ShopID,
		CustomerID,
		CustomerName,
		CallingNo,
		CustomerNo,
		PatientID,
		PatientName,
		DoctorID,
		DoctorName,
		IsRegular,
		DueDate,
		RegularId,
		IntervalDays,
		PrescriptionExpiry,
		Comments,
		Update,
		Load,
		Pic,
		LoadPic
	}

	public enum EnumGridRgularOrderDetail
	{
		OrderID,
		ShopID,
		CustomerID,
		Product,
		ProductItemID,
		Quantity,
		Price
	}

	public enum EnumLoadOrder
	{
		OrderID,
		ShopID,
		PatientID,
		DoctorID,
		SMSCommNumeber,
		PrescriptionImagePath,
		PrescriptionExpiry,
		isRegular,
		IntervalDays,
		DueDate,
		Comments,
		ProductItemId,
		ProductCode,
		ProductName,
		Stock,
		Qty,
		Price,
		Total,
		Delete
	}

	public enum EnumGridRecentOrders
	{
		OrderID,
		ShopID,
		OrderDate,
		ShopName,
		CustomerID,
		CustomerName,
		CallingNo,
		Address,
		CustomerNo,
		PatientID,
		PatientName,
		DoctorID,
		DoctorName,
		IsRegualr,
		Status,
		Amount,
		ReturnValue,
		NetAmount,
		SaleInvoiceNo,
		ReturnInvoiceNo,
		DueDate,
		IntervalDays,
		Comments
	}

	public enum EnumGridDetail
	{
		OrderID,
		ShopID,
		CustomerID,
		Product,
		ProductItemID,
		Qunatity,
		Price,
		NetAmount,
		ReturnQty,
		RetrunAmount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabBookOrder")]
	private TabControl _TabBookOrder;

	[AccessedThroughProperty("TabPgBookOrder")]
	private TabPage _TabPgBookOrder;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblCustomerNo")]
	private Label _lblCustomerNo;

	[AccessedThroughProperty("txtCustomerNo")]
	private TextBox _txtCustomerNo;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdProducts")]
	private GridEX _grdProducts;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnSearchCustomer")]
	private Button _btnSearchCustomer;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("txtCity")]
	private TextBox _txtCity;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("cmbPatients")]
	private ComboBox _cmbPatients;

	[AccessedThroughProperty("lblPatients")]
	private Label _lblPatients;

	[AccessedThroughProperty("lblDoctors")]
	private Label _lblDoctors;

	[AccessedThroughProperty("cmbDoctors")]
	private ComboBox _cmbDoctors;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("lblSMSNo")]
	private Label _lblSMSNo;

	[AccessedThroughProperty("lblImage")]
	private Label _lblImage;

	[AccessedThroughProperty("btnBrowse")]
	private Button _btnBrowse;

	[AccessedThroughProperty("txtPresImagepath")]
	private TextBox _txtPresImagepath;

	[AccessedThroughProperty("chkisRegular")]
	private CheckBox _chkisRegular;

	[AccessedThroughProperty("dtpExpiryDate")]
	private DateTimePicker _dtpExpiryDate;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtIntervalDays")]
	private TextBox _txtIntervalDays;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtDescription")]
	private TextBox _txtDescription;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("chkHold")]
	private CheckBox _chkHold;

	[AccessedThroughProperty("lblProducts")]
	private Label _lblProducts;

	[AccessedThroughProperty("cmbBranch")]
	private ComboBox _cmbBranch;

	[AccessedThroughProperty("lblDueDate")]
	private Label _lblDueDate;

	[AccessedThroughProperty("dtpDueDate")]
	private DateTimePicker _dtpDueDate;

	[AccessedThroughProperty("cmbSMSNo")]
	private ComboBox _cmbSMSNo;

	[AccessedThroughProperty("btnCheckStock")]
	private Button _btnCheckStock;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("btnAddPatient")]
	private Button _btnAddPatient;

	[AccessedThroughProperty("btnAddDoctors")]
	private Button _btnAddDoctors;

	[AccessedThroughProperty("NotifyIcon1")]
	private NotifyIcon _NotifyIcon1;

	[AccessedThroughProperty("dlgPrescriptionImage")]
	private OpenFileDialog _dlgPrescriptionImage;

	[AccessedThroughProperty("FileSystemWatcher1")]
	private FileSystemWatcher _FileSystemWatcher1;

	[AccessedThroughProperty("lblTopRecords")]
	private Label _lblTopRecords;

	[AccessedThroughProperty("cmbTopRecods")]
	private ComboBox _cmbTopRecods;

	[AccessedThroughProperty("grdRegularOrders")]
	private GridEX _grdRegularOrders;

	[AccessedThroughProperty("TabPgSearchOrders")]
	private TabPage _TabPgSearchOrders;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkAllUsers")]
	private CheckBox _chkAllUsers;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("btnSearchOrders")]
	private Button _btnSearchOrders;

	[AccessedThroughProperty("CachedcrptPosDayEndClosingReport1")]
	private CachedcrptPosDayEndClosingReport _CachedcrptPosDayEndClosingReport1;

	[AccessedThroughProperty("grdSearchedOrders")]
	private GridEX _grdSearchedOrders;

	[AccessedThroughProperty("txtOrderNo")]
	private TextBox _txtOrderNo;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("dtpDateFrom")]
	private DateTimePicker _dtpDateFrom;

	[AccessedThroughProperty("dtpDateTo")]
	private DateTimePicker _dtpDateTo;

	[AccessedThroughProperty("btnOrderActualValue")]
	private Button _btnOrderActualValue;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("txtCustomerCode")]
	private uiCtrlCustomerCode _txtCustomerCode;

	private NameValueCollection mobjControlList;

	private BookOrder mobjModel;

	private int intPkId;

	private int CustomerId;

	private int CustomerShopId;

	private string strPItemIds;

	private int count;

	private string[] numbers;

	private int RegularOrderID;

	private string ControlDrugItem;

	internal virtual TabControl TabBookOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabBookOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlEventHandler value2 = TabBookOrder_Selected;
			if (_TabBookOrder != null)
			{
				_TabBookOrder.Selected -= value2;
			}
			_TabBookOrder = value;
			if (_TabBookOrder != null)
			{
				_TabBookOrder.Selected += value2;
			}
		}
	}

	internal virtual TabPage TabPgBookOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBookOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBookOrder = value;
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

	internal virtual TextBox txtCustomerNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCustomerNo_KeyDown;
			EventHandler value3 = txtCustomerNo_Leave;
			KeyPressEventHandler value4 = txtCustomerNo_KeyPress;
			if (_txtCustomerNo != null)
			{
				_txtCustomerNo.KeyDown -= value2;
				_txtCustomerNo.Leave -= value3;
				_txtCustomerNo.KeyPress -= value4;
			}
			_txtCustomerNo = value;
			if (_txtCustomerNo != null)
			{
				_txtCustomerNo.KeyDown += value2;
				_txtCustomerNo.Leave += value3;
				_txtCustomerNo.KeyPress += value4;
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

	internal virtual GridEX grdProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdProducts_UpdatingCell;
			ColumnActionEventHandler value3 = grdProducts_CellUpdated;
			ColumnActionEventHandler value4 = grdProducts_ColumnButtonClick;
			if (_grdProducts != null)
			{
				_grdProducts.UpdatingCell -= value2;
				_grdProducts.CellUpdated -= value3;
				_grdProducts.ColumnButtonClick -= value4;
			}
			_grdProducts = value;
			if (_grdProducts != null)
			{
				_grdProducts.UpdatingCell += value2;
				_grdProducts.CellUpdated += value3;
				_grdProducts.ColumnButtonClick += value4;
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

	internal virtual Button btnSearchCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchCustomer_Click;
			if (_btnSearchCustomer != null)
			{
				_btnSearchCustomer.Click -= value2;
			}
			_btnSearchCustomer = value;
			if (_btnSearchCustomer != null)
			{
				_btnSearchCustomer.Click += value2;
			}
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

	internal virtual TextBox txtAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAddress = value;
		}
	}

	internal virtual TextBox txtCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCity = value;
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
			EventHandler value2 = txtName_TextChanged;
			if (_txtName != null)
			{
				_txtName.TextChanged -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.TextChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbPatients
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPatients;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPatients = value;
		}
	}

	internal virtual Label lblPatients
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPatients;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPatients = value;
		}
	}

	internal virtual Label lblDoctors
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDoctors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDoctors = value;
		}
	}

	internal virtual ComboBox cmbDoctors
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDoctors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDoctors = value;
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

	internal virtual Label lblSMSNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSMSNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSMSNo = value;
		}
	}

	internal virtual Label lblImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblImage = value;
		}
	}

	internal virtual Button btnBrowse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBrowse_Click;
			if (_btnBrowse != null)
			{
				_btnBrowse.Click -= value2;
			}
			_btnBrowse = value;
			if (_btnBrowse != null)
			{
				_btnBrowse.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPresImagepath
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPresImagepath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPresImagepath = value;
		}
	}

	internal virtual CheckBox chkisRegular
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkisRegular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkisRegular_CheckedChanged;
			if (_chkisRegular != null)
			{
				_chkisRegular.CheckedChanged -= value2;
			}
			_chkisRegular = value;
			if (_chkisRegular != null)
			{
				_chkisRegular.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpExpiryDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpExpiryDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpExpiryDate = value;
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

	internal virtual TextBox txtIntervalDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIntervalDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtIntervalDays_Leave;
			KeyPressEventHandler value3 = txtIntervalDays_KeyPress;
			if (_txtIntervalDays != null)
			{
				_txtIntervalDays.Leave -= value2;
				_txtIntervalDays.KeyPress -= value3;
			}
			_txtIntervalDays = value;
			if (_txtIntervalDays != null)
			{
				_txtIntervalDays.Leave += value2;
				_txtIntervalDays.KeyPress += value3;
			}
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

	internal virtual TextBox txtDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDescription = value;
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

	internal virtual CheckBox chkHold
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHold_CheckedChanged;
			if (_chkHold != null)
			{
				_chkHold.CheckedChanged -= value2;
			}
			_chkHold = value;
			if (_chkHold != null)
			{
				_chkHold.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProducts = value;
		}
	}

	internal virtual ComboBox cmbBranch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBranch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbBranch_SelectedIndexChanged;
			if (_cmbBranch != null)
			{
				_cmbBranch.SelectedIndexChanged -= value2;
			}
			_cmbBranch = value;
			if (_cmbBranch != null)
			{
				_cmbBranch.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblDueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDueDate = value;
		}
	}

	internal virtual DateTimePicker dtpDueDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDueDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDueDate = value;
		}
	}

	internal virtual ComboBox cmbSMSNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSMSNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSMSNo = value;
		}
	}

	internal virtual Button btnCheckStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheckStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheckStock_Click;
			if (_btnCheckStock != null)
			{
				_btnCheckStock.Click -= value2;
			}
			_btnCheckStock = value;
			if (_btnCheckStock != null)
			{
				_btnCheckStock.Click += value2;
			}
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

	internal virtual Button btnAddPatient
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddPatient;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddPatient_Click;
			if (_btnAddPatient != null)
			{
				_btnAddPatient.Click -= value2;
			}
			_btnAddPatient = value;
			if (_btnAddPatient != null)
			{
				_btnAddPatient.Click += value2;
			}
		}
	}

	internal virtual Button btnAddDoctors
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddDoctors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddDoctors_Click;
			if (_btnAddDoctors != null)
			{
				_btnAddDoctors.Click -= value2;
			}
			_btnAddDoctors = value;
			if (_btnAddDoctors != null)
			{
				_btnAddDoctors.Click += value2;
			}
		}
	}

	internal virtual NotifyIcon NotifyIcon1
	{
		[DebuggerNonUserCode]
		get
		{
			return _NotifyIcon1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NotifyIcon1 = value;
		}
	}

	internal virtual OpenFileDialog dlgPrescriptionImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgPrescriptionImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dlgPrescriptionImage = value;
		}
	}

	internal virtual FileSystemWatcher FileSystemWatcher1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FileSystemWatcher1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			FileSystemEventHandler value2 = FileSystemWatcher1_Changed;
			if (_FileSystemWatcher1 != null)
			{
				_FileSystemWatcher1.Changed -= value2;
			}
			_FileSystemWatcher1 = value;
			if (_FileSystemWatcher1 != null)
			{
				_FileSystemWatcher1.Changed += value2;
			}
		}
	}

	internal virtual Label lblTopRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTopRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTopRecords = value;
		}
	}

	internal virtual ComboBox cmbTopRecods
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTopRecods;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbTopRecods_SelectedIndexChanged;
			if (_cmbTopRecods != null)
			{
				_cmbTopRecods.SelectedIndexChanged -= value2;
			}
			_cmbTopRecods = value;
			if (_cmbTopRecods != null)
			{
				_cmbTopRecods.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual GridEX grdRegularOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdRegularOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = grdRegularOrders_RowDoubleClick;
			ColumnActionEventHandler value3 = grdRegularOrders_ColumnButtonClick;
			if (_grdRegularOrders != null)
			{
				_grdRegularOrders.RowDoubleClick -= value2;
				_grdRegularOrders.ColumnButtonClick -= value3;
			}
			_grdRegularOrders = value;
			if (_grdRegularOrders != null)
			{
				_grdRegularOrders.RowDoubleClick += value2;
				_grdRegularOrders.ColumnButtonClick += value3;
			}
		}
	}

	internal virtual TabPage TabPgSearchOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSearchOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSearchOrders = value;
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

	internal virtual CheckBox chkAllUsers
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllUsers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAllUsers = value;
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

	internal virtual Button btnSearchOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchOrders_Click;
			if (_btnSearchOrders != null)
			{
				_btnSearchOrders.Click -= value2;
			}
			_btnSearchOrders = value;
			if (_btnSearchOrders != null)
			{
				_btnSearchOrders.Click += value2;
			}
		}
	}

	internal virtual CachedcrptPosDayEndClosingReport CachedcrptPosDayEndClosingReport1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CachedcrptPosDayEndClosingReport1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CachedcrptPosDayEndClosingReport1 = value;
		}
	}

	internal virtual GridEX grdSearchedOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearchedOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSearchedOrders = value;
		}
	}

	internal virtual TextBox txtOrderNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOrderNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOrderNo = value;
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

	internal virtual DateTimePicker dtpDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDateFrom = value;
		}
	}

	internal virtual DateTimePicker dtpDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDateTo = value;
		}
	}

	internal virtual Button btnOrderActualValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOrderActualValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOrderActualValue_Click;
			if (_btnOrderActualValue != null)
			{
				_btnOrderActualValue.Click -= value2;
			}
			_btnOrderActualValue = value;
			if (_btnOrderActualValue != null)
			{
				_btnOrderActualValue.Click += value2;
			}
		}
	}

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

	public frmBookOrder()
	{
		base.Resize += frmDefCity_Resize;
		base.Load += frmDefCity_Load;
		base.Activated += frmDefCity_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		base.FormClosing += frmDefCity_FormClosing;
		__ENCAddToList(this);
		CustomerId = 0;
		CustomerShopId = 0;
		strPItemIds = string.Empty;
		count = 0;
		numbers = new string[0];
		ControlDrugItem = "NONE";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmBookOrder));
		this.TabBookOrder = new System.Windows.Forms.TabControl();
		this.TabPgBookOrder = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdRegularOrders = new Janus.Windows.GridEX.GridEX();
		this.grdProducts = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblProducts = new System.Windows.Forms.Label();
		this.chkHold = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.btnOrderActualValue = new System.Windows.Forms.Button();
		this.lblTopRecords = new System.Windows.Forms.Label();
		this.cmbTopRecods = new System.Windows.Forms.ComboBox();
		this.btnCheckStock = new System.Windows.Forms.Button();
		this.btnAddDoctors = new System.Windows.Forms.Button();
		this.btnAddPatient = new System.Windows.Forms.Button();
		this.lblDueDate = new System.Windows.Forms.Label();
		this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
		this.cmbSMSNo = new System.Windows.Forms.ComboBox();
		this.txtDescription = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtIntervalDays = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.dtpExpiryDate = new System.Windows.Forms.DateTimePicker();
		this.Label5 = new System.Windows.Forms.Label();
		this.chkisRegular = new System.Windows.Forms.CheckBox();
		this.btnBrowse = new System.Windows.Forms.Button();
		this.txtPresImagepath = new System.Windows.Forms.TextBox();
		this.lblImage = new System.Windows.Forms.Label();
		this.lblSMSNo = new System.Windows.Forms.Label();
		this.lblPatients = new System.Windows.Forms.Label();
		this.cmbPatients = new System.Windows.Forms.ComboBox();
		this.lblDoctors = new System.Windows.Forms.Label();
		this.cmbDoctors = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cmbBranch = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.TextBox();
		this.txtCity = new System.Windows.Forms.TextBox();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnSearchCustomer = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtCustomerNo = new System.Windows.Forms.TextBox();
		this.lblCustomerNo = new System.Windows.Forms.Label();
		this.TabPgSearchOrders = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.btnSearchOrders = new System.Windows.Forms.Button();
		this.chkAllUsers = new System.Windows.Forms.CheckBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.grdSearchedOrders = new Janus.Windows.GridEX.GridEX();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.txtOrderNo = new System.Windows.Forms.TextBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
		this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.dlgPrescriptionImage = new System.Windows.Forms.OpenFileDialog();
		this.FileSystemWatcher1 = new System.IO.FileSystemWatcher();
		this.CachedcrptPosDayEndClosingReport1 = new Candela.CachedcrptPosDayEndClosingReport();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.txtCustomerCode = new Candela.uiCtrlCustomerCode();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.TabBookOrder.SuspendLayout();
		this.TabPgBookOrder.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdRegularOrders).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdProducts).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgSearchOrders.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearchedOrders).BeginInit();
		this.GroupBox8.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.FileSystemWatcher1).BeginInit();
		this.SuspendLayout();
		this.TabBookOrder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabBookOrder.Controls.Add(this.TabPgBookOrder);
		this.TabBookOrder.Controls.Add(this.TabPgSearchOrders);
		System.Windows.Forms.TabControl tabBookOrder = this.TabBookOrder;
		System.Drawing.Point location = new System.Drawing.Point(7, 12);
		tabBookOrder.Location = location;
		System.Windows.Forms.TabControl tabBookOrder2 = this.TabBookOrder;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabBookOrder2.Margin = margin;
		this.TabBookOrder.Name = "TabBookOrder";
		System.Windows.Forms.TabControl tabBookOrder3 = this.TabBookOrder;
		location = new System.Drawing.Point(0, 0);
		tabBookOrder3.Padding = location;
		this.TabBookOrder.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabBookOrder4 = this.TabBookOrder;
		System.Drawing.Size size = new System.Drawing.Size(1010, 552);
		tabBookOrder4.Size = size;
		this.TabBookOrder.TabIndex = 0;
		this.TabPgBookOrder.Controls.Add(this.GroupBox2);
		this.TabPgBookOrder.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgBookOrder = this.TabPgBookOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgBookOrder.Location = location;
		System.Windows.Forms.TabPage tabPgBookOrder2 = this.TabPgBookOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabPgBookOrder2.Margin = margin;
		this.TabPgBookOrder.Name = "TabPgBookOrder";
		System.Windows.Forms.TabPage tabPgBookOrder3 = this.TabPgBookOrder;
		size = new System.Drawing.Size(1002, 526);
		tabPgBookOrder3.Size = size;
		this.TabPgBookOrder.TabIndex = 0;
		this.TabPgBookOrder.Text = "Book Order";
		this.TabPgBookOrder.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdRegularOrders);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox2.Controls.Add(this.grdProducts);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 242);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(991, 281);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdRegularOrders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdRegularOrders.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdRegularOrders.EmptyRows = true;
		this.grdRegularOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdRegularOrders.GroupByBoxVisible = false;
		this.grdRegularOrders.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdRegularOrders;
		location = new System.Drawing.Point(571, 44);
		gridEX.Location = location;
		this.grdRegularOrders.Name = "grdRegularOrders";
		this.grdRegularOrders.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdRegularOrders;
		size = new System.Drawing.Size(411, 231);
		gridEX2.Size = size;
		this.grdRegularOrders.TabIndex = 7;
		this.grdRegularOrders.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdRegularOrders.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grdProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProducts.EmptyRows = true;
		this.grdProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProducts.GroupByBoxVisible = false;
		this.grdProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdProducts;
		location = new System.Drawing.Point(6, 45);
		gridEX3.Location = location;
		this.grdProducts.Name = "grdProducts";
		this.grdProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdProducts;
		size = new System.Drawing.Size(559, 230);
		gridEX4.Size = size;
		this.grdProducts.TabIndex = 4;
		this.grdProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProducts.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.lblProducts);
		this.GroupBox1.Controls.Add(this.chkHold);
		this.GroupBox1.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.txtCustomerNo);
		this.GroupBox1.Controls.Add(this.lblCustomerNo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 4);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(991, 243);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.lblProducts.AutoSize = true;
		System.Windows.Forms.Label label = this.lblProducts;
		location = new System.Drawing.Point(38, 218);
		label.Location = location;
		this.lblProducts.Name = "lblProducts";
		System.Windows.Forms.Label label2 = this.lblProducts;
		size = new System.Drawing.Size(49, 13);
		label2.Size = size;
		this.lblProducts.TabIndex = 20;
		this.lblProducts.Text = "Products";
		System.Windows.Forms.CheckBox checkBox = this.chkHold;
		location = new System.Drawing.Point(301, 217);
		checkBox.Location = location;
		this.chkHold.Name = "chkHold";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHold;
		size = new System.Drawing.Size(48, 17);
		checkBox2.Size = size;
		this.chkHold.TabIndex = 19;
		this.chkHold.TabStop = false;
		this.chkHold.Text = "Hold";
		this.chkHold.UseVisualStyleBackColor = true;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.lblComments);
		this.GroupBox4.Controls.Add(this.txtComments);
		this.GroupBox4.Controls.Add(this.btnOrderActualValue);
		this.GroupBox4.Controls.Add(this.lblTopRecords);
		this.GroupBox4.Controls.Add(this.cmbTopRecods);
		this.GroupBox4.Controls.Add(this.btnCheckStock);
		this.GroupBox4.Controls.Add(this.btnAddDoctors);
		this.GroupBox4.Controls.Add(this.btnAddPatient);
		this.GroupBox4.Controls.Add(this.lblDueDate);
		this.GroupBox4.Controls.Add(this.dtpDueDate);
		this.GroupBox4.Controls.Add(this.cmbSMSNo);
		this.GroupBox4.Controls.Add(this.txtDescription);
		this.GroupBox4.Controls.Add(this.Label7);
		this.GroupBox4.Controls.Add(this.txtIntervalDays);
		this.GroupBox4.Controls.Add(this.Label6);
		this.GroupBox4.Controls.Add(this.dtpExpiryDate);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.chkisRegular);
		this.GroupBox4.Controls.Add(this.btnBrowse);
		this.GroupBox4.Controls.Add(this.txtPresImagepath);
		this.GroupBox4.Controls.Add(this.lblImage);
		this.GroupBox4.Controls.Add(this.lblSMSNo);
		this.GroupBox4.Controls.Add(this.lblPatients);
		this.GroupBox4.Controls.Add(this.cmbPatients);
		this.GroupBox4.Controls.Add(this.lblDoctors);
		this.GroupBox4.Controls.Add(this.cmbDoctors);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(368, 2);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(620, 241);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 17;
		this.GroupBox4.TabStop = false;
		this.lblComments.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblComments;
		location = new System.Drawing.Point(12, 140);
		label3.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label4 = this.lblComments;
		size = new System.Drawing.Size(85, 13);
		label4.Size = size;
		this.lblComments.TabIndex = 32;
		this.lblComments.Text = "Order Comments";
		this.txtComments.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(101, 137);
		textBox.Location = location;
		this.txtComments.MaxLength = 500;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(201, 61);
		textBox2.Size = size;
		this.txtComments.TabIndex = 8;
		System.Windows.Forms.Button button = this.btnOrderActualValue;
		location = new System.Drawing.Point(6, 210);
		button.Location = location;
		this.btnOrderActualValue.Name = "btnOrderActualValue";
		System.Windows.Forms.Button button2 = this.btnOrderActualValue;
		size = new System.Drawing.Size(108, 23);
		button2.Size = size;
		this.btnOrderActualValue.TabIndex = 30;
		this.btnOrderActualValue.TabStop = false;
		this.btnOrderActualValue.Text = "Order Actual Value";
		this.btnOrderActualValue.UseVisualStyleBackColor = true;
		this.lblTopRecords.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblTopRecords;
		location = new System.Drawing.Point(233, 214);
		label5.Location = location;
		this.lblTopRecords.Name = "lblTopRecords";
		System.Windows.Forms.Label label6 = this.lblTopRecords;
		size = new System.Drawing.Size(69, 13);
		label6.Size = size;
		this.lblTopRecords.TabIndex = 29;
		this.lblTopRecords.Text = "Top Records";
		this.cmbTopRecods.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbTopRecods.FormattingEnabled = true;
		this.cmbTopRecods.Items.AddRange(new object[4] { "10", "25", "50", "All" });
		System.Windows.Forms.ComboBox comboBox = this.cmbTopRecods;
		location = new System.Drawing.Point(308, 210);
		comboBox.Location = location;
		this.cmbTopRecods.Name = "cmbTopRecods";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbTopRecods;
		size = new System.Drawing.Size(51, 21);
		comboBox2.Size = size;
		this.cmbTopRecods.TabIndex = 25;
		this.cmbTopRecods.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnCheckStock;
		location = new System.Drawing.Point(120, 210);
		button3.Location = location;
		this.btnCheckStock.Name = "btnCheckStock";
		System.Windows.Forms.Button button4 = this.btnCheckStock;
		size = new System.Drawing.Size(108, 23);
		button4.Size = size;
		this.btnCheckStock.TabIndex = 21;
		this.btnCheckStock.TabStop = false;
		this.btnCheckStock.Text = "Check Stock";
		this.btnCheckStock.UseVisualStyleBackColor = true;
		this.btnAddDoctors.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddDoctors.BackgroundImage");
		this.btnAddDoctors.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddDoctors.ImageKey = "Help.ico";
		System.Windows.Forms.Button button5 = this.btnAddDoctors;
		location = new System.Drawing.Point(276, 34);
		button5.Location = location;
		this.btnAddDoctors.Name = "btnAddDoctors";
		System.Windows.Forms.Button button6 = this.btnAddDoctors;
		size = new System.Drawing.Size(20, 21);
		button6.Size = size;
		this.btnAddDoctors.TabIndex = 4;
		this.btnAddDoctors.TabStop = false;
		this.btnAddDoctors.Tag = "HideText";
		this.btnAddDoctors.Text = " F";
		this.btnAddDoctors.UseVisualStyleBackColor = true;
		this.btnAddPatient.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnAddPatient.BackgroundImage");
		this.btnAddPatient.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddPatient.ImageKey = "Help.ico";
		System.Windows.Forms.Button button7 = this.btnAddPatient;
		location = new System.Drawing.Point(276, 9);
		button7.Location = location;
		this.btnAddPatient.Name = "btnAddPatient";
		System.Windows.Forms.Button button8 = this.btnAddPatient;
		size = new System.Drawing.Size(20, 21);
		button8.Size = size;
		this.btnAddPatient.TabIndex = 2;
		this.btnAddPatient.TabStop = false;
		this.btnAddPatient.Tag = "HideText";
		this.btnAddPatient.Text = " F";
		this.btnAddPatient.UseVisualStyleBackColor = true;
		this.lblDueDate.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblDueDate;
		location = new System.Drawing.Point(316, 38);
		label7.Location = location;
		this.lblDueDate.Name = "lblDueDate";
		System.Windows.Forms.Label label8 = this.lblDueDate;
		size = new System.Drawing.Size(53, 13);
		label8.Size = size;
		this.lblDueDate.TabIndex = 26;
		this.lblDueDate.Text = "Due Date";
		this.dtpDueDate.CustomFormat = "dd-MMM-yyyy";
		this.dtpDueDate.Enabled = false;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDueDate;
		location = new System.Drawing.Point(403, 32);
		dateTimePicker.Location = location;
		this.dtpDueDate.Name = "dtpDueDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDueDate;
		size = new System.Drawing.Size(211, 20);
		dateTimePicker2.Size = size;
		this.dtpDueDate.TabIndex = 11;
		this.cmbSMSNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbSMSNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbSMSNo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbSMSNo;
		location = new System.Drawing.Point(101, 63);
		comboBox3.Location = location;
		this.cmbSMSNo.Name = "cmbSMSNo";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbSMSNo;
		size = new System.Drawing.Size(169, 21);
		comboBox4.Size = size;
		this.cmbSMSNo.TabIndex = 5;
		this.txtDescription.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtDescription;
		location = new System.Drawing.Point(403, 63);
		textBox3.Location = location;
		this.txtDescription.MaxLength = 500;
		this.txtDescription.Multiline = true;
		this.txtDescription.Name = "txtDescription";
		System.Windows.Forms.TextBox textBox4 = this.txtDescription;
		size = new System.Drawing.Size(211, 71);
		textBox4.Size = size;
		this.txtDescription.TabIndex = 12;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(316, 63);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(85, 13);
		label10.Size = size;
		this.Label7.TabIndex = 13;
		this.Label7.Text = "R.O. Description";
		System.Windows.Forms.TextBox textBox5 = this.txtIntervalDays;
		location = new System.Drawing.Point(403, 8);
		textBox5.Location = location;
		this.txtIntervalDays.Name = "txtIntervalDays";
		System.Windows.Forms.TextBox textBox6 = this.txtIntervalDays;
		size = new System.Drawing.Size(91, 20);
		textBox6.Size = size;
		this.txtIntervalDays.TabIndex = 10;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(316, 13);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(69, 13);
		label12.Size = size;
		this.Label6.TabIndex = 22;
		this.Label6.Text = "Interval Days";
		this.dtpExpiryDate.CustomFormat = "dd-MMM-yyyy";
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpExpiryDate;
		location = new System.Drawing.Point(101, 114);
		dateTimePicker3.Location = location;
		this.dtpExpiryDate.Name = "dtpExpiryDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpExpiryDate;
		size = new System.Drawing.Size(169, 20);
		dateTimePicker4.Size = size;
		this.dtpExpiryDate.TabIndex = 7;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(14, 117);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(62, 13);
		label14.Size = size;
		this.Label5.TabIndex = 20;
		this.Label5.Text = "Pres. Expiry";
		this.chkisRegular.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkisRegular;
		location = new System.Drawing.Point(500, 10);
		checkBox3.Location = location;
		this.chkisRegular.Name = "chkisRegular";
		System.Windows.Forms.CheckBox checkBox4 = this.chkisRegular;
		size = new System.Drawing.Size(92, 17);
		checkBox4.Size = size;
		this.chkisRegular.TabIndex = 9;
		this.chkisRegular.Text = "Regular Order";
		this.chkisRegular.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnBrowse;
		location = new System.Drawing.Point(206, 87);
		button9.Location = location;
		this.btnBrowse.Name = "btnBrowse";
		System.Windows.Forms.Button button10 = this.btnBrowse;
		size = new System.Drawing.Size(64, 23);
		button10.Size = size;
		this.btnBrowse.TabIndex = 6;
		this.btnBrowse.Text = "Browse";
		this.btnBrowse.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox7 = this.txtPresImagepath;
		location = new System.Drawing.Point(101, 88);
		textBox7.Location = location;
		this.txtPresImagepath.Name = "txtPresImagepath";
		System.Windows.Forms.TextBox textBox8 = this.txtPresImagepath;
		size = new System.Drawing.Size(99, 20);
		textBox8.Size = size;
		this.txtPresImagepath.TabIndex = 17;
		this.txtPresImagepath.TabStop = false;
		this.lblImage.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblImage;
		location = new System.Drawing.Point(14, 92);
		label15.Location = location;
		this.lblImage.Name = "lblImage";
		System.Windows.Forms.Label label16 = this.lblImage;
		size = new System.Drawing.Size(36, 13);
		label16.Size = size;
		this.lblImage.TabIndex = 16;
		this.lblImage.Text = "Image";
		this.lblSMSNo.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblSMSNo;
		location = new System.Drawing.Point(14, 65);
		label17.Location = location;
		this.lblSMSNo.Name = "lblSMSNo";
		System.Windows.Forms.Label label18 = this.lblSMSNo;
		size = new System.Drawing.Size(50, 13);
		label18.Size = size;
		this.lblSMSNo.TabIndex = 13;
		this.lblSMSNo.Text = "SMS No.";
		System.Windows.Forms.Label label19 = this.lblPatients;
		location = new System.Drawing.Point(14, 13);
		label19.Location = location;
		this.lblPatients.Name = "lblPatients";
		System.Windows.Forms.Label label20 = this.lblPatients;
		size = new System.Drawing.Size(81, 15);
		label20.Size = size;
		this.lblPatients.TabIndex = 13;
		this.lblPatients.Text = "Patients";
		this.cmbPatients.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbPatients.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbPatients.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbPatients;
		location = new System.Drawing.Point(101, 10);
		comboBox5.Location = location;
		this.cmbPatients.Name = "cmbPatients";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbPatients;
		size = new System.Drawing.Size(169, 21);
		comboBox6.Size = size;
		this.cmbPatients.TabIndex = 1;
		System.Windows.Forms.Label label21 = this.lblDoctors;
		location = new System.Drawing.Point(14, 39);
		label21.Location = location;
		this.lblDoctors.Name = "lblDoctors";
		System.Windows.Forms.Label label22 = this.lblDoctors;
		size = new System.Drawing.Size(68, 15);
		label22.Size = size;
		this.lblDoctors.TabIndex = 15;
		this.lblDoctors.Text = "Doctors";
		this.cmbDoctors.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbDoctors.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbDoctors.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbDoctors;
		location = new System.Drawing.Point(101, 36);
		comboBox7.Location = location;
		this.cmbDoctors.Name = "cmbDoctors";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbDoctors;
		size = new System.Drawing.Size(169, 21);
		comboBox8.Size = size;
		this.cmbDoctors.TabIndex = 3;
		this.GroupBox3.Controls.Add(this.cmbBranch);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.txtName);
		this.GroupBox3.Controls.Add(this.txtCity);
		this.GroupBox3.Controls.Add(this.txtAddress);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.btnSearchCustomer);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(10, 36);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(334, 176);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 16;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Customer Information";
		this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbBranch.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cmbBranch;
		location = new System.Drawing.Point(112, 82);
		comboBox9.Location = location;
		this.cmbBranch.Name = "cmbBranch";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbBranch;
		size = new System.Drawing.Size(212, 21);
		comboBox10.Size = size;
		this.cmbBranch.TabIndex = 0;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label1;
		location = new System.Drawing.Point(28, 28);
		label23.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label24 = this.Label1;
		size = new System.Drawing.Size(82, 13);
		label24.Size = size;
		this.Label1.TabIndex = 8;
		this.Label1.Text = "Customer Name";
		this.txtName.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtName;
		location = new System.Drawing.Point(112, 28);
		textBox9.Location = location;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox10 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox10.Size = size;
		this.txtName.TabIndex = 4;
		this.txtCity.Enabled = false;
		System.Windows.Forms.TextBox textBox11 = this.txtCity;
		location = new System.Drawing.Point(112, 56);
		textBox11.Location = location;
		this.txtCity.Name = "txtCity";
		System.Windows.Forms.TextBox textBox12 = this.txtCity;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.txtCity.TabIndex = 5;
		System.Windows.Forms.TextBox textBox13 = this.txtAddress;
		location = new System.Drawing.Point(112, 109);
		textBox13.Location = location;
		this.txtAddress.MaxLength = 500;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox14 = this.txtAddress;
		size = new System.Drawing.Size(212, 61);
		textBox14.Size = size;
		this.txtAddress.TabIndex = 7;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label2;
		location = new System.Drawing.Point(28, 56);
		label25.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label26 = this.Label2;
		size = new System.Drawing.Size(24, 13);
		label26.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "City";
		System.Windows.Forms.Button button11 = this.btnSearchCustomer;
		location = new System.Drawing.Point(-4, 141);
		button11.Location = location;
		this.btnSearchCustomer.Name = "btnSearchCustomer";
		System.Windows.Forms.Button button12 = this.btnSearchCustomer;
		size = new System.Drawing.Size(102, 23);
		button12.Size = size;
		this.btnSearchCustomer.TabIndex = 3;
		this.btnSearchCustomer.Text = "Search Customer";
		this.btnSearchCustomer.UseVisualStyleBackColor = true;
		this.btnSearchCustomer.Visible = false;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label4;
		location = new System.Drawing.Point(28, 112);
		label27.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label28 = this.Label4;
		size = new System.Drawing.Size(45, 13);
		label28.Size = size;
		this.Label4.TabIndex = 11;
		this.Label4.Text = "Address";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label3;
		location = new System.Drawing.Point(28, 85);
		label29.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label30 = this.Label3;
		size = new System.Drawing.Size(41, 13);
		label30.Size = size;
		this.Label3.TabIndex = 10;
		this.Label3.Text = "Branch";
		System.Windows.Forms.TextBox textBox15 = this.txtCustomerNo;
		location = new System.Drawing.Point(122, 13);
		textBox15.Location = location;
		this.txtCustomerNo.MaxLength = 50;
		this.txtCustomerNo.Name = "txtCustomerNo";
		System.Windows.Forms.TextBox textBox16 = this.txtCustomerNo;
		size = new System.Drawing.Size(212, 20);
		textBox16.Size = size;
		this.txtCustomerNo.TabIndex = 2;
		this.txtCustomerNo.Tag = "IsRequired";
		System.Windows.Forms.Label label31 = this.lblCustomerNo;
		location = new System.Drawing.Point(38, 14);
		label31.Location = location;
		this.lblCustomerNo.Name = "lblCustomerNo";
		System.Windows.Forms.Label label32 = this.lblCustomerNo;
		size = new System.Drawing.Size(78, 15);
		label32.Size = size;
		this.lblCustomerNo.TabIndex = 0;
		this.lblCustomerNo.Text = "Phone No.";
		this.TabPgSearchOrders.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPgSearchOrders = this.TabPgSearchOrders;
		location = new System.Drawing.Point(4, 22);
		tabPgSearchOrders.Location = location;
		System.Windows.Forms.TabPage tabPgSearchOrders2 = this.TabPgSearchOrders;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSearchOrders2.Margin = margin;
		this.TabPgSearchOrders.Name = "TabPgSearchOrders";
		System.Windows.Forms.TabPage tabPgSearchOrders3 = this.TabPgSearchOrders;
		size = new System.Drawing.Size(1002, 526);
		tabPgSearchOrders3.Size = size;
		this.TabPgSearchOrders.TabIndex = 1;
		this.TabPgSearchOrders.Text = "Search Orders";
		this.TabPgSearchOrders.UseVisualStyleBackColor = true;
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox6.Controls.Add(this.GroupBox10);
		this.GroupBox6.Controls.Add(this.btnSearchOrders);
		this.GroupBox6.Controls.Add(this.chkAllUsers);
		this.GroupBox6.Controls.Add(this.GroupBox9);
		this.GroupBox6.Controls.Add(this.GroupBox8);
		this.GroupBox6.Controls.Add(this.GroupBox7);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox6;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox6;
		size = new System.Drawing.Size(996, 520);
		groupBox10.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox10.Controls.Add(this.txtCustomerCode);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox10;
		location = new System.Drawing.Point(450, 20);
		groupBox11.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox10;
		size = new System.Drawing.Size(154, 43);
		groupBox12.Size = size;
		this.GroupBox10.TabIndex = 2;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "Customer No.";
		System.Windows.Forms.Button button13 = this.btnSearchOrders;
		location = new System.Drawing.Point(715, 28);
		button13.Location = location;
		this.btnSearchOrders.Name = "btnSearchOrders";
		System.Windows.Forms.Button button14 = this.btnSearchOrders;
		size = new System.Drawing.Size(75, 35);
		button14.Size = size;
		this.btnSearchOrders.TabIndex = 4;
		this.btnSearchOrders.Text = "Search";
		this.btnSearchOrders.UseVisualStyleBackColor = true;
		this.chkAllUsers.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAllUsers;
		location = new System.Drawing.Point(620, 37);
		checkBox5.Location = location;
		this.chkAllUsers.Name = "chkAllUsers";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAllUsers;
		size = new System.Drawing.Size(67, 17);
		checkBox6.Size = size;
		this.chkAllUsers.TabIndex = 3;
		this.chkAllUsers.Text = "All Users";
		this.chkAllUsers.UseVisualStyleBackColor = true;
		this.GroupBox9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox9.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox9.Controls.Add(this.grdSearchedOrders);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox9;
		location = new System.Drawing.Point(7, 69);
		groupBox13.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox9;
		size = new System.Drawing.Size(983, 445);
		groupBox14.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.grdSearchedOrders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdSearchedOrders.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSearchedOrders.EmptyRows = true;
		this.grdSearchedOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSearchedOrders.GroupByBoxVisible = false;
		this.grdSearchedOrders.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdSearchedOrders;
		location = new System.Drawing.Point(6, 50);
		gridEX5.Location = location;
		this.grdSearchedOrders.Name = "grdSearchedOrders";
		this.grdSearchedOrders.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdSearchedOrders;
		size = new System.Drawing.Size(971, 389);
		gridEX6.Size = size;
		this.grdSearchedOrders.TabIndex = 6;
		this.grdSearchedOrders.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSearchedOrders.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox8.Controls.Add(this.txtOrderNo);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox8;
		location = new System.Drawing.Point(311, 20);
		groupBox15.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox8;
		size = new System.Drawing.Size(133, 43);
		groupBox16.Size = size;
		this.GroupBox8.TabIndex = 1;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Order No.";
		System.Windows.Forms.TextBox textBox17 = this.txtOrderNo;
		location = new System.Drawing.Point(6, 17);
		textBox17.Location = location;
		this.txtOrderNo.Name = "txtOrderNo";
		System.Windows.Forms.TextBox textBox18 = this.txtOrderNo;
		size = new System.Drawing.Size(118, 20);
		textBox18.Size = size;
		this.txtOrderNo.TabIndex = 0;
		this.GroupBox7.Controls.Add(this.dtpDateTo);
		this.GroupBox7.Controls.Add(this.dtpDateFrom);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox7;
		location = new System.Drawing.Point(7, 20);
		groupBox17.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox7;
		size = new System.Drawing.Size(298, 43);
		groupBox18.Size = size;
		this.GroupBox7.TabIndex = 0;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "From / To Date";
		this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpDateTo;
		location = new System.Drawing.Point(152, 17);
		dateTimePicker5.Location = location;
		this.dtpDateTo.Name = "dtpDateTo";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpDateTo;
		size = new System.Drawing.Size(139, 20);
		dateTimePicker6.Size = size;
		this.dtpDateTo.TabIndex = 1;
		this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpDateFrom;
		location = new System.Drawing.Point(7, 17);
		dateTimePicker7.Location = location;
		this.dtpDateFrom.Name = "dtpDateFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpDateFrom;
		size = new System.Drawing.Size(139, 20);
		dateTimePicker8.Size = size;
		this.dtpDateFrom.TabIndex = 0;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button15 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button15.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button16 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button17.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button18 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button27.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button28 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button31 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button31.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button32 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button33.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button34 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 575);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.Controls.Add(this.TabBookOrder);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox5;
		location = new System.Drawing.Point(2, 1);
		groupBox19.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox5;
		size = new System.Drawing.Size(1022, 571);
		groupBox20.Size = size;
		this.GroupBox5.TabIndex = 5;
		this.GroupBox5.TabStop = false;
		this.dlgPrescriptionImage.FileName = "OpenFileDialog1";
		this.FileSystemWatcher1.EnableRaisingEvents = true;
		this.FileSystemWatcher1.SynchronizingObject = this;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(571, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdRegularOrders;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(414, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 13);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdProducts;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(561, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = true;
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
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = true;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(122, 215);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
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
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(173, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 10;
		this.UiCtrlProductCode1.Tag = "IsRequired";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.txtCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomerCode.Alternate_Card_No = null;
		this.txtCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.txtCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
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
		this.txtCustomerCode.FilterByShopID = 0;
		this.txtCustomerCode.HaveEndDate = false;
		this.txtCustomerCode.HelpKeyPressed = false;
		this.txtCustomerCode.isCreditAllow = false;
		this.txtCustomerCode.IsHomeDelivery = false;
		this.txtCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj2 = this.txtCustomerCode;
		location = new System.Drawing.Point(3, 17);
		obj2.Location = location;
		this.txtCustomerCode.Min_PointFor_Redemption = 0;
		this.txtCustomerCode.MobilePhone = null;
		this.txtCustomerCode.Name = "txtCustomerCode";
		card_Cash_Discount = (this.txtCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomerCode.Pin_Code = null;
		this.txtCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomerCode.SelectedCustomerShopID = 0;
		this.txtCustomerCode.ShowAddCustomer = false;
		this.txtCustomerCode.ShowOnlyCreditCustomers = false;
		this.txtCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomerCode;
		size = new System.Drawing.Size(144, 20);
		obj3.Size = size;
		this.txtCustomerCode.TabIndex = 1;
		this.txtCustomerCode.Tag = null;
		this.txtCustomerCode.ValidateByIds = false;
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdSearchedOrders;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(971, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar3.TabIndex = 7;
		this.UiCtrlGridBar3.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 625);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox5);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmBookOrder";
		this.Text = "Book Order";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabBookOrder.ResumeLayout(false);
		this.TabPgBookOrder.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdRegularOrders).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdProducts).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgSearchOrders.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSearchedOrders).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.FileSystemWatcher1).EndInit();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable doctors = new BookOrderDAL().GetDoctors();
			DataRow dataRow = doctors.NewRow();
			dataRow["ID"] = 0;
			dataRow["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			doctors.Rows.InsertAt(dataRow, 0);
			cmbDoctors.DisplayMember = "Name";
			cmbDoctors.ValueMember = "ID";
			cmbDoctors.DataSource = doctors;
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				dataTable.Rows[0]["Shop Name"] = "---Select---";
				cmbBranch.DisplayMember = "Shop Name";
				cmbBranch.ValueMember = "Shop ID";
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " closing_date is null ");
				cmbBranch.DataSource = filterDataFromDataTable;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				dataTable.Rows[0]["Shop Name"] = "---Select---";
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and closing_date is null ");
				cmbBranch.DisplayMember = "Shop Name";
				cmbBranch.ValueMember = "Shop ID";
				cmbBranch.DataSource = filterDataFromDataTable2;
			}
			LoadGrids();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		checked
		{
			try
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerNo.Text, string.Empty, TextCompare: false) != 0) | Condition.Contains("LoadFromReport"))
				{
					DataTable customer = default(DataTable);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerNo.Text, string.Empty, TextCompare: false) != 0)
					{
						customer = new BookOrderDAL().GetCustomer(txtCustomerNo.Text);
					}
					else if (Condition.Contains("LoadFromReport"))
					{
						string[] array = Condition.Split(':');
						string customerNo = array[1].ToString();
						customer = new BookOrderDAL().GetCustomer(customerNo);
						txtCustomerNo.Text = customerNo;
					}
					if (customer.Rows.Count > 0)
					{
						CustomerId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(customer.Rows[0][0])));
						CustomerShopId = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(customer.Rows[0][4])));
						txtName.Text = Conversions.ToString(customer.Rows[0][1]);
						txtAddress.Text = Conversions.ToString(customer.Rows[0][2]);
						txtCity.Text = Conversions.ToString(customer.Rows[0][6]);
						cmbBranch.SelectedValue = Conversion.Val(RuntimeHelpers.GetObjectValue(customer.Rows[0][5]));
						cmbSMSNo.DisplayMember = "Number";
						cmbSMSNo.ValueMember = "Number";
						DataTable customerNumbers = new BookOrderDAL().GetCustomerNumbers(CustomerId, CustomerShopId);
						cmbSMSNo.DataSource = customerNumbers;
						int num = customerNumbers.Rows.Count;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(customerNumbers.Rows[num2]["Number"])), "", RuntimeHelpers.GetObjectValue(customerNumbers.Rows[num2]["Number"])), txtCustomerNo.Text.Trim(), TextCompare: false))
							{
								cmbSMSNo.SelectedIndex = num2;
								break;
							}
							num2++;
						}
						cmbPatients.DataSource = null;
						DataTable customerPatients = new BookOrderDAL().GetCustomerPatients(CustomerId, CustomerShopId);
						DataRow dataRow = customerPatients.NewRow();
						dataRow["PatientId"] = 0;
						dataRow["FirstName"] = ModUtlVariables.gstrComboZeroIndexString;
						customerPatients.Rows.InsertAt(dataRow, 0);
						cmbPatients.DisplayMember = "FirstName";
						cmbPatients.ValueMember = "PatientId";
						cmbPatients.DataSource = customerPatients;
						cmbPatients.Enabled = true;
						cmbTopRecods.SelectedIndex = 0;
						DataTable regularOrders = new BookOrderDAL().GetRegularOrders(DateTime.MinValue, DateTime.MinValue, CustomerId, 2, " top 10 ", CustomerShopId);
						grdRegularOrders.DataSource = regularOrders;
						grdRegularOrders.RetrieveStructure(retrieveChildTables: true);
						ApplyGridSettings("grdRegularOrders");
					}
					else
					{
						frmAddNewCustomerHomeDelivery frmAddNewCustomerHomeDelivery2 = new frmAddNewCustomerHomeDelivery();
						frmAddNewCustomerHomeDelivery2.ShowInTaskbar = true;
						ModUtlGlobalFunctions.ApplyStyleSheet(frmAddNewCustomerHomeDelivery2, frmAddNewCustomerHomeDelivery2.Name);
						frmAddNewCustomerHomeDelivery2.CallingNo = txtCustomerNo.Text.ToString();
						if (frmAddNewCustomerHomeDelivery2.ShowDialog() == DialogResult.OK)
						{
							GetAllRecords();
						}
						else
						{
							ReSetControls("CloseForm");
							System.Threading.Timer timer = null;
							timer = new System.Threading.Timer([SpecialName] [DebuggerStepThrough] (object obj) =>
							{
								((global::VB_0024AnonymousDelegate_2<object, object>)([SpecialName] (object obj2) =>
								{
									MDIParent1 mDIParent = (MDIParent1)MdiParent;
									mDIParent.ValueChanger();
									timer.Dispose();
									object result2 = default(object);
									return result2;
								}))(RuntimeHelpers.GetObjectValue(obj));
							}, null, 1000, -1);
						}
					}
				}
				bool result = false;
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
				chkHold.Checked = result;
				if (CustomerId > 0)
				{
					UiCtrlProductCode1.Focus();
				}
				else
				{
					txtCustomerNo.Focus();
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdProducts", TextCompare: false) == 0)
			{
				foreach (GridEXColumn column in grdProducts.RootTable.Columns)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Caption, "Qty", TextCompare: false) != 0)
					{
						column.EditType = EditType.NoEdit;
					}
				}
				grdProducts.RootTable.Columns[0].FormatString = "";
				grdProducts.RootTable.Columns[0].Visible = false;
				grdProducts.RootTable.Columns[2].Width = 170;
				grdProducts.RootTable.Columns[4].Width = 50;
				grdProducts.RootTable.Columns[3].Width = 50;
				grdProducts.RootTable.Columns[5].Width = 85;
				grdProducts.RootTable.Columns[6].Width = 85;
				grdProducts.RootTable.Columns[7].Width = 50;
				grdProducts.RootTable.Columns[3].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				grdProducts.RootTable.Columns[3].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				grdProducts.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[4].EditType = EditType.TextBox;
				grdProducts.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdProducts.RootTable.Columns[4].MaxLength = checked(8 + global::Utility.Utility.gintQtyRound);
				grdProducts.RootTable.Columns[4].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				grdProducts.RootTable.Columns[4].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				grdProducts.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[5].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				grdProducts.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				grdProducts.RootTable.Columns[6].TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				grdProducts.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdProducts.RootTable.Columns[7].Selectable = true;
				grdProducts.RootTable.Columns[7].ButtonStyle = ButtonStyle.ButtonCell;
				grdProducts.RootTable.Columns[7].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdProducts.RootTable.Columns[7].ButtonText = "Delete";
				grdProducts.EmptyRows = false;
				grdProducts.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdProducts.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdProducts.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdProducts.FilterMode = FilterMode.None;
				grdProducts.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdProducts", grdProducts);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdSearchedOrders", TextCompare: false) == 0)
			{
				grdSearchedOrders.RootTable.AllowEdit = InheritableBoolean.False;
				grdSearchedOrders.RootTable.Columns[1].Visible = false;
				grdSearchedOrders.RootTable.Columns[4].Visible = false;
				grdSearchedOrders.RootTable.Columns[9].Visible = false;
				grdSearchedOrders.RootTable.Columns[11].Visible = false;
				grdSearchedOrders.RootTable.Columns[6].Visible = false;
				grdSearchedOrders.RootTable.Columns[6].Width = 200;
				grdSearchedOrders.RootTable.Columns[5].Width = 125;
				grdSearchedOrders.RootTable.Columns[12].Width = 125;
				grdSearchedOrders.RootTable.Columns[10].Width = 125;
				grdSearchedOrders.RootTable.Columns[22].Width = 300;
				grdSearchedOrders.RootTable.Columns[0].FormatString = "";
				grdSearchedOrders.RootTable.Columns[21].FormatString = "";
				grdSearchedOrders.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSearchedOrders.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSearchedOrders.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSearchedOrders.RootTable.Columns[18].FormatString = "";
				grdSearchedOrders.RootTable.Columns[19].FormatString = "";
				grdSearchedOrders.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdSearchedOrders.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSearchedOrders.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdSearchedOrders.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdSearchedOrders.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
				grdSearchedOrders.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (grdSearchedOrders.RootTable.ChildTables.Count > 0)
				{
					grdSearchedOrders.RootTable.ChildTables[0].Columns[0].Visible = false;
					grdSearchedOrders.RootTable.ChildTables[0].Columns[1].Visible = false;
					grdSearchedOrders.RootTable.ChildTables[0].Columns[2].Visible = false;
					grdSearchedOrders.RootTable.ChildTables[0].Columns[4].Visible = false;
					grdSearchedOrders.RootTable.ChildTables[0].Columns[3].Width = 250;
					grdSearchedOrders.RootTable.ChildTables[0].AllowEdit = InheritableBoolean.False;
					grdSearchedOrders.FilterMode = FilterMode.Automatic;
					grdSearchedOrders.FilterRowInfoText = "Search here....";
					grdSearchedOrders.RootTable.ChildTables[0].Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdSearchedOrders.RootTable.ChildTables[0].Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[5].AggregateFunction = AggregateFunction.Sum;
					grdSearchedOrders.RootTable.ChildTables[0].Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[9].AggregateFunction = AggregateFunction.Sum;
					grdSearchedOrders.RootTable.ChildTables[0].Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdSearchedOrders.RootTable.ChildTables[0].Columns[8].AggregateFunction = AggregateFunction.Sum;
					grdSearchedOrders.RootTable.ChildTables[0].TableHeader = InheritableBoolean.True;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Restaurant_Sales").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdSearchedOrders.RootTable.Columns[12].Visible = false;
					grdSearchedOrders.RootTable.Columns[10].Visible = false;
					grdSearchedOrders.RootTable.Columns[21].Visible = false;
					grdSearchedOrders.RootTable.Columns[13].Visible = false;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdSearchedOrders.Name, grdSearchedOrders);
				grdSearchedOrders.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdSearchedOrders.RootTable.Columns[2].Visible = true;
			}
			else
			{
				grdRegularOrders.AllowEdit = InheritableBoolean.False;
				grdRegularOrders.RootTable.Columns[0].Caption = "Order No";
				grdRegularOrders.RootTable.Columns[0].FormatString = "";
				grdRegularOrders.RootTable.Columns[0].Width = 50;
				grdRegularOrders.RootTable.Columns[3].Width = 150;
				grdRegularOrders.RootTable.Columns[10].Width = 75;
				grdRegularOrders.RootTable.Columns[11].Width = 75;
				grdRegularOrders.RootTable.Columns[5].Width = 75;
				grdRegularOrders.RootTable.Columns[13].Width = 60;
				grdRegularOrders.RootTable.Columns[1].Visible = false;
				grdRegularOrders.RootTable.Columns[2].Visible = false;
				grdRegularOrders.RootTable.Columns[4].Visible = false;
				grdRegularOrders.RootTable.Columns[6].Visible = false;
				grdRegularOrders.RootTable.Columns[8].Visible = false;
				grdRegularOrders.RootTable.Columns[12].Visible = false;
				grdRegularOrders.RootTable.Columns[15].Visible = false;
				grdRegularOrders.RootTable.Columns[16].Visible = false;
				grdRegularOrders.RootTable.Columns[17].Visible = false;
				grdRegularOrders.RootTable.Columns[14].Visible = false;
				grdRegularOrders.RootTable.Columns[13].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				grdRegularOrders.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
				grdRegularOrders.RootTable.Columns[19].ButtonStyle = ButtonStyle.ButtonCell;
				grdRegularOrders.RootTable.Columns[19].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdRegularOrders.RootTable.Columns[19].ButtonText = "View & Copy";
				grdRegularOrders.EmptyRows = false;
				if (grdRegularOrders.RootTable.ChildTables.Count > 0)
				{
					grdRegularOrders.RootTable.ChildTables[0].Columns[0].Visible = false;
					grdRegularOrders.RootTable.ChildTables[0].Columns[1].Visible = false;
					grdRegularOrders.RootTable.ChildTables[0].Columns[2].Visible = false;
					grdRegularOrders.RootTable.ChildTables[0].Columns[4].Visible = false;
					grdRegularOrders.RootTable.ChildTables[0].Columns[5].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
					grdRegularOrders.RootTable.ChildTables[0].Columns[6].FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					grdRegularOrders.RootTable.ChildTables[0].Columns[5].TextAlignment = TextAlignment.Far;
					grdRegularOrders.RootTable.ChildTables[0].Columns[6].TextAlignment = TextAlignment.Far;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Restaurant_Sales").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdRegularOrders.RootTable.Columns[9].Visible = false;
					grdRegularOrders.RootTable.Columns[7].Visible = false;
					grdRegularOrders.RootTable.Columns[10].Visible = false;
					grdRegularOrders.RootTable.Columns[13].Visible = false;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdRegularOrders", grdRegularOrders);
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			ControlDrugItem = global::Utility.Utility.GetSystemConfigurationValue("Control_Drug_Message").ToString().ToUpper();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			CustomerId = 0;
			CustomerShopId = 0;
			txtCustomerNo.Text = string.Empty;
			txtName.Text = string.Empty;
			txtCity.Text = string.Empty;
			cmbBranch.SelectedIndex = 0;
			cmbBranch.Focus();
			txtAddress.Text = string.Empty;
			cmbPatients.DataSource = null;
			cmbPatients.Enabled = false;
			cmbDoctors.SelectedIndex = 0;
			txtPresImagepath.Text = string.Empty;
			txtIntervalDays.Text = string.Empty;
			chkisRegular.Checked = false;
			chkisRegular_CheckedChanged(null, null);
			txtComments.Text = string.Empty;
			txtDescription.Text = string.Empty;
			cmbSMSNo.Text = string.Empty;
			dtpDueDate.Value = DateTime.Now;
			dtpExpiryDate.Value = DateTime.Now;
			cmbTopRecods.SelectedIndex = 0;
			DataTable dataTable = (DataTable)grdProducts.DataSource;
			dataTable.Rows.Clear();
			grdProducts.DataSource = dataTable;
			ApplyGridSettings("grdProducts");
			dataTable = null;
			dataTable = (DataTable)grdProducts.DataSource;
			dataTable.Rows.Clear();
			grdRegularOrders.DataSource = dataTable;
			ApplyGridSettings("grdRegularOrders");
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			RegularOrderID = 0;
			MDIParent1 mDIParent = (MDIParent1)MdiParent;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "CloseForm", TextCompare: false) == 0)
			{
				mDIParent.ValueChanger("CloseForm");
			}
			else
			{
				mDIParent.ValueChanger();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdProducts.Enabled = true;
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
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdProducts.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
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
				SetNavigationButtons(Mode);
				grdProducts.Enabled = true;
				grdProducts.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdProducts.Enabled = true;
				grdProducts.Focus();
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
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (CustomerId <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerValidation"));
				return false;
			}
			if (grdProducts.RowCount < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(cmbBranch.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select branch");
				cmbBranch.Focus();
				return false;
			}
			if ((chkisRegular.Checked && Conversion.Val(txtIntervalDays.Text) <= 0.0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter interval days.");
				txtIntervalDays.Focus();
				return false;
			}
			if ((txtPresImagepath.Text.Trim().Length > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrescriptionPath"), string.Empty, TextCompare: false) == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter presription image path in system configuration.");
				txtPresImagepath.Focus();
				return false;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ControlDrugItem, "WARNING", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ControlDrugItem, "BLOCK", TextCompare: false) == 0))
			{
				GridEXRow[] rows = grdProducts.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (!IsDrugItem(Conversions.ToInteger(gridEXRow.Cells[0].Value)) || !((txtPresImagepath.Text.ToString().Length <= 0) | (txtPresImagepath.Text.Length <= 0)))
					{
						continue;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ControlDrugItem, "WARNING", TextCompare: false) == 0)
					{
						if (ModUtlGlobalFunctions.ShowConfirmationMessage("The order contains drug items.Do you want to attach prescription image?", MessageBoxDefaultButton.Button2) == DialogResult.Yes)
						{
							txtPresImagepath.Focus();
							return false;
						}
						break;
					}
					if (txtPresImagepath.Text.ToString().Length <= 0)
					{
						txtPresImagepath.Focus();
						ModUtlGlobalFunctions.ShowValidationMessage("The invoice contains drug items. Please attach prescription image.");
						grdProducts.MoveTo(gridEXRow);
						grdProducts.Focus();
						return false;
					}
				}
			}
			FillModel();
			return true;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)grdProducts.DataSource;
				mobjModel = new BookOrder();
				BookOrder bookOrder = mobjModel;
				bookOrder.OrderID = intPkId;
				bookOrder.CustomerID = CustomerId;
				bookOrder.PatientID = Conversions.ToInteger(cmbPatients.SelectedValue);
				bookOrder.DoctorID = Conversions.ToInteger(cmbDoctors.SelectedValue);
				bookOrder.ShopID = Conversions.ToInteger(cmbBranch.SelectedValue);
				bookOrder.UserID = ModUtlVariables.gObjUserInfo.UserID;
				bookOrder.CustomerCallingNumber = txtCustomerNo.Text.Trim();
				bookOrder.SMSCommunicationNumber = cmbSMSNo.Text;
				bookOrder.PrescriptionImagePath = global::Utility.Utility.GetSystemConfigurationValue("PrescriptionPath");
				bookOrder.PrescriptionExpiry = dtpExpiryDate.Value;
				bookOrder.Status = "InProcess";
				bookOrder.DeliveryDate = dtpDueDate.Value;
				bookOrder.EnteredBy = bookOrder.UserID;
				bookOrder.IsRegular = chkisRegular.Checked;
				bookOrder.DueDate = dtpDueDate.Value;
				bookOrder.IntervalDays = (int)Math.Round(Conversion.Val(txtIntervalDays.Text));
				bookOrder.Comments = txtComments.Text;
				bookOrder.CustomerShopId = CustomerShopId;
				bookOrder.DeliveryAddress = txtAddress.Text.Trim();
				bookOrder.ActivityLog.ShopID = bookOrder.ShopID;
				bookOrder.ActivityLog.ScreenTitle = TabPgBookOrder.Text;
				bookOrder.ActivityLog.LogGroup = "Configuration -> Misc";
				bookOrder.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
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
					BookOrderDetail bookOrderDetail = new BookOrderDetail();
					bookOrderDetail.ShopID = Conversions.ToInteger(cmbBranch.SelectedValue);
					bookOrderDetail.ProductItemID = Conversions.ToInteger(dataTable.Rows[num2][0]);
					bookOrderDetail.Qty = Conversions.ToDouble(dataTable.Rows[num2][4]);
					bookOrderDetail.Price = Conversions.ToDouble(dataTable.Rows[num2][5]);
					bookOrder.lstOrderDetails.Add(bookOrderDetail);
					num2++;
				}
				bookOrder = null;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if ((RegularOrderID > 0) & chkisRegular.Checked)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgConfirmRegularOrder"), MessageBoxDefaultButton.Button1);
				}
				else if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new BookOrderDAL().Add(mobjModel))
				{
					if (RegularOrderID > 0)
					{
						UpdateOrderDate();
					}
					if (txtPresImagepath.Text.Length > 0)
					{
						string text = string.Empty;
						if (mobjModel.PrescriptionImagePath.Length > 0)
						{
							text = global::Utility.Utility.GetSystemConfigurationValue("PrescriptionPath");
						}
						if (!Directory.Exists(text))
						{
							Directory.CreateDirectory(text);
						}
						Image image = Image.FromFile(txtPresImagepath.Text);
						object obj = new Bitmap(500, 700);
						Graphics.FromImage((Image)obj).DrawImage(image, 0, 0, 500, 700);
						image = (Image)obj;
						image.Save(text + "\\" + Conversions.ToString(mobjModel.OrderID) + ".Png");
					}
					SendSMSforOrders(cmbSMSNo.Text, "Dear customer your order process has been started. Order no. is " + Conversions.ToString(mobjModel.OrderID));
					string shopMobileNo = new BookOrderDAL().GetShopMobileNo(Conversions.ToInteger(cmbBranch.SelectedValue));
					SendSMSforOrders(shopMobileNo, "Please dispatch order no. " + Conversions.ToString(mobjModel.OrderID));
					GetAllRecords();
					ReSetControls();
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			txtCustomerNo.Focus();
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					GetAllRecords();
					grdAllRecords_SelectionChanged(null, null);
					if (ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex3.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
				txtCustomerNo.Focus();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex3.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					txtCustomerNo.Focus();
					throw ex3;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			}
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						int num = grdProducts.Row;
						grdProducts.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						grdProducts.SelectionChanged += grdAllRecords_SelectionChanged;
						Application.DoEvents();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdProducts.RowCount - 1)
						{
							num = grdProducts.RowCount - 1;
						}
						if (num >= 0)
						{
							grdProducts.Row = num;
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				txtCustomerNo.Focus();
				ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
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

	private void LoadGrids()
	{
		try
		{
			DataTable dataTable = new DataTable();
			int rowCount = grdProducts.RowCount;
			if (rowCount <= 0)
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn.ColumnName = "Product Item Id";
				dataTable.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "Product Code";
				dataTable.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(string);
				dataColumn3.ColumnName = "Product Name";
				dataTable.Columns.Add(dataColumn3);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				dataColumn4.ColumnName = "Stock";
				dataTable.Columns.Add(dataColumn4);
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(double);
				dataColumn5.ColumnName = "Qty";
				dataTable.Columns.Add(dataColumn5);
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(double);
				dataColumn6.ColumnName = "Price";
				dataTable.Columns.Add(dataColumn6);
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(double);
				dataColumn7.ColumnName = "Total";
				dataTable.Columns.Add(dataColumn7);
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(string);
				dataColumn8.ColumnName = "Delete";
				dataTable.Columns.Add(dataColumn8);
				grdProducts.DataSource = dataTable;
				grdProducts.RetrieveStructure();
				ApplyGridSettings("grdProducts");
			}
			DataTable regularOrders = new BookOrderDAL().GetRegularOrders(DateTime.MinValue, DateTime.MinValue);
			grdRegularOrders.DataSource = regularOrders;
			grdRegularOrders.RetrieveStructure();
			ApplyGridSettings("grdRegularOrders");
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void LoadRegularOrder(int OrderId)
	{
		try
		{
			DataTable orderDetails = new BookOrderDAL().GetOrderDetails(OrderId);
			cmbBranch.SelectedValue = RuntimeHelpers.GetObjectValue(orderDetails.Rows[0][1]);
			cmbPatients.SelectedValue = RuntimeHelpers.GetObjectValue(orderDetails.Rows[0][2]);
			cmbDoctors.SelectedValue = RuntimeHelpers.GetObjectValue(orderDetails.Rows[0][3]);
			cmbSMSNo.Text = Conversions.ToString(orderDetails.Rows[0][4]);
			txtPresImagepath.Text = "";
			dtpExpiryDate.Value = Conversions.ToDate(orderDetails.Rows[0][6]);
			chkisRegular.Checked = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(orderDetails.Rows[0][7], true, TextCompare: false))
			{
				RegularOrderID = OrderId;
				txtIntervalDays.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(orderDetails.Rows[0][8])));
				dtpDueDate.Value = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(orderDetails.Rows[0][9])).AddDays(Conversion.Val(txtIntervalDays.Text));
				txtDescription.Text = Conversions.ToString(orderDetails.Rows[0][10]);
			}
			else
			{
				RegularOrderID = 0;
			}
			orderDetails.Columns.Remove("OrderId");
			orderDetails.Columns.Remove("ShopId");
			orderDetails.Columns.Remove("PatientId");
			orderDetails.Columns.Remove("DoctorId");
			orderDetails.Columns.Remove("SMSCommunicationNumber");
			orderDetails.Columns.Remove("PrescriptionImagePath");
			orderDetails.Columns.Remove("PrescriptionExpiry");
			orderDetails.Columns.Remove("Isregular");
			orderDetails.Columns.Remove("IntervalDays");
			orderDetails.Columns.Remove("DueDate");
			orderDetails.Columns.Remove("Comments");
			orderDetails.AcceptChanges();
			grdProducts.DataSource = orderDetails;
			grdProducts.RetrieveStructure();
			ApplyGridSettings("grdProducts");
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void frmDefCity_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefCity_Resize(object sender, EventArgs e)
	{
	}

	private void FileSystemWatcher1_Changed(object sender, FileSystemEventArgs e)
	{
	}

	private void frmDefCity_Load(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Restaurant_Sales").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				lblPatients.Visible = false;
				cmbPatients.Visible = false;
				chkisRegular.Visible = false;
				btnAddPatient.Visible = false;
				lblDoctors.Visible = false;
				cmbDoctors.Visible = false;
				btnAddDoctors.Visible = false;
				Label6.Visible = false;
				txtIntervalDays.Visible = false;
				Label7.Visible = false;
				txtDescription.Visible = false;
				Label5.Visible = false;
				dtpExpiryDate.Visible = false;
				lblImage.Visible = false;
				txtPresImagepath.Visible = false;
				btnBrowse.Visible = false;
				lblSMSNo.Location = lblPatients.Location;
				cmbSMSNo.Location = cmbPatients.Location;
				lblComments.Location = lblDoctors.Location;
				txtComments.Location = cmbDoctors.Location;
				lblDueDate.Location = Label5.Location;
				dtpDueDate.Location = dtpExpiryDate.Location;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			GetAllRecords();
			FillCombos();
			ReSetControls();
			btnAddPatient.Visible = false;
			dtpDueDate.CustomFormat = "dd-MMM-yyyy";
			dtpExpiryDate.CustomFormat = "dd-MMM-yyyy";
			txtCustomerCode.IsHomeDelivery = true;
			SetConfigurationBaseSetting();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefCity_Activated(object sender, EventArgs e)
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
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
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
					grdProducts.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdProducts.Row > 0)
					{
						grdProducts.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdProducts.Row >= 0)
					{
						grdProducts.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdProducts.Row = grdProducts.RowCount - 1;
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdProducts.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdProducts.GetRow() != null)
			{
				if (grdProducts.GetRow().RowType == RowType.TotalRow)
				{
					grdProducts.Row = checked(grdProducts.Row - 1);
				}
				else if (grdProducts.GetRow().RowType == RowType.FilterRow)
				{
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "City");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearchCustomer_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnAddPatient_Click(object sender, EventArgs e)
	{
		try
		{
			frmPatientQuick frmPatientQuick2 = new frmPatientQuick();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmPatientQuick2, frmPatientQuick2.Name);
			frmPatientQuick2.ShowInTaskbar = false;
			frmPatientQuick2.CustomerId = CustomerId;
			frmPatientQuick2.CustomerShopId = CustomerShopId;
			int num = 0;
			if (frmPatientQuick2.ShowDialog() == DialogResult.OK)
			{
				num = Conversions.ToInteger(frmPatientQuick2.Tag);
			}
			cmbPatients.DataSource = null;
			DataTable customerPatients = new BookOrderDAL().GetCustomerPatients(CustomerId, CustomerShopId);
			DataRow dataRow = customerPatients.NewRow();
			dataRow["patientid"] = 0;
			dataRow["firstname"] = ModUtlVariables.gstrComboZeroIndexString;
			customerPatients.Rows.InsertAt(dataRow, 0);
			cmbPatients.DisplayMember = "firstname";
			cmbPatients.ValueMember = "patientid";
			cmbPatients.DataSource = customerPatients;
			cmbPatients.SelectedValue = num;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnAddDoctors_Click(object sender, EventArgs e)
	{
		try
		{
			frmDoctorQuick frmDoctorQuick2 = new frmDoctorQuick();
			frmDoctorQuick2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmDoctorQuick2, frmDoctorQuick2.Name);
			int num = 0;
			if (frmDoctorQuick2.ShowDialog() == DialogResult.OK)
			{
				num = Conversions.ToInteger(frmDoctorQuick2.Tag);
			}
			cmbDoctors.DataSource = null;
			DataTable doctors = new BookOrderDAL().GetDoctors();
			DataRow dataRow = doctors.NewRow();
			dataRow["ID"] = 0;
			dataRow["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			doctors.Rows.InsertAt(dataRow, 0);
			cmbDoctors.DisplayMember = "Name";
			cmbDoctors.ValueMember = "ID";
			cmbDoctors.DataSource = doctors;
			cmbDoctors.SelectedValue = num;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtName_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (CustomerId > 0)
			{
				btnAddPatient.Visible = true;
			}
			else
			{
				btnAddPatient.Visible = false;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnBrowse_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog openFileDialog = dlgPrescriptionImage;
			openFileDialog.Title = "Please Select an Image";
			openFileDialog.Filter = "JPG Files (*.jpg)|*.jpg|JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png|GIF Files (*.gif)|*.gif";
			openFileDialog.FilterIndex = 0;
			openFileDialog.FileName = "";
			object left = openFileDialog.ShowDialog();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.OK, TextCompare: false))
			{
				txtPresImagepath.Text = dlgPrescriptionImage.FileName;
			}
			openFileDialog = null;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void CreateContextMenu()
	{
		ContextMenu contextMenu = new ContextMenu();
		MenuItem item = new MenuItem("Exit");
		contextMenu.MenuItems.Add(item);
		NotifyIcon1.ContextMenu = contextMenu;
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(cmbBranch.SelectedValue, 1, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select branch.");
					cmbBranch.Focus();
					return;
				}
				bool flag = false;
				try
				{
					flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Block_Items_For_Sale"));
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					flag = false;
					ProjectData.ClearProjectError();
				}
				if (flag)
				{
					DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("select count(Block_Product_Id) from tblBlockPrdctsForSale where product_item_id=" + Conversions.ToString(UiCtrlProductCode1.ProductItemID), " and shopID="), cmbBranch.SelectedValue), "")));
					if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: false))
					{
						throw new Exception("" + UiCtrlProductCode1.ProductCode + " is blocked for sale.");
					}
				}
				DataTable dataTable = (DataTable)grdProducts.DataSource;
				int num = dataTable.Rows.Count;
				DataRow dataRow2 = dataTable.NewRow();
				double qty = UiCtrlProductCode1.Qty;
				if (num > 0)
				{
					int num2 = num - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3][0], UiCtrlProductCode1.ProductItemID, TextCompare: false))
						{
							num = num3;
							break;
						}
						num3++;
					}
				}
				if (num == dataTable.Rows.Count)
				{
					DataTable productShopQty = new BookOrderDAL().GetProductShopQty(UiCtrlProductCode1.ProductItemID.ToString(), Conversions.ToInteger(cmbBranch.SelectedValue));
					double num6 = 0.0;
					if (productShopQty.Rows.Count > 0)
					{
						num6 = Convert.ToDouble(productShopQty.Rows[0][0].ToString());
					}
					dataRow2[0] = UiCtrlProductCode1.ProductItemID;
					dataRow2[1] = UiCtrlProductCode1.ProductCode;
					dataRow2[2] = UiCtrlProductCode1.ProductName;
					dataRow2[3] = num6;
					dataRow2[4] = qty;
					dataRow2[5] = UiCtrlProductCode1.Price;
					dataRow2[6] = qty * UiCtrlProductCode1.Price;
					dataRow2[7] = "Delete";
					dataTable.Rows.InsertAt(dataRow2, num);
				}
				else
				{
					int num7 = dataTable.Rows.Count - 1;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						int num5 = num7;
						if (num9 > num5)
						{
							break;
						}
						if (num8 == num)
						{
							qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdProducts.GetValue(4))) + 1.0;
							grdProducts.SetValue(4, qty);
							grdProducts.SetValue(6, Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdProducts.GetValue(5))) * qty);
							grdProducts.UpdateData();
							break;
						}
						grdProducts.MoveNext();
						num8++;
					}
				}
				ApplyGridSettings("grdProducts");
			}
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception ex5 = ex4;
				ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdProducts_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdProducts.AllowDelete = InheritableBoolean.True;
			if (grdProducts.RecordCount == 1)
			{
				DataTable dataTable = (DataTable)grdProducts.DataSource;
				dataTable.Rows.Clear();
				grdProducts.DataSource = dataTable;
				return;
			}
			grdProducts.Delete();
			grdProducts.Update();
			grdProducts.Refetch();
			DataTable dataTable2 = (DataTable)grdProducts.DataSource;
			dataTable2.AcceptChanges();
			grdProducts.DataSource = dataTable2;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHold_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			UiCtrlProductCode1.AllowHold = chkHold.Checked;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkisRegular_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			bool enabled = chkisRegular.Checked;
			txtIntervalDays.Enabled = enabled;
			txtDescription.Enabled = enabled;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCheckStock_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdProducts.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				return;
			}
			DataTable dataTable = (DataTable)grdProducts.DataSource;
			strPItemIds = string.Empty;
			foreach (DataRow row in dataTable.Rows)
			{
				if (strPItemIds.Length <= 0)
				{
					strPItemIds = Conversions.ToString(row[0]);
				}
				else
				{
					strPItemIds = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strPItemIds + ",", row[0]));
				}
			}
			frmShowProductStockHomeDelivery frmShowProductStockHomeDelivery2 = new frmShowProductStockHomeDelivery(CustomerId, strPItemIds);
			frmShowProductStockHomeDelivery2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmShowProductStockHomeDelivery2, frmShowProductStockHomeDelivery2.Name);
			frmShowProductStockHomeDelivery2.ShowDialog();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdRegularOrders_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Column.Caption, "Load Pic", TextCompare: false) != 0)
			{
				return;
			}
			string filename = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.GetSystemConfigurationValue("PrescriptionPath") + "\\", grdRegularOrders.GetValue(0)), ".Png"));
			try
			{
				frmImageViewer frmImageViewer2 = new frmImageViewer();
				frmImageViewer2.ImageSource = Image.FromFile(filename);
				txtPresImagepath.Text = filename;
				if (DateTime.Compare(Convert.ToDateTime(grdRegularOrders.GetValue(14).ToString()).Date, CBOCollectionDAL.GetServerDateTime().Date) < 0)
				{
					frmImageViewer2.Text = "Expired";
					frmImageViewer2.ShowDialog();
					ModUtlGlobalFunctions.ShowErrorMessage("Prescription has been expired.");
					txtPresImagepath.Text = string.Empty;
				}
				else
				{
					frmImageViewer2.Text = "";
					frmImageViewer2.ShowDialog();
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdRegularOrders_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			int orderId = Convert.ToInt32(grdRegularOrders.GetValue(0).ToString());
			LoadRegularOrder(orderId);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdProducts.RowCount <= 0)
			{
				return;
			}
			DataTable dataTable = (DataTable)grdProducts.DataSource;
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = false;
			try
			{
				flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Block_Items_For_Sale"));
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				flag = false;
				ProjectData.ClearProjectError();
			}
			foreach (DataRow row in dataTable.Rows)
			{
				int num = 0;
				if (flag)
				{
					DataRow dataRow2 = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select count(Block_Product_Id) from tblBlockPrdctsForSale where product_item_id=", row[0]), " and shopID="), cmbBranch.SelectedValue), "")));
					if (dataRow2 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow2[0], 0, TextCompare: false))
					{
						if (text2.Length <= 0)
						{
							text2 = Conversions.ToString(row[0]);
							num = Conversions.ToInteger(row[0]);
						}
						else
						{
							text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + ",", row[0]));
							num = Conversions.ToInteger(row[0]);
						}
					}
				}
				text = ((text.Length > 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", row[0])) : Conversions.ToString(row[0]));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
			{
				DataView defaultView = dataTable.DefaultView;
				defaultView.RowFilter = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Item Id] NOT IN (", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) == 0, 0, text2)), ")"));
				DataTable dataTable2 = defaultView.ToTable();
				dataTable.Dispose();
				dataTable = dataTable2;
			}
			DataTable productShopQty = new BookOrderDAL().GetProductShopQty(text, Conversions.ToInteger(cmbBranch.SelectedValue));
			double num2 = 0.0;
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (productShopQty.Rows.Count > 0)
				{
					foreach (DataRow row3 in productShopQty.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2[0], row3["Product_Item_Id"], TextCompare: false))
						{
							num2 = Conversion.Val(RuntimeHelpers.GetObjectValue(row3["Quantity"]));
							row2[3] = num2;
						}
					}
				}
				else
				{
					row2[3] = 0;
				}
			}
			grdProducts.DataSource = dataTable;
			grdProducts.RetrieveStructure();
			ApplyGridSettings("grdProducts");
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRecords_Click(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void SendSMSforOrders(string StrMobile, string MessageBody)
	{
		try
		{
			StrMobile = BuildMobile(StrMobile);
			if (StrMobile.Trim().Length > 0)
			{
				string commandText = " insert into tblsmsLog  (sms_number , sms_text , send_status  )  values ( N'" + StrMobile + "' , N'" + MessageBody + "' , N'false'  ) ";
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	public string BuildMobile(string StrMobile)
	{
		checked
		{
			string result = default(string);
			try
			{
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
				}
				FileStream fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				string[] array = StrMobile.Split(',');
				StrMobile = string.Empty;
				count = 0;
				DataTable dataTable = null;
				string[] array2 = array;
				int num2 = default(int);
				foreach (string text in array2)
				{
					num2++;
					if (text.Length > 0)
					{
						string text2 = text;
						if (text2.Length >= 10)
						{
							string text3 = text2.Substring(0, 2);
							string text4 = text2.Trim().Replace("-", "").Replace(" ", "")
								.Replace(".", "");
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.Substring(0, 1), "+", TextCompare: false) == 0)
							{
								text4 = text4.Substring(1, text4.Length - 1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text4 = "92" + text4;
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.Substring(0, 1), "0", TextCompare: false) == 0)
							{
								text4 = text4.Substring(1, text4.Length - 1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text4 = "92" + text4;
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.Substring(0, 3), "920", TextCompare: false) == 0)
							{
								text4 = "92" + text4.Remove(0, 3);
							}
							if ((text4.Length == 11) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.Substring(0, 2), "92", TextCompare: false) != 0))
							{
								text4 = "92" + text4;
							}
							if ((text4.Length < 12) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.Substring(0, 3), "923", TextCompare: false) != 0))
							{
								count++;
								WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", text.Trim());
							}
							else if (!StrMobile.Contains(text4))
							{
								StrMobile = StrMobile + text4 + ", ";
							}
						}
						else
						{
							count++;
							WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", text.Trim());
						}
					}
					else
					{
						count++;
						WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", text.Trim());
					}
				}
				result = StrMobile;
				return result;
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				MessageBox.Show(ex3.Message);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public void WriteFile(string path, string Moble)
	{
		try
		{
			StreamWriter streamWriter = File.AppendText(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
			streamWriter.WriteLine("Number = '" + Moble + "'");
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void txtCustomerNo_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (Versioned.IsNumeric(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0) | char.IsControl(e.KeyChar))
			{
				e.Handled = false;
			}
			else
			{
				e.Handled = true;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomerNo_Leave(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCustomerNo_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				if (txtCustomerNo.Text.Trim().Length < 10)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Invalid phone number entered.");
				}
				else
				{
					GetAllRecords();
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbTopRecods_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (CustomerId > 0)
			{
				string topRecoreds = Conversions.ToString(Interaction.IIf(cmbTopRecods.SelectedIndex < 3, " Top " + cmbTopRecods.Text + " ", ""));
				DataTable regularOrders = new BookOrderDAL().GetRegularOrders(DateTime.MinValue, DateTime.MinValue, CustomerId, 2, topRecoreds, CustomerShopId);
				grdRegularOrders.DataSource = regularOrders;
				grdRegularOrders.RetrieveStructure(retrieveChildTables: true);
				ApplyGridSettings("grdRegularOrders");
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtIntervalDays_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (LikeOperator.LikeString(Conversions.ToString(e.KeyChar), "-", CompareMethod.Binary) | Versioned.IsNumeric(e.KeyChar) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) == 0) | char.IsControl(e.KeyChar))
			{
				e.Handled = false;
				dtpDueDate.Value = DateTime.Now.AddDays(Conversion.Val(txtIntervalDays.Text));
			}
			else
			{
				e.Handled = true;
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtIntervalDays_Leave(object sender, EventArgs e)
	{
		try
		{
			dtpDueDate.Value = DateTime.Now.AddDays(Conversion.Val(txtIntervalDays.Text));
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	protected virtual void Finalize()
	{
	}

	private void btnSearchOrders_Click(object sender, EventArgs e)
	{
		int isAllUsers = (chkAllUsers.Checked ? 1 : ModUtlVariables.gObjUserInfo.UserID);
		int orderNo = ((!string.IsNullOrEmpty(txtOrderNo.Text.ToString())) ? Convert.ToInt32(txtOrderNo.Text.ToString()) : 0);
		DataTable searchedOrders = new BookOrderDAL().GetSearchedOrders(dtpDateFrom.Value, dtpDateTo.Value, isAllUsers, orderNo, txtCustomerCode.CustomerID);
		grdSearchedOrders.DataSource = searchedOrders;
		grdSearchedOrders.RetrieveStructure(retrieveChildTables: true);
		ApplyGridSettings("grdSearchedOrders");
		if (searchedOrders.Rows.Count > 0)
		{
			TextBox txtGridTitle = UiCtrlGridBar3.txtGridTitle;
			object instance = dtpDateFrom.Value.Date;
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
			bool[] array2 = new bool[1] { true };
			object right = NewLateBinding.LateGet(instance, null, "ToString", array, null, null, array2);
			if (array2[0])
			{
				global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
			}
			object left = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Recent Orders From ", right), " to ");
			object instance2 = dtpDateTo.Value.Date;
			object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
			bool[] array4 = new bool[1] { true };
			object right2 = NewLateBinding.LateGet(instance2, null, "ToString", array3, null, null, array4);
			if (array4[0])
			{
				global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array3[0]);
			}
			txtGridTitle.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left, right2));
		}
	}

	private void TabBookOrder_Selected(object sender, TabControlEventArgs e)
	{
		if (e.TabPage.ToString().Contains("Search Orders"))
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
		}
		else
		{
			btnSave.Enabled = true;
			btnCancel.Enabled = true;
		}
	}

	private void UpdateOrderDate()
	{
		try
		{
			if (new BookOrderDAL().UpdateOrderDueDate(RegularOrderID, dtpDueDate.Value))
			{
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}

	private void btnOrderActualValue_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdProducts.RowCount < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgOneRecordValidation"));
				return;
			}
			if (cmbBranch.SelectedIndex < 1)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select branch");
				cmbBranch.Focus();
				return;
			}
			NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmNonPaymentTill");
			if (formSecurityControls["View"] == null)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("User did Not have Non Payment Till Rights");
				return;
			}
			((MDIParent1)MdiParent).ddlShop.SelectedValue = RuntimeHelpers.GetObjectValue(cmbBranch.SelectedValue);
			((MDIParent1)MdiParent).mnuNonPaymentTill.PerformClick();
			MyProject.Forms.frmSaleAndReturn.ProcessHomeDeliveryOrder(0, (DataTable)grdProducts.DataSource);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdProducts_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 4)
			{
				double num = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdProducts.GetValue(4))), 0, RuntimeHelpers.GetObjectValue(grdProducts.GetValue(4))));
				grdProducts.SetValue(6, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num, grdProducts.GetValue(5)));
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdProducts_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index == 4)
			{
				if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(e.Value, 0, TextCompare: false))
				{
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool IsDrugItem(int ProductItemId)
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductAttributeList.ToString()], "[Product_Item_Id] = '" + Conversions.ToString(ProductItemId) + "'");
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count > 0)
			{
				DataRowView dataRowView = filterDataFromDataTable[0];
				if (Conversion.Val(dataRowView[2].ToString().Length) > 0.0)
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			throw ex3;
		}
	}
}
