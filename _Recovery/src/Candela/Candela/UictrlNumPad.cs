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
public class UictrlNumPad : UserControl
{
	public delegate void OnLoginClick();

	public delegate void ClickTextBoxEventHandler(object sender, KeyEventArgs e);

	public delegate void ClickLoginButtonEventHandler(object sender, KeyEventArgs e);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btn7")]
	private Button _btn7;

	[AccessedThroughProperty("btn8")]
	private Button _btn8;

	[AccessedThroughProperty("btn9")]
	private Button _btn9;

	[AccessedThroughProperty("btn4")]
	private Button _btn4;

	[AccessedThroughProperty("btn5")]
	private Button _btn5;

	[AccessedThroughProperty("btn6")]
	private Button _btn6;

	[AccessedThroughProperty("btn1")]
	private Button _btn1;

	[AccessedThroughProperty("btn2")]
	private Button _btn2;

	[AccessedThroughProperty("btn3")]
	private Button _btn3;

	[AccessedThroughProperty("btn00")]
	private Button _btn00;

	[AccessedThroughProperty("btn0")]
	private Button _btn0;

	[AccessedThroughProperty("btnDot")]
	private Button _btnDot;

	[AccessedThroughProperty("btnHide")]
	private Button _btnHide;

	[AccessedThroughProperty("btnBS")]
	private Button _btnBS;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	private string _EnteredValue;

	private TextBox _TextValue;

	private Label _loginButton;

	private bool IsLogin;

