using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopDailyPOSClosing
{
	[DebuggerNonUserCode]
	public ShopDailyPOSClosing()
	{
	}

	public object InsertData(ModelPOSClosing ObjModel)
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
			int num = 0;
			string text;
			if (!flag)
			{
				text = " Insert Into tblShopDailyReport (Shop_ID, SDR_Date, Franchise_Msg,Franchise_Paid_To_HO,  Updated_On ,Transaction_Time ,shift_Name, Physical_Cash_5) VALUES (" + Conversions.ToString(ObjModel.Shop.ShopID) + ", '" + ObjModel.SDRDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', N'" + ObjModel.Message + "',0, '" + ObjModel.UpdatedOn.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + ObjModel.ShiftName + "'," + Conversions.ToString(ObjModel.PhysicalCash5) + ")Select Ident_Current('tblShopDailyReport')";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			}
			else
			{
				num = new DALReports().GetMaxID("tblShopDailyReport", "sdr_ID", ObjModel.Shop.ShopID, sqlTransaction);
				text = " Insert Into tblShopDailyReport (sdr_ID , Shop_ID, SDR_Date, Franchise_Msg,Franchise_Paid_To_HO,  Updated_On ,Transaction_Time ,shift_Name, Physical_Cash_5) VALUES (" + Conversions.ToString(num) + " , " + Conversions.ToString(ObjModel.Shop.ShopID) + ", '" + ObjModel.SDRDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', N'" + ObjModel.Message + "',0, '" + ObjModel.UpdatedOn.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + ObjModel.ShiftName + "'," + Conversions.ToString(ObjModel.PhysicalCash5) + ")";
				SqlTransaction trans = sqlTransaction;
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			ObjModel.ActivityLog.SQLType = "INSERT";
			ObjModel.ActivityLog.TableName = "tblShopDailyReport";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.ScreenTitle = "Daily Cash Flow Closing";
			ObjModel.ActivityLog.FormAction = "INSERT";
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			ObjModel.ActivityLog.LogRef = Conversions.ToString(num) + "," + Conversions.ToString(ObjModel.Shop.ShopID);
			ObjModel.ActivityLog.RefType = "SRD ID, Shop ID";
			ObjModel.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(ObjModel.ActivityLog, sqlTransaction);
			if (!flag)
			{
				text = " Insert into tblDefShopOpenBalance  (Dated, closing_balance, shop_id, cash_difference, Comments, Frenchise_Closing_PayableTo_HO,  transaction_time, sdr_ref_id, opening_balance, Physical_Cash, Cash_Submitted, System_Cash)  values ('" + ObjModel.SDRDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(ObjModel.ClosingBalance) + "','" + Conversions.ToString(ObjModel.Shop.ShopID) + "','" + Conversions.ToString(ObjModel.CashDifference) + "','" + ObjModel.Message + "'," + Conversions.ToString(ObjModel.PhysicalCash50) + ",'" + ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(num) + "," + Conversions.ToString(ObjModel.PhysicalCash10) + "," + Conversions.ToString(ObjModel.PhysicalCashOther) + "," + Conversions.ToString(ObjModel.PhysicalCash100) + "," + Conversions.ToString(ObjModel.PhysicalCash1000) + ") Select Ident_Current('tblDefShopOpenBalance')";
				ObjModel.ActivityLog.LogRef = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			}
			else
			{
				int maxID = new DALReports().GetMaxID("tblDefShopOpenBalance", "shop_open_balance_ID", ObjModel.Shop.ShopID, sqlTransaction);
				text = " Insert into tblDefShopOpenBalance  (shop_open_balance_ID , Dated, closing_balance, shop_id, cash_difference, Comments, Frenchise_Closing_PayableTo_HO,  transaction_time, sdr_ref_id, opening_balance, Physical_Cash, Cash_Submitted, System_Cash)  values (" + Conversions.ToString(maxID) + ", '" + ObjModel.SDRDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(ObjModel.ClosingBalance) + "','" + Conversions.ToString(ObjModel.Shop.ShopID) + "','" + Conversions.ToString(ObjModel.CashDifference) + "','" + ObjModel.Message + "'," + Conversions.ToString(ObjModel.PhysicalCash50) + ",'" + ObjModel.TransactionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(num) + "," + Conversions.ToString(ObjModel.PhysicalCash10) + "," + Conversions.ToString(ObjModel.PhysicalCashOther) + "," + Conversions.ToString(ObjModel.PhysicalCash100) + "," + Conversions.ToString(ObjModel.PhysicalCash1000) + ") ";
				SqlTransaction trans2 = sqlTransaction;
				string commandText2 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			ObjModel.ActivityLog.SQLType = "INSERT";
			ObjModel.ActivityLog.TableName = "tblDefShopOpenBalance";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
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
			sqlTransaction = null;
		}
	}

	public bool funGetCreditCardSale(int mShopID, DateTime mLastClosingDate)
	{
		try
		{
			double num = 0.0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				string commandText = "Select ISNULL(SUM(tblSales.Card_amt),0) from tblSales Where shop_id=" + Conversions.ToString(mShopID) + " And sale_date > '" + Conversions.ToString(mLastClosingDate) + "'";
				num = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				if (num != 0.0)
				{
					return true;
				}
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

	public object DeleteData(ModelPOSClosing ObjModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Delete FROM tblShopDailyReport  WHERE SDR_ID = " + ObjModel.SDRID + "  ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "DELETE";
			ObjModel.ActivityLog.TableName = "tblShopDailyReport";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			ObjModel.ActivityLog.ScreenTitle = "Shop Daily Report";
			ObjModel.ActivityLog.FormAction = "Delete";
			ObjModel.ActivityLog.LogRef = ObjModel.SDRID;
			ObjModel.ActivityLog.RefType = "SRD ID";
			ObjModel.ActivityLog.LogGroup = "Shop Activities";
			UtilityDAL.BuildActivityLog(ObjModel.ActivityLog, sqlTransaction);
			text = " DELETE FROM TblDefShopOpenBalance  WHERE sdr_ref_id = '" + ObjModel.SDRID + "'  ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			ObjModel.ActivityLog.SQLType = "DELETE";
			ObjModel.ActivityLog.TableName = "TblDefShopOpenBalance";
			ObjModel.ActivityLog.SQL = text;
			ObjModel.ActivityLog.ShopID = ObjModel.Shop.ShopID;
			ObjModel.ActivityLog.UserID = ObjModel.ActivityLog.UserID;
			UtilityDAL.BuildSQLLog(ObjModel.ActivityLog, sqlTransaction);
			UpdateVoucherGeneration(ObjModel.Shop.ShopID, Conversions.ToInteger(ObjModel.SDRID));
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
			sqlTransaction = null;
		}
	}

	public DataTable GetAll(string strSQL)
	{
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCustomerTypeList.ToString());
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

	public void CreateView(string strCreateView, string strDropView)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strDropView, null);
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strCreateView, null);
			sqlTransaction.Commit();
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
		}
	}

	public bool UpdateVoucherGeneration(int ShopId, int ShopClosingShopId, SqlTransaction Transaction = null)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			if (Transaction == null)
			{
				sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				sqlTransaction = sqlConnection.BeginTransaction();
			}
			else
			{
				sqlTransaction = Transaction;
			}
			string empty = string.Empty;
			empty = " Update tblShopVoucherGeneration set IsDeleted=1 Where Shop_id=" + Conversions.ToString(ShopId) + " and Shop_Closing_id=" + Conversions.ToString(ShopClosingShopId) + "  ";
			SqlTransaction trans = sqlTransaction;
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblShopVoucherGeneration";
			activityLog.SQL = empty;
			activityLog.ShopID = ShopId;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(ShopClosingShopId);
			activityLog.RefType = "Id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			if (Transaction == null)
			{
				sqlTransaction.Commit();
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex2;
		}
		finally
		{
			if ((sqlConnection != null && sqlConnection.State == ConnectionState.Open) ? true : false)
			{
				sqlConnection.Close();
			}
		}
	}
}
