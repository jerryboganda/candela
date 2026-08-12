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
public class SupplierAccountClosingDAL
{
	[DebuggerNonUserCode]
	public SupplierAccountClosingDAL()
	{
	}

	public bool Add(SupplierAccountClosing objClosing)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "insert into tblSupplierClosingBalance (supplier_id, closing_date, closing_balance,  comments,user_id) values ('" + Conversions.ToString(objClosing.Supplier.SupplierID) + "','" + Strings.Format(objClosing.ClosingDate, "yyyy-MM-dd") + " " + Strings.Format(objClosing.ClosingDate, "HH:mm") + "'," + Conversions.ToString(objClosing.ClosingBalance) + ",N'" + objClosing.Comments.Trim().Replace("'", "''") + "' ,'" + Conversions.ToString(objClosing.User.UserID) + "') Select Ident_Current('tblSupplierClosingBalance')";
			objClosing.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "insert into tblSupplierClosingBalance (closing_id , supplier_id, closing_date, closing_balance,  comments,user_id ) values (" + Conversions.ToString(objClosing.ID) + ",'" + Conversions.ToString(objClosing.Supplier.SupplierID) + "','" + Strings.Format(objClosing.ClosingDate, "yyyy-MM-dd") + " " + Strings.Format(objClosing.ClosingDate, "HH:mm") + "'," + Conversions.ToString(objClosing.ClosingBalance) + ",N'" + objClosing.Comments.Trim().Replace("'", "''") + "' ,'" + Conversions.ToString(objClosing.User.UserID) + "')";
			objClosing.ActivityLog.SQLType = "INSERT";
			objClosing.ActivityLog.TableName = "tblSupplierClosingBalance";
			objClosing.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objClosing.ActivityLog, sqlTransaction);
			commandText = "SELECT  closing_date From tblSupplierClosingBalance WHERE (supplier_id = '" + Conversions.ToString(objClosing.Supplier.SupplierID) + "')";
			if (GetDataTable(commandText, objClosing.Supplier.SupplierID, sqlTransaction).Rows.Count == 1)
			{
				SaveDummyInvoice(objClosing.ClosingDate, global::Utility.Utility.gintFirstWareHouseShopID, objClosing.Supplier.SupplierID, objClosing.ClosingBalance, objClosing.ActivityLog, sqlTransaction);
			}
			objClosing.ActivityLog.FormAction = "Save";
			objClosing.ActivityLog.LogRef = Conversions.ToString(objClosing.ID);
			objClosing.ActivityLog.RefType = "Closing ID";
			UtilityDAL.BuildActivityLog(objClosing.ActivityLog, sqlTransaction);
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

	private DataTable GetDataTable(string strSQL, int SupplierID, SqlTransaction trans)
	{
		try
		{
			SqlCommand selectCommand = new SqlCommand(strSQL, trans.Connection, trans);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommand);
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
	}

	public void SaveDummyInvoice(DateTime ClosingDate, int ShopID, int SupplierID, double ClosingBalance, ActivityLog Log, SqlTransaction trans, int LogShopID = 0)
	{
		try
		{
			string newBatchNo = GetNewBatchNo(ShopID, trans);
			LogShopID = ((ShopID != global::Utility.Utility.gintFirstWareHouseShopID) ? ShopID : 0);
			string empty = string.Empty;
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
				empty = "Insert Into tblSupplierInvoice (invoice_no,invoice_date,shop_id,supplier_id,invoice_amount,payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount) Values ('ClosingInv','" + Strings.Format(ClosingDate, "yyyy-MM-dd") + " " + Strings.Format(ClosingDate, "hh:mm tt") + "','" + Conversions.ToString(ShopID) + "','" + Conversions.ToString(SupplierID) + "'," + Conversions.ToString(ClosingBalance) + ",'Credit','" + Strings.Format(ClosingDate, "yyyy-MM-dd") + " " + Strings.Format(ClosingDate, "hh:mm tt") + "','DummBill','" + Strings.Format(ClosingDate, "yyyy-MM-dd") + " " + Strings.Format(ClosingDate, "hh:mm tt") + "','" + newBatchNo + "','0') Select Ident_Current('tblSupplierInvoice')";
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
			}
			else
			{
				int num = new DALReports().GetMaxID("tblSupplierInvoice", "invoice_id", ShopID, trans);
				empty = "Insert Into tblSupplierInvoice  ( invoice_id  ,  invoice_no,invoice_date,shop_id,supplier_id,invoice_amount,payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount) Values (" + Conversions.ToString(num) + ",  'ClosingInv','" + Strings.Format(ClosingDate, "yyyy-MM-dd") + " " + Strings.Format(ClosingDate, "hh:mm tt") + "','" + Conversions.ToString(ShopID) + "','" + Conversions.ToString(SupplierID) + "'," + Conversions.ToString(ClosingBalance) + ",'Credit','" + Strings.Format(ClosingDate, "yyyy-MM-dd") + " " + Strings.Format(ClosingDate, "hh:mm tt") + "','DummBill','" + Strings.Format(ClosingDate, "yyyy-MM-dd") + " " + Strings.Format(ClosingDate, "hh:mm tt") + "','" + newBatchNo + "','0') ";
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			Log.SQLType = "INSERT";
			Log.TableName = "tblSupplierInvoice";
			Log.SQL = empty;
			Log.ShopID = LogShopID;
			UtilityDAL.BuildSQLLog(Log, trans);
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
	}

	private string GetNewBatchNo(int ShopID, SqlTransaction trans)
	{
		try
		{
			string strSql = "select distinct max(batch_no) from tblProductionInventory  WHERE shop_id = " + Conversions.ToString(ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
			if (dataRow != null)
			{
				return Conversions.ToString(Conversion.Val(dataRow[0].ToString()) + 1.0);
			}
			return Conversions.ToString(1);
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

	public object GetLastClosing(DateTime LastClosing, int SupplierID, ref double Balance)
	{
		try
		{
			string commandText = "SELECT SUM(amount) AS payment_amount, (SELECT SUM(amount) AS return_amount From tblSupplierAccounts WHERE (supplier_id = '" + Conversions.ToString(SupplierID) + "') AND (transaction_type = 'Return') AND (tranaction_date between CONVERT(DATETIME, '" + Conversions.ToString(LastClosing) + "', 102) and CONVERT(DATETIME, '" + Conversions.ToString(LastClosing.AddDays(1.0)) + "', 102))) AS return_amount, (SELECT SUM(amount) AS return_amount From tblSupplierAccounts WHERE (supplier_id = '" + Conversions.ToString(SupplierID) + "') AND (transaction_type = 'Receipts') AND (tranaction_date between CONVERT(DATETIME, '" + Conversions.ToString(LastClosing) + "', 102) and CONVERT(DATETIME, '" + Conversions.ToString(LastClosing.AddDays(1.0)) + "', 102))) AS receipts_amount, ( SELECT  SUM(invoice_amount+ isnull(adjustment_amount,0) + ((invoice_amount+ isnull(adjustment_amount,0)) * (sales_tax/100))) AS purchase_amount  From tblSupplierInvoice WHERE (supplier_id = '" + Conversions.ToString(SupplierID) + "') AND (invoice_date BETWEEN CONVERT(DATETIME, '" + Conversions.ToString(LastClosing) + "', 102) AND CONVERT(DATETIME,'" + Conversions.ToString(LastClosing.AddDays(1.0)) + "', 102)) AND (payment_mode = 'Credit'))  AS purchase_amount From tblSupplierAccounts WHERE (supplier_id = '" + Conversions.ToString(SupplierID) + "') AND (transaction_type = 'Payment') AND (tranaction_date between CONVERT(DATETIME, '" + Conversions.ToString(LastClosing) + "', 102) and CONVERT(DATETIME, '" + Conversions.ToString(LastClosing.AddDays(1.0)) + "', 102))";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["purchase_amount"])))
				{
					Balance = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Balance, sqlDataReader["purchase_amount"]));
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["payment_amount"])))
				{
					Balance = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Balance, sqlDataReader["payment_amount"]));
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["return_amount"])))
				{
					Balance = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Balance, Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(sqlDataReader["return_amount"])));
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["receipts_amount"])))
				{
					Balance = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Balance, Microsoft.VisualBasic.CompilerServices.Operators.NegateObject(sqlDataReader["receipts_amount"])));
				}
				return true;
			}
			return false;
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

	public bool GetLastClosing(int SupplierID, ref DateTime LastClosing, ref double ClosingBalance)
	{
		try
		{
			string commandText = "SELECT  closing_date AS last_closing_date,closing_balance From tblSupplierClosingBalance WHERE (closing_id = (SELECT     MAX(closing_id) AS last_closing_id From tblSupplierClosingBalance WHERE (supplier_id = '" + Conversions.ToString(SupplierID) + "')))";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader[0])))
				{
					LastClosing = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0])).Date;
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader[1])))
				{
					ClosingBalance = Conversions.ToDouble(sqlDataReader[1]);
				}
				return false;
			}
			return true;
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

	public bool Delete(SupplierAccountClosing objmodel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblSupplierClosingBalance  WHERE     (closing_id = " + Conversions.ToString(objmodel.ID) + "   )";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objmodel.ActivityLog.SQLType = "DELETE";
			objmodel.ActivityLog.TableName = "tblSupplierClosingBalance";
			objmodel.ActivityLog.SQL = text;
			objmodel.ActivityLog.ShopID = -1;
			objmodel.ActivityLog.Source = "Supp. Account Closing";
			UtilityDAL.BuildSQLLog(objmodel.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblSupplierInvoice  WHERE     (invoice_no = 'ClosingInv') AND (convert(datetime,left(invoice_date,11))= '" + objmodel.ClosingDate.ToString("dd/MMM/yyyy") + "') AND (supplier_id = '" + Conversions.ToString(objmodel.Supplier.SupplierID) + "') AND (shop_id = '" + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID) + "')";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objmodel.ActivityLog.SQLType = "DELETE";
			objmodel.ActivityLog.TableName = "tblSupplierInvoice";
			objmodel.ActivityLog.SQL = text;
			objmodel.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objmodel.ActivityLog, sqlTransaction);
			text = "DELETE FROM  tblProductionInventory Where comments= 'Dummy Purchase Invoice' and shop_id ='" + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID) + "' and transaction_date='" + objmodel.ClosingDate.ToString("dd/MMM/yyyy") + "' and batch_type='Purchase'";
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			objmodel.ActivityLog.SQLType = "DELETE";
			objmodel.ActivityLog.TableName = "tblProductionInventory";
			objmodel.ActivityLog.SQL = text;
			objmodel.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objmodel.ActivityLog, sqlTransaction);
			objmodel.ActivityLog.FormAction = "Delete";
			objmodel.ActivityLog.LogRef = Conversions.ToString(objmodel.ID);
			objmodel.ActivityLog.RefType = "Closing ID";
			UtilityDAL.BuildActivityLog(objmodel.ActivityLog, sqlTransaction);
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

	public static DateTime GetFirstOpeningDate(int Supplier_id)
	{
		try
		{
			string commandText = "Select closing_date from tblSupplierClosingBalance where Closing_id=(Select Min(Closing_id) from tblSupplierClosingBalance where Supplier_id= " + Conversions.ToString(Supplier_id) + ")";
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
