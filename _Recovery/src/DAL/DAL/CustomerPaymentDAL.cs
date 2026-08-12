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
public class CustomerPaymentDAL
{
	[DebuggerNonUserCode]
	public CustomerPaymentDAL()
	{
	}

	public bool IsValidateForSave(CustomerPayment ObjMODALCustomerPayment, double ShopID)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustPayment.ToString();
		try
		{
			string commandText;
			if (ShopID == (double)ObjMODALCustomerPayment.MemberShopID)
			{
				commandText = "SELECT closing_date as LastClosing From tblMemberClosing Where (member_id =  " + Conversions.ToString(ObjMODALCustomerPayment.Customer.MemberID) + ")and shop_id = " + Conversions.ToString(ObjMODALCustomerPayment.MemberShopID);
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (!sqlDataReader.HasRows)
				{
					throw new Exception("Define Customer Opening Balance First");
				}
			}
			commandText = "SELECT member_receipt_id From tblMemberReceipts Where (receipt_no= N'" + ObjMODALCustomerPayment.PaymentNO + "')  and transaction_type='" + text + "' and member_receipt_id <> '" + Conversions.ToString(ObjMODALCustomerPayment.CustomerPaymentID) + "' and shop_id = '" + Conversions.ToString(ShopID) + "' ";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("Payment No already exists against Customer");
				}
			}
			commandText = "SELECT max(closing_date) as LastClosing From tblMemberClosing Where (Member_id =  " + Conversions.ToString(ObjMODALCustomerPayment.Customer.MemberID) + ")and shop_id = " + Conversions.ToString(ObjMODALCustomerPayment.MemberShopID);
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					sqlDataReader3.Read();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])))
					{
						return true;
					}
					if (DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])).Date, ObjMODALCustomerPayment.TransactionDate.Date) >= 0)
					{
						throw new Exception("Payment date must be greater than Last Closing of Customer " + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])).Date.ToString("dd/MM/yyyy"));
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

	public bool IsValidateForUpdateDelete(CustomerPayment ObjMODALCustomerPayment, double ShopID, DateTime dtTrans, bool Check)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustPayment.ToString();
		try
		{
			string commandText;
			if (Check)
			{
				commandText = "SELECT member_receipt_id From tblMemberReceipts Where (receipt_no= N'" + ObjMODALCustomerPayment.PaymentNO + "')  and transaction_type='" + text + "'  and member_receipt_id <> '" + Conversions.ToString(ObjMODALCustomerPayment.CustomerPaymentID) + "' and shop_id = '" + Conversions.ToString(ShopID) + "' ";
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Payment No already exists against Customer");
				}
			}
			else if (!Check)
			{
				commandText = "SELECT member_receipt_id From tblMemberReceipts Where (receipt_no= N'" + ObjMODALCustomerPayment.PaymentNO + "')  and transaction_type='" + text + "'  and member_receipt_id <> '" + Conversions.ToString(ObjMODALCustomerPayment.CustomerPaymentID) + "' and shop_id = '" + Conversions.ToString(ShopID) + "' ";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("Duplicate Payment No:");
				}
			}
			commandText = "SELECT max(closing_date) as LastClosing From tblMemberClosing Where (member_id =  " + Conversions.ToString(ObjMODALCustomerPayment.Customer.MemberID) + ") and shop_id = '" + Conversions.ToString(ObjMODALCustomerPayment.MemberShopID) + "' ";
			using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader3.HasRows)
			{
				sqlDataReader3.Read();
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])))
				{
					return true;
				}
				if (DateTime.Compare(dtTrans, Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"]))) <= 0)
				{
					throw new Exception("Payment can not be Deleted\\Updated because \r\nLast closing date [" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])).Date.ToString("dd/MM/yyyy") + "] is greater than  the payment date");
				}
				if (DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])).Date, ObjMODALCustomerPayment.TransactionDate.Date) >= 0)
				{
					throw new Exception("Payment date must be greater than Last Closing of customer [" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader3["LastClosing"])).Date.ToString("dd/MM/yyyy") + "]");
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

	public bool IsValidateForDelete(CustomerPayment ObjCustomerReceipt)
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

	private int funGetNewID(int ShopId)
	{
		try
		{
			string commandText = "SELECT   ISNULL(MAX(member_receipt_id),0)+1 AS ID  FROM         tblMemberReceipts WHERE     (shop_id = " + Conversions.ToString(ShopId) + ")";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			int result = default(int);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
				}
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

	private long GetCustomerCreditLimit(int pvCustomerID, int ShopID)
	{
		try
		{
			string commandText = "SELECT credit_limit From tblMemberInfo Where (member_id = " + Conversions.ToString(pvCustomerID) + ") and Shop_ID = " + Conversions.ToString(ShopID);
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

	private bool funSaveCustomerAndVendorAccounts(ref CustomerPayment ObjCustomerPayment, DateTime Transdate, SqlTransaction Trans, string Transaction_comments = "", int Action = 1, string strTransactionEntity = "", int strTransactionMode = 1)
	{
		try
		{
			int digits = 2;
			CommonDAL commonDAL = new CommonDAL();
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			serverDateTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(Transdate.Date) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
			ObjCustomerPayment.Amount *= -1.0;
			ObjCustomerPayment.CashAmount *= -1.0;
			switch (Action)
			{
			case 2:
				MaintainShopAccountBalanceForEntityAccounts(ref ObjCustomerPayment, Trans, strTransactionEntity);
				break;
			case 3:
				MaintainShopAccountBalanceForEntityAccounts(ref ObjCustomerPayment, Trans, strTransactionEntity);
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
				commandText = ((strTransactionMode == 2) ? ((ObjCustomerPayment.PaymentTypeID != 4) ? ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  transaction_Time= '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "', transaction_entity ='" + strTransactionEntity + "',  amount= " + Conversions.ToString(Math.Round(ObjCustomerPayment.Amount, digits)) + ",  comments = '" + Transaction_comments + "' ,account_id='" + Conversions.ToString(num) + "' where entity_id=" + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + " and   credit_for = 'Customer Sales'   and shop_id =" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "") : ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  transaction_Time= '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  amount= " + Conversions.ToString(Math.Round(ObjCustomerPayment.CashAmount, digits)) + ",  comments = '" + Transaction_comments + "' ,account_id='" + Conversions.ToString(num) + "' where entity_id=" + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + " and   credit_for = 'Customer Sales'   and shop_id =" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "")) : ((ObjCustomerPayment.PaymentTypeID != 4) ? ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  transaction_Time= '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "', transaction_entity ='" + strTransactionEntity + "',  amount= " + Conversions.ToString(Math.Round(ObjCustomerPayment.Amount, digits)) + ",  comments = '" + Transaction_comments + "', account_id='" + Conversions.ToString(num) + "'  where entity_id=" + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + " and   credit_for = 'Vendor Cash Purchase'  and shop_id =" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "") : ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  transaction_Time= '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  amount= " + Conversions.ToString(Math.Round(ObjCustomerPayment.CashAmount, digits)) + ",  comments = '" + Transaction_comments + "', account_id='" + Conversions.ToString(num) + "'  where entity_id=" + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + " and   credit_for = 'Vendor Cash Purchase'  and shop_id =" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "")));
				SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null);
				ObjCustomerPayment.ActivityLog.SQLType = "Update";
				ObjCustomerPayment.ActivityLog.TableName = "tblAccountTransactions";
				ObjCustomerPayment.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(ObjCustomerPayment.ActivityLog, Trans);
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
						commandText = "insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerPayment.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + ",'" + Transaction_comments + "','Customer Sales','" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerPayment.PostCode + "')";
						string commandText2 = commandText;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					}
					else
					{
						int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", ObjCustomerPayment.Shop.ShopID, Trans);
						commandText = ((ObjCustomerPayment.PaymentTypeID != 4) ? ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerPayment.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + ",'" + Transaction_comments + "','Customer Sales','" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerPayment.PostCode + "')") : ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerPayment.CashAmount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + ",'" + Transaction_comments + "','Customer Sales','" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerPayment.PostCode + "')"));
						string commandText3 = commandText;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					}
				}
				else if (!flag)
				{
					commandText = "insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(Transdate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerPayment.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + ",'" + Transaction_comments + "','Vendor Cash Purchase','" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerPayment.PostCode + "')";
					string commandText4 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText4, null, ref RecrodAffected);
				}
				else
				{
					int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", ObjCustomerPayment.Shop.ShopID, Trans);
					commandText = ((ObjCustomerPayment.PaymentTypeID != 4) ? ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(Transdate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerPayment.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + ",'" + Transaction_comments + "','Vendor Cash Purchase','" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerPayment.PostCode + "')") : ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(Transdate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjCustomerPayment.CashAmount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + ",'" + Transaction_comments + "','Vendor Cash Purchase','" + Strings.Format(ObjCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjCustomerPayment.PostCode + "')"));
					string commandText5 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText5, null, ref RecrodAffected);
				}
				ObjCustomerPayment.ActivityLog.SQLType = "Insert";
				ObjCustomerPayment.ActivityLog.TableName = "tblAccountTransactions";
				ObjCustomerPayment.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(ObjCustomerPayment.ActivityLog, Trans);
				if (Action == 1)
				{
					MaintainShopAccountBalanceForEntityAccounts(ref ObjCustomerPayment, Trans, strTransactionEntity);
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

	private void MaintainShopAccountBalanceForEntityAccounts(ref CustomerPayment ObjCustomerPayment, SqlTransaction Trans, string strTransactionEntity)
	{
		string text = "Update tblAccountShopBAB set   Accumulative_balance = Accumulative_balance + " + Conversions.ToString(Conversion.Val(ObjCustomerPayment.Amount)) + "  where shop_id =" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + " and Account_id =" + Conversions.ToString(GetAccountID(strTransactionEntity)) + "";
		SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null);
		ObjCustomerPayment.ActivityLog.SQLType = "Update";
		ObjCustomerPayment.ActivityLog.TableName = "tblAccountShopBAB";
		ObjCustomerPayment.ActivityLog.SQL = text;
		UtilityDAL.BuildSQLLog(ObjCustomerPayment.ActivityLog, Trans);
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

	public bool Add(CustomerPayment objCustomerPayment)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		string text = global::Utility.Utility.EnumTransactionType.CustPayment.ToString();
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
				}
				dateTime = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) != 0) ? new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, Conversions.ToInteger("23"), Conversions.ToInteger("59"), Conversions.ToInteger("00")) : Conversions.ToDate(Strings.Format(dateTime)));
				dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
			}
			dateTime2 = CBOCollectionDAL.GetServerDateTime();
			objCustomerPayment.CustomerPaymentID = funGetNewID(objCustomerPayment.Shop.ShopID);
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
			if ((objCustomerPayment.ListOfTenderPaymentDetails.Count == 0) & (objCustomerPayment.PaymentTypeID == 4))
			{
				objCustomerPayment.PaymentTypeID = 1;
			}
			if (!flag)
			{
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Cash_Amount)  values (" + Conversions.ToString(objCustomerPayment.CustomerPaymentID), ", "), Conversions.ToString(objCustomerPayment.Shop.ShopID)), ","), Conversions.ToString(objCustomerPayment.Customer.MemberID)), ",N'"), objCustomerPayment.PaymentNO), "','"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerPayment.Amount)), ",N'"), objCustomerPayment.BankName), "',N'"), objCustomerPayment.ChequeNo), "', "), Conversions.ToString(objCustomerPayment.PaymentTypeID)), ",'"), text), "',N'"), objCustomerPayment.Comments), "','"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerPayment.PostCode), "',"), Conversions.ToString(objCustomerPayment.MemberShopID)), ","), Interaction.IIf(objCustomerPayment.CreditCard.CreditCardID == 0, "NULL", objCustomerPayment.CreditCard.CreditCardID)), ","), objCustomerPayment.CashAmount), ") "), "  Select ident_current('tblMemberReceipts')"));
				objCustomerPayment.CustomerPaymentID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblMemberReceipts", "pk_id", objCustomerPayment.Shop.ShopID, sqlTransaction);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (pk_id, member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Cash_Amount)  values (" + Conversions.ToString(maxID), " , "), Conversions.ToString(objCustomerPayment.CustomerPaymentID)), ", "), Conversions.ToString(objCustomerPayment.Shop.ShopID)), ","), Conversions.ToString(objCustomerPayment.Customer.MemberID)), ",N'"), objCustomerPayment.PaymentNO), "','"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerPayment.Amount)), ",N'"), objCustomerPayment.BankName), "',N'"), objCustomerPayment.ChequeNo), "', "), Conversions.ToString(objCustomerPayment.PaymentTypeID)), ",'"), text), "',N'"), objCustomerPayment.Comments), "','"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerPayment.PostCode), "',"), Conversions.ToString(objCustomerPayment.MemberShopID)), ","), Interaction.IIf(objCustomerPayment.CreditCard.CreditCardID == 0, "NULL", objCustomerPayment.CreditCard.CreditCardID)), ","), objCustomerPayment.CashAmount), ") "));
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			objCustomerPayment.ActivityLog.SQLType = "INSERT";
			objCustomerPayment.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, sqlTransaction);
			commandText = "update tblMemberReceipts Set member_receipt_id=pk_id where pk_id=" + Conversions.ToString(objCustomerPayment.CustomerPaymentID);
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			objCustomerPayment.ActivityLog.SQLType = "UPDATE";
			objCustomerPayment.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, sqlTransaction);
			string right = "CustomerPayment";
			if (objCustomerPayment.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objCustomerPayment.ListOfTenderPaymentDetails)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( " + Conversions.ToString(objCustomerPayment.Shop.ShopID), ", "), Conversions.ToString(objCustomerPayment.CustomerPaymentID)), ", "), Conversions.ToString(objCustomerPayment.Customer.MemberID)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), right), "')  "));
					string commandText3 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					objCustomerPayment.ActivityLog.SQLType = "Insert";
					objCustomerPayment.ActivityLog.TableName = "tblCashTenders";
					objCustomerPayment.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, sqlTransaction);
				}
			}
			if (objCustomerPayment.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, sqlTransaction, "Customer Payment By Credit Card; Payment No is " + objCustomerPayment.PaymentNO + "", 1, "Credit Card", 2))
				{
					goto IL_09a8;
				}
				sqlTransaction.Rollback();
			}
			else if (objCustomerPayment.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, sqlTransaction, "Customer Payment By Check; Payment No is " + objCustomerPayment.PaymentNO + "", 1, "Bank Cheque", 2))
				{
					goto IL_09a8;
				}
				sqlTransaction.Rollback();
			}
			else if (objCustomerPayment.PaymentTypeID == 4)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, sqlTransaction, "Customer Payment By Multi Payments; Payment No is " + objCustomerPayment.PaymentNO + "", 1, "Customer", 2))
				{
					goto IL_09a8;
				}
				sqlTransaction.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, sqlTransaction, "Customer Payment By Cash; Payment No is " + objCustomerPayment.PaymentNO + "", 1, "Customer", 2))
				{
					goto IL_09a8;
				}
				sqlTransaction.Rollback();
			}
			goto end_IL_0029;
			IL_09a8:
			commandText = "update tblMemberReceipts Set SyncDate = GetDate() where pk_id=" + Conversions.ToString(objCustomerPayment.CustomerPaymentID) + " AND shop_id=" + Conversions.ToString(objCustomerPayment.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			objCustomerPayment.ActivityLog.SQLType = "UPDATE";
			objCustomerPayment.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, sqlTransaction);
			objCustomerPayment.ActivityLog.FormAction = "Save";
			objCustomerPayment.ActivityLog.LogRef = Conversions.ToString(objCustomerPayment.CustomerPaymentID);
			objCustomerPayment.ActivityLog.RefType = "Customer Payment ID";
			UtilityDAL.BuildActivityLog(objCustomerPayment.ActivityLog, sqlTransaction);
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

	public bool Add(CustomerPayment objCustomerPayment, SqlTransaction trans)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustPayment.ToString();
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
				}
				dateTime = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) != 0) ? new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, Conversions.ToInteger("23"), Conversions.ToInteger("59"), Conversions.ToInteger("00")) : Conversions.ToDate(Strings.Format(dateTime)));
				dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, DateAndTime.Now.Hour, DateAndTime.Now.Minute, DateAndTime.Now.Second);
			}
			dateTime2 = CBOCollectionDAL.GetServerDateTime();
			CustomerReceiptDAL customerReceiptDAL = new CustomerReceiptDAL();
			objCustomerPayment.CustomerPaymentID = customerReceiptDAL.funGetNewID(objCustomerPayment.Shop.ShopID, trans);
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
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Cash_Amount)  values (" + Conversions.ToString(objCustomerPayment.CustomerPaymentID), ", "), Conversions.ToString(objCustomerPayment.Shop.ShopID)), ","), Conversions.ToString(objCustomerPayment.Customer.MemberID)), ",N'"), objCustomerPayment.PaymentNO), "','"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerPayment.Amount)), ",N'"), objCustomerPayment.BankName), "',N'"), objCustomerPayment.ChequeNo), "', "), Conversions.ToString(objCustomerPayment.PaymentTypeID)), ",'"), text), "',N'"), objCustomerPayment.Comments), "','"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerPayment.PostCode), "',"), Conversions.ToString(objCustomerPayment.MemberShopID)), ","), Interaction.IIf(objCustomerPayment.CreditCard.CreditCardID == 0, "NULL", objCustomerPayment.CreditCard.CreditCardID)), ","), objCustomerPayment.CashAmount), ") "), "  Select ident_current('tblMemberReceipts')"));
				objCustomerPayment.CustomerPaymentID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblMemberReceipts", "pk_id", objCustomerPayment.Shop.ShopID, trans);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberReceipts (pk_id, member_receipt_id,shop_id, member_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,transaction_time,pos_code,MemberShop_ID,CreditCard_ID,Cash_Amount)  values (" + Conversions.ToString(maxID), " , "), Conversions.ToString(objCustomerPayment.CustomerPaymentID)), ", "), Conversions.ToString(objCustomerPayment.Shop.ShopID)), ","), Conversions.ToString(objCustomerPayment.Customer.MemberID)), ",N'"), objCustomerPayment.PaymentNO), "','"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objCustomerPayment.Amount)), ",N'"), objCustomerPayment.BankName), "',N'"), objCustomerPayment.ChequeNo), "', "), Conversions.ToString(objCustomerPayment.PaymentTypeID)), ",'"), text), "',N'"), objCustomerPayment.Comments), "','"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objCustomerPayment.PostCode), "',"), Conversions.ToString(objCustomerPayment.MemberShopID)), ","), Interaction.IIf(objCustomerPayment.CreditCard.CreditCardID == 0, "NULL", objCustomerPayment.CreditCard.CreditCardID)), ","), objCustomerPayment.CashAmount), ") "));
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			objCustomerPayment.ActivityLog.SQLType = "INSERT";
			objCustomerPayment.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, trans);
			commandText = "update tblMemberReceipts Set member_receipt_id=pk_id where pk_id=" + Conversions.ToString(objCustomerPayment.CustomerPaymentID);
			SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
			objCustomerPayment.ActivityLog.SQLType = "UPDATE";
			objCustomerPayment.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, trans);
			string right = "CustomerPayment";
			if (objCustomerPayment.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objCustomerPayment.ListOfTenderPaymentDetails)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( " + Conversions.ToString(objCustomerPayment.Shop.ShopID), ", "), Conversions.ToString(objCustomerPayment.CustomerPaymentID)), ", "), Conversions.ToString(objCustomerPayment.Customer.MemberID)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), right), "')  "));
					string commandText3 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					objCustomerPayment.ActivityLog.SQLType = "Insert";
					objCustomerPayment.ActivityLog.TableName = "tblCashTenders";
					objCustomerPayment.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, trans);
				}
			}
			if (objCustomerPayment.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, trans, "Customer Payment By Credit Card; Payment No is " + objCustomerPayment.PaymentNO + "", 1, "Credit Card", 2))
				{
					goto IL_095d;
				}
				trans.Rollback();
			}
			else if (objCustomerPayment.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, trans, "Customer Payment By Check; Payment No is " + objCustomerPayment.PaymentNO + "", 1, "Bank Cheque", 2))
				{
					goto IL_095d;
				}
				trans.Rollback();
			}
			else if (objCustomerPayment.PaymentTypeID == 4)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, trans, "Customer Payment By Multi Payments; Payment No is " + objCustomerPayment.PaymentNO + "", 1, "Customer", 2))
				{
					goto IL_095d;
				}
				trans.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, trans, "Customer Payment By Cash; Payment No is " + objCustomerPayment.PaymentNO + "", 1, "Customer", 2))
				{
					goto IL_095d;
				}
				trans.Rollback();
			}
			goto end_IL_000e;
			IL_095d:
			commandText = "update tblMemberReceipts Set SyncDate = GetDate() where pk_id=" + Conversions.ToString(objCustomerPayment.CustomerPaymentID) + " AND shop_id=" + Conversions.ToString(objCustomerPayment.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null);
			objCustomerPayment.ActivityLog.SQLType = "UPDATE";
			objCustomerPayment.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, trans);
			objCustomerPayment.ActivityLog.FormAction = "Save";
			objCustomerPayment.ActivityLog.LogRef = Conversions.ToString(objCustomerPayment.CustomerPaymentID);
			objCustomerPayment.ActivityLog.RefType = "Customer Payment ID";
			UtilityDAL.BuildActivityLog(objCustomerPayment.ActivityLog, trans);
			return true;
			end_IL_000e:;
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
		bool result = default(bool);
		return result;
	}

	public object GetMultiPaymentDetail(int mem_id, int transId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "CustomerPayment";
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

	public DataTable GetAll(int CustomerId, int ShopId = 0)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustPayment.ToString();
		try
		{
			string text2 = "SELECT     dbo.tblMemberReceipts.member_receipt_id AS [Customer Payment ID], dbo.tblMemberReceipts.receipt_no AS [Customer Payment No],  dbo.tblMemberReceipts.transaction_date AS [Customer Payment Date], CONVERT(Numeric(20, 0), ROUND(dbo.tblMemberReceipts.amount, 0))   AS [Customer Payment Amount], dbo.tblMemberReceipts.bank_name AS [Bank Name], dbo.tblMemberReceipts.cheque_no AS [Cheque No],   dbo.tblMemberReceipts.payment_type_id AS [Payment Type_ID]," + global::Utility.Utility.gstrInputLanguage + " AS [Payment Type],  dbo.tblMemberReceipts.comments AS Comments, dbo.tblMemberInfo.member_name AS [Customer Name],  dbo.tblMemberReceipts.shop_id AS [Shop ID], dbo.tblMemberReceipts.member_id AS [Customer ID],  RIGHT('000' + dbo.tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), dbo.tblMemberInfo.member_no), 6)  + '-' + RIGHT('0' + CONVERT(varchar(2), dbo.tblMemberInfo.card_duplicate_no),2) AS [Customer Code], dbo.tblMemberInfo.credit_limit AS [Credit Limit],dbo.tblMemberReceipts.CreditCard_ID as [Credit Card ID],dbo.tblDefCreditCards.field_name as [Credit Card] FROM         dbo.cboTableCollection INNER JOIN  dbo.tblMemberReceipts ON dbo.cboTableCollection.cboID = dbo.tblMemberReceipts.payment_type_id INNER JOIN  dbo.tblMemberInfo ON dbo.tblMemberReceipts.member_id = dbo.tblMemberInfo.member_id AND   dbo.tblMemberReceipts.MemberShop_id = dbo.tblMemberInfo.shop_id INNER JOIN  dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id LEFT OUTER JOIN  dbo.tblDefCreditCards ON dbo.tblMemberReceipts.CreditCard_ID = dbo.tblDefCreditCards.credit_card_id WHERE (dbo.tblMemberReceipts.transaction_type = '" + text + "')  AND (tblMemberReceipts.member_id = " + Conversions.ToString(CustomerId) + ") and  CboTableName='tblPaymentType'";
			if (ShopId > 0)
			{
				text2 = text2 + " and (tblMemberReceipts.Membershop_id = " + Conversions.ToString(ShopId) + ")";
			}
			text2 += " ORDER BY [Customer Payment ID] DESC ";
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

	public bool Update(CustomerPayment objCustomerPayment)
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
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblMemberReceipts set  member_id = " + Conversions.ToString(objCustomerPayment.Customer.MemberID), ", receipt_no= N'"), objCustomerPayment.PaymentNO), "',transaction_date = '"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',  amount ="), Conversions.ToString(objCustomerPayment.Amount)), ","), " bank_name = N'"), objCustomerPayment.BankName), "', cheque_no =N'"), objCustomerPayment.ChequeNo), "', payment_type_id = "), Conversions.ToString(objCustomerPayment.PaymentTypeID)), ",comments = N'"), objCustomerPayment.Comments), "', transaction_time = '"), Strings.Format(objCustomerPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',MemberShop_ID="), Conversions.ToString(objCustomerPayment.MemberShopID)), ",pos_code= N'"), objCustomerPayment.PostCode), "',CreditCard_ID="), Interaction.IIf(objCustomerPayment.CreditCard.CreditCardID == 0, "Null", objCustomerPayment.CreditCard.CreditCardID)), ", Cash_Amount ="), objCustomerPayment.CashAmount), ""), " where member_receipt_id = "), objCustomerPayment.CustomerPaymentID), " and shop_id ="), objCustomerPayment.Shop.ShopID), ""));
			objCustomerPayment.ActivityLog.SQLType = "UPDATE";
			objCustomerPayment.ActivityLog.TableName = "tblMemberReceipts";
			objCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, sqlTransaction);
			string commandText2 = commandText;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			string text = "CustomerPayment";
			string empty = string.Empty;
			if (objCustomerPayment.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objCustomerPayment.ListOfTenderPaymentDetails)
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("If Exists(Select * from tblCashTenders where TransId = " + Conversions.ToString(objCustomerPayment.CustomerPaymentID), " and member_id = "), Conversions.ToString(objCustomerPayment.Customer.MemberID)), " and TenderId = "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), " and formName ='"), text), "') "), " update tblCashTenders  set ShopId = '"), Conversions.ToString(objCustomerPayment.Shop.ShopID)), "', member_id = '"), Conversions.ToString(objCustomerPayment.Customer.MemberID)), "', "), " TenderId = '"), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), "', TenderAmount = '"), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), "', RefNo = '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "', "), " CardNo = "), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), " "), " where TransId = "), objCustomerPayment.CustomerPaymentID), " and member_id = '"), objCustomerPayment.Customer.MemberID), "' and TenderId = '"), listOfTenderPaymentDetail.TenderId), "' and formName = '"), text), "' "), " else "), " INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( "), " "), objCustomerPayment.Shop.ShopID), ", "), objCustomerPayment.CustomerPaymentID), ", "), objCustomerPayment.Customer.MemberID), ", "), listOfTenderPaymentDetail.TenderId), ", "), listOfTenderPaymentDetail.TenderAmount), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), text), "') "));
					string commandText3 = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					objCustomerPayment.ActivityLog.SQLType = "UPDATE";
					objCustomerPayment.ActivityLog.TableName = "tblCashTenders";
					objCustomerPayment.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(objCustomerPayment.ActivityLog, sqlTransaction);
				}
			}
			if (objCustomerPayment.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, sqlTransaction, "Customer Payment By Credit Card; Payment No is " + objCustomerPayment.PaymentNO + "", 2, "Credit Card", 2))
				{
					goto IL_08a6;
				}
				sqlTransaction.Rollback();
			}
			else if (objCustomerPayment.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, sqlTransaction, "Customer Payment By Check; Payment No is " + objCustomerPayment.PaymentNO + "", 2, "Bank Cheque", 2))
				{
					goto IL_08a6;
				}
				sqlTransaction.Rollback();
			}
			else if (objCustomerPayment.PaymentTypeID == 4)
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, sqlTransaction, "Customer Payment By Multi Payments; Payment No is " + objCustomerPayment.PaymentNO + "", 2, "Customer", 2))
				{
					goto IL_08a6;
				}
				sqlTransaction.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objCustomerPayment, dateTime, sqlTransaction, "Customer Payment By Cash; Payment No is " + objCustomerPayment.PaymentNO + "", 2, "Customer", 2))
				{
					goto IL_08a6;
				}
				sqlTransaction.Rollback();
			}
			goto end_IL_001c;
			IL_08a6:
			objCustomerPayment.ActivityLog.FormAction = "Update";
			objCustomerPayment.ActivityLog.LogRef = Conversions.ToString(objCustomerPayment.CustomerPaymentID);
			objCustomerPayment.ActivityLog.RefType = "Customer Payment ID";
			UtilityDAL.BuildActivityLog(objCustomerPayment.ActivityLog, sqlTransaction);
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

	public bool Deleted(CustomerPayment ObjCustomerPayment)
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
			commandText = "Delete from  tblAccountTransactions   where entity_id=" + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + " and   credit_for = 'Customer Sales'   and shop_id =" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			ObjCustomerPayment.ActivityLog.SQLType = "DELETE";
			ObjCustomerPayment.ActivityLog.TableName = "tblAccountTransactions";
			ObjCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(ObjCustomerPayment.ActivityLog, sqlTransaction);
			commandText = "Delete from tblMemberReceipts  where (member_receipt_id  = " + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + ") and (shop_id =" + Conversions.ToString(ObjCustomerPayment.Shop.ShopID) + ")";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			ObjCustomerPayment.ActivityLog.SQLType = "DELETE";
			ObjCustomerPayment.ActivityLog.TableName = "tblMemberReceipts";
			ObjCustomerPayment.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(ObjCustomerPayment.ActivityLog, sqlTransaction);
			ObjCustomerPayment.ActivityLog.FormAction = "DELETE";
			ObjCustomerPayment.ActivityLog.LogRef = Conversions.ToString(ObjCustomerPayment.CustomerPaymentID);
			ObjCustomerPayment.ActivityLog.RefType = "Customer Payment ID";
			UtilityDAL.BuildActivityLog(ObjCustomerPayment.ActivityLog, sqlTransaction);
			string empty = string.Empty;
			string text = "CustomerPayment";
			if (ObjCustomerPayment.ListOfTenderPaymentDetails.Count != 0)
			{
				empty = "Delete from tblCashTenders  where TransId = " + Conversions.ToString(ObjCustomerPayment.CustomerPaymentID) + " and member_id = '" + Conversions.ToString(ObjCustomerPayment.Customer.MemberID) + "' and formName = '" + text + "' ";
				string commandText2 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				ObjCustomerPayment.ActivityLog.SQLType = "DELETE";
				ObjCustomerPayment.ActivityLog.TableName = "tblCashTenders";
				ObjCustomerPayment.ActivityLog.SQL = empty;
				UtilityDAL.BuildSQLLog(ObjCustomerPayment.ActivityLog, sqlTransaction);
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
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("SELECT max(closing_date) LastClosing From tblMemberClosing Where (member_id =  " + Conversions.ToString(CustomerID), ")"), Interaction.IIf(shopID != 0, " AND shop_id = " + Conversions.ToString(shopID), "")));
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

	public double GetClosingBalance(int CustomerID, DateTime ClosingDate)
	{
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("SELECT closing_balance From tblMemberClosing Where (member_id =  " + Conversions.ToString(CustomerID), ") AND (closing_date=  '"), Interaction.IIf(Information.IsDBNull(ClosingDate), DateTime.Now, ClosingDate)), "')"));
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

	public bool CalculateSalesAgainstCustomer(ref CustomerPayment ObjModalPayment)
	{
		double saleAmount = 0.0;
		double receiveAmount = 0.0;
		string text = global::Utility.Utility.EnumTransactionType.CustPayment.ToString();
		string text2 = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			DateTime dateTime = GetLastClosing(ObjModalPayment.Customer.MemberID, ObjModalPayment.MemberShopID);
			if (DateTime.Compare(dateTime, DateAndTime.Now.Date.AddYears(-100)) < 0)
			{
				dateTime = Convert.ToDateTime(global::Utility.Utility.GetSystemConfigurationValue("Business_Start_Date"));
			}
			double closingBalance = GetClosingBalance(ObjModalPayment.Customer.MemberID, Conversions.ToDate(Interaction.IIf(Information.IsDBNull(dateTime), DateTime.Now, dateTime)));
			string text3 = "SELECT ISNULL(SUM(CreditAmount),0) AS totalSales From tblSales";
			text3 = text3 + " where (member_id = '" + Conversions.ToString(ObjModalPayment.Customer.MemberID) + "') AND  (isCreditSale = 1) and shop_id =" + Conversions.ToString(ObjModalPayment.Shop.ShopID) + " and (memberShopID = " + Conversions.ToString(ObjModalPayment.MemberShopID) + ")";
			text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + "  and (tblSales.sale_date between '", Interaction.IIf(Information.IsDBNull(dateTime), serverDateTime, Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd"))), " 00:00:00' and '"), serverDateTime.ToString("yyyy-MM-dd")), " 23:59:59' )"));
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text3, null);
			while (sqlDataReader.Read())
			{
				saleAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["totalSales"]));
			}
			text3 = "SELECT     ISNULL(SUM(amount),0) AS total_receipts";
			text3 += " From tblMemberReceipts";
			text3 = text3 + " WHERE  (transaction_type = '" + text2 + "') AND (member_id = " + Conversions.ToString(ObjModalPayment.Customer.MemberID) + ") and MemberShop_id =" + Conversions.ToString(ObjModalPayment.MemberShopID) + "";
			text3 = text3 + " AND (convert(datetime ,  left(transaction_date , 11)) BETWEEN '" + Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd") + "' AND  '" + Strings.Format(serverDateTime, "yyyy-MM-dd") + "')";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text3, null);
			while (sqlDataReader.Read())
			{
				receiveAmount = Conversions.ToDouble(Convert.ToString(RuntimeHelpers.GetObjectValue(sqlDataReader["total_receipts"])));
			}
			text3 = "SELECT     ISNULL(SUM(amount),0) AS total_payments";
			text3 += " From tblMemberReceipts";
			text3 = text3 + " WHERE  (transaction_type = '" + text + "') AND (member_id = " + Conversions.ToString(ObjModalPayment.Customer.MemberID) + ") and MemberShop_id =" + Conversions.ToString(ObjModalPayment.MemberShopID) + "";
			text3 = text3 + " AND (convert(datetime ,  left(transaction_date , 11)) BETWEEN '" + Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd") + "' AND  '" + Strings.Format(serverDateTime, "yyyy-MM-dd") + "')";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text3, null);
			double paidAmount = default(double);
			while (sqlDataReader.Read())
			{
				paidAmount = Conversions.ToDouble(Convert.ToString(RuntimeHelpers.GetObjectValue(sqlDataReader["total_payments"])));
			}
			ObjModalPayment.LastClsoingDate = dateTime;
			ObjModalPayment.LastClosingAmount = closingBalance;
			ObjModalPayment.PaidAmount = paidAmount;
			ObjModalPayment.SaleAmount = saleAmount;
			ObjModalPayment.ReceiveAmount = receiveAmount;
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
}
