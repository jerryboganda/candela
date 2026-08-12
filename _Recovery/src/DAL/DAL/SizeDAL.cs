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
public class SizeDAL
{
	[DebuggerNonUserCode]
	public SizeDAL()
	{
	}

	public bool IsValidateForSave(Size objSize)
	{
		try
		{
			string commandText = "SELECT Size_Id, line_item_id, field_name, field_code, sort_order, comments, readonly AS [Read Only] FROM tblDefSizes  WHERE field_name = N'" + objSize.SizeName.Replace("'", "''") + "' AND line_item_id = " + Conversions.ToString(objSize.LineItemID) + " AND Size_Id <> '" + Conversions.ToString(objSize.SizeID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT  Size_Id, line_item_id, field_name, field_code, sort_order, comments, readonly AS [Read Only] FROM tblDefSizes  WHERE field_code = N'" + objSize.SizeCode.Replace("'", "''") + "' AND line_item_id = " + Conversions.ToString(objSize.LineItemID) + " AND Size_Id <> '" + Conversions.ToString(objSize.SizeID) + "'";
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

	/// <summary>
	/// </summary>
	/// <param name="objSize"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(Size objSize)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblProductItem  WHERE size_id = '" + Conversions.ToString(objSize.SizeID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductItem)");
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

	public bool Add(Size objSize, SqlTransaction transaction = null)
	{
		SqlConnection sqlConnection;
		SqlTransaction sqlTransaction;
		if (transaction == null)
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
		}
		else
		{
			sqlConnection = transaction.Connection;
			sqlTransaction = transaction;
		}
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefSizes (line_item_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objSize.LineItemID), ", N'"), objSize.SizeName.Trim().Replace("'", "''")), "', N'"), objSize.SizeCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objSize.SortOrder)), "', N'"), objSize.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objSize.IsReadOnly, "ReadOnly", "")), "', "), objSize.EnteredBy), ", GetDate()) "), " Select Ident_Current('tblDefSizes')"));
			objSize.SizeID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefSizes (Size_Id,line_item_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objSize.SizeID), ", "), Conversions.ToString(objSize.LineItemID)), ", N'"), objSize.SizeName.Trim().Replace("'", "''")), "', N'"), objSize.SizeCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objSize.SortOrder)), "', N'"), objSize.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objSize.IsReadOnly, "ReadOnly", "")), "', "), objSize.EnteredBy), ", GetDate()) "));
			objSize.ActivityLog.SQLType = "INSERT";
			objSize.ActivityLog.TableName = "tblDefSizes";
			objSize.ActivityLog.SQL = commandText;
			objSize.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSize.ActivityLog, sqlTransaction);
			objSize.ActivityLog.FormAction = "Save";
			objSize.ActivityLog.LogRef = Conversions.ToString(objSize.SizeID);
			objSize.ActivityLog.RefType = "Size ID";
			UtilityDAL.BuildActivityLog(objSize.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefsizes (size_Id,line_item_id, field_name, field_code, sort_order, comments, readonly,candela_client_id)  values (" + Conversions.ToString(objSize.SizeID), ", "), Conversions.ToString(objSize.LineItemID)), ", '"), objSize.SizeName.Trim().Replace("'", "\\'")), "', '"), objSize.SizeCode.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objSize.SortOrder)), "', '"), objSize.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objSize.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
			objSize.ActivityLog.SQLType = "INSERT";
			objSize.ActivityLog.TableName = "tblDefSizes";
			objSize.ActivityLog.SQL = commandText;
			objSize.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objSize.ActivityLog, sqlTransaction);
			if (transaction == null)
			{
				sqlTransaction.Commit();
			}
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex4;
		}
		finally
		{
			if (transaction == null)
			{
				sqlConnection.Close();
			}
		}
	}

	public bool Update(Size objSize, SqlTransaction transaction = null)
	{
		SqlConnection sqlConnection;
		SqlTransaction sqlTransaction;
		if (transaction == null)
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
		}
		else
		{
			sqlConnection = transaction.Connection;
			sqlTransaction = transaction;
		}
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefSizes SET  line_item_id = " + Conversions.ToString(objSize.LineItemID), ", "), " field_name = N'"), objSize.SizeName.Trim().Replace("'", "''")), "', "), " field_code = N'"), objSize.SizeCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objSize.SortOrder)), "',  "), " comments = N'"), objSize.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objSize.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objSize.EditedBy), ", "), " EditedDate= GetDate()"));
			text = ((!objSize.Inactive) ? (text + ", Inactive = 0") : (text + ", Inactive = 1"));
			text = text + " WHERE Size_id = " + Conversions.ToString(objSize.SizeID);
			SqlTransaction trans = sqlTransaction;
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			objSize.ActivityLog.SQLType = "UPDATE";
			objSize.ActivityLog.TableName = "tblDefSizes";
			objSize.ActivityLog.SQL = text;
			objSize.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSize.ActivityLog, sqlTransaction);
			objSize.ActivityLog.FormAction = "Update";
			objSize.ActivityLog.LogRef = Conversions.ToString(objSize.SizeID);
			objSize.ActivityLog.RefType = "Size ID";
			UtilityDAL.BuildActivityLog(objSize.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefsizes set  line_item_id = " + Conversions.ToString(objSize.LineItemID), ", "), " field_name = '"), objSize.SizeName.Trim().Replace("'", "\\'")), "', "), " field_code = '"), objSize.SizeCode.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objSize.SortOrder)), "',  "), " comments = '"), objSize.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objSize.IsReadOnly, "ReadOnly", "")), "'"), " where Size_Id = "), objSize.SizeID), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
			objSize.ActivityLog.SQLType = "UPDATE";
			objSize.ActivityLog.TableName = "tblDefSizes";
			objSize.ActivityLog.SQL = text;
			objSize.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objSize.ActivityLog, sqlTransaction);
			if (transaction == null)
			{
				sqlTransaction.Commit();
			}
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex4;
		}
		finally
		{
			if (transaction == null)
			{
				sqlConnection.Close();
			}
		}
	}

	public bool Deleted(Size objSize)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefSizes  WHERE Size_Id = " + Conversions.ToString(objSize.SizeID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objSize.ActivityLog.SQLType = "DELETE";
			objSize.ActivityLog.TableName = "tblDefSizes";
			objSize.ActivityLog.SQL = text;
			objSize.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSize.ActivityLog, sqlTransaction);
			objSize.ActivityLog.FormAction = "Delete";
			objSize.ActivityLog.LogRef = Conversions.ToString(objSize.SizeID);
			objSize.ActivityLog.RefType = "Size ID";
			UtilityDAL.BuildActivityLog(objSize.ActivityLog, sqlTransaction);
			text = "delete from tbldefsizes  where Size_Id = " + Conversions.ToString(objSize.SizeID) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objSize.ActivityLog.SQLType = "DELETE";
			objSize.ActivityLog.TableName = "tblDefSizes";
			objSize.ActivityLog.SQL = text;
			objSize.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objSize.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     size_id AS [Size ID], line_item_id AS [Line Item ID], field_name AS [Size Name], field_code AS [Size Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only],  CASE      WHEN Inactive = 1 THEN 'Yes'      ELSE 'No'  END AS [Inactive],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         tblDefSizes LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefSizes.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefSizes.editedby  ORDER BY Case when (sort_order is null) then 999999999 else sort_order end, [Size Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString());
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
