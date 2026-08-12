using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAddNewCustomerHomeDelivery : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpCustomerBasicInfo")]
	private GroupBox _grpCustomerBasicInfo;

	[AccessedThroughProperty("lblShopCode")]
	private TextBox _lblShopCode;

	[AccessedThroughProperty("txtCustomerNo")]
	private TextBox _txtCustomerNo;

	[AccessedThroughProperty("grpCustomerContact1")]
	private GroupBox _grpCustomerContact1;

	[AccessedThroughProperty("cboArea")]
	private ComboBox _cboArea;

	[AccessedThroughProperty("lblArea")]
	private Label _lblArea;

	[AccessedThroughProperty("lblAddress")]
	private Label _lblAddress;

	[AccessedThroughProperty("txtAddress")]
	private TextBox _txtAddress;

	[AccessedThroughProperty("cboCity")]
	private ComboBox _cboCity;

	[AccessedThroughProperty("lblCity")]
	private Label _lblCity;

	[AccessedThroughProperty("grpCustomerContact2")]
	private GroupBox _grpCustomerContact2;

	[AccessedThroughProperty("lblPhoneOffice")]
	private Label _lblPhoneOffice;

	[AccessedThroughProperty("txtPhoneOffice")]
	private TextBox _txtPhoneOffice;

	[AccessedThroughProperty("lblMobilePhone")]
	private Label _lblMobilePhone;

	[AccessedThroughProperty("txtMobilePhone")]
	private TextBox _txtMobilePhone;

	[AccessedThroughProperty("lblPhoneRes")]
	private Label _lblPhoneRes;

	[AccessedThroughProperty("txtPhoneRes")]
	private TextBox _txtPhoneRes;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbBranches")]
	private ComboBox _cmbBranches;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtCallingNo")]
	private TextBox _txtCallingNo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnCopyNumber")]
	private Button _btnCopyNumber;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	private int _NewCustomerID;

	private NameValueCollection mobjControlList;

	private Customer mobjModel;

	private int intPKID;

	private bool blnMemberCodeChanged;

	private string ShopCode;

	private SMSConfigurationDAL objdall;

	public string CallingNo;

	internal virtual GroupBox grpCustomerBasicInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerBasicInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerBasicInfo = value;
		}
	}

	internal virtual TextBox lblShopCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShopCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShopCode = value;
		}
	}

	internal virtual TextBox txtCustomerNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerNo = value;
		}
	}

	internal virtual GroupBox grpCustomerContact1
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerContact1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerContact1 = value;
		}
	}

	internal virtual ComboBox cboArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboArea = value;
		}
	}

	internal virtual Label lblArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblArea = value;
		}
	}

	internal virtual Label lblAddress
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAddress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAddress = value;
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

	internal virtual ComboBox cboCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboCity_SelectedIndexChanged;
			if (_cboCity != null)
			{
				_cboCity.SelectedIndexChanged -= value2;
			}
			_cboCity = value;
			if (_cboCity != null)
			{
				_cboCity.SelectedIndexChanged += value2;
			}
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

	internal virtual GroupBox grpCustomerContact2
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomerContact2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomerContact2 = value;
		}
	}

	internal virtual Label lblPhoneOffice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhoneOffice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhoneOffice = value;
		}
	}

	internal virtual TextBox txtPhoneOffice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhoneOffice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMobilePhone_KeyPress;
			KeyEventHandler value3 = txtMobilePhone_KeyDown;
			if (_txtPhoneOffice != null)
			{
				_txtPhoneOffice.KeyPress -= value2;
				_txtPhoneOffice.KeyDown -= value3;
			}
			_txtPhoneOffice = value;
			if (_txtPhoneOffice != null)
			{
				_txtPhoneOffice.KeyPress += value2;
				_txtPhoneOffice.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblMobilePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMobilePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMobilePhone = value;
		}
	}

	internal virtual TextBox txtMobilePhone
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMobilePhone;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMobilePhone_KeyPress;
			KeyEventHandler value3 = txtMobilePhone_KeyDown;
			if (_txtMobilePhone != null)
			{
				_txtMobilePhone.KeyPress -= value2;
				_txtMobilePhone.KeyDown -= value3;
			}
			_txtMobilePhone = value;
			if (_txtMobilePhone != null)
			{
				_txtMobilePhone.KeyPress += value2;
				_txtMobilePhone.KeyDown += value3;
			}
		}
	}

	internal virtual Label lblPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPhoneRes = value;
		}
	}

	internal virtual TextBox txtPhoneRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPhoneRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMobilePhone_KeyPress;
			KeyEventHandler value3 = txtMobilePhone_KeyDown;
			if (_txtPhoneRes != null)
			{
				_txtPhoneRes.KeyPress -= value2;
				_txtPhoneRes.KeyDown -= value3;
			}
			_txtPhoneRes = value;
			if (_txtPhoneRes != null)
			{
				_txtPhoneRes.KeyPress += value2;
				_txtPhoneRes.KeyDown += value3;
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
			EventHandler value2 = btnNew_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual ComboBox cmbBranches
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBranches;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBranches = value;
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

	internal virtual TextBox txtCallingNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCallingNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = [SpecialName] [DebuggerStepThrough] (object a0, EventArgs a1) =>
			{
				txtCallingNo_Leave(RuntimeHelpers.GetObjectValue(a0), a1);
			};
			if (_txtCallingNo != null)
			{
				_txtCallingNo.Leave -= value2;
			}
			_txtCallingNo = value;
			if (_txtCallingNo != null)
			{
				_txtCallingNo.Leave += value2;
			}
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

	internal virtual Button btnCopyNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCopyNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopyNumber_Click;
			if (_btnCopyNumber != null)
			{
				_btnCopyNumber.Click -= value2;
			}
			_btnCopyNumber = value;
			if (_btnCopyNumber != null)
			{
				_btnCopyNumber.Click += value2;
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

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnHelp = value;
		}
	}

	public int NewCustomerID => _NewCustomerID;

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
		this.grpCustomerBasicInfo = new System.Windows.Forms.GroupBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnCopyNumber = new System.Windows.Forms.Button();
		this.txtCallingNo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtCustomerNo = new System.Windows.Forms.TextBox();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.lblShopCode = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.grpCustomerContact1 = new System.Windows.Forms.GroupBox();
		this.cmbBranches = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cboArea = new System.Windows.Forms.ComboBox();
		this.lblAddress = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.lblArea = new System.Windows.Forms.Label();
		this.cboCity = new System.Windows.Forms.ComboBox();
		this.lblCity = new System.Windows.Forms.Label();
		this.grpCustomerContact2 = new System.Windows.Forms.GroupBox();
		this.lblPhoneOffice = new System.Windows.Forms.Label();
		this.txtPhoneOffice = new System.Windows.Forms.TextBox();
		this.lblMobilePhone = new System.Windows.Forms.Label();
		this.txtMobilePhone = new System.Windows.Forms.TextBox();
		this.lblPhoneRes = new System.Windows.Forms.Label();
		this.txtPhoneRes = new System.Windows.Forms.TextBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.grpCustomerBasicInfo.SuspendLayout();
		this.grpCustomerContact1.SuspendLayout();
		this.grpCustomerContact2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.grpCustomerBasicInfo.Controls.Add(this.btnHelp);
		this.grpCustomerBasicInfo.Controls.Add(this.btnCopyNumber);
		this.grpCustomerBasicInfo.Controls.Add(this.txtCallingNo);
		this.grpCustomerBasicInfo.Controls.Add(this.Label3);
		this.grpCustomerBasicInfo.Controls.Add(this.txtCustomerNo);
		this.grpCustomerBasicInfo.Controls.Add(this.txtCustomerName);
		this.grpCustomerBasicInfo.Controls.Add(this.lblShopCode);
		this.grpCustomerBasicInfo.Controls.Add(this.Label1);
		this.grpCustomerBasicInfo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grpCustomerBasicInfo;
		System.Drawing.Point location = new System.Drawing.Point(3, -5);
		groupBox.Location = location;
		this.grpCustomerBasicInfo.Name = "grpCustomerBasicInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpCustomerBasicInfo;
		System.Drawing.Size size = new System.Drawing.Size(556, 109);
		groupBox2.Size = size;
		this.grpCustomerBasicInfo.TabIndex = 0;
		this.grpCustomerBasicInfo.TabStop = false;
		this.btnHelp.ImageKey = "(none)";
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(297, 17);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(19, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 12;
		this.btnHelp.Text = "F";
		this.btnHelp.UseVisualStyleBackColor = true;
		this.btnHelp.Visible = false;
		System.Windows.Forms.Button button3 = this.btnCopyNumber;
		location = new System.Drawing.Point(316, 16);
		button3.Location = location;
		this.btnCopyNumber.Name = "btnCopyNumber";
		System.Windows.Forms.Button button4 = this.btnCopyNumber;
		size = new System.Drawing.Size(108, 20);
		button4.Size = size;
		this.btnCopyNumber.TabIndex = 6;
		this.btnCopyNumber.Text = "Copy Number";
		this.btnCopyNumber.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtCallingNo;
		location = new System.Drawing.Point(79, 18);
		textBox.Location = location;
		this.txtCallingNo.MaxLength = 50;
		this.txtCallingNo.Name = "txtCallingNo";
		System.Windows.Forms.TextBox textBox2 = this.txtCallingNo;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtCallingNo.TabIndex = 0;
		this.txtCallingNo.Tag = "";
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(12, 21);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(49, 15);
		label2.Size = size;
		this.Label3.TabIndex = 5;
		this.Label3.Text = "Mobile";
		System.Windows.Forms.TextBox textBox3 = this.txtCustomerNo;
		location = new System.Drawing.Point(451, 16);
		textBox3.Location = location;
		this.txtCustomerNo.MaxLength = 15;
		this.txtCustomerNo.Name = "txtCustomerNo";
		this.txtCustomerNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtCustomerNo;
		size = new System.Drawing.Size(13, 20);
		textBox4.Size = size;
		this.txtCustomerNo.TabIndex = 2;
		this.txtCustomerNo.TabStop = false;
		this.txtCustomerNo.Tag = "IsRequired";
		this.txtCustomerNo.Visible = false;
		System.Windows.Forms.TextBox textBox5 = this.txtCustomerName;
		location = new System.Drawing.Point(79, 56);
		textBox5.Location = location;
		this.txtCustomerName.MaxLength = 50;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox6 = this.txtCustomerName;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtCustomerName.TabIndex = 1;
		this.txtCustomerName.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox7 = this.lblShopCode;
		location = new System.Drawing.Point(470, 16);
		textBox7.Location = location;
		this.lblShopCode.MaxLength = 15;
		this.lblShopCode.Name = "lblShopCode";
		this.lblShopCode.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.lblShopCode;
		size = new System.Drawing.Size(13, 20);
		textBox8.Size = size;
		this.lblShopCode.TabIndex = 1;
		this.lblShopCode.TabStop = false;
		this.lblShopCode.Tag = "IsRequired";
		this.lblShopCode.Visible = false;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(12, 58);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(49, 15);
		label4.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Text = "Name";
		this.grpCustomerContact1.Controls.Add(this.cmbBranches);
		this.grpCustomerContact1.Controls.Add(this.Label2);
		this.grpCustomerContact1.Controls.Add(this.cboArea);
		this.grpCustomerContact1.Controls.Add(this.lblAddress);
		this.grpCustomerContact1.Controls.Add(this.txtAddress);
		this.grpCustomerContact1.Controls.Add(this.lblArea);
		this.grpCustomerContact1.Controls.Add(this.cboCity);
		this.grpCustomerContact1.Controls.Add(this.lblCity);
		this.grpCustomerContact1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpCustomerContact1;
		location = new System.Drawing.Point(3, 110);
		groupBox3.Location = location;
		this.grpCustomerContact1.Name = "grpCustomerContact1";
		System.Windows.Forms.GroupBox groupBox4 = this.grpCustomerContact1;
		size = new System.Drawing.Size(556, 121);
		groupBox4.Size = size;
		this.grpCustomerContact1.TabIndex = 2;
		this.grpCustomerContact1.TabStop = false;
		this.cmbBranches.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbBranches;
		location = new System.Drawing.Point(69, 87);
		comboBox.Location = location;
		this.cmbBranches.Name = "cmbBranches";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbBranches;
		size = new System.Drawing.Size(137, 21);
		comboBox2.Size = size;
		this.cmbBranches.TabIndex = 4;
		this.cmbBranches.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(9, 91);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(42, 15);
		label6.Size = size;
		this.Label2.TabIndex = 6;
		this.Label2.Text = "Branch";
		this.cboArea.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboArea;
		location = new System.Drawing.Point(69, 49);
		comboBox3.Location = location;
		this.cboArea.Name = "cboArea";
		System.Windows.Forms.ComboBox comboBox4 = this.cboArea;
		size = new System.Drawing.Size(137, 21);
		comboBox4.Size = size;
		this.cboArea.TabIndex = 3;
		this.cboArea.Tag = "";
		System.Windows.Forms.Label label7 = this.lblAddress;
		location = new System.Drawing.Point(225, 18);
		label7.Location = location;
		this.lblAddress.Name = "lblAddress";
		System.Windows.Forms.Label label8 = this.lblAddress;
		size = new System.Drawing.Size(49, 21);
		label8.Size = size;
		this.lblAddress.TabIndex = 0;
		this.lblAddress.Text = "Address";
		System.Windows.Forms.TextBox textBox9 = this.txtAddress;
		location = new System.Drawing.Point(280, 15);
		textBox9.Location = location;
		this.txtAddress.MaxLength = 250;
		this.txtAddress.Multiline = true;
		this.txtAddress.Name = "txtAddress";
		this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.TextBox textBox10 = this.txtAddress;
		size = new System.Drawing.Size(263, 100);
		textBox10.Size = size;
		this.txtAddress.TabIndex = 5;
		this.txtAddress.Tag = "IsRequired";
		System.Windows.Forms.Label label9 = this.lblArea;
		location = new System.Drawing.Point(9, 52);
		label9.Location = location;
		this.lblArea.Name = "lblArea";
		System.Windows.Forms.Label label10 = this.lblArea;
		size = new System.Drawing.Size(42, 15);
		label10.Size = size;
		this.lblArea.TabIndex = 4;
		this.lblArea.Text = "Area";
		this.cboCity.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboCity;
		location = new System.Drawing.Point(69, 15);
		comboBox5.Location = location;
		this.cboCity.Name = "cboCity";
		System.Windows.Forms.ComboBox comboBox6 = this.cboCity;
		size = new System.Drawing.Size(137, 21);
		comboBox6.Size = size;
		this.cboCity.TabIndex = 2;
		this.cboCity.Tag = "IsRequired";
		System.Windows.Forms.Label label11 = this.lblCity;
		location = new System.Drawing.Point(9, 18);
		label11.Location = location;
		this.lblCity.Name = "lblCity";
		System.Windows.Forms.Label label12 = this.lblCity;
		size = new System.Drawing.Size(48, 15);
		label12.Size = size;
		this.lblCity.TabIndex = 2;
		this.lblCity.Text = "City";
		this.grpCustomerContact2.Controls.Add(this.lblPhoneOffice);
		this.grpCustomerContact2.Controls.Add(this.txtPhoneOffice);
		this.grpCustomerContact2.Controls.Add(this.lblMobilePhone);
		this.grpCustomerContact2.Controls.Add(this.txtMobilePhone);
		this.grpCustomerContact2.Controls.Add(this.lblPhoneRes);
		this.grpCustomerContact2.Controls.Add(this.txtPhoneRes);
		this.grpCustomerContact2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.grpCustomerContact2;
		location = new System.Drawing.Point(3, 237);
		groupBox5.Location = location;
		this.grpCustomerContact2.Name = "grpCustomerContact2";
		System.Windows.Forms.GroupBox groupBox6 = this.grpCustomerContact2;
		size = new System.Drawing.Size(556, 56);
		groupBox6.Size = size;
		this.grpCustomerContact2.TabIndex = 3;
		this.grpCustomerContact2.TabStop = false;
		System.Windows.Forms.Label label13 = this.lblPhoneOffice;
		location = new System.Drawing.Point(379, 18);
		label13.Location = location;
		this.lblPhoneOffice.Name = "lblPhoneOffice";
		System.Windows.Forms.Label label14 = this.lblPhoneOffice;
		size = new System.Drawing.Size(48, 15);
		label14.Size = size;
		this.lblPhoneOffice.TabIndex = 2;
		this.lblPhoneOffice.Text = "Mobile 2";
		System.Windows.Forms.TextBox textBox11 = this.txtPhoneOffice;
		location = new System.Drawing.Point(433, 15);
		textBox11.Location = location;
		this.txtPhoneOffice.MaxLength = 25;
		this.txtPhoneOffice.Name = "txtPhoneOffice";
		System.Windows.Forms.TextBox textBox12 = this.txtPhoneOffice;
		size = new System.Drawing.Size(110, 20);
		textBox12.Size = size;
		this.txtPhoneOffice.TabIndex = 8;
		this.txtPhoneOffice.Tag = "";
		System.Windows.Forms.Label label15 = this.lblMobilePhone;
		location = new System.Drawing.Point(198, 16);
		label15.Location = location;
		this.lblMobilePhone.Name = "lblMobilePhone";
		System.Windows.Forms.Label label16 = this.lblMobilePhone;
		size = new System.Drawing.Size(53, 15);
		label16.Size = size;
		this.lblMobilePhone.TabIndex = 4;
		this.lblMobilePhone.Text = "Mobile 1";
		System.Windows.Forms.TextBox textBox13 = this.txtMobilePhone;
		location = new System.Drawing.Point(257, 15);
		textBox13.Location = location;
		this.txtMobilePhone.MaxLength = 25;
		this.txtMobilePhone.Name = "txtMobilePhone";
		System.Windows.Forms.TextBox textBox14 = this.txtMobilePhone;
		size = new System.Drawing.Size(114, 20);
		textBox14.Size = size;
		this.txtMobilePhone.TabIndex = 7;
		this.txtMobilePhone.Tag = "IsRequired";
		System.Windows.Forms.Label label17 = this.lblPhoneRes;
		location = new System.Drawing.Point(7, 16);
		label17.Location = location;
		this.lblPhoneRes.Name = "lblPhoneRes";
		System.Windows.Forms.Label label18 = this.lblPhoneRes;
		size = new System.Drawing.Size(58, 15);
		label18.Size = size;
		this.lblPhoneRes.TabIndex = 0;
		this.lblPhoneRes.Text = "Residence";
		System.Windows.Forms.TextBox textBox15 = this.txtPhoneRes;
		location = new System.Drawing.Point(69, 13);
		textBox15.Location = location;
		this.txtPhoneRes.MaxLength = 25;
		this.txtPhoneRes.Name = "txtPhoneRes";
		System.Windows.Forms.TextBox textBox16 = this.txtPhoneRes;
		size = new System.Drawing.Size(119, 20);
		textBox16.Size = size;
		this.txtPhoneRes.TabIndex = 6;
		this.txtPhoneRes.Tag = "";
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(4, 301);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(555, 51);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnUpdate;
		location = new System.Drawing.Point(165, 1);
		button5.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button6 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnUpdate.TabIndex = 10;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnUpdate.Visible = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(111, 1);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(57, 1);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnSave.TabIndex = 9;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNew;
		location = new System.Drawing.Point(3, 1);
		button11.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button12 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.AcceptButton = this.btnSave;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		size = new System.Drawing.Size(562, 356);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.grpCustomerBasicInfo);
		this.Controls.Add(this.grpCustomerContact1);
		this.Controls.Add(this.grpCustomerContact2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmAddNewCustomerHomeDelivery";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add New Customer";
		this.grpCustomerBasicInfo.ResumeLayout(false);
		this.grpCustomerBasicInfo.PerformLayout();
		this.grpCustomerContact1.ResumeLayout(false);
		this.grpCustomerContact1.PerformLayout();
		this.grpCustomerContact2.ResumeLayout(false);
		this.grpCustomerContact2.PerformLayout();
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
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnCancel.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString()], "");
			cboCity.ValueMember = "City ID";
			cboCity.DisplayMember = "City Name";
			cboCity.DataSource = filterDataFromDataTable;
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			cmbBranches.DisplayMember = "Shop Name";
			cmbBranches.ValueMember = "Shop ID";
			cmbBranches.DataSource = dataTable;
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

	private string getExpiryDate()
	{
		DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString()]).Copy();
		return dataTable.Rows[0]["Member Ship Card Expiry"].ToString();
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new Customer();
			Customer customer = mobjModel;
			GetNextNo();
			customer.MemberID = intPKID;
			customer.MemberNo = Conversions.ToInteger(txtCustomerNo.Text);
			customer.Shop.ShopID = checked((int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("MappedShopForHomeDeliveryCustomer").ToString())));
			if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
			{
				customer.Shop.ShopID = Conversions.ToInteger(cmbBranches.SelectedValue);
			}
			if (customer.Shop.ShopID == 0)
			{
				throw new Exception("Please Map Shop For Customer Definition In System Configuration Under Home Delivery Tab.");
			}
			customer.FeeExemption = 0;
			customer.MemberTypeID = new CustomerDAL().GetDefaultMemberType();
			customer.StartDate = CBOCollectionDAL.GetServerDateTime();
			customer.ExpiryDate = Conversions.ToDate(getExpiryDate());
			customer.MemberName = txtCustomerName.Text.Trim().Replace("'", "''");
			customer.Defaultbranch = Conversions.ToInteger(cmbBranches.SelectedValue);
			customer.SpouseOccupation = null;
			customer.HouseAddress = txtAddress.Text.Trim().Replace("'", "''");
			customer.CityArea.CityAreaID = Conversions.ToInteger(cboArea.SelectedValue);
			customer.CityArea.CityID = Conversions.ToInteger(cboCity.SelectedValue);
			customer.country = "Pakistan";
			customer.PhoneRes = txtPhoneRes.Text.Trim().Replace("'", "''");
			customer.PhoneOff = txtPhoneOffice.Text.Trim().Replace("'", "''");
			customer.PhoneMobile = txtMobilePhone.Text.Trim().Replace("'", "''");
			customer.CustomerTitle = string.Empty;
			customer.CardDuplicateNO = 0;
			customer.GroupID = 1;
			customer.MemberDOB = DateTime.MinValue;
			customer.MemberAnni = DateTime.MinValue;
			customer.NICNo = string.Empty;
			customer.status = "Activate";
			customer.CardApproval = true;
			customer.CardPinCode = string.Empty;
			customer.Gender = null;
			customer.EndDate = DateTime.MinValue;
			customer.CreditCardID = 0;
			customer.MemberSecurityCode = funNewMemberSecurityCode();
			customer.CustAddress = txtAddress.Text.Trim().Replace("'", "''");
			customer.MemberRedemptionShopID = 0;
			customer.Comments = string.Empty;
			new CustomerDAL().GetMemberFeeInfoForCustHelp(mobjModel);
			customer.MemberDiscount = 0.0;
			customer.TotalPayable = customer.MmebershipFee;
			customer.PaymentMode = 1;
			customer.DuplicateCard = false;
			customer.ReNewCard = false;
			customer.GlAccNumber = 0;
			customer.CreditLimit = 0;
			customer.AllowCredit = false;
			customer.OpeningBalance = 0.0;
			customer.OpeningDate = DateTime.MinValue;
			customer.MailingStatus = 0;
			customer.Email = string.Empty;
			customer.GSTRegNo = string.Empty;
			customer.AlternateCardNo = string.Empty;
			customer.ActivityLog.ShopID = customer.Shop.ShopID;
			customer.ActivityLog.ScreenTitle = "Fast Customer Definition";
			customer.ActivityLog.LogGroup = "Definition";
			customer.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			customer.ActivityLog.Source = "Quick Customer Def.";
			customer.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
			customer.EnteredDate = CBOCollectionDAL.GetServerDateTime();
			customer = null;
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
		DataTable customer = new BookOrderDAL().GetCustomer(txtCallingNo.Text);
		if (customer.Rows.Count > 0)
		{
			MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustName.Text = Conversions.ToString(customer.Rows[0][1]);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Update", TextCompare: false) == 0)
			{
				MyProject.Forms.frmSaleAndReturn.grpRestaurantTableOrder.Visible = false;
			}
			else
			{
				MyProject.Forms.frmSaleAndReturn.btnNewRestaurantTouch.PerformClick();
			}
			MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustId.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(customer.Rows[0][0])));
			MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustShopId.Text = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(customer.Rows[0][4])));
			txtCustomerName.Text = Conversions.ToString(customer.Rows[0][1]);
			txtAddress.Text = Conversions.ToString(customer.Rows[0][2]);
			MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustAddress.Text = Conversions.ToString(customer.Rows[0][2]);
			MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustMobile.Text = txtCallingNo.Text;
			MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustName.Text = Conversions.ToString(customer.Rows[0][1]);
			MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustCode.Text = Conversions.ToString(customer.Rows[0][7]);
			MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustUpdate.Text = "Update";
			MyProject.Forms.frmSaleAndReturn.txtCustomer.txtCustomerCode.Text = Conversions.ToString(customer.Rows[0][7]);
			MyProject.Forms.frmSaleAndReturn.txtCustomer.txtCustomerCode_Validating(MyProject.Forms.frmSaleAndReturn.txtCustomer, null);
			btnUpdate.Enabled = true;
			btnUpdate.Visible = true;
			btnSave.Enabled = false;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool flag = false;
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtCustomerName.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAddress.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtAddress.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgAddressRequired"));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMobilePhone.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtMobilePhone.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gstrMsgMobileRequired"));
				}
				if (cmbBranches.SelectedIndex < 1)
				{
					cmbBranches.Focus();
					throw new Exception("Please select branch.");
				}
				if (cboCity.SelectedIndex < 1)
				{
					cboCity.Focus();
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgNoCitySelected"));
				}
				FillModel();
			}
			if (Mode == global::Utility.Utility.EnumDataMode.New)
			{
				new CustomerDAL().IsValidateForSave(mobjModel);
				if (!new CustomerDAL().ValidateCustomerPhoneNo(txtMobilePhone.Text.ToString(), txtPhoneOffice.Text.ToString(), txtPhoneRes.Text.ToString()))
				{
					throw new Exception("Phone no already exists for another customer.");
				}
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
			_NewCustomerID = 0;
			mobjModel = new Customer();
			SecurityUser securityUser = new SecurityUser();
			CustomerDAL customerDAL = new CustomerDAL();
			intPKID = 0;
			txtCustomerNo.Text = string.Empty;
			txtCustomerName.Text = string.Empty;
			txtAddress.Text = string.Empty;
			cboArea.SelectedValue = 0;
			cboCity.SelectedValue = 0;
			txtPhoneRes.Text = string.Empty;
			txtPhoneOffice.Text = string.Empty;
			txtMobilePhone.Text = string.Empty;
			txtAddress.Text = string.Empty;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
			{
				txtCallingNo.Focus();
			}
			else
			{
				txtCustomerName.Focus();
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
		bool result = default(bool);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (dialogResult == DialogResult.Yes)
				{
					ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
					Application.DoEvents();
					if (new CustomerDAL().Add(mobjModel, ModUtlVariables.gObjUserInfo))
					{
						Application.DoEvents();
						Application.DoEvents();
					}
					Application.DoEvents();
					_NewCustomerID = mobjModel.MemberID;
					result = true;
					return result;
				}
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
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

	private void GetNextNo()
	{
		try
		{
			CustomerDAL customerDAL = new CustomerDAL();
			if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
			{
				cmbBranches.SelectedIndex = 1;
			}
			int nextNo = customerDAL.GetNextNo(checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView, RuntimeHelpers.GetObjectValue(cmbBranches.SelectedValue), global::Utility.Utility.GetSystemConfigurationValue("MappedShopForHomeDeliveryCustomer").ToString()))))));
			string text = Convert.ToString(Strings.Format(nextNo, "000000"));
			txtCustomerNo.Text = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void FillAreaDropDown(string WhereClause = "")
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString()], WhereClause);
			cboArea.ValueMember = "Area ID";
			cboArea.DisplayMember = "Area Name";
			cboArea.DataSource = filterDataFromDataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string funNewMemberSecurityCode()
	{
		string text = "";
		VBMath.Randomize();
		int num = 1;
		checked
		{
			object right = default(object);
			int num4;
			int num5;
			do
			{
				int num2 = (int)Math.Round(Conversion.Int(2f * VBMath.Rnd() + 1f));
				int num3 = num2;
				if (num3 == Conversions.ToInteger("1"))
				{
					right = Strings.Chr((int)Math.Round(Conversion.Int(10f * VBMath.Rnd()) + 48f));
				}
				else if (num3 == Conversions.ToInteger("2"))
				{
					right = Strings.Chr((int)Math.Round(Conversion.Int(26f * VBMath.Rnd()) + 65f));
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, right));
				num++;
				num4 = num;
				num5 = 2;
			}
			while (num4 <= num5);
			return text;
		}
	}

	public frmAddNewCustomerHomeDelivery()
	{
		base.KeyDown += frmHelpAddNewCustomer_KeyDown;
		base.Load += frmHelpAddNewCustomer_Load;
		__ENCAddToList(this);
		blnMemberCodeChanged = false;
		objdall = new SMSConfigurationDAL();
		CallingNo = string.Empty;
		InitializeComponent();
	}

	private void frmHelpAddNewCustomer_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnNew_Click(btnSave, e);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					btnNew_Click(btnNew, e);
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				btnNew_Click(btnCancel, e);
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

	private void frmHelpAddNewCustomer_Load(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("System is verifying card. Please wait", MyProject.Forms.frmSaleAndReturn);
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
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmCustomerInfo.Name.ToString());
			SetButtonImages();
			FillCombos();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString()], "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
			if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
			{
				ShopCode = filterDataFromDataTable[0][2].ToString();
			}
			lblShopCode.Text = ShopCode;
			ReSetControls();
			txtCallingNo.Text = CallingNo;
			SetConfigurationBaseSetting();
			BringToFront();
			TopMost = true;
			Focus();
			if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
			{
				txtCallingNo.AutoSize = false;
				TextBox textBox = txtCallingNo;
				System.Drawing.Size size = new System.Drawing.Size(220, 35);
				textBox.Size = size;
				txtCustomerName.AutoSize = false;
				TextBox textBox2 = txtCustomerName;
				size = new System.Drawing.Size(220, 35);
				textBox2.Size = size;
				cboCity.AutoSize = false;
				ComboBox comboBox = cboCity;
				size = new System.Drawing.Size(220, 35);
				comboBox.Size = size;
				cboArea.AutoSize = false;
				ComboBox comboBox2 = cboArea;
				size = new System.Drawing.Size(220, 35);
				comboBox2.Size = size;
				cmbBranches.AutoSize = false;
				ComboBox comboBox3 = cmbBranches;
				size = new System.Drawing.Size(220, 35);
				comboBox3.Size = size;
				txtPhoneRes.AutoSize = false;
				TextBox textBox3 = txtPhoneRes;
				size = new System.Drawing.Size(220, 35);
				textBox3.Size = size;
				txtMobilePhone.AutoSize = false;
				TextBox textBox4 = txtMobilePhone;
				size = new System.Drawing.Size(220, 35);
				textBox4.Size = size;
				txtPhoneOffice.AutoSize = false;
				TextBox textBox5 = txtPhoneOffice;
				size = new System.Drawing.Size(220, 35);
				textBox5.Size = size;
				cboCity.SelectedIndex = 1;
				cmbBranches.SelectedIndex = 1;
				txtCallingNo.Text = MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustMobile.Text;
				txtCustomerName.Text = MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustName.Text;
				txtAddress.Text = MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustAddress.Text;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCallingNo.Text, "", TextCompare: false) != 0)
				{
					btnUpdate.Enabled = true;
					btnUpdate.Visible = true;
					btnSave.Enabled = false;
				}
				btnHelp.Visible = true;
				Button button = btnHelp;
				size = new System.Drawing.Size(80, 35);
				button.Size = size;
				btnHelp.Text = "Load";
				AcceptButton = null;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		ModUtlGlobalFunctions.EndProgressBar(MyProject.Forms.frmSaleAndReturn);
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					if (!btnSave.Enabled)
					{
						MyProject.Forms.frmSaleAndReturn.grpRestaurantTableOrder.Visible = false;
						return;
					}
					ReSetControls();
					MyProject.Forms.frmSaleAndReturn.grpRestaurantTableOrder.Visible = false;
				}
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
				{
					txtMobilePhone.Text = txtCallingNo.Text;
					cboCity.SelectedIndex = 1;
					cmbBranches.SelectedIndex = 1;
				}
				if (Save())
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNewCustomerAdded"));
					if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
					{
						ModUtlGlobalFunctions.AddCustomersListToHashTable();
						txtCallingNo_Leave(null, null, "Update");
					}
					DialogResult = DialogResult.OK;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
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

	private void cboCity_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			FillAreaDropDown("[Area ID] = 0 OR [City ID] = " + Conversions.ToString(cboCity.SelectedIndex));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtMobilePhone_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.V))
		{
			txtMobilePhone.Text = Clipboard.GetText().ToString();
		}
	}

	private void txtMobilePhone_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnCopyNumber_Click(object sender, EventArgs e)
	{
		try
		{
			txtMobilePhone.Text = txtCallingNo.Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtCallingNo_Leave(object sender, EventArgs e, string Mode = "")
	{
		try
		{
			if ((MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView & (btnSave.Enabled | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Update", TextCompare: false) == 0))) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCallingNo.Text, "", TextCompare: false) != 0)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(MyProject.Forms.frmSaleAndReturn.CurrentRestaurantMode, MyProject.Forms.frmSaleAndReturn.HomeDeliveryModeBtn.Tag, TextCompare: false) && MyProject.Forms.frmSaleAndReturn.grdSaleReturn.RowCount > 0) ? true : false)
				{
					Mode = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "", TextCompare: false) == 0, "Update", Mode));
				}
				GetAllRecords(Mode);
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			if (!(MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView))
			{
				return;
			}
			txtMobilePhone.Text = txtCallingNo.Text;
			cboCity.SelectedIndex = 1;
			cmbBranches.SelectedIndex = 1;
			if (!IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				return;
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string text = "update tblmemberinfo set phone_Mobile = '" + txtCallingNo.Text + "', Cust_Address = '" + txtAddress.Text + "', member_name = '" + txtCustomerName.Text + "' where shop_id = " + MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustShopId.Text + " and member_id = " + MyProject.Forms.frmSaleAndReturn.HomeDeliveryCustId.Text + "";
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
				Customer customer = new Customer();
				customer.ActivityLog.SQLType = "Update";
				customer.ActivityLog.TableName = "tblmemberinfo";
				customer.ActivityLog.SQL = text;
				customer.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(customer.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				ModUtlGlobalFunctions.AddCustomersListToHashTable();
				txtCallingNo_Leave(txtCallingNo, null, "Update");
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
				sqlConnection.Close();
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
}
