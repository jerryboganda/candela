using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SearchProductDAL
{
	private SqlConnection _con;

	private string sqlConnectionString;

	[DebuggerNonUserCode]
	public SearchProductDAL()
	{
	}

	public bool Add(Area objArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			objArea.CityAreaID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objArea.ActivityLog.SQLType = "INSERT";
			objArea.ActivityLog.TableName = "TblDefCities";
			objArea.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objArea.ActivityLog, sqlTransaction);
			objArea.ActivityLog.FormAction = "Save";
			UtilityDAL.BuildActivityLog(objArea.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="objArea"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(Area objArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objArea.ActivityLog.SQLType = "UPDATE";
			objArea.ActivityLog.TableName = "TblDefCityAreas";
			objArea.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objArea.ActivityLog, sqlTransaction);
			objArea.ActivityLog.FormAction = "Update";
			UtilityDAL.BuildActivityLog(objArea.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Deleted(Area objArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objArea.ActivityLog.SQLType = "DELETE";
			objArea.ActivityLog.TableName = "TblDefCityAreas";
			objArea.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objArea.ActivityLog, sqlTransaction);
			objArea.ActivityLog.FormAction = "Delete";
			UtilityDAL.BuildActivityLog(objArea.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString());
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

	public bool ConnectToServer(SearchProduct objSearchProduct)
	{
		try
		{
			sqlConnectionString = "Password=" + objSearchProduct.Password + ";Persist Security Info=True;User ID=" + objSearchProduct.UserName + ";Initial Catalog=" + objSearchProduct.DBName + ";Data Source=" + objSearchProduct.ServerName + "";
			SqlConnection sqlConnection = new SqlConnection(sqlConnectionString);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetProductDetails(long lngProductItemId, SearchProduct objSearchProduct, int ShopId = 0)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string strSql = " select allowedshopids  from tblAllowShopstoSearchProducts  where shop_id =  " + Conversions.ToString(ShopId);
			DataTable dataTable2 = new DALReports().GetDataTable(strSql);
			string text = default(string);
			if (dataTable2.Rows.Count > 0)
			{
				text = dataTable2.Rows[0][0].ToString();
			}
			strSql = "SELECT tblDefShops.shop_name, tblDefShops.phone1, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblDefProducts.item_name AS ProductName, tblDefSizes.field_name AS ProductSize, tblDefCombinitions.field_name AS Colour, tblShopProductInventory.quantity AS Quantity FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefShops ON tblShopProductInventory.shop_id = tblDefShops.shop_id Where (tblDefProducts.Status = 1) And (tblProductItem.product_item_id = " + Conversions.ToString(lngProductItemId) + ") And (tblShopProductInventory.quantity > 0)";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
			{
				strSql = strSql + " and tblDefShops.shop_id in (" + text.ToString() + "," + Conversions.ToString(ShopId) + " )   ";
			}
			strSql += " ORDER BY tblDefShops.shop_type, tblDefShops.city_id, tblDefShops.sort_order, tblDefShops.shop_name, tblDefProducts.sort_order, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code ";
			string selectConnectionString = "Password=" + objSearchProduct.Password + ";Persist Security Info=True;User ID=" + objSearchProduct.UserName + ";Initial Catalog=" + objSearchProduct.DBName + ";Data Source=" + objSearchProduct.ServerName + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSql, selectConnectionString);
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
