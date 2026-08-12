using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class TemplateDAL
{
	[DebuggerNonUserCode]
	public TemplateDAL()
	{
	}

	public bool IsValidateForSave(Template objTemplate)
	{
		try
		{
			string commandText = "SELECT     Template_Id, Line_item_Id, field_name, field_code, sort_order FROM         TblDefTemplate  WHERE field_name = N'" + objTemplate.Field_Name.Replace("'", "''") + "' AND Template_id <> '" + Conversions.ToString(objTemplate.Template_ID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     Template_Id, Line_item_Id, field_name, field_code, sort_order FROM         TblDefTemplate  WHERE field_code = N'" + objTemplate.Field_Code.Replace("'", "''") + "' AND Template_id <> '" + Conversions.ToString(objTemplate.Template_ID) + "'";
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
	/// <param name="objTemplate"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(Template objTemplate)
	{
		try
		{
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(Template objTemplate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO TblDefTemplate ( Line_item_Id, field_name, field_code, sort_order, EnteredBy, EnteredDate)  VALUES ( " + Conversions.ToString(objTemplate.Line_item_Id) + ", N'" + objTemplate.Field_Name.Trim().Replace("'", "''") + "', N'" + objTemplate.Field_Code.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objTemplate.SortOrder) + "', " + Conversions.ToString(objTemplate.EnteredBy) + ", GetDate())  Select Ident_Current('TblDefTemplate')";
			objTemplate.Template_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO TblDefTemplate (Template_Id, Line_item_Id, field_name, field_code, sort_order, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(objTemplate.Template_ID) + ", " + Conversions.ToString(objTemplate.Line_item_Id) + ", N'" + objTemplate.Field_Name.Trim().Replace("'", "''") + "', N'" + objTemplate.Field_Code.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objTemplate.SortOrder) + "', " + Conversions.ToString(objTemplate.EnteredBy) + ", GetDate()) ";
			objTemplate.ActivityLog.SQLType = "INSERT";
			objTemplate.ActivityLog.TableName = "TblDefTemplate";
			objTemplate.ActivityLog.SQL = commandText;
			objTemplate.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTemplate.ActivityLog, sqlTransaction);
			objTemplate.ActivityLog.SQLType = "INSERT";
			objTemplate.ActivityLog.TableName = "TblDefTemplate";
			objTemplate.ActivityLog.SQL = commandText;
			objTemplate.ActivityLog.ShopID = -1;
			objTemplate.ActivityLog.FormAction = "Save";
			objTemplate.ActivityLog.LogRef = Conversions.ToString(objTemplate.Template_ID);
			objTemplate.ActivityLog.RefType = "Template ID";
			UtilityDAL.BuildActivityLog(objTemplate.ActivityLog, sqlTransaction);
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
	/// <param name="objTemplate"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(Template objTemplate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE TblDefTemplate SET  Line_item_Id = " + Conversions.ToString(objTemplate.Line_item_Id) + ",  field_name = N'" + objTemplate.Field_Name.Trim().Replace("'", "''") + "',  field_code = N'" + objTemplate.Field_Code.Trim().Replace("'", "''") + "',  sort_order = '" + Conversions.ToString(objTemplate.SortOrder) + "'  , EditedBy= " + Conversions.ToString(objTemplate.EditedBy) + ",  EditedDate= GetDate()  WHERE Template_Id = " + Conversions.ToString(objTemplate.Template_ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTemplate.ActivityLog.SQLType = "UPDATE";
			objTemplate.ActivityLog.TableName = "TblDefTemplate";
			objTemplate.ActivityLog.SQL = text;
			objTemplate.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTemplate.ActivityLog, sqlTransaction);
			objTemplate.ActivityLog.SQLType = "UPDATE";
			objTemplate.ActivityLog.TableName = "TblDefTemplate";
			objTemplate.ActivityLog.SQL = text;
			objTemplate.ActivityLog.ShopID = -1;
			objTemplate.ActivityLog.FormAction = "Update";
			objTemplate.ActivityLog.LogRef = Conversions.ToString(objTemplate.Template_ID);
			objTemplate.ActivityLog.RefType = "Template ID";
			UtilityDAL.BuildActivityLog(objTemplate.ActivityLog, sqlTransaction);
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

	public bool Deleted(Template objTemplate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefTemplate  WHERE Template_Id = " + Conversions.ToString(objTemplate.Template_ID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objTemplate.ActivityLog.SQLType = "DELETE";
			objTemplate.ActivityLog.TableName = "TblDefTemplate";
			objTemplate.ActivityLog.SQL = text;
			objTemplate.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objTemplate.ActivityLog, sqlTransaction);
			objTemplate.ActivityLog.SQLType = "DELETE";
			objTemplate.ActivityLog.TableName = "TblDefTemplate";
			objTemplate.ActivityLog.SQL = text;
			objTemplate.ActivityLog.ShopID = -1;
			objTemplate.ActivityLog.FormAction = "Delete";
			objTemplate.ActivityLog.LogRef = Conversions.ToString(objTemplate.Template_ID);
			objTemplate.ActivityLog.RefType = "Template ID";
			UtilityDAL.BuildActivityLog(objTemplate.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     Template_id AS [Template ID], line_item_id AS [Line Item ID], field_name AS [Template Name], field_code AS [Template Code], sort_order AS [Sort Order],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM         TblDefTemplate  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = TblDefTemplate.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = TblDefTemplate.editedby  ORDER BY [Sort Order], [Template Code]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetTemplate.ToString());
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
