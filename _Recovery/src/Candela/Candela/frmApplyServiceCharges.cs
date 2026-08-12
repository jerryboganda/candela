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
public class frmApplyServiceCharges : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("PanelButtons")]
	private Panel _PanelButtons;

	[AccessedThroughProperty("Button0")]
	private Button _Button0;

	[AccessedThroughProperty("ButtonBackSpace")]
	private Button _ButtonBackSpace;

	[AccessedThroughProperty("ButtonPoint")]
	private Button _ButtonPoint;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("TextBoxValue")]
	private TextBox _TextBoxValue;

	private double _serviceCharges;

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

	internal virtual Button btnOK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOK_Click;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
			}
		}
	}

	internal virtual Panel PanelButtons
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelButtons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelButtons = value;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button0 != null)
			{
				_Button0.MouseUp -= value2;
				_Button0.MouseUp -= value3;
			}
			_Button0 = value;
			if (_Button0 != null)
			{
				_Button0.MouseUp += value2;
				_Button0.MouseUp += value3;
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
			MouseEventHandler value2 = ButtonBackSpace_MouseUp;
			if (_ButtonBackSpace != null)
			{
				_ButtonBackSpace.MouseUp -= value2;
			}
			_ButtonBackSpace = value;
			if (_ButtonBackSpace != null)
			{
				_ButtonBackSpace.MouseUp += value2;
			}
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
			MouseEventHandler value2 = ButtonPoint_Click_1;
			if (_ButtonPoint != null)
			{
				_ButtonPoint.MouseUp -= value2;
			}
			_ButtonPoint = value;
			if (_ButtonPoint != null)
			{
				_ButtonPoint.MouseUp += value2;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button8 != null)
			{
				_Button8.MouseUp -= value2;
				_Button8.MouseUp -= value3;
			}
			_Button8 = value;
			if (_Button8 != null)
			{
				_Button8.MouseUp += value2;
				_Button8.MouseUp += value3;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button9 != null)
			{
				_Button9.MouseUp -= value2;
				_Button9.MouseUp -= value3;
			}
			_Button9 = value;
			if (_Button9 != null)
			{
				_Button9.MouseUp += value2;
				_Button9.MouseUp += value3;
			}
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button7 != null)
			{
				_Button7.MouseUp -= value2;
				_Button7.MouseUp -= value3;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				_Button7.MouseUp += value2;
				_Button7.MouseUp += value3;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button5 != null)
			{
				_Button5.MouseUp -= value2;
				_Button5.MouseUp -= value3;
			}
			_Button5 = value;
			if (_Button5 != null)
			{
				_Button5.MouseUp += value2;
				_Button5.MouseUp += value3;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button6 != null)
			{
				_Button6.MouseUp -= value2;
				_Button6.MouseUp -= value3;
			}
			_Button6 = value;
			if (_Button6 != null)
			{
				_Button6.MouseUp += value2;
				_Button6.MouseUp += value3;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button4 != null)
			{
				_Button4.MouseUp -= value2;
				_Button4.MouseUp -= value3;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.MouseUp += value2;
				_Button4.MouseUp += value3;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button2 != null)
			{
				_Button2.MouseUp -= value2;
				_Button2.MouseUp -= value3;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.MouseUp += value2;
				_Button2.MouseUp += value3;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button3 != null)
			{
				_Button3.MouseUp -= value2;
				_Button3.MouseUp -= value3;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.MouseUp += value2;
				_Button3.MouseUp += value3;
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
			MouseEventHandler value3 = NumericMouseUp;
			if (_Button1 != null)
			{
				_Button1.MouseUp -= value2;
				_Button1.MouseUp -= value3;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.MouseUp += value2;
				_Button1.MouseUp += value3;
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
			_TextBoxValue = value;
		}
	}

	public double serviceCharges
	{
		get
		{
			return _serviceCharges;
		}
		set
		{
			_serviceCharges = value;
		}
	}

	public frmApplyServiceCharges()
	{
		base.KeyDown += frmApplyServiceCharges_KeyDown;
		base.Load += frmApplyServiceCharges_Load;
		__ENCAddToList(this);
		_serviceCharges = 0.0;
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnOK = new System.Windows.Forms.Button();
		this.PanelButtons = new System.Windows.Forms.Panel();
		this.Button0 = new System.Windows.Forms.Button();
		this.ButtonBackSpace = new System.Windows.Forms.Button();
		this.ButtonPoint = new System.Windows.Forms.Button();
		this.Button8 = new System.Windows.Forms.Button();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.TextBoxValue = new System.Windows.Forms.TextBox();
		this.Panel1.SuspendLayout();
		this.PanelButtons.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.btnOK);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 390);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(416, 69);
		panel2.Size = size;
		this.Panel1.TabIndex = 22;
		this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnOK.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button = this.btnOK;
		location = new System.Drawing.Point(145, 10);
		button.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button2 = this.btnOK;
		size = new System.Drawing.Size(137, 50);
		button2.Size = size;
		this.btnOK.TabIndex = 20;
		this.btnOK.Text = "OK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.PanelButtons.Controls.Add(this.Button0);
		this.PanelButtons.Controls.Add(this.ButtonBackSpace);
		this.PanelButtons.Controls.Add(this.ButtonPoint);
		this.PanelButtons.Controls.Add(this.Button8);
		this.PanelButtons.Controls.Add(this.Button9);
		this.PanelButtons.Controls.Add(this.Button7);
		this.PanelButtons.Controls.Add(this.Button5);
		this.PanelButtons.Controls.Add(this.Button6);
		this.PanelButtons.Controls.Add(this.Button4);
		this.PanelButtons.Controls.Add(this.Button2);
		this.PanelButtons.Controls.Add(this.Button3);
		this.PanelButtons.Controls.Add(this.Button1);
		System.Windows.Forms.Panel panelButtons = this.PanelButtons;
		location = new System.Drawing.Point(38, 80);
		panelButtons.Location = location;
		this.PanelButtons.Name = "PanelButtons";
		System.Windows.Forms.Panel panelButtons2 = this.PanelButtons;
		size = new System.Drawing.Size(335, 278);
		panelButtons2.Size = size;
		this.PanelButtons.TabIndex = 25;
		this.Button0.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button0;
		location = new System.Drawing.Point(126, 207);
		button3.Location = location;
		this.Button0.Name = "Button0";
		System.Windows.Forms.Button button4 = this.Button0;
		size = new System.Drawing.Size(99, 59);
		button4.Size = size;
		this.Button0.TabIndex = 29;
		this.Button0.Text = "0";
		this.Button0.UseVisualStyleBackColor = true;
		this.ButtonBackSpace.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonBackSpace.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonBackSpace = this.ButtonBackSpace;
		location = new System.Drawing.Point(228, 207);
		buttonBackSpace.Location = location;
		this.ButtonBackSpace.Name = "ButtonBackSpace";
		System.Windows.Forms.Button buttonBackSpace2 = this.ButtonBackSpace;
		size = new System.Drawing.Size(99, 59);
		buttonBackSpace2.Size = size;
		this.ButtonBackSpace.TabIndex = 28;
		this.ButtonBackSpace.UseVisualStyleBackColor = true;
		this.ButtonPoint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonPoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonPoint = this.ButtonPoint;
		location = new System.Drawing.Point(23, 207);
		buttonPoint.Location = location;
		this.ButtonPoint.Name = "ButtonPoint";
		System.Windows.Forms.Button buttonPoint2 = this.ButtonPoint;
		size = new System.Drawing.Size(99, 59);
		buttonPoint2.Size = size;
		this.ButtonPoint.TabIndex = 27;
		this.ButtonPoint.Text = ".";
		this.ButtonPoint.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ButtonPoint.UseVisualStyleBackColor = true;
		this.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button8;
		location = new System.Drawing.Point(126, 142);
		button5.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button6 = this.Button8;
		size = new System.Drawing.Size(99, 59);
		button6.Size = size;
		this.Button8.TabIndex = 26;
		this.Button8.Text = "8";
		this.Button8.UseVisualStyleBackColor = true;
		this.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button9;
		location = new System.Drawing.Point(228, 142);
		button7.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button8 = this.Button9;
		size = new System.Drawing.Size(99, 59);
		button8.Size = size;
		this.Button9.TabIndex = 25;
		this.Button9.Text = "9";
		this.Button9.UseVisualStyleBackColor = true;
		this.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button7;
		location = new System.Drawing.Point(23, 142);
		button9.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button10 = this.Button7;
		size = new System.Drawing.Size(99, 59);
		button10.Size = size;
		this.Button7.TabIndex = 24;
		this.Button7.Text = "7";
		this.Button7.UseVisualStyleBackColor = true;
		this.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button5;
		location = new System.Drawing.Point(126, 78);
		button11.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button12 = this.Button5;
		size = new System.Drawing.Size(99, 59);
		button12.Size = size;
		this.Button5.TabIndex = 23;
		this.Button5.Text = "5";
		this.Button5.UseVisualStyleBackColor = true;
		this.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button6;
		location = new System.Drawing.Point(228, 78);
		button13.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button14 = this.Button6;
		size = new System.Drawing.Size(99, 59);
		button14.Size = size;
		this.Button6.TabIndex = 22;
		this.Button6.Text = "6";
		this.Button6.UseVisualStyleBackColor = true;
		this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.Button4;
		location = new System.Drawing.Point(23, 78);
		button15.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button16 = this.Button4;
		size = new System.Drawing.Size(99, 59);
		button16.Size = size;
		this.Button4.TabIndex = 21;
		this.Button4.Text = "4";
		this.Button4.UseVisualStyleBackColor = true;
		this.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.Button2;
		location = new System.Drawing.Point(126, 13);
		button17.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button18 = this.Button2;
		size = new System.Drawing.Size(99, 59);
		button18.Size = size;
		this.Button2.TabIndex = 20;
		this.Button2.Text = "2";
		this.Button2.UseVisualStyleBackColor = true;
		this.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.Button3;
		location = new System.Drawing.Point(228, 13);
		button19.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button20 = this.Button3;
		size = new System.Drawing.Size(99, 59);
		button20.Size = size;
		this.Button3.TabIndex = 19;
		this.Button3.Text = "3";
		this.Button3.UseVisualStyleBackColor = true;
		this.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.Button1;
		location = new System.Drawing.Point(23, 13);
		button21.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button22 = this.Button1;
		size = new System.Drawing.Size(99, 59);
		button22.Size = size;
		this.Button1.TabIndex = 18;
		this.Button1.Text = "1";
		this.Button1.UseVisualStyleBackColor = true;
		this.TextBoxValue.Enabled = false;
		this.TextBoxValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBoxValue = this.TextBoxValue;
		location = new System.Drawing.Point(61, 37);
		textBoxValue.Location = location;
		this.TextBoxValue.MaxLength = 10;
		this.TextBoxValue.Name = "TextBoxValue";
		System.Windows.Forms.TextBox textBoxValue2 = this.TextBoxValue;
		size = new System.Drawing.Size(304, 31);
		textBoxValue2.Size = size;
		this.TextBoxValue.TabIndex = 24;
		this.TextBoxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(416, 459);
		this.ClientSize = size;
		this.Controls.Add(this.PanelButtons);
		this.Controls.Add(this.TextBoxValue);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(432, 498);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(432, 498);
		this.MinimumSize = size;
		this.Name = "frmApplyServiceCharges";
		this.Text = "Service Charges";
		this.Panel1.ResumeLayout(false);
		this.PanelButtons.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ButtonPoint_Click_1(object sender, EventArgs e)
	{
		try
		{
			if (TextBoxValue.Text.Length <= 9)
			{
				if ((Operators.CompareString(TextBoxValue.Text, "0", TextCompare: false) == 0) | (Operators.CompareString(TextBoxValue.Text, Strings.Format(0, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))), TextCompare: false) == 0))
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

	public void NumericMouseUp(object sender, EventArgs e)
	{
		try
		{
			if (TextBoxValue.Text.Length <= 9 && !((sender == Button0) & (Operators.CompareString(TextBoxValue.Text, "0", TextCompare: false) == 0)))
			{
				if (((Operators.CompareString(TextBoxValue.Text, Strings.Format(0, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))), TextCompare: false) == 0) | (Operators.CompareString(TextBoxValue.Text, "0", TextCompare: false) == 0)) && Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), ".", TextCompare: false))
				{
					TextBoxValue.Text = "";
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

	private void frmApplyServiceCharges_KeyDown(object sender, KeyEventArgs e)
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

	private void frmApplyServiceCharges_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			TextBoxValue.Text = Strings.Format(serviceCharges, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			btnOK.BackColor = Color.FromArgb(26, 188, 156);
			ButtonBackSpace.Image = Image.FromFile(Application.StartupPath + "\\Images\\backspace.png");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ButtonBackSpace_MouseUp(object sender, MouseEventArgs e)
	{
		try
		{
			if (TextBoxValue.Text.Length == 0)
			{
				TextBoxValue.Text = "";
			}
			else
			{
				TextBoxValue.Text = TextBoxValue.Text.Substring(0, checked(TextBoxValue.Text.Length - 1));
			}
			if (Operators.CompareString(TextBoxValue.Text, "", TextCompare: false) == 0)
			{
				TextBoxValue.Text = Conversions.ToString(0);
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

	private void btnOK_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void NumericMouseUp(object sender, MouseEventArgs e)
	{
	}
}
