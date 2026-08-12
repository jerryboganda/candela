using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using JsonFx.Json;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmMobilePayment : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpFetchData")]
	private GroupBox _grpFetchData;

	[AccessedThroughProperty("rdoFetchManual")]
	private RadioButton _rdoFetchManual;

	[AccessedThroughProperty("rdoTransactionId")]
	private RadioButton _rdoTransactionId;

	[AccessedThroughProperty("rdoFetchLastTransaction")]
	private RadioButton _rdoFetchLastTransaction;

	[AccessedThroughProperty("btnFetchTransaction")]
	private Button _btnFetchTransaction;

	[AccessedThroughProperty("grpPaymentInformation")]
	private GroupBox _grpPaymentInformation;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("grpMain")]
	private GroupBox _grpMain;

	[AccessedThroughProperty("txtFetchId")]
	private RichTextBox _txtFetchId;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("lblTrxStatus")]
	private Label _lblTrxStatus;

	[AccessedThroughProperty("lblTrxTime")]
	private Label _lblTrxTime;

	[AccessedThroughProperty("lblTrxDate")]
	private Label _lblTrxDate;

	[AccessedThroughProperty("lbltrxAmount")]
	private Label _lbltrxAmount;

	[AccessedThroughProperty("lblTrxId")]
	private Label _lblTrxId;

	[AccessedThroughProperty("txtTransactionAmount")]
	private TextBox _txtTransactionAmount;

	[AccessedThroughProperty("txtTrxTime")]
	private TextBox _txtTrxTime;

	[AccessedThroughProperty("txtTransactionDate")]
	private TextBox _txtTransactionDate;

	[AccessedThroughProperty("txtTransactionId")]
	private TextBox _txtTransactionId;

	[AccessedThroughProperty("txtStatus")]
	private TextBox _txtStatus;

	private string _MerchantId;

	private string _TransactionId;

	private bool _IsManual;

	private string _Passcode;

	internal virtual GroupBox grpFetchData
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpFetchData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpFetchData = value;
		}
	}

	internal virtual RadioButton rdoFetchManual
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoFetchManual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoFetchManual = value;
		}
	}

	internal virtual RadioButton rdoTransactionId
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoTransactionId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoTransactionId = value;
		}
	}

	internal virtual RadioButton rdoFetchLastTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoFetchLastTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoFetchLastTransaction = value;
		}
	}

	internal virtual Button btnFetchTransaction
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFetchTransaction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFetchTransaction_Click;
			if (_btnFetchTransaction != null)
			{
				_btnFetchTransaction.Click -= value2;
			}
			_btnFetchTransaction = value;
			if (_btnFetchTransaction != null)
			{
				_btnFetchTransaction.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpPaymentInformation
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpPaymentInformation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpPaymentInformation = value;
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

	internal virtual RichTextBox txtFetchId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFetchId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtFetchId = value;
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

	internal virtual Label lblTrxStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTrxStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTrxStatus = value;
		}
	}

	internal virtual Label lblTrxTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTrxTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTrxTime = value;
		}
	}

	internal virtual Label lblTrxDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTrxDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTrxDate = value;
		}
	}

	internal virtual Label lbltrxAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lbltrxAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lbltrxAmount = value;
		}
	}

	internal virtual Label lblTrxId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTrxId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTrxId = value;
		}
	}

	internal virtual TextBox txtTransactionAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransactionAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransactionAmount = value;
		}
	}

	internal virtual TextBox txtTrxTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTrxTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTrxTime = value;
		}
	}

	internal virtual TextBox txtTransactionDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransactionDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransactionDate = value;
		}
	}

	internal virtual TextBox txtTransactionId
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransactionId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransactionId = value;
		}
	}

	internal virtual TextBox txtStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtStatus = value;
		}
	}

	public string MerchantId
	{
		get
		{
			return _MerchantId;
		}
		set
		{
			_MerchantId = value;
		}
	}

	public string TransactionId
	{
		get
		{
			return _TransactionId;
		}
		set
		{
			_TransactionId = value;
		}
	}

	public bool IsManual
	{
		get
		{
			return _IsManual;
		}
		set
		{
			_IsManual = value;
		}
	}

	public string Passcode
	{
		get
		{
			return _Passcode;
		}
		set
		{
			_Passcode = value;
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
		this.grpFetchData = new System.Windows.Forms.GroupBox();
		this.txtFetchId = new System.Windows.Forms.RichTextBox();
		this.rdoFetchManual = new System.Windows.Forms.RadioButton();
		this.rdoTransactionId = new System.Windows.Forms.RadioButton();
		this.rdoFetchLastTransaction = new System.Windows.Forms.RadioButton();
		this.btnFetchTransaction = new System.Windows.Forms.Button();
		this.grpPaymentInformation = new System.Windows.Forms.GroupBox();
		this.txtStatus = new System.Windows.Forms.TextBox();
		this.txtTrxTime = new System.Windows.Forms.TextBox();
		this.txtTransactionDate = new System.Windows.Forms.TextBox();
		this.txtTransactionId = new System.Windows.Forms.TextBox();
		this.txtTransactionAmount = new System.Windows.Forms.TextBox();
		this.lblTrxStatus = new System.Windows.Forms.Label();
		this.lblTrxTime = new System.Windows.Forms.Label();
		this.lblTrxDate = new System.Windows.Forms.Label();
		this.lbltrxAmount = new System.Windows.Forms.Label();
		this.lblTrxId = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.grpMain = new System.Windows.Forms.GroupBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.grpFetchData.SuspendLayout();
		this.grpPaymentInformation.SuspendLayout();
		this.grpMain.SuspendLayout();
		this.SuspendLayout();
		this.grpFetchData.Controls.Add(this.txtFetchId);
		this.grpFetchData.Controls.Add(this.rdoFetchManual);
		this.grpFetchData.Controls.Add(this.rdoTransactionId);
		this.grpFetchData.Controls.Add(this.rdoFetchLastTransaction);
		System.Windows.Forms.GroupBox groupBox = this.grpFetchData;
		System.Drawing.Point location = new System.Drawing.Point(6, 10);
		groupBox.Location = location;
		this.grpFetchData.Name = "grpFetchData";
		System.Windows.Forms.GroupBox groupBox2 = this.grpFetchData;
		System.Drawing.Size size = new System.Drawing.Size(499, 80);
		groupBox2.Size = size;
		this.grpFetchData.TabIndex = 0;
		this.grpFetchData.TabStop = false;
		this.txtFetchId.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RichTextBox richTextBox = this.txtFetchId;
		location = new System.Drawing.Point(170, 45);
		richTextBox.Location = location;
		this.txtFetchId.MaxLength = 18;
		this.txtFetchId.Multiline = false;
		this.txtFetchId.Name = "txtFetchId";
		System.Windows.Forms.RichTextBox richTextBox2 = this.txtFetchId;
		size = new System.Drawing.Size(183, 29);
		richTextBox2.Size = size;
		this.txtFetchId.TabIndex = 11;
		this.txtFetchId.Text = "";
		this.rdoFetchManual.AutoSize = true;
		this.rdoFetchManual.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton = this.rdoFetchManual;
		location = new System.Drawing.Point(371, 20);
		radioButton.Location = location;
		this.rdoFetchManual.Name = "rdoFetchManual";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoFetchManual;
		size = new System.Drawing.Size(125, 20);
		radioButton2.Size = size;
		this.rdoFetchManual.TabIndex = 2;
		this.rdoFetchManual.TabStop = true;
		this.rdoFetchManual.Text = "Manual Override";
		this.rdoFetchManual.UseVisualStyleBackColor = true;
		this.rdoTransactionId.AutoSize = true;
		this.rdoTransactionId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton3 = this.rdoTransactionId;
		location = new System.Drawing.Point(169, 20);
		radioButton3.Location = location;
		this.rdoTransactionId.Name = "rdoTransactionId";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoTransactionId;
		size = new System.Drawing.Size(202, 20);
		radioButton4.Size = size;
		this.rdoTransactionId.TabIndex = 1;
		this.rdoTransactionId.TabStop = true;
		this.rdoTransactionId.Text = "Fetch Through Transaction ID";
		this.rdoTransactionId.UseVisualStyleBackColor = true;
		this.rdoFetchLastTransaction.AutoSize = true;
		this.rdoFetchLastTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton5 = this.rdoFetchLastTransaction;
		location = new System.Drawing.Point(6, 19);
		radioButton5.Location = location;
		this.rdoFetchLastTransaction.Name = "rdoFetchLastTransaction";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoFetchLastTransaction;
		size = new System.Drawing.Size(161, 20);
		radioButton6.Size = size;
		this.rdoFetchLastTransaction.TabIndex = 0;
		this.rdoFetchLastTransaction.TabStop = true;
		this.rdoFetchLastTransaction.Text = "Fetch Last Transaction";
		this.rdoFetchLastTransaction.UseVisualStyleBackColor = true;
		this.btnFetchTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnFetchTransaction;
		location = new System.Drawing.Point(35, 96);
		button.Location = location;
		this.btnFetchTransaction.Name = "btnFetchTransaction";
		System.Windows.Forms.Button button2 = this.btnFetchTransaction;
		size = new System.Drawing.Size(441, 43);
		button2.Size = size;
		this.btnFetchTransaction.TabIndex = 1;
		this.btnFetchTransaction.Text = "Fetch Transaction Data";
		this.btnFetchTransaction.UseVisualStyleBackColor = true;
		this.grpPaymentInformation.Controls.Add(this.txtStatus);
		this.grpPaymentInformation.Controls.Add(this.txtTrxTime);
		this.grpPaymentInformation.Controls.Add(this.txtTransactionDate);
		this.grpPaymentInformation.Controls.Add(this.txtTransactionId);
		this.grpPaymentInformation.Controls.Add(this.txtTransactionAmount);
		this.grpPaymentInformation.Controls.Add(this.lblTrxStatus);
		this.grpPaymentInformation.Controls.Add(this.lblTrxTime);
		this.grpPaymentInformation.Controls.Add(this.lblTrxDate);
		this.grpPaymentInformation.Controls.Add(this.lbltrxAmount);
		this.grpPaymentInformation.Controls.Add(this.lblTrxId);
		System.Windows.Forms.GroupBox groupBox3 = this.grpPaymentInformation;
		location = new System.Drawing.Point(6, 145);
		groupBox3.Location = location;
		this.grpPaymentInformation.Name = "grpPaymentInformation";
		System.Windows.Forms.GroupBox groupBox4 = this.grpPaymentInformation;
		size = new System.Drawing.Size(496, 196);
		groupBox4.Size = size;
		this.grpPaymentInformation.TabIndex = 5;
		this.grpPaymentInformation.TabStop = false;
		this.txtStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtStatus;
		location = new System.Drawing.Point(243, 163);
		textBox.Location = location;
		this.txtStatus.Name = "txtStatus";
		System.Windows.Forms.TextBox textBox2 = this.txtStatus;
		size = new System.Drawing.Size(243, 30);
		textBox2.Size = size;
		this.txtStatus.TabIndex = 23;
		this.txtStatus.Tag = "ReadOnly";
		this.txtTrxTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtTrxTime;
		location = new System.Drawing.Point(243, 130);
		textBox3.Location = location;
		this.txtTrxTime.Name = "txtTrxTime";
		System.Windows.Forms.TextBox textBox4 = this.txtTrxTime;
		size = new System.Drawing.Size(243, 30);
		textBox4.Size = size;
		this.txtTrxTime.TabIndex = 21;
		this.txtTrxTime.Tag = "ReadOnly";
		this.txtTransactionDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtTransactionDate;
		location = new System.Drawing.Point(243, 97);
		textBox5.Location = location;
		this.txtTransactionDate.Name = "txtTransactionDate";
		System.Windows.Forms.TextBox textBox6 = this.txtTransactionDate;
		size = new System.Drawing.Size(243, 30);
		textBox6.Size = size;
		this.txtTransactionDate.TabIndex = 20;
		this.txtTransactionDate.Tag = "ReadOnly";
		this.txtTransactionId.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtTransactionId;
		location = new System.Drawing.Point(243, 12);
		textBox7.Location = location;
		this.txtTransactionId.Name = "txtTransactionId";
		System.Windows.Forms.TextBox textBox8 = this.txtTransactionId;
		size = new System.Drawing.Size(243, 30);
		textBox8.Size = size;
		this.txtTransactionId.TabIndex = 19;
		this.txtTransactionId.Tag = "ReadOnly";
		this.txtTransactionAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 26f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtTransactionAmount;
		location = new System.Drawing.Point(243, 46);
		textBox9.Location = location;
		this.txtTransactionAmount.Name = "txtTransactionAmount";
		System.Windows.Forms.TextBox textBox10 = this.txtTransactionAmount;
		size = new System.Drawing.Size(243, 47);
		textBox10.Size = size;
		this.txtTransactionAmount.TabIndex = 18;
		this.txtTransactionAmount.Tag = "ReadOnly";
		this.txtTransactionAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblTrxStatus.AutoSize = true;
		this.lblTrxStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblTrxStatus;
		location = new System.Drawing.Point(9, 168);
		label.Location = location;
		this.lblTrxStatus.Name = "lblTrxStatus";
		System.Windows.Forms.Label label2 = this.lblTrxStatus;
		size = new System.Drawing.Size(68, 25);
		label2.Size = size;
		this.lblTrxStatus.TabIndex = 17;
		this.lblTrxStatus.Text = "Status";
		this.lblTrxTime.AutoSize = true;
		this.lblTrxTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblTrxTime;
		location = new System.Drawing.Point(9, 135);
		label3.Location = location;
		this.lblTrxTime.Name = "lblTrxTime";
		System.Windows.Forms.Label label4 = this.lblTrxTime;
		size = new System.Drawing.Size(56, 25);
		label4.Size = size;
		this.lblTrxTime.TabIndex = 16;
		this.lblTrxTime.Text = "Time";
		this.lblTrxDate.AutoSize = true;
		this.lblTrxDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblTrxDate;
		location = new System.Drawing.Point(9, 102);
		label5.Location = location;
		this.lblTrxDate.Name = "lblTrxDate";
		System.Windows.Forms.Label label6 = this.lblTrxDate;
		size = new System.Drawing.Size(53, 25);
		label6.Size = size;
		this.lblTrxDate.TabIndex = 15;
		this.lblTrxDate.Text = "Date";
		this.lbltrxAmount.AutoSize = true;
		this.lbltrxAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lbltrxAmount;
		location = new System.Drawing.Point(9, 61);
		label7.Location = location;
		this.lbltrxAmount.Name = "lbltrxAmount";
		System.Windows.Forms.Label label8 = this.lbltrxAmount;
		size = new System.Drawing.Size(80, 25);
		label8.Size = size;
		this.lbltrxAmount.TabIndex = 14;
		this.lbltrxAmount.Text = "Amount";
		this.lblTrxId.AutoSize = true;
		this.lblTrxId.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.lblTrxId;
		location = new System.Drawing.Point(9, 17);
		label9.Location = location;
		this.lblTrxId.Name = "lblTrxId";
		System.Windows.Forms.Label label10 = this.lblTrxId;
		size = new System.Drawing.Size(139, 25);
		label10.Size = size;
		this.lblTrxId.TabIndex = 13;
		this.lblTrxId.Text = "Transaction ID";
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(399, 348);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 6;
		this.btnSave.Tag = "HideText";
		this.btnSave.UseVisualStyleBackColor = true;
		this.grpMain.Controls.Add(this.btnCancel);
		this.grpMain.Controls.Add(this.grpFetchData);
		this.grpMain.Controls.Add(this.btnSave);
		this.grpMain.Controls.Add(this.btnFetchTransaction);
		this.grpMain.Controls.Add(this.grpPaymentInformation);
		System.Windows.Forms.GroupBox groupBox5 = this.grpMain;
		location = new System.Drawing.Point(2, 2);
		groupBox5.Location = location;
		this.grpMain.Name = "grpMain";
		System.Windows.Forms.GroupBox groupBox6 = this.grpMain;
		size = new System.Drawing.Size(511, 402);
		groupBox6.Size = size;
		this.grpMain.TabIndex = 7;
		this.grpMain.TabStop = false;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(453, 348);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 7;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(515, 404);
		this.ClientSize = size;
		this.Controls.Add(this.grpMain);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmMobilePayment";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Mobile Payments";
		this.grpFetchData.ResumeLayout(false);
		this.grpFetchData.PerformLayout();
		this.grpPaymentInformation.ResumeLayout(false);
		this.grpPaymentInformation.PerformLayout();
		this.grpMain.ResumeLayout(false);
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
		bool result;
		try
		{
			if (Operators.CompareString(Condition, "FetchTrx", TextCompare: false) == 0)
			{
				if (!rdoTransactionId.Checked)
				{
					goto IL_021a;
				}
				if (string.IsNullOrEmpty(txtFetchId.Text.ToString()))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Enter transaction ID.");
					txtFetchId.Focus();
					result = false;
				}
				else
				{
					if (Versioned.IsNumeric(txtFetchId.Text.ToString()))
					{
						goto IL_021a;
					}
					ModUtlGlobalFunctions.ShowValidationMessage("Numeric value is required.");
					txtFetchId.Focus();
					result = false;
				}
			}
			else
			{
				if (Operators.CompareString(Condition, "Save", TextCompare: false) != 0)
				{
					goto IL_021a;
				}
				if (!rdoFetchManual.Checked & string.IsNullOrEmpty(txtTransactionId.Text.ToString()))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please Fetch Transaction Data First.");
					btnFetchTransaction.Focus();
					result = false;
				}
				else
				{
					if (!rdoFetchManual.Checked)
					{
						goto IL_0197;
					}
					if (string.IsNullOrEmpty(txtFetchId.Text.ToString()))
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Enter transaction ID.");
						txtFetchId.Focus();
						result = false;
					}
					else
					{
						if (Versioned.IsNumeric(txtFetchId.Text.ToString()))
						{
							goto IL_0197;
						}
						ModUtlGlobalFunctions.ShowValidationMessage("Numeric value is required.");
						txtFetchId.Focus();
						result = false;
					}
				}
			}
			goto end_IL_0002;
			IL_0197:
			string text = "";
			text = ((!rdoFetchManual.Checked) ? txtTransactionId.Text.Trim().ToString() : txtFetchId.Text.Trim().ToString());
			string commandText = "select * from tblsales where transactionid='" + text + "'";
			if (!Conversions.ToBoolean(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)))
			{
				goto IL_021a;
			}
			ModUtlGlobalFunctions.ShowValidationMessage("A sale has already been made against this Transaction ID.");
			result = false;
			goto end_IL_0002;
			IL_021a:
			result = true;
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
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
			if (Operators.CompareString(Condition, "FetchTrx", TextCompare: false) == 0)
			{
				txtTransactionId.Clear();
				txtTransactionAmount.Clear();
				txtTransactionDate.Clear();
				txtStatus.Clear();
				txtTrxTime.Clear();
				txtStatus.BackColor = Color.White;
				btnSave.Enabled = true;
			}
			else
			{
				txtFetchId.Clear();
				txtTransactionId.Clear();
				txtTransactionAmount.Clear();
				txtTransactionDate.Clear();
				txtStatus.Clear();
				txtTrxTime.Clear();
				txtStatus.BackColor = Color.White;
				rdoFetchLastTransaction.Checked = true;
				txtFetchId.Enabled = false;
				btnSave.Enabled = true;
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New, "Save"))
			{
				if (rdoFetchManual.Checked)
				{
					IsManual = true;
					TransactionId = txtFetchId.Text.ToString();
				}
				else
				{
					TransactionId = txtTransactionId.Text.ToString();
				}
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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

	public frmMobilePayment()
	{
		base.Load += frmMobilePayment_Load;
		base.KeyDown += frmMobilePayment_KeyDown;
		__ENCAddToList(this);
		_IsManual = false;
		InitializeComponent();
		TransactionId = "";
	}

	private void frmMobilePayment_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
			ReSetControls();
			ApplyFormStyle();
			rdoFetchLastTransaction.CheckedChanged += OnChange;
			rdoTransactionId.CheckedChanged += OnChange;
			rdoFetchManual.CheckedChanged += OnChange;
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
			lblTrxId.Font = font;
			lbltrxAmount.Font = font;
			lblTrxDate.Font = font;
			lblTrxStatus.Font = font;
			lblTrxTime.Font = font;
			txtFetchId.Font = font;
			txtStatus.Font = font;
			txtTransactionDate.Font = font;
			txtTransactionId.Font = font;
			txtTrxTime.Font = font;
			Font font2 = new Font("Sans Serif", 9.5f, FontStyle.Regular);
			rdoFetchLastTransaction.Font = font2;
			rdoFetchManual.Font = font2;
			rdoTransactionId.Font = font2;
			btnFetchTransaction.Font = font2;
			Font font3 = new Font("Sans Serif", 28f, FontStyle.Bold);
			txtTransactionAmount.Font = font3;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void OnChange(object sender, EventArgs e)
	{
		try
		{
			object instance = (RadioButton)sender;
			Console.WriteLine(Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(instance, null, "Name", new object[0], null, null, null), " "), NewLateBinding.LateGet(instance, null, "Checked", new object[0], null, null, null).ToString()));
			if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(instance, null, "Name", new object[0], null, null, null), "rdoFetchLastTransaction", TextCompare: false), NewLateBinding.LateGet(instance, null, "Checked", new object[0], null, null, null))))
			{
				txtFetchId.Enabled = false;
				btnFetchTransaction.Enabled = true;
			}
			else if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(instance, null, "Name", new object[0], null, null, null), "rdoTransactionId", TextCompare: false), NewLateBinding.LateGet(instance, null, "Checked", new object[0], null, null, null))))
			{
				txtFetchId.Enabled = true;
				btnFetchTransaction.Enabled = true;
			}
			else if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(instance, null, "Name", new object[0], null, null, null), "rdoFetchManual", TextCompare: false), NewLateBinding.LateGet(instance, null, "Checked", new object[0], null, null, null))))
			{
				txtFetchId.Enabled = true;
				btnFetchTransaction.Enabled = false;
				btnSave.Enabled = true;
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

	private void frmMobilePayment_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
			if (e.Control & (e.KeyCode == Keys.S))
			{
				btnSave_Click(null, null);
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

	private void btnFetchTransaction_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly, "FetchTrx"))
			{
				FetchTransactionData();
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
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void FetchTransactionData()
	{
		try
		{
			ReSetControls("FetchTrx");
			string text = "";
			string value = "";
			if (rdoFetchLastTransaction.Checked)
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("FetchLastTransaction");
				text = systemConfigurationValue;
				value = "{\"id\":\"" + MerchantId + "\",\"merchantPasscode\":\"" + Passcode + "\"}";
			}
			else if (rdoTransactionId.Checked)
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("FetchThroughTransactionId");
				text = systemConfigurationValue;
				value = "{\"transactionid\":\"" + txtFetchId.Text.ToString() + "\"}";
			}
			if (MyProject.Forms.frmSaleAndReturn.CheckInternetConnectivity())
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("" + text + "");
				httpWebRequest.ContentType = "application/json";
				httpWebRequest.Method = "POST";
				StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
				streamWriter.Write(value);
				streamWriter.Flush();
				streamWriter.Close();
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
				object obj = streamReader.ReadToEnd();
				Type typeFromHandle = typeof(JsonReader);
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(obj) };
				object[] arguments = array;
				Type[] typeArguments = new Type[1] { typeof(Dictionary<string, object>) };
				bool[] array2 = new bool[1] { true };
				object obj2 = NewLateBinding.LateGet(null, typeFromHandle, "Deserialize", arguments, null, typeArguments, array2);
				if (array2[0])
				{
					obj = RuntimeHelpers.GetObjectValue(array[0]);
				}
				object objectValue = RuntimeHelpers.GetObjectValue(obj2);
				if (NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "transactionId" }, null, null, null) == null)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Error Fetching Transaction Id");
					txtTransactionId.Text = "";
				}
				else
				{
					txtTransactionId.Text = NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "transactionId" }, null, null, null).ToString();
				}
				string text2 = ((NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "transactionAmount" }, null, null, null) != null) ? string.Format("{0:0,0}", NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "transactionAmount" }, null, null, null).ToString()) : "0");
				txtTransactionAmount.Text = text2;
				string text3 = ((NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "transactionDate" }, null, null, null) != null) ? NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "transactionDate" }, null, null, null).ToString() : " ");
				txtTransactionDate.Text = text3;
				string text4 = ((NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "transactionTime" }, null, null, null) != null) ? NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "transactionTime" }, null, null, null).ToString() : " ");
				txtTrxTime.Text = text4;
				string text5 = ((NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "status" }, null, null, null) != null) ? NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "status" }, null, null, null).ToString() : " ");
				txtStatus.Text = text5;
				if (Operators.CompareString(NewLateBinding.LateGet(objectValue, null, "Item", new object[1] { "status" }, null, null, null).ToString(), "COMPLETED", TextCompare: false) == 0)
				{
					txtStatus.BackColor = Color.Green;
					txtStatus.ForeColor = Color.White;
					btnSave.Enabled = true;
				}
				else
				{
					txtStatus.BackColor = Color.Red;
					txtStatus.ForeColor = Color.White;
					btnSave.Enabled = false;
				}
				streamReader.Close();
				streamWriter.Close();
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Internet unavailable. Try Again.");
			}
		}
		catch (WebException ex)
		{
			ProjectData.SetProjectError(ex);
			WebException ex2 = ex;
			ReSetControls("FetchTrx");
			ModUtlGlobalFunctions.ShowErrorMessage("Error Fetching Transaction Information: \r\n" + ex2.Message);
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
