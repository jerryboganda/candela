using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class CustomerSKUCodeDAL
{
	[DebuggerNonUserCode]
	public CustomerSKUCodeDAL()
	{
	}

	public DataTable GetSKUs(string strCriteria)
	{
		DataTable dataTable = new DataTable();
		try
		{
			string text = " SELECT     tblProductItem.Product_Item_ID AS [Product Item ID],  case When (IsAssortmentEnabled = 'True') then  tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  else tblDefProducts.Product_code  End As [Product Code],  tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Combination,   tblProductItem.CustomerSKUCode AS [Customer SKU Code], tblProductItem.CustomerSKUCode2 AS [Customer SKU Code 2],  tblProductItem.CustomerSKUCode3 AS [Customer SKU Code 3],  tblProductItem.CustomerSKUCode4 AS [Customer SKU Code 4],  tblProductItem.CustomerSKUCode5 AS [Customer SKU Code 5] FROM         tblDefLineItems INNER JOIN  tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id RIGHT OUTER JOIN    tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID LEFT OUTER JOIN   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id LEFT OUTER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCriteria, "", TextCompare: true) != 0)
			{
				text = text + " WHERE " + strCriteria;
			}
			return new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool UpdateCustomerSKUCode(List<ProductItem> objSKUList)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (ProductItem objSKU in objSKUList)
			{
				string text = "UPDATE tblProductItem SET  CustomerSKUCode = '" + objSKU.CustomerSKUCode + "', CustomerSKUCode2 = '" + objSKU.CustomerSKUCode2 + "',  CustomerSKUCode3 = '" + objSKU.CustomerSKUCode3 + "', CustomerSKUCode4 = '" + objSKU.CustomerSKUCode4 + "',  CustomerSKUCode5 = '" + objSKU.CustomerSKUCode5 + "' WHERE product_item_id = " + Conversions.ToString(objSKU.ProductItemID);
				long RecrodAffected = 0L;
				int num = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected) ? 1 : 0);
				ActivityLog activityLog = new ActivityLog();
				activityLog.TableName = "tblProductItem";
				activityLog.SQLType = "UPDATE";
				activityLog.ShopID = 0;
				activityLog.SQL = text;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}
}
