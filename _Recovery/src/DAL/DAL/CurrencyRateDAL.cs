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
public class CurrencyRateDAL
{
	[DebuggerNonUserCode]
	public CurrencyRateDAL()
	{
	}

	public bool IsValidateForSave(CurrencyRates objCurrencyRates)
	{
		try
		{
			string commandText = "SELECT     Currency_Id FROM    tblCurrencyRates  WHERE Currency_Id = N'" + Conversions.ToString(objCurrencyRates.CurrencyID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				commandText = "SELECT End_date  FROM tblCurrencyRates  where Currency_Id = " + Conversions.ToString(objCurrencyRates.CurrencyID) + "  AND Convert(datetime,'" + Strings.Format(objCurrencyRates.StartDate, "dd-MMM-yyyy hh:mm tt") + "',108)  <= Start_Date  ";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgStartDateCurrency);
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

	public bool IsValidateForUpdate(CurrencyRates objCurrencyRates)
	{
		try
		{
			string commandText = "SELECT End_date  FROM tblCurrencyRates  where Currency_Id = " + Conversions.ToString(objCurrencyRates.CurrencyID) + "  AND Convert(datetime,'" + Strings.Format(objCurrencyRates.StartDate, "dd-MMM-yyyy hh:mm tt") + "',108)  < Start_Date  ";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Start date of new price should be greater than Start Date of old price");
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

	public bool Add(CurrencyRates objCurrencyRates)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblCurrencyRates SET  End_date = Convert(datetime,'" + Strings.Format(objCurrencyRates.StartDate.AddDays(-1.0), "dd-MMM-yyyy") + "',108)  WHERE End_date IS\tNULL AND Currency_Id = '" + Conversions.ToString(objCurrencyRates.CurrencyID) + "' ";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objCurrencyRates.ActivityLog.SQLType = "UPDATE";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCurrencyRates.ActivityLog, sqlTransaction);
			text = "update tblcurrencyrates set  end_date = '" + Strings.Format(objCurrencyRates.StartDate.AddDays(-1.0), "yyyy-MM-dd HH:mm:ss") + "' where end_date is null and currency_id = '" + Conversions.ToString(objCurrencyRates.CurrencyID) + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objCurrencyRates.ActivityLog.SQLType = "UPDATE";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCurrencyRates.ActivityLog, sqlTransaction);
			text = "INSERT INTO tblCurrencyRates ( Currency_Id, Base_to_Currency, Exchange_Rate, Start_Date, End_date, last_updated)  VALUES ( N'" + Conversions.ToString(objCurrencyRates.CurrencyID) + "', N'" + Conversions.ToString(objCurrencyRates.BaseToCurrency) + "', N'" + Conversions.ToString(objCurrencyRates.ExchangeRate) + "', Convert(datetime,'" + Strings.Format(objCurrencyRates.StartDate, "dd-MMM-yyyy") + "',108), NULL , N'" + objCurrencyRates.lastUpdated.ToString("dd-MMM-yyyy") + "')  Select Ident_Current('tblCurrencyRates')";
			objCurrencyRates.CurrencyRateID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			text = "INSERT INTO tblCurrencyRates (Currency_Rate_Id, Currency_Id, Base_to_Currency, Exchange_Rate, Start_Date, End_date, last_updated)  VALUES ( " + Conversions.ToString(objCurrencyRates.CurrencyRateID) + ", N'" + Conversions.ToString(objCurrencyRates.CurrencyID) + "' , N'" + Conversions.ToString(objCurrencyRates.BaseToCurrency) + "', N'" + Conversions.ToString(objCurrencyRates.ExchangeRate) + "', Convert(datetime, '" + Strings.Format(objCurrencyRates.StartDate, "dd-MMM-yyyy") + "',108), NULL, N'" + objCurrencyRates.lastUpdated.ToString("dd-MMM-yyyy") + "') ";
			objCurrencyRates.ActivityLog.SQLType = "INSERT";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCurrencyRates.ActivityLog, sqlTransaction);
			text = "insert into tblcurrencyrates (currency_rate_id, currency_id, base_to_currency, exchange_rate, start_date, end_date, last_updated,candela_client_id)  values ( " + Conversions.ToString(objCurrencyRates.CurrencyRateID) + ", '" + Conversions.ToString(objCurrencyRates.CurrencyID) + "' , '" + Conversions.ToString(objCurrencyRates.BaseToCurrency) + "', '" + Conversions.ToString(objCurrencyRates.ExchangeRate) + "', '" + Strings.Format(objCurrencyRates.StartDate, "yyyy-MM-dd HH:mm:ss") + "', NULL, '" + objCurrencyRates.lastUpdated.ToString("yyyy-MM-dd HH:mm:ss") + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
			objCurrencyRates.ActivityLog.SQLType = "INSERT";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCurrencyRates.ActivityLog, sqlTransaction);
			objCurrencyRates.ActivityLog.FormAction = "Save";
			objCurrencyRates.ActivityLog.LogRef = Conversions.ToString(objCurrencyRates.CurrencyRateID);
			objCurrencyRates.ActivityLog.RefType = "CurrencyRate ID";
			UtilityDAL.BuildActivityLog(objCurrencyRates.ActivityLog, sqlTransaction);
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
	/// <param name="objCurrencyRates"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(CurrencyRates objCurrencyRates)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblCurrencyRates SET  Currency_Id = N'" + Conversions.ToString(objCurrencyRates.CurrencyID) + "',  Base_to_Currency = N'" + Conversions.ToString(objCurrencyRates.BaseToCurrency) + "',  Exchange_Rate = '" + Conversions.ToString(objCurrencyRates.ExchangeRate) + "',   Start_Date = Convert(datetime,'" + Strings.Format(objCurrencyRates.StartDate, "dd-MMM-yyyy") + "',108),  last_updated = '" + objCurrencyRates.lastUpdated.ToString("dd-MMM-yyyy") + "'  WHERE Currency_Rate_Id = " + Conversions.ToString(objCurrencyRates.CurrencyRateID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objCurrencyRates.ActivityLog.SQLType = "UPDATE";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCurrencyRates.ActivityLog, sqlTransaction);
			text = "update tblcurrencyrates set  currency_id = '" + Conversions.ToString(objCurrencyRates.CurrencyID) + "',  base_to_currency = '" + Conversions.ToString(objCurrencyRates.BaseToCurrency) + "',  exchange_rate = '" + Conversions.ToString(objCurrencyRates.ExchangeRate) + "',   start_date = '" + Strings.Format(objCurrencyRates.StartDate, "yyyy-MM-dd HH:mm:ss") + "',  last_updated = '" + objCurrencyRates.lastUpdated.ToString("yyyy-MM-dd HH:mm:ss") + "'  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and currency_rate_id = " + Conversions.ToString(objCurrencyRates.CurrencyRateID);
			objCurrencyRates.ActivityLog.SQLType = "UPDATE";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCurrencyRates.ActivityLog, sqlTransaction);
			objCurrencyRates.ActivityLog.FormAction = "Update";
			objCurrencyRates.ActivityLog.LogRef = Conversions.ToString(objCurrencyRates.CurrencyRateID);
			objCurrencyRates.ActivityLog.RefType = "CurrencyRate ID";
			UtilityDAL.BuildActivityLog(objCurrencyRates.ActivityLog, sqlTransaction);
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

