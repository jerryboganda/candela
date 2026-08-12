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
public class ATSDailyWiseReconciliationDal
{
	[DebuggerNonUserCode]
	public ATSDailyWiseReconciliationDal()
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

	public DataTable GetRecords(DateTime ToDate, string ShopId, string StrCriteria = "Nothing")
	{
		DataTable dataTable = new DataTable();
		string[] array = Strings.Split(ShopId, ",", -1, CompareMethod.Text);
		bool flag = false;
		try
		{
			string[] array2 = array;
			foreach (string value in array2)
			{
				StringBuilder stringBuilder = new StringBuilder();
				SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "SP_DailyReconciliation";
				sqlCommand.Connection = connection;
				sqlCommand.CommandTimeout = 500;
				sqlCommand.Parameters.Add("@todate", SqlDbType.DateTime);
				sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int);
				sqlCommand.Parameters.Add("@StrCriteria", SqlDbType.NVarChar, 4000);
				sqlCommand.Parameters["@todate"].Value = ToDate.AddDays(-1.0);
				sqlCommand.Parameters["@ShopId"].Value = value;
				sqlCommand.Parameters["@StrCriteria"].Value = StrCriteria;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				DataTable dataTable2 = new DataTable("GetRecords");
				sqlDataAdapter.Fill(dataTable2);
				if (flag)
				{
					if (dataTable2.Rows.Count > 0)
					{
						dataTable.ImportRow(dataTable2.Rows[0]);
					}
				}
				else
				{
					dataTable = dataTable2;
				}
				flag = true;
			}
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
}
