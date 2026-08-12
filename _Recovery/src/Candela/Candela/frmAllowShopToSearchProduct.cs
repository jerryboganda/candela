using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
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
public class frmAllowShopToSearchProduct : Form, IGeneral
{
	private enum EnumGridShops
	{
		AlowedShopID,
		ShopID,
		ShopName,
		AllowedShopIds,
		AllowedShopName,
		ISReadOnly
	}

	private enum EnumLstShops
	{
		Shop_id,
		Shop_Name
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

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPgAllowShopsToSearchProducts")]
	private TabPage _TabPgAllowShopsToSearchProducts;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbShop")]
	private ComboBox _cmbShop;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("TabAllowShopsToSearchProducts")]
	private TabControl _TabAllowShopsToSearchProducts;

	[AccessedThroughProperty("lstAllowedShops")]
	private ListBox _lstAllowedShops;

	[AccessedThroughProperty("grpAll")]
	private GroupBox _grpAll;

	[AccessedThroughProperty("lstAllShops")]
	private ListBox _lstAllShops;

	[AccessedThroughProperty("GrpAllowed")]
	private GroupBox _GrpAllowed;

	[AccessedThroughProperty("btnRemove")]
	private Button _btnRemove;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	private NameValueCollection mobjControlList;

	private AllowShopToSearchProduct mobjModel;

	private int intPkId;

	private DataTable dtShops;

	private DataTable dtAllowedShop;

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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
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

	internal virtual TabPage TabPgAllowShopsToSearchProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAllowShopsToSearchProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAllowShopsToSearchProducts = value;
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

