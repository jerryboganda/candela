using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class ShopBankDepositReport
{
	[DebuggerNonUserCode]
	public ShopBankDepositReport()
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
			text = "select * from dbo.sysobjects where id = object_id(N'dbo.vwGrnDateWiseReport') and OBJECTPROPERTY(id, N'IsView') = 1";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCategoryList.ToString());
			sqlDataAdapter.Fill(dataTable);
			long RecrodAffected;
			bool flag;
			if (dataTable.Rows.Count > 0)
			{
				text = " drop view [dbo].[vwGrnDateWiseReport] ";
				SqlTransaction trans = sqlTransaction;
				string commandText = text;
				RecrodAffected = 0L;
				flag = SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			text = " SELECT tblDefShops.shop_name, tblAccountTransactions.transaction_date, tblAccountTransactions.comments, sum(tblAccountTransactions.amount)  AS Amount FROM tblAccountTransactions INNER JOIN tblDefShops ON tblAccountTransactions.shop_id = tblDefShops.shop_id INNER JOIN  tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  WHERE (tblDefAccountHeads.field_name = 'Bank Account') AND (tblDefShops.shop_id IN (" + strShopIDs + "))  ";
			if (chkRange == -1)
			{
				text = text + " AND  (tblAccountTransactions.transaction_date BETWEEN '" + Strings.Format(strStartDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(strEndDate, "yyyy-MM-dd") + " 23:59:59') ";
			}
			text += " GROUP BY tblDefShops.shop_name, tblAccountTransactions.transaction_date, tblAccountTransactions.comments ";
			text = "CREATE VIEW vwGrnDateWiseReport As \r\n" + text;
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
