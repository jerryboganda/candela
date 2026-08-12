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
public class POSCashFlowManagementDAL
{
	[DebuggerNonUserCode]
	public POSCashFlowManagementDAL()
	{
	}

	public object InsertData(ModelDailyCashFlow ObjModel, string Con_Str = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		if (Con_Str.Length > 0)
		{
			sqlConnection.ConnectionString = Con_Str;
		}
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
				text = " Insert Into tblPosCashFlowReport (Shop_ID, SDR_Date, Pos_Msg,Physical_Cash_5000,  Physical_Cash_1000, Physical_Cash_500,Physical_Cash_100,Physical_Cash_50, Physical_Cash_10, Physical_Cash_5, Physical_Cash_Other, Updated_On ,Transaction_Time ,shift_Name,POS_Name,Submitted_Cash,User_Name,SDR_ID,Physical_Cash_20) VALUES (" + Conversions.ToString(ObjModel.Shop.ShopID) + ", '" + ObjModel.SDRDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', N'" + ObjModel.PosMsg + "', " + Conversions.ToString(ObjModel.PhysicalCash5000) + ", " + Conversions.ToString(ObjModel.PhysicalCash1000) + ", " + Conversions.ToString(ObjModel.PhysicalCash500) + ", " + Conversions.ToString(ObjModel.PhysicalCash100) + ", " + Conversions.ToString(ObjModel.PhysicalCash50) + ", " + Conversions.ToString(ObjModel.PhysicalCash10) + ", " + Conversions.ToString(ObjModel.PhysicalCash5) + ", " + Conversions.ToString(ObjModel.PhysicalCashOther) + ", '" + ObjModel.UpdatedOn.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + ObjModel.ShiftName + "','" + ObjModel.POSCode + "'," + Conversions.ToString(ObjModel.SumbittedCash) + ",'" + ObjModel.UserName + "','" + ObjModel.SDRID + "', " + Conversions.ToString(ObjModel.PhysicalCash20) + " ) Select Ident_Current('tblPosCashFlowReport') ";
				ObjModel.ActivityLog.LogRef = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
				if (ObjModel.ActivityLog.LogRef == null)
				{
					ObjModel.ActivityLog.LogRef = Conversions.ToString(0);
				}
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblPosCashFlowReport", "POS_CashFlowRpt_ID", ObjModel.Shop.ShopID, sqlTransaction);
				text = " Insert Into tblPosCashFlowReport (POS_CashFlowRpt_ID, Shop_ID, SDR_Date, Pos_Msg,Physical_Cash_5000,  Physical_Cash_1000, Physical_Cash_500,Physical_Cash_100,Physical_Cash_50, Physical_Cash_10, Physical_Cash_5, Physical_Cash_Other, Updated_On ,Transaction_Time ,shift_Name,POS_Name,Submitted_Cash,User_Name,SDR_ID,Physical_Cash_20, Exchange_Rate) VALUES (" + Conversions.ToString(maxID) + "," + Conversions.ToString(ObjModel.Shop.ShopID) + ", '" + ObjModel.SDRDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', N'" + ObjModel.PosMsg + "', " + Conversions.ToString(ObjModel.PhysicalCash5000) + ", " + Conversions.ToString(ObjModel.PhysicalCash1000) + ", " + Conversions.ToString(ObjModel.PhysicalCash500) + ", " + Conversions.ToString(ObjModel.PhysicalCash100) + ", " + Conversions.ToString(ObjModel.PhysicalCash50) + ", " + Conversions.ToString(ObjModel.PhysicalCash10) + ", " + Conversions.ToString(ObjModel.PhysicalCash5) + ", " + Conversions.ToString(ObjModel.PhysicalCashOther) + ", '" + ObjModel.UpdatedOn.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + ObjModel.ShiftName + "','" + ObjModel.POSCode + "'," + Conversions.ToString(ObjModel.SumbittedCash) + ",'" + ObjModel.UserName + "','" + ObjModel.SDRID + "', " + Conversions.ToString(ObjModel.PhysicalCash20) + ", " + Conversions.ToString(ObjModel.ExchanageRate) + " ) ";
				SqlTransaction trans = sqlTransaction;
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			ObjModel.ActivityLog.SQLType = "INSERT";
			ObjModel.ActivityLog.TableName = "tblPosCashFlowReport";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.ScreenTitle = "POS Cash Flow Closing";
			ObjModel.ActivityLog.FormAction = "Save";
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			ObjModel.ActivityLog.RefType = "SRD ID";
			ObjModel.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(ObjModel.ActivityLog, sqlTransaction);
			DateTime transactionDate = ObjModel.TransactionDate;
			string pOSCode = ObjModel.POSCode;
			int shopID = ObjModel.Shop.ShopID;
			object TransactionObject = sqlTransaction;
			double num = GettingPOSOpeningBal(transactionDate, pOSCode, shopID, ref TransactionObject);
			sqlTransaction = (SqlTransaction)TransactionObject;
			int shopID2 = ObjModel.Shop.ShopID;
			DateTime transactionDate2 = ObjModel.TransactionDate;
			int shopID3 = ObjModel.Shop.ShopID;
			string pOSCode2 = ObjModel.POSCode;
			object TransactionObject2 = sqlTransaction;
			string value = funGetMaxPOSDate(shopID3, pOSCode2, ref TransactionObject2);
			sqlTransaction = (SqlTransaction)TransactionObject2;
			DateTime lastClosingDate = Conversions.ToDate(value);
			string pOSCode3 = ObjModel.POSCode;
			object TransactionObject3 = sqlTransaction;
			double num2 = GettingTotalTransactionValueAfterLastClosing(shopID2, transactionDate2, lastClosingDate, pOSCode3, ref TransactionObject3);
			sqlTransaction = (SqlTransaction)TransactionObject3;
			double num3 = num + num2;
			double num4 = ObjModel.PhysicalCashTotal - ObjModel.SumbittedCash;
			double num5 = Math.Round(ObjModel.PhysicalCashTotal - num3, 4);
			string[] array;
			if (!flag)
			{
				array = new string[23]
				{
					" Insert into tblPosOpeningBalance (Dated, Opening_Balance, shop_id, Physical_Cash, Cash_Difference, closing_balance, comments, transaction_time, Pos_name, Pos_Ref_no, System_cash )  values ('",
					ObjModel.SDRDate.ToString("yyyy-MM-dd hh:mm:ss tt"),
					"',",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				string[] array2 = array;
				DateTime transactionDate3 = ObjModel.TransactionDate;
				string pOSCode4 = ObjModel.POSCode;
				int shopID4 = ObjModel.Shop.ShopID;
				TransactionObject2 = sqlTransaction;
				double num6 = GettingPOSOpeningBal(transactionDate3, pOSCode4, shopID4, ref TransactionObject2);
				sqlTransaction = (SqlTransaction)TransactionObject2;
				array2[3] = Conversions.ToString(num6);
				array[4] = ",'";
				array[5] = Conversions.ToString(ObjModel.Shop.ShopID);
				array[6] = "','";
				array[7] = Conversions.ToString(ObjModel.PhysicalCashTotal);
				array[8] = "','";
				array[9] = Conversions.ToString(num5);
				array[10] = "',";
				array[11] = Conversions.ToString(num4);
				array[12] = ",'";
				array[13] = ObjModel.PosMsg;
				array[14] = "','";
				array[15] = ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt");
				array[16] = "','";
				array[17] = ObjModel.POSCode;
				array[18] = "','";
				string[] array3 = array;
				int shopID5 = ObjModel.Shop.ShopID;
				string pOSCode5 = ObjModel.POSCode;
				TransactionObject3 = sqlTransaction;
				string text2 = GettingPOSCode(shopID5, pOSCode5, ref TransactionObject3);
				sqlTransaction = (SqlTransaction)TransactionObject3;
				array3[19] = text2;
				array[20] = "',";
				array[21] = Conversions.ToString(num3);
				array[22] = ") Select Ident_Current('tblPosOpeningBalance') ";
				text = string.Concat(array);
				ObjModel.ActivityLog.LogRef = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblPosOpeningBalance", "pos_open_balance_id", ObjModel.Shop.ShopID, sqlTransaction);
				array = new string[27]
				{
					" Insert into tblPosOpeningBalance (pos_open_balance_id , Dated, Opening_Balance, shop_id, Physical_Cash, Cash_Difference, closing_balance, comments, transaction_time, Pos_name, Pos_Ref_no, System_cash, Exchange_Rate )  values (",
					Conversions.ToString(maxID),
					", '",
					ObjModel.SDRDate.ToString("yyyy-MM-dd hh:mm:ss tt"),
					"',",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				string[] array4 = array;
				DateTime transactionDate4 = ObjModel.TransactionDate;
				string pOSCode6 = ObjModel.POSCode;
				int shopID6 = ObjModel.Shop.ShopID;
				TransactionObject3 = sqlTransaction;
				double num7 = GettingPOSOpeningBal(transactionDate4, pOSCode6, shopID6, ref TransactionObject3);
				sqlTransaction = (SqlTransaction)TransactionObject3;
				array4[5] = Conversions.ToString(num7);
				array[6] = ",'";
				array[7] = Conversions.ToString(ObjModel.Shop.ShopID);
				array[8] = "','";
				array[9] = Conversions.ToString(ObjModel.PhysicalCashTotal);
				array[10] = "','";
				array[11] = Conversions.ToString(num5);
				array[12] = "',";
				array[13] = Conversions.ToString(num4);
				array[14] = ",'";
				array[15] = ObjModel.PosMsg;
				array[16] = "','";
				array[17] = ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt");
				array[18] = "','";
				array[19] = ObjModel.POSCode;
				array[20] = "','";
				array[21] = ObjModel.SDRID;
				array[22] = "',";
				array[23] = Conversions.ToString(num3);
				array[24] = ", ";
				array[25] = Conversions.ToString(ObjModel.ExchanageRate);
				array[26] = ")";
				text = string.Concat(array);
				SqlTransaction trans2 = sqlTransaction;
				string commandText2 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			ObjModel.ActivityLog.SQLType = "INSERT";
			ObjModel.ActivityLog.TableName = "tblPosOpeningBalance";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			if (!flag)
			{
				array = new string[15]
				{
					" insert into tblAccountTransactions (shop_id, account_id, amount, transaction_date,  comments,credit_for,transaction_time,pos_code,Entity_id)  values ('",
					Conversions.ToString(ObjModel.Shop.ShopID),
					"', '",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				string[] array5 = array;
				TransactionObject3 = sqlTransaction;
				long num8 = funGetAccountID("Head Office", ref TransactionObject3);
				sqlTransaction = (SqlTransaction)TransactionObject3;
				array5[3] = Conversions.ToString(num8);
				array[4] = "', '";
				array[5] = Conversions.ToString(ObjModel.SumbittedCash * -1.0);
				array[6] = "', '";
				array[7] = DateAndTime.DateAdd(DateInterval.Minute, -1.0, ObjModel.TransactionDate).ToString("yyyy-MM-dd hh:mm:ss tt");
				array[8] = "', 'Cash From POS', 'POS CASH', '";
				array[9] = ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt");
				array[10] = "' , '";
				array[11] = ObjModel.POSCode;
				array[12] = "',";
				array[13] = ObjModel.SDRID;
				array[14] = ") Select Ident_Current('tblAccountTransactions')";
				text = string.Concat(array);
				ObjModel.ActivityLog.LogRef = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", ObjModel.Shop.ShopID, sqlTransaction);
				array = new string[19]
				{
					" insert into tblAccountTransactions (account_record_id , shop_id, account_id, amount, transaction_date,  comments,credit_for,transaction_time,pos_code,Entity_id, Exchange_Rate)  values (",
					Conversions.ToString(maxID),
					" , '",
					Conversions.ToString(ObjModel.Shop.ShopID),
					"', '",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				string[] array6 = array;
				TransactionObject3 = sqlTransaction;
				long num9 = funGetAccountID("Head Office", ref TransactionObject3);
				sqlTransaction = (SqlTransaction)TransactionObject3;
				array6[5] = Conversions.ToString(num9);
				array[6] = "', '";
				array[7] = Conversions.ToString(ObjModel.SumbittedCash * -1.0);
				array[8] = "', '";
				array[9] = DateAndTime.DateAdd(DateInterval.Minute, -1.0, ObjModel.TransactionDate).ToString("yyyy-MM-dd hh:mm:ss tt");
				array[10] = "', 'Cash From POS', 'POS CASH', '";
				array[11] = DateAndTime.DateAdd(DateInterval.Minute, -1.0, ObjModel.TransactionDate).ToString("yyyy-MM-dd hh:mm:ss tt");
				array[12] = "' , '";
				array[13] = ObjModel.POSCode;
				array[14] = "',";
				array[15] = ObjModel.SDRID;
				array[16] = ", ";
				array[17] = Conversions.ToString(ObjModel.ExchanageRate);
				array[18] = ")";
				text = string.Concat(array);
				SqlTransaction trans3 = sqlTransaction;
				string commandText3 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
			}
			ObjModel.ActivityLog.SQLType = "INSERT";
			ObjModel.ActivityLog.TableName = "tblAccountTransactions";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			array = new string[6]
			{
				" Update tblAccountShopBAB set  Accumulative_balance = Accumulative_balance + ",
				Conversions.ToString(ObjModel.SumbittedCash),
				"  where shop_id ='",
				Conversions.ToString(ObjModel.Shop.ShopID),
				"' and Account_id = ",
				null
			};
			string[] array7 = array;
			TransactionObject3 = sqlTransaction;
			long num10 = funGetAccountID("Head Office", ref TransactionObject3);
			sqlTransaction = (SqlTransaction)TransactionObject3;
			array7[5] = Conversions.ToString(num10);
			text = string.Concat(array);
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "UPDATE";
			ObjModel.ActivityLog.TableName = "tblAccountShopBAB";
			ObjModel.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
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
			sqlTransaction = null;
		}
	}

	public string funGetMaxPOSDate(int ShopID, string POS, [Optional][DefaultParameterValue(null)] ref object TransactionObject)
	{
		string strSql = "SELECT MAX(Dated) AS dated FROM tblPosOpeningBalance WHERE (shop_id = " + Conversions.ToString(ShopID) + ") AND (Pos_name = '" + POS + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = ((TransactionObject == null) ? dALReports.ReturnDataRow(strSql) : dALReports.ReturnDataRow(strSql, (SqlTransaction)TransactionObject));
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM";
			}
			return Conversions.ToString(dataRow[0]);
		}
		return global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM";
	}

	public DateTime funGetLastClosing(int ShopID, string POSCode, [Optional][DefaultParameterValue(null)] ref object TransactionObject, string SourceDate = "")
	{
		string strSql;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SourceDate, "", TextCompare: true) == 0)
		{
			strSql = " Select max(Dated) as Closing_Date from tblPosOpeningBalance Where shop_id = '" + Conversions.ToString(ShopID) + "' AND Pos_name ='" + POSCode + "' GROUP BY shop_id ";
		}
		else
		{
			DateTime dateTime = Conversions.ToDate(SourceDate);
			strSql = " Select max(Dated) as Closing_Date from tblPosOpeningBalance Where shop_id = '" + Conversions.ToString(ShopID) + "' AND Dated < '" + Strings.Format(Conversions.ToDate(SourceDate), "yyyy-MM-dd hh:mm:ss tt") + "'  AND Pos_name ='" + POSCode + "' GROUP BY shop_id ";
		}
		DALReports dALReports = new DALReports();
		DataRow dataRow = ((TransactionObject == null) ? dALReports.ReturnDataRow(strSql) : dALReports.ReturnDataRow(strSql, (SqlTransaction)TransactionObject));
		if (dataRow != null)
		{
			return Conversions.ToDate(dataRow[0]);
		}
		return Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
	}

