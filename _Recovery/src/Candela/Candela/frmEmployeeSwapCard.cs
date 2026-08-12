using System;
using System.Collections;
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
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmEmployeeSwapCard : Form, IGeneral
{
	private enum EmployeeCard
	{
		code,
		User_name,
		Checked
	}

	private enum EnumEmployeeCard
	{
		code,
		User_name,
		EmployeeType,
		shopName,
		Checked
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSecurityUser")]
	private TabControl _TabSecurityUser;

	[AccessedThroughProperty("TabPgSecurityUser")]
	private TabPage _TabPgSecurityUser;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cboGroup")]
	private ComboBox _cboGroup;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("rdEmplo")]
	private RadioButton _rdEmplo;

	[AccessedThroughProperty("rdUser")]
	private RadioButton _rdUser;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabSecurityUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSecurityUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSecurityUser = value;
		}
	}

	internal virtual TabPage TabPgSecurityUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSecurityUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSecurityUser = value;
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

	internal virtual ComboBox cboGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboGroup_SelectedIndexChanged;
			if (_cboGroup != null)
			{
				_cboGroup.SelectedIndexChanged -= value2;
			}
			_cboGroup = value;
			if (_cboGroup != null)
			{
				_cboGroup.SelectedIndexChanged += value2;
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

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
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

	internal virtual RadioButton rdEmplo
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdEmplo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdEmplo_CheckedChanged;
			if (_rdEmplo != null)
			{
				_rdEmplo.CheckedChanged -= value2;
			}
			_rdEmplo = value;
			if (_rdEmplo != null)
			{
				_rdEmplo.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdUser
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdUser;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdUser_CheckedChanged;
			if (_rdUser != null)
			{
				_rdUser.CheckedChanged -= value2;
			}
			_rdUser = value;
			if (_rdUser != null)
			{
				_rdUser.CheckedChanged += value2;
			}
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

	[DebuggerNonUserCode]
	public frmEmployeeSwapCard()
	{
		base.KeyDown += frmEmployeeSwapCard_KeyDown;
		base.Load += frmEmployeeSwapCard_Load;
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
		this.TabSecurityUser = new System.Windows.Forms.TabControl();
		this.TabPgSecurityUser = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rdEmplo = new System.Windows.Forms.RadioButton();
		this.rdUser = new System.Windows.Forms.RadioButton();
		this.cboGroup = new System.Windows.Forms.ComboBox();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnPrint = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.TabSecurityUser.SuspendLayout();
		this.TabPgSecurityUser.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSecurityUser.Controls.Add(this.TabPgSecurityUser);
		System.Windows.Forms.TabControl tabSecurityUser = this.TabSecurityUser;
		System.Drawing.Point location = new System.Drawing.Point(0, 3);
		tabSecurityUser.Location = location;
		System.Windows.Forms.TabControl tabSecurityUser2 = this.TabSecurityUser;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSecurityUser2.Margin = margin;
		this.TabSecurityUser.Name = "TabSecurityUser";
		System.Windows.Forms.TabControl tabSecurityUser3 = this.TabSecurityUser;
		location = new System.Drawing.Point(0, 0);
		tabSecurityUser3.Padding = location;
		this.TabSecurityUser.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSecurityUser4 = this.TabSecurityUser;
		System.Drawing.Size size = new System.Drawing.Size(1028, 510);
		tabSecurityUser4.Size = size;
		this.TabSecurityUser.TabIndex = 2;
		this.TabPgSecurityUser.Controls.Add(this.GroupBox2);
		this.TabPgSecurityUser.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSecurityUser = this.TabPgSecurityUser;
		location = new System.Drawing.Point(4, 22);
		tabPgSecurityUser.Location = location;
		System.Windows.Forms.TabPage tabPgSecurityUser2 = this.TabPgSecurityUser;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSecurityUser2.Margin = margin;
		this.TabPgSecurityUser.Name = "TabPgSecurityUser";
		System.Windows.Forms.TabPage tabPgSecurityUser3 = this.TabPgSecurityUser;
		size = new System.Drawing.Size(1020, 484);
		tabPgSecurityUser3.Size = size;
		this.TabPgSecurityUser.TabIndex = 0;
		this.TabPgSecurityUser.Text = "Employee Swap Card";
		this.TabPgSecurityUser.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.lstShopInfo);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 107);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 374);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(771, 29);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 339);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 5;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 42);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(759, 326);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 11);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(761, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.rdEmplo);
		this.GroupBox1.Controls.Add(this.rdUser);
		this.GroupBox1.Controls.Add(this.cboGroup);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 106);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.rdEmplo.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdEmplo;
		location = new System.Drawing.Point(6, 42);
		radioButton.Location = location;
		this.rdEmplo.Name = "rdEmplo";
		System.Windows.Forms.RadioButton radioButton2 = this.rdEmplo;
		size = new System.Drawing.Size(76, 17);
		radioButton2.Size = size;
		this.rdEmplo.TabIndex = 3;
		this.rdEmplo.TabStop = true;
		this.rdEmplo.Text = "Employees";
		this.rdEmplo.UseVisualStyleBackColor = true;
		this.rdUser.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdUser;
		location = new System.Drawing.Point(6, 19);
		radioButton3.Location = location;
		this.rdUser.Name = "rdUser";
		System.Windows.Forms.RadioButton radioButton4 = this.rdUser;
		size = new System.Drawing.Size(52, 17);
		radioButton4.Size = size;
		this.rdUser.TabIndex = 2;
		this.rdUser.TabStop = true;
		this.rdUser.Text = "Users";
		this.rdUser.UseVisualStyleBackColor = true;
		this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboGroup;
		location = new System.Drawing.Point(114, 16);
		comboBox.Location = location;
		this.cboGroup.Name = "cboGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.cboGroup;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cboGroup.TabIndex = 1;
		this.cboGroup.Tag = "IsRequired";
		System.Windows.Forms.Button button = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button2 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 1;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button5.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button6 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button9.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button10 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button15.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button16 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button17.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button19.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button20 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnPrint;
		location = new System.Drawing.Point(619, 0);
		button21.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button22 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrint.TabIndex = 6;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnPrint);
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
		location = new System.Drawing.Point(4, 516);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 3;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSecurityUser);
		this.Name = "frmEmployeeSwapCard";
		this.Text = "Employee Swap Card";
		this.TabSecurityUser.ResumeLayout(false);
		this.TabPgSecurityUser.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RootTable.Columns.Count == 3)
			{
				grdAllRecords.AllowEdit = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Width = 200;
				grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[2].Caption = "";
				grdAllRecords.RootTable.Columns[2].EditType = EditType.CheckBox;
			}
			else
			{
				grdAllRecords.AllowEdit = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Width = 200;
				grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[4].Caption = "";
				grdAllRecords.RootTable.Columns[4].EditType = EditType.CheckBox;
				grdAllRecords.RootTable.Columns[3].Width = 200;
				grdAllRecords.RootTable.Columns[2].Width = 200;
				grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				btnPrint.Enabled = false;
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
			cboGroup.DataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString()]).Copy();
			cboGroup.DisplayMember = "Group Name";
			cboGroup.ValueMember = "Group ID";
			lstShopInfo.ConfigureControl();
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
			DataTable dataSource = ((!cboGroup.Enabled) ? new EmployeSwapCardDAL().GetAllEmployee(Condition) : new EmployeSwapCardDAL().GetAll(Condition));
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
			cboGroup.SelectedIndex = 0;
			btnSave.Enabled = false;
			btnNew.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnFirst.Enabled = false;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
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
		btnPrint.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnPrint.ImageKey = "Print";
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

	private void frmEmployeeSwapCard_KeyDown(object sender, KeyEventArgs e)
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
			else if ((e.Control & (e.KeyCode == Keys.P)) && btnPrint.Enabled)
			{
				btnPrint_Click(null, null);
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

	private void frmEmployeeSwapCard_Load(object sender, EventArgs e)
	{
		try
		{
			KeyPreview = true;
			rdUser.Checked = true;
			lstShopInfo.Enabled = false;
			lstShopInfo.btnInverse.Visible = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			SetButtonImages();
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

	private void cboGroup_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			string condition = "";
			grdAllRecords.DataSource = null;
			if (cboGroup.SelectedIndex > 0)
			{
				condition = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" AND Group_id=", cboGroup.SelectedValue), ""));
			}
			GetAllRecords(condition);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.UpdateData();
			grdAllRecords.Focus();
			DataTable dt = (DataTable)grdAllRecords.DataSource;
			int num = new EmployeSwapCardDAL().Insert(dt);
			if (num > 0)
			{
				Hashtable hashtable = new Hashtable();
				hashtable.Add("ReportPath", "\\Shop Activiites\\rptUserSwapCard.rpt");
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
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = "Print Swipe Card";
				rptViewer2.Show();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectUser"));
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
		Close();
	}

	private void rdEmplo_CheckedChanged(object sender, EventArgs e)
	{
		if (rdEmplo.Checked)
		{
			lstShopInfo.Enabled = true;
			lstShopInfo.SelectAll();
			string condition = "";
			grdAllRecords.DataSource = null;
			if (lstShopInfo.ListItem.SelectedIndex > 0)
			{
				condition = " AND tblDefShopEmployees.shop_id in (" + lstShopInfo.SelectedIDs + ")";
			}
			GetAllRecords(condition);
		}
		else
		{
			lstShopInfo.Enabled = false;
		}
	}

	private void rdUser_CheckedChanged(object sender, EventArgs e)
	{
		if (rdUser.Checked)
		{
			cboGroup.Enabled = true;
			GetAllRecords();
		}
		else
		{
			cboGroup.Enabled = false;
		}
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			string condition = "";
			grdAllRecords.DataSource = null;
			if ((lstShopInfo.SelectedIDs.Length > 0) & rdEmplo.Checked)
			{
				condition = " AND tblDefShopEmployees.shop_id in(" + lstShopInfo.SelectedIDs + ")";
			}
			GetAllRecords(condition);
			grdAllRecords.Focus();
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
