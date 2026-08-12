using System;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class rptShopWiseSalesReportDal
{
	[DebuggerNonUserCode]
	public rptShopWiseSalesReportDal()
	{
	}

	public DataTable GetRecords(DateTime fromDate, DateTime ToDate, string ShopIds, string WhereString)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" SELECT DISTINCT sales.shopname [Shop Name], isnull(SUM(sales.salesqty), 0) AS [Sales Qty], isnull(SUM(sales.salesamount), 0) AS [Sales Value], ");
			stringBuilder.AppendLine(" isnull(SUM(sales.returnqty), 0) AS [Return Qty], isnull(SUM(sales.returnamount), 0) AS [Return Value], SUM(sales.Discount) AS [Product Discount],  ");
			stringBuilder.AppendLine(" SUM(sales.Mem_Discount) AS [Member Discount], SUM(sales.mark_discount) AS [Market Discount], SUM(sales.adjustment_amount) AS [Adj Discount], 0.0 as [Total Discount], ");
			stringBuilder.AppendLine(" 0.0 as [Net Sale], 0.0 as [Net Value] FROM         (SELECT     tblsales.sale_id, tblSales.shop_id, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS ShopName, ");
			stringBuilder.AppendLine("  CASE WHEN isnull(tblsaleslineitems.qty, 0) >= 0 THEN (isnull(tblsaleslineitems.qty, 0)) END AS SalesQty, ");
			stringBuilder.AppendLine(" CASE WHEN isnull(tblsaleslineitems.qty, 0) >= 0 THEN (tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty), 0)) ");
			stringBuilder.AppendLine(" END AS SalesAmount, CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0)) END AS ReturnQty, ");
			stringBuilder.AppendLine(" CASE WHEN isnull(tblsaleslineitems.qty, 0) < 0 THEN (isnull(tblsaleslineitems.qty, 0) * tblsaleslineitems.unit_price) END AS ReturnAmount, ");
			stringBuilder.AppendLine(" isnull(tblsaleslineitems.product_discount_amount, 0) * isnull(tblsaleslineitems.qty, 0) AS Discount, ");
			stringBuilder.AppendLine(" isnull(tblsaleslineitems.mem_discount_amount, 0) * isnull(tblsaleslineitems.qty, 0) AS Mem_Discount, ");
			stringBuilder.AppendLine(" (isnull(tblsaleslineitems.product_mkt_Discount, 0)) AS mark_discount, (isnull(tblsaleslineitems.product_adj_Discount, 0))");
			stringBuilder.AppendLine(" AS adjustment_amount, tblSales.Sale_date ");
			stringBuilder.AppendLine(" FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN ");
			stringBuilder.AppendLine(" tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND ");
			stringBuilder.AppendLine(" tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN ");
			stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON  ");
			stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ");
			stringBuilder.AppendLine(" Where  tblsales.shop_id IN(" + ShopIds + ")");
			stringBuilder.AppendLine(" AND tblDefProductPrice.End_date Is Null");
			stringBuilder.AppendLine($" AND {WhereString} ");
			if (stringBuilder.Length == 0)
			{
				stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsales.sale_Date, tblsales.sale_id");
			}
			else
			{
				stringBuilder.AppendLine(" And  LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '" + ToDate.Date.ToString("yyyy-MM-dd") + "' And Left(CONVERT(VarChar, tblSales.Sale_date, 120), 10) >= '" + fromDate.Date.ToString("yyyy-MM-dd") + "'");
				stringBuilder.AppendLine(" )Sales Group by shopname order by shopname ");
			}
			DataTable records = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
			records.Columns["Total Discount"].Expression = "isnull([" + records.Columns["Product Discount"].ColumnName + "],0) + isnull([" + records.Columns["Member Discount"].ColumnName + "],0) + isnull([" + records.Columns["Market Discount"].ColumnName + "],0) - isnull([" + records.Columns["Adj Discount"].ColumnName + "],0)";
			records.Columns["Net Sale"].Expression = "isnull([" + records.Columns["Sales Qty"].ColumnName + "],0) + isnull([" + records.Columns["Return Qty"].ColumnName + "],0)";
			records.Columns["Net Value"].Expression = "isnull([" + records.Columns["Sales Value"].ColumnName + "],0) + isnull([" + records.Columns["Return Value"].ColumnName + "],0)  - isnull([" + records.Columns["Total Discount"].ColumnName + "],0)";
			DataRow dataRow = records.NewRow();
			object objectValue = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Sales Qty])", ""));
			dataRow["Sales Qty"] = RuntimeHelpers.GetObjectValue(objectValue);
			object objectValue2 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Sales Value])", ""));
			dataRow["Sales Value"] = RuntimeHelpers.GetObjectValue(objectValue2);
			object objectValue3 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Return Qty])", ""));
			dataRow["Return Qty"] = RuntimeHelpers.GetObjectValue(objectValue3);
			object objectValue4 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Return Value])", ""));
			dataRow["Return Value"] = RuntimeHelpers.GetObjectValue(objectValue4);
			object objectValue5 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Product Discount])", ""));
			dataRow["Product Discount"] = RuntimeHelpers.GetObjectValue(objectValue5);
			object objectValue6 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Member Discount])", ""));
			dataRow["Member Discount"] = RuntimeHelpers.GetObjectValue(objectValue6);
			object objectValue7 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Market Discount])", ""));
			dataRow["Market Discount"] = RuntimeHelpers.GetObjectValue(objectValue7);
			object objectValue8 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Adj Discount])", ""));
			dataRow["Adj Discount"] = RuntimeHelpers.GetObjectValue(objectValue8);
			object objectValue9 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Total Discount])", ""));
			dataRow["Total Discount"] = RuntimeHelpers.GetObjectValue(objectValue9);
			object objectValue10 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Net Sale])", ""));
			dataRow["Net Sale"] = RuntimeHelpers.GetObjectValue(objectValue10);
			object objectValue11 = RuntimeHelpers.GetObjectValue(records.Compute("SUM([Net Value])", ""));
			dataRow["Net Value"] = RuntimeHelpers.GetObjectValue(objectValue11);
			records.Rows.Add(dataRow);
			return records;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
