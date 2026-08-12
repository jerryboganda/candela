using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SupplierPaymentDAL
{
	private string FormName;

	public SupplierPaymentDAL()
	{
		FormName = "";
	}

	public bool IsValidateForSave(SupplierPayments objPayments)
	{
		try
		{
			string commandText = "SELECT max(closing_date) as LastClosing From tblSupplierClosingBalance Where (Supplier_id =  " + Conversions.ToString(objPayments.Supplier.SupplierID) + ")";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["LastClosing"])))
				{
					return true;
				}
				if (DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["LastClosing"])), objPayments.PaymentDate) >= 0)
				{
					throw new Exception("Payment date must be greater than Last Closing of Supplier" + sqlDataReader[0].ToString());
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

	public bool IsValidateForUpdateDelete(SupplierPayments objPayments, DateTime dtTrans)
	{
		try
		{
			string commandText = "SELECT max(closing_date) as LastClosing From tblSupplierClosingBalance Where (Supplier_id =  " + Conversions.ToString(objPayments.Supplier.SupplierID) + ")";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["LastClosing"])))
					{
						return true;
					}
					if (DateTime.Compare(dtTrans, Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["LastClosing"]))) <= 0)
					{
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Payment can not be Deleted\\Updated because \r\nLast closing date [", sqlDataReader["LastClosing"]), "] is greater than  the payment date")));
					}
					if (DateTime.Compare(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["LastClosing"])), objPayments.PaymentDate) >= 0)
					{
						throw new Exception(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Payment date must be greater than Last Closing of Supplier [", sqlDataReader["LastClosing"]), "]")));
					}
				}
			}
			if (objPayments.PaymentMode.ID != 3)
			{
				commandText = "select * from tblSupplierVoucherPosted where supplier_payment_id=" + Conversions.ToString(objPayments.ID);
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("Payment can not be Deleted\\Updated because its Voucher has been posted. Please go to Voucher Posting Screen and delete its voucher entry.");
				}
				return true;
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

	public DateTime? GetPurchaseLastClosingDate(int SupplierID)
	{
		try
		{
			string text = "SELECT closing_date LastClosing From tblSupplierClosingBalance Where (Supplier_id =  " + Conversions.ToString(SupplierID) + ")";
			text += " order by closing_date desc ";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					object obj = sqlDataReader["LastClosing"];
					DateTime? dateTime = default(DateTime?);
					return (obj != null) ? ((DateTime?)obj) : dateTime;
				}
			}
			return Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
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

	public SupplierPayments GetPaymentDetail(int SupplierID, DateTime ClosingDate)
	{
		try
		{
			SupplierPayments supplierPayments = new SupplierPayments();
			string commandText = " SELECT closing_balance From tblSupplierClosingBalance Where (Supplier_id =  " + Conversions.ToString(SupplierID) + ") AND (closing_date between  '" + ClosingDate.ToString("yyyy-MM-dd 00:00:00") + "' and '" + ClosingDate.ToString("yyyy-MM-dd 23:59:59") + "')";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader[0])))
					{
						supplierPayments.OpeningBalance = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
					}
				}
			}
			commandText = "SELECT SUM(invoice_amount + isnull(adjustment_amount , 0) + isnull(LoadingExp,0) + isnull(FreightExp,0) + isnull(OtherExp,0) + IsNull(sales_tax,0)) AS Total  FROM         tblSupplierInvoice  WHERE     (invoice_date > CONVERT(DATETIME, '" + ClosingDate.ToString("yyyy-MM-dd") + "', 102)) AND (payment_mode = 'Credit')  AND (supplier_id =" + Conversions.ToString(SupplierID) + ") AND (invoice_no <> 'ClosingInv')";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					sqlDataReader2.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader2[0])))
					{
						supplierPayments.TotalPurchases = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader2[0]));
					}
				}
			}
			commandText = "SELECT SUM(tblSupplierAccounts.amount) as total_payment_amount FROM tblSupplierPayments INNER JOIN tblSupplierAccounts ON tblSupplierPayments.supplier_payment_id = tblSupplierAccounts.transaction_id and tblSupplierPayments.shop_id = tblSupplierAccounts.shop_id  WHERE (tblSupplierPayments.supplier_id = " + Conversions.ToString(SupplierID) + ") AND (tblSupplierAccounts.tranaction_date > CONVERT(DATETIME, '" + ClosingDate.ToString("yyyy-MM-dd") + "', 102)) AND (tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Payment.ToString() + "')";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					sqlDataReader3.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader3[0])))
					{
						supplierPayments.PaidAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader3[0]));
					}
				}
			}
			commandText = "SELECT ISNULL(SUM(tblSupplierAccounts.amount),0) AS total_return_amount FROM tblSuppPurchaseReturn INNER JOIN tblSupplierAccounts ON tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id AND tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id WHERE (tblSuppPurchaseReturn.supplier_id = " + Conversions.ToString(SupplierID) + ") AND (tblSupplierAccounts.tranaction_date > CONVERT(DATETIME, '" + ClosingDate.ToString("yyyy-MM-dd") + "', 102)) AND (tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "')";
			using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader4.HasRows)
				{
					sqlDataReader4.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader4[0])))
					{
						supplierPayments.TotalReturns = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader4[0]));
					}
				}
			}
			return supplierPayments;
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

	public bool Add(SupplierPayments objPayments)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tblSupplierPayments (shop_id, supplier_id, invoice_id,bank_name,  cheque_no, payment_type_id, comments, Exchange_Rate,Invoice_Shop_Id)  values ('" + Conversions.ToString(objPayments.Shop.ShopID), "','"), Conversions.ToString(objPayments.Supplier.SupplierID)), "',"), Interaction.IIf(objPayments.Invoice.InvoiceID == 0, "NULL", objPayments.Invoice.InvoiceID)), " ,N'"), objPayments.BankName), "' , N'"), objPayments.ChequeNo), "' ,"), objPayments.PaymentMode.ID), ",N'"), objPayments.Comments.Replace("'", "''")), "',"), objPayments.ExchanageRate), ","), Interaction.IIf(objPayments.InvoiceShopId == 0, "NULL", objPayments.InvoiceShopId)), " ) Select Ident_Current('tblSupplierPayments')"));
			objPayments.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSupplierPayments (supplier_Payment_ID, shop_id, supplier_id, invoice_id,bank_name,  cheque_no, payment_type_id, comments, Exchange_Rate,Invoice_Shop_Id)  values (" + Conversions.ToString(objPayments.ID), ",  '"), Conversions.ToString(objPayments.Shop.ShopID)), "','"), Conversions.ToString(objPayments.Supplier.SupplierID)), "',"), Interaction.IIf(objPayments.Invoice.InvoiceID == 0, "NULL", objPayments.Invoice.InvoiceID)), " ,N'"), objPayments.BankName), "' , N'"), objPayments.ChequeNo), "' ,"), objPayments.PaymentMode.ID), ",N'"), objPayments.Comments.Replace("'", "''")), "',"), objPayments.ExchanageRate), ","), Interaction.IIf(objPayments.InvoiceShopId == 0, "NULL", objPayments.InvoiceShopId)), ")"));
			objPayments.ActivityLog.SQLType = "INSERT";
			objPayments.ActivityLog.TableName = "tblSupplierPayments";
			objPayments.ActivityLog.SQL = commandText;
			objPayments.ActivityLog.ShopID = -99;
			UtilityDAL.BuildSQLLog(objPayments.ActivityLog, sqlTransaction);
			string right = "SupplierPayments";
			string empty = string.Empty;
			if (objPayments.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objPayments.ListOfTenderPaymentDetails)
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( " + Conversions.ToString(listOfTenderPaymentDetail.ShopId), ", "), Conversions.ToString(objPayments.ID)), ", "), Conversions.ToString(objPayments.Supplier.SupplierID)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), right), "')  "));
					string commandText2 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					objPayments.ActivityLog.SQLType = "Insert";
					objPayments.ActivityLog.TableName = "tblCashTenders";
					objPayments.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(objPayments.ActivityLog, sqlTransaction);
				}
			}
			CommonDAL commonDAL = new CommonDAL();
			SupplierPayments supplierPayments = objPayments;
			objPayments.SupplierLedger.TransactionID = objPayments.ID;
			objPayments.SupplierLedger.CashAmount = objPayments.CashAmount;
			supplierPayments = null;
			commonDAL.SaveSupplierLedger(objPayments.SupplierLedger, sqlTransaction);
			CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
			customerANDVendorAccounts.EntityTransactionID = Conversions.ToInteger(objPayments.SupplierLedger.SupplierAccountID);
			customerANDVendorAccounts.Shop = objPayments.Shop;
			customerANDVendorAccounts.NetTotal = objPayments.PaymentAmount * -1.0;
			customerANDVendorAccounts.TransactionDate = objPayments.SupplierLedger.TransactionDate;
			if (objPayments.PaymentMode.ID == 1)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor '" + objPayments.Supplier.SupplierName + "' by Cash";
			}
			if (objPayments.PaymentMode.ID == 2)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor '" + objPayments.Supplier.SupplierName + "' by Cheque";
			}
			if (objPayments.PaymentMode.ID == 3)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor '" + objPayments.Supplier.SupplierName + "' by Bank Transfer";
			}
			if (objPayments.PaymentMode.ID == 4)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor '" + objPayments.Supplier.SupplierName + "' by Multi Payments";
			}
			customerANDVendorAccounts.Action = 1;
			customerANDVendorAccounts.TransactionEntity = "Vendor Purchase";
			customerANDVendorAccounts.User = objPayments.User;
			customerANDVendorAccounts.ActivityLog = objPayments.ActivityLog;
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				if (objPayments.PaymentMode.ID == 4)
				{
					customerANDVendorAccounts.NetTotal = objPayments.CashAmount * -1.0;
				}
				commonDAL.SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, Conversions.ToBoolean(Interaction.IIf((objPayments.PaymentMode.ID == 1) | (objPayments.PaymentMode.ID == 4), false, true)));
			}
			else
			{
				commonDAL.SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, Conversions.ToBoolean(Interaction.IIf(objPayments.PaymentMode.ID == 1, false, true)));
			}
			objPayments.ActivityLog.FormAction = "Save";
			objPayments.ActivityLog.LogRef = Conversions.ToString(objPayments.ID);
			objPayments.ActivityLog.RefType = "Supplier Payment ID";
			UtilityDAL.BuildActivityLog(objPayments.ActivityLog, sqlTransaction);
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

	public object GetMultiPaymentDetail(int mem_id, int transId, int shopid = -99)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "SupplierPayments";
			string selectCommandText = "Select tblDefCreditCards.credit_card_id [CreditCardId], tblDefCreditCards.field_name [Credit Card], ISNULL(CT.TenderAmount, 0) AS Amount,isNull(RefNo,'') [Ref No], tblDefCreditCards.CardType,CT.CardNo,CT.CardHolderName  FROM  tblDefCreditCards LEFT OUTER JOIN (select TenderId, TenderAmount, RefNo,CardNo,CardHolderName from tblCashTenders WHERE   (tblCashTenders.member_id = " + Conversions.ToString(mem_id) + " and tblCashTenders.TransId = " + Conversions.ToString(transId) + " AND (tblCashTenders.formName = '" + text + "')) and shopid = " + Conversions.ToString(shopid) + " ) ct ON tblDefCreditCards.credit_card_id = CT.TenderID ";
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

	public bool Update(SupplierPayments objPayments)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			FormName = objPayments.ActivityLog.Source;
			string text = "update tblSupplierPayments set shop_id ='" + Conversions.ToString(objPayments.Shop.ShopID) + "', supplier_id = '" + Conversions.ToString(objPayments.Supplier.SupplierID) + "',  bank_name = N'" + objPayments.BankName + "' , cheque_no = N'" + objPayments.ChequeNo + "' , payment_type_id= '" + Conversions.ToString(objPayments.PaymentMode.ID) + "', comments = N'" + objPayments.Comments.Replace("'", "''") + "' where (supplier_payment_id = '" + Conversions.ToString(objPayments.ID) + "') and shop_id ='" + Conversions.ToString(objPayments.Shop.ShopID) + "'";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objPayments.ActivityLog.SQLType = "INSERT";
			objPayments.ActivityLog.TableName = "tblSupplierPayments";
			objPayments.ActivityLog.SQL = text;
			objPayments.ActivityLog.ShopID = objPayments.Shop.ShopID;
			objPayments.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objPayments.ActivityLog, sqlTransaction);
			string text2 = "SupplierPayments";
			string empty = string.Empty;
			if (objPayments.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objPayments.ListOfTenderPaymentDetails)
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("If Exists(Select * from tblCashTenders where TransId = " + Conversions.ToString(objPayments.ID), " and member_id = "), Conversions.ToString(objPayments.Supplier.SupplierID)), " and TenderId = "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), " and formName ='"), text2), "' and ShopId = '"), Conversions.ToString(listOfTenderPaymentDetail.ShopId)), "') "), " update tblCashTenders  set ShopId = '"), Conversions.ToString(listOfTenderPaymentDetail.ShopId)), "', member_id = '"), Conversions.ToString(objPayments.Supplier.SupplierID)), "', "), " TenderId = '"), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), "', TenderAmount = '"), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), "', RefNo = '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "', "), " CardNo = "), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), " "), " where TransId = "), objPayments.ID), " and member_id = '"), objPayments.Supplier.SupplierID), "' and TenderId = '"), listOfTenderPaymentDetail.TenderId), "' and formName = '"), text2), "' and ShopId = '"), listOfTenderPaymentDetail.ShopId), "' "), " else "), " INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( "), " "), listOfTenderPaymentDetail.ShopId), ", "), objPayments.ID), ", "), objPayments.Supplier.SupplierID), ", "), listOfTenderPaymentDetail.TenderId), ", "), listOfTenderPaymentDetail.TenderAmount), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), text2), "') "));
					string commandText = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					objPayments.ActivityLog.SQLType = "UPDATE";
					objPayments.ActivityLog.TableName = "tblCashTenders";
					objPayments.ActivityLog.SQL = empty;
					objPayments.ActivityLog.ShopID = listOfTenderPaymentDetail.ShopId;
					UtilityDAL.BuildSQLLog(objPayments.ActivityLog, sqlTransaction);
				}
			}
			CommonDAL commonDAL = new CommonDAL();
			SupplierPayments supplierPayments = objPayments;
			objPayments.SupplierLedger.CashAmount = objPayments.CashAmount;
			supplierPayments = null;
			commonDAL.UpdateSupplierLedger(objPayments.SupplierLedger, sqlTransaction, FormName);
			CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
			customerANDVendorAccounts.EntityTransactionID = Conversions.ToInteger(objPayments.SupplierLedger.SupplierAccountID);
			customerANDVendorAccounts.Shop = objPayments.Shop;
			customerANDVendorAccounts.NetTotal = objPayments.PaymentAmount * -1.0;
			customerANDVendorAccounts.TransactionDate = objPayments.SupplierLedger.TransactionDate;
			if (objPayments.PaymentMode.ID == 1)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor '" + objPayments.Supplier.SupplierName + "' by Cash";
			}
			if (objPayments.PaymentMode.ID == 2)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor '" + objPayments.Supplier.SupplierName + "' by Cheque";
			}
			if (objPayments.PaymentMode.ID == 3)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor '" + objPayments.Supplier.SupplierName + "' by Bank Transfer";
			}
			if (objPayments.PaymentMode.ID == 4)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor '" + objPayments.Supplier.SupplierName + "' by Multi Payments";
			}
			customerANDVendorAccounts.Action = 2;
			customerANDVendorAccounts.TransactionEntity = "Vendor Purchase";
			customerANDVendorAccounts.User = objPayments.User;
			customerANDVendorAccounts.ActivityLog = objPayments.ActivityLog;
			if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
			{
				if (objPayments.PaymentMode.ID == 4)
				{
					customerANDVendorAccounts.NetTotal = objPayments.CashAmount * -1.0;
				}
				commonDAL.SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, Conversions.ToBoolean(Interaction.IIf((objPayments.PaymentMode.ID == 1) | (objPayments.PaymentMode.ID == 4), false, true)));
			}
			else
			{
				commonDAL.SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, Conversions.ToBoolean(Interaction.IIf(objPayments.PaymentMode.ID == 1, false, true)));
			}
			objPayments.ActivityLog.FormAction = "Update";
			objPayments.ActivityLog.LogRef = Conversions.ToString(objPayments.ID);
			objPayments.ActivityLog.RefType = "Supplier Payment ID";
			objPayments.ActivityLog.Source = FormName;
			UtilityDAL.BuildActivityLog(objPayments.ActivityLog, sqlTransaction);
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

	public bool Deleted(SupplierPayments objPayments)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
			customerANDVendorAccounts.EntityTransactionID = Conversions.ToInteger(objPayments.SupplierLedger.SupplierAccountID);
			customerANDVendorAccounts.Shop = objPayments.Shop;
			customerANDVendorAccounts.NetTotal = objPayments.PaymentAmount * -1.0;
			customerANDVendorAccounts.TransactionDate = objPayments.SupplierLedger.TransactionDate;
			customerANDVendorAccounts.TransactionComments = "Payment made to vendor.";
			customerANDVendorAccounts.Action = 3;
			customerANDVendorAccounts.TransactionEntity = "Vendor Purchase";
			customerANDVendorAccounts.User = objPayments.User;
			customerANDVendorAccounts.ActivityLog = objPayments.ActivityLog;
			CommonDAL commonDAL = new CommonDAL();
			commonDAL.SaveCustomerAndVendorAccounts(customerANDVendorAccounts, sqlTransaction, Conversions.ToBoolean(Interaction.IIf(objPayments.PaymentMode.ID == 1, false, true)));
			string text = "";
			text = objPayments.ActivityLog.Source;
			commonDAL.DeleteSupplierLedger(objPayments.ID, global::Utility.Utility.EnumTransactionType.Payment.ToString(), objPayments.Shop.ShopID, sqlTransaction, text);
			DeleteSuppPayments(objPayments, sqlTransaction);
			if (objPayments.PaymentMode.ID == 1)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor ''" + objPayments.Supplier.SupplierName + "'' by Cash";
			}
			if (objPayments.PaymentMode.ID == 2)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor ''" + objPayments.Supplier.SupplierName + "'' by Cheque";
			}
			if (objPayments.PaymentMode.ID == 3)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor ''" + objPayments.Supplier.SupplierName + "'' by Bank Transfer";
			}
			if (objPayments.PaymentMode.ID == 4)
			{
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor ''" + objPayments.Supplier.SupplierName + "'' by Multi Payments";
			}
			string commandText = "SELECT tat.account_record_id  FROM tblAccountTransactions tat WHERE tat.comments = '" + customerANDVendorAccounts.TransactionComments + "' AND tat.Entity_id=" + Conversions.ToString(customerANDVendorAccounts.EntityTransactionID) + " ";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			DateTime? transactionDate = default(DateTime?);
			commonDAL.DeleteTransaction(num, customerANDVendorAccounts.Shop.ShopID, transactionDate, sqlTransaction, text);
			objPayments.ActivityLog.FormAction = "Delete";
			objPayments.ActivityLog.LogRef = Conversions.ToString(objPayments.ID);
			objPayments.ActivityLog.RefType = "Supplier Payment ID";
			UtilityDAL.BuildActivityLog(objPayments.ActivityLog, sqlTransaction);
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

	public string GetMappedBankName(int ShopID)
	{
		try
		{
			string commandText = " select detail_title AS BankName from tblGlCOAMainSubSubDetail where detail_code in (select convert(varchar, dbo.GetGLAccountName (Config_Value))  from tblShopConfiguration where config_name = 'gl_acc_Bank' and shop_id= " + Conversions.ToString(ShopID) + " )";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["BankName"])))
					{
						return Conversions.ToString(sqlDataReader["BankName"]);
					}
				}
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

	public DataTable GetAll(int SupplierID, byte PayClosingValue, DateTime ClosingDate, string strCondition = "")
	{
		try
		{
			string text = "SELECT tblSupplierPayments.supplier_payment_id,  tblSupplierAccounts.tranaction_date   as [Payment Date], ISNULL(tblSupplierAccounts.amount,0) as [Paid Amount], ISNULL(tblSupplierInvoice.invoice_no,'') as   [GRN Invoice No], ISNULL(tblSupplierInvoice.invoice_amount,0) + isnull(adjustment_amount,0) + isnull(sales_tax,0) + isnull(loadingexp,0) + isnull(Freightexp,0) + isnull(OtherExp,0) as  [Invoice Amount],   tblSuppPaymentType.payment_type, tblSupplierPayments.cheque_no,  tblSupplierPayments.bank_name , tblSupplierAccounts.cheque_bounce_status,  ISNULL(tblSupplierPayments.invoice_id,0),tblSupplierPayments.comments as [Comments],  CASE WHEN tblSupplierPayments.shop_id = -99 THEN 'HO'ELSE ISNULL(tblDefShops.shop_name, '') END AS [Shop Name],  tblSupplierPayments.shop_id,ISNULL(tblSupplierInvoice.adjustment_amount,0) As adjustment_amount,  tblSupplierAccounts.supp_account_id,ISNULL(tblSupplierAccounts.Cash_Amount,0) as CashAmount FROM tblSupplierPayments INNER JOIN  (select cboID, " + global::Utility.Utility.gstrSystemLanguage + " as payment_type from cboTableCollection where cboTableName = 'tblSuppPaymentType')as tblSuppPaymentType ON   tblSupplierPayments.payment_type_id = tblSuppPaymentType.cboID  INNER JOIN tblSupplierAccounts ON tblSupplierPayments.shop_id = tblSupplierAccounts.shop_id  AND tblSupplierPayments.supplier_payment_id = tblSupplierAccounts.transaction_id  LEFT OUTER JOIN tblSupplierInvoice ON  tblSupplierPayments.invoice_id = tblSupplierInvoice.invoice_id and tblSupplierPayments.Invoice_Shop_Id = tblSupplierInvoice.shop_ID  LEFT JOIN tblDefShops ON tblSupplierPayments.shop_id = tblDefShops.shop_id  WHERE (tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Payment.ToString() + "') and  (tblSupplierPayments.supplier_id = '" + Conversions.ToString(SupplierID) + "')";
			if (PayClosingValue == 1)
			{
				text = text + " AND   (tblSupplierAccounts.tranaction_date > CONVERT(DATETIME, '" + ClosingDate.ToString("yyyy-MM-dd") + "', 102))";
			}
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

	public DataTable GetAllSupplierDetail(DateTime dptFromDate, DateTime dptToDate, int SupplierID, byte PayClosingValue, DateTime ClosingDate, string strCondition = "")
	{
		try
		{
			string text;
			if (SupplierID > 0)
			{
				text = " SELECT     tblSupplierPayments.supplier_payment_id, tblSupplierAccounts.tranaction_date AS [Payment Date], tblSupplierAccounts.amount AS Amount,  tblSupplierInvoice.invoice_no AS [Invoice No], tblSupplierInvoice.invoice_amount + tblSupplierInvoice.adjustment_amount AS [Invoice Amount],  tblSuppPaymentType.payment_type, tblSupplierPayments.cheque_no, tblSupplierPayments.bank_name, tblSupplierAccounts.cheque_bounce_status,  tblSupplierPayments.invoice_id, tblSupplierPayments.comments AS Comments, tblSupplierPayments.shop_id, tblSupplierInvoice.adjustment_amount,  tblSupplierAccounts.supp_account_id, tblDefSuppliers.field_name As [Supplier Name],  CASE WHEN tblSupplierPayments.shop_id = -99 THEN 'HO' ELSE tblDefShops.shop_name END AS [Shop Name]  FROM         tblDefSuppliers RIGHT OUTER JOIN  tblSupplierPayments INNER JOIN  (SELECT     CboID, " + global::Utility.Utility.gstrSystemLanguage + " AS payment_type  FROM cboTableCollection  WHERE      CboTableName = 'tblSuppPaymentType') AS tblSuppPaymentType ON  tblSupplierPayments.payment_type_id = tblSuppPaymentType.CboID INNER JOIN  tblSupplierAccounts ON tblSupplierPayments.shop_id = tblSupplierAccounts.shop_id AND   tblSupplierPayments.supplier_payment_id = tblSupplierAccounts.transaction_id ON   tblDefSuppliers.supplier_id = tblSupplierPayments.supplier_id LEFT OUTER JOIN  tblSupplierInvoice ON tblSupplierPayments.invoice_id = tblSupplierInvoice.invoice_id and tblSupplierPayments.Invoice_Shop_Id = tblSupplierInvoice.shop_ID  left JOIN tblDefShops ON tblSupplierPayments.shop_id = tblDefShops.shop_id  WHERE     (tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Payment.ToString() + "') and  (tblSupplierPayments.supplier_id = '" + Conversions.ToString(SupplierID) + "') and tblSupplierAccounts.tranaction_date BETWEEN '" + Strings.Format(dptFromDate, "yyyy-MM-dd") + " 00:00:00' and '" + Strings.Format(dptToDate, "yyyy-MM-dd") + " 23:59:59'";
				if (PayClosingValue == 1)
				{
					text = text + " AND   (tblSupplierAccounts.tranaction_date > CONVERT(DATETIME, '" + Conversions.ToString(ClosingDate) + "', 102))";
				}
			}
			else
			{
				text = " SELECT     tblSupplierPayments.supplier_payment_id, tblSupplierAccounts.tranaction_date AS [Payment Date], tblSupplierAccounts.amount AS Amount,  tblSupplierInvoice.invoice_no AS [Invoice No], tblSupplierInvoice.invoice_amount + tblSupplierInvoice.adjustment_amount AS [Invoice Amount],  tblSuppPaymentType.payment_type, tblSupplierPayments.cheque_no, tblSupplierPayments.bank_name, tblSupplierAccounts.cheque_bounce_status,  tblSupplierPayments.invoice_id, tblSupplierPayments.comments AS Comments, tblSupplierPayments.shop_id, tblSupplierInvoice.adjustment_amount,  tblSupplierAccounts.supp_account_id, tblDefSuppliers.field_name As [Supplier Name],  CASE WHEN tblSupplierPayments.shop_id = -99 THEN 'HO' ELSE tblDefShops.shop_name END AS [Shop Name]  FROM         tblDefSuppliers RIGHT OUTER JOIN  tblSupplierPayments INNER JOIN  (SELECT     CboID, " + global::Utility.Utility.gstrSystemLanguage + " AS payment_type  FROM cboTableCollection  WHERE      CboTableName = 'tblSuppPaymentType') AS tblSuppPaymentType ON  tblSupplierPayments.payment_type_id = tblSuppPaymentType.CboID INNER JOIN  tblSupplierAccounts ON tblSupplierPayments.shop_id = tblSupplierAccounts.shop_id AND   tblSupplierPayments.supplier_payment_id = tblSupplierAccounts.transaction_id ON   tblDefSuppliers.supplier_id = tblSupplierPayments.supplier_id LEFT OUTER JOIN  tblSupplierInvoice ON tblSupplierPayments.invoice_id = tblSupplierInvoice.invoice_id and tblSupplierPayments.Invoice_Shop_Id = tblSupplierInvoice.shop_ID  left JOIN tblDefShops ON tblSupplierPayments.shop_id = tblDefShops.shop_id  WHERE     (tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Payment.ToString() + "') and tblSupplierAccounts.tranaction_date BETWEEN '" + Strings.Format(dptFromDate, "yyyy-MM-dd") + " 00:00:00' and '" + Strings.Format(dptToDate, "yyyy-MM-dd") + " 23:59:59'";
				if (PayClosingValue == 1)
				{
					text = text + " AND   (tblSupplierAccounts.tranaction_date > CONVERT(DATETIME, '" + Conversions.ToString(ClosingDate) + "', 102))";
				}
			}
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

	public object DeleteSuppPayments(SupplierPayments objPayments, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "Delete from tblsupplierpayments where (shop_id =  " + Conversions.ToString(objPayments.Shop.ShopID) + ") AND  supplier_payment_id=" + Conversions.ToString(objPayments.ID) + "";
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblsupplierpayments";
			activityLog.SQL = empty;
			activityLog.ShopID = Conversions.ToInteger("-99");
			activityLog.Source = "Supplier Payments";
			UtilityDAL.BuildSQLLog(activityLog, trans);
			string empty2 = string.Empty;
			string text = "SupplierPayments";
			if (objPayments.ListOfTenderPaymentDetails.Count != 0)
			{
				empty2 = "Delete from tblCashTenders  where TransId = " + Conversions.ToString(objPayments.ID) + " and member_id = '" + Conversions.ToString(objPayments.Supplier.SupplierID) + "' and formName = '" + text + "' ";
				string commandText2 = empty2;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				activityLog.SQLType = "DELETE";
				activityLog.TableName = "tblCashTenders";
				activityLog.SQL = empty2;
				UtilityDAL.BuildSQLLog(activityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		object result = default(object);
		return result;
	}
}
