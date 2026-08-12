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
public class ShopDiscountSharingDAL
{
	[DebuggerNonUserCode]
	public ShopDiscountSharingDAL()
	{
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

	public bool Save(ShopDiscountSharing objShopDiscountSharing)
	{
		bool result = default(bool);
		return result;
	}

	public bool Update(ShopDiscountSharing objShopDiscountSharing, int lineitemID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (objShopDiscountSharing.IsNewEntry)
			{
				foreach (ShopDiscountSharing shopDiscountSharingList in objShopDiscountSharing.ShopDiscountSharingLists)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(shopDiscountSharingList.StartDate.ToString(), "1/1/0001 12:00:00 AM", TextCompare: true) != 0)
					{
						DateTime dateTime = shopDiscountSharingList.StartDate.AddDays(-1.0);
						string text = "Update tblDefShopCommissionSharing SET  End_Date = '" + Conversions.ToString(dateTime) + "' , EditedBy= " + Conversions.ToString(shopDiscountSharingList.EditedBy) + ",  EditedDate= GetDate() WHERE shop_ID ='" + Conversions.ToString(objShopDiscountSharing.Shop.ShopID) + "' AND  End_Date IS NULL And line_item_Id=" + Conversions.ToString(lineitemID) + " AND discount_id =" + Conversions.ToString(shopDiscountSharingList.DiscountID) + "";
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						objShopDiscountSharing.ActivityLog.SQLType = "UPDATE";
						objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharing";
						objShopDiscountSharing.ActivityLog.SQL = text;
						objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
						UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
					}
				}
			}
			else
			{
				string text2 = "0";
				foreach (ShopDiscountSharing shopDiscountSharingList2 in objShopDiscountSharing.ShopDiscountSharingLists)
				{
					text2 = text2 + "," + Conversions.ToString(shopDiscountSharingList2.ShopDiscountSharingID);
				}
				string text = "Delete from tblDefShopCommissionSharing where shop_ID ='" + Conversions.ToString(objShopDiscountSharing.Shop.ShopID) + "' AND  shop_commision_id NOT IN (" + text2 + ") AND END_DATE IS NULL AND line_item_id=" + Conversions.ToString(lineitemID) + "";
				string commandText2 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				objShopDiscountSharing.ActivityLog.SQLType = "DELETE";
				objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharing";
				objShopDiscountSharing.ActivityLog.SQL = text;
				objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
			}
			foreach (ShopDiscountSharing shopDiscountSharingList3 in objShopDiscountSharing.ShopDiscountSharingLists)
			{
				if (shopDiscountSharingList3.ShopDiscountSharingID > 0)
				{
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblDefShopCommissionSharing Set  discount_percentage  = '" + Conversions.ToString(shopDiscountSharingList3.ShopShare), "', "), " Comments = '"), shopDiscountSharingList3.Comments.Trim().Replace("'", "''")), "', "), " start_date  = "), Interaction.IIf(DateTime.Compare(shopDiscountSharingList3.StartDate, DateTime.MinValue) == 0, "NULL", "'" + Conversions.ToString(shopDiscountSharingList3.StartDate) + "'")), " "), " ,line_item_id= "), shopDiscountSharingList3.line_item_id), " ,"), " EditedBy= "), shopDiscountSharingList3.EditedBy), ", "), " EditedDate= GetDate() "), " WHERE shop_commision_id ='"), shopDiscountSharingList3.ShopDiscountSharingID), "' AND line_item_id= "), shopDiscountSharingList3.line_item_id), " "));
					string commandText3 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					objShopDiscountSharing.ActivityLog.SQLType = "UPDATE";
					objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharing";
					objShopDiscountSharing.ActivityLog.SQL = text;
					objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
					DateTime dateTime2 = shopDiscountSharingList3.StartDate.AddDays(-1.0);
					text = "Update tblDefShopCommissionSharing Set  End_Date  = '" + Conversions.ToString(dateTime2) + "' , EditedBy= " + Conversions.ToString(shopDiscountSharingList3.EditedBy) + ",  EditedDate= GetDate()  WHERE Discount_id = " + Conversions.ToString(shopDiscountSharingList3.DiscountID) + " AND line_item_id= " + Conversions.ToString(shopDiscountSharingList3.line_item_id) + " AND End_Date = '" + Conversions.ToString(shopDiscountSharingList3.StartDateForUpdate.AddDays(-1.0)) + "' ";
					string commandText4 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				}
				else if ((decimal.Compare(shopDiscountSharingList3.ShopShare, 0m) != 0) | (decimal.Compare(shopDiscountSharingList3.HOShare, 0m) != 0))
				{
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefShopCommissionSharing (shop_id, discount_id, comments, discount_percentage, start_date,line_item_id, EnteredBy, EnteredDate )  VALUES ('" + Conversions.ToString(shopDiscountSharingList3.Shop.ShopID), "','"), Conversions.ToString(shopDiscountSharingList3.DiscountID)), "','"), shopDiscountSharingList3.Comments.Trim().Replace("'", "''")), "','"), Conversions.ToString(shopDiscountSharingList3.ShopShare)), "',"), Interaction.IIf(DateTime.Compare(shopDiscountSharingList3.StartDate, DateTime.MinValue) == 0, "NULL", "'" + Conversions.ToString(shopDiscountSharingList3.StartDate) + "'")), ","), shopDiscountSharingList3.line_item_id), ", "), shopDiscountSharingList3.EnteredBy), ", GetDate()) Select Ident_Current('tblDefShopCommissionSharing')"));
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefShopCommissionSharing (shop_commision_id,shop_id, discount_id, comments, discount_percentage, start_date ,line_item_id, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(num), ",'"), Conversions.ToString(shopDiscountSharingList3.Shop.ShopID)), "','"), Conversions.ToString(shopDiscountSharingList3.DiscountID)), "','"), shopDiscountSharingList3.Comments.Trim().Replace("'", "''")), "','"), Conversions.ToString(shopDiscountSharingList3.ShopShare)), "',"), Interaction.IIf(DateTime.Compare(shopDiscountSharingList3.StartDate, DateTime.MinValue) == 0, "NULL", "'" + Conversions.ToString(shopDiscountSharingList3.StartDate) + "'")), ","), shopDiscountSharingList3.line_item_id), ", "), shopDiscountSharingList3.EnteredBy), ", GetDate())"));
					objShopDiscountSharing.ActivityLog.SQLType = "INSERT";
					objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharing";
					objShopDiscountSharing.ActivityLog.SQL = text;
					objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
				}
			}
			objShopDiscountSharing.ActivityLog.FormAction = "Update";
			objShopDiscountSharing.ActivityLog.LogRef = "";
			objShopDiscountSharing.ActivityLog.RefType = "";
			UtilityDAL.BuildActivityLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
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

	public bool UpdateAttrDisc(ShopDiscountSharingAttrDisc objShopDiscountSharing, int attrID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (objShopDiscountSharing.IsNewEntry)
			{
				foreach (ShopDiscountSharingAttrDisc item in objShopDiscountSharing.ShopDiscountSharingListsAttr)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.StartDate.ToString(), "1/1/0001 12:00:00 AM", TextCompare: true) != 0)
					{
						DateTime dateTime = item.StartDate.AddDays(-1.0);
						string text = "Update tblDefShopCommissionSharingAttrBased SET  End_Date = '" + dateTime.ToString("yyyy-MM-dd 23:59:59") + "' , EditedBy= " + Conversions.ToString(item.EditedBy) + ",  EditedDate= '" + item.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  WHERE shop_ID ='" + Conversions.ToString(objShopDiscountSharing.Shop.ShopID) + "' AND  End_Date IS NULL And attribute_Id=" + Conversions.ToString(attrID) + " AND discount_id =" + Conversions.ToString(item.DiscountID) + "";
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						objShopDiscountSharing.ActivityLog.SQLType = "UPDATE";
						objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
						objShopDiscountSharing.ActivityLog.SQL = text;
						objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
						UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
					}
				}
			}
			else
			{
				string text2 = "0";
				foreach (ShopDiscountSharingAttrDisc item2 in objShopDiscountSharing.ShopDiscountSharingListsAttr)
				{
					text2 = text2 + "," + Conversions.ToString(item2.ShopDiscountSharingID);
				}
				string text = "Delete from tblDefShopCommissionSharingAttrBased where shop_ID ='" + Conversions.ToString(objShopDiscountSharing.Shop.ShopID) + "' AND  shop_commision_id NOT IN (" + text2 + ") AND END_DATE IS NULL AND attribute_id=" + Conversions.ToString(attrID) + "";
				string commandText2 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				objShopDiscountSharing.ActivityLog.SQLType = "DELETE";
				objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
				objShopDiscountSharing.ActivityLog.SQL = text;
				objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
			}
			foreach (ShopDiscountSharingAttrDisc item3 in objShopDiscountSharing.ShopDiscountSharingListsAttr)
			{
				if (item3.ShopDiscountSharingID > 0)
				{
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblDefShopCommissionSharingAttrBased Set  discount_percentage  = '" + Conversions.ToString(item3.ShopShare), "', "), " Comments = '"), item3.Comments.Trim().Replace("'", "''")), "', "), " start_date  = "), Interaction.IIf(DateTime.Compare(item3.StartDate, DateTime.MinValue) == 0, "NULL", "'" + item3.StartDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'")), " "), " ,attribute_id= "), item3.Attribute_id), " ,"), " EditedBy= "), item3.EditedBy), ", "), " EditedDate= '"), item3.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' "), " WHERE shop_commision_id ='"), item3.ShopDiscountSharingID), "' AND attribute_id= "), item3.Attribute_id), " "));
					string commandText3 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					objShopDiscountSharing.ActivityLog.SQLType = "UPDATE";
					objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
					objShopDiscountSharing.ActivityLog.SQL = text;
					objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
					DateTime dateTime2 = item3.StartDate.AddDays(-1.0);
					text = "Update tblDefShopCommissionSharingAttrBased Set  End_Date  = '" + Conversions.ToString(dateTime2) + "' , EditedBy= " + Conversions.ToString(item3.EditedBy) + ",  EditedDate= '" + item3.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  WHERE Discount_id = " + Conversions.ToString(item3.DiscountID) + " AND attribute_id= " + Conversions.ToString(item3.Attribute_id) + " AND End_Date = '" + Conversions.ToString(item3.StartDateForUpdate.AddDays(-1.0)) + "' ";
					string commandText4 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				}
				else if ((decimal.Compare(item3.ShopShare, 0m) != 0) | (decimal.Compare(item3.HOShare, 0m) != 0))
				{
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefShopCommissionSharingAttrBased (shop_id, discount_id, comments, discount_percentage, start_date,attribute_id, EnteredBy, EnteredDate )  VALUES ('" + Conversions.ToString(item3.Shop.ShopID), "','"), Conversions.ToString(item3.DiscountID)), "','"), item3.Comments.Trim().Replace("'", "''")), "','"), Conversions.ToString(item3.ShopShare)), "',"), Interaction.IIf(DateTime.Compare(item3.StartDate, DateTime.MinValue) == 0, "NULL", "'" + item3.StartDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'")), ","), item3.Attribute_id), ", "), item3.EnteredBy), ", '"), item3.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "'"), ") Select Ident_Current('tblDefShopCommissionSharingAttrBased')"));
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefShopCommissionSharingAttrBased (shop_commision_id,shop_id, discount_id, comments, discount_percentage, start_date ,attribute_id, EnteredBy, EnteredDate)  VALUES (" + Conversions.ToString(num), ",'"), Conversions.ToString(item3.Shop.ShopID)), "','"), Conversions.ToString(item3.DiscountID)), "','"), item3.Comments.Trim().Replace("'", "''")), "','"), Conversions.ToString(item3.ShopShare)), "',"), Interaction.IIf(DateTime.Compare(item3.StartDate, DateTime.MinValue) == 0, "NULL", "'" + item3.StartDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'")), ","), item3.Attribute_id), ", "), item3.EnteredBy), ", '"), item3.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' )"));
					objShopDiscountSharing.ActivityLog.SQLType = "INSERT";
					objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
					objShopDiscountSharing.ActivityLog.SQL = text;
					objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
				}
			}
			objShopDiscountSharing.ActivityLog.FormAction = "Update";
			objShopDiscountSharing.ActivityLog.LogRef = "";
			objShopDiscountSharing.ActivityLog.RefType = "";
			UtilityDAL.BuildActivityLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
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

	public bool DeleteAttrDisc(ShopDiscountSharingAttrDisc objShopDiscountSharing, int attrID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete from tblDefShopCommissionSharingAttrBased where shop_ID ='" + Conversions.ToString(objShopDiscountSharing.Shop.ShopID) + "' AND  END_DATE IS NULL AND attribute_id=" + Conversions.ToString(attrID) + "";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objShopDiscountSharing.ActivityLog.SQLType = "DELETE";
			objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharingAttrBased";
			objShopDiscountSharing.ActivityLog.SQL = text;
			objShopDiscountSharing.ActivityLog.ShopID = -1;
			objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
			objShopDiscountSharing.ActivityLog.FormAction = "DELETE";
			objShopDiscountSharing.ActivityLog.LogRef = "";
			objShopDiscountSharing.ActivityLog.RefType = "";
			UtilityDAL.BuildActivityLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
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

	public bool Delete(ShopDiscountSharing objShopDiscountSharing, int lineitemID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete from tblDefShopCommissionSharing where shop_ID ='" + Conversions.ToString(objShopDiscountSharing.Shop.ShopID) + "' AND  END_DATE IS NULL AND line_item_id=" + Conversions.ToString(lineitemID) + "";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objShopDiscountSharing.ActivityLog.SQLType = "DELETE";
			objShopDiscountSharing.ActivityLog.TableName = "tblDefShopCommissionSharing";
			objShopDiscountSharing.ActivityLog.SQL = text;
			objShopDiscountSharing.ActivityLog.ShopID = -1;
			objShopDiscountSharing.ActivityLog.ShopID = objShopDiscountSharing.Shop.ShopID;
			UtilityDAL.BuildSQLLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
			objShopDiscountSharing.ActivityLog.FormAction = "DELETE";
			objShopDiscountSharing.ActivityLog.LogRef = "";
			objShopDiscountSharing.ActivityLog.RefType = "";
			UtilityDAL.BuildActivityLog(objShopDiscountSharing.ActivityLog, sqlTransaction);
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

	public DataTable GetAll(Shop objShop, int lineItemID, string strCondition = "")
	{
		try
		{
			string selectCommandText = default(string);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: true) == 0)
			{
				selectCommandText = "SELECT     ExistingSharing.[Discount Sharing ID], cboSharingDiscountTypes.[Discount ID], cboSharingDiscountTypes.[Discount Type], ExistingSharing.[Shop Share], ExistingSharing.[HO Share], ExistingSharing.comments as [Comments], ExistingSharing.start_date as [Start Date], ExistingSharing.end_date as [End Date],ExistingSharing.start_date as [Start Date For Update],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM   (SELECT     shop_commision_id AS [Discount Sharing ID], discount_id AS [Discount ID],   discount_percentage AS [Shop Share], 100 - discount_percentage AS [HO Share], comments, start_date, end_date,enteredby,editedby,EditedDate,EnteredDate  FROM  tblDefShopCommissionSharing  WHERE  (shop_id =  0 ) AND(end_date IS  NULL)) AS ExistingSharing   RIGHT OUTER JOIN   (SELECT     CboID AS [Discount ID], " + global::Utility.Utility.gstrInputLanguage + " AS [Discount Type], SortOrder AS [Sort Order] FROM  cboTableCollection WHERE  (CboTableName = 'cboDiscountSharing')) AS cboSharingDiscountTypes   ON cboSharingDiscountTypes.[Discount ID] = ExistingSharing.[Discount ID]  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = ExistingSharing.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = ExistingSharing.editedby  ORDER BY [Sort Order] ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: true) == 0)
			{
				selectCommandText = "SELECT     ExistingSharing.[Discount Sharing ID], cboSharingDiscountTypes.[Discount ID], cboSharingDiscountTypes.[Discount Type], CASE WHEN ExistingSharing.[Shop Share]=0 THEN NULL ELSE ExistingSharing.[Shop Share] END AS [Shop Share], CASE WHEN ExistingSharing.[HO Share] = 100 THEN NULL ELSE ExistingSharing.[HO Share] END AS [HO Share], ExistingSharing.comments as [Comments], ExistingSharing.start_date as [Start Date], ExistingSharing.end_date as [End Date],ExistingSharing.start_date as [Start Date For Update],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM   (SELECT     shop_commision_id AS [Discount Sharing ID], discount_id AS [Discount ID],   discount_percentage AS [Shop Share], 100 - discount_percentage AS [HO Share], comments, start_date, end_date,line_item_id,enteredby,editedby,EditedDate,EnteredDate   FROM  tblDefShopCommissionSharing  WHERE  (shop_id =  " + Conversions.ToString(objShop.ShopID) + ") AND(end_date IS  NULL) AND line_item_id=" + Conversions.ToString(lineItemID) + " ) AS ExistingSharing   RIGHT OUTER JOIN   (SELECT     CboID AS [Discount ID], " + global::Utility.Utility.gstrInputLanguage + " AS [Discount Type], SortOrder AS [Sort Order] FROM  cboTableCollection WHERE  (CboTableName = 'cboDiscountSharing')) AS cboSharingDiscountTypes   ON cboSharingDiscountTypes.[Discount ID] = ExistingSharing.[Discount ID]  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = ExistingSharing.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = ExistingSharing.editedby  ORDER BY [Sort Order] ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "Show History", TextCompare: true) == 0)
			{
				selectCommandText = "SELECT     ExistingSharing.[Discount Sharing ID], cboSharingDiscountTypes.[Discount ID], cboSharingDiscountTypes.[Discount Type], ExistingSharing.[Shop Share], ExistingSharing.[HO Share], ExistingSharing.comments as [Comments], ExistingSharing.start_date as [Start Date], ExistingSharing.end_date as [End Date],ExistingSharing.start_date as [Start Date For Update],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM   (SELECT     shop_commision_id AS [Discount Sharing ID], discount_id AS [Discount ID],   discount_percentage AS [Shop Share], 100 - discount_percentage AS [HO Share], comments, start_date, end_date,line_item_id,enteredby,editedby,EditedDate,EnteredDate     FROM  tblDefShopCommissionSharing  WHERE  (shop_id =  " + Conversions.ToString(objShop.ShopID) + ") AND(end_date IS  NOT  NULL) AND line_item_id=" + Conversions.ToString(lineItemID) + " ) AS ExistingSharing   RIGHT OUTER JOIN   (SELECT     CboID AS [Discount ID], " + global::Utility.Utility.gstrInputLanguage + " AS [Discount Type], SortOrder AS [Sort Order] FROM  cboTableCollection WHERE  (CboTableName = 'cboDiscountSharing')) AS cboSharingDiscountTypes   ON cboSharingDiscountTypes.[Discount ID] = ExistingSharing.[Discount ID]  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = ExistingSharing.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = ExistingSharing.editedby  ORDER BY  [End Date] Desc , [Sort Order] asc";
			}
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

	public DataTable GetAllAttrDisc(int shopId, int attrId, string strCondition = "")
	{
		try
		{
			string selectCommandText = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: true) == 0)
			{
				selectCommandText = "SELECT     ExistingSharing.[Discount Sharing ID], cboSharingDiscountTypes.[Discount ID], cboSharingDiscountTypes.[Discount Type], ExistingSharing.[Shop Share], ExistingSharing.[HO Share], ExistingSharing.comments as [Comments], ExistingSharing.start_date as [Start Date], ExistingSharing.end_date as [End Date],ExistingSharing.start_date as [Start Date For Update],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM   (SELECT     shop_commision_id AS [Discount Sharing ID], discount_id AS [Discount ID],   discount_percentage AS [Shop Share], 100 - discount_percentage AS [HO Share], comments, start_date, end_date,enteredby,editedby,EditedDate,EnteredDate  FROM  tblDefShopCommissionSharingAttrBased  WHERE  (shop_id =  0 ) AND(end_date IS  NULL)) AS ExistingSharing   RIGHT OUTER JOIN   (SELECT     CboID AS [Discount ID], " + global::Utility.Utility.gstrInputLanguage + " AS [Discount Type], SortOrder AS [Sort Order] FROM  cboTableCollection WHERE  (CboTableName = 'cboDiscountSharing')) AS cboSharingDiscountTypes   ON cboSharingDiscountTypes.[Discount ID] = ExistingSharing.[Discount ID]  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = ExistingSharing.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = ExistingSharing.editedby  ORDER BY [Sort Order] ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: true) == 0)
			{
				selectCommandText = "SELECT     ExistingSharing.[Discount Sharing ID], cboSharingDiscountTypes.[Discount ID], cboSharingDiscountTypes.[Discount Type], CASE WHEN ExistingSharing.[Shop Share]=0 THEN NULL ELSE ExistingSharing.[Shop Share] END AS [Shop Share], CASE WHEN ExistingSharing.[HO Share] = 100 THEN NULL ELSE ExistingSharing.[HO Share] END AS [HO Share], ExistingSharing.comments as [Comments], ExistingSharing.start_date as [Start Date], ExistingSharing.end_date as [End Date],ExistingSharing.start_date as [Start Date For Update],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM   (SELECT     shop_commision_id AS [Discount Sharing ID], discount_id AS [Discount ID],   discount_percentage AS [Shop Share], 100 - discount_percentage AS [HO Share], comments, start_date, end_date,attribute_id,enteredby,editedby,EditedDate,EnteredDate   FROM  tblDefShopCommissionSharingAttrBased  WHERE  (shop_id =  " + Conversions.ToString(shopId) + ") AND(end_date IS  NULL) AND attribute_id=" + Conversions.ToString(attrId) + " ) AS ExistingSharing   RIGHT OUTER JOIN   (SELECT     CboID AS [Discount ID], " + global::Utility.Utility.gstrInputLanguage + " AS [Discount Type], SortOrder AS [Sort Order] FROM  cboTableCollection WHERE  (CboTableName = 'cboDiscountSharing')) AS cboSharingDiscountTypes   ON cboSharingDiscountTypes.[Discount ID] = ExistingSharing.[Discount ID]  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = ExistingSharing.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = ExistingSharing.editedby  ORDER BY [Sort Order] ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "Show History", TextCompare: true) == 0)
			{
				selectCommandText = "SELECT     ExistingSharing.[Discount Sharing ID], cboSharingDiscountTypes.[Discount ID], cboSharingDiscountTypes.[Discount Type], ExistingSharing.[Shop Share], ExistingSharing.[HO Share], ExistingSharing.comments as [Comments], ExistingSharing.start_date as [Start Date], ExistingSharing.end_date as [End Date],ExistingSharing.start_date as [Start Date For Update],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate  FROM   (SELECT     shop_commision_id AS [Discount Sharing ID], discount_id AS [Discount ID],   discount_percentage AS [Shop Share], 100 - discount_percentage AS [HO Share], comments, start_date, end_date,attribute_id,enteredby,editedby,EditedDate,EnteredDate     FROM  tblDefShopCommissionSharingAttrBased  WHERE  (shop_id =  " + Conversions.ToString(shopId) + ") AND(end_date IS  NOT  NULL) AND attribute_id=" + Conversions.ToString(attrId) + " ) AS ExistingSharing   RIGHT OUTER JOIN   (SELECT     CboID AS [Discount ID], " + global::Utility.Utility.gstrInputLanguage + " AS [Discount Type], SortOrder AS [Sort Order] FROM  cboTableCollection WHERE  (CboTableName = 'cboDiscountSharing')) AS cboSharingDiscountTypes   ON cboSharingDiscountTypes.[Discount ID] = ExistingSharing.[Discount ID]  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = ExistingSharing.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = ExistingSharing.editedby  ORDER BY  [End Date] Desc , [Sort Order] asc";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "Utility", TextCompare: true) == 0)
			{
				selectCommandText = " SELECT     cboSharingDiscountTypes.[Discount ID], ExistingSharing.[Discount Sharing ID], ExistingSharing.[Manufacture Type] as [Manufactured By],  ExistingSharing.[Attribute ID] as [Attribute ID], cboSharingDiscountTypes.[Discount Type],  CASE WHEN ExistingSharing.[Shop Share]=0 THEN NULL ELSE ExistingSharing.[Shop Share] END AS [Shop Share],  CASE WHEN ExistingSharing.[HO Share] = 100 THEN NULL ELSE ExistingSharing.[HO Share] END AS [HO Share], ExistingSharing.comments as [Comments],  ExistingSharing.start_date as [Start Date], ExistingSharing.end_date as [End Date],ExistingSharing.start_date as [Start Date For Update],   EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate   FROM   (SELECT     attribute_id as [Attribute ID], cboTableCollection.engl_us as [Manufacture Type], shop_commision_id  AS [Discount Sharing ID], discount_id AS [Discount ID],    discount_percentage AS [Shop Share], 100 - discount_percentage AS [HO Share], tblDefShopCommissionSharingAttrBased.comments, start_date, end_date,attribute_id,tblDefShopCommissionSharingAttrBased.enteredby,tblDefShopCommissionSharingAttrBased.editedby,tblDefShopCommissionSharingAttrBased.EditedDate,tblDefShopCommissionSharingAttrBased.EnteredDate    FROM tblDefShopCommissionSharingAttrBased inner join cboTableCollection on cboTableCollection.cboid   = tblDefShopCommissionSharingAttrBased.attribute_id WHERE  (shop_id =  " + Conversions.ToString(shopId) + ") AND(end_date IS  NULL) and (cboTableCollection.cbotablename = 'cboProductManufacturedBy') ) AS ExistingSharing   RIGHT OUTER JOIN    (SELECT     CboID AS [Discount ID], " + global::Utility.Utility.gstrInputLanguage + " AS [Discount Type], SortOrder AS [Sort Order]  FROM cboTableCollection WHERE  (CboTableName = 'cboDiscountSharing') ) AS cboSharingDiscountTypes    ON cboSharingDiscountTypes.[Discount ID] = ExistingSharing.[Discount ID]   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = ExistingSharing.enteredby   LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = ExistingSharing.editedby   ORDER BY [Sort Order] ";
			}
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

	public DataTable GetLineItem(int ShopID)
	{
		try
		{
			string shopConfigurationValue = ShopDAL.GetShopConfigurationValue(ShopID, "Shop_Line_Items");
			string selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     CONVERT(varchar(20), vwAllLineItems.line_item_id) AS [Line Item ID], vwAllLineItems.field_name AS [Line Item Name]  FROM         (SELECT     line_item_id, product_code, field_name  FROM          dbo.tblDefLineItems) AS vwAllLineItems LEFT OUTER JOIN   (SELECT     line_item_id, product_code, field_name   FROM          dbo.tblDefLineItems AS tblDefLineItems_1  WHERE      (line_item_id IN (", Interaction.IIf(Information.IsNothing(shopConfigurationValue), "0", shopConfigurationValue)), "))) AS vwSelectedLineItems ON vwAllLineItems.line_item_id = vwSelectedLineItems.line_item_id "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopCreditCardList.ToString());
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

	public bool isValidStartdate(ShopDiscountSharing objShopDiscountSharing, int lineitemID)
	{
		try
		{
			string empty = string.Empty;
			foreach (ShopDiscountSharing shopDiscountSharingList in objShopDiscountSharing.ShopDiscountSharingLists)
			{
				if (shopDiscountSharingList.ShopDiscountSharingID == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(shopDiscountSharingList.StartDate.ToString(), "1/1/0001 12:00:00 AM", TextCompare: true) != 0)
				{
					empty = "select * from tblDefShopCommissionSharing WHERE shop_ID ='" + Conversions.ToString(objShopDiscountSharing.Shop.ShopID) + "' AND  End_Date IS NULL And line_item_Id=" + Conversions.ToString(lineitemID) + " AND discount_id =" + Conversions.ToString(shopDiscountSharingList.DiscountID) + " And start_date  >='" + shopDiscountSharingList.StartDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
					SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
					if (sqlDataReader.HasRows)
					{
						return false;
					}
				}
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

	public bool isValidStartdateAttrDisc(ShopDiscountSharingAttrDisc objShopDiscountSharingAttr, int attrID)
	{
		try
		{
			string empty = string.Empty;
			foreach (ShopDiscountSharingAttrDisc item in objShopDiscountSharingAttr.ShopDiscountSharingListsAttr)
			{
				if (item.ShopDiscountSharingID == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.StartDate.ToString(), "1/1/0001 12:00:00 AM", TextCompare: true) != 0)
				{
					empty = "select * from tblDefShopCommissionSharingAttrBased WHERE shop_ID ='" + Conversions.ToString(objShopDiscountSharingAttr.Shop.ShopID) + "' AND  End_Date IS NULL And attribute_Id=" + Conversions.ToString(attrID) + " AND discount_id =" + Conversions.ToString(item.DiscountID) + " And start_date  >='" + item.StartDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
					SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
					if (sqlDataReader.HasRows)
					{
						return false;
					}
				}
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

	public float GetCommissionShare(int iProductItemID, int iShopID, int iShareType, DateTime dtSaleDate, SqlTransaction trans = null)
	{
		try
		{
			string commandText = " SELECT     isnull(tblDefShopCommissionSharing.discount_percentage,0)  FROM         tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefShopCommissionSharing ON tblDefProducts.line_item_id = tblDefShopCommissionSharing.line_item_id  WHERE     (tblDefShopCommissionSharing.shop_id = " + Conversions.ToString(iShopID) + ") AND (tblDefShopCommissionSharing.discount_id = " + Conversions.ToString(iShareType) + ") AND  (tblProductItem.Product_Item_ID = " + Conversions.ToString(iProductItemID) + ") AND   ((convert(datetime,'" + dtSaleDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and convert(datetime,'" + dtSaleDate.ToString("dd/MMM/yyyy") + "',102) <= tblDefShopCommissionSharing.End_date and tblDefShopCommissionSharing.end_date is not null)  OR (convert(datetime,'" + dtSaleDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and End_Date is null))";
			if (trans == null)
			{
				return Convert.ToSingle(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			}
			return Convert.ToSingle(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw new Exception("ShopDiscountSharingDAL.GetCommissionShare -> SQL Exception : " + Conversions.ToString(ex2.Number) + " " + ex2.Message);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw new Exception("ShopDiscountSharingDAL.GetCommissionShare -> General Exception :  " + ex4.Message);
		}
	}

	public float GetCommissionShareAttrBased(int iProductItemID, int iShopID, int iShareType, DateTime dtSaleDate, SqlTransaction trans = null)
	{
		try
		{
			string commandText = " SELECT     isnull(tblDefShopCommissionSharingAttrBased.discount_percentage,0)  FROM         tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefShopCommissionSharingAttrBased ON tblDefProducts.manufacture_type = tblDefShopCommissionSharingAttrBased.attribute_id  WHERE     (tblDefShopCommissionSharingAttrBased.shop_id = " + Conversions.ToString(iShopID) + ") AND (tblDefShopCommissionSharingAttrBased.discount_id = " + Conversions.ToString(iShareType) + ") AND  (tblProductItem.Product_Item_ID = " + Conversions.ToString(iProductItemID) + ") AND   (('" + dtSaleDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' >= Start_Date and '" + dtSaleDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' <= tblDefShopCommissionSharingAttrBased.End_date and tblDefShopCommissionSharingAttrBased.end_date is not null)  OR ('" + dtSaleDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' >= Start_Date and End_Date is null))";
			if (trans == null)
			{
				return Convert.ToSingle(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			}
			return Convert.ToSingle(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw new Exception("ShopDiscountSharingDAL.GetCommissionShareAttrBased -> SQL Exception : " + Conversions.ToString(ex2.Number) + " " + ex2.Message);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw new Exception("ShopDiscountSharingDAL.GetCommissionShareAttrBased -> General Exception :  " + ex4.Message);
		}
	}
}
