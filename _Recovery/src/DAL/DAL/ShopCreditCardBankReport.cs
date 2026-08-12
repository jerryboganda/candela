using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class ShopCreditCardBankReport
{
	[DebuggerNonUserCode]
	public ShopCreditCardBankReport()
	{
	}

	public DataTable GetRecords(DateTime strStartDate, DateTime strEndDate, string strShopIDs, int chkRange)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			text = "select * from dbo.sysobjects where id = object_id(N'dbo.vwCCBanks') and OBJECTPROPERTY(id, N'IsView') = 1";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
			sqlDataAdapter.Fill(dataTable);
			long RecrodAffected;
			bool flag;
			if (dataTable.Rows.Count > 0)
			{
				text = " drop view [dbo].[vwCCBanks] ";
				SqlTransaction trans = sqlTransaction;
				string commandText = text;
				RecrodAffected = 0L;
				flag = SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			text = " SELECT TOP 100 PERCENT CONVERT(datetime, LEFT(dbo.tblSales.sale_date, 11), 104) AS [Date],Sum(dbo.tblsalescashtenders.tenderamount) AS Amt,tblSales.shop_id,tblDefShops.shop_name,  dbo.tblDefCreditCards.field_name FROM dbo.tblSales INNER JOIN dbo.tblsalescashtenders ON dbo.tblsales.sale_id = dbo.tblsalescashtenders.saleid AND dbo.tblsales.shop_id = dbo.tblsalescashtenders.shopid   INNER JOIN dbo.tbldefcreditcards ON dbo.tblsalescashtenders.tenderid = dbo.tbldefcreditcards.credit_card_id INNER JOIN tbldefshops ON tbldefshops.shop_id = tblsales.shop_id WHERE dbo.tblSales.shop_id IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + "  AND (tblSales.sale_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text = text + " GROUP BY CONVERT(datetime, LEFT(dbo.tblSales.sale_date, 11), 104), dbo.tblDefCreditCards.field_name,tblSales.shop_id,tblDefShops.shop_name  UNION ALL  SELECT CONVERT(datetime, LEFT(tblAccountTransactions.transaction_date, 11), 104) AS [Date], SUM(tblShopOrderAlteration.advance_received) AS Amount,tblAccountTransactions.shop_id,tblDefShops.shop_name,  tblDefCreditCards.field_name FROM tblShopOrderAlteration INNER JOIN tblAccountTransactions ON tblShopOrderAlteration.shop_id = tblAccountTransactions.shop_id AND  tblShopOrderAlteration.order_altration_id = tblAccountTransactions.customer_order_id INNER JOIN tblDefCreditCards ON tblShopOrderAlteration.Credit_Card_id_forAdvance = tblDefCreditCards.credit_card_id  inner join tblDefShops ON tblDefShops.shop_id = tblAccountTransactions.shop_id  WHERE tblShopOrderAlteration.shop_id IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + " AND (tblAccountTransactions.transaction_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text = text + " GROUP BY CONVERT(datetime, LEFT(tblAccountTransactions.transaction_date, 11), 104), tblDefCreditCards.field_name,tblAccountTransactions.shop_id,tblDefShops.shop_name  UNION ALL  SELECT CONVERT(datetime, LEFT(tblAccountTransactions.transaction_date, 11), 104) AS [Date], Sum(tblMemberReceipts.amount) As Amount, tblAccountTransactions.shop_id,tblDefShops.shop_name,   tblDefCreditCards.field_name  FROM tblAccountTransactions INNER JOIN  tblMemberReceipts ON tblAccountTransactions.shop_id = tblMemberReceipts.shop_id AND  tblAccountTransactions.Entity_id = tblMemberReceipts.member_receipt_id INNER JOIN  tblDefCreditCards ON tblMemberReceipts.CreditCard_ID = tblDefCreditCards.credit_card_id inner join tblDefShops ON tblDefShops.shop_id = tblAccountTransactions.shop_id  WHERE tblaccounttransactions.transaction_entity='Customer' and tblAccountTransactions.shop_id IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + " AND (tblAccountTransactions.transaction_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text += " GROUP BY CONVERT(datetime, LEFT(tblAccountTransactions.transaction_date, 11), 104), tblDefCreditCards.field_name,tblAccountTransactions.shop_id,tblDefShops.shop_name ";
			text = "CREATE VIEW vwCCBanks As \r\n" + text;
			SqlTransaction trans2 = sqlTransaction;
			string commandText2 = text;
			RecrodAffected = 0L;
			flag = SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
			sqlTransaction.Commit();
			dataTable = null;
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
		DataTable result = default(DataTable);
		return result;
	}

	public DataTable GetAllRecords(DateTime strStartDate, DateTime strEndDate, string strShopIDs, int chkRange)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			text = "select * from dbo.sysobjects where id = object_id(N'dbo.vwCCBanksA') and OBJECTPROPERTY(id, N'IsView') = 1";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
			sqlDataAdapter.Fill(dataTable);
			long RecrodAffected;
			bool flag;
			if (dataTable.Rows.Count > 0)
			{
				text = " drop view [dbo].[vwCCBanksA] ";
				SqlTransaction trans = sqlTransaction;
				string commandText = text;
				RecrodAffected = 0L;
				flag = SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			text = " SELECT TOP 100 PERCENT CONVERT(datetime, LEFT(dbo.tblSales.sale_date, 11), 104) AS [Date], SUM(dbo.tblSalesCashTenders.TenderAmount) AS Amt,  dbo.tblDefCreditCards.field_name, 0 As SortOrder FROM dbo.tblSales INNER JOIN  dbo.tblSalesCashTenders ON dbo.tblSales.sale_id=dbo.tblSalesCashTenders.SaleID AND  dbo.tblSales.shop_id=dbo.tblSalesCashTenders.ShopID INNER JOIN  dbo.tblDefCreditCards ON dbo.tblSalesCashTenders.TenderID = dbo.tblDefCreditCards.credit_card_id  WHERE dbo.tblSales.shop_id IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + "  AND (tblSales.sale_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text = text + " GROUP BY CONVERT(datetime, LEFT(dbo.tblSales.sale_date, 11), 104), dbo.tblDefCreditCards.field_name  UNION ALL  SELECT CONVERT(datetime, LEFT(tblAccountTransactions.transaction_date, 11), 104) AS [Date], SUM(tblShopOrderAlteration.advance_received) AS Amount,  tblDefCreditCards.field_name, 1 As SortOrder FROM tblShopOrderAlteration INNER JOIN tblAccountTransactions ON tblShopOrderAlteration.shop_id = tblAccountTransactions.shop_id AND  tblShopOrderAlteration.order_altration_id = tblAccountTransactions.customer_order_id INNER JOIN tblDefCreditCards ON tblShopOrderAlteration.Credit_Card_id_forAdvance = tblDefCreditCards.credit_card_id  WHERE tblShopOrderAlteration.shop_id IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + " AND (tblAccountTransactions.transaction_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text = text + " GROUP BY CONVERT(datetime, LEFT(tblAccountTransactions.transaction_date, 11), 104), tblDefCreditCards.field_name  UNION ALL  SELECT  CONVERT(datetime, LEFT(tblMemberReceipts.transaction_date, 11), 104) AS [Date], Sum(tblMemberReceipts.amount) As Amount,   tblDefCreditCards.field_name, 0 As SortOrder  FROM tblMemberReceipts INNER JOIN  tblDefCreditCards ON tblMemberReceipts.CreditCard_ID = tblDefCreditCards.credit_card_id  WHERE tblMemberReceipts.shop_id IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + " AND (tblMemberReceipts.transaction_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text += " GROUP BY CONVERT(datetime, LEFT(tblMemberReceipts.transaction_date, 11), 104), tblDefCreditCards.field_name ";
			text += " UNION ALL ";
			text = text + "  SELECT  CONVERT(datetime, LEFT(tblMemberReceipts.transaction_date, 11), 104) AS [Date], Sum(tblMemberReceipts.amount) As Amt,   'Cash' As field_name , 3 As SortOrder  FROM tblMemberReceipts   WHERE   tblMemberReceipts.CreditCard_ID is null AND tblMemberReceipts.shop_id  IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + "  AND (tblMemberReceipts.transaction_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text += " GROUP BY  CONVERT(datetime, LEFT(tblMemberReceipts.transaction_date, 11), 104)  ";
			text += " UNION ALL ";
			text = text + " SELECT TOP 100 PERCENT CONVERT(datetime, LEFT(dbo.tblSales.sale_date, 11), 104) AS [Date], SUM(dbo.tblSales.cash_amt) AS Amt,  'Cash' As field_name, 3 As SortOrder FROM dbo.tblSales  WHERE   dbo.tblsales.cash_amt <> 0 AND dbo.tblSales.shop_id IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + "  AND (tblSales.sale_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text += " GROUP BY CONVERT(datetime, LEFT(dbo.tblSales.sale_date, 11), 104) ";
			text += " UNION ALL ";
			text = text + " SELECT TOP 100 PERCENT CONVERT(datetime, LEFT(dbo.tblSales.sale_date, 11), 104) AS [Date], SUM(dbo.tblSales.CreditAmount) AS Amt,  'Credit' As field_name, 4 As SortOrder FROM dbo.tblSales  WHERE dbo.tblSales.CreditAmount <> 0  AND dbo.tblSales.shop_id IN (" + strShopIDs + ") ";
			if (chkRange == -1)
			{
				text = text + "  AND (tblSales.sale_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text += " GROUP BY CONVERT(datetime, LEFT(dbo.tblSales.sale_date, 11), 104) ";
			text = "CREATE VIEW vwCCBanksA As \r\n" + text;
			SqlTransaction trans2 = sqlTransaction;
			string commandText2 = text;
			RecrodAffected = 0L;
			flag = SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
			sqlTransaction.Commit();
			dataTable = null;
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
		DataTable result = default(DataTable);
		return result;
	}
}
