using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ValidationsDAL
{
	[DebuggerNonUserCode]
	public ValidationsDAL()
	{
	}

	public DataTable GetDatabaseObjects(string strObjectType)
	{
		DataTable dataTable = new DataTable();
		string selectCommandText = "";
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strObjectType, "Tables", TextCompare: true) == 0)
			{
				selectCommandText = "SELECT name FROM sys.Tables Where is_ms_shipped = 0 ORDER BY name";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strObjectType, "Views", TextCompare: true) == 0)
			{
				selectCommandText = "SELECT name FROM sys.Views ORDER BY name";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strObjectType, "Stored Procdures", TextCompare: true) == 0)
			{
				selectCommandText = "SELECT name FROM sysobjects WHERE xtype = 'P' AND category <> 2 ORDER BY name";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strObjectType, "Functions", TextCompare: true) == 0)
			{
				selectCommandText = "SELECT name FROM sysobjects WHERE type IN ('TF', 'FN') ORDER BY name";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object GetRCMSKeysFromDB()
	{
		DataTable dataTable = new DataTable();
		string text = "";
		try
		{
			text = "SELECT config_no, '[' + CAST(config_no AS varchar(5)) + '] ' + config_name AS Config FROM tblRCMSConfiguration ORDER BY config_no";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object GetFormNamesFromDB()
	{
		DataTable dataTable = new DataTable();
		string text = "";
		try
		{
			text = "SELECT form_name FROM tblSecurityForm WHERE IsInUse = 1";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool InsertRCMSKeys(string strNo, string strName, string strValue)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblRCMSConfiguration(config_no, config_name, config_value)  VALUES('" + strNo + "', '" + strName + "', '" + strValue + "') select Ident_Current('tblRCMSConfiguration')";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblRCMSConfiguration(config_id, config_no, config_name, config_value)  VALUES(" + Conversions.ToString(num) + ",'" + strNo + "', '" + strName + "', '" + strValue + "')";
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "INSERT";
			activityLog.TableName = "tblRCMSConfiguration";
			activityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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

	public bool InsertSecurityForms(string strFormName, string strFormLabel, string strFormCategory, string strIsInUse, string strSortOrder, string strFormNameNew, XmlNodeList formControls)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			bool flag = default(bool);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strIsInUse, "NULL", TextCompare: true) == 0)
			{
				flag = false;
			}
			int num = default(int);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSortOrder, "NULL", TextCompare: true) == 0)
			{
				num = 0;
			}
			string commandText = "select count(*) from [tblSecurityForm] where [Form_Name]='" + strFormName + "'";
			if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null))) == 0)
			{
				commandText = "INSERT INTO [tblSecurityForm]([FORM_NAME], [FORM_LABEL], [FORM_CATEGORY] ,[IsInUse] ,[SortOrder] ,[Form_Name_New])  VALUES('" + strFormName + "', '" + strFormLabel + "', '" + strFormCategory + "', '" + Conversions.ToString(flag) + "', '" + Conversions.ToString(num) + "', '" + strFormNameNew + "') select ident_current('tblSecurityForm')";
				int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO [tblSecurityForm](form_id , [FORM_NAME], [FORM_LABEL], [FORM_CATEGORY] ,[IsInUse] ,[SortOrder] ,[Form_Name_New])  VALUES(" + Conversions.ToString(num2) + " ,  '" + strFormName + "', '" + strFormLabel + "', '" + strFormCategory + "', '" + Conversions.ToString(flag) + "', '" + Conversions.ToString(num) + "', '" + strFormNameNew + "')";
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "INSERT";
				activityLog.TableName = "tblSecurityForm";
				activityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				foreach (XmlNode formControl in formControls)
				{
					commandText = "INSERT INTO tblSecurityFormControl(FormID, ControlCaption, ControlName) VALUES(" + Conversions.ToString(num2) + ", '" + formControl.Attributes["ControlCaption"].Value + "', '" + formControl.Attributes["ControlName"].Value + "') select ident_current('tblSecurityFormControl')";
					int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					commandText = "INSERT INTO tblSecurityFormControl(ControlID, FormID, ControlCaption, ControlName) VALUES(" + Conversions.ToString(num3) + " ,  " + Conversions.ToString(num2) + ", '" + formControl.Attributes["ControlCaption"].Value + "', '" + formControl.Attributes["ControlName"].Value + "')";
					activityLog.SQLType = "INSERT";
					activityLog.TableName = "tblSecurityFormControl";
					activityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
				sqlTransaction.Commit();
			}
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
