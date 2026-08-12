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
public class WorkOrderTemplateDAL
{
	[DebuggerNonUserCode]
	public WorkOrderTemplateDAL()
	{
	}

	public bool IsValidateForSave(WorkOrderTemplate objWorkOrderTemplate)
	{
		try
		{
			string commandText = "select SeqTempName,SeqTempCode  FROM         tblmmDefSeqTemplateMaster WHERE SeqTempName = N'" + objWorkOrderTemplate.SeqTemplateName.Replace("'", "''") + "' AND SeqTempCode <> '" + Conversions.ToString(objWorkOrderTemplate.SeqTemplateId) + "' ";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "select SeqTempName,SeqTempCode  FROM         tblmmDefSeqTemplateMaster WHERE SeqTempName = N'" + objWorkOrderTemplate.SeqTemplateName.Replace("'", "''") + "' AND SeqTempCode <> '" + Conversions.ToString(objWorkOrderTemplate.SeqTemplateId) + "' ";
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

	public bool Add(WorkOrderTemplate objWorkOrderTemplate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblmmDefSeqTemplateMaster (SeqTempName,SeqTempCode,Comments,readonly,EnteredUserId,EnteredDate)  VALUES (  N'" + objWorkOrderTemplate.SeqTemplateName + "', N'" + objWorkOrderTemplate.SeqTemplateCode + "', N'" + objWorkOrderTemplate.Comments.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objWorkOrderTemplate.IsReadOnly) + "', N'" + Conversions.ToString(objWorkOrderTemplate.EnteredUserId) + "', N'" + objWorkOrderTemplate.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  Select Ident_Current('tblmmDefSeqTemplateMaster')";
			objWorkOrderTemplate.SeqTemplateId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			foreach (WorkOrderTemplateDetail item in objWorkOrderTemplate.WorkOederTemplateDetail)
			{
				string commandText2 = "Insert into tblmmDefSeqTemplateDetail (SeqTempId,DeptId,SequenceNo,DeptType)  Values (N'" + Conversions.ToString(objWorkOrderTemplate.SeqTemplateId) + "', N'" + Conversions.ToString(item.DeptId) + "', N'" + Conversions.ToString(item.SequenceNo) + "', '" + item.DepartmentType + "') Select Ident_Current('tblmmDefSeqTemplateDetail')";
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText2, null)));
				commandText2 = "Insert into tblmmDefSeqTemplateDetail (SeqTempId,DeptId,SequenceNo,DeptType)  Values (  N'" + Conversions.ToString(objWorkOrderTemplate.SeqTemplateId) + "', N'" + Conversions.ToString(item.DeptId) + "', N'" + Conversions.ToString(item.SequenceNo) + "', " + item.DepartmentType + "')";
				objWorkOrderTemplate.ActivityLog.SQLType = "INSERT";
				objWorkOrderTemplate.ActivityLog.TableName = "tblmmDefSeqTemplateDetail";
				objWorkOrderTemplate.ActivityLog.SQL = commandText2;
				objWorkOrderTemplate.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
				objWorkOrderTemplate.ActivityLog.FormAction = "Save";
				objWorkOrderTemplate.ActivityLog.LogRef = Conversions.ToString(item.SeqTempDetailId);
				objWorkOrderTemplate.ActivityLog.RefType = "Sequence Template Detail Id";
				UtilityDAL.BuildActivityLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			}
			commandText = "INSERT INTO tblmmDefSeqTemplateMaster ( SeqTempId,SeqTempName,SeqTempCode,Commnets,readonly,EnteredUserId,EnteredDate)  VALUES ( " + Conversions.ToString(objWorkOrderTemplate.SeqTemplateId) + ", N'" + objWorkOrderTemplate.SeqTemplateName + "', N'" + objWorkOrderTemplate.SeqTemplateCode + "', N'" + objWorkOrderTemplate.Comments.Trim().Replace("'", "''") + "', " + Conversions.ToString(objWorkOrderTemplate.IsReadOnly) + "', N'" + Conversions.ToString(objWorkOrderTemplate.EnteredUserId) + "', N'" + Conversions.ToString(objWorkOrderTemplate.EnteredDate) + "') ";
			objWorkOrderTemplate.ActivityLog.SQLType = "INSERT";
			objWorkOrderTemplate.ActivityLog.TableName = "tblmmDefSeqTemplateMaster";
			objWorkOrderTemplate.ActivityLog.SQL = commandText;
			objWorkOrderTemplate.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			objWorkOrderTemplate.ActivityLog.FormAction = "Save";
			objWorkOrderTemplate.ActivityLog.LogRef = Conversions.ToString(objWorkOrderTemplate.SeqTemplateId);
			objWorkOrderTemplate.ActivityLog.RefType = "Sequence Template Id";
			UtilityDAL.BuildActivityLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Update(WorkOrderTemplate objWorkOrderTemplate, int Id = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblmmDefSeqTemplateDetail  WHERE SeqTempId = " + Conversions.ToString(objWorkOrderTemplate.SeqTemplateId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objWorkOrderTemplate.ActivityLog.SQLType = "Delete";
			objWorkOrderTemplate.ActivityLog.TableName = "tblmmDefSeqTemplateDetail";
			objWorkOrderTemplate.ActivityLog.SQL = text;
			objWorkOrderTemplate.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			objWorkOrderTemplate.ActivityLog.FormAction = "Delete";
			objWorkOrderTemplate.ActivityLog.LogRef = Conversions.ToString(objWorkOrderTemplate.SeqTemplateId);
			objWorkOrderTemplate.ActivityLog.RefType = "Sequence Template Detail Id";
			UtilityDAL.BuildActivityLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			foreach (WorkOrderTemplateDetail item in objWorkOrderTemplate.WorkOederTemplateDetail)
			{
				string text2 = "Insert into tblmmDefSeqTemplateDetail (SeqTempId,DeptId,SequenceNo,DeptType)  Values (N'" + Conversions.ToString(objWorkOrderTemplate.SeqTemplateId) + "', N'" + Conversions.ToString(item.DeptId) + "', N'" + Conversions.ToString(item.SequenceNo) + "', '" + item.DepartmentType + "') Select Ident_Current('tblmmDefSeqTemplateDetail')";
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)));
				text = "Insert into tblmmDefSeqTemplateDetail (SeqTempId,DeptId,SequenceNo,DeptType)  Values (  N'" + Conversions.ToString(objWorkOrderTemplate.SeqTemplateId) + "', N'" + Conversions.ToString(item.DeptId) + "', N'" + Conversions.ToString(item.SequenceNo) + "', " + item.DepartmentType + "')";
				objWorkOrderTemplate.ActivityLog.SQLType = "INSERT";
				objWorkOrderTemplate.ActivityLog.TableName = "tblmmDefSeqTemplateDetail";
				objWorkOrderTemplate.ActivityLog.SQL = text2;
				objWorkOrderTemplate.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
				objWorkOrderTemplate.ActivityLog.FormAction = "Save";
				objWorkOrderTemplate.ActivityLog.LogRef = Conversions.ToString(item.SeqTempDetailId);
				objWorkOrderTemplate.ActivityLog.RefType = "Sequence Template Detail Id";
				UtilityDAL.BuildActivityLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			}
			string text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblmmDefSeqTemplateMaster SET  SeqTempName = N'" + objWorkOrderTemplate.SeqTemplateName.Trim().Replace("'", "''"), "', "), " SeqTempCode = N'"), objWorkOrderTemplate.SeqTemplateCode.Trim().Replace("'", "''")), "', "), " Comments = N'"), objWorkOrderTemplate.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objWorkOrderTemplate.IsReadOnly, "ReadOnly", "")), "', "), " EditedUserId = "), objWorkOrderTemplate.EditedUserId), ", "), " EditedDate= '"), objWorkOrderTemplate.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' "), " WHERE SeqTempId = "), objWorkOrderTemplate.SeqTemplateId));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text3, null, ref RecrodAffected));
			objWorkOrderTemplate.ActivityLog.SQLType = "UPDATE";
			objWorkOrderTemplate.ActivityLog.TableName = "tblmmDefSeqTemplateMaster";
			objWorkOrderTemplate.ActivityLog.SQL = text3;
			objWorkOrderTemplate.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			objWorkOrderTemplate.ActivityLog.FormAction = "Update";
			objWorkOrderTemplate.ActivityLog.LogRef = Conversions.ToString(objWorkOrderTemplate.SeqTemplateId);
			objWorkOrderTemplate.ActivityLog.RefType = "Sequence Template Id";
			UtilityDAL.BuildActivityLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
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

	public bool Deleted(WorkOrderTemplate objWorkOrderTemplate, int Id = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblmmDefSeqTemplateDetail  WHERE SeqTempId = " + Conversions.ToString(Id);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objWorkOrderTemplate.ActivityLog.SQLType = "Delete";
			objWorkOrderTemplate.ActivityLog.TableName = "tblmmDefSeqTemplateDetail";
			objWorkOrderTemplate.ActivityLog.SQL = text;
			objWorkOrderTemplate.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			objWorkOrderTemplate.ActivityLog.FormAction = "Delete";
			objWorkOrderTemplate.ActivityLog.LogRef = Conversions.ToString(Id);
			objWorkOrderTemplate.ActivityLog.RefType = "Sequence Template Detail Id";
			UtilityDAL.BuildActivityLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			string text2 = "DELETE FROM tblmmdefSeqTemplateMaster  WHERE SeqTempId = " + Conversions.ToString(Id);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text2, null, ref RecrodAffected));
			objWorkOrderTemplate.ActivityLog.SQLType = "Delete";
			objWorkOrderTemplate.ActivityLog.TableName = "tblmmDefSeqTemplateMaster";
			objWorkOrderTemplate.ActivityLog.SQL = text2;
			objWorkOrderTemplate.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			objWorkOrderTemplate.ActivityLog.FormAction = "Delete";
			objWorkOrderTemplate.ActivityLog.LogRef = Conversions.ToString(Id);
			objWorkOrderTemplate.ActivityLog.RefType = "Sequence Template Id";
			UtilityDAL.BuildActivityLog(objWorkOrderTemplate.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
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
			string selectCommandText = "select A.SeqTempId,A.SeqTempName,A.SeqTempCode,A.Comments,A.readonly,B.User_name AS [Entered User], A.EnteredDate AS [Entered Date], C.User_name AS [Edited User], A.EditedDate AS [Edited Date]  FROM         tblmmDefSeqTemplateMaster AS A Inner Join TblSecurityUser AS B ON A.EnteredUserId = B.User_id LEFT OUTER JOIN TblSecurityUser AS C ON A.EditedUserId = C.User_id  order by A.SeqTempId desc";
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

	public DataTable GetAllDetail(string strCondition = "")
	{
		try
		{
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0) ? ("select A.DeptId,B.DeptName,A.SequenceNo,A.DeptType As [DepartmentType],'delete' As [Delete]  from tblmmDefSeqTemplateDetail As A inner Join tblmmdefdepartment As B on A.DeptId=B.DeptId  where seqTempId = '" + strCondition + "' ORDER BY A.SequenceNo ") : "select A.SeqTempId,A.DeptId,B.DeptName,A.SequenceNo,A.DeptType As [DepartmentType],'delete' As [Delete]  from tblmmDefSeqTemplateDetail As A inner Join tblmmdefdepartment As B on A.DeptId=B.DeptId ORDER BY A.SequenceNo");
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
}