	internal virtual ComboBox cmbShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbShop_SelectedIndexChanged;
			if (_cmbShop != null)
			{
				_cmbShop.SelectedIndexChanged -= value2;
			}
			_cmbShop = value;
			if (_cmbShop != null)
			{
				_cmbShop.SelectedIndexChanged += value2;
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

	internal virtual TabControl TabAllowShopsToSearchProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAllowShopsToSearchProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAllowShopsToSearchProducts = value;
		}
	}

	internal virtual ListBox lstAllowedShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAllowedShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAllowedShops = value;
		}
	}

	internal virtual GroupBox grpAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpAll = value;
		}
	}

	internal virtual ListBox lstAllShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstAllShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstAllShops = value;
		}
	}

	internal virtual GroupBox GrpAllowed
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpAllowed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpAllowed = value;
		}
	}

	internal virtual Button btnRemove
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRemove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRemove_Click;
			if (_btnRemove != null)
			{
				_btnRemove.Click -= value2;
			}
			_btnRemove = value;
			if (_btnRemove != null)
			{
				_btnRemove.Click += value2;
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

	public frmAllowShopToSearchProduct()
	{
		base.FormClosing += frmAllowShopToSearchProduct_FormClosing;
		base.InputLanguageChanging += frmAllowShopToSearchProduct_InputLanguageChanging;
		base.KeyDown += frmAllowShopToSearchProduct_KeyDown;
		base.Load += frmAllowShopToSearchProduct_Load;
		base.Resize += frmAllowShopToSearchProduct_Resize;
		__ENCAddToList(this);
		mobjModel = new AllowShopToSearchProduct();
		dtShops = new DataTable();
		dtAllowedShop = new DataTable();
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
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPgAllowShopsToSearchProducts = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cmbShop = new System.Windows.Forms.ComboBox();
		this.btnRemove = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.GrpAllowed = new System.Windows.Forms.GroupBox();
		this.lstAllowedShops = new System.Windows.Forms.ListBox();
		this.grpAll = new System.Windows.Forms.GroupBox();
		this.lstAllShops = new System.Windows.Forms.ListBox();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.TabAllowShopsToSearchProducts = new System.Windows.Forms.TabControl();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgAllowShopsToSearchProducts.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GrpAllowed.SuspendLayout();
		this.grpAll.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabAllowShopsToSearchProducts.SuspendLayout();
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
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 263);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 262);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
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
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 214);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgAllowShopsToSearchProducts.Controls.Add(this.GroupBox2);
		this.TabPgAllowShopsToSearchProducts.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgAllowShopsToSearchProducts = this.TabPgAllowShopsToSearchProducts;
		location = new System.Drawing.Point(4, 22);
		tabPgAllowShopsToSearchProducts.Location = location;
		System.Windows.Forms.TabPage tabPgAllowShopsToSearchProducts2 = this.TabPgAllowShopsToSearchProducts;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPgAllowShopsToSearchProducts2.Margin = margin;
		this.TabPgAllowShopsToSearchProducts.Name = "TabPgAllowShopsToSearchProducts";
		System.Windows.Forms.TabPage tabPgAllowShopsToSearchProducts3 = this.TabPgAllowShopsToSearchProducts;
		size = new System.Drawing.Size(1020, 530);
		tabPgAllowShopsToSearchProducts3.Size = size;
		this.TabPgAllowShopsToSearchProducts.TabIndex = 0;
		this.TabPgAllowShopsToSearchProducts.Text = "Allow Shops To Search Products";
		this.TabPgAllowShopsToSearchProducts.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 5);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 260);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Controls.Add(this.cmbShop);
		this.GroupBox3.Controls.Add(this.btnRemove);
		this.GroupBox3.Controls.Add(this.btnAdd);
		this.GroupBox3.Controls.Add(this.GrpAllowed);
		this.GroupBox3.Controls.Add(this.grpAll);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(6, 11);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(634, 251);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 17;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Shop";
		this.cmbShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbShop;
		location = new System.Drawing.Point(195, 13);
		comboBox.Location = location;
		this.cmbShop.Name = "cmbShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShop;
		size = new System.Drawing.Size(237, 21);
		comboBox2.Size = size;
		this.cmbShop.TabIndex = 10;
		System.Windows.Forms.Button button11 = this.btnRemove;
		location = new System.Drawing.Point(300, 129);
		button11.Location = location;
		this.btnRemove.Name = "btnRemove";
		System.Windows.Forms.Button button12 = this.btnRemove;
		size = new System.Drawing.Size(36, 23);
		button12.Size = size;
		this.btnRemove.TabIndex = 16;
		this.btnRemove.Text = "<";
		this.btnRemove.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnAdd;
		location = new System.Drawing.Point(300, 97);
		button13.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button14 = this.btnAdd;
		size = new System.Drawing.Size(36, 23);
		button14.Size = size;
		this.btnAdd.TabIndex = 15;
		this.btnAdd.Text = ">";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.GrpAllowed.Controls.Add(this.lstAllowedShops);
		System.Windows.Forms.GroupBox grpAllowed = this.GrpAllowed;
		location = new System.Drawing.Point(346, 39);
		grpAllowed.Location = location;
		this.GrpAllowed.Name = "GrpAllowed";
		System.Windows.Forms.GroupBox grpAllowed2 = this.GrpAllowed;
		size = new System.Drawing.Size(238, 206);
		grpAllowed2.Size = size;
		this.GrpAllowed.TabIndex = 13;
		this.GrpAllowed.TabStop = false;
		this.GrpAllowed.Text = "Allowed Shops";
		this.lstAllowedShops.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this.lstAllowedShops;
		location = new System.Drawing.Point(16, 16);
		listBox.Location = location;
		this.lstAllowedShops.Name = "lstAllowedShops";
		this.lstAllowedShops.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox2 = this.lstAllowedShops;
		size = new System.Drawing.Size(205, 186);
		listBox2.Size = size;
		this.lstAllowedShops.TabIndex = 12;
		this.grpAll.Controls.Add(this.lstAllShops);
		System.Windows.Forms.GroupBox groupBox7 = this.grpAll;
		location = new System.Drawing.Point(43, 36);
		groupBox7.Location = location;
		this.grpAll.Name = "grpAll";
		System.Windows.Forms.GroupBox groupBox8 = this.grpAll;
		size = new System.Drawing.Size(242, 209);
		groupBox8.Size = size;
		this.grpAll.TabIndex = 14;
		this.grpAll.TabStop = false;
		this.grpAll.Text = "All Shops";
		this.lstAllShops.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox3 = this.lstAllShops;
		location = new System.Drawing.Point(16, 18);
		listBox3.Location = location;
		this.lstAllShops.Name = "lstAllShops";
		this.lstAllShops.ScrollAlwaysVisible = true;
		System.Windows.Forms.ListBox listBox4 = this.lstAllShops;
		size = new System.Drawing.Size(208, 186);
		listBox4.Size = size;
		this.lstAllShops.TabIndex = 12;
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
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button23.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button24 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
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
		this.TabAllowShopsToSearchProducts.Controls.Add(this.TabPgAllowShopsToSearchProducts);
		System.Windows.Forms.TabControl tabAllowShopsToSearchProducts = this.TabAllowShopsToSearchProducts;
		location = new System.Drawing.Point(0, 0);
		tabAllowShopsToSearchProducts.Location = location;
		System.Windows.Forms.TabControl tabAllowShopsToSearchProducts2 = this.TabAllowShopsToSearchProducts;
		margin = new System.Windows.Forms.Padding(0);
		tabAllowShopsToSearchProducts2.Margin = margin;
		this.TabAllowShopsToSearchProducts.Name = "TabAllowShopsToSearchProducts";
		System.Windows.Forms.TabControl tabAllowShopsToSearchProducts3 = this.TabAllowShopsToSearchProducts;
		location = new System.Drawing.Point(0, 0);
		tabAllowShopsToSearchProducts3.Padding = location;
		this.TabAllowShopsToSearchProducts.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAllowShopsToSearchProducts4 = this.TabAllowShopsToSearchProducts;
		size = new System.Drawing.Size(1028, 556);
		tabAllowShopsToSearchProducts4.Size = size;
		this.TabAllowShopsToSearchProducts.TabIndex = 7;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 605);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabAllowShopsToSearchProducts);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAllowShopToSearchProduct";
		this.Text = "Allow Shops To Search Products";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgAllowShopsToSearchProducts.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GrpAllowed.ResumeLayout(false);
		this.grpAll.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.TabAllowShopsToSearchProducts.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[4].Width = 800;
			grdAllRecords.RootTable.Columns[2].Width = 150;
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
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
				grdAllRecords.Enabled = false;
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
				grdAllRecords.Focus();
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
				grdAllRecords.Focus();
			}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
			{
				cmbShop.DisplayMember = "Shop";
				cmbShop.ValueMember = "Shop ID";
				DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, " closing_date is null ");
				cmbShop.DataSource = filterDataFromDataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		try
		{
			lstAllShops.DisplayMember = EnumLstShops.Shop_Name.ToString();
			lstAllShops.ValueMember = EnumLstShops.Shop_id.ToString();
			dtShops = new AllowShopToSearchProductDAL().GetShopList();
			lstAllShops.DataSource = dtShops;
			dtAllowedShop = dtShops.Clone();
			lstAllowedShops.DataSource = dtAllowedShop;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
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
			mobjModel = new AllowShopToSearchProduct();
			AllowShopToSearchProduct allowShopToSearchProduct = mobjModel;
			allowShopToSearchProduct.AllowShopID = intPkId;
			allowShopToSearchProduct.ShopID = Conversions.ToInteger(cmbShop.SelectedValue);
			string text = "";
			string text2 = "";
			foreach (DataRow row in dtAllowedShop.Rows)
			{
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "," + row[0].ToString()) : row[0].ToString());
			}
			allowShopToSearchProduct.AllowedShopsIds = text.ToString();
			allowShopToSearchProduct.ActivityLog.ShopID = -1;
			allowShopToSearchProduct.ActivityLog.ScreenTitle = TabPgAllowShopsToSearchProducts.Text;
			allowShopToSearchProduct.ActivityLog.LogGroup = "Definition";
			allowShopToSearchProduct.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			allowShopToSearchProduct = null;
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
		try
		{
			DataTable all = new AllowShopToSearchProductDAL().GetAll();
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
		bool result = default(bool);
		try
		{
			if (cmbShop.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				cmbShop.Focus();
				result = false;
				return result;
			}
			FillModel();
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
			{
				cmbShop.SelectedIndex = 0;
				FillCombos();
			}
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
						dialogResult = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0) ? ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1) : ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1));
					}
					if (dialogResult == DialogResult.Yes && new AllowShopToSearchProductDAL().Add(mobjModel))
					{
						GetAllRecords();
						short num = (short)(grdAllRecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.AllowShopID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) != 0)
						{
							ReSetControls(Condition);
						}
						else
						{
							ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
						}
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
			Save("Update");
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

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmAllowShopToSearchProduct_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmAllowShopToSearchProduct_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		e.Cancel = true;
	}

	private void frmAllowShopToSearchProduct_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Allow Search Products");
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

	private void frmAllowShopToSearchProduct_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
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

	private void frmAllowShopToSearchProduct_Resize(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Maximized;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			dtShops = (DataTable)lstAllShops.DataSource;
			dtAllowedShop = (DataTable)lstAllowedShops.DataSource;
			DataRow dataRow = dtAllowedShop.NewRow();
			dataRow[0] = RuntimeHelpers.GetObjectValue(dtShops.Rows[lstAllShops.SelectedIndex][0]);
			dataRow[1] = RuntimeHelpers.GetObjectValue(dtShops.Rows[lstAllShops.SelectedIndex][1]);
			dtAllowedShop.Rows.Add(dataRow);
			dtAllowedShop.AcceptChanges();
			dtShops.Rows[lstAllShops.SelectedIndex].Delete();
			dtShops.AcceptChanges();
			lstAllShops.DataSource = dtShops;
			lstAllowedShops.DisplayMember = "shop_name";
			lstAllowedShops.ValueMember = "shop_Id";
			lstAllowedShops.DataSource = dtAllowedShop;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnRemove_Click(object sender, EventArgs e)
	{
		try
		{
			dtShops = (DataTable)lstAllShops.DataSource;
			dtAllowedShop = (DataTable)lstAllowedShops.DataSource;
			dtShops.ImportRow(dtAllowedShop.Rows[lstAllowedShops.SelectedIndex]);
			dtShops.AcceptChanges();
			dtAllowedShop.Rows[lstAllowedShops.SelectedIndex].Delete();
			dtAllowedShop.AcceptChanges();
			lstAllShops.DataSource = dtShops;
			lstAllShops.DisplayMember = "shop_name";
			lstAllShops.ValueMember = "shop_Id";
			lstAllowedShops.DataSource = dtAllowedShop;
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
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					cmbShop.SelectedValue = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					lstAllShops.DataSource = new AllowShopToSearchProductDAL().GetShopList(Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString())), "NA");
					lstAllowedShops.DataSource = new AllowShopToSearchProductDAL().GetShopList(Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), " ", grdAllRecords.GetValue(3).ToString())), "SOT");
					lstAllShops.DisplayMember = EnumLstShops.Shop_Name.ToString();
					lstAllShops.ValueMember = EnumLstShops.Shop_id.ToString();
					lstAllowedShops.DisplayMember = EnumLstShops.Shop_Name.ToString();
					lstAllowedShops.ValueMember = EnumLstShops.Shop_id.ToString();
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdAllRecords.GetValue(5).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls("New");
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

	private void cmbShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable all = new AllowShopToSearchProductDAL().GetAll(cmbShop.SelectedValue.ToString());
			if (all.Rows.Count != 0)
			{
				intPkId = Conversions.ToInteger(all.Rows[0][0]);
				lstAllShops.DataSource = new AllowShopToSearchProductDAL().GetShopList(all.Rows[0][3].ToString(), "NA");
				lstAllowedShops.DataSource = new AllowShopToSearchProductDAL().GetShopList(all.Rows[0][3].ToString(), "SOT");
				lstAllShops.DisplayMember = EnumLstShops.Shop_Name.ToString();
				lstAllShops.ValueMember = EnumLstShops.Shop_id.ToString();
				lstAllowedShops.DisplayMember = EnumLstShops.Shop_Name.ToString();
				lstAllowedShops.ValueMember = EnumLstShops.Shop_id.ToString();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			else
			{
				FillCombos("NA");
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
