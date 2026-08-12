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
public class ShopCashManagmentDAL
{
	public enum AccountHead
	{
		Expense,
		HO,
		Bank,
		Customer,
		Supplier
	}

	[DebuggerNonUserCode]
	public ShopCashManagmentDAL()
	{
	}

	public bool CloseShop(ShopCashManagment objModel)
	{
		checked
		{
			SqlConnection sqlConnection = default(SqlConnection);
			SqlTransaction sqlTransaction = default(SqlTransaction);
			try
			{
				sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				sqlTransaction = sqlConnection.BeginTransaction();
				objModel.close_status = true;
				DateTime dateTime = new DateTime(objModel.endtime.Value.Year, objModel.endtime.Value.Month, objModel.endtime.Value.Day, objModel.endtime.Value.Hour, objModel.endtime.Value.Minute, objModel.endtime.Value.Second);
				objModel.endtime = dateTime;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue((long)Math.Round(objModel.shopid), "isShopAutoClosing").ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					ClosePOS(objModel, sqlTransaction);
				}
				Update(objModel, sqlTransaction);
				AddShopOpenBalance(objModel, sqlTransaction);
				AddAccountingTransaction(objModel, sqlTransaction);
				ShopCashManagment shopCashManagment = new ShopCashManagment();
				shopCashManagment.shopcashid = 0.0;
				shopCashManagment.shopid = objModel.shopid;
				shopCashManagment.openingcash = objModel.Closing_cash_in_shop;
				shopCashManagment.starttime = objModel.endtime.Value.AddSeconds(1.0);
				shopCashManagment.close_status = false;
				shopCashManagment.ActivityLog = new ActivityLog();
				shopCashManagment.ActivityLog.UserID = objModel.ActivityLog.UserID;
				shopCashManagment.ActivityLog.ShopID = (int)Math.Round(objModel.shopid);
				shopCashManagment.ActivityLog.ScreenTitle = objModel.ActivityLog.ScreenTitle;
				objModel.shopcashid = Add(shopCashManagment, sqlTransaction);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					new POSCashManagmentDAL().ShiftOpenedPOSToOpenedShop((int)Math.Round(objModel.shopid), (int)Math.Round(objModel.shopcashid), sqlTransaction, (DateTime)objModel.endtime);
				}
				sqlTransaction.Commit();
				bool result = default(bool);
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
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

	/// <summary>
	///  CR # 4872 is routine is used to close pos from shop closing in case of auto closing
	///  </summary>
	/// <remarks></remarks>
	private void ClosePOS(ShopCashManagment objModel, SqlTransaction trans)
	{
		checked
		{
			try
			{
				POSCashManagment pOSCashManagment = new POSCashManagment();
				POSCashManagment pOSCashManagment2 = pOSCashManagment;
				pOSCashManagment2.CashCounted = 0.0;
				pOSCashManagment2.CashSubmitted = 0.0;
				pOSCashManagment2.ClosingCash = 0.0;
				pOSCashManagment2.IsClosed = false;
				pOSCashManagment2.Notes = "";
				pOSCashManagment2.Opening = 0.0;
				pOSCashManagment2.PosCashManagementID = 0;
				pOSCashManagment2.POSCode = objModel.POSCode;
				pOSCashManagment2.POSDate = (DateTime)objModel.endtime;
				pOSCashManagment2.ShopClosingID = 0;
				pOSCashManagment2.ShopID = (int)Math.Round(objModel.shopid);
				pOSCashManagment2.Detail = new POSCashManagmentDetail();
				pOSCashManagment2.Detail.Amount = 0.0;
				pOSCashManagment2.Detail.DetailDate = pOSCashManagment2.POSDate;
				pOSCashManagment2.Detail.Notes = string.Empty;
				pOSCashManagment2.Detail.POSCashManagementID = 0;
				pOSCashManagment2.Detail.POSCashManagementID = 0;
				pOSCashManagment2.Detail.ShopClosingID = 0;
				pOSCashManagment2.Detail.ShopId = pOSCashManagment2.ShopID;
				pOSCashManagment2.Detail.Type = POSCashManagmentDetailType.POSCashTypes.Received;
				pOSCashManagment2.Detail.ActivityLog = new ActivityLog();
				pOSCashManagment2.Detail.ActivityLog.ScreenTitle = "POS Cash Flow";
				pOSCashManagment2.Detail.ActivityLog.ShopID = pOSCashManagment2.ShopID;
				pOSCashManagment2.Detail.ActivityLog.UserID = objModel.ActivityLog.UserID;
				pOSCashManagment2.UserID = objModel.ActivityLog.UserID;
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					pOSCashManagment2.ExchangeRate = 1.0;
				}
				pOSCashManagment2.ActivityLog = new ActivityLog();
				pOSCashManagment2.ActivityLog.ScreenTitle = "POS Cash Flow";
				pOSCashManagment2.ActivityLog.ShopID = pOSCashManagment2.ShopID;
				pOSCashManagment2.ActivityLog.UserID = pOSCashManagment2.UserID;
				pOSCashManagment2 = null;
				POSCashManagment pOSCashManagment3 = new POSCashManagmentDAL().ReceiveSkimCash(pOSCashManagment, trans);
				POSCashManagment pOSCashManagment4 = pOSCashManagment;
				pOSCashManagment4.CashCounted = objModel.PosSubmittedCash;
				pOSCashManagment4.CashSubmitted = objModel.PosSubmittedCash;
				pOSCashManagment4.CashReceived = 0.0;
				pOSCashManagment4.CashSkimmed = 0.0;
				pOSCashManagment4.IsClosed = true;
				pOSCashManagment4.Notes = string.Empty;
				pOSCashManagment4.PosCashManagementID = pOSCashManagment3.PosCashManagementID;
				pOSCashManagment4.OpeningTime = pOSCashManagment3.OpeningTime;
				pOSCashManagment4.NetSales = pOSCashManagment4.CashCounted;
				pOSCashManagment4.ShopClosingID = (int)Math.Round(objModel.shopcashid);
				pOSCashManagment4 = null;
				new POSCashManagmentDAL().UpdateShiftClosing(pOSCashManagment, trans);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool DeleteShopOpenBalance(int ShopId, SqlTransaction Transaction)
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
			empty = "delete tblDefShopOpenBalance where shop_id=" + Conversions.ToString(ShopId) + " and shop_open_balance_id= (select isnull(max(shop_open_balance_id),0) from tblDefShopOpenBalance where shop_id=" + Conversions.ToString(ShopId) + " )";
			SqlTransaction trans = sqlTransaction;
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblDefShopOpenBalance";
			activityLog.SQL = empty;
			activityLog.ShopID = ShopId;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "DELETE";
			activityLog.LogRef = Conversions.ToString(ShopId);
			activityLog.RefType = "ShopId";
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

	public bool AddShopOpenBalance(ShopCashManagment objModel, SqlTransaction Transaction)
	{
		checked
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
				int maxID = new DALReports().GetMaxID("tblDefShopOpenBalance", "shop_open_balance_id", (int)Math.Round(objModel.shopid), sqlTransaction);
				empty = "INSERT INTO tblDefShopOpenBalance (shop_open_balance_id , Dated, closing_balance, shop_id, cash_difference, Comments,  Frenchise_Closing_PayableTo_HO, transaction_time,sdr_ref_id)  VALUES (" + Conversions.ToString(maxID) + ", '" + objModel.starttime.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "', " + Conversions.ToString(objModel.Closing_cash_in_shop) + ", " + Conversions.ToString(objModel.shopid) + ", " + Conversions.ToString(objModel.Difference) + ", '" + string.Empty + "', " + Conversions.ToString(0) + ", '" + objModel.endtime.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + Conversions.ToString(objModel.shopcashid) + "')";
				SqlTransaction trans = sqlTransaction;
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				objModel.ActivityLog.SQLType = "Save";
				objModel.ActivityLog.TableName = "tblDefShopOpenBalance";
				objModel.ActivityLog.SQL = empty;
				objModel.ActivityLog.ShopID = (int)Math.Round(objModel.shopid);
				UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
				objModel.ActivityLog.FormAction = "Save";
				objModel.ActivityLog.LogRef = Conversions.ToString(maxID);
				objModel.ActivityLog.RefType = "shop_open_balance_id";
				UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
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

	public bool AddAccountingTransaction(ShopCashManagment objModel, SqlTransaction Transaction)
	{
		checked
		{
			try
			{
				ShopAccountTransaction shopAccountTransaction = new ShopAccountTransaction();
				shopAccountTransaction = new ShopAccountTransaction();
				ShopAccountTransaction shopAccountTransaction2 = shopAccountTransaction;
				shopAccountTransaction2.AccountRecordID = 0;
				shopAccountTransaction2.ShopID = (int)Math.Round(objModel.shopid);
				DateTime dateTime = objModel.endtime.Value.AddSeconds(-59.0);
				shopAccountTransaction2.TransactionDate = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dateTime.Date) + " " + Strings.Format(dateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
				shopAccountTransaction2.TransactionTime = Conversions.ToDate(Strings.Format(Conversions.ToDate(Conversions.ToString(dateTime.Date) + " " + Strings.Format(dateTime, "hh:mm:ss tt")), "dd/MMM/yyyy hh:mm:ss tt"));
				shopAccountTransaction2.ErfID = (int)Math.Round(objModel.shopcashid);
				shopAccountTransaction2.ActivityLog.ShopID = (int)Math.Round(objModel.shopid);
				shopAccountTransaction2.ActivityLog.ScreenTitle = objModel.ActivityLog.ScreenTitle;
				shopAccountTransaction2.ActivityLog.LogGroup = objModel.ActivityLog.LogGroup;
				shopAccountTransaction2.ActivityLog.UserID = objModel.ActivityLog.UserID;
				ShopAccountTransactionDAL shopAccountTransactionDAL = new ShopAccountTransactionDAL();
				shopAccountTransaction2.Amount = Conversion.Val(objModel.Cash_submitted_to_bank) * -1.0;
				shopAccountTransaction2.AccountID = objModel.Bank_Account_Id;
				shopAccountTransaction2.Comments = "Shop closing cash submitted to Bank";
				shopAccountTransaction2.PosCode = objModel.POSCode;
				shopAccountTransactionDAL.Add(shopAccountTransaction, Transaction);
				shopAccountTransaction2.Amount = Conversion.Val(objModel.Cash_Submitted_to_HO) * -1.0;
				shopAccountTransaction2.AccountID = objModel.Headoffice_Account_Id;
				shopAccountTransaction2.Comments = "Shop closing cash submitted to HO";
				shopAccountTransaction2.PosCode = objModel.POSCode;
				shopAccountTransactionDAL.Add(shopAccountTransaction, Transaction);
				shopAccountTransaction2 = null;
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public int Add(ShopCashManagment objModel, SqlTransaction Transaction = null)
	{
		checked
		{
			SqlConnection sqlConnection = default(SqlConnection);
			SqlTransaction sqlTransaction = default(SqlTransaction);
			int maxID;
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
				maxID = GetMaxID("tblshopcashmanagement", "Shopcashid", (int)Math.Round(objModel.shopid), sqlTransaction);
				empty = "INSERT INTO tblshopcashmanagement (Shopcashid, shopid, Start_time, End_time, Close_status, Opening_cash, Customer_receipt, From_Ho, From_bank, Expenses, Supplier_payment,  Cash_To_Ho, Cash_To_bank, Skimmed_cash, Cash_To_POS, System_cash, Physical_cash, Difference, Cash_submitted, Closing_cash_in_shop,  Closing_cash_in_POS, Cash_difference_at_POS, Cash_difference_at_shop, Cash_counted, Cash_submitted_to_bank, Cash_submitted_to_Ho, pos_submitted_cash,Exchange_Rate,Misc_Income,Other_InFlow,Other_OutFlow) VALUES(" + Conversions.ToString(maxID) + "," + Conversions.ToString(objModel.shopid) + " ,'" + objModel.starttime.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  ,";
				empty = ((!objModel.endtime.HasValue) ? (empty + "Null") : (empty + " '" + objModel.endtime.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + " '"));
				empty = empty + ", '" + Conversions.ToString(objModel.close_status) + "' , " + Conversions.ToString(objModel.openingcash) + " ," + Conversions.ToString(objModel.Customer_Reciept) + "  ," + Conversions.ToString(objModel.From_Ho) + "  ," + Conversions.ToString(objModel.From_bank) + "  ," + Conversions.ToString(objModel.Expenses) + " , " + Conversions.ToString(objModel.Supplier_Payment) + " ," + Conversions.ToString(objModel.Cash_to_Ho) + "  , " + Conversions.ToString(objModel.Cash_to_bank) + "  , " + Conversions.ToString(objModel.Skimmed_cash) + "  , " + Conversions.ToString(objModel.Cash_to_POS) + "  ," + Conversions.ToString(objModel.system_cash) + "   , " + Conversions.ToString(objModel.Physical_cash) + "   , " + Conversions.ToString(objModel.Difference) + "  , " + Conversions.ToString(objModel.Cash_submitted) + "  , " + Conversions.ToString(objModel.Closing_cash_in_shop) + "  ," + Conversions.ToString(objModel.Closing_cash_in_POS) + "   , " + Conversions.ToString(objModel.Cash_difference_at_POS) + "  , " + Conversions.ToString(objModel.Cash_Difference_at_shop) + "  ," + Conversions.ToString(objModel.Cash_Counted) + "   ," + Conversions.ToString(objModel.Cash_submitted_to_bank) + "   , " + Conversions.ToString(objModel.Cash_Submitted_to_HO) + "  , " + Conversions.ToString(objModel.PosSubmittedCash) + ", " + Conversions.ToString(objModel.ExchangeRate) + " , " + Conversions.ToString(objModel.MiscIncome) + ", " + Conversions.ToString(objModel.OtherInFlow) + ", " + Conversions.ToString(objModel.OtherOutFlow) + "  ) ";
				SqlTransaction trans = sqlTransaction;
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				objModel.ActivityLog.SQLType = "INSERT";
				objModel.ActivityLog.TableName = "tblshopcashmanagement";
				objModel.ActivityLog.SQL = empty;
				objModel.ActivityLog.ShopID = (int)Math.Round(objModel.shopid);
				UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
				objModel.ActivityLog.FormAction = "Save";
				objModel.ActivityLog.LogRef = Conversions.ToString(objModel.shopcashid);
				objModel.ActivityLog.RefType = "Shopcashid";
				UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
				if (Transaction == null)
				{
					sqlTransaction.Commit();
				}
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
			return maxID;
		}
	}

	public int Update(ShopCashManagment objModel, SqlTransaction Transaction = null)
	{
		checked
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
				int num = 0;
				int lastClosedShopId = GetLastClosedShopId((int)Math.Round(objModel.shopid), sqlTransaction);
				empty = " Update tblShopCashManagement  SET Start_Time = '" + objModel.starttime.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ,\tEnd_time = '" + objModel.endtime.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ,\tClose_status = '" + Conversions.ToString(objModel.close_status) + "' , \t\tCustomer_receipt = " + Conversions.ToString(objModel.Customer_Reciept) + " ,\tFrom_Ho = " + Conversions.ToString(objModel.From_Ho) + " , \tFrom_bank = " + Conversions.ToString(objModel.From_bank) + " ,\tExpenses = " + Conversions.ToString(objModel.Expenses) + " ,\tSupplier_payment = " + Conversions.ToString(objModel.Supplier_Payment) + " , \tCash_To_Ho = " + Conversions.ToString(objModel.Cash_to_Ho) + " ,\tCash_To_bank = " + Conversions.ToString(objModel.Cash_to_bank) + " , \tSkimmed_cash = " + Conversions.ToString(objModel.Skimmed_cash) + " ,\tCash_To_POS = " + Conversions.ToString(objModel.Cash_to_POS) + " ,\tSystem_cash = " + Conversions.ToString(objModel.system_cash) + " , \tPhysical_cash = " + Conversions.ToString(objModel.Physical_cash) + " ,\t[Difference] = " + Conversions.ToString(objModel.Difference) + " ,\tCash_submitted = " + Conversions.ToString(objModel.Cash_submitted) + " ,\tClosing_cash_in_shop = " + Conversions.ToString(objModel.Closing_cash_in_shop) + " , \tClosing_cash_in_POS = " + Conversions.ToString(objModel.Closing_cash_in_POS) + ",\tCash_difference_at_POS = " + Conversions.ToString(objModel.Cash_difference_at_POS) + " , Cash_difference_at_shop = " + Conversions.ToString(objModel.Cash_Difference_at_shop) + ", \tCash_counted = " + Conversions.ToString(objModel.Cash_Counted) + " ,\tCash_submitted_to_bank = " + Conversions.ToString(objModel.Cash_submitted_to_bank) + " ,\tCash_submitted_to_Ho = " + Conversions.ToString(objModel.Cash_Submitted_to_HO) + ",\tpos_submitted_cash = " + Conversions.ToString(objModel.PosSubmittedCash) + ", Misc_Income = " + Conversions.ToString(objModel.MiscIncome) + ", Other_InFlow = " + Conversions.ToString(objModel.OtherInFlow) + ", Other_OutFlow = " + Conversions.ToString(objModel.OtherOutFlow) + "  WHERE Shopcashid = " + Conversions.ToString(lastClosedShopId) + " AND shopid = " + Conversions.ToString(objModel.shopid) + "";
				SqlTransaction trans = sqlTransaction;
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				objModel.ActivityLog.SQLType = "UPDATE";
				objModel.ActivityLog.TableName = "tblshopcashmanagement";
				objModel.ActivityLog.SQL = empty;
				objModel.ActivityLog.ShopID = (int)Math.Round(objModel.shopid);
				UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
				objModel.ActivityLog.FormAction = "UPDATE";
				objModel.ActivityLog.LogRef = Conversions.ToString(objModel.shopcashid);
				objModel.ActivityLog.RefType = "Shopcashid";
				UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
				if (Transaction == null)
				{
					sqlTransaction.Commit();
				}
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
			int result = default(int);
			return result;
		}
	}

	public bool UpdateStatus(int ShopId, int Id, bool CloseStatus, SqlTransaction Transaction = null)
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
			empty = " Update tblShopCashManagement  SET \tClose_status = '" + Conversions.ToString(CloseStatus) + "'  WHERE Shopcashid = " + Conversions.ToString(Id) + " AND shopid = " + Conversions.ToString(ShopId) + "";
			SqlTransaction trans = sqlTransaction;
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblShopCashManagement";
			activityLog.SQL = empty;
			activityLog.ShopID = ShopId;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "UPDATE";
			activityLog.LogRef = Conversions.ToString(Id);
			activityLog.RefType = "Shopcashid";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			if (Transaction == null)
			{
				sqlTransaction.Commit();
			}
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
		bool result = default(bool);
		return result;
	}

	public bool DeleteAccountingTransaction(int ShopId, int RefId, SqlTransaction Transaction = null)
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
			empty = "delete from tblAccountTransactions where shop_id=" + Conversions.ToString(ShopId) + " and erf_id=" + Conversions.ToString(RefId);
			SqlTransaction trans = sqlTransaction;
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblAccountTransactions";
			activityLog.SQL = empty;
			activityLog.ShopID = ShopId;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "DELETE";
			activityLog.LogRef = Conversions.ToString(RefId);
			activityLog.RefType = "erf_id";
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

	public bool DeleteLastShop(int ShopId)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			int num = 0;
			int num2 = checked((int)Math.Round(GetOpenShop(ShopId, sqlTransaction).shopcashid));
			Delete(ShopId, num2, sqlTransaction);
			num = GetLastClosedShopId(ShopId, sqlTransaction);
			DeleteAccountingTransaction(ShopId, num);
			UpdateVoucherGeneration(ShopId, num);
			IntegrationDAL integrationDAL = new IntegrationDAL();
			integrationDAL.ShopId = ShopId;
			DeleteShopOpenBalance(ShopId, sqlTransaction);
			UpdateStatus(ShopId, num, CloseStatus: false, sqlTransaction);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ShopId, "isShopAutoClosing").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				string strSql = "Select POSCashManagementID from tblPOSCashmanagement where ShopID=" + Conversions.ToString(ShopId) + " and ShopClosingID =" + Conversions.ToString(num);
				DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
				int pOSCashManagementID = 0;
				if (dataRow != null && !string.IsNullOrEmpty(dataRow[0].ToString()))
				{
					pOSCashManagementID = Conversions.ToInteger(dataRow[0]);
				}
				new POSCashManagmentDAL().DeleteShift(pOSCashManagementID, ShopId, sqlTransaction);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TimeBasedClosing").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				new POSCashManagmentDAL().ShiftOpenedPOSToOpenedShop(ShopId, num2, sqlTransaction, num);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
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

	public bool Delete(int ShopId, int Id, SqlTransaction Transaction = null)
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
			empty = " DELETE FROM tblShopCashManagement WHERE Shopcashid = " + Conversions.ToString(Id) + " AND shopid = " + Conversions.ToString(ShopId) + "";
			SqlTransaction trans = sqlTransaction;
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblShopCashManagement";
			activityLog.SQL = empty;
			activityLog.ShopID = ShopId;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "DELETE";
			activityLog.LogRef = Conversions.ToString(Id);
			activityLog.RefType = "Shopcashid";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			if (Transaction == null)
			{
				sqlTransaction.Commit();
			}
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
		bool result = default(bool);
		return result;
	}

	public ShopCashManagment GetOpenShop(int ShopId, SqlTransaction Transaction = null)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		ShopCashManagment shopCashManagment;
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
			shopCashManagment = new ShopCashManagment();
			string strSql = "SELECT     Shopcashid, Start_time, End_time, Close_status, Opening_cash, Customer_receipt, From_Ho, From_bank, Expenses, Supplier_payment, Cash_To_Ho,  Cash_To_bank, Skimmed_cash, Cash_To_POS, System_cash, Physical_cash, Difference, Cash_submitted, Closing_cash_in_shop,   Closing_cash_in_POS, Cash_difference_at_POS, Cash_difference_at_shop, Cash_counted, Cash_submitted_to_bank, Cash_submitted_to_Ho  FROM         tblshopcashmanagement where Close_status='False'  and shopid = " + Conversions.ToString(ShopId);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
			if (dataRow != null)
			{
				shopCashManagment.shopcashid = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["shopcashid"]));
				DateTime? dateTime = default(DateTime?);
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Start_time"])))
				{
					object obj = dataRow["Start_time"];
					shopCashManagment.starttime = ((obj != null) ? ((DateTime?)obj) : dateTime);
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["End_time"])))
				{
					object obj2 = dataRow["End_time"];
					shopCashManagment.endtime = ((obj2 != null) ? ((DateTime?)obj2) : dateTime);
				}
				shopCashManagment.close_status = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Close_status"])) != 0.0;
				shopCashManagment.openingcash = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Opening_cash"]));
				shopCashManagment.Customer_Reciept = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Customer_receipt"]));
				shopCashManagment.From_bank = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["From_Bank"]));
				shopCashManagment.From_Ho = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["From_Ho"]));
				shopCashManagment.Expenses = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Expenses"]));
				shopCashManagment.Supplier_Payment = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Supplier_payment"]));
				shopCashManagment.Cash_to_Ho = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_To_Ho"]));
				shopCashManagment.Cash_to_bank = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_To_bank"]));
				shopCashManagment.Skimmed_cash = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Skimmed_cash"]));
				shopCashManagment.Cash_to_POS = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_To_POS"]));
				shopCashManagment.system_cash = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["System_cash"]));
				shopCashManagment.Physical_cash = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Physical_cash"]));
				shopCashManagment.Difference = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Difference"]));
				shopCashManagment.Cash_submitted = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_submitted"]));
				shopCashManagment.Closing_cash_in_shop = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Closing_cash_in_shop"]));
				shopCashManagment.Closing_cash_in_POS = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Closing_cash_in_POS"]));
				shopCashManagment.Cash_difference_at_POS = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_difference_at_POS"]));
				shopCashManagment.Cash_Difference_at_shop = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_difference_at_shop"]));
				shopCashManagment.Cash_Counted = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_counted"]));
				shopCashManagment.Cash_submitted_to_bank = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_submitted_to_bank"]));
				shopCashManagment.Cash_Submitted_to_HO = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_submitted_to_Ho"]));
			}
			else
			{
				shopCashManagment.shopcashid = 0.0;
				shopCashManagment.shopid = ShopId;
				shopCashManagment.openingcash = 0.0;
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				if (IsVeryFirstShop(ShopId))
				{
					DateTime dateTime2 = new DateTime(serverDateTime.Date.AddDays(-30.0).Year, serverDateTime.Date.AddDays(-30.0).Month, serverDateTime.Date.AddDays(-30.0).Day, 23, 59, 59);
					shopCashManagment.starttime = dateTime2;
				}
				else
				{
					shopCashManagment.starttime = serverDateTime;
				}
				shopCashManagment.close_status = false;
				shopCashManagment.ActivityLog = new ActivityLog();
				shopCashManagment.ActivityLog.UserID = 0;
				shopCashManagment.ActivityLog.ShopID = ShopId;
				shopCashManagment.ActivityLog.ScreenTitle = "First shop cash managment entry";
				shopCashManagment.shopcashid = Add(shopCashManagment, sqlTransaction);
				if (Transaction == null)
				{
					sqlTransaction.Commit();
				}
			}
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
		return shopCashManagment;
	}

	public bool validateShopClosing(string closingDate, int shopId)
	{
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			string empty = string.Empty;
			int num = 1;
			empty = "select * from tblShopCashManagement where convert(datetime, convert(varchar, left(End_time,11), 102),102) = '" + closingDate + "' and shopid = " + Conversions.ToString(shopId) + " and Close_status = " + Conversions.ToString(num) + " ";
			DataTable dataTable = new DALReports().GetDataTable(empty, sqlTransaction);
			if (dataTable.Rows.Count > 0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}

	public ShopCashManagment GetOpenShop(int ShopId, DateTime StartDateTime)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		ShopCashManagment shopCashManagment;
		try
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			shopCashManagment = new ShopCashManagment();
			string strSql = "SELECT     Shopcashid, Start_time, End_time, Close_status, Opening_cash, Customer_receipt, From_Ho, From_bank, Expenses, Supplier_payment, Cash_To_Ho,  Cash_To_bank, Skimmed_cash, Cash_To_POS, System_cash, Physical_cash, Difference, Cash_submitted, Closing_cash_in_shop,   Closing_cash_in_POS, Cash_difference_at_POS, Cash_difference_at_shop, Cash_counted, Cash_submitted_to_bank, Cash_submitted_to_Ho  FROM         tblshopcashmanagement where Close_status='False'  and shopid = " + Conversions.ToString(ShopId);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
			if (dataRow != null)
			{
				shopCashManagment.shopcashid = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["shopcashid"]));
				DateTime? dateTime = default(DateTime?);
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Start_time"])))
				{
					object obj = dataRow["Start_time"];
					shopCashManagment.starttime = ((obj != null) ? ((DateTime?)obj) : dateTime);
				}
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["End_time"])))
				{
					object obj2 = dataRow["End_time"];
					shopCashManagment.endtime = ((obj2 != null) ? ((DateTime?)obj2) : dateTime);
				}
				shopCashManagment.close_status = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Close_status"])) != 0.0;
				shopCashManagment.openingcash = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Opening_cash"]));
				shopCashManagment.Customer_Reciept = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Customer_receipt"]));
				shopCashManagment.From_bank = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["From_Bank"]));
				shopCashManagment.From_Ho = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["From_Ho"]));
				shopCashManagment.Expenses = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Expenses"]));
				shopCashManagment.Supplier_Payment = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Supplier_payment"]));
				shopCashManagment.Cash_to_Ho = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_To_Ho"]));
				shopCashManagment.Cash_to_bank = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_To_bank"]));
				shopCashManagment.Skimmed_cash = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Skimmed_cash"]));
				shopCashManagment.Cash_to_POS = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_To_POS"]));
				shopCashManagment.system_cash = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["System_cash"]));
				shopCashManagment.Physical_cash = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Physical_cash"]));
				shopCashManagment.Difference = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Difference"]));
				shopCashManagment.Cash_submitted = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_submitted"]));
				shopCashManagment.Closing_cash_in_shop = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Closing_cash_in_shop"]));
				shopCashManagment.Closing_cash_in_POS = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Closing_cash_in_POS"]));
				shopCashManagment.Cash_difference_at_POS = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_difference_at_POS"]));
				shopCashManagment.Cash_Difference_at_shop = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_difference_at_shop"]));
				shopCashManagment.Cash_Counted = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_counted"]));
				shopCashManagment.Cash_submitted_to_bank = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_submitted_to_bank"]));
				shopCashManagment.Cash_Submitted_to_HO = Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["Cash_submitted_to_Ho"]));
			}
			else
			{
				shopCashManagment.shopcashid = 0.0;
				shopCashManagment.shopid = ShopId;
				shopCashManagment.openingcash = 0.0;
				shopCashManagment.starttime = StartDateTime;
			}
			shopCashManagment.close_status = false;
			shopCashManagment.ActivityLog = new ActivityLog();
			shopCashManagment.ActivityLog.UserID = 0;
			shopCashManagment.ActivityLog.ShopID = ShopId;
			shopCashManagment.ActivityLog.ScreenTitle = "First shop cash managment entry";
			shopCashManagment.shopcashid = Add(shopCashManagment, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			if ((sqlConnection != null && sqlConnection.State == ConnectionState.Open) ? true : false)
			{
				sqlConnection.Close();
			}
		}
		return shopCashManagment;
	}

	public static DataTable GetAll(int ShopId, string StrCondition = "")
	{
		try
		{
			string text = " SELECT     Shopcashid,shopid, Start_time, End_time, Close_status, Opening_cash, Customer_receipt, From_Ho, From_bank, Expenses, Supplier_payment, Cash_To_Ho,  Cash_To_bank, Skimmed_cash, Cash_To_POS, System_cash, Physical_cash, Difference, Cash_submitted, Closing_cash_in_shop,   Closing_cash_in_POS, Cash_difference_at_POS, Cash_difference_at_shop, Cash_counted, Cash_submitted_to_bank, Cash_submitted_to_Ho,pos_submitted_cash,'Show Voucher' as [Show Voucher], ISNULL(Misc_Income,0) [Misc Income], ISNULL(Other_InFlow,0) [Other Inflow], ISNULL(Other_OutFlow,0) [Other Outflow]  FROM         tblshopcashmanagement where Close_status='True' and ShopId = " + Conversions.ToString(ShopId) + " ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(StrCondition, string.Empty, TextCompare: true) != 0)
			{
				text += StrCondition;
			}
			text += " Order by 1 Desc";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(text.ToString());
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

	public static DataTable GetMaxClosedID(int shopid)
	{
		try
		{
			string text = "SELECT     max(Shopcashid), max(Start_time)  FROM         tblshopcashmanagement where Close_status=1 and  shopid = " + Conversions.ToString(shopid);
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(text.ToString());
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

	public static DataTable GetbyID(int id, int shopid)
	{
		try
		{
			string text = "SELECT     Shopcashid, Start_time, End_time, Close_status, Opening_cash, Customer_receipt, From_Ho, From_bank, Expenses, Supplier_payment, Cash_To_Ho,  Cash_To_bank, Skimmed_cash, Cash_To_POS, System_cash, Physical_cash, Difference, Cash_submitted, Closing_cash_in_shop,   Closing_cash_in_POS, Cash_difference_at_POS, Cash_difference_at_shop, Cash_counted, Cash_submitted_to_bank, Cash_submitted_to_Ho,pos_submitted_cash,ISNULL(Misc_Income,0) Misc_Income,ISNULL(Other_InFlow,0) Other_InFlow,ISNULL(Other_OutFlow,0) Other_OutFlow  FROM         tblshopcashmanagement where Shopcashid = " + Conversions.ToString(id) + " and shopid = " + Conversions.ToString(shopid);
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(text.ToString());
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

	public double GetSales(DateTime StartTime, DateTime EndTime, int ShopID, int ShopClosingID, bool CustomerCredit = false)
	{
		string empty = string.Empty;
		double num = 0.0;
		try
		{
			empty = "SELECT     ";
			empty = (CustomerCredit ? (empty + " ISNULL(SUM(tblSales.Creditamount),0) ") : (empty + " ISNULL(SUM(ISNULL(tblSales.cash_amt, 0)), 0) "));
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ShopDAL.GetShopConfigurationValue(ShopID, "isShopAutoClosing").ToUpper(), "TRUE", TextCompare: true) != 0) ? (empty + "  AS CashSales FROM         tblSales INNER JOIN tblposCashManagement ON tblSales.shop_id = tblposCashManagement.shopid and tblsales.pos_code = tblposCashManagement.poscode WHERE     (tblSales.sale_date <= POSDate) AND (tblSales.sale_date >= OpeningTime) AND (tblSales.shop_id = " + Conversions.ToString(ShopID) + ") AND  tblposCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID)) : (empty + "  AS CashSales FROM         tblSales INNER JOIN tblposCashManagement ON tblSales.shop_id = tblposCashManagement.shopid  WHERE     (tblSales.sale_date <= POSDate) AND (tblSales.sale_date >= OpeningTime) AND (tblSales.shop_id = " + Conversions.ToString(ShopID) + ") AND  tblposCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID)));
			return Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(commandText: CustomerCredit ? (empty + " AND tblSales.isCreditSale IS NOT NULL ") : (empty + " AND tblSales.Credit_Card_id IS NULL "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetNetCCSales(DateTime StartTime, DateTime EndTime, int ShopID, int ShopClosingID)
	{
		string empty = string.Empty;
		double num = 0.0;
		try
		{
			empty = "SELECT ISNULL(SUM(tblSales.Card_amt),0) AS CreditSales From tblSales INNER JOIN tblposCashManagement ON tblSales.shop_id = tblposCashManagement.shopid and tblsales.pos_code = tblposCashManagement.poscode WHERE tblSales.Credit_Card_id IS NOT NULL  AND tblSales.sale_date <= POSDate AND tblSales.sale_date >= OpeningTime  AND tblSales.Shop_id =  " + Conversions.ToString(ShopID) + " AND tblposCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + " ";
			return Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int GetLastClosedShopId(int ShopId, SqlTransaction Transaction = null)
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
			int num = 0;
			string text = "";
			text = "Select isnull(Max(Shopcashid),0) as MaxID from tblshopcashmanagement where shopid = " + Conversions.ToString(ShopId);
			DataRow dataRow = new DALReports().ReturnDataRow(text, sqlTransaction);
			if (dataRow != null)
			{
				return checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0])));
			}
			return 0;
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

	public double GetAccountBalance(int ShopId, DateTime From, DateTime To, AccountHead AccountType, string Filter = "")
	{
		try
		{
			string text = string.Empty;
			string text2 = string.Empty;
			switch (AccountType)
			{
			case AccountHead.Bank:
				text2 = "Bank Account";
				break;
			case AccountHead.Customer:
				text2 = "Customer";
				break;
			case AccountHead.Expense:
				text2 = "Expense";
				break;
			case AccountHead.HO:
				text2 = "Head Office";
				break;
			case AccountHead.Supplier:
				text2 = "Vendor Purchase";
				break;
			}
			if (Filter.ToString().Trim().Length > 0)
			{
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Filter.ToString().Trim(), "Plus", TextCompare: true) != 0) ? " and b.amount < 0 " : " and b.amount > 0 ");
			}
			string empty = string.Empty;
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     sum( b.amount) AS Amount FROM         tblAccountTransactions AS b INNER JOIN tblDefAccountHeads AS a ON b.account_id = a.account_id WHERE     (a.field_name NOT IN ('Bank Cheque')) AND (a.field_name NOT IN ('Cash Sales'))", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToString(), "Expense", TextCompare: true) == 0, " and a.account_type='Expense' ", " and field_name='" + text2.ToString() + "' ")), " "), text.ToString()), " "), " and  (b.transaction_time BETWEEN '"), From.ToString("yyyy-MM-dd hh:mm:ss tt")), "' AND '"), To.ToString("yyyy-MM-dd hh:mm:ss tt")), "') and (b.shop_id="), ShopId), ")  "));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToString(), "Customer", TextCompare: true) == 0)
			{
				empty += " and (b.transaction_entity = 'Customer')";
			}
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable(empty.ToString());
			if (dataTable.Rows.Count > 0)
			{
				return Conversion.Val(dataTable.Rows[0][0].ToString());
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int GetMaxID(string TableName, string ColumnName, int Shop_ID, SqlTransaction trans)
	{
		try
		{
			string text = "";
			text = "Select isnull(Max(" + ColumnName + "),0) + 1 as MaxID from " + TableName + " where shopid = " + Conversions.ToString(Shop_ID);
			DataRow dataRow = new DALReports().ReturnDataRow(text, trans);
			if (dataRow != null)
			{
				return checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0])));
			}
			throw new Exception("Error occured while retrieving new " + TableName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetVoucherCode(string shopCashId, string strcondition = "", string condition = "")
	{
		try
		{
			string empty = string.Empty;
			empty = "select voucher_code_lst from tblshopcashmanagement a inner join tblDefShopOpenBalance b on a.shopcashid = b.sdr_ref_id where a.shopcashid = " + shopCashId;
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			if (dataRow == null)
			{
				return null;
			}
			string empty2 = string.Empty;
			empty2 = dataRow[0].ToString();
			string[] array = empty2.Split(',');
			empty2 = "";
			string[] array2 = array;
			foreach (string text in array2)
			{
				empty2 = empty2 + "'" + text + "',";
			}
			return empty2.Substring(0, checked(empty2.Length - 1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetAccountBalance(int ShopID, DateTime From, DateTime To, string AccountHeadsFieldName, string strFilterCriteria = "")
	{
		string empty = string.Empty;
		try
		{
			empty = " SELECT SUM(tblAccountTransactions.amount) AS [" + AccountHeadsFieldName + "]  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name = '" + AccountHeadsFieldName + "' AND tblAccountTransactions.transaction_time BETWEEN '" + From.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND  '" + To.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  AND tblAccountTransactions.Shop_ID = " + Conversions.ToString(ShopID) + "";
			if ((strFilterCriteria.ToString().Trim().Length > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strFilterCriteria.ToUpper(), "IN FLOW", TextCompare: true) == 0) ? true : false)
			{
				empty += "AND (tblAccountTransactions.amount > 0)";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strFilterCriteria.ToUpper(), "OUT FLOW", TextCompare: true) == 0)
			{
				empty += "AND (tblAccountTransactions.amount < 0)";
			}
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable(empty.ToString());
			if (dataTable.Rows.Count > 0)
			{
				return Conversion.Val(dataTable.Rows[0][0].ToString());
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOSCashDetaiil(int ShopID)
	{
		string empty = string.Empty;
		try
		{
			empty = "SELECT     tblPOSCashManagement.POSCode, tblPOSCashManagement.ShopClosingID, tblPOSCashManagement.Opening [Opening], tblPOSCashManagement.ClosingCash [ClosingCash],   tblPOSCashManagement.CashSubmitted [CashSubmitted],(tblPOSCashManagement.CashCounted + tblPOSCashManagement.CashDifference) [SystemCash], tblPOSCashManagement.CashCounted [PhysicalCash], tblPOSCashManagement.CashSkimmed [CashSkimmed],   tblPOSCashManagement.CashReceived [CashReceived], tblPOSCashManagement.CashDifference [CashDifference]  FROM         tblPOSCashManagement INNER JOIN  tblShopCashManagement ON tblPOSCashManagement.ShopID = tblShopCashManagement.shopid AND tblPOSCashManagement.ShopClosingID = tblShopCashManagement.Shopcashid  WHERE tblPOSCashManagement.ShopID = " + Conversions.ToString(ShopID) + "";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetCashSales(DateTime StartTime, DateTime EndTime, int ShopID, int ShopClosingID)
	{
		string empty = string.Empty;
		double num = 0.0;
		try
		{
			empty = " SELECT  ISNULL(SUM(ISNULL(Cash_amt,0)),0) AS CashSales FROM tblSales INNER JOIN tblPOSCashManagement ON tblSales.shop_id = tblPOSCashManagement.shopid and  POS_Code = POSCode  WHERE tblSales.sale_date <= POSDate AND tblSales.sale_date >= OpeningTime  AND tblSales.shop_id = " + Conversions.ToString(ShopID) + " AND tblPOSCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + " AND isMixSale = 1 ";
			return Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool IsVeryFirstShop(int shopID)
	{
		try
		{
			string strSql = "select count(*) from tblShopCashManagement where shopid  = " + Conversions.ToString(shopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow == null)
			{
				return true;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], 0, TextCompare: true))
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public DateTime LastClosingDate(int shopID)
	{
		try
		{
			DateTime date = CBOCollectionDAL.GetServerDateTime().AddMonths(-1).Date;
			string strSql = "Select max(End_time) [Closing Date] from tblshopcashmanagement where shopid=" + Conversions.ToString(shopID) + " and Close_status=1";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow == null)
			{
				return date;
			}
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Closing Date"])))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow["Closing Date"]), "yyyy-MM-dd"), Strings.Format(date, "yyyy-MM-dd"), TextCompare: true) >= 0)
				{
					return Conversions.ToDate(dataRow["Closing Date"]);
				}
				return date;
			}
			return date;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public object GetGiftCardCashSales(DateTime StartTime, DateTime EndTime, int ShopID, int ShopClosingID)
	{
		string empty = string.Empty;
		double num = 0.0;
		try
		{
			empty = " SELECT  ISNULL(SUM(ISNULL(Cash_amount,0)),0) AS CashSales FROM tblgiftcardledger INNER JOIN tblPOSCashManagement ON tblgiftcardledger.sale_shop_id = tblPOSCashManagement.shopid and  POS_Code = POSCode  WHERE tblgiftcardledger.sale_date <= POSDate AND tblgiftcardledger.sale_date >= OpeningTime  AND tblgiftcardledger.sale_shop_id = " + Conversions.ToString(ShopID) + " AND tblPOSCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + " AND tblgiftcardledger.cash_amount > 0 ";
			num = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object GetGiftCardCCSales(DateTime StartTime, DateTime EndTime, int ShopID, int ShopClosingID)
	{
		string empty = string.Empty;
		double num = 0.0;
		try
		{
			empty = " SELECT  ISNULL(SUM(ISNULL(Card_amt,0)),0) AS CreditCardSale FROM tblgiftcardledger INNER JOIN tblPOSCashManagement ON tblgiftcardledger.sale_shop_id = tblPOSCashManagement.shopid and  POS_Code = POSCode  WHERE tblgiftcardledger.sale_date <= POSDate AND tblgiftcardledger.sale_date >= OpeningTime  AND tblgiftcardledger.sale_shop_id = " + Conversions.ToString(ShopID) + " AND tblPOSCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + " AND tblgiftcardledger.card_amt > 0 ";
			num = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
