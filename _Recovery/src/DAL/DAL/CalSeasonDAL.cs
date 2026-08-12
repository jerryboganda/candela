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
public class CalSeasonDAL
{
	[DebuggerNonUserCode]
	public CalSeasonDAL()
	{
	}

	public bool IsValidateForSave(CalSeason objCalSeason)
	{
		try
		{
			string commandText = "SELECT      calendar_season_id , field_name FROM         tblDefCalendarSeasons  WHERE field_name = N'" + objCalSeason.CalSeasonName.Replace("'", "''") + "' AND calendar_season_id <> '" + objCalSeason.CalSeasonID + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     field_name, field_code FROM         tblDefCalendarSeasons  WHERE field_code = N'" + objCalSeason.CalSeasonCode.Replace("'", "''") + "'  AND calendar_season_id <> '" + objCalSeason.CalSeasonID + "'";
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

	public bool IsValidateForDelete(CalSeason objCalSeason)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefProducts  WHERE calendar_season_id = '" + objCalSeason.CalSeasonID + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("calendar_season_id", Conversions.ToInteger(objCalSeason.CalSeasonID)))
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

	public bool Add(CalSeason objCalSeason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code],[start_season],[end_season],[sort_order] ,[comments], [readonly],  EnteredBy, EnteredDate) VALUES ( N'" + objCalSeason.CalSeasonName.Trim().Replace("'", "''"), "', N'"), objCalSeason.CalSeasonCode.Trim().Replace("'", "''")), "', "), Interaction.IIf(DateTime.Compare(objCalSeason.StartSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.StartSeason.Date) + "'", "Null")), ", "), Interaction.IIf(DateTime.Compare(objCalSeason.EndSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.EndSeason.Date) + "'", "Null")), ", "), objCalSeason.SortOrder), ",  N'"), objCalSeason.Comments.Trim().Replace("'", "''")), "' ,  '"), Interaction.IIf(objCalSeason.IsReadOnly, "ReadOnly", "")), "' ,"), objCalSeason.EnteredBy), ", GetDate()) "), " Select Ident_Current('tblDefCalendarSeasons')"));
			objCalSeason.CalSeasonID = Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null))));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO [tblDefCalendarSeasons](calendar_season_id,[field_name],[field_code],[start_season],[end_season],[sort_order] ,[comments], [readonly],  EnteredBy, EnteredDate) VALUES ( " + objCalSeason.CalSeasonID, ",N'"), objCalSeason.CalSeasonName.Trim().Replace("'", "''")), "', N'"), objCalSeason.CalSeasonCode.Trim().Replace("'", "''")), "', "), Interaction.IIf(DateTime.Compare(objCalSeason.StartSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.StartSeason.Date) + "'", "Null")), ", "), Interaction.IIf(DateTime.Compare(objCalSeason.EndSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.EndSeason.Date) + "'", "Null")), ", "), objCalSeason.SortOrder), ",  N'"), objCalSeason.Comments.Trim().Replace("'", "''")), "' ,  '"), Interaction.IIf(objCalSeason.IsReadOnly, "ReadOnly", "")), "' ,"), objCalSeason.EnteredBy), ", GetDate()) "));
			objCalSeason.ActivityLog.SQLType = "INSERT";
			objCalSeason.ActivityLog.TableName = "tblDefCalendarSeasons";
			objCalSeason.ActivityLog.SQL = commandText;
			objCalSeason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCalSeason.ActivityLog, sqlTransaction);
			objCalSeason.ActivityLog.FormAction = "Save";
			objCalSeason.ActivityLog.LogRef = objCalSeason.CalSeasonID;
			objCalSeason.ActivityLog.RefType = "Calendar Season ID";
			UtilityDAL.BuildActivityLog(objCalSeason.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefcalendarseasons(calendar_season_id,field_name,field_code,start_season,end_season,sort_order ,comments, readonly,candela_client_id) VALUES ( " + objCalSeason.CalSeasonID, ",'"), objCalSeason.CalSeasonName.Trim().Replace("'", "\\'")), "', '"), objCalSeason.CalSeasonCode.Trim().Replace("'", "\\'")), "', "), Interaction.IIf(DateTime.Compare(objCalSeason.StartSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.StartSeason.Date) + "'", "Null")), ", "), Interaction.IIf(DateTime.Compare(objCalSeason.EndSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.EndSeason.Date) + "'", "Null")), ", "), objCalSeason.SortOrder), ",  '"), objCalSeason.Comments.Trim().Replace("'", "\\'")), "' ,  '"), Interaction.IIf(objCalSeason.IsReadOnly, "ReadOnly", "")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
			objCalSeason.ActivityLog.SQLType = "INSERT";
			objCalSeason.ActivityLog.TableName = "tblDefCalendarSeasons";
			objCalSeason.ActivityLog.SQL = commandText;
			objCalSeason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCalSeason.ActivityLog, sqlTransaction);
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

	public bool Update(CalSeason objCalSeason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefCalendarSeasons SET  field_name = N'" + objCalSeason.CalSeasonName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objCalSeason.CalSeasonCode.Trim().Replace("'", "''")), "', "), " start_season = "), Interaction.IIf(DateTime.Compare(objCalSeason.StartSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.StartSeason.Date) + "'", "Null")), ","), " end_season = "), Interaction.IIf(DateTime.Compare(objCalSeason.EndSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.EndSeason.Date) + "'", "Null")), ","), " sort_order = "), objCalSeason.SortOrder), ",  "), " comments = N'"), objCalSeason.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objCalSeason.IsReadOnly, "ReadOnly", "")), "' , "), " EditedBy= "), objCalSeason.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE calendar_season_id = "), objCalSeason.CalSeasonID));
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objCalSeason.ActivityLog.SQLType = "UPDATE";
			objCalSeason.ActivityLog.TableName = "tblDefCalendarSeasons";
			objCalSeason.ActivityLog.SQL = text;
			objCalSeason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCalSeason.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefcalendarseasons set  field_name = '" + objCalSeason.CalSeasonName.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objCalSeason.CalSeasonCode.Trim().Replace("'", "\\'")), "', "), " start_season = "), Interaction.IIf(DateTime.Compare(objCalSeason.StartSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.StartSeason.Date) + "'", "Null")), ","), " end_season = "), Interaction.IIf(DateTime.Compare(objCalSeason.EndSeason, DateTime.MinValue) != 0, "'" + Conversions.ToString(objCalSeason.EndSeason.Date) + "'", "Null")), ","), " sort_order = "), objCalSeason.SortOrder), ",  "), " comments = '"), objCalSeason.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objCalSeason.IsReadOnly, "ReadOnly", "")), "'"), " where calendar_season_id = "), objCalSeason.CalSeasonID), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
			objCalSeason.ActivityLog.SQLType = "UPDATE";
			objCalSeason.ActivityLog.TableName = "tblDefCalendarSeasons";
			objCalSeason.ActivityLog.SQL = text;
			objCalSeason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCalSeason.ActivityLog, sqlTransaction);
			objCalSeason.ActivityLog.FormAction = "Update";
			objCalSeason.ActivityLog.LogRef = objCalSeason.CalSeasonID;
			objCalSeason.ActivityLog.RefType = "Calendar Season ID";
			UtilityDAL.BuildActivityLog(objCalSeason.ActivityLog, sqlTransaction);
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

	public bool Deleted(CalSeason objCalSeason)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefCalendarSeasons  WHERE calendar_season_id = " + objCalSeason.CalSeasonID;
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objCalSeason.ActivityLog.SQLType = "DELETE";
			objCalSeason.ActivityLog.TableName = "tblDefCalendarSeasons";
			objCalSeason.ActivityLog.SQL = text;
			objCalSeason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCalSeason.ActivityLog, sqlTransaction);
			text = "delete from tbldefcalendarseasons  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and calendar_season_id = " + objCalSeason.CalSeasonID;
			objCalSeason.ActivityLog.SQLType = "DELETE";
			objCalSeason.ActivityLog.TableName = "tblDefCalendarSeasons";
			objCalSeason.ActivityLog.SQL = text;
			objCalSeason.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCalSeason.ActivityLog, sqlTransaction);
			objCalSeason.ActivityLog.FormAction = "Delete";
			objCalSeason.ActivityLog.LogRef = objCalSeason.CalSeasonID;
			objCalSeason.ActivityLog.RefType = "Calendar Season ID";
			UtilityDAL.BuildActivityLog(objCalSeason.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT     calendar_season_id AS [Calendar Season ID], field_name AS [Calendar Season Name], field_code AS [Calendar Season Code], start_season AS [Start Season], end_season AS [End Season], sort_order AS [Sort Order], comments AS Comments, readonly AS ReadOnly,   EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate FROM         tblDefCalendarSeasons  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefCalendarSeasons.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefCalendarSeasons.editedby ORDER BY [Sort Order],  [Calendar Season Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCalendarSeasonList.ToString());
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
