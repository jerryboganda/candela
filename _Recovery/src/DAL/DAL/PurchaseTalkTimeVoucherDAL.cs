using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class PurchaseTalkTimeVoucherDAL
{
	[DebuggerNonUserCode]
	public PurchaseTalkTimeVoucherDAL()
	{
	}

	public bool Add(List<PurchaseTalktimeVoucher> objVoucher, SupplierInvoice objGRN)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objVoucher, objGRN, sqlTransaction);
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

	public bool Add(List<PurchaseTalktimeVoucher> objVoucher, SupplierInvoice objGRN, SqlTransaction trans)
	{
		try
		{
			int num = 0;
			CreateLogForTalkTime("Process started.");
			foreach (PurchaseTalktimeVoucher item in objVoucher)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" INSERT INTO tblTalkTimePin(DownloadTime,Active,ProductItemId,Pin,SerialNumber,PurchaseId,EnteredDateTime, EnteredUserId) VALUES( ");
				stringBuilder.AppendLine(" '" + Strings.Format(item.DownloadTime, "yyyy/MM/dd hh:mm:ss tt") + "', '" + Conversions.ToString(item.Active) + "', " + Conversions.ToString(item.ProductItemId) + ", '" + item.Pin + "','" + item.SerialNumber + "', '" + item.PurchaseId + "', Getdate(), " + Conversions.ToString(item.EnteredUserId) + ") ");
				stringBuilder.AppendLine(" Select Ident_Current('tblTalkTimePin') ");
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, stringBuilder.ToString(), null)));
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" INSERT INTO tblTalkTimePin(TalkTimePinId,DownloadTime,Active,ProductItemId,Pin,SerialNumber,PurchaseId,EnteredDateTime, EnteredUserId) VALUES(");
				stringBuilder.AppendLine(" " + Conversions.ToString(num) + ", '" + Strings.Format(item.DownloadTime, "yyyy/MM/dd hh:mm:ss tt") + "', '" + Conversions.ToString(item.Active) + "', " + Conversions.ToString(item.ProductItemId) + ", '" + item.Pin + "','" + item.SerialNumber + "', '" + item.PurchaseId + "', Getdate(), " + Conversions.ToString(item.EnteredUserId) + ") ");
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblTalkTimePin";
				item.ActivityLog.SQL = stringBuilder.ToString();
				item.ActivityLog.FormAction = "Save";
				item.ActivityLog.ShopID = objGRN.shop_id;
				UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
			}
			CreateLogForTalkTime("Pins saved.");
			new GRNDAL().Add(objGRN, trans);
			CreateLogForTalkTime("GRN Saved.");
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool AddTempPins(List<PurchaseTalktimeVoucher> objVoucher)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (PurchaseTalktimeVoucher item in objVoucher)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" INSERT INTO tblTalkTimeTemp(DownloadTime,ProductItemId,Pin,SerialNumber,PurchaseId,EnteredDateTime) VALUES( ");
				stringBuilder.AppendLine(" '" + Strings.Format(item.DownloadTime, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(item.ProductItemId) + ", '" + global::Utility.Utility.SymmetricEncryption.Encrypt(item.Pin, "f") + "','" + item.SerialNumber + "', '" + item.PurchaseId + "', Getdate()) ");
				stringBuilder.AppendLine(" Select Ident_Current('tblTalkTimeTemp') ");
				item.TalkTimePinId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null)));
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
			sqlConnection.Close();
		}
	}

	public bool AddTempPins(PurchaseTalktimeVoucher objVoucher)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = string.Empty;
		if (objVoucher.Pin != null)
		{
			text = global::Utility.Utility.SymmetricEncryption.Encrypt(objVoucher.Pin, "f");
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" INSERT INTO tblTalkTimeTemp(DownloadTime,ProductItemId,Pin,SerialNumber,PurchaseId,EnteredDateTime, responseMessage, value) VALUES( ");
			stringBuilder.AppendLine(" '" + Strings.Format(objVoucher.DownloadTime, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objVoucher.ProductItemId) + ", '" + text + "','" + objVoucher.SerialNumber + "', '" + objVoucher.PurchaseId + "', Getdate(), '" + objVoucher.ResponseMessage + "', '" + objVoucher.Value + "') ");
			stringBuilder.AppendLine(" Select Ident_Current('tblTalkTimeTemp') ");
			objVoucher.TalkTimePinId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null)));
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
			sqlConnection.Close();
		}
	}

	public bool DeleteTempPins(List<PurchaseTalktimeVoucher> objVoucher)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (PurchaseTalktimeVoucher item in objVoucher)
			{
				string text = " Delete from tblTalkTimeTemp where Id = " + Conversions.ToString(item.TalkTimePinId) + " ";
				string commandText = text.ToString();
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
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
			sqlConnection.Close();
		}
	}

	public DataTable GetVendorCode()
	{
		try
		{
			string strSql = " select distinct other_code  from tblDefProducts where len(other_code) > 0 and line_item_id in (select Line_Item_Id from tblDefLineItems where isOneLoadLineItem = 1) ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetOneLoadLineItems()
	{
		try
		{
			string strSql = " select Line_Item_Id, field_Name from tblDefLineItems where isOneLoadLineItem = 1 ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool CreateLogForTalkTime(string logMsg)
	{
		try
		{
			string text = " INSERT INTO tblTalkTimeLog(LogMessage,LogTime) VALUES ('" + logMsg + "', GetDate())  Select Ident_Current('tblTalkTimePin') ";
			SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null);
			bool result = default(bool);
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
