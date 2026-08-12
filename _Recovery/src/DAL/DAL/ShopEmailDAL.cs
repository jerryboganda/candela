using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ShopEmailDAL
{
	[DebuggerNonUserCode]
	public ShopEmailDAL()
	{
	}

	public DataTable GetAll(int ShopID)
	{
		try
		{
			string selectCommandText = "select * from tblshopconfiguration where config_name in ('Pop3Server','EMailFromAddress','MailServerUser','MailServerPassword','MailServerSSL') and shop_id=" + Conversions.ToString(ShopID);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GetShopEmailConfiguration");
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

	public bool Update(ShopEmail objShopEmail, string CallingForm, int intUserID = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblShopConfiguration Set  Config_Value = '" + objShopEmail.MailServer + "' where shop_ID ='" + Conversions.ToString(objShopEmail.Shop.ShopID) + "' AND  config_name ='Pop3Server' ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			ShopAccounts shopAccounts = new ShopAccounts();
			shopAccounts.ActivityLog.SQLType = "Update";
			shopAccounts.ActivityLog.TableName = "tblShopConfiguration";
			shopAccounts.ActivityLog.SQL = text;
			shopAccounts.ActivityLog.ShopID = objShopEmail.Shop.ShopID;
			UtilityDAL.BuildSQLLog(shopAccounts.ActivityLog, sqlTransaction);
			text = "Update tblShopConfiguration Set  Config_Value = '" + objShopEmail.EmailAddress + "' where shop_ID ='" + Conversions.ToString(objShopEmail.Shop.ShopID) + "' AND  config_name ='EMailFromAddress' ";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			shopAccounts = new ShopAccounts();
			shopAccounts.ActivityLog.SQLType = "Update";
			shopAccounts.ActivityLog.TableName = "tblShopConfiguration";
			shopAccounts.ActivityLog.SQL = text;
			shopAccounts.ActivityLog.ShopID = objShopEmail.Shop.ShopID;
			UtilityDAL.BuildSQLLog(shopAccounts.ActivityLog, sqlTransaction);
			text = "Update tblShopConfiguration Set  Config_Value = '" + objShopEmail.UserName + "' where shop_ID ='" + Conversions.ToString(objShopEmail.Shop.ShopID) + "' AND  config_name ='MailServerUser' ";
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			shopAccounts = new ShopAccounts();
			shopAccounts.ActivityLog.SQLType = "Update";
			shopAccounts.ActivityLog.TableName = "tblShopConfiguration";
			shopAccounts.ActivityLog.SQL = text;
			shopAccounts.ActivityLog.ShopID = objShopEmail.Shop.ShopID;
			UtilityDAL.BuildSQLLog(shopAccounts.ActivityLog, sqlTransaction);
			text = "Update tblShopConfiguration Set  Config_Value = '" + objShopEmail.Password + "' where shop_ID ='" + Conversions.ToString(objShopEmail.Shop.ShopID) + "' AND  config_name ='MailServerPassword' ";
			string commandText4 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
			shopAccounts = new ShopAccounts();
			shopAccounts.ActivityLog.SQLType = "Update";
			shopAccounts.ActivityLog.TableName = "tblShopConfiguration";
			shopAccounts.ActivityLog.SQL = text;
			shopAccounts.ActivityLog.ShopID = objShopEmail.Shop.ShopID;
			UtilityDAL.BuildSQLLog(shopAccounts.ActivityLog, sqlTransaction);
			text = "Update tblShopConfiguration Set  Config_Value = '" + Conversions.ToString(objShopEmail.EnableSSL) + "' where shop_ID ='" + Conversions.ToString(objShopEmail.Shop.ShopID) + "' AND  config_name ='MailServerSSL' ";
			string commandText5 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
			shopAccounts = new ShopAccounts();
			shopAccounts.ActivityLog.SQLType = "Update";
			shopAccounts.ActivityLog.TableName = "tblShopConfiguration";
			shopAccounts.ActivityLog.SQL = text;
			shopAccounts.ActivityLog.ShopID = objShopEmail.Shop.ShopID;
			UtilityDAL.BuildSQLLog(shopAccounts.ActivityLog, sqlTransaction);
			shopAccounts.ActivityLog.ShopID = -1;
			shopAccounts.ActivityLog.ScreenTitle = "Shop Email Server";
			shopAccounts.ActivityLog.LogGroup = "Configuration";
			shopAccounts.ActivityLog.UserID = intUserID;
			shopAccounts.ActivityLog.FormAction = "Update";
			shopAccounts.ActivityLog.LogRef = "";
			shopAccounts.ActivityLog.RefType = "";
			UtilityDAL.BuildActivityLog(shopAccounts.ActivityLog, sqlTransaction);
			shopAccounts = null;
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

	public DataTable GetAllShopMisc(int ShopID)
	{
		try
		{
			string selectCommandText = "select * from tblshopconfiguration where config_name in ('Pop3Server','EMailFromAddress','MailServerUser','MailServerPassword','MailServerSSL','Shop_IP_Address', 'Shop_Window_UserName','Shop_SQLInst_Name','Shop_Candela_Path','Shop_Windows_Password','OneLoadUserName','OneLoadPassword', 'AssemblyConsumptionLevel', 'RetailTourism',  'IsMandatoryRetailTourRestriction' , 'ShopBasedNegativeInventorySTR', 'ShopBasedNegativeInventory','FBRPOSServiceFeeItem','Merchant_Store_Id', 'AllowTab_AtShop')  and shop_id=" + Conversions.ToString(ShopID);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public int GetAlreadyAssignedTab(int ShopID)
	{
		int result = default(int);
		try
		{
			string strSql = "Select isnull(sum(convert(int,config_value)),0) from tblshopconfiguration where config_name = 'AllowTab_AtShop' and shop_id <> " + Conversions.ToString(ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				result = Conversions.ToInteger(dataRow[0]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool UpdateMisc(ShopMisc objShopMisc, string CallingForm, int intUserID = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.MailServer + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='Pop3Server' ";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.EmailAddress + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='EMailFromAddress' ";
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.UserName + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='MailServerUser' ";
				string commandText3 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.Password + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='MailServerPassword' ";
				string commandText4 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.ShopWindowPass + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='Shop_Windows_Password' ";
				string commandText5 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + Conversions.ToString(objShopMisc.EnableSSL) + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='MailServerSSL' ";
				string commandText6 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.ShopIP + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='Shop_IP_Address' ";
				string commandText7 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.Merchantshop + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='Merchant_Store_Id'";
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				string commandText8 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.ShopWindowusername + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='Shop_Window_UserName' ";
				string commandText9 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.ShopSqlinstancename + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='Shop_SQLInst_Name' ";
				string commandText10 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.ShopCAndelaPath + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='Shop_Candela_Path' ";
				string commandText11 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.ShopWindowPass + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='Shop_Windows_Password' ";
				string commandText12 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText12, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = " update tblShopConfiguration set config_value = '" + objShopMisc.PrescriptionPath + "' Where Shop_ID =  " + Conversions.ToString(objShopMisc.Shop.ShopID) + " and  Config_Name = 'InvoicePrescriptionPath'";
				string commandText13 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText13, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				int num = objShopMisc.Shop.ShopConfigurationItems.Count - 1;
				int num2 = num;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationName, "EnableFBRIntegration", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationName, "FBRPOSServiceFeeItem", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationName, "AllowTab_AtShop", TextCompare: true) == 0))
					{
						text = "  Declare @Config_no int    if not exists (select * from tblshopconfiguration where shop_id=" + Conversions.ToString(objShopMisc.Shop.ShopID) + " and config_name ='" + objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationName + "')     begin      select @config_no = isnull(max(config_no),0)+1 from tblshopconfiguration where shop_id= " + Conversions.ToString(objShopMisc.Shop.ShopID) + "  \t   Insert into tblShopConfiguration (Config_No, shop_id, config_name, config_value)     VALUES (@Config_no," + Conversions.ToString(objShopMisc.Shop.ShopID) + ",'" + objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationName + "', '" + objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationValue + "')     End     Else   begin   update tblShopConfiguration set  config_value = '" + objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationValue + "'   where  shop_id= " + Conversions.ToString(objShopMisc.Shop.ShopID) + " and config_name ='" + objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationName + "'  End ";
						string commandText14 = text;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText14, null, ref RecrodAffected);
						objShopMisc.ActivityLog.SQLType = "Update";
						objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
						objShopMisc.ActivityLog.SQL = text;
						objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
						UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
					}
					else
					{
						text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationValue + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name = '" + objShopMisc.Shop.ShopConfigurationItems[num3].ShopConfigurationName + "'";
						string commandText15 = text;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText15, null, ref RecrodAffected);
						objShopMisc.ActivityLog.SQLType = "Update";
						objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
						objShopMisc.ActivityLog.SQL = text;
						objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
						UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
					}
					num3++;
				}
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.OneLoadUserName + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='OneLoadUserName' ";
				string commandText16 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText16, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				text = "Update tblShopConfiguration Set  Config_Value = '" + objShopMisc.OneLoadPass + "' where shop_ID ='" + Conversions.ToString(objShopMisc.Shop.ShopID) + "' AND  config_name ='OneLoadPassword' ";
				string commandText17 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText17, null, ref RecrodAffected);
				objShopMisc.ActivityLog.SQLType = "Update";
				objShopMisc.ActivityLog.TableName = "tblShopConfiguration";
				objShopMisc.ActivityLog.SQL = text;
				objShopMisc.ActivityLog.ShopID = objShopMisc.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopMisc.ActivityLog, sqlTransaction);
				objShopMisc.Shop.ActivityLog.UserID = intUserID;
				new ShopDAL().UpdateLineItemBasedNegativeInventoryStatus(sqlTransaction, objShopMisc.Shop);
				objShopMisc.ActivityLog.ShopID = -1;
				objShopMisc.ActivityLog.ScreenTitle = "Shop Configuration > Misc";
				objShopMisc.ActivityLog.LogGroup = "Configuration";
				objShopMisc.ActivityLog.UserID = intUserID;
				objShopMisc.ActivityLog.FormAction = "Update";
				objShopMisc.ActivityLog.LogRef = "";
				objShopMisc.ActivityLog.RefType = "";
				UtilityDAL.BuildActivityLog(objShopMisc.ActivityLog, sqlTransaction);
				objShopMisc = null;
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
}
