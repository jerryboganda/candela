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
public class OperatorsDAL
{
	[DebuggerNonUserCode]
	public OperatorsDAL()
	{
	}

	public bool IsValidateForSave(Model.Operators objOperator)
	{
		try
		{
			string commandText = "SELECT     DeptUserId, DeptId, UserName  FROM         tblmmDefDepartmentUser  WHERE UserName = N'" + objOperator.OperatorName.Replace("'", "''") + "' AND DeptId = " + Conversions.ToString(objOperator.DeptId) + " AND DeptUserId <> '" + Conversions.ToString(objOperator.OperatorId) + "'";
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

	public bool IsValidateForDelete(Model.Operators objOperator)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblmmMaterialIssueMaster  WHERE DeptUserId = '" + Conversions.ToString(objOperator.OperatorId) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (!sqlDataReader.HasRows)
				{
					commandText = "SELECT     *   FROM         tblmmMaterialIssueMaster  WHERE DeptUserId = '" + Conversions.ToString(objOperator.OperatorId) + "'";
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

	public bool Add(Model.Operators objOperator)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefOperators( DeptId, OperatorName, SortOrder, Comments, readonly, EnteredUserId, EnteredDate)  VALUES ( " + Conversions.ToString(objOperator.DeptId), ", N'"), objOperator.OperatorName.Trim().Replace("'", "''")), "', "), Conversions.ToString(objOperator.SortOrder)), ", N'"), objOperator.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objOperator.IsReadOnly, "ReadOnly", "")), "', "), objOperator.EnteredUserId), ", '"), objOperator.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "') "), " Select Ident_Current('tblmmDefOperators')"));
			objOperator.OperatorId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefOperators ( DeptId, OperatorName, SortOrder, Comments, readonly, EnteredUserId, EnteredDate)  VALUES ( " + Conversions.ToString(objOperator.DeptId), ", N'"), objOperator.OperatorName.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objOperator.SortOrder)), "', N'"), objOperator.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objOperator.IsReadOnly, "ReadOnly", "")), "', "), objOperator.EnteredUserId), ", '"), objOperator.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "') "));
			objOperator.ActivityLog.SQLType = "INSERT";
			objOperator.ActivityLog.TableName = "tblmmDefOperators";
			objOperator.ActivityLog.SQL = commandText;
			objOperator.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objOperator.ActivityLog, sqlTransaction);
			objOperator.ActivityLog.FormAction = "Save";
			objOperator.ActivityLog.LogRef = Conversions.ToString(objOperator.OperatorId);
			objOperator.ActivityLog.RefType = "Operator ID";
			UtilityDAL.BuildActivityLog(objOperator.ActivityLog, sqlTransaction);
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

	public bool Update(Model.Operators objOperator)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblmmdefOperators SET  DeptId = " + Conversions.ToString(objOperator.DeptId), ", "), " OperatorName = N'"), objOperator.OperatorName.Trim().Replace("'", "''")), "', "), " SortOrder = '"), Conversions.ToString(objOperator.SortOrder)), "',  "), " Comments = N'"), objOperator.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objOperator.IsReadOnly, "ReadOnly", "")), "', "), " EditedUserId = "), objOperator.EditedUserId), ", "), " EditedDate= '"), objOperator.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' "), " WHERE OperatorId = "), objOperator.OperatorId));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objOperator.ActivityLog.SQLType = "UPDATE";
			objOperator.ActivityLog.TableName = "tblmmdefOperators";
			objOperator.ActivityLog.SQL = text;
			objOperator.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objOperator.ActivityLog, sqlTransaction);
			objOperator.ActivityLog.FormAction = "Update";
			objOperator.ActivityLog.LogRef = Conversions.ToString(objOperator.OperatorId);
			objOperator.ActivityLog.RefType = "Operator Id";
			UtilityDAL.BuildActivityLog(objOperator.ActivityLog, sqlTransaction);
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

	public bool Deleted(Model.Operators objOperator)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblmmdefOperators  WHERE OperatorId = " + Conversions.ToString(objOperator.OperatorId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objOperator.ActivityLog.SQLType = "DELETE";
			objOperator.ActivityLog.TableName = "tblmmdefOperators";
			objOperator.ActivityLog.SQL = text;
			objOperator.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objOperator.ActivityLog, sqlTransaction);
			objOperator.ActivityLog.FormAction = "Delete";
			objOperator.ActivityLog.LogRef = Conversions.ToString(objOperator.OperatorId);
			objOperator.ActivityLog.RefType = "Operators Id";
			UtilityDAL.BuildActivityLog(objOperator.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     A.OperatorId AS [Operator ID],A.DeptId As [Department Id],D.DeptName AS [Department], A.OperatorName AS [Operator Name], A.SortOrder AS [Sort Order], A.Comments, A.readonly AS [Read Only], B.User_name AS [Entered User], A.EnteredDate AS [Entered Date], C.User_name AS [Edited User], A.EditedDate AS [Edited Date]  FROM         tblmmdefOperators AS A Inner Join tblmmdefDepartment As D on A.DeptId = D.DeptId  INNER Join  TblSecurityUser AS B ON A.EnteredUserId = B.User_id LEFT OUTER JOIN TblSecurityUser AS C ON A.EditedUserId = C.User_id  ORDER BY A.SortOrder, D.DeptName";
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
