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
public class frmDesigner : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("PnlLabel")]
	private Panel _PnlLabel;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("nuWidth")]
	private NumericUpDown _nuWidth;

	[AccessedThroughProperty("nuHeight")]
	private NumericUpDown _nuHeight;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TrackBar")]
	private TrackBar _TrackBar;

	[AccessedThroughProperty("pnlDrawBox")]
	private Panel _pnlDrawBox;

	[AccessedThroughProperty("numPnlHeight")]
	private NumericUpDown _numPnlHeight;

	[AccessedThroughProperty("numpnlWidth")]
	private NumericUpDown _numpnlWidth;

	[AccessedThroughProperty("ContextMenuStrip1")]
	private ContextMenuStrip _ContextMenuStrip1;

	[AccessedThroughProperty("DeleteToolStripMenuItem")]
	private ToolStripMenuItem _DeleteToolStripMenuItem;

	[AccessedThroughProperty("numPnlLocX")]
	private NumericUpDown _numPnlLocX;

	[AccessedThroughProperty("numPnlLocY")]
	private NumericUpDown _numPnlLocY;

	[AccessedThroughProperty("BtnResetAll")]
	private Button _BtnResetAll;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("BtnSetValue")]
	private Button _BtnSetValue;

	[AccessedThroughProperty("pnl1")]
	private Panel _pnl1;

	[AccessedThroughProperty("pnl2")]
	private Panel _pnl2;

	[AccessedThroughProperty("gb1")]
	private GroupBox _gb1;

	private ResizeableControl rc;

	private int lblWidth;

	private int lblHieght;

	private double DefaultFactor;

	private double factor;

	private Panel SelectedPanel;

	private Panel NewPanel;

	private Point pnlStartPosition;

	private Point pnlEndPosition;

	private bool CallMove;

	internal virtual Panel PnlLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _PnlLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = PnlLabel_MouseClick;
			MouseEventHandler value3 = PnlLabel_MouseMove;
			MouseEventHandler value4 = PnlLabel_MouseDown;
			if (_PnlLabel != null)
			{
				_PnlLabel.MouseUp -= value2;
				_PnlLabel.MouseMove -= value3;
				_PnlLabel.MouseDown -= value4;
			}
			_PnlLabel = value;
			if (_PnlLabel != null)
			{
				_PnlLabel.MouseUp += value2;
				_PnlLabel.MouseMove += value3;
				_PnlLabel.MouseDown += value4;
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

	internal virtual NumericUpDown nuWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _nuWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = nuWidth_ValueChanged;
			if (_nuWidth != null)
			{
				_nuWidth.ValueChanged -= value2;
			}
			_nuWidth = value;
			if (_nuWidth != null)
			{
				_nuWidth.ValueChanged += value2;
			}
		}
	}

	internal virtual NumericUpDown nuHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _nuHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = nuWidth_ValueChanged;
			if (_nuHeight != null)
			{
				_nuHeight.ValueChanged -= value2;
			}
			_nuHeight = value;
			if (_nuHeight != null)
			{
				_nuHeight.ValueChanged += value2;
			}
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

	internal virtual TrackBar TrackBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _TrackBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TrackBar1_Scroll;
			if (_TrackBar != null)
			{
				_TrackBar.Scroll -= value2;
			}
			_TrackBar = value;
			if (_TrackBar != null)
			{
				_TrackBar.Scroll += value2;
			}
		}
	}

	internal virtual Panel pnlDrawBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlDrawBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = pnlDrawBox_MouseClick;
			if (_pnlDrawBox != null)
			{
				_pnlDrawBox.MouseClick -= value2;
			}
			_pnlDrawBox = value;
			if (_pnlDrawBox != null)
			{
				_pnlDrawBox.MouseClick += value2;
			}
		}
	}

	internal virtual NumericUpDown numPnlHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _numPnlHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = numpnlWidth_ValueChanged;
			if (_numPnlHeight != null)
			{
				_numPnlHeight.ValueChanged -= value2;
			}
			_numPnlHeight = value;
			if (_numPnlHeight != null)
			{
				_numPnlHeight.ValueChanged += value2;
			}
		}
	}

	internal virtual NumericUpDown numpnlWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _numpnlWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = numpnlWidth_ValueChanged;
			if (_numpnlWidth != null)
			{
				_numpnlWidth.ValueChanged -= value2;
			}
			_numpnlWidth = value;
			if (_numpnlWidth != null)
			{
				_numpnlWidth.ValueChanged += value2;
			}
		}
	}

	internal virtual ContextMenuStrip ContextMenuStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ContextMenuStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ContextMenuStrip1 = value;
		}
	}

	internal virtual ToolStripMenuItem DeleteToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _DeleteToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = DeleteToolStripMenuItem_Click;
			if (_DeleteToolStripMenuItem != null)
			{
				_DeleteToolStripMenuItem.Click -= value2;
			}
			_DeleteToolStripMenuItem = value;
			if (_DeleteToolStripMenuItem != null)
			{
				_DeleteToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual NumericUpDown numPnlLocX
	{
		[DebuggerNonUserCode]
		get
		{
			return _numPnlLocX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = numPnlLocY_ValueChanged;
			if (_numPnlLocX != null)
			{
				_numPnlLocX.ValueChanged -= value2;
			}
			_numPnlLocX = value;
			if (_numPnlLocX != null)
			{
				_numPnlLocX.ValueChanged += value2;
			}
		}
	}

	internal virtual NumericUpDown numPnlLocY
	{
		[DebuggerNonUserCode]
		get
		{
			return _numPnlLocY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = numPnlLocY_ValueChanged;
			if (_numPnlLocY != null)
			{
				_numPnlLocY.ValueChanged -= value2;
			}
			_numPnlLocY = value;
			if (_numPnlLocY != null)
			{
				_numPnlLocY.ValueChanged += value2;
			}
		}
	}

	internal virtual Button BtnResetAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnResetAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnResetAll_Click;
			if (_BtnResetAll != null)
			{
				_BtnResetAll.Click -= value2;
			}
			_BtnResetAll = value;
			if (_BtnResetAll != null)
			{
				_BtnResetAll.Click += value2;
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

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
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

	internal virtual Button BtnSetValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnSetValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnSetValue_Click;
			if (_BtnSetValue != null)
			{
				_BtnSetValue.Click -= value2;
			}
			_BtnSetValue = value;
			if (_BtnSetValue != null)
			{
				_BtnSetValue.Click += value2;
			}
		}
	}

	internal virtual Panel pnl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnl1 = value;
		}
	}

	internal virtual Panel pnl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnl2 = value;
		}
	}

	internal virtual GroupBox gb1
	{
		[DebuggerNonUserCode]
		get
		{
			return _gb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gb1 = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event EventHandler GetSettings;

	public frmDesigner()
	{
		base.KeyDown += frmDesigner_KeyDown;
		base.Load += frmDesigner_Load;
		__ENCAddToList(this);
		lblWidth = 0;
		lblHieght = 0;
		DefaultFactor = 3.194888;
		factor = 3.194888;
		SelectedPanel = null;
		NewPanel = null;
		CallMove = false;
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
		this.components = new System.ComponentModel.Container();
		this.PnlLabel = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.nuWidth = new System.Windows.Forms.NumericUpDown();
		this.nuHeight = new System.Windows.Forms.NumericUpDown();
		this.Label2 = new System.Windows.Forms.Label();
		this.TrackBar = new System.Windows.Forms.TrackBar();
		this.pnlDrawBox = new System.Windows.Forms.Panel();
		this.numPnlHeight = new System.Windows.Forms.NumericUpDown();
		this.numpnlWidth = new System.Windows.Forms.NumericUpDown();
		this.ContextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.DeleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.numPnlLocX = new System.Windows.Forms.NumericUpDown();
		this.numPnlLocY = new System.Windows.Forms.NumericUpDown();
		this.BtnResetAll = new System.Windows.Forms.Button();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.BtnSetValue = new System.Windows.Forms.Button();
		this.pnl1 = new System.Windows.Forms.Panel();
		this.pnl2 = new System.Windows.Forms.Panel();
		this.gb1 = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.nuWidth).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.nuHeight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.TrackBar).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numPnlHeight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numpnlWidth).BeginInit();
		this.ContextMenuStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numPnlLocX).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numPnlLocY).BeginInit();
		this.pnl1.SuspendLayout();
		this.pnl2.SuspendLayout();
		this.gb1.SuspendLayout();
		this.SuspendLayout();
		this.PnlLabel.AllowDrop = true;
		this.PnlLabel.BackColor = System.Drawing.SystemColors.Window;
		this.PnlLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PnlLabel.Cursor = System.Windows.Forms.Cursors.Default;
		System.Windows.Forms.Panel pnlLabel = this.PnlLabel;
		System.Drawing.Point location = new System.Drawing.Point(8, 106);
		pnlLabel.Location = location;
		this.PnlLabel.Name = "PnlLabel";
		System.Windows.Forms.Panel pnlLabel2 = this.PnlLabel;
		System.Drawing.Size size = new System.Drawing.Size(240, 134);
		pnlLabel2.Size = size;
		this.PnlLabel.TabIndex = 15;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(3, 4);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(83, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Label Width";
		System.Windows.Forms.NumericUpDown numericUpDown = this.nuWidth;
		location = new System.Drawing.Point(6, 20);
		numericUpDown.Location = location;
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.nuWidth;
		decimal maximum = new decimal(new int[4] { 200, 0, 0, 0 });
		numericUpDown2.Maximum = maximum;
		this.nuWidth.Name = "nuWidth";
		System.Windows.Forms.NumericUpDown numericUpDown3 = this.nuWidth;
		size = new System.Drawing.Size(61, 20);
		numericUpDown3.Size = size;
		this.nuWidth.TabIndex = 2;
		maximum = (this.nuWidth.Value = new decimal(new int[4] { 66, 0, 0, 0 }));
		System.Windows.Forms.NumericUpDown numericUpDown4 = this.nuHeight;
		location = new System.Drawing.Point(86, 20);
		numericUpDown4.Location = location;
		this.nuHeight.Name = "nuHeight";
		System.Windows.Forms.NumericUpDown numericUpDown5 = this.nuHeight;
		size = new System.Drawing.Size(64, 20);
		numericUpDown5.Size = size;
		this.nuHeight.TabIndex = 3;
		maximum = (this.nuHeight.Value = new decimal(new int[4] { 254, 0, 0, 65536 }));
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(85, 4);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(86, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Label Height";
		this.TrackBar.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.TrackBar trackBar = this.TrackBar;
		location = new System.Drawing.Point(0, 316);
		trackBar.Location = location;
		this.TrackBar.Maximum = 18;
		this.TrackBar.Minimum = 10;
		this.TrackBar.Name = "TrackBar";
		System.Windows.Forms.TrackBar trackBar2 = this.TrackBar;
		size = new System.Drawing.Size(377, 45);
		trackBar2.Size = size;
		this.TrackBar.TabIndex = 16;
		this.TrackBar.Value = 10;
		this.pnlDrawBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlDrawBox.Cursor = System.Windows.Forms.Cursors.Hand;
		System.Windows.Forms.Panel panel = this.pnlDrawBox;
		location = new System.Drawing.Point(6, 26);
		panel.Location = location;
		this.pnlDrawBox.Name = "pnlDrawBox";
		System.Windows.Forms.Panel panel2 = this.pnlDrawBox;
		size = new System.Drawing.Size(66, 20);
		panel2.Size = size;
		this.pnlDrawBox.TabIndex = 10;
		System.Windows.Forms.NumericUpDown numericUpDown6 = this.numPnlHeight;
		location = new System.Drawing.Point(202, 21);
		numericUpDown6.Location = location;
		maximum = (this.numPnlHeight.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 }));
		this.numPnlHeight.Name = "numPnlHeight";
		System.Windows.Forms.NumericUpDown numericUpDown7 = this.numPnlHeight;
		size = new System.Drawing.Size(53, 20);
		numericUpDown7.Size = size;
		this.numPnlHeight.TabIndex = 13;
		maximum = (this.numPnlHeight.Value = new decimal(new int[4] { 10, 0, 0, 0 }));
		System.Windows.Forms.NumericUpDown numericUpDown8 = this.numpnlWidth;
		location = new System.Drawing.Point(139, 21);
		numericUpDown8.Location = location;
		maximum = (this.numpnlWidth.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 }));
		this.numpnlWidth.Name = "numpnlWidth";
		System.Windows.Forms.NumericUpDown numericUpDown9 = this.numpnlWidth;
		size = new System.Drawing.Size(53, 20);
		numericUpDown9.Size = size;
		this.numpnlWidth.TabIndex = 14;
		maximum = (this.numpnlWidth.Value = new decimal(new int[4] { 10, 0, 0, 0 }));
		this.ContextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.DeleteToolStripMenuItem });
		this.ContextMenuStrip1.Name = "ContextMenuStrip1";
		System.Windows.Forms.ContextMenuStrip contextMenuStrip = this.ContextMenuStrip1;
		size = new System.Drawing.Size(108, 26);
		contextMenuStrip.Size = size;
		this.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem = this.DeleteToolStripMenuItem;
		size = new System.Drawing.Size(107, 22);
		deleteToolStripMenuItem.Size = size;
		this.DeleteToolStripMenuItem.Text = "Delete";
		System.Windows.Forms.NumericUpDown numericUpDown10 = this.numPnlLocX;
		location = new System.Drawing.Point(6, 21);
		numericUpDown10.Location = location;
		maximum = (this.numPnlLocX.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 }));
		this.numPnlLocX.Name = "numPnlLocX";
		System.Windows.Forms.NumericUpDown numericUpDown11 = this.numPnlLocX;
		size = new System.Drawing.Size(53, 20);
		numericUpDown11.Size = size;
		this.numPnlLocX.TabIndex = 11;
		maximum = (this.numPnlLocX.Value = new decimal(new int[4] { 10, 0, 0, 0 }));
		System.Windows.Forms.NumericUpDown numericUpDown12 = this.numPnlLocY;
		location = new System.Drawing.Point(76, 21);
		numericUpDown12.Location = location;
		maximum = (this.numPnlLocY.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 }));
		this.numPnlLocY.Name = "numPnlLocY";
		System.Windows.Forms.NumericUpDown numericUpDown13 = this.numPnlLocY;
		size = new System.Drawing.Size(53, 20);
		numericUpDown13.Size = size;
		this.numPnlLocY.TabIndex = 12;
		maximum = (this.numPnlLocY.Value = new decimal(new int[4] { 10, 0, 0, 0 }));
		System.Windows.Forms.Button btnResetAll = this.BtnResetAll;
		location = new System.Drawing.Point(177, 17);
		btnResetAll.Location = location;
		this.BtnResetAll.Name = "BtnResetAll";
		System.Windows.Forms.Button btnResetAll2 = this.BtnResetAll;
		size = new System.Drawing.Size(75, 23);
		btnResetAll2.Size = size;
		this.BtnResetAll.TabIndex = 4;
		this.BtnResetAll.Text = "Reset All";
		this.BtnResetAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(3, 10);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(75, 13);
		label6.Size = size;
		this.Label3.TabIndex = 5;
		this.Label3.Text = "Draw Box";
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(134, 5);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(67, 13);
		label8.Size = size;
		this.Label4.TabIndex = 8;
		this.Label4.Text = "Box Width";
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(197, 5);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(71, 13);
		label10.Size = size;
		this.Label5.TabIndex = 9;
		this.Label5.Text = "Box Height";
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(3, 5);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(71, 13);
		label12.Size = size;
		this.Label6.TabIndex = 6;
		this.Label6.Text = "Box Loc X";
		System.Windows.Forms.Label label13 = this.Label7;
		location = new System.Drawing.Point(71, 5);
		label13.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label14 = this.Label7;
		size = new System.Drawing.Size(65, 13);
		label14.Size = size;
		this.Label7.TabIndex = 7;
		this.Label7.Text = "Box Loc Y";
		System.Windows.Forms.Button btnSetValue = this.BtnSetValue;
		location = new System.Drawing.Point(261, 17);
		btnSetValue.Location = location;
		this.BtnSetValue.Name = "BtnSetValue";
		System.Windows.Forms.Button btnSetValue2 = this.BtnSetValue;
		size = new System.Drawing.Size(75, 23);
		btnSetValue2.Size = size;
		this.BtnSetValue.TabIndex = 17;
		this.BtnSetValue.Text = "Set Value";
		this.BtnSetValue.UseVisualStyleBackColor = true;
		this.pnl1.Controls.Add(this.Label2);
		this.pnl1.Controls.Add(this.Label1);
		this.pnl1.Controls.Add(this.nuHeight);
		this.pnl1.Controls.Add(this.nuWidth);
		this.pnl1.Controls.Add(this.BtnSetValue);
		this.pnl1.Controls.Add(this.BtnResetAll);
		System.Windows.Forms.Panel panel3 = this.pnl1;
		location = new System.Drawing.Point(8, 0);
		panel3.Location = location;
		this.pnl1.Name = "pnl1";
		System.Windows.Forms.Panel panel4 = this.pnl1;
		size = new System.Drawing.Size(357, 45);
		panel4.Size = size;
		this.pnl1.TabIndex = 18;
		this.pnl2.Controls.Add(this.Label6);
		this.pnl2.Controls.Add(this.numPnlLocX);
		this.pnl2.Controls.Add(this.Label7);
		this.pnl2.Controls.Add(this.numPnlLocY);
		this.pnl2.Controls.Add(this.Label4);
		this.pnl2.Controls.Add(this.numpnlWidth);
		this.pnl2.Controls.Add(this.Label5);
		this.pnl2.Controls.Add(this.numPnlHeight);
		System.Windows.Forms.Panel panel5 = this.pnl2;
		location = new System.Drawing.Point(94, 51);
		panel5.Location = location;
		this.pnl2.Name = "pnl2";
		System.Windows.Forms.Panel panel6 = this.pnl2;
		size = new System.Drawing.Size(271, 50);
		panel6.Size = size;
		this.pnl2.TabIndex = 19;
		this.gb1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.gb1.Controls.Add(this.Label3);
		this.gb1.Controls.Add(this.pnlDrawBox);
		System.Windows.Forms.GroupBox groupBox = this.gb1;
		location = new System.Drawing.Point(10, 46);
		groupBox.Location = location;
		this.gb1.Name = "gb1";
		System.Windows.Forms.GroupBox groupBox2 = this.gb1;
		size = new System.Drawing.Size(84, 55);
		groupBox2.Size = size;
		this.gb1.TabIndex = 20;
		this.gb1.TabStop = false;
		this.AllowDrop = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(377, 361);
		this.ClientSize = size;
		this.Controls.Add(this.gb1);
		this.Controls.Add(this.TrackBar);
		this.Controls.Add(this.pnl1);
		this.Controls.Add(this.PnlLabel);
		this.Controls.Add(this.pnl2);
		this.KeyPreview = true;
		this.Name = "frmDesigner";
		this.Text = "Barcode Designer";
		((System.ComponentModel.ISupportInitialize)this.nuWidth).EndInit();
		((System.ComponentModel.ISupportInitialize)this.nuHeight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.TrackBar).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numPnlHeight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numpnlWidth).EndInit();
		this.ContextMenuStrip1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.numPnlLocX).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numPnlLocY).EndInit();
		this.pnl1.ResumeLayout(false);
		this.pnl2.ResumeLayout(false);
		this.gb1.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void DrawLable(int Width, int Height)
	{
		checked
		{
			try
			{
				PnlLabel.Width = (int)Math.Round((double)Width * factor);
				PnlLabel.Height = (int)Math.Round((double)Height * factor);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void CreateNewPanel()
	{
		try
		{
			Panel panel = new Panel();
			panel.BorderStyle = BorderStyle.FixedSingle;
			panel.Location = pnlStartPosition;
			PnlLabel.Controls.Add(panel);
			NewPanel = panel;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void CreatePN(int x, int y, int h, int d)
	{
		checked
		{
			try
			{
				Panel panel = new Panel();
				pnlStartPosition.X = (int)Math.Round((double)x * factor);
				pnlStartPosition.Y = (int)Math.Round((double)y * factor);
				pnlEndPosition.X = (int)Math.Round((double)h * factor);
				pnlEndPosition.Y = (int)Math.Round((double)d * factor);
				panel.BorderStyle = BorderStyle.FixedSingle;
				panel.Location = pnlStartPosition;
				panel.Width = (int)Math.Round((double)h * factor);
				panel.Height = (int)Math.Round((double)d * factor);
				PnlLabel.Controls.Add(panel);
				NewPanel = panel;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			try
			{
				NewPanel.Click += PanelSelected;
				NewPanel.Resize += Pnl_Resize;
				NewPanel.LocationChanged += Pnl_Location_Changed;
				NewPanel.Cursor = Cursors.Hand;
				NewPanel.AllowDrop = true;
				PnlLabel.Cursor = Cursors.Default;
				NewPanel.Tag = Conversions.ToString((double)NewPanel.Size.Width / factor) + "," + Conversions.ToString((double)NewPanel.Size.Height / factor) + "|" + Conversions.ToString((double)NewPanel.Location.X / factor) + "," + Conversions.ToString((double)NewPanel.Location.Y / factor);
				PanelSelected(NewPanel, null);
				rc = new ResizeableControl(NewPanel);
				NewPanel = null;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void clearPannel()
	{
		try
		{
			while (PnlLabel.Controls.Count != 0)
			{
				foreach (Panel control in PnlLabel.Controls)
				{
					PnlLabel.Controls.Remove(control);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmDesigner_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Delete)
			{
				PnlLabel.Controls.Remove(SelectedPanel);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmDesigner_Load(object sender, EventArgs e)
	{
		try
		{
			DrawLable(Convert.ToInt32(nuWidth.Value), Convert.ToInt32(nuHeight.Value));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void PnlLabel_MouseMove(object sender, MouseEventArgs e)
	{
		checked
		{
			try
			{
				if (PnlLabel.Cursor == Cursors.Cross)
				{
					Size size = default(Size);
					size.Width = e.Location.X - NewPanel.Location.X;
					size.Height = e.Location.Y - NewPanel.Location.Y;
					NewPanel.Size = size;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void PnlLabel_MouseClick(object sender, MouseEventArgs e)
	{
		try
		{
			if (PnlLabel.Cursor == Cursors.Cross)
			{
				NewPanel.Click += PanelSelected;
				NewPanel.Resize += Pnl_Resize;
				NewPanel.LocationChanged += Pnl_Location_Changed;
				NewPanel.Cursor = Cursors.Hand;
				NewPanel.AllowDrop = true;
				PnlLabel.Cursor = Cursors.Default;
				NewPanel.Tag = Conversions.ToString((double)NewPanel.Size.Width / factor) + "," + Conversions.ToString((double)NewPanel.Size.Height / factor) + "|" + Conversions.ToString((double)NewPanel.Location.X / factor) + "," + Conversions.ToString((double)NewPanel.Location.Y / factor);
				PanelSelected(NewPanel, null);
				rc = new ResizeableControl(NewPanel);
				NewPanel = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void nuWidth_ValueChanged(object sender, EventArgs e)
	{
		try
		{
			DrawLable(Convert.ToInt32(nuWidth.Value), Convert.ToInt32(nuHeight.Value));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void TrackBar1_Scroll(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				factor = DefaultFactor * ((double)TrackBar.Value / 10.0);
				DrawLable(Convert.ToInt32(nuWidth.Value), Convert.ToInt32(nuHeight.Value));
				Size size = default(Size);
				Point location = default(Point);
				foreach (Control control in PnlLabel.Controls)
				{
					if ((object)control.GetType() == typeof(Panel))
					{
						string[] array = control.Tag.ToString().Split('|');
						string[] array2 = array[0].ToString().Split(',');
						size.Width = (int)Math.Round(Conversion.Val(array2[0].ToString()) * factor);
						size.Height = (int)Math.Round(Conversion.Val(array2[1].ToString()) * factor);
						control.Size = size;
						string[] array3 = array[1].ToString().Split(',');
						location.X = (int)Math.Round(Conversion.Val(array3[0].ToString()) * factor);
						location.Y = (int)Math.Round(Conversion.Val(array3[1].ToString()) * factor);
						control.Location = location;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void pnlDrawBox_MouseClick(object sender, MouseEventArgs e)
	{
		PnlLabel.Cursor = Cursors.Cross;
	}

	private void DeleteToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			PnlLabel.Controls.Remove(SelectedPanel);
			SelectedPanel = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void numpnlWidth_ValueChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (SelectedPanel != null)
				{
					SelectedPanel.Width = (int)Math.Round(Convert.ToDouble(numpnlWidth.Value) * factor);
					SelectedPanel.Height = (int)Math.Round(Convert.ToDouble(numPnlHeight.Value) * factor);
					SelectedPanel.Tag = Conversions.ToString(numpnlWidth.Value) + "," + Conversions.ToString(numPnlHeight.Value) + "|" + Conversions.ToString((double)SelectedPanel.Location.X / factor) + "," + Conversions.ToString((double)SelectedPanel.Location.Y / factor);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void numPnlLocY_ValueChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (SelectedPanel != null)
				{
					Point location = default(Point);
					location.X = (int)Math.Round(Convert.ToDouble(numPnlLocX.Value) * factor);
					location.Y = (int)Math.Round(Convert.ToDouble(numPnlLocY.Value) * factor);
					SelectedPanel.Location = location;
					SelectedPanel.Tag = Conversions.ToString(numpnlWidth.Value) + "," + Conversions.ToString(numPnlHeight.Value) + "|" + Conversions.ToString(numPnlLocX.Value) + "," + Conversions.ToString(numPnlLocY.Value);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void PnlLabel_MouseDown(object sender, MouseEventArgs e)
	{
		try
		{
			if (PnlLabel.Cursor == Cursors.Cross)
			{
				pnlStartPosition = PnlLabel.PointToClient(Cursor.Position);
				CreateNewPanel();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BtnResetAll_Click(object sender, EventArgs e)
	{
		clearPannel();
	}

	private void BtnSetValue_Click(object sender, EventArgs e)
	{
		try
		{
			List<double> list = new List<double>();
			list.Add(Convert.ToDouble(numPnlLocX.Value));
			list.Add(Convert.ToDouble(numPnlLocY.Value));
			list.Add(Convert.ToDouble(numpnlWidth.Value));
			list.Add(Convert.ToDouble(numPnlHeight.Value));
			list.TrimExcess();
			GetSettings?.Invoke(list, e);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PanelSelected(object sender, EventArgs e)
	{
		try
		{
			SelectedPanel = null;
			foreach (Panel control in PnlLabel.Controls)
			{
				control.Cursor = Cursors.Hand;
				control.BackColor = Color.LightGray;
			}
			Panel panel2 = (Panel)sender;
			panel2.Cursor = Cursors.SizeAll;
			panel2.BackColor = Color.Gray;
			numPnlHeight.Value = new decimal((double)panel2.Height / factor);
			numpnlWidth.Value = new decimal((double)panel2.Width / factor);
			numPnlLocX.Value = new decimal((double)panel2.Location.X / factor);
			numPnlLocY.Value = new decimal((double)panel2.Location.Y / factor);
			SelectedPanel = panel2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Pnl_KeyDown(object sender, EventArgs e)
	{
	}

	private void Pnl_Location_Changed(object sender, EventArgs e)
	{
		try
		{
			Panel panel = (Panel)sender;
			if (panel.Location.X < 1)
			{
				Point location = default(Point);
				location.X = 1;
				location.Y = panel.Location.Y;
				panel.Location = location;
			}
			if (panel.Location.Y < 1)
			{
				Point location2 = default(Point);
				location2.X = panel.Location.X;
				location2.Y = 1;
				panel.Location = location2;
			}
			panel.Tag = Conversions.ToString((double)panel.Size.Width / factor) + "," + Conversions.ToString((double)panel.Size.Height / factor) + "|" + Conversions.ToString((double)panel.Location.X / factor) + "," + Conversions.ToString((double)panel.Location.Y / factor);
			numPnlLocX.Value = new decimal((double)panel.Location.X / factor);
			numPnlLocY.Value = new decimal((double)panel.Location.Y / factor);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Pnl_Resize(object sender, EventArgs e)
	{
		try
		{
			Panel panel = (Panel)sender;
			panel.Tag = Conversions.ToString((double)panel.Size.Width / factor) + "," + Conversions.ToString((double)panel.Size.Height / factor) + "|" + Conversions.ToString((double)panel.Location.X / factor) + "," + Conversions.ToString((double)panel.Location.Y / factor);
			numPnlHeight.Value = new decimal((double)panel.Height / factor);
			numpnlWidth.Value = new decimal((double)panel.Width / factor);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
