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
public class frmCustomerCardActivation : Form, IGeneral
{
	private enum EnumMultiCardActivation
	{
		MemberID,
		Member_Type_ID,
		CustomerNO,
		Member_Name,
		ShopID,
		City,
		PhoneMobile,
		PhoneRes,
		CustAddress,
		CustomerNIC,
		Check
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabControl2")]
	private TabControl _TabControl2;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Search")]
	private Button _Search;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtArea")]
	private TextBox _txtArea;

	[AccessedThroughProperty("txtCity")]
	private TextBox _txtCity;

	[AccessedThroughProperty("txtMobileNO")]
	private TextBox _txtMobileNO;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnSendSMS")]
	private Button _btnSendSMS;

	[AccessedThroughProperty("txtHomeNO")]
	private TextBox _txtHomeNO;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtNIC")]
	private MaskedTextBox _txtNIC;

	[AccessedThroughProperty("chkApproved")]
	private CheckBox _chkApproved;

	[AccessedThroughProperty("btnRequestToActivate")]
	private Button _btnRequestToActivate;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("btnChangePinNo")]
	private Button _btnChangePinNo;

	[AccessedThroughProperty("lblMemebershipNo")]
	private Label _lblMemebershipNo;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("btnReset")]
	private Button _btnReset;

	[AccessedThroughProperty("TabPgMultiCard")]
	private TabPage _TabPgMultiCard;

	[AccessedThroughProperty("btnMultiSendSMS")]
	private Button _btnMultiSendSMS;

	[AccessedThroughProperty("BtnMultiRequestForApproval")]
	private Button _BtnMultiRequestForApproval;

	[AccessedThroughProperty("btnMultiActivate")]
	private Button _btnMultiActivate;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("cmdSearch")]
	private Button _cmdSearch;

	[AccessedThroughProperty("ChkSelectAll")]
	private CheckBox _ChkSelectAll;

	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	[AccessedThroughProperty("lblType")]
	private Label _lblType;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grdPinCodes")]
	private GridEX _grdPinCodes;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtSearchCNIC")]
	private MaskedTextBox _txtSearchCNIC;

	[AccessedThroughProperty("UiCtrlCustomerCode2")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode2;

	[AccessedThroughProperty("btnShowPinCode")]
	private Button _btnShowPinCode;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("btnChnagePinCode")]
	private Button _btnChnagePinCode;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnMemberCardApproval")]
	private ToolStripMenuItem _btnMemberCardApproval;

	private NameValueCollection mobjControlList;

	private CardActivationModel mobjModel;

	private int intPkId;

	private string randomNUm;

	private Customer mobjModelCustomer;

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

	internal virtual TabControl TabControl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabControl2_SelectedIndexChanged;
			if (_TabControl2 != null)
			{
				_TabControl2.SelectedIndexChanged -= value2;
			}
			_TabControl2 = value;
			if (_TabControl2 != null)
			{
				_TabControl2.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage3 = value;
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

	internal virtual Button Search
	{
		[DebuggerNonUserCode]
		get
		{
			return _Search;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Search_Click;
			if (_Search != null)
			{
				_Search.Click -= value2;
			}
			_Search = value;
			if (_Search != null)
			{
				_Search.Click += value2;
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

	internal virtual TextBox txtArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtArea = value;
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

	internal virtual TextBox txtMobileNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobileNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMobileNO = value;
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

	internal virtual Button btnSendSMS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSendSMS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSendSMS_Click;
			if (_btnSendSMS != null)
			{
				_btnSendSMS.Click -= value2;
			}
			_btnSendSMS = value;
			if (_btnSendSMS != null)
			{
				_btnSendSMS.Click += value2;
			}
		}
	}

	internal virtual TextBox txtHomeNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHomeNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHomeNO = value;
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

	internal virtual MaskedTextBox txtNIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNIC = value;
		}
	}

	internal virtual CheckBox chkApproved
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkApproved;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkApproved = value;
		}
	}

	internal virtual Button btnRequestToActivate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRequestToActivate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnRequestToActivate = value;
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

	internal virtual Button btnChangePinNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnChangePinNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnChangePinNo_Click;
			if (_btnChangePinNo != null)
			{
				_btnChangePinNo.Click -= value2;
			}
			_btnChangePinNo = value;
			if (_btnChangePinNo != null)
			{
				_btnChangePinNo.Click += value2;
			}
		}
	}

	internal virtual Label lblMemebershipNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemebershipNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemebershipNo = value;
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

	internal virtual Button btnReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnReset_Click;
			if (_btnReset != null)
			{
				_btnReset.Click -= value2;
			}
			_btnReset = value;
			if (_btnReset != null)
			{
				_btnReset.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPgMultiCard
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgMultiCard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgMultiCard = value;
		}
	}

	internal virtual Button btnMultiSendSMS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMultiSendSMS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMultiSendSMS_Click;
			if (_btnMultiSendSMS != null)
			{
				_btnMultiSendSMS.Click -= value2;
			}
			_btnMultiSendSMS = value;
			if (_btnMultiSendSMS != null)
			{
				_btnMultiSendSMS.Click += value2;
			}
		}
	}

	internal virtual Button BtnMultiRequestForApproval
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnMultiRequestForApproval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRequestToActivate_Click;
			if (_BtnMultiRequestForApproval != null)
			{
				_BtnMultiRequestForApproval.Click -= value2;
			}
			_BtnMultiRequestForApproval = value;
			if (_BtnMultiRequestForApproval != null)
			{
				_BtnMultiRequestForApproval.Click += value2;
			}
		}
	}

	internal virtual Button btnMultiActivate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMultiActivate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMultiActivate_Click;
			if (_btnMultiActivate != null)
			{
				_btnMultiActivate.Click -= value2;
			}
			_btnMultiActivate = value;
			if (_btnMultiActivate != null)
			{
				_btnMultiActivate.Click += value2;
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

	internal virtual Button cmdSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdSearch_Click;
			if (_cmdSearch != null)
			{
				_cmdSearch.Click -= value2;
			}
			_cmdSearch = value;
			if (_cmdSearch != null)
			{
				_cmdSearch.Click += value2;
			}
		}
	}

	internal virtual CheckBox ChkSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkSelectAll_CheckedChanged;
			if (_ChkSelectAll != null)
			{
				_ChkSelectAll.CheckedChanged -= value2;
			}
			_ChkSelectAll = value;
			if (_ChkSelectAll != null)
			{
				_ChkSelectAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbType = value;
		}
	}

	internal virtual Label lblType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblType = value;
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

	internal virtual GridEX grdPinCodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdPinCodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdPinCodes_CellUpdated;
			if (_grdPinCodes != null)
			{
				_grdPinCodes.CellUpdated -= value2;
			}
			_grdPinCodes = value;
			if (_grdPinCodes != null)
			{
				_grdPinCodes.CellUpdated += value2;
			}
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

	internal virtual MaskedTextBox txtSearchCNIC
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchCNIC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchCNIC = value;
		}
	}

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlCustomerCode2 = value;
		}
	}

	internal virtual Button btnShowPinCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowPinCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowPinCode_Click;
			if (_btnShowPinCode != null)
			{
				_btnShowPinCode.Click -= value2;
			}
			_btnShowPinCode = value;
			if (_btnShowPinCode != null)
			{
				_btnShowPinCode.Click += value2;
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

	internal virtual Button btnChnagePinCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnChnagePinCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnChnagePinCode_Click;
			if (_btnChnagePinCode != null)
			{
				_btnChnagePinCode.Click -= value2;
			}
			_btnChnagePinCode = value;
			if (_btnChnagePinCode != null)
			{
				_btnChnagePinCode.Click += value2;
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

	internal virtual ToolStripMenuItem btnMemberCardApproval
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMemberCardApproval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMemberCardApproval_Click;
			if (_btnMemberCardApproval != null)
			{
				_btnMemberCardApproval.Click -= value2;
			}
			_btnMemberCardApproval = value;
			if (_btnMemberCardApproval != null)
			{
				_btnMemberCardApproval.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmCustomerCardActivation()
	{
		base.FormClosing += frmCustomerCardActivation_FormClosing;
		base.KeyDown += frmCustomerCardActivation_KeyDown;
		base.Load += frmCustomerCardActivation_Load;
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnChnagePinCode = new System.Windows.Forms.Button();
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
		this.btnMultiSendSMS = new System.Windows.Forms.Button();
		this.BtnMultiRequestForApproval = new System.Windows.Forms.Button();
		this.btnMultiActivate = new System.Windows.Forms.Button();
		this.TabControl2 = new System.Windows.Forms.TabControl();
		this.TabPgMultiCard = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.ChkSelectAll = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.lblType = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
		this.cmdSearch = new System.Windows.Forms.Button();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnChangePinNo = new System.Windows.Forms.Button();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnRequestToActivate = new System.Windows.Forms.Button();
		this.txtHomeNO = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnSendSMS = new System.Windows.Forms.Button();
		this.txtArea = new System.Windows.Forms.TextBox();
		this.txtCity = new System.Windows.Forms.TextBox();
		this.txtMobileNO = new System.Windows.Forms.TextBox();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnReset = new System.Windows.Forms.Button();
		this.lblMemebershipNo = new System.Windows.Forms.Label();
		this.chkApproved = new System.Windows.Forms.CheckBox();
		this.txtNIC = new System.Windows.Forms.MaskedTextBox();
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.Search = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.grdPinCodes = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtSearchCNIC = new System.Windows.Forms.MaskedTextBox();
		this.UiCtrlCustomerCode2 = new Candela.uiCtrlCustomerCode();
		this.btnShowPinCode = new System.Windows.Forms.Button();
		this.Label10 = new System.Windows.Forms.Label();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnMemberCardApproval = new System.Windows.Forms.ToolStripMenuItem();
		this.Panel1.SuspendLayout();
		this.TabControl2.SuspendLayout();
		this.TabPgMultiCard.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.TabPage3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPinCodes).BeginInit();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.ToolStrip2);
		this.Panel1.Controls.Add(this.btnChnagePinCode);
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
		System.Drawing.Point location = new System.Drawing.Point(0, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1021, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		this.btnChnagePinCode.Enabled = false;
		this.btnChnagePinCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnChnagePinCode;
		location = new System.Drawing.Point(858, 4);
		button.Location = location;
		this.btnChnagePinCode.Name = "btnChnagePinCode";
		System.Windows.Forms.Button button2 = this.btnChnagePinCode;
		size = new System.Drawing.Size(113, 43);
		button2.Size = size;
		this.btnChnagePinCode.TabIndex = 11;
		this.btnChnagePinCode.Text = "Change Pin Code";
		this.btnChnagePinCode.UseVisualStyleBackColor = true;
		this.btnExit.ImageIndex = 5;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(973, 2);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.ImageIndex = 6;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 12;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.ImageIndex = 2;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 10;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.ImageIndex = 10;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 13;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.ImageIndex = 3;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 9;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.ImageIndex = 9;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 14;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.ImageIndex = 1;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 8;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.ImageIndex = 7;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 15;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.ImageIndex = 0;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 7;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.ImageIndex = 8;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 6;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.btnMultiSendSMS.Enabled = false;
		this.btnMultiSendSMS.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.btnMultiSendSMS;
		location = new System.Drawing.Point(219, 388);
		button23.Location = location;
		this.btnMultiSendSMS.Name = "btnMultiSendSMS";
		System.Windows.Forms.Button button24 = this.btnMultiSendSMS;
		size = new System.Drawing.Size(85, 35);
		button24.Size = size;
		this.btnMultiSendSMS.TabIndex = 27;
		this.btnMultiSendSMS.Text = "Send SMS";
		this.btnMultiSendSMS.UseVisualStyleBackColor = true;
		this.BtnMultiRequestForApproval.Enabled = false;
		this.BtnMultiRequestForApproval.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button btnMultiRequestForApproval = this.BtnMultiRequestForApproval;
		location = new System.Drawing.Point(6, 388);
		btnMultiRequestForApproval.Location = location;
		this.BtnMultiRequestForApproval.Name = "BtnMultiRequestForApproval";
		System.Windows.Forms.Button btnMultiRequestForApproval2 = this.BtnMultiRequestForApproval;
		size = new System.Drawing.Size(121, 35);
		btnMultiRequestForApproval2.Size = size;
		this.BtnMultiRequestForApproval.TabIndex = 25;
		this.BtnMultiRequestForApproval.Text = "Request for Approval";
		this.BtnMultiRequestForApproval.UseVisualStyleBackColor = true;
		this.btnMultiActivate.Enabled = false;
		this.btnMultiActivate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this.btnMultiActivate;
		location = new System.Drawing.Point(130, 388);
		button25.Location = location;
		this.btnMultiActivate.Name = "btnMultiActivate";
		System.Windows.Forms.Button button26 = this.btnMultiActivate;
		size = new System.Drawing.Size(85, 35);
		button26.Size = size;
		this.btnMultiActivate.TabIndex = 26;
		this.btnMultiActivate.Text = "Activate";
		this.btnMultiActivate.UseVisualStyleBackColor = true;
		this.TabControl2.Controls.Add(this.TabPgMultiCard);
		this.TabControl2.Controls.Add(this.TabPage3);
		this.TabControl2.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl2;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl2;
		margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.TabControl2.Name = "TabControl2";
		System.Windows.Forms.TabControl tabControl3 = this.TabControl2;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.TabControl2.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.TabControl2;
		size = new System.Drawing.Size(1021, 555);
		tabControl4.Size = size;
		this.TabControl2.TabIndex = 0;
		this.TabPgMultiCard.Controls.Add(this.GroupBox3);
		this.TabPgMultiCard.Controls.Add(this.GroupBox4);
		System.Windows.Forms.TabPage tabPgMultiCard = this.TabPgMultiCard;
		location = new System.Drawing.Point(4, 22);
		tabPgMultiCard.Location = location;
		this.TabPgMultiCard.Name = "TabPgMultiCard";
		System.Windows.Forms.TabPage tabPgMultiCard2 = this.TabPgMultiCard;
		size = new System.Drawing.Size(1013, 529);
		tabPgMultiCard2.Size = size;
		this.TabPgMultiCard.TabIndex = 1;
		this.TabPgMultiCard.Text = "Multiple Customer Card Activation";
		this.TabPgMultiCard.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.ChkSelectAll);
		this.GroupBox3.Controls.Add(this.btnMultiSendSMS);
		this.GroupBox3.Controls.Add(this.grdAllRecords);
		this.GroupBox3.Controls.Add(this.BtnMultiRequestForApproval);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox3.Controls.Add(this.btnMultiActivate);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(3, 103);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1006, 425);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		this.ChkSelectAll.AutoSize = true;
		this.ChkSelectAll.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox chkSelectAll = this.ChkSelectAll;
		location = new System.Drawing.Point(914, 17);
		chkSelectAll.Location = location;
		this.ChkSelectAll.Name = "ChkSelectAll";
		System.Windows.Forms.CheckBox chkSelectAll2 = this.ChkSelectAll;
		size = new System.Drawing.Size(75, 19);
		chkSelectAll2.Size = size;
		this.ChkSelectAll.TabIndex = 28;
		this.ChkSelectAll.Text = "Select All";
		this.ChkSelectAll.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(10, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(983, 344);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(908, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox4.Controls.Add(this.cmbType);
		this.GroupBox4.Controls.Add(this.cmbStatus);
		this.GroupBox4.Controls.Add(this.lblType);
		this.GroupBox4.Controls.Add(this.lblStatus);
		this.GroupBox4.Controls.Add(this.Label9);
		this.GroupBox4.Controls.Add(this.UiCtrlCustomerCode1);
		this.GroupBox4.Controls.Add(this.cmdSearch);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(1006, 112);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[3] { "Pending", "Approved", "Activated" });
		System.Windows.Forms.ComboBox comboBox = this.cmbType;
		location = new System.Drawing.Point(113, 43);
		comboBox.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbType;
		size = new System.Drawing.Size(106, 21);
		comboBox2.Size = size;
		this.cmbType.TabIndex = 16;
		this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbStatus.FormattingEnabled = true;
		this.cmbStatus.Items.AddRange(new object[3] { "Pending", "Approved", "Activated" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbStatus;
		location = new System.Drawing.Point(113, 73);
		comboBox3.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbStatus;
		size = new System.Drawing.Size(106, 21);
		comboBox4.Size = size;
		this.cmbStatus.TabIndex = 16;
		this.lblType.AutoSize = true;
		System.Windows.Forms.Label label = this.lblType;
		location = new System.Drawing.Point(13, 48);
		label.Location = location;
		this.lblType.Name = "lblType";
		System.Windows.Forms.Label label2 = this.lblType;
		size = new System.Drawing.Size(78, 13);
		label2.Size = size;
		this.lblType.TabIndex = 15;
		this.lblType.Text = "Customer Type";
		this.lblStatus.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblStatus;
		location = new System.Drawing.Point(13, 78);
		label3.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label4 = this.lblStatus;
		size = new System.Drawing.Size(37, 13);
		label4.Size = size;
		this.lblStatus.TabIndex = 15;
		this.lblStatus.Text = "Status";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label9;
		location = new System.Drawing.Point(14, 18);
		label5.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label6 = this.Label9;
		size = new System.Drawing.Size(71, 13);
		label6.Size = size;
		this.Label9.TabIndex = 0;
		this.Label9.Text = "Customer No.";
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
		location = new System.Drawing.Point(113, 15);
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
		this.UiCtrlCustomerCode1.ShowAddCustomer = false;
		this.UiCtrlCustomerCode1.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode1.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode5 = this.UiCtrlCustomerCode1;
		size = new System.Drawing.Size(217, 20);
		uiCtrlCustomerCode5.Size = size;
		this.UiCtrlCustomerCode1.TabIndex = 1;
		this.UiCtrlCustomerCode1.Tag = "IsRequired";
		this.UiCtrlCustomerCode1.ValidateByIds = false;
		System.Windows.Forms.Button button27 = this.cmdSearch;
		location = new System.Drawing.Point(238, 72);
		button27.Location = location;
		this.cmdSearch.Name = "cmdSearch";
		System.Windows.Forms.Button button28 = this.cmdSearch;
		size = new System.Drawing.Size(66, 26);
		button28.Size = size;
		this.cmdSearch.TabIndex = 4;
		this.cmdSearch.Tag = "HideText";
		this.cmdSearch.Text = "Search";
		this.cmdSearch.UseVisualStyleBackColor = true;
		this.TabPage3.BackColor = System.Drawing.Color.Transparent;
		this.TabPage3.Controls.Add(this.GroupBox2);
		this.TabPage3.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.TabPage3;
		margin = new System.Windows.Forms.Padding(0);
		tabPage2.Margin = margin;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage3 = this.TabPage3;
		size = new System.Drawing.Size(1013, 529);
		tabPage3.Size = size;
		this.TabPage3.TabIndex = 0;
		this.TabPage3.Text = "Change Pin Code";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnChangePinNo);
		this.GroupBox2.Controls.Add(this.txtAddress);
		this.GroupBox2.Controls.Add(this.Label7);
		this.GroupBox2.Controls.Add(this.btnRequestToActivate);
		this.GroupBox2.Controls.Add(this.txtHomeNO);
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.btnSendSMS);
		this.GroupBox2.Controls.Add(this.txtArea);
		this.GroupBox2.Controls.Add(this.txtCity);
		this.GroupBox2.Controls.Add(this.txtMobileNO);
		this.GroupBox2.Controls.Add(this.txtCustomerName);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(8, 81);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 268);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Customer Information";
		this.btnChangePinNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this.btnChangePinNo;
		location = new System.Drawing.Point(221, 174);
		button29.Location = location;
		this.btnChangePinNo.Name = "btnChangePinNo";
		System.Windows.Forms.Button button30 = this.btnChangePinNo;
		size = new System.Drawing.Size(114, 35);
		button30.Size = size;
		this.btnChangePinNo.TabIndex = 24;
		this.btnChangePinNo.Text = "Change Pin Code";
		this.btnChangePinNo.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtAddress;
		location = new System.Drawing.Point(122, 96);
		textBox.Location = location;
		this.txtAddress.Name = "txtAddress";
		this.txtAddress.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtAddress;
		size = new System.Drawing.Size(298, 20);
		textBox2.Size = size;
		this.txtAddress.TabIndex = 23;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(20, 103);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(52, 13);
		label8.Size = size;
		this.Label7.TabIndex = 22;
		this.Label7.Text = "Address";
		this.btnRequestToActivate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this.btnRequestToActivate;
		location = new System.Drawing.Point(122, 174);
		button31.Location = location;
		this.btnRequestToActivate.Name = "btnRequestToActivate";
		System.Windows.Forms.Button button32 = this.btnRequestToActivate;
		size = new System.Drawing.Size(121, 35);
		button32.Size = size;
		this.btnRequestToActivate.TabIndex = 4;
		this.btnRequestToActivate.Text = "Request for Approval";
		this.btnRequestToActivate.UseVisualStyleBackColor = true;
		this.btnRequestToActivate.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtHomeNO;
		location = new System.Drawing.Point(122, 70);
		textBox3.Location = location;
		this.txtHomeNO.Name = "txtHomeNO";
		this.txtHomeNO.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtHomeNO;
		size = new System.Drawing.Size(298, 20);
		textBox4.Size = size;
		this.txtHomeNO.TabIndex = 19;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(18, 77);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(63, 13);
		label10.Size = size;
		this.Label6.TabIndex = 8;
		this.Label6.Text = "Home No.";
		this.btnSendSMS.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button33 = this.btnSendSMS;
		location = new System.Drawing.Point(337, 174);
		button33.Location = location;
		this.btnSendSMS.Name = "btnSendSMS";
		System.Windows.Forms.Button button34 = this.btnSendSMS;
		size = new System.Drawing.Size(85, 35);
		button34.Size = size;
		this.btnSendSMS.TabIndex = 5;
		this.btnSendSMS.Text = "Send SMS";
		this.btnSendSMS.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtArea;
		location = new System.Drawing.Point(122, 148);
		textBox5.Location = location;
		this.txtArea.Name = "txtArea";
		this.txtArea.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtArea;
		size = new System.Drawing.Size(298, 20);
		textBox6.Size = size;
		this.txtArea.TabIndex = 21;
		System.Windows.Forms.TextBox textBox7 = this.txtCity;
		location = new System.Drawing.Point(122, 122);
		textBox7.Location = location;
		this.txtCity.Name = "txtCity";
		this.txtCity.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtCity;
		size = new System.Drawing.Size(298, 20);
		textBox8.Size = size;
		this.txtCity.TabIndex = 20;
		System.Windows.Forms.TextBox textBox9 = this.txtMobileNO;
		location = new System.Drawing.Point(122, 44);
		textBox9.Location = location;
		this.txtMobileNO.Name = "txtMobileNO";
		this.txtMobileNO.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtMobileNO;
		size = new System.Drawing.Size(298, 20);
		textBox10.Size = size;
		this.txtMobileNO.TabIndex = 18;
		System.Windows.Forms.TextBox textBox11 = this.txtCustomerName;
		location = new System.Drawing.Point(122, 18);
		textBox11.Location = location;
		this.txtCustomerName.Name = "txtCustomerName";
		this.txtCustomerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtCustomerName;
		size = new System.Drawing.Size(298, 20);
		textBox12.Size = size;
		this.txtCustomerName.TabIndex = 17;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(20, 155);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(33, 13);
		label12.Size = size;
		this.Label5.TabIndex = 4;
		this.Label5.Text = "Area";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(20, 129);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(28, 13);
		label14.Size = size;
		this.Label4.TabIndex = 3;
		this.Label4.Text = "City";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(18, 51);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(68, 13);
		label16.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Mobile No.";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label2;
		location = new System.Drawing.Point(18, 25);
		label17.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label18 = this.Label2;
		size = new System.Drawing.Size(95, 13);
		label18.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Customer Name";
		this.GroupBox1.Controls.Add(this.btnReset);
		this.GroupBox1.Controls.Add(this.lblMemebershipNo);
		this.GroupBox1.Controls.Add(this.chkApproved);
		this.GroupBox1.Controls.Add(this.txtNIC);
		this.GroupBox1.Controls.Add(this.UiCtrlCustomerCode);
		this.GroupBox1.Controls.Add(this.Search);
		this.GroupBox1.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(8, 1);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(1001, 74);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button35 = this.btnReset;
		location = new System.Drawing.Point(346, 42);
		button35.Location = location;
		this.btnReset.Name = "btnReset";
		System.Windows.Forms.Button button36 = this.btnReset;
		size = new System.Drawing.Size(75, 23);
		button36.Size = size;
		this.btnReset.TabIndex = 14;
		this.btnReset.Text = "Reset";
		this.btnReset.UseVisualStyleBackColor = true;
		this.lblMemebershipNo.AutoSize = true;
		this.lblMemebershipNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.lblMemebershipNo;
		location = new System.Drawing.Point(18, 18);
		label19.Location = location;
		this.lblMemebershipNo.Name = "lblMemebershipNo";
		System.Windows.Forms.Label label20 = this.lblMemebershipNo;
		size = new System.Drawing.Size(83, 13);
		label20.Size = size;
		this.lblMemebershipNo.TabIndex = 2;
		this.lblMemebershipNo.Text = "Customer No.";
		this.chkApproved.AutoSize = true;
		this.chkApproved.Enabled = false;
		System.Windows.Forms.CheckBox checkBox = this.chkApproved;
		location = new System.Drawing.Point(349, 18);
		checkBox.Location = location;
		this.chkApproved.Name = "chkApproved";
		System.Windows.Forms.CheckBox checkBox2 = this.chkApproved;
		size = new System.Drawing.Size(72, 17);
		checkBox2.Size = size;
		this.chkApproved.TabIndex = 13;
		this.chkApproved.Text = "Approved";
		this.chkApproved.UseVisualStyleBackColor = true;
		this.chkApproved.Visible = false;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtNIC;
		location = new System.Drawing.Point(122, 41);
		maskedTextBox.Location = location;
		this.txtNIC.Mask = "#####-#######-#";
		this.txtNIC.Name = "txtNIC";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtNIC;
		size = new System.Drawing.Size(145, 20);
		maskedTextBox2.Size = size;
		this.txtNIC.TabIndex = 1;
		this.txtNIC.Tag = "IsRequired";
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 }));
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
		Candela.uiCtrlCustomerCode obj = this.UiCtrlCustomerCode;
		expiryDate = new System.DateTime(0L);
		obj.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsHomeDelivery = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj2 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(122, 15);
		obj2.Location = location;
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
		Candela.uiCtrlCustomerCode obj3 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(222, 20);
		obj3.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 3;
		this.UiCtrlCustomerCode.Tag = "IsRequired";
		this.UiCtrlCustomerCode.ValidateByIds = false;
		this.Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button search = this.Search;
		location = new System.Drawing.Point(269, 41);
		search.Location = location;
		this.Search.Name = "Search";
		System.Windows.Forms.Button search2 = this.Search;
		size = new System.Drawing.Size(75, 24);
		search2.Size = size;
		this.Search.TabIndex = 3;
		this.Search.Text = "Search";
		this.Search.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label1;
		location = new System.Drawing.Point(18, 41);
		label21.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label22 = this.Label1;
		size = new System.Drawing.Size(92, 13);
		label22.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Customer CNIC";
		this.TabPage1.Controls.Add(this.grdPinCodes);
		this.TabPage1.Controls.Add(this.UiCtrlGridBar2);
		this.TabPage1.Controls.Add(this.Label8);
		this.TabPage1.Controls.Add(this.txtSearchCNIC);
		this.TabPage1.Controls.Add(this.UiCtrlCustomerCode2);
		this.TabPage1.Controls.Add(this.btnShowPinCode);
		this.TabPage1.Controls.Add(this.Label10);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage1;
		size = new System.Drawing.Size(1013, 529);
		tabPage5.Size = size;
		this.TabPage1.TabIndex = 2;
		this.TabPage1.Text = "View Pin Codes/Change Pin Code";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.grdPinCodes.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdPinCodes.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdPinCodes.EmptyRows = true;
		this.grdPinCodes.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdPinCodes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdPinCodes.GroupByBoxVisible = false;
		this.grdPinCodes.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdPinCodes;
		location = new System.Drawing.Point(5, 95);
		gridEX3.Location = location;
		this.grdPinCodes.Name = "grdPinCodes";
		this.grdPinCodes.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdPinCodes;
		size = new System.Drawing.Size(1003, 427);
		gridEX4.Size = size;
		this.grdPinCodes.TabIndex = 9;
		this.grdPinCodes.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdPinCodes.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(0, 64);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdPinCodes;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1012, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 10;
		this.UiCtrlGridBar2.TabStop = false;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label8;
		location = new System.Drawing.Point(8, 15);
		label23.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label24 = this.Label8;
		size = new System.Drawing.Size(83, 13);
		label24.Size = size;
		this.Label8.TabIndex = 6;
		this.Label8.Text = "Customer No.";
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.txtSearchCNIC;
		location = new System.Drawing.Point(112, 38);
		maskedTextBox3.Location = location;
		this.txtSearchCNIC.Mask = "#####-#######-#";
		this.txtSearchCNIC.Name = "txtSearchCNIC";
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.txtSearchCNIC;
		size = new System.Drawing.Size(145, 20);
		maskedTextBox4.Size = size;
		this.txtSearchCNIC.TabIndex = 5;
		this.txtSearchCNIC.Tag = "IsRequired";
		this.UiCtrlCustomerCode2.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode2.Alternate_Card_No = null;
		this.UiCtrlCustomerCode2.ApplyCustomerTypeSecurity = false;
		card_Cash_Discount = (this.UiCtrlCustomerCode2.Card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 }));
		card_Cash_Discount = (this.UiCtrlCustomerCode2.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode2.Card_Status = false;
		this.UiCtrlCustomerCode2.CustomerAddress = null;
		this.UiCtrlCustomerCode2.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode2.CustomerID = 0;
		this.UiCtrlCustomerCode2.CustomerName = null;
		this.UiCtrlCustomerCode2.CustomerTypeID = 0;
		this.UiCtrlCustomerCode2.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode2.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode2.EnableSecurity = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode6 = this.UiCtrlCustomerCode2;
		expiryDate = new System.DateTime(0L);
		uiCtrlCustomerCode6.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode2.FilterByShopID = 0;
		this.UiCtrlCustomerCode2.HaveEndDate = false;
		this.UiCtrlCustomerCode2.HelpKeyPressed = false;
		this.UiCtrlCustomerCode2.isCreditAllow = false;
		this.UiCtrlCustomerCode2.IsHomeDelivery = false;
		this.UiCtrlCustomerCode2.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode7 = this.UiCtrlCustomerCode2;
		location = new System.Drawing.Point(112, 12);
		uiCtrlCustomerCode7.Location = location;
		this.UiCtrlCustomerCode2.MAKCustomer_discount = 0.0;
		this.UiCtrlCustomerCode2.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode2.Mobile_Network = 0;
		this.UiCtrlCustomerCode2.MobilePhone = null;
		this.UiCtrlCustomerCode2.Name = "UiCtrlCustomerCode2";
		this.UiCtrlCustomerCode2.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode2.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode2.Pin_Code = null;
		this.UiCtrlCustomerCode2.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode2.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode2.ShowAddCustomer = false;
		this.UiCtrlCustomerCode2.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode2.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCtrlCustomerCode8 = this.UiCtrlCustomerCode2;
		size = new System.Drawing.Size(253, 20);
		uiCtrlCustomerCode8.Size = size;
		this.UiCtrlCustomerCode2.TabIndex = 7;
		this.UiCtrlCustomerCode2.Tag = "IsRequired";
		this.UiCtrlCustomerCode2.ValidateByIds = false;
		this.btnShowPinCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this.btnShowPinCode;
		location = new System.Drawing.Point(259, 38);
		button37.Location = location;
		this.btnShowPinCode.Name = "btnShowPinCode";
		System.Windows.Forms.Button button38 = this.btnShowPinCode;
		size = new System.Drawing.Size(106, 24);
		button38.Size = size;
		this.btnShowPinCode.TabIndex = 8;
		this.btnShowPinCode.Text = "Show Pin Code";
		this.btnShowPinCode.UseVisualStyleBackColor = true;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label10;
		location = new System.Drawing.Point(8, 38);
		label25.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label26 = this.Label10;
		size = new System.Drawing.Size(92, 13);
		label26.Size = size;
		this.Label10.TabIndex = 4;
		this.Label10.Text = "Customer CNIC";
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(690, 5);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(92, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 58;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnMemberCardApproval });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnMemberCardApproval.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnMemberCardApproval.Name = "btnMemberCardApproval";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnMemberCardApproval;
		size = new System.Drawing.Size(198, 22);
		toolStripMenuItem.Size = size;
		this.btnMemberCardApproval.Text = "Member Card Approval";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 603);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabControl2);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCustomerCardActivation";
		this.Text = "Customer Card Activation";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.TabControl2.ResumeLayout(false);
		this.TabPgMultiCard.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabPage3.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdPinCodes).EndInit();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[10].EditType = EditType.CheckBox;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[8].Width = 360;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[10].Width = 60;
			grdAllRecords.RootTable.Columns[3].Width = 140;
			grdAllRecords.RootTable.Columns[10].FilterEditType = FilterEditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[1].Visible = false;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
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
			}
			if (mobjControlList["btnPrint"] != null)
			{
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()], "");
			cmbType.ValueMember = "Customer Type ID";
			cmbType.DisplayMember = "Customer Type Name";
			cmbType.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCardStatusList.ToString()], "");
			DataTable dataSource = filterDataFromDataTable2.ToTable();
			cmbStatus.ValueMember = "Card Status ID";
			cmbStatus.DisplayMember = "Card Status Name";
			cmbStatus.DataSource = dataSource;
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
		mobjModel = new CardActivationModel();
		try
		{
			CardActivationModel cardActivationModel = mobjModel;
			cardActivationModel.NIC = txtNIC.Text;
			if (UiCtrlCustomerCode.txtCustomerCode.Text.Length > 0)
			{
				cardActivationModel.Shop.ShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
				cardActivationModel.MemberID = UiCtrlCustomerCode.CustomerID;
			}
			cardActivationModel.ActivityLog.ShopID = -1;
			cardActivationModel.ActivityLog.ScreenTitle = Text;
			cardActivationModel.ActivityLog.LogGroup = "Customer Club";
			cardActivationModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			cardActivationModel = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		try
		{
			FillModelMultiCard();
			DataTable multiCustomerData = new CardActivationDAL().GetMultiCustomerData(mobjModelCustomer);
			grdAllRecords.DataSource = multiCustomerData;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if ((UiCtrlCustomerCode1.txtCustomerCode.Text.Length > 0) & (multiCustomerData.Rows.Count > 0))
			{
				cmbType.SelectedValue = RuntimeHelpers.GetObjectValue(multiCustomerData.Rows[0]["Member_Type_ID"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			mobjModel = null;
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
			if ((UiCtrlCustomerCode.txtCustomerCode.Text.Length <= 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNIC.Text, "     -       -", TextCompare: false) == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Customer No/Customer CNIC is missing");
				ActiveControl = UiCtrlCustomerCode.txtCustomerCode;
				result = false;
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
			txtCustomerName.Text = string.Empty;
			txtHomeNO.Text = string.Empty;
			txtMobileNO.Text = string.Empty;
			txtCity.Text = string.Empty;
			txtArea.Text = string.Empty;
			txtAddress.Text = string.Empty;
			chkApproved.Checked = false;
			UiCtrlCustomerCode.txtCustomerCode.Text = string.Empty;
			txtNIC.Text = string.Empty;
			btnRequestToActivate.Enabled = false;
			ActiveControl = UiCtrlCustomerCode.txtCustomerCode;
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

	private void Search_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			FillModel();
			if (!IsValidate())
			{
				return;
			}
			DataTable all = new CardActivationDAL().GetAll(mobjModel);
			if (all.Rows.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNotExist"));
				ReSetControls();
				return;
			}
			txtCustomerName.Text = all.Rows[0]["MemberName"].ToString();
			txtMobileNO.Text = all.Rows[0]["PhoneMobile"].ToString();
			txtHomeNO.Text = all.Rows[0]["PhoneRes"].ToString();
			txtAddress.Text = all.Rows[0]["Address"].ToString();
			txtCity.Text = all.Rows[0]["City"].ToString();
			txtArea.Text = all.Rows[0]["Area"].ToString();
			randomNUm = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(Conversions.ToString(all.Rows[0]["member_id"])), "f");
			string value = all.Rows[0]["CardApproval"].ToString();
			CheckBox checkBox = chkApproved;
			bool result = checkBox.Checked;
			bool.TryParse(value, out result);
			checkBox.Checked = result;
			btnChangePinNo.Enabled = true;
			if (UiCtrlCustomerCode.txtCustomerCode.Text.Length == 0)
			{
				UiCtrlCustomerCode.CustomerID = Conversions.ToInteger(all.Rows[0]["member_id"]);
				UiCtrlCustomerCode.SelectedCustomerShopID = Conversions.ToInteger(all.Rows[0]["shop_id"]);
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
			Cursor = Cursors.Default;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) != 0)
			{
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

	private void frmCustomerCardActivation_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmCustomerCardActivation_KeyDown(object sender, KeyEventArgs e)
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
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.X))
				{
					if (btnExit.Enabled)
					{
						Close();
					}
				}
				else
				{
					if (e.KeyCode == Keys.Return || e.KeyCode != Keys.H || !e.Control || 1 == 0)
					{
						return;
					}
					try
					{
						ModUtlVariables.gblnShowHelp = false;
						if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
						{
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Member Card Activation");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerCardActivation_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			FillCombos();
			if (mobjControlList["EnablePinCode"] == null)
			{
				TabControl2.TabPages.Remove(TabPage1);
			}
			TabControl2_SelectedIndexChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRequestToActivate_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			string text = string.Empty;
			string text2 = string.Empty;
			string empty = string.Empty;
			int num = 0;
			DataTable changes = ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified);
			if (changes != null)
			{
				foreach (DataRow row in changes.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Select"], "True", TextCompare: false))
					{
						num = checked(num + 1);
					}
				}
				if (num == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCuStomerForApproval"));
					return;
				}
				foreach (DataRow row2 in changes.Rows)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2, row2["Member Name"]), "\t"), row2["Customer NIC"]), "\r\n"));
				}
				empty += "Customer Name\tCustomer NIC No\r\n";
				empty += text2;
				string text3 = Application.StartupPath + "\\Customers.txt";
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
				FileStream fileStream = new FileStream(text3, FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				using (StreamWriter streamWriter = new StreamWriter(text3))
				{
					streamWriter.Write(empty);
					streamWriter.Close();
				}
				string strSubject = "Request for Card Activation";
				string strBody = "User Login Name:" + ModUtlVariables.gObjUserInfo.UserName + " is requesting for Card Activation of Customers";
				DataTable email = new CardActivationDAL().GetEmail();
				if ((email.Rows.Count == 1 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(email.Rows[0]["Email"].ToString(), "", TextCompare: false) == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoEmailAddress"));
					return;
				}
				foreach (DataRow row3 in email.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["Email"].ToString(), "", TextCompare: false) != 0)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, row3["Email"]), "; "));
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.MailSender, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageMailSender"));
					return;
				}
				global::Utility.Utility.SendMail(text, "", "", strSubject, strBody, text3, IS_HTMLFormat: true);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCardActivationSuccessfull"));
				GetAllRecords();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCuStomerForApproval"));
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
			Cursor = Cursors.Default;
		}
	}

	private void UiCtrlCustomerCode_GetCustomer(uiCtrlCustomerCode sender)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode.txtCustomerCode.Text, string.Empty, TextCompare: false) != 0)
			{
				DataTable dataTable = new DataTable();
				object obj = "select tblMemberInfo.nic_no as NICNO from tblMemberInfo where tblMemberInfo.Member_ID = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + " AND tblMemberInfo.Shop_id = " + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + " and [Status]='Activate'";
				dataTable = new DAL.DALReports().GetDataTable(Conversions.ToString(obj));
				if ((dataTable == null) | (dataTable.Rows.Count == 0))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInactiveCust"));
					UiCtrlCustomerCode.txtCustomerCode.Text = string.Empty;
				}
				else if ((dataTable != null && dataTable.Rows.Count == 1 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["NICNO"].ToString(), "     -       -", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["NICNO"].ToString(), string.Empty, TextCompare: false) != 0) ? true : false)
				{
					txtNIC.Text = Conversions.ToString(dataTable.Rows[0]["NICNO"]);
					Search.Enabled = true;
				}
				else if ((dataTable != null && dataTable.Rows.Count > 1) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Duplicate Customer's CNIC No. exist against Customer: " + UiCtrlCustomerCode.CustomerName);
					txtNIC.Text = string.Empty;
					txtCustomerName.Text = string.Empty;
					txtMobileNO.Text = string.Empty;
					txtHomeNO.Text = string.Empty;
					txtAddress.Text = string.Empty;
					txtCity.Text = string.Empty;
					txtArea.Text = string.Empty;
				}
				else
				{
					txtNIC.Text = string.Empty;
					txtCustomerName.Text = string.Empty;
					txtMobileNO.Text = string.Empty;
					txtHomeNO.Text = string.Empty;
					txtAddress.Text = string.Empty;
					txtCity.Text = string.Empty;
					txtArea.Text = string.Empty;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Error while getting Customer's CNIC No.");
			ProjectData.ClearProjectError();
		}
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Error while reseting");
			ProjectData.ClearProjectError();
		}
	}

	private void cmdSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (cmbStatus.SelectedIndex == 0)
			{
				BtnMultiRequestForApproval.Enabled = true;
				btnMultiSendSMS.Enabled = false;
				btnMultiActivate.Enabled = false;
			}
			else if (cmbStatus.SelectedIndex == 1)
			{
				btnMultiSendSMS.Enabled = false;
				BtnMultiRequestForApproval.Enabled = false;
				btnMultiActivate.Enabled = true;
			}
			else if (cmbStatus.SelectedIndex == 2)
			{
				btnMultiActivate.Enabled = false;
				btnMultiSendSMS.Enabled = true;
				BtnMultiRequestForApproval.Enabled = false;
			}
			GetAllRecords();
			ChkSelectAll.Checked = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillModelMultiCard()
	{
		try
		{
			mobjModelCustomer = new Customer();
			Customer customer = mobjModelCustomer;
			if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length > 0)
			{
				customer.Shop.ShopID = UiCtrlCustomerCode1.SelectedCustomerShopID;
				customer.MemberID = UiCtrlCustomerCode1.CustomerID;
				customer.MemberNo = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode1.Text, string.Empty, TextCompare: false) == 0, 0, Conversion.Val(Strings.Mid(UiCtrlCustomerCode1.Text, 5, 6))));
			}
			customer.ShowPendingRequests = Conversions.ToInteger(cmbStatus.SelectedValue);
			customer.MemberTypeID = Conversions.ToInteger(cmbType.SelectedValue);
			customer.ActivityLog.ShopID = -1;
			customer.ActivityLog.ScreenTitle = Text;
			customer.ActivityLog.LogGroup = "Customer Club";
			customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customer = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnMultiActivate_Click(object sender, EventArgs e)
	{
		int num = 0;
		try
		{
			grdAllRecords.UpdateData();
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified);
			if (dataTable != null)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Select"].ToString(), "True", TextCompare: false) == 0)
					{
						num = checked(num + 1);
					}
				}
				if (num == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectForActivation"));
					return;
				}
				int count = dataTable.Rows.Count;
				ArrayList arrayList = new ArrayList();
				foreach (DataRow row2 in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2["Select"], "True", TextCompare: false))
					{
						mobjModelCustomer = new Customer();
						Customer customer = mobjModelCustomer;
						customer.MemberID = Conversions.ToInteger(row2["Member Id"]);
						customer.Shop.ShopID = Conversions.ToInteger(row2["shop id"]);
						try
						{
							string nicNo = Conversions.ToString(Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row2["Member id"], row2["Shop ID"])));
							customer.RandomNum = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo), "f");
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgNICIsNotAppropriate") + "'", row2["Member Name"]), "'"), ModUtlGlobalFunctions.GetMessageString("gMsgReTryCardActivation"))));
							ProjectData.ClearProjectError();
							return;
						}
						customer = null;
						arrayList.Add(mobjModelCustomer);
					}
				}
				if (new CardActivationDAL().InsertPinCode(arrayList))
				{
					btnMultiSendSMS_Click(this, null);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSuccessfulActivation"));
				}
				GetAllRecords();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectForActivation"));
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnMultiSendSMS_Click(object sender, EventArgs e)
	{
		try
		{
			int num = 0;
			string empty = string.Empty;
			string empty2 = string.Empty;
			SMSConfigurationDAL sMSConfigurationDAL = new SMSConfigurationDAL();
			DataTable changes = ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified);
			if (changes != null)
			{
				foreach (DataRow row in changes.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Select"], "True", TextCompare: false))
					{
						num = checked(num + 1);
					}
				}
				if (num != 0)
				{
					{
						foreach (DataRow row2 in changes.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["Mobile No"].ToString(), string.Empty, TextCompare: false) != 0)
							{
								string pinCode = new CardActivationDAL().GetPinCode(Conversions.ToInteger(row2["member id"]), Conversions.ToInteger(row2["shop id"]));
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(pinCode, string.Empty, TextCompare: false) == 0)
								{
									ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCardIsNotActivated"));
									break;
								}
								sMSConfigurationDAL.SendSMS("SMS-CCA-001", "?CompanyName?=" + global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name").ToString() + ";?PinCode?=" + global::Utility.Utility.SymmetricEncryption.Decrypt(pinCode, "f"), 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), "", "Customer Card Activation", row2["Mobile No"].ToString());
								Cursor = Cursors.Default;
							}
						}
						return;
					}
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCuStomerForSMS"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCuStomerForSMS"));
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

	private void ResetCustomers()
	{
		try
		{
			if (cmbStatus.SelectedIndex > 0)
			{
				UiCtrlCustomerCode1.txtCustomerCode.Text = string.Empty;
				grdAllRecords.DataSource = null;
				ChkSelectAll.Checked = false;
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

	private void ResetStatus()
	{
		try
		{
			cmbStatus.SelectedIndex = 0;
			grdAllRecords.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlCustomerCode1_GetCustomer(uiCtrlCustomerCode sender)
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

	private void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkSelectAll.Checked)
			{
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					gridEXRow.BeginEdit();
					gridEXRow.Cells[10].Value = true;
					gridEXRow.EndEdit();
				}
			}
			else
			{
				GridEXRow[] rows2 = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow2 in rows2)
				{
					gridEXRow2.BeginEdit();
					gridEXRow2.Cells[10].Value = false;
					gridEXRow2.EndEdit();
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

	private void btnChangePinNo_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure, you want to change pin code of selected customer?", MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				ArrayList arrayList = new ArrayList();
				mobjModelCustomer = new Customer();
				Customer customer = mobjModelCustomer;
				customer.MemberID = UiCtrlCustomerCode.CustomerID;
				customer.Shop.ShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
				try
				{
					string nicNo = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(UiCtrlCustomerCode.CustomerID) + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID)));
					customer.RandomNum = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo), "f");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNICIsNotAppropriate") + "'" + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + "'" + ModUtlGlobalFunctions.GetMessageString("gMsgReTryCardActivation"));
					ProjectData.ClearProjectError();
					return;
				}
				customer = null;
				arrayList.Add(mobjModelCustomer);
				if (new CardActivationDAL().InsertPinCode(arrayList))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPinCodeChanged"));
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

	private void btnSendSMS_Click(object sender, EventArgs e)
	{
		try
		{
			SMSConfigurationDAL sMSConfigurationDAL = new SMSConfigurationDAL();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobileNO.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidCustNotHavngAMobileNo"));
				return;
			}
			string pinCode = new CardActivationDAL().GetPinCode(UiCtrlCustomerCode.CustomerID, UiCtrlCustomerCode.SelectedCustomerShopID);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(pinCode, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCardIsNotActivated"));
				return;
			}
			sMSConfigurationDAL.SendSMS("SMS-CCA-002", "?pinCode?=" + global::Utility.Utility.SymmetricEncryption.Decrypt(pinCode, "f"), 0, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString(), "", "Customer Card Activation", txtMobileNO.Text);
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgSMSSent"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnShowPinCode_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string text = "select tblDefShops.ShopMembershipCode + '-' + RIGHT('000000' + CONVERT(varchar(6),  tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2),  tblMemberInfo.card_duplicate_no), 2) AS [Member Code], member_name as [Member Name],Shop_code as [Shop Code],card_pin_code as [Card Pin Code],end_date as [End Date],tblmemberinfo.member_id,tblmemberinfo.shop_id from tblmemberinfo  inner join tbldefshops on tblmemberinfo.shop_id=tbldefshops.shop_id  inner join tbldefmembertypes on tbldefmembertypes.member_type_id=tblMemberinfo.member_type_id where 1=1 ";
				if (UiCtrlCustomerCode2.txtCustomerCode.Text.Length > 0)
				{
					text = text + " and tblmemberinfo.member_id=" + Conversions.ToString(UiCtrlCustomerCode2.CustomerID) + " and tblmemberinfo.shop_id=" + Conversions.ToString(UiCtrlCustomerCode2.SelectedCustomerShopID) + "";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSearchCNIC.Text.Replace("-", "").Trim(), string.Empty, TextCompare: false) != 0)
				{
					text = text + " and tblmemberinfo.nic_no='" + txtSearchCNIC.Text + "'";
				}
				DataTable dataTable = new DALReports().GetDataTable(text);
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
					dataTable.Rows[num2]["Card Pin Code"] = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(dataTable.Rows[num2]["Card Pin Code"]), "f");
					num2++;
				}
				grdPinCodes.DataSource = dataTable;
				grdPinCodes.RetrieveStructure();
				grdPinCodes.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				if (mobjControlList["ManualChnagePinCode"] != null)
				{
					btnChnagePinCode.Enabled = true;
					grdPinCodes.AllowEdit = InheritableBoolean.True;
					grdPinCodes.RootTable.Columns[3].EditType = EditType.TextBox;
					grdPinCodes.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				}
				grdPinCodes.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdPinCodes.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdPinCodes.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdPinCodes.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdPinCodes.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdPinCodes.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdPinCodes.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
				grdPinCodes.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				grdPinCodes.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdPinCodes.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdPinCodes.RootTable.Columns[5].FormatString = "";
				grdPinCodes.RootTable.Columns[6].FormatString = "";
				grdPinCodes.RootTable.Columns[5].Visible = false;
				grdPinCodes.RootTable.Columns[6].Visible = false;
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

	private void btnChnagePinCode_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdPinCodes.RowCount <= 0)
				{
					return;
				}
				DataTable changes = ((DataTable)grdPinCodes.DataSource).GetChanges();
				List<Tuple<int, int, string>> list = new List<Tuple<int, int, string>>();
				int num = changes.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Tuple<int, int, string> item = new Tuple<int, int, string>(Conversions.ToInteger(changes.Rows[num2]["member_id"]), Conversions.ToInteger(changes.Rows[num2]["shop_id"]), Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(changes.Rows[num2]["Card Pin Code"])), "", RuntimeHelpers.GetObjectValue(changes.Rows[num2]["Card Pin Code"]))));
					list.Add(item);
					num2++;
				}
				CardActivationDAL cardActivationDAL = new CardActivationDAL();
				cardActivationDAL.UpdateManualPinCodes(list);
				ModUtlGlobalFunctions.ShowInformationMessage("Record(s) has been updated successfuly.");
				btnShowPinCode_Click(null, null);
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

	private void TabControl2_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabControl2.SelectedIndex == 2)
			{
				btnChnagePinCode.Visible = true;
			}
			else
			{
				btnChnagePinCode.Visible = false;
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

	private void grdPinCodes_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index != 3 || Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdPinCodes.GetValue(3))))
			{
				return;
			}
			if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(grdPinCodes.GetValue(3))))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericPinCode"));
				grdPinCodes.SetValue(3, string.Empty);
				return;
			}
			string text = Conversions.ToString(grdPinCodes.GetValue(3));
			if ((text.Length > 4) | (text.Length < 4))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPinCodeLength"));
				grdPinCodes.SetValue(3, string.Empty);
			}
			else if (text.Contains("."))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericPinCode"));
				grdPinCodes.SetValue(3, string.Empty);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnMemberCardApproval_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCardApprovalScreen);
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
