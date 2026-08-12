using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPODetailPopup : Form, IGeneral
{
	private enum EnumDtlGridPO
	{
		PODetailID,
		ProductItemID,
		ProductCode,
		ProductName,
		UOM,
		InvOnHand,
		CurrentUnitRate,
		Size,
		Color,
		UnitRate,
		SalesTax,
		TotalSalesTax,
		TotalDiscount,
		ProductNRate,
		ProductUnit,
		Inventorylevel,
		StoreInventory,
		POInTransitQty,
		StrInTransitQty,
		ProductPrice,
		MarginPercent,
		OrderQty,
		Amount,
		Sampling,
		Scheme,
		FOC,
		TotalQty,
		CostPrice,
		UnitQty,
		Comments,
		Manufacturer,
		PurchaseFactor,
		SupplierCode,
		SupplierID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("grpBoxMain")]
	private GroupBox _grpBoxMain;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chkboxShowInvAndRate")]
	private CheckBox _chkboxShowInvAndRate;

	public int _POID;

	public int _ShopID;

	public string _UserType;

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecords = value;
		}
	}

	internal virtual GroupBox grpBoxMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxMain = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
		}
	}

	internal virtual CheckBox chkboxShowInvAndRate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkboxShowInvAndRate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox1_CheckedChanged;
			if (_chkboxShowInvAndRate != null)
			{
				_chkboxShowInvAndRate.CheckedChanged -= value2;
			}
			_chkboxShowInvAndRate = value;
			if (_chkboxShowInvAndRate != null)
			{
				_chkboxShowInvAndRate.CheckedChanged += value2;
			}
		}
	}

	public int POID
	{
		get
		{
			return _POID;
		}
		set
		{
			_POID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public string UserType
	{
		get
		{
			return _UserType;
		}
		set
		{
			_UserType = value;
		}
	}

	public frmPODetailPopup()
	{
		base.Load += frmPODetailPopup_Load;
		base.KeyDown += frmPODetailPopup_KeyDown;
		__ENCAddToList(this);
		_POID = 0;
		_ShopID = 0;
		_UserType = Conversions.ToString(0);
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
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.grpBoxMain = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkboxShowInvAndRate = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpBoxMain.SuspendLayout();
		this.SuspendLayout();
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		System.Drawing.Point location = new System.Drawing.Point(7, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		System.Drawing.Size size = new System.Drawing.Size(785, 456);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grpBoxMain.Controls.Add(this.chkboxShowInvAndRate);
		this.grpBoxMain.Controls.Add(this.UiCtrlGridBar1);
		this.grpBoxMain.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.grpBoxMain;
		location = new System.Drawing.Point(2, 2);
		groupBox.Location = location;
		this.grpBoxMain.Name = "grpBoxMain";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBoxMain;
		size = new System.Drawing.Size(798, 503);
		groupBox2.Size = size;
		this.grpBoxMain.TabIndex = 6;
		this.grpBoxMain.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(173, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(619, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 12;
		this.UiCtrlGridBar1.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkboxShowInvAndRate;
		location = new System.Drawing.Point(10, 10);
		checkBox.Location = location;
		this.chkboxShowInvAndRate.Name = "chkboxShowInvAndRate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkboxShowInvAndRate;
		size = new System.Drawing.Size(147, 25);
		checkBox2.Size = size;
		this.chkboxShowInvAndRate.TabIndex = 13;
		this.chkboxShowInvAndRate.Text = "Show Inventory and Rate";
		this.chkboxShowInvAndRate.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(803, 507);
		this.ClientSize = size;
		this.Controls.Add(this.grpBoxMain);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(819, 545);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(819, 545);
		this.MinimumSize = size;
		this.Name = "frmPODetailPopup";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "PO Detail";
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpBoxMain.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
				grdAllRecords.RootTable.Columns[1].FormatString = "";
				grdAllRecords.RootTable.Columns[14].FormatString = "";
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[12].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[9].Caption = "Pack Rate";
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].Visible = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				grdAllRecords.RootTable.Columns[25].Visible = Conversions.ToBoolean(Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Is_Show_Foc").ToUpper(), "TRUE", TextCompare: false) == 0, true, false));
				grdAllRecords.RootTable.Columns[11].Caption = "Total Tax";
				grdAllRecords.RootTable.Columns[31].FormatString = "";
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[32].FormatString = "";
				grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].FormatString = "";
				grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[5].Caption = "Stock";
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_StockValue_AT_PO_Popup").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[6].Caption = "Current Stock Value";
					grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				grdAllRecords.RootTable.Columns[6].Width = 120;
				grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[2].Width = 130;
				grdAllRecords.RootTable.Columns[3].Width = 220;
				grdAllRecords.RootTable.Columns[7].Width = 60;
				grdAllRecords.RootTable.Columns[8].Width = 75;
				grdAllRecords.RootTable.Columns[14].Width = 60;
				grdAllRecords.RootTable.Columns[9].Width = 70;
				grdAllRecords.RootTable.Columns[15].Width = 60;
				grdAllRecords.RootTable.Columns[16].Width = 60;
				grdAllRecords.RootTable.Columns[17].Width = 60;
				grdAllRecords.RootTable.Columns[18].Width = 60;
				grdAllRecords.RootTable.Columns[21].Width = 60;
				grdAllRecords.RootTable.Columns[22].Width = 60;
				grdAllRecords.RootTable.Columns[29].Width = 150;
				grdAllRecords.RootTable.Columns[21].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[29].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[23].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[24].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[29].MaxLength = 150;
				grdAllRecords.RootTable.Columns[9].MaxLength = 8 + global::Utility.Utility.gintAmountRound;
				grdAllRecords.RootTable.Columns[21].MaxLength = 8 + global::Utility.Utility.gintQtyRound;
				grdAllRecords.FilterMode = FilterMode.Automatic;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[15].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[17].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[18].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[16].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[21].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[29].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[21].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[22].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[29].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[15].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[17].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[23].Width = 80;
				grdAllRecords.RootTable.Columns[23].MaxLength = 8;
				grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[23].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[24].Width = 80;
				grdAllRecords.RootTable.Columns[24].MaxLength = 8;
				grdAllRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[24].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[25].Width = 80;
				grdAllRecords.RootTable.Columns[25].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[26].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[27].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[27].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[27].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[28].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[28].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[28].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[22].Visible = true;
				grdAllRecords.RootTable.Columns[9].Visible = true;
				grdAllRecords.RootTable.Columns[22].Visible = true;
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[14].Visible = false;
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[31].Visible = false;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[32].Visible = false;
				grdAllRecords.RootTable.Columns[33].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[17].Visible = false;
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[30].Visible = false;
				grdAllRecords.RootTable.Columns[23].Visible = false;
				grdAllRecords.RootTable.Columns[24].Visible = false;
				grdAllRecords.RootTable.Columns[26].Visible = false;
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[27].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[27].Visible = false;
				}
				grdAllRecords.RootTable.Columns[19].Visible = false;
				grdAllRecords.RootTable.Columns[20].Visible = false;
				grdAllRecords.RootTable.Columns[28].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[26].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
		try
		{
			DataTable dataSource = RetrieveRecord(POID, UserType, group: false, ShopID);
			grdAllRecords.DataSource = dataSource;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			chkboxShowInvAndRate.Checked = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmPODetailPopup_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmPODetailPopup_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.KeyCode == Keys.Escape) | (e.Control & (e.KeyCode == Keys.X)))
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

	public DataTable RetrieveRecord(int PO_Id, string UserType, bool group = false, int ShopID = 0)
	{
		bool flag = false;
		flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		try
		{
			string text = " SELECT TOP 100 PERCENT tblValues.po_detail_id [PODetailID], tblDetail.Product_Item_ID [Product Item ID], tblDetail.ProductCode [Product Code], tblDetail.ProductName [Product Name],tblDetail.UOM [UOM],isnull(tblInv.InvOnHand,0) [Inventory on hand],";
			text = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_StockValue_AT_PO_Popup").ToString().ToUpper(), "TRUE", TextCompare: false) != 0) ? (text + " isnull((tblDetail.CurrentUnitRate),0) ") : (text + " isnull((tblInv.InvOnHand*tblDetail.CurrentUnitRate),0) "));
			text = text + " as [Current Unit Rate], tblDetail.ProductSize [Size], tblDetail.Combinition [Color],     Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) [Unit Rate],   tblValues.SaleTax [Sales Tax],tblValues.Total_ST_Amount as Total_ST_Amount, tblValues.DiscTotal,CONVERT( NUMERIC(12,2),(0 * (isNull(tblValues.SaleTax / 100, 0)) + 0)) As ProductNRate,'Pcs' AS [Product Unit],   tblValues.[Inv Level],0 AS [Shop Inv],0 AS [PO Intransit],0 AS [STR Intransit],tblDetail.product_price [Product Price],  0.0 AS [Margin%],  Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.po_qty) [PO Qty],Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.po_qty)*Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) as [Amount], tblValues.Product_Sampling as [Sampling], tblValues.Product_Scheme as [Scheme], 0 as FOC , 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], Comments,tblDetail.Manufaturer,tblDetail.Pur_Con_factor AS [Purchase Factor],tblDetail.Other_Code [Supplier Code], tblValues.supplier_id [Supplier ID] FROM (SELECT dbo.tblProductItem.Product_Item_ID,  ";
			text = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: false) != 0) ? (text + " dbo.tblDefProducts.Product_number AS ProductCode , ") : (text + "case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else dbo.tblDefProducts.Product_number end AS ProductCode,  "));
			text = (flag ? (text + "                                              dbo.tblDefProducts.item_name AS ProductName,dbo.cboProductLifeType.field_code AS [UOM],(tblProductItem.Avg_Cost_Price) as [CurrentUnitRate], dbo.tblDefSizes.field_name AS ProductSize,                                                dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,              dbo.tblDefProductPrice.product_price,dbo.cboProductGender.field_name as Manufaturer ,CASE tblDefProducts.Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS Pur_Con_factor                        FROM          dbo.tblDefProducts LEFT JOIN                                               dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN                                               dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN                                               dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id LEFT JOIN                                               dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id LEFT OUTER JOIN                                               dbo.cboProductGender ON dbo.tblDefProducts.Gender = dbo.cboProductGender.Product_Gender_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id left outer join dbo.cboProductLifeType ON dbo.cboProductLifeType.Product_Life_Type_ID = tblDefProducts.product_life_type                        WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail INNER JOIN                           (SELECT    tblPurchaseOrderDetail.po_detail_id, product_item_id, tblPurchaseOrderDetail.Product_Unit_Price, po_qty, supplier_id, tblPurchaseOrders.po_inv_level AS [Inv Level],              tblPurchaseOrderDetail.SaleTax, tblPurchaseOrderDetail.Net_Unit_Rate, tblPurchaseOrderDetail.Comments, tblPurchaseOrderDetail.product_retail_price, tblPurchaseOrderDetail.Purchase_factor, isnull(tblPurchaseOrderDetail.Product_Sampling,0) as Product_Sampling, isnull(tblPurchaseOrderDetail.Product_Scheme,0) as Product_Scheme,tblPurchaseOrders.shop_id as [ShopId],isnull(tblPurchaseOrderDetail.Total_ST_Amount,0) as Total_ST_Amount, isnull(tblPurchaseOrderDetail.DiscTotal,0) as [DiscTotal]             FROM tblPurchaseOrders, tblPurchaseOrderDetail                             WHERE  tblPurchaseOrders.UserType ='" + UserType + "' and (tblPurchaseOrders.po_id = " + Conversions.ToString(PO_Id) + ") and tblPurchaseOrders.Shop_ID = " + Conversions.ToString(ShopID) + " AND tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id and tblPurchaseOrders.shop_id = tblPurchaseOrderDetail.shop_id and tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType) tblValues ON              tblDetail.Product_Item_ID = tblValues.product_item_id             left outer join (select tblShopProductInventory.Product_Item_ID,isnull(tblShopProductInventory.quantity,0) as [InvOnHand],tblShopProductInventory.shop_id as [ShopId] from tblShopProductInventory) tblInv on tblInv.Product_Item_ID = tblValues.product_item_id and tblInv.ShopId = tblValues.ShopId  ORDER BY  tblValues.po_detail_id ") : (text + "                                              dbo.tblDefProducts.item_name AS ProductName,dbo.cboProductLifeType.field_code AS [UOM],(tblProductItem.Avg_Cost_Price) as [CurrentUnitRate], dbo.tblDefSizes.field_name AS ProductSize,                                                dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,              dbo.tblDefProductPrice.product_price,dbo.cboProductGender.field_name as Manufaturer ,CASE tblDefProducts.Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS Pur_Con_factor                        FROM          dbo.tblDefProducts LEFT JOIN                                               dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN                                               dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN                                               dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id LEFT JOIN                                               dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id LEFT OUTER JOIN                                               dbo.cboProductGender ON dbo.tblDefProducts.Gender = dbo.cboProductGender.Product_Gender_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id left outer join dbo.cboProductLifeType ON dbo.cboProductLifeType.Product_Life_Type_ID = tblDefProducts.product_life_type                        WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail INNER JOIN                           (SELECT    tblPurchaseOrderDetail.po_detail_id, product_item_id, tblPurchaseOrderDetail.Product_Unit_Price, po_qty, supplier_id, tblPurchaseOrders.po_inv_level AS [Inv Level],              tblPurchaseOrderDetail.SaleTax, tblPurchaseOrderDetail.Net_Unit_Rate, tblPurchaseOrderDetail.Comments, tblPurchaseOrderDetail.product_retail_price, tblPurchaseOrderDetail.Purchase_factor,isnull(tblPurchaseOrderDetail.Product_Sampling,0) as Product_Sampling, isnull(tblPurchaseOrderDetail.Product_Scheme,0) as Product_Scheme,tblPurchaseOrders.shop_id as [ShopId]             FROM tblPurchaseOrders, tblPurchaseOrderDetail                             WHERE      (tblPurchaseOrders.po_id = " + Conversions.ToString(PO_Id) + ") AND tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id) tblValues ON              tblDetail.Product_Item_ID = tblValues.product_item_id             left outer join (select tblShopProductInventory.Product_Item_ID,isnull(tblShopProductInventory.quantity,0) as [InvOnHand],tblShopProductInventory.shop_id as [ShopId] from tblShopProductInventory) tblInv on tblInv.Product_Item_ID = tblValues.product_item_id and tblInv.ShopId = tblValues.ShopId  ORDER BY  tblDetail.Combinition "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["Amount"].Expression = "isnull([PO Qty],0) * isnull([Unit Rate],0) ";
			dataTable.Columns["Margin%"].Expression = " iif([Product Price] = 0, 0,(((isnull([Product Price],0)*isnull([Purchase Factor],1)) - isnull([Unit Rate],0)) / (isnull([Product Price],0)*isnull([Purchase Factor],1))) * 100)";
			dataTable.Columns["FOC"].Expression = "isnull(Sampling,0) + isnull(Scheme,0)";
			dataTable.Columns["Total Qty"].Expression = "isnull([PO Qty],0) + (isnull(FOC,0) / isnull([Purchase Factor],1))";
			dataTable.Columns["Unit Qty"].Expression = "isnull([Total Qty],0) * isnull([Purchase Factor],1)";
			dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0) / iif([Unit Qty] = 0, 1, isnull([Unit Qty],0))";
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.RootTable.Columns[4].Visible = chkboxShowInvAndRate.Checked;
			grdAllRecords.RootTable.Columns[5].Visible = chkboxShowInvAndRate.Checked;
			grdAllRecords.RootTable.Columns[6].Visible = chkboxShowInvAndRate.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