	public double GettingPOSOpeningBal(DateTime TransactionDate, string POSCode, int ShopID, [Optional][DefaultParameterValue(null)] ref object TransactionObject)
	{
		string strSql = " SELECT closing_balance  FROM  tblPosOpeningBalance  WHERE (Pos_open_balance_id IN (SELECT MAX(Pos_open_balance_id) FROM tblPosOpeningBalance  WHERE  (Shop_id = '" + Conversions.ToString(ShopID) + "') AND (Pos_Name = '" + POSCode + "') and (transaction_time  < '" + TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' )))";
		DALReports dALReports = new DALReports();
		DataRow dataRow = ((TransactionObject == null) ? dALReports.ReturnDataRow(strSql) : dALReports.ReturnDataRow(strSql, (SqlTransaction)TransactionObject));
		if (dataRow != null)
		{
			return Conversions.ToDouble(dataRow[0]);
		}
		return 0.0;
	}

	public double GettingTotalTransactionValueAfterLastClosing(int ShopID, DateTime newClosingDate, DateTime lastClosingDate, string POSCode, [Optional][DefaultParameterValue(null)] ref object TransactionObject)
	{
		string strSql = "SELECT sum(b.amount) AS Amount  FROM tblAccountTransactions b  Where b.shop_id ='" + Conversions.ToString(ShopID) + "'  AND  (isCreditSales is NUll) And b.transaction_time > '" + lastClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and b.transaction_time <='" + newClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'   And b.Pos_Code ='" + POSCode + "' AND (Credit_For <> 'Customer Alteration')  AND (b.account_id NOT IN   (select account_id from tblDefAccountHeads where field_name in('Credit Card','Bank Cheque'))) ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = ((TransactionObject == null) ? dALReports.ReturnDataRow(strSql) : dALReports.ReturnDataRow(strSql, (SqlTransaction)TransactionObject));
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public string GettingPOSCode(int ShopID, string POSCode, [Optional][DefaultParameterValue(null)] ref object TransactionObject)
	{
		string strSql = " SELECT MAX (SDR_ID) FROM tblPosCashFlowReport  WHERE  (Shop_id = '" + Conversions.ToString(ShopID) + "') AND (Pos_Name = '" + POSCode + "') ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = ((TransactionObject == null) ? dALReports.ReturnDataRow(strSql) : dALReports.ReturnDataRow(strSql, (SqlTransaction)TransactionObject));
		return Conversions.ToString(dataRow[0]);
	}

	public double funGetCustomerBalance(int ShopID, DateTime newClosingDate, string POSCode, [Optional][DefaultParameterValue(null)] ref object TransactionObject)
	{
		double num = 0.0;
		double num2 = 0.0;
		string strSql = " SELECT SUM(amount) AS total_receipts  From tblMemberReceipts  WHERE (transaction_type = 'CustReceipt') AND (transaction_time  > '" + Conversions.ToString(funGetLastClosing(ShopID, POSCode, ref TransactionObject)) + "') and transaction_time <='" + Conversions.ToString(newClosingDate) + "' And Pos_code ='" + POSCode + "'  AND Shop_ID = " + Conversions.ToString(ShopID);
		DALReports dALReports = new DALReports();
		DataRow dataRow = ((TransactionObject == null) ? dALReports.ReturnDataRow(strSql) : dALReports.ReturnDataRow(strSql, (SqlTransaction)TransactionObject));
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		strSql = " SELECT SUM(amount) AS total_payments  From tblMemberReceipts  WHERE  (transaction_type = 'CustPayment')  AND (transaction_time  > '" + Conversions.ToString(funGetLastClosing(ShopID, POSCode, ref TransactionObject)) + "') and transaction_time <='" + Conversions.ToString(newClosingDate) + "' And Pos_code ='" + POSCode + "'  AND Shop_ID = " + Conversions.ToString(ShopID);
		DataRow dataRow2 = ((TransactionObject == null) ? dALReports.ReturnDataRow(strSql) : dALReports.ReturnDataRow(strSql, (SqlTransaction)TransactionObject));
		num2 = ((dataRow2 == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2[0])) ? 0.0 : Conversions.ToDouble(dataRow2[0])));
		return num - num2;
	}

	public long funGetAccountID(string AccountName, [Optional][DefaultParameterValue(null)] ref object TransactionObject)
	{
		string strSql = "select account_id from tblDefAccountHeads where field_name ='" + AccountName + "'";
		DALReports dALReports = new DALReports();
		DataRow dataRow = ((TransactionObject == null) ? dALReports.ReturnDataRow(strSql) : dALReports.ReturnDataRow(strSql, (SqlTransaction)TransactionObject));
		return Conversions.ToLong(dataRow[0]);
	}

	public object UpdateData(ModelDailyCashFlow ObjModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblPosCashFlowReport  SET  Shop_ID = " + Conversions.ToString(ObjModel.Shop.ShopID) + ",  SDR_Date = '" + Conversions.ToString(ObjModel.SDRDate) + "',  Pos_Msg = N'" + Strings.Replace(ObjModel.PosMsg, "'", "''", 1, -1, CompareMethod.Text) + "',  Physical_Cash_5000 = " + Conversions.ToString(ObjModel.PhysicalCash5000) + ",  Physical_Cash_1000  = " + Conversions.ToString(ObjModel.PhysicalCash1000) + ",  Physical_Cash_500 = " + Conversions.ToString(ObjModel.PhysicalCash500) + ",  Physical_Cash_100 = " + Conversions.ToString(ObjModel.PhysicalCash100) + ",  Physical_Cash_50 = " + Conversions.ToString(ObjModel.PhysicalCash50) + ",  Physical_Cash_10 = " + Conversions.ToString(ObjModel.PhysicalCash10) + ",  Physical_Cash_5 = " + Conversions.ToString(ObjModel.PhysicalCash5) + ",  Physical_Cash_Other = " + Conversions.ToString(ObjModel.PhysicalCashOther) + ",  Updated_On = '" + Conversions.ToString(ObjModel.UpdatedOn) + "', Submitted_Cash = " + Conversions.ToString(ObjModel.SumbittedCash) + " WHERE SDR_ID = " + ObjModel.SDRID + " and Shop_ID = " + Conversions.ToString(ObjModel.Shop.ShopID) + " and Pos_name = " + Strings.Replace(ObjModel.PosMsg, "'", "''", 1, -1, CompareMethod.Text) + "";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "Update";
			ObjModel.ActivityLog.TableName = "tblPosCashFlowReport";
			ObjModel.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			ObjModel.ActivityLog.FormAction = "Update";
			ObjModel.ActivityLog.LogRef = ObjModel.SDRID;
			ObjModel.ActivityLog.RefType = "SDR ID";
			UtilityDAL.BuildActivityLog(ObjModel.ActivityLog, sqlTransaction);
			DateTime transactionDate = ObjModel.TransactionDate;
			string pOSCode = ObjModel.POSCode;
			int shopID = ObjModel.Shop.ShopID;
			object TransactionObject = sqlTransaction;
			double num = GettingPOSOpeningBal(transactionDate, pOSCode, shopID, ref TransactionObject);
			sqlTransaction = (SqlTransaction)TransactionObject;
			int shopID2 = ObjModel.Shop.ShopID;
			DateTime transactionDate2 = ObjModel.TransactionDate;
			int shopID3 = ObjModel.Shop.ShopID;
			string pOSCode2 = ObjModel.POSCode;
			object TransactionObject2 = sqlTransaction;
			DateTime lastClosingDate = funGetLastClosing(shopID3, pOSCode2, ref TransactionObject2);
			sqlTransaction = (SqlTransaction)TransactionObject2;
			string pOSCode3 = ObjModel.POSCode;
			object TransactionObject3 = sqlTransaction;
			double num2 = GettingTotalTransactionValueAfterLastClosing(shopID2, transactionDate2, lastClosingDate, pOSCode3, ref TransactionObject3);
			sqlTransaction = (SqlTransaction)TransactionObject3;
			double num3 = num - num2;
			int shopID4 = ObjModel.Shop.ShopID;
			DateTime transactionDate3 = ObjModel.TransactionDate;
			string pOSCode4 = ObjModel.POSCode;
			TransactionObject3 = sqlTransaction;
			double num4 = funGetCustomerBalance(shopID4, transactionDate3, pOSCode4, ref TransactionObject3);
			sqlTransaction = (SqlTransaction)TransactionObject3;
			double num5 = num3 + num4;
			double num6 = ObjModel.PhysicalCashTotal - num5;
			string[] array = new string[19]
			{
				" Update tblPosOpeningBalance  SET Opening_Balance = ", null, null, null, null, null, null, null, null, null,
				null, null, null, null, null, null, null, null, null
			};
			string[] array2 = array;
			DateTime transactionDate4 = ObjModel.TransactionDate;
			string pOSCode5 = ObjModel.POSCode;
			int shopID5 = ObjModel.Shop.ShopID;
			TransactionObject2 = sqlTransaction;
			double num7 = GettingPOSOpeningBal(transactionDate4, pOSCode5, shopID5, ref TransactionObject2);
			sqlTransaction = (SqlTransaction)TransactionObject2;
			array2[1] = Conversions.ToString(num7);
			array[2] = ",  Dated ='";
			array[3] = Conversions.ToString(ObjModel.SDRDate);
			array[4] = "', Physical_Cash ='";
			array[5] = Conversions.ToString(ObjModel.PhysicalCashTotal);
			array[6] = "', Cash_Difference = '";
			array[7] = Conversions.ToString(num6);
			array[8] = "', closing_balance = ";
			array[9] = Conversions.ToString(num5);
			array[10] = ", transaction_time = '";
			array[11] = Conversions.ToString(ObjModel.TransactionDate);
			array[12] = "' Where (Pos_Ref_no = ";
			string[] array3 = array;
			int shopID6 = ObjModel.Shop.ShopID;
			string pOSCode6 = ObjModel.POSCode;
			TransactionObject3 = sqlTransaction;
			string text2 = GettingPOSCode(shopID6, pOSCode6, ref TransactionObject3);
			sqlTransaction = (SqlTransaction)TransactionObject3;
			array3[13] = text2;
			array[14] = ") And (shop_id = ";
			array[15] = Conversions.ToString(ObjModel.Shop.ShopID);
			array[16] = ") And (Pos_name = ";
			array[17] = ObjModel.POSCode;
			array[18] = ")";
			text = string.Concat(array);
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "Update";
			ObjModel.ActivityLog.TableName = "tblPosOpeningBalance";
			ObjModel.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			ObjModel.ActivityLog.FormAction = "Update";
			ObjModel.ActivityLog.LogRef = ObjModel.SDRID;
			ActivityLog activityLog = ObjModel.ActivityLog;
			int shopID7 = ObjModel.Shop.ShopID;
			string pOSCode7 = ObjModel.POSCode;
			TransactionObject3 = sqlTransaction;
			string refType = GettingPOSCode(shopID7, pOSCode7, ref TransactionObject3);
			sqlTransaction = (SqlTransaction)TransactionObject3;
			activityLog.RefType = refType;
			UtilityDAL.BuildActivityLog(ObjModel.ActivityLog, sqlTransaction);
			text = " UPDATE tblAccountTransactions SET amount = " + Conversions.ToString(ObjModel.SumbittedCash * -1.0) + "  WHERE (Entity_id = " + ObjModel.SDRID + ") AND (pos_code = '" + ObjModel.POSCode + "') AND (credit_for = 'POS CASH') And (shop_id ='" + Conversions.ToString(ObjModel.Shop.ShopID) + "')";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "Update";
			ObjModel.ActivityLog.TableName = "tblAccountTransactions";
			ObjModel.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			ObjModel.ActivityLog.FormAction = "Update";
			ObjModel.ActivityLog.LogRef = ObjModel.SDRID;
			ObjModel.ActivityLog.RefType = "Entity_id";
			UtilityDAL.BuildActivityLog(ObjModel.ActivityLog, sqlTransaction);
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
			sqlTransaction = null;
		}
	}

	public object DeleteData(ModelDailyCashFlow ObjModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete FROM tblPosCashFlowReport  WHERE SDR_ID = '" + ObjModel.SDRID + "' And Pos_Name = '" + Strings.Replace(ObjModel.POSCode, "'", "''", 1, -1, CompareMethod.Text) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "Delete";
			ObjModel.ActivityLog.TableName = "tblPosCashFlowReport";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			ObjModel.ActivityLog.ScreenTitle = "POS Cash Flow Report";
			ObjModel.ActivityLog.FormAction = "Delete";
			ObjModel.ActivityLog.LogRef = ObjModel.SDRID;
			ObjModel.ActivityLog.RefType = "SDR ID";
			ObjModel.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(ObjModel.ActivityLog, sqlTransaction);
			text = " Delete tblPosOpeningBalance  Where (Pos_Ref_no = '" + ObjModel.SDRID + "') And Pos_Name = '" + ObjModel.POSCode + "' ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "Delete";
			ObjModel.ActivityLog.TableName = "tblPosOpeningBalance";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			text = " DELETE FROM tblAccountTransactions WHERE (Entity_id = " + ObjModel.SDRID + ") AND (pos_code = '" + ObjModel.POSCode + "') AND (credit_for = 'POS CASH') And (shop_id ='" + Conversions.ToString(ObjModel.Shop.ShopID) + "') ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "DELETE";
			ObjModel.ActivityLog.TableName = "tblAccountTransactions";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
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
			sqlTransaction = null;
		}
	}

	public bool SetReport(string strSQL, string POSCode, int ShopID)
	{
		string text = "";
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			text = "DELETE FROM tbltmpPosReport WHERE (ShopID = " + Conversions.ToString(ShopID) + ") AND (POS_name = '" + POSCode + "')";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			text = " INSERT INTO tbltmpPosReport " + strSQL;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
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
			sqlTransaction = null;
		}
	}

	public void ReportShiftInventory(string strSQL)
	{
		string text = "";
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			text = "Drop VIEW dbo.vwShiftInv";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			text = "Create VIEW dbo.vwShiftInv  As \n" + strSQL;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			sqlTransaction.Commit();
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
			sqlTransaction = null;
		}
	}
}
