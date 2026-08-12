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
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductAssemblyCreationDismantling : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductItemID,
		SrNo,
		Code,
		Name,
		Qty,
		ProductAssID,
		TotalQty
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgProductAssemblyCreationDismantling")]
	private TabPage _TabPgProductAssemblyCreationDismantling;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblQty")]
	private Label _lblQty;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("txtQty")]
	private TextBox _txtQty;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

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

	[AccessedThroughProperty("btnDismantle")]
	private Button _btnDismantle;

	[AccessedThroughProperty("btnCreate")]
	private Button _btnCreate;

	[AccessedThroughProperty("cmbCode")]
	private ComboBox _cmbCode;

	private NameValueCollection mobjControlList;

	private SuppPurchaseReturn mobjModelPR;

	private SupplierInvoice mobjModelGRN;

	private int intPkId;

	private int Mode;

	private bool IsCreate;

	private bool IsReplicated;

	internal virtual TabControl TabCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCity = value;
		}
	}

	internal virtual TabPage TabPgProductAssemblyCreationDismantling
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgProductAssemblyCreationDismantling;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgProductAssemblyCreationDismantling = value;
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

	internal virtual Label lblQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblQty = value;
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

	internal virtual TextBox txtQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtQty_Validated;
			KeyPressEventHandler value3 = txtQty_KeyPress;
			if (_txtQty != null)
			{
				_txtQty.Validated -= value2;
				_txtQty.KeyPress -= value3;
			}
			_txtQty = value;
			if (_txtQty != null)
			{
				_txtQty.Validated += value2;
				_txtQty.KeyPress += value3;
			}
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

	internal virtual Button btnDismantle
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDismantle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDismantle_Click;
			if (_btnDismantle != null)
			{
				_btnDismantle.Click -= value2;
			}
			_btnDismantle = value;
			if (_btnDismantle != null)
			{
				_btnDismantle.Click += value2;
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
			EventHandler value2 = Button1_Click;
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

	public frmProductAssemblyCreationDismantling()
	{
		base.Load += frmDefCity_Load;
		base.Activated += frmDefCity_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		base.FormClosing += frmProductAssemblyCreationDismantling_FormClosing;
		__ENCAddToList(this);
		IsCreate = true;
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgProductAssemblyCreationDismantling = new System.Windows.Forms.TabPage();
		this.btnDismantle = new System.Windows.Forms.Button();
		this.btnCreate = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbCode = new System.Windows.Forms.ComboBox();
		this.lblQty = new System.Windows.Forms.Label();
		this.lblName = new System.Windows.Forms.Label();
		this.txtQty = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblProduct = new System.Windows.Forms.Label();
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
		this.TabCity.SuspendLayout();
		this.TabPgProductAssemblyCreationDismantling.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCity.Controls.Add(this.TabPgProductAssemblyCreationDismantling);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		System.Drawing.Size size = new System.Drawing.Size(1028, 557);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 0;
		this.TabPgProductAssemblyCreationDismantling.Controls.Add(this.btnDismantle);
		this.TabPgProductAssemblyCreationDismantling.Controls.Add(this.btnCreate);
		this.TabPgProductAssemblyCreationDismantling.Controls.Add(this.GroupBox2);
		this.TabPgProductAssemblyCreationDismantling.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgProductAssemblyCreationDismantling = this.TabPgProductAssemblyCreationDismantling;
		location = new System.Drawing.Point(4, 22);
		tabPgProductAssemblyCreationDismantling.Location = location;
		System.Windows.Forms.TabPage tabPgProductAssemblyCreationDismantling2 = this.TabPgProductAssemblyCreationDismantling;
		margin = new System.Windows.Forms.Padding(0);
		tabPgProductAssemblyCreationDismantling2.Margin = margin;
		this.TabPgProductAssemblyCreationDismantling.Name = "TabPgProductAssemblyCreationDismantling";
		System.Windows.Forms.TabPage tabPgProductAssemblyCreationDismantling3 = this.TabPgProductAssemblyCreationDismantling;
		size = new System.Drawing.Size(1020, 531);
		tabPgProductAssemblyCreationDismantling3.Size = size;
		this.TabPgProductAssemblyCreationDismantling.TabIndex = 0;
		this.TabPgProductAssemblyCreationDismantling.Text = "Product Assembly Creation/Dismantling";
		this.TabPgProductAssemblyCreationDismantling.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnDismantle;
		location = new System.Drawing.Point(147, 491);
		button.Location = location;
		this.btnDismantle.Name = "btnDismantle";
		System.Windows.Forms.Button button2 = this.btnDismantle;
		size = new System.Drawing.Size(133, 33);
		button2.Size = size;
		this.btnDismantle.TabIndex = 3;
		this.btnDismantle.Text = "Dismantle";
		this.btnDismantle.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCreate;
		location = new System.Drawing.Point(8, 491);
		button3.Location = location;
		this.btnCreate.Name = "btnCreate";
		System.Windows.Forms.Button button4 = this.btnCreate;
		size = new System.Drawing.Size(133, 33);
		button4.Size = size;
		this.btnCreate.TabIndex = 2;
		this.btnCreate.Text = "Create";
		this.btnCreate.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 115);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 370);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 322);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(988, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.cmbCode);
		this.GroupBox1.Controls.Add(this.lblQty);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.Controls.Add(this.txtQty);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.lblProduct);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 103);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.cmbCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbCode;
		location = new System.Drawing.Point(114, 18);
		comboBox.Location = location;
		this.cmbCode.Name = "cmbCode";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbCode;
		size = new System.Drawing.Size(339, 21);
		comboBox2.Size = size;
		this.cmbCode.TabIndex = 1;
		System.Windows.Forms.Label label = this.lblQty;
		location = new System.Drawing.Point(8, 73);
		label.Location = location;
		this.lblQty.Name = "lblQty";
		System.Windows.Forms.Label label2 = this.lblQty;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblQty.TabIndex = 4;
		this.lblQty.Text = "Qty";
		System.Windows.Forms.Label label3 = this.lblName;
		location = new System.Drawing.Point(8, 47);
		label3.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label4 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblName.TabIndex = 2;
		this.lblName.Text = "Name";
		System.Windows.Forms.TextBox textBox = this.txtQty;
		location = new System.Drawing.Point(114, 71);
		textBox.Location = location;
		this.txtQty.MaxLength = 5;
		this.txtQty.Name = "txtQty";
		System.Windows.Forms.TextBox textBox2 = this.txtQty;
		size = new System.Drawing.Size(103, 20);
		textBox2.Size = size;
		this.txtQty.TabIndex = 5;
		this.txtQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtName;
		location = new System.Drawing.Point(114, 45);
		textBox3.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		this.txtName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtName;
		size = new System.Drawing.Size(339, 20);
		textBox4.Size = size;
		this.txtName.TabIndex = 3;
		this.txtName.Tag = "";
		System.Windows.Forms.Label label5 = this.lblProduct;
		location = new System.Drawing.Point(7, 21);
		label5.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label6 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblProduct.TabIndex = 0;
		this.lblProduct.Text = "Code";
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
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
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
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductAssemblyCreationDismantling";
		this.Text = "Product Assembly Creation/Dismantling";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCity.ResumeLayout(false);
		this.TabPgProductAssemblyCreationDismantling.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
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

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.AutomaticSort = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) != 0)
			{
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.Columns[6].Expression = dataTable.Columns[4].ColumnName + " * " + txtQty.Text;
			}
			grdAllRecords.RootTable.Columns[5].Visible = false;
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

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			txtName.Text = string.Empty;
			cmbCode.SelectedIndex = 0;
			txtQty.Text = Conversions.ToString(1);
			cmbCode.Focus();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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
			btnDismantle.Enabled = false;
			string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0 && ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1 && Conversions.ToDouble(value) != 1.0 && !global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)) ? true : false))
			{
				btnCreate.Enabled = false;
				btnDismantle.Enabled = false;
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
			if (mobjControlList["btnDismantle"] == null)
			{
				btnDismantle.Enabled = false;
			}
			else if (!global::Utility.Utility.IsNonReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
			{
				btnDismantle.Enabled = false;
			}
			else
			{
				btnDismantle.Enabled = true;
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
			if (cmbCode.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductCodeValidation"));
				cmbCode.Focus();
				result = false;
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) != 0)
				{
					try
					{
						double.Parse(txtQty.Text.Trim());
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidValue"));
						txtQty.Focus();
						result = false;
						ProjectData.ClearProjectError();
						goto end_IL_0002;
					}
					goto IL_0156;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) != 0)
				{
					goto IL_0156;
				}
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
				txtQty.Focus();
				result = false;
			}
			goto end_IL_0002;
			IL_04d6:
			result = true;
			goto end_IL_0002;
			IL_0156:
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
			else if (IsCreate)
			{
				StringBuilder stringBuilder = new StringBuilder();
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					double currentSKUStock = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToLong(gridEXRow.Cells[0].Text));
					if (currentSKUStock <= 0.0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgReqQtyNotAvailableAtShop") + " (" + gridEXRow.Cells[2].Text + ")");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(currentSKUStock, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridEXRow.Cells[4].Value, Conversion.Val(txtQty.Text)), TextCompare: false))
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgReqQtyNotAvailableAtShop") + " (" + gridEXRow.Cells[2].Text + ")");
					}
				}
				if (stringBuilder.Length <= 0)
				{
					goto IL_04d6;
				}
				stringBuilder.AppendLine("");
				stringBuilder.AppendLine("Do you want to continue?");
				if (ModUtlGlobalFunctions.ShowConfirmationMessage(stringBuilder.ToString(), MessageBoxDefaultButton.Button2) != DialogResult.No)
				{
					goto IL_04d6;
				}
				result = false;
			}
			else
			{
				double currentSKUStock2 = ProductItemDAL.GetCurrentSKUStock(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToLong(cmbCode.SelectedValue));
				if (currentSKUStock2 <= 0.0)
				{
					if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyNoAvailValidation") + "\r\nDo you want to continue?", MessageBoxDefaultButton.Button2) != DialogResult.No)
					{
						goto IL_04d6;
					}
					txtQty.Focus();
					txtQty.Select(0, txtQty.Text.Length);
					result = false;
				}
				else
				{
					if (!(currentSKUStock2 < Conversions.ToDouble(txtQty.Text)) || ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyNoAvailValidation") + "\r\nDo you want to continue?", MessageBoxDefaultButton.Button2) != DialogResult.No)
					{
						goto IL_04d6;
					}
					txtQty.Focus();
					txtQty.Select(0, txtQty.Text.Length);
					result = false;
				}
			}
			end_IL_0002:;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		checked
		{
			try
			{
				mobjModelPR = new SuppPurchaseReturn();
				SuppPurchaseReturn suppPurchaseReturn = mobjModelPR;
				suppPurchaseReturn.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				suppPurchaseReturn.return_id = 0;
				suppPurchaseReturn.invoice_id = Conversions.ToString(0);
				suppPurchaseReturn.IsAssembly = true;
				suppPurchaseReturn.return_batchno = (int)Math.Round(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Return));
				suppPurchaseReturn.return_no = "AS" + Conversions.ToString(CommonDAL.GetNextAssemblyInvoiceNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				suppPurchaseReturn.return_date = CBOCollectionDAL.GetServerDateTime();
				suppPurchaseReturn.prev_return_date = CBOCollectionDAL.GetServerDateTime().Date;
				suppPurchaseReturn.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				suppPurchaseReturn.supplier_id = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID"));
				suppPurchaseReturn.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
				suppPurchaseReturn.comments = string.Empty;
				dataTable = (DataTable)grdAllRecords.DataSource;
				FillDetail(ref mobjModelPR, dataTable, "New");
				suppPurchaseReturn.return_amount = Conversions.ToDouble(suppPurchaseReturn.CalculateReturnAmount());
				suppPurchaseReturn = null;
				mobjModelGRN = new SupplierInvoice();
				SupplierInvoice supplierInvoice = mobjModelGRN;
				supplierInvoice.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				supplierInvoice.invoice_id = (int)Math.Round(CommonDAL.GetInvoiceID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				supplierInvoice.batch_no = (int)Math.Round(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Purchase) + 1.0);
				supplierInvoice.invoice_no = "AS" + Conversions.ToString(CommonDAL.GetNextAssemblyInvoiceNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + 1);
				supplierInvoice.invoice_date = CBOCollectionDAL.GetServerDateTime();
				supplierInvoice.prev_invoice_date = CBOCollectionDAL.GetServerDateTime().Date;
				supplierInvoice.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				supplierInvoice.supplier_id = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID"));
				supplierInvoice.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Credit.ToString();
				supplierInvoice.due_date = CBOCollectionDAL.GetServerDateTime().Date;
				supplierInvoice.bill_no = string.Empty;
				supplierInvoice.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
				supplierInvoice.bill_date = CBOCollectionDAL.GetServerDateTime().Date.Date;
				supplierInvoice.IsAssembly = true;
				supplierInvoice.po_id = 0;
				supplierInvoice.sales_tax = 0.0;
				supplierInvoice.GRN_Comment = string.Empty;
				supplierInvoice.transaction_time = CBOCollectionDAL.GetServerDateTime();
				supplierInvoice.LoadingExp = 0.0;
				supplierInvoice.FreightExp = 0.0;
				supplierInvoice.OtherExp = 0.0;
				supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
				dataTable = (DataTable)grdAllRecords.DataSource;
				FillGRNDetail(ref mobjModelGRN, dataTable, "New");
				supplierInvoice.invoice_amount = Conversions.ToDouble(supplierInvoice.CalculateInvoiceAmount());
				supplierInvoice.total_amount = supplierInvoice.invoice_amount;
				supplierInvoice = null;
				if (mobjModelGRN.invoice_amount > mobjModelPR.return_amount * -1.0)
				{
					mobjModelGRN.adjustment_amount = Conversions.ToDouble(Strings.FormatNumber((mobjModelGRN.invoice_amount - mobjModelPR.return_amount * -1.0) * -1.0, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True));
				}
				else if (mobjModelGRN.invoice_amount < mobjModelPR.return_amount * -1.0)
				{
					mobjModelGRN.adjustment_amount = Conversions.ToDouble(Strings.FormatNumber(mobjModelPR.return_amount * -1.0 - mobjModelGRN.invoice_amount, global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.False, Microsoft.VisualBasic.TriState.True));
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			string text = "";
			DataTable dataTable = new DataTable();
			int num = Conversions.ToInteger(Interaction.IIf(IsCreate, 1, -1));
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Interaction.IIf(IsCreate, ModUtlGlobalFunctions.GetMessageString("gMsgAssemblyCrConfir"), ModUtlGlobalFunctions.GetMessageString("gMsgAssemblyDismentalConfir"))), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					text = cmbCode.SelectedValue.ToString();
					string text2 = cmbCode.SelectedValue.ToString() + "=" + txtQty.Text;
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
									row["GridQty"] = Conversions.ToDouble(text3.Split('=')[1]) * (double)num;
								}
							}
						}
					}
					DataTable dataTable2 = dataTable.Clone();
					DataTable dataTable3 = dataTable.Clone();
					foreach (DataRow row2 in dataTable.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row2["GridQty"], 0, TextCompare: false))
						{
							dataTable2.ImportRow(row2);
						}
						else
						{
							dataTable3.ImportRow(row2);
						}
					}
					Kitting kitting = new Kitting();
					kitting.SellingProductsDataTable = dataTable2;
					kitting.ReturningProductsDataTable = dataTable3;
					kitting.StrSKUIDs = text;
					kitting.StrQuantities = text2;
					kitting.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					kitting.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
					kitting.Source = "Manual";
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
					ReSetControls();
				}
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

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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

	private void frmProductAssemblyCreationDismantling_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefCity_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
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

	private void frmDefCity_Activated(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.SetShopComboOnMDI(ShowShopCombo: true);
		if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
			((MDIParent1)MdiParent).ddlShop.Visible = true;
			((MDIParent1)MdiParent).ddlShop.Focus();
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
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
			mobjModelPR = null;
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

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
					Update();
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Product Assembly Creation/Dismantling");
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

	private void txtProduct_GetProduct(uiCtrlProductCode sender)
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

	private void cmbCode_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbCode.SelectedIndex > 0)
			{
				txtName.Text = Conversions.ToString(((DataRowView)cmbCode.SelectedItem)["Name"]);
				ProductAssemblyCreationDismantlingDAL instance = new ProductAssemblyCreationDismantlingDAL();
				object[] array = new object[1];
				ComboBox comboBox = cmbCode;
				array[0] = RuntimeHelpers.GetObjectValue(comboBox.SelectedValue);
				object[] array2 = array;
				bool[] array3 = new bool[1] { true };
				object obj = NewLateBinding.LateGet(instance, null, "LoadAssembly", array2, null, null, array3);
				if (array3[0])
				{
					comboBox.SelectedValue = RuntimeHelpers.GetObjectValue(array2[0]);
				}
				DataTable dataTable = (DataTable)obj;
				dataTable.Columns.Add("Total Qty", typeof(double));
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) != 0)
				{
					CalculateTotal(Conversions.ToDouble(txtQty.Text));
				}
			}
			else
			{
				txtName.Text = string.Empty;
				grdAllRecords.DataSource = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void CalculateTotal(double dQty)
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable != null)
			{
				dataTable.Columns[6].Expression = dataTable.Columns[4].ColumnName + " * " + txtQty.Text;
				grdAllRecords.Refetch();
			}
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
		try
		{
			IsCreate = true;
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void FillDetail(ref SuppPurchaseReturn mObjModel, DataTable dtSet, string RowState)
	{
		checked
		{
			try
			{
				SuppPurchaseReturn suppPurchaseReturn = mObjModel;
				DateTime? expiry_date = default(DateTime?);
				if (IsCreate)
				{
					int num = dtSet.Rows.Count - 1;
					int num2 = 0;
					double num5 = default(double);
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
						suppPurchaseReturn.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][4])) * Conversion.Val(txtQty.Text), global::Utility.Utility.gintQtyRound) * -1.0;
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
							object[] arguments = array;
							bool[] array2 = new bool[2] { false, true };
							object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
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
				}
				else
				{
					suppPurchaseReturn.ProInv = new ProductionInventory();
					suppPurchaseReturn.ProInv.transaction_date = suppPurchaseReturn.return_date;
					suppPurchaseReturn.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					suppPurchaseReturn.ProInv.Product_Item_ID = Conversions.ToInteger(cmbCode.SelectedValue);
					suppPurchaseReturn.ProInv.transfer_quantity = Conversion.Val(txtQty.Text) * -1.0;
					suppPurchaseReturn.ProInv.comments = string.Empty;
					suppPurchaseReturn.ProInv.Batch_No = suppPurchaseReturn.return_batchno;
					suppPurchaseReturn.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
					DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(suppPurchaseReturn.ProInv.Product_Item_ID));
					string empty2 = string.Empty;
					double num6 = default(double);
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("is_weighted_price")))
					{
						empty2 = "SELECT    ISNULL ( Product_Unit_Price ,0) as Product_Unit_Price FROM         tblProductionInventory  WHERE     production_inventory_id = ( SELECT    MAX(production_inventory_id)  FROM         tblProductionInventory  WHERE     (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn.ProInv.Product_Item_ID) + " ) AND batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "', '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "') and shop_id = " + Conversions.ToString(suppPurchaseReturn.ProInv.shop_id) + " ) and shop_id = " + Conversions.ToString(suppPurchaseReturn.ProInv.shop_id);
						num6 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty2, null));
					}
					if (num6 == 0.0)
					{
						empty2 = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn.ProInv.Product_Item_ID) + ")  ";
						num6 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty2, null));
					}
					suppPurchaseReturn.ProInv.Product_Unit_Price = Math.Round(num6, global::Utility.Utility.gintAmountRound);
					suppPurchaseReturn.ProInv.product_ref_no = "";
					suppPurchaseReturn.ProInv.expiry_date = expiry_date;
					suppPurchaseReturn.ProInv.Purchase_factor = 1.0;
					if (filterDataFromDataTable2.Count > 0)
					{
						ProductionInventory proInv2 = suppPurchaseReturn.ProInv;
						Type typeFromHandle2 = typeof(Math);
						object[] array3 = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable2[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable2[0]["Price"]))),
							global::Utility.Utility.gintAmountRound
						};
						object[] arguments2 = array3;
						bool[] array2 = new bool[2] { false, true };
						object value2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
						}
						proInv2.price = Conversions.ToDouble(value2);
					}
					suppPurchaseReturn.ProInv.pro_Weight = 0;
					suppPurchaseReturn.ProInv.RowState = RowState;
					suppPurchaseReturn.lstProInventory.Add(suppPurchaseReturn.ProInv);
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

	public void FillGRNDetail(ref SupplierInvoice mObjModel, DataTable dtSet, string RowState)
	{
		checked
		{
			try
			{
				SupplierInvoice supplierInvoice = mObjModel;
				if (IsCreate)
				{
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = CBOCollectionDAL.GetServerDateTime().Date;
					supplierInvoice.ProInv.shop_id = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					supplierInvoice.ProInv.Product_Item_ID = Conversions.ToInteger(cmbCode.SelectedValue);
					supplierInvoice.ProInv.transfer_quantity = Math.Round(Conversion.Val(txtQty.Text), global::Utility.Utility.gintQtyRound);
					supplierInvoice.ProInv.comments = string.Empty;
					supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
					supplierInvoice.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					string commandText = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(supplierInvoice.ProInv.Product_Item_ID) + ")  ";
					double value = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					supplierInvoice.ProInv.Product_Unit_Price = Math.Round(value, global::Utility.Utility.gintAmountRound);
					supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(value, global::Utility.Utility.gintAmountRound);
					supplierInvoice.ProInv.product_ref_no = string.Empty;
					supplierInvoice.ProInv.Product_distcount = 0.0;
					supplierInvoice.ProInv.Product_Sampling = 0.0;
					supplierInvoice.ProInv.Product_scheme = 0.0;
					supplierInvoice.ProInv.product_batch_no = "";
					supplierInvoice.ProInv.Purchase_qty = Math.Round(Conversion.Val(txtQty.Text), global::Utility.Utility.gintQtyRound);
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
						object[] arguments = array;
						bool[] array2 = new bool[2] { false, true };
						object value2 = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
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
				}
				else
				{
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
						supplierInvoice.ProInv.transfer_quantity = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][4])) * Conversion.Val(txtQty.Text), global::Utility.Utility.gintQtyRound);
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
						supplierInvoice.ProInv.Purchase_qty = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][4])) * Conversion.Val(txtQty.Text), global::Utility.Utility.gintQtyRound);
						supplierInvoice.ProInv.Purchase_Unit = string.Empty;
						supplierInvoice.ProInv.Purchase_factor = 1.0;
						supplierInvoice.ProInv.Sale_Tax = 0.0;
						supplierInvoice.ProInv.Product_Discount_amount = 0.0;
						supplierInvoice.ProInv.Sale_Tax_Amount = 0.0;
						supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(supplierInvoice.ProInv.Product_Item_ID));
						if (filterDataFromDataTable2.Count > 0)
						{
							ProductionInventory proInv2 = supplierInvoice.ProInv;
							Type typeFromHandle2 = typeof(Math);
							object[] array3 = new object[2]
							{
								RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable2[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable2[0]["Price"]))),
								global::Utility.Utility.gintAmountRound
							};
							object[] arguments2 = array3;
							bool[] array2 = new bool[2] { false, true };
							object value3 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
							if (array2[1])
							{
								global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
							}
							proInv2.price = Conversions.ToDouble(value3);
						}
						supplierInvoice.ProInv.N_Rate = supplierInvoice.ProInv.price;
						supplierInvoice.ProInv.pro_Weight = 0;
						supplierInvoice.ProInv.RowState = RowState;
						supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
						num2++;
					}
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

	private void btnDismantle_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNumericValueReq"));
			txtQty.Focus();
			txtQty.Select(0, txtQty.Text.Length);
		}
		else
		{
			IsCreate = false;
			Save();
		}
	}

	private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
		{
			e.Handled = false;
		}
	}

	private void txtQty_Validated(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQty.Text, string.Empty, TextCompare: false) != 0)
			{
				if (Conversions.ToDouble(txtQty.Text.Trim()) == 0.0)
				{
					txtQty.Text = Conversions.ToString(1);
				}
				double dQty = double.Parse(txtQty.Text.Trim());
				CalculateTotal(dQty);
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
}
