using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class POSCashManagmentDAL
{
	private int MaxID;

	[DebuggerNonUserCode]
	public POSCashManagmentDAL()
	{
	}

	public double GetPOSOpeningCash(string POSCode, int ShopID)
	{
		try
		{
			string strSql = "SELECT     isnull(ClosingCash,0) FROM tblPOSCashManagement WHERE (IsClosed = 1) and POSCode = '" + POSCode + "' AND ShopID = " + Conversions.ToString(ShopID) + " and  (POSDate = (SELECT     MAX(POSDate) AS Date    FROM          tblPOSCashManagement AS tblPOSCashManagement_1  WHERE      (IsClosed = 1) and POSCode = '" + POSCode + "' AND ShopID = " + Conversions.ToString(ShopID) + " ))";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow == null)
			{
				return 0.0;
			}
			double result = 0.0;
			double.TryParse(Conversions.ToString(dataRow[0]), out result);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOSReceivedCash(string POSCode, int ShopID)
	{
		try
		{
			string strSql = "SELECT     ISNULL(SUM(tblPOSCashManagementDetail.Amount), 0) AS Received , tblPOSCashManagement.POSCashManagementID, tblPOSCashManagement.ShopClosingID, Openingtime, POSDate, IsClosed  FROM         tblPOSCashManagement INNER JOIN                       tblPOSCashManagementDetail ON tblPOSCashManagement.POSCashManagementID = tblPOSCashManagementDetail.POSCashManagementID AND           tblPOSCashManagement.ShopID = tblPOSCashManagementDetail.ShopId  WHERE     (tblPOSCashManagementDetail.Type = N'Received') and IsClosed = 0 and   tblPOSCashManagement.POSCode = '" + POSCode + "' and tblPOSCashManagement.ShopID =  " + Conversions.ToString(ShopID) + " Group by tblPOSCashManagement.POSCashManagementID, tblPOSCashManagement.ShopClosingID, Openingtime, POSDate, IsClosed";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetPOSSkimmedCash(string POSCode, int ShopID)
	{
		try
		{
			string strSql = "SELECT     ISNULL(SUM(tblPOSCashManagementDetail.Amount), 0) AS Received FROM         tblPOSCashManagement INNER JOIN                       tblPOSCashManagementDetail ON tblPOSCashManagement.POSCashManagementID = tblPOSCashManagementDetail.POSCashManagementID AND           tblPOSCashManagement.ShopID = tblPOSCashManagementDetail.ShopId  WHERE     (tblPOSCashManagementDetail.Type = N'Skimmed') and IsClosed = 0 and   tblPOSCashManagement.POSCode = '" + POSCode + "' and tblPOSCashManagement.ShopID =  " + Conversions.ToString(ShopID) + " ";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow == null)
			{
				return 0.0;
			}
			double result = 0.0;
			double.TryParse(Conversions.ToString(dataRow[0]), out result);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsPOSOpened(string POSCode, int ShopID)
	{
		try
		{
			object obj = "SELECT     count(*) AS Opened FROM tblPOSCashManagement WHERE     IsClosed = 0 and   tblPOSCashManagement.POSCode = '" + POSCode + "' and tblPOSCashManagement.ShopID = " + Conversions.ToString(ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(obj));
			if (dataRow == null)
			{
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], 0, TextCompare: true))
			{
				return false;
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

	public POSCashManagment ReceiveSkimCash(POSCashManagment objReceiveSkimCash)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			POSCashManagment pOSCashManagment = ReceiveSkimCash(objReceiveSkimCash, sqlTransaction);
			sqlTransaction.Commit();
			POSCashManagment result = default(POSCashManagment);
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
			sqlConnection.Close();
		}
	}

	public POSCashManagment ReceiveSkimCash(POSCashManagment objReceiveSkimCash, SqlTransaction trans)
	{
		checked
		{
			try
			{
				ShopCashManagment openShop = new ShopCashManagmentDAL().GetOpenShop(objReceiveSkimCash.ShopID, trans);
				objReceiveSkimCash.ShopClosingID = (int)Math.Round(openShop.shopcashid);
				objReceiveSkimCash.Detail.ShopClosingID = (int)Math.Round(openShop.shopcashid);
				objReceiveSkimCash = CloseShift(objReceiveSkimCash, trans);
				objReceiveSkimCash.Detail.POSCashManagementDetailID = new ShopCashManagmentDAL().GetMaxID("tblPOSCashManagementDetail", "POSCashManagementDetailID", objReceiveSkimCash.ShopID, trans);
				string text = "INSERT INTO [tblPOSCashManagementDetail] ([POSCashManagementDetailID],[POSCashManagementID],[ShopId],[ShopClosingID],[DetailDate],[Amount] ,[Notes],[Type],Exchange_Rate)  VALUES (" + Conversions.ToString(objReceiveSkimCash.Detail.POSCashManagementDetailID) + ", " + Conversions.ToString(objReceiveSkimCash.PosCashManagementID) + "," + Conversions.ToString(objReceiveSkimCash.ShopID) + "," + Conversions.ToString(objReceiveSkimCash.ShopClosingID) + " ,'" + objReceiveSkimCash.Detail.DetailDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', " + Conversions.ToString(objReceiveSkimCash.Detail.Amount) + " , '" + objReceiveSkimCash.Detail.Notes + "', '" + objReceiveSkimCash.Detail.Type.ToString() + "'," + Conversions.ToString(objReceiveSkimCash.ExchangeRate) + ")";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
				objReceiveSkimCash.ActivityLog.SQLType = "INSERT";
				objReceiveSkimCash.ActivityLog.TableName = "tblPOSCashManagementDetail";
				objReceiveSkimCash.ActivityLog.SQL = text;
				objReceiveSkimCash.ActivityLog.ShopID = objReceiveSkimCash.ShopID;
				UtilityDAL.BuildSQLLog(objReceiveSkimCash.ActivityLog, trans);
				text = "UPDATE [tblPOSCashManagement] SET  ";
				if (objReceiveSkimCash.Detail.Type == POSCashManagmentDetailType.POSCashTypes.Received)
				{
					text = text + " [CashReceived] = isnull([CashReceived],0) + " + Conversions.ToString(objReceiveSkimCash.Detail.Amount);
				}
				else if (objReceiveSkimCash.Detail.Type == POSCashManagmentDetailType.POSCashTypes.Skimmed)
				{
					text = text + " [CashSkimmed] = isnull([CashSkimmed],0) + " + Conversions.ToString(objReceiveSkimCash.Detail.Amount);
				}
				text = text + " WHERE [POSCashManagementID] = " + Conversions.ToString(objReceiveSkimCash.PosCashManagementID) + " and ShopID = " + Conversions.ToString(objReceiveSkimCash.ShopID);
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				objReceiveSkimCash.ActivityLog.SQLType = "UPDATE";
				objReceiveSkimCash.ActivityLog.TableName = "tblPOSCashManagement";
				objReceiveSkimCash.ActivityLog.SQL = text;
				objReceiveSkimCash.ActivityLog.ShopID = objReceiveSkimCash.ShopID;
				UtilityDAL.BuildSQLLog(objReceiveSkimCash.ActivityLog, trans);
				objReceiveSkimCash.ActivityLog.FormAction = "Save";
				objReceiveSkimCash.ActivityLog.LogRef = Conversions.ToString(objReceiveSkimCash.Detail.POSCashManagementDetailID);
				objReceiveSkimCash.ActivityLog.RefType = "POSCashManagementDetailID";
				UtilityDAL.BuildActivityLog(objReceiveSkimCash.ActivityLog, trans);
				return objReceiveSkimCash;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
			}
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="objReceiveSkimCash"></param>
	/// <param name="OfflineShopServer"></param>
	/// <param name="OfflineShopDB"></param>
	/// <returns></returns>
	/// <remarks>''// 03-Jul-2012        R@!                 CR # 3524 Offline POS closing is not being transferred to the shop (server)</remarks>
	public POSCashManagment ReceiveSkimCash(POSCashManagment objReceiveSkimCash, string OfflineShopServer, string OfflineShopDB)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(sqlTransaction.Connection.ConnectionString);
		sqlConnectionStringBuilder.DataSource = OfflineShopServer;
		sqlConnectionStringBuilder.InitialCatalog = OfflineShopDB;
		SqlConnection sqlConnection2 = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
		try
		{
			sqlConnection2.Open();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Error occured while connecting shop server, please check shop server is accessible.\n\n" + ex2.Message, ex2.InnerException);
		}
		SqlTransaction TransShopServer = sqlConnection2.BeginTransaction();
		checked
		{
			try
			{
				ShopCashManagment openShop = new ShopCashManagmentDAL().GetOpenShop(objReceiveSkimCash.ShopID, TransShopServer);
				objReceiveSkimCash.ShopClosingID = (int)Math.Round(openShop.shopcashid);
				objReceiveSkimCash.Detail.ShopClosingID = (int)Math.Round(openShop.shopcashid);
				objReceiveSkimCash = CloseShift(objReceiveSkimCash, sqlTransaction, ref TransShopServer, sqlConnection2);
				objReceiveSkimCash.Detail.POSCashManagementDetailID = new ShopCashManagmentDAL().GetMaxID("tblPOSCashManagementDetail", "POSCashManagementDetailID", objReceiveSkimCash.ShopID, sqlTransaction);
				string text = "INSERT INTO [tblPOSCashManagementDetail] ([POSCashManagementDetailID],[POSCashManagementID],[ShopId],[ShopClosingID],[DetailDate],[Amount] ,[Notes],[Type],Exchange_Rate)  VALUES (" + Conversions.ToString(objReceiveSkimCash.Detail.POSCashManagementDetailID) + ", " + Conversions.ToString(objReceiveSkimCash.PosCashManagementID) + "," + Conversions.ToString(objReceiveSkimCash.ShopID) + "," + Conversions.ToString(objReceiveSkimCash.ShopClosingID) + " ,'" + objReceiveSkimCash.Detail.DetailDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', " + Conversions.ToString(objReceiveSkimCash.Detail.Amount) + " , '" + objReceiveSkimCash.Detail.Notes + "', '" + objReceiveSkimCash.Detail.Type.ToString() + "'," + Conversions.ToString(objReceiveSkimCash.ExchangeRate) + ")";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				objReceiveSkimCash.ActivityLog.SQLType = "INSERT";
				objReceiveSkimCash.ActivityLog.TableName = "tblPOSCashManagementDetail";
				objReceiveSkimCash.ActivityLog.SQL = text;
				objReceiveSkimCash.ActivityLog.ShopID = objReceiveSkimCash.ShopID;
				UtilityDAL.BuildSQLLog(objReceiveSkimCash.ActivityLog, sqlTransaction);
				text = "UPDATE [tblPOSCashManagement] SET  ";
				if (objReceiveSkimCash.Detail.Type == POSCashManagmentDetailType.POSCashTypes.Received)
				{
					text = text + " [CashReceived] = isnull([CashReceived],0) + " + Conversions.ToString(objReceiveSkimCash.Detail.Amount);
				}
				else if (objReceiveSkimCash.Detail.Type == POSCashManagmentDetailType.POSCashTypes.Skimmed)
				{
					text = text + " [CashSkimmed] = isnull([CashSkimmed],0) + " + Conversions.ToString(objReceiveSkimCash.Detail.Amount);
				}
				text = text + " WHERE [POSCashManagementID] = " + Conversions.ToString(objReceiveSkimCash.PosCashManagementID) + " and ShopID = " + Conversions.ToString(objReceiveSkimCash.ShopID);
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				objReceiveSkimCash.ActivityLog.SQLType = "UPDATE";
				objReceiveSkimCash.ActivityLog.TableName = "tblPOSCashManagement";
				objReceiveSkimCash.ActivityLog.SQL = text;
				objReceiveSkimCash.ActivityLog.ShopID = objReceiveSkimCash.ShopID;
				UtilityDAL.BuildSQLLog(objReceiveSkimCash.ActivityLog, sqlTransaction);
				objReceiveSkimCash.ActivityLog.FormAction = "Save";
				objReceiveSkimCash.ActivityLog.LogRef = Conversions.ToString(objReceiveSkimCash.Detail.POSCashManagementDetailID);
				objReceiveSkimCash.ActivityLog.RefType = "POSCashManagementDetailID";
				UtilityDAL.BuildActivityLog(objReceiveSkimCash.ActivityLog, sqlTransaction);
				TransShopServer?.Commit();
				sqlTransaction.Commit();
				return objReceiveSkimCash;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				TransShopServer?.Rollback();
				sqlTransaction.Rollback();
				throw ex4;
			}
			finally
			{
				if (sqlConnection2.State == ConnectionState.Open)
				{
					sqlConnection2.Close();
				}
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
			}
		}
	}

	public POSCashManagment CloseShift(POSCashManagment objCloseShift, SqlTransaction trans)
	{
		try
		{
			string strSql = "select isnull(POSCashManagementID,0) from tblPOSCashManagement  WHERE     IsClosed = 0 and   tblPOSCashManagement.POSCode = '" + objCloseShift.POSCode + "' and tblPOSCashManagement.ShopID = " + Conversions.ToString(objCloseShift.ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
			if (dataRow != null)
			{
				string s = Conversions.ToString(dataRow[0]);
				POSCashManagment pOSCashManagment = objCloseShift;
				int result = pOSCashManagment.PosCashManagementID;
				int.TryParse(s, out result);
				pOSCashManagment.PosCashManagementID = result;
				return objCloseShift;
			}
			objCloseShift.PosCashManagementID = new ShopCashManagmentDAL().GetMaxID("tblPOSCashManagement", "POSCashManagementID", objCloseShift.ShopID, trans);
			strSql = "select max(posdate) from tblPOSCashManagement where isclosed=1 and Shopid = " + Conversions.ToString(objCloseShift.ShopID) + " and POSCode = '" + objCloseShift.POSCode + "'";
			dataRow = new DALReports().ReturnDataRow(strSql, trans);
			ShopCashManagment openShop = new ShopCashManagmentDAL().GetOpenShop(objCloseShift.ShopID, trans);
			if (dataRow != null)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					string s2 = dataRow[0].ToString();
					POSCashManagment pOSCashManagment = objCloseShift;
					DateTime result2 = pOSCashManagment.OpeningTime;
					DateTime.TryParse(s2, out result2);
					pOSCashManagment.OpeningTime = result2;
					objCloseShift.OpeningTime = objCloseShift.OpeningTime.AddSeconds(1.0);
				}
				else
				{
					objCloseShift.OpeningTime = (DateTime)openShop.starttime;
				}
			}
			else
			{
				objCloseShift.OpeningTime = (DateTime)openShop.starttime;
			}
			strSql = "INSERT INTO [tblPOSCashManagement]  ([POSCashManagementID],[ShopID],[ShopClosingID],[POSCode],[POSDate],[CashCounted],[CashSubmitted],[ClosingCash] ,[Notes],[IsClosed],[OpeningTime],[UserID], Opening, Exchange_Rate)  VALUES (" + Conversions.ToString(objCloseShift.PosCashManagementID) + ", " + Conversions.ToString(objCloseShift.ShopID) + ", " + Conversions.ToString(objCloseShift.ShopClosingID) + ",'" + objCloseShift.POSCode + "','" + objCloseShift.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(objCloseShift.CashCounted) + " , " + Conversions.ToString(objCloseShift.CashSubmitted) + " ," + Conversions.ToString(objCloseShift.ClosingCash) + " , '" + objCloseShift.Notes + "'," + Conversions.ToString(Convert.ToByte(objCloseShift.IsClosed)) + " ,'" + objCloseShift.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(objCloseShift.UserID) + " , " + Conversions.ToString(objCloseShift.Opening) + ", " + Conversions.ToString(objCloseShift.ExchangeRate) + ")";
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			objCloseShift.ActivityLog.SQLType = "INSERT";
			objCloseShift.ActivityLog.TableName = "tblPOSCashManagement";
			objCloseShift.ActivityLog.SQL = strSql;
			objCloseShift.ActivityLog.ShopID = objCloseShift.ShopID;
			UtilityDAL.BuildSQLLog(objCloseShift.ActivityLog, trans);
			objCloseShift.ActivityLog.FormAction = "Save";
			objCloseShift.ActivityLog.LogRef = Conversions.ToString(objCloseShift.PosCashManagementID);
			objCloseShift.ActivityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(objCloseShift.ActivityLog, trans);
			return objCloseShift;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public POSCashManagment CloseShift(POSCashManagment objCloseShift, SqlTransaction trans, ref SqlTransaction TransShopServer, SqlConnection ShopServerConnection)
	{
		try
		{
			string strSql = "select isnull(POSCashManagementID,0) from tblPOSCashManagement  WHERE     IsClosed = 0 and   tblPOSCashManagement.POSCode = '" + objCloseShift.POSCode + "' and tblPOSCashManagement.ShopID = " + Conversions.ToString(objCloseShift.ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
			if (dataRow != null)
			{
				string s = Conversions.ToString(dataRow[0]);
				POSCashManagment pOSCashManagment = objCloseShift;
				int result = pOSCashManagment.PosCashManagementID;
				int.TryParse(s, out result);
				pOSCashManagment.PosCashManagementID = result;
				return objCloseShift;
			}
			if (TransShopServer == null)
			{
				try
				{
					ShopServerConnection.Open();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw new Exception("Error occured while connecting shop server, please check shop server is accessible.\n\n" + ex2.Message, ex2.InnerException);
				}
				TransShopServer = ShopServerConnection.BeginTransaction();
			}
			objCloseShift.PosCashManagementID = new ShopCashManagmentDAL().GetMaxID("tblPOSCashManagement", "POSCashManagementID", objCloseShift.ShopID, TransShopServer);
			strSql = "select max(posdate) from tblPOSCashManagement where isclosed=1 and Shopid = " + Conversions.ToString(objCloseShift.ShopID) + " and POSCode = '" + objCloseShift.POSCode + "'";
			dataRow = new DALReports().ReturnDataRow(strSql, TransShopServer);
			ShopCashManagment openShop = new ShopCashManagmentDAL().GetOpenShop(objCloseShift.ShopID, TransShopServer);
			if (dataRow != null)
			{
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					string s2 = dataRow[0].ToString();
					POSCashManagment pOSCashManagment = objCloseShift;
					DateTime result2 = pOSCashManagment.OpeningTime;
					DateTime.TryParse(s2, out result2);
					pOSCashManagment.OpeningTime = result2;
					objCloseShift.OpeningTime = objCloseShift.OpeningTime.AddSeconds(1.0);
				}
				else
				{
					objCloseShift.OpeningTime = (DateTime)openShop.starttime;
				}
			}
			else
			{
				objCloseShift.OpeningTime = (DateTime)openShop.starttime;
			}
			strSql = "INSERT INTO [tblPOSCashManagement]  ([POSCashManagementID],[ShopID],[ShopClosingID],[POSCode],[POSDate],[CashCounted],[CashSubmitted],[ClosingCash] ,[Notes],[IsClosed],[OpeningTime],[UserID], Opening, Exchange_Rate)  VALUES (" + Conversions.ToString(objCloseShift.PosCashManagementID) + ", " + Conversions.ToString(objCloseShift.ShopID) + ", " + Conversions.ToString(objCloseShift.ShopClosingID) + ",'" + objCloseShift.POSCode + "','" + objCloseShift.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(objCloseShift.CashCounted) + " , " + Conversions.ToString(objCloseShift.CashSubmitted) + " ," + Conversions.ToString(objCloseShift.ClosingCash) + " , '" + objCloseShift.Notes + "'," + Conversions.ToString(Convert.ToByte(objCloseShift.IsClosed)) + " ,'" + objCloseShift.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(objCloseShift.UserID) + " , " + Conversions.ToString(objCloseShift.Opening) + ", " + Conversions.ToString(objCloseShift.ExchangeRate) + ")";
			SqlTransaction trans2 = TransShopServer;
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText, null, ref RecrodAffected);
			objCloseShift.ActivityLog.SQLType = "INSERT";
			objCloseShift.ActivityLog.TableName = "tblPOSCashManagement";
			objCloseShift.ActivityLog.SQL = strSql;
			objCloseShift.ActivityLog.ShopID = objCloseShift.ShopID;
			UtilityDAL.BuildSQLLog(objCloseShift.ActivityLog, TransShopServer);
			objCloseShift.ActivityLog.FormAction = "Save";
			objCloseShift.ActivityLog.LogRef = Conversions.ToString(objCloseShift.PosCashManagementID);
			objCloseShift.ActivityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(objCloseShift.ActivityLog, TransShopServer);
			string commandText2 = strSql;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			objCloseShift.ActivityLog.SQLType = "INSERT";
			objCloseShift.ActivityLog.TableName = "tblPOSCashManagement";
			objCloseShift.ActivityLog.SQL = strSql;
			objCloseShift.ActivityLog.ShopID = objCloseShift.ShopID;
			UtilityDAL.BuildSQLLog(objCloseShift.ActivityLog, trans);
			objCloseShift.ActivityLog.FormAction = "Save";
			objCloseShift.ActivityLog.LogRef = Conversions.ToString(objCloseShift.PosCashManagementID);
			objCloseShift.ActivityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(objCloseShift.ActivityLog, trans);
			return objCloseShift;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="objClosing"></param>
	/// <param name="trans"></param>
	/// <param name="ShopServerTransaction"></param>
	/// <returns></returns>
	/// <remarks>''// 03-Jul-2012        R@!                 CR # 3524 Offline POS closing is not being transferred to the shop (server)</remarks>
	public bool TransferClosingDetails(POSCashManagment objClosing, SqlTransaction trans, SqlTransaction ShopServerTransaction)
	{
		try
		{
			string strSql = "select [POSCashManagementDetailID],[POSCashManagementID],[ShopId],[ShopClosingID],[DetailDate],[Amount] ,[Notes],[Type],Exchange_Rate from tblPOSCashManagementDetail where ShopId=" + Conversions.ToString(objClosing.ShopID) + " and POSCashManagementID =" + Conversions.ToString(objClosing.PosCashManagementID);
			DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = row;
				int maxID = new ShopCashManagmentDAL().GetMaxID("tblPOSCashManagementDetail", "POSCashManagementDetailID", objClosing.ShopID, ShopServerTransaction);
				string text = "INSERT INTO [tblPOSCashManagementDetail] ([POSCashManagementDetailID],[POSCashManagementID],[ShopId],[ShopClosingID],[DetailDate],[Amount] ,[Notes],[Type],Exchange_Rate)  VALUES (" + Conversions.ToString(maxID) + ", " + dataRow2["POSCashManagementID"].ToString() + "," + dataRow2["ShopId"].ToString() + "," + dataRow2["ShopClosingId"].ToString() + " ,'" + Conversions.ToDate(dataRow2["DetailDate"].ToString()).ToString("yyyy-MM-dd hh:mm:ss tt") + "', " + Conversions.ToString(Conversion.Val(dataRow2["Amount"].ToString())) + " , '" + dataRow2["Notes"].ToString() + "', '" + dataRow2["Type"].ToString() + "'," + dataRow2["Exchange_Rate"].ToString() + ")";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(ShopServerTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				ActivityLog activityLog = objClosing.ActivityLog;
				activityLog.SQLType = "INSERT";
				activityLog.TableName = "tblPOSCashManagementDetail";
				activityLog.SQL = text;
				activityLog.ShopID = objClosing.ShopID;
				UtilityDAL.BuildSQLLog(activityLog, ShopServerTransaction);
				text = "UPDATE [tblPOSCashManagement] SET  ";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow2["Type"].ToString(), POSCashManagmentDetailType.POSCashTypes.Received.ToString(), TextCompare: true) == 0)
				{
					text = text + " [CashReceived] = isnull([CashReceived],0) + " + dataRow2["Amount"].ToString();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow2["Type"].ToString(), POSCashManagmentDetailType.POSCashTypes.Skimmed.ToString(), TextCompare: true) == 0)
				{
					text = text + " [CashSkimmed] = isnull([CashSkimmed],0) + " + dataRow2["Amount"].ToString();
				}
				text = text + " WHERE [POSCashManagementID] = " + dataRow2["POSCashManagementID"].ToString() + " and ShopID = " + Conversions.ToString(objClosing.ShopID);
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(ShopServerTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tblPOSCashManagement";
				activityLog.SQL = text;
				activityLog.ShopID = objClosing.ShopID;
				UtilityDAL.BuildSQLLog(activityLog, ShopServerTransaction);
				activityLog.FormAction = "Save";
				activityLog.LogRef = Conversions.ToString(maxID);
				activityLog.RefType = "POSCashManagementDetailID";
				UtilityDAL.BuildActivityLog(activityLog, ShopServerTransaction);
				dataRow2 = null;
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

	public DataTable GetClosingCashInTills(int ShopClosingID, int ShopID)
	{
		try
		{
			string strSql = "   SELECT     POSCashManagementID [Closing No] , tblposcashmanagement.POSCode,  OpeningTime [Opening Time],  tblposcashmanagement.posdate as [Closing Time], ClosingCash, tblposcashmanagement.ShopClosingID  , tblposcashmanagement.shopid FROM tblPOSCashManagement  inner join   (   select max(POSDate) as Dates , posCode , ShopClosingID , ShopID  from tblposcashmanagement   where(ShopID = " + Conversions.ToString(ShopID) + " And ShopClosingID = " + Conversions.ToString(ShopClosingID) + ")   group by posCode , ShopClosingID , Shopid  having max(POSDate) >= (Select Max(Start_time) from tblshopcashmanagement where shopid = " + Conversions.ToString(ShopID) + " AND SHOPClosingID = " + Conversions.ToString(ShopClosingID) + " )  ) as D on tblposcashmanagement.ShopID = d.shopid and tblposcashmanagement.ShopClosingiD = d.ShopClosingID  and tblposcashmanagement.poscode = d.poscode   and tblposcashmanagement.posDate = d.dates         where(tblposcashmanagement.ShopID = " + Conversions.ToString(ShopID) + " And tblposcashmanagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + ")  Order by POSCode asc ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetClosingCashInTills(int ShopClosingID, int ShopID, DateTime UpTo)
	{
		try
		{
			string strSql = "   SELECT     POSCashManagementID [Closing No] , tblposcashmanagement.POSCode,  OpeningTime [Opening Time],  tblposcashmanagement.posdate as [Closing Time], ClosingCash, tblposcashmanagement.ShopClosingID  , tblposcashmanagement.shopid FROM tblPOSCashManagement  inner join   (   select max(POSDate) as Dates , posCode , ShopClosingID , ShopID  from tblposcashmanagement   where(ShopID = " + Conversions.ToString(ShopID) + " And ShopClosingID = " + Conversions.ToString(ShopClosingID) + ") and IsClosed = 1 and posDate <='" + UpTo.ToString("yyyy-MM-dd hh:mm:ss tt") + "' group by posCode , ShopClosingID , Shopid  having max(POSDate) >= (Select Max(Start_time) from tblshopcashmanagement where shopid = " + Conversions.ToString(ShopID) + " AND SHOPClosingID = " + Conversions.ToString(ShopClosingID) + " )  ) as D on tblposcashmanagement.ShopID = d.shopid and tblposcashmanagement.ShopClosingiD = d.ShopClosingID  and tblposcashmanagement.poscode = d.poscode   and tblposcashmanagement.posDate = d.dates         where(tblposcashmanagement.ShopID = " + Conversions.ToString(ShopID) + " And tblposcashmanagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + ")  and IsClosed = 1 and posDate <='" + UpTo.ToString("yyyy-MM-dd hh:mm:ss tt") + "' Order by POSCode asc ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetCashToPOS(int ShopClosingID, int ShopID)
	{
		try
		{
			string strSql = " SELECT  tblPOSCashManagementDetail.POSCashManagementID As [Closing No] ,  tblPOSCashManagement.POSCode , tblPOSCashManagementDetail.Amount , tblPOSCashManagement.OpeningTime AS [Opening Time], tblPOSCashManagement.POSDate AS [Closing Time]    FROM         tblPOSCashManagement INNER JOIN  tblPOSCashManagementDetail ON tblPOSCashManagement.POSCashManagementID = tblPOSCashManagementDetail.POSCashManagementID AND   tblPOSCashManagement.ShopID = tblPOSCashManagementDetail.ShopId   WHERE     (tblPOSCashManagement.ShopID = " + Conversions.ToString(ShopID) + ") AND    (tblPOSCashManagementDetail.Type = N'Received') AND (tblPOSCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + "  )   ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	/// <summary>
	///  CR # 4893, this function is written to get CashToPOS of closed pos up to specific time
	///  </summary>
	/// <param name="ShopClosingID"></param>
	/// <param name="ShopID"></param>
	/// <param name="UpTo"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetCashToPOS(int ShopClosingID, int ShopID, DateTime UpTo)
	{
		try
		{
			string strSql = " SELECT  tblPOSCashManagementDetail.POSCashManagementID As [Closing No] ,  tblPOSCashManagement.POSCode , tblPOSCashManagementDetail.Amount , tblPOSCashManagement.OpeningTime AS [Opening Time], tblPOSCashManagement.POSDate AS [Closing Time]    FROM         tblPOSCashManagement INNER JOIN  tblPOSCashManagementDetail ON tblPOSCashManagement.POSCashManagementID = tblPOSCashManagementDetail.POSCashManagementID AND   tblPOSCashManagement.ShopID = tblPOSCashManagementDetail.ShopId   WHERE     (tblPOSCashManagement.ShopID = " + Conversions.ToString(ShopID) + ") AND    (tblPOSCashManagementDetail.Type = N'Received') AND (tblPOSCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + "  ) and IsClosed = 1 and POSDate <= '" + UpTo.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOSSubmittedCash(int ShopClosingID, int ShopID)
	{
		try
		{
			string strSql = "SELECT POSCashManagementID As [Closing No] , POSCode, CashSubmitted , OpeningTime AS [Opening Time],POSDate AS [Closing Time]  FROM tblPOSCashManagement where ShopClosingID = " + Conversions.ToString(ShopClosingID) + " and ShopID  = " + Conversions.ToString(ShopID);
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOSSubmittedCash(int ShopClosingID, int ShopID, DateTime UpTo)
	{
		try
		{
			string strSql = "SELECT POSCashManagementID As [Closing No] , POSCode, CashSubmitted , OpeningTime AS [Opening Time],POSDate AS [Closing Time]  FROM tblPOSCashManagement where ShopClosingID = " + Conversions.ToString(ShopClosingID) + " and ShopID  = " + Conversions.ToString(ShopID) + " and IsClosed = 1 and posDate <='" + UpTo.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetSkimmedCash(int ShopClosingID, int ShopID)
	{
		try
		{
			string strSql = "SELECT   tblPOSCashManagementDetail.POSCashManagementID As [Closing No] ,   tblPOSCashManagement.POSCode , tblPOSCashManagementDetail.Amount , tblPOSCashManagement.OpeningTime AS [Opening Time], tblPOSCashManagement.POSDate AS [Closing Time]   FROM         tblPOSCashManagement INNER JOIN  tblPOSCashManagementDetail ON tblPOSCashManagement.POSCashManagementID = tblPOSCashManagementDetail.POSCashManagementID AND   tblPOSCashManagement.ShopID = tblPOSCashManagementDetail.ShopId   WHERE     (tblPOSCashManagement.ShopID = " + Conversions.ToString(ShopID) + ") AND    (tblPOSCashManagementDetail.Type = N'Skimmed') AND (tblPOSCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + "  )   ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	/// <summary>
	///  CR # 4893
	///  </summary>
	/// <param name="ShopClosingID"></param>
	/// <param name="ShopID"></param>
	/// <param name="UpTo"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetSkimmedCash(int ShopClosingID, int ShopID, DateTime UpTo)
	{
		try
		{
			string strSql = "SELECT   tblPOSCashManagementDetail.POSCashManagementID As [Closing No] ,   tblPOSCashManagement.POSCode , tblPOSCashManagementDetail.Amount , tblPOSCashManagement.OpeningTime AS [Opening Time], tblPOSCashManagement.POSDate AS [Closing Time]   FROM         tblPOSCashManagement INNER JOIN  tblPOSCashManagementDetail ON tblPOSCashManagement.POSCashManagementID = tblPOSCashManagementDetail.POSCashManagementID AND   tblPOSCashManagement.ShopID = tblPOSCashManagementDetail.ShopId   WHERE     (tblPOSCashManagement.ShopID = " + Conversions.ToString(ShopID) + ") AND    (tblPOSCashManagementDetail.Type = N'Skimmed') AND (tblPOSCashManagement.ShopClosingID = " + Conversions.ToString(ShopClosingID) + "  )    and IsClosed = 1 and posDate <='" + UpTo.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetCashDifferenceAtTills(object ShopClosingID, object ShopID)
	{
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT   POSCashManagementID As [Closing No] ,  POSCode, CashDifference as CashDiff , OpeningTime AS [Opening Time],POSDate AS [Closing Time] , IsClosed  FROM         tblPOSCashManagement WHERE     (ShopID =", ShopID), ") AND (ShopClosingID = "), ShopClosingID), ") "));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetCashDifferenceAtTills(int ShopClosingID, int ShopID, DateTime UpTo)
	{
		try
		{
			string strSql = " SELECT   POSCashManagementID As [Closing No] ,  POSCode, CashDifference as CashDiff , OpeningTime AS [Opening Time],POSDate AS [Closing Time] , IsClosed  FROM         tblPOSCashManagement WHERE     (ShopID =" + Conversions.ToString(ShopID) + ") AND (ShopClosingID = " + Conversions.ToString(ShopClosingID) + ") and IsClosed = 1 and posDate <='" + UpTo.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	/// <summary>
	///  CR  # 4872 this function written because we need to call this function from shop closing to save shop closing and pos closing with same transaction
	///  </summary>
	/// <param name="objClosing"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public object UpdateShiftClosing(POSCashManagment objClosing)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			UpdateShiftClosing(objClosing, sqlTransaction);
			sqlTransaction.Commit();
			object result = default(object);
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
			sqlConnection.Close();
		}
	}

	public object UpdateShiftClosing(POSCashManagment objClosing, SqlTransaction trans)
	{
		try
		{
			new OfflinePOSConfigDAL().CheckPendingSalesBeforeClosings(objClosing.POSCode, DateTime.MinValue);
			string text = "UPDATE [tblPOSCashManagement] SET  [POSDate] = '" + objClosing.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ,[CashCounted] = " + Conversions.ToString(objClosing.CashCounted) + " ,[CashSubmitted] = " + Conversions.ToString(objClosing.CashSubmitted) + " ,[ClosingCash] = " + Conversions.ToString(objClosing.ClosingCash) + " ,[Notes] = '" + objClosing.Notes + "' ,[IsClosed] = " + Conversions.ToString(Convert.ToByte(objClosing.IsClosed)) + " ,[NetSales] = " + Conversions.ToString(objClosing.NetSales) + " ,[CashDifference] = " + Conversions.ToString(objClosing.CashDifference) + " ,[UserID] = " + Conversions.ToString(objClosing.UserID) + " ,[CashSkimmed] = " + Conversions.ToString(objClosing.CashSkimmed) + " ,[CashReceived] = " + Conversions.ToString(objClosing.CashReceived) + " WHERE [POSCashManagementID] = " + Conversions.ToString(objClosing.PosCashManagementID) + " and ShopID = " + Conversions.ToString(objClosing.ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			objClosing.ActivityLog.SQLType = "UPDATE";
			objClosing.ActivityLog.TableName = "tblPOSCashManagement";
			objClosing.ActivityLog.SQL = text;
			objClosing.ActivityLog.ShopID = objClosing.ShopID;
			UtilityDAL.BuildSQLLog(objClosing.ActivityLog, trans);
			MaxID = new DALReports().GetMaxID("tblPosOpeningBalance", "pos_open_balance_id", objClosing.ShopID, trans);
			text = " Insert into tblPosOpeningBalance (pos_open_balance_id , Dated, Opening_Balance, shop_id, Physical_Cash, Cash_Difference, closing_balance, comments, transaction_time, Pos_name, Pos_Ref_no, System_cash )  values (" + Conversions.ToString(MaxID) + ", '" + objClosing.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(objClosing.Opening) + "," + Conversions.ToString(objClosing.ShopID) + "," + Conversions.ToString(objClosing.CashCounted) + "," + Conversions.ToString(objClosing.CashDifference) + "," + Conversions.ToString(objClosing.ClosingCash) + ",'','" + objClosing.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + objClosing.POSCode + "','" + Conversions.ToString(objClosing.PosCashManagementID) + "'," + Conversions.ToString(objClosing.NetSales) + ")";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			objClosing.ActivityLog.SQLType = "INSERT";
			objClosing.ActivityLog.TableName = "tblPosOpeningBalance";
			objClosing.ActivityLog.SQL = text;
			objClosing.ActivityLog.ShopID = objClosing.ShopID;
			UtilityDAL.BuildSQLLog(objClosing.ActivityLog, trans);
			objClosing.ActivityLog.FormAction = "UPDATE";
			objClosing.ActivityLog.LogRef = Conversions.ToString(objClosing.PosCashManagementID);
			objClosing.ActivityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(objClosing.ActivityLog, trans);
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public object UpdateShiftClosing(POSCashManagment objClosing, string OfflineShopServer, string OfflineShopDB)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(sqlConnection.ConnectionString);
		sqlConnectionStringBuilder.DataSource = OfflineShopServer;
		sqlConnectionStringBuilder.InitialCatalog = OfflineShopDB;
		SqlConnection sqlConnection2 = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		SqlTransaction sqlTransaction2 = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				sqlConnection2.Open();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw new Exception("Error occured while connecting shop server, please check shop server is accessible.\n\n" + ex2.Message, ex2.InnerException);
			}
			sqlTransaction2 = sqlConnection2.BeginTransaction();
			TransferClosingDetails(objClosing, sqlTransaction, sqlTransaction2);
			string text = "UPDATE [tblPOSCashManagement] SET  [POSDate] = '" + objClosing.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ,[CashCounted] = " + Conversions.ToString(objClosing.CashCounted) + " ,[CashSubmitted] = " + Conversions.ToString(objClosing.CashSubmitted) + " ,[ClosingCash] = " + Conversions.ToString(objClosing.ClosingCash) + " ,[Notes] = '" + objClosing.Notes + "' ,[IsClosed] = " + Conversions.ToString(Convert.ToByte(objClosing.IsClosed)) + " ,[NetSales] = " + Conversions.ToString(objClosing.NetSales) + " ,[CashDifference] = " + Conversions.ToString(objClosing.CashDifference) + " ,[UserID] = " + Conversions.ToString(objClosing.UserID) + " ,[CashSkimmed] = " + Conversions.ToString(objClosing.CashSkimmed) + " ,[CashReceived] = " + Conversions.ToString(objClosing.CashReceived) + " WHERE [POSCashManagementID] = " + Conversions.ToString(objClosing.PosCashManagementID) + " and ShopID = " + Conversions.ToString(objClosing.ShopID);
			SqlTransaction trans = sqlTransaction2;
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			objClosing.ActivityLog.SQLType = "UPDATE";
			objClosing.ActivityLog.TableName = "tblPOSCashManagement";
			objClosing.ActivityLog.SQL = text;
			objClosing.ActivityLog.ShopID = objClosing.ShopID;
			UtilityDAL.BuildSQLLog(objClosing.ActivityLog, sqlTransaction2);
			SqlTransaction trans2 = sqlTransaction;
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
			objClosing.ActivityLog.SQLType = "UPDATE";
			objClosing.ActivityLog.TableName = "tblPOSCashManagement";
			objClosing.ActivityLog.SQL = text;
			objClosing.ActivityLog.ShopID = objClosing.ShopID;
			UtilityDAL.BuildSQLLog(objClosing.ActivityLog, sqlTransaction);
			MaxID = new DALReports().GetMaxID("tblPosOpeningBalance", "pos_open_balance_id", objClosing.ShopID, sqlTransaction2);
			text = " Insert into tblPosOpeningBalance (pos_open_balance_id , Dated, Opening_Balance, shop_id, Physical_Cash, Cash_Difference, closing_balance, comments, transaction_time, Pos_name, Pos_Ref_no, System_cash )  values (" + Conversions.ToString(MaxID) + ", '" + objClosing.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(objClosing.Opening) + "," + Conversions.ToString(objClosing.ShopID) + "," + Conversions.ToString(objClosing.CashCounted) + "," + Conversions.ToString(objClosing.CashDifference) + "," + Conversions.ToString(objClosing.ClosingCash) + ",'','" + objClosing.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "','" + objClosing.POSCode + "'," + Conversions.ToString(objClosing.PosCashManagementID) + "," + Conversions.ToString(objClosing.NetSales) + ")";
			SqlTransaction trans3 = sqlTransaction2;
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
			objClosing.ActivityLog.SQLType = "INSERT";
			objClosing.ActivityLog.TableName = "tblPosOpeningBalance";
			objClosing.ActivityLog.SQL = text;
			objClosing.ActivityLog.ShopID = objClosing.ShopID;
			UtilityDAL.BuildSQLLog(objClosing.ActivityLog, sqlTransaction2);
			objClosing.ActivityLog.FormAction = "UPDATE";
			objClosing.ActivityLog.LogRef = Conversions.ToString(objClosing.PosCashManagementID);
			objClosing.ActivityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(objClosing.ActivityLog, sqlTransaction2);
			SqlTransaction trans4 = sqlTransaction;
			string commandText4 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText4, null, ref RecrodAffected);
			objClosing.ActivityLog.SQLType = "INSERT";
			objClosing.ActivityLog.TableName = "tblPosOpeningBalance";
			objClosing.ActivityLog.SQL = text;
			objClosing.ActivityLog.ShopID = objClosing.ShopID;
			UtilityDAL.BuildSQLLog(objClosing.ActivityLog, sqlTransaction);
			objClosing.ActivityLog.FormAction = "UPDATE";
			objClosing.ActivityLog.LogRef = Conversions.ToString(objClosing.PosCashManagementID);
			objClosing.ActivityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(objClosing.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			sqlTransaction2.Commit();
			object result = default(object);
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction2?.Rollback();
			sqlTransaction?.Rollback();
			throw ex4;
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			if (sqlConnection2.State == ConnectionState.Open)
			{
				sqlConnection2.Close();
			}
		}
	}

	public bool IsAnyPOSOpened(int ShopClosingID, int ShopID)
	{
		string text = "";
		SqlDataReader sqlDataReader = default(SqlDataReader);
		try
		{
			text = "Select * From tblPOSCashManagement where ShopID=" + Conversions.ToString(ShopID) + " AND ShopClosingId=" + Conversions.ToString(ShopClosingID) + "";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["IsClosed"].ToString(), "False", TextCompare: true) == 0)
					{
						return false;
					}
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
		finally
		{
			sqlDataReader.Close();
		}
	}

	public DataSet GetAllRecords(string filter = "")
	{
		try
		{
			string text = "SELECT POSCashManagementID AS [Closing No], ShopID, ShopClosingID, POSCode AS POS, POSDate AS [Closing Date], CashCounted AS [Cash Counted], CashSubmitted AS [Cash Submitted], ClosingCash AS [Closing Cash], Notes, IsClosed AS Closed, NetSales AS [Net Sales], Opening, OpeningTime AS [Opening Date], (SELECT SUM(Amount) FROM tblPOSCashManagementDetail WHERE POSCashManagementID = tblPOSCashManagement.POSCashManagementID AND ShopID = tblPOSCashManagement.ShopID AND Type = 'Skimmed') AS [Cash Skimmed], (SELECT SUM(Amount) FROM tblPOSCashManagementDetail WHERE POSCashManagementID = tblPOSCashManagement.POSCashManagementID AND ShopID = tblPOSCashManagement.ShopID AND Type = 'Received') AS [Cash Received], CashDifference AS [Cash Difference], tblPOSCashManagement.UserID AS [User ID], TblSecurityUser.User_name AS [User Name] FROM tblPOSCashManagement INNER JOIN TblSecurityUser ON tblPOSCashManagement.UserID = TblSecurityUser.User_id";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(filter, string.Empty, TextCompare: true) != 0)
			{
				text += filter;
			}
			text += " ORDER BY  tblPOSCashManagement.ShopID DESC , POSDate Desc";
			DataTable dataTable = new DALReports().GetDataTable(text);
			dataTable.TableName = "Shift Closing";
			DataSet dataSet = new DataSet("POSCashManagement");
			dataSet.Tables.Add(dataTable);
			string text2 = string.Empty;
			foreach (DataRow row in dataTable.Rows)
			{
				text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text2, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(",", row[0]))) : Conversions.ToString(row[0]));
			}
			int num = 0;
			if (text2.Length == 0)
			{
				text2 = Conversions.ToString(0);
			}
			else
			{
				num = Conversions.ToInteger(dataTable.Rows[0][1]);
			}
			text = "SELECT     POSCashManagementDetailID, POSCashManagementID, ShopId, ShopClosingID, DetailDate, Amount, Notes, Type FROM tblPOSCashManagementDetail where Type = 'Received' and POSCashManagementID in (" + text2 + ") and ShopID =" + Conversions.ToString(num);
			DataTable dataTable2 = new DALReports().GetDataTable(text);
			dataTable2.TableName = "Cash Received";
			text = "SELECT     POSCashManagementDetailID, POSCashManagementID, ShopId, ShopClosingID, DetailDate, Amount, Notes, Type FROM tblPOSCashManagementDetail where Type = 'Skimmed' and POSCashManagementID in (" + text2 + ") and ShopID =" + Conversions.ToString(num);
			DataTable dataTable3 = new DALReports().GetDataTable(text);
			dataTable3.TableName = "Cash Skimmed";
			dataSet.Tables.Add(dataTable2);
			dataSet.Tables.Add(dataTable3);
			DataRelation relation = new DataRelation("ReceivedRelation", dataTable.Columns["Closing No"], dataTable2.Columns["POSCashManagementID"], createConstraints: true);
			dataSet.Relations.Add(relation);
			relation = new DataRelation("SkimmedRelation", dataTable.Columns["Closing No"], dataTable3.Columns["POSCashManagementID"], createConstraints: true);
			dataSet.Relations.Add(relation);
			return dataSet;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GenerateXReport(POSCashManagment objPOSCashManagement, bool AutoShopClosing = false)
	{
		try
		{
			string text = "";
			text = ((!AutoShopClosing) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Activate_Gift_Card").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? ("  SELECT Sr = ROW_NUMBER() OVER (ORDER BY invoice_no ASC) ,   sale_id as [Invoice No], sale_date as [Sale Time], Cash_amt [Cash Received] FROM         tblSales   WHERE     (tblSales.pos_code = '" + objPOSCashManagement.POSCode + "') AND (tblSales.shop_id = " + Conversions.ToString(objPOSCashManagement.ShopID) + ") AND (tblSales.sale_date BETWEEN '" + objPOSCashManagement.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + objPOSCashManagement.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ) ") : ("select Sr = ROW_NUMBER() OVER (ORDER BY [invoice no]  ASC) ,* from( Select   sale_id as [Invoice No], sale_date as [Sale Time], Cash_amt [Cash Received],'Sale' as [Type] FROM         tblSales   WHERE     (tblSales.pos_code = '" + objPOSCashManagement.POSCode + "') AND (tblSales.shop_id = " + Conversions.ToString(objPOSCashManagement.ShopID) + ") AND (tblSales.sale_date BETWEEN '" + objPOSCashManagement.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + objPOSCashManagement.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' )  Union   Select   id as [Invoice No], sale_date as [Sale Time], Cash_amount [Cash Received],'Gift Card' as [Type] FROM         tblGiftCardledger   WHERE  cash_amount > 0 and   (pos_code = '" + objPOSCashManagement.POSCode + "') AND (sale_shop_id = " + Conversions.ToString(objPOSCashManagement.ShopID) + ") AND (sale_date BETWEEN '" + objPOSCashManagement.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + objPOSCashManagement.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' )   Union   Select   id as [Invoice No], sale_date as [Sale Time], 0.0 [Cash Received],'Gift Card' as [Type] FROM         tblGiftCardledger   WHERE  (card_amt > 0 and isnull(cash_amount,0)=0 ) and   (pos_code = '" + objPOSCashManagement.POSCode + "') AND (sale_shop_id = " + Conversions.ToString(objPOSCashManagement.ShopID) + ") AND (sale_date BETWEEN '" + objPOSCashManagement.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + objPOSCashManagement.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ) ) as a ")) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Activate_Gift_Card").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? ("  SELECT Sr = ROW_NUMBER() OVER (ORDER BY invoice_no ASC) ,   sale_id as [Invoice No], sale_date as [Sale Time], Cash_amt [Cash Received] FROM         tblSales   WHERE      (tblSales.shop_id = " + Conversions.ToString(objPOSCashManagement.ShopID) + ") AND (tblSales.sale_date BETWEEN '" + objPOSCashManagement.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + objPOSCashManagement.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ) ") : ("select Sr = ROW_NUMBER() OVER (ORDER BY [invoice no]  ASC) ,* from( Select   sale_id as [Invoice No], sale_date as [Sale Time], Cash_amt [Cash Received],'Sale' as [Type] FROM         tblSales   WHERE   (tblSales.shop_id = " + Conversions.ToString(objPOSCashManagement.ShopID) + ") AND (tblSales.sale_date BETWEEN '" + objPOSCashManagement.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + objPOSCashManagement.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' )  Union   Select   id as [Invoice No], sale_date as [Sale Time], Cash_amount [Cash Received],'Gift Card' as [Type] FROM         tblGiftCardledger   WHERE  cash_amount > 0 and  (sale_shop_id = " + Conversions.ToString(objPOSCashManagement.ShopID) + ") AND (sale_date BETWEEN '" + objPOSCashManagement.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + objPOSCashManagement.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' )   Union   Select   id as [Invoice No], sale_date as [Sale Time], 0.0 [Cash Received],'Gift Card' as [Type] FROM         tblGiftCardledger   WHERE  (card_amt > 0 and isnull(cash_amount,0)=0 )  AND (sale_shop_id = " + Conversions.ToString(objPOSCashManagement.ShopID) + ") AND (sale_date BETWEEN '" + objPOSCashManagement.OpeningTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + objPOSCashManagement.POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ) ) as a ")));
			return new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object DeleteDetailByIDs(int POSCashManagementDetailID, int ShopID)
	{
		string text = "";
		ActivityLog activityLog = new ActivityLog();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			text = " Select [Type], Amount, POSCashManagementID from tblPOSCashManagementDetail where  (POSCashManagementDetailID = " + Conversions.ToString(POSCashManagementDetailID) + ") AND (ShopId = " + Conversions.ToString(ShopID) + ") ";
			DataRow dataRow = new DALReports().ReturnDataRow(text, sqlTransaction);
			string left = "";
			double num = 0.0;
			int num2 = 0;
			if (dataRow != null)
			{
				left = dataRow[0].ToString();
				num = Conversions.ToDouble(dataRow[1].ToString());
				num2 = Conversions.ToInteger(dataRow[2].ToString());
			}
			text = "UPDATE [tblPOSCashManagement] SET  ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, POSCashManagmentDetailType.POSCashTypes.Received.ToString(), TextCompare: true) == 0)
			{
				text = text + " [CashReceived] = isnull([CashReceived],0) - " + Conversions.ToString(num);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, POSCashManagmentDetailType.POSCashTypes.Skimmed.ToString(), TextCompare: true) == 0)
			{
				text = text + " [CashSkimmed] = isnull([CashSkimmed],0) - " + Conversions.ToString(num);
			}
			text = text + " WHERE [POSCashManagementID] = " + Conversions.ToString(num2) + " and ShopID = " + Conversions.ToString(ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblPOSCashManagement";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "DELETE FROM tblPOSCashManagementDetail WHERE     (POSCashManagementDetailID = " + Conversions.ToString(POSCashManagementDetailID) + ") AND (ShopId = " + Conversions.ToString(ShopID) + ")";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPOSCashManagementDetail";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "DELETE";
			activityLog.LogRef = Conversions.ToString(POSCashManagementDetailID);
			activityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
			object result = default(object);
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
			sqlConnection.Close();
		}
	}

	/// <summary>
	///  CR # 4872: this fuction written so that we can call it from POS Closing form with its own transaction and
	///  we can call it from Shop closing form with already running transaction
	///  </summary>
	/// <param name="POSCashManagementID"></param>
	/// <param name="ShopID"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public object DeleteShift(int POSCashManagementID, int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DeleteShift(POSCashManagementID, ShopID, sqlTransaction);
			sqlTransaction.Commit();
			object result = default(object);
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
			sqlConnection.Close();
		}
	}

	public object DeleteShift(int POSCashManagementID, int ShopID, SqlTransaction Trans)
	{
		string text = "";
		ActivityLog activityLog = new ActivityLog();
		try
		{
			text = "DELETE FROM tblPOSCashManagementDetail WHERE     (POSCashManagementID = " + Conversions.ToString(POSCashManagementID) + ") AND (ShopId = " + Conversions.ToString(ShopID) + ")";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPOSCashManagementDetail";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, Trans);
			text = "DELETE FROM tblPosOpeningBalance WHERE     (Pos_Ref_no = " + Conversions.ToString(POSCashManagementID) + ") AND (shop_id = " + Conversions.ToString(ShopID) + ")";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPosOpeningBalance";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, Trans);
			text = "DELETE FROM tblPOSCashManagement WHERE     (POSCashManagementID = " + Conversions.ToString(POSCashManagementID) + ") AND (ShopID = " + Conversions.ToString(ShopID) + ")";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPOSCashManagement";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, Trans);
			activityLog.FormAction = "DELETE";
			activityLog.LogRef = Conversions.ToString(POSCashManagementID);
			activityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(activityLog, Trans);
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public object DeleteShift(int POSCashManagementID, int ShopID, string OfflineShopServer, string OfflineShopDB)
	{
		string text = "";
		ActivityLog activityLog = new ActivityLog();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(sqlConnection.ConnectionString);
		sqlConnectionStringBuilder.DataSource = OfflineShopServer;
		sqlConnectionStringBuilder.InitialCatalog = OfflineShopDB;
		SqlConnection sqlConnection2 = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		SqlTransaction sqlTransaction2 = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				sqlConnection2.Open();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw new Exception("Error occured while connecting shop server, please check shop server is accessible.\n\n" + ex2.Message, ex2.InnerException);
			}
			sqlTransaction2 = sqlConnection2.BeginTransaction();
			text = "DELETE FROM tblPOSCashManagementDetail WHERE     (POSCashManagementID = " + Conversions.ToString(POSCashManagementID) + ") AND (ShopId = " + Conversions.ToString(ShopID) + ")";
			SqlTransaction trans = sqlTransaction2;
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPOSCashManagementDetail";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction2);
			text = "DELETE FROM tblPosOpeningBalance WHERE     (Pos_Ref_no = " + Conversions.ToString(POSCashManagementID) + ") AND (shop_id = " + Conversions.ToString(ShopID) + ")";
			SqlTransaction trans2 = sqlTransaction2;
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPosOpeningBalance";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction2);
			text = "DELETE FROM tblPOSCashManagement WHERE     (POSCashManagementID = " + Conversions.ToString(POSCashManagementID) + ") AND (ShopID = " + Conversions.ToString(ShopID) + ")";
			SqlTransaction trans3 = sqlTransaction2;
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPOSCashManagement";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction2);
			activityLog.FormAction = "DELETE";
			activityLog.LogRef = Conversions.ToString(POSCashManagementID);
			activityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction2);
			text = "DELETE FROM tblPOSCashManagementDetail WHERE     (POSCashManagementID = " + Conversions.ToString(POSCashManagementID) + ") AND (ShopId = " + Conversions.ToString(ShopID) + ")";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPOSCashManagementDetail";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "DELETE FROM tblPosOpeningBalance WHERE     (Pos_Ref_no = " + Conversions.ToString(POSCashManagementID) + ") AND (shop_id = " + Conversions.ToString(ShopID) + ")";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPosOpeningBalance";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "DELETE FROM tblPOSCashManagement WHERE     (POSCashManagementID = " + Conversions.ToString(POSCashManagementID) + ") AND (ShopID = " + Conversions.ToString(ShopID) + ")";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblPOSCashManagement";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "DELETE";
			activityLog.LogRef = Conversions.ToString(POSCashManagementID);
			activityLog.RefType = "POSCashManagementID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
			sqlTransaction2.Commit();
			object result = default(object);
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction2?.Rollback();
			sqlTransaction?.Rollback();
			throw ex4;
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			if (sqlConnection2.State == ConnectionState.Open)
			{
				sqlConnection2.Close();
			}
		}
	}

	public DataTable GetCashReceivedSkimmedDetail(int POSCashManagementID, int ShopID, string Type)
	{
		string text = "";
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			text = "select POSCashManagementDetailID, ShopId, DetailDate as Date, Amount, 'Delete'  [Delete] from tblPOSCashManagementDetail WHERE     (POSCashManagementID = " + Conversions.ToString(POSCashManagementID) + ") AND (ShopID = " + Conversions.ToString(ShopID) + ") AND (Type = '" + Type + "')";
			return new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool CanDelete(string POSCode, int ShopID, int ShopClosingID, DateTime POSDate)
	{
		string text = "";
		SqlDataReader sqlDataReader = default(SqlDataReader);
		try
		{
			text = "Select Max(POSDate) as [POSDate] from tblPOSCashManagement where POSCode='" + POSCode + "' AND  ShopID=" + Conversions.ToString(ShopID) + " having max(posdate)= '" + POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
			{
				text = "select * from tblshopcashmanagement where shopid=" + Conversions.ToString(ShopID) + " AND Shopcashid=" + Conversions.ToString(ShopClosingID);
				sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(sqlDataReader["Close_Status"], 0, TextCompare: true))
					{
						return true;
					}
					throw new Exception("POS Can't be deleted because shop has been closed.");
				}
				return true;
			}
			throw new Exception("Only latest POS can be deleted.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	/// <summary>
	///  CR 6371 Rizwan Bashir
	///  Method created to  System should only allow to offline till user to delete POS Closing by checking from Shop server if 
	///  shop closing is not exists
	///  </summary>
	/// <param name="POSCode"></param>
	/// <param name="ShopID"></param>
	/// <param name="ShopClosingID"></param>
	/// <param name="POSDate"></param>
	/// <param name="OfflineShopServer"></param>
	/// <param name="OfflineShopDB"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool CanDelete(string POSCode, int ShopID, int ShopClosingID, DateTime POSDate, string OfflineShopServer, string OfflineShopDB)
	{
		string text = "";
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
		sqlConnectionStringBuilder.DataSource = OfflineShopServer;
		sqlConnectionStringBuilder.InitialCatalog = OfflineShopDB;
		SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
		try
		{
			sqlConnection.Open();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Error occured while connecting shop server, please check shop server is accessible.\n\n" + ex2.Message, ex2.InnerException);
		}
		SqlDataReader sqlDataReader = default(SqlDataReader);
		bool result = default(bool);
		try
		{
			text = "Select Max(POSDate) as [POSDate] from tblPOSCashManagement where POSCode='" + POSCode + "' AND  ShopID=" + Conversions.ToString(ShopID) + " having max(posdate)= '" + POSDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (!sqlDataReader.HasRows)
			{
				throw new Exception("Only latest POS can be deleted.");
			}
			text = "select * from tblshopcashmanagement where shopid=" + Conversions.ToString(ShopID) + " AND Shopcashid=" + Conversions.ToString(ShopClosingID);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, sqlConnection);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count <= 0)
			{
				result = true;
				return result;
			}
			IEnumerator enumerator = dataTable.Rows.GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					DataRow dataRow = (DataRow)enumerator.Current;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["Close_status"], false, TextCompare: true))
					{
						result = true;
						return result;
					}
					throw new Exception("POS Can't be deleted because shop has been closed.");
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			sqlDataReader.Close();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
		return result;
	}

	public object CanDeleteDetail(int POSCashManagementDetailID, int ShopID)
	{
		string text = "";
		SqlDataReader sqlDataReader = default(SqlDataReader);
		try
		{
			text = "SELECT     tblPOSCashManagementDetail.POSCashManagementDetailID FROM         tblPOSCashManagement INNER JOIN   tblPOSCashManagementDetail ON tblPOSCashManagement.POSCashManagementID = tblPOSCashManagementDetail.POSCashManagementID AND  tblPOSCashManagement.ShopID = tblPOSCashManagementDetail.ShopId  WHERE     tblPOSCashManagement.IsClosed = 0 AND tblPOSCashManagementDetail.POSCashManagementDetailID = " + Conversions.ToString(POSCashManagementDetailID) + "  AND  tblPOSCashManagementDetail.ShopId = " + Conversions.ToString(ShopID);
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
			{
				return true;
			}
			throw new Exception("POS Can't be deleted because it has been closed.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataReader.Close();
		}
	}

	public bool CheckPendingSales()
	{
		string text = "";
		DataTable dataTable = new DataTable();
		try
		{
			text = "select * from (select *, (CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS MOP, '' as [Transfer Status] from tblSales where 1=1  and sale_id > (select isnull(max(salesid),0) from tblSalesTransferHistory) ) Sales  order by 1 ";
			dataTable = new DALReports().GetDataTable(text);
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
			throw ex2;
		}
	}

	public bool CheckPendingHoldInvoices(POSCashManagment objPos, DateTime currentClosingDate)
	{
		string text = "";
		DataTable dataTable = new DataTable();
		try
		{
			text = "select * from tblsalesholding where sale_date between (select max(posdate) from tblposcashmanagement where posdate <> (select max(posdate) from tblposcashmanagement)) and '" + currentClosingDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  and shop_id=" + Conversions.ToString(objPos.ShopID) + " and pos_code='" + objPos.POSCode + "'";
			dataTable = new DALReports().GetDataTable(text);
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
			throw ex2;
		}
	}

	public double getCustomerSales(int ShopID, string POSCode, string dtpTo)
	{
		string text = "";
		double num = 0.0;
		text = " SELECT SUM(CASE WHEN Sale_ID IS NULL THEN amount END) AS  CustomerSales  FROM  tblAccountTransactions  WHERE credit_for = 'Customer Sales' and transaction_time  <= '" + dtpTo.ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "'  And transaction_time > '" + GetLastPOSClosing(ShopID, POSCode.ToString()).ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "'  and account_id  Not in(select account_id from tblDefAccountHeads where field_name in('Credit Card','Bank Cheque'))  AND Shop_ID = " + Conversions.ToString(ShopID) + " And tblAccountTransactions.pos_code ='" + POSCode + "'";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public string GetLastPOSClosing(int ShopID, string POSCode)
	{
		string empty = string.Empty;
		SqlDataReader sqlDataReader = default(SqlDataReader);
		string result = default(string);
		try
		{
			empty = "select max(POSDate) AS [Last Closing Time] from tblPOSCashManagement where shopID = " + Conversions.ToString(ShopID) + " AND POSCode = '" + POSCode + "'";
			sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
			if (sqlDataReader.HasRows)
			{
				result = Conversions.ToString(sqlDataReader["[Last Closing Time]"]);
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataReader.Close();
		}
		return result;
	}

	private double getCashMemberFee(int ShopID, string POSCode, string dtpTo)
	{
		string text = "";
		double num = 0.0;
		text = "SELECT SUM(tblAccountTransactions.amount) AS CashMemFee FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name = 'Membership Cash' AND tblAccountTransactions.transaction_time <= '" + dtpTo.ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + GetLastPOSClosing(ShopID, POSCode).ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "'  AND tblAccountTransactions.Shop_ID = " + Conversions.ToString(ShopID) + " And (tblAccountTransactions.pos_code ='" + POSCode + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public double getCreditCustomerSales(int ShopID, string POSCode, string dtpTo)
	{
		string text = "";
		double num = 0.0;
		text = "SELECT SUM(CASE WHEN Sale_ID IS NULL THEN amount END) AS  CustomerSales FROM  tblAccountTransactions WHERE credit_for = 'Customer Sales' and transaction_time  <= '" + dtpTo.ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "'  And transaction_time > '" + GetLastPOSClosing(ShopID, POSCode).ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "' and account_id  IN (select account_id from tblDefAccountHeads where field_name in('Credit Card','Customer / Vendor Checks') )  AND Shop_ID = " + Conversions.ToString(ShopID) + " And (tblAccountTransactions.pos_code ='" + POSCode + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	private double getCreditMemberFee(int ShopID, string POSCode, string dtpTo)
	{
		POSCashFlowManagementDAL pOSCashFlowManagementDAL = new POSCashFlowManagementDAL();
		string text = "";
		double num = 0.0;
		text = "SELECT SUM(tblAccountTransactions.amount) AS CreditMemFee FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name = 'Credit Card' AND tblAccountTransactions.credit_for = 'Credit Membership' AND tblAccountTransactions.transaction_time <= '" + dtpTo.ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + GetLastPOSClosing(ShopID, POSCode).ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "' AND tblAccountTransactions.shop_id = " + Conversions.ToString(ShopID) + " And (tblAccountTransactions.pos_code ='" + POSCode + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public double getVendorPayments(int ShopID, string POSCode, string dtpTo)
	{
		string text = "";
		double num = 0.0;
		text = "SELECT SUM(Isnull(amount,0)) AS  Vendor FROM  tblAccountTransactions WHERE account_id = (Select account_id From tblDefAccountHeads Where field_name like 'Vendor Purchase') and transaction_time  <= '" + dtpTo.ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + GetLastPOSClosing(ShopID, POSCode).ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "'  and account_id  Not in(select account_id from tblDefAccountHeads where field_name in('Customer / Vendor Checks') )  AND (Shop_ID = " + Conversions.ToString(ShopID) + "  )And (tblAccountTransactions.pos_code ='" + POSCode + "')";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		num = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) ? 0.0 : Conversions.ToDouble(dataRow[0])));
		return num * -1.0;
	}

	public double getExpenses(int ShopID, string POSCode, string dtpTo)
	{
		string text = "";
		double num = 0.0;
		text = "SELECT Abs(SUM(tblAccountTransactions.amount)) AS TotAmount  FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblAccountTransactions.transaction_time < '" + dtpTo.ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "' And transaction_time > '" + GetLastPOSClosing(ShopID, POSCode).ToString((IFormatProvider)(object)"yyyy-MM-dd hh:mm:ss tt") + "'  AND tblAccountTransactions.shop_id = " + Conversions.ToString(ShopID) + " And (tblAccountTransactions.pos_code ='" + POSCode + "') AND (tblDefAccountHeads.account_type = 'Expense') AND  tblDefAccountHeads.field_name <> 'Customer Claims' ";
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(text);
		if (dataRow != null)
		{
			if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToDouble(dataRow[0]);
			}
			return 0.0;
		}
		return 0.0;
	}

	public void ShiftOpenedPOSToOpenedShop(int ShopID, int ShopCashID, SqlTransaction trans, DateTime ClosingTime)
	{
		try
		{
			string text = "update tblPosCashManagementDetail set ShopClosingID = " + Conversions.ToString(ShopCashID) + " from tblPosCashManagementDetail d inner join tblPOSCashManagement m   on m.PosCashmanagementID = d.PosCashmanagementID and m.ShopID = d.ShopID  where (m.posDate >'" + ClosingTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' OR m.IsClosed = 0)   and m.ShopID =" + Conversions.ToString(ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblPosCashManagementDetail";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, trans);
			text = "Update TblPOSCashManagement set ShopClosingID =" + Conversions.ToString(ShopCashID) + " where (posDate >'" + ClosingTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "' OR IsClosed = 0) and ShopID = " + Conversions.ToString(ShopID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "TblPOSCashManagement";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ShiftOpenedPOSToOpenedShop(int ShopID, int OpenedShopCashID, SqlTransaction trans, int LastClosingID)
	{
		try
		{
			string text = "update tblPosCashManagementDetail set ShopClosingID = " + Conversions.ToString(LastClosingID) + " from tblPosCashManagementDetail d inner join tblPOSCashManagement m   on m.PosCashmanagementID = d.PosCashmanagementID and m.ShopID = d.ShopID  where m.ShopClosingID = " + Conversions.ToString(OpenedShopCashID) + "  and m.ShopID =" + Conversions.ToString(ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblPosCashManagementDetail";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, trans);
			text = "Update TblPOSCashManagement set ShopClosingID =" + Conversions.ToString(LastClosingID) + " where ShopClosingID = " + Conversions.ToString(OpenedShopCashID) + " and ShopID = " + Conversions.ToString(ShopID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			activityLog.SQLType = "update";
			activityLog.TableName = "tblposcashmanagement";
			activityLog.SQL = text;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidPOSClosingDate(int ShopID, string POSCode, DateTime POsDate)
	{
		string empty = string.Empty;
		try
		{
			empty = "select isnull (max(POSDate),'')  AS [Last Closing Time] from tblPOSCashManagement where isClosed = '1' and  shopID = " + Conversions.ToString(ShopID) + " AND POSCode = '" + POSCode + "'";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0][0].ToString(), string.Empty, TextCompare: true) == 0)
				{
					return true;
				}
				if (DateTime.Compare(Conversions.ToDate(dataTable.Rows[0][0]), POsDate) > 0)
				{
					throw new Exception("POS Can't be Saved because POS closing date is less then last closing date \"" + Conversions.ToDate(dataTable.Rows[0][0]).ToString("dd-MMM-yyyy hh:mm:ss tt") + "\".");
				}
				return true;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}
}
