using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ShopLineItemsDAL
{
	[DebuggerNonUserCode]
	public ShopLineItemsDAL()
	{
	}

	public bool IsValidateForUpdate(ShopAccounts objShopAccount)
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

	public bool Update(long lngShopID, string strLineItemIDs, int intUserID = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				long RecrodAffected = 0L;
				string commandText = "Update tblShopConfiguration Set  Config_Value = '" + strLineItemIDs.Replace("'", "''") + "' where shop_ID ='" + Conversions.ToString(lngShopID) + "' AND  config_name ='Shop_Line_Items' ";
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				commandText = "      Declare @Config_no int      if not exists (select * from tblshopconfiguration where shop_id= " + Conversions.ToString(lngShopID) + " and config_name ='Shop_Line_Items' )     begin      select @config_no = isnull(max(config_no),0)+1 from tblshopconfiguration where shop_id= " + Conversions.ToString(lngShopID) + " \t   Insert into tblShopConfiguration (Config_No, shop_id, config_name, config_value)     VALUES (@Config_no," + Conversions.ToString(lngShopID) + ",'Shop_Line_Items', '" + strLineItemIDs.Replace("'", "''") + "')      End     Else   begin   update tblShopConfiguration set  config_value = '" + strLineItemIDs.Replace("'", "''") + "'   where  shop_id= " + Conversions.ToString(lngShopID) + " and config_name ='Shop_Line_Items'  End ";
				ShopAccounts shopAccounts = new ShopAccounts();
				shopAccounts.ActivityLog.SQLType = "Update";
				shopAccounts.ActivityLog.TableName = "tblShopConfiguration";
				shopAccounts.ActivityLog.SQL = commandText;
				shopAccounts.ActivityLog.ShopID = (int)lngShopID;
				shopAccounts.ActivityLog.UserID = intUserID;
				UtilityDAL.BuildSQLLog(shopAccounts.ActivityLog, sqlTransaction);
				if (RecrodAffected == 0)
				{
					commandText = " Declare @Config_no int  select @config_no = isnull(max(config_no),0)+1 from tblshopconfiguration where shop_id= " + Conversions.ToString(lngShopID) + " Insert into tblShopConfiguration (Config_No, shop_id, config_name, config_value)  VALUES ( @Config_no ," + Conversions.ToString(lngShopID) + ",'Shop_Line_Items', '" + strLineItemIDs.Replace("'", "''") + "') Select Ident_Current('tblShopConfiguration')";
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					commandText = "      Declare @Config_no int      if not exists (select * from tblshopconfiguration where shop_id= " + Conversions.ToString(lngShopID) + " and config_name ='Shop_Line_Items' )     begin      select @config_no = isnull(max(config_no),0)+1 from tblshopconfiguration where shop_id= " + Conversions.ToString(lngShopID) + " \t   Insert into tblShopConfiguration (Config_No, shop_id, config_name, config_value)     VALUES (@Config_no," + Conversions.ToString(lngShopID) + ",'Shop_Line_Items', '" + strLineItemIDs.Replace("'", "''") + "')      End     Else   begin   update tblShopConfiguration set  config_value = '" + strLineItemIDs.Replace("'", "''") + "'   where  shop_id= " + Conversions.ToString(lngShopID) + " and config_name ='Shop_Line_Items'  End ";
					shopAccounts.ActivityLog.SQLType = "Save";
					shopAccounts.ActivityLog.TableName = "tblShopConfiguration";
					shopAccounts.ActivityLog.SQL = commandText;
					shopAccounts.ActivityLog.ShopID = (int)lngShopID;
					shopAccounts.ActivityLog.UserID = intUserID;
					UtilityDAL.BuildSQLLog(shopAccounts.ActivityLog, sqlTransaction);
				}
				shopAccounts.ActivityLog.ShopID = -1;
				shopAccounts.ActivityLog.ScreenTitle = "Shop's Line Items";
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
	}

	public DataTable GetAll(Shop objShop)
	{
		try
		{
			string shopConfigurationValue = ShopDAL.GetShopConfigurationValue(objShop.ShopID, "Shop_Line_Items");
			string selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     Convert(varchar(20),vwAllLineItems.line_item_id) [Line Item ID], vwAllLineItems.product_code [Line Item Code], Convert ( bit, CASE WHEN vwSelectedLineItems.Line_Item_id IS NULL THEN 0 ELSE 1 END ) as [Select], vwAllLineItems.field_name  [Line Item Name]  FROM         (SELECT  line_item_id, product_code, field_name FROM   tblDefLineItems) AS vwAllLineItems LEFT OUTER JOIN                 (SELECT  line_item_id, product_code, field_name FROM   tblDefLineItems AS tblDefLineItems_1    \t\t\t  WHERE  (line_item_id IN (", Interaction.IIf(Information.IsNothing(shopConfigurationValue), "0", shopConfigurationValue)), "))) AS vwSelectedLineItems  "), " ON  vwAllLineItems.line_item_id = vwSelectedLineItems.line_item_id "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GetShopLineItemsList");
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
