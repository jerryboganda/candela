using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class DailyShopPositionReport
{
	[DebuggerNonUserCode]
	public DailyShopPositionReport()
	{
	}

	public DataTable GetRecords(DateTime strStartDate, string strShopIDs)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DataTable result = default(DataTable);
		try
		{
			string text = "";
			text = " SELECT TOP 100 PERCENT '[  ' + dbo.tblDefShops.shop_code + ' ] ' + dbo.tblDefShops.shop_name AS Shop, ISNULL(LC.closing_balance, 0) + ISNULL(B.Amount, 0) AS LC, ISNULL(S.SalesAmount, 0) AS SalesAmount, ISNULL(CustOrder.Cash, 0) AS Cash, ISNULL(S.ReturnAmount, 0)  AS ReturnAmount, ISNULL(ABS(S.NetDisc), 0) AS NetDisc, ISNULL(CustOrder.Cash, 0) + ISNULL(S.SalesAmount, 0) - ISNULL(S.ReturnAmount, 0)  - ISNULL(ABS(S.NetDisc), 0) + ISNULL(LC.closing_balance, 0) + ISNULL(B.Amount, 0) AS Total, ISNULL(Abs(Expense.Expense), 0) AS Expense, ISNULL(Abs(Deposit.Deposits), 0) AS Deposit, ISNULL(abs(Transfer.Transfer), 0) AS Transfer , isnull(abs(Customer_receipt.customerReceipt),0) as customerReceipt , ";
			text = ((Conversions.ToDouble(value) != 1.0) ? (text + "0.0 as vendorPayments") : (text + "(select ISNULL(SUM(tblSupplierAccounts.amount), 0) from tblSupplierAccounts WHERE     (tblSupplierAccounts.transaction_type = 'Payment') AND CONVERT(varchar(10), tblSupplierAccounts.tranaction_date, 102) = CONVERT(Datetime, '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "', 102) ) as vendorPayments "));
			text = text + " FROM dbo.tblDefShops LEFT OUTER JOIN  (SELECT tblSales.shop_id, SUM(CASE WHEN tblsaleslineitems.qty > 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.unit_price) END)  AS SalesAmount, Isnull(SUM(CASE WHEN tblsaleslineitems.qty < 0 THEN ABS(tblsaleslineitems.qty * tblsaleslineitems.unit_price) END), 0) AS ReturnAmount, SUM(IsNull(tblSalesLineItems.product_discount_amount, 0) * IsNull(tblSalesLineItems.Qty, 0))  + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) + SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS NetDisc,  SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)  * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))   + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) AS TotalValue  FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id INNER JOIN  tblDefShops ON tblSales.shop_id = tblDefShops.shop_id WHERE (tblSales.shop_id IN (" + strShopIDs + ")) AND  ((tblSales.credit_card_id is Null) AND ((tblSales.isCreditSale =0 )OR (tblSales.isCreditSale Is Null )) and (tblSales.isMixSale  =0 or tblSales.isMixSale is null)) AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) = '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "')  GROUP BY tblSales.shop_id) S ON dbo.tblDefShops.shop_id = S.shop_id LEFT OUTER JOIN  (SELECT shop_id, ISNULL(SUM(CASE WHEN isnull(Credit_Card_id_forAdvance,0)= 0 THEN (advance_received) END), 0) + ISNULL(SUM(CASE WHEN isnull(Credit_Card_id_forBalance,0) =0 THEN (balance_Amount) END), 0) AS Cash  FROM tblShopOrderAlteration WHERE (shop_id IN (" + strShopIDs + ")) AND (LEFT(CONVERT(varchar, order_date, 120), 10) = '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "')  GROUP BY shop_id) CustOrder ON dbo.tblDefShops.shop_id = CustOrder.shop_id LEFT OUTER JOIN (SELECT tblDefShops.shop_id, SUM(dbo.tblAccountTransactions.amount) AS Deposits  FROM dbo.tblAccountTransactions INNER JOIN dbo.tblDefShops ON dbo.tblAccountTransactions.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefAccountHeads ON dbo.tblAccountTransactions.account_id = dbo.tblDefAccountHeads.account_id WHERE (dbo.tblDefAccountHeads.field_name = 'Bank Account') AND (dbo.tblAccountTransactions.amount < 0) AND  (tblDefShops.shop_id IN (" + strShopIDs + ")) AND (LEFT(CONVERT(varchar,tblaccounttransactions.transaction_date, 120), 10) = '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "') GROUP BY tblDefShops.shop_id) Deposit ON dbo.tblDefShops.shop_id = Deposit.shop_id LEFT OUTER JOIN (SELECT tblDefShops.shop_id, SUM(dbo.tblAccountTransactions.amount) AS Transfer  FROM dbo.tblAccountTransactions INNER JOIN dbo.tblDefShops ON dbo.tblAccountTransactions.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.tblDefAccountHeads ON dbo.tblAccountTransactions.account_id = dbo.tblDefAccountHeads.account_id WHERE (dbo.tblDefAccountHeads.field_name = 'Head Office') AND (dbo.tblAccountTransactions.amount < 0) AND (tblDefShops.shop_id IN (" + strShopIDs + ")) AND (LEFT(CONVERT(varchar,tblaccounttransactions.transaction_date, 120), 10) = '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "')  GROUP BY tblDefShops.shop_id) Transfer ON dbo.tblDefShops.shop_id = Transfer.shop_id LEFT OUTER JOIN (SELECT tblDefShops.shop_id, SUM(dbo.tblAccountTransactions.amount) AS Expense FROM  dbo.tblAccountTransactions INNER JOIN  dbo.tblDefShops ON dbo.tblAccountTransactions.shop_id = dbo.tblDefShops.shop_id INNER JOIN dbo.tblDefAccountHeads ON dbo.tblAccountTransactions.account_id = dbo.tblDefAccountHeads.account_id  WHERE (dbo.tblDefAccountHeads.account_type = 'Expense') AND (dbo.tblAccountTransactions.amount < 0) AND (tblDefShops.shop_id IN (" + strShopIDs + ")) AND (LEFT(CONVERT(varchar,tblaccounttransactions.transaction_date, 120), 10) = '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "') GROUP BY tblDefShops.shop_id) Expense ON dbo.tblDefShops.shop_id = Expense.shop_id LEFT OUTER JOIN (SELECT shop_id, closing_balance AS closing_balance FROM tblDefShopOpenBalance   WHERE (dated = (SELECT MAX(c.dated) FROM tblDefShopOpenBalance C WHERE (C.shop_id = tblDefShopOpenBalance.shop_id) AND C.dated < '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "' GROUP BY C.shop_id)) AND (tblDefShopOpenBalance.shop_id IN (" + strShopIDs + "))) LC ON dbo.tblDefShops.shop_id = LC.shop_id LEFT OUTER JOIN (SELECT tblAccountTransactions.shop_id, SUM(amount) AS Amount  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE (transaction_date > (SELECT MAX(dated)  FROM tblDefShopOpenBalance WHERE (tblDefShopOpenBalance.shop_id = tblAccountTransactions.shop_id) AND dated < '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "' GROUP BY tblDefShopOpenBalance.shop_id)) AND (tblAccountTransactions.shop_id IN (" + strShopIDs + ")) AND (transaction_date < '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "') AND (tblDefAccountHeads.field_name NOT IN ('Credit Card')) AND  tblAccountTransactions.isCreditSales Is NULL GROUP BY shop_id) B ON dbo.tblDefShops.shop_id = B.shop_id Left Outer Join (select shop_id,sum(isnull(amount,0)) as customerReceipt from tblMemberReceipts WHERE     CONVERT(varchar(10), transaction_date, 102) = CONVERT(Datetime, '" + Strings.Format(strStartDate, "yyyy-MM-dd") + "', 102) AND transaction_type='CustReceipt' group by Shop_id) as Customer_receipt on Customer_receipt.shop_id=tblDefShops.shop_id WHERE (dbo.tblDefShops.shop_id IN (" + strShopIDs + ")) ORDER BY '[  ' + dbo.tblDefShops.shop_code + ' ] ' + dbo.tblDefShops.shop_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			result = dataTable;
			return result;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
			sqlConnection.Close();
			sqlConnection = null;
			sqlTransaction = null;
		}
		return result;
	}
}
