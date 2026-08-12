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
public class DeptUsersDAL
{
	[DebuggerNonUserCode]
	public DeptUsersDAL()
	{
	}

	public bool IsValidateForSave(DepartmentUser objDepartmentUser)
	{
		try
		{
			string commandText = "SELECT     DeptUserId, DeptId, UserName  FROM         tblmmDefDepartmentUser  WHERE UserName = N'" + objDepartmentUser.UserName.Replace("'", "''") + "' AND DeptId = " + Conversions.ToString(objDepartmentUser.DeptId) + " AND DeptUserId <> '" + Conversions.ToString(objDepartmentUser.DeptUserId) + "'";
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

	public bool IsValidateForDelete(DepartmentUser objDepartmentUser)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblmmMaterialIssueMaster  WHERE DeptUserId = '" + Conversions.ToString(objDepartmentUser.DeptUserId) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (!sqlDataReader.HasRows)
				{
					commandText = "SELECT     *   FROM         tblmmMaterialIssueMaster  WHERE DeptUserId = '" + Conversions.ToString(objDepartmentUser.DeptUserId) + "'";
					using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					if (sqlDataReader2.HasRows)
					{
						throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblmmMaterialIssueMaster) ");
					}
				}
				else if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblmmMaterialIssueMaster) ");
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

	public bool Add(DepartmentUser objDepartmentUser)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefDepartmentUser ( DeptId, UserName, SortOrder, Comments, readonly, EnteredUserId, EnteredDate)  VALUES ( " + Conversions.ToString(objDepartmentUser.DeptId), ", N'"), objDepartmentUser.UserName.Trim().Replace("'", "''")), "', "), Conversions.ToString(objDepartmentUser.SortOrder)), ", N'"), objDepartmentUser.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objDepartmentUser.IsReadOnly, "ReadOnly", "")), "', "), objDepartmentUser.EnteredUserId), ", '"), objDepartmentUser.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "') "), " Select Ident_Current('tblmmDefDepartmentUser')"));
			objDepartmentUser.DeptUserId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefDepartmentUser ( DeptId, UserName, SortOrder, Comments, readonly, EnteredUserId, EnteredDate)  VALUES ( " + Conversions.ToString(objDepartmentUser.DeptId), ", N'"), objDepartmentUser.UserName.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objDepartmentUser.SortOrder)), "', N'"), objDepartmentUser.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objDepartmentUser.IsReadOnly, "ReadOnly", "")), "', "), objDepartmentUser.EnteredUserId), ", '"), objDepartmentUser.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "') "));
			objDepartmentUser.ActivityLog.SQLType = "INSERT";
			objDepartmentUser.ActivityLog.TableName = "tblmmDefDepartmentUser";
			objDepartmentUser.ActivityLog.SQL = commandText;
			objDepartmentUser.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDepartmentUser.ActivityLog, sqlTransaction);
			objDepartmentUser.ActivityLog.FormAction = "Save";
			objDepartmentUser.ActivityLog.LogRef = Conversions.ToString(objDepartmentUser.DeptUserId);
			objDepartmentUser.ActivityLog.RefType = "DepartmentUser ID";
			UtilityDAL.BuildActivityLog(objDepartmentUser.ActivityLog, sqlTransaction);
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

	public bool Update(DepartmentUser objDepartmentUser)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblmmdefDepartmentUser SET  DeptId = " + Conversions.ToString(objDepartmentUser.DeptId), ", "), " UserName = N'"), objDepartmentUser.UserName.Trim().Replace("'", "''")), "', "), " SortOrder = '"), Conversions.ToString(objDepartmentUser.SortOrder)), "',  "), " Comments = N'"), objDepartmentUser.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objDepartmentUser.IsReadOnly, "ReadOnly", "")), "', "), " EditedUserId = "), objDepartmentUser.EditedUserId), ", "), " EditedDate= '"), objDepartmentUser.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' "), " WHERE DeptUserId = "), objDepartmentUser.DeptUserId));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objDepartmentUser.ActivityLog.SQLType = "UPDATE";
			objDepartmentUser.ActivityLog.TableName = "tblmmdefDepartmentUser";
			objDepartmentUser.ActivityLog.SQL = text;
			objDepartmentUser.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDepartmentUser.ActivityLog, sqlTransaction);
			objDepartmentUser.ActivityLog.FormAction = "Update";
			objDepartmentUser.ActivityLog.LogRef = Conversions.ToString(objDepartmentUser.DeptUserId);
			objDepartmentUser.ActivityLog.RefType = "Department User Id";
			UtilityDAL.BuildActivityLog(objDepartmentUser.ActivityLog, sqlTransaction);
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

	public bool Deleted(DepartmentUser objDepartmentUser)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblmmdefDepartmentUser  WHERE DeptUserId = " + Conversions.ToString(objDepartmentUser.DeptUserId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objDepartmentUser.ActivityLog.SQLType = "DELETE";
			objDepartmentUser.ActivityLog.TableName = "tblmmdefDepartmentUser";
			objDepartmentUser.ActivityLog.SQL = text;
			objDepartmentUser.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objDepartmentUser.ActivityLog, sqlTransaction);
			objDepartmentUser.ActivityLog.FormAction = "Delete";
			objDepartmentUser.ActivityLog.LogRef = Conversions.ToString(objDepartmentUser.DeptUserId);
			objDepartmentUser.ActivityLog.RefType = "Department User Id";
			UtilityDAL.BuildActivityLog(objDepartmentUser.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     A.DeptUserId AS [User ID],A.DeptId As [Department Id],D.DeptName AS [Department], A.UserName AS [User Name], A.SortOrder AS [Sort Order], A.Comments, A.readonly AS [Read Only], B.User_name AS [Entered User], A.EnteredDate AS [Entered Date], C.User_name AS [Edited User], A.EditedDate AS [Edited Date]  FROM         tblmmDefDepartmentUser AS A Inner Join tblmmdefDepartment As D on A.DeptId = D.DeptId  INNER Join  TblSecurityUser AS B ON A.EnteredUserId = B.User_id LEFT OUTER JOIN TblSecurityUser AS C ON A.EditedUserId = C.User_id  ORDER BY A.SortOrder, D.DeptName";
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
