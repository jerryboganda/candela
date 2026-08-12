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
public class EmployeeTypeDAL
{
	[DebuggerNonUserCode]
	public EmployeeTypeDAL()
	{
	}

	public bool IsValidateForSave(EmployeeType objEmployeeType)
	{
		try
		{
			string commandText = "SELECT     employee_type_id, field_name,field_code,sort_order,comments,readonly FROM         tblDefEmployeeType  WHERE field_name = N'" + objEmployeeType.EmployeeTypeName.Replace("'", "''") + "' AND employee_type_id <> '" + Conversions.ToString(objEmployeeType.EmployeeTypeID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     employee_type_id, field_name,field_code,sort_order,comments,readonly FROM         tblDefEmployeeType  WHERE field_code = N'" + objEmployeeType.EmployeeTypeCode.Replace("'", "''") + "'  AND employee_type_id <> '" + Conversions.ToString(objEmployeeType.EmployeeTypeID) + "'";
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

	public bool IsValidateForDelete(EmployeeType objEmployeeType)
	{
		try
		{
			string commandText = "SELECT     *   FROM      tblDefShopEmployees  WHERE employee_type_id = '" + Conversions.ToString(objEmployeeType.EmployeeTypeID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefShopEmployees)");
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

	public bool Add(EmployeeType objEmployeeType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefEmployeeType ( field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES ( N'" + objEmployeeType.EmployeeTypeName.Trim().Replace("'", "''"), "', N'"), objEmployeeType.EmployeeTypeCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objEmployeeType.SortOrder)), "', N'"), objEmployeeType.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objEmployeeType.Isreadonly, "ReadOnly", "")), "', "), objEmployeeType.EnteredBy), ", GetDate()) "), " Select Ident_Current('tblDefEmployeeType')"));
			objEmployeeType.EmployeeTypeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefEmployeeType (employee_type_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objEmployeeType.EmployeeTypeID), ", N'"), objEmployeeType.EmployeeTypeName.Trim().Replace("'", "''")), "', N'"), objEmployeeType.EmployeeTypeCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objEmployeeType.SortOrder)), "', N'"), objEmployeeType.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objEmployeeType.Isreadonly, "ReadOnly", "")), "', "), objEmployeeType.EnteredBy), ", GetDate()) "));
			objEmployeeType.ActivityLog.SQLType = "INSERT";
			objEmployeeType.ActivityLog.TableName = "tblDefEmployeeType";
			objEmployeeType.ActivityLog.SQL = commandText;
			objEmployeeType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objEmployeeType.ActivityLog, sqlTransaction);
			objEmployeeType.ActivityLog.FormAction = "Save";
			objEmployeeType.ActivityLog.LogRef = Conversions.ToString(objEmployeeType.EmployeeTypeID);
			objEmployeeType.ActivityLog.RefType = "Employee Type ID";
			UtilityDAL.BuildActivityLog(objEmployeeType.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     employee_type_id AS [Employee Type ID], field_name AS [Employee Type Name], field_code AS [Employee Type Code], sort_order AS [Sort Order],   comments AS Comments, readonly AS [Read Only],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate FROM         tblDefEmployeeType  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefEmployeeType.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefEmployeeType.editedby ORDER BY sort_order,[Employee Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetEmployeeTypeList.ToString());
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

	public bool Update(EmployeeType objEmployeeType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefEmployeeType SET  field_name = N'" + objEmployeeType.EmployeeTypeName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objEmployeeType.EmployeeTypeCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objEmployeeType.SortOrder)), "',  "), " comments = N'"), objEmployeeType.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objEmployeeType.Isreadonly, "ReadOnly", "")), "' , "), " EditedBy= "), objEmployeeType.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE employee_type_id = "), objEmployeeType.EmployeeTypeID));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objEmployeeType.ActivityLog.SQLType = "UPDATE";
			objEmployeeType.ActivityLog.TableName = "tblDefEmployeeType";
			objEmployeeType.ActivityLog.SQL = text;
			objEmployeeType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objEmployeeType.ActivityLog, sqlTransaction);
			objEmployeeType.ActivityLog.FormAction = "Update";
			objEmployeeType.ActivityLog.LogRef = Conversions.ToString(objEmployeeType.EmployeeTypeID);
			objEmployeeType.ActivityLog.RefType = "Employee Type ID";
			UtilityDAL.BuildActivityLog(objEmployeeType.ActivityLog, sqlTransaction);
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

	public bool Deleted(EmployeeType objEmployeeType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefEmployeeType  WHERE employee_type_id = " + Conversions.ToString(objEmployeeType.EmployeeTypeID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objEmployeeType.ActivityLog.SQLType = "DELETE";
			objEmployeeType.ActivityLog.TableName = "tblDefEmployeeType";
			objEmployeeType.ActivityLog.SQL = text;
			objEmployeeType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objEmployeeType.ActivityLog, sqlTransaction);
			objEmployeeType.ActivityLog.FormAction = "Delete";
			objEmployeeType.ActivityLog.LogRef = Conversions.ToString(objEmployeeType.EmployeeTypeID);
			objEmployeeType.ActivityLog.RefType = "Employee Type ID";
			UtilityDAL.BuildActivityLog(objEmployeeType.ActivityLog, sqlTransaction);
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
