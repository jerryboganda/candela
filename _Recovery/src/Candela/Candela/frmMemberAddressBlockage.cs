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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMemberAddressBlockage : Form, IGeneral
{
	private enum EnumGridMemberBlock
	{
		MemberId,
		ShopId,
		MailingStatus,
		MemberNo,
		MemberName,
		SpouseName,
		PhoneRes,
		PhoneOff,
		PhoneMobile,
		Area,
		City,
		Address
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomerAddressBlockage")]
	private TabControl _TabCustomerAddressBlockage;

	[AccessedThroughProperty("TabPgMemberAddBlock")]
	private TabPage _TabPgMemberAddBlock;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("grpSingleMemberSearch")]
	private GroupBox _grpSingleMemberSearch;

	[AccessedThroughProperty("lblMembershipNo")]
	private Label _lblMembershipNo;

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

	[AccessedThroughProperty("grpMailingStatus")]
	private GroupBox _grpMailingStatus;

	[AccessedThroughProperty("optDontCare")]
	private RadioButton _optDontCare;

	[AccessedThroughProperty("optUnBlocked")]
	private RadioButton _optUnBlocked;

	[AccessedThroughProperty("optBlocked")]
	private RadioButton _optBlocked;

	[AccessedThroughProperty("grpMultipleMemberSearch")]
	private GroupBox _grpMultipleMemberSearch;

	[AccessedThroughProperty("btnMultipleSearch")]
	private Button _btnMultipleSearch;

	[AccessedThroughProperty("grpSearchMemberOnBasisOf")]
	private GroupBox _grpSearchMemberOnBasisOf;

	[AccessedThroughProperty("optAddress")]
	private RadioButton _optAddress;

	[AccessedThroughProperty("optPhoneRes")]
	private RadioButton _optPhoneRes;

	[AccessedThroughProperty("optName")]
	private RadioButton _optName;

	[AccessedThroughProperty("btnSingleSearch")]
	private Button _btnSingleSearch;

	[AccessedThroughProperty("grpExactOrNear")]
	private GroupBox _grpExactOrNear;

	[AccessedThroughProperty("optNearMatchingVal")]
	private RadioButton _optNearMatchingVal;

	[AccessedThroughProperty("optExactVal")]
	private RadioButton _optExactVal;

	[AccessedThroughProperty("optPhoneOff")]
	private RadioButton _optPhoneOff;

	[AccessedThroughProperty("txtMultipleInput")]
	private TextBox _txtMultipleInput;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private int intPKID;

	internal virtual TabControl TabCustomerAddressBlockage
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerAddressBlockage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCustomerAddressBlockage = value;
		}
	}

	internal virtual TabPage TabPgMemberAddBlock
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgMemberAddBlock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgMemberAddBlock = value;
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
			_UiCtrlCustomerCode = value;
		}
	}

	internal virtual GroupBox grpSingleMemberSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSingleMemberSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSingleMemberSearch = value;
		}
	}

	internal virtual Label lblMembershipNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMembershipNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMembershipNo = value;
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

	internal virtual GroupBox grpMailingStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMailingStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMailingStatus = value;
		}
	}

	internal virtual RadioButton optDontCare
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDontCare;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDontCare = value;
		}
	}

	internal virtual RadioButton optUnBlocked
	{
		[DebuggerNonUserCode]
		get
		{
			return _optUnBlocked;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optUnBlocked = value;
		}
	}

	internal virtual RadioButton optBlocked
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBlocked;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optBlocked = value;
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

	internal virtual Button btnMultipleSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMultipleSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMultipleSearch_Click;
			if (_btnMultipleSearch != null)
			{
				_btnMultipleSearch.Click -= value2;
			}
			_btnMultipleSearch = value;
			if (_btnMultipleSearch != null)
			{
				_btnMultipleSearch.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpSearchMemberOnBasisOf
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchMemberOnBasisOf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchMemberOnBasisOf = value;
		}
	}

	internal virtual RadioButton optAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAddress = value;
		}
	}

	internal virtual RadioButton optPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _optPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optPhoneRes = value;
		}
	}

	internal virtual RadioButton optName
	{
		[DebuggerNonUserCode]
		get
		{
			return _optName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optName = value;
		}
	}

	internal virtual Button btnSingleSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSingleSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSingleSearch_Click;
			if (_btnSingleSearch != null)
			{
				_btnSingleSearch.Click -= value2;
			}
			_btnSingleSearch = value;
			if (_btnSingleSearch != null)
			{
				_btnSingleSearch.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpExactOrNear
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpExactOrNear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpExactOrNear = value;
		}
	}

	internal virtual RadioButton optNearMatchingVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _optNearMatchingVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optNearMatchingVal = value;
		}
	}

	internal virtual RadioButton optExactVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _optExactVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optExactVal = value;
		}
	}

	internal virtual RadioButton optPhoneOff
	{
		[DebuggerNonUserCode]
		get
		{
			return _optPhoneOff;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optPhoneOff = value;
		}
	}

	internal virtual TextBox txtMultipleInput
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMultipleInput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMultipleInput = value;
		}
	}

	[DebuggerNonUserCode]
	public frmMemberAddressBlockage()
	{
		base.Activated += frmEmployeeType_Activated;
		base.KeyDown += frmDefEmployeeType_KeyDown;
		base.Resize += frmEmployeeType_Resize;
		base.FormClosing += frmMemberAddressBlockage_FormClosing;
		base.Load += frmEmployeeType_Load;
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
		this.TabCustomerAddressBlockage = new System.Windows.Forms.TabControl();
		this.TabPgMemberAddBlock = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpMultipleMemberSearch = new System.Windows.Forms.GroupBox();
		this.grpExactOrNear = new System.Windows.Forms.GroupBox();
		this.optNearMatchingVal = new System.Windows.Forms.RadioButton();
		this.optExactVal = new System.Windows.Forms.RadioButton();
		this.btnMultipleSearch = new System.Windows.Forms.Button();
		this.grpSearchMemberOnBasisOf = new System.Windows.Forms.GroupBox();
		this.txtMultipleInput = new System.Windows.Forms.TextBox();
		this.optPhoneOff = new System.Windows.Forms.RadioButton();
		this.optAddress = new System.Windows.Forms.RadioButton();
		this.optPhoneRes = new System.Windows.Forms.RadioButton();
		this.optName = new System.Windows.Forms.RadioButton();
		this.grpSingleMemberSearch = new System.Windows.Forms.GroupBox();
		this.btnSingleSearch = new System.Windows.Forms.Button();
		this.grpMailingStatus = new System.Windows.Forms.GroupBox();
		this.optDontCare = new System.Windows.Forms.RadioButton();
		this.optUnBlocked = new System.Windows.Forms.RadioButton();
		this.optBlocked = new System.Windows.Forms.RadioButton();
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.lblMembershipNo = new System.Windows.Forms.Label();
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
		this.TabCustomerAddressBlockage.SuspendLayout();
		this.TabPgMemberAddBlock.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpMultipleMemberSearch.SuspendLayout();
		this.grpExactOrNear.SuspendLayout();
		this.grpSearchMemberOnBasisOf.SuspendLayout();
		this.grpSingleMemberSearch.SuspendLayout();
		this.grpMailingStatus.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerAddressBlockage.Controls.Add(this.TabPgMemberAddBlock);
		System.Windows.Forms.TabControl tabCustomerAddressBlockage = this.TabCustomerAddressBlockage;
		System.Drawing.Point location = new System.Drawing.Point(3, 3);
		tabCustomerAddressBlockage.Location = location;
		System.Windows.Forms.TabControl tabCustomerAddressBlockage2 = this.TabCustomerAddressBlockage;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomerAddressBlockage2.Margin = margin;
		this.TabCustomerAddressBlockage.Name = "TabCustomerAddressBlockage";
		System.Windows.Forms.TabControl tabCustomerAddressBlockage3 = this.TabCustomerAddressBlockage;
		location = new System.Drawing.Point(0, 0);
		tabCustomerAddressBlockage3.Padding = location;
		this.TabCustomerAddressBlockage.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerAddressBlockage4 = this.TabCustomerAddressBlockage;
		System.Drawing.Size size = new System.Drawing.Size(1019, 554);
		tabCustomerAddressBlockage4.Size = size;
		this.TabCustomerAddressBlockage.TabIndex = 0;
		this.TabPgMemberAddBlock.Controls.Add(this.GroupBox2);
		this.TabPgMemberAddBlock.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgMemberAddBlock = this.TabPgMemberAddBlock;
		location = new System.Drawing.Point(4, 22);
		tabPgMemberAddBlock.Location = location;
		System.Windows.Forms.TabPage tabPgMemberAddBlock2 = this.TabPgMemberAddBlock;
		margin = new System.Windows.Forms.Padding(0);
		tabPgMemberAddBlock2.Margin = margin;
		this.TabPgMemberAddBlock.Name = "TabPgMemberAddBlock";
		System.Windows.Forms.TabPage tabPgMemberAddBlock3 = this.TabPgMemberAddBlock;
		size = new System.Drawing.Size(1011, 528);
		tabPgMemberAddBlock3.Size = size;
		this.TabPgMemberAddBlock.TabIndex = 0;
		this.TabPgMemberAddBlock.Text = " Block / Un-Block Customer Address";
		this.TabPgMemberAddBlock.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 181);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 344);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 301);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.grpMultipleMemberSearch);
		this.GroupBox1.Controls.Add(this.grpSingleMemberSearch);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 5);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1003, 175);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.grpMultipleMemberSearch.Controls.Add(this.grpExactOrNear);
		this.grpMultipleMemberSearch.Controls.Add(this.btnMultipleSearch);
		this.grpMultipleMemberSearch.Controls.Add(this.grpSearchMemberOnBasisOf);
		System.Windows.Forms.GroupBox groupBox5 = this.grpMultipleMemberSearch;
		location = new System.Drawing.Point(362, 13);
		groupBox5.Location = location;
		this.grpMultipleMemberSearch.Name = "grpMultipleMemberSearch";
		System.Windows.Forms.GroupBox groupBox6 = this.grpMultipleMemberSearch;
		size = new System.Drawing.Size(635, 155);
		groupBox6.Size = size;
		this.grpMultipleMemberSearch.TabIndex = 1;
		this.grpMultipleMemberSearch.TabStop = false;
		this.grpMultipleMemberSearch.Text = "Multiple Member Search";
		this.grpExactOrNear.Controls.Add(this.optNearMatchingVal);
		this.grpExactOrNear.Controls.Add(this.optExactVal);
		System.Windows.Forms.GroupBox groupBox7 = this.grpExactOrNear;
		location = new System.Drawing.Point(371, 19);
		groupBox7.Location = location;
		this.grpExactOrNear.Name = "grpExactOrNear";
		System.Windows.Forms.GroupBox groupBox8 = this.grpExactOrNear;
		size = new System.Drawing.Size(255, 71);
		groupBox8.Size = size;
		this.grpExactOrNear.TabIndex = 1;
		this.grpExactOrNear.TabStop = false;
		this.grpExactOrNear.Text = "Multiple Member Search condition";
		System.Windows.Forms.RadioButton radioButton = this.optNearMatchingVal;
		location = new System.Drawing.Point(14, 40);
		radioButton.Location = location;
		this.optNearMatchingVal.Name = "optNearMatchingVal";
		System.Windows.Forms.RadioButton radioButton2 = this.optNearMatchingVal;
		size = new System.Drawing.Size(209, 17);
		radioButton2.Size = size;
		this.optNearMatchingVal.TabIndex = 1;
		this.optNearMatchingVal.TabStop = true;
		this.optNearMatchingVal.Text = "Get Near Matching Value";
		this.optNearMatchingVal.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optExactVal;
		location = new System.Drawing.Point(14, 19);
		radioButton3.Location = location;
		this.optExactVal.Name = "optExactVal";
		System.Windows.Forms.RadioButton radioButton4 = this.optExactVal;
		size = new System.Drawing.Size(178, 17);
		radioButton4.Size = size;
		this.optExactVal.TabIndex = 0;
		this.optExactVal.TabStop = true;
		this.optExactVal.Text = "Exact Value";
		this.optExactVal.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnMultipleSearch;
		location = new System.Drawing.Point(514, 116);
		button.Location = location;
		this.btnMultipleSearch.Name = "btnMultipleSearch";
		System.Windows.Forms.Button button2 = this.btnMultipleSearch;
		size = new System.Drawing.Size(112, 28);
		button2.Size = size;
		this.btnMultipleSearch.TabIndex = 2;
		this.btnMultipleSearch.Tag = "HideText";
		this.btnMultipleSearch.Text = " Search Member";
		this.btnMultipleSearch.UseVisualStyleBackColor = true;
		this.grpSearchMemberOnBasisOf.Controls.Add(this.txtMultipleInput);
		this.grpSearchMemberOnBasisOf.Controls.Add(this.optPhoneOff);
		this.grpSearchMemberOnBasisOf.Controls.Add(this.optAddress);
		this.grpSearchMemberOnBasisOf.Controls.Add(this.optPhoneRes);
		this.grpSearchMemberOnBasisOf.Controls.Add(this.optName);
		System.Windows.Forms.GroupBox groupBox9 = this.grpSearchMemberOnBasisOf;
		location = new System.Drawing.Point(8, 19);
		groupBox9.Location = location;
		this.grpSearchMemberOnBasisOf.Name = "grpSearchMemberOnBasisOf";
		System.Windows.Forms.GroupBox groupBox10 = this.grpSearchMemberOnBasisOf;
		size = new System.Drawing.Size(357, 122);
		groupBox10.Size = size;
		this.grpSearchMemberOnBasisOf.TabIndex = 0;
		this.grpSearchMemberOnBasisOf.TabStop = false;
		this.grpSearchMemberOnBasisOf.Text = "Search Member On the Basis Of";
		System.Windows.Forms.TextBox textBox = this.txtMultipleInput;
		location = new System.Drawing.Point(93, 24);
		textBox.Location = location;
		this.txtMultipleInput.MaxLength = 250;
		this.txtMultipleInput.Multiline = true;
		this.txtMultipleInput.Name = "txtMultipleInput";
		System.Windows.Forms.TextBox textBox2 = this.txtMultipleInput;
		size = new System.Drawing.Size(251, 84);
		textBox2.Size = size;
		this.txtMultipleInput.TabIndex = 4;
		System.Windows.Forms.RadioButton radioButton5 = this.optPhoneOff;
		location = new System.Drawing.Point(6, 66);
		radioButton5.Location = location;
		this.optPhoneOff.Name = "optPhoneOff";
		System.Windows.Forms.RadioButton radioButton6 = this.optPhoneOff;
		size = new System.Drawing.Size(81, 17);
		radioButton6.Size = size;
		this.optPhoneOff.TabIndex = 2;
		this.optPhoneOff.TabStop = true;
		this.optPhoneOff.Text = "Phone Off.";
		this.optPhoneOff.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optAddress;
		location = new System.Drawing.Point(6, 87);
		radioButton7.Location = location;
		this.optAddress.Name = "optAddress";
		System.Windows.Forms.RadioButton radioButton8 = this.optAddress;
		size = new System.Drawing.Size(81, 17);
		radioButton8.Size = size;
		this.optAddress.TabIndex = 3;
		this.optAddress.TabStop = true;
		this.optAddress.Text = "Address";
		this.optAddress.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optPhoneRes;
		location = new System.Drawing.Point(6, 46);
		radioButton9.Location = location;
		this.optPhoneRes.Name = "optPhoneRes";
		System.Windows.Forms.RadioButton radioButton10 = this.optPhoneRes;
		size = new System.Drawing.Size(81, 17);
		radioButton10.Size = size;
		this.optPhoneRes.TabIndex = 1;
		this.optPhoneRes.TabStop = true;
		this.optPhoneRes.Text = "Phone Res.";
		this.optPhoneRes.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optName;
		location = new System.Drawing.Point(6, 24);
		radioButton11.Location = location;
		this.optName.Name = "optName";
		System.Windows.Forms.RadioButton radioButton12 = this.optName;
		size = new System.Drawing.Size(81, 17);
		radioButton12.Size = size;
		this.optName.TabIndex = 0;
		this.optName.TabStop = true;
		this.optName.Text = "Name";
		this.optName.UseVisualStyleBackColor = true;
		this.grpSingleMemberSearch.Controls.Add(this.btnSingleSearch);
		this.grpSingleMemberSearch.Controls.Add(this.grpMailingStatus);
		this.grpSingleMemberSearch.Controls.Add(this.UiCtrlCustomerCode);
		this.grpSingleMemberSearch.Controls.Add(this.lblMembershipNo);
		System.Windows.Forms.GroupBox groupBox11 = this.grpSingleMemberSearch;
		location = new System.Drawing.Point(6, 12);
		groupBox11.Location = location;
		this.grpSingleMemberSearch.Name = "grpSingleMemberSearch";
		System.Windows.Forms.GroupBox groupBox12 = this.grpSingleMemberSearch;
		size = new System.Drawing.Size(350, 156);
		groupBox12.Size = size;
		this.grpSingleMemberSearch.TabIndex = 0;
		this.grpSingleMemberSearch.TabStop = false;
		this.grpSingleMemberSearch.Text = "Single Member Search";
		System.Windows.Forms.Button button3 = this.btnSingleSearch;
		location = new System.Drawing.Point(218, 114);
		button3.Location = location;
		this.btnSingleSearch.Name = "btnSingleSearch";
		System.Windows.Forms.Button button4 = this.btnSingleSearch;
		size = new System.Drawing.Size(112, 28);
		button4.Size = size;
		this.btnSingleSearch.TabIndex = 3;
		this.btnSingleSearch.Tag = "HideText";
		this.btnSingleSearch.Text = " Search Member";
		this.btnSingleSearch.UseVisualStyleBackColor = true;
		this.grpMailingStatus.Controls.Add(this.optDontCare);
		this.grpMailingStatus.Controls.Add(this.optUnBlocked);
		this.grpMailingStatus.Controls.Add(this.optBlocked);
		System.Windows.Forms.GroupBox groupBox13 = this.grpMailingStatus;
		location = new System.Drawing.Point(12, 37);
		groupBox13.Location = location;
		this.grpMailingStatus.Name = "grpMailingStatus";
		System.Windows.Forms.GroupBox groupBox14 = this.grpMailingStatus;
		size = new System.Drawing.Size(200, 105);
		groupBox14.Size = size;
		this.grpMailingStatus.TabIndex = 2;
		this.grpMailingStatus.TabStop = false;
		this.grpMailingStatus.Text = "Mailing Status";
		System.Windows.Forms.RadioButton radioButton13 = this.optDontCare;
		location = new System.Drawing.Point(19, 74);
		radioButton13.Location = location;
		this.optDontCare.Name = "optDontCare";
		System.Windows.Forms.RadioButton radioButton14 = this.optDontCare;
		size = new System.Drawing.Size(126, 17);
		radioButton14.Size = size;
		this.optDontCare.TabIndex = 2;
		this.optDontCare.TabStop = true;
		this.optDontCare.Text = "Don't Care";
		this.optDontCare.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton15 = this.optUnBlocked;
		location = new System.Drawing.Point(19, 51);
		radioButton15.Location = location;
		this.optUnBlocked.Name = "optUnBlocked";
		System.Windows.Forms.RadioButton radioButton16 = this.optUnBlocked;
		size = new System.Drawing.Size(132, 17);
		radioButton16.Size = size;
		this.optUnBlocked.TabIndex = 1;
		this.optUnBlocked.TabStop = true;
		this.optUnBlocked.Text = "Un Blocked";
		this.optUnBlocked.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton17 = this.optBlocked;
		location = new System.Drawing.Point(19, 26);
		radioButton17.Location = location;
		this.optBlocked.Name = "optBlocked";
		System.Windows.Forms.RadioButton radioButton18 = this.optBlocked;
		size = new System.Drawing.Size(115, 17);
		radioButton18.Size = size;
		this.optBlocked.TabIndex = 0;
		this.optBlocked.TabStop = true;
		this.optBlocked.Text = "Blocked";
		this.optBlocked.UseVisualStyleBackColor = true;
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.UiCtrlCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Card_Status = false;
		this.UiCtrlCustomerCode.CustomerAddress = null;
		this.UiCtrlCustomerCode.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode.CustomerID = 0;
		this.UiCtrlCustomerCode.CustomerName = null;
		this.UiCtrlCustomerCode.CustomerTypeID = 0;
		this.UiCtrlCustomerCode.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode.EnableSecurity = false;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj2 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(101, 16);
		obj2.Location = location;
		this.UiCtrlCustomerCode.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode.MobilePhone = null;
		this.UiCtrlCustomerCode.Name = "UiCtrlCustomerCode";
		card_Cash_Discount = (this.UiCtrlCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Pin_Code = null;
		this.UiCtrlCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode.ShowAddCustomer = false;
		this.UiCtrlCustomerCode.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj3 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(168, 20);
		obj3.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 1;
		this.UiCtrlCustomerCode.Tag = "IsRequired";
		this.UiCtrlCustomerCode.ValidateByIds = false;
		System.Windows.Forms.Label label = this.lblMembershipNo;
		location = new System.Drawing.Point(9, 16);
		label.Location = location;
		this.lblMembershipNo.Name = "lblMembershipNo";
		System.Windows.Forms.Label label2 = this.lblMembershipNo;
		size = new System.Drawing.Size(94, 17);
		label2.Size = size;
		this.lblMembershipNo.TabIndex = 0;
		this.lblMembershipNo.Text = "Membership No";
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
		this.Panel1.TabIndex = 3;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 4;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 9;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 7;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 1;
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
		this.btnLast.TabIndex = 6;
		this.btnLast.TabStop = false;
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
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 5;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomerAddressBlockage);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMemberAddressBlockage";
		this.Tag = "";
		this.Text = "Block / Un-Block Customer";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCustomerAddressBlockage.ResumeLayout(false);
		this.TabPgMemberAddBlock.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.grpMultipleMemberSearch.ResumeLayout(false);
		this.grpExactOrNear.ResumeLayout(false);
		this.grpSearchMemberOnBasisOf.ResumeLayout(false);
		this.grpSearchMemberOnBasisOf.PerformLayout();
		this.grpSingleMemberSearch.ResumeLayout(false);
		this.grpMailingStatus.ResumeLayout(false);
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
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[2].Width = 65;
			grdAllRecords.RootTable.Columns[3].Width = 100;
			grdAllRecords.RootTable.Columns[4].Width = 150;
			grdAllRecords.RootTable.Columns[5].Width = 150;
			grdAllRecords.RootTable.Columns[6].Width = 90;
			grdAllRecords.RootTable.Columns[7].Width = 90;
			grdAllRecords.RootTable.Columns[8].Width = 90;
			grdAllRecords.RootTable.Columns[9].Width = 80;
			grdAllRecords.RootTable.Columns[10].Width = 80;
			grdAllRecords.RootTable.Columns[11].Width = 250;
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.CheckBox;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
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
				btnNew.Enabled = false;
				btnUpdate.Enabled = false;
				btnSave.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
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
		try
		{
			int mailingStatus = default(int);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "1", TextCompare: false) == 0)
			{
				mailingStatus = ((!optBlocked.Checked) ? (optUnBlocked.Checked ? 1 : (-1)) : 0);
			}
			mobjModel = new Customer();
			Customer customer = mobjModel;
			customer.Shop.ShopID = UiCtrlCustomerCode.SelectedCustomerShopID;
			customer.MemberID = UiCtrlCustomerCode.CustomerID;
			customer.MemberNo = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode.Text, string.Empty, TextCompare: false) == 0, 0, Conversion.Val(Strings.Mid(UiCtrlCustomerCode.Text, 5, 6))));
			customer.SingleSearch = Conversions.ToBoolean(Interaction.IIf(Conversions.ToDouble(Condition) == 1.0, true, false));
			customer.MailingStatus = mailingStatus;
			if (optName.Checked)
			{
				customer.MemberName = funFilterReserveText(txtMultipleInput.Text.Trim());
			}
			else
			{
				customer.MemberName = string.Empty;
			}
			if (optAddress.Checked)
			{
				customer.CustAddress = funFilterReserveText(txtMultipleInput.Text.Trim());
			}
			else
			{
				customer.CustAddress = string.Empty;
			}
			if (optPhoneOff.Checked)
			{
				customer.PhoneOff = funFilterReserveText(txtMultipleInput.Text.Trim());
			}
			else
			{
				customer.PhoneOff = string.Empty;
			}
			if (optPhoneRes.Checked)
			{
				customer.PhoneRes = funFilterReserveText(txtMultipleInput.Text.Trim());
			}
			else
			{
				customer.PhoneRes = string.Empty;
			}
			if (optExactVal.Checked)
			{
				customer.ExactValue = true;
			}
			else
			{
				customer.ExactValue = false;
			}
			customer = null;
			DataTable allFor_MemberAddressBlock = new CustomerDAL().GetAllFor_MemberAddressBlock(mobjModel);
			grdAllRecords.DataSource = allFor_MemberAddressBlock;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.AddEmployeeTypeListToHashTable();
			if (grdAllRecords.RecordCount > 0)
			{
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
			}
			else
			{
				btnUpdate.Enabled = false;
			}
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
			intPKID = 0;
			UiCtrlCustomerCode.Text = string.Empty;
			txtMultipleInput.Text = string.Empty;
			optDontCare.Checked = true;
			optExactVal.Checked = true;
			optName.Checked = true;
			UiCtrlCustomerCode.Focus();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = ((grdAllRecords.RecordCount <= 0) ? ((DataTable)grdAllRecords.DataSource) : ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified));
			if (dataTable == null)
			{
				throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgNoChangeInGridValidation"));
			}
			if (BlockUnBlockMembers())
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMemberBlockUnblockComp"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private bool BlockUnBlockMembers()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = ((DataTable)grdAllRecords.DataSource).GetChanges(DataRowState.Modified);
				int count = dataTable.Rows.Count;
				ArrayList arrayList = new ArrayList();
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					arrayList.Add(dataTable.Rows[num2][0].ToString() + "&" + dataTable.Rows[num2][1].ToString() + "&" + dataTable.Rows[num2][2].ToString());
					num2++;
				}
				mobjModel = new Customer();
				Customer customer = mobjModel;
				customer.ActivityLog.ShopID = -1;
				customer.ActivityLog.ScreenTitle = Text;
				customer.ActivityLog.LogGroup = "Customer Club";
				customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				customer = null;
				if (new CustomerDAL().Update_MailingStatus(arrayList, mobjModel))
				{
					return true;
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
	}

	private string funFilterReserveText(string Txt)
	{
		try
		{
			return Strings.Replace(Txt, "'", "", 1, -1, CompareMethod.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmMemberAddressBlockage_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmEmployeeType_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmEmployeeType_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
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
				grdAllRecords_SelectionChanged(null, null);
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
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
	}

	private void frmDefEmployeeType_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Member Address Blockage");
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

	private void btnSingleSearch_Click(object sender, EventArgs e)
	{
		int num = 1;
		try
		{
			grdAllRecords.DataSource = null;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlCustomerCode.Text, string.Empty, TextCompare: false) == 0 && optDontCare.Checked) ? true : false)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoMemberProvidedForSearch"));
				UiCtrlCustomerCode.Focus();
			}
			else
			{
				GetAllRecords(Conversions.ToString(num));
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

	private void btnMultipleSearch_Click(object sender, EventArgs e)
	{
		int num = 2;
		try
		{
			grdAllRecords.DataSource = null;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMultipleInput.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoParametersToSearch"));
				txtMultipleInput.Focus();
			}
			else
			{
				GetAllRecords(Conversions.ToString(num));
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
