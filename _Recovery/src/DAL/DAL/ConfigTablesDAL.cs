using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ConfigTablesDAL
{
	[DebuggerNonUserCode]
	public ConfigTablesDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT [TableId] , [TableGroupId] , [TableName] , [TableCode],[No_Of_Persons] as [No. Of Persons] , [IsActive] , [SortOrder]   FROM         tblTables ORDER BY SortOrder, TableName ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public bool Delete(ConfigTables objConfigTables)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "DELETE FROM tblTables WHERE TableId = " + Conversions.ToString(objConfigTables.TableId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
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

	public bool Update(ConfigTables objConfigTables)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE tblTables SET  TableGroupId = '" + Conversions.ToString(objConfigTables.TableGroupId) + "',  TableCode = N'" + objConfigTables.TableCode.Trim().Replace("'", "''") + "',  TableName = N'" + objConfigTables.TableName.Trim().Replace("'", "''") + "',   IsActive = '" + Conversions.ToString(objConfigTables.IsActive) + "',   SortOrder = '" + Conversions.ToString(objConfigTables.SortOrder) + "',   No_Of_Persons = " + Conversions.ToString(objConfigTables.NoOfPersons) + "   WHERE TableId = " + Conversions.ToString(objConfigTables.TableId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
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

	public bool Add(ConfigTables objConfigTables)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblTables ( [TableGroupId] , [TableCode] , [TableName] , [IsActive] , [SortOrder],[No_Of_Persons])  VALUES ( '" + Conversions.ToString(objConfigTables.TableGroupId) + "', N'" + objConfigTables.TableCode.Trim().Replace("'", "''") + "', N'" + objConfigTables.TableName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objConfigTables.IsActive) + "', '" + Conversions.ToString(objConfigTables.SortOrder) + "', " + Conversions.ToString(objConfigTables.NoOfPersons) + ") ";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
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

	public bool IsValidateForSave(ConfigTables objConfigTables)
	{
		try
		{
			string commandText = "SELECT      TableName, TableCode FROM         tblTables  WHERE TableName = N'" + objConfigTables.TableName.Replace("'", "''") + "' AND TableId <> '" + Conversions.ToString(objConfigTables.TableId) + "' AND TableGroupId = '" + Conversions.ToString(objConfigTables.TableGroupId) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     TableName, TableCode FROM         tblTables  WHERE TableCode = N'" + objConfigTables.TableCode.Replace("'", "''") + "'  AND TableId <> '" + Conversions.ToString(objConfigTables.TableId) + "' AND TableGroupId = '" + Conversions.ToString(objConfigTables.TableGroupId) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			else if (sqlDataReader.HasRows)
			{
				throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidateForDelete(ConfigTables objConfigTables)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblSalesHolding  WHERE TableId = '" + Conversions.ToString(objConfigTables.TableId) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSalesHolding)");
				}
			}
			commandText = "SELECT     *   FROM         tblSales  WHERE TableId = '" + Conversions.ToString(objConfigTables.TableId) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSales)");
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
