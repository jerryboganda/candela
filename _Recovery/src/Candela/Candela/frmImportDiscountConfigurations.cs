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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmImportDiscountConfigurations : Form, IGeneral
{
	private enum EnumGridShopDiscountSharingAttrBased
	{
		DiscountID,
		DiscountSharingID,
		ManufactureType,
		AttributeID,
		DiscountType,
		ShopShare,
		HOShare,
		Comments,
		StartDate,
		EndDate,
		StartDateForUpdate,
		EnteredUser,
		EnterDate,
		EditedUser,
		EditedDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("pnlButtonBar")]
	private Panel _pnlButtonBar;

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

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lstDestShop")]
	private uiListControl _lstDestShop;

	[AccessedThroughProperty("grdAttrDiscConfig")]
	private GridEX _grdAttrDiscConfig;

	[AccessedThroughProperty("btnImportConfig")]
	private Button _btnImportConfig;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbSourceShop")]
	private ComboBox _cmbSourceShop;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpStartDate")]
	private DateTimePicker _dtpStartDate;

	private NameValueCollection mobjControlList;

	private ShopDiscountSharingAttrDisc mobjShopDiscountSharingModelAttrDisc;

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

	internal virtual Panel pnlButtonBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlButtonBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlButtonBar = value;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnCancel_Click;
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
			EventHandler value2 = btnCancel_Click;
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

	internal virtual uiListControl lstDestShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDestShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDestShop = value;
		}
	}

	internal virtual GridEX grdAttrDiscConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAttrDiscConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAttrDiscConfig = value;
		}
	}

	internal virtual Button btnImportConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnImportConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnImportConfig_Click;
			if (_btnImportConfig != null)
			{
				_btnImportConfig.Click -= value2;
			}
			_btnImportConfig = value;
			if (_btnImportConfig != null)
			{
				_btnImportConfig.Click += value2;
			}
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

	internal virtual ComboBox cmbSourceShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSourceShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbSourceShop_SelectedIndexChanged;
			if (_cmbSourceShop != null)
			{
				_cmbSourceShop.SelectedIndexChanged -= value2;
			}
			_cmbSourceShop = value;
			if (_cmbSourceShop != null)
			{
				_cmbSourceShop.SelectedIndexChanged += value2;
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

	[DebuggerNonUserCode]
	public frmImportDiscountConfigurations()
	{
		base.FormClosing += frmImportDiscountConfigurations_FormClosing;
		base.KeyDown += frmImportDiscountConfigurations_KeyDown;
		base.Load += frmImportDiscountConfigurations_Load;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
		this.btnImportConfig = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbSourceShop = new System.Windows.Forms.ComboBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lstDestShop = new Candela.uiListControl();
		this.grdAttrDiscConfig = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.pnlButtonBar = new System.Windows.Forms.Panel();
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAttrDiscConfig).BeginInit();
		this.pnlButtonBar.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.dtpStartDate);
		this.GroupBox1.Controls.Add(this.btnImportConfig);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.cmbSourceShop);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.grdAttrDiscConfig);
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(1001, 500);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(10, 416);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(55, 13);
		label2.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Start Date";
		this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpStartDate;
		location = new System.Drawing.Point(82, 412);
		dateTimePicker.Location = location;
		this.dtpStartDate.Name = "dtpStartDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpStartDate;
		size = new System.Drawing.Size(148, 20);
		dateTimePicker2.Size = size;
		this.dtpStartDate.TabIndex = 4;
		System.Windows.Forms.Button button = this.btnImportConfig;
		location = new System.Drawing.Point(10, 456);
		button.Location = location;
		this.btnImportConfig.Name = "btnImportConfig";
		System.Windows.Forms.Button button2 = this.btnImportConfig;
		size = new System.Drawing.Size(220, 36);
		button2.Size = size;
		this.btnImportConfig.TabIndex = 5;
		this.btnImportConfig.Text = "Export Configurations";
		this.btnImportConfig.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(16, 27);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(69, 13);
		label4.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Source Shop";
		this.cmbSourceShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSourceShop.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.cmbSourceShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSourceShop;
		location = new System.Drawing.Point(107, 23);
		comboBox.Location = location;
		this.cmbSourceShop.Name = "cmbSourceShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSourceShop;
		size = new System.Drawing.Size(173, 21);
		comboBox2.Size = size;
		this.cmbSourceShop.TabIndex = 1;
		this.GroupBox2.Controls.Add(this.lstDestShop);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(10, 102);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(220, 291);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Destination Shop";
		this.lstDestShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDestShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDestShop.BackColor = System.Drawing.Color.Transparent;
		this.lstDestShop.disableWhenChecked = false;
		this.lstDestShop.HeadingLabelName = null;
		this.lstDestShop.HeadingText = null;
		Candela.uiListControl obj = this.lstDestShop;
		location = new System.Drawing.Point(9, 19);
		obj.Location = location;
		this.lstDestShop.Name = "lstDestShop";
		this.lstDestShop.OnlyActiveShops = true;
		this.lstDestShop.ShopOwnerID = null;
		this.lstDestShop.ShowAddNewButton = false;
		this.lstDestShop.ShowFilterButton = false;
		this.lstDestShop.ShowInverse = true;
		this.lstDestShop.ShowMagnifierButton = false;
		this.lstDestShop.ShowNoCheck = false;
		this.lstDestShop.ShowResetAllButton = false;
		this.lstDestShop.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstDestShop;
		size = new System.Drawing.Size(205, 263);
		obj2.Size = size;
		this.lstDestShop.TabIndex = 0;
		this.lstDestShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grdAttrDiscConfig.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAttrDiscConfig.AutoEdit = true;
		this.grdAttrDiscConfig.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAttrDiscConfig.EmptyRows = true;
		this.grdAttrDiscConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAttrDiscConfig.GroupByBoxVisible = false;
		this.grdAttrDiscConfig.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAttrDiscConfig;
		location = new System.Drawing.Point(255, 90);
		gridEX.Location = location;
		this.grdAttrDiscConfig.Name = "grdAttrDiscConfig";
		this.grdAttrDiscConfig.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAttrDiscConfig;
		size = new System.Drawing.Size(740, 404);
		gridEX2.Size = size;
		this.grdAttrDiscConfig.TabIndex = 7;
		this.grdAttrDiscConfig.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 59);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAttrDiscConfig;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(989, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.pnlButtonBar.Controls.Add(this.btnExit);
		this.pnlButtonBar.Controls.Add(this.btnFirst);
		this.pnlButtonBar.Controls.Add(this.btnCancel);
		this.pnlButtonBar.Controls.Add(this.btnPrevious);
		this.pnlButtonBar.Controls.Add(this.btnDelete);
		this.pnlButtonBar.Controls.Add(this.btnNext);
		this.pnlButtonBar.Controls.Add(this.btnUpdate);
		this.pnlButtonBar.Controls.Add(this.btnLast);
		this.pnlButtonBar.Controls.Add(this.btnSave);
		this.pnlButtonBar.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.pnlButtonBar;
		location = new System.Drawing.Point(2, 546);
		panel.Location = location;
		this.pnlButtonBar.Name = "pnlButtonBar";
		System.Windows.Forms.Panel panel2 = this.pnlButtonBar;
		size = new System.Drawing.Size(1018, 50);
		panel2.Size = size;
		this.pnlButtonBar.TabIndex = 6;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 1);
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
		location = new System.Drawing.Point(12, 1);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 1);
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
		location = new System.Drawing.Point(66, 1);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 1);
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
		location = new System.Drawing.Point(120, 1);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 1);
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
		location = new System.Drawing.Point(174, 1);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 1);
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
		location = new System.Drawing.Point(349, 1);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(-2, 2);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1026, 538);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 0;
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1018, 512);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Export Franchise Discount Data";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 599);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.pnlButtonBar);
		this.KeyPreview = true;
		this.Name = "frmImportDiscountConfigurations";
		this.Text = "Export Franchise Discount Data";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAttrDiscConfig).EndInit();
		this.pnlButtonBar.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAttrDiscConfig.RootTable.Columns[1].Selectable = false;
			grdAttrDiscConfig.RootTable.Columns[0].Selectable = false;
			grdAttrDiscConfig.RootTable.Columns[4].Selectable = false;
			grdAttrDiscConfig.RootTable.Columns[6].Selectable = false;
			grdAttrDiscConfig.RootTable.Columns[1].FormatString = "";
			grdAttrDiscConfig.RootTable.Columns[0].FormatString = "";
			grdAttrDiscConfig.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAttrDiscConfig.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAttrDiscConfig.RootTable.Columns[3].FormatString = "";
			grdAttrDiscConfig.RootTable.Columns[1].Visible = false;
			grdAttrDiscConfig.RootTable.Columns[0].Visible = false;
			grdAttrDiscConfig.RootTable.Columns[4].Width = 150;
			grdAttrDiscConfig.RootTable.Columns[2].Width = 120;
			grdAttrDiscConfig.RootTable.Columns[7].Width = 400;
			grdAttrDiscConfig.RootTable.Columns[6].Width = 70;
			grdAttrDiscConfig.RootTable.Columns[5].Width = 70;
			grdAttrDiscConfig.RootTable.Columns[8].Width = 70;
			grdAttrDiscConfig.RootTable.Columns[9].Width = 70;
			grdAttrDiscConfig.RootTable.Columns[10].Visible = false;
			grdAttrDiscConfig.RootTable.Columns[3].Visible = false;
			grdAttrDiscConfig.RootTable.Columns[11].FormatString = "";
			grdAttrDiscConfig.RootTable.Columns[13].FormatString = "";
			grdAttrDiscConfig.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdAttrDiscConfig.RootTable.Columns[12].EditType = EditType.NoEdit;
			grdAttrDiscConfig.RootTable.Columns[13].EditType = EditType.NoEdit;
			grdAttrDiscConfig.RootTable.Columns[14].EditType = EditType.NoEdit;
			GridEXGroup gridEXGroup = new GridEXGroup(grdAttrDiscConfig.RootTable.Columns[2]);
			gridEXGroup.GroupPrefix = string.Empty;
			grdAttrDiscConfig.RootTable.Groups.Add(gridEXGroup);
			grdAttrDiscConfig.RootTable.Columns[2].HideWhenGrouped = InheritableBoolean.True;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAttrDiscConfig", grdAttrDiscConfig);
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
		try
		{
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Owner Ship] = 1 and closing_date is null ");
			objDataTable = filterDataFromDataTable.ToTable();
			DataRow dataRow = objDataTable.NewRow();
			dataRow["Shop ID"] = 0;
			dataRow["Shop"] = ModUtlVariables.gstrComboZeroIndexString;
			objDataTable.Rows.InsertAt(dataRow, 0);
			cmbSourceShop.DisplayMember = "Shop";
			cmbSourceShop.ValueMember = "Shop ID";
			cmbSourceShop.DataSource = objDataTable;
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

	public bool FillModel1(string ShopIds)
	{
		checked
		{
			try
			{
				string[] array = ShopIds.Split(',');
				int num = array.Length;
				int num2 = 0;
				mobjShopDiscountSharingModelAttrDisc = new ShopDiscountSharingAttrDisc();
				ShopDiscountSharingAttrDisc shopDiscountSharingAttrDisc = mobjShopDiscountSharingModelAttrDisc;
				int num3 = num - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					int num7 = 0;
					num7 = (int)Math.Round(Conversion.Val(array[num4].ToString()));
					mobjShopDiscountSharingModelAttrDisc.Shop = new Shop();
					mobjShopDiscountSharingModelAttrDisc.Shop.ShopID = num7;
					DataTable dataTable = (DataTable)grdAttrDiscConfig.DataSource;
					int num8 = dataTable.Rows.Count - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						num6 = num8;
						if (num10 > num6)
						{
							break;
						}
						ShopDiscountSharingAttrDisc shopDiscountSharingAttrDisc2 = new ShopDiscountSharingAttrDisc();
						shopDiscountSharingAttrDisc2.Shop = new Shop();
						shopDiscountSharingAttrDisc2.Shop.ShopID = num7;
						string left = dataTable.Rows[num9][1].ToString();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: false) != 0)
						{
							shopDiscountSharingAttrDisc2.ShopDiscountSharingID = Conversions.ToInteger(dataTable.Rows[num9][1]);
							shopDiscountSharingAttrDisc2.DiscountID = Conversions.ToInteger(dataTable.Rows[num9][0]);
							shopDiscountSharingAttrDisc2.DiscountType = Conversions.ToString(dataTable.Rows[num9][4]);
							shopDiscountSharingAttrDisc2.ShopShare = Conversions.ToDecimal(dataTable.Rows[num9][5]);
							shopDiscountSharingAttrDisc2.HOShare = Conversions.ToDecimal(dataTable.Rows[num9][6]);
							shopDiscountSharingAttrDisc2.Comments = Conversions.ToString(dataTable.Rows[num9][7]);
							shopDiscountSharingAttrDisc2.StartDate = Conversions.ToDate(dataTable.Rows[num9][8]);
							shopDiscountSharingAttrDisc2.StartDateForUpdate = Conversions.ToDate(dataTable.Rows[num9][10]);
							shopDiscountSharingAttrDisc2.Attribute_id = Conversions.ToInteger(dataTable.Rows[num9][3]);
							shopDiscountSharingAttrDisc.ShopDiscountSharingListsAttr.Add(shopDiscountSharingAttrDisc2);
							shopDiscountSharingAttrDisc2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
							shopDiscountSharingAttrDisc2.EnteredDate = CBOCollectionDAL.GetServerDateTime();
							shopDiscountSharingAttrDisc2.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
							shopDiscountSharingAttrDisc2.EditedDate = CBOCollectionDAL.GetServerDateTime();
						}
						else
						{
							num2++;
						}
						num9++;
					}
					if (dataTable.Rows.Count == num2)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Selected source shop doesn't have any configurations to transfer.");
						return false;
					}
					num4++;
				}
				shopDiscountSharingAttrDisc.ActivityLog.ShopID = -1;
				shopDiscountSharingAttrDisc.ActivityLog.ScreenTitle = "Import Discount Configurations";
				shopDiscountSharingAttrDisc.ActivityLog.LogGroup = "Configuration";
				shopDiscountSharingAttrDisc.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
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
			if (lstDestShop.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Select Destination shop(s) to transfer configurations");
				return false;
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			grdAttrDiscConfig.DataSource = null;
			FillCombos();
			dtpStartDate.Value = DateTime.Now;
			lstDestShop.ListItem.DataSource = null;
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
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
			btnUpdate.Enabled = false;
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnNew.Enabled = false;
			btnCancel.Enabled = false;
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

	private void frmImportDiscountConfigurations_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmImportDiscountConfigurations_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Export Franchise Discount Data");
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
			throw ex4;
		}
	}

	private void frmImportDiscountConfigurations_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.ReadOnly);
			lstDestShop.lblCount.Visible = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbSourceShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbSourceShop.SelectedIndex != 0)
			{
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Shop ID] <>", cmbSourceShop.SelectedValue), " and [Owner Ship] = 1")));
				objDataTable = filterDataFromDataTable.ToTable();
				lstDestShop.ListItem.DataSource = null;
				lstDestShop.ListItem.DisplayMember = "Shop";
				lstDestShop.ListItem.ValueMember = "Shop ID";
				lstDestShop.ListItem.DataSource = objDataTable;
				DataTable dataTable = new DataTable();
				dataTable = new ShopDiscountSharingDAL().GetAllAttrDisc(Conversions.ToInteger(cmbSourceShop.SelectedValue), 0, "Utility");
				grdAttrDiscConfig.DataSource = dataTable;
				grdAttrDiscConfig.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				grdAttrDiscConfig.DataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnImportConfig_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate() && FillModel1(lstDestShop.SelectedIDs) && UpdateAttrDisc(mobjShopDiscountSharingModelAttrDisc))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Configuration bas been transferred successfully.");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool UpdateAttrDisc(ShopDiscountSharingAttrDisc objShopDiscountSharing)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime t = default(DateTime);
			foreach (ShopDiscountSharingAttrDisc item in objShopDiscountSharing.ShopDiscountSharingListsAttr)
			{
				string text = " select start_date from tblDefShopCommissionSharingAttrBased where end_date is null and shop_id = " + Conversions.ToString(item.Shop.ShopID) + " and discount_id = " + Conversions.ToString(item.DiscountID) + " and attribute_id = " + Conversions.ToString(item.Attribute_id) + " ";
				string text2 = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text.ToString(), null));
				if (text2 != null)
				{
					t = Convert.ToDateTime(text2);
				}
				DateTime t2 = Convert.ToDateTime(Strings.Format(dtpStartDate.Value, "yyyy/MM/dd"));
				if (text2 != null)
				{
					if (DateTime.Compare(t2, t) > 0)
					{
						t2 = t2.AddDays(-1.0);
						text = "update tblDefShopCommissionSharingAttrBased  set end_date =  '" + Conversions.ToString(t2) + " 23:59:59'  , editedby =  '" + Conversions.ToString(item.EditedBy) + "'  , editeddate =  '" + Conversions.ToString(item.EditedDate) + "'  where shop_id = '" + Conversions.ToString(item.Shop.ShopID) + "'  and discount_id = '" + Conversions.ToString(item.DiscountID) + "'  and end_date is null  and attribute_id = " + Conversions.ToString(item.Attribute_id) + " ";
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						objShopDiscountSharing.ActivityLog.SQLType = "UPDATE";
						objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
						objShopDiscountSharing.ActivityLog.SQL = text;
						objShopDiscountSharing.ActivityLog.ShopID = item.Shop.ShopID;
						UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
						text = "INSERT INTO tblDefShopCommissionSharingAttrBased (shop_id, discount_id, comments, discount_percentage, start_date,attribute_id, EnteredBy, EnteredDate )  VALUES ('" + Conversions.ToString(item.Shop.ShopID) + "','" + Conversions.ToString(item.DiscountID) + "','" + item.Comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(item.ShopShare) + "','" + Strings.Format(dtpStartDate.Value, "yyyy/MM/dd") + " 00:00:00'," + Conversions.ToString(item.Attribute_id) + ", " + Conversions.ToString(item.EnteredBy) + ", '" + Conversions.ToString(item.EnteredDate) + "') Select Ident_Current('tblDefShopCommissionSharingAttrBased')";
						int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
						text = "INSERT INTO tblDefShopCommissionSharingAttrBased (shop_commision_id, shop_id, discount_id, comments, discount_percentage, start_date,attribute_id, EnteredBy, EnteredDate )  VALUES (" + Conversions.ToString(num) + ",'" + Conversions.ToString(item.Shop.ShopID) + "','" + Conversions.ToString(item.DiscountID) + "','" + item.Comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(item.ShopShare) + "','" + Strings.Format(dtpStartDate.Value, "yyyy/MM/dd") + " 00:00:00'," + Conversions.ToString(item.Attribute_id) + ", " + Conversions.ToString(item.EnteredBy) + ", '" + Conversions.ToString(item.EnteredDate) + "')";
						objShopDiscountSharing.ActivityLog.SQLType = "INSERT";
						objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
						objShopDiscountSharing.ActivityLog.SQL = text;
						objShopDiscountSharing.ActivityLog.ShopID = item.Shop.ShopID;
						UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
					}
					else
					{
						if (DateTime.Compare(t2, t) != 0)
						{
							DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
							DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Shop ID] =" + Conversions.ToString(item.Shop.ShopID));
							ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Start date of last configuration of discount for ", filterDataFromDataTable.ToTable().Rows[0]["Shop Name"]), " is greater than the start date of configuration being transferred.")));
							return false;
						}
						text = "update tblDefShopCommissionSharingAttrBased  set discount_percentage =  '" + Conversions.ToString(item.ShopShare) + "'  , editedby =  '" + Conversions.ToString(item.EditedBy) + "'  , editeddate =  '" + Conversions.ToString(item.EditedDate) + "'  where shop_id = '" + Conversions.ToString(item.Shop.ShopID) + "'  and discount_id = '" + Conversions.ToString(item.DiscountID) + "'  and attribute_id = " + Conversions.ToString(item.Attribute_id) + " ";
						string commandText2 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						objShopDiscountSharing.ActivityLog.SQLType = "UPDATE";
						objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
						objShopDiscountSharing.ActivityLog.SQL = text;
						objShopDiscountSharing.ActivityLog.ShopID = item.Shop.ShopID;
						UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
					}
				}
				else
				{
					text = "INSERT INTO tblDefShopCommissionSharingAttrBased (shop_id, discount_id, comments, discount_percentage, start_date,attribute_id, EnteredBy, EnteredDate )  VALUES ('" + Conversions.ToString(item.Shop.ShopID) + "','" + Conversions.ToString(item.DiscountID) + "','" + item.Comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(item.ShopShare) + "','" + Strings.Format(dtpStartDate.Value, "yyyy/MM/dd") + " 00:00:00'," + Conversions.ToString(item.Attribute_id) + ", " + Conversions.ToString(item.EnteredBy) + ", '" + Conversions.ToString(item.EnteredDate) + "') Select Ident_Current('tblDefShopCommissionSharingAttrBased')";
					int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
					text = "INSERT INTO tblDefShopCommissionSharingAttrBased (shop_commision_id, shop_id, discount_id, comments, discount_percentage, start_date,attribute_id, EnteredBy, EnteredDate )  VALUES (" + Conversions.ToString(num2) + ",'" + Conversions.ToString(item.Shop.ShopID) + "','" + Conversions.ToString(item.DiscountID) + "','" + item.Comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(item.ShopShare) + "','" + Strings.Format(dtpStartDate.Value, "yyyy/MM/dd") + " 00:00:00'," + Conversions.ToString(item.Attribute_id) + ", " + Conversions.ToString(item.EnteredBy) + ", '" + Conversions.ToString(item.EnteredDate) + "')";
					objShopDiscountSharing.ActivityLog.SQLType = "INSERT";
					objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
					objShopDiscountSharing.ActivityLog.SQL = text;
					objShopDiscountSharing.ActivityLog.ShopID = item.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
				}
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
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
	}
}
