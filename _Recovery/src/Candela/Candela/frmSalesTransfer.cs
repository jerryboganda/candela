using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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
public class frmSalesTransfer : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnCalculate")]
	private Button _btnCalculate;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnShowDetail")]
	private Button _btnShowDetail;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtNonCCSales")]
	private TextBox _txtNonCCSales;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtCCSales")]
	private TextBox _txtCCSales;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtNonCCSalesPercent")]
	private TextBox _txtNonCCSalesPercent;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("grdResult")]
	private GridEX _grdResult;

	[AccessedThroughProperty("txtTransferAmount")]
	private TextBox _txtTransferAmount;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("btnTransferSales")]
	private Button _btnTransferSales;

	[AccessedThroughProperty("btnTransferConfig")]
	private Button _btnTransferConfig;

	[AccessedThroughProperty("cmbShop")]
	private ComboBox _cmbShop;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("grdShops")]
	private GridEX _grdShops;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lblOverAllProgress")]
	private Label _lblOverAllProgress;

	[AccessedThroughProperty("pbSaleTransfer")]
	private ProgressBar _pbSaleTransfer;

	[AccessedThroughProperty("lblSaleTransfer")]
	private Label _lblSaleTransfer;

	[AccessedThroughProperty("pbOverAll")]
	private ProgressBar _pbOverAll;

	[AccessedThroughProperty("chkSelectAll")]
	private CheckBox _chkSelectAll;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("cmbCalculationMethod")]
	private ComboBox _cmbCalculationMethod;

	private NameValueCollection mobjControlList;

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

	internal virtual Button btnCalculate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCalculate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCalculate_Click;
			if (_btnCalculate != null)
			{
				_btnCalculate.Click -= value2;
			}
			_btnCalculate = value;
			if (_btnCalculate != null)
			{
				_btnCalculate.Click += value2;
			}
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

	internal virtual Button btnShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnShowDetail_Click;
			if (_btnShowDetail != null)
			{
				_btnShowDetail.Click -= value2;
			}
			_btnShowDetail = value;
			if (_btnShowDetail != null)
			{
				_btnShowDetail.Click += value2;
			}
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

	internal virtual TextBox txtNonCCSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNonCCSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNonCCSales = value;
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

	internal virtual TextBox txtCCSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCCSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCCSales = value;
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

	internal virtual TextBox txtNonCCSalesPercent
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNonCCSalesPercent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNonCCSalesPercent = value;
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

	public virtual GridEX grdResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResult = value;
		}
	}

	internal virtual TextBox txtTransferAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransferAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransferAmount = value;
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

	internal virtual Button btnTransferSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTransferSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTransfer_Click;
			if (_btnTransferSales != null)
			{
				_btnTransferSales.Click -= value2;
			}
			_btnTransferSales = value;
			if (_btnTransferSales != null)
			{
				_btnTransferSales.Click += value2;
			}
		}
	}

	internal virtual Button btnTransferConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTransferConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTransfer_Click;
			if (_btnTransferConfig != null)
			{
				_btnTransferConfig.Click -= value2;
			}
			_btnTransferConfig = value;
			if (_btnTransferConfig != null)
			{
				_btnTransferConfig.Click += value2;
			}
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
				_cmbShop.Leave -= value2;
			}
			_cmbShop = value;
			if (_cmbShop != null)
			{
				_cmbShop.Leave += value2;
			}
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	public virtual GridEX grdShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdShops = value;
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

	internal virtual Label lblOverAllProgress
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOverAllProgress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOverAllProgress = value;
		}
	}

	internal virtual ProgressBar pbSaleTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbSaleTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbSaleTransfer = value;
		}
	}

	internal virtual Label lblSaleTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSaleTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSaleTransfer = value;
		}
	}

	internal virtual ProgressBar pbOverAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbOverAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pbOverAll = value;
		}
	}

	internal virtual CheckBox chkSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAll_CheckedChanged;
			if (_chkSelectAll != null)
			{
				_chkSelectAll.CheckedChanged -= value2;
			}
			_chkSelectAll = value;
			if (_chkSelectAll != null)
			{
				_chkSelectAll.CheckedChanged += value2;
			}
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

	internal virtual ComboBox cmbCalculationMethod
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCalculationMethod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCalculationMethod = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSalesTransfer()
	{
		base.Load += frmSalesTransfer_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSalesTransfer));
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnCalculate = new System.Windows.Forms.Button();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnShowDetail = new System.Windows.Forms.Button();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtNonCCSales = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbShop = new System.Windows.Forms.ComboBox();
		this.txtTransferAmount = new System.Windows.Forms.TextBox();
		this.txtNonCCSalesPercent = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtCCSales = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.pbSaleTransfer = new System.Windows.Forms.ProgressBar();
		this.lblSaleTransfer = new System.Windows.Forms.Label();
		this.pbOverAll = new System.Windows.Forms.ProgressBar();
		this.lblOverAllProgress = new System.Windows.Forms.Label();
		this.grdShops = new Janus.Windows.GridEX.GridEX();
		this.grdResult = new Janus.Windows.GridEX.GridEX();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.cmbCalculationMethod = new System.Windows.Forms.ComboBox();
		this.chkSelectAll = new System.Windows.Forms.CheckBox();
		this.btnTransferConfig = new System.Windows.Forms.Button();
		this.btnTransferSales = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShops).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdResult).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		System.Drawing.Point location = new System.Drawing.Point(681, 19);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		System.Drawing.Size size = new System.Drawing.Size(135, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 3;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(682, 3);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(53, 13);
		label2.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Start date";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		location = new System.Drawing.Point(12, 32);
		dateTimePicker3.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpToDate;
		size = new System.Drawing.Size(135, 20);
		dateTimePicker4.Size = size;
		this.dtpToDate.TabIndex = 5;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(13, 16);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(44, 13);
		label4.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "Till date";
		System.Windows.Forms.Button button = this.btnCalculate;
		location = new System.Drawing.Point(386, 29);
		button.Location = location;
		this.btnCalculate.Name = "btnCalculate";
		System.Windows.Forms.Button button2 = this.btnCalculate;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnCalculate.TabIndex = 8;
		this.btnCalculate.Text = "Calculate";
		this.btnCalculate.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(153, 32);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(100, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 7;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(150, 16);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(39, 13);
		label6.Size = size;
		this.Label3.TabIndex = 6;
		this.Label3.Text = "Sale %";
		System.Windows.Forms.Button button3 = this.btnShowDetail;
		location = new System.Drawing.Point(433, 16);
		button3.Location = location;
		this.btnShowDetail.Name = "btnShowDetail";
		System.Windows.Forms.Button button4 = this.btnShowDetail;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnShowDetail.TabIndex = 9;
		this.btnShowDetail.Text = "Show Detail";
		this.btnShowDetail.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(6, 16);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(74, 13);
		label8.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Non C.C sales";
		System.Windows.Forms.TextBox textBox3 = this.txtNonCCSales;
		location = new System.Drawing.Point(9, 32);
		textBox3.Location = location;
		this.txtNonCCSales.Name = "txtNonCCSales";
		this.txtNonCCSales.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtNonCCSales;
		size = new System.Drawing.Size(100, 20);
		textBox4.Size = size;
		this.txtNonCCSales.TabIndex = 1;
		this.txtNonCCSales.TabStop = false;
		this.txtNonCCSales.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox1.Controls.Add(this.cmbShop);
		this.GroupBox1.Controls.Add(this.txtTransferAmount);
		this.GroupBox1.Controls.Add(this.txtNonCCSalesPercent);
		this.GroupBox1.Controls.Add(this.dtpFromDate);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.txtCCSales);
		this.GroupBox1.Controls.Add(this.btnShowDetail);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtNonCCSales);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(0, 59);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(945, 58);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Summary";
		this.GroupBox1.Visible = false;
		this.cmbShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbShop;
		location = new System.Drawing.Point(529, 19);
		comboBox.Location = location;
		this.cmbShop.Name = "cmbShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShop;
		size = new System.Drawing.Size(146, 21);
		comboBox2.Size = size;
		this.cmbShop.TabIndex = 1;
		System.Windows.Forms.TextBox textBox5 = this.txtTransferAmount;
		location = new System.Drawing.Point(327, 32);
		textBox5.Location = location;
		this.txtTransferAmount.Name = "txtTransferAmount";
		this.txtTransferAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtTransferAmount;
		size = new System.Drawing.Size(100, 20);
		textBox6.Size = size;
		this.txtTransferAmount.TabIndex = 7;
		this.txtTransferAmount.TabStop = false;
		this.txtTransferAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox7 = this.txtNonCCSalesPercent;
		location = new System.Drawing.Point(115, 32);
		textBox7.Location = location;
		this.txtNonCCSalesPercent.Name = "txtNonCCSalesPercent";
		this.txtNonCCSalesPercent.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtNonCCSalesPercent;
		size = new System.Drawing.Size(100, 20);
		textBox8.Size = size;
		this.txtNonCCSalesPercent.TabIndex = 3;
		this.txtNonCCSalesPercent.TabStop = false;
		this.txtNonCCSalesPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(324, 16);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(98, 13);
		label10.Size = size;
		this.Label7.TabIndex = 6;
		this.Label7.Text = "Est transfer amount";
		System.Windows.Forms.TextBox textBox9 = this.txtCCSales;
		location = new System.Drawing.Point(221, 32);
		textBox9.Location = location;
		this.txtCCSales.Name = "txtCCSales";
		this.txtCCSales.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtCCSales;
		size = new System.Drawing.Size(100, 20);
		textBox10.Size = size;
		this.txtCCSales.TabIndex = 5;
		this.txtCCSales.TabStop = false;
		this.txtCCSales.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label8;
		location = new System.Drawing.Point(529, 3);
		label11.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label12 = this.Label8;
		size = new System.Drawing.Size(32, 13);
		label12.Size = size;
		this.Label8.TabIndex = 0;
		this.Label8.Text = "Shop";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(112, 16);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(55, 13);
		label14.Size = size;
		this.Label6.TabIndex = 2;
		this.Label6.Text = "Non CC %";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(218, 16);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(53, 13);
		label16.Size = size;
		this.Label5.TabIndex = 4;
		this.Label5.Text = "C.C Sales";
		this.GroupBox2.Controls.Add(this.Panel1);
		this.GroupBox2.Controls.Add(this.grdShops);
		this.GroupBox2.Controls.Add(this.grdResult);
		this.GroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(0, 117);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(945, 375);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Details";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Panel1.Controls.Add(this.pbSaleTransfer);
		this.Panel1.Controls.Add(this.lblSaleTransfer);
		this.Panel1.Controls.Add(this.pbOverAll);
		this.Panel1.Controls.Add(this.lblOverAllProgress);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(229, 81);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(416, 74);
		panel2.Size = size;
		this.Panel1.TabIndex = 4;
		this.Panel1.Visible = false;
		this.pbSaleTransfer.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.ProgressBar progressBar = this.pbSaleTransfer;
		location = new System.Drawing.Point(0, 49);
		progressBar.Location = location;
		this.pbSaleTransfer.Name = "pbSaleTransfer";
		System.Windows.Forms.ProgressBar progressBar2 = this.pbSaleTransfer;
		size = new System.Drawing.Size(416, 23);
		progressBar2.Size = size;
		this.pbSaleTransfer.TabIndex = 3;
		this.lblSaleTransfer.AutoSize = true;
		this.lblSaleTransfer.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.Label label17 = this.lblSaleTransfer;
		location = new System.Drawing.Point(0, 36);
		label17.Location = location;
		this.lblSaleTransfer.Name = "lblSaleTransfer";
		System.Windows.Forms.Label label18 = this.lblSaleTransfer;
		size = new System.Drawing.Size(117, 13);
		label18.Size = size;
		this.lblSaleTransfer.TabIndex = 2;
		this.lblSaleTransfer.Text = "Sales transfer progress:";
		this.pbOverAll.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.ProgressBar progressBar3 = this.pbOverAll;
		location = new System.Drawing.Point(0, 13);
		progressBar3.Location = location;
		this.pbOverAll.Name = "pbOverAll";
		System.Windows.Forms.ProgressBar progressBar4 = this.pbOverAll;
		size = new System.Drawing.Size(416, 23);
		progressBar4.Size = size;
		this.pbOverAll.TabIndex = 1;
		this.lblOverAllProgress.AutoSize = true;
		this.lblOverAllProgress.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.Label label19 = this.lblOverAllProgress;
		location = new System.Drawing.Point(0, 0);
		label19.Location = location;
		this.lblOverAllProgress.Name = "lblOverAllProgress";
		System.Windows.Forms.Label label20 = this.lblOverAllProgress;
		size = new System.Drawing.Size(89, 13);
		label20.Size = size;
		this.lblOverAllProgress.TabIndex = 0;
		this.lblOverAllProgress.Text = "Over all progress:";
		this.grdShops.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdShops.AlternatingColors = true;
		this.grdShops.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Search......</FilterRowInfoText></LocalizableData>";
		this.grdShops.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShops.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grdShops.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdShops.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdShops.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdShops.GroupByBoxVisible = false;
		this.grdShops.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdShops;
		location = new System.Drawing.Point(3, 16);
		gridEX.Location = location;
		this.grdShops.Name = "grdShops";
		this.grdShops.RecordNavigator = true;
		this.grdShops.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdShops;
		size = new System.Drawing.Size(939, 356);
		gridEX2.Size = size;
		this.grdShops.TabIndex = 3;
		this.grdShops.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShops.TabStop = false;
		this.grdShops.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.grdResult.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdResult.AlternatingColors = true;
		this.grdResult.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Search......</FilterRowInfoText></LocalizableData>";
		this.grdResult.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		gridEXLayout.LayoutString = resources.GetString("grdResult_DesignTimeLayout.LayoutString");
		this.grdResult.DesignTimeLayout = gridEXLayout;
		this.grdResult.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdResult.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdResult.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdResult.GroupByBoxVisible = false;
		this.grdResult.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdResult;
		location = new System.Drawing.Point(3, 16);
		gridEX3.Location = location;
		this.grdResult.Name = "grdResult";
		this.grdResult.RecordNavigator = true;
		this.grdResult.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdResult;
		size = new System.Drawing.Size(372, 356);
		gridEX4.Size = size;
		this.grdResult.TabIndex = 0;
		this.grdResult.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdResult.TabStop = false;
		this.grdResult.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.GroupBox3.Controls.Add(this.Label9);
		this.GroupBox3.Controls.Add(this.cmbCalculationMethod);
		this.GroupBox3.Controls.Add(this.chkSelectAll);
		this.GroupBox3.Controls.Add(this.btnTransferConfig);
		this.GroupBox3.Controls.Add(this.btnTransferSales);
		this.GroupBox3.Controls.Add(this.dtpToDate);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.TextBox1);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.btnCalculate);
		this.GroupBox3.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(0, 0);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(945, 59);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Criteria";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label9;
		location = new System.Drawing.Point(256, 16);
		label21.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label22 = this.Label9;
		size = new System.Drawing.Size(116, 13);
		label22.Size = size;
		this.Label9.TabIndex = 14;
		this.Label9.Text = "Percentage calculation";
		this.cmbCalculationMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCalculationMethod.FormattingEnabled = true;
		this.cmbCalculationMethod.Items.AddRange(new object[2] { "Overall", "Non Credit" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbCalculationMethod;
		location = new System.Drawing.Point(259, 32);
		comboBox3.Location = location;
		this.cmbCalculationMethod.Name = "cmbCalculationMethod";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbCalculationMethod;
		size = new System.Drawing.Size(121, 21);
		comboBox4.Size = size;
		this.cmbCalculationMethod.TabIndex = 13;
		this.chkSelectAll.AutoSize = true;
		this.chkSelectAll.Checked = true;
		this.chkSelectAll.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkSelectAll;
		location = new System.Drawing.Point(694, 33);
		checkBox.Location = location;
		this.chkSelectAll.Name = "chkSelectAll";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSelectAll;
		size = new System.Drawing.Size(122, 17);
		checkBox2.Size = size;
		this.chkSelectAll.TabIndex = 12;
		this.chkSelectAll.Text = "Select/De-Select All";
		this.chkSelectAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnTransferConfig;
		location = new System.Drawing.Point(557, 29);
		button5.Location = location;
		this.btnTransferConfig.Name = "btnTransferConfig";
		System.Windows.Forms.Button button6 = this.btnTransferConfig;
		size = new System.Drawing.Size(129, 23);
		button6.Size = size;
		this.btnTransferConfig.TabIndex = 11;
		this.btnTransferConfig.Text = "Transfer configurations";
		this.btnTransferConfig.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnTransferSales;
		location = new System.Drawing.Point(467, 29);
		button7.Location = location;
		this.btnTransferSales.Name = "btnTransferSales";
		System.Windows.Forms.Button button8 = this.btnTransferSales;
		size = new System.Drawing.Size(84, 23);
		button8.Size = size;
		this.btnTransferSales.TabIndex = 10;
		this.btnTransferSales.Text = "Transfer sales";
		this.btnTransferSales.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(945, 492);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox3);
		this.Name = "frmSalesTransfer";
		this.Text = "Sales Transfer";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShops).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdResult).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (cmbCalculationMethod.SelectedIndex == 0)
			{
				grdShops.RootTable.Columns["NonCCPercentage"].Caption = TextBox1.Text + "% of sales";
			}
			else
			{
				grdShops.RootTable.Columns["NonCCPercentage"].Caption = TextBox1.Text + "% of Non CC sales";
			}
			grdShops.RootTable.Columns["CCPercentage"].Caption = "CC % of sales";
			grdShops.AllowEdit = InheritableBoolean.True;
			grdShops.RootTable.Columns[0].Visible = false;
			grdShops.RootTable.Columns[1].Visible = false;
			grdShops.RootTable.Columns[3].Visible = false;
			grdShops.RootTable.Columns["NonCCSale"].FormatString = "N";
			grdShops.RootTable.Columns["NonCCPercentage"].FormatString = "N";
			grdShops.RootTable.Columns["CCSale"].FormatString = "N";
			grdShops.RootTable.Columns["EstTransferAmount"].FormatString = "N";
			grdShops.RootTable.Columns["NonCCSale"].TextAlignment = TextAlignment.Far;
			grdShops.RootTable.Columns["NonCCPercentage"].TextAlignment = TextAlignment.Far;
			grdShops.RootTable.Columns["CCSale"].TextAlignment = TextAlignment.Far;
			grdShops.RootTable.Columns["EstTransferAmount"].TextAlignment = TextAlignment.Far;
			grdShops.RootTable.Columns["NonCCSale"].AggregateFunction = AggregateFunction.Sum;
			grdShops.RootTable.Columns["NonCCPercentage"].AggregateFunction = AggregateFunction.Sum;
			grdShops.RootTable.Columns["CCSale"].AggregateFunction = AggregateFunction.Sum;
			grdShops.RootTable.Columns["EstTransferAmount"].AggregateFunction = AggregateFunction.Sum;
			grdShops.AutoSizeColumns();
			foreach (GridEXColumn column in grdShops.RootTable.Columns)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "Transfer", TextCompare: false) != 0)
				{
					column.EditType = EditType.NoEdit;
				}
			}
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdShops.Name, grdShops);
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
			if (mobjControlList["btnCalculate"] == null)
			{
				btnCalculate.Enabled = false;
			}
			if (mobjControlList["btnTransferSales"] == null)
			{
				btnTransferSales.Enabled = false;
			}
			if (mobjControlList["btnTransferConfig"] == null)
			{
				btnTransferConfig.Enabled = false;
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
			DataRow dataRow = new DALReports().ReturnDataRow("select isnull(max(ToDate), '31-Dec-2013')LastDate from tblSaleTransferedToServer");
			dtpToDate.Value = Conversions.ToDate(dataRow[0]).AddDays(1.0);
			dataRow = new DALReports().ReturnDataRow("select top(1) isnull(Percentage,15) Percentage from tblSaleTransferedToServer order by TransferId desc");
			if (dataRow != null)
			{
				TextBox1.Text = Conversions.ToString(Conversion.Val(dataRow[0].ToString()));
			}
			else
			{
				TextBox1.Text = Conversions.ToString(15);
			}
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
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			dataTable.Rows.RemoveAt(0);
			int count = dataTable.Columns.Count;
			int num = 5;
			while (true)
			{
				int num2 = num;
				int num3 = count;
				if (num2 > num3)
				{
					break;
				}
				if (dataTable.Columns.Count > 4)
				{
					dataTable.Columns.RemoveAt(4);
				}
				num = checked(num + 1);
			}
			dataTable.Columns.Add("LastSyncDate", typeof(string));
			dataTable.Columns.Add("StartDate", typeof(DateTime));
			dataTable.Columns.Add("ToDate", typeof(DateTime));
			dataTable.Columns.Add("NonCCSale", typeof(double));
			dataTable.Columns.Add("CCSale", typeof(double));
			dataTable.Columns.Add("NonCCPercentage", typeof(double));
			dataTable.Columns.Add("CCPercentage", typeof(double));
			dataTable.Columns.Add("EstTransferAmount", typeof(double));
			dataTable.Columns.Add("Transfer", typeof(bool));
			DataTable dataTable2 = new DALReports().GetDataTable("SELECT     tblSales.shop_id, DATEADD(day, -1, MAX(tblSales.sale_date)) AS ToDate FROM         tblSales GROUP BY tblSales.shop_id");
			DataTable objDataTable = new DALReports().ReturnDataTableFromServer("SELECT     tblSales.shop_id, DATEADD(day, 1, MAX(tblSales.sale_date)) AS FromDate FROM         tblSales GROUP BY tblSales.shop_id", ConfigurationManager.ConnectionStrings["CON_BACKUP_SERVER"].ConnectionString);
			DataTable dataTable3 = new DALReports().GetDataTable("SELECT    shop_id, config_value FROM tblShopConfiguration  WHERE      (config_name = 'LastSyncDateTime') order by shop_id");
			foreach (DataRow row in dataTable.Rows)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[shop_id]=" + row["Shop Id"].ToString());
				if (filterDataFromDataTable.Count > 0)
				{
					row["ToDate"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0][1]);
					if (DateTime.Compare(Conversions.ToDate(row["ToDate"]), dtpToDate.Value.Date) > 0)
					{
						row["ToDate"] = dtpToDate.Value;
					}
				}
				else
				{
					row["ToDate"] = dtpToDate.Value;
				}
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[shop_id]=" + row["Shop Id"].ToString());
				if (filterDataFromDataTable.Count > 0)
				{
					row["StartDate"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0][1]);
				}
				else
				{
					row["StartDate"] = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("SaleTransferStartDate").ToString());
				}
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable3, "[shop_id]=" + row["Shop Id"].ToString());
				if (filterDataFromDataTable.Count > 0)
				{
					row["LastSyncDate"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0][1]);
				}
				else
				{
					row["LastSyncDate"] = string.Empty;
				}
				row["Transfer"] = "True";
			}
			grdShops.DataSource = dataTable;
			grdShops.RetrieveStructure();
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void btnCalculate_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			GetAllRecords();
			GridEXRow[] rows = grdShops.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				string right = Conversions.ToDate(gridEXRow.Cells["StartDate"].Value).ToString("dd-MMM-yyyy");
				string right2 = Conversions.ToDate(gridEXRow.Cells["ToDate"].Value).ToString("dd-MMM-yyyy");
				DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select sum(nt_amount) from tblSales where shop_id=", gridEXRow.Cells["Shop Id"].Value), " and sale_date >= '"), right), " 00:00:00' and sale_date <= '"), right2), " 23:59:59' ")));
				double num = Conversion.Val(dataRow[0].ToString());
				dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select sum(ISNULL(Card_amt, 0)) from tblSales where shop_id=", gridEXRow.Cells["Shop Id"].Value), " and sale_date >= '"), right), " 00:00:00' and sale_date <= '"), right2), " 23:59:59' ")));
				gridEXRow.BeginEdit();
				gridEXRow.Cells["CCSale"].Value = Conversion.Val(dataRow[0].ToString());
				gridEXRow.Cells["NonCCSale"].Value = Conversion.Val(num) - Conversion.Val(dataRow[0].ToString());
				if (cmbCalculationMethod.SelectedIndex == 0)
				{
					gridEXRow.Cells["NonCCPercentage"].Value = Math.Round(num / 100.0 * Conversion.Val(TextBox1.Text), 2);
					gridEXRow.Cells["EstTransferAmount"].Value = RuntimeHelpers.GetObjectValue(gridEXRow.Cells["NonCCPercentage"].Value);
				}
				else
				{
					gridEXRow.Cells["NonCCPercentage"].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells["NonCCSale"].Value)) / 100.0 * Conversion.Val(TextBox1.Text), 2);
					gridEXRow.Cells["EstTransferAmount"].Value = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells["NonCCPercentage"].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells["CCSale"].Value)), 2);
				}
				if (num != 0.0)
				{
					gridEXRow.Cells["CCPercentage"].Value = Math.Round(Conversion.Val(Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells["CCSale"].Value)) / num * 100.0), 2);
				}
				else
				{
					gridEXRow.Cells["CCPercentage"].Value = 0;
				}
				gridEXRow.EndEdit();
			}
			grdShops.Update();
			grdShops.AutoSizeColumns();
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
			Cursor = Cursors.Default;
		}
	}

	public void ShowDetails(int ShopId, DateTime FromDate, DateTime ToDate, double AmountToTransfer)
	{
		checked
		{
			try
			{
				pbSaleTransfer.Value = 0;
				if (DateAndTime.DateDiff(DateInterval.Day, FromDate, ToDate) > 0)
				{
					pbSaleTransfer.Style = ProgressBarStyle.Marquee;
					lblSaleTransfer.Text = "Preparing data please wait ...";
					Application.DoEvents();
				}
				List<SaleAndReturn> list = new List<SaleAndReturn>();
				int num = (int)DateAndTime.DateDiff(DateInterval.Day, FromDate, ToDate);
				int num2 = 0;
				SaleAndReturn saleAndReturn2 = default(SaleAndReturn);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = new DALReports().ReturnDataRow(" select sum(nt_amount - ISNULL(Card_amt, 0)) from tblSales where shop_id=" + Conversions.ToString(ShopId) + " and sale_date >= '" + FromDate.AddDays(num2).ToString("dd-MMM-yyyy") + " 00:00:00' and sale_date <= '" + FromDate.AddDays(num2).ToString("dd-MMM-yyyy") + " 23:59:59' ");
					double num5 = Conversion.Val(dataRow[0].ToString());
					SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
					sqlConnection.Open();
					SqlCommand sqlCommand = new SqlCommand(" select sale_id, shop_id, sale_date,nt_amount, ISNULL(Card_amt, 0) from tblSales where shop_id=" + Conversions.ToString(ShopId) + " and sale_date >= '" + FromDate.AddDays(num2).ToString("dd-MMM-yyyy") + " 00:00:00' and sale_date <= '" + FromDate.AddDays(num2).ToString("dd-MMM-yyyy") + " 23:59:59' order by NEWID() ", sqlConnection);
					sqlCommand.CommandTimeout = 6000;
					SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
					double num6 = 0.0;
					while (sqlDataReader.Read())
					{
						SaleAndReturn saleAndReturn = new SaleAndReturn();
						saleAndReturn.SaleID = Conversions.ToInteger(sqlDataReader["sale_id"]);
						Shop shop = new Shop();
						shop.ShopID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(sqlDataReader["shop_id"])));
						saleAndReturn.Shop = shop;
						saleAndReturn.SaleDateTime = Conversions.ToDate(sqlDataReader["sale_date"]);
						saleAndReturn.NetTotal = Conversions.ToDouble(sqlDataReader["nt_amount"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(sqlDataReader["Card_amt"], 0, TextCompare: false))
						{
							list.Add(saleAndReturn);
						}
						else if ((num5 != 0.0 && num6 < AmountToTransfer) ? true : false)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num6, sqlDataReader["nt_amount"]), AmountToTransfer, TextCompare: false))
							{
								if (saleAndReturn2 != null)
								{
									if (saleAndReturn2.NetTotal > saleAndReturn.NetTotal)
									{
										saleAndReturn2 = saleAndReturn;
									}
								}
								else
								{
									saleAndReturn2 = saleAndReturn;
								}
							}
							else
							{
								list.Add(saleAndReturn);
								num6 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num6, sqlDataReader["nt_amount"]));
							}
						}
						Application.DoEvents();
					}
					if (saleAndReturn2 != null)
					{
						list.Add(saleAndReturn2);
					}
					num2++;
				}
				grdResult.DataSource = list;
				grdResult.Visible = false;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				pbSaleTransfer.Style = ProgressBarStyle.Blocks;
			}
		}
	}

	private void btnShowDetail_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				List<SaleAndReturn> list = new List<SaleAndReturn>();
				int num = (int)DateAndTime.DateDiff(DateInterval.Day, dtpFromDate.Value.Date, dtpToDate.Value.Date);
				int num2 = 0;
				SaleAndReturn saleAndReturn2 = default(SaleAndReturn);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select sum(nt_amount - ISNULL(Card_amt, 0)) from tblSales where shop_id=", cmbShop.SelectedValue), " and sale_date >= '"), dtpFromDate.Value.AddDays(num2).ToString("dd-MMM-yyyy")), " 00:00:00' and sale_date <= '"), dtpFromDate.Value.AddDays(num2).ToString("dd-MMM-yyyy")), " 23:59:59' ")));
					double num5 = Conversion.Val(dataRow[0].ToString());
					SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select * from tblSales where shop_id=", cmbShop.SelectedValue), " and sale_date >= '"), dtpFromDate.Value.AddDays(num2).ToString("dd-MMM-yyyy")), " 00:00:00' and sale_date <= '"), dtpFromDate.Value.AddDays(num2).ToString("dd-MMM-yyyy")), " 23:59:59' order by NEWID() ")), null);
					double num6 = 0.0;
					while (sqlDataReader.Read())
					{
						SaleAndReturn saleAndReturn = new SaleAndReturn();
						saleAndReturn.SaleID = Conversions.ToInteger(sqlDataReader["sale_id"]);
						Shop shop = new Shop();
						shop.ShopID = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(sqlDataReader["shop_id"])));
						saleAndReturn.Shop = shop;
						saleAndReturn.SaleDateTime = Conversions.ToDate(sqlDataReader["sale_date"]);
						saleAndReturn.NetTotal = Conversions.ToDouble(sqlDataReader["nt_amount"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(sqlDataReader["Card_amt"], 0, TextCompare: false))
						{
							list.Add(saleAndReturn);
						}
						else
						{
							if (num5 == 0.0 || !(num6 < Conversion.Val(Math.Round(Conversion.Val(num5) / 100.0 * Conversion.Val(TextBox1.Text), 2))) || 1 == 0)
							{
								continue;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num6, sqlDataReader["nt_amount"]), Conversion.Val(Math.Round(Conversion.Val(num5) / 100.0 * Conversion.Val(TextBox1.Text), 2)), TextCompare: false))
							{
								if (saleAndReturn2 != null)
								{
									if (saleAndReturn2.NetTotal > saleAndReturn.NetTotal)
									{
										saleAndReturn2 = saleAndReturn;
									}
								}
								else
								{
									saleAndReturn2 = saleAndReturn;
								}
							}
							else
							{
								list.Add(saleAndReturn);
								num6 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num6, sqlDataReader["nt_amount"]));
							}
						}
					}
					if (saleAndReturn2 != null)
					{
						list.Add(saleAndReturn2);
					}
					num2++;
				}
				grdResult.DataSource = list;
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
				Cursor = Cursors.Default;
			}
		}
	}

	private void btnTransfer_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, "btnTransferConfig", TextCompare: false) == 0)
		{
			if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to Export configuration data to backup server?", MessageBoxDefaultButton.Button1) != DialogResult.Yes)
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			OfflinePOSConfigDAL offlinePOSConfigDAL = new OfflinePOSConfigDAL();
			try
			{
				frmProgressBar_Dynamic frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 2, "Creating link server");
				if (offlinePOSConfigDAL.importConfiguration(ConfigurationManager.ConnectionStrings["CON_BACKUP_SERVER"].ConnectionString, SQLHelper.CON_STR, ref frmPrgBar, Conversions.ToInteger(cmbShop.SelectedValue), global::Utility.Utility.GetSystemConfigurationValue("PushDiffPriceOfflineTill"), ModUtlVariables.gObjUserInfo.POSCode, "OfflineTill"))
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Configuration has been transferred successfully");
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Could not transfer configurations please try again.");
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
			finally
			{
				Cursor = Cursors.Default;
			}
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(((Button)sender).Name, "btnTransferSales", TextCompare: false) != 0)
		{
			return;
		}
		checked
		{
			try
			{
				if (ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to export sales?", MessageBoxDefaultButton.Button1) != DialogResult.Yes)
				{
					return;
				}
				Cursor = Cursors.WaitCursor;
				pbOverAll.Maximum = grdShops.RowCount;
				pbOverAll.Value = 0;
				GridEXRow[] rows = grdShops.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					Panel1.Visible = true;
					lblOverAllProgress.Text = "Processing " + gridEXRow.Cells[2].Value.ToString() + " [" + Conversions.ToString(gridEXRow.RowIndex + 1) + " / " + Conversions.ToString(grdShops.RowCount) + "]";
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(gridEXRow.Cells["Transfer"].Value, true, TextCompare: false))
					{
						pbSaleTransfer.Value = 0;
						Application.DoEvents();
						ShowDetails(Conversions.ToInteger(gridEXRow.Cells["Shop Id"].Value), Conversions.ToDate(gridEXRow.Cells["StartDate"].Value).Date, Conversions.ToDate(gridEXRow.Cells["ToDate"].Value).Date, Conversions.ToDouble(gridEXRow.Cells["EstTransferAmount"].Value));
						lblSaleTransfer.Text = "Transfering sales";
						pbSaleTransfer.Maximum = grdResult.RowCount;
						GridEXRow[] rows2 = grdResult.GetRows();
						foreach (GridEXRow gridEXRow2 in rows2)
						{
							lblSaleTransfer.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Transfering sales no: ", gridEXRow2.Cells["Sale_Id"].Value), " ["), gridEXRow2.RowIndex + 1), " / "), grdResult.RowCount), "]"));
							Application.DoEvents();
							OfflinePOSConfigDAL offlinePOSConfigDAL2 = new OfflinePOSConfigDAL();
							offlinePOSConfigDAL2.TransferSalesToDestination(ConfigurationManager.ConnectionStrings["CON_BACKUP_SERVER"].ConnectionString, Conversions.ToInteger(gridEXRow2.Cells["Sale_Id"].Value), Conversions.ToInteger(gridEXRow.Cells["Shop Id"].Value));
							if (pbSaleTransfer.Maximum > pbSaleTransfer.Value)
							{
								pbSaleTransfer.Value += 1;
							}
							Application.DoEvents();
						}
						string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblSaleTransferedToServer (TransferDateTime, ShopId, FromDate, ToDate, Percentage) VALUES     (getdate(),", gridEXRow.Cells["Shop Id"].Value), ",'"), Conversions.ToDate(gridEXRow.Cells["StartDate"].Value).Date), " 00:00:00','"), Conversions.ToDate(gridEXRow.Cells["ToDate"].Value).Date), " 23:59:59',"), Conversion.Val(TextBox1.Text)), ") "));
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
						gridEXRow.BeginEdit();
						gridEXRow.Cells["NonCCSale"].Value = 0;
						gridEXRow.Cells["NonCCPercentage"].Value = 0;
						gridEXRow.Cells["CCSale"].Value = 0;
						gridEXRow.Cells["EstTransferAmount"].Value = 0;
						gridEXRow.EndEdit();
					}
					Application.DoEvents();
					pbOverAll.Value++;
					Application.DoEvents();
				}
				ModUtlGlobalFunctions.ShowInformationMessage("Sales transfer process completed successfully");
				dtpToDate.Value = dtpToDate.Value.AddDays(1.0);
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
				Panel1.Visible = false;
				Cursor = Cursors.Default;
			}
		}
	}

	private void frmSalesTransfer_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			FillCombos();
			cmbCalculationMethod.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(cmbShop.SelectedValue, 1, TextCompare: false))
			{
				dtpFromDate.Enabled = true;
				return;
			}
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select max(ToDate) from tblSaleTransferedToServer where shopid=", cmbShop.SelectedValue)));
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				dtpFromDate.Value = Conversions.ToDate(dataRow[0]).AddDays(1.0);
				dtpFromDate.Enabled = false;
				dtpToDate.Value = dtpFromDate.Value;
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

	private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GridEXRow[] rows = grdShops.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				gridEXRow.BeginEdit();
				gridEXRow.Cells["Transfer"].Value = chkSelectAll.Checked.ToString();
				gridEXRow.EndEdit();
			}
			grdShops.Update();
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
