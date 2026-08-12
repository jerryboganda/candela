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
public class ShopAccountClosingDAL
{
	[DebuggerNonUserCode]
	public ShopAccountClosingDAL()
	{
	}

	public bool Add(ShopOpeningBalance objShopOpeningBalance)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			bool flag = false;
			try
			{
				flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			string text;
			if (!flag)
			{
				text = "INSERT INTO tblDefShopOpenBalance (Dated, closing_balance, shop_id, cash_difference, Comments,  Frenchise_Closing_PayableTo_HO, transaction_time)  VALUES ('" + Conversions.ToString(objShopOpeningBalance.Dated) + "', " + Conversions.ToString(objShopOpeningBalance.ClosingBalance) + ", " + Conversions.ToString(objShopOpeningBalance.ShopID) + ", " + Conversions.ToString(objShopOpeningBalance.CashDifference) + ", '" + objShopOpeningBalance.Comments + "', " + Conversions.ToString(objShopOpeningBalance.FranchiseClosingPayableToHO) + ", '" + Conversions.ToString(objShopOpeningBalance.TransactionTime) + "') SELECT Ident_Current('tblDefShopOpenBalance')";
				objShopOpeningBalance.ShopOpenBalanceID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblDefShopOpenBalance", "shop_open_balance_id", objShopOpeningBalance.ShopID, sqlTransaction);
				text = "INSERT INTO tblDefShopOpenBalance (shop_open_balance_id , Dated, closing_balance, shop_id, cash_difference, Comments,  Frenchise_Closing_PayableTo_HO, transaction_time)  VALUES (" + Conversions.ToString(maxID) + ", '" + Conversions.ToString(objShopOpeningBalance.Dated) + "', " + Conversions.ToString(objShopOpeningBalance.ClosingBalance) + ", " + Conversions.ToString(objShopOpeningBalance.ShopID) + ", " + Conversions.ToString(objShopOpeningBalance.CashDifference) + ", '" + objShopOpeningBalance.Comments + "', " + Conversions.ToString(objShopOpeningBalance.FranchiseClosingPayableToHO) + ", '" + Conversions.ToString(objShopOpeningBalance.TransactionTime) + "')";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objShopOpeningBalance.ActivityLog.SQLType = "INSERT";
			objShopOpeningBalance.ActivityLog.TableName = "tblDefShopOpenBalance";
			objShopOpeningBalance.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objShopOpeningBalance.ActivityLog, sqlTransaction);
			objShopOpeningBalance.ActivityLog.FormAction = "Save";
			UtilityDAL.BuildActivityLog(objShopOpeningBalance.ActivityLog, sqlTransaction);
			IntegrationDAL integrationDAL = new IntegrationDAL();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0 && !integrationDAL.funGLShopClosingEntry(sqlTransaction, objShopOpeningBalance.ShopID))
			{
				throw new Exception("Transaction Failed");
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			sqlTransaction.Rollback();
			throw ex6;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="objShopOpeningBalance"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(ShopOpeningBalance objShopOpeningBalance)
	{
		bool result = default(bool);
		return result;
	}

	public bool Deleted(ShopOpeningBalance objShopOpeningBalance)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		IntegrationDAL integrationDAL = new IntegrationDAL();
		bool result = default(bool);
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) != 0 || integrationDAL.funDelGLShopClosing(sqlTransaction, objShopOpeningBalance.SDRRefID))
			{
				string text = "DELETE FROM TblDefShopOpenBalance  WHERE shop_open_balance_id = (SELECT shop_open_balance_id FROM TblDefShopOpenBalance  WHERE shop_id = " + Conversions.ToString(objShopOpeningBalance.ShopID) + " AND transaction_time = (SELECT MAX(transaction_time) FROM TblDefShopOpenBalance  WHERE shop_id = " + Conversions.ToString(objShopOpeningBalance.ShopID) + "))  AND shop_id = " + Conversions.ToString(objShopOpeningBalance.ShopID);
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
				objShopOpeningBalance.ActivityLog.SQLType = "DELETE";
				objShopOpeningBalance.ActivityLog.TableName = "TblDefShopOpenBalance";
				objShopOpeningBalance.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objShopOpeningBalance.ActivityLog, sqlTransaction);
				objShopOpeningBalance.ActivityLog.FormAction = "Delete";
				UtilityDAL.BuildActivityLog(objShopOpeningBalance.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				result = true;
				return result;
			}
			sqlTransaction.Rollback();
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
		return result;
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT shop_open_balance_id [Closing ID], Dated [Closing Date], frenchise_closing_payableTo_Ho [Franchise Balance], closing_balance [Closing Balance],  Cash_Difference [Cash Difference], comments [Comments]  FROM TblDefShopOpenBalance  WHERE shop_id = " + Conversions.ToString(Conversions.ToInteger(strCondition)) + " ORDER BY Dated desc, shop_open_balance_id";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString());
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

	public double OpeningPayableToHO()
	{
		return 0.0;
	}

	public double GetTotalTransactionValue(int ShopId, DateTime dtNewClosingDate)
	{
		DateTime lastClosingDate = new ShopAccountTransactionDAL().GetLastClosingDate(ShopId, DateTime.MinValue, global::Utility.Utility.GetSystemConfigurationValue("Shift Type"));
		try
		{
			double result;
			if (DateTime.Compare(lastClosingDate, DateTime.MinValue) == 0)
			{
				result = Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(commandText: (DateTime.Compare(dtNewClosingDate, DateTime.MinValue) != 0) ? ("SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  WHERE b.shop_id = " + Conversions.ToString(ShopId) + " AND (isCreditSales IS NULL) AND b.transaction_date <= '" + Conversions.ToString(dtNewClosingDate) + "'  GROUP BY shop_id ") : ("SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  WHERE b.shop_id = " + Conversions.ToString(ShopId) + " AND (isCreditSales IS NULL)  GROUP BY shop_id "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null)));
			}
			else
			{
				if (DateTime.Compare(dtNewClosingDate, DateTime.MinValue) == 0)
				{
					return -1000001.0;
				}
				if (DateTime.Compare(lastClosingDate, dtNewClosingDate) >= 0)
				{
					return -1000002.0;
				}
				string commandText = "SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  WHERE b.shop_id = " + Conversions.ToString(ShopId) + " AND (isCreditSales IS NULL)  AND b.transaction_date > '" + Conversions.ToString(lastClosingDate) + "' AND b.transaction_date <= '" + Conversions.ToString(dtNewClosingDate) + "'  GROUP BY shop_id ";
				result = Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetCustomerBalance(int ShopId, DateTime dtNewClosingDate)
	{
		string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift_Type");
		try
		{
			DateTime lastClosingDate = new ShopAccountTransactionDAL().GetLastClosingDate(ShopId, DateTime.MinValue, systemConfigurationValue);
			if (DateTime.Compare(lastClosingDate, DateTime.MinValue) != 0)
			{
				if (DateTime.Compare(dtNewClosingDate, DateTime.MinValue) != 0)
				{
					string commandText = "SELECT IsNull(SUM(amount), 0) AS total_receipts From tblMemberReceipts WHERE  (transaction_type = 'CustReceipt') AND (transaction_time  > '" + Conversions.ToString(lastClosingDate) + "') and transaction_time <='" + Conversions.ToString(dtNewClosingDate) + "' ";
					double num = Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
					commandText = "SELECT IsNull(SUM(amount), 0) AS total_payments From tblMemberReceipts WHERE  (transaction_type = 'CustPayment')  AND (transaction_time  > '" + Conversions.ToString(lastClosingDate) + "') and transaction_time <='" + Conversions.ToString(dtNewClosingDate) + "' ";
					return num - Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
				}
				return 0.0;
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetTotalCreditValue(int ShopId, DateTime dtNewClosingDate)
	{
		string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift Type");
		try
		{
			DateTime lastClosingDate = new ShopAccountTransactionDAL().GetLastClosingDate(ShopId, dtNewClosingDate, systemConfigurationValue);
			double result = default(double);
			if (DateTime.Compare(lastClosingDate, DateTime.MinValue) == 0)
			{
				result = Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(commandText: (DateTime.Compare(dtNewClosingDate, DateTime.MinValue) == 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  Where b.shop_id = " + Conversions.ToString(ShopId), " and b.account_id  in "), " (select account_id from tblDefAccountHeads "), " where field_name in "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Day", TextCompare: true) == 0, "('Credit Card','Bank Cheque')", "('Credit Card')")), ") "), " And b.transaction_date <= '"), dtNewClosingDate), "' "), " group by shop_id ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  Where b.shop_id = " + Conversions.ToString(ShopId), " and b.account_id  in "), " (select account_id from tblDefAccountHeads "), " where field_name in "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Day", TextCompare: true) == 0, "('Credit Card','Bank Cheque')", "('Credit Card')")), ") "), " group by shop_id ")), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null)));
			}
			else if (DateTime.Compare(lastClosingDate, DateTime.MinValue) != 0)
			{
				if (DateTime.Compare(dtNewClosingDate, DateTime.MinValue) == 0)
				{
					return -1000001.0;
				}
				if (DateTime.Compare(lastClosingDate, dtNewClosingDate) >= 0)
				{
					return -1000002.0;
				}
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  Where b.shop_id = " + Conversions.ToString(ShopId), " and b.account_id  in "), " (select account_id from tblDefAccountHeads "), " where field_name in "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Day", TextCompare: true) == 0, "('Credit Card','Bank Cheque')", "('Credit Card')")), ") "), " And b.transaction_date > '"), lastClosingDate), "' and b.transaction_date <= '"), dtNewClosingDate), "' "), " group by shop_id "));
				result = Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public ShopOpeningBalance GetShopClosingBalance(int ShopId, DateTime dtNewClosingDate)
	{
		string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift Type");
		ShopOpeningBalance shopOpeningBalance = new ShopOpeningBalance();
		DateTime lastClosingDate = new ShopAccountTransactionDAL().GetLastClosingDate(ShopId, dtNewClosingDate, systemConfigurationValue);
		ShopOpeningBalance result = default(ShopOpeningBalance);
		try
		{
			double customerBalance = default(double);
			if (DateTime.Compare(lastClosingDate, DateTime.MinValue) != 0)
			{
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(DateTime.Compare(dtNewClosingDate, lastClosingDate) > 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectLessEqual(dtNewClosingDate, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Day", TextCompare: true) == 0, DateTime.Now.Date, DateTime.Now), TextCompare: true))))
				{
					double totalTransactionValue = GetTotalTransactionValue(ShopId, dtNewClosingDate);
					if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableCustomerModule"), "", TextCompare: true) == 0, 0, global::Utility.Utility.GetSystemConfigurationValue("IsEnableCustomerModule"))))
					{
						customerBalance = GetCustomerBalance(ShopId, dtNewClosingDate);
					}
					double totalCreditValue = GetTotalCreditValue(ShopId, dtNewClosingDate);
					double closingBalance = default(double);
					if ((totalCreditValue != -1000001.0) & (totalCreditValue != -1000002.0))
					{
						closingBalance = new ShopAccountTransactionDAL().GetLastClosingBalance(ShopId, dtNewClosingDate).ClosingBalance;
					}
					shopOpeningBalance.ClosingBalance = closingBalance + totalTransactionValue + customerBalance - totalCreditValue;
					shopOpeningBalance.IsValidToCloseAccount = true;
				}
				else if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(lastClosingDate, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Day", TextCompare: true) == 0, DateTime.Now.Date, DateTime.Now), TextCompare: true))
				{
				}
				goto IL_02e0;
			}
			if (DateTime.Compare(lastClosingDate, DateTime.MinValue) != 0)
			{
				goto IL_02e0;
			}
			string commandText = "SELECT min(b.transaction_date) AS StartingDate  FROM tblAccountTransactions b  Where b.shop_id = " + Conversions.ToString(ShopId) + " group by shop_id ";
			DateTime t = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (DateTime.Compare(t, DateTime.MinValue) != 0 && DateTime.Compare(t, lastClosingDate) <= 0 && DateTime.Compare(DateTime.Now.Date, lastClosingDate) >= 0)
			{
				double totalTransactionValue = GetTotalTransactionValue(ShopId, lastClosingDate);
				if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsEnableCustomerModule"), "", TextCompare: true) == 0, 0, global::Utility.Utility.GetSystemConfigurationValue("IsEnableCustomerModule"))))
				{
					customerBalance = GetCustomerBalance(ShopId, lastClosingDate);
				}
				double totalCreditValue = GetTotalCreditValue(ShopId, lastClosingDate);
				if ((totalCreditValue != -1000001.0) & (totalCreditValue != -1000002.0))
				{
					double closingBalance = new ShopAccountTransactionDAL().GetLastClosingBalance(ShopId, DateTime.MinValue).ClosingBalance;
					shopOpeningBalance.ClosingBalance = closingBalance + (totalTransactionValue - totalCreditValue) + customerBalance;
					shopOpeningBalance.IsValidToCloseAccount = true;
				}
				goto IL_02e0;
			}
			goto end_IL_0025;
			IL_02e0:
			result = shopOpeningBalance;
			return result;
			end_IL_0025:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
