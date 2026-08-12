using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopCreditCardDAL
{
	private bool DatalogEntery;

	public ShopCreditCardDAL()
	{
		DatalogEntery = false;
		try
		{
			DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidateForUpdate(ShopCreditCards objShopCreditCard)
	{
		try
		{
			string text = "0";
			foreach (ShopCreditCards shopCreditCard in objShopCreditCard.ShopCreditCardList)
			{
				text = text + "," + Conversions.ToString(shopCreditCard.CreditCard.CreditCardID);
			}
			string commandText = "SELECT DISTINCT tblShopOrderAlteration.shop_id AS [Shop ID], tblShopOrderAlteration.Credit_Card_id_forAdvance AS [Credit Card ID],  tblDefCreditCards.field_name AS [Credit Card Name]   FROM         tblShopOrderAlteration INNER JOIN tblDefCreditCards ON tblShopOrderAlteration.Credit_Card_id_forAdvance = tblDefCreditCards.Credit_Card_ID   WHERE Shop_ID = '" + Conversions.ToString(objShopCreditCard.Shop.ShopID) + "' AND tblShopOrderAlteration.Credit_Card_id_forAdvance  IN  (SELECT Credit_Card_ID from tblDefCreditCards where Credit_Card_ID not IN  (" + text + "))";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT DISTINCT tblShopOrderAlteration.shop_id AS [Shop ID], tblShopOrderAlteration.Credit_Card_id_forBalance AS [Credit Card ID],  tblDefCreditCards.field_name AS [Credit Card Name]   FROM         tblShopOrderAlteration INNER JOIN tblDefCreditCards ON tblShopOrderAlteration.Credit_Card_id_forBalance = tblDefCreditCards.Credit_Card_ID   WHERE Shop_ID = '" + Conversions.ToString(objShopCreditCard.Shop.ShopID) + "' AND tblShopOrderAlteration.Credit_Card_id_forBalance  IN  (SELECT Credit_Card_ID from tblDefCreditCards where Credit_Card_ID not IN  (" + text + "))";
				using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
				{
					if (sqlDataReader2.HasRows)
					{
						string text2 = string.Empty;
						while (sqlDataReader2.Read())
						{
							text2 = text2 + "[" + sqlDataReader2["Account Name"].ToString() + "] ";
						}
						throw new Exception("Transaction exist against some not selected Credit Cards:  \r\n" + text2);
					}
				}
				return true;
			}
			string text3 = string.Empty;
			while (sqlDataReader.Read())
			{
				text3 = text3 + "[" + sqlDataReader["Account Name"].ToString() + "] ";
			}
			throw new Exception("Transaction exist against some not selected Credit Cards:  \r\n" + text3);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Update(ShopCreditCards objShopCreditCard)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "0";
			foreach (ShopCreditCards shopCreditCard in objShopCreditCard.ShopCreditCardList)
			{
				text = text + "," + Conversions.ToString(shopCreditCard.ShopCreditCardID);
			}
			string text2 = "Delete from tblDefShopCreditCards where shop_ID ='" + Conversions.ToString(objShopCreditCard.Shop.ShopID) + "' AND  shop_credit_card_id NOT IN (" + text + ") ";
			string commandText = text2;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objShopCreditCard.ActivityLog.SQLType = "DELETE";
			objShopCreditCard.ActivityLog.TableName = "tblDefShopCreditCards";
			objShopCreditCard.ActivityLog.SQL = text2;
			objShopCreditCard.ActivityLog.ShopID = objShopCreditCard.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopCreditCard.ActivityLog, sqlTransaction);
			objShopCreditCard.ActivityLog.SQLType = "DELETE";
			objShopCreditCard.ActivityLog.TableName = "tblDefShopCreditCards";
			objShopCreditCard.ActivityLog.SQL = text2;
			objShopCreditCard.ActivityLog.ShopID = objShopCreditCard.Shop.ShopID;
			foreach (ShopCreditCards shopCreditCard2 in objShopCreditCard.ShopCreditCardList)
			{
				if (shopCreditCard2.ShopCreditCardID > 0)
				{
					text2 = "Update tblDefShopCreditCards Set  Comments = '" + shopCreditCard2.Comments.Trim().Replace("'", "''") + "',  Credit_Card_Commission  = '" + Conversions.ToString(shopCreditCard2.ShopCreditCardCommission) + "' , GL_CreditCard_Acc_Id =" + Conversions.ToString(shopCreditCard2.GLID) + " , EditedBy= " + Conversions.ToString(shopCreditCard2.EditedBy) + ",  DiscountMaxLimit= " + Conversions.ToString(shopCreditCard2.DiscountMaxLimit) + ",  DiscountPercentage= " + Conversions.ToString(shopCreditCard2.DiscountPercentage) + ",  EditedDate= GetDate()  WHERE shop_credit_card_id ='" + Conversions.ToString(shopCreditCard2.ShopCreditCardID) + "'and shop_id = " + Conversions.ToString(shopCreditCard2.Shop.ShopID);
					string commandText2 = text2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					objShopCreditCard.ActivityLog.SQLType = "UPDATE";
					objShopCreditCard.ActivityLog.TableName = "tblDefShopCreditCards";
					objShopCreditCard.ActivityLog.SQL = text2;
					objShopCreditCard.ActivityLog.ShopID = shopCreditCard2.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopCreditCard.ActivityLog, sqlTransaction);
					objShopCreditCard.ActivityLog.SQLType = "UPDATE";
					objShopCreditCard.ActivityLog.TableName = "tblDefShopCreditCards";
					objShopCreditCard.ActivityLog.SQL = text2;
					objShopCreditCard.ActivityLog.ShopID = shopCreditCard2.Shop.ShopID;
				}
				else
				{
					text2 = "INSERT INTO tblDefShopCreditCards (shop_id, Credit_card_id, comments, Credit_Card_Commission,GL_CreditCard_Acc_Id , EnteredBy, EnteredDate, DiscountMaxLimit, DiscountPercentage )  VALUES ('" + Conversions.ToString(shopCreditCard2.Shop.ShopID) + "','" + Conversions.ToString(shopCreditCard2.CreditCard.CreditCardID) + "','" + shopCreditCard2.Comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(shopCreditCard2.ShopCreditCardCommission) + "'," + Conversions.ToString(shopCreditCard2.GLID) + ", " + Conversions.ToString(shopCreditCard2.EnteredBy) + ", GetDate(), " + Conversions.ToString(shopCreditCard2.DiscountMaxLimit) + ", " + Conversions.ToString(shopCreditCard2.DiscountPercentage) + ")  Select Ident_Current('tblDefShopCreditCards') ";
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null));
					text2 = "INSERT INTO tblDefShopCreditCards (shop_credit_card_id,shop_id, Credit_card_id, comments, Credit_Card_Commission,GL_CreditCard_Acc_Id, EnteredBy, EnteredDate , DiscountMaxLimit, DiscountPercentage)  VALUES (" + Conversions.ToString(num) + ",'" + Conversions.ToString(shopCreditCard2.Shop.ShopID) + "','" + Conversions.ToString(shopCreditCard2.CreditCard.CreditCardID) + "','" + shopCreditCard2.Comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(shopCreditCard2.ShopCreditCardCommission) + "'," + Conversions.ToString(shopCreditCard2.GLID) + ", " + Conversions.ToString(shopCreditCard2.EnteredBy) + ", GetDate(), " + Conversions.ToString(shopCreditCard2.DiscountMaxLimit) + ", " + Conversions.ToString(shopCreditCard2.DiscountPercentage) + ") ";
					objShopCreditCard.ActivityLog.SQLType = "INSERT";
					objShopCreditCard.ActivityLog.TableName = "tblDefShopCreditCards";
					objShopCreditCard.ActivityLog.SQL = text2;
					objShopCreditCard.ActivityLog.ShopID = shopCreditCard2.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopCreditCard.ActivityLog, sqlTransaction);
					objShopCreditCard.ActivityLog.SQLType = "INSERT";
					objShopCreditCard.ActivityLog.TableName = "tblDefShopCreditCards";
					objShopCreditCard.ActivityLog.SQL = text2;
					objShopCreditCard.ActivityLog.ShopID = shopCreditCard2.Shop.ShopID;
				}
			}
			objShopCreditCard.ActivityLog.FormAction = "Update";
			objShopCreditCard.ActivityLog.LogRef = "";
			objShopCreditCard.ActivityLog.RefType = "";
			UtilityDAL.BuildActivityLog(objShopCreditCard.ActivityLog, sqlTransaction);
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
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) != 0) ? ("SELECT TOP (100) PERCENT tblDefShopCreditCards.shop_credit_card_id AS [Shop Credit Card ID], tblDefShopCreditCards.shop_id AS [Shop ID], dbo.tblDefCreditCards.credit_card_id AS [Credit Card ID], CONVERT(bit, CASE WHEN tblDefShopCreditCards.Credit_Card_id IS NULL THEN 0 ELSE 1 END) AS [Select], dbo.tblDefCreditCards.field_name AS [Credit Card], tblDefShopCreditCards.credit_card_commission AS [Commission %], tblDefShopCreditCards.comments AS Comments, CONVERT(bit, CASE WHEN tblDefCreditCards.ReadOnly = 'ReadOnly' THEN 1 ELSE 0 END) AS [Is ReadOnly] , (isnull(tblDefShopCreditCards.DiscountPercentage,0)) as [Discount Percentage],(isnull(tblDefShopCreditCards.DiscountMaxLimit,0)) as [Discount Max Limit], tblDefShopCreditCards.GL_CreditCard_Acc_Id AS GL_CreditCard_Acc_Id, dbo.tblGlCOAMainSubSubDetail.detail_code AS GL_CreditCard_Acc_Code, dbo.tblGlCOAMainSubSubDetail.detail_title AS GL_CreditCard_Acc_Title, EnteredUser.user_name AS [Entered By], tblDefShopCreditCards.EnteredDate, EditedUser.user_name AS [Edited By], tblDefShopCreditCards.EditedDate FROM (SELECT shop_credit_card_id, shop_id, credit_card_id, credit_card_commission, comments, sort_order, readonly, DiscountPercentage,DiscountMaxLimit, GL_CreditCard_Acc_Id, enteredby, editedby, EditedDate, EnteredDate FROM dbo.tblDefShopCreditCards AS tblDefShopCreditCards_1 WHERE shop_id = " + Conversions.ToString(objShop.ShopID) + ") AS tblDefShopCreditCards RIGHT OUTER JOIN dbo.tblDefCreditCards ON tblDefShopCreditCards.credit_card_id = dbo.tblDefCreditCards.credit_card_id LEFT OUTER JOIN dbo.tblGlCOAMainSubSubDetail ON tblDefShopCreditCards.GL_CreditCard_Acc_Id = dbo.tblGlCOAMainSubSubDetail.coa_detail_id LEFT OUTER JOIN tblsecurityuser EnteredUser ON EnteredUser.user_id = tblDefShopCreditCards.enteredby LEFT OUTER JOIN tblsecurityuser EditedUser ON EditedUser.user_id = tblDefShopCreditCards.editedby ORDER BY [Credit Card]") : ("SELECT     TOP (100) PERCENT tblDefShopCreditCards.shop_credit_card_id AS [Shop Credit Card ID], tblDefShopCreditCards.shop_id AS [Shop ID], dbo.tblDefCreditCards.credit_card_id AS [Credit Card ID], CONVERT(bit, CASE WHEN tblDefShopCreditCards.Credit_Card_id IS NULL THEN 0 ELSE 1 END) AS [Select], dbo.tblDefCreditCards.field_name AS [Credit Card], tblDefShopCreditCards.credit_card_commission AS [Commission %], tblDefShopCreditCards.comments AS Comments, CONVERT(bit, CASE WHEN tblDefCreditCards.ReadOnly = 'ReadOnly' THEN 1 ELSE 0 END) AS [Is ReadOnly], (isnull(tblDefShopCreditCards.DiscountPercentage,0)) as [Discount Percentage],(isnull(tblDefShopCreditCards.DiscountMaxLimit,0)) as [Discount Max Limit], tblDefShopCreditCards.GL_CreditCard_Acc_Id AS GL_CreditCard_Acc_Id, dbo.tblGlCOAMainSubSubDetail.detail_code as GL_CreditCard_Acc_Code, dbo.tblGlCOAMainSubSubDetail.detail_title as GL_CreditCard_Acc_Title  ,EnteredUser.user_name AS [Entered By],tblDefShopCreditCards.EnteredDate,EditedUser.user_name AS [Edited By],tblDefShopCreditCards.EditedDate  FROM         (SELECT     shop_credit_card_id, shop_id, credit_card_id, credit_card_commission, comments, sort_order, readonly,DiscountPercentage,DiscountMaxLimit, GL_CreditCard_Acc_Id ,enteredby,editedby,EditedDate,EnteredDate                     FROM          dbo.tblDefShopCreditCards AS tblDefShopCreditCards_1                 WHERE      (shop_id ='" + Conversions.ToString(objShop.ShopID) + "')) AS tblDefShopCreditCards  Left outer join                dbo.tblGlCOAMainSubSubDetail ON tblDefShopCreditCards.GL_CreditCard_Acc_Id = dbo.tblGlCOAMainSubSubDetail.coa_detail_id RIGHT OUTER JOIN          dbo.tblDefCreditCards ON tblDefShopCreditCards.credit_card_id = dbo.tblDefCreditCards.credit_card_id LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefShopCreditCards.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefShopCreditCards.editedby  ORDER BY [Credit Card] "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GetShopCreditCardList");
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     shop_credit_card_id AS [Shop Credit Card ID], shop_id AS [Shop ID], credit_card_id AS [Credit Card ID],   credit_card_commission AS [Credit Card Commission], comments AS Comments, sort_order AS [Sort Order], readonly AS [Read Only]  FROM         tblDefShopCreditCards  ORDER BY [Shop ID] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopCreditCardList.ToString());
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
