using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class ProductWiseSalesProfitMarginDALMC
{
	[DebuggerNonUserCode]
	public ProductWiseSalesProfitMarginDALMC()
	{
	}

	public DataTable DisplayReport(string strCondition, string strReportType)
	{
		try
		{
			string strSql = "";
			if (Operators.CompareString(strReportType, "Summary", TextCompare: true) == 0)
			{
				strSql = " SELECT tblDefProducts.Product_Code AS [Product Code] , tblDefProducts.item_name AS [Product Name], ";
				strSql = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: true) != 0) ? (strSql + "SUM(tblSalesLineItems.qty) AS [Net Sale Qty],") : (strSql + " convert(decimal(10,3),SUM(tblSalesLineItems.qty/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end)) AS [Net Sale Qty], "));
				strSql += " SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) AS [Gross Sales],  SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))     + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))     + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS Discount,  SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))   + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) AS [Net Sales],   SUM((tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)/isnull(tblsaleslineitems.exchange_rate,1)) AS [Cost],  SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))   + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)))   - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) / ISNULL(tblSalesLineItems.Exchange_Rate, 1) AS [Gross Margin],  ";
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					strSql += "(SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))   + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)))) * isnull(tblSaleslineItems.exchange_rate,1) AS [Net Sales ],";
					strSql += " (SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost))   AS [Cost ],";
					strSql += " (SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))   + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)))) * ISNULL(tblSalesLineItems.Exchange_Rate, 1)   - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  AS [Gross Margin ],";
				}
				strSql = strSql + " tblDefProducts.Product_ID FROM         tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID Inner Join tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id WHERE " + strCondition + " GROUP BY tblDefProducts.Product_Code , tblDefProducts.item_name,tblDefProducts.Product_ID,tblSalesLineItems.exchange_rate  ";
			}
			else if (Operators.CompareString(strReportType, "Detail", TextCompare: true) == 0)
			{
				strSql = "SELECT tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code],    tblDefProducts.Item_Name AS [Product Name], tblSales.sale_date AS [Sale Date],  ";
				strSql = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: true) != 0) ? (strSql + "SUM(tblSalesLineItems.qty) AS [Net Sale Qty],") : (strSql + " convert(decimal(10,3),SUM(tblSalesLineItems.qty/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end)) AS [Net Sale Qty], "));
				strSql += " SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) AS [Net Sale Value],   SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS [Net Cost Value],   (SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) -   (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) -   SUM(DISTINCT ISNULL(tblSalesLineItems.product_adj_Discount, 0))) -   SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)) /   (CASE WHEN SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  <> 0 THEN   SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)   ELSE 1 END) * 100 AS GP,   SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) AS [Prod Discount],   SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) AS [Member Discount],  SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) AS [Invoice Discount],   SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS [Adjustment Discount],   SUM (IsNull(tblSalesLineItems.product_discount_amount, 0) * IsNull(tblSalesLineItems.Qty, 0)) +   SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) -   SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS Discount,   SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) -   (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0))) AS [Net Sales],   SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) -   (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0))) -   SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS GM ";
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					strSql += ", (SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))   + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)))) * sum(isnull(tblSaleslineItems.exchange_rate,1)) AS [Net Sales ],(SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) ) * SUM(ISNULL(tblSalesLineItems.Exchange_Rate, 1)) AS [Net Cost Value ],(SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))  + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)))  - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)) * SUM(ISNULL(tblSalesLineItems.Exchange_Rate, 1)) AS [Gross Margin]";
				}
				strSql = strSql + " FROM    tblSales  INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id  AND tblSales.shop_id = tblSalesLineItems.shop_id  INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_Id = tblProductItem.Product_Item_Id  INNER JOIN tblDefSizes ON tblProductItem.Size_Id = tblDefSizes.Size_Id  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_Id = tblDefCombinitions.Combinition_Id  INNER JOIN tblDefProducts ON tblProductItem.Product_id = tblDefProducts.Product_Id  WHERE " + strCondition + " GROUP BY tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code, tblDefProducts.Item_Name,  tblSales.sale_date";
			}
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable(strSql);
			dataTable.Columns.Add(new DataColumn("Profit %", typeof(double)));
			dataTable.Columns["Profit %"].SetOrdinal(checked(dataTable.Columns.Count - 2));
			dataTable.Columns.Add(new DataColumn("% Share", typeof(double)));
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
}
