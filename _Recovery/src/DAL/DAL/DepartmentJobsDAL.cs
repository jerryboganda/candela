using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class DepartmentJobsDAL
{
	[DebuggerNonUserCode]
	public DepartmentJobsDAL()
	{
	}

	public bool Add(DepartmentJob objJob)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblmmDefDepartmentJobs ( LineItemId, DeptId, DeptJobName,DeptJobCode,JobCost,SortOrder, Comments, EnteredUserId, EnteredDate )  VALUES ( " + Conversions.ToString(objJob.LineItemId) + ", " + Conversions.ToString(objJob.DeptId) + ", '" + objJob.DeptJobName.Trim().Replace("'", "''") + "',N'" + objJob.DeptJobCode.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objJob.JobCost) + ", " + Conversions.ToString(objJob.SortOrder) + ", N'" + objJob.Comments.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objJob.EnteredUserId) + ", '" + Strings.Format(objJob.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "')  Select Ident_Current('tblmmDefDepartment')";
			objJob.DeptJobId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblmmDefDepartmentJobs (DeptJobId, LineItemId, DeptId, DeptJobName,DeptJobCode,JobCost,SortOrder, Comments, EnteredUserId, EnteredDate )  VALUES (" + Conversions.ToString(objJob.DeptJobId) + " " + Conversions.ToString(objJob.LineItemId) + ", " + Conversions.ToString(objJob.DeptId) + ", '" + objJob.DeptJobName.Trim().Replace("'", "''") + "',N'" + objJob.DeptJobCode.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objJob.JobCost) + ", " + Conversions.ToString(objJob.SortOrder) + ", N'" + objJob.Comments.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objJob.EnteredUserId) + ", '" + Strings.Format(objJob.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "') ";
			objJob.ActivityLog.SQLType = "INSERT";
			objJob.ActivityLog.TableName = "tblmmDefDepartmentJobs";
			objJob.ActivityLog.SQL = commandText;
			objJob.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objJob.ActivityLog, sqlTransaction);
			objJob.ActivityLog.FormAction = "Save";
			objJob.ActivityLog.LogRef = Conversions.ToString(objJob.DeptJobId);
			objJob.ActivityLog.RefType = "Dept Job Id";
			UtilityDAL.BuildActivityLog(objJob.ActivityLog, sqlTransaction);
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     tblmmDefDepartmentJobs.DeptJobId,  tblmmDefDepartmentJobs.LineItemId, tblDefLineItems.field_name [Line Item], tblmmDefDepartmentJobs.DeptId,tblmmDefDepartment.DeptName [Department],  tblmmDefDepartmentJobs.DeptJobName [Job Name],  tblmmDefDepartmentJobs.DeptJobCode [Job Code], tblmmDefDepartmentJobs.JobCost [Job Rate], tblmmDefDepartmentJobs.SortOrder, tblmmDefDepartmentJobs.Comments,  U.User_name [Entered User], tblmmDefDepartmentJobs.EnteredDate [Entered Date],TblSecurityUser.User_Name [Edited User], tblmmDefDepartmentJobs.EditedDate [Edited Date]  FROM         tblmmDefDepartmentJobs INNER JOIN  tblmmDefDepartment ON tblmmDefDepartmentJobs.DeptId = tblmmDefDepartment.DeptId INNER JOIN  tblDefLineItems ON tblmmDefDepartmentJobs.LineItemId = tblDefLineItems.line_item_id INNER JOIN  TblSecurityUser U ON tblmmDefDepartmentJobs.EnteredUserId = U.User_id Left Outer Join  TblSecurityUser ON tblmmDefDepartmentJobs.EditedUserid = TblSecurityUser.User_id " + strCondition + "  Order By tblmmDefDepartmentJobs.SortOrder ";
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

	public bool Update(DepartmentJob objJob)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblmmDefDepartmentJobs SET  LineItemId = " + Conversions.ToString(objJob.LineItemId) + ",  DeptId = " + Conversions.ToString(objJob.DeptId) + ",  DeptJobName = N'" + objJob.DeptJobName.Trim().Replace("'", "''") + "',  DeptJobCode = N'" + objJob.DeptJobCode.Trim().Replace("'", "''") + "',  SortOrder = " + Conversions.ToString(objJob.SortOrder) + ",   Comments = N'" + objJob.Comments.Trim().Replace("'", "''") + "',   JobCost = " + Conversions.ToString(objJob.JobCost) + ",  EditedUserId = " + Conversions.ToString(objJob.EditedUserId) + ",   EditedDate = '" + Strings.Format(objJob.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "'   WHERE DeptJobId = " + Conversions.ToString(objJob.DeptJobId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objJob.ActivityLog.SQLType = "UPDATE";
			objJob.ActivityLog.TableName = "tblmmDefDepartmentJobs";
			objJob.ActivityLog.SQL = text;
			objJob.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objJob.ActivityLog, sqlTransaction);
			objJob.ActivityLog.FormAction = "Update";
			objJob.ActivityLog.LogRef = Conversions.ToString(objJob.DeptJobId);
			objJob.ActivityLog.RefType = "Dept Job ID";
			UtilityDAL.BuildActivityLog(objJob.ActivityLog, sqlTransaction);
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

	public bool Deleted(DepartmentJob objJob)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblmmDefDepartmentJobs  WHERE DeptJobId = " + Conversions.ToString(objJob.DeptJobId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objJob.ActivityLog.SQLType = "DELETE";
			objJob.ActivityLog.TableName = "tblmmDefDepartmentJobs";
			objJob.ActivityLog.SQL = text;
			objJob.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objJob.ActivityLog, sqlTransaction);
			objJob.ActivityLog.FormAction = "Delete";
			objJob.ActivityLog.LogRef = Conversions.ToString(objJob.DeptJobId);
			objJob.ActivityLog.RefType = "Dept Job ID";
			UtilityDAL.BuildActivityLog(objJob.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.Number == 547)
			{
				sqlTransaction.Rollback();
				throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
			}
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

	public bool IsValidateForSave(DepartmentJob objJob)
	{
		try
		{
			string commandText = "select * from tblmmDefDepartmentJobs  WHERE DeptJobName = N'" + objJob.DeptJobName.Replace("'", "''") + "' AND DeptId = " + Conversions.ToString(objJob.DeptId) + "  AND DeptJobId <> " + Conversions.ToString(objJob.DeptJobId);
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
}
