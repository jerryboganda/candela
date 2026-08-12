using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmPassword : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	private PasswordModel objModelLocal;

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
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

	internal virtual TextBox txtPassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtPassword_KeyDown;
			if (_txtPassword != null)
			{
				_txtPassword.KeyDown -= value2;
			}
			_txtPassword = value;
			if (_txtPassword != null)
			{
				_txtPassword.KeyDown += value2;
			}
		}
	}

	public frmPassword()
	{
		base.Load += frmPassword_Load;
		base.KeyDown += frmPassword_KeyDown;
		__ENCAddToList(this);
		objModelLocal = new PasswordModel();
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
		this.btnOk = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnOk;
		System.Drawing.Point location = new System.Drawing.Point(92, 57);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		System.Drawing.Size size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnOk.TabIndex = 1;
		this.btnOk.Text = "Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(13, 15);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(56, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "Password:";
		System.Windows.Forms.TextBox textBox = this.txtPassword;
		location = new System.Drawing.Point(75, 12);
		textBox.Location = location;
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtPassword;
		size = new System.Drawing.Size(141, 20);
		textBox2.Size = size;
		this.txtPassword.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(267, 104);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.txtPassword);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnOk);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPassword";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Enter Password";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmPassword_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.Return))
		{
			btnOk.PerformClick();
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmPassword_Load(object sender, EventArgs e)
	{
		txtPassword.Focus();
	}

	public void SetValues(PasswordModel objModel)
	{
		string text = "";
		objModelLocal = objModel;
	}

	public bool ValidatePassword()
	{
		string text = "";
		if (Operators.CompareString(objModelLocal.CallingFor, "SalesPerson", TextCompare: false) == 0)
		{
			text = "Select shop_employee_id, field_name,IsSalesPerson from tbldefshopemployees where shop_id =" + Conversions.ToString(objModelLocal.ShopID) + " and field_code ='" + txtPassword.Text.Trim() + "' and IsSalesPerson = 1";
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow == null)
			{
				objModelLocal.SalesPersonCode = "";
				objModelLocal.SalesPersonID = 0;
				objModelLocal.SalesPersonName = "";
				objModelLocal.SalesPersonType = "";
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter correct password");
				txtPassword.Focus();
				txtPassword.Text = "";
				return false;
			}
			if (dataRow[0].ToString().Length <= 0)
			{
				objModelLocal.SalesPersonCode = "";
				objModelLocal.SalesPersonID = 0;
				objModelLocal.SalesPersonName = "";
				objModelLocal.SalesPersonType = "";
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter correct password");
				txtPassword.Focus();
				txtPassword.Text = "";
				return false;
			}
			objModelLocal.SalesPersonCode = txtPassword.Text.Trim();
			objModelLocal.SalesPersonID = Conversions.ToInteger(dataRow["shop_employee_id"].ToString());
			objModelLocal.SalesPersonName = dataRow["field_name"].ToString();
			objModelLocal.SalesPersonType = Conversions.ToString(Interaction.IIf(Operators.CompareString(dataRow["IsSalesPerson"].ToString(), "1", TextCompare: false) == 0, "Salesperson", "Non Sale Person"));
		}
		return true;
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		if (txtPassword.Text.Length <= 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please enter password");
			txtPassword.Focus();
			txtPassword.Text = "";
		}
		else if (ValidatePassword())
		{
			Close();
		}
	}

	private void txtPassword_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnOk.PerformClick();
		}
	}
}
