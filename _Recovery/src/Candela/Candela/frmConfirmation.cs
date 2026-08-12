using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmConfirmation : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnConfirm")]
	private Button _btnConfirm;

	[AccessedThroughProperty("txtPassword")]
	private TextBox _txtPassword;

	private bool _result;

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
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

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click_;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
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

	internal virtual Button btnConfirm
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConfirm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnConfirm_Click;
			if (_btnConfirm != null)
			{
				_btnConfirm.Click -= value2;
			}
			_btnConfirm = value;
			if (_btnConfirm != null)
			{
				_btnConfirm.Click += value2;
			}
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
			_txtPassword = value;
		}
	}

	public bool Result => _result;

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmConfirmation));
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnConfirm = new System.Windows.Forms.Button();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.GroupBox5.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.Label4);
		this.GroupBox5.Controls.Add(this.Label3);
		this.GroupBox5.Controls.Add(this.Button1);
		this.GroupBox5.Controls.Add(this.Label2);
		this.GroupBox5.Controls.Add(this.btnConfirm);
		this.GroupBox5.Controls.Add(this.txtPassword);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		System.Drawing.Point location = new System.Drawing.Point(42, 24);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		System.Drawing.Size size = new System.Drawing.Size(338, 175);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 9;
		this.GroupBox5.TabStop = false;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(6, 35);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(326, 36);
		label2.Size = size;
		this.Label4.TabIndex = 5;
		this.Label4.Text = "This action will remove all attributes. This action cannot be undone. Are you sure you want to proceed?";
		this.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(144, 15);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(53, 13);
		label4.Size = size;
		this.Label3.TabIndex = 9;
		this.Label3.Text = "Warning!!";
		this.Button1.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(239, 137);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.Button1.TabIndex = 7;
		this.Button1.Text = "&Cancel";
		this.Button1.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(9, 91);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(87, 13);
		label6.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Enter Password :";
		this.btnConfirm.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Button button3 = this.btnConfirm;
		location = new System.Drawing.Point(148, 137);
		button3.Location = location;
		this.btnConfirm.Name = "btnConfirm";
		System.Windows.Forms.Button button4 = this.btnConfirm;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnConfirm.TabIndex = 6;
		this.btnConfirm.Text = "Confirm";
		this.btnConfirm.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtPassword;
		location = new System.Drawing.Point(118, 88);
		textBox.Location = location;
		this.txtPassword.Name = "txtPassword";
		System.Windows.Forms.TextBox textBox2 = this.txtPassword;
		size = new System.Drawing.Size(196, 20);
		textBox2.Size = size;
		this.txtPassword.TabIndex = 3;
		this.txtPassword.UseSystemPasswordChar = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(434, 223);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox5);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.Name = "frmConfirmation";
		this.Text = "Enter Password";
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmConfirmation_Load(object sender, EventArgs e)
	{
		txtPassword.Focus();
	}

	private void Button1_Click_(object sender, EventArgs e)
	{
		_result = false;
		Close();
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		string left = txtPassword.Text;
		if (Operators.CompareString(left, "lumensoft2003", TextCompare: false) == 0)
		{
			_result = true;
			Close();
		}
		else
		{
			Interaction.MsgBox("Invalid Password");
			GroupBox5.Visible = true;
			txtPassword.Text = string.Empty;
		}
	}

	private void frmConfirmation_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnConfirm.PerformClick();
			e.Handled = true;
		}
	}

	public frmConfirmation()
	{
		base.Load += frmConfirmation_Load;
		base.KeyDown += frmConfirmation_KeyDown;
		__ENCAddToList(this);
		_result = false;
		InitializeComponent();
		MinimizeBox = false;
		MaximizeBox = false;
		string fileName = Application.StartupPath + "\\Images\\candela2.ico";
		Icon = new Icon(fileName);
		ShowInTaskbar = false;
	}
}
