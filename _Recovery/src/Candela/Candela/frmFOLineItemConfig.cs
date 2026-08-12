using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmFOLineItemConfig : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("txtPointsAvailable")]
	private TextBox _txtPointsAvailable;

	[AccessedThroughProperty("txtValueAvailable")]
	private TextBox _txtValueAvailable;

	[AccessedThroughProperty("txtRedeemedValue")]
	private TextBox _txtRedeemedValue;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtRedeemedPoints")]
	private TextBox _txtRedeemedPoints;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("rdobtnPoints")]
	private RadioButton _rdobtnPoints;

	[AccessedThroughProperty("rdobtnValue")]
	private RadioButton _rdobtnValue;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("grpRedeemNow")]
	private GroupBox _grpRedeemNow;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	private int _AvailablePoints;

	private decimal _AvailableValue;

	private int _RedeemedPoints;

	private int _RedeemedValue;

	private int _Member_Id;

	private int _Member_Shop_Id;

	private decimal _One_Point_Value;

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
			KeyPressEventHandler value2 = txtRedeemedValue_KeyPress;
			EventHandler value3 = txtRedeemedValue_Validated;
			if (_txtRedeemedValue != null)
			{
				_txtRedeemedValue.KeyPress -= value2;
				_txtRedeemedValue.Validated -= value3;
			}
			_txtRedeemedValue = value;
			if (_txtRedeemedValue != null)
			{
				_txtRedeemedValue.KeyPress += value2;
				_txtRedeemedValue.Validated += value3;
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
			KeyPressEventHandler value2 = txtRedeemedPoints_KeyPress;
			MouseEventHandler value3 = txtRedeemedPoints_MouseDown;
			if (_txtRedeemedPoints != null)
			{
				_txtRedeemedPoints.KeyPress -= value2;
				_txtRedeemedPoints.MouseDown -= value3;
			}
			_txtRedeemedPoints = value;
			if (_txtRedeemedPoints != null)
			{
				_txtRedeemedPoints.KeyPress += value2;
				_txtRedeemedPoints.MouseDown += value3;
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
			EventHandler value2 = RadioButton2_CheckedChanged;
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

	public int AvailablePoints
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
			return new decimal(_RedeemedValue);
		}
		set
		{
			_RedeemedValue = Convert.ToInt32(value);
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

	[DebuggerNonUserCode]
	public frmFOLineItemConfig()
	{
		base.Load += frmFOLineItemConfig_Load;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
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
		this.rdobtnPoints = new System.Windows.Forms.RadioButton();
		this.rdobtnValue = new System.Windows.Forms.RadioButton();
		this.Label4 = new System.Windows.Forms.Label();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.grpRedeemNow.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.grpRedeemNow);
		this.GroupBox1.Controls.Add(this.Button2);
		this.GroupBox1.Controls.Add(this.Button1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(1, 2);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(329, 202);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox2.Controls.Add(this.txtPointsAvailable);
		this.GroupBox2.Controls.Add(this.txtValueAvailable);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(8, 10);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(315, 49);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Avialable Points/Vaue";
		this.txtPointsAvailable.BackColor = System.Drawing.Color.WhiteSmoke;
		this.txtPointsAvailable.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtPointsAvailable;
		location = new System.Drawing.Point(92, 20);
		textBox.Location = location;
		this.txtPointsAvailable.Name = "txtPointsAvailable";
		System.Windows.Forms.TextBox textBox2 = this.txtPointsAvailable;
		size = new System.Drawing.Size(76, 20);
		textBox2.Size = size;
		this.txtPointsAvailable.TabIndex = 4;
		this.txtValueAvailable.BackColor = System.Drawing.Color.WhiteSmoke;
		this.txtValueAvailable.Enabled = false;
		System.Windows.Forms.TextBox textBox3 = this.txtValueAvailable;
		location = new System.Drawing.Point(221, 19);
		textBox3.Location = location;
		this.txtValueAvailable.Name = "txtValueAvailable";
		System.Windows.Forms.TextBox textBox4 = this.txtValueAvailable;
		size = new System.Drawing.Size(88, 20);
		textBox4.Size = size;
		this.txtValueAvailable.TabIndex = 5;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(178, 23);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(37, 13);
		label2.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Value ";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(44, 26);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(36, 13);
		label4.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Points";
		this.grpRedeemNow.Controls.Add(this.txtRedeemedValue);
		this.grpRedeemNow.Controls.Add(this.txtRedeemedPoints);
		this.grpRedeemNow.Controls.Add(this.Label5);
		this.grpRedeemNow.Controls.Add(this.Label3);
		this.grpRedeemNow.Controls.Add(this.Panel3);
		this.grpRedeemNow.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox5 = this.grpRedeemNow;
		location = new System.Drawing.Point(8, 64);
		groupBox5.Location = location;
		this.grpRedeemNow.Name = "grpRedeemNow";
		System.Windows.Forms.GroupBox groupBox6 = this.grpRedeemNow;
		size = new System.Drawing.Size(315, 102);
		groupBox6.Size = size;
		this.grpRedeemNow.TabIndex = 1;
		this.grpRedeemNow.TabStop = false;
		this.grpRedeemNow.Text = "Redeem Now";
		this.txtRedeemedValue.Enabled = false;
		System.Windows.Forms.TextBox textBox5 = this.txtRedeemedValue;
		location = new System.Drawing.Point(161, 67);
		textBox5.Location = location;
		this.txtRedeemedValue.Name = "txtRedeemedValue";
		System.Windows.Forms.TextBox textBox6 = this.txtRedeemedValue;
		size = new System.Drawing.Size(103, 20);
		textBox6.Size = size;
		this.txtRedeemedValue.TabIndex = 8;
		System.Windows.Forms.TextBox textBox7 = this.txtRedeemedPoints;
		location = new System.Drawing.Point(161, 39);
		textBox7.Location = location;
		this.txtRedeemedPoints.Name = "txtRedeemedPoints";
		System.Windows.Forms.TextBox textBox8 = this.txtRedeemedPoints;
		size = new System.Drawing.Size(103, 20);
		textBox8.Size = size;
		this.txtRedeemedPoints.TabIndex = 6;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(107, 71);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(34, 13);
		label6.Size = size;
		this.Label5.TabIndex = 7;
		this.Label5.Text = "Value";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(5, 17);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(62, 13);
		label8.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "Redeem By";
		this.Panel3.Controls.Add(this.rdobtnPoints);
		this.Panel3.Controls.Add(this.rdobtnValue);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(11, 35);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(77, 55);
		panel2.Size = size;
		this.Panel3.TabIndex = 4;
		this.rdobtnPoints.AutoSize = true;
		this.rdobtnPoints.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rdobtnPoints;
		location = new System.Drawing.Point(12, 7);
		radioButton.Location = location;
		this.rdobtnPoints.Name = "rdobtnPoints";
		System.Windows.Forms.RadioButton radioButton2 = this.rdobtnPoints;
		size = new System.Drawing.Size(54, 17);
		radioButton2.Size = size;
		this.rdobtnPoints.TabIndex = 0;
		this.rdobtnPoints.TabStop = true;
		this.rdobtnPoints.Text = "Points";
		this.rdobtnPoints.UseVisualStyleBackColor = true;
		this.rdobtnValue.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdobtnValue;
		location = new System.Drawing.Point(12, 32);
		radioButton3.Location = location;
		this.rdobtnValue.Name = "rdobtnValue";
		System.Windows.Forms.RadioButton radioButton4 = this.rdobtnValue;
		size = new System.Drawing.Size(52, 17);
		radioButton4.Size = size;
		this.rdobtnValue.TabIndex = 1;
		this.rdobtnValue.Text = "Value";
		this.rdobtnValue.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(107, 42);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(39, 13);
		label10.Size = size;
		this.Label4.TabIndex = 5;
		this.Label4.Text = " Points";
		System.Windows.Forms.Button button = this.Button2;
		location = new System.Drawing.Point(254, 172);
		button.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button2 = this.Button2;
		size = new System.Drawing.Size(70, 23);
		button2.Size = size;
		this.Button2.TabIndex = 1;
		this.Button2.Text = "Cancel";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(169, 172);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(67, 23);
		button4.Size = size;
		this.Button1.TabIndex = 0;
		this.Button1.Text = "Redeem";
		this.Button1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(332, 204);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.GroupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "frmFOLineItemConfig";
		this.Text = "frmFOLineItemConfig";
		this.TransparencyKey = System.Drawing.Color.FromArgb(224, 224, 224);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.grpRedeemNow.ResumeLayout(false);
		this.grpRedeemNow.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.ResumeLayout(false);
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		RedeemedPoints = 0;
		RedeemedValue = 0m;
		Close();
	}

	private void RadioButton2_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void rdobtnPoints_CheckedChanged(object sender, EventArgs e)
	{
		if (rdobtnPoints.Checked)
		{
			txtRedeemedPoints.Enabled = true;
			txtRedeemedValue.Enabled = false;
		}
		else
		{
			txtRedeemedPoints.Enabled = false;
			txtRedeemedValue.Enabled = true;
		}
	}

	private void frmFOLineItemConfig_Load(object sender, EventArgs e)
	{
		try
		{
			FetchCustomerPointsFromServer();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void FetchCustomerPointsFromServer()
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		try
		{
			empty = "SELECT SUM(ISNULL(TBLPOINTSEARN.EARNED_POINTS,0))-ISNULL(POINTRED.REDEEMED_POINTS,0) AS POINTS_AVAILABLE,  SUM(ISNULL(TBLPOINTSEARN.EARNED_POINTS_VALUE,0))-ISNULL(POINTRED.REDEEMED_VAL,0) VALUE_AVAILABLE,  TBLPOINTSEARN.MEMBER_ID FROM tblMemberPointsEarnings TBLPOINTSEARN LEFT OUTER JOIN (\t SELECT SUM(ISNULL(TBLPOINTSREDEEM.REDEEMED_POINTS,0)) AS REDEEMED_POINTS,  SUM(ISNULL(TBLPOINTSREDEEM.REDEEMED_POINTS_VALUE,0)) REDEEMED_VAL,TBLPOINTSREDEEM.MEMBER_ID, TBLPOINTSREDEEM.MEMBER_shop_ID    FROM TBLMEMBERPOINTSREDEEMED TBLPOINTSREDEEM  GROUP BY TBLPOINTSREDEEM.MEMBER_ID, TBLPOINTSREDEEM.Member_Shop_Id  ) POINTRED ON TBLPOINTSEARN.MEMBER_ID=POINTRED.MEMBER_ID  AND  TBLPOINTSEARN.MEMBER_shop_ID=POINTRED.MEMBER_shop_ID  WHERE TBLPOINTSEARN.MEMBER_ID = " + Conversions.ToString(Member_Id) + " AND TBLPOINTSEARN.Member_Shop_Id=" + Conversions.ToString(Member_Shop_Id) + "  GROUP BY TBLPOINTSEARN.MEMBER_ID,POINTRED.REDEEMED_POINTS,POINTRED.REDEEMED_VAL ";
			string connectionString = ConfigurationManager.ConnectionStrings["CON_STR_HO"].ConnectionString;
			dataTable = new DALReports().ReturnDataTableFromServer(empty, connectionString);
			if (dataTable.Rows.Count <= 0)
			{
				AvailablePoints = 0;
				AvailableValue = 0m;
				return;
			}
			AvailablePoints = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POINTS_AVAILABLE"])));
			AvailableValue = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["VALUE_AVAILABLE"]));
			txtPointsAvailable.Text = Conversions.ToString(AvailablePoints);
			txtValueAvailable.Text = Conversions.ToString(AvailableValue);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error while Fetching Points From Server");
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if ((rdobtnPoints.Checked && Convert.ToInt64(txtRedeemedPoints.Text) > Convert.ToInt64(txtPointsAvailable.Text)) ? true : false)
			{
				MessageBox.Show("Redemption points can't be greater than available points");
				RedeemedPoints = 0;
				RedeemedValue = 0m;
			}
			else if ((rdobtnValue.Checked && Convert.ToInt64(txtRedeemedValue.Text) > Convert.ToInt64(txtValueAvailable.Text)) ? true : false)
			{
				MessageBox.Show("Redemption points can't be greater than available Value");
				RedeemedPoints = 0;
				RedeemedValue = 0m;
			}
			else
			{
				RedeemedPoints = checked((int)Convert.ToInt64(txtRedeemedPoints.Text));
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
	}

	private void txtRedeemedValue_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void txtRedeemedPoints_MouseDown(object sender, MouseEventArgs e)
	{
		txtRedeemedValue.Text = Conversions.ToString(decimal.Multiply(new decimal(Convert.ToInt64(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(txtRedeemedPoints.Text, "", TextCompare: false) == 0, 0, txtRedeemedPoints.Text)))), One_Point_Value));
	}

	private void txtRedeemedValue_Validated(object sender, EventArgs e)
	{
		txtRedeemedPoints.Text = Conversions.ToString(Math.Round(decimal.Divide(new decimal(Convert.ToInt64(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(txtRedeemedValue.Text, "", TextCompare: false) == 0, 0, txtRedeemedValue.Text)))), One_Point_Value), 2));
	}
}
