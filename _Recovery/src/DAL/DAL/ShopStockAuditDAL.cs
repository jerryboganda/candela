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
public class ShopStockAuditDAL
{
	[DebuggerNonUserCode]
	public ShopStockAuditDAL()
	{
	}

	public int GetSaleID(int PKID, int ShopID)
	{
		try
		{
			string commandText = "Select Sale_Id from tblsales where  external_ref_type in ('Shop Audit') and external_ref_id='" + Conversions.ToString(ShopID) + "-" + Conversions.ToString(PKID) + "'";
			int result = default(int);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["Sale_Id"]));
					}
				}
				else
				{
					result = 0;
				}
			}
			return result;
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

	private bool Add(ShopStockAudit objSSA, SqlTransaction trans)
	{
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
				text = "INSERT INTO tblShopStockAudit (shop_id,shop_stock_audit_no,shop_stock_audit_date,comments,pos_code) Values (" + Conversions.ToString(objSSA.ShopID) + "," + Conversions.ToString(objSSA.ShopStockAuditNo) + ",'" + Strings.Format(objSSA.ShopStockAuditDate, "yyyy/MM/dd hh:mm:ss tt") + "',N'" + objSSA.Comments.Trim().Replace("'", "''") + "','" + objSSA.POSCode + "') Select Ident_Current('tblShopStockAudit')";
				objSSA.ShopStockAuditID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			}
			else
			{
				objSSA.ShopStockAuditID = new DALReports().GetMaxID("tblShopStockAudit", "shop_stock_audit_id", objSSA.ShopID, trans);
				text = "INSERT INTO tblShopStockAudit (shop_stock_audit_id,shop_id,shop_stock_audit_no,shop_stock_audit_date,comments,pos_code) Values (" + Conversions.ToString(objSSA.ShopStockAuditID) + "," + Conversions.ToString(objSSA.ShopID) + "," + Conversions.ToString(objSSA.ShopStockAuditNo) + ",'" + Strings.Format(objSSA.ShopStockAuditDate, "yyyy/MM/dd hh:mm:ss tt") + "',N'" + objSSA.Comments.Trim().Replace("'", "''") + "','" + objSSA.POSCode + "') ";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objSSA.ActivityLog.SQLType = "INSERT";
			objSSA.ActivityLog.TableName = "tblShopStockAudit";
			objSSA.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objSSA.ActivityLog, trans);
			AddDetail(objSSA, trans);
			objSSA.ActivityLog.FormAction = "Save";
			objSSA.ActivityLog.RefType = "Shop Stock Audit No";
			objSSA.ActivityLog.LogRef = Conversions.ToString(objSSA.ShopStockAuditNo);
			UtilityDAL.BuildActivityLog(objSSA.ActivityLog, trans);
			return true;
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

	private bool AddDetail(ShopStockAudit objSSA, SqlTransaction trans)
	{
		try
		{
			foreach (ShopStockAuditDetail stockAuditDetail in objSSA.StockAuditDetailList)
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
					text = "INSERT INTO tblShopStockAuditDetail (shop_stock_audit_id,shop_id,product_item_id,unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty) Values (" + Conversions.ToString(objSSA.ShopStockAuditID) + "," + Conversions.ToString(objSSA.ShopID) + "," + Conversions.ToString(stockAuditDetail.ProductItemID) + "," + Conversions.ToString(stockAuditDetail.ProductRate) + "," + Conversions.ToString(stockAuditDetail.SystemQty) + "," + Conversions.ToString(stockAuditDetail.Inventory1) + "," + Conversions.ToString(stockAuditDetail.Inventory2) + "," + Conversions.ToString(stockAuditDetail.Inventory3) + "," + Conversions.ToString(stockAuditDetail.Inventory4) + "," + Conversions.ToString(stockAuditDetail.TotalQty) + ")";
				}
				else
				{
					int maxID = new DALReports().GetMaxID("tblShopStockAuditDetail", "shop_stock_audit_detail_id", objSSA.ShopID, trans);
					text = "INSERT INTO tblShopStockAuditDetail (shop_stock_audit_detail_id,shop_stock_audit_id,shop_id,product_item_id,unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty) Values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objSSA.ShopStockAuditID) + "," + Conversions.ToString(objSSA.ShopID) + "," + Conversions.ToString(stockAuditDetail.ProductItemID) + "," + Conversions.ToString(stockAuditDetail.ProductRate) + "," + Conversions.ToString(stockAuditDetail.SystemQty) + "," + Conversions.ToString(stockAuditDetail.Inventory1) + "," + Conversions.ToString(stockAuditDetail.Inventory2) + "," + Conversions.ToString(stockAuditDetail.Inventory3) + "," + Conversions.ToString(stockAuditDetail.Inventory4) + "," + Conversions.ToString(stockAuditDetail.TotalQty) + ")";
				}
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				stockAuditDetail.ActivityLog.SQLType = "INSERT";
				stockAuditDetail.ActivityLog.TableName = "tblShopStockAuditDetail";
				stockAuditDetail.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(stockAuditDetail.ActivityLog, trans);
			}
			bool result = default(bool);
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private bool UpdateDetail(ShopStockAudit objSSA, SqlTransaction trans)
	{
		try
		{
			int num = default(int);
			foreach (ShopStockAuditDetail stockAuditDetail in objSSA.StockAuditDetailList)
			{
				string text;
				if (stockAuditDetail.ShopStockDetailID == 0)
				{
					try
					{
						num = 0 - (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery")) ? 1 : 0);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					if (num == 0)
					{
						text = "INSERT INTO tblShopStockAuditDetail (shop_stock_audit_id,shop_id,product_item_id,unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty) Values (" + Conversions.ToString(objSSA.ShopStockAuditID) + "," + Conversions.ToString(objSSA.ShopID) + "," + Conversions.ToString(stockAuditDetail.ProductItemID) + "," + Conversions.ToString(stockAuditDetail.ProductRate) + "," + Conversions.ToString(stockAuditDetail.SystemQty) + "," + Conversions.ToString(stockAuditDetail.Inventory1) + "," + Conversions.ToString(stockAuditDetail.Inventory2) + "," + Conversions.ToString(stockAuditDetail.Inventory3) + "," + Conversions.ToString(stockAuditDetail.Inventory4) + "," + Conversions.ToString(stockAuditDetail.TotalQty) + ")";
					}
					else
					{
						int maxID = new DALReports().GetMaxID("tblShopStockAuditDetail", "shop_stock_audit_detail_id", stockAuditDetail.ShopID, trans);
						text = "INSERT INTO tblShopStockAuditDetail (shop_stock_audit_detail_id,shop_stock_audit_id,shop_id,product_item_id,unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty) Values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objSSA.ShopStockAuditID) + "," + Conversions.ToString(objSSA.ShopID) + "," + Conversions.ToString(stockAuditDetail.ProductItemID) + "," + Conversions.ToString(stockAuditDetail.ProductRate) + "," + Conversions.ToString(stockAuditDetail.SystemQty) + "," + Conversions.ToString(stockAuditDetail.Inventory1) + "," + Conversions.ToString(stockAuditDetail.Inventory2) + "," + Conversions.ToString(stockAuditDetail.Inventory3) + "," + Conversions.ToString(stockAuditDetail.Inventory4) + "," + Conversions.ToString(stockAuditDetail.TotalQty) + ")";
					}
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					objSSA.ActivityLog.SQLType = "INSERT";
				}
				else
				{
					text = "UPDATE tblShopStockAuditDetail set system_qty=" + Conversions.ToString(stockAuditDetail.SystemQty) + ",unit_price=" + Conversions.ToString(stockAuditDetail.ProductRate) + ",inv1=" + Conversions.ToString(stockAuditDetail.Inventory1) + ",inv2=" + Conversions.ToString(stockAuditDetail.Inventory2) + ",inv3=" + Conversions.ToString(stockAuditDetail.Inventory3) + ",inv4=" + Conversions.ToString(stockAuditDetail.Inventory4) + ",total_qty=" + Conversions.ToString(stockAuditDetail.TotalQty) + " Where shop_stock_audit_detail_id=" + Conversions.ToString(stockAuditDetail.ShopStockDetailID) + " And shop_stock_audit_id=" + Conversions.ToString(objSSA.ShopStockAuditID) + " And shop_id=" + Conversions.ToString(objSSA.ShopID);
					string commandText2 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					objSSA.ActivityLog.SQLType = "UPDATE";
				}
				objSSA.ActivityLog.TableName = "tblShopStockAuditDetail";
				objSSA.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objSSA.ActivityLog, trans);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSSA.DeletedIDs, string.Empty, TextCompare: true) != 0)
			{
				string text = "Delete from tblShopStockAuditDetail Where (shop_stock_audit_detail_id in ( " + objSSA.DeletedIDs + ")) And shop_stock_audit_id = " + Conversions.ToString(objSSA.ShopStockAuditID) + " And shop_id=" + Conversions.ToString(objSSA.ShopID);
				string commandText3 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				objSSA.ActivityLog.SQLType = "Delete";
				objSSA.ActivityLog.TableName = "tblShopStockAuditDetail";
				objSSA.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objSSA.ActivityLog, trans);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		bool result = default(bool);
		return result;
	}

	private DateTime GetShopAuditDateTime(int AuditID, int ShopID)
	{
		try
		{
			string commandText = "Select tblShopStockAudit.shop_stock_audit_date FROM tblShopStockAudit Where shop_stock_audit_id=" + Conversions.ToString(AuditID) + " And tblShopStockAudit.shop_id=" + Conversions.ToString(ShopID);
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToDate(sqlDataReader["shop_stock_audit_date"]);
			}
			return DateAndTime.Now.Date;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string GetShopAuditPOSCode(int AuditID, int ShopID)
	{
		try
		{
			string commandText = "Select tblShopStockAudit.pos_code FROM tblShopStockAudit Where shop_stock_audit_id=" + Conversions.ToString(AuditID) + " And tblShopStockAudit.shop_id=" + Conversions.ToString(ShopID);
			return Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static double GetStockAuditNo()
	{
		try
		{
			string commandText = "Select (ISNULL(Max(shop_stock_audit_no), 0) + 1) As NextNo from tblShopStockAudit";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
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

	public bool Add(ShopStockAudit objSSA)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objSSA, sqlTransaction);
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

	public bool IsValidateForInsert(ShopStockAudit objSSA)
	{
		try
		{
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Shift_Type"), "Time", TextCompare: true) != 0) ? ("select transaction_time as closing_Dated, Daily_Transaction_Closed, Cash_difference from tblDefShopOpenBalance  where transaction_time=(select max(transaction_time)from tblDefShopOpenBalance  where shop_id = '" + Conversions.ToString(objSSA.ShopID) + "' and  closing_balance is not null GROUP BY shop_id) AND shop_id ='" + Conversions.ToString(objSSA.ShopID) + "'") : ("select transaction_time as closing_Dated, Daily_Transaction_Closed, Cash_difference from tblDefShopOpenBalance  where transaction_time=(select max(transaction_time)from tblDefShopOpenBalance  where shop_id = '" + Conversions.ToString(objSSA.ShopID) + "' and  closing_balance is not null GROUP BY shop_id) AND shop_id ='" + Conversions.ToString(objSSA.ShopID) + "'"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				if (DateTime.Compare(Conversions.ToDate(sqlDataReader["closing_dated"]), objSSA.ShopStockAuditDate) >= 0)
				{
					throw new Exception("Action Failed. Stock Audit date must be greater than the last closing date (" + Conversions.ToString(Conversions.ToDate(sqlDataReader["closing_dated"])) + ").");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return true;
	}

	public bool IsValidateForUpdate(ShopStockAudit objSSA)
	{
		try
		{
			try
			{
				CommonDAL commonDAL = new CommonDAL();
				DateTime shopStockAuditDate = objSSA.ShopStockAuditDate;
				string pOSCode = objSSA.POSCode;
				objSSA.POSCode = GetShopAuditPOSCode(objSSA.ShopStockAuditID, objSSA.ShopID);
				commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(objSSA.ShopID), objSSA.POSCode, objSSA.ShopStockAuditDate);
				objSSA.ShopStockAuditDate = shopStockAuditDate;
				objSSA.POSCode = pOSCode;
				commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(objSSA.ShopID), objSSA.POSCode, objSSA.ShopStockAuditDate);
				commonDAL = null;
				objSSA.ShopStockAuditDate = shopStockAuditDate;
				objSSA.POSCode = pOSCode;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool AuditValidation(ref ShopStockAudit objSSA)
	{
		try
		{
			DateTime minValue = DateTime.MinValue;
			DateTime dateTime = objSSA.ShopStockAuditDate;
			if (objSSA.ShopStockAuditID > 0)
			{
				dateTime = GetShopAuditDateTime(objSSA.ShopStockAuditID, objSSA.ShopID);
			}
			string commandText = "Select ISNULL(Max(Check_Date),'01/01/1900') As Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID=" + Conversions.ToString(objSSA.ShopID) + " And Status = 'Close'";
			minValue = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (!Information.IsNothing(minValue.Date) && ((DateTime.Compare(minValue.Date, objSSA.ShopStockAuditDate.Date) >= 0) | (DateTime.Compare(minValue, dateTime.Date) >= 0)))
			{
				throw new Exception("Action Failed. Stock Audit date must be greater than the last Physical Audit date (" + Conversions.ToString(minValue) + ").");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return true;
	}

	public bool Update(ShopStockAudit objSSA)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblShopStockAudit Set shop_stock_audit_date='" + Strings.Format(objSSA.ShopStockAuditDate, "yyyy/MM/dd hh:mm:ss tt") + "',comments=N'" + objSSA.Comments.Trim().Replace("'", "''") + "',pos_code='" + objSSA.POSCode + "' Where shop_stock_audit_id=" + Conversions.ToString(objSSA.ShopStockAuditID) + " And shop_id=" + Conversions.ToString(objSSA.ShopID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			UpdateDetail(objSSA, sqlTransaction);
			objSSA.ActivityLog.SQLType = "UPDATE";
			objSSA.ActivityLog.TableName = "tblShopStockAudit";
			objSSA.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objSSA.ActivityLog, sqlTransaction);
			objSSA.ActivityLog.FormAction = "Update";
			objSSA.ActivityLog.RefType = "Shop Stock Audit No";
			objSSA.ActivityLog.LogRef = Conversions.ToString(objSSA.ShopStockAuditNo);
			UtilityDAL.BuildActivityLog(objSSA.ActivityLog, sqlTransaction);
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

	public bool IsValidateForDelete(ShopStockAudit objSSA)
	{
		try
		{
			try
			{
				objSSA.ShopStockAuditDate = GetShopAuditDateTime(objSSA.ShopStockAuditID, objSSA.ShopID);
				objSSA.POSCode = GetShopAuditPOSCode(objSSA.ShopStockAuditID, objSSA.ShopID);
				CommonDAL commonDAL = new CommonDAL();
				commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(objSSA.ShopID), objSSA.POSCode, objSSA.ShopStockAuditDate);
				commonDAL = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool Deleted(ShopStockAudit objSSA)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblShopStockAuditDetail WHERE shop_stock_audit_id=" + Conversions.ToString(objSSA.ShopStockAuditID) + " And shop_id=" + Conversions.ToString(objSSA.ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objSSA.ActivityLog.SQLType = "DELETE";
			objSSA.ActivityLog.TableName = "tblShopStockAuditDetail";
			objSSA.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objSSA.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblShopStockAudit WHERE shop_stock_audit_id=" + Conversions.ToString(objSSA.ShopStockAuditID) + " And shop_id=" + Conversions.ToString(objSSA.ShopID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objSSA.ActivityLog.SQLType = "DELETE";
			objSSA.ActivityLog.TableName = "tblShopStockAudit";
			objSSA.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objSSA.ActivityLog, sqlTransaction);
			objSSA.ActivityLog.FormAction = "Delete";
			objSSA.ActivityLog.RefType = "Shop Stock Audit No.";
			objSSA.ActivityLog.LogRef = Conversions.ToString(objSSA.ShopStockAuditNo);
			UtilityDAL.BuildActivityLog(objSSA.ActivityLog, sqlTransaction);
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

	public DataTable GetDetail(int ShopID, int Product_Item_ID, string strCondition = "")
	{
		try
		{
			string text = "Select TOP 100 PERCENT 0 As ShopAuditDetailID,tblProductItem.Product_Item_ID AS [Product Item ID],";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " tblDefProducts.Product_number AS [Product Code],") : (text + " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code],"));
			text += "tblDefProducts.item_name AS [Product Name],tblDefSizes.field_name AS Size,tblDefCombinitions.field_name AS Color,tblDefProductPrice.product_price AS [Product Rate],ISNULL(Transfer.TQ,0)-ISNULL(Sale.SQ,0) As [System Qty],0 As [Inv1],0 As [Inv2],0 As [Inv3],0 As [Inv4],0 As [Total Qty],-(ISNULL(Transfer.TQ,0)-ISNULL(Sale.SQ,0)) As [Difference],-(ISNULL(Transfer.TQ,0)-ISNULL(Sale.SQ,0))*tblDefProductPrice.product_price As [Difference Value] FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN ";
			text = text + "(SELECT wtd.product_item_id,ISNULL(SUM(wtd.transfer_Qty),0) AS TQ FROM tblWarehouseTransfer wt INNER JOIN tblWarehouseTransferDetail wtd ON wt.warehouse_Transfer_id = wtd.warehouse_Transfer_id And wt.shop_id = wtd.shop_id WHERE product_item_id=" + Conversions.ToString(Product_Item_ID) + " And wt.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY wtd.product_item_id) Transfer ON tblProductItem.product_item_id = Transfer.product_item_id LEFT OUTER JOIN ";
			text = text + "(SELECT tblSalesLineItems.Product_Item_ID,ISNULL(SUM(tblSalesLineItems.qty),0) AS SQ FROM  tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id Where product_item_id=" + Conversions.ToString(Product_Item_ID) + " And tblSales.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY tblSalesLineItems.Product_Item_ID) Sale ON tblProductItem.product_item_id = Sale.product_item_id ";
			text = text + " Where (tblDefProductPrice.end_date IS NULL) And tblProductItem.Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetDetail(int ShopID, string strCondition)
	{
		try
		{
			string text = "Select TOP 100 PERCENT 0 As ShopAuditDetailID,tblProductItem.Product_Item_ID AS [Product Item ID],";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " tblDefProducts.Product_number AS [Product Code],") : (text + " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code],"));
			text += "tblDefProducts.item_name AS [Product Name],tblDefSizes.field_name AS Size,tblDefCombinitions.field_name AS Color,tblDefProductPrice.product_price AS [Product Rate],ISNULL(Transfer.TQ,0)-ISNULL(Sale.SQ,0) As [System Qty],0 As [Inv1],0 As [Inv2],0 As [Inv3],0 As [Inv4],0 As [Total Qty],-(ISNULL(Transfer.TQ,0)-ISNULL(Sale.SQ,0)) As [Difference],-(ISNULL(Transfer.TQ,0)-ISNULL(Sale.SQ,0))*tblDefProductPrice.product_price As [Difference Value] FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN ";
			text = text + "(SELECT wtd.product_item_id,ISNULL(SUM(wtd.transfer_Qty),0) AS TQ FROM tblWarehouseTransfer wt INNER JOIN tblWarehouseTransferDetail wtd ON wt.warehouse_Transfer_id = wtd.warehouse_Transfer_id And wt.shop_id = wtd.shop_id WHERE wt.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY wtd.product_item_id) Transfer ON tblProductItem.product_item_id = Transfer.product_item_id LEFT OUTER JOIN ";
			text = text + "(SELECT tblSalesLineItems.Product_Item_ID,ISNULL(SUM(tblSalesLineItems.qty),0) AS SQ FROM  tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id Where tblSales.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY tblSalesLineItems.Product_Item_ID) Sale ON tblProductItem.product_item_id = Sale.product_item_id ";
			text = text + " Where " + strCondition + " And tblDefProductPrice.end_date IS NULL ORDER BY tblDefProducts.Product_number,tblDefCombinitions.field_code,tblDefSizes.field_code";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT SSA.shop_id,'[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name As Shop,SSA.shop_stock_audit_ID AS [Audit ID],SSA.shop_stock_audit_Date As [Audit Date],SSA.shop_stock_audit_no AS [Audit No],Convert(Numeric,SUM(SSAd.total_qty)) AS [Total Qty],Convert(Numeric,SUM(SSAd.total_qty*SSAd.unit_Price)) AS [Total Value],SSA.comments [Comments] FROM tblShopStockAudit SSA Left JOIN tblShopStockAuditDetail SSAd ON SSA.shop_stock_audit_id = SSAd.shop_stock_audit_id And SSA.shop_id = SSAd.shop_id Left JOIN tblDefShops ON SSA.shop_id = tblDefShops.shop_id " + strCondition + " GROUP BY SSA.shop_id,SSA.shop_stock_audit_id,SSA.shop_stock_audit_date,SSA.shop_stock_audit_no,'[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name,SSA.comments ORDER BY  '[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name,SSA.shop_stock_audit_id,SSA.shop_stock_audit_date";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable RetrieveRecord(int TransferID, int ShopID)
	{
		try
		{
			string text = "SELECT  TOP 100 PERCENT tblValues.shop_stock_audit_detail_id [AuditDetailID],tblDetail.Product_Item_ID [Product Item ID],tblDetail.ProductCode [Product Code],tblDetail.ProductName [Product Name],tblDetail.ProductSize [Size],tblDetail.Combinition [Color],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),tblValues.unit_price) [Product Rate],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.system_qty) [System Qty],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.inv1) [Inv1],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.inv2) [Inv2],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.Inv3) [Inv3],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.inv4) [Inv4],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.total_qty) [Total Qty],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.total_qty-tblValues.system_qty) [Difference],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),tblValues.unit_price*(tblValues.total_qty-tblValues.system_qty)) [Difference Value] FROM ";
			text += "(SELECT .tblProductItem.Product_Item_ID,";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS ProductCode,") : (text + " dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code AS ProductCode,"));
			text += " dbo.tblDefProducts.item_name AS ProductName, dbo.tblDefSizes.field_name AS ProductSize,dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,dbo.tblDefProductPrice.product_price FROM dbo.tblDefProducts LEFT JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id LEFT JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail ";
			text = text + " INNER JOIN (SELECT  sad.shop_stock_audit_detail_id,product_item_id,sad.unit_price,system_qty,inv1,inv2,inv3,inv4,total_qty FROM tblShopStockAudit sa,tblShopStockAuditDetail sad WHERE (sa.shop_stock_audit_id=" + Conversions.ToString(TransferID) + " And sa.shop_id=" + Conversions.ToString(ShopID) + ") AND sa.shop_stock_audit_id = sad.shop_stock_audit_id And sa.shop_id = sad.shop_id) tblValues ON tblDetail.Product_Item_ID = tblValues.product_item_id ORDER BY tblDetail.Combinition";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}
}
