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
public class CombinationDAL
{
	[DebuggerNonUserCode]
	public CombinationDAL()
	{
	}

	/// <summary>
	/// </summary>
	/// <param name="objCombinations"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(Combinations objCombinations)
	{
		try
		{
			string commandText = "SELECT     combinition_id AS [Combinition ID], line_item_id AS [Line Item ID], field_name AS [Combinition Name], field_code AS [Combinition Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefCombinitions   WHERE field_name = N'" + objCombinations.CombinationName.Replace("'", "''") + "' AND line_item_id = " + Conversions.ToString(objCombinations.LineItemID);
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     combinition_id AS [Combinition ID], line_item_id AS [Line Item ID], field_name AS [Combinition Name], field_code AS [Combinition Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefCombinitions   WHERE field_code = N'" + objCombinations.CombinationCode.Replace("'", "''") + "' AND line_item_id = " + Conversions.ToString(objCombinations.LineItemID);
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

	public bool IsValidateForUpdate(Combinations objCombinations)
	{
		try
		{
			string commandText = "SELECT     combinition_id AS [Combinition ID], line_item_id AS [Line Item ID], field_name AS [Combinition Name], field_code AS [Combinition Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefCombinitions   WHERE field_name = N'" + objCombinations.CombinationName.Replace("'", "''") + "' AND line_item_id = " + Conversions.ToString(objCombinations.LineItemID) + " AND combinition_id <> '" + Conversions.ToString(objCombinations.CombinationID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     combinition_id AS [Combinition ID], line_item_id AS [Line Item ID], field_name AS [Combinition Name], field_code AS [Combinition Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         tblDefCombinitions   WHERE field_code = N'" + objCombinations.CombinationCode.Replace("'", "''") + "' AND line_item_id = " + Conversions.ToString(objCombinations.LineItemID) + " AND combinition_id <> '" + Conversions.ToString(objCombinations.CombinationID) + "'";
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
	/// <param name="objCombinations"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(Combinations objCombinations)
	{
		try
		{
			string commandText = "SELECT     combinition_id  FROM        tblProductItem   WHERE  Combinition_ID = '" + Conversions.ToString(objCombinations.CombinationID) + "'";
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT combinition_id AS [Combinition ID],  line_item_id AS [Line Item ID],  field_name AS [Combinition Name],  field_code AS [Combinition Code],  sort_order AS [Sort Order],  comments AS Comments,  readonly AS [Read Only],  CASE      WHEN Inactive = 1 THEN 'Yes'      ELSE 'No'  END AS [Inactive],  EnteredUser.user_name AS [Entered By],  EnteredDate,  EditedUser.user_name AS [Edited By],  EditedDate  FROM tblDefCombinitions  LEFT OUTER JOIN tblsecurityuser EnteredUser  ON EnteredUser.user_id = tblDefCombinitions.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser  ON EditedUser.user_id = tblDefCombinitions.editedby  ORDER BY CASE WHEN (sort_order IS NULL) THEN 999999999 ELSE sort_order END, [Combinition Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString());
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

	public bool Add(Combinations objCombinations, SqlTransaction transaction = null)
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
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefCombinitions (line_item_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate) VALUES (  " + Conversions.ToString(objCombinations.LineItemID), ",N'"), objCombinations.CombinationName.Trim().Replace("'", "''")), "', N'"), objCombinations.CombinationCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objCombinations.SortOrder)), "', N'"), objCombinations.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objCombinations.IsReadOnly, "ReadOnly", "")), "', "), objCombinations.EnteredBy), ", GetDate()) "), " Select Ident_Current('tblDefCombinitions')"));
			objCombinations.CombinationID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefCombinitions (combinition_id,line_item_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate) VALUES ( " + Conversions.ToString(objCombinations.CombinationID), ", "), Conversions.ToString(objCombinations.LineItemID)), ",N'"), objCombinations.CombinationName.Trim().Replace("'", "''")), "', N'"), objCombinations.CombinationCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objCombinations.SortOrder)), "', N'"), objCombinations.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objCombinations.IsReadOnly, "ReadOnly", "")), "', "), objCombinations.EnteredBy), ", GetDate()) "));
			objCombinations.ActivityLog.SQLType = "INSERT";
			objCombinations.ActivityLog.TableName = "tblDefCombinitions";
			objCombinations.ActivityLog.SQL = commandText;
			objCombinations.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCombinations.ActivityLog, sqlTransaction);
			objCombinations.ActivityLog.FormAction = "Save";
			objCombinations.ActivityLog.LogRef = Conversions.ToString(objCombinations.CombinationID);
			objCombinations.ActivityLog.RefType = "Combination ID";
			UtilityDAL.BuildActivityLog(objCombinations.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefcombinitions (combinition_id,line_item_id, field_name, field_code, sort_order, comments, readonly,candela_client_id) values ( " + Conversions.ToString(objCombinations.CombinationID), ", "), Conversions.ToString(objCombinations.LineItemID)), ",'"), objCombinations.CombinationName.Trim().Replace("'", "\\'")), "', '"), objCombinations.CombinationCode.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objCombinations.SortOrder)), "', '"), objCombinations.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objCombinations.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
			objCombinations.ActivityLog.SQLType = "INSERT";
			objCombinations.ActivityLog.TableName = "tblDefCombinitions";
			objCombinations.ActivityLog.SQL = commandText;
			objCombinations.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCombinations.ActivityLog, sqlTransaction);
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

	public bool Update(Combinations objCombinations, SqlTransaction transaction = null)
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
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefCombinitions SET  field_name = N'" + objCombinations.CombinationName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objCombinations.CombinationCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objCombinations.SortOrder)), "',  "), " comments = N'"), objCombinations.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objCombinations.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objCombinations.EditedBy), ", "), " EditedDate= GetDate()"));
			text = ((!objCombinations.Inactive) ? (text + ", Inactive = 0") : (text + ", Inactive = 1"));
			text = text + " WHERE combinition_id = " + Conversions.ToString(objCombinations.CombinationID);
			SqlTransaction trans = sqlTransaction;
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			objCombinations.ActivityLog.SQLType = "UPDATE";
			objCombinations.ActivityLog.TableName = "tblDefCombinitions";
			objCombinations.ActivityLog.SQL = text;
			objCombinations.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCombinations.ActivityLog, sqlTransaction);
			objCombinations.ActivityLog.FormAction = "Update";
			objCombinations.ActivityLog.LogRef = Conversions.ToString(objCombinations.CombinationID);
			objCombinations.ActivityLog.RefType = "Combination ID";
			UtilityDAL.BuildActivityLog(objCombinations.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefcombinitions set  field_name = '" + objCombinations.CombinationName.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objCombinations.CombinationCode.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objCombinations.SortOrder)), "',  "), " comments = '"), objCombinations.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objCombinations.IsReadOnly, "ReadOnly", "")), "' "), " where combinition_id = "), objCombinations.CombinationID), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
			objCombinations.ActivityLog.SQLType = "UPDATE";
			objCombinations.ActivityLog.TableName = "tblDefCombinitions";
			objCombinations.ActivityLog.SQL = text;
			objCombinations.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCombinations.ActivityLog, sqlTransaction);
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

	/// <summary>
	/// </summary>
	/// <param name="objCombinations"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(Combinations objCombinations)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefCombinitions  WHERE combinition_id = " + Conversions.ToString(objCombinations.CombinationID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objCombinations.ActivityLog.SQLType = "DELETE";
			objCombinations.ActivityLog.TableName = "tblDefCombinitions";
			objCombinations.ActivityLog.SQL = text;
			objCombinations.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCombinations.ActivityLog, sqlTransaction);
			objCombinations.ActivityLog.FormAction = "Delete";
			objCombinations.ActivityLog.LogRef = Conversions.ToString(objCombinations.CombinationID);
			objCombinations.ActivityLog.RefType = "Combination ID";
			UtilityDAL.BuildActivityLog(objCombinations.ActivityLog, sqlTransaction);
			text = "delete from tbldefcombinitions  where combinition_id = " + Conversions.ToString(objCombinations.CombinationID) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objCombinations.ActivityLog.SQLType = "DELETE";
			objCombinations.ActivityLog.TableName = "tblDefCombinitions";
			objCombinations.ActivityLog.SQL = text;
			objCombinations.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCombinations.ActivityLog, sqlTransaction);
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
