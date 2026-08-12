using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopSalesReportDAL
{
	[DebuggerNonUserCode]
	public ShopSalesReportDAL()
	{
	}

	public DataTable GetShops(SecurityUser objUserInfo)
	{
		try
		{
			string selectCommandText = (objUserInfo.ShopInfo.IsReplicatedShop ? ("SELECT '(' + tblDefShops.shop_code + ')   ' + tblDefShops.Shop_Name AS Shop, tblDefShops.shop_id [Shop ID] FROM tblDefShops INNER JOIN tblDefShopGroups ON  tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id WHERE tblDefShops.shop_ID = " + Conversions.ToString(objUserInfo.ShopInfo.ShopID) + "  ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.Shop_Name") : ((objUserInfo.GroupInfo.GroupType == 1) ? "SELECT '(' + tblDefShops.shop_code + ')   ' + tblDefShops.Shop_Name AS Shop, tblDefShops.shop_id [Shop ID] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.Shop_Name" : (((objUserInfo.GroupInfo.GroupType != 2 || !objUserInfo.GroupInfo.IsSelectedShop) && 0 == 0) ? "SELECT '(' + tblDefShops.shop_code + ')   ' + tblDefShops.Shop_Name AS Shop,  tblDefShops.shop_id [Shop ID] FROM tblDefShops INNER JOIN tblDefShopGroups ON  tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id ORDER BY  tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.Shop_Name" : ("       SELECT     '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS Shop, tblDefShops.shop_id [Shop ID] FROM         tblDefShops INNER JOIN tblDefShopGroups  ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id INNER JOIN tblSecurityGroup ON tblSecurityGroupShops.Group_Id = tblSecurityGroup.GROUP_ID  WHERE     (tblSecurityGroup.GROUP_ID = (SELECT     TblSecurityUser.group_id From TblSecurityUser  WHERE      User_id = '" + Conversions.ToString(objUserInfo.UserID) + "')) ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name"))));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("Shops");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetRecords(string strSQL)
	{
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GetRecords");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetCategoriesByLineItems(string CategoryIDs)
	{
		try
		{
			string selectCommandText = " SELECT     '(' + tblDefLineItems.product_code + ')   ' + tblDefCategory.field_name AS [Category Name], tblDefCategory.category_id as [Category ID] FROM         tblDefCategory INNER JOIN      tblDefLineItems ON tblDefCategory.line_item_id = tblDefLineItems.line_item_id WHERE     (tblDefCategory.line_item_id IN  (" + CategoryIDs + ")) ORDER BY tblDefLineItems.sort_order, tblDefCategory.sort_order, tblDefCategory.field_name";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetDayWiseShopSalesReportData(DateTime fromDate, DateTime ToDate, string ShopIds, string WhereString)
	{
		try
		{
			string strSQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" SELECT LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) AS [Sale Date], SUM(tblSalesLineItems.qty) AS [Net Sale Qty],  SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) AS [Net Sale Value], SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  AS [Net Cost Value], (SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)  * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))  + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(DISTINCT ISNULL(tblSalesLineItems.product_adj_Discount, 0)))  - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)) / (CASE WHEN SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  <> 0 THEN SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) ELSE 1 END) * 100 AS GP,  SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) AS [Prod Discount],  SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) AS [Member Discount],  SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) AS [Market Discount], SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS [Adjustment Discount],  SUM (IsNull(tblSalesLineItems.product_discount_amount, 0) * IsNull(tblSalesLineItems.Qty, 0))  + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))  - SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS Discount, SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price)  - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))  + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))  - SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0))) AS [Net Sales], SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price)  - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))  + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0))  - SUM( ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS GM  FROM    tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id   WHERE  (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) >= '" + Strings.Format(fromDate.Date, "yyyy-MM-dd"), "') and "), " (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '"), Strings.Format(ToDate.Date, "yyyy-MM-dd")), "' )  "), " "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopIds, "", TextCompare: true) == 0, "", "  AND tblSalesLineItems.shop_id IN (" + ShopIds + ") ")), "  GROUP BY LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) "));
			DataTable dataTable = GetRecords(strSQL).Copy();
			if (dataTable.Rows.Count < 0)
			{
				throw new Exception("No Record Found");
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
