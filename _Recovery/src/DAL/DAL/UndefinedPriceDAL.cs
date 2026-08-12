using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class UndefinedPriceDAL
{
	[DebuggerNonUserCode]
	public UndefinedPriceDAL()
	{
	}

	public DataTable GetUndefinedPrice()
	{
		try
		{
			DataTable dataTable = new DataTable();
			string text = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: true) != 0) ? "SELECT tblDefLineItems.field_name AS [Line Item], tblDefProducts.item_name AS [Product Name],  dbo.tblDefProducts.Product_number AS [Product Number], tblDefSizes.field_code AS [Size Code],  " : "SELECT tblDefLineItems.field_name AS [Line Item], tblDefProducts.item_name AS [Product Name],  case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Number], tblDefSizes.field_code AS [Size Code],  ");
			text += " tblDefCombinitions.field_code AS [Combination Code]    FROM tblDefLineItems  INNER JOIN tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id   INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID     INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id   INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  LEFT OUTER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id    WHERE tblDefProductPrice.product_price Is NULL  ORDER BY tblDefLineItems.sort_order, tblDefProducts.sort_order, tblDefProducts.Product_number,   tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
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
