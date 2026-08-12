using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Newtonsoft.Json;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmContactInfoWalkInCustomer : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtMobileNo1")]
	private MaskedTextBox _txtMobileNo1;

	[AccessedThroughProperty("txtEmailAddress")]
	private TextBox _txtEmailAddress;

	[AccessedThroughProperty("txtmasking")]
	private MaskedTextBox _txtmasking;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtMobileNo")]
	private TextBox _txtMobileNo;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("cmbNationality")]
	private ComboBox _cmbNationality;

	[AccessedThroughProperty("lblNationality")]
	private Label _lblNationality;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtCity")]
	private TextBox _txtCity;

	[AccessedThroughProperty("lblCity")]
	private Label _lblCity;

	[AccessedThroughProperty("lblBuyingPurpose")]
	private Label _lblBuyingPurpose;

	[AccessedThroughProperty("cmbBuyingPurpose")]
	private ComboBox _cmbBuyingPurpose;

	[AccessedThroughProperty("lblOrdertype")]
	private Label _lblOrdertype;

	[AccessedThroughProperty("cmbOrderType")]
	private ComboBox _cmbOrderType;

	private Process OSK;

	private string currentfocusMainScreen;

	public bool isSaleScreen;

	public bool isVerifiedNumber;

	public string couponNo;

	public bool IsEnabledHankerIntegration;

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

	internal virtual MaskedTextBox txtMobileNo1
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobileNo1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMobileNo1 = value;
		}
	}

	internal virtual TextBox txtEmailAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEmailAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtEmailAddress_Enter;
			if (_txtEmailAddress != null)
			{
				_txtEmailAddress.Enter -= value2;
			}
			_txtEmailAddress = value;
			if (_txtEmailAddress != null)
			{
				_txtEmailAddress.Enter += value2;
			}
		}
	}

	internal virtual MaskedTextBox txtmasking
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtmasking;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtmasking_Enter;
			if (_txtmasking != null)
			{
				_txtmasking.Enter -= value2;
			}
			_txtmasking = value;
			if (_txtmasking != null)
			{
				_txtmasking.Enter += value2;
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

	internal virtual Button btnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click -= value2;
			}
			_btnExitHelp = value;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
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

	internal virtual TextBox txtAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAddress = value;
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

	internal virtual TextBox txtMobileNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobileNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtMobileNo_Leave;
			KeyPressEventHandler value3 = txtMobileNo_KeyPress;
			EventHandler value4 = txtMobileNo_Enter;
			if (_txtMobileNo != null)
			{
				_txtMobileNo.Leave -= value2;
				_txtMobileNo.KeyPress -= value3;
				_txtMobileNo.Enter -= value4;
			}
			_txtMobileNo = value;
			if (_txtMobileNo != null)
			{
				_txtMobileNo.Leave += value2;
				_txtMobileNo.KeyPress += value3;
				_txtMobileNo.Enter += value4;
			}
		}
	}

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

	internal virtual ComboBox cmbNationality
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbNationality;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbNationality = value;
		}
	}

	internal virtual Label lblNationality
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNationality;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNationality = value;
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

	internal virtual TextBox txtCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCity = value;
		}
	}

	internal virtual Label lblCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCity = value;
		}
	}

	internal virtual Label lblBuyingPurpose
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBuyingPurpose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBuyingPurpose = value;
		}
	}

	internal virtual ComboBox cmbBuyingPurpose
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBuyingPurpose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBuyingPurpose = value;
		}
	}

	internal virtual Label lblOrdertype
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOrdertype;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOrdertype = value;
		}
	}

	internal virtual ComboBox cmbOrderType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbOrderType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbOrderType = value;
		}
	}

	public frmContactInfoWalkInCustomer()
	{
		base.Load += frmContactInfoWalkInCustomer_Load;
		base.FormClosing += frmContactInfoWalkInCustomer_FormClosing;
		base.KeyDown += frmContactInfoWalkInCustomer_KeyDown;
		__ENCAddToList(this);
		currentfocusMainScreen = string.Empty;
		isSaleScreen = false;
		isVerifiedNumber = false;
		couponNo = "";
		IsEnabledHankerIntegration = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmContactInfoWalkInCustomer));
		this.Label2 = new System.Windows.Forms.Label();
		this.txtMobileNo1 = new System.Windows.Forms.MaskedTextBox();
		this.txtEmailAddress = new System.Windows.Forms.TextBox();
		this.txtmasking = new System.Windows.Forms.MaskedTextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.txtName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtMobileNo = new System.Windows.Forms.TextBox();
		this.btnOK = new System.Windows.Forms.Button();
		this.cmbNationality = new System.Windows.Forms.ComboBox();
		this.lblNationality = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtCity = new System.Windows.Forms.TextBox();
		this.lblCity = new System.Windows.Forms.Label();
		this.lblBuyingPurpose = new System.Windows.Forms.Label();
		this.cmbBuyingPurpose = new System.Windows.Forms.ComboBox();
		this.lblOrdertype = new System.Windows.Forms.Label();
		this.cmbOrderType = new System.Windows.Forms.ComboBox();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(7, 112);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(32, 13);
		label2.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Email";
		this.txtMobileNo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtMobileNo1;
		location = new System.Drawing.Point(57, 12);
		maskedTextBox.Location = location;
		this.txtMobileNo1.Mask = "000000000000000";
		this.txtMobileNo1.Name = "txtMobileNo1";
		this.txtMobileNo1.PromptChar = ' ';
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtMobileNo1;
		size = new System.Drawing.Size(221, 33);
		maskedTextBox2.Size = size;
		this.txtMobileNo1.TabIndex = 100;
		this.txtMobileNo1.Tag = "MobileNoMaskingWalkInCustomer";
		this.txtMobileNo1.Visible = false;
		this.txtEmailAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtEmailAddress;
		location = new System.Drawing.Point(94, 104);
		textBox.Location = location;
		this.txtEmailAddress.MaxLength = 200;
		this.txtEmailAddress.Name = "txtEmailAddress";
		System.Windows.Forms.TextBox textBox2 = this.txtEmailAddress;
		size = new System.Drawing.Size(275, 33);
		textBox2.Size = size;
		this.txtEmailAddress.TabIndex = 1;
		this.txtEmailAddress.Text = " ";
		this.txtmasking.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.txtmasking;
		location = new System.Drawing.Point(94, 59);
		maskedTextBox3.Location = location;
		this.txtmasking.Mask = "000000000000000";
		this.txtmasking.Name = "txtmasking";
		this.txtmasking.PromptChar = ' ';
		this.txtmasking.ReadOnly = true;
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.txtmasking;
		size = new System.Drawing.Size(67, 33);
		maskedTextBox4.Size = size;
		this.txtmasking.TabIndex = 274;
		this.txtmasking.Tag = "MobileNoMaskingWalkInCustomer";
		this.txtmasking.Text = "0923";
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(7, 70);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(48, 13);
		label4.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Mobile #";
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExitHelp;
		location = new System.Drawing.Point(328, 12);
		button.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button2 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button2.Size = size;
		this.btnExitHelp.TabIndex = 11;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnOSK;
		location = new System.Drawing.Point(212, 12);
		button3.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button4 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button4.Size = size;
		this.btnOSK.TabIndex = 10;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtName;
		location = new System.Drawing.Point(94, 143);
		textBox3.Location = location;
		this.txtName.MaxLength = 49;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox4 = this.txtName;
		size = new System.Drawing.Size(275, 33);
		textBox4.Size = size;
		this.txtName.TabIndex = 2;
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(7, 151);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(35, 13);
		label6.Size = size;
		this.Label3.TabIndex = 277;
		this.Label3.Text = "Name";
		this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtAddress;
		location = new System.Drawing.Point(94, 182);
		textBox5.Location = location;
		this.txtAddress.MaxLength = 200;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox6 = this.txtAddress;
		size = new System.Drawing.Size(275, 33);
		textBox6.Size = size;
		this.txtAddress.TabIndex = 3;
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(7, 190);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(45, 13);
		label8.Size = size;
		this.Label4.TabIndex = 279;
		this.Label4.Text = "Address";
		this.txtMobileNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtMobileNo;
		location = new System.Drawing.Point(169, 59);
		textBox7.Location = location;
		this.txtMobileNo.MaxLength = 12;
		this.txtMobileNo.Name = "txtMobileNo";
		System.Windows.Forms.TextBox textBox8 = this.txtMobileNo;
		size = new System.Drawing.Size(200, 33);
		textBox8.Size = size;
		this.txtMobileNo.TabIndex = 0;
		this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnOK.BackColor = System.Drawing.SystemColors.ActiveCaption;
		this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnOK;
		location = new System.Drawing.Point(297, 423);
		button5.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button6 = this.btnOK;
		size = new System.Drawing.Size(70, 42);
		button6.Size = size;
		this.btnOK.TabIndex = 9;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = false;
		this.cmbNationality.DropDownHeight = 230;
		this.cmbNationality.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f);
		this.cmbNationality.FormattingEnabled = true;
		this.cmbNationality.IntegralHeight = false;
		this.cmbNationality.ItemHeight = 29;
		System.Windows.Forms.ComboBox comboBox = this.cmbNationality;
		location = new System.Drawing.Point(94, 227);
		comboBox.Location = location;
		this.cmbNationality.Name = "cmbNationality";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbNationality;
		size = new System.Drawing.Size(187, 37);
		comboBox2.Size = size;
		this.cmbNationality.TabIndex = 4;
		this.lblNationality.AutoSize = true;
		this.lblNationality.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label9 = this.lblNationality;
		location = new System.Drawing.Point(7, 239);
		label9.Location = location;
		this.lblNationality.Name = "lblNationality";
		System.Windows.Forms.Label label10 = this.lblNationality;
		size = new System.Drawing.Size(56, 13);
		label10.Size = size;
		this.lblNationality.TabIndex = 284;
		this.lblNationality.Text = "Nationality";
		this.GroupBox1.Controls.Add(this.txtCity);
		this.GroupBox1.Controls.Add(this.lblCity);
		this.GroupBox1.Controls.Add(this.lblBuyingPurpose);
		this.GroupBox1.Controls.Add(this.cmbBuyingPurpose);
		this.GroupBox1.Controls.Add(this.lblOrdertype);
		this.GroupBox1.Controls.Add(this.cmbOrderType);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(0, 265);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(379, 150);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.txtCity.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtCity;
		location = new System.Drawing.Point(95, 100);
		textBox9.Location = location;
		this.txtCity.MaxLength = 100;
		this.txtCity.Name = "txtCity";
		System.Windows.Forms.TextBox textBox10 = this.txtCity;
		size = new System.Drawing.Size(275, 33);
		textBox10.Size = size;
		this.txtCity.TabIndex = 8;
		this.lblCity.AutoSize = true;
		this.lblCity.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label11 = this.lblCity;
		location = new System.Drawing.Point(8, 108);
		label11.Location = location;
		this.lblCity.Name = "lblCity";
		System.Windows.Forms.Label label12 = this.lblCity;
		size = new System.Drawing.Size(24, 13);
		label12.Size = size;
		this.lblCity.TabIndex = 294;
		this.lblCity.Text = "City";
		this.lblBuyingPurpose.AutoSize = true;
		this.lblBuyingPurpose.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label13 = this.lblBuyingPurpose;
		location = new System.Drawing.Point(8, 66);
		label13.Location = location;
		this.lblBuyingPurpose.Name = "lblBuyingPurpose";
		System.Windows.Forms.Label label14 = this.lblBuyingPurpose;
		size = new System.Drawing.Size(81, 13);
		label14.Size = size;
		this.lblBuyingPurpose.TabIndex = 292;
		this.lblBuyingPurpose.Text = "Buying Purpose";
		this.cmbBuyingPurpose.DropDownHeight = 230;
		this.cmbBuyingPurpose.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbBuyingPurpose.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f);
		this.cmbBuyingPurpose.FormattingEnabled = true;
		this.cmbBuyingPurpose.IntegralHeight = false;
		this.cmbBuyingPurpose.ItemHeight = 29;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbBuyingPurpose;
		location = new System.Drawing.Point(95, 57);
		comboBox3.Location = location;
		this.cmbBuyingPurpose.Name = "cmbBuyingPurpose";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbBuyingPurpose;
		size = new System.Drawing.Size(275, 37);
		comboBox4.Size = size;
		this.cmbBuyingPurpose.TabIndex = 7;
		this.lblOrdertype.AutoSize = true;
		this.lblOrdertype.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label15 = this.lblOrdertype;
		location = new System.Drawing.Point(8, 25);
		label15.Location = location;
		this.lblOrdertype.Name = "lblOrdertype";
		System.Windows.Forms.Label label16 = this.lblOrdertype;
		size = new System.Drawing.Size(60, 13);
		label16.Size = size;
		this.lblOrdertype.TabIndex = 288;
		this.lblOrdertype.Text = "Order Type";
		this.cmbOrderType.DropDownHeight = 230;
		this.cmbOrderType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbOrderType.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f);
		this.cmbOrderType.FormattingEnabled = true;
		this.cmbOrderType.IntegralHeight = false;
		this.cmbOrderType.ItemHeight = 29;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbOrderType;
		location = new System.Drawing.Point(95, 15);
		comboBox5.Location = location;
		this.cmbOrderType.Name = "cmbOrderType";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbOrderType;
		size = new System.Drawing.Size(275, 37);
		comboBox6.Size = size;
		this.cmbOrderType.TabIndex = 6;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(379, 469);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.lblNationality);
		this.Controls.Add(this.cmbNationality);
		this.Controls.Add(this.btnOK);
		this.Controls.Add(this.txtMobileNo);
		this.Controls.Add(this.txtAddress);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.txtName);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.btnExitHelp);
		this.Controls.Add(this.btnOSK);
		this.Controls.Add(this.txtmasking);
		this.Controls.Add(this.txtEmailAddress);
		this.Controls.Add(this.txtMobileNo1);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmContactInfoWalkInCustomer";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Contact Information";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmContactInfoWalkInCustomer_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtEmailAddress.Text, string.Empty, TextCompare: false) != 0)
				{
					string text = txtEmailAddress.Text.Trim();
					Regex regex = new Regex("^([\\w\\.\\-]+)@([\\w\\-]+)((\\.(\\w){2,3})+)$");
					Match match = regex.Match(text);
					if (match.Success)
					{
						MyProject.Forms.frmSaleAndReturn.customerEmailAddress = text;
					}
					else
					{
						e.Cancel = true;
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInValidEmailAddress"));
						txtEmailAddress.Focus();
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				e.Cancel = true;
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInValidEmailAddress"));
				txtEmailAddress.Focus();
				ProjectData.ClearProjectError();
			}
			try
			{
				string left = global::Utility.Utility.GetSystemConfigurationValue("Enforce_Mobile").ToString().ToUpper();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "TRUE", TextCompare: false) == 0 && ((txtMobileNo.Text.Trim().Length < 9) | (txtMobileNo.Text.Trim().Length > 12)))
				{
					e.Cancel = true;
					ModUtlGlobalFunctions.ShowValidationMessage("Please enter a valid mobile number");
					txtMobileNo.Focus();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Enable_cust_selection_at_NP")) && !isSaleScreen && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), "", TextCompare: false) == 0)
			{
				e.Cancel = true;
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter customer's name");
				txtName.Focus();
			}
			MyProject.Forms.frmSaleAndReturn.customerMobileNo = txtmasking.Text + txtMobileNo.Text;
			MyProject.Forms.frmSaleAndReturn.customerName = txtName.Text;
			MyProject.Forms.frmSaleAndReturn.customerAddress = txtAddress.Text;
			MyProject.Forms.frmSaleAndReturn.customerNationality = cmbNationality.Text.Trim();
			MyProject.Forms.frmSaleAndReturn.OrderTypeID = Conversions.ToInteger(cmbOrderType.SelectedValue);
			MyProject.Forms.frmSaleAndReturn.BuyingPurposeID = Conversions.ToInteger(cmbBuyingPurpose.SelectedValue);
			MyProject.Forms.frmSaleAndReturn.CityName = txtCity.Text;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmContactInfoWalkInCustomer_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Escape) | (e.KeyCode == Keys.Return))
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

	private void frmContactInfoWalkInCustomer_Load(object sender, EventArgs e)
	{
		try
		{
			KeyPreview = true;
			string customerMobileNo = MyProject.Forms.frmSaleAndReturn.customerMobileNo;
			string customerEmailAddress = MyProject.Forms.frmSaleAndReturn.customerEmailAddress;
			txtAddress.Text = MyProject.Forms.frmSaleAndReturn.customerAddress;
			txtName.Text = MyProject.Forms.frmSaleAndReturn.customerName;
			string text = global::Utility.Utility.GetSystemConfigurationValue("MobileNoMaskingWalkInCustomer").ToString();
			txtMobileNo1.Mask = "000000000";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(customerMobileNo, "", TextCompare: false) == 0)
				{
					txtmasking.Text = text;
				}
				else
				{
					txtmasking.Text = text;
					txtMobileNo.Text = customerMobileNo.Remove(0, text.Length);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (customerEmailAddress.Length > 0)
			{
				txtEmailAddress.Text = customerEmailAddress;
			}
			else
			{
				txtEmailAddress.Text = string.Empty;
			}
			txtmasking.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtMobileNo.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtEmailAddress.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtAddress.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtName.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbNationality.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
			btnOSK.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
			btnOSK.BackgroundImageLayout = ImageLayout.Stretch;
			btnOK.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			if (isSaleScreen)
			{
				Label4.Visible = false;
				txtAddress.Visible = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IH_OrderType").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					System.Drawing.Size size = new System.Drawing.Size(395, 470);
					Size = size;
					string filename = Application.StartupPath + "\\Images\\Candela-Background-blur.jpg";
					GroupBox1.BackgroundImage = Image.FromFile(filename);
					GroupBox1.BackgroundImageLayout = ImageLayout.Stretch;
					cmbOrderType.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
					cmbBuyingPurpose.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
					txtCity.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
					GroupBox1.Visible = true;
					GroupBox groupBox = GroupBox1;
					Point location = new Point(0, 227);
					groupBox.Location = location;
					lblNationality.Visible = true;
					cmbNationality.Visible = true;
					cmbNationality.Location = txtAddress.Location;
					lblNationality.Location = Label4.Location;
				}
				else
				{
					GroupBox1.Visible = false;
					lblNationality.Visible = true;
					cmbNationality.Visible = true;
					cmbNationality.Location = txtAddress.Location;
					lblNationality.Location = Label4.Location;
					System.Drawing.Size size = new System.Drawing.Size(397, 280);
					Size = size;
					Button button = btnOK;
					Point location2 = new Point(btnOK.Location.X, cmbNationality.Location.Y);
					button.Location = location2;
				}
			}
			else
			{
				GroupBox1.Visible = false;
				Label4.Location = Label3.Location;
				txtAddress.Location = txtName.Location;
				Label3.Location = Label2.Location;
				txtName.Location = txtEmailAddress.Location;
				System.Drawing.Size size = new System.Drawing.Size(397, 362);
				Size = size;
				txtEmailAddress.Visible = false;
				txtAddress.Multiline = true;
				TextBox textBox = txtAddress;
				size = new System.Drawing.Size(275, 110);
				textBox.Size = size;
				lblNationality.Visible = false;
				cmbNationality.Visible = false;
			}
			MinimumSize = Size;
			MaximumSize = Size;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Country");
			dataTable.Columns.Add("Code");
			dataTable.Columns.Add("NameCode").Expression = "Code + ' - ' + Country";
			CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
			CultureInfo[] array = cultures;
			foreach (CultureInfo cultureInfo in array)
			{
				RegionInfo regionInfo = new RegionInfo(cultureInfo.LCID);
				DataRow dataRow = dataTable.NewRow();
				dataRow["Country"] = regionInfo.DisplayName;
				dataRow["Code"] = regionInfo.Name;
				dataTable.Rows.Add(dataRow);
			}
			cmbNationality.DisplayMember = "NameCode";
			cmbNationality.ValueMember = "Code";
			cmbNationality.DataSource = dataTable;
			cmbNationality.SelectedIndex = -1;
			if (MyProject.Forms.frmSaleAndReturn.customerNationality.Length > 0)
			{
				cmbNationality.SelectedValue = MyProject.Forms.frmSaleAndReturn.customerNationality.Split('-')[0].TrimEnd();
			}
			DALReports dALReports = new DALReports();
			object obj = "Select Order_Type_id,Order_Type_code from tblDefOrderType ";
			DataTable dataTable2 = dALReports.GetDataTable(Conversions.ToString(obj));
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2["Order_Type_code"] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow2["Order_Type_id"] = 0;
			dataTable2.Rows.InsertAt(dataRow2, 0);
			cmbOrderType.DisplayMember = "Order_Type_code";
			cmbOrderType.ValueMember = "Order_Type_id";
			cmbOrderType.DataSource = dataTable2;
			obj = "Select Buying_purpose_id,Buying_purpose_code from tblDefBuyingpurpose ";
			DataTable dataTable3 = dALReports.GetDataTable(Conversions.ToString(obj));
			DataRow dataRow3 = dataTable3.NewRow();
			dataRow3["Buying_purpose_code"] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow3["Buying_purpose_id"] = 0;
			dataTable3.Rows.InsertAt(dataRow3, 0);
			cmbBuyingPurpose.DisplayMember = "Buying_purpose_code";
			cmbBuyingPurpose.ValueMember = "Buying_purpose_id";
			cmbBuyingPurpose.DataSource = dataTable3;
			txtCity.Text = MyProject.Forms.frmSaleAndReturn.CityName;
			cmbOrderType.SelectedValue = MyProject.Forms.frmSaleAndReturn.OrderTypeID;
			cmbBuyingPurpose.SelectedValue = MyProject.Forms.frmSaleAndReturn.BuyingPurposeID;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExitHelp_Click(object sender, EventArgs e)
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

	private void btnOSK_Click(object sender, EventArgs e)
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtmasking", TextCompare: false) == 0)
			{
				txtmasking.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtMobileNo", TextCompare: false) == 0)
			{
				txtMobileNo.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(currentfocusMainScreen, "txtEmailAddress", TextCompare: false) == 0)
			{
				txtEmailAddress.Focus();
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

	private void txtmasking_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtmasking";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtMobileNo_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtMobileNo";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtEmailAddress_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtEmailAddress";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtMobileNo_KeyPress(object sender, KeyPressEventArgs e)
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

	private void Button2_Click(object sender, EventArgs e)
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

	private void txtMobileNo_Leave(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobileNo.Text.Trim(), string.Empty, TextCompare: false) == 0 || !IsEnabledHankerIntegration || 1 == 0)
		{
			return;
		}
		HttpWebResponse httpWebResponse = null;
		string text = txtmasking.Text + txtMobileNo.Text;
		text = text.Trim().Replace("-", "").Replace(" ", "")
			.Replace(".", "");
		string requestUriString = global::Utility.Utility.GetSystemConfigurationValue("HankersAPI") + "/posapi/get/customers_phone_verify_candela.php?mobile=" + text + "&vendorId=" + global::Utility.Utility.GetSystemConfigurationValue("HankersVendorId");
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
		httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		string empty = string.Empty;
		Stream responseStream = httpWebResponse.GetResponseStream();
		StreamReader streamReader = new StreamReader(responseStream);
		object obj = streamReader.ReadToEnd();
		if (!obj.ToString().Contains("No PromoCode available for Discount"))
		{
			HankersResponseData hankersResponseData = JsonConvert.DeserializeObject<HankersResponseData>(Conversions.ToString(obj));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(hankersResponseData.Success.ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				isVerifiedNumber = true;
				couponNo = hankersResponseData.Result[0].CouponNumber;
			}
			else
			{
				isVerifiedNumber = false;
			}
		}
		else
		{
			isVerifiedNumber = false;
		}
	}
}
