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
public class frmItemQtyModification : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("grpQty")]
	private GroupBox _grpQty;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("btnClearDisc")]
	private Button _btnClearDisc;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private GroupBox _FlowLayoutPanel1;

	[AccessedThroughProperty("LabelQty")]
	private TextBox _LabelQty;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ButtonQtyM")]
	private Button _ButtonQtyM;

	[AccessedThroughProperty("ButtonQtyAdd")]
	private Button _ButtonQtyAdd;

	[AccessedThroughProperty("GroupBox1")]
	private Panel _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("NewTotalProductQty")]
	private Label _NewTotalProductQty;

	[AccessedThroughProperty("ExistingTotalProductQty")]
	private Label _ExistingTotalProductQty;

	private double _Qty;

	private bool _IsAllowEditQty;

	private bool _ApplyQtyChange;

	private Process OSK;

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
			MouseEventHandler value2 = buBksp_MouseUp;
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
			_ButtonPoint = value;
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

	internal virtual GroupBox grpQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpQty = value;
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
			MouseEventHandler value3 = btnOK_MouseUp;
			if (_btnOK != null)
			{
				_btnOK.Click -= value2;
				_btnOK.MouseUp -= value3;
			}
			_btnOK = value;
			if (_btnOK != null)
			{
				_btnOK.Click += value2;
				_btnOK.MouseUp += value3;
			}
		}
	}

	internal virtual Button btnClearDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClearDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = buClear_MouseUp;
			if (_btnClearDisc != null)
			{
				_btnClearDisc.MouseUp -= value2;
			}
			_btnClearDisc = value;
			if (_btnClearDisc != null)
			{
				_btnClearDisc.MouseUp += value2;
			}
		}
	}

	internal virtual GroupBox FlowLayoutPanel1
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

	internal virtual TextBox LabelQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LabelQty_Leave;
			KeyEventHandler value3 = LabelQty_KeyDown;
			KeyPressEventHandler value4 = LabelQty_KeyPress;
			EventHandler value5 = LabelQty_TextChanged;
			if (_LabelQty != null)
			{
				_LabelQty.Leave -= value2;
				_LabelQty.KeyDown -= value3;
				_LabelQty.KeyPress -= value4;
				_LabelQty.TextChanged -= value5;
			}
			_LabelQty = value;
			if (_LabelQty != null)
			{
				_LabelQty.Leave += value2;
				_LabelQty.KeyDown += value3;
				_LabelQty.KeyPress += value4;
				_LabelQty.TextChanged += value5;
			}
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

	internal virtual Button ButtonQtyM
	{
		[DebuggerNonUserCode]
		get
		{
			return _ButtonQtyM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ButtonQtyM_Click;
			if (_ButtonQtyM != null)
			{
				_ButtonQtyM.Click -= value2;
			}
			_ButtonQtyM = value;
			if (_ButtonQtyM != null)
			{
				_ButtonQtyM.Click += value2;
			}
		}
	}

	internal virtual Button ButtonQtyAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _ButtonQtyAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ButtonQtyAdd_Click;
			if (_ButtonQtyAdd != null)
			{
				_ButtonQtyAdd.Click -= value2;
			}
			_ButtonQtyAdd = value;
			if (_ButtonQtyAdd != null)
			{
				_ButtonQtyAdd.Click += value2;
			}
		}
	}

	internal virtual Panel GroupBox1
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

	internal virtual Label NewTotalProductQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _NewTotalProductQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NewTotalProductQty = value;
		}
	}

	internal virtual Label ExistingTotalProductQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _ExistingTotalProductQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ExistingTotalProductQty = value;
		}
	}

	public double Qty
	{
		get
		{
			return _Qty;
		}
		set
		{
			_Qty = value;
		}
	}

	public bool IsAllowEditQty
	{
		get
		{
			return _IsAllowEditQty;
		}
		set
		{
			_IsAllowEditQty = value;
		}
	}

	public bool ApplyQtyChange
	{
		get
		{
			return _ApplyQtyChange;
		}
		set
		{
			_ApplyQtyChange = value;
		}
	}

	public frmItemQtyModification()
	{
		base.Shown += frmItemQtyModification_Shown;
		base.KeyDown += frmItemQtyModification_KeyDown;
		base.Load += frmItemQtyModification_Load;
		__ENCAddToList(this);
		_Qty = 1.0;
		_IsAllowEditQty = false;
		_ApplyQtyChange = false;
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
		this.grpQty = new System.Windows.Forms.GroupBox();
		this.ButtonQtyAdd = new System.Windows.Forms.Button();
		this.ButtonQtyM = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.LabelQty = new System.Windows.Forms.TextBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnClearDisc = new System.Windows.Forms.Button();
		this.FlowLayoutPanel1 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.Panel();
		this.NewTotalProductQty = new System.Windows.Forms.Label();
		this.ExistingTotalProductQty = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.PanelButtons.SuspendLayout();
		this.grpQty.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(9, 146);
		panelButtons.Location = location;
		this.PanelButtons.Name = "PanelButtons";
		System.Windows.Forms.Panel panelButtons2 = this.PanelButtons;
		System.Drawing.Size size = new System.Drawing.Size(308, 258);
		panelButtons2.Size = size;
		this.PanelButtons.TabIndex = 19;
		this.Button0.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button0.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.Button0;
		location = new System.Drawing.Point(105, 196);
		button.Location = location;
		this.Button0.Name = "Button0";
		System.Windows.Forms.Button button2 = this.Button0;
		size = new System.Drawing.Size(99, 59);
		button2.Size = size;
		this.Button0.TabIndex = 15;
		this.Button0.Text = "0";
		this.Button0.UseVisualStyleBackColor = false;
		this.ButtonBackSpace.BackColor = System.Drawing.Color.WhiteSmoke;
		this.ButtonBackSpace.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonBackSpace.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonBackSpace = this.ButtonBackSpace;
		location = new System.Drawing.Point(207, 196);
		buttonBackSpace.Location = location;
		this.ButtonBackSpace.Name = "ButtonBackSpace";
		System.Windows.Forms.Button buttonBackSpace2 = this.ButtonBackSpace;
		size = new System.Drawing.Size(99, 59);
		buttonBackSpace2.Size = size;
		this.ButtonBackSpace.TabIndex = 16;
		this.ButtonBackSpace.UseVisualStyleBackColor = false;
		this.ButtonPoint.BackColor = System.Drawing.Color.WhiteSmoke;
		this.ButtonPoint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonPoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonPoint = this.ButtonPoint;
		location = new System.Drawing.Point(2, 196);
		buttonPoint.Location = location;
		this.ButtonPoint.Name = "ButtonPoint";
		System.Windows.Forms.Button buttonPoint2 = this.ButtonPoint;
		size = new System.Drawing.Size(99, 59);
		buttonPoint2.Size = size;
		this.ButtonPoint.TabIndex = 14;
		this.ButtonPoint.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ButtonPoint.UseVisualStyleBackColor = false;
		this.Button8.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button8;
		location = new System.Drawing.Point(105, 132);
		button3.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button4 = this.Button8;
		size = new System.Drawing.Size(99, 59);
		button4.Size = size;
		this.Button8.TabIndex = 12;
		this.Button8.Text = "8";
		this.Button8.UseVisualStyleBackColor = false;
		this.Button9.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button9;
		location = new System.Drawing.Point(207, 132);
		button5.Location = location;
		System.Windows.Forms.Button button6 = this.Button9;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
		button6.Margin = margin;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button7 = this.Button9;
		size = new System.Drawing.Size(99, 59);
		button7.Size = size;
		this.Button9.TabIndex = 13;
		this.Button9.Text = "9";
		this.Button9.UseVisualStyleBackColor = false;
		this.Button7.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button8 = this.Button7;
		location = new System.Drawing.Point(2, 132);
		button8.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button9 = this.Button7;
		size = new System.Drawing.Size(99, 59);
		button9.Size = size;
		this.Button7.TabIndex = 11;
		this.Button7.Text = "7";
		this.Button7.UseVisualStyleBackColor = false;
		this.Button5.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button10 = this.Button5;
		location = new System.Drawing.Point(105, 68);
		button10.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button11 = this.Button5;
		size = new System.Drawing.Size(99, 59);
		button11.Size = size;
		this.Button5.TabIndex = 9;
		this.Button5.Text = "5";
		this.Button5.UseVisualStyleBackColor = false;
		this.Button6.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button12 = this.Button6;
		location = new System.Drawing.Point(207, 68);
		button12.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button13 = this.Button6;
		size = new System.Drawing.Size(99, 59);
		button13.Size = size;
		this.Button6.TabIndex = 10;
		this.Button6.Text = "6";
		this.Button6.UseVisualStyleBackColor = false;
		this.Button4.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button14 = this.Button4;
		location = new System.Drawing.Point(2, 68);
		button14.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button15 = this.Button4;
		size = new System.Drawing.Size(99, 59);
		button15.Size = size;
		this.Button4.TabIndex = 8;
		this.Button4.Text = "4";
		this.Button4.UseVisualStyleBackColor = false;
		this.Button2.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button16 = this.Button2;
		location = new System.Drawing.Point(105, 3);
		button16.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button17 = this.Button2;
		size = new System.Drawing.Size(99, 59);
		button17.Size = size;
		this.Button2.TabIndex = 6;
		this.Button2.Text = "2";
		this.Button2.UseVisualStyleBackColor = false;
		this.Button3.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button18 = this.Button3;
		location = new System.Drawing.Point(207, 3);
		button18.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button19 = this.Button3;
		size = new System.Drawing.Size(99, 59);
		button19.Size = size;
		this.Button3.TabIndex = 7;
		this.Button3.Text = "3";
		this.Button3.UseVisualStyleBackColor = false;
		this.Button1.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button20 = this.Button1;
		location = new System.Drawing.Point(2, 3);
		button20.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button21 = this.Button1;
		size = new System.Drawing.Size(99, 59);
		button21.Size = size;
		this.Button1.TabIndex = 5;
		this.Button1.Text = "1";
		this.Button1.UseVisualStyleBackColor = false;
		this.grpQty.Controls.Add(this.ButtonQtyAdd);
		this.grpQty.Controls.Add(this.ButtonQtyM);
		this.grpQty.Controls.Add(this.Label1);
		this.grpQty.Controls.Add(this.LabelQty);
		System.Windows.Forms.GroupBox groupBox = this.grpQty;
		location = new System.Drawing.Point(9, 80);
		groupBox.Location = location;
		this.grpQty.Name = "grpQty";
		System.Windows.Forms.GroupBox groupBox2 = this.grpQty;
		size = new System.Drawing.Size(308, 62);
		groupBox2.Size = size;
		this.grpQty.TabIndex = 0;
		this.grpQty.TabStop = false;
		this.ButtonQtyAdd.BackColor = System.Drawing.SystemColors.Control;
		this.ButtonQtyAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonQtyAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ButtonQtyAdd.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button buttonQtyAdd = this.ButtonQtyAdd;
		location = new System.Drawing.Point(219, 9);
		buttonQtyAdd.Location = location;
		this.ButtonQtyAdd.Name = "ButtonQtyAdd";
		System.Windows.Forms.Button buttonQtyAdd2 = this.ButtonQtyAdd;
		size = new System.Drawing.Size(52, 49);
		buttonQtyAdd2.Size = size;
		this.ButtonQtyAdd.TabIndex = 25;
		this.ButtonQtyAdd.Text = "+";
		this.ButtonQtyAdd.UseVisualStyleBackColor = false;
		this.ButtonQtyM.BackColor = System.Drawing.SystemColors.Control;
		this.ButtonQtyM.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonQtyM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ButtonQtyM.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button buttonQtyM = this.ButtonQtyM;
		location = new System.Drawing.Point(52, 9);
		buttonQtyM.Location = location;
		this.ButtonQtyM.Name = "ButtonQtyM";
		System.Windows.Forms.Button buttonQtyM2 = this.ButtonQtyM;
		size = new System.Drawing.Size(52, 49);
		buttonQtyM2.Size = size;
		this.ButtonQtyM.TabIndex = 24;
		this.ButtonQtyM.Text = "-";
		this.ButtonQtyM.UseVisualStyleBackColor = false;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(6, 21);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(34, 18);
		label2.Size = size;
		this.Label1.TabIndex = 23;
		this.Label1.Text = "Qty";
		this.LabelQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox labelQty = this.LabelQty;
		location = new System.Drawing.Point(123, 15);
		labelQty.Location = location;
		this.LabelQty.Multiline = true;
		this.LabelQty.Name = "LabelQty";
		System.Windows.Forms.TextBox labelQty2 = this.LabelQty;
		size = new System.Drawing.Size(81, 36);
		labelQty2.Size = size;
		this.LabelQty.TabIndex = 4;
		this.LabelQty.Tag = "IsRequired";
		this.LabelQty.Text = "0";
		this.LabelQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Panel1.Controls.Add(this.btnOK);
		this.Panel1.Controls.Add(this.btnClearDisc);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(9, 409);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(308, 55);
		panel2.Size = size;
		this.Panel1.TabIndex = 20;
		this.btnOK.BackColor = System.Drawing.Color.FromArgb(26, 188, 156);
		this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnOK.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button22 = this.btnOK;
		location = new System.Drawing.Point(156, 3);
		button22.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button23 = this.btnOK;
		size = new System.Drawing.Size(150, 50);
		button23.Size = size;
		this.btnOK.TabIndex = 20;
		this.btnOK.UseVisualStyleBackColor = false;
		this.btnClearDisc.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
		this.btnClearDisc.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnClearDisc.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClearDisc.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button24 = this.btnClearDisc;
		location = new System.Drawing.Point(2, 3);
		button24.Location = location;
		this.btnClearDisc.Name = "btnClearDisc";
		System.Windows.Forms.Button button25 = this.btnClearDisc;
		size = new System.Drawing.Size(150, 50);
		button25.Size = size;
		this.btnClearDisc.TabIndex = 19;
		this.btnClearDisc.UseVisualStyleBackColor = false;
		this.FlowLayoutPanel1.Controls.Add(this.GroupBox1);
		this.FlowLayoutPanel1.Controls.Add(this.grpQty);
		this.FlowLayoutPanel1.Controls.Add(this.PanelButtons);
		this.FlowLayoutPanel1.Controls.Add(this.Panel1);
		System.Windows.Forms.GroupBox flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(37, 12);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.GroupBox flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(325, 471);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 21;
		this.FlowLayoutPanel1.TabStop = false;
		this.GroupBox1.BackColor = System.Drawing.Color.White;
		this.GroupBox1.Controls.Add(this.NewTotalProductQty);
		this.GroupBox1.Controls.Add(this.ExistingTotalProductQty);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Label4);
		System.Windows.Forms.Panel groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 12);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.Panel groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(308, 66);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 30;
		this.NewTotalProductQty.AutoSize = true;
		this.NewTotalProductQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label newTotalProductQty = this.NewTotalProductQty;
		location = new System.Drawing.Point(234, 32);
		newTotalProductQty.Location = location;
		this.NewTotalProductQty.Name = "NewTotalProductQty";
		System.Windows.Forms.Label newTotalProductQty2 = this.NewTotalProductQty;
		size = new System.Drawing.Size(17, 18);
		newTotalProductQty2.Size = size;
		this.NewTotalProductQty.TabIndex = 35;
		this.NewTotalProductQty.Text = "0";
		this.ExistingTotalProductQty.AutoSize = true;
		this.ExistingTotalProductQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label existingTotalProductQty = this.ExistingTotalProductQty;
		location = new System.Drawing.Point(68, 32);
		existingTotalProductQty.Location = location;
		this.ExistingTotalProductQty.Name = "ExistingTotalProductQty";
		System.Windows.Forms.Label existingTotalProductQty2 = this.ExistingTotalProductQty;
		size = new System.Drawing.Size(17, 18);
		existingTotalProductQty2.Size = size;
		this.ExistingTotalProductQty.TabIndex = 34;
		this.ExistingTotalProductQty.Text = "0";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(142, 33);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(42, 18);
		label4.Size = size;
		this.Label2.TabIndex = 29;
		this.Label2.Text = "---->";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(47, 7);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(67, 18);
		label6.Size = size;
		this.Label3.TabIndex = 30;
		this.Label3.Text = "Existing";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(224, 7);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(41, 18);
		label8.Size = size;
		this.Label4.TabIndex = 31;
		this.Label4.Text = "New";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.DarkGray;
		size = new System.Drawing.Size(390, 521);
		this.ClientSize = size;
		this.Controls.Add(this.FlowLayoutPanel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.KeyPreview = true;
		location = new System.Drawing.Point(406, 568);
		this.Location = location;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmItemQtyModification";
		this.ShowInTaskbar = false;
		this.Text = "Item Qty Modification";
		this.PanelButtons.ResumeLayout(false);
		this.grpQty.ResumeLayout(false);
		this.grpQty.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmItemQtyModification_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.Escape)
			{
				return;
			}
			if (OSK != null)
			{
				if (!OSK.HasExited)
				{
					OSK.Kill();
				}
				else
				{
					Close();
				}
			}
			else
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

	private void frmItemQtyModification_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			ButtonBackSpace.Image = Image.FromFile(Application.StartupPath + "\\Images\\backspace.png");
			btnClearDisc.Image = Image.FromFile(Application.StartupPath + "\\Images\\clear.jpg");
			btnOK.Image = Image.FromFile(Application.StartupPath + "\\Images\\apply.png");
			GroupBox1.BackColor = Color.White;
			ExistingTotalProductQty.BackColor = Color.White;
			NewTotalProductQty.BackColor = Color.White;
			LabelQty.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			ExistingTotalProductQty.Text = Conversions.ToString(Qty);
			Label1.Visible = true;
			ButtonQtyAdd.Visible = true;
			ButtonQtyM.Visible = true;
			LabelQty.Visible = true;
			grpQty.Visible = true;
			ButtonQtyAdd.Focus();
			if (IsAllowEditQty)
			{
				ButtonQtyAdd.Enabled = true;
				ButtonQtyM.Enabled = true;
				LabelQty.Enabled = true;
			}
			else
			{
				ButtonQtyM.Enabled = false;
				ButtonQtyAdd.Enabled = false;
				LabelQty.Enabled = false;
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
			if (sender != Button0 && Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), ".", TextCompare: false))
			{
				if (Operators.CompareString(LabelQty.Text, "0", TextCompare: false) == 0)
				{
					LabelQty.Text = Conversions.ToString(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null));
					return;
				}
				TextBox labelQty = LabelQty;
				labelQty.Text = Conversions.ToString(Operators.AddObject(labelQty.Text, NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null)));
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

	private void buClear_MouseUp(object sender, MouseEventArgs e)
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

	private void buBksp_MouseUp(object sender, MouseEventArgs e)
	{
		try
		{
			if (LabelQty.Text.Length == 0)
			{
				LabelQty.Text = "";
			}
			else
			{
				LabelQty.Text = LabelQty.Text.Substring(0, checked(LabelQty.Text.Length - 1));
			}
			if (Operators.CompareString(LabelQty.Text, "", TextCompare: false) == 0)
			{
				LabelQty.Text = Conversions.ToString(0);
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

	public void btnOK_MouseUp(object sender, MouseEventArgs e)
	{
		try
		{
			if (Convert.ToDouble(NewTotalProductQty.Text) < 0.0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("You cant't return quantity greater than existing quantity");
			}
			else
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

	private void ButtonQtyM_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(LabelQty.Text, "", TextCompare: false) == 0)
			{
				LabelQty.Text = Conversions.ToString(0);
			}
			LabelQty.Text = Conversions.ToString(Convert.ToDouble(LabelQty.Text) - 1.0);
			Qty = Convert.ToDouble(LabelQty.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ButtonQtyAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(LabelQty.Text, "", TextCompare: false) == 0)
			{
				LabelQty.Text = Conversions.ToString(0);
			}
			LabelQty.Text = Conversions.ToString(Convert.ToDouble(LabelQty.Text) + 1.0);
			Qty = Convert.ToDouble(LabelQty.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LabelQty_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(LabelQty.Text.Trim()) & (Operators.CompareString(LabelQty.Text.Trim(), ".", TextCompare: false) != 0))
			{
				LabelQty.Text = "";
			}
			else
			{
				ExistingTotalProductQty.Text = Conversions.ToString(Interaction.IIf(Operators.CompareString(ExistingTotalProductQty.Text, "", TextCompare: false) == 0, 0, ExistingTotalProductQty.Text));
				NewTotalProductQty.Text = Conversions.ToString(Interaction.IIf(Operators.CompareString(NewTotalProductQty.Text, "", TextCompare: false) == 0, 0, NewTotalProductQty.Text));
				NewTotalProductQty.Text = Conversions.ToString(Interaction.IIf(Convert.ToDouble(LabelQty.Text) == 0.0, "0", Convert.ToDouble(ExistingTotalProductQty.Text) + Convert.ToDouble(LabelQty.Text)));
			}
			NewTotalProductQty.Visible = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(LabelQty.Text, "0", TextCompare: false) == 0, false, true));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LabelQty_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar) & (Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) != 0) & !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\r')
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

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			ApplyQtyChange = true;
			if (Operators.CompareString(LabelQty.Text, string.Empty, TextCompare: false) == 0)
			{
				Qty = 0.0;
			}
			else
			{
				Qty = Conversions.ToDouble(LabelQty.Text);
			}
			try
			{
				if (OSK != null && !OSK.HasExited)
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmItemQtyModification_Shown(object sender, EventArgs e)
	{
		try
		{
			LabelQty.Select();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LabelQty_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				btnOK.PerformClick();
				Versioned.CallByName(this, btnOK.Name + "_MouseUp", CallType.Method, null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void LabelQty_Leave(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(LabelQty.Text.Trim()))
		{
			LabelQty.Text = "";
		}
	}
}
