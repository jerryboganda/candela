using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmUpdatePrices : Form
{
	private enum EnumGrid
	{
		ProductItemID,
		ItemCode,
		ItemName,
		Price,
		WhPrice,
		CostPrice,
		Modify
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnFetch")]
	private Button _btnFetch;

	[AccessedThroughProperty("optWholesale")]
	private RadioButton _optWholesale;

	[AccessedThroughProperty("optCost")]
	private RadioButton _optCost;

	[AccessedThroughProperty("optRetail")]
	private RadioButton _optRetail;

	[AccessedThroughProperty("grdProductPrice")]
	private GridEX _grdProductPrice;

	[AccessedThroughProperty("btnUpdatePrice")]
	private Button _btnUpdatePrice;

	[AccessedThroughProperty("btnClose")]
	private Button _btnClose;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private ProductPrice objProductPrice;

	private int _productID;

	private bool _RetailPriceEditing;

	private bool _UpdateButtonClicked;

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

	internal virtual Button btnFetch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFetch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFetch_Click;
			if (_btnFetch != null)
			{
				_btnFetch.Click -= value2;
			}
			_btnFetch = value;
			if (_btnFetch != null)
			{
				_btnFetch.Click += value2;
			}
		}
	}

	internal virtual RadioButton optWholesale
	{
		[DebuggerNonUserCode]
		get
		{
			return _optWholesale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optWholesale = value;
		}
	}

	internal virtual RadioButton optCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCost = value;
		}
	}

	internal virtual RadioButton optRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRetail = value;
		}
	}

	internal virtual GridEX grdProductPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdProductPrice_UpdatingCell;
			if (_grdProductPrice != null)
			{
				_grdProductPrice.UpdatingCell -= value2;
			}
			_grdProductPrice = value;
			if (_grdProductPrice != null)
			{
				_grdProductPrice.UpdatingCell += value2;
			}
		}
	}

	internal virtual Button btnUpdatePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdatePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdatePrice != null)
			{
				_btnUpdatePrice.Click -= value2;
			}
			_btnUpdatePrice = value;
			if (_btnUpdatePrice != null)
			{
				_btnUpdatePrice.Click += value2;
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

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	public int ProductID
	{
		get
		{
			return _productID;
		}
		set
		{
			_productID = value;
		}
	}

	public bool RetailPriceEditing
	{
		get
		{
			return _RetailPriceEditing;
		}
		set
		{
			_RetailPriceEditing = value;
		}
	}

	public bool UpdateButtonClicked
	{
		get
		{
			return _UpdateButtonClicked;
		}
		set
		{
			_UpdateButtonClicked = value;
		}
	}

	public frmUpdatePrices()
	{
		base.KeyDown += frmUpdatePrices_KeyDown;
		base.Load += frmUpdatePrices_Load;
		__ENCAddToList(this);
		_RetailPriceEditing = false;
		_UpdateButtonClicked = false;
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
		this.btnFetch = new System.Windows.Forms.Button();
		this.optWholesale = new System.Windows.Forms.RadioButton();
		this.optCost = new System.Windows.Forms.RadioButton();
		this.optRetail = new System.Windows.Forms.RadioButton();
		this.grdProductPrice = new Janus.Windows.GridEX.GridEX();
		this.btnUpdatePrice = new System.Windows.Forms.Button();
		this.btnClose = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductPrice).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.btnFetch);
		this.Panel1.Controls.Add(this.optWholesale);
		this.Panel1.Controls.Add(this.optCost);
		this.Panel1.Controls.Add(this.optRetail);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(17, 357);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(548, 21);
		panel2.Size = size;
		this.Panel1.TabIndex = 0;
		this.Panel1.Visible = false;
		System.Windows.Forms.Button button = this.btnFetch;
		location = new System.Drawing.Point(410, 10);
		button.Location = location;
		this.btnFetch.Name = "btnFetch";
		System.Windows.Forms.Button button2 = this.btnFetch;
		size = new System.Drawing.Size(103, 23);
		button2.Size = size;
		this.btnFetch.TabIndex = 3;
		this.btnFetch.Text = "Get Record";
		this.btnFetch.UseVisualStyleBackColor = true;
		this.optWholesale.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optWholesale;
		location = new System.Drawing.Point(252, 13);
		radioButton.Location = location;
		this.optWholesale.Name = "optWholesale";
		System.Windows.Forms.RadioButton radioButton2 = this.optWholesale;
		size = new System.Drawing.Size(102, 17);
		radioButton2.Size = size;
		this.optWholesale.TabIndex = 2;
		this.optWholesale.TabStop = true;
		this.optWholesale.Text = "Wholesale Price";
		this.optWholesale.UseVisualStyleBackColor = true;
		this.optCost.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optCost;
		location = new System.Drawing.Point(130, 13);
		radioButton3.Location = location;
		this.optCost.Name = "optCost";
		System.Windows.Forms.RadioButton radioButton4 = this.optCost;
		size = new System.Drawing.Size(73, 17);
		radioButton4.Size = size;
		this.optCost.TabIndex = 1;
		this.optCost.TabStop = true;
		this.optCost.Text = "Cost Price";
		this.optCost.UseVisualStyleBackColor = true;
		this.optRetail.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optRetail;
		location = new System.Drawing.Point(15, 13);
		radioButton5.Location = location;
		this.optRetail.Name = "optRetail";
		System.Windows.Forms.RadioButton radioButton6 = this.optRetail;
		size = new System.Drawing.Size(79, 17);
		radioButton6.Size = size;
		this.optRetail.TabIndex = 0;
		this.optRetail.TabStop = true;
		this.optRetail.Text = "Retail Price";
		this.optRetail.UseVisualStyleBackColor = true;
		this.grdProductPrice.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdProductPrice.ColumnAutoResize = true;
		this.grdProductPrice.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductPrice.EmptyRows = true;
		this.grdProductPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdProductPrice.GroupByBoxVisible = false;
		this.grdProductPrice.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdProductPrice;
		location = new System.Drawing.Point(12, 56);
		gridEX.Location = location;
		this.grdProductPrice.Name = "grdProductPrice";
		this.grdProductPrice.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.Default;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProductPrice;
		size = new System.Drawing.Size(711, 322);
		gridEX2.Size = size;
		this.grdProductPrice.TabIndex = 2;
		this.grdProductPrice.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductPrice.Tag = "NotSearchScreen";
		System.Windows.Forms.Button button3 = this.btnUpdatePrice;
		location = new System.Drawing.Point(502, 384);
		button3.Location = location;
		this.btnUpdatePrice.Name = "btnUpdatePrice";
		System.Windows.Forms.Button button4 = this.btnUpdatePrice;
		size = new System.Drawing.Size(112, 23);
		button4.Size = size;
		this.btnUpdatePrice.TabIndex = 4;
		this.btnUpdatePrice.Text = "Update Price";
		this.btnUpdatePrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnClose;
		location = new System.Drawing.Point(620, 384);
		button5.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.Button button6 = this.btnClose;
		size = new System.Drawing.Size(103, 23);
		button6.Size = size;
		this.btnClose.TabIndex = 5;
		this.btnClose.Text = "Cancel && Close";
		this.btnClose.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(6, 12);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(403, 20);
		label2.Size = size;
		this.Label1.TabIndex = 6;
		this.Label1.Text = "In case of retail price, it will always update current record";
		this.Panel2.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(12, 6);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(711, 45);
		panel4.Size = size;
		this.Panel2.TabIndex = 7;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(735, 415);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.btnUpdatePrice);
		this.Controls.Add(this.grdProductPrice);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmUpdatePrices";
		this.Text = "Update Product Prices";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductPrice).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		UpdateButtonClicked = false;
		Close();
	}

	private void ResetControls()
	{
		optRetail.Checked = false;
		optCost.Checked = false;
		optWholesale.Checked = false;
		grdProductPrice.DataSource = null;
	}

	private void frmUpdatePrices_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmUpdatePrices_Load(object sender, EventArgs e)
	{
		Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
		GetPrices();
		Label1.Font = new Font(Label1.Font.FontFamily, 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
		Label1.ForeColor = Color.Red;
	}

	private void btnFetch_Click(object sender, EventArgs e)
	{
	}

	private void GetPrices()
	{
		string strSql = "Select p.product_item_id, case when tbldeflineitems.isassortmentenabled=1 then pd.Product_number + '-' +  tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else pd.Product_number end AS [Product Code],  pd.item_name AS [Product Name], pr.product_Price as [Retail Price], p.WholeSalePrice as [Wholesale Price],p.Avg_Cost_Price as [Cost Price], '' as modify  from tbldefproductprice pr inner join tblproductitem p on pr.product_item_id = p.product_item_id inner join  tbldefproducts pd on pd.product_id = p.product_id INNER JOIN tblDefSizes ON p.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefCombinitions ON p.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefLineItems ON pd.line_item_id = dbo.tblDefLineItems.line_item_id where pd.product_id =  " + Conversions.ToString(ProductID) + " and pr.end_date is null ";
		DataTable dataTable = new DALReports().GetDataTable(strSql);
		if (dataTable != null)
		{
			grdProductPrice.DataSource = dataTable;
			grdProductPrice.RetrieveStructure();
			ApplyGridSetting();
		}
	}

	private void ApplyGridSetting()
	{
		grdProductPrice.AllowEdit = InheritableBoolean.True;
		grdProductPrice.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdProductPrice.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdProductPrice.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdProductPrice.RootTable.Columns[0].Visible = false;
		grdProductPrice.RootTable.Columns[6].Visible = false;
		grdProductPrice.RootTable.Columns[3].FormatString = "";
		grdProductPrice.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdProductPrice.RootTable.Columns[4].FormatString = "";
		grdProductPrice.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdProductPrice.RootTable.Columns[5].FormatString = "";
		grdProductPrice.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdProductPrice.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
		grdProductPrice.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
		grdProductPrice.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
		grdProductPrice.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdProductPrice.RootTable.Columns[2].EditType = EditType.NoEdit;
		if (ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdProductPrice.RootTable.Columns[5].Visible = true;
		}
		else
		{
			grdProductPrice.RootTable.Columns[5].Visible = false;
		}
		grdProductPrice.RootTable.Columns[3].Visible = RetailPriceEditing;
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		UpdatePrice();
	}

	private bool UpdatePrice()
	{
		FillModel();
		ProductDAL productDAL = new ProductDAL();
		if (productDAL.UpdateAllPrices(objProductPrice))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Records updated successfully");
			UpdateButtonClicked = true;
			Close();
		}
		bool result = default(bool);
		return result;
	}

	private void FillModel()
	{
		checked
		{
			try
			{
				objProductPrice = new ProductPrice();
				List<Model.Size> list = new List<Model.Size>();
				objProductPrice.Action = "Update";
				objProductPrice.ProductItems = new List<ProductItem>();
				DataTable dataTable = (DataTable)grdProductPrice.DataSource;
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num2][6], "C", TextCompare: false))
					{
						ProductItem productItem = new ProductItem();
						productItem.ProductItemID = Conversions.ToInteger(dataTable.Rows[num2][0]);
						productItem.AvgCostPrice = Conversions.ToDouble(dataTable.Rows[num2][5]);
						productItem.CustomerSKUCode = Conversions.ToString(dataTable.Rows[num2][3]);
						productItem.CustomerSKUCode2 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][4])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][4])));
						objProductPrice.ProductItems.Add(productItem);
					}
					num2++;
				}
				ProductPrice productPrice = objProductPrice;
				productPrice.ActivityLog.ShopID = -1;
				productPrice.ActivityLog.ScreenTitle = "Product Price";
				productPrice.ActivityLog.LogGroup = "Configuration";
				productPrice.ActivityLog.Source = "Product Definition";
				productPrice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				productPrice = null;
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

	private void grdProductPrice_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (((e.Column.Index == 3) | (e.Column.Index == 4) | (e.Column.Index == 5)) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(e.InitialValue, "")), e.Value, TextCompare: false))
			{
				grdProductPrice.GetRow().Cells[6].Value = "C";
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
