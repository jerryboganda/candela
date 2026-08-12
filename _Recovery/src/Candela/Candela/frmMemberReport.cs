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
public class frmMemberReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		CustomerId,
		CustomerNo,
		Name,
		JoinDate,
		Group,
		DiscPercent,
		ShopName,
		City,
		Area,
		Status,
		SalesQty,
		Value,
		RetQty,
		RetValue,
		Disc,
		CustDisc,
		MktDisc,
		Adjustment,
		NetSales
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lstArea")]
	private uiListControl _lstArea;

	[AccessedThroughProperty("lstCity")]
	private uiListControl _lstCity;

	[AccessedThroughProperty("lstGroups")]
	private uiListControl _lstGroups;

	[AccessedThroughProperty("dtpMemberToDate")]
	private DateTimePicker _dtpMemberToDate;

	[AccessedThroughProperty("dtpMemberFromDate")]
	private DateTimePicker _dtpMemberFromDate;

	[AccessedThroughProperty("grpMember")]
	private GroupBox _grpMember;

	[AccessedThroughProperty("grpSales")]
	private GroupBox _grpSales;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("chkSaleDate")]
	private CheckBox _chkSaleDate;

	[AccessedThroughProperty("dtpSaleDateFrom")]
	private DateTimePicker _dtpSaleDateFrom;

	[AccessedThroughProperty("dtpSaleDateTo")]
	private DateTimePicker _dtpSaleDateTo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chkMember")]
	private CheckBox _chkMember;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtSale2")]
	private TextBox _txtSale2;

	[AccessedThroughProperty("txtSale1")]
	private TextBox _txtSale1;

	[AccessedThroughProperty("grpStatus")]
	private GroupBox _grpStatus;

	[AccessedThroughProperty("chkApplied")]
	private CheckBox _chkApplied;

	[AccessedThroughProperty("chkActive")]
	private CheckBox _chkActive;

	[AccessedThroughProperty("chkStatus")]
	private CheckBox _chkStatus;

	[AccessedThroughProperty("grpMemberCode")]
	private GroupBox _grpMemberCode;

	[AccessedThroughProperty("chkMemberCode")]
	private CheckBox _chkMemberCode;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("UiCustomer")]
	private uiCtrlCustomerCode _UiCustomer;

	[AccessedThroughProperty("btnGenerateExporter")]
	private Button _btnGenerateExporter;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("lstPercent")]
	private uiListControl _lstPercent;

	[AccessedThroughProperty("grdExporter")]
	private GridEX _grdExporter;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private string strPercent;

	private bool BlnSpreadSheet;

	private int strProductItemID;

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

	internal virtual TabControl TabCategoryWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCategoryWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCategoryWiseSalesReport = value;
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

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX1 = value;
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

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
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

	internal virtual uiListControl lstArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstArea = value;
		}
	}

	internal virtual uiListControl lstCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCity_SelectedIndexChaned;
			if (_lstCity != null)
			{
				_lstCity.SelectedIndexChaned -= obj;
			}
			_lstCity = value;
			if (_lstCity != null)
			{
				_lstCity.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstGroups != null)
			{
				_lstGroups.SelectedIndexChaned -= obj;
			}
			_lstGroups = value;
			if (_lstGroups != null)
			{
				_lstGroups.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual DateTimePicker dtpMemberToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpMemberToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpMemberToDate = value;
		}
	}

	internal virtual DateTimePicker dtpMemberFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpMemberFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpMemberFromDate = value;
		}
	}

	internal virtual GroupBox grpMember
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMember = value;
		}
	}

	internal virtual GroupBox grpSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSales = value;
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

	internal virtual CheckBox chkSaleDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSaleDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSaleDate_CheckedChanged;
			if (_chkSaleDate != null)
			{
				_chkSaleDate.CheckedChanged -= value2;
			}
			_chkSaleDate = value;
			if (_chkSaleDate != null)
			{
				_chkSaleDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpSaleDateFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSaleDateFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSaleDateFrom = value;
		}
	}

	internal virtual DateTimePicker dtpSaleDateTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSaleDateTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSaleDateTo = value;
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

	internal virtual CheckBox chkMember
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMember;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkMember_CheckedChanged;
			if (_chkMember != null)
			{
				_chkMember.CheckedChanged -= value2;
			}
			_chkMember = value;
			if (_chkMember != null)
			{
				_chkMember.CheckedChanged += value2;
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

	internal virtual TextBox txtSale2
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSale2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtsale1_KeyPress;
			if (_txtSale2 != null)
			{
				_txtSale2.KeyPress -= value2;
			}
			_txtSale2 = value;
			if (_txtSale2 != null)
			{
				_txtSale2.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtSale1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSale1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtsale1_KeyPress;
			if (_txtSale1 != null)
			{
				_txtSale1.KeyPress -= value2;
			}
			_txtSale1 = value;
			if (_txtSale1 != null)
			{
				_txtSale1.KeyPress += value2;
			}
		}
	}

	internal virtual GroupBox grpStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpStatus = value;
		}
	}

	internal virtual CheckBox chkApplied
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkApplied;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkApplied = value;
		}
	}

	internal virtual CheckBox chkActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkActive = value;
		}
	}

	internal virtual CheckBox chkStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkStatus_CheckedChanged;
			if (_chkStatus != null)
			{
				_chkStatus.CheckedChanged -= value2;
			}
			_chkStatus = value;
			if (_chkStatus != null)
			{
				_chkStatus.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpMemberCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMemberCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMemberCode = value;
		}
	}

	internal virtual CheckBox chkMemberCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMemberCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkMemberCode_CheckedChanged;
			if (_chkMemberCode != null)
			{
				_chkMemberCode.CheckedChanged -= value2;
			}
			_chkMemberCode = value;
			if (_chkMemberCode != null)
			{
				_chkMemberCode.CheckedChanged += value2;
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

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate1_SelectIndexChange;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate1 = value;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange += obj;
			}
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

	internal virtual uiCtrlCustomerCode UiCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCustomer = value;
		}
	}

	internal virtual Button btnGenerateExporter
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateExporter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateExporter_Click;
			if (_btnGenerateExporter != null)
			{
				_btnGenerateExporter.Click -= value2;
			}
			_btnGenerateExporter = value;
			if (_btnGenerateExporter != null)
			{
				_btnGenerateExporter.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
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

	internal virtual uiListControl lstPercent
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstPercent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstPercent = value;
		}
	}

	internal virtual GridEX grdExporter
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdExporter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdExporter = value;
		}
	}

	public frmMemberReport()
	{
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		strPercent = string.Empty;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmMemberReport));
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateExporter = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lstPercent = new Candela.uiListControl();
		this.chkStatus = new System.Windows.Forms.CheckBox();
		this.grpStatus = new System.Windows.Forms.GroupBox();
		this.chkApplied = new System.Windows.Forms.CheckBox();
		this.chkActive = new System.Windows.Forms.CheckBox();
		this.chkMemberCode = new System.Windows.Forms.CheckBox();
		this.chkMember = new System.Windows.Forms.CheckBox();
		this.grpMemberCode = new System.Windows.Forms.GroupBox();
		this.UiCustomer = new Candela.uiCtrlCustomerCode();
		this.grpMember = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpMemberFromDate = new System.Windows.Forms.DateTimePicker();
		this.dtpMemberToDate = new System.Windows.Forms.DateTimePicker();
		this.chkSaleDate = new System.Windows.Forms.CheckBox();
		this.grpSales = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtSale2 = new System.Windows.Forms.TextBox();
		this.txtSale1 = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.dtpSaleDateFrom = new System.Windows.Forms.DateTimePicker();
		this.dtpSaleDateTo = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lstArea = new Candela.uiListControl();
		this.lstCity = new Candela.uiListControl();
		this.lstGroups = new Candela.uiListControl();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.grdExporter = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpStatus.SuspendLayout();
		this.grpMemberCode.SuspendLayout();
		this.grpMember.SuspendLayout();
		this.grpSales.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPage1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdExporter).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(4, 1);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(531, 24);
		label2.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "H-01 Customer Report";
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
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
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
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 29);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		size = new System.Drawing.Size(1028, 529);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 0;
		this.TabPgCriteria.Controls.Add(this.btnGenerateExporter);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 503);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateExporter;
		location = new System.Drawing.Point(775, 462);
		button21.Location = location;
		this.btnGenerateExporter.Name = "btnGenerateExporter";
		System.Windows.Forms.Button button22 = this.btnGenerateExporter;
		size = new System.Drawing.Size(237, 39);
		button22.Size = size;
		this.btnGenerateExporter.TabIndex = 4;
		this.btnGenerateExporter.Text = "Generate Exporter";
		this.btnGenerateExporter.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnGenerateReport;
		location = new System.Drawing.Point(775, 424);
		button23.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button24 = this.btnGenerateReport;
		size = new System.Drawing.Size(237, 39);
		button24.Size = size;
		this.btnGenerateReport.TabIndex = 3;
		this.btnGenerateReport.Text = "Generate Report >>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 416);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 2;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = true;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 401);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.lstPercent);
		this.GroupBox3.Controls.Add(this.chkStatus);
		this.GroupBox3.Controls.Add(this.grpStatus);
		this.GroupBox3.Controls.Add(this.chkMemberCode);
		this.GroupBox3.Controls.Add(this.chkMember);
		this.GroupBox3.Controls.Add(this.grpMemberCode);
		this.GroupBox3.Controls.Add(this.grpMember);
		this.GroupBox3.Controls.Add(this.chkSaleDate);
		this.GroupBox3.Controls.Add(this.grpSales);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 151);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.lstPercent.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstPercent.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstPercent.BackColor = System.Drawing.Color.Transparent;
		this.lstPercent.disableWhenChecked = false;
		this.lstPercent.HeadingLabelName = null;
		this.lstPercent.HeadingText = "Member Types";
		Candela.uiListControl obj3 = this.lstPercent;
		location = new System.Drawing.Point(632, 8);
		obj3.Location = location;
		this.lstPercent.Name = "lstPercent";
		this.lstPercent.OnlyActiveShops = false;
		this.lstPercent.ShopOwnerID = null;
		this.lstPercent.ShowAddNewButton = false;
		this.lstPercent.ShowFilterButton = true;
		this.lstPercent.ShowInverse = true;
		this.lstPercent.ShowMagnifierButton = false;
		this.lstPercent.ShowNoCheck = false;
		this.lstPercent.ShowResetAllButton = false;
		this.lstPercent.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstPercent;
		size = new System.Drawing.Size(125, 129);
		obj4.Size = size;
		this.lstPercent.TabIndex = 5;
		this.lstPercent.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.chkStatus.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkStatus;
		location = new System.Drawing.Point(494, 8);
		checkBox.Location = location;
		this.chkStatus.Name = "chkStatus";
		System.Windows.Forms.CheckBox checkBox2 = this.chkStatus;
		size = new System.Drawing.Size(56, 17);
		checkBox2.Size = size;
		this.chkStatus.TabIndex = 0;
		this.chkStatus.Text = "Status";
		this.chkStatus.UseVisualStyleBackColor = true;
		this.grpStatus.Controls.Add(this.chkApplied);
		this.grpStatus.Controls.Add(this.chkActive);
		System.Windows.Forms.GroupBox groupBox5 = this.grpStatus;
		location = new System.Drawing.Point(488, 8);
		groupBox5.Location = location;
		this.grpStatus.Name = "grpStatus";
		System.Windows.Forms.GroupBox groupBox6 = this.grpStatus;
		size = new System.Drawing.Size(138, 40);
		groupBox6.Size = size;
		this.grpStatus.TabIndex = 2;
		this.grpStatus.TabStop = false;
		this.chkApplied.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkApplied;
		location = new System.Drawing.Point(68, 19);
		checkBox3.Location = location;
		this.chkApplied.Name = "chkApplied";
		System.Windows.Forms.CheckBox checkBox4 = this.chkApplied;
		size = new System.Drawing.Size(61, 17);
		checkBox4.Size = size;
		this.chkApplied.TabIndex = 2;
		this.chkApplied.Text = "Applied";
		this.chkApplied.UseVisualStyleBackColor = true;
		this.chkActive.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkActive;
		location = new System.Drawing.Point(6, 19);
		checkBox5.Location = location;
		this.chkActive.Name = "chkActive";
		System.Windows.Forms.CheckBox checkBox6 = this.chkActive;
		size = new System.Drawing.Size(56, 17);
		checkBox6.Size = size;
		this.chkActive.TabIndex = 1;
		this.chkActive.Text = "Active";
		this.chkActive.UseVisualStyleBackColor = true;
		this.chkMemberCode.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkMemberCode;
		location = new System.Drawing.Point(494, 49);
		checkBox7.Location = location;
		this.chkMemberCode.Name = "chkMemberCode";
		System.Windows.Forms.CheckBox checkBox8 = this.chkMemberCode;
		size = new System.Drawing.Size(92, 17);
		checkBox8.Size = size;
		this.chkMemberCode.TabIndex = 0;
		this.chkMemberCode.Text = "Member Code";
		this.chkMemberCode.UseVisualStyleBackColor = true;
		this.chkMember.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkMember;
		location = new System.Drawing.Point(15, 8);
		checkBox9.Location = location;
		this.chkMember.Name = "chkMember";
		System.Windows.Forms.CheckBox checkBox10 = this.chkMember;
		size = new System.Drawing.Size(109, 17);
		checkBox10.Size = size;
		this.chkMember.TabIndex = 0;
		this.chkMember.Text = "Membership Date";
		this.chkMember.UseVisualStyleBackColor = true;
		this.grpMemberCode.Controls.Add(this.UiCustomer);
		System.Windows.Forms.GroupBox groupBox7 = this.grpMemberCode;
		location = new System.Drawing.Point(488, 56);
		groupBox7.Location = location;
		this.grpMemberCode.Name = "grpMemberCode";
		System.Windows.Forms.GroupBox groupBox8 = this.grpMemberCode;
		size = new System.Drawing.Size(138, 40);
		groupBox8.Size = size;
		this.grpMemberCode.TabIndex = 3;
		this.grpMemberCode.TabStop = false;
		this.UiCustomer.Allow_CreditSale_On_AllShops = "False";
		this.UiCustomer.Alternate_Card_No = null;
		this.UiCustomer.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode uiCustomer = this.UiCustomer;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		uiCustomer.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCustomer.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCustomer.Card_Status = false;
		this.UiCustomer.CustomerAddress = null;
		this.UiCustomer.CustomerCreditLimit = 0L;
		this.UiCustomer.CustomerID = 0;
		this.UiCustomer.CustomerName = null;
		this.UiCustomer.CustomerTypeID = 0;
		this.UiCustomer.DiscountPercentage = 0.0;
		this.UiCustomer.EnableCustomerCardSecurity = false;
		this.UiCustomer.EnableSecurity = false;
		Candela.uiCtrlCustomerCode uiCustomer2 = this.UiCustomer;
		System.DateTime expiryDate = new System.DateTime(0L);
		uiCustomer2.ExpiryDate = expiryDate;
		this.UiCustomer.FilterByShopID = 0;
		this.UiCustomer.HaveEndDate = false;
		this.UiCustomer.HelpKeyPressed = false;
		this.UiCustomer.isCreditAllow = false;
		this.UiCustomer.IsHomeDelivery = false;
		this.UiCustomer.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCustomer3 = this.UiCustomer;
		location = new System.Drawing.Point(6, 15);
		uiCustomer3.Location = location;
		this.UiCustomer.Min_PointFor_Redemption = 0;
		this.UiCustomer.Mobile_Network = 0;
		this.UiCustomer.MobilePhone = null;
		this.UiCustomer.Name = "UiCustomer";
		card_Cash_Discount = (this.UiCustomer.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCustomer.Pin_Code = null;
		this.UiCustomer.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCustomer.SelectedCustomerShopID = 0;
		this.UiCustomer.ShowAddCustomer = false;
		this.UiCustomer.ShowOnlyCreditCustomers = false;
		this.UiCustomer.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCustomer4 = this.UiCustomer;
		size = new System.Drawing.Size(127, 20);
		uiCustomer4.Size = size;
		this.UiCustomer.TabIndex = 9;
		this.UiCustomer.Tag = "IsRequired";
		this.UiCustomer.ValidateByIds = false;
		this.grpMember.Controls.Add(this.Label3);
		this.grpMember.Controls.Add(this.Label1);
		this.grpMember.Controls.Add(this.dtpMemberFromDate);
		this.grpMember.Controls.Add(this.dtpMemberToDate);
		System.Windows.Forms.GroupBox groupBox9 = this.grpMember;
		location = new System.Drawing.Point(6, 8);
		groupBox9.Location = location;
		this.grpMember.Name = "grpMember";
		System.Windows.Forms.GroupBox groupBox10 = this.grpMember;
		size = new System.Drawing.Size(175, 81);
		groupBox10.Size = size;
		this.grpMember.TabIndex = 0;
		this.grpMember.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(6, 53);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(55, 13);
		label4.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "End Date:";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(6, 27);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(58, 13);
		label6.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Start Date:";
		this.dtpMemberFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpMemberFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpMemberFromDate;
		location = new System.Drawing.Point(67, 23);
		dateTimePicker.Location = location;
		this.dtpMemberFromDate.Name = "dtpMemberFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpMemberFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker2.Size = size;
		this.dtpMemberFromDate.TabIndex = 2;
		this.dtpMemberToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpMemberToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpMemberToDate;
		location = new System.Drawing.Point(67, 49);
		dateTimePicker3.Location = location;
		this.dtpMemberToDate.Name = "dtpMemberToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpMemberToDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpMemberToDate.TabIndex = 4;
		this.chkSaleDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkSaleDate;
		location = new System.Drawing.Point(196, 8);
		checkBox11.Location = location;
		this.chkSaleDate.Name = "chkSaleDate";
		System.Windows.Forms.CheckBox checkBox12 = this.chkSaleDate;
		size = new System.Drawing.Size(73, 17);
		checkBox12.Size = size;
		this.chkSaleDate.TabIndex = 0;
		this.chkSaleDate.Text = "Sale Date";
		this.chkSaleDate.UseVisualStyleBackColor = true;
		this.grpSales.Controls.Add(this.Label7);
		this.grpSales.Controls.Add(this.Label6);
		this.grpSales.Controls.Add(this.txtSale2);
		this.grpSales.Controls.Add(this.txtSale1);
		this.grpSales.Controls.Add(this.Label4);
		this.grpSales.Controls.Add(this.Label5);
		this.grpSales.Controls.Add(this.dtpSaleDateFrom);
		this.grpSales.Controls.Add(this.dtpSaleDateTo);
		System.Windows.Forms.GroupBox groupBox11 = this.grpSales;
		location = new System.Drawing.Point(187, 8);
		groupBox11.Location = location;
		this.grpSales.Name = "grpSales";
		System.Windows.Forms.GroupBox groupBox12 = this.grpSales;
		size = new System.Drawing.Size(295, 81);
		groupBox12.Size = size;
		this.grpSales.TabIndex = 1;
		this.grpSales.TabStop = false;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(179, 27);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(10, 13);
		label8.Size = size;
		this.Label7.TabIndex = 3;
		this.Label7.Text = "-";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(179, 52);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(10, 13);
		label10.Size = size;
		this.Label6.TabIndex = 7;
		this.Label6.Text = "-";
		System.Windows.Forms.TextBox textBox = this.txtSale2;
		location = new System.Drawing.Point(190, 49);
		textBox.Location = location;
		this.txtSale2.Name = "txtSale2";
		System.Windows.Forms.TextBox textBox2 = this.txtSale2;
		size = new System.Drawing.Size(96, 20);
		textBox2.Size = size;
		this.txtSale2.TabIndex = 8;
		System.Windows.Forms.TextBox textBox3 = this.txtSale1;
		location = new System.Drawing.Point(80, 49);
		textBox3.Location = location;
		this.txtSale1.Name = "txtSale1";
		System.Windows.Forms.TextBox textBox4 = this.txtSale1;
		size = new System.Drawing.Size(96, 20);
		textBox4.Size = size;
		this.txtSale1.TabIndex = 6;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(6, 53);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(66, 13);
		label12.Size = size;
		this.Label4.TabIndex = 5;
		this.Label4.Text = "Sale Range:";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(6, 27);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(68, 13);
		label14.Size = size;
		this.Label5.TabIndex = 1;
		this.Label5.Text = "Date Range:";
		this.dtpSaleDateFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpSaleDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpSaleDateFrom;
		location = new System.Drawing.Point(80, 23);
		dateTimePicker5.Location = location;
		this.dtpSaleDateFrom.Name = "dtpSaleDateFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpSaleDateFrom;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker6.Size = size;
		this.dtpSaleDateFrom.TabIndex = 2;
		this.dtpSaleDateTo.CustomFormat = "dd/MMM/yyyy";
		this.dtpSaleDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpSaleDateTo;
		location = new System.Drawing.Point(190, 23);
		dateTimePicker7.Location = location;
		this.dtpSaleDateTo.Name = "dtpSaleDateTo";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpSaleDateTo;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker8.Size = size;
		this.dtpSaleDateTo.TabIndex = 4;
		this.GroupBox1.Controls.Add(this.lstArea);
		this.GroupBox1.Controls.Add(this.lstCity);
		this.GroupBox1.Controls.Add(this.lstGroups);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(5, 154);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(767, 344);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.lstArea.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstArea.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstArea.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstArea.BackColor = System.Drawing.Color.Transparent;
		this.lstArea.disableWhenChecked = true;
		this.lstArea.HeadingLabelName = null;
		this.lstArea.HeadingText = "Area";
		Candela.uiListControl obj5 = this.lstArea;
		location = new System.Drawing.Point(511, 13);
		obj5.Location = location;
		this.lstArea.Name = "lstArea";
		this.lstArea.OnlyActiveShops = false;
		this.lstArea.ShopOwnerID = null;
		this.lstArea.ShowAddNewButton = false;
		this.lstArea.ShowFilterButton = true;
		this.lstArea.ShowInverse = true;
		this.lstArea.ShowMagnifierButton = false;
		this.lstArea.ShowNoCheck = false;
		this.lstArea.ShowResetAllButton = false;
		this.lstArea.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstArea;
		size = new System.Drawing.Size(248, 325);
		obj6.Size = size;
		this.lstArea.TabIndex = 2;
		this.lstArea.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCity.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCity.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCity.BackColor = System.Drawing.Color.Transparent;
		this.lstCity.disableWhenChecked = true;
		this.lstCity.HeadingLabelName = null;
		this.lstCity.HeadingText = "City";
		Candela.uiListControl obj7 = this.lstCity;
		location = new System.Drawing.Point(257, 13);
		obj7.Location = location;
		this.lstCity.Name = "lstCity";
		this.lstCity.OnlyActiveShops = false;
		this.lstCity.ShopOwnerID = null;
		this.lstCity.ShowAddNewButton = false;
		this.lstCity.ShowFilterButton = true;
		this.lstCity.ShowInverse = true;
		this.lstCity.ShowMagnifierButton = false;
		this.lstCity.ShowNoCheck = false;
		this.lstCity.ShowResetAllButton = false;
		this.lstCity.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstCity;
		size = new System.Drawing.Size(248, 325);
		obj8.Size = size;
		this.lstCity.TabIndex = 1;
		this.lstCity.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstGroups.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstGroups.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstGroups.BackColor = System.Drawing.Color.Transparent;
		this.lstGroups.disableWhenChecked = true;
		this.lstGroups.HeadingLabelName = null;
		this.lstGroups.HeadingText = "Group";
		Candela.uiListControl obj9 = this.lstGroups;
		location = new System.Drawing.Point(5, 13);
		obj9.Location = location;
		this.lstGroups.Name = "lstGroups";
		this.lstGroups.OnlyActiveShops = false;
		this.lstGroups.ShopOwnerID = null;
		this.lstGroups.ShowAddNewButton = false;
		this.lstGroups.ShowFilterButton = true;
		this.lstGroups.ShowInverse = true;
		this.lstGroups.ShowMagnifierButton = false;
		this.lstGroups.ShowNoCheck = false;
		this.lstGroups.ShowResetAllButton = false;
		this.lstGroups.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstGroups;
		size = new System.Drawing.Size(248, 325);
		obj10.Size = size;
		this.lstGroups.TabIndex = 0;
		this.lstGroups.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 503);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox15.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 497);
		groupBox16.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 438);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(999, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabPage1.Controls.Add(this.GroupBox4);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		size = new System.Drawing.Size(1020, 503);
		tabPage2.Size = size;
		this.TabPage1.TabIndex = 2;
		this.TabPage1.Text = "Exporter";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.grdExporter);
		this.GroupBox4.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox4;
		location = new System.Drawing.Point(5, 3);
		groupBox17.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox4;
		size = new System.Drawing.Size(1011, 497);
		groupBox18.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.grdExporter.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdExporter.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdExporter.EmptyRows = true;
		this.grdExporter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdExporter.GroupByBoxVisible = false;
		this.grdExporter.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdExporter;
		location = new System.Drawing.Point(0, 59);
		gridEX3.Location = location;
		this.grdExporter.Name = "grdExporter";
		this.grdExporter.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdExporter;
		size = new System.Drawing.Size(1010, 434);
		gridEX4.Size = size;
		this.grdExporter.TabIndex = 43;
		this.grdExporter.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdExporter.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdExporter;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(999, 28);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 1;
		this.UiCtrlGridBar2.TabStop = false;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.GridEX1;
		location = new System.Drawing.Point(232, 146);
		gridEX5.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.GridEX1;
		size = new System.Drawing.Size(547, 236);
		gridEX6.Size = size;
		this.GridEX1.TabIndex = 6;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(3, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1021, 26);
		panel5.Size = size;
		this.Panel2.TabIndex = 13;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpMemberToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(786, 30);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = null;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(233, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpMemberFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 0;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemberReport";
		this.Text = "H-01 Customer Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpStatus.ResumeLayout(false);
		this.grpStatus.PerformLayout();
		this.grpMemberCode.ResumeLayout(false);
		this.grpMember.ResumeLayout(false);
		this.grpMember.PerformLayout();
		this.grpSales.ResumeLayout(false);
		this.grpSales.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdExporter).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.Panel2.ResumeLayout(false);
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
			lstShopInfo.ListItem.DataSource = null;
			lstShopInfo.ListItem.DisplayMember = "Shop";
			lstShopInfo.ListItem.ValueMember = "Shop ID";
			lstShopInfo.ListItem.DataSource = new AtsInventorySnapshotDal().GetShops(ModUtlVariables.gObjUserInfo);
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

	public void GetAllRecords(string Condition = "")
	{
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
			if (chkMember.Checked)
			{
				grdAllRecords.RootTable.Columns[3].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[3].Visible = false;
			}
			if (!lstGroups.uichkNot.Checked)
			{
				grdAllRecords.RootTable.Columns[4].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[4].Visible = false;
			}
			if (!lstPercent.uichkNot.Checked)
			{
				grdAllRecords.RootTable.Columns[5].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[5].Visible = false;
			}
			if (!lstShopInfo.uichkNot.Checked)
			{
				grdAllRecords.RootTable.Columns[6].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[6].Visible = false;
			}
			if (!lstCity.uichkNot.Checked)
			{
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[8].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
			}
			if (chkStatus.Checked)
			{
				grdAllRecords.RootTable.Columns[9].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[9].Visible = false;
			}
			if (chkSaleDate.Checked)
			{
				grdAllRecords.RootTable.Columns[10].Visible = true;
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[13].Visible = true;
				grdAllRecords.RootTable.Columns[14].Visible = true;
				grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[15].Visible = true;
				grdAllRecords.RootTable.Columns[16].Visible = true;
				grdAllRecords.RootTable.Columns[17].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
			}
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	public void SetConfigurationBaseSetting()
	{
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if ((!lstGroups.uichkNot.Checked && lstGroups.ListItem.SelectedItems.Count == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstGroups.ListItem.Focus();
				return false;
			}
			if ((!lstPercent.uichkNot.Checked && lstPercent.ListItem.SelectedItems.Count == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstPercent.ListItem.Focus();
				return false;
			}
			if ((!lstShopInfo.uichkNot.Checked && lstShopInfo.ListItem.SelectedItems.Count == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if ((chkMemberCode.Checked && UiCustomer.txtCustomerCode.Text.Trim().Length <= 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomerCodeValidation"));
				UiCustomer.txtCustomerCode.Focus();
				return false;
			}
			if (chkStatus.Checked && ((!chkApplied.Checked && !chkActive.Checked) ? true : false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStatusSelectionValidation"));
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

	public void FillModel(string Condition = "")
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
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

	public bool Update(string Condition = "")
	{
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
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
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void FillAllLists()
	{
		try
		{
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			DataTable dataTable3 = null;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString()], "");
			DataTable dataTable4 = filterDataFromDataTable.Table.Copy();
			dataTable4.Rows.RemoveAt(0);
			lstGroups.ListItem.ValueMember = "Member Ship Group ID";
			lstGroups.ListItem.DisplayMember = "Member Ship Group Name";
			lstGroups.ListItem.DataSource = dataTable4;
			string strSql = "SELECT tblDefcities.field_name, tblDefcities.city_id FROM tblDefcities ORDER BY tblDefcities.sort_order, tblDefcities.field_code";
			dataTable2 = new DALReports().GetDataTable(strSql);
			lstCity.ListItem.ValueMember = dataTable2.Columns[1].ColumnName.ToString();
			lstCity.ListItem.DisplayMember = dataTable2.Columns[0].ColumnName.ToString();
			lstCity.ListItem.DataSource = dataTable2;
			strSql = "SELECT tblDefmembertypes.field_name as discount_percentage, tblDefmembertypes.member_type_id FROM tblDefmembertypes ORDER BY discount_percentage";
			dataTable3 = new DALReports().GetDataTable(strSql);
			lstPercent.ListItem.ValueMember = dataTable3.Columns[1].ColumnName.ToString();
			lstPercent.ListItem.DisplayMember = dataTable3.Columns[0].ColumnName.ToString();
			lstPercent.ListItem.DataSource = dataTable3;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowResult()
	{
		ModUtlGlobalFunctions.ShowProgressBar("", this);
		Application.DoEvents();
		BlnSpreadSheet = false;
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				DataTable dataTable3 = new DataTable();
				int num = 0;
				string text = "";
				string text2 = "";
				string right = "";
				string text3 = "";
				string text4 = "yyyy-MM-dd";
				Application.DoEvents();
				text3 = "select member_id,  tblDefShops.ShopMembershipcode + '-' + CASE WHEN len(tblMemberInfo.member_no)    = 1 THEN '00000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 2 THEN '0000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 3 THEN '000' + CONVERT(varchar(20),    tblMemberInfo.member_no)     WHEN Len(tblMemberInfo.member_no)    = 4 THEN '00' + CONVERT(varchar(20),    tblMemberInfo.member_no)       WHEN Len(tblMemberInfo.member_no)     = 5 THEN '0' + CONVERT(varchar(20),    tblMemberInfo.member_no)  ELSE CONVERT(varchar(20),    tblMemberInfo.member_no)    END + '-'+  CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20),tblMemberInfo.card_duplicate_no)     ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END as member_no, tblMemberInfo.member_name, tblMemberInfo.shop_id";
				num += 2;
				if (chkMember.Checked)
				{
					text3 += ", start_date ";
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += " and ";
					}
					text = text + " LEFT(CONVERT(varchar, tblMemberInfo.start_date, 120), 10) >='" + dtpMemberFromDate.Value.Date.ToString("yyyy-MM-dd") + "' and LEFT(CONVERT(varchar, tblMemberInfo.start_date, 120), 10) <='" + dtpMemberToDate.Value.Date.ToString("yyyy-MM-dd") + "' ";
				}
				Application.DoEvents();
				if (!lstGroups.uichkNot.Checked)
				{
					text3 += ", tblGroups.groupName AS [Group]";
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += " and";
					}
					text = text + " tblGroups.group_id in (" + lstGroups.SelectedIDs + ")";
				}
				Application.DoEvents();
				if (!lstPercent.uichkNot.Checked)
				{
					text3 += ", tblDefMemberTypes.discount_percentage as [Discount_Percent]";
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += " and";
					}
					text = text + " tblDefMemberTypes.member_type_id in (" + lstPercent.SelectedIDs + ")";
					num++;
				}
				if (!lstShopInfo.uichkNot.Checked)
				{
					text3 += ", tblDefShops.shop_name  ";
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += " and";
					}
					text = text + " tblmemberinfo.shop_id in (" + lstShopInfo.SelectedIDs + ")";
				}
				Application.DoEvents();
				if (!lstCity.uichkNot.Checked)
				{
					text3 += ", tblDefCities.field_name AS City, tblDefCityAreas.field_name AS Area";
					if (Operators.CompareString(lstCity.SelectedIDs.ToString(), "", TextCompare: false) != 0)
					{
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							text += " and ";
						}
						text = ((lstArea.ListItem.SelectedItems.Count <= 0) ? (text + " tblDefCities.city_id in (" + lstCity.SelectedIDs + ")") : (text + " tblDefCities.city_id in (" + lstCity.SelectedIDs + ") and tblDefCityAreas.City_Area_ID in (" + lstArea.SelectedIDs + ")"));
					}
				}
				Application.DoEvents();
				if (chkStatus.Checked)
				{
					text3 += ",  tblMemberInfo.status";
					if (chkActive.Checked & !chkApplied.Checked)
					{
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							text += " and";
						}
						text += " tblmemberinfo.status='Active'";
					}
					else if (!chkActive.Checked & chkApplied.Checked)
					{
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							text += " and";
						}
						text += " tblmemberinfo.status='Applied'";
					}
					num++;
				}
				Application.DoEvents();
				if (chkMemberCode.Checked)
				{
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text = text;
					}
					try
					{
						text = text + "  and tblmemberinfo.member_id =" + Conversions.ToString(UiCustomer.CustomerID) + "And tblmemberinfo.shop_id=" + Conversions.ToString(UiCustomer.SelectedCustomerShopID) + "";
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
				Application.DoEvents();
				string text5 = text3 + " FROM tblMemberInfo INNER JOIN (Select ENGL_US As groupName,CboID As group_id from cboTableCollection where cboTableName = 'tblDefMamberShipGroups') tblGroups   ON tblMemberInfo.group_id = tblGroups.group_id INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id LEFT OUTER JOIN tblDefCities ON tblMemberInfo.city_ID = tblDefCities.city_id LEFT OUTER JOIN tblDefCityAreas ON tblMemberInfo.City_Area_ID = tblDefCityAreas.City_Area_ID AND tblDefCities.city_id = tblDefcityareas.city_id";
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text = " where " + text;
				}
				text5 += text;
				Application.DoEvents();
				if (chkSaleDate.Checked)
				{
					if ((Conversion.Val(txtSale1.Text) != 0.0) & (Conversion.Val(txtSale2.Text) != 0.0) & (Conversion.Val(txtSale1.Text) <= Conversion.Val(txtSale2.Text)))
					{
						string text6 = "(isnull(SUM(sales.salesamount),0))+isnull(SUM(sales.returnamount),0)-sum(sales.Discount)-sum(sales.Mem_Discount)-sum(sales.mark_discount)+sum(sales.adjustment_amount)";
						right = " having " + text6 + ">=" + Conversions.ToString(Conversion.Val(txtSale1.Text)) + " and " + text6 + "<=" + Conversions.ToString(Conversion.Val(txtSale2.Text));
					}
					if (DateTime.Compare(dtpSaleDateFrom.Value.Date, dtpSaleDateTo.Value.Date) <= 0)
					{
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							text2 += " AND";
						}
						text2 = text2 + " (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) >='" + Strings.Format(dtpSaleDateFrom.Value, text4.ToString()) + "' AND LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <='" + Strings.Format(dtpSaleDateTo.Value, text4) + "')";
					}
					if (Operators.CompareString(text2, "", TextCompare: false) != 0)
					{
						text2 = " Where " + text2;
					}
					Application.DoEvents();
					text3 = "SELECT Sales.memberShopID,sales.member_id, isnull(SUM(sales.salesqty),0) AS TotalSalesQty, isnull(SUM(sales.salesamount),0) AS TotalSalesAmount, isnull(SUM(sales.returnqty),0) AS ReturnQty, isnull(SUM(sales.returnamount),0) AS ReturnAmount, sum(sales.Discount) as discount, sum(sales.Mem_Discount) as memdiscount, sum(sales.mark_discount) as mark_discount, sum(sales.adjustment_amount) as adjDiscount From (";
					Application.DoEvents();
					text3 += " SELECT     tblSales.memberShopID,tblSales.member_id,";
					text3 += "SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0) > 0 THEN (isnull(tblsaleslineitems.qty, 0) ) END )AS SalesQty,";
					text3 += "    SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0) > 0 THEN (isnull(tblsaleslineitems.qty, 0) * tblsaleslineitems.unit_price ) END ) AS SalesAmount,";
					Application.DoEvents();
					Application.DoEvents();
					text3 += " SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0) ) END )AS ReturnQty,";
					text3 += "     SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0) * tblsaleslineitems.unit_price ) END ) AS ReturnAmount,";
					text3 += "     SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) AS discount,";
					text3 += "     SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) AS Mem_Discount,";
					text3 += "     SUM(tblSalesLineItems.product_adj_Discount) AS adjustment_amount, SUM(tblSalesLineItems.product_mkt_Discount) AS mark_discount";
					text3 += " FROM         tblSalesLineItems INNER JOIN";
					text3 += "     tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id INNER JOIN";
					text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(text3 + "     tblDefShops ON tblSales.shop_id = tblDefShops.shop_id", text2), Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0, "", " AND (tblDefShops.shop_id IN (" + lstShopInfo.SelectedIDs + "))")), Interaction.IIf((UiCustomer.txtCustomerCode.Text.Length <= 0) | !chkMemberCode.Checked, "", " AND (tblSales.member_id = " + Conversions.ToString(UiCustomer.CustomerID) + ") and (tblsales.membershopID=" + Conversions.ToString(UiCustomer.SelectedCustomerShopID) + ")")), "  Group by tblSales.memberShopID,tblSales.member_id ) sales"), " group by sales.MemberShopId, sales.member_id"), right));
				}
				string strSql = ((!chkSaleDate.Checked) ? text5 : ("select * from ( " + text5 + " ) CustomerInfo, ( " + text3 + " ) Sales where Customerinfo.member_id= Sales.member_id  AND CustomerInfo.shop_id = Sales.memberShopID "));
				UiCtrlGridBar1.txtGridTitle.Text = "Customer Report";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable4 = new DALReports().GetDataTable(strSql);
				grdAllRecords.DataSource = null;
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = dataTable4;
				if (grdAllRecords.RecordCount > 0)
				{
					TabCategoryWiseSalesReport.SelectTab(TabPgResult);
					Cursor = Cursors.Default;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				else
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			lstGroups.uichkNot.Checked = false;
			lstCity.uichkNot.Checked = false;
			lstArea.uichkNot.Checked = false;
			lstShopInfo.uichkNot.Checked = false;
			lstPercent.uichkNot.Checked = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			chkMember_CheckedChanged(this, null);
			chkMemberCode_CheckedChanged(this, null);
			chkSaleDate_CheckedChanged(this, null);
			chkStatus_CheckedChanged(this, null);
			lstPercent.uichkNot.Checked = false;
			FillAllLists();
			lstShopInfo.ConfigureControl();
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.StartDateTimePicker = dtpMemberFromDate;
			UiCtrlReportTemplate1.EndDateTimePicker = dtpMemberToDate;
			UiCtrlReportTemplate1.ConfigureControl();
			SetConfigurationBaseSetting();
			GetAllRecords();
			lstGroups.ListItem.SelectedIndex = 0;
			if (lstPercent.ListItem.Items.Count > 0)
			{
				lstPercent.ListItem.SelectedIndex = 0;
			}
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

	private void frmSalePersonWiseSalesReport_Activated(object sender, EventArgs e)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
				UiCtrlReportTemplate1.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmSalePersonWiseSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly))
			{
				ShowResult();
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

	private void btnRptPrint_Click(object sender, EventArgs e)
	{
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstCity_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstCity.Name, TextCompare: false) == 0)
			{
				if (uiListControl2.ListItem.SelectedItems.Count > 0)
				{
					string strSql = "SELECT tblDefCityAreas.field_name, tblDefCityAreas.City_Area_ID  FROM tblDefCityAreas INNER JOIN tblDefCities ON tblDefCityAreas.City_ID = tblDefCities.city_id Where (tblDefCityAreas.City_ID in (" + lstCity.SelectedIDs + "))";
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					lstArea.ListItem.DataSource = null;
					lstArea.ListItem.ValueMember = dataTable.Columns[1].ColumnName.ToString();
					lstArea.ListItem.DisplayMember = dataTable.Columns[0].ColumnName.ToString();
					lstArea.ListItem.DataSource = dataTable;
				}
				else
				{
					lstArea.ListItem.DataSource = null;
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

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
	}

	private void RadioButton1_CheckedChanged(object sender, EventArgs e)
	{
		string text = ((RadioButton)sender).Text;
		if (!BlnSpreadSheet)
		{
			return;
		}
		checked
		{
			int num = grdAllRecords.RootTable.Columns.Count - 1;
			int num2 = 4;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if ((Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption.Substring(grdAllRecords.RootTable.Columns[num2].Caption.Length - 3), text, TextCompare: false) == 0) | (Operators.CompareString(text, "All", TextCompare: false) == 0))
					{
						grdAllRecords.RootTable.Columns[num2].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void chkMember_CheckedChanged(object sender, EventArgs e)
	{
		grpMember.Enabled = chkMember.Checked;
	}

	private void chkSaleDate_CheckedChanged(object sender, EventArgs e)
	{
		grpSales.Enabled = chkSaleDate.Checked;
	}

	private void chkStatus_CheckedChanged(object sender, EventArgs e)
	{
		grpStatus.Enabled = chkStatus.Checked;
		if (!chkStatus.Checked)
		{
			chkActive.Checked = false;
			chkApplied.Checked = false;
		}
	}

	private void chkMemberCode_CheckedChanged(object sender, EventArgs e)
	{
		grpMemberCode.Enabled = chkMemberCode.Checked;
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				chkMember.Checked = false;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpMemberFromDate, 365))
				{
					dtpMemberFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddYears(-1);
				}
				dtpMemberToDate.Value = CBOCollectionDAL.GetServerDateTime();
				chkSaleDate.Checked = false;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpSaleDateFrom, 365))
				{
					dtpSaleDateFrom.Value = CBOCollectionDAL.GetServerDateTime().AddYears(-1);
				}
				dtpSaleDateTo.Value = CBOCollectionDAL.GetServerDateTime();
				txtSale1.Text = string.Empty;
				txtSale2.Text = string.Empty;
				chkStatus.Checked = false;
				chkActive.Checked = false;
				chkApplied.Checked = false;
				chkMemberCode.Checked = false;
				UiCustomer.txtCustomerCode.Text = string.Empty;
				lstPercent.DeSelect();
				lstGroups.DeSelect();
				lstCity.DeSelect();
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			else
			{
				chkMember.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkMember.Name)["Key_Values"]);
				chkSaleDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkSaleDate.Name)["Key_Values"]);
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpSaleDateFrom, 365))
				{
					dtpSaleDateFrom.Value = Conversions.ToDate(tbl.Rows.Find(dtpSaleDateFrom.Name)["Key_Values"]);
				}
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpSaleDateTo, 365))
				{
					dtpSaleDateTo.Value = Conversions.ToDate(tbl.Rows.Find(dtpSaleDateTo.Name)["Key_Values"]);
				}
				txtSale1.Text = Conversions.ToString(tbl.Rows.Find(txtSale1.Name)["Key_Values"]);
				txtSale2.Text = Conversions.ToString(tbl.Rows.Find(txtSale2.Name)["Key_Values"]);
				chkStatus.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkStatus.Name)["Key_Values"]);
				chkActive.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkActive.Name)["Key_Values"]);
				chkApplied.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkApplied.Name)["Key_Values"]);
				chkMemberCode.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkMemberCode.Name)["Key_Values"]);
				lstPercent.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstPercent.Name)["Key_Values"]));
				lstGroups.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstGroups.Name)["Key_Values"]));
				lstCity.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstCity.Name)["Key_Values"]));
				lstArea.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstArea.Name)["Key_Values"]));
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

	private void txtsale1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
		{
			e.Handled = false;
		}
	}

	private void btnGenerateExporter_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly))
			{
				GenerateExporter();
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

	private void GenerateExporter()
	{
		ModUtlGlobalFunctions.ShowProgressBar("", this);
		Application.DoEvents();
		BlnSpreadSheet = false;
		try
		{
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = new DataTable();
			int num = 0;
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "yyyy-MM-dd";
			Application.DoEvents();
			text4 = "SELECT     dbo.tblMemberInfo.member_name AS [Customer Name], dbo.tblDefMemberTypes.field_name AS [Customer Type], dbo.tblMemberInfo.gender Gender, dbo.tblMemberInfo.credit_limit AS [Credit Limit],  0 AS [Opening Balance], dbo.tblDefCities.field_name AS City, dbo.tblDefCityAreas.field_name AS Area, dbo.tblMemberInfo.phone_Res [Phone Res.], dbo.tblMemberInfo.phone_Off [Phone Off.],   dbo.tblMemberInfo.phone_Mobile [Mobile No.], dbo.tblMemberInfo.email Email, dbo.tblMemberInfo.member_occupation [Occupation], dbo.tblMemberInfo.alternate_card_no [Alternate Card No.], dbo.tblMemberInfo.Cust_Address Address,   dbo.tblMemberInfo.nic_no [CNIC No.], dbo.tblMemberInfo.CustomerTitle Title, ISNULL(cboTableCollection.ENGL_US, '') AS [Mobile Network], cboGroup.[Member Ship Group Name] AS [Customer Group], tblMemberInfo.expiry_date [Expiry Date],  RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2),   dbo.tblMemberInfo.card_duplicate_no), 2) AS [Customer No.]  FROM         dbo.tblMemberInfo INNER JOIN  dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id LEFT OUTER JOIN  dbo.tblDefCityAreas ON dbo.tblMemberInfo.City_Area_ID = dbo.tblDefCityAreas.city_area_id LEFT OUTER JOIN  dbo.tblDefCities ON dbo.tblMemberInfo.city_ID = dbo.tblDefCities.city_id LEFT OUTER JOIN  (SELECT     CboID, ENGL_US  FROM          dbo.cboTableCollection AS cboTableCollection_2  WHERE      (CboTableName = 'cboMobileNetworks')) AS cboTableCollection ON cboTableCollection.CboID = dbo.tblMemberInfo.Mobile_Network LEFT OUTER JOIN  (SELECT     CboID, ENGL_US AS [Member Ship Group Name]  FROM          dbo.cboTableCollection AS cboTableCollection_1  WHERE      (CboTableName = 'tblDefMamberShipGroups')) AS cboGroup ON cboGroup.CboID = dbo.tblMemberInfo.group_id INNER JOIN  dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id";
			if (chkMember.Checked)
			{
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text += " and ";
				}
				text = text + " LEFT(CONVERT(varchar, tblMemberInfo.start_date, 120), 10) >='" + dtpMemberFromDate.Value.Date.ToString("yyyy-MM-dd") + "' and LEFT(CONVERT(varchar, tblMemberInfo.start_date, 120), 10) <='" + dtpMemberToDate.Value.Date.ToString("yyyy-MM-dd") + "' ";
			}
			Application.DoEvents();
			if (!lstGroups.uichkNot.Checked)
			{
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text += " and";
				}
				text = text + " tblMemberInfo.group_id in (" + lstGroups.SelectedIDs + ")";
			}
			Application.DoEvents();
			if (!lstPercent.uichkNot.Checked)
			{
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text += " and";
				}
				text = text + " tblDefMemberTypes.member_type_id in (" + lstPercent.SelectedIDs + ")";
			}
			if (!lstShopInfo.uichkNot.Checked)
			{
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text += " and";
				}
				text = text + " tblmemberinfo.shop_id in (" + lstShopInfo.SelectedIDs + ")";
			}
			Application.DoEvents();
			if (!lstCity.uichkNot.Checked && Operators.CompareString(lstCity.SelectedIDs.ToString(), "", TextCompare: false) != 0)
			{
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text += " and ";
				}
				text = ((lstArea.ListItem.SelectedItems.Count <= 0) ? (text + " tblDefCities.city_id in (" + lstCity.SelectedIDs + ")") : (text + " tblDefCities.city_id in (" + lstCity.SelectedIDs + ") and tblDefCityAreas.City_Area_ID in (" + lstArea.SelectedIDs + ")"));
			}
			Application.DoEvents();
			if (chkStatus.Checked)
			{
				if (chkActive.Checked & !chkApplied.Checked)
				{
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += " and";
					}
					text += " tblmemberinfo.status='Active'";
				}
				else if (!chkActive.Checked & chkApplied.Checked)
				{
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text += " and";
					}
					text += " tblmemberinfo.status='Applied'";
				}
				num = checked(num + 1);
			}
			Application.DoEvents();
			if (chkMemberCode.Checked)
			{
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text = text;
				}
				try
				{
					text = text + "  and tblmemberinfo.member_id =" + Conversions.ToString(UiCustomer.CustomerID) + "And tblmemberinfo.shop_id=" + Conversions.ToString(UiCustomer.SelectedCustomerShopID) + "";
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			Application.DoEvents();
			if (Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				text = " where " + text;
			}
			string strSql = text4 + text;
			Application.DoEvents();
			UiCtrlGridBar1.txtGridTitle.Text = "Customer Exporter";
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable4 = new DALReports().GetDataTable(strSql);
			grdExporter.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
			grdExporter.DataSource = dataTable4;
			grdExporter.RetrieveStructure();
			if (grdExporter.RecordCount > 0)
			{
				TabCategoryWiseSalesReport.SelectTab(TabPage1);
				Cursor = Cursors.Default;
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				ApplyGridSettingsExporter();
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			else
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				Cursor = Cursors.Default;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void ApplyGridSettingsExporter(string Condition = "")
	{
		try
		{
			grdExporter.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdExporter.RootTable.TotalRow = InheritableBoolean.False;
			grdExporter.AllowEdit = InheritableBoolean.False;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdExporter", grdExporter);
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
