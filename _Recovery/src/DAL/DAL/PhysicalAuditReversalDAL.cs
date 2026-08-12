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
public class PhysicalAuditReversalDAL
{
	[DebuggerNonUserCode]
	public PhysicalAuditReversalDAL()
	{
	}

	public bool IsValidForReversal(int intShopId)
	{
		try
		{
			string commandText = "SELECT COUNT(*) FROM tblPhysicalInventoryChecks  WHERE shop_id = " + Conversions.ToString(intShopId) + " AND status = 'Open'";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (num > 0)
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

	public bool Add(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		bool result = default(bool);
		return result;
	}

	public bool Update(Size objSize)
	{
		bool result = default(bool);
		return result;
	}

	public bool Deleted(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		DataTable result = default(DataTable);
		return result;
	}

	public DataTable FillPhysicalAudits(int intShopId)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string strSql = "SELECT tblPhysicalInventoryChecks.check_date as [Audit Date], SUM(tblPhysicalInventoryItems.System_Quantity) AS [System Quantity],  SUM(tblPhysicalInventoryItems.Physical_Quantity) AS [Physical Quantity], SUM(tblPhysicalInventoryItems.Physical_Quantity) - SUM(tblPhysicalInventoryItems.System_Quantity) AS [Difference] FROM tblPhysicalInventoryChecks INNER JOIN tblPhysicalInventoryItems ON tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id AND  tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id WHERE (tblPhysicalInventoryChecks.status = 'Close') AND (tblPhysicalInventoryChecks.shop_id = " + Conversions.ToString(intShopId) + ") GROUP BY tblPhysicalInventoryChecks.check_date ORDER BY tblPhysicalInventoryChecks.check_date DESC";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool RevertLastPhysicalAudit(int intShopId, DateTime dtAuditDate, int userID = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblShopProductInventory SET quantity = shop_inv.quantity + (PhyInvDetail.System_Quantity - PhyInvDetail.Physical_Quantity) FROM tblShopProductInventory shop_inv, tblPhysicalInventoryItems PhyInvDetail  WHERE shop_inv.product_item_id = PhyInvDetail.product_item_id AND shop_inv.shop_id = PhyInvDetail.shop_id AND PhyInvDetail.pcheck_id = (SELECT pcheck_id From tblPhysicalInventoryChecks WHERE (check_date = '" + Strings.Format(dtAuditDate, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (status = 'Close') AND (shop_id = " + Conversions.ToString(intShopId) + ")) AND shop_inv.shop_id = " + Conversions.ToString(intShopId) + " AND PhyInvDetail.shop_id = " + Conversions.ToString(intShopId);
			string commandText = text;
			long RecrodAffected = 0L;
			long num = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected) ? 1 : 0);
			bool flag = num != 0;
			ActivityLog activityLog = new ActivityLog();
			activityLog.ShopID = intShopId;
			activityLog.UserID = userID;
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblShopProductInventory";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = " Delete from tblPhysicalInventoryItems  WHERE Display_Item = 0 AND pcheck_id = (SELECT pcheck_id From tblPhysicalInventoryChecks WHERE (check_date = '" + Strings.Format(dtAuditDate, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (status = 'Close') AND (shop_id = " + Conversions.ToString(intShopId) + ")) AND shop_id = " + Conversions.ToString(intShopId);
			string commandText2 = text;
			RecrodAffected = 0L;
			num = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected) ? 1 : 0);
			if (!flag)
			{
				flag = num != 0;
			}
			activityLog.ShopID = intShopId;
			activityLog.UserID = userID;
			activityLog.SQLType = "Delete";
			activityLog.TableName = "tblPhysicalInventoryItems";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "UPDATE tblShopWastage SET Qty = shop_wast.Qty - wastage.qty FROM tblShopWastage shop_wast, tblShopWastageDetails wastage WHERE shop_wast.product_item_id = wastage.product_item_id AND shop_wast.shop_id = wastage.shop_id AND wastage.shop_id = " + Conversions.ToString(intShopId) + " AND  shop_wast.wastage_id = wastage.wastage_id AND (wastage.wastage_id = (SELECT wastage_id FROM tblDefWastages WHERE (field_name = 'PhyInv Wastage')))";
			string commandText3 = text;
			RecrodAffected = 0L;
			num = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected) ? 1 : 0);
			bool flag2 = num != 0;
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblShopWastage";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "DELETE From tblShopWastageDetails Where (Dated ='" + Strings.Format(dtAuditDate, "yyyy-MM-dd hh:mm:ss tt") + "') AND (shop_id = " + Conversions.ToString(intShopId) + ")  AND (wastage_id = (SELECT wastage_id FROM tblDefWastages WHERE (field_name = 'PhyInv Wastage'))) ";
			string commandText4 = text;
			RecrodAffected = 0L;
			num = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected) ? 1 : 0);
			bool flag3 = num != 0;
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblShopWastageDetails";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			bool flag4 = false;
			string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(intShopId) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				flag4 = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: true) == 0 && flag4) ? true : false)
			{
				string empty = string.Empty;
				empty = "Select * from tblAuditRFID where AuditID = (SELECT pcheck_id FROM tblPhysicalInventoryChecks WHERE (shop_id = " + Conversions.ToString(intShopId) + ") AND (status = 'Close') AND (check_date = '" + Strings.Format(dtAuditDate, "yyyy-MM-dd hh:mm:ss tt") + "')) And ShopID=" + Conversions.ToString(intShopId) + "";
				DataTable dataTable = new DALReports().GetDataTable(empty);
				if (dataTable.Rows.Count > 0)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						text = "Delete from tblAuditRFID where AuditID = (SELECT pcheck_id FROM tblPhysicalInventoryChecks WHERE (shop_id = " + Conversions.ToString(intShopId) + ") AND (status = 'Close') AND (check_date = '" + Strings.Format(dtAuditDate, "yyyy-MM-dd hh:mm:ss tt") + "')) And ShopID= " + Conversions.ToString(intShopId) + " ";
						string commandText5 = text;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected));
						activityLog.SQLType = "Delete";
						activityLog.TableName = "tblAuditRFID";
						activityLog.SQL = text;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["Flag"], 0, TextCompare: true))
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Update tblProductRFID set ShopId=", row["PreviousLocationID"]), " "), " where DocumentID = (SELECT pcheck_id FROM tblPhysicalInventoryChecks WHERE (shop_id = "), intShopId), ")"), " AND (status = 'Close') AND (check_date = '"), Strings.Format(dtAuditDate, "yyyy-MM-dd hh:mm:ss tt")), "'))"), " And DocumentShopID="), intShopId), " And DocumentRef='Audit' And RFID='"), row["RFID"].ToString()), "'"));
							string commandText6 = text;
							RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected));
							activityLog.SQLType = "Update";
							activityLog.TableName = "tblProductRFID";
							activityLog.SQL = text;
							UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
						}
					}
				}
			}
			text = "UPDATE tblPhysicalInventoryChecks set status='Open' WHERE shop_id = " + Conversions.ToString(intShopId) + " AND check_date=(select max(check_date) from tblPhysicalInventoryChecks where status='Close' AND shop_id = " + Conversions.ToString(intShopId) + ")";
			string commandText7 = text;
			RecrodAffected = 0L;
			num = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected) ? 1 : 0);
			bool flag5 = num != 0;
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblPhysicalInventoryChecks";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "UPDATE tblShopProductInventory Set closing_inv = 0 WHERE (shop_id = " + Conversions.ToString(intShopId) + ")";
			string commandText8 = text;
			RecrodAffected = 0L;
			num = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected) ? 1 : 0);
			bool flag6 = num != 0;
			activityLog.SQLType = "UPDATE";
			activityLog.TableName = "tblShopProductInventory";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			DateTime lastPhysicalDate = GetLastPhysicalDate(sqlTransaction, intShopId, "Close");
			bool flag7;
			if (DateTime.Compare(lastPhysicalDate, DateTime.MinValue) == 0)
			{
				flag7 = true;
			}
			else
			{
				text = "UPDATE tblShopProductInventory SET closing_inv = phy.physical_quantity FROM tblShopProductInventory shop_inv, tblPhysicalInventoryItems phy  WHERE shop_inv.product_item_id = phy.product_item_id AND shop_inv.shop_id = phy.shop_id AND phy.shop_id = " + Conversions.ToString(intShopId) + " AND phy.pcheck_id = (SELECT pcheck_id FROM tblPhysicalInventoryChecks WHERE (shop_id = " + Conversions.ToString(intShopId) + ") AND (status = 'Close') AND (check_date = '" + Strings.Format(lastPhysicalDate, "yyyy-MM-dd hh:mm:ss tt") + "'))";
				string commandText9 = text;
				RecrodAffected = 0L;
				num = 0 - (SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected) ? 1 : 0);
				flag7 = num != 0;
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tblShopProductInventory";
				activityLog.SQL = text;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				if (!flag7)
				{
					return false;
				}
			}
			text = "SELECT pcheck_id FROM tblPhysicalInventoryChecks  WHERE status = 'Open' AND shop_id = " + Conversions.ToString(intShopId);
			int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			activityLog.FormAction = "Update";
			activityLog.LogRef = Conversions.ToString(num2);
			activityLog.RefType = "PCheck ID";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
			if (flag & flag5 & flag6 & flag7)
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DateTime GetLastPhysicalDate(SqlTransaction trans, int intShopId, string strStatus)
	{
		try
		{
			string commandText = "SELECT max(check_date) as check_date FROM tblPhysicalInventoryChecks  WHERE  status = '" + strStatus + "' AND shop_id = " + Conversions.ToString(intShopId);
			DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			if (DateTime.Compare(dateTime, DateTime.MinValue) != 0)
			{
				return dateTime;
			}
			return DateTime.MinValue;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}
}