	public bool Deleted(CurrencyRates objCurrencyRates)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE from tblCurrencyRates  where Currency_Rate_Id = " + Conversions.ToString(objCurrencyRates.CurrencyRateID) + " ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objCurrencyRates.ActivityLog.SQLType = "DELETE";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCurrencyRates.ActivityLog, sqlTransaction);
			text = "delete from tblcurrencyrates  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and currency_rate_id = " + Conversions.ToString(objCurrencyRates.CurrencyRateID) + " ";
			objCurrencyRates.ActivityLog.SQLType = "DELETE";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCurrencyRates.ActivityLog, sqlTransaction);
			text = "UPDATE tblCurrencyRates SET  End_date = NULL  WHERE Currency_Rate_Id = (SELECT MAX(Currency_Rate_Id) FROM tblCurrencyRates  WHERE Currency_Id = " + Conversions.ToString(objCurrencyRates.CurrencyID) + ")";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objCurrencyRates.ActivityLog.SQLType = "Update";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCurrencyRates.ActivityLog, sqlTransaction);
			text = "update tblcurrencyrates set  end_date = null  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and currency_rate_id = (select max(currency_rate_id) from tblcurrencyrates  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and currency_id = " + Conversions.ToString(objCurrencyRates.CurrencyID) + ")";
			objCurrencyRates.ActivityLog.SQLType = "Update";
			objCurrencyRates.ActivityLog.TableName = "tblCurrencyRates";
			objCurrencyRates.ActivityLog.SQL = text;
			objCurrencyRates.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objCurrencyRates.ActivityLog, sqlTransaction);
			objCurrencyRates.ActivityLog.FormAction = "Delete";
			objCurrencyRates.ActivityLog.LogRef = Conversions.ToString(objCurrencyRates.CurrencyRateID);
			objCurrencyRates.ActivityLog.RefType = "Currency Rate ID";
			UtilityDAL.BuildActivityLog(objCurrencyRates.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT    Currency_Rate_Id [CurrencyRate ID], Currency_Id [Currency ID],round(Base_to_Currency,6) [Base To Currency], Exchange_Rate [Exchange Rate], Start_Date [Start Date], End_date [End Date],last_updated [last_updated]  FROM         tblCurrencyRates  WHERE End_date IS\tNULL  ORDER BY Currency_Rate_Id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCurrencyNames.ToString());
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

	public DataTable ShowRateHistory(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT  Currency_Rate_Id [CurrencyRate ID], Currency_Id [Currency ID],Base_to_Currency [Base To Currency], Exchange_Rate [Exchange Rate], Start_Date [Start Date], End_date [End Date],last_updated [last_updated]  FROM tblCurrencyRates  ORDER BY Currency_Rate_Id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCurrencyNames.ToString());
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
