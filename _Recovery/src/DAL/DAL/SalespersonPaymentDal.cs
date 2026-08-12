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
public class SalespersonPaymentDal
{
	[DebuggerNonUserCode]
	public SalespersonPaymentDal()
	{
	}

	public double GetClosingBalance(ref SalespersonPaymentModel ObjModalReceipt)
	{
		try
		{
			string commandText = "declare @sales as money select @sales = sum(tbl1.SALES)\t from (SELECT tblsaleslineitems.employee_id,    CASE WHEN Isnull(tblsales.showtagprice, 0) = 0 THEN Sum( (tblsaleslineitems.qty * tblsaleslineitems.unit_price ) -(( Isnull(tblsaleslineitems.product_discount_amount, 0) *Isnull(tblsaleslineitems.qty, 0) ) +(CASE WHEN ( Isnull( tblsaleslineitems.customerdiscount, 0) = 0 ) THEN Isnull(  tblsaleslineitems.mem_discount_amount, 0)ELSE Isnull( tblsaleslineitems.customerdiscount, 0) END * Isnull(tblsaleslineitems.qty, 0) ) +Isnull(tblsaleslineitems.product_mkt_discount, 0) - Isnull(tblsaleslineitems.product_adj_discount, 0) ) + (Isnull(tblsaleslineitems.vatchargedperunit, 0) * (tblsaleslineitems.qty / CASE Isnull(tblsaleslineitems.pro_weight, 0)WHEN 0 THEN 1 ELSE tblsaleslineitems.pro_weight END ) ))ELSE Sum(( tblsaleslineitems.qty *tblsaleslineitems.unit_price ) - ( ( Isnull(tblsaleslineitems.product_discount_amount, 0) * Isnull( tblsaleslineitems.qty, 0) ) + ( CASE WHEN ( Isnull( tblsaleslineitems.customerdiscount, 0) = 0 ) THEN Isnull ( tblsaleslineitems.mem_discount_amount, 0) ELSE Isnull(tblsaleslineitems.customerdiscount, 0) END * Isnull(tblsaleslineitems.qty, 0) ) + Isnull(tblsaleslineitems.product_mkt_discount, 0) - Isnull ( tblsaleslineitems.product_adj_discount, 0) )) END AS Sales FROM   tblsales INNER JOIN tblsaleslineitems ON tblsales.sale_id = tblsaleslineitems.sale_id AND tblsales.shop_id = tblsaleslineitems.shop_id INNER JOIN tbldefshopemployees ON tbldefshopemployees.shop_employee_id = tblsaleslineitems.employee_id WHERE tblsaleslineitems.employee_id = " + Conversions.ToString(ObjModalReceipt.SalespersonID) + " and tblsaleslineitems.shop_id = " + Conversions.ToString(ObjModalReceipt.MemberShopID) + " GROUP  BY tblsaleslineitems.employee_id, field_name, tblsales.showtagprice) tbl1 group by tbl1.employee_id  SELECT @sales - Isnull(Sum(amount), 0) AS Net_balance, @sales                          AS Sales, Isnull(Sum(amount), 0)          AS Paid FROM   tblsalespersonpayments WHERE  salesperson_id = " + Conversions.ToString(ObjModalReceipt.SalespersonID) + " AND shop_id = " + Conversions.ToString(ObjModalReceipt.MemberShopID) + " ";
			double result = default(double);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Net_balance"]))) ? Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["Net_balance"])) : 0.0);
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Sales"])))
						{
							ObjModalReceipt.SaleAmount = 0.0;
						}
						else
						{
							ObjModalReceipt.SaleAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["Sales"]));
						}
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Paid"])))
						{
							ObjModalReceipt.ReceiveAmount = 0.0;
						}
						else
						{
							ObjModalReceipt.ReceiveAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["Paid"]));
						}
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

	public DataTable GetAll(int SalespersonID, int ShopId = 0)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		try
		{
			string text2 = "SELECT   dbo.tblSalespersonPayments.pk_id AS [Salesperson Payment ID], dbo.tblSalespersonPayments.receipt_no AS [Salesperson Receipt No],  dbo.tblSalespersonPayments.transaction_date AS [Salesperson Receipt Date], CONVERT(Numeric(20, 0), ROUND(dbo.tblSalespersonPayments.amount, 0))   AS [Salesperson Receipt Amount], dbo.tblSalespersonPayments.bank_name AS [Bank Name], dbo.tblSalespersonPayments.cheque_no AS [Cheque No],   dbo.tblSalespersonPayments.payment_type_id AS [Payment Type_ID],ENGL_US AS [Payment Type],  dbo.tblSalespersonPayments.comments AS Comments,  dbo.tblDefShopEmployees.field_name AS [Salesperson Name],  dbo.tblSalespersonPayments.shop_id AS [Shop ID],  dbo.tblSalespersonPayments.salesperson_id AS [Salesperson ID],  tblDefShopEmployees.field_Code AS [Salesperson Code],  dbo.tblSalespersonPayments.CreditCard_ID as [Credit Card ID],dbo.tblDefCreditCards.field_name as [Credit Card],ISNULL  (tblSalespersonPayments.Cash_Amount,0) as CashAmount FROM  dbo.cboTableCollection INNER JOIN  dbo.tblSalespersonPayments ON dbo.cboTableCollection.cboID = dbo.tblSalespersonPayments.payment_type_id INNER JOIN  dbo.tblDefShopEmployees ON dbo.tblSalespersonPayments.salesperson_id = dbo.tblDefShopEmployees.shop_employee_id AND   dbo.tblSalespersonPayments.shop_id =  dbo.tblDefShopEmployees.shop_id INNER JOIN  dbo.tblDefShops ON dbo.tblDefShopEmployees.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefEmployeeType ON dbo.tblDefShopEmployees.employee_type_id = dbo.tblDefEmployeeType.employee_type_id LEFT OUTER JOIN  dbo.tblDefCreditCards ON dbo.tblSalespersonPayments.CreditCard_ID = dbo.tblDefCreditCards.credit_card_id WHERE  (dbo.tblSalespersonPayments.transaction_type = 'salespersonPayment')  AND (tblSalespersonPayments.salesperson_id = " + Conversions.ToString(SalespersonID) + ") and  CboTableName='tblPaymentType' ";
			if (ShopId > 0)
			{
				text2 = text2 + " and (tblSalespersonPayments.shop_id = " + Conversions.ToString(ShopId) + ")";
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

	public int funGetNewID(int ShopId, SqlTransaction objTrans = null)
	{
		try
		{
			string commandText = "SELECT   ISNULL(MAX(tblSalespersonPayments.pk_id),0)+1 AS ID  FROM tblSalespersonPayments WHERE (shop_id = " + Conversions.ToString(ShopId) + ")";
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

	private void MaintainShopAccountBalanceForEntityAccounts(ref SalespersonPaymentModel ObjSalespersonPayment, SqlTransaction Trans, string strTransactionEntity)
	{
		string text = "Update tblAccountShopBAB set   Accumulative_balance = Accumulative_balance + " + Conversions.ToString(Conversion.Val(ObjSalespersonPayment.Amount)) + "  where shop_id =" + Conversions.ToString(ObjSalespersonPayment.Shop.ShopID) + " and Account_id =" + Conversions.ToString(GetAccountID(strTransactionEntity)) + "";
		SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null);
		ObjSalespersonPayment.ActivityLog.SQLType = "Update";
		ObjSalespersonPayment.ActivityLog.TableName = "tblAccountShopBAB";
		ObjSalespersonPayment.ActivityLog.SQL = text;
		UtilityDAL.BuildSQLLog(ObjSalespersonPayment.ActivityLog, Trans);
	}

	private bool funSaveCustomerAndVendorAccounts(ref SalespersonPaymentModel ObjSalespersonPayment, DateTime Transdate, SqlTransaction Trans, string Transaction_comments = "", int Action = 1, string strTransactionEntity = "", int strTransactionMode = 1)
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
				MaintainShopAccountBalanceForEntityAccounts(ref ObjSalespersonPayment, Trans, strTransactionEntity);
				break;
			case 3:
				MaintainShopAccountBalanceForEntityAccounts(ref ObjSalespersonPayment, Trans, strTransactionEntity);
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
			if (strTransactionMode == 2)
			{
				commandText = ((ObjSalespersonPayment.PaymentTypeID != 4) ? ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  amount= " + Conversions.ToString(Math.Round(ObjSalespersonPayment.Amount, digits)) + ",  comments = N'" + Transaction_comments + "' ,transaction_time ='" + Strings.Format(ObjSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "', account_id='" + Conversions.ToString(num) + "',Transaction_Entity = '" + strTransactionEntity + "' where entity_id=" + Conversions.ToString(ObjSalespersonPayment.SalespersonPaymentID) + " and   credit_for = 'Salesperson Payment'   and shop_id =" + Conversions.ToString(ObjSalespersonPayment.Shop.ShopID) + "") : ("update tblAccountTransactions set  transaction_date= '" + Strings.Format(ObjSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  amount= " + Conversions.ToString(Math.Round(ObjSalespersonPayment.CashAmount, digits)) + ",  comments = N'" + Transaction_comments + "' ,transaction_time ='" + Strings.Format(ObjSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "', account_id='" + Conversions.ToString(num) + "',Transaction_Entity = '" + strTransactionEntity + "' where entity_id=" + Conversions.ToString(ObjSalespersonPayment.SalespersonPaymentID) + " and   credit_for = 'Salesperson Payment'   and shop_id =" + Conversions.ToString(ObjSalespersonPayment.Shop.ShopID) + ""));
				SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null);
				ObjSalespersonPayment.ActivityLog.SQLType = "Update";
				ObjSalespersonPayment.ActivityLog.TableName = "tblAccountTransactions";
				ObjSalespersonPayment.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(ObjSalespersonPayment.ActivityLog, Trans);
			}
			if (Action == 1)
			{
				int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", ObjSalespersonPayment.Shop.ShopID, Trans);
				commandText = ((ObjSalespersonPayment.PaymentTypeID != 4) ? ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjSalespersonPayment.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjSalespersonPayment.Amount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjSalespersonPayment.SalespersonPaymentID) + ",'" + Transaction_comments + "','Salesperson Payment','" + Strings.Format(ObjSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjSalespersonPayment.POSCode + "')") : ("insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(maxID) + " , " + Conversions.ToString(ObjSalespersonPayment.Shop.ShopID) + "," + Conversions.ToString(num) + ", '" + Strings.Format(ObjSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "'," + Conversions.ToString(Math.Round(ObjSalespersonPayment.CashAmount, digits)) + ",'" + strTransactionEntity + "'," + Conversions.ToString(ObjSalespersonPayment.SalespersonPaymentID) + ",'" + Transaction_comments + "','Salesperson Payment','" + Strings.Format(ObjSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt") + "' ,'" + ObjSalespersonPayment.POSCode + "')"));
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				ObjSalespersonPayment.ActivityLog.SQLType = "Insert";
				ObjSalespersonPayment.ActivityLog.TableName = "tblAccountTransactions";
				ObjSalespersonPayment.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(ObjSalespersonPayment.ActivityLog, Trans);
				if (Action == 1)
				{
					MaintainShopAccountBalanceForEntityAccounts(ref ObjSalespersonPayment, Trans, strTransactionEntity);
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

	public bool Add(SalespersonPaymentModel objSalespersonPayment)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		string text = "salespersonPayment";
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
		bool result = default(bool);
		try
		{
			objSalespersonPayment.SalespersonPaymentID = funGetNewID(objSalespersonPayment.Shop.ShopID);
			int maxID = new DALReports().GetMaxID("tblSalespersonPayments", "pk_id", objSalespersonPayment.Shop.ShopID, sqlTransaction);
			string text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSalespersonPayments (pk_id ,shop_id, salesperson_id, receipt_no,transaction_date, amount, bank_name, cheque_no, payment_type_id,transaction_type,comments,CreditCard_ID,Exchange_Rate,Cash_Amount)  values (" + Conversions.ToString(maxID), " , "), Conversions.ToString(objSalespersonPayment.Shop.ShopID)), ","), Conversions.ToString(objSalespersonPayment.SalespersonID)), ",N'"), objSalespersonPayment.ReceiptNO), "','"), Strings.Format(objSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), Conversions.ToString(objSalespersonPayment.Amount)), ",N'"), objSalespersonPayment.BankName), "',N'"), objSalespersonPayment.ChequeNo), "', "), Conversions.ToString(objSalespersonPayment.PaymentTypeID)), ",'"), text), "',N'"), objSalespersonPayment.Comments), "',"), Interaction.IIf(objSalespersonPayment.CreditCard.CreditCardID == 0, "NULL", objSalespersonPayment.CreditCard.CreditCardID)), ","), objSalespersonPayment.ExchanageRate), ","), objSalespersonPayment.CashAmount), ")"));
			string commandText = text2;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objSalespersonPayment.ActivityLog.SQLType = "INSERT";
			objSalespersonPayment.ActivityLog.TableName = "tblSalespersonPayments";
			objSalespersonPayment.ActivityLog.SQL = text2;
			UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
			objSalespersonPayment.ActivityLog.SQLType = "UPDATE";
			objSalespersonPayment.ActivityLog.TableName = "tblSalespersonPayments";
			objSalespersonPayment.ActivityLog.SQL = text2;
			UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
			string right = "SalespersonPayments";
			if (objSalespersonPayment.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objSalespersonPayment.ListOfTenderPaymentDetails)
				{
					text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( " + Conversions.ToString(objSalespersonPayment.Shop.ShopID), ", "), Conversions.ToString(objSalespersonPayment.SalespersonPaymentID)), ", "), Conversions.ToString(objSalespersonPayment.SalespersonID)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), ", "), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), right), "')  "));
					string commandText2 = text2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					objSalespersonPayment.ActivityLog.SQLType = "Insert";
					objSalespersonPayment.ActivityLog.TableName = "tblCashTenders";
					objSalespersonPayment.ActivityLog.SQL = text2;
					UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
				}
			}
			if (objSalespersonPayment.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objSalespersonPayment, serverDateTime, sqlTransaction, "Sales Payment via Credit Card from " + objSalespersonPayment.SalespersonName + "; Receipt No is " + objSalespersonPayment.ReceiptNO + "", 1, "Credit Card", 2))
				{
					goto IL_0676;
				}
				sqlTransaction.Rollback();
			}
			else if (objSalespersonPayment.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objSalespersonPayment, serverDateTime, sqlTransaction, "Sales Payment via Check from " + objSalespersonPayment.SalespersonName + "; Receipt No is " + objSalespersonPayment.ReceiptNO + "", 1, "Bank Cheque", 2))
				{
					goto IL_0676;
				}
				sqlTransaction.Rollback();
			}
			else if (objSalespersonPayment.PaymentTypeID == 4)
			{
				if (funSaveCustomerAndVendorAccounts(ref objSalespersonPayment, serverDateTime, sqlTransaction, "Sales Payment via Multi Payments from " + objSalespersonPayment.SalespersonName + "; Receipt No is " + objSalespersonPayment.ReceiptNO + "", 1, "Salesperson", 2))
				{
					goto IL_0676;
				}
				sqlTransaction.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objSalespersonPayment, serverDateTime, sqlTransaction, "Sales Payment via Cash from " + objSalespersonPayment.SalespersonName + "; Receipt No is " + objSalespersonPayment.ReceiptNO + "", 1, "Salesperson", 2))
				{
					goto IL_0676;
				}
				sqlTransaction.Rollback();
			}
			goto end_IL_0029;
			IL_0676:
			text2 = "update tblSalespersonPayments Set SyncDate = GetDate() where pk_id=" + Conversions.ToString(objSalespersonPayment.SalespersonPaymentID) + " AND shop_id=" + Conversions.ToString(objSalespersonPayment.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null);
			objSalespersonPayment.ActivityLog.SQLType = "UPDATE";
			objSalespersonPayment.ActivityLog.TableName = "tblSalespersonPayments";
			objSalespersonPayment.ActivityLog.SQL = text2;
			UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
			objSalespersonPayment.ActivityLog.FormAction = "Save";
			objSalespersonPayment.ActivityLog.LogRef = Conversions.ToString(objSalespersonPayment.SalespersonPaymentID);
			objSalespersonPayment.ActivityLog.RefType = "Salesperson Payment ID";
			UtilityDAL.BuildActivityLog(objSalespersonPayment.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			result = true;
			return result;
			end_IL_0029:;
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

	public bool IsValidateForUpdateDelete(SalespersonPaymentModel ObjSalespersonPayment, DateTime dtTrans, double ShopID, int MemberShopID)
	{
		string text = global::Utility.Utility.EnumTransactionType.CustReceipt.ToString();
		try
		{
			string commandText = "SELECT pk_id From tblSalespersonPayments Where (receipt_no= N'" + ObjSalespersonPayment.ReceiptNO + "')  and transaction_type='" + text + "'  and pk_id <> '" + Conversions.ToString(ObjSalespersonPayment.SalespersonPaymentID) + "' and shop_id = '" + Conversions.ToString(ShopID) + "' ";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Receipt No already exists against Salesperson");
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

	public bool IsValidateForSave(SalespersonPaymentModel ObjSalespersonPayment, double ShopID, int MemberShopID)
	{
		string text = "salespersonPayment";
		try
		{
			string commandText = "SELECT pk_id From tblSalespersonPayments Where (receipt_no= N'" + ObjSalespersonPayment.ReceiptNO + "')  and transaction_type='" + text + "' and pk_id <> '" + Conversions.ToString(ObjSalespersonPayment.SalespersonPaymentID) + "' and shop_id = '" + Conversions.ToString(ShopID) + "' ";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Receipt No already exists against Customer");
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

	public object GetMultiPaymentDetail(int emp_id, int transId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "SalespersonPayments";
			string selectCommandText = "Select tblDefCreditCards.credit_card_id [CreditCardId], tblDefCreditCards.field_name [Credit Card], ISNULL(CT.TenderAmount, 0) AS Amount,isNull(RefNo,'') [Ref No], tblDefCreditCards.CardType,CT.CardNo,CT.CardHolderName  FROM  tblDefCreditCards LEFT OUTER JOIN (select TenderId, TenderAmount, RefNo,CardNo,CardHolderName from tblCashTenders WHERE   (tblCashTenders.member_id = " + Conversions.ToString(emp_id) + " and tblCashTenders.TransId = " + Conversions.ToString(transId) + " AND (tblCashTenders.formName = '" + text + "'))) ct ON tblDefCreditCards.credit_card_id = CT.TenderID ";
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

	public bool Update(SalespersonPaymentModel objSalespersonPayment)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblSalespersonPayments set  salesperson_id = " + Conversions.ToString(objSalespersonPayment.SalespersonID), ", receipt_no= N'"), objSalespersonPayment.ReceiptNO), "',transaction_date = '"), Strings.Format(objSalespersonPayment.TransactionDate, "dd/MMM/yyyy hh:mm:ss tt")), "',  amount ="), Conversions.ToString(objSalespersonPayment.Amount)), ","), " bank_name = N'"), objSalespersonPayment.BankName), "', cheque_no = N'"), objSalespersonPayment.ChequeNo), "', payment_type_id = "), Conversions.ToString(objSalespersonPayment.PaymentTypeID)), ",comments = N'"), objSalespersonPayment.Comments), "',CreditCard_ID="), Interaction.IIf(objSalespersonPayment.CreditCard.CreditCardID == 0, "Null", objSalespersonPayment.CreditCard.CreditCardID)), ", Cash_Amount ="), objSalespersonPayment.CashAmount), ""), " where pk_id = "), objSalespersonPayment.SalespersonPaymentID), " and shop_id ="), objSalespersonPayment.Shop.ShopID), ""));
			objSalespersonPayment.ActivityLog.SQLType = "UPDATE";
			objSalespersonPayment.ActivityLog.TableName = "tblSalespersonPayments";
			objSalespersonPayment.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			string text2 = "SalespersonPayments";
			string empty = string.Empty;
			if (objSalespersonPayment.ListOfTenderPaymentDetails.Count != 0)
			{
				foreach (TenderPaymentDetails listOfTenderPaymentDetail in objSalespersonPayment.ListOfTenderPaymentDetails)
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("If Exists(Select * from tblCashTenders where TransId = " + Conversions.ToString(objSalespersonPayment.SalespersonPaymentID), " and member_id = "), Conversions.ToString(objSalespersonPayment.SalespersonID)), " and TenderId = "), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), " and formName ='"), text2), "') "), " update tblCashTenders  set ShopId = '"), Conversions.ToString(objSalespersonPayment.Shop.ShopID)), "', member_id = '"), Conversions.ToString(objSalespersonPayment.SalespersonID)), "', "), " TenderId = '"), Conversions.ToString(listOfTenderPaymentDetail.TenderId)), "', TenderAmount = '"), Conversions.ToString(listOfTenderPaymentDetail.TenderAmount)), "', RefNo = '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "', "), " CardNo = "), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), " "), " where TransId = "), objSalespersonPayment.SalespersonPaymentID), " and member_id = '"), objSalespersonPayment.SalespersonID), "' and TenderId = '"), listOfTenderPaymentDetail.TenderId), "' and formName = '"), text2), "' "), " else "), " INSERT INTO tblCashTenders (ShopId,TransId,member_id,TenderId,TenderAmount, RefNo,CardNo,CardHolderName,formName) VALUES ( "), " "), objSalespersonPayment.Shop.ShopID), ", "), objSalespersonPayment.SalespersonPaymentID), ", "), objSalespersonPayment.SalespersonID), ", "), listOfTenderPaymentDetail.TenderId), ", "), listOfTenderPaymentDetail.TenderAmount), " , '"), listOfTenderPaymentDetail.RefNo.Trim().Replace("'", "''")), "',"), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardNo), "Null", "'" + listOfTenderPaymentDetail.CardNo.Trim() + "'")), ","), Interaction.IIf(string.IsNullOrEmpty(listOfTenderPaymentDetail.CardHolderName), "Null", "'" + listOfTenderPaymentDetail.CardHolderName.Trim().Replace("'", "''") + "'")), ", '"), text2), "') "));
					string commandText = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					objSalespersonPayment.ActivityLog.SQLType = "UPDATE";
					objSalespersonPayment.ActivityLog.TableName = "tblCashTenders";
					objSalespersonPayment.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
				}
			}
			if (objSalespersonPayment.PaymentTypeID == 2)
			{
				if (funSaveCustomerAndVendorAccounts(ref objSalespersonPayment, serverDateTime, sqlTransaction, "Sales Payment via Credit Card from " + objSalespersonPayment.ReceiptNO + "", 2, "Credit Card", 2))
				{
					goto IL_0713;
				}
				sqlTransaction.Rollback();
			}
			else if (objSalespersonPayment.PaymentTypeID == 3)
			{
				if (funSaveCustomerAndVendorAccounts(ref objSalespersonPayment, serverDateTime, sqlTransaction, "Sales Payment via Check from " + objSalespersonPayment.ReceiptNO + "", 2, "Bank Cheque", 2))
				{
					goto IL_0713;
				}
				sqlTransaction.Rollback();
			}
			else if (objSalespersonPayment.PaymentTypeID == 4)
			{
				if (funSaveCustomerAndVendorAccounts(ref objSalespersonPayment, serverDateTime, sqlTransaction, "Sales Payment via Multi Payments from " + objSalespersonPayment.ReceiptNO + "", 2, "Customer", 2))
				{
					goto IL_0713;
				}
				sqlTransaction.Rollback();
			}
			else
			{
				if (funSaveCustomerAndVendorAccounts(ref objSalespersonPayment, serverDateTime, sqlTransaction, "Sales Payment via Cash from " + objSalespersonPayment.ReceiptNO + "", 2, "Customer", 2))
				{
					goto IL_0713;
				}
				sqlTransaction.Rollback();
			}
			goto end_IL_001c;
			IL_0713:
			objSalespersonPayment.ActivityLog.FormAction = "Update";
			objSalespersonPayment.ActivityLog.LogRef = Conversions.ToString(objSalespersonPayment.SalespersonPaymentID);
			objSalespersonPayment.ActivityLog.RefType = "Salesperson Payment ID";
			UtilityDAL.BuildActivityLog(objSalespersonPayment.ActivityLog, sqlTransaction);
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

	public bool Deleted(SalespersonPaymentModel objSalespersonPayment, SqlTransaction transaction = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			string text = "Delete from  tblAccountTransactions   where entity_id=" + Conversions.ToString(objSalespersonPayment.SalespersonPaymentID) + " and   credit_for = 'Salesperson Payment'   and shop_id =" + Conversions.ToString(objSalespersonPayment.Shop.ShopID) + "";
			if (transaction == null)
			{
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			}
			else
			{
				SQLHelper.ExecuteScaler(transaction, CommandType.Text, text, null);
			}
			objSalespersonPayment.ActivityLog.SQLType = "DELETE";
			objSalespersonPayment.ActivityLog.TableName = "tblAccountTransactions";
			objSalespersonPayment.ActivityLog.SQL = text;
			if (transaction == null)
			{
				UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
			}
			else
			{
				UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, transaction);
			}
			text = "Delete from tblSalespersonPayments  where (pk_id  = " + Conversions.ToString(objSalespersonPayment.SalespersonPaymentID) + ") and (shop_id =" + Conversions.ToString(objSalespersonPayment.Shop.ShopID) + ")";
			if (transaction == null)
			{
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			}
			else
			{
				SQLHelper.ExecuteScaler(transaction, CommandType.Text, text, null);
			}
			objSalespersonPayment.ActivityLog.SQLType = "DELETE";
			objSalespersonPayment.ActivityLog.TableName = "tblSalespersonPayments";
			objSalespersonPayment.ActivityLog.SQL = text;
			if (transaction == null)
			{
				UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
			}
			else
			{
				UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, transaction);
			}
			objSalespersonPayment.ActivityLog.FormAction = "DELETE";
			objSalespersonPayment.ActivityLog.LogRef = Conversions.ToString(objSalespersonPayment.SalespersonID);
			objSalespersonPayment.ActivityLog.RefType = "Salesperson Payment ID";
			if (transaction == null)
			{
				UtilityDAL.BuildActivityLog(objSalespersonPayment.ActivityLog, sqlTransaction);
			}
			else
			{
				UtilityDAL.BuildActivityLog(objSalespersonPayment.ActivityLog, transaction);
			}
			string empty = string.Empty;
			string text2 = "SalespersonPayments";
			if (objSalespersonPayment.ListOfTenderPaymentDetails.Count != 0)
			{
				empty = "Delete from tblCashTenders  where TransId = " + Conversions.ToString(objSalespersonPayment.SalespersonPaymentID) + " and member_id = '" + Conversions.ToString(objSalespersonPayment.SalespersonID) + "' and formName = '" + text2 + "' ";
				if (transaction == null)
				{
					string commandText = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				}
				else
				{
					string commandText2 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(transaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				objSalespersonPayment.ActivityLog.SQLType = "DELETE";
				objSalespersonPayment.ActivityLog.TableName = "tblCashTenders";
				objSalespersonPayment.ActivityLog.SQL = empty;
				if (transaction == null)
				{
					UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, sqlTransaction);
				}
				else
				{
					UtilityDAL.BuildSQLLog(objSalespersonPayment.ActivityLog, transaction);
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

	public DataTable GetAllSalesperson(int ShopId = -1)
	{
		try
		{
			string selectCommandText = ((ShopId != -1) ? (" select tblDefShopEmployees.shop_employee_id AS [Shop Employee ID],tblDefShopEmployees.field_name AS [Shop Employee Name] from tblDefShopEmployees where IsSalesperson='1' and isnull(end_date,getdate()+1)>=getdate()  and shop_id ='" + Conversions.ToString(ShopId) + "' ORDER BY [Shop Employee Name] ") : " select tblDefShopEmployees.shop_employee_id AS [Shop Employee ID],tblDefShopEmployees.field_name AS [Shop Employee Name] from tblDefShopEmployees where IsSalesperson='1' and isnull(end_date,getdate()+1)>=getdate()  ORDER BY [Shop Employee Name] ");
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString());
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
