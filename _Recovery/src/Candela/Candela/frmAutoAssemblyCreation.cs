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
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAutoAssemblyCreation : Form, IGeneral
{
	public enum EunmGrdall
	{
		Productitemid,
		ProductCode,
		ProductName,
		Quantity
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("tabAutoAssembly")]
	private TabControl _tabAutoAssembly;

	[AccessedThroughProperty("tabautoassemblycreation")]
	private TabPage _tabautoassemblycreation;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("btnloaditems")]
	private Button _btnloaditems;

	[AccessedThroughProperty("btnCreate")]
	private Button _btnCreate;

	[AccessedThroughProperty("grpAuto")]
	private GroupBox _grpAuto;

	[AccessedThroughProperty("chkAuto")]
	private CheckBox _chkAuto;

	[AccessedThroughProperty("grpManual")]
	private GroupBox _grpManual;

	[AccessedThroughProperty("cmbCode")]
	private ComboBox _cmbCode;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("lblProducts")]
	private Label _lblProducts;

	private NameValueCollection mobjControlList;

	private SuppPurchaseReturn mobjModelPR;

	private SupplierInvoice mobjModelGRN;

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

	internal virtual TabControl tabAutoAssembly
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabAutoAssembly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabAutoAssembly = value;
		}
	}

	internal virtual TabPage tabautoassemblycreation
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabautoassemblycreation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabautoassemblycreation = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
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

	internal virtual Button btnloaditems
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnloaditems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnloaditems_Click;
			if (_btnloaditems != null)
			{
				_btnloaditems.Click -= value2;
			}
			_btnloaditems = value;
			if (_btnloaditems != null)
			{
				_btnloaditems.Click += value2;
			}
		}
	}

	internal virtual Button btnCreate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCreate_Click;
			if (_btnCreate != null)
			{
				_btnCreate.Click -= value2;
			}
			_btnCreate = value;
			if (_btnCreate != null)
			{
				_btnCreate.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAuto = value;
		}
	}

	internal virtual CheckBox chkAuto
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAuto_CheckedChanged;
			if (_chkAuto != null)
			{
				_chkAuto.CheckedChanged -= value2;
			}
			_chkAuto = value;
			if (_chkAuto != null)
			{
				_chkAuto.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpManual
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpManual = value;
		}
	}

	internal virtual ComboBox cmbCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cmbCode_KeyUp;
			EventHandler value3 = cmbCode_SelectedIndexChanged;
			if (_cmbCode != null)
			{
				_cmbCode.KeyUp -= value2;
				_cmbCode.SelectedIndexChanged -= value3;
			}
			_cmbCode = value;
			if (_cmbCode != null)
			{
				_cmbCode.KeyUp += value2;
				_cmbCode.SelectedIndexChanged += value3;
			}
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

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName = value;
		}
	}

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
			}
		}
	}

	internal virtual Label lblProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProducts = value;
		}
	}

	[DebuggerNonUserCode]
	public frmAutoAssemblyCreation()
	{
		base.FormClosing += frmAutoAssemblyCreation_FormClosing;
		base.KeyDown += frmAutoAssemblyCreation_KeyDown;
		base.KeyUp += frmAutoAssemblyCreation_KeyUp;
		base.Load += frmAutoAssemblyCreation_Load;
		base.Activated += frmAutoAssemblyCreation_Activated;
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
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkAuto = new System.Windows.Forms.CheckBox();
		this.grpManual = new System.Windows.Forms.GroupBox();
		this.cmbCode = new System.Windows.Forms.ComboBox();
		this.lblName = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.grpAuto = new System.Windows.Forms.GroupBox();
		this.btnloaditems = new System.Windows.Forms.Button();
		this.tabAutoAssembly = new System.Windows.Forms.TabControl();
		this.tabautoassemblycreation = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnCreate = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lblProducts = new System.Windows.Forms.Label();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpManual.SuspendLayout();
		this.grpAuto.SuspendLayout();
		this.tabAutoAssembly.SuspendLayout();
		this.tabautoassemblycreation.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		System.Drawing.Point location = new System.Drawing.Point(9, 15);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		System.Drawing.Size size = new System.Drawing.Size(248, 43);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 19;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(105, 16);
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
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.chkAuto);
		this.GroupBox1.Controls.Add(this.grpManual);
		this.GroupBox1.Controls.Add(this.grpAuto);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(3, 8);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1011, 118);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.chkAuto.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkAuto;
		location = new System.Drawing.Point(8, 19);
		checkBox.Location = location;
		this.chkAuto.Name = "chkAuto";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAuto;
		size = new System.Drawing.Size(82, 17);
		checkBox2.Size = size;
		this.chkAuto.TabIndex = 23;
		this.chkAuto.Text = "Auto Create";
		this.chkAuto.UseVisualStyleBackColor = true;
		this.grpManual.Controls.Add(this.lblProducts);
		this.grpManual.Controls.Add(this.UiCtrlProductCode1);
		this.grpManual.Controls.Add(this.cmbCode);
		this.grpManual.Controls.Add(this.lblName);
		this.grpManual.Controls.Add(this.txtName);
		this.grpManual.Controls.Add(this.lblProduct);
		System.Windows.Forms.GroupBox groupBox5 = this.grpManual;
		location = new System.Drawing.Point(398, 0);
		groupBox5.Location = location;
		this.grpManual.Name = "grpManual";
		System.Windows.Forms.GroupBox groupBox6 = this.grpManual;
		size = new System.Drawing.Size(264, 114);
		groupBox6.Size = size;
		this.grpManual.TabIndex = 22;
		this.grpManual.TabStop = false;
		this.grpManual.Text = "Manual Load Products";
		this.cmbCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCode;
		location = new System.Drawing.Point(55, 58);
		comboBox.Location = location;
		this.cmbCode.Name = "cmbCode";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCode;
		size = new System.Drawing.Size(203, 21);
		comboBox2.Size = size;
		this.cmbCode.TabIndex = 7;
		System.Windows.Forms.Label label3 = this.lblName;
		location = new System.Drawing.Point(7, 87);
		label3.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label4 = this.lblName;
		size = new System.Drawing.Size(46, 15);
		label4.Size = size;
		this.lblName.TabIndex = 8;
		this.lblName.Text = "Name";
		System.Windows.Forms.TextBox textBox = this.txtName;
		location = new System.Drawing.Point(55, 85);
		textBox.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		this.txtName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtName;
		size = new System.Drawing.Size(203, 20);
		textBox2.Size = size;
		this.txtName.TabIndex = 9;
		this.txtName.Tag = "";
		System.Windows.Forms.Label label5 = this.lblProduct;
		location = new System.Drawing.Point(6, 61);
		label5.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label6 = this.lblProduct;
		size = new System.Drawing.Size(47, 15);
		label6.Size = size;
		this.lblProduct.TabIndex = 6;
		this.lblProduct.Text = "Code";
		this.grpAuto.Controls.Add(this.GroupBox4);
		this.grpAuto.Controls.Add(this.btnloaditems);
		System.Windows.Forms.GroupBox groupBox7 = this.grpAuto;
		location = new System.Drawing.Point(111, 11);
		groupBox7.Location = location;
		this.grpAuto.Name = "grpAuto";
		System.Windows.Forms.GroupBox groupBox8 = this.grpAuto;
		size = new System.Drawing.Size(264, 103);
		groupBox8.Size = size;
		this.grpAuto.TabIndex = 21;
		this.grpAuto.TabStop = false;
		this.grpAuto.Text = "Auto Load Products";
		this.btnloaditems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnloaditems;
		location = new System.Drawing.Point(133, 64);
		button.Location = location;
		this.btnloaditems.Name = "btnloaditems";
		System.Windows.Forms.Button button2 = this.btnloaditems;
		size = new System.Drawing.Size(124, 33);
		button2.Size = size;
		this.btnloaditems.TabIndex = 20;
		this.btnloaditems.Text = "Load Items";
		this.btnloaditems.UseVisualStyleBackColor = true;
		this.tabAutoAssembly.Controls.Add(this.tabautoassemblycreation);
		System.Windows.Forms.TabControl tabControl = this.tabAutoAssembly;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.tabAutoAssembly.Name = "tabAutoAssembly";
		this.tabAutoAssembly.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabAutoAssembly;
		size = new System.Drawing.Size(1028, 557);
		tabControl2.Size = size;
		this.tabAutoAssembly.TabIndex = 3;
		this.tabautoassemblycreation.Controls.Add(this.GroupBox2);
		this.tabautoassemblycreation.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.tabautoassemblycreation;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabautoassemblycreation.Name = "tabautoassemblycreation";
		System.Windows.Forms.TabPage tabPage2 = this.tabautoassemblycreation;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabautoassemblycreation;
		size = new System.Drawing.Size(1020, 531);
		tabPage3.Size = size;
		this.tabautoassemblycreation.TabIndex = 0;
		this.tabautoassemblycreation.Text = "Auto Assembly Creation";
		this.tabautoassemblycreation.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnCreate);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(1, 132);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 393);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 12;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnCreate;
		location = new System.Drawing.Point(6, 329);
		button3.Location = location;
		this.btnCreate.Name = "btnCreate";
		System.Windows.Forms.Button button4 = this.btnCreate;
		size = new System.Drawing.Size(146, 58);
		button4.Size = size;
		this.btnCreate.TabIndex = 5;
		this.btnCreate.Text = "Create";
		this.btnCreate.UseVisualStyleBackColor = true;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 282);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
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
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1022, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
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
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = true;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = true;
		this.UiCtrlProductCode1.EditMask = null;
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(55, 32);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(203, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 11;
		this.UiCtrlProductCode1.Tag = "IsRequired";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lblProducts.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblProducts;
		location = new System.Drawing.Point(6, 35);
		label7.Location = location;
		this.lblProducts.Name = "lblProducts";
		System.Windows.Forms.Label label8 = this.lblProducts;
		size = new System.Drawing.Size(49, 13);
		label8.Size = size;
		this.lblProducts.TabIndex = 21;
		this.lblProducts.Text = "Products";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 741);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabAutoAssembly);
		this.KeyPreview = true;
		this.Name = "frmAutoAssemblyCreation";
		this.Text = "Auto Assembly Creation";
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpManual.ResumeLayout(false);
		this.grpManual.PerformLayout();
		this.grpAuto.ResumeLayout(false);
		this.tabAutoAssembly.ResumeLayout(false);
		this.tabautoassemblycreation.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns[0].FormatString = "";
		grdAllRecords.RootTable.Columns[0].Visible = false;
		grdAllRecords.RootTable.Columns[1].Width = 120;
		grdAllRecords.RootTable.Columns[1].FormatString = "";
		grdAllRecords.RootTable.Columns[2].Width = 120;
		grdAllRecords.RootTable.Columns[2].FormatString = "";
		grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
		grdAllRecords.RootTable.Columns[3].Width = 60;
		grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
		grdAllRecords.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
		grdAllRecords.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
		try
		{
			grdAllRecords.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
		grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnCreate.Enabled = false;
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0 && ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1 && Conversions.ToDouble(value) != 1.0 && !global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)) ? true : false))
			{
				btnCreate.Enabled = false;
			}
			if (mobjControlList["btnCreate"] == null)
			{
				btnCreate.Enabled = false;
			}
			else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
			{
				btnCreate.Enabled = false;
			}
			else
			{
				btnCreate.Enabled = true;
			}
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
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
			cmbCode.ValueMember = "ProductItemID";
			cmbCode.DisplayMember = "Product";
			DataTable assemblyProducts = new ProductAssemblyCreationDismantlingDAL().GetAssemblyProducts();
			DataRow dataRow = assemblyProducts.NewRow();
			dataRow[0] = 0;
			dataRow[1] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow[2] = string.Empty;
			assemblyProducts.Rows.InsertAt(dataRow, 0);
			assemblyProducts.Columns.Add("Product", typeof(string), "Name + ' (' + Code + ')'");
			cmbCode.DataSource = assemblyProducts;
			cmbCode.DropDownStyle = ComboBoxStyle.DropDown;
			cmbCode.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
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
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		string text = "";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Cursor = Cursors.WaitCursor;
			grdAllRecords.UpdateData();
			GridEXRow[] rows = grdAllRecords.GetRows();
			string text2 = default(string);
			foreach (GridEXRow gridEXRow in rows)
			{
				if (gridEXRow.RowType == RowType.Record)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						text = gridEXRow.Cells[0].Text;
						text2 = gridEXRow.Cells[0].Text + "=" + gridEXRow.Cells[3].Text.Replace(",", "");
						continue;
					}
					text = text + ", " + gridEXRow.Cells[0].Text;
					text2 = text2 + ", " + gridEXRow.Cells[0].Text + "=" + gridEXRow.Cells[3].Text.Replace(",", "");
				}
			}
			if (chkAuto.Checked && !new ProductAssemblyCreationDismantlingDAL().AssemblyAlreadyCreated(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, dtpFromDate.Value, dtpToDate.Value, text))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssemblyAlreadyCreated"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.No)
				{
					return;
				}
			}
			dataTable = new ProductAssemblyCreationDismantlingDAL().LoadAssembly(text);
			if (dataTable.Rows.Count > 0)
			{
				dataTable.Columns.Add("GridQty", Type.GetType("System.Double"), "");
				foreach (DataRow row in dataTable.Rows)
				{
					string[] array = text2.Split(',');
					foreach (string text3 in array)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["ProductAssID"], text3.Split('=')[0], TextCompare: false))
						{
							row["GridQty"] = text3.Split('=')[1];
						}
					}
				}
			}
			Application.DoEvents();
			DataTable dataTable4 = dataTable.Clone();
			DataTable dataTable5 = dataTable.Clone();
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row2["GridQty"], 0, TextCompare: false))
				{
					dataTable4.ImportRow(row2);
				}
				else
				{
					dataTable5.ImportRow(row2);
				}
			}
			Kitting kitting = new Kitting();
			kitting.SellingProductsDataTable = dataTable4;
			kitting.ReturningProductsDataTable = dataTable5;
			kitting.StrSKUIDs = text;
			kitting.StrQuantities = text2;
			kitting.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			kitting.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
			kitting.Source = "AutoAssembly";
			kitting.SupplierID = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID"));
			kitting.User = ModUtlVariables.gObjUserInfo;
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				if (new KittingDAL().ProcessKitting(kitting, sqlTransaction))
				{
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
			finally
			{
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageAssemblyCreation"));
			ReSetControls();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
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
		bool result;
		try
		{
			try
			{
				if (Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID")) != 0)
				{
					goto end_IL_0003;
				}
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssemblySupplierValidation"));
				result = false;
				goto end_IL_0002;
				end_IL_0003:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssemblySupplierValidation"));
				result = false;
				ProjectData.ClearProjectError();
				goto end_IL_0002;
			}
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssemblyItemValidation"));
				result = false;
			}
			else if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
				foreach (Form openForm in Application.OpenForms)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
					{
						MDIParent1 mDIParent = (MDIParent1)openForm;
						mDIParent.ddlShop.Focus();
					}
				}
				result = false;
			}
			else
			{
				if (!Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BlockNegativeChildInventoryOnAssembly").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, true, false)))
				{
					goto IL_0320;
				}
				DataTable dataTable = null;
				string text = string.Empty;
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					dataTable = ProductItemDAL.GetChildProductStock(Conversions.ToLong(gridEXRow.Cells[0].Value), Conversions.ToDouble(gridEXRow.Cells[3].Value), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					foreach (DataRow row in dataTable.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row["Stock"], row["FormulaQty"], TextCompare: false) && !text.Contains(Conversions.ToString(gridEXRow.Cells[1].Value)))
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, gridEXRow.Cells[1].Value), "\r\n"));
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					goto IL_0320;
				}
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgBlockNegativeChildInventoryOnAssembly") + "\r\n" + text);
				result = false;
			}
			goto end_IL_0002;
			IL_0320:
			result = true;
			end_IL_0002:;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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
		grdAllRecords.DataSource = null;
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

	private void frmAutoAssemblyCreation_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmAutoAssemblyCreation_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (!btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (!btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (!btnDelete.Enabled)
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
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Auto Assembly Creation");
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

	private void frmAutoAssemblyCreation_KeyUp(object sender, KeyEventArgs e)
	{
	}

	private void frmAutoAssemblyCreation_Load(object sender, EventArgs e)
	{
		try
		{
			if (global::Utility.Utility.GetSystemConfigurationValue("weight_barcode_pattern").ToString().Length == 0)
			{
				UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			FillCombos();
			chkAuto.Checked = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmAutoAssemblyCreation_Activated(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
		if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
			((MDIParent1)MdiParent).ddlShop.Visible = true;
			((MDIParent1)MdiParent).ddlShop.Focus();
		}
	}

	private void ShowResult()
	{
		try
		{
			string text = "";
			text += " Select distinct tblproductItem.Product_Item_ID , tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code AS [Product Code], ";
			text += " tbldefproducts.item_name as [Product Name], ";
			text += " Sum(isnull(tblsaleslineitems.qty,0)) as Quantity, 'Delete' as [Delete] ";
			text += " FROM         tblDefProducts INNER JOIN ";
			text += " tblSales INNER JOIN";
			text += " tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN ";
			text += " tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN ";
			text += " tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON ";
			text += " tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN ";
			text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ";
			text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN ";
			text += " tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id  ";
			text += " Where(1 = 1) ";
			text += " AND tblDefProductPrice.End_date Is Null ";
			text += " AND  tblDefProducts.basic_designed =  2 ";
			text += " AND tblProductItem.Product_Item_ID in (Select Product_Item_ID_Assembly from tblDefProductAssembly) ";
			text = text + " And  LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "' And Left(CONVERT(VarChar, tblSales.Sale_date, 120), 10) >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' ";
			text = text + " AND (tblSales.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ") ";
			text += " Group by tblproductItem.Product_Item_ID,tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code,tbldefproducts.item_name ";
			text += " Order By tblproductItem.Product_Item_ID ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			grdAllRecords.DataSource = null;
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFound"));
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

	private void btnloaditems_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateLessEqlFromDate"));
			}
			else
			{
				ShowResult();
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

	public void FillDetail(ref SuppPurchaseReturn mObjModel, DataTable dtSet, string RowState)
	{
		checked
		{
			try
			{
				SuppPurchaseReturn suppPurchaseReturn = mObjModel;
				int num = dtSet.Rows.Count - 1;
				int num2 = 0;
				double num5 = default(double);
				DateTime? expiry_date = default(DateTime?);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					suppPurchaseReturn.ProInv = new ProductionInventory();
					suppPurchaseReturn.ProInv.transaction_date = suppPurchaseReturn.return_date;
					suppPurchaseReturn.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					suppPurchaseReturn.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][0]));
					suppPurchaseReturn.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["Qty"])) * Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2]["GridQty"])), global::Utility.Utility.gintQtyRound) * -1.0;
					suppPurchaseReturn.ProInv.comments = string.Empty;
					suppPurchaseReturn.ProInv.Batch_No = suppPurchaseReturn.return_batchno;
					suppPurchaseReturn.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(suppPurchaseReturn.ProInv.Product_Item_ID));
					string empty = string.Empty;
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("is_weighted_price")))
					{
						empty = "SELECT    ISNULL ( Product_Unit_Price ,0) as Product_Unit_Price FROM         tblProductionInventory  WHERE     production_inventory_id = ( SELECT    MAX(production_inventory_id)  FROM         tblProductionInventory  WHERE     (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn.ProInv.Product_Item_ID) + " ) AND batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "', '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "') and shop_id = " + Conversions.ToString(suppPurchaseReturn.ProInv.shop_id) + " ) and shop_id = " + Conversions.ToString(suppPurchaseReturn.ProInv.shop_id);
						num5 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					}
					if (num5 == 0.0)
					{
						empty = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn.ProInv.Product_Item_ID) + ")  ";
						num5 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
					}
					suppPurchaseReturn.ProInv.Product_Unit_Price = Math.Round(num5, global::Utility.Utility.gintAmountRound);
					suppPurchaseReturn.ProInv.product_ref_no = "";
					suppPurchaseReturn.ProInv.expiry_date = expiry_date;
					suppPurchaseReturn.ProInv.Purchase_factor = 1.0;
					if (filterDataFromDataTable.Count > 0)
					{
						ProductionInventory proInv = suppPurchaseReturn.ProInv;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"]))),
							global::Utility.Utility.gintAmountRound
						};
						bool[] array2 = new bool[2] { false, true };
						object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						proInv.price = Conversions.ToDouble(value);
					}
					suppPurchaseReturn.ProInv.pro_Weight = 0;
					suppPurchaseReturn.ProInv.RowState = RowState;
					suppPurchaseReturn.lstProInventory.Add(suppPurchaseReturn.ProInv);
					num5 = 0.0;
					num2++;
				}
				suppPurchaseReturn = null;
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

	public void FillGRNDetail(ref SupplierInvoice mObjModel, DataTable dtSet, string RowState, int Productid)
	{
		checked
		{
			try
			{
				SupplierInvoice supplierInvoice = mObjModel;
				int num = dtSet.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = CBOCollectionDAL.GetServerDateTime().Date;
					supplierInvoice.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][0]));
					supplierInvoice.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][3])), global::Utility.Utility.gintQtyRound);
					supplierInvoice.ProInv.comments = string.Empty;
					supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
					supplierInvoice.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					string commandText = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(supplierInvoice.ProInv.Product_Item_ID) + ")  ";
					double value = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(value, global::Utility.Utility.gintAmountRound);
					supplierInvoice.ProInv.Product_Unit_Price = Math.Round(value, global::Utility.Utility.gintAmountRound);
					supplierInvoice.ProInv.product_ref_no = string.Empty;
					supplierInvoice.ProInv.Product_distcount = 0.0;
					supplierInvoice.ProInv.Product_Sampling = 0.0;
					supplierInvoice.ProInv.Product_scheme = 0.0;
					supplierInvoice.ProInv.product_batch_no = "";
					supplierInvoice.ProInv.Purchase_qty = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][3])), global::Utility.Utility.gintQtyRound);
					supplierInvoice.ProInv.Purchase_Unit = string.Empty;
					supplierInvoice.ProInv.Purchase_factor = 1.0;
					supplierInvoice.ProInv.Sale_Tax = 0.0;
					supplierInvoice.ProInv.Product_Discount_amount = 0.0;
					supplierInvoice.ProInv.Sale_Tax_Amount = 0.0;
					supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(supplierInvoice.ProInv.Product_Item_ID));
					if (filterDataFromDataTable.Count > 0)
					{
						ProductionInventory proInv = supplierInvoice.ProInv;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"]))),
							global::Utility.Utility.gintAmountRound
						};
						bool[] array2 = new bool[2] { false, true };
						object value2 = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						proInv.price = Conversions.ToDouble(value2);
					}
					supplierInvoice.ProInv.N_Rate = supplierInvoice.ProInv.price;
					supplierInvoice.ProInv.pro_Weight = 0;
					supplierInvoice.ProInv.RowState = RowState;
					supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
					num2++;
				}
				supplierInvoice = null;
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

	private void btnCreate_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAssemblyCrConfir"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					FillModel();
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

	private void cmbCode_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			SendKeys.Send("{Tab}");
		}
	}

	private void cmbCode_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbCode.SelectedIndex > 0)
			{
				txtName.Text = Conversions.ToString(((DataRowView)cmbCode.SelectedItem)["Name"]);
				DataTable dataTable = new DataTable();
				if (grdAllRecords.DataSource != null)
				{
					dataTable = (DataTable)grdAllRecords.DataSource;
				}
				else
				{
					dataTable.Columns.Add("Product_Item_ID");
					dataTable.Columns.Add("Product Code");
					dataTable.Columns.Add("Product Name");
					dataTable.Columns.Add("Quantity", typeof(double));
					dataTable.Columns.Add("Delete");
				}
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     dbo.tblDefProductAssembly.Product_Item_ID_Assembly Product_Item_ID, ", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS [Product Code] ", " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tbldefproducts.product_number end AS [Product Code]")), ", dbo.tblDefProducts.item_name AS [Product Name], "), " "), Interaction.IIf(UiCtrlProductCode1.Qty == 0.0, 1, UiCtrlProductCode1.Qty)), " as Quantity, 'Delete' AS [Delete] "), " FROM         dbo.tblDefProductAssembly inner join"), " tblproductItem on tblproductItem.Product_Item_ID = tblDefProductAssembly.Product_Item_ID_Assembly  INNER JOIN "), " dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join "), " tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join "), " tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id  "), " inner join tbldeflineitems on tbldeflineitems.line_item_id = tbldefproducts.line_item_id "), "     where(tblDefProductAssembly.Product_Item_ID_Assembly = "), cmbCode.SelectedValue), ")"));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				DataRow[] array = dataTable.Select("Product_Item_ID = " + dataRow["Product_Item_ID"].ToString());
				if (array.Length <= 0)
				{
					dataTable.ImportRow(dataRow);
					dataTable.AcceptChanges();
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
				}
			}
			else
			{
				txtName.Text = string.Empty;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkAuto_CheckedChanged(object sender, EventArgs e)
	{
		if (chkAuto.Checked)
		{
			grpAuto.Enabled = true;
			grpManual.Enabled = false;
			dtpFromDate.Focus();
		}
		else
		{
			grpAuto.Enabled = false;
			grpManual.Enabled = true;
			cmbCode.Focus();
		}
		grdAllRecords.DataSource = null;
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.AllowDelete = InheritableBoolean.True;
			if (grdAllRecords.RecordCount == 1)
			{
				grdAllRecords.DataSource = null;
			}
			else
			{
				grdAllRecords.Delete();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			cmbCode.SelectedIndex = 0;
			DataTable dataTable = (DataTable)cmbCode.DataSource;
			DataRow[] array = dataTable.Select("ProductItemID = " + Conversions.ToString(UiCtrlProductCode1.ProductItemID) + " ");
			if (array.Length > 0)
			{
				cmbCode.SelectedValue = UiCtrlProductCode1.ProductItemID;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNotAssemblyProduct"));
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
