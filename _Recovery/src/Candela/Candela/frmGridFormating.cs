using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmGridFormating : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("optTop")]
	private RadioButton _optTop;

	[AccessedThroughProperty("optBottom")]
	private RadioButton _optBottom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtGreaterThan")]
	private TextBox _txtGreaterThan;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtLessThan")]
	private TextBox _txtLessThan;

	[AccessedThroughProperty("txtTopValue")]
	private TextBox _txtTopValue;

	[AccessedThroughProperty("txtBottomValue")]
	private TextBox _txtBottomValue;

	[AccessedThroughProperty("Clr")]
	private ColorDialog _Clr;

	[AccessedThroughProperty("cmdColor")]
	private Button _cmdColor;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnApply")]
	private Button _btnApply;

	private Color grdclr;

	private bool _TopSelected;

	private bool _ApplyFormat;

	private int _TopValues;

	private int _BottomValues;

	private long _GreaterThan;

	private long _LessThan;

	private Color _GridColor;

	internal virtual RadioButton optTop
	{
		[DebuggerNonUserCode]
		get
		{
			return _optTop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optTop = value;
		}
	}

	internal virtual RadioButton optBottom
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBottom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optBottom = value;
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

	internal virtual TextBox txtGreaterThan
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGreaterThan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGreaterThan = value;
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

	internal virtual TextBox txtLessThan
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLessThan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLessThan = value;
		}
	}

	internal virtual TextBox txtTopValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTopValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTopValue = value;
		}
	}

	internal virtual TextBox txtBottomValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBottomValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBottomValue = value;
		}
	}

	internal virtual ColorDialog Clr
	{
		[DebuggerNonUserCode]
		get
		{
			return _Clr;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Clr = value;
		}
	}

	internal virtual Button cmdColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmdColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmdColor_Click;
			if (_cmdColor != null)
			{
				_cmdColor.Click -= value2;
			}
			_cmdColor = value;
			if (_cmdColor != null)
			{
				_cmdColor.Click += value2;
			}
		}
	}

	internal virtual Button btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.Click -= value2;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.Click += value2;
			}
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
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

	internal virtual Button btnApply
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApply;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnApply_Click;
			if (_btnApply != null)
			{
				_btnApply.Click -= value2;
			}
			_btnApply = value;
			if (_btnApply != null)
			{
				_btnApply.Click += value2;
			}
		}
	}

	public bool TopSelected
	{
		get
		{
			return _TopSelected;
		}
		set
		{
			_TopSelected = value;
		}
	}

	public bool ApplyFormat
	{
		get
		{
			return _ApplyFormat;
		}
		set
		{
			_ApplyFormat = value;
		}
	}

	public int TopValues
	{
		get
		{
			return _TopValues;
		}
		set
		{
			_TopValues = value;
		}
	}

	public int BottomValues
	{
		get
		{
			return _BottomValues;
		}
		set
		{
			_BottomValues = value;
		}
	}

	public long GreaterThan
	{
		get
		{
			return _GreaterThan;
		}
		set
		{
			_GreaterThan = value;
		}
	}

	public long LessThan
	{
		get
		{
			return _LessThan;
		}
		set
		{
			_LessThan = value;
		}
	}

	public Color GridColor
	{
		get
		{
			return _GridColor;
		}
		set
		{
			_GridColor = value;
		}
	}

	public frmGridFormating()
	{
		base.Load += frmGridFormating_Load;
		__ENCAddToList(this);
		_TopSelected = true;
		_ApplyFormat = true;
		_TopValues = 0;
		_BottomValues = 0;
		_GreaterThan = 0L;
		_LessThan = 0L;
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
		this.optTop = new System.Windows.Forms.RadioButton();
		this.optBottom = new System.Windows.Forms.RadioButton();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtGreaterThan = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtLessThan = new System.Windows.Forms.TextBox();
		this.txtTopValue = new System.Windows.Forms.TextBox();
		this.txtBottomValue = new System.Windows.Forms.TextBox();
		this.Clr = new System.Windows.Forms.ColorDialog();
		this.cmdColor = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnApply = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.optTop.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optTop;
		System.Drawing.Point location = new System.Drawing.Point(18, 12);
		radioButton.Location = location;
		this.optTop.Name = "optTop";
		System.Windows.Forms.RadioButton radioButton2 = this.optTop;
		System.Drawing.Size size = new System.Drawing.Size(44, 17);
		radioButton2.Size = size;
		this.optTop.TabIndex = 0;
		this.optTop.TabStop = true;
		this.optTop.Text = "Top";
		this.optTop.UseVisualStyleBackColor = true;
		this.optBottom.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optBottom;
		location = new System.Drawing.Point(18, 36);
		radioButton3.Location = location;
		this.optBottom.Name = "optBottom";
		System.Windows.Forms.RadioButton radioButton4 = this.optBottom;
		size = new System.Drawing.Size(58, 17);
		radioButton4.Size = size;
		this.optBottom.TabIndex = 1;
		this.optBottom.TabStop = true;
		this.optBottom.Text = "Bottom";
		this.optBottom.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(16, 147);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(19, 13);
		label2.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = ">=";
		this.Label1.Visible = false;
		System.Windows.Forms.TextBox textBox = this.txtGreaterThan;
		location = new System.Drawing.Point(41, 144);
		textBox.Location = location;
		this.txtGreaterThan.Name = "txtGreaterThan";
		System.Windows.Forms.TextBox textBox2 = this.txtGreaterThan;
		size = new System.Drawing.Size(71, 20);
		textBox2.Size = size;
		this.txtGreaterThan.TabIndex = 3;
		this.txtGreaterThan.Visible = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(153, 147);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(19, 13);
		label4.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "<=";
		this.Label2.Visible = false;
		System.Windows.Forms.TextBox textBox3 = this.txtLessThan;
		location = new System.Drawing.Point(190, 147);
		textBox3.Location = location;
		this.txtLessThan.Name = "txtLessThan";
		System.Windows.Forms.TextBox textBox4 = this.txtLessThan;
		size = new System.Drawing.Size(71, 20);
		textBox4.Size = size;
		this.txtLessThan.TabIndex = 5;
		this.txtLessThan.Visible = false;
		System.Windows.Forms.TextBox textBox5 = this.txtTopValue;
		location = new System.Drawing.Point(90, 24);
		textBox5.Location = location;
		this.txtTopValue.Name = "txtTopValue";
		System.Windows.Forms.TextBox textBox6 = this.txtTopValue;
		size = new System.Drawing.Size(71, 20);
		textBox6.Size = size;
		this.txtTopValue.TabIndex = 6;
		System.Windows.Forms.TextBox textBox7 = this.txtBottomValue;
		location = new System.Drawing.Point(94, 140);
		textBox7.Location = location;
		this.txtBottomValue.Name = "txtBottomValue";
		System.Windows.Forms.TextBox textBox8 = this.txtBottomValue;
		size = new System.Drawing.Size(71, 20);
		textBox8.Size = size;
		this.txtBottomValue.TabIndex = 7;
		this.txtBottomValue.Visible = false;
		System.Windows.Forms.Button button = this.cmdColor;
		location = new System.Drawing.Point(90, 59);
		button.Location = location;
		this.cmdColor.Name = "cmdColor";
		System.Windows.Forms.Button button2 = this.cmdColor;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.cmdColor.TabIndex = 8;
		this.cmdColor.Text = "Select Color";
		this.cmdColor.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnClose;
		location = new System.Drawing.Point(141, 97);
		button3.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button4 = this.btnClose;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnClose.TabIndex = 9;
		this.btnClose.Text = "Close";
		this.btnClose.UseVisualStyleBackColor = true;
		this.TextBox1.BackColor = System.Drawing.Color.Aquamarine;
		this.TextBox1.Enabled = false;
		System.Windows.Forms.TextBox textBox9 = this.TextBox1;
		location = new System.Drawing.Point(171, 61);
		textBox9.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox10 = this.TextBox1;
		size = new System.Drawing.Size(34, 20);
		textBox10.Size = size;
		this.TextBox1.TabIndex = 10;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(211, 64);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(68, 13);
		label6.Size = size;
		this.Label3.TabIndex = 11;
		this.Label3.Text = "Default Color";
		System.Windows.Forms.Button button5 = this.btnApply;
		location = new System.Drawing.Point(58, 97);
		button5.Location = location;
		this.btnApply.Name = "btnApply";
		System.Windows.Forms.Button button6 = this.btnApply;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnApply.TabIndex = 12;
		this.btnApply.Text = "Apply";
		this.btnApply.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(292, 150);
		this.ClientSize = size;
		this.Controls.Add(this.btnApply);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.TextBox1);
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.cmdColor);
		this.Controls.Add(this.txtBottomValue);
		this.Controls.Add(this.txtTopValue);
		this.Controls.Add(this.txtLessThan);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtGreaterThan);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.optBottom);
		this.Controls.Add(this.optTop);
		this.MaximizeBox = false;
		this.Name = "frmGridFormating";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Highlight Data in Grid";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmGridFormating_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		optTop.Checked = true;
		txtTopValue.Text = Conversions.ToString(10);
		grdclr = Color.Aquamarine;
	}

	private void cmdColor_Click(object sender, EventArgs e)
	{
		if (Clr.ShowDialog() == DialogResult.OK)
		{
			grdclr = Clr.Color;
			TextBox1.BackColor = Clr.Color;
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		ApplyFormat = false;
		Close();
	}

	private void btnApply_Click(object sender, EventArgs e)
	{
		checked
		{
			if (Validate_Record())
			{
				ApplyFormat = true;
				TopValues = Conversions.ToInteger(txtTopValue.Text);
				BottomValues = (int)Math.Round(Conversion.Val(txtBottomValue.Text + ""));
				GreaterThan = (long)Math.Round(Conversion.Val(txtGreaterThan.Text + ""));
				LessThan = (long)Math.Round(Conversion.Val(txtLessThan.Text + ""));
				GridColor = grdclr;
				if (optTop.Checked)
				{
					TopSelected = true;
				}
				else
				{
					TopSelected = false;
				}
				Close();
			}
		}
	}

	private bool Validate_Record()
	{
		if (!optTop.Checked & !optBottom.Checked)
		{
			MessageBox.Show("Select either Top or Bottom option");
			optTop.Focus();
			return false;
		}
		if (Conversion.Val(txtTopValue.Text) == 0.0)
		{
			MessageBox.Show("Please Enter value");
			txtTopValue.Focus();
			return false;
		}
		return true;
	}
}
