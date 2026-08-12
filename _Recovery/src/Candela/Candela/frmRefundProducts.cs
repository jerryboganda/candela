using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using FPAX_TAN2000;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRefundProducts : Form, IGeneral
{
	public enum EnumProducts
	{
		Selected,
		SaleDetailID,
		ProductCode,
		TouchName,
		Qty,
		Price,
		TPrice,
		ID,
		DiscP,
		Discount,
		NPriceWithDiscount,
		TPriceWithDisc,
		VatAmt,
		Vat,
		VatType,
		VatChargedPerUnit,
		VatValue,
		ConFactor,
		AvgCost,
		VatOnRetailPrice,
		PriceForDiscount,
		PriceAfterDiscount,
		MarketDiscValue
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("gridProducts")]
	private DataGridView _gridProducts;

	[AccessedThroughProperty("btnRefund")]
	private Button _btnRefund;

	[AccessedThroughProperty("PrintDialog1")]
	private PrintDialog _PrintDialog1;

	[AccessedThroughProperty("PrintTextControl")]
	private PrintDocument _PrintTextControl;

	private SaleAndReturn mobjModel;

	private double NetTotal;

	private double InvoiceDiscount;

	private double NetTax;

	private double CashAmount;

	private double CreditAmount;

	private int pvtUnitDiscountRounding;

	public bool IsReturned;

	public double BalanceAmt;

	private int PrintSaleId;

	private string strInvoice;

	private string FP_Port;

	private DataTable _dtProducts;

	private int _ReturnSaleID;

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

	internal virtual DataGridView gridProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gridProducts = value;
		}
	}

	internal virtual Button btnRefund
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefund;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefund_Click;
			if (_btnRefund != null)
			{
				_btnRefund.Click -= value2;
			}
			_btnRefund = value;
			if (_btnRefund != null)
			{
				_btnRefund.Click += value2;
			}
		}
	}

	internal virtual PrintDialog PrintDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintDialog1 = value;
		}
	}

	internal virtual PrintDocument PrintTextControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintTextControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintTextControl = value;
		}
	}

	public DataTable dtProducts
	{
		get
		{
			return _dtProducts;
		}
		set
		{
			_dtProducts = value;
		}
	}

	public int ReturnSaleID
	{
		get
		{
			return _ReturnSaleID;
		}
		set
		{
			_ReturnSaleID = value;
		}
	}

	public frmRefundProducts()
	{
		base.KeyDown += frmRefundProducts_KeyDown;
		base.Load += frmRefundProducts_Load;
		__ENCAddToList(this);
		NetTotal = 0.0;
		InvoiceDiscount = 0.0;
		NetTax = 0.0;
		CashAmount = 0.0;
		CreditAmount = 0.0;
		pvtUnitDiscountRounding = 6;
		IsReturned = false;
		BalanceAmt = 0.0;
		PrintSaleId = 0;
		FP_Port = string.Empty;
		_dtProducts = new DataTable();
		_ReturnSaleID = 0;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		this.Label1 = new System.Windows.Forms.Label();
		this.gridProducts = new System.Windows.Forms.DataGridView();
		this.btnRefund = new System.Windows.Forms.Button();
		this.PrintDialog1 = new System.Windows.Forms.PrintDialog();
		this.PrintTextControl = new System.Drawing.Printing.PrintDocument();
		((System.ComponentModel.ISupportInitialize)this.gridProducts).BeginInit();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Century Gothic", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(271, 14);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(175, 19);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Select items to refund ";
		this.gridProducts.AllowUserToAddRows = false;
		this.gridProducts.AllowUserToDeleteRows = false;
		this.gridProducts.AllowUserToResizeColumns = false;
		this.gridProducts.AllowUserToResizeRows = false;
		this.gridProducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.gridProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
		this.gridProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.gridProducts.ColumnHeadersVisible = false;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.gridProducts.DefaultCellStyle = dataGridViewCellStyle;
		System.Windows.Forms.DataGridView dataGridView = this.gridProducts;
		location = new System.Drawing.Point(6, 36);
		dataGridView.Location = location;
		System.Windows.Forms.DataGridView dataGridView2 = this.gridProducts;
		size = new System.Drawing.Size(733, 223);
		dataGridView2.MaximumSize = size;
		System.Windows.Forms.DataGridView dataGridView3 = this.gridProducts;
		size = new System.Drawing.Size(733, 223);
		dataGridView3.MinimumSize = size;
		this.gridProducts.Name = "gridProducts";
		this.gridProducts.RowHeadersVisible = false;
		this.gridProducts.RowTemplate.Height = 50;
		this.gridProducts.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.gridProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dataGridView4 = this.gridProducts;
		size = new System.Drawing.Size(733, 223);
		dataGridView4.Size = size;
		this.gridProducts.TabIndex = 1;
		this.btnRefund.FlatAppearance.BorderSize = 0;
		this.btnRefund.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button = this.btnRefund;
		location = new System.Drawing.Point(598, 265);
		button.Location = location;
		this.btnRefund.Name = "btnRefund";
		System.Windows.Forms.Button button2 = this.btnRefund;
		size = new System.Drawing.Size(140, 39);
		button2.Size = size;
		this.btnRefund.TabIndex = 2;
		this.btnRefund.UseVisualStyleBackColor = true;
		this.PrintDialog1.UseEXDialog = true;
		this.PrintTextControl.DocumentName = "Invoice Text Print";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(744, 308);
		this.ClientSize = size;
		this.Controls.Add(this.btnRefund);
		this.Controls.Add(this.gridProducts);
		this.Controls.Add(this.Label1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(760, 347);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(760, 347);
		this.MinimumSize = size;
		this.Name = "frmRefundProducts";
		this.ShowInTaskbar = false;
		this.Text = "Refund Details";
		((System.ComponentModel.ISupportInitialize)this.gridProducts).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmRefundProducts_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			SetColors();
			IsReturned = false;
			gridProducts.DataSource = null;
			if (dtProducts.Rows.Count > 0)
			{
				if (!dtProducts.Columns.Contains("Select"))
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.ColumnName = "Select";
					dataColumn.DataType = typeof(bool);
					dataColumn.DefaultValue = false;
					dtProducts.Columns.Add(dataColumn);
					dataColumn.SetOrdinal(0);
				}
				gridProducts.DataSource = dtProducts;
				gridProducts.Update();
				ApplyGridSettings();
			}
			NetTotal = Conversions.ToDouble(dtProducts.Compute("Sum(NPriceWithDiscount)", "1=1"));
			InvoiceDiscount = Conversions.ToDouble(dtProducts.Compute("Sum(Discount)", "1=1"));
			NetTax = Conversions.ToDouble(dtProducts.Compute("Sum(VatValue)", "1=1"));
			btnRefund.Image = Image.FromFile(Application.StartupPath + "\\Images\\Refund.png");
			ReSetControls();
			gridProducts.ClearSelection();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void SetColors()
	{
		try
		{
			btnRefund.BackColor = Color.FromArgb(231, 76, 60);
			gridProducts.BackgroundColor = Color.FromArgb(47, 51, 57);
			gridProducts.DefaultCellStyle.BackColor = Color.FromArgb(47, 51, 57);
			gridProducts.DefaultCellStyle.ForeColor = Color.White;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			gridProducts.Columns[0].Width = 90;
			gridProducts.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridProducts.Columns[4].ReadOnly = true;
			gridProducts.Columns[10].ReadOnly = true;
			gridProducts.Columns[3].ReadOnly = true;
			gridProducts.Columns[3].Width = 300;
			gridProducts.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			gridProducts.Columns[4].Width = 100;
			gridProducts.Columns[10].Width = 220;
			gridProducts.Columns[4].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			gridProducts.Columns[10].DefaultCellStyle.Format = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			gridProducts.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			gridProducts.Columns[7].Visible = false;
			gridProducts.Columns[1].Visible = false;
			gridProducts.Columns[2].Visible = false;
			gridProducts.Columns[5].Visible = false;
			gridProducts.Columns[6].Visible = false;
			gridProducts.Columns[8].Visible = false;
			gridProducts.Columns[9].Visible = false;
			gridProducts.Columns[11].Visible = false;
			gridProducts.Columns[12].Visible = false;
			gridProducts.Columns[13].Visible = false;
			gridProducts.Columns[14].Visible = false;
			gridProducts.Columns[15].Visible = false;
			gridProducts.Columns[16].Visible = false;
			gridProducts.Columns[17].Visible = false;
			gridProducts.Columns[18].Visible = false;
			gridProducts.Columns[19].Visible = false;
			gridProducts.Columns[20].Visible = false;
			gridProducts.Columns[21].Visible = false;
			gridProducts.Columns[22].Visible = false;
			gridProducts.DefaultCellStyle.Font = new Font("Century Gothic", 12f, FontStyle.Regular, GraphicsUnit.Point);
			gridProducts.RowsDefaultCellStyle.BackColor = Color.FromArgb(67, 74, 83);
			gridProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
		checked
		{
			try
			{
				mobjModel = new SaleAndReturn();
				SaleAndReturn saleAndReturn = mobjModel;
				saleAndReturn.SaleID = 0;
				saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				saleAndReturn.TableDesc = string.Empty;
				saleAndReturn.TableId = 0;
				saleAndReturn.TableStatus = string.Empty;
				saleAndReturn.ShowTagPrice = false;
				saleAndReturn.SaleDateTime = CBOCollectionDAL.GetServerDateTime();
				saleAndReturn.SaleReturningNo = ReturnSaleID;
				saleAndReturn.IsWebSale = false;
				saleAndReturn.CouponNO = string.Empty;
				saleAndReturn.GrossTotal = Conversions.ToDouble(Strings.Format(NetTotal, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))))) * -1.0;
				saleAndReturn.MarketingDiscount = InvoiceDiscount;
				saleAndReturn.VATAmount = Conversions.ToDouble(Strings.Format(NetTax, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))))) * -1.0;
				saleAndReturn.NetTotal = Conversions.ToDouble(Strings.Format(NetTotal, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))))) * -1.0;
				saleAndReturn.UserInfo.UserID = ModUtlVariables.gObjUserInfo.UserID;
				saleAndReturn.UserInfo.POSCode = ModUtlVariables.gObjUserInfo.POSCode;
				saleAndReturn.HoldingSaleID = 0;
				if (MyProject.Forms.frmPOS.IsMultiPayment)
				{
					if (MyProject.Forms.frmPOS.dtTenderPaymentDetails != null)
					{
						saleAndReturn.CreditCardAmount = Conversions.ToDouble(MyProject.Forms.frmPOS.dtTenderPaymentDetails.Compute("Sum(Amount)", "1=1"));
						saleAndReturn.CreditCard.CreditCardID = Conversions.ToInteger(MyProject.Forms.frmPOS.dtTenderPaymentDetails.Rows[0]["CreditCardID"]);
					}
					saleAndReturn.IsMultiplePyaments = true;
					saleAndReturn.BalanceAmount = BalanceAmt;
				}
				else
				{
					saleAndReturn.CreditCardAmount = 0.0;
				}
				saleAndReturn.CashAmount = CashAmount * -1.0;
				saleAndReturn.Comments = string.Empty;
				saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
				saleAndReturn.ActivityLog.ScreenTitle = "Sales and Return";
				saleAndReturn.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				saleAndReturn.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				saleAndReturn.Customer.MemberName = string.Empty;
				saleAndReturn.CustomerEmployee.DMNO = string.Empty;
				saleAndReturn.CustomerEmployee.DNO = string.Empty;
				if (MyProject.Forms.frmPOS.IsMultiPayment)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Mixed;
					saleAndReturn.CashAmount = 0.0;
				}
				else
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
				}
				int num = gridProducts.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(gridProducts.Rows[num2].Cells[0].Value))
					{
						double num5 = Conversions.ToDouble(gridProducts.Rows[num2].Cells[5].Value);
						double qty = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(gridProducts.Rows[num2].Cells[4].Value, -1));
						double unitPrice = num5;
						double tagedPrice = num5;
						SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(Conversions.ToInteger(gridProducts.Rows[num2].Cells[1].Value), Conversions.ToInteger(gridProducts.Rows[num2].Cells[7].Value), qty, unitPrice, tagedPrice);
						double num6 = 0.0;
						SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
						num6 = 0.0;
						saleAndReturnItems2.ProductCode = Conversions.ToString(gridProducts.Rows[num2].Cells[2].Value);
						SaleAndReturnItems saleAndReturnItems3 = saleAndReturnItems2;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[3]
						{
							Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(gridProducts.Rows[num2].Cells[9].Value, gridProducts.Rows[num2].Cells[4].Value),
							pvtUnitDiscountRounding,
							MidpointRounding.AwayFromZero
						};
						bool[] array2 = new bool[3] { false, true, false };
						object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
						if (array2[1])
						{
							pvtUnitDiscountRounding = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						saleAndReturnItems3.ProductUnitDiscount = Conversions.ToDouble(value);
						saleAndReturnItems2.CouponDisc = 0m;
						try
						{
							if (double.IsNaN(Conversions.ToDouble(gridProducts.Rows[num2].Cells[12].Value)))
							{
								saleAndReturnItems2.VATValue = 0.0;
							}
							else
							{
								saleAndReturnItems2.VATValue = Conversions.ToDouble(gridProducts.Rows[num2].Cells[12].Value);
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							saleAndReturnItems2.VATValue = 0.0;
							ProjectData.ClearProjectError();
						}
						num6 = ((NetTotal != 0.0) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(gridProducts.Rows[num2].Cells[10].Value, NetTotal)) : 0.0);
						saleAndReturnItems2.AvgCost = Conversions.ToDouble(gridProducts.Rows[num2].Cells[18].Value);
						saleAndReturnItems2.CustomerDiscountPerUnit = 0.0;
						saleAndReturnItems2.CustomerDiscount = 0.0;
						saleAndReturnItems2.LoyalityCashDiscount = 0.0;
						saleAndReturnItems2.LoyalityEarnedPoints = 0.0;
						saleAndReturnItems2.MarketingDiscountOnProduct = 0.0;
						saleAndReturnItems2.AdjustmentOnProduct = 0.0;
						saleAndReturnItems2.ProductBatchNo = "";
						saleAndReturnItems2.PackSize = Conversions.ToDouble(gridProducts.Rows[num2].Cells[17].Value);
						saleAndReturnItems2.Con_Unit = "Single";
						saleAndReturnItems2.Con_Factor = 0.0;
						saleAndReturnItems2.AdditionalTax = 0.0;
						saleAndReturnItems2.AdditionalTaxpercent = 0.0;
						saleAndReturnItems2.PriceForDiscount = Conversions.ToDouble(gridProducts.Rows[num2].Cells[20].Value);
						saleAndReturnItems2.PriceAfterDiscount = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridProducts.Rows[num2].Cells[21].Value)), 0, RuntimeHelpers.GetObjectValue(gridProducts.Rows[num2].Cells[21].Value)));
						saleAndReturnItems2.VatOnRetailPrice = Conversions.ToDouble(gridProducts.Rows[num2].Cells[19].Value);
						saleAndReturnItems2.VatChargedPerUnit = Conversions.ToDouble(gridProducts.Rows[num2].Cells[15].Value);
						saleAndReturnItems2.VATValue = Conversions.ToDouble(gridProducts.Rows[num2].Cells[15].Value);
						saleAndReturnItems2.VatFactor = Conversions.ToDouble(gridProducts.Rows[num2].Cells[13].Value);
						saleAndReturnItems2.VatType = Conversions.ToString(gridProducts.Rows[num2].Cells[14].Value);
						saleAndReturnItems2.MarketingDiscountOnProduct = Math.Round(num6 * Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(InvoiceDiscount > 0.0, InvoiceDiscount, 0))), global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero);
						saleAndReturnItems2 = null;
						if (saleAndReturnItems.Qty != 0.0)
						{
							saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
						}
					}
					num2++;
				}
				if ((MyProject.Forms.frmPOS.dtTenderPaymentDetails != null && MyProject.Forms.frmPOS.IsMultiPayment) ? true : false)
				{
					foreach (DataRow row in MyProject.Forms.frmPOS.dtTenderPaymentDetails.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Amount"])), 0, RuntimeHelpers.GetObjectValue(row["Amount"])), 0, TextCompare: false))
						{
							TenderPaymentDetails tenderPaymentDetails = new TenderPaymentDetails();
							TenderPaymentDetails tenderPaymentDetails2 = tenderPaymentDetails;
							tenderPaymentDetails2.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
							tenderPaymentDetails2.TenderId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["CreditCardId"]));
							tenderPaymentDetails2.TenderAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Amount"]));
							tenderPaymentDetails2.RefNo = Convert.ToString(RuntimeHelpers.GetObjectValue(row["Ref No"]));
							tenderPaymentDetails2.CardNo = row["CardNo"].ToString();
							tenderPaymentDetails2.CardHolderName = row["CardHolderName"].ToString();
							tenderPaymentDetails2 = null;
							saleAndReturn.ListOfTenderPaymentDetails.Add(tenderPaymentDetails);
						}
					}
				}
				saleAndReturn = null;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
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
		try
		{
			BalanceAmt = 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	private void btnRefund_Click(object sender, EventArgs e)
	{
		try
		{
			Hide();
			frmTenderPOSPopUp frmTenderPOSPopUp2 = new frmTenderPOSPopUp();
			frmTenderPOSPopUp2.StartPosition = FormStartPosition.CenterParent;
			frmTenderPOSPopUp2.WindowState = FormWindowState.Normal;
			frmTenderPOSPopUp2.SaleType = false;
			frmTenderPOSPopUp2.IsRefunded = false;
			if (gridProducts.RowCount > 0)
			{
				DataRow[] array = ((DataTable)gridProducts.DataSource).Select("Select=1");
				if (array.Length <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select any product to refund.");
					return;
				}
				NetTotal = Conversions.ToDouble(((DataTable)gridProducts.DataSource).Compute("Sum(NPriceWithDiscount)", "Select=1"));
				frmTenderPOSPopUp2.TotalAmount = NetTotal * -1.0;
			}
			frmTenderPOSPopUp2.ShowDialog();
			if (!MyProject.Forms.frmPOS.IsMultiPayment)
			{
				if (frmTenderPOSPopUp2.IsRefunded)
				{
					CashAmount = frmTenderPOSPopUp2.CashAmount;
					FillModel();
					string strMsgIfPhyAuditExists = "";
					if (new SaleAndReturnDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists))
					{
						IsReturned = true;
						PrintInvoice(mobjModel.SaleID);
						Close();
					}
				}
				return;
			}
			frmMultiPaymentOptionsPOS frmMultiPaymentOptionsPOS2 = new frmMultiPaymentOptionsPOS();
			frmMultiPaymentOptionsPOS2.StartPosition = FormStartPosition.CenterParent;
			frmMultiPaymentOptionsPOS2.WindowState = FormWindowState.Normal;
			frmMultiPaymentOptionsPOS2.txtBillAmount.Text = Conversions.ToString(NetTotal * -1.0);
			frmMultiPaymentOptionsPOS2.txtCashPayment.Text = Conversions.ToString(0.0);
			frmMultiPaymentOptionsPOS2.txtCreditPayment.Text = Conversions.ToString(0.0);
			frmMultiPaymentOptionsPOS2.ShowDialog();
			if (frmMultiPaymentOptionsPOS2.DialogResult != DialogResult.Cancel)
			{
				CashAmount = Convert.ToDouble(frmMultiPaymentOptionsPOS2.txtCashPayment.Text);
				CreditAmount = Convert.ToDouble(frmMultiPaymentOptionsPOS2.txtCreditPayment.Text);
				BalanceAmt = Convert.ToDouble(frmMultiPaymentOptionsPOS2.txtBalance.Text);
				FillModel();
				string strMsgIfPhyAuditExists2 = "";
				if (new SaleAndReturnDAL().Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists2))
				{
					MyProject.Forms.frmSaleCompletePopup.StartPosition = FormStartPosition.CenterParent;
					MyProject.Forms.frmSaleCompletePopup.WindowState = FormWindowState.Normal;
					MyProject.Forms.frmSaleCompletePopup.TotalAmount = NetTotal * -1.0;
					MyProject.Forms.frmSaleCompletePopup.PaidAmount = Convert.ToDouble(frmMultiPaymentOptionsPOS2.txtTotalPayment.Text);
					MyProject.Forms.frmSaleCompletePopup.SaleID = mobjModel.SaleID;
					MyProject.Forms.frmSaleCompletePopup.BtnPrintReceipt.Enabled = Conversions.ToBoolean(Interaction.IIf(MyProject.Forms.frmPOS.mobjControlList["btnPrint"] == null, false, true));
					MyProject.Forms.frmSaleCompletePopup.ShowDialog();
					IsReturned = true;
					Close();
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

	private void frmRefundProducts_KeyDown(object sender, KeyEventArgs e)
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

	private void PrintInvoice(int SalesId)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-08 Small (3 Inch) text Receipt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "XR-01 Text Receipt for South Africa", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName.ToUpper(), "XR-02 Fiscal Print".ToUpper(), TextCompare: false) == 0))
			{
				try
				{
					string empty = string.Empty;
					SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-08 Small (3 Inch) text Receipt", TextCompare: false) == 0)
					{
						strInvoice = saleAndReturnDAL.GetOposInvoice(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, 0);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName.ToUpper(), "XR-02 Fiscal Print".ToUpper(), TextCompare: false) == 0)
					{
						PrintFiscalInvoice(SalesId);
					}
					else
					{
						strInvoice = saleAndReturnDAL.GetOposInvoiceforAfrica(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, Conversions.ToString(CashAmount), 0);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoicePrinter.ToString(), string.Empty, TextCompare: false) != 0)
					{
						PrintTextControl.PrinterSettings.PrinterName = ModUtlVariables.InvoicePrinter;
					}
					PrintTextControl.PrintPage += TextPrint;
					PrintTextControl.Print();
					strInvoice = string.Empty;
					Cursor = Cursors.Default;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage("An error occured while printing\n" + ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			string left = "";
			InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
			DataTable dataTable = invoicePageSettingsDal.GetAll(Environment.MachineName.ToString()).Copy();
			if (dataTable.Rows.Count > 0)
			{
				left = dataTable.Rows[0]["InvoiceType"].ToString();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSQLServer2005Reporting"), "True", TextCompare: false) == 0)
			{
				bool flag = false;
				if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))))
				{
					flag = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "SR-02 SS Receipt", TextCompare: false) == 0)
				{
					new SaleAndReturnDAL().GenerateSSInvoice(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, blnCanPrint: true, blnCanExport: true, 0);
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "SR-02 SS Receipt", TextCompare: false) != 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "XR-03 Tax Receipt for Malaysia", TextCompare: false) == 0)
					{
					}
					if (!flag)
					{
						PrintSaleId = SalesId;
						BW_Crpt2005_DoWork(this, null);
					}
					else
					{
						decimal pointsLedger = 0m;
						ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
						reportViewerFor.InvoiceId = SalesId;
						reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						reportViewerFor.HideDetail = false;
						reportViewerFor.PointsLedger = pointsLedger;
						reportViewerFor.Mode = 0;
						reportViewerFor.ShowDialog();
						reportViewerFor.InvoiceType = "";
						reportViewerFor.HideDetail = false;
						reportViewerFor.Dispose();
					}
				}
			}
			else if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))))
			{
				SaleAndReturn saleAndReturn = new SaleAndReturn();
				saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				saleAndReturn.SaleID = SalesId;
				saleAndReturn.NoOfCopies = 1;
				SaleAndReturnDAL.proPrintInvoiceNew(saleAndReturn, blnCanPrint: true, blnCanExport: true);
				rptViewer rptViewer3 = new rptViewer();
				rptViewer3.Text = Text;
				rptViewer3.ShowDialog();
			}
			try
			{
				Application.DoEvents();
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
			ex6 = null;
			ProjectData.ClearProjectError();
		}
	}

	private void BW_Crpt2005_DoWork(object sender, DoWorkEventArgs e)
	{
		ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
		reportViewerFor.PointsLedger = 0m;
		reportViewerFor.InvoiceId = PrintSaleId;
		reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
		reportViewerFor.HideDetail = false;
		reportViewerFor.Mode = 0;
		reportViewerFor.Copies = 1;
		reportViewerFor.Print = true;
		reportViewerFor.Show();
		reportViewerFor.InvoiceType = "";
		reportViewerFor.HideDetail = false;
		reportViewerFor.Dispose();
		PrintSaleId = 0;
	}

	private void TextPrint(object sender, PrintPageEventArgs e)
	{
		e.Graphics.DrawString(strInvoice.ToString(), new Font(new FontFamily("Lucida Console"), 8f, FontStyle.Regular), Brushes.Black, 0f, 0f);
		e.HasMorePages = false;
	}

	public void PrintFiscalInvoice(int Sale_id)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FP_Port, string.Empty, TextCompare: false) == 0)
			{
				MessageBox.Show("Please select a valid port for printer");
				return;
			}
			DataTable dataTable = new DataTable("Sales");
			string empty = string.Empty;
			string empty2 = string.Empty;
			string SubTotal = "";
			Guid clsid = new Guid("19114B12-FBF4-42A4-A0A2-8318880416E5");
			FPAX_TAN200 fPAX_TAN = (FPAX_TAN200)Activator.CreateInstance(Marshal.GetTypeFromCLSID(clsid));
			dataTable = new SaleAndReturnDAL().GetSales(Sale_id, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (dataTable.Rows.Count > 0)
			{
				int num = 0;
				num = 2000;
				string fP_Port = FP_Port;
				string value = fP_Port.TrimStart('C', 'O', 'M');
				string value2 = "115200";
				int num2 = fPAX_TAN.INIT_MY_FP(Convert.ToInt32(value), Convert.ToInt32(value2), SET_DTR_TO: false, SET_RTS_TO: false, num);
				if (num2 != 0)
				{
					MessageBox.Show("INIT_MY_FP Failed with error code: " + num2);
					return;
				}
				num2 = fPAX_TAN.CONNECT_TO_PRINTER();
				if (num2 != 0)
				{
					MessageBox.Show("CONNECT_TO_PRINTER Failed with error code: " + num2);
					return;
				}
				string PrinterName = "";
				string FwRev_FwDate = "";
				string Chk = "";
				string ConfigSwitches = "";
				string Serial = "";
				num2 = fPAX_TAN.CMD_90_0_0(ref PrinterName, ref FwRev_FwDate, ref Chk, ref ConfigSwitches, ref Serial);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_90_0_0 Failed with error code: " + num2);
					return;
				}
				string RecCnt = "";
				string GlobRecCnt = "";
				num2 = fPAX_TAN.CMD_48_0_0("1", "0000", "1", ref RecCnt, ref GlobRecCnt);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_48_0_0 Failed with error code: " + num2);
				}
				num2 = fPAX_TAN.CMD_54_0_0("Invoice #" + dataTable.Rows[0]["Sale_id"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("Customer:" + dataTable.Rows[0]["member_name"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("Sale Person:" + dataTable.Rows[0]["SalePerson"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("...............................");
				if (num2 != 0)
				{
					MessageBox.Show("CMD_54_0_0 Failed with error code: " + num2);
				}
				int num3 = 1;
				decimal num4 = 0m;
				decimal num5 = 0m;
				foreach (DataRow row in dataTable.Rows)
				{
					string empty3 = string.Empty;
					empty3 = Conversions.ToString(row["item_name"]);
					if (empty3.Length > 13)
					{
						empty3 = empty3.Substring(0, 14);
					}
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					object[] array2 = array;
					DataRow dataRow2 = row;
					DataRow dataRow3 = dataRow2;
					string columnName = "Taged_price";
					array2[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
					array[1] = 0;
					object[] array3 = array;
					object[] arguments = array3;
					bool[] array4 = new bool[2] { true, false };
					object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
					if (array4[0])
					{
						dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					string text = obj.ToString();
					Type typeFromHandle2 = typeof(Math);
					array3 = new object[2];
					object[] array5 = array3;
					dataRow2 = row;
					DataRow dataRow4 = dataRow2;
					columnName = "qty";
					array5[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
					array3[1] = 0;
					array = array3;
					object[] arguments2 = array;
					array4 = new bool[2] { true, false };
					object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
					if (array4[0])
					{
						dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
					}
					string text2 = obj2.ToString();
					num2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Vat_type"].ToString(), "Percentage", TextCompare: false) == 0) ? ((Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["vatfactor"])) == 18.0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "A", text.ToString(), text2.ToString(), " ") : ((Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["vatfactor"])) != 10.0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "C", text.ToString(), text2.ToString(), " ") : fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " "))) : ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product_discount_amount"])) <= 0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " ") : fPAX_TAN.CMD_49_0_1(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " ", NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Product_discount_amount"], row["qty"]),
						0
					}, null, null, null).ToString())));
					num4 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Taged_Price"], row["qty"])));
					if (num2 != 0)
					{
						MessageBox.Show("CMD_49_0_1 Failed with error code: " + num2);
					}
				}
				num5 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[0]["Mark_discount"], dataTable.Rows[0]["mem_discount_amount"]), dataTable.Rows[0]["adjustment_amount"]));
				empty = Math.Round(num4, 0).ToString();
				empty2 = Math.Round(num5, 0).ToString();
				string[] array6 = new string[7];
				num2 = fPAX_TAN.CMD_51_0_2("1", "1", "-" + empty2.ToString(), ref SubTotal, ref array6[0], ref array6[1], ref array6[2], ref array6[3], ref array6[4], ref array6[5]);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_51_0_2 Failed with error code: " + num2);
				}
				int num6 = Convert.ToInt32(SubTotal);
				string PaidCode = "P";
				string Amount_Out = string.Empty;
				string paidMode = string.Empty;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Cash Sales".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "P";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Credit Sales".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "N";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Credit Card".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "D";
				}
				num2 = fPAX_TAN.CMD_53_0_0(paidMode, Math.Round((double)num6 / 100.0, 0).ToString(), ref PaidCode, ref Amount_Out);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_53_0_0 Failed with error code: " + num2);
				}
				string RecCnt2 = "";
				string GlobRecCnt2 = "";
				num2 = fPAX_TAN.CMD_56_0_0(ref RecCnt2, ref GlobRecCnt2);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_56_0_0 Failed with error code: " + num2);
				}
				num2 = fPAX_TAN.CLOSE_CONNECTION();
				if (num2 != 0)
				{
					MessageBox.Show("CLOSE_CONNECTION Failed with error code: " + num2);
				}
				else
				{
					MessageBox.Show("Invoice has been printed successfuly.");
				}
			}
			else
			{
				MessageBox.Show("Invalid invoice number");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}
}
