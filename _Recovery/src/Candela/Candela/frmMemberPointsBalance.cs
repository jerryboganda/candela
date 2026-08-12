using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMemberPointsBalance : Form, IGeneral
{
	private enum EnumMemberPoints
	{
		ID,
		CustomerNo,
		CustomerName,
		Shop,
		Contact,
		HouseAddress,
		points,
		OnePointprice,
		NetValue,
		CustomerID,
		ShopID
	}

	public enum EnumDataMode
	{
		New,
		Edit,
		Disabled,
		ReadOnly
	}

	public enum EnumTabPage
	{
		TabpgOpeningBalnce,
		TabPgOpeningBlanceLoader
	}

	public enum EnumOpeingBlncLoader
	{
		ExsistingCardNO,
		EarnedPoints,
		OnePointPrice
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabCustomerComplaint")]
	private TabControl _tabCustomerComplaint;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtPointBlnc")]
	private TextBox _txtPointBlnc;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtContact")]
	private TextBox _txtContact;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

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

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("txtShop")]
	private TextBox _txtShop;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("grpMultiCustomers")]
	private GroupBox _grpMultiCustomers;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("cmbShop")]
	private ComboBox _cmbShop;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grdCustomerLoader")]
	private GridEX _grdCustomerLoader;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("txtOnePointPrice")]
	private TextBox _txtOnePointPrice;

	[AccessedThroughProperty("lblonePointPrice")]
	private Label _lblonePointPrice;

	[AccessedThroughProperty("rdoCardNo")]
	private RadioButton _rdoCardNo;

	[AccessedThroughProperty("rdoCsutomerNo")]
	private RadioButton _rdoCsutomerNo;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnCustomerDefinition")]
	private ToolStripMenuItem _btnCustomerDefinition;

	[AccessedThroughProperty("btnMembershipPolicy")]
	private ToolStripMenuItem _btnMembershipPolicy;

	[AccessedThroughProperty("btnMemberLoyaltyClubPointsReport")]
	private ToolStripMenuItem _btnMemberLoyaltyClubPointsReport;

	private NameValueCollection mobjControlList;

	private MemberPointsModal mobjModel;

	private int intPkId;

	private int shopID;

	private int customerID;

	private int Resolved;

	private Color gobjPointsBalance;

	private EnumDataMode lastMode;

	internal virtual TabControl tabCustomerComplaint
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabCustomerComplaint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tabCustomerComplaint_SelectedIndexChanged;
			if (_tabCustomerComplaint != null)
			{
				_tabCustomerComplaint.SelectedIndexChanged -= value2;
			}
			_tabCustomerComplaint = value;
			if (_tabCustomerComplaint != null)
			{
				_tabCustomerComplaint.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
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

	internal virtual TextBox txtPointBlnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPointBlnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPointBlnc = value;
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

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlCustomerCode.Customer obj = UiCtrlCustomerCode_GetCustomer;
			if (_UiCtrlCustomerCode != null)
			{
				_UiCtrlCustomerCode.GetCustomer -= obj;
			}
			_UiCtrlCustomerCode = value;
			if (_UiCtrlCustomerCode != null)
			{
				_UiCtrlCustomerCode.GetCustomer += obj;
			}
		}
	}

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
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

	internal virtual TextBox txtContact
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtContact = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_CellUpdated;
			EventHandler value3 = grdAllRecords_SelectionChanged1;
			ColumnActionEventHandler value4 = grdAllRecords_CellEdited;
			CancelEventHandler value5 = grdAllRecords_AddingRecord;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated -= value2;
				_grdAllRecords.SelectionChanged -= value3;
				_grdAllRecords.CellEdited -= value4;
				_grdAllRecords.AddingRecord -= value5;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated += value2;
				_grdAllRecords.SelectionChanged += value3;
				_grdAllRecords.CellEdited += value4;
				_grdAllRecords.AddingRecord += value5;
			}
		}
	}

	internal virtual TextBox txtShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtShop = value;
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

	internal virtual GroupBox grpMultiCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMultiCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMultiCustomers = value;
		}
	}

	internal virtual Label lblShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShop = value;
		}
	}

	internal virtual ComboBox cmbShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShop = value;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual GridEX grdCustomerLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCustomerLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdCustomerLoader = value;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual TextBox txtOnePointPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOnePointPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOnePointPrice = value;
		}
	}

	internal virtual Label lblonePointPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblonePointPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblonePointPrice = value;
		}
	}

	internal virtual RadioButton rdoCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoCardNo_CheckedChanged;
			if (_rdoCardNo != null)
			{
				_rdoCardNo.CheckedChanged -= value2;
			}
			_rdoCardNo = value;
			if (_rdoCardNo != null)
			{
				_rdoCardNo.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoCsutomerNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoCsutomerNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoCsutomerNo_CheckedChanged;
			if (_rdoCsutomerNo != null)
			{
				_rdoCsutomerNo.CheckedChanged -= value2;
			}
			_rdoCsutomerNo = value;
			if (_rdoCsutomerNo != null)
			{
				_rdoCsutomerNo.CheckedChanged += value2;
			}
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnCustomerDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerDefinition_Click;
			if (_btnCustomerDefinition != null)
			{
				_btnCustomerDefinition.Click -= value2;
			}
			_btnCustomerDefinition = value;
			if (_btnCustomerDefinition != null)
			{
				_btnCustomerDefinition.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnMembershipPolicy
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMembershipPolicy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMembershipPolicy_Click;
			if (_btnMembershipPolicy != null)
			{
				_btnMembershipPolicy.Click -= value2;
			}
			_btnMembershipPolicy = value;
			if (_btnMembershipPolicy != null)
			{
				_btnMembershipPolicy.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnMemberLoyaltyClubPointsReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMemberLoyaltyClubPointsReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMemberLoyaltyClubPointsReport_Click;
			if (_btnMemberLoyaltyClubPointsReport != null)
			{
				_btnMemberLoyaltyClubPointsReport.Click -= value2;
			}
			_btnMemberLoyaltyClubPointsReport = value;
			if (_btnMemberLoyaltyClubPointsReport != null)
			{
				_btnMemberLoyaltyClubPointsReport.Click += value2;
			}
		}
	}

	public frmMemberPointsBalance()
	{
		base.FormClosing += frmMemberPointsBalance_FormClosing;
		base.KeyDown += frmMemberPointsBalance_KeyDown;
		base.Load += frmMemberPointsBalance_Load;
		__ENCAddToList(this);
		gobjPointsBalance = Color.FromArgb(255, 255, 224);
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
		this.tabCustomerComplaint = new System.Windows.Forms.TabControl();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.grpMultiCustomers = new System.Windows.Forms.GroupBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.lblShop = new System.Windows.Forms.Label();
		this.cmbShop = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtShop = new System.Windows.Forms.TextBox();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtContact = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtPointBlnc = new System.Windows.Forms.TextBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.lblTitle = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.rdoCardNo = new System.Windows.Forms.RadioButton();
		this.rdoCsutomerNo = new System.Windows.Forms.RadioButton();
		this.txtOnePointPrice = new System.Windows.Forms.TextBox();
		this.lblonePointPrice = new System.Windows.Forms.Label();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdCustomerLoader = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCustomerDefinition = new System.Windows.Forms.ToolStripMenuItem();
		this.btnMembershipPolicy = new System.Windows.Forms.ToolStripMenuItem();
		this.btnMemberLoyaltyClubPointsReport = new System.Windows.Forms.ToolStripMenuItem();
		this.tabCustomerComplaint.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox6.SuspendLayout();
		this.grpMultiCustomers.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerLoader).BeginInit();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.tabCustomerComplaint.Controls.Add(this.TabPage2);
		this.tabCustomerComplaint.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.tabCustomerComplaint;
		System.Drawing.Point location = new System.Drawing.Point(-2, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabCustomerComplaint;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabCustomerComplaint.Name = "tabCustomerComplaint";
		System.Windows.Forms.TabControl tabControl3 = this.tabCustomerComplaint;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabCustomerComplaint.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabCustomerComplaint;
		System.Drawing.Size size = new System.Drawing.Size(1028, 545);
		tabControl4.Size = size;
		this.tabCustomerComplaint.TabIndex = 0;
		this.TabPage2.BackColor = System.Drawing.Color.Transparent;
		this.TabPage2.Controls.Add(this.GroupBox7);
		this.TabPage2.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPage = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage2;
		size = new System.Drawing.Size(1020, 519);
		tabPage2.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Member Points Balance";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox7;
		location = new System.Drawing.Point(3, 179);
		groupBox.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox7;
		size = new System.Drawing.Size(1016, 337);
		groupBox2.Size = size;
		this.GroupBox7.TabIndex = 0;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 50);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1014, 287);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 7;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar obj = this.UiCtrlGridBar;
		location = new System.Drawing.Point(6, 14);
		obj.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj2 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(996, 25);
		obj2.Size = size;
		this.UiCtrlGridBar.TabIndex = 6;
		this.UiCtrlGridBar.TabStop = false;
		this.GroupBox6.Controls.Add(this.grpMultiCustomers);
		this.GroupBox6.Controls.Add(this.Label2);
		this.GroupBox6.Controls.Add(this.txtShop);
		this.GroupBox6.Controls.Add(this.txtAddress);
		this.GroupBox6.Controls.Add(this.Label1);
		this.GroupBox6.Controls.Add(this.UiCtrlCustomerCode);
		this.GroupBox6.Controls.Add(this.txtCustomerName);
		this.GroupBox6.Controls.Add(this.Label3);
		this.GroupBox6.Controls.Add(this.txtContact);
		this.GroupBox6.Controls.Add(this.Label6);
		this.GroupBox6.Controls.Add(this.txtPointBlnc);
		this.GroupBox6.Controls.Add(this.Label22);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(1011, 170);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.grpMultiCustomers.Controls.Add(this.btnSearch);
		this.grpMultiCustomers.Controls.Add(this.lblShop);
		this.grpMultiCustomers.Controls.Add(this.cmbShop);
		System.Windows.Forms.GroupBox groupBox5 = this.grpMultiCustomers;
		location = new System.Drawing.Point(510, 9);
		groupBox5.Location = location;
		this.grpMultiCustomers.Name = "grpMultiCustomers";
		System.Windows.Forms.GroupBox groupBox6 = this.grpMultiCustomers;
		size = new System.Drawing.Size(501, 155);
		groupBox6.Size = size;
		this.grpMultiCustomers.TabIndex = 43;
		this.grpMultiCustomers.TabStop = false;
		this.grpMultiCustomers.Text = "Selection Criteria";
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(65, 48);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnSearch.TabIndex = 2;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.lblShop.AutoSize = true;
		System.Windows.Forms.Label label = this.lblShop;
		location = new System.Drawing.Point(10, 28);
		label.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label2 = this.lblShop;
		size = new System.Drawing.Size(37, 13);
		label2.Size = size;
		this.lblShop.TabIndex = 1;
		this.lblShop.Text = "Shops";
		this.cmbShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbShop;
		location = new System.Drawing.Point(65, 20);
		comboBox.Location = location;
		this.cmbShop.Name = "cmbShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShop;
		size = new System.Drawing.Size(199, 21);
		comboBox2.Size = size;
		this.cmbShop.TabIndex = 0;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(8, 49);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(63, 13);
		label4.Size = size;
		this.Label2.TabIndex = 42;
		this.Label2.Text = "Shop Name";
		this.txtShop.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox = this.txtShop;
		location = new System.Drawing.Point(113, 46);
		textBox.Location = location;
		this.txtShop.Name = "txtShop";
		this.txtShop.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtShop;
		size = new System.Drawing.Size(391, 20);
		textBox2.Size = size;
		this.txtShop.TabIndex = 41;
		this.txtShop.TabStop = false;
		this.txtAddress.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox3 = this.txtAddress;
		location = new System.Drawing.Point(112, 96);
		textBox3.Location = location;
		this.txtAddress.Name = "txtAddress";
		this.txtAddress.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtAddress;
		size = new System.Drawing.Size(392, 20);
		textBox4.Size = size;
		this.txtAddress.TabIndex = 3;
		this.txtAddress.TabStop = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(10, 101);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(45, 13);
		label6.Size = size;
		this.Label1.TabIndex = 40;
		this.Label1.Text = "Address";
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj3 = this.UiCtrlCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj3.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Card_Status = false;
		this.UiCtrlCustomerCode.CustomerAddress = null;
		this.UiCtrlCustomerCode.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode.CustomerID = 0;
		this.UiCtrlCustomerCode.CustomerName = null;
		this.UiCtrlCustomerCode.CustomerTypeID = 0;
		this.UiCtrlCustomerCode.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode.EnableSecurity = false;
		Candela.uiCtrlCustomerCode obj4 = this.UiCtrlCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj4.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsHomeDelivery = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj5 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(114, 17);
		obj5.Location = location;
		this.UiCtrlCustomerCode.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode.Mobile_Network = 0;
		this.UiCtrlCustomerCode.MobilePhone = null;
		this.UiCtrlCustomerCode.Name = "UiCtrlCustomerCode";
		this.UiCtrlCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Pin_Code = null;
		this.UiCtrlCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode.ShowAddCustomer = false;
		this.UiCtrlCustomerCode.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj6 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(120, 20);
		obj6.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 0;
		this.UiCtrlCustomerCode.Tag = null;
		this.UiCtrlCustomerCode.ValidateByIds = false;
		this.txtCustomerName.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox5 = this.txtCustomerName;
		location = new System.Drawing.Point(235, 17);
		textBox5.Location = location;
		this.txtCustomerName.Name = "txtCustomerName";
		this.txtCustomerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtCustomerName;
		size = new System.Drawing.Size(269, 20);
		textBox6.Size = size;
		this.txtCustomerName.TabIndex = 0;
		this.txtCustomerName.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(8, 23);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(68, 13);
		label8.Size = size;
		this.Label3.TabIndex = 38;
		this.Label3.Text = "Customer No";
		this.txtContact.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox7 = this.txtContact;
		location = new System.Drawing.Point(113, 71);
		textBox7.Location = location;
		this.txtContact.Name = "txtContact";
		this.txtContact.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtContact;
		size = new System.Drawing.Size(391, 20);
		textBox8.Size = size;
		this.txtContact.TabIndex = 2;
		this.txtContact.TabStop = false;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(9, 76);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(44, 13);
		label10.Size = size;
		this.Label6.TabIndex = 34;
		this.Label6.Text = "Contact";
		this.txtPointBlnc.BackColor = System.Drawing.SystemColors.InactiveBorder;
		System.Windows.Forms.TextBox textBox9 = this.txtPointBlnc;
		location = new System.Drawing.Point(112, 121);
		textBox9.Location = location;
		this.txtPointBlnc.MaxLength = 8;
		this.txtPointBlnc.Name = "txtPointBlnc";
		this.txtPointBlnc.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtPointBlnc;
		size = new System.Drawing.Size(120, 20);
		textBox10.Size = size;
		this.txtPointBlnc.TabIndex = 4;
		this.txtPointBlnc.TabStop = false;
		this.txtPointBlnc.Tag = "";
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label22;
		location = new System.Drawing.Point(8, 129);
		label11.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label12 = this.Label22;
		size = new System.Drawing.Size(78, 13);
		label12.Size = size;
		this.Label22.TabIndex = 15;
		this.Label22.Text = "Points Balance";
		this.TabPage1.Controls.Add(this.lblTitle);
		this.TabPage1.Controls.Add(this.Panel3);
		this.TabPage1.Controls.Add(this.Panel2);
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage3.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage4 = this.TabPage1;
		size = new System.Drawing.Size(1020, 519);
		tabPage4.Size = size;
		this.TabPage1.TabIndex = 2;
		this.TabPage1.Text = "Customer Opening Balance Loader";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.AutoSize = true;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label13 = this.lblTitle;
		location = new System.Drawing.Point(3, 6);
		label13.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label14 = this.lblTitle;
		size = new System.Drawing.Size(338, 24);
		label14.Size = size;
		this.lblTitle.TabIndex = 5;
		this.lblTitle.Tag = "";
		this.lblTitle.Text = "Customer Opening Balance Loader";
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.rdoCardNo);
		this.Panel3.Controls.Add(this.rdoCsutomerNo);
		this.Panel3.Controls.Add(this.txtOnePointPrice);
		this.Panel3.Controls.Add(this.lblonePointPrice);
		this.Panel3.Controls.Add(this.btnHelp);
		this.Panel3.Controls.Add(this.btnLoadFile);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(1, 35);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(1013, 39);
		panel2.Size = size;
		this.Panel3.TabIndex = 4;
		this.rdoCardNo.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoCardNo;
		location = new System.Drawing.Point(802, 12);
		radioButton.Location = location;
		this.rdoCardNo.Name = "rdoCardNo";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoCardNo;
		size = new System.Drawing.Size(112, 17);
		radioButton2.Size = size;
		this.rdoCardNo.TabIndex = 6;
		this.rdoCardNo.Text = "Alternate Card No.";
		this.rdoCardNo.UseVisualStyleBackColor = true;
		this.rdoCsutomerNo.AutoSize = true;
		this.rdoCsutomerNo.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoCsutomerNo;
		location = new System.Drawing.Point(692, 12);
		radioButton3.Location = location;
		this.rdoCsutomerNo.Name = "rdoCsutomerNo";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoCsutomerNo;
		size = new System.Drawing.Size(89, 17);
		radioButton4.Size = size;
		this.rdoCsutomerNo.TabIndex = 5;
		this.rdoCsutomerNo.TabStop = true;
		this.rdoCsutomerNo.Text = "Customer No.";
		this.rdoCsutomerNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox11 = this.txtOnePointPrice;
		location = new System.Drawing.Point(90, 9);
		textBox11.Location = location;
		this.txtOnePointPrice.MaxLength = 9;
		this.txtOnePointPrice.Name = "txtOnePointPrice";
		this.txtOnePointPrice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox12 = this.txtOnePointPrice;
		size = new System.Drawing.Size(100, 20);
		textBox12.Size = size;
		this.txtOnePointPrice.TabIndex = 4;
		this.txtOnePointPrice.Text = "0";
		this.lblonePointPrice.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblonePointPrice;
		location = new System.Drawing.Point(3, 12);
		label15.Location = location;
		this.lblonePointPrice.Name = "lblonePointPrice";
		System.Windows.Forms.Label label16 = this.lblonePointPrice;
		size = new System.Drawing.Size(81, 13);
		label16.Size = size;
		this.lblonePointPrice.TabIndex = 3;
		this.lblonePointPrice.Text = "One Point Price";
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button3 = this.btnHelp;
		location = new System.Drawing.Point(547, 7);
		button3.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button4 = this.btnHelp;
		size = new System.Drawing.Size(22, 23);
		button4.Size = size;
		this.btnHelp.TabIndex = 1;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnLoadFile;
		location = new System.Drawing.Point(464, 3);
		button5.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button6 = this.btnLoadFile;
		size = new System.Drawing.Size(82, 31);
		button6.Size = size;
		this.btnLoadFile.TabIndex = 0;
		this.btnLoadFile.Text = "Load File....";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdCustomerLoader);
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(1, 76);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(1013, 437);
		panel4.Size = size;
		this.Panel2.TabIndex = 3;
		this.grdCustomerLoader.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdCustomerLoader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCustomerLoader.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdCustomerLoader;
		location = new System.Drawing.Point(3, 34);
		gridEX3.Location = location;
		this.grdCustomerLoader.Name = "grdCustomerLoader";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdCustomerLoader;
		size = new System.Drawing.Size(1005, 390);
		gridEX4.Size = size;
		this.grdCustomerLoader.TabIndex = 23;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdCustomerLoader;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1005, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.Panel1.Controls.Add(this.ToolStrip2);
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
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(1, 540);
		panel5.Location = location;
		System.Windows.Forms.Panel panel6 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel6.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel7 = this.Panel1;
		size = new System.Drawing.Size(1025, 50);
		panel7.Size = size;
		this.Panel1.TabIndex = 8;
		this.btnExit.ImageIndex = 4;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.ImageIndex = 5;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.ImageIndex = 1;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.ImageIndex = 9;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.ImageIndex = 2;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.ImageIndex = 8;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.ImageIndex = 3;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.ImageIndex = 6;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.ImageIndex = 10;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.ImageIndex = 7;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(701, 5);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 56;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.btnCustomerDefinition, this.btnMembershipPolicy, this.btnMemberLoyaltyClubPointsReport });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnCustomerDefinition.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerDefinition.Name = "btnCustomerDefinition";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCustomerDefinition;
		size = new System.Drawing.Size(288, 22);
		toolStripMenuItem.Size = size;
		this.btnCustomerDefinition.Text = "Customer Definition";
		this.btnMembershipPolicy.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnMembershipPolicy.Name = "btnMembershipPolicy";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnMembershipPolicy;
		size = new System.Drawing.Size(288, 22);
		toolStripMenuItem2.Size = size;
		this.btnMembershipPolicy.Text = "Membership Policy";
		this.btnMemberLoyaltyClubPointsReport.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnMemberLoyaltyClubPointsReport.Name = "btnMemberLoyaltyClubPointsReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnMemberLoyaltyClubPointsReport;
		size = new System.Drawing.Size(288, 22);
		toolStripMenuItem3.Size = size;
		this.btnMemberLoyaltyClubPointsReport.Text = "N02-Member Loyalty Club Points Report";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 591);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabCustomerComplaint);
		this.KeyPreview = true;
		this.Name = "frmMemberPointsBalance";
		this.Text = "Member Points Balance";
		this.tabCustomerComplaint.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.grpMultiCustomers.ResumeLayout(false);
		this.grpMultiCustomers.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdCustomerLoader).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "#########." + new string('0', 2)));
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].Width = 250;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].Width = 100;
			grdAllRecords.RootTable.Columns[4].Width = 100;
			grdAllRecords.RootTable.Columns[5].Width = 300;
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].FormatString = "";
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "#########." + new string('0', 2)));
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "#########." + new string('0', 2)));
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				if ((column.Index == 6) | (column.Index == 7))
				{
					column.CellStyle.BackColor = gobjPointsBalance;
				}
			}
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				lastMode = (EnumDataMode)Mode;
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				lastMode = (EnumDataMode)Mode;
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
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				lastMode = (EnumDataMode)Mode;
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
					btnDelete.Enabled = false;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				lastMode = (EnumDataMode)Mode;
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
				UiCtrlGridBar.btnExport.Enabled = false;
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
				FillModel();
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					Cursor = Cursors.WaitCursor;
					if (new MemberPointsDAL().Deleted(mobjModel, txtShop.Text))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						grdAllRecords_SelectionChanged1(null, null);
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
				Cursor = Cursors.Arrow;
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
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()]).Copy();
			cmbShop.DisplayMember = "Shop Name";
			cmbShop.ValueMember = "Shop ID";
			cmbShop.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			DataTable dataTable = new DataTable();
			if (tabCustomerComplaint.SelectedIndex == 0)
			{
				grdAllRecords.UpdateData();
				dataTable = ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified);
				if (dataTable != null)
				{
					mobjModel = new MemberPointsModal();
					MemberPointsModal memberPointsModal = mobjModel;
					foreach (DataRow row in dataTable.Rows)
					{
						MemberPointsCustomers memberPointsCustomers = new MemberPointsCustomers();
						MemberPointsCustomers memberPointsCustomers2 = memberPointsCustomers;
						memberPointsCustomers2.Id = Conversions.ToInteger(row[0]);
						memberPointsCustomers2.MemberID = Conversions.ToInteger(row[9]);
						memberPointsCustomers2.MemberShopID = Conversions.ToInteger(row[10]);
						memberPointsCustomers2.earnedPoints = Conversions.ToString(row[6]);
						memberPointsCustomers2.Pointsvalue = Conversions.ToString(row[8]);
						memberPointsCustomers2 = null;
						memberPointsModal.ListOfCustomers.Add(memberPointsCustomers);
					}
					memberPointsModal = null;
				}
				else
				{
					mobjModel = null;
				}
				return;
			}
			dataTable = (DataTable)grdCustomerLoader.DataSource;
			mobjModel = new MemberPointsModal();
			MemberPointsModal memberPointsModal2 = mobjModel;
			foreach (DataRow row2 in dataTable.Rows)
			{
				MemberPointsCustomers memberPointsCustomers3 = new MemberPointsCustomers();
				MemberPointsCustomers memberPointsCustomers4 = memberPointsCustomers3;
				memberPointsCustomers4.exsistingCardNo = row2[0].ToString().Trim();
				memberPointsCustomers4.earnedPoints = Conversions.ToString(row2[1]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[2].ToString(), string.Empty, TextCompare: false) == 0)
				{
					memberPointsCustomers4.OnePointPrice = 0.0;
				}
				else
				{
					memberPointsCustomers4.OnePointPrice = Conversions.ToDouble(Interaction.IIf(!Conversions.ToBoolean(Convert.ToBoolean(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[2]))).ToString().Trim()), RuntimeHelpers.GetObjectValue(row2[2]), 0));
				}
				if (memberPointsCustomers4.OnePointPrice == 0.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOnePointPrice.Text, string.Empty, TextCompare: false) != 0)
				{
					memberPointsCustomers4.OnePointPrice = Conversions.ToDouble(txtOnePointPrice.Text);
				}
				memberPointsCustomers4 = null;
				memberPointsModal2.ListOfCustomers.Add(memberPointsCustomers3);
			}
			memberPointsModal2 = null;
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

	public void GetAllRecords(string SearchCondition = "")
	{
		try
		{
			string strSearchCondition = default(string);
			if ((cmbShop.SelectedIndex > 0 && UiCtrlCustomerCode.CustomerID > 0) ? true : false)
			{
				strSearchCondition = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" AND dbo.tblMemberInfo.shop_id =", cmbShop.SelectedValue), " and dbo.tblMemberInfo.member_id="), UiCtrlCustomerCode.CustomerID), ""));
			}
			else if ((cmbShop.SelectedIndex > 0 && UiCtrlCustomerCode.CustomerID == 0) ? true : false)
			{
				strSearchCondition = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" AND dbo.tblMemberInfo.shop_id =", cmbShop.SelectedValue), ""));
			}
			else if ((cmbShop.SelectedIndex == 0 && UiCtrlCustomerCode.CustomerID > 0 && UiCtrlCustomerCode.Text.ToString().Length > 0) ? true : false)
			{
				strSearchCondition = " AND dbo.tblMemberInfo.shop_id =" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + " AND dbo.tblMemberInfo.member_id=" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + "";
			}
			DataTable dataSource = new MemberPointsDAL().ReadCurrentCustomersOpeningBalance(strSearchCondition);
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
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

	void IGeneral.GetAllRecords(string SearchCondition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(SearchCondition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (tabCustomerComplaint.SelectedIndex != 1)
			{
				goto IL_00d5;
			}
			if (grdCustomerLoader.RowCount != 0)
			{
				if (grdCustomerLoader.RootTable.Columns.Count != 3)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgExcelFileFormat"));
					result = false;
					return result;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOnePointPrice.Text, string.Empty, TextCompare: false) != 0 && !Versioned.IsNumeric(txtOnePointPrice.Text))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgonepointpricevalue"));
					txtOnePointPrice.Focus();
					result = false;
					return result;
				}
				goto IL_00d5;
			}
			ModUtlGlobalFunctions.ShowInformationMessage("Load a valid excel file first");
			goto end_IL_0002;
			IL_00d5:
			FillModel();
			result = true;
			return result;
			end_IL_0002:;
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
			ActiveControl = UiCtrlCustomerCode.txtCustomerCode;
			intPkId = 0;
			UiCtrlCustomerCode.Text = string.Empty;
			txtAddress.Text = string.Empty;
			txtShop.Text = string.Empty;
			txtPointBlnc.Text = string.Empty;
			txtCustomerName.Text = string.Empty;
			txtContact.Text = string.Empty;
			UiCtrlCustomerCode.CustomerID = 0;
			UiCtrlCustomerCode.CustomerName = string.Empty;
			UiCtrlCustomerCode.FilterByShopID = 0;
			UiCtrlCustomerCode.Text = string.Empty;
			cmbShop.SelectedIndex = 0;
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					Cursor = Cursors.WaitCursor;
					if (tabCustomerComplaint.SelectedIndex == 0)
					{
						if (new MemberPointsDAL().InsertData(mobjModel))
						{
							GetAllRecords();
						}
					}
					else
					{
						int num = default(int);
						if (rdoCardNo.Checked)
						{
							num = new MemberPointsDAL().AddCustomerLoaderData(mobjModel, ModUtlVariables.gstrReportPath);
						}
						else if (rdoCsutomerNo.Checked)
						{
							num = new MemberPointsDAL().AddCustomerLoaderDataCustomerNo(mobjModel, ModUtlVariables.gstrReportPath);
						}
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadSuccessfully"));
						if (num != 0)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(num) + " " + ModUtlGlobalFunctions.GetMessageString("gMsgCustomerLog") + " " + Application.StartupPath + "\\CustomerLog.txt");
						}
					}
					GetAllRecords();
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
		finally
		{
			Cursor = Cursors.Arrow;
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						Cursor = Cursors.WaitCursor;
						shopID = Conversions.ToInteger(grdAllRecords.GetValue(10));
						customerID = Conversions.ToInteger(grdAllRecords.GetValue(9));
						if (new MemberPointsDAL().InsertData(mobjModel))
						{
							UiCtrlCustomerCode.Text = "";
							UiCtrlCustomerCode.SelectedCustomerShopID = 0;
							UiCtrlCustomerCode.CustomerID = 0;
							int num = default(int);
							int num2 = default(int);
							if (grdAllRecords.RecordCount > 0)
							{
								num = Conversions.ToInteger(grdAllRecords.GetValue(9));
								num2 = Conversions.ToInteger(grdAllRecords.GetValue(10));
							}
							GetAllRecords();
							int num3 = grdAllRecords.RowCount - 1;
							int num4 = 0;
							while (true)
							{
								int num5 = num4;
								int num6 = num3;
								if (num5 > num6)
								{
									break;
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num4).Cells[9].Value, num, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num4).Cells[10].Value, num2, TextCompare: false)) ? true : false)
								{
									grdAllRecords.Row = num4;
									break;
								}
								num4++;
							}
							grdAllRecords_SelectionChanged1(null, null);
							if (ModUtlVariables.gblnShowAfterUpdateMessages)
							{
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
							}
						}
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
			finally
			{
				Cursor = Cursors.Arrow;
			}
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdAllRecords_SelectionChanged1(null, null);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSearch.Name, TextCompare: false) == 0)
			{
				UiCtrlCustomerCode.Text = "";
				UiCtrlCustomerCode.SelectedCustomerShopID = 0;
				UiCtrlCustomerCode.CustomerID = 0;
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

	private void frmMemberPointsBalance_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMemberPointsBalance_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				btnSave.Focus();
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				btnUpdate.Focus();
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
					grdAllRecords_SelectionChanged1(null, null);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Member Points Opening Balance");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMemberPointsBalance_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetButtonImages();
			GetAllRecords();
			ReSetControls();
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

	private void UiCtrlCustomerCode_GetCustomer(uiCtrlCustomerCode sender)
	{
		try
		{
			txtCustomerName.Text = string.Empty;
			txtShop.Text = string.Empty;
			txtAddress.Text = string.Empty;
			txtContact.Text = string.Empty;
			if (UiCtrlCustomerCode.txtCustomerCode.Text.Length > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text, string.Empty, TextCompare: false) == 0)
			{
				txtCustomerName.Text = UiCtrlCustomerCode.CustomerName;
				shopID = UiCtrlCustomerCode.SelectedCustomerShopID;
				customerID = UiCtrlCustomerCode.CustomerID;
				string strSearchCondition = " AND dbo.tblMemberInfo.shop_id =" + Conversions.ToString(shopID) + " and dbo.tblMemberInfo.member_id=" + Conversions.ToString(customerID) + "";
				DataTable dataTable = new MemberPointsDAL().ReadCurrentCustomersOpeningBalance(strSearchCondition);
				if (dataTable.Rows.Count > 0)
				{
					txtShop.Text = dataTable.Rows[0]["Shop Name"].ToString();
					txtAddress.Text = dataTable.Rows[0]["Address"].ToString();
					txtContact.Text = dataTable.Rows[0]["Mobile Nomber"].ToString();
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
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

	private void btnFirst_Click(object sender, EventArgs e)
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
					if (grdAllRecords.Row != grdAllRecords.RowCount && grdAllRecords.Row >= 0)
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
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_AddingRecord(object sender, CancelEventArgs e)
	{
	}

	private void grdAllRecords_CellEdited(object sender, ColumnActionEventArgs e)
	{
	}

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(7))))
			{
				grdAllRecords.SetValue(7, 0);
			}
			else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(6))))
			{
				grdAllRecords.SetValue(6, 0);
			}
			grdAllRecords.UpdateData();
			if ((e.Column.Index == 7) | (e.Column.Index == 6))
			{
				grdAllRecords.SetValue(8, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(grdAllRecords.GetValue(6), grdAllRecords.GetValue(7)));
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

	private void grdAllRecords_SelectionChanged1(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.GetRow() != null && grdAllRecords.GetRow().RowType != RowType.TotalRow && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				UiCtrlCustomerCode.CustomerID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(9).ToString()), " ", grdAllRecords.GetValue(9).ToString()));
				UiCtrlCustomerCode.CustomerName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
				UiCtrlCustomerCode.SelectedCustomerShopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(10).ToString()), " ", grdAllRecords.GetValue(10).ToString()));
				UiCtrlCustomerCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
				txtCustomerName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
				txtShop.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
				txtContact.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), " ", grdAllRecords.GetValue(4).ToString()));
				txtAddress.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
				txtPointBlnc.Text = grdAllRecords.GetRow().Cells[6].Text;
				txtPointBlnc.Text = txtPointBlnc.Text.Replace("$", "");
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgOpeningBalanceHelp"));
			Button button = btnHelp;
			string caption = stringBuilder.ToString();
			Point location = new Point(checked(btnHelp.Location.X + 150), 175);
			Help.ShowPopup(button, caption, location);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void proReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0)))
			{
				empty2 = OpenFileDialog1.FileName;
				empty = ((!File.Exists(empty2 + ".xlsx")) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\""));
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("Customer");
				oleDbDataAdapter.Fill(dataTable);
				grdCustomerLoader.DataSource = dataTable;
				grdCustomerLoader.RetrieveStructure();
				ApplyGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidSourceFileFormat"));
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		try
		{
			OpenFileDialog1.FileName = "";
			OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt";
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else
				{
					proReadExcelFile();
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

	private void GetTextFileData()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
			if (dataSet != null)
			{
				grdCustomerLoader.DataSource = dataSet.Tables["MyDataTable"];
				grdCustomerLoader.RetrieveStructure();
				ApplyGridSettings();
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
			Cursor = Cursors.Arrow;
		}
	}

	private void GetTextFileData2()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
			if (dataSet != null)
			{
				grdCustomerLoader.DataSource = dataSet.Tables["MyDataTable"];
				grdCustomerLoader.RetrieveStructure();
				ApplyGridSettings();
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
			Cursor = Cursors.Arrow;
		}
	}

	private void tabCustomerComplaint_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (tabCustomerComplaint.SelectedIndex == 1)
			{
				btnSave.Enabled = true;
				btnCancel.Enabled = false;
				btnDelete.Enabled = false;
				btnUpdate.Enabled = false;
				btnNew.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnFirst.Enabled = false;
				btnLast.Enabled = false;
			}
			else
			{
				ApplySecurity((global::Utility.Utility.EnumDataMode)lastMode);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void rdoCardNo_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoCardNo.Checked)
			{
				rdoCsutomerNo.Checked = false;
			}
			else
			{
				rdoCsutomerNo.Checked = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rdoCsutomerNo_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoCsutomerNo.Checked)
			{
				rdoCardNo.Checked = false;
			}
			else
			{
				rdoCardNo.Checked = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnCustomerDefinition_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustomerInfo);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnMembershipPolicy_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmMembershipPolicy);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnMemberLoyaltyClubPointsReport_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmCustPointsEarnedRedeemdRpt);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
