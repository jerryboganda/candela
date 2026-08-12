using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerEmployee : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("txtCurstomerCode")]
	private TextBox _txtCurstomerCode;

	[AccessedThroughProperty("cmbDepartment")]
	private ComboBox _cmbDepartment;

	[AccessedThroughProperty("cmbCustomer")]
	private ComboBox _cmbCustomer;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtDMNO")]
	private TextBox _txtDMNO;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtDNO")]
	private TextBox _txtDNO;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("ChkIsScand")]
	private CheckBox _ChkIsScand;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("BtnOSK")]
	private Button _BtnOSK;

	[AccessedThroughProperty("BtnExitHelp")]
	private Button _BtnExitHelp;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	private Process OSK;

	private string strNoWithPrefix;

	private CustomerEmployees _CustomerEmployeeInfo;

	private bool _ChkEnblIntg;

	private string _Customer;

	private int EmployeeId;

	private bool AllowClose;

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

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
		}
	}

	internal virtual TextBox txtCurstomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCurstomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCurstomerCode_KeyDown;
			EventHandler value3 = txtCurstomerCode_Validated;
			EventHandler value4 = txtCurstomerCode_Leave;
			if (_txtCurstomerCode != null)
			{
				_txtCurstomerCode.KeyDown -= value2;
				_txtCurstomerCode.Validated -= value3;
				_txtCurstomerCode.Leave -= value4;
			}
			_txtCurstomerCode = value;
			if (_txtCurstomerCode != null)
			{
				_txtCurstomerCode.KeyDown += value2;
				_txtCurstomerCode.Validated += value3;
				_txtCurstomerCode.Leave += value4;
			}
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
			_cmbDepartment = value;
		}
	}

	internal virtual ComboBox cmbCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCustomer = value;
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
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

	internal virtual TextBox txtDMNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDMNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDMNO = value;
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

	internal virtual TextBox txtDNO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDNO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDNO = value;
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

	internal virtual CheckBox ChkIsScand
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkIsScand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkIsScand = value;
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

	internal virtual Button BtnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnOSK_Click;
			if (_BtnOSK != null)
			{
				_BtnOSK.Click -= value2;
			}
			_BtnOSK = value;
			if (_BtnOSK != null)
			{
				_BtnOSK.Click += value2;
			}
		}
	}

	internal virtual Button BtnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnExitHelp_Click;
			if (_BtnExitHelp != null)
			{
				_BtnExitHelp.Click -= value2;
			}
			_BtnExitHelp = value;
			if (_BtnExitHelp != null)
			{
				_BtnExitHelp.Click += value2;
			}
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

	public CustomerEmployees CustomerEmployeeInfo
	{
		get
		{
			return _CustomerEmployeeInfo;
		}
		set
		{
			_CustomerEmployeeInfo = value;
		}
	}

	public bool ChkEnblIntg
	{
		get
		{
			return _ChkEnblIntg;
		}
		set
		{
			_ChkEnblIntg = value;
		}
	}

	public string Customer
	{
		get
		{
			return _Customer;
		}
		set
		{
			_Customer = value;
		}
	}

	public frmCustomerEmployee()
	{
		base.FormClosing += frmCustomerEmployee_FormClosing;
		base.KeyDown += frmCustomerEmployee_KeyDown;
		base.Load += frmCustomerEmployee_Load;
		__ENCAddToList(this);
		strNoWithPrefix = string.Empty;
		_ChkEnblIntg = false;
		_Customer = "";
		EmployeeId = 0;
		AllowClose = true;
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
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtCurstomerCode = new System.Windows.Forms.TextBox();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.cmbDepartment = new System.Windows.Forms.ComboBox();
		this.cmbCustomer = new System.Windows.Forms.ComboBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.ChkIsScand = new System.Windows.Forms.CheckBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtDNO = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtDMNO = new System.Windows.Forms.TextBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.BtnOSK = new System.Windows.Forms.Button();
		this.BtnExitHelp = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.FlowLayoutPanel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.FlowLayoutPanel1.Controls.Add(this.Label1);
		this.FlowLayoutPanel1.Controls.Add(this.txtCurstomerCode);
		this.FlowLayoutPanel1.Controls.Add(this.Label2);
		this.FlowLayoutPanel1.Controls.Add(this.txtCustomerName);
		this.FlowLayoutPanel1.Controls.Add(this.Label3);
		this.FlowLayoutPanel1.Controls.Add(this.cmbDepartment);
		this.FlowLayoutPanel1.Controls.Add(this.Label4);
		this.FlowLayoutPanel1.Controls.Add(this.cmbCustomer);
		this.FlowLayoutPanel1.Controls.Add(this.Panel2);
		this.FlowLayoutPanel1.Controls.Add(this.Panel1);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		System.Drawing.Point location = new System.Drawing.Point(3, 67);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		System.Drawing.Size size = new System.Drawing.Size(352, 332);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 10;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(3, 0);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(77, 37);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Reg No: ";
		this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtCurstomerCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 17.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtCurstomerCode;
		location = new System.Drawing.Point(86, 3);
		textBox.Location = location;
		this.txtCurstomerCode.MaxLength = 20;
		this.txtCurstomerCode.Name = "txtCurstomerCode";
		System.Windows.Forms.TextBox textBox2 = this.txtCurstomerCode;
		size = new System.Drawing.Size(253, 34);
		textBox2.Size = size;
		this.txtCurstomerCode.TabIndex = 2;
		this.txtCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 17.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtCustomerName;
		location = new System.Drawing.Point(86, 43);
		textBox3.Location = location;
		this.txtCustomerName.MaxLength = 50;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox4 = this.txtCustomerName;
		size = new System.Drawing.Size(253, 34);
		textBox4.Size = size;
		this.txtCustomerName.TabIndex = 4;
		this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 17.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDepartment.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDepartment;
		location = new System.Drawing.Point(86, 83);
		comboBox.Location = location;
		this.cmbDepartment.Name = "cmbDepartment";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDepartment;
		size = new System.Drawing.Size(253, 37);
		comboBox2.Size = size;
		this.cmbDepartment.TabIndex = 6;
		this.cmbCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this.cmbCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cmbCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 17.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCustomer.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbCustomer;
		location = new System.Drawing.Point(86, 126);
		comboBox3.Location = location;
		this.cmbCustomer.Name = "cmbCustomer";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbCustomer;
		size = new System.Drawing.Size(252, 37);
		comboBox4.Size = size;
		this.cmbCustomer.TabIndex = 8;
		this.Panel2.Controls.Add(this.ChkIsScand);
		this.Panel2.Controls.Add(this.Label5);
		this.Panel2.Controls.Add(this.txtDNO);
		this.Panel2.Controls.Add(this.Label6);
		this.Panel2.Controls.Add(this.txtDMNO);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(3, 169);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(346, 79);
		panel2.Size = size;
		this.Panel2.TabIndex = 9;
		this.Panel2.Visible = false;
		this.ChkIsScand.AutoSize = true;
		this.ChkIsScand.Enabled = false;
		System.Windows.Forms.CheckBox chkIsScand = this.ChkIsScand;
		location = new System.Drawing.Point(3, 60);
		chkIsScand.Location = location;
		this.ChkIsScand.Name = "ChkIsScand";
		this.ChkIsScand.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox chkIsScand2 = this.ChkIsScand;
		size = new System.Drawing.Size(97, 17);
		chkIsScand2.Size = size;
		this.ChkIsScand.TabIndex = 4;
		this.ChkIsScand.Text = " Card Scanned";
		this.ChkIsScand.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(1, 10);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(76, 13);
		label4.Size = size;
		this.Label5.TabIndex = 0;
		this.Label5.Text = "DMNO:           ";
		System.Windows.Forms.TextBox textBox5 = this.txtDNO;
		location = new System.Drawing.Point(83, 31);
		textBox5.Location = location;
		this.txtDNO.MaxLength = 40;
		this.txtDNO.Name = "txtDNO";
		this.txtDNO.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtDNO;
		size = new System.Drawing.Size(253, 20);
		textBox6.Size = size;
		this.txtDNO.TabIndex = 3;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label6;
		location = new System.Drawing.Point(1, 35);
		label5.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label6 = this.Label6;
		size = new System.Drawing.Size(76, 13);
		label6.Size = size;
		this.Label6.TabIndex = 2;
		this.Label6.Text = "DNO:              ";
		System.Windows.Forms.TextBox textBox7 = this.txtDMNO;
		location = new System.Drawing.Point(83, 7);
		textBox7.Location = location;
		this.txtDMNO.MaxLength = 40;
		this.txtDMNO.Name = "txtDMNO";
		this.txtDMNO.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtDMNO;
		size = new System.Drawing.Size(253, 20);
		textBox8.Size = size;
		this.txtDMNO.TabIndex = 1;
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnExit);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(3, 254);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(346, 57);
		panel4.Size = size;
		this.Panel1.TabIndex = 11;
		this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
		System.Windows.Forms.Button button = this.btnSave;
		location = new System.Drawing.Point(239, 4);
		button.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button2 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "Hide Text";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(291, 4);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 1;
		this.btnExit.Tag = "Hide Text";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Panel3.Controls.Add(this.BtnOSK);
		this.Panel3.Controls.Add(this.BtnExitHelp);
		this.Panel3.Controls.Add(this.FlowLayoutPanel1);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(0, 1);
		panel5.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel6 = this.Panel3;
		size = new System.Drawing.Size(357, 409);
		panel6.Size = size;
		this.Panel3.TabIndex = 11;
		System.Windows.Forms.Button btnOSK = this.BtnOSK;
		location = new System.Drawing.Point(89, 10);
		btnOSK.Location = location;
		this.BtnOSK.Name = "BtnOSK";
		System.Windows.Forms.Button btnOSK2 = this.BtnOSK;
		size = new System.Drawing.Size(178, 49);
		btnOSK2.Size = size;
		this.BtnOSK.TabIndex = 13;
		this.BtnOSK.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button btnExitHelp = this.BtnExitHelp;
		location = new System.Drawing.Point(276, 9);
		btnExitHelp.Location = location;
		this.BtnExitHelp.Name = "BtnExitHelp";
		System.Windows.Forms.Button btnExitHelp2 = this.BtnExitHelp;
		size = new System.Drawing.Size(66, 50);
		btnExitHelp2.Size = size;
		this.BtnExitHelp.TabIndex = 12;
		this.BtnExitHelp.UseVisualStyleBackColor = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(3, 40);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(77, 37);
		label8.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "Name:          ";
		this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(3, 80);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(77, 37);
		label10.Size = size;
		this.Label3.TabIndex = 13;
		this.Label3.Text = "Department: ";
		this.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(3, 123);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(77, 37);
		label12.Size = size;
		this.Label4.TabIndex = 14;
		this.Label4.Text = "Customer:";
		this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(357, 298);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel3);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCustomerEmployee";
		this.ShowIcon = false;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Employee Information";
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (txtCurstomerCode.Text.Trim().Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter registeration no");
					txtCurstomerCode.Focus();
					AllowClose = false;
					return;
				}
				if (txtCustomerName.Text.Trim().Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter name");
					txtCustomerName.Focus();
					AllowClose = false;
					return;
				}
				if (cmbDepartment.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select department");
					cmbDepartment.Focus();
					AllowClose = false;
					return;
				}
				if (cmbCustomer.SelectedIndex <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select customer");
					cmbCustomer.Focus();
					AllowClose = false;
					return;
				}
				CustomerEmployees customerEmployees = new CustomerEmployees();
				Customer customer = new Customer();
				DefShopDepartments defShopDepartments = new DefShopDepartments();
				defShopDepartments.ShopDepartmentName = cmbDepartment.Text;
				defShopDepartments.ShopDepartmentID = Conversions.ToInteger(cmbDepartment.SelectedValue);
				customer.MemberName = cmbCustomer.Text;
				customer.MemberID = (int)Math.Round(Conversion.Val(((DataRowView)cmbCustomer.SelectedItem)["Customer Id"].ToString()));
				DataRowView dataRowView = (DataRowView)cmbCustomer.SelectedItem;
				customer.Shop.ShopID = (int)Math.Round(Conversion.Val(dataRowView["Shop Id"].ToString()));
				customer.CustomerRefName = dataRowView["Customer No"].ToString();
				customerEmployees.Department = defShopDepartments;
				if (_ChkEnblIntg)
				{
					customerEmployees.RegisterationNo = strNoWithPrefix;
				}
				else
				{
					customerEmployees.RegisterationNo = txtCurstomerCode.Text;
				}
				customerEmployees.EmployeeName = txtCustomerName.Text;
				customerEmployees.CustomerInfo = customer;
				customerEmployees.DMNO = txtDMNO.Text;
				customerEmployees.DNO = txtDNO.Text;
				customerEmployees.IsScanned = ChkIsScand.Checked;
				_CustomerEmployeeInfo = customerEmployees;
				AllowClose = true;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			_CustomerEmployeeInfo = null;
			AllowClose = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCurstomerCode_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			string empty = string.Empty;
			if ((_ChkEnblIntg && e.KeyCode == Keys.Return) ? true : false)
			{
				if ((txtCurstomerCode.Text.Contains("%") && txtCurstomerCode.Text.Contains("?")) ? true : false)
				{
					ChkIsScand.Checked = true;
					empty = txtCurstomerCode.Text;
					string text = "~`!@#$%^&*()_;:?";
					string text2 = text;
					int i = 0;
					for (int length = text2.Length; i < length; i = checked(i + 1))
					{
						char c = text2[i];
						empty = empty.Replace(Conversions.ToString(c), "");
					}
					txtCurstomerCode.Text = empty;
				}
			}
			else
			{
				ChkIsScand.Checked = false;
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

	private void txtCurstomerCode_Leave(object sender, EventArgs e)
	{
		try
		{
			txtDMNO.Text = string.Empty;
			txtDNO.Text = string.Empty;
			if (_ChkEnblIntg)
			{
				return;
			}
			CustomerEmployeesDAL customerEmployeesDAL = new CustomerEmployeesDAL();
			if (txtCurstomerCode.Text.Length <= 0)
			{
				return;
			}
			CustomerEmployees customerEmployees;
			if ((CustomerEmployeeInfo != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CustomerEmployeeInfo.RegisterationNo.ToString().ToUpper(), txtCurstomerCode.Text.ToString().ToUpper(), TextCompare: false) == 0) ? true : false)
			{
				customerEmployees = CustomerEmployeeInfo;
			}
			else
			{
				customerEmployees = customerEmployeesDAL.GetByRegNo(txtCurstomerCode.Text.Replace("'", "''").ToString().Trim());
				customerEmployees.IsScanned = ChkIsScand.Checked;
			}
			if (customerEmployees != null)
			{
				EmployeeId = checked((int)Math.Round(Conversion.Val(customerEmployees.EmployeeId)));
				txtCustomerName.Text = customerEmployees.EmployeeName;
				if (txtCustomerName.Text.Trim().Length > 0)
				{
					txtCustomerName.ReadOnly = true;
					txtCustomerName.TabStop = false;
				}
				else
				{
					txtCustomerName.ReadOnly = false;
					txtCustomerName.TabStop = true;
					txtCustomerName.Focus();
				}
				if (customerEmployees.Department != null)
				{
					cmbDepartment.SelectedValue = Conversion.Val(customerEmployees.Department.ShopDepartmentID.ToString());
				}
				else
				{
					cmbDepartment.SelectedIndex = 0;
				}
				if ((customerEmployees.CustomerInfo != null && Conversion.Val(customerEmployees.CustomerInfo.MemberID.ToString()) > 0.0) ? true : false)
				{
					cmbCustomer.SelectedValue = Conversions.ToString(Conversion.Val(customerEmployees.CustomerInfo.MemberID.ToString())) + "-" + Conversions.ToString(Conversion.Val(customerEmployees.CustomerInfo.Shop.ShopID.ToString()));
					cmbCustomer.Enabled = false;
				}
				else
				{
					cmbCustomer.Enabled = true;
				}
				if (customerEmployees.DMNO != null)
				{
					txtDMNO.Text = customerEmployees.DMNO;
				}
				if (customerEmployees.DNO != null)
				{
					txtDNO.Text = customerEmployees.DNO;
				}
				if (CustomerEmployeeInfo != null)
				{
					ChkIsScand.Checked = customerEmployees.IsScanned;
				}
			}
			else
			{
				txtCustomerName.Text = string.Empty;
				cmbDepartment.SelectedIndex = 0;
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

	private void frmCustomerEmployee_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (!AllowClose)
			{
				e.Cancel = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerEmployee_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (OSK != null)
			{
				if ((!OSK.HasExited && e.KeyCode == Keys.Escape) ? true : false)
				{
					try
					{
						OSK.Kill();
						OSK.Close();
						OSK = null;
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
						return;
					}
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				btnExit_Click(this, null);
				Close();
			}
			else if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("\t");
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerEmployee_Load(object sender, EventArgs e)
	{
		try
		{
			DataTable all = new DefShopDepartmentsDAL().GetAll(Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			cmbCustomer.ValueMember = "MemberIdShopId";
			cmbCustomer.DisplayMember = "Customer Name";
			DataTable objDataTable = new CustomerDAL().PopulateCustomerList(ModUtlVariables.gObjUserInfo);
			objDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[End Date] is null").ToTable();
			objDataTable.Columns.Add("MemberIdShopId", typeof(string), "[Customer Id]+'-'+[Shop Id]");
			DataRow dataRow = all.NewRow();
			dataRow["Dept Id"] = 0;
			dataRow["Dept Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			DataRow dataRow2 = objDataTable.NewRow();
			dataRow2["Customer ID"] = 0;
			dataRow2["Customer Name"] = ModUtlVariables.gstrComboZeroIndexString;
			objDataTable.Rows.InsertAt(dataRow2, 0);
			cmbDepartment.DataSource = all;
			cmbCustomer.DataSource = objDataTable;
			cmbDepartment.ValueMember = "Dept Id";
			cmbDepartment.DisplayMember = "Dept Name";
			if (_ChkEnblIntg)
			{
				Panel2.Visible = true;
				txtCustomerName.Enabled = false;
			}
			else
			{
				txtCustomerName.Enabled = true;
			}
			if (CustomerEmployeeInfo != null)
			{
				txtCurstomerCode.Text = CustomerEmployeeInfo.RegisterationNo;
				txtCurstomerCode_Leave(this, null);
			}
			BtnExitHelp.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\exit.jpg");
			BtnExitHelp.BackgroundImageLayout = ImageLayout.Stretch;
			BtnOSK.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			BtnOSK.BackgroundImageLayout = ImageLayout.Stretch;
			txtCurstomerCode.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCustomerName.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbDepartment.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCustomer.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtDMNO.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtDNO.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			try
			{
				if (_ChkEnblIntg)
				{
					cmbDepartment.SelectedIndex = 1;
					cmbCustomer.SelectedIndex = cmbCustomer.FindStringExact("GymKhana");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Customer, "", TextCompare: false) != 0)
				{
					cmbCustomer.SelectedValue = Customer;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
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

	public DataRow GetCustInfo(string CardNo)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		try
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			strNoWithPrefix = string.Empty;
			txtCustomerName.Text = string.Empty;
			DataTable deviceInfo = new ShopDeviceConfigDAL().GetDeviceInfo(ModUtlVariables.gObjUserInfo.POSCode);
			if (deviceInfo.Rows.Count > 0)
			{
				foreach (DataRow row in deviceInfo.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "ServerName", TextCompare: false))
					{
						text = Conversions.ToString(row["PortNo"]);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "ServerPass", TextCompare: false))
					{
						text2 = Conversions.ToString(row["PortNo"]);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "DBName", TextCompare: false))
					{
						text3 = Conversions.ToString(row["PortNo"]);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "ServerDbUserName", TextCompare: false))
					{
						text4 = Conversions.ToString(row["PortNo"]);
					}
				}
			}
			string connectionString = "Password=" + text2 + ";Persist Security Info=True;User ID=" + text4 + ";Initial Catalog=" + text3 + ";Data Source=" + text + "";
			sqlConnection = new SqlConnection(connectionString);
			sqlConnection.Open();
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select NoWithPrefix from dbo.view_sh_members where CNo='" + CardNo + "'", sqlConnection);
			sqlDataAdapter.Fill(dataTable3);
			if (dataTable3.Rows.Count == 0)
			{
				sqlDataAdapter = new SqlDataAdapter("select NoWithPrefix from dbo.view_sh_members where NoWithPrefix='" + CardNo + "'", sqlConnection);
				sqlDataAdapter.Fill(dataTable3);
			}
			if (dataTable3.Rows.Count > 0)
			{
				strNoWithPrefix = dataTable3.Rows[0]["NoWithPrefix"].ToString();
				string[] array = dataTable3.Rows[0]["NoWithPrefix"].ToString().Split('-');
				if (array.Length == 2)
				{
					sqlDataAdapter = new SqlDataAdapter(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select M_Name,M_Title,M_No from dbo.member_id_master where M_NoID='", dataTable3.Rows[0]["NoWithPrefix"]), "'")), sqlConnection);
					sqlDataAdapter.Fill(dataTable);
					if (dataTable.Rows.Count > 0)
					{
						txtCustomerName.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataTable.Rows[0]["M_Title"].ToString() + " ", dataTable.Rows[0]["M_Name"]));
						txtDNO.Text = Conversions.ToString(dataTable.Rows[0]["M_No"]);
					}
				}
				else if (array.Length == 3)
				{
					sqlDataAdapter = new SqlDataAdapter(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select MS_Name,M_No,Ms_No from dbo.member_id_detail where MS_NoID='", dataTable3.Rows[0]["NoWithPrefix"]), "'")), sqlConnection);
					sqlDataAdapter.Fill(dataTable2);
					if (dataTable2.Rows.Count > 0)
					{
						txtCustomerName.Text = dataTable2.Rows[0]["Ms_Name"].ToString();
						txtDNO.Text = Conversions.ToString(dataTable2.Rows[0]["M_No"]);
						txtDMNO.Text = Conversions.ToString(dataTable2.Rows[0]["Ms_No"]);
					}
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidCard"));
				txtDMNO.Text = string.Empty;
				txtDNO.Text = string.Empty;
				ChkIsScand.Checked = false;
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
			sqlConnection.Close();
		}
		DataRow result = default(DataRow);
		return result;
	}

	private void txtCurstomerCode_Validated(object sender, EventArgs e)
	{
		try
		{
			if (txtCurstomerCode.Text.Length > 0 && _ChkEnblIntg)
			{
				DataRow custInfo = GetCustInfo(txtCurstomerCode.Text);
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

	private void BtnExitHelp_Click(object sender, EventArgs e)
	{
		try
		{
			btnExit.PerformClick();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BtnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			txtCurstomerCode.Focus();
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
