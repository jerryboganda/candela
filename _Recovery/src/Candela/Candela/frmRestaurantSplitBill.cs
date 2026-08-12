using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRestaurantSplitBill : Form, IGeneral
{
	private enum EnumGridSaleItemsSplit
	{
		SrNo,
		SaleLineItemID,
		DiscountID,
		SalesPersonId,
		SalesPersonCode,
		SalesPersonName,
		ProductItemID,
		ProductCode,
		ProductName,
		BatchNo,
		ConUnit,
		ConversionFactor,
		UnitRate,
		RRP,
		VAT,
		VatType,
		VatRatio,
		Qty,
		UnitDiscount,
		TotalDiscount,
		Margin,
		MarginPercent,
		Total,
		DeleteButton,
		AvgCost,
		LineItem,
		CustDisc,
		Addtional_Vat_Percent,
		IsLoyaltyClubItem,
		IsOneLoadItem,
		VatFactor,
		PriceIncludeVat,
		DiscountFromTagPrice,
		VatOnRetailPrice,
		PriceForDiscount,
		PriceAfterDiscount,
		VatChargedPerUnit,
		PrintStauts,
		VendorId,
		LoyaltyClubCashDiscount,
		LoyaltyPointPercentage,
		DiscCatagory,
		NestedItemId,
		BarcodeType,
		GrossTotal,
		AdjustmentValue,
		MarketDiscValue,
		VatRate,
		VatValue,
		CustDiscValue,
		Total_WO_Vat,
		Addtional_Vat_value,
		LoyaltyClubCashDiscountNet,
		CouponDisc,
		LoyaltyPointPercentageNet,
		ActualRate,
		ViewAssemblyItemsButton,
		IsCancelled,
		Cancel,
		IsRFIDEnabled,
		HSCode,
		IsPriceChangedWithInIntimationDays,
		Tax_at_Retail_Price,
		NotForDiscount,
		IsRelatedItem,
		MasterSRNo
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ScanCardSecurityTimer")]
	private Timer _ScanCardSecurityTimer;

	[AccessedThroughProperty("ToolTip2")]
	private ToolTip _ToolTip2;

	[AccessedThroughProperty("grdMainSale")]
	private GridEX _grdMainSale;

	[AccessedThroughProperty("grdChildSale")]
	private GridEX _grdChildSale;

	[AccessedThroughProperty("BtnMoveSplitBill")]
	private Button _BtnMoveSplitBill;

	[AccessedThroughProperty("grdAllSplitBIll")]
	private GridEX _grdAllSplitBIll;

	[AccessedThroughProperty("btnFinalSplitBill")]
	private Button _btnFinalSplitBill;

	[AccessedThroughProperty("BtnExitSplitScreen")]
	private Button _BtnExitSplitScreen;

	[AccessedThroughProperty("LblOriginalBill")]
	private Label _LblOriginalBill;

	[AccessedThroughProperty("LblSplitBill")]
	private Label _LblSplitBill;

	[AccessedThroughProperty("LblSplitBillSummary")]
	private Label _LblSplitBillSummary;

	[AccessedThroughProperty("BtnCancelSplitBills")]
	private Button _BtnCancelSplitBills;

	private DataTable AfterSplitDT;

	public DataTable SaleMainDT;

	public DataTable AllSplitBillDT;

	private DataSet AllSplitBillDataSet;

	private string MainSaleflag;

	private int MainSaleRow;

	private string ChildSaleflag;

	private int ChildSaleRow;

	public int SalePkHoldingId;

	internal virtual Timer ScanCardSecurityTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _ScanCardSecurityTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ScanCardSecurityTimer = value;
		}
	}

	internal virtual ToolTip ToolTip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip2 = value;
		}
	}

	internal virtual GridEX grdMainSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdMainSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowLoadEventHandler value2 = grdMainSale_FormattingRow;
			ColumnActionEventHandler value3 = grdMainSale_ColumnButtonClick;
			if (_grdMainSale != null)
			{
				_grdMainSale.FormattingRow -= value2;
				_grdMainSale.LinkClicked -= value3;
			}
			_grdMainSale = value;
			if (_grdMainSale != null)
			{
				_grdMainSale.FormattingRow += value2;
				_grdMainSale.LinkClicked += value3;
			}
		}
	}

	internal virtual GridEX grdChildSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdChildSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowLoadEventHandler value2 = grdChildSale_FormattingRow;
			ColumnActionEventHandler value3 = grdChildSale_ColumnButtonClick;
			if (_grdChildSale != null)
			{
				_grdChildSale.FormattingRow -= value2;
				_grdChildSale.LinkClicked -= value3;
			}
			_grdChildSale = value;
			if (_grdChildSale != null)
			{
				_grdChildSale.FormattingRow += value2;
				_grdChildSale.LinkClicked += value3;
			}
		}
	}

	internal virtual Button BtnMoveSplitBill
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnMoveSplitBill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnMoveSplitBill_Click;
			if (_BtnMoveSplitBill != null)
			{
				_BtnMoveSplitBill.Click -= value2;
			}
			_BtnMoveSplitBill = value;
			if (_BtnMoveSplitBill != null)
			{
				_BtnMoveSplitBill.Click += value2;
			}
		}
	}

	internal virtual GridEX grdAllSplitBIll
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllSplitBIll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowLoadEventHandler value2 = grdAllSplitBIll_FormattingRow;
			if (_grdAllSplitBIll != null)
			{
				_grdAllSplitBIll.FormattingRow -= value2;
			}
			_grdAllSplitBIll = value;
			if (_grdAllSplitBIll != null)
			{
				_grdAllSplitBIll.FormattingRow += value2;
			}
		}
	}

	internal virtual Button btnFinalSplitBill
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFinalSplitBill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFinalSplitBill_Click;
			if (_btnFinalSplitBill != null)
			{
				_btnFinalSplitBill.Click -= value2;
			}
			_btnFinalSplitBill = value;
			if (_btnFinalSplitBill != null)
			{
				_btnFinalSplitBill.Click += value2;
			}
		}
	}

	internal virtual Button BtnExitSplitScreen
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnExitSplitScreen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnExitSplitScreen_Click;
			if (_BtnExitSplitScreen != null)
			{
				_BtnExitSplitScreen.Click -= value2;
			}
			_BtnExitSplitScreen = value;
			if (_BtnExitSplitScreen != null)
			{
				_BtnExitSplitScreen.Click += value2;
			}
		}
	}

	internal virtual Label LblOriginalBill
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblOriginalBill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblOriginalBill = value;
		}
	}

	internal virtual Label LblSplitBill
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblSplitBill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblSplitBill = value;
		}
	}

	internal virtual Label LblSplitBillSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblSplitBillSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblSplitBillSummary = value;
		}
	}

	internal virtual Button BtnCancelSplitBills
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnCancelSplitBills;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnCancelSplitBills_Click;
			if (_BtnCancelSplitBills != null)
			{
				_BtnCancelSplitBills.Click -= value2;
			}
			_BtnCancelSplitBills = value;
			if (_BtnCancelSplitBills != null)
			{
				_BtnCancelSplitBills.Click += value2;
			}
		}
	}

	public frmRestaurantSplitBill()
	{
		base.Load += frmRestaurantSplitBill_Load;
		__ENCAddToList(this);
		AfterSplitDT = new DataTable();
		SaleMainDT = new DataTable();
		AllSplitBillDT = new DataTable();
		AllSplitBillDataSet = new DataSet();
		MainSaleflag = "";
		MainSaleRow = 0;
		ChildSaleflag = "";
		ChildSaleRow = 0;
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
		this.ScanCardSecurityTimer = new System.Windows.Forms.Timer(this.components);
		this.ToolTip2 = new System.Windows.Forms.ToolTip(this.components);
		this.grdMainSale = new Janus.Windows.GridEX.GridEX();
		this.grdChildSale = new Janus.Windows.GridEX.GridEX();
		this.BtnMoveSplitBill = new System.Windows.Forms.Button();
		this.grdAllSplitBIll = new Janus.Windows.GridEX.GridEX();
		this.btnFinalSplitBill = new System.Windows.Forms.Button();
		this.BtnExitSplitScreen = new System.Windows.Forms.Button();
		this.LblOriginalBill = new System.Windows.Forms.Label();
		this.LblSplitBill = new System.Windows.Forms.Label();
		this.LblSplitBillSummary = new System.Windows.Forms.Label();
		this.BtnCancelSplitBills = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.grdMainSale).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdChildSale).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllSplitBIll).BeginInit();
		this.SuspendLayout();
		this.grdMainSale.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdMainSale.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdMainSale.AutomaticSort = false;
		this.grdMainSale.BackColor = System.Drawing.Color.White;
		this.grdMainSale.ColumnAutoResize = true;
		this.grdMainSale.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdMainSale.EmptyRows = true;
		this.grdMainSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdMainSale.GroupByBoxVisible = false;
		this.grdMainSale.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdMainSale;
		System.Drawing.Point location = new System.Drawing.Point(12, 54);
		gridEX.Location = location;
		this.grdMainSale.Name = "grdMainSale";
		this.grdMainSale.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdMainSale;
		System.Drawing.Size size = new System.Drawing.Size(591, 579);
		gridEX2.Size = size;
		this.grdMainSale.TabIndex = 23;
		this.grdMainSale.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdMainSale.TabStop = false;
		this.grdMainSale.Tag = "NotSearchScreen";
		this.grdChildSale.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdChildSale.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdChildSale.AutomaticSort = false;
		this.grdChildSale.BackColor = System.Drawing.Color.White;
		this.grdChildSale.ColumnAutoResize = true;
		this.grdChildSale.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdChildSale.EmptyRows = true;
		this.grdChildSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdChildSale.GroupByBoxVisible = false;
		this.grdChildSale.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdChildSale;
		location = new System.Drawing.Point(622, 54);
		gridEX3.Location = location;
		this.grdChildSale.Name = "grdChildSale";
		this.grdChildSale.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdChildSale;
		size = new System.Drawing.Size(576, 318);
		gridEX4.Size = size;
		this.grdChildSale.TabIndex = 24;
		this.grdChildSale.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdChildSale.TabStop = false;
		this.grdChildSale.Tag = "NotSearchScreen";
		this.BtnMoveSplitBill.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.BtnMoveSplitBill.BackColor = System.Drawing.Color.FromArgb(51, 153, 153);
		this.BtnMoveSplitBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnMoveSplitBill.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button btnMoveSplitBill = this.BtnMoveSplitBill;
		location = new System.Drawing.Point(1107, 375);
		btnMoveSplitBill.Location = location;
		this.BtnMoveSplitBill.Name = "BtnMoveSplitBill";
		System.Windows.Forms.Button btnMoveSplitBill2 = this.BtnMoveSplitBill;
		size = new System.Drawing.Size(91, 50);
		btnMoveSplitBill2.Size = size;
		this.BtnMoveSplitBill.TabIndex = 82;
		this.BtnMoveSplitBill.TabStop = false;
		this.BtnMoveSplitBill.Text = "Next Bill";
		this.BtnMoveSplitBill.UseVisualStyleBackColor = false;
		this.grdAllSplitBIll.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllSplitBIll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllSplitBIll.AutomaticSort = false;
		this.grdAllSplitBIll.BackColor = System.Drawing.Color.White;
		this.grdAllSplitBIll.ColumnAutoResize = true;
		this.grdAllSplitBIll.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllSplitBIll.EmptyRows = true;
		this.grdAllSplitBIll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllSplitBIll.GroupByBoxVisible = false;
		this.grdAllSplitBIll.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAllSplitBIll;
		location = new System.Drawing.Point(622, 431);
		gridEX5.Location = location;
		this.grdAllSplitBIll.Name = "grdAllSplitBIll";
		this.grdAllSplitBIll.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdAllSplitBIll;
		size = new System.Drawing.Size(576, 202);
		gridEX6.Size = size;
		this.grdAllSplitBIll.TabIndex = 83;
		this.grdAllSplitBIll.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllSplitBIll.TabStop = false;
		this.grdAllSplitBIll.Tag = "NotSearchScreen";
		this.btnFinalSplitBill.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnFinalSplitBill.BackColor = System.Drawing.Color.ForestGreen;
		this.btnFinalSplitBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFinalSplitBill.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button = this.btnFinalSplitBill;
		location = new System.Drawing.Point(1015, 639);
		button.Location = location;
		this.btnFinalSplitBill.Name = "btnFinalSplitBill";
		System.Windows.Forms.Button button2 = this.btnFinalSplitBill;
		size = new System.Drawing.Size(183, 50);
		button2.Size = size;
		this.btnFinalSplitBill.TabIndex = 84;
		this.btnFinalSplitBill.TabStop = false;
		this.btnFinalSplitBill.Text = "Save Split Bills";
		this.btnFinalSplitBill.UseVisualStyleBackColor = false;
		this.BtnExitSplitScreen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.BtnExitSplitScreen.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.BtnExitSplitScreen.BackColor = System.Drawing.Color.Silver;
		this.BtnExitSplitScreen.FlatAppearance.BorderSize = 0;
		this.BtnExitSplitScreen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button btnExitSplitScreen = this.BtnExitSplitScreen;
		location = new System.Drawing.Point(1165, 3);
		btnExitSplitScreen.Location = location;
		this.BtnExitSplitScreen.Name = "BtnExitSplitScreen";
		System.Windows.Forms.Button btnExitSplitScreen2 = this.BtnExitSplitScreen;
		size = new System.Drawing.Size(45, 45);
		btnExitSplitScreen2.Size = size;
		this.BtnExitSplitScreen.TabIndex = 86;
		this.BtnExitSplitScreen.UseVisualStyleBackColor = false;
		this.LblOriginalBill.AutoSize = true;
		this.LblOriginalBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lblOriginalBill = this.LblOriginalBill;
		location = new System.Drawing.Point(12, 31);
		lblOriginalBill.Location = location;
		this.LblOriginalBill.Name = "LblOriginalBill";
		System.Windows.Forms.Label lblOriginalBill2 = this.LblOriginalBill;
		size = new System.Drawing.Size(86, 20);
		lblOriginalBill2.Size = size;
		this.LblOriginalBill.TabIndex = 87;
		this.LblOriginalBill.Text = "Original Bill";
		this.LblSplitBill.AutoSize = true;
		this.LblSplitBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lblSplitBill = this.LblSplitBill;
		location = new System.Drawing.Point(626, 32);
		lblSplitBill.Location = location;
		this.LblSplitBill.Name = "LblSplitBill";
		System.Windows.Forms.Label lblSplitBill2 = this.LblSplitBill;
		size = new System.Drawing.Size(64, 20);
		lblSplitBill2.Size = size;
		this.LblSplitBill.TabIndex = 88;
		this.LblSplitBill.Text = "Split Bill";
		this.LblSplitBillSummary.AutoSize = true;
		this.LblSplitBillSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lblSplitBillSummary = this.LblSplitBillSummary;
		location = new System.Drawing.Point(625, 410);
		lblSplitBillSummary.Location = location;
		this.LblSplitBillSummary.Name = "LblSplitBillSummary";
		System.Windows.Forms.Label lblSplitBillSummary2 = this.LblSplitBillSummary;
		size = new System.Drawing.Size(135, 20);
		lblSplitBillSummary2.Size = size;
		this.LblSplitBillSummary.TabIndex = 89;
		this.LblSplitBillSummary.Text = "Split Bill Summary";
		this.BtnCancelSplitBills.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.BtnCancelSplitBills.BackColor = System.Drawing.Color.FromArgb(50, 152, 214);
		this.BtnCancelSplitBills.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnCancelSplitBills.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button btnCancelSplitBills = this.BtnCancelSplitBills;
		location = new System.Drawing.Point(918, 639);
		btnCancelSplitBills.Location = location;
		this.BtnCancelSplitBills.Name = "BtnCancelSplitBills";
		System.Windows.Forms.Button btnCancelSplitBills2 = this.BtnCancelSplitBills;
		size = new System.Drawing.Size(91, 50);
		btnCancelSplitBills2.Size = size;
		this.BtnCancelSplitBills.TabIndex = 90;
		this.BtnCancelSplitBills.TabStop = false;
		this.BtnCancelSplitBills.Text = "Cancel";
		this.BtnCancelSplitBills.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(201, 226, 215);
		size = new System.Drawing.Size(1210, 745);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.BtnCancelSplitBills);
		this.Controls.Add(this.LblSplitBillSummary);
		this.Controls.Add(this.LblSplitBill);
		this.Controls.Add(this.LblOriginalBill);
		this.Controls.Add(this.BtnExitSplitScreen);
		this.Controls.Add(this.btnFinalSplitBill);
		this.Controls.Add(this.grdAllSplitBIll);
		this.Controls.Add(this.BtnMoveSplitBill);
		this.Controls.Add(this.grdChildSale);
		this.Controls.Add(this.grdMainSale);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(349, 324);
		this.MinimumSize = size;
		this.Name = "frmRestaurantSplitBill";
		this.ShowIcon = false;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Split Bill";
		((System.ComponentModel.ISupportInitialize)this.grdMainSale).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdChildSale).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllSplitBIll).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmRestaurantSplitBill_Load(object sender, EventArgs e)
	{
		BtnExitSplitScreen.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit.jpg");
		GenerateAllSplitBillTable();
		AllSplitBillDataSet = new DataSet();
		checked
		{
			int num = SaleMainDT.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				SaleMainDT.Rows[num2]["sr#"] = (num2 + 1).ToString();
				num2++;
			}
			MainSaleflag = "";
			SaleMainDT.TableName = "SplitSaleItem";
			grdMainSale.DataSource = SaleMainDT;
			grdMainSale.RetrieveStructure();
			ApplyGridSettings();
			AfterSplitDT = SaleMainDT.Copy();
			DataColumn dataColumn = new DataColumn("MasterSrNO", typeof(string));
			dataColumn.DefaultValue = "1";
			AfterSplitDT.Columns.Add(dataColumn);
			AfterSplitDT.Clear();
			grdChildSale.DataSource = AfterSplitDT;
			grdChildSale.RetrieveStructure();
			ApplyGridSettingsForSplit();
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			foreach (GridEXColumn column in grdMainSale.RootTable.Columns)
			{
				column.Visible = false;
			}
			grdMainSale.RootTable.Columns[0].Visible = true;
			grdMainSale.RootTable.Columns[7].Visible = true;
			grdMainSale.RootTable.Columns[8].Visible = true;
			grdMainSale.RootTable.Columns[12].Visible = true;
			grdMainSale.RootTable.Columns[17].Visible = true;
			grdMainSale.RootTable.Columns[22].Visible = true;
			grdMainSale.RootTable.Columns[23].Visible = true;
			grdMainSale.RootTable.Columns[7].Caption = "Code";
			grdMainSale.RootTable.Columns[8].Caption = "Name";
			grdMainSale.EmptyRows = false;
			grdMainSale.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
			grdMainSale.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[20].AutoSize();
			grdMainSale.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[21].AutoSize();
			grdMainSale.RootTable.Columns[0].FormatString = "";
			grdMainSale.RootTable.Columns[1].FormatString = "";
			grdMainSale.RootTable.Columns[2].FormatString = "";
			grdMainSale.RootTable.Columns[6].FormatString = "";
			grdMainSale.RootTable.Columns[7].FormatString = "";
			grdMainSale.RootTable.Columns[8].FormatString = "";
			grdMainSale.RootTable.Columns[9].FormatString = "";
			grdMainSale.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "#########." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdMainSale.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[47].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[26].FormatString = "###,###,##0." + new string('0', 4);
			grdMainSale.RootTable.Columns[45].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[46].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[47].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[48].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[23].FormatString = "";
			grdMainSale.RootTable.Columns[56].FormatString = "";
			grdMainSale.RootTable.Columns[0].Selectable = false;
			grdMainSale.RootTable.Columns[9].MaxLength = 25;
			grdMainSale.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[56].TextAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[4].ColumnType = ColumnType.Link;
			grdMainSale.RootTable.Columns[23].ColumnType = ColumnType.Link;
			grdMainSale.RootTable.Columns[56].ColumnType = ColumnType.Link;
			grdMainSale.RootTable.Columns[10].ColumnType = ColumnType.Link;
			grdMainSale.RootTable.Columns[39].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[40].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdMainSale.RootTable.Columns[18].Caption = "U.Dist";
			grdMainSale.RootTable.Columns[19].Caption = "T.Dist";
			grdMainSale.RootTable.Columns[4].Caption = "SP Code";
			grdMainSale.RootTable.Columns[8].Width = 120;
			grdMainSale.RootTable.Columns[18].Selectable = true;
			grdMainSale.RootTable.Columns[0].Width = 30;
			grdMainSale.RootTable.Columns[18].MaxLength = 12;
			grdMainSale.RootTable.Columns[12].MaxLength = 12;
			grdMainSale.RootTable.Columns[17].MaxLength = 8;
			grdMainSale.RootTable.Columns[17].Width = 45;
			grdMainSale.RootTable.Columns[12].Width = 60;
			grdMainSale.RootTable.Columns[7].Width = 90;
			grdMainSale.RootTable.Columns[22].Width = 80;
			grdMainSale.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[1].Selectable = false;
			grdMainSale.RootTable.Columns[2].Selectable = false;
			grdMainSale.RootTable.Columns[6].Selectable = false;
			grdMainSale.RootTable.Columns[7].Selectable = false;
			grdMainSale.RootTable.Columns[8].Selectable = false;
			grdMainSale.RootTable.Columns[14].Selectable = false;
			grdMainSale.RootTable.Columns[17].Selectable = false;
			if (!ModUtlVariables.gObjUserInfo.AllowPOSPriceEditing)
			{
				grdMainSale.RootTable.Columns[12].CellStyle.BackColor = Color.White;
				grdMainSale.RootTable.Columns[12].Selectable = false;
			}
			else
			{
				grdMainSale.RootTable.Columns[12].Selectable = true;
			}
			grdMainSale.RootTable.Columns[19].Selectable = false;
			grdMainSale.RootTable.Columns[22].Selectable = false;
			grdMainSale.AllowRemoveColumns = InheritableBoolean.False;
			grdMainSale.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdMainSale.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
			grdMainSale.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
			grdMainSale.RootTable.Columns[48].AggregateFunction = AggregateFunction.Sum;
			grdMainSale.EnterKeyBehavior = EnterKeyBehavior.NextCell;
			grdMainSale.AllowDelete = InheritableBoolean.True;
			grdMainSale.RootTable.Columns[58].FormatString = "";
			grdMainSale.RootTable.Columns[58].TextAlignment = TextAlignment.Far;
			grdMainSale.RootTable.Columns[58].ColumnType = ColumnType.Link;
			grdMainSale.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdMainSale", grdMainSale);
			try
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("SaleGridColSettings");
				if (systemConfigurationValue.Length > 0)
				{
					string[] array = systemConfigurationValue.Split(',');
					string[] array2 = array;
					foreach (string text in array2)
					{
						string[] array3 = text.Split('|');
						grdMainSale.RootTable.Columns[array3[0].ToString()].Width = Conversions.ToInteger(array3[1].ToString());
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			DataTable dataTable = (DataTable)grdMainSale.DataSource;
			if (dataTable != null)
			{
				dataTable.Columns[22].Expression = "([Rate]*[Qty])-[Discount]";
				dataTable.Columns[22].Expression = " Convert((([Rate]*[Qty])-[Discount]) *100 , 'System.Int32') / 100";
				dataTable.Columns[19].Expression = "[Unit Discount]*[Qty]";
				if (global::Utility.Utility.blnIsLoyaltyClubOn && dataTable != null)
				{
					dataTable.Columns[52].Expression = "([Qty]*[LoyaltyCashDiscount]) ";
					dataTable.Columns[54].Expression = "([Qty]* [LoyaltyPointPercentage])";
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType"), "1", TextCompare: false) == 0)
				{
					dataTable.Columns[49].Expression = "([Qty]*[Customer Disc]) ";
				}
			}
			string text2 = "";
			grdMainSale.RootTable.Columns[23].Image = Image.FromFile(Application.StartupPath + "\\Images\\Move_right.png");
			grdMainSale.RootTable.Columns[23].Caption = "Move";
			grdMainSale.RootTable.Columns[23].ButtonText = string.Empty;
			grdMainSale.RootTable.Columns[23].Width = 50;
			grdMainSale.RootTable.Columns[23].TextAlignment = TextAlignment.Center;
			grdMainSale.TotalRow = InheritableBoolean.True;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdMainSale", grdMainSale);
			grdMainSale.RootTable.RowHeight = 40;
			grdMainSale.HeaderFormatStyle.FontSize = 13f;
			grdMainSale.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdMainSale.ScrollBarWidth = 30;
			if (true)
			{
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdMainSale.RootTable.Columns[37], ConditionOperator.Equal, true);
				gridEXFormatCondition.FormatStyle.BackColor = Color.LightGray;
				gridEXFormatCondition.PreviewRowFormatStyle.BackColor = Color.LightGray;
				grdMainSale.RootTable.FormatConditions.Add(gridEXFormatCondition);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyGridSettingsForSplit(string Condition = "")
	{
		try
		{
			foreach (GridEXColumn column in grdChildSale.RootTable.Columns)
			{
				column.Visible = false;
			}
			grdChildSale.RootTable.Columns[0].Visible = true;
			grdChildSale.RootTable.Columns[7].Visible = true;
			grdChildSale.RootTable.Columns[8].Visible = true;
			grdChildSale.RootTable.Columns[12].Visible = true;
			grdChildSale.RootTable.Columns[17].Visible = true;
			grdChildSale.RootTable.Columns[22].Visible = true;
			grdChildSale.RootTable.Columns[23].Visible = true;
			grdChildSale.RootTable.Columns[7].Caption = "Code";
			grdChildSale.RootTable.Columns[8].Caption = "Name";
			grdChildSale.EmptyRows = false;
			try
			{
				grdChildSale.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
				grdChildSale.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdChildSale.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdChildSale.RootTable.Columns[20].AutoSize();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			try
			{
				grdChildSale.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdChildSale.RootTable.Columns[21].AutoSize();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			grdChildSale.RootTable.Columns[0].FormatString = "";
			grdChildSale.RootTable.Columns[1].FormatString = "";
			grdChildSale.RootTable.Columns[2].FormatString = "";
			grdChildSale.RootTable.Columns[6].FormatString = "";
			grdChildSale.RootTable.Columns[7].FormatString = "";
			grdChildSale.RootTable.Columns[8].FormatString = "";
			grdChildSale.RootTable.Columns[9].FormatString = "";
			grdChildSale.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "#########." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdChildSale.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[47].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[26].FormatString = "###,###,##0." + new string('0', 4);
			grdChildSale.RootTable.Columns[45].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[46].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[47].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[48].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[23].FormatString = "";
			grdChildSale.RootTable.Columns[56].FormatString = "";
			grdChildSale.RootTable.Columns[0].Selectable = false;
			grdChildSale.RootTable.Columns[9].MaxLength = 25;
			grdChildSale.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[56].TextAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[4].ColumnType = ColumnType.Link;
			grdChildSale.RootTable.Columns[23].ColumnType = ColumnType.Link;
			grdChildSale.RootTable.Columns[56].ColumnType = ColumnType.Link;
			grdChildSale.RootTable.Columns[10].ColumnType = ColumnType.Link;
			grdChildSale.RootTable.Columns[39].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdChildSale.RootTable.Columns[40].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			if (ModUtlVariables.gObjUserInfo.AllowPOSDiscountEditing)
			{
				grdChildSale.RootTable.Columns[18].Caption = "U.Dist";
				grdChildSale.RootTable.Columns[19].Caption = "T.Dist";
				grdChildSale.RootTable.Columns[4].Caption = "SP Code";
				grdChildSale.RootTable.Columns[0].Width = 30;
				grdChildSale.RootTable.Columns[8].Width = 120;
			}
			else
			{
				grdChildSale.RootTable.Columns[0].Width = 50;
				grdChildSale.RootTable.Columns[18].Selectable = false;
			}
			grdChildSale.RootTable.Columns[18].MaxLength = 12;
			grdChildSale.RootTable.Columns[12].MaxLength = 12;
			grdChildSale.RootTable.Columns[17].MaxLength = 8;
			grdChildSale.RootTable.Columns[17].Width = 45;
			grdChildSale.RootTable.Columns[12].Width = 60;
			grdChildSale.RootTable.Columns[7].Width = 90;
			grdChildSale.RootTable.Columns[8].Width = 135;
			grdChildSale.RootTable.Columns[22].Width = 80;
			grdChildSale.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
			grdChildSale.RootTable.Columns[1].Selectable = false;
			grdChildSale.RootTable.Columns[2].Selectable = false;
			grdChildSale.RootTable.Columns[6].Selectable = false;
			grdChildSale.RootTable.Columns[7].Selectable = false;
			grdChildSale.RootTable.Columns[8].Selectable = false;
			grdChildSale.RootTable.Columns[14].Selectable = false;
			grdChildSale.RootTable.Columns[17].Selectable = false;
			if (!ModUtlVariables.gObjUserInfo.AllowPOSPriceEditing)
			{
				grdChildSale.RootTable.Columns[12].CellStyle.BackColor = Color.White;
				grdChildSale.RootTable.Columns[12].Selectable = false;
			}
			else
			{
				grdChildSale.RootTable.Columns[12].Selectable = true;
			}
			grdChildSale.RootTable.Columns[19].Selectable = false;
			grdChildSale.RootTable.Columns[22].Selectable = false;
			grdChildSale.AllowRemoveColumns = InheritableBoolean.False;
			grdChildSale.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdChildSale.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
			grdChildSale.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
			grdChildSale.RootTable.Columns[48].AggregateFunction = AggregateFunction.Sum;
			grdChildSale.EnterKeyBehavior = EnterKeyBehavior.NextCell;
			grdChildSale.AllowDelete = InheritableBoolean.True;
			grdChildSale.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdChildSale", grdChildSale);
			try
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("SaleGridColSettings");
				if (systemConfigurationValue.Length > 0)
				{
					string[] array = systemConfigurationValue.Split(',');
					string[] array2 = array;
					foreach (string text in array2)
					{
						string[] array3 = text.Split('|');
						grdChildSale.RootTable.Columns[array3[0].ToString()].Width = Conversions.ToInteger(array3[1].ToString());
					}
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ProjectData.ClearProjectError();
			}
			DataTable dataTable = (DataTable)grdChildSale.DataSource;
			int num = 22;
			if (dataTable != null)
			{
				dataTable.Columns[22].Expression = "([Rate]*[Qty])-[Discount]";
				dataTable.Columns[22].Expression = " Convert((([Rate]*[Qty])-[Discount]) *100 , 'System.Int32') / 100";
				dataTable.Columns[19].Expression = "[Unit Discount]*[Qty]";
				if (global::Utility.Utility.blnIsLoyaltyClubOn && dataTable != null)
				{
					dataTable.Columns[52].Expression = "([Qty]*[LoyaltyCashDiscount]) ";
					dataTable.Columns[54].Expression = "([Qty]* [LoyaltyPointPercentage])";
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CustomerDiscType"), "1", TextCompare: false) == 0)
				{
					dataTable.Columns[49].Expression = "([Qty]*[Customer Disc]) ";
				}
			}
			string text2 = "";
			grdChildSale.RootTable.Columns[23].Image = Image.FromFile(Application.StartupPath + "\\Images\\Move_Left.png");
			grdChildSale.RootTable.Columns[23].Caption = "Move";
			grdChildSale.RootTable.Columns[23].ButtonText = string.Empty;
			grdChildSale.RootTable.Columns[23].Width = 55;
			grdChildSale.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
			grdChildSale.TotalRow = InheritableBoolean.True;
			grdChildSale.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdChildSale.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdChildSale", grdChildSale);
			grdChildSale.RootTable.RowHeight = 40;
			grdChildSale.HeaderFormatStyle.FontSize = 13f;
			grdChildSale.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdChildSale.ScrollBarWidth = 30;
			if (true)
			{
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdChildSale.RootTable.Columns[37], ConditionOperator.Equal, true);
				gridEXFormatCondition.FormatStyle.BackColor = Color.LightGray;
				gridEXFormatCondition.PreviewRowFormatStyle.BackColor = Color.LightGray;
				grdChildSale.RootTable.FormatConditions.Add(gridEXFormatCondition);
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw ex8;
		}
	}

	public void ApplyGridSettingsForAllSplit(string Condition = "")
	{
		try
		{
			grdAllSplitBIll.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllSplitBIll", grdAllSplitBIll);
			grdAllSplitBIll.RootTable.RowHeight = 40;
			grdAllSplitBIll.HeaderFormatStyle.FontSize = 13f;
			grdAllSplitBIll.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
			grdAllSplitBIll.ScrollBarWidth = 30;
			grdAllSplitBIll.RootTable.Columns[0].Caption = "Bill Count";
			grdAllSplitBIll.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllSplitBIll.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllSplitBIll.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllSplitBIll.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllSplitBIll.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllSplitBIll.TotalRow = InheritableBoolean.True;
			grdAllSplitBIll.RootTable.Columns[1].AggregateFunction = AggregateFunction.Sum;
			grdAllSplitBIll.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdMainSale_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		checked
		{
			try
			{
				if (grdMainSale.RowCount == 0)
				{
					return;
				}
				if (Operators.CompareString(MainSaleflag, "True", TextCompare: false) == 0)
				{
					grdMainSale.Row = MainSaleRow + 1;
				}
				MainSaleRow = grdMainSale.Row;
				if (grdMainSale.GetRow().RowType != RowType.Record)
				{
					MainSaleflag = "";
					MainSaleRow = 0;
					return;
				}
				if (Operators.ConditionalCompareObjectEqual(grdMainSale.GetRow().Cells[17].Value, 0, TextCompare: false))
				{
					MainSaleflag = "";
					MainSaleRow = 0;
					return;
				}
				if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareString(MainSaleflag, "True", TextCompare: false) == 0, Operators.CompareObjectEqual(grdMainSale.GetRow().Cells[64].Value, "False", TextCompare: false))))
				{
					MainSaleflag = "";
					MainSaleRow = 0;
					return;
				}
				if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareString(MainSaleflag, "", TextCompare: false) == 0, Operators.CompareObjectEqual(grdMainSale.GetRow().Cells[64].Value, "True", TextCompare: false))))
				{
					MainSaleflag = "";
					MainSaleRow = 0;
					ModUtlGlobalFunctions.ShowInformationMessage("Load Parent Item");
					return;
				}
				object objectValue = RuntimeHelpers.GetObjectValue(grdMainSale.GetRow().Cells[17].Value);
				if (Operators.ConditionalCompareObjectGreater(objectValue, 1, TextCompare: false))
				{
					grdMainSale.GetRow().Cells[17].Value = 1;
					grdMainSale.UpdateData();
				}
				MainSaleflag = "False";
				int num = 0;
				if (grdMainSale.RowCount > 0)
				{
					num = grdMainSale.Row;
				}
				GridEXRow row = grdMainSale.GetRow();
				DataRow dataRow = AfterSplitDT.NewRow();
				foreach (GridEXCell item in (IEnumerable)row.Cells)
				{
					dataRow[item.Column.Key] = RuntimeHelpers.GetObjectValue(item.Value);
				}
				dataRow["MasterSrNO"] = RuntimeHelpers.GetObjectValue(grdMainSale.GetRow().Cells[0].Value);
				AfterSplitDT.Rows.Add(dataRow);
				grdChildSale.DataSource = AfterSplitDT;
				grdChildSale.RetrieveStructure();
				ApplyGridSettingsForSplit();
				grdMainSale.GetRow().Cells[17].Value = Operators.SubtractObject(objectValue, 1);
				grdMainSale.UpdateData();
				int num2 = (int)Math.Round(Conversion.Val(row.Cells[grdMainSale.RootTable.Columns[0]].Text));
				int num3 = (int)Math.Round(Conversion.Val(row.Cells[grdMainSale.RootTable.Columns[5]].Text));
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				string text = "";
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				try
				{
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					sqlTransaction.Rollback();
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
				}
				finally
				{
					sqlConnection.Close();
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
	}

	private void grdChildSale_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (grdChildSale.RowCount == 0)
			{
				return;
			}
			if (Operators.CompareString(ChildSaleflag, "True", TextCompare: false) == 0)
			{
				grdChildSale.Row = ChildSaleRow;
			}
			ChildSaleRow = grdChildSale.Row;
			if (grdChildSale.GetRow().RowType != RowType.Record)
			{
				ChildSaleflag = "";
				ChildSaleRow = 0;
				return;
			}
			if (Operators.ConditionalCompareObjectEqual(grdChildSale.GetRow().Cells[17].Value, 0, TextCompare: false))
			{
				ChildSaleflag = "";
				ChildSaleRow = 0;
				return;
			}
			if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareString(ChildSaleflag, "True", TextCompare: false) == 0, Operators.CompareObjectEqual(grdChildSale.GetRow().Cells[64].Value, "False", TextCompare: false))))
			{
				ChildSaleflag = "";
				ChildSaleRow = 0;
				return;
			}
			if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareString(ChildSaleflag, "", TextCompare: false) == 0, Operators.CompareObjectEqual(grdChildSale.GetRow().Cells[64].Value, "True", TextCompare: false))))
			{
				ChildSaleflag = "";
				ChildSaleRow = 0;
				ModUtlGlobalFunctions.ShowInformationMessage("Move Parent Item");
				return;
			}
			ChildSaleflag = "False";
			int num = 0;
			if (grdChildSale.RowCount > 0)
			{
				num = grdChildSale.Row;
			}
			GridEXRow row = grdChildSale.GetRow();
			int rowPosition = checked((int)Math.Round(Conversion.Val(row.Cells[grdChildSale.RootTable.Columns[65]].Text) - 1.0));
			grdMainSale.GetRow(rowPosition).BeginEdit();
			grdMainSale.GetRow(rowPosition).Cells[17].Value = Operators.AddObject(grdMainSale.GetRow(rowPosition).Cells[17].Value, 1);
			grdMainSale.GetRow(rowPosition).EndEdit();
			if (Operators.ConditionalCompareObjectEqual(Operators.SubtractObject(grdChildSale.GetRow().Cells[17].Value, 1), 0, TextCompare: false))
			{
				grdChildSale.Delete();
				grdChildSale.Update();
				grdChildSale.Refetch();
			}
			else
			{
				grdChildSale.GetRow().Cells[17].Value = Operators.SubtractObject(grdChildSale.GetRow().Cells[17].Value, 1);
				grdChildSale.UpdateData();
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

	private void grdChildSale_FormattingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[22].Text = Strings.Format(Conversion.Val(e.Row.Cells[22].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[17].Text = Strings.Format(Conversion.Val(e.Row.Cells[17].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				e.Row.Cells[19].Text = Strings.Format(Conversion.Val(e.Row.Cells[19].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else if (e.Row.RowType == RowType.Record)
			{
				e.Row.Cells[22].Text = Strings.Format(Conversion.Val(e.Row.Cells[22].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[0].Text = Conversions.ToString(checked(e.Row.RowIndex + 1));
				e.Row.Cells[23].Text = string.Empty;
			}
			if (Operators.CompareString(ChildSaleflag, "False", TextCompare: false) == 0)
			{
				ChildSaleflag = "True";
				grdChildSale_ColumnButtonClick(RuntimeHelpers.GetObjectValue(sender), null);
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

	private void grdMainSale_FormattingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[22].Text = Strings.Format(Conversion.Val(e.Row.Cells[22].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[17].Text = Strings.Format(Conversion.Val(e.Row.Cells[17].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				e.Row.Cells[19].Text = Strings.Format(Conversion.Val(e.Row.Cells[19].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else if (e.Row.RowType == RowType.Record)
			{
				e.Row.Cells[22].Text = Strings.Format(Conversion.Val(e.Row.Cells[22].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				e.Row.Cells[0].Text = Conversions.ToString(checked(e.Row.RowIndex + 1));
				e.Row.Cells[23].Text = string.Empty;
			}
			if (Operators.CompareString(MainSaleflag, "False", TextCompare: false) == 0)
			{
				MainSaleflag = "True";
				grdMainSale_ColumnButtonClick(RuntimeHelpers.GetObjectValue(sender), null);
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

	private void grdAllSplitBIll_FormattingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				e.Row.Cells[1].Text = Strings.Format(Conversion.Val(e.Row.Cells[1].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
				e.Row.Cells[2].Text = Strings.Format(Conversion.Val(e.Row.Cells[2].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			}
			else if (e.Row.RowType == RowType.Record)
			{
				e.Row.Cells[1].Text = Strings.Format(Conversion.Val(e.Row.Cells[1].Text.Replace(",", "")), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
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

	public void SetButtonImages()
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void BtnMoveSplitBill_Click(object sender, EventArgs e)
	{
		try
		{
			if (AfterSplitDT.Rows.Count != 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = AfterSplitDT.Copy();
				dataTable.TableName = "Table" + AllSplitBillDataSet.Tables.Count;
				AllSplitBillDataSet.Tables.Add(dataTable);
				dataTable = new DataTable();
				DataRow dataRow = AllSplitBillDT.NewRow();
				dataRow["SrNO"] = AllSplitBillDataSet.Tables.Count;
				dataRow["Qty"] = grdChildSale.GetTotalRow().Cells[17].Text;
				dataRow["TotalAmt"] = grdChildSale.GetTotalRow().Cells[22].Text;
				AllSplitBillDT.Rows.Add(dataRow);
				grdAllSplitBIll.DataSource = AllSplitBillDT;
				grdAllSplitBIll.RetrieveStructure();
				AfterSplitDT.Clear();
				grdChildSale.DataSource = AfterSplitDT;
				ApplyGridSettingsForAllSplit();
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

	public void GenerateAllSplitBillTable(string Condition = "")
	{
		AllSplitBillDT = new DataTable();
		DataColumn dataColumn = new DataColumn("SrNO", typeof(int));
		dataColumn.DefaultValue = 1;
		AllSplitBillDT.Columns.Add(dataColumn);
		DataColumn dataColumn2 = new DataColumn("Qty", typeof(double));
		dataColumn2.DefaultValue = 1;
		AllSplitBillDT.Columns.Add(dataColumn2);
		DataColumn dataColumn3 = new DataColumn("TotalAmt", typeof(double));
		dataColumn3.DefaultValue = 0;
		AllSplitBillDT.Columns.Add(dataColumn3);
		grdAllSplitBIll.DataSource = AllSplitBillDT;
		grdAllSplitBIll.RetrieveStructure();
		ApplyGridSettingsForAllSplit();
	}

	private void btnFinalSplitBill_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (AllSplitBillDataSet.Tables.Count == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please add split bills");
					return;
				}
				if (AllSplitBillDataSet.Tables.Count == 1)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please add atleast 2 split bills");
					return;
				}
				if (Operators.ConditionalCompareObjectNotEqual(grdMainSale.GetTotalRow().Cells[17].Value, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Split all the products of original bill");
					return;
				}
				object left = MyProject.Forms.frmSaleAndReturn.txtResturentTable.Text.ToString();
				int num = AllSplitBillDataSet.Tables.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataTable dataTable = AllSplitBillDataSet.Tables[num2];
					DataTable splitBillDT = AllSplitBillDataSet.Tables["Table" + num2];
					MyProject.Forms.frmSaleAndReturn.SplitBillDT = splitBillDT;
					MyProject.Forms.frmSaleAndReturn.IsSplitBill = true;
					MyProject.Forms.frmSaleAndReturn.txtResturentTable.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(left, "-"), Convert.ToChar(num2 + 65).ToString()));
					MyProject.Forms.frmSaleAndReturn.FillModel("For Holding");
					SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
					MyProject.Forms.frmSaleAndReturn.mobjModel.MarketingDiscount = MyProject.Forms.frmSaleAndReturn.mobjModel.MarketingDiscount / (double)AllSplitBillDataSet.Tables.Count;
					MyProject.Forms.frmSaleAndReturn.mobjModel.AdjustmentAmount = MyProject.Forms.frmSaleAndReturn.mobjModel.AdjustmentAmount / (double)AllSplitBillDataSet.Tables.Count;
					MyProject.Forms.frmSaleAndReturn.mobjModel.CustomerDiscount = MyProject.Forms.frmSaleAndReturn.mobjModel.CustomerDiscount / (double)AllSplitBillDataSet.Tables.Count;
					MyProject.Forms.frmSaleAndReturn.mobjModel.VATAmount = MyProject.Forms.frmSaleAndReturn.mobjModel.VATAmount / (double)AllSplitBillDataSet.Tables.Count;
					saleAndReturnDAL.AddToHold(MyProject.Forms.frmSaleAndReturn.mobjModel, global::Utility.Utility.EnumActions.Save);
					num2++;
				}
				MyProject.Forms.frmSaleAndReturn.IsMultiPayment = false;
				MyProject.Forms.frmSaleAndReturn.btnResturentPaymentTouch.PerformClick();
				MyProject.Forms.frmSaleAndReturn.IsSplitBill = false;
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
	}

	private void BtnExitSplitScreen_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BtnCancelSplitBills_Click(object sender, EventArgs e)
	{
		try
		{
			grdMainSale.DataSource = null;
			grdMainSale.RetrieveStructure();
			grdChildSale.DataSource = null;
			grdChildSale.RetrieveStructure();
			SaleMainDT = MyProject.Forms.frmSaleAndReturn.mobjDTSaleItems.Copy();
			frmRestaurantSplitBill_Load(this, null);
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
