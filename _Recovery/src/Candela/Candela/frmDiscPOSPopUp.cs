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
public class frmDiscPOSPopUp : Form
{
	public delegate void DataChangedEventHandler(object sender, EventArgs e);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ButtonQtyM")]
	private Button _ButtonQtyM;

	[AccessedThroughProperty("ButtonQtyAdd")]
	private Button _ButtonQtyAdd;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabAmount")]
	private TabPage _TabAmount;

	[AccessedThroughProperty("TabPercentage")]
	private TabPage _TabPercentage;

	[AccessedThroughProperty("TabSetPrice")]
	private TabPage _TabSetPrice;

	[AccessedThroughProperty("TextBoxValue")]
	private TextBox _TextBoxValue;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[AccessedThroughProperty("btnClearDisc")]
	private Button _btnClearDisc;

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

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("grpQty")]
	private GroupBox _grpQty;

	[AccessedThroughProperty("btnPlusMinus")]
	private Button _btnPlusMinus;

	[AccessedThroughProperty("LabelQty")]
	private TextBox _LabelQty;

	private int CurrentTab;

	private string vData;

	private string _TouchName;

	private double _Qty;

	private double _Price;

	private string _DiscType;

	private double _DiscAmt;

	private double _DiscP;

	private bool _IsProductDiscount;

	private bool _ApplyDiscChange;

	private bool _ApplyQtyChange;

	private bool _SrviceCharges;

	private bool _IsAdjustmentDiscount;

	private string _CalledFrom;

	private bool _IsAllowEditQty;

	public int IsQtyLabelFocused;

	private Process OSK;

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

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = LabelQty_LostFocus;
			EventHandler value3 = TabControl1_SelectedIndexChanged;
			if (_TabControl1 != null)
			{
				_TabControl1.GotFocus -= value2;
				_TabControl1.SelectedIndexChanged -= value3;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.GotFocus += value2;
				_TabControl1.SelectedIndexChanged += value3;
			}
		}
	}

	internal virtual TabPage TabAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAmount = value;
		}
	}

	internal virtual TabPage TabPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPercentage = value;
		}
	}

	internal virtual TabPage TabSetPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSetPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSetPrice = value;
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
			EventHandler value2 = LabelQty_LostFocus;
			KeyPressEventHandler value3 = TextBoxValue_KeyPress;
			if (_TextBoxValue != null)
			{
				_TextBoxValue.GotFocus -= value2;
				_TextBoxValue.KeyPress -= value3;
			}
			_TextBoxValue = value;
			if (_TextBoxValue != null)
			{
				_TextBoxValue.GotFocus += value2;
				_TextBoxValue.KeyPress += value3;
			}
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
			EventHandler value2 = ButtonPoint_Click_1;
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

	internal virtual Button btnPlusMinus
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPlusMinus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPlusMinus_Click;
			if (_btnPlusMinus != null)
			{
				_btnPlusMinus.Click -= value2;
			}
			_btnPlusMinus = value;
			if (_btnPlusMinus != null)
			{
				_btnPlusMinus.Click += value2;
			}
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
			EventHandler value3 = LabelQty_GotFocus;
			KeyEventHandler value4 = LabelQty_KeyDown;
			KeyPressEventHandler value5 = LabelQty_KeyPress;
			EventHandler value6 = LabelQty_TextChanged;
			EventHandler value7 = LabelQty_Enter;
			if (_LabelQty != null)
			{
				_LabelQty.Leave -= value2;
				_LabelQty.GotFocus -= value3;
				_LabelQty.KeyDown -= value4;
				_LabelQty.KeyPress -= value5;
				_LabelQty.TextChanged -= value6;
				_LabelQty.Enter -= value7;
			}
			_LabelQty = value;
			if (_LabelQty != null)
			{
				_LabelQty.Leave += value2;
				_LabelQty.GotFocus += value3;
				_LabelQty.KeyDown += value4;
				_LabelQty.KeyPress += value5;
				_LabelQty.TextChanged += value6;
				_LabelQty.Enter += value7;
			}
		}
	}

	public string Data
	{
		get
		{
			return vData;
		}
		set
		{
			if (Operators.CompareString(value, "", TextCompare: false) == 0)
			{
				value = "0";
			}
			vData = value;
			DataChanged?.Invoke(this, new EventArgs());
		}
	}

	public string TouchName
	{
		get
		{
			return _TouchName;
		}
		set
		{
			_TouchName = value;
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

	public double Price
	{
		get
		{
			return _Price;
		}
		set
		{
			_Price = value;
		}
	}

	public string DiscType
	{
		get
		{
			return _DiscType;
		}
		set
		{
			_DiscType = value;
		}
	}

	public double DiscAmt
	{
		get
		{
			return _DiscAmt;
		}
		set
		{
			_DiscAmt = value;
		}
	}

	public double DiscP
	{
		get
		{
			return _DiscP;
		}
		set
		{
			_DiscP = value;
		}
	}

	public bool IsProductDiscount
	{
		get
		{
			return _IsProductDiscount;
		}
		set
		{
			_IsProductDiscount = value;
		}
	}

	public bool ApplyDiscChange
	{
		get
		{
			return _ApplyDiscChange;
		}
		set
		{
			_ApplyDiscChange = value;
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

	public bool SrviceCharges
	{
		get
		{
			return _SrviceCharges;
		}
		set
		{
			_SrviceCharges = value;
		}
	}

	public bool IsAdjustmentDiscount
	{
		get
		{
			return _IsAdjustmentDiscount;
		}
		set
		{
			_IsAdjustmentDiscount = value;
		}
	}

	public string CalledFrom
	{
		get
		{
			return _CalledFrom;
		}
		set
		{
			_CalledFrom = value;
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

	[method: DebuggerNonUserCode]
	public event DataChangedEventHandler DataChanged;

	public frmDiscPOSPopUp()
	{
		base.KeyDown += frmDiscPOSPopUp_KeyDown;
		base.Load += frmDiscPOSPopUp_Load;
		base.Shown += frmDiscPOSPopUp_Shown;
		__ENCAddToList(this);
		vData = "";
		_TouchName = string.Empty;
		_Qty = 1.0;
		_Price = 0.0;
		_DiscType = string.Empty;
		_DiscAmt = 0.0;
		_DiscP = 0.0;
		_IsProductDiscount = true;
		_ApplyDiscChange = false;
		_ApplyQtyChange = false;
		_SrviceCharges = false;
		_IsAdjustmentDiscount = false;
		_CalledFrom = string.Empty;
		_IsAllowEditQty = false;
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
		this.Label1 = new System.Windows.Forms.Label();
		this.ButtonQtyM = new System.Windows.Forms.Button();
		this.ButtonQtyAdd = new System.Windows.Forms.Button();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabAmount = new System.Windows.Forms.TabPage();
		this.TabPercentage = new System.Windows.Forms.TabPage();
		this.TabSetPrice = new System.Windows.Forms.TabPage();
		this.TextBoxValue = new System.Windows.Forms.TextBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnClearDisc = new System.Windows.Forms.Button();
		this.PanelButtons = new System.Windows.Forms.Panel();
		this.btnPlusMinus = new System.Windows.Forms.Button();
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
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.grpQty = new System.Windows.Forms.GroupBox();
		this.LabelQty = new System.Windows.Forms.TextBox();
		this.TabControl1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.PanelButtons.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.grpQty.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.SystemColors.Control;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(119, 9);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(76, 20);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Quantity";
		this.ButtonQtyM.BackColor = System.Drawing.SystemColors.Control;
		this.ButtonQtyM.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonQtyM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ButtonQtyM.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button buttonQtyM = this.ButtonQtyM;
		location = new System.Drawing.Point(52, 32);
		buttonQtyM.Location = location;
		this.ButtonQtyM.Name = "ButtonQtyM";
		System.Windows.Forms.Button buttonQtyM2 = this.ButtonQtyM;
		size = new System.Drawing.Size(52, 49);
		buttonQtyM2.Size = size;
		this.ButtonQtyM.TabIndex = 3;
		this.ButtonQtyM.Text = "-";
		this.ButtonQtyM.UseVisualStyleBackColor = false;
		this.ButtonQtyAdd.BackColor = System.Drawing.SystemColors.Control;
		this.ButtonQtyAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonQtyAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.ButtonQtyAdd.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button buttonQtyAdd = this.ButtonQtyAdd;
		location = new System.Drawing.Point(219, 32);
		buttonQtyAdd.Location = location;
		this.ButtonQtyAdd.Name = "ButtonQtyAdd";
		System.Windows.Forms.Button buttonQtyAdd2 = this.ButtonQtyAdd;
		size = new System.Drawing.Size(52, 49);
		buttonQtyAdd2.Size = size;
		this.ButtonQtyAdd.TabIndex = 2;
		this.ButtonQtyAdd.Text = "+";
		this.ButtonQtyAdd.UseVisualStyleBackColor = false;
		this.TabControl1.Controls.Add(this.TabAmount);
		this.TabControl1.Controls.Add(this.TabPercentage);
		this.TabControl1.Controls.Add(this.TabSetPrice);
		this.TabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		size = new System.Drawing.Size(101, 29);
		tabControl.ItemSize = size;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		location = new System.Drawing.Point(3, 101);
		tabControl2.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		size = new System.Drawing.Size(306, 33);
		tabControl3.Size = size;
		this.TabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
		this.TabControl1.TabIndex = 4;
		this.TabAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabPage tabAmount = this.TabAmount;
		location = new System.Drawing.Point(4, 33);
		tabAmount.Location = location;
		this.TabAmount.Name = "TabAmount";
		System.Windows.Forms.TabPage tabAmount2 = this.TabAmount;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabAmount2.Padding = padding;
		System.Windows.Forms.TabPage tabAmount3 = this.TabAmount;
		size = new System.Drawing.Size(298, 0);
		tabAmount3.Size = size;
		this.TabAmount.TabIndex = 0;
		this.TabAmount.Text = "Disc. Amount";
		this.TabAmount.UseVisualStyleBackColor = true;
		this.TabPercentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabPage tabPercentage = this.TabPercentage;
		location = new System.Drawing.Point(4, 33);
		tabPercentage.Location = location;
		this.TabPercentage.Name = "TabPercentage";
		System.Windows.Forms.TabPage tabPercentage2 = this.TabPercentage;
		padding = new System.Windows.Forms.Padding(3);
		tabPercentage2.Padding = padding;
		System.Windows.Forms.TabPage tabPercentage3 = this.TabPercentage;
		size = new System.Drawing.Size(298, 0);
		tabPercentage3.Size = size;
		this.TabPercentage.TabIndex = 1;
		this.TabPercentage.Text = "        Disc. %   ";
		this.TabPercentage.UseVisualStyleBackColor = true;
		this.TabSetPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabPage tabSetPrice = this.TabSetPrice;
		location = new System.Drawing.Point(4, 33);
		tabSetPrice.Location = location;
		this.TabSetPrice.Name = "TabSetPrice";
		System.Windows.Forms.TabPage tabSetPrice2 = this.TabSetPrice;
		padding = new System.Windows.Forms.Padding(3);
		tabSetPrice2.Padding = padding;
		System.Windows.Forms.TabPage tabSetPrice3 = this.TabSetPrice;
		size = new System.Drawing.Size(298, 0);
		tabSetPrice3.Size = size;
		this.TabSetPrice.TabIndex = 2;
		this.TabSetPrice.Text = "  Set Price";
		this.TabSetPrice.UseVisualStyleBackColor = true;
		this.TextBoxValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBoxValue = this.TextBoxValue;
		location = new System.Drawing.Point(3, 140);
		textBoxValue.Location = location;
		this.TextBoxValue.MaxLength = 10;
		this.TextBoxValue.Name = "TextBoxValue";
		System.Windows.Forms.TextBox textBoxValue2 = this.TextBoxValue;
		size = new System.Drawing.Size(306, 35);
		textBoxValue2.Size = size;
		this.TextBoxValue.TabIndex = 5;
		this.TextBoxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Panel1.Controls.Add(this.btnOK);
		this.Panel1.Controls.Add(this.btnClearDisc);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(3, 519);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(310, 51);
		panel2.Size = size;
		this.Panel1.TabIndex = 18;
		this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnOK.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button = this.btnOK;
		location = new System.Drawing.Point(156, 4);
		button.Location = location;
		this.btnOK.Name = "btnOK";
		System.Windows.Forms.Button button2 = this.btnOK;
		size = new System.Drawing.Size(150, 43);
		button2.Size = size;
		this.btnOK.TabIndex = 20;
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnClearDisc.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnClearDisc.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClearDisc.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button3 = this.btnClearDisc;
		location = new System.Drawing.Point(2, 4);
		button3.Location = location;
		this.btnClearDisc.Name = "btnClearDisc";
		System.Windows.Forms.Button button4 = this.btnClearDisc;
		size = new System.Drawing.Size(150, 43);
		button4.Size = size;
		this.btnClearDisc.TabIndex = 19;
		this.btnClearDisc.UseVisualStyleBackColor = true;
		this.PanelButtons.Controls.Add(this.btnPlusMinus);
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
		location = new System.Drawing.Point(3, 181);
		panelButtons.Location = location;
		this.PanelButtons.Name = "PanelButtons";
		System.Windows.Forms.Panel panelButtons2 = this.PanelButtons;
		size = new System.Drawing.Size(310, 332);
		panelButtons2.Size = size;
		this.PanelButtons.TabIndex = 19;
		this.btnPlusMinus.BackColor = System.Drawing.Color.WhiteSmoke;
		this.btnPlusMinus.Enabled = false;
		this.btnPlusMinus.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnPlusMinus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.btnPlusMinus;
		location = new System.Drawing.Point(2, 265);
		button5.Location = location;
		this.btnPlusMinus.Name = "btnPlusMinus";
		System.Windows.Forms.Button button6 = this.btnPlusMinus;
		size = new System.Drawing.Size(304, 59);
		button6.Size = size;
		this.btnPlusMinus.TabIndex = 32;
		this.btnPlusMinus.Text = "+/-";
		this.btnPlusMinus.UseVisualStyleBackColor = false;
		this.btnPlusMinus.Visible = false;
		this.Button0.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button0.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button0;
		location = new System.Drawing.Point(105, 200);
		button7.Location = location;
		this.Button0.Name = "Button0";
		System.Windows.Forms.Button button8 = this.Button0;
		size = new System.Drawing.Size(99, 59);
		button8.Size = size;
		this.Button0.TabIndex = 15;
		this.Button0.Text = "0";
		this.Button0.UseVisualStyleBackColor = false;
		this.ButtonBackSpace.BackColor = System.Drawing.Color.WhiteSmoke;
		this.ButtonBackSpace.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.ButtonBackSpace.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button buttonBackSpace = this.ButtonBackSpace;
		location = new System.Drawing.Point(207, 200);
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
		location = new System.Drawing.Point(2, 200);
		buttonPoint.Location = location;
		this.ButtonPoint.Name = "ButtonPoint";
		System.Windows.Forms.Button buttonPoint2 = this.ButtonPoint;
		size = new System.Drawing.Size(99, 59);
		buttonPoint2.Size = size;
		this.ButtonPoint.TabIndex = 14;
		this.ButtonPoint.Text = ".";
		this.ButtonPoint.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.ButtonPoint.UseVisualStyleBackColor = false;
		this.Button8.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button8;
		location = new System.Drawing.Point(105, 136);
		button9.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button10 = this.Button8;
		size = new System.Drawing.Size(99, 59);
		button10.Size = size;
		this.Button8.TabIndex = 12;
		this.Button8.Text = "8";
		this.Button8.UseVisualStyleBackColor = false;
		this.Button9.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button9;
		location = new System.Drawing.Point(207, 136);
		button11.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button12 = this.Button9;
		size = new System.Drawing.Size(99, 59);
		button12.Size = size;
		this.Button9.TabIndex = 13;
		this.Button9.Text = "9";
		this.Button9.UseVisualStyleBackColor = false;
		this.Button7.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button7;
		location = new System.Drawing.Point(2, 136);
		button13.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button14 = this.Button7;
		size = new System.Drawing.Size(99, 59);
		button14.Size = size;
		this.Button7.TabIndex = 11;
		this.Button7.Text = "7";
		this.Button7.UseVisualStyleBackColor = false;
		this.Button5.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this.Button5;
		location = new System.Drawing.Point(105, 72);
		button15.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button16 = this.Button5;
		size = new System.Drawing.Size(99, 59);
		button16.Size = size;
		this.Button5.TabIndex = 9;
		this.Button5.Text = "5";
		this.Button5.UseVisualStyleBackColor = false;
		this.Button6.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this.Button6;
		location = new System.Drawing.Point(207, 72);
		button17.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button18 = this.Button6;
		size = new System.Drawing.Size(99, 59);
		button18.Size = size;
		this.Button6.TabIndex = 10;
		this.Button6.Text = "6";
		this.Button6.UseVisualStyleBackColor = false;
		this.Button4.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this.Button4;
		location = new System.Drawing.Point(2, 72);
		button19.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button20 = this.Button4;
		size = new System.Drawing.Size(99, 59);
		button20.Size = size;
		this.Button4.TabIndex = 8;
		this.Button4.Text = "4";
		this.Button4.UseVisualStyleBackColor = false;
		this.Button2.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.Button2;
		location = new System.Drawing.Point(105, 7);
		button21.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button22 = this.Button2;
		size = new System.Drawing.Size(99, 59);
		button22.Size = size;
		this.Button2.TabIndex = 6;
		this.Button2.Text = "2";
		this.Button2.UseVisualStyleBackColor = false;
		this.Button3.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this.Button3;
		location = new System.Drawing.Point(207, 7);
		button23.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button24 = this.Button3;
		size = new System.Drawing.Size(99, 59);
		button24.Size = size;
		this.Button3.TabIndex = 7;
		this.Button3.Text = "3";
		this.Button3.UseVisualStyleBackColor = false;
		this.Button1.BackColor = System.Drawing.Color.WhiteSmoke;
		this.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this.Button1;
		location = new System.Drawing.Point(2, 7);
		button25.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button26 = this.Button1;
		size = new System.Drawing.Size(99, 59);
		button26.Size = size;
		this.Button1.TabIndex = 5;
		this.Button1.Text = "1";
		this.Button1.UseVisualStyleBackColor = false;
		this.FlowLayoutPanel1.BackColor = System.Drawing.SystemColors.Control;
		this.FlowLayoutPanel1.Controls.Add(this.grpQty);
		this.FlowLayoutPanel1.Controls.Add(this.TabControl1);
		this.FlowLayoutPanel1.Controls.Add(this.TextBoxValue);
		this.FlowLayoutPanel1.Controls.Add(this.PanelButtons);
		this.FlowLayoutPanel1.Controls.Add(this.Panel1);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(37, 12);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(325, 574);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 20;
		this.grpQty.Controls.Add(this.LabelQty);
		this.grpQty.Controls.Add(this.Label1);
		this.grpQty.Controls.Add(this.ButtonQtyAdd);
		this.grpQty.Controls.Add(this.ButtonQtyM);
		System.Windows.Forms.GroupBox groupBox = this.grpQty;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.grpQty.Name = "grpQty";
		System.Windows.Forms.GroupBox groupBox2 = this.grpQty;
		size = new System.Drawing.Size(306, 92);
		groupBox2.Size = size;
		this.grpQty.TabIndex = 0;
		this.grpQty.TabStop = false;
		this.LabelQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox labelQty = this.LabelQty;
		location = new System.Drawing.Point(122, 43);
		labelQty.Location = location;
		this.LabelQty.Multiline = true;
		this.LabelQty.Name = "LabelQty";
		System.Windows.Forms.TextBox labelQty2 = this.LabelQty;
		size = new System.Drawing.Size(81, 30);
		labelQty2.Size = size;
		this.LabelQty.TabIndex = 0;
		this.LabelQty.Tag = "IsRequired";
		this.LabelQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(390, 588);
		this.ClientSize = size;
		this.Controls.Add(this.FlowLayoutPanel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.KeyPreview = true;
		location = new System.Drawing.Point(406, 569);
		this.Location = location;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDiscPOSPopUp";
		this.ShowInTaskbar = false;
		this.Text = "Apply Discount";
		this.TabControl1.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.PanelButtons.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.FlowLayoutPanel1.PerformLayout();
		this.grpQty.ResumeLayout(false);
		this.grpQty.PerformLayout();
		this.ResumeLayout(false);
	}

	private void frmDiscPOSPopUp_KeyDown(object sender, KeyEventArgs e)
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

	private void frmDiscPOSPopUp_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			btnClearDisc.BackColor = Color.FromArgb(231, 76, 60);
			btnOK.BackColor = Color.FromArgb(26, 188, 156);
			LabelQty.Text = Conversions.ToString(Qty);
			btnPlusMinus.Enabled = false;
			if (DiscAmt != 0.0)
			{
				TabControl1.SelectedTab = TabAmount;
				TextBoxValue.Text = Strings.Format(DiscAmt, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				if (IsAdjustmentDiscount)
				{
					btnPlusMinus.Enabled = true;
				}
			}
			else
			{
				TabControl1.SelectedTab = TabPercentage;
				TextBoxValue.Text = Strings.Format(DiscP, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			if (!IsProductDiscount)
			{
				grpQty.Visible = false;
				Height = 530;
				Label1.Visible = false;
				ButtonQtyAdd.Visible = false;
				ButtonQtyM.Visible = false;
				LabelQty.Visible = false;
				if (!IsAdjustmentDiscount)
				{
					if (SrviceCharges)
					{
						Text = "Service Charges";
						SrviceCharges = false;
						TabAmount.Text = "Serv. Amount";
						TabPercentage.Text = "        Serv. %   ";
					}
					else
					{
						Text = "Receipt Discount";
						TabAmount.Text = "Disc. Amount";
						TabPercentage.Text = "        Disc. %   ";
					}
				}
				else
				{
					Text = "Adjustment Discount";
					SrviceCharges = false;
					TabAmount.Text = "Disc. Amount";
					TabPercentage.Text = "        Disc. %   ";
				}
				if (TabControl1.TabPages.Count > 2)
				{
					TabControl1.TabPages.RemoveAt(2);
					TabControl1.Refresh();
				}
			}
			else
			{
				if (TabControl1.TabPages.Count < 3)
				{
					TabPage tabPage = new TabPage();
					tabPage.Name = "TabSetPrice";
					tabPage.Text = "Set Price";
					TabControl1.TabPages.Add(tabPage);
				}
				Text = "Price & Discount Information";
				Label1.Visible = true;
				ButtonQtyAdd.Visible = true;
				ButtonQtyM.Visible = true;
				LabelQty.Visible = true;
				grpQty.Visible = true;
				Height = 630;
			}
			CurrentTab = 0;
			if (ModUtlVariables.gObjUserInfo.AllowPOSDiscountEditing | (Operators.CompareString(Text, "Service Charges", TextCompare: false) == 0))
			{
				PanelButtons.Enabled = true;
				TextBoxValue.Enabled = true;
			}
			else
			{
				PanelButtons.Enabled = false;
				TextBoxValue.Enabled = false;
			}
			ButtonBackSpace.Image = Image.FromFile(Application.StartupPath + "\\Images\\backspace.png");
			BackColor = Color.FromArgb(73, 139, 221);
			FlowLayoutPanel1.BackColor = Color.FromArgb(73, 139, 221);
			Label1.BackColor = Color.FromArgb(47, 51, 57);
			btnClearDisc.Image = Image.FromFile(Application.StartupPath + "\\Images\\clear.jpg");
			btnOK.Image = Image.FromFile(Application.StartupPath + "\\Images\\apply.png");
			ApplyDiscChange = false;
			ApplyQtyChange = false;
			ButtonQtyAdd.Focus();
			LabelQty.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
			IsQtyLabelFocused = 1;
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
			if ((sender == Button0) & (Operators.CompareString(vData, "0", TextCompare: false) == 0))
			{
				return;
			}
			if (IsQtyLabelFocused == 1)
			{
				if (Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), ".", TextCompare: false))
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
			else
			{
				if (((((Operators.CompareString(TextBoxValue.Text, Strings.Format(0, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))), TextCompare: false) == 0) | (Operators.CompareString(TextBoxValue.Text, "0", TextCompare: false) == 0)) ? 1u : 0u) | (uint)((Operators.CompareString(Strings.Format(Price, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))), TextBoxValue.Text, TextCompare: false) == 0 && TabControl1.SelectedIndex == 2) ? 1 : 0)) != 0 && Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(sender, null, "text", new object[0], null, null, null), ".", TextCompare: false))
				{
					TextBoxValue.Text = "";
				}
				TextBox labelQty = TextBoxValue;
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
			if (IsProductDiscount)
			{
				TextBoxValue.Text = Conversions.ToString(0);
				DiscType = "ClearDisc";
			}
			else
			{
				DiscType = "ClearDisc";
			}
			ApplyDiscChange = true;
			ApplyQtyChange = false;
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
		checked
		{
			try
			{
				if (IsQtyLabelFocused == 1)
				{
					if (LabelQty.Text.Length == 0)
					{
						LabelQty.Text = "";
					}
					else
					{
						LabelQty.Text = LabelQty.Text.Substring(0, LabelQty.Text.Length - 1);
					}
					if (Operators.CompareString(LabelQty.Text, "", TextCompare: false) == 0)
					{
						LabelQty.Text = Conversions.ToString(0);
					}
				}
				else
				{
					if (TextBoxValue.Text.Length == 0)
					{
						TextBoxValue.Text = "";
					}
					else
					{
						TextBoxValue.Text = TextBoxValue.Text.Substring(0, TextBoxValue.Text.Length - 1);
					}
					if (Operators.CompareString(TextBoxValue.Text, "", TextCompare: false) == 0)
					{
						TextBoxValue.Text = Conversions.ToString(0);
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
	}

	public void btnOK_MouseUp(object sender, MouseEventArgs e)
	{
		try
		{
			if ((Operators.CompareString(TextBoxValue.Text, "-", TextCompare: false) == 0) | (Operators.CompareString(TextBoxValue.Text, string.Empty, TextCompare: false) == 0))
			{
				return;
			}
			if (!ModUtlVariables.gObjUserInfo.ApplyOpenAdjustment && ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UnitDiscountLimit").ToString(), "", TextCompare: false) != 0 && Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("UnitDiscountLimit").ToString(), "0", TextCompare: false) != 0 && !IsAdjustmentDiscount) ? true : false))
			{
				if (Operators.CompareString(TabControl1.SelectedTab.Name, "TabAmount", TextCompare: false) == 0)
				{
					double num = Price * Convert.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("UnitDiscountLimit")) / 100.0;
					if (Conversion.Val(TextBoxValue.Text) > Conversion.Val(num))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("You're not allowed to enter the product discount more than the limit.");
						TextBoxValue.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
						return;
					}
				}
				else if (Operators.CompareString(TabControl1.SelectedTab.Name, "TabPercentage", TextCompare: false) == 0 && Conversion.Val(TextBoxValue.Text) > Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("UnitDiscountLimit")))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("You're not allowed to enter the product discount more than the limit.");
					TextBoxValue.Text = Strings.Format(Math.Round(0m, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					return;
				}
			}
			if (Operators.CompareString(TabControl1.SelectedTab.Name, TabAmount.Name, TextCompare: false) == 0)
			{
				DiscType = "AmountDisc";
			}
			else if (Operators.CompareString(TabControl1.SelectedTab.Name, TabPercentage.Name, TextCompare: false) == 0)
			{
				DiscType = "PercentDisc";
			}
			else
			{
				DiscType = "SetPrice";
			}
			ApplyDiscChange = true;
			ApplyQtyChange = true;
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

	private void ButtonPoint_Click(object sender, EventArgs e)
	{
		try
		{
			if (TextBoxValue.Text.Length == 0)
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
			if (Operators.CompareString(CalledFrom, string.Empty, TextCompare: false) == 0)
			{
				if (Math.Abs(Convert.ToDouble(LabelQty.Text)) != 1.0)
				{
					if (Convert.ToDouble(LabelQty.Text) < 0.0)
					{
						LabelQty.Text = Conversions.ToString(Convert.ToDouble(LabelQty.Text) + 1.0);
					}
					else
					{
						LabelQty.Text = Conversions.ToString(Convert.ToDouble(LabelQty.Text) - 1.0);
					}
				}
			}
			else
			{
				if (Operators.CompareString(LabelQty.Text, "", TextCompare: false) == 0)
				{
					LabelQty.Text = Conversions.ToString(0);
				}
				LabelQty.Text = Conversions.ToString(Convert.ToDouble(LabelQty.Text) - 1.0);
				LabelQty.Text = Conversions.ToString(Interaction.IIf(Convert.ToDouble(LabelQty.Text) == 0.0, Convert.ToDouble(LabelQty.Text) - 1.0, LabelQty.Text));
			}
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
			if (Operators.CompareString(CalledFrom, string.Empty, TextCompare: false) == 0)
			{
				if (Convert.ToDouble(LabelQty.Text) < 0.0)
				{
					LabelQty.Text = Conversions.ToString((Math.Abs(Convert.ToDouble(LabelQty.Text)) + 1.0) * -1.0);
				}
				else
				{
					LabelQty.Text = Conversions.ToString(Convert.ToDouble(LabelQty.Text) + 1.0);
				}
			}
			else
			{
				if (Operators.CompareString(LabelQty.Text, "", TextCompare: false) == 0)
				{
					LabelQty.Text = Conversions.ToString(0);
				}
				LabelQty.Text = Conversions.ToString(Convert.ToDouble(LabelQty.Text) + 1.0);
				LabelQty.Text = Conversions.ToString(Interaction.IIf(Convert.ToDouble(LabelQty.Text) == 0.0, Convert.ToDouble(LabelQty.Text) + 1.0, LabelQty.Text));
			}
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

	private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			btnPlusMinus.Enabled = false;
			if (TabControl1.SelectedIndex == 0)
			{
				CurrentTab = 0;
				TextBoxValue.Text = Strings.Format(DiscAmt, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				if (ModUtlVariables.gObjUserInfo.AllowPOSDiscountEditing | (Operators.CompareString(Text, "Service Charges", TextCompare: false) == 0))
				{
					PanelButtons.Enabled = true;
					TextBoxValue.Enabled = true;
				}
				else
				{
					PanelButtons.Enabled = false;
					TextBoxValue.Enabled = false;
				}
				if (IsAdjustmentDiscount)
				{
					btnPlusMinus.Enabled = true;
				}
			}
			else if (TabControl1.SelectedIndex == 1)
			{
				CurrentTab = 1;
				TextBoxValue.Text = Strings.Format(DiscP, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				if (ModUtlVariables.gObjUserInfo.AllowPOSDiscountEditing | (Operators.CompareString(Text, "Service Charges", TextCompare: false) == 0))
				{
					PanelButtons.Enabled = true;
					TextBoxValue.Enabled = true;
				}
				else
				{
					PanelButtons.Enabled = false;
					TextBoxValue.Enabled = false;
				}
			}
			else
			{
				if (TabControl1.SelectedIndex != 2)
				{
					return;
				}
				if (Operators.CompareString(Text, "Receipt Discount", TextCompare: false) == 0)
				{
					TabControl1.SelectedIndex = CurrentTab;
					return;
				}
				TextBoxValue.Text = Strings.Format(Price, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				if (ModUtlVariables.gObjUserInfo.AllowPOSPriceEditing & IsProductDiscount)
				{
					PanelButtons.Enabled = true;
					TextBoxValue.Enabled = true;
				}
				else
				{
					PanelButtons.Enabled = false;
					TextBoxValue.Enabled = false;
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

	private void NumericMouseUp(object sender, MouseEventArgs e)
	{
	}

	private void ButtonPoint_Click_1(object sender, EventArgs e)
	{
		try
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
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnPlusMinus_Click(object sender, EventArgs e)
	{
		try
		{
			if ((Operators.CompareString(TextBoxValue.Text, Strings.Format(0, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)))), TextCompare: false) == 0) | (Operators.CompareString(TextBoxValue.Text, "0", TextCompare: false) == 0) | (Operators.CompareString(TextBoxValue.Text, string.Empty, TextCompare: false) == 0))
			{
				TextBoxValue.Text = "-";
			}
			else if ((TextBoxValue.Text.Length > 0 && TextBoxValue.Text.Contains("-")) ? true : false)
			{
				TextBoxValue.Text = TextBoxValue.Text.Replace("-", "");
			}
			else if ((!TextBoxValue.Text.Contains("-") && TextBoxValue.Text.Length > 0) ? true : false)
			{
				TextBoxValue.Text = "-" + TextBoxValue.Text;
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

	private void LabelQty_Enter(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			if (Operators.CompareString(LabelQty.Text, string.Empty, TextCompare: false) == 0)
			{
				Qty = 1.0;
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

	private void frmDiscPOSPopUp_Shown(object sender, EventArgs e)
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

	private void TextBoxValue_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) != 0 && Operators.CompareString(Conversions.ToString(e.KeyChar), "\\b", TextCompare: false) != 0) ? true : false)
			{
				e.Handled = true;
			}
			if ((Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0 && Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(sender, null, "Text", new object[0], null, null, null), null, "IndexOf", new object[1] { "." }, null, null, null), -1, TextCompare: false)) ? true : false)
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\r')
			{
				btnOK.PerformClick();
				Versioned.CallByName(this, btnOK.Name + "_MouseUp", CallType.Method, null, null);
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

	private void LabelQty_Leave(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(LabelQty.Text.Trim()))
		{
			LabelQty.Text = "";
		}
	}

	private void LabelQty_GotFocus(object sender, EventArgs e)
	{
		IsQtyLabelFocused = 1;
	}

	private void LabelQty_LostFocus(object sender, EventArgs e)
	{
		IsQtyLabelFocused = 0;
	}
}
