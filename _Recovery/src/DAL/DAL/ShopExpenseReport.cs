using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class ShopExpenseReport
{
	[DebuggerNonUserCode]
	public ShopExpenseReport()
	{
	}

	public DataTable GetExpense(string HideExternalAcc = "")
	{
		try
		{
			string text = " SELECT field_name AS Name, account_id  FROM tblDefAccountHeads WHERE (account_type = 'Expense') ";
			if (Operators.CompareString(HideExternalAcc, "", TextCompare: true) != 0)
			{
				text += " and field_name  not in ('Cash Sales','Membership Cash','Vendor Purchase','Vendor Consignment', 'Customer', 'Customer Order', 'Customer Claims', 'Bank Cheque', 'Gift Card') ";
			}
			text += " order by sort_order,field_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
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

	public DataTable GetIncomeAccounts(string HideExternalAcc = "")
	{
		try
		{
			string text = " SELECT field_name AS Name, account_id  FROM tblDefAccountHeads WHERE (account_type = 'Income') ";
			if (Operators.CompareString(HideExternalAcc, "", TextCompare: true) != 0)
			{
				text += " and field_name  not in ('Cash Sales','Membership Cash','Vendor Purchase','Vendor Consignment', 'Customer', 'Customer Order', 'Customer Claims', 'Bank Cheque', 'Gift Card') ";
			}
			text += " order by sort_order,field_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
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

	public DataTable GetGeneralAccounts(string HideExternalAcc = "")
	{
		try
		{
			string text = " SELECT field_name AS Name, account_id  FROM tblDefAccountHeads WHERE (account_type = 'General')  ";
			if (Operators.CompareString(HideExternalAcc, "", TextCompare: true) != 0)
			{
				text += " and field_name  not in ('Cash Sales','Membership Cash','Vendor Purchase','Vendor Consignment', 'Customer', 'Customer Order', 'Customer Claims', 'Bank Cheque', 'Gift Card') ";
			}
			text += " order by sort_order,field_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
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

	public DataTable GetAllAccounts(string HideExternalAcc = "")
	{
		try
		{
			string text = " SELECT field_name AS Name, account_id  FROM tblDefAccountHeads  ";
			if (Operators.CompareString(HideExternalAcc, "", TextCompare: true) != 0)
			{
				text += " where field_name  not in ('Cash Sales','Membership Cash','Vendor Purchase','Vendor Consignment', 'Customer', 'Customer Order', 'Customer Claims', 'Bank Cheque', 'Gift Card') ";
			}
			text += " order by sort_order,field_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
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

	public DataTable GetRecords(DateTime strStartDate, DateTime strEndDate, string strShopIDs, string strAccountIDs, string strMode, string AccountType = "Expense")
	{
		try
		{
			string text = "";
			if (Operators.CompareString(strMode, "Detail", TextCompare: true) == 0)
			{
				text = " SELECT tblDefShops.shop_name, '[ ' + tblDefAccountHeads.field_code + ' ]  ' + tblDefAccountHeads.field_name AS Name, DATEADD(D, 0, DATEDIFF(D, 0, tblAccountTransactions.transaction_date))  Date,  SUM((tblAccountTransactions.amount)) AS Amount, tblAccountTransactions.comments FROM tblAccountTransactions INNER JOIN  tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  INNER JOIN tblDefShops ON tblaccounttransactions.shop_id = tblDefShops.shop_id  WHERE (tblAccountTransactions.shop_id IN (" + strShopIDs + ")) AND (tblDefAccountHeads.account_type in (" + AccountType + ")) AND  (tblAccountTransactions.transaction_date between '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') AND  (tblAccountTransactions.account_id IN (" + strAccountIDs + "))  and tblDefAccountHeads.field_name not in ('Cash Sales','Membership Cash','Vendor Purchase','Vendor Consignment', 'Customer', 'Customer Order', 'Customer Claims', 'Bank Cheque', 'Gift Card')   GROUP BY tblDefShops.shop_name, '[ ' + tblDefAccountHeads.field_code + ' ]  ' + tblDefAccountHeads.field_name, DATEADD(D, 0, DATEDIFF(D, 0, tblAccountTransactions.transaction_date)),  tblAccountTransactions.comments ";
				text += " Order by DATEADD(D, 0, DATEDIFF(D, 0, tblAccountTransactions.transaction_date))";
			}
			else
			{
				text = " SELECT tblDefShops.shop_name, '[ ' + tblDefAccountHeads.field_code + ' ]  ' + tblDefAccountHeads.field_name AS Name, SUM(0) AS Date, SUM((tblAccountTransactions.amount))  AS Amount, SUM(0) AS comments FROM tblAccountTransactions INNER JOIN  tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  INNER JOIN tblDefShops ON tblaccounttransactions.shop_id = tblDefShops.shop_id  WHERE (tblAccountTransactions.shop_id IN (" + strShopIDs + ")) AND (tblDefAccountHeads.account_type in (" + AccountType + ")) AND  (tblAccountTransactions.transaction_date between '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND  '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') AND  (tblAccountTransactions.account_id IN (" + strAccountIDs + ")) and tblDefAccountHeads.field_name not in ('Cash Sales','Membership Cash','Vendor Purchase','Vendor Consignment', 'Customer', 'Customer Order', 'Customer Claims', 'Bank Cheque', 'Gift Card')   GROUP BY tblDefShops.shop_name, '[ ' + tblDefAccountHeads.field_code + ' ]  ' + tblDefAccountHeads.field_name ";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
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
