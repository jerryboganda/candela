using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
public class frmCardStatusReprotAndAction : Form, IGeneral
{
	private enum EnumGridCardStatus
	{
		CustomerName,
		StartDate,
		ShopID,
		ShopName,
		FamilyCode,
		ShopAddress,
		MemberID,
		MemberTypeID,
		MemberNO,
		ExpiryDate,
		CustomerAdd,
		Email,
		NetPrice,
		CardType,
		Checked,
		cardApproval
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("CardStatusReportAndAction")]
	private TabControl _CardStatusReportAndAction;

	[AccessedThroughProperty("TabPgMemberBulkGen")]
	private TabPage _TabPgMemberBulkGen;

	[AccessedThroughProperty("grdResult")]
	private GroupBox _grdResult;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cmbShop")]
	private ComboBox _cmbShop;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpTO")]
	private DateTimePicker _dtpTO;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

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

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("RadioButton4")]
	private RadioButton _RadioButton4;

	[AccessedThroughProperty("RadioButton6")]
	private RadioButton _RadioButton6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("btnProcess")]
	private Button _btnProcess;

	[AccessedThroughProperty("cboUpgradeall")]
	private ComboBox _cboUpgradeall;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("dtpNTo")]
	private DateTimePicker _dtpNTo;

	[AccessedThroughProperty("dtpNfrom")]
	private DateTimePicker _dtpNfrom;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("btnNeartoExpire")]
	private Button _btnNeartoExpire;

	[AccessedThroughProperty("cbocards")]
	private ComboBox _cbocards;

	[AccessedThroughProperty("cboReadyToUpgrad")]
	private ComboBox _cboReadyToUpgrad;

	[AccessedThroughProperty("cboCardGroup")]
	private ComboBox _cboCardGroup;

	[AccessedThroughProperty("btnProces")]
	private Button _btnProces;

	[AccessedThroughProperty("ComboBox6")]
	private ComboBox _ComboBox6;

	[AccessedThroughProperty("cboSelectAll")]
	private CheckBox _cboSelectAll;

	[AccessedThroughProperty("ChkDateAndShop")]
	private CheckBox _ChkDateAndShop;

	[AccessedThroughProperty("btnApproved")]
	private Button _btnApproved;

	[AccessedThroughProperty("btnEmail")]
	private Button _btnEmail;

	private NameValueCollection mobjControlList;

	private MembershipPolicyModel mobjModel;

	private int intPkId;

	internal virtual TabControl CardStatusReportAndAction
	{
		[DebuggerNonUserCode]
		get
		{
			return _CardStatusReportAndAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CardStatusReportAndAction = value;
		}
	}

	internal virtual TabPage TabPgMemberBulkGen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgMemberBulkGen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgMemberBulkGen = value;
		}
	}

	internal virtual GroupBox grdResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResult = value;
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

	internal virtual DateTimePicker dtpTO
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTO = value;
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

	internal virtual RadioButton RadioButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton4 = value;
		}
	}

	internal virtual RadioButton RadioButton6
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton6 = value;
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

	internal virtual Button btnProcess
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProcess_Click;
			if (_btnProcess != null)
			{
				_btnProcess.Click -= value2;
			}
			_btnProcess = value;
			if (_btnProcess != null)
			{
				_btnProcess.Click += value2;
			}
		}
	}

	internal virtual ComboBox cboUpgradeall
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboUpgradeall;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboUpgradeall = value;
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

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual DateTimePicker dtpNTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpNTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpNTo = value;
		}
	}

	internal virtual DateTimePicker dtpNfrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpNfrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpNfrom = value;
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

	internal virtual Button btnNeartoExpire
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNeartoExpire;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNeartoExpire_Click;
			if (_btnNeartoExpire != null)
			{
				_btnNeartoExpire.Click -= value2;
			}
			_btnNeartoExpire = value;
			if (_btnNeartoExpire != null)
			{
				_btnNeartoExpire.Click += value2;
			}
		}
	}

	internal virtual ComboBox cbocards
	{
		[DebuggerNonUserCode]
		get
		{
			return _cbocards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cbocards = value;
		}
	}

	internal virtual ComboBox cboReadyToUpgrad
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboReadyToUpgrad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboReadyToUpgrad = value;
		}
	}

	internal virtual ComboBox cboCardGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCardGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCardGroup = value;
		}
	}

	internal virtual Button btnProces
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProces;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnProces = value;
		}
	}

	internal virtual ComboBox ComboBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox6 = value;
		}
	}

	internal virtual CheckBox cboSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSelectAll_CheckedChanged;
			if (_cboSelectAll != null)
			{
				_cboSelectAll.CheckedChanged -= value2;
			}
			_cboSelectAll = value;
			if (_cboSelectAll != null)
			{
				_cboSelectAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox ChkDateAndShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkDateAndShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkDateAndShop_CheckedChanged;
			if (_ChkDateAndShop != null)
			{
				_ChkDateAndShop.CheckedChanged -= value2;
			}
			_ChkDateAndShop = value;
			if (_ChkDateAndShop != null)
			{
				_ChkDateAndShop.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnApproved
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApproved;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnApproved_Click;
			if (_btnApproved != null)
			{
				_btnApproved.Click -= value2;
			}
			_btnApproved = value;
			if (_btnApproved != null)
			{
				_btnApproved.Click += value2;
			}
		}
	}

	internal virtual Button btnEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnEmail_Click;
			if (_btnEmail != null)
			{
				_btnEmail.Click -= value2;
			}
			_btnEmail = value;
			if (_btnEmail != null)
			{
				_btnEmail.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmCardStatusReprotAndAction()
	{
		base.KeyDown += frmCardStatusReprotAndAction_KeyDown;
		base.Load += frmCardStatusReprotAndAction_Load;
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
		this.components = new System.ComponentModel.Container();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCardStatusReprotAndAction));
		this.CardStatusReportAndAction = new System.Windows.Forms.TabControl();
		this.TabPgMemberBulkGen = new System.Windows.Forms.TabPage();
		this.grdResult = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cboSelectAll = new System.Windows.Forms.CheckBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.btnNeartoExpire = new System.Windows.Forms.Button();
		this.dtpNfrom = new System.Windows.Forms.DateTimePicker();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.dtpNTo = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.ChkDateAndShop = new System.Windows.Forms.CheckBox();
		this.cmbShop = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpTO = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cbocards = new System.Windows.Forms.ComboBox();
		this.cboReadyToUpgrad = new System.Windows.Forms.ComboBox();
		this.cboCardGroup = new System.Windows.Forms.ComboBox();
		this.RadioButton4 = new System.Windows.Forms.RadioButton();
		this.Label5 = new System.Windows.Forms.Label();
		this.RadioButton6 = new System.Windows.Forms.RadioButton();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnEmail = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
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
		this.btnApproved = new System.Windows.Forms.Button();
		this.btnProcess = new System.Windows.Forms.Button();
		this.cboUpgradeall = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnProces = new System.Windows.Forms.Button();
		this.ComboBox6 = new System.Windows.Forms.ComboBox();
		this.CardStatusReportAndAction.SuspendLayout();
		this.TabPgMemberBulkGen.SuspendLayout();
		this.grdResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.SuspendLayout();
		this.CardStatusReportAndAction.Controls.Add(this.TabPgMemberBulkGen);
		System.Windows.Forms.TabControl cardStatusReportAndAction = this.CardStatusReportAndAction;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		cardStatusReportAndAction.Location = location;
		System.Windows.Forms.TabControl cardStatusReportAndAction2 = this.CardStatusReportAndAction;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		cardStatusReportAndAction2.Margin = margin;
		this.CardStatusReportAndAction.Name = "CardStatusReportAndAction";
		System.Windows.Forms.TabControl cardStatusReportAndAction3 = this.CardStatusReportAndAction;
		location = new System.Drawing.Point(0, 0);
		cardStatusReportAndAction3.Padding = location;
		this.CardStatusReportAndAction.SelectedIndex = 0;
		System.Windows.Forms.TabControl cardStatusReportAndAction4 = this.CardStatusReportAndAction;
		System.Drawing.Size size = new System.Drawing.Size(1021, 466);
		cardStatusReportAndAction4.Size = size;
		this.CardStatusReportAndAction.TabIndex = 1;
		this.TabPgMemberBulkGen.Controls.Add(this.grdResult);
		this.TabPgMemberBulkGen.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgMemberBulkGen = this.TabPgMemberBulkGen;
		location = new System.Drawing.Point(4, 22);
		tabPgMemberBulkGen.Location = location;
		System.Windows.Forms.TabPage tabPgMemberBulkGen2 = this.TabPgMemberBulkGen;
		margin = new System.Windows.Forms.Padding(0);
		tabPgMemberBulkGen2.Margin = margin;
		this.TabPgMemberBulkGen.Name = "TabPgMemberBulkGen";
		System.Windows.Forms.TabPage tabPgMemberBulkGen3 = this.TabPgMemberBulkGen;
		size = new System.Drawing.Size(1013, 440);
		tabPgMemberBulkGen3.Size = size;
		this.TabPgMemberBulkGen.TabIndex = 0;
		this.TabPgMemberBulkGen.Text = "Card Status Report and Action";
		this.TabPgMemberBulkGen.UseVisualStyleBackColor = true;
		this.grdResult.Controls.Add(this.grdAllRecords);
		this.grdResult.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grdResult;
		location = new System.Drawing.Point(6, 158);
		groupBox.Location = location;
		this.grdResult.Name = "grdResult";
		System.Windows.Forms.GroupBox groupBox2 = this.grdResult;
		size = new System.Drawing.Size(1003, 357);
		groupBox2.Size = size;
		this.grdResult.TabIndex = 1;
		this.grdResult.TabStop = false;
		this.grdResult.Text = "Result";
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 14);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 263);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.cboSelectAll);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 1);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1004, 162);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.cboSelectAll.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.cboSelectAll;
		location = new System.Drawing.Point(755, 136);
		checkBox.Location = location;
		this.cboSelectAll.Name = "cboSelectAll";
		System.Windows.Forms.CheckBox checkBox2 = this.cboSelectAll;
		size = new System.Drawing.Size(70, 17);
		checkBox2.Size = size;
		this.cboSelectAll.TabIndex = 10;
		this.cboSelectAll.Text = "Select All";
		this.cboSelectAll.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.btnNeartoExpire);
		this.GroupBox6.Controls.Add(this.dtpNfrom);
		this.GroupBox6.Controls.Add(this.Label8);
		this.GroupBox6.Controls.Add(this.Label7);
		this.GroupBox6.Controls.Add(this.dtpNTo);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(701, 10);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(290, 115);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 6;
		this.GroupBox6.TabStop = false;
		this.btnNeartoExpire.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnNeartoExpire;
		location = new System.Drawing.Point(84, 86);
		button.Location = location;
		this.btnNeartoExpire.Name = "btnNeartoExpire";
		System.Windows.Forms.Button button2 = this.btnNeartoExpire;
		size = new System.Drawing.Size(109, 23);
		button2.Size = size;
		this.btnNeartoExpire.TabIndex = 11;
		this.btnNeartoExpire.Text = "Near To Expire";
		this.btnNeartoExpire.UseVisualStyleBackColor = true;
		this.dtpNfrom.CustomFormat = "dd/MM/yyyy";
		this.dtpNfrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpNfrom;
		location = new System.Drawing.Point(84, 17);
		dateTimePicker.Location = location;
		this.dtpNfrom.Name = "dtpNfrom";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpNfrom;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker2.Size = size;
		this.dtpNfrom.TabIndex = 9;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label8;
		location = new System.Drawing.Point(19, 21);
		label.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label2 = this.Label8;
		size = new System.Drawing.Size(34, 13);
		label2.Size = size;
		this.Label8.TabIndex = 7;
		this.Label8.Text = "From";
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(29, 52);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(22, 13);
		label4.Size = size;
		this.Label7.TabIndex = 8;
		this.Label7.Text = "To";
		this.dtpNTo.CustomFormat = "dd/MM/yyyy";
		this.dtpNTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpNTo;
		location = new System.Drawing.Point(84, 48);
		dateTimePicker3.Location = location;
		this.dtpNTo.Name = "dtpNTo";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpNTo;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker4.Size = size;
		this.dtpNTo.TabIndex = 10;
		this.btnGenerateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(844, 130);
		button3.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		size = new System.Drawing.Size(147, 26);
		button4.Size = size;
		this.btnGenerateReport.TabIndex = 9;
		this.btnGenerateReport.Text = "Generate Report";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.ChkDateAndShop);
		this.GroupBox3.Controls.Add(this.cmbShop);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.dtpTO);
		this.GroupBox3.Controls.Add(this.dtpFrom);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(369, 10);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(326, 115);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 8;
		this.GroupBox3.TabStop = false;
		this.ChkDateAndShop.AutoSize = true;
		System.Windows.Forms.CheckBox chkDateAndShop = this.ChkDateAndShop;
		location = new System.Drawing.Point(6, 2);
		chkDateAndShop.Location = location;
		this.ChkDateAndShop.Name = "ChkDateAndShop";
		System.Windows.Forms.CheckBox chkDateAndShop2 = this.ChkDateAndShop;
		size = new System.Drawing.Size(137, 17);
		chkDateAndShop2.Size = size;
		this.ChkDateAndShop.TabIndex = 6;
		this.ChkDateAndShop.Text = "Include Date And Shop";
		this.ChkDateAndShop.UseVisualStyleBackColor = true;
		this.cmbShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShop.FormattingEnabled = true;
		this.cmbShop.Items.AddRange(new object[3] { "--All--", "Shop 1", "Shop 2" });
		System.Windows.Forms.ComboBox comboBox = this.cmbShop;
		location = new System.Drawing.Point(94, 78);
		comboBox.Location = location;
		this.cmbShop.Name = "cmbShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShop;
		size = new System.Drawing.Size(147, 21);
		comboBox2.Size = size;
		this.cmbShop.TabIndex = 5;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(15, 80);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(36, 13);
		label6.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Shop";
		this.dtpTO.CustomFormat = "dd/MM/yyyy";
		this.dtpTO.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpTO;
		location = new System.Drawing.Point(94, 52);
		dateTimePicker5.Location = location;
		this.dtpTO.Name = "dtpTO";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpTO;
		size = new System.Drawing.Size(147, 20);
		dateTimePicker6.Size = size;
		this.dtpTO.TabIndex = 3;
		this.dtpFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFrom;
		location = new System.Drawing.Point(94, 25);
		dateTimePicker7.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFrom;
		size = new System.Drawing.Size(147, 20);
		dateTimePicker8.Size = size;
		this.dtpFrom.TabIndex = 2;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(15, 52);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(72, 13);
		label8.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "Expiry Date";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(15, 30);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(65, 13);
		label10.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Start Date";
		this.GroupBox2.Controls.Add(this.cbocards);
		this.GroupBox2.Controls.Add(this.cboReadyToUpgrad);
		this.GroupBox2.Controls.Add(this.cboCardGroup);
		this.GroupBox2.Controls.Add(this.RadioButton4);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.RadioButton6);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(8, 10);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(355, 115);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 7;
		this.GroupBox2.TabStop = false;
		this.cbocards.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbocards.FormattingEnabled = true;
		this.cbocards.Items.AddRange(new object[3] { "--Select--", "Theft", "Loss" });
		System.Windows.Forms.ComboBox comboBox3 = this.cbocards;
		location = new System.Drawing.Point(166, 68);
		comboBox3.Location = location;
		this.cbocards.Name = "cbocards";
		System.Windows.Forms.ComboBox comboBox4 = this.cbocards;
		size = new System.Drawing.Size(158, 21);
		comboBox4.Size = size;
		this.cbocards.TabIndex = 9;
		this.cboReadyToUpgrad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboReadyToUpgrad.FormattingEnabled = true;
		this.cboReadyToUpgrad.Items.AddRange(new object[3] { "--Select--", "Gold", "Silver" });
		System.Windows.Forms.ComboBox comboBox5 = this.cboReadyToUpgrad;
		location = new System.Drawing.Point(166, 43);
		comboBox5.Location = location;
		this.cboReadyToUpgrad.Name = "cboReadyToUpgrad";
		System.Windows.Forms.ComboBox comboBox6 = this.cboReadyToUpgrad;
		size = new System.Drawing.Size(158, 21);
		comboBox6.Size = size;
		this.cboReadyToUpgrad.TabIndex = 8;
		this.cboCardGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCardGroup.FormattingEnabled = true;
		this.cboCardGroup.Items.AddRange(new object[3] { "--Select--", "Gold", "Silver" });
		System.Windows.Forms.ComboBox comboBox7 = this.cboCardGroup;
		location = new System.Drawing.Point(166, 18);
		comboBox7.Location = location;
		this.cboCardGroup.Name = "cboCardGroup";
		System.Windows.Forms.ComboBox comboBox8 = this.cboCardGroup;
		size = new System.Drawing.Size(158, 21);
		comboBox8.Size = size;
		this.cboCardGroup.TabIndex = 7;
		this.RadioButton4.AutoSize = true;
		this.RadioButton4.Checked = true;
		this.RadioButton4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton = this.RadioButton4;
		location = new System.Drawing.Point(16, 42);
		radioButton.Location = location;
		this.RadioButton4.Name = "RadioButton4";
		System.Windows.Forms.RadioButton radioButton2 = this.RadioButton4;
		size = new System.Drawing.Size(147, 17);
		radioButton2.Size = size;
		this.RadioButton4.TabIndex = 2;
		this.RadioButton4.TabStop = true;
		this.RadioButton4.Text = "Ready to Upgrade to ";
		this.RadioButton4.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(16, 20);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(71, 13);
		label12.Size = size;
		this.Label5.TabIndex = 0;
		this.Label5.Text = "Card Group";
		this.RadioButton6.AutoSize = true;
		this.RadioButton6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton3 = this.RadioButton6;
		location = new System.Drawing.Point(16, 67);
		radioButton3.Location = location;
		this.RadioButton6.Name = "RadioButton6";
		System.Windows.Forms.RadioButton radioButton4 = this.RadioButton6;
		size = new System.Drawing.Size(109, 17);
		radioButton4.Size = size;
		this.RadioButton6.TabIndex = 4;
		this.RadioButton6.Text = "Cards that are ";
		this.RadioButton6.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(3, 558);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		this.btnEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnEmail;
		location = new System.Drawing.Point(16, 40);
		button5.Location = location;
		this.btnEmail.Name = "btnEmail";
		System.Windows.Forms.Button button6 = this.btnEmail;
		size = new System.Drawing.Size(126, 40);
		button6.Size = size;
		this.btnEmail.TabIndex = 10;
		this.btnEmail.Text = "Send Approval request";
		this.btnEmail.UseVisualStyleBackColor = true;
		this.btnExit.ImageIndex = 9;
		this.btnExit.ImageList = this.ImageList1;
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
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "new_up.ico");
		this.ImageList1.Images.SetKeyName(1, "save_up.ico");
		this.ImageList1.Images.SetKeyName(2, "Update.ico");
		this.ImageList1.Images.SetKeyName(3, "previous_up.ico");
		this.ImageList1.Images.SetKeyName(4, "cancel_up.ico");
		this.ImageList1.Images.SetKeyName(5, "delete_up.ico");
		this.ImageList1.Images.SetKeyName(6, "first_up.ico");
		this.ImageList1.Images.SetKeyName(7, "last_up.ico");
		this.ImageList1.Images.SetKeyName(8, "next_up.ico");
		this.ImageList1.Images.SetKeyName(9, "exit_up.ico");
		this.btnFirst.ImageIndex = 6;
		this.btnFirst.ImageList = this.ImageList1;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 9;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.ImageIndex = 4;
		this.btnCancel.ImageList = this.ImageList1;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.ImageIndex = 3;
		this.btnPrevious.ImageList = this.ImageList1;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.ImageIndex = 5;
		this.btnDelete.ImageList = this.ImageList1;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.ImageIndex = 8;
		this.btnNext.ImageList = this.ImageList1;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 7;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.ImageIndex = 2;
		this.btnUpdate.ImageList = this.ImageList1;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.ImageIndex = 7;
		this.btnLast.ImageList = this.ImageList1;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 6;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.ImageIndex = 1;
		this.btnSave.ImageList = this.ImageList1;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.ImageKey = "new_up.ico";
		this.btnNew.ImageList = this.ImageList1;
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
		this.GroupBox7.Controls.Add(this.btnEmail);
		this.GroupBox7.Controls.Add(this.btnApproved);
		this.GroupBox7.Controls.Add(this.btnProcess);
		this.GroupBox7.Controls.Add(this.cboUpgradeall);
		this.GroupBox7.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(4, 469);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(386, 86);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 6;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Upgrade All Cards";
		this.btnApproved.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this.btnApproved;
		location = new System.Drawing.Point(207, 49);
		button27.Location = location;
		this.btnApproved.Name = "btnApproved";
		System.Windows.Forms.Button button28 = this.btnApproved;
		size = new System.Drawing.Size(77, 30);
		button28.Size = size;
		this.btnApproved.TabIndex = 4;
		this.btnApproved.Text = "Approved";
		this.btnApproved.UseVisualStyleBackColor = true;
		this.btnProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this.btnProcess;
		location = new System.Drawing.Point(292, 49);
		button29.Location = location;
		this.btnProcess.Name = "btnProcess";
		System.Windows.Forms.Button button30 = this.btnProcess;
		size = new System.Drawing.Size(77, 30);
		button30.Size = size;
		this.btnProcess.TabIndex = 3;
		this.btnProcess.Text = "Process";
		this.btnProcess.UseVisualStyleBackColor = true;
		this.cboUpgradeall.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboUpgradeall.FormattingEnabled = true;
		this.cboUpgradeall.Items.AddRange(new object[3] { "--Select--", "Gold", "Silver" });
		System.Windows.Forms.ComboBox comboBox9 = this.cboUpgradeall;
		location = new System.Drawing.Point(162, 23);
		comboBox9.Location = location;
		this.cboUpgradeall.Name = "cboUpgradeall";
		System.Windows.Forms.ComboBox comboBox10 = this.cboUpgradeall;
		size = new System.Drawing.Size(207, 21);
		comboBox10.Size = size;
		this.cboUpgradeall.TabIndex = 2;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(13, 23);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(122, 13);
		label14.Size = size;
		this.Label6.TabIndex = 0;
		this.Label6.Text = "Upgrade all cards to";
		this.btnProces.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this.btnProces;
		location = new System.Drawing.Point(243, 50);
		button31.Location = location;
		this.btnProces.Name = "btnProces";
		System.Windows.Forms.Button button32 = this.btnProces;
		size = new System.Drawing.Size(77, 30);
		button32.Size = size;
		this.btnProces.TabIndex = 3;
		this.btnProces.Text = "Process";
		this.btnProces.UseVisualStyleBackColor = true;
		this.ComboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox6.FormattingEnabled = true;
		this.ComboBox6.Items.AddRange(new object[3] { "--Select--", "Gold", "Silver" });
		System.Windows.Forms.ComboBox comboBox11 = this.ComboBox6;
		location = new System.Drawing.Point(162, 23);
		comboBox11.Location = location;
		this.ComboBox6.Name = "ComboBox6";
		System.Windows.Forms.ComboBox comboBox12 = this.ComboBox6;
		size = new System.Drawing.Size(158, 21);
		comboBox12.Size = size;
		this.ComboBox6.TabIndex = 2;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 746);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.GroupBox7);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.CardStatusReportAndAction);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmCardStatusReprotAndAction";
		this.Text = "Card Status Report And Action";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.CardStatusReportAndAction.ResumeLayout(false);
		this.TabPgMemberBulkGen.ResumeLayout(false);
		this.grdResult.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[1].Width = 100;
			grdAllRecords.RootTable.Columns[1].Caption = "Start Date";
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].Width = 100;
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[3].Caption = "Shop Name";
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].Width = 100;
			grdAllRecords.RootTable.Columns[4].Caption = "Family Code";
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].Width = 100;
			grdAllRecords.RootTable.Columns[5].Caption = "Shop Address";
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].Width = 100;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].Width = 100;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].Width = 100;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].Width = 100;
			grdAllRecords.RootTable.Columns[9].Caption = "Expiry Date";
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[10].Width = 100;
			grdAllRecords.RootTable.Columns[10].Caption = "Customer Address";
			grdAllRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[12].Width = 100;
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			grdAllRecords.RootTable.Columns[12].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].Width = 100;
			grdAllRecords.RootTable.Columns[13].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[14].ColumnType = ColumnType.CheckBox;
			grdAllRecords.RootTable.Columns[14].Width = 100;
			grdAllRecords.RootTable.Columns[14].Caption = "Upgrade";
			grdAllRecords.RootTable.Columns[14].Visible = true;
			grdAllRecords.RootTable.Columns[14].Width = 60;
			grdAllRecords.RootTable.Columns[0].Width = 100;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[11].Visible = false;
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
			cboCardGroup.ValueMember = "Customer Type ID";
			cboCardGroup.DisplayMember = "Customer Type Name";
			cboCardGroup.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()], "");
			cboReadyToUpgrad.ValueMember = "Customer Type ID";
			cboReadyToUpgrad.DisplayMember = "Customer Type Name";
			cboReadyToUpgrad.DataSource = filterDataFromDataTable2;
			DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			cmbShop.DisplayMember = "Shop";
			cmbShop.ValueMember = "Shop ID";
			cmbShop.DataSource = dataSource;
			DataTable dataTable = new CardStatusAndActionDAL().FillCardStatus();
			DataRow dataRow = dataTable.NewRow();
			dataRow["ID"] = 0;
			dataRow["Description"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cbocards.DisplayMember = "Description";
			cbocards.ValueMember = "ID";
			cbocards.DataSource = dataTable;
			DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()], "");
			cboUpgradeall.ValueMember = "Customer Type ID";
			cboUpgradeall.DisplayMember = "Customer Type Name";
			cboUpgradeall.DataSource = filterDataFromDataTable3;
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
			cmbShop.SelectedValue = 0;
			cboCardGroup.SelectedValue = 0;
			cboReadyToUpgrad.SelectedValue = 0;
			cbocards.SelectedValue = 0;
			cboUpgradeall.SelectedValue = 0;
			cboSelectAll.Checked = false;
			dtpFrom.Enabled = false;
			dtpTO.Enabled = false;
			cmbShop.Enabled = false;
			ChkDateAndShop.Checked = false;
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
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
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

	private void frmCardStatusReprotAndAction_KeyDown(object sender, KeyEventArgs e)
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
			else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmCardStatusReprotAndAction_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ReSetControls();
			btnCancel.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnFirst.Enabled = false;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnNew.Enabled = false;
			btnDelete.Enabled = false;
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
			string text = "";
			string text2 = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboCardGroup.SelectedValue, 0, TextCompare: false))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + "t.member_type_id ='", cboCardGroup.SelectedValue), "'"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + "AND t.member_type_id ='", cboCardGroup.SelectedValue), "'"));
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboReadyToUpgrad.SelectedValue, 0, TextCompare: false))
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("WHERE dbo.tblMemberInfo.member_type_id='", cboReadyToUpgrad.SelectedValue), "'"));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("t.NetPoints>= (select Switch_after_points from tblDefGroupPolicy where member_type_id='", cboReadyToUpgrad.SelectedValue), "')"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + "AND t.NetPoints>= (select Switch_after_points from tblDefGroupPolicy where member_type_id='", cboReadyToUpgrad.SelectedValue), "')"));
				}
			}
			if (ChkDateAndShop.Checked)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = text2 + "t.start_date =convert(varchar(10),'" + dtpFrom.Value.ToString("yyyy/MM/dd") + "',111)";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
				{
					text2 = text2 + "AND t.start_date =convert(varchar(10),'" + dtpFrom.Value.ToString("yyyy/MM/dd") + "',111)";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = text2 + "t.expiry_date=convert(varchar(10),'" + dtpTO.Value.ToString("yyyy/MM/dd") + "',111)";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
				{
					text2 = text2 + "AND t.expiry_date=convert(varchar(10),'" + dtpTO.Value.ToString("yyyy/MM/dd") + "',111)";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) == 0)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + "t.shop_id ='", cmbShop.SelectedValue), "'"));
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text2), "", TextCompare: false) != 0)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2 + "AND t.shop_id ='", cmbShop.SelectedValue), "'"));
				}
			}
			if (text2.Trim().Length > 0)
			{
				text2 = " where " + text2;
				GetRecordsUpdateTo(text2, text);
				ApplyGridSettings();
				if (grdAllRecords.RowCount == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecord"));
				}
			}
			else
			{
				GetRecordsUpdateTo();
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
	}

	private void btnNeartoExpire_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
			{
				text = text + "t.start_date =convert(varchar(10),'" + dtpNfrom.Value.ToString("yyyy/MM/dd") + "',111)";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
			{
				text = text + "AND t.start_date =convert(varchar(10),'" + dtpNfrom.Value.ToString("yyyy/MM/dd") + "',111)";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) == 0)
			{
				text = text + "t.expiry_date =convert(varchar(10),'" + dtpNTo.Value.ToString("yyyy/MM/dd") + "',111)";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", TextCompare: false) != 0)
			{
				text = text + "AND t.expiry_date =convert(varchar(10),'" + dtpNTo.Value.ToString("yyyy/MM/dd") + "',111)";
			}
			if (text.Trim().Length > 0)
			{
				text = " where " + text;
			}
			GetRecordsUpdateTo(text);
			ApplyGridSettings();
			if (grdAllRecords.RowCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecord"));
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

	private void btnProcess_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DALReports dALReports = new DALReports();
				string text = string.Empty;
				if (grdAllRecords.RecordCount > 0)
				{
					if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboUpgradeall.SelectedValue, 0, TextCompare: false))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Select Card Type");
						cboUpgradeall.Focus();
						return;
					}
					int num = Conversions.ToInteger(cboUpgradeall.SelectedValue);
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)grdAllRecords.DataSource;
					dataTable.AcceptChanges();
					int num2 = 0;
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are You Sure You Want To Approve?", MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						ModUtlGlobalFunctions.ShowProgressBar("updating selected records", this);
						foreach (DataRow row in dataTable.Rows)
						{
							if (dataTable == null)
							{
								return;
							}
							if (Conversions.ToBoolean(dataTable.Rows[num2][14]))
							{
								int num3 = Conversions.ToInteger(dataTable.Rows[num2][6].ToString());
								int num4 = Conversions.ToInteger(dataTable.Rows[num2][7].ToString());
								int num5 = Conversions.ToInteger(dataTable.Rows[num2][2].ToString());
								if (new CardStatusAndActionDAL().ValidateCard(num3, num5))
								{
									string strSql = "UPDATE tblMemberInfo SET member_type_id='" + Conversions.ToString(num4) + "' WHERE member_id='" + Conversions.ToString(num3) + "' AND shop_id='" + Conversions.ToString(num5) + "'";
									dALReports.ExecuteQuery(strSql);
									ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("MsgAfterUpdate"));
								}
								else
								{
									text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, dataTable.Rows[num2][0]), ","));
								}
							}
							num2++;
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.ToString(), string.Empty, TextCompare: false) != 0)
					{
						text = Strings.Left(text, text.Length - 1);
						text = "Following customers card up gradation requires approval from Admin:" + text;
						funWriteToFile(text, "unapprovedcustomer.txt");
					}
				}
				grdAllRecords.Refresh();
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
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void cboSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboSelectAll.Checked)
			{
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					gridEXRow.BeginEdit();
					gridEXRow.Cells[14].Value = true;
					gridEXRow.EndEdit();
				}
			}
			else
			{
				GridEXRow[] rows2 = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow2 in rows2)
				{
					gridEXRow2.BeginEdit();
					gridEXRow2.Cells[14].Value = false;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ChkDateAndShop_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (ChkDateAndShop.Checked)
			{
				dtpFrom.Enabled = true;
				dtpTO.Enabled = true;
				cmbShop.Enabled = true;
			}
			else
			{
				dtpFrom.Enabled = false;
				dtpTO.Enabled = false;
				cmbShop.Enabled = false;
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

	public void GetRecordsUpdateTo(string Condition = "", string where = "")
	{
		try
		{
			DataTable all = new CardStatusAndActionDAL().GetAll(Condition, where);
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool funWriteToFile(string strData, string strFileName)
	{
		try
		{
			string path = Application.StartupPath + "\\" + strFileName;
			try
			{
				StreamWriter streamWriter;
				if (!File.Exists(path))
				{
					streamWriter = File.CreateText(path);
					streamWriter.WriteLine("-------------------------------------");
				}
				else
				{
					File.Delete(path);
					streamWriter = File.CreateText(path);
					streamWriter = File.AppendText(path);
				}
				streamWriter.WriteLine(strData);
				streamWriter.Close();
				Process.Start(strFileName);
			}
			catch (IOException ex)
			{
				ProjectData.SetProjectError(ex);
				IOException ex2 = ex;
				Interaction.MsgBox("Error writing to log file.");
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			FileInfo fileInfo = null;
		}
		bool result = default(bool);
		return result;
	}

	private void btnApproved_Click(object sender, EventArgs e)
	{
		try
		{
			DALReports dALReports = new DALReports();
			if (grdAllRecords.RecordCount <= 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			int num = 1;
			int num2 = 0;
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are You Sure You Want To Approve?", MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("updating selected records", this);
			foreach (DataRow row in dataTable.Rows)
			{
				if (dataTable != null)
				{
					if (Conversions.ToBoolean(dataTable.Rows[num2][14]))
					{
						int num3 = Conversions.ToInteger(dataTable.Rows[num2][6].ToString());
						int num4 = Conversions.ToInteger(dataTable.Rows[num2][2].ToString());
						string strSql = "UPDATE tblMemberInfo SET Card_UP_Approval=" + Conversions.ToString(num) + " WHERE member_id=" + Conversions.ToString(num3) + " AND shop_id='" + Conversions.ToString(num4) + "'";
						dALReports.ExecuteQuery(strSql);
					}
					num2 = checked(num2 + 1);
					continue;
				}
				return;
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("MsgAfterUpdate"));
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

	private void btnEmail_Click(object sender, EventArgs e)
	{
		try
		{
			DALReports dALReports = new DALReports();
			Cursor = Cursors.WaitCursor;
			if (grdAllRecords.RecordCount <= 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified);
			dataTable.AcceptChanges();
			int num = 0;
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are You Sure You Want To Approve?", MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			string text = default(string);
			foreach (DataRow row in dataTable.Rows)
			{
				if (dataTable != null)
				{
					if (Conversions.ToBoolean(dataTable.Rows[num][14]))
					{
						text = text + dataTable.Rows[num][0].ToString() + " of shop:" + dataTable.Rows[num][3].ToString() + "\n";
					}
					num = checked(num + 1);
					continue;
				}
				return;
			}
			string text2 = string.Empty;
			string strSubject = "Request for Customer Card Up gradation";
			string strBody = "User Login Name:" + ModUtlVariables.gObjUserInfo.UserName + " is requesting for Customer Card Up gradation for following customers \n" + text;
			DataTable email = new CardActivationDAL().GetEmail();
			if ((email.Rows.Count == 1 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(email.Rows[0]["Email"].ToString(), "", TextCompare: false) == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoEmailAddress"));
				return;
			}
			foreach (DataRow row2 in email.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["Email"].ToString(), "", TextCompare: false) != 0)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2, row2["Email"]), "; "));
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.MailSender, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageMailSender"));
				return;
			}
			global::Utility.Utility.SendMail(text2, "", "", strSubject, strBody, "", IS_HTMLFormat: false);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCardActivationSuccessfull"));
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
}
