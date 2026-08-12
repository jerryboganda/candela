using System;
using System.Collections.Generic;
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
public class frmMasterSTRViewDetail : Form, IGeneral
{
	public enum GridCols
	{
		Sr_No,
		STR_ProductDataID,
		STR_MasterID,
		Item_Name,
		Product_Code,
		Size_Code,
		Size,
		Comb_Code,
		Combinition,
		Source_Bal,
		Prod_Item_ID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabBlockProducts")]
	private TabControl _TabBlockProducts;

	[AccessedThroughProperty("TabPgBlockProducts")]
	private TabPage _TabPgBlockProducts;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdDelivery")]
	private GridEX _grdDelivery;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtMasterSTRRef")]
	private TextBox _txtMasterSTRRef;

	[AccessedThroughProperty("txtSourceShop")]
	private TextBox _txtSourceShop;

	[AccessedThroughProperty("dtpSTR")]
	private DateTimePicker _dtpSTR;

	[AccessedThroughProperty("lblPaymentAmt")]
	private Label _lblPaymentAmt;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("txtComb")]
	private TextBox _txtComb;

	[AccessedThroughProperty("lblComb")]
	private Label _lblComb;

	[AccessedThroughProperty("txtSize")]
	private TextBox _txtSize;

	[AccessedThroughProperty("lblSize")]
	private Label _lblSize;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtMasterSTRNo")]
	private TextBox _txtMasterSTRNo;

	[AccessedThroughProperty("chkIncludeSource")]
	private CheckBox _chkIncludeSource;

	private DataTable dtShop;

	private DataTable dtProductHelp;

	private STROneToOne objModel;

	private int intMaster_STRID;

	private string vSTRMode;

