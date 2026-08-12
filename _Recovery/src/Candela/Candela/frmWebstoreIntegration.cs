using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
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
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmWebstoreIntegration : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabWebstoreIntegration")]
	private TabControl _TabWebstoreIntegration;

	[AccessedThroughProperty("TabpgConfigurations")]
	private TabPage _TabpgConfigurations;

	[AccessedThroughProperty("cbx_importOrders")]
	private CheckBox _cbx_importOrders;

	[AccessedThroughProperty("cbx_transferSales")]
	private CheckBox _cbx_transferSales;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lbl_saleTransferStatus")]
	private Label _lbl_saleTransferStatus;

	[AccessedThroughProperty("lbl_ordersStatus")]
	private Label _lbl_ordersStatus;

	[AccessedThroughProperty("btn_Sync")]
	private Button _btn_Sync;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rbtn_incremental")]
	private RadioButton _rbtn_incremental;

	[AccessedThroughProperty("rbtn_Complete")]
	private RadioButton _rbtn_Complete;

	[AccessedThroughProperty("lbl_ConfigTransferStatus")]
	private Label _lbl_ConfigTransferStatus;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabWebstore")]
	private TabControl _TabWebstore;

	[AccessedThroughProperty("tabPgDeployment")]
	private TabPage _tabPgDeployment;

	[AccessedThroughProperty("grpProgress")]
	private GroupBox _grpProgress;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("grdEmail")]
	private GridEX _grdEmail;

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

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("grpGrid")]
	private GroupBox _grpGrid;

	[AccessedThroughProperty("gridConfigTables")]
	private GridEX _gridConfigTables;

	[AccessedThroughProperty("ProgressBar")]
	private ProgressBar _ProgressBar;

	[AccessedThroughProperty("grpProgressBar")]
	private GroupBox _grpProgressBar;

	[AccessedThroughProperty("lbl_status")]
	private Label _lbl_status;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	private string scriptsPath;

	private string CON_STR_Webstore;

	private int counter;

	private DataTable dtable;

	internal virtual TabControl TabWebstoreIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabWebstoreIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabWebstoreIntegration_SelectedIndexChanged;
			if (_TabWebstoreIntegration != null)
			{
				_TabWebstoreIntegration.SelectedIndexChanged -= value2;
			}
			_TabWebstoreIntegration = value;
			if (_TabWebstoreIntegration != null)
			{
				_TabWebstoreIntegration.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabpgConfigurations
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgConfigurations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgConfigurations = value;
		}
	}

	internal virtual CheckBox cbx_importOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _cbx_importOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cbx_importOrders = value;
		}
	}

	internal virtual CheckBox cbx_transferSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _cbx_transferSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cbx_transferSales = value;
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

	internal virtual Label lbl_saleTransferStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_saleTransferStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_saleTransferStatus = value;
		}
	}

	internal virtual Label lbl_ordersStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_ordersStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_ordersStatus = value;
		}
	}

	internal virtual Button btn_Sync
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Sync;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Sync_Click;
			if (_btn_Sync != null)
			{
				_btn_Sync.Click -= value2;
			}
			_btn_Sync = value;
			if (_btn_Sync != null)
			{
				_btn_Sync.Click += value2;
			}
		}
	}

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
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

	internal virtual RadioButton rbtn_incremental
	{
		[DebuggerNonUserCode]
		get
		{
			return _rbtn_incremental;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rbtn_incremental = value;
		}
	}

	internal virtual RadioButton rbtn_Complete
	{
		[DebuggerNonUserCode]
		get
		{
			return _rbtn_Complete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rbtn_Complete_CheckedChanged;
			if (_rbtn_Complete != null)
			{
				_rbtn_Complete.CheckedChanged -= value2;
			}
			_rbtn_Complete = value;
			if (_rbtn_Complete != null)
			{
				_rbtn_Complete.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lbl_ConfigTransferStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_ConfigTransferStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_ConfigTransferStatus = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox1_CheckedChanged;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged -= value2;
			}
			_CheckBox1 = value;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged += value2;
			}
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

	internal virtual TabControl TabWebstore
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabWebstore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabWebstore = value;
		}
	}

	internal virtual TabPage tabPgDeployment
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabPgDeployment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabPgDeployment = value;
		}
	}

	internal virtual GroupBox grpProgress
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProgress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProgress = value;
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

	internal virtual ProgressBar ProgressBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar1 = value;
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

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Button Button11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button11_Click;
			if (_Button11 != null)
			{
				_Button11.Click -= value2;
			}
			_Button11 = value;
			if (_Button11 != null)
			{
				_Button11.Click += value2;
			}
		}
	}

	internal virtual GridEX grdEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdEmail_LinkClicked;
			if (_grdEmail != null)
			{
				_grdEmail.LinkClicked -= value2;
			}
			_grdEmail = value;
			if (_grdEmail != null)
			{
				_grdEmail.LinkClicked += value2;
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
			EventHandler value2 = btnUpdate_Click;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual GroupBox grpGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpGrid = value;
		}
	}

	internal virtual GridEX gridConfigTables
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridConfigTables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gridConfigTables = value;
		}
	}

	internal virtual ProgressBar ProgressBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar = value;
		}
	}

	internal virtual GroupBox grpProgressBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProgressBar = value;
		}
	}

	internal virtual Label lbl_status
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbl_status;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbl_status = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmWebstoreIntegration));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.TabWebstoreIntegration = new System.Windows.Forms.TabControl();
		this.TabpgConfigurations = new System.Windows.Forms.TabPage();
		this.grpProgressBar = new System.Windows.Forms.GroupBox();
		this.lbl_status = new System.Windows.Forms.Label();
		this.ProgressBar = new System.Windows.Forms.ProgressBar();
		this.grpGrid = new System.Windows.Forms.GroupBox();
		this.gridConfigTables = new Janus.Windows.GridEX.GridEX();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rbtn_incremental = new System.Windows.Forms.RadioButton();
		this.rbtn_Complete = new System.Windows.Forms.RadioButton();
		this.lbl_ConfigTransferStatus = new System.Windows.Forms.Label();
		this.lblTitle = new System.Windows.Forms.Label();
		this.btn_Sync = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lbl_saleTransferStatus = new System.Windows.Forms.Label();
		this.lbl_ordersStatus = new System.Windows.Forms.Label();
		this.cbx_importOrders = new System.Windows.Forms.CheckBox();
		this.cbx_transferSales = new System.Windows.Forms.CheckBox();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.TabWebstore = new System.Windows.Forms.TabControl();
		this.tabPgDeployment = new System.Windows.Forms.TabPage();
		this.grpProgress = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.ProgressBar1 = new System.Windows.Forms.ProgressBar();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Button11 = new System.Windows.Forms.Button();
		this.grdEmail = new Janus.Windows.GridEX.GridEX();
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
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label3 = new System.Windows.Forms.Label();
		this.TabWebstoreIntegration.SuspendLayout();
		this.TabpgConfigurations.SuspendLayout();
		this.grpProgressBar.SuspendLayout();
		this.grpGrid.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.gridConfigTables).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabWebstore.SuspendLayout();
		this.tabPgDeployment.SuspendLayout();
		this.grpProgress.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdEmail).BeginInit();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.TabWebstoreIntegration.Controls.Add(this.TabpgConfigurations);
		this.TabWebstoreIntegration.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabWebstoreIntegration = this.TabWebstoreIntegration;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		tabWebstoreIntegration.Location = location;
		System.Windows.Forms.TabControl tabWebstoreIntegration2 = this.TabWebstoreIntegration;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabWebstoreIntegration2.Margin = margin;
		this.TabWebstoreIntegration.Name = "TabWebstoreIntegration";
		System.Windows.Forms.TabControl tabWebstoreIntegration3 = this.TabWebstoreIntegration;
		location = new System.Drawing.Point(0, 0);
		tabWebstoreIntegration3.Padding = location;
		this.TabWebstoreIntegration.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabWebstoreIntegration4 = this.TabWebstoreIntegration;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		tabWebstoreIntegration4.Size = size;
		this.TabWebstoreIntegration.TabIndex = 0;
		this.TabpgConfigurations.BackColor = System.Drawing.SystemColors.Control;
		this.TabpgConfigurations.Controls.Add(this.grpProgressBar);
		this.TabpgConfigurations.Controls.Add(this.grpGrid);
		this.TabpgConfigurations.Controls.Add(this.CheckBox1);
		this.TabpgConfigurations.Controls.Add(this.GroupBox1);
		this.TabpgConfigurations.Controls.Add(this.lblTitle);
		this.TabpgConfigurations.Controls.Add(this.btn_Sync);
		this.TabpgConfigurations.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabpgConfigurations = this.TabpgConfigurations;
		location = new System.Drawing.Point(4, 22);
		tabpgConfigurations.Location = location;
		System.Windows.Forms.TabPage tabpgConfigurations2 = this.TabpgConfigurations;
		margin = new System.Windows.Forms.Padding(0);
		tabpgConfigurations2.Margin = margin;
		this.TabpgConfigurations.Name = "TabpgConfigurations";
		System.Windows.Forms.TabPage tabpgConfigurations3 = this.TabpgConfigurations;
		size = new System.Drawing.Size(1020, 535);
		tabpgConfigurations3.Size = size;
		this.TabpgConfigurations.TabIndex = 0;
		this.TabpgConfigurations.Text = "Webstore Integration";
		this.grpProgressBar.Controls.Add(this.lbl_status);
		this.grpProgressBar.Controls.Add(this.ProgressBar);
		this.grpProgressBar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox = this.grpProgressBar;
		location = new System.Drawing.Point(10, 324);
		groupBox.Location = location;
		this.grpProgressBar.Name = "grpProgressBar";
		System.Windows.Forms.GroupBox groupBox2 = this.grpProgressBar;
		size = new System.Drawing.Size(513, 68);
		groupBox2.Size = size;
		this.grpProgressBar.TabIndex = 26;
		this.grpProgressBar.TabStop = false;
		this.grpProgressBar.Text = "Status";
		this.grpProgressBar.Visible = false;
		this.lbl_status.AutoSize = true;
		System.Windows.Forms.Label label = this.lbl_status;
		location = new System.Drawing.Point(11, 47);
		label.Location = location;
		this.lbl_status.Name = "lbl_status";
		System.Windows.Forms.Label label2 = this.lbl_status;
		size = new System.Drawing.Size(0, 13);
		label2.Size = size;
		this.lbl_status.TabIndex = 27;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar;
		location = new System.Drawing.Point(8, 20);
		progressBar.Location = location;
		this.ProgressBar.Maximum = 50;
		this.ProgressBar.Name = "ProgressBar";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar;
		size = new System.Drawing.Size(497, 23);
		progressBar2.Size = size;
		this.ProgressBar.TabIndex = 24;
		this.grpGrid.Controls.Add(this.gridConfigTables);
		this.grpGrid.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox3 = this.grpGrid;
		location = new System.Drawing.Point(529, 43);
		groupBox3.Location = location;
		this.grpGrid.Name = "grpGrid";
		System.Windows.Forms.GroupBox groupBox4 = this.grpGrid;
		size = new System.Drawing.Size(480, 471);
		groupBox4.Size = size;
		this.grpGrid.TabIndex = 23;
		this.grpGrid.TabStop = false;
		this.grpGrid.Visible = false;
		this.gridConfigTables.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.gridConfigTables.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.gridConfigTables.AutomaticSort = false;
		gridEXLayout.LayoutString = resources.GetString("gridConfigTables_DesignTimeLayout.LayoutString");
		this.gridConfigTables.DesignTimeLayout = gridEXLayout;
		this.gridConfigTables.EmptyRows = true;
		this.gridConfigTables.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.gridConfigTables.GroupByBoxVisible = false;
		this.gridConfigTables.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.gridConfigTables;
		location = new System.Drawing.Point(8, 47);
		gridEX.Location = location;
		this.gridConfigTables.Name = "gridConfigTables";
		this.gridConfigTables.RecordNavigator = true;
		this.gridConfigTables.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.gridConfigTables;
		size = new System.Drawing.Size(462, 413);
		gridEX2.Size = size;
		this.gridConfigTables.TabIndex = 24;
		this.gridConfigTables.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.gridConfigTables.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.CheckBox1.AutoSize = true;
		this.CheckBox1.Checked = true;
		this.CheckBox1.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox1;
		location = new System.Drawing.Point(35, 78);
		checkBox.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox1;
		size = new System.Drawing.Size(130, 17);
		checkBox2.Size = size;
		this.CheckBox1.TabIndex = 2;
		this.CheckBox1.Text = "Transfer Configuration";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.rbtn_incremental);
		this.GroupBox1.Controls.Add(this.rbtn_Complete);
		this.GroupBox1.Controls.Add(this.lbl_ConfigTransferStatus);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(10, 79);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(338, 53);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 20;
		this.GroupBox1.TabStop = false;
		this.rbtn_incremental.AutoSize = true;
		this.rbtn_incremental.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rbtn_incremental;
		location = new System.Drawing.Point(44, 25);
		radioButton.Location = location;
		this.rbtn_incremental.Name = "rbtn_incremental";
		System.Windows.Forms.RadioButton radioButton2 = this.rbtn_incremental;
		size = new System.Drawing.Size(80, 17);
		radioButton2.Size = size;
		this.rbtn_incremental.TabIndex = 0;
		this.rbtn_incremental.TabStop = true;
		this.rbtn_incremental.Text = "Incremental";
		this.rbtn_incremental.UseVisualStyleBackColor = true;
		this.rbtn_Complete.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rbtn_Complete;
		location = new System.Drawing.Point(160, 25);
		radioButton3.Location = location;
		this.rbtn_Complete.Name = "rbtn_Complete";
		System.Windows.Forms.RadioButton radioButton4 = this.rbtn_Complete;
		size = new System.Drawing.Size(69, 17);
		radioButton4.Size = size;
		this.rbtn_Complete.TabIndex = 0;
		this.rbtn_Complete.Text = "Complete";
		this.rbtn_Complete.UseVisualStyleBackColor = true;
		this.lbl_ConfigTransferStatus.AutoSize = true;
		this.lbl_ConfigTransferStatus.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label3 = this.lbl_ConfigTransferStatus;
		location = new System.Drawing.Point(262, 25);
		label3.Location = location;
		this.lbl_ConfigTransferStatus.Name = "lbl_ConfigTransferStatus";
		System.Windows.Forms.Label label4 = this.lbl_ConfigTransferStatus;
		size = new System.Drawing.Size(0, 13);
		label4.Size = size;
		this.lbl_ConfigTransferStatus.TabIndex = 1;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.AutoSize = true;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.lblTitle;
		location = new System.Drawing.Point(6, 6);
		label5.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label6 = this.lblTitle;
		size = new System.Drawing.Size(284, 24);
		label6.Size = size;
		this.lblTitle.TabIndex = 19;
		this.lblTitle.Tag = "";
		this.lblTitle.Text = "Webstore Integration Process";
		System.Windows.Forms.Button button = this.btn_Sync;
		location = new System.Drawing.Point(247, 267);
		button.Location = location;
		this.btn_Sync.Name = "btn_Sync";
		System.Windows.Forms.Button button2 = this.btn_Sync;
		size = new System.Drawing.Size(101, 42);
		button2.Size = size;
		this.btn_Sync.TabIndex = 2;
		this.btn_Sync.Text = "Synchronise";
		this.btn_Sync.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.lbl_saleTransferStatus);
		this.GroupBox2.Controls.Add(this.lbl_ordersStatus);
		this.GroupBox2.Controls.Add(this.cbx_importOrders);
		this.GroupBox2.Controls.Add(this.cbx_transferSales);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(10, 138);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(338, 107);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.lbl_saleTransferStatus.AutoSize = true;
		this.lbl_saleTransferStatus.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label7 = this.lbl_saleTransferStatus;
		location = new System.Drawing.Point(260, 27);
		label7.Location = location;
		this.lbl_saleTransferStatus.Name = "lbl_saleTransferStatus";
		System.Windows.Forms.Label label8 = this.lbl_saleTransferStatus;
		size = new System.Drawing.Size(0, 13);
		label8.Size = size;
		this.lbl_saleTransferStatus.TabIndex = 1;
		this.lbl_ordersStatus.AutoSize = true;
		this.lbl_ordersStatus.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		System.Windows.Forms.Label label9 = this.lbl_ordersStatus;
		location = new System.Drawing.Point(262, 63);
		label9.Location = location;
		this.lbl_ordersStatus.Name = "lbl_ordersStatus";
		System.Windows.Forms.Label label10 = this.lbl_ordersStatus;
		size = new System.Drawing.Size(0, 13);
		label10.Size = size;
		this.lbl_ordersStatus.TabIndex = 1;
		this.cbx_importOrders.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.cbx_importOrders;
		location = new System.Drawing.Point(25, 63);
		checkBox3.Location = location;
		this.cbx_importOrders.Name = "cbx_importOrders";
		System.Windows.Forms.CheckBox checkBox4 = this.cbx_importOrders;
		size = new System.Drawing.Size(115, 17);
		checkBox4.Size = size;
		this.cbx_importOrders.TabIndex = 0;
		this.cbx_importOrders.Text = "Import Web Orders";
		this.cbx_importOrders.UseVisualStyleBackColor = true;
		this.cbx_transferSales.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.cbx_transferSales;
		location = new System.Drawing.Point(25, 27);
		checkBox5.Location = location;
		this.cbx_transferSales.Name = "cbx_transferSales";
		System.Windows.Forms.CheckBox checkBox6 = this.cbx_transferSales;
		size = new System.Drawing.Size(94, 17);
		checkBox6.Size = size;
		this.cbx_transferSales.TabIndex = 0;
		this.cbx_transferSales.Text = "Transfer Sales";
		this.cbx_transferSales.UseVisualStyleBackColor = true;
		this.TabPage1.Controls.Add(this.TabWebstore);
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
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Deployment Scripts";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.TabWebstore.Controls.Add(this.tabPgDeployment);
		System.Windows.Forms.TabControl tabWebstore = this.TabWebstore;
		location = new System.Drawing.Point(-5, -27);
		tabWebstore.Location = location;
		System.Windows.Forms.TabControl tabWebstore2 = this.TabWebstore;
		margin = new System.Windows.Forms.Padding(0);
		tabWebstore2.Margin = margin;
		this.TabWebstore.Name = "TabWebstore";
		System.Windows.Forms.TabControl tabWebstore3 = this.TabWebstore;
		location = new System.Drawing.Point(0, 0);
		tabWebstore3.Padding = location;
		this.TabWebstore.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabWebstore4 = this.TabWebstore;
		size = new System.Drawing.Size(1028, 561);
		tabWebstore4.Size = size;
		this.TabWebstore.TabIndex = 16;
		this.tabPgDeployment.Controls.Add(this.grpProgress);
		this.tabPgDeployment.Controls.Add(this.GroupBox3);
		this.tabPgDeployment.Controls.Add(this.grdEmail);
		System.Windows.Forms.TabPage tabPage4 = this.tabPgDeployment;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		System.Windows.Forms.TabPage tabPage5 = this.tabPgDeployment;
		margin = new System.Windows.Forms.Padding(0);
		tabPage5.Margin = margin;
		this.tabPgDeployment.Name = "tabPgDeployment";
		System.Windows.Forms.TabPage tabPage6 = this.tabPgDeployment;
		size = new System.Drawing.Size(1020, 535);
		tabPage6.Size = size;
		this.tabPgDeployment.TabIndex = 0;
		this.tabPgDeployment.Text = "WebStore Deployment";
		this.tabPgDeployment.UseVisualStyleBackColor = true;
		this.grpProgress.Controls.Add(this.Label2);
		this.grpProgress.Controls.Add(this.Label1);
		this.grpProgress.Controls.Add(this.ProgressBar1);
		System.Windows.Forms.GroupBox groupBox9 = this.grpProgress;
		location = new System.Drawing.Point(282, 200);
		groupBox9.Location = location;
		this.grpProgress.Name = "grpProgress";
		System.Windows.Forms.GroupBox groupBox10 = this.grpProgress;
		size = new System.Drawing.Size(308, 72);
		groupBox10.Size = size;
		this.grpProgress.TabIndex = 17;
		this.grpProgress.TabStop = false;
		this.grpProgress.Text = "Updating...";
		this.grpProgress.Visible = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(93, 45);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(0, 13);
		label12.Size = size;
		this.Label2.TabIndex = 18;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label1;
		location = new System.Drawing.Point(38, 45);
		label13.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label14 = this.Label1;
		size = new System.Drawing.Size(0, 13);
		label14.Size = size;
		this.Label1.TabIndex = 17;
		System.Windows.Forms.ProgressBar progressBar3 = this.ProgressBar1;
		location = new System.Drawing.Point(38, 19);
		progressBar3.Location = location;
		this.ProgressBar1.Name = "ProgressBar1";
		System.Windows.Forms.ProgressBar progressBar4 = this.ProgressBar1;
		size = new System.Drawing.Size(251, 23);
		progressBar4.Size = size;
		this.ProgressBar1.TabIndex = 16;
		this.GroupBox3.Controls.Add(this.TextBox1);
		this.GroupBox3.Controls.Add(this.Button11);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox3;
		location = new System.Drawing.Point(62, 3);
		groupBox11.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox3;
		size = new System.Drawing.Size(297, 51);
		groupBox12.Size = size;
		this.GroupBox3.TabIndex = 15;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Change Folder";
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(31, 19);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 14;
		this.TextBox1.Tag = "ReadOnly";
		System.Windows.Forms.Button button3 = this.Button11;
		location = new System.Drawing.Point(249, 19);
		button3.Location = location;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button4 = this.Button11;
		size = new System.Drawing.Size(27, 20);
		button4.Size = size;
		this.Button11.TabIndex = 13;
		this.Button11.Text = "...";
		this.Button11.UseVisualStyleBackColor = true;
		this.grdEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdEmail.AutomaticSort = false;
		gridEXLayout2.LayoutString = resources.GetString("grdEmail_DesignTimeLayout.LayoutString");
		this.grdEmail.DesignTimeLayout = gridEXLayout2;
		this.grdEmail.EmptyRows = true;
		this.grdEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdEmail.GroupByBoxVisible = false;
		this.grdEmail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdEmail;
		location = new System.Drawing.Point(7, 60);
		gridEX3.Location = location;
		this.grdEmail.Name = "grdEmail";
		this.grdEmail.RecordNavigator = true;
		this.grdEmail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdEmail;
		size = new System.Drawing.Size(1006, 435);
		gridEX4.Size = size;
		this.grdEmail.TabIndex = 12;
		this.grdEmail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdEmail.Tag = "NotSearchScreen";
		this.grdEmail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdEmail.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button5.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button6 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button7.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button8 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button9.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button10 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button11.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button12 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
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
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button17.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button19.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button20 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button21.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button22 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button23.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button24 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(0, 562);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel3;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel3 = this.Panel3;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel3.TabIndex = 10;
		this.Label3.AccessibleDescription = "Title";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(6, 16);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(175, 20);
		label16.Size = size;
		this.Label3.TabIndex = 19;
		this.Label3.Tag = "";
		this.Label3.Text = "Configuration Tables";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 746);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.TabWebstoreIntegration);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmWebstoreIntegration";
		this.Text = "frmWebstoreIntegration";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabWebstoreIntegration.ResumeLayout(false);
		this.TabpgConfigurations.ResumeLayout(false);
		this.TabpgConfigurations.PerformLayout();
		this.grpProgressBar.ResumeLayout(false);
		this.grpProgressBar.PerformLayout();
		this.grpGrid.ResumeLayout(false);
		this.grpGrid.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.gridConfigTables).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		this.TabWebstore.ResumeLayout(false);
		this.tabPgDeployment.ResumeLayout(false);
		this.grpProgress.ResumeLayout(false);
		this.grpProgress.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdEmail).EndInit();
		this.Panel3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public frmWebstoreIntegration()
	{
		base.InputLanguageChanging += frmWebstoreIntegration_InputLanguageChanging;
		base.KeyDown += frmWebstoreIntegration_KeyDown;
		base.Load += frmWebstoreIntegration_Load;
		base.Resize += frmWebstoreIntegration_Resize;
		__ENCAddToList(this);
		CON_STR_Webstore = string.Empty;
		InitializeComponent();
		try
		{
			CON_STR_Webstore = ConfigurationManager.ConnectionStrings["CON_STR_Webstore"].ConnectionString;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Webstore connection not defined. ");
			ProjectData.ClearProjectError();
		}
	}

	private void frmWebstoreIntegration_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		e.Cancel = true;
	}

	private void frmWebstoreIntegration_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				btnUpdate.PerformClick();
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

	private void frmWebstoreIntegration_Load(object sender, EventArgs e)
	{
		try
		{
			grdEmail.Visible = false;
			btnUpdate.Focus();
			GetAllRecords("Pending");
			scriptsPath = ModUtlVariables.gstrReportPath.Substring(0, ModUtlVariables.gstrReportPath.LastIndexOf("\\"));
			TextBox1.Text = scriptsPath + "\\webstore Scripts";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button11_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.RootFolder = Environment.SpecialFolder.Desktop;
		folderBrowserDialog.ShowNewFolderButton = false;
		DialogResult dialogResult = folderBrowserDialog.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			TextBox1.Text = folderBrowserDialog.SelectedPath;
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			Update1();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmWebstoreIntegration_Resize(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Maximized;
	}

	private void btn_Sync_Click(object sender, EventArgs e)
	{
		try
		{
			btn_Sync.Enabled = false;
			if (Operators.CompareString(CON_STR_Webstore, "", TextCompare: false) == 0)
			{
				throw new Exception("Webstore connection not defined. ");
			}
			if ((!CheckBox1.Checked && !cbx_importOrders.Checked && !cbx_transferSales.Checked) ? true : false)
			{
				throw new Exception("Please select an option first. ");
			}
			OfflinePOSConfigDAL offlinePOSConfigDAL = new OfflinePOSConfigDAL();
			btnExit.Enabled = false;
			if (rbtn_Complete.Checked)
			{
				CompleteDataTransfer();
			}
			if (rbtn_incremental.Checked)
			{
				lbl_ConfigTransferStatus.Text = "";
				ModUtlGlobalFunctions.ShowProgressBar("In Progress", this);
				lbl_ConfigTransferStatus.Text = "In Progress....";
				if (offlinePOSConfigDAL.IncrementalTransfer(CON_STR_Webstore, SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
				{
					lbl_ConfigTransferStatus.Text = "Transferred";
					ModUtlGlobalFunctions.ShowConfirmationMessage("Configurations transferred sucessfully", MessageBoxDefaultButton.Button1);
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				else
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					lbl_ConfigTransferStatus.Text = "Not Found";
					ModUtlGlobalFunctions.ShowInformationMessage("No configurations found but featured products transferred. ");
				}
			}
			if (cbx_transferSales.Checked)
			{
				lbl_saleTransferStatus.Text = "";
				frmProgressBar_Dynamic frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Connecting...");
				lbl_saleTransferStatus.Text = "Calculating....";
				if (offlinePOSConfigDAL.TransferSales(CON_STR_Webstore, SQLHelper.CON_STR, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ref frmPrgBar))
				{
					lbl_saleTransferStatus.Text = "Sent";
				}
				else
				{
					lbl_saleTransferStatus.Text = "Not Found";
				}
			}
			if (cbx_importOrders.Checked)
			{
				lbl_ordersStatus.Text = "";
				frmProgressBar_Dynamic frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Connecting...");
				lbl_ordersStatus.Text = "Calculating....";
				if (offlinePOSConfigDAL.GetWebOrders(SQLHelper.CON_STR, CON_STR_Webstore, ref frmPrgBar))
				{
					lbl_ordersStatus.Text = "Recieved";
				}
				else
				{
					lbl_ordersStatus.Text = "Not Found";
				}
			}
			btnExit.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			if (rbtn_incremental.Checked | rbtn_Complete.Checked)
			{
				lbl_ConfigTransferStatus.Text = "Failed";
			}
			if (cbx_transferSales.Checked)
			{
				lbl_saleTransferStatus.Text = "Failed";
			}
			if (cbx_importOrders.Checked)
			{
				lbl_ordersStatus.Text = "Failed";
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
			ProjectData.ClearProjectError();
		}
		finally
		{
			btnExit.Enabled = true;
			btn_Sync.Enabled = true;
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

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (CheckBox1.Checked)
			{
				GroupBox1.Enabled = true;
				rbtn_incremental.Checked = true;
			}
			else
			{
				GroupBox1.Enabled = false;
				rbtn_Complete.Checked = false;
				rbtn_incremental.Checked = false;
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

	private void TabWebstoreIntegration_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(TabWebstoreIntegration.SelectedTab.Name, "TabPage1", TextCompare: false) == 0)
			{
				btnUpdate.Enabled = true;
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdEmail_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if ((Operators.CompareString(grdEmail.CurrentRow.Cells[2].Text, "Error", TextCompare: false) == 0) | (Operators.CompareString(grdEmail.CurrentRow.Cells[1].Text, "Not Found.", TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(grdEmail.CurrentRow.Cells[3].Text);
			}
			else if (!((Operators.CompareString(grdEmail.CurrentRow.Cells[2].Text, "", TextCompare: false) == 0) | (Operators.CompareString(grdEmail.CurrentRow.Cells[1].Text, "", TextCompare: false) == 0)))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(grdEmail.CurrentRow.Cells[3].Text);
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

	private void rbtn_Complete_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rbtn_Complete.Checked)
			{
				grpGrid.Visible = true;
			}
			else
			{
				grpGrid.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
			OfflinePOSConfigDAL offlinePOSConfigDAL = new OfflinePOSConfigDAL();
			dtable = offlinePOSConfigDAL.GetTablesList(Condition);
			gridConfigTables.DataSource = dtable;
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
			if (Operators.CompareString(CON_STR_Webstore, "", TextCompare: false) == 0)
			{
				throw new Exception("Webstore connection not defined. ");
			}
			Bind();
			grdEmail.Visible = true;
			if (VarifyFiles())
			{
				ProgressBar1.Maximum = grdEmail.GetRows().Length;
				grpProgress.Text = "Executing Scripts...";
				grpProgress.BringToFront();
				grpProgress.Visible = true;
				Label1.Text = "Executing";
				GridEXRow[] rows = grdEmail.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					string fileName = TextBox1.Text.Trim() + "\\" + gridEXRow.Cells[0].Text.Trim();
					Label2.Text = gridEXRow.Cells[0].Text;
					FileInfo fileInfo = new FileInfo(fileName);
					string commandText = fileInfo.OpenText().ReadToEnd();
					gridEXRow.BeginEdit();
					try
					{
						if (SQLHelper.ExecuteNonQuery(CON_STR_Webstore, CommandType.Text, commandText, null))
						{
							gridEXRow.Cells[2].Value = "Complete";
							gridEXRow.Cells[3].Value = "Executed successfully";
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						gridEXRow.Cells[2].Value = "Error";
						gridEXRow.Cells[3].Value = ex2.Message.ToString();
						grdEmail.MoveTo(gridEXRow);
						gridEXRow.EndEdit();
						btnUpdate.Enabled = true;
						grpProgress.Visible = false;
						grpProgress.SendToBack();
						ProgressBar1.Value = 0;
						throw new Exception("Click on the error link to view error detail");
					}
					gridEXRow.EndEdit();
					grdEmail.MoveTo(gridEXRow);
					if (ProgressBar1.Maximum > ProgressBar1.Value)
					{
						ProgressBar1.Value = checked(ProgressBar1.Value + 1);
					}
					Application.DoEvents();
				}
				grpProgress.Visible = false;
				grpProgress.SendToBack();
				ProgressBar1.Value = 0;
				Label1.Text = "";
				Label2.Text = "";
				grdEmail.MoveFirst();
				ModUtlGlobalFunctions.ShowInformationMessage("Database updated successfully.");
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Some files not found please make sure the availability.");
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void Bind()
	{
		try
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(scriptsPath + "\\webstore Scripts\\webstoreDeploymentScriptsList.xml");
			GridEX gridEX = grdEmail;
			gridEX.DataSource = dataSet;
			gridEX.DataMember = "File";
			gridEX = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool VarifyFiles()
	{
		try
		{
			grpProgress.Visible = true;
			ProgressBar1.Maximum = grdEmail.GetRows().Length;
			grpProgress.Text = "Checking Files...";
			grpProgress.BringToFront();
			grpProgress.Visible = true;
			string text = "";
			bool result = true;
			GridEXRow[] rows = grdEmail.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				grdEmail.MoveTo(gridEXRow);
				gridEXRow.BeginEdit();
				text = TextBox1.Text.Trim() + "\\" + gridEXRow.Cells[0].Text.Trim();
				if (File.Exists(text))
				{
					gridEXRow.Cells[1].Value = "Varified";
					gridEXRow.Cells[3].Value = "File is available";
				}
				else
				{
					gridEXRow.Cells[1].Value = "Not Found.";
					gridEXRow.Cells[3].Value = "File does not exist in this folder.";
					result = false;
				}
				gridEXRow.EndEdit();
				if (ProgressBar1.Maximum > ProgressBar1.Value)
				{
					ProgressBar1.Value = checked(ProgressBar1.Value + 1);
				}
				Application.DoEvents();
			}
			grpProgress.Visible = false;
			grpProgress.SendToBack();
			ProgressBar1.Value = 0;
			grdEmail.MoveFirst();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool CompleteDataTransfer()
	{
		checked
		{
			try
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				SqlConnection sqlConnection2 = new SqlConnection(CON_STR_Webstore);
				string text = "";
				if ((Operators.CompareString(sqlConnection.DataSource.ToUpper(), sqlConnection2.DataSource.ToUpper(), TextCompare: false) == 0 && Operators.CompareString(sqlConnection.Database.ToUpper(), sqlConnection2.Database.ToUpper(), TextCompare: false) == 0) ? true : false)
				{
					throw new Exception("Shop server and webstore can not be same.");
				}
				SqlParameter[] commandParameters = new SqlParameter[1] { SQLHelper.CreateParameter("@shopid", SqlDbType.Int, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) };
				SQLHelper.ExecuteNonQuery(sqlConnection.ConnectionString, CommandType.StoredProcedure, "sp_updateConfiguration", commandParameters);
				OfflinePOSConfigDAL offlinePOSConfigDAL = new OfflinePOSConfigDAL();
				grpProgressBar.Visible = true;
				lbl_ConfigTransferStatus.Text = "In Progress....";
				grpProgressBar.Visible = true;
				ProgressBar.Maximum = gridConfigTables.RecordCount;
				GridEXRow[] rows = gridConfigTables.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (Conversions.ToBoolean(gridEXRow.Cells["Transferred"].Value))
					{
						Application.DoEvents();
						ProgressBar.Value++;
						continue;
					}
					Application.DoEvents();
					ProgressBar.Value++;
					lbl_status.Text = gridEXRow.Cells["tableName"].Text.Trim();
					gridConfigTables.MoveTo(gridEXRow);
					offlinePOSConfigDAL.BulkInsert(CON_STR_Webstore, gridEXRow.Cells["tableName"].Text.Trim());
					gridEXRow.BeginEdit();
					gridEXRow.Cells["Transferred"].Value = true;
					gridEXRow.EndEdit();
					Application.DoEvents();
				}
				ProgressBar.Value = 0;
				grpProgressBar.Visible = false;
				lbl_ConfigTransferStatus.Text = "Transferred";
				bool result = default(bool);
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				ProgressBar.Value = 0;
				grpProgressBar.Visible = false;
			}
		}
	}
}
