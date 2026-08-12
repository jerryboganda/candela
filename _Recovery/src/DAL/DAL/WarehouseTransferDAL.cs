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
public class WarehouseTransferDAL
{
	[DebuggerNonUserCode]
	public WarehouseTransferDAL()
	{
	}

	private bool Add(WarehouseTransfer objWT, SqlTransaction trans)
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
				text = "INSERT INTO tblWarehouseTransfer (shop_id,warehouse_transfer_no,warehouse_transfer_date,comments) Values (" + Conversions.ToString(objWT.ShopID) + "," + Conversions.ToString(objWT.WarehouseTransferNo) + ",'" + Strings.Format(objWT.WarehouseTransferDate, "yyyy/MM/dd hh:mm:ss tt") + "',N'" + objWT.Comments.Trim().Replace("'", "''") + "') Select Ident_Current('tblWarehouseTransfer')";
				objWT.WarehouseTransferID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			}
			else
			{
				objWT.WarehouseTransferID = new DALReports().GetMaxID("tblWarehouseTransfer", "warehouse_Transfer_id", objWT.ShopID, trans);
				text = "INSERT INTO tblWarehouseTransfer (warehouse_Transfer_id,shop_id,warehouse_transfer_no,warehouse_transfer_date,comments) Values (" + Conversions.ToString(objWT.WarehouseTransferID) + "," + Conversions.ToString(objWT.ShopID) + "," + Conversions.ToString(objWT.WarehouseTransferNo) + ",'" + Strings.Format(objWT.WarehouseTransferDate, "yyyy/MM/dd hh:mm:ss tt") + "',N'" + objWT.Comments.Trim().Replace("'", "''") + "') ";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objWT.ActivityLog.SQLType = "INSERT";
			objWT.ActivityLog.TableName = "tblWarehouseTransfer";
			objWT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objWT.ActivityLog, trans);
			AddDetail(objWT, trans);
			objWT.ActivityLog.FormAction = "Save";
			objWT.ActivityLog.RefType = "Warehouse Transfer No.";
			objWT.ActivityLog.LogRef = Conversions.ToString(objWT.WarehouseTransferNo);
			UtilityDAL.BuildActivityLog(objWT.ActivityLog, trans);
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

	private bool AddDetail(WarehouseTransfer objWT, SqlTransaction trans)
	{
		try
		{
			foreach (WarehouseTransferDetail transferDetail in objWT.TransferDetailList)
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
					text = "INSERT INTO tblWarehouseTransferDetail (warehouse_transfer_id,shop_id,product_item_id,unit_price,transfer_qty,warehouse_inventory,shop_inventory) Values (" + Conversions.ToString(objWT.WarehouseTransferID) + "," + Conversions.ToString(objWT.ShopID) + "," + Conversions.ToString(transferDetail.Product_Item_ID) + "," + Conversions.ToString(transferDetail.ProductRate) + "," + Conversions.ToString(transferDetail.TransferQty) + "," + Conversions.ToString(transferDetail.WarehouseQty) + "," + Conversions.ToString(transferDetail.ShopQty) + ")";
				}
				else
				{
					int maxID = new DALReports().GetMaxID("tblWarehouseTransferDetail", "warehouse_Transfer_Detail_id", objWT.ShopID, trans);
					text = "INSERT INTO tblWarehouseTransferDetail (warehouse_Transfer_Detail_id,warehouse_transfer_id,shop_id,product_item_id,unit_price,transfer_qty,warehouse_inventory,shop_inventory) Values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objWT.WarehouseTransferID) + "," + Conversions.ToString(objWT.ShopID) + "," + Conversions.ToString(transferDetail.Product_Item_ID) + "," + Conversions.ToString(transferDetail.ProductRate) + "," + Conversions.ToString(transferDetail.TransferQty) + "," + Conversions.ToString(transferDetail.WarehouseQty) + "," + Conversions.ToString(transferDetail.ShopQty) + ")";
				}
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				transferDetail.ActivityLog.SQLType = "INSERT";
				transferDetail.ActivityLog.TableName = "tblWarehouseTransferDetail";
				transferDetail.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(transferDetail.ActivityLog, trans);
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

	private bool UpdateDetail(WarehouseTransfer objWT, SqlTransaction trans)
	{
		try
		{
			foreach (WarehouseTransferDetail transferDetail in objWT.TransferDetailList)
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
				if (transferDetail.TransferDetailID == 0)
				{
					if (!flag)
					{
						text = "INSERT INTO tblWarehouseTransferDetail (warehouse_transfer_id,shop_id,product_item_id,unit_price,transfer_qty,warehouse_inventory,shop_inventory) Values (" + Conversions.ToString(objWT.WarehouseTransferID) + "," + Conversions.ToString(objWT.ShopID) + "," + Conversions.ToString(transferDetail.Product_Item_ID) + "," + Conversions.ToString(transferDetail.ProductRate) + "," + Conversions.ToString(transferDetail.TransferQty) + "," + Conversions.ToString(transferDetail.WarehouseQty) + "," + Conversions.ToString(transferDetail.ShopQty) + ")";
					}
					else
					{
						int maxID = new DALReports().GetMaxID("tblWarehouseTransferDetail", "warehouse_Transfer_Detail_id", objWT.ShopID, trans);
						text = "INSERT INTO tblWarehouseTransferDetail (warehouse_Transfer_Detail_id,warehouse_transfer_id,shop_id,product_item_id,unit_price,transfer_qty,warehouse_inventory,shop_inventory) Values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objWT.WarehouseTransferID) + "," + Conversions.ToString(objWT.ShopID) + "," + Conversions.ToString(transferDetail.Product_Item_ID) + "," + Conversions.ToString(transferDetail.ProductRate) + "," + Conversions.ToString(transferDetail.TransferQty) + "," + Conversions.ToString(transferDetail.WarehouseQty) + "," + Conversions.ToString(transferDetail.ShopQty) + ")";
					}
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					objWT.ActivityLog.SQLType = "INSERT";
				}
				else
				{
					text = "Update tblWarehouseTransferDetail set transfer_qty=" + Conversions.ToString(transferDetail.TransferQty) + ",unit_price=" + Conversions.ToString(transferDetail.ProductRate) + " Where warehouse_transfer_detail_id=" + Conversions.ToString(transferDetail.TransferDetailID) + " And warehouse_transfer_id=" + Conversions.ToString(objWT.WarehouseTransferID) + " And shop_id=" + Conversions.ToString(objWT.ShopID);
					string commandText2 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					objWT.ActivityLog.SQLType = "UPDATE";
				}
				objWT.ActivityLog.TableName = "tblWarehouseTransferDetail";
				objWT.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objWT.ActivityLog, trans);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objWT.DeletedIDs, string.Empty, TextCompare: true) != 0)
			{
				string text = "Delete from tblWarehouseTransferDetail Where (warehouse_transfer_detail_id in ( " + objWT.DeletedIDs + ")) and warehouse_transfer_id = " + Conversions.ToString(objWT.WarehouseTransferID) + " And shop_id=" + Conversions.ToString(objWT.ShopID);
				string commandText3 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				objWT.ActivityLog.SQLType = "Delete";
				objWT.ActivityLog.TableName = "tblWarehouseTransferDetail";
				objWT.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objWT.ActivityLog, trans);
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

	private DateTime GetTransferDateTime(int TransferID, int ShopID)
	{
		try
		{
			string commandText = "Select tblWarehouseTransfer.warehouse_transfer_date AS [Transfer Date] FROM tblWarehouseTransfer  WHERE tblWarehouseTransfer.warehouse_transfer_id = " + Conversions.ToString(TransferID) + " AND tblWarehouseTransfer.shop_id = " + Conversions.ToString(ShopID);
			return Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DateTime GetAuditDateTime(int ShopID)
	{
		try
		{
			string commandText = "Select ISNULL(Max(shop_stock_audit_date),'01/01/1900') from tblShopStockAudit Where shop_id=" + Conversions.ToString(ShopID);
			return Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static double GetTransferNo()
	{
		try
		{
			string commandText = "Select (ISNULL(Max(warehouse_transfer_no), 0) + 1) As NextNo from tblWarehouseTransfer";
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

	public bool IsValidateForEditDelete(WarehouseTransfer objWT)
	{
		try
		{
			try
			{
				objWT.WarehouseTransferDate = GetTransferDateTime(objWT.WarehouseTransferID, objWT.ShopID);
				DateTime auditDateTime = GetAuditDateTime(objWT.ShopID);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objWT.WarehouseTransferDate.ToString(), auditDateTime.ToString(), TextCompare: true) < 0)
				{
					throw new Exception("Transfer date is less than last shop stock audit. \r\nTherefore transfer can't be Updated/Deleted");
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool Add(WarehouseTransfer objWT)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objWT, sqlTransaction);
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

	public bool Update(WarehouseTransfer objWT)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblWarehouseTransfer Set warehouse_transfer_date='" + Strings.Format(objWT.WarehouseTransferDate, "yyyy/MM/dd hh:mm:ss tt") + "',comments=N'" + objWT.Comments.Trim().Replace("'", "''") + "' Where warehouse_transfer_id=" + Conversions.ToString(objWT.WarehouseTransferID) + " And shop_id=" + Conversions.ToString(objWT.ShopID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			UpdateDetail(objWT, sqlTransaction);
			objWT.ActivityLog.SQLType = "UPDATE";
			objWT.ActivityLog.TableName = "tblWarehouseTransfer";
			objWT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objWT.ActivityLog, sqlTransaction);
			objWT.ActivityLog.FormAction = "Update";
			objWT.ActivityLog.RefType = "Warehouse Transfer No";
			objWT.ActivityLog.LogRef = Conversions.ToString(objWT.WarehouseTransferNo);
			UtilityDAL.BuildActivityLog(objWT.ActivityLog, sqlTransaction);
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

	public bool Deleted(WarehouseTransfer objWT)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblWarehouseTransferDetail WHERE warehouse_transfer_id=" + Conversions.ToString(objWT.WarehouseTransferID) + " And shop_id=" + Conversions.ToString(objWT.ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objWT.ActivityLog.SQLType = "DELETE";
			objWT.ActivityLog.TableName = "tblWarehouseTransferDetail";
			objWT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objWT.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblWarehouseTransfer WHERE warehouse_transfer_id=" + Conversions.ToString(objWT.WarehouseTransferID) + " And shop_id=" + Conversions.ToString(objWT.ShopID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objWT.ActivityLog.SQLType = "DELETE";
			objWT.ActivityLog.TableName = "tblWarehouseTransfer";
			objWT.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objWT.ActivityLog, sqlTransaction);
			objWT.ActivityLog.FormAction = "Delete";
			objWT.ActivityLog.RefType = "Warehouse Transfer No.";
			objWT.ActivityLog.LogRef = Conversions.ToString(objWT.WarehouseTransferNo);
			UtilityDAL.BuildActivityLog(objWT.ActivityLog, sqlTransaction);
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
			string text = "Select TOP 100 PERCENT 0 As TransferDetailID,tblProductItem.Product_Item_ID AS [Product Item ID],";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " tblDefProducts.Product_number AS [Product Code],") : (text + " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code],"));
			text += "tblDefProducts.item_name AS [Product Name],tblDefSizes.field_name AS Size,tblDefCombinitions.field_name AS Color,tblDefProductPrice.product_price AS [Product Rate],ISNULL(PhysicalQty.PhyQty,0)+ISNULL(GRN.GRNQ,0)+ISNULL(GRR.GRRQ,0)-ISNULL(Transfer.TQ,0) As [WH Qty],ISNULL(Transfer.TQ,0)-ISNULL(Sale.SQ,0) As [Shop Qty],0 As [Transfer Qty],0 As [Total] FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN ";
			text = text + "(SELECT tblPhysicalInventoryItems.Product_Item_ID,ISNULL(SUM(tblPhysicalInventoryItems.Physical_Quantity),0) AS PhyQty FROM tblPhysicalInventoryChecks INNER JOIN tblPhysicalInventoryItems ON tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id And tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id WHERE tblPhysicalInventoryChecks.check_date = (Select ISNULL(Max(check_Date),'01/01/1900') from tblPhysicalInventoryChecks Where Status = 'Close' And shop_id=" + Conversions.ToString(ShopID) + ") And Product_Item_id=" + Conversions.ToString(Product_Item_ID) + " And tblPhysicalInventoryChecks.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY Product_Item_ID) PhysicalQty ON tblProductItem.Product_Item_ID = PhysicalQty.Product_Item_ID LEFT OUTER JOIN ";
			text = text + "(SELECT tblProductionInventory.Product_Item_ID,ISNULL(SUM(tblProductionInventory.Purchase_qty),0) AS GRNQ FROM tblSupplierInvoice INNER JOIN tblProductionInventory ON tblSupplierInvoice.shop_id = tblProductionInventory.shop_id And tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No WHERE tblSupplierInvoice.bill_date > (Select ISNULL(Max(check_Date),'01/01/1900') from tblPhysicalInventoryChecks Where Status = 'Close' And shop_id=" + Conversions.ToString(ShopID) + ") And product_item_id=" + Conversions.ToString(Product_Item_ID) + " And tblSupplierInvoice.shop_id=" + Conversions.ToString(ShopID) + " And tblProductionInventory.batch_type=N'" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' GROUP BY tblProductionInventory.Product_Item_ID) GRN ON tblProductItem.Product_Item_ID = GRN.Product_Item_ID LEFT OUTER JOIN ";
			text = text + "(SELECT tblProductionInventory.Product_Item_ID,ISNULL(SUM(tblProductionInventory.Transfer_quantity),0) AS GRRQ FROM tblProductionInventory INNER JOIN tblSuppPurchaseReturn ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id And tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno WHERE tblProductionInventory.batch_type = N'" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "' And product_item_id=" + Conversions.ToString(Product_Item_ID) + " And tblSuppPurchaseReturn.shop_id=" + Conversions.ToString(ShopID) + " And tblSuppPurchaseReturn.return_date > (Select ISNULL(Max(check_Date),'01/01/1900') from tblPhysicalInventoryChecks Where Status = 'Close' And shop_id=" + Conversions.ToString(ShopID) + ") GROUP BY tblProductionInventory.Product_Item_ID) GRR ON tblProductItem.Product_Item_id = GRR.Product_Item_id LEFT OUTER JOIN ";
			text = text + "(SELECT wtd.product_item_id,ISNULL(SUM(wtd.transfer_Qty),0) AS TQ FROM tblWarehouseTransfer wt INNER JOIN tblWarehouseTransferDetail wtd ON wt.warehouse_Transfer_id = wtd.warehouse_Transfer_id And wt.shop_id = wtd.shop_id WHERE product_item_id=" + Conversions.ToString(Product_Item_ID) + " And wt.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY wtd.product_item_id) Transfer ON tblProductItem.product_item_id = Transfer.product_item_id LEFT OUTER JOIN ";
			text = text + "(SELECT tblSalesLineItems.Product_Item_ID,ISNULL(SUM(tblSalesLineItems.qty),0) AS SQ FROM  tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id Where product_item_id=" + Conversions.ToString(Product_Item_ID) + " And tblSales.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY tblSalesLineItems.Product_Item_ID) Sale ON tblProductItem.product_item_id = Sale.product_item_id ";
			text = text + "Where (tblDefProductPrice.end_date IS NULL) And tblProductItem.Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code";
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
			string text = "Select TOP 100 PERCENT 0 As TransferDetailID,tblProductItem.Product_Item_ID AS [Product Item ID],";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " tblDefProducts.Product_number AS [Product Code],") : (text + " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code],"));
			text += "tblDefProducts.item_name AS [Product Name],tblDefSizes.field_name AS Size,tblDefCombinitions.field_name AS Color,tblDefProductPrice.product_price AS [Product Rate],ISNULL(PhysicalQty.PhyQty,0)+ISNULL(GRN.GRNQ,0)+ISNULL(GRR.GRRQ,0)-ISNULL(Transfer.TQ,0) As [WH Qty],ISNULL(Transfer.TQ,0)-ISNULL(Sale.SQ,0) As [Shop Qty],0 As [Transfer Qty],0 As [Total] FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN ";
			text = text + "(SELECT tblPhysicalInventoryItems.Product_Item_ID,ISNULL(SUM(tblPhysicalInventoryItems.Physical_Quantity),0) AS PhyQty FROM tblPhysicalInventoryChecks INNER JOIN tblPhysicalInventoryItems ON tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id And tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id WHERE tblPhysicalInventoryChecks.check_date = (Select ISNULL(Max(check_Date),'01/01/1900') from tblPhysicalInventoryChecks Where Status = 'Close' And shop_id=" + Conversions.ToString(ShopID) + ") And tblPhysicalInventoryChecks.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY Product_Item_ID) PhysicalQty ON tblProductItem.Product_Item_ID = PhysicalQty.Product_Item_ID LEFT OUTER JOIN ";
			text = text + "(SELECT tblProductionInventory.Product_Item_ID,ISNULL(SUM(tblProductionInventory.Purchase_qty),0) AS GRNQ FROM tblSupplierInvoice INNER JOIN tblProductionInventory ON tblSupplierInvoice.shop_id = tblProductionInventory.shop_id And tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No WHERE tblSupplierInvoice.bill_date > (Select ISNULL(Max(check_Date),'01/01/1900') from tblPhysicalInventoryChecks Where Status = 'Close' And shop_id=" + Conversions.ToString(ShopID) + ") And tblSupplierInvoice.shop_id=" + Conversions.ToString(ShopID) + " And tblProductionInventory.batch_type=N'" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' GROUP BY tblProductionInventory.Product_Item_ID) GRN ON tblProductItem.Product_Item_ID = GRN.Product_Item_ID LEFT OUTER JOIN ";
			text = text + "(SELECT tblProductionInventory.Product_Item_ID,ISNULL(SUM(tblProductionInventory.Transfer_quantity),0) AS GRRQ FROM tblProductionInventory INNER JOIN tblSuppPurchaseReturn ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id And tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno WHERE tblProductionInventory.batch_type = N'" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "' And tblSuppPurchaseReturn.shop_id=" + Conversions.ToString(ShopID) + " And tblSuppPurchaseReturn.return_date > (Select ISNULL(Max(check_Date),'01/01/1900') from tblPhysicalInventoryChecks Where Status = 'Close' And shop_id=" + Conversions.ToString(ShopID) + ") GROUP BY tblProductionInventory.Product_Item_ID) GRR ON tblProductItem.Product_Item_id = GRR.Product_Item_id LEFT OUTER JOIN ";
			text = text + "(SELECT wtd.product_item_id,ISNULL(SUM(wtd.transfer_Qty),0) AS TQ FROM tblWarehouseTransfer wt INNER JOIN tblWarehouseTransferDetail wtd ON wt.warehouse_Transfer_id = wtd.warehouse_Transfer_id And wt.shop_id = wtd.shop_id WHERE wt.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY wtd.product_item_id) Transfer ON tblProductItem.product_item_id = Transfer.product_item_id LEFT OUTER JOIN ";
			text = text + "(SELECT tblSalesLineItems.Product_Item_ID,ISNULL(SUM(tblSalesLineItems.qty),0) AS SQ FROM  tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id Where tblSales.shop_id=" + Conversions.ToString(ShopID) + " GROUP BY tblSalesLineItems.Product_Item_ID) Sale ON tblProductItem.product_item_id = Sale.product_item_id ";
			text = text + "Where " + strCondition + " And (tblDefProductPrice.end_date IS NULL) ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code";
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
			string selectCommandText = "SELECT wt.shop_id,'[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name As Shop,wt.warehouse_transfer_ID AS [Transfer ID],wt.warehouse_transfer_date As [Transfer Date],wt.warehouse_transfer_no AS [Transfer No],Convert(Numeric,SUM(wtd.transfer_qty)) AS [Transfer Qty],Convert(Numeric,SUM(wtd.transfer_Qty*wtd.unit_Price)) AS [Total Value],wt.comments [Comments] FROM tblWarehouseTransfer wt Left JOIN tblWarehouseTransferDetail wtd ON wt.warehouse_transfer_id = wtd.warehouse_transfer_id And wt.shop_id = wtd.shop_id Left JOIN tblDefShops ON wt.shop_id = tblDefShops.shop_id " + strCondition + " GROUP BY wt.shop_id,wt.warehouse_transfer_id,wt.warehouse_transfer_date,wt.warehouse_transfer_no,'[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name,wt.comments ORDER BY  '[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name,wt.warehouse_transfer_id,wt.warehouse_transfer_date";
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
			string text = "SELECT  TOP 100 PERCENT tblValues.warehouse_transfer_detail_id [TransferDetailID],tblDetail.Product_Item_ID [Product Item ID],tblDetail.ProductCode [Product Code],tblDetail.ProductName [Product Name],tblDetail.ProductSize [Size],tblDetail.Combinition [Color],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),tblValues.unit_price) [Product Rate],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.warehouse_Inventory) [Wh Qty],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.shop_Inventory) [Shop Qty],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.Transfer_Qty) [Transfer Qty],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),tblValues.unit_price*tblValues.transfer_qty) [Total] FROM ";
			text += "(SELECT .tblProductItem.Product_Item_ID,";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS ProductCode,") : (text + " dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code AS ProductCode,"));
			text += " dbo.tblDefProducts.item_name AS ProductName, dbo.tblDefSizes.field_name AS ProductSize,dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,dbo.tblDefProductPrice.product_price FROM dbo.tblDefProducts LEFT JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id LEFT JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail ";
			text = text + " INNER JOIN (SELECT  wtd.warehouse_transfer_detail_id, product_item_id, wtd.unit_price,Warehouse_Inventory,shop_inventory,transfer_qty FROM tblWarehouseTransfer wt,tblWarehouseTransferDetail wtd WHERE (wt.warehouse_transfer_id=" + Conversions.ToString(TransferID) + " And wt.shop_id=" + Conversions.ToString(ShopID) + ") AND wt.warehouse_transfer_id = wtd.warehouse_transfer_id And wt.shop_id = wtd.shop_id) tblValues ON tblDetail.Product_Item_ID = tblValues.product_item_id ORDER BY tblDetail.Combinition";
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
