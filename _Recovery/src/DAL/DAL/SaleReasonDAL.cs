using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SaleReasonDAL
{
	[DebuggerNonUserCode]
	public SaleReasonDAL()
	{
	}

	public bool IsValidateForSave(SaleReason objSaleReason)
	{
		try
		{
			string commandText = "SELECT      ReasonDescription FROM         TblDefReturnReasons  WHERE ReasonDescription = N'" + objSaleReason.SaleReasonName.Replace("'", "''") + "' AND ReasonID <> '" + Conversions.ToString(objSaleReason.SaleReasonId) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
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

	/// <summary>
	/// </summary>
	/// <param name="objSaleReason"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(SaleReason objSaleReason)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblSaleslineitems  WHERE ReasonID = '" + Conversions.ToString(objSaleReason.SaleReasonId) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSaleslineitems)");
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

	public bool Add(SaleReason objSaleReason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO TblDefReturnReasons ( ReasonDescription, sort_order, EnteredBy, EnteredDate)  VALUES ( N'" + objSaleReason.SaleReasonName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objSaleReason.SortOrder) + "'," + Conversions.ToString(objSaleReason.EnteredBy) + ", GetDate())  Select Ident_Current('TblDefReturnReasons')";
			objSaleReason.SaleReasonId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO TblDefReturnReasons ( ReasonID, ReasonDescription, sort_order, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objSaleReason.SaleReasonId) + ", N'" + objSaleReason.SaleReasonName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objSaleReason.SortOrder) + "', " + Conversions.ToString(objSaleReason.EnteredBy) + ", GetDate()) ";
			objSaleReason.ActivityLog.SQLType = "INSERT";
			objSaleReason.ActivityLog.TableName = "TblDefReturnReasons";
			objSaleReason.ActivityLog.SQL = commandText;
			objSaleReason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSaleReason.ActivityLog, sqlTransaction);
			objSaleReason.ActivityLog.FormAction = "Save";
			objSaleReason.ActivityLog.LogRef = Conversions.ToString(objSaleReason.SaleReasonId);
			objSaleReason.ActivityLog.RefType = "Reason ID";
			UtilityDAL.BuildActivityLog(objSaleReason.ActivityLog, sqlTransaction);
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
	/// <param name="objSaleReason"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(SaleReason objSaleReason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE TblDefReturnReasons SET  ReasonDescription = N'" + objSaleReason.SaleReasonName.Trim().Replace("'", "''") + "',  sort_order = '" + Conversions.ToString(objSaleReason.SortOrder) + "',   EditedBy= " + Conversions.ToString(objSaleReason.EditedBy) + ",  EditedDate= GetDate() WHERE ReasonID = " + Conversions.ToString(objSaleReason.SaleReasonId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objSaleReason.ActivityLog.SQLType = "UPDATE";
			objSaleReason.ActivityLog.TableName = "TblDefReturnReasons";
			objSaleReason.ActivityLog.SQL = text;
			objSaleReason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSaleReason.ActivityLog, sqlTransaction);
			objSaleReason.ActivityLog.FormAction = "Update";
			objSaleReason.ActivityLog.LogRef = Conversions.ToString(objSaleReason.SaleReasonId);
			objSaleReason.ActivityLog.RefType = "Reason ID";
			UtilityDAL.BuildActivityLog(objSaleReason.ActivityLog, sqlTransaction);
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

	public bool Deleted(SaleReason objSaleReason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefReturnReasons  WHERE ReasonID = " + Conversions.ToString(objSaleReason.SaleReasonId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objSaleReason.ActivityLog.SQLType = "DELETE";
			objSaleReason.ActivityLog.TableName = "TblDefReturnReasons";
			objSaleReason.ActivityLog.SQL = text;
			objSaleReason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSaleReason.ActivityLog, sqlTransaction);
			objSaleReason.ActivityLog.FormAction = "Delete";
			objSaleReason.ActivityLog.LogRef = Conversions.ToString(objSaleReason.SaleReasonId);
			objSaleReason.ActivityLog.RefType = "ReasonID";
			UtilityDAL.BuildActivityLog(objSaleReason.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     ReasonID [Reason ID], ReasonDescription [SaleReasonName], sort_order [Sort Order],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         TblDefReturnReasons  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = TblDefReturnReasons.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = TblDefReturnReasons.editedby  ORDER BY sort_order, ReasonDescription ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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
}
