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
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRptSTRRequestDetail : Form, IGeneral
{
	public enum EnumStrRequest
	{
		MasterID,
		STRShopId,
		ReqNo,
		STRDate,
		SrcShopName,
		DesShopName,
		ShopStrStatus,
		HOStrStatus,
		StrQty,
		Comments
	}

	public enum StrRequestDetails
	{
		Master_ID,
		STRShopId,
		ProductCode,
		ProductName,
		ProductSize,
		ProductColour,
		Qty
	}

	public enum EnumItemWise
	{
		STRID,
		STRNo,
		SourceShop,
		DesShop,
		ShopStrStauts,
		HOStrStatus,
		ProductCode,
		ProductName,
		ProductSize,
		ProductColour,
		Qty
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("optSTRWise")]
	private RadioButton _optSTRWise;

	[AccessedThroughProperty("optItemWise")]
	private RadioButton _optItemWise;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("lblSTRStatusFilter")]
	private Label _lblSTRStatusFilter;

	[AccessedThroughProperty("ddlShopSTRStatusFilter")]
	private ComboBox _ddlShopSTRStatusFilter;

	[AccessedThroughProperty("chkAllSTR")]
	private CheckBox _chkAllSTR;

	[AccessedThroughProperty("chkAllDate")]
	private CheckBox _chkAllDate;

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

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("TabSTRRequestDetail")]
	private TabControl _TabSTRRequestDetail;

	[AccessedThroughProperty("STRRequestDetail")]
	private TabPage _STRRequestDetail;

	[AccessedThroughProperty("STRRequestResult")]
	private TabPage _STRRequestResult;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lstReceiveShopInfo")]
	private uiListControl _lstReceiveShopInfo;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstDispatchShopInfo")]
	private uiListControl _lstDispatchShopInfo;

	[AccessedThroughProperty("UiCtrlReportTemplate")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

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

	[AccessedThroughProperty("btnShowDetails")]
	private Button _btnShowDetails;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("ddlHOStrStatus")]
	private ComboBox _ddlHOStrStatus;

	private NameValueCollection mobjControlList;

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

	internal virtual ComboBox ddlShopSTRStatusFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShopSTRStatusFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShopSTRStatusFilter = value;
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
			_txtMasterSTRTo = value;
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
			_txtMasterSTRFrom = value;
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

	internal virtual TabControl TabSTRRequestDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSTRRequestDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSTRRequestDetail = value;
		}
	}

	internal virtual TabPage STRRequestDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _STRRequestDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_STRRequestDetail = value;
		}
	}

	internal virtual TabPage STRRequestResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _STRRequestResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_STRRequestResult = value;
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

	internal virtual ComboBox ddlHOStrStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlHOStrStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlHOStrStatus = value;
		}
	}

	[DebuggerNonUserCode]
	public frmRptSTRRequestDetail()
	{
		base.Load += frmRptSTRRequestDetail_Load;
		base.ControlAdded += frmRptSTRRequestDetail_ControlAdded;
		base.KeyDown += frmRptSTRRequestDetail_KeyDown;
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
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
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.ddlHOStrStatus = new System.Windows.Forms.ComboBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.optSTRWise = new System.Windows.Forms.RadioButton();
		this.optItemWise = new System.Windows.Forms.RadioButton();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.lblSTRStatusFilter = new System.Windows.Forms.Label();
		this.ddlShopSTRStatusFilter = new System.Windows.Forms.ComboBox();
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
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.TabSTRRequestDetail = new System.Windows.Forms.TabControl();
		this.STRRequestDetail = new System.Windows.Forms.TabPage();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstDispatchShopInfo = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lstReceiveShopInfo = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.STRRequestResult = new System.Windows.Forms.TabPage();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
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
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.UiCtrlReportTemplate = new Candela.uiCtrlReportTemplate();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TabSTRRequestDetail.SuspendLayout();
		this.STRRequestDetail.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.STRRequestResult.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.grpSTRDetails.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(2, 2);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1037, 35);
		panel2.Size = size;
		this.Panel2.TabIndex = 8;
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(6, 4);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(776, 26);
		label2.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "STR Request Detail Report";
		this.Panel1.AllowDrop = true;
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 539);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1042, 55);
		panel5.Size = size;
		this.Panel1.TabIndex = 27;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(985, 4);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button2.Margin = margin;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button3 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button3.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button4 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnFirst;
		margin = new System.Windows.Forms.Padding(2);
		button5.Margin = margin;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(2);
		button8.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button9 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button9.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button10 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		margin = new System.Windows.Forms.Padding(2);
		button11.Margin = margin;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btnDelete;
		margin = new System.Windows.Forms.Padding(2);
		button14.Margin = margin;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button15 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button15.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button16 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btnNext;
		margin = new System.Windows.Forms.Padding(2);
		button17.Margin = margin;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(2);
		button20.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button21 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button21.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button22 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btnLast;
		margin = new System.Windows.Forms.Padding(2);
		button23.Margin = margin;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btnSave;
		margin = new System.Windows.Forms.Padding(2);
		button26.Margin = margin;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button27 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button27.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button28 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btnNew;
		margin = new System.Windows.Forms.Padding(2);
		button29.Margin = margin;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button30 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox10);
		this.GroupBox3.Controls.Add(this.GroupBox8);
		this.GroupBox3.Controls.Add(this.GroupBox7);
		this.GroupBox3.Controls.Add(this.chkAllSTR);
		this.GroupBox3.Controls.Add(this.chkAllDate);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(2, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(784, 102);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 28;
		this.GroupBox3.TabStop = false;
		this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox10.Controls.Add(this.Label7);
		this.GroupBox10.Controls.Add(this.ddlHOStrStatus);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox10;
		location = new System.Drawing.Point(296, 57);
		groupBox3.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox10;
		size = new System.Drawing.Size(281, 45);
		groupBox4.Size = size;
		this.GroupBox10.TabIndex = 7;
		this.GroupBox10.TabStop = false;
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(6, 20);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(122, 16);
		label4.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "HO STR Status";
		this.ddlHOStrStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlHOStrStatus.FormattingEnabled = true;
		this.ddlHOStrStatus.Items.AddRange(new object[3] { "---Select---", "Open", "Close" });
		System.Windows.Forms.ComboBox comboBox = this.ddlHOStrStatus;
		location = new System.Drawing.Point(134, 15);
		comboBox.Location = location;
		this.ddlHOStrStatus.Name = "ddlHOStrStatus";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlHOStrStatus;
		size = new System.Drawing.Size(139, 21);
		comboBox2.Size = size;
		this.ddlHOStrStatus.TabIndex = 1;
		this.ddlHOStrStatus.Tag = "IsRequired";
		this.GroupBox8.Controls.Add(this.optSTRWise);
		this.GroupBox8.Controls.Add(this.optItemWise);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox8;
		location = new System.Drawing.Point(529, 16);
		groupBox5.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox8;
		size = new System.Drawing.Size(249, 39);
		groupBox6.Size = size;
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
		size = new System.Drawing.Size(100, 17);
		radioButton2.Size = size;
		this.optSTRWise.TabIndex = 0;
		this.optSTRWise.TabStop = true;
		this.optSTRWise.Text = "STR  Req. wise";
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
		this.GroupBox7.Controls.Add(this.ddlShopSTRStatusFilter);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox7;
		location = new System.Drawing.Point(6, 55);
		groupBox7.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox7;
		size = new System.Drawing.Size(284, 45);
		groupBox8.Size = size;
		this.GroupBox7.TabIndex = 3;
		this.GroupBox7.TabStop = false;
		System.Windows.Forms.Label label5 = this.lblSTRStatusFilter;
		location = new System.Drawing.Point(6, 20);
		label5.Location = location;
		this.lblSTRStatusFilter.Name = "lblSTRStatusFilter";
		System.Windows.Forms.Label label6 = this.lblSTRStatusFilter;
		size = new System.Drawing.Size(122, 16);
		label6.Size = size;
		this.lblSTRStatusFilter.TabIndex = 0;
		this.lblSTRStatusFilter.Text = "Shop STR Status";
		this.ddlShopSTRStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShopSTRStatusFilter.FormattingEnabled = true;
		this.ddlShopSTRStatusFilter.Items.AddRange(new object[3] { "---Select---", "Open", "Close" });
		System.Windows.Forms.ComboBox comboBox3 = this.ddlShopSTRStatusFilter;
		location = new System.Drawing.Point(139, 17);
		comboBox3.Location = location;
		this.ddlShopSTRStatusFilter.Name = "ddlShopSTRStatusFilter";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlShopSTRStatusFilter;
		size = new System.Drawing.Size(139, 21);
		comboBox4.Size = size;
		this.ddlShopSTRStatusFilter.TabIndex = 1;
		this.ddlShopSTRStatusFilter.Tag = "IsRequired";
		this.chkAllSTR.Checked = true;
		this.chkAllSTR.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkAllSTR;
		location = new System.Drawing.Point(278, 9);
		checkBox.Location = location;
		this.chkAllSTR.Name = "chkAllSTR";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAllSTR;
		size = new System.Drawing.Size(128, 17);
		checkBox2.Size = size;
		this.chkAllSTR.TabIndex = 2;
		this.chkAllSTR.Text = "Request No Range";
		this.chkAllSTR.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkAllDate;
		location = new System.Drawing.Point(15, 8);
		checkBox3.Location = location;
		this.chkAllDate.Name = "chkAllDate";
		System.Windows.Forms.CheckBox checkBox4 = this.chkAllDate;
		size = new System.Drawing.Size(68, 17);
		checkBox4.Size = size;
		this.chkAllDate.TabIndex = 0;
		this.chkAllDate.Text = "All Dates";
		this.chkAllDate.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(4, 10);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(262, 45);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(140, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(121, 16);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(3, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.txtMasterSTRTo);
		this.GroupBox5.Controls.Add(this.txtMasterSTRFrom);
		this.GroupBox5.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(272, 10);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(251, 45);
		groupBox12.Size = size;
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
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(113, 15);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label10.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox6;
		location = new System.Drawing.Point(2, 164);
		groupBox13.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox6;
		size = new System.Drawing.Size(767, 337);
		groupBox14.Size = size;
		this.GroupBox6.TabIndex = 29;
		this.GroupBox6.TabStop = false;
		this.TabSTRRequestDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabSTRRequestDetail.Controls.Add(this.STRRequestDetail);
		this.TabSTRRequestDetail.Controls.Add(this.STRRequestResult);
		System.Windows.Forms.TabControl tabSTRRequestDetail = this.TabSTRRequestDetail;
		location = new System.Drawing.Point(2, 43);
		tabSTRRequestDetail.Location = location;
		this.TabSTRRequestDetail.Name = "TabSTRRequestDetail";
		this.TabSTRRequestDetail.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSTRRequestDetail2 = this.TabSTRRequestDetail;
		size = new System.Drawing.Size(1037, 496);
		tabSTRRequestDetail2.Size = size;
		this.TabSTRRequestDetail.TabIndex = 1;
		this.STRRequestDetail.Controls.Add(this.chkProductGroup);
		this.STRRequestDetail.Controls.Add(this.grpShopInfo);
		this.STRRequestDetail.Controls.Add(this.btnGenerateReport);
		this.STRRequestDetail.Controls.Add(this.GroupBox2);
		this.STRRequestDetail.Controls.Add(this.GroupBox1);
		this.STRRequestDetail.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage sTRRequestDetail = this.STRRequestDetail;
		location = new System.Drawing.Point(4, 22);
		sTRRequestDetail.Location = location;
		this.STRRequestDetail.Name = "STRRequestDetail";
		System.Windows.Forms.TabPage sTRRequestDetail2 = this.STRRequestDetail;
		margin = new System.Windows.Forms.Padding(3);
		sTRRequestDetail2.Padding = margin;
		System.Windows.Forms.TabPage sTRRequestDetail3 = this.STRRequestDetail;
		size = new System.Drawing.Size(1029, 470);
		sTRRequestDetail3.Size = size;
		this.STRRequestDetail.TabIndex = 0;
		this.STRRequestDetail.Text = "STRRequestDetail";
		this.STRRequestDetail.UseVisualStyleBackColor = true;
		this.chkProductGroup.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkProductGroup;
		location = new System.Drawing.Point(675, 441);
		checkBox5.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox6 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox6.Size = size;
		this.chkProductGroup.TabIndex = 34;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstDispatchShopInfo);
		System.Windows.Forms.GroupBox groupBox15 = this.grpShopInfo;
		location = new System.Drawing.Point(792, 3);
		groupBox15.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox16 = this.grpShopInfo;
		size = new System.Drawing.Size(232, 197);
		groupBox16.Size = size;
		this.grpShopInfo.TabIndex = 33;
		this.grpShopInfo.TabStop = false;
		this.lstDispatchShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDispatchShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstDispatchShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDispatchShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstDispatchShopInfo.disableWhenChecked = false;
		this.lstDispatchShopInfo.HeadingLabelName = null;
		this.lstDispatchShopInfo.HeadingText = "Dispatch Shop Info";
		Candela.uiListControl obj = this.lstDispatchShopInfo;
		location = new System.Drawing.Point(4, 10);
		obj.Location = location;
		this.lstDispatchShopInfo.Name = "lstDispatchShopInfo";
		this.lstDispatchShopInfo.ShopOwnerID = null;
		this.lstDispatchShopInfo.ShowAddNewButton = false;
		this.lstDispatchShopInfo.ShowFilterButton = true;
		this.lstDispatchShopInfo.ShowInverse = true;
		this.lstDispatchShopInfo.ShowMagnifierButton = false;
		this.lstDispatchShopInfo.ShowNoCheck = false;
		this.lstDispatchShopInfo.ShowResetAllButton = false;
		this.lstDispatchShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstDispatchShopInfo;
		size = new System.Drawing.Size(222, 185);
		obj2.Size = size;
		this.lstDispatchShopInfo.TabIndex = 0;
		this.lstDispatchShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button31 = this.btnGenerateReport;
		location = new System.Drawing.Point(792, 421);
		button31.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button32 = this.btnGenerateReport;
		size = new System.Drawing.Size(206, 42);
		button32.Size = size;
		this.btnGenerateReport.TabIndex = 32;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox2.Controls.Add(this.lstReceiveShopInfo);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox2;
		location = new System.Drawing.Point(792, 204);
		groupBox17.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox2;
		size = new System.Drawing.Size(232, 211);
		groupBox18.Size = size;
		this.GroupBox2.TabIndex = 31;
		this.GroupBox2.TabStop = false;
		this.lstReceiveShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstReceiveShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstReceiveShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstReceiveShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstReceiveShopInfo.disableWhenChecked = false;
		this.lstReceiveShopInfo.HeadingLabelName = null;
		this.lstReceiveShopInfo.HeadingText = "Receive Shop Info";
		Candela.uiListControl obj3 = this.lstReceiveShopInfo;
		location = new System.Drawing.Point(4, 9);
		obj3.Location = location;
		this.lstReceiveShopInfo.Name = "lstReceiveShopInfo";
		this.lstReceiveShopInfo.ShopOwnerID = null;
		this.lstReceiveShopInfo.ShowAddNewButton = false;
		this.lstReceiveShopInfo.ShowFilterButton = true;
		this.lstReceiveShopInfo.ShowInverse = true;
		this.lstReceiveShopInfo.ShowMagnifierButton = false;
		this.lstReceiveShopInfo.ShowNoCheck = false;
		this.lstReceiveShopInfo.ShowResetAllButton = false;
		this.lstReceiveShopInfo.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstReceiveShopInfo;
		size = new System.Drawing.Size(222, 176);
		obj4.Size = size;
		this.lstReceiveShopInfo.TabIndex = 0;
		this.lstReceiveShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox1;
		location = new System.Drawing.Point(3, 114);
		groupBox19.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox1;
		size = new System.Drawing.Size(783, 321);
		groupBox20.Size = size;
		this.GroupBox1.TabIndex = 29;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj5 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj5.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj6 = this.ctrlProductSelection;
		size = new System.Drawing.Size(774, 276);
		obj6.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.STRRequestResult.Controls.Add(this.GroupBox9);
		System.Windows.Forms.TabPage sTRRequestResult = this.STRRequestResult;
		location = new System.Drawing.Point(4, 22);
		sTRRequestResult.Location = location;
		this.STRRequestResult.Name = "STRRequestResult";
		System.Windows.Forms.TabPage sTRRequestResult2 = this.STRRequestResult;
		margin = new System.Windows.Forms.Padding(3);
		sTRRequestResult2.Padding = margin;
		System.Windows.Forms.TabPage sTRRequestResult3 = this.STRRequestResult;
		size = new System.Drawing.Size(1029, 470);
		sTRRequestResult3.Size = size;
		this.STRRequestResult.TabIndex = 1;
		this.STRRequestResult.Text = "Result";
		this.STRRequestResult.UseVisualStyleBackColor = true;
		this.GroupBox9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox9.Controls.Add(this.grpSTRDetails);
		this.GroupBox9.Controls.Add(this.btnShowDetails);
		this.GroupBox9.Controls.Add(this.chkProductDetail);
		this.GroupBox9.Controls.Add(this.grdAllRecords);
		this.GroupBox9.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox9;
		location = new System.Drawing.Point(3, 6);
		groupBox21.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox9;
		size = new System.Drawing.Size(1044, 504);
		groupBox22.Size = size;
		this.GroupBox9.TabIndex = 1;
		this.GroupBox9.TabStop = false;
		this.grpSTRDetails.Controls.Add(this.Label5);
		this.grpSTRDetails.Controls.Add(this.lblDValue);
		this.grpSTRDetails.Controls.Add(this.lblRQty);
		this.grpSTRDetails.Controls.Add(this.lblDQty);
		this.grpSTRDetails.Controls.Add(this.Label6);
		this.grpSTRDetails.Controls.Add(this.Label8);
		this.grpSTRDetails.Controls.Add(this.Label4);
		this.grpSTRDetails.Controls.Add(this.lblRValue);
		System.Windows.Forms.GroupBox groupBox23 = this.grpSTRDetails;
		location = new System.Drawing.Point(31, 384);
		groupBox23.Location = location;
		this.grpSTRDetails.Name = "grpSTRDetails";
		System.Windows.Forms.GroupBox groupBox24 = this.grpSTRDetails;
		size = new System.Drawing.Size(554, 63);
		groupBox24.Size = size;
		this.grpSTRDetails.TabIndex = 15;
		this.grpSTRDetails.TabStop = false;
		this.grpSTRDetails.Text = "STR Details";
		this.grpSTRDetails.Visible = false;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(306, 16);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(66, 13);
		label12.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Receive Qty";
		this.lblDValue.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblDValue;
		location = new System.Drawing.Point(138, 37);
		label13.Location = location;
		this.lblDValue.Name = "lblDValue";
		System.Windows.Forms.Label label14 = this.lblDValue;
		size = new System.Drawing.Size(42, 13);
		label14.Size = size;
		this.lblDValue.TabIndex = 13;
		this.lblDValue.Text = "DValue";
		this.lblDValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblRQty.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblRQty;
		location = new System.Drawing.Point(435, 16);
		label15.Location = location;
		this.lblRQty.Name = "lblRQty";
		System.Windows.Forms.Label label16 = this.lblRQty;
		size = new System.Drawing.Size(31, 13);
		label16.Size = size;
		this.lblRQty.TabIndex = 14;
		this.lblRQty.Text = "RQty";
		this.lblRQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblDQty.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblDQty;
		location = new System.Drawing.Point(138, 16);
		label17.Location = location;
		this.lblDQty.Name = "lblDQty";
		System.Windows.Forms.Label label18 = this.lblDQty;
		size = new System.Drawing.Size(31, 13);
		label18.Size = size;
		this.lblDQty.TabIndex = 12;
		this.lblDQty.Text = "DQty";
		this.lblDQty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label6;
		location = new System.Drawing.Point(306, 37);
		label19.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label20 = this.Label6;
		size = new System.Drawing.Size(77, 13);
		label20.Size = size;
		this.Label6.TabIndex = 9;
		this.Label6.Text = "Receive Value";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label8;
		location = new System.Drawing.Point(20, 17);
		label21.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label22 = this.Label8;
		size = new System.Drawing.Size(68, 13);
		label22.Size = size;
		this.Label8.TabIndex = 11;
		this.Label8.Text = "Dispatch Qty";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label4;
		location = new System.Drawing.Point(20, 38);
		label23.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label24 = this.Label4;
		size = new System.Drawing.Size(79, 13);
		label24.Size = size;
		this.Label4.TabIndex = 7;
		this.Label4.Text = "Dispatch Value";
		this.lblRValue.AutoSize = true;
		System.Windows.Forms.Label label25 = this.lblRValue;
		location = new System.Drawing.Point(435, 37);
		label25.Location = location;
		this.lblRValue.Name = "lblRValue";
		System.Windows.Forms.Label label26 = this.lblRValue;
		size = new System.Drawing.Size(42, 13);
		label26.Size = size;
		this.lblRValue.TabIndex = 10;
		this.lblRValue.Text = "RValue";
		this.lblRValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.Button button33 = this.btnShowDetails;
		location = new System.Drawing.Point(880, 400);
		button33.Location = location;
		this.btnShowDetails.Name = "btnShowDetails";
		System.Windows.Forms.Button button34 = this.btnShowDetails;
		size = new System.Drawing.Size(109, 23);
		button34.Size = size;
		this.btnShowDetails.TabIndex = 6;
		this.btnShowDetails.Text = "Show STR Detail";
		this.btnShowDetails.UseVisualStyleBackColor = true;
		this.btnShowDetails.Visible = false;
		System.Windows.Forms.CheckBox checkBox7 = this.chkProductDetail;
		location = new System.Drawing.Point(6, 19);
		checkBox7.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox8 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox8.Size = size;
		this.chkProductDetail.TabIndex = 5;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		size = new System.Drawing.Size(1018, 411);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar obj7 = this.UiCtrlGridBar;
		location = new System.Drawing.Point(131, 14);
		obj7.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj8 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(893, 28);
		obj8.Size = size;
		this.UiCtrlGridBar.TabIndex = 1;
		this.UiCtrlGridBar.TabStop = false;
		this.UiCtrlReportTemplate.AdvanceComments = "";
		this.UiCtrlReportTemplate.AdvanceQuery = "";
		this.UiCtrlReportTemplate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportTemplate.CategoryIDs = "";
		this.UiCtrlReportTemplate.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate.FromDate = dateTime;
		this.UiCtrlReportTemplate.GroupIDs = "";
		this.UiCtrlReportTemplate.HashTable = null;
		this.UiCtrlReportTemplate.IsBasicReport = false;
		this.UiCtrlReportTemplate.LineItemIDs = "";
		Candela.uiCtrlReportTemplate obj9 = this.UiCtrlReportTemplate;
		location = new System.Drawing.Point(788, 43);
		obj9.Location = location;
		this.UiCtrlReportTemplate.Name = "UiCtrlReportTemplate";
		this.UiCtrlReportTemplate.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate.ReportHeader = "";
		this.UiCtrlReportTemplate.ReportReference = "";
		this.UiCtrlReportTemplate.SalePersonIDs = "";
		this.UiCtrlReportTemplate.SalePersonList = this.lstReceiveShopInfo;
		this.UiCtrlReportTemplate.ShopIDs = "";
		this.UiCtrlReportTemplate.ShopList = this.lstDispatchShopInfo;
		Candela.uiCtrlReportTemplate obj10 = this.UiCtrlReportTemplate;
		size = new System.Drawing.Size(246, 22);
		obj10.Size = size;
		this.UiCtrlReportTemplate.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate.TabIndex = 2;
		this.UiCtrlReportTemplate.TemplateID = 0;
		this.UiCtrlReportTemplate.TemplateName = "";
		this.UiCtrlReportTemplate.ToDate = dateTime;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1042, 594);
		this.ClientSize = size;
		this.Controls.Add(this.UiCtrlReportTemplate);
		this.Controls.Add(this.TabSTRRequestDetail);
		this.Controls.Add(this.GroupBox6);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "frmRptSTRRequestDetail";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "frmRptSTRRequestDetail";
		this.Panel2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.TabSTRRequestDetail.ResumeLayout(false);
		this.STRRequestDetail.ResumeLayout(false);
		this.STRRequestDetail.PerformLayout();
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.STRRequestResult.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		this.grpSTRDetails.ResumeLayout(false);
		this.grpSTRDetails.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	private void frmRptSTRRequestDetail_ControlAdded(object sender, ControlEventArgs e)
	{
	}

	private void frmRptSTRRequestDetail_KeyDown(object sender, KeyEventArgs e)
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

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (optSTRWise.Checked)
				{
					GridEXTable rootTable = grdAllRecords.RootTable;
					rootTable.Columns[0].FormatString = "";
					rootTable.Columns[0].TextAlignment = TextAlignment.Near;
					rootTable.Columns[0].Visible = false;
					rootTable.Columns[1].Visible = false;
					rootTable.Columns[2].FormatString = "";
					rootTable.Columns[2].Caption = "Req No.";
					rootTable.Columns[2].TextAlignment = TextAlignment.Near;
					rootTable.Columns[2].HeaderAlignment = TextAlignment.Near;
					rootTable.Columns[2].Width = 150;
					rootTable.Columns[5].Width = 150;
					rootTable.Columns[4].Width = 150;
					rootTable.Columns[8].Width = 150;
					rootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[8].TextAlignment = TextAlignment.Far;
					rootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[6].TextAlignment = TextAlignment.Near;
					rootTable.Columns[6].Width = 150;
					rootTable.Columns[7].TextAlignment = TextAlignment.Near;
					rootTable.Columns[7].Width = 150;
					rootTable = null;
					GridEXTable gridEXTable = grdAllRecords.RootTable.ChildTables[0];
					gridEXTable.Columns[0].Visible = false;
					gridEXTable.Columns[1].Visible = false;
					gridEXTable.Columns[2].FormatString = "";
					gridEXTable.Columns[2].Width = 150;
					gridEXTable.Columns[2].TextAlignment = TextAlignment.Near;
					gridEXTable.Columns[3].TextAlignment = TextAlignment.Near;
					gridEXTable.Columns[3].Width = 150;
					gridEXTable.Columns[3].Visible = chkProductDetail.Checked;
					gridEXTable.Columns[4].Visible = chkProductDetail.Checked;
					gridEXTable.Columns[4].Width = 150;
					gridEXTable.Columns[4].TextAlignment = TextAlignment.Near;
					gridEXTable.Columns[4].Caption = "Product Size";
					gridEXTable.Columns[5].Visible = chkProductDetail.Checked;
					gridEXTable.Columns[5].Width = 150;
					gridEXTable.Columns[5].TextAlignment = TextAlignment.Near;
					gridEXTable.Columns[5].Caption = "Product Colour";
					gridEXTable.Columns[6].TextAlignment = TextAlignment.Far;
					gridEXTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					gridEXTable.Columns[6].Width = 150;
					gridEXTable.Columns[6].HeaderAlignment = TextAlignment.Far;
					gridEXTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					gridEXTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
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
								GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.ChildTables[0].Columns[array[num2].ToString()]);
								gridEXGroup.GroupPrefix = string.Empty;
								grdAllRecords.RootTable.ChildTables[0].Groups.Add(gridEXGroup);
								grdAllRecords.RootTable.ChildTables[0].Columns[array[num2].ToString()].HideWhenGrouped = InheritableBoolean.True;
								num2++;
								continue;
							}
							break;
						}
					}
					else
					{
						grdAllRecords.RootTable.ChildTables[0].Groups.Clear();
					}
					gridEXTable = null;
					return;
				}
				GridEXTable rootTable2 = grdAllRecords.RootTable;
				rootTable2.Columns[0].Visible = false;
				rootTable2.Columns[1].FormatString = "";
				rootTable2.Columns[1].Width = 150;
				rootTable2.Columns[1].Caption = "Req No.";
				rootTable2.Columns[1].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[2].Width = 150;
				rootTable2.Columns[2].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[3].Width = 150;
				rootTable2.Columns[3].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[4].Width = 150;
				rootTable2.Columns[4].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[5].Width = 150;
				rootTable2.Columns[5].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[6].Width = 150;
				rootTable2.Columns[6].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[7].Width = 150;
				rootTable2.Columns[7].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[7].Visible = chkProductDetail.Checked;
				rootTable2.Columns[8].Visible = chkProductDetail.Checked;
				rootTable2.Columns[8].Width = 150;
				rootTable2.Columns[8].Caption = "Product Size";
				rootTable2.Columns[8].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[9].Visible = chkProductDetail.Checked;
				rootTable2.Columns[9].Width = 150;
				rootTable2.Columns[9].Caption = "Product Colour";
				rootTable2.Columns[9].TextAlignment = TextAlignment.Near;
				rootTable2.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[10].Width = 150;
				rootTable2.Columns[10].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[10].HeaderAlignment = TextAlignment.Far;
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
							GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[array2[num6].ToString()]);
							gridEXGroup2.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
							grdAllRecords.RootTable.Columns[array2[num6].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				rootTable2 = null;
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
			UiCtrlGridBar.btnCSV.Enabled = false;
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

	private void UiCtrlReportTemplate_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate.cmbTemplate.SelectedIndex == 0)
			{
				dtpFromDate.Text = string.Empty;
				dtpToDate.Text = string.Empty;
				ddlShopSTRStatusFilter.SelectedIndex = 0;
				ddlHOStrStatus.SelectedIndex = 0;
				txtMasterSTRFrom.Text = string.Empty;
				txtMasterSTRTo.Text = string.Empty;
				chkAllSTR.Checked = true;
				chkAllDate.Checked = true;
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			}
			else
			{
				dtpFromDate.Text = Conversions.ToString(tbl.Rows.Find(dtpFromDate.Name)["Key_Values"]);
				dtpToDate.Text = Conversions.ToString(tbl.Rows.Find(dtpToDate.Name)["Key_Values"]);
				ddlShopSTRStatusFilter.SelectedValue = RuntimeHelpers.GetObjectValue(tbl.Rows.Find(ddlShopSTRStatusFilter.Name)["Key_Values"]);
				ddlHOStrStatus.SelectedValue = RuntimeHelpers.GetObjectValue(tbl.Rows.Find(ddlHOStrStatus.Name)["Key_Values"]);
				txtMasterSTRFrom.Text = Conversions.ToString(tbl.Rows.Find(txtMasterSTRFrom.Name)["Key_Values"]);
				txtMasterSTRTo.Text = Conversions.ToString(tbl.Rows.Find(txtMasterSTRTo.Name)["Key_Values"]);
				chkAllSTR.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkAllSTR.Name)["Key_Values"]);
				chkAllDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkAllDate.Name)["Key_Values"]);
				optItemWise.Checked = Conversions.ToBoolean(tbl.Rows.Find(optItemWise.Name)["Key_Values"]);
				optSTRWise.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSTRWise.Name)["Key_Values"]);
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

	private void chkAllSTR_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtMasterSTRFrom.Enabled = !chkAllSTR.Checked;
			txtMasterSTRTo.Enabled = !chkAllSTR.Checked;
			txtMasterSTRFrom.Text = string.Empty;
			txtMasterSTRTo.Text = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllDate_CheckedChanged(object sender, EventArgs e)
	{
		dtpFromDate.Enabled = !chkAllDate.Checked;
		dtpToDate.Enabled = !chkAllDate.Checked;
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			if (!IsValidate())
			{
				return;
			}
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
			if (optSTRWise.Checked)
			{
				string empty = string.Empty;
				empty = "Select tblStrRequest.Str_ID, tblStrRequest.str_Shop_ID,STR_No , tblSTRrequest.STR_Date [Request Date],  shop.shop_name As [Source Shop],tblDefShops.shop_name As [Destination Shop],  Case when (Shop_STR_Status = 0) then 'Open' else 'Close' end As [Shop STR Staus],Case when (HO_STR_Status = 0) then 'Open' else 'Close' end  As [HO STR Status],sum(isnull(tblStrRequestDetail.Qty,0)) As [Total Quantity],  tblSTRrequest.STR_req_comments [Comments]  from tblStrRequest inner join  tblStrRequestDetail ON  tblStrRequest.STR_ID = tblStrRequestDetail.Str_ID And  tblStrRequest.Str_Shop_ID = tblStrRequestDetail.Str_Shop_ID inner join tblProductItem ON  tblProductItem.Product_Item_ID = tblStrRequestDetail.Product_Item_ID  inner join tblDefProducts  ON tblProductItem.Product_ID = tblDefProducts.product_id  inner join tblDefShops ON tblStrRequest.Des_Shop_ID = tblDefShops.shop_id  inner Join tbldefshops as Shop on tblstrrequest.src_shop_id = Shop.shop_id   where ";
				if (ddlShopSTRStatusFilter.SelectedIndex != 0)
				{
					empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(empty + " tblStrRequest.Shop_STR_Status =  ", Interaction.IIf(Operators.CompareString(ddlShopSTRStatusFilter.Text, "Open", TextCompare: false) == 0, "0", "1")), " And "));
				}
				if (ddlHOStrStatus.SelectedIndex != 0)
				{
					empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(empty + "  tblStrRequest.HO_STR_Status =  ", Interaction.IIf(Operators.CompareString(ddlHOStrStatus.Text, "Open", TextCompare: false) == 0, "0", "1")), " And "));
				}
				if (!chkAllDate.Checked)
				{
					empty = empty + " tblStrRequest.STR_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "' And ";
				}
				empty = empty + " tblSTRRequest.src_Shop_ID IN (" + lstDispatchShopInfo.SelectedIDs + ")   And tblSTRRequest.Des_shop_id IN (" + lstReceiveShopInfo.SelectedIDs + ")";
				if (!chkAllSTR.Checked)
				{
					empty = empty + " And tblStrRequest.STR_NO Between '" + txtMasterSTRFrom.Text.Trim() + "' And '" + txtMasterSTRTo.Text.Trim() + "'  ";
				}
				empty = empty + " And " + ctrlProductSelection.WhereString + " ";
				empty = empty.Replace("AND tblDefProductPrice.end_date Is Null", " ");
				empty += " Group by tblStrRequest.Str_ID ,STR_No,tblDefShops.shop_name,shop.shop_name, Shop_STR_Status,HO_STR_Status,tblStrRequest.str_Shop_ID";
				empty += ",  tblSTRrequest.STR_Date , tblSTRrequest.STR_req_comments ";
				DataTable dataTable = new DALReports().GetDataTable(empty.ToString());
				empty = "Select tblStrRequest.Str_ID,tblStrRequestDetail.str_Shop_ID,CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number   else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS [Product Code],tblProductItem.Product_Item_ID [Product Item ID],tblDefProducts.item_name As [Product Name],tblDefSizes.field_name,tblDefCombinitions.field_name,Qty  from  tblStrRequestDetail Inner join tblStrRequest ON tblStrRequestDetail.STR_ID = tblStrRequest.STR_ID  And tblStrRequest.Str_Shop_ID = tblStrRequestDetail.Str_Shop_ID inner join tblProductItem ON  tblProductItem.Product_Item_ID = tblStrRequestDetail.Product_Item_ID   inner join tblDefProducts  ON tblProductItem.Product_ID = tblDefProducts.product_id  Inner join tbldefLineItems ON tbldefLineItems.line_item_id = tbldefProducts.line_item_id  INNER JOIN tblDefSizes ON  tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id    where ";
				if (ddlShopSTRStatusFilter.SelectedIndex != 0)
				{
					empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(empty + "  tblStrRequest.Shop_STR_Status =  ", Interaction.IIf(Operators.CompareString(ddlShopSTRStatusFilter.Text, "Open", TextCompare: false) == 0, "0", "1")), " And "));
				}
				if (ddlHOStrStatus.SelectedIndex != 0)
				{
					empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(empty + "  tblStrRequest.HO_STR_Status =  ", Interaction.IIf(Operators.CompareString(ddlHOStrStatus.Text, "Open", TextCompare: false) == 0, "0", "1")), " And "));
				}
				if (!chkAllDate.Checked)
				{
					empty = empty + " tblStrRequest.STR_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "' And";
				}
				empty = empty + "   tblSTRRequest.src_Shop_ID IN (" + lstDispatchShopInfo.SelectedIDs + ")   And tblSTRRequest.Des_shop_id IN (" + lstReceiveShopInfo.SelectedIDs + ")";
				if (!chkAllSTR.Checked)
				{
					empty = empty + " And tblStrRequest.STR_NO Between '" + txtMasterSTRFrom.Text.Trim() + "' And '" + txtMasterSTRTo.Text.Trim() + "'  ";
				}
				empty = empty + " And " + ctrlProductSelection.WhereString + " ";
				empty = empty.Replace("AND tblDefProductPrice.end_date Is Null", " ");
				DataTable dataTable2 = new DALReports().GetDataTable(empty.ToString());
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
				DataSet dataSet = new DataSet("STRRequestDetailDataSet");
				dataSet.Tables.Add(dataTable);
				dataTable.TableName = "STR Request";
				dataSet.Tables.Add(dataTable2);
				dataTable2.TableName = "STR Detail";
				DataColumn[] parentColumns = new DataColumn[2]
				{
					dataTable.Columns["Str_ID"],
					dataTable.Columns["str_Shop_ID"]
				};
				DataColumn[] childColumns = new DataColumn[2]
				{
					dataTable2.Columns["Str_ID"],
					dataTable2.Columns["str_Shop_ID"]
				};
				Application.DoEvents();
				dataSet.Relations.Add("STR Detail", parentColumns, childColumns, createConstraints: false);
				grdAllRecords.DataSource = dataSet;
				grdAllRecords.DataMember = dataSet.Tables[0].TableName;
				Application.DoEvents();
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				if (dataTable != null)
				{
					if (dataTable.Rows.Count > 0)
					{
						TabSTRRequestDetail.SelectTab(STRRequestResult);
						ApplyGridSettings();
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					}
				}
			}
			if (!optItemWise.Checked)
			{
				return;
			}
			string text = " Select tblStrRequest.STR_ID,tblStrRequest.STR_NO,tblDefShops.shop_name As [Source Shop],shop.shop_name As [Destination Shop],  Case when (Shop_STR_Status = 0) then 'Open' else 'Close' end As [Shop STR Staus],Case when (HO_STR_Status = 0) then 'Open' else 'Close' end  As [HO STR Status],  CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number   else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS [Product Code],tblProductItem.Product_Item_ID [Product Item ID],  tblDefProducts.item_name As [Product Name],tblDefSizes.field_name,tblDefCombinitions.field_name,tblStrRequestDetail.Qty from tblStrRequest Inner Join tblStrRequestDetail ON tblStrRequest.STR_ID = tblStrRequestDetail.Str_ID And tblStrRequestDetail.STR_Shop_ID = tblSTRRequest.STR_Shop_ID inner join tblProductItem ON  tblProductItem.Product_Item_ID = tblStrRequestDetail.Product_Item_ID  inner join tblDefProducts  ON tblProductItem.Product_ID = tblDefProducts.product_id  Inner join tbldefLineItems ON tbldefLineItems.line_item_id = tbldefProducts.line_item_id  INNER JOIN tblDefSizes ON  tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  Inner Join tblDefShops ON tblDefShops.shop_id = tblStrRequest.src_Shop_ID  Inner Join tblDefShops as Shop ON Shop.shop_id = tblStrRequest.Des_Shop_ID   where ";
			if (ddlShopSTRStatusFilter.SelectedIndex != 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "  tblStrRequest.Shop_STR_Status =  ", Interaction.IIf(Operators.CompareString(ddlShopSTRStatusFilter.Text, "Open", TextCompare: false) == 0, "0", "1")), " And "));
			}
			if (ddlHOStrStatus.SelectedIndex != 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "  tblStrRequest.HO_STR_Status =  ", Interaction.IIf(Operators.CompareString(ddlHOStrStatus.Text, "Open", TextCompare: false) == 0, "0", "1")), " And "));
			}
			if (!chkAllDate.Checked)
			{
				text = text + " tblStrRequest.STR_date Between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "' And ";
			}
			text = text + " tblSTRRequest.src_Shop_ID IN (" + lstDispatchShopInfo.SelectedIDs + ")   And tblSTRRequest.Des_shop_id IN (" + lstReceiveShopInfo.SelectedIDs + ")";
			if (!chkAllSTR.Checked)
			{
				text = text + " And tblStrRequest.STR_NO Between '" + txtMasterSTRFrom.Text.Trim() + "' And '" + txtMasterSTRTo.Text.Trim() + "'  ";
			}
			text = text + " And " + ctrlProductSelection.WhereString + " ";
			text = text.Replace("AND tblDefProductPrice.end_date Is Null", " ");
			DataTable dataTable3 = new DALReports().GetDataTable(text.ToString());
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable3 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable3, "Product Item ID", ModUtlVariables.gstrSelectedAttribute);
				dataTable3.Columns.Remove("Product Item ID");
			}
			else
			{
				dataTable3.Columns.Remove("Product Item ID");
			}
			grdAllRecords.DataSource = dataTable3;
			Application.DoEvents();
			grdAllRecords.RetrieveStructure(retrieveChildTables: true);
			if (dataTable3 != null)
			{
				if (dataTable3.Rows.Count > 0)
				{
					TabSTRRequestDetail.SelectTab(STRRequestResult);
					ApplyGridSettings();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	private void frmRptSTRRequestDetail_Load(object sender, EventArgs e)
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
			ddlShopSTRStatusFilter.SelectedIndex = 0;
			ddlHOStrStatus.SelectedIndex = 0;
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
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate.Form = this;
			UiCtrlReportTemplate.ConfigureControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount != 0)
		{
			ApplyGridSettings();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
