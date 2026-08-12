using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.HOWebService;
using DAL;
using DAL.MakGlobalService;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPointRedemption : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtPointsAvailable")]
	private TextBox _txtPointsAvailable;

	[AccessedThroughProperty("txtValueAvailable")]
	private TextBox _txtValueAvailable;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("grpRedeemNow")]
	private GroupBox _grpRedeemNow;

	[AccessedThroughProperty("txtRedeemedValue")]
	private TextBox _txtRedeemedValue;

	[AccessedThroughProperty("txtRedeemedPoints")]
	private TextBox _txtRedeemedPoints;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("rdobtnPoints")]
	private RadioButton _rdobtnPoints;

	[AccessedThroughProperty("rdobtnValue")]
	private RadioButton _rdobtnValue;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("btnRedeem")]
	private Button _btnRedeem;

	[AccessedThroughProperty("lblRewriteconnection")]
	private Label _lblRewriteconnection;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TxtBirthdayPoint")]
	private TextBox _TxtBirthdayPoint;

	[AccessedThroughProperty("TxtLoyaltyPoint")]
	private TextBox _TxtLoyaltyPoint;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	private decimal _AvailablePoints;

	private decimal _AvailableValue;

	private int _RedeemedPoints;

	private decimal _RedeemedValue;

	private int _Member_Id;

	private int _Member_Shop_Id;

	private decimal _One_Point_Value;

	private int _Min_Point_forRedemption;

	private string CustomerCardNumber;

	private double MAKCutomerDiscount;

	private decimal _Base_To_Currency;

	private int _BirthdayPoint;

	private string FinjaIntegration;

	private Process OSK;

	private string currentfocusMainScreen;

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

	internal virtual TextBox txtPointsAvailable
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPointsAvailable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPointsAvailable = value;
		}
	}

	internal virtual TextBox txtValueAvailable
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtValueAvailable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtValueAvailable = value;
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

	internal virtual GroupBox grpRedeemNow
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpRedeemNow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpRedeemNow = value;
		}
	}

	internal virtual TextBox txtRedeemedValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRedeemedValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtRedeemedValue_Enter;
			CancelEventHandler value3 = txtRedeemedValue_Validating;
			KeyPressEventHandler value4 = txtRedeemedValue_KeyPress;
			if (_txtRedeemedValue != null)
			{
				_txtRedeemedValue.Enter -= value2;
				_txtRedeemedValue.Validating -= value3;
				_txtRedeemedValue.KeyPress -= value4;
			}
			_txtRedeemedValue = value;
			if (_txtRedeemedValue != null)
			{
				_txtRedeemedValue.Enter += value2;
				_txtRedeemedValue.Validating += value3;
				_txtRedeemedValue.KeyPress += value4;
			}
		}
	}

	internal virtual TextBox txtRedeemedPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRedeemedPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtRedeemedPoints_Enter_1;
			CancelEventHandler value3 = txtRedeemedPoints_Validating;
			KeyPressEventHandler value4 = txtRedeemedPoints_KeyPress;
			if (_txtRedeemedPoints != null)
			{
				_txtRedeemedPoints.Enter -= value2;
				_txtRedeemedPoints.Validating -= value3;
				_txtRedeemedPoints.KeyPress -= value4;
			}
			_txtRedeemedPoints = value;
			if (_txtRedeemedPoints != null)
			{
				_txtRedeemedPoints.Enter += value2;
				_txtRedeemedPoints.Validating += value3;
				_txtRedeemedPoints.KeyPress += value4;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual RadioButton rdobtnPoints
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdobtnPoints;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdobtnPoints_CheckedChanged;
			if (_rdobtnPoints != null)
			{
				_rdobtnPoints.CheckedChanged -= value2;
			}
			_rdobtnPoints = value;
			if (_rdobtnPoints != null)
			{
				_rdobtnPoints.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdobtnValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdobtnValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdobtnValue_CheckedChanged;
			if (_rdobtnValue != null)
			{
				_rdobtnValue.CheckedChanged -= value2;
			}
			_rdobtnValue = value;
			if (_rdobtnValue != null)
			{
				_rdobtnValue.CheckedChanged += value2;
			}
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

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual Button btnRedeem
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRedeem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnRedeem != null)
			{
				_btnRedeem.Click -= value2;
			}
			_btnRedeem = value;
			if (_btnRedeem != null)
			{
				_btnRedeem.Click += value2;
			}
		}
	}

	internal virtual Label lblRewriteconnection
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRewriteconnection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblRewriteconnection = value;
		}
	}

	internal virtual Button btnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click -= value2;
			}
			_btnExitHelp = value;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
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

	internal virtual TextBox TxtBirthdayPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBirthdayPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBirthdayPoint = value;
		}
	}

	internal virtual TextBox TxtLoyaltyPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLoyaltyPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLoyaltyPoint = value;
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

	public decimal AvailablePoints
	{
		get
		{
			return _AvailablePoints;
		}
		set
		{
			_AvailablePoints = value;
		}
	}

	public decimal AvailableValue
	{
		get
		{
			return _AvailableValue;
		}
		set
		{
			_AvailableValue = value;
		}
	}

	public int RedeemedPoints
	{
		get
		{
			return _RedeemedPoints;
		}
		set
		{
			_RedeemedPoints = value;
		}
	}

	public decimal RedeemedValue
	{
		get
		{
			return _RedeemedValue;
		}
		set
		{
			_RedeemedValue = value;
		}
	}

	public int Member_Id
	{
		get
		{
			return _Member_Id;
		}
		set
		{
			_Member_Id = value;
		}
	}

	public int Member_Shop_Id
	{
		get
		{
			return _Member_Shop_Id;
		}
		set
		{
			_Member_Shop_Id = value;
		}
	}

	public decimal One_Point_Value
	{
		get
		{
			return _One_Point_Value;
		}
		set
		{
			_One_Point_Value = value;
		}
	}

	public int Min_Point_forRedemption
	{
		get
		{
			return _Min_Point_forRedemption;
		}
		set
		{
			_Min_Point_forRedemption = value;
		}
	}

	public string Customer_CardNumber
	{
		get
		{
			return CustomerCardNumber;
		}
		set
		{
			CustomerCardNumber = value;
		}
	}

	public double MAKCustomer_discount
	{
		get
		{
			return MAKCutomerDiscount;
		}
		set
		{
			MAKCutomerDiscount = value;
		}
	}

	public decimal Base_To_Currency
	{
		get
		{
			return _Base_To_Currency;
		}
		set
		{
			_Base_To_Currency = value;
		}
	}

	public int BirthdayPoint
	{
		get
		{
			return _BirthdayPoint;
		}
		set
		{
			_BirthdayPoint = value;
		}
	}

	public frmPointRedemption()
	{
		base.KeyDown += frmPointRedemption_KeyDown;
		base.Load += frmFOLineItemConfig_Load;
		__ENCAddToList(this);
		FinjaIntegration = "FALSE";
		currentfocusMainScreen = string.Empty;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.lblRewriteconnection = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtPointsAvailable = new System.Windows.Forms.TextBox();
		this.txtValueAvailable = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.grpRedeemNow = new System.Windows.Forms.GroupBox();
		this.txtRedeemedValue = new System.Windows.Forms.TextBox();
		this.txtRedeemedPoints = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.rdobtnPoints = new System.Windows.Forms.RadioButton();
		this.rdobtnValue = new System.Windows.Forms.RadioButton();
		this.Label4 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.btnRedeem = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TxtBirthdayPoint = new System.Windows.Forms.TextBox();
		this.TxtLoyaltyPoint = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpRedeemNow.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.BackColor = System.Drawing.Color.LightSteelBlue;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.btnExitHelp);
		this.GroupBox1.Controls.Add(this.btnOSK);
		this.GroupBox1.Controls.Add(this.lblRewriteconnection);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.grpRedeemNow);
		this.GroupBox1.Controls.Add(this.Button2);
		this.GroupBox1.Controls.Add(this.btnRedeem);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(3, 4);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(428, 369);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExitHelp;
		location = new System.Drawing.Point(384, 11);
		button.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button2 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button2.Size = size;
		this.btnExitHelp.TabIndex = 13;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnOSK;
		location = new System.Drawing.Point(268, 11);
		button3.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button4 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button4.Size = size;
		this.btnOSK.TabIndex = 12;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.lblRewriteconnection.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
		this.lblRewriteconnection.AutoSize = true;
		this.lblRewriteconnection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblRewriteconnection.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label = this.lblRewriteconnection;
		location = new System.Drawing.Point(8, 338);
		label.Location = location;
		this.lblRewriteconnection.Name = "lblRewriteconnection";
		System.Windows.Forms.Label label2 = this.lblRewriteconnection;
		size = new System.Drawing.Size(306, 26);
		label2.Size = size;
		this.lblRewriteconnection.TabIndex = 4;
		this.lblRewriteconnection.Text = "Connection with the server could not be established.\r\nKindly close candela and rewrite your connection";
		this.lblRewriteconnection.Visible = false;
		this.GroupBox2.Controls.Add(this.txtPointsAvailable);
		this.GroupBox2.Controls.Add(this.txtValueAvailable);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(8, 46);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(416, 60);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 3;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Available Points/Vaue";
		this.txtPointsAvailable.BackColor = System.Drawing.Color.WhiteSmoke;
		this.txtPointsAvailable.Enabled = false;
		this.txtPointsAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtPointsAvailable;
		location = new System.Drawing.Point(79, 20);
		textBox.Location = location;
		this.txtPointsAvailable.Name = "txtPointsAvailable";
		System.Windows.Forms.TextBox textBox2 = this.txtPointsAvailable;
		size = new System.Drawing.Size(115, 33);
		textBox2.Size = size;
		this.txtPointsAvailable.TabIndex = 1;
		this.txtValueAvailable.BackColor = System.Drawing.Color.WhiteSmoke;
		this.txtValueAvailable.Enabled = false;
		this.txtValueAvailable.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtValueAvailable;
		location = new System.Drawing.Point(242, 19);
		textBox3.Location = location;
		this.txtValueAvailable.Name = "txtValueAvailable";
		System.Windows.Forms.TextBox textBox4 = this.txtValueAvailable;
		size = new System.Drawing.Size(168, 33);
		textBox4.Size = size;
		this.txtValueAvailable.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(200, 23);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(37, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Value ";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(37, 26);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(36, 13);
		label6.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Points";
		this.grpRedeemNow.Controls.Add(this.txtRedeemedValue);
		this.grpRedeemNow.Controls.Add(this.txtRedeemedPoints);
		this.grpRedeemNow.Controls.Add(this.Label5);
		this.grpRedeemNow.Controls.Add(this.Label3);
		this.grpRedeemNow.Controls.Add(this.Panel3);
		this.grpRedeemNow.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox5 = this.grpRedeemNow;
		location = new System.Drawing.Point(8, 162);
		groupBox5.Location = location;
		this.grpRedeemNow.Name = "grpRedeemNow";
		System.Windows.Forms.GroupBox groupBox6 = this.grpRedeemNow;
		size = new System.Drawing.Size(416, 152);
		groupBox6.Size = size;
		this.grpRedeemNow.TabIndex = 0;
		this.grpRedeemNow.TabStop = false;
		this.grpRedeemNow.Text = "Redeem Now";
		this.txtRedeemedValue.Enabled = false;
		this.txtRedeemedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtRedeemedValue;
		location = new System.Drawing.Point(105, 103);
		textBox5.Location = location;
		this.txtRedeemedValue.Name = "txtRedeemedValue";
		System.Windows.Forms.TextBox textBox6 = this.txtRedeemedValue;
		size = new System.Drawing.Size(266, 33);
		textBox6.Size = size;
		this.txtRedeemedValue.TabIndex = 3;
		this.txtRedeemedPoints.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtRedeemedPoints;
		location = new System.Drawing.Point(105, 66);
		textBox7.Location = location;
		this.txtRedeemedPoints.Name = "txtRedeemedPoints";
		System.Windows.Forms.TextBox textBox8 = this.txtRedeemedPoints;
		size = new System.Drawing.Size(266, 33);
		textBox8.Size = size;
		this.txtRedeemedPoints.TabIndex = 1;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(37, 107);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(34, 13);
		label8.Size = size;
		this.Label5.TabIndex = 2;
		this.Label5.Text = "Value";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(37, 21);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(62, 13);
		label10.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "Redeem By";
		this.Panel3.Controls.Add(this.Label7);
		this.Panel3.Controls.Add(this.Label6);
		this.Panel3.Controls.Add(this.rdobtnPoints);
		this.Panel3.Controls.Add(this.rdobtnValue);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(106, 15);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(265, 45);
		panel2.Size = size;
		this.Panel3.TabIndex = 1;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(167, 15);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(34, 13);
		label12.Size = size;
		this.Label7.TabIndex = 5;
		this.Label7.Text = "Value";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(57, 15);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(36, 13);
		label14.Size = size;
		this.Label6.TabIndex = 4;
		this.Label6.Text = "Points";
		this.rdobtnPoints.Appearance = System.Windows.Forms.Appearance.Button;
		this.rdobtnPoints.BackColor = System.Drawing.Color.Transparent;
		this.rdobtnPoints.Checked = true;
		this.rdobtnPoints.FlatAppearance.BorderSize = 0;
		this.rdobtnPoints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.RadioButton radioButton = this.rdobtnPoints;
		location = new System.Drawing.Point(12, 4);
		radioButton.Location = location;
		this.rdobtnPoints.Name = "rdobtnPoints";
		System.Windows.Forms.RadioButton radioButton2 = this.rdobtnPoints;
		size = new System.Drawing.Size(40, 35);
		radioButton2.Size = size;
		this.rdobtnPoints.TabIndex = 0;
		this.rdobtnPoints.TabStop = true;
		this.rdobtnPoints.UseVisualStyleBackColor = false;
		this.rdobtnValue.Appearance = System.Windows.Forms.Appearance.Button;
		this.rdobtnValue.BackColor = System.Drawing.Color.Transparent;
		this.rdobtnValue.FlatAppearance.BorderSize = 0;
		this.rdobtnValue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.RadioButton radioButton3 = this.rdobtnValue;
		location = new System.Drawing.Point(121, 4);
		radioButton3.Location = location;
		this.rdobtnValue.Name = "rdobtnValue";
		System.Windows.Forms.RadioButton radioButton4 = this.rdobtnValue;
		size = new System.Drawing.Size(40, 35);
		radioButton4.Size = size;
		this.rdobtnValue.TabIndex = 1;
		this.rdobtnValue.UseVisualStyleBackColor = false;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(37, 70);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(39, 13);
		label16.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = " Points";
		System.Windows.Forms.Button button5 = this.Button2;
		location = new System.Drawing.Point(371, 316);
		button5.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button6 = this.Button2;
		size = new System.Drawing.Size(54, 50);
		button6.Size = size;
		this.Button2.TabIndex = 2;
		this.Button2.Text = "Cancel";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnRedeem;
		location = new System.Drawing.Point(313, 316);
		button7.Location = location;
		this.btnRedeem.Name = "btnRedeem";
		System.Windows.Forms.Button button8 = this.btnRedeem;
		size = new System.Drawing.Size(54, 50);
		button8.Size = size;
		this.btnRedeem.TabIndex = 1;
		this.btnRedeem.Text = "OK";
		this.btnRedeem.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.TxtBirthdayPoint);
		this.GroupBox3.Controls.Add(this.TxtLoyaltyPoint);
		this.GroupBox3.Controls.Add(this.Label8);
		this.GroupBox3.Controls.Add(this.Label9);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(8, 105);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(416, 51);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 14;
		this.GroupBox3.TabStop = false;
		this.TxtBirthdayPoint.BackColor = System.Drawing.Color.WhiteSmoke;
		this.TxtBirthdayPoint.Enabled = false;
		this.TxtBirthdayPoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox txtBirthdayPoint = this.TxtBirthdayPoint;
		location = new System.Drawing.Point(79, 14);
		txtBirthdayPoint.Location = location;
		this.TxtBirthdayPoint.Name = "TxtBirthdayPoint";
		System.Windows.Forms.TextBox txtBirthdayPoint2 = this.TxtBirthdayPoint;
		size = new System.Drawing.Size(115, 33);
		txtBirthdayPoint2.Size = size;
		this.TxtBirthdayPoint.TabIndex = 1;
		this.TxtLoyaltyPoint.BackColor = System.Drawing.Color.WhiteSmoke;
		this.TxtLoyaltyPoint.Enabled = false;
		this.TxtLoyaltyPoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox txtLoyaltyPoint = this.TxtLoyaltyPoint;
		location = new System.Drawing.Point(242, 12);
		txtLoyaltyPoint.Location = location;
		this.TxtLoyaltyPoint.Name = "TxtLoyaltyPoint";
		System.Windows.Forms.TextBox txtLoyaltyPoint2 = this.TxtLoyaltyPoint;
		size = new System.Drawing.Size(168, 33);
		txtLoyaltyPoint2.Size = size;
		this.TxtLoyaltyPoint.TabIndex = 3;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label8;
		location = new System.Drawing.Point(200, 23);
		label17.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label18 = this.Label8;
		size = new System.Drawing.Size(40, 13);
		label18.Size = size;
		this.Label8.TabIndex = 2;
		this.Label8.Text = "Loyalty";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label9;
		location = new System.Drawing.Point(26, 23);
		label19.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label20 = this.Label9;
		size = new System.Drawing.Size(45, 13);
		label20.Size = size;
		this.Label9.TabIndex = 0;
		this.Label9.Text = "Birthday";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Black;
		size = new System.Drawing.Size(435, 377);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPointRedemption";
		this.Text = "Points Redemption";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpRedeemNow.ResumeLayout(false);
		this.grpRedeemNow.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		RedeemedPoints = 0;
		RedeemedValue = 0m;
		Close();
	}

	private void rdobtnPoints_CheckedChanged(object sender, EventArgs e)
	{
		txtRedeemedPoints.Text = "";
		txtRedeemedValue.Text = "";
		if (rdobtnPoints.Checked)
		{
			txtRedeemedPoints.Enabled = true;
			txtRedeemedValue.Enabled = false;
			rdobtnPoints.Image = Image.FromFile(Application.StartupPath + "\\Images\\check_radiobutton.png");
		}
		else
		{
			txtRedeemedPoints.Enabled = false;
			txtRedeemedValue.Enabled = true;
			rdobtnPoints.Image = Image.FromFile(Application.StartupPath + "\\Images\\uncheck_radiobutton.png");
		}
	}

	private void frmPointRedemption_KeyDown(object sender, KeyEventArgs e)
	{
		if (OSK != null)
		{
			if ((!OSK.HasExited && e.KeyCode == Keys.Escape) ? true : false)
			{
				try
				{
					OSK.Kill();
					OSK.Close();
					OSK = null;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
		}
		else if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
		if (e.KeyCode == Keys.Return)
		{
			if (rdobtnPoints.Checked)
			{
				ValidatePoints();
			}
			else
			{
				ValidateValue();
			}
			Button1_Click(null, null);
		}
	}

	private void frmFOLineItemConfig_Load(object sender, EventArgs e)
	{
		try
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ConfigurationManager.GetSection("applicationSettings/DAL.My.MySettings"));
			try
			{
				FinjaIntegration = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (objectValue == null)
			{
				lblRewriteconnection.Visible = true;
				btnRedeem.Enabled = false;
				GroupBox groupBox = GroupBox1;
				Size size = new Size(428, 380);
				groupBox.Size = size;
				size = new Size(435, 388);
				Size = size;
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("extIntegClubLoyalty").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				MAKCutomerDiscount = 0.0;
				IsDicountCustomer(Customer_CardNumber);
				if (MAKCutomerDiscount > 0.0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("This is a discount customer");
					Close();
				}
				else
				{
					FetchCustomerPointsFromMAKApi(Customer_CardNumber);
				}
				lblRewriteconnection.Visible = false;
				btnRedeem.Enabled = true;
			}
			else
			{
				FetchCustomerPointsFromServer();
			}
			txtRedeemedPoints.Focus();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("extIntegClubLoyalty").ToString().ToUpper(), "TRUE", TextCompare: false) != 0 && !ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
			{
				lblRewriteconnection.Visible = false;
				btnRedeem.Enabled = true;
			}
			btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
			btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard_popups.jpg");
			rdobtnPoints.Image = Image.FromFile(Application.StartupPath + "\\Images\\check_radiobutton.png");
			rdobtnValue.Image = Image.FromFile(Application.StartupPath + "\\Images\\uncheck_radiobutton.png");
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	public void FetchCustomerPointsFromServer(bool isShowError = false)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		try
		{
			empty = " declare @cboBirthdayId int  select @cboBirthdayId = CboID from cbotablecollection where cboTableName = 'cboPointsType' and ENGL_US = 'Birthday'  declare @BirthdayPoints numeric(18,4),@LoyaltyPoints numeric(18,4)  set @BirthdayPoints = (SELECT     SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0) AS POINTS_AVAILABLE  FROM         tblMemberPointsEarnings AS TBLPOINTSEARN    LEFT OUTER JOIN  (SELECT     SUM(ISNULL(Redeemed_points, 0)) AS REDEEMED_POINTS, member_id,  Member_Shop_Id  FROM          tblMemberPointsRedeemed AS TBLPOINTSREDEEM where Points_Type = @cboBirthdayId   GROUP BY member_id, Member_Shop_Id) AS POINTRED ON TBLPOINTSEARN.Member_Id = POINTRED.member_id AND  TBLPOINTSEARN.Member_Shop_Id = POINTRED.Member_Shop_Id  WHERE     (TBLPOINTSEARN.Member_Id = " + Conversions.ToString(Member_Id) + ") AND (TBLPOINTSEARN.Member_Shop_Id = " + Conversions.ToString(Member_Shop_Id) + " ) and (TBLPOINTSEARN.Points_Type = @cboBirthdayId)  GROUP BY TBLPOINTSEARN.Member_Id, POINTRED.REDEEMED_POINTS) ";
			empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(empty, Interaction.IIf(Operators.CompareString(FinjaIntegration, "TRUE", TextCompare: false) == 0, "SELECT SUM(convert( numeric(9,2),ISNULL(TBLPOINTSEARN.earned_points, 0))) - convert( numeric(9,2),ISNULL(POINTRED.REDEEMED_POINTS, 0)) AS POINTS_AVAILABLE, ", " SELECT     SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0) AS POINTS_AVAILABLE, ")), Interaction.IIf(Operators.CompareString(FinjaIntegration, "TRUE", TextCompare: false) == 0, "(SUM(convert( numeric(9,2),ISNULL(TBLPOINTSEARN.earned_points, 0))) -convert( numeric(9,2),ISNULL(POINTRED.REDEEMED_POINTS, 0))) * ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS VALUE_AVAILABLE, ", " (SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0))*isnull(tblDefGroupPolicy.One_point_equal,0) AS VALUE_AVAILABLE, ")), " TBLPOINTSEARN.Member_Id, tblDefGroupPolicy.One_point_equal ,isnull(@BirthdayPoints,0) as BirthdayPoint "), " FROM         tblMemberPointsEarnings AS TBLPOINTSEARN INNER JOIN "), " tblMemberInfo ON TBLPOINTSEARN.Member_Id = tblMemberInfo.member_id AND  "), " TBLPOINTSEARN.Member_Shop_Id = tblMemberInfo.shop_id INNER JOIN "), " tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN "), " tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id LEFT OUTER JOIN "), " (SELECT     SUM(ISNULL(Redeemed_points, 0)) AS REDEEMED_POINTS, SUM(ISNULL(Redeemed_points_value, 0)) AS REDEEMED_VAL, member_id, "), " Member_Shop_Id FROM          tblMemberPointsRedeemed AS TBLPOINTSREDEEM "), " GROUP BY member_id, Member_Shop_Id) AS POINTRED ON TBLPOINTSEARN.Member_Id = POINTRED.member_id AND "), " TBLPOINTSEARN.Member_Shop_Id = POINTRED.Member_Shop_Id "), " WHERE     (TBLPOINTSEARN.Member_Id = "), Member_Id), ") AND (TBLPOINTSEARN.Member_Shop_Id = "), Member_Shop_Id), " ) "), " GROUP BY TBLPOINTSEARN.Member_Id, POINTRED.REDEEMED_POINTS, POINTRED.REDEEMED_VAL, tblDefGroupPolicy.One_point_equal"));
			if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
			{
				dataTable = new DALReports().GetDataTable(empty);
			}
			else
			{
				Service service = new Service();
				dataTable = service.GetCustomerPoints(empty);
			}
			if (dataTable.Rows.Count <= 0)
			{
				AvailablePoints = 0m;
				AvailableValue = 0m;
				BirthdayPoint = 0;
			}
			else
			{
				AvailablePoints = Conversions.ToDecimal(Interaction.IIf(decimal.Compare(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POINTS_AVAILABLE"])), new decimal(Conversions.ToInteger(dataTable.Rows[0]["POINTS_AVAILABLE"]))) == 0, Conversions.ToInteger(dataTable.Rows[0]["POINTS_AVAILABLE"]), Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POINTS_AVAILABLE"]))));
				AvailableValue = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["VALUE_AVAILABLE"]));
				txtPointsAvailable.Text = Conversions.ToString(AvailablePoints);
				txtValueAvailable.Text = Conversions.ToString(AvailableValue);
				object left = Conversions.ToInteger(dataTable.Rows[0]["BirthdayPoint"]);
				if (Operators.ConditionalCompareObjectGreaterEqual(left, 0, TextCompare: false))
				{
					TxtBirthdayPoint.Text = Conversions.ToString(Interaction.IIf(decimal.Compare(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["BirthdayPoint"])), new decimal(Conversions.ToInteger(dataTable.Rows[0]["BirthdayPoint"]))) == 0, Conversions.ToInteger(dataTable.Rows[0]["BirthdayPoint"]), Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["BirthdayPoint"]))));
					BirthdayPoint = Conversions.ToInteger(Interaction.IIf(decimal.Compare(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["BirthdayPoint"])), new decimal(Conversions.ToInteger(dataTable.Rows[0]["BirthdayPoint"]))) == 0, Conversions.ToInteger(dataTable.Rows[0]["BirthdayPoint"]), Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["BirthdayPoint"]))));
					TxtLoyaltyPoint.Text = Conversions.ToString(Math.Abs(Convert.ToInt32(decimal.Subtract(AvailablePoints, Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["BirthdayPoint"]))))));
				}
				else
				{
					TxtLoyaltyPoint.Text = Conversions.ToString(AvailablePoints);
					TxtBirthdayPoint.Text = Conversions.ToString(0);
					BirthdayPoint = 0;
				}
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				object right = Convert.ToInt32(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "Shop_Default_Currency"));
				string strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select * from tblcurrencyrates where currency_id = ", right), " and End_date is null"));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null)
				{
					Base_To_Currency = Conversions.ToDecimal(dataRow["Base_to_Currency"]);
					AvailableValue = Conversions.ToDecimal(Operators.MultiplyObject(AvailableValue, dataRow["Base_to_Currency"]));
					txtValueAvailable.Text = Conversions.ToString(AvailableValue);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (!isShowError)
			{
				MessageBox.Show("Error While connecting to Server, either provided server connection is wrong or server/client or both are not connected with WAN", "Connection problem", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			Close();
			ProjectData.ClearProjectError();
		}
	}

	public void ValidateCustomerPointsForReturnEdit(int SaleId, int ShopId)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		try
		{
			empty = "SELECT     SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0) AS POINTS_AVAILABLE,                        (SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0)) * ISNULL(tblDefGroupPolicy.One_point_equal, 0)                        AS VALUE_AVAILABLE, TBLPOINTSEARN.Member_Id, tblDefGroupPolicy.One_point_equal FROM         tblMemberPointsEarnings AS TBLPOINTSEARN INNER JOIN                       tblMemberInfo ON TBLPOINTSEARN.Member_Id = tblMemberInfo.member_id AND TBLPOINTSEARN.Member_Shop_Id = tblMemberInfo.shop_id INNER JOIN                       tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN                       tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id LEFT OUTER JOIN                           (SELECT     SUM(ISNULL(Redeemed_points, 0)) AS REDEEMED_POINTS, SUM(ISNULL(Redeemed_points_value, 0)) AS REDEEMED_VAL, member_id,                                                     Member_Shop_Id                             FROM          tblMemberPointsRedeemed AS TBLPOINTSREDEEM where (TBLPOINTSREDEEM.Sale_id<>" + Conversions.ToString(SaleId) + " and TBLPOINTSREDEEM.shop_id=" + Conversions.ToString(ShopId) + ")                             GROUP BY member_id, Member_Shop_Id) AS POINTRED ON TBLPOINTSEARN.Member_Id = POINTRED.member_id AND                        TBLPOINTSEARN.Member_Shop_Id = POINTRED.Member_Shop_Id  WHERE     (TBLPOINTSEARN.Member_Id = " + Conversions.ToString(Member_Id) + ") AND (TBLPOINTSEARN.Member_Shop_Id = " + Conversions.ToString(Member_Shop_Id) + ") and (TBLPOINTSEARN.sale_id<>" + Conversions.ToString(SaleId) + " and TBLPOINTSEARN.shop_id=" + Conversions.ToString(ShopId) + ")  GROUP BY TBLPOINTSEARN.Member_Id, POINTRED.REDEEMED_POINTS, POINTRED.REDEEMED_VAL, tblDefGroupPolicy.One_point_equal";
			if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
			{
				dataTable = new DALReports().GetDataTable(empty);
			}
			else
			{
				Service service = new Service();
				dataTable = service.GetCustomerPoints(empty);
			}
			if (dataTable.Rows.Count <= 0)
			{
				AvailablePoints = 0m;
				AvailableValue = 0m;
				return;
			}
			AvailablePoints = new decimal(Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POINTS_AVAILABLE"])));
			AvailableValue = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["VALUE_AVAILABLE"]));
			txtPointsAvailable.Text = Conversions.ToString(AvailablePoints);
			txtValueAvailable.Text = Conversions.ToString(AvailableValue);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error While connecting to Server, either provided server connection is wrong or server/client or both are not connected with WAN", "Connection problem", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Close();
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtRedeemedPoints.Text.Length <= 0 || txtValueAvailable.Text.Length <= 0)
			{
				MessageBox.Show("Points and value can't be empty", "No Input given", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if ((txtRedeemedPoints.Text.Length > 0 && txtRedeemedPoints.Text.IndexOf(".", 0) > 0) ? true : false)
			{
				MessageBox.Show("Points can't be in decimal", "decimal not allowed", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("extIntegClubLoyalty").ToString().ToUpper(), "FALSE", TextCompare: false) == 0 && decimal.Compare(Convert.ToDecimal(txtPointsAvailable.Text), new decimal(_Min_Point_forRedemption)) < 0)
			{
				MessageBox.Show("Your available points are still less than the \"Minimum Points required for Redemption\", so you cannot redeem the points right now.", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				RedeemedPoints = 0;
				RedeemedValue = 0m;
			}
			else if ((rdobtnPoints.Checked && decimal.Compare(Convert.ToDecimal(txtRedeemedPoints.Text), Convert.ToDecimal(txtPointsAvailable.Text)) > 0) ? true : false)
			{
				MessageBox.Show("Redemption points can't be greater than available points", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				RedeemedPoints = 0;
				RedeemedValue = 0m;
			}
			else if ((rdobtnValue.Checked && Convert.ToDouble(txtRedeemedValue.Text) > Convert.ToDouble(txtValueAvailable.Text)) ? true : false)
			{
				MessageBox.Show("Redemption Value can't be greater than available Value", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				RedeemedPoints = 0;
				RedeemedValue = 0m;
			}
			else
			{
				RedeemedPoints = Convert.ToInt32(Convert.ToDecimal(txtRedeemedPoints.Text));
				RedeemedValue = Convert.ToDecimal(txtRedeemedValue.Text);
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error" + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtRedeemedPoints_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!Versioned.IsNumeric(e.KeyChar))
		{
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
			}
			else
			{
				e.Handled = true;
			}
		}
	}

	private void txtRedeemedPoints_Validating(object sender, CancelEventArgs e)
	{
		ValidatePoints();
	}

	private void txtRedeemedValue_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!Versioned.IsNumeric(e.KeyChar))
		{
			if ((e.KeyChar == '.') | (e.KeyChar == '\b'))
			{
				e.Handled = false;
			}
			else
			{
				e.Handled = true;
			}
		}
	}

	private void txtRedeemedValue_Validating(object sender, CancelEventArgs e)
	{
		ValidateValue();
	}

	private void ValidateValue()
	{
		try
		{
			if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (decimal.Compare(Base_To_Currency, 0m) != 0))
			{
				object left = Math.Round(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(txtRedeemedValue.Text, "", TextCompare: false) == 0, 0, txtRedeemedValue.Text))), 4);
				txtRedeemedPoints.Text = Conversions.ToString(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
				{
					Operators.MultiplyObject(Operators.DivideObject(left, One_Point_Value), decimal.Divide(1m, Base_To_Currency)),
					0
				}, null, null, null));
			}
			else
			{
				txtRedeemedPoints.Text = Conversions.ToString(Math.Round(decimal.Divide(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(txtRedeemedValue.Text, "", TextCompare: false) == 0, 0, txtRedeemedValue.Text))), One_Point_Value), 0));
				txtRedeemedValue.Text = Conversions.ToString(decimal.Multiply(Convert.ToDecimal(txtRedeemedPoints.Text), One_Point_Value));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error" + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ValidatePoints()
	{
		try
		{
			if (Operators.CompareString(txtRedeemedPoints.Text, "", TextCompare: false) == 0)
			{
				txtRedeemedPoints.Text = Conversions.ToString(0);
			}
			txtRedeemedPoints.Text = Conversions.ToString(Convert.ToDecimal(txtRedeemedPoints.Text));
			txtRedeemedValue.Text = Conversions.ToString(decimal.Multiply(Convert.ToDecimal(txtRedeemedPoints.Text), One_Point_Value));
			if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0) & (decimal.Compare(Base_To_Currency, 0m) != 0))
			{
				txtRedeemedValue.Text = Conversions.ToString(decimal.Multiply(Convert.ToDecimal(txtRedeemedValue.Text), Base_To_Currency));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error" + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdobtnValue_CheckedChanged(object sender, EventArgs e)
	{
		txtRedeemedPoints.Text = "";
		txtRedeemedValue.Text = "";
		if (rdobtnValue.Checked)
		{
			txtRedeemedPoints.Enabled = false;
			txtRedeemedValue.Enabled = true;
			rdobtnValue.Image = Image.FromFile(Application.StartupPath + "\\Images\\check_radiobutton.png");
		}
		else
		{
			txtRedeemedPoints.Enabled = true;
			txtRedeemedValue.Enabled = false;
			rdobtnValue.Image = Image.FromFile(Application.StartupPath + "\\Images\\uncheck_radiobutton.png");
		}
	}

	private void txtRedeemedPoints_Enter_1(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtRedeemedPoints";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtRedeemedValue_Enter(object sender, EventArgs e)
	{
		try
		{
			currentfocusMainScreen = "txtRedeemedValue";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExitHelp_Click(object sender, EventArgs e)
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

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			if (Operators.CompareString(currentfocusMainScreen, "txtRedeemedPoints", TextCompare: false) == 0)
			{
				txtRedeemedPoints.Focus();
			}
			else if (Operators.CompareString(currentfocusMainScreen, "txtRedeemedValue", TextCompare: false) == 0)
			{
				txtRedeemedValue.Focus();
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

	public void FetchCustomerPointsFromMAKApi(string CardNumber)
	{
		try
		{
			OutletsWSSoapClient outletsWSSoapClient = new OutletsWSSoapClient();
			object instance = outletsWSSoapClient.PointsBalanceInquiry(CardNumber);
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(instance, null, "Response", new object[0], null, null, null), "Sucess: ", TextCompare: false))
			{
				IsDicountCustomer(CardNumber);
				AvailablePoints = new decimal(Convert.ToInt64(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PointsBalance", new object[0], null, null, null))));
				AvailableValue = new decimal(Convert.ToInt64(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PointsValue", new object[0], null, null, null))));
				txtPointsAvailable.Text = Conversions.ToString(AvailablePoints);
				txtValueAvailable.Text = Conversions.ToString(AvailableValue);
				if ((Convert.ToInt64(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PointsBalance", new object[0], null, null, null))) == 0) & (Convert.ToInt64(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PointsValue", new object[0], null, null, null))) == 0))
				{
					One_Point_Value = 0m;
				}
				else
				{
					One_Point_Value = decimal.Divide(AvailablePoints, AvailableValue);
				}
			}
			else if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(instance, null, "Response", new object[0], null, null, null), "Error : Invalid Card", TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Invalid Customer Card Number");
				AvailablePoints = 0m;
				AvailableValue = 0m;
				txtPointsAvailable.Text = Conversions.ToString(0);
				txtValueAvailable.Text = Conversions.ToString(0);
				One_Point_Value = 0m;
			}
			else
			{
				AvailablePoints = 0m;
				AvailableValue = 0m;
				txtPointsAvailable.Text = Conversions.ToString(0);
				txtValueAvailable.Text = Conversions.ToString(0);
				One_Point_Value = 0m;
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

	public void IsDicountCustomer(string CardNumber)
	{
		try
		{
			OutletsWSSoapClient outletsWSSoapClient = new OutletsWSSoapClient();
			object instance = outletsWSSoapClient.CardValidation(CardNumber);
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(instance, null, "ResponseCode", new object[0], null, null, null), "1", TextCompare: false))
			{
				MAKCutomerDiscount = Conversions.ToDouble(Interaction.IIf(Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(instance, null, "DiscountPercentage", new object[0], null, null, null), "0", TextCompare: false), 0, Conversion.Val(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "DiscountPercentage", new object[0], null, null, null)))));
			}
			else if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(instance, null, "Response", new object[0], null, null, null), "Error : Invalid Card", TextCompare: false))
			{
				MAKCutomerDiscount = 0.0;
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
