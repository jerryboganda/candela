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
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCheckHealth : Form, IGeneral
{
	private enum EnumGridCandelaHealth
	{
		CandelaHealth,
		Status,
		Resolve
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabcheckhealth")]
	private TabControl _tabcheckhealth;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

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

	[AccessedThroughProperty("lblCheck")]
	private Label _lblCheck;

	[AccessedThroughProperty("btnCheck")]
	private Button _btnCheck;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("lblShopName")]
	private Label _lblShopName;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	[AccessedThroughProperty("tabCheckException")]
	private TabPage _tabCheckException;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("grdException")]
	private GridEX _grdException;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnException")]
	private Button _btnException;

	[AccessedThroughProperty("btnClearException")]
	private Button _btnClearException;

	private NameValueCollection mobjControlList;

	internal virtual TabControl tabcheckhealth
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabcheckhealth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabcheckhealth = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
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

	internal virtual Label lblCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCheck = value;
		}
	}

	internal virtual Button btnCheck
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheck_Click;
			if (_btnCheck != null)
			{
				_btnCheck.Click -= value2;
			}
			_btnCheck = value;
			if (_btnCheck != null)
			{
				_btnCheck.Click += value2;
			}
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			EventHandler value3 = grdAllRecords_DoubleClick;
			EventHandler value4 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.DoubleClick -= value3;
				_grdAllRecords.SelectionChanged -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.DoubleClick += value3;
				_grdAllRecords.SelectionChanged += value4;
			}
		}
	}

	internal virtual Label lblShopName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopName = value;
		}
	}

	internal virtual ComboBox ddlShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShop = value;
		}
	}

	internal virtual TabPage tabCheckException
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabCheckException;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabCheckException = value;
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

	internal virtual GridEX grdException
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdException;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdException = value;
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

	internal virtual Button btnException
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnException;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnException_Click;
			if (_btnException != null)
			{
				_btnException.Click -= value2;
			}
			_btnException = value;
			if (_btnException != null)
			{
				_btnException.Click += value2;
			}
		}
	}

	internal virtual Button btnClearException
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearException;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClearException_Click;
			if (_btnClearException != null)
			{
				_btnClearException.Click -= value2;
			}
			_btnClearException = value;
			if (_btnClearException != null)
			{
				_btnClearException.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmCheckHealth()
	{
		base.FormClosing += frmCheckHealth_FormClosing;
		base.KeyDown += frmCheckHealth_KeyDown;
		base.Load += frmCheckHealth_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCheckHealth));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.tabcheckhealth = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblShopName = new System.Windows.Forms.Label();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.lblCheck = new System.Windows.Forms.Label();
		this.btnCheck = new System.Windows.Forms.Button();
		this.tabCheckException = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.grdException = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnException = new System.Windows.Forms.Button();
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
		this.btnClearException = new System.Windows.Forms.Button();
		this.tabcheckhealth.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.tabCheckException.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdException).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.tabcheckhealth.Controls.Add(this.TabPage1);
		this.tabcheckhealth.Controls.Add(this.tabCheckException);
		System.Windows.Forms.TabControl tabControl = this.tabcheckhealth;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabcheckhealth;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabcheckhealth.Name = "tabcheckhealth";
		System.Windows.Forms.TabControl tabControl3 = this.tabcheckhealth;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabcheckhealth.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabcheckhealth;
		System.Drawing.Size size = new System.Drawing.Size(1028, 553);
		tabControl4.Size = size;
		this.tabcheckhealth.TabIndex = 0;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 535);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Check Health";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(6, 48);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1008, 480);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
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
		size = new System.Drawing.Size(997, 432);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 8;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 7;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.lblShopName);
		this.GroupBox1.Controls.Add(this.ddlShop);
		this.GroupBox1.Controls.Add(this.lblCheck);
		this.GroupBox1.Controls.Add(this.btnCheck);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 0);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1008, 48);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.lblShopName.AutoSize = true;
		System.Windows.Forms.Label label = this.lblShopName;
		location = new System.Drawing.Point(693, 24);
		label.Location = location;
		this.lblShopName.Name = "lblShopName";
		System.Windows.Forms.Label label2 = this.lblShopName;
		size = new System.Drawing.Size(65, 13);
		label2.Size = size;
		this.lblShopName.TabIndex = 3;
		this.lblShopName.Text = "Select Shop";
		this.ddlShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlShop;
		location = new System.Drawing.Point(764, 16);
		comboBox.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlShop;
		size = new System.Drawing.Size(154, 21);
		comboBox2.Size = size;
		this.ddlShop.TabIndex = 2;
		this.lblCheck.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblCheck;
		location = new System.Drawing.Point(11, 24);
		label3.Location = location;
		this.lblCheck.Name = "lblCheck";
		System.Windows.Forms.Label label4 = this.lblCheck;
		size = new System.Drawing.Size(80, 13);
		label4.Size = size;
		this.lblCheck.TabIndex = 1;
		this.lblCheck.Text = "Candela Health";
		System.Windows.Forms.Button button = this.btnCheck;
		location = new System.Drawing.Point(134, 19);
		button.Location = location;
		this.btnCheck.Name = "btnCheck";
		System.Windows.Forms.Button button2 = this.btnCheck;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnCheck.TabIndex = 0;
		this.btnCheck.Text = "Check";
		this.btnCheck.UseVisualStyleBackColor = true;
		this.tabCheckException.Controls.Add(this.GroupBox4);
		this.tabCheckException.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage4 = this.tabCheckException;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabCheckException.Name = "tabCheckException";
		System.Windows.Forms.TabPage tabPage5 = this.tabCheckException;
		size = new System.Drawing.Size(1020, 527);
		tabPage5.Size = size;
		this.tabCheckException.TabIndex = 1;
		this.tabCheckException.Text = "Check Exception";
		this.tabCheckException.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.grdException);
		this.GroupBox4.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(6, 56);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(1008, 480);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.grdException.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout2.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdException.DesignTimeLayout = gridEXLayout2;
		this.grdException.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdException.EmptyRows = true;
		this.grdException.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdException.GroupByBoxVisible = false;
		this.grdException.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdException;
		location = new System.Drawing.Point(6, 42);
		gridEX3.Location = location;
		this.grdException.Name = "grdException";
		this.grdException.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdException;
		size = new System.Drawing.Size(997, 432);
		gridEX4.Size = size;
		this.grdException.TabIndex = 8;
		this.grdException.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdException.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 13);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdException;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(996, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 7;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox3.Controls.Add(this.btnClearException);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.btnException);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(6, 3);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 48);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(11, 24);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(96, 13);
		label6.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Candela Exception";
		System.Windows.Forms.Button button3 = this.btnException;
		location = new System.Drawing.Point(134, 19);
		button3.Location = location;
		this.btnException.Name = "btnException";
		System.Windows.Forms.Button button4 = this.btnException;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnException.TabIndex = 0;
		this.btnException.Text = "Check";
		this.btnException.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 8;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnClearException;
		location = new System.Drawing.Point(780, 19);
		button25.Location = location;
		this.btnClearException.Name = "btnClearException";
		System.Windows.Forms.Button button26 = this.btnClearException;
		size = new System.Drawing.Size(128, 23);
		button26.Size = size;
		this.btnClearException.TabIndex = 2;
		this.btnClearException.Text = "Clear Exceptions";
		this.btnClearException.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabcheckhealth);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCheckHealth";
		this.Text = "Check Health";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.tabcheckhealth.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.tabCheckException.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdException).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Width = 180;
			grdAllRecords.RootTable.Columns[1].Width = 50;
			grdAllRecords.RootTable.Columns[2].Width = 80;
			grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].ButtonText = "Resolve";
			grdAllRecords.RootTable.Columns[2].Selectable = true;
			grdAllRecords.RootTable.Columns[2].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[2].ButtonDisplayMode = CellButtonDisplayMode.CurrentRow;
			grdAllRecords.ColumnAutoSizeMode = ColumnAutoSizeMode.AllCellsAndHeader;
			GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Status"], ConditionOperator.Equal, "Ok");
			gridEXFormatCondition.FormatStyle.ForeColor = Color.Green;
			grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
			gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns["Status"], ConditionOperator.Contains, "Problem Found");
			gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
			grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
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
		try
		{
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " closing_date is null ");
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = filterDataFromDataTable;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and closing_date is null");
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = filterDataFromDataTable2;
			}
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				if (ddlShop.Items.Count == 2)
				{
					ddlShop.SelectedIndex = 1;
				}
				else
				{
					ddlShop.SelectedIndex = 0;
				}
			}
			else
			{
				ddlShop.SelectedIndex = 0;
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmCheckHealth_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmCheckHealth_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Check Health");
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

	private void frmCheckHealth_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			FillCombos();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCheck_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DataColumn column = new DataColumn("Candela Health", typeof(string));
				DataColumn column2 = new DataColumn("Status", typeof(string));
				dataTable.Columns.Add(column);
				dataTable.Columns.Add(column2);
				dataTable.Columns.Add("Resolve");
				Cursor = Cursors.WaitCursor;
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Preparing to check Candela Health");
				frmProgressBar_Dynamic2.PB.Maximum = 19;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Duplicate Items in Shop Inventory";
				Application.DoEvents();
				DataRow dataRow;
				if (CheckIsDuplicateItems())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Items in Shop Inventory";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Items in Shop Inventory";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Duplicate Prices";
				Application.DoEvents();
				if (CheckDuplicatePrices())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Prices";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Prices";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Missing Items in Shop Inventory";
				Application.DoEvents();
				if (CheckMultipleEndDatePrices())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Price Mutliple End Date";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Price Mutliple End Date";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Duplicate Product Items Ids";
				Application.DoEvents();
				if (DuplicateProductItemsIds())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Products Items Ids";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Products Items Ids";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Duplicate Physical Items";
				Application.DoEvents();
				if (CheckDuplicatePhysicalItems())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Physical Items";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Physical Items";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Difference in the Inventory";
				Application.DoEvents();
				if (CheckDifferenceinInventory())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Inventory of Other Items are different with System Inventory";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Inventory of Other Items are different with System Inventory";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Items with End Date in Price Table";
				Application.DoEvents();
				if (CheckItemsEndDate())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Item not exist in Price Table with End Date NULL";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Item not exist in Price Table with End Date NULL";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Missing Prices ";
				Application.DoEvents();
				if (CheckforMissingPrices())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Items exist but prices are missing";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Items exist but prices are missing";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Time issue in Physical Audit";
				Application.DoEvents();
				if (TimeIssueinPhysicalAudit())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Time issue in Physical Audit";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Time issue in Physical Audit";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Price Overlapping";
				Application.DoEvents();
				if (CheckforPricesOverlapping())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Price Overlapping";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Price Overlapping";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Product in Product Item Table";
				Application.DoEvents();
				if (CheckInProductItem())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Product exist but not in Product Item";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Product exist but not in Product Item";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Products in tblDefProduts";
				Application.DoEvents();
				if (CheckInProducts())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Product not exist but in Product Item";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Product not exist but in Product Item";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Duplicate GRN Invoice Date";
				Application.DoEvents();
				if (CheckGRNInvoiceDate())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate GRN Invoice Date";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate GRN Invoice Date";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Duplicate Form Categories in Group Rights";
				Application.DoEvents();
				if (CheckDuplicateFormCategories())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Form Categories in Group Rights";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Duplicate Form Categories in Group Rights";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "checking for session file error";
				Application.DoEvents();
				if (CheckSessionFileError())
				{
					dataRow = dataTable.NewRow();
					dataRow["candela health"] = "grn session load error";
					dataRow["status"] = "problem found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["candela health"] = "grn session load error";
					dataRow["status"] = "ok";
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Price Overlapping";
				Application.DoEvents();
				if (CheckforPriceOverlapping2())
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Price Overlapping 2";
					dataRow["Status"] = "Problem Found";
					dataTable.Rows.Add(dataRow);
				}
				else
				{
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Price Overlapping 2";
					dataRow["Status"] = "Ok";
					dataTable.Rows.Add(dataRow);
				}
				dataRow = dataTable.NewRow();
				dataRow["Candela Health"] = "Price Overlapping 3";
				if (CheckforPriceOverlapping3StartDate())
				{
					dataRow["Status"] = "Problem Found";
				}
				else
				{
					dataRow["Status"] = "Ok";
				}
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow["Candela Health"] = "Price Overlapping 4";
				if (CheckforPriceOverlapping4EndDate())
				{
					dataRow["Status"] = "Problem Found";
				}
				else
				{
					dataRow["Status"] = "Ok";
				}
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow["Candela Health"] = "Price Overlapping 5";
				if (CheckforPriceOverlapping5WithSameEndDate())
				{
					dataRow["Status"] = "Problem Found";
				}
				else
				{
					dataRow["Status"] = "Ok";
				}
				dataTable.Rows.Add(dataRow);
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for missing Shop Product Inventory";
				dataRow = dataTable.NewRow();
				dataRow["Candela Health"] = "Missing Shop Product Inventory";
				if (CheckforMissingTransactions(Conversions.ToInteger(ddlShop.SelectedValue)))
				{
					dataRow["Status"] = "Problem Found";
				}
				else
				{
					dataRow["Status"] = "Ok";
				}
				dataTable.Rows.Add(dataRow);
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for same start and end dates of price";
				dataRow = dataTable.NewRow();
				dataRow["Candela Health"] = "Product(s) having same start date and end date of retail price.";
				if (CheckSamePriceDates())
				{
					dataRow["Status"] = "Problem Found";
				}
				else
				{
					dataRow["Status"] = "Ok";
				}
				dataTable.Rows.Add(dataRow);
				string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if ((Conversions.ToDouble(value) == 2.0) | (Conversions.ToDouble(value) == 3.0))
				{
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Checking for Replication Status";
					Application.DoEvents();
					dataRow = dataTable.NewRow();
					dataRow["Candela Health"] = "Replication Status";
					if (frmLogin.IsReplicationDone())
					{
						dataRow["Status"] = "Ok";
					}
					else
					{
						dataRow["Status"] = "Problem Found";
					}
					dataTable.Rows.Add(dataRow);
				}
				frmProgressBar_Dynamic2.lblStatus.Text = "Checking for duplicate shop base prices";
				dataRow = dataTable.NewRow();
				dataRow["Candela Health"] = "Duplicate shop base prices";
				if (CheckDuplicateShopPrices())
				{
					dataRow["Status"] = "Problem Found";
				}
				else
				{
					dataRow["Status"] = "Ok";
				}
				dataTable.Rows.Add(dataRow);
				frmProgressBar_Dynamic2.PB.Value++;
				frmProgressBar_Dynamic2.lblStatus.Text = "Preparing to Show the Results";
				Application.DoEvents();
				dataTable.AcceptChanges();
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				grdAllRecords.Row = 0;
				grdAllRecords_SelectionChanged(null, null);
				frmProgressBar_Dynamic2.Close();
				Cursor = Cursors.Arrow;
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

	private bool CheckIsDuplicateItems()
	{
		bool result = default(bool);
		try
		{
			string strSql = "SELECT tblShopProductInventory.product_item_id as [Product Item ID], tblShopProductInventory.Shop_id as [Shop_id] From tblShopProductInventory inner join tblDefShops on tblShopProductInventory.Shop_id = tblDefShops.shop_id Group by tblShopProductInventory.product_item_id,tblShopProductInventory.Shop_id Having ( Count(tblShopProductInventory.product_item_id) > 1 and Count(tblShopProductInventory.Shop_id) > 1)";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckDuplicatePrices()
	{
		bool result = default(bool);
		try
		{
			string strSql = "SELECT  tblDefProductPrice.Product_item_id as [Product Item ID],tblDefProductPrice.end_date as [End Date] FROM tblDefProductPrice INNER JOIN tblProductItem ON tblDefProductPrice.Product_item_id = tblProductItem.product_item_id Group by tblDefProductPrice.end_date, tblDefProductPrice.Product_item_id Having (Count(Isnull(tblDefProductPrice.end_date,0)) > 1 and Count (tblDefProductPrice.Product_item_id) > 1)";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckMultipleEndDatePrices()
	{
		bool result = default(bool);
		try
		{
			string strSql = "select product_item_id,count(product_item_id) from tbldefproductprice where end_date is null group by product_item_id having count(product_item_id)>1 order by Product_item_id ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckIsMissingItems()
	{
		bool result = default(bool);
		try
		{
			string strSql = "(SELECT Product_item_id FROM tblSalesLineItems UNION SELECT Product_item_id FROM tblProductionInventory UNION SELECT Product_item_id FROM tblStrItems) EXCEPT SELECT Product_item_id from tblShopProductInventory";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool DuplicateProductItemsIds()
	{
		bool result = default(bool);
		try
		{
			string strSql = "SELECT Product_id,Size_id,Product_Combinition_id FROM tblProductItem Group BY Product_id,size_id,Product_Combinition_id HAVING (Count(Product_id)>1 and Count(Size_id) >1 and Count(Product_Combinition_ID)>1)";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckforPricesOverlapping()
	{
		bool result = default(bool);
		try
		{
			string strSql = "select pr.product_item_id, start_date,end_date, prm.prm_end from tbldefproductprice pr inner join (select product_item_id, max(end_date) prm_End from tbldefproductprice group by product_item_id ) PRM on pr.product_item_id = prm.product_item_id where start_date < prm.prm_end and end_date is null";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckDuplicatePhysicalItems()
	{
		bool result = default(bool);
		try
		{
			string strSql = "SELECT PCheck_Id, Product_Item_Id, Shop_Id FROM tblPhysicalInventoryItems Group By PCheck_Id, Product_Item_Id, Shop_Id Having (Count(PCheck_id)>1 and Count(Product_Item_Id)>1 and Count(Shop_id)>1)";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckDifferenceinInventory()
	{
		bool result = default(bool);
		try
		{
			string strSql = "select System_Quantity, Physical_Quantity, Display_item from tblPhysicalInventoryItems where Display_item = 0 and System_Quantity <> Physical_Quantity";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckItemsEndDate()
	{
		bool result = default(bool);
		try
		{
			string strSql = "SELECT DISTINCT Product_item_id FROM tblDefProductPrice WHERE product_item_id NOT IN  (SELECT DISTINCT Product_Item_Id FROM tblDefProductPrice WHERE end_date is null) ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckforMissingPrices()
	{
		bool result = default(bool);
		try
		{
			string strSql = "(SELECT tblProductItem.Product_Item_Id FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.Product_Id = tblProductItem.Product_id)Except Select tblDefProductPrice.Product_Item_Id  from tblDefProductPrice";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool TimeIssueinPhysicalAudit()
	{
		bool result = default(bool);
		try
		{
			string strSql = "Select Check_Date as [Check Date] from tblPhysicalInventoryChecks where convert(varchar(8),check_date,108) <> '23:59:59'";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckInProductItem()
	{
		bool result = default(bool);
		try
		{
			string strSql = "SELECT Product_id FROM tblDefProducts Except SELECT Product_id FROM tblProductItem ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckInProducts()
	{
		bool result = default(bool);
		try
		{
			string strSql = "SELECT Product_id FROM tblProductItem Except SELECT Product_id FROM tblDefProducts ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool SolveDuplicateItems()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string strSql = "SELECT tblShopProductInventory.product_item_id as [Product Item ID], tblShopProductInventory.Shop_id as [Shop_id] From tblShopProductInventory inner join tblDefShops on tblShopProductInventory.Shop_id = tblDefShops.shop_id Group by tblShopProductInventory.product_item_id,tblShopProductInventory.Shop_id Having ( Count(tblShopProductInventory.product_item_id) > 1 and Count(tblShopProductInventory.Shop_id) > 1)";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("DELETE FROM tblShopProductInventory WHERE Product_item_id = '", row[0]), "' and shop_id = '"), row[1]), "'"));
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				}
				sqlTransaction.Commit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	private bool SolveTimeIssueinPhysicalAudit()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string strSql = "Select pcheck_id,shop_id from tblPhysicalInventoryChecks where convert(varchar(8),check_date,108) <> '23:59:59'";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblPhysicalInventoryChecks SET Check_date = '23:59:59' WHERE pcheck_id = '", row[0]), "' and shop_id = '"), row[1]), "'"));
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				}
				sqlTransaction.Commit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	private bool SolveDuplicateProductItemsIds()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string strSql = "SELECT Product_id,Size_id,Product_Combinition_id FROM tblProductItem Group BY Product_id,size_id,Product_Combinition_id HAVING (Count(Product_id)>1 and Count(Size_id) >1 and Count(Product_Combinition_ID)>1)";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("DELETE FROM tbltblProductItem WHERE Product_id = '", row[0]), "' and Size_id = '"), row[1]), "' and Product_Combinition_ID = '"), row[2]), "'"));
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				}
				sqlTransaction.Commit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	private bool SolveReplicationStatus()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		ActivityLog activityLog = new ActivityLog();
		try
		{
			string text = "Update tblMushroomCommon set replication_status=1";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblMushroomCommon";
			activityLog.SQL = text;
			activityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
			ModUtlGlobalFunctions.AddSystemConfigurationListToHashTable();
			ModUtlGlobalFunctions.AddMushroomCommonListToHashTable();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	private bool SolveforPricesOverlapping()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string strSql = "select pr.product_item_id, start_date,end_date, prm.prm_end from tbldefproductprice pr inner join (select product_item_id, max(end_date) prm_End from tbldefproductprice group by product_item_id ) PRM on pr.product_item_id = prm.product_item_id where start_date < prm.prm_end and end_date is null";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					string commandText = "update tbldefproductprice set start_date = dateadd(day,1, PrDate.prm_end),syncdate=getdate() from tbldefproductprice upr inner join (select pr.product_item_id, start_date,end_date, prm.prm_end from tbldefproductprice pr inner join (select product_item_id, max(end_date) prm_End from tbldefproductprice group by product_item_id ) PRM on pr.product_item_id = prm.product_item_id where start_date < prm.prm_end and end_date is null) PrDate on upr.product_item_id = PrDate.product_item_id where upr.end_date is null";
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				}
				sqlTransaction.Commit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	private bool SolveforPriceOverlapping2()
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = " begin tran  DECLARE @PItemIDPrev int  DECLARE @PItemID int  DECLARE @SDatePrev datetime  DECLARE @SDate datetime  DECLARE @EDatePrev datetime  DECLARE @EDate datetime  Declare @PriceID int  DECLARE CUR_DELETE CURSOR FOR select product_item_id, Product_price_id, start_date, end_date from tbldefproductprice where end_date is not null order by Product_item_id, start_date OPEN CUR_DELETE FETCH NEXT FROM CUR_DELETE INTO @PItemID,@PriceID,@SDate, @EDate WHILE @@FETCH_STATUS = 0 BEGIN if @PItemID=@PItemIDPrev begin if @SDate < @EDatePrev begin delete from tbldefproductprice where Product_price_id = @PriceID break End set @PItemIDPrev = @PItemID set @SDatePrev = @SDate set @EDatePrev = @EDate End else begin set @PItemIDPrev = @PItemID set @SDatePrev = @SDate set @EDatePrev = @EDate End FETCH NEXT FROM CUR_DELETE INTO @PItemID,@PriceID,@SDate, @EDate End Close CUR_DELETE DEALLOCATE CUR_DELETE commit";
			DALReports dALReports = new DALReports();
			dataTable = dALReports.GetDataTable(empty);
			while (CheckforPriceOverlapping2())
			{
				dataTable = dALReports.GetDataTable(empty);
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

	private bool SolveforPricesMultipleEndDate()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DECLARE @ID int ";
			text += " DECLARE @COUNT int ";
			text += " Declare @PID int ";
			text += " DECLARE CUR_DELETE CURSOR FOR select product_item_id,count(product_item_id) from tbldefproductprice where end_date is null group by product_item_id having count(product_item_id)>1 order by Product_item_id  ";
			text += " OPEN CUR_DELETE ";
			text += " FETCH NEXT FROM CUR_DELETE INTO @ID,@COUNT ";
			text += " WHILE @@FETCH_STATUS = 0 ";
			text += " BEGIN ";
			text += " Declare @MaxPID int ";
			text += " select @PID = product_price_id from tbldefproductprice where product_item_id = @ID and end_date is null ";
			text += " and start_date = (select min(start_date) from tbldefproductprice where product_item_id = @ID and end_date is null) ";
			text += " select @MaxPID = product_price_id from tbldefproductprice where product_item_id = @ID and end_date is null ";
			text += " and start_date = (select max(start_date) from tbldefproductprice where product_item_id = @ID and end_date is null) ";
			text += " declare @MaxStartDate datetime ";
			text += " select @MaxStartDate = start_date from tbldefproductprice where product_price_id=@MaxPID ";
			text += " update tbldefproductprice set end_date = dateadd(day,-1, @MaxStartDate),syncdate=getdate() where product_price_id=@PID ";
			text += " FETCH NEXT FROM CUR_DELETE INTO @ID,@COUNT ";
			text += " END ";
			text += " CLOSE CUR_DELETE ";
			text += " DEALLOCATE CUR_DELETE ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Status"].Value, "Ok", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Issue already resolved");
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Duplicate Products Items Ids", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveDuplicateProductItemsIds();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Time issue in Physical Audit", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveTimeIssueinPhysicalAudit();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Duplicate Items in Shop Inventory", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveDuplicateItems();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Price Overlapping", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveforPricesOverlapping();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Duplicate GRN Invoice Date", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveGRNInvoiceDate();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Price Mutliple End Date", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveforPricesMultipleEndDate();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Price Overlapping 2", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveforPriceOverlapping2();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Price Overlapping 3", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveForPriceOverlapping3StartDate();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Price Overlapping 4", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveForPriceOverlapping4EndDate();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Price Overlapping 5", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveForPriceOverlapping5WithSameEndDate();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Missing Shop Product Inventory", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				ResolveMissingTransactions(Conversions.ToInteger(ddlShop.SelectedValue));
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Replication Status", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveReplicationStatus();
				UpdateStatus();
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow().Cells["Candela Health"].Value, "Duplicate shop base prices", TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow().Cells["Status"].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0) ? true : false)
			{
				SolveDuplicateShopPrices();
				UpdateStatus();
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

	private void UpdateStatus()
	{
		try
		{
			grdAllRecords.GetRow().BeginEdit();
			grdAllRecords.GetRow().Cells["Status"].Value = "Ok";
			grdAllRecords.GetRow().EndEdit();
			grdAllRecords.RootTable.Columns[2].ButtonStyle = ButtonStyle.NoButton;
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
			string strValue = grdAllRecords.GetRow().Cells[0].Value.ToString();
			ShowHelpText((Control)sender, strValue);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRow() != null && grdAllRecords.GetRow().Cells[1].Value != null)
			{
				string text = grdAllRecords.GetRow().Cells[1].Value.ToString().ToUpper();
				if (text.Contains("OK"))
				{
					grdAllRecords.RootTable.Columns[2].ButtonStyle = ButtonStyle.NoButton;
				}
				else if (text.Contains("PROBLEM FOUND"))
				{
					grdAllRecords.RootTable.Columns[2].ButtonStyle = ButtonStyle.ButtonCell;
					grdAllRecords.RootTable.Columns[2].ButtonText = "Resolve";
				}
				else
				{
					grdAllRecords.RootTable.Columns[2].ButtonStyle = ButtonStyle.NoButton;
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

	private bool CheckGRNInvoiceDate()
	{
		bool result = default(bool);
		try
		{
			string strSql = "select Shop_id, invoice_date from tblSupplierInvoice where invoice_no <> 'ClosingInv'group by shop_id,  invoice_date having COUNT (Shop_id)>1 and count(invoice_date)> 1 ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool SolveGRNInvoiceDate()
	{
		bool result = default(bool);
		try
		{
			DataTable dataTable = new DataTable();
			string commandText = "BEGIN TRAN Declare @Shopid int, @InvDate datetime, @InvID int  DECLARE GRN_cursor CURSOR  FOR  select Shop_id, invoice_date from tblSupplierInvoice where invoice_no <> 'ClosingInv'  group by shop_id,  invoice_date  having COUNT (Shop_id)>1 and count(invoice_date)> 1  OPEN GRN_cursor  FETCH NEXT FROM GRN_cursor INTO  @Shopid, @InvDate  WHILE @@FETCH_STATUS = 0 BEGIN Declare GRN_Date cursor for  Select invoice_id from tblsupplierinvoice where invoice_date = @InvDate Open GRN_Date Fetch next from GRN_Date into @InvID  Declare @i int Set @i = 1 While @@FETCH_STATUS =0  BEGIN  Update tblsupplierinvoice set invoice_date = DATEADD(ss, @i, invoice_date) Where invoice_id = @InvID  Set @i = @i + 1 Fetch next from GRN_Date into @InvID  End  CLOSE GRN_Date DEALLOCATE GRN_Date  FETCH NEXT FROM GRN_cursor INTO  @Shopid, @InvDate  End  CLOSE GRN_cursor  DEALLOCATE GRN_cursor  commit ";
			if (SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR.ToString(), CommandType.Text, commandText, null))
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckDuplicateFormCategories()
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "select FORM_category,COUNT(form_Category) from ( SELECT DISTINCT FORM_CATEGORY,  SortOrder FROM   tblSecurityForm WHERE     FORM_CATEGORY <> 'NULL'   AND IsInUse = 1 ) a  group by form_Category having COUNT(form_Category) > 1 ";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool CheckforPriceOverlapping2()
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = " begin tran  DECLARE @PItemIDPrev int  DECLARE @PItemID int  DECLARE @SDatePrev datetime  DECLARE @SDate datetime  DECLARE @EDatePrev datetime  DECLARE @EDate datetime  Declare @PriceID int  DECLARE CUR_DELETE CURSOR FOR select product_item_id, Product_price_id, start_date, end_date from tbldefproductprice where end_date is not null order by Product_item_id, start_date OPEN CUR_DELETE FETCH NEXT FROM CUR_DELETE INTO @PItemID,@PriceID,@SDate, @EDate WHILE @@FETCH_STATUS = 0 BEGIN if @PItemID=@PItemIDPrev begin if @SDate < @EDatePrev begin select * from tbldefproductprice where Product_price_id = @PriceID break End set @PItemIDPrev = @PItemID set @SDatePrev = @SDate set @EDatePrev = @EDate End else begin set @PItemIDPrev = @PItemID set @SDatePrev = @SDate set @EDatePrev = @EDate End FETCH NEXT FROM CUR_DELETE INTO @PItemID,@PriceID,@SDate, @EDate End Close CUR_DELETE DEALLOCATE CUR_DELETE rollback";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Price problem regarding Start Date
	///  </summary>
	/// <returns></returns>
	/// <remarks>added against 6325</remarks>
	public bool CheckforPriceOverlapping3StartDate()
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "select   Product_item_id, start_date, count(Product_item_id), count(start_date) from tbldefproductprice  group by Product_item_id, start_date    having(count(Product_item_id) > 1 And count(start_date) > 1) order by Product_item_id";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool SolveForPriceOverlapping3StartDate()
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "begin tran DECLARE @ID int DECLARE @NAME datetime DECLARE @COUNT int DECLARE @COUNTshop int Declare @PID int DECLARE CUR_DELETE CURSOR FOR select   Product_item_id, start_date, count(Product_item_id), count(start_date) from tbldefproductprice group by Product_item_id, start_date    having count(Product_item_id) > 1 and  count(start_date)>1 order by Product_item_id OPEN CUR_DELETE FETCH NEXT FROM CUR_DELETE INTO @ID,@NAME,@COUNT,@COUNTshop WHILE @@FETCH_STATUS = 0 BEGIN select @PID = product_price_id from tbldefproductprice where product_item_id = @ID and end_date is not null delete from tblconflictprevention where product_price_id = @PID DELETE TOP(@COUNT -1) FROM tbldefproductprice WHERE product_price_id= @PID FETCH NEXT FROM CUR_DELETE INTO @ID,@NAME,@COUNT,@COUNTshop End CLOSE CUR_DELETE DEALLOCATE CUR_DELETE select   Product_item_id, start_date, count(Product_item_id), count(start_date) from tbldefproductprice group by Product_item_id, start_date    having count(Product_item_id) > 1 and  count(start_date)>1 order by Product_item_id Commit";
			DALReports dALReports = new DALReports();
			dataTable = dALReports.GetDataTable(empty);
			while (CheckforPriceOverlapping2())
			{
				dataTable = dALReports.GetDataTable(empty);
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

	/// <summary>
	///  Price problem regarding End Date
	///  </summary>
	/// <returns></returns>
	/// <remarks>added against 6325</remarks>
	public bool CheckforPriceOverlapping4EndDate()
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "select   Product_item_id, end_date, count(Product_item_id), count(end_date) from tbldefproductprice  group by Product_item_id, end_date having count(Product_item_id) > 1 and  count(end_date)>1 order by Product_item_id";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool SolveForPriceOverlapping4EndDate()
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "begin tran DECLARE @ID int DECLARE @NAME datetime DECLARE @COUNT int DECLARE @COUNTshop int Declare @PID int Declare @InPriceID int Declare @InStartDate datetime Declare @InEndDate datetime Declare @PInStartDate datetime Declare @PInEndDate datetime Declare @PInPriceID int DECLARE CUR_DELETE CURSOR FOR select   Product_item_id, end_date, count(Product_item_id), count(end_date) from tbldefproductprice --where product_item_id=418 group by Product_item_id, end_date    having count(Product_item_id) > 1 and  count(end_date)>1 order by Product_item_id OPEN CUR_DELETE FETCH NEXT FROM CUR_DELETE INTO @ID,@NAME,@COUNT,@COUNTshop WHILE @@FETCH_STATUS = 0 BEGIN Declare In_Cur cursor for select product_price_id, Start_date, end_date from tbldefproductprice where product_item_id = @ID and end_date is not null open in_Cur Fetch next from in_cur into @InPriceID,@InStartDate,@InEndDate While @@fetch_status = 0 begin If @PInStartDate is not null Begin If datediff(dd,@InStartDate, @PInEndDate) > 1  begin update tbldefproductprice set end_date=@InStartDate - 1,syncdate=getdate() where product_price_id = @PInPriceID End End Set @PInStartDate = @InStartDate Set @PInEndDate = @InEndDate Set @PInPriceID = @InPriceID Fetch next from in_cur into @InPriceID,@InStartDate,@InEndDate End CLOSE In_CUR DEALLOCATE In_CUR FETCH NEXT FROM CUR_DELETE INTO @ID,@NAME,@COUNT,@COUNTshop End CLOSE CUR_DELETE DEALLOCATE CUR_DELETE select   Product_item_id, end_date, count(Product_item_id), count(end_date) from tbldefproductprice --where product_item_id=418 group by Product_item_id, end_date    having count(Product_item_id) > 1 and  count(end_date)>1 order by Product_item_id Commit";
			DALReports dALReports = new DALReports();
			dataTable = dALReports.GetDataTable(empty);
			while (CheckforPriceOverlapping2())
			{
				dataTable = dALReports.GetDataTable(empty);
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

	public bool CheckforPriceOverlapping5WithSameEndDate()
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "SELECT    Min(  tblDefProductPrice.product_price_id ) FROM tblDefProductPrice INNER JOIN tblDefProductPrice AS tblDefProductPrice_1 ON tblDefProductPrice.end_date = tblDefProductPrice_1.end_date AND  tblDefProductPrice.product_item_id = tblDefProductPrice_1.product_item_id AND  tblDefProductPrice.product_price_id <> tblDefProductPrice_1.product_price_id group by tblDefProductPrice.product_item_id";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Price Resolution regarding same end date
	///  </summary>
	/// <returns></returns>
	/// <remarks>added against 6325</remarks>
	public bool SolveForPriceOverlapping5WithSameEndDate()
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "delete from tblDefProductPrice where product_price_id in   ( Select Min(tblDefProductPrice.product_price_id) FROM          tblDefProductPrice INNER JOIN tblDefProductPrice AS tblDefProductPrice_1 ON tblDefProductPrice.end_date = tblDefProductPrice_1.end_date AND  tblDefProductPrice.product_item_id = tblDefProductPrice_1.product_item_id AND  tblDefProductPrice.product_price_id <> tblDefProductPrice_1.product_price_id group by tblDefProductPrice.product_item_id)";
			DALReports dALReports = new DALReports();
			dataTable = dALReports.GetDataTable(empty);
			while (CheckforPriceOverlapping2())
			{
				dataTable = dALReports.GetDataTable(empty);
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

	private void ShowHelpText(Control Control, string strValue)
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				Point location;
				switch (strValue)
				{
				case "Duplicate Items in Shop Inventory":
				{
					empty = "In Shop Inventory, Duplicate Item IDs exist against a single Shop";
					string caption2 = empty;
					Point location2 = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption2, location2);
					break;
				}
				case "Duplicate Prices":
				{
					empty = "There are duplicate prices against a single Item";
					string caption15 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption15, location);
					break;
				}
				case "Missing Items in Shop Inventory":
				{
					empty = "There are some missing Product Items in Shop Product Inventory";
					string caption14 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption14, location);
					break;
				}
				case "Duplicate Products Items Ids":
				{
					empty = "There are some duplicate product item ids in product items";
					string caption13 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption13, location);
					break;
				}
				case "Duplicate Physical Items":
				{
					empty = "In Physical Inventory Items, there are some duplicate physical items against a shop";
					string caption12 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption12, location);
					break;
				}
				case "Inventory of Other Items are different with System Inventory":
				{
					empty = "In physical inventory items, physical quantity is different with the System quantity";
					string caption11 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption11, location);
					break;
				}
				case "Item not exist in Price Table with End Date NULL":
				{
					empty = "Some products are missing with End Date NULL in the product price table";
					string caption10 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption10, location);
					break;
				}
				case "Items exist but prices are missing":
				{
					empty = "There are some items against which prices are missing in product price table";
					string caption9 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption9, location);
					break;
				}
				case "Time issue in Physical Audit":
				{
					empty = "In physical inventory checks time is not saving with value 23:59:59";
					string caption8 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption8, location);
					break;
				}
				case "Price Overlapping":
				{
					empty = "Prices are overlapping against some items";
					string caption7 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption7, location);
					break;
				}
				case "Product exist but not in Product Item":
				{
					empty = "There are some products which are missing in product item table";
					string caption6 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption6, location);
					break;
				}
				case "Product not exist but in Product Item":
				{
					empty = "Some product item ids exist in product item but product is not defined";
					string caption5 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption5, location);
					break;
				}
				case "Duplicate GRN Invoice Date":
				{
					empty = "There are some duplicate invoices in supplier invoice table against a shop";
					string caption4 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption4, location);
					break;
				}
				case "Duplicate Form Categories in Group Rights":
				{
					empty = "There are some duplicate form categories in list of form categories on Group Rights screen";
					string caption3 = empty;
					location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
					Help.ShowPopup(Control, caption3, location);
					break;
				}
				case "Price Overlapping 2":
				case "Price Overlapping 3":
				case "Price Overlapping 4":
				case "Price Overlapping 5":
					if (true)
					{
						empty = "Prices are overlapping against some items";
						string caption = empty;
						location = new Point(Control.Location.X + 700, Control.Location.Y + 200);
						Help.ShowPopup(Control, caption, location);
					}
					break;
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

	public bool CheckforMissingTransactions(int ShopID)
	{
		checked
		{
			bool result = default(bool);
			try
			{
				string empty = string.Empty;
				empty = "if exists ( ";
				empty = empty + "select count(product_item_id) from tblStrItems inner join tblStrs on tblStrItems.str_id= tblStrs.str_id  where product_item_id not in  ( select product_item_id from tblshopproductinventory where shop_id=" + Conversions.ToString(ShopID) + " ) and (tblStrItems.dispatch_shop_id=" + Conversions.ToString(ShopID) + " or tblStrItems.receive_shop_id=" + Conversions.ToString(ShopID) + ") and str_status='Close' ";
				empty += " having isnull(sum(tblstritems.dispatch_quantity),0) > 0 and isnull(sum(tblstritems.receive_quantity),0) > 0 ";
				empty += ") begin select 1 end else begin select 0 end";
				int num = Convert.ToInt32(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null).ToString());
				empty = "select count(product_item_id) from tblproductioninventory where product_item_id not in  ( select product_item_id from tblshopproductinventory where shop_id=" + Conversions.ToString(ShopID) + " ) and shop_id=" + Conversions.ToString(ShopID);
				num += Convert.ToInt32(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null).ToString());
				empty = "select count(product_item_id) from tblSalesLineItems where product_item_id not in  ( select product_item_id from tblshopproductinventory where shop_id=" + Conversions.ToString(ShopID) + " ) and shop_id=" + Conversions.ToString(ShopID);
				num += Convert.ToInt32(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null).ToString());
				empty = "select count(product_item_id) from tblPhysicalInventoryItems where product_item_id not in  ( select product_item_id from tblshopproductinventory where shop_id=" + Conversions.ToString(ShopID) + " ) and shop_id=" + Conversions.ToString(ShopID);
				num += Convert.ToInt32(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null).ToString());
				if (num > 0)
				{
					result = true;
					return result;
				}
				result = false;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	/// <summary>
	///  Missing Tupples in Tabel Shop Product Inventory Item
	///  </summary>
	/// <returns></returns>
	/// <remarks>added against 6384</remarks>
	public object ResolveMissingTransactions(int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		checked
		{
			SqlTransaction sqlTransaction = default(SqlTransaction);
			try
			{
				sqlConnection.Open();
				sqlTransaction = sqlConnection.BeginTransaction();
				string text = "";
				int num = new DAL.DALReports().GetMaxID("tblShopProductInventory", "shop_inventory_id", ShopID, sqlTransaction);
				DataTable dataTable = new DataTable();
				text = "select distinct  product_item_id from tblsaleslineitems where product_item_id not in (select product_item_id from tblshopproductinventory where shop_id=" + Conversions.ToString(ShopID) + " )and shop_id=" + Conversions.ToString(ShopID);
				dataTable = null;
				dataTable = new DAL.DALReports().GetDataTable(text, sqlTransaction);
				foreach (DataRow row in dataTable.Rows)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblShopProductInventory (shop_inventory_id,shop_id,quantity,Product_Item_ID) values (" + Conversions.ToString(num), ","), Conversions.ToString(ShopID)), ","), Conversions.ToString(0)), ","), row["product_item_id"]), ")"));
					SqlTransaction trans = sqlTransaction;
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					num++;
				}
				text = "select distinct  product_item_id from tblPhysicalInventoryItems where product_item_id not in (select product_item_id from tblshopproductinventory where shop_id=" + Conversions.ToString(ShopID) + " )and shop_id=" + Conversions.ToString(ShopID);
				dataTable = null;
				dataTable = new DAL.DALReports().GetDataTable(text, sqlTransaction);
				foreach (DataRow row2 in dataTable.Rows)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblShopProductInventory (shop_inventory_id,shop_id,quantity,Product_Item_ID) values (" + Conversions.ToString(num), ","), Conversions.ToString(ShopID)), ","), Conversions.ToString(0)), ","), row2["product_item_id"]), ")"));
					SqlTransaction trans2 = sqlTransaction;
					string commandText2 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
					num++;
				}
				text = "select distinct  product_item_id from tblproductioninventory where product_item_id not in (select product_item_id from tblshopproductinventory where shop_id=" + Conversions.ToString(ShopID) + " )and shop_id=" + Conversions.ToString(ShopID);
				dataTable = null;
				dataTable = new DAL.DALReports().GetDataTable(text, sqlTransaction);
				foreach (DataRow row3 in dataTable.Rows)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblShopProductInventory (shop_inventory_id,shop_id,quantity,Product_Item_ID) values (" + Conversions.ToString(num), ","), Conversions.ToString(ShopID)), ","), Conversions.ToString(0)), ","), row3["product_item_id"]), ")"));
					SqlTransaction trans3 = sqlTransaction;
					string commandText3 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
					num++;
				}
				text = "select distinct  product_item_id from tblStrItems where product_item_id not in (select product_item_id from tblshopproductinventory where shop_id=" + Conversions.ToString(ShopID) + " ) and (dispatch_shop_id=" + Conversions.ToString(ShopID) + " or receive_shop_id=" + Conversions.ToString(ShopID) + ")";
				dataTable = null;
				dataTable = new DAL.DALReports().GetDataTable(text, sqlTransaction);
				foreach (DataRow row4 in dataTable.Rows)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblShopProductInventory (shop_inventory_id,shop_id,quantity,Product_Item_ID) values (" + Conversions.ToString(num), ","), Conversions.ToString(ShopID)), ","), Conversions.ToString(0)), ","), row4["product_item_id"]), ")"));
					SqlTransaction trans4 = sqlTransaction;
					string commandText4 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText4, null, ref RecrodAffected);
					num++;
				}
				sqlTransaction.Commit();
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
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
			}
			object result = default(object);
			return result;
		}
	}

	private bool CheckSessionFileError()
	{
		bool result = default(bool);
		try
		{
			string strSql = " select * from tblProductItem where product_item_id in(SELECT     tblproductitem.product_item_id  FROM         tblDefLineItems INNER JOIN tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id where  tbldeflineitems.line_item_id <> tbldefsizes.line_item_id) ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool CheckSamePriceDates()
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "select * from tbldefproductprice where start_date = end_date";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool CheckDuplicateShopPrices()
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = " With CTE( shop_id, item_id  , Del) As (  select shop_id, item_id , row_number() over (partition by  shop_id,item_id order by shop_product_price_id desc ) as Del  from tblDefProductPriceShopBased) select * from CTE Where Del > 1";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool SolveDuplicateShopPrices()
	{
		try
		{
			string empty = string.Empty;
			DataTable dataTable = new DataTable();
			empty = "With CTE( shop_id, item_id  , Del) As (    select shop_id, item_id , row_number() over (partition by  shop_id,item_id order by shop_product_price_id desc ) as Del   from tblDefProductPriceShopBased) delete from CTE Where Del > 1";
			DALReports dALReports = new DALReports();
			dataTable = dALReports.GetDataTable(empty);
			while (CheckforPriceOverlapping2())
			{
				dataTable = dALReports.GetDataTable(empty);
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

	private void btnException_Click(object sender, EventArgs e)
	{
		try
		{
			string strSql = "Select ExceptionMsg as Exception, InnerException as [Inner Exception], LogDate as [Logged Date] from ExceptionLogging order by logdate desc";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable != null)
			{
				grdException.DataSource = dataTable;
				grdException.RetrieveStructure();
				grdException.RootTable.Columns[2].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdException.RootTable.Columns[0].Width = 350;
				grdException.RootTable.Columns[1].Width = 110;
				grdException.RootTable.Columns[2].Width = 150;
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

	private void btnClearException_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to clear exception log", MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				string commandText = "Delete from ExceptionLogging";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				grdException.DataSource = null;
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
