using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ShopAccountsDAL
{
	[DebuggerNonUserCode]
	public ShopAccountsDAL()
	{
	}

	public bool IsValidateForUpdate(ShopAccounts objShopAccount)
	{
		try
		{
			string text = "0";
			foreach (ShopAccounts shopAccount in objShopAccount.ShopAccountList)
			{
				text = text + "," + Conversions.ToString(shopAccount.AccountHead.AccountID);
			}
			string commandText = "SELECT DISTINCT tblAccountTransactions.shop_id AS [Shop ID], tblAccountTransactions.account_id AS [Account ID],  tblDefAccountHeads.field_name AS [Account Name]  FROM         tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  WHERE Shop_ID = '" + Conversions.ToString(objShopAccount.Shop.ShopID) + "' AND tblAccountTransactions.account_ID IN  (SELECT Account_id from tblDefAccountHeads where account_id  not IN (" + text + "))";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				string text2 = string.Empty;
				while (sqlDataReader.Read())
				{
					text2 = text2 + "[" + sqlDataReader["Account Name"].ToString() + "] ";
				}
				throw new Exception("Transactions exist against the following unselected account(s):  \r\n \r\n" + text2);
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

	public bool Update(ShopAccounts objShopAccount)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "0";
			foreach (ShopAccounts shopAccount in objShopAccount.ShopAccountList)
			{
				text = text + "," + Conversions.ToString(shopAccount.ShopBABID);
			}
			string text2 = "Delete from tblAccountShopBAB where shop_ID ='" + Conversions.ToString(objShopAccount.Shop.ShopID) + "' AND  Account_Shop_BAB_ID NOT IN (" + text + ") ";
			string commandText = text2;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objShopAccount.ActivityLog.SQLType = "DELETE";
			objShopAccount.ActivityLog.TableName = "tblAccountShopBAB";
			objShopAccount.ActivityLog.SQL = text2;
			objShopAccount.ActivityLog.ShopID = objShopAccount.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopAccount.ActivityLog, sqlTransaction);
			foreach (ShopAccounts shopAccount2 in objShopAccount.ShopAccountList)
			{
				if (shopAccount2.ShopBABID > 0)
				{
					text2 = "Update tblAccountShopBAB Set  Comments = '" + shopAccount2.Comments.Trim().Replace("'", "''") + "' , EditedBy= " + Conversions.ToString(shopAccount2.EditedBy) + ",  EditedDate= GetDate() ,InActive = '" + Conversions.ToString(shopAccount2.InActive) + "'  WHERE Account_Shop_BAB_ID ='" + Conversions.ToString(shopAccount2.ShopBABID) + "'";
					string commandText2 = text2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					objShopAccount.ActivityLog.SQLType = "UPDATE";
					objShopAccount.ActivityLog.TableName = "tblAccountShopBAB";
					objShopAccount.ActivityLog.SQL = text2;
					objShopAccount.ActivityLog.ShopID = shopAccount2.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopAccount.ActivityLog, sqlTransaction);
				}
				else
				{
					text2 = "INSERT INTO tblAccountShopBAB (shop_id, account_id, comments, budget, Account_Balance, EnteredBy, EnteredDate  )  VALUES ('" + Conversions.ToString(shopAccount2.Shop.ShopID) + "','" + Conversions.ToString(shopAccount2.AccountHead.AccountID) + "','" + shopAccount2.Comments.Trim().Replace("'", "''") + "',0, 0," + Conversions.ToString(shopAccount2.EnteredBy) + ", GetDate())Select Ident_Current('tblAccountShopBAB')";
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null));
					text2 = "INSERT INTO tblAccountShopBAB (account_shop_BAB_id,shop_id, account_id, comments, budget, Account_Balance, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(num) + ",'" + Conversions.ToString(shopAccount2.Shop.ShopID) + "','" + Conversions.ToString(shopAccount2.AccountHead.AccountID) + "','" + shopAccount2.Comments.Trim().Replace("'", "''") + "',0, 0," + Conversions.ToString(shopAccount2.EnteredBy) + ", GetDate())";
					objShopAccount.ActivityLog.SQLType = "INSERT";
					objShopAccount.ActivityLog.TableName = "tblAccountShopBAB";
					objShopAccount.ActivityLog.SQL = text2;
					objShopAccount.ActivityLog.ShopID = shopAccount2.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopAccount.ActivityLog, sqlTransaction);
				}
			}
			objShopAccount.ActivityLog.FormAction = "Update";
			objShopAccount.ActivityLog.LogRef = "";
			objShopAccount.ActivityLog.RefType = "";
			UtilityDAL.BuildActivityLog(objShopAccount.ActivityLog, sqlTransaction);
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

	public DataTable GetAll(Shop objShop)
	{
		try
		{
			string selectCommandText = "SELECT     tblAccountShopBAB.account_shop_BAB_id AS [Account Shop BAB ID], tblAccountShopBAB.shop_id AS [Shop ID], tblDefAccountHeads.account_id, Convert ( bit, Case When tblAccountShopBAB.account_id Is NULL then 0 Else 1 End ) as [Select], tblDefAccountHeads.field_name [Account Name] ,  tblAccountShopBAB.Comments, Convert ( bit, Case When tblAccountShopBAB.InActive Is NULL or InActive = 0 then 0 Else 1 End ) as [Inactive], Convert ( bit, CASE When tblDefAccountHeads.ReadOnly='ReadOnly' Then 1 Else 0 END) as [Is ReadOnly],   EnteredUser.user_name AS [Entered By],tblAccountShopBAB.EnteredDate,EditedUser.user_name AS [Edited By],tblAccountShopBAB.EditedDate  FROM      (Select * from    tblAccountShopBAB WHERE Shop_id = " + Conversions.ToString(objShop.ShopID) + ") as tblAccountShopBAB RIGHT OUTER JOIN tblDefAccountHeads ON tblAccountShopBAB.account_id = tblDefAccountHeads.account_id    LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblAccountShopBAB.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblAccountShopBAB.editedby  ORDER BY [Account Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GetShopAccountList");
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
