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
public class frmDefMembershipCard : Form, IGeneral
{
	private enum EnumGridMembershipCardsPrinting
	{
		SrNo,
		MembershipCode,
		MembershipName,
		City,
		Area,
		SecurityCode,
		StartDate,
		EndDate,
		Type,
		TypeName,
		AllowCredit,
		CreditLimit
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabMemberBulkGen")]
	private TabControl _TabMemberBulkGen;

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

	[AccessedThroughProperty("grpMultipleMemberSearch")]
	private GroupBox _grpMultipleMemberSearch;

	[AccessedThroughProperty("btnGenerateMemberCards")]
	private Button _btnGenerateMemberCards;

	[AccessedThroughProperty("grpAvaliableRange")]
	private GroupBox _grpAvaliableRange;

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

	[AccessedThroughProperty("cboMembershipType")]
	private ComboBox _cboMembershipType;

	[AccessedThroughProperty("lblMemberType")]
	private Label _lblMemberType;

	[AccessedThroughProperty("lblNoOfMemberCards")]
	private Label _lblNoOfMemberCards;

	[AccessedThroughProperty("txtMemershipCards")]
	private TextBox _txtMemershipCards;

	[AccessedThroughProperty("cboShop")]
	private ComboBox _cboShop;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	[AccessedThroughProperty("lblEndDate")]
	private Label _lblEndDate;

	[AccessedThroughProperty("dtpEndDate")]
	private DateTimePicker _dtpEndDate;

	[AccessedThroughProperty("lblStartDate")]
	private Label _lblStartDate;

	[AccessedThroughProperty("lblTo")]
	private Label _lblTo;

	[AccessedThroughProperty("txtTo")]
	private TextBox _txtTo;

	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[AccessedThroughProperty("txtFrom")]
	private TextBox _txtFrom;

	[AccessedThroughProperty("grpCreditInfo")]
	private GroupBox _grpCreditInfo;

	[AccessedThroughProperty("lblCreditLimit")]
	private Label _lblCreditLimit;

	[AccessedThroughProperty("txtCreditLimit")]
	private TextBox _txtCreditLimit;

	[AccessedThroughProperty("chkAllowCredit")]
	private CheckBox _chkAllowCredit;

	private List<Customer> mobjModelList;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private int intPKID;

	private int intCityId;

	private int intAreaId;

	private int intMinVal;

	private int intMaxval;

	private string CustomerStatus;

	internal virtual TabControl TabMemberBulkGen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabMemberBulkGen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabMemberBulkGen = value;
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

