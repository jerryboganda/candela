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
public class CustomerReceiptDAL
{
	[DebuggerNonUserCode]
	public CustomerReceiptDAL()
	{
	}

	public bool IsValidateForSave(CustomerReceipt ObjMODALCustomerReceipt, double ShopID, int MemberShopID)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		try
		{
			string commandText;
			if (ShopID == (double)MemberShopID)
			{
				commandText = "SELECT closing_date as LastClosing From tblMemberClosing Where (member_id =  " + Conversions.ToString(ObjMODALCustomerReceipt.Customer.MemberID) + ") and shop_id = " + Conversions.ToString(MemberShopID);
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (!sqlDataReader.HasRows)
				{
					throw new Exception("Define Customer Opening Balance First");
				}
			}
			commandText = "SELECT member_receipt_id From tblMemberReceipts Where (receipt_no= N'" + ObjMODALCustomerReceipt.ReceiptNO + "')  and transaction_type='" + text + "' and member_receipt_id <> '" + Conversions.ToString(ObjMODALCustomerReceipt.CustomerReceiptID) + "' and shop_id = '" + Conversions.ToString(ShopID) + "' ";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("Receipt No already exists against Customer");
				}
			}
			commandText = "SELECT max(closing_date) as LastClosing From tblMemberClosing Where (Member_id =  " + Conversions.ToString(ObjMODALCustomerReceipt.Customer.MemberID) + ") and shop_id = " + Conversions.ToString(MemberShopID);
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					sqlDataReader3.Read();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])))
					{
						return true;
					}
					if (DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])).Date, ObjMODALCustomerReceipt.TransactionDate.Date) >= 0)
					{
						throw new Exception("Receipt date must be greater than Last Closing of Customer " + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])).Date.ToString("dd/MM/yyyy"));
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

	public bool IsValidateForUpdateDelete(CustomerReceipt ObjMODALCustomerReceipt, DateTime dtTrans, double ShopID, int MemberShopID)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		try
		{
			string commandText = "SELECT member_receipt_id From tblMemberReceipts Where (receipt_no= N'" + ObjMODALCustomerReceipt.ReceiptNO + "')  and transaction_type='" + text + "'  and member_receipt_id <> '" + Conversions.ToString(ObjMODALCustomerReceipt.CustomerReceiptID) + "' and shop_id = '" + Conversions.ToString(ShopID) + "' ";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Receipt No already exists against Customer");
				}
			}
			commandText = "SELECT max(closing_date) as LastClosing From tblMemberClosing Where (member_id =  " + Conversions.ToString(ObjMODALCustomerReceipt.Customer.MemberID) + ")and shop_id = " + Conversions.ToString(MemberShopID);
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					sqlDataReader2.Read();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader2["LastClosing"])))
					{
						return true;
					}
					if (DateTime.Compare(dtTrans, Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader2["LastClosing"]))) <= 0)
					{
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Receipt can not be Deleted\\Updated because \r\nLast closing date [", sqlDataReader2["LastClosing"]), "] is greater than  the Receipt date")));
					}
					if (DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader2["LastClosing"])).Date, ObjMODALCustomerReceipt.TransactionDate.Date) >= 0)
					{
						throw new Exception("Receipt date must be greater than Last Closing of  Customer [" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader2["LastClosing"])).Date.ToString("dd/MM/yyyy") + "]");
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

	public bool IsValidateForDelete(CustomerReceipt ObjCustomerReceipt)
	{
		try
		{
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int funGetNewID(int ShopId, SqlTransaction objTrans = null)
	{
		try
		{
			string commandText = "SELECT   ISNULL(MAX(member_receipt_id),0)+1 AS ID  FROM         tblMemberReceipts WHERE     (shop_id = " + Conversions.ToString(ShopId) + ")";
			if (objTrans == null)
			{
				return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			}
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(objTrans, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private long GetCustomerCreditLimit(int pvCustomerID, int ShopID)
	{
		try
		{
			string commandText = "SELECT credit_limit From tblMemberInfo Where (member_id = " + Conversions.ToString(pvCustomerID) + ")and shop_id = " + Conversions.ToString(ShopID);
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
			}
			return -1L;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funSaveCustomerAndVendorAccounts(ref CustomerReceipt ObjCustomerReceipt, DateTime Transdate, SqlTransaction Trans, string Transaction_comments = "", int Action = 1, string strTransactionEntity = "", int strTransactionMode = 1)
	{
		try
		{
			int digits = 2;
			CommonDAL commonDAL = new CommonDAL();
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(Transdate.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			switch (Action)
			{
			case 2:
				MaintainShopAccountBalanceForEntityAccounts(ref ObjCustomerReceipt, Trans, strTransactionEntity);
				break;
			case 3:
				MaintainShopAccountBalanceForEntityAccounts(ref ObjCustomerReceipt, Trans, strTransactionEntity);
				return true;
			}
			string commandText = "select account_id, field_name  from tblDefAccountHeads ";
			long num = default(long);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				while (sqlDataReader.Read())
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTransactionEntity, Convert.ToString(RuntimeHelpers.GetObjectValue(sqlDataReader["field_name"])), TextCompare: true) == 0)
					{
						num = checked((long)Math.Round(Convert.ToSingle(RuntimeHelpers.GetObjectValue(sqlDataReader["Account_id"]))));
					}
				}
			}
			if (Action == 2)
			{
				commandText = ((strTransactionMode == 2) ? ((ObjCustomerReceipt.PaymentTypeID != 4) ? ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  amount= " + Conversions.ToString(Math.Round(ObjCustomerReceipt.Amount, digits)) + ",  comments = N'" + Transaction_comments + "' ,transaction_time ='" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "', account_id='" + Conversions.ToString(num) + "',Transaction_Entity = '" + strTransactionEntity + "' where entity_id=" + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + " and   credit_for = 'Customer Sales'   and shop_id =" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "") : ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  amount= " + Conversions.ToString(Math.Round(ObjCustomerReceipt.CashAmount, digits)) + ",  comments = N'" + Transaction_comments + "' ,transaction_time ='" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "', account_id='" + Conversions.ToString(num) + "',Transaction_Entity = '" + strTransactionEntity + "' where entity_id=" + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + " and   credit_for = 'Customer Sales'   and shop_id =" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "")) : ((ObjCustomerReceipt.CustomerReceiptID != 4) ? ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  amount= " + Conversions.ToString(Math.Round(ObjCustomerReceipt.Amount, digits)) + ",  comments = N'" + Transaction_comments + "',transaction_time='" + Conversions.ToString(ObjCustomerReceipt.TransactionDate) + "', account_id='" + Conversions.ToString(num) + "',Transaction_Entity = '" + strTransactionEntity + "' where entity_id=" + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + " and   credit_for = 'Vendor Cash Purchase'  and shop_id =" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "") : ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  amount= " + Conversions.ToString(Math.Round(ObjCustomerReceipt.CashAmount, digits)) + ",  comments = N'" + Transaction_comments + "',transaction_time='" + Conversions.ToString(ObjCustomerReceipt.TransactionDate) + "', account_id='" + Conversions.ToString(num) + "',Transaction_Entity = '" + strTransactionEntity + "' where entity_id=" + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + " and   credit_for = 'Vendor Cash Purchase'  and shop_id =" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "")));
				SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null);
				ObjCustomerReceipt.ActivityLog.SQLType = "Update";
				ObjCustomerReceipt.ActivityLog.TableName = "tblAccountTransactions";
				ObjCustomerReceipt.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, Trans);
			}
			if (Action == 1)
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
				if (strTransactionMode == 2)
				{
					if (!flag)
					{
						commandText = ((ObjCustomerReceipt.PaymentTypeID != 4) ? ("insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerReceipt.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ",'" + Transaction_comments + "','Customer Sales','" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerReceipt.PostCode + "')") : ("insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerReceipt.CashAmount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ",'" + Transaction_comments + "','Customer Sales','" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerReceipt.PostCode + "')"));
						string commandText2 = commandText;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					}
					else
					{
						int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", ObjCustomerReceipt.Shop.ShopID, Trans);
						commandText = ((ObjCustomerReceipt.PaymentTypeID != 4) ? ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerReceipt.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ",'" + Transaction_comments + "','Customer Sales','" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerReceipt.PostCode + "')") : ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerReceipt.CashAmount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ",'" + Transaction_comments + "','Customer Sales','" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerReceipt.PostCode + "')"));
						string commandText3 = commandText;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					}
				}
				else if (!flag)
				{
					commandText = ((ObjCustomerReceipt.CustomerReceiptID != 4) ? ("insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(Transdate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerReceipt.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ",'" + Transaction_comments + "','Vendor Cash Purchase','" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerReceipt.PostCode + "')") : ("insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(Transdate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerReceipt.CashAmount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ",'" + Transaction_comments + "','Vendor Cash Purchase','" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerReceipt.PostCode + "')"));
					string commandText4 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText4, null, ref RecrodAffected);
				}
				else
				{
					int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", ObjCustomerReceipt.Shop.ShopID, Trans);
					commandText = ((ObjCustomerReceipt.CustomerReceiptID != 4) ? ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(Transdate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerReceipt.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ",'" + Transaction_comments + "','Vendor Cash Purchase','" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerReceipt.PostCode + "')") : ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(Transdate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerReceipt.CashAmount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ",'" + Transaction_comments + "','Vendor Cash Purchase','" + Strings.Format(ObjCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerReceipt.PostCode + "')"));
					string commandText5 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText5, null, ref RecrodAffected);
				}
				ObjCustomerReceipt.ActivityLog.SQLType = "Insert";
				ObjCustomerReceipt.ActivityLog.TableName = "tblAccountTransactions";
				ObjCustomerReceipt.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, Trans);
				if (Action == 1)
				{
					MaintainShopAccountBalanceForEntityAccounts(ref ObjCustomerReceipt, Trans, strTransactionEntity);
				}
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void MaintainShopAccountBalanceForEntityAccounts(ref CustomerReceipt ObjCustomerReceipt, SqlTransaction Trans, string strTransactionEntity)
	{
		string text = "Update tblAccountShopBAB set   Accumulative_balance = Accumulative_balance + " + Conversions.ToString(Conversion.Val(ObjCustomerReceipt.Amount)) + "  where shop_id =" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + " and Account_id =" + Conversions.ToString(GetAccountID(strTransactionEntity)) + "";
		SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null);
		ObjCustomerReceipt.ActivityLog.SQLType = "Update";
		ObjCustomerReceipt.ActivityLog.TableName = "tblAccountShopBAB";
		ObjCustomerReceipt.ActivityLog.SQL = text;
		UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, Trans);
	}

	private long GetAccountID(string Ac_Name)
	{
		long num = 0L;
		string commandText = "select account_id from tblDefAccountHeads where field_name ='" + Ac_Name + "'";
		using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
		{
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					num = checked((long)Math.Round(Convert.ToSingle(RuntimeHelpers.GetObjectValue(sqlDataReader["account_id"]))));
				}
			}
			else
			{
				num = 0L;
			}
		}
		long result = default(long);
		return result;
	}

	public bool Add(CustomerReceipt objCustomerReceipt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift_Type");
			string commandText = "Select Getdate()";
			DateTime dateTime = default(DateTime);
			DateTime dateTime2;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				while (sqlDataReader.Read())
				{
					dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
					dateTime2 = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
				}
				dateTime = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) != 0) ? new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, Conversions.ToInteger("23"), Conversions.ToInteger("59"), Conversions.ToInteger("00")) : Conversions.ToDate(Strings.Format(dateTime)));
				dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
			}
			dateTime2 = CBOCollectionDAL.GetServerDateTime();
			objCustomerReceipt.CustomerReceiptID = funGetNewID(objCustomerReceipt.Shop.ShopID);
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
			if ((objCustomerReceipt.ListOfTenderPaymentDetails.Count == 0) & (objCustomerReceipt.PaymentTypeID == 4))
			{
				objCustomerReceipt.PaymentTypeID = 1;
			}
			if (!flag)
			{
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Cash_Amount)  values (" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID), ", "), Conversions.ToString(objCustomerReceipt.Shop.ShopID)), ","), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), ",N'"), objCustomerReceipt.ReceiptNO), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerReceipt.Amount)), ",N'"), objCustomerReceipt.BankName), "',N'"), objCustomerReceipt.ChequeNo), "', "), Conversions.ToString(objCustomerReceipt.PaymentTypeID)), ",'"), text), "',N'"), objCustomerReceipt.Comments), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerReceipt.PostCode), "','"), Conversions.ToString(objCustomerReceipt.MemberShopID)), "',"), Interaction.IIf(objCustomerReceipt.CreditCard.CreditCardID == 0, "NULL", objCustomerReceipt.CreditCard.CreditCardID)), ","), objCustomerReceipt.CashAmount), ")"), "  Select ident_current('tblMemberReceipts')"));
				objCustomerReceipt.CustomerReceiptID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblMemberReceipts", "pk_id", objCustomerReceipt.Shop.ShopID, sqlTransaction);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (pk_id , member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Exchange_Rate,Cash_Amount,ResCode_543Pay,ResMsg_543Pay,PaymentID_543Pay,RefNum_543Pay)  values (" + Conversions.ToString(maxID), " , "), Conversions.ToString(objCustomerReceipt.CustomerReceiptID)), ", "), Conversions.ToString(objCustomerReceipt.Shop.ShopID)), ","), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), ",N'"), objCustomerReceipt.ReceiptNO), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerReceipt.Amount)), ",N'"), objCustomerReceipt.BankName), "',N'"), objCustomerReceipt.ChequeNo), "', "), Conversions.ToString(objCustomerReceipt.PaymentTypeID)), ",'"), text), "',N'"), objCustomerReceipt.Comments), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerReceipt.PostCode), "','"), Conversions.ToString(objCustomerReceipt.MemberShopID)), "',"), Interaction.IIf(objCustomerReceipt.CreditCard.CreditCardID == 0, "NULL", objCustomerReceipt.CreditCard.CreditCardID)), ","), objCustomerReceipt.ExchanageRate), ","), objCustomerReceipt.CashAmount), ",'"), objCustomerReceipt.RespCode), "','"), objCustomerReceipt.RespMessage), "','"), objCustomerReceipt.PaymentID), "','"), objCustomerReceipt.ReferenceNum), "')"));
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			objCustomerReceipt.ActivityLog.SQLType = "INSERT";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, sqlTransaction);
			commandText = "update tblMemberReceipts Set member_receipt_id=pk_id where pk_id=" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID);
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			objCustomerReceipt.ActivityLog.SQLType = "UPDATE";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, sqlTransaction);
			string right = "CustomerReceipt";
			if (objCustomerReceipt.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objCustomerReceipt.ListOfTenderPaymentDetails)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( " + Conversions.ToString(objCustomerReceipt.Shop.ShopID), ", "), Conversions.ToString(objCustomerReceipt.CustomerReceiptID)), ", "), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), right), "')  "));
					string commandText3 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					objCustomerReceipt.ActivityLog.SQLType = "Insert";
					objCustomerReceipt.ActivityLog.TableName = "tblCashTenders";
					objCustomerReceipt.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, sqlTransaction);
				}
			}
			if (objCustomerReceipt.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, sqlTransaction, "Customer Receipt via Credit Card from " + objCustomerReceipt.Customer.MemberName + "; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Credit Card", 2))
				{
					goto IL_0af6;
				}
				sqlTransaction.Rollback();
			}
			else if (objCustomerReceipt.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, sqlTransaction, "Customer Receipt via Check from " + objCustomerReceipt.Customer.MemberName + "; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Bank Cheque", 2))
				{
					goto IL_0af6;
				}
				sqlTransaction.Rollback();
			}
			else if (objCustomerReceipt.PaymentTypeID == 4)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, sqlTransaction, "Customer Receipt via Multi Payments from " + objCustomerReceipt.Customer.MemberName + "; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Customer", 2))
				{
					goto IL_0af6;
				}
				sqlTransaction.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, sqlTransaction, "Customer Receipt via Cash from " + objCustomerReceipt.Customer.MemberName + "; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Customer", 2))
				{
					goto IL_0af6;
				}
				sqlTransaction.Rollback();
			}
			goto end_IL_0029;
			IL_0af6:
			commandText = "update tblMemberReceipts Set SyncDate = GetDate() where pk_id=" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID) + " AND shop_id=" + Conversions.ToString(objCustomerReceipt.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			objCustomerReceipt.ActivityLog.SQLType = "UPDATE";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, sqlTransaction);
			objCustomerReceipt.ActivityLog.FormAction = "Save";
			objCustomerReceipt.ActivityLog.LogRef = Conversions.ToString(objCustomerReceipt.CustomerReceiptID);
			objCustomerReceipt.ActivityLog.RefType = "Customer Receipt ID";
			UtilityDAL.BuildActivityLog(objCustomerReceipt.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			result = true;
			return result;
			end_IL_0029:;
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
		return result;
	}

	public bool Add(CustomerReceipt objCustomerReceipt, SqlTransaction trans, string ScreenName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		sqlConnection.Open();
		bool result = default(bool);
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift_Type");
			string commandText = "Select Getdate()";
			DateTime dateTime = default(DateTime);
			DateTime dateTime2;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				while (sqlDataReader.Read())
				{
					dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
					dateTime2 = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
				}
				dateTime = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) != 0) ? new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, Conversions.ToInteger("23"), Conversions.ToInteger("59"), Conversions.ToInteger("00")) : Conversions.ToDate(Strings.Format(dateTime)));
				dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
			}
			dateTime2 = CBOCollectionDAL.GetServerDateTime();
			objCustomerReceipt.CustomerReceiptID = funGetNewID(objCustomerReceipt.Shop.ShopID);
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
			if (!flag)
			{
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Cash_Amount)  values (" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID), ", "), Conversions.ToString(objCustomerReceipt.Shop.ShopID)), ","), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), ",N'"), objCustomerReceipt.ReceiptNO), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerReceipt.Amount)), ",N'"), objCustomerReceipt.BankName), "',N'"), objCustomerReceipt.ChequeNo), "', "), Conversions.ToString(objCustomerReceipt.PaymentTypeID)), ",'"), text), "',N'"), objCustomerReceipt.Comments), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerReceipt.PostCode), "','"), Conversions.ToString(objCustomerReceipt.MemberShopID)), "',"), Interaction.IIf(objCustomerReceipt.CreditCard.CreditCardID == 0, "NULL", objCustomerReceipt.CreditCard.CreditCardID)), ","), objCustomerReceipt.CashAmount), ")"), "  Select ident_current('tblMemberReceipts')"));
				objCustomerReceipt.CustomerReceiptID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblMemberReceipts", "pk_id", objCustomerReceipt.Shop.ShopID, trans);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (pk_id , member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Exchange_Rate,Cash_Amount,ResCode_543Pay,ResMsg_543Pay,PaymentID_543Pay,RefNum_543Pay)  values (" + Conversions.ToString(maxID), " , "), Conversions.ToString(objCustomerReceipt.CustomerReceiptID)), ", "), Conversions.ToString(objCustomerReceipt.Shop.ShopID)), ","), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), ",N'"), objCustomerReceipt.ReceiptNO), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerReceipt.Amount)), ",N'"), objCustomerReceipt.BankName), "',N'"), objCustomerReceipt.ChequeNo), "', "), Conversions.ToString(objCustomerReceipt.PaymentTypeID)), ",'"), text), "',N'"), objCustomerReceipt.Comments), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerReceipt.PostCode), "','"), Conversions.ToString(objCustomerReceipt.MemberShopID)), "',"), Interaction.IIf(objCustomerReceipt.CreditCard.CreditCardID == 0, "NULL", objCustomerReceipt.CreditCard.CreditCardID)), ","), objCustomerReceipt.ExchanageRate), ","), objCustomerReceipt.CashAmount), ",'"), objCustomerReceipt.RespCode), "','"), objCustomerReceipt.RespMessage), "','"), objCustomerReceipt.PaymentID), "','"), objCustomerReceipt.ReferenceNum), "')"));
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			objCustomerReceipt.ActivityLog.SQLType = "INSERT";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, trans);
			commandText = "update tblMemberReceipts Set member_receipt_id=pk_id where pk_id=" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID);
			SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
			objCustomerReceipt.ActivityLog.SQLType = "UPDATE";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, trans);
			string right = "CustomerReceipt";
			if (objCustomerReceipt.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objCustomerReceipt.ListOfTenderPaymentDetails)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( " + Conversions.ToString(objCustomerReceipt.Shop.ShopID), ", "), Conversions.ToString(objCustomerReceipt.CustomerReceiptID)), ", "), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), right), "')  "));
					string commandText3 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					objCustomerReceipt.ActivityLog.SQLType = "Insert";
					objCustomerReceipt.ActivityLog.TableName = "tblCashTenders";
					objCustomerReceipt.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, trans);
				}
			}
			if (objCustomerReceipt.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, trans, "Customer Receipt via Credit Card from " + objCustomerReceipt.Customer.MemberName + "; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Credit Card", 2))
				{
					goto IL_0ab7;
				}
				trans.Rollback();
			}
			else if (objCustomerReceipt.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, trans, "Customer Receipt via Check from " + objCustomerReceipt.Customer.MemberName + "; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Bank Cheque", 2))
				{
					goto IL_0ab7;
				}
				trans.Rollback();
			}
			else if (objCustomerReceipt.PaymentTypeID == 4)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, trans, "Customer Receipt via Multi Payments from " + objCustomerReceipt.Customer.MemberName + "; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Customer", 2))
				{
					goto IL_0ab7;
				}
				trans.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, trans, "Customer Receipt via Cash from " + objCustomerReceipt.Customer.MemberName + "; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Customer", 2))
				{
					goto IL_0ab7;
				}
				trans.Rollback();
			}
			goto end_IL_0021;
			IL_0ab7:
			commandText = "update tblMemberReceipts Set SyncDate = GetDate() where pk_id=" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID) + " AND shop_id=" + Conversions.ToString(objCustomerReceipt.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
			objCustomerReceipt.ActivityLog.SQLType = "UPDATE";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, trans);
			objCustomerReceipt.ActivityLog.FormAction = "Save";
			objCustomerReceipt.ActivityLog.LogRef = Conversions.ToString(objCustomerReceipt.CustomerReceiptID);
			objCustomerReceipt.ActivityLog.RefType = "Customer Receipt ID";
			UtilityDAL.BuildActivityLog(objCustomerReceipt.ActivityLog, trans);
			result = true;
			return result;
			end_IL_0021:;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			trans.Rollback();
			throw ex6;
		}
		finally
		{
			sqlConnection.Close();
		}
		return result;
	}

	/// <summary>
	///  Overload function to add receipt with transaction 
	///  </summary>
	/// <param name="objCustomerReceipt"></param>
	/// <param name="objTrans"></param>
	/// <returns></returns>
	/// <remarks>15-Mar-2013       4538            R@!      Sales and Return: Customer receipt on sales screen</remarks>
	public bool Add(CustomerReceipt objCustomerReceipt, SqlTransaction objTrans)
	{
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objCustomerReceipt.TransactionType, "CustPayment", TextCompare: true) != 0) ? global::Utility.Utility.EnumTransactionType.CustReceipt.ToString() : global::Utility.Utility.EnumTransactionType.CustPayment.ToString());
		bool result = default(bool);
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift_Type");
			string commandText = "Select Getdate()";
			DateTime dateTime = default(DateTime);
			DateTime dateTime2;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				while (sqlDataReader.Read())
				{
					dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
					dateTime2 = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
				}
				dateTime = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) != 0) ? new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, Conversions.ToInteger("23"), Conversions.ToInteger("59"), Conversions.ToInteger("00")) : Conversions.ToDate(Strings.Format(dateTime)));
				dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
			}
			dateTime2 = CBOCollectionDAL.GetServerDateTime();
			objCustomerReceipt.CustomerReceiptID = funGetNewID(objCustomerReceipt.Shop.ShopID, objTrans);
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
			if (!flag)
			{
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID)  values (" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID), ", "), Conversions.ToString(objCustomerReceipt.Shop.ShopID)), ","), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), ",N'"), objCustomerReceipt.ReceiptNO), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerReceipt.Amount)), ",N'"), objCustomerReceipt.BankName), "',N'"), objCustomerReceipt.ChequeNo), "', "), Conversions.ToString(objCustomerReceipt.PaymentTypeID)), ",'"), text), "',N'"), objCustomerReceipt.Comments), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerReceipt.PostCode), "','"), Conversions.ToString(objCustomerReceipt.MemberShopID)), "',"), Interaction.IIf(objCustomerReceipt.CreditCard.CreditCardID == 0, "NULL", objCustomerReceipt.CreditCard.CreditCardID)), ")"), "  Select ident_current('tblMemberReceipts')"));
				objCustomerReceipt.CustomerReceiptID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(objTrans, CommandType.Text, commandText, null)));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblMemberReceipts", "pk_id", objCustomerReceipt.Shop.ShopID, objTrans);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (pk_id , member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Exchange_Rate)  values (" + Conversions.ToString(maxID), " , "), Conversions.ToString(objCustomerReceipt.CustomerReceiptID)), ", "), Conversions.ToString(objCustomerReceipt.Shop.ShopID)), ","), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), ",N'"), objCustomerReceipt.ReceiptNO), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerReceipt.Amount)), ",N'"), objCustomerReceipt.BankName), "',N'"), objCustomerReceipt.ChequeNo), "', "), Conversions.ToString(objCustomerReceipt.PaymentTypeID)), ",'"), text), "',N'"), objCustomerReceipt.Comments), "','"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerReceipt.PostCode), "','"), Conversions.ToString(objCustomerReceipt.MemberShopID)), "',"), Interaction.IIf(objCustomerReceipt.CreditCard.CreditCardID == 0, "NULL", objCustomerReceipt.CreditCard.CreditCardID)), ","), objCustomerReceipt.ExchanageRate), ")"));
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(objTrans, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			objCustomerReceipt.ActivityLog.SQLType = "INSERT";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, objTrans);
			commandText = "update tblMemberReceipts Set member_receipt_id=pk_id where pk_id=" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID);
			SQLHelper.ExecuteScaler(objTrans, CommandType.Text, commandText, null);
			objCustomerReceipt.ActivityLog.SQLType = "UPDATE";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, objTrans);
			if (objCustomerReceipt.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, objTrans, "Customer Receipt By Credit Card; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Credit Card", 2))
				{
					goto IL_0723;
				}
				objTrans.Rollback();
			}
			else if (objCustomerReceipt.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, objTrans, "Customer Receipt By Check; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Bank Cheque", 2))
				{
					goto IL_0723;
				}
				objTrans.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, objTrans, "Customer Receipt By Cash; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 1, "Customer", 2))
				{
					goto IL_0723;
				}
				objTrans.Rollback();
			}
			goto end_IL_003b;
			IL_0723:
			commandText = "update tblMemberReceipts Set SyncDate = GetDate() where pk_id=" + Conversions.ToString(objCustomerReceipt.CustomerReceiptID) + " AND shop_id=" + Conversions.ToString(objCustomerReceipt.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(objTrans, CommandType.Text, commandText, null);
			objCustomerReceipt.ActivityLog.SQLType = "UPDATE";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, objTrans);
			objCustomerReceipt.ActivityLog.FormAction = "Save";
			objCustomerReceipt.ActivityLog.LogRef = Conversions.ToString(objCustomerReceipt.CustomerReceiptID);
			objCustomerReceipt.ActivityLog.RefType = "Customer Receipt ID";
			UtilityDAL.BuildActivityLog(objCustomerReceipt.ActivityLog, objTrans);
			result = true;
			return result;
			end_IL_003b:;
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
		}
		return result;
	}

	public object GetMultiPaymentDetail(int mem_id, int transId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "CustomerReceipt";
			string selectCommandText = "Select tblDefCreditCards.credit_card_id [CreditCardId], tblDefCreditCards.field_name [Credit Card], ISNULL(CT.TenderAmount, 0) AS Amount,isNull(RefNo,'') [Ref No], tblDefCreditCards.CardType,CT.CardNo,CT.CardHolderName  FROM  tblDefCreditCards LEFT OUTER JOIN (select TenderId, TenderAmount, RefNo,CardNo,CardHolderName from tblCashTenders WHERE   (tblCashTenders.member_id = " + Conversions.ToString(mem_id) + " and tblCashTenders.TransId = " + Conversions.ToString(transId) + " AND (tblCashTenders.formName = '" + text + "'))) ct ON tblDefCreditCards.credit_card_id = CT.TenderID ";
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
			sqlTransaction.Rollback();
			throw ex4;
		}
	}

	public object GetCreditCards()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string selectCommandText = "select Credit_card_id [CreditCardId], field_name [Credit Card], 0.0000 [Amount],'' [Ref No],CardType,'' as CardNo,'' as CardHolderName from tblDefCreditCards";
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
			sqlTransaction.Rollback();
			throw ex4;
		}
	}

	public DataTable GetAll(int CustomerId, int ShopId = 0)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		try
		{
			string text2 = "SELECT     dbo.tblMemberReceipts.member_receipt_id AS [Customer Payment ID], dbo.tblMemberReceipts.receipt_no AS [Customer Receipt No],  dbo.tblMemberReceipts.transaction_date AS [Customer Receipt Date], CONVERT(Numeric(20, 0), ROUND(dbo.tblMemberReceipts.amount, 0))   AS [Customer Receipt Amount], dbo.tblMemberReceipts.bank_name AS [Bank Name], dbo.tblMemberReceipts.cheque_no AS [Cheque No],   dbo.tblMemberReceipts.payment_type_id AS [Payment Type_ID]," + global::Utility.Utility.gstrInputLanguage + " AS [Payment Type],  dbo.tblMemberReceipts.comments AS Comments, dbo.tblMemberInfo.member_name AS [Customer Name],  dbo.tblMemberReceipts.shop_id AS [Shop ID], dbo.tblMemberReceipts.member_id AS [Customer ID],  RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6)  + '-' + RIGHT('0' + CONVERT(varchar(2), dbo.tblMemberInfo.card_duplicate_no),2) AS [Customer Code], dbo.tblMemberInfo.credit_limit AS [Credit Limit],dbo.tblMemberReceipts.CreditCard_ID as [Credit Card ID],dbo.tblDefCreditCards.field_name as [Credit Card],ISNULL(tblMemberReceipts.Cash_Amount,0) as CashAmount FROM         dbo.cboTableCollection INNER JOIN  dbo.tblMemberReceipts ON dbo.cboTableCollection.cboID = dbo.tblMemberReceipts.payment_type_id INNER JOIN  dbo.tblMemberInfo ON dbo.tblMemberReceipts.member_id = dbo.tblMemberInfo.member_id AND   dbo.tblMemberReceipts.MemberShop_ID = dbo.tblMemberInfo.shop_id INNER JOIN  dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id LEFT OUTER JOIN  dbo.tblDefCreditCards ON dbo.tblMemberReceipts.CreditCard_ID = dbo.tblDefCreditCards.credit_card_id WHERE (dbo.tblMemberReceipts.transaction_type = '" + text + "')  AND (tblMemberReceipts.member_id = " + Conversions.ToString(CustomerId) + ") and  CboTableName='tblPaymentType' ";
			if (ShopId > 0)
			{
				text2 = text2 + " and (tblMemberReceipts.Membershop_id = " + Conversions.ToString(ShopId) + ")";
			}
			text2 += "  order by 1 desc ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetEmployeeTypeList.ToString());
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

	public bool Update(CustomerReceipt objCustomerReceipt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift_Type");
			string commandText = "Select Getdate()";
			DateTime dateTime = default(DateTime);
			DateTime dateTime2;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				while (sqlDataReader.Read())
				{
					dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
					dateTime2 = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
				}
				dateTime = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) != 0) ? new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, Conversions.ToInteger("23"), Conversions.ToInteger("59"), Conversions.ToInteger("00")) : Conversions.ToDate(Strings.Format(dateTime)));
				dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
			}
			dateTime2 = CBOCollectionDAL.GetServerDateTime();
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblMemberReceipts set  member_id = " + Conversions.ToString(objCustomerReceipt.Customer.MemberID), ", receipt_no= N'"), objCustomerReceipt.ReceiptNO), "',transaction_date = '"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',  amount ="), Conversions.ToString(objCustomerReceipt.Amount)), ","), " bank_name = N'"), objCustomerReceipt.BankName), "', cheque_no = N'"), objCustomerReceipt.ChequeNo), "', payment_type_id = "), Conversions.ToString(objCustomerReceipt.PaymentTypeID)), ",comments = N'"), objCustomerReceipt.Comments), "', transaction_time = '"), Strings.Format(objCustomerReceipt.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',pos_code= N'"), objCustomerReceipt.PostCode), "',CreditCard_ID="), Interaction.IIf(objCustomerReceipt.CreditCard.CreditCardID == 0, "Null", objCustomerReceipt.CreditCard.CreditCardID)), ", Cash_Amount ="), objCustomerReceipt.CashAmount), ""), " where member_receipt_id = "), objCustomerReceipt.CustomerReceiptID), " and shop_id ="), objCustomerReceipt.Shop.ShopID), ""));
			objCustomerReceipt.ActivityLog.SQLType = "UPDATE";
			objCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerReceipt.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, sqlTransaction);
			string commandText2 = commandText;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			string text = "CustomerReceipt";
			string empty = string.Empty;
			if (objCustomerReceipt.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objCustomerReceipt.ListOfTenderPaymentDetails)
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("If Exists(Select * from tblCashTenders where TransId = " + Conversions.ToString(objCustomerReceipt.CustomerReceiptID), " and member_id = "), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), " and TenderId = "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), " and formName ='"), text), "') "), " update tblCashTenders  set ShopId = '"), Conversions.ToString(objCustomerReceipt.Shop.ShopID)), "', member_id = '"), Conversions.ToString(objCustomerReceipt.Customer.MemberID)), "', "), " TenderId = '"), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), "', TenderAmount = '"), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), "', RefNo = '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "', "), " CardNo = "), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), " "), " where TransId = "), objCustomerReceipt.CustomerReceiptID), " and member_id = '"), objCustomerReceipt.Customer.MemberID), "' and TenderId = '"), listOfTenderPaymentDetail.TenderId), "' and formName = '"), text), "' "), " else "), " INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( "), " "), objCustomerReceipt.Shop.ShopID), ", "), objCustomerReceipt.CustomerReceiptID), ", "), objCustomerReceipt.Customer.MemberID), ", "), listOfTenderPaymentDetail.TenderId), ", "), listOfTenderPaymentDetail.TenderAmount), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), text), "') "));
					string commandText3 = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					objCustomerReceipt.ActivityLog.SQLType = "UPDATE";
					objCustomerReceipt.ActivityLog.TableName = "tblCashTenders";
					objCustomerReceipt.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(objCustomerReceipt.ActivityLog, sqlTransaction);
				}
			}
			if (objCustomerReceipt.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, sqlTransaction, "Customer Receipt By Credit Card; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 2, "Credit Card", 2))
				{
					goto IL_088c;
				}
				sqlTransaction.Rollback();
			}
			else if (objCustomerReceipt.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, sqlTransaction, "Customer Receipt By Check; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 2, "Bank Cheque", 2))
				{
					goto IL_088c;
				}
				sqlTransaction.Rollback();
			}
			else if (objCustomerReceipt.PaymentTypeID == 4)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, sqlTransaction, "Customer Receipt By Multi Payments; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 2, "Customer", 2))
				{
					goto IL_088c;
				}
				sqlTransaction.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerReceipt, dateTime, sqlTransaction, "Customer Receipt By Cash; Receipt No is " + objCustomerReceipt.ReceiptNO + "", 2, "Customer", 2))
				{
					goto IL_088c;
				}
				sqlTransaction.Rollback();
			}
			goto end_IL_001c;
			IL_088c:
			objCustomerReceipt.ActivityLog.FormAction = "Update";
			objCustomerReceipt.ActivityLog.LogRef = Conversions.ToString(objCustomerReceipt.CustomerReceiptID);
			objCustomerReceipt.ActivityLog.RefType = "Customer Receipt ID";
			UtilityDAL.BuildActivityLog(objCustomerReceipt.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			result = true;
			return result;
			end_IL_001c:;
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

	public bool Deleted(CustomerReceipt ObjCustomerReceipt, SqlTransaction transaction = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift_Type");
			string commandText = "Select Getdate()";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				DateTime dateTime = default(DateTime);
				while (sqlDataReader.Read())
				{
					dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) == 0)
				{
					dateTime = Conversions.ToDate(Strings.Format(dateTime));
				}
				else
				{
					dateTime = Conversions.ToDate(Strings.Format(dateTime, "dd/MMM/yyyy") + " 11:59:00 pm");
				}
			}
			commandText = "Delete from  tblAccountTransactions   where entity_id=" + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + " and   credit_for = 'Customer Sales'   and shop_id =" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + "";
			if (transaction == null)
			{
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			}
			else
			{
				SQLHelper.ExecuteScaler(transaction, CommandType.Text, commandText, null);
			}
			ObjCustomerReceipt.ActivityLog.SQLType = "DELETE";
			ObjCustomerReceipt.ActivityLog.TableName = "tblAccountTransactions";
			ObjCustomerReceipt.ActivityLog.SQL = commandText;
			if (transaction == null)
			{
				UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, sqlTransaction);
			}
			else
			{
				UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, transaction);
			}
			commandText = "Delete from tblMemberReceipts  where (member_receipt_id  = " + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + ") and (shop_id =" + Conversions.ToString(ObjCustomerReceipt.Shop.ShopID) + ")";
			if (transaction == null)
			{
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			}
			else
			{
				SQLHelper.ExecuteScaler(transaction, CommandType.Text, commandText, null);
			}
			ObjCustomerReceipt.ActivityLog.SQLType = "DELETE";
			ObjCustomerReceipt.ActivityLog.TableName = "tblMemberReceipts";
			ObjCustomerReceipt.ActivityLog.SQL = commandText;
			if (transaction == null)
			{
				UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, sqlTransaction);
			}
			else
			{
				UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, transaction);
			}
			ObjCustomerReceipt.ActivityLog.FormAction = "DELETE";
			ObjCustomerReceipt.ActivityLog.LogRef = Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID);
			ObjCustomerReceipt.ActivityLog.RefType = "Customer Receipt ID";
			if (transaction == null)
			{
				UtilityDAL.BuildActivityLog(ObjCustomerReceipt.ActivityLog, sqlTransaction);
			}
			else
			{
				UtilityDAL.BuildActivityLog(ObjCustomerReceipt.ActivityLog, transaction);
			}
			string empty = string.Empty;
			string text = "CustomerReceipt";
			if (ObjCustomerReceipt.ListOfTenderPaymentDetails.Count != 0)
			{
				empty = "Delete from tblCashTenders  where TransId = " + Conversions.ToString(ObjCustomerReceipt.CustomerReceiptID) + " and member_id = '" + Conversions.ToString(ObjCustomerReceipt.Customer.MemberID) + "' and formName = '" + text + "' ";
				if (transaction == null)
				{
					string commandText2 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				else
				{
					string commandText3 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(transaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				}
				ObjCustomerReceipt.ActivityLog.SQLType = "DELETE";
				ObjCustomerReceipt.ActivityLog.TableName = "tblCashTenders";
				ObjCustomerReceipt.ActivityLog.SQL = empty;
				if (transaction == null)
				{
					UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, sqlTransaction);
				}
				else
				{
					UtilityDAL.BuildSQLLog(ObjCustomerReceipt.ActivityLog, transaction);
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

	public DateTime GetLastClosing(int CustomerID, int shopID = 0)
	{
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("SELECT max(closing_date) as LastClosing From tblMemberClosing Where (member_id =  " + Conversions.ToString(CustomerID), ")"), Interaction.IIf(shopID != 0, " AND shop_id = " + Conversions.ToString(shopID), "")));
			DateTime result = default(DateTime);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["LastClosing"])) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["LastClosing"])));
					}
				}
				else
				{
					result = new DateTime(1900, 1, 1);
				}
			}
			return result;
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

	public double GetClosingBalance(int CustomerID, DateTime ClosingDate, int shopID = 0)
	{
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("SELECT closing_balance From tblMemberClosing Where (member_id =  " + Conversions.ToString(CustomerID), ") AND  (Replace(LEFT(CONVERT(varchar, closing_date, 106), 11),' ','/')= '"), Interaction.IIf(Information.IsDBNull(ClosingDate), serverDateTime, Strings.Format(ClosingDate, "dd/MMM/yyyy"))), "')"), Interaction.IIf(shopID != 0, " AND shop_id = " + Conversions.ToString(shopID), "")));
			double result = default(double);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["closing_balance"]));
					}
				}
				else
				{
					result = 0.0;
				}
			}
			return result;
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

	public bool CalculateSalesAgainstCustomer(ref CustomerReceipt ObjModalReceipt)
	{
		double saleAmount = 0.0;
		double receiveAmount = 0.0;
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		string text2 = global::Utility.Utility.EnumTransactionType.CustPayment.ToString();
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			DateTime dateTime = GetLastClosing(ObjModalReceipt.Customer.MemberID, ObjModalReceipt.MemberShopID);
			if (DateTime.Compare(dateTime, DateAndTime.Now.Date.AddYears(-100)) < 0)
			{
				dateTime = Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("Business_Start_Date"));
			}
			double closingBalance = GetClosingBalance(ObjModalReceipt.Customer.MemberID, Conversions.ToDate(Interaction.IIf(Information.IsDBNull(dateTime), DateTime.Now, dateTime)), ObjModalReceipt.MemberShopID);
			string text3 = "SELECT ISNULL(SUM(CreditAmount),0) AS totalSales From tblSales";
			text3 = text3 + " where (member_id = '" + Conversions.ToString(ObjModalReceipt.Customer.MemberID) + "') AND  (isCreditSale = 1) and shop_id =" + Conversions.ToString(ObjModalReceipt.Shop.ShopID) + " and (memberShopID = " + Conversions.ToString(ObjModalReceipt.MemberShopID) + ")";
			text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + "  and (tblSales.sale_date between '", Interaction.IIf(Information.IsDBNull(dateTime), serverDateTime, Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd"))), " 00:00:00' and   '"), serverDateTime.ToString("yyyy-MM-dd")), " 23:59:59' )"));
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text3, null);
			while (sqlDataReader.Read())
			{
				saleAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["totalSales"]));
			}
			text3 = "SELECT     ISNULL(SUM(amount),0) AS total_receipts";
			text3 += " From tblMemberReceipts";
			text3 = text3 + " WHERE  (transaction_type = '" + text + "') AND (member_id = " + Conversions.ToString(ObjModalReceipt.Customer.MemberID) + ")";
			text3 = text3 + " AND (convert(datetime ,  left(transaction_date , 11)) BETWEEN '" + Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd") + "' AND  '" + Strings.Format(serverDateTime, "yyyy-MM-dd") + "') and MemberShop_id =" + Conversions.ToString(ObjModalReceipt.MemberShopID) + "";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text3, null);
			while (sqlDataReader.Read())
			{
				receiveAmount = Conversions.ToDouble(Convert.ToString(RuntimeHelpers.GetObjectValue(sqlDataReader["total_receipts"])));
			}
			text3 = "SELECT     ISNULL(SUM(amount),0) AS total_payments";
			text3 += " From tblMemberReceipts";
			text3 = text3 + " WHERE  (transaction_type = '" + text2 + "') AND (member_id = " + Conversions.ToString(ObjModalReceipt.Customer.MemberID) + ") and MemberShop_id =" + Conversions.ToString(ObjModalReceipt.MemberShopID) + "";
			text3 = text3 + " AND (convert(datetime ,  left(transaction_date , 11)) BETWEEN '" + Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd") + "' AND  '" + Strings.Format(serverDateTime, "yyyy-MM-dd") + "')";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text3, null);
			double paidAmount = default(double);
			while (sqlDataReader.Read())
			{
				paidAmount = Conversions.ToDouble(Convert.ToString(RuntimeHelpers.GetObjectValue(sqlDataReader["total_payments"])));
			}
			ObjModalReceipt.LastClsoingDate = dateTime;
			ObjModalReceipt.LastClosingAmount = closingBalance;
			ObjModalReceipt.PaidAmount = paidAmount;
			ObjModalReceipt.SaleAmount = saleAmount;
			ObjModalReceipt.ReceiveAmount = receiveAmount;
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public DataTable GetAllCustomer(DateTime dptFromDate, DateTime dptToDate, int CustomerId, string ShopId)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		try
		{
			string selectCommandText = ((CustomerId > 0) ? ("SELECT     dbo.tblMemberReceipts.member_receipt_id AS [Customer Payment ID], dbo.tblMemberReceipts.receipt_no AS [Customer Receipt No],  dbo.tblMemberReceipts.transaction_date AS [Customer Receipt Date], CONVERT(Numeric(20, 0), ROUND(dbo.tblMemberReceipts.amount, 0))   AS [Customer Receipt Amount], dbo.tblMemberReceipts.bank_name AS [Bank Name], dbo.tblMemberReceipts.cheque_no AS [Cheque No],   dbo.tblMemberReceipts.payment_type_id AS [Payment Type_ID]," + global::Utility.Utility.gstrInputLanguage + " AS [Payment Type],  dbo.tblMemberReceipts.comments AS Comments, dbo.tblMemberInfo.member_name AS [Customer Name],  dbo.tblMemberReceipts.shop_id AS [Shop ID], dbo.tblMemberReceipts.member_id AS [Customer ID],  RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6)  + '-' + CONVERT(varchar(2), dbo.tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), dbo.tblMemberInfo.card_duplicate_no),2) AS [Customer Code], dbo.tblMemberInfo.credit_limit AS [Credit Limit],dbo.tblMemberReceipts.CreditCard_ID as [Credit Card ID],dbo.tblDefCreditCards.field_name as [Credit Card] FROM         dbo.cboTableCollection INNER JOIN  dbo.tblMemberReceipts ON dbo.cboTableCollection.cboID = dbo.tblMemberReceipts.payment_type_id INNER JOIN  dbo.tblMemberInfo ON dbo.tblMemberReceipts.member_id = dbo.tblMemberInfo.member_id AND   dbo.tblMemberReceipts.shop_id = dbo.tblMemberInfo.shop_id INNER JOIN  dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id LEFT OUTER JOIN  dbo.tblDefCreditCards ON dbo.tblMemberReceipts.CreditCard_ID = dbo.tblDefCreditCards.credit_card_id WHERE (dbo.tblMemberReceipts.transaction_type = '" + text + "')  and  CboTableName='tblPaymentType' and CONVERT(datetime, CONVERT(varchar, LEFT(dbo.tblMemberReceipts.transaction_date, 11), 102), 102) BETWEEN Convert(Datetime,'" + Strings.Format(dptFromDate, "yyyy-MM-dd") + "',102) and Convert(Datetime,'" + Strings.Format(dptToDate, "yyyy-MM-dd") + "',102) AND (tblMemberReceipts.member_id = " + Conversions.ToString(CustomerId) + ")") : (((Conversions.ToDouble(ShopId) > 0.0) & (CustomerId > 0)) ? ("SELECT     dbo.tblMemberReceipts.member_receipt_id AS [Customer Payment ID], dbo.tblMemberReceipts.receipt_no AS [Customer Receipt No],  dbo.tblMemberReceipts.transaction_date AS [Customer Receipt Date], CONVERT(Numeric(20, 0), ROUND(dbo.tblMemberReceipts.amount, 0))   AS [Customer Receipt Amount], dbo.tblMemberReceipts.bank_name AS [Bank Name], dbo.tblMemberReceipts.cheque_no AS [Cheque No],   dbo.tblMemberReceipts.payment_type_id AS [Payment Type_ID]," + global::Utility.Utility.gstrInputLanguage + " AS [Payment Type],  dbo.tblMemberReceipts.comments AS Comments, dbo.tblMemberInfo.member_name AS [Customer Name],  dbo.tblMemberReceipts.shop_id AS [Shop ID], dbo.tblMemberReceipts.member_id AS [Customer ID],  RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6)  + '-' + CONVERT(varchar(2), dbo.tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), dbo.tblMemberInfo.card_duplicate_no),2) AS [Customer Code], dbo.tblMemberInfo.credit_limit AS [Credit Limit],dbo.tblMemberReceipts.CreditCard_ID as [Credit Card ID],dbo.tblDefCreditCards.field_name as [Credit Card] FROM         dbo.cboTableCollection INNER JOIN  dbo.tblMemberReceipts ON dbo.cboTableCollection.cboID = dbo.tblMemberReceipts.payment_type_id INNER JOIN  dbo.tblMemberInfo ON dbo.tblMemberReceipts.member_id = dbo.tblMemberInfo.member_id AND   dbo.tblMemberReceipts.shop_id = dbo.tblMemberInfo.shop_id INNER JOIN  dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id LEFT OUTER JOIN  dbo.tblDefCreditCards ON dbo.tblMemberReceipts.CreditCard_ID = dbo.tblDefCreditCards.credit_card_id WHERE (dbo.tblMemberReceipts.transaction_type = '" + text + "')  and  CboTableName='tblPaymentType' and CONVERT(datetime, CONVERT(varchar, LEFT(dbo.tblMemberReceipts.transaction_date, 11), 102), 102) BETWEEN Convert(Datetime,'" + Strings.Format(dptFromDate, "yyyy-MM-dd") + "',102) and Convert(Datetime,'" + Strings.Format(dptToDate, "yyyy-MM-dd") + "',102) AND (tblMemberReceipts.member_id = " + Conversions.ToString(CustomerId) + ") AND (tblMemberReceipts.shop_id = '" + ShopId + "')") : ((!(Conversions.ToDouble(ShopId) > 0.0)) ? ("SELECT     dbo.tblMemberReceipts.member_receipt_id AS [Customer Payment ID], dbo.tblMemberReceipts.receipt_no AS [Customer Receipt No],  dbo.tblMemberReceipts.transaction_date AS [Customer Receipt Date], CONVERT(Numeric(20, 0), ROUND(dbo.tblMemberReceipts.amount, 0))   AS [Customer Receipt Amount], dbo.tblMemberReceipts.bank_name AS [Bank Name], dbo.tblMemberReceipts.cheque_no AS [Cheque No],   dbo.tblMemberReceipts.payment_type_id AS [Payment Type_ID]," + global::Utility.Utility.gstrInputLanguage + " AS [Payment Type],  dbo.tblMemberReceipts.comments AS Comments, dbo.tblMemberInfo.member_name AS [Customer Name],  dbo.tblMemberReceipts.shop_id AS [Shop ID], dbo.tblMemberReceipts.member_id AS [Customer ID],  RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6)  + '-' + CONVERT(varchar(2), dbo.tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), dbo.tblMemberInfo.card_duplicate_no),2) AS [Customer Code], dbo.tblMemberInfo.credit_limit AS [Credit Limit],dbo.tblMemberReceipts.CreditCard_ID as [Credit Card ID],dbo.tblDefCreditCards.field_name as [Credit Card] FROM         dbo.cboTableCollection INNER JOIN  dbo.tblMemberReceipts ON dbo.cboTableCollection.cboID = dbo.tblMemberReceipts.payment_type_id INNER JOIN  dbo.tblMemberInfo ON dbo.tblMemberReceipts.member_id = dbo.tblMemberInfo.member_id AND   dbo.tblMemberReceipts.shop_id = dbo.tblMemberInfo.shop_id INNER JOIN  dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id LEFT OUTER JOIN  dbo.tblDefCreditCards ON dbo.tblMemberReceipts.CreditCard_ID = dbo.tblDefCreditCards.credit_card_id WHERE (dbo.tblMemberReceipts.transaction_type = '" + text + "')  and  CboTableName='tblPaymentType' and CONVERT(datetime, CONVERT(varchar, LEFT(dbo.tblMemberReceipts.transaction_date, 11), 102), 102) BETWEEN Convert(Datetime,'" + Strings.Format(dptFromDate, "yyyy-MM-dd") + "',102) and Convert(Datetime,'" + Strings.Format(dptToDate, "yyyy-MM-dd") + "',102) ") : ("SELECT     dbo.tblMemberReceipts.member_receipt_id AS [Customer Payment ID], dbo.tblMemberReceipts.receipt_no AS [Customer Receipt No],  dbo.tblMemberReceipts.transaction_date AS [Customer Receipt Date], CONVERT(Numeric(20, 0), ROUND(dbo.tblMemberReceipts.amount, 0))   AS [Customer Receipt Amount], dbo.tblMemberReceipts.bank_name AS [Bank Name], dbo.tblMemberReceipts.cheque_no AS [Cheque No],   dbo.tblMemberReceipts.payment_type_id AS [Payment Type_ID]," + global::Utility.Utility.gstrInputLanguage + " AS [Payment Type],  dbo.tblMemberReceipts.comments AS Comments, dbo.tblMemberInfo.member_name AS [Customer Name],  dbo.tblMemberReceipts.shop_id AS [Shop ID], dbo.tblMemberReceipts.member_id AS [Customer ID],  RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6)  + '-' + CONVERT(varchar(2), dbo.tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), dbo.tblMemberInfo.card_duplicate_no),2) AS [Customer Code], dbo.tblMemberInfo.credit_limit AS [Credit Limit],dbo.tblMemberReceipts.CreditCard_ID as [Credit Card ID],dbo.tblDefCreditCards.field_name as [Credit Card] FROM         dbo.cboTableCollection INNER JOIN  dbo.tblMemberReceipts ON dbo.cboTableCollection.cboID = dbo.tblMemberReceipts.payment_type_id INNER JOIN  dbo.tblMemberInfo ON dbo.tblMemberReceipts.member_id = dbo.tblMemberInfo.member_id AND   dbo.tblMemberReceipts.shop_id = dbo.tblMemberInfo.shop_id INNER JOIN  dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id LEFT OUTER JOIN  dbo.tblDefCreditCards ON dbo.tblMemberReceipts.CreditCard_ID = dbo.tblDefCreditCards.credit_card_id WHERE (dbo.tblMemberReceipts.transaction_type = '" + text + "')  and  CboTableName='tblPaymentType' and CONVERT(datetime, CONVERT(varchar, LEFT(dbo.tblMemberReceipts.transaction_date, 11), 102), 102) BETWEEN Convert(Datetime,'" + Strings.Format(dptFromDate, "yyyy-MM-dd") + "',102) and Convert(Datetime,'" + Strings.Format(dptToDate, "yyyy-MM-dd") + "',102) AND (tblMemberReceipts.shop_id = '" + ShopId + "') "))));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetEmployeeTypeList.ToString());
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

	public bool is543PayInvoice(int custReceipt, int shopID)
	{
		try
		{
			string strSql = "select isnull(PaymentID_543Pay,'') from tblMemberReceipts where member_receipt_id=" + Conversions.ToString(custReceipt) + " and shop_id=" + Conversions.ToString(shopID) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow[0], string.Empty, TextCompare: true))
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
