using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ProductAssemblyCreationDismantlingDAL
{
	[DebuggerNonUserCode]
	public ProductAssemblyCreationDismantlingDAL()
	{
	}

	public DataTable GetAssemblyProducts()
	{
		try
		{
			string empty = string.Empty;
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT   distinct  dbo.tblDefProductAssembly.Product_Item_ID_Assembly ProductItemID,", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS Code ", " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tbldefproducts.product_number end AS Code")), ", dbo.tblDefProducts.item_name AS [Name] "), " FROM         dbo.tblDefProductAssembly inner join"), " tblproductItem on tblproductItem.Product_Item_ID = tblDefProductAssembly.Product_Item_ID_Assembly  INNER JOIN "), " dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join "), " tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join "), " tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id  "), " inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "));
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable LoadAssembly(long intProductItemID)
	{
		checked
		{
			try
			{
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     dbo.tblDefProductAssembly.Product_Item_ID_Part ProductItemID, NULL AS [SR No],", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS Code ", " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tbldefproducts.product_number end AS Code")), ", dbo.tblDefProducts.item_name AS [Name], "), " dbo.tblDefProductAssembly.Quantity Qty, tblDefProductAssembly.Product_Item_ID_Assembly ProductAssID "), " FROM         dbo.tblDefProductAssembly inner join"), " tblproductItem on tblproductItem.Product_Item_ID = tblDefProductAssembly.Product_Item_ID_Part  INNER JOIN "), " dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join "), " tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join "), " tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id  "), " inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), "     where(tblDefProductAssembly.Product_Item_ID_Assembly = "), intProductItemID), ")"));
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count > 0)
				{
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
						dataTable.Rows[num2]["Sr No"] = num2 + 1;
						num2++;
					}
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public DataTable LoadAssembly(string strProductItemIDs, SqlTransaction trans = null)
	{
		checked
		{
			try
			{
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     dbo.tblDefProductAssembly.Product_Item_ID_Part ProductItemID, NULL AS [SR No],", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS Code ", " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS Code")), ", dbo.tblDefProducts.item_name AS [Name], "), " dbo.tblDefProductAssembly.Quantity Qty, tblDefProductAssembly.Product_Item_ID_Assembly ProductAssID"), " FROM         dbo.tblDefProductAssembly inner join"), " tblproductItem on tblproductItem.Product_Item_ID = tblDefProductAssembly.Product_Item_ID_Part  INNER JOIN "), " dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join "), " tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join "), " tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id  "), "     where(tblDefProductAssembly.Product_Item_ID_Assembly IN ("), strProductItemIDs), "))"));
				DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
				if (dataTable.Rows.Count > 0)
				{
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
						dataTable.Rows[num2]["Sr No"] = num2 + 1;
						num2++;
					}
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public DataTable LoadAssembly(string strProductItemIDs, SqlTransaction trans, int SaleID, int ShopID)
	{
		checked
		{
			try
			{
				string strSql = " SELECT     dbo.tblSalesAssembly.Product_Item_ID_Part ProductItemID, NULL AS [SR No],tblDefProducts.Product_number  AS Code , dbo.tblDefProducts.item_name AS [Name],  dbo.tblSalesAssembly.Quantity Qty, tblSalesAssembly.Product_Item_ID_Assembly ProductAssID FROM         dbo.tblSalesAssembly inner join tblproductItem on tblproductItem.Product_Item_ID = tblSalesAssembly.Product_Item_ID_Part  INNER JOIN  dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join  tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join  tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id       where(tblSalesAssembly.Product_Item_ID_Assembly IN (" + strProductItemIDs + ")) AND tblSalesAssembly.Sale_Id = " + Conversions.ToString(SaleID) + " AND tblSalesAssembly.Shop_ID = " + Conversions.ToString(ShopID) + "";
				DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
				if (dataTable.Rows.Count > 0)
				{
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
						dataTable.Rows[num2]["Sr No"] = num2 + 1;
						num2++;
					}
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public DataTable LoadAssemblyAdvanceOrders(string strProductItemIDs, SqlTransaction trans, int SaleID, int ShopID)
	{
		checked
		{
			try
			{
				string strSql = " SELECT     dbo.tblSalesAdvanceOrdersAssembly.Product_Item_ID_Part ProductItemID, NULL AS [SR No],tblDefProducts.Product_number  AS Code , dbo.tblDefProducts.item_name AS [Name],  dbo.tblSalesAdvanceOrdersAssembly.Quantity Qty, tblSalesAdvanceOrdersAssembly.Product_Item_ID_Assembly ProductAssID FROM         dbo.tblSalesAdvanceOrdersAssembly inner join tblproductItem on tblproductItem.Product_Item_ID = tblSalesAdvanceOrdersAssembly.Product_Item_ID_Part  INNER JOIN  dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join  tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join  tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id       where(tblSalesAdvanceOrdersAssembly.Product_Item_ID_Assembly IN (" + strProductItemIDs + ")) AND tblSalesAdvanceOrdersAssembly.Sale_Id = " + Conversions.ToString(SaleID) + " AND tblSalesAdvanceOrdersAssembly.Shop_ID = " + Conversions.ToString(ShopID) + "";
				DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
				if (dataTable.Rows.Count > 0)
				{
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
						dataTable.Rows[num2]["Sr No"] = num2 + 1;
						num2++;
					}
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool Add(SuppPurchaseReturn objPR, SupplierInvoice objGRN)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			new PurchaseReturnDAL().Add(objPR, sqlTransaction);
			new GRNDAL().Add(objGRN, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (sqlTransaction.Connection != null)
			{
				sqlTransaction.Rollback();
			}
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool AssemblyAlreadyCreated(int ShopID, DateTime FromDate, DateTime ToDate, string ProductItemIDs)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT     ISNULL(COUNT(si.invoice_id),0) AS InvCount FROM         tblSupplierInvoice AS si INNER JOIN ");
			stringBuilder.Append("tblProductionInventory AS [pi] ON si.batch_no = [pi].Batch_No AND si.shop_id = [pi].shop_id ");
			stringBuilder.Append("WHERE     (si.invoice_date >= '" + Strings.Format(FromDate, "yyyy-MM-dd") + " 00:00:00') AND (si.invoice_date <= '" + Strings.Format(ToDate, "yyyy-MM-dd") + " 23:59:59') ");
			stringBuilder.Append("AND (si.IsAssembly = 1) AND ([pi].Product_Item_ID IN (" + ProductItemIDs + ")) ");
			stringBuilder.Append("AND (si.shop_id = " + Conversions.ToString(ShopID) + ") AND ([pi].batch_type = 'Purchase')");
			int num = 0;
			num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null));
			if (num > 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
