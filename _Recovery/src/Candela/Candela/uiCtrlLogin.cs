using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class uiCtrlLogin : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btn_Ok")]
	private Button _btn_Ok;

	[AccessedThroughProperty("txtPwd")]
	private TextBox _txtPwd;

	[AccessedThroughProperty("btn_Cancel")]
	private Button _btn_Cancel;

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

	internal virtual Button btn_Ok
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Ok;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btn_Ok != null)
			{
				_btn_Ok.Click -= value2;
			}
			_btn_Ok = value;
			if (_btn_Ok != null)
			{
				_btn_Ok.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPwd
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPwd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPwd = value;
		}
	}

	internal virtual Button btn_Cancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Cancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btn_Cancel != null)
			{
				_btn_Cancel.Click -= value2;
			}
			_btn_Cancel = value;
			if (_btn_Cancel != null)
			{
				_btn_Cancel.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public uiCtrlLogin()
	{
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.Label1 = new System.Windows.Forms.Label();
		this.btn_Ok = new System.Windows.Forms.Button();
		this.txtPwd = new System.Windows.Forms.TextBox();
		this.btn_Cancel = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(22, 9);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(113, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "A password is required";
		System.Windows.Forms.Button button = this.btn_Ok;
		location = new System.Drawing.Point(219, 9);
		button.Location = location;
		this.btn_Ok.Name = "btn_Ok";
		System.Windows.Forms.Button button2 = this.btn_Ok;
		size = new System.Drawing.Size(63, 23);
		button2.Size = size;
		this.btn_Ok.TabIndex = 1;
		this.btn_Ok.Text = "Ok";
		this.btn_Ok.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtPwd;
		location = new System.Drawing.Point(25, 67);
		textBox.Location = location;
		this.txtPwd.Name = "txtPwd";
		this.txtPwd.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox2 = this.txtPwd;
		size = new System.Drawing.Size(256, 20);
		textBox2.Size = size;
		this.txtPwd.TabIndex = 0;
		System.Windows.Forms.Button button3 = this.btn_Cancel;
		location = new System.Drawing.Point(219, 38);
		button3.Location = location;
		this.btn_Cancel.Name = "btn_Cancel";
		System.Windows.Forms.Button button4 = this.btn_Cancel;
		size = new System.Drawing.Size(63, 23);
		button4.Size = size;
		this.btn_Cancel.TabIndex = 2;
		this.btn_Cancel.Text = "Cancel";
		this.btn_Cancel.UseVisualStyleBackColor = true;
		this.AcceptButton = this.btn_Ok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.CancelButton = this.btn_Cancel;
		size = new System.Drawing.Size(295, 93);
		this.ClientSize = size;
		this.Controls.Add(this.txtPwd);
		this.Controls.Add(this.btn_Cancel);
		this.Controls.Add(this.btn_Ok);
		this.Controls.Add(this.Label1);
		location = new System.Drawing.Point(100, 100);
		this.Location = location;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "uiCtrlLogin";
		this.ShowIcon = false;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Login";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btn_Ok.Name, TextCompare: false) == 0)
			{
				DialogResult = DialogResult.OK;
			}
			else if (Operators.CompareString(button.Name, btn_Cancel.Name, TextCompare: false) == 0)
			{
				Close();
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
