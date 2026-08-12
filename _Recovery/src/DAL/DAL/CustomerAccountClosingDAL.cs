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
public class CustomerAccountClosingDAL
{
	[DebuggerNonUserCode]
	public CustomerAccountClosingDAL()
	{
	}

	public bool Add(CustomerAccountClosing objCAC)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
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
				text = "INSERT INTO [tblMemberClosing]([member_id] ,[shop_id],[closing_date],[closing_balance],[comments],[transcation_time])  VALUES ( " + Conversions.ToString(objCAC.Customer.MemberID) + ", " + Conversions.ToString(objCAC.Shop.ShopID) + ", @ClosingDate , " + Conversions.ToString(objCAC.ClosingBalance) + ", N'" + objCAC.Comments.Trim().Replace("'", "''") + "', GETDATE())  Select Ident_Current ('tblMemberClosing')";
				objCAC.MemberClosingID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, new SqlParameter[1] { SQLHelper.CreateParameter("@ClosingDate", SqlDbType.DateTime, objCAC.ClosingDate) })));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblMemberClosing", "member_closing_id", objCAC.Shop.ShopID, sqlTransaction);
				text = "INSERT INTO [tblMemberClosing](member_closing_id, [member_id] ,[shop_id],[closing_date],[closing_balance],[comments],[transcation_time], Exchange_Rate)  VALUES (" + Conversions.ToString(maxID) + " ,  " + Conversions.ToString(objCAC.Customer.MemberID) + ", " + Conversions.ToString(objCAC.Shop.ShopID) + ",'" + objCAC.ClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  , " + Conversions.ToString(objCAC.ClosingBalance) + ", N'" + objCAC.Comments.Trim().Replace("'", "''") + "', GETDATE(), " + Conversions.ToString(objCAC.ExchanageRate) + ") ";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objCAC.ActivityLog.SQLType = "INSERT";
			objCAC.ActivityLog.TableName = "tblMemberClosing";
			objCAC.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objCAC.ActivityLog, sqlTransaction);
			objCAC.ActivityLog.FormAction = "Save";
			objCAC.ActivityLog.RefType = "Member Closing ID";
			objCAC.ActivityLog.LogRef = Conversions.ToString(objCAC.MemberClosingID);
			UtilityDAL.BuildActivityLog(objCAC.ActivityLog, sqlTransaction);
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
		}
	}

	public bool Update(CustomerAccountClosing objCAC)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblMemberClosing SET  [member_id] = " + objCAC.Customer.MemberID + ", [shop_id] = " + objCAC.Shop.ShopID + " ,  [closing_date] = @ClosingDate,   [closing_balance] = " + Conversions.ToString(objCAC.ClosingBalance) + ",   comments = N'" + objCAC.Comments.Trim().Replace("'", "''") + "'   WHERE member_closing_id = " + Conversions.ToString(objCAC.MemberClosingID);
			SqlParameter[] commandParameters = new SqlParameter[1] { SQLHelper.CreateParameter("@ClosingDate", SqlDbType.DateTime, objCAC.ClosingDate.Date) };
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, commandParameters, ref RecrodAffected));
			objCAC.ActivityLog.SQLType = "UPDATE";
			objCAC.ActivityLog.TableName = "tblMemberClosing";
			objCAC.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objCAC.ActivityLog, sqlTransaction);
			objCAC.ActivityLog.FormAction = "Update";
			objCAC.ActivityLog.RefType = "Member Closing ID";
			objCAC.ActivityLog.LogRef = Conversions.ToString(objCAC.MemberClosingID);
			UtilityDAL.BuildActivityLog(objCAC.ActivityLog, sqlTransaction);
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

	public bool Deleted(CustomerAccountClosing objCAC)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "SELECT     MAX(member_closing_id) AS AccountID  FROM         tblMemberClosing WHERE     (member_id = '" + Conversions.ToString(objCAC.Customer.MemberID) + "' and shop_id =" + Conversions.ToString(objCAC.Shop.ShopID) + "   )";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
			commandText = "DELETE FROM tblMemberClosing  WHERE     (member_closing_id = '" + Conversions.ToString(num) + "')";
			string commandText2 = commandText;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			objCAC.ActivityLog.SQLType = "DELETE";
			objCAC.ActivityLog.TableName = "tblMemberClosing";
			objCAC.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCAC.ActivityLog, sqlTransaction);
			objCAC.ActivityLog.FormAction = "Delete";
			objCAC.ActivityLog.RefType = "Member Closing ID";
			objCAC.ActivityLog.LogRef = Conversions.ToString(num);
			UtilityDAL.BuildActivityLog(objCAC.ActivityLog, sqlTransaction);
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT a.[member_closing_id] as [Member Closing ID] ,a.[member_id] as [Member ID], a.[shop_id] as [Shop ID], a.[closing_date] as [Closing Date], a.[closing_balance] as [Closing Balance], a.[comments] as Comments , a.[transcation_time] as [Transaction Time],  tblMemberInfo.member_no [Customer No], tblMemberInfo.member_name [Customer Name]  FROM         tblMemberClosing a  INNER JOIN  tblMemberInfo  ON a.member_id = tblMemberInfo.member_id  ORDER BY [Closing Date]  DESC";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CustomerAccountClosing");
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

	public CustomerAccountClosing GetLastClosing(CustomerAccountClosing objCAC)
	{
		try
		{
			string commandText = "SELECT  closing_date AS [Last Closing Date], closing_balance [Closing Balance] From tblMemberClosing WHERE member_closing_id = (SELECT MAX(member_closing_id) AS last_closing_id From tblMemberClosing WHERE member_id =" + Conversions.ToString(objCAC.Customer.MemberID) + " )";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Last Closing Date"])))
						{
							objCAC.LastClosingDate = sqlDataReader.GetDateTime(0);
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing Balance"])))
						{
							objCAC.LastClosingBalance = Convert.ToDouble(sqlDataReader.GetDecimal(1));
						}
					}
					objCAC = CalculateLastClosing(objCAC);
				}
			}
			return objCAC;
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

	public CustomerAccountClosing CalculateLastClosing(CustomerAccountClosing objCAC)
	{
		try
		{
			string commandText = " SELECT SUM(NT_amount) AS totalSales, (SELECT     SUM(amount) AS total_receipts From tblMemberReceipts WHERE (transaction_type = '" + global::Utility.Utility.EnumTransactionType.CustReceipt.ToString() + "') AND (member_id = " + Conversions.ToString(objCAC.Customer.MemberID) + ") AND (transaction_date BETWEEN CONVERT(DATETIME,'" + Conversions.ToString(objCAC.LastClosingDate.AddDays(1.0)) + "', 102) AND CONVERT(DATETIME, '" + Conversions.ToString(objCAC.ClosingDate) + "', 102))) AS total_receipts, (SELECT     SUM(amount) AS total_payments From tblMemberReceipts WHERE  (transaction_type = '" + global::Utility.Utility.EnumTransactionType.CustPayment.ToString() + "') AND (member_id = " + Conversions.ToString(objCAC.Customer.MemberID) + ") AND (transaction_date BETWEEN CONVERT(DATETIME,'" + Conversions.ToString(objCAC.LastClosingDate.AddDays(1.0)) + "', 102) AND CONVERT(DATETIME, '" + Conversions.ToString(objCAC.ClosingDate) + "', 102))) AS total_payments From tblSales WHERE      (LEFT(CONVERT(datetime, tblSales.sale_date, 120), 10) >= '" + objCAC.LastClosingDate.AddDays(1.0).ToString("yyyy-MM-dd") + "') and (LEFT(CONVERT(datetime, tblSales.sale_date, 120), 10) <= '" + objCAC.ClosingDate.ToString("yyyy-MM-dd") + "') AND (member_id = '" + Conversions.ToString(objCAC.Customer.MemberID) + "') AND (isCreditSale = 1)";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["totalSales"])))
						{
							objCAC.TotalSalesAmount = Convert.ToDouble(sqlDataReader.GetDecimal(0));
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["total_receipts"])))
						{
							objCAC.ReceiptAmount = Convert.ToDouble(sqlDataReader.GetDecimal(1));
						}
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["total_payments"])))
						{
							objCAC.PayAmount = Convert.ToDouble(sqlDataReader.GetDecimal(2));
						}
					}
				}
			}
			return objCAC;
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

	public static DateTime GetFirstOpeningDate(int CustomerId, int CustomerShopId)
	{
		try
		{
			string commandText = "Select closing_date from tblMemberClosing where shop_id = " + Conversions.ToString(CustomerShopId) + "  and  member_Closing_id=(Select Min(Member_Closing_id) from tblMemberClosing  where Shop_id =  " + Conversions.ToString(CustomerShopId) + " and  member_id = " + Conversions.ToString(CustomerId) + ")";
			DateTime result = default(DateTime);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["closing_date"]));
					}
				}
				else
				{
					result = DateAndTime.Now.Date.AddYears(-100);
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
}
