using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class LowPriceProductGeneric : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("grdOrders")]
	private GridEX _grdOrders;

	[AccessedThroughProperty("lblNetTotal")]
	private Label _lblNetTotal;

	[AccessedThroughProperty("txtNetTotal")]
	private TextBox _txtNetTotal;

	[AccessedThroughProperty("lblOrg")]
	private Label _lblOrg;

	[AccessedThroughProperty("txtNetTotalNew")]
	private TextBox _txtNetTotalNew;

	[AccessedThroughProperty("lblNetTotalNew")]
	private Label _lblNetTotalNew;

	[AccessedThroughProperty("btnLoad")]
	private Button _btnLoad;

	[AccessedThroughProperty("txtSavings")]
	private TextBox _txtSavings;

	[AccessedThroughProperty("lblSavings")]
	private Label _lblSavings;

	[AccessedThroughProperty("grdOrdersOrg")]
	private GridEX _grdOrdersOrg;

	[AccessedThroughProperty("lblLowCost")]
	private Label _lblLowCost;

	[AccessedThroughProperty("txtSavingPerc")]
	private TextBox _txtSavingPerc;

	[AccessedThroughProperty("lblSavingPerc")]
	private Label _lblSavingPerc;

	private DataTable _SaleDataTable;

	private decimal _NetTotal;

	public DataTable GridDataTable;

	public DataTable GridDataTableOrg;

	private bool isSeletedAll;

	public DataTable dtAllAlternateProducts;

	public bool LoadAlternateItems;

	public bool isAlternateInvoiceExists;

	public int screenWidth;

	public int screenHeight;

	public bool isSmallScreen;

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

	internal virtual GridEX grdOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdOrders_ColumnButtonClick;
			RowActionEventHandler value3 = grdOrders_RowDoubleClick;
			ColumnActionEventHandler value4 = grdOrders_ColumnHeaderClick;
			ColumnActionEventHandler value5 = grdOrders_CellValueChanged;
			if (_grdOrders != null)
			{
				_grdOrders.ColumnButtonClick -= value2;
				_grdOrders.RowDoubleClick -= value3;
				_grdOrders.ColumnHeaderClick -= value4;
				_grdOrders.CellValueChanged -= value5;
			}
			_grdOrders = value;
			if (_grdOrders != null)
			{
				_grdOrders.ColumnButtonClick += value2;
				_grdOrders.RowDoubleClick += value3;
				_grdOrders.ColumnHeaderClick += value4;
				_grdOrders.CellValueChanged += value5;
			}
		}
	}

	internal virtual Label lblNetTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNetTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNetTotal = value;
		}
	}

	internal virtual TextBox txtNetTotal
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetTotal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetTotal = value;
		}
	}

	internal virtual Label lblOrg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOrg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOrg = value;
		}
	}

	internal virtual TextBox txtNetTotalNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNetTotalNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtNetTotalNew = value;
		}
	}

	internal virtual Label lblNetTotalNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNetTotalNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNetTotalNew = value;
		}
	}

	internal virtual Button btnLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoad_Click;
			if (_btnLoad != null)
			{
				_btnLoad.Click -= value2;
			}
			_btnLoad = value;
			if (_btnLoad != null)
			{
				_btnLoad.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSavings
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSavings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSavings = value;
		}
	}

	internal virtual Label lblSavings
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSavings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSavings = value;
		}
	}

	internal virtual GridEX grdOrdersOrg
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdOrdersOrg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdOrdersOrg = value;
		}
	}

	internal virtual Label lblLowCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLowCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLowCost = value;
		}
	}

	internal virtual TextBox txtSavingPerc
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSavingPerc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSavingPerc = value;
		}
	}

	internal virtual Label lblSavingPerc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSavingPerc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSavingPerc = value;
		}
	}

	public DataTable SaleDataTable
	{
		get
		{
			return _SaleDataTable;
		}
		set
		{
			_SaleDataTable = value;
		}
	}

	public decimal NetTotal
	{
		get
		{
			return _NetTotal;
		}
		set
		{
			_NetTotal = value;
		}
	}

	public LowPriceProductGeneric()
	{
		base.Load += frmAlternateItemSalesPopUp_Load;
		base.KeyDown += frmPaymetOptions_KeyDown;
		__ENCAddToList(this);
		GridDataTable = new DataTable();
		GridDataTableOrg = new DataTable();
		isSeletedAll = true;
		dtAllAlternateProducts = new DataTable();
		LoadAlternateItems = false;
		isAlternateInvoiceExists = false;
		isSmallScreen = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.LowPriceProductGeneric));
		this.Panel1 = new System.Windows.Forms.Panel();
		this.txtSavingPerc = new System.Windows.Forms.TextBox();
		this.lblSavingPerc = new System.Windows.Forms.Label();
		this.lblLowCost = new System.Windows.Forms.Label();
		this.grdOrdersOrg = new Janus.Windows.GridEX.GridEX();
		this.lblSavings = new System.Windows.Forms.Label();
		this.txtSavings = new System.Windows.Forms.TextBox();
		this.btnLoad = new System.Windows.Forms.Button();
		this.txtNetTotalNew = new System.Windows.Forms.TextBox();
		this.lblNetTotalNew = new System.Windows.Forms.Label();
		this.lblOrg = new System.Windows.Forms.Label();
		this.txtNetTotal = new System.Windows.Forms.TextBox();
		this.lblNetTotal = new System.Windows.Forms.Label();
		this.grdOrders = new Janus.Windows.GridEX.GridEX();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOrdersOrg).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdOrders).BeginInit();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.txtSavingPerc);
		this.Panel1.Controls.Add(this.lblSavingPerc);
		this.Panel1.Controls.Add(this.lblLowCost);
		this.Panel1.Controls.Add(this.grdOrdersOrg);
		this.Panel1.Controls.Add(this.lblSavings);
		this.Panel1.Controls.Add(this.txtSavings);
		this.Panel1.Controls.Add(this.btnLoad);
		this.Panel1.Controls.Add(this.txtNetTotalNew);
		this.Panel1.Controls.Add(this.lblNetTotalNew);
		this.Panel1.Controls.Add(this.lblOrg);
		this.Panel1.Controls.Add(this.txtNetTotal);
		this.Panel1.Controls.Add(this.lblNetTotal);
		this.Panel1.Controls.Add(this.grdOrders);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(1, 2);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1193, 638);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.txtSavingPerc.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.txtSavingPerc.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtSavingPerc;
		location = new System.Drawing.Point(728, 537);
		textBox.Location = location;
		this.txtSavingPerc.MaxLength = 10;
		this.txtSavingPerc.Multiline = true;
		this.txtSavingPerc.Name = "txtSavingPerc";
		System.Windows.Forms.TextBox textBox2 = this.txtSavingPerc;
		size = new System.Drawing.Size(151, 36);
		textBox2.Size = size;
		this.txtSavingPerc.TabIndex = 70;
		this.txtSavingPerc.Tag = "ReadOnly";
		this.txtSavingPerc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.lblSavingPerc.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lblSavingPerc.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblSavingPerc;
		location = new System.Drawing.Point(589, 529);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.lblSavingPerc;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		label2.Margin = margin;
		this.lblSavingPerc.Name = "lblSavingPerc";
		System.Windows.Forms.Label label3 = this.lblSavingPerc;
		size = new System.Drawing.Size(130, 36);
		label3.Size = size;
		this.lblSavingPerc.TabIndex = 69;
		this.lblSavingPerc.Text = "Savings %";
		this.lblSavingPerc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lblLowCost.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lblLowCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label4 = this.lblLowCost;
		location = new System.Drawing.Point(789, 10);
		label4.Location = location;
		System.Windows.Forms.Label label5 = this.lblLowCost;
		margin = new System.Windows.Forms.Padding(0);
		label5.Margin = margin;
		this.lblLowCost.Name = "lblLowCost";
		System.Windows.Forms.Label label6 = this.lblLowCost;
		size = new System.Drawing.Size(196, 29);
		label6.Size = size;
		this.lblLowCost.TabIndex = 64;
		this.lblLowCost.Text = "Low Cost Invoice";
		this.lblLowCost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.grdOrdersOrg.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grdOrdersOrg.AutomaticSort = false;
		this.grdOrdersOrg.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdOrdersOrg.EmptyRows = true;
		this.grdOrdersOrg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdOrdersOrg.GroupByBoxVisible = false;
		this.grdOrdersOrg.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdOrdersOrg;
		location = new System.Drawing.Point(5, 42);
		gridEX.Location = location;
		this.grdOrdersOrg.Name = "grdOrdersOrg";
		this.grdOrdersOrg.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdOrdersOrg;
		size = new System.Drawing.Size(575, 389);
		gridEX2.Size = size;
		this.grdOrdersOrg.TabIndex = 62;
		this.grdOrdersOrg.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdOrdersOrg.Tag = "NotSearchScreen";
		this.grdOrdersOrg.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.lblSavings.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lblSavings.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblSavings;
		location = new System.Drawing.Point(589, 487);
		label7.Location = location;
		System.Windows.Forms.Label label8 = this.lblSavings;
		margin = new System.Windows.Forms.Padding(0);
		label8.Margin = margin;
		this.lblSavings.Name = "lblSavings";
		System.Windows.Forms.Label label9 = this.lblSavings;
		size = new System.Drawing.Size(109, 32);
		label9.Size = size;
		this.lblSavings.TabIndex = 60;
		this.lblSavings.Text = "Savings";
		this.lblSavings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSavings.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.txtSavings.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtSavings;
		location = new System.Drawing.Point(728, 487);
		textBox3.Location = location;
		this.txtSavings.MaxLength = 10;
		this.txtSavings.Multiline = true;
		this.txtSavings.Name = "txtSavings";
		System.Windows.Forms.TextBox textBox4 = this.txtSavings;
		size = new System.Drawing.Size(151, 36);
		textBox4.Size = size;
		this.txtSavings.TabIndex = 61;
		this.txtSavings.Tag = "ReadOnly";
		this.txtSavings.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.btnLoad.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnLoad;
		location = new System.Drawing.Point(1034, 528);
		button.Location = location;
		this.btnLoad.Name = "btnLoad";
		System.Windows.Forms.Button button2 = this.btnLoad;
		size = new System.Drawing.Size(148, 49);
		button2.Size = size;
		this.btnLoad.TabIndex = 59;
		this.btnLoad.Tag = "HideText";
		this.btnLoad.Text = " Load to Sale";
		this.btnLoad.UseVisualStyleBackColor = true;
		this.txtNetTotalNew.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.txtNetTotalNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtNetTotalNew;
		location = new System.Drawing.Point(728, 437);
		textBox5.Location = location;
		this.txtNetTotalNew.MaxLength = 10;
		this.txtNetTotalNew.Multiline = true;
		this.txtNetTotalNew.Name = "txtNetTotalNew";
		System.Windows.Forms.TextBox textBox6 = this.txtNetTotalNew;
		size = new System.Drawing.Size(151, 36);
		textBox6.Size = size;
		this.txtNetTotalNew.TabIndex = 19;
		this.txtNetTotalNew.Tag = "ReadOnly";
		this.txtNetTotalNew.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.lblNetTotalNew.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lblNetTotalNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label10 = this.lblNetTotalNew;
		location = new System.Drawing.Point(587, 442);
		label10.Location = location;
		System.Windows.Forms.Label label11 = this.lblNetTotalNew;
		margin = new System.Windows.Forms.Padding(0);
		label11.Margin = margin;
		this.lblNetTotalNew.Name = "lblNetTotalNew";
		System.Windows.Forms.Label label12 = this.lblNetTotalNew;
		size = new System.Drawing.Size(138, 25);
		label12.Size = size;
		this.lblNetTotalNew.TabIndex = 18;
		this.lblNetTotalNew.Text = "Gross Total";
		this.lblNetTotalNew.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lblOrg.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lblOrg.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lblOrg;
		location = new System.Drawing.Point(183, 7);
		label13.Location = location;
		System.Windows.Forms.Label label14 = this.lblOrg;
		margin = new System.Windows.Forms.Padding(0);
		label14.Margin = margin;
		this.lblOrg.Name = "lblOrg";
		System.Windows.Forms.Label label15 = this.lblOrg;
		size = new System.Drawing.Size(182, 32);
		label15.Size = size;
		this.lblOrg.TabIndex = 17;
		this.lblOrg.Text = "Original Invoice";
		this.lblOrg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtNetTotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.txtNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 13f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtNetTotal;
		location = new System.Drawing.Point(138, 443);
		textBox7.Location = location;
		this.txtNetTotal.MaxLength = 10;
		this.txtNetTotal.Multiline = true;
		this.txtNetTotal.Name = "txtNetTotal";
		System.Windows.Forms.TextBox textBox8 = this.txtNetTotal;
		size = new System.Drawing.Size(151, 36);
		textBox8.Size = size;
		this.txtNetTotal.TabIndex = 15;
		this.txtNetTotal.Tag = "ReadOnly";
		this.txtNetTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.lblNetTotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lblNetTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label16 = this.lblNetTotal;
		location = new System.Drawing.Point(0, 447);
		label16.Location = location;
		System.Windows.Forms.Label label17 = this.lblNetTotal;
		margin = new System.Windows.Forms.Padding(0);
		label17.Margin = margin;
		this.lblNetTotal.Name = "lblNetTotal";
		System.Windows.Forms.Label label18 = this.lblNetTotal;
		size = new System.Drawing.Size(144, 26);
		label18.Size = size;
		this.lblNetTotal.TabIndex = 14;
		this.lblNetTotal.Text = "Gross Total";
		this.lblNetTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.grdOrders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grdOrders.AutomaticSort = false;
		this.grdOrders.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdOrders.EmptyRows = true;
		this.grdOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdOrders.GroupByBoxVisible = false;
		this.grdOrders.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdOrders;
		location = new System.Drawing.Point(586, 42);
		gridEX3.Location = location;
		this.grdOrders.Name = "grdOrders";
		this.grdOrders.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdOrders;
		size = new System.Drawing.Size(600, 389);
		gridEX4.Size = size;
		this.grdOrders.TabIndex = 5;
		this.grdOrders.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdOrders.Tag = "NotSearchScreen";
		this.grdOrders.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1191, 587);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "LowPriceProductGeneric";
		this.Text = "Alternate Low Cost Invoices";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOrdersOrg).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdOrders).EndInit();
		this.ResumeLayout(false);
	}

	private void frmAlternateItemSalesPopUp_Load(object sender, EventArgs e)
	{
		try
		{
			screenWidth = Screen.PrimaryScreen.Bounds.Width;
			screenHeight = Screen.PrimaryScreen.Bounds.Height;
			if (screenWidth < 1100)
			{
				AdjustWidthForSmallScreen();
			}
			grdOrders.DataSource = GridDataTable;
			grdOrders.RetrieveStructure();
			ApplyGridSetting();
			LoadOrignalInvoice();
			ShowIcon = true;
			ShowInTaskbar = false;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			lblNetTotal.Font = new Font(lblNetTotal.Font.Name, 14f, FontStyle.Bold);
			txtNetTotal.Font = new Font(txtNetTotal.Font.FontFamily, 22f, FontStyle.Bold);
			txtNetTotal.ScrollBars = System.Windows.Forms.ScrollBars.None;
			lblNetTotalNew.Font = new Font(lblNetTotal.Font.Name, 14f, FontStyle.Bold);
			txtNetTotalNew.Font = new Font(txtNetTotal.Font.FontFamily, 22f, FontStyle.Bold);
			txtNetTotalNew.ScrollBars = System.Windows.Forms.ScrollBars.None;
			txtNetTotalNew.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtNetTotalNew.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			lblSavings.Font = new Font(lblNetTotal.Font.Name, 14f, FontStyle.Bold);
			txtSavings.Font = new Font(txtNetTotal.Font.FontFamily, 22f, FontStyle.Bold);
			txtSavings.ScrollBars = System.Windows.Forms.ScrollBars.None;
			txtSavings.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavings.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			lblOrg.Font = new Font(lblNetTotal.Font.Name, 14f, FontStyle.Bold);
			lblLowCost.Font = new Font(lblNetTotal.Font.Name, 14f, FontStyle.Bold);
			lblSavingPerc.Font = new Font(lblNetTotal.Font.Name, 14f, FontStyle.Bold);
			txtSavingPerc.Font = new Font(txtNetTotal.Font.FontFamily, 22f, FontStyle.Bold);
			txtSavingPerc.ScrollBars = System.Windows.Forms.ScrollBars.None;
			txtSavingPerc.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavingPerc.Text)), 2), Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "###,###,##0." + new string('0', 2))));
			btnLoad.Font = new Font("Arial", 12f, FontStyle.Bold);
			GetAllAlternateProducts();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void LoadInitialData()
	{
		try
		{
			decimal num = 0m;
			GridDataTable.Columns.Add("Sr. #", typeof(int));
			GridDataTable.Columns.Add("Product Item ID", typeof(int));
			GridDataTable.Columns.Add("Product Code", typeof(string));
			GridDataTable.Columns.Add("Product Name", typeof(string));
			GridDataTable.Columns.Add("Rate", typeof(decimal));
			GridDataTable.Columns.Add("Qty", typeof(decimal));
			GridDataTable.Columns.Add("Total", typeof(decimal));
			GridDataTable.Columns.Add("Empty", typeof(string));
			GridDataTable.Columns.Add("Select", typeof(bool));
			GridDataTable.Columns.Add("Sr", typeof(int));
			GridDataTable.Columns.Add("Alternate Item ID", typeof(int));
			GridDataTable.Columns.Add("Alternate Code", typeof(string));
			GridDataTable.Columns.Add("Alternate Product", typeof(string));
			GridDataTable.Columns.Add("Alternate Rate", typeof(decimal));
			GridDataTable.Columns.Add("Alternate Qty", typeof(decimal));
			GridDataTable.Columns.Add("Alternate Total", typeof(decimal));
			GridDataTable.Columns.Add("Count", typeof(string));
			GridDataTable.Columns.Add("Button", typeof(int));
			GridDataTable.Columns.Add("Con_Factor", typeof(int));
			GridDataTable.Columns.Add("Unit", typeof(string));
			bool flag = true;
			string text = "";
			decimal num2 = 0m;
			int num3 = 0;
			string text2 = "";
			foreach (DataRow row in SaleDataTable.Rows)
			{
				int num4 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product Item ID"]));
				string text3 = row["Product Code"].ToString();
				string text4 = row["Product Name"].ToString();
				decimal num5 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Rate"]));
				decimal num6 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Qty"]));
				decimal num7 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Total"]));
				int num8 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Con_Factor"]));
				string text5 = row["Unit"].ToString();
				int num9 = 0;
				if ((Operators.CompareString(text5, "Pack", TextCompare: false) == 0 && num8 > 1) ? true : false)
				{
					num5 = decimal.Divide(num5, new decimal(num8));
					num9 = 1;
				}
				text2 = " declare @AlternateID int  declare @LoadPackRate int = " + Conversions.ToString(num9) + " set @AlternateID = (select isnull(Packaging_code_id,0) as GenericCode from tblDefProducts  inner join tblProductItem on tblProductItem.Product_ID = tblDefProducts.product_id  where tblProductItem.Product_Item_ID = " + Conversions.ToString(num4) + ")  If @AlternateID > 0  Begin  select Top 1  t1.Product_Item_ID as 'Alternate Item ID',t2.product_code as 'Alternate Code',t2.item_name as 'Alternate Product',  Case when @LoadPackRate = 1 then Pur_Con_factor * t3.product_price else t3.product_price End as 'Alternate Rate'  from tblProductItem t1  inner join tblDefProducts t2 on t1.Product_ID = t2.product_id  inner join tblDefProductPrice t3 on t1.Product_Item_ID = t3.product_item_id  inner join tblShopProductInventory t4 on t1.Product_Item_ID = t4.Product_Item_ID  where t2.Packaging_code_id = @AlternateID and t3.end_date is null and t3.product_item_id <> " + Conversions.ToString(num4) + " and t3.product_price < " + Conversions.ToString(num5) + " and t4.quantity >= " + Conversions.ToString(num6) + " and t4.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " order by t3.product_price asc  End  Else  Begin  Select 'Alternate Item ID' = 0,'Alternate Code' = 0,'Alternate Product' = 0, 'Alternate Rate' = 0  End ";
				DataRow dataRow2 = new DALReports().ReturnDataRow(text2);
				text2 = " ";
				num3 = checked(num3 + 1);
				num5 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Rate"]));
				if (dataRow2 != null)
				{
					if (Operators.ConditionalCompareObjectNotEqual(dataRow2[0], 0, TextCompare: false))
					{
						num2 = Conversions.ToDecimal(Operators.MultiplyObject(dataRow2[3], num6));
						num = decimal.Add(num, num2);
						GridDataTable.Rows.Add(num3, num4, text3, text4, num5, num6, num7, text, flag, num3, RuntimeHelpers.GetObjectValue(dataRow2[0]), RuntimeHelpers.GetObjectValue(dataRow2[1]), RuntimeHelpers.GetObjectValue(dataRow2[2]), RuntimeHelpers.GetObjectValue(dataRow2[3]), num6, num2, "1 of 1", 1, num8, text5);
						isAlternateInvoiceExists = true;
					}
					else
					{
						num = decimal.Add(num, num7);
						GridDataTable.Rows.Add(num3, num4, text3, text4, num5, num6, num7, text, flag, num3, num4, text3, text4, num5, num6, num7, "-", 0, num8, text5);
					}
				}
				else
				{
					num = decimal.Add(num, num7);
					GridDataTable.Rows.Add(num3, num4, text3, text4, num5, num6, num7, text, flag, num3, num4, text3, text4, num5, num6, num7, "-", 0, num8, text5);
				}
			}
			txtSavings.Text = Conversions.ToString(Math.Round(decimal.Subtract(Convert.ToDecimal(txtNetTotal.Text), num), global::Utility.Utility.gintAmountRound));
			txtNetTotalNew.Text = Conversions.ToString(Math.Round(num, global::Utility.Utility.gintAmountRound));
			txtSavingPerc.Text = Conversions.ToString(Math.Round(decimal.Multiply(decimal.Divide(Convert.ToDecimal(txtSavings.Text), Convert.ToDecimal(txtNetTotal.Text)), 100m), 2));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyGridSetting()
	{
		try
		{
			grdOrders.EmptyRows = false;
			grdOrders.RootTable.Columns["Sr. #"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Sr. #"].Width = 40;
			grdOrders.RootTable.Columns["Sr. #"].Visible = false;
			grdOrders.RootTable.Columns["Product Item ID"].Visible = false;
			grdOrders.RootTable.Columns["Product Code"].Visible = false;
			grdOrders.RootTable.Columns["Product Name"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Product Name"].Width = 182;
			grdOrders.RootTable.Columns["Product Name"].Visible = false;
			grdOrders.RootTable.Columns["Rate"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Rate"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrders.RootTable.Columns["Rate"].Visible = false;
			grdOrders.RootTable.Columns["Qty"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Qty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrders.RootTable.Columns["Qty"].Visible = false;
			grdOrders.RootTable.Columns["Total"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Total"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrders.RootTable.Columns["Total"].TextAlignment = TextAlignment.Far;
			grdOrders.RootTable.Columns["Total"].HeaderAlignment = TextAlignment.Far;
			grdOrders.RootTable.Columns["Total"].Visible = false;
			grdOrders.RootTable.Columns["Empty"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Empty"].Width = 70;
			grdOrders.RootTable.Columns["Empty"].Caption = " ";
			grdOrders.RootTable.Columns["Empty"].Visible = false;
			grdOrders.RootTable.Columns["Select"].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdOrders.RootTable.Columns["Select"].HeaderAlignment = TextAlignment.Center;
			grdOrders.RootTable.Columns["Select"].Width = 21;
			grdOrders.RootTable.Columns["Select"].Caption = "";
			grdOrders.RootTable.Columns["Sr"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Sr"].Width = 25;
			grdOrders.RootTable.Columns["Sr"].HeaderAlignment = TextAlignment.Center;
			grdOrders.RootTable.Columns["Sr"].TextAlignment = TextAlignment.Center;
			grdOrders.RootTable.Columns["Alternate Item ID"].Visible = false;
			grdOrders.RootTable.Columns["Alternate Code"].Visible = false;
			grdOrders.RootTable.Columns["Alternate Product"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Alternate Product"].Width = 254;
			grdOrders.RootTable.Columns["Alternate Product"].Caption = "Product";
			grdOrders.RootTable.Columns["Alternate Rate"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Alternate Rate"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrders.RootTable.Columns["Alternate Rate"].TextAlignment = TextAlignment.Far;
			grdOrders.RootTable.Columns["Alternate Rate"].HeaderAlignment = TextAlignment.Far;
			grdOrders.RootTable.Columns["Alternate Rate"].Caption = "Rate";
			grdOrders.RootTable.Columns["Alternate Rate"].Width = 70;
			grdOrders.RootTable.Columns["Alternate Qty"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Alternate Qty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdOrders.RootTable.Columns["Alternate Qty"].Caption = "Qty";
			grdOrders.RootTable.Columns["Alternate Qty"].TextAlignment = TextAlignment.Far;
			grdOrders.RootTable.Columns["Alternate Qty"].HeaderAlignment = TextAlignment.Far;
			grdOrders.RootTable.Columns["Alternate Qty"].Width = 45;
			grdOrders.RootTable.Columns["Alternate Total"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Alternate Total"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrders.RootTable.Columns["Alternate Total"].Caption = "Total";
			grdOrders.RootTable.Columns["Alternate Total"].TextAlignment = TextAlignment.Far;
			grdOrders.RootTable.Columns["Alternate Total"].HeaderAlignment = TextAlignment.Far;
			grdOrders.RootTable.Columns["Alternate Total"].Width = 70;
			grdOrders.RootTable.Columns["Count"].HeaderAlignment = TextAlignment.Center;
			grdOrders.RootTable.Columns["Count"].TextAlignment = TextAlignment.Center;
			grdOrders.RootTable.Columns["Count"].EditType = EditType.NoEdit;
			grdOrders.RootTable.Columns["Count"].Width = 50;
			grdOrders.RootTable.Columns["Button"].ButtonStyle = ButtonStyle.ButtonCell;
			grdOrders.RootTable.Columns["Button"].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdOrders.RootTable.Columns["Button"].ButtonText = "Next";
			grdOrders.RootTable.Columns["Button"].Caption = " ";
			grdOrders.RootTable.Columns["Button"].TextAlignment = TextAlignment.Center;
			grdOrders.RootTable.Columns["Button"].Width = 45;
			grdOrders.RootTable.Columns["Button"].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdOrders.RootTable.RowHeight = 28;
			grdOrders.HeaderFormatStyle.FontSize = 9f;
			grdOrders.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdOrders.RootTable.Columns["Alternate Rate"].AggregateFunction = AggregateFunction.Sum;
			grdOrders.RootTable.Columns["Alternate Rate"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrders.RootTable.Columns["Alternate Qty"].AggregateFunction = AggregateFunction.Sum;
			grdOrders.RootTable.Columns["Alternate Qty"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdOrders.RootTable.Columns["Alternate Total"].AggregateFunction = AggregateFunction.Sum;
			grdOrders.RootTable.Columns["Alternate Total"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrders.RootTable.Columns["Con_Factor"].Visible = false;
			grdOrders.RootTable.Columns["Unit"].Visible = false;
			if (isSmallScreen)
			{
				grdOrders.RootTable.Columns["Alternate Product"].Width = 199;
				grdOrders.RootTable.Columns["Alternate Rate"].Width = 60;
				grdOrders.RootTable.Columns["Alternate Qty"].Width = 40;
				grdOrders.RootTable.Columns["Alternate Total"].Width = 60;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdOrders_RowDoubleClick(object sender, RowActionEventArgs e)
	{
	}

	private void grdOrders_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				if (Operators.CompareString(e.Column.Key, "Button", TextCompare: false) != 0)
				{
					return;
				}
				GridEXRow row = e.Column.GridEX.GetRow();
				int num = Conversions.ToInteger(row.Cells["Product Item ID"].Value);
				decimal num2 = Conversions.ToDecimal(row.Cells["Total"].Value);
				decimal num3 = Conversions.ToDecimal(row.Cells["Alternate Total"].Value);
				int num4 = Conversions.ToInteger(row.Cells["Button"].Value);
				if (num4 == 0)
				{
					return;
				}
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtAllAlternateProducts, "[Item ID] = " + Conversions.ToString(num) + " and [Sr] = " + Conversions.ToString(num4 + 1));
				if (filterDataFromDataTable.Count > 0)
				{
					row.Cells["Alternate Item ID"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Alternate Item ID"]);
					row.Cells["Alternate Code"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Alternate Code"]);
					row.Cells["Alternate Product"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Alternate Product"]);
					row.Cells["Alternate Rate"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Alternate Rate"]);
					row.Cells["Alternate Total"].Value = Operators.MultiplyObject(filterDataFromDataTable[0]["Alternate Rate"], row.Cells["Qty"].Value);
					row.Cells["Button"].Value = num4 + 1;
					row.Cells["Con_Factor"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Con_Factor"]);
					row.Cells["Unit"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Unit"]);
					string text = Conversions.ToString(row.Cells["Count"].Value);
					string[] array = text.Split(' ');
					if (array.Length >= 2)
					{
						string text2 = array[0];
						string text3 = array[2];
						row.Cells["Count"].Value = num4 + 1 + " of " + text3.ToString();
					}
				}
				else
				{
					row.Cells["Button"].Value = 1;
					num4 = 1;
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtAllAlternateProducts, "[Item ID] = " + Conversions.ToString(num) + " and [Sr] = " + Conversions.ToString(num4));
					row.Cells["Alternate Item ID"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Alternate Item ID"]);
					row.Cells["Alternate Code"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Alternate Code"]);
					row.Cells["Alternate Product"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Alternate Product"]);
					row.Cells["Alternate Rate"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Alternate Rate"]);
					row.Cells["Alternate Total"].Value = Operators.MultiplyObject(filterDataFromDataTable[0]["Alternate Rate"], row.Cells["Qty"].Value);
					row.Cells["Con_Factor"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Con_Factor"]);
					row.Cells["Unit"].Value = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Unit"]);
					string text4 = Conversions.ToString(row.Cells["Count"].Value);
					string[] array2 = text4.Split(' ');
					if (array2.Length >= 2)
					{
						string text5 = array2[0];
						string text6 = array2[2];
						row.Cells["Count"].Value = 1 + " of " + text6.ToString();
					}
				}
				grdOrders.UpdateData();
				decimal d = Conversions.ToDecimal(Operators.SubtractObject(num3, row.Cells["Alternate Total"].Value));
				if (Conversions.ToBoolean(row.Cells["Select"].Value))
				{
					txtSavings.Text = Conversions.ToString(Math.Round(decimal.Add(Convert.ToDecimal(txtSavings.Text), d), global::Utility.Utility.gintAmountRound));
					txtSavings.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavings.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
					txtSavingPerc.Text = Conversions.ToString(Math.Round(decimal.Multiply(decimal.Divide(Convert.ToDecimal(txtSavings.Text), Convert.ToDecimal(txtNetTotal.Text)), 100m), 2));
					txtSavingPerc.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavingPerc.Text)), 2), Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "###,###,##0." + new string('0', 2))));
					txtNetTotalNew.Text = Conversions.ToString(Math.Round(decimal.Subtract(Convert.ToDecimal(txtNetTotalNew.Text), d), global::Utility.Utility.gintAmountRound));
					txtNetTotalNew.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtNetTotalNew.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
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

	private void grdOrders_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
		grdOrders.UpdateData();
		GridEXRow row = e.Column.GridEX.GetRow();
		decimal d = Conversions.ToDecimal(row.Cells["Total"].Value);
		decimal d2 = Conversions.ToDecimal(row.Cells["Alternate Total"].Value);
		decimal d3 = decimal.Subtract(d, d2);
		if (Operators.CompareString(e.Column.Key, "Select", TextCompare: false) == 0)
		{
			GridEXRow row2 = grdOrders.GetRow();
			if (Conversions.ToBoolean(row2.Cells["Select"].Value))
			{
				txtSavings.Text = Conversions.ToString(Math.Round(decimal.Add(Convert.ToDecimal(txtSavings.Text), d3), global::Utility.Utility.gintAmountRound));
				txtSavings.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavings.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtNetTotalNew.Text = Conversions.ToString(Math.Round(decimal.Subtract(Convert.ToDecimal(txtNetTotalNew.Text), d3), global::Utility.Utility.gintAmountRound));
				txtNetTotalNew.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtNetTotalNew.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtSavingPerc.Text = Conversions.ToString(Math.Round(decimal.Multiply(decimal.Divide(Convert.ToDecimal(txtSavings.Text), Convert.ToDecimal(txtNetTotal.Text)), 100m), 2));
				txtSavingPerc.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavingPerc.Text)), 2), Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "###,###,##0." + new string('0', 2))));
			}
			else
			{
				txtSavings.Text = Conversions.ToString(Math.Round(decimal.Subtract(Convert.ToDecimal(txtSavings.Text), d3), global::Utility.Utility.gintAmountRound));
				txtSavings.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavings.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtNetTotalNew.Text = Conversions.ToString(Math.Round(decimal.Add(Convert.ToDecimal(txtNetTotalNew.Text), d3), global::Utility.Utility.gintAmountRound));
				txtNetTotalNew.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtNetTotalNew.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				txtSavingPerc.Text = Conversions.ToString(Math.Round(decimal.Multiply(decimal.Divide(Convert.ToDecimal(txtSavings.Text), Convert.ToDecimal(txtNetTotal.Text)), 100m), 2));
				txtSavingPerc.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavingPerc.Text)), 2), Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "###,###,##0." + new string('0', 2))));
			}
		}
	}

	private void grdOrders_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
	{
		if (Operators.CompareString(e.Column.Key, "Select", TextCompare: false) != 0)
		{
			return;
		}
		isSeletedAll = !isSeletedAll;
		decimal num = 0m;
		if (GridDataTable != null)
		{
			foreach (DataRow row in GridDataTable.Rows)
			{
				row["Select"] = isSeletedAll;
				num = Conversions.ToDecimal(Operators.SubtractObject(Operators.AddObject(num, row["Total"]), row["Alternate Total"]));
			}
		}
		if (isSeletedAll)
		{
			txtSavings.Text = Conversions.ToString(Math.Round(num, global::Utility.Utility.gintAmountRound));
			txtSavings.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavings.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtNetTotalNew.Text = Conversions.ToString(Math.Round(decimal.Subtract(Convert.ToDecimal(txtNetTotal.Text), num), global::Utility.Utility.gintAmountRound));
			txtNetTotalNew.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtNetTotalNew.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtSavingPerc.Text = Conversions.ToString(Math.Round(decimal.Multiply(decimal.Divide(Convert.ToDecimal(txtSavings.Text), Convert.ToDecimal(txtNetTotal.Text)), 100m), 2));
			txtSavingPerc.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavingPerc.Text)), 2), Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "###,###,##0." + new string('0', 2))));
		}
		else
		{
			txtSavings.Text = Conversions.ToString(Math.Round(decimal.Subtract(Convert.ToDecimal(txtSavings.Text), Convert.ToDecimal(txtSavings.Text)), global::Utility.Utility.gintAmountRound));
			txtSavings.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavings.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtNetTotalNew.Text = Conversions.ToString(Math.Round(Convert.ToDecimal(txtNetTotal.Text), global::Utility.Utility.gintAmountRound));
			txtNetTotalNew.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtNetTotalNew.Text)), global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			txtSavingPerc.Text = Conversions.ToString(Math.Round(decimal.Multiply(decimal.Divide(Convert.ToDecimal(txtSavings.Text), Convert.ToDecimal(txtNetTotal.Text)), 100m), 2));
			txtSavingPerc.Text = Strings.Format(Math.Round(Conversion.Val(Convert.ToDecimal(txtSavingPerc.Text)), 2), Conversions.ToString(Interaction.IIf(Expression: false, "###,###,##0", "###,###,##0." + new string('0', 2))));
		}
		grdOrders.Refetch();
	}

	private void GetAllAlternateProducts()
	{
		checked
		{
			try
			{
				string text = "";
				int num = 1;
				int num2 = 0;
				dtAllAlternateProducts.Columns.Add("Sr", typeof(int));
				dtAllAlternateProducts.Columns.Add("Item ID", typeof(int));
				dtAllAlternateProducts.Columns.Add("Alternate Item ID", typeof(int));
				dtAllAlternateProducts.Columns.Add("Alternate Code", typeof(string));
				dtAllAlternateProducts.Columns.Add("Alternate Product", typeof(string));
				dtAllAlternateProducts.Columns.Add("Alternate Rate", typeof(decimal));
				dtAllAlternateProducts.Columns.Add("Con_Factor", typeof(int));
				dtAllAlternateProducts.Columns.Add("Unit", typeof(string));
				foreach (DataRow row in GridDataTable.Rows)
				{
					int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product Item ID"]));
					string text2 = row["Product Name"].ToString();
					decimal num4 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Rate"]));
					decimal num5 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Qty"]));
					decimal num6 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Total"]));
					int num7 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Con_Factor"]));
					string text3 = row["Unit"].ToString();
					int num8 = 0;
					if ((Operators.CompareString(text3, "Pack", TextCompare: false) == 0 && num7 > 1) ? true : false)
					{
						num4 = decimal.Divide(num4, new decimal(num7));
						num8 = 1;
					}
					text = " declare @AlternateID int  declare @LoadPackRate int = " + Conversions.ToString(num8) + " set @AlternateID = (select isnull(Packaging_code_id,0) as GenericCode from tblDefProducts  inner join tblProductItem on tblProductItem.Product_ID = tblDefProducts.product_id  where tblProductItem.Product_Item_ID = " + Conversions.ToString(num3) + ")  If @AlternateID > 0  Begin  select  " + Conversions.ToString(num3) + " as 'Item ID',  t1.Product_Item_ID as 'Alternate Item ID',t2.product_code as 'Alternate Code',t2.item_name as 'Alternate Product',   Case when @LoadPackRate = 1 then Pur_Con_factor * t3.product_price else t3.product_price End as 'Alternate Rate'  from tblProductItem t1  inner join tblDefProducts t2 on t1.Product_ID = t2.product_id  inner join tblDefProductPrice t3 on t1.Product_Item_ID = t3.product_item_id  inner join tblShopProductInventory t4 on t1.Product_Item_ID = t4.Product_Item_ID  where t2.Packaging_code_id = @AlternateID and t3.end_date is null and t3.product_item_id <> " + Conversions.ToString(num3) + " and t3.product_price < " + Conversions.ToString(num4) + " and t4.quantity >= " + Conversions.ToString(num5) + " and t4.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " order by t3.product_price asc  End  Else  Begin  Select 'Alternate Item ID' = 0,'Alternate Code' = 0,'Alternate Product' = 0, 'Alternate Rate' = 0  End ";
					DataTable dataTable = new DALReports().GetDataTable(text);
					text = " ";
					foreach (DataRow row2 in dataTable.Rows)
					{
						if (Operators.ConditionalCompareObjectNotEqual(row2[1], 0, TextCompare: false))
						{
							dtAllAlternateProducts.Rows.Add(num, RuntimeHelpers.GetObjectValue(row2[0]), RuntimeHelpers.GetObjectValue(row2[1]), RuntimeHelpers.GetObjectValue(row2[2]), RuntimeHelpers.GetObjectValue(row2[3]), RuntimeHelpers.GetObjectValue(row2[4]), num7, text3);
							num++;
						}
					}
					if (GridDataTable != null)
					{
						if (num == 1)
						{
							DataRow dataRow3 = GridDataTable.Rows[num2];
							dataRow3["Count"] = "-";
						}
						else
						{
							DataRow dataRow4 = GridDataTable.Rows[num2];
							dataRow4["Count"] = "1 of " + Conversions.ToString(num - 1);
						}
					}
					num2++;
					num = 1;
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

	private void btnLoad_Click(object sender, EventArgs e)
	{
		int num = 0;
		if (GridDataTable == null)
		{
			return;
		}
		foreach (DataRow row in GridDataTable.Rows)
		{
			if (Operators.ConditionalCompareObjectEqual(row["Select"], "True", TextCompare: false))
			{
				num = checked(num + 1);
				if (Operators.ConditionalCompareObjectEqual(row["Product Item ID"], row["Alternate Item ID"], TextCompare: false))
				{
					row["Select"] = 0;
				}
			}
		}
		if (num == 0)
		{
			LoadAlternateItems = false;
			ModUtlGlobalFunctions.ShowInformationMessage("Please select at least 1 Alternate product.");
		}
		else
		{
			LoadAlternateItems = true;
			Close();
		}
	}

	private void frmPaymetOptions_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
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

	private void LoadOrignalInvoice()
	{
		try
		{
			GridDataTableOrg.Columns.Add("Sr", typeof(int));
			GridDataTableOrg.Columns.Add("Product Item ID", typeof(int));
			GridDataTableOrg.Columns.Add("Product Code", typeof(string));
			GridDataTableOrg.Columns.Add("Product Name", typeof(string));
			GridDataTableOrg.Columns.Add("Rate", typeof(decimal));
			GridDataTableOrg.Columns.Add("Qty", typeof(decimal));
			GridDataTableOrg.Columns.Add("Total", typeof(decimal));
			GridDataTableOrg.Columns.Add("Unit", typeof(string));
			int num = 1;
			foreach (DataRow row in SaleDataTable.Rows)
			{
				int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product Item ID"]));
				string text = row["Product Code"].ToString();
				string text2 = row["Product Name"].ToString();
				decimal num3 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Rate"]));
				decimal num4 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Qty"]));
				decimal num5 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["Total"]));
				string text3 = row["Unit"].ToString();
				GridDataTableOrg.Rows.Add(num, num2, text, text2, num3, num4, num5, text3);
				num = checked(num + 1);
			}
			grdOrdersOrg.DataSource = GridDataTableOrg;
			grdOrdersOrg.RetrieveStructure();
			ApplyGridSettingOrg();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyGridSettingOrg()
	{
		try
		{
			grdOrdersOrg.EmptyRows = false;
			grdOrdersOrg.RootTable.Columns["Sr"].EditType = EditType.NoEdit;
			grdOrdersOrg.RootTable.Columns["Sr"].Width = 30;
			grdOrdersOrg.RootTable.Columns["Sr"].HeaderAlignment = TextAlignment.Center;
			grdOrdersOrg.RootTable.Columns["Sr"].TextAlignment = TextAlignment.Center;
			grdOrdersOrg.RootTable.Columns["Product Item ID"].Visible = false;
			grdOrdersOrg.RootTable.Columns["Product Code"].Visible = false;
			grdOrdersOrg.RootTable.Columns["Product Name"].EditType = EditType.NoEdit;
			grdOrdersOrg.RootTable.Columns["Product Name"].Width = 245;
			grdOrdersOrg.RootTable.Columns["Rate"].EditType = EditType.NoEdit;
			grdOrdersOrg.RootTable.Columns["Rate"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrdersOrg.RootTable.Columns["Rate"].TextAlignment = TextAlignment.Far;
			grdOrdersOrg.RootTable.Columns["Rate"].HeaderAlignment = TextAlignment.Far;
			grdOrdersOrg.RootTable.Columns["Rate"].Width = 85;
			grdOrdersOrg.RootTable.Columns["Qty"].EditType = EditType.NoEdit;
			grdOrdersOrg.RootTable.Columns["Qty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdOrdersOrg.RootTable.Columns["Qty"].TextAlignment = TextAlignment.Far;
			grdOrdersOrg.RootTable.Columns["Qty"].HeaderAlignment = TextAlignment.Far;
			grdOrdersOrg.RootTable.Columns["Qty"].Width = 60;
			grdOrdersOrg.RootTable.Columns["Total"].EditType = EditType.NoEdit;
			grdOrdersOrg.RootTable.Columns["Total"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrdersOrg.RootTable.Columns["Total"].TextAlignment = TextAlignment.Far;
			grdOrdersOrg.RootTable.Columns["Total"].HeaderAlignment = TextAlignment.Far;
			grdOrdersOrg.RootTable.Columns["Total"].Width = 85;
			grdOrdersOrg.RootTable.RowHeight = 28;
			grdOrdersOrg.HeaderFormatStyle.FontSize = 9f;
			grdOrdersOrg.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdOrdersOrg.RootTable.Columns["Rate"].AggregateFunction = AggregateFunction.Sum;
			grdOrdersOrg.RootTable.Columns["Rate"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrdersOrg.RootTable.Columns["Qty"].AggregateFunction = AggregateFunction.Sum;
			grdOrdersOrg.RootTable.Columns["Qty"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdOrdersOrg.RootTable.Columns["Total"].AggregateFunction = AggregateFunction.Sum;
			grdOrdersOrg.RootTable.Columns["Total"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdOrdersOrg.RootTable.Columns["Unit"].EditType = EditType.NoEdit;
			grdOrdersOrg.RootTable.Columns["Unit"].Width = 50;
			if (isSmallScreen)
			{
				grdOrdersOrg.RootTable.Columns["Sr"].Width = 25;
				grdOrdersOrg.RootTable.Columns["Product Name"].Width = 235;
				grdOrdersOrg.RootTable.Columns["Rate"].Width = 65;
				grdOrdersOrg.RootTable.Columns["Qty"].Width = 45;
				grdOrdersOrg.RootTable.Columns["Total"].Width = 65;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void AdjustWidthForSmallScreen()
	{
		isSmallScreen = true;
		Width = 1007;
		grdOrdersOrg.Width = 455;
		grdOrders.Width = 520;
		checked
		{
			lblOrg.Left -= 35;
			lblLowCost.Left -= 120;
			grdOrders.Left -= 120;
			lblNetTotalNew.Left -= 120;
			txtNetTotalNew.Left -= 120;
			lblSavings.Left -= 120;
			txtSavings.Left -= 120;
			lblSavingPerc.Left -= 120;
			txtSavingPerc.Left -= 120;
			btnLoad.Left -= 200;
		}
	}
}
