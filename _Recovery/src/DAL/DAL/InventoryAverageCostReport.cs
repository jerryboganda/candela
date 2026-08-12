using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class InventoryAverageCostReport
{
	[DebuggerNonUserCode]
	public InventoryAverageCostReport()
	{
	}

	public DataTable GetProducts(string intLineItem)
	{
		try
		{
			string selectCommandText = " SELECT  '(' + Product_code + ')  ' + item_name AS item_name, product_id FROM tblDefProducts WHERE (line_item_id In( " + intLineItem + ") AND tblDefProducts.status = 1) ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("Products");
			sqlDataAdapter.Fill(dataTable);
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

	public DataTable GetRecords(string WherString, string ShopIDs)
	{
		try
		{
			string text = " SELECT tblDefShops.shop_name AS SHOP_NAME, tblDefProducts.Product_number AS PRODUCT_CODE, tblDefProducts.item_name AS PRODUCT_NAME, SUM(tblShopProductInventory.quantity) AS SHOP_INVENTORY,  tblProductItem.Avg_Cost_Price AS AVERAGE_COST, SUM(tblShopProductInventory.quantity) * tblProductItem.Avg_Cost_Price AS AMOUNT, tblProductItem.Product_ID,tblDefProducts.number_of_pieces as [Secondary Cost] ";
			text = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: true) != 0) ? (text + " ,0 AS SecondaryCostAMOUNT") : (text + " ,SUM(tblShopProductInventory.quantity) * tblDefProducts.number_of_pieces AS SecondaryCostAMOUNT"));
			text = text + " FROM tblShopProductInventory INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefShops ON tblShopProductInventory.shop_id = tblDefShops.shop_id INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE (tblShopProductInventory.shop_id IN (" + ShopIDs + ")) AND " + WherString + " GROUP BY tblDefShops.sort_order, tblDefShops.shop_name, tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefProducts.item_name,  tblProductItem.Avg_Cost_Price, tblProductItem.Product_ID, tblDefProducts.number_of_pieces ORDER BY tblDefShops.sort_order, tblDefShops.shop_name, tblDefProducts.sort_order, tblDefProducts.Product_number ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}
}
