using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmUserPrice : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtPriceAndQty")]
	private TextBox _txtPriceAndQty;

	[AccessedThroughProperty("lblCaption")]
	private Label _lblCaption;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("pnlNumPad")]
	private TableLayoutPanel _pnlNumPad;

	[AccessedThroughProperty("pnlNumericbtns")]
	private FlowLayoutPanel _pnlNumericbtns;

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

	[AccessedThroughProperty("btn0")]
	private Button _btn0;

	[AccessedThroughProperty("btnDot")]
	private Button _btnDot;

	[AccessedThroughProperty("FlowLayoutPanel5")]
	private FlowLayoutPanel _FlowLayoutPanel5;

	[AccessedThroughProperty("btnMinus")]
	private Button _btnMinus;

	[AccessedThroughProperty("btnBS")]
	private Button _btnBS;

	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	[AccessedThroughProperty("btnEnter")]
	private Button _btnEnter;

	[AccessedThroughProperty("btn00")]
	private Button _btn00;

	private bool _DisplayKeyPad;

	private double _SalePrice;

	private double _CostPrice;

	private double _Qty;

	internal virtual TextBox txtPriceAndQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPriceAndQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPriceAndQty = value;
		}
	}

	internal virtual Label lblCaption
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCaption;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCaption = value;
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

	internal virtual TableLayoutPanel pnlNumPad
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlNumPad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlNumPad = value;
		}
	}

	internal virtual FlowLayoutPanel pnlNumericbtns
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlNumericbtns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlNumericbtns = value;
		}
	}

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
			EventHandler value2 = btn7_Click;
			if (_btn7 != null)
			{
				_btn7.Click -= value2;
			}
			_btn7 = value;
			if (_btn7 != null)
			{
				_btn7.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn8 != null)
			{
				_btn8.Click -= value2;
			}
			_btn8 = value;
			if (_btn8 != null)
			{
				_btn8.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn9 != null)
			{
				_btn9.Click -= value2;
			}
			_btn9 = value;
			if (_btn9 != null)
			{
				_btn9.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn4 != null)
			{
				_btn4.Click -= value2;
			}
			_btn4 = value;
			if (_btn4 != null)
			{
				_btn4.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn5 != null)
			{
				_btn5.Click -= value2;
			}
			_btn5 = value;
			if (_btn5 != null)
			{
				_btn5.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn6 != null)
			{
				_btn6.Click -= value2;
			}
			_btn6 = value;
			if (_btn6 != null)
			{
				_btn6.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn1 != null)
			{
				_btn1.Click -= value2;
			}
			_btn1 = value;
			if (_btn1 != null)
			{
				_btn1.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn2 != null)
			{
				_btn2.Click -= value2;
			}
			_btn2 = value;
			if (_btn2 != null)
			{
				_btn2.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn3 != null)
			{
				_btn3.Click -= value2;
			}
			_btn3 = value;
			if (_btn3 != null)
			{
				_btn3.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn0 != null)
			{
				_btn0.Click -= value2;
			}
			_btn0 = value;
			if (_btn0 != null)
			{
				_btn0.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btnDot != null)
			{
				_btnDot.Click -= value2;
			}
			_btnDot = value;
			if (_btnDot != null)
			{
				_btnDot.Click += value2;
			}
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel5 = value;
		}
	}

	internal virtual Button btnMinus
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMinus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn7_Click;
			if (_btnMinus != null)
			{
				_btnMinus.Click -= value2;
			}
			_btnMinus = value;
			if (_btnMinus != null)
			{
				_btnMinus.Click += value2;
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
			EventHandler value2 = btnBS_Click;
			if (_btnBS != null)
			{
				_btnBS.Click -= value2;
			}
			_btnBS = value;
			if (_btnBS != null)
			{
				_btnBS.Click += value2;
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
			EventHandler value2 = btnClear_Click;
			if (_btnClear != null)
			{
				_btnClear.Click -= value2;
			}
			_btnClear = value;
			if (_btnClear != null)
			{
				_btnClear.Click += value2;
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
			EventHandler value2 = btnEnter_Click;
			if (_btnEnter != null)
			{
				_btnEnter.Click -= value2;
			}
			_btnEnter = value;
			if (_btnEnter != null)
			{
				_btnEnter.Click += value2;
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
			EventHandler value2 = btn7_Click;
			if (_btn00 != null)
			{
				_btn00.Click -= value2;
			}
			_btn00 = value;
			if (_btn00 != null)
			{
				_btn00.Click += value2;
			}
		}
	}

	public bool DisplayKeyPad
	{
		get
		{
			return _DisplayKeyPad;
		}
		set
		{
			_DisplayKeyPad = value;
		}
	}

	public double SalePrice => _SalePrice;

	public double CostPrice => _CostPrice;

	public double Qty => _Qty;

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
		this.txtPriceAndQty = new System.Windows.Forms.TextBox();
		this.lblCaption = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.pnlNumPad = new System.Windows.Forms.TableLayoutPanel();
		this.pnlNumericbtns = new System.Windows.Forms.FlowLayoutPanel();
		this.btn7 = new System.Windows.Forms.Button();
		this.btn8 = new System.Windows.Forms.Button();
		this.btn9 = new System.Windows.Forms.Button();
		this.btn4 = new System.Windows.Forms.Button();
		this.btn5 = new System.Windows.Forms.Button();
		this.btn6 = new System.Windows.Forms.Button();
		this.btn1 = new System.Windows.Forms.Button();
		this.btn2 = new System.Windows.Forms.Button();
		this.btn3 = new System.Windows.Forms.Button();
		this.btn0 = new System.Windows.Forms.Button();
		this.btnDot = new System.Windows.Forms.Button();
		this.FlowLayoutPanel5 = new System.Windows.Forms.FlowLayoutPanel();
		this.btnMinus = new System.Windows.Forms.Button();
		this.btnBS = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.btnEnter = new System.Windows.Forms.Button();
		this.btn00 = new System.Windows.Forms.Button();
		this.pnlNumPad.SuspendLayout();
		this.pnlNumericbtns.SuspendLayout();
		this.FlowLayoutPanel5.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.TextBox textBox = this.txtPriceAndQty;
		System.Drawing.Point location = new System.Drawing.Point(96, 6);
		textBox.Location = location;
		this.txtPriceAndQty.MaxLength = 15;
		this.txtPriceAndQty.Name = "txtPriceAndQty";
		System.Windows.Forms.TextBox textBox2 = this.txtPriceAndQty;
		System.Drawing.Size size = new System.Drawing.Size(161, 20);
		textBox2.Size = size;
		this.txtPriceAndQty.TabIndex = 14;
		this.txtPriceAndQty.Tag = "";
		this.txtPriceAndQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.lblCaption.BackColor = System.Drawing.Color.Transparent;
		this.lblCaption.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label = this.lblCaption;
		location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.lblCaption.Name = "lblCaption";
		System.Windows.Forms.Label label2 = this.lblCaption;
		size = new System.Drawing.Size(88, 15);
		label2.Size = size;
		this.lblCaption.TabIndex = 13;
		this.lblCaption.Text = "Enter Price && Qty";
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(93, 29);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(167, 15);
		label4.Size = size;
		this.Label1.TabIndex = 15;
		this.Label1.Text = "i.e Sale Price '+' Qty";
		this.pnlNumPad.BackColor = System.Drawing.Color.Transparent;
		this.pnlNumPad.ColumnCount = 2;
		this.pnlNumPad.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.pnlNumPad.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60f));
		this.pnlNumPad.Controls.Add(this.pnlNumericbtns, 0, 0);
		this.pnlNumPad.Controls.Add(this.FlowLayoutPanel5, 1, 0);
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.pnlNumPad;
		location = new System.Drawing.Point(33, 46);
		tableLayoutPanel.Location = location;
		this.pnlNumPad.Name = "pnlNumPad";
		this.pnlNumPad.RowCount = 1;
		this.pnlNumPad.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.pnlNumPad;
		size = new System.Drawing.Size(228, 157);
		tableLayoutPanel2.Size = size;
		this.pnlNumPad.TabIndex = 24;
		this.pnlNumPad.Visible = false;
		this.pnlNumericbtns.Controls.Add(this.btn7);
		this.pnlNumericbtns.Controls.Add(this.btn8);
		this.pnlNumericbtns.Controls.Add(this.btn9);
		this.pnlNumericbtns.Controls.Add(this.btn4);
		this.pnlNumericbtns.Controls.Add(this.btn5);
		this.pnlNumericbtns.Controls.Add(this.btn6);
		this.pnlNumericbtns.Controls.Add(this.btn1);
		this.pnlNumericbtns.Controls.Add(this.btn2);
		this.pnlNumericbtns.Controls.Add(this.btn3);
		this.pnlNumericbtns.Controls.Add(this.btn00);
		this.pnlNumericbtns.Controls.Add(this.btn0);
		this.pnlNumericbtns.Controls.Add(this.btnDot);
		this.pnlNumericbtns.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.pnlNumericbtns;
		location = new System.Drawing.Point(3, 3);
		flowLayoutPanel.Location = location;
		this.pnlNumericbtns.Name = "pnlNumericbtns";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.pnlNumericbtns;
		size = new System.Drawing.Size(162, 151);
		flowLayoutPanel2.Size = size;
		this.pnlNumericbtns.TabIndex = 51;
		this.btn7.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btn7;
		location = new System.Drawing.Point(0, 0);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btn7;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		button2.Margin = margin;
		this.btn7.Name = "btn7";
		System.Windows.Forms.Button button3 = this.btn7;
		size = new System.Drawing.Size(54, 38);
		button3.Size = size;
		this.btn7.TabIndex = 0;
		this.btn7.Text = "7";
		this.btn7.UseVisualStyleBackColor = true;
		this.btn8.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button4 = this.btn8;
		location = new System.Drawing.Point(54, 0);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btn8;
		margin = new System.Windows.Forms.Padding(0);
		button5.Margin = margin;
		this.btn8.Name = "btn8";
		System.Windows.Forms.Button button6 = this.btn8;
		size = new System.Drawing.Size(54, 38);
		button6.Size = size;
		this.btn8.TabIndex = 0;
		this.btn8.Text = "8";
		this.btn8.UseVisualStyleBackColor = true;
		this.btn9.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btn9;
		location = new System.Drawing.Point(108, 0);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btn9;
		margin = new System.Windows.Forms.Padding(0);
		button8.Margin = margin;
		this.btn9.Name = "btn9";
		System.Windows.Forms.Button button9 = this.btn9;
		size = new System.Drawing.Size(54, 38);
		button9.Size = size;
		this.btn9.TabIndex = 0;
		this.btn9.Text = "9";
		this.btn9.UseVisualStyleBackColor = true;
		this.btn4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button10 = this.btn4;
		location = new System.Drawing.Point(0, 38);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btn4;
		margin = new System.Windows.Forms.Padding(0);
		button11.Margin = margin;
		this.btn4.Name = "btn4";
		System.Windows.Forms.Button button12 = this.btn4;
		size = new System.Drawing.Size(54, 38);
		button12.Size = size;
		this.btn4.TabIndex = 0;
		this.btn4.Text = "4";
		this.btn4.UseVisualStyleBackColor = true;
		this.btn5.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btn5;
		location = new System.Drawing.Point(54, 38);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btn5;
		margin = new System.Windows.Forms.Padding(0);
		button14.Margin = margin;
		this.btn5.Name = "btn5";
		System.Windows.Forms.Button button15 = this.btn5;
		size = new System.Drawing.Size(54, 38);
		button15.Size = size;
		this.btn5.TabIndex = 0;
		this.btn5.Text = "5";
		this.btn5.UseVisualStyleBackColor = true;
		this.btn6.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button16 = this.btn6;
		location = new System.Drawing.Point(108, 38);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btn6;
		margin = new System.Windows.Forms.Padding(0);
		button17.Margin = margin;
		this.btn6.Name = "btn6";
		System.Windows.Forms.Button button18 = this.btn6;
		size = new System.Drawing.Size(54, 38);
		button18.Size = size;
		this.btn6.TabIndex = 0;
		this.btn6.Text = "6";
		this.btn6.UseVisualStyleBackColor = true;
		this.btn1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.btn1;
		location = new System.Drawing.Point(0, 76);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btn1;
		margin = new System.Windows.Forms.Padding(0);
		button20.Margin = margin;
		this.btn1.Name = "btn1";
		System.Windows.Forms.Button button21 = this.btn1;
		size = new System.Drawing.Size(54, 38);
		button21.Size = size;
		this.btn1.TabIndex = 0;
		this.btn1.Text = "1";
		this.btn1.UseVisualStyleBackColor = true;
		this.btn2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button22 = this.btn2;
		location = new System.Drawing.Point(54, 76);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btn2;
		margin = new System.Windows.Forms.Padding(0);
		button23.Margin = margin;
		this.btn2.Name = "btn2";
		System.Windows.Forms.Button button24 = this.btn2;
		size = new System.Drawing.Size(54, 38);
		button24.Size = size;
		this.btn2.TabIndex = 0;
		this.btn2.Text = "2";
		this.btn2.UseVisualStyleBackColor = true;
		this.btn3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this.btn3;
		location = new System.Drawing.Point(108, 76);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btn3;
		margin = new System.Windows.Forms.Padding(0);
		button26.Margin = margin;
		this.btn3.Name = "btn3";
		System.Windows.Forms.Button button27 = this.btn3;
		size = new System.Drawing.Size(54, 38);
		button27.Size = size;
		this.btn3.TabIndex = 0;
		this.btn3.Text = "3";
		this.btn3.UseVisualStyleBackColor = true;
		this.btn0.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button28 = this.btn0;
		location = new System.Drawing.Point(54, 114);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btn0;
		margin = new System.Windows.Forms.Padding(0);
		button29.Margin = margin;
		this.btn0.Name = "btn0";
		System.Windows.Forms.Button button30 = this.btn0;
		size = new System.Drawing.Size(54, 38);
		button30.Size = size;
		this.btn0.TabIndex = 0;
		this.btn0.Text = ".";
		this.btn0.UseVisualStyleBackColor = true;
		this.btnDot.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this.btnDot;
		location = new System.Drawing.Point(108, 114);
		button31.Location = location;
		System.Windows.Forms.Button button32 = this.btnDot;
		margin = new System.Windows.Forms.Padding(0);
		button32.Margin = margin;
		this.btnDot.Name = "btnDot";
		System.Windows.Forms.Button button33 = this.btnDot;
		size = new System.Drawing.Size(54, 38);
		button33.Size = size;
		this.btnDot.TabIndex = 0;
		this.btnDot.Text = "+";
		this.btnDot.UseVisualStyleBackColor = true;
		this.FlowLayoutPanel5.Controls.Add(this.btnMinus);
		this.FlowLayoutPanel5.Controls.Add(this.btnBS);
		this.FlowLayoutPanel5.Controls.Add(this.btnClear);
		this.FlowLayoutPanel5.Controls.Add(this.btnEnter);
		this.FlowLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3 = this.FlowLayoutPanel5;
		location = new System.Drawing.Point(171, 3);
		flowLayoutPanel3.Location = location;
		this.FlowLayoutPanel5.Name = "FlowLayoutPanel5";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4 = this.FlowLayoutPanel5;
		size = new System.Drawing.Size(54, 151);
		flowLayoutPanel4.Size = size;
		this.FlowLayoutPanel5.TabIndex = 52;
		this.btnMinus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button34 = this.btnMinus;
		location = new System.Drawing.Point(0, 0);
		button34.Location = location;
		System.Windows.Forms.Button button35 = this.btnMinus;
		margin = new System.Windows.Forms.Padding(0);
		button35.Margin = margin;
		this.btnMinus.Name = "btnMinus";
		System.Windows.Forms.Button button36 = this.btnMinus;
		margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
		button36.Padding = margin;
		System.Windows.Forms.Button button37 = this.btnMinus;
		size = new System.Drawing.Size(54, 38);
		button37.Size = size;
		this.btnMinus.TabIndex = 2;
		this.btnMinus.Text = "+/-";
		this.btnMinus.UseVisualStyleBackColor = true;
		this.btnBS.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button38 = this.btnBS;
		location = new System.Drawing.Point(0, 38);
		button38.Location = location;
		System.Windows.Forms.Button button39 = this.btnBS;
		margin = new System.Windows.Forms.Padding(0);
		button39.Margin = margin;
		this.btnBS.Name = "btnBS";
		System.Windows.Forms.Button button40 = this.btnBS;
		size = new System.Drawing.Size(54, 38);
		button40.Size = size;
		this.btnBS.TabIndex = 3;
		this.btnBS.Text = "Back Space";
		this.btnBS.UseVisualStyleBackColor = true;
		this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button41 = this.btnClear;
		location = new System.Drawing.Point(0, 76);
		button41.Location = location;
		System.Windows.Forms.Button button42 = this.btnClear;
		margin = new System.Windows.Forms.Padding(0);
		button42.Margin = margin;
		this.btnClear.Name = "btnClear";
		System.Windows.Forms.Button button43 = this.btnClear;
		size = new System.Drawing.Size(54, 38);
		button43.Size = size;
		this.btnClear.TabIndex = 0;
		this.btnClear.Text = "CLR";
		this.btnClear.UseVisualStyleBackColor = true;
		this.btnEnter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnEnter.Image = Candela.My.Resources.Resources.enter;
		System.Windows.Forms.Button button44 = this.btnEnter;
		location = new System.Drawing.Point(0, 114);
		button44.Location = location;
		System.Windows.Forms.Button button45 = this.btnEnter;
		margin = new System.Windows.Forms.Padding(0);
		button45.Margin = margin;
		this.btnEnter.Name = "btnEnter";
		System.Windows.Forms.Button button46 = this.btnEnter;
		size = new System.Drawing.Size(54, 38);
		button46.Size = size;
		this.btnEnter.TabIndex = 0;
		this.btnEnter.UseVisualStyleBackColor = true;
		this.btn00.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this.btn00;
		location = new System.Drawing.Point(0, 114);
		button47.Location = location;
		System.Windows.Forms.Button button48 = this.btn00;
		margin = new System.Windows.Forms.Padding(0);
		button48.Margin = margin;
		this.btn00.Name = "btn00";
		System.Windows.Forms.Button button49 = this.btn00;
		size = new System.Drawing.Size(54, 38);
		button49.Size = size;
		this.btn00.TabIndex = 0;
		this.btn00.Text = "0";
		this.btn00.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Gray;
		size = new System.Drawing.Size(269, 209);
		this.ClientSize = size;
		this.Controls.Add(this.pnlNumPad);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtPriceAndQty);
		this.Controls.Add(this.lblCaption);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmUserPrice";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.pnlNumPad.ResumeLayout(false);
		this.pnlNumericbtns.ResumeLayout(false);
		this.FlowLayoutPanel5.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmUserPrice_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtPriceAndQty.Text.Trim(), "", TextCompare: false) == 0)
			{
				e.Cancel = true;
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidPrc"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			txtPriceAndQty.Text = "";
			ProjectData.ClearProjectError();
		}
	}

	private void frmUserPrice_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				_SalePrice = 0.0;
				_CostPrice = 0.0;
				_Qty = 0.0;
				if (txtPriceAndQty.Text.Trim().Length <= 0)
				{
					return;
				}
				string[] array = txtPriceAndQty.Text.Trim().Split('+');
				if (Information.UBound(array) >= 0)
				{
					if (!Versioned.IsNumeric(array[0]))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMessagecheckvalidPrice"));
						return;
					}
					_SalePrice = Conversion.Val(array[0]);
				}
				if (Information.UBound(array) >= 1)
				{
					if (!Versioned.IsNumeric(array[1]))
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMessagecheckvalidqty"));
						return;
					}
					_Qty = Conversion.Val(array[1]);
				}
				Close();
			}
			else if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			txtPriceAndQty.Text = "";
			ProjectData.ClearProjectError();
		}
	}

	private void frmUserPrice_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	public frmUserPrice()
	{
		base.FormClosing += frmUserPrice_FormClosing;
		base.KeyDown += frmUserPrice_KeyDown;
		base.KeyPress += frmUserPrice_KeyPress;
		base.Load += frmUserPrice_Load;
		__ENCAddToList(this);
		_SalePrice = 0.0;
		_CostPrice = 0.0;
		_Qty = 0.0;
		InitializeComponent();
	}

	private void frmUserPrice_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Touch_Pad").ToString().ToUpper(), "FALSE", TextCompare: false) != 0)
				{
					pnlNumPad.Visible = true;
					Size = GetPreferredSize(Size);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			txtPriceAndQty.Focus();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btn7_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btnMinus.Name, TextCompare: false) == 0)
			{
				if (txtPriceAndQty.Text.Length != 0)
				{
					if (txtPriceAndQty.Text.Contains("+"))
					{
						string text = txtPriceAndQty.Text.Split('+')[0].ToString();
						string inputStr = txtPriceAndQty.Text.Split('+')[1].ToString();
						inputStr = Conversions.ToString(Conversion.Val(inputStr) * -1.0);
						txtPriceAndQty.Text = text + "+" + inputStr;
					}
					else
					{
						txtPriceAndQty.Text = Conversions.ToString(Conversion.Val(txtPriceAndQty.Text) * -1.0);
					}
				}
			}
			else if (txtPriceAndQty.Text.Length == 0)
			{
				txtPriceAndQty.Text = button.Text;
			}
			else if ((Operators.CompareString(button.Text, "+", TextCompare: false) == 0 && txtPriceAndQty.Text.Contains("+")) ? true : false)
			{
				txtPriceAndQty.Text = txtPriceAndQty.Text;
			}
			else
			{
				txtPriceAndQty.Text += button.Text;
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

	private void btnBS_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtPriceAndQty.Text.Length > 0)
			{
				txtPriceAndQty.Text = txtPriceAndQty.Text.Substring(0, checked(txtPriceAndQty.Text.Length - 1));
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

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			txtPriceAndQty.Text = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnEnter_Click(object sender, EventArgs e)
	{
		try
		{
			KeyEventArgs e2 = new KeyEventArgs(Keys.Return);
			frmUserPrice_KeyDown(this, e2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			txtPriceAndQty.Text = "";
			ProjectData.ClearProjectError();
		}
	}
}
