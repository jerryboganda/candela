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
public class ShopDeviceConfigDAL
{
	[DebuggerNonUserCode]
	public ShopDeviceConfigDAL()
	{
	}

	public DataTable GetScannerConfig(string strPOSCode)
	{
		DataTable dataTable = new DataTable();
		try
		{
			string selectCommandText = "SELECT CASE WHEN ScannerPort IS NULL THEN 'False' ELSE 'True' END AS [Status], ISNULL(ScannerPort, 0) AS ScannerPort  FROM tblComputerList WHERE POS_Code = '" + strPOSCode + "'";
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetDeviceInfo(string strPOSCode)
	{
		string[] array = new string[4];
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("DeviceType"));
		dataTable.Columns.Add(new DataColumn("PortNo"));
		dataTable.Columns.Add(new DataColumn("IsOPOSEnabled"));
		dataTable.Columns.Add(new DataColumn("Parity"));
		dataTable.Columns.Add(new DataColumn("DeviceName"));
		dataTable.Columns.Add(new DataColumn("IsUSBDrawer"));
		checked
		{
			try
			{
				string strSql = "SELECT ISNULL(portinfo, ''),isnull(ServerName,'') as ServerName,isnull(CCDeviceId,0) as CCDeviceID FROM tblComputerList WHERE POS_Code = '" + strPOSCode + "'";
				DataTable dataTable2 = new DALReports().GetDataTable(strSql);
				string text = default(string);
				if (dataTable2.Rows.Count > 0)
				{
					text = Conversions.ToString(dataTable2.Rows[0][0]);
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable2.Rows[0][1], string.Empty, TextCompare: true))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["DeviceType"] = "ServerName";
						dataRow["PortNo"] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][1]);
						dataRow["IsOPOSEnabled"] = false;
						dataTable.Rows.Add(dataRow);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable2.Rows[0][2], 0, TextCompare: true))
					{
						DataRow dataRow2 = dataTable.NewRow();
						dataRow2["DeviceType"] = "CCDeviceID";
						dataRow2["PortNo"] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[0][2]);
						dataRow2["IsOPOSEnabled"] = false;
						dataTable.Rows.Add(dataRow2);
					}
				}
				array = text.Split(',');
				int num = array.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num2], "", TextCompare: true) != 0)
					{
						int num5 = 0;
						int num6;
						do
						{
							DataRow dataRow3 = dataTable.NewRow();
							string[] array2 = array[num2].Split('/');
							if (array2[num5].Length >= 2)
							{
								dataRow3["DeviceType"] = array2[num5].Substring(0, array2[num5].IndexOf("-"));
								dataRow3["PortNo"] = array2[num5].Substring(array2[num5].IndexOf("-") + 1);
							}
							else
							{
								dataRow3["DeviceType"] = "";
								dataRow3["PortNo"] = "";
							}
							string[] array3 = array2[1].Substring(array2[1].IndexOf("/") + 1).Split('/');
							dataRow3["IsOPOSEnabled"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array3[0], "Y", TextCompare: true) == 0, true, false));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow3["DeviceType"], "Drawer", TextCompare: true))
							{
								if (array3.Length > 1)
								{
									dataRow3["IsUSBDrawer"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array3[1], "Y", TextCompare: true) == 0, true, false));
								}
								else
								{
									dataRow3["IsUSBDrawer"] = false;
								}
								dataRow3["Parity"] = "";
								dataRow3["DeviceName"] = "";
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow3["DeviceType"], "Display", TextCompare: true))
							{
								if (array2[1].Split('/').Length > 2)
								{
									dataRow3["Parity"] = array2[1].Split('/')[2].ToString();
								}
								else
								{
									dataRow3["Parity"] = "";
								}
								if (array2[1].Split('/').Length > 3)
								{
									dataRow3["DeviceName"] = array2[1].Split('/')[3].ToString();
								}
								else
								{
									dataRow3["DeviceName"] = "";
								}
							}
							dataTable.Rows.Add(dataRow3);
							num5++;
							num6 = num5;
							num4 = 1;
						}
						while (num6 <= num4);
					}
					num2++;
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool Update(RegisterNewClient objRegisterNewClient)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = "UPDATE tblComputerList SET  PortInfo = '" + objRegisterNewClient.PortInfo + "',CCMachineName=" + Conversions.ToString(objRegisterNewClient.IntegratedBank) + ", ServerName='" + objRegisterNewClient.ServerName + "',CCdeviceID=" + Conversions.ToString(objRegisterNewClient.CCDeviceID) + "  WHERE computer_id = " + Conversions.ToString(objRegisterNewClient.ComputerID);
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
				string[] array = objRegisterNewClient.PortInfo.Split(',');
				int num = array.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num2].Split('/')[0].Split('-')[0], "Display", TextCompare: true) == 0)
					{
						UpdateConfigValues(sqlTransaction, "IsCustomerDisplay", "True");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num2].Split('/')[0].Split('-')[0], "CashDrawer", TextCompare: true) == 0)
					{
						UpdateConfigValues(sqlTransaction, "IsEnableCashDrawer", "True");
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num2].Split('/')[0].Split('-')[0], "Scanner", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[num2].Split('/')[0].Split('-')[0], "CCMachine", TextCompare: true) == 0)
					{
						UpdateConfigValues(sqlTransaction, "IsEnableCreditCardMachine", "True");
					}
					num2++;
				}
				objRegisterNewClient.ActivityLog.SQLType = "UPDATE";
				objRegisterNewClient.ActivityLog.TableName = "tblComputerList";
				objRegisterNewClient.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objRegisterNewClient.ActivityLog, sqlTransaction);
				objRegisterNewClient.ActivityLog.FormAction = "Update";
				objRegisterNewClient.ActivityLog.LogRef = objRegisterNewClient.POSCode;
				objRegisterNewClient.ActivityLog.RefType = "POS Code";
				UtilityDAL.BuildActivityLog(objRegisterNewClient.ActivityLog, sqlTransaction);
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

	public bool UpdateConfigValues(SqlTransaction trans, string strKey, string strValue)
	{
		try
		{
			string text = "UPDATE tblRCMSConfiguration SET  config_value = '" + strValue + "' WHERE config_name = '" + strKey + "'";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblRCMSConfiguration";
			activityLog.SQL = text;
			activityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(activityLog, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool UpdatePath(string path, int ShopId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblShopConfiguration SET  config_value= '" + path + "' WHERE config_name='weighing_scale_path' and shop_id = " + Conversions.ToString(ShopId) + "";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblShopConfiguration";
			activityLog.SQL = text;
			activityLog.UserID = global::Utility.Utility.gobjUserID;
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

	public string getPath(int ShopId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = "select config_value from tblShopConfiguration where shop_id=" + Conversions.ToString(ShopId) + " AND config_name = 'weighing_scale_path'";
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			return dataRow[0].ToString();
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

	public string getvalidation(int ShopId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = "if exists(select * from tblShopConfiguration where shop_id=" + Conversions.ToString(ShopId) + " AND config_name = 'weighing_scale_path')begin select 'yes' end else begin select 'no' end";
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			return dataRow[0].ToString();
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

	public DataRow GetIntegratedMachine(string strPOSCode)
	{
		try
		{
			string empty = string.Empty;
			empty = "select isnull(CCMachineName,0) as CCmachineName from tblcomputerlist where POS_code='" + strPOSCode + "'";
			return new DALReports().ReturnDataRow(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataRow GetIntegratedMachineName(string strPOSCode)
	{
		try
		{
			string empty = string.Empty;
			empty = "select field_name as CCmachineName from tblcomputerlist inner join tbldefcreditcards on isnull(CCMachineName,0)=credit_card_id where pos_code='" + strPOSCode + "'";
			return new DALReports().ReturnDataRow(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
