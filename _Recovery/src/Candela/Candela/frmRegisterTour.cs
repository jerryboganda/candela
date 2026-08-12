using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRegisterTour : Form, IGeneral
{
	public enum EnumGridVisotor
	{
		ID,
		TypeID,
		Type,
		Nation,
		City,
		Ethnic,
		Provnice,
		AgeGroupID,
		AgeGroup,
		Barcode,
		Delete
	}

	public enum EnumGridTourMaster
	{
		ID,
		ShopID,
		Shop,
		Tourcode,
		StartDate,
		EndDate,
		CompanyID,
		Compnay,
		CompanyCommission,
		LeaderID,
		Leader,
		LeaderCommission,
		IsFreelanceLeader,
		GuideId,
		Guide,
		GuideCommission,
		IsFreeLanceGuide,
		DriverId,
		Driver,
		DriverCommission,
		IsFreeLanceDriver,
		TransportModeID,
		TransportMode,
		VehicleNumber,
		VehicleDriverName,
		TransportCommission,
		EnteredUserID,
		CreatedBy,
		EnteredDate,
		EditedUserId,
		EditedBy,
		EditedDate,
		Status,
		CompanyCommissionAmount,
		CompanyCommissionClaimed,
		LeaderCommissionAmount,
		LeaderCommissionClaimed,
		VehicleCommissionAmount,
		VehicleCommissionClaimed,
		DriverCommissionAmount,
		DriverCommissionClaimed,
		GuideCommissionAmount,
		GuideCommissionClaimed,
		compname,
		leadername,
		guidename,
		drivername,
		CompamyCommissionID,
		LeaderCommissionID,
		GuideCommissionID,
		DriverCommissionID,
		VehicleCommissionID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabTour")]
	private TabControl _TabTour;

	[AccessedThroughProperty("NewTour")]
	private TabPage _NewTour;

	[AccessedThroughProperty("SearchTour")]
	private TabPage _SearchTour;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtTourcode")]
	private TextBox _txtTourcode;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("btnComapnySearch")]
	private Button _btnComapnySearch;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbCompanyCommision")]
	private ComboBox _cmbCompanyCommision;

	[AccessedThroughProperty("grpGuide")]
	private GroupBox _grpGuide;

	[AccessedThroughProperty("cmbGuideCommission")]
	private ComboBox _cmbGuideCommission;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("btnSearchGuide")]
	private Button _btnSearchGuide;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("grpLeader")]
	private GroupBox _grpLeader;

	[AccessedThroughProperty("chkFLTourLeader")]
	private CheckBox _chkFLTourLeader;

	[AccessedThroughProperty("cmbLeaderCommission")]
	private ComboBox _cmbLeaderCommission;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("btnLeaderSearch")]
	private Button _btnLeaderSearch;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("chkFLGuide")]
	private CheckBox _chkFLGuide;

	[AccessedThroughProperty("grpDriver")]
	private GroupBox _grpDriver;

	[AccessedThroughProperty("chkFLDriver")]
	private CheckBox _chkFLDriver;

	[AccessedThroughProperty("cmbDriverCommission")]
	private ComboBox _cmbDriverCommission;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("btnSearDriver")]
	private Button _btnSearDriver;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("grpTransport")]
	private GroupBox _grpTransport;

	[AccessedThroughProperty("cmbTransportMode")]
	private ComboBox _cmbTransportMode;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtCompany")]
	private TextBox _txtCompany;

	[AccessedThroughProperty("txtVehicleDriver")]
	private TextBox _txtVehicleDriver;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("btnRegisterTourTransport")]
	private Button _btnRegisterTourTransport;

	[AccessedThroughProperty("btnSearchVehicle")]
	private Button _btnSearchVehicle;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("cmbVehicleCommission")]
	private ComboBox _cmbVehicleCommission;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("grpCompany")]
	private GroupBox _grpCompany;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtLeader")]
	private TextBox _txtLeader;

	[AccessedThroughProperty("txtGuide")]
	private TextBox _txtGuide;

	[AccessedThroughProperty("txtDriver")]
	private TextBox _txtDriver;

	[AccessedThroughProperty("txtVehicle")]
	private TextBox _txtVehicle;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("cmbVisitorType")]
	private ComboBox _cmbVisitorType;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtEthnic")]
	private TextBox _txtEthnic;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("cmbNationality")]
	private ComboBox _cmbNationality;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtProvince")]
	private TextBox _txtProvince;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("txtBarCode")]
	private TextBox _txtBarCode;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("btnAddtoGrid")]
	private Button _btnAddtoGrid;

	[AccessedThroughProperty("grdVisitor")]
	private GridEX _grdVisitor;

	[AccessedThroughProperty("btnRegisterTourCompany")]
	private Button _btnRegisterTourCompany;

	[AccessedThroughProperty("btnRegisterTourDriver")]
	private Button _btnRegisterTourDriver;

	[AccessedThroughProperty("btnRegisterTourGuide")]
	private Button _btnRegisterTourGuide;

	[AccessedThroughProperty("btnRegisterTourLeader")]
	private Button _btnRegisterTourLeader;

	[AccessedThroughProperty("txtCity")]
	private TextBox _txtCity;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("grdBarAllRecords")]
	private uiCtrlGridBar _grdBarAllRecords;

	[AccessedThroughProperty("txtCompanyCommission")]
	private TextBox _txtCompanyCommission;

	[AccessedThroughProperty("txtLeaderCommission")]
	private TextBox _txtLeaderCommission;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("txtDriverCommission")]
	private TextBox _txtDriverCommission;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("txtGuideCommission")]
	private TextBox _txtGuideCommission;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("txtTransportCommission")]
	private TextBox _txtTransportCommission;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("btnCommisions")]
	private Button _btnCommisions;

	[AccessedThroughProperty("cmbAgeGroup")]
	private ComboBox _cmbAgeGroup;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("btnCloseArrival")]
	private Button _btnCloseArrival;

	[AccessedThroughProperty("grdBarVisotor")]
	private uiCtrlGridBar _grdBarVisotor;

	[AccessedThroughProperty("txtNoOfPassengers")]
	private TextBox _txtNoOfPassengers;

	[AccessedThroughProperty("lblNoOfPassengers")]
	private Label _lblNoOfPassengers;

	[AccessedThroughProperty("btnAddtoGridByNoOfPax")]
	private Button _btnAddtoGridByNoOfPax;

	[AccessedThroughProperty("btnRevertCompany")]
	private Button _btnRevertCompany;

	[AccessedThroughProperty("btnRevertDriver")]
	private Button _btnRevertDriver;

	[AccessedThroughProperty("btnRevertGuide")]
	private Button _btnRevertGuide;

	[AccessedThroughProperty("btnRevertLeader")]
	private Button _btnRevertLeader;

	[AccessedThroughProperty("btnRevertVehicle")]
	private Button _btnRevertVehicle;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	private string transactionmode;

	private bool OpenCommisionInDisableModel;

	private TourMaster mobjModel;

	private int rowCounter;

	private object showConfirmationMsg;

	private Hashtable newlyaddedBarcodes;

	private int intPkId;

	private NameValueCollection mobjControlList;

	private NameValueCollection mobjControlListForCompany;

	private NameValueCollection mobjControlListForTourLeader;

	private NameValueCollection mobjControlListForTourGuide;

	private NameValueCollection mobjControlListForTourDriver;

	private NameValueCollection mobjControlListForTourTransport;

	internal virtual TabControl TabTour
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabTour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabTour_SelectedIndexChanged;
			if (_TabTour != null)
			{
				_TabTour.SelectedIndexChanged -= value2;
			}
			_TabTour = value;
			if (_TabTour != null)
			{
				_TabTour.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage NewTour
	{
		[DebuggerNonUserCode]
		get
		{
			return _NewTour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NewTour = value;
		}
	}

	internal virtual TabPage SearchTour
	{
		[DebuggerNonUserCode]
		get
		{
			return _SearchTour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SearchTour = value;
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
			EventHandler value2 = btnNext_Click;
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
			EventHandler value2 = btnNext_Click;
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
			EventHandler value2 = btnNext_Click;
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
			EventHandler value2 = btnNext_Click;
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

	internal virtual TextBox txtTourcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTourcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTourcode = value;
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

	internal virtual DateTimePicker dtpStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartDate = value;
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

	internal virtual DateTimePicker dtpEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEndDate = value;
		}
	}

	internal virtual Button btnComapnySearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnComapnySearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnComapnySearch_Click;
			if (_btnComapnySearch != null)
			{
				_btnComapnySearch.Click -= value2;
			}
			_btnComapnySearch = value;
			if (_btnComapnySearch != null)
			{
				_btnComapnySearch.Click += value2;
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

	internal virtual ComboBox cmbCompanyCommision
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCompanyCommision;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbCompanyCommision_SelectedIndexChanged;
			if (_cmbCompanyCommision != null)
			{
				_cmbCompanyCommision.SelectedIndexChanged -= value2;
			}
			_cmbCompanyCommision = value;
			if (_cmbCompanyCommision != null)
			{
				_cmbCompanyCommision.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGuide = value;
		}
	}

	internal virtual ComboBox cmbGuideCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbGuideCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbGuideCommission_SelectedIndexChanged;
			if (_cmbGuideCommission != null)
			{
				_cmbGuideCommission.SelectedIndexChanged -= value2;
			}
			_cmbGuideCommission = value;
			if (_cmbGuideCommission != null)
			{
				_cmbGuideCommission.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Button btnSearchGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchGuide_Click;
			if (_btnSearchGuide != null)
			{
				_btnSearchGuide.Click -= value2;
			}
			_btnSearchGuide = value;
			if (_btnSearchGuide != null)
			{
				_btnSearchGuide.Click += value2;
			}
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual GroupBox grpLeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpLeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpLeader = value;
		}
	}

	internal virtual CheckBox chkFLTourLeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFLTourLeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkFLTourLeader_CheckedChanged;
			if (_chkFLTourLeader != null)
			{
				_chkFLTourLeader.CheckedChanged -= value2;
			}
			_chkFLTourLeader = value;
			if (_chkFLTourLeader != null)
			{
				_chkFLTourLeader.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbLeaderCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLeaderCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbLeaderCommission_SelectedIndexChanged;
			if (_cmbLeaderCommission != null)
			{
				_cmbLeaderCommission.SelectedIndexChanged -= value2;
			}
			_cmbLeaderCommission = value;
			if (_cmbLeaderCommission != null)
			{
				_cmbLeaderCommission.SelectedIndexChanged += value2;
			}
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

	internal virtual Button btnLeaderSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLeaderSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLeaderSearch_Click;
			if (_btnLeaderSearch != null)
			{
				_btnLeaderSearch.Click -= value2;
			}
			_btnLeaderSearch = value;
			if (_btnLeaderSearch != null)
			{
				_btnLeaderSearch.Click += value2;
			}
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual CheckBox chkFLGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFLGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkFLGuide_CheckedChanged;
			if (_chkFLGuide != null)
			{
				_chkFLGuide.CheckedChanged -= value2;
			}
			_chkFLGuide = value;
			if (_chkFLGuide != null)
			{
				_chkFLGuide.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDriver = value;
		}
	}

	internal virtual CheckBox chkFLDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFLDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkFLDriver_CheckedChanged;
			if (_chkFLDriver != null)
			{
				_chkFLDriver.CheckedChanged -= value2;
			}
			_chkFLDriver = value;
			if (_chkFLDriver != null)
			{
				_chkFLDriver.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbDriverCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDriverCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbDriverCommission_SelectedIndexChanged;
			if (_cmbDriverCommission != null)
			{
				_cmbDriverCommission.SelectedIndexChanged -= value2;
			}
			_cmbDriverCommission = value;
			if (_cmbDriverCommission != null)
			{
				_cmbDriverCommission.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Button btnSearDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearDriver_Click;
			if (_btnSearDriver != null)
			{
				_btnSearDriver.Click -= value2;
			}
			_btnSearDriver = value;
			if (_btnSearDriver != null)
			{
				_btnSearDriver.Click += value2;
			}
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual GroupBox grpTransport
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTransport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTransport = value;
		}
	}

	internal virtual ComboBox cmbTransportMode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTransportMode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbTransportMode_SelectedIndexChanged;
			if (_cmbTransportMode != null)
			{
				_cmbTransportMode.SelectedIndexChanged -= value2;
			}
			_cmbTransportMode = value;
			if (_cmbTransportMode != null)
			{
				_cmbTransportMode.SelectedIndexChanged += value2;
			}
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

	internal virtual TextBox txtCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCompany = value;
		}
	}

	internal virtual TextBox txtVehicleDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVehicleDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVehicleDriver = value;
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

	internal virtual Button btnRegisterTourTransport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourTransport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourTransport_Click;
			if (_btnRegisterTourTransport != null)
			{
				_btnRegisterTourTransport.Click -= value2;
			}
			_btnRegisterTourTransport = value;
			if (_btnRegisterTourTransport != null)
			{
				_btnRegisterTourTransport.Click += value2;
			}
		}
	}

	internal virtual Button btnSearchVehicle
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchVehicle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchVehicle_Click;
			if (_btnSearchVehicle != null)
			{
				_btnSearchVehicle.Click -= value2;
			}
			_btnSearchVehicle = value;
			if (_btnSearchVehicle != null)
			{
				_btnSearchVehicle.Click += value2;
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

	internal virtual ComboBox cmbVehicleCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbVehicleCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbVehicleCommission_SelectedIndexChanged;
			if (_cmbVehicleCommission != null)
			{
				_cmbVehicleCommission.SelectedIndexChanged -= value2;
			}
			_cmbVehicleCommission = value;
			if (_cmbVehicleCommission != null)
			{
				_cmbVehicleCommission.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual GroupBox grpCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCompany = value;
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

	internal virtual TextBox txtLeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLeader = value;
		}
	}

	internal virtual TextBox txtGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGuide = value;
		}
	}

	internal virtual TextBox txtDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDriver = value;
		}
	}

	internal virtual TextBox txtVehicle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVehicle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVehicle = value;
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

	internal virtual ComboBox cmbVisitorType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbVisitorType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbVisitorType = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual TextBox txtEthnic
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEthnic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtEthnic = value;
		}
	}

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual ComboBox cmbNationality
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNationality;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = cmbNationality_Validating;
			if (_cmbNationality != null)
			{
				_cmbNationality.Validating -= value2;
			}
			_cmbNationality = value;
			if (_cmbNationality != null)
			{
				_cmbNationality.Validating += value2;
			}
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual TextBox txtProvince
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProvince;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProvince = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual TextBox txtBarCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBarCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtBarCode_KeyDown;
			if (_txtBarCode != null)
			{
				_txtBarCode.KeyDown -= value2;
			}
			_txtBarCode = value;
			if (_txtBarCode != null)
			{
				_txtBarCode.KeyDown += value2;
			}
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual Button btnAddtoGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddtoGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddtoGrid_Click;
			if (_btnAddtoGrid != null)
			{
				_btnAddtoGrid.Click -= value2;
			}
			_btnAddtoGrid = value;
			if (_btnAddtoGrid != null)
			{
				_btnAddtoGrid.Click += value2;
			}
		}
	}

	internal virtual GridEX grdVisitor
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdVisitor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdVisitor_LinkClicked;
			if (_grdVisitor != null)
			{
				_grdVisitor.LinkClicked -= value2;
			}
			_grdVisitor = value;
			if (_grdVisitor != null)
			{
				_grdVisitor.LinkClicked += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourCompany_Click;
			if (_btnRegisterTourCompany != null)
			{
				_btnRegisterTourCompany.Click -= value2;
			}
			_btnRegisterTourCompany = value;
			if (_btnRegisterTourCompany != null)
			{
				_btnRegisterTourCompany.Click += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourDriver_Click;
			if (_btnRegisterTourDriver != null)
			{
				_btnRegisterTourDriver.Click -= value2;
			}
			_btnRegisterTourDriver = value;
			if (_btnRegisterTourDriver != null)
			{
				_btnRegisterTourDriver.Click += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourGuide_Click;
			if (_btnRegisterTourGuide != null)
			{
				_btnRegisterTourGuide.Click -= value2;
			}
			_btnRegisterTourGuide = value;
			if (_btnRegisterTourGuide != null)
			{
				_btnRegisterTourGuide.Click += value2;
			}
		}
	}

	internal virtual Button btnRegisterTourLeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegisterTourLeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegisterTourLeader_Click;
			if (_btnRegisterTourLeader != null)
			{
				_btnRegisterTourLeader.Click -= value2;
			}
			_btnRegisterTourLeader = value;
			if (_btnRegisterTourLeader != null)
			{
				_btnRegisterTourLeader.Click += value2;
			}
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			RowActionEventHandler value3 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
				_grdAllRecords.RowDoubleClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
				_grdAllRecords.RowDoubleClick += value3;
			}
		}
	}

	internal virtual uiCtrlGridBar grdBarAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdBarAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdBarAllRecords = value;
		}
	}

	internal virtual TextBox txtCompanyCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCompanyCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCompanyCommission = value;
		}
	}

	internal virtual TextBox txtLeaderCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLeaderCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLeaderCommission = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual TextBox txtDriverCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDriverCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDriverCommission = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual TextBox txtGuideCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGuideCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGuideCommission = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual TextBox txtTransportCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransportCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransportCommission = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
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

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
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

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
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

	internal virtual Button btnCommisions
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCommisions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCommisions_Click;
			if (_btnCommisions != null)
			{
				_btnCommisions.Click -= value2;
			}
			_btnCommisions = value;
			if (_btnCommisions != null)
			{
				_btnCommisions.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbAgeGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbAgeGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbAgeGroup = value;
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual Button btnCloseArrival
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCloseArrival;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCloseArrival_Click;
			if (_btnCloseArrival != null)
			{
				_btnCloseArrival.Click -= value2;
			}
			_btnCloseArrival = value;
			if (_btnCloseArrival != null)
			{
				_btnCloseArrival.Click += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar grdBarVisotor
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdBarVisotor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdBarVisotor = value;
		}
	}

	internal virtual TextBox txtNoOfPassengers
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfPassengers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtNoOfPassengers_KeyDown;
			if (_txtNoOfPassengers != null)
			{
				_txtNoOfPassengers.KeyDown -= value2;
			}
			_txtNoOfPassengers = value;
			if (_txtNoOfPassengers != null)
			{
				_txtNoOfPassengers.KeyDown += value2;
			}
		}
	}

	internal virtual Label lblNoOfPassengers
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNoOfPassengers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNoOfPassengers = value;
		}
	}

	internal virtual Button btnAddtoGridByNoOfPax
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddtoGridByNoOfPax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddtoGridByNoOfPax_Click;
			if (_btnAddtoGridByNoOfPax != null)
			{
				_btnAddtoGridByNoOfPax.Click -= value2;
			}
			_btnAddtoGridByNoOfPax = value;
			if (_btnAddtoGridByNoOfPax != null)
			{
				_btnAddtoGridByNoOfPax.Click += value2;
			}
		}
	}

	internal virtual Button btnRevertCompany
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRevertCompany;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRevertCompany_Click;
			if (_btnRevertCompany != null)
			{
				_btnRevertCompany.Click -= value2;
			}
			_btnRevertCompany = value;
			if (_btnRevertCompany != null)
			{
				_btnRevertCompany.Click += value2;
			}
		}
	}

	internal virtual Button btnRevertDriver
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRevertDriver;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRevertDriver_Click;
			if (_btnRevertDriver != null)
			{
				_btnRevertDriver.Click -= value2;
			}
			_btnRevertDriver = value;
			if (_btnRevertDriver != null)
			{
				_btnRevertDriver.Click += value2;
			}
		}
	}

	internal virtual Button btnRevertGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRevertGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRevertGuide_Click;
			if (_btnRevertGuide != null)
			{
				_btnRevertGuide.Click -= value2;
			}
			_btnRevertGuide = value;
			if (_btnRevertGuide != null)
			{
				_btnRevertGuide.Click += value2;
			}
		}
	}

	internal virtual Button btnRevertLeader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRevertLeader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRevertLeader_Click;
			if (_btnRevertLeader != null)
			{
				_btnRevertLeader.Click -= value2;
			}
			_btnRevertLeader = value;
			if (_btnRevertLeader != null)
			{
				_btnRevertLeader.Click += value2;
			}
		}
	}

	internal virtual Button btnRevertVehicle
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRevertVehicle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRevertVehicle_Click;
			if (_btnRevertVehicle != null)
			{
				_btnRevertVehicle.Click -= value2;
			}
			_btnRevertVehicle = value;
			if (_btnRevertVehicle != null)
			{
				_btnRevertVehicle.Click += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	public frmRegisterTour()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Activated += frmRegisterTour_Activated;
		base.Load += frmRegisterTour_Load;
		__ENCAddToList(this);
		OpenCommisionInDisableModel = false;
		rowCounter = 0;
		showConfirmationMsg = true;
		newlyaddedBarcodes = new Hashtable();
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
		this.components = new System.ComponentModel.Container();
		this.TabTour = new System.Windows.Forms.TabControl();
		this.NewTour = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdBarVisotor = new Candela.uiCtrlGridBar();
		this.grdVisitor = new Janus.Windows.GridEX.GridEX();
		this.cmbAgeGroup = new System.Windows.Forms.ComboBox();
		this.Label29 = new System.Windows.Forms.Label();
		this.txtCity = new System.Windows.Forms.TextBox();
		this.btnAddtoGridByNoOfPax = new System.Windows.Forms.Button();
		this.btnAddtoGrid = new System.Windows.Forms.Button();
		this.txtNoOfPassengers = new System.Windows.Forms.TextBox();
		this.txtBarCode = new System.Windows.Forms.TextBox();
		this.lblNoOfPassengers = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.txtProvince = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.txtEthnic = new System.Windows.Forms.TextBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.cmbNationality = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.cmbVisitorType = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.grpTransport = new System.Windows.Forms.GroupBox();
		this.btnRevertVehicle = new System.Windows.Forms.Button();
		this.Label25 = new System.Windows.Forms.Label();
		this.txtVehicle = new System.Windows.Forms.TextBox();
		this.txtTransportCommission = new System.Windows.Forms.TextBox();
		this.cmbVehicleCommission = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.btnSearchVehicle = new System.Windows.Forms.Button();
		this.Label9 = new System.Windows.Forms.Label();
		this.btnRegisterTourTransport = new System.Windows.Forms.Button();
		this.txtVehicleDriver = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.cmbTransportMode = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.grpCompany = new System.Windows.Forms.GroupBox();
		this.btnRevertCompany = new System.Windows.Forms.Button();
		this.Label26 = new System.Windows.Forms.Label();
		this.txtCompanyCommission = new System.Windows.Forms.TextBox();
		this.btnRegisterTourCompany = new System.Windows.Forms.Button();
		this.txtCompany = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnComapnySearch = new System.Windows.Forms.Button();
		this.cmbCompanyCommision = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.grpDriver = new System.Windows.Forms.GroupBox();
		this.btnRevertDriver = new System.Windows.Forms.Button();
		this.Label23 = new System.Windows.Forms.Label();
		this.btnRegisterTourDriver = new System.Windows.Forms.Button();
		this.txtDriverCommission = new System.Windows.Forms.TextBox();
		this.txtDriver = new System.Windows.Forms.TextBox();
		this.chkFLDriver = new System.Windows.Forms.CheckBox();
		this.cmbDriverCommission = new System.Windows.Forms.ComboBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.btnSearDriver = new System.Windows.Forms.Button();
		this.Label17 = new System.Windows.Forms.Label();
		this.grpGuide = new System.Windows.Forms.GroupBox();
		this.btnRevertGuide = new System.Windows.Forms.Button();
		this.Label24 = new System.Windows.Forms.Label();
		this.btnRegisterTourGuide = new System.Windows.Forms.Button();
		this.txtGuideCommission = new System.Windows.Forms.TextBox();
		this.txtGuide = new System.Windows.Forms.TextBox();
		this.chkFLGuide = new System.Windows.Forms.CheckBox();
		this.cmbGuideCommission = new System.Windows.Forms.ComboBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.btnSearchGuide = new System.Windows.Forms.Button();
		this.Label15 = new System.Windows.Forms.Label();
		this.grpLeader = new System.Windows.Forms.GroupBox();
		this.btnRevertLeader = new System.Windows.Forms.Button();
		this.Label22 = new System.Windows.Forms.Label();
		this.txtLeaderCommission = new System.Windows.Forms.TextBox();
		this.btnRegisterTourLeader = new System.Windows.Forms.Button();
		this.txtLeader = new System.Windows.Forms.TextBox();
		this.chkFLTourLeader = new System.Windows.Forms.CheckBox();
		this.cmbLeaderCommission = new System.Windows.Forms.ComboBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.btnLeaderSearch = new System.Windows.Forms.Button();
		this.Label13 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.txtTourcode = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.SearchTour = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnCommisions = new System.Windows.Forms.Button();
		this.btnCloseArrival = new System.Windows.Forms.Button();
		this.btnSearch = new System.Windows.Forms.Button();
		this.Label27 = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label28 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.grdBarAllRecords = new Candela.uiCtrlGridBar();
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
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.TabTour.SuspendLayout();
		this.NewTour.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdVisitor).BeginInit();
		this.grpTransport.SuspendLayout();
		this.grpCompany.SuspendLayout();
		this.grpDriver.SuspendLayout();
		this.grpGuide.SuspendLayout();
		this.grpLeader.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SearchTour.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabTour.Controls.Add(this.NewTour);
		this.TabTour.Controls.Add(this.SearchTour);
		System.Windows.Forms.TabControl tabTour = this.TabTour;
		System.Drawing.Point location = new System.Drawing.Point(3, 3);
		tabTour.Location = location;
		this.TabTour.Name = "TabTour";
		this.TabTour.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabTour2 = this.TabTour;
		System.Drawing.Size size = new System.Drawing.Size(1122, 543);
		tabTour2.Size = size;
		this.TabTour.TabIndex = 0;
		this.NewTour.Controls.Add(this.GroupBox2);
		this.NewTour.Controls.Add(this.grpTransport);
		this.NewTour.Controls.Add(this.grpCompany);
		this.NewTour.Controls.Add(this.grpDriver);
		this.NewTour.Controls.Add(this.grpGuide);
		this.NewTour.Controls.Add(this.grpLeader);
		this.NewTour.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage newTour = this.NewTour;
		location = new System.Drawing.Point(4, 22);
		newTour.Location = location;
		this.NewTour.Name = "NewTour";
		System.Windows.Forms.TabPage newTour2 = this.NewTour;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		newTour2.Padding = padding;
		System.Windows.Forms.TabPage newTour3 = this.NewTour;
		size = new System.Drawing.Size(1114, 517);
		newTour3.Size = size;
		this.NewTour.TabIndex = 0;
		this.NewTour.Text = "New Tour";
		this.NewTour.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdBarVisotor);
		this.GroupBox2.Controls.Add(this.cmbAgeGroup);
		this.GroupBox2.Controls.Add(this.Label29);
		this.GroupBox2.Controls.Add(this.txtCity);
		this.GroupBox2.Controls.Add(this.grdVisitor);
		this.GroupBox2.Controls.Add(this.btnAddtoGridByNoOfPax);
		this.GroupBox2.Controls.Add(this.btnAddtoGrid);
		this.GroupBox2.Controls.Add(this.txtNoOfPassengers);
		this.GroupBox2.Controls.Add(this.txtBarCode);
		this.GroupBox2.Controls.Add(this.lblNoOfPassengers);
		this.GroupBox2.Controls.Add(this.Label21);
		this.GroupBox2.Controls.Add(this.Label20);
		this.GroupBox2.Controls.Add(this.txtProvince);
		this.GroupBox2.Controls.Add(this.Label19);
		this.GroupBox2.Controls.Add(this.txtEthnic);
		this.GroupBox2.Controls.Add(this.Label18);
		this.GroupBox2.Controls.Add(this.cmbNationality);
		this.GroupBox2.Controls.Add(this.Label12);
		this.GroupBox2.Controls.Add(this.cmbVisitorType);
		this.GroupBox2.Controls.Add(this.Label11);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(7, 296);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1099, 215);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Visitor Info";
		this.grdBarVisotor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar obj = this.grdBarVisotor;
		location = new System.Drawing.Point(12, 61);
		obj.Location = location;
		this.grdBarVisotor.MyGrid = this.grdVisitor;
		this.grdBarVisotor.Name = "grdBarVisotor";
		Candela.uiCtrlGridBar obj2 = this.grdBarVisotor;
		size = new System.Drawing.Size(1080, 31);
		obj2.Size = size;
		this.grdBarVisotor.TabIndex = 32;
		this.grdBarVisotor.TabStop = false;
		this.grdVisitor.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdVisitor.AutoEdit = true;
		this.grdVisitor.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdVisitor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdVisitor.GroupByBoxVisible = false;
		this.grdVisitor.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdVisitor;
		location = new System.Drawing.Point(10, 93);
		gridEX.Location = location;
		this.grdVisitor.Name = "grdVisitor";
		this.grdVisitor.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdVisitor;
		size = new System.Drawing.Size(1083, 115);
		gridEX2.Size = size;
		this.grdVisitor.TabIndex = 29;
		this.grdVisitor.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.cmbAgeGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbAgeGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbAgeGroup;
		location = new System.Drawing.Point(746, 37);
		comboBox.Location = location;
		this.cmbAgeGroup.Name = "cmbAgeGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbAgeGroup;
		size = new System.Drawing.Size(88, 21);
		comboBox2.Size = size;
		this.cmbAgeGroup.TabIndex = 11;
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label = this.Label29;
		location = new System.Drawing.Point(743, 21);
		label.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label2 = this.Label29;
		size = new System.Drawing.Size(58, 13);
		label2.Size = size;
		this.Label29.TabIndex = 10;
		this.Label29.Text = "Age Group";
		System.Windows.Forms.TextBox textBox = this.txtCity;
		location = new System.Drawing.Point(364, 36);
		textBox.Location = location;
		this.txtCity.Name = "txtCity";
		System.Windows.Forms.TextBox textBox2 = this.txtCity;
		size = new System.Drawing.Size(127, 20);
		textBox2.Size = size;
		this.txtCity.TabIndex = 5;
		System.Windows.Forms.Button button = this.btnAddtoGridByNoOfPax;
		location = new System.Drawing.Point(1036, 12);
		button.Location = location;
		this.btnAddtoGridByNoOfPax.Name = "btnAddtoGridByNoOfPax";
		System.Windows.Forms.Button button2 = this.btnAddtoGridByNoOfPax;
		size = new System.Drawing.Size(45, 23);
		button2.Size = size;
		this.btnAddtoGridByNoOfPax.TabIndex = 14;
		this.btnAddtoGridByNoOfPax.Text = "+";
		this.btnAddtoGridByNoOfPax.UseVisualStyleBackColor = true;
		this.btnAddtoGridByNoOfPax.Visible = false;
		System.Windows.Forms.Button button3 = this.btnAddtoGrid;
		location = new System.Drawing.Point(1047, 37);
		button3.Location = location;
		this.btnAddtoGrid.Name = "btnAddtoGrid";
		System.Windows.Forms.Button button4 = this.btnAddtoGrid;
		size = new System.Drawing.Size(45, 23);
		button4.Size = size;
		this.btnAddtoGrid.TabIndex = 14;
		this.btnAddtoGrid.Text = "+";
		this.btnAddtoGrid.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtNoOfPassengers;
		location = new System.Drawing.Point(825, 18);
		textBox3.Location = location;
		this.txtNoOfPassengers.Name = "txtNoOfPassengers";
		System.Windows.Forms.TextBox textBox4 = this.txtNoOfPassengers;
		size = new System.Drawing.Size(205, 20);
		textBox4.Size = size;
		this.txtNoOfPassengers.TabIndex = 13;
		this.txtNoOfPassengers.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtNoOfPassengers.Visible = false;
		System.Windows.Forms.TextBox textBox5 = this.txtBarCode;
		location = new System.Drawing.Point(840, 39);
		textBox5.Location = location;
		this.txtBarCode.Name = "txtBarCode";
		System.Windows.Forms.TextBox textBox6 = this.txtBarCode;
		size = new System.Drawing.Size(205, 20);
		textBox6.Size = size;
		this.txtBarCode.TabIndex = 13;
		this.lblNoOfPassengers.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblNoOfPassengers;
		location = new System.Drawing.Point(822, 0);
		label3.Location = location;
		this.lblNoOfPassengers.Name = "lblNoOfPassengers";
		System.Windows.Forms.Label label4 = this.lblNoOfPassengers;
		size = new System.Drawing.Size(94, 13);
		label4.Size = size;
		this.lblNoOfPassengers.TabIndex = 12;
		this.lblNoOfPassengers.Text = "No. of Passengers";
		this.lblNoOfPassengers.Visible = false;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label21;
		location = new System.Drawing.Point(837, 21);
		label5.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label6 = this.Label21;
		size = new System.Drawing.Size(47, 13);
		label6.Size = size;
		this.Label21.TabIndex = 12;
		this.Label21.Text = "Barcode";
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label20;
		location = new System.Drawing.Point(363, 21);
		label7.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label8 = this.Label20;
		size = new System.Drawing.Size(24, 13);
		label8.Size = size;
		this.Label20.TabIndex = 4;
		this.Label20.Text = "City";
		System.Windows.Forms.TextBox textBox7 = this.txtProvince;
		location = new System.Drawing.Point(624, 37);
		textBox7.Location = location;
		this.txtProvince.Name = "txtProvince";
		System.Windows.Forms.TextBox textBox8 = this.txtProvince;
		size = new System.Drawing.Size(116, 20);
		textBox8.Size = size;
		this.txtProvince.TabIndex = 9;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label19;
		location = new System.Drawing.Point(621, 17);
		label9.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label10 = this.Label19;
		size = new System.Drawing.Size(49, 13);
		label10.Size = size;
		this.Label19.TabIndex = 8;
		this.Label19.Text = "Province";
		System.Windows.Forms.TextBox textBox9 = this.txtEthnic;
		location = new System.Drawing.Point(497, 37);
		textBox9.Location = location;
		this.txtEthnic.Name = "txtEthnic";
		System.Windows.Forms.TextBox textBox10 = this.txtEthnic;
		size = new System.Drawing.Size(123, 20);
		textBox10.Size = size;
		this.txtEthnic.TabIndex = 7;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label18;
		location = new System.Drawing.Point(494, 21);
		label11.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label12 = this.Label18;
		size = new System.Drawing.Size(37, 13);
		label12.Size = size;
		this.Label18.TabIndex = 6;
		this.Label18.Text = "Ethnic";
		this.cmbNationality.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbNationality.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cmbNationality.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbNationality;
		location = new System.Drawing.Point(139, 36);
		comboBox3.Location = location;
		this.cmbNationality.Name = "cmbNationality";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbNationality;
		size = new System.Drawing.Size(219, 21);
		comboBox4.Size = size;
		this.cmbNationality.TabIndex = 3;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label12;
		location = new System.Drawing.Point(136, 19);
		label13.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label14 = this.Label12;
		size = new System.Drawing.Size(38, 13);
		label14.Size = size;
		this.Label12.TabIndex = 2;
		this.Label12.Text = "Nation";
		this.cmbVisitorType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbVisitorType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbVisitorType;
		location = new System.Drawing.Point(12, 35);
		comboBox5.Location = location;
		this.cmbVisitorType.Name = "cmbVisitorType";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbVisitorType;
		size = new System.Drawing.Size(121, 21);
		comboBox6.Size = size;
		this.cmbVisitorType.TabIndex = 1;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label11;
		location = new System.Drawing.Point(13, 16);
		label15.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label16 = this.Label11;
		size = new System.Drawing.Size(31, 13);
		label16.Size = size;
		this.Label11.TabIndex = 0;
		this.Label11.Text = "Type";
		this.grpTransport.Controls.Add(this.btnRevertVehicle);
		this.grpTransport.Controls.Add(this.Label25);
		this.grpTransport.Controls.Add(this.txtVehicle);
		this.grpTransport.Controls.Add(this.txtTransportCommission);
		this.grpTransport.Controls.Add(this.cmbVehicleCommission);
		this.grpTransport.Controls.Add(this.Label10);
		this.grpTransport.Controls.Add(this.btnSearchVehicle);
		this.grpTransport.Controls.Add(this.Label9);
		this.grpTransport.Controls.Add(this.btnRegisterTourTransport);
		this.grpTransport.Controls.Add(this.txtVehicleDriver);
		this.grpTransport.Controls.Add(this.Label8);
		this.grpTransport.Controls.Add(this.cmbTransportMode);
		this.grpTransport.Controls.Add(this.Label7);
		System.Windows.Forms.GroupBox groupBox3 = this.grpTransport;
		location = new System.Drawing.Point(7, 241);
		groupBox3.Location = location;
		this.grpTransport.Name = "grpTransport";
		System.Windows.Forms.GroupBox groupBox4 = this.grpTransport;
		size = new System.Drawing.Size(1099, 49);
		groupBox4.Size = size;
		this.grpTransport.TabIndex = 5;
		this.grpTransport.TabStop = false;
		this.grpTransport.Text = "Transport";
		this.btnRevertVehicle.Image = Candela.My.Resources.Resources.Cancel;
		System.Windows.Forms.Button button5 = this.btnRevertVehicle;
		location = new System.Drawing.Point(534, 20);
		button5.Location = location;
		this.btnRevertVehicle.Name = "btnRevertVehicle";
		System.Windows.Forms.Button button6 = this.btnRevertVehicle;
		size = new System.Drawing.Size(32, 23);
		button6.Size = size;
		this.btnRevertVehicle.TabIndex = 12;
		this.ToolTip1.SetToolTip(this.btnRevertVehicle, "Un-select Transport");
		this.btnRevertVehicle.UseVisualStyleBackColor = true;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label25;
		location = new System.Drawing.Point(974, 23);
		label17.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label18 = this.Label25;
		size = new System.Drawing.Size(15, 13);
		label18.Size = size;
		this.Label25.TabIndex = 10;
		this.Label25.Text = "%";
		this.txtVehicle.Enabled = false;
		System.Windows.Forms.TextBox textBox11 = this.txtVehicle;
		location = new System.Drawing.Point(180, 20);
		textBox11.Location = location;
		this.txtVehicle.Name = "txtVehicle";
		System.Windows.Forms.TextBox textBox12 = this.txtVehicle;
		size = new System.Drawing.Size(103, 20);
		textBox12.Size = size;
		this.txtVehicle.TabIndex = 4;
		this.txtTransportCommission.Enabled = false;
		System.Windows.Forms.TextBox textBox13 = this.txtTransportCommission;
		location = new System.Drawing.Point(922, 19);
		textBox13.Location = location;
		this.txtTransportCommission.Name = "txtTransportCommission";
		System.Windows.Forms.TextBox textBox14 = this.txtTransportCommission;
		size = new System.Drawing.Size(50, 20);
		textBox14.Size = size;
		this.txtTransportCommission.TabIndex = 9;
		this.txtTransportCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.cmbVehicleCommission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbVehicleCommission.Enabled = false;
		this.cmbVehicleCommission.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.cmbVehicleCommission;
		location = new System.Drawing.Point(655, 18);
		comboBox7.Location = location;
		this.cmbVehicleCommission.Name = "cmbVehicleCommission";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbVehicleCommission;
		size = new System.Drawing.Size(261, 21);
		comboBox8.Size = size;
		this.cmbVehicleCommission.TabIndex = 8;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label10;
		location = new System.Drawing.Point(589, 21);
		label19.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label20 = this.Label10;
		size = new System.Drawing.Size(62, 13);
		label20.Size = size;
		this.Label10.TabIndex = 7;
		this.Label10.Text = "Commission";
		System.Windows.Forms.Button button7 = this.btnSearchVehicle;
		location = new System.Drawing.Point(473, 19);
		button7.Location = location;
		this.btnSearchVehicle.Name = "btnSearchVehicle";
		System.Windows.Forms.Button button8 = this.btnSearchVehicle;
		size = new System.Drawing.Size(25, 23);
		button8.Size = size;
		this.btnSearchVehicle.TabIndex = 11;
		this.btnSearchVehicle.Text = "...";
		this.ToolTip1.SetToolTip(this.btnSearchVehicle, "Select Transport");
		this.btnSearchVehicle.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label9;
		location = new System.Drawing.Point(132, 21);
		label21.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label22 = this.Label9;
		size = new System.Drawing.Size(42, 13);
		label22.Size = size;
		this.Label9.TabIndex = 3;
		this.Label9.Text = "Vehicle";
		System.Windows.Forms.Button button9 = this.btnRegisterTourTransport;
		location = new System.Drawing.Point(504, 20);
		button9.Location = location;
		this.btnRegisterTourTransport.Name = "btnRegisterTourTransport";
		System.Windows.Forms.Button button10 = this.btnRegisterTourTransport;
		size = new System.Drawing.Size(25, 23);
		button10.Size = size;
		this.btnRegisterTourTransport.TabIndex = 0;
		this.btnRegisterTourTransport.Text = "+";
		this.ToolTip1.SetToolTip(this.btnRegisterTourTransport, "Define new Transport");
		this.btnRegisterTourTransport.UseVisualStyleBackColor = true;
		this.txtVehicleDriver.Enabled = false;
		System.Windows.Forms.TextBox textBox15 = this.txtVehicleDriver;
		location = new System.Drawing.Point(330, 20);
		textBox15.Location = location;
		this.txtVehicleDriver.Name = "txtVehicleDriver";
		System.Windows.Forms.TextBox textBox16 = this.txtVehicleDriver;
		size = new System.Drawing.Size(137, 20);
		textBox16.Size = size;
		this.txtVehicleDriver.TabIndex = 6;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label8;
		location = new System.Drawing.Point(289, 21);
		label23.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label24 = this.Label8;
		size = new System.Drawing.Size(35, 13);
		label24.Size = size;
		this.Label8.TabIndex = 5;
		this.Label8.Text = "Driver";
		this.cmbTransportMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbTransportMode.Enabled = false;
		this.cmbTransportMode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.cmbTransportMode;
		location = new System.Drawing.Point(52, 18);
		comboBox9.Location = location;
		this.cmbTransportMode.Name = "cmbTransportMode";
		System.Windows.Forms.ComboBox comboBox10 = this.cmbTransportMode;
		size = new System.Drawing.Size(69, 21);
		comboBox10.Size = size;
		this.cmbTransportMode.TabIndex = 2;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label7;
		location = new System.Drawing.Point(9, 21);
		label25.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label26 = this.Label7;
		size = new System.Drawing.Size(34, 13);
		label26.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Mode";
		this.grpCompany.Controls.Add(this.btnRevertCompany);
		this.grpCompany.Controls.Add(this.Label26);
		this.grpCompany.Controls.Add(this.txtCompanyCommission);
		this.grpCompany.Controls.Add(this.btnRegisterTourCompany);
		this.grpCompany.Controls.Add(this.txtCompany);
		this.grpCompany.Controls.Add(this.Label6);
		this.grpCompany.Controls.Add(this.btnComapnySearch);
		this.grpCompany.Controls.Add(this.cmbCompanyCommision);
		this.grpCompany.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox5 = this.grpCompany;
		location = new System.Drawing.Point(7, 51);
		groupBox5.Location = location;
		this.grpCompany.Name = "grpCompany";
		System.Windows.Forms.GroupBox groupBox6 = this.grpCompany;
		size = new System.Drawing.Size(1099, 49);
		groupBox6.Size = size;
		this.grpCompany.TabIndex = 1;
		this.grpCompany.TabStop = false;
		this.grpCompany.Text = "Company Info";
		this.btnRevertCompany.Image = Candela.My.Resources.Resources.Cancel;
		System.Windows.Forms.Button button11 = this.btnRevertCompany;
		location = new System.Drawing.Point(535, 18);
		button11.Location = location;
		this.btnRevertCompany.Name = "btnRevertCompany";
		System.Windows.Forms.Button button12 = this.btnRevertCompany;
		size = new System.Drawing.Size(32, 23);
		button12.Size = size;
		this.btnRevertCompany.TabIndex = 8;
		this.ToolTip1.SetToolTip(this.btnRevertCompany, "Un-select Company/Hotel");
		this.btnRevertCompany.UseVisualStyleBackColor = true;
		this.Label26.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label26;
		location = new System.Drawing.Point(974, 22);
		label27.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label28 = this.Label26;
		size = new System.Drawing.Size(15, 13);
		label28.Size = size;
		this.Label26.TabIndex = 7;
		this.Label26.Text = "%";
		this.txtCompanyCommission.Enabled = false;
		System.Windows.Forms.TextBox textBox17 = this.txtCompanyCommission;
		location = new System.Drawing.Point(922, 19);
		textBox17.Location = location;
		this.txtCompanyCommission.Name = "txtCompanyCommission";
		System.Windows.Forms.TextBox textBox18 = this.txtCompanyCommission;
		size = new System.Drawing.Size(50, 20);
		textBox18.Size = size;
		this.txtCompanyCommission.TabIndex = 6;
		this.txtCompanyCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button13 = this.btnRegisterTourCompany;
		location = new System.Drawing.Point(504, 18);
		button13.Location = location;
		this.btnRegisterTourCompany.Name = "btnRegisterTourCompany";
		System.Windows.Forms.Button button14 = this.btnRegisterTourCompany;
		size = new System.Drawing.Size(25, 23);
		button14.Size = size;
		this.btnRegisterTourCompany.TabIndex = 3;
		this.btnRegisterTourCompany.Text = "+";
		this.ToolTip1.SetToolTip(this.btnRegisterTourCompany, "Define new Company/Hotel");
		this.btnRegisterTourCompany.UseVisualStyleBackColor = true;
		this.txtCompany.Enabled = false;
		System.Windows.Forms.TextBox textBox19 = this.txtCompany;
		location = new System.Drawing.Point(102, 19);
		textBox19.Location = location;
		this.txtCompany.Name = "txtCompany";
		System.Windows.Forms.TextBox textBox20 = this.txtCompany;
		size = new System.Drawing.Size(365, 20);
		textBox20.Size = size;
		this.txtCompany.TabIndex = 1;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label6;
		location = new System.Drawing.Point(9, 22);
		label29.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label30 = this.Label6;
		size = new System.Drawing.Size(87, 13);
		label30.Size = size;
		this.Label6.TabIndex = 0;
		this.Label6.Text = "Company / Hotel";
		System.Windows.Forms.Button button15 = this.btnComapnySearch;
		location = new System.Drawing.Point(473, 18);
		button15.Location = location;
		this.btnComapnySearch.Name = "btnComapnySearch";
		System.Windows.Forms.Button button16 = this.btnComapnySearch;
		size = new System.Drawing.Size(25, 23);
		button16.Size = size;
		this.btnComapnySearch.TabIndex = 2;
		this.btnComapnySearch.Text = "...";
		this.ToolTip1.SetToolTip(this.btnComapnySearch, "Select Company/Hotel");
		this.btnComapnySearch.UseVisualStyleBackColor = true;
		this.cmbCompanyCommision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCompanyCommision.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox11 = this.cmbCompanyCommision;
		location = new System.Drawing.Point(655, 18);
		comboBox11.Location = location;
		this.cmbCompanyCommision.Name = "cmbCompanyCommision";
		System.Windows.Forms.ComboBox comboBox12 = this.cmbCompanyCommision;
		size = new System.Drawing.Size(261, 21);
		comboBox12.Size = size;
		this.cmbCompanyCommision.TabIndex = 5;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label4;
		location = new System.Drawing.Point(589, 23);
		label31.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label32 = this.Label4;
		size = new System.Drawing.Size(62, 13);
		label32.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Commission";
		this.grpDriver.Controls.Add(this.btnRevertDriver);
		this.grpDriver.Controls.Add(this.Label23);
		this.grpDriver.Controls.Add(this.btnRegisterTourDriver);
		this.grpDriver.Controls.Add(this.txtDriverCommission);
		this.grpDriver.Controls.Add(this.txtDriver);
		this.grpDriver.Controls.Add(this.chkFLDriver);
		this.grpDriver.Controls.Add(this.cmbDriverCommission);
		this.grpDriver.Controls.Add(this.Label16);
		this.grpDriver.Controls.Add(this.btnSearDriver);
		this.grpDriver.Controls.Add(this.Label17);
		System.Windows.Forms.GroupBox groupBox7 = this.grpDriver;
		location = new System.Drawing.Point(7, 197);
		groupBox7.Location = location;
		this.grpDriver.Name = "grpDriver";
		System.Windows.Forms.GroupBox groupBox8 = this.grpDriver;
		size = new System.Drawing.Size(1099, 44);
		groupBox8.Size = size;
		this.grpDriver.TabIndex = 4;
		this.grpDriver.TabStop = false;
		this.grpDriver.Text = "Bus Driver";
		this.btnRevertDriver.Image = Candela.My.Resources.Resources.Cancel;
		System.Windows.Forms.Button button17 = this.btnRevertDriver;
		location = new System.Drawing.Point(533, 11);
		button17.Location = location;
		this.btnRevertDriver.Name = "btnRevertDriver";
		System.Windows.Forms.Button button18 = this.btnRevertDriver;
		size = new System.Drawing.Size(32, 23);
		button18.Size = size;
		this.btnRevertDriver.TabIndex = 10;
		this.ToolTip1.SetToolTip(this.btnRevertDriver, "Un-select Driver");
		this.btnRevertDriver.UseVisualStyleBackColor = true;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label23;
		location = new System.Drawing.Point(974, 18);
		label33.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label34 = this.Label23;
		size = new System.Drawing.Size(15, 13);
		label34.Size = size;
		this.Label23.TabIndex = 7;
		this.Label23.Text = "%";
		System.Windows.Forms.Button button19 = this.btnRegisterTourDriver;
		location = new System.Drawing.Point(504, 12);
		button19.Location = location;
		this.btnRegisterTourDriver.Name = "btnRegisterTourDriver";
		System.Windows.Forms.Button button20 = this.btnRegisterTourDriver;
		size = new System.Drawing.Size(25, 23);
		button20.Size = size;
		this.btnRegisterTourDriver.TabIndex = 3;
		this.btnRegisterTourDriver.Text = "+";
		this.ToolTip1.SetToolTip(this.btnRegisterTourDriver, "Define new Driver");
		this.btnRegisterTourDriver.UseVisualStyleBackColor = true;
		this.txtDriverCommission.Enabled = false;
		System.Windows.Forms.TextBox textBox21 = this.txtDriverCommission;
		location = new System.Drawing.Point(922, 14);
		textBox21.Location = location;
		this.txtDriverCommission.Name = "txtDriverCommission";
		System.Windows.Forms.TextBox textBox22 = this.txtDriverCommission;
		size = new System.Drawing.Size(50, 20);
		textBox22.Size = size;
		this.txtDriverCommission.TabIndex = 6;
		this.txtDriverCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtDriver.Enabled = false;
		System.Windows.Forms.TextBox textBox23 = this.txtDriver;
		location = new System.Drawing.Point(102, 14);
		textBox23.Location = location;
		this.txtDriver.Name = "txtDriver";
		System.Windows.Forms.TextBox textBox24 = this.txtDriver;
		size = new System.Drawing.Size(365, 20);
		textBox24.Size = size;
		this.txtDriver.TabIndex = 1;
		this.chkFLDriver.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkFLDriver;
		location = new System.Drawing.Point(1020, 16);
		checkBox.Location = location;
		this.chkFLDriver.Name = "chkFLDriver";
		System.Windows.Forms.CheckBox checkBox2 = this.chkFLDriver;
		size = new System.Drawing.Size(73, 17);
		checkBox2.Size = size;
		this.chkFLDriver.TabIndex = 8;
		this.chkFLDriver.Text = "Freelance";
		this.chkFLDriver.UseVisualStyleBackColor = true;
		this.cmbDriverCommission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDriverCommission.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox13 = this.cmbDriverCommission;
		location = new System.Drawing.Point(655, 14);
		comboBox13.Location = location;
		this.cmbDriverCommission.Name = "cmbDriverCommission";
		System.Windows.Forms.ComboBox comboBox14 = this.cmbDriverCommission;
		size = new System.Drawing.Size(261, 21);
		comboBox14.Size = size;
		this.cmbDriverCommission.TabIndex = 5;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label16;
		location = new System.Drawing.Point(589, 17);
		label35.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label36 = this.Label16;
		size = new System.Drawing.Size(62, 13);
		label36.Size = size;
		this.Label16.TabIndex = 4;
		this.Label16.Text = "Commission";
		System.Windows.Forms.Button button21 = this.btnSearDriver;
		location = new System.Drawing.Point(473, 12);
		button21.Location = location;
		this.btnSearDriver.Name = "btnSearDriver";
		System.Windows.Forms.Button button22 = this.btnSearDriver;
		size = new System.Drawing.Size(25, 23);
		button22.Size = size;
		this.btnSearDriver.TabIndex = 2;
		this.btnSearDriver.Text = "...";
		this.ToolTip1.SetToolTip(this.btnSearDriver, "Select Driver");
		this.btnSearDriver.UseVisualStyleBackColor = true;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label17;
		location = new System.Drawing.Point(8, 17);
		label37.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label38 = this.Label17;
		size = new System.Drawing.Size(35, 13);
		label38.Size = size;
		this.Label17.TabIndex = 0;
		this.Label17.Text = "Driver";
		this.grpGuide.Controls.Add(this.btnRevertGuide);
		this.grpGuide.Controls.Add(this.Label24);
		this.grpGuide.Controls.Add(this.btnRegisterTourGuide);
		this.grpGuide.Controls.Add(this.txtGuideCommission);
		this.grpGuide.Controls.Add(this.txtGuide);
		this.grpGuide.Controls.Add(this.chkFLGuide);
		this.grpGuide.Controls.Add(this.cmbGuideCommission);
		this.grpGuide.Controls.Add(this.Label14);
		this.grpGuide.Controls.Add(this.btnSearchGuide);
		this.grpGuide.Controls.Add(this.Label15);
		System.Windows.Forms.GroupBox groupBox9 = this.grpGuide;
		location = new System.Drawing.Point(7, 151);
		groupBox9.Location = location;
		this.grpGuide.Name = "grpGuide";
		System.Windows.Forms.GroupBox groupBox10 = this.grpGuide;
		size = new System.Drawing.Size(1099, 46);
		groupBox10.Size = size;
		this.grpGuide.TabIndex = 3;
		this.grpGuide.TabStop = false;
		this.grpGuide.Text = "Tour Guide";
		this.btnRevertGuide.Image = Candela.My.Resources.Resources.Cancel;
		System.Windows.Forms.Button button23 = this.btnRevertGuide;
		location = new System.Drawing.Point(533, 12);
		button23.Location = location;
		this.btnRevertGuide.Name = "btnRevertGuide";
		System.Windows.Forms.Button button24 = this.btnRevertGuide;
		size = new System.Drawing.Size(32, 23);
		button24.Size = size;
		this.btnRevertGuide.TabIndex = 10;
		this.ToolTip1.SetToolTip(this.btnRevertGuide, "Un-select Guide");
		this.btnRevertGuide.UseVisualStyleBackColor = true;
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label24;
		location = new System.Drawing.Point(974, 18);
		label39.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label40 = this.Label24;
		size = new System.Drawing.Size(15, 13);
		label40.Size = size;
		this.Label24.TabIndex = 7;
		this.Label24.Text = "%";
		System.Windows.Forms.Button button25 = this.btnRegisterTourGuide;
		location = new System.Drawing.Point(504, 11);
		button25.Location = location;
		this.btnRegisterTourGuide.Name = "btnRegisterTourGuide";
		System.Windows.Forms.Button button26 = this.btnRegisterTourGuide;
		size = new System.Drawing.Size(25, 23);
		button26.Size = size;
		this.btnRegisterTourGuide.TabIndex = 3;
		this.btnRegisterTourGuide.Text = "+";
		this.ToolTip1.SetToolTip(this.btnRegisterTourGuide, "Define new Guide");
		this.btnRegisterTourGuide.UseVisualStyleBackColor = true;
		this.txtGuideCommission.Enabled = false;
		System.Windows.Forms.TextBox textBox25 = this.txtGuideCommission;
		location = new System.Drawing.Point(922, 14);
		textBox25.Location = location;
		this.txtGuideCommission.Name = "txtGuideCommission";
		System.Windows.Forms.TextBox textBox26 = this.txtGuideCommission;
		size = new System.Drawing.Size(50, 20);
		textBox26.Size = size;
		this.txtGuideCommission.TabIndex = 6;
		this.txtGuideCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtGuide.Enabled = false;
		System.Windows.Forms.TextBox textBox27 = this.txtGuide;
		location = new System.Drawing.Point(102, 14);
		textBox27.Location = location;
		this.txtGuide.Name = "txtGuide";
		System.Windows.Forms.TextBox textBox28 = this.txtGuide;
		size = new System.Drawing.Size(365, 20);
		textBox28.Size = size;
		this.txtGuide.TabIndex = 1;
		this.chkFLGuide.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkFLGuide;
		location = new System.Drawing.Point(1020, 17);
		checkBox3.Location = location;
		this.chkFLGuide.Name = "chkFLGuide";
		System.Windows.Forms.CheckBox checkBox4 = this.chkFLGuide;
		size = new System.Drawing.Size(73, 17);
		checkBox4.Size = size;
		this.chkFLGuide.TabIndex = 8;
		this.chkFLGuide.Text = "Freelance";
		this.chkFLGuide.UseVisualStyleBackColor = true;
		this.cmbGuideCommission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGuideCommission.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox15 = this.cmbGuideCommission;
		location = new System.Drawing.Point(655, 14);
		comboBox15.Location = location;
		this.cmbGuideCommission.Name = "cmbGuideCommission";
		System.Windows.Forms.ComboBox comboBox16 = this.cmbGuideCommission;
		size = new System.Drawing.Size(261, 21);
		comboBox16.Size = size;
		this.cmbGuideCommission.TabIndex = 5;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label14;
		location = new System.Drawing.Point(589, 17);
		label41.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label42 = this.Label14;
		size = new System.Drawing.Size(62, 13);
		label42.Size = size;
		this.Label14.TabIndex = 4;
		this.Label14.Text = "Commission";
		System.Windows.Forms.Button button27 = this.btnSearchGuide;
		location = new System.Drawing.Point(473, 12);
		button27.Location = location;
		this.btnSearchGuide.Name = "btnSearchGuide";
		System.Windows.Forms.Button button28 = this.btnSearchGuide;
		size = new System.Drawing.Size(25, 23);
		button28.Size = size;
		this.btnSearchGuide.TabIndex = 2;
		this.btnSearchGuide.Text = "...";
		this.ToolTip1.SetToolTip(this.btnSearchGuide, "Select Guide");
		this.btnSearchGuide.UseVisualStyleBackColor = true;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label15;
		location = new System.Drawing.Point(8, 17);
		label43.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label44 = this.Label15;
		size = new System.Drawing.Size(35, 13);
		label44.Size = size;
		this.Label15.TabIndex = 0;
		this.Label15.Text = "Guide";
		this.grpLeader.Controls.Add(this.btnRevertLeader);
		this.grpLeader.Controls.Add(this.Label22);
		this.grpLeader.Controls.Add(this.txtLeaderCommission);
		this.grpLeader.Controls.Add(this.btnRegisterTourLeader);
		this.grpLeader.Controls.Add(this.txtLeader);
		this.grpLeader.Controls.Add(this.chkFLTourLeader);
		this.grpLeader.Controls.Add(this.cmbLeaderCommission);
		this.grpLeader.Controls.Add(this.Label5);
		this.grpLeader.Controls.Add(this.btnLeaderSearch);
		this.grpLeader.Controls.Add(this.Label13);
		System.Windows.Forms.GroupBox groupBox11 = this.grpLeader;
		location = new System.Drawing.Point(7, 102);
		groupBox11.Location = location;
		this.grpLeader.Name = "grpLeader";
		System.Windows.Forms.GroupBox groupBox12 = this.grpLeader;
		size = new System.Drawing.Size(1099, 47);
		groupBox12.Size = size;
		this.grpLeader.TabIndex = 2;
		this.grpLeader.TabStop = false;
		this.grpLeader.Text = "Tour Leader";
		this.btnRevertLeader.Image = Candela.My.Resources.Resources.Cancel;
		System.Windows.Forms.Button button29 = this.btnRevertLeader;
		location = new System.Drawing.Point(535, 16);
		button29.Location = location;
		this.btnRevertLeader.Name = "btnRevertLeader";
		System.Windows.Forms.Button button30 = this.btnRevertLeader;
		size = new System.Drawing.Size(32, 23);
		button30.Size = size;
		this.btnRevertLeader.TabIndex = 9;
		this.ToolTip1.SetToolTip(this.btnRevertLeader, "Un-select Leader");
		this.btnRevertLeader.UseVisualStyleBackColor = true;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label22;
		location = new System.Drawing.Point(974, 21);
		label45.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label46 = this.Label22;
		size = new System.Drawing.Size(15, 13);
		label46.Size = size;
		this.Label22.TabIndex = 7;
		this.Label22.Text = "%";
		this.txtLeaderCommission.Enabled = false;
		System.Windows.Forms.TextBox textBox29 = this.txtLeaderCommission;
		location = new System.Drawing.Point(922, 17);
		textBox29.Location = location;
		this.txtLeaderCommission.Name = "txtLeaderCommission";
		System.Windows.Forms.TextBox textBox30 = this.txtLeaderCommission;
		size = new System.Drawing.Size(50, 20);
		textBox30.Size = size;
		this.txtLeaderCommission.TabIndex = 6;
		this.txtLeaderCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button31 = this.btnRegisterTourLeader;
		location = new System.Drawing.Point(504, 16);
		button31.Location = location;
		this.btnRegisterTourLeader.Name = "btnRegisterTourLeader";
		System.Windows.Forms.Button button32 = this.btnRegisterTourLeader;
		size = new System.Drawing.Size(25, 23);
		button32.Size = size;
		this.btnRegisterTourLeader.TabIndex = 3;
		this.btnRegisterTourLeader.Text = "+";
		this.ToolTip1.SetToolTip(this.btnRegisterTourLeader, "Define new Leader");
		this.btnRegisterTourLeader.UseVisualStyleBackColor = true;
		this.txtLeader.Enabled = false;
		System.Windows.Forms.TextBox textBox31 = this.txtLeader;
		location = new System.Drawing.Point(102, 17);
		textBox31.Location = location;
		this.txtLeader.Name = "txtLeader";
		System.Windows.Forms.TextBox textBox32 = this.txtLeader;
		size = new System.Drawing.Size(365, 20);
		textBox32.Size = size;
		this.txtLeader.TabIndex = 1;
		this.chkFLTourLeader.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkFLTourLeader;
		location = new System.Drawing.Point(1020, 18);
		checkBox5.Location = location;
		this.chkFLTourLeader.Name = "chkFLTourLeader";
		System.Windows.Forms.CheckBox checkBox6 = this.chkFLTourLeader;
		size = new System.Drawing.Size(73, 17);
		checkBox6.Size = size;
		this.chkFLTourLeader.TabIndex = 8;
		this.chkFLTourLeader.Text = "Freelance";
		this.chkFLTourLeader.UseVisualStyleBackColor = true;
		this.cmbLeaderCommission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbLeaderCommission.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox17 = this.cmbLeaderCommission;
		location = new System.Drawing.Point(655, 16);
		comboBox17.Location = location;
		this.cmbLeaderCommission.Name = "cmbLeaderCommission";
		System.Windows.Forms.ComboBox comboBox18 = this.cmbLeaderCommission;
		size = new System.Drawing.Size(261, 21);
		comboBox18.Size = size;
		this.cmbLeaderCommission.TabIndex = 5;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label5;
		location = new System.Drawing.Point(589, 22);
		label47.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label48 = this.Label5;
		size = new System.Drawing.Size(62, 13);
		label48.Size = size;
		this.Label5.TabIndex = 4;
		this.Label5.Text = "Commission";
		System.Windows.Forms.Button button33 = this.btnLeaderSearch;
		location = new System.Drawing.Point(473, 16);
		button33.Location = location;
		this.btnLeaderSearch.Name = "btnLeaderSearch";
		System.Windows.Forms.Button button34 = this.btnLeaderSearch;
		size = new System.Drawing.Size(25, 23);
		button34.Size = size;
		this.btnLeaderSearch.TabIndex = 2;
		this.btnLeaderSearch.Text = "...";
		this.ToolTip1.SetToolTip(this.btnLeaderSearch, "Select Leader");
		this.btnLeaderSearch.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label13;
		location = new System.Drawing.Point(9, 20);
		label49.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label50 = this.Label13;
		size = new System.Drawing.Size(40, 13);
		label50.Size = size;
		this.Label13.TabIndex = 0;
		this.Label13.Text = "Leader";
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.dtpEndDate);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.dtpStartDate);
		this.GroupBox1.Controls.Add(this.txtTourcode);
		this.GroupBox1.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(6, 6);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(1100, 43);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Tour Info";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label3;
		location = new System.Drawing.Point(790, 14);
		label51.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label52 = this.Label3;
		size = new System.Drawing.Size(52, 13);
		label52.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "End Date";
		this.dtpEndDate.Checked = false;
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpEndDate;
		location = new System.Drawing.Point(851, 11);
		dateTimePicker.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpEndDate;
		size = new System.Drawing.Size(180, 20);
		dateTimePicker2.Size = size;
		this.dtpEndDate.TabIndex = 5;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label2;
		location = new System.Drawing.Point(532, 17);
		label53.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label54 = this.Label2;
		size = new System.Drawing.Size(55, 13);
		label54.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Start Date";
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpStartDate;
		location = new System.Drawing.Point(593, 12);
		dateTimePicker3.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpStartDate;
		size = new System.Drawing.Size(180, 20);
		dateTimePicker4.Size = size;
		this.dtpStartDate.TabIndex = 3;
		System.Windows.Forms.TextBox textBox33 = this.txtTourcode;
		location = new System.Drawing.Point(103, 13);
		textBox33.Location = location;
		this.txtTourcode.Name = "txtTourcode";
		System.Windows.Forms.TextBox textBox34 = this.txtTourcode;
		size = new System.Drawing.Size(365, 20);
		textBox34.Size = size;
		this.txtTourcode.TabIndex = 1;
		this.txtTourcode.Tag = "IsRequired";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label1;
		location = new System.Drawing.Point(8, 16);
		label55.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label56 = this.Label1;
		size = new System.Drawing.Size(57, 13);
		label56.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Tour Code";
		this.SearchTour.Controls.Add(this.GroupBox3);
		this.SearchTour.Controls.Add(this.grdAllRecords);
		this.SearchTour.Controls.Add(this.grdBarAllRecords);
		System.Windows.Forms.TabPage searchTour = this.SearchTour;
		location = new System.Drawing.Point(4, 22);
		searchTour.Location = location;
		this.SearchTour.Name = "SearchTour";
		System.Windows.Forms.TabPage searchTour2 = this.SearchTour;
		padding = new System.Windows.Forms.Padding(3);
		searchTour2.Padding = padding;
		System.Windows.Forms.TabPage searchTour3 = this.SearchTour;
		size = new System.Drawing.Size(1114, 517);
		searchTour3.Size = size;
		this.SearchTour.TabIndex = 1;
		this.SearchTour.Text = "Tours";
		this.SearchTour.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.btnCommisions);
		this.GroupBox3.Controls.Add(this.btnCloseArrival);
		this.GroupBox3.Controls.Add(this.btnSearch);
		this.GroupBox3.Controls.Add(this.Label27);
		this.GroupBox3.Controls.Add(this.dtpToDate);
		this.GroupBox3.Controls.Add(this.Label28);
		this.GroupBox3.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		location = new System.Drawing.Point(6, 6);
		groupBox15.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		size = new System.Drawing.Size(1100, 61);
		groupBox16.Size = size;
		this.GroupBox3.TabIndex = 32;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Search Criteria";
		System.Windows.Forms.Button button35 = this.btnCommisions;
		location = new System.Drawing.Point(579, 19);
		button35.Location = location;
		this.btnCommisions.Name = "btnCommisions";
		System.Windows.Forms.Button button36 = this.btnCommisions;
		size = new System.Drawing.Size(121, 23);
		button36.Size = size;
		this.btnCommisions.TabIndex = 11;
		this.btnCommisions.Text = "Claim Commissions";
		this.btnCommisions.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button37 = this.btnCloseArrival;
		location = new System.Drawing.Point(955, 19);
		button37.Location = location;
		this.btnCloseArrival.Name = "btnCloseArrival";
		System.Windows.Forms.Button button38 = this.btnCloseArrival;
		size = new System.Drawing.Size(139, 23);
		button38.Size = size;
		this.btnCloseArrival.TabIndex = 11;
		this.btnCloseArrival.Text = "Open / Close Arrival";
		this.btnCloseArrival.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button39 = this.btnSearch;
		location = new System.Drawing.Point(513, 19);
		button39.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button40 = this.btnSearch;
		size = new System.Drawing.Size(60, 23);
		button40.Size = size;
		this.btnSearch.TabIndex = 10;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label27;
		location = new System.Drawing.Point(266, 24);
		label57.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label58 = this.Label27;
		size = new System.Drawing.Size(52, 13);
		label58.Size = size;
		this.Label27.TabIndex = 9;
		this.Label27.Text = "End Date";
		this.dtpToDate.Checked = false;
		this.dtpToDate.CustomFormat = "dd/MM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpToDate;
		location = new System.Drawing.Point(327, 21);
		dateTimePicker5.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpToDate;
		size = new System.Drawing.Size(180, 20);
		dateTimePicker6.Size = size;
		this.dtpToDate.TabIndex = 8;
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label59 = this.Label28;
		location = new System.Drawing.Point(8, 27);
		label59.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label60 = this.Label28;
		size = new System.Drawing.Size(55, 13);
		label60.Size = size;
		this.Label28.TabIndex = 7;
		this.Label28.Text = "Start Date";
		this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFromDate;
		location = new System.Drawing.Point(69, 22);
		dateTimePicker7.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFromDate;
		size = new System.Drawing.Size(180, 20);
		dateTimePicker8.Size = size;
		this.dtpFromDate.TabIndex = 6;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 110);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(1100, 401);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 30;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdBarAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar obj3 = this.grdBarAllRecords;
		location = new System.Drawing.Point(6, 73);
		obj3.Location = location;
		this.grdBarAllRecords.MyGrid = this.grdAllRecords;
		this.grdBarAllRecords.Name = "grdBarAllRecords";
		Candela.uiCtrlGridBar obj4 = this.grdBarAllRecords;
		size = new System.Drawing.Size(1108, 31);
		obj4.Size = size;
		this.grdBarAllRecords.TabIndex = 31;
		this.grdBarAllRecords.TabStop = false;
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
		location = new System.Drawing.Point(0, 545);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1126, 52);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button41 = this.btnExit;
		location = new System.Drawing.Point(1071, 3);
		button41.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button42 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button42.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button43 = this.btnFirst;
		location = new System.Drawing.Point(12, 3);
		button43.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button44 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button44.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button45 = this.btnCancel;
		location = new System.Drawing.Point(565, 3);
		button45.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button46 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button46.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button47 = this.btnPrevious;
		location = new System.Drawing.Point(66, 3);
		button47.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button48 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button48.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button49 = this.btnDelete;
		location = new System.Drawing.Point(511, 3);
		button49.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button50 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button50.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button51 = this.btnNext;
		location = new System.Drawing.Point(120, 3);
		button51.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button52 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button52.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button53 = this.btnUpdate;
		location = new System.Drawing.Point(457, 3);
		button53.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button54 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button54.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button55 = this.btnLast;
		location = new System.Drawing.Point(174, 3);
		button55.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button56 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button56.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button57 = this.btnSave;
		location = new System.Drawing.Point(403, 3);
		button57.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button58 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button58.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button59 = this.btnNew;
		location = new System.Drawing.Point(349, 3);
		button59.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button60 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button60.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1126, 597);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabTour);
		this.KeyPreview = true;
		this.Name = "frmRegisterTour";
		this.Text = "Register Tour";
		this.TabTour.ResumeLayout(false);
		this.NewTour.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdVisitor).EndInit();
		this.grpTransport.ResumeLayout(false);
		this.grpTransport.PerformLayout();
		this.grpCompany.ResumeLayout(false);
		this.grpCompany.PerformLayout();
		this.grpDriver.ResumeLayout(false);
		this.grpDriver.PerformLayout();
		this.grpGuide.ResumeLayout(false);
		this.grpGuide.PerformLayout();
		this.grpLeader.ResumeLayout(false);
		this.grpLeader.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.SearchTour.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void btnComapnySearch_Click(object sender, EventArgs e)
	{
		try
		{
			frmTourCompanHelp frmTourCompanHelp2 = new frmTourCompanHelp();
			if (frmTourCompanHelp2.ShowDialog() == DialogResult.OK)
			{
				DataRowView dataRowView = (DataRowView)frmTourCompanHelp2.Tag;
				txtCompany.Text = Conversions.ToString(dataRowView[3]);
				txtCompany.Tag = RuntimeHelpers.GetObjectValue(dataRowView[2]);
				if (Conversions.ToBoolean(dataRowView[12]))
				{
					grpLeader.Enabled = false;
					grpGuide.Enabled = false;
					grpDriver.Enabled = false;
					grpTransport.Enabled = true;
					txtLeader.Text = string.Empty;
					txtLeader.Tag = null;
					chkFLTourLeader.Checked = false;
					chkFLTourLeader.Tag = null;
					txtGuide.Text = string.Empty;
					txtGuide.Tag = null;
					chkFLGuide.Checked = false;
					chkFLGuide.Tag = null;
					txtDriver.Text = string.Empty;
					txtDriver.Tag = null;
					chkFLDriver.Checked = false;
					chkFLDriver.Tag = null;
					cmbLeaderCommission.SelectedValue = 0;
					cmbGuideCommission.SelectedValue = 0;
					cmbDriverCommission.SelectedValue = 0;
				}
				else
				{
					grpLeader.Enabled = true;
					grpGuide.Enabled = true;
					grpDriver.Enabled = true;
					grpTransport.Enabled = false;
					cmbTransportMode.SelectedValue = 0;
					txtVehicle.Text = string.Empty;
					txtVehicleDriver.Text = string.Empty;
					cmbVehicleCommission.SelectedValue = 0;
				}
				cmbCompanyCommision.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[9]);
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdVisitor.Name, TextCompare: false) == 0)
			{
				grdVisitor.RootTable.Columns[0].FormatString = "";
				grdVisitor.RootTable.Columns[0].Visible = false;
				grdVisitor.RootTable.Columns[7].FormatString = "";
				grdVisitor.RootTable.Columns[7].Visible = false;
				grdVisitor.RootTable.Columns[1].FormatString = "";
				grdVisitor.RootTable.Columns[1].Visible = false;
				grdVisitor.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdVisitor.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdVisitor.RootTable.Columns[9].EditType = EditType.NoEdit;
				grdVisitor.RootTable.Columns[4].EditType = EditType.TextBox;
				grdVisitor.RootTable.Columns[5].EditType = EditType.TextBox;
				grdVisitor.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdVisitor.RootTable.Columns[6].EditType = EditType.TextBox;
				grdVisitor.RootTable.Columns[10].ColumnType = ColumnType.Link;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdVisitor.Name, grdVisitor);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdAllRecords.Name, TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[6].FormatString = "";
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[1].FormatString = "";
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[9].FormatString = "";
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[13].FormatString = "";
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[17].FormatString = "";
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[26].FormatString = "";
				grdAllRecords.RootTable.Columns[26].Visible = false;
				grdAllRecords.RootTable.Columns[29].FormatString = "";
				grdAllRecords.RootTable.Columns[29].Visible = false;
				grdAllRecords.RootTable.Columns[21].FormatString = "";
				grdAllRecords.RootTable.Columns[21].Visible = false;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.Columns[4].FormatString = "dd/MMM/yyyy hh:mm:ss tt";
				grdAllRecords.RootTable.Columns[5].FormatString = "dd/MMM/yyyy hh:mm:ss tt";
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[25].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[33].FormatString = "";
				grdAllRecords.RootTable.Columns[35].FormatString = "";
				grdAllRecords.RootTable.Columns[41].FormatString = "";
				grdAllRecords.RootTable.Columns[39].FormatString = "";
				grdAllRecords.RootTable.Columns[37].FormatString = "";
				grdAllRecords.RootTable.Columns[47].FormatString = "";
				grdAllRecords.RootTable.Columns[47].Visible = false;
				grdAllRecords.RootTable.Columns[48].FormatString = "";
				grdAllRecords.RootTable.Columns[48].Visible = false;
				grdAllRecords.RootTable.Columns[49].FormatString = "";
				grdAllRecords.RootTable.Columns[49].Visible = false;
				grdAllRecords.RootTable.Columns[50].FormatString = "";
				grdAllRecords.RootTable.Columns[50].Visible = false;
				grdAllRecords.RootTable.Columns[51].FormatString = "";
				grdAllRecords.RootTable.Columns[51].Visible = false;
			}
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
			if (Mode == global::Utility.Utility.EnumDataMode.Disabled)
			{
				OpenCommisionInDisableModel = true;
				btnCloseArrival.Enabled = false;
			}
			else
			{
				btnCloseArrival.Enabled = true;
			}
			if (Mode == global::Utility.Utility.EnumDataMode.Edit)
			{
				transactionmode = "Edit";
			}
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				transactionmode = "New";
			}
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) & (Conversions.ToDouble(value) != 1.0))
			{
				if (Mode != global::Utility.Utility.EnumDataMode.Disabled)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					return;
				}
			}
			else if (ModUtlVariables.gObjUserInfo.ShopInfo.shopGroup.ShopGroupID == 1)
			{
				if (Mode != global::Utility.Utility.EnumDataMode.Disabled)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					return;
				}
			}
			else if (global::Utility.Utility.IsTrialVersion && SaleAndReturnDAL.GetAll(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.POSCode, 0L).Rows.Count >= 50 && Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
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
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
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
				grdBarAllRecords.btnExport.Enabled = false;
				grdBarAllRecords.btnCSV.Enabled = false;
				grdBarVisotor.btnExport.Enabled = false;
				grdBarVisotor.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				grdBarAllRecords.btnPrint.Enabled = false;
				grdBarVisotor.btnPrint.Enabled = false;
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
			DataTable dataTable = new TourCommissionDAL().PopulateCommissions();
			cmbCompanyCommision.ValueMember = dataTable.Columns[0].ColumnName;
			cmbCompanyCommision.DisplayMember = dataTable.Columns[1].ColumnName;
			cmbLeaderCommission.ValueMember = dataTable.Columns[0].ColumnName;
			cmbLeaderCommission.DisplayMember = dataTable.Columns[1].ColumnName;
			cmbGuideCommission.ValueMember = dataTable.Columns[0].ColumnName;
			cmbGuideCommission.DisplayMember = dataTable.Columns[1].ColumnName;
			cmbDriverCommission.ValueMember = dataTable.Columns[0].ColumnName;
			cmbDriverCommission.DisplayMember = dataTable.Columns[1].ColumnName;
			cmbDriverCommission.ValueMember = dataTable.Columns[0].ColumnName;
			cmbDriverCommission.DisplayMember = dataTable.Columns[1].ColumnName;
			cmbVehicleCommission.ValueMember = dataTable.Columns[0].ColumnName;
			cmbVehicleCommission.DisplayMember = dataTable.Columns[1].ColumnName;
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow[2] = 0;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbCompanyCommision.DataSource = dataTable;
			cmbLeaderCommission.DataSource = dataTable.Copy();
			cmbGuideCommission.DataSource = dataTable.Copy();
			cmbDriverCommission.DataSource = dataTable.Copy();
			cmbVehicleCommission.DataSource = dataTable.Copy();
			cmbTransportMode.DisplayMember = global::Utility.Utility.gstrSystemLanguage;
			cmbTransportMode.ValueMember = "CBOID";
			DataTable dataTable2 = new RegisterTourDAL().PopulateTransports();
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2[0] = 0;
			dataRow2[1] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow2, 0);
			cmbTransportMode.DataSource = dataTable2;
			cmbVisitorType.DisplayMember = "Name";
			cmbVisitorType.ValueMember = "CBOID";
			DataTable dataTable3 = new RegisterTourDAL().PopulateVisitorTypes();
			DataRow dataRow3 = dataTable3.NewRow();
			dataRow3[0] = 0;
			dataRow3[1] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable3.Rows.InsertAt(dataRow3, 0);
			cmbVisitorType.DataSource = dataTable3;
			cmbAgeGroup.DisplayMember = "Name";
			cmbAgeGroup.ValueMember = "CBOID";
			DataTable dataSource = new RegisterTourDAL().PopulateTouristAgeGroup();
			cmbAgeGroup.DataSource = dataSource;
			DataTable dataTable4 = new DataTable();
			dataTable4.Columns.Add("Country");
			dataTable4.Columns.Add("Code");
			dataTable4.Columns.Add("NameCode").Expression = "Code + '     -    ' + Country";
			CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
			CultureInfo[] array = cultures;
			foreach (CultureInfo cultureInfo in array)
			{
				RegionInfo regionInfo = new RegionInfo(cultureInfo.LCID);
				DataRow dataRow4 = dataTable4.NewRow();
				dataRow4["Country"] = regionInfo.DisplayName;
				dataRow4["Code"] = regionInfo.Name;
				dataTable4.Rows.Add(dataRow4);
			}
			cmbNationality.DisplayMember = "NameCode";
			cmbNationality.ValueMember = "Code";
			dataTable4 = dataTable4.DefaultView.ToTable(true);
			cmbNationality.DataSource = dataTable4;
			cmbNationality.SelectedIndex = -1;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in dataTable4.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Code"], "", TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["NameCode"]));
				}
			}
			cmbNationality.AutoCompleteCustomSource = autoCompleteStringCollection;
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
			mobjModel = new TourMaster();
			mobjModel.ID = intPkId;
			mobjModel.TourCode = txtTourcode.Text.Trim();
			mobjModel.StartDate = dtpStartDate.Value;
			mobjModel.EndDate = dtpEndDate.Value;
			mobjModel.POScODE = ModUtlVariables.gObjUserInfo.POSCode;
			mobjModel.CompanyCommisionID = Conversions.ToInteger(cmbCompanyCommision.SelectedValue);
			mobjModel.DriverCommissionID = Conversions.ToInteger(cmbDriverCommission.SelectedValue);
			mobjModel.GuideCommissionID = Conversions.ToInteger(cmbGuideCommission.SelectedValue);
			mobjModel.LeaderCommissionID = Conversions.ToInteger(cmbLeaderCommission.SelectedValue);
			mobjModel.VehicleCommissionID = Conversions.ToInteger(cmbVehicleCommission.SelectedValue);
			if (txtCompany.Tag != null)
			{
				mobjModel.CompanyID = Conversions.ToInteger(txtCompany.Tag);
			}
			mobjModel.CompanyComission = Conversions.ToDouble(txtCompanyCommission.Text);
			if (txtLeader.Tag != null)
			{
				mobjModel.LeaderID = Conversions.ToInteger(txtLeader.Tag);
			}
			mobjModel.LeaderCommission = Conversions.ToDouble(txtLeaderCommission.Text);
			mobjModel.IsFreeLanceLeader = chkFLTourLeader.Checked;
			if (txtGuide.Tag != null)
			{
				mobjModel.GuideID = Conversions.ToInteger(txtGuide.Tag);
			}
			mobjModel.GuideCommission = Conversions.ToDouble(txtGuideCommission.Text);
			mobjModel.IsFreeLanceGuide = chkFLGuide.Checked;
			if (txtDriver.Tag != null)
			{
				mobjModel.DriverID = Conversions.ToInteger(txtDriver.Tag);
			}
			mobjModel.DriverCommission = Conversions.ToDouble(txtDriverCommission.Text);
			mobjModel.IsFreeLanceDriver = chkFLDriver.Checked;
			mobjModel.TransportMode = Conversions.ToInteger(cmbTransportMode.SelectedValue);
			mobjModel.VehicleNumber = txtVehicle.Text.Trim();
			mobjModel.VehicleDriverName = txtVehicleDriver.Text.Trim();
			mobjModel.TransportCommission = Conversions.ToDouble(txtTransportCommission.Text);
			mobjModel.UserID = ModUtlVariables.gObjUserInfo.UserID;
			mobjModel.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			mobjModel.ActivityLog = new ActivityLog();
			mobjModel.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			mobjModel.ActivityLog.LogGroup = "Retail Tourism";
			mobjModel.ActivityLog.ScreenTitle = Text;
			mobjModel.TourDetail = new List<TourDetail>();
			DataTable dataTable = (DataTable)grdVisitor.DataSource;
			dataTable.AcceptChanges();
			foreach (DataRow row in dataTable.Rows)
			{
				TourDetail tourDetail = new TourDetail();
				tourDetail.VisitorType = Conversions.ToInteger(row[1]);
				tourDetail.Nation = row[3].ToString().Trim();
				tourDetail.Ethnic = row[5].ToString().Trim();
				tourDetail.City = row[4].ToString().Trim();
				tourDetail.Province = row[6].ToString().Trim();
				tourDetail.Barcode = row[9].ToString().Trim();
				tourDetail.AgeGroupID = Conversions.ToInteger(row[7]);
				mobjModel.TourDetail.Add(tourDetail);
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
			grdAllRecords.DataSource = new TourDAL().GetTours(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings(grdAllRecords.Name);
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
		checked
		{
			try
			{
				bool flag = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCompany.Text.Trim(), string.Empty, TextCompare: false) != 0)
				{
					flag = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLeader.Text.Trim(), string.Empty, TextCompare: false) != 0)
				{
					flag = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGuide.Text.Trim(), string.Empty, TextCompare: false) != 0)
				{
					flag = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDriver.Text.Trim(), string.Empty, TextCompare: false) != 0)
				{
					flag = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtVehicle.Text.Trim(), string.Empty, TextCompare: false) != 0)
				{
					flag = true;
				}
				byte b = 0;
				if (chkFLTourLeader.Checked)
				{
					b++;
				}
				if (chkFLDriver.Checked)
				{
					b++;
				}
				if (chkFLGuide.Checked)
				{
					b++;
				}
				byte b2 = 0;
				if (Conversions.ToDouble(txtCompanyCommission.Text) > 0.0)
				{
					b2++;
				}
				if (Conversions.ToDouble(txtLeaderCommission.Text) > 0.0)
				{
					b2++;
				}
				if (Conversions.ToDouble(txtGuideCommission.Text) > 0.0)
				{
					b2++;
				}
				if (Conversions.ToDouble(txtDriverCommission.Text) > 0.0)
				{
					b2++;
				}
				if (Conversions.ToDouble(txtTransportCommission.Text) > 0.0)
				{
					b2++;
				}
				if (DateTime.Compare(dtpEndDate.Value, dtpStartDate.Value) < 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("'Start date' should not be greater than 'End date'");
					dtpStartDate.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTourcode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Kindly provide Tour Code.");
					txtTourcode.Focus();
					return false;
				}
				if (!flag)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Kindly Provide Tour Information");
					btnComapnySearch.Focus();
					return false;
				}
				if (grdVisitor.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Kindly enter some tourists.");
					txtBarCode.Focus();
					return false;
				}
				if (b > 1)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Only One freelance (FL) entity can be selected at a time.");
					return false;
				}
				FillModel();
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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
			txtTourcode.Text = string.Empty;
			dtpStartDate.Value = CBOCollectionDAL.GetServerDateTime();
			dtpEndDate.Value = CBOCollectionDAL.GetServerDateTime();
			newlyaddedBarcodes.Clear();
			grpCompany.Enabled = true;
			txtCompany.Text = string.Empty;
			txtCompany.Tag = null;
			cmbCompanyCommision.SelectedValue = 0;
			txtCompanyCommission.Text = Conversions.ToString(0);
			grpLeader.Enabled = true;
			txtLeader.Text = string.Empty;
			txtLeader.Tag = null;
			cmbLeaderCommission.SelectedValue = 0;
			chkFLTourLeader.Checked = false;
			txtLeaderCommission.Text = Conversions.ToString(0);
			grpGuide.Enabled = true;
			txtGuide.Text = string.Empty;
			txtGuide.Tag = null;
			cmbGuideCommission.SelectedValue = 0;
			chkFLGuide.Checked = false;
			txtGuideCommission.Text = Conversions.ToString(0);
			grpDriver.Enabled = true;
			txtDriver.Text = string.Empty;
			txtDriver.Tag = null;
			cmbDriverCommission.SelectedValue = 0;
			chkFLDriver.Checked = false;
			txtDriverCommission.Text = Conversions.ToString(0);
			cmbTransportMode.SelectedValue = 0;
			txtVehicle.Text = string.Empty;
			txtVehicleDriver.Text = string.Empty;
			cmbVehicleCommission.SelectedValue = 0;
			txtTransportCommission.Text = Conversions.ToString(0);
			cmbVisitorType.SelectedValue = 0;
			cmbNationality.SelectedIndex = -1;
			txtCity.Text = string.Empty;
			txtEthnic.Text = string.Empty;
			txtProvince.Text = string.Empty;
			cmbAgeGroup.SelectedValue = 1;
			txtBarCode.Text = string.Empty;
			txtNoOfPassengers.Text = string.Empty;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			VisitorGridNewMode();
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ((!Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(ModUtlVariables.gblnShowSaveConfirmationMessages, showConfirmationMsg))) ? DialogResult.Yes : ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1));
				if (dialogResult == DialogResult.Yes)
				{
					ModUtlGlobalFunctions.ShowProgressBar("Saving, please wait...");
					new TourDAL().Add(mobjModel);
					GetAllRecords();
					if (!txtNoOfPassengers.Visible)
					{
						ModUtlGlobalFunctions.EndProgressBar();
						ReSetControls();
					}
					else
					{
						ModUtlGlobalFunctions.EndProgressBar();
						FunAddReportPramaters();
						rptViewer rptViewer2 = new rptViewer();
						rptViewer2.Text = Text;
						rptViewer2.Show();
						ReSetControls();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
		checked
		{
			try
			{
				object right = true;
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						ModUtlGlobalFunctions.ShowProgressBar("Updating, please wait...");
						new TourDAL().Update(mobjModel);
						GetAllRecords();
						if ((newlyaddedBarcodes.Count > 0) & txtNoOfPassengers.Visible)
						{
							try
							{
								IDictionaryEnumerator enumerator = newlyaddedBarcodes.GetEnumerator();
								DictionaryEntry dictionaryEntry2 = default(DictionaryEntry);
								while (enumerator.MoveNext())
								{
									object current = enumerator.Current;
									DictionaryEntry dictionaryEntry = ((current != null) ? ((DictionaryEntry)current) : dictionaryEntry2);
									string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblPrintBarcodeForRetailTourism(TourCode,Barcode,GenerateDatetime,shopid,poscode,tourid) values('" + mobjModel.TourCode.Trim().Replace("'", "''"), "','"), NewLateBinding.LateGet(NewLateBinding.LateGet(dictionaryEntry.Key, null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "',GetDate(),"), mobjModel.ShopID), ",'"), mobjModel.POScODE), "',"), mobjModel.ID), ")"));
									Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null));
								}
								ModUtlGlobalFunctions.EndProgressBar();
								FunAddReportPramaters();
								right = false;
								rptViewer rptViewer2 = new rptViewer();
								rptViewer2.Text = Text;
								rptViewer2.Show();
								newlyaddedBarcodes.Clear();
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								newlyaddedBarcodes.Clear();
								ProjectData.ClearProjectError();
							}
						}
						else
						{
							ModUtlGlobalFunctions.EndProgressBar();
						}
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
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.ID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(ModUtlVariables.gblnShowAfterUpdateMessages, right)))
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				newlyaddedBarcodes.Clear();
				throw ex4;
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

	private void frmRegisterTour_Activated(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
	}

	private void frmRegisterTour_Load(object sender, EventArgs e)
	{
		try
		{
			grdVisitor.TotalRow = InheritableBoolean.False;
			grdVisitor.FilterMode = FilterMode.None;
			FillCombos();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			mobjControlListForCompany = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefTourCompany");
			mobjControlListForTourLeader = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefTourLeader");
			mobjControlListForTourGuide = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefTourguide");
			mobjControlListForTourDriver = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefBusDriver");
			mobjControlListForTourTransport = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefRegisterTransport");
			GetAllRecords();
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "IsMandatoryRetailTourRestriction").ToString().ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				Label21.Visible = false;
				txtBarCode.Visible = false;
				btnAddtoGrid.Visible = false;
				lblNoOfPassengers.Visible = true;
				txtNoOfPassengers.Visible = true;
				Label label = lblNoOfPassengers;
				Point point = Label21.Location;
				Point location = new Point(point.X, Label21.Location.Y);
				label.Location = location;
				point = (txtNoOfPassengers.Location = new Point(txtBarCode.Location.X, txtBarCode.Location.Y));
				point = (btnAddtoGridByNoOfPax.Location = new Point(btnAddtoGrid.Location.X, btnAddtoGrid.Location.Y));
				btnAddtoGridByNoOfPax.Visible = true;
			}
			chkFLGuide.Enabled = false;
			chkFLTourLeader.Enabled = false;
			chkFLDriver.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLeaderSearch_Click(object sender, EventArgs e)
	{
		try
		{
			frmTourLeaderHelp frmTourLeaderHelp2 = new frmTourLeaderHelp();
			if (frmTourLeaderHelp2.ShowDialog() == DialogResult.OK)
			{
				DataRowView dataRowView = (DataRowView)frmTourLeaderHelp2.Tag;
				txtLeader.Text = Conversions.ToString(dataRowView[4]);
				txtLeader.Tag = RuntimeHelpers.GetObjectValue(dataRowView[2]);
				cmbLeaderCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				chkFLTourLeader.Tag = dataRowView;
				chkFLTourLeader.Checked = Conversions.ToBoolean(dataRowView[10]);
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

	private void btnSearchGuide_Click(object sender, EventArgs e)
	{
		try
		{
			frmTourGuideHelp frmTourGuideHelp2 = new frmTourGuideHelp();
			if (frmTourGuideHelp2.ShowDialog() == DialogResult.OK)
			{
				DataRowView dataRowView = (DataRowView)frmTourGuideHelp2.Tag;
				txtGuide.Text = Conversions.ToString(dataRowView[4]);
				txtGuide.Tag = RuntimeHelpers.GetObjectValue(dataRowView[2]);
				cmbGuideCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				chkFLGuide.Tag = dataRowView;
				chkFLGuide.Checked = Conversions.ToBoolean(dataRowView[10]);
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

	private void btnSearDriver_Click(object sender, EventArgs e)
	{
		try
		{
			frmTourDriverHelp frmTourDriverHelp2 = new frmTourDriverHelp();
			if (frmTourDriverHelp2.ShowDialog() == DialogResult.OK)
			{
				DataRowView dataRowView = (DataRowView)frmTourDriverHelp2.Tag;
				txtDriver.Text = Conversions.ToString(dataRowView[4]);
				txtDriver.Tag = RuntimeHelpers.GetObjectValue(dataRowView[2]);
				cmbDriverCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				chkFLDriver.Tag = dataRowView;
				chkFLDriver.Checked = Conversions.ToBoolean(dataRowView[10]);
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

	private void chkFLTourLeader_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			DataRowView dataRowView = (DataRowView)chkFLTourLeader.Tag;
			if (chkFLTourLeader.Checked)
			{
				if (dataRowView != null)
				{
					cmbLeaderCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				}
				grpCompany.Enabled = false;
				grpGuide.Enabled = false;
				grpDriver.Enabled = false;
				grpTransport.Enabled = false;
				txtCompany.Text = string.Empty;
				txtCompany.Tag = null;
				txtGuide.Text = string.Empty;
				txtGuide.Tag = null;
				chkFLGuide.Checked = false;
				chkFLGuide.Tag = null;
				txtDriver.Text = string.Empty;
				txtDriver.Tag = null;
				chkFLDriver.Checked = false;
				chkFLDriver.Tag = null;
				cmbCompanyCommision.SelectedValue = 0;
				cmbGuideCommission.SelectedValue = 0;
				cmbDriverCommission.SelectedValue = 0;
				cmbVehicleCommission.SelectedValue = 0;
				txtVehicle.Text = string.Empty;
				txtVehicle.Tag = null;
				cmbTransportMode.SelectedValue = 0;
				txtVehicleDriver.Text = string.Empty;
				cmbVehicleCommission.SelectedValue = 0;
				txtTransportCommission.Text = Conversions.ToString(0);
			}
			else
			{
				if (dataRowView != null)
				{
					cmbLeaderCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				}
				grpCompany.Enabled = true;
				grpGuide.Enabled = true;
				grpDriver.Enabled = true;
				grpTransport.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void chkFLGuide_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			DataRowView dataRowView = (DataRowView)chkFLGuide.Tag;
			if (chkFLGuide.Checked)
			{
				if (dataRowView != null)
				{
					cmbGuideCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				}
				grpCompany.Enabled = false;
				grpLeader.Enabled = false;
				grpDriver.Enabled = false;
				grpTransport.Enabled = false;
				txtCompany.Text = string.Empty;
				txtCompany.Tag = null;
				txtLeader.Text = string.Empty;
				txtLeader.Tag = null;
				chkFLTourLeader.Checked = false;
				chkFLTourLeader.Tag = null;
				txtDriver.Text = string.Empty;
				txtDriver.Tag = null;
				chkFLDriver.Checked = false;
				chkFLDriver.Tag = null;
				cmbCompanyCommision.SelectedValue = 0;
				cmbLeaderCommission.SelectedValue = 0;
				cmbDriverCommission.SelectedValue = 0;
				txtVehicle.Text = string.Empty;
				txtVehicle.Tag = null;
				cmbTransportMode.SelectedValue = 0;
				txtVehicleDriver.Text = string.Empty;
				cmbVehicleCommission.SelectedValue = 0;
				txtTransportCommission.Text = Conversions.ToString(0);
			}
			else
			{
				if (dataRowView != null)
				{
					cmbGuideCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				}
				grpCompany.Enabled = true;
				grpLeader.Enabled = true;
				grpDriver.Enabled = true;
				grpTransport.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void chkFLDriver_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			DataRowView dataRowView = (DataRowView)chkFLDriver.Tag;
			if (chkFLDriver.Checked)
			{
				if (dataRowView != null)
				{
					cmbDriverCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				}
				grpCompany.Enabled = false;
				grpLeader.Enabled = false;
				grpGuide.Enabled = false;
				grpTransport.Enabled = false;
				txtCompany.Text = string.Empty;
				txtCompany.Tag = null;
				txtLeader.Text = string.Empty;
				txtLeader.Tag = null;
				chkFLTourLeader.Checked = false;
				chkFLTourLeader.Tag = null;
				txtGuide.Text = string.Empty;
				txtGuide.Tag = null;
				chkFLGuide.Checked = false;
				chkFLGuide.Tag = null;
				cmbCompanyCommision.SelectedValue = 0;
				cmbLeaderCommission.SelectedValue = 0;
				cmbGuideCommission.SelectedValue = 0;
				txtVehicle.Text = string.Empty;
				txtVehicle.Tag = null;
				txtVehicleDriver.Text = string.Empty;
				txtVehicleDriver.Tag = null;
				txtTransportCommission.Text = Conversions.ToString(0);
				txtTransportCommission.Tag = null;
				cmbTransportMode.SelectedValue = 0;
				cmbVehicleCommission.SelectedValue = 0;
			}
			else
			{
				if (dataRowView != null)
				{
					cmbDriverCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[8]);
				}
				grpCompany.Enabled = true;
				grpLeader.Enabled = true;
				grpGuide.Enabled = true;
				grpTransport.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearchVehicle_Click(object sender, EventArgs e)
	{
		try
		{
			frmTourVehicleHelp frmTourVehicleHelp2 = new frmTourVehicleHelp();
			if (frmTourVehicleHelp2.ShowDialog() == DialogResult.OK)
			{
				DataRowView dataRowView = (DataRowView)frmTourVehicleHelp2.Tag;
				txtVehicle.Text = Conversions.ToString(dataRowView[3]);
				txtVehicle.Tag = RuntimeHelpers.GetObjectValue(dataRowView[2]);
				cmbTransportMode.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[0]);
				txtVehicleDriver.Text = Conversions.ToString(dataRowView[4]);
				cmbVehicleCommission.SelectedValue = RuntimeHelpers.GetObjectValue(dataRowView[6]);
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

	private void btnAddtoGrid_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBarCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Enter tourist bar code.");
				return;
			}
			DataTable dataTable = (DataTable)grdVisitor.DataSource;
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[9] = txtBarCode.Text.Trim();
			dataRow[4] = txtCity.Text.Trim();
			dataRow[5] = txtEthnic.Text.Trim();
			dataRow[3] = cmbNationality.Text.Trim();
			dataRow[6] = txtProvince.Text.Trim();
			dataRow[2] = cmbVisitorType.Text.Trim();
			dataRow[1] = RuntimeHelpers.GetObjectValue(cmbVisitorType.SelectedValue);
			dataRow[7] = RuntimeHelpers.GetObjectValue(cmbAgeGroup.SelectedValue);
			dataRow[8] = cmbAgeGroup.Text.Trim();
			dataRow[10] = "Delete";
			dataTable.Rows.Add(dataRow);
			dataTable.AcceptChanges();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(transactionmode.ToUpper(), "EDIT", TextCompare: false) == 0)
			{
				newlyaddedBarcodes.Add(txtBarCode.Text.Trim(), checked(dataTable.Rows.Count + 1));
			}
			txtBarCode.Text = string.Empty;
			txtBarCode.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("'" + txtBarCode.Text + "' already exists in the grid. Kindly scan a new barcode.");
			ProjectData.ClearProjectError();
		}
	}

	public void VisitorGridNewMode()
	{
		try
		{
			DataTable dataTable = new DataTable("Visitor");
			dataTable.Columns.Add("ID", typeof(int));
			dataTable.Columns.Add("TypeID", typeof(int));
			dataTable.Columns.Add("Type", typeof(string));
			dataTable.Columns.Add("Nation", typeof(string));
			dataTable.Columns.Add("City", typeof(string));
			dataTable.Columns.Add("Ethnic", typeof(string));
			dataTable.Columns.Add("Province", typeof(string));
			dataTable.Columns.Add("AgeGroupID", typeof(int));
			dataTable.Columns.Add("AgeGroup", typeof(string));
			dataTable.Columns.Add("BarCode", typeof(string));
			dataTable.Columns.Add("delete", typeof(string), "'Delete'");
			UniqueConstraint constraint = new UniqueConstraint("UKBarcode", dataTable.Columns["BarCode"]);
			dataTable.Constraints.Add(constraint);
			grdVisitor.DataSource = dataTable;
			grdVisitor.RetrieveStructure();
			ApplyGridSettings(grdVisitor.Name);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0) & !txtNoOfPassengers.Visible)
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
				grdAllRecords_RowDoubleClick(null, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0) & txtNoOfPassengers.Visible)
			{
				SaveVISITORSgENERATEDbYnO();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("Cannot insert duplicate key row in object 'dbo.tblTourDetail' with unique index 'IX_tblTourDetail'"))
			{
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowErrorMessage("Some barcodes have already been used, kindly attach new barcodes");
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
		}
	}

	private void grdVisitor_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(transactionmode.ToUpper(), "EDIT", TextCompare: false) == 0)
			{
				newlyaddedBarcodes.Remove(grdVisitor.GetValue(9).ToString());
			}
			grdVisitor.Delete();
			grdVisitor.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbTransportMode_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cmbTransportMode.SelectedValue, 1, TextCompare: false))
			{
				cmbCompanyCommision.SelectedValue = 0;
				cmbCompanyCommision.Enabled = false;
				cmbVehicleCommission.SelectedValue = 0;
				cmbVehicleCommission.Enabled = false;
			}
			else
			{
				cmbCompanyCommision.Enabled = true;
				cmbVehicleCommission.Enabled = true;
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

	private void ShowTourInformation()
	{
		try
		{
			if (grdAllRecords.RecordCount > 0 && grdAllRecords.GetRow().RowType == RowType.Record)
			{
				intPkId = Conversions.ToInteger(grdAllRecords.GetValue(0));
				txtTourcode.Text = Conversions.ToString(grdAllRecords.GetValue(3));
				dtpStartDate.Value = Conversions.ToDate(grdAllRecords.GetValue(4));
				dtpEndDate.Value = Conversions.ToDate(grdAllRecords.GetValue(5));
				txtCompany.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(7).ToString(), "", TextCompare: false) == 0, "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(7))));
				txtCompany.Tag = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6));
				cmbCompanyCommision.SelectedValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(47));
				txtCompanyCommission.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(8).ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(8))));
				txtLeader.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(10).ToString(), "", TextCompare: false) == 0, "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(10))));
				txtLeader.Tag = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(9));
				chkFLTourLeader.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(12).ToString(), "", TextCompare: false) == 0, false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(12))));
				cmbLeaderCommission.SelectedValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(48));
				txtLeaderCommission.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(11).ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(11))));
				txtGuide.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(14).ToString(), "", TextCompare: false) == 0, "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(14))));
				txtGuide.Tag = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(13));
				chkFLGuide.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(16).ToString(), "", TextCompare: false) == 0, false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(16))));
				cmbGuideCommission.SelectedValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(49));
				txtGuideCommission.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(15).ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(15))));
				txtDriver.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(18).ToString(), "", TextCompare: false) == 0, "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(18))));
				txtDriver.Tag = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(17));
				chkFLDriver.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(20).ToString(), "", TextCompare: false) == 0, false, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(20))));
				cmbDriverCommission.SelectedValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(50));
				txtDriverCommission.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(19).ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(19))));
				cmbTransportMode.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(21).ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(21))));
				txtVehicle.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(23).ToString(), "", TextCompare: false) == 0, "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(23))));
				txtVehicleDriver.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(24).ToString(), "", TextCompare: false) == 0, "", RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(24))));
				cmbVehicleCommission.SelectedValue = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(51));
				txtTransportCommission.Text = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetValue(25).ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(25))));
				DataTable tourDetail = new TourDAL().GetTourDetail(intPkId, Conversions.ToInteger(grdAllRecords.GetValue(1)));
				UniqueConstraint constraint = new UniqueConstraint("UKBarcode", tourDetail.Columns["BarCode"]);
				tourDetail.Constraints.Add(constraint);
				grdVisitor.DataSource = tourDetail;
				grdVisitor.RetrieveStructure();
				ApplyGridSettings(grdVisitor.Name);
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetValue(32), "Active", TextCompare: false))
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				if (TabTour.SelectedTab == SearchTour)
				{
					btnUpdate.Enabled = false;
					btnNew.Enabled = false;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			ShowTourInformation();
			TourDAL tourDAL = new TourDAL();
			if (tourDAL.CheckForHotel(Conversions.ToInteger(txtCompany.Tag)))
			{
				grpLeader.Enabled = false;
				grpGuide.Enabled = false;
				grpDriver.Enabled = false;
				grpTransport.Enabled = true;
				txtLeader.Text = string.Empty;
				txtLeader.Tag = null;
				chkFLTourLeader.Checked = false;
				chkFLTourLeader.Tag = null;
				txtGuide.Text = string.Empty;
				txtGuide.Tag = null;
				chkFLGuide.Checked = false;
				chkFLGuide.Tag = null;
				txtDriver.Text = string.Empty;
				txtDriver.Tag = null;
				chkFLDriver.Checked = false;
				chkFLDriver.Tag = null;
				cmbLeaderCommission.SelectedValue = 0;
				cmbGuideCommission.SelectedValue = 0;
				cmbDriverCommission.SelectedValue = 0;
			}
			else
			{
				grpLeader.Enabled = true;
				grpGuide.Enabled = true;
				grpDriver.Enabled = true;
				if (chkFLDriver.Checked)
				{
					chkFLDriver_CheckedChanged(null, null);
				}
				else if (chkFLGuide.Checked)
				{
					chkFLGuide_CheckedChanged(null, null);
				}
				else
				{
					chkFLTourLeader_CheckedChanged(null, null);
				}
				grpTransport.Enabled = false;
			}
			TabTour.SelectedTab = NewTour;
			btnNew.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			ShowTourInformation();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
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
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void cmbCompanyCommision_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtCompanyCommission.Text = Conversions.ToString(((DataRowView)cmbCompanyCommision.SelectedItem)["Comm"]);
	}

	private void cmbLeaderCommission_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtLeaderCommission.Text = Conversions.ToString(((DataRowView)cmbLeaderCommission.SelectedItem)["Comm"]);
	}

	private void cmbGuideCommission_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtGuideCommission.Text = Conversions.ToString(((DataRowView)cmbGuideCommission.SelectedItem)["Comm"]);
	}

	private void cmbDriverCommission_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtDriverCommission.Text = Conversions.ToString(((DataRowView)cmbDriverCommission.SelectedItem)["Comm"]);
	}

	private void cmbVehicleCommission_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtTransportCommission.Text = Conversions.ToString(((DataRowView)cmbVehicleCommission.SelectedItem)["Comm"]);
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" and StartDate between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
			grdAllRecords.DataSource = new TourDAL().GetTours(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, stringBuilder.ToString());
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings(grdAllRecords.Name);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCommisions_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.SelectedItems.Count > 0)
				{
					if (grdAllRecords.RecordCount > 0 && grdAllRecords.GetRow().RowType == RowType.Record)
					{
						frmSetCommisions frmSetCommisions2 = new frmSetCommisions();
						frmSetCommisions2.TourId = Conversions.ToString(grdAllRecords.GetValue(0));
						frmSetCommisions2.TourCompanyCommision = Conversions.ToString(grdAllRecords.GetValue(8));
						frmSetCommisions2.TourLeaderCommision = Conversions.ToString(grdAllRecords.GetValue(11));
						frmSetCommisions2.TourGuideCommision = Conversions.ToString(grdAllRecords.GetValue(15));
						frmSetCommisions2.TourTransportCommision = Conversions.ToString(grdAllRecords.GetValue(25));
						frmSetCommisions2.TourDriverCommision = Conversions.ToString(grdAllRecords.GetValue(19));
						frmSetCommisions2.TourTransportCommision = Conversions.ToString(grdAllRecords.GetValue(25));
						frmSetCommisions2.UserId = Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID);
						frmSetCommisions2.CompanyClaimAmount = Conversions.ToDecimal(grdAllRecords.GetValue(33));
						frmSetCommisions2.DriverClaimAmount = Conversions.ToDecimal(grdAllRecords.GetValue(39));
						frmSetCommisions2.GuideClaimAmount = Conversions.ToDecimal(grdAllRecords.GetValue(41));
						frmSetCommisions2.LeaderClaimAmount = Conversions.ToDecimal(grdAllRecords.GetValue(35));
						frmSetCommisions2.TransportClaimAmount = Conversions.ToDecimal(grdAllRecords.GetValue(37));
						frmSetCommisions2.OpenCommisionInDisableModel = Conversions.ToString(OpenCommisionInDisableModel);
						frmSetCommisions2.Compname = Conversions.ToString(grdAllRecords.GetValue(43));
						frmSetCommisions2.guideName = Conversions.ToString(grdAllRecords.GetValue(45));
						frmSetCommisions2.DriverName = Conversions.ToString(grdAllRecords.GetValue(46));
						frmSetCommisions2.ShopId = Conversions.ToInteger(grdAllRecords.GetValue(1));
						frmSetCommisions2.leadername = Conversions.ToString(grdAllRecords.GetValue(44));
						ModUtlGlobalFunctions.ApplyStyleSheet(frmSetCommisions2, frmSetCommisions2.Name);
						frmSetCommisions2.ShowDialog();
						int num = grdAllRecords.Row;
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendLine(" and StartDate between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
						grdAllRecords.DataSource = new TourDAL().GetTours(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, stringBuilder.ToString());
						grdAllRecords.RetrieveStructure();
						ApplyGridSettings(grdAllRecords.Name);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please Select a tour");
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

	private void btnRegisterTourCompany_Click(object sender, EventArgs e)
	{
		try
		{
			if (mobjControlListForCompany["btnSave"] == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You don't have rights to define a new record. Please contact your administrator");
				return;
			}
			frmHelpDefNewTourCompany frmHelpDefNewTourCompany2 = new frmHelpDefNewTourCompany();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourCompany2, frmHelpDefNewTourCompany2.Name);
			frmHelpDefNewTourCompany2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRegisterTourLeader_Click(object sender, EventArgs e)
	{
		try
		{
			if (mobjControlListForTourLeader["btnSave"] == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You don't have rights to define a new record. Please contact your administrator");
				return;
			}
			frmHelpDefNewTourLeader frmHelpDefNewTourLeader2 = new frmHelpDefNewTourLeader();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourLeader2, frmHelpDefNewTourLeader2.Name);
			frmHelpDefNewTourLeader2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRegisterTourGuide_Click(object sender, EventArgs e)
	{
		try
		{
			if (mobjControlListForTourGuide["btnSave"] == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You don't have rights to define a new record. Please contact your administrator");
				return;
			}
			frmHelpDefNewTourGuide frmHelpDefNewTourGuide2 = new frmHelpDefNewTourGuide();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourGuide2, frmHelpDefNewTourGuide2.Name);
			frmHelpDefNewTourGuide2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRegisterTourDriver_Click(object sender, EventArgs e)
	{
		try
		{
			if (mobjControlListForTourDriver["btnSave"] == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You don't have rights to define a new record. Please contact your administrator");
				return;
			}
			frmHelpDefNewTourDriver frmHelpDefNewTourDriver2 = new frmHelpDefNewTourDriver();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourDriver2, frmHelpDefNewTourDriver2.Name);
			frmHelpDefNewTourDriver2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRegisterTourTransport_Click(object sender, EventArgs e)
	{
		try
		{
			if (mobjControlListForTourTransport["btnSave"] == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You don't have rights to define a new record. Please contact your administrator");
				return;
			}
			frmHelpDefNewTourTransport frmHelpDefNewTourTransport2 = new frmHelpDefNewTourTransport();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmHelpDefNewTourTransport2, frmHelpDefNewTourTransport2.Name);
			frmHelpDefNewTourTransport2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtBarCode_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnAddtoGrid.PerformClick();
		}
	}

	private void btnCloseArrival_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0 && grdAllRecords.GetRow().RowType == RowType.Record)
			{
				new TourDAL().ChangeTourStatus(Conversions.ToInteger(grdAllRecords.GetValue(0)), Conversions.ToInteger(grdAllRecords.GetValue(1)));
				btnSearch.PerformClick();
				ModUtlGlobalFunctions.ShowInformationMessage("Status has been changed for the selected tour.");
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

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled & !txtNoOfPassengers.Visible)
				{
					Save();
				}
				else if (btnSave.Enabled & txtNoOfPassengers.Visible)
				{
					SaveVISITORSgENERATEDbYnO();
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
					grdAllRecords_SelectionChanged(null, null);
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
			if (ex2.Message.Contains("Cannot insert duplicate key row in object 'dbo.tblTourDetail' with unique index 'IX_tblTourDetail'"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Some barcodes have already been used, kindly attach new barcodes");
				ModUtlGlobalFunctions.EndProgressBar();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
	}

	private void TabTour_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (TabTour.SelectedTab == SearchTour)
		{
			btnUpdate.Enabled = false;
			btnNew.Enabled = false;
		}
		else if (TabTour.SelectedTab == NewTour)
		{
			ShowTourInformation();
			btnNew.Enabled = true;
		}
	}

	private void btnAddtoGridByNoOfPax_Click(object sender, EventArgs e)
	{
		try
		{
			if (Versioned.IsNumeric(txtNoOfPassengers.Text) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNoOfPassengers.Text, "", TextCompare: false) != 0))
			{
				PerformOperationtoAddTouristBynoOfPax();
				return;
			}
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustReceiptAmountNotNo"));
			txtNoOfPassengers.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtNoOfPassengers_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnAddtoGridByNoOfPax.PerformClick();
		}
	}

	public void SaveVISITORSgENERATEDbYnO()
	{
		try
		{
			Save();
			rowCounter = 0;
			showConfirmationMsg = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("Cannot insert duplicate key row in object 'dbo.tblTourDetail' with unique index 'IX_tblTourDetail'"))
			{
				DataTable dataTable = new DataTable();
				showConfirmationMsg = false;
				dataTable = (DataTable)grdVisitor.DataSource;
				rowCounter = dataTable.Rows.Count;
				VisitorGridNewMode();
				PerformOperationtoAddTouristBynoOfPax();
				SaveVISITORSgENERATEDbYnO();
				rowCounter = 0;
				showConfirmationMsg = true;
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	public void PerformOperationtoAddTouristBynoOfPax()
	{
		checked
		{
			try
			{
				DataTable dataTable = default(DataTable);
				if (rowCounter == 0)
				{
					dataTable = (DataTable)grdVisitor.DataSource;
				}
				int num;
				if ((grdVisitor.RecordCount > 0) & ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(transactionmode.ToUpper(), "NEW", TextCompare: false) == 0) | (newlyaddedBarcodes.Count > 0)))
				{
					DataRow dataRow = dataTable.Rows[dataTable.Rows.Count - 1];
					try
					{
						num = int.Parse(Regex.Replace(dataRow[9].ToString().Replace(ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + ModUtlVariables.gObjUserInfo.POSCode, "").ToString()
							.Trim(), "[^\\d]", ""));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						dataTable.AcceptChanges();
						dataRow = dataTable.Rows[dataTable.Rows.Count - 1];
						num = int.Parse(Regex.Replace(dataRow[9].ToString().Replace(ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + ModUtlVariables.gObjUserInfo.POSCode, "").ToString()
							.Trim(), "[^\\d]", ""));
						ProjectData.ClearProjectError();
					}
				}
				else
				{
					num = new TourDAL().getMaxTourDetailID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode, ModUtlVariables.gObjUserInfo.POSCode);
				}
				int num2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNoOfPassengers.Text, "", TextCompare: false) != 0) ? Convert.ToInt32(txtNoOfPassengers.Text) : 0);
				int num3 = Conversions.ToInteger(Interaction.IIf(rowCounter == 0, num2, rowCounter));
				int num4 = 1;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					txtBarCode.Text = "" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + ModUtlVariables.gObjUserInfo.POSCode + (num + num4);
					addtouristByNoOfPax();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(transactionmode.ToUpper(), "EDIT", TextCompare: false) == 0)
					{
						newlyaddedBarcodes.Add("" + ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode + ModUtlVariables.gObjUserInfo.POSCode + (num + num4), num + num4);
					}
					num4++;
				}
				txtNoOfPassengers.Text = string.Empty;
				txtNoOfPassengers.Focus();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	public void addtouristByNoOfPax()
	{
		try
		{
			DataTable dataTable = (DataTable)grdVisitor.DataSource;
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[9] = txtBarCode.Text.Trim();
			dataRow[4] = txtCity.Text.Trim();
			dataRow[5] = txtEthnic.Text.Trim();
			dataRow[3] = cmbNationality.Text.Trim();
			dataRow[6] = txtProvince.Text.Trim();
			dataRow[2] = cmbVisitorType.Text.Trim();
			dataRow[1] = RuntimeHelpers.GetObjectValue(cmbVisitorType.SelectedValue);
			dataRow[7] = RuntimeHelpers.GetObjectValue(cmbAgeGroup.SelectedValue);
			dataRow[8] = cmbAgeGroup.Text.Trim();
			dataRow[10] = "Delete";
			dataTable.Rows.Add(dataRow);
			dataTable.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Retail Tourism Reports\\PrintBarcodeForTour.rpt");
			hashtable.Add("SelectedTourCode", txtTourcode.Text);
			hashtable.Add("POSCode", ModUtlVariables.gObjUserInfo.POSCode);
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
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

	private void btnRevertCompany_Click(object sender, EventArgs e)
	{
		txtCompany.Text = string.Empty;
		cmbCompanyCommision.SelectedValue = 0;
		grpLeader.Enabled = true;
		grpGuide.Enabled = true;
		grpDriver.Enabled = true;
		cmbTransportMode.SelectedValue = 0;
		txtVehicle.Text = string.Empty;
		txtVehicleDriver.Text = string.Empty;
		cmbVehicleCommission.SelectedValue = 0;
		txtCompany.Tag = null;
		grpTransport.Enabled = true;
	}

	private void btnRevertLeader_Click(object sender, EventArgs e)
	{
		chkFLTourLeader.Checked = false;
		txtLeader.Text = string.Empty;
		cmbLeaderCommission.SelectedValue = 0;
		txtLeader.Tag = null;
	}

	private void btnRevertGuide_Click(object sender, EventArgs e)
	{
		chkFLGuide.Checked = false;
		txtGuide.Text = string.Empty;
		cmbGuideCommission.SelectedValue = 0;
		txtGuide.Tag = null;
	}

	private void btnRevertDriver_Click(object sender, EventArgs e)
	{
		chkFLDriver.Checked = false;
		txtDriver.Text = string.Empty;
		cmbDriverCommission.SelectedValue = 0;
		txtDriver.Tag = null;
	}

	private void btnRevertVehicle_Click(object sender, EventArgs e)
	{
		txtVehicle.Text = string.Empty;
		txtVehicle.Tag = null;
		cmbTransportMode.SelectedValue = 0;
		txtVehicleDriver.Text = string.Empty;
		cmbVehicleCommission.SelectedValue = 0;
	}

	private void cmbNationality_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (cmbNationality.FindStringExact(cmbNationality.Text) < 0)
			{
				cmbNationality.SelectedIndex = 0;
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
