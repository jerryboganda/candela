using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class PeriodicSalesReportWithSalesTaxDAL
{
	[DebuggerNonUserCode]
	public PeriodicSalesReportWithSalesTaxDAL()
	{
	}

	public DataTable GetProducts(string strSelectedLineItemIds)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name AS [Product Name],  tblDefProducts.product_id AS [Product ID]  FROM tblDefProducts  INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id   INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.product_id  INNER JOIN tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id  WHERE (tblDefProducts.status <> 0) and (tblDefLineItems.line_item_id in (" + strSelectedLineItemIds + "))  ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable DisplayReport(string strShopIds, string strStandardColors, DateTime dtFromDate, DateTime dtToDate)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = " SELECT  tblDefShops.shop_name AS [Shop], tblSales.sale_date As [Sale Date], SUM(CASE WHEN tblSalesLineItems.qty > 0 THEN tblSalesLineItems.qty END) AS [Sale Qty],  SUM(CASE WHEN tblSalesLineItems.qty > 0 THEN tblSalesLineItems.qty * tblSalesLineItems.Unit_price END) AS [Sale Value],  SUM(CASE WHEN tblSalesLineItems.qty < 0 THEN tblSalesLineItems.qty END) AS [Return Qty],  SUM(CASE WHEN tblSalesLineItems.qty < 0 THEN tblSalesLineItems.qty * tblSalesLineItems.Unit_price END) AS [Return Value],  SUM(tblSalesLineItems.qty) AS NetSaleQty, SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price)AS [Net Sale Value], Sum(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) AS [Product Discount], Sum(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) AS [Membership Discount],  Sum(  ISNULL( tblSalesLineItems.product_mkt_Discount, 0))  AS [Market Discount] ,tblSales.sale_id,  Sum( ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS [Adjustment Discount],  tblDefShops.STPercentage AS [Sales Tax], tblDefShops.ITPercentage  [Income Tax], tblDefShops.STPercentage + tblDefShops.ITPercentage AS [Total Tax] FROM    tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id INNER JOIN          tblProductItem ON tblProductItem.Product_Item_ID = tblSalesLineItems.Product_Item_ID INNER JOIN         tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN         tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN         tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN         tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id AND tblDefLineItems.line_item_id = tblDefSizes.line_item_id INNER JOIN         tblDefShops ON tblDefShops.shop_id = tblSales.shop_id AND tblDefShops.shop_id = tblSalesLineItems.shop_id inner join  tblDefProductPrice on tblProductItem.Product_Item_ID = tblDefProductPrice.Product_Item_ID  WHERE (tblSalesLineItems.shop_id IN (" + strShopIds + ")) AND (tblSales.sale_date BETWEEN '" + Strings.Format(dtFromDate, "yyyy-MM-dd 00:00:00") + "' AND '" + Strings.Format(dtToDate, "yyyy-MM-dd 23:59:59") + "') and " + strStandardColors + "  GROUP BY tblDefShops.sort_order, tblDefShops.shop_name, tblSales.sale_id , tblSales.sale_date, tblDefShops.STPercentage , tblDefShops.ITPercentage  ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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
