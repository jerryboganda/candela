using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using SMSUtility;
using Utility;

namespace DAL;
public class ReportAlertsDal
{
	[DebuggerNonUserCode]
	public ReportAlertsDal()
	{
	}

	public bool IsValidateForSave(ReportAlerts objReportAlerts)
	{
		try
		{
			string commandText = "  SELECT     Alert_Id, Alert_Name [Alert Name], Daily, Weekly, Monthly FROM         dbo.tblAlertsMaster  WHERE Alert_Name = '" + objReportAlerts.AlertName.Replace("'", "''") + "' AND Alert_id <> '" + Conversions.ToString(objReportAlerts.LineItemID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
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
	/// <param name="objReportAlerts"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(ReportAlerts objReportAlerts)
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

	public bool IsValidateForUpdate(ReportAlerts objReportAlerts)
	{
		try
		{
			return IsValidateForSave(objReportAlerts);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(ReportAlerts objReportAlerts)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "INSERT INTO tblAlertsMaster ( alert_name, Daily, Weekly, Monthly, user_list, report_template_list, alert_type, creation_date, GeneratedTime, GeneratedStatus)  VALUES ( '" + objReportAlerts.AlertName.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objReportAlerts.Daily) + "', '" + Conversions.ToString(objReportAlerts.Weekly) + "', '" + Conversions.ToString(objReportAlerts.Monthly) + "', '" + objReportAlerts.UserList + "', '" + objReportAlerts.Report_Template_List + "', '" + objReportAlerts.AlertType + "', getdate(), '" + objReportAlerts.GeneratedTime + "', '" + Conversions.ToString(objReportAlerts.GeneratedStatus) + "' )  Select Ident_Current('tblAlertsMaster')";
			objReportAlerts.LineItemID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objReportAlerts.ActivityLog.SQLType = "INSERT";
			objReportAlerts.ActivityLog.TableName = "tblAlertsMaster";
			objReportAlerts.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objReportAlerts.ActivityLog, sqlTransaction);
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
	/// <param name="objReportAlerts"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(ReportAlerts objReportAlerts)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			object right = "false";
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tblAlertsMaster set alert_name='" + objReportAlerts.AlertName.Trim().Replace("'", "''"), "', Daily='"), Conversions.ToString(objReportAlerts.Daily)), "', Weekly='"), Conversions.ToString(objReportAlerts.Weekly)), "', Monthly='"), Conversions.ToString(objReportAlerts.Monthly)), "', user_list='"), objReportAlerts.UserList), "', report_template_list='"), objReportAlerts.Report_Template_List), "', alert_type='"), objReportAlerts.AlertType), "', GeneratedTime='"), objReportAlerts.GeneratedTime), "', GeneratedStatus='"), right), "' where alert_id="), objReportAlerts.LineItemID), " "));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objReportAlerts.ActivityLog.SQLType = "UPDATE";
			objReportAlerts.ActivityLog.TableName = "tblAlertsMaster";
			objReportAlerts.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objReportAlerts.ActivityLog, sqlTransaction);
			objReportAlerts.ActivityLog.FormAction = "Update";
			UtilityDAL.BuildActivityLog(objReportAlerts.ActivityLog, sqlTransaction);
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

	public bool Deleted(ReportAlerts objReportAlerts)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblAlertsMaster  WHERE alert_id = " + Conversions.ToString(objReportAlerts.LineItemID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objReportAlerts.ActivityLog.SQLType = "DELETE";
			objReportAlerts.ActivityLog.TableName = "tblAlertsMaster";
			objReportAlerts.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objReportAlerts.ActivityLog, sqlTransaction);
			objReportAlerts.ActivityLog.FormAction = "Delete";
			UtilityDAL.BuildActivityLog(objReportAlerts.ActivityLog, sqlTransaction);
			text = "Delete from tblalertmessages where masterID=" + Conversions.ToString(objReportAlerts.LineItemID);
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			objReportAlerts.ActivityLog.SQLType = "DELETE";
			objReportAlerts.ActivityLog.TableName = "tblAlertsMaster";
			objReportAlerts.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objReportAlerts.ActivityLog, sqlTransaction);
			objReportAlerts.ActivityLog.FormAction = "Delete";
			UtilityDAL.BuildActivityLog(objReportAlerts.ActivityLog, sqlTransaction);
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
	public bool DeleteAlertMessages(string strDelteIDs)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = ((strDelteIDs.Length != 0) ? (" delete from   tblAlertMessages where Message_Log_Id not in( " + strDelteIDs + ")") : " delete  from   tblAlertMessages ");
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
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
			string text = "SELECT     Alert_Id, Alert_Name [Alert Name], Daily, Weekly, Monthly, user_list, report_template_list,GeneratedTime FROM         dbo.tblAlertsMaster ";
			if (strCondition.Length > 0)
			{
				text = text + " where alert_type='" + strCondition + "'";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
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

	public DataTable GetConfigValue(string strCondition = "")
	{
		try
		{
			string text = "SELECT      config_value FROM tblRCMSConfiguration ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) <= 0) ? (text + " WHERE     (config_name = 'MobilePort') ") : (text + " WHERE     (config_name = '" + strCondition + "') "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsReportsGenerated()
	{
		try
		{
			string text = GetConfigValue("Alert_Generated_Date").Rows[0][0].ToString();
			if (text.Length > 2)
			{
				if (DateTime.Compare(DateTime.Now.Date, Conversions.ToDate(text).Date) <= 0)
				{
					return true;
				}
				return false;
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	public bool IsTimeToGenerateReports()
	{
		try
		{
			string text = GetConfigValue("Alert_Generated_Date").Rows[0][0].ToString();
			string text2 = GetConfigValue("Alert_daily_time").Rows[0][0].ToString();
			if (text.Length > 2 && text2.Length > 2)
			{
				if (!(Conversions.ToDate(text2).TimeOfDay >= DateTime.Now.TimeOfDay))
				{
					return true;
				}
				return false;
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	public bool IsReportAlreadyGenerated()
	{
		try
		{
			string text = "false";
			string text2 = GetConfigValue("Alert_Generated_Date").Rows[0][0].ToString();
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			if (text2.Length > 2)
			{
				if (DateTime.Compare(Conversions.ToDate(text2).Date, DateTime.Now.Date) < 0)
				{
					SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
					try
					{
						string text3 = " update tblAlertsMaster set GeneratedStatus = '" + text + "' ";
						string commandText = text3;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
						sqlTransaction.Commit();
						return false;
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
				}
				if (DateTime.Compare(Conversions.ToDate(text2).Date, DateTime.Now.Date) == 0)
				{
					string text3 = " select * from  tblAlertsMaster where GeneratedStatus = '" + text + "' ";
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text3, SQLHelper.CON_STR);
					DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
					sqlDataAdapter.Fill(dataTable);
					if (dataTable.Rows.Count == 0)
					{
						return true;
					}
				}
				return false;
			}
		}
		catch (SqlException ex5)
		{
			ProjectData.SetProjectError(ex5);
			SqlException ex6 = ex5;
			throw ex6;
		}
		bool result = default(bool);
		return result;
	}

	public bool SendLogMessages(List<string> MsgList = null, string strCondition = "", bool IsAutoAlert = false)
	{
		string text = string.Empty;
		checked
		{
			try
			{
				string text2 = SQLHelper.CON_STR;
				if (!text2.Contains("Data Source"))
				{
					text2 = (SQLHelper.CON_STR = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f"));
				}
				global::Utility.Utility.SmtpServer = global::Utility.Utility.GetSystemConfigurationValue("Pop3Server", text2);
				global::Utility.Utility.MailSender = global::Utility.Utility.GetSystemConfigurationValue("EMailFromAddress", text2);
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("MobilePort", text2);
				string selectCommandText = "SELECT     * FROM         tblAlertMessages ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					UpdateSendAlertEmailValue("True");
					ClassSMS classSMS = new ClassSMS();
					int num = 0;
					string text3 = string.Empty;
					string text4 = string.Empty;
					int num2 = default(int);
					int num3 = default(int);
					foreach (DataRow row in dataTable.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Message_type"], "E-Mail", TextCompare: true))
						{
							try
							{
								if (IsAutoAlert)
								{
									global::Utility.Utility.SendMailForAutoAlert(global::Utility.Utility.MailSender, "", Conversions.ToString(row["Message_to"]), Conversions.ToString(row["Message_title"]), Conversions.ToString(row["Message_body"]), Conversions.ToString(row["Attachment_Path"]), IS_HTMLFormat: false);
								}
								else
								{
									global::Utility.Utility.SendMail(global::Utility.Utility.MailSender, "", Conversions.ToString(row["Message_to"]), Conversions.ToString(row["Message_title"]), Conversions.ToString(row["Message_body"]), Conversions.ToString(row["Attachment_Path"]), IS_HTMLFormat: false);
								}
								text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + "Email sent successfully to:", row["Message_to"]), '\n'));
								num2 = ((!IsAutoAlert) ? (num2 + 1) : row["Message_to"].ToString().Trim().TrimEnd(';')
									.Split(';')
									.Length);
								selectCommandText = " update tblrcmsconfiguration set config_value = '" + Strings.Format(DateTime.Now, "yyyy-MM-dd hh:mm:ss tt") + "' where config_name = 'Alert_Generated_Date' ";
								SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, selectCommandText, null);
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								text4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text4 + "Error occured while sending email to: ", row["Message_to"]), " ("), ex2.Message), ")"), '\n'));
								text = ((text.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", row[0])) : Conversions.ToString(row[0]));
								UpdateSendAlertEmailValue("False");
								ProjectData.ClearProjectError();
							}
						}
						else
						{
							string text5 = Conversions.ToString(row["Message_to"]);
							string message = Conversions.ToString(row["Message_body"]);
							try
							{
								classSMS.SendSMS(text5.Trim().Replace("-", ""), message, "COM" + systemConfigurationValue.ToString());
								num2++;
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								num3++;
								text = ((text.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", row[0])) : Conversions.ToString(row[0]));
								UpdateSendAlertEmailValue("False");
								ProjectData.ClearProjectError();
							}
						}
					}
					if (num2 > 0)
					{
						text3 = "Message sent to " + Conversions.ToString(num2) + " Contacts\r\n" + text3;
					}
					if (num3 > 0)
					{
						text4 = "Message could not send to " + Conversions.ToString(num3) + " Contacts \r\n" + text4;
					}
					DeleteAlertMessages(text);
					if (MsgList != null)
					{
						MsgList.Add(text3);
						MsgList.Add(text4);
						MsgList.TrimExcess();
					}
					UpdateSendAlertEmailValue("False");
					return true;
				}
				return false;
			}
			catch (SqlException ex5)
			{
				ProjectData.SetProjectError(ex5);
				SqlException ex6 = ex5;
				UpdateSendAlertEmailValue("False");
				throw ex6;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				UpdateSendAlertEmailValue("False");
				throw ex8;
			}
			finally
			{
			}
		}
	}

	private void UpdateSendAlertEmailValue(string value)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "Update tblRCMSConfiguration set config_value = '" + value + "' where config_name = 'SendALertEmails'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			sqlTransaction.Commit();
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

	public DataTable GetAutoStrConfiguration()
	{
		try
		{
			string strSql = "select p.shop_id, '['+s.shop_code+']' + ' ' + s.shop_name as [Shop],AutoAlertSTREmailAddress as [Email],AutoRcvSTRDays,AutoRcvSTRDays as [Auto STR Receive Days],AutoEmailAlertDaysRcvSTR,AutoEmailAlertDaysRcvSTR as [Alert Email for Receive Days]  ,AutoEmailAlertDaysDispatchSTR, AutoEmailAlertDaysDispatchSTR as [Alert Email for Dispatch Days]  from (   select shop_id,config_name,config_value  from tblshopconfiguration where config_name in ('AutoAlertSTREmailAddress','AutoRcvSTRDays','AutoEmailAlertDaysRcvSTR', 'AutoEmailAlertDaysDispatchSTR')   ) d pivot (max(config_value) for [config_name] in (\"AutoAlertSTREmailAddress\",\"AutoRcvSTRDays\",\"AutoEmailAlertDaysRcvSTR\", \"AutoEmailAlertDaysDispatchSTR\")) p  inner join tbldefshops s on p.shop_id = s.shop_id  ";
			return new DALReports().GetDataTable(strSql);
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

	public bool UpdateSTRConfiguration(DataTable dtModel, string hoEmailAddress, string DailySTREmailAltertTime, string DailySTRReceiveTime)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " update tblrcmsconfiguration set config_value = '" + hoEmailAddress + "' where config_name = 'HOEmailAddressForAutoSTRAlert' ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblrcmsconfiguration";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = string.Empty;
			text = " update tblrcmsconfiguration set config_value = '" + DailySTREmailAltertTime + "' where config_name = 'DailySTREmailAltertTime' ";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblrcmsconfiguration";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = string.Empty;
			text = " update tblrcmsconfiguration set config_value = '" + DailySTRReceiveTime + "' where config_name = 'DailySTRReceiveTime' ";
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblrcmsconfiguration";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			foreach (DataRow row in dtModel.Rows)
			{
				text = string.Empty;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" update tblshopconfiguration set config_value = '" + row["Email"].ToString(), "' where config_name = 'AutoAlertSTREmailAddress' and shop_id = "), row["shop_id"]), " "));
				string commandText4 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				activityLog = new ActivityLog();
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tblshopconfiguration";
				activityLog.SQL = text;
				activityLog.ShopID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["shop_id"]));
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = string.Empty;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" update tblshopconfiguration set config_value = '" + row["Auto STR Receive Days"].ToString(), "' where config_name = 'AutoRcvSTRDays' and shop_id = "), row["shop_id"]), " "));
				string commandText5 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
				activityLog = new ActivityLog();
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tblshopconfiguration";
				activityLog.SQL = text;
				activityLog.ShopID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["shop_id"]));
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = string.Empty;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" update tblshopconfiguration set config_value = '" + row["Alert Email for Receive Days"].ToString(), "' where config_name = 'AutoEmailAlertDaysRcvSTR' and shop_id = "), row["shop_id"]), " "));
				string commandText6 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
				activityLog = new ActivityLog();
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tblshopconfiguration";
				activityLog.SQL = text;
				activityLog.ShopID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["shop_id"]));
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = string.Empty;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" update tblshopconfiguration set config_value = '" + row["Alert Email for Dispatch Days"].ToString(), "' where config_name = 'AutoEmailAlertDaysDispatchSTR' and shop_id = "), row["shop_id"]), " "));
				string commandText7 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
				activityLog = new ActivityLog();
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tblshopconfiguration";
				activityLog.SQL = text;
				activityLog.ShopID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["shop_id"]));
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool GenerateLog(string msg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			string commandText = "INSERT INTO tblAutoSTRAlertLog ( LogMessage, TimeStamp)  VALUES ( '" + msg.Trim().Replace("'", "''") + "', getdate() ) ";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
		return result;
	}
}
