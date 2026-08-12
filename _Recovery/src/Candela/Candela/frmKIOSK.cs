using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmKIOSK : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblNetPrice")]
	private Label _lblNetPrice;

	[AccessedThroughProperty("lblDiscount")]
	private Label _lblDiscount;

	[AccessedThroughProperty("lblPrice")]
	private Label _lblPrice;

	[AccessedThroughProperty("lblCombination")]
	private Label _lblCombination;

	[AccessedThroughProperty("lblSize")]
	private Label _lblSize;

	[AccessedThroughProperty("lblProductName")]
	private Label _lblProductName;

	[AccessedThroughProperty("lblProductCode")]
	private Label _lblProductCode;

	[AccessedThroughProperty("txtSize")]
	private TextBox _txtSize;

	[AccessedThroughProperty("txtNetPrice")]
	private TextBox _txtNetPrice;

	[AccessedThroughProperty("txtDiscount")]
	private TextBox _txtDiscount;

	[AccessedThroughProperty("txtPrice")]
	private TextBox _txtPrice;

	[AccessedThroughProperty("txtCombination")]
	private TextBox _txtCombination;

	[AccessedThroughProperty("tmrClear")]
	private Timer _tmrClear;

	[AccessedThroughProperty("txtProductName")]
	private TextBox _txtProductName;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnExitTouch")]
	private Button _btnExitTouch;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtStock")]
	private TextBox _txtStock;

	private NameValueCollection mobjControlList;

	public string FormMode;

	private Process OSK;

	private int RetailPriceMethodology;

	public const int WM_NCLBUTTONDBLCLK = 163;

	internal virtual Label lblNetPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNetPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNetPrice = value;
		}
	}

	internal virtual Label lblDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDiscount = value;
		}
	}

	internal virtual Label lblPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPrice = value;
		}
	}

	internal virtual Label lblCombination
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCombination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCombination = value;
		}
	}

	internal virtual Label lblSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSize = value;
		}
	}

	internal virtual Label lblProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductName = value;
		}
	}

	internal virtual Label lblProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductCode = value;
		}
	}

	internal virtual TextBox txtSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSize = value;
		}
	}

	internal virtual TextBox txtNetPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetPrice = value;
		}
	}

	internal virtual TextBox txtDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDiscount = value;
		}
	}

	internal virtual TextBox txtPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrice = value;
		}
	}

	internal virtual TextBox txtCombination
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCombination;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCombination = value;
		}
	}

	internal virtual Timer tmrClear
	{
		[DebuggerNonUserCode]
		get
		{
			return _tmrClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = tmrClear_Tick;
			if (_tmrClear != null)
			{
				_tmrClear.Tick -= value2;
			}
			_tmrClear = value;
			if (_tmrClear != null)
			{
				_tmrClear.Tick += value2;
			}
		}
	}

	internal virtual TextBox txtProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductName = value;
		}
	}

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExit_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnExitTouch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitTouch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitTouch != null)
			{
				_btnExitTouch.Click -= value2;
			}
			_btnExitTouch = value;
			if (_btnExitTouch != null)
			{
				_btnExitTouch.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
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

	internal virtual TextBox txtStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtStock = value;
		}
	}

	public frmKIOSK()
	{
		base.FormClosing += frmKIOSK_FormClosing;
		base.KeyDown += frmKIOSK_KeyDown;
		base.Load += frmKIOSK_Load;
		__ENCAddToList(this);
		FormMode = string.Empty;
		RetailPriceMethodology = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmKIOSK));
		this.lblNetPrice = new System.Windows.Forms.Label();
		this.lblDiscount = new System.Windows.Forms.Label();
		this.lblPrice = new System.Windows.Forms.Label();
		this.lblCombination = new System.Windows.Forms.Label();
		this.lblSize = new System.Windows.Forms.Label();
		this.lblProductName = new System.Windows.Forms.Label();
		this.lblProductCode = new System.Windows.Forms.Label();
		this.txtSize = new System.Windows.Forms.TextBox();
		this.txtNetPrice = new System.Windows.Forms.TextBox();
		this.txtDiscount = new System.Windows.Forms.TextBox();
		this.txtPrice = new System.Windows.Forms.TextBox();
		this.txtCombination = new System.Windows.Forms.TextBox();
		this.tmrClear = new System.Windows.Forms.Timer(this.components);
		this.txtProductName = new System.Windows.Forms.TextBox();
		this.lblTitle = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnExitTouch = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtStock = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		this.lblNetPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblNetPrice.AutoSize = true;
		this.lblNetPrice.BackColor = System.Drawing.SystemColors.ControlLight;
		this.lblNetPrice.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNetPrice.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label = this.lblNetPrice;
		System.Drawing.Point location = new System.Drawing.Point(291, 527);
		label.Location = location;
		this.lblNetPrice.Name = "lblNetPrice";
		System.Windows.Forms.Label label2 = this.lblNetPrice;
		System.Drawing.Size size = new System.Drawing.Size(102, 28);
		label2.Size = size;
		this.lblNetPrice.TabIndex = 53;
		this.lblNetPrice.Text = "Net Price";
		this.lblDiscount.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblDiscount.AutoSize = true;
		this.lblDiscount.BackColor = System.Drawing.SystemColors.ControlLight;
		this.lblDiscount.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDiscount.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label3 = this.lblDiscount;
		location = new System.Drawing.Point(291, 483);
		label3.Location = location;
		this.lblDiscount.Name = "lblDiscount";
		System.Windows.Forms.Label label4 = this.lblDiscount;
		size = new System.Drawing.Size(102, 28);
		label4.Size = size;
		this.lblDiscount.TabIndex = 54;
		this.lblDiscount.Text = "Discount";
		this.lblPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblPrice.AutoSize = true;
		this.lblPrice.BackColor = System.Drawing.SystemColors.ControlLight;
		this.lblPrice.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPrice.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label5 = this.lblPrice;
		location = new System.Drawing.Point(291, 439);
		label5.Location = location;
		this.lblPrice.Name = "lblPrice";
		System.Windows.Forms.Label label6 = this.lblPrice;
		size = new System.Drawing.Size(61, 28);
		label6.Size = size;
		this.lblPrice.TabIndex = 55;
		this.lblPrice.Text = "Price";
		this.lblCombination.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblCombination.AutoSize = true;
		this.lblCombination.BackColor = System.Drawing.SystemColors.ControlLight;
		this.lblCombination.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblCombination.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label7 = this.lblCombination;
		location = new System.Drawing.Point(291, 395);
		label7.Location = location;
		this.lblCombination.Name = "lblCombination";
		System.Windows.Forms.Label label8 = this.lblCombination;
		size = new System.Drawing.Size(143, 28);
		label8.Size = size;
		this.lblCombination.TabIndex = 52;
		this.lblCombination.Text = "Combination";
		this.lblSize.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblSize.AutoSize = true;
		this.lblSize.BackColor = System.Drawing.SystemColors.ControlLight;
		this.lblSize.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSize.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label9 = this.lblSize;
		location = new System.Drawing.Point(291, 350);
		label9.Location = location;
		this.lblSize.Name = "lblSize";
		System.Windows.Forms.Label label10 = this.lblSize;
		size = new System.Drawing.Size(54, 28);
		label10.Size = size;
		this.lblSize.TabIndex = 51;
		this.lblSize.Text = "Size";
		this.lblProductName.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblProductName.AutoSize = true;
		this.lblProductName.BackColor = System.Drawing.SystemColors.ControlLight;
		this.lblProductName.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblProductName.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label11 = this.lblProductName;
		location = new System.Drawing.Point(291, 307);
		label11.Location = location;
		this.lblProductName.Name = "lblProductName";
		System.Windows.Forms.Label label12 = this.lblProductName;
		size = new System.Drawing.Size(153, 28);
		label12.Size = size;
		this.lblProductName.TabIndex = 50;
		this.lblProductName.Text = "Product Name";
		this.lblProductCode.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblProductCode.AutoSize = true;
		this.lblProductCode.BackColor = System.Drawing.SystemColors.ControlLight;
		this.lblProductCode.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblProductCode.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label13 = this.lblProductCode;
		location = new System.Drawing.Point(291, 263);
		label13.Location = location;
		this.lblProductCode.Name = "lblProductCode";
		System.Windows.Forms.Label label14 = this.lblProductCode;
		size = new System.Drawing.Size(145, 28);
		label14.Size = size;
		this.lblProductCode.TabIndex = 49;
		this.lblProductCode.Text = "Product Code";
		this.txtSize.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSize;
		location = new System.Drawing.Point(455, 351);
		textBox.Location = location;
		this.txtSize.Name = "txtSize";
		System.Windows.Forms.TextBox textBox2 = this.txtSize;
		size = new System.Drawing.Size(404, 29);
		textBox2.Size = size;
		this.txtSize.TabIndex = 43;
		this.txtSize.Tag = "ReadOnly";
		this.txtNetPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtNetPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtNetPrice;
		location = new System.Drawing.Point(455, 527);
		textBox3.Location = location;
		this.txtNetPrice.Name = "txtNetPrice";
		System.Windows.Forms.TextBox textBox4 = this.txtNetPrice;
		size = new System.Drawing.Size(404, 29);
		textBox4.Size = size;
		this.txtNetPrice.TabIndex = 47;
		this.txtNetPrice.Tag = "ReadOnly";
		this.txtDiscount.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtDiscount;
		location = new System.Drawing.Point(455, 483);
		textBox5.Location = location;
		this.txtDiscount.Name = "txtDiscount";
		System.Windows.Forms.TextBox textBox6 = this.txtDiscount;
		size = new System.Drawing.Size(404, 29);
		textBox6.Size = size;
		this.txtDiscount.TabIndex = 45;
		this.txtDiscount.Tag = "ReadOnly";
		this.txtPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtPrice;
		location = new System.Drawing.Point(455, 439);
		textBox7.Location = location;
		this.txtPrice.Name = "txtPrice";
		System.Windows.Forms.TextBox textBox8 = this.txtPrice;
		size = new System.Drawing.Size(404, 29);
		textBox8.Size = size;
		this.txtPrice.TabIndex = 46;
		this.txtPrice.Tag = "ReadOnly";
		this.txtCombination.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtCombination.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtCombination;
		location = new System.Drawing.Point(455, 395);
		textBox9.Location = location;
		this.txtCombination.Name = "txtCombination";
		System.Windows.Forms.TextBox textBox10 = this.txtCombination;
		size = new System.Drawing.Size(404, 29);
		textBox10.Size = size;
		this.txtCombination.TabIndex = 44;
		this.txtCombination.Tag = "ReadOnly";
		this.tmrClear.Enabled = true;
		this.tmrClear.Interval = 10000;
		this.txtProductName.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
		this.txtProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtProductName;
		location = new System.Drawing.Point(455, 307);
		textBox11.Location = location;
		this.txtProductName.Name = "txtProductName";
		System.Windows.Forms.TextBox textBox12 = this.txtProductName;
		size = new System.Drawing.Size(404, 29);
		textBox12.Size = size;
		this.txtProductName.TabIndex = 42;
		this.txtProductName.Tag = "ReadOnly";
		this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label15 = this.lblTitle;
		location = new System.Drawing.Point(118, 75);
		label15.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label16 = this.lblTitle;
		size = new System.Drawing.Size(78, 28);
		label16.Size = size;
		this.lblTitle.TabIndex = 41;
		this.lblTitle.Text = "Label1";
		this.PictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(86, 53);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(855, 637);
		pictureBox2.Size = size;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 56;
		this.PictureBox1.TabStop = false;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(968, 684);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 57;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnExitTouch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnExitTouch.BackColor = System.Drawing.SystemColors.Highlight;
		this.btnExitTouch.FlatAppearance.BorderSize = 0;
		this.btnExitTouch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button3 = this.btnExitTouch;
		location = new System.Drawing.Point(885, 70);
		button3.Location = location;
		this.btnExitTouch.Name = "btnExitTouch";
		System.Windows.Forms.Button button4 = this.btnExitTouch;
		size = new System.Drawing.Size(46, 45);
		button4.Size = size;
		this.btnExitTouch.TabIndex = 62;
		this.btnExitTouch.UseVisualStyleBackColor = false;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOSK.FlatAppearance.BorderSize = 0;
		this.btnOSK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button5 = this.btnOSK;
		location = new System.Drawing.Point(743, 189);
		button5.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button6 = this.btnOSK;
		size = new System.Drawing.Size(116, 44);
		button6.Size = size;
		this.btnOSK.TabIndex = 63;
		this.btnOSK.UseVisualStyleBackColor = true;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.UiCtrlProductCode1.HSCode = "";
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(455, 261);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.RFIDProduct = false;
		this.UiCtrlProductCode1.RFIDScanned = true;
		this.UiCtrlProductCode1.RFIDWhere = false;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(404, 33);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 48;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.Label1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.SystemColors.ControlLight;
		this.Label1.Font = new System.Drawing.Font("Palatino Linotype", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.Color.DarkSlateBlue;
		System.Windows.Forms.Label label17 = this.Label1;
		location = new System.Drawing.Point(291, 575);
		label17.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label18 = this.Label1;
		size = new System.Drawing.Size(67, 28);
		label18.Size = size;
		this.Label1.TabIndex = 64;
		this.Label1.Text = "Stock";
		this.txtStock.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.txtStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtStock;
		location = new System.Drawing.Point(455, 575);
		textBox13.Location = location;
		this.txtStock.Name = "txtStock";
		System.Windows.Forms.TextBox textBox14 = this.txtStock;
		size = new System.Drawing.Size(404, 29);
		textBox14.Size = size;
		this.txtStock.TabIndex = 65;
		this.txtStock.Tag = "ReadOnly";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.txtStock);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.btnOSK);
		this.Controls.Add(this.btnExitTouch);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.lblNetPrice);
		this.Controls.Add(this.lblDiscount);
		this.Controls.Add(this.lblPrice);
		this.Controls.Add(this.lblCombination);
		this.Controls.Add(this.lblSize);
		this.Controls.Add(this.lblProductName);
		this.Controls.Add(this.lblProductCode);
		this.Controls.Add(this.txtSize);
		this.Controls.Add(this.UiCtrlProductCode1);
		this.Controls.Add(this.txtNetPrice);
		this.Controls.Add(this.txtDiscount);
		this.Controls.Add(this.txtPrice);
		this.Controls.Add(this.txtCombination);
		this.Controls.Add(this.txtProductName);
		this.Controls.Add(this.PictureBox1);
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmKIOSK";
		this.ShowInTaskbar = false;
		this.Text = "Price Checker";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
		checked
		{
			try
			{
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
				{
					lblSize.Visible = false;
					txtSize.Visible = false;
					lblCombination.Visible = false;
					txtCombination.Visible = false;
					lblPrice.Top = lblSize.Top;
					txtPrice.Top = txtSize.Top;
					lblDiscount.Top = lblCombination.Top;
					txtDiscount.Top = txtCombination.Top;
					lblNetPrice.Left = lblDiscount.Left;
					txtNetPrice.Left = txtDiscount.Left;
					lblNetPrice.Top = lblDiscount.Top + 44;
					txtNetPrice.Top = txtDiscount.Top + 44;
				}
				else
				{
					lblSize.Visible = true;
					txtSize.Visible = true;
					lblCombination.Visible = true;
					txtCombination.Visible = true;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableNestedAlternateBarcode").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					UiCtrlProductCode1.SKUHelpKey = Keys.None;
					UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = Keys.F1;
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

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg != 163)
		{
			base.WndProc(ref m);
		}
	}

	private void frmKIOSK_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmKIOSK_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(FormMode, "SalesForm", TextCompare: false) != 0)
		{
			return;
		}
		if (OSK != null)
		{
			if ((!OSK.HasExited && e.KeyCode == Keys.Escape) ? true : false)
			{
				try
				{
					OSK.Kill();
					OSK.Close();
					OSK = null;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
					return;
				}
			}
			return;
		}
		if (e.KeyCode == Keys.Escape)
		{
			Close();
			return;
		}
		if ((e.KeyCode == Keys.H && e.Control) ? true : false)
		{
			try
			{
				ModUtlVariables.gblnShowHelp = false;
				if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
				{
					Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Price Checker");
					ModUtlVariables.gblnShowHelp = true;
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
				}
				return;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
				return;
			}
		}
		if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
		{
			Close();
		}
	}

	private void frmKIOSK_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				try
				{
					Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
					ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
					lblTitle.Parent = PictureBox1;
					lblTitle.Left = 100;
					lblTitle.Top = 20;
					btnExitTouch.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit.jpg");
					btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard.jpg");
					UiCtrlProductCode1.btnHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\POSdesktop\\helpSmall.png");
					UiCtrlProductCode1.txtProductCode.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
					Button btnHelp = UiCtrlProductCode1.btnHelp;
					Size size = new Size(50, 35);
					btnHelp.Size = size;
					MaskedTextBox txtProductCode = UiCtrlProductCode1.txtProductCode;
					size = new Size(350, 35);
					txtProductCode.Size = size;
					Button btnHelp2 = UiCtrlProductCode1.btnHelp;
					Point location = new Point(UiCtrlProductCode1.txtProductCode.Location.X + UiCtrlProductCode1.txtProductCode.Size.Width + 2, UiCtrlProductCode1.txtProductCode.Location.Y);
					btnHelp2.Location = location;
					UiCtrlProductCode1.btnHelp.Text = string.Empty;
					if (ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn")["ShowStock"] == null)
					{
						Label1.Visible = false;
						txtStock.Visible = false;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
				}
				KeyPreview = true;
				mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
				BackColor = Color.Gainsboro;
				foreach (Control control3 in Controls)
				{
					if (control3 is GroupBox)
					{
						control3.Font = new Font(FontFamily.GenericSansSerif, 12f, FontStyle.Bold);
						control3.BackColor = Color.Gainsboro;
						foreach (Control control4 in control3.Controls)
						{
							if (control4 is TextBox)
							{
								TextBox textBox = (TextBox)control4;
								textBox.BorderStyle = BorderStyle.FixedSingle;
								textBox.Font = new Font(FontFamily.GenericSansSerif, 16f, FontStyle.Bold);
								textBox.ForeColor = Color.Blue;
								textBox.BackColor = Color.Gainsboro;
							}
							else if (control4 is Label)
							{
								control4.Font = new Font(FontFamily.GenericSansSerif, 16f, FontStyle.Bold);
							}
						}
					}
					else if (control3 is Label)
					{
						control3.Font = new Font(FontFamily.GenericSansSerif, 16f, FontStyle.Bold);
					}
					else if (control3 is TextBox)
					{
						TextBox textBox2 = (TextBox)control3;
						textBox2.BorderStyle = BorderStyle.FixedSingle;
						if ((Operators.CompareString(textBox2.Name, "txtPrice", TextCompare: false) == 0) | (Operators.CompareString(textBox2.Name, "txtNetPrice", TextCompare: false) == 0))
						{
							textBox2.Font = new Font(FontFamily.GenericSansSerif, 16f, FontStyle.Bold);
							textBox2.ForeColor = Color.Green;
						}
						else
						{
							textBox2.Font = new Font(FontFamily.GenericSansSerif, 16f, FontStyle.Bold);
							textBox2.ForeColor = Color.FromArgb(80, 80, 80);
						}
						textBox2.BackColor = Color.Gainsboro;
					}
				}
				SetConfigurationBaseSetting();
				UiCtrlProductCode1.txtProductCode.Focus();
				ToolTip toolTip = new ToolTip();
				toolTip.SetToolTip(btnExit, "Exit");
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				lblTitle.Text = global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name") + " - Price Checker";
				lblTitle.Font = new Font(FontFamily.GenericSansSerif, 18f, FontStyle.Regular);
				RetailPriceMethodology = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology").ToString()));
			}
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (RetailPriceMethodology == 2)
			{
				double num = Math.Round(SaleAndReturnDAL.GetSKURate(UiCtrlProductCode1.ProductItemID, DateTime.Now, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), global::Utility.Utility.gintAmountRound);
				if (num == 0.0)
				{
					txtPrice.Text = Conversions.ToString(UiCtrlProductCode1.Price);
				}
				else
				{
					txtPrice.Text = Conversions.ToString(num);
				}
			}
			else
			{
				txtPrice.Text = Conversions.ToString(UiCtrlProductCode1.Price);
			}
			if ((UiCtrlProductCode1.IsNestedBarcode && UiCtrlProductCode1.Unit.Trim().Length > 0) ? true : false)
			{
				txtProductName.Text = UiCtrlProductCode1.Unit;
			}
			else
			{
				txtProductName.Text = UiCtrlProductCode1.ProductName;
			}
			txtSize.Text = UiCtrlProductCode1.SizeName;
			txtCombination.Text = UiCtrlProductCode1.CombinitionName;
			TextBox textBox = txtDiscount;
			int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			int productItemID = UiCtrlProductCode1.ProductItemID;
			DateTime now = DateTime.Now;
			double dblItemPrice = Conversions.ToDouble(txtPrice.Text);
			int _DiscountID = 0;
			int QtyofX = 0;
			bool IsBuyXGetYFreeDisc = false;
			int DiscountType = 0;
			textBox.Text = Conversions.ToString(Math.Round(SaleAndReturnDAL.GetSKUDiscountValue(shopID, productItemID, now, dblItemPrice, 1.0, ref _DiscountID, _ApplyCutPieceDiscount: false, IsLoyalityClub: false, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, 0.0, ref DiscountType), global::Utility.Utility.gintAmountRound));
			txtNetPrice.Text = Conversions.ToString(Convert.ToDouble(txtPrice.Text) - Convert.ToDouble(txtDiscount.Text));
			try
			{
				txtDiscount.Text = Strings.Format(Math.Round(Conversion.Val(txtDiscount.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtNetPrice.Text = Strings.Format(Math.Round(Conversion.Val(txtNetPrice.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtPrice.Text = Strings.Format(Math.Round(Conversion.Val(txtPrice.Text.ToString().Replace(",", "")), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				GetStock(UiCtrlProductCode1.ProductItemID);
				txtStock.Text = Strings.Format(Math.Round(Conversion.Val(txtStock.Text.ToString().Replace(",", "")), global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void tmrClear_Tick(object sender, EventArgs e)
	{
		try
		{
			UiCtrlProductCode1.Text = "";
			txtProductName.Text = "";
			txtSize.Text = "";
			txtCombination.Text = "";
			txtPrice.Text = "";
			txtDiscount.Text = "";
			txtNetPrice.Text = "";
			txtStock.Text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnExitHelp_Click(object sender, EventArgs e)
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

	private void btnOSK_Click(object sender, EventArgs e)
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
			UiCtrlProductCode1.txtProductCode.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetStock(int ItemID)
	{
		try
		{
			string strSql = "Select sum(quantity) from tblshopproductinventory where product_item_id = " + Conversions.ToString(ItemID) + " and shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				txtStock.Text = Conversions.ToString(dataRow[0]);
			}
			else
			{
				txtStock.Text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			txtStock.Text = "";
			ProjectData.ClearProjectError();
		}
	}
}
