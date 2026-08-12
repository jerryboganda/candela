using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class UiCtrlPosNumPad : UserControl
{
	public delegate void OnLoginClick();

	public delegate void ClickTextBoxEventHandler(object sender, KeyEventArgs e);

	public delegate void ClickLoginButtonEventHandler(object sender, KeyEventArgs e);

	public delegate void OnSwapClick();

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btn7")]
	private Button _btn7;

	[AccessedThroughProperty("btn8")]
	private Button _btn8;

	[AccessedThroughProperty("btn9")]
	private Button _btn9;

	[AccessedThroughProperty("btnEnter")]
	private Button _btnEnter;

	[AccessedThroughProperty("btn4")]
	private Button _btn4;

	[AccessedThroughProperty("btn5")]
	private Button _btn5;

	[AccessedThroughProperty("btn6")]
	private Button _btn6;

	[AccessedThroughProperty("btnBS")]
	private Button _btnBS;

	[AccessedThroughProperty("btn1")]
	private Button _btn1;

	[AccessedThroughProperty("btn2")]
	private Button _btn2;

	[AccessedThroughProperty("btn3")]
	private Button _btn3;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[AccessedThroughProperty("btn0")]
	private Button _btn0;

	[AccessedThroughProperty("btnKeyboard")]
	private Button _btnKeyboard;

	[AccessedThroughProperty("btncardSwap")]
	private Button _btncardSwap;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	private Process OSK;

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

	internal virtual Button btnEnter
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEnter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btnEnter_Click;
			if (_btnEnter != null)
			{
				_btnEnter.PreviewKeyDown -= value2;
				_btnEnter.Click -= value3;
			}
			_btnEnter = value;
			if (_btnEnter != null)
			{
				_btnEnter.PreviewKeyDown += value2;
				_btnEnter.Click += value3;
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
			EventHandler value3 = btn1_Click;
			if (_btnBS != null)
			{
				_btnBS.PreviewKeyDown -= value2;
				_btnBS.Click -= value3;
			}
			_btnBS = value;
			if (_btnBS != null)
			{
				_btnBS.PreviewKeyDown += value2;
				_btnBS.Click += value3;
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
			EventHandler value3 = btnClear_Click;
			if (_btnClear != null)
			{
				_btnClear.PreviewKeyDown -= value2;
				_btnClear.Click -= value3;
			}
			_btnClear = value;
			if (_btnClear != null)
			{
				_btnClear.PreviewKeyDown += value2;
				_btnClear.Click += value3;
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
			EventHandler value3 = btn1_Click;
			if (_btn0 != null)
			{
				_btn0.PreviewKeyDown -= value2;
				_btn0.Click -= value3;
			}
			_btn0 = value;
			if (_btn0 != null)
			{
				_btn0.PreviewKeyDown += value2;
				_btn0.Click += value3;
			}
		}
	}

	internal virtual Button btnKeyboard
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnKeyboard;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PreviewKeyDownEventHandler value2 = btn7_PreviewKeyDown;
			EventHandler value3 = btnKeyboard_Click;
			if (_btnKeyboard != null)
			{
				_btnKeyboard.PreviewKeyDown -= value2;
				_btnKeyboard.Click -= value3;
			}
			_btnKeyboard = value;
			if (_btnKeyboard != null)
			{
				_btnKeyboard.PreviewKeyDown += value2;
				_btnKeyboard.Click += value3;
			}
		}
	}

	internal virtual Button btncardSwap
	{
		[DebuggerNonUserCode]
		get
		{
			return _btncardSwap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btncardSwap_Click;
			if (_btncardSwap != null)
			{
				_btncardSwap.Click -= value2;
			}
			_btncardSwap = value;
			if (_btncardSwap != null)
			{
				_btncardSwap.Click += value2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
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

	[method: DebuggerNonUserCode]
	public event OnSwapClick OnSwapButtonClick;

	public UiCtrlPosNumPad()
	{
		base.Load += UiCtrlPosNumPad_Load;
		base.KeyDown += UiCtrlPosNumPad_KeyDown;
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.UiCtrlPosNumPad));
		this.btn7 = new System.Windows.Forms.Button();
		this.btn8 = new System.Windows.Forms.Button();
		this.btn9 = new System.Windows.Forms.Button();
		this.btnEnter = new System.Windows.Forms.Button();
		this.btn4 = new System.Windows.Forms.Button();
		this.btn5 = new System.Windows.Forms.Button();
		this.btn6 = new System.Windows.Forms.Button();
		this.btnBS = new System.Windows.Forms.Button();
		this.btn1 = new System.Windows.Forms.Button();
		this.btn2 = new System.Windows.Forms.Button();
		this.btn3 = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.btn0 = new System.Windows.Forms.Button();
		this.btnKeyboard = new System.Windows.Forms.Button();
		this.btncardSwap = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.SuspendLayout();
		this.btn7.BackColor = System.Drawing.Color.White;
		this.btn7.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btn7;
		System.Drawing.Point location = new System.Drawing.Point(11, 10);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btn7;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		button2.Margin = margin;
		this.btn7.Name = "btn7";
		System.Windows.Forms.Button button3 = this.btn7;
		System.Drawing.Size size = new System.Drawing.Size(61, 55);
		button3.Size = size;
		this.btn7.TabIndex = 1;
		this.btn7.Text = "7";
		this.btn7.UseVisualStyleBackColor = false;
		this.btn8.BackColor = System.Drawing.Color.White;
		this.btn8.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button4 = this.btn8;
		location = new System.Drawing.Point(93, 10);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btn8;
		margin = new System.Windows.Forms.Padding(0);
		button5.Margin = margin;
		this.btn8.Name = "btn8";
		System.Windows.Forms.Button button6 = this.btn8;
		size = new System.Drawing.Size(61, 55);
		button6.Size = size;
		this.btn8.TabIndex = 2;
		this.btn8.Text = "8";
		this.btn8.UseVisualStyleBackColor = false;
		this.btn9.BackColor = System.Drawing.Color.White;
		this.btn9.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btn9;
		location = new System.Drawing.Point(174, 10);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btn9;
		margin = new System.Windows.Forms.Padding(0);
		button8.Margin = margin;
		this.btn9.Name = "btn9";
		System.Windows.Forms.Button button9 = this.btn9;
		size = new System.Drawing.Size(61, 55);
		button9.Size = size;
		this.btn9.TabIndex = 3;
		this.btn9.Text = "9";
		this.btn9.UseVisualStyleBackColor = false;
		this.btnEnter.BackColor = System.Drawing.Color.White;
		this.btnEnter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button10 = this.btnEnter;
		location = new System.Drawing.Point(256, 137);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btnEnter;
		margin = new System.Windows.Forms.Padding(0);
		button11.Margin = margin;
		this.btnEnter.Name = "btnEnter";
		System.Windows.Forms.Button button12 = this.btnEnter;
		size = new System.Drawing.Size(61, 55);
		button12.Size = size;
		this.btnEnter.TabIndex = 4;
		this.btnEnter.Text = "Enter";
		this.btnEnter.UseVisualStyleBackColor = false;
		this.btn4.BackColor = System.Drawing.Color.White;
		this.btn4.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btn4;
		location = new System.Drawing.Point(11, 73);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btn4;
		margin = new System.Windows.Forms.Padding(0);
		button14.Margin = margin;
		this.btn4.Name = "btn4";
		System.Windows.Forms.Button button15 = this.btn4;
		size = new System.Drawing.Size(61, 55);
		button15.Size = size;
		this.btn4.TabIndex = 5;
		this.btn4.Text = "4";
		this.btn4.UseVisualStyleBackColor = false;
		this.btn5.BackColor = System.Drawing.Color.White;
		this.btn5.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button16 = this.btn5;
		location = new System.Drawing.Point(93, 73);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btn5;
		margin = new System.Windows.Forms.Padding(0);
		button17.Margin = margin;
		this.btn5.Name = "btn5";
		System.Windows.Forms.Button button18 = this.btn5;
		size = new System.Drawing.Size(61, 55);
		button18.Size = size;
		this.btn5.TabIndex = 6;
		this.btn5.Text = "5";
		this.btn5.UseVisualStyleBackColor = false;
		this.btn6.BackColor = System.Drawing.Color.White;
		this.btn6.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.btn6;
		location = new System.Drawing.Point(174, 73);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btn6;
		margin = new System.Windows.Forms.Padding(0);
		button20.Margin = margin;
		this.btn6.Name = "btn6";
		System.Windows.Forms.Button button21 = this.btn6;
		size = new System.Drawing.Size(61, 55);
		button21.Size = size;
		this.btn6.TabIndex = 7;
		this.btn6.Text = "6";
		this.btn6.UseVisualStyleBackColor = false;
		this.btnBS.BackColor = System.Drawing.Color.White;
		this.btnBS.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button22 = this.btnBS;
		location = new System.Drawing.Point(256, 10);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btnBS;
		margin = new System.Windows.Forms.Padding(0);
		button23.Margin = margin;
		this.btnBS.Name = "btnBS";
		System.Windows.Forms.Button button24 = this.btnBS;
		size = new System.Drawing.Size(61, 55);
		button24.Size = size;
		this.btnBS.TabIndex = 8;
		this.ToolTip1.SetToolTip(this.btnBS, "Back Space");
		this.btnBS.UseVisualStyleBackColor = false;
		this.btn1.BackColor = System.Drawing.Color.White;
		this.btn1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this.btn1;
		location = new System.Drawing.Point(11, 137);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btn1;
		margin = new System.Windows.Forms.Padding(0);
		button26.Margin = margin;
		this.btn1.Name = "btn1";
		System.Windows.Forms.Button button27 = this.btn1;
		size = new System.Drawing.Size(61, 55);
		button27.Size = size;
		this.btn1.TabIndex = 9;
		this.btn1.Text = "1";
		this.btn1.UseVisualStyleBackColor = false;
		this.btn2.BackColor = System.Drawing.Color.White;
		this.btn2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button28 = this.btn2;
		location = new System.Drawing.Point(93, 137);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btn2;
		margin = new System.Windows.Forms.Padding(0);
		button29.Margin = margin;
		this.btn2.Name = "btn2";
		System.Windows.Forms.Button button30 = this.btn2;
		size = new System.Drawing.Size(61, 55);
		button30.Size = size;
		this.btn2.TabIndex = 10;
		this.btn2.Text = "2";
		this.btn2.UseVisualStyleBackColor = false;
		this.btn3.BackColor = System.Drawing.Color.White;
		this.btn3.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this.btn3;
		location = new System.Drawing.Point(174, 137);
		button31.Location = location;
		System.Windows.Forms.Button button32 = this.btn3;
		margin = new System.Windows.Forms.Padding(0);
		button32.Margin = margin;
		this.btn3.Name = "btn3";
		System.Windows.Forms.Button button33 = this.btn3;
		size = new System.Drawing.Size(61, 55);
		button33.Size = size;
		this.btn3.TabIndex = 11;
		this.btn3.Text = "3";
		this.btn3.UseVisualStyleBackColor = false;
		this.btnClear.BackColor = System.Drawing.Color.White;
		this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button34 = this.btnClear;
		location = new System.Drawing.Point(256, 73);
		button34.Location = location;
		System.Windows.Forms.Button button35 = this.btnClear;
		margin = new System.Windows.Forms.Padding(0);
		button35.Margin = margin;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button36 = this.btnClear;
		size = new System.Drawing.Size(61, 55);
		button36.Size = size;
		this.btnClear.TabIndex = 12;
		this.ToolTip1.SetToolTip(this.btnClear, "Clear");
		this.btnClear.UseVisualStyleBackColor = false;
		this.btn0.BackColor = System.Drawing.Color.White;
		this.btn0.Font = new System.Drawing.Font("Microsoft Sans Serif", 30f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this.btn0;
		location = new System.Drawing.Point(11, 207);
		button37.Location = location;
		System.Windows.Forms.Button button38 = this.btn0;
		margin = new System.Windows.Forms.Padding(0);
		button38.Margin = margin;
		this.btn0.Name = "btn0";
		System.Windows.Forms.Button button39 = this.btn0;
		size = new System.Drawing.Size(61, 55);
		button39.Size = size;
		this.btn0.TabIndex = 13;
		this.btn0.Text = "0";
		this.btn0.UseVisualStyleBackColor = false;
		this.btnKeyboard.BackColor = System.Drawing.Color.White;
		this.btnKeyboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button40 = this.btnKeyboard;
		location = new System.Drawing.Point(93, 207);
		button40.Location = location;
		System.Windows.Forms.Button button41 = this.btnKeyboard;
		margin = new System.Windows.Forms.Padding(0);
		button41.Margin = margin;
		this.btnKeyboard.Name = "btnKeyboard";
		System.Windows.Forms.Button button42 = this.btnKeyboard;
		size = new System.Drawing.Size(61, 55);
		button42.Size = size;
		this.btnKeyboard.TabIndex = 14;
		this.ToolTip1.SetToolTip(this.btnKeyboard, "Display On-Screen Keyboard");
		this.btnKeyboard.UseVisualStyleBackColor = false;
		this.btncardSwap.BackColor = System.Drawing.Color.White;
		this.btncardSwap.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button43 = this.btncardSwap;
		location = new System.Drawing.Point(174, 207);
		button43.Location = location;
		System.Windows.Forms.Button button44 = this.btncardSwap;
		margin = new System.Windows.Forms.Padding(0);
		button44.Margin = margin;
		this.btncardSwap.Name = "btncardSwap";
		System.Windows.Forms.Button button45 = this.btncardSwap;
		size = new System.Drawing.Size(144, 55);
		button45.Size = size;
		this.btncardSwap.TabIndex = 15;
		this.ToolTip1.SetToolTip(this.btncardSwap, "Scan/Swipe Card");
		this.btncardSwap.UseVisualStyleBackColor = false;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "backspace.png");
		this.ImageList1.Images.SetKeyName(1, "cancel.png");
		this.ImageList1.Images.SetKeyName(2, "card_swipe.png");
		this.ImageList1.Images.SetKeyName(3, "keyboard.png");
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Transparent;
		this.Controls.Add(this.btncardSwap);
		this.Controls.Add(this.btnKeyboard);
		this.Controls.Add(this.btn0);
		this.Controls.Add(this.btnClear);
		this.Controls.Add(this.btn3);
		this.Controls.Add(this.btn2);
		this.Controls.Add(this.btn1);
		this.Controls.Add(this.btnBS);
		this.Controls.Add(this.btn6);
		this.Controls.Add(this.btn5);
		this.Controls.Add(this.btn4);
		this.Controls.Add(this.btnEnter);
		this.Controls.Add(this.btn9);
		this.Controls.Add(this.btn8);
		this.Controls.Add(this.btn7);
		this.Name = "UiCtrlPosNumPad";
		size = new System.Drawing.Size(329, 280);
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
			else if (Operators.CompareString(button.Name, "btnClear", TextCompare: false) == 0)
			{
				_EnteredValue = "";
			}
			else if (Operators.CompareString(button.Name, "btnBS", TextCompare: false) == 0 && Operators.CompareString(_EnteredValue, string.Empty, TextCompare: false) != 0)
			{
				_EnteredValue = _EnteredValue.Remove(checked(_EnteredValue.Length - 1), 1);
			}
			_TextValue.Text = _EnteredValue;
			MyProject.Forms.frmPOSLogin.focusUserName = string.Empty;
			MyProject.Forms.frmPOSLogin.focusPwd = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btn7_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				IsLogin = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnKeyboard_Click(object sender, EventArgs e)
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
			if (((object)MyProject.Forms.frmPOSLogin.focusUserName != string.Empty) & ((object)MyProject.Forms.frmPOSLogin.focusPwd == string.Empty))
			{
				MyProject.Forms.frmPOSLogin.txtUserName.Focus();
			}
			else if (((object)MyProject.Forms.frmPOSLogin.focusPwd != string.Empty) & ((object)MyProject.Forms.frmPOSLogin.focusUserName == string.Empty))
			{
				MyProject.Forms.frmPOSLogin.txtPwd.Focus();
			}
			else if (((object)MyProject.Forms.frmPOSLogin.focusUserName != string.Empty || (object)MyProject.Forms.frmPOSLogin.focusPwd != string.Empty) && 0 == 0)
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlPosNumPad_Load(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UiCtrlPosNumPad_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				OnLoginButtonClick?.Invoke();
			}
			if (e.KeyCode == Keys.Escape)
			{
				OSK.Kill();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			_EnteredValue = string.Empty;
			_TextValue.Text = string.Empty;
			_TextValue.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnEnter_Click(object sender, EventArgs e)
	{
		try
		{
			OnLoginButtonClick?.Invoke();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btncardSwap_Click(object sender, EventArgs e)
	{
		try
		{
			OnSwapButtonClick?.Invoke();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
