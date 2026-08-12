using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class GiftCardDistrDAL
{
	private ActivityLog ActivityLog;

	[DebuggerNonUserCode]
	public GiftCardDistrDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = " SELECT   row_number() over(order by tbldefCards.id) as [Sr No.], tbldefCards.Batch_no AS [Batch No.],  tbldefCards.id,tblDefShops.ShopMembershipCode + '-' + CASE WHEN len(tbldefCards.Card_no) = 1 THEN '00000' + CONVERT(varchar(20), tbldefCards.Card_no)  WHEN Len(tbldefCards.Card_no) = 2 THEN '0000' + CONVERT(varchar(20), tbldefCards.Card_no) WHEN Len(tbldefCards.Card_no)  = 3 THEN '000' + CONVERT(varchar(20), tbldefCards.Card_no) WHEN Len(tbldefCards.Card_no) = 4 THEN '00' + CONVERT(varchar(20), tbldefCards.Card_no)  WHEN Len(tbldefCards.Card_no) = 5 THEN '0' + CONVERT(varchar(20), tbldefCards.Card_no) ELSE CONVERT(varchar(20), tbldefCards.Card_no)  END + '-' + CONVERT(varchar(20), tbldefCardType.code) AS [Card No.], tbldefCardType.Name AS [Card Type], tblDefShops.shop_name AS [Generated At],tbldefshops_1.Shop_name as [Current Location],  tbldefCards.amount AS [Card Value], tbldefCards.Card_Gen_Date AS [Card Generation Date],tbldefCards.is_Fixed_den as [Is Fixed Denomination],  tbldefCards.Ref_no AS [Reference No.]  FROM         tbldefCards INNER JOIN  tblDefShops ON tbldefCards.Shop_id = tblDefShops.shop_id INNER JOIN  tbldefCardType ON tbldefCards.Card_Type_id = tbldefCardType.id inner join tbldefshops as tbldefshops_1 on tbldefshops_1.shop_id=tbldefcards.current_loc  WHERE (card_status Is null) ";
			text += strCondition;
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

	public bool DispatchCards(DataTable dt, int Recev_shop_id)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string empty = string.Empty;
				int num = dt.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tbldefcards set current_Loc=" + Conversions.ToString(Recev_shop_id), " where id="), dt.Rows[num2][2]), ""));
					string commandText = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					num2++;
				}
				sqlTransaction.Commit();
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				throw ex2;
			}
		}
	}

	public DataTable GetCardsForMapping(string strCondition = "", int isDeactive = 0)
	{
		try
		{
			string text = "SELECT    row_number() over (order by tbldefcards.id) as [Sr.No], tbldefCards.Batch_no AS [Batch No.], tbldefCards.id, tblDefShops.ShopMembershipCode + '-' + CASE WHEN len(tbldefCards.Card_no)  = 1 THEN '00000' + CONVERT(varchar(20), tbldefCards.Card_no) WHEN Len(tbldefCards.Card_no) = 2 THEN '0000' + CONVERT(varchar(20), tbldefCards.Card_no)  WHEN Len(tbldefCards.Card_no) = 3 THEN '000' + CONVERT(varchar(20), tbldefCards.Card_no) WHEN Len(tbldefCards.Card_no) = 4 THEN '00' + CONVERT(varchar(20),  tbldefCards.Card_no) WHEN Len(tbldefCards.Card_no) = 5 THEN '0' + CONVERT(varchar(20), tbldefCards.Card_no) ELSE CONVERT(varchar(20), tbldefCards.Card_no)  END + '-' + CONVERT(varchar(20), tbldefCardType.code) AS [Card No.], tbldefCardType.Name AS [Card Type], tblDefShops.shop_name AS [Generated At],tbldefshops_1.Shop_name as [Current Location],  tbldefCards.amount AS [Card Value], tbldefCards.Card_Gen_Date AS [Card Generation Date], tbldefCards.is_Fixed_den AS [Is Fixed Denomination],  tbldefCards.Ref_no AS [Reference No.],isnull(tbldefCards.alternate_card_no,'') as [Alternate Card No.],tbldefCards.IsActive ";
			if (isDeactive != 0)
			{
				text += " ,Convert(bit,0) as [Select] ";
			}
			text += " FROM         tbldefCards INNER JOIN  tblDefShops ON tbldefCards.Shop_id = tblDefShops.shop_id INNER JOIN  tbldefCardType ON tbldefCards.Card_Type_id = tbldefCardType.id inner join tbldefshops as tbldefshops_1 on tbldefshops_1.shop_id=tbldefcards.current_loc  WHERE     (1=1)";
			switch (isDeactive)
			{
			case 1:
				text += " and isnull(tbldefCards.IsActive,0)=0  ";
				break;
			case 2:
				text += " and isnull(tbldefCards.IsActive,0)=1  ";
				break;
			}
			text += strCondition;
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

	public DataTable GetCardDetails(string CardNo = "")
	{
		string text = "and   (RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) = '" + Strings.Left(CardNo, 3) + "'";
		text = text + "and RIGHT('000000' + CONVERT(varchar(6), dbo.tblDefcards.Card_no), 6) = '" + Strings.Mid(CardNo, checked(CardNo.ToString().IndexOf("-") + 2), 6) + "')";
		try
		{
			string text2 = "SELECT     tbldefCards.Batch_no AS [Batch No.],tblDefCards.id as [id],'" + CardNo + "' AS [Card No.], tbldefCardType.Name AS [Card Type], tblDefShops.shop_name AS [Generated At],tbldefshops_1.Shop_name as [Current Location],  tbldefCards.amount AS [Card Value], tbldefCards.Card_Gen_Date AS [Card Generation Date], tbldefCards.is_Fixed_den AS [Is Fixed Denomination],  tbldefCards.Ref_no AS [Reference No.],'' as [Alternate Card No.],tbldefCards.IsActive ";
			text2 += " FROM         tbldefCards INNER JOIN  tblDefShops ON tbldefCards.Shop_id = tblDefShops.shop_id INNER JOIN  tbldefCardType ON tbldefCards.Card_Type_id = tbldefCardType.id inner join tbldefshops as tbldefshops_1 on tbldefshops_1.shop_id=tbldefcards.current_loc  WHERE     (1=1)";
			text2 += text;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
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

	public bool MapalternateCardNo(DataTable dt, bool IsMappedCards)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				if (dt != null)
				{
					int num = dt.Rows.Count - 1;
					int num2 = 0;
					int num5 = default(int);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[num2][11])))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dt.Rows[num2][11].ToString().Trim(), "", TextCompare: true) != 0)
							{
								if (!isvalidAlternateCardNo(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(dt.Rows[num2][11], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), sqlTransaction))
								{
									throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Given alternate card (no.) of ", dt.Rows[num2][3]), " is already mapped with another card.")));
								}
								string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefcards set alternate_card_no='", NewLateBinding.LateGet(NewLateBinding.LateGet(dt.Rows[num2][11], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)), "' where id="), dt.Rows[num2][2]), ""));
								SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
								ActivityLog = new ActivityLog();
								ActivityLog.SQLType = "Update";
								ActivityLog.TableName = "tbldefCards";
								ActivityLog.SQL = text;
								ActivityLog.ShopID = -1;
								UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
								ActivityLog.FormAction = "Update";
								ActivityLog.LogRef = Conversions.ToString(num5);
								ActivityLog.RefType = "Card ID";
								UtilityDAL.BuildActivityLog(ActivityLog, sqlTransaction);
							}
							else if (IsMappedCards)
							{
								string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefcards set alternate_card_no='", dt.Rows[num2][11]), "' where id="), dt.Rows[num2][2]), ""));
								SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
								ActivityLog = new ActivityLog();
								ActivityLog.SQLType = "Update";
								ActivityLog.TableName = "tbldefCards";
								ActivityLog.SQL = text;
								ActivityLog.ShopID = -1;
								UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
								ActivityLog.FormAction = "Update";
								ActivityLog.LogRef = Conversions.ToString(num5);
								ActivityLog.RefType = "Card ID";
								UtilityDAL.BuildActivityLog(ActivityLog, sqlTransaction);
							}
						}
						else if (IsMappedCards)
						{
							string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tbldefcards set alternate_card_no='", dt.Rows[num2][11]), "' where id="), dt.Rows[num2][2]), ""));
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
							ActivityLog = new ActivityLog();
							ActivityLog.SQLType = "Update";
							ActivityLog.TableName = "tbldefCards";
							ActivityLog.SQL = text;
							ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
							ActivityLog.FormAction = "Update";
							ActivityLog.LogRef = Conversions.ToString(num5);
							ActivityLog.RefType = "Card ID";
							UtilityDAL.BuildActivityLog(ActivityLog, sqlTransaction);
						}
						num2++;
					}
				}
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

	public bool isvalidAlternateCardNo(string AlternateCardNo, SqlTransaction trans)
	{
		try
		{
			string commandText = "select count(*) from tbldefcards where alternate_card_No='" + AlternateCardNo + "'";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			if (num > 0)
			{
				return false;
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

	public bool DeactivateCard(ArrayList arrList)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				int num = arrList.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					GiftCard giftCard = (GiftCard)arrList[num2];
					string text = "UPDATE tbldefcards SET IsActive= 1  WHERE id=" + Conversions.ToString(giftCard.GiftCardID) + "";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					giftCard.ActivityLog.ShopID = -1;
					giftCard.ActivityLog.SQL = text;
					giftCard.ActivityLog.SQLType = "Update";
					giftCard.ActivityLog.TableName = "tbldefcards";
					UtilityDAL.BuildSQLLog(giftCard.ActivityLog, sqlTransaction);
					num2++;
				}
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
				throw ex4;
			}
			finally
			{
				sqlConnection.Close();
				SqlDataAdapter sqlDataAdapter = null;
			}
		}
	}

	public bool ActivateCard(ArrayList arrList)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				int num = arrList.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					GiftCard giftCard = (GiftCard)arrList[num2];
					string text = "UPDATE tbldefcards SET IsActive= 0  WHERE id=" + Conversions.ToString(giftCard.GiftCardID) + "";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					giftCard.ActivityLog.ShopID = -1;
					giftCard.ActivityLog.SQL = text;
					giftCard.ActivityLog.SQLType = "Update";
					giftCard.ActivityLog.TableName = "tbldefcards";
					UtilityDAL.BuildSQLLog(giftCard.ActivityLog, sqlTransaction);
					num2++;
				}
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
				throw ex4;
			}
			finally
			{
				sqlConnection.Close();
				SqlDataAdapter sqlDataAdapter = null;
			}
		}
	}
}
