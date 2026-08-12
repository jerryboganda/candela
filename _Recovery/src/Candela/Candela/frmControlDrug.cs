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
public class frmControlDrug : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtDocterName")]
	private TextBox _txtDocterName;

	[AccessedThroughProperty("lblDocterName")]
	private Label _lblDocterName;

	[AccessedThroughProperty("txtCustName")]
	private TextBox _txtCustName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("ImgInfo")]
	private PictureBox _ImgInfo;

	[AccessedThroughProperty("lblMessage")]
	private Label _lblMessage;

	private string CustomerName;

	private string DocterName;

	private string Message;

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

	internal virtual TextBox txtDocterName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDocterName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDocterName = value;
		}
	}

	internal virtual Label lblDocterName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDocterName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDocterName = value;
		}
	}

	internal virtual TextBox txtCustName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustName = value;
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

	internal virtual PictureBox ImgInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImgInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImgInfo = value;
		}
	}

	internal virtual Label lblMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMessage = value;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmControlDrug));
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtDocterName = new System.Windows.Forms.TextBox();
		this.lblDocterName = new System.Windows.Forms.Label();
		this.txtCustName = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.ImgInfo = new System.Windows.Forms.PictureBox();
		this.lblMessage = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ImgInfo).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.txtDocterName);
		this.GroupBox1.Controls.Add(this.lblDocterName);
		this.GroupBox1.Controls.Add(this.txtCustName);
		this.GroupBox1.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(13, 83);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(362, 85);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.TextBox textBox = this.txtDocterName;
		location = new System.Drawing.Point(165, 51);
		textBox.Location = location;
		this.txtDocterName.Name = "txtDocterName";
		System.Windows.Forms.TextBox textBox2 = this.txtDocterName;
		size = new System.Drawing.Size(175, 20);
		textBox2.Size = size;
		this.txtDocterName.TabIndex = 7;
		this.lblDocterName.AutoSize = true;
		System.Windows.Forms.Label label = this.lblDocterName;
		location = new System.Drawing.Point(35, 54);
		label.Location = location;
		this.lblDocterName.Name = "lblDocterName";
		System.Windows.Forms.Label label2 = this.lblDocterName;
		size = new System.Drawing.Size(70, 13);
		label2.Size = size;
		this.lblDocterName.TabIndex = 6;
		this.lblDocterName.Text = "Doctor Name";
		System.Windows.Forms.TextBox textBox3 = this.txtCustName;
		location = new System.Drawing.Point(165, 19);
		textBox3.Location = location;
		this.txtCustName.MaxLength = 50;
		this.txtCustName.Name = "txtCustName";
		System.Windows.Forms.TextBox textBox4 = this.txtCustName;
		size = new System.Drawing.Size(175, 20);
		textBox4.Size = size;
		this.txtCustName.TabIndex = 5;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(35, 19);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(82, 13);
		label4.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "Customer Name";
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnSave;
		location = new System.Drawing.Point(297, 185);
		button.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button2 = this.btnSave;
		size = new System.Drawing.Size(78, 23);
		button2.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Text = "OK";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.PictureBox imgInfo = this.ImgInfo;
		location = new System.Drawing.Point(13, 29);
		imgInfo.Location = location;
		this.ImgInfo.Name = "ImgInfo";
		System.Windows.Forms.PictureBox imgInfo2 = this.ImgInfo;
		size = new System.Drawing.Size(63, 51);
		imgInfo2.Size = size;
		this.ImgInfo.TabIndex = 6;
		this.ImgInfo.TabStop = false;
		System.Windows.Forms.Label label5 = this.lblMessage;
		location = new System.Drawing.Point(54, 43);
		label5.Location = location;
		this.lblMessage.Name = "lblMessage";
		System.Windows.Forms.Label label6 = this.lblMessage;
		size = new System.Drawing.Size(320, 35);
		label6.Size = size;
		this.lblMessage.TabIndex = 7;
		this.lblMessage.Text = "Label2";
		this.AcceptButton = this.btnSave;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		this.CancelButton = this.btnSave;
		size = new System.Drawing.Size(386, 220);
		this.ClientSize = size;
		this.Controls.Add(this.lblMessage);
		this.Controls.Add(this.ImgInfo);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "frmControlDrug";
		this.Text = "Candela";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.ImgInfo).EndInit();
		this.ResumeLayout(false);
	}

	public frmControlDrug(string CustName, string DrName, string Msg)
	{
		base.Load += frmControlDrug_Load;
		__ENCAddToList(this);
		CustomerName = "";
		DocterName = "";
		Message = "";
		InitializeComponent();
		CustomerName = CustName;
		DocterName = DrName;
		Message = Msg;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmControlDrug_Load(object sender, EventArgs e)
	{
		ImgInfo.Image = Image.FromFile(Application.StartupPath + "\\Images\\ErrorIcon.png");
		lblMessage.Text = Message;
		txtDocterName.Text = DocterName;
		txtCustName.Text = CustomerName;
		if (Operators.CompareString(CustomerName, "", TextCompare: false) == 0)
		{
			txtCustName.Focus();
			ActiveControl = txtCustName;
		}
		else
		{
			txtDocterName.Focus();
			ActiveControl = txtDocterName;
		}
	}
}
