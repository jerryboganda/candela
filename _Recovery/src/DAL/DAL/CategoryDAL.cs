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
public class CategoryDAL
{
	[DebuggerNonUserCode]
	public CategoryDAL()
	{
	}

	public bool IsValidateForSave(Category objCategory)
	{
		try
		{
			string commandText = "SELECT     category_id, line_item_id, field_name, field_code, sort_order,  comments, readonly FROM         tblDefCategory  WHERE field_name = N'" + objCategory.CategoryName.Replace("'", "''") + "' AND category_id <> " + Conversions.ToString(objCategory.CategoryID) + " AND line_item_id = " + Conversions.ToString(objCategory.LineItemID);
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     category_id, line_item_id, field_name, field_code, sort_order,  comments, readonly FROM         tblDefCategory  WHERE field_code = N'" + objCategory.CategoryCode.Replace("'", "''") + "'  AND category_id <> " + Conversions.ToString(objCategory.CategoryID) + " AND line_item_id = " + Conversions.ToString(objCategory.LineItemID);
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
	/// <param name="objCategory"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(Category objCategory)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefDefects  WHERE line_item_id = '" + Conversions.ToString(objCategory.CategoryID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefDefects)");
				}
			}
			commandText = string.Empty;
			commandText = "SELECT     *   FROM         tblDefProducts  WHERE Category_id = '" + Conversions.ToString(objCategory.CategoryID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("Category_id", objCategory.CategoryID))
			{
				throw new Exception(global::Utility.Utility.gstrMsgDefaultValueForLineItem);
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

	public bool Add(Category objCategory)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefCategory ( line_item_id, field_name, field_code, sort_order, comments, readonly,  EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objCategory.LineItemID), ", N'"), objCategory.CategoryName.Trim().Replace("'", "''")), "', N'"), objCategory.CategoryCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objCategory.SortOrder)), "', N'"), objCategory.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objCategory.IsReadOnly, "ReadOnly", "")), "', "), objCategory.EnteredBy), ", GetDate()) "), " Select Ident_Current('tblDefCategory')"));
			objCategory.CategoryID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefCategory (category_id, line_item_id, field_name, field_code, sort_order, comments, readonly,  EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objCategory.CategoryID), ", "), Conversions.ToString(objCategory.LineItemID)), ", N'"), objCategory.CategoryName.Trim().Replace("'", "''")), "', N'"), objCategory.CategoryCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objCategory.SortOrder)), "', N'"), objCategory.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objCategory.IsReadOnly, "ReadOnly", "")), "', "), objCategory.EnteredBy), ", GetDate()) "));
			objCategory.ActivityLog.SQLType = "INSERT";
			objCategory.ActivityLog.TableName = "tblDefCategory";
			objCategory.ActivityLog.SQL = commandText;
			objCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCategory.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefcategory (category_id, line_item_id, field_name, field_code, sort_order, comments, readonly,candela_client_id)  values (" + Conversions.ToString(objCategory.CategoryID), ", "), Conversions.ToString(objCategory.LineItemID)), ", '"), objCategory.CategoryName.Trim().Replace("'", "\\'")), "', '"), objCategory.CategoryCode.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objCategory.SortOrder)), "', '"), objCategory.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objCategory.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
			objCategory.ActivityLog.SQLType = "INSERT";
			objCategory.ActivityLog.TableName = "tblDefCategory";
			objCategory.ActivityLog.SQL = commandText;
			objCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCategory.ActivityLog, sqlTransaction);
			objCategory.ActivityLog.FormAction = "Save";
			objCategory.ActivityLog.LogRef = Conversions.ToString(objCategory.CategoryID);
			objCategory.ActivityLog.RefType = "Category ID";
			UtilityDAL.BuildActivityLog(objCategory.ActivityLog, sqlTransaction);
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
	/// <param name="objCategory"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(Category objCategory)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefCategory SET  line_item_id = " + Conversions.ToString(objCategory.LineItemID), ", "), " field_name = N'"), objCategory.CategoryName.Trim().Replace("'", "''")), "', "), " field_code = N'"), objCategory.CategoryCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objCategory.SortOrder)), "',  "), " comments = N'"), objCategory.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objCategory.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objCategory.EditedBy), ", "), " EditedDate= GetDate()"), " WHERE category_id = "), objCategory.CategoryID));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objCategory.ActivityLog.SQLType = "UPDATE";
			objCategory.ActivityLog.TableName = "tblDefCategory";
			objCategory.ActivityLog.SQL = text;
			objCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCategory.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefcategory set  line_item_id = " + Conversions.ToString(objCategory.LineItemID), ", "), " field_name = '"), objCategory.CategoryName.Trim().Replace("'", "\\'")), "', "), " field_code = '"), objCategory.CategoryCode.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objCategory.SortOrder)), "',  "), " comments = '"), objCategory.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objCategory.IsReadOnly, "ReadOnly", "")), "'"), " where category_id = "), objCategory.CategoryID), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
			objCategory.ActivityLog.SQLType = "UPDATE";
			objCategory.ActivityLog.TableName = "tblDefCategory";
			objCategory.ActivityLog.SQL = text;
			objCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCategory.ActivityLog, sqlTransaction);
			objCategory.ActivityLog.FormAction = "Update";
			objCategory.ActivityLog.LogRef = Conversions.ToString(objCategory.CategoryID);
			objCategory.ActivityLog.RefType = "Category ID";
			UtilityDAL.BuildActivityLog(objCategory.ActivityLog, sqlTransaction);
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

	public bool Deleted(Category objCategory)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefCategory  WHERE category_id = " + Conversions.ToString(objCategory.CategoryID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objCategory.ActivityLog.SQLType = "DELETE";
			objCategory.ActivityLog.TableName = "tblDefCategory";
			objCategory.ActivityLog.SQL = text;
			objCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCategory.ActivityLog, sqlTransaction);
			text = "delete from tbldefcategory  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and category_id = " + Conversions.ToString(objCategory.CategoryID);
			objCategory.ActivityLog.SQLType = "DELETE";
			objCategory.ActivityLog.TableName = "tblDefCategory";
			objCategory.ActivityLog.SQL = text;
			objCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCategory.ActivityLog, sqlTransaction);
			objCategory.ActivityLog.FormAction = "Delete";
			objCategory.ActivityLog.LogRef = Conversions.ToString(objCategory.CategoryID);
			objCategory.ActivityLog.RefType = "Category ID";
			UtilityDAL.BuildActivityLog(objCategory.ActivityLog, sqlTransaction);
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
	///  CR# 2639 Product Screen: All configuration popup should be ordered by sort order then name
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     category_id AS [Category ID], line_item_id AS [Line Item ID], field_name AS [Category Name], field_code AS [Category Code], sort_order AS [Sort Order],  comments AS Comments, readonly AS [Read Only],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         tblDefCategory   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefCategory.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefCategory.editedby  ORDER BY [Sort Order], [Category Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString());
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