	internal virtual TabControl TabBlockProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabBlockProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabBlockProducts = value;
		}
	}

	internal virtual TabPage TabPgBlockProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBlockProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBlockProducts = value;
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

	internal virtual GridEX grdDelivery
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDelivery;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDelivery = value;
		}
	}

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnGenerate = value;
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

	internal virtual TextBox txtMasterSTRRef
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMasterSTRRef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMasterSTRRef = value;
		}
	}

	internal virtual TextBox txtSourceShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSourceShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSourceShop = value;
		}
	}

	internal virtual DateTimePicker dtpSTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpSTR = value;
		}
	}

	internal virtual Label lblPaymentAmt
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPaymentAmt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPaymentAmt = value;
		}
	}

	internal virtual Label lblShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShop = value;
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

	internal virtual TextBox txtComb
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComb = value;
		}
	}

	internal virtual Label lblComb
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComb = value;
		}
	}

	internal virtual TextBox txtSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSize = value;
		}
	}

	internal virtual Label lblSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSize = value;
		}
	}

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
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

	internal virtual TextBox txtMasterSTRNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMasterSTRNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMasterSTRNo = value;
		}
	}

	internal virtual CheckBox chkIncludeSource
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIncludeSource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIncludeSource = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmMasterSTRViewDetail));
		this.TabBlockProducts = new System.Windows.Forms.TabControl();
		this.TabPgBlockProducts = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtComb = new System.Windows.Forms.TextBox();
		this.lblComb = new System.Windows.Forms.Label();
		this.txtSize = new System.Windows.Forms.TextBox();
		this.lblSize = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdDelivery = new Janus.Windows.GridEX.GridEX();
		this.btnGenerate = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkIncludeSource = new System.Windows.Forms.CheckBox();
		this.txtMasterSTRNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtMasterSTRRef = new System.Windows.Forms.TextBox();
		this.txtSourceShop = new System.Windows.Forms.TextBox();
		this.dtpSTR = new System.Windows.Forms.DateTimePicker();
		this.lblPaymentAmt = new System.Windows.Forms.Label();
		this.lblShop = new System.Windows.Forms.Label();
		this.lblName = new System.Windows.Forms.Label();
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
		this.TabBlockProducts.SuspendLayout();
		this.TabPgBlockProducts.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDelivery).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabBlockProducts.Controls.Add(this.TabPgBlockProducts);
		System.Windows.Forms.TabControl tabBlockProducts = this.TabBlockProducts;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabBlockProducts.Location = location;
		System.Windows.Forms.TabControl tabBlockProducts2 = this.TabBlockProducts;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabBlockProducts2.Margin = margin;
		this.TabBlockProducts.Name = "TabBlockProducts";
		System.Windows.Forms.TabControl tabBlockProducts3 = this.TabBlockProducts;
		location = new System.Drawing.Point(0, 0);
		tabBlockProducts3.Padding = location;
		this.TabBlockProducts.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabBlockProducts4 = this.TabBlockProducts;
		System.Drawing.Size size = new System.Drawing.Size(1028, 550);
		tabBlockProducts4.Size = size;
		this.TabBlockProducts.TabIndex = 3;
		this.TabPgBlockProducts.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgBlockProducts = this.TabPgBlockProducts;
		location = new System.Drawing.Point(4, 22);
		tabPgBlockProducts.Location = location;
		this.TabPgBlockProducts.Name = "TabPgBlockProducts";
		System.Windows.Forms.TabPage tabPgBlockProducts2 = this.TabPgBlockProducts;
		margin = new System.Windows.Forms.Padding(3);
		tabPgBlockProducts2.Padding = margin;
		System.Windows.Forms.TabPage tabPgBlockProducts3 = this.TabPgBlockProducts;
		size = new System.Drawing.Size(1020, 524);
		tabPgBlockProducts3.Size = size;
		this.TabPgBlockProducts.TabIndex = 0;
		this.TabPgBlockProducts.Text = "Master STR Detail (View Only)";
		this.TabPgBlockProducts.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1014, 521);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.GroupBox4);
		this.Panel2.Controls.Add(this.GroupBox2);
		this.Panel2.Controls.Add(this.GroupBox3);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(6, 10);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(1005, 510);
		panel2.Size = size;
		this.Panel2.TabIndex = 0;
		this.GroupBox4.Controls.Add(this.txtComb);
		this.GroupBox4.Controls.Add(this.lblComb);
		this.GroupBox4.Controls.Add(this.txtSize);
		this.GroupBox4.Controls.Add(this.lblSize);
		this.GroupBox4.Controls.Add(this.txtCode);
		this.GroupBox4.Controls.Add(this.Label2);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(457, 8);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(536, 101);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 4;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Selected Product Information";
		this.txtComb.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtComb;
		location = new System.Drawing.Point(306, 44);
		textBox.Location = location;
		this.txtComb.Name = "txtComb";
		System.Windows.Forms.TextBox textBox2 = this.txtComb;
		size = new System.Drawing.Size(185, 20);
		textBox2.Size = size;
		this.txtComb.TabIndex = 35;
		System.Windows.Forms.Label label = this.lblComb;
		location = new System.Drawing.Point(303, 26);
		label.Location = location;
		this.lblComb.Name = "lblComb";
		System.Windows.Forms.Label label2 = this.lblComb;
		size = new System.Drawing.Size(37, 17);
		label2.Size = size;
		this.lblComb.TabIndex = 34;
		this.lblComb.Text = "Comb";
		this.txtSize.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtSize;
		location = new System.Drawing.Point(217, 44);
		textBox3.Location = location;
		this.txtSize.Name = "txtSize";
		System.Windows.Forms.TextBox textBox4 = this.txtSize;
		size = new System.Drawing.Size(83, 20);
		textBox4.Size = size;
		this.txtSize.TabIndex = 33;
		System.Windows.Forms.Label label3 = this.lblSize;
		location = new System.Drawing.Point(214, 26);
		label3.Location = location;
		this.lblSize.Name = "lblSize";
		System.Windows.Forms.Label label4 = this.lblSize;
		size = new System.Drawing.Size(37, 17);
		label4.Size = size;
		this.lblSize.TabIndex = 32;
		this.lblSize.Text = "Size";
		this.txtCode.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtCode;
		location = new System.Drawing.Point(6, 44);
		textBox5.Location = location;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox6 = this.txtCode;
		size = new System.Drawing.Size(205, 20);
		textBox6.Size = size;
		this.txtCode.TabIndex = 30;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(9, 29);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(37, 17);
		label6.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Code";
		this.GroupBox2.Controls.Add(this.grdDelivery);
		this.GroupBox2.Controls.Add(this.btnGenerate);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(5, 115);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1002, 391);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 3;
		this.GroupBox2.TabStop = false;
		this.grdDelivery.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdDelivery_DesignTimeLayout.LayoutString");
		this.grdDelivery.DesignTimeLayout = gridEXLayout;
		this.grdDelivery.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDelivery.EmptyRows = true;
		this.grdDelivery.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdDelivery.GroupByBoxVisible = false;
		this.grdDelivery.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDelivery;
		location = new System.Drawing.Point(4, 257);
		gridEX.Location = location;
		this.grdDelivery.Name = "grdDelivery";
		this.grdDelivery.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDelivery;
		size = new System.Drawing.Size(986, 132);
		gridEX2.Size = size;
		this.grdDelivery.TabIndex = 36;
		this.grdDelivery.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDelivery.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button = this.btnGenerate;
		location = new System.Drawing.Point(5, 422);
		button.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button2 = this.btnGenerate;
		size = new System.Drawing.Size(110, 23);
		button2.Size = size;
		this.btnGenerate.TabIndex = 35;
		this.btnGenerate.Text = "Generate STR";
		this.btnGenerate.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(3, 50);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 201);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox3.Controls.Add(this.chkIncludeSource);
		this.GroupBox3.Controls.Add(this.txtMasterSTRNo);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.txtMasterSTRRef);
		this.GroupBox3.Controls.Add(this.txtSourceShop);
		this.GroupBox3.Controls.Add(this.dtpSTR);
		this.GroupBox3.Controls.Add(this.lblPaymentAmt);
		this.GroupBox3.Controls.Add(this.lblShop);
		this.GroupBox3.Controls.Add(this.lblName);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(5, 3);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(452, 106);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 2;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkIncludeSource;
		location = new System.Drawing.Point(121, 88);
		checkBox.Location = location;
		this.chkIncludeSource.Name = "chkIncludeSource";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIncludeSource;
		size = new System.Drawing.Size(216, 17);
		checkBox2.Size = size;
		this.chkIncludeSource.TabIndex = 35;
		this.chkIncludeSource.Text = "Include Source Qty";
		this.chkIncludeSource.UseVisualStyleBackColor = true;
		this.txtMasterSTRNo.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtMasterSTRNo;
		location = new System.Drawing.Point(121, 12);
		textBox7.Location = location;
		this.txtMasterSTRNo.Name = "txtMasterSTRNo";
		System.Windows.Forms.TextBox textBox8 = this.txtMasterSTRNo;
		size = new System.Drawing.Size(149, 20);
		textBox8.Size = size;
		this.txtMasterSTRNo.TabIndex = 34;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(9, 17);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(89, 15);
		label8.Size = size;
		this.Label1.TabIndex = 32;
		this.Label1.Text = "Master STR No.";
		System.Windows.Forms.TextBox textBox9 = this.txtMasterSTRRef;
		location = new System.Drawing.Point(121, 64);
		textBox9.Location = location;
		this.txtMasterSTRRef.Name = "txtMasterSTRRef";
		System.Windows.Forms.TextBox textBox10 = this.txtMasterSTRRef;
		size = new System.Drawing.Size(314, 20);
		textBox10.Size = size;
		this.txtMasterSTRRef.TabIndex = 31;
		this.txtSourceShop.Enabled = false;
		System.Windows.Forms.TextBox textBox11 = this.txtSourceShop;
		location = new System.Drawing.Point(121, 38);
		textBox11.Location = location;
		this.txtSourceShop.Name = "txtSourceShop";
		System.Windows.Forms.TextBox textBox12 = this.txtSourceShop;
		size = new System.Drawing.Size(314, 20);
		textBox12.Size = size;
		this.txtSourceShop.TabIndex = 30;
		this.dtpSTR.CustomFormat = "dd/MMM/yyyy";
		this.dtpSTR.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpSTR;
		location = new System.Drawing.Point(329, 15);
		dateTimePicker.Location = location;
		this.dtpSTR.Name = "dtpSTR";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpSTR;
		size = new System.Drawing.Size(106, 20);
		dateTimePicker2.Size = size;
		this.dtpSTR.TabIndex = 28;
		System.Windows.Forms.Label label9 = this.lblPaymentAmt;
		location = new System.Drawing.Point(9, 67);
		label9.Location = location;
		this.lblPaymentAmt.Name = "lblPaymentAmt";
		System.Windows.Forms.Label label10 = this.lblPaymentAmt;
		size = new System.Drawing.Size(112, 15);
		label10.Size = size;
		this.lblPaymentAmt.TabIndex = 4;
		this.lblPaymentAmt.Text = "Master STR Ref No.";
		System.Windows.Forms.Label label11 = this.lblShop;
		location = new System.Drawing.Point(9, 41);
		label11.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label12 = this.lblShop;
		size = new System.Drawing.Size(77, 15);
		label12.Size = size;
		this.lblShop.TabIndex = 2;
		this.lblShop.Text = "Source Shop";
		System.Windows.Forms.Label label13 = this.lblName;
		location = new System.Drawing.Point(276, 19);
		label13.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label14 = this.lblName;
		size = new System.Drawing.Size(47, 15);
		label14.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Date";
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 4;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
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
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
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
		this.btnCancel.TabIndex = 2;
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
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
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
		this.btnDelete.TabIndex = 3;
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
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 4;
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
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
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
		this.btnSave.TabIndex = 0;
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
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1022, 738);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabBlockProducts);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmMasterSTRViewDetail";
		this.Text = "frmMasterSTRViewDetail";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabBlockProducts.ResumeLayout(false);
		this.TabPgBlockProducts.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDelivery).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns[0].Caption = "Sr No";
		grdAllRecords.RootTable.Columns[3].Caption = "Product Name";
		grdAllRecords.RootTable.Columns[4].Caption = "Code";
		grdAllRecords.RootTable.Columns[7].Caption = "Combinition";
		grdAllRecords.RootTable.Columns[5].Caption = "Size";
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(vSTRMode, "Many to One", TextCompare: false) == 0)
		{
			grdAllRecords.RootTable.Columns[9].Caption = "Dest Bal";
		}
		else
		{
			grdAllRecords.RootTable.Columns[9].Caption = "Source Bal";
		}
		grdAllRecords.RootTable.Columns[10].Visible = false;
		grdAllRecords.RootTable.Columns[6].Visible = false;
		grdAllRecords.RootTable.Columns[8].Visible = false;
		grdAllRecords.RootTable.Columns[2].Visible = false;
		grdAllRecords.RootTable.Columns[1].Visible = false;
		grdAllRecords.RootTable.Columns[Enum.GetNames(typeof(GridCols)).Length].Visible = false;
		grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
		grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
		grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
		grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
		checked
		{
			grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].TextAlignment = TextAlignment.Far;
			int num = Enum.GetNames(typeof(GridCols)).Length + 1;
			int num2 = grdAllRecords.RootTable.Columns.Count - 3;
			int num3 = num;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				grdAllRecords.RootTable.Columns[num3].Visible = false;
				grdAllRecords.RootTable.Columns[num3 + 2].Caption = "Prev Bal";
				grdAllRecords.RootTable.Columns[num3 + 2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[num3 + 2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[num3 + 2].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[num3 + 2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[num3 + 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[num3 + 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[num3 + 1].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[num3 + 1].TextAlignment = TextAlignment.Far;
				num3 += 2;
				num3++;
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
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
		MasterSTRView masterSTRView = new MasterSTRView();
		masterSTRView.Master_STRID = intMaster_STRID;
		DataTable dataTable = new STRMasterViewDAL().Get_STR_MasterInfo(masterSTRView);
		if (dataTable.Rows.Count > 0)
		{
			txtMasterSTRNo.Text = Conversions.ToString(intMaster_STRID);
			dtpSTR.Value = Conversions.ToDate(dataTable.Rows[0]["str_date"]);
			txtMasterSTRRef.Text = Conversions.ToString(dataTable.Rows[0]["str_name"]);
			txtSourceShop.Text = Conversions.ToString(dataTable.Rows[0]["shop_name"]);
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Include_Ordered_Qty"])))
			{
				chkIncludeSource.Checked = Conversions.ToBoolean(dataTable.Rows[0]["Include_Ordered_Qty"]);
			}
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		return true;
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
		btnFirst.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
		btnLast.Enabled = false;
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
		btnNew.Enabled = false;
		btnCancel.Enabled = false;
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

	private DataTable GetStr_ProductInfo()
	{
		MasterSTRView masterSTRView = new MasterSTRView();
		masterSTRView.Master_STRID = intMaster_STRID;
		return new STRMasterViewDAL().Get_STR_ProductInfo(masterSTRView);
	}

	private DataTable GetStr_ShopInfo()
	{
		MasterSTRView masterSTRView = new MasterSTRView();
		masterSTRView.Master_STRID = intMaster_STRID;
		DataTable dataTable = new STRMasterViewDAL().Get_STR_ShopInfo(masterSTRView);
		UniqueConstraint constraint = new UniqueConstraint("ShopID", dataTable.Columns["Shop_ID"], isPrimaryKey: true);
		dataTable.Constraints.Add(constraint);
		return dataTable;
	}

	private DataTable GetStr_ShopQty()
	{
		MasterSTRView masterSTRView = new MasterSTRView();
		masterSTRView.Master_STRID = intMaster_STRID;
		DataTable dataTable = new STRMasterViewDAL().Get_STR_ShopQty(masterSTRView);
		DataColumn[] columns = new DataColumn[3]
		{
			dataTable.Columns["Product_Item_ID"],
			dataTable.Columns["Shop_ID"],
			dataTable.Columns["str_id"]
		};
		dataTable.Constraints.Add("PK", columns, primaryKey: true);
		return dataTable;
	}

	private DataTable MergeSTRProductAndShops()
	{
		DataTable str_ProductInfo = GetStr_ProductInfo();
		DataTable str_ShopInfo = GetStr_ShopInfo();
		DataTable str_ShopQty = GetStr_ShopQty();
		checked
		{
			int num = str_ShopInfo.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataColumn dataColumn = new DataColumn();
				DataColumn dataColumn2 = new DataColumn();
				DataColumn dataColumn3 = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn2.DataType = typeof(double);
				dataColumn3.DataType = typeof(double);
				dataColumn.ColumnName = str_ShopInfo.Rows[num2]["Shop_ID"].ToString();
				str_ProductInfo.Columns.Add(dataColumn);
				dataColumn2.ColumnName = str_ShopInfo.Rows[num2]["Shop_name"].ToString();
				str_ProductInfo.Columns.Add(dataColumn2);
				dataColumn3.ColumnName = str_ShopInfo.Rows[num2]["Shop_Name"].ToString() + "-Prev Bal";
				str_ProductInfo.Columns.Add(dataColumn3);
				num2++;
			}
			DataColumn dataColumn4 = new DataColumn();
			DataColumn dataColumn5 = new DataColumn();
			dataColumn4.DataType = typeof(double);
			dataColumn5.DataType = typeof(double);
			dataColumn4.ColumnName = "Total Order Qty";
			dataColumn5.ColumnName = "Src.Bal Qty";
			if (!str_ProductInfo.Columns.Contains("Total Order Qty"))
			{
				str_ProductInfo.Columns.Add(dataColumn4);
			}
			if (!str_ProductInfo.Columns.Contains("Src.Bal Qty"))
			{
				str_ProductInfo.Columns.Add(dataColumn5);
			}
			int num5 = str_ProductInfo.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				double num8 = 0.0;
				str_ProductInfo.Rows[num6]["Sr_No"] = num6 + 1;
				int num9 = Enum.GetNames(typeof(GridCols)).Length + 2;
				int num10 = str_ProductInfo.Columns.Count - 3;
				int num11 = num9;
				while (true)
				{
					int num12 = num11;
					num4 = num10;
					if (num12 > num4)
					{
						break;
					}
					string[] keys = new string[3]
					{
						Conversions.ToString(str_ProductInfo.Rows[num6]["Product_item_id"]),
						str_ProductInfo.Columns[num11 - 1].ColumnName,
						Conversions.ToString(str_ProductInfo.Rows[num6]["str_id"])
					};
					DataRow dataRow = str_ShopQty.Rows.Find(keys);
					if (dataRow != null)
					{
						str_ProductInfo.Rows[num6][num11] = RuntimeHelpers.GetObjectValue(dataRow["receive_quantity"]);
						str_ProductInfo.Rows[num6][num11 + 1] = RuntimeHelpers.GetObjectValue(dataRow["Shop_Balance"]);
						string left = dataRow["Order_Quantity"].ToString();
						double num13 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, string.Empty, TextCompare: false) != 0) ? Convert.ToDouble(dataRow["Order_Quantity"].ToString()) : 0.0);
						num8 += num13;
					}
					num11 += 3;
				}
				str_ProductInfo.Rows[num6]["Total Order Qty"] = num8;
				str_ProductInfo.Rows[num6]["Src.Bal Qty"] = 0.0;
				num6++;
			}
			grdAllRecords.DataSource = str_ProductInfo;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			DataTable result = default(DataTable);
			return result;
		}
	}

	private DataTable FillGrid_DeliveryMedia()
	{
		MasterSTRView masterSTRView = new MasterSTRView();
		masterSTRView.Master_STRID = intMaster_STRID;
		DataTable dataSource = new STRMasterViewDAL().Get_DeliveryMedia(masterSTRView);
		grdDelivery.DataSource = dataSource;
		grdDelivery.RetrieveStructure();
		DataTable result = default(DataTable);
		return result;
	}

	public frmMasterSTRViewDetail()
	{
		base.KeyDown += frmMasterSTRViewDetail_KeyDown;
		base.Load += frmMasterSTRViewDetail_Load;
		base.Resize += frmMasterSTRViewDetail_Resize;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		InitializeComponent();
	}

	public frmMasterSTRViewDetail(int Master_STRID, string STRMode)
		: this()
	{
		intMaster_STRID = Master_STRID;
		vSTRMode = STRMode;
	}

	private void frmMasterSTRViewDetail_KeyDown(object sender, KeyEventArgs e)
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
			else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmMasterSTRViewDetail_Load(object sender, EventArgs e)
	{
		GetAllRecords();
		MergeSTRProductAndShops();
		FillGrid_DeliveryMedia();
		SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(vSTRMode, "Many to One", TextCompare: false) == 0)
		{
			lblShop.Text = "Destination Shop";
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
			objModel = null;
		}
	}

	private void frmMasterSTRViewDetail_Resize(object sender, EventArgs e)
	{
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount > 0)
		{
			txtCode.Text = grdAllRecords.GetRow().Cells[4].Text;
			txtComb.Text = grdAllRecords.GetRow().Cells[7].Text;
			txtSize.Text = grdAllRecords.GetRow().Cells[5].Text;
		}
	}
}
