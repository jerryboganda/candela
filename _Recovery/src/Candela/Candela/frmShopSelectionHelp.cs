using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShopSelectionHelp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPgSelection")]
	private TabPage _TabPgSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lstCity")]
	private uiListControl _lstCity;

	[AccessedThroughProperty("lstOwnerShop")]
	private uiListControl _lstOwnerShop;

	[AccessedThroughProperty("lstType")]
	private uiListControl _lstType;

	[AccessedThroughProperty("lstGroup")]
	private uiListControl _lstGroup;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("chkReplicatedShop")]
	private CheckBox _chkReplicatedShop;

	[AccessedThroughProperty("Panel7")]
	private Panel _Panel7;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("grdResult")]
	private GridEX _grdResult;

	[AccessedThroughProperty("grdResultBar")]
	private uiCtrlGridBar _grdResultBar;

	[AccessedThroughProperty("lstSettingType")]
	private uiListControl _lstSettingType;

	private string sql;

	private string SelectedCities;

	private string SelectedGroups;

	private string SelectedTypes;

	private string SelectedOwnerships;

	private bool Execute;

	private uiListControl _ShopList;

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPgSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSelection = value;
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
			_lstCity = value;
		}
	}

	internal virtual uiListControl lstOwnerShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstOwnerShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstOwnerShop = value;
		}
	}

	internal virtual uiListControl lstType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstType = value;
		}
	}

	internal virtual uiListControl lstGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstGroup = value;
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

	internal virtual CheckBox chkReplicatedShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkReplicatedShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkReplicatedShop = value;
		}
	}

	internal virtual Panel Panel7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel7 = value;
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExecute_Click;
			if (_btnExecute != null)
			{
				_btnExecute.Click -= value2;
			}
			_btnExecute = value;
			if (_btnExecute != null)
			{
				_btnExecute.Click += value2;
			}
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

	internal virtual GridEX grdResult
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

	internal virtual uiCtrlGridBar grdResultBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResultBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResultBar = value;
		}
	}

	internal virtual uiListControl lstSettingType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSettingType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSettingType = value;
		}
	}

	public uiListControl ShopList
	{
		set
		{
			_ShopList = value;
		}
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPgSelection = new System.Windows.Forms.TabPage();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.chkReplicatedShop = new System.Windows.Forms.CheckBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lstSettingType = new Candela.uiListControl();
		this.lstOwnerShop = new Candela.uiListControl();
		this.lstType = new Candela.uiListControl();
		this.lstGroup = new Candela.uiListControl();
		this.lstCity = new Candela.uiListControl();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.grdResultBar = new Candela.uiCtrlGridBar();
		this.grdResult = new Janus.Windows.GridEX.GridEX();
		this.Panel7 = new System.Windows.Forms.Panel();
		this.btnExecute = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.TabControl1.SuspendLayout();
		this.TabPgSelection.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdResult).BeginInit();
		this.Panel7.SuspendLayout();
		this.SuspendLayout();
		this.TabControl1.Controls.Add(this.TabPgSelection);
		this.TabControl1.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		System.Drawing.Point location = new System.Drawing.Point(2, 3);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		System.Drawing.Size size = new System.Drawing.Size(759, 324);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabPgSelection.Controls.Add(this.Panel2);
		this.TabPgSelection.Controls.Add(this.Panel1);
		System.Windows.Forms.TabPage tabPgSelection = this.TabPgSelection;
		location = new System.Drawing.Point(4, 22);
		tabPgSelection.Location = location;
		this.TabPgSelection.Name = "TabPgSelection";
		System.Windows.Forms.TabPage tabPgSelection2 = this.TabPgSelection;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPgSelection2.Padding = padding;
		System.Windows.Forms.TabPage tabPgSelection3 = this.TabPgSelection;
		size = new System.Drawing.Size(751, 298);
		tabPgSelection3.Size = size;
		this.TabPgSelection.TabIndex = 0;
		this.TabPgSelection.Text = "Selection";
		this.TabPgSelection.UseVisualStyleBackColor = true;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.chkReplicatedShop);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(6, 263);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(742, 31);
		panel2.Size = size;
		this.Panel2.TabIndex = 1;
		this.chkReplicatedShop.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkReplicatedShop;
		location = new System.Drawing.Point(4, 6);
		checkBox.Location = location;
		this.chkReplicatedShop.Name = "chkReplicatedShop";
		System.Windows.Forms.CheckBox checkBox2 = this.chkReplicatedShop;
		size = new System.Drawing.Size(105, 17);
		checkBox2.Size = size;
		this.chkReplicatedShop.TabIndex = 0;
		this.chkReplicatedShop.Text = "Replicated Shop";
		this.chkReplicatedShop.UseVisualStyleBackColor = true;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.lstSettingType);
		this.Panel1.Controls.Add(this.lstOwnerShop);
		this.Panel1.Controls.Add(this.lstType);
		this.Panel1.Controls.Add(this.lstGroup);
		this.Panel1.Controls.Add(this.lstCity);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(6, 6);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(742, 253);
		panel4.Size = size;
		this.Panel1.TabIndex = 0;
		this.lstSettingType.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSettingType.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSettingType.BackColor = System.Drawing.Color.Transparent;
		this.lstSettingType.disableWhenChecked = false;
		this.lstSettingType.HeadingLabelName = null;
		this.lstSettingType.HeadingText = "Setting Type";
		Candela.uiListControl obj = this.lstSettingType;
		location = new System.Drawing.Point(589, 3);
		obj.Location = location;
		this.lstSettingType.Name = "lstSettingType";
		this.lstSettingType.ShopOwnerID = null;
		this.lstSettingType.ShowAddNewButton = false;
		this.lstSettingType.ShowFilterButton = true;
		this.lstSettingType.ShowInverse = true;
		this.lstSettingType.ShowMagnifierButton = false;
		this.lstSettingType.ShowNoCheck = true;
		this.lstSettingType.ShowResetAllButton = false;
		this.lstSettingType.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstSettingType;
		size = new System.Drawing.Size(140, 245);
		obj2.Size = size;
		this.lstSettingType.TabIndex = 4;
		this.lstSettingType.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstOwnerShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstOwnerShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstOwnerShop.BackColor = System.Drawing.Color.Transparent;
		this.lstOwnerShop.disableWhenChecked = false;
		this.lstOwnerShop.HeadingLabelName = null;
		this.lstOwnerShop.HeadingText = "Owner Ship";
		Candela.uiListControl obj3 = this.lstOwnerShop;
		location = new System.Drawing.Point(442, 3);
		obj3.Location = location;
		this.lstOwnerShop.Name = "lstOwnerShop";
		this.lstOwnerShop.ShopOwnerID = null;
		this.lstOwnerShop.ShowAddNewButton = false;
		this.lstOwnerShop.ShowFilterButton = true;
		this.lstOwnerShop.ShowInverse = true;
		this.lstOwnerShop.ShowMagnifierButton = false;
		this.lstOwnerShop.ShowNoCheck = true;
		this.lstOwnerShop.ShowResetAllButton = false;
		this.lstOwnerShop.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstOwnerShop;
		size = new System.Drawing.Size(140, 245);
		obj4.Size = size;
		this.lstOwnerShop.TabIndex = 3;
		this.lstOwnerShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstType.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstType.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstType.BackColor = System.Drawing.Color.Transparent;
		this.lstType.disableWhenChecked = false;
		this.lstType.HeadingLabelName = null;
		this.lstType.HeadingText = "Region";
		Candela.uiListControl obj5 = this.lstType;
		location = new System.Drawing.Point(296, 3);
		obj5.Location = location;
		this.lstType.Name = "lstType";
		this.lstType.ShopOwnerID = null;
		this.lstType.ShowAddNewButton = false;
		this.lstType.ShowFilterButton = true;
		this.lstType.ShowInverse = true;
		this.lstType.ShowMagnifierButton = false;
		this.lstType.ShowNoCheck = true;
		this.lstType.ShowResetAllButton = false;
		this.lstType.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstType;
		size = new System.Drawing.Size(140, 245);
		obj6.Size = size;
		this.lstType.TabIndex = 2;
		this.lstType.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstGroup.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstGroup.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstGroup.BackColor = System.Drawing.Color.Transparent;
		this.lstGroup.disableWhenChecked = false;
		this.lstGroup.HeadingLabelName = null;
		this.lstGroup.HeadingText = "Group";
		Candela.uiListControl obj7 = this.lstGroup;
		location = new System.Drawing.Point(150, 3);
		obj7.Location = location;
		this.lstGroup.Name = "lstGroup";
		this.lstGroup.ShopOwnerID = null;
		this.lstGroup.ShowAddNewButton = false;
		this.lstGroup.ShowFilterButton = true;
		this.lstGroup.ShowInverse = true;
		this.lstGroup.ShowMagnifierButton = false;
		this.lstGroup.ShowNoCheck = true;
		this.lstGroup.ShowResetAllButton = false;
		this.lstGroup.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstGroup;
		size = new System.Drawing.Size(140, 245);
		obj8.Size = size;
		this.lstGroup.TabIndex = 1;
		this.lstGroup.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCity.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCity.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCity.BackColor = System.Drawing.Color.Transparent;
		this.lstCity.disableWhenChecked = false;
		this.lstCity.HeadingLabelName = null;
		this.lstCity.HeadingText = "City";
		Candela.uiListControl obj9 = this.lstCity;
		location = new System.Drawing.Point(4, 3);
		obj9.Location = location;
		this.lstCity.Name = "lstCity";
		this.lstCity.ShopOwnerID = null;
		this.lstCity.ShowAddNewButton = false;
		this.lstCity.ShowFilterButton = true;
		this.lstCity.ShowInverse = true;
		this.lstCity.ShowMagnifierButton = false;
		this.lstCity.ShowNoCheck = true;
		this.lstCity.ShowResetAllButton = false;
		this.lstCity.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstCity;
		size = new System.Drawing.Size(140, 245);
		obj10.Size = size;
		this.lstCity.TabIndex = 0;
		this.lstCity.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabPgResult.Controls.Add(this.grdResultBar);
		this.TabPgResult.Controls.Add(this.grdResult);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		padding = new System.Windows.Forms.Padding(3);
		tabPgResult2.Padding = padding;
		System.Windows.Forms.TabPage tabPgResult3 = this.TabPgResult;
		size = new System.Drawing.Size(751, 298);
		tabPgResult3.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar obj11 = this.grdResultBar;
		location = new System.Drawing.Point(3, 3);
		obj11.Location = location;
		this.grdResultBar.MyGrid = this.grdResult;
		this.grdResultBar.Name = "grdResultBar";
		Candela.uiCtrlGridBar obj12 = this.grdResultBar;
		size = new System.Drawing.Size(745, 25);
		obj12.Size = size;
		this.grdResultBar.TabIndex = 2;
		this.grdResult.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdResult.AlternatingColors = true;
		this.grdResult.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdResult;
		location = new System.Drawing.Point(4, 32);
		gridEX.Location = location;
		this.grdResult.Name = "grdResult";
		this.grdResult.RecordNavigator = true;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdResult;
		size = new System.Drawing.Size(741, 260);
		gridEX2.Size = size;
		this.grdResult.TabIndex = 1;
		this.grdResult.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.Panel7.BackColor = System.Drawing.SystemColors.Control;
		this.Panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel7.Controls.Add(this.btnExecute);
		this.Panel7.Controls.Add(this.btnExit);
		System.Windows.Forms.Panel panel5 = this.Panel7;
		location = new System.Drawing.Point(2, 329);
		panel5.Location = location;
		this.Panel7.Name = "Panel7";
		System.Windows.Forms.Panel panel6 = this.Panel7;
		size = new System.Drawing.Size(755, 55);
		panel6.Size = size;
		this.Panel7.TabIndex = 16;
		System.Windows.Forms.Button button = this.btnExecute;
		location = new System.Drawing.Point(3, 2);
		button.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button2 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExecute.TabIndex = 74;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.OK;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(702, 2);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 75;
		this.btnExit.Tag = "HideText";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(761, 390);
		this.ClientSize = size;
		this.Controls.Add(this.Panel7);
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShopSelectionHelp";
		this.Text = "Shop Selection Help";
		this.TabControl1.ResumeLayout(false);
		this.TabPgSelection.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdResult).EndInit();
		this.Panel7.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public frmShopSelectionHelp()
	{
		base.Load += frmShopSelectionHelp_Load;
		__ENCAddToList(this);
		Execute = false;
		InitializeComponent();
	}

	private void frmShopSelectionHelp_Load(object sender, EventArgs e)
	{
		try
		{
			FillAllListBoxesNCombos();
			SetButtonImages();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void FillAllListBoxesNCombos()
	{
		try
		{
			lstCity.ListItem.DisplayMember = "City Name";
			lstCity.ListItem.ValueMember = "City ID";
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()]).Copy();
			dataTable.Rows.RemoveAt(0);
			lstCity.ListItem.DataSource = dataTable;
			lstCity.DeSelect();
			lstGroup.ListItem.ValueMember = "Shop Group ID";
			lstGroup.ListItem.DisplayMember = "Group Name";
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopGroupList.ToString()]).Copy();
			lstGroup.ListItem.DataSource = dataTable;
			dataTable.Rows.RemoveAt(0);
			lstGroup.DeSelect();
			lstType.ListItem.ValueMember = "Shop Type ID";
			lstType.ListItem.DisplayMember = "Type Name";
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopTypeList.ToString()]).Copy();
			lstType.ListItem.DataSource = dataTable;
			dataTable.Rows.RemoveAt(0);
			lstType.DeSelect();
			sql = "select cboID,  " + global::Utility.Utility.gstrSystemLanguage + " as Name from cbotablecollection where CboTableName = 'cboShopOwnerShip'";
			lstOwnerShop.ListItem.DisplayMember = "Name";
			lstOwnerShop.ListItem.ValueMember = "cboID";
			lstOwnerShop.ListItem.DataSource = new DALReports().GetDataTable(sql);
			lstOwnerShop.DeSelect();
			lstSettingType.ListItem.DisplayMember = "Type Name";
			lstSettingType.ListItem.ValueMember = "Type ID";
			DataTable dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopSettingTypeList.ToString()]).Copy();
			dataTable2.Rows.RemoveAt(0);
			lstSettingType.ListItem.DataSource = dataTable2;
			lstSettingType.DeSelect();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ShowResult()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		try
		{
			Cursor = Cursors.WaitCursor;
			SelectedCities = "";
			string text = "";
			string text2 = "";
			string text3 = "";
			SelectedOwnerships = "";
			if (lstCity.ListItem.SelectedItems.Count > 0)
			{
				SelectedCities = lstCity.SelectedIDs;
			}
			if (lstGroup.ListItem.SelectedItems.Count > 0)
			{
				SelectedGroups = lstGroup.SelectedIDs;
			}
			if (lstType.ListItem.SelectedItems.Count > 0)
			{
				SelectedTypes = lstType.SelectedIDs;
			}
			if (lstOwnerShop.ListItem.SelectedItems.Count > 0)
			{
				SelectedOwnerships = lstOwnerShop.SelectedIDs;
			}
			if (lstSettingType.ListItem.SelectedItems.Count > 0)
			{
				text3 = lstSettingType.SelectedIDs;
			}
			if (Operators.CompareString(SelectedCities, "", TextCompare: false) != 0)
			{
				string text4 = ((!lstCity.uichkNot.Checked) ? " in " : " not in ");
				stringBuilder2.AppendLine(" city_id " + text4 + "(" + SelectedCities + ")");
			}
			if (Operators.CompareString(SelectedGroups, "", TextCompare: false) != 0)
			{
				string text4 = ((!lstGroup.uichkNot.Checked) ? " in " : " not in ");
				if (stringBuilder2.Length > 0)
				{
					stringBuilder2.AppendLine(" and tbldefshops.shop_group_id " + text4 + "(" + SelectedGroups + ")");
				}
				else
				{
					stringBuilder2.AppendLine("tbldefshops.shop_group_id " + text4 + "(" + SelectedGroups + ")");
				}
			}
			if (Operators.CompareString(SelectedTypes, "", TextCompare: false) != 0)
			{
				string text4 = ((!lstType.uichkNot.Checked) ? " in " : " not in ");
				if (stringBuilder2.Length == 0)
				{
					stringBuilder2.AppendLine(" shop_type " + text4 + "(" + SelectedTypes + ")");
				}
				else
				{
					stringBuilder2.AppendLine(" and shop_type " + text4 + "(" + SelectedTypes + ")");
				}
			}
			if (Operators.CompareString(SelectedOwnerships, "", TextCompare: false) != 0)
			{
				string text4 = ((!lstOwnerShop.uichkNot.Checked) ? " in " : " not in ");
				if (stringBuilder2.Length == 0)
				{
					stringBuilder2.AppendLine(" ownership " + text4 + "(" + SelectedOwnerships + ")");
				}
				else
				{
					stringBuilder2.AppendLine(" and ownership " + text4 + "(" + SelectedOwnerships + ")");
				}
			}
			if (Operators.CompareString(text3, "", TextCompare: false) != 0)
			{
				string text4 = ((!lstSettingType.uichkNot.Checked) ? " in " : " not in ");
				if (stringBuilder2.Length == 0)
				{
					stringBuilder2.AppendLine(" isnull(Setting_Type,0) " + text4 + "(" + text3 + ")");
				}
				else
				{
					stringBuilder2.AppendLine(" and isnull(Setting_Type,0) " + text4 + "(" + text3 + ")");
				}
			}
			if (chkReplicatedShop.Checked)
			{
				if (stringBuilder2.Length == 0)
				{
					stringBuilder2.AppendLine(" isreplecatedshop =1");
				}
				else
				{
					stringBuilder2.AppendLine(" and isreplecatedshop=1");
				}
			}
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)
			{
				stringBuilder.AppendLine("SELECT tblDefShops.shop_code as [Shop Code], tblDefShops.Shop_Name as [Shop Name] , '[' + tblDefShops.shop_code + '] ' + tblDefShops.Shop_Name AS Shop, tblDefShops.shop_id as [Shop ID], tblDefShops.ownership as [Owner Ship] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id ");
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)
			{
				stringBuilder.AppendLine("       SELECT   tblDefShops.shop_code as [Shop Code], tblDefShops.Shop_Name as [Shop Name] ,  '[' + tblDefShops.shop_code + ']   ' + tblDefShops.shop_name AS Shop, tblDefShops.shop_id as [Shop ID], tblDefShops.ownership as [Owner Ship]");
				stringBuilder.AppendLine(" FROM         tblDefShops INNER JOIN");
				stringBuilder.AppendLine("                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN");
				stringBuilder.AppendLine("                      tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id INNER JOIN");
				stringBuilder.AppendLine("                      tblSecurityGroup ON tblSecurityGroupShops.Group_Id = tblSecurityGroup.GROUP_ID");
				if (stringBuilder2.Length == 0)
				{
					stringBuilder2.AppendLine("   (tblSecurityGroup.GROUP_ID =");
					stringBuilder2.AppendLine("                          (SELECT     TblSecurityUser.group_id");
					stringBuilder2.AppendLine("                            From TblSecurityUser");
					stringBuilder2.AppendLine("                            WHERE      User_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "'))");
				}
				else
				{
					stringBuilder2.AppendLine(" And  (tblSecurityGroup.GROUP_ID =");
					stringBuilder2.AppendLine("                          (SELECT     TblSecurityUser.group_id");
					stringBuilder2.AppendLine("                            From TblSecurityUser");
					stringBuilder2.AppendLine("                            WHERE      User_id = '" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "'))");
				}
			}
			else
			{
				stringBuilder.AppendLine("SELECT tblDefShops.shop_code as [Shop Code], tblDefShops.Shop_Name as [Shop Name] , '[' + tblDefShops.shop_code + '] ' + tblDefShops.Shop_Name AS Shop, tblDefShops.shop_id as [Shop ID], tblDefShops.ownership as [Owner Ship] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id ");
			}
			sql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(stringBuilder.ToString() + " ", Interaction.IIf(stringBuilder2.Length > 0, "Where " + stringBuilder2.ToString(), "")), " ORDER BY tblDefShops.sort_order, '[' + tblDefShops.shop_code + '] ' + tblDefShops.Shop_Name"));
			DataTable dataTable = new DALReports().GetDataTable(sql);
			grdResult.DataSource = dataTable;
			grdResult.RetrieveStructure();
			ApplyGridSettings();
			Cursor = Cursors.Default;
			_ShopList.ListItem.DataSource = null;
			_ShopList.ListItem.DisplayMember = "Shop";
			_ShopList.ListItem.ValueMember = "Shop ID";
			if (Operators.CompareString(_ShopList.ShopOwnerID, string.Empty, TextCompare: false) != 0)
			{
				dataTable.TableName = "ABC";
				DataView defaultView = dataTable.DefaultView;
				defaultView.RowFilter = "[Owner Ship] = " + _ShopList.ShopOwnerID;
				_ShopList.ListItem.DataSource = defaultView;
			}
			else
			{
				_ShopList.ListItem.DataSource = dataTable;
			}
			SelectedCities = "";
			SelectedGroups = "";
			SelectedTypes = "";
			SelectedOwnerships = "";
			TabControl1.SelectedIndex = 1;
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
			sql = string.Empty;
			stringBuilder2 = null;
			stringBuilder = null;
		}
	}

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
			Execute = true;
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
		if (!Execute)
		{
			ShowResult();
		}
	}

	private void ApplyGridSettings()
	{
		try
		{
			grdResult.RootTable.Columns[3].FormatString = string.Empty;
			grdResult.RootTable.Columns[4].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdResult.Name, grdResult);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetButtonImages()
	{
		try
		{
			btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecute.ImageKey = "Eexecute";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
