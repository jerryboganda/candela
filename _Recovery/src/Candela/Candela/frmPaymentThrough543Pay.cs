using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPaymentThrough543Pay : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpMain")]
	private GroupBox _grpMain;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rdoReversePayment")]
	private RadioButton _rdoReversePayment;

	[AccessedThroughProperty("rdoQueryCustPay")]
	private RadioButton _rdoQueryCustPay;

	[AccessedThroughProperty("rdoProcessCustPay")]
	private RadioButton _rdoProcessCustPay;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtReqVal")]
	private RichTextBox _txtReqVal;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("txtPaymentID")]
	private TextBox _txtPaymentID;

	[AccessedThroughProperty("txtRespCode")]
	private TextBox _txtRespCode;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtRespMsg")]
	private TextBox _txtRespMsg;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("txtAmount")]
	private RichTextBox _txtAmount;

	public string RefNum;

	private string _ResponseCode;

	private string _ResponseMessage;

	private string _PaymentID;

	private decimal _TransAmount;

	private string _RefNo;

	private bool _isAllowReversePayment;

	private string _ReturnPaymentID;

	private string _mobileNum;

	[SpecialName]
	private StaticLocalInitFlag _0024STATIC_0024GetRandomString_0024202EE8_0024rnd_0024Init;

	[SpecialName]
	private Random _0024STATIC_0024GetRandomString_0024202EE8_0024rnd;

	internal virtual GroupBox grpMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMain = value;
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
			EventHandler value2 = btnCancel_Click;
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

	internal virtual RadioButton rdoReversePayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoReversePayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoQueryCustPay_CheckedChanged;
			if (_rdoReversePayment != null)
			{
				_rdoReversePayment.CheckedChanged -= value2;
			}
			_rdoReversePayment = value;
			if (_rdoReversePayment != null)
			{
				_rdoReversePayment.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoQueryCustPay
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoQueryCustPay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoQueryCustPay_CheckedChanged;
			EventHandler value3 = rdoQueryCustPay_CheckedChanged;
			if (_rdoQueryCustPay != null)
			{
				_rdoQueryCustPay.CheckedChanged -= value2;
				_rdoQueryCustPay.CheckedChanged -= value3;
			}
			_rdoQueryCustPay = value;
			if (_rdoQueryCustPay != null)
			{
				_rdoQueryCustPay.CheckedChanged += value2;
				_rdoQueryCustPay.CheckedChanged += value3;
			}
		}
	}

	internal virtual RadioButton rdoProcessCustPay
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoProcessCustPay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoProcessCustPay = value;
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

	internal virtual RichTextBox txtReqVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReqVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReqVal = value;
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
			EventHandler value2 = Button1_Click;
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

	internal virtual TextBox txtPaymentID
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPaymentID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPaymentID = value;
		}
	}

	internal virtual TextBox txtRespCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRespCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRespCode = value;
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

	internal virtual TextBox txtRespMsg
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRespMsg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRespMsg = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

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

	internal virtual RichTextBox txtAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAmount = value;
		}
	}

	public string ResponseCode
	{
		get
		{
			return _ResponseCode;
		}
		set
		{
			_ResponseCode = value;
		}
	}

	public string ResponseMessage
	{
		get
		{
			return _ResponseMessage;
		}
		set
		{
			_ResponseMessage = value;
		}
	}

	public string PaymentID
	{
		get
		{
			return _PaymentID;
		}
		set
		{
			_PaymentID = value;
		}
	}

	public decimal TransAmount
	{
		get
		{
			return _TransAmount;
		}
		set
		{
			_TransAmount = value;
		}
	}

	public string RefNo
	{
		get
		{
			return _RefNo;
		}
		set
		{
			_RefNo = value;
		}
	}

	public bool isAllowReversePayment
	{
		get
		{
			return _isAllowReversePayment;
		}
		set
		{
			_isAllowReversePayment = value;
		}
	}

	public string ReturnPaymentID
	{
		get
		{
			return _ReturnPaymentID;
		}
		set
		{
			_ReturnPaymentID = value;
		}
	}

	public string mobileNum
	{
		get
		{
			return _mobileNum;
		}
		set
		{
			_mobileNum = value;
		}
	}

	[DebuggerNonUserCode]
	public frmPaymentThrough543Pay()
	{
		base.Load += frmPaymentThrough543Pay_Load;
		__ENCAddToList(this);
		_0024STATIC_0024GetRandomString_0024202EE8_0024rnd_0024Init = new StaticLocalInitFlag();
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
		this.grpMain = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtAmount = new System.Windows.Forms.RichTextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.txtRespMsg = new System.Windows.Forms.TextBox();
		this.txtPaymentID = new System.Windows.Forms.TextBox();
		this.txtRespCode = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtReqVal = new System.Windows.Forms.RichTextBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rdoReversePayment = new System.Windows.Forms.RadioButton();
		this.rdoQueryCustPay = new System.Windows.Forms.RadioButton();
		this.rdoProcessCustPay = new System.Windows.Forms.RadioButton();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.grpMain.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.grpMain.Controls.Add(this.GroupBox5);
		this.grpMain.Controls.Add(this.GroupBox3);
		this.grpMain.Controls.Add(this.GroupBox2);
		this.grpMain.Controls.Add(this.Button1);
		this.grpMain.Controls.Add(this.GroupBox1);
		this.grpMain.Controls.Add(this.btnCancel);
		this.grpMain.Controls.Add(this.btnSave);
		System.Windows.Forms.GroupBox groupBox = this.grpMain;
		System.Drawing.Point location = new System.Drawing.Point(2, 4);
		groupBox.Location = location;
		this.grpMain.Name = "grpMain";
		System.Windows.Forms.GroupBox groupBox2 = this.grpMain;
		System.Drawing.Size size = new System.Drawing.Size(511, 452);
		groupBox2.Size = size;
		this.grpMain.TabIndex = 8;
		this.grpMain.TabStop = false;
		this.GroupBox5.Controls.Add(this.txtAmount);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(107, 10);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(299, 56);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 14;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Amount";
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 16f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RichTextBox richTextBox = this.txtAmount;
		location = new System.Drawing.Point(7, 15);
		richTextBox.Location = location;
		this.txtAmount.Name = "txtAmount";
		this.txtAmount.ReadOnly = true;
		this.txtAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.RichTextBox richTextBox2 = this.txtAmount;
		size = new System.Drawing.Size(285, 33);
		richTextBox2.Size = size;
		this.txtAmount.TabIndex = 10;
		this.txtAmount.Text = "";
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.txtPaymentID);
		this.GroupBox3.Controls.Add(this.txtRespCode);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(6, 245);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(499, 147);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 12;
		this.GroupBox3.TabStop = false;
		this.GroupBox4.Controls.Add(this.txtRespMsg);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(7, 68);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(486, 73);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 6;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Response Message";
		this.txtRespMsg.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtRespMsg;
		location = new System.Drawing.Point(6, 16);
		textBox.Location = location;
		this.txtRespMsg.Multiline = true;
		this.txtRespMsg.Name = "txtRespMsg";
		System.Windows.Forms.TextBox textBox2 = this.txtRespMsg;
		size = new System.Drawing.Size(474, 54);
		textBox2.Size = size;
		this.txtRespMsg.TabIndex = 4;
		this.txtPaymentID.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtPaymentID;
		location = new System.Drawing.Point(92, 42);
		textBox3.Location = location;
		this.txtPaymentID.Name = "txtPaymentID";
		System.Windows.Forms.TextBox textBox4 = this.txtPaymentID;
		size = new System.Drawing.Size(401, 20);
		textBox4.Size = size;
		this.txtPaymentID.TabIndex = 3;
		this.txtRespCode.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtRespCode;
		location = new System.Drawing.Point(92, 16);
		textBox5.Location = location;
		this.txtRespCode.Name = "txtRespCode";
		System.Windows.Forms.TextBox textBox6 = this.txtRespCode;
		size = new System.Drawing.Size(401, 20);
		textBox6.Size = size;
		this.txtRespCode.TabIndex = 2;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(5, 45);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(62, 13);
		label2.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Payment ID";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(6, 18);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(83, 13);
		label4.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Response Code";
		this.GroupBox2.Controls.Add(this.txtReqVal);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(8, 112);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(498, 75);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 11;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Enter Mobile Number";
		this.txtReqVal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RichTextBox richTextBox3 = this.txtReqVal;
		location = new System.Drawing.Point(3, 19);
		richTextBox3.Location = location;
		this.txtReqVal.Name = "txtReqVal";
		System.Windows.Forms.RichTextBox richTextBox4 = this.txtReqVal;
		size = new System.Drawing.Size(490, 50);
		richTextBox4.Size = size;
		this.txtReqVal.TabIndex = 9;
		this.txtReqVal.Text = "";
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(114, 193);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(285, 51);
		button2.Size = size;
		this.Button1.TabIndex = 10;
		this.Button1.Text = "Send Request";
		this.Button1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.rdoReversePayment);
		this.GroupBox1.Controls.Add(this.rdoQueryCustPay);
		this.GroupBox1.Controls.Add(this.rdoProcessCustPay);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(7, 67);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(498, 42);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.rdoReversePayment.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoReversePayment;
		location = new System.Drawing.Point(343, 15);
		radioButton.Location = location;
		this.rdoReversePayment.Name = "rdoReversePayment";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoReversePayment;
		size = new System.Drawing.Size(156, 17);
		radioButton2.Size = size;
		this.rdoReversePayment.TabIndex = 2;
		this.rdoReversePayment.Text = "Reverse Customer Payment";
		this.rdoReversePayment.UseVisualStyleBackColor = true;
		this.rdoQueryCustPay.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoQueryCustPay;
		location = new System.Drawing.Point(177, 15);
		radioButton3.Location = location;
		this.rdoQueryCustPay.Name = "rdoQueryCustPay";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoQueryCustPay;
		size = new System.Drawing.Size(144, 17);
		radioButton4.Size = size;
		this.rdoQueryCustPay.TabIndex = 1;
		this.rdoQueryCustPay.Text = "Query Customer Payment";
		this.rdoQueryCustPay.UseVisualStyleBackColor = true;
		this.rdoProcessCustPay.AutoSize = true;
		this.rdoProcessCustPay.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoProcessCustPay;
		location = new System.Drawing.Point(7, 15);
		radioButton5.Location = location;
		this.rdoProcessCustPay.Name = "rdoProcessCustPay";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoProcessCustPay;
		size = new System.Drawing.Size(154, 17);
		radioButton6.Size = size;
		this.rdoProcessCustPay.TabIndex = 0;
		this.rdoProcessCustPay.TabStop = true;
		this.rdoProcessCustPay.Text = "Process Customer Payment";
		this.rdoProcessCustPay.UseVisualStyleBackColor = true;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(453, 396);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 7;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(399, 396);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 6;
		this.btnSave.Tag = "HideText";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(515, 460);
		this.ClientSize = size;
		this.Controls.Add(this.grpMain);
		this.Name = "frmPaymentThrough543Pay";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "543Pay";
		this.grpMain.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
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
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (rdoProcessCustPay.Checked)
			{
				if (Operators.CompareString(txtReqVal.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidMobileNum"));
					result = false;
					return result;
				}
			}
			else if (rdoQueryCustPay.Checked && Operators.CompareString(txtReqVal.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidRefernceNum"));
				result = false;
				return result;
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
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
			txtRespCode.Text = string.Empty;
			txtRespMsg.Text = string.Empty;
			txtPaymentID.Text = string.Empty;
			txtReqVal.Text = string.Empty;
			RefNum = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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

	private void frmPaymentThrough543Pay_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			txtAmount.Text = Conversions.ToString(TransAmount);
			ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
			ReSetControls();
			ApplyFormStyle();
			if (!isAllowReversePayment)
			{
				rdoReversePayment.Checked = false;
				rdoReversePayment.Enabled = false;
				return;
			}
			rdoProcessCustPay.Checked = false;
			rdoQueryCustPay.Checked = false;
			rdoProcessCustPay.Enabled = false;
			rdoQueryCustPay.Enabled = false;
			rdoReversePayment.Enabled = true;
			rdoReversePayment.Checked = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyFormStyle()
	{
		try
		{
			Font font = new Font("Sans Serif", 15f, FontStyle.Regular);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.ShowProgressBar("Processing request.....");
		Stream stream = default(Stream);
		WebResponse response = default(WebResponse);
		StreamReader streamReader = default(StreamReader);
		try
		{
			bool flag = true;
			string text = string.Empty;
			if (!IsValidate())
			{
				return;
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("543PayUName");
			string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("543PayPass");
			string systemConfigurationValue3 = global::Utility.Utility.GetSystemConfigurationValue("543PayURL");
			if (rdoProcessCustPay.Checked)
			{
				DataRow dataRow = new DALReports().ReturnDataRow("select computer_ID from tblComputerlist where POS_code=" + ModUtlVariables.gObjUserInfo.POSCode + "");
				string text2 = DateTime.Now.ToString("dd/MM/yy/hh/ss/mm").Replace("/", "");
				string randomString = GetRandomString(text2 + dataRow[0].ToString(), 10);
				string refNum = randomString.ToString();
				RefNum = refNum;
			}
			string s = default(string);
			if (rdoProcessCustPay.Checked)
			{
				s = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>  <soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:kon=\"http://konik.cgrate.com\">  <soapenv:Header>  <wsse:Security soapenv:mustUnderstand=\"1\" xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\">  <wsse:UsernameToken wsu:Id=\"UsernameToken-1\" xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\">  <wsse:Username>" + systemConfigurationValue + "</wsse:Username>  <wsse:Password Type=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\">" + systemConfigurationValue2 + "</wsse:Password>  </wsse:UsernameToken>  </wsse:Security>  </soapenv:Header>  <soapenv:Body>  <kon:processCustomerPayment><transactionAmount>" + Conversions.ToString(TransAmount) + "</transactionAmount><customerMobile>" + txtReqVal.Text + "</customerMobile> <paymentReference>" + RefNum + "</paymentReference>  </kon:processCustomerPayment>  </soapenv:Body>  </soapenv:Envelope> ";
			}
			else if (rdoQueryCustPay.Checked)
			{
				s = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>  <soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:kon=\"http://konik.cgrate.com\">  <soapenv:Header>  <wsse:Security soapenv:mustUnderstand=\"1\" xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\">  <wsse:UsernameToken wsu:Id=\"UsernameToken-1\" xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\">  <wsse:Username>" + systemConfigurationValue + "</wsse:Username>  <wsse:Password Type=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\">" + systemConfigurationValue2 + "</wsse:Password>  </wsse:UsernameToken>  </wsse:Security>  </soapenv:Header>  <soapenv:Body>  <kon:queryCustomerPayment><paymentReference>" + RefNum + "</paymentReference>  </kon:queryCustomerPayment>  </soapenv:Body>  </soapenv:Envelope> ";
			}
			else if (rdoReversePayment.Checked)
			{
				s = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>  <soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:kon=\"http://konik.cgrate.com\">  <soapenv:Header> <wsse:Security soapenv:mustUnderstand=\"1\" xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wsswssecurity-secext-1.0.xsd\">  <wsse:UsernameToken wsu:Id=\"UsernameToken-1\" xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wsswssecurity-utility-1.0.xsd\">  <wsse:Username>" + systemConfigurationValue + "</wsse:Username>  <wsse:Password Type=\"http://docs.oasisopen.org/wss/2004/01/oasis-200401-wss-username-token-profile1.0#PasswordText\">" + systemConfigurationValue2 + "</wsse:Password>  </wsse:UsernameToken>  </wsse:Security>  </soapenv:Header>  <soapenv:Body>  <kon:reverseCustomerPayment>  <paymentID>" + ReturnPaymentID + "</paymentID>  </kon:reverseCustomerPayment>  </soapenv:Body>  </soapenv:Envelope> ";
			}
			string text3 = "<soapenv:Header>";
			text3 += "<wsse:Security xmlns:wsse=\"http://docs.oasisopen.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\"soapenv:mustUnderstand=\"1\">";
			text3 += "    <wsse:UsernameToken xmlns:wsu=\"http://docs.oasisopen.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\"wsu:Id=\"UsernameToken-1\">";
			text3 = text3 + "       <wsse:Username>" + systemConfigurationValue + "</wsse:Username>";
			text3 = text3 + "       <wsse:Password Type=\"http://docs.oasisopen.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\">" + systemConfigurationValue2 + "</wsse:Password>";
			text3 += "    </wsse:UsernameToken>";
			text3 += " </wsse:Security>";
			text3 += "</soapenv:Header>";
			try
			{
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				WebRequest webRequest;
				try
				{
					webRequest = WebRequest.Create(systemConfigurationValue3);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw new Exception("Invalid configuration for 543Pay integration.");
				}
				webRequest.Headers.Add("SOAPAction", text3);
				webRequest.ContentType = "text/xml; charset=utf-8";
				webRequest.ContentLength = bytes.Length;
				webRequest.Method = "POST";
				stream = webRequest.GetRequestStream();
				stream.Write(bytes, 0, bytes.Length);
				stream.Close();
				response = webRequest.GetResponse();
				stream = response.GetResponseStream();
				streamReader = new StreamReader(stream);
				string text4 = streamReader.ReadToEnd();
				object instance = XElement.Parse(text4);
				IEnumerable<XElement> source = (IEnumerable<XElement>)NewLateBinding.LateGet(instance, null, "Descendants", new object[1] { "responseCode" }, null, null, null);
				IEnumerable<XElement> source2 = (IEnumerable<XElement>)NewLateBinding.LateGet(instance, null, "Descendants", new object[1] { "responseMessage" }, null, null, null);
				IEnumerable<XElement> source3 = (IEnumerable<XElement>)NewLateBinding.LateGet(instance, null, "Descendants", new object[1] { "paymentID" }, null, null, null);
				IEnumerable<XElement> enumerable = (IEnumerable<XElement>)NewLateBinding.LateGet(instance, null, "Descendants", new object[0], null, null, null);
				if (Operators.CompareString(Candela.My.InternalXmlHelper.get_Value(source), "0", TextCompare: false) == 0)
				{
					text += "value = 0";
					int num;
					foreach (XElement item in enumerable)
					{
						if (item.Name == "purchaseId")
						{
							num = Conversions.ToInteger(item.Value);
						}
						else if (item.Name == "voucherPinNumber")
						{
							string value = item.Value;
						}
					}
					text = "value = 0 and temp pins not saved";
					num = Conversions.ToInteger(Candela.My.InternalXmlHelper.get_Value(source));
					txtRespCode.Text = Candela.My.InternalXmlHelper.get_Value(source);
					txtRespMsg.Text = Candela.My.InternalXmlHelper.get_Value(source2);
					txtPaymentID.Text = Candela.My.InternalXmlHelper.get_Value(source3);
					text = "value = 0 and temp pins saved.";
					ModUtlGlobalFunctions.EndProgressBar();
				}
				else
				{
					text = "value <> 1";
					int num;
					foreach (XElement item2 in enumerable)
					{
						if (item2.Name == "purchaseId")
						{
							num = Conversions.ToInteger(item2.Value);
						}
						else if (item2.Name == "voucherPinNumber")
						{
							string value = item2.Value;
						}
					}
					text = "value <> 1 and temp pins not saved.";
					num = Conversions.ToInteger(Candela.My.InternalXmlHelper.get_Value(source));
					text = "value <> 1 and temp pins saved.";
					txtRespCode.Text = Candela.My.InternalXmlHelper.get_Value(source);
					txtRespMsg.Text = Candela.My.InternalXmlHelper.get_Value(source2);
					txtPaymentID.Text = Candela.My.InternalXmlHelper.get_Value(source3);
					stream.Close();
					streamReader.Close();
					response.Close();
					ModUtlGlobalFunctions.EndProgressBar();
				}
				stream.Close();
				streamReader.Close();
				response.Close();
				ModUtlGlobalFunctions.EndProgressBar();
				if (Operators.CompareString(txtRespCode.Text, "0", TextCompare: false) == 0)
				{
					btnSave.PerformClick();
				}
			}
			catch (WebException ex3)
			{
				ProjectData.SetProjectError(ex3);
				WebException ex4 = ex3;
				ModUtlGlobalFunctions.EndProgressBar();
				throw new WebException(ex4.Message + "\r\n\r\n" + text);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.EndProgressBar();
				throw new Exception(ex6.Message + "\r\n\r\n" + text);
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			try
			{
				stream.Close();
				streamReader.Close();
				response.Close();
				ModUtlGlobalFunctions.EndProgressBar();
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ProjectData.ClearProjectError();
			}
		}
	}

	public string GetRandomString(string str, int length)
	{
		StringBuilder stringBuilder = new StringBuilder(length);
		bool lockTaken = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024GetRandomString_0024202EE8_0024rnd_0024Init, ref lockTaken);
			if (_0024STATIC_0024GetRandomString_0024202EE8_0024rnd_0024Init.State == 0)
			{
				_0024STATIC_0024GetRandomString_0024202EE8_0024rnd_0024Init.State = 2;
				_0024STATIC_0024GetRandomString_0024202EE8_0024rnd = new Random(Convert.ToInt32(DateTime.Now.Ticks & 0x7FFFFFFF));
			}
			else if (_0024STATIC_0024GetRandomString_0024202EE8_0024rnd_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024GetRandomString_0024202EE8_0024rnd_0024Init.State = 1;
			if (lockTaken)
			{
				Monitor.Exit(_0024STATIC_0024GetRandomString_0024202EE8_0024rnd_0024Init);
			}
		}
		string value = string.Empty;
		while (stringBuilder.Length < length)
		{
			string text = str.Substring(_0024STATIC_0024GetRandomString_0024202EE8_0024rnd.Next(0, str.Length), 1);
			if (!text.Equals(value))
			{
				stringBuilder.Append(text);
				value = text;
			}
		}
		return stringBuilder.ToString();
	}

	private void rdoQueryCustPay_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoQueryCustPay.Checked)
			{
				GroupBox2.Text = "Reference No.";
				txtReqVal.Text = RefNum;
				txtReqVal.Enabled = false;
			}
			else if (rdoProcessCustPay.Checked)
			{
				GroupBox2.Text = "Enter Mobile Number";
				txtReqVal.Text = "";
				txtReqVal.Enabled = true;
			}
			else if (rdoReversePayment.Checked)
			{
				GroupBox2.Text = "Payment ID";
				txtReqVal.Text = ReturnPaymentID;
				txtReqVal.Enabled = false;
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtRespCode.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPerformTransaction"));
				return;
			}
			if (Conversions.ToDouble(txtRespCode.Text) != 0.0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPerformValidTransaction"));
				return;
			}
			ResponseCode = txtRespCode.Text;
			PaymentID = txtPaymentID.Text;
			ResponseMessage = txtRespMsg.Text;
			RefNo = RefNum;
			mobileNum = txtReqVal.Text;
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

	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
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
