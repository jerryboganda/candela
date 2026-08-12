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
public class JobTemplateDAL
{
	[DebuggerNonUserCode]
	public JobTemplateDAL()
	{
	}

	private bool Add(JobTemplate objJobTemp, SqlTransaction trans)
	{
		try
		{
			string commandText = "INSERT INTO tblmmDefJobTemplate ( TempName, TempCode, LineItemId, Comments, EnteredUserId, EnteredDate )  VALUES ( '" + objJobTemp.TempName.Trim().Replace("'", "''") + "', '" + objJobTemp.TempCode.Trim().Replace("'", "''") + "', " + Conversions.ToString(objJobTemp.LineItemId) + ",   N'" + objJobTemp.Comments.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objJobTemp.EnteredUserId) + ", '" + Strings.Format(objJobTemp.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "')  Select Ident_Current('tblmmDefJobTemplate')";
			objJobTemp.JobTempId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblmmDefJobTemplate (JobTempId, TempName, TempCode, LineItemId, Comments, EnteredUserId, EnteredDate )  VALUES ( " + Conversions.ToString(objJobTemp.JobTempId) + ", '" + objJobTemp.TempName.Trim().Replace("'", "''") + "', '" + objJobTemp.TempCode.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objJobTemp.LineItemId) + ",  N'" + objJobTemp.Comments.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objJobTemp.EnteredUserId) + ", '" + Strings.Format(objJobTemp.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "') ";
			objJobTemp.ActivityLog.SQLType = "INSERT";
			objJobTemp.ActivityLog.TableName = "tblmmDefJobTemplate";
			objJobTemp.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objJobTemp.ActivityLog, trans);
			AddDetail(objJobTemp, trans);
			objJobTemp.ActivityLog.FormAction = "Save";
			objJobTemp.ActivityLog.RefType = "Job Temp Id";
			objJobTemp.ActivityLog.LogRef = Conversions.ToString(objJobTemp.JobTempId);
			UtilityDAL.BuildActivityLog(objJobTemp.ActivityLog, trans);
			return true;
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
	}

	private bool Update(JobTemplate objJobTemp, SqlTransaction trans)
	{
		try
		{
			string text = "UPDATE tblmmDefJobTemplate SET  TempName = N'" + objJobTemp.TempName.Trim().Replace("'", "''") + "',  TempCode = N'" + objJobTemp.TempCode.Trim().Replace("'", "''") + "',  LineItemId = " + Conversions.ToString(objJobTemp.LineItemId) + " ,  Comments = N'" + objJobTemp.Comments.Trim().Replace("'", "''") + "',   EditedUserId = " + Conversions.ToString(objJobTemp.EditedUserId) + ",   EditedDate = '" + Strings.Format(objJobTemp.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "'   WHERE JobTempId = " + Conversions.ToString(objJobTemp.JobTempId);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			objJobTemp.ActivityLog.SQLType = "UPDATE";
			objJobTemp.ActivityLog.TableName = "tblmmDefJobTemplate";
			objJobTemp.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objJobTemp.ActivityLog, trans);
			text = "Delete from tblmmDefJobTemplateDetail where JobTempId = " + Conversions.ToString(objJobTemp.JobTempId) + " ";
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
			AddDetail(objJobTemp, trans);
			objJobTemp.ActivityLog.FormAction = "UPDATE";
			objJobTemp.ActivityLog.RefType = "Job Temp Id";
			objJobTemp.ActivityLog.LogRef = Conversions.ToString(objJobTemp.JobTempId);
			UtilityDAL.BuildActivityLog(objJobTemp.ActivityLog, trans);
			return true;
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
	}

	private bool AddDetail(JobTemplate objJobTemp, SqlTransaction trans)
	{
		try
		{
			foreach (JobTemplateDetail jobTemplateDetail in objJobTemp.JobTemplateDetailList)
			{
				string commandText = "INSERT INTO tblmmDefJobTemplateDetail (JobTempId,DeptId,JobId,JobCost,Comments) Values (" + Conversions.ToString(objJobTemp.JobTempId) + "," + Conversions.ToString(jobTemplateDetail.DeptId) + "," + Conversions.ToString(jobTemplateDetail.JobId) + "," + Conversions.ToString(jobTemplateDetail.JobCost) + ",N'" + jobTemplateDetail.Comments.Trim().Replace("'", "''") + "') Select Ident_Current('tblmmDefDepartment')";
				jobTemplateDetail.JobTempDId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblmmDefJobTemplateDetail ( JobTempDId ,JobTempId,DeptId,JobId,JobCost,Comments) Values (" + Conversions.ToString(jobTemplateDetail.JobTempDId) + "," + Conversions.ToString(objJobTemp.JobTempId) + "," + Conversions.ToString(jobTemplateDetail.DeptId) + "," + Conversions.ToString(jobTemplateDetail.JobId) + "," + Conversions.ToString(jobTemplateDetail.JobCost) + ",N'" + objJobTemp.Comments.Trim().Replace("'", "''") + "')";
				jobTemplateDetail.ActivityLog.SQLType = "INSERT";
				jobTemplateDetail.ActivityLog.TableName = "tblmmDefJobTemplateDetail";
				jobTemplateDetail.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(jobTemplateDetail.ActivityLog, trans);
			}
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(JobTemplate objJobTempTemp)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objJobTempTemp, sqlTransaction);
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

	public bool Update(JobTemplate objJobTempTemp)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Update(objJobTempTemp, sqlTransaction);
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

	public bool Deleted(JobTemplate objJobTemp)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblmmDefJobTemplateDetail WHERE JobTempId=" + Conversions.ToString(objJobTemp.JobTempId) + "";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objJobTemp.ActivityLog.SQLType = "DELETE";
			objJobTemp.ActivityLog.TableName = "tblmmDefJobTemplateDetail";
			objJobTemp.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objJobTemp.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblmmDefJobTemplate WHERE JobTempId=" + Conversions.ToString(objJobTemp.JobTempId) + "";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objJobTemp.ActivityLog.SQLType = "DELETE";
			objJobTemp.ActivityLog.TableName = "tblmmDefJobTemplate";
			objJobTemp.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objJobTemp.ActivityLog, sqlTransaction);
			objJobTemp.ActivityLog.FormAction = "Delete";
			objJobTemp.ActivityLog.RefType = "Job Temp Id";
			objJobTemp.ActivityLog.LogRef = Conversions.ToString(objJobTemp.JobTempId);
			UtilityDAL.BuildActivityLog(objJobTemp.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     tblmmDefJobTemplate.JobTempId, tblmmDefJobTemplate.LineItemId, tblDefLineItems.field_name [Line Item], tblmmDefJobTemplate.TempName [Template Name],   tblmmDefJobTemplate.TempCode [Temp Code],  SUM(tblmmDefJobTemplateDetail.JobCost) [Template Cost],tblmmDefJobTemplate.Comments, TblSecurityUser.User_name [Entered User], tblmmDefJobTemplate.EnteredDate [Entered Date],  U.User_name [Edited User], tblmmDefJobTemplate.EditedDate [Edited Date]   FROM         tblmmDefJobTemplate INNER JOIN    tblmmDefJobTemplateDetail ON tblmmDefJobTemplate.JobTempId = tblmmDefJobTemplateDetail.JobTempId INNER JOIN    TblSecurityUser ON tblmmDefJobTemplate.EnteredUserId = TblSecurityUser.User_id INNER JOIN    tblDefLineItems ON tblmmDefJobTemplate.LineItemId = tblDefLineItems.line_item_id Left outer Join    TblSecurityUser U ON tblmmDefJobTemplate.EditedUserId = U.User_Id   Group BY tblmmDefJobTemplate.JobTempId,tblmmDefJobTemplate.LineItemId,tblmmDefJobTemplate.Comments, tblmmDefJobTemplate.TempName, tblmmDefJobTemplate.TempCode,tblDefLineItems.field_name,TblSecurityUser.User_name, tblmmDefJobTemplate.EnteredDate,   U.User_name, tblmmDefJobTemplate.EditedDate";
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

	public DataTable GetDetail(int JobTempId)
	{
		try
		{
			string selectCommandText = "SELECT     tblmmDefJobTemplateDetail.DeptId, tblmmDefDepartment.DeptName [Department Name], tblmmDefJobTemplateDetail.JobId, tblmmDefDepartmentJobs.DeptJobName [Job Name],  tblmmDefJobTemplateDetail.JobCost [Job Rate], tblmmDefJobTemplateDetail.Comments, '' [Delete]  FROM         tblmmDefDepartment INNER JOIN  tblmmDefJobTemplateDetail ON tblmmDefDepartment.DeptId = tblmmDefJobTemplateDetail.DeptId INNER JOIN  tblmmDefDepartmentJobs ON tblmmDefJobTemplateDetail.JobId = tblmmDefDepartmentJobs.DeptJobId Where tblmmDefJobTemplateDetail.JobTempId = " + Conversions.ToString(JobTempId) + "  ";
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

	public bool IsValidateForSave(JobTemplate objJobTemp)
	{
		try
		{
			string commandText = "select * from tblmmDefJobTemplate  WHERE TempName = N'" + objJobTemp.TempName.Replace("'", "''") + "' AND LineItemId = " + Conversions.ToString(objJobTemp.LineItemId) + "  AND JobTempId <> " + Conversions.ToString(objJobTemp.JobTempId);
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
