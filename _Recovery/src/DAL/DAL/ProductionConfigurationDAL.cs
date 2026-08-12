using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ProductionConfigurationDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private SqlDataAdapter objDA;

	public ProductionConfigurationDAL()
	{
		strSQL = string.Empty;
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			strSQL = " SELECT ConfigId AS [Configuration ID], ConfigName AS [Configuration Name], ConfigValue AS [Configuration Value] FROM tblmmConfiguration  ORDER BY [Configuration ID]";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public string GetProductionConfigurationValue(string Key)
	{
		try
		{
			strSQL = " SELECT isnull(ConfigValue,'') AS [Configuration Value] FROM tblmmConfiguration where ConfigName='" + Key + "'";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
			{
				return MyCollection.Rows[0]["Configuration Value"].ToString();
			}
			return string.Empty;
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
			objDA = null;
		}
	}

	public bool Update(ProductionConfiguration ProdConfig)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (ProductionConfiguration item in ProdConfig.SELECTEDRECORD_ARRAYLIST)
			{
				strSQL = " UPDATE tblmmConfiguration SET  configvalue = N'" + item.Config_Value + "'  WHERE configname = '" + item.Config_Name + "'";
				string commandText = strSQL;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				item.ActivityLog.SQLType = "Update";
				item.ActivityLog.TableName = "tblmmConfiguration";
				item.ActivityLog.SQL = strSQL;
				item.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
			}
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
}
