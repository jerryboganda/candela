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
public class frmCustomerTypeUpgradeExport : Form, IGeneral
{
	private enum EnumGridUpgrade
	{
		CustomerName,
		CustomerCode,
		TotalPoints,
		CurrentCustomerType,
		UpgradetoType,
		CustomerGroup,
		CardDuplicationPoints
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

	[AccessedThroughProperty("TabPgUpgrade")]
	private TabPage _TabPgUpgrade;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("BtnSearch")]
	private Button _BtnSearch;

	[AccessedThroughProperty("Chksms")]
	private CheckBox _Chksms;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

	[AccessedThroughProperty("btnUpgrade")]
	private Button _btnUpgrade;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("TabUpgrade")]
	private TabControl _TabUpgrade;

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

	public frmCustomerTypeUpgradeExport()
	{
		base.KeyDown += frmMemberTypeUpgradationUtility_KeyDown;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCustomerTypeUpgradeExport));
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
		this.TabPgUpgrade = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.BtnSearch = new System.Windows.Forms.Button();
		this.Chksms = new System.Windows.Forms.CheckBox();
		this.btnprint = new System.Windows.Forms.Button();
		this.btnUpgrade = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabUpgrade = new System.Windows.Forms.TabControl();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.TabPgUpgrade.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabUpgrade.SuspendLayout();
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
		this.TabPgUpgrade.Text = "Customer Type Upgrade Export";
		this.TabPgUpgrade.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.BtnSearch);
		this.GroupBox2.Controls.Add(this.Chksms);
		this.GroupBox2.Controls.Add(this.btnprint);
		this.GroupBox2.Controls.Add(this.btnUpgrade);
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
		location = new System.Drawing.Point(5, 33);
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
		location = new System.Drawing.Point(924, 429);
		chksms.Location = location;
		this.Chksms.Name = "Chksms";
		System.Windows.Forms.CheckBox chksms2 = this.Chksms;
		size = new System.Drawing.Size(77, 17);
		chksms2.Size = size;
		this.Chksms.TabIndex = 1;
		this.Chksms.Text = "Send SMS";
		this.Chksms.UseVisualStyleBackColor = true;
		this.Chksms.Visible = false;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button31 = this.btnprint;
		location = new System.Drawing.Point(883, 417);
		button31.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button32 = this.btnprint;
		size = new System.Drawing.Size(41, 39);
		button32.Size = size;
		this.btnprint.TabIndex = 0;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		this.btnprint.Visible = false;
		System.Windows.Forms.Button button33 = this.btnUpgrade;
		location = new System.Drawing.Point(2, 419);
		button33.Location = location;
		this.btnUpgrade.Name = "btnUpgrade";
		System.Windows.Forms.Button button34 = this.btnUpgrade;
		size = new System.Drawing.Size(235, 39);
		button34.Size = size;
		this.btnUpgrade.TabIndex = 2;
		this.btnUpgrade.Text = "Upgrade >>>>>>";
		this.btnUpgrade.UseVisualStyleBackColor = true;
		this.btnUpgrade.Visible = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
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
		this.TabUpgrade.AccessibleName = "Customer Type Upgrade Export";
		this.TabUpgrade.Controls.Add(this.TabPgUpgrade);
		System.Windows.Forms.TabControl tabUpgrade = this.TabUpgrade;
		location = new System.Drawing.Point(5, 4);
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 589);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabUpgrade);
		this.KeyPreview = true;
		this.Name = "frmCustomerTypeUpgradeExport";
		this.Text = "Customer Type Upgrade Export";
		this.Panel1.ResumeLayout(false);
		this.TabPgUpgrade.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabUpgrade.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].TextAlignment = TextAlignment.Near;
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Near;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Near;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Near;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Near;
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[6].Visible = false;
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
				memberTypeUpgradationUtility.ActivityLog.Source = "Customer Type Upgrade";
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
			string strSql = " Select [Customer Name],[Customer Code],[Total Points],[Current Customer Type] ,  case when [Total Points] >= maxpoints then maxTypeName else [Upgrade to Type] end as [Upgrade to Type],[Customer Group],CardDuplicationPoints from (SELECT  mi.member_name AS [Customer Name], RIGHT('000' + ds.ShopMembershipCode, 3) + '-' + RIGHT(  '000000' + CONVERT(varchar(6), mi.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2),  mi.card_duplicate_no), 2) AS [Customer Code],  ISNULL(earn.TotalEarnPoints, 0)  AS [Total Points],  mt.field_name AS [Current Customer Type], mt2.field_name AS [Upgrade to Type] ,gr.field_name as [Customer Group],  tblDefLoyaltyClubThershold.CardDuplicationPoints ,UpgradationPoints,maxUp.maxpoints,maxUp.maxtype,  mt3.field_name as maxTypeName FROM tblMemberInfo AS mi  INNER JOIN tblDefShops AS ds ON mi.shop_id = ds.shop_id  INNER JOIN tblDefMemberTypes AS mt ON mi.member_type_id = mt.member_type_id  INNER JOIN tblDefLoyaltyClubThershold ON mt.member_type_id = tblDefLoyaltyClubThershold.member_type_id  left outer join tblDefMembershipGroups gr on gr.group_id = mi.group_id  LEFT OUTER JOIN (SELECT Member_Id,  Member_Shop_Id,  ISNULL(SUM(earned_points),0) AS TotalEarnPoints  FROM tblMemberPointsEarnings AS E GROUP BY  Member_Id, Member_Shop_Id) AS earn ON mi.member_id = earn.Member_Id  AND mi.shop_id = earn.Member_Shop_Id LEFT OUTER JOIN (SELECT  member_id, Member_Shop_Id, ISNULL(SUM(Redeemed_points), 0) AS TotalRedeemPoints  FROM tblMemberPointsRedeemed AS E GROUP BY  member_id, Member_Shop_Id) AS redeem ON mi.member_id = redeem.member_id  AND mi.shop_id = redeem.Member_Shop_Id  INNER JOIN tbldefmembertypes mt2 ON tblDefLoyaltyClubThershold.upgradeToType = mt2.member_type_id  left join (select max (UpgradeToType) as maxtype,max(UpgradationPoints) as  maxpoints,CardDuplicationPoints from tblDefLoyaltyClubThershold  group by CardDuplicationPoints) as maxUp on maxUp.CardDuplicationPoints = tblDefLoyaltyClubThershold.CardDuplicationPoints INNER JOIN tbldefmembertypes mt3 ON maxUp.maxtype = mt3.member_type_id  WHERE (isnull(mi.family_code,'') = '0' OR mi.family_code <> '1')  GROUP BY mi.member_name, ds.ShopMembershipCode, mi.member_no, mi.card_duplicate_no, earn.TotalEarnPoints,  redeem.TotalRedeemPoints, mt.field_name, tblDefLoyaltyClubThershold.UpgradationPoints, mt2.field_name,  tblDefLoyaltyClubThershold.CardDuplicationPoints,maxUp.maxpoints,maxUp.maxtype, mt3.field_name ,gr.field_name  having ISNULL(earn.TotalEarnPoints, 0)  >=  tblDefLoyaltyClubThershold.UpgradationPoints ) as ft; ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			string empty = string.Empty;
			foreach (DataRow row in dataTable.Rows)
			{
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select  Top 1 tblDefMemberTypes.field_name   as [Upgrade To] from tblDefLoyaltyClubThershold   Inner join tblDefMemberTypes on  tblDefLoyaltyClubThershold.UpgradeToType=tblDefMemberTypes.member_type_id  where tblDefLoyaltyClubThershold.CardDuplicationPoints=", row["CardDuplicationPoints"]), "   And "), row["Total Points"]), ">=tblDefLoyaltyClubThershold.UpgradationPoints order by tblDefLoyaltyClubThershold.UpgradationPoints desc"));
				empty = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
				row["Upgrade to Type"] = empty;
			}
			grdAllRecords.DataSource = dataTable;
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
			if (Conversions.ToBoolean(new MemberTypeUpgradationUtilityDAL().UpgradeCardTypes(mobjModel)) && Chksms.Checked)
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

	public void BuildMobile()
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
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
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
					if (num == 500)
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
