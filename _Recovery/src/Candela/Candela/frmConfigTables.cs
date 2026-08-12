using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmConfigTables : Form, IGeneral
{
	private enum EnumGridGroups
	{
		GroupId,
		GroupName,
		GroupCode,
		IsActive,
		SortOrder
	}

	private enum EnumGridTables
	{
		TableId,
		GroupId,
		TableName,
		TableCode,
		NoOfPersons,
		IsActive,
		SortOrder
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabConfig")]
	private TabControl _TabConfig;

	[AccessedThroughProperty("TabPgGroups")]
	private TabPage _TabPgGroups;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBarGroup")]
	private uiCtrlGridBar _UiCtrlGridBarGroup;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("txtGroupSort")]
	private TextBox _txtGroupSort;

	[AccessedThroughProperty("txtGroupName")]
	private TextBox _txtGroupName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("TabPgTables")]
	private TabPage _TabPgTables;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("UiCtrlGridBarTables")]
	private uiCtrlGridBar _UiCtrlGridBarTables;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtTableSort")]
	private TextBox _txtTableSort;

	[AccessedThroughProperty("txtTableName")]
	private TextBox _txtTableName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbGroups")]
	private ComboBox _cmbGroups;

	[AccessedThroughProperty("lblGroupCode")]
	private Label _lblGroupCode;

	[AccessedThroughProperty("txtGroupCode")]
	private TextBox _txtGroupCode;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtTableCode")]
	private TextBox _txtTableCode;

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

	[AccessedThroughProperty("chkActiveGroup")]
	private CheckBox _chkActiveGroup;

	[AccessedThroughProperty("chkActiveTable")]
	private CheckBox _chkActiveTable;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("grdGroup")]
	private GridEX _grdGroup;

	[AccessedThroughProperty("grdTables")]
	private GridEX _grdTables;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtNofPersons")]
	private TextBox _txtNofPersons;

	private NameValueCollection mobjControlList;

	private ConfigTables objTablesModel;

	private ConfigTableGroups objGroupsModel;

	private int intPkId;

	internal virtual TabControl TabConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabConfig_SelectedIndexChanged;
			if (_TabConfig != null)
			{
				_TabConfig.SelectedIndexChanged -= value2;
			}
			_TabConfig = value;
			if (_TabConfig != null)
			{
				_TabConfig.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgGroups = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBarGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBarGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBarGroup = value;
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

	internal virtual TextBox txtGroupSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGroupSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGroupSort = value;
		}
	}

	internal virtual TextBox txtGroupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGroupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGroupName = value;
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

	internal virtual TabPage TabPgTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgTables = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBarTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBarTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBarTables = value;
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

	internal virtual TextBox txtTableSort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTableSort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTableSort = value;
		}
	}

	internal virtual TextBox txtTableName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTableName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTableName = value;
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

	internal virtual ComboBox cmbGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbGroups_SelectedIndexChanged;
			if (_cmbGroups != null)
			{
				_cmbGroups.SelectedIndexChanged -= value2;
			}
			_cmbGroups = value;
			if (_cmbGroups != null)
			{
				_cmbGroups.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblGroupCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroupCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroupCode = value;
		}
	}

	internal virtual TextBox txtGroupCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGroupCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGroupCode = value;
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

	internal virtual TextBox txtTableCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTableCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTableCode = value;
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

	internal virtual CheckBox chkActiveGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActiveGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkActiveGroup = value;
		}
	}

	internal virtual CheckBox chkActiveTable
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActiveTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkActiveTable = value;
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

	internal virtual GridEX grdGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdGroup = value;
		}
	}

	internal virtual GridEX grdTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdTables = value;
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

	internal virtual TextBox txtNofPersons
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNofPersons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtNofPersons_KeyPress;
			if (_txtNofPersons != null)
			{
				_txtNofPersons.KeyPress -= value2;
			}
			_txtNofPersons = value;
			if (_txtNofPersons != null)
			{
				_txtNofPersons.KeyPress += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmConfigTables()
	{
		base.Activated += frmConfigTables_Activated;
		base.KeyDown += frmConfigTables_KeyDown;
		base.Load += frmConfigTables_Load;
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
		this.TabConfig = new System.Windows.Forms.TabControl();
		this.TabPgGroups = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdGroup = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.chkActiveGroup = new System.Windows.Forms.CheckBox();
		this.lblGroupCode = new System.Windows.Forms.Label();
		this.txtGroupCode = new System.Windows.Forms.TextBox();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.txtGroupSort = new System.Windows.Forms.TextBox();
		this.txtGroupName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.TabPgTables = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.grdTables = new Janus.Windows.GridEX.GridEX();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtNofPersons = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.chkActiveTable = new System.Windows.Forms.CheckBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtTableCode = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbGroups = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtTableSort = new System.Windows.Forms.TextBox();
		this.txtTableName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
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
		this.UiCtrlGridBarGroup = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBarTables = new Candela.uiCtrlGridBar();
		this.TabConfig.SuspendLayout();
		this.TabPgGroups.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdGroup).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPgTables.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdTables).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabConfig.Controls.Add(this.TabPgGroups);
		this.TabConfig.Controls.Add(this.TabPgTables);
		System.Windows.Forms.TabControl tabConfig = this.TabConfig;
		System.Drawing.Point location = new System.Drawing.Point(1, 0);
		tabConfig.Location = location;
		System.Windows.Forms.TabControl tabConfig2 = this.TabConfig;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabConfig2.Margin = margin;
		this.TabConfig.Name = "TabConfig";
		System.Windows.Forms.TabControl tabConfig3 = this.TabConfig;
		location = new System.Drawing.Point(0, 0);
		tabConfig3.Padding = location;
		this.TabConfig.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabConfig4 = this.TabConfig;
		System.Drawing.Size size = new System.Drawing.Size(1028, 534);
		tabConfig4.Size = size;
		this.TabConfig.TabIndex = 1;
		this.TabPgGroups.Controls.Add(this.GroupBox2);
		this.TabPgGroups.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgGroups = this.TabPgGroups;
		location = new System.Drawing.Point(4, 22);
		tabPgGroups.Location = location;
		System.Windows.Forms.TabPage tabPgGroups2 = this.TabPgGroups;
		margin = new System.Windows.Forms.Padding(0);
		tabPgGroups2.Margin = margin;
		this.TabPgGroups.Name = "TabPgGroups";
		System.Windows.Forms.TabPage tabPgGroups3 = this.TabPgGroups;
		size = new System.Drawing.Size(1020, 508);
		tabPgGroups3.Size = size;
		this.TabPgGroups.TabIndex = 0;
		this.TabPgGroups.Text = "Groups";
		this.TabPgGroups.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdGroup);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBarGroup);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(0, 235);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1016, 270);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdGroup.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdGroup.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdGroup.GroupByBoxVisible = false;
		this.grdGroup.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdGroup;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdGroup.Name = "grdGroup";
		this.grdGroup.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdGroup;
		size = new System.Drawing.Size(990, 230);
		gridEX2.Size = size;
		this.grdGroup.TabIndex = 5;
		this.grdGroup.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdGroup.Tag = "";
		this.grdGroup.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.chkActiveGroup);
		this.GroupBox1.Controls.Add(this.lblGroupCode);
		this.GroupBox1.Controls.Add(this.txtGroupCode);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.txtGroupSort);
		this.GroupBox1.Controls.Add(this.txtGroupName);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(0, 0);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1017, 234);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(7, 103);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.Label5.TabIndex = 10;
		this.Label5.Text = "Is Active";
		this.chkActiveGroup.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkActiveGroup.Checked = true;
		this.chkActiveGroup.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkActiveGroup;
		location = new System.Drawing.Point(114, 103);
		checkBox.Location = location;
		this.chkActiveGroup.Name = "chkActiveGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkActiveGroup;
		size = new System.Drawing.Size(14, 17);
		checkBox2.Size = size;
		this.chkActiveGroup.TabIndex = 3;
		this.chkActiveGroup.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblGroupCode;
		location = new System.Drawing.Point(7, 47);
		label3.Location = location;
		this.lblGroupCode.Name = "lblGroupCode";
		System.Windows.Forms.Label label4 = this.lblGroupCode;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblGroupCode.TabIndex = 9;
		this.lblGroupCode.Text = "Code";
		System.Windows.Forms.TextBox textBox = this.txtGroupCode;
		location = new System.Drawing.Point(114, 47);
		textBox.Location = location;
		this.txtGroupCode.MaxLength = 50;
		this.txtGroupCode.Name = "txtGroupCode";
		System.Windows.Forms.TextBox textBox2 = this.txtGroupCode;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtGroupCode.TabIndex = 1;
		this.txtGroupCode.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.lblSortOrder;
		location = new System.Drawing.Point(7, 75);
		label5.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label6 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblSortOrder.TabIndex = 7;
		this.lblSortOrder.Text = "Sort Order";
		System.Windows.Forms.TextBox textBox3 = this.txtGroupSort;
		location = new System.Drawing.Point(114, 75);
		textBox3.Location = location;
		this.txtGroupSort.MaxLength = 5;
		this.txtGroupSort.Name = "txtGroupSort";
		System.Windows.Forms.TextBox textBox4 = this.txtGroupSort;
		size = new System.Drawing.Size(103, 20);
		textBox4.Size = size;
		this.txtGroupSort.TabIndex = 2;
		this.txtGroupSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox5 = this.txtGroupName;
		location = new System.Drawing.Point(114, 19);
		textBox5.Location = location;
		this.txtGroupName.MaxLength = 50;
		this.txtGroupName.Name = "txtGroupName";
		System.Windows.Forms.TextBox textBox6 = this.txtGroupName;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtGroupName.TabIndex = 0;
		this.txtGroupName.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.lblName;
		location = new System.Drawing.Point(7, 19);
		label7.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label8 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Name";
		this.TabPgTables.Controls.Add(this.GroupBox4);
		this.TabPgTables.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgTables = this.TabPgTables;
		location = new System.Drawing.Point(4, 22);
		tabPgTables.Location = location;
		this.TabPgTables.Name = "TabPgTables";
		System.Windows.Forms.TabPage tabPgTables2 = this.TabPgTables;
		size = new System.Drawing.Size(1020, 508);
		tabPgTables2.Size = size;
		this.TabPgTables.TabIndex = 1;
		this.TabPgTables.Text = "Tables";
		this.TabPgTables.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.grdTables);
		this.GroupBox4.Controls.Add(this.UiCtrlGridBarTables);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(0, 235);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(1016, 270);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 10;
		this.GroupBox4.TabStop = false;
		this.grdTables.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdTables.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdTables.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdTables.GroupByBoxVisible = false;
		this.grdTables.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdTables;
		location = new System.Drawing.Point(6, 40);
		gridEX3.Location = location;
		this.grdTables.Name = "grdTables";
		this.grdTables.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdTables;
		size = new System.Drawing.Size(990, 230);
		gridEX4.Size = size;
		this.grdTables.TabIndex = 6;
		this.grdTables.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdTables.Tag = "";
		this.grdTables.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox3.Controls.Add(this.Label7);
		this.GroupBox3.Controls.Add(this.txtNofPersons);
		this.GroupBox3.Controls.Add(this.Label6);
		this.GroupBox3.Controls.Add(this.chkActiveTable);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.txtTableCode);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.cmbGroups);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.txtTableSort);
		this.GroupBox3.Controls.Add(this.txtTableName);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(0, 0);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(1020, 234);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(5, 104);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.Label7.TabIndex = 14;
		this.Label7.Text = "No. of Persons";
		System.Windows.Forms.TextBox textBox7 = this.txtNofPersons;
		location = new System.Drawing.Point(113, 102);
		textBox7.Location = location;
		this.txtNofPersons.MaxLength = 5;
		this.txtNofPersons.Name = "txtNofPersons";
		System.Windows.Forms.TextBox textBox8 = this.txtNofPersons;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtNofPersons.TabIndex = 13;
		this.txtNofPersons.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(7, 158);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.Label6.TabIndex = 12;
		this.Label6.Text = "Is Active";
		this.chkActiveTable.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkActiveTable.Checked = true;
		this.chkActiveTable.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.chkActiveTable;
		location = new System.Drawing.Point(114, 158);
		checkBox3.Location = location;
		this.chkActiveTable.Name = "chkActiveTable";
		System.Windows.Forms.CheckBox checkBox4 = this.chkActiveTable;
		size = new System.Drawing.Size(14, 17);
		checkBox4.Size = size;
		this.chkActiveTable.TabIndex = 5;
		this.chkActiveTable.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(6, 74);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.Label4.TabIndex = 11;
		this.Label4.Text = "Code";
		System.Windows.Forms.TextBox textBox9 = this.txtTableCode;
		location = new System.Drawing.Point(113, 74);
		textBox9.Location = location;
		this.txtTableCode.MaxLength = 50;
		this.txtTableCode.Name = "txtTableCode";
		System.Windows.Forms.TextBox textBox10 = this.txtTableCode;
		size = new System.Drawing.Size(212, 20);
		textBox10.Size = size;
		this.txtTableCode.TabIndex = 3;
		this.txtTableCode.Tag = "IsRequired";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(7, 19);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(36, 13);
		label16.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "Group";
		this.cmbGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGroups.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbGroups;
		location = new System.Drawing.Point(114, 19);
		comboBox.Location = location;
		this.cmbGroups.Name = "cmbGroups";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbGroups;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cmbGroups.TabIndex = 1;
		this.cmbGroups.Tag = "IsRequired";
		System.Windows.Forms.Label label17 = this.Label1;
		location = new System.Drawing.Point(7, 130);
		label17.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label18 = this.Label1;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.Label1.TabIndex = 7;
		this.Label1.Text = "Sort Order";
		System.Windows.Forms.TextBox textBox11 = this.txtTableSort;
		location = new System.Drawing.Point(114, 130);
		textBox11.Location = location;
		this.txtTableSort.MaxLength = 5;
		this.txtTableSort.Name = "txtTableSort";
		System.Windows.Forms.TextBox textBox12 = this.txtTableSort;
		size = new System.Drawing.Size(103, 20);
		textBox12.Size = size;
		this.txtTableSort.TabIndex = 4;
		this.txtTableSort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox13 = this.txtTableName;
		location = new System.Drawing.Point(114, 47);
		textBox13.Location = location;
		this.txtTableName.MaxLength = 50;
		this.txtTableName.Name = "txtTableName";
		System.Windows.Forms.TextBox textBox14 = this.txtTableName;
		size = new System.Drawing.Size(212, 20);
		textBox14.Size = size;
		this.txtTableName.TabIndex = 2;
		this.txtTableName.Tag = "IsRequired";
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(7, 47);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(100, 15);
		label20.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Name";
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
		location = new System.Drawing.Point(0, 534);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1029, 50);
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
		Candela.uiCtrlGridBar uiCtrlGridBarGroup = this.UiCtrlGridBarGroup;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBarGroup.Location = location;
		this.UiCtrlGridBarGroup.MyGrid = this.grdGroup;
		this.UiCtrlGridBarGroup.Name = "UiCtrlGridBarGroup";
		Candela.uiCtrlGridBar uiCtrlGridBarGroup2 = this.UiCtrlGridBarGroup;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBarGroup2.Size = size;
		this.UiCtrlGridBarGroup.TabIndex = 3;
		this.UiCtrlGridBarGroup.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBarTables = this.UiCtrlGridBarTables;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBarTables.Location = location;
		this.UiCtrlGridBarTables.MyGrid = this.grdTables;
		this.UiCtrlGridBarTables.Name = "UiCtrlGridBarTables";
		Candela.uiCtrlGridBar uiCtrlGridBarTables2 = this.UiCtrlGridBarTables;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBarTables2.Size = size;
		this.UiCtrlGridBarTables.TabIndex = 3;
		this.UiCtrlGridBarTables.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 584);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabConfig);
		this.KeyPreview = true;
		this.Name = "frmConfigTables";
		this.Text = "Configure Groups and Tables";
		this.TabConfig.ResumeLayout(false);
		this.TabPgGroups.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdGroup).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgTables.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdTables).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (TabConfig.SelectedTab == TabPgGroups)
			{
				grdGroup.RootTable.Columns[0].Visible = false;
				grdGroup.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdGroup", grdGroup);
			}
			else if (TabConfig.SelectedTab == TabPgTables)
			{
				grdTables.RootTable.Columns[0].Visible = false;
				grdTables.RootTable.Columns[1].Visible = false;
				grdTables.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdTables", grdTables);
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
				if (TabConfig.SelectedTab == TabPgGroups)
				{
					grdGroup.Enabled = false;
				}
				else if (TabConfig.SelectedTab == TabPgTables)
				{
					grdTables.Enabled = false;
				}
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
				if (TabConfig.SelectedTab == TabPgGroups)
				{
					grdGroup.Enabled = false;
				}
				else if (TabConfig.SelectedTab == TabPgTables)
				{
					grdTables.Enabled = false;
				}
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
				if (TabConfig.SelectedTab == TabPgGroups)
				{
					grdGroup.Enabled = true;
					grdGroup.Focus();
				}
				else if (TabConfig.SelectedTab == TabPgTables)
				{
					grdTables.Enabled = true;
					grdTables.Focus();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				if (TabConfig.SelectedTab == TabPgGroups)
				{
					grdGroup.Enabled = true;
					grdGroup.Focus();
				}
				else if (TabConfig.SelectedTab == TabPgTables)
				{
					grdTables.Enabled = true;
					grdTables.Focus();
				}
			}
			if (mobjControlList["btnExport"] == null)
			{
				if (TabConfig.SelectedTab == TabPgGroups)
				{
					UiCtrlGridBarGroup.btnExport.Enabled = false;
					UiCtrlGridBarGroup.btnCSV.Enabled = false;
				}
				else if (TabConfig.SelectedTab == TabPgTables)
				{
					UiCtrlGridBarTables.btnExport.Enabled = false;
					UiCtrlGridBarTables.btnCSV.Enabled = false;
				}
			}
			if (mobjControlList["btnPrint"] == null)
			{
				if (TabConfig.SelectedTab == TabPgGroups)
				{
					UiCtrlGridBarGroup.btnPrint.Enabled = false;
				}
				else if (TabConfig.SelectedTab == TabPgTables)
				{
					UiCtrlGridBarTables.btnPrint.Enabled = false;
				}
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
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes)
					{
						if (TabConfig.SelectedTab == TabPgGroups)
						{
							if (new ConfigTableGroupsDAL().Delete(objGroupsModel))
							{
								int num = grdGroup.Row;
								GetAllRecords();
								grdAllRecords_SelectionChanged(null, null);
								if (num > grdGroup.RowCount - 1)
								{
									num = grdGroup.RowCount - 1;
								}
								if (num >= 0)
								{
									grdGroup.Row = num;
								}
							}
						}
						else if (TabConfig.SelectedTab == TabPgTables && new ConfigTablesDAL().Delete(objTablesModel))
						{
							int num2 = grdTables.Row;
							GetAllRecords();
							grdAllRecords_SelectionChanged(null, null);
							if (num2 > grdTables.RowCount - 1)
							{
								num2 = grdTables.RowCount - 1;
							}
							if (num2 >= 0)
							{
								grdTables.Row = num2;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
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
			DataTable all = new ConfigTableGroupsDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["GroupId"] = 0;
			dataRow["GroupName"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbGroups.DisplayMember = "GroupName";
			cmbGroups.ValueMember = "GroupId";
			cmbGroups.DataSource = all;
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
			if (TabConfig.SelectedTab == TabPgGroups)
			{
				objGroupsModel = new ConfigTableGroups();
				ConfigTableGroups configTableGroups = objGroupsModel;
				configTableGroups.GroupId = intPkId;
				configTableGroups.GroupCode = txtGroupCode.Text.Trim();
				configTableGroups.GroupName = txtGroupName.Text.Trim();
				configTableGroups.SortOrder = Conversions.ToInteger(txtGroupSort.Text.Trim());
				configTableGroups.IsActive = chkActiveGroup.CheckState != CheckState.Unchecked;
				configTableGroups = null;
			}
			else if (TabConfig.SelectedTab == TabPgTables)
			{
				objTablesModel = new ConfigTables();
				ConfigTables configTables = objTablesModel;
				configTables.TableId = intPkId;
				configTables.TableCode = txtTableCode.Text.Trim();
				configTables.TableName = txtTableName.Text.Trim();
				configTables.NoOfPersons = checked((int)Math.Round(Conversion.Val(txtNofPersons.Text.Trim())));
				configTables.TableGroupId = Conversions.ToInteger(cmbGroups.SelectedValue);
				configTables.SortOrder = Conversions.ToInteger(txtTableSort.Text.Trim());
				configTables.IsActive = chkActiveTable.CheckState != CheckState.Unchecked;
				configTables = null;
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
		DataTable dataTable = new DataTable();
		try
		{
			if (TabConfig.SelectedTab == TabPgGroups)
			{
				dataTable = new ConfigTableGroupsDAL().GetAll();
				grdGroup.ClearStructure();
				grdGroup.DataSource = dataTable;
				grdGroup.RetrieveStructure();
			}
			else if (TabConfig.SelectedTab == TabPgTables)
			{
				dataTable = new ConfigTablesDAL().GetAll();
				DataView dataView = new DataView();
				dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[TableGroupId] = " + Conversions.ToString(Conversions.ToInteger(cmbGroups.SelectedValue)));
				grdTables.ClearStructure();
				grdTables.DataSource = dataView.ToTable();
				grdTables.RetrieveStructure();
			}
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result;
		try
		{
			if (TabConfig.SelectedTab == TabPgGroups)
			{
				if (!((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
				{
					goto IL_0308;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGroupName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtGroupName.Focus();
					result = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGroupCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtGroupCode.Focus();
					result = false;
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGroupSort.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						txtGroupSort.Text = Conversions.ToString(0);
						goto IL_0308;
					}
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGroupSort.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtGroupSort.Text.Trim())))
					{
						goto IL_0308;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
					txtGroupSort.Focus();
					result = false;
				}
			}
			else
			{
				if (TabConfig.SelectedTab != TabPgTables || !((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)))
				{
					goto IL_0308;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbGroups.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
					cmbGroups.Focus();
					result = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTableName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtTableName.Focus();
					result = false;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTableCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtTableCode.Focus();
					result = false;
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTableSort.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						txtTableSort.Text = Conversions.ToString(0);
						goto IL_0308;
					}
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTableSort.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtTableSort.Text.Trim())))
					{
						goto IL_0308;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
					txtTableSort.Focus();
					result = false;
				}
			}
			goto end_IL_0002;
			IL_0308:
			FillModel();
			if (TabConfig.SelectedTab == TabPgGroups)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0)
				{
					new ConfigTableGroupsDAL().IsValidateForSave(objGroupsModel);
					goto IL_03bf;
				}
				result = new ConfigTableGroupsDAL().IsValidateForDelete(objGroupsModel);
			}
			else
			{
				if (TabConfig.SelectedTab != TabPgTables)
				{
					goto IL_03bf;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0)
				{
					new ConfigTablesDAL().IsValidateForSave(objTablesModel);
					goto IL_03bf;
				}
				result = new ConfigTablesDAL().IsValidateForDelete(objTablesModel);
			}
			goto end_IL_0002;
			IL_03bf:
			result = true;
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (TabConfig.SelectedTab == TabPgGroups)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtGroupName.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtGroupCode.Focus();
				}
				else
				{
					txtGroupName.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
			}
			else if (TabConfig.SelectedTab == TabPgTables)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtTableName.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					txtTableCode.Focus();
				}
				else
				{
					txtTableName.Focus();
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
			}
			result = false;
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
			if (TabConfig.SelectedTab == TabPgGroups)
			{
				txtGroupCode.Text = string.Empty;
				txtGroupName.Text = string.Empty;
				txtGroupSort.Text = string.Empty;
				chkActiveGroup.CheckState = CheckState.Checked;
			}
			else if (TabConfig.SelectedTab == TabPgTables)
			{
				txtTableCode.Text = string.Empty;
				txtTableName.Text = string.Empty;
				txtTableSort.Text = string.Empty;
				chkActiveTable.CheckState = CheckState.Checked;
				txtNofPersons.Text = "";
			}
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
		checked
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
						if (TabConfig.SelectedTab == TabPgGroups)
						{
							if (new ConfigTableGroupsDAL().Add(objGroupsModel))
							{
								GetAllRecords();
								short num = (short)(grdGroup.RowCount - 1);
								short num2 = 0;
								while (true)
								{
									short num3 = num2;
									short num4 = num;
									if (num3 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdGroup.GetRow(num2).Cells[0].Value, objGroupsModel.GroupId, TextCompare: false))
									{
										grdGroup.Row = num2;
										break;
									}
									num2 = (short)unchecked(num2 + 1);
								}
								grdAllRecords_SelectionChanged(null, null);
								ReSetControls();
							}
						}
						else if (TabConfig.SelectedTab == TabPgTables && new ConfigTablesDAL().Add(objTablesModel))
						{
							GetAllRecords();
							short num5 = (short)(grdTables.RowCount - 1);
							short num6 = 0;
							while (true)
							{
								short num7 = num6;
								short num4 = num5;
								if (num7 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdTables.GetRow(num6).Cells[0].Value, objTablesModel.TableId, TextCompare: false))
								{
									grdTables.Row = num6;
									break;
								}
								num6 = (short)unchecked(num6 + 1);
							}
							grdAllRecords_SelectionChanged(null, null);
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
			bool result = default(bool);
			return result;
		}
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						if (TabConfig.SelectedTab == TabPgGroups)
						{
							if (new ConfigTableGroupsDAL().Update(objGroupsModel))
							{
								GetAllRecords();
								short num = (short)(grdGroup.RowCount - 1);
								short num2 = 0;
								while (true)
								{
									short num3 = num2;
									short num4 = num;
									if (num3 > num4)
									{
										break;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdGroup.GetRow(num2).Cells[0].Value, objGroupsModel.GroupId, TextCompare: false))
									{
										grdGroup.Row = num2;
										break;
									}
									num2 = (short)unchecked(num2 + 1);
								}
								grdAllRecords_SelectionChanged(null, null);
								ReSetControls();
							}
						}
						else if (TabConfig.SelectedTab == TabPgTables && new ConfigTablesDAL().Update(objTablesModel))
						{
							GetAllRecords();
							short num5 = (short)(grdTables.RowCount - 1);
							short num6 = 0;
							while (true)
							{
								short num7 = num6;
								short num4 = num5;
								if (num7 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdTables.GetRow(num6).Cells[0].Value, objTablesModel.TableId, TextCompare: false))
								{
									grdTables.Row = num6;
									break;
								}
								num6 = (short)unchecked(num6 + 1);
							}
							grdAllRecords_SelectionChanged(null, null);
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
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmConfigTables_Activated(object sender, EventArgs e)
	{
		grdGroup.SelectionChanged += grdAllRecords_SelectionChanged;
		grdTables.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void frmConfigTables_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmConfigTables_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (TabConfig.SelectedTab == TabPgGroups)
				{
					if (((DataTable)grdGroup.DataSource).Rows.Count == 0)
					{
						ReSetControls();
						return;
					}
					if (grdGroup.GetRow() == null)
					{
						return;
					}
					if (grdGroup.GetRow().RowType == RowType.TotalRow)
					{
						grdGroup.Row -= 1;
						return;
					}
					if (grdGroup.GetRow().RowType != RowType.FilterRow)
					{
						intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdGroup.GetValue(0).ToString()), 0, Convert.ToInt32(grdGroup.GetValue(0).ToString())));
						txtGroupName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdGroup.GetValue(1).ToString()), " ", grdGroup.GetValue(1).ToString()));
						txtGroupCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdGroup.GetValue(2).ToString()), " ", grdGroup.GetValue(2).ToString()));
						txtGroupSort.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdGroup.GetValue(4).ToString()), " ", grdGroup.GetValue(4).ToString()));
						chkActiveGroup.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdGroup.GetValue(3).ToString()), false, Convert.ToBoolean(grdGroup.GetValue(3).ToString())));
					}
				}
				else if (TabConfig.SelectedTab == TabPgTables)
				{
					if (((DataTable)grdTables.DataSource).Rows.Count == 0)
					{
						ReSetControls();
						return;
					}
					if (grdTables.GetRow() == null)
					{
						return;
					}
					if (grdTables.GetRow().RowType == RowType.TotalRow)
					{
						grdTables.Row -= 1;
						return;
					}
					if (grdTables.GetRow().RowType != RowType.FilterRow)
					{
						intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdTables.GetValue(0).ToString()), 0, Convert.ToInt32(grdTables.GetValue(0).ToString())));
						cmbGroups.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdTables.GetValue(1).ToString()), " ", grdTables.GetValue(1).ToString()));
						txtTableName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdTables.GetValue(2).ToString()), " ", grdTables.GetValue(2).ToString()));
						txtNofPersons.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdTables.GetValue(4).ToString()), " ", grdTables.GetValue(4).ToString()));
						txtTableCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdTables.GetValue(3).ToString()), " ", grdTables.GetValue(3).ToString()));
						txtTableSort.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdTables.GetValue(6).ToString()), " ", grdTables.GetValue(6).ToString()));
						chkActiveTable.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdTables.GetValue(5).ToString()), false, Convert.ToBoolean(grdTables.GetValue(5).ToString())));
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
	}

	private void TabConfig_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabConfig.SelectedTab == TabPgTables)
			{
				FillCombos();
			}
			GetAllRecords();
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
				Update1();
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
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (TabConfig.SelectedTab == TabPgGroups)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
					{
						grdGroup.Row = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
					{
						if (grdGroup.Row > 0)
						{
							grdGroup.Row -= 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
					{
						if (grdGroup.Row >= 0)
						{
							grdGroup.Row += 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
					{
						grdGroup.Row = grdGroup.RowCount - 1;
					}
				}
				else
				{
					if (TabConfig.SelectedTab != TabPgTables)
					{
						return;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
					{
						grdTables.Row = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
					{
						if (grdTables.Row > 0)
						{
							grdTables.Row -= 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
					{
						if (grdTables.Row >= 0)
						{
							grdTables.Row += 1;
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
					{
						grdTables.Row = grdTables.RowCount - 1;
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
	}

	private void cmbGroups_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
			if (cmbGroups.SelectedIndex == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else
			{
				ReSetControls();
			}
			cmbGroups.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtNofPersons_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (e.KeyChar != '\b' && !Regex.IsMatch(Conversions.ToString(e.KeyChar), "^\\d$"))
			{
				e.Handled = true;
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
