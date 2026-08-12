using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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
public class frmMemberConfiguration : Form, IGeneral
{
	private enum EnumMemberConfig
	{
		ID,
		Code,
		Description,
		Remarks
	}

	private enum EnumCardDispatch
	{
		ID,
		Description,
		Remarks
	}

	private enum EnumTab
	{
		CardStatus,
		ComplaintStatus,
		TransactionType,
		CardDispatchCategory,
		TabWelcomeLetterInput
	}

	private enum EnumComplaintStatus
	{
		ID,
		Code,
		Description,
		Remarks,
		IsResolved
	}

	private enum EnumTransType
	{
		ID,
		Code,
		Description,
		Remarks,
		IsDispatch
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCardStat")]
	private TabControl _TabCardStat;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblRemarks")]
	private Label _lblRemarks;

	[AccessedThroughProperty("lblDescription")]
	private Label _lblDescription;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("txtDescription")]
	private TextBox _txtDescription;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("lblCodeStatus")]
	private Label _lblCodeStatus;

	[AccessedThroughProperty("txtRemarksStatus")]
	private TextBox _txtRemarksStatus;

	[AccessedThroughProperty("txtDescriptionStatus")]
	private TextBox _txtDescriptionStatus;

	[AccessedThroughProperty("txtCodeStatus")]
	private TextBox _txtCodeStatus;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("grdComplaintStatus")]
	private GridEX _grdComplaintStatus;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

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

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GridEX3")]
	private GridEX _GridEX3;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtSortOrder")]
	private TextBox _txtSortOrder;

	[AccessedThroughProperty("TextBox5")]
	private TextBox _TextBox5;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("lblRemarksType")]
	private Label _lblRemarksType;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtRemarksType")]
	private TextBox _txtRemarksType;

	[AccessedThroughProperty("txtDescrptnType")]
	private TextBox _txtDescrptnType;

	[AccessedThroughProperty("txtCodeType")]
	private TextBox _txtCodeType;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("grdTransactionType")]
	private GridEX _grdTransactionType;

	[AccessedThroughProperty("UiCtrlGridBar5")]
	private uiCtrlGridBar _UiCtrlGridBar5;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtRemrk")]
	private TextBox _txtRemrk;

	[AccessedThroughProperty("txtTitle")]
	private TextBox _txtTitle;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("UiCtrlGridBar6")]
	private uiCtrlGridBar _UiCtrlGridBar6;

	[AccessedThroughProperty("grdCardDispatch")]
	private GridEX _grdCardDispatch;

	[AccessedThroughProperty("chkDispatchOut")]
	private CheckBox _chkDispatchOut;

	[AccessedThroughProperty("tabWellcomeLetterInput")]
	private TabPage _tabWellcomeLetterInput;

	[AccessedThroughProperty("grpWellcomeLetter")]
	private GroupBox _grpWellcomeLetter;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtLCTermsConditions")]
	private TextBox _txtLCTermsConditions;

	[AccessedThroughProperty("txtLCBenefits")]
	private TextBox _txtLCBenefits;

	[AccessedThroughProperty("lblBenefits")]
	private Label _lblBenefits;

	[AccessedThroughProperty("chkIsResolved")]
	private CheckBox _chkIsResolved;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("cmbCardType")]
	private ComboBox _cmbCardType;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnCustomerComplaints")]
	private ToolStripMenuItem _btnCustomerComplaints;

	[AccessedThroughProperty("btnDispatchManagement")]
	private ToolStripMenuItem _btnDispatchManagement;

	[AccessedThroughProperty("btnCustomerType")]
	private ToolStripMenuItem _btnCustomerType;

	[AccessedThroughProperty("btnMemberWelcomeLetter")]
	private ToolStripMenuItem _btnMemberWelcomeLetter;

	[AccessedThroughProperty("btnCustomerComplaintHistory")]
	private ToolStripMenuItem _btnCustomerComplaintHistory;

	[AccessedThroughProperty("btnCardStatusReport")]
	private ToolStripMenuItem _btnCardStatusReport;

	[AccessedThroughProperty("btnDispatchManagementReport")]
	private ToolStripMenuItem _btnDispatchManagementReport;

	private NameValueCollection mobjControlList;

	private int intPkId;

	private int intPkIdComplaint;

	private int intPkIdTransType;

	private int intPkIdDispatchCat;

	private MemberConfigurationModel mobjModel;

	private LoyaltyClubConfig MobjLoyaltyClubModal;

	private ArrayList ArrObjLoyaltyClubLst;

	private global::Utility.Utility.EnumDataMode SelectedMode;

	internal virtual TabControl TabCardStat
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCardStat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabCardStat_SelectedIndexChanged;
			EventHandler value3 = TabCardStat_Click;
			if (_TabCardStat != null)
			{
				_TabCardStat.SelectedIndexChanged -= value2;
				_TabCardStat.Click -= value3;
			}
			_TabCardStat = value;
			if (_TabCardStat != null)
			{
				_TabCardStat.SelectedIndexChanged += value2;
				_TabCardStat.Click += value3;
			}
		}
	}

	internal virtual TabPage TabPgCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCity = value;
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
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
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

	internal virtual Label lblDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDescription = value;
		}
	}

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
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

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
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

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox2 = value;
		}
	}

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox3 = value;
		}
	}

	internal virtual TextBox TextBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox4 = value;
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

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
		}
	}

	internal virtual Label lblCodeStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCodeStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCodeStatus = value;
		}
	}

	internal virtual TextBox txtRemarksStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarksStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarksStatus = value;
		}
	}

	internal virtual TextBox txtDescriptionStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDescriptionStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDescriptionStatus = value;
		}
	}

	internal virtual TextBox txtCodeStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCodeStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCodeStatus = value;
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

	internal virtual GridEX grdComplaintStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdComplaintStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdComplaintStatus_SelectionChanged;
			if (_grdComplaintStatus != null)
			{
				_grdComplaintStatus.SelectionChanged -= value2;
			}
			_grdComplaintStatus = value;
			if (_grdComplaintStatus != null)
			{
				_grdComplaintStatus.SelectionChanged += value2;
			}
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

	internal virtual GridEX GridEX3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX3 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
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

	internal virtual TextBox txtSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSortOrder = value;
		}
	}

	internal virtual TextBox TextBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox5 = value;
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

	internal virtual Label lblRemarksType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRemarksType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRemarksType = value;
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

	internal virtual TextBox txtRemarksType
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarksType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarksType = value;
		}
	}

	internal virtual TextBox txtDescrptnType
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDescrptnType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDescrptnType = value;
		}
	}

	internal virtual TextBox txtCodeType
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCodeType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCodeType = value;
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

	internal virtual GridEX grdTransactionType
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdTransactionType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdTransactionType_SelectionChanged;
			if (_grdTransactionType != null)
			{
				_grdTransactionType.SelectionChanged -= value2;
			}
			_grdTransactionType = value;
			if (_grdTransactionType != null)
			{
				_grdTransactionType.SelectionChanged += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar5
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar5 = value;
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

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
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

	internal virtual TextBox txtRemrk
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemrk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemrk = value;
		}
	}

	internal virtual TextBox txtTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTitle = value;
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

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar6
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar6 = value;
		}
	}

	internal virtual GridEX grdCardDispatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCardDispatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdCardDispatch_SelectionChanged;
			if (_grdCardDispatch != null)
			{
				_grdCardDispatch.SelectionChanged -= value2;
			}
			_grdCardDispatch = value;
			if (_grdCardDispatch != null)
			{
				_grdCardDispatch.SelectionChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkDispatchOut
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDispatchOut;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDispatchOut = value;
		}
	}

	internal virtual TabPage tabWellcomeLetterInput
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabWellcomeLetterInput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabWellcomeLetterInput = value;
		}
	}

	internal virtual GroupBox grpWellcomeLetter
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpWellcomeLetter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpWellcomeLetter = value;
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

	internal virtual TextBox txtLCTermsConditions
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLCTermsConditions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLCTermsConditions = value;
		}
	}

	internal virtual TextBox txtLCBenefits
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLCBenefits;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLCBenefits = value;
		}
	}

	internal virtual Label lblBenefits
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBenefits;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBenefits = value;
		}
	}

	internal virtual CheckBox chkIsResolved
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsResolved;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIsResolved = value;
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

	internal virtual ComboBox cmbCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbCardType_SelectedIndexChanged;
			if (_cmbCardType != null)
			{
				_cmbCardType.SelectedIndexChanged -= value2;
			}
			_cmbCardType = value;
			if (_cmbCardType != null)
			{
				_cmbCardType.SelectedIndexChanged += value2;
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

	internal virtual ToolStripMenuItem btnCustomerComplaints
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerComplaints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerComplaints_Click;
			if (_btnCustomerComplaints != null)
			{
				_btnCustomerComplaints.Click -= value2;
			}
			_btnCustomerComplaints = value;
			if (_btnCustomerComplaints != null)
			{
				_btnCustomerComplaints.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnDispatchManagement
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDispatchManagement;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDispatchManagement_Click;
			if (_btnDispatchManagement != null)
			{
				_btnDispatchManagement.Click -= value2;
			}
			_btnDispatchManagement = value;
			if (_btnDispatchManagement != null)
			{
				_btnDispatchManagement.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerType
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerType_Click;
			if (_btnCustomerType != null)
			{
				_btnCustomerType.Click -= value2;
			}
			_btnCustomerType = value;
			if (_btnCustomerType != null)
			{
				_btnCustomerType.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnMemberWelcomeLetter
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMemberWelcomeLetter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMemberWelcomeLetter_Click;
			if (_btnMemberWelcomeLetter != null)
			{
				_btnMemberWelcomeLetter.Click -= value2;
			}
			_btnMemberWelcomeLetter = value;
			if (_btnMemberWelcomeLetter != null)
			{
				_btnMemberWelcomeLetter.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCustomerComplaintHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCustomerComplaintHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCustomerComplaintHistory_Click;
			if (_btnCustomerComplaintHistory != null)
			{
				_btnCustomerComplaintHistory.Click -= value2;
			}
			_btnCustomerComplaintHistory = value;
			if (_btnCustomerComplaintHistory != null)
			{
				_btnCustomerComplaintHistory.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnCardStatusReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCardStatusReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCardStatusReport_Click;
			if (_btnCardStatusReport != null)
			{
				_btnCardStatusReport.Click -= value2;
			}
			_btnCardStatusReport = value;
			if (_btnCardStatusReport != null)
			{
				_btnCardStatusReport.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnDispatchManagementReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDispatchManagementReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDispatchManagementReport_Click;
			if (_btnDispatchManagementReport != null)
			{
				_btnDispatchManagementReport.Click -= value2;
			}
			_btnDispatchManagementReport = value;
			if (_btnDispatchManagementReport != null)
			{
				_btnDispatchManagementReport.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmMemberConfiguration()
	{
		base.FormClosing += frmMemberConfiguration_FormClosing;
		base.KeyDown += frmMemberConfiguration_KeyDown;
		base.Load += frmMemberConfiguration_Load;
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
		this.TabCardStat = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdComplaintStatus = new Janus.Windows.GridEX.GridEX();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblRemarks = new System.Windows.Forms.Label();
		this.lblDescription = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.txtDescription = new System.Windows.Forms.TextBox();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkIsResolved = new System.Windows.Forms.CheckBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblCodeStatus = new System.Windows.Forms.Label();
		this.txtRemarksStatus = new System.Windows.Forms.TextBox();
		this.txtDescriptionStatus = new System.Windows.Forms.TextBox();
		this.txtCodeStatus = new System.Windows.Forms.TextBox();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.grdTransactionType = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar5 = new Candela.uiCtrlGridBar();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.chkDispatchOut = new System.Windows.Forms.CheckBox();
		this.lblRemarksType = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtRemarksType = new System.Windows.Forms.TextBox();
		this.txtDescrptnType = new System.Windows.Forms.TextBox();
		this.txtCodeType = new System.Windows.Forms.TextBox();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.grdCardDispatch = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar6 = new Candela.uiCtrlGridBar();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtRemrk = new System.Windows.Forms.TextBox();
		this.txtTitle = new System.Windows.Forms.TextBox();
		this.lblTitle = new System.Windows.Forms.Label();
		this.tabWellcomeLetterInput = new System.Windows.Forms.TabPage();
		this.grpWellcomeLetter = new System.Windows.Forms.GroupBox();
		this.cmbCardType = new System.Windows.Forms.ComboBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtLCTermsConditions = new System.Windows.Forms.TextBox();
		this.txtLCBenefits = new System.Windows.Forms.TextBox();
		this.lblBenefits = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.TextBox4 = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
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
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.GridEX3 = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtSortOrder = new System.Windows.Forms.TextBox();
		this.TextBox5 = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCustomerComplaints = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDispatchManagement = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerType = new System.Windows.Forms.ToolStripMenuItem();
		this.btnMemberWelcomeLetter = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCustomerComplaintHistory = new System.Windows.Forms.ToolStripMenuItem();
		this.btnCardStatusReport = new System.Windows.Forms.ToolStripMenuItem();
		this.btnDispatchManagementReport = new System.Windows.Forms.ToolStripMenuItem();
		this.TabCardStat.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdComplaintStatus).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdTransactionType).BeginInit();
		this.GroupBox9.SuspendLayout();
		this.TabPage3.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCardDispatch).BeginInit();
		this.GroupBox11.SuspendLayout();
		this.tabWellcomeLetterInput.SuspendLayout();
		this.grpWellcomeLetter.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX3).BeginInit();
		this.GroupBox8.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		this.TabCardStat.Controls.Add(this.TabPgCity);
		this.TabCardStat.Controls.Add(this.TabPage1);
		this.TabCardStat.Controls.Add(this.TabPage2);
		this.TabCardStat.Controls.Add(this.TabPage3);
		this.TabCardStat.Controls.Add(this.tabWellcomeLetterInput);
		System.Windows.Forms.TabControl tabCardStat = this.TabCardStat;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCardStat.Location = location;
		System.Windows.Forms.TabControl tabCardStat2 = this.TabCardStat;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCardStat2.Margin = margin;
		this.TabCardStat.Name = "TabCardStat";
		System.Windows.Forms.TabControl tabCardStat3 = this.TabCardStat;
		location = new System.Drawing.Point(0, 0);
		tabCardStat3.Padding = location;
		this.TabCardStat.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCardStat4 = this.TabCardStat;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabCardStat4.Size = size;
		this.TabCardStat.TabIndex = 1;
		this.TabPgCity.Controls.Add(this.GroupBox2);
		this.TabPgCity.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(1020, 530);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Card Status";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(5, 179);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 293);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(-1, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdComplaintStatus;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdComplaintStatus.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdComplaintStatus.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdComplaintStatus.EmptyRows = true;
		this.grdComplaintStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdComplaintStatus.GroupByBoxVisible = false;
		this.grdComplaintStatus.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdComplaintStatus;
		location = new System.Drawing.Point(0, 40);
		gridEX.Location = location;
		this.grdComplaintStatus.Name = "grdComplaintStatus";
		this.grdComplaintStatus.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdComplaintStatus;
		size = new System.Drawing.Size(1005, 249);
		gridEX2.Size = size;
		this.grdComplaintStatus.TabIndex = 4;
		this.grdComplaintStatus.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdComplaintStatus.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(1, 46);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 241);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.lblRemarks);
		this.GroupBox1.Controls.Add(this.lblDescription);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtRemarks);
		this.GroupBox1.Controls.Add(this.txtDescription);
		this.GroupBox1.Controls.Add(this.txtCode);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 172);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label = this.lblRemarks;
		location = new System.Drawing.Point(8, 71);
		label.Location = location;
		this.lblRemarks.Name = "lblRemarks";
		System.Windows.Forms.Label label2 = this.lblRemarks;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblRemarks.TabIndex = 8;
		this.lblRemarks.Text = "Remarks";
		System.Windows.Forms.Label label3 = this.lblDescription;
		location = new System.Drawing.Point(8, 42);
		label3.Location = location;
		this.lblDescription.Name = "lblDescription";
		System.Windows.Forms.Label label4 = this.lblDescription;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblDescription.TabIndex = 7;
		this.lblDescription.Text = "Description";
		System.Windows.Forms.Label label5 = this.lblCode;
		location = new System.Drawing.Point(8, 16);
		label5.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label6 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblCode.TabIndex = 6;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox = this.txtRemarks;
		location = new System.Drawing.Point(114, 68);
		textBox.Location = location;
		this.txtRemarks.MaxLength = 500;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox2 = this.txtRemarks;
		size = new System.Drawing.Size(212, 86);
		textBox2.Size = size;
		this.txtRemarks.TabIndex = 3;
		System.Windows.Forms.TextBox textBox3 = this.txtDescription;
		location = new System.Drawing.Point(114, 42);
		textBox3.Location = location;
		this.txtDescription.MaxLength = 100;
		this.txtDescription.Name = "txtDescription";
		System.Windows.Forms.TextBox textBox4 = this.txtDescription;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtDescription.TabIndex = 2;
		this.txtDescription.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox5 = this.txtCode;
		location = new System.Drawing.Point(114, 16);
		textBox5.Location = location;
		this.txtCode.MaxLength = 4;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox6 = this.txtCode;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtCode.TabIndex = 1;
		this.txtCode.Tag = "IsRequired";
		this.TabPage1.Controls.Add(this.GroupBox6);
		this.TabPage1.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 530);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Complaint Status";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.grdComplaintStatus);
		this.GroupBox6.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(3, 180);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(1011, 295);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 10;
		this.GroupBox6.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdComplaintStatus;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 3;
		this.UiCtrlGridBar3.TabStop = false;
		this.GroupBox5.Controls.Add(this.chkIsResolved);
		this.GroupBox5.Controls.Add(this.lblComments);
		this.GroupBox5.Controls.Add(this.lblSortOrder);
		this.GroupBox5.Controls.Add(this.lblCodeStatus);
		this.GroupBox5.Controls.Add(this.txtRemarksStatus);
		this.GroupBox5.Controls.Add(this.txtDescriptionStatus);
		this.GroupBox5.Controls.Add(this.txtCodeStatus);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(5, 6);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 171);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 2;
		this.GroupBox5.TabStop = false;
		this.chkIsResolved.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkIsResolved;
		location = new System.Drawing.Point(11, 148);
		checkBox.Location = location;
		this.chkIsResolved.Name = "chkIsResolved";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIsResolved;
		size = new System.Drawing.Size(82, 17);
		checkBox2.Size = size;
		this.chkIsResolved.TabIndex = 10;
		this.chkIsResolved.Text = "Is Resolved";
		this.chkIsResolved.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label7 = this.lblComments;
		location = new System.Drawing.Point(8, 72);
		label7.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label8 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblComments.TabIndex = 8;
		this.lblComments.Text = "Remarks";
		System.Windows.Forms.Label label9 = this.lblSortOrder;
		location = new System.Drawing.Point(8, 43);
		label9.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label10 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblSortOrder.TabIndex = 7;
		this.lblSortOrder.Text = "Description";
		System.Windows.Forms.Label label11 = this.lblCodeStatus;
		location = new System.Drawing.Point(8, 17);
		label11.Location = location;
		this.lblCodeStatus.Name = "lblCodeStatus";
		System.Windows.Forms.Label label12 = this.lblCodeStatus;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.lblCodeStatus.TabIndex = 6;
		this.lblCodeStatus.Text = "Code";
		System.Windows.Forms.TextBox textBox7 = this.txtRemarksStatus;
		location = new System.Drawing.Point(114, 69);
		textBox7.Location = location;
		this.txtRemarksStatus.MaxLength = 500;
		this.txtRemarksStatus.Multiline = true;
		this.txtRemarksStatus.Name = "txtRemarksStatus";
		System.Windows.Forms.TextBox textBox8 = this.txtRemarksStatus;
		size = new System.Drawing.Size(212, 70);
		textBox8.Size = size;
		this.txtRemarksStatus.TabIndex = 3;
		System.Windows.Forms.TextBox textBox9 = this.txtDescriptionStatus;
		location = new System.Drawing.Point(114, 43);
		textBox9.Location = location;
		this.txtDescriptionStatus.MaxLength = 100;
		this.txtDescriptionStatus.Name = "txtDescriptionStatus";
		System.Windows.Forms.TextBox textBox10 = this.txtDescriptionStatus;
		size = new System.Drawing.Size(212, 20);
		textBox10.Size = size;
		this.txtDescriptionStatus.TabIndex = 2;
		this.txtDescriptionStatus.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox11 = this.txtCodeStatus;
		location = new System.Drawing.Point(114, 17);
		textBox11.Location = location;
		this.txtCodeStatus.MaxLength = 4;
		this.txtCodeStatus.Name = "txtCodeStatus";
		System.Windows.Forms.TextBox textBox12 = this.txtCodeStatus;
		size = new System.Drawing.Size(212, 20);
		textBox12.Size = size;
		this.txtCodeStatus.TabIndex = 1;
		this.txtCodeStatus.Tag = "IsRequired";
		this.TabPage2.Controls.Add(this.GroupBox10);
		this.TabPage2.Controls.Add(this.GroupBox9);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(1020, 530);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 2;
		this.TabPage2.Text = "Transaction Type";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.grdTransactionType);
		this.GroupBox10.Controls.Add(this.UiCtrlGridBar5);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox10;
		location = new System.Drawing.Point(5, 188);
		groupBox9.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox10;
		size = new System.Drawing.Size(1011, 287);
		groupBox10.Size = size;
		this.GroupBox10.TabIndex = 10;
		this.GroupBox10.TabStop = false;
		this.grdTransactionType.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdTransactionType.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdTransactionType.EmptyRows = true;
		this.grdTransactionType.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdTransactionType.GroupByBoxVisible = false;
		this.grdTransactionType.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdTransactionType;
		location = new System.Drawing.Point(6, 40);
		gridEX5.Location = location;
		this.grdTransactionType.Name = "grdTransactionType";
		this.grdTransactionType.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdTransactionType;
		size = new System.Drawing.Size(999, 244);
		gridEX6.Size = size;
		this.grdTransactionType.TabIndex = 4;
		this.grdTransactionType.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdTransactionType.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar5;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar6.Location = location;
		this.UiCtrlGridBar5.MyGrid = this.grdTransactionType;
		this.UiCtrlGridBar5.Name = "UiCtrlGridBar5";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar5;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar5.TabIndex = 3;
		this.UiCtrlGridBar5.TabStop = false;
		this.GroupBox9.Controls.Add(this.chkDispatchOut);
		this.GroupBox9.Controls.Add(this.lblRemarksType);
		this.GroupBox9.Controls.Add(this.Label9);
		this.GroupBox9.Controls.Add(this.Label10);
		this.GroupBox9.Controls.Add(this.txtRemarksType);
		this.GroupBox9.Controls.Add(this.txtDescrptnType);
		this.GroupBox9.Controls.Add(this.txtCodeType);
		this.GroupBox9.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox9;
		location = new System.Drawing.Point(5, 4);
		groupBox11.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox9;
		size = new System.Drawing.Size(1010, 181);
		groupBox12.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.chkDispatchOut.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDispatchOut;
		location = new System.Drawing.Point(11, 158);
		checkBox3.Location = location;
		this.chkDispatchOut.Name = "chkDispatchOut";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDispatchOut;
		size = new System.Drawing.Size(79, 17);
		checkBox4.Size = size;
		this.chkDispatchOut.TabIndex = 9;
		this.chkDispatchOut.Text = "Is Dispatch";
		this.chkDispatchOut.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label13 = this.lblRemarksType;
		location = new System.Drawing.Point(8, 67);
		label13.Location = location;
		this.lblRemarksType.Name = "lblRemarksType";
		System.Windows.Forms.Label label14 = this.lblRemarksType;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblRemarksType.TabIndex = 8;
		this.lblRemarksType.Text = "Comments";
		System.Windows.Forms.Label label15 = this.Label9;
		location = new System.Drawing.Point(8, 38);
		label15.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label16 = this.Label9;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.Label9.TabIndex = 7;
		this.Label9.Text = "Description";
		System.Windows.Forms.Label label17 = this.Label10;
		location = new System.Drawing.Point(8, 12);
		label17.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label18 = this.Label10;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.Label10.TabIndex = 6;
		this.Label10.Text = "Code";
		System.Windows.Forms.TextBox textBox13 = this.txtRemarksType;
		location = new System.Drawing.Point(114, 64);
		textBox13.Location = location;
		this.txtRemarksType.MaxLength = 500;
		this.txtRemarksType.Multiline = true;
		this.txtRemarksType.Name = "txtRemarksType";
		System.Windows.Forms.TextBox textBox14 = this.txtRemarksType;
		size = new System.Drawing.Size(212, 86);
		textBox14.Size = size;
		this.txtRemarksType.TabIndex = 3;
		System.Windows.Forms.TextBox textBox15 = this.txtDescrptnType;
		location = new System.Drawing.Point(114, 38);
		textBox15.Location = location;
		this.txtDescrptnType.MaxLength = 100;
		this.txtDescrptnType.Name = "txtDescrptnType";
		System.Windows.Forms.TextBox textBox16 = this.txtDescrptnType;
		size = new System.Drawing.Size(212, 20);
		textBox16.Size = size;
		this.txtDescrptnType.TabIndex = 2;
		this.txtDescrptnType.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox17 = this.txtCodeType;
		location = new System.Drawing.Point(114, 12);
		textBox17.Location = location;
		this.txtCodeType.MaxLength = 4;
		this.txtCodeType.Name = "txtCodeType";
		System.Windows.Forms.TextBox textBox18 = this.txtCodeType;
		size = new System.Drawing.Size(212, 20);
		textBox18.Size = size;
		this.txtCodeType.TabIndex = 1;
		this.txtCodeType.Tag = "IsRequired";
		this.TabPage3.Controls.Add(this.GroupBox12);
		this.TabPage3.Controls.Add(this.GroupBox11);
		System.Windows.Forms.TabPage tabPage7 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage8 = this.TabPage3;
		margin = new System.Windows.Forms.Padding(3);
		tabPage8.Padding = margin;
		System.Windows.Forms.TabPage tabPage9 = this.TabPage3;
		size = new System.Drawing.Size(1020, 530);
		tabPage9.Size = size;
		this.TabPage3.TabIndex = 3;
		this.TabPage3.Text = "Card Dispatch Category";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.GroupBox12.Controls.Add(this.grdCardDispatch);
		this.GroupBox12.Controls.Add(this.UiCtrlGridBar6);
		this.GroupBox12.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox12;
		location = new System.Drawing.Point(5, 150);
		groupBox13.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox12;
		size = new System.Drawing.Size(1011, 330);
		groupBox14.Size = size;
		this.GroupBox12.TabIndex = 10;
		this.GroupBox12.TabStop = false;
		this.grdCardDispatch.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdCardDispatch.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCardDispatch.EmptyRows = true;
		this.grdCardDispatch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCardDispatch.GroupByBoxVisible = false;
		this.grdCardDispatch.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdCardDispatch;
		location = new System.Drawing.Point(1, 42);
		gridEX7.Location = location;
		this.grdCardDispatch.Name = "grdCardDispatch";
		this.grdCardDispatch.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdCardDispatch;
		size = new System.Drawing.Size(999, 280);
		gridEX8.Size = size;
		this.grdCardDispatch.TabIndex = 5;
		this.grdCardDispatch.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCardDispatch.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar8 = this.UiCtrlGridBar6;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar8.Location = location;
		this.UiCtrlGridBar6.MyGrid = null;
		this.UiCtrlGridBar6.Name = "UiCtrlGridBar6";
		Candela.uiCtrlGridBar uiCtrlGridBar9 = this.UiCtrlGridBar6;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar9.Size = size;
		this.UiCtrlGridBar6.TabIndex = 3;
		this.UiCtrlGridBar6.TabStop = false;
		this.GroupBox11.Controls.Add(this.Label8);
		this.GroupBox11.Controls.Add(this.txtRemrk);
		this.GroupBox11.Controls.Add(this.txtTitle);
		this.GroupBox11.Controls.Add(this.lblTitle);
		this.GroupBox11.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox11;
		location = new System.Drawing.Point(3, 2);
		groupBox15.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox11;
		size = new System.Drawing.Size(1010, 146);
		groupBox16.Size = size;
		this.GroupBox11.TabIndex = 2;
		this.GroupBox11.TabStop = false;
		System.Windows.Forms.Label label19 = this.Label8;
		location = new System.Drawing.Point(8, 53);
		label19.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label20 = this.Label8;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.Label8.TabIndex = 8;
		this.Label8.Text = "Remarks";
		System.Windows.Forms.TextBox textBox19 = this.txtRemrk;
		location = new System.Drawing.Point(114, 50);
		textBox19.Location = location;
		this.txtRemrk.MaxLength = 999;
		this.txtRemrk.Multiline = true;
		this.txtRemrk.Name = "txtRemrk";
		System.Windows.Forms.TextBox textBox20 = this.txtRemrk;
		size = new System.Drawing.Size(212, 86);
		textBox20.Size = size;
		this.txtRemrk.TabIndex = 2;
		System.Windows.Forms.TextBox textBox21 = this.txtTitle;
		location = new System.Drawing.Point(114, 19);
		textBox21.Location = location;
		this.txtTitle.MaxLength = 99;
		this.txtTitle.Name = "txtTitle";
		System.Windows.Forms.TextBox textBox22 = this.txtTitle;
		size = new System.Drawing.Size(212, 20);
		textBox22.Size = size;
		this.txtTitle.TabIndex = 1;
		this.txtTitle.Tag = "IsRequired";
		System.Windows.Forms.Label label21 = this.lblTitle;
		location = new System.Drawing.Point(7, 20);
		label21.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label22 = this.lblTitle;
		size = new System.Drawing.Size(100, 15);
		label22.Size = size;
		this.lblTitle.TabIndex = 0;
		this.lblTitle.Text = "Title";
		this.tabWellcomeLetterInput.Controls.Add(this.grpWellcomeLetter);
		System.Windows.Forms.TabPage tabPage10 = this.tabWellcomeLetterInput;
		location = new System.Drawing.Point(4, 22);
		tabPage10.Location = location;
		this.tabWellcomeLetterInput.Name = "tabWellcomeLetterInput";
		System.Windows.Forms.TabPage tabPage11 = this.tabWellcomeLetterInput;
		margin = new System.Windows.Forms.Padding(3);
		tabPage11.Padding = margin;
		System.Windows.Forms.TabPage tabPage12 = this.tabWellcomeLetterInput;
		size = new System.Drawing.Size(1020, 530);
		tabPage12.Size = size;
		this.tabWellcomeLetterInput.TabIndex = 4;
		this.tabWellcomeLetterInput.Text = "Wellcome Letter Input";
		this.tabWellcomeLetterInput.UseVisualStyleBackColor = true;
		this.grpWellcomeLetter.Controls.Add(this.cmbCardType);
		this.grpWellcomeLetter.Controls.Add(this.Label12);
		this.grpWellcomeLetter.Controls.Add(this.Label11);
		this.grpWellcomeLetter.Controls.Add(this.txtLCTermsConditions);
		this.grpWellcomeLetter.Controls.Add(this.txtLCBenefits);
		this.grpWellcomeLetter.Controls.Add(this.lblBenefits);
		this.grpWellcomeLetter.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.grpWellcomeLetter;
		location = new System.Drawing.Point(5, 3);
		groupBox17.Location = location;
		this.grpWellcomeLetter.Name = "grpWellcomeLetter";
		System.Windows.Forms.GroupBox groupBox18 = this.grpWellcomeLetter;
		size = new System.Drawing.Size(1010, 472);
		groupBox18.Size = size;
		this.grpWellcomeLetter.TabIndex = 3;
		this.grpWellcomeLetter.TabStop = false;
		this.cmbCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCardType;
		location = new System.Drawing.Point(180, 16);
		comboBox.Location = location;
		this.cmbCardType.Name = "cmbCardType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCardType;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cmbCardType.TabIndex = 10;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label12;
		location = new System.Drawing.Point(7, 16);
		label23.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label24 = this.Label12;
		size = new System.Drawing.Size(117, 27);
		label24.Size = size;
		this.Label12.TabIndex = 9;
		this.Label12.Text = "Card Type";
		this.Label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label11;
		location = new System.Drawing.Point(7, 258);
		label25.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label26 = this.Label11;
		size = new System.Drawing.Size(167, 15);
		label26.Size = size;
		this.Label11.TabIndex = 8;
		this.Label11.Text = "Terms and Conditions :";
		System.Windows.Forms.TextBox textBox23 = this.txtLCTermsConditions;
		location = new System.Drawing.Point(180, 261);
		textBox23.Location = location;
		this.txtLCTermsConditions.MaxLength = 3999;
		this.txtLCTermsConditions.Multiline = true;
		this.txtLCTermsConditions.Name = "txtLCTermsConditions";
		System.Windows.Forms.TextBox textBox24 = this.txtLCTermsConditions;
		size = new System.Drawing.Size(803, 191);
		textBox24.Size = size;
		this.txtLCTermsConditions.TabIndex = 2;
		this.txtLCTermsConditions.Tag = "Terms_Conditions";
		System.Windows.Forms.TextBox textBox25 = this.txtLCBenefits;
		location = new System.Drawing.Point(180, 49);
		textBox25.Location = location;
		this.txtLCBenefits.MaxLength = 3999;
		this.txtLCBenefits.Multiline = true;
		this.txtLCBenefits.Name = "txtLCBenefits";
		System.Windows.Forms.TextBox textBox26 = this.txtLCBenefits;
		size = new System.Drawing.Size(803, 194);
		textBox26.Size = size;
		this.txtLCBenefits.TabIndex = 1;
		this.txtLCBenefits.Tag = "Customers_Benifits";
		this.lblBenefits.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.lblBenefits;
		location = new System.Drawing.Point(7, 49);
		label27.Location = location;
		this.lblBenefits.Name = "lblBenefits";
		System.Windows.Forms.Label label28 = this.lblBenefits;
		size = new System.Drawing.Size(117, 53);
		label28.Size = size;
		this.lblBenefits.TabIndex = 0;
		this.lblBenefits.Text = "Benefits :";
		this.GroupBox3.Controls.Add(this.GridEX1);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox3;
		location = new System.Drawing.Point(4, 243);
		groupBox19.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 281);
		groupBox20.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		this.GridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.EmptyRows = true;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX1.GroupByBoxVisible = false;
		this.GridEX1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX9 = this.GridEX1;
		location = new System.Drawing.Point(6, 40);
		gridEX9.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX10 = this.GridEX1;
		size = new System.Drawing.Size(999, 237);
		gridEX10.Size = size;
		this.GridEX1.TabIndex = 4;
		this.GridEX1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar10 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar10.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.GridEX1;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar11 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar11.Size = size;
		this.UiCtrlGridBar2.TabIndex = 3;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.Label2);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.TextBox1);
		this.GroupBox4.Controls.Add(this.TextBox2);
		this.GroupBox4.Controls.Add(this.TextBox3);
		this.GroupBox4.Controls.Add(this.TextBox4);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox4;
		location = new System.Drawing.Point(4, 6);
		groupBox21.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox4;
		size = new System.Drawing.Size(1010, 234);
		groupBox22.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Label label29 = this.Label1;
		location = new System.Drawing.Point(8, 100);
		label29.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label30 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label30.Size = size;
		this.Label1.TabIndex = 8;
		this.Label1.Text = "Comments";
		System.Windows.Forms.Label label31 = this.Label2;
		location = new System.Drawing.Point(8, 71);
		label31.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label32 = this.Label2;
		size = new System.Drawing.Size(100, 15);
		label32.Size = size;
		this.Label2.TabIndex = 7;
		this.Label2.Text = "Sort Order";
		System.Windows.Forms.Label label33 = this.Label3;
		location = new System.Drawing.Point(8, 45);
		label33.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label34 = this.Label3;
		size = new System.Drawing.Size(100, 15);
		label34.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "Code";
		System.Windows.Forms.TextBox textBox27 = this.TextBox1;
		location = new System.Drawing.Point(114, 97);
		textBox27.Location = location;
		this.TextBox1.MaxLength = 250;
		this.TextBox1.Multiline = true;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox28 = this.TextBox1;
		size = new System.Drawing.Size(212, 86);
		textBox28.Size = size;
		this.TextBox1.TabIndex = 5;
		System.Windows.Forms.TextBox textBox29 = this.TextBox2;
		location = new System.Drawing.Point(114, 71);
		textBox29.Location = location;
		this.TextBox2.MaxLength = 5;
		this.TextBox2.Name = "TextBox2";
		System.Windows.Forms.TextBox textBox30 = this.TextBox2;
		size = new System.Drawing.Size(103, 20);
		textBox30.Size = size;
		this.TextBox2.TabIndex = 4;
		System.Windows.Forms.TextBox textBox31 = this.TextBox3;
		location = new System.Drawing.Point(114, 45);
		textBox31.Location = location;
		this.TextBox3.MaxLength = 50;
		this.TextBox3.Name = "TextBox3";
		System.Windows.Forms.TextBox textBox32 = this.TextBox3;
		size = new System.Drawing.Size(212, 20);
		textBox32.Size = size;
		this.TextBox3.TabIndex = 3;
		this.TextBox3.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox33 = this.TextBox4;
		location = new System.Drawing.Point(114, 19);
		textBox33.Location = location;
		this.TextBox4.MaxLength = 50;
		this.TextBox4.Name = "TextBox4";
		System.Windows.Forms.TextBox textBox34 = this.TextBox4;
		size = new System.Drawing.Size(212, 20);
		textBox34.Size = size;
		this.TextBox4.TabIndex = 2;
		this.TextBox4.Tag = "IsRequired";
		System.Windows.Forms.Label label35 = this.Label4;
		location = new System.Drawing.Point(7, 20);
		label35.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label36 = this.Label4;
		size = new System.Drawing.Size(100, 15);
		label36.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Name";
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(4, 500);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1020, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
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
		this.GroupBox7.Controls.Add(this.GridEX3);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox7;
		location = new System.Drawing.Point(4, 243);
		groupBox23.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox7;
		size = new System.Drawing.Size(1011, 281);
		groupBox24.Size = size;
		this.GroupBox7.TabIndex = 9;
		this.GroupBox7.TabStop = false;
		this.GridEX3.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.GridEX3.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX3.EmptyRows = true;
		this.GridEX3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.GridEX3.GroupByBoxVisible = false;
		this.GridEX3.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX11 = this.GridEX3;
		location = new System.Drawing.Point(6, 40);
		gridEX11.Location = location;
		this.GridEX3.Name = "GridEX3";
		this.GridEX3.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX12 = this.GridEX3;
		size = new System.Drawing.Size(999, 237);
		gridEX12.Size = size;
		this.GridEX3.TabIndex = 4;
		this.GridEX3.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GridEX3.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar12 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar12.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.GridEX3;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar13 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar13.Size = size;
		this.UiCtrlGridBar4.TabIndex = 3;
		this.UiCtrlGridBar4.TabStop = false;
		this.GroupBox8.Controls.Add(this.Label5);
		this.GroupBox8.Controls.Add(this.Label6);
		this.GroupBox8.Controls.Add(this.Label7);
		this.GroupBox8.Controls.Add(this.txtComments);
		this.GroupBox8.Controls.Add(this.txtSortOrder);
		this.GroupBox8.Controls.Add(this.TextBox5);
		this.GroupBox8.Controls.Add(this.txtName);
		this.GroupBox8.Controls.Add(this.lblName);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox8;
		location = new System.Drawing.Point(4, 6);
		groupBox25.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox8;
		size = new System.Drawing.Size(1010, 234);
		groupBox26.Size = size;
		this.GroupBox8.TabIndex = 1;
		this.GroupBox8.TabStop = false;
		System.Windows.Forms.Label label37 = this.Label5;
		location = new System.Drawing.Point(8, 100);
		label37.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label38 = this.Label5;
		size = new System.Drawing.Size(100, 15);
		label38.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Comments";
		System.Windows.Forms.Label label39 = this.Label6;
		location = new System.Drawing.Point(8, 71);
		label39.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label40 = this.Label6;
		size = new System.Drawing.Size(100, 15);
		label40.Size = size;
		this.Label6.TabIndex = 7;
		this.Label6.Text = "Sort Order";
		System.Windows.Forms.Label label41 = this.Label7;
		location = new System.Drawing.Point(8, 45);
		label41.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label42 = this.Label7;
		size = new System.Drawing.Size(100, 15);
		label42.Size = size;
		this.Label7.TabIndex = 6;
		this.Label7.Text = "Code";
		System.Windows.Forms.TextBox textBox35 = this.txtComments;
		location = new System.Drawing.Point(114, 97);
		textBox35.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox36 = this.txtComments;
		size = new System.Drawing.Size(212, 86);
		textBox36.Size = size;
		this.txtComments.TabIndex = 5;
		System.Windows.Forms.TextBox textBox37 = this.txtSortOrder;
		location = new System.Drawing.Point(114, 71);
		textBox37.Location = location;
		this.txtSortOrder.MaxLength = 5;
		this.txtSortOrder.Name = "txtSortOrder";
		System.Windows.Forms.TextBox textBox38 = this.txtSortOrder;
		size = new System.Drawing.Size(103, 20);
		textBox38.Size = size;
		this.txtSortOrder.TabIndex = 4;
		System.Windows.Forms.TextBox textBox39 = this.TextBox5;
		location = new System.Drawing.Point(114, 45);
		textBox39.Location = location;
		this.TextBox5.MaxLength = 50;
		this.TextBox5.Name = "TextBox5";
		System.Windows.Forms.TextBox textBox40 = this.TextBox5;
		size = new System.Drawing.Size(212, 20);
		textBox40.Size = size;
		this.TextBox5.TabIndex = 3;
		this.TextBox5.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox41 = this.txtName;
		location = new System.Drawing.Point(114, 19);
		textBox41.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox42 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox42.Size = size;
		this.txtName.TabIndex = 2;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label43 = this.lblName;
		location = new System.Drawing.Point(7, 20);
		label43.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label44 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label44.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(678, 6);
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
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { this.btnCustomerComplaints, this.btnDispatchManagement, this.btnCustomerType, this.btnMemberWelcomeLetter, this.btnCustomerComplaintHistory, this.btnCardStatusReport, this.btnDispatchManagementReport });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnCustomerComplaints.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerComplaints.Name = "btnCustomerComplaints";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCustomerComplaints;
		size = new System.Drawing.Size(258, 22);
		toolStripMenuItem.Size = size;
		this.btnCustomerComplaints.Text = "Customer Complaints";
		this.btnDispatchManagement.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDispatchManagement.Name = "btnDispatchManagement";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnDispatchManagement;
		size = new System.Drawing.Size(258, 22);
		toolStripMenuItem2.Size = size;
		this.btnDispatchManagement.Text = "Dispatch Management";
		this.btnCustomerType.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerType.Name = "btnCustomerType";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnCustomerType;
		size = new System.Drawing.Size(258, 22);
		toolStripMenuItem3.Size = size;
		this.btnCustomerType.Text = "Customer Type";
		this.btnMemberWelcomeLetter.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnMemberWelcomeLetter.Name = "btnMemberWelcomeLetter";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnMemberWelcomeLetter;
		size = new System.Drawing.Size(258, 22);
		toolStripMenuItem4.Size = size;
		this.btnMemberWelcomeLetter.Text = "N03-Member Welcome Letter";
		this.btnCustomerComplaintHistory.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCustomerComplaintHistory.Name = "btnCustomerComplaintHistory";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnCustomerComplaintHistory;
		size = new System.Drawing.Size(258, 22);
		toolStripMenuItem5.Size = size;
		this.btnCustomerComplaintHistory.Text = "N05-Customer Complaint History";
		this.btnCardStatusReport.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCardStatusReport.Name = "btnCardStatusReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6 = this.btnCardStatusReport;
		size = new System.Drawing.Size(258, 22);
		toolStripMenuItem6.Size = size;
		this.btnCardStatusReport.Text = "N08-Card Status Report";
		this.btnDispatchManagementReport.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDispatchManagementReport.Name = "btnDispatchManagementReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7 = this.btnDispatchManagementReport;
		size = new System.Drawing.Size(258, 22);
		toolStripMenuItem7.Size = size;
		this.btnDispatchManagementReport.Text = "N09-Dispatch Management Report";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCardStat);
		this.KeyPreview = true;
		this.Name = "frmMemberConfiguration";
		this.Text = "Member Configuration";
		this.TabCardStat.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdComplaintStatus).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdTransactionType).EndInit();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.TabPage3.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdCardDispatch).EndInit();
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox11.PerformLayout();
		this.tabWellcomeLetterInput.ResumeLayout(false);
		this.grpWellcomeLetter.ResumeLayout(false);
		this.grpWellcomeLetter.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridEX3).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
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
			grdAllRecords.RootTable.Columns[1].Width = 150;
			grdAllRecords.RootTable.Columns[2].Width = 150;
			grdAllRecords.RootTable.Columns[3].Width = 150;
			grdTransactionType.RootTable.Columns[0].FormatString = "";
			grdTransactionType.RootTable.Columns[0].Visible = false;
			grdTransactionType.RootTable.Columns[1].Width = 150;
			grdTransactionType.RootTable.Columns[2].Width = 150;
			grdTransactionType.RootTable.Columns[3].Width = 150;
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
				SelectedMode = global::Utility.Utility.EnumDataMode.Disabled;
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
				grdAllRecords.Enabled = false;
				SelectedMode = global::Utility.Utility.EnumDataMode.New;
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
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
				SelectedMode = global::Utility.Utility.EnumDataMode.Edit;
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
				SelectedMode = global::Utility.Utility.EnumDataMode.ReadOnly;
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						Cursor = Cursors.WaitCursor;
						if (TabCardStat.SelectedIndex == 0 && new MemberConfigurationDAL().Deleted(mobjModel))
						{
							int num = grdAllRecords.Row;
							GetAllRecords();
							grdAllRecords_SelectionChanged(null, null);
							if (num > grdAllRecords.RowCount - 1)
							{
								num = grdAllRecords.RowCount - 1;
							}
							if (num >= 0)
							{
								grdAllRecords.Row = num;
							}
						}
						if (TabCardStat.SelectedIndex == 1 && new MemberConfigurationDAL().DeleteComplaint(mobjModel))
						{
							int num2 = grdComplaintStatus.Row;
							GetAllRecords();
							grdComplaintStatus_SelectionChanged(null, null);
							if (num2 > grdComplaintStatus.RowCount - 1)
							{
								num2 = grdComplaintStatus.RowCount - 1;
							}
							if (num2 >= 0)
							{
								grdComplaintStatus.Row = num2;
							}
						}
						if (TabCardStat.SelectedIndex == 2 && new MemberConfigurationDAL().DeleteTransType(mobjModel))
						{
							int num3 = grdComplaintStatus.Row;
							GetAllRecords();
							grdTransactionType_SelectionChanged(null, null);
							if (num3 > grdTransactionType.RowCount - 1)
							{
								num3 = grdTransactionType.RowCount - 1;
							}
							if (num3 >= 0)
							{
								grdTransactionType.Row = num3;
							}
						}
						if (TabCardStat.SelectedIndex == 3 && new MemberConfigurationDAL().DeleteCardDispatch(mobjModel))
						{
							int num4 = grdCardDispatch.Row;
							GetAllRecords();
							grdCardDispatch_SelectionChanged(null, null);
							if (num4 > grdCardDispatch.RowCount - 1)
							{
								num4 = grdCardDispatch.RowCount - 1;
							}
							if (num4 >= 0)
							{
								grdCardDispatch.Row = num4;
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
			cmbCardType.ValueMember = "Customer Type ID";
			cmbCardType.DisplayMember = "Customer Type Name";
			cmbCardType.DataSource = filterDataFromDataTable;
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
			mobjModel = new MemberConfigurationModel();
			MemberConfigurationModel memberConfigurationModel = mobjModel;
			if (TabCardStat.SelectedIndex == 0)
			{
				memberConfigurationModel.ID = intPkId;
				memberConfigurationModel.Code = txtCode.Text;
				memberConfigurationModel.Description = funFilterReserveText(txtDescription.Text);
				memberConfigurationModel.Remarks = funFilterReserveText(txtRemarks.Text);
				memberConfigurationModel.ActivityLog.ShopID = 0;
				memberConfigurationModel.ActivityLog.ScreenTitle = "Card Status";
				memberConfigurationModel.ActivityLog.LogGroup = "Configuration";
				memberConfigurationModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			if (TabCardStat.SelectedIndex == 1)
			{
				memberConfigurationModel.ID = intPkIdComplaint;
				memberConfigurationModel.Code = txtCodeStatus.Text;
				memberConfigurationModel.Description = funFilterReserveText(txtDescriptionStatus.Text);
				memberConfigurationModel.Remarks = funFilterReserveText(txtRemarksStatus.Text);
				memberConfigurationModel.ActivityLog.ShopID = 0;
				memberConfigurationModel.ActivityLog.ScreenTitle = "Complaint Status";
				memberConfigurationModel.ActivityLog.LogGroup = "Configuration";
				memberConfigurationModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			if (TabCardStat.SelectedIndex == 2)
			{
				memberConfigurationModel.ID = intPkIdTransType;
				memberConfigurationModel.Code = txtCodeType.Text;
				memberConfigurationModel.Description = funFilterReserveText(txtDescrptnType.Text);
				memberConfigurationModel.Remarks = funFilterReserveText(txtRemarksType.Text);
				memberConfigurationModel.ActivityLog.ShopID = 0;
				memberConfigurationModel.ActivityLog.ScreenTitle = "Transaction Type";
				memberConfigurationModel.ActivityLog.LogGroup = "Configuration";
				memberConfigurationModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			if (TabCardStat.SelectedIndex == 3)
			{
				memberConfigurationModel.ID = intPkIdDispatchCat;
				memberConfigurationModel.Description = funFilterReserveText(txtTitle.Text);
				memberConfigurationModel.Remarks = funFilterReserveText(txtRemrk.Text);
				memberConfigurationModel.ActivityLog.ShopID = 0;
				memberConfigurationModel.ActivityLog.ScreenTitle = "Card Dispatch Category";
				memberConfigurationModel.ActivityLog.LogGroup = "Configuration";
				memberConfigurationModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			if (TabCardStat.SelectedIndex == 4)
			{
				ArrObjLoyaltyClubLst = new ArrayList();
				MobjLoyaltyClubModal = new LoyaltyClubConfig();
				MobjLoyaltyClubModal.lc_config_name = "Customers_Benifits";
				MobjLoyaltyClubModal.lc_config_value = funFilterReserveText(txtLCBenefits.Text.Trim());
				MobjLoyaltyClubModal.lc_CardType_ID = Conversions.ToInteger(cmbCardType.SelectedValue);
				ArrObjLoyaltyClubLst.Add(MobjLoyaltyClubModal);
				MobjLoyaltyClubModal = new LoyaltyClubConfig();
				MobjLoyaltyClubModal.lc_config_name = "Terms_Conditions";
				MobjLoyaltyClubModal.lc_config_value = funFilterReserveText(txtLCTermsConditions.Text.Trim());
				ArrObjLoyaltyClubLst.Add(MobjLoyaltyClubModal);
				MobjLoyaltyClubModal.LoyaltyClubConfig_ARRAYLIST = ArrObjLoyaltyClubLst;
				memberConfigurationModel.ActivityLog.ShopID = 0;
				memberConfigurationModel.ActivityLog.ScreenTitle = "Wellcome Letter Input";
				memberConfigurationModel.ActivityLog.LogGroup = "Configuration";
				memberConfigurationModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			}
			memberConfigurationModel = null;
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
		try
		{
			DataTable all = new MemberConfigurationDAL().GetAll();
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			DataTable allComplaint = new MemberConfigurationDAL().GetAllComplaint();
			grdComplaintStatus.DataSource = allComplaint;
			grdComplaintStatus.RetrieveStructure();
			ApplyGridSettingsComplaintStatus();
			DataTable allCardDispatch = new MemberConfigurationDAL().GetAllCardDispatch();
			grdCardDispatch.DataSource = allCardDispatch;
			grdCardDispatch.RetrieveStructure();
			GridSettingsCardDispatch();
			DataTable allTransType = new MemberConfigurationDAL().GetAllTransType();
			grdTransactionType.DataSource = allTransType;
			grdTransactionType.RetrieveStructure();
			ApplyGridSettingsTransType();
			ApplyGridSettings();
			DataTable allLCConfgiration = new MemberConfigurationDAL().GetAllLCConfgiration();
			if (allLCConfgiration.Rows.Count > 0)
			{
				txtLCBenefits.Text = string.Empty;
				txtLCTermsConditions.Text = Conversions.ToString(allLCConfgiration.Rows[0][2]);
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
			if (TabCardStat.SelectedIndex == 0 && ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("MsgCodeRequired"));
					txtCode.Focus();
					result = false;
					return result;
				}
				switch (Mode)
				{
				case global::Utility.Utility.EnumDataMode.New:
				{
					string val = txtCode.Text;
					if (new MemberConfigurationDAL().SelectcardCode(val))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeExist"));
						txtCode.Text = "";
						txtCode.Focus();
						result = false;
						return result;
					}
					break;
				}
				case global::Utility.Utility.EnumDataMode.Edit:
					if (new MemberConfigurationDAL().IsCardCodeExists(intPkId, txtCode.Text))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeExist"));
						txtCode.Text = "";
						txtCode.Focus();
						result = false;
						return result;
					}
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDescription.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeDescription"));
					txtDescription.Focus();
					result = false;
					return result;
				}
				FillModel();
				result = true;
				return result;
			}
			if (TabCardStat.SelectedIndex == 1 && ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCodeStatus.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("MsgCodeRequired"));
					txtCodeStatus.Focus();
					result = false;
					return result;
				}
				switch (Mode)
				{
				case global::Utility.Utility.EnumDataMode.New:
				{
					string val2 = txtCodeStatus.Text;
					if (new MemberConfigurationDAL().SelectComplaintCode(val2))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeExist"));
						txtCodeStatus.Text = "";
						txtCodeStatus.Focus();
						result = false;
						return result;
					}
					break;
				}
				case global::Utility.Utility.EnumDataMode.Edit:
					if (new MemberConfigurationDAL().IsComplaintCodeExists(intPkIdComplaint, txtCodeStatus.Text))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeExist"));
						txtCodeStatus.Text = "";
						txtCodeStatus.Focus();
						result = false;
						return result;
					}
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDescriptionStatus.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeDescription"));
					txtDescriptionStatus.Focus();
					result = false;
					return result;
				}
				FillModel();
				result = true;
				return result;
			}
			if (TabCardStat.SelectedIndex == 2 && ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCodeType.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("MsgCodeRequired"));
					txtCodeType.Focus();
					result = false;
					return result;
				}
				switch (Mode)
				{
				case global::Utility.Utility.EnumDataMode.New:
				{
					string val3 = txtCodeType.Text;
					if (new MemberConfigurationDAL().SelectTransCode(val3))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeExist"));
						txtCodeType.Text = "";
						txtCodeType.Focus();
						result = false;
						return result;
					}
					break;
				}
				case global::Utility.Utility.EnumDataMode.Edit:
					if (new MemberConfigurationDAL().IsTransCodeExists(intPkIdTransType, txtCodeType.Text))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeExist"));
						txtCodeType.Text = "";
						txtCodeType.Focus();
						result = false;
						return result;
					}
					break;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDescrptnType.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCodeDescription"));
					txtDescrptnType.Focus();
					result = false;
					return result;
				}
				FillModel();
				result = true;
				return result;
			}
			if (TabCardStat.SelectedIndex == 3 && ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTitle.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTitle"));
					txtTitle.Focus();
					result = false;
					return result;
				}
				FillModel();
				result = true;
				return result;
			}
			if (TabCardStat.SelectedIndex == 4 && Mode == global::Utility.Utility.EnumDataMode.Edit)
			{
				FillModel();
				result = true;
				return result;
			}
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
			intPkId = 0;
			txtCode.Text = "";
			txtDescription.Text = "";
			txtRemarks.Text = "";
			ActiveControl = txtCode;
			intPkId = 0;
			txtCodeStatus.Text = "";
			txtDescriptionStatus.Text = "";
			txtRemarksStatus.Text = "";
			chkIsResolved.Checked = false;
			intPkId = 0;
			txtCodeType.Text = "";
			txtDescrptnType.Text = "";
			txtRemarksType.Text = "";
			chkDispatchOut.Checked = false;
			txtTitle.Text = "";
			txtRemrk.Text = "";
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
					bool dispatch = (chkDispatchOut.Checked ? true : false);
					Cursor = Cursors.WaitCursor;
					if (TabCardStat.SelectedIndex == 0 && new MemberConfigurationDAL().Add(mobjModel))
					{
						GetAllRecords();
						ReSetControls();
					}
					if (TabCardStat.SelectedIndex == 1 && new MemberConfigurationDAL().AddComplaint(mobjModel, Conversions.ToBoolean(Interaction.IIf(chkIsResolved.Checked, "True", "False"))))
					{
						GetAllRecords();
						ReSetControls();
					}
					if (TabCardStat.SelectedIndex == 2 && new MemberConfigurationDAL().AddTransactionType(mobjModel, dispatch))
					{
						GetAllRecords();
						ReSetControls();
					}
					if (TabCardStat.SelectedIndex == 3 && new MemberConfigurationDAL().AddDispatchCategory(mobjModel))
					{
						GetAllRecords();
						ReSetControls();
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
						if (TabCardStat.SelectedIndex == 0 && new MemberConfigurationDAL().Update(mobjModel))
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
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.ID, TextCompare: false))
								{
									grdAllRecords.Row = num2;
									break;
								}
								num2 = (short)unchecked(num2 + 1);
							}
							grdAllRecords_SelectionChanged(null, null);
						}
						if (TabCardStat.SelectedIndex == 1 && new MemberConfigurationDAL().UpdateComplaint(mobjModel))
						{
							GetAllRecords();
							short num5 = (short)(grdComplaintStatus.RowCount - 1);
							short num6 = 0;
							while (true)
							{
								short num7 = num6;
								short num4 = num5;
								if (num7 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdComplaintStatus.GetRow(num6).Cells[0].Value, mobjModel.ID, TextCompare: false))
								{
									grdComplaintStatus.Row = num6;
									break;
								}
								num6 = (short)unchecked(num6 + 1);
							}
							grdComplaintStatus_SelectionChanged(null, null);
						}
						if (TabCardStat.SelectedIndex == 2 && new MemberConfigurationDAL().UpdateTransactionType(mobjModel))
						{
							GetAllRecords();
							short num8 = (short)(grdTransactionType.RowCount - 1);
							short num9 = 0;
							while (true)
							{
								short num10 = num9;
								short num4 = num8;
								if (num10 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdTransactionType.GetRow(num9).Cells[0].Value, mobjModel.ID, TextCompare: false))
								{
									grdTransactionType.Row = num9;
									break;
								}
								num9 = (short)unchecked(num9 + 1);
							}
							grdTransactionType_SelectionChanged(null, null);
						}
						if (TabCardStat.SelectedIndex == 3 && new MemberConfigurationDAL().UpdateCardDispatch(mobjModel))
						{
							GetAllRecords();
							short num11 = (short)(grdCardDispatch.RowCount - 1);
							short num12 = 0;
							while (true)
							{
								short num13 = num12;
								short num4 = num11;
								if (num13 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdCardDispatch.GetRow(num12).Cells[0].Value, mobjModel.ID, TextCompare: false))
								{
									grdCardDispatch.Row = num12;
									break;
								}
								num12 = (short)unchecked(num12 + 1);
							}
							grdCardDispatch_SelectionChanged(null, null);
						}
						if (TabCardStat.SelectedIndex != 4 || new MemberConfigurationDAL().AddLoyaltyClubConfigurations(MobjLoyaltyClubModal))
						{
						}
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
					}
					else
					{
						Cursor = Cursors.Arrow;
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
				if (TabCardStat.SelectedIndex == 0)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
				grdAllRecords_SelectionChanged(null, null);
				if (TabCardStat.SelectedIndex == 1)
				{
					grdComplaintStatus_SelectionChanged(null, null);
				}
				if (TabCardStat.SelectedIndex == 2)
				{
					grdTransactionType_SelectionChanged(null, null);
				}
				if (TabCardStat.SelectedIndex == 3)
				{
					grdCardDispatch_SelectionChanged(null, null);
				}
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

	private void frmMemberConfiguration_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmMemberConfiguration_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Loyality Club Configuration");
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

	private void frmMemberConfiguration_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			ReSetControls();
			FillCombos();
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
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
				return;
			}
			if (grdAllRecords.RowCount > 0)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
					return;
				}
				if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					txtDescription.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					txtRemarks.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString()));
				}
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
				if (TabCardStat.SelectedIndex == 0)
				{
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
				if (TabCardStat.SelectedIndex == 1)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
					{
						grdComplaintStatus.Row = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
					{
						if (grdComplaintStatus.Row > 0)
						{
							grdComplaintStatus.Row -= 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
					{
						if (grdComplaintStatus.Row >= 0)
						{
							grdComplaintStatus.Row += 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
					{
						grdComplaintStatus.Row = grdComplaintStatus.RowCount - 1;
					}
				}
				if (TabCardStat.SelectedIndex != 2)
				{
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdTransactionType.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdTransactionType.Row > 0)
					{
						grdTransactionType.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdTransactionType.Row >= 0)
					{
						grdTransactionType.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdTransactionType.Row = grdTransactionType.RowCount - 1;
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

	private void grdComplaintStatus_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdComplaintStatus.DataSource).Rows.Count == 0)
			{
				ReSetControls();
				return;
			}
			if (grdComplaintStatus.RowCount > 0)
			{
				if (grdComplaintStatus.GetRow().RowType == RowType.TotalRow)
				{
					grdComplaintStatus.Row = checked(grdComplaintStatus.Row - 1);
					return;
				}
				if (grdComplaintStatus.GetRow().RowType != RowType.FilterRow)
				{
					intPkIdComplaint = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdComplaintStatus.GetValue(0).ToString()), 0, Convert.ToInt32(grdComplaintStatus.GetValue(0).ToString())));
					txtCodeStatus.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdComplaintStatus.GetValue(1).ToString()), " ", grdComplaintStatus.GetValue(1).ToString()));
					txtDescriptionStatus.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdComplaintStatus.GetValue(2).ToString()), " ", grdComplaintStatus.GetValue(2).ToString()));
					txtRemarksStatus.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdComplaintStatus.GetValue(3).ToString()), " ", grdComplaintStatus.GetValue(3).ToString()));
					chkIsResolved.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdComplaintStatus.GetValue(4).ToString()), "False", grdComplaintStatus.GetValue(4).ToString()));
				}
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdTransactionType_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdTransactionType.DataSource).Rows.Count == 0)
			{
				ReSetControls();
				return;
			}
			if (grdTransactionType.RowCount > 0)
			{
				if (grdTransactionType.GetRow().RowType == RowType.TotalRow)
				{
					grdTransactionType.Row = checked(grdTransactionType.Row - 1);
					return;
				}
				if (grdTransactionType.GetRow().RowType != RowType.FilterRow)
				{
					intPkIdTransType = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdTransactionType.GetValue(0).ToString()), 0, Convert.ToInt32(grdTransactionType.GetValue(0).ToString())));
					txtCodeType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdTransactionType.GetValue(1).ToString()), " ", grdTransactionType.GetValue(1).ToString()));
					txtDescrptnType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdTransactionType.GetValue(2).ToString()), " ", grdTransactionType.GetValue(2).ToString()));
					txtRemarksType.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdTransactionType.GetValue(3).ToString()), " ", grdTransactionType.GetValue(3).ToString()));
					chkDispatchOut.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdTransactionType.GetValue(4).ToString()), "False", grdTransactionType.GetValue(4).ToString()));
				}
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabCardStat_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabCardStat.SelectedIndex == 0)
			{
				ActiveControl = txtCode;
			}
			else if (TabCardStat.SelectedIndex == 1)
			{
				ActiveControl = txtCodeStatus;
			}
			else if (TabCardStat.SelectedIndex == 2)
			{
				ActiveControl = txtCodeType;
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

	private void grdCardDispatch_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdCardDispatch.DataSource).Rows.Count == 0)
			{
				ReSetControls();
				return;
			}
			if (grdCardDispatch.RowCount > 0)
			{
				if (grdCardDispatch.GetRow().RowType == RowType.TotalRow)
				{
					grdCardDispatch.Row = checked(grdCardDispatch.Row - 1);
					return;
				}
				if (grdCardDispatch.GetRow().RowType != RowType.FilterRow)
				{
					intPkIdDispatchCat = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdCardDispatch.GetValue(0).ToString()), 0, Convert.ToInt32(grdCardDispatch.GetValue(0).ToString())));
					txtTitle.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdCardDispatch.GetValue(1).ToString()), " ", grdCardDispatch.GetValue(1).ToString()));
					txtRemrk.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdCardDispatch.GetValue(2).ToString()), " ", grdCardDispatch.GetValue(2).ToString()));
				}
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void GridSettingsCardDispatch(string Condition = "")
	{
		try
		{
			grdCardDispatch.RootTable.Columns[0].FormatString = "";
			grdCardDispatch.RootTable.Columns[0].Visible = false;
			grdCardDispatch.RootTable.Columns[1].Width = 150;
			grdCardDispatch.RootTable.Columns[2].Width = 150;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettingsComplaintStatus(string Condition = "")
	{
		try
		{
			grdComplaintStatus.RootTable.Columns[0].FormatString = "";
			grdComplaintStatus.RootTable.Columns[0].Visible = false;
			grdComplaintStatus.RootTable.Columns[1].Width = 150;
			grdComplaintStatus.RootTable.Columns[2].Width = 150;
			grdComplaintStatus.RootTable.Columns[3].Width = 150;
			grdComplaintStatus.RootTable.Columns[4].Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettingsTransType(string Condition = "")
	{
		try
		{
			grdTransactionType.RootTable.Columns[0].FormatString = "";
			grdTransactionType.RootTable.Columns[0].Visible = false;
			grdTransactionType.RootTable.Columns[1].Width = 150;
			grdTransactionType.RootTable.Columns[2].Width = 150;
			grdTransactionType.RootTable.Columns[3].Width = 150;
			grdTransactionType.RootTable.Columns[4].Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	public string GetLoyaltyClubConfigurationValue(string Key)
	{
		try
		{
			string selectCommandText = " SELECT     lc_config_no AS [Configuration No], lc_config_name AS [Configuration Name], lc_config_value AS [Configuration Value] FROM         tblLoyatyClubConfiguration where lc_config_name='" + Key + "'ORDER BY [Configuration No]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLoyaltyClubConfigurationList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0]["Configuration Value"].ToString();
			}
			return "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	private void TabCardStat_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabCardStat.SelectedIndex == 4)
			{
				btnCancel.Enabled = false;
				btnSave.Enabled = false;
				btnDelete.Enabled = false;
				btnNew.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnFirst.Enabled = false;
				btnLast.Enabled = false;
				btnUpdate.Enabled = true;
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	private void cmbCardType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cmbCardType.SelectedValue, 0, TextCompare: false))
			{
				DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select lc_config_value from tblLoyatyClubConfiguration where lc_config_name='Customers_Benifits' and lc_cardType_id=", cmbCardType.SelectedValue), "")));
				if (dataRow != null)
				{
					txtLCBenefits.Text = Conversions.ToString(dataRow[0]);
				}
				else
				{
					txtLCBenefits.Text = string.Empty;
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

	private void btnCustomerComplaints_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCustomerComplaint);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnDispatchManagement_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmDispatchManagment);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerType_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCustomerType);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnMemberWelcomeLetter_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmMemberWelcome);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCustomerComplaintHistory_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmMemberCamplaintHistory);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnCardStatusReport_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCardStatusReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnDispatchManagementReport_Click(object sender, EventArgs e)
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
			mDIParent.ShowForm(MyProject.Forms.frmCardDispatchReport);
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
