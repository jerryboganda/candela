using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class AccountHeadDAL
{
	[DebuggerNonUserCode]
	public AccountHeadDAL()
	{
	}

	public bool IsValidateForSave(AccountHead objAccountHead)
	{
		try
		{
			string commandText = "SELECT       field_code FROM         tblDefAccountHeads  WHERE field_name = N'" + objAccountHead.AccountName.Replace("'", "''") + "' AND account_id <> '" + Conversions.ToString(objAccountHead.AccountID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     field_code FROM         tblDefAccountHeads  WHERE field_code = N'" + objAccountHead.AccountCode.Replace("'", "''") + "'  AND account_id <> '" + Conversions.ToString(objAccountHead.AccountID) + "'";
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

	public bool IsValidateForDelete(AccountHead objAccountHead)
	{
		try
		{
			string commandText = "SELECT     *   FROM tblAccountTransactions  WHERE account_id = '" + Conversions.ToString(objAccountHead.AccountID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblAccountTransactions)");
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

	public bool Add(AccountHead objAccountHead)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblDefAccountHeads ( field_name, field_code, account_type, sort_order, comments,GL_Account_num,EnteredDate,EnteredBy)  VALUES ( N'" + objAccountHead.AccountName.Trim().Replace("'", "''") + "', N'" + objAccountHead.AccountCode.Trim().Replace("'", "''") + "', '" + objAccountHead.AccountType + "', '" + Conversions.ToString(objAccountHead.SortOrder) + "', N'" + objAccountHead.Comments.Trim().Replace("'", "''") + "'," + Conversions.ToString(objAccountHead.GL_Account_no) + ",GetDate()," + Conversions.ToString(objAccountHead.EnteredBy) + ")  Select Ident_Current('tblDefAccountHeads')";
			objAccountHead.AccountID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefAccountHeads (account_id, field_name, field_code, account_type, sort_order, comments,GL_Account_num,EnteredDate,EnteredBy)  VALUES ( " + Conversions.ToString(objAccountHead.AccountID) + ",N'" + objAccountHead.AccountName.Trim().Replace("'", "''") + "', N'" + objAccountHead.AccountCode.Trim().Replace("'", "''") + "', '" + objAccountHead.AccountType + "', '" + Conversions.ToString(objAccountHead.SortOrder) + "', N'" + objAccountHead.Comments.Trim().Replace("'", "''") + "'," + Conversions.ToString(objAccountHead.GL_Account_no) + ", GetDate() ," + Conversions.ToString(objAccountHead.EnteredBy) + ") ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) == 0)
			{
				AddShopAccount(sqlTransaction, objAccountHead);
			}
			objAccountHead.ActivityLog.SQLType = "INSERT";
			objAccountHead.ActivityLog.TableName = "tblDefAccountHeads";
			objAccountHead.ActivityLog.SQL = commandText;
			objAccountHead.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAccountHead.ActivityLog, sqlTransaction);
			objAccountHead.ActivityLog.FormAction = "Save";
			objAccountHead.ActivityLog.LogRef = Conversions.ToString(objAccountHead.AccountID);
			objAccountHead.ActivityLog.RefType = "Account ID";
			UtilityDAL.BuildActivityLog(objAccountHead.ActivityLog, sqlTransaction);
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
	/// <param name="objAccountHead"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(AccountHead objAccountHead)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefAccountHeads SET  field_name = N'" + objAccountHead.AccountName.Trim().Replace("'", "''") + "',  field_code = N'" + objAccountHead.AccountCode.Trim().Replace("'", "''") + "',  account_type = '" + objAccountHead.AccountType + "',   sort_order = '" + Conversions.ToString(objAccountHead.SortOrder) + "',   comments = N'" + objAccountHead.Comments.Trim().Replace("'", "''") + "' , GL_Account_num=" + Conversions.ToString(objAccountHead.GL_Account_no) + " , EditedDate= GetDate(), EditedBy= " + Conversions.ToString(objAccountHead.EditedBy) + " WHERE account_id = " + Conversions.ToString(objAccountHead.AccountID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objAccountHead.ActivityLog.SQLType = "UPDATE";
			objAccountHead.ActivityLog.TableName = "tblDefAccountHeads";
			objAccountHead.ActivityLog.SQL = text;
			objAccountHead.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objAccountHead.ActivityLog, sqlTransaction);
			objAccountHead.ActivityLog.FormAction = "Update";
			objAccountHead.ActivityLog.LogRef = Conversions.ToString(objAccountHead.AccountID);
			objAccountHead.ActivityLog.RefType = "Account ID";
			UtilityDAL.BuildActivityLog(objAccountHead.ActivityLog, sqlTransaction);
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

	public bool Deleted(AccountHead objAccountHead)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblAccountShopBAB  WHERE account_id = " + Conversions.ToString(objAccountHead.AccountID);
			if (objAccountHead.ShopID != -1)
			{
				text = text + " AND shop_id = " + Conversions.ToString(objAccountHead.ShopID);
			}
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objAccountHead.ActivityLog.SQLType = "DELETE";
			objAccountHead.ActivityLog.TableName = "tblAccountShopBAB";
			objAccountHead.ActivityLog.SQL = text;
			objAccountHead.ActivityLog.ShopID = objAccountHead.ShopID;
			UtilityDAL.BuildSQLLog(objAccountHead.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblDefAccountHeads  WHERE account_id = " + Conversions.ToString(objAccountHead.AccountID);
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			objAccountHead.ActivityLog.SQLType = "DELETE";
			objAccountHead.ActivityLog.TableName = "tblDefAccountHeads";
			objAccountHead.ActivityLog.SQL = text;
			objAccountHead.ActivityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(objAccountHead.ActivityLog, sqlTransaction);
			objAccountHead.ActivityLog.FormAction = "Delete";
			objAccountHead.ActivityLog.LogRef = Conversions.ToString(objAccountHead.AccountID);
			objAccountHead.ActivityLog.RefType = "Account ID";
			UtilityDAL.BuildActivityLog(objAccountHead.ActivityLog, sqlTransaction);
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
			string selectCommandText = " SELECT     tblDefAccountHeads.account_id AS [Account ID], tblDefAccountHeads.field_name AS [Account Name], tblDefAccountHeads.field_code AS [Account Code],  tblDefAccountHeads.account_type AS [Account Type], tblDefAccountHeads.sort_order AS [Sort Order], tblDefAccountHeads.comments AS Comments,  tblDefAccountHeads.readonly AS [Read Only], tblDefAccountHeads.GL_Account_num AS [GL Account], tblGlCOAMainSubSubDetail.detail_code,  tblGlCOAMainSubSubDetail.detail_title,  EnteredUser.user_name AS [Entered By], tblDefAccountHeads.EnteredDate,EditedUser.user_name AS [Edited By], tblDefAccountHeads.EditedDate  FROM  tblDefAccountHeads LEFT OUTER JOIN   tblGlCOAMainSubSubDetail ON tblDefAccountHeads.GL_Account_num = tblGlCOAMainSubSubDetail.coa_detail_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefAccountHeads.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefAccountHeads.editedby  ORDER BY [Sort Order], [Account Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString());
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

	private bool AddShopAccount(SqlTransaction trans, AccountHead objAccountHead)
	{
		try
		{
			string commandText = "INSERT INTO tblAccountShopBAB(shop_id, account_id) VALUES(" + Conversions.ToString(objAccountHead.ShopID) + ", " + Conversions.ToString(objAccountHead.AccountID) + ")  Select Ident_Current('tblAccountShopBAB')";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			commandText = "INSERT INTO tblAccountShopBAB(account_shop_BAB_id,shop_id, account_id) VALUES(" + Conversions.ToString(num) + "," + Conversions.ToString(objAccountHead.ShopID) + ", " + Conversions.ToString(objAccountHead.AccountID) + ")";
			objAccountHead.ActivityLog.SQLType = "INSERT";
			objAccountHead.ActivityLog.TableName = "tblAccountShopBAB";
			objAccountHead.ActivityLog.SQL = commandText;
			objAccountHead.ActivityLog.ShopID = objAccountHead.ShopID;
			UtilityDAL.BuildSQLLog(objAccountHead.ActivityLog, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}
}
