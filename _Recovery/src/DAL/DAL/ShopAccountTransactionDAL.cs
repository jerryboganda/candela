using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopAccountTransactionDAL
{
	[DebuggerNonUserCode]
	public ShopAccountTransactionDAL()
	{
	}

	public bool IsValidForDeletion(int intAccountRecordId)
	{
		try
		{
			string selectCommandText = "SELECT ISNULL(sale_id, 0) AS [Sale ID], ISNULL(erf_id, 0) AS [ERF ID],  ISNULL(entity_id, 0) AS [Entity ID] FROM tblAccountTransactions WHERE account_record_id = " + Conversions.ToString(intAccountRecordId);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataTable.Rows[0]["Sale ID"], 0, TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataTable.Rows[0]["ERF ID"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataTable.Rows[0]["Entity ID"], 0, TextCompare: true))))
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

	/// <summary>
	/// </summary>
	/// <param name="objShopAccountTransaction"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Add(ShopAccountTransaction objShopAccountTransaction)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime transactionDate = objShopAccountTransaction.TransactionDate;
			DateTime lastClosingDate = GetLastClosingDate(objShopAccountTransaction.ShopID, DateTime.MinValue, global::Utility.Utility.GetSystemConfigurationValue("Shift Type"));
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
				text = "INSERT INTO tblAccountTransactions(shop_id, account_id, amount,GST, transaction_date, comments,  transaction_time, pos_code, credit_for)  VALUES(" + Conversions.ToString(objShopAccountTransaction.ShopID) + ", " + Conversions.ToString(objShopAccountTransaction.AccountID) + ", " + Conversions.ToString(objShopAccountTransaction.Amount) + ", " + Conversions.ToString(objShopAccountTransaction.GST) + ", '" + Strings.Format(objShopAccountTransaction.TransactionDate, "yyyy-MM-dd hh:mm:ss tt") + "', N'" + objShopAccountTransaction.Comments + "', '" + Strings.Format(objShopAccountTransaction.TransactionTime, "yyyy-MM-dd hh:mm:ss tt") + "', '" + objShopAccountTransaction.PosCode + "', '" + objShopAccountTransaction.CreditFor + "') SELECT Ident_Current('tblAccountTransactions')";
				objShopAccountTransaction.AccountRecordID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_Record_ID", objShopAccountTransaction.ShopID, sqlTransaction);
				text = "INSERT INTO tblAccountTransactions(account_Record_ID , shop_id, account_id, amount,GST, transaction_date, comments,  transaction_time, pos_code, credit_for)  VALUES(" + Conversions.ToString(maxID) + " , " + Conversions.ToString(objShopAccountTransaction.ShopID) + ", " + Conversions.ToString(objShopAccountTransaction.AccountID) + ", " + Conversions.ToString(objShopAccountTransaction.Amount) + ", " + Conversions.ToString(objShopAccountTransaction.GST) + ", '" + Strings.Format(objShopAccountTransaction.TransactionDate, "yyyy-MM-dd hh:mm:ss tt") + "', N'" + objShopAccountTransaction.Comments + "', '" + Strings.Format(objShopAccountTransaction.TransactionTime, "yyyy-MM-dd hh:mm:ss tt") + "', '" + objShopAccountTransaction.PosCode + "', '" + objShopAccountTransaction.CreditFor + "')";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objShopAccountTransaction.ActivityLog.SQLType = "INSERT";
			objShopAccountTransaction.ActivityLog.TableName = "TblAccountTransactions";
			objShopAccountTransaction.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objShopAccountTransaction.ActivityLog, sqlTransaction);
			objShopAccountTransaction.ActivityLog.FormAction = "Save";
			objShopAccountTransaction.ActivityLog.LogRef = Conversions.ToString(objShopAccountTransaction.AccountRecordID);
			objShopAccountTransaction.ActivityLog.RefType = "Account Record ID";
			UtilityDAL.BuildActivityLog(objShopAccountTransaction.ActivityLog, sqlTransaction);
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

	public bool Update(ShopAccountTransaction objShopAccountTransaction)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime transactionDate = objShopAccountTransaction.TransactionDate;
			DateTime lastClosingDate = GetLastClosingDate(objShopAccountTransaction.ShopID, DateTime.MinValue, global::Utility.Utility.GetSystemConfigurationValue("Shift Type"));
			string text = " UPDATE tblAccountTransactions SET  Account_id = " + Conversions.ToString(objShopAccountTransaction.AccountID) + ",  amount = " + Conversions.ToString(objShopAccountTransaction.Amount) + ",  GST = " + Conversions.ToString(objShopAccountTransaction.GST) + ",  transaction_date = '" + Strings.Format(objShopAccountTransaction.TransactionDate, "yyyy-MM-dd hh:mm:ss tt") + "',  comments = N'" + objShopAccountTransaction.Comments + "' , transaction_time = '" + Strings.Format(objShopAccountTransaction.TransactionTime, "yyyy-MM-dd hh:mm:ss tt") + "',  pos_code = '" + objShopAccountTransaction.PosCode + "',  credit_for = '' WHERE account_record_id = " + Conversions.ToString(objShopAccountTransaction.AccountRecordID) + " AND shop_id = " + Conversions.ToString(objShopAccountTransaction.ShopID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopAccountTransaction.ActivityLog.SQLType = "UPDATE";
			objShopAccountTransaction.ActivityLog.TableName = "TblAccountTransactions";
			objShopAccountTransaction.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objShopAccountTransaction.ActivityLog, sqlTransaction);
			objShopAccountTransaction.ActivityLog.FormAction = "Update";
			objShopAccountTransaction.ActivityLog.LogRef = Conversions.ToString(objShopAccountTransaction.AccountRecordID);
			objShopAccountTransaction.ActivityLog.RefType = "Account Record ID";
			UtilityDAL.BuildActivityLog(objShopAccountTransaction.ActivityLog, sqlTransaction);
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
	/// <param name="objShopAccountTransaction"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(ShopAccountTransaction objShopAccountTransaction)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblAccountTransactions  WHERE Account_Record_Id = " + Conversions.ToString(objShopAccountTransaction.AccountRecordID) + "  and shop_id = " + Conversions.ToString(objShopAccountTransaction.ShopID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objShopAccountTransaction.ActivityLog.SQLType = "DELETE";
			objShopAccountTransaction.ActivityLog.TableName = "TblAccountTransactions";
			objShopAccountTransaction.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objShopAccountTransaction.ActivityLog, sqlTransaction);
			objShopAccountTransaction.ActivityLog.FormAction = "Delete";
			objShopAccountTransaction.ActivityLog.LogRef = Conversions.ToString(objShopAccountTransaction.AccountRecordID);
			objShopAccountTransaction.ActivityLog.RefType = "Account Record ID";
			UtilityDAL.BuildActivityLog(objShopAccountTransaction.ActivityLog, sqlTransaction);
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
			string selectCommandText = "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString());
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

	public DateTime GetLastClosingDate(int ShopID, DateTime dtSourceDate, string ShiftType)
	{
		DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(commandText: (DateTime.Compare(dtSourceDate, DateTime.MinValue) == 0) ? (" SELECT MAX(transaction_time) as Closing_Date FROM tblDefShopOpenBalance  WHERE shop_id = '" + Conversions.ToString(ShopID) + "' AND  closing_balance IS NOT NULL  GROUP BY shop_id") : ("SELECT transaction_time as closing_date FROM tblDefShopOpenBalance  WHERE transaction_time <'" + Conversions.ToString(dtSourceDate) + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "' Order by transaction_time desc"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
		if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
		{
			return Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
		}
		if (Information.IsDBNull(dateTime))
		{
			return Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
		}
		return dateTime;
	}

	public ShopOpeningBalance GetLastClosingBalance(int ShopID, DateTime dtSourceDate)
	{
		DataTable dataTable = new DataTable();
		ShopOpeningBalance shopOpeningBalance = new ShopOpeningBalance();
		string selectCommandText = ((DateTime.Compare(dtSourceDate, DateTime.MinValue) == 0) ? ("SELECT Closing_Balance, Cash_difference, dated as ClosingDate FROM tblDefShopOpenBalance  WHERE transaction_time = (select max(transaction_time) FROM tblDefShopOpenBalance WHERE shop_id = " + Conversions.ToString(ShopID) + " AND closing_balance is not null GROUP BY shop_id) AND shop_id = " + Conversions.ToString(ShopID)) : ("SELECT Closing_Balance, Cash_difference, transaction_time as ClosingDate FROM tblDefShopOpenBalance  WHERE transaction_time <= '" + Conversions.ToString(dtSourceDate) + "' AND shop_id = " + Conversions.ToString(ShopID) + " Order by transaction_time desc"));
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
		sqlDataAdapter.Fill(dataTable);
		if (dataTable.Rows.Count == 0)
		{
			shopOpeningBalance.OpeningBalance = 0.0;
			shopOpeningBalance.ClosingBalance = 0.0;
			shopOpeningBalance.CashDifference = 0.0;
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(dataTable.Rows[0]["ClosingDate"], DateTime.Today, TextCompare: true))
		{
			shopOpeningBalance.ClosingBalance = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Closing_Balance"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Cash_difference"]));
			shopOpeningBalance.OpeningBalance = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Closing_Balance"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Cash_difference"]));
			shopOpeningBalance.CashDifference = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Cash_difference"]));
		}
		else
		{
			shopOpeningBalance.ClosingBalance = 0.0;
			shopOpeningBalance.OpeningBalance = 0.0;
			shopOpeningBalance.CashDifference = 0.0;
		}
		return shopOpeningBalance;
	}

	public DataTable GetCashTransDetails(DateTime dated, int ShopID, bool Hide, [Optional][DefaultParameterValue(false)] bool IsSearch, [Optional][DefaultParameterValue("")] string strPOSCode, [Optional][DateTimeConstant(0L)] DateTime Fromdate)
	{
		DataTable dataTable = new DataTable("Transactions");
		checked
		{
			DateTime dateTime;
			if (IsSearch)
			{
				long num = (long)Math.Round(GetLastClosingBalance(ShopID, dated).OpeningBalance);
				dateTime = Fromdate.Date;
			}
			else
			{
				long num = (long)Math.Round(GetLastClosingBalance(ShopID, DateTime.MinValue).OpeningBalance);
				dateTime = Fromdate;
			}
			string selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat("SELECT b.account_record_id, b.transaction_time as [Transaction Date], b.account_id as ChargeToID, a.field_name AS [Charge To], isnull(b.GST,0) as GST ,case when isnull(b.amount,0) < 0 then ((isnull(b.amount,0) * -1) - (isnull(b.GST,0) * -1))* -1 else  (b.amount-isnull(b.GST,0)) end  AS Amount,b.amount as [Total Amount], b.comments As Comments, b.Sale_ID, b.shop_id , b.credit_for As [Credit For], POS_Code AS [POS Code],b.member_id as [Customer Id] FROM tblAccountTransactions b, tblDefAccountHeads a  Where b.shop_id ='" + Conversions.ToString(ShopID), "' and b.account_id = a.account_id "), " AND convert(DATETIME, transaction_time, 108) > convert(DATETIME, '"), Strings.Format(dateTime, "dd-MMM-yyyy hh:mm:ss tt")), "', 108)"), Interaction.IIf(DateTime.Compare(dated, DateTime.MinValue) == 0, "", " AND  convert(DATETIME, transaction_time, 108) <= convert(DATETIME, '" + Strings.Format(Convert.ToDateTime(Conversions.ToString(dated.Date) + " 11:59 PM"), "dd-MMM-yyyy hh:mm tt") + "', 108)")), " And b.Comments  <> 'Customer Sales' "), Interaction.IIf(Hide, " AND a.field_name not in ('Cash Sales','Membership Cash','Vendor Purchase','Vendor Consignment', 'Customer', 'Customer Order', 'Customer Claims', 'Bank Cheque') ", " and a.field_name Not in('Bank Cheque')")), " "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPOSCode, "", TextCompare: true) == 0, "", " AND POS_Code = '" + strPOSCode + "'")), " order by b.transaction_date desc, b.account_record_id"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
	}

	public DataTable GetShopAccounts(int intShopId)
	{
		DataTable dataTable = new DataTable();
		string selectCommandText = "select a.field_name as Account_Name, b.account_id  From tblDefAccountHeads a, tblAccountShopBAB b  where a.field_name not in ('Cash Sales','Membership Cash','Vendor Purchase','Vendor Consignment', 'Customer', 'Customer Order', 'Customer Claims', 'Bank Cheque')  And a.account_id = b.account_id  and b.shop_id = '" + Conversions.ToString(intShopId) + "' and isnull(b.inactive,0) <> 1  ORDER BY a.sort_order, a.field_name ";
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
		sqlDataAdapter.Fill(dataTable);
		return dataTable;
	}

	public int GetDailyQuantity(DateTime dated, int intShopID)
	{
		try
		{
			string commandText = "SELECT SUM(tblSalesLineItems.qty) AS TotQty FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id  AND tblSales.shop_id = tblSalesLineItems.shop_id  GROUP BY LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10), tblSales.shop_id HAVING tblSales.shop_id = " + Conversions.ToString(intShopID) + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) = '" + Conversions.ToString(DateAndTime.Year(dated)) + "-" + Conversions.ToString(DateAndTime.Month(dated)) + "-" + Conversions.ToString(DateAndTime.Day(dated)) + "')";
			return Convert.ToInt16(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetComputerList()
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "SELECT computer_id, POS_Code FROM tblComputerList WHERE computer_type = 'POS'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public string GetPosCode(string CompName)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "Select pos_code from tblComputerList where computer_name = '" + CompName + "' ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return Conversions.ToString(dataTable.Rows[0][0]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetAccountType(int intAccountId)
	{
		try
		{
			string commandText = "SELECT account_type FROM tblDefAccountHeads WHERE account_id = " + Conversions.ToString(intAccountId);
			return Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(ShopAccountTransaction objShopAccountTransaction, SqlTransaction trans)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			DateTime transactionDate = objShopAccountTransaction.TransactionDate;
			DateTime lastClosingDate = GetLastClosingDate(objShopAccountTransaction.ShopID, DateTime.MinValue, global::Utility.Utility.GetSystemConfigurationValue("Shift Type"), trans);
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
				text = "INSERT INTO tblAccountTransactions(shop_id, account_id, amount, transaction_date, comments,  transaction_time, pos_code, credit_for , erf_id)  VALUES(" + Conversions.ToString(objShopAccountTransaction.ShopID) + ", " + Conversions.ToString(objShopAccountTransaction.AccountID) + ", " + Conversions.ToString(objShopAccountTransaction.Amount) + ", '" + Strings.Format(objShopAccountTransaction.TransactionDate, "yyyy-MM-dd hh:mm:ss tt") + "', N'" + objShopAccountTransaction.Comments + "', '" + Strings.Format(objShopAccountTransaction.TransactionTime, "yyyy-MM-dd hh:mm:ss tt") + "', '" + objShopAccountTransaction.PosCode + "', '" + objShopAccountTransaction.CreditFor + "','" + Conversions.ToString(objShopAccountTransaction.ErfID) + "') SELECT Ident_Current('tblAccountTransactions')";
				objShopAccountTransaction.AccountRecordID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_Record_ID", objShopAccountTransaction.ShopID, trans);
				text = "INSERT INTO tblAccountTransactions(account_Record_ID , shop_id, account_id, amount, transaction_date, comments,  transaction_time, pos_code, credit_for , erf_id)  VALUES(" + Conversions.ToString(maxID) + " , " + Conversions.ToString(objShopAccountTransaction.ShopID) + ", " + Conversions.ToString(objShopAccountTransaction.AccountID) + ", " + Conversions.ToString(objShopAccountTransaction.Amount) + ", '" + Strings.Format(objShopAccountTransaction.TransactionDate, "yyyy-MM-dd hh:mm:ss tt") + "', N'" + objShopAccountTransaction.Comments + "', '" + Strings.Format(objShopAccountTransaction.TransactionTime, "yyyy-MM-dd hh:mm:ss tt") + "', '" + objShopAccountTransaction.PosCode + "', '" + objShopAccountTransaction.CreditFor + "','" + Conversions.ToString(objShopAccountTransaction.ErfID) + "')";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objShopAccountTransaction.ActivityLog.SQLType = "INSERT";
			objShopAccountTransaction.ActivityLog.TableName = "TblAccountTransactions";
			objShopAccountTransaction.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objShopAccountTransaction.ActivityLog, trans);
			objShopAccountTransaction.ActivityLog.FormAction = "Save";
			objShopAccountTransaction.ActivityLog.LogRef = Conversions.ToString(objShopAccountTransaction.AccountRecordID);
			objShopAccountTransaction.ActivityLog.RefType = "Account Record ID";
			UtilityDAL.BuildActivityLog(objShopAccountTransaction.ActivityLog, trans);
			return true;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public DateTime GetLastClosingDate(int ShopID, DateTime dtSourceDate, string ShiftType, SqlTransaction trans)
	{
		string strSql = ((DateTime.Compare(dtSourceDate, DateTime.MinValue) == 0) ? (" SELECT MAX(transaction_time) as Closing_Date FROM tblDefShopOpenBalance  WHERE shop_id = '" + Conversions.ToString(ShopID) + "' AND  closing_balance IS NOT NULL  GROUP BY shop_id") : ("SELECT transaction_time as closing_date FROM tblDefShopOpenBalance  WHERE transaction_time <'" + Conversions.ToString(dtSourceDate) + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "' Order by transaction_time desc"));
		DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
		DateTime dateTime = default(DateTime);
		if (dataRow != null)
		{
			dateTime = Conversions.ToDate(dataRow[0]);
		}
		if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
		{
			return Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
		}
		if (Information.IsDBNull(dateTime))
		{
			return Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
		}
		return dateTime;
	}

	public string AccountType(int AccountHeadId)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "select account_type from tbldefaccountheads where account_id= '" + Conversions.ToString(AccountHeadId) + "' ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return Conversions.ToString(dataTable.Rows[0][0]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
