using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Candela.PayECR;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCreditCardInfo : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtCardHolderName")]
	private TextBox _txtCardHolderName;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtCardNo")]
	private TextBox _txtCardNo;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("txtApprovalCOde")]
	private TextBox _txtApprovalCOde;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtInvoiceNo")]
	private TextBox _txtInvoiceNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtBatchNo")]
	private TextBox _txtBatchNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnRetry")]
	private Button _btnRetry;

	[AccessedThroughProperty("btncncl")]
	private Button _btncncl;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("SerialPortMCB")]
	private SerialPort _SerialPortMCB;

	[AccessedThroughProperty("txtAmount")]
	private TextBox _txtAmount;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("lblMachineName")]
	private Label _lblMachineName;

	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[AccessedThroughProperty("btnManualCharged")]
	private Button _btnManualCharged;

	[AccessedThroughProperty("PnlImage")]
	private PictureBox _PnlImage;

	[AccessedThroughProperty("lblMsg")]
	private Label _lblMsg;

	[AccessedThroughProperty("txtMaskedCardNo")]
	private MaskedTextBox _txtMaskedCardNo;

	[AccessedThroughProperty("txtHidenCardName")]
	private TextBox _txtHidenCardName;

	[AccessedThroughProperty("BackgroundWorker1")]
	private BackgroundWorker _BackgroundWorker1;

	private string CCMresponce;

	private string _Amount;

	private ECR ecr;

	private string command;

	private string comport;

	private string ls_receive;

	private object ls_status;

	private object ls_data;

	private int li_status;

	private NameValueCollection mobjControlList;

	private SaleAndReturn objSaleAndReturn;

	private SqlTransaction _trans;

	private string _Host;

	private string _Commands;

	private string _TipAm;

	private string _Code;

	private string _lblStatus;

	private string _txtrecieve;

	private string _QRid;

	private string _QRNo;

	private string _Request;

	private string _SaleId;

	private string _ShopId;

	private CreditCardInfo _CCinfo;

	private string _Status;

	private string _BankName;

	private string _SerialPortName;

	private string _CCDeviceName;

	private int _BaudRate;

	private string _ScreenName;

	private DateTime _SaleDate;

	private int _creditCardID;

	private int _integratedMachine;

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

	internal virtual TextBox txtCardHolderName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCardHolderName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtCardHolderName_TextChanged;
			if (_txtCardHolderName != null)
			{
				_txtCardHolderName.KeyDown -= value2;
			}
			_txtCardHolderName = value;
			if (_txtCardHolderName != null)
			{
				_txtCardHolderName.KeyDown += value2;
			}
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

	internal virtual TextBox txtCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCardNo = value;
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

	internal virtual TextBox txtApprovalCOde
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtApprovalCOde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtApprovalCOde = value;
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

	internal virtual TextBox txtInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceNo = value;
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

	internal virtual TextBox txtBatchNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBatchNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBatchNo = value;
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

	internal virtual Button btnRetry
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRetry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRetry_Click;
			if (_btnRetry != null)
			{
				_btnRetry.Click -= value2;
			}
			_btnRetry = value;
			if (_btnRetry != null)
			{
				_btnRetry.Click += value2;
			}
		}
	}

	internal virtual Button btncncl
	{
		[DebuggerNonUserCode]
		get
		{
			return _btncncl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btncncl != null)
			{
				_btncncl.Click -= value2;
			}
			_btncncl = value;
			if (_btncncl != null)
			{
				_btncncl.Click += value2;
			}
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

	internal virtual SerialPort SerialPortMCB
	{
		[DebuggerNonUserCode]
		get
		{
			return _SerialPortMCB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			SerialDataReceivedEventHandler value2 = SerialPortMCB_DataReceived;
			if (_SerialPortMCB != null)
			{
				_SerialPortMCB.DataReceived -= value2;
			}
			_SerialPortMCB = value;
			if (_SerialPortMCB != null)
			{
				_SerialPortMCB.DataReceived += value2;
			}
		}
	}

	internal virtual TextBox txtAmount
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

	internal virtual Label lblMachineName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMachineName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMachineName = value;
		}
	}

	internal virtual System.Windows.Forms.Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Timer1_Tick1;
			if (_Timer1 != null)
			{
				_Timer1.Tick -= value2;
			}
			_Timer1 = value;
			if (_Timer1 != null)
			{
				_Timer1.Tick += value2;
			}
		}
	}

	internal virtual Button btnManualCharged
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnManualCharged;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnManualCharged_Click;
			if (_btnManualCharged != null)
			{
				_btnManualCharged.Click -= value2;
			}
			_btnManualCharged = value;
			if (_btnManualCharged != null)
			{
				_btnManualCharged.Click += value2;
			}
		}
	}

	internal virtual PictureBox PnlImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _PnlImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PnlImage = value;
		}
	}

	internal virtual Label lblMsg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMsg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMsg = value;
		}
	}

	internal virtual MaskedTextBox txtMaskedCardNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaskedCardNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMaskedCardNo = value;
		}
	}

	internal virtual TextBox txtHidenCardName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHidenCardName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHidenCardName = value;
		}
	}

	internal virtual BackgroundWorker BackgroundWorker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BackgroundWorker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RunWorkerCompletedEventHandler value2 = BackgroundWorker1_RunWorkerCompleted;
			DoWorkEventHandler value3 = BackgroundWorker1_DoWork1;
			if (_BackgroundWorker1 != null)
			{
				_BackgroundWorker1.RunWorkerCompleted -= value2;
				_BackgroundWorker1.DoWork -= value3;
			}
			_BackgroundWorker1 = value;
			if (_BackgroundWorker1 != null)
			{
				_BackgroundWorker1.RunWorkerCompleted += value2;
				_BackgroundWorker1.DoWork += value3;
			}
		}
	}

	public string Amount
	{
		get
		{
			return _Amount;
		}
		set
		{
			_Amount = value;
		}
	}

	public SqlTransaction trans
	{
		get
		{
			return _trans;
		}
		set
		{
			_trans = value;
		}
	}

	public string Host
	{
		get
		{
			return _Host;
		}
		set
		{
			_Host = value;
		}
	}

	public string Commands
	{
		get
		{
			return _Commands;
		}
		set
		{
			_Commands = value;
		}
	}

	public string TipAm
	{
		get
		{
			return _TipAm;
		}
		set
		{
			_TipAm = value;
		}
	}

	public string Code
	{
		get
		{
			return _Code;
		}
		set
		{
			_Code = value;
		}
	}

	public string lblStatus
	{
		get
		{
			return _lblStatus;
		}
		set
		{
			_lblStatus = value;
		}
	}

	public string txtrecieve
	{
		get
		{
			return _txtrecieve;
		}
		set
		{
			_txtrecieve = value;
		}
	}

	public string QRid
	{
		get
		{
			return _QRid;
		}
		set
		{
			_QRid = value;
		}
	}

	public string QRNo
	{
		get
		{
			return _QRNo;
		}
		set
		{
			_QRNo = value;
		}
	}

	public string Request
	{
		get
		{
			return _Request;
		}
		set
		{
			_Request = value;
		}
	}

	public string SaleId
	{
		get
		{
			return _SaleId;
		}
		set
		{
			_SaleId = value;
		}
	}

	public string ShopId
	{
		get
		{
			return _ShopId;
		}
		set
		{
			_ShopId = value;
		}
	}

	public CreditCardInfo CCInfo
	{
		get
		{
			return _CCinfo;
		}
		set
		{
			_CCinfo = value;
		}
	}

	public string Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
		}
	}

	public string BankName
	{
		get
		{
			return _BankName;
		}
		set
		{
			_BankName = value;
		}
	}

	public string serialPortName
	{
		get
		{
			return _SerialPortName;
		}
		set
		{
			_SerialPortName = value;
		}
	}

	public string CCDeviceName
	{
		get
		{
			return _CCDeviceName;
		}
		set
		{
			_CCDeviceName = value;
		}
	}

	public int BaudRate
	{
		get
		{
			return _BaudRate;
		}
		set
		{
			_BaudRate = value;
		}
	}

	public string ScreenName
	{
		get
		{
			return _ScreenName;
		}
		set
		{
			_ScreenName = value;
		}
	}

	public DateTime SaleDate
	{
		get
		{
			return _SaleDate;
		}
		set
		{
			_ScreenName = Conversions.ToString(value);
		}
	}

	public int CreditcardId
	{
		get
		{
			return _creditCardID;
		}
		set
		{
			_creditCardID = value;
		}
	}

	public int integratedMachine
	{
		get
		{
			return _integratedMachine;
		}
		set
		{
			_integratedMachine = value;
		}
	}

	public frmCreditCardInfo()
	{
		base.KeyDown += frmCreditCardInfo_KeyDown;
		base.Load += frmCreditCardInfo_Load;
		base.FormClosing += frmCreditCardInfo_FormClosing;
		__ENCAddToList(this);
		CCMresponce = string.Empty;
		command = "";
		comport = "COM1";
		ls_receive = "";
		ls_status = "";
		li_status = 0;
		_SerialPortName = string.Empty;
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
		this.components = new System.ComponentModel.Container();
		this.btnOk = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtCardHolderName = new System.Windows.Forms.TextBox();
		this.txtHidenCardName = new System.Windows.Forms.TextBox();
		this.txtMaskedCardNo = new System.Windows.Forms.MaskedTextBox();
		this.lblMsg = new System.Windows.Forms.Label();
		this.lblMachineName = new System.Windows.Forms.Label();
		this.txtAmount = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtCardNo = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtApprovalCOde = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtInvoiceNo = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtBatchNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnRetry = new System.Windows.Forms.Button();
		this.btncncl = new System.Windows.Forms.Button();
		this.Label7 = new System.Windows.Forms.Label();
		this.SerialPortMCB = new System.IO.Ports.SerialPort(this.components);
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.btnManualCharged = new System.Windows.Forms.Button();
		this.PnlImage = new System.Windows.Forms.PictureBox();
		this.BackgroundWorker1 = new System.ComponentModel.BackgroundWorker();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PnlImage).BeginInit();
		this.SuspendLayout();
		this.btnOk.Enabled = false;
		System.Windows.Forms.Button button = this.btnOk;
		System.Drawing.Point location = new System.Drawing.Point(343, 308);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		System.Drawing.Size size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnOk.TabIndex = 12;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.txtCardHolderName);
		this.GroupBox1.Controls.Add(this.txtHidenCardName);
		this.GroupBox1.Controls.Add(this.txtMaskedCardNo);
		this.GroupBox1.Controls.Add(this.lblMsg);
		this.GroupBox1.Controls.Add(this.lblMachineName);
		this.GroupBox1.Controls.Add(this.txtAmount);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.txtCardNo);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.txtApprovalCOde);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.txtInvoiceNo);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.txtBatchNo);
		this.GroupBox1.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(12, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(408, 282);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 14;
		this.GroupBox1.TabStop = false;
		this.txtCardHolderName.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtCardHolderName;
		location = new System.Drawing.Point(113, 253);
		textBox.Location = location;
		this.txtCardHolderName.Name = "txtCardHolderName";
		this.txtCardHolderName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtCardHolderName;
		size = new System.Drawing.Size(263, 20);
		textBox2.Size = size;
		this.txtCardHolderName.TabIndex = 21;
		System.Windows.Forms.TextBox textBox3 = this.txtHidenCardName;
		location = new System.Drawing.Point(113, 253);
		textBox3.Location = location;
		this.txtHidenCardName.Name = "txtHidenCardName";
		this.txtHidenCardName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.txtHidenCardName;
		size = new System.Drawing.Size(202, 20);
		textBox4.Size = size;
		this.txtHidenCardName.TabIndex = 28;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtMaskedCardNo;
		location = new System.Drawing.Point(111, 216);
		maskedTextBox.Location = location;
		this.txtMaskedCardNo.Mask = "000000******0000";
		this.txtMaskedCardNo.Name = "txtMaskedCardNo";
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtMaskedCardNo;
		size = new System.Drawing.Size(261, 20);
		maskedTextBox2.Size = size;
		this.txtMaskedCardNo.TabIndex = 20;
		this.txtMaskedCardNo.Visible = false;
		this.lblMsg.AutoSize = true;
		this.lblMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMsg.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label = this.lblMsg;
		location = new System.Drawing.Point(13, 16);
		label.Location = location;
		this.lblMsg.Name = "lblMsg";
		System.Windows.Forms.Label label2 = this.lblMsg;
		size = new System.Drawing.Size(127, 20);
		label2.Size = size;
		this.lblMsg.TabIndex = 27;
		this.lblMsg.Text = "Processing......";
		this.lblMachineName.AutoSize = true;
		this.lblMachineName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblMachineName;
		location = new System.Drawing.Point(200, 61);
		label3.Location = location;
		this.lblMachineName.Name = "lblMachineName";
		System.Windows.Forms.Label label4 = this.lblMachineName;
		size = new System.Drawing.Size(88, 20);
		label4.Size = size;
		this.lblMachineName.TabIndex = 26;
		this.lblMachineName.Text = "Batch No:";
		this.txtAmount.Enabled = false;
		this.txtAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtAmount;
		location = new System.Drawing.Point(112, 56);
		textBox5.Location = location;
		this.txtAmount.Multiline = true;
		this.txtAmount.Name = "txtAmount";
		this.txtAmount.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.txtAmount;
		size = new System.Drawing.Size(82, 40);
		textBox6.Size = size;
		this.txtAmount.TabIndex = 25;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label6;
		location = new System.Drawing.Point(13, 61);
		label5.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label6 = this.Label6;
		size = new System.Drawing.Size(76, 20);
		label6.Size = size;
		this.Label6.TabIndex = 24;
		this.Label6.Text = "Amount:";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(13, 255);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(97, 13);
		label8.Size = size;
		this.Label5.TabIndex = 20;
		this.Label5.Text = "Card Holder Name:";
		this.txtCardNo.Enabled = false;
		System.Windows.Forms.TextBox textBox7 = this.txtCardNo;
		location = new System.Drawing.Point(111, 216);
		textBox7.Location = location;
		this.txtCardNo.Name = "txtCardNo";
		this.txtCardNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.txtCardNo;
		size = new System.Drawing.Size(263, 20);
		textBox8.Size = size;
		this.txtCardNo.TabIndex = 19;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(13, 218);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(49, 13);
		label10.Size = size;
		this.Label4.TabIndex = 18;
		this.Label4.Text = "Card No:";
		this.txtApprovalCOde.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.txtApprovalCOde;
		location = new System.Drawing.Point(111, 178);
		textBox9.Location = location;
		this.txtApprovalCOde.Name = "txtApprovalCOde";
		this.txtApprovalCOde.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtApprovalCOde;
		size = new System.Drawing.Size(263, 20);
		textBox10.Size = size;
		this.txtApprovalCOde.TabIndex = 17;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(13, 180);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(80, 13);
		label12.Size = size;
		this.Label3.TabIndex = 16;
		this.Label3.Text = "Approval Code:";
		this.txtInvoiceNo.Enabled = false;
		System.Windows.Forms.TextBox textBox11 = this.txtInvoiceNo;
		location = new System.Drawing.Point(111, 144);
		textBox11.Location = location;
		this.txtInvoiceNo.MaxLength = 7;
		this.txtInvoiceNo.Name = "txtInvoiceNo";
		this.txtInvoiceNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtInvoiceNo;
		size = new System.Drawing.Size(263, 20);
		textBox12.Size = size;
		this.txtInvoiceNo.TabIndex = 15;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(13, 146);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(62, 13);
		label14.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "Invoice No:";
		this.txtBatchNo.Enabled = false;
		System.Windows.Forms.TextBox textBox13 = this.txtBatchNo;
		location = new System.Drawing.Point(111, 107);
		textBox13.Location = location;
		this.txtBatchNo.MaxLength = 7;
		this.txtBatchNo.Name = "txtBatchNo";
		this.txtBatchNo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtBatchNo;
		size = new System.Drawing.Size(263, 20);
		textBox14.Size = size;
		this.txtBatchNo.TabIndex = 13;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label1;
		location = new System.Drawing.Point(13, 109);
		label15.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label16 = this.Label1;
		size = new System.Drawing.Size(55, 13);
		label16.Size = size;
		this.Label1.TabIndex = 12;
		this.Label1.Text = "Batch No:";
		System.Windows.Forms.Button button3 = this.btnRetry;
		location = new System.Drawing.Point(181, 308);
		button3.Location = location;
		this.btnRetry.Name = "btnRetry";
		System.Windows.Forms.Button button4 = this.btnRetry;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnRetry.TabIndex = 15;
		this.btnRetry.Text = "Retry";
		this.btnRetry.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btncncl;
		location = new System.Drawing.Point(262, 308);
		button5.Location = location;
		this.btncncl.Name = "btncncl";
		System.Windows.Forms.Button button6 = this.btncncl;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btncncl.TabIndex = 16;
		this.btncncl.Text = "Cancel";
		this.btncncl.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label7;
		location = new System.Drawing.Point(6, 315);
		label17.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label18 = this.Label7;
		size = new System.Drawing.Size(74, 13);
		label18.Size = size;
		this.Label7.TabIndex = 17;
		this.Label7.Text = "Processing.....";
		this.Label7.Visible = false;
		this.SerialPortMCB.BaudRate = 115200;
		this.SerialPortMCB.PortName = "COM0";
		this.SerialPortMCB.ReadTimeout = 50000;
		this.SerialPortMCB.WriteTimeout = 50000;
		this.Timer1.Enabled = true;
		this.Timer1.Interval = 5000;
		System.Windows.Forms.Button button7 = this.btnManualCharged;
		location = new System.Drawing.Point(83, 308);
		button7.Location = location;
		this.btnManualCharged.Name = "btnManualCharged";
		System.Windows.Forms.Button button8 = this.btnManualCharged;
		size = new System.Drawing.Size(94, 23);
		button8.Size = size;
		this.btnManualCharged.TabIndex = 18;
		this.btnManualCharged.Text = "Manual Charge";
		this.btnManualCharged.UseVisualStyleBackColor = true;
		System.Windows.Forms.PictureBox pnlImage = this.PnlImage;
		location = new System.Drawing.Point(8, 287);
		pnlImage.Location = location;
		this.PnlImage.Name = "PnlImage";
		System.Windows.Forms.PictureBox pnlImage2 = this.PnlImage;
		size = new System.Drawing.Size(71, 43);
		pnlImage2.Size = size;
		this.PnlImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.PnlImage.TabIndex = 19;
		this.PnlImage.TabStop = false;
		this.BackgroundWorker1.WorkerSupportsCancellation = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(432, 337);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.PnlImage);
		this.Controls.Add(this.btnManualCharged);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.btncncl);
		this.Controls.Add(this.btnRetry);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.btnOk);
		this.KeyPreview = true;
		this.MinimizeBox = false;
		this.Name = "frmCreditCardInfo";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Credit Card Info";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PnlImage).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmCreditCardInfo_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Alt & (e.KeyCode == Keys.F4))
			{
				e.Handled = true;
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

	private void frmCreditCardInfo_Load(object sender, EventArgs e)
	{
		try
		{
			SerialPortMCB.BaudRate = _BaudRate;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
			if (mobjControlList["btnManualCharged"] == null)
			{
				btnManualCharged.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "Testing", TextCompare: false) == 0)
			{
				btnManualCharged.Enabled = false;
			}
			else
			{
				btnManualCharged.Enabled = true;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCDeviceName, "PaySys (Malaysia)", TextCompare: false) == 0)
			{
				txtAmount.Text = Amount;
				DataTable deviceInfo = new ShopDeviceConfigDAL().GetDeviceInfo(ModUtlVariables.gObjUserInfo.POSCode);
				if (deviceInfo.Rows.Count > 0)
				{
					foreach (DataRow row in deviceInfo.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "CCMachine", TextCompare: false))
						{
							comport = row["PortNo"].ToString();
						}
					}
				}
				ecr = new ECR(comport, 120000, 1000, "C:\\\\ECR_LOG", _log: true, _error_log: true);
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Commands, "C902", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(command, "C241", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(command, "C910", TextCompare: false) == 0) ? true : false)
				{
					echo();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Commands, "C700", TextCompare: false) == 0)
				{
					Code = Commands;
					Commands += Host.PadLeft(19, '0');
					Commands += Amount;
					string readdata = "";
					string status_remark = "";
					int status_code = 0;
					ecr.SendReceive(Commands, ref readdata, ref status_code, ref status_remark, 1000);
					txtrecieve = readdata;
					lblStatus = status_remark;
					Commands = Commands;
				}
				else if (Host.Length < 2)
				{
					MessageBox.Show("Command Not found!!");
				}
				else if (!BackgroundWorker1.IsBusy)
				{
					ls_data = CommanAllTx();
					BackgroundWorker1.RunWorkerAsync();
				}
				else
				{
					lblMsg.Text = "busy processing, plz wait";
				}
			}
			else
			{
				SetConfigurationBaseSetting();
				if (!SerialPortMCB.IsOpen)
				{
					SerialPortMCB.Open();
				}
				if (SerialPortMCB.IsOpen)
				{
					SerialPortMCB.Write(Request);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(serialPortName, string.Empty, TextCompare: false) != 0)
				{
					lblMachineName.Visible = false;
				}
				Font font = new Font("Sans Serif", 12f, FontStyle.Bold);
				lblMsg.Font = font;
				Label6.Font = font;
				lblMachineName.Font = font;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			throw new Exception(ex2.Message);
		}
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Status, "Manual Charged", TextCompare: false) == 0)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMaskedCardNo.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMaskedCardNo.Text, "      ******", TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Card No is required");
					return;
				}
				Status = "OK";
				Timer1.Enabled = false;
				btnOk.Enabled = true;
				CCInfo = new CreditCardInfo();
				CCInfo.CardHolderName = txtCardHolderName.Text;
				CCInfo.BatchNo = txtBatchNo.Text;
				CCInfo.InvoiceNo = txtInvoiceNo.Text;
				CCInfo.CardNo = txtMaskedCardNo.Text;
				CCInfo.Amount = txtAmount.Text.Replace(",", "");
				CCInfo.ManualCharged = true;
			}
			else
			{
				Close();
			}
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			throw new Exception(ex2.Message);
		}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "00", TextCompare: false) == 0)
			{
				lblMsg.Text = ModUtlGlobalFunctions.GetMessageString("MCB_" + Condition + "");
				result = true;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "\r\n", TextCompare: false) == 0)
			{
				lblMsg.Text = "Invalid Transaction";
				result = false;
				return result;
			}
			lblMsg.Text = ModUtlGlobalFunctions.GetMessageString("MCB_" + Condition + "");
			result = false;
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
		try
		{
			SerialPortMCB.Close();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(serialPortName, string.Empty, TextCompare: false) == 0)
			{
				DataTable deviceInfo = new ShopDeviceConfigDAL().GetDeviceInfo(ModUtlVariables.gObjUserInfo.POSCode);
				if (deviceInfo.Rows.Count > 0)
				{
					foreach (DataRow row in deviceInfo.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "CCMachine", TextCompare: false) && !SerialPortMCB.IsOpen)
						{
							SerialPortMCB.PortName = row["PortNo"].ToString();
						}
					}
				}
				lblMachineName.Text = BankName;
				txtAmount.Text = Amount;
			}
			else
			{
				txtAmount.Text = Amount;
				SerialPortMCB.PortName = serialPortName;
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

	private void SerialPortMCB_DataReceived(object sender, SerialDataReceivedEventArgs e)
	{
		try
		{
			Thread.Sleep(5000);
			SerialPort serialPort = (SerialPort)sender;
			string text = serialPort.ReadExisting();
			Application.DoEvents();
			Control.CheckForIllegalCrossThreadCalls = false;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.ToUpper(), "DECLINED/CANCELLED", TextCompare: false) != 0)
			{
				CCMresponce += text;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCMresponce.ToUpper(), "DECLINED/CANCELLED", TextCompare: false) == 0)
				{
					lblMsg.Text = "Invalid Transaction.";
					FillDeclineResponce();
					CCMresponce = string.Empty;
				}
			}
			else
			{
				lblMsg.Text = "Invalid Transaction.";
				FillDeclineResponce();
				CCMresponce = string.Empty;
				ResetButtons();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCDeviceName, "VX-510", TextCompare: false) == 0)
			{
				Control.CheckForIllegalCrossThreadCalls = false;
				if (CCMresponce.Length > 140)
				{
					if (ProcessDataFromVXPOS())
					{
						Timer1.Enabled = true;
						Timer1.Start();
					}
					else
					{
						CCMresponce = string.Empty;
					}
					ResetButtons();
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCDeviceName, "VX-520", TextCompare: false) != 0)
				{
					return;
				}
				Control.CheckForIllegalCrossThreadCalls = false;
				if ((CCMresponce.Length > 315) & CCMresponce.Contains("----END----"))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCMresponce, string.Empty, TextCompare: false) != 0)
					{
						if (ProcessDataFromVX520())
						{
							Timer1.Enabled = true;
							Timer1.Start();
						}
						else
						{
							CCMresponce = string.Empty;
						}
						ResetButtons();
					}
				}
				else
				{
					CCInfo = new CreditCardInfo();
					CCInfo.Response = CCMresponce;
					CCInfo.TransDate = CBOCollectionDAL.GetServerDateTime();
					CCInfo.Amount = txtAmount.Text;
					btnOk.Enabled = true;
					Timer1.Enabled = true;
					Timer1.Start();
				}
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

	private void btnManualCharged_Click(object sender, EventArgs e)
	{
		try
		{
			Status = "Manual Charged";
			Timer1.Stop();
			Timer1.Enabled = false;
			btnOk.Enabled = true;
			txtCardHolderName.Enabled = true;
			txtInvoiceNo.Enabled = true;
			txtBatchNo.Enabled = true;
			txtCardNo.Enabled = true;
			txtMaskedCardNo.Visible = true;
			txtApprovalCOde.Text = string.Empty;
			txtMaskedCardNo.Text = string.Empty;
			txtCardHolderName.ReadOnly = false;
			txtInvoiceNo.ReadOnly = false;
			txtBatchNo.ReadOnly = false;
			txtCardNo.ReadOnly = false;
			txtCardHolderName.Text = string.Empty;
			txtInvoiceNo.Text = string.Empty;
			txtBatchNo.Text = string.Empty;
			txtCardNo.Text = string.Empty;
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
			Status = "Cancel";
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

	private void btnRetry_Click(object sender, EventArgs e)
	{
		try
		{
			SerialPortMCB.BaudRate = _BaudRate;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
			if (mobjControlList["btnManualCharged"] == null)
			{
				btnManualCharged.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "Testing", TextCompare: false) == 0)
			{
				btnManualCharged.Enabled = false;
			}
			else
			{
				btnManualCharged.Enabled = true;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCDeviceName, "PaySys (Malaysia)", TextCompare: false) == 0)
			{
				txtAmount.Text = Amount;
				DataTable deviceInfo = new ShopDeviceConfigDAL().GetDeviceInfo(ModUtlVariables.gObjUserInfo.POSCode);
				if (deviceInfo.Rows.Count > 0)
				{
					foreach (DataRow row in deviceInfo.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["DeviceType"], "CCMachine", TextCompare: false))
						{
							comport = row["PortNo"].ToString();
						}
					}
				}
				ecr = new ECR(comport, 120000, 1000, "C:\\\\ECR_LOG", _log: true, _error_log: true);
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Commands, "C902", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(command, "C241", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(command, "C910", TextCompare: false) == 0) ? true : false)
				{
					echo();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Commands, "C700", TextCompare: false) == 0)
				{
					Code = Commands;
					Commands += Host.PadLeft(19, '0');
					Commands += Amount;
					string readdata = "";
					string status_remark = "";
					int status_code = 0;
					ecr.SendReceive(Commands, ref readdata, ref status_code, ref status_remark, 1000);
					txtrecieve = readdata;
					lblStatus = status_remark;
					Commands = Commands;
				}
				else if (Host.Length < 2)
				{
					MessageBox.Show("Command Not found!!");
				}
				else if (!BackgroundWorker1.IsBusy)
				{
					ls_data = CommanAllTx();
					BackgroundWorker1.RunWorkerAsync();
				}
				else
				{
					lblMsg.Text = "busy processing, plz wait";
				}
			}
			else
			{
				SetConfigurationBaseSetting();
				if (!SerialPortMCB.IsOpen)
				{
					SerialPortMCB.Open();
				}
				if (SerialPortMCB.IsOpen)
				{
					SerialPortMCB.Write(Request);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(serialPortName, string.Empty, TextCompare: false) != 0)
				{
					lblMachineName.Visible = false;
				}
				Font font = new Font("Sans Serif", 12f, FontStyle.Bold);
				lblMsg.Font = font;
				Label6.Font = font;
				lblMachineName.Font = font;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			throw new Exception(ex2.Message);
		}
	}

	private void Timer1_Tick1(object sender, EventArgs e)
	{
		try
		{
			if (btnOk.Enabled)
			{
				Status = "Ok";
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

	private void frmCreditCardInfo_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (SerialPortMCB.IsOpen)
			{
				SerialPortMCB.Close();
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

	private void ResetButtons(string condition = "")
	{
		try
		{
			if (CCMresponce.Length > 140)
			{
				btnOk.Enabled = true;
				btncncl.Enabled = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCMresponce.Substring(75, 2), "00", TextCompare: false) == 0)
				{
					btnManualCharged.Enabled = false;
					btnRetry.Enabled = false;
				}
				PnlImage.Visible = true;
				string filename = Application.StartupPath + "\\images\\Check-icon.PNG";
				Image image = Image.FromFile(filename);
				PnlImage.Image = image;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCMresponce, string.Empty, TextCompare: false) == 0)
			{
				PnlImage.Visible = true;
				string filename2 = Application.StartupPath + "\\images\\cross.jpg";
				Image image2 = Image.FromFile(filename2);
				PnlImage.Image = image2;
			}
			Label7.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool ProcessDataFromVXPOS()
	{
		bool result = default(bool);
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CCMresponce, string.Empty, TextCompare: false) != 0)
			{
				CCInfo = new CreditCardInfo();
				if (CCMresponce.Substring(0, 4).Length > 0)
				{
					CCInfo.MsgTypeIdentifier = CCMresponce.Substring(0, 4);
				}
				if (CCMresponce.Substring(4, 6).Length > 0)
				{
					CCInfo.TransSeqNo = CCMresponce.Substring(4, 6);
				}
				if (CCMresponce.Substring(10, 19).Length > 0)
				{
					CCInfo.CardNo = CCMresponce.Substring(10, 19);
					txtCardNo.Text = CCMresponce.Substring(10, 19);
				}
				if (CCMresponce.Substring(29, 4).Length > 0)
				{
					CCInfo.cardExpDate = CCMresponce.Substring(29, 4);
				}
				if (CCMresponce.Substring(33, 30).Length > 0)
				{
					CCInfo.CardHolderName = CCMresponce.Substring(33, 30);
					txtCardHolderName.Text = CCMresponce.Substring(33, 30);
				}
				CCInfo.Amount = txtAmount.Text;
				if (CCMresponce.Substring(75, 2).Length > 0)
				{
					CCInfo.CardRespncCode = CCMresponce.Substring(75, 2);
				}
				if (CCMresponce.Substring(77, 8).Length > 0)
				{
					CCInfo.TerminalID = CCMresponce.Substring(77, 8);
				}
				if (CCMresponce.Substring(85, 15).Length > 0)
				{
					CCInfo.MerchantID = CCMresponce.Substring(85, 15);
				}
				if (CCMresponce.Substring(100, 6).Length > 0)
				{
					CCInfo.ApprovalCode = CCMresponce.Substring(100, 6);
					txtApprovalCOde.Text = CCMresponce.Substring(100, 6);
				}
				if (CCMresponce.Substring(106, 12).Length > 0)
				{
					CCInfo.TransRefNo = CCMresponce.Substring(106, 12);
				}
				if (CCMresponce.Substring(118, 6).Length > 0)
				{
					CCInfo.InvoiceNo = CCMresponce.Substring(118, 6);
					txtInvoiceNo.Text = CCMresponce.Substring(118, 6);
				}
				if (CCMresponce.Substring(124, 6).Length > 0)
				{
					CCInfo.BatchNo = CCMresponce.Substring(124, 6);
					txtBatchNo.Text = CCMresponce.Substring(124, 6);
				}
				if (CCMresponce.Substring(130, 12).Length > 0)
				{
					CCInfo.AdditionalDataField = CCMresponce.Substring(130, 12);
				}
				CCInfo.TransDate = CBOCollectionDAL.GetServerDateTime();
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, CCMresponce.Substring(75, 2)))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "Testing", TextCompare: false) == 0)
					{
						objSaleAndReturn = new SaleAndReturn();
						objSaleAndReturn.CreditCard = new CreditCard();
						objSaleAndReturn.CreditCardinfo = new CreditCardInfo();
						CCInfo.ManualCharged = false;
						CCInfo.TestTransaction = true;
						objSaleAndReturn.CreditCardinfo = CCInfo;
						objSaleAndReturn.CreditCard.CreditCardID = CreditcardId;
						objSaleAndReturn.SaleDateTime = CBOCollectionDAL.GetServerDateTime();
						saveData();
					}
					result = true;
					return result;
				}
				objSaleAndReturn = new SaleAndReturn();
				objSaleAndReturn.CreditCardinfo = new CreditCardInfo();
				objSaleAndReturn.CreditCard = new CreditCard();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "Testing", TextCompare: false) == 0)
				{
					CCInfo.TestTransaction = true;
				}
				else
				{
					CCInfo.TestTransaction = false;
				}
				objSaleAndReturn.SaleDateTime = SaleDate;
				objSaleAndReturn.CreditCard.CreditCardID = CreditcardId;
				CCInfo.ManualCharged = false;
				objSaleAndReturn.CreditCardinfo = CCInfo;
				objSaleAndReturn.SaleDateTime = CBOCollectionDAL.GetServerDateTime();
				saveData();
				result = false;
				return result;
			}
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

	public bool ProcessDataFromVX520()
	{
		checked
		{
			bool result = default(bool);
			try
			{
				CCInfo = new CreditCardInfo();
				string[] array = CCMresponce.Split(Environment.NewLine.ToCharArray());
				if (CCMresponce.Substring(CCMresponce.IndexOf("Card No. = ") + 11, 16).Length > 0)
				{
					CCInfo.CardNo = array[16].Split('=')[1];
					txtCardNo.Text = array[16].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("Card Holder Name = ") + 19, 26).Length > 0)
				{
					CCInfo.CardHolderName = array[20].Split('=')[1];
					txtCardHolderName.Text = array[20].Split('=')[1];
				}
				CCInfo.Amount = txtAmount.Text;
				if (CCMresponce.Substring(CCMresponce.IndexOf("Response Code = ") + 16, 2).Length > 0)
				{
					CCInfo.CardRespncCode = array[26].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("TID = ") + 6, 8).Length > 0)
				{
					CCInfo.TerminalID = array[8].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("MID = ") + 6, 15).Length > 0)
				{
					CCInfo.MerchantID = array[10].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("Response Code = ") + 16, 2).Length > 0)
				{
					CCInfo.ApprovalCode = array[26].Split('=')[1];
					txtApprovalCOde.Text = array[26].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("RRN No. = ") + 10, 12).Length > 0)
				{
					CCInfo.TransRefNo = array[30].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("Invoice No. = ") + 14, 6).Length > 0)
				{
					CCInfo.InvoiceNo = array[14].Split('=')[1];
					txtInvoiceNo.Text = array[14].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("Batch No. = ") + 12, 6).Length > 0)
				{
					CCInfo.BatchNo = array[12].Split('=')[1];
					txtBatchNo.Text = array[12].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("Auth Code = ") + 12, 6).Length > 0)
				{
					CCInfo.AuthNo = array[32].Split('=')[1].Trim();
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("Response = ") + 11, 8).Length > 0)
				{
					CCInfo.Response = array[28].Split('=')[1];
				}
				if (CCMresponce.Substring(CCMresponce.IndexOf("Date = ") + 7, 11).Length > 0)
				{
					string[] array2 = array[4].Split('=')[1].Trim().Split('/');
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[1], "00", TextCompare: false) == 0)
					{
						CCInfo.TransDate = CBOCollectionDAL.GetServerDateTime();
					}
					else
					{
						CreditCardInfo cCInfo = CCInfo;
						DateTime transDate = new DateTime(Conversions.ToInteger(array2[2]), Conversions.ToInteger(array2[1]), Conversions.ToInteger(array2[0]), Conversions.ToInteger(array[6].Split('=')[1].Split(':')[0]), Conversions.ToInteger(array[6].Split('=')[1].Split(':')[1]), Conversions.ToInteger(array[6].Split('=')[1].Split(':')[2]));
						cCInfo.TransDate = transDate;
					}
				}
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, CCMresponce.Substring(CCMresponce.IndexOf("Response Code = ") + 16, 2)))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "Testing", TextCompare: false) == 0)
					{
						objSaleAndReturn = new SaleAndReturn();
						objSaleAndReturn.CreditCard = new CreditCard();
						objSaleAndReturn.CreditCardinfo = new CreditCardInfo();
						CCInfo.ManualCharged = false;
						CCInfo.TestTransaction = true;
						objSaleAndReturn.CreditCardinfo = CCInfo;
						objSaleAndReturn.CreditCard.CreditCardID = CreditcardId;
						objSaleAndReturn.CreditCardinfo.integratedMachine = integratedMachine;
						saveData();
					}
					result = true;
					return result;
				}
				objSaleAndReturn = new SaleAndReturn();
				objSaleAndReturn.CreditCard = new CreditCard();
				objSaleAndReturn.CreditCardinfo = new CreditCardInfo();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "Testing", TextCompare: false) == 0)
				{
					CCInfo.TestTransaction = true;
				}
				else
				{
					CCInfo.TestTransaction = false;
				}
				DateTime saleDateTime = default(DateTime);
				objSaleAndReturn.SaleDateTime = saleDateTime;
				objSaleAndReturn.CreditCard.CreditCardID = CreditcardId;
				objSaleAndReturn.CreditCardinfo.integratedMachine = integratedMachine;
				CCInfo.ManualCharged = false;
				objSaleAndReturn.CreditCardinfo = CCInfo;
				objSaleAndReturn.SaleDateTime = CBOCollectionDAL.GetServerDateTime();
				saveData();
				result = false;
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
	}

	public bool saveData()
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert into tblcreditcardinfo(Sale_id,shop_id,Msg_Type_identfr,Trans_Seq_No,Card_No,  Card_exp_date,Card_Holder_name,Amount,Respnc_code,Terminal_ID,Merchant_ID,Approval_code  ,Trans_Ref_no,Trans_Invc_No,Trans_Batch_No,Additional_Data_Field,ManualCharged,TestTransaction,credit_card_id,trans_date,integrated_machine_id,Auth_no,Response,Credit_Card_Type,Credit_Card_Type_id ) Values(" + Conversions.ToString(objSaleAndReturn.SaleID), ", "), Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID)), ","), " '"), objSaleAndReturn.CreditCardinfo.MsgTypeIdentifier), "' ,'"), objSaleAndReturn.CreditCardinfo.TransSeqNo), "','"), objSaleAndReturn.CreditCardinfo.CardNo), "',"), " '"), objSaleAndReturn.CreditCardinfo.cardExpDate), "' ,'"), objSaleAndReturn.CreditCardinfo.CardHolderName), "','"), Conversions.ToString(Convert.ToDouble(objSaleAndReturn.CreditCardinfo.Amount))), "','"), objSaleAndReturn.CreditCardinfo.CardRespncCode), "',"), " '"), objSaleAndReturn.CreditCardinfo.TerminalID), "','"), objSaleAndReturn.CreditCardinfo.MerchantID), "' ,'"), objSaleAndReturn.CreditCardinfo.ApprovalCode), "',"), " '"), objSaleAndReturn.CreditCardinfo.TransSeqNo), "','"), objSaleAndReturn.CreditCardinfo.InvoiceNo), "' ,'"), objSaleAndReturn.CreditCardinfo.BatchNo), "','"), objSaleAndReturn.CreditCardinfo.AdditionalDataField), "',"), Interaction.IIf(!objSaleAndReturn.CreditCardinfo.ManualCharged, 0, 1)), ","), Interaction.IIf(!objSaleAndReturn.CreditCardinfo.TestTransaction, 0, 1)), ","), objSaleAndReturn.CreditCard.CreditCardID), ",'"), Strings.Format(objSaleAndReturn.CreditCardinfo.TransDate, "yyyy/MM/dd hh:m:ss tt")), "',"), integratedMachine), ",'"), objSaleAndReturn.CreditCardinfo.AuthNo), "','"), objSaleAndReturn.CreditCardinfo.Response), "','"), objSaleAndReturn.CreditCardinfo.CreditCardType), "', "), objSaleAndReturn.CreditCardinfo.CreditCardTypeID), ")"));
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "Testing", TextCompare: false) != 0)
			{
				objSaleAndReturn.ActivityLog = new ActivityLog();
				objSaleAndReturn.ActivityLog.SQLType = "INSERT";
				objSaleAndReturn.ActivityLog.TableName = "tblcreditcardinfo";
				objSaleAndReturn.ActivityLog.SQL = empty;
				UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, null);
				result = true;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void FillDeclineResponce()
	{
		try
		{
			CCInfo = new CreditCardInfo();
			CCInfo.Amount = txtAmount.Text;
			CCInfo.AdditionalDataField = "Declined/Canceled";
			objSaleAndReturn = new SaleAndReturn();
			objSaleAndReturn.CreditCardinfo = new CreditCardInfo();
			objSaleAndReturn.CreditCard = new CreditCard();
			objSaleAndReturn.CreditCard.CreditCardID = CreditcardId;
			objSaleAndReturn.CreditCardinfo.TransDate = CBOCollectionDAL.GetServerDateTime();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "Testing", TextCompare: false) == 0)
			{
				CCInfo.TestTransaction = true;
			}
			else
			{
				CCInfo.TestTransaction = false;
			}
			CCInfo.ManualCharged = false;
			objSaleAndReturn.CreditCardinfo = CCInfo;
			saveData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  CR # 7822
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void txtCardHolderName_TextChanged(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				string[] array = txtCardHolderName.Text.Split('^');
				if (array.Length > 1)
				{
					string text = array[0].Trim().Replace("%", "").Replace("B", "")
						.Trim();
					string text2 = text.Substring(0, 6);
					text2 = text2.PadRight(12, 'X');
					string text3 = text.Substring(12);
					txtMaskedCardNo.Text = text2 + text3;
					txtCardHolderName.Text = array[1].Trim().Replace("/", "");
					txtHidenCardName.Focus();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void echo()
	{
		Code = Commands;
		string readdata = "";
		string status_remark = "";
		int status_code = 0;
		ecr.SendReceive(Commands, ref readdata, ref status_code, ref status_remark, 1000);
		txtrecieve = readdata;
		lblStatus = status_remark;
	}

	public string CommanAllTx()
	{
		txtAmount.Text = Amount;
		string text = (Conversions.ToDouble(Amount) * 100.0).ToString();
		Commands += Host;
		Commands += text.PadLeft(12, '0');
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Code, "C203", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Code, "C292", TextCompare: false) == 0)
		{
			Commands += QRid.PadLeft(12, '0');
		}
		else
		{
			Commands += QRid;
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Code, "C290", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Code, "C292", TextCompare: false) == 0)
		{
			Commands += QRNo.PadLeft(32, ' ');
		}
		Commands += TipAm;
		return Commands;
	}

	private void ProcessReceiveString(string ReceivedMessege)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string text8 = "";
		string text9 = "";
		string text10 = "";
		string text11 = "";
		string text12 = "";
		string text13 = "";
		string text14 = "";
		string text15 = "";
		string text16 = "";
		string text17 = "";
		string text18 = "";
		string text19 = "";
		string text20 = "";
		string text21 = "";
		string text22 = "";
		ReceivedMessege = ReceivedMessege.Trim();
		text = ReceivedMessege.Substring(0, 4);
		string text23 = text;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "R200", TextCompare: false) == 0)
		{
			CCInfo = new CreditCardInfo();
			text = "SALE";
			text2 = ReceivedMessege.Substring(4, 19);
			text3 = ReceivedMessege.Substring(23, 4);
			text4 = ReceivedMessege.Substring(27, 2);
			text5 = ReceivedMessege.Substring(29, 6);
			text6 = ReceivedMessege.Substring(35, 12);
			text7 = ReceivedMessege.Substring(47, 6);
			text8 = ReceivedMessege.Substring(53, 6);
			text9 = ReceivedMessege.Substring(59, 2);
			text10 = ReceivedMessege.Substring(61, 8);
			text11 = ReceivedMessege.Substring(69, 15);
			text12 = ReceivedMessege.Substring(84, 14);
			text13 = ReceivedMessege.Substring(98, 16);
			text14 = ReceivedMessege.Substring(114, 26);
			text15 = ReceivedMessege.Substring(140, 2);
			try
			{
				CCInfo.MsgTypeIdentifier = text;
				CCInfo.TransSeqNo = text7;
				CCInfo.TransRefNo = text6;
				CCInfo.CardNo = text2;
				txtCardNo.Text = text2;
				CCInfo.cardExpDate = text3;
				CCInfo.CardHolderName = text14;
				txtCardHolderName.Text = text14;
				CCInfo.Amount = Amount;
				CCInfo.CardRespncCode = text4;
				CCInfo.TerminalID = text10;
				CCInfo.MerchantID = text11;
				CCInfo.ApprovalCode = text5;
				txtApprovalCOde.Text = text5;
				CCInfo.BatchNo = text8;
				txtBatchNo.Text = text8;
				CCInfo.TransDate = CBOCollectionDAL.GetServerDateTime();
				CCInfo.Response = TrimNonAscii(ReceivedMessege);
				CCInfo.CreditCardType = GetCardType(text15);
				CCInfo.CreditCardTypeID = Convert.ToInt32(text15);
				return;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				throw new Exception(ex2.Message);
			}
		}
		switch (text)
		{
		case "Q200":
			CCInfo = new CreditCardInfo();
			text3 = "";
			text4 = ReceivedMessege.Substring(4, 2);
			text5 = "";
			text6 = "";
			text7 = ReceivedMessege.Substring(38, 6);
			text8 = ReceivedMessege.Substring(44, 6);
			text9 = ReceivedMessege.Substring(50, 2);
			text10 = ReceivedMessege.Substring(52, 8);
			text11 = ReceivedMessege.Substring(60, 15);
			text12 = ReceivedMessege.Substring(75, 8);
			text2 = ReceivedMessege.Substring(75, 8);
			text13 = "";
			text14 = "";
			text15 = "QRPAY";
			try
			{
				CCInfo.MsgTypeIdentifier = text;
				CCInfo.TransSeqNo = text7;
				CCInfo.TransRefNo = ReceivedMessege.Substring(113, 14);
				CCInfo.CardNo = text2;
				CCInfo.cardExpDate = text3;
				CCInfo.CardHolderName = text14;
				txtCardHolderName.Text = text14;
				CCInfo.Amount = Amount;
				CCInfo.CardRespncCode = text4;
				CCInfo.TerminalID = text10;
				CCInfo.MerchantID = text11;
				CCInfo.ApprovalCode = text5;
				txtApprovalCOde.Text = text5;
				CCInfo.BatchNo = text8;
				txtBatchNo.Text = text8;
				CCInfo.TransDate = CBOCollectionDAL.GetServerDateTime();
				CCInfo.Response = TrimNonAscii(ReceivedMessege);
				CCInfo.CreditCardType = GetAppType(text12);
				break;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				throw new Exception(ex4.Message);
			}
		case "R201":
			text = "VOID";
			CCInfo = new CreditCardInfo();
			text19 = ReceivedMessege.Substring(4, 12);
			text4 = ReceivedMessege.Substring(16, 2);
			text5 = ReceivedMessege.Substring(18, 6);
			text6 = ReceivedMessege.Substring(24, 12);
			text7 = ReceivedMessege.Substring(36, 6);
			text8 = ReceivedMessege.Substring(42, 6);
			text9 = ReceivedMessege.Substring(48, 2);
			if (ReceivedMessege.Length > 50)
			{
				text16 = ReceivedMessege.Substring(50, 32);
				text17 = ReceivedMessege.Substring(82, 64);
				text18 = ReceivedMessege.Substring(146, 26);
			}
			try
			{
				CCInfo.MsgTypeIdentifier = text;
				CCInfo.TransSeqNo = text7;
				CCInfo.TransRefNo = text6;
				CCInfo.Amount = Amount;
				CCInfo.CardRespncCode = text4;
				CCInfo.ApprovalCode = text5;
				txtApprovalCOde.Text = text5;
				CCInfo.BatchNo = text8;
				txtBatchNo.Text = text8;
				CCInfo.TransDate = CBOCollectionDAL.GetServerDateTime();
				CCInfo.Response = TrimNonAscii(ReceivedMessege);
				string empty = string.Empty;
				empty = "Insert into tblcreditcardinfo(Sale_id,shop_id,Msg_Type_identfr,Trans_Seq_No,Card_No,  Card_exp_date,Card_Holder_name,Amount,Respnc_code,Terminal_ID,Merchant_ID,Approval_code  ,Trans_Ref_no,Trans_Invc_No,Trans_Batch_No,Additional_Data_Field,ManualCharged,TestTransaction,credit_card_id,trans_date,integrated_machine_id,Auth_no,Response ) Values(" + SaleId + ", " + ShopId + ", '" + text + "' ,'" + text7 + "','" + text2 + "', '" + text3 + "' ,'" + text14 + "','" + Conversions.ToString(Convert.ToDouble(Amount)) + "','" + text4 + "', '" + text10 + "','" + text11 + "' ,'" + text5 + "', '" + text6 + "','' ,'" + text8 + "',''," + Conversions.ToString(0) + "," + Conversions.ToString(0) + "," + Conversions.ToString(CreditcardId) + ",'" + Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy/MM/dd hh:m:ss tt") + "'," + Conversions.ToString(integratedMachine) + ",'','" + ReceivedMessege + "')";
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null));
				object obj = checked(ReceivedMessege.Length - 2);
				string text24 = TrimNonAscii(ReceivedMessege);
				string sQL = "Insert into tblcreditcardinfo(Sale_id,shop_id,Msg_Type_identfr,Trans_Seq_No,Card_No,  Card_exp_date,Card_Holder_name,Amount,Respnc_code,Terminal_ID,Merchant_ID,Approval_code  ,Trans_Ref_no,Trans_Invc_No,Trans_Batch_No,Additional_Data_Field,ManualCharged,TestTransaction,credit_card_id,trans_date,integrated_machine_id,Auth_no,Response ) Values(" + SaleId + ", " + ShopId + ", '" + text + "' ,'" + text7 + "','" + text2 + "', '" + text3 + "' ,'" + text14 + "','" + Conversions.ToString(Convert.ToDouble(Amount)) + "','" + text4 + "', '" + text10 + "','" + text11 + "' ,'" + text5 + "', '" + text6 + "','' ,'" + text8 + "',''," + Conversions.ToString(0) + "," + Conversions.ToString(0) + "," + Conversions.ToString(CreditcardId) + ",'" + Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy/MM/dd hh:m:ss tt") + "'," + Conversions.ToString(integratedMachine) + ",'','" + text24 + "')";
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "INSERT";
				activityLog.TableName = "tblcreditcardinfo";
				activityLog.SQL = sQL;
				activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				activityLog.ShopIDList = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString();
				UtilityDAL.BuildSQLLog(activityLog, trans);
				break;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				throw new Exception(ex6.Message + "From frmccinfo");
			}
		case "R500":
			text = "Settlement";
			text9 = ReceivedMessege.Substring(4, 2);
			text4 = ReceivedMessege.Substring(6, 2);
			text8 = ReceivedMessege.Substring(8, 6);
			text20 = ReceivedMessege.Substring(14, 3);
			text21 = ReceivedMessege.Substring(17, 12);
			break;
		case "R290":
			text = "SALE";
			text4 = ReceivedMessege.Substring(4, 2);
			text5 = ReceivedMessege.Substring(6, 6);
			text7 = ReceivedMessege.Substring(12, 6);
			text8 = ReceivedMessege.Substring(18, 6);
			text9 = ReceivedMessege.Substring(24, 2);
			text10 = ReceivedMessege.Substring(26, 8);
			text11 = ReceivedMessege.Substring(34, 15);
			text16 = ReceivedMessege.Substring(49, 32);
			text17 = ReceivedMessege.Substring(81, 64);
			if (ReceivedMessege.Length > 145)
			{
				text18 = ReceivedMessege.Substring(145, 26);
			}
			break;
		}
	}

	private void BackgroundWorker1_DoWork1(object sender, DoWorkEventArgs e)
	{
		lblMsg.Text = "Processing......";
		if (BackgroundWorker1.CancellationPending)
		{
			e.Cancel = true;
			return;
		}
		try
		{
			ECR eCR = ecr;
			string writedata = Conversions.ToString(ls_data);
			ref string readdata = ref ls_receive;
			ref int status_code = ref li_status;
			string status_remark = Conversions.ToString(ls_status);
			eCR.SendReceive(writedata, ref readdata, ref status_code, ref status_remark, 1000);
			ls_status = status_remark;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ls_receive, "", TextCompare: false) != 0)
			{
				if (IsValidateTrans(ls_receive))
				{
					ProcessReceiveString(ls_receive);
					PnlImage.Visible = true;
					string filename = Application.StartupPath + "\\images\\Check-icon.PNG";
					Image image = Image.FromFile(filename);
					PnlImage.Image = image;
					Status = "OK";
					btnOk.Enabled = true;
					Timer1.Enabled = true;
					Timer1.Start();
				}
				else
				{
					PnlImage.Visible = true;
					string filename2 = Application.StartupPath + "\\images\\cross.jpg";
					Image image2 = Image.FromFile(filename2);
					PnlImage.Image = image2;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			BackgroundWorker1.CancelAsync();
			MessageBox.Show(ex2.Message, "Error!");
			throw new Exception(ex2.Message);
		}
	}

	private void BackgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (e.Cancelled)
		{
			lblMsg.Text = "Invalid Transaction.";
			FillDeclineResponce();
			CCMresponce = string.Empty;
		}
		else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(e.Error != null, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(ls_status, "ENQ failed", TextCompare: false))))
		{
			MessageBox.Show("processing error =");
			Controls.Clear();
			InitializeComponent();
			lblMsg.Text = "Invalid Transaction.";
			FillDeclineResponce();
			CCMresponce = string.Empty;
			ResetButtons();
		}
		else
		{
			txtrecieve = ls_receive;
			lblStatus = Conversions.ToString(ls_status);
			command = Code;
		}
	}

	public bool IsValidateTrans(string ReceivedMessege)
	{
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string left = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string text9 = "";
			string text10 = "";
			string text11 = "";
			string text12 = "";
			string text13 = "";
			string text14 = "";
			string text15 = "";
			string text16 = "";
			string text17 = "";
			string text18 = "";
			string text19 = "";
			string text20 = "";
			string text21 = "";
			ReceivedMessege = ReceivedMessege.Trim();
			text = ReceivedMessege.Substring(0, 4);
			string text22 = text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "R200", TextCompare: false) == 0)
			{
				text6 = ReceivedMessege.Substring(47, 6);
				left = ReceivedMessege.Substring(27, 2);
			}
			else
			{
				switch (text)
				{
				case "R201":
					text6 = ReceivedMessege.Substring(36, 6);
					left = ReceivedMessege.Substring(16, 2);
					break;
				case "R290":
					text6 = ReceivedMessege.Substring(12, 6);
					break;
				case "Q200":
					text6 = ReceivedMessege.Substring(38, 6);
					left = ReceivedMessege.Substring(4, 2);
					break;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "00", TextCompare: false) == 0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			throw new Exception(ex2.Message);
		}
	}

	public static string TrimNonAscii(string value)
	{
		string pattern = "[^ -~]+";
		Regex regex = new Regex(pattern);
		return regex.Replace(value, "");
	}

	public static string GetCardType(string value)
	{
		string text = default(string);
		return value switch
		{
			"01" => "Union Pay Card", 
			"04" => "VISA", 
			"05" => "MASTER", 
			"06" => "DINERS", 
			"07" => "AMEX", 
			"08" => "BANKKARD", 
			"10" => "GENTING CARD", 
			"11" => "JCB", 
			_ => text, 
		};
	}

	public static string GetAppType(string value)
	{
		if (value.Contains("MBBQRPAY"))
		{
			return "MBBQRPAY";
		}
		if (value.Contains("ALIPAY"))
		{
			return "ALIPAY";
		}
		if (value.Contains("WECHAT"))
		{
			return "WECHAT";
		}
		return value;
	}
}
