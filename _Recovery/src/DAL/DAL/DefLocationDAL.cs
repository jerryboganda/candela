using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class DefLocationDAL
{
	[DebuggerNonUserCode]
	public DefLocationDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "SELECT tblDefRacks.Rack_name AS [Location Name], tblDefRacks.Rack_id AS [RackID] FROM tblDefRacks";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0)
			{
				text = text + " where (tblDefRacks.Shop_ID = " + strCondition + "   ) ";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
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

	public bool Add(DefRackLocation obj)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblDefRacks ( Shop_ID, Rack_name, EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(obj.ShopID) + ", N'" + obj.LocationName.Trim().Replace("'", "''") + "', " + Conversions.ToString(obj.EnteredBy) + ",GetDate()) Select Ident_Current('tblDefRacks')";
			obj.RackID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefRacks ( Rack_id,Shop_ID, Rack_name, EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(obj.RackID) + "," + Conversions.ToString(obj.ShopID) + ", N'" + obj.LocationName.Trim().Replace("'", "''") + "', " + Conversions.ToString(obj.EnteredBy) + ",GetDate())";
			obj.ActivityLog.SQLType = "INSERT";
			obj.ActivityLog.TableName = "tblDefRacks";
			obj.ActivityLog.SQL = commandText;
			obj.ActivityLog.ShopID = obj.ShopID;
			UtilityDAL.BuildSQLLog(obj.ActivityLog, sqlTransaction);
			obj.ActivityLog.FormAction = "Save";
			obj.ActivityLog.LogRef = Conversions.ToString(obj.RackID);
			obj.ActivityLog.RefType = "Rack ID";
			UtilityDAL.BuildActivityLog(obj.ActivityLog, sqlTransaction);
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

	public bool Update(DefRackLocation obj)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefRacks SET  Rack_name = N'" + obj.LocationName.Trim().Replace("'", "''") + "',  EditedBy= " + Conversions.ToString(obj.EditedBy) + ",  EditedDate= GetDate() WHERE Rack_id = " + Conversions.ToString(obj.RackID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			obj.ActivityLog.SQLType = "UPDATE";
			obj.ActivityLog.TableName = "tblDefRacks";
			obj.ActivityLog.SQL = text;
			obj.ActivityLog.ShopID = obj.ShopID;
			UtilityDAL.BuildSQLLog(obj.ActivityLog, sqlTransaction);
			obj.ActivityLog.FormAction = "Update";
			obj.ActivityLog.LogRef = Conversions.ToString(obj.RackID);
			obj.ActivityLog.RefType = "Rack ID";
			UtilityDAL.BuildActivityLog(obj.ActivityLog, sqlTransaction);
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

	public bool Deleted(DefRackLocation obj)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefRacks  WHERE Rack_id = " + Conversions.ToString(obj.RackID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			obj.ActivityLog.SQLType = "DELETE";
			obj.ActivityLog.TableName = "tblDefRacks";
			obj.ActivityLog.SQL = text;
			obj.ActivityLog.ShopID = obj.ShopID;
			UtilityDAL.BuildSQLLog(obj.ActivityLog, sqlTransaction);
			obj.ActivityLog.FormAction = "Delete";
			obj.ActivityLog.LogRef = Conversions.ToString(obj.RackID);
			obj.ActivityLog.RefType = "Rack ID";
			UtilityDAL.BuildActivityLog(obj.ActivityLog, sqlTransaction);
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

	public bool ValidateDeletion(DefRackLocation obj)
	{
		try
		{
			string selectCommandText = "select * FROM tblRackAllocation WHERE Rack_id =" + Conversions.ToString(obj.RackID) + " and shopid=" + Conversions.ToString(obj.ShopID) + " and ProductItemID is not null";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			return false;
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
