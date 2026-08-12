using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRptSTRDetail : Form, IGeneral
{
	public enum EnumGridSTR
	{
		MasterID,
		STRID,
		STRNo,
		STRStatus,
		STRName,
		IssueDate,
		STRTime,
		IssueBy,
		STRMode,
		RefNO,
		STRQty,
		STRQtyPack,
		STRCost,
		STRValue,
		DispatchQty,
		DispatchQtyPack,
		DispatchValue,
		ReceiveQty,
		ReceiveQtyPack,
		ReceiveValue,
		DispatchShop,
		DispatchDate,
		DispatchTime,
		DispatchStatus,
		DispatchBy,
		ReceiveShop,
		ReceiveDate,
		ReceiveTime,
		ReceiveStatus,
		ReceiveBy,
		DeliveryMedia,
		Comments,
		DispatchMedia,
		LogisticPartner,
		ConsignmentNo,
		Driver,
		VehicleNumber,
		NoOfBoxes,
		WeightofShipment
	}

	public enum EnumGridItems
	{
		ProductNo,
		ProductCode,
		ProductName,
		Color,
		Size,
		Cost,
		Retail,
		STRQty,
		STRQtyPack,
		STRCost,
		STRValue,
		DQty,
		DispatchQtyPack,
		DCost,
		DValue,
		NetDispatch,
		NetDispatchValue,
		RQty,
		ReceiveQtyPack,
		RCost,
		RValue,
		Carton,
		STRID
	}

	public enum EnumGridItemWise
	{
		STRNo,
		ProductNo,
		ProductCode,
		ProductName,
		Color,
		Size,
		Cost,
		Retail,
		STRQty,
		STRQtyPack,
		STRCost,
		STRValue,
		StrDate,
		STRTime,
		DispatchDate,
		DispatchTime,
		RecevieDate,
		ReceiveTime,
		DShop,
		DQty,
		DispatchQtyPack,
		DCost,
		DValue,
		NetDispatch,
		NetDispatchValue,
		RShop,
		RQty,
		ReceiveQtyPack,
		RCost,
		RValue,
		Carton,
		STRID,
		Comments,
		LogisticPartner,
		ConsignmentNo,
		Driver,
		VehicleNumber,
		NoOfBoxes,
		WeightofShipment
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("TabSTRDetail")]
	private TabControl _TabSTRDetail;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("UiCtrlReportTemplate")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("txtMasterSTRTo")]
	private TextBox _txtMasterSTRTo;

	[AccessedThroughProperty("txtMasterSTRFrom")]
	private TextBox _txtMasterSTRFrom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkAllDate")]
	private CheckBox _chkAllDate;

	[AccessedThroughProperty("chkAllSTR")]
	private CheckBox _chkAllSTR;

	[AccessedThroughProperty("grpFilterDateRange")]
	private GroupBox _grpFilterDateRange;

	[AccessedThroughProperty("optReceive")]
	private RadioButton _optReceive;

	[AccessedThroughProperty("optIssue")]
	private RadioButton _optIssue;

	[AccessedThroughProperty("optDispatch")]
	private RadioButton _optDispatch;

	[AccessedThroughProperty("grpShowValues")]
	private GroupBox _grpShowValues;

	[AccessedThroughProperty("optBothRC")]
	private RadioButton _optBothRC;

	[AccessedThroughProperty("optRetail")]
	private RadioButton _optRetail;

	[AccessedThroughProperty("optCost")]
	private RadioButton _optCost;

	[AccessedThroughProperty("lblSTRStatusFilter")]
	private Label _lblSTRStatusFilter;

	[AccessedThroughProperty("ddlSTRStatusFilter")]
	private ComboBox _ddlSTRStatusFilter;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("lstDispatchShopInfo")]
	private uiListControl _lstDispatchShopInfo;

	[AccessedThroughProperty("lstReceiveShopInfo")]
	private uiListControl _lstReceiveShopInfo;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("optSTRWise")]
	private RadioButton _optSTRWise;

	[AccessedThroughProperty("optItemWise")]
	private RadioButton _optItemWise;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnShowDetails")]
	private Button _btnShowDetails;

	[AccessedThroughProperty("grpSTRDetails")]
	private GroupBox _grpSTRDetails;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("lblDValue")]
	private Label _lblDValue;

	[AccessedThroughProperty("lblRQty")]
	private Label _lblRQty;

	[AccessedThroughProperty("lblDQty")]
	private Label _lblDQty;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblRValue")]
	private Label _lblRValue;

	[AccessedThroughProperty("ChkShowTime")]
	private CheckBox _ChkShowTime;

	[AccessedThroughProperty("ShowHidePack")]
	private CheckBox _ShowHidePack;

	private NameValueCollection mobjControlList;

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
			_btnCancel = value;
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
			_btnDelete = value;
		}
	}

	internal virtual TabControl TabSTRDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSTRDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSTRDetail = value;
		}
	}

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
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

	internal virtual TabPage TabPgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResult = value;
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
			_btnUpdate = value;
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
			_btnSave = value;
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
			_btnNew = value;
		}
	}

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate_SelectIndexChange;
			if (_UiCtrlReportTemplate != null)
			{
				_UiCtrlReportTemplate.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate = value;
			if (_UiCtrlReportTemplate != null)
			{
				_UiCtrlReportTemplate.SelectIndexChange += obj;
			}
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

	internal virtual TextBox txtMasterSTRTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMasterSTRTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMasterSTRFrom_KeyPress;
			if (_txtMasterSTRTo != null)
			{
				_txtMasterSTRTo.KeyPress -= value2;
			}
			_txtMasterSTRTo = value;
			if (_txtMasterSTRTo != null)
			{
				_txtMasterSTRTo.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtMasterSTRFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMasterSTRFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMasterSTRFrom_KeyPress;
			if (_txtMasterSTRFrom != null)
			{
				_txtMasterSTRFrom.KeyPress -= value2;
			}
			_txtMasterSTRFrom = value;
			if (_txtMasterSTRFrom != null)
			{
				_txtMasterSTRFrom.KeyPress += value2;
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

	internal virtual GroupBox grpShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopInfo = value;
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

	internal virtual CheckBox chkAllDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllDate_CheckedChanged;
			if (_chkAllDate != null)
			{
				_chkAllDate.CheckedChanged -= value2;
			}
			_chkAllDate = value;
			if (_chkAllDate != null)
			{
				_chkAllDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkAllSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllSTR_CheckedChanged;
			if (_chkAllSTR != null)
			{
				_chkAllSTR.CheckedChanged -= value2;
			}
			_chkAllSTR = value;
			if (_chkAllSTR != null)
			{
				_chkAllSTR.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpFilterDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFilterDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpFilterDateRange = value;
		}
	}

	internal virtual RadioButton optReceive
	{
		[DebuggerNonUserCode]
		get
		{
			return _optReceive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optReceive = value;
		}
	}

	internal virtual RadioButton optIssue
	{
		[DebuggerNonUserCode]
		get
		{
			return _optIssue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optIssue = value;
		}
	}

	internal virtual RadioButton optDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDispatch = value;
		}
	}

	internal virtual GroupBox grpShowValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShowValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShowValues = value;
		}
	}

	internal virtual RadioButton optBothRC
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBothRC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optBothRC = value;
		}
	}

	internal virtual RadioButton optRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRetail = value;
		}
	}

	internal virtual RadioButton optCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCost = value;
		}
	}

	internal virtual Label lblSTRStatusFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRStatusFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRStatusFilter = value;
		}
	}

	internal virtual ComboBox ddlSTRStatusFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSTRStatusFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlSTRStatusFilter = value;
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

	internal virtual uiListControl lstDispatchShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDispatchShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.OnRefreshEventHandler obj = lstDispatchShopInfo_OnRefresh;
			uiListControl.MagnifireEventHandler obj2 = lstDispatchShopInfo_Magnifire;
			if (_lstDispatchShopInfo != null)
			{
				_lstDispatchShopInfo.OnRefresh -= obj;
				_lstDispatchShopInfo.Magnifire -= obj2;
			}
			_lstDispatchShopInfo = value;
			if (_lstDispatchShopInfo != null)
			{
				_lstDispatchShopInfo.OnRefresh += obj;
				_lstDispatchShopInfo.Magnifire += obj2;
			}
		}
	}

	internal virtual uiListControl lstReceiveShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstReceiveShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.OnRefreshEventHandler obj = lstReceiveShopInfo_OnRefresh;
			uiListControl.MagnifireEventHandler obj2 = lstReceiveShopInfo_Magnifire;
			if (_lstReceiveShopInfo != null)
			{
				_lstReceiveShopInfo.OnRefresh -= obj;
				_lstReceiveShopInfo.Magnifire -= obj2;
			}
			_lstReceiveShopInfo = value;
			if (_lstReceiveShopInfo != null)
			{
				_lstReceiveShopInfo.OnRefresh += obj;
				_lstReceiveShopInfo.Magnifire += obj2;
			}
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
			_grdAllRecords = value;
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
			_chkProductGroup = value;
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

	internal virtual RadioButton optSTRWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSTRWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSTRWise = value;
		}
	}

	internal virtual RadioButton optItemWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _optItemWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optItemWise = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual Button btnShowDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnShowDetails = value;
		}
	}

	internal virtual GroupBox grpSTRDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSTRDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSTRDetails = value;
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

	internal virtual Label lblDValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDValue = value;
		}
	}

	internal virtual Label lblRQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRQty = value;
		}
	}

	internal virtual Label lblDQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDQty = value;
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

	internal virtual Label lblRValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRValue = value;
		}
	}

	internal virtual CheckBox ChkShowTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkShowTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkShowTime_CheckedChanged;
			if (_ChkShowTime != null)
			{
				_ChkShowTime.CheckedChanged -= value2;
			}
			_ChkShowTime = value;
			if (_ChkShowTime != null)
			{
				_ChkShowTime.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox ShowHidePack
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShowHidePack;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShowHidePack_CheckedChanged;
			if (_ShowHidePack != null)
			{
				_ShowHidePack.CheckedChanged -= value2;
			}
			_ShowHidePack = value;
			if (_ShowHidePack != null)
			{
				_ShowHidePack.CheckedChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmRptSTRDetail()
	{
		base.Activated += frmRptSTRDetail_Activated;
		base.KeyDown += frmRptSTRDetail_KeyDown;
		base.Load += frmRptSTRDetail_Load;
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
		this.Label2 = new System.Windows.Forms.Label();
		this.btnExit = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ShowHidePack = new System.Windows.Forms.CheckBox();
		this.ChkShowTime = new System.Windows.Forms.CheckBox();
		this.grpSTRDetails = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.lblDValue = new System.Windows.Forms.Label();
		this.lblRQty = new System.Windows.Forms.Label();
		this.lblDQty = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.lblRValue = new System.Windows.Forms.Label();
		this.btnShowDetails = new System.Windows.Forms.Button();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.TabSTRDetail = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.optSTRWise = new System.Windows.Forms.RadioButton();
		this.optItemWise = new System.Windows.Forms.RadioButton();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.lblSTRStatusFilter = new System.Windows.Forms.Label();
		this.ddlSTRStatusFilter = new System.Windows.Forms.ComboBox();
		this.grpShowValues = new System.Windows.Forms.GroupBox();
		this.optBothRC = new System.Windows.Forms.RadioButton();
		this.optRetail = new System.Windows.Forms.RadioButton();
		this.optCost = new System.Windows.Forms.RadioButton();
		this.grpFilterDateRange = new System.Windows.Forms.GroupBox();
		this.optReceive = new System.Windows.Forms.RadioButton();
		this.optIssue = new System.Windows.Forms.RadioButton();
		this.optDispatch = new System.Windows.Forms.RadioButton();
		this.chkAllSTR = new System.Windows.Forms.CheckBox();
		this.chkAllDate = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtMasterSTRTo = new System.Windows.Forms.TextBox();
		this.txtMasterSTRFrom = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate = new Candela.uiCtrlReportTemplate();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.lstReceiveShopInfo = new Candela.uiListControl();
		this.lstDispatchShopInfo = new Candela.uiListControl();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.GroupBox2.SuspendLayout();
		this.grpSTRDetails.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabSTRDetail.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.grpShowValues.SuspendLayout();
		this.grpFilterDateRange.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(6, 4);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(468, 24);
		label2.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "D-12 STR Detail Report";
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
		this.GroupBox2.Controls.Add(this.ShowHidePack);
		this.GroupBox2.Controls.Add(this.ChkShowTime);
		this.GroupBox2.Controls.Add(this.grpSTRDetails);
		this.GroupBox2.Controls.Add(this.btnShowDetails);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 485);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.ShowHidePack.AutoSize = true;
		System.Windows.Forms.CheckBox showHidePack = this.ShowHidePack;
		location = new System.Drawing.Point(194, 20);
		showHidePack.Location = location;
		this.ShowHidePack.Name = "ShowHidePack";
		System.Windows.Forms.CheckBox showHidePack2 = this.ShowHidePack;
		size = new System.Drawing.Size(100, 17);
		showHidePack2.Size = size;
		this.ShowHidePack.TabIndex = 17;
		this.ShowHidePack.Text = "Show Pack Qty";
		this.ShowHidePack.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox chkShowTime = this.ChkShowTime;
		location = new System.Drawing.Point(110, 19);
		chkShowTime.Location = location;
		this.ChkShowTime.Name = "ChkShowTime";
		System.Windows.Forms.CheckBox chkShowTime2 = this.ChkShowTime;
		size = new System.Drawing.Size(93, 18);
		chkShowTime2.Size = size;
		this.ChkShowTime.TabIndex = 16;
		this.ChkShowTime.Text = "Show Time";
		this.ChkShowTime.UseVisualStyleBackColor = true;
		this.grpSTRDetails.Controls.Add(this.Label5);
		this.grpSTRDetails.Controls.Add(this.lblDValue);
		this.grpSTRDetails.Controls.Add(this.lblRQty);
		this.grpSTRDetails.Controls.Add(this.lblDQty);
		this.grpSTRDetails.Controls.Add(this.Label6);
		this.grpSTRDetails.Controls.Add(this.Label8);
		this.grpSTRDetails.Controls.Add(this.Label4);
		this.grpSTRDetails.Controls.Add(this.lblRValue);
		System.Windows.Forms.GroupBox groupBox3 = this.grpSTRDetails;
		location = new System.Drawing.Point(16, 422);
		groupBox3.Location = location;
		this.grpSTRDetails.Name = "grpSTRDetails";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSTRDetails;
		size = new System.Drawing.Size(554, 57);
		groupBox4.Size = size;
		this.grpSTRDetails.TabIndex = 15;
		this.grpSTRDetails.TabStop = false;
		this.grpSTRDetails.Text = "STR Details";
		this.grpSTRDetails.Visible = false;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(306, 16);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(66, 13);
		label4.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Receive Qty";
		this.lblDValue.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblDValue;
		location = new System.Drawing.Point(138, 37);
		label5.Location = location;
		this.lblDValue.Name = "lblDValue";
		System.Windows.Forms.Label label6 = this.lblDValue;
		size = new System.Drawing.Size(42, 13);
		label6.Size = size;
		this.lblDValue.TabIndex = 13;
		this.lblDValue.Text = "DValue";
		this.lblDValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblRQty.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblRQty;
		location = new System.Drawing.Point(435, 16);
		label7.Location = location;
		this.lblRQty.Name = "lblRQty";
		System.Windows.Forms.Label label8 = this.lblRQty;
		size = new System.Drawing.Size(31, 13);
		label8.Size = size;
		this.lblRQty.TabIndex = 14;
		this.lblRQty.Text = "RQty";
		this.lblRQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblDQty.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblDQty;
		location = new System.Drawing.Point(138, 16);
		label9.Location = location;
		this.lblDQty.Name = "lblDQty";
		System.Windows.Forms.Label label10 = this.lblDQty;
		size = new System.Drawing.Size(31, 13);
		label10.Size = size;
		this.lblDQty.TabIndex = 12;
		this.lblDQty.Text = "DQty";
		this.lblDQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(306, 37);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(77, 13);
		label12.Size = size;
		this.Label6.TabIndex = 9;
		this.Label6.Text = "Receive Value";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label8;
		location = new System.Drawing.Point(20, 17);
		label13.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label14 = this.Label8;
		size = new System.Drawing.Size(68, 13);
		label14.Size = size;
		this.Label8.TabIndex = 11;
		this.Label8.Text = "Dispatch Qty";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(20, 38);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(79, 13);
		label16.Size = size;
		this.Label4.TabIndex = 7;
		this.Label4.Text = "Dispatch Value";
		this.lblRValue.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblRValue;
		location = new System.Drawing.Point(435, 37);
		label17.Location = location;
		this.lblRValue.Name = "lblRValue";
		System.Windows.Forms.Label label18 = this.lblRValue;
		size = new System.Drawing.Size(42, 13);
		label18.Size = size;
		this.lblRValue.TabIndex = 10;
		this.lblRValue.Text = "RValue";
		this.lblRValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.Button button3 = this.btnShowDetails;
		location = new System.Drawing.Point(896, 438);
		button3.Location = location;
		this.btnShowDetails.Name = "btnShowDetails";
		System.Windows.Forms.Button button4 = this.btnShowDetails;
		size = new System.Drawing.Size(109, 23);
		button4.Size = size;
		this.btnShowDetails.TabIndex = 6;
		this.btnShowDetails.Text = "Show STR Detail";
		this.btnShowDetails.UseVisualStyleBackColor = true;
		this.btnShowDetails.Visible = false;
		System.Windows.Forms.CheckBox checkBox = this.chkProductDetail;
		location = new System.Drawing.Point(6, 19);
		checkBox.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductDetail;
		size = new System.Drawing.Size(98, 18);
		checkBox2.Size = size;
		this.chkProductDetail.TabIndex = 5;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 47);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 439);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.TabSTRDetail.Controls.Add(this.TabPgCriteria);
		this.TabSTRDetail.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabSTRDetail = this.TabSTRDetail;
		location = new System.Drawing.Point(1, 37);
		tabSTRDetail.Location = location;
		System.Windows.Forms.TabControl tabSTRDetail2 = this.TabSTRDetail;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSTRDetail2.Margin = margin;
		this.TabSTRDetail.Name = "TabSTRDetail";
		System.Windows.Forms.TabControl tabSTRDetail3 = this.TabSTRDetail;
		location = new System.Drawing.Point(0, 0);
		tabSTRDetail3.Padding = location;
		this.TabSTRDetail.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSTRDetail4 = this.TabSTRDetail;
		size = new System.Drawing.Size(1028, 518);
		tabSTRDetail4.Size = size;
		this.TabSTRDetail.TabIndex = 1;
		this.TabPgCriteria.Controls.Add(this.chkProductGroup);
		this.TabPgCriteria.Controls.Add(this.GroupBox6);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 492);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductGroup;
		location = new System.Drawing.Point(663, 460);
		checkBox3.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox4.Size = size;
		this.chkProductGroup.TabIndex = 3;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.ctrlProductSelection);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(7, 111);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(767, 337);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 1;
		this.GroupBox6.TabStop = false;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.lstReceiveShopInfo);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(778, 225);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(235, 218);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstDispatchShopInfo);
		System.Windows.Forms.GroupBox groupBox9 = this.grpShopInfo;
		location = new System.Drawing.Point(778, 4);
		groupBox9.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox10 = this.grpShopInfo;
		size = new System.Drawing.Size(235, 215);
		groupBox10.Size = size;
		this.grpShopInfo.TabIndex = 2;
		this.grpShopInfo.TabStop = false;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox8);
		this.GroupBox3.Controls.Add(this.GroupBox7);
		this.GroupBox3.Controls.Add(this.grpShowValues);
		this.GroupBox3.Controls.Add(this.grpFilterDateRange);
		this.GroupBox3.Controls.Add(this.chkAllSTR);
		this.GroupBox3.Controls.Add(this.chkAllDate);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(6, 4);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(768, 103);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox8.Controls.Add(this.optSTRWise);
		this.GroupBox8.Controls.Add(this.optItemWise);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox8;
		location = new System.Drawing.Point(514, 57);
		groupBox13.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox8;
		size = new System.Drawing.Size(240, 39);
		groupBox14.Size = size;
		this.GroupBox8.TabIndex = 6;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Report Type";
		this.optSTRWise.AutoSize = true;
		this.optSTRWise.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optSTRWise;
		location = new System.Drawing.Point(17, 14);
		radioButton.Location = location;
		this.optSTRWise.Name = "optSTRWise";
		System.Windows.Forms.RadioButton radioButton2 = this.optSTRWise;
		size = new System.Drawing.Size(71, 17);
		radioButton2.Size = size;
		this.optSTRWise.TabIndex = 0;
		this.optSTRWise.TabStop = true;
		this.optSTRWise.Text = "STR wise";
		this.optSTRWise.UseVisualStyleBackColor = true;
		this.optItemWise.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optItemWise;
		location = new System.Drawing.Point(143, 14);
		radioButton3.Location = location;
		this.optItemWise.Name = "optItemWise";
		System.Windows.Forms.RadioButton radioButton4 = this.optItemWise;
		size = new System.Drawing.Size(69, 17);
		radioButton4.Size = size;
		this.optItemWise.TabIndex = 1;
		this.optItemWise.Text = "Item wise";
		this.optItemWise.UseVisualStyleBackColor = true;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.lblSTRStatusFilter);
		this.GroupBox7.Controls.Add(this.ddlSTRStatusFilter);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox7;
		location = new System.Drawing.Point(514, 10);
		groupBox15.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox7;
		size = new System.Drawing.Size(248, 45);
		groupBox16.Size = size;
		this.GroupBox7.TabIndex = 3;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.Label label19 = this.lblSTRStatusFilter;
		location = new System.Drawing.Point(6, 20);
		label19.Location = location;
		this.lblSTRStatusFilter.Name = "lblSTRStatusFilter";
		System.Windows.Forms.Label label20 = this.lblSTRStatusFilter;
		size = new System.Drawing.Size(66, 16);
		label20.Size = size;
		this.lblSTRStatusFilter.TabIndex = 0;
		this.lblSTRStatusFilter.Text = "STR Status";
		this.ddlSTRStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlSTRStatusFilter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlSTRStatusFilter;
		location = new System.Drawing.Point(72, 16);
		comboBox.Location = location;
		this.ddlSTRStatusFilter.Name = "ddlSTRStatusFilter";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlSTRStatusFilter;
		size = new System.Drawing.Size(169, 21);
		comboBox2.Size = size;
		this.ddlSTRStatusFilter.TabIndex = 1;
		this.ddlSTRStatusFilter.Tag = "IsRequired";
		this.grpShowValues.Controls.Add(this.optBothRC);
		this.grpShowValues.Controls.Add(this.optRetail);
		this.grpShowValues.Controls.Add(this.optCost);
		System.Windows.Forms.GroupBox groupBox17 = this.grpShowValues;
		location = new System.Drawing.Point(6, 57);
		groupBox17.Location = location;
		this.grpShowValues.Name = "grpShowValues";
		System.Windows.Forms.GroupBox groupBox18 = this.grpShowValues;
		size = new System.Drawing.Size(249, 39);
		groupBox18.Size = size;
		this.grpShowValues.TabIndex = 4;
		this.grpShowValues.TabStop = false;
		this.optBothRC.AutoSize = true;
		this.optBothRC.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optBothRC;
		location = new System.Drawing.Point(193, 13);
		radioButton5.Location = location;
		this.optBothRC.Name = "optBothRC";
		System.Windows.Forms.RadioButton radioButton6 = this.optBothRC;
		size = new System.Drawing.Size(47, 17);
		radioButton6.Size = size;
		this.optBothRC.TabIndex = 2;
		this.optBothRC.TabStop = true;
		this.optBothRC.Text = "Both";
		this.optBothRC.UseVisualStyleBackColor = true;
		this.optRetail.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optRetail;
		location = new System.Drawing.Point(9, 13);
		radioButton7.Location = location;
		this.optRetail.Name = "optRetail";
		System.Windows.Forms.RadioButton radioButton8 = this.optRetail;
		size = new System.Drawing.Size(79, 17);
		radioButton8.Size = size;
		this.optRetail.TabIndex = 0;
		this.optRetail.Text = "Retail Price";
		this.optRetail.UseVisualStyleBackColor = true;
		this.optCost.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optCost;
		location = new System.Drawing.Point(104, 13);
		radioButton9.Location = location;
		this.optCost.Name = "optCost";
		System.Windows.Forms.RadioButton radioButton10 = this.optCost;
		size = new System.Drawing.Size(73, 17);
		radioButton10.Size = size;
		this.optCost.TabIndex = 1;
		this.optCost.Text = "Cost Price";
		this.optCost.UseVisualStyleBackColor = true;
		this.grpFilterDateRange.Controls.Add(this.optReceive);
		this.grpFilterDateRange.Controls.Add(this.optIssue);
		this.grpFilterDateRange.Controls.Add(this.optDispatch);
		System.Windows.Forms.GroupBox groupBox19 = this.grpFilterDateRange;
		location = new System.Drawing.Point(268, 57);
		groupBox19.Location = location;
		this.grpFilterDateRange.Name = "grpFilterDateRange";
		System.Windows.Forms.GroupBox groupBox20 = this.grpFilterDateRange;
		size = new System.Drawing.Size(240, 39);
		groupBox20.Size = size;
		this.grpFilterDateRange.TabIndex = 5;
		this.grpFilterDateRange.TabStop = false;
		this.optReceive.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optReceive;
		location = new System.Drawing.Point(167, 13);
		radioButton11.Location = location;
		this.optReceive.Name = "optReceive";
		System.Windows.Forms.RadioButton radioButton12 = this.optReceive;
		size = new System.Drawing.Size(65, 17);
		radioButton12.Size = size;
		this.optReceive.TabIndex = 2;
		this.optReceive.Text = "Receive";
		this.optReceive.UseVisualStyleBackColor = true;
		this.optIssue.AutoSize = true;
		this.optIssue.Checked = true;
		System.Windows.Forms.RadioButton radioButton13 = this.optIssue;
		location = new System.Drawing.Point(12, 13);
		radioButton13.Location = location;
		this.optIssue.Name = "optIssue";
		System.Windows.Forms.RadioButton radioButton14 = this.optIssue;
		size = new System.Drawing.Size(50, 17);
		radioButton14.Size = size;
		this.optIssue.TabIndex = 0;
		this.optIssue.TabStop = true;
		this.optIssue.Text = "Issue";
		this.optIssue.UseVisualStyleBackColor = true;
		this.optDispatch.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optDispatch;
		location = new System.Drawing.Point(81, 13);
		radioButton15.Location = location;
		this.optDispatch.Name = "optDispatch";
		System.Windows.Forms.RadioButton radioButton16 = this.optDispatch;
		size = new System.Drawing.Size(67, 17);
		radioButton16.Size = size;
		this.optDispatch.TabIndex = 1;
		this.optDispatch.Text = "Dispatch";
		this.optDispatch.UseVisualStyleBackColor = true;
		this.chkAllSTR.Checked = true;
		this.chkAllSTR.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAllSTR;
		location = new System.Drawing.Point(278, 9);
		checkBox5.Location = location;
		this.chkAllSTR.Name = "chkAllSTR";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAllSTR;
		size = new System.Drawing.Size(113, 17);
		checkBox6.Size = size;
		this.chkAllSTR.TabIndex = 2;
		this.chkAllSTR.Text = "All STR Master";
		this.chkAllSTR.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkAllDate;
		location = new System.Drawing.Point(15, 8);
		checkBox7.Location = location;
		this.chkAllDate.Name = "chkAllDate";
		System.Windows.Forms.CheckBox checkBox8 = this.chkAllDate;
		size = new System.Drawing.Size(68, 17);
		checkBox8.Size = size;
		this.chkAllDate.TabIndex = 0;
		this.chkAllDate.Text = "All Dates";
		this.chkAllDate.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox4;
		location = new System.Drawing.Point(6, 10);
		groupBox21.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox4;
		size = new System.Drawing.Size(249, 45);
		groupBox22.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(144, 16);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label3;
		location = new System.Drawing.Point(117, 15);
		label21.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label22 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label22.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtMasterSTRTo);
		this.GroupBox5.Controls.Add(this.txtMasterSTRFrom);
		this.GroupBox5.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox5;
		location = new System.Drawing.Point(268, 10);
		groupBox23.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox5;
		size = new System.Drawing.Size(240, 45);
		groupBox24.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.txtMasterSTRTo.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtMasterSTRTo;
		location = new System.Drawing.Point(133, 16);
		textBox.Location = location;
		this.txtMasterSTRTo.Name = "txtMasterSTRTo";
		System.Windows.Forms.TextBox textBox2 = this.txtMasterSTRTo;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.txtMasterSTRTo.TabIndex = 2;
		this.txtMasterSTRFrom.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtMasterSTRFrom;
		location = new System.Drawing.Point(6, 16);
		textBox3.Location = location;
		this.txtMasterSTRFrom.Name = "txtMasterSTRFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtMasterSTRFrom;
		size = new System.Drawing.Size(100, 20);
		textBox4.Size = size;
		this.txtMasterSTRFrom.TabIndex = 0;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label1;
		location = new System.Drawing.Point(113, 15);
		label23.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label24 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label24.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		System.Windows.Forms.Button button13 = this.btnGenerateReport;
		location = new System.Drawing.Point(780, 449);
		button13.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button14 = this.btnGenerateReport;
		size = new System.Drawing.Size(234, 39);
		button14.Size = size;
		this.btnGenerateReport.TabIndex = 4;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 492);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 553);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1029, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1025, 33);
		panel5.Size = size;
		this.Panel2.TabIndex = 7;
		this.UiCtrlReportTemplate.AdvanceComments = "";
		this.UiCtrlReportTemplate.AdvanceQuery = "";
		this.UiCtrlReportTemplate.CategoryIDs = "";
		this.UiCtrlReportTemplate.Control = null;
		this.UiCtrlReportTemplate.EndDateTimePicker = null;
		this.UiCtrlReportTemplate.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate.FromDate = dateTime;
		this.UiCtrlReportTemplate.GroupIDs = "";
		this.UiCtrlReportTemplate.HashTable = null;
		this.UiCtrlReportTemplate.IsBasicReport = false;
		this.UiCtrlReportTemplate.LineItemIDs = "";
		Candela.uiCtrlReportTemplate obj = this.UiCtrlReportTemplate;
		location = new System.Drawing.Point(755, 35);
		obj.Location = location;
		this.UiCtrlReportTemplate.Name = "UiCtrlReportTemplate";
		this.UiCtrlReportTemplate.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate.ReportHeader = "";
		this.UiCtrlReportTemplate.ReportReference = "";
		this.UiCtrlReportTemplate.SalePersonIDs = "";
		this.UiCtrlReportTemplate.SalePersonList = null;
		this.UiCtrlReportTemplate.ShopIDs = "";
		this.UiCtrlReportTemplate.ShopList = null;
		Candela.uiCtrlReportTemplate obj2 = this.UiCtrlReportTemplate;
		size = new System.Drawing.Size(264, 22);
		obj2.Size = size;
		this.UiCtrlReportTemplate.StartDateTimePicker = null;
		this.UiCtrlReportTemplate.TabIndex = 6;
		this.UiCtrlReportTemplate.TemplateID = 0;
		this.UiCtrlReportTemplate.TemplateName = "";
		this.UiCtrlReportTemplate.ToDate = dateTime;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 312);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.lstReceiveShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstReceiveShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstReceiveShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstReceiveShopInfo.disableWhenChecked = false;
		this.lstReceiveShopInfo.FBREnabled = false;
		this.lstReceiveShopInfo.HeadingLabelName = null;
		this.lstReceiveShopInfo.HeadingText = "Receive Shop Info";
		Candela.uiListControl obj5 = this.lstReceiveShopInfo;
		location = new System.Drawing.Point(4, 9);
		obj5.Location = location;
		this.lstReceiveShopInfo.Name = "lstReceiveShopInfo";
		this.lstReceiveShopInfo.OnlyActiveShops = false;
		this.lstReceiveShopInfo.OnlyReplicatedShops = false;
		this.lstReceiveShopInfo.ShopOwnerID = null;
		this.lstReceiveShopInfo.ShowAddNewButton = false;
		this.lstReceiveShopInfo.ShowFilterButton = true;
		this.lstReceiveShopInfo.ShowInverse = true;
		this.lstReceiveShopInfo.ShowMagnifierButton = false;
		this.lstReceiveShopInfo.ShowNoCheck = false;
		this.lstReceiveShopInfo.ShowResetAllButton = false;
		this.lstReceiveShopInfo.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstReceiveShopInfo;
		size = new System.Drawing.Size(225, 199);
		obj6.Size = size;
		this.lstReceiveShopInfo.TabIndex = 0;
		this.lstReceiveShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstDispatchShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDispatchShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDispatchShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstDispatchShopInfo.disableWhenChecked = false;
		this.lstDispatchShopInfo.FBREnabled = false;
		this.lstDispatchShopInfo.HeadingLabelName = null;
		this.lstDispatchShopInfo.HeadingText = "Dispatch Shop Info";
		Candela.uiListControl obj7 = this.lstDispatchShopInfo;
		location = new System.Drawing.Point(4, 10);
		obj7.Location = location;
		this.lstDispatchShopInfo.Name = "lstDispatchShopInfo";
		this.lstDispatchShopInfo.OnlyActiveShops = false;
		this.lstDispatchShopInfo.OnlyReplicatedShops = false;
		this.lstDispatchShopInfo.ShopOwnerID = null;
		this.lstDispatchShopInfo.ShowAddNewButton = false;
		this.lstDispatchShopInfo.ShowFilterButton = true;
		this.lstDispatchShopInfo.ShowInverse = true;
		this.lstDispatchShopInfo.ShowMagnifierButton = false;
		this.lstDispatchShopInfo.ShowNoCheck = false;
		this.lstDispatchShopInfo.ShowResetAllButton = false;
		this.lstDispatchShopInfo.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstDispatchShopInfo;
		size = new System.Drawing.Size(225, 199);
		obj8.Size = size;
		this.lstDispatchShopInfo.TabIndex = 0;
		this.lstDispatchShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		Candela.uiCtrlGridBar obj9 = this.UiCtrlGridBar;
		location = new System.Drawing.Point(325, 14);
		obj9.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj10 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(680, 28);
		obj10.Size = size;
		this.UiCtrlGridBar.TabIndex = 1;
		this.UiCtrlGridBar.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 603);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.UiCtrlReportTemplate);
		this.Controls.Add(this.TabSTRDetail);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmRptSTRDetail";
		this.Text = "D-12 STR Detail Report";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpSTRDetails.ResumeLayout(false);
		this.grpSTRDetails.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabSTRDetail.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgCriteria.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.grpShowValues.ResumeLayout(false);
		this.grpShowValues.PerformLayout();
		this.grpFilterDateRange.ResumeLayout(false);
		this.grpFilterDateRange.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (optItemWise.Checked)
				{
					GridEXTable rootTable = grdAllRecords.RootTable;
					grdAllRecords.FilterMode = FilterMode.Automatic;
					grdAllRecords.FilterRowInfoText = "Search here....";
					rootTable.Columns[0].FormatString = "";
					rootTable.Columns[0].TextAlignment = TextAlignment.Near;
					rootTable.Columns[0].HeaderAlignment = TextAlignment.Near;
					rootTable.Columns[14].FormatString = "";
					rootTable.Columns[14].TextAlignment = TextAlignment.Near;
					rootTable.Columns[14].HeaderAlignment = TextAlignment.Near;
					rootTable.Columns[16].FormatString = "";
					rootTable.Columns[16].TextAlignment = TextAlignment.Near;
					rootTable.Columns[16].HeaderAlignment = TextAlignment.Near;
					rootTable.Columns[12].FormatString = "";
					rootTable.Columns[12].TextAlignment = TextAlignment.Near;
					rootTable.Columns[12].HeaderAlignment = TextAlignment.Near;
					rootTable.Columns[1].FormatString = "";
					rootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[6].TextAlignment = TextAlignment.Far;
					rootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					if (optCost.Checked | optBothRC.Checked)
					{
						if (ModUtlVariables.gObjUserInfo.IsCostUser)
						{
							rootTable.Columns[6].Visible = true;
							rootTable.Columns[10].Visible = true;
						}
						else
						{
							rootTable.Columns[6].Visible = false;
							rootTable.Columns[10].Visible = false;
						}
					}
					else
					{
						rootTable.Columns[6].Visible = false;
						rootTable.Columns[10].Visible = false;
					}
					rootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[7].TextAlignment = TextAlignment.Far;
					rootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
					if (optRetail.Checked | optBothRC.Checked)
					{
						rootTable.Columns[7].Visible = true;
					}
					else
					{
						rootTable.Columns[7].Visible = false;
					}
					rootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[8].TextAlignment = TextAlignment.Far;
					rootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[19].TextAlignment = TextAlignment.Far;
					rootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[20].TextAlignment = TextAlignment.Far;
					rootTable.Columns[20].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[21].TextAlignment = TextAlignment.Far;
					rootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
					if (optCost.Checked | optBothRC.Checked)
					{
						if (ModUtlVariables.gObjUserInfo.IsCostUser)
						{
							rootTable.Columns[21].Visible = true;
						}
						else
						{
							rootTable.Columns[21].Visible = false;
						}
					}
					else
					{
						rootTable.Columns[21].Visible = false;
					}
					rootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[22].TextAlignment = TextAlignment.Far;
					rootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
					if (optRetail.Checked | optBothRC.Checked)
					{
						rootTable.Columns[22].Visible = true;
					}
					else
					{
						rootTable.Columns[22].Visible = false;
					}
					rootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[26].TextAlignment = TextAlignment.Far;
					rootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[27].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[27].TextAlignment = TextAlignment.Far;
					rootTable.Columns[27].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[28].TextAlignment = TextAlignment.Far;
					rootTable.Columns[28].HeaderAlignment = TextAlignment.Far;
					if (optCost.Checked | optBothRC.Checked)
					{
						if (ModUtlVariables.gObjUserInfo.IsCostUser)
						{
							rootTable.Columns[28].Visible = true;
						}
						else
						{
							rootTable.Columns[28].Visible = false;
						}
					}
					else
					{
						rootTable.Columns[28].Visible = false;
					}
					rootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[29].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[29].TextAlignment = TextAlignment.Far;
					rootTable.Columns[29].HeaderAlignment = TextAlignment.Far;
					if (optRetail.Checked | optBothRC.Checked)
					{
						rootTable.Columns[29].Visible = true;
					}
					else
					{
						rootTable.Columns[29].Visible = false;
					}
					rootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[23].Visible = true;
					rootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[24].Visible = true;
					rootTable.Columns[31].FormatString = "";
					rootTable.Columns[31].Visible = false;
					rootTable.Columns[30].Visible = false;
					rootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[24].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[26].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[27].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[28].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[29].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[27].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[29].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[3].Visible = chkProductDetail.Checked;
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
					{
						rootTable.Columns[5].Visible = chkProductDetail.Checked;
						rootTable.Columns[4].Visible = chkProductDetail.Checked;
					}
					else
					{
						rootTable.Columns[5].Visible = false;
						rootTable.Columns[4].Visible = false;
					}
					rootTable.Columns[13].Visible = ChkShowTime.Checked;
					rootTable.Columns[13].FormatString = "";
					rootTable.Columns[13].TextAlignment = TextAlignment.Far;
					rootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[15].Visible = ChkShowTime.Checked;
					rootTable.Columns[15].FormatString = "";
					rootTable.Columns[15].TextAlignment = TextAlignment.Far;
					rootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[17].Visible = ChkShowTime.Checked;
					rootTable.Columns[17].FormatString = "";
					rootTable.Columns[17].TextAlignment = TextAlignment.Far;
					rootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
					rootTable = null;
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						grdAllRecords.RootTable.Groups.Clear();
						string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
						int num = array.Length - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 <= num4)
							{
								GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num2].ToString()]);
								gridEXGroup.GroupPrefix = string.Empty;
								grdAllRecords.RootTable.Groups.Add(gridEXGroup);
								grdAllRecords.RootTable.Columns[array[num2].ToString()].HideWhenGrouped = InheritableBoolean.True;
								num2++;
								continue;
							}
							break;
						}
					}
					else
					{
						grdAllRecords.RootTable.Groups.Clear();
					}
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
					return;
				}
				GridEXTable rootTable2 = grdAllRecords.RootTable;
				rootTable2.Columns[0].FormatString = "";
				rootTable2.Columns[0].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[0].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[1].FormatString = "";
				rootTable2.Columns[1].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[1].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[1].Visible = false;
				rootTable2.Columns[2].FormatString = "";
				rootTable2.Columns[2].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[2].HeaderAlignment = TextAlignment.Near;
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Production_Module"), "f"), "True", TextCompare: false) == 0, true, false));
				rootTable2.Columns[4].Caption = "Customer #";
				rootTable2.Columns[4].Visible = Conversions.ToBoolean(objectValue);
				rootTable2.Columns[10].FormatString = "";
				rootTable2.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[10].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[10].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[10].Visible = true;
				rootTable2.Columns[11].FormatString = "";
				rootTable2.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[11].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[11].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[12].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[12].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[13].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[13].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[32].Visible = false;
				rootTable2.Columns[14].FormatString = "";
				rootTable2.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[14].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[14].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[14].Visible = true;
				rootTable2.Columns[15].FormatString = "";
				rootTable2.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[15].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[15].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[15].Visible = true;
				rootTable2.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[16].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[16].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[16].Visible = true;
				rootTable2.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[17].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[17].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[17].Visible = true;
				rootTable2.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[18].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[18].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[18].Visible = true;
				rootTable2.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[19].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[19].HeaderAlignment = TextAlignment.Near;
				rootTable2.Columns[19].Visible = true;
				if (optCost.Checked | optBothRC.Checked)
				{
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						rootTable2.Columns[12].Visible = true;
					}
					else
					{
						rootTable2.Columns[12].Visible = false;
					}
				}
				else
				{
					rootTable2.Columns[12].Visible = false;
				}
				rootTable2.Columns[6].Visible = ChkShowTime.Checked;
				rootTable2.Columns[6].FormatString = "";
				rootTable2.Columns[6].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[6].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[22].Visible = ChkShowTime.Checked;
				rootTable2.Columns[22].FormatString = "";
				rootTable2.Columns[22].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[22].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[27].Visible = ChkShowTime.Checked;
				rootTable2.Columns[27].FormatString = "";
				rootTable2.Columns[27].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[27].HeaderAlignment = TextAlignment.Far;
				rootTable2 = null;
				GridEXTable gridEXTable = grdAllRecords.RootTable.ChildTables[0];
				gridEXTable.Columns[0].FormatString = "";
				gridEXTable.Columns[0].Visible = false;
				gridEXTable.Columns[22].Visible = false;
				gridEXTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[5].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (optCost.Checked | optBothRC.Checked)
				{
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						gridEXTable.Columns[5].Visible = true;
						gridEXTable.Columns[9].Visible = true;
					}
					else
					{
						gridEXTable.Columns[5].Visible = false;
						gridEXTable.Columns[9].Visible = false;
					}
				}
				else
				{
					gridEXTable.Columns[5].Visible = false;
					gridEXTable.Columns[9].Visible = false;
				}
				gridEXTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[6].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				if (optRetail.Checked | optBothRC.Checked)
				{
					gridEXTable.Columns[6].Visible = true;
				}
				else
				{
					gridEXTable.Columns[6].Visible = false;
				}
				gridEXTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[7].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[7].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[11].TextAlignment = TextAlignment.Near;
				gridEXTable.Columns[11].HeaderAlignment = TextAlignment.Near;
				gridEXTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[11].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[11].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[12].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[12].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[13].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[13].HeaderAlignment = TextAlignment.Far;
				if (optCost.Checked | optBothRC.Checked)
				{
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						gridEXTable.Columns[13].Visible = true;
					}
					else
					{
						gridEXTable.Columns[13].Visible = false;
					}
				}
				else
				{
					gridEXTable.Columns[13].Visible = false;
				}
				gridEXTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[14].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[14].HeaderAlignment = TextAlignment.Far;
				if (optRetail.Checked | optBothRC.Checked)
				{
					gridEXTable.Columns[14].Visible = true;
				}
				else
				{
					gridEXTable.Columns[14].Visible = false;
				}
				gridEXTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[17].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[17].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[18].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[18].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[19].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[19].HeaderAlignment = TextAlignment.Far;
				if (optCost.Checked | optBothRC.Checked)
				{
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						gridEXTable.Columns[19].Visible = true;
					}
					else
					{
						gridEXTable.Columns[19].Visible = false;
					}
				}
				else
				{
					gridEXTable.Columns[19].Visible = false;
				}
				gridEXTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[20].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[20].HeaderAlignment = TextAlignment.Far;
				if (optRetail.Checked | optBothRC.Checked)
				{
					gridEXTable.Columns[20].Visible = true;
				}
				else
				{
					gridEXTable.Columns[20].Visible = false;
				}
				gridEXTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[15].Visible = true;
				gridEXTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[16].Visible = true;
				gridEXTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[2].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					gridEXTable.Columns[4].Visible = chkProductDetail.Checked;
					gridEXTable.Columns[3].Visible = chkProductDetail.Checked;
				}
				else
				{
					gridEXTable.Columns[4].Visible = false;
					gridEXTable.Columns[3].Visible = false;
				}
				gridEXTable = null;
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array2 = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num5 = array2.Length - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.ChildTables[0].Columns[array2[num6].ToString()]);
							gridEXGroup2.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.ChildTables[0].Groups.Add(gridEXGroup2);
							grdAllRecords.RootTable.ChildTables[0].Columns[array2[num6].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.ChildTables[0].Groups.Clear();
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar.btnExport.Enabled = false;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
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
		try
		{
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.Focus();
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				if (ctrlProductSelection.lstLineItems.ListItem.Items.Count > 0)
				{
					ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
				}
				result = false;
				return result;
			}
			if (lstDispatchShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstDispatchShopInfo.ListItem.Focus();
				if (lstDispatchShopInfo.ListItem.Items.Count > 0)
				{
					lstDispatchShopInfo.ListItem.SelectedIndex = 0;
				}
				result = false;
				return result;
			}
			if (lstReceiveShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstReceiveShopInfo.ListItem.Focus();
				if (lstReceiveShopInfo.ListItem.Items.Count > 0)
				{
					lstReceiveShopInfo.ListItem.SelectedIndex = 0;
				}
				result = false;
				return result;
			}
			if (!chkAllDate.Checked & (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateLessEqlFromDate"));
				dtpFromDate.Focus();
				result = false;
				return result;
			}
			if (!chkAllSTR.Checked)
			{
				if ((Operators.CompareString(txtMasterSTRFrom.Text, string.Empty, TextCompare: false) == 0) & (Operators.CompareString(txtMasterSTRTo.Text, string.Empty, TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					txtMasterSTRFrom.Focus();
					result = false;
					return result;
				}
				if ((Operators.CompareString(txtMasterSTRFrom.Text, string.Empty, TextCompare: false) != 0 && Conversion.Val(txtMasterSTRTo.Text) < Conversion.Val(txtMasterSTRFrom.Text)) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRFromNoMustBeGrtThnToNo"));
					txtMasterSTRFrom.Focus();
					result = false;
					return result;
				}
				if ((Operators.CompareString(txtMasterSTRFrom.Text, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(txtMasterSTRTo.Text, string.Empty, TextCompare: false) == 0))
				{
					txtMasterSTRTo.Text = txtMasterSTRFrom.Text;
				}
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

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void chkAllDate_CheckedChanged(object sender, EventArgs e)
	{
		dtpFromDate.Enabled = !chkAllDate.Checked;
		dtpToDate.Enabled = !chkAllDate.Checked;
	}

	private void chkAllSTR_CheckedChanged(object sender, EventArgs e)
	{
		txtMasterSTRFrom.Enabled = !chkAllSTR.Checked;
		txtMasterSTRTo.Enabled = !chkAllSTR.Checked;
		txtMasterSTRFrom.Text = string.Empty;
		txtMasterSTRTo.Text = string.Empty;
	}

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount <= 0)
			{
				return;
			}
			if (optItemWise.Checked)
			{
				grdAllRecords.RootTable.Columns[3].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[5].Visible = chkProductDetail.Checked;
					grdAllRecords.RootTable.Columns[4].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
					grdAllRecords.RootTable.Columns[4].Visible = false;
				}
			}
			else
			{
				grdAllRecords.RootTable.ChildTables[0].Columns[2].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[4].Visible = chkProductDetail.Checked;
					grdAllRecords.RootTable.ChildTables[0].Columns[3].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[4].Visible = false;
					grdAllRecords.RootTable.ChildTables[0].Columns[3].Visible = false;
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

	private void frmRptSTRDetail_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmRptSTRDetail_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.KeyCode == Keys.F2)
			{
				UiCtrlReportTemplate.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmRptSTRDetail_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
			dataTable.Rows.RemoveAt(0);
			DataColumn dataColumn = new DataColumn("Shop", typeof(string));
			dataColumn.Expression = "'[' + [Shop Code] + ']  ' + [Shop Name]";
			dataTable.Columns.Add(dataColumn);
			lstDispatchShopInfo.ListItem.DataSource = null;
			lstDispatchShopInfo.ListItem.DisplayMember = "Shop";
			lstDispatchShopInfo.ListItem.ValueMember = "Shop ID";
			lstDispatchShopInfo.ListItem.DataSource = dataTable;
			uiListControl uiListControl2 = lstDispatchShopInfo;
			uiListControl2.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			uiListControl2.ShowInverse = true;
			uiListControl2.ShowSelectall = true;
			uiListControl2.ShowAddNewButton = false;
			uiListControl2.ShowMagnifierButton = true;
			uiListControl2.ShowResetAllButton = true;
			uiListControl2 = null;
			DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
			dataTable2.Rows.RemoveAt(0);
			DataColumn dataColumn2 = new DataColumn("Shop", typeof(string));
			dataColumn2.Expression = "'[' + [Shop Code] + ']  ' + [Shop Name]";
			dataTable2.Columns.Add(dataColumn2);
			lstReceiveShopInfo.ListItem.DataSource = null;
			lstReceiveShopInfo.ListItem.DisplayMember = "Shop";
			lstReceiveShopInfo.ListItem.ValueMember = "Shop ID";
			lstReceiveShopInfo.ListItem.DataSource = dataTable2;
			uiListControl uiListControl3 = lstReceiveShopInfo;
			uiListControl3.ShowMagnifierButton = true;
			uiListControl3.ShowSelectall = true;
			uiListControl3.ShowResetAllButton = true;
			uiListControl3.ShowInverse = true;
			uiListControl3.ShowAddNewButton = false;
			uiListControl3 = null;
			procFillStatus();
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate.Form = this;
			UiCtrlReportTemplate.ConfigureControl();
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				optCost.Visible = false;
				optBothRC.Visible = false;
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

	private void txtMasterSTRFrom_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!(Versioned.IsNumeric(e.KeyChar) | (Strings.Asc(e.KeyChar) == 8)))
		{
			e.Handled = true;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			procShowResult();
			grpSTRDetails.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void procFillStatus()
	{
		try
		{
			STRProcessDAL sTRProcessDAL = new STRProcessDAL();
			string strWhereClause = " WHERE Group_Type = 'Admin' ORDER BY sort_order, field_name ";
			DataTable statusList = sTRProcessDAL.GetStatusList(strWhereClause);
			DataRow dataRow = statusList.NewRow();
			dataRow["STRStatus_id"] = 0;
			dataRow["field_name"] = ModUtlVariables.gstrComboZeroIndexString;
			statusList.Rows.InsertAt(dataRow, 0);
			ddlSTRStatusFilter.ValueMember = "STRStatus_id";
			ddlSTRStatusFilter.DisplayMember = "field_name";
			ddlSTRStatusFilter.DataSource = statusList;
			ddlSTRStatusFilter.SelectedIndex = 1;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void procShowResult()
	{
		try
		{
			ShowHidePack.Checked = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			if (chkProductGroup.Checked)
			{
				frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
				frmAttributeSelection2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
				frmAttributeSelection2.ShowDialog();
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = "";
			}
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			if (optSTRWise.Checked)
			{
				stringBuilder.AppendLine("select  [Master STR #],[STR ID],[STR #],[STR Status],Case when (CHARINDEX(',',Q1.str_name) > 0) then SUBSTRING(Q1.str_name,0,CHARINDEX(',',Q1.str_name,0)) else Q1.str_name  End As str_name,[Issue Date],RIGHT(Convert(VARCHAR(20), issue_date,0) ,8) [Issue_Time],[Issue By],[STR Mode],[Ref #], [STR Qty], [STR Qty (Pack)] ,[STR Cost],[STR Value],[Dispatch Qty],[Dispatch Qty (Pack)],[Dispatch Value],[Receive Qty],[Receive Qty (Pack)],[Receive Value] ,[Dispatch Shop] ");
				stringBuilder.AppendLine(",[Dispatch Date],RIGHT(Convert(VARCHAR(20), Dispatch_Time,0) ,8) [Dispatch_Time],[Dispatch Status],[Dispatch By],[Receive Shop],[Receive Date],RIGHT(Convert(VARCHAR(20), Receive_Time,0) ,8)  [Receive_Time],[Receive Status],[Received By],[Delivery Media] ,[Comments],[Dispatch Media]  ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("STRLogistics").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(", [Logistic Partner],[Consignment No.],[Driver] ,[Vehicle No.] , [No. Of Boxes], [Weight]");
				}
				stringBuilder.AppendLine("from ( SELECT DISTINCT tblSTRs.str_master_id [Master STR #],tblSTRs.str_id [STR ID],tblSTRs.str_number [STR #],tblSTRs.str_status [STR Status],tblSTRs.issue_date [Issue Date],tblSecurityUser.User_name [Issue By],");
				stringBuilder.AppendLine("tblSTRs.str_mode [STR Mode],tblSTRs.Ref_No [Ref #],tblDefShops.shop_name [Dispatch Shop],tblSTRs.dispatch_date [Dispatch Date],tblSTRs.dispatch_status [Dispatch Status],");
				stringBuilder.AppendLine("DispatchUser.User_name [Dispatch By],ReceiveShop.shop_name [Receive Shop],tblSTRs.receive_date [Receive Date],tblSTRs.receive_status [Receive Status],ReceiveUser.User_name [Received By],");
				stringBuilder.AppendLine(global::Utility.Utility.gstrInputLanguage + " [Delivery Media] ,tblSTRs.comments [Comments],tblSTRs.Dispatch_Delivery_Media [Dispatch Media],issue_date,Dispatch_Time,Receive_Time");
				stringBuilder.AppendLine(" ,tblSTRMaster.str_name ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("STRLogistics").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" ,tblLogisticPartner.CompanyName as [Logistic Partner], tblSTRS.ConsignmentNo as [Consignment No.],tblSTRS.DriverName as [Driver] ,tblSTRS.VehicleNumber as [Vehicle No.] ,tblSTRS.NoOfBoxes as [No. Of Boxes], tblSTRS.WeightofShipment as [Weight] ");
				}
				Application.DoEvents();
				stringBuilder.AppendLine("FROM tblSTRs  ");
				stringBuilder.AppendLine(" inner join tblSTRMaster ON tblSTRs.str_master_id = tblSTRMaster.str_master_id ");
				stringBuilder.AppendLine(" INNER JOIN tblDefShops ON tblSTRs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN tblDefShops AS ReceiveShop ON tblSTRs.receive_shop_id = ReceiveShop.shop_id ");
				stringBuilder.AppendLine("LEFT OUTER JOIN tblSecurityUser AS ReceiveUser ON tblSTRs.receive_user_id = ReceiveUser.User_id LEFT OUTER JOIN TblSecurityUser AS DispatchUser ON tblSTRs.dispatch_user_id = DispatchUser.User_id LEFT OUTER JOIN ");
				stringBuilder.AppendLine("tblSecurityUser ON tblSTRs.issue_user_id = TblSecurityUser.User_id LEFT OUTER JOIN cboTableCollection ON tblSTRs.delivery_media = dbo.cboTableCollection.CboID ");
				stringBuilder.AppendLine("INNER JOIN tblSTRItems ON tblSTRItems.str_id = tblSTRs.str_id INNER JOIN tblProductItem ON tblSTRItems.Product_Item_ID = tblProductItem.Product_Item_ID ");
				stringBuilder.AppendLine("INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("STRLogistics").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("Left outer JOIN tblLogisticPartner ON tblLogisticPartner.LogisticPartnerID = tblSTRs.LogisticPartnerID ");
				}
				Application.DoEvents();
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("WHERE (cboTableCollection.cboTableName = N'cboDeliveryMedia') And (", Interaction.IIf(ddlSTRStatusFilter.SelectedIndex == 0, " tblStrs.str_status <> '' ", " tblStrs.str_status='" + ddlSTRStatusFilter.Text + "'")), ")")));
				stringBuilder.AppendLine("And " + ctrlProductSelection.WhereString);
				stringBuilder.Replace("AND tblDefProductPrice.end_date Is Null", " ");
				Application.DoEvents();
				if (!chkAllDate.Checked)
				{
					if (optReceive.Checked)
					{
						stringBuilder.AppendLine(" And tblSTRs.receive_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
					}
					else if (optDispatch.Checked)
					{
						stringBuilder.AppendLine(" And tblSTRs.dispatch_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
					}
					else if (optIssue.Checked)
					{
						stringBuilder.AppendLine(" And tblSTRs.issue_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "'");
					}
				}
				Application.DoEvents();
				stringBuilder.AppendLine(" And tblSTRs.dispatch_shop_id IN (" + lstDispatchShopInfo.SelectedIDs + ")");
				stringBuilder.AppendLine(" And tblSTRs.receive_shop_id IN (" + lstReceiveShopInfo.SelectedIDs + ")");
				Application.DoEvents();
				if (!chkAllSTR.Checked)
				{
					stringBuilder.AppendLine(" And tblSTRs.str_master_id Between '" + txtMasterSTRFrom.Text.Trim() + "' And '" + txtMasterSTRTo.Text.Trim() + "'");
				}
				stringBuilder.AppendLine(" ) as Q1 inner join ( ");
				stringBuilder.AppendLine(" select str_id, sum(isnull(str_quantity,0)) as [STR Qty], sum(str_quantity/Case when tblDefProducts.Pur_Con_factor = 0 Then 1 else isnull(tblDefProducts.Pur_Con_factor,1) end) as [STR Qty (Pack)] ,sum(isnull(tblSTRItems.str_quantity,0) * isnull(tblSTRItems.cost_price,0))[STR Cost], sum(isnull(tblSTRItems.str_quantity,0) * isnull(tblSTRItems.product_price,0) )[STR Value], ");
				stringBuilder.AppendLine("sum(Net_Dispatch_qty) as [Dispatch Qty],sum(Net_Dispatch_qty/Case when tblDefProducts.Pur_Con_factor = 0 Then 1 else isnull(tblDefProducts.Pur_Con_factor,1) end) as [Dispatch Qty (Pack)],sum(receive_quantity) as [Receive Qty],sum(receive_quantity/Case when tblDefProducts.Pur_Con_factor = 0 Then 1 else isnull(tblDefProducts.Pur_Con_factor,1) end) as [Receive Qty (Pack)],sum(tblSTRItems.receive_quantity*tblSTRItems.product_price) ");
				stringBuilder.AppendLine(" as [Receive Value],sum(tblSTRItems.Net_dispatch_qty*tblSTRItems.product_price) as [Dispatch Value] from tblstritems inner join tblProductItem ");
				stringBuilder.AppendLine(" on tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID ");
				stringBuilder.AppendLine("inner join tblDefProducts on tblProductItem.Product_ID = tblDefProducts.product_id ");
				stringBuilder.AppendLine(" group by str_id ) as Q2  on Q1.[STR ID]=Q2.str_id");
				stringBuilder.AppendLine(" order By Q1.[Master STR #]");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
				grdAllRecords.DataSource = null;
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("SELECT tblDefProducts.Product_number [Product No],tblProductItem.Product_Item_ID [Product Item ID],");
				stringBuilder.AppendLine(" case when tbldeflineitems.isassortmentenabled=1 then tbldefProducts.Product_code +'-'+ tbldefsizes.field_code +'-'+ tbldefcombinItions.field_code else tbldefProducts.Product_code end as [Product Code], ");
				stringBuilder.AppendLine("tblDefProducts.item_name [Product Name],tblDefCombinitions.field_name Color,tblDefSizes.field_name Size,");
				stringBuilder.AppendLine("tblSTRItems.cost_price [Cost Price],tblSTRItems.product_price [Retail Price],tblSTRItems.str_quantity [STR Qty],Case When tblDefProducts.Pur_Con_factor = 0 Then tblSTRItems.str_quantity/1 Else tblSTRItems.str_quantity/tblDefProducts.Pur_Con_factor End as [STR Qty (Pack)], ");
				stringBuilder.AppendLine("isnull(tblSTRItems.str_quantity,0) * isnull(tblSTRItems.cost_price,0) [STR Cost],isnull(tblSTRItems.str_quantity,0) * isnull(tblSTRItems.product_price,0) [STR Value],");
				stringBuilder.AppendLine("tblSTRItems.dispatch_quantity [Dispatch Qty],Case when tblDefProducts.Pur_Con_factor = 0 Then tblSTRItems.dispatch_quantity/1 Else tblSTRItems.dispatch_quantity/tblDefProducts.Pur_Con_factor End as [Dispatch Qty (Pack)],tblSTRItems.dispatch_quantity*tblSTRItems.cost_price [Dispatch Cost],");
				stringBuilder.AppendLine("tblSTRItems.dispatch_quantity*tblSTRItems.product_price [Dispatch Value],tblSTRItems.Net_Dispatch_qty [Net Dispatch Qty],tblSTRItems.Net_Dispatch_Qty*tblSTRItems.product_price [Net Dispatch Value],");
				stringBuilder.AppendLine("tblSTRItems.receive_quantity [Receive Qty],Case when tblDefProducts.Pur_Con_factor = 0 Then tblSTRItems.receive_quantity/1 Else tblSTRItems.receive_quantity/tblDefProducts.Pur_Con_factor End as [Receive Qty (Pack)],tblSTRItems.receive_quantity*tblSTRItems.cost_price [Receive Cost],");
				stringBuilder.AppendLine("tblSTRItems.receive_quantity*tblSTRItems.product_price [Receive Value],tblSTRItems.carton_no [Carton No] ,tblSTRs.str_id [STRD ID]");
				Application.DoEvents();
				stringBuilder.AppendLine("FROM tblSTRItems INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON ");
				stringBuilder.AppendLine("tblSTRItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblSTRs ON tblSTRItems.str_id = tblSTRs.str_id");
				stringBuilder.AppendLine("INNER JOIN tbldeflineitems ON tblDefProducts.line_item_id = tbldeflineitems.line_item_id");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("WHERE (", Interaction.IIf(ddlSTRStatusFilter.SelectedIndex == 0, " tblStrs.str_status <> '' ", " tblStrs.str_status='" + ddlSTRStatusFilter.Text + "'")), ") ")));
				stringBuilder.AppendLine("And " + ctrlProductSelection.WhereString);
				stringBuilder.Replace("AND tblDefProductPrice.end_date Is Null", " ");
				Application.DoEvents();
				if (!chkAllDate.Checked)
				{
					if (optReceive.Checked)
					{
						stringBuilder.AppendLine(" And tblSTRs.receive_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
					}
					else if (optDispatch.Checked)
					{
						stringBuilder.AppendLine(" And tblSTRs.dispatch_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
					}
					else if (optIssue.Checked)
					{
						stringBuilder.AppendLine(" And tblSTRs.issue_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "'");
					}
				}
				Application.DoEvents();
				stringBuilder.AppendLine(" And tblSTRs.dispatch_shop_id IN (" + lstDispatchShopInfo.SelectedIDs + ")");
				stringBuilder.AppendLine(" And tblSTRs.receive_shop_id IN (" + lstReceiveShopInfo.SelectedIDs + ")");
				Application.DoEvents();
				if (!chkAllSTR.Checked)
				{
					stringBuilder.AppendLine(" And tblSTRs.str_master_id Between '" + txtMasterSTRFrom.Text.Trim() + "' And '" + txtMasterSTRTo.Text.Trim() + "'");
				}
				DataTable dataTable2 = new DALReports().GetDataTable(stringBuilder.ToString());
				Application.DoEvents();
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable2 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable2, "Product Item ID", ModUtlVariables.gstrSelectedAttribute);
					dataTable2.Columns.Remove("Product Item ID");
				}
				else
				{
					dataTable2.Columns.Remove("Product Item ID");
				}
				DataSet dataSet = new DataSet("STRDetailDataSet");
				dataSet.Tables.Add(dataTable);
				dataTable.TableName = "STR";
				dataSet.Tables.Add(dataTable2);
				dataTable2.TableName = "STR Detail";
				DataColumn parentColumn = dataTable.Columns["STR ID"];
				DataColumn childColumn = dataTable2.Columns["STRD ID"];
				Application.DoEvents();
				dataSet.Relations.Add("STR Detail", parentColumn, childColumn, createConstraints: false);
				grdAllRecords.DataSource = dataSet;
				grdAllRecords.DataMember = dataSet.Tables[0].TableName;
				Application.DoEvents();
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				if (dataTable == null)
				{
					return;
				}
				if (dataTable.Rows.Count > 0)
				{
					TabSTRDetail.SelectTab(TabPgResult);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
					Application.DoEvents();
					foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
					{
						if ((Operators.CompareString(column.Key, "STR Qty (Pack)", TextCompare: false) == 0 || Operators.CompareString(column.Key, "Dispatch Qty (Pack)", TextCompare: false) == 0 || Operators.CompareString(column.Key, "Receive Qty (Pack)", TextCompare: false) == 0) ? true : false)
						{
							column.Visible = false;
						}
					}
					if (!chkAllDate.Checked)
					{
						UiCtrlGridBar.txtGridTitle.Text = string.Format("STR Detail Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					}
					else
					{
						UiCtrlGridBar.txtGridTitle.Text = "STR Detail Report";
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
				return;
			}
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT tblStrs.str_Number [STR #],  tblDefProducts.Product_number [Product No],tblProductItem.Product_Item_ID ,");
			stringBuilder.AppendLine(" case when tbldeflineitems.isassortmentenabled=1 then tbldefProducts.Product_code +'-'+ tbldefsizes.field_code +'-'+ tbldefcombinItions.field_code else tbldefProducts.Product_code end as [Product Code], ");
			stringBuilder.AppendLine("tblDefProducts.item_name [Product Name],tblDefCombinitions.field_name Color,tblDefSizes.field_name Size,");
			stringBuilder.AppendLine("tblSTRItems.cost_price [Cost Price],tblSTRItems.product_price [Retail Price],tblSTRItems.str_quantity [STR Qty],Case When tblDefProducts.Pur_Con_factor = 0 Then tblStrItems.str_quantity/1 Else tblStrItems.str_quantity/tblDefProducts.Pur_Con_factor End as [STR Qty (Pack)],");
			stringBuilder.AppendLine("isnull(tblSTRItems.str_quantity,0) * isnull(tblSTRItems.cost_price,0) [STR Cost], isnull(tblSTRItems.str_quantity,0) * isnull(tblSTRItems.product_price,0) [STR Value],");
			stringBuilder.AppendLine("tblStrs.issue_date [STR Date],RIGHT(Convert(VARCHAR(20), issue_date,0) ,8) [STR_Time],tblStrs.dispatch_date [Dispatch Date],RIGHT(Convert(VARCHAR(20), Dispatch_Time,0) ,8) [Dispatch_Time],tblStrs.receive_date [Receive Date],RIGHT(Convert(VARCHAR(20), Receive_Time,0) ,8) [Receive_Time],");
			stringBuilder.AppendLine("tblDefShops.shop_name [Dispatch Shop], tblSTRItems.dispatch_quantity [Dispatch Qty],Case when tblDefProducts.Pur_Con_factor = 0 Then tblSTRItems.dispatch_quantity/1 Else tblSTRItems.dispatch_quantity/tblDefProducts.Pur_Con_factor End As [Dispatch Qty (Pack)],tblSTRItems.dispatch_quantity*tblSTRItems.cost_price [Dispatch Cost],");
			stringBuilder.AppendLine("tblSTRItems.dispatch_quantity*tblSTRItems.product_price [Dispatch Value],tblSTRItems.Net_Dispatch_qty [Net Dispatch Qty],tblSTRItems.Net_Dispatch_qty*tblSTRItems.product_price [Net Dispatch Value],");
			stringBuilder.AppendLine("ReceiveShop.shop_name [Receive Shop], tblSTRItems.receive_quantity [Receive Qty],Case When tblDefProducts.Pur_Con_factor = 0 Then tblSTRItems.receive_quantity/1 Else tblSTRItems.receive_quantity/tblDefProducts.Pur_Con_factor End as [Receive Qty (Pack)],tblSTRItems.receive_quantity*tblSTRItems.cost_price [Receive Cost],");
			stringBuilder.AppendLine("tblSTRItems.receive_quantity*tblSTRItems.product_price [Receive Value],tblSTRItems.carton_no,tblSTRs.str_id [STRD ID]");
			stringBuilder.AppendLine(" ,tblSTRs.comments [Comments] ");
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("STRLogistics").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine(" ,tblLogisticPartner.CompanyName as [Logistic Partner], tblSTRS.ConsignmentNo as [Consignment No.],tblSTRS.DriverName as [Driver] ,tblSTRS.VehicleNumber as [Vehicle No.] ,tblSTRS.NoOfBoxes as [No. Of Boxes], tblSTRS.WeightofShipment as [Weight] ");
			}
			Application.DoEvents();
			stringBuilder.AppendLine("FROM tblSTRItems INNER JOIN tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON ");
			stringBuilder.AppendLine("tblSTRItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblSTRs ON tblSTRItems.str_id = tblSTRs.str_id");
			stringBuilder.AppendLine("INNER JOIN tblDefShops ON tblSTRs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN tblDefShops AS ReceiveShop ON tblSTRs.receive_shop_id = ReceiveShop.shop_id");
			stringBuilder.AppendLine("INNER JOIN tbldeflineitems ON tblDefProducts.line_item_id = tbldeflineitems.line_item_id");
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("STRLogistics").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine("Left outer JOIN tblLogisticPartner ON tblLogisticPartner.LogisticPartnerID = tblSTRs.LogisticPartnerID ");
			}
			stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("WHERE (", Interaction.IIf(ddlSTRStatusFilter.SelectedIndex == 0, " tblStrs.str_status <> '' ", " tblStrs.str_status='" + ddlSTRStatusFilter.Text + "'")), ") ")));
			stringBuilder.AppendLine("And " + ctrlProductSelection.WhereString);
			stringBuilder.Replace("AND tblDefProductPrice.end_date Is Null", " ");
			Application.DoEvents();
			if (!chkAllDate.Checked)
			{
				if (optReceive.Checked)
				{
					stringBuilder.AppendLine(" And tblSTRs.receive_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
				}
				else if (optDispatch.Checked)
				{
					stringBuilder.AppendLine(" And tblSTRs.dispatch_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
				}
				else if (optIssue.Checked)
				{
					stringBuilder.AppendLine(" And tblSTRs.issue_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "'");
				}
			}
			Application.DoEvents();
			stringBuilder.AppendLine(" And tblSTRs.dispatch_shop_id IN (" + lstDispatchShopInfo.SelectedIDs + ")");
			stringBuilder.AppendLine(" And tblSTRs.receive_shop_id IN (" + lstReceiveShopInfo.SelectedIDs + ")");
			Application.DoEvents();
			if (!chkAllSTR.Checked)
			{
				stringBuilder.AppendLine(" And tblSTRs.str_master_id Between '" + txtMasterSTRFrom.Text.Trim() + "' And '" + txtMasterSTRTo.Text.Trim() + "'");
			}
			DataTable dataTable3 = new DALReports().GetDataTable(stringBuilder.ToString());
			Application.DoEvents();
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable3 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable3, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				dataTable3.Columns.Remove("Product_Item_ID");
			}
			else
			{
				dataTable3.Columns.Remove("Product_Item_ID");
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable3;
			Application.DoEvents();
			grdAllRecords.RetrieveStructure(retrieveChildTables: true);
			if (dataTable3 == null)
			{
				return;
			}
			if (dataTable3.Rows.Count > 0)
			{
				TabSTRDetail.SelectTab(TabPgResult);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				ApplyGridSettings();
				if (!optItemWise.Checked)
				{
					foreach (GridEXColumn column2 in dataTable3.Columns)
					{
						if ((Operators.CompareString(column2.Key, "STR Qty (Pack)", TextCompare: false) == 0 || Operators.CompareString(column2.Key, "Dispatch Qty (Pack)", TextCompare: false) == 0 || Operators.CompareString(column2.Key, "Receive Qty (Pack)", TextCompare: false) == 0) ? true : false)
						{
							column2.Visible = false;
						}
					}
				}
				Application.DoEvents();
				if (!chkAllDate.Checked)
				{
					UiCtrlGridBar.txtGridTitle.Text = string.Format("STR Detail Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				}
				else
				{
					UiCtrlGridBar.txtGridTitle.Text = "STR Detail Report";
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void UiCtrlReportTemplate_SelectIndexChange(DataTable tbl)
	{
	}

	private void lstReceiveShopInfo_Magnifire(object sender, EventArgs e)
	{
		try
		{
			frmShopSelectionHelp frmShopSelectionHelp2 = new frmShopSelectionHelp();
			frmShopSelectionHelp2.ShowInTaskbar = false;
			frmShopSelectionHelp2.ShopList = lstReceiveShopInfo;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmShopSelectionHelp2, frmShopSelectionHelp2.Name);
			frmShopSelectionHelp2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstReceiveShopInfo_OnRefresh(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
			dataTable.Rows.RemoveAt(0);
			DataColumn dataColumn = new DataColumn("Shop", typeof(string));
			dataColumn.Expression = "'[' + [Shop Code] + ']  ' + [Shop Name]";
			dataTable.Columns.Add(dataColumn);
			lstReceiveShopInfo.ListItem.DataSource = null;
			lstReceiveShopInfo.ListItem.DisplayMember = "Shop";
			lstReceiveShopInfo.ListItem.ValueMember = "Shop ID";
			lstReceiveShopInfo.ListItem.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstDispatchShopInfo_Magnifire(object sender, EventArgs e)
	{
		try
		{
			frmShopSelectionHelp frmShopSelectionHelp2 = new frmShopSelectionHelp();
			frmShopSelectionHelp2.ShowInTaskbar = false;
			frmShopSelectionHelp2.ShopList = lstDispatchShopInfo;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmShopSelectionHelp2, frmShopSelectionHelp2.Name);
			frmShopSelectionHelp2.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstDispatchShopInfo_OnRefresh(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
			dataTable.Rows.RemoveAt(0);
			DataColumn dataColumn = new DataColumn("Shop", typeof(string));
			dataColumn.Expression = "'[' + [Shop Code] + ']  ' + [Shop Name]";
			dataTable.Columns.Add(dataColumn);
			lstDispatchShopInfo.ListItem.DataSource = null;
			lstDispatchShopInfo.ListItem.DisplayMember = "Shop";
			lstDispatchShopInfo.ListItem.ValueMember = "Shop ID";
			lstDispatchShopInfo.ListItem.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ChkShowTime_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount != 0)
		{
			ApplyGridSettings();
		}
	}

	private void ShowHidePack_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			return;
		}
		foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
		{
			if ((Operators.CompareString(column.Key, "STR Qty (Pack)", TextCompare: false) == 0 || Operators.CompareString(column.Key, "Dispatch Qty (Pack)", TextCompare: false) == 0 || Operators.CompareString(column.Key, "Receive Qty (Pack)", TextCompare: false) == 0) ? true : false)
			{
				if (ShowHidePack.Checked)
				{
					column.Visible = true;
				}
				else
				{
					column.Visible = false;
				}
			}
		}
		if (optItemWise.Checked)
		{
			return;
		}
		GridEXTable gridEXTable = grdAllRecords.RootTable.ChildTables[0];
		foreach (GridEXColumn column2 in gridEXTable.Columns)
		{
			if ((Operators.CompareString(column2.Key, "STR Qty (Pack)", TextCompare: false) == 0 || Operators.CompareString(column2.Key, "Dispatch Qty (Pack)", TextCompare: false) == 0 || Operators.CompareString(column2.Key, "Receive Qty (Pack)", TextCompare: false) == 0) ? true : false)
			{
				if (ShowHidePack.Checked)
				{
					column2.Visible = true;
				}
				else
				{
					column2.Visible = false;
				}
			}
		}
	}
}
