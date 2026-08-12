using System;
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
public class frmReserveTable : Form, IGeneral
{
	private enum EnumGridRecords
	{
		ReserveId,
		TransactionDate,
		PersonName,
		ReserveStartTime,
		ReserveEndTime,
		NoOfPersons,
		AdvancePayment,
		ReserveDate,
		PhoneMobile,
		PhoneOther,
		PersonEmail,
		PersonAddress,
		Status,
		Remarks,
		ReservedBy,
		ServedBy
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabReservation")]
	private TabControl _TabReservation;

	[AccessedThroughProperty("tabpgReservations")]
	private TabPage _tabpgReservations;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblNoOfPersons")]
	private Label _lblNoOfPersons;

	[AccessedThroughProperty("txtNoOfPersons")]
	private TextBox _txtNoOfPersons;

	[AccessedThroughProperty("txtPersonName")]
	private TextBox _txtPersonName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("tabpgRecords")]
	private TabPage _tabpgRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("gridbarMaster")]
	private uiCtrlGridBar _gridbarMaster;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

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

	[AccessedThroughProperty("grpPersonInfo")]
	private GroupBox _grpPersonInfo;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtPersonAddress")]
	private TextBox _txtPersonAddress;

	[AccessedThroughProperty("lblPersonEmail")]
	private Label _lblPersonEmail;

	[AccessedThroughProperty("txtPersonEmail")]
	private TextBox _txtPersonEmail;

	[AccessedThroughProperty("lblPhoneLandline")]
	private Label _lblPhoneLandline;

	[AccessedThroughProperty("txtPhoneLandline")]
	private TextBox _txtPhoneLandline;

	[AccessedThroughProperty("lblPhoneMobile")]
	private Label _lblPhoneMobile;

	[AccessedThroughProperty("txtPhoneMobile")]
	private TextBox _txtPhoneMobile;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lblRemarks")]
	private Label _lblRemarks;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("lblAdvPayment")]
	private Label _lblAdvPayment;

	[AccessedThroughProperty("lblStartTime")]
	private Label _lblStartTime;

	[AccessedThroughProperty("lblReserveFor")]
	private Label _lblReserveFor;

	[AccessedThroughProperty("dtpReservation")]
	private DateTimePicker _dtpReservation;

	[AccessedThroughProperty("dtpEndTime")]
	private DateTimePicker _dtpEndTime;

	[AccessedThroughProperty("dtpStartTime")]
	private DateTimePicker _dtpStartTime;

	[AccessedThroughProperty("dtpCallDate")]
	private DateTimePicker _dtpCallDate;

	[AccessedThroughProperty("lblCallDate")]
	private Label _lblCallDate;

	[AccessedThroughProperty("lblEndTime")]
	private Label _lblEndTime;

	[AccessedThroughProperty("txtAdvPayment")]
	private TextBox _txtAdvPayment;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("grpTable")]
	private GroupBox _grpTable;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lblSelectedTables")]
	private Label _lblSelectedTables;

	[AccessedThroughProperty("lblAvailableTables")]
	private Label _lblAvailableTables;

	[AccessedThroughProperty("lstSelectedTables")]
	private ListBox _lstSelectedTables;

	[AccessedThroughProperty("lstAvailableTables")]
	private ListBox _lstAvailableTables;

	[AccessedThroughProperty("lblFloors")]
	private Label _lblFloors;

	[AccessedThroughProperty("lstFloors")]
	private ListBox _lstFloors;

	[AccessedThroughProperty("btnRemove")]
	private Button _btnRemove;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lstReservedtabled")]
	private ListBox _lstReservedtabled;

	[AccessedThroughProperty("lblHall")]
	private Label _lblHall;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("optCancelled")]
	private RadioButton _optCancelled;

	[AccessedThroughProperty("optServed")]
	private RadioButton _optServed;

	[AccessedThroughProperty("optReserved")]
	private RadioButton _optReserved;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("RadioButtonForAutoCLosed")]
	private RadioButton _RadioButtonForAutoCLosed;

	private NameValueCollection mobjControlList;

	private ReserveTable objRsvTable;

	private int intPkId;

	private DataTable dtAvailableTables;

	private DataTable dtSelectedTables;

	internal virtual TabControl TabReservation
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabReservation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabReservation_Click;
			EventHandler value3 = TabReservation_TabIndexChanged;
			if (_TabReservation != null)
			{
				_TabReservation.Click -= value2;
				_TabReservation.TabIndexChanged -= value3;
			}
			_TabReservation = value;
			if (_TabReservation != null)
			{
				_TabReservation.Click += value2;
				_TabReservation.TabIndexChanged += value3;
			}
		}
	}

	internal virtual TabPage tabpgReservations
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgReservations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgReservations = value;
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

	internal virtual Label lblNoOfPersons
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNoOfPersons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNoOfPersons = value;
		}
	}

	internal virtual TextBox txtNoOfPersons
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfPersons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNoOfPersons = value;
		}
	}

	internal virtual TextBox txtPersonName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPersonName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPersonName = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
		}
	}

	internal virtual TabPage tabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgRecords = value;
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

	internal virtual uiCtrlGridBar gridbarMaster
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridbarMaster;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gridbarMaster = value;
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
			EventHandler value2 = grdAllRecords_DoubleClick;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.SelectionChanged += value3;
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

	internal virtual GroupBox grpPersonInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPersonInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPersonInfo = value;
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

	internal virtual TextBox txtPersonAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPersonAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPersonAddress = value;
		}
	}

	internal virtual Label lblPersonEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPersonEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPersonEmail = value;
		}
	}

	internal virtual TextBox txtPersonEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPersonEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPersonEmail = value;
		}
	}

	internal virtual Label lblPhoneLandline
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhoneLandline;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhoneLandline = value;
		}
	}

	internal virtual TextBox txtPhoneLandline
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhoneLandline;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPhoneMobile_KeyPress;
			if (_txtPhoneLandline != null)
			{
				_txtPhoneLandline.KeyPress -= value2;
			}
			_txtPhoneLandline = value;
			if (_txtPhoneLandline != null)
			{
				_txtPhoneLandline.KeyPress += value2;
			}
		}
	}

	internal virtual Label lblPhoneMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhoneMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhoneMobile = value;
		}
	}

	internal virtual TextBox txtPhoneMobile
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhoneMobile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPhoneMobile_KeyPress;
			if (_txtPhoneMobile != null)
			{
				_txtPhoneMobile.KeyPress -= value2;
			}
			_txtPhoneMobile = value;
			if (_txtPhoneMobile != null)
			{
				_txtPhoneMobile.KeyPress += value2;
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

	internal virtual Label lblRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRemarks = value;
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

	internal virtual Label lblAdvPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAdvPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAdvPayment = value;
		}
	}

	internal virtual Label lblStartTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStartTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStartTime = value;
		}
	}

	internal virtual Label lblReserveFor
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReserveFor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReserveFor = value;
		}
	}

	internal virtual DateTimePicker dtpReservation
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpReservation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpEndTime_ValueChanged;
			if (_dtpReservation != null)
			{
				_dtpReservation.ValueChanged -= value2;
			}
			_dtpReservation = value;
			if (_dtpReservation != null)
			{
				_dtpReservation.ValueChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpEndTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpEndTime_ValueChanged;
			if (_dtpEndTime != null)
			{
				_dtpEndTime.ValueChanged -= value2;
			}
			_dtpEndTime = value;
			if (_dtpEndTime != null)
			{
				_dtpEndTime.ValueChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpStartTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpEndTime_ValueChanged;
			EventHandler value3 = dtpStartTime_LostFocus;
			if (_dtpStartTime != null)
			{
				_dtpStartTime.ValueChanged -= value2;
				_dtpStartTime.LostFocus -= value3;
			}
			_dtpStartTime = value;
			if (_dtpStartTime != null)
			{
				_dtpStartTime.ValueChanged += value2;
				_dtpStartTime.LostFocus += value3;
			}
		}
	}

	internal virtual DateTimePicker dtpCallDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpCallDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpCallDate = value;
		}
	}

	internal virtual Label lblCallDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCallDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCallDate = value;
		}
	}

	internal virtual Label lblEndTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEndTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEndTime = value;
		}
	}

	internal virtual TextBox txtAdvPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdvPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAdvPayment = value;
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
			KeyPressEventHandler value2 = cmbStatus_KeyPress;
			if (_cmbStatus != null)
			{
				_cmbStatus.KeyPress -= value2;
			}
			_cmbStatus = value;
			if (_cmbStatus != null)
			{
				_cmbStatus.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarks = value;
		}
	}

	internal virtual GroupBox grpTable
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTable = value;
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

	internal virtual Label lblSelectedTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectedTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectedTables = value;
		}
	}

	internal virtual Label lblAvailableTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAvailableTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAvailableTables = value;
		}
	}

	internal virtual ListBox lstSelectedTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSelectedTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSelectedTables = value;
		}
	}

	internal virtual ListBox lstAvailableTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAvailableTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAvailableTables = value;
		}
	}

	internal virtual Label lblFloors
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFloors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFloors = value;
		}
	}

	internal virtual ListBox lstFloors
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstFloors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lstSelectedTables_SelectedIndexChanged;
			if (_lstFloors != null)
			{
				_lstFloors.SelectedIndexChanged -= value2;
			}
			_lstFloors = value;
			if (_lstFloors != null)
			{
				_lstFloors.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Button btnRemove
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRemove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnRemove != null)
			{
				_btnRemove.Click -= value2;
			}
			_btnRemove = value;
			if (_btnRemove != null)
			{
				_btnRemove.Click += value2;
			}
		}
	}

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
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

	internal virtual ListBox lstReservedtabled
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstReservedtabled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstReservedtabled = value;
		}
	}

	internal virtual Label lblHall
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHall;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHall = value;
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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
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

	internal virtual RadioButton optCancelled
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCancelled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCancelled = value;
		}
	}

	internal virtual RadioButton optServed
	{
		[DebuggerNonUserCode]
		get
		{
			return _optServed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optServed = value;
		}
	}

	internal virtual RadioButton optReserved
	{
		[DebuggerNonUserCode]
		get
		{
			return _optReserved;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optReserved = value;
		}
	}

	internal virtual RadioButton optAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAll = value;
		}
	}

	internal virtual RadioButton RadioButtonForAutoCLosed
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButtonForAutoCLosed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButtonForAutoCLosed = value;
		}
	}

	public frmReserveTable()
	{
		base.Activated += frmReserveTable_Activated;
		base.KeyDown += frmReserveTable_KeyDown;
		base.Load += frmReserveTable_Load;
		__ENCAddToList(this);
		dtAvailableTables = new DataTable();
		dtSelectedTables = new DataTable();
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
		this.TabReservation = new System.Windows.Forms.TabControl();
		this.tabpgReservations = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grpTable = new System.Windows.Forms.GroupBox();
		this.lblHall = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.lstReservedtabled = new System.Windows.Forms.ListBox();
		this.btnRemove = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.lblSelectedTables = new System.Windows.Forms.Label();
		this.lblAvailableTables = new System.Windows.Forms.Label();
		this.lstSelectedTables = new System.Windows.Forms.ListBox();
		this.lstAvailableTables = new System.Windows.Forms.ListBox();
		this.lblFloors = new System.Windows.Forms.Label();
		this.lstFloors = new System.Windows.Forms.ListBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.txtAdvPayment = new System.Windows.Forms.TextBox();
		this.dtpCallDate = new System.Windows.Forms.DateTimePicker();
		this.lblCallDate = new System.Windows.Forms.Label();
		this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
		this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
		this.dtpReservation = new System.Windows.Forms.DateTimePicker();
		this.lblRemarks = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.lblAdvPayment = new System.Windows.Forms.Label();
		this.lblEndTime = new System.Windows.Forms.Label();
		this.lblStartTime = new System.Windows.Forms.Label();
		this.lblReserveFor = new System.Windows.Forms.Label();
		this.lblNoOfPersons = new System.Windows.Forms.Label();
		this.txtNoOfPersons = new System.Windows.Forms.TextBox();
		this.grpPersonInfo = new System.Windows.Forms.GroupBox();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtPersonAddress = new System.Windows.Forms.TextBox();
		this.lblPersonEmail = new System.Windows.Forms.Label();
		this.txtPersonEmail = new System.Windows.Forms.TextBox();
		this.lblPhoneLandline = new System.Windows.Forms.Label();
		this.txtPhoneLandline = new System.Windows.Forms.TextBox();
		this.lblPhoneMobile = new System.Windows.Forms.Label();
		this.txtPhoneMobile = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.txtPersonName = new System.Windows.Forms.TextBox();
		this.tabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.optCancelled = new System.Windows.Forms.RadioButton();
		this.optServed = new System.Windows.Forms.RadioButton();
		this.optReserved = new System.Windows.Forms.RadioButton();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.btnSearch = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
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
		this.gridbarMaster = new Candela.uiCtrlGridBar();
		this.RadioButtonForAutoCLosed = new System.Windows.Forms.RadioButton();
		this.TabReservation.SuspendLayout();
		this.tabpgReservations.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpTable.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpPersonInfo.SuspendLayout();
		this.tabpgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabReservation.Controls.Add(this.tabpgReservations);
		this.TabReservation.Controls.Add(this.tabpgRecords);
		System.Windows.Forms.TabControl tabReservation = this.TabReservation;
		System.Drawing.Point location = new System.Drawing.Point(1, 1);
		tabReservation.Location = location;
		this.TabReservation.Name = "TabReservation";
		this.TabReservation.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabReservation2 = this.TabReservation;
		System.Drawing.Size size = new System.Drawing.Size(1028, 555);
		tabReservation2.Size = size;
		this.TabReservation.TabIndex = 0;
		this.tabpgReservations.Controls.Add(this.GroupBox3);
		this.tabpgReservations.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.tabpgReservations;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgReservations.Name = "tabpgReservations";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgReservations;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgReservations;
		size = new System.Drawing.Size(1020, 529);
		tabPage3.Size = size;
		this.tabpgReservations.TabIndex = 0;
		this.tabpgReservations.Text = "Reservations";
		this.tabpgReservations.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.grpTable);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(7, 215);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1010, 311);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 17;
		this.GroupBox3.TabStop = false;
		this.grpTable.Controls.Add(this.lblHall);
		this.grpTable.Controls.Add(this.Label1);
		this.grpTable.Controls.Add(this.lstReservedtabled);
		this.grpTable.Controls.Add(this.btnRemove);
		this.grpTable.Controls.Add(this.btnAdd);
		this.grpTable.Controls.Add(this.lblSelectedTables);
		this.grpTable.Controls.Add(this.lblAvailableTables);
		this.grpTable.Controls.Add(this.lstSelectedTables);
		this.grpTable.Controls.Add(this.lstAvailableTables);
		this.grpTable.Controls.Add(this.lblFloors);
		this.grpTable.Controls.Add(this.lstFloors);
		System.Windows.Forms.GroupBox groupBox3 = this.grpTable;
		location = new System.Drawing.Point(6, 9);
		groupBox3.Location = location;
		this.grpTable.Name = "grpTable";
		System.Windows.Forms.GroupBox groupBox4 = this.grpTable;
		size = new System.Drawing.Size(998, 296);
		groupBox4.Size = size;
		this.grpTable.TabIndex = 18;
		this.grpTable.TabStop = false;
		this.grpTable.Text = "Table Info";
		this.lblHall.AutoSize = true;
		System.Windows.Forms.Label label = this.lblHall;
		location = new System.Drawing.Point(885, 16);
		label.Location = location;
		this.lblHall.Name = "lblHall";
		System.Windows.Forms.Label label2 = this.lblHall;
		size = new System.Drawing.Size(0, 13);
		label2.Size = size;
		this.lblHall.TabIndex = 26;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(786, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(103, 13);
		label4.Size = size;
		this.Label1.TabIndex = 25;
		this.Label1.Text = "Reserved Tables of ";
		this.lstReservedtabled.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstReservedtabled;
		location = new System.Drawing.Point(787, 33);
		listBox.Location = location;
		this.lstReservedtabled.Name = "lstReservedtabled";
		System.Windows.Forms.ListBox listBox2 = this.lstReservedtabled;
		size = new System.Drawing.Size(179, 251);
		listBox2.Size = size;
		this.lstReservedtabled.TabIndex = 24;
		System.Windows.Forms.Button button = this.btnRemove;
		location = new System.Drawing.Point(529, 142);
		button.Location = location;
		this.btnRemove.Name = "btnRemove";
		System.Windows.Forms.Button button2 = this.btnRemove;
		size = new System.Drawing.Size(33, 33);
		button2.Size = size;
		this.btnRemove.TabIndex = 22;
		this.btnRemove.Text = "<";
		this.btnRemove.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnAdd;
		location = new System.Drawing.Point(529, 103);
		button3.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button4 = this.btnAdd;
		size = new System.Drawing.Size(33, 33);
		button4.Size = size;
		this.btnAdd.TabIndex = 21;
		this.btnAdd.Text = ">";
		this.btnAdd.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label5 = this.lblSelectedTables;
		location = new System.Drawing.Point(575, 15);
		label5.Location = location;
		this.lblSelectedTables.Name = "lblSelectedTables";
		System.Windows.Forms.Label label6 = this.lblSelectedTables;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblSelectedTables.TabIndex = 22;
		this.lblSelectedTables.Text = "Selected Tables";
		System.Windows.Forms.Label label7 = this.lblAvailableTables;
		location = new System.Drawing.Point(310, 15);
		label7.Location = location;
		this.lblAvailableTables.Name = "lblAvailableTables";
		System.Windows.Forms.Label label8 = this.lblAvailableTables;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblAvailableTables.TabIndex = 21;
		this.lblAvailableTables.Text = "Available Tables";
		this.lstSelectedTables.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox3 = this.lstSelectedTables;
		location = new System.Drawing.Point(578, 33);
		listBox3.Location = location;
		this.lstSelectedTables.Name = "lstSelectedTables";
		System.Windows.Forms.ListBox listBox4 = this.lstSelectedTables;
		size = new System.Drawing.Size(179, 251);
		listBox4.Size = size;
		this.lstSelectedTables.TabIndex = 23;
		this.lstAvailableTables.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox5 = this.lstAvailableTables;
		location = new System.Drawing.Point(313, 33);
		listBox5.Location = location;
		this.lstAvailableTables.Name = "lstAvailableTables";
		System.Windows.Forms.ListBox listBox6 = this.lstAvailableTables;
		size = new System.Drawing.Size(179, 251);
		listBox6.Size = size;
		this.lstAvailableTables.TabIndex = 20;
		System.Windows.Forms.Label label9 = this.lblFloors;
		location = new System.Drawing.Point(76, 15);
		label9.Location = location;
		this.lblFloors.Name = "lblFloors";
		System.Windows.Forms.Label label10 = this.lblFloors;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblFloors.TabIndex = 18;
		this.lblFloors.Text = "Floors";
		this.lstFloors.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox7 = this.lstFloors;
		location = new System.Drawing.Point(79, 33);
		listBox7.Location = location;
		this.lstFloors.Name = "lstFloors";
		System.Windows.Forms.ListBox listBox8 = this.lstFloors;
		size = new System.Drawing.Size(179, 251);
		listBox8.Size = size;
		this.lstFloors.TabIndex = 19;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.grpPersonInfo);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(7, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 209);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox2.Controls.Add(this.txtRemarks);
		this.GroupBox2.Controls.Add(this.cmbStatus);
		this.GroupBox2.Controls.Add(this.txtAdvPayment);
		this.GroupBox2.Controls.Add(this.dtpCallDate);
		this.GroupBox2.Controls.Add(this.lblCallDate);
		this.GroupBox2.Controls.Add(this.dtpEndTime);
		this.GroupBox2.Controls.Add(this.dtpStartTime);
		this.GroupBox2.Controls.Add(this.dtpReservation);
		this.GroupBox2.Controls.Add(this.lblRemarks);
		this.GroupBox2.Controls.Add(this.lblStatus);
		this.GroupBox2.Controls.Add(this.lblAdvPayment);
		this.GroupBox2.Controls.Add(this.lblEndTime);
		this.GroupBox2.Controls.Add(this.lblStartTime);
		this.GroupBox2.Controls.Add(this.lblReserveFor);
		this.GroupBox2.Controls.Add(this.lblNoOfPersons);
		this.GroupBox2.Controls.Add(this.txtNoOfPersons);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(391, 9);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(613, 192);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 8;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Reservation Info";
		System.Windows.Forms.TextBox textBox = this.txtRemarks;
		location = new System.Drawing.Point(151, 123);
		textBox.Location = location;
		this.txtRemarks.MaxLength = 500;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox2 = this.txtRemarks;
		size = new System.Drawing.Size(209, 59);
		textBox2.Size = size;
		this.txtRemarks.TabIndex = 16;
		this.txtRemarks.Tag = "";
		this.cmbStatus.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbStatus;
		location = new System.Drawing.Point(151, 97);
		comboBox.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbStatus;
		size = new System.Drawing.Size(116, 21);
		comboBox2.Size = size;
		this.cmbStatus.TabIndex = 15;
		System.Windows.Forms.TextBox textBox3 = this.txtAdvPayment;
		location = new System.Drawing.Point(467, 71);
		textBox3.Location = location;
		this.txtAdvPayment.MaxLength = 500;
		this.txtAdvPayment.Name = "txtAdvPayment";
		System.Windows.Forms.TextBox textBox4 = this.txtAdvPayment;
		size = new System.Drawing.Size(116, 20);
		textBox4.Size = size;
		this.txtAdvPayment.TabIndex = 14;
		this.txtAdvPayment.Tag = "";
		this.dtpCallDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpCallDate;
		location = new System.Drawing.Point(467, 18);
		dateTimePicker.Location = location;
		this.dtpCallDate.Name = "dtpCallDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpCallDate;
		size = new System.Drawing.Size(116, 20);
		dateTimePicker2.Size = size;
		this.dtpCallDate.TabIndex = 10;
		this.dtpCallDate.TabStop = false;
		System.Windows.Forms.Label label11 = this.lblCallDate;
		location = new System.Drawing.Point(333, 22);
		label11.Location = location;
		this.lblCallDate.Name = "lblCallDate";
		System.Windows.Forms.Label label12 = this.lblCallDate;
		size = new System.Drawing.Size(62, 15);
		label12.Size = size;
		this.lblCallDate.TabIndex = 24;
		this.lblCallDate.Text = "Booked On";
		this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpEndTime;
		location = new System.Drawing.Point(467, 44);
		dateTimePicker3.Location = location;
		this.dtpEndTime.Name = "dtpEndTime";
		this.dtpEndTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpEndTime;
		size = new System.Drawing.Size(116, 20);
		dateTimePicker4.Size = size;
		this.dtpEndTime.TabIndex = 12;
		this.dtpEndTime.Tag = "IsRequired";
		this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpStartTime;
		location = new System.Drawing.Point(151, 45);
		dateTimePicker5.Location = location;
		this.dtpStartTime.Name = "dtpStartTime";
		this.dtpStartTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpStartTime;
		size = new System.Drawing.Size(116, 20);
		dateTimePicker6.Size = size;
		this.dtpStartTime.TabIndex = 11;
		this.dtpStartTime.Tag = "IsRequired";
		this.dtpReservation.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpReservation;
		location = new System.Drawing.Point(151, 19);
		dateTimePicker7.Location = location;
		this.dtpReservation.Name = "dtpReservation";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpReservation;
		size = new System.Drawing.Size(116, 20);
		dateTimePicker8.Size = size;
		this.dtpReservation.TabIndex = 9;
		this.dtpReservation.Tag = "IsRequired";
		System.Windows.Forms.Label label13 = this.lblRemarks;
		location = new System.Drawing.Point(29, 126);
		label13.Location = location;
		this.lblRemarks.Name = "lblRemarks";
		System.Windows.Forms.Label label14 = this.lblRemarks;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblRemarks.TabIndex = 20;
		this.lblRemarks.Text = "Remarks";
		System.Windows.Forms.Label label15 = this.lblStatus;
		location = new System.Drawing.Point(29, 100);
		label15.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label16 = this.lblStatus;
		size = new System.Drawing.Size(81, 15);
		label16.Size = size;
		this.lblStatus.TabIndex = 19;
		this.lblStatus.Text = "Status";
		System.Windows.Forms.Label label17 = this.lblAdvPayment;
		location = new System.Drawing.Point(333, 74);
		label17.Location = location;
		this.lblAdvPayment.Name = "lblAdvPayment";
		System.Windows.Forms.Label label18 = this.lblAdvPayment;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblAdvPayment.TabIndex = 18;
		this.lblAdvPayment.Text = "Advance Payment";
		System.Windows.Forms.Label label19 = this.lblEndTime;
		location = new System.Drawing.Point(333, 49);
		label19.Location = location;
		this.lblEndTime.Name = "lblEndTime";
		System.Windows.Forms.Label label20 = this.lblEndTime;
		size = new System.Drawing.Size(58, 15);
		label20.Size = size;
		this.lblEndTime.TabIndex = 17;
		this.lblEndTime.Text = "End Time";
		System.Windows.Forms.Label label21 = this.lblStartTime;
		location = new System.Drawing.Point(29, 48);
		label21.Location = location;
		this.lblStartTime.Name = "lblStartTime";
		System.Windows.Forms.Label label22 = this.lblStartTime;
		size = new System.Drawing.Size(100, 15);
		label22.Size = size;
		this.lblStartTime.TabIndex = 16;
		this.lblStartTime.Text = "Start Time";
		System.Windows.Forms.Label label23 = this.lblReserveFor;
		location = new System.Drawing.Point(29, 22);
		label23.Location = location;
		this.lblReserveFor.Name = "lblReserveFor";
		System.Windows.Forms.Label label24 = this.lblReserveFor;
		size = new System.Drawing.Size(86, 15);
		label24.Size = size;
		this.lblReserveFor.TabIndex = 15;
		this.lblReserveFor.Text = "Reservation For";
		System.Windows.Forms.Label label25 = this.lblNoOfPersons;
		location = new System.Drawing.Point(29, 74);
		label25.Location = location;
		this.lblNoOfPersons.Name = "lblNoOfPersons";
		System.Windows.Forms.Label label26 = this.lblNoOfPersons;
		size = new System.Drawing.Size(100, 15);
		label26.Size = size;
		this.lblNoOfPersons.TabIndex = 14;
		this.lblNoOfPersons.Text = "No. Of Persons";
		System.Windows.Forms.TextBox textBox5 = this.txtNoOfPersons;
		location = new System.Drawing.Point(151, 71);
		textBox5.Location = location;
		this.txtNoOfPersons.MaxLength = 500;
		this.txtNoOfPersons.Name = "txtNoOfPersons";
		System.Windows.Forms.TextBox textBox6 = this.txtNoOfPersons;
		size = new System.Drawing.Size(116, 20);
		textBox6.Size = size;
		this.txtNoOfPersons.TabIndex = 13;
		this.txtNoOfPersons.Tag = "";
		this.grpPersonInfo.Controls.Add(this.lblAddress);
		this.grpPersonInfo.Controls.Add(this.txtPersonAddress);
		this.grpPersonInfo.Controls.Add(this.lblPersonEmail);
		this.grpPersonInfo.Controls.Add(this.txtPersonEmail);
		this.grpPersonInfo.Controls.Add(this.lblPhoneLandline);
		this.grpPersonInfo.Controls.Add(this.txtPhoneLandline);
		this.grpPersonInfo.Controls.Add(this.lblPhoneMobile);
		this.grpPersonInfo.Controls.Add(this.txtPhoneMobile);
		this.grpPersonInfo.Controls.Add(this.lblName);
		this.grpPersonInfo.Controls.Add(this.txtPersonName);
		System.Windows.Forms.GroupBox groupBox9 = this.grpPersonInfo;
		location = new System.Drawing.Point(6, 9);
		groupBox9.Location = location;
		this.grpPersonInfo.Name = "grpPersonInfo";
		System.Windows.Forms.GroupBox groupBox10 = this.grpPersonInfo;
		size = new System.Drawing.Size(379, 192);
		groupBox10.Size = size;
		this.grpPersonInfo.TabIndex = 2;
		this.grpPersonInfo.TabStop = false;
		this.grpPersonInfo.Text = "Person's Contact Info";
		System.Windows.Forms.Label label27 = this.lblAddress;
		location = new System.Drawing.Point(28, 126);
		label27.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label28 = this.lblAddress;
		size = new System.Drawing.Size(100, 15);
		label28.Size = size;
		this.lblAddress.TabIndex = 17;
		this.lblAddress.Text = "Address";
		System.Windows.Forms.TextBox textBox7 = this.txtPersonAddress;
		location = new System.Drawing.Point(134, 123);
		textBox7.Location = location;
		this.txtPersonAddress.MaxLength = 500;
		this.txtPersonAddress.Multiline = true;
		this.txtPersonAddress.Name = "txtPersonAddress";
		System.Windows.Forms.TextBox textBox8 = this.txtPersonAddress;
		size = new System.Drawing.Size(209, 59);
		textBox8.Size = size;
		this.txtPersonAddress.TabIndex = 7;
		this.txtPersonAddress.Tag = "";
		System.Windows.Forms.Label label29 = this.lblPersonEmail;
		location = new System.Drawing.Point(28, 100);
		label29.Location = location;
		this.lblPersonEmail.Name = "lblPersonEmail";
		System.Windows.Forms.Label label30 = this.lblPersonEmail;
		size = new System.Drawing.Size(100, 15);
		label30.Size = size;
		this.lblPersonEmail.TabIndex = 15;
		this.lblPersonEmail.Text = "Email";
		System.Windows.Forms.TextBox textBox9 = this.txtPersonEmail;
		location = new System.Drawing.Point(134, 97);
		textBox9.Location = location;
		this.txtPersonEmail.MaxLength = 500;
		this.txtPersonEmail.Name = "txtPersonEmail";
		System.Windows.Forms.TextBox textBox10 = this.txtPersonEmail;
		size = new System.Drawing.Size(209, 20);
		textBox10.Size = size;
		this.txtPersonEmail.TabIndex = 6;
		this.txtPersonEmail.Tag = "";
		System.Windows.Forms.Label label31 = this.lblPhoneLandline;
		location = new System.Drawing.Point(28, 74);
		label31.Location = location;
		this.lblPhoneLandline.Name = "lblPhoneLandline";
		System.Windows.Forms.Label label32 = this.lblPhoneLandline;
		size = new System.Drawing.Size(100, 15);
		label32.Size = size;
		this.lblPhoneLandline.TabIndex = 13;
		this.lblPhoneLandline.Text = "Landline No.";
		System.Windows.Forms.TextBox textBox11 = this.txtPhoneLandline;
		location = new System.Drawing.Point(134, 71);
		textBox11.Location = location;
		this.txtPhoneLandline.MaxLength = 500;
		this.txtPhoneLandline.Name = "txtPhoneLandline";
		System.Windows.Forms.TextBox textBox12 = this.txtPhoneLandline;
		size = new System.Drawing.Size(209, 20);
		textBox12.Size = size;
		this.txtPhoneLandline.TabIndex = 5;
		this.txtPhoneLandline.Tag = "";
		System.Windows.Forms.Label label33 = this.lblPhoneMobile;
		location = new System.Drawing.Point(28, 48);
		label33.Location = location;
		this.lblPhoneMobile.Name = "lblPhoneMobile";
		System.Windows.Forms.Label label34 = this.lblPhoneMobile;
		size = new System.Drawing.Size(100, 15);
		label34.Size = size;
		this.lblPhoneMobile.TabIndex = 11;
		this.lblPhoneMobile.Text = "Mobile No.";
		System.Windows.Forms.TextBox textBox13 = this.txtPhoneMobile;
		location = new System.Drawing.Point(134, 45);
		textBox13.Location = location;
		this.txtPhoneMobile.MaxLength = 500;
		this.txtPhoneMobile.Name = "txtPhoneMobile";
		System.Windows.Forms.TextBox textBox14 = this.txtPhoneMobile;
		size = new System.Drawing.Size(209, 20);
		textBox14.Size = size;
		this.txtPhoneMobile.TabIndex = 4;
		this.txtPhoneMobile.Tag = "";
		System.Windows.Forms.Label label35 = this.lblName;
		location = new System.Drawing.Point(28, 22);
		label35.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label36 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label36.Size = size;
		this.lblName.TabIndex = 9;
		this.lblName.Text = "Name";
		System.Windows.Forms.TextBox textBox15 = this.txtPersonName;
		location = new System.Drawing.Point(134, 19);
		textBox15.Location = location;
		this.txtPersonName.MaxLength = 500;
		this.txtPersonName.Name = "txtPersonName";
		System.Windows.Forms.TextBox textBox16 = this.txtPersonName;
		size = new System.Drawing.Size(209, 20);
		textBox16.Size = size;
		this.txtPersonName.TabIndex = 3;
		this.txtPersonName.Tag = "IsRequired";
		this.tabpgRecords.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage4 = this.tabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabpgRecords.Name = "tabpgRecords";
		System.Windows.Forms.TabPage tabPage5 = this.tabpgRecords;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.tabpgRecords;
		size = new System.Drawing.Size(1020, 529);
		tabPage6.Size = size;
		this.tabpgRecords.TabIndex = 1;
		this.tabpgRecords.Text = "Records";
		this.tabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.GroupBox6);
		this.GroupBox5.Controls.Add(this.GroupBox4);
		this.GroupBox5.Controls.Add(this.btnSearch);
		this.GroupBox5.Controls.Add(this.gridbarMaster);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(7, 6);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(1007, 517);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox6.Controls.Add(this.RadioButtonForAutoCLosed);
		this.GroupBox6.Controls.Add(this.optCancelled);
		this.GroupBox6.Controls.Add(this.optServed);
		this.GroupBox6.Controls.Add(this.optReserved);
		this.GroupBox6.Controls.Add(this.optAll);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox6;
		location = new System.Drawing.Point(509, 72);
		groupBox13.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox6;
		size = new System.Drawing.Size(373, 47);
		groupBox14.Size = size;
		this.GroupBox6.TabIndex = 12;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Mode Of Display";
		this.optCancelled.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optCancelled;
		location = new System.Drawing.Point(207, 20);
		radioButton.Location = location;
		this.optCancelled.Name = "optCancelled";
		System.Windows.Forms.RadioButton radioButton2 = this.optCancelled;
		size = new System.Drawing.Size(72, 17);
		radioButton2.Size = size;
		this.optCancelled.TabIndex = 3;
		this.optCancelled.TabStop = true;
		this.optCancelled.Text = "Cancelled";
		this.optCancelled.UseVisualStyleBackColor = true;
		this.optServed.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optServed;
		location = new System.Drawing.Point(133, 20);
		radioButton3.Location = location;
		this.optServed.Name = "optServed";
		System.Windows.Forms.RadioButton radioButton4 = this.optServed;
		size = new System.Drawing.Size(59, 17);
		radioButton4.Size = size;
		this.optServed.TabIndex = 2;
		this.optServed.TabStop = true;
		this.optServed.Text = "Served";
		this.optServed.UseVisualStyleBackColor = true;
		this.optReserved.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optReserved;
		location = new System.Drawing.Point(51, 20);
		radioButton5.Location = location;
		this.optReserved.Name = "optReserved";
		System.Windows.Forms.RadioButton radioButton6 = this.optReserved;
		size = new System.Drawing.Size(71, 17);
		radioButton6.Size = size;
		this.optReserved.TabIndex = 1;
		this.optReserved.TabStop = true;
		this.optReserved.Text = "Reserved";
		this.optReserved.UseVisualStyleBackColor = true;
		this.optAll.AutoSize = true;
		this.optAll.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optAll;
		location = new System.Drawing.Point(9, 20);
		radioButton7.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton8 = this.optAll;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.optAll.TabIndex = 0;
		this.optAll.TabStop = true;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.Label2);
		this.GroupBox4.Controls.Add(this.dtpTo);
		this.GroupBox4.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox4;
		location = new System.Drawing.Point(234, 65);
		groupBox15.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox4;
		size = new System.Drawing.Size(259, 54);
		groupBox16.Size = size;
		this.GroupBox4.TabIndex = 11;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label2;
		location = new System.Drawing.Point(133, 23);
		label37.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label38 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label38.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "_";
		this.dtpTo.Checked = false;
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.dtpTo;
		location = new System.Drawing.Point(152, 23);
		dateTimePicker9.Location = location;
		this.dtpTo.Name = "dtpTo";
		this.dtpTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.dtpTo;
		size = new System.Drawing.Size(98, 20);
		dateTimePicker10.Size = size;
		this.dtpTo.TabIndex = 1;
		this.dtpFrom.Checked = false;
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker11 = this.dtpFrom;
		location = new System.Drawing.Point(16, 23);
		dateTimePicker11.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		this.dtpFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker12 = this.dtpFrom;
		size = new System.Drawing.Size(109, 20);
		dateTimePicker12.Size = size;
		this.dtpFrom.TabIndex = 0;
		System.Windows.Forms.Button button5 = this.btnSearch;
		location = new System.Drawing.Point(888, 72);
		button5.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button6 = this.btnSearch;
		size = new System.Drawing.Size(87, 47);
		button6.Size = size;
		this.btnSearch.TabIndex = 10;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(2, 129);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1002, 382);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 8;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1029, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 24;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 34;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 25;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 33;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 26;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 32;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 27;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 31;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 28;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 30;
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
		this.btnNew.TabIndex = 29;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar obj = this.gridbarMaster;
		location = new System.Drawing.Point(5, 19);
		obj.Location = location;
		this.gridbarMaster.MyGrid = this.grdAllRecords;
		this.gridbarMaster.Name = "gridbarMaster";
		Candela.uiCtrlGridBar obj2 = this.gridbarMaster;
		size = new System.Drawing.Size(999, 25);
		obj2.Size = size;
		this.gridbarMaster.TabIndex = 9;
		this.gridbarMaster.TabStop = false;
		this.RadioButtonForAutoCLosed.AutoSize = true;
		System.Windows.Forms.RadioButton radioButtonForAutoCLosed = this.RadioButtonForAutoCLosed;
		location = new System.Drawing.Point(281, 20);
		radioButtonForAutoCLosed.Location = location;
		this.RadioButtonForAutoCLosed.Name = "RadioButtonForAutoCLosed";
		System.Windows.Forms.RadioButton radioButtonForAutoCLosed2 = this.RadioButtonForAutoCLosed;
		size = new System.Drawing.Size(82, 17);
		radioButtonForAutoCLosed2.Size = size;
		this.RadioButtonForAutoCLosed.TabIndex = 4;
		this.RadioButtonForAutoCLosed.TabStop = true;
		this.RadioButtonForAutoCLosed.Text = "Auto Closed";
		this.RadioButtonForAutoCLosed.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 608);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabReservation);
		this.Name = "frmReserveTable";
		this.Text = "Advance Table Reservations";
		this.TabReservation.ResumeLayout(false);
		this.tabpgReservations.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.grpTable.ResumeLayout(false);
		this.grpTable.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpPersonInfo.ResumeLayout(false);
		this.grpPersonInfo.PerformLayout();
		this.tabpgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.TotalRow = InheritableBoolean.False;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[3].FormatString = "hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[4].FormatString = "hh:mm:ss tt";
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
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
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnFirst.Enabled = false;
				btnLast.Enabled = false;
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			if (mobjControlList["btnExport"] == null)
			{
				gridbarMaster.btnExport.Enabled = false;
				gridbarMaster.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				gridbarMaster.btnPrint.Enabled = false;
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
				if (grdAllRecords.RecordCount != 0 && IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new ReserveTableDAL().Delete(objRsvTable))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
						grdAllRecords_SelectionChanged(null, null);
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
		try
		{
			DataTable all = new ConfigTableGroupsDAL().GetAll();
			lstFloors.DataSource = all;
			lstFloors.DisplayMember = "GroupName";
			lstFloors.ValueMember = "GroupId";
			string[] array = new string[3] { "Reserved", "Cancelled", "Served" };
			cmbStatus.Items.AddRange(array);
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
		try
		{
			objRsvTable = new ReserveTable();
			ReserveTable reserveTable = objRsvTable;
			reserveTable.ReserveId = intPkId;
			reserveTable.PersonName = txtPersonName.Text;
			reserveTable.PhoneMobile = txtPhoneMobile.Text;
			reserveTable.PhoneOther = txtPhoneLandline.Text;
			reserveTable.PersonEmail = txtPersonEmail.Text;
			reserveTable.PersonAddress = Strings.Replace(txtPersonAddress.Text, "'", "''");
			reserveTable.TransactionDate = dtpCallDate.Value;
			reserveTable.ReserveStartTime = Conversions.ToDate(dtpReservation.Value.ToShortDateString() + " " + dtpStartTime.Value.ToLongTimeString());
			reserveTable.ReserveEndTime = Conversions.ToDate(dtpReservation.Value.ToShortDateString() + " " + dtpEndTime.Value.ToLongTimeString());
			reserveTable.NoOfPersons = checked((int)Math.Round(Conversion.Val(txtNoOfPersons.Text)));
			reserveTable.AdvancePayment = Conversion.Val(txtAdvPayment.Text);
			reserveTable.Status = cmbStatus.Text;
			reserveTable.Remarks = Strings.Replace(txtRemarks.Text, "'", "''");
			reserveTable.ReservedBy = ModUtlVariables.gObjUserInfo.UserID;
			dtSelectedTables = (DataTable)lstSelectedTables.DataSource;
			if (dtSelectedTables != null)
			{
				foreach (DataRow row in dtSelectedTables.Rows)
				{
					reserveTable.ReservedTables = new ReserveTableDetail();
					reserveTable.ReservedTables.TableId = Conversions.ToInteger(row["TableId"]);
					reserveTable.ListOfReservedTables.Add(reserveTable.ReservedTables);
				}
			}
			reserveTable = null;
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
			DataTable all = new ReserveTableDAL().GetAll(Condition);
			grdAllRecords.ClearStructure();
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
		bool result;
		try
		{
			if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
			{
				goto IL_01d6;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPersonName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
				txtPersonName.Focus();
				result = false;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAdvPayment.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtAdvPayment.Text.Trim()))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				txtAdvPayment.Focus();
				result = false;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNoOfPersons.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtNoOfPersons.Text.Trim()))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
				txtNoOfPersons.Focus();
				result = false;
			}
			else if (DateTime.Compare(Conversions.ToDate(dtpEndTime.Value.ToLongTimeString()), Conversions.ToDate(dtpStartTime.Value.ToLongTimeString())) <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEndTimeVal"));
				dtpEndTime.Focus();
				result = false;
			}
			else
			{
				if (lstSelectedTables.Items.Count > 0)
				{
					goto IL_01d6;
				}
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoTableToSave"));
				lstAvailableTables.Focus();
				result = false;
			}
			goto end_IL_0002;
			IL_01d6:
			if (((dtpFrom.Checked & dtpTo.Checked) && DateTime.Compare(dtpFrom.Value.Date, dtpTo.Value.Date) > 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFrom.Focus();
				result = false;
			}
			else
			{
				FillModel();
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
			dtpReservation.Value = DateTime.Now.Date;
			dtpCallDate.Value = DateTime.Now;
			dtpCallDate.Enabled = false;
			dtpStartTime.Value = DateTime.Now;
			dtpEndTime.Value = DateTime.Now;
			txtPersonName.Text = string.Empty;
			txtPhoneMobile.Text = string.Empty;
			txtPhoneLandline.Text = string.Empty;
			txtPersonEmail.Text = string.Empty;
			txtPersonAddress.Text = string.Empty;
			txtNoOfPersons.Text = string.Empty;
			txtAdvPayment.Text = string.Empty;
			cmbStatus.SelectedIndex = 0;
			txtRemarks.Text = string.Empty;
			lstAvailableTables.DataSource = null;
			lstAvailableTables.Items.Clear();
			lstSelectedTables.DataSource = null;
			lstSelectedTables.Items.Clear();
			if (lstFloors.Items.Count > 0)
			{
				lstFloors.SelectedIndex = 0;
			}
			TabReservation.SelectedIndex = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
					if (dialogResult == DialogResult.Yes && new ReserveTableDAL().Add(objRsvTable))
					{
						GetAllRecords();
						short num = (short)(grdAllRecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, objRsvTable.ReserveId, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ReSetControls();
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
			throw ex2;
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes && new ReserveTableDAL().Update(objRsvTable))
					{
						GetAllRecords();
						short num = (short)(grdAllRecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, objRsvTable.ReserveId, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ReSetControls();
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
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void ShowDetail()
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.FilterRow)
			{
				ReSetControls();
				return;
			}
			intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
			txtPersonName.Text = grdAllRecords.GetValue(2).ToString();
			txtPhoneMobile.Text = grdAllRecords.GetValue(8).ToString();
			txtPhoneLandline.Text = grdAllRecords.GetValue(9).ToString();
			txtPersonEmail.Text = grdAllRecords.GetValue(10).ToString();
			txtPersonAddress.Text = grdAllRecords.GetValue(11).ToString();
			txtNoOfPersons.Text = grdAllRecords.GetValue(5).ToString();
			txtAdvPayment.Text = Conversions.ToString(Math.Round(Conversion.Val(grdAllRecords.GetValue(6).ToString()), global::Utility.Utility.gintAmountRound));
			txtRemarks.Text = grdAllRecords.GetValue(13).ToString();
			cmbStatus.Text = grdAllRecords.GetValue(12).ToString();
			dtpCallDate.Value = Convert.ToDateTime(grdAllRecords.GetValue(1).ToString());
			dtpReservation.Value = Convert.ToDateTime(grdAllRecords.GetValue(7).ToString());
			dtpStartTime.Value = Convert.ToDateTime(grdAllRecords.GetValue(3).ToString());
			dtpEndTime.Value = Convert.ToDateTime(grdAllRecords.GetValue(4).ToString());
			DataTable dataTable = (DataTable)new ReserveTableDAL().GetDetail(intPkId);
			lstFloors.SelectedValue = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["GroupId"]);
			DataTable dataTable2 = new DataTable();
			DataColumn column = new DataColumn("TableId", typeof(int));
			dataTable2.Columns.Add(column);
			column = new DataColumn("TableName", typeof(string));
			dataTable2.Columns.Add(column);
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2["TableId"] = RuntimeHelpers.GetObjectValue(row["TableId"]);
				dataRow2["TableName"] = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row["TableName"], "-"), row["GroupName"]);
				dataTable2.Rows.Add(dataRow2);
			}
			dataTable2.AcceptChanges();
			lstSelectedTables.DataSource = dataTable2;
			lstSelectedTables.DisplayMember = "TableName";
			lstSelectedTables.ValueMember = "TableId";
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void AddSelectedTable()
	{
		try
		{
			if (lstAvailableTables.Items.Count > 0)
			{
				dtAvailableTables = (DataTable)lstAvailableTables.DataSource;
				dtSelectedTables = (DataTable)Interaction.IIf((DataTable)lstSelectedTables.DataSource == null, dtAvailableTables.Clone(), (DataTable)lstSelectedTables.DataSource);
				DataRow dataRow = dtSelectedTables.NewRow();
				dataRow[0] = RuntimeHelpers.GetObjectValue(dtAvailableTables.Rows[lstAvailableTables.SelectedIndex][0]);
				dataRow[1] = RuntimeHelpers.GetObjectValue(dtAvailableTables.Rows[lstAvailableTables.SelectedIndex][1]);
				dtSelectedTables.Rows.Add(dataRow);
				dtSelectedTables.AcceptChanges();
				dtAvailableTables.Rows[lstAvailableTables.SelectedIndex].Delete();
				dtAvailableTables.AcceptChanges();
				lstAvailableTables.DataSource = dtAvailableTables;
				lstSelectedTables.DataSource = dtSelectedTables;
				lstSelectedTables.DisplayMember = "TableName";
				lstSelectedTables.ValueMember = "TableId";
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

	private void RemoveSelectedTable()
	{
		try
		{
			if (lstSelectedTables.Items.Count > 0)
			{
				dtAvailableTables = (DataTable)lstAvailableTables.DataSource;
				dtSelectedTables = (DataTable)lstSelectedTables.DataSource;
				DataRow dataRow = dtAvailableTables.NewRow();
				dataRow[0] = RuntimeHelpers.GetObjectValue(dtSelectedTables.Rows[lstSelectedTables.SelectedIndex][0]);
				dataRow[1] = RuntimeHelpers.GetObjectValue(dtSelectedTables.Rows[lstSelectedTables.SelectedIndex][1]);
				dtAvailableTables.Rows.Add(dataRow);
				dtAvailableTables.AcceptChanges();
				dtSelectedTables.Rows[lstSelectedTables.SelectedIndex].Delete();
				dtSelectedTables.AcceptChanges();
				lstSelectedTables.DataSource = dtSelectedTables;
				lstAvailableTables.DataSource = dtAvailableTables;
				lstAvailableTables.DisplayMember = "TableName";
				lstAvailableTables.ValueMember = "TableId";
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

	private void FillListOfAvailableTables()
	{
		try
		{
			DataTable dataTable = new DataTable();
			DateTime startTime = Conversions.ToDate(dtpReservation.Value.ToShortDateString() + " " + dtpStartTime.Value.ToLongTimeString());
			DateTime endTime = Conversions.ToDate(dtpReservation.Value.ToShortDateString() + " " + dtpEndTime.Value.ToLongTimeString());
			dataTable = (DataTable)new ReserveTableDAL().GetAvailableFloorTables(Conversions.ToInteger(lstFloors.SelectedValue), startTime, endTime);
			lstAvailableTables.DataSource = dataTable;
			lstAvailableTables.DisplayMember = "TableName";
			lstAvailableTables.ValueMember = "TableId";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmReserveTable_Activated(object sender, EventArgs e)
	{
		KeyPreview = true;
		txtPhoneMobile.TextAlign = HorizontalAlignment.Right;
		txtPhoneLandline.TextAlign = HorizontalAlignment.Right;
		txtNoOfPersons.TextAlign = HorizontalAlignment.Right;
		txtAdvPayment.TextAlign = HorizontalAlignment.Right;
	}

	private void frmReserveTable_KeyDown(object sender, KeyEventArgs e)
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
					grdAllRecords_DoubleClick(null, null);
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

	private void frmReserveTable_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			object instance = new ReserveTableDAL();
			NewLateBinding.LateCall(instance, null, "AutoCloseReservationByTime", new object[0], null, null, null, IgnoreReturn: true);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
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
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdAllRecords_DoubleClick(null, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnAdd.Name, TextCompare: false) == 0)
			{
				AddSelectedTable();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnRemove.Name, TextCompare: false) == 0)
			{
				RemoveSelectedTable();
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

	private void lstSelectedTables_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstFloors.SelectedValue.GetType().Name, "DataRowView", TextCompare: false) != 0)
			{
				FillListOfAvailableTables();
				GetListOfResrvdTables();
				lblHall.Text = lstFloors.Text.ToString();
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

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabReservation.SelectedIndex = 0;
				ShowDetail();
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount == 0)
				{
					return;
				}
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row < grdAllRecords.RowCount - 1)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void TabReservation_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabReservation.SelectedIndex == 1)
			{
				if (grdAllRecords.RecordCount > 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				GetAllRecords();
			}
			else if (grdAllRecords.RecordCount > 0)
			{
				if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					ShowDetail();
				}
				else
				{
					ReSetControls();
				}
			}
			else
			{
				ReSetControls();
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

	private void dtpStartTime_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpEndTime.Value, dtpStartTime.Value) < 0)
			{
				dtpEndTime.Value = dtpStartTime.Value;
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

	private void dtpEndTime_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(lstFloors.SelectedValue, 0, TextCompare: false))
			{
				FillListOfAvailableTables();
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

	private void GetListOfResrvdTables()
	{
		try
		{
			DataTable reservedTables = new ReserveTableDAL().GetReservedTables(Conversions.ToInteger(lstFloors.SelectedValue));
			lstReservedtabled.DataSource = reservedTables;
			lstReservedtabled.DisplayMember = "TableName";
			lstReservedtabled.ValueMember = "TableID";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabReservation_TabIndexChanged(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				ShowDetail();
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
			IsValidate();
			string text = " where 1=1 ";
			if (optReserved.Checked)
			{
				text += "  and Status = 'Reserved' ";
			}
			else if (optServed.Checked)
			{
				text += "and Status = 'Served'";
			}
			else if (optCancelled.Checked)
			{
				text += "and Status='Cancelled'";
			}
			else if (RadioButtonForAutoCLosed.Checked)
			{
				text += "and Status='Auto Closed'";
			}
			if (dtpFrom.Checked)
			{
				text = text + "  and ReserveEndTime  >= '" + Strings.Format(dtpFrom.Value.Date, "yyyy-MM-dd") + " 00:00:00' ";
			}
			if (dtpTo.Checked)
			{
				text = text + "  and ReserveEndTime <= '" + Strings.Format(dtpTo.Value.Date, "yyyy-MM-dd") + " 23:59:59' ";
			}
			GetAllRecords(text);
			if (grdAllRecords.RowCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	private void cmbStatus_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = true;
	}

	private void txtPhoneMobile_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
	}
}
