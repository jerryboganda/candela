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
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMemberTypeUpgradationUtility : Form, IGeneral
{
	private enum EnumGridUpgrade
	{
		Selector,
		ID,
		MemberName,
		MemberNoString,
		Cust_BarCode,
		Phone,
		StatusPoints,
		UpgradeTo,
		ShopId,
		UpgradeFrom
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

	[AccessedThroughProperty("TabUpgrade")]
	private TabControl _TabUpgrade;

	[AccessedThroughProperty("TabPgUpgrade")]
	private TabPage _TabPgUpgrade;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grpUpgradeSearch")]
	private GroupBox _grpUpgradeSearch;

	[AccessedThroughProperty("ddlCardType")]
	private ComboBox _ddlCardType;

	[AccessedThroughProperty("BtnSearch")]
	private Button _BtnSearch;

	[AccessedThroughProperty("btnUpgrade")]
	private Button _btnUpgrade;

	[AccessedThroughProperty("Chksms")]
	private CheckBox _Chksms;

	[AccessedThroughProperty("TabPgSearch")]
	private TabPage _TabPgSearch;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cmbUpgradeTo")]
	private ComboBox _cmbUpgradeTo;

	[AccessedThroughProperty("cmbUpgradeFrom")]
	private ComboBox _cmbUpgradeFrom;

	[AccessedThroughProperty("btnLoadHistory")]
	private Button _btnLoadHistory;

	[AccessedThroughProperty("grdSearch")]
	private GridEX _grdSearch;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

	private string MemberIds;

	private List<MemberTypeUpgradationUtility> mobjModel;

	private int UpgradeTo;

	private string StrMobile;

	private int count;

	private string[] numbers;

	private NameValueCollection mobjControlList;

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

	internal virtual TabControl TabUpgrade
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabUpgrade;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabUpgrade = value;
		}
	}

	internal virtual TabPage TabPgUpgrade
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgUpgrade;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgUpgrade = value;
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

	internal virtual GroupBox grpUpgradeSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpUpgradeSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpUpgradeSearch = value;
		}
	}

	internal virtual ComboBox ddlCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlCardType = value;
		}
	}

	internal virtual Button BtnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnSearch_Click;
			if (_BtnSearch != null)
			{
				_BtnSearch.Click -= value2;
			}
			_BtnSearch = value;
			if (_BtnSearch != null)
			{
				_BtnSearch.Click += value2;
			}
		}
	}

	internal virtual Button btnUpgrade
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpgrade;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpgrade_Click;
			if (_btnUpgrade != null)
			{
				_btnUpgrade.Click -= value2;
			}
			_btnUpgrade = value;
			if (_btnUpgrade != null)
			{
				_btnUpgrade.Click += value2;
			}
		}
	}

	internal virtual CheckBox Chksms
	{
		[DebuggerNonUserCode]
		get
		{
			return _Chksms;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Chksms = value;
		}
	}

	internal virtual TabPage TabPgSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSearch = value;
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

	internal virtual ComboBox cmbUpgradeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbUpgradeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbUpgradeTo = value;
		}
	}

	internal virtual ComboBox cmbUpgradeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbUpgradeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbUpgradeFrom = value;
		}
	}

	internal virtual Button btnLoadHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadHistory_Click;
			if (_btnLoadHistory != null)
			{
				_btnLoadHistory.Click -= value2;
			}
			_btnLoadHistory = value;
			if (_btnLoadHistory != null)
			{
				_btnLoadHistory.Click += value2;
			}
		}
	}

	internal virtual GridEX grdSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSearch = value;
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

	internal virtual Button btnprint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnprint_Click;
			if (_btnprint != null)
			{
				_btnprint.Click -= value2;
			}
			_btnprint = value;
			if (_btnprint != null)
			{
				_btnprint.Click += value2;
			}
		}
	}

	public frmMemberTypeUpgradationUtility()
	{
		base.KeyDown += frmMemberTypeUpgradationUtility_KeyDown;
		base.Load += frmMemberTypeUpgradationUtility_Load;
		__ENCAddToList(this);
		MemberIds = "";
		count = 0;
		numbers = new string[0];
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmMemberTypeUpgradationUtility));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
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
		this.TabUpgrade = new System.Windows.Forms.TabControl();
		this.TabPgUpgrade = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.BtnSearch = new System.Windows.Forms.Button();
		this.Chksms = new System.Windows.Forms.CheckBox();
		this.btnprint = new System.Windows.Forms.Button();
		this.btnUpgrade = new System.Windows.Forms.Button();
		this.grpUpgradeSearch = new System.Windows.Forms.GroupBox();
		this.ddlCardType = new System.Windows.Forms.ComboBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPgSearch = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grdSearch = new Janus.Windows.GridEX.GridEX();
		this.btnLoadHistory = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.cmbUpgradeTo = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cmbUpgradeFrom = new System.Windows.Forms.ComboBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.TabUpgrade.SuspendLayout();
		this.TabPgUpgrade.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpUpgradeSearch.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgSearch.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSearch).BeginInit();
		this.GroupBox5.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(5, 497);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1008, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 8;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(955, 0);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button2.Margin = margin;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button3 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button3.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button4 = this.btnFirst;
		location = new System.Drawing.Point(9, 0);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnFirst;
		margin = new System.Windows.Forms.Padding(2);
		button5.Margin = margin;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 2;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(530, 0);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(2);
		button8.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button9 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button9.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button10 = this.btnPrevious;
		location = new System.Drawing.Point(61, 0);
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
		location = new System.Drawing.Point(478, 0);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btnDelete;
		margin = new System.Windows.Forms.Padding(2);
		button14.Margin = margin;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button15 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button15.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button16 = this.btnNext;
		location = new System.Drawing.Point(113, 0);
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
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(426, 0);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(2);
		button20.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button21 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button21.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button22 = this.btnLast;
		location = new System.Drawing.Point(165, 0);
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
		location = new System.Drawing.Point(374, 0);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btnSave;
		margin = new System.Windows.Forms.Padding(2);
		button26.Margin = margin;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button27 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button27.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button28 = this.btnNew;
		location = new System.Drawing.Point(322, 0);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btnNew;
		margin = new System.Windows.Forms.Padding(2);
		button29.Margin = margin;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button30 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button30.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabUpgrade.Controls.Add(this.TabPgUpgrade);
		this.TabUpgrade.Controls.Add(this.TabPgSearch);
		System.Windows.Forms.TabControl tabUpgrade = this.TabUpgrade;
		location = new System.Drawing.Point(3, 4);
		tabUpgrade.Location = location;
		System.Windows.Forms.TabControl tabUpgrade2 = this.TabUpgrade;
		margin = new System.Windows.Forms.Padding(0);
		tabUpgrade2.Margin = margin;
		this.TabUpgrade.Name = "TabUpgrade";
		System.Windows.Forms.TabControl tabUpgrade3 = this.TabUpgrade;
		location = new System.Drawing.Point(0, 0);
		tabUpgrade3.Padding = location;
		this.TabUpgrade.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabUpgrade4 = this.TabUpgrade;
		size = new System.Drawing.Size(1014, 491);
		tabUpgrade4.Size = size;
		this.TabUpgrade.TabIndex = 0;
		this.TabPgUpgrade.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgUpgrade = this.TabPgUpgrade;
		location = new System.Drawing.Point(4, 22);
		tabPgUpgrade.Location = location;
		System.Windows.Forms.TabPage tabPgUpgrade2 = this.TabPgUpgrade;
		margin = new System.Windows.Forms.Padding(0);
		tabPgUpgrade2.Margin = margin;
		this.TabPgUpgrade.Name = "TabPgUpgrade";
		System.Windows.Forms.TabPage tabPgUpgrade3 = this.TabPgUpgrade;
		size = new System.Drawing.Size(1006, 465);
		tabPgUpgrade3.Size = size;
		this.TabPgUpgrade.TabIndex = 0;
		this.TabPgUpgrade.Text = "Cards Upgradation Utility";
		this.TabPgUpgrade.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.BtnSearch);
		this.GroupBox2.Controls.Add(this.Chksms);
		this.GroupBox2.Controls.Add(this.btnprint);
		this.GroupBox2.Controls.Add(this.btnUpgrade);
		this.GroupBox2.Controls.Add(this.grpUpgradeSearch);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 2);
		groupBox.Location = location;
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(2);
		groupBox2.Margin = margin;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(2);
		groupBox3.Padding = margin;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1001, 461);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button btnSearch = this.BtnSearch;
		location = new System.Drawing.Point(209, 31);
		btnSearch.Location = location;
		this.BtnSearch.Name = "BtnSearch";
		System.Windows.Forms.Button btnSearch2 = this.BtnSearch;
		size = new System.Drawing.Size(89, 38);
		btnSearch2.Size = size;
		this.BtnSearch.TabIndex = 1;
		this.BtnSearch.Text = "Search";
		this.BtnSearch.UseVisualStyleBackColor = true;
		this.Chksms.AutoSize = true;
		this.Chksms.Checked = true;
		this.Chksms.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox chksms = this.Chksms;
		location = new System.Drawing.Point(680, 432);
		chksms.Location = location;
		this.Chksms.Name = "Chksms";
		System.Windows.Forms.CheckBox chksms2 = this.Chksms;
		size = new System.Drawing.Size(77, 17);
		chksms2.Size = size;
		this.Chksms.TabIndex = 1;
		this.Chksms.Text = "Send SMS";
		this.Chksms.UseVisualStyleBackColor = true;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button31 = this.btnprint;
		location = new System.Drawing.Point(633, 419);
		button31.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button32 = this.btnprint;
		size = new System.Drawing.Size(41, 39);
		button32.Size = size;
		this.btnprint.TabIndex = 0;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnUpgrade;
		location = new System.Drawing.Point(763, 420);
		button33.Location = location;
		this.btnUpgrade.Name = "btnUpgrade";
		System.Windows.Forms.Button button34 = this.btnUpgrade;
		size = new System.Drawing.Size(235, 39);
		button34.Size = size;
		this.btnUpgrade.TabIndex = 2;
		this.btnUpgrade.Text = "Upgrade >>>>>>";
		this.btnUpgrade.UseVisualStyleBackColor = true;
		this.grpUpgradeSearch.Controls.Add(this.ddlCardType);
		System.Windows.Forms.GroupBox groupBox5 = this.grpUpgradeSearch;
		location = new System.Drawing.Point(5, 25);
		groupBox5.Location = location;
		this.grpUpgradeSearch.Name = "grpUpgradeSearch";
		System.Windows.Forms.GroupBox groupBox6 = this.grpUpgradeSearch;
		size = new System.Drawing.Size(198, 44);
		groupBox6.Size = size;
		this.grpUpgradeSearch.TabIndex = 0;
		this.grpUpgradeSearch.TabStop = false;
		this.grpUpgradeSearch.Text = "Card Type";
		this.ddlCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlCardType;
		location = new System.Drawing.Point(6, 14);
		comboBox.Location = location;
		this.ddlCardType.Name = "ddlCardType";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlCardType;
		size = new System.Drawing.Size(183, 21);
		comboBox2.Size = size;
		this.ddlCardType.TabIndex = 0;
		this.ddlCardType.Tag = "";
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(4, 108);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(2);
		gridEX2.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		size = new System.Drawing.Size(997, 308);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgSearch.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSearch = this.TabPgSearch;
		location = new System.Drawing.Point(4, 22);
		tabPgSearch.Location = location;
		this.TabPgSearch.Name = "TabPgSearch";
		System.Windows.Forms.TabPage tabPgSearch2 = this.TabPgSearch;
		margin = new System.Windows.Forms.Padding(3);
		tabPgSearch2.Padding = margin;
		System.Windows.Forms.TabPage tabPgSearch3 = this.TabPgSearch;
		size = new System.Drawing.Size(1006, 465);
		tabPgSearch3.Size = size;
		this.TabPgSearch.TabIndex = 1;
		this.TabPgSearch.Text = "Search";
		this.TabPgSearch.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox1.Controls.Add(this.grdSearch);
		this.GroupBox1.Controls.Add(this.btnLoadHistory);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(3, 2);
		groupBox7.Location = location;
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(2);
		groupBox8.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(2);
		groupBox9.Padding = margin;
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(999, 461);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 10;
		this.GroupBox1.TabStop = false;
		gridEXLayout2.LayoutString = resources.GetString("grdSearch_DesignTimeLayout.LayoutString");
		this.grdSearch.DesignTimeLayout = gridEXLayout2;
		this.grdSearch.EmptyRows = true;
		this.grdSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdSearch.GroupByBoxVisible = false;
		this.grdSearch.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSearch;
		location = new System.Drawing.Point(4, 94);
		gridEX4.Location = location;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdSearch;
		margin = new System.Windows.Forms.Padding(2);
		gridEX5.Margin = margin;
		this.grdSearch.Name = "grdSearch";
		this.grdSearch.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdSearch;
		size = new System.Drawing.Size(994, 363);
		gridEX6.Size = size;
		this.grdSearch.TabIndex = 5;
		this.grdSearch.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSearch.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button35 = this.btnLoadHistory;
		location = new System.Drawing.Point(775, 20);
		button35.Location = location;
		this.btnLoadHistory.Name = "btnLoadHistory";
		System.Windows.Forms.Button button36 = this.btnLoadHistory;
		size = new System.Drawing.Size(100, 38);
		button36.Size = size;
		this.btnLoadHistory.TabIndex = 0;
		this.btnLoadHistory.Text = "Search";
		this.btnLoadHistory.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.cmbUpgradeTo);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(555, 15);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(215, 43);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 3;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Upgrade To";
		this.cmbUpgradeTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbUpgradeTo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbUpgradeTo;
		location = new System.Drawing.Point(6, 14);
		comboBox3.Location = location;
		this.cmbUpgradeTo.Name = "cmbUpgradeTo";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbUpgradeTo;
		size = new System.Drawing.Size(203, 21);
		comboBox4.Size = size;
		this.cmbUpgradeTo.TabIndex = 0;
		this.cmbUpgradeTo.Tag = "";
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.cmbUpgradeFrom);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox3;
		location = new System.Drawing.Point(336, 15);
		groupBox13.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox3;
		size = new System.Drawing.Size(215, 43);
		groupBox14.Size = size;
		this.GroupBox3.TabIndex = 2;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Upgrade From";
		this.cmbUpgradeFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbUpgradeFrom.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbUpgradeFrom;
		location = new System.Drawing.Point(6, 13);
		comboBox5.Location = location;
		this.cmbUpgradeFrom.Name = "cmbUpgradeFrom";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbUpgradeFrom;
		size = new System.Drawing.Size(203, 21);
		comboBox6.Size = size;
		this.cmbUpgradeFrom.TabIndex = 0;
		this.cmbUpgradeFrom.Tag = "";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox4;
		location = new System.Drawing.Point(3, 15);
		groupBox15.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox4;
		size = new System.Drawing.Size(327, 43);
		groupBox16.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(176, 16);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(144, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(157, 18);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(145, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 76);
		uiCtrlGridBar2.Location = location;
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		margin = new System.Windows.Forms.Padding(2);
		uiCtrlGridBar3.Margin = margin;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(997, 28);
		uiCtrlGridBar4.Size = size;
		this.UiCtrlGridBar1.TabIndex = 5;
		this.UiCtrlGridBar1.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(2, 63);
		uiCtrlGridBar5.Location = location;
		Candela.uiCtrlGridBar uiCtrlGridBar6 = this.UiCtrlGridBar2;
		margin = new System.Windows.Forms.Padding(2);
		uiCtrlGridBar6.Margin = margin;
		this.UiCtrlGridBar2.MyGrid = this.grdSearch;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar7 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(997, 28);
		uiCtrlGridBar7.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 589);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabUpgrade);
		this.KeyPreview = true;
		this.Name = "frmMemberTypeUpgradationUtility";
		this.Text = "Cards Upgradation Utility";
		this.Panel1.ResumeLayout(false);
		this.TabUpgrade.ResumeLayout(false);
		this.TabPgUpgrade.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpUpgradeSearch.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgSearch.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSearch).EndInit();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns["Status Points"].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns["Status Points"].HeaderAlignment = TextAlignment.Far;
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
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnUpdate.Enabled = false;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
		try
		{
			mobjModel = new List<MemberTypeUpgradationUtility>();
			GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				MemberTypeUpgradationUtility memberTypeUpgradationUtility = new MemberTypeUpgradationUtility();
				memberTypeUpgradationUtility.MemberID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridEXRow.Cells["member_id"].Value));
				memberTypeUpgradationUtility.UpgradeTo = Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridEXRow.Cells["upgradetoId"].Value));
				memberTypeUpgradationUtility.UpgradeFrom = Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridEXRow.Cells["upgradefrom"].Value));
				memberTypeUpgradationUtility.ShopID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridEXRow.Cells["Shop Id"].Value));
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1))
				{
					memberTypeUpgradationUtility.ActivityLog.ShopID = -1;
				}
				else
				{
					memberTypeUpgradationUtility.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				}
				memberTypeUpgradationUtility.ActivityLog.ScreenTitle = TabPgUpgrade.Text;
				memberTypeUpgradationUtility.ActivityLog.LogGroup = "Shop Activities";
				memberTypeUpgradationUtility.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				memberTypeUpgradationUtility.ActivityLog.Source = "Cards Upgradation Utility";
				mobjModel.Add(memberTypeUpgradationUtility);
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
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (grdAllRecords.GetCheckedRows().Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select any customer to upgrade.");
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

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void BtnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlCardType.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a Card Type.");
			}
			else
			{
				GetCustomers();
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

	private void GetCustomers(string Validate = "")
	{
		try
		{
			DataTable thresholdRange = new MemberTypeUpgradationUtilityDAL().GetThresholdRange(Conversions.ToInteger(ddlCardType.SelectedValue));
			DataTable allMemberTypes = new LoyaltyClubThresholdConfigurationDAL().GetAllMemberTypes();
			DataTable customersEligibleForUpgradation = new MemberTypeUpgradationUtilityDAL().GetCustomersEligibleForUpgradation(Conversions.ToInteger(ddlCardType.SelectedValue), Validate);
			foreach (DataRow row in customersEligibleForUpgradation.Rows)
			{
				DataRow[] array = thresholdRange.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Minimum <= ", row["Status Points"])));
				if (array.Length > 0)
				{
					int num = Conversions.ToInteger(array[0]["UpgradeTO"]);
					row["UpgradeTOID"] = num;
					DataRow[] array2 = allMemberTypes.Select("[Member Type ID]=" + Conversions.ToString(num));
					row["UpgradeTo"] = RuntimeHelpers.GetObjectValue(array2[0]["Member Type Name"]);
				}
			}
			DataView defaultView = customersEligibleForUpgradation.DefaultView;
			defaultView.RowFilter = "(UpgradeTOID <> UpgradeFrom) AND UpgradeTO <> 'Empty'";
			DataTable dataSource = defaultView.ToTable();
			customersEligibleForUpgradation.Dispose();
			grdAllRecords.DataSource = dataSource;
			if (grdAllRecords.RecordCount > 0)
			{
				ApplyGridSettings();
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Validate, "AfterUpgrade", TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
			grdAllRecords.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmMemberTypeUpgradationUtility_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmMemberTypeUpgradationUtility_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ddlCardType.DataSource = new LoyaltyClubThresholdConfigurationDAL().GetAllMemberTypes();
			ddlCardType.DisplayMember = "Member Type Name";
			ddlCardType.ValueMember = "Member Type ID";
			cmbUpgradeFrom.DataSource = new LoyaltyClubThresholdConfigurationDAL().GetAllMemberTypes();
			cmbUpgradeFrom.DisplayMember = "Member Type Name";
			cmbUpgradeFrom.ValueMember = "Member Type ID";
			cmbUpgradeTo.DataSource = new LoyaltyClubThresholdConfigurationDAL().GetAllMemberTypes();
			cmbUpgradeTo.DisplayMember = "Member Type Name";
			cmbUpgradeTo.ValueMember = "Member Type ID";
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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

	private void btnUpgrade_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.UpdateData();
			if (!IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpgrade"), MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			if (Conversions.ToBoolean(new MemberTypeUpgradationUtilityDAL().UpgradeCardTypes(mobjModel)))
			{
				if (Chksms.Checked)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV1", TextCompare: false) == 0)
					{
						CallToSMS4ConnectService();
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SMS_Service_Code"), "SRV3", TextCompare: false) == 0)
					{
						CallToBizSMS();
					}
				}
				GetCustomers("AfterUpgrade");
			}
			if (ModUtlVariables.gblnShowAfterUpdateMessages)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpgrade"));
			}
			PrintReport();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Customer Reports\\rptMemberClublistNew.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
			{
				hashtable.Add("ShowAddress", true);
			}
			else
			{
				hashtable.Add("ShowAddress", false);
			}
			hashtable.Add("@Sort", 1);
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool CallToSMS4ConnectService()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			BuildMobile();
			if (ValidateBeforeSendMsg(global::Utility.Utility.EnumDataMode.New, "Mobile"))
			{
				int num = 0;
				int num2 = 0;
				if (MyProject.Computer.Network.IsAvailable)
				{
					SMSLogDAL sMSLogDAL = new SMSLogDAL();
					if (sMSLogDAL.SendSMSToRecipientsFromAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), StrMobile.Trim().Replace("-", "").Replace(" ", "")
						.Replace(".", ""), ModUtlGlobalFunctions.GetMessageString("gstrCardUpgradationMsg").Trim(), Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, ".."))))
					{
						if (count > 0)
						{
							WriteResponseInFile(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidMblNum").ToString());
						}
					}
					else
					{
						WriteResponseInFile(ModUtlGlobalFunctions.GetMessageString("gMsgTMsgNotSentSuxfully").ToString());
					}
					result = true;
					return result;
				}
				MessageBox.Show("Please Connect to the Internet First . ", "Candela");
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	public bool ValidateBeforeSendMsg(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "", string StrSingleMobileNo = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Mobile", TextCompare: false) == 0)
			{
				if (StrMobile.Trim().Length <= 0)
				{
					if (count > 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidMblNum"));
						return false;
					}
					return false;
				}
				return true;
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

	private bool CallToBizSMS()
	{
		bool result = default(bool);
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Sending message, please wait...");
			BuildMobileForBizSMS();
			if (ValidateBeforeSendMsg(global::Utility.Utility.EnumDataMode.New, "Mobile"))
			{
				int num = 0;
				int num2 = 0;
				if (MyProject.Computer.Network.IsAvailable)
				{
					SMSLogDAL sMSLogDAL = new SMSLogDAL();
					string message = sMSLogDAL.SendSMSToRecipientsFromBizSMSAPi(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName"), global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f"), numbers, ModUtlGlobalFunctions.GetMessageString("gstrCardUpgradationMsg").Trim(), Unicode: false, multiMessage: true, global::Utility.Utility.GetSystemConfigurationValue("BrandName"), Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")));
					WriteResponseInFile(message);
					result = true;
					return result;
				}
				MessageBox.Show("Please Connect to the Internet First . ", "Candela");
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
		return result;
	}

	private void btnLoadHistory_Click(object sender, EventArgs e)
	{
		try
		{
			string text = dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00");
			string text2 = dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, text2, TextCompare: false) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return;
			}
			string upgradeFrom = Conversions.ToString(cmbUpgradeFrom.SelectedValue);
			string upgradeTo = Conversions.ToString(cmbUpgradeTo.SelectedValue);
			DataTable customers = new MemberTypeUpgradationUtilityDAL().GetCustomers(text, text2, upgradeFrom, upgradeTo);
			grdSearch.DataSource = customers;
			grdSearch.RootTable.Columns["Upgradation Date"].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdSearch.RootTable.Columns["Upgradation Date"].HeaderAlignment = TextAlignment.Far;
			grdSearch.RootTable.Columns["Upgradation Date"].TextAlignment = TextAlignment.Far;
			if (grdSearch.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	public void BuildMobile()
	{
		checked
		{
			try
			{
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
				}
				FileStream fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				StrMobile = string.Empty;
				count = 0;
				DataTable dataTable = null;
				GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
				int num = default(int);
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					num++;
					if (gridEXRow.Cells[5].Text.Length > 0)
					{
						string text = gridEXRow.Cells[5].Text;
						if (text.Length >= 10)
						{
							string text2 = text.Substring(0, 2);
							string text3 = text.Trim().Replace("-", "").Replace(" ", "")
								.Replace(".", "");
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 1), "+", TextCompare: false) == 0)
							{
								text3 = text3.Substring(1, text3.Length - 1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text3 = "92" + text3;
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 1), "0", TextCompare: false) == 0)
							{
								text3 = text3.Substring(1, text3.Length - 1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
								{
									text3 = "92" + text3;
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 3), "920", TextCompare: false) == 0)
							{
								text3 = "92" + text3.Remove(0, 3);
							}
							if ((text3.Length == 11) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0))
							{
								text3 = "92" + text3;
							}
							if ((text3.Length < 12) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 3), "923", TextCompare: false) != 0))
							{
								count++;
								WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[2].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
							}
							else if (!StrMobile.Contains(text3))
							{
								StrMobile = StrMobile + text3 + ", ";
							}
						}
						else
						{
							count++;
							WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[2].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
						}
					}
					else
					{
						count++;
						WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[2].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
					}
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
	}

	public void WriteFile(string path, string CustName, string Mobile)
	{
		try
		{
			StreamWriter streamWriter = File.AppendText(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mobile, "", TextCompare: false) == 0)
			{
				streamWriter.WriteLine("Failed to send SMS to customer '" + CustName + "' because no number was given.");
			}
			else
			{
				streamWriter.WriteLine("Name = '" + CustName + "'     Number = '" + Mobile + "'");
			}
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void WriteResponseInFile(string Message)
	{
		try
		{
			StreamWriter streamWriter = File.AppendText(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
			streamWriter.WriteLine("Name = '" + Message + "'");
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public Array BuildMobileForBizSMS()
	{
		checked
		{
			try
			{
				if (File.Exists(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt"))
				{
					File.Delete(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt");
				}
				FileStream fileStream = new FileStream(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				StrMobile = string.Empty;
				int num = 0;
				int num2 = 0;
				GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					if (num != 500)
					{
						if (gridEXRow.Cells[5].Text.Length > 0)
						{
							string text = gridEXRow.Cells[5].Text;
							if (text.Length >= 10)
							{
								string text2 = text.Substring(0, 2);
								string text3 = text.Trim().Replace("-", "").Replace(" ", "")
									.Replace(".", "");
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 1), "+", TextCompare: false) == 0)
								{
									text3 = text3.Substring(1, text3.Length - 1);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
									{
										text3 = "92" + text3;
									}
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 1), "0", TextCompare: false) == 0)
								{
									text3 = text3.Substring(1, text3.Length - 1);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0)
									{
										text3 = "92" + text3;
									}
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 3), "920", TextCompare: false) == 0)
								{
									text3 = "92" + text3.Remove(0, 3);
								}
								if ((text3.Length == 11) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 2), "92", TextCompare: false) != 0))
								{
									text3 = "92" + text3;
								}
								if ((text3.Length < 12) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3.Substring(0, 3), "923", TextCompare: false) != 0))
								{
									count++;
									WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[2].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
								}
								else if (!StrMobile.Contains(text3))
								{
									num++;
									StrMobile = StrMobile + text3 + ", ";
								}
							}
							else
							{
								count++;
								WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[2].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
							}
						}
						else
						{
							count++;
							WriteFile(ModUtlVariables.gstrReportPath + "/..\\NotSentSMSLOG.txt", gridEXRow.Cells[2].Text.Trim(), gridEXRow.Cells[5].Text.Trim());
						}
					}
					else
					{
						numbers = (string[])Utils.CopyArray(numbers, new string[num2 + 1]);
						numbers[num2] = StrMobile;
						StrMobile = "";
						num2++;
						num = 0;
					}
				}
				if (num < 500)
				{
					numbers = (string[])Utils.CopyArray(numbers, new string[num2 + 1]);
					numbers[num2] = StrMobile;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			Array result = default(Array);
			return result;
		}
	}

	private void btnprint_Click(object sender, EventArgs e)
	{
		try
		{
			PrintReport();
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

	private void PrintReport()
	{
		try
		{
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
