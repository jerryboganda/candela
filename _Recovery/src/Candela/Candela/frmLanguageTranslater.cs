using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmLanguageTranslater : Form, IGeneral
{
	private enum EnumGrid
	{
		ControlID,
		FormName,
		Form_Caption,
		ControlType,
		ControlName,
		Engl_US,
		Urdu_PK,
		Arabic_UAE,
		Swedish,
		Other
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("lstFormCategories")]
	private uiListControl _lstFormCategories;

	[AccessedThroughProperty("cboFormGroups")]
	private ComboBox _cboFormGroups;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("lblFormGroups")]
	private Label _lblFormGroups;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPgGroupRights")]
	private TabPage _TabPgGroupRights;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnExpnd1stLevel")]
	private Button _btnExpnd1stLevel;

	[AccessedThroughProperty("btnExpnd2ndLevel")]
	private Button _btnExpnd2ndLevel;

	[AccessedThroughProperty("TabGroupRights")]
	private TabControl _TabGroupRights;

	[AccessedThroughProperty("btnGenerateAll")]
	private Button _btnGenerateAll;

	[AccessedThroughProperty("chkGenerate")]
	private CheckBox _chkGenerate;

	[AccessedThroughProperty("btnLoad")]
	private Button _btnLoad;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private NameValueCollection mobjControlList;

	private List<LanguageTranslater> mobjModel;

	private int intPkId;

	private int int1stLvl;

	private int int2ndLvl;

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

	internal virtual uiListControl lstFormCategories
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstFormCategories;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstFormCategories_SelectedIndexChaned;
			if (_lstFormCategories != null)
			{
				_lstFormCategories.SelectedIndexChaned -= obj;
			}
			_lstFormCategories = value;
			if (_lstFormCategories != null)
			{
				_lstFormCategories.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual ComboBox cboFormGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboFormGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboFormGroups_SelectedIndexChanged;
			if (_cboFormGroups != null)
			{
				_cboFormGroups.SelectedIndexChanged -= value2;
			}
			_cboFormGroups = value;
			if (_cboFormGroups != null)
			{
				_cboFormGroups.SelectedIndexChanged += value2;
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

	internal virtual Label lblFormGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFormGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFormGroups = value;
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

	internal virtual TabPage TabPgGroupRights
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgGroupRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgGroupRights = value;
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

	internal virtual Button btnExpnd1stLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExpnd1stLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnExpnd1stLevel != null)
			{
				_btnExpnd1stLevel.Click -= value2;
			}
			_btnExpnd1stLevel = value;
			if (_btnExpnd1stLevel != null)
			{
				_btnExpnd1stLevel.Click += value2;
			}
		}
	}

	internal virtual Button btnExpnd2ndLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExpnd2ndLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnExpnd2ndLevel != null)
			{
				_btnExpnd2ndLevel.Click -= value2;
			}
			_btnExpnd2ndLevel = value;
			if (_btnExpnd2ndLevel != null)
			{
				_btnExpnd2ndLevel.Click += value2;
			}
		}
	}

	internal virtual TabControl TabGroupRights
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGroupRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabGroupRights = value;
		}
	}

	internal virtual Button btnGenerateAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnGenerateAll != null)
			{
				_btnGenerateAll.Click -= value2;
			}
			_btnGenerateAll = value;
			if (_btnGenerateAll != null)
			{
				_btnGenerateAll.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkGenerate = value;
		}
	}

	internal virtual Button btnLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoad_Click;
			if (_btnLoad != null)
			{
				_btnLoad.Click -= value2;
			}
			_btnLoad = value;
			if (_btnLoad != null)
			{
				_btnLoad.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	public frmLanguageTranslater()
	{
		base.Activated += frmDefArea_Activated;
		base.Resize += frmDefArea_Resize;
		base.KeyDown += frmDefArea_KeyDown;
		base.Load += frmGroupRights_Load;
		base.FormClosing += frmLanguageTranslater_FormClosing;
		__ENCAddToList(this);
		int1stLvl = 0;
		int2ndLvl = 0;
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
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.cboFormGroups = new System.Windows.Forms.ComboBox();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.lblFormGroups = new System.Windows.Forms.Label();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPgGroupRights = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnLoad = new System.Windows.Forms.Button();
		this.chkGenerate = new System.Windows.Forms.CheckBox();
		this.btnGenerateAll = new System.Windows.Forms.Button();
		this.btnExpnd1stLevel = new System.Windows.Forms.Button();
		this.btnExpnd2ndLevel = new System.Windows.Forms.Button();
		this.TabGroupRights = new System.Windows.Forms.TabControl();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.lstFormCategories = new Candela.uiListControl();
		this.Panel1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgGroupRights.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabGroupRights.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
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
		this.cboFormGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboFormGroups.FormattingEnabled = true;
		this.cboFormGroups.Items.AddRange(new object[3] { "Forms", "Messages", "Menu" });
		System.Windows.Forms.ComboBox comboBox = this.cboFormGroups;
		location = new System.Drawing.Point(3, 33);
		comboBox.Location = location;
		this.cboFormGroups.Name = "cboFormGroups";
		System.Windows.Forms.ComboBox comboBox2 = this.cboFormGroups;
		size = new System.Drawing.Size(206, 21);
		comboBox2.Size = size;
		this.cboFormGroups.TabIndex = 1;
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
		System.Windows.Forms.Label label = this.lblFormGroups;
		location = new System.Drawing.Point(8, 14);
		label.Location = location;
		this.lblFormGroups.Name = "lblFormGroups";
		System.Windows.Forms.Label label2 = this.lblFormGroups;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblFormGroups.TabIndex = 0;
		this.lblFormGroups.Text = "Object Type";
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
		location = new System.Drawing.Point(2, 559);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 2;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(236, 6);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(773, 522);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.AutomaticSort = false;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(759, 478);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgGroupRights.Controls.Add(this.GroupBox2);
		this.TabPgGroupRights.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgGroupRights = this.TabPgGroupRights;
		location = new System.Drawing.Point(4, 22);
		tabPgGroupRights.Location = location;
		System.Windows.Forms.TabPage tabPgGroupRights2 = this.TabPgGroupRights;
		margin = new System.Windows.Forms.Padding(0);
		tabPgGroupRights2.Margin = margin;
		this.TabPgGroupRights.Name = "TabPgGroupRights";
		System.Windows.Forms.TabPage tabPgGroupRights3 = this.TabPgGroupRights;
		size = new System.Drawing.Size(1020, 532);
		tabPgGroupRights3.Size = size;
		this.TabPgGroupRights.TabIndex = 0;
		this.TabPgGroupRights.Text = "Language Translator";
		this.TabPgGroupRights.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnLoad);
		this.GroupBox1.Controls.Add(this.chkGenerate);
		this.GroupBox1.Controls.Add(this.btnGenerateAll);
		this.GroupBox1.Controls.Add(this.btnExpnd1stLevel);
		this.GroupBox1.Controls.Add(this.btnExpnd2ndLevel);
		this.GroupBox1.Controls.Add(this.lstFormCategories);
		this.GroupBox1.Controls.Add(this.cboFormGroups);
		this.GroupBox1.Controls.Add(this.lblFormGroups);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(221, 522);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button21 = this.btnLoad;
		location = new System.Drawing.Point(3, 359);
		button21.Location = location;
		this.btnLoad.Name = "btnLoad";
		System.Windows.Forms.Button button22 = this.btnLoad;
		size = new System.Drawing.Size(200, 23);
		button22.Size = size;
		this.btnLoad.TabIndex = 7;
		this.btnLoad.Text = "Load From File";
		this.btnLoad.UseVisualStyleBackColor = true;
		this.chkGenerate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkGenerate;
		location = new System.Drawing.Point(6, 307);
		checkBox.Location = location;
		this.chkGenerate.Name = "chkGenerate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkGenerate;
		size = new System.Drawing.Size(100, 17);
		checkBox2.Size = size;
		this.chkGenerate.TabIndex = 6;
		this.chkGenerate.Text = "Generate Script";
		this.chkGenerate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnGenerateAll;
		location = new System.Drawing.Point(3, 330);
		button23.Location = location;
		this.btnGenerateAll.Name = "btnGenerateAll";
		System.Windows.Forms.Button button24 = this.btnGenerateAll;
		size = new System.Drawing.Size(200, 23);
		button24.Size = size;
		this.btnGenerateAll.TabIndex = 5;
		this.btnGenerateAll.Text = "Generate All Language Script";
		this.btnGenerateAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnExpnd1stLevel;
		location = new System.Drawing.Point(6, 260);
		button25.Location = location;
		this.btnExpnd1stLevel.Name = "btnExpnd1stLevel";
		System.Windows.Forms.Button button26 = this.btnExpnd1stLevel;
		size = new System.Drawing.Size(99, 41);
		button26.Size = size;
		this.btnExpnd1stLevel.TabIndex = 3;
		this.btnExpnd1stLevel.Tag = "";
		this.btnExpnd1stLevel.Text = " Expand/Collapse to 1st Level";
		this.btnExpnd1stLevel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnExpnd2ndLevel;
		location = new System.Drawing.Point(107, 260);
		button27.Location = location;
		this.btnExpnd2ndLevel.Name = "btnExpnd2ndLevel";
		System.Windows.Forms.Button button28 = this.btnExpnd2ndLevel;
		size = new System.Drawing.Size(99, 41);
		button28.Size = size;
		this.btnExpnd2ndLevel.TabIndex = 4;
		this.btnExpnd2ndLevel.Tag = "";
		this.btnExpnd2ndLevel.Text = " Expand/Collapse to 2nd Level";
		this.btnExpnd2ndLevel.UseVisualStyleBackColor = true;
		this.TabGroupRights.Controls.Add(this.TabPgGroupRights);
		System.Windows.Forms.TabControl tabGroupRights = this.TabGroupRights;
		location = new System.Drawing.Point(2, 3);
		tabGroupRights.Location = location;
		System.Windows.Forms.TabControl tabGroupRights2 = this.TabGroupRights;
		margin = new System.Windows.Forms.Padding(0);
		tabGroupRights2.Margin = margin;
		this.TabGroupRights.Name = "TabGroupRights";
		System.Windows.Forms.TabControl tabGroupRights3 = this.TabGroupRights;
		location = new System.Drawing.Point(0, 0);
		tabGroupRights3.Padding = location;
		this.TabGroupRights.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGroupRights4 = this.TabGroupRights;
		size = new System.Drawing.Size(1028, 558);
		tabGroupRights4.Size = size;
		this.TabGroupRights.TabIndex = 3;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "\"Text Files\"|*.txt|\"Sql Files\"|*.sql";
		this.OpenFileDialog1.RestoreDirectory = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(763, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.lstFormCategories.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstFormCategories.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstFormCategories.BackColor = System.Drawing.Color.Transparent;
		this.lstFormCategories.disableWhenChecked = false;
		this.lstFormCategories.HeadingLabelName = "lblFormCategories";
		this.lstFormCategories.HeadingText = "Form Categories";
		Candela.uiListControl obj = this.lstFormCategories;
		location = new System.Drawing.Point(6, 60);
		obj.Location = location;
		this.lstFormCategories.Name = "lstFormCategories";
		this.lstFormCategories.ShopOwnerID = null;
		this.lstFormCategories.ShowAddNewButton = false;
		this.lstFormCategories.ShowFilterButton = true;
		this.lstFormCategories.ShowInverse = true;
		this.lstFormCategories.ShowMagnifierButton = false;
		this.lstFormCategories.ShowNoCheck = false;
		this.lstFormCategories.ShowResetAllButton = false;
		this.lstFormCategories.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstFormCategories;
		size = new System.Drawing.Size(203, 181);
		obj2.Size = size;
		this.lstFormCategories.TabIndex = 2;
		this.lstFormCategories.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 644);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGroupRights);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmLanguageTranslater";
		this.Text = "Language Translator";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgGroupRights.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabGroupRights.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[5].Width = 250;
			grdAllRecords.RootTable.Columns[6].Width = 250;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.Combo;
			grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.Combo;
			grdAllRecords.RootTable.Columns[7].FilterEditType = FilterEditType.Combo;
			grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.Combo;
			grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.Combo;
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.GroupByBoxVisible = false;
			grdAllRecords.HideColumnsWhenGrouped = InheritableBoolean.True;
			GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[2]);
			gridEXGroup.GroupPrefix = string.Empty;
			grdAllRecords.RootTable.Groups.Add(gridEXGroup);
			gridEXGroup.Collapse();
			grdAllRecords.GroupIndent = 50;
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.EmptyRows = false;
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			if (grdAllRecords.RowCount > 0)
			{
				grdAllRecords.Row = 0;
			}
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
			cboFormGroups.Enabled = true;
			lstFormCategories.Enabled = true;
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			btnNew.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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

	public void FillCombos(string Condition = "")
	{
		try
		{
			lstFormCategories.ListItem.DisplayMember = "FORM_CATEGORY";
			lstFormCategories.ListItem.ValueMember = "FORM_CATEGORY";
			lstFormCategories.ListItem.DataSource = new GroupRightsDAL().GetAllMenuCategories(0);
			lstFormCategories.ListItem.SelectedIndex = -1;
			lstFormCategories.SelectedIndexChaned += lstFormCategories_SelectedIndexChaned;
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
			mobjModel = new List<LanguageTranslater>();
			DataTable changes = ((DataTable)grdAllRecords.DataSource).GetChanges();
			if (changes == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (changes.Rows.Count <= 0)
			{
				return;
			}
			foreach (DataRow row in changes.Rows)
			{
				LanguageTranslater languageTranslater = new LanguageTranslater();
				languageTranslater.Arabic_UAE = row[7].ToString();
				languageTranslater.Urdu_PK = row[6].ToString();
				languageTranslater.ControlID = Conversions.ToInteger(row[0]);
				languageTranslater.FormName = row[1].ToString();
				languageTranslater.Engl_US = row[5].ToString();
				languageTranslater.ControlName = Conversions.ToString(row[4]);
				languageTranslater.Swedish = row[8].ToString();
				languageTranslater.Other = row[9].ToString();
				mobjModel.Add(languageTranslater);
				if (chkGenerate.Checked)
				{
					stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("If not Exists(SELECT * FROM tblLanguageBasedControls WHERE FormID = isnull(dbo.GetFormID_LangScript('", Interaction.IIf(row[1] == DBNull.Value, string.Empty, RuntimeHelpers.GetObjectValue(row[1]))), "'), 9999) AND ControlType='"), row[3]), "' and ControlName='"), row[4]), "' ) ")));
					stringBuilder.AppendLine(" Begin ");
					stringBuilder.AppendLine(" INSERT INTO [dbo].[tblLanguageBasedControls] ([FormID],[ControlType],[ControlName],[ENGL_US],[Urdu_PK],[Arabic_UAE], Swedish , Other) ");
					stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" VALUES (isnull(dbo.GetFormID_LangScript('", Interaction.IIf(row[1] == DBNull.Value, string.Empty, RuntimeHelpers.GetObjectValue(row[1]))), "'), 9999),'"), row[3]), "','"), row[4]), "',N'"), row[5].ToString().Replace("'", "''")), "',N'"), row[6].ToString().Replace("'", "''")), "', N'"), row[7].ToString().Replace("'", "''")), "',N'"), row[8].ToString().Replace("'", "''")), "', N'"), row[9].ToString().Replace("'", "''")), "')")));
					stringBuilder.AppendLine("End");
					stringBuilder.AppendLine("Else");
					stringBuilder.AppendLine(" Begin ");
					stringBuilder.AppendLine("Update [dbo].[tblLanguageBasedControls] ");
					stringBuilder.AppendLine("Set ENGL_US = N'" + row[5].ToString().Replace("'", "''") + "', ");
					stringBuilder.AppendLine("Urdu_PK = N'" + row[6].ToString().Replace("'", "''") + "',");
					stringBuilder.AppendLine("Arabic_UAE = N'" + row[7].ToString().Replace("'", "''") + "', ");
					stringBuilder.AppendLine("Swedish = N'" + row[8].ToString().Replace("'", "''") + "',");
					stringBuilder.AppendLine("Other = N'" + row[9].ToString().Replace("'", "''") + "' ");
					stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("where FormID =  isnull(dbo.GetFormID_LangScript('", Interaction.IIf(row[1] == DBNull.Value, string.Empty, RuntimeHelpers.GetObjectValue(row[1]))), "'), 9999) AND ControlType = '"), row[3]), "'  and ControlName = '"), row[4]), "'")));
					stringBuilder.AppendLine("End");
				}
			}
			if (chkGenerate.Checked)
			{
				try
				{
					if (!Directory.Exists(Application.StartupPath + "\\LangScript"))
					{
						Directory.CreateDirectory(Application.StartupPath + "\\LangScript");
					}
					StreamWriter streamWriter = new StreamWriter(Application.StartupPath + "\\LangScript\\Translator_Script.sql", append: true);
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				finally
				{
				}
			}
			mobjModel[0].ActivityLog = new ActivityLog();
			mobjModel[0].ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			mobjModel[0].ActivityLog.ScreenTitle = TabPgGroupRights.Text;
			mobjModel[0].ActivityLog.LogGroup = "Utilities";
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
			grdAllRecords.DataSource = null;
			if (cboFormGroups.SelectedIndex >= 0)
			{
				string text = "SELECT     tblLanguageBasedControls.ID, tblSecurityForm.Form_Name_New as FormID,  tblSecurityForm.form_label AS [Form Caption], tblLanguageBasedControls.ControlType AS [Control Type],  tblLanguageBasedControls.ControlName AS [Control Name], tblLanguageBasedControls.Engl_US, tblLanguageBasedControls.Urdu_PK, tblLanguageBasedControls.Arabic_UAE   , tblLanguageBasedControls.Swedish, tblLanguageBasedControls.Other  FROM tblLanguageBasedControls Left Outer Join tblSecurityForm ON tblLanguageBasedControls.FormID = tblSecurityForm.form_id  Where 1= 1 ";
				text = ((cboFormGroups.SelectedIndex == 0) ? (text + " AND tblSecurityForm.Form_ID <> 9999") : ((cboFormGroups.SelectedIndex != 1) ? (text + " AND tblLanguageBasedControls.ControlType ='Menu'") : (text + " AND  tblLanguageBasedControls.ControlType in('UIMessage', 'DataDictionary')")));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstFormCategories.SelectedItems, "", TextCompare: false) != 0)
				{
					text = text + " And tblSecurityForm.Form_Category in (" + lstFormCategories.SelectedItems + ")";
				}
				text += " ORDER BY tblSecurityForm.form_label,tblLanguageBasedControls.ControlType";
				DataTable dataTable = new DAL.DALReports().GetDataTable(text);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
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
		try
		{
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
		try
		{
			intPkId = 0;
			int1stLvl = 0;
			int2ndLvl = 0;
			cboFormGroups.SelectedIndex = 0;
			cboFormGroups.Focus();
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new LanguageTranslaterDAL().Update(mobjModel))
				{
					GetAllRecords();
					ApplyGridSettings();
					ModUtlGlobalFunctions.AddLanguageBasedControlList();
					ReSetControls();
				}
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
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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

	private void RestGrid()
	{
		try
		{
			GetAllRecords();
			ApplyGridSettings();
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmDefArea_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefArea_Resize(object sender, EventArgs e)
	{
	}

	private void frmGroupRights_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			cboFormGroups.SelectedIndex = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			FillCombos();
			ReSetControls();
			btnExpnd2ndLevel.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefArea_KeyDown(object sender, KeyEventArgs e)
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
			else
			{
				if ((e.Control & (e.KeyCode == Keys.U)) || (e.Control & (e.KeyCode == Keys.D)) || (e.Control & (e.KeyCode == Keys.N)))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.E))
				{
					if (btnCancel.Enabled)
					{
						RestGrid();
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Language Translator");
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				RestGrid();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExpnd1stLevel.Name, TextCompare: false) == 0)
			{
				if (int1stLvl == 0)
				{
					grdAllRecords.RootTable.Groups[0].Expand();
					int1stLvl = 1;
				}
				else
				{
					grdAllRecords.RootTable.Groups[0].Collapse();
					int1stLvl = 0;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExpnd2ndLevel.Name, TextCompare: false) == 0)
			{
				if (int2ndLvl == 0)
				{
					grdAllRecords.RootTable.Groups[1].Expand();
					int2ndLvl = 1;
					int1stLvl = 1;
				}
				else
				{
					grdAllRecords.RootTable.Groups[1].Collapse();
					int2ndLvl = 0;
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
			mobjModel = null;
		}
	}

	private void cboFormGroups_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void lstFormCategories_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			GetAllRecords();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		foreach (DataRow row in dataTable.Rows)
		{
			stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("If not Exists(SELECT * FROM tblLanguageBasedControls WHERE FormID = isnull(dbo.GetFormID_LangScript('", Interaction.IIf(row[1] == DBNull.Value, string.Empty, RuntimeHelpers.GetObjectValue(row[1]))), "'), 9999) AND ControlType='"), row[3]), "' and ControlName='"), row[4]), "' ) ")));
			stringBuilder.AppendLine(" Begin ");
			stringBuilder.AppendLine(" INSERT INTO [dbo].[tblLanguageBasedControls] ([FormID],[ControlType],[ControlName],[ENGL_US],[Urdu_PK],[Arabic_UAE] , Swedish, Other) ");
			stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" VALUES (isnull(dbo.GetFormID_LangScript('", Interaction.IIf(row[1] == DBNull.Value, string.Empty, RuntimeHelpers.GetObjectValue(row[1]))), "'), 9999),'"), row[3]), "','"), row[4]), "',N'"), row[5].ToString().Replace("'", "''")), "',N'"), row[6].ToString().Replace("'", "''")), "', N'"), row[7].ToString().Replace("'", "''")), "',N'"), row[8].ToString().Replace("'", "''")), "', N'"), row[9].ToString().Replace("'", "''")), "')")));
			stringBuilder.AppendLine("End");
			stringBuilder.AppendLine("Else");
			stringBuilder.AppendLine(" Begin ");
			stringBuilder.AppendLine("Update [dbo].[tblLanguageBasedControls] ");
			stringBuilder.AppendLine("Set ENGL_US = N'" + row[5].ToString().Replace("'", "''") + "', ");
			stringBuilder.AppendLine("Urdu_PK = N'" + row[6].ToString().Replace("'", "''") + "',");
			stringBuilder.AppendLine("Arabic_UAE = N'" + row[7].ToString().Replace("'", "''") + "', ");
			stringBuilder.AppendLine("Swedish = N'" + row[8].ToString().Replace("'", "''") + "',");
			stringBuilder.AppendLine("Other = N'" + row[9].ToString().Replace("'", "''") + "' ");
			stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("where FormID =  isnull(dbo.GetFormID_LangScript('", Interaction.IIf(row[1] == DBNull.Value, string.Empty, RuntimeHelpers.GetObjectValue(row[1]))), "'), 9999) AND ControlType = '"), row[3]), "'  and ControlName = '"), row[4]), "'")));
			stringBuilder.AppendLine("End");
		}
		try
		{
			if (!Directory.Exists(Application.StartupPath + "\\LangScript"))
			{
				Directory.CreateDirectory(Application.StartupPath + "\\LangScript");
			}
			StreamWriter streamWriter = new StreamWriter(Application.StartupPath + "\\LangScript\\Translator_Script.sql");
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoad_Click(object sender, EventArgs e)
	{
		if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			StreamReader streamReader = new StreamReader(OpenFileDialog1.FileName);
			string commandText = streamReader.ReadToEnd();
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void frmLanguageTranslater_FormClosing(object sender, FormClosingEventArgs e)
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
}
