using System;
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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefJobTemplates : Form, IGeneral
{
	private enum EnumGridSpecification
	{
		DeptId,
		DepartmentName,
		JobId,
		JobName,
		JobRate,
		Comments,
		Delete
	}

	private enum EnumGridAllRecords
	{
		JobTempId,
		LineItemId,
		LineItem,
		TempName,
		TempCode,
		TempCost,
		Comments,
		EnteredUser,
		EnteredDate,
		EditedUser,
		EditedDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabJobTemplate")]
	private TabControl _TabJobTemplate;

	[AccessedThroughProperty("TabPgTemplate")]
	private TabPage _TabPgTemplate;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtTempCode")]
	private TextBox _txtTempCode;

	[AccessedThroughProperty("txtComment")]
	private TextBox _txtComment;

	[AccessedThroughProperty("txtTempName")]
	private TextBox _txtTempName;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TabPgRecords")]
	private TabPage _TabPgRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblJob")]
	private Label _lblJob;

	[AccessedThroughProperty("lblDepartment")]
	private Label _lblDepartment;

	[AccessedThroughProperty("cmbJob")]
	private ComboBox _cmbJob;

	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("cmbLineItem")]
	private ComboBox _cmbLineItem;

	[AccessedThroughProperty("grdSpecifications")]
	private GridEX _grdSpecifications;

	private NameValueCollection mobjControlList;

	private JobTemplate mobjModel;

	private int intPkId;

	private DataTable dtSpecs;

	private DataTable dtCombos;

	private int intValueRound;

	internal virtual TabControl TabJobTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabJobTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabJobTemplate = value;
		}
	}

	internal virtual TabPage TabPgTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgTemplate = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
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

	internal virtual TextBox txtTempCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTempCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTempCode = value;
		}
	}

	internal virtual TextBox txtComment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComment = value;
		}
	}

	internal virtual TextBox txtTempName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTempName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTempName = value;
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

	internal virtual TabPage TabPgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgRecords = value;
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
			EventHandler value2 = grdAllRecords_DoubleClick;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
				_grdAllRecords.SelectionChanged += value3;
			}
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual Label lblJob
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblJob;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblJob = value;
		}
	}

	internal virtual Label lblDepartment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDepartment = value;
		}
	}

	internal virtual ComboBox cmbJob
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbJob;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbJob = value;
		}
	}

	internal virtual ComboBox cmbDepartment
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDepartment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbDepartment_SelectedIndexChanged;
			if (_cmbDepartment != null)
			{
				_cmbDepartment.SelectedIndexChanged -= value2;
			}
			_cmbDepartment = value;
			if (_cmbDepartment != null)
			{
				_cmbDepartment.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLineItem = value;
		}
	}

	internal virtual GridEX grdSpecifications
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSpecifications;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdSpecifications_ColumnButtonClick;
			if (_grdSpecifications != null)
			{
				_grdSpecifications.ColumnButtonClick -= value2;
			}
			_grdSpecifications = value;
			if (_grdSpecifications != null)
			{
				_grdSpecifications.ColumnButtonClick += value2;
			}
		}
	}

	public frmDefJobTemplates()
	{
		base.Load += frmDefJobTemplates_Load;
		base.KeyDown += frmDefJobTemplates_KeyDown;
		__ENCAddToList(this);
		dtSpecs = new DataTable();
		intValueRound = Convert.ToInt32(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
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
		this.TabJobTemplate = new System.Windows.Forms.TabControl();
		this.TabPgTemplate = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.grdSpecifications = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cmbLineItem = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnAdd = new System.Windows.Forms.Button();
		this.lblJob = new System.Windows.Forms.Label();
		this.lblDepartment = new System.Windows.Forms.Label();
		this.cmbJob = new System.Windows.Forms.ComboBox();
		this.cmbDepartment = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtTempCode = new System.Windows.Forms.TextBox();
		this.txtComment = new System.Windows.Forms.TextBox();
		this.txtTempName = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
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
		this.TabJobTemplate.SuspendLayout();
		this.TabPgTemplate.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSpecifications).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabJobTemplate.Controls.Add(this.TabPgTemplate);
		this.TabJobTemplate.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabJobTemplate = this.TabJobTemplate;
		System.Drawing.Point location = new System.Drawing.Point(1, 0);
		tabJobTemplate.Location = location;
		System.Windows.Forms.TabControl tabJobTemplate2 = this.TabJobTemplate;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabJobTemplate2.Margin = margin;
		this.TabJobTemplate.Name = "TabJobTemplate";
		System.Windows.Forms.TabControl tabJobTemplate3 = this.TabJobTemplate;
		location = new System.Drawing.Point(0, 0);
		tabJobTemplate3.Padding = location;
		this.TabJobTemplate.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabJobTemplate4 = this.TabJobTemplate;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabJobTemplate4.Size = size;
		this.TabJobTemplate.TabIndex = 1;
		this.TabPgTemplate.Controls.Add(this.GroupBox6);
		this.TabPgTemplate.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgTemplate = this.TabPgTemplate;
		location = new System.Drawing.Point(4, 22);
		tabPgTemplate.Location = location;
		this.TabPgTemplate.Name = "TabPgTemplate";
		System.Windows.Forms.TabPage tabPgTemplate2 = this.TabPgTemplate;
		margin = new System.Windows.Forms.Padding(3);
		tabPgTemplate2.Padding = margin;
		System.Windows.Forms.TabPage tabPgTemplate3 = this.TabPgTemplate;
		size = new System.Drawing.Size(1020, 530);
		tabPgTemplate3.Size = size;
		this.TabPgTemplate.TabIndex = 1;
		this.TabPgTemplate.Text = "Jobs Template";
		this.TabPgTemplate.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.grdSpecifications);
		this.GroupBox6.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(3, 154);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(1011, 360);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 2;
		this.GroupBox6.TabStop = false;
		this.grdSpecifications.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX gridEX = this.grdSpecifications;
		location = new System.Drawing.Point(5, 53);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdSpecifications;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX2.Margin = margin;
		this.grdSpecifications.Name = "grdSpecifications";
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSpecifications;
		size = new System.Drawing.Size(1001, 301);
		gridEX3.Size = size;
		this.grdSpecifications.TabIndex = 7;
		Candela.uiCtrlGridBar obj = this.UiCtrlGridBar;
		location = new System.Drawing.Point(0, 17);
		obj.Location = location;
		Candela.uiCtrlGridBar obj2 = this.UiCtrlGridBar;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		obj2.Margin = margin;
		this.UiCtrlGridBar.MyGrid = this.grdSpecifications;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj3 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(1010, 30);
		obj3.Size = size;
		this.UiCtrlGridBar.TabIndex = 6;
		this.UiCtrlGridBar.TabStop = false;
		this.GroupBox3.Controls.Add(this.cmbLineItem);
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.txtTempCode);
		this.GroupBox3.Controls.Add(this.txtComment);
		this.GroupBox3.Controls.Add(this.txtTempName);
		this.GroupBox3.Controls.Add(this.Label11);
		this.GroupBox3.Controls.Add(this.Label10);
		this.GroupBox3.Controls.Add(this.Label9);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 147);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.cmbLineItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbLineItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbLineItem;
		location = new System.Drawing.Point(136, 21);
		comboBox.Location = location;
		this.cmbLineItem.Name = "cmbLineItem";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLineItem;
		size = new System.Drawing.Size(130, 21);
		comboBox2.Size = size;
		this.cmbLineItem.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.btnAdd);
		this.GroupBox1.Controls.Add(this.lblJob);
		this.GroupBox1.Controls.Add(this.lblDepartment);
		this.GroupBox1.Controls.Add(this.cmbJob);
		this.GroupBox1.Controls.Add(this.cmbDepartment);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(21, 98);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(576, 42);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 15;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnAdd;
		location = new System.Drawing.Point(472, 13);
		button.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button2 = this.btnAdd;
		size = new System.Drawing.Size(70, 23);
		button2.Size = size;
		this.btnAdd.TabIndex = 6;
		this.btnAdd.Text = "Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.lblJob.AutoSize = true;
		System.Windows.Forms.Label label = this.lblJob;
		location = new System.Drawing.Point(261, 17);
		label.Location = location;
		this.lblJob.Name = "lblJob";
		System.Windows.Forms.Label label2 = this.lblJob;
		size = new System.Drawing.Size(24, 13);
		label2.Size = size;
		this.lblJob.TabIndex = 18;
		this.lblJob.Text = "Job";
		this.lblDepartment.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDepartment;
		location = new System.Drawing.Point(4, 17);
		label3.Location = location;
		this.lblDepartment.Name = "lblDepartment";
		System.Windows.Forms.Label label4 = this.lblDepartment;
		size = new System.Drawing.Size(62, 13);
		label4.Size = size;
		this.lblDepartment.TabIndex = 17;
		this.lblDepartment.Text = "Department";
		this.cmbJob.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbJob.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbJob.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbJob;
		location = new System.Drawing.Point(296, 14);
		comboBox3.Location = location;
		this.cmbJob.Name = "cmbJob";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbJob;
		size = new System.Drawing.Size(130, 21);
		comboBox4.Size = size;
		this.cmbJob.TabIndex = 5;
		this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbDepartment.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbDepartment;
		location = new System.Drawing.Point(115, 14);
		comboBox5.Location = location;
		this.cmbDepartment.Name = "cmbDepartment";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbDepartment;
		size = new System.Drawing.Size(130, 21);
		comboBox6.Size = size;
		this.cmbDepartment.TabIndex = 4;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(298, 25);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label6.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "Comments";
		System.Windows.Forms.TextBox textBox = this.txtTempCode;
		location = new System.Drawing.Point(136, 79);
		textBox.Location = location;
		this.txtTempCode.MaxLength = 50;
		this.txtTempCode.Name = "txtTempCode";
		System.Windows.Forms.TextBox textBox2 = this.txtTempCode;
		size = new System.Drawing.Size(130, 20);
		textBox2.Size = size;
		this.txtTempCode.TabIndex = 2;
		System.Windows.Forms.TextBox textBox3 = this.txtComment;
		location = new System.Drawing.Point(380, 21);
		textBox3.Location = location;
		this.txtComment.MaxLength = 500;
		this.txtComment.Multiline = true;
		this.txtComment.Name = "txtComment";
		System.Windows.Forms.TextBox textBox4 = this.txtComment;
		size = new System.Drawing.Size(182, 75);
		textBox4.Size = size;
		this.txtComment.TabIndex = 3;
		System.Windows.Forms.TextBox textBox5 = this.txtTempName;
		location = new System.Drawing.Point(136, 50);
		textBox5.Location = location;
		this.txtTempName.MaxLength = 200;
		this.txtTempName.Name = "txtTempName";
		System.Windows.Forms.TextBox textBox6 = this.txtTempName;
		size = new System.Drawing.Size(130, 20);
		textBox6.Size = size;
		this.txtTempName.TabIndex = 1;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label11;
		location = new System.Drawing.Point(19, 22);
		label7.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label8 = this.Label11;
		size = new System.Drawing.Size(50, 13);
		label8.Size = size;
		this.Label11.TabIndex = 5;
		this.Label11.Text = "Line Item";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label10;
		location = new System.Drawing.Point(18, 82);
		label9.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label10 = this.Label10;
		size = new System.Drawing.Size(79, 13);
		label10.Size = size;
		this.Label10.TabIndex = 4;
		this.Label10.Text = "Template Code";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label9;
		location = new System.Drawing.Point(18, 54);
		label11.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label12 = this.Label9;
		size = new System.Drawing.Size(82, 13);
		label12.Size = size;
		this.Label9.TabIndex = 3;
		this.Label9.Text = "Template Name";
		this.TabPgRecords.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgRecords = this.TabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPgRecords.Location = location;
		this.TabPgRecords.Name = "TabPgRecords";
		System.Windows.Forms.TabPage tabPgRecords2 = this.TabPgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabPgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabPgRecords3 = this.TabPgRecords;
		size = new System.Drawing.Size(1020, 530);
		tabPgRecords3.Size = size;
		this.TabPgRecords.TabIndex = 2;
		this.TabPgRecords.Text = "Template Records";
		this.TabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(5, 5);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		location = new System.Drawing.Point(8, 56);
		gridEX4.Location = location;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX5.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdAllRecords;
		size = new System.Drawing.Size(1001, 458);
		gridEX6.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(8, 20);
		uiCtrlGridBar2.Location = location;
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar4;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		uiCtrlGridBar3.Margin = margin;
		this.UiCtrlGridBar4.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(995, 30);
		uiCtrlGridBar4.Size = size;
		this.UiCtrlGridBar4.TabIndex = 2;
		this.UiCtrlGridBar4.TabStop = false;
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
		location = new System.Drawing.Point(-8, 558);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1012, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		size = new System.Drawing.Size(1020, 694);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabJobTemplate);
		this.KeyPreview = true;
		this.Name = "frmDefJobTemplates";
		this.Text = "Job Template";
		this.TabJobTemplate.ResumeLayout(false);
		this.TabPgTemplate.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSpecifications).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (grdSpecifications.RowCount > 0)
			{
				GridEXTable rootTable = grdSpecifications.RootTable;
				rootTable.Columns[0].Visible = false;
				rootTable.Columns[2].Visible = false;
				rootTable.Columns[4].FormatString = Strings.Format(Math.Round(0m, intValueRound), Conversions.ToString(Interaction.IIf(intValueRound == 0, "###,###,##0", "###,###,##0." + new string('0', intValueRound))));
				rootTable.Columns[1].EditType = EditType.NoEdit;
				rootTable.Columns[3].EditType = EditType.NoEdit;
				rootTable.Columns[5].Width = 150;
				rootTable.Columns[6].ButtonStyle = ButtonStyle.ButtonCell;
				rootTable.Columns[6].ButtonDisplayMode = CellButtonDisplayMode.Always;
				rootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
				try
				{
					rootTable.Columns[6].ButtonText = filterDataFromDataTable[0][4].ToString();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				rootTable = null;
			}
			GridEXTable rootTable2 = grdAllRecords.RootTable;
			rootTable2.Columns[0].Visible = false;
			rootTable2.Columns[1].Visible = false;
			rootTable2.Columns[5].FormatString = "";
			rootTable2.Columns[6].Width = 200;
			rootTable2 = null;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
			cmbLineItem.Enabled = true;
			txtTempName.Enabled = true;
			txtTempCode.Enabled = true;
			txtComment.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				cmbLineItem.SelectedIndex = 0;
				txtTempName.Text = string.Empty;
				txtTempCode.Text = string.Empty;
				txtComment.Text = string.Empty;
				cmbLineItem.Enabled = false;
				txtTempName.Enabled = false;
				txtTempCode.Enabled = false;
				txtComment.Enabled = false;
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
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
				grdAllRecords.Enabled = true;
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
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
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
					if (dialogResult == DialogResult.Yes && new JobTemplateDAL().Deleted(mobjModel))
					{
						int num = grdSpecifications.Row;
						GetAllRecords();
						ShowDetail();
						if (num > grdSpecifications.RowCount - 1)
						{
							num = grdSpecifications.RowCount - 1;
						}
						if (num >= 0)
						{
							grdSpecifications.Row = num;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				cmbLineItem.Focus();
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
			dtCombos = new LineItemDAL().GetAll();
			DataRow dataRow = dtCombos.NewRow();
			dataRow["Line Item ID"] = 0;
			dataRow["Line Item Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dtCombos.Rows.InsertAt(dataRow, 0);
			cmbLineItem.DisplayMember = "Line Item Name";
			cmbLineItem.ValueMember = "Line Item ID";
			cmbLineItem.DataSource = dtCombos;
			dtCombos = null;
			dataRow = null;
			dtCombos = new DepartmentsDAL().GetAll();
			dataRow = dtCombos.NewRow();
			dataRow["DeptId"] = 0;
			dataRow["Department Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dtCombos.Rows.InsertAt(dataRow, 0);
			cmbDepartment.DisplayMember = "Department Name";
			cmbDepartment.ValueMember = "DeptId";
			cmbDepartment.DataSource = dtCombos;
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
			grdSpecifications.UpdateData();
			mobjModel = new JobTemplate();
			JobTemplate jobTemplate = mobjModel;
			jobTemplate.JobTempId = intPkId;
			jobTemplate.TempName = txtTempName.Text.Trim();
			jobTemplate.TempCode = txtTempCode.Text.Trim();
			jobTemplate.LineItemId = Conversions.ToInteger(cmbLineItem.SelectedValue);
			jobTemplate.Comments = txtComment.Text;
			jobTemplate.EnteredUserId = ModUtlVariables.gObjUserInfo.UserID;
			jobTemplate.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			jobTemplate.EditedUserId = ModUtlVariables.gObjUserInfo.UserID;
			jobTemplate.EditedDate = CBOCollectionDAL.GetServerDateTime();
			grdSpecifications.RetrieveStructure();
			ApplyGridSettings();
			DataTable dataTable = (DataTable)grdSpecifications.DataSource;
			dataTable.AcceptChanges();
			FillModelDetail(ref mobjModel, dataTable, "Add");
			jobTemplate = null;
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
			DataTable all = new JobTemplateDAL().GetAll();
			grdAllRecords.DataSource = all;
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
		try
		{
			if (cmbLineItem.SelectedIndex < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				cmbLineItem.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTempName.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
				txtTempName.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTempCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
				txtTempCode.Focus();
				return false;
			}
			if (grdSpecifications.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSaveDetailValidation"));
				cmbDepartment.Focus();
				return false;
			}
			FillModel();
			new JobTemplateDAL().IsValidateForSave(mobjModel);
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
			cmbLineItem.SelectedIndex = 0;
			cmbLineItem.Focus();
			txtTempName.Text = string.Empty;
			txtTempCode.Text = string.Empty;
			txtComment.Text = string.Empty;
			cmbDepartment.SelectedIndex = 0;
			if (cmbJob.DataSource != null)
			{
				cmbJob.SelectedIndex = 0;
			}
			grdSpecifications.DataSource = null;
			dtSpecs = new DataTable();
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
				if (dialogResult == DialogResult.Yes && new JobTemplateDAL().Add(mobjModel))
				{
					GetAllRecords();
					ReSetControls();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("IX_tblmmDefJobTemplateTempCode"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"));
				txtTempCode.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtTempName.Focus();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes && new JobTemplateDAL().Update(mobjModel))
				{
					GetAllRecords();
					if (ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					}
					ShowDetail();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("IX_tblmmDefJobTemplateTempCode"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"));
				txtTempCode.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtTempName.Focus();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void AddRowInGrid()
	{
		try
		{
			DataRow[] array = dtCombos.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("DeptJobId = ", cmbJob.SelectedValue), " ")));
			if (grdSpecifications.RowCount > 0)
			{
				dtSpecs = (DataTable)grdSpecifications.DataSource;
			}
			if (dtSpecs.Columns["DeptId"] == null)
			{
				dtSpecs.Columns.Add("DeptId");
				dtSpecs.Columns.Add("Department Name");
				dtSpecs.Columns.Add("JobId");
				dtSpecs.Columns.Add("Job Name");
				dtSpecs.Columns.Add("Job Rate");
				dtSpecs.Columns.Add("Comments");
				dtSpecs.Columns.Add("Delete");
			}
			else
			{
				DataRow[] array2 = dtSpecs.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("JobId = ", cmbJob.SelectedValue), " ")));
				if (array2.Length > 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(global::Utility.Utility.gstrMsgDuplicateValue);
					return;
				}
				dtSpecs = (DataTable)grdSpecifications.DataSource;
			}
			DataRow dataRow = dtSpecs.NewRow();
			dataRow["DeptId"] = RuntimeHelpers.GetObjectValue(cmbDepartment.SelectedValue);
			dataRow["Department Name"] = cmbDepartment.Text;
			dataRow["JobId"] = RuntimeHelpers.GetObjectValue(cmbJob.SelectedValue);
			dataRow["Job Name"] = cmbJob.Text;
			dataRow["Job Rate"] = RuntimeHelpers.GetObjectValue(array[0]["Job Rate"]);
			dtSpecs.Rows.InsertAt(dataRow, grdSpecifications.RowCount);
			grdSpecifications.DataSource = dtSpecs;
			grdSpecifications.RetrieveStructure();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillModelDetail(ref JobTemplate mObjModel, DataTable dtSet, string RowState)
	{
		try
		{
			JobTemplate jobTemplate = mObjModel;
			foreach (DataRow row in dtSet.Rows)
			{
				jobTemplate.JTDetail = new JobTemplateDetail();
				jobTemplate.JTDetail.JobTempId = jobTemplate.JobTempId;
				jobTemplate.JTDetail.DeptId = Conversions.ToInteger(row[0]);
				jobTemplate.JTDetail.JobId = Conversions.ToInteger(row[2]);
				jobTemplate.JTDetail.JobCost = Conversion.Val(RuntimeHelpers.GetObjectValue(row[4]));
				jobTemplate.JTDetail.Comments = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[5])), "", RuntimeHelpers.GetObjectValue(row[5])));
				jobTemplate.JobTemplateDetailList.Add(jobTemplate.JTDetail);
			}
			jobTemplate = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowDetail(string Condition = "")
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
			}
			if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
				cmbLineItem.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(1).ToString()))));
				txtTempName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), "", grdAllRecords.GetValue(3).ToString()));
				txtTempCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), "", grdAllRecords.GetValue(4).ToString()));
				txtComment.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), "", grdAllRecords.GetValue(6).ToString()));
				DataTable detail = new JobTemplateDAL().GetDetail(intPkId);
				grdSpecifications.DataSource = detail;
				grdSpecifications.RetrieveStructure();
				if (grdSpecifications.RecordCount > 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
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

	private void frmDefJobTemplates_Load(object sender, EventArgs e)
	{
		try
		{
			FillCombos();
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

	private void btnNew_Click(object sender, EventArgs e)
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

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if (cmbDepartment.SelectedIndex < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				cmbDepartment.Focus();
			}
			else if (cmbJob.SelectedIndex < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				cmbJob.Focus();
			}
			else
			{
				AddRowInGrid();
				ApplyGridSettings();
				cmbDepartment.Focus();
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

	private void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbDepartment.SelectedIndex > 0)
			{
				dtCombos = null;
				dtCombos = new DepartmentJobsDAL().GetAll(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Where tblmmDefDepartment.DeptId = ", cmbDepartment.SelectedValue), "")));
				DataRow dataRow = dtCombos.NewRow();
				dataRow["DeptJobId"] = 0;
				dataRow["Job Name"] = ModUtlVariables.gstrComboZeroIndexString;
				dtCombos.Rows.InsertAt(dataRow, 0);
				cmbJob.DisplayMember = "Job Name";
				cmbJob.ValueMember = "DeptJobId";
				cmbJob.DataSource = dtCombos;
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

	private void grdSpecifications_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdSpecifications.AllowDelete = InheritableBoolean.True;
			grdSpecifications.Delete();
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

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			TabJobTemplate.SelectedIndex = 0;
			ShowDetail();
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
			if (grdAllRecords.RecordCount == 0)
			{
				grdSpecifications.DataSource = null;
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
			else
			{
				ShowDetail();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefJobTemplates_KeyDown(object sender, KeyEventArgs e)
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
}
