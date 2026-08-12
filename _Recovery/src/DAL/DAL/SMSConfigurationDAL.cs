using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SMSConfigurationDAL
{
	[DebuggerNonUserCode]
	public SMSConfigurationDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     SMSConfig_id [SMSConfig_id], SMS_Code [SMS Code], Screen_Name [Screen Name], Mode [Mode], SMS_Recipient [SMS Recipient],  Send_SMS [Send SMS], IsBranded [Is Branded] , SMS [SMS],SMS [CopySMS],'Default SMS' as [Default SMS], '' as [Message Length] , PhoneNumber [Phone Number]   FROM         tblSMSConfiguration  ORDER BY SMS_Code   ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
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

	public bool Update(SMSConfiguration objSMSConfiguration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE TblSMSConfiguration SET  Send_SMS = N'" + Conversions.ToString(objSMSConfiguration.SendSMS) + "',  SMS = '" + objSMSConfiguration.SMS.Trim().Replace("'", "''") + "' ,  PhoneNumber = '" + objSMSConfiguration.PhoneNumber.Trim().Replace("'", "''") + "'   WHERE SMSConfig_id = " + Conversions.ToString(objSMSConfiguration.SMSConfig_id);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objSMSConfiguration.ActivityLog.SQLType = "UPDATE";
			objSMSConfiguration.ActivityLog.TableName = "tblSMSConfiguration";
			objSMSConfiguration.ActivityLog.SQL = text;
			objSMSConfiguration.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSMSConfiguration.ActivityLog, sqlTransaction);
			objSMSConfiguration.ActivityLog.FormAction = "Update";
			objSMSConfiguration.ActivityLog.LogRef = Conversions.ToString(objSMSConfiguration.SMSConfig_id);
			objSMSConfiguration.ActivityLog.RefType = "SMSConfig ID";
			UtilityDAL.BuildActivityLog(objSMSConfiguration.ActivityLog, sqlTransaction);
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

	public void SendSMS(string StrCode, string StrParameters, int SupplierID = 0, string ShopID = "", string CustomerNo = "", string ScreenName = "", string phnNum = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("SendSMS").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
			{
				return;
			}
			string[] array = StrCode.Split(';');
			DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSMSConfigurationList.ToString()];
			DataTable dataTable2 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString()];
			DataTable dataTable3 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()];
			dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["SMS Code"] };
			dataTable3.PrimaryKey = new DataColumn[1] { dataTable3.Columns["Supplier ID"] };
			string[] array2 = array;
			string[] array3 = default(string[]);
			foreach (string key in array2)
			{
				DataRow dataRow = dataTable.Rows.Find(key);
				if (dataRow == null)
				{
					continue;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["SMS Recipient"].ToString(), "Head Office", TextCompare: true) == 0)
				{
					array3 = dataRow["Phone Number"].ToString().Split(';');
				}
				else if (dataRow["SMS Recipient"].ToString().Contains("Customer"))
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ScreenName, "", TextCompare: true) != 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(phnNum, "", TextCompare: true) != 0)
						{
							array3 = phnNum.Split('\0');
						}
					}
					else
					{
						string[] array4 = CustomerNo.Split('-');
						string text = array4[0] + "-" + array4[1];
						DataRow[] array5 = dataTable2.Select("[Customer No] like '" + text + "%'");
						try
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array5[0]["Phone Mobile"].ToString().Trim(), "", TextCompare: true) != 0)
							{
								array3 = array5[0]["Phone Mobile"].ToString().Split(';');
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
					}
				}
				else
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["SMS Recipient"].ToString(), "Supplier", TextCompare: true) != 0)
					{
						continue;
					}
					DataRow dataRow2 = dataTable3.Rows.Find(SupplierID);
					try
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow2["Mobile"].ToString().Trim(), "", TextCompare: true) != 0)
						{
							array3 = dataRow2["Mobile"].ToString().Split(';');
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				if (array3.Length <= 0)
				{
					continue;
				}
				string text2 = "";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["SMS"].ToString(), "", TextCompare: true) == 0)
				{
					continue;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["SMS Code"].ToString(), "SMS-SR-020", TextCompare: true) == 0)
				{
					string[] array6 = Regex.Split(dataRow["SMS"].ToString(), "\\?\\ ");
					string[] array7 = array6;
					foreach (string text3 in array7)
					{
						text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToString(), "", TextCompare: true) != 0) ? (text2 + "\r\n" + text3 + "?") : (text2 + text3 + "?"));
					}
					text2 = text2.Replace("??", "?");
					string[] array8 = StrParameters.Split(';');
					string[] array9 = array8;
					foreach (string expression in array9)
					{
						string[] array10 = Strings.Split(expression, "=", 2, CompareMethod.Text);
						if (text2.Contains(array10[0]))
						{
							text2 = text2.Replace(array10[0].Trim(), array10[1]);
						}
					}
					text2 = text2.Replace(",", ",\r\n");
				}
				else
				{
					text2 = dataRow["SMS"].ToString();
					string[] array11 = StrParameters.Split(';');
					string[] array12 = array11;
					foreach (string expression2 in array12)
					{
						string[] array13 = Strings.Split(expression2, "=", 2, CompareMethod.Text);
						if (text2.Contains(array13[0]))
						{
							text2 = text2.Replace(array13[0].Trim(), array13[1]);
						}
					}
				}
				string[] array14 = array3;
				string text5;
				foreach (string text4 in array14)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.ToString().Trim(), "", TextCompare: true) == 0)
					{
						continue;
					}
					SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
					sqlConnection.Open();
					SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
					try
					{
						text5 = " insert into tblsmsLog  (sms_number , sms_text , send_status  )  values ( N'" + text4 + "' , N'" + text2 + "' , N'false'  ) ";
						string commandText = text5;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
						sqlTransaction.Commit();
					}
					catch (SqlException ex5)
					{
						ProjectData.SetProjectError(ex5);
						SqlException ex6 = ex5;
						sqlTransaction.Rollback();
						throw ex6;
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						sqlTransaction.Rollback();
						throw ex8;
					}
					finally
					{
						sqlConnection.Close();
					}
				}
				text5 = null;
				array3 = null;
			}
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			ProjectData.ClearProjectError();
		}
		finally
		{
		}
	}

	public string getDefaultSMS(int SMSConfigId)
	{
		try
		{
			string selectCommandText = "select defaultsms as DefaultSMS from tblsmsconfiguration where smsconfig_id = " + Conversions.ToString(SMSConfigId);
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return Conversions.ToString(dataTable.Rows[0][0]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