	internal virtual GroupBox grpMultipleMemberSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMultipleMemberSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMultipleMemberSearch = value;
		}
	}

	internal virtual Button btnGenerateMemberCards
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateMemberCards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateMemberCards_Click;
			if (_btnGenerateMemberCards != null)
			{
				_btnGenerateMemberCards.Click -= value2;
			}
			_btnGenerateMemberCards = value;
			if (_btnGenerateMemberCards != null)
			{
				_btnGenerateMemberCards.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpAvaliableRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAvaliableRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAvaliableRange = value;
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

	internal virtual ComboBox cboMembershipType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboMembershipType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboMembershipType = value;
		}
	}

	internal virtual Label lblMemberType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMemberType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMemberType = value;
		}
	}

	internal virtual Label lblNoOfMemberCards
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNoOfMemberCards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNoOfMemberCards = value;
		}
	}

	internal virtual TextBox txtMemershipCards
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMemershipCards;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMemershipCards_Validated;
			if (_txtMemershipCards != null)
			{
				_txtMemershipCards.Validated -= value2;
			}
			_txtMemershipCards = value;
			if (_txtMemershipCards != null)
			{
				_txtMemershipCards.Validated += value2;
			}
		}
	}

	internal virtual ComboBox cboShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboShop_SelectedIndexChanged;
			if (_cboShop != null)
			{
				_cboShop.SelectedIndexChanged -= value2;
			}
			_cboShop = value;
			if (_cboShop != null)
			{
				_cboShop.SelectedIndexChanged += value2;
			}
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

	internal virtual Label lblEndDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEndDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEndDate = value;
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

	internal virtual Label lblStartDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStartDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStartDate = value;
		}
	}

	internal virtual Label lblTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTo = value;
		}
	}

	internal virtual TextBox txtTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTo = value;
		}
	}

	internal virtual Label lblFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFrom = value;
		}
	}

	internal virtual TextBox txtFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFrom = value;
		}
	}

	internal virtual GroupBox grpCreditInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCreditInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCreditInfo = value;
		}
	}

	internal virtual Label lblCreditLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCreditLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCreditLimit = value;
		}
	}

	internal virtual TextBox txtCreditLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCreditLimit = value;
		}
	}

	internal virtual CheckBox chkAllowCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllowCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllowCredit_CheckedChanged;
			if (_chkAllowCredit != null)
			{
				_chkAllowCredit.CheckedChanged -= value2;
			}
			_chkAllowCredit = value;
			if (_chkAllowCredit != null)
			{
				_chkAllowCredit.CheckedChanged += value2;
			}
		}
	}

	public frmDefMembershipCard()
	{
		base.FormClosing += frmDefMembershipCard_FormClosing;
		base.Resize += frmEmployeeType_Resize;
		base.Load += frmCustomerReceipt_Load;
		base.Activated += frmCustomerReceipt_Activated;
		base.KeyDown += frmCustomerReceipt_KeyDown;
		__ENCAddToList(this);
		intMinVal = 1;
		intMaxval = 1;
		CustomerStatus = "Applied";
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
		this.TabMemberBulkGen = new System.Windows.Forms.TabControl();
		this.TabPgMemberBulkGen = new System.Windows.Forms.TabPage();
		this.grdResult = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpMultipleMemberSearch = new System.Windows.Forms.GroupBox();
		this.grpCreditInfo = new System.Windows.Forms.GroupBox();
		this.lblCreditLimit = new System.Windows.Forms.Label();
		this.txtCreditLimit = new System.Windows.Forms.TextBox();
		this.chkAllowCredit = new System.Windows.Forms.CheckBox();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.lblEndDate = new System.Windows.Forms.Label();
		this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.cboMembershipType = new System.Windows.Forms.ComboBox();
		this.lblMemberType = new System.Windows.Forms.Label();
		this.lblNoOfMemberCards = new System.Windows.Forms.Label();
		this.txtMemershipCards = new System.Windows.Forms.TextBox();
		this.cboShop = new System.Windows.Forms.ComboBox();
		this.lblShop = new System.Windows.Forms.Label();
		this.btnGenerateMemberCards = new System.Windows.Forms.Button();
		this.grpAvaliableRange = new System.Windows.Forms.GroupBox();
		this.lblTo = new System.Windows.Forms.Label();
		this.txtTo = new System.Windows.Forms.TextBox();
		this.lblFrom = new System.Windows.Forms.Label();
		this.txtFrom = new System.Windows.Forms.TextBox();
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
		this.TabMemberBulkGen.SuspendLayout();
		this.TabPgMemberBulkGen.SuspendLayout();
		this.grdResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpMultipleMemberSearch.SuspendLayout();
		this.grpCreditInfo.SuspendLayout();
		this.grpAvaliableRange.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabMemberBulkGen.Controls.Add(this.TabPgMemberBulkGen);
		System.Windows.Forms.TabControl tabMemberBulkGen = this.TabMemberBulkGen;
		System.Drawing.Point location = new System.Drawing.Point(1, 1);
		tabMemberBulkGen.Location = location;
		System.Windows.Forms.TabControl tabMemberBulkGen2 = this.TabMemberBulkGen;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabMemberBulkGen2.Margin = margin;
		this.TabMemberBulkGen.Name = "TabMemberBulkGen";
		System.Windows.Forms.TabControl tabMemberBulkGen3 = this.TabMemberBulkGen;
		location = new System.Drawing.Point(0, 0);
		tabMemberBulkGen3.Padding = location;
		this.TabMemberBulkGen.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabMemberBulkGen4 = this.TabMemberBulkGen;
		System.Drawing.Size size = new System.Drawing.Size(1021, 555);
		tabMemberBulkGen4.Size = size;
		this.TabMemberBulkGen.TabIndex = 0;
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
		size = new System.Drawing.Size(1013, 529);
		tabPgMemberBulkGen3.Size = size;
		this.TabPgMemberBulkGen.TabIndex = 0;
		this.TabPgMemberBulkGen.Text = "Member Bulk Card Generation";
		this.TabPgMemberBulkGen.UseVisualStyleBackColor = true;
		this.grdResult.Controls.Add(this.grdAllRecords);
		this.grdResult.Controls.Add(this.UiCtrlGridBar1);
		this.grdResult.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grdResult;
		location = new System.Drawing.Point(6, 145);
		groupBox.Location = location;
		this.grdResult.Name = "grdResult";
		System.Windows.Forms.GroupBox groupBox2 = this.grdResult;
		size = new System.Drawing.Size(1003, 381);
		groupBox2.Size = size;
		this.grdResult.TabIndex = 1;
		this.grdResult.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 51);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 328);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 20);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.grpMultipleMemberSearch);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 4);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1004, 141);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpMultipleMemberSearch.Controls.Add(this.grpCreditInfo);
		this.grpMultipleMemberSearch.Controls.Add(this.dtpStartDate);
		this.grpMultipleMemberSearch.Controls.Add(this.lblEndDate);
		this.grpMultipleMemberSearch.Controls.Add(this.dtpEndDate);
		this.grpMultipleMemberSearch.Controls.Add(this.lblStartDate);
		this.grpMultipleMemberSearch.Controls.Add(this.cboMembershipType);
		this.grpMultipleMemberSearch.Controls.Add(this.lblMemberType);
		this.grpMultipleMemberSearch.Controls.Add(this.lblNoOfMemberCards);
		this.grpMultipleMemberSearch.Controls.Add(this.txtMemershipCards);
		this.grpMultipleMemberSearch.Controls.Add(this.cboShop);
		this.grpMultipleMemberSearch.Controls.Add(this.lblShop);
		this.grpMultipleMemberSearch.Controls.Add(this.btnGenerateMemberCards);
		this.grpMultipleMemberSearch.Controls.Add(this.grpAvaliableRange);
		System.Windows.Forms.GroupBox groupBox5 = this.grpMultipleMemberSearch;
		location = new System.Drawing.Point(6, 13);
		groupBox5.Location = location;
		this.grpMultipleMemberSearch.Name = "grpMultipleMemberSearch";
		System.Windows.Forms.GroupBox groupBox6 = this.grpMultipleMemberSearch;
		size = new System.Drawing.Size(991, 123);
		groupBox6.Size = size;
		this.grpMultipleMemberSearch.TabIndex = 0;
		this.grpMultipleMemberSearch.TabStop = false;
		this.grpCreditInfo.Controls.Add(this.lblCreditLimit);
		this.grpCreditInfo.Controls.Add(this.txtCreditLimit);
		this.grpCreditInfo.Controls.Add(this.chkAllowCredit);
		this.grpCreditInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.grpCreditInfo;
		location = new System.Drawing.Point(582, 14);
		groupBox7.Location = location;
		this.grpCreditInfo.Name = "grpCreditInfo";
		System.Windows.Forms.GroupBox groupBox8 = this.grpCreditInfo;
		size = new System.Drawing.Size(154, 61);
		groupBox8.Size = size;
		this.grpCreditInfo.TabIndex = 12;
		this.grpCreditInfo.TabStop = false;
		this.grpCreditInfo.Text = "Credit Info";
		System.Windows.Forms.Label label = this.lblCreditLimit;
		location = new System.Drawing.Point(5, 37);
		label.Location = location;
		this.lblCreditLimit.Name = "lblCreditLimit";
		System.Windows.Forms.Label label2 = this.lblCreditLimit;
		size = new System.Drawing.Size(59, 15);
		label2.Size = size;
		this.lblCreditLimit.TabIndex = 1;
		this.lblCreditLimit.Text = "Credit Limit";
		System.Windows.Forms.TextBox textBox = this.txtCreditLimit;
		location = new System.Drawing.Point(71, 34);
		textBox.Location = location;
		this.txtCreditLimit.MaxLength = 15;
		this.txtCreditLimit.Name = "txtCreditLimit";
		System.Windows.Forms.TextBox textBox2 = this.txtCreditLimit;
		size = new System.Drawing.Size(79, 20);
		textBox2.Size = size;
		this.txtCreditLimit.TabIndex = 2;
		this.txtCreditLimit.Tag = "";
		this.chkAllowCredit.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkAllowCredit;
		location = new System.Drawing.Point(4, 15);
		checkBox.Location = location;
		this.chkAllowCredit.Name = "chkAllowCredit";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAllowCredit;
		size = new System.Drawing.Size(82, 17);
		checkBox2.Size = size;
		this.chkAllowCredit.TabIndex = 0;
		this.chkAllowCredit.Text = "Allow Credit";
		this.chkAllowCredit.UseVisualStyleBackColor = true;
		this.dtpStartDate.CustomFormat = "dd/MM/yyyy";
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpStartDate;
		location = new System.Drawing.Point(440, 22);
		dateTimePicker.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpStartDate;
		size = new System.Drawing.Size(134, 20);
		dateTimePicker2.Size = size;
		this.dtpStartDate.TabIndex = 8;
		System.Windows.Forms.Label label3 = this.lblEndDate;
		location = new System.Drawing.Point(313, 48);
		label3.Location = location;
		this.lblEndDate.Name = "lblEndDate";
		System.Windows.Forms.Label label4 = this.lblEndDate;
		size = new System.Drawing.Size(121, 17);
		label4.Size = size;
		this.lblEndDate.TabIndex = 9;
		this.lblEndDate.Text = "Membership Expiry Date";
		this.dtpEndDate.CustomFormat = "dd/MM/yyyy";
		this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpEndDate;
		location = new System.Drawing.Point(440, 47);
		dateTimePicker3.Location = location;
		this.dtpEndDate.Name = "dtpEndDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpEndDate;
		size = new System.Drawing.Size(134, 20);
		dateTimePicker4.Size = size;
		this.dtpEndDate.TabIndex = 10;
		System.Windows.Forms.Label label5 = this.lblStartDate;
		location = new System.Drawing.Point(313, 23);
		label5.Location = location;
		this.lblStartDate.Name = "lblStartDate";
		System.Windows.Forms.Label label6 = this.lblStartDate;
		size = new System.Drawing.Size(121, 17);
		label6.Size = size;
		this.lblStartDate.TabIndex = 7;
		this.lblStartDate.Text = "Membership Start Date";
		this.cboMembershipType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboMembershipType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboMembershipType;
		location = new System.Drawing.Point(138, 73);
		comboBox.Location = location;
		this.cboMembershipType.Name = "cboMembershipType";
		System.Windows.Forms.ComboBox comboBox2 = this.cboMembershipType;
		size = new System.Drawing.Size(138, 21);
		comboBox2.Size = size;
		this.cboMembershipType.TabIndex = 5;
		this.cboMembershipType.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.lblMemberType;
		location = new System.Drawing.Point(6, 76);
		label7.Location = location;
		this.lblMemberType.Name = "lblMemberType";
		System.Windows.Forms.Label label8 = this.lblMemberType;
		size = new System.Drawing.Size(92, 15);
		label8.Size = size;
		this.lblMemberType.TabIndex = 4;
		this.lblMemberType.Text = "Membership Type";
		System.Windows.Forms.Label label9 = this.lblNoOfMemberCards;
		location = new System.Drawing.Point(6, 50);
		label9.Location = location;
		this.lblNoOfMemberCards.Name = "lblNoOfMemberCards";
		System.Windows.Forms.Label label10 = this.lblNoOfMemberCards;
		size = new System.Drawing.Size(126, 15);
		label10.Size = size;
		this.lblNoOfMemberCards.TabIndex = 2;
		this.lblNoOfMemberCards.Text = "No. of Membership Cards";
		System.Windows.Forms.TextBox textBox3 = this.txtMemershipCards;
		location = new System.Drawing.Point(138, 47);
		textBox3.Location = location;
		this.txtMemershipCards.MaxLength = 25;
		this.txtMemershipCards.Name = "txtMemershipCards";
		System.Windows.Forms.TextBox textBox4 = this.txtMemershipCards;
		size = new System.Drawing.Size(138, 20);
		textBox4.Size = size;
		this.txtMemershipCards.TabIndex = 3;
		this.txtMemershipCards.Tag = "";
		this.cboShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboShop;
		location = new System.Drawing.Point(138, 20);
		comboBox3.Location = location;
		this.cboShop.Name = "cboShop";
		System.Windows.Forms.ComboBox comboBox4 = this.cboShop;
		size = new System.Drawing.Size(138, 21);
		comboBox4.Size = size;
		this.cboShop.TabIndex = 1;
		this.cboShop.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblShop;
		location = new System.Drawing.Point(6, 23);
		label11.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label12 = this.lblShop;
		size = new System.Drawing.Size(92, 15);
		label12.Size = size;
		this.lblShop.TabIndex = 0;
		this.lblShop.Text = "Shop Name";
		System.Windows.Forms.Button button = this.btnGenerateMemberCards;
		location = new System.Drawing.Point(440, 81);
		button.Location = location;
		this.btnGenerateMemberCards.Name = "btnGenerateMemberCards";
		System.Windows.Forms.Button button2 = this.btnGenerateMemberCards;
		size = new System.Drawing.Size(134, 28);
		button2.Size = size;
		this.btnGenerateMemberCards.TabIndex = 11;
		this.btnGenerateMemberCards.Tag = "HideText";
		this.btnGenerateMemberCards.Text = "Generate Membership >>";
		this.btnGenerateMemberCards.UseVisualStyleBackColor = true;
		this.grpAvaliableRange.Controls.Add(this.lblTo);
		this.grpAvaliableRange.Controls.Add(this.txtTo);
		this.grpAvaliableRange.Controls.Add(this.lblFrom);
		this.grpAvaliableRange.Controls.Add(this.txtFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.grpAvaliableRange;
		location = new System.Drawing.Point(759, 10);
		groupBox9.Location = location;
		this.grpAvaliableRange.Name = "grpAvaliableRange";
		System.Windows.Forms.GroupBox groupBox10 = this.grpAvaliableRange;
		size = new System.Drawing.Size(221, 89);
		groupBox10.Size = size;
		this.grpAvaliableRange.TabIndex = 6;
		this.grpAvaliableRange.TabStop = false;
		this.grpAvaliableRange.Text = "Membership Avaliable Range";
		this.grpAvaliableRange.Visible = false;
		System.Windows.Forms.Label label13 = this.lblTo;
		location = new System.Drawing.Point(11, 54);
		label13.Location = location;
		this.lblTo.Name = "lblTo";
		System.Windows.Forms.Label label14 = this.lblTo;
		size = new System.Drawing.Size(55, 15);
		label14.Size = size;
		this.lblTo.TabIndex = 2;
		this.lblTo.Text = "To";
		this.txtTo.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtTo;
		location = new System.Drawing.Point(72, 51);
		textBox5.Location = location;
		this.txtTo.MaxLength = 25;
		this.txtTo.Name = "txtTo";
		System.Windows.Forms.TextBox textBox6 = this.txtTo;
		size = new System.Drawing.Size(130, 20);
		textBox6.Size = size;
		this.txtTo.TabIndex = 3;
		this.txtTo.Tag = "";
		System.Windows.Forms.Label label15 = this.lblFrom;
		location = new System.Drawing.Point(11, 27);
		label15.Location = location;
		this.lblFrom.Name = "lblFrom";
		System.Windows.Forms.Label label16 = this.lblFrom;
		size = new System.Drawing.Size(55, 15);
		label16.Size = size;
		this.lblFrom.TabIndex = 0;
		this.lblFrom.Text = "From";
		this.txtFrom.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtFrom;
		location = new System.Drawing.Point(72, 24);
		textBox7.Location = location;
		this.txtFrom.MaxLength = 25;
		this.txtFrom.Name = "txtFrom";
		System.Windows.Forms.TextBox textBox8 = this.txtFrom;
		size = new System.Drawing.Size(130, 20);
		textBox8.Size = size;
		this.txtFrom.TabIndex = 1;
		this.txtFrom.Tag = "";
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
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1022, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 9;
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 3;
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
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.TabStop = false;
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
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 7;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 6;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabMemberBulkGen);
		this.KeyPreview = true;
		this.Name = "frmDefMembershipCard";
		this.Text = "Membership Bulk Cards Generation";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabMemberBulkGen.ResumeLayout(false);
		this.TabPgMemberBulkGen.ResumeLayout(false);
		this.grdResult.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.grpMultipleMemberSearch.ResumeLayout(false);
		this.grpMultipleMemberSearch.PerformLayout();
		this.grpCreditInfo.ResumeLayout(false);
		this.grpCreditInfo.PerformLayout();
		this.grpAvaliableRange.ResumeLayout(false);
		this.grpAvaliableRange.PerformLayout();
		this.Panel1.ResumeLayout(false);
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[0].Width = 60;
			grdAllRecords.RootTable.Columns[1].Width = 120;
			grdAllRecords.RootTable.Columns[2].Width = 180;
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[4].Width = 120;
			grdAllRecords.RootTable.Columns[5].Width = 120;
			grdAllRecords.RootTable.Columns[6].Width = 120;
			grdAllRecords.RootTable.Columns[7].Width = 120;
			grdAllRecords.RootTable.Columns[9].Width = 160;
			grdAllRecords.RootTable.Columns[10].Width = 80;
			grdAllRecords.RootTable.Columns[11].Width = 100;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["btnCancel"] == null)
			{
				btnCancel.Enabled = false;
			}
			else
			{
				btnCancel.Enabled = true;
			}
			btnNew.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "isnull(IsReplecatedshop,0)=0 and [Closing Date] is null ");
			cboShop.ValueMember = "Shop ID";
			cboShop.DisplayMember = "Shop Name";
			cboShop.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString()], "");
			cboMembershipType.ValueMember = "Customer Type ID";
			cboMembershipType.DisplayMember = "Customer Type Name";
			cboMembershipType.DataSource = filterDataFromDataTable2;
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
			mobjModelList = new List<Customer>();
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)grdAllRecords.DataSource;
			bool flag = false;
			if (dataTable == null || dataTable.Rows.Count <= 0)
			{
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				Customer customer = new Customer();
				customer.Shop.ShopID = Conversions.ToInteger(cboShop.SelectedValue.ToString());
				if (new CustomerTypeDAL().IsAutoActivateType(row[9].ToString()))
				{
					CustomerStatus = "Activate";
				}
				else
				{
					CustomerStatus = "Applied";
				}
				customer.MemberNo = Conversions.ToInteger(NewLateBinding.LateGet(row[1], null, "substring", new object[2] { 4, 6 }, null, null, null));
				customer.MemberTypeID = Conversions.ToInteger(cboMembershipType.SelectedValue.ToString());
				customer.StartDate = Conversions.ToDate(row[6]);
				customer.ExpiryDate = Conversions.ToDate(row[7]);
				customer.MemberName = Conversions.ToString(row[2]);
				customer.CityArea.CityID = intCityId;
				customer.CityArea.CityAreaID = intAreaId;
				customer.country = "Pakistan";
				customer.MailingStatus = 1;
				customer.status = CustomerStatus;
				customer.GroupID = 1;
				customer.CardDuplicateNO = 1;
				customer.EndDate = DateTime.MinValue;
				customer.MemberSecurityCode = Conversions.ToString(row[5]);
				customer.OpeningBalance = 0.0;
				DateTime openingDate = new DateTime(CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0).Year, CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0).Month, CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0).Day, 23, 59, 0);
				customer.OpeningDate = openingDate;
				customer.AllowCredit = chkAllowCredit.Checked;
				customer.CreditLimit = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCreditLimit.Text, string.Empty, TextCompare: false) == 0, 0, Conversion.Val(txtCreditLimit.Text)));
				customer.ActivityLog.ShopID = Conversions.ToInteger(cboShop.SelectedValue);
				customer.ActivityLog.ScreenTitle = Text;
				customer.ActivityLog.LogGroup = "Customer Club";
				customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				customer.ActivityLog.Source = "Mem. Bulk Card Gen.";
				mobjModelList.Add(customer);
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
			mobjModel = new Customer();
			Customer customer = mobjModel;
			customer.Shop.ShopID = Conversions.ToInteger(cboShop.SelectedValue.ToString());
			customer = null;
			DataTable allBulkInfo = new CustomerDAL().GetAllBulkInfo(mobjModel);
			grdAllRecords.DataSource = null;
			if (allBulkInfo.Rows.Count > 0)
			{
				long num = Conversions.ToLong(allBulkInfo.Rows[0]["Last Membership No"].ToString());
				intCityId = Conversions.ToInteger(allBulkInfo.Rows[0]["City ID"].ToString());
			}
			else
			{
				txtFrom.Text = string.Empty;
				txtTo.Text = string.Empty;
				intCityId = 0;
			}
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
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
		bool flag = false;
		try
		{
			bool result = default(bool);
			return result;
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToUpper(), "TRUE", TextCompare: false) == 0))
			{
				SET_DefaultCustomerType();
			}
			else
			{
				cboMembershipType.SelectedIndex = 0;
			}
			dtpStartDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString()], "");
			dtpEndDate.Value = Conversions.ToDate(filterDataFromDataTable.Table.Rows[0]["Member Ship Card Expiry"].ToString());
			txtFrom.Text = string.Empty;
			txtTo.Text = string.Empty;
			txtMemershipCards.Text = "1";
			grdAllRecords.DataSource = null;
			cboShop.Focus();
			txtCreditLimit.Enabled = false;
			txtCreditLimit.Text = string.Empty;
			chkAllowCredit.Checked = false;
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
			DialogResult dialogResult = DialogResult.Yes;
			if (grdAllRecords.RecordCount < 1)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataToSaveGenerateCards"));
			}
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				FillModel();
				if (new CustomerDAL().AddBulkCardInfo(mobjModelList))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(txtMemershipCards.Text + " " + ModUtlGlobalFunctions.GetMessageString("gstrMsgBulkMemberCardGenerated"));
					ReSetControls();
					GetAllRecords();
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

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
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

	private void SetNavigation()
	{
		try
		{
			if (grdAllRecords.RecordCount > 1)
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GenerateBulkInfo()
	{
		string text = "";
		checked
		{
			try
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Shop ID] = ", cboShop.SelectedValue)));
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					text = filterDataFromDataTable[0][23].ToString();
				}
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add(new DataColumn("SrNo", typeof(int)));
				dataTable.Columns.Add(new DataColumn("MembershipCode", typeof(string)));
				dataTable.Columns.Add(new DataColumn("MembershipName", typeof(string)));
				dataTable.Columns.Add(new DataColumn("City", typeof(int)));
				dataTable.Columns.Add(new DataColumn("Area", typeof(int)));
				dataTable.Columns.Add(new DataColumn("SecurityCode", typeof(string)));
				dataTable.Columns.Add(new DataColumn("StartDate", typeof(DateTime)));
				dataTable.Columns.Add(new DataColumn("EndDate", typeof(DateTime)));
				dataTable.Columns.Add(new DataColumn("MembershipTypeID", typeof(int)));
				dataTable.Columns.Add(new DataColumn("MembershipType", typeof(string)));
				dataTable.Columns.Add(new DataColumn("AllowCredit", typeof(bool)));
				dataTable.Columns.Add(new DataColumn("CreditLimit", typeof(double)));
				int nextNo;
				try
				{
					CustomerDAL customerDAL = new CustomerDAL();
					nextNo = customerDAL.GetNextNo(Conversions.ToInteger(cboShop.SelectedValue));
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				int num = (int)Math.Round(Conversion.Val(txtMemershipCards.Text) - 1.0);
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dataTable.NewRow();
					dataRow["SrNo"] = num2 + 1;
					string text2 = Conversions.ToString(nextNo + num2);
					text2 = text2.PadLeft(6, '0') + "-01";
					dataRow["MembershipCode"] = text + "-" + text2;
					dataRow["MembershipName"] = text + "-" + text2;
					dataRow["City"] = intCityId;
					dataRow["Area"] = intAreaId;
					dataRow["SecurityCode"] = funNewMemberSecurityCode();
					dataRow["StartDate"] = dtpStartDate.Value;
					dataRow["EndDate"] = dtpEndDate.Value;
					dataRow["MembershipTypeID"] = cboMembershipType.SelectedValue.ToString();
					dataRow["MembershipType"] = cboMembershipType.Text.ToString();
					dataRow["AllowCredit"] = chkAllowCredit.Checked;
					dataRow["CreditLimit"] = Conversion.Val(txtCreditLimit.Text);
					dataTable.Rows.Add(dataRow);
					num2++;
				}
				if (dataTable.Rows.Count > 0)
				{
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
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

	public string funNewMemberSecurityCode()
	{
		string text = "";
		VBMath.Randomize();
		int num = 1;
		checked
		{
			object right = default(object);
			int num4;
			int num5;
			do
			{
				int num2 = (int)Math.Round(Conversion.Int(2f * VBMath.Rnd() + 1f));
				int num3 = num2;
				if (num3 == Conversions.ToInteger("1"))
				{
					right = Strings.Chr((int)Math.Round(Conversion.Int(10f * VBMath.Rnd()) + 48f));
				}
				else if (num3 == Conversions.ToInteger("2"))
				{
					right = Strings.Chr((int)Math.Round(Conversion.Int(26f * VBMath.Rnd()) + 65f));
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, right));
				num++;
				num4 = num;
				num5 = 2;
			}
			while (num4 <= num5);
			return text;
		}
	}

	private void frmDefMembershipCard_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmEmployeeType_Resize(object sender, EventArgs e)
	{
	}

	private void frmCustomerReceipt_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			cboShop.SelectedIndex = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			ReSetControls();
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToUpper(), "TRUE", TextCompare: false) == 0))
			{
				cboMembershipType.Enabled = false;
			}
			else
			{
				cboMembershipType.Enabled = true;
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

	private void frmCustomerReceipt_Activated(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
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
				cboShop.SelectedIndex = 0;
				ReSetControls();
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
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
	}

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
	}

	private void frmCustomerReceipt_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Membership Bulk Cards Generation");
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

	private void txtMemershipCards_Validated(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMemershipCards.Text, string.Empty, TextCompare: false) != 0)
			{
				if (!Versioned.IsNumeric(txtMemershipCards.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
					txtMemershipCards.Focus();
				}
			}
			else
			{
				txtMemershipCards.Text = Conversions.ToString(0);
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

	private void cboShop_SelectedIndexChanged(object sender, EventArgs e)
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

	private void btnGenerateMemberCards_Click(object sender, EventArgs e)
	{
		try
		{
			if (cboMembershipType.SelectedIndex < 1)
			{
				cboMembershipType.Focus();
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgMemeberShipTypeValidation"));
			}
			if (DateTime.Compare(dtpStartDate.Value, dtpEndDate.Value) > 0)
			{
				dtpEndDate.Focus();
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgStratEndDateValidation"));
			}
			if (cboShop.SelectedIndex > 0)
			{
				GenerateBulkInfo();
				return;
			}
			cboShop.Focus();
			throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllowCredit_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllowCredit.Checked)
			{
				txtCreditLimit.Enabled = true;
			}
			else
			{
				txtCreditLimit.Enabled = false;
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

	private void SET_DefaultCustomerType()
	{
		try
		{
			CustomerDAL customerDAL = new CustomerDAL();
			int defaultTypeID = customerDAL.GetDefaultTypeID();
			cboMembershipType.SelectedValue = defaultTypeID;
			cboMembershipType.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
