using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class AtsInventorySnapshotDal
{
	[DebuggerNonUserCode]
	public AtsInventorySnapshotDal()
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

	public DataTable GetRecords(DateTime ToDate, int ShopId, string StrCriteria = "Nothing", string ProcedureType = "Old", bool ApplyFormat = false, string ShopBasePrice = "N")
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.StoredProcedure;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProcedureType, "New", TextCompare: true) == 0)
				{
					sqlCommand.CommandText = "sp_stock_new";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProcedureType, "PhyAudit", TextCompare: true) == 0)
				{
					sqlCommand.CommandText = "sp_stock_for_PhysicalAudit";
				}
				else
				{
					sqlCommand.CommandText = "sp_stock";
				}
				sqlCommand.Connection = connection;
				sqlCommand.CommandTimeout = 2000;
				sqlCommand.Parameters.Add("@todate", SqlDbType.DateTime);
				sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int);
				sqlCommand.Parameters.Add("@StrCriteria", SqlDbType.NVarChar, 4000);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlCommand.CommandText, "sp_stock", TextCompare: true) == 0)
				{
					sqlCommand.Parameters.Add("@ShopBasePrice", SqlDbType.NVarChar, 1);
				}
				sqlCommand.Parameters["@todate"].Value = Conversions.ToString(ToDate.Date) + " 23:59:59";
				sqlCommand.Parameters["@ShopId"].Value = ShopId;
				sqlCommand.Parameters["@StrCriteria"].Value = StrCriteria;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlCommand.CommandText, "sp_stock", TextCompare: true) == 0)
				{
					sqlCommand.Parameters["@ShopBasePrice"].Value = ShopBasePrice;
				}
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				DataTable dataTable = new DataTable("GetRecords");
				sqlDataAdapter.Fill(dataTable);
				sqlCommand.Dispose();
				sqlCommand = null;
				if (ApplyFormat)
				{
					int num = 0;
					int num2 = dataTable.Columns.Count - 1;
					int num3 = num2;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						DataTable dataTable2 = dataTable;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "ProductCode", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Product Code";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "item_name", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Product Name";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "SizeName", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Size";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "ColorName", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Colour";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "closingstock", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "System Inventory";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "price", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Price";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "Amount", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Amount";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "CostRate", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Cost Price";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Columns[num].ColumnName, "CostValue", TextCompare: true) == 0)
						{
							dataTable2.Columns[num].Caption = "Cost Amount";
						}
						else
						{
							dataTable.Columns.Remove(dataTable2.Columns[num]);
							num--;
						}
						dataTable2 = null;
						num++;
						num4++;
					}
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
