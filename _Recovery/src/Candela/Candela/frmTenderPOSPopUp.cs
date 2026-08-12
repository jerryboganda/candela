using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmTenderPOSPopUp : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("RadioMulti_Old")]
	private RadioButton _RadioMulti_Old;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnTender")]
	private Button _btnTender;

	[AccessedThroughProperty("btnAddCustomer")]
	private Button _btnAddCustomer;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("ButtonBackSpace")]
	private Button _ButtonBackSpace;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button0")]
	private Button _Button0;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("TextBoxValue")]
	private TextBox _TextBoxValue;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("LblTotalAmount")]
	private Label _LblTotalAmount;

	[AccessedThroughProperty("ButtonPoint")]
	private Button _ButtonPoint;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TextBoxBalance")]
	private TextBox _TextBoxBalance;

	[AccessedThroughProperty("RadioMulti")]
	private Button _RadioMulti;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	private double _CashAmount;

	private double _CreditAmount;

	private double _TotalAmount;

	private bool _SaleType;

	public bool IsRefunded;

	private double RemainingAmount;

	internal virtual RadioButton RadioMulti_Old
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioMulti_Old;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioMulti_Old = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Button btnTender
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTender_Click;
			if (_btnTender != null)
			{
				_btnTender.Click -= value2;
			}
			_btnTender = value;
			if (_btnTender != null)
			{
				_btnTender.Click += value2;
			}
		}
	}

	internal virtual Button btnAddCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnAddCustomer = value;
		}
	}

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button7 != null)
			{
				_Button7.MouseUp -= value2;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				_Button7.MouseUp += value2;
			}
		}
	}

	internal virtual Button Button9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button9 != null)
			{
				_Button9.MouseUp -= value2;
			}
			_Button9 = value;
			if (_Button9 != null)
			{
				_Button9.MouseUp += value2;
			}
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button5 != null)
			{
				_Button5.MouseUp -= value2;
			}
			_Button5 = value;
			if (_Button5 != null)
			{
				_Button5.MouseUp += value2;
			}
		}
	}

	internal virtual Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button8 != null)
			{
				_Button8.MouseUp -= value2;
			}
			_Button8 = value;
			if (_Button8 != null)
			{
				_Button8.MouseUp += value2;
			}
		}
	}

	internal virtual Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button6 != null)
			{
				_Button6.MouseUp -= value2;
			}
			_Button6 = value;
			if (_Button6 != null)
			{
				_Button6.MouseUp += value2;
			}
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button4 != null)
			{
				_Button4.MouseUp -= value2;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.MouseUp += value2;
			}
		}
	}

	internal virtual Button ButtonBackSpace
	{
		[DebuggerNonUserCode]
		get
		{
			return _ButtonBackSpace;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ButtonBackSpace_Click;
			if (_ButtonBackSpace != null)
			{
				_ButtonBackSpace.Click -= value2;
			}
			_ButtonBackSpace = value;
			if (_ButtonBackSpace != null)
			{
				_ButtonBackSpace.Click += value2;
			}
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
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button2 != null)
			{
				_Button2.MouseUp -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.MouseUp += value2;
			}
		}
	}

	internal virtual Button Button0
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button0 != null)
			{
				_Button0.MouseUp -= value2;
			}
			_Button0 = value;
			if (_Button0 != null)
			{
				_Button0.MouseUp += value2;
			}
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button3 != null)
			{
				_Button3.MouseUp -= value2;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.MouseUp += value2;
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
			MouseEventHandler value2 = NumericMouseUp;
			if (_Button1 != null)
			{
				_Button1.MouseUp -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.MouseUp += value2;
			}
		}
	}

	internal virtual TextBox TextBoxValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBoxValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = TextBoxValue_KeyDown;
			EventHandler value3 = TextBoxValue_Enter;
			EventHandler value4 = TextBoxValue_TextChanged;
			if (_TextBoxValue != null)
			{
				_TextBoxValue.KeyDown -= value2;
				_TextBoxValue.Enter -= value3;
				_TextBoxValue.TextChanged -= value4;
			}
			_TextBoxValue = value;
			if (_TextBoxValue != null)
			{
				_TextBoxValue.KeyDown += value2;
				_TextBoxValue.Enter += value3;
				_TextBoxValue.TextChanged += value4;
			}
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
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

	internal virtual Label LblTotalAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblTotalAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblTotalAmount = value;
		}
	}

	internal virtual Button ButtonPoint
	{
		[DebuggerNonUserCode]
		get
		{
			return _ButtonPoint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ButtonPoint_Click;
			if (_ButtonPoint != null)
			{
				_ButtonPoint.Click -= value2;
			}
			_ButtonPoint = value;
			if (_ButtonPoint != null)
			{
				_ButtonPoint.Click += value2;
			}
		}
	}

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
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

	internal virtual TextBox TextBoxBalance
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBoxBalance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBoxBalance = value;
		}
	}

	internal virtual Button RadioMulti
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioMulti;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioMulti_Click;
			if (_RadioMulti != null)
			{
				_RadioMulti.Click -= value2;
			}
			_RadioMulti = value;
			if (_RadioMulti != null)
			{
				_RadioMulti.Click += value2;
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

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	private string vData
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public double CashAmount
	{
		get
		{
			return _CashAmount;
		}
		set
		{
			_CashAmount = value;
		}
	}

	public double CreditAmount
	{
		get
		{
			return _CreditAmount;
		}
		set
		{
			_CreditAmount = value;
		}
	}

	public double TotalAmount
	{
		get
		{
			return _TotalAmount;
		}
		set
		{
			_TotalAmount = value;
		}
	}

	public bool SaleType
	{
		get
		{
			return _SaleType;
		}
		set
		{
			_SaleType = value;
		}
	}

	public frmTenderPOSPopUp()
	{
		base.Load += frmTenderPOSPopUp_Load;
		base.KeyDown += frmTenderPOSPopUp_KeyDown;
		__ENCAddToList(this);
		_CashAmount = 0.0;
		_CreditAmount = 0.0;
		_TotalAmount = 0.0;
		_SaleType = true;
		IsRefunded = false;
		RemainingAmount = 0.0;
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
		this.RadioMulti_Old = new System.Windows.Forms.RadioButton();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.RadioMulti = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.TextBoxBalance = new System.Windows.Forms.TextBox();
		this.btnTender = new System.Windows.Forms.Button();
		this.btnAddCustomer = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button8 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.ButtonBackSpace = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button0 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.TextBoxValue = new System.Windows.Forms.TextBox();
		this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label3 = new System.Windows.Forms.Label();
		this.ButtonPoint = new System.Windows.Forms.Button();
		this.LblTotalAmount = new System.Windows.Forms.Label();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.Panel1.SuspendLayout();
		this.TableLayoutPanel1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.SuspendLayout();
		this.RadioMulti_Old.Appearance = System.Windows.Forms.Appearance.Button;
		this.RadioMulti_Old.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioMulti_Old = this.RadioMulti_Old;
		System.Drawing.Point location = new System.Drawing.Point(-65, 407);
		radioMulti_Old.Location = location;
		this.RadioMulti_Old.Name = "RadioMulti_Old";
		System.Windows.Forms.RadioButton radioMulti_Old2 = this.RadioMulti_Old;
		System.Drawing.Size size = new System.Drawing.Size(150, 49);
		radioMulti_Old2.Size = size;
		this.RadioMulti_Old.TabIndex = 1;
		this.RadioMulti_Old.TabStop = true;
		this.RadioMulti_Old.Text = "MultiTender";
		this.RadioMulti_Old.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.RadioMulti_Old.UseVisualStyleBackColor = true;
		this.RadioMulti_Old.Visible = false;
		this.Panel1.Controls.Add(this.RadioMulti);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.TextBoxBalance);
		this.Panel1.Controls.Add(this.btnTender);
		this.Panel1.Controls.Add(this.btnAddCustomer);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(3, 331);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(445, 131);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		this.RadioMulti.FlatAppearance.BorderSize = 0;
		this.RadioMulti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.RadioMulti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button radioMulti = this.RadioMulti;
		location = new System.Drawing.Point(3, 63);
		radioMulti.Location = location;
		this.RadioMulti.Name = "RadioMulti";
		System.Windows.Forms.Button radioMulti2 = this.RadioMulti;
		size = new System.Drawing.Size(192, 50);
		radioMulti2.Size = size;
		this.RadioMulti.TabIndex = 1;
		this.ToolTip1.SetToolTip(this.RadioMulti, "Multi-payment");
		this.RadioMulti.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(8, 17);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(74, 20);
		label2.Size = size;
		this.Label1.TabIndex = 31;
		this.Label1.Text = "Balance";
		this.TextBoxBalance.Enabled = false;
		this.TextBoxBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBoxBalance = this.TextBoxBalance;
		location = new System.Drawing.Point(103, 10);
		textBoxBalance.Location = location;
		this.TextBoxBalance.Name = "TextBoxBalance";
		System.Windows.Forms.TextBox textBoxBalance2 = this.TextBoxBalance;
		size = new System.Drawing.Size(293, 33);
		textBoxBalance2.Size = size;
		this.TextBoxBalance.TabIndex = 0;
		this.TextBoxBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.btnTender.FlatAppearance.BorderSize = 0;
		this.btnTender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnTender.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnTender;
		location = new System.Drawing.Point(204, 63);
		button.Location = location;
		this.btnTender.Name = "btnTender";
		System.Windows.Forms.Button button2 = this.btnTender;
		size = new System.Drawing.Size(192, 50);
		button2.Size = size;
		this.btnTender.TabIndex = 2;
		this.ToolTip1.SetToolTip(this.btnTender, "Quick save on cash");
		this.btnTender.UseVisualStyleBackColor = true;
		this.btnAddCustomer.FlatAppearance.BorderSize = 0;
		this.btnAddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnAddCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnAddCustomer;
		location = new System.Drawing.Point(191, 10);
		button3.Location = location;
		this.btnAddCustomer.Name = "btnAddCustomer";
		System.Windows.Forms.Button button4 = this.btnAddCustomer;
		size = new System.Drawing.Size(137, 50);
		button4.Size = size;
		this.btnAddCustomer.TabIndex = 19;
		this.btnAddCustomer.UseVisualStyleBackColor = true;
		this.btnAddCustomer.Visible = false;
		this.Button7.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button7;
		location = new System.Drawing.Point(0, 186);
		button5.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button6 = this.Button7;
		size = new System.Drawing.Size(130, 59);
		button6.Size = size;
		this.Button7.TabIndex = 7;
		this.Button7.TabStop = false;
		this.Button7.Text = "7";
		this.Button7.UseVisualStyleBackColor = false;
		this.Button9.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button9;
		location = new System.Drawing.Point(266, 186);
		button7.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button8 = this.Button9;
		size = new System.Drawing.Size(130, 59);
		button8.Size = size;
		this.Button9.TabIndex = 9;
		this.Button9.TabStop = false;
		this.Button9.Text = "9";
		this.Button9.UseVisualStyleBackColor = false;
		this.Button5.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button5;
		location = new System.Drawing.Point(133, 122);
		button9.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button10 = this.Button5;
		size = new System.Drawing.Size(130, 59);
		button10.Size = size;
		this.Button5.TabIndex = 5;
		this.Button5.TabStop = false;
		this.Button5.Text = "5";
		this.Button5.UseVisualStyleBackColor = false;
		this.Button8.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button8;
		location = new System.Drawing.Point(133, 186);
		button11.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button12 = this.Button8;
		size = new System.Drawing.Size(130, 59);
		button12.Size = size;
		this.Button8.TabIndex = 8;
		this.Button8.TabStop = false;
		this.Button8.Text = "8";
		this.Button8.UseVisualStyleBackColor = false;
		this.Button6.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button6;
		location = new System.Drawing.Point(266, 122);
		button13.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button14 = this.Button6;
		size = new System.Drawing.Size(130, 59);
		button14.Size = size;
		this.Button6.TabIndex = 6;
		this.Button6.TabStop = false;
		this.Button6.Text = "6";
		this.Button6.UseVisualStyleBackColor = false;
		this.Button4.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.Button4;
		location = new System.Drawing.Point(0, 122);
		button15.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button16 = this.Button4;
		size = new System.Drawing.Size(130, 59);
		button16.Size = size;
		this.Button4.TabIndex = 4;
		this.Button4.TabStop = false;
		this.Button4.Text = "4";
		this.Button4.UseVisualStyleBackColor = false;
		this.ButtonBackSpace.BackColor = System.Drawing.Color.WhiteSmoke;
		this.ButtonBackSpace.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonBackSpace.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonBackSpace = this.ButtonBackSpace;
		location = new System.Drawing.Point(266, 250);
		buttonBackSpace.Location = location;
		this.ButtonBackSpace.Name = "ButtonBackSpace";
		System.Windows.Forms.Button buttonBackSpace2 = this.ButtonBackSpace;
		size = new System.Drawing.Size(130, 59);
		buttonBackSpace2.Size = size;
		this.ButtonBackSpace.TabIndex = 12;
		this.ButtonBackSpace.TabStop = false;
		this.ButtonBackSpace.UseVisualStyleBackColor = false;
		this.Button2.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.Button2;
		location = new System.Drawing.Point(133, 57);
		button17.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button18 = this.Button2;
		size = new System.Drawing.Size(130, 59);
		button18.Size = size;
		this.Button2.TabIndex = 2;
		this.Button2.TabStop = false;
		this.Button2.Text = "2";
		this.Button2.UseVisualStyleBackColor = false;
		this.Button0.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button0.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.Button0;
		location = new System.Drawing.Point(133, 250);
		button19.Location = location;
		this.Button0.Name = "Button0";
		System.Windows.Forms.Button button20 = this.Button0;
		size = new System.Drawing.Size(130, 59);
		button20.Size = size;
		this.Button0.TabIndex = 11;
		this.Button0.TabStop = false;
		this.Button0.Text = "0";
		this.Button0.UseVisualStyleBackColor = false;
		this.Button3.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.Button3;
		location = new System.Drawing.Point(266, 57);
		button21.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button22 = this.Button3;
		size = new System.Drawing.Size(130, 59);
		button22.Size = size;
		this.Button3.TabIndex = 3;
		this.Button3.TabStop = false;
		this.Button3.Text = "3";
		this.Button3.UseVisualStyleBackColor = false;
		this.Button1.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.Button1;
		location = new System.Drawing.Point(0, 57);
		button23.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button24 = this.Button1;
		size = new System.Drawing.Size(130, 59);
		button24.Size = size;
		this.Button1.TabIndex = 1;
		this.Button1.TabStop = false;
		this.Button1.Text = "1";
		this.Button1.UseVisualStyleBackColor = false;
		this.TextBoxValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBoxValue = this.TextBoxValue;
		location = new System.Drawing.Point(133, 13);
		textBoxValue.Location = location;
		this.TextBoxValue.MaxLength = 9;
		this.TextBoxValue.Name = "TextBoxValue";
		System.Windows.Forms.TextBox textBoxValue2 = this.TextBoxValue;
		size = new System.Drawing.Size(263, 33);
		textBoxValue2.Size = size;
		this.TextBoxValue.TabIndex = 0;
		this.TextBoxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.TableLayoutPanel1.ColumnCount = 1;
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.TableLayoutPanel1.Controls.Add(this.Panel3, 0, 0);
		this.TableLayoutPanel1.Controls.Add(this.Panel1, 0, 1);
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel1;
		location = new System.Drawing.Point(39, 51);
		tableLayoutPanel.Location = location;
		this.TableLayoutPanel1.Name = "TableLayoutPanel1";
		this.TableLayoutPanel1.RowCount = 2;
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel1;
		size = new System.Drawing.Size(441, 465);
		tableLayoutPanel2.Size = size;
		this.TableLayoutPanel1.TabIndex = 34;
		this.Panel3.Controls.Add(this.Label3);
		this.Panel3.Controls.Add(this.TextBoxValue);
		this.Panel3.Controls.Add(this.Button1);
		this.Panel3.Controls.Add(this.Button7);
		this.Panel3.Controls.Add(this.Button3);
		this.Panel3.Controls.Add(this.Button9);
		this.Panel3.Controls.Add(this.Button0);
		this.Panel3.Controls.Add(this.Button5);
		this.Panel3.Controls.Add(this.Button2);
		this.Panel3.Controls.Add(this.Button8);
		this.Panel3.Controls.Add(this.ButtonBackSpace);
		this.Panel3.Controls.Add(this.Button6);
		this.Panel3.Controls.Add(this.Button4);
		this.Panel3.Controls.Add(this.ButtonPoint);
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(3, 3);
		panel3.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel4 = this.Panel3;
		size = new System.Drawing.Size(405, 322);
		panel4.Size = size;
		this.Panel3.TabIndex = 0;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(8, 20);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(124, 20);
		label4.Size = size;
		this.Label3.TabIndex = 32;
		this.Label3.Text = "Cash Payment";
		this.ButtonPoint.BackColor = System.Drawing.Color.WhiteSmoke;
		this.ButtonPoint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonPoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonPoint = this.ButtonPoint;
		location = new System.Drawing.Point(1, 250);
		buttonPoint.Location = location;
		this.ButtonPoint.Name = "ButtonPoint";
		System.Windows.Forms.Button buttonPoint2 = this.ButtonPoint;
		size = new System.Drawing.Size(130, 59);
		buttonPoint2.Size = size;
		this.ButtonPoint.TabIndex = 10;
		this.ButtonPoint.TabStop = false;
		this.ButtonPoint.Text = ".";
		this.ButtonPoint.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ButtonPoint.UseVisualStyleBackColor = false;
		this.LblTotalAmount.AutoSize = true;
		this.LblTotalAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lblTotalAmount = this.LblTotalAmount;
		location = new System.Drawing.Point(220, 11);
		lblTotalAmount.Location = location;
		this.LblTotalAmount.Name = "LblTotalAmount";
		System.Windows.Forms.Label lblTotalAmount2 = this.LblTotalAmount;
		size = new System.Drawing.Size(72, 24);
		lblTotalAmount2.Size = size;
		this.LblTotalAmount.TabIndex = 0;
		this.LblTotalAmount.Text = "Label1";
		this.LblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.Panel5.Controls.Add(this.Label2);
		this.Panel5.Controls.Add(this.LblTotalAmount);
		this.Panel5.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Panel panel5 = this.Panel5;
		location = new System.Drawing.Point(43, 1);
		panel5.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel6 = this.Panel5;
		size = new System.Drawing.Size(395, 46);
		panel6.Size = size;
		this.Panel5.TabIndex = 0;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(99, 11);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(115, 24);
		label6.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Net Amount:";
		this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		size = new System.Drawing.Size(492, 528);
		this.ClientSize = size;
		this.Controls.Add(this.Panel5);
		this.Controls.Add(this.TableLayoutPanel1);
		this.Controls.Add(this.RadioMulti_Old);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmTenderPOSPopUp";
		this.Text = "Payment Tender";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.TableLayoutPanel1.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.Panel5.ResumeLayout(false);
		this.Panel5.PerformLayout();
		this.ResumeLayout(false);
	}

	public void NumericMouseUp(object sender, EventArgs e)
	{
		try
		{
			if (!TextBoxValue.ReadOnly && !((sender == Button0) & (Operators.CompareString(vData, "0", TextCompare: false) == 0)))
			{
				if (Operators.CompareString(TextBoxValue.Text, "0", TextCompare: false) == 0 && Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), ".", TextCompare: false))
				{
					TextBoxValue.Text = "";
				}
				if (TextBoxValue.SelectionLength != 0)
				{
					TextBoxValue.Text = TextBoxValue.Text.Replace(TextBoxValue.SelectedText, Conversions.ToString(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null)));
					return;
				}
				TextBox textBoxValue = TextBoxValue;
				textBoxValue.Text = Conversions.ToString(Operators.AddObject(textBoxValue.Text, NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null)));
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

	private void ButtonBackSpace_Click(object sender, EventArgs e)
	{
		try
		{
			if (!TextBoxValue.ReadOnly)
			{
				if (TextBoxValue.Text.Length == 0)
				{
					TextBoxValue.Text = "";
				}
				else if (TextBoxValue.SelectionLength != 0)
				{
					TextBoxValue.Text = TextBoxValue.Text.Replace(TextBoxValue.SelectedText, "");
				}
				else
				{
					TextBoxValue.Text = TextBoxValue.Text.Substring(0, checked(TextBoxValue.Text.Length - 1));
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

	private void frmTenderPOSPopUp_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			if (SaleType)
			{
				LblTotalAmount.Text = Convert.ToString(Strings.Format(TotalAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				TextBoxValue.Text = Convert.ToString(Strings.Format(TotalAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				Panel5.BackColor = Color.FromArgb(62, 108, 164);
				CashAmount = 0.0;
				CreditAmount = 0.0;
				btnAddCustomer.Visible = false;
			}
			else
			{
				CashAmount = 0.0;
				CreditAmount = 0.0;
				LblTotalAmount.Text = Convert.ToString(Strings.Format(TotalAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				TextBoxValue.Text = Convert.ToString(Strings.Format(TotalAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				Panel5.BackColor = Color.FromArgb(62, 108, 164);
				btnAddCustomer.Visible = false;
			}
			SetButtonImages();
			MyProject.Forms.frmPOS.IsMultiPayment = false;
			MyProject.Forms.frmSaleAndReturn.IsMultiPayment = false;
			TextBoxValue.SelectAll();
			BackColor = Color.FromArgb(47, 51, 57);
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhanced_Layout").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				BackColor = ColorTranslator.FromHtml("#FFFF99");
				Panel5.BackColor = ColorTranslator.FromHtml("#28b061");
				Label1.ForeColor = Color.Black;
				Label3.ForeColor = Color.Black;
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

	private void btnTender_Click(object sender, EventArgs e)
	{
		try
		{
			if (SaleType)
			{
				CashAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(TextBoxValue.Text, string.Empty, TextCompare: false) == 0, 0, TextBoxValue.Text)));
				if (Convert.ToDouble(TextBoxBalance.Text) < 0.0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvAmtLessThanTotalPOS"));
					TextBoxValue.Focus();
				}
				else
				{
					if ((MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView) && Conversions.ToBoolean(Operators.AndObject(Operators.OrObject(Operators.CompareObjectEqual(MyProject.Forms.frmSaleAndReturn.CurrentRestaurantMode, MyProject.Forms.frmSaleAndReturn.QuickServeModeBtn.Tag, TextCompare: false), Operators.CompareObjectEqual(MyProject.Forms.frmSaleAndReturn.CurrentRestaurantMode, MyProject.Forms.frmSaleAndReturn.TakeAwayModeBtn.Tag, TextCompare: false)), !MyProject.Forms.frmSaleAndReturn.OrderServeStatus)))
					{
						MyProject.Forms.frmSaleAndReturn.KitchenBill = true;
						MyProject.Forms.frmSaleAndReturn.txtResturentTableStatus.Text = "KOT";
						MyProject.Forms.frmSaleAndReturn.btnResturentSave_Click(MyProject.Forms.frmSaleAndReturn.btnResturentSaveTouch, null);
						MyProject.Forms.frmSaleAndReturn.txtResturentTableStatus.Text = "Billing";
					}
					Close();
				}
			}
			else
			{
				if ((MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView) && Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(MyProject.Forms.frmSaleAndReturn.CurrentRestaurantMode, MyProject.Forms.frmSaleAndReturn.QuickServeModeBtn.Tag, TextCompare: false), Operators.CompareObjectEqual(MyProject.Forms.frmSaleAndReturn.CurrentRestaurantMode, MyProject.Forms.frmSaleAndReturn.TakeAwayModeBtn.Tag, TextCompare: false))))
				{
					MyProject.Forms.frmSaleAndReturn.KitchenBill = true;
					MyProject.Forms.frmSaleAndReturn.btnResturentSaveTouch.PerformClick();
				}
				CashAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(TextBoxValue.Text, string.Empty, TextCompare: false) == 0, 0, TextBoxValue.Text)));
				Close();
			}
			IsRefunded = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void SetButtonImages()
	{
		try
		{
			try
			{
				btnTender.Image = Image.FromFile(Application.StartupPath + "\\Images\\paynow_new.png");
				btnAddCustomer.Image = Image.FromFile(Application.StartupPath + "\\Images\\AddCustomer.png");
				RadioMulti.Image = Image.FromFile(Application.StartupPath + "\\Images\\multitender.png");
				ButtonBackSpace.Image = Image.FromFile(Application.StartupPath + "\\Images\\backspace_new.png");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void ButtonPoint_Click(object sender, EventArgs e)
	{
		try
		{
			if (!TextBoxValue.ReadOnly)
			{
				if (TextBoxValue.SelectionLength != 0)
				{
					TextBoxValue.Text = "0.";
				}
				else if (TextBoxValue.Text.Length == 0)
				{
					TextBoxValue.Text = "0.";
				}
				else if (TextBoxValue.Text.Contains("."))
				{
					TextBoxValue.Text = TextBoxValue.Text;
				}
				else if ((!TextBoxValue.Text.Contains(".") && TextBoxValue.Text.Length > 0) ? true : false)
				{
					TextBoxValue.Text += ".";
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

	private void frmTenderPOSPopUp_KeyDown(object sender, KeyEventArgs e)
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

	private void RadioMulti_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmPOS.IsMultiPayment = true;
			MyProject.Forms.frmSaleAndReturn.IsMultiPayment = true;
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

	private void TextBoxValue_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (Versioned.IsNumeric(TextBoxValue.Text))
			{
				TextBoxBalance.Text = Convert.ToString(Strings.Format(Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(TextBoxValue.Text, string.Empty, TextCompare: false) == 0, 0, TextBoxValue.Text))) - TotalAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
				return;
			}
			TextBoxValue.Text = "";
			TextBoxBalance.Text = Convert.ToString(Strings.Format(-1.0 * TotalAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TextBoxValue_Enter(object sender, EventArgs e)
	{
		try
		{
			TextBoxValue.SelectAll();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TextBoxValue_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.Return)
			{
				return;
			}
			if (Convert.ToDouble(TextBoxBalance.Text) < 0.0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvAmtLessThanTotalPOS"));
				TextBoxValue.Focus();
				return;
			}
			CashAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(TextBoxValue.Text, string.Empty, TextCompare: false) == 0, 0, TextBoxValue.Text)));
			if (MyProject.Forms.frmSaleAndReturn.blnIsResturentVersion & MyProject.Forms.frmSaleAndReturn.IsTouchView)
			{
				btnTender.PerformClick();
			}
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
}
