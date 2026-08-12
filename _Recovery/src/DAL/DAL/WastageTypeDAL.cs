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
public class WastageTypeDAL
{
	[DebuggerNonUserCode]
	public WastageTypeDAL()
	{
	}

	public bool IsValidateForSave(WastageType objWastageType)
	{
		try
		{
			string commandText = "SELECT     WastageTypeId, LineItemId, WastageCode  FROM         tblmmDefWastageType  WHERE WastageCode = N'" + objWastageType.WastageCode.Replace("'", "''") + "' AND LineItemId = " + Conversions.ToString(objWastageType.LineItemId) + " AND WastageTypeId <> '" + Conversions.ToString(objWastageType.WastageTypeId) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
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

	public bool Add(WastageType objWastageType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefWastageType ( LineItemId, WastageType, WastageCode, SortOrder, Comments, readonly, EnteredUserId, EnteredDate)  VALUES ( " + Conversions.ToString(objWastageType.LineItemId), ", N'"), objWastageType.WastageTypeName.Trim().Replace("'", "''")), "', N'"), objWastageType.WastageCode.Trim().Replace("'", "''")), "', "), Conversions.ToString(objWastageType.SortOrder)), ", N'"), objWastageType.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objWastageType.IsReadOnly, "ReadOnly", "")), "', "), objWastageType.EnteredUserId), ", '"), objWastageType.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "') "), " Select Ident_Current('tblmmDefWastageType')"));
			objWastageType.WastageTypeId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblmmDefWastageType ( LineItemId, WastageType, WastageCode, SortOrder, Comments, readonly, EnteredUserId, EnteredDate)  VALUES ( " + Conversions.ToString(objWastageType.LineItemId), ", N'"), objWastageType.WastageTypeName.Trim().Replace("'", "''")), "', N'"), objWastageType.WastageCode.Trim().Replace("'", "''")), "', "), Conversions.ToString(objWastageType.SortOrder)), ", N'"), objWastageType.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objWastageType.IsReadOnly, "ReadOnly", "")), "', "), objWastageType.EnteredUserId), ", '"), objWastageType.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "') "));
			objWastageType.ActivityLog.SQLType = "INSERT";
			objWastageType.ActivityLog.TableName = "tblmmDefWastageType";
			objWastageType.ActivityLog.SQL = commandText;
			objWastageType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWastageType.ActivityLog, sqlTransaction);
			objWastageType.ActivityLog.FormAction = "Save";
			objWastageType.ActivityLog.LogRef = Conversions.ToString(objWastageType.WastageTypeId);
			objWastageType.ActivityLog.RefType = "DepartmentUser ID";
			UtilityDAL.BuildActivityLog(objWastageType.ActivityLog, sqlTransaction);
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

	public bool Update(WastageType objWastageType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblmmdefWastageType SET  LineItemId = " + Conversions.ToString(objWastageType.LineItemId), ", "), " WastageType = N'"), objWastageType.WastageTypeName.Trim().Replace("'", "''")), "', "), " WastageCode = N'"), objWastageType.WastageCode.Trim().Replace("'", "''")), "', "), " SortOrder = '"), Conversions.ToString(objWastageType.SortOrder)), "',  "), " Comments = N'"), objWastageType.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objWastageType.IsReadOnly, "ReadOnly", "")), "', "), " EditedUserId = "), objWastageType.EditedUserId), ", "), " EditedDate= '"), objWastageType.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' "), " WHERE WastageTypeId = "), objWastageType.WastageTypeId));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objWastageType.ActivityLog.SQLType = "UPDATE";
			objWastageType.ActivityLog.TableName = "tblmmdefWastageType";
			objWastageType.ActivityLog.SQL = text;
			objWastageType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWastageType.ActivityLog, sqlTransaction);
			objWastageType.ActivityLog.FormAction = "Update";
			objWastageType.ActivityLog.LogRef = Conversions.ToString(objWastageType.WastageTypeId);
			objWastageType.ActivityLog.RefType = "Wastage Type Id";
			UtilityDAL.BuildActivityLog(objWastageType.ActivityLog, sqlTransaction);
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

	public bool Deleted(WastageType objWastageType)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblmmdefWastageType  WHERE WastageTypeId = " + Conversions.ToString(objWastageType.WastageTypeId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objWastageType.ActivityLog.SQLType = "DELETE";
			objWastageType.ActivityLog.TableName = "tblmmdefWastageType";
			objWastageType.ActivityLog.SQL = text;
			objWastageType.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWastageType.ActivityLog, sqlTransaction);
			objWastageType.ActivityLog.FormAction = "Delete";
			objWastageType.ActivityLog.LogRef = Conversions.ToString(objWastageType.WastageTypeId);
			objWastageType.ActivityLog.RefType = "Department User Id";
			UtilityDAL.BuildActivityLog(objWastageType.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     A.WastageTypeId AS [WastageType ID],A.LineItemId As [LineItem Id],L.field_name AS [Line Item], A.WastageType AS [Wastage Type],A.WastageCode AS [Wastage Code], A.SortOrder AS [Sort Order], A.Comments, A.readonly AS [Read Only], B.User_name AS [Entered User], A.EnteredDate AS [Entered Date], C.User_name AS [Edited User], A.EditedDate AS [Edited Date]  FROM         tblmmDefWastageType AS A Inner Join tblDefLineItems As L on A.LineItemId = L.line_item_id  INNER Join  TblSecurityUser AS B ON A.EnteredUserId = B.User_id LEFT OUTER JOIN TblSecurityUser AS C ON A.EditedUserId = C.User_id  ORDER BY A.SortOrder, L.field_name";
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
