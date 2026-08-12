using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShowDetail : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtCreditLimit")]
	private TextBox _txtCreditLimit;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtReceivable")]
	private TextBox _txtReceivable;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtGrossTotal")]
	private TextBox _txtGrossTotal;

	[AccessedThroughProperty("txtCashPaid")]
	private TextBox _txtCashPaid;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtSalePerson")]
	private TextBox _txtSalePerson;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtNetToal")]
	private TextBox _txtNetToal;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtVat")]
	private TextBox _txtVat;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtAdjustment")]
	private TextBox _txtAdjustment;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtNetGrossTotal")]
	private TextBox _txtNetGrossTotal;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtReceiptDiscount")]
	private TextBox _txtReceiptDiscount;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtCustomerDiscount")]
	private TextBox _txtCustomerDiscount;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("btnExitTouch")]
	private Button _btnExitTouch;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("txtBalance")]
	private TextBox _txtBalance;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("lblReturn")]
	private Label _lblReturn;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	private string _CustomerName;

	private double _CreditLimit;

	private double _Receivable;

	private string _SalePerson;

	private double _GrossTotal;

	private double _CustomerDiscount;

	private double _ReceiptDiscount;

	private double _NetGrossTotal;

	private double _Adjustment;

	private double _VAT;

	private int _SaleID;

	private double _Cash;

	private double _Change;

	private double _NTamt;

	private bool _HideCredit;

	private bool _HideReceivable;

	private int _ReturnNo;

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

	internal virtual TextBox txtCreditLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCreditLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCreditLimit = value;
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

	internal virtual TextBox txtReceivable
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReceivable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReceivable = value;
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

	internal virtual TextBox txtGrossTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGrossTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGrossTotal = value;
		}
	}

	internal virtual TextBox txtCashPaid
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCashPaid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCashPaid = value;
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

	internal virtual TextBox txtSalePerson
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalePerson;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSalePerson = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual TextBox txtNetToal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetToal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetToal = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual TextBox txtVat
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVat = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual TextBox txtAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAdjustment = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtNetGrossTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetGrossTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetGrossTotal = value;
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

	internal virtual TextBox txtReceiptDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReceiptDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReceiptDiscount = value;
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

	internal virtual TextBox txtCustomerDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerDiscount = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual Button btnExitTouch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitTouch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitTouch_Click;
			if (_btnExitTouch != null)
			{
				_btnExitTouch.Click -= value2;
			}
			_btnExitTouch = value;
			if (_btnExitTouch != null)
			{
				_btnExitTouch.Click += value2;
			}
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual TextBox txtBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBalance = value;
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

	internal virtual Label lblReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReturn = value;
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

	public string CustomerName
	{
		get
		{
			return _CustomerName;
		}
		set
		{
			_CustomerName = value;
		}
	}

	public double CreditLimit
	{
		get
		{
			return _CreditLimit;
		}
		set
		{
			_CreditLimit = value;
		}
	}

	public double Receivable
	{
		get
		{
			return _Receivable;
		}
		set
		{
			_Receivable = value;
		}
	}

	public string SalePerson
	{
		get
		{
			return _SalePerson;
		}
		set
		{
			_SalePerson = value;
		}
	}

	public double GrossTotal
	{
		get
		{
			return _GrossTotal;
		}
		set
		{
			_GrossTotal = value;
		}
	}

	public double CustomerDiscount
	{
		get
		{
			return _CustomerDiscount;
		}
		set
		{
			_CustomerDiscount = value;
		}
	}

	public double ReceiptDiscount
	{
		get
		{
			return _ReceiptDiscount;
		}
		set
		{
			_ReceiptDiscount = value;
		}
	}

	public double NetGrossTotal
	{
		get
		{
			return _NetGrossTotal;
		}
		set
		{
			_NetGrossTotal = value;
		}
	}

	public double Adjustment
	{
		get
		{
			return _Adjustment;
		}
		set
		{
			_Adjustment = value;
		}
	}

	public double VAT
	{
		get
		{
			return _VAT;
		}
		set
		{
			_VAT = value;
		}
	}

	public int SaleID
	{
		get
		{
			return _SaleID;
		}
		set
		{
			_SaleID = value;
		}
	}

	public double Cash
	{
		get
		{
			return _Cash;
		}
		set
		{
			_Cash = value;
		}
	}

	public double Change
	{
		get
		{
			return _Change;
		}
		set
		{
			_Change = value;
		}
	}

	public double NTamt
	{
		get
		{
			return _NTamt;
		}
		set
		{
			_NTamt = value;
		}
	}

	public bool HideCredit
	{
		get
		{
			return _HideCredit;
		}
		set
		{
			_HideCredit = value;
		}
	}

	public bool HideReceivable
	{
		get
		{
			return _HideReceivable;
		}
		set
		{
			_HideReceivable = value;
		}
	}

	public int ReturnNo
	{
		get
		{
			return _ReturnNo;
		}
		set
		{
			_ReturnNo = value;
		}
	}

	public frmShowDetail()
	{
		base.KeyDown += frmShowDetail_KeyDown;
		base.Load += frmShowDetail_Load;
		__ENCAddToList(this);
		_CustomerName = string.Empty;
		_CreditLimit = 0.0;
		_Receivable = 0.0;
		_SalePerson = string.Empty;
		_GrossTotal = 0.0;
		_CustomerDiscount = 0.0;
		_ReceiptDiscount = 0.0;
		_NetGrossTotal = 0.0;
		_Adjustment = 0.0;
		_VAT = 0.0;
		_SaleID = 0;
		_Cash = 0.0;
		_Change = 0.0;
		_NTamt = 0.0;
		_HideCredit = false;
		_HideReceivable = false;
		_ReturnNo = 0;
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
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtCreditLimit = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtReceivable = new System.Windows.Forms.TextBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtGrossTotal = new System.Windows.Forms.TextBox();
		this.txtCashPaid = new System.Windows.Forms.TextBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtSalePerson = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtNetToal = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtVat = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtAdjustment = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtNetGrossTotal = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtReceiptDiscount = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtCustomerDiscount = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.btnExitTouch = new System.Windows.Forms.Button();
		this.Label14 = new System.Windows.Forms.Label();
		this.txtBalance = new System.Windows.Forms.TextBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.lblReturn = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.txtCustomerName.Enabled = false;
		this.txtCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtCustomerName;
		System.Drawing.Point location = new System.Drawing.Point(206, 14);
		textBox.Location = location;
		this.txtCustomerName.MaxLength = 9;
		this.txtCustomerName.Name = "txtCustomerName";
		System.Windows.Forms.TextBox textBox2 = this.txtCustomerName;
		System.Drawing.Size size = new System.Drawing.Size(270, 35);
		textBox2.Size = size;
		this.txtCustomerName.TabIndex = 13;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(6, 14);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(196, 38);
		label2.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Text = "Customer Name";
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(6, 52);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(167, 32);
		label4.Size = size;
		this.Label1.TabIndex = 16;
		this.Label1.Text = "Credit Limit";
		this.txtCreditLimit.Enabled = false;
		this.txtCreditLimit.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtCreditLimit;
		location = new System.Drawing.Point(206, 52);
		textBox3.Location = location;
		this.txtCreditLimit.MaxLength = 9;
		this.txtCreditLimit.Name = "txtCreditLimit";
		System.Windows.Forms.TextBox textBox4 = this.txtCreditLimit;
		size = new System.Drawing.Size(270, 35);
		textBox4.Size = size;
		this.txtCreditLimit.TabIndex = 17;
		this.txtCreditLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(6, 93);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(138, 32);
		label6.Size = size;
		this.Label3.TabIndex = 18;
		this.Label3.Text = "Receivable";
		this.txtReceivable.Enabled = false;
		this.txtReceivable.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtReceivable;
		location = new System.Drawing.Point(206, 93);
		textBox5.Location = location;
		this.txtReceivable.MaxLength = 9;
		this.txtReceivable.Name = "txtReceivable";
		System.Windows.Forms.TextBox textBox6 = this.txtReceivable;
		size = new System.Drawing.Size(270, 35);
		textBox6.Size = size;
		this.txtReceivable.TabIndex = 19;
		this.txtReceivable.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox2.Controls.Add(this.txtReceivable);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.txtCreditLimit);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.txtCustomerName);
		this.GroupBox2.Font = new System.Drawing.Font("Times New Roman", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 66);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(476, 140);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 16;
		this.GroupBox2.TabStop = false;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(16, 207);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(167, 32);
		label8.Size = size;
		this.Label7.TabIndex = 15;
		this.Label7.Text = "Gross Total";
		this.txtGrossTotal.Enabled = false;
		this.txtGrossTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtGrossTotal;
		location = new System.Drawing.Point(216, 207);
		textBox7.Location = location;
		this.txtGrossTotal.MaxLength = 9;
		this.txtGrossTotal.Name = "txtGrossTotal";
		System.Windows.Forms.TextBox textBox8 = this.txtGrossTotal;
		size = new System.Drawing.Size(270, 35);
		textBox8.Size = size;
		this.txtGrossTotal.TabIndex = 13;
		this.txtGrossTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtCashPaid.Enabled = false;
		this.txtCashPaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtCashPaid;
		location = new System.Drawing.Point(216, 246);
		textBox9.Location = location;
		this.txtCashPaid.MaxLength = 9;
		this.txtCashPaid.Name = "txtCashPaid";
		System.Windows.Forms.TextBox textBox10 = this.txtCashPaid;
		size = new System.Drawing.Size(270, 35);
		textBox10.Size = size;
		this.txtCashPaid.TabIndex = 28;
		this.txtCashPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox4.Controls.Add(this.GroupBox3);
		this.GroupBox4.Controls.Add(this.Label12);
		this.GroupBox4.Controls.Add(this.txtNetToal);
		this.GroupBox4.Controls.Add(this.Label10);
		this.GroupBox4.Controls.Add(this.txtVat);
		this.GroupBox4.Controls.Add(this.Label9);
		this.GroupBox4.Controls.Add(this.txtAdjustment);
		this.GroupBox4.Controls.Add(this.Label8);
		this.GroupBox4.Controls.Add(this.txtNetGrossTotal);
		this.GroupBox4.Controls.Add(this.Label5);
		this.GroupBox4.Controls.Add(this.txtReceiptDiscount);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.txtCustomerDiscount);
		this.GroupBox4.Font = new System.Drawing.Font("Times New Roman", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(19, 330);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(548, 139);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 20;
		this.GroupBox4.TabStop = false;
		this.GroupBox3.Controls.Add(this.Label6);
		this.GroupBox3.Controls.Add(this.txtSalePerson);
		this.GroupBox3.Font = new System.Drawing.Font("Times New Roman", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(2, 158);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(548, 63);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 20;
		this.GroupBox3.TabStop = false;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(6, 26);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(123, 23);
		label10.Size = size;
		this.Label6.TabIndex = 15;
		this.Label6.Text = "Salesperson";
		this.txtSalePerson.Enabled = false;
		this.txtSalePerson.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtSalePerson;
		location = new System.Drawing.Point(135, 20);
		textBox11.Location = location;
		this.txtSalePerson.MaxLength = 9;
		this.txtSalePerson.Name = "txtSalePerson";
		System.Windows.Forms.TextBox textBox12 = this.txtSalePerson;
		size = new System.Drawing.Size(407, 29);
		textBox12.Size = size;
		this.txtSalePerson.TabIndex = 13;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label12;
		location = new System.Drawing.Point(6, 265);
		label11.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label12 = this.Label12;
		size = new System.Drawing.Size(123, 23);
		label12.Size = size;
		this.Label12.TabIndex = 27;
		this.Label12.Text = "Net Total";
		this.txtNetToal.Enabled = false;
		this.txtNetToal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtNetToal;
		location = new System.Drawing.Point(135, 259);
		textBox13.Location = location;
		this.txtNetToal.MaxLength = 9;
		this.txtNetToal.Name = "txtNetToal";
		System.Windows.Forms.TextBox textBox14 = this.txtNetToal;
		size = new System.Drawing.Size(407, 29);
		textBox14.Size = size;
		this.txtNetToal.TabIndex = 26;
		this.txtNetToal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label10;
		location = new System.Drawing.Point(6, 224);
		label13.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label14 = this.Label10;
		size = new System.Drawing.Size(123, 23);
		label14.Size = size;
		this.Label10.TabIndex = 25;
		this.Label10.Text = "VAT";
		this.txtVat.Enabled = false;
		this.txtVat.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtVat;
		location = new System.Drawing.Point(135, 218);
		textBox15.Location = location;
		this.txtVat.MaxLength = 9;
		this.txtVat.Name = "txtVat";
		System.Windows.Forms.TextBox textBox16 = this.txtVat;
		size = new System.Drawing.Size(407, 29);
		textBox16.Size = size;
		this.txtVat.TabIndex = 24;
		this.txtVat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label9;
		location = new System.Drawing.Point(6, 183);
		label15.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label16 = this.Label9;
		size = new System.Drawing.Size(123, 23);
		label16.Size = size;
		this.Label9.TabIndex = 23;
		this.Label9.Text = "Adjustment";
		this.txtAdjustment.Enabled = false;
		this.txtAdjustment.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtAdjustment;
		location = new System.Drawing.Point(135, 177);
		textBox17.Location = location;
		this.txtAdjustment.MaxLength = 9;
		this.txtAdjustment.Name = "txtAdjustment";
		System.Windows.Forms.TextBox textBox18 = this.txtAdjustment;
		size = new System.Drawing.Size(407, 29);
		textBox18.Size = size;
		this.txtAdjustment.TabIndex = 22;
		this.txtAdjustment.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label8;
		location = new System.Drawing.Point(6, 144);
		label17.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label18 = this.Label8;
		size = new System.Drawing.Size(123, 23);
		label18.Size = size;
		this.Label8.TabIndex = 21;
		this.Label8.Text = "Net Gross Total";
		this.txtNetGrossTotal.Enabled = false;
		this.txtNetGrossTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtNetGrossTotal;
		location = new System.Drawing.Point(135, 138);
		textBox19.Location = location;
		this.txtNetGrossTotal.MaxLength = 9;
		this.txtNetGrossTotal.Name = "txtNetGrossTotal";
		System.Windows.Forms.TextBox textBox20 = this.txtNetGrossTotal;
		size = new System.Drawing.Size(407, 29);
		textBox20.Size = size;
		this.txtNetGrossTotal.TabIndex = 20;
		this.txtNetGrossTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label5;
		location = new System.Drawing.Point(6, 106);
		label19.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label20 = this.Label5;
		size = new System.Drawing.Size(123, 23);
		label20.Size = size;
		this.Label5.TabIndex = 19;
		this.Label5.Text = "Receipt Disc.";
		this.txtReceiptDiscount.Enabled = false;
		this.txtReceiptDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtReceiptDiscount;
		location = new System.Drawing.Point(135, 100);
		textBox21.Location = location;
		this.txtReceiptDiscount.MaxLength = 9;
		this.txtReceiptDiscount.Name = "txtReceiptDiscount";
		System.Windows.Forms.TextBox textBox22 = this.txtReceiptDiscount;
		size = new System.Drawing.Size(407, 29);
		textBox22.Size = size;
		this.txtReceiptDiscount.TabIndex = 18;
		this.txtReceiptDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label4;
		location = new System.Drawing.Point(6, 67);
		label21.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label22 = this.Label4;
		size = new System.Drawing.Size(123, 23);
		label22.Size = size;
		this.Label4.TabIndex = 17;
		this.Label4.Text = "Customer Disc.";
		this.txtCustomerDiscount.Enabled = false;
		this.txtCustomerDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtCustomerDiscount;
		location = new System.Drawing.Point(135, 61);
		textBox23.Location = location;
		this.txtCustomerDiscount.MaxLength = 9;
		this.txtCustomerDiscount.Name = "txtCustomerDiscount";
		System.Windows.Forms.TextBox textBox24 = this.txtCustomerDiscount;
		size = new System.Drawing.Size(407, 29);
		textBox24.Size = size;
		this.txtCustomerDiscount.TabIndex = 16;
		this.txtCustomerDiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label13;
		location = new System.Drawing.Point(18, 246);
		label23.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label24 = this.Label13;
		size = new System.Drawing.Size(123, 35);
		label24.Size = size;
		this.Label13.TabIndex = 29;
		this.Label13.Text = "Cash Paid";
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Times New Roman", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label11;
		location = new System.Drawing.Point(198, 18);
		label25.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label26 = this.Label11;
		size = new System.Drawing.Size(108, 26);
		label26.Size = size;
		this.Label11.TabIndex = 21;
		this.Label11.Text = "Receipt #";
		this.Label11.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.btnExitTouch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnExitTouch.FlatAppearance.BorderSize = 0;
		this.btnExitTouch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button = this.btnExitTouch;
		location = new System.Drawing.Point(440, 18);
		button.Location = location;
		this.btnExitTouch.Name = "btnExitTouch";
		System.Windows.Forms.Button button2 = this.btnExitTouch;
		size = new System.Drawing.Size(46, 47);
		button2.Size = size;
		this.btnExitTouch.TabIndex = 37;
		this.btnExitTouch.UseVisualStyleBackColor = true;
		this.Label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label14;
		location = new System.Drawing.Point(18, 287);
		label27.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label28 = this.Label14;
		size = new System.Drawing.Size(123, 35);
		label28.Size = size;
		this.Label14.TabIndex = 31;
		this.Label14.Text = "Balance";
		this.txtBalance.Enabled = false;
		this.txtBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox25 = this.txtBalance;
		location = new System.Drawing.Point(216, 287);
		textBox25.Location = location;
		this.txtBalance.MaxLength = 9;
		this.txtBalance.Name = "txtBalance";
		System.Windows.Forms.TextBox textBox26 = this.txtBalance;
		size = new System.Drawing.Size(270, 35);
		textBox26.Size = size;
		this.txtBalance.TabIndex = 30;
		this.txtBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox5.Controls.Add(this.lblReturn);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(10, 30);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(144, 36);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 39;
		this.GroupBox5.TabStop = false;
		this.lblReturn.AutoSize = true;
		this.lblReturn.Font = new System.Drawing.Font("Times New Roman", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.lblReturn;
		location = new System.Drawing.Point(6, 12);
		label29.Location = location;
		this.lblReturn.Name = "lblReturn";
		System.Windows.Forms.Label label30 = this.lblReturn;
		size = new System.Drawing.Size(111, 26);
		label30.Size = size;
		this.lblReturn.TabIndex = 38;
		this.lblReturn.Text = "Return #:";
		this.lblReturn.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.txtBalance);
		this.GroupBox1.Controls.Add(this.Label14);
		this.GroupBox1.Controls.Add(this.btnExitTouch);
		this.GroupBox1.Controls.Add(this.Label11);
		this.GroupBox1.Controls.Add(this.Label13);
		this.GroupBox1.Controls.Add(this.txtGrossTotal);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.txtCashPaid);
		this.GroupBox1.Font = new System.Drawing.Font("Times New Roman", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(-1, 2);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(512, 629);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 7;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Receipt detail";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(513, 340);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShowDetail";
		this.ShowInTaskbar = false;
		this.Text = "Receipt Detail";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnExitTouch_Click(object sender, EventArgs e)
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

	private void frmShowDetail_KeyDown(object sender, KeyEventArgs e)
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

	private void frmShowDetail_Load(object sender, EventArgs e)
	{
		try
		{
			txtCustomerName.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCreditLimit.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtReceivable.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtCashPaid.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtBalance.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtGrossTotal.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label11.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblReturn.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label7.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label13.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label14.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label11.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			GroupBox1.Font = new Font("Microsoft Sans Serif", 18f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			txtCustomerName.Text = CustomerName;
			txtCreditLimit.Text = Conversions.ToString(CreditLimit);
			txtCreditLimit.Text = Strings.Format(Conversion.Val(txtCreditLimit.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtReceivable.Text = Conversions.ToString(Receivable);
			txtReceivable.Text = Strings.Format(Conversion.Val(txtReceivable.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtSalePerson.Text = SalePerson;
			txtGrossTotal.Text = Conversions.ToString(GrossTotal);
			txtGrossTotal.Text = Strings.Format(Conversion.Val(txtGrossTotal.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtCustomerDiscount.Text = Conversions.ToString(CustomerDiscount);
			txtCustomerDiscount.Text = Strings.Format(Conversion.Val(txtCustomerDiscount.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtReceiptDiscount.Text = Conversions.ToString(ReceiptDiscount);
			txtReceiptDiscount.Text = Strings.Format(Conversion.Val(txtReceiptDiscount.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtNetGrossTotal.Text = Conversions.ToString(NetGrossTotal);
			txtNetGrossTotal.Text = Strings.Format(Conversion.Val(txtNetGrossTotal.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtAdjustment.Text = Conversions.ToString(Adjustment);
			txtAdjustment.Text = Strings.Format(Conversion.Val(txtAdjustment.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtVat.Text = Conversions.ToString(VAT);
			txtVat.Text = Strings.Format(Conversion.Val(txtVat.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtCashPaid.Text = Conversions.ToString(Cash);
			txtCashPaid.Text = Strings.Format(Conversion.Val(txtCashPaid.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtBalance.Text = Conversions.ToString(Change);
			txtBalance.Text = Strings.Format(Conversion.Val(txtBalance.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtNetToal.Text = Conversions.ToString(NTamt);
			txtNetToal.Text = Strings.Format(Conversion.Val(txtNetToal.Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			Label11.Text = Conversions.ToString(Interaction.IIf(SaleID == 0, "Receipt #", "Receipt # " + Conversions.ToString(SaleID)));
			btnExitTouch.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit.jpg");
			txtCustomerDiscount.Visible = false;
			txtReceiptDiscount.Visible = false;
			txtVat.Visible = false;
			txtAdjustment.Visible = false;
			txtSalePerson.Visible = false;
			txtNetGrossTotal.Visible = false;
			txtNetToal.Visible = false;
			GroupBox4.Visible = false;
			Label4.Visible = false;
			Label5.Visible = false;
			Label6.Visible = false;
			Label8.Visible = false;
			Label9.Visible = false;
			Label10.Visible = false;
			Label12.Visible = false;
			txtCreditLimit.Visible = true;
			Label1.Visible = true;
			txtReceivable.Visible = true;
			Label3.Visible = true;
			if (ReturnNo == 0)
			{
				lblReturn.Visible = false;
				GroupBox5.Visible = false;
			}
			else
			{
				lblReturn.Text = "Return #:   " + Conversions.ToString(ReturnNo);
				lblReturn.Visible = true;
				GroupBox5.Visible = true;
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
}
