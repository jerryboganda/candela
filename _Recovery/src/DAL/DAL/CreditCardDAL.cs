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
public class CreditCardDAL
{
	[DebuggerNonUserCode]
	public CreditCardDAL()
	{
	}

	public bool IsValidateForSave(CreditCard objCreditCard)
	{
		try
		{
			string commandText = "SELECT     credit_card_id AS [Credit Card ID], field_name AS [Credit Card Name], field_code AS [Credit Card Code], sort_order AS [Sort Order],  comments AS Comments, readonly AS [Read Only]FROM         tblDefCreditCards  WHERE field_name = N'" + objCreditCard.CreditCardName.Replace("'", "''") + "' AND credit_card_id <> '" + Conversions.ToString(objCreditCard.CreditCardID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     credit_card_id AS [Credit Card ID], field_name AS [Credit Card Name], field_code AS [Credit Card Code], sort_order AS [Sort Order],  comments AS Comments, readonly AS [Read Only]FROM         tblDefCreditCards  WHERE field_code = N'" + objCreditCard.CreditCardCode.Replace("'", "''") + "'  AND credit_card_id <> '" + Conversions.ToString(objCreditCard.CreditCardID) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			else if (sqlDataReader.HasRows)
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
	/// <param name="objCreditCard"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(CreditCard objCreditCard)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblSales  WHERE credit_card_id = '" + Conversions.ToString(objCreditCard.CreditCardID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSales)");
				}
			}
			commandText = "SELECT     *   FROM         tblDefShopCreditCards  WHERE credit_card_id = '" + Conversions.ToString(objCreditCard.CreditCardID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefShopCreditCards)");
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

	public bool Add(CreditCard objCreditCard)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefCreditCards ( field_name, field_code, sort_order, comments, readonly, ThirdPartyAccount, EnteredBy, EnteredDate,CardType,FinjaCard)  VALUES ( N'" + objCreditCard.CreditCardName.Trim().Replace("'", "''"), "', N'"), objCreditCard.CreditCardCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objCreditCard.SortOrder)), "', N'"), objCreditCard.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objCreditCard.ISReadonly != null, "ReadOnly", "")), "', '"), objCreditCard.ThirdPartyAccount.Replace("'", "''").Trim()), "', "), objCreditCard.EnteredBy), ", GetDate(),"), objCreditCard.CardType), ","), Interaction.IIf(objCreditCard.FinjaCard, 1, 0)), ") "), " Select Ident_Current('TblDefCreditCards')"));
			objCreditCard.CreditCardID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefCreditCards ( credit_card_id,field_name, field_code, sort_order, comments, readonly, ThirdPartyAccount, EnteredBy, EnteredDate,CardType,FinjaCard)  VALUES (" + Conversions.ToString(objCreditCard.CreditCardID), ", N'"), objCreditCard.CreditCardName.Trim().Replace("'", "''")), "', N'"), objCreditCard.CreditCardCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objCreditCard.SortOrder)), "', N'"), objCreditCard.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objCreditCard.ISReadonly != null, "ReadOnly", "")), "', '"), objCreditCard.ThirdPartyAccount.Replace("'", "''").Trim()), "', "), objCreditCard.EnteredBy), ", GetDate(),"), objCreditCard.CardType), ","), Interaction.IIf(objCreditCard.FinjaCard, 1, 0)), ") "));
			objCreditCard.ActivityLog.SQLType = "INSERT";
			objCreditCard.ActivityLog.TableName = "TblDefCreditCards";
			objCreditCard.ActivityLog.SQL = commandText;
			objCreditCard.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCreditCard.ActivityLog, sqlTransaction);
			objCreditCard.ActivityLog.FormAction = "Save";
			objCreditCard.ActivityLog.LogRef = Conversions.ToString(objCreditCard.CreditCardID);
			objCreditCard.ActivityLog.RefType = "Credit Card ID";
			UtilityDAL.BuildActivityLog(objCreditCard.ActivityLog, sqlTransaction);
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
	/// <param name="objCreditCard"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(CreditCard objCreditCard)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE TblDefCreditCards SET  field_name = N'" + objCreditCard.CreditCardName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objCreditCard.CreditCardCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objCreditCard.SortOrder)), "',  "), " comments = N'"), objCreditCard.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objCreditCard.ISReadonly != null, "ReadOnly", "")), "' ,"), " ThirdPartyAccount =  N'"), objCreditCard.ThirdPartyAccount.Replace("'", "''").Trim()), "' ,"), " EditedBy= "), objCreditCard.EditedBy), ", "), " EditedDate= GetDate() "), " ,CardType = "), objCreditCard.CardType), ""), " ,FinjaCard = "), Interaction.IIf(objCreditCard.FinjaCard, 1, 0)), ""), " WHERE credit_card_id = "), objCreditCard.CreditCardID));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objCreditCard.ActivityLog.SQLType = "UPDATE";
			objCreditCard.ActivityLog.TableName = "TblDefCreditCards";
			objCreditCard.ActivityLog.SQL = text;
			objCreditCard.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCreditCard.ActivityLog, sqlTransaction);
			objCreditCard.ActivityLog.FormAction = "Update";
			objCreditCard.ActivityLog.LogRef = Conversions.ToString(objCreditCard.CreditCardID);
			objCreditCard.ActivityLog.RefType = "Credit Card ID";
			UtilityDAL.BuildActivityLog(objCreditCard.ActivityLog, sqlTransaction);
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

	public bool Deleted(CreditCard objCreditCard)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefCreditCards  WHERE credit_card_id = " + Conversions.ToString(objCreditCard.CreditCardID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objCreditCard.ActivityLog.SQLType = "DELETE";
			objCreditCard.ActivityLog.TableName = "TblDefCreditCards";
			objCreditCard.ActivityLog.SQL = text;
			objCreditCard.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCreditCard.ActivityLog, sqlTransaction);
			objCreditCard.ActivityLog.FormAction = "Delete";
			objCreditCard.ActivityLog.LogRef = Conversions.ToString(objCreditCard.CreditCardID);
			objCreditCard.ActivityLog.RefType = "Credit Card ID";
			UtilityDAL.BuildActivityLog(objCreditCard.ActivityLog, sqlTransaction);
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
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition.Trim(), "", TextCompare: true) == 0))) ? ("SELECT     a.credit_card_id AS [Credit Card ID], field_name AS [Credit Card Name], field_code AS [Credit Card Code], a.sort_order AS [Sort Order],  a.comments AS Comments, a.readonly AS [Read Only], a.ThirdPartyAccount as [Third Party Account],  EnteredUser.user_name AS [Entered By],a.EnteredDate,EditedUser.user_name AS [Edited By],a.EditedDate,a.CardType as [CardTypeId],isnull(ctcCardType.engl_us,'') as [CardType],FinjaCard  FROM         tblDefCreditCards as a INNER JOIN tblDefShopCreditCards  as b on  a.Credit_card_id = b.Credit_card_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = a.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = a.editedby  Left Outer Join (Select cboID, engl_us from cboTableCollection Where CboTableName = 'CardType' ) ctcCardType on ctcCardType.cboID = a.CardType  WHERE b.Shop_id = " + strCondition + " ORDER BY [Sort Order], [Credit Card Name]") : "SELECT     credit_card_id AS [Credit Card ID], field_name AS [Credit Card Name], field_code AS [Credit Card Code], sort_order AS [Sort Order],  comments AS Comments, readonly AS [Read Only], ThirdPartyAccount as [Third Party Account],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate,CardType as [CardTypeId],isnull(ctcCardType.engl_us,'') as [CardType],FinjaCard  FROM         tblDefCreditCards  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefCreditCards.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefCreditCards.editedby  Left Outer Join (Select cboID, engl_us from cboTableCollection Where CboTableName = 'CardType' ) ctcCardType on ctcCardType.cboID = tblDefCreditCards.CardType  ORDER BY [Sort Order], [Credit Card Name]");
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCreditCardList.ToString());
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

	public DataTable GetCreditCards(string mode, int SaleId = 0, int ShopId = 0, int GroupType = 0)
	{
		DataTable dataTable = new DataTable();
		try
		{
			string strSql = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Save", TextCompare: true) == 0) ? ((!((GroupType == 1) | (GroupType == 2))) ? ("select tblDefCreditCards.Credit_card_id [CreditCardId], field_name [Credit Card], 0.0000 [Amount],'' [Ref No],tblDefCreditCards.CardType,'' as CardNo,'' as CardHolderName,FinjaCard from tblDefCreditCards  INNER JOIN tblDefShopCreditCards on  tblDefShopCreditCards.Credit_card_id = tblDefCreditCards.Credit_card_id  Where tblDefShopCreditCards.Shop_ID =  " + Conversions.ToString(ShopId)) : "select Credit_card_id [CreditCardId], field_name [Credit Card], 0.0000 [Amount],'' [Ref No],CardType,'' as CardNo,'' as CardHolderName,FinjaCard from tblDefCreditCards") : ((!((GroupType == 1) | (GroupType == 2))) ? ("SELECT     tblDefCreditCards.credit_card_id AS CreditCardId, tblDefCreditCards.field_name AS [Credit Card], ISNULL(CT.TenderAmount, 0) AS Amount, isNull(RefNo,'') [Ref No]  , tblDefCreditCards.CardType,CT.CardNo,CT.CardHolderName,FinjaCard   FROM         tblDefCreditCards LEFT OUTER JOIN  (select TenderID, TenderAmount, RefNo,CardNo,CardHolderName from tblSalesCashTenders WHERE     (tblSalesCashTenders.SaleID = " + Conversions.ToString(SaleId) + ") AND (tblSalesCashTenders.ShopID = " + Conversions.ToString(ShopId) + ")) ct  ON tblDefCreditCards.credit_card_id = CT.TenderID  INNER JOIN tblDefShopCreditCards on  tblDefShopCreditCards.Credit_card_id = tblDefCreditCards.Credit_card_id  Where tblDefShopCreditCards.Shop_ID = " + Conversions.ToString(ShopId)) : ("SELECT     tblDefCreditCards.credit_card_id AS CreditCardId, tblDefCreditCards.field_name AS [Credit Card], ISNULL(CT.TenderAmount, 0) AS Amount, isNull(RefNo,'') [Ref No]  , tblDefCreditCards.CardType,CT.CardNo,CT.CardHolderName,FinjaCard   FROM         tblDefCreditCards LEFT OUTER JOIN  (select TenderID, TenderAmount, RefNo,CardNo,CardHolderName from tblSalesCashTenders WHERE     (tblSalesCashTenders.SaleID = " + Conversions.ToString(SaleId) + ") AND (tblSalesCashTenders.ShopID = " + Conversions.ToString(ShopId) + ")) ct  ON tblDefCreditCards.credit_card_id = CT.TenderID ")));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetCardType(string strCondition = "")
	{
		try
		{
			string selectCommandText = " select cboID, engl_us [ENGL_US]  FROM cboTableCollection  WHERE (CboTableName = 'CardType') order by engl_us ";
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

	public DataTable GetAllCardType()
	{
		try
		{
			string empty = string.Empty;
			empty = "  select CboTableName,CboID,ENGL_US,Comments from cboTableCollection where CboTableName = 'CreditCardType'";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			if (dataTable != null)
			{
				return dataTable;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