	internal virtual Button btn7
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn7 != null)
			{
				_btn7.PreviewKeyDown -= value2;
				_btn7.Click -= value3;
			}
			_btn7 = value;
			if (_btn7 != null)
			{
				_btn7.PreviewKeyDown += value2;
				_btn7.Click += value3;
			}
		}
	}

	internal virtual Button btn8
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn8 != null)
			{
				_btn8.PreviewKeyDown -= value2;
				_btn8.Click -= value3;
			}
			_btn8 = value;
			if (_btn8 != null)
			{
				_btn8.PreviewKeyDown += value2;
				_btn8.Click += value3;
			}
		}
	}

	internal virtual Button btn9
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn9 != null)
			{
				_btn9.PreviewKeyDown -= value2;
				_btn9.Click -= value3;
			}
			_btn9 = value;
			if (_btn9 != null)
			{
				_btn9.PreviewKeyDown += value2;
				_btn9.Click += value3;
			}
		}
	}

	internal virtual Button btn4
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn4 != null)
			{
				_btn4.PreviewKeyDown -= value2;
				_btn4.Click -= value3;
			}
			_btn4 = value;
			if (_btn4 != null)
			{
				_btn4.PreviewKeyDown += value2;
				_btn4.Click += value3;
			}
		}
	}

	internal virtual Button btn5
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn5 != null)
			{
				_btn5.PreviewKeyDown -= value2;
				_btn5.Click -= value3;
			}
			_btn5 = value;
			if (_btn5 != null)
			{
				_btn5.PreviewKeyDown += value2;
				_btn5.Click += value3;
			}
		}
	}

	internal virtual Button btn6
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn6 != null)
			{
				_btn6.PreviewKeyDown -= value2;
				_btn6.Click -= value3;
			}
			_btn6 = value;
			if (_btn6 != null)
			{
				_btn6.PreviewKeyDown += value2;
				_btn6.Click += value3;
			}
		}
	}

	internal virtual Button btn1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn1 != null)
			{
				_btn1.PreviewKeyDown -= value2;
				_btn1.Click -= value3;
			}
			_btn1 = value;
			if (_btn1 != null)
			{
				_btn1.PreviewKeyDown += value2;
				_btn1.Click += value3;
			}
		}
	}

	internal virtual Button btn2
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn2 != null)
			{
				_btn2.PreviewKeyDown -= value2;
				_btn2.Click -= value3;
			}
			_btn2 = value;
			if (_btn2 != null)
			{
				_btn2.PreviewKeyDown += value2;
				_btn2.Click += value3;
			}
		}
	}

	internal virtual Button btn3
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btn3 != null)
			{
				_btn3.PreviewKeyDown -= value2;
				_btn3.Click -= value3;
			}
			_btn3 = value;
			if (_btn3 != null)
			{
				_btn3.PreviewKeyDown += value2;
				_btn3.Click += value3;
			}
		}
	}

	internal virtual Button btn00
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn00;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			KeyEventHandler value3 = btn00_KeyDown;
			EventHandler value4 = btn1_Click;
			if (_btn00 != null)
			{
				_btn00.PreviewKeyDown -= value2;
				_btn00.KeyDown -= value3;
				_btn00.Click -= value4;
			}
			_btn00 = value;
			if (_btn00 != null)
			{
				_btn00.PreviewKeyDown += value2;
				_btn00.KeyDown += value3;
				_btn00.Click += value4;
			}
		}
	}

	internal virtual Button btn0
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			KeyPressEventHandler value3 = btn0_KeyPress;
			EventHandler value4 = btn1_Click;
			if (_btn0 != null)
			{
				_btn0.PreviewKeyDown -= value2;
				_btn0.KeyPress -= value3;
				_btn0.Click -= value4;
			}
			_btn0 = value;
			if (_btn0 != null)
			{
				_btn0.PreviewKeyDown += value2;
				_btn0.KeyPress += value3;
				_btn0.Click += value4;
			}
		}
	}

	internal virtual Button btnDot
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDot;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btn1_Click;
			if (_btnDot != null)
			{
				_btnDot.PreviewKeyDown -= value2;
				_btnDot.Click -= value3;
			}
			_btnDot = value;
			if (_btnDot != null)
			{
				_btnDot.PreviewKeyDown += value2;
				_btnDot.Click += value3;
			}
		}
	}

	internal virtual Button btnHide
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btnHide_Click;
			if (_btnHide != null)
			{
				_btnHide.PreviewKeyDown -= value2;
				_btnHide.Click -= value3;
			}
			_btnHide = value;
			if (_btnHide != null)
			{
				_btnHide.PreviewKeyDown += value2;
				_btnHide.Click += value3;
			}
		}
	}

	internal virtual Button btnBS
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btnBS_Click;
			EventHandler value4 = btn1_Click;
			if (_btnBS != null)
			{
				_btnBS.PreviewKeyDown -= value2;
				_btnBS.Click -= value3;
				_btnBS.Click -= value4;
			}
			_btnBS = value;
			if (_btnBS != null)
			{
				_btnBS.PreviewKeyDown += value2;
				_btnBS.Click += value3;
				_btnBS.Click += value4;
			}
		}
	}

	internal virtual Button btnClear
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			PreviewKeyDownEventHandler value3 = btn7_PreviewKeyDown;
			EventHandler value4 = btnClear_Click;
			if (_btnClear != null)
			{
				_btnClear.PreviewKeyDown -= value2;
				_btnClear.PreviewKeyDown -= value3;
				_btnClear.Click -= value4;
			}
			_btnClear = value;
			if (_btnClear != null)
			{
				_btnClear.PreviewKeyDown += value2;
				_btnClear.PreviewKeyDown += value3;
				_btnClear.Click += value4;
			}
		}
	}

	public TextBox TextValue
	{
		get
		{
			return _TextValue;
		}
		set
		{
			_TextValue = value;
		}
	}

	public string EnteredValue
	{
		get
		{
			return _EnteredValue;
		}
		set
		{
			_EnteredValue = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event OnLoginClick OnLoginButtonClick;

	[method: DebuggerNonUserCode]
	public event ClickTextBoxEventHandler ClickTextBox;

	[method: DebuggerNonUserCode]
	public event ClickLoginButtonEventHandler ClickLoginButton;

	public UictrlNumPad()
	{
		base.Invalidated += UictrlNumPad_Invalidated;
		base.KeyDown += UictrlNumPad_KeyDown;
		__ENCAddToList(this);
		_EnteredValue = string.Empty;
		_TextValue = null;
		_loginButton = null;
		IsLogin = false;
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
		this.btn7 = new System.Windows.Forms.Button();
		this.btn8 = new System.Windows.Forms.Button();
		this.btn9 = new System.Windows.Forms.Button();
		this.btn4 = new System.Windows.Forms.Button();
		this.btn5 = new System.Windows.Forms.Button();
		this.btn6 = new System.Windows.Forms.Button();
		this.btn1 = new System.Windows.Forms.Button();
		this.btn2 = new System.Windows.Forms.Button();
		this.btn3 = new System.Windows.Forms.Button();
		this.btn00 = new System.Windows.Forms.Button();
		this.btn0 = new System.Windows.Forms.Button();
		this.btnDot = new System.Windows.Forms.Button();
		this.btnHide = new System.Windows.Forms.Button();
		this.btnBS = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.btn7.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btn7;
		System.Drawing.Point location = new System.Drawing.Point(0, 2);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btn7;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		button2.Margin = margin;
		this.btn7.Name = "btn7";
		System.Windows.Forms.Button button3 = this.btn7;
		System.Drawing.Size size = new System.Drawing.Size(61, 55);
		button3.Size = size;
		this.btn7.TabIndex = 0;
		this.btn7.Text = "7";
		this.btn7.UseVisualStyleBackColor = true;
		this.btn8.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button4 = this.btn8;
		location = new System.Drawing.Point(60, 2);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btn8;
		margin = new System.Windows.Forms.Padding(0);
		button5.Margin = margin;
		this.btn8.Name = "btn8";
		System.Windows.Forms.Button button6 = this.btn8;
		size = new System.Drawing.Size(61, 55);
		button6.Size = size;
		this.btn8.TabIndex = 0;
		this.btn8.Text = "8";
		this.btn8.UseVisualStyleBackColor = true;
		this.btn9.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btn9;
		location = new System.Drawing.Point(120, 2);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btn9;
		margin = new System.Windows.Forms.Padding(0);
		button8.Margin = margin;
		this.btn9.Name = "btn9";
		System.Windows.Forms.Button button9 = this.btn9;
		size = new System.Drawing.Size(61, 55);
		button9.Size = size;
		this.btn9.TabIndex = 0;
		this.btn9.Text = "9";
		this.btn9.UseVisualStyleBackColor = true;
		this.btn4.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button10 = this.btn4;
		location = new System.Drawing.Point(0, 57);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btn4;
		margin = new System.Windows.Forms.Padding(0);
		button11.Margin = margin;
		this.btn4.Name = "btn4";
		System.Windows.Forms.Button button12 = this.btn4;
		size = new System.Drawing.Size(61, 55);
		button12.Size = size;
		this.btn4.TabIndex = 0;
		this.btn4.Text = "4";
		this.btn4.UseVisualStyleBackColor = true;
		this.btn5.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btn5;
		location = new System.Drawing.Point(60, 57);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btn5;
		margin = new System.Windows.Forms.Padding(0);
		button14.Margin = margin;
		this.btn5.Name = "btn5";
		System.Windows.Forms.Button button15 = this.btn5;
		size = new System.Drawing.Size(61, 55);
		button15.Size = size;
		this.btn5.TabIndex = 0;
		this.btn5.Text = "5";
		this.btn5.UseVisualStyleBackColor = true;
		this.btn6.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button16 = this.btn6;
		location = new System.Drawing.Point(120, 57);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btn6;
		margin = new System.Windows.Forms.Padding(0);
		button17.Margin = margin;
		this.btn6.Name = "btn6";
		System.Windows.Forms.Button button18 = this.btn6;
		size = new System.Drawing.Size(61, 55);
		button18.Size = size;
		this.btn6.TabIndex = 0;
		this.btn6.Text = "6";
		this.btn6.UseVisualStyleBackColor = true;
		this.btn1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.btn1;
		location = new System.Drawing.Point(0, 111);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btn1;
		margin = new System.Windows.Forms.Padding(0);
		button20.Margin = margin;
		this.btn1.Name = "btn1";
		System.Windows.Forms.Button button21 = this.btn1;
		size = new System.Drawing.Size(61, 55);
		button21.Size = size;
		this.btn1.TabIndex = 0;
		this.btn1.Text = "1";
		this.btn1.UseVisualStyleBackColor = true;
		this.btn2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button22 = this.btn2;
		location = new System.Drawing.Point(60, 111);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btn2;
		margin = new System.Windows.Forms.Padding(0);
		button23.Margin = margin;
		this.btn2.Name = "btn2";
		System.Windows.Forms.Button button24 = this.btn2;
		size = new System.Drawing.Size(61, 55);
		button24.Size = size;
		this.btn2.TabIndex = 0;
		this.btn2.Text = "2";
		this.btn2.UseVisualStyleBackColor = true;
		this.btn3.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this.btn3;
		location = new System.Drawing.Point(120, 111);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btn3;
		margin = new System.Windows.Forms.Padding(0);
		button26.Margin = margin;
		this.btn3.Name = "btn3";
		System.Windows.Forms.Button button27 = this.btn3;
		size = new System.Drawing.Size(61, 55);
		button27.Size = size;
		this.btn3.TabIndex = 0;
		this.btn3.Text = "3";
		this.btn3.UseVisualStyleBackColor = true;
		this.btn00.Font = new System.Drawing.Font("Microsoft Sans Serif", 20f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button28 = this.btn00;
		location = new System.Drawing.Point(0, 166);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btn00;
		margin = new System.Windows.Forms.Padding(0);
		button29.Margin = margin;
		this.btn00.Name = "btn00";
		System.Windows.Forms.Button button30 = this.btn00;
		size = new System.Drawing.Size(61, 55);
		button30.Size = size;
		this.btn00.TabIndex = 0;
		this.btn00.Text = "00";
		this.btn00.UseVisualStyleBackColor = true;
		this.btn0.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this.btn0;
		location = new System.Drawing.Point(60, 166);
		button31.Location = location;
		System.Windows.Forms.Button button32 = this.btn0;
		margin = new System.Windows.Forms.Padding(0);
		button32.Margin = margin;
		this.btn0.Name = "btn0";
		System.Windows.Forms.Button button33 = this.btn0;
		size = new System.Drawing.Size(61, 55);
		button33.Size = size;
		this.btn0.TabIndex = 0;
		this.btn0.Text = "0";
		this.btn0.UseVisualStyleBackColor = true;
		this.btnDot.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button34 = this.btnDot;
		location = new System.Drawing.Point(120, 165);
		button34.Location = location;
		System.Windows.Forms.Button button35 = this.btnDot;
		margin = new System.Windows.Forms.Padding(0);
		button35.Margin = margin;
		this.btnDot.Name = "btnDot";
		System.Windows.Forms.Button button36 = this.btnDot;
		size = new System.Drawing.Size(61, 55);
		button36.Size = size;
		this.btnDot.TabIndex = 0;
		this.btnDot.Text = ".";
		this.btnDot.UseVisualStyleBackColor = true;
		this.btnHide.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this.btnHide;
		location = new System.Drawing.Point(179, 2);
		button37.Location = location;
		System.Windows.Forms.Button button38 = this.btnHide;
		margin = new System.Windows.Forms.Padding(0);
		button38.Margin = margin;
		this.btnHide.Name = "btnHide";
		System.Windows.Forms.Button button39 = this.btnHide;
		size = new System.Drawing.Size(61, 55);
		button39.Size = size;
		this.btnHide.TabIndex = 1;
		this.btnHide.Text = "Hide";
		this.btnHide.UseVisualStyleBackColor = true;
		this.btnBS.Font = new System.Drawing.Font("Microsoft Sans Serif", 7f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button40 = this.btnBS;
		location = new System.Drawing.Point(179, 57);
		button40.Location = location;
		System.Windows.Forms.Button button41 = this.btnBS;
		margin = new System.Windows.Forms.Padding(0);
		button41.Margin = margin;
		this.btnBS.Name = "btnBS";
		System.Windows.Forms.Button button42 = this.btnBS;
		size = new System.Drawing.Size(61, 55);
		button42.Size = size;
		this.btnBS.TabIndex = 3;
		this.btnBS.Text = "Back Space";
		this.btnBS.UseVisualStyleBackColor = true;
		this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button43 = this.btnClear;
		location = new System.Drawing.Point(179, 111);
		button43.Location = location;
		System.Windows.Forms.Button button44 = this.btnClear;
		margin = new System.Windows.Forms.Padding(0);
		button44.Margin = margin;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button45 = this.btnClear;
		size = new System.Drawing.Size(61, 55);
		button45.Size = size;
		this.btnClear.TabIndex = 0;
		this.btnClear.Text = "CLR";
		this.btnClear.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.ButtonShadow;
		this.Controls.Add(this.btnHide);
		this.Controls.Add(this.btn00);
		this.Controls.Add(this.btnBS);
		this.Controls.Add(this.btn1);
		this.Controls.Add(this.btnClear);
		this.Controls.Add(this.btn0);
		this.Controls.Add(this.btnDot);
		this.Controls.Add(this.btn4);
		this.Controls.Add(this.btn2);
		this.Controls.Add(this.btn3);
		this.Controls.Add(this.btn5);
		this.Controls.Add(this.btn7);
		this.Controls.Add(this.btn6);
		this.Controls.Add(this.btn8);
		this.Controls.Add(this.btn9);
		this.Name = "UictrlNumPad";
		size = new System.Drawing.Size(241, 223);
		this.Size = size;
		this.ResumeLayout(false);
	}

	private void btn1_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsLogin)
			{
				OnLoginButtonClick?.Invoke();
				IsLogin = false;
				return;
			}
			Button button = (Button)sender;
			if (Operators.CompareString(_TextValue.Text, string.Empty, TextCompare: false) == 0)
			{
				_EnteredValue = string.Empty;
			}
			else
			{
				_EnteredValue = _TextValue.Text;
			}
			if (Operators.CompareString(button.Name, "btn1", TextCompare: false) == 0)
			{
				_EnteredValue += "1";
			}
			else if (Operators.CompareString(button.Name, "btn2", TextCompare: false) == 0)
			{
				_EnteredValue += "2";
			}
			else if (Operators.CompareString(button.Name, "btn3", TextCompare: false) == 0)
			{
				_EnteredValue += "3";
			}
			else if (Operators.CompareString(button.Name, "btn4", TextCompare: false) == 0)
			{
				_EnteredValue += "4";
			}
			else if (Operators.CompareString(button.Name, "btn5", TextCompare: false) == 0)
			{
				_EnteredValue += "5";
			}
			else if (Operators.CompareString(button.Name, "btn6", TextCompare: false) == 0)
			{
				_EnteredValue += "6";
			}
			else if (Operators.CompareString(button.Name, "btn7", TextCompare: false) == 0)
			{
				_EnteredValue += "7";
			}
			else if (Operators.CompareString(button.Name, "btn8", TextCompare: false) == 0)
			{
				_EnteredValue += "8";
			}
			else if (Operators.CompareString(button.Name, "btn9", TextCompare: false) == 0)
			{
				_EnteredValue += "9";
			}
			else if (Operators.CompareString(button.Name, "btn0", TextCompare: false) == 0)
			{
				_EnteredValue += "0";
			}
			else if (Operators.CompareString(button.Name, "btn00", TextCompare: false) == 0)
			{
				_EnteredValue += "00";
			}
			else if (Operators.CompareString(button.Name, "btnDot", TextCompare: false) == 0)
			{
				_EnteredValue += ".";
			}
			else if (Operators.CompareString(button.Name, "btnClear", TextCompare: false) == 0)
			{
				_EnteredValue = "";
			}
			else if (Operators.CompareString(button.Name, "btnBS", TextCompare: false) == 0 && Operators.CompareString(_EnteredValue, string.Empty, TextCompare: false) != 0)
			{
				_EnteredValue = _EnteredValue.Remove(checked(_EnteredValue.Length - 1), 1);
			}
			_TextValue.Text = _EnteredValue;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void txtNumValue_TextChanged(object sender, EventArgs e)
	{
	}

	private void btn1_Click_1(object sender, EventArgs e)
	{
	}

	private void btnHide_Click(object sender, EventArgs e)
	{
		try
		{
			_EnteredValue = string.Empty;
			Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			_EnteredValue = string.Empty;
			_TextValue.Text = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnBS_Click(object sender, EventArgs e)
	{
	}

	private void UictrlNumPad_Invalidated(object sender, InvalidateEventArgs e)
	{
	}

	private void UictrlNumPad_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				OnLoginButtonClick?.Invoke();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btn00_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void btn0_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void btn7_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			IsLogin = true;
		}
	}
}
