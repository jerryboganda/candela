using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmPrivilegedCustomer : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtLPONumber")]
	private TextBox _txtLPONumber;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtNTNNumber")]
	private TextBox _txtNTNNumber;

	[AccessedThroughProperty("chkPrivilegedPerson")]
	private CheckBox _chkPrivilegedPerson;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("txtRegisterName")]
	private TextBox _txtRegisterName;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtAccountName")]
	private TextBox _txtAccountName;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	internal virtual TextBox txtLPONumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLPONumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLPONumber_Leave;
			if (_txtLPONumber != null)
			{
				_txtLPONumber.Leave -= value2;
			}
			_txtLPONumber = value;
			if (_txtLPONumber != null)
			{
				_txtLPONumber.Leave += value2;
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

	internal virtual TextBox txtNTNNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNTNNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtNTNNumber_Leave;
			if (_txtNTNNumber != null)
			{
				_txtNTNNumber.Leave -= value2;
			}
			_txtNTNNumber = value;
			if (_txtNTNNumber != null)
			{
				_txtNTNNumber.Leave += value2;
			}
		}
	}

	internal virtual CheckBox chkPrivilegedPerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrivilegedPerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkPrivilegedPerson_CheckedChanged;
			if (_chkPrivilegedPerson != null)
			{
				_chkPrivilegedPerson.CheckedChanged -= value2;
			}
			_chkPrivilegedPerson = value;
			if (_chkPrivilegedPerson != null)
			{
				_chkPrivilegedPerson.CheckedChanged += value2;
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
			EventHandler value2 = btnOK_Click;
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

	internal virtual TextBox txtRegisterName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRegisterName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRegisterName = value;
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

	internal virtual TextBox txtAccountName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAccountName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAccountName = value;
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

	[DebuggerNonUserCode]
	public frmPrivilegedCustomer()
	{
		base.FormClosing += frmPrivilegedCustomer_FormClosing;
		base.Load += frmPrivilegedCustomer_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPrivilegedCustomer));
		this.txtLPONumber = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtNTNNumber = new System.Windows.Forms.TextBox();
		this.chkPrivilegedPerson = new System.Windows.Forms.CheckBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnOK = new System.Windows.Forms.Button();
		this.txtRegisterName = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtAccountName = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.txtLPONumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtLPONumber;
		System.Drawing.Point location = new System.Drawing.Point(120, 66);
		textBox.Location = location;
		this.txtLPONumber.MaxLength = 10;
		this.txtLPONumber.Name = "txtLPONumber";
		System.Windows.Forms.TextBox textBox2 = this.txtLPONumber;
		System.Drawing.Size size = new System.Drawing.Size(253, 33);
		textBox2.Size = size;
		this.txtLPONumber.TabIndex = 2;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(17, 72);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(68, 13);
		label2.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "LPO Number";
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(17, 111);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(70, 13);
		label4.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "NTN Number";
		this.txtNTNNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtNTNNumber;
		location = new System.Drawing.Point(120, 109);
		textBox3.Location = location;
		this.txtNTNNumber.MaxLength = 10;
		this.txtNTNNumber.Name = "txtNTNNumber";
		System.Windows.Forms.TextBox textBox4 = this.txtNTNNumber;
		size = new System.Drawing.Size(253, 33);
		textBox4.Size = size;
		this.txtNTNNumber.TabIndex = 5;
		this.chkPrivilegedPerson.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkPrivilegedPerson;
		location = new System.Drawing.Point(120, 237);
		checkBox.Location = location;
		this.chkPrivilegedPerson.Name = "chkPrivilegedPerson";
		System.Windows.Forms.CheckBox checkBox2 = this.chkPrivilegedPerson;
		size = new System.Drawing.Size(108, 17);
		checkBox2.Size = size;
		this.chkPrivilegedPerson.TabIndex = 8;
		this.chkPrivilegedPerson.Text = "Privileged Person";
		this.chkPrivilegedPerson.UseVisualStyleBackColor = true;
		this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtName;
		location = new System.Drawing.Point(120, 23);
		textBox5.Location = location;
		this.txtName.MaxLength = 100;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox6 = this.txtName;
		size = new System.Drawing.Size(253, 33);
		textBox6.Size = size;
		this.txtName.TabIndex = 1;
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(17, 33);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(82, 13);
		label6.Size = size;
		this.Label3.TabIndex = 8;
		this.Label3.Text = "Customer Name";
		this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnOK.BackColor = System.Drawing.SystemColors.ActiveCaption;
		this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnOK;
		location = new System.Drawing.Point(303, 273);
		button.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button2 = this.btnOK;
		size = new System.Drawing.Size(70, 42);
		button2.Size = size;
		this.btnOK.TabIndex = 9;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = false;
		this.txtRegisterName.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtRegisterName;
		location = new System.Drawing.Point(120, 151);
		textBox7.Location = location;
		this.txtRegisterName.MaxLength = 250;
		this.txtRegisterName.Name = "txtRegisterName";
		System.Windows.Forms.TextBox textBox8 = this.txtRegisterName;
		size = new System.Drawing.Size(251, 33);
		textBox8.Size = size;
		this.txtRegisterName.TabIndex = 6;
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(15, 153);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(77, 13);
		label8.Size = size;
		this.Label4.TabIndex = 11;
		this.Label4.Text = "Register Name";
		this.txtAccountName.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtAccountName;
		location = new System.Drawing.Point(120, 193);
		textBox9.Location = location;
		this.txtAccountName.MaxLength = 200;
		this.txtAccountName.Name = "txtAccountName";
		System.Windows.Forms.TextBox textBox10 = this.txtAccountName;
		size = new System.Drawing.Size(251, 33);
		textBox10.Size = size;
		this.txtAccountName.TabIndex = 7;
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(15, 195);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(99, 13);
		label10.Size = size;
		this.Label5.TabIndex = 13;
		this.Label5.Text = "Tax Account Name";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(386, 326);
		this.ClientSize = size;
		this.Controls.Add(this.txtAccountName);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.txtRegisterName);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.btnOK);
		this.Controls.Add(this.txtName);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.chkPrivilegedPerson);
		this.Controls.Add(this.txtNTNNumber);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtLPONumber);
		this.Controls.Add(this.Label2);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPrivilegedCustomer";
		this.ShowInTaskbar = false;
		this.Text = "Customer Information";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmPrivilegedCustomer_Load(object sender, EventArgs e)
	{
		try
		{
			txtName.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtLPONumber.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtNTNNumber.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtRegisterName.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtAccountName.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtName.Text = MyProject.Forms.frmSaleAndReturn.customerName;
			txtLPONumber.Text = MyProject.Forms.frmSaleAndReturn.LPONumber;
			if (Operators.CompareString(MyProject.Forms.frmSaleAndReturn.NTNNumber, "", TextCompare: false) != 0)
			{
				txtNTNNumber.Text = MyProject.Forms.frmSaleAndReturn.NTNNumber;
			}
			else if (Operators.CompareString(MyProject.Forms.frmSaleAndReturn.txtCustomer.Text, "", TextCompare: false) != 0)
			{
				txtNTNNumber.Text = MyProject.Forms.frmSaleAndReturn.txtCustomer.NTNNO;
			}
			else
			{
				txtNTNNumber.Text = "";
			}
			chkPrivilegedPerson.Checked = MyProject.Forms.frmSaleAndReturn.PrivilegedPerson;
			txtAccountName.Text = MyProject.Forms.frmSaleAndReturn.TaxAccountName;
			txtRegisterName.Text = MyProject.Forms.frmSaleAndReturn.RegisterName;
			if (Operators.CompareString(txtName.Text, "", TextCompare: false) == 0)
			{
				txtName.Focus();
			}
			else if (Operators.CompareString(txtLPONumber.Text, "", TextCompare: false) == 0)
			{
				txtLPONumber.Focus();
			}
			else if (Operators.CompareString(txtNTNNumber.Text, "", TextCompare: false) == 0)
			{
				txtNTNNumber.Focus();
			}
			chkPrivilegedPerson_CheckedChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private bool ValidateClosing()
	{
		if (Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter customer's name");
			txtName.Focus();
			return false;
		}
		if (Operators.CompareString(txtLPONumber.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter LPO number");
			txtLPONumber.Focus();
			return false;
		}
		if (Operators.CompareString(txtNTNNumber.Text.Trim(), string.Empty, TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter NTN number");
			txtNTNNumber.Focus();
			return false;
		}
		return true;
	}

	private void frmPrivilegedCustomer_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (chkPrivilegedPerson.Checked && !ValidateClosing())
			{
				e.Cancel = true;
			}
			if ((txtNTNNumber.Text.Length < 10) & (txtNTNNumber.TextLength != 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("NTN number must consist of 10 digits.");
				txtNTNNumber.Focus();
				e.Cancel = true;
			}
			MyProject.Forms.frmSaleAndReturn.customerName = txtName.Text;
			MyProject.Forms.frmSaleAndReturn.LPONumber = txtLPONumber.Text;
			MyProject.Forms.frmSaleAndReturn.NTNNumber = txtNTNNumber.Text;
			MyProject.Forms.frmSaleAndReturn.PrivilegedPerson = chkPrivilegedPerson.Checked;
			MyProject.Forms.frmSaleAndReturn.TaxAccountName = txtAccountName.Text;
			MyProject.Forms.frmSaleAndReturn.RegisterName = txtRegisterName.Text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtLPONumber_Leave(object sender, EventArgs e)
	{
		if ((Operators.CompareString(txtLPONumber.Text, "", TextCompare: false) != 0 && txtLPONumber.Text.Trim().Length < 10) ? true : false)
		{
			txtLPONumber.Text = new string('0', checked(10 - txtLPONumber.Text.Trim().Length)) + txtLPONumber.Text;
		}
	}

	private void txtNTNNumber_Leave(object sender, EventArgs e)
	{
		try
		{
			if ((txtNTNNumber.Text.Length < 10) & (txtNTNNumber.TextLength != 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("NTN number must consist of 10 digits.");
				txtNTNNumber.Focus();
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

	private void chkPrivilegedPerson_CheckedChanged(object sender, EventArgs e)
	{
		if (chkPrivilegedPerson.Checked)
		{
			txtLPONumber.Enabled = true;
			txtLPONumber.Focus();
		}
		else
		{
			txtLPONumber.Text = "";
			txtLPONumber.Enabled = false;
		}
	}
}
