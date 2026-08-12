using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class CommonDAL
{
	private bool DatalogEntery;

	public CommonDAL(bool Auto = false)
	{
		DatalogEntery = false;
		try
		{
			if (!Auto)
			{
				DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			else
			{
				DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery", BackEnd: true));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public static bool CheckDefaultValueForLineItem(string columnName, int columnValue)
	{
		try
		{
			string commandText = "Select " + columnName + " from tblDefProductsDefaultValues Where " + columnName + " = " + Conversions.ToString(columnValue);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					return false;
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

	public bool checkTransactionAllowedOrNot(string ShopID, string POSCode, DateTime dtRequestedDateTime, bool ValidateShopClosing = false)
	{
		try
		{
			string strSql = ((!ValidateShopClosing) ? ("SELECT MAX(transaction_time) AS TransactionTime FROM tblPosOpeningBalance WHERE (Pos_name = '" + POSCode + "') AND (Shop_ID = " + ShopID + ") ") : ("SELECT MAX(end_time) AS TransactionTime FROM tblShopCashManagement WHERE (Close_status = 1) AND (ShopID = " + ShopID + ") "));
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			DateTime t = ((dataRow == null) ? Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59:59 PM") : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59:59 PM") : Conversions.ToDate(dataRow[0])));
			if (DateTime.Compare(dtRequestedDateTime, t) <= 0)
			{
				if (ValidateShopClosing)
				{
					throw new Exception("Shop closing has been done before the requested Transaction Date");
				}
				throw new Exception("POS is closed before the requested Transaction Date");
			}
			strSql = "SELECT MAX(transaction_time) AS TransactionTime FROM tblDefShopOpenBalance where shop_id = " + ShopID + " ";
			dataRow = dALReports.ReturnDataRow(strSql);
			t = ((dataRow == null) ? Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59:59 PM") : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59:59 PM") : Conversions.ToDate(dataRow[0])));
			if (DateTime.Compare(dtRequestedDateTime, t) <= 0)
			{
				throw new Exception("Transaction date (" + Strings.Format(dtRequestedDateTime, "dd-MMM-yyyy hh:mm:ss tt") + ") must be greater than the last closing date (" + Strings.Format(t, "dd-MMM-yyyy hh:mm:ss tt") + ").");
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

	public bool IsTransactionAllowedOrNot(string ShopID, string POSCode, DateTime dtRequestedDateTime)
	{
		try
		{
			DALReports dALReports = new DALReports();
			string strSql = "SELECT MAX(transaction_time) AS TransactionTime FROM tblDefShopOpenBalance where shop_id = " + ShopID + " ";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			DateTime dateTime = ((dataRow == null) ? Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59:59 PM") : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59:59 PM") : Conversions.ToDate(dataRow[0])));
			if (DateTime.Compare(dtRequestedDateTime, dateTime) <= 0)
			{
				throw new Exception("Transaction date (" + Strings.Format(dtRequestedDateTime, "dd-MMM-yyyy hh:mm:ss tt") + ") must be greater than the last closing date (" + Strings.Format(dateTime, "dd-MMM-yyyy hh:mm:ss tt") + ").");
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

	internal void SaveSupplierLedger(SupplierLedger objSupplierLedger, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			if (!DatalogEntery)
			{
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSupplierLedger.TransactionType.ToString(), global::Utility.Utility.EnumTransactionType.Payment.ToString(), TextCompare: true) != 0) ? ("insert into tblSupplierAccounts ( shop_id, supplier_id, amount,  transaction_id, transaction_type, tranaction_date) values ('" + Conversions.ToString(objSupplierLedger.Shop.ShopID) + "','" + Conversions.ToString(objSupplierLedger.Supplier.SupplierID) + "'," + Conversions.ToString(objSupplierLedger.Amount) + ",'" + Conversions.ToString(objSupplierLedger.TransactionID) + "','" + objSupplierLedger.TransactionType.ToString() + "','" + Strings.Format(objSupplierLedger.TransactionDate, "yyyy-MM-dd hh:m:ss tt") + "') Select Ident_Current('tblSupplierAccounts') ") : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSupplierAccounts ( shop_id, supplier_id, amount,  transaction_id, transaction_type, tranaction_date,cheque_bounce_status, Cash_Amount)  values ('" + Conversions.ToString(objSupplierLedger.Shop.ShopID), "','"), Conversions.ToString(objSupplierLedger.Supplier.SupplierID)), "',"), Conversions.ToString(objSupplierLedger.Amount)), ",'"), Conversions.ToString(objSupplierLedger.TransactionID)), "','"), objSupplierLedger.TransactionType.ToString()), "','"), Strings.Format(objSupplierLedger.TransactionDate, "yyyy-MM-dd hh:m:ss tt")), "',"), Interaction.IIf(objSupplierLedger.ChequeBounce, 1, 0)), "','"), objSupplierLedger.CashAmount), ") Select Ident_Current('tblSupplierAccounts') ")));
				objSupplierLedger.SupplierAccountID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
			}
			else
			{
				objSupplierLedger.SupplierAccountID = new DALReports().GetMaxID("tblSupplierAccounts", "supp_account_Id", objSupplierLedger.Shop.ShopID, trans);
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSupplierLedger.TransactionType.ToString(), global::Utility.Utility.EnumTransactionType.Payment.ToString(), TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tblSupplierAccounts ( supp_account_Id, shop_id, supplier_id, amount,  transaction_id, transaction_type, tranaction_date, Exchange_Rate) values (", objSupplierLedger.SupplierAccountID), " ,'"), objSupplierLedger.Shop.ShopID), "','"), objSupplierLedger.Supplier.SupplierID), "',"), objSupplierLedger.Amount), ",'"), objSupplierLedger.TransactionID), "','"), objSupplierLedger.TransactionType.ToString()), "','"), Strings.Format(objSupplierLedger.TransactionDate, "yyyy-MM-dd hh:m:ss tt")), "', "), objSupplierLedger.ExchangeRate), ") ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tblSupplierAccounts (supp_account_Id,  shop_id, supplier_id, amount,  transaction_id, transaction_type, tranaction_date,cheque_bounce_status, Exchange_Rate, Cash_Amount)  values (", objSupplierLedger.SupplierAccountID), " , '"), objSupplierLedger.Shop.ShopID), "','"), objSupplierLedger.Supplier.SupplierID), "',"), objSupplierLedger.Amount), ",'"), objSupplierLedger.TransactionID), "','"), objSupplierLedger.TransactionType.ToString()), "','"), Strings.Format(objSupplierLedger.TransactionDate, "yyyy-MM-dd hh:m:ss tt")), "',"), Interaction.IIf(objSupplierLedger.ChequeBounce, 1, 0)), ", "), objSupplierLedger.ExchangeRate), ", "), objSupplierLedger.CashAmount), ") ")));
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objSupplierLedger.ActivityLog.SQLType = "INSERT";
			objSupplierLedger.ActivityLog.TableName = "tblSupplierAccounts";
			objSupplierLedger.ActivityLog.ShopID = objSupplierLedger.Shop.ShopID;
			objSupplierLedger.ActivityLog.SQL = empty;
			objSupplierLedger.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(objSupplierLedger.ActivityLog, trans);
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
	}

	internal void UpdateSupplierLedger(SupplierLedger objSupplierLedger, SqlTransaction trans, string FormName = "")
	{
		try
		{
			string empty = string.Empty;
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSupplierLedger.TransactionType.ToString(), global::Utility.Utility.EnumTransactionType.Payment.ToString(), TextCompare: true) != 0) ? ("Update tblSupplierAccounts set  Supplier_id=" + Conversions.ToString(objSupplierLedger.Supplier.SupplierID) + ",amount =" + Conversions.ToString(objSupplierLedger.Amount) + ",tranaction_date = '" + Strings.Format(objSupplierLedger.TransactionDate, "yyyy-MM-dd hh:mm:ss tt") + "'where (shop_id =  '" + Conversions.ToString(objSupplierLedger.Shop.ShopID) + "') AND  (transaction_id ='" + Conversions.ToString(objSupplierLedger.TransactionID) + "') And (transaction_type =  '" + objSupplierLedger.TransactionType + "') ") : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblSupplierAccounts set Supplier_id=" + Conversions.ToString(objSupplierLedger.Supplier.SupplierID), ", amount ="), Conversions.ToString(objSupplierLedger.Amount)), ", tranaction_date  = '"), Strings.Format(objSupplierLedger.TransactionDate, "yyyy-MM-dd hh:mm:ss tt")), "' , cheque_bounce_status ='"), Interaction.IIf(objSupplierLedger.ChequeBounce, 1, 0)), "', Cash_Amount ="), objSupplierLedger.CashAmount), " "), " where (shop_id =  '"), objSupplierLedger.Shop.ShopID), "') AND  (transaction_id ='"), objSupplierLedger.TransactionID), "') And (transaction_type =  '"), objSupplierLedger.TransactionType), "') ")));
			SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null);
			objSupplierLedger.ActivityLog.SQLType = "UPDATE";
			objSupplierLedger.ActivityLog.TableName = "tblSupplierAccounts";
			objSupplierLedger.ActivityLog.SQL = empty;
			objSupplierLedger.ActivityLog.ShopID = objSupplierLedger.Shop.ShopID;
			objSupplierLedger.ActivityLog.Source = FormName;
			objSupplierLedger.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(objSupplierLedger.ActivityLog, trans);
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
	}

	internal void DeleteSupplierLedger(int TransactionID, string TransType, int ShopID, SqlTransaction trans, string FormName = "")
	{
		try
		{
			string empty = string.Empty;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransType.ToString(), global::Utility.Utility.EnumTransactionType.ConsigPayment.ToString(), TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransType, global::Utility.Utility.EnumTransactionType.ConsigReceipts.ToString(), TextCompare: true) == 0))
			{
				empty = "Delete from tblSuppConsignmentAccount where (transaction_id ='" + Conversions.ToString(TransactionID) + "') And (transaction_type =  '" + TransType + "')";
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "DELETE";
				activityLog.TableName = "tblSuppConsignmentAccount";
				activityLog.SQL = empty;
				activityLog.UserID = global::Utility.Utility.gobjUserID;
				UtilityDAL.BuildSQLLog(activityLog, trans);
			}
			else
			{
				empty = "Delete from tblSupplierAccounts where (shop_id =  '" + Conversions.ToString(ShopID) + "') AND  (transaction_id ='" + Conversions.ToString(TransactionID) + "') And (transaction_type =  '" + TransType.ToString() + "')";
				string commandText2 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				ActivityLog activityLog2 = new ActivityLog();
				activityLog2.SQLType = "DELETE";
				activityLog2.TableName = "tblSupplierAccounts";
				activityLog2.SQL = empty;
				activityLog2.ShopID = ShopID;
				activityLog2.Source = FormName;
				activityLog2.UserID = global::Utility.Utility.gobjUserID;
				UtilityDAL.BuildSQLLog(activityLog2, trans);
			}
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
	}

	internal void SaveCustomerAndVendorAccounts(CustomerANDVendorAccounts objModel, SqlTransaction trans, bool isBankCheque)
	{
		try
		{
			string empty = string.Empty;
			if (objModel.Action == 2)
			{
				MaintainShopAccountBalanceForEntityAccounts(objModel, trans);
			}
			else if (objModel.Action == 3)
			{
				objModel.IsEntityDeleting = true;
				MaintainShopAccountBalanceForEntityAccounts(objModel, trans);
			}
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select account_id from tblDefAccountHeads where field_name = '", Interaction.IIf(!isBankCheque, "Vendor Purchase", "Bank Cheque")), "'"));
			int num = ((objModel.AccountId == 0) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null))) : objModel.AccountId);
			int num2 = 0;
			if (objModel.Action == 2)
			{
				if (objModel.TransactionMode == 2)
				{
					empty = "update tblAccountTransactions set  transaction_date= '" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "',  amount= '" + Conversions.ToString(Math.Round(objModel.NetTotal, global::Utility.Utility.gintAmountRound)) + "',  comments = '" + objModel.TransactionComments.Replace("'", "''") + "' ,transaction_time ='" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', account_id='" + Conversions.ToString(num) + "' where entity_id='" + Conversions.ToString(objModel.EntityTransactionID) + "' and   credit_for = 'Customer Sales'   and shop_id ='" + Conversions.ToString(objModel.Shop.ShopID) + "'";
					objModel.ActivityLog.TableName = "tblAccountTransactions";
					objModel.ActivityLog.SQLType = "UPDATE";
					objModel.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(objModel.ActivityLog, trans);
				}
				else
				{
					empty = "update tblAccountTransactions set  transaction_date= '" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "',  amount= '" + Conversions.ToString(Math.Round(objModel.NetTotal, global::Utility.Utility.gintAmountRound)) + "',  comments = '" + objModel.TransactionComments.Replace("'", "''") + "',transaction_time='" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', account_id='" + Conversions.ToString(num) + "'  where entity_id='" + Conversions.ToString(objModel.EntityTransactionID) + "' and   credit_for = 'Vendor Cash Purchase'  and shop_id ='" + Conversions.ToString(objModel.Shop.ShopID) + "'";
					objModel.ActivityLog.TableName = "tblAccountTransactions";
					objModel.ActivityLog.SQLType = "UPDATE";
					objModel.ActivityLog.SQL = empty;
					objModel.ActivityLog.ShopID = objModel.Shop.ShopID;
					UtilityDAL.BuildSQLLog(objModel.ActivityLog, trans);
				}
				string commandText = empty;
				long RecrodAffected = num2;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				if (checked((int)RecrodAffected) == 0)
				{
					objModel.Action = 1;
				}
			}
			if (objModel.Action == 1)
			{
				if (!DatalogEntery)
				{
					empty = ((objModel.TransactionMode == 2) ? ("insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values ('" + Conversions.ToString(objModel.Shop.ShopID) + "','" + Conversions.ToString(num) + "', '" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(Math.Round(objModel.NetTotal, global::Utility.Utility.gintAmountRound)) + "','" + objModel.TransactionEntity + "','" + Conversions.ToString(objModel.EntityTransactionID) + "','" + objModel.TransactionComments.Replace("'", "''") + "','Customer Sales','" + Conversions.ToString(objModel.TransactionDate) + "','" + objModel.User.POSCode + "')") : ((objModel.TransactionMode != 55) ? ("insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values ('" + Conversions.ToString(objModel.Shop.ShopID) + "','" + Conversions.ToString(num) + "', '" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(Math.Round(objModel.NetTotal, global::Utility.Utility.gintAmountRound)) + "','" + objModel.TransactionEntity + "','" + Conversions.ToString(objModel.EntityTransactionID) + "','" + objModel.TransactionComments.Replace("'", "''") + "','Vendor Cash Purchase','" + Conversions.ToString(objModel.TransactionDate) + "' ,'" + objModel.User.POSCode + "')") : ("insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values ('" + Conversions.ToString(objModel.Shop.ShopID) + "','" + Conversions.ToString(num) + "', '" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(Math.Round(objModel.NetTotal, global::Utility.Utility.gintAmountRound)) + "','" + objModel.TransactionEntity + "','" + Conversions.ToString(objModel.EntityTransactionID) + "','" + objModel.TransactionComments.Replace("'", "''") + "','Retail Tourism Claim','" + Conversions.ToString(objModel.TransactionDate) + "','" + objModel.User.POSCode + "')")));
					string commandText2 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				else
				{
					long num3 = new DALReports().GetMaxID("tblAccountTransactions", "account_record_ID", objModel.Shop.ShopID, trans);
					empty = ((objModel.TransactionMode == 2) ? ("insert into tblAccountTransactions (account_record_ID, shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(num3) + " ,  '" + Conversions.ToString(objModel.Shop.ShopID) + "','" + Conversions.ToString(num) + "', '" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(Math.Round(objModel.NetTotal, global::Utility.Utility.gintAmountRound)) + "','" + objModel.TransactionEntity + "','" + Conversions.ToString(objModel.EntityTransactionID) + "','" + objModel.TransactionComments.Replace("'", "''") + "','Customer Sales','" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + objModel.User.POSCode + "')") : ((objModel.TransactionMode != 55) ? ("insert into tblAccountTransactions (account_record_ID, shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(num3) + " , '" + Conversions.ToString(objModel.Shop.ShopID) + "','" + Conversions.ToString(num) + "', '" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(Math.Round(objModel.NetTotal, global::Utility.Utility.gintAmountRound)) + "','" + objModel.TransactionEntity + "','" + Conversions.ToString(objModel.EntityTransactionID) + "','" + objModel.TransactionComments.Replace("'", "''") + "','Vendor Cash Purchase','" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ,'" + objModel.User.POSCode + "')") : ("insert into tblAccountTransactions (account_record_ID,shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(num3) + " ,'" + Conversions.ToString(objModel.Shop.ShopID) + "','" + Conversions.ToString(num) + "', '" + objModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(Math.Round(objModel.NetTotal, global::Utility.Utility.gintAmountRound)) + "','" + objModel.TransactionEntity + "','" + Conversions.ToString(objModel.EntityTransactionID) + "','" + objModel.TransactionComments.Replace("'", "''") + "','Retail Tourism Claim','" + Conversions.ToString(objModel.TransactionDate) + "','" + objModel.User.POSCode + "')")));
					string commandText3 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				}
				objModel.ActivityLog.SQLType = "INSERT";
				objModel.ActivityLog.TableName = "tblAccountTransactions";
				objModel.ActivityLog.SQL = empty;
				objModel.ActivityLog.ShopID = objModel.Shop.ShopID;
				UtilityDAL.BuildSQLLog(objModel.ActivityLog, trans);
			}
			if (objModel.Action == 1)
			{
				MaintainShopAccountBalanceForEntityAccounts(objModel, trans);
			}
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
	}

	internal void MaintainShopAccountBalanceForEntityAccounts(CustomerANDVendorAccounts objModel, SqlTransaction trans)
	{
	}

	internal void DeleteTransaction(long AcRecordID, int ShopID, DateTime? TransactionDate, SqlTransaction trans, string FormName = "")
	{
		try
		{
			DateTime minValue = DateTime.MinValue;
			DateTime? sourceDate = default(DateTime?);
			minValue = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Shift_Type"), "Time", TextCompare: true) != 0) ? GetLastClosingDate(ShopID, sourceDate) : GetLastClosingDateByShipType(ShopID, sourceDate));
			if (TransactionDate.HasValue)
			{
				bool? flag;
				if (!TransactionDate.HasValue)
				{
					flag = null;
				}
				else
				{
					bool? flag2 = DateTime.Compare(minValue, TransactionDate.GetValueOrDefault()) >= 0;
					flag = flag2;
				}
				bool? flag3 = flag;
				if (flag3 == true)
				{
					throw new Exception("Action Failed. Transaction date is less than from last closing date.");
				}
			}
			string text = "delete from tblAccountTransactions where Account_record_id ='" + Conversions.ToString(AcRecordID) + "' and  Shop_id ='" + Conversions.ToString(ShopID) + "'";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblAccountTransactions";
			activityLog.SQL = text;
			activityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(activityLog, trans);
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
	}

	internal DateTime GetLastClosingDateByShipType(int ShopID, DateTime? SourceDate)
	{
		try
		{
			string empty = string.Empty;
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: (!SourceDate.HasValue) ? (" select max(transaction_time) as Closing_Date from tblDefShopOpenBalance  where shop_id = '" + Conversions.ToString(ShopID) + "' and  closing_balance is not null  GROUP BY shop_id") : ("select transaction_time as closing_date from tblDefShopOpenBalance  where transaction_time <'" + Conversions.ToString(SourceDate.Value) + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "' Order by transaction_time desc"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (!sqlDataReader.HasRows)
			{
				return Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
			}
			sqlDataReader.Read();
			return Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"])), Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"]))));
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
	}

	internal DateTime GetLastClosingDate(int ShopID, DateTime? SourceDate)
	{
		try
		{
			string empty = string.Empty;
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: (!SourceDate.HasValue) ? (" select max(dated) as Closing_Date from tblDefShopOpenBalance  where shop_id = '" + Conversions.ToString(ShopID) + "' and  closing_balance is not null  GROUP BY shop_id") : ("select dated as closing_date from tblDefShopOpenBalance  where dated <='" + Conversions.ToString(SourceDate.Value.AddDays(-1.0)) + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "' Order by dated desc"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (!sqlDataReader.HasRows)
			{
				return Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59:59 PM");
			}
			sqlDataReader.Read();
			return Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"])), Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59:59 PM"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"]))));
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
	}

	private int GetAccountID(string AcName)
	{
		try
		{
			string commandText = "select account_id from tblDefAccountHeads where field_name ='" + AcName + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToInteger(sqlDataReader["account_id"]);
			}
			return 0;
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
	}

	public static void proUpdatePrice(object objParent, SqlTransaction trans)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price"), "False", TextCompare: true) == 0)
			{
				return;
			}
			foreach (ProductionInventory item in (IEnumerable)NewLateBinding.LateGet(objParent, null, "lstProInventory", new object[0], null, null, null))
			{
				string text = "UPDATE    tblDefProductPrice  SET product_price = " + Conversions.ToString(item.price) + " WHERE     (end_date IS NULL) AND (product_Item_id = " + Conversions.ToString(item.Product_Item_ID) + ")";
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
				item.ActivityLog.SQLType = "UPDATE";
				item.ActivityLog.TableName = "tblDefProductPrice";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static DateTime LastPhysicalDate(int Shop_ID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		DateTime result = default(DateTime);
		try
		{
			string commandText = "Select max(Check_Date) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(Shop_ID) + " AND Status = 'Close'";
			DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlConnection.BeginTransaction(), CommandType.Text, commandText, null));
			result = dateTime;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  CR # 4672 parameter name changeed from batchno to invoiceid and new param shopid added
	///  </summary>
	/// <param name="Supplier_ID"></param>
	/// <param name="InvoiceID"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public static bool ReturnExist(int Supplier_ID, int InvoiceID, int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		bool result = default(bool);
		try
		{
			string commandText = "SELECT return_id From tblSuppPurchaseReturn Where (Supplier_id =  " + Conversions.ToString(Supplier_ID) + ") and (invoice_id =  " + Conversions.ToString(InvoiceID) + ") and shop_ID = " + Conversions.ToString(ShopID);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					result = true;
					return result;
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool SuppOpening(int Supplier_ID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		bool result = default(bool);
		try
		{
			string commandText = "SELECT closing_date From tblSupplierClosingBalance Where (Supplier_id =  " + Conversions.ToString(Supplier_ID) + ")";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					result = true;
					return result;
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool DuplicateInvNo(int InvID, string InvNo, int Supplier_ID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		bool result = default(bool);
		try
		{
			string commandText = "SELECT invoice_id From tblSupplierInvoice Where (invoice_id <>'" + Conversions.ToString(InvID) + "') and (invoice_no ='" + InvNo + "') and (Supplier_id =  " + Conversions.ToString(Supplier_ID) + ")";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					result = true;
					return result;
				}
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool DuplicateInvNo(int InvID, string InvNo, int Supplier_ID, SqlTransaction trans)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		bool result = default(bool);
		try
		{
			string commandText = "SELECT invoice_id From tblSupplierInvoice Where (invoice_id <>'" + Conversions.ToString(InvID) + "') and (invoice_no ='" + InvNo + "') and (Supplier_id =  " + Conversions.ToString(Supplier_ID) + ")";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			if (num > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static DateTime LastClosingSupplier(int Supplier_ID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		DateTime result = default(DateTime);
		try
		{
			string commandText = "SELECT max(closing_date) as LastClosing From tblSupplierClosingBalance Where (Supplier_id =  " + Conversions.ToString(Supplier_ID) + ")";
			DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlConnection.BeginTransaction(), CommandType.Text, commandText, null));
			bool[] array2;
			if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
			{
				DateTime dateTime2 = new DateTime(1900, 1, 1);
				object instance = dateTime2;
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrInsertionDateFormat) };
				object[] arguments = array;
				array2 = new bool[1] { true };
				object value = NewLateBinding.LateGet(instance, null, "ToString", arguments, null, null, array2);
				if (array2[0])
				{
					global::Utility.Utility.gstrInsertionDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
				}
				result = Conversions.ToDate(value);
				return result;
			}
			object instance2 = dateTime;
			object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrInsertionDateFormat) };
			object[] arguments2 = array3;
			array2 = new bool[1] { true };
			object value2 = NewLateBinding.LateGet(instance2, null, "ToString", arguments2, null, null, array2);
			if (array2[0])
			{
				global::Utility.Utility.gstrInsertionDateFormat = RuntimeHelpers.GetObjectValue(array3[0]);
			}
			result = Conversions.ToDate(value2);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static DateTime LastClosingShop(int shop_id)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		DateTime result = default(DateTime);
		try
		{
			string commandText = " select transaction_time as closing_Dated from tblDefShopOpenBalance  where transaction_time=(select max(transaction_time)from tblDefShopOpenBalance  where shop_id = '" + Conversions.ToString(shop_id) + "' and  closing_balance is not null GROUP BY shop_id) AND shop_id ='" + Conversions.ToString(shop_id) + "'";
			DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlConnection.BeginTransaction(), CommandType.Text, commandText, null));
			result = dateTime;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static double GetInvoiceID(double ShopID)
	{
		try
		{
			string commandText = "select isNull(max(invoice_id), 0)+1 as invoice_id    from tblSupplierInvoice Where shop_id ='" + Conversions.ToString(ShopID) + "'";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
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
	}

	public static double GetInvoiceID(double ShopID, SqlTransaction trans)
	{
		try
		{
			string commandText = "select isNull(max(invoice_id), 0)+1 as invoice_id    from tblSupplierInvoice Where shop_id ='" + Conversions.ToString(ShopID) + "'";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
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
	}

	public static double GetNextBatchNo(double ShopID, global::Utility.Utility.EnumTransactionType BatchType, SqlTransaction trans = null)
	{
		try
		{
			if (trans == null)
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			}
			else
			{
				SqlConnection sqlConnection = trans.Connection;
			}
			string text = "select distinct isNULL(max(batch_no), 0) + 1 from tblProductionInventory  WHERE shop_id = " + Conversions.ToString(ShopID) + "  and tblproductioninventory.Batch_Type = '" + BatchType.ToString() + "'";
			Type typeFromHandle = typeof(SQLHelper);
			object[] array = new object[4]
			{
				RuntimeHelpers.GetObjectValue(Interaction.IIf(trans == null, SQLHelper.CON_STR, trans)),
				CommandType.Text,
				text,
				null
			};
			bool[] array2 = new bool[4] { false, false, true, false };
			object value = NewLateBinding.LateGet(null, typeFromHandle, "ExecuteScaler", array, null, null, array2);
			if (array2[2])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[2]), typeof(string));
			}
			return Conversions.ToDouble(value);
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
	}

	public static DataRow GetLastPurClosingDate(int SupplierID)
	{
		DataRow result = default(DataRow);
		try
		{
			string text = "SELECT max(closing_date) as LastClosing From tblSupplierClosingBalance";
			if (SupplierID > 0)
			{
				text = text + " Where (Supplier_id =  " + Conversions.ToString(SupplierID) + ")";
			}
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["LastClosing"])))
			{
				dataRow = null;
			}
			result = dataRow;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static DataRow GetLastGRNPostingDate()
	{
		DataRow result = default(DataRow);
		try
		{
			string strSql = "select max(posting_date) as [Posting Date] from tblGRNPosting";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Posting Date"])))
			{
				dataRow = null;
			}
			result = dataRow;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static object GetLastReceiptNo(double ShopID)
	{
		try
		{
			string commandText = "select isnull(max(convert(int,receipt_no)),0) + 1 from tblmemberreceipts where isnumeric(receipt_no)=1 and transaction_type = 'Custreceipt' and shop_id = '" + Conversions.ToString(ShopID) + "'";
			return SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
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
	}

	public static object GetLastPaymentNo(double ShopID)
	{
		try
		{
			string commandText = "select isnull(max(convert(int,receipt_no)),0) + 1 from tblmemberreceipts where isnumeric(receipt_no)=1 and transaction_type = 'Custpayment' and shop_id = '" + Conversions.ToString(ShopID) + "'";
			return SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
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
	}

	public static bool SaveShopProductionInventory(ProductionInventory ProInv, SqlTransaction trans, bool BeforeLastPhyAuditDate, string Mode = "", DataTable dt = null, string FormName = "", bool Auto = false)
	{
		bool result;
		try
		{
			string text = "False";
			string text2 = "False";
			if (Auto)
			{
				text = global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting", BackEnd: true);
				text2 = global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice", BackEnd: true);
			}
			else
			{
				text = global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting");
				text2 = global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice");
			}
			if (!BeforeLastPhyAuditDate)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Delete", TextCompare: true) == 0)
				{
					SaveShopInventory(ProInv, trans, "Delete", FormName, Auto);
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "False", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "True", TextCompare: true) == 0)
						{
							double num = 0.0;
							ProInv.AllowUpdateSKUCost = true;
							string text3 = "";
							text3 = "SELECT     WeightedAvgCost, transaction_date  FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM   tblProductionInventory AS tblProductionInventory_1     WHERE  batch_type='Purchase' and (rtrim(ltrim(str(shop_id))) + '-' + rtrim(ltrim(str(Batch_no))) <> '" + Conversions.ToString(ProInv.shop_id) + "-" + Conversions.ToString(ProInv.Batch_No) + "') And (Product_Item_ID = " + Conversions.ToString(ProInv.Product_Item_ID) + ")))  and (Product_Item_ID = " + Conversions.ToString(ProInv.Product_Item_ID) + ") ";
							DataTable dataTable = new DALReports().GetDataTable(text3, trans);
							if (dataTable.Rows.Count > 0)
							{
								if (DateTime.Compare(Conversions.ToDate(Strings.Format(Conversions.ToDate(dataTable.Rows[0]["transaction_date"].ToString()), "yyyy/MM/dd hh:m:ss tt")), Conversions.ToDate(Strings.Format(ProInv.transaction_date, "yyyy/MM/dd hh:m:ss tt"))) >= 0)
								{
									num = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable.Rows[0]["WeightedAvgCost"]));
									ProInv.AllowUpdateSKUCost = false;
								}
								else
								{
									num = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable.Rows[0]["WeightedAvgCost"]));
									ProInv.AllowUpdateSKUCost = true;
								}
								if (num == 0.0)
								{
									text3 = "Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(ProInv.Product_Item_ID) + ") ";
									DataTable dataTable2 = new DALReports().GetDataTable(text3, trans);
									num = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable2.Rows[0]["Avg_Cost_Price"]));
									ProInv.WeightedAvgCost = num;
								}
								else
								{
									ProInv.WeightedAvgCost = num;
								}
							}
							else
							{
								text3 = "Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(ProInv.Product_Item_ID) + ") ";
								DataTable dataTable3 = new DALReports().GetDataTable(text3, trans);
								num = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable3.Rows[0]["Avg_Cost_Price"]));
								ProInv.WeightedAvgCost = num;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProInv.WeightedAvgCost.ToString(), "NaN", TextCompare: true) == 0)
								{
									ProInv.WeightedAvgCost = 0.0;
								}
							}
							dataTable = null;
						}
						else
						{
							ProInv.AllowUpdateSKUCost = false;
							ProInv.WeightedAvgCost = 0.0;
						}
					}
				}
				else
				{
					SaveShopInventory(ProInv, trans, "", FormName, Auto);
				}
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "False", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "False", TextCompare: true) != 0)
			{
				UpdateCostPrice(ProInv, trans, FormName, Auto);
			}
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool SaveShopInventory(ProductionInventory ProInv, SqlTransaction trans, string Mode = "", string Formname = "", bool Auto = false)
	{
		bool flag = false;
		try
		{
			flag = (Auto ? Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery", BackEnd: true)) : Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery")));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			double num = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Delete", TextCompare: true) != 0) ? (ProInv.transfer_quantity - ProInv.Old_transfer_quantity) : (0.0 - ProInv.Old_transfer_quantity));
			string text = "Select Count(*) from  tblShopProductInventory  where Product_Item_Id = " + Conversions.ToString(ProInv.Product_Item_ID) + " AND shop_id = " + Conversions.ToString(ProInv.shop_id) + " update tblShopProductInventory set quantity = quantity + " + Conversions.ToString(num) + " where Product_Item_Id = " + Conversions.ToString(ProInv.Product_Item_ID) + " AND shop_id = " + Conversions.ToString(ProInv.shop_id);
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)) == 0)
			{
				if (!flag)
				{
					text = "insert into tblShopProductInventory (shop_id, product_Item_id, quantity )  values (" + Conversions.ToString(ProInv.shop_id) + "," + Conversions.ToString(ProInv.Product_Item_ID) + "," + Conversions.ToString(ProInv.transfer_quantity) + ")";
				}
				else
				{
					long num2 = new DALReports().GetMaxID("tblShopProductInventory", "shop_inventory_id", ProInv.shop_id, trans);
					text = "insert into tblShopProductInventory (shop_inventory_id, shop_id, product_Item_id, quantity )  values (" + Conversions.ToString(num2) + " , " + Conversions.ToString(ProInv.shop_id) + "," + Conversions.ToString(ProInv.Product_Item_ID) + "," + Conversions.ToString(ProInv.transfer_quantity) + ")";
				}
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				text = "IF NOT EXISTS(SELECT * FROM tblShopProductInventory WHERE Product_Item_Id = " + Conversions.ToString(ProInv.Product_Item_ID) + " AND Shop_Id = " + Conversions.ToString(ProInv.shop_id) + ") BEGIN " + text + " END";
				ProInv.ActivityLog.SQLType = "INSERT";
			}
			else
			{
				ProInv.ActivityLog.SQLType = "UPDATE";
			}
			ProInv.ActivityLog.TableName = "tblShopProductInventory";
			ProInv.ActivityLog.SQL = text;
			ProInv.ActivityLog.ShopID = ProInv.shop_id;
			ProInv.ActivityLog.Source = Formname;
			ProInv.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(ProInv.ActivityLog, trans);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
		bool result = default(bool);
		return result;
	}

	public static void UpdateCostPrice(ProductionInventory ProInv, SqlTransaction trans, string FormName = "", bool Auto = false)
	{
		string text = "False";
		text = ((!Auto) ? global::Utility.Utility.GetSystemConfigurationValue("Is_Weighted_Price") : global::Utility.Utility.GetSystemConfigurationValue("Is_Weighted_Price", BackEnd: true));
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "False", TextCompare: true) != 0 && ProInv.AllowUpdateSKUCost)
		{
			string text2 = "UPDATE    tblProductItem  SET              Avg_Cost_Price = " + Conversions.ToString(ProInv.WeightedAvgCost) + " WHERE     (Product_Item_ID = " + Conversions.ToString(ProInv.Product_Item_ID) + ")";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text2, null, ref RecrodAffected);
			ProInv.ActivityLog.SQLType = "UPDATE";
			ProInv.ActivityLog.TableName = "tblProductItem";
			ProInv.ActivityLog.SQL = text2;
			ProInv.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(ProInv.ActivityLog, trans);
		}
	}

	private static bool SaveToWastage(ProductionInventory ProInv, SqlTransaction trans)
	{
		try
		{
			string commandText = "select wastage_id from tblDefWastages where field_name ='PhyInv Wastage'";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			commandText = "  Select Count(*) from  tblShopWastage where shop_id ='" + Conversions.ToString(ProInv.shop_id) + "' and wastage_id ='" + Conversions.ToString(num) + "' and product_item_id = '" + Conversions.ToString(ProInv.Product_Item_ID) + "'  update tblShopWastage set  Qty = IsNull(qty,0)- (" + Conversions.ToString(ProInv.transfer_quantity) + ")  where shop_id ='" + Conversions.ToString(ProInv.shop_id) + "'  and wastage_id ='" + Conversions.ToString(num) + "'  and product_item_id = '" + Conversions.ToString(ProInv.Product_Item_ID) + "'";
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)) == 0)
			{
				commandText = "insert into tblShopWastage (shop_id, wastage_id, product_item_id, qty)  values ('" + Conversions.ToString(ProInv.shop_id) + "'," + Conversions.ToString(num) + ",'" + Conversions.ToString(ProInv.Product_Item_ID) + "','" + Conversions.ToString(ProInv.transfer_quantity) + "')";
				ProInv.ActivityLog.SQLType = "INSERT";
			}
			else
			{
				ProInv.ActivityLog.SQLType = "UPDATE";
			}
			ProInv.ActivityLog.TableName = "tblShopWastage";
			ProInv.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(ProInv.ActivityLog, trans);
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

	public static int GetNextAssemblyInvoiceNo(int intShopID)
	{
		try
		{
			string strSql = " select isnull(max(convert(int,substring(Invoice_no,3,len(Invoice_no)))),0) + 1 from  tblSupplierInvoice where  left(invoice_no,2) = 'AS' and shop_id = " + Conversions.ToString(intShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			return Conversions.ToInteger(dataRow[0]);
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
	}

	/// <summary>
	///  CR # 6705 Transaction added
	///  </summary>
	/// <param name="intShopID"></param>
	/// <param name="trans"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public static int GetNextAssemblyInvoiceNo(int intShopID, SqlTransaction trans)
	{
		try
		{
			string strSql = " select isnull(max(convert(int,substring(Invoice_no,3,len(Invoice_no)))),0) + 1 from  tblSupplierInvoice where  left(invoice_no,2) = 'AS' and shop_id = " + Conversions.ToString(intShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
			return Conversions.ToInteger(dataRow[0]);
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
	}

	public string GetPos_ID(int Invoiceid, int shopid)
	{
		string result = default(string);
		try
		{
			string strSql = " SELECT DISTINCT tblAccountTransactions.pos_code  FROM         tblSupplierInvoice INNER JOIN   tblSupplierAccounts ON tblSupplierInvoice.invoice_id = tblSupplierAccounts.transaction_id AND     tblSupplierInvoice.shop_id = tblSupplierAccounts.shop_id INNER JOIN     tblAccountTransactions ON tblSupplierAccounts.supp_account_id = tblAccountTransactions.Entity_id AND   tblSupplierAccounts.shop_id = tblAccountTransactions.shop_id  WHERE     (tblSupplierInvoice.invoice_id = " + Conversions.ToString(Invoiceid) + ") and tblSupplierInvoice.shop_id = " + Conversions.ToString(shopid) + " AND (tblAccountTransactions.transaction_entity = 'Vendor Purchase') ";
			DALReports dALReports = new DALReports();
			string text = "";
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				text = Conversions.ToString(dataRow[0]);
			}
			result = text;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool InsertBatch(SqlTransaction trans, DataTable dt, string TransactionType, int BatchShopID, int TransRefNo, int DestShopId = 0, string DrName = "", string CustomerName = "")
	{
		string text = "";
		int num = 1;
		int num2 = 0;
		string text2 = TransactionType;
		checked
		{
			try
			{
				num = (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransactionType, global::Utility.Utility.EnumBatchType.GRN.ToString(), TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransactionType, global::Utility.Utility.EnumBatchType.STRRecv.ToString(), TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TransactionType, global::Utility.Utility.EnumBatchType.SalesReturn.ToString(), TextCompare: true) == 0)) ? 1 : (-1));
				if (dt != null)
				{
					int num3 = dt.Rows.Count - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						if (dt.Columns.Contains("IsReturn"))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dt.Rows[num4]["IsReturn"], 0, TextCompare: true))
							{
								num = -1;
								text2 = global::Utility.Utility.EnumBatchType.Sales.ToString();
							}
							else
							{
								num = 1;
								text2 = global::Utility.Utility.EnumBatchType.SalesReturn.ToString();
							}
						}
						if (dt.Columns.Contains("TransactionDetailID"))
						{
							num2 = Conversions.ToInteger(dt.Rows[num4]["TransactionDetailID"]);
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblBatchDetail (TransactionType,ProductItemID,BatchNo,ExpiryDate,Quantity,ShopID,TransactionRefNo,DestShopID,DoctorName,CustomerName,ConversionFactor, TimeStamp,TransactionDetailID)   Select '" + text2, "',"), dt.Rows[num4]["ProductItemID"]), ",N'"), Strings.Replace(Conversions.ToString(dt.Rows[num4]["BatchNo"]), "'", "''", 1, -1, CompareMethod.Text)), "','"), Conversions.ToDate(dt.Rows[num4]["ExpiryDate"]).ToString("yyyy-MM-dd")), "', "), " "), dt.Rows[num4]["Quantity"]), " * "), num), ", "), BatchShopID), ",'"), TransRefNo), "',"), DestShopId), ",'"), DrName), "','"), CustomerName), "', case when (p.pur_con_factor = 0 or p.pur_con_factor is null) then 1 else p.pur_con_factor end, getdate(), "), num2), "  "), " from tblDefProducts p Inner join tblProductItem Pit on p.product_id = pit.product_id where pit.Product_item_id = "), dt.Rows[num4]["ProductItemID"]));
						string commandText = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
						num4++;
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
	}

	public static DataTable GetBatchQty(SqlTransaction trans, int ProductItemId = 0, double GridQty = 0.0, DataTable dtItem = null, string QtyColName = "", string ItemIdColName = "", int SaleID = 0)
	{
		checked
		{
			DataTable result = default(DataTable);
			try
			{
				string text = "select Quantity";
				if (SaleID != 0)
				{
					text += " + isnull(s.sqty,0) as Quantity";
				}
				text += ", BatchNo, ExpiryDate, ProductItemID, Quantity as [Available Qty]  from ( select sum(Quantity) as Quantity, batchno, expirydate,productitemid  from tblbatchdetail ";
				if ((ProductItemId >= 0 && GridQty > 0.0) ? true : false)
				{
					text = text + "Where Productitemid = " + Conversions.ToString(ProductItemId);
				}
				text += "   group by batchno, expirydate,productitemid) a ";
				text = ((SaleID == 0) ? (text + " Where quantity > 0 order by ExpiryDate") : (text + " left outer join  ( select sum(abs(Quantity)) as SQty, batchno as Sbatchno, expirydate as Sexpirydate,productitemid as Sproductitemid   from tblbatchdetail   where transactionrefno =" + Conversions.ToString(SaleID) + " AND transactiontype = '" + global::Utility.Utility.EnumBatchType.Sales.ToString() + "' AND productitemid=" + Conversions.ToString(ProductItemId) + "  group by batchno, expirydate,productitemid) s on s.Sbatchno = a.batchno and s.Sproductitemid = a.productitemid and s.Sexpirydate = a.expirydate   Where quantity + isnull(s.sqty,0) > 0     order by ExpiryDate "));
				DataTable dataTable = new DALReports().GetDataTable(text, trans);
				DataTable dataTable2 = dataTable.Clone();
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					double num = 0.0;
					if ((ProductItemId >= 0 && GridQty > 0.0) ? true : false)
					{
						num = GridQty;
						int num2 = dataTable.Rows.Count - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							if (num > 0.0)
							{
								DataRow dataRow = dataTable2.NewRow();
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(num, dataTable.Rows[num3]["Quantity"], TextCompare: true))
								{
									if (num3 == dataTable.Rows.Count - 1)
									{
										dataRow["Quantity"] = num;
										num = 0.0;
									}
									else
									{
										dataRow["Quantity"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Quantity"]);
										num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num, dataTable.Rows[num3]["Quantity"]));
									}
								}
								else
								{
									dataRow["Quantity"] = num;
									num = 0.0;
								}
								dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["ProductItemID"]);
								dataRow["BatchNo"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["BatchNo"]);
								dataRow["ExpiryDate"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["ExpiryDate"]);
								dataRow["Available Qty"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3]["Quantity"]);
								dataTable2.Rows.InsertAt(dataRow, 0);
							}
							num3++;
						}
						if (num != 0.0)
						{
							DataRow dataRow = dataTable2.NewRow();
							dataRow["ProductItemID"] = ProductItemId;
							dataRow["BatchNo"] = "Null";
							dataRow["ExpiryDate"] = "1900-01-01";
							dataRow["Quantity"] = num;
							dataRow["Available Qty"] = 0;
							dataTable2.Rows.InsertAt(dataRow, 0);
						}
					}
					else if (dtItem != null)
					{
						int num6 = dtItem.Rows.Count - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							int num5 = num6;
							if (num8 > num5)
							{
								break;
							}
							DataRow[] array = dataTable.Select("ProductItemID =" + Conversions.ToString(Conversion.Val(dtItem.Rows[num7][ItemIdColName].ToString())));
							if (array.Length > 0)
							{
								num = Conversion.Val(dtItem.Rows[num7][QtyColName].ToString() + "");
								DataRow[] array2 = array;
								foreach (DataRow dataRow2 in array2)
								{
									if (num > 0.0)
									{
										DataRow dataRow = dataTable2.NewRow();
										if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(num, dataRow2["Quantity"], TextCompare: true))
										{
											dataRow["Quantity"] = RuntimeHelpers.GetObjectValue(dataRow2["Quantity"]);
											num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num, dataRow2["Quantity"]));
										}
										else
										{
											dataRow["Quantity"] = num;
											num = 0.0;
										}
										dataRow["Available Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["Quantity"]);
										dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(dataRow2["ProductItemID"]);
										dataRow["BatchNo"] = RuntimeHelpers.GetObjectValue(dataRow2["BatchNo"]);
										dataRow["ExpiryDate"] = RuntimeHelpers.GetObjectValue(dataRow2["ExpiryDate"]);
										dataTable2.Rows.InsertAt(dataRow, 0);
									}
								}
								if (num != 0.0)
								{
									DataRow[] array3 = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("BatchNo = 'Null' and ProductItemID = ", dtItem.Rows[num7][ItemIdColName])));
									if (array3 != null && array3.Length > 0)
									{
										DataRow[] array4 = array3;
										foreach (DataRow dataRow3 in array4)
										{
											dataRow3["Quantity"] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow3["Quantity"], "")) + num;
											num = 0.0;
										}
									}
								}
								if (num != 0.0)
								{
									DataRow dataRow = dataTable2.NewRow();
									dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(dtItem.Rows[num7][ItemIdColName]);
									dataRow["BatchNo"] = "Null";
									dataRow["ExpiryDate"] = "1900-01-01";
									dataRow["Quantity"] = num;
									dataRow["Available Qty"] = 0;
									dataTable2.Rows.InsertAt(dataRow, 0);
								}
							}
							num7++;
						}
					}
				}
				result = dataTable2;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			finally
			{
				SqlDataAdapter sqlDataAdapter = null;
			}
			return result;
		}
	}

	public bool DeleteBatch(SqlTransaction trans, string TransactionType, int BatchShopID, int TransRefNo)
	{
		string text = "";
		try
		{
			string text2 = TransactionType;
			text2 = ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, global::Utility.Utility.EnumBatchType.Sales.ToString(), TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, global::Utility.Utility.EnumBatchType.SalesReturn.ToString(), TextCompare: true) == 0))) ? ("'" + text2 + "'") : ("'" + global::Utility.Utility.EnumBatchType.Sales.ToString() + "','" + global::Utility.Utility.EnumBatchType.SalesReturn.ToString() + "'"));
			text = "Delete from  tblBatchDetail where TransactionType in (" + text2 + ") and ShopID = " + Conversions.ToString(BatchShopID) + " and TransactionRefNo = '" + Conversions.ToString(TransRefNo) + "'";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static object GetSupplierCreditDays(int SupplierID)
	{
		try
		{
			string commandText = "select isnull(credit_days,0) as CreditDays from tbldefsuppliers where supplier_id= '" + Conversions.ToString(SupplierID) + "'";
			return SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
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
	}

	public static object GetReceiptNo(double ShopID)
	{
		try
		{
			string commandText = "select isnull(max(convert(int,receipt_no)),0) + 1 from tblSalespersonPayments where isnumeric(receipt_no)=1 and transaction_type = 'salespersonPayment' and shop_id = '" + Conversions.ToString(ShopID) + "'";
			return SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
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
	}
}
