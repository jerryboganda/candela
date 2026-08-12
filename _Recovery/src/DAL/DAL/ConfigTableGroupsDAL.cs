using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ConfigTableGroupsDAL
{
	[DebuggerNonUserCode]
	public ConfigTableGroupsDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT [GroupId] , [GroupName] , [GroupCode] , [IsActive] , [SortOrder]  FROM         tblTableGroups ORDER BY SortOrder, GroupName ";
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

	public bool Delete(ConfigTableGroups objConfigTableGroups)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "DELETE FROM tblTableGroups WHERE GroupId = " + Conversions.ToString(objConfigTableGroups.GroupId);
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

	public bool Update(ConfigTableGroups objConfigTableGroups)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE tblTableGroups SET  GroupName = N'" + objConfigTableGroups.GroupName.Trim().Replace("'", "''") + "',  GroupCode = N'" + objConfigTableGroups.GroupCode.Trim().Replace("'", "''") + "',   IsActive = '" + Conversions.ToString(objConfigTableGroups.IsActive) + "',   SortOrder = '" + Conversions.ToString(objConfigTableGroups.SortOrder) + "'   WHERE GroupId = " + Conversions.ToString(objConfigTableGroups.GroupId);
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

	public bool Add(ConfigTableGroups objConfigTablesGroups)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblTableGroups ( [GroupName] , [GroupCode] , [IsActive] , [SortOrder])  VALUES ( '" + objConfigTablesGroups.GroupName.Trim().Replace("'", "''") + "', N'" + objConfigTablesGroups.GroupCode.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objConfigTablesGroups.IsActive) + "', '" + Conversions.ToString(objConfigTablesGroups.SortOrder) + "') ";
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

	public bool IsValidateForSave(ConfigTableGroups objConfigTablesGroups)
	{
		try
		{
			string commandText = "SELECT      GroupName, GroupCode FROM         tblTableGroups  WHERE GroupName = N'" + objConfigTablesGroups.GroupName.Replace("'", "''") + "' AND GroupId <> '" + Conversions.ToString(objConfigTablesGroups.GroupId) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     GroupName, GroupCode FROM         tblTableGroups  WHERE GroupCode = N'" + objConfigTablesGroups.GroupCode.Replace("'", "''") + "'  AND GroupId <> '" + Conversions.ToString(objConfigTablesGroups.GroupId) + "'";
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

	public bool IsValidateForDelete(ConfigTableGroups objConfigTablesGroups)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblTables  WHERE TableGroupId = '" + Conversions.ToString(objConfigTablesGroups.GroupId) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblTables)");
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
