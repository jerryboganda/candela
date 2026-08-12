using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class CardDispatchCategory
{
	[DebuggerNonUserCode]
	public CardDispatchCategory()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT id,Name,Remarks FROM tblCardDispatchCategory";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblCardDispatchCategory");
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

	public bool Add(CardDispatchCategoryModel objMbrcardDispatch)
	{
		bool result = default(bool);
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string commandText = "INSERT INTO tblCardDispatchCategory (Name , Remarks)  VALUES ( '" + objMbrcardDispatch.Name + "', N'" + objMbrcardDispatch.Remarks + "') Select Ident_Current('tblCardDispatchCategory')";
				objMbrcardDispatch.CardDispatchID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblCardDispatchCategory (id,Name , Remarks)  VALUES ( '" + Conversions.ToString(objMbrcardDispatch.CardDispatchID) + "','" + objMbrcardDispatch.Name + "', N'" + objMbrcardDispatch.Remarks + "') ";
				objMbrcardDispatch.ActivityLog.SQLType = "INSERT";
				objMbrcardDispatch.ActivityLog.TableName = "tblCardDispatchCategory";
				objMbrcardDispatch.ActivityLog.ShopID = -1;
				objMbrcardDispatch.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objMbrcardDispatch.ActivityLog, sqlTransaction);
				objMbrcardDispatch.ActivityLog.FormAction = "Insert";
				objMbrcardDispatch.ActivityLog.LogRef = Conversions.ToString(objMbrcardDispatch.CardDispatchID);
				objMbrcardDispatch.ActivityLog.RefType = "id";
				UtilityDAL.BuildActivityLog(objMbrcardDispatch.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				result = true;
				return result;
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
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool Update(CardDispatchCategoryModel objMbrcardDispatch)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblCardDispatchCategory SET  Name = '" + objMbrcardDispatch.Name + "',  Remarks = '" + objMbrcardDispatch.Remarks + "'  WHERE id = '" + Conversions.ToString(objMbrcardDispatch.CardDispatchID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objMbrcardDispatch.ActivityLog.SQLType = "UPDATE";
			objMbrcardDispatch.ActivityLog.TableName = "tblCardDispatchCategory";
			objMbrcardDispatch.ActivityLog.SQL = text;
			objMbrcardDispatch.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMbrcardDispatch.ActivityLog, sqlTransaction);
			objMbrcardDispatch.ActivityLog.FormAction = "Update";
			objMbrcardDispatch.ActivityLog.LogRef = Conversions.ToString(objMbrcardDispatch.CardDispatchID);
			objMbrcardDispatch.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMbrcardDispatch.ActivityLog, sqlTransaction);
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

	public bool Deleted(CardDispatchCategoryModel objMbrcardDispatch)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblCardDispatchCategory  WHERE id = '" + Conversions.ToString(objMbrcardDispatch.CardDispatchID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objMbrcardDispatch.ActivityLog.SQLType = "DELETE";
			objMbrcardDispatch.ActivityLog.TableName = "tblCardDispatchCategory";
			objMbrcardDispatch.ActivityLog.ShopID = -1;
			objMbrcardDispatch.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objMbrcardDispatch.ActivityLog, sqlTransaction);
			objMbrcardDispatch.ActivityLog.FormAction = "Delete";
			objMbrcardDispatch.ActivityLog.LogRef = Conversions.ToString(objMbrcardDispatch.CardDispatchID);
			objMbrcardDispatch.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMbrcardDispatch.ActivityLog, sqlTransaction);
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
