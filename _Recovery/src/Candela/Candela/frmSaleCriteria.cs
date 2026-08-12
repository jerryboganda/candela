using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSaleCriteria : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btn_Ok")]
	private Button _btn_Ok;

	[AccessedThroughProperty("chkAvg")]
	private CheckBox _chkAvg;

	[AccessedThroughProperty("cmbDays")]
	private ComboBox _cmbDays;

	[AccessedThroughProperty("txtAvg")]
	private TextBox _txtAvg;

	[AccessedThroughProperty("lblWeekDay")]
	private Label _lblWeekDay;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lblIncrease")]
	private Label _lblIncrease;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("GroupBoxSalesDays")]
	private GroupBox _GroupBoxSalesDays;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("ComboBoxSalesDays")]
	private ComboBox _ComboBoxSalesDays;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("lblInvdays")]
	private Label _lblInvdays;

	[AccessedThroughProperty("txtinvdays")]
	private TextBox _txtinvdays;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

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

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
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

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
		}
	}

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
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
			EventHandler value2 = btn_Ok_Click;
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

	internal virtual CheckBox chkAvg
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAvg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAvg_CheckedChanged;
			if (_chkAvg != null)
			{
				_chkAvg.CheckedChanged -= value2;
			}
			_chkAvg = value;
			if (_chkAvg != null)
			{
				_chkAvg.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDays = value;
		}
	}

	internal virtual TextBox txtAvg
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAvg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAvg = value;
		}
	}

	internal virtual Label lblWeekDay
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWeekDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblWeekDay = value;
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

	internal virtual Label lblIncrease
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIncrease;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIncrease = value;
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

	internal virtual LinkLabel LinkLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked_1;
			if (_LinkLabel1 != null)
			{
				_LinkLabel1.LinkClicked -= value2;
			}
			_LinkLabel1 = value;
			if (_LinkLabel1 != null)
			{
				_LinkLabel1.LinkClicked += value2;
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

	internal virtual GroupBox GroupBoxSalesDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxSalesDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxSalesDays = value;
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

	internal virtual ComboBox ComboBoxSalesDays
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBoxSalesDays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBoxSalesDays = value;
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

	internal virtual Label lblInvdays
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInvdays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInvdays = value;
		}
	}

	internal virtual TextBox txtinvdays
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtinvdays;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtinvdays_Validating;
			if (_txtinvdays != null)
			{
				_txtinvdays.Validating -= value2;
			}
			_txtinvdays = value;
			if (_txtinvdays != null)
			{
				_txtinvdays.Validating += value2;
			}
		}
	}

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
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

	public bool IsAvgSalesBased
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[method: DebuggerNonUserCode]
	public event EventHandler GetValue;

	public frmSaleCriteria()
	{
		base.FormClosing += frmSaleCriteria_FormClosing;
		base.Load += frmSaleCriteria_Load;
		__ENCAddToList(this);
		bool isAvgSalesBased = false;
		IsAvgSalesBased = isAvgSalesBased;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSaleCriteria));
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.lstShopInfo = new Candela.uiListControl();
		this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblIncrease = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblWeekDay = new System.Windows.Forms.Label();
		this.txtAvg = new System.Windows.Forms.TextBox();
		this.cmbDays = new System.Windows.Forms.ComboBox();
		this.chkAvg = new System.Windows.Forms.CheckBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.btn_Ok = new System.Windows.Forms.Button();
		this.GroupBoxSalesDays = new System.Windows.Forms.GroupBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.btnHelp = new System.Windows.Forms.Button();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtinvdays = new System.Windows.Forms.TextBox();
		this.lblInvdays = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.ComboBoxSalesDays = new System.Windows.Forms.ComboBox();
		this.GroupBox4.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBoxSalesDays.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		System.Drawing.Point location = new System.Drawing.Point(12, 12);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		System.Drawing.Size size = new System.Drawing.Size(280, 43);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(147, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(120, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(130, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(7, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.FlowLayoutPanel1.Controls.Add(this.lstShopInfo);
		this.FlowLayoutPanel1.Controls.Add(this.LinkLabel1);
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox1);
		this.FlowLayoutPanel1.Controls.Add(this.Label3);
		this.FlowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(12, 189);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(2, 2, 2, 5);
		flowLayoutPanel2.Padding = padding;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(280, 331);
		flowLayoutPanel3.Size = size;
		this.FlowLayoutPanel1.TabIndex = 4;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(5, 5);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(264, 202);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 4;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.LinkLabel1.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.LinkLabel1;
		location = new System.Drawing.Point(5, 210);
		linkLabel.Location = location;
		this.LinkLabel1.Name = "LinkLabel1";
		System.Windows.Forms.LinkLabel linkLabel2 = this.LinkLabel1;
		padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
		linkLabel2.Padding = padding;
		System.Windows.Forms.LinkLabel linkLabel3 = this.LinkLabel1;
		size = new System.Drawing.Size(91, 18);
		linkLabel3.Size = size;
		this.LinkLabel1.TabIndex = 12;
		this.LinkLabel1.TabStop = true;
		this.LinkLabel1.Text = "More Options >>>";
		this.GroupBox1.Controls.Add(this.lblIncrease);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.lblWeekDay);
		this.GroupBox1.Controls.Add(this.txtAvg);
		this.GroupBox1.Controls.Add(this.cmbDays);
		this.GroupBox1.Controls.Add(this.chkAvg);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(5, 231);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		padding = new System.Windows.Forms.Padding(3, 5, 3, 3);
		groupBox4.Padding = padding;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		size = new System.Drawing.Size(272, 64);
		groupBox5.Size = size;
		this.GroupBox1.TabIndex = 11;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Visible = false;
		this.lblIncrease.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblIncrease;
		location = new System.Drawing.Point(152, 19);
		label3.Location = location;
		this.lblIncrease.Name = "lblIncrease";
		System.Windows.Forms.Label label4 = this.lblIncrease;
		size = new System.Drawing.Size(72, 13);
		label4.Size = size;
		this.lblIncrease.TabIndex = 8;
		this.lblIncrease.Text = "Inc/Dec  Avg";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(225, 39);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(15, 13);
		label6.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "%";
		this.lblWeekDay.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblWeekDay;
		location = new System.Drawing.Point(15, 20);
		label7.Location = location;
		this.lblWeekDay.Name = "lblWeekDay";
		System.Windows.Forms.Label label8 = this.lblWeekDay;
		size = new System.Drawing.Size(58, 13);
		label8.Size = size;
		this.lblWeekDay.TabIndex = 5;
		this.lblWeekDay.Text = "Week Day";
		this.txtAvg.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtAvg;
		location = new System.Drawing.Point(155, 35);
		textBox.Location = location;
		this.txtAvg.Name = "txtAvg";
		System.Windows.Forms.TextBox textBox2 = this.txtAvg;
		size = new System.Drawing.Size(67, 20);
		textBox2.Size = size;
		this.txtAvg.TabIndex = 9;
		this.txtAvg.Text = "0";
		this.txtAvg.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.cmbDays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDays.Enabled = false;
		this.cmbDays.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDays;
		location = new System.Drawing.Point(18, 35);
		comboBox.Location = location;
		this.cmbDays.Name = "cmbDays";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDays;
		size = new System.Drawing.Size(114, 21);
		comboBox2.Size = size;
		this.cmbDays.TabIndex = 6;
		this.chkAvg.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkAvg;
		location = new System.Drawing.Point(7, 0);
		checkBox.Location = location;
		this.chkAvg.Name = "chkAvg";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAvg;
		size = new System.Drawing.Size(45, 17);
		checkBox2.Size = size;
		this.chkAvg.TabIndex = 7;
		this.chkAvg.Text = "Avg";
		this.chkAvg.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(5, 298);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(0, 13);
		label10.Size = size;
		this.Label3.TabIndex = 13;
		System.Windows.Forms.Button button = this.btn_Ok;
		location = new System.Drawing.Point(211, 529);
		button.Location = location;
		this.btn_Ok.Name = "btn_Ok";
		System.Windows.Forms.Button button2 = this.btn_Ok;
		padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
		button2.Padding = padding;
		System.Windows.Forms.Button button3 = this.btn_Ok;
		size = new System.Drawing.Size(70, 31);
		button3.Size = size;
		this.btn_Ok.TabIndex = 6;
		this.btn_Ok.Text = "Ok";
		this.btn_Ok.UseVisualStyleBackColor = true;
		this.GroupBoxSalesDays.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBoxSalesDays.Controls.Add(this.Button1);
		this.GroupBoxSalesDays.Controls.Add(this.btnHelp);
		this.GroupBoxSalesDays.Controls.Add(this.Label7);
		this.GroupBoxSalesDays.Controls.Add(this.Label5);
		this.GroupBoxSalesDays.Controls.Add(this.txtinvdays);
		this.GroupBoxSalesDays.Controls.Add(this.lblInvdays);
		this.GroupBoxSalesDays.Controls.Add(this.Label4);
		this.GroupBoxSalesDays.Controls.Add(this.ComboBoxSalesDays);
		System.Windows.Forms.GroupBox groupBoxSalesDays = this.GroupBoxSalesDays;
		location = new System.Drawing.Point(-4, 73);
		groupBoxSalesDays.Location = location;
		this.GroupBoxSalesDays.Name = "GroupBoxSalesDays";
		System.Windows.Forms.GroupBox groupBoxSalesDays2 = this.GroupBoxSalesDays;
		size = new System.Drawing.Size(283, 124);
		groupBoxSalesDays2.Size = size;
		this.GroupBoxSalesDays.TabIndex = 5;
		this.GroupBoxSalesDays.TabStop = false;
		this.Button1.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.Button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button4 = this.Button1;
		location = new System.Drawing.Point(244, 50);
		button4.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button5 = this.Button1;
		size = new System.Drawing.Size(23, 23);
		button5.Size = size;
		this.Button1.TabIndex = 17;
		this.Button1.UseVisualStyleBackColor = true;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button6 = this.btnHelp;
		location = new System.Drawing.Point(244, 14);
		button6.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button7 = this.btnHelp;
		size = new System.Drawing.Size(23, 23);
		button7.Size = size;
		this.btnHelp.TabIndex = 15;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(196, 54);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(31, 13);
		label12.Size = size;
		this.Label7.TabIndex = 16;
		this.Label7.Text = "Days";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(196, 19);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(31, 13);
		label14.Size = size;
		this.Label5.TabIndex = 5;
		this.Label5.Text = "Days";
		System.Windows.Forms.TextBox textBox3 = this.txtinvdays;
		location = new System.Drawing.Point(122, 50);
		textBox3.Location = location;
		this.txtinvdays.MaxLength = 50;
		this.txtinvdays.Name = "txtinvdays";
		System.Windows.Forms.TextBox textBox4 = this.txtinvdays;
		size = new System.Drawing.Size(68, 20);
		textBox4.Size = size;
		this.txtinvdays.TabIndex = 14;
		this.txtinvdays.Tag = "";
		this.txtinvdays.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblInvdays.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblInvdays;
		location = new System.Drawing.Point(20, 54);
		label15.Location = location;
		this.lblInvdays.Name = "lblInvdays";
		System.Windows.Forms.Label label16 = this.lblInvdays;
		size = new System.Drawing.Size(96, 13);
		label16.Size = size;
		this.lblInvdays.TabIndex = 15;
		this.lblInvdays.Text = "Purchase Order for";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label4;
		location = new System.Drawing.Point(20, 25);
		label17.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label18 = this.Label4;
		size = new System.Drawing.Size(97, 15);
		label18.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Avg sales for last";
		this.ComboBoxSalesDays.FormattingEnabled = true;
		this.ComboBoxSalesDays.Items.AddRange(new object[5] { "7", "15", "30", "60", "90" });
		this.ComboBoxSalesDays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		System.Windows.Forms.ComboBox comboBoxSalesDays = this.ComboBoxSalesDays;
		location = new System.Drawing.Point(122, 17);
		comboBoxSalesDays.Location = location;
		this.ComboBoxSalesDays.Name = "ComboBoxSalesDays";
		System.Windows.Forms.ComboBox comboBoxSalesDays2 = this.ComboBoxSalesDays;
		size = new System.Drawing.Size(68, 21);
		comboBoxSalesDays2.Size = size;
		this.ComboBoxSalesDays.TabIndex = 3;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(297, 572);
		this.ClientSize = size;
		this.Controls.Add(this.btn_Ok);
		this.Controls.Add(this.GroupBoxSalesDays);
		this.Controls.Add(this.FlowLayoutPanel1);
		this.Controls.Add(this.GroupBox4);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSaleCriteria";
		this.Text = "Sale Criteria";
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBoxSalesDays.ResumeLayout(false);
		this.GroupBoxSalesDays.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmSaleCriteria_FormClosing(object sender, FormClosingEventArgs e)
	{
		GetValue?.Invoke(this, e);
	}

	private void frmSaleCriteria_Load(object sender, EventArgs e)
	{
		lstShopInfo.ConfigureControl();
		dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		if (lstShopInfo.ListItem.Items.Count == 1)
		{
			lstShopInfo.Visible = false;
			Size clientSize = new Size(343, 220);
			ClientSize = clientSize;
		}
		if (IsAvgSalesBased)
		{
			Text = "Daily Average Sales Calculation";
			lstShopInfo.Visible = false;
			GroupBox4.Visible = false;
			GroupBoxSalesDays.Visible = true;
			GroupBox1.Visible = false;
			LinkLabel1.Visible = false;
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddDays(-60.0);
			txtinvdays.Text = "10";
			Height = 180;
			ComboBoxSalesDays.SelectedIndex = 3;
			GroupBoxSalesDays.Controls.Add(btn_Ok);
			GroupBox groupBoxSalesDays = GroupBoxSalesDays;
			Point point = GroupBox4.Location;
			Point location = new Point(point.X, GroupBox4.Location.Y);
			groupBoxSalesDays.Location = location;
			point = (btn_Ok.Location = checked(new Point(GroupBoxSalesDays.Location.X + 190, GroupBoxSalesDays.Location.Y + 75)));
		}
		else
		{
			GroupBoxSalesDays.Visible = false;
			GroupBox4.Visible = true;
			GroupBox1.Visible = true;
			LinkLabel1.Visible = true;
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddDays(-6.0);
			FlowLayoutPanel flowLayoutPanel = FlowLayoutPanel1;
			Point location = new Point(12, 58);
			flowLayoutPanel.Location = location;
			GroupBoxSalesDays.Controls.Remove(btn_Ok);
			if (lstShopInfo.Visible)
			{
				Button button = btn_Ok;
				location = new Point(215, 500);
				button.Location = location;
			}
			else
			{
				Button button2 = btn_Ok;
				location = new Point(215, 180);
				button2.Location = location;
			}
		}
		cmbDays.DataSource = Enum.GetValues(typeof(Day));
		cmbDays.Text = Day.Default.ToString();
	}

	private void btn_Ok_Click(object sender, EventArgs e)
	{
		try
		{
			GetValue?.Invoke(this, e);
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

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
	}

	private void LinkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (GroupBox1.Visible)
		{
			GroupBox1.Visible = false;
			LinkLabel1.Text = "More Options >>>";
		}
		else
		{
			GroupBox1.Visible = true;
			LinkLabel1.Text = "<<< Less Options";
		}
	}

	private void chkAvg_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtAvg.Enabled = chkAvg.Checked;
			cmbDays.Enabled = chkAvg.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtinvdays_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtinvdays.Text.Trim()))
			{
				txtinvdays.Text = "";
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("For all products in the purchase order the daily average sale calculation");
		stringBuilder.AppendLine(" will be based on selected number of days.");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = checked(new Point(Location.X + 460, Location.Y + 40));
		Help.ShowPopup(button, caption, location);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("The daily average sale calculated in the above step,");
		stringBuilder.AppendLine(" will be multiplied by these DAYS for making a purchase order.");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = checked(new Point(Location.X + 460, Location.Y + 100));
		Help.ShowPopup(button, caption, location);
	}
}
