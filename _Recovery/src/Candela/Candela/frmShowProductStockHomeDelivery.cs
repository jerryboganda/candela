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
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShowProductStockHomeDelivery : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdProductStock")]
	private GridEX _grdProductStock;

	[AccessedThroughProperty("lblCustomerId")]
	private Label _lblCustomerId;

	[AccessedThroughProperty("lblProductItemIds")]
	private Label _lblProductItemIds;

	internal virtual GridEX grdProductStock
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductStock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdProductStock = value;
		}
	}

	internal virtual Label lblCustomerId
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomerId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomerId = value;
		}
	}

	internal virtual Label lblProductItemIds
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProductItemIds;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProductItemIds = value;
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmShowProductStockHomeDelivery));
		this.grdProductStock = new Janus.Windows.GridEX.GridEX();
		this.lblCustomerId = new System.Windows.Forms.Label();
		this.lblProductItemIds = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.grdProductStock).BeginInit();
		this.SuspendLayout();
		this.grdProductStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grdProductStock.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductStock.EmptyRows = true;
		this.grdProductStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProductStock.GroupByBoxVisible = false;
		this.grdProductStock.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdProductStock;
		System.Drawing.Point location = new System.Drawing.Point(2, 3);
		gridEX.Location = location;
		this.grdProductStock.Name = "grdProductStock";
		this.grdProductStock.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProductStock;
		System.Drawing.Size size = new System.Drawing.Size(894, 345);
		gridEX2.Size = size;
		this.grdProductStock.TabIndex = 5;
		this.grdProductStock.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductStock.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.lblCustomerId.AutoSize = true;
		System.Windows.Forms.Label label = this.lblCustomerId;
		location = new System.Drawing.Point(342, 10);
		label.Location = location;
		this.lblCustomerId.Name = "lblCustomerId";
		System.Windows.Forms.Label label2 = this.lblCustomerId;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblCustomerId.TabIndex = 6;
		this.lblCustomerId.Text = "Label1";
		this.lblCustomerId.Visible = false;
		this.lblProductItemIds.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblProductItemIds;
		location = new System.Drawing.Point(408, 10);
		label3.Location = location;
		this.lblProductItemIds.Name = "lblProductItemIds";
		System.Windows.Forms.Label label4 = this.lblProductItemIds;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.lblProductItemIds.TabIndex = 7;
		this.lblProductItemIds.Text = "Label2";
		this.lblProductItemIds.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(895, 353);
		this.ClientSize = size;
		this.Controls.Add(this.lblProductItemIds);
		this.Controls.Add(this.lblCustomerId);
		this.Controls.Add(this.grdProductStock);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShowProductStockHomeDelivery";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Stock on all shops";
		((System.ComponentModel.ISupportInitialize)this.grdProductStock).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public frmShowProductStockHomeDelivery(int customerId, string strPItemIds)
	{
		base.Load += frmShowProductStockHomeDelivery_Load;
		__ENCAddToList(this);
		try
		{
			InitializeComponent();
			lblCustomerId.Text = customerId.ToString();
			lblProductItemIds.Text = strPItemIds;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShowProductStockHomeDelivery_Load(object sender, EventArgs e)
	{
		try
		{
			string empty = string.Empty;
			empty = " SELECT STUFF((SELECT ',' + '['+shop_code+'-'+shop_name+']' FROM tblDefShops FOR XML PATH('')),1,1,'')  ";
			string text = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
			empty = " select * from (select S.shop_code+'-'+S.shop_name as shop_code,P.Product_Code [Product Code], P.Item_Name [Product Name], I.Quantity from tblShopProductInventory I  Inner join tblDefShops S on I.Shop_id = S.Shop_id  Inner join tblProductItem PI on PI.Product_Item_Id = I.Product_Item_id  inner join tblDefProducts P on P.Product_Id = PI.Product_Id  where I.product_Item_Id in (" + lblProductItemIds.Text.Trim() + ")) d  Pivot  (sum(Quantity) for [shop_code] in (" + text + ")) p; ";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			grdProductStock.DataSource = dataTable;
			grdProductStock.RetrieveStructure();
			ApplyGridSetting();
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
			foreach (GridEXColumn column in grdProductStock.RootTable.Columns)
			{
				if (column.Index == 1)
				{
					column.Width = 150;
				}
				else if (column.Index > 1)
				{
					column.FormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
					column.TotalFormatString = Strings.Format(Math.Round(0m, global::Utility.Utility.gintQtyRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound))));
					column.TextAlignment = TextAlignment.Far;
					column.AggregateFunction = AggregateFunction.Sum;
				}
				column.EditType = EditType.NoEdit;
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
