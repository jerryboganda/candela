using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.HOWebService;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmHelpDefNewTourGuide : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cmbFreeLanceCommission")]
	private ComboBox _cmbFreeLanceCommission;

	[AccessedThroughProperty("cmbCommission")]
	private ComboBox _cmbCommission;

	[AccessedThroughProperty("chkFreelance")]
	private CheckBox _chkFreelance;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("cmbParentComapny")]
	private ComboBox _cmbParentComapny;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtContact")]
	private TextBox _txtContact;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtLicense")]
	private TextBox _txtLicense;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtIDNumber")]
	private TextBox _txtIDNumber;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	private NameValueCollection mobjControlList;

	private TourGuide mobjModel;

	private int intPkId;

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

	internal virtual ComboBox cmbFreeLanceCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbFreeLanceCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbFreeLanceCommission = value;
		}
	}

	internal virtual ComboBox cmbCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbCommission = value;
		}
	}

	internal virtual CheckBox chkFreelance
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFreelance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkFreelance = value;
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

	internal virtual ComboBox cmbParentComapny
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbParentComapny;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbParentComapny = value;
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

	internal virtual TextBox txtContact
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtContact;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtContact = value;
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
			EventHandler value2 = Label4_Click;
			if (_Label4 != null)
			{
				_Label4.Click -= value2;
			}
			_Label4 = value;
			if (_Label4 != null)
			{
				_Label4.Click += value2;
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
			EventHandler value2 = Label1_Click;
			if (_Label1 != null)
			{
				_Label1.Click -= value2;
			}
			_Label1 = value;
			if (_Label1 != null)
			{
				_Label1.Click += value2;
			}
		}
	}

	internal virtual TextBox txtLicense
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLicense;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLicense = value;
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

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
		}
	}

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual TextBox txtIDNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIDNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIDNumber = value;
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
			EventHandler value2 = btnNew_Click;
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

	[DebuggerNonUserCode]
	public frmHelpDefNewTourGuide()
	{
		base.KeyDown += frmHelpDefNewTourGuide_KeyDown;
		base.Load += frmHelpDefNewTourGuide_Load;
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
		this.cmbFreeLanceCommission = new System.Windows.Forms.ComboBox();
		this.cmbCommission = new System.Windows.Forms.ComboBox();
		this.chkFreelance = new System.Windows.Forms.CheckBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.cmbParentComapny = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtContact = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtLicense = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtIDNumber = new System.Windows.Forms.TextBox();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.Controls.Add(this.cmbFreeLanceCommission);
		this.GroupBox1.Controls.Add(this.cmbCommission);
		this.GroupBox1.Controls.Add(this.chkFreelance);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.cmbParentComapny);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.txtContact);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.txtAddress);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtLicense);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtIDNumber);
		this.GroupBox1.Controls.Add(this.txtCode);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(12, 12);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(785, 173);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.cmbFreeLanceCommission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFreeLanceCommission.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbFreeLanceCommission;
		location = new System.Drawing.Point(650, 134);
		comboBox.Location = location;
		this.cmbFreeLanceCommission.Name = "cmbFreeLanceCommission";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbFreeLanceCommission;
		size = new System.Drawing.Size(102, 21);
		comboBox2.Size = size;
		this.cmbFreeLanceCommission.TabIndex = 25;
		this.cmbFreeLanceCommission.Visible = false;
		this.cmbCommission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCommission.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbCommission;
		location = new System.Drawing.Point(547, 19);
		comboBox3.Location = location;
		this.cmbCommission.Name = "cmbCommission";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbCommission;
		size = new System.Drawing.Size(228, 21);
		comboBox4.Size = size;
		this.cmbCommission.TabIndex = 24;
		this.chkFreelance.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkFreelance;
		location = new System.Drawing.Point(360, 21);
		checkBox.Location = location;
		this.chkFreelance.Name = "chkFreelance";
		System.Windows.Forms.CheckBox checkBox2 = this.chkFreelance;
		size = new System.Drawing.Size(84, 17);
		checkBox2.Size = size;
		this.chkFreelance.TabIndex = 14;
		this.chkFreelance.Text = "Is Freelance";
		this.chkFreelance.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.Label7;
		location = new System.Drawing.Point(8, 19);
		label.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label2 = this.Label7;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.Label7.TabIndex = 0;
		this.Label7.Text = "Tour Company";
		this.cmbParentComapny.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbParentComapny;
		location = new System.Drawing.Point(114, 16);
		comboBox5.Location = location;
		this.cmbParentComapny.Name = "cmbParentComapny";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbParentComapny;
		size = new System.Drawing.Size(221, 21);
		comboBox6.Size = size;
		this.cmbParentComapny.TabIndex = 1;
		System.Windows.Forms.Label label3 = this.Label6;
		location = new System.Drawing.Point(7, 148);
		label3.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label4 = this.Label6;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.Label6.TabIndex = 10;
		this.Label6.Text = "Contact #";
		System.Windows.Forms.TextBox textBox = this.txtContact;
		location = new System.Drawing.Point(113, 147);
		textBox.Location = location;
		this.txtContact.MaxLength = 50;
		this.txtContact.Name = "txtContact";
		System.Windows.Forms.TextBox textBox2 = this.txtContact;
		size = new System.Drawing.Size(222, 20);
		textBox2.Size = size;
		this.txtContact.TabIndex = 11;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(357, 57);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(78, 15);
		label6.Size = size;
		this.Label5.TabIndex = 17;
		this.Label5.Text = "Address";
		System.Windows.Forms.TextBox textBox3 = this.txtAddress;
		location = new System.Drawing.Point(453, 57);
		textBox3.Location = location;
		this.txtAddress.MaxLength = 500;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		System.Windows.Forms.TextBox textBox4 = this.txtAddress;
		size = new System.Drawing.Size(322, 68);
		textBox4.Size = size;
		this.txtAddress.TabIndex = 18;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(476, 22);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(65, 15);
		label8.Size = size;
		this.Label4.TabIndex = 12;
		this.Label4.Text = "Commission";
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(530, 137);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(114, 17);
		label10.Size = size;
		this.Label1.TabIndex = 15;
		this.Label1.Text = "Freelance Commission";
		this.Label1.Visible = false;
		System.Windows.Forms.TextBox textBox5 = this.txtLicense;
		location = new System.Drawing.Point(114, 121);
		textBox5.Location = location;
		this.txtLicense.MaxLength = 250;
		this.txtLicense.Name = "txtLicense";
		System.Windows.Forms.TextBox textBox6 = this.txtLicense;
		size = new System.Drawing.Size(221, 20);
		textBox6.Size = size;
		this.txtLicense.TabIndex = 9;
		this.txtLicense.Tag = "";
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(7, 122);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(100, 15);
		label12.Size = size;
		this.Label3.TabIndex = 8;
		this.Label3.Text = "License #";
		System.Windows.Forms.Label label13 = this.lblSortOrder;
		location = new System.Drawing.Point(8, 98);
		label13.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label14 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label14.Size = size;
		this.lblSortOrder.TabIndex = 6;
		this.lblSortOrder.Text = "ID Number";
		System.Windows.Forms.Label label15 = this.lblCode;
		location = new System.Drawing.Point(7, 70);
		label15.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label16 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label16.Size = size;
		this.lblCode.TabIndex = 4;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox7 = this.txtIDNumber;
		location = new System.Drawing.Point(114, 96);
		textBox7.Location = location;
		this.txtIDNumber.MaxLength = 250;
		this.txtIDNumber.Name = "txtIDNumber";
		System.Windows.Forms.TextBox textBox8 = this.txtIDNumber;
		size = new System.Drawing.Size(221, 20);
		textBox8.Size = size;
		this.txtIDNumber.TabIndex = 7;
		this.txtIDNumber.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox9 = this.txtCode;
		location = new System.Drawing.Point(113, 70);
		textBox9.Location = location;
		this.txtCode.MaxLength = 250;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox10 = this.txtCode;
		size = new System.Drawing.Size(222, 20);
		textBox10.Size = size;
		this.txtCode.TabIndex = 5;
		this.txtCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox11 = this.txtName;
		location = new System.Drawing.Point(114, 44);
		textBox11.Location = location;
		this.txtName.MaxLength = 250;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox12 = this.txtName;
		size = new System.Drawing.Size(221, 20);
		textBox12.Size = size;
		this.txtName.TabIndex = 3;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label17 = this.lblName;
		location = new System.Drawing.Point(7, 45);
		label17.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label18 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label18.Size = size;
		this.lblName.TabIndex = 2;
		this.lblName.Text = "Name";
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(12, 188);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(783, 51);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnUpdate;
		location = new System.Drawing.Point(721, 1);
		button.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button2 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnUpdate.TabIndex = 3;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(559, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 30;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(667, 1);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 29;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnNew;
		location = new System.Drawing.Point(613, 1);
		button7.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button8 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnNew.TabIndex = 28;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(801, 243);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmHelpDefNewTourGuide";
		this.ShowInTaskbar = false;
		this.Text = "Register Tour Guide";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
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
		if (mobjControlList["btnSave"] == null)
		{
			btnSave.Enabled = false;
		}
		else
		{
			btnSave.Enabled = true;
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
			DataTable all = new TourCompanyDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["ID"] = 0;
			dataRow["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cmbParentComapny.DisplayMember = "Name";
			cmbParentComapny.ValueMember = "ID";
			cmbParentComapny.DataSource = all;
			DataTable dataTable = new TourCommissionDAL().PopulateCommissions();
			cmbCommission.ValueMember = dataTable.Columns[0].ColumnName;
			cmbCommission.DisplayMember = dataTable.Columns[1].ColumnName;
			DataRow dataRow2 = dataTable.NewRow();
			dataRow2[0] = 0;
			dataRow2[1] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow2, 0);
			cmbCommission.DataSource = dataTable;
			cmbFreeLanceCommission.ValueMember = dataTable.Columns[0].ColumnName;
			cmbFreeLanceCommission.DisplayMember = dataTable.Columns[1].ColumnName;
			cmbFreeLanceCommission.DataSource = dataTable.Copy();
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
		try
		{
			mobjModel = new TourGuide();
			TourGuide tourGuide = mobjModel;
			tourGuide.ID = intPkId;
			tourGuide.ParentCompany = Conversions.ToInteger(cmbParentComapny.SelectedValue);
			tourGuide.Name = txtName.Text.Trim();
			tourGuide.Code = txtCode.Text.Trim();
			tourGuide.Address = txtAddress.Text.Trim();
			tourGuide.Commission = Conversions.ToInteger(cmbCommission.SelectedValue);
			tourGuide.IsFreelance = chkFreelance.Checked;
			tourGuide.License = txtLicense.Text.Trim();
			tourGuide.Phone = txtContact.Text.Trim();
			tourGuide.IDNumber = txtIDNumber.Text.Trim();
			tourGuide.FreelanceCommission = Conversions.ToInteger(cmbFreeLanceCommission.SelectedValue);
			tourGuide.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			tourGuide.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			tourGuide.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
			tourGuide.EditedDate = CBOCollectionDAL.GetServerDateTime();
			tourGuide.ActivityLog = new Model.ActivityLog();
			tourGuide.ActivityLog.ShopID = -1;
			tourGuide.ActivityLog.ScreenTitle = "frmHelpDefNewTourGuide";
			tourGuide.ActivityLog.LogGroup = "Definition";
			tourGuide.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			tourGuide = null;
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
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtCode.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtIDNumber.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("ID is required.");
					txtIDNumber.Focus();
					return false;
				}
				if ((chkFreelance.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLicense.Text.Trim(), string.Empty, TextCompare: false) == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("License is requried if a person is also working as a freelance/independent");
					txtLicense.Focus();
					return false;
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
				return new TourGuideDAL().IsValidateForDelete(mobjModel);
			}
			new TourGuideDAL().IsValidateForSave(mobjModel);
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
			intPkId = 0;
			txtName.Text = string.Empty;
			txtName.Tag = null;
			txtCode.Text = string.Empty;
			cmbCommission.SelectedValue = 0;
			txtContact.Text = string.Empty;
			chkFreelance.Checked = false;
			cmbParentComapny.SelectedValue = 0;
			txtIDNumber.Text = string.Empty;
			cmbFreeLanceCommission.SelectedValue = 0;
			txtAddress.Text = string.Empty;
			txtLicense.Text = string.Empty;
			ActiveControl = txtName;
			txtName.Focus();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					try
					{
						DateTime enteredDate = default(DateTime);
						if (IsReplicatedShop(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
						{
							int iD = new Service().QuickDefineTourGuide(0, Conversions.ToInteger(cmbParentComapny.SelectedValue), txtCode.Text.Trim(), txtName.Text.Trim(), txtLicense.Text.Trim(), txtAddress.Text.Trim(), Conversions.ToInteger(cmbCommission.SelectedValue), txtContact.Text.Trim(), chkFreelance.Checked, enteredDate, ModUtlVariables.gObjUserInfo.UserID, Conversions.ToInteger(cmbFreeLanceCommission.SelectedValue), txtIDNumber.Text.Trim());
							mobjModel.ID = iD;
							if (new TourGuideDAL().Add(mobjModel))
							{
								ReSetControls();
								Close();
							}
						}
						else if (new TourGuideDAL().Add(mobjModel))
						{
							ReSetControls();
							Close();
						}
					}
					catch (WebException ex)
					{
						ProjectData.SetProjectError(ex);
						WebException ex2 = ex;
						if ((ex2.Status == WebExceptionStatus.ConnectFailure) | (ex2.Status == WebExceptionStatus.ProtocolError))
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.AppendLine("Link with server is down. Following could be the reasons:");
							stringBuilder.AppendLine();
							stringBuilder.AppendLine("1. Internet connection is not working properly");
							stringBuilder.AppendLine("2. Web service path is not valid");
							throw new Exception(stringBuilder.ToString());
						}
						throw ex2;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						throw ex4;
					}
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message.ToUpper(), ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName").ToUpper(), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				txtName.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message.ToUpper(), ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode").ToUpper(), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				txtCode.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, "IDNumber", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Duplicate ID Number is not allowed.");
				txtIDNumber.Focus();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex6.Message, "License", TextCompare: false) != 0)
				{
					txtName.Focus();
					throw ex6;
				}
				ModUtlGlobalFunctions.ShowErrorMessage("Duplicate License is not allowed.");
				txtLicense.Focus();
			}
			ProjectData.ClearProjectError();
		}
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

	private void frmHelpDefNewTourGuide_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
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

	private void frmHelpDefNewTourGuide_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefTourguide");
			SetButtonImages();
			FillCombos();
			ReSetControls();
			btnUpdate.Visible = false;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		ReSetControls();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cmbParentComapny.SelectedValue, 0, TextCompare: false)), chkFreelance.Checked)))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgtourGuide"));
			}
			else
			{
				Save();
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

	private static bool IsReplicatedShop(int ShopID)
	{
		try
		{
			string commandText = "Select isreplecatedShop from tbldefshops where shop_id=" + Conversions.ToString(ShopID) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToBoolean(sqlDataReader["isreplecatedShop"]);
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

	private void Label1_Click(object sender, EventArgs e)
	{
	}

	private void Label4_Click(object sender, EventArgs e)
	{
	}
}
