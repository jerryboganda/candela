using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class ProductWiseSalesProfitMarginDAL
{
	[DebuggerNonUserCode]
	public ProductWiseSalesProfitMarginDAL()
	{
	}

	public DataTable DisplayReport(string strCondition, string strReportType, bool isShowTagPrice)
	{
		try
		{
			string strSql = "";
			if (Operators.CompareString(strReportType, "Summary", TextCompare: true) == 0)
			{
				strSql = " SELECT tblDefProducts.Product_Code AS [Product Code] , tblDefProducts.item_name AS [Product Name], ";
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					strSql += "case when Sum(tblsaleslineitems.qty)   <> 0 then (SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0))   + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)))) /CONVERT(decimal(10, 3), SUM(tblSalesLineItems.qty / CASE (isnull(pur_con_factor, 0)) WHEN 0 THEN 1 ELSE pur_con_factor END)) else Sum(tblsaleslineitems.qty * tblsaleslineitems.unit_price) - (Sum(Isnull(tblsaleslineitems.product_discount_amount, 0) * Isnull(tblsaleslineitems.qty, 0))+ Sum(CASE WHEN(Isnull(tblsaleslineitems.customerdiscount, 0)=0) THEN Isnull(tblsaleslineitems.mem_discount_amount, 0) ELSE Isnull(tblsaleslineitems.customerdiscount, 0) END * Isnull(tblsaleslineitems.qty, 0)) + Sum(Isnull(tblsaleslineitems.product_mkt_discount, 0)) - Sum(Isnull(tblsaleslineitems.product_adj_discount, 0)) ) end as [Avg R. Price], ";
					strSql += " convert(decimal(10,3),SUM(tblSalesLineItems.qty/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end)) AS [Net Sale Qty], ";
				}
				else
				{
					strSql += "case when Sum(tblsaleslineitems.qty)   <> 0 then (SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0))   + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)))) /SUM(tblSalesLineItems.qty ) else Sum(tblsaleslineitems.qty * tblsaleslineitems.unit_price) - (Sum(Isnull(tblsaleslineitems.product_discount_amount, 0) * Isnull(tblsaleslineitems.qty, 0))+ Sum(CASE WHEN(Isnull(tblsaleslineitems.customerdiscount, 0)=0) THEN Isnull(tblsaleslineitems.mem_discount_amount, 0) ELSE Isnull(tblsaleslineitems.customerdiscount, 0) END * Isnull(tblsaleslineitems.qty, 0)) + Sum(Isnull(tblsaleslineitems.product_mkt_discount, 0)) - Sum(Isnull(tblsaleslineitems.product_adj_discount, 0)) ) end as [Avg R. Price], ";
					strSql += "SUM(tblSalesLineItems.qty) AS [Net Sale Qty],";
				}
				strSql += " SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) AS [Gross Sales], ";
				strSql += " SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
				strSql += " + SUM(CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0)";
				strSql += " THEN isnull(tblsaleslineitems.mem_discount_amount, 0)";
				strSql += " ELSE isnull(tblsaleslineitems.CustomerDiscount, 0)";
				strSql += " END * isnull(tblsaleslineitems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))";
				strSql += "  - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS Discount";
				strSql += " ,CASE WHEN isnull(tblSales.showtagprice, 0) = 0\tTHEN (";
				strSql += " SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (";
				strSql += " SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
				strSql += " + SUM(CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0)";
				strSql += " THEN isnull(tblsaleslineitems.mem_discount_amount, 0)";
				strSql += " ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END";
				strSql += " * isnull(tblsaleslineitems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))";
				strSql += " - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))";
				strSql += " )) ELSE ( SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (";
				strSql += " SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
				strSql += " + SUM(CASE\tWHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0)";
				strSql += " THEN isnull(tblsaleslineitems.mem_discount_amount, 0)";
				strSql += " ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END";
				strSql += " * isnull(tblsaleslineitems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))";
				strSql += " - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))";
				strSql += " )) - sum(isnull(tblsaleslineItems.vatchargedperunit, 0) *";
				strSql += " (tblSalesLineItems.qty / CASE isnull(tblSalesLineItems.pro_weight, 0)";
				strSql += " WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight\tEND\t)) END AS [Sales Amount]";
				strSql += " ,sum(isnull(tblsaleslineItems.vatchargedperunit, 0) * (";
				strSql += " tblSalesLineItems.qty / CASE isnull(tblSalesLineItems.pro_weight, 0)";
				strSql += " WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight\tEND)) AS [Tax]";
				strSql += " ,CASE WHEN isnull(tblSales.showtagprice, 0) = 0";
				strSql += " THEN SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (";
				strSql += " SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
				strSql += " + SUM(CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0)";
				strSql += " THEN isnull(tblsaleslineitems.mem_discount_amount, 0)";
				strSql += " ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END";
				strSql += " * isnull(tblsaleslineitems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))";
				strSql += " - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))";
				strSql += " ) + sum(isnull(tblsaleslineItems.vatchargedperunit, 0) * (";
				strSql += " tblSalesLineItems.qty / CASE isnull(tblSalesLineItems.pro_weight, 0)";
				strSql += " WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight\tEND ))";
				strSql += " ELSE SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (";
				strSql += " SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
				strSql += " + SUM(CASE\tWHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0)";
				strSql += " THEN isnull(tblsaleslineitems.mem_discount_amount, 0)";
				strSql += " ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END";
				strSql += " * isnull(tblsaleslineitems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))";
				strSql += " - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) END AS [Sales + Tax]";
				strSql += " ,SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS [Cost]";
				strSql += " ,CASE WHEN isnull(tblSales.showtagprice, 0) = 0";
				strSql += " THEN SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (";
				strSql += " SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
				strSql += " + SUM(CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0)";
				strSql += " THEN isnull(tblsaleslineitems.mem_discount_amount, 0)";
				strSql += " ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END";
				strSql += " * isnull(tblsaleslineitems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))";
				strSql += " - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))";
				strSql += " ) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)";
				strSql += " ELSE SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (";
				strSql += " SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
				strSql += " + sum(isnull(tblsaleslineItems.vatchargedperunit, 0) * (";
				strSql += " tblSalesLineItems.qty / CASE isnull(tblSalesLineItems.pro_weight, 0)";
				strSql += " WHEN 0 THEN 1 ELSE tblSalesLineItems.pro_weight END\t))";
				strSql += " + SUM(CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0)";
				strSql += " THEN isnull(tblsaleslineitems.mem_discount_amount, 0)";
				strSql += " ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END";
				strSql += " * isnull(tblsaleslineitems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))";
				strSql += " ) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) END AS [Gross Margin],";
				strSql += " tblDefProducts.Product_ID ";
				strSql += " FROM         tblSales INNER JOIN ";
				strSql += " tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN";
				strSql += " tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID Inner Join";
				strSql += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id";
				strSql += " INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.Product_Item_ID ";
				strSql = strSql + " WHERE " + strCondition + " GROUP BY tblDefProducts.Product_Code , tblDefProducts.item_name,tblDefProducts.Product_ID, tblSales.ShowTagPrice ";
			}
			else if (Operators.CompareString(strReportType, "Detail", TextCompare: true) == 0)
			{
				strSql = "SELECT tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code],    tblDefProducts.Item_Name AS [Product Name], tblSales.sale_date AS [Sale Date],  ";
				strSql = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Show_Pack_In_Reports").ToUpper(), "TRUE", TextCompare: true) != 0) ? (strSql + "SUM(tblSalesLineItems.qty) AS [Net Sale Qty],") : (strSql + " convert(decimal(10,3),SUM(tblSalesLineItems.qty/case (isnull(pur_con_factor,0)) When 0  then 1  else pur_con_factor end)) AS [Net Sale Qty], "));
				strSql = strSql + " SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) AS [Net Sale Value],   SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS [Net Cost Value],   (SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) -   (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) +   SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) -   SUM(DISTINCT ISNULL(tblSalesLineItems.product_adj_Discount, 0))) -   SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)) /   (CASE WHEN SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  <> 0 THEN   SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)   ELSE 1 END) * 100 AS GP,   SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) AS [Prod Discount],   SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) AS [Member Discount],  SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) AS [Invoice Discount],   SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS [Adjustment Discount],   SUM (IsNull(tblSalesLineItems.product_discount_amount, 0) * IsNull(tblSalesLineItems.Qty, 0)) +   SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) +   SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) -   SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS Discount,   SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) -   (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) +   SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0))) AS [Net Sales],   SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) -   (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) +   SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) +   SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0))) -   SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS GM  FROM    tblSales  INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id  AND tblSales.shop_id = tblSalesLineItems.shop_id  INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_Id = tblProductItem.Product_Item_Id  INNER JOIN tblDefSizes ON tblProductItem.Size_Id = tblDefSizes.Size_Id  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_Id = tblDefCombinitions.Combinition_Id  INNER JOIN tblDefProducts ON tblProductItem.Product_id = tblDefProducts.Product_Id  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.Product_Item_ID  WHERE " + strCondition + " GROUP BY tblDefProducts.Product_Code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code, tblDefProducts.Item_Name,  tblSales.sale_date";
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
