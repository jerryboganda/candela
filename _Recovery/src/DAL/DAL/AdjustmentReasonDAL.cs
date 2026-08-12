using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class AdjustmentReasonDAL
{
	[DebuggerNonUserCode]
	public AdjustmentReasonDAL()
	{
	}

	/// <summary>
	/// </summary>
	/// <param name="objSaleReason"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(SaleAdjustmentReason objSaleReason)
	{
		try
		{
			string commandText = "SELECT      ReasonDescription FROM         TblDefAdjustmentReason  WHERE ReasonDescription = N'" + objSaleReason.AdjustmentReasonName.Replace("'", "''") + "' AND ReasonID <> " + Conversions.ToString(objSaleReason.AdjustmentReasonId) + " ";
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

	public bool IsValidateForDelete(SaleAdjustmentReason objAdjustmentReason)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblSales WHERE AdjustmentReasonId = " + Conversions.ToString(objAdjustmentReason.AdjustmentReasonId) + "";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentInvoiceExist);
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

	public bool Add(SaleAdjustmentReason objSaleReason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO TblDefAdjustmentReason(ReasonDescription, sort_order, EnteredBy, EnteredDate)  VALUES ( N'" + objSaleReason.AdjustmentReasonName.Trim().Replace("'", "''") + "', " + Conversions.ToString(objSaleReason.SortOrder) + "," + Conversions.ToString(objSaleReason.EnteredBy) + ", GetDate())  Select Ident_Current('TblDefAdjustmentReason')";
			objSaleReason.AdjustmentReasonId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO TblDefAdjustmentReason ( ReasonID, ReasonDescription, sort_order, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objSaleReason.AdjustmentReasonId) + ", N'" + objSaleReason.AdjustmentReasonName.Trim().Replace("'", "''") + "', " + Conversions.ToString(objSaleReason.SortOrder) + ", " + Conversions.ToString(objSaleReason.EnteredBy) + ", GetDate()) ";
			objSaleReason.ActivityLog.SQLType = "INSERT";
			objSaleReason.ActivityLog.TableName = "TblDefAdjustmentReason";
			objSaleReason.ActivityLog.SQL = commandText;
			objSaleReason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSaleReason.ActivityLog, sqlTransaction);
			objSaleReason.ActivityLog.FormAction = "Save";
			objSaleReason.ActivityLog.LogRef = Conversions.ToString(objSaleReason.AdjustmentReasonId);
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

	public bool Update(SaleAdjustmentReason objAdjReason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE TblDefAdjustmentReason SET  ReasonDescription = N'" + objAdjReason.AdjustmentReasonName.Trim().Replace("'", "''") + "',  sort_order = " + Conversions.ToString(objAdjReason.SortOrder) + ",   EditedBy= " + Conversions.ToString(objAdjReason.EditedBy) + ",  EditedDate= GetDate() WHERE ReasonID = " + Conversions.ToString(objAdjReason.AdjustmentReasonId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objAdjReason.ActivityLog.SQLType = "UPDATE";
			objAdjReason.ActivityLog.TableName = "TblDefAdjustmentReason";
			objAdjReason.ActivityLog.SQL = text;
			objAdjReason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAdjReason.ActivityLog, sqlTransaction);
			objAdjReason.ActivityLog.FormAction = "Update";
			objAdjReason.ActivityLog.LogRef = Conversions.ToString(objAdjReason.AdjustmentReasonId);
			objAdjReason.ActivityLog.RefType = "Reason ID";
			UtilityDAL.BuildActivityLog(objAdjReason.ActivityLog, sqlTransaction);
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

	public bool Deleted(SaleAdjustmentReason objAdjReason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefAdjustmentReason  WHERE ReasonID = " + Conversions.ToString(objAdjReason.AdjustmentReasonId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objAdjReason.ActivityLog.SQLType = "DELETE";
			objAdjReason.ActivityLog.TableName = "TblDefAdjustmentReason";
			objAdjReason.ActivityLog.SQL = text;
			objAdjReason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAdjReason.ActivityLog, sqlTransaction);
			objAdjReason.ActivityLog.FormAction = "Delete";
			objAdjReason.ActivityLog.LogRef = Conversions.ToString(objAdjReason.AdjustmentReasonId);
			objAdjReason.ActivityLog.RefType = "ReasonID";
			UtilityDAL.BuildActivityLog(objAdjReason.ActivityLog, sqlTransaction);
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
			string selectCommandText = "select reasonId,reasondescription,sort_order from TblDefAdjustmentReason";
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
