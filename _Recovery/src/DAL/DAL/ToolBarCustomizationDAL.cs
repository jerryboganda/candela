using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ToolBarCustomizationDAL
{
	[DebuggerNonUserCode]
	public ToolBarCustomizationDAL()
	{
	}

	public bool Add(List<ToolBarCustomization> objModels)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " DELETE FROM tblCustomToolbar  WHERE     (group_id =" + Conversions.ToString(objModels[0].Group.GroupID) + ")";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objModels[0].ActivityLog.SQLType = "DELETE";
			objModels[0].ActivityLog.TableName = "tblCustomToolbar";
			objModels[0].ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objModels[0].ActivityLog, sqlTransaction);
			SqlParameter[] array = new SqlParameter[1] { SQLHelper.CreateParameter("@Image", SqlDbType.Image, null) };
			foreach (ToolBarCustomization objModel in objModels)
			{
				text = "INSERT INTO tblCustomToolbar  (group_id, button_index, Caption, ToolTip, Link_screen_name, Width, Height, Status,sort_order,ButtonImage)  VALUES     (" + Conversions.ToString(objModel.Group.GroupID) + "," + Conversions.ToString(objModel.ButtonIndex) + ",'" + objModel.Caption.Trim().Replace("'", "''") + "',N'" + objModel.ToolTip.Trim().Replace("'", "''") + "', '" + objModel.LinkScreenName + "' ," + Conversions.ToString(0) + "," + Conversions.ToString(0) + "," + Conversions.ToString(Convert.ToByte(objModel.Status)) + " ," + Conversions.ToString(objModel.SortOrder) + ",@Image) Select Ident_Current('tblCustomToolbar')";
				array[0].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf(objModel.Image != null, objModel.Image, DBNull.Value));
				objModel.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, array)));
				text = "INSERT INTO tblCustomToolbar  (pk_id, group_id, button_index, Caption, ToolTip, Link_screen_name, Width, Height, Status,sort_order)  VALUES     (" + Conversions.ToString(objModel.ID) + ", " + Conversions.ToString(objModel.Group.GroupID) + "," + Conversions.ToString(objModel.ButtonIndex) + ",'" + objModel.Caption.Trim().Replace("'", "''") + "',N'" + objModel.ToolTip.Trim().Replace("'", "''") + "', '" + objModel.LinkScreenName + "' ," + Conversions.ToString(0) + "," + Conversions.ToString(0) + "," + Conversions.ToString(Convert.ToByte(objModel.Status)) + " ," + Conversions.ToString(objModel.SortOrder) + " )";
				objModel.ActivityLog.SQLType = "INSERT";
				objModel.ActivityLog.TableName = "tblCustomToolbar";
				objModel.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
			}
			objModels[0].ActivityLog.FormAction = "Save";
			objModels[0].ActivityLog.LogRef = Conversions.ToString(objModels[0].Group.GroupID);
			objModels[0].ActivityLog.RefType = "Group ID";
			UtilityDAL.BuildActivityLog(objModels[0].ActivityLog, sqlTransaction);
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
	public bool Delete(int GroupID, int ShopID, string ScreenTitle, int UserID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " DELETE FROM tblCustomToolbar  WHERE     (group_id =" + Conversions.ToString(GroupID) + ")";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblCustomToolbar";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Delete";
			activityLog.ScreenTitle = ScreenTitle;
			activityLog.ShopID = ShopID;
			activityLog.LogRef = Conversions.ToString(GroupID);
			activityLog.UserID = UserID;
			activityLog.LogGroup = "Utilities";
			activityLog.RefType = "Group ID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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

	public DataTable GetAllRecords(int GroupID)
	{
		try
		{
			string empty = string.Empty;
			empty = "SELECT  top 15    tblCustomToolbar.button_index, tblCustomToolbar.Status,tblSecurityForm.FORM_CATEGORY ,  tblSecurityForm.FORM_LABEL ,tblCustomToolbar.Caption,   tblCustomToolbar.ToolTip, tblCustomToolbar.sort_Order, tblCustomToolbar.Pk_id,                               tblCustomToolbar.Link_screen_name , tblCustomToolbar.ButtonImage as Image, '' as Del              FROM         tblCustomToolbar INNER JOIN                               tblSecurityForm ON tblCustomToolbar.Link_screen_name = tblSecurityForm.FORM_NAME_New              Where (tblCustomToolbar.group_id = " + Conversions.ToString(GroupID) + " )And IsInUse = 'True' and Form_Name_New is not null ORDER BY tblCustomToolbar.button_index";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CustomToolBarList");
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
