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
public class SubCategoryDAL
{
	[DebuggerNonUserCode]
	public SubCategoryDAL()
	{
	}

	/// <summary>
	/// </summary>
	/// <param name="objSubCategory"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(SubCategory objSubCategory)
	{
		try
		{
			string commandText = "SELECT     Defect_Id, Line_item_Id, field_name, field_code, sort_order,  comments, readonly FROM         TblDefDefects  WHERE field_name = N'" + objSubCategory.Field_Name.Replace("'", "''") + "' AND Line_item_Id = '" + Conversions.ToString(objSubCategory.Line_item_Id) + "'AND Defect_id <> '" + Conversions.ToString(objSubCategory.Defect_Id) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     Defect_Id, Line_item_Id, field_name, field_code, sort_order,  comments, readonly FROM         TblDefDefects  WHERE field_code = N'" + objSubCategory.Field_Code.Replace("'", "''") + "'  AND Line_item_Id = '" + Conversions.ToString(objSubCategory.Line_item_Id) + "' AND Defect_id <> '" + Conversions.ToString(objSubCategory.Defect_Id) + "'";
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

	public bool IsValidateForDelete(SubCategory objSubCategory)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefProducts  WHERE subcategory_id = '" + Conversions.ToString(objSubCategory.Defect_Id) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("subcategory_id", objSubCategory.Defect_Id))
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

	/// <summary>
	/// </summary>
	/// <param name="objSubCategory"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Add(SubCategory objSubCategory)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefDefects ( Line_item_Id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objSubCategory.Line_item_Id), ", N'"), objSubCategory.Field_Name.Trim().Replace("'", "''")), "', N'"), objSubCategory.Field_Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objSubCategory.SortOrder)), "', N'"), objSubCategory.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objSubCategory.IsReadOnly, "ReadOnly", "")), "', "), objSubCategory.EnteredBy), ", GetDate()) "), " Select Ident_Current('TblDefDefects')"));
			objSubCategory.Defect_Id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefDefects (Defect_Id, Line_item_Id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objSubCategory.Defect_Id), ", "), Conversions.ToString(objSubCategory.Line_item_Id)), ", N'"), objSubCategory.Field_Name.Trim().Replace("'", "''")), "', N'"), objSubCategory.Field_Code.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objSubCategory.SortOrder)), "', N'"), objSubCategory.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objSubCategory.IsReadOnly, "ReadOnly", "")), "', "), objSubCategory.EnteredBy), ", GetDate()) "));
			objSubCategory.ActivityLog.SQLType = "INSERT";
			objSubCategory.ActivityLog.TableName = "TblDefDefects";
			objSubCategory.ActivityLog.SQL = commandText;
			objSubCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSubCategory.ActivityLog, sqlTransaction);
			objSubCategory.ActivityLog.FormAction = "Save";
			objSubCategory.ActivityLog.LogRef = Conversions.ToString(objSubCategory.Defect_Id);
			objSubCategory.ActivityLog.RefType = "Sub Category ID";
			UtilityDAL.BuildActivityLog(objSubCategory.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefdefects (defect_Id, line_item_id, field_name, field_code, sort_order, comments, readonly,candela_client_id)  values (" + Conversions.ToString(objSubCategory.Defect_Id), ", "), Conversions.ToString(objSubCategory.Line_item_Id)), ", '"), objSubCategory.Field_Name.Trim().Replace("'", "\\'")), "', '"), objSubCategory.Field_Code.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objSubCategory.SortOrder)), "', '"), objSubCategory.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objSubCategory.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
			objSubCategory.ActivityLog.SQLType = "INSERT";
			objSubCategory.ActivityLog.TableName = "TblDefDefects";
			objSubCategory.ActivityLog.SQL = commandText;
			objSubCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objSubCategory.ActivityLog, sqlTransaction);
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

	public bool Update(SubCategory objSubCategory)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE TblDefDefects SET  Line_item_Id = " + Conversions.ToString(objSubCategory.Line_item_Id), ", "), " field_name = N'"), objSubCategory.Field_Name.Trim().Replace("'", "''")), "', "), " field_code = N'"), objSubCategory.Field_Code.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objSubCategory.SortOrder)), "',  "), " comments = N'"), objSubCategory.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objSubCategory.IsReadOnly, "ReadOnly", "")), "' ,"), " EditedBy= "), objSubCategory.EditedBy), ", "), " EditedDate= GetDate()"), " WHERE Defect_Id = "), objSubCategory.Defect_Id));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objSubCategory.ActivityLog.SQLType = "UPDATE";
			objSubCategory.ActivityLog.TableName = "TblDefDefects";
			objSubCategory.ActivityLog.SQL = text;
			objSubCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSubCategory.ActivityLog, sqlTransaction);
			objSubCategory.ActivityLog.FormAction = "Update";
			objSubCategory.ActivityLog.LogRef = Conversions.ToString(objSubCategory.Defect_Id);
			objSubCategory.ActivityLog.RefType = "Sub Category ID";
			UtilityDAL.BuildActivityLog(objSubCategory.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefdefects set  line_item_id = " + Conversions.ToString(objSubCategory.Line_item_Id), ", "), " field_name = '"), objSubCategory.Field_Name.Trim().Replace("'", "\\'")), "', "), " field_code = '"), objSubCategory.Field_Code.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objSubCategory.SortOrder)), "',  "), " comments = '"), objSubCategory.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objSubCategory.IsReadOnly, "ReadOnly", "")), "' "), " where defect_Id = "), objSubCategory.Defect_Id), " and  candela_client_id="), global::Utility.Utility.gintWebStoreID), " "));
			objSubCategory.ActivityLog.SQLType = "UPDATE";
			objSubCategory.ActivityLog.TableName = "TblDefDefects";
			objSubCategory.ActivityLog.SQL = text;
			objSubCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objSubCategory.ActivityLog, sqlTransaction);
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
	/// <param name="objSubCategory"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(SubCategory objSubCategory)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefDefects  WHERE Defect_Id = " + Conversions.ToString(objSubCategory.Defect_Id);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objSubCategory.ActivityLog.SQLType = "DELETE";
			objSubCategory.ActivityLog.TableName = "TblDefDefects";
			objSubCategory.ActivityLog.SQL = text;
			objSubCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSubCategory.ActivityLog, sqlTransaction);
			objSubCategory.ActivityLog.FormAction = "Delete";
			objSubCategory.ActivityLog.LogRef = Conversions.ToString(objSubCategory.Defect_Id);
			objSubCategory.ActivityLog.RefType = "Sub Category ID";
			UtilityDAL.BuildActivityLog(objSubCategory.ActivityLog, sqlTransaction);
			text = "delete from tbldefdefects  where defect_Id = " + Conversions.ToString(objSubCategory.Defect_Id) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objSubCategory.ActivityLog.SQLType = "DELETE";
			objSubCategory.ActivityLog.TableName = "TblDefDefects";
			objSubCategory.ActivityLog.SQL = text;
			objSubCategory.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objSubCategory.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     defect_id AS [SubCategory ID], line_item_id AS [Category ID], field_name AS [SubCategory Name], field_code AS [SubCategory Code], sort_order AS [Sort Order], comments AS Comments, readonly AS [Read Only],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         tblDefDefects  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefDefects.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefDefects.editedby  ORDER BY [Sort Order], [SubCategory Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSubCategoryList.ToString());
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
