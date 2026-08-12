using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class KDSDAL
{
	private string connectionString;

	public KDSDAL()
	{
		connectionString = SQLHelper.CON_STR;
	}

	public DataTable GetKDSData(int pageNumber, int pageSize, string KitchenMode, bool isAll, string QSTA, string FDHD, string status2, string UserID = null, int Shopid = 0, string kitchenIdsArray = null)
	{
		int num = checked((pageNumber - 1) * pageSize);
		DataTable dataTable = new DataTable();
		string text = "DECLARE @TempResults TABLE (tableStatus VARCHAR(50), sale_id INT, shop_id INT, sale_date DATETIME, TableName VARCHAR(100), GroupName VARCHAR(100), Mode VARCHAR(50), pk_id INT, KOT_number VARCHAR(50), TotalCount INT, printno INT, DetailStatus VARCHAR(50), DetailTime DATETIME); INSERT INTO @TempResults (tableStatus, sale_id, shop_id, sale_date, Mode, pk_id, KOT_number, DetailTime, TotalCount) SELECT sh.tableStatus, sh.sale_id, sh.shop_id, sh.sale_date, sr.Mode, sr.pk_id, REPLACE(sr.KOT_Number, ' (Repeat)', ''), sh.sale_date, (SELECT COUNT(*) FROM tblsales WHERE tableStatus = @QSTA AND (sr.Mode = 'Take Away' OR sr.Mode = 'Quick Serve') AND (@KitchenMode IS NULL OR sr.Mode IN (" + GetSQLInClause(KitchenMode) + "))) FROM tblsales sh LEFT JOIN tblsalesrestaurant sr ON sh.sale_id = sr.sale_id AND sh.shop_id = sr.shop_id AND sr.pk_id = 1 ";
		text = (string.IsNullOrEmpty(kitchenIdsArray) ? (text + "WHERE ") : (text + "INNER JOIN tblSalesLineItems ON tblSalesLineItems.sale_id = sh.sale_id AND tblSalesLineItems.shop_id = sh.shop_id INNER JOIN (SELECT DISTINCT ItemId FROM tblDefKitchenItems WHERE KitchenId IN (" + kitchenIdsArray + ")) a ON a.ItemId = tblSalesLineItems.Product_Item_ID WHERE "));
		text = text + "sh.tableStatus = @QSTA AND (sr.Mode = 'Take Away' OR sr.Mode = 'Quick Serve') AND (@KitchenMode IS NULL OR sr.Mode IN (" + GetSQLInClause(KitchenMode) + ")) AND (@UserID IS NULL OR sh.user_id = @UserID) AND (@Shopid IS NULL OR sh.shop_id = @Shopid); ";
		text = text + "INSERT INTO @TempResults (tableStatus, sale_id, shop_id, sale_date, TableName, GroupName, Mode, pk_id, KOT_number, TotalCount, printno, DetailStatus, DetailTime) SELECT sh.tableStatus, sh.sale_id, sh.shop_id, sh.sale_date, t.TableName, tg.GroupName, rd.Mode, rd.pk_id, REPLACE(rd.KOT_Number, ' (Repeat)', ''), (SELECT COUNT(*) FROM tblsalesholding WHERE Detail.DetailStatus = @FDHD AND (@KitchenMode IS NULL OR rd.Mode IN (" + GetSQLInClause(KitchenMode) + ")) AND NOT (sh.tableStatus = 'Served' OR sh.tableStatus = @status2 OR sh.TableStatus = '')) AS TotalCount, Detail.printno, Detail.DetailStatus, Detail.time FROM tblsalesholding sh LEFT JOIN tblSalesRestaurant rd ON sh.sale_id = rd.sale_id AND sh.shop_id = rd.shop_id AND rd.pk_id = 0 LEFT JOIN tbltables t ON sh.tableid = t.tableid LEFT JOIN tblTableGroups tg ON t.TableGroupId = tg.groupId INNER JOIN (SELECT shop_id, sale_id, printno, status AS DetailStatus, MAX(time) AS time FROM tblSalesLineItemsHolding ";
		text = (string.IsNullOrEmpty(kitchenIdsArray) ? (text + "WHERE ") : (text + "INNER JOIN (SELECT DISTINCT ItemId FROM tblDefKitchenItems WHERE KitchenId IN (" + kitchenIdsArray + ")) a ON a.ItemId = tblSalesLineItemsHolding.Product_Item_ID WHERE "));
		text = text + "status = @FDHD GROUP BY shop_id, sale_id, printno, status) Detail ON Detail.shop_id = sh.shop_id AND Detail.sale_id = sh.sale_id WHERE (@KitchenMode IS NULL OR rd.Mode IN (" + GetSQLInClause(KitchenMode) + ")) AND NOT (sh.tableStatus = 'Served' OR sh.tableStatus = @status2 OR sh.TableStatus = '')  AND (@UserID IS NULL OR sh.user_id IN (@UserID)) AND (@Shopid IS NULL OR sh.shop_id IN (@Shopid)); ";
		text += "IF EXISTS (SELECT 1 FROM @TempResults) BEGIN WITH PaginatedResults AS (SELECT *, ROW_NUMBER() OVER (PARTITION BY sale_id, shop_id, DetailTime ORDER BY DetailTime ASC, sale_date ASC) AS Duplicate FROM @TempResults) SELECT * FROM (SELECT *, ROW_NUMBER() OVER (ORDER BY DetailTime ASC, sale_date ASC) AS RowNum, COUNT(sale_id) OVER() AS TotalOrders FROM PaginatedResults WHERE Duplicate = 1) FinalResults ";
		if (!isAll)
		{
			text += "WHERE RowNum BETWEEN @Offset + 1 AND @Offset + @PageSize ";
		}
		text += "ORDER BY KOT_number ASC, DetailTime ASC, sale_date ASC; END;";
		using (SqlConnection sqlConnection = new SqlConnection(connectionString))
		{
			using SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@KitchenMode", RuntimeHelpers.GetObjectValue(string.IsNullOrEmpty(KitchenMode) ? ((IConvertible)DBNull.Value) : ((IConvertible)KitchenMode)));
			sqlCommand.Parameters.AddWithValue("@QSTA", QSTA);
			sqlCommand.Parameters.AddWithValue("@FDHD", FDHD);
			sqlCommand.Parameters.AddWithValue("@status2", status2);
			if (string.IsNullOrEmpty(UserID))
			{
				sqlCommand.Parameters.AddWithValue("@UserID", DBNull.Value);
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@UserID", UserID);
			}
			if (Shopid == 0)
			{
				sqlCommand.Parameters.AddWithValue("@Shopid", DBNull.Value);
			}
			else
			{
				sqlCommand.Parameters.AddWithValue("@Shopid", Shopid);
			}
			if (!isAll)
			{
				sqlCommand.Parameters.AddWithValue("@Offset", num);
				sqlCommand.Parameters.AddWithValue("@PageSize", pageSize);
			}
			sqlConnection.Open();
			using SqlDataReader reader = sqlCommand.ExecuteReader();
			dataTable.Load(reader);
		}
		return dataTable;
	}

	private string GetSQLInClause(string KitchenMode)
	{
		string[] array = KitchenMode.Split(',');
		List<string> list = new List<string>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i = checked(i + 1))
		{
			string text = array2[i];
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.Trim().ToLower(), "Dine In", TextCompare: true) == 0)
			{
				text = "Fine Dining";
			}
			list.Add("'" + text.Trim().Replace("'", "''") + "'");
		}
		return string.Join(",", list);
	}

	public List<KDSOrderItem> GetOrderItems(string saleId, string shopId, int printno, string status, string KitchenIDs = null, string DepartmentIds = null, string mode = null)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string left = status.ToLower();
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "kot", TextCompare: true) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "busy", TextCompare: true) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "dispatched", TextCompare: true) == 0) ? true : false)
		{
			text2 = "tblsaleslineitemsholding";
			text3 = "AND slih.printno = @printno AND slih.status = 'KOT'";
		}
		else
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "billing", TextCompare: true) != 0)
			{
				throw new ArgumentException("Invalid status value.");
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Quick Serve", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Take Away", TextCompare: true) == 0))
			{
				text2 = "tblsaleslineitems";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Fine Dining", TextCompare: true) == 0)
			{
				text2 = "tblsaleslineitemsholding";
				text3 = "AND slih.printno = @printno AND slih.status = 'KOT'";
			}
		}
		if (!string.IsNullOrEmpty(KitchenIDs))
		{
			text4 = "LEFT JOIN tblDefKitchenItems dki ON dki.ItemID = slih.Product_item_id";
			text5 = "AND dki.KitchenID IN (" + KitchenIDs + ")";
		}
		if (!string.IsNullOrEmpty(DepartmentIds))
		{
			text6 = "AND defp.line_item_id IN (" + DepartmentIds + ")";
		}
		text = "SELECT slih.qty AS Quantity, slih.product_batch_no AS Comment, slih.isrelateditem AS IsRelatedItem, defp.item_name AS ItemName FROM " + text2 + " slih JOIN tblproductitem pi ON slih.Product_item_id = pi.product_item_id JOIN tbldefproducts defp ON pi.product_id = defp.product_id " + text4 + " WHERE slih.sale_id = @saleId AND slih.shop_id = @shopId " + text3 + " " + text5 + " " + text6;
		List<KDSOrderItem> list = new List<KDSOrderItem>();
		using (SqlConnection sqlConnection = new SqlConnection(connectionString))
		{
			using SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@saleId", saleId);
			sqlCommand.Parameters.AddWithValue("@shopId", shopId);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) != 0)
			{
				sqlCommand.Parameters.AddWithValue("@printno", printno);
			}
			sqlConnection.Open();
			using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			while (sqlDataReader.Read())
			{
				list.Add(new KDSOrderItem
				{
					Name = sqlDataReader["ItemName"].ToString(),
					Quantity = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["Quantity"])),
					IsRelatedItem = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["IsRelatedItem"])),
					Comment = sqlDataReader["Comment"].ToString()
				});
			}
		}
		return list;
	}

	public List<KDSOrderItem> GetPreparedOrderItems(string saleId, string shopId, int printno, string mode, int pkid, string KitchenIDs = null, string DepartmentIds = null)
	{
		string text = "SELECT slih.qty AS Quantity, slih.product_batch_no AS Comment, slih.isrelateditem AS IsRelatedItem, defp.item_name AS ItemName FROM {0} slih JOIN tblproductitem pi ON slih.Product_item_id = pi.product_item_id JOIN tbldefproducts defp ON pi.product_id = defp.product_id {1} WHERE slih.sale_id = @saleId AND slih.shop_id = @shopId {2} {3}";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string left = mode.ToLower();
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "qs", TextCompare: true) == 0)
		{
			text2 = "tblsaleslineitems";
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "ta", TextCompare: true) == 0)
		{
			if (pkid == 0)
			{
				text2 = "tblsaleslineitemsholding";
				text3 = "AND slih.status = 'Prepared'";
			}
			else
			{
				text2 = "tblsaleslineitems";
			}
		}
		else
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "fd", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "hd", TextCompare: true) != 0 && 0 == 0)
			{
				throw new ArgumentException("Invalid status value.");
			}
			text2 = "tblsaleslineitemsholding";
			text3 = "AND slih.printno = @printno AND slih.status = 'Prepared'";
		}
		if (!string.IsNullOrEmpty(KitchenIDs))
		{
			string[] value = KitchenIDs.Split(',');
			text4 = "LEFT JOIN tblDefKitchenItems dki ON dki.ItemID = slih.Product_item_id ";
			text5 = "AND dki.KitchenID IN (" + string.Join(",", value) + ")";
		}
		if (!string.IsNullOrEmpty(DepartmentIds))
		{
			string[] value2 = DepartmentIds.Split(',');
			text6 = "AND defp.line_item_id IN (" + string.Join(",", value2) + ")";
		}
		text = "SELECT slih.qty AS Quantity, slih.product_batch_no AS Comment, slih.isrelateditem AS IsRelatedItem, defp.item_name AS ItemName FROM " + text2 + " slih JOIN tblproductitem pi ON slih.Product_item_id = pi.product_item_id JOIN tbldefproducts defp ON pi.product_id = defp.product_id " + text4 + " WHERE slih.sale_id = @saleId AND slih.shop_id = @shopId " + text3 + " " + text5 + " " + text6;
		List<KDSOrderItem> list = new List<KDSOrderItem>();
		using (SqlConnection sqlConnection = new SqlConnection(connectionString))
		{
			using SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@saleId", saleId);
			sqlCommand.Parameters.AddWithValue("@shopId", shopId);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode.ToLower(), "qs", TextCompare: true) != 0)
			{
				sqlCommand.Parameters.AddWithValue("@printno", printno);
			}
			sqlConnection.Open();
			using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			while (sqlDataReader.Read())
			{
				KDSOrderItem kDSOrderItem = new KDSOrderItem();
				kDSOrderItem.Name = sqlDataReader["ItemName"].ToString();
				kDSOrderItem.Quantity = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["Quantity"]));
				kDSOrderItem.IsRelatedItem = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["IsRelatedItem"]));
				kDSOrderItem.Comment = sqlDataReader["Comment"].ToString();
				list.Add(kDSOrderItem);
			}
		}
		return list;
	}

	public void UpdateOrderStatusAndTimes(string saleId, string shop_id, int pk_id, string mode, int printno, string purpose, string previousstatus, string Newstatus, string thirdstatus, string detailstatus)
	{
		DateTime now = DateTime.Now;
		using SqlConnection sqlConnection = new SqlConnection(connectionString);
		sqlConnection.Open();
		using SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int num = 0;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Fine Dining", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Home Delivery", TextCompare: true) == 0))
			{
				string text = "UPDATE tblsaleslineitemsholding SET status ='" + Newstatus + "' WHERE sale_id = " + saleId + " AND shop_id = '" + shop_id + "' AND printno = " + Conversions.ToString(printno) + " AND status = '" + detailstatus + "';";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
				LogActivity("UPDATE", "tblsaleslineitemsholding", text, saleId, now, sqlTransaction);
				string cmdText = "SELECT COUNT(*) FROM tblsaleslineitemsholding WHERE sale_id = " + saleId + " AND shop_id = '" + shop_id + "' AND status = '" + detailstatus + "';";
				using SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection2.Open();
				using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection2);
				object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
				num = ((objectValue != DBNull.Value && objectValue != null) ? Conversions.ToInteger(objectValue) : 0);
			}
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(purpose, "Update", TextCompare: true) == 0) & (num == 0)) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Fine Dining", TextCompare: true) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Home Delivery", TextCompare: true) != 0)) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(purpose, "Revert", TextCompare: true) == 0) & (num >= 0)))
			{
				string text2 = "IF " + Conversions.ToString(pk_id) + "= 0 BEGIN     UPDATE tblsalesholding SET tablestatus = '" + Newstatus + "' WHERE sale_id = " + saleId + " AND shop_id = " + shop_id + ";END ELSE BEGIN     UPDATE tblsales SET tablestatus = '" + thirdstatus + "' WHERE sale_id = " + saleId + " AND shop_id = " + shop_id + ";END";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text2, null);
				LogActivity("UPDATE", "tblsalesholding", text2, saleId, now, sqlTransaction);
				string text3 = "UPDATE tblsaleslineitemsholding SET status = '" + Newstatus + "' WHERE sale_id = " + saleId + " AND shop_id = '" + shop_id + "' AND printno = " + Conversions.ToString(printno) + " AND status = '" + detailstatus + "';";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text3, null);
				LogActivity("UPDATE", "tblsaleslineitemsholding", text3, saleId, now, sqlTransaction);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(purpose, "Update", TextCompare: true) == 0)
				{
					string text4 = "UPDATE tblsalesrestaurant SET prepared_date = '" + now.ToString("yyyy-MM-dd HH:mm:ss") + "' WHERE sale_id = " + saleId + " AND shop_id = '" + shop_id + "' AND pk_id = " + Conversions.ToString(pk_id) + ";";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text4, null);
					LogActivity("UPDATE", "tblsalesrestaurant", text4, saleId, now, sqlTransaction);
				}
				else
				{
					string text5 = "UPDATE tblsalesrestaurant SET prepared_date = NULL WHERE sale_id = " + saleId + " AND shop_id = '" + shop_id + "' AND pk_id = " + Conversions.ToString(pk_id) + ";";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text5, null);
					LogActivity("UPDATE", "tblsalesrestaurant", text5, saleId, now, sqlTransaction);
				}
				string text6 = "INSERT INTO tblSalesRestaurantDetail (sale_id, shop_id, pk_id, mode, time, status) VALUES (" + saleId + ", '" + shop_id + "', " + Conversions.ToString(pk_id) + ", '" + mode + "', '" + now.ToString("yyyy-MM-dd HH:mm:ss") + "', '" + Newstatus + "');";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text6, null);
				LogActivity("INSERT", "tblsalesrestaurantdetail", text6, saleId, now, sqlTransaction);
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
	}

	private void LogActivity(string sqlType, string tableName, string sql, string saleId, DateTime currentTime, SqlTransaction trans)
	{
		ActivityLog activityLog = new ActivityLog();
		activityLog.SQLType = sqlType;
		activityLog.TableName = tableName;
		activityLog.SQL = sql;
		activityLog.ShopID = global::Utility.Utility.gobjUserShopID;
		activityLog.UserID = global::Utility.Utility.gobjUserID;
		ActivityLog log = activityLog;
		UtilityDAL.BuildSQLLog(log, trans);
	}

	public DataTable GetDeletedOrders(DateTime lastQueryTime, string KitchenMode, DataTable oldorders)
	{
		DataTable dataTable = new DataTable();
		string text = "SELECT rd.sale_id, rd.time, sr.KOT_number FROM tblSalesRestaurantDetail rd JOIN tblsalesrestaurant sr ON rd.sale_id = sr.sale_id AND rd.shop_id = sr.shop_id WHERE rd.status = 'deleted' AND rd.time > @lastQueryTime";
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(KitchenMode, "", TextCompare: true) != 0)
		{
			text += " AND rd.Mode IN (@KitchenMode) ";
		}
		using (SqlConnection sqlConnection = new SqlConnection(connectionString))
		{
			using SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
			sqlCommand.Parameters.AddWithValue("@lastQueryTime", lastQueryTime);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(KitchenMode, "", TextCompare: true) != 0)
			{
				sqlCommand.Parameters.AddWithValue("@KitchenMode", KitchenMode);
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlConnection.Open();
			sqlDataAdapter.Fill(dataTable);
			sqlConnection.Close();
		}
		return dataTable;
	}
}
