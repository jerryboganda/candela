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
public class AdvanceOrderingDAL
{
	[DebuggerNonUserCode]
	public AdvanceOrderingDAL()
	{
	}

	private bool Add(AdvanceOrdering objOrder, SqlTransaction trans)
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
				text = "INSERT INTO tblAdvanceOrder (order_no,order_date,shop_id,member_id,order_ref_no,due_date,order_Comment,transaction_time,order_status,MemberShopId,employee_id) VALUES (" + Conversions.ToString(objOrder.OrderNo) + ",'" + Strings.Format(objOrder.OrderDate, "yyyy-MM-dd") + " " + Strings.Format(objOrder.OrderDate, "hh:mm:ss tt") + "'," + Conversions.ToString(objOrder.ShopID) + "," + Conversions.ToString(objOrder.MemberID) + ",N'" + objOrder.RefNo.Trim().Replace("'", "''") + "','" + Strings.Format(objOrder.DueDate, "yyyy-MM-dd") + "',N'" + objOrder.Comments.Trim().Replace("'", "''") + "','" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd hh:mm:ss tt") + "',0," + Conversions.ToString(objOrder.membershopID) + "," + Conversions.ToString(objOrder.employeeID) + ")  Select Ident_Current('tblAdvanceOrder')";
				objOrder.OrderID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			}
			else
			{
				objOrder.OrderID = new DALReports().GetMaxID("tblAdvanceOrder", "order_id", objOrder.ShopID, trans);
				text = "INSERT INTO tblAdvanceOrder (order_id,order_no,order_date,shop_id,member_id,order_ref_no,due_date,order_Comment,transaction_time,order_status,membershopID,employee_id) VALUES (" + Conversions.ToString(objOrder.OrderID) + "," + Conversions.ToString(objOrder.OrderNo) + ",'" + Strings.Format(objOrder.OrderDate, "yyyy-MM-dd") + " " + Strings.Format(objOrder.OrderDate, "hh:mm:ss tt") + "'," + Conversions.ToString(objOrder.ShopID) + "," + Conversions.ToString(objOrder.MemberID) + ",N'" + objOrder.RefNo.Trim().Replace("'", "''") + "','" + Strings.Format(objOrder.DueDate, "yyyy-MM-dd") + "',N'" + objOrder.Comments.Trim().Replace("'", "''") + "','" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd hh:mm:ss tt") + "',0," + Conversions.ToString(objOrder.membershopID) + "," + Conversions.ToString(objOrder.employeeID) + ") ";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objOrder.ActivityLog.SQLType = "INSERT";
			objOrder.ActivityLog.TableName = "tblAdvanceOrder";
			objOrder.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objOrder.ActivityLog, trans);
			AddDetail(objOrder, trans);
			objOrder.ActivityLog.FormAction = "Save";
			objOrder.ActivityLog.RefType = "Order No.";
			objOrder.ActivityLog.LogRef = Conversions.ToString(objOrder.OrderNo);
			UtilityDAL.BuildActivityLog(objOrder.ActivityLog, trans);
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

	private bool AddDetail(AdvanceOrdering objOrder, SqlTransaction trans)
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
			foreach (AdvanceOrderingDetail item in objOrder.AdvanceOrderDetail)
			{
				string text;
				if (!flag)
				{
					text = "INSERT INTO tblAdvanceOrderDetail (shop_id,order_id,product_Item_ID,unit_price,qty) Values (" + Conversions.ToString(objOrder.ShopID) + "," + Conversions.ToString(objOrder.OrderID) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.Product_Unit_Price) + "," + Conversions.ToString(item.order_Qty) + ")";
				}
				else
				{
					int maxID = new DALReports().GetMaxID("tblAdvanceOrderDetail", "order_detail_id", objOrder.ShopID, trans);
					text = "INSERT INTO tblAdvanceOrderDetail (order_detail_id,shop_id,order_id,product_Item_ID,unit_price,qty) Values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objOrder.ShopID) + "," + Conversions.ToString(objOrder.OrderID) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.Product_Unit_Price) + "," + Conversions.ToString(item.order_Qty) + ")";
				}
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblAdvanceOrderDetail";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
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

	private bool UpdateDetail(AdvanceOrdering objOrder, SqlTransaction trans)
	{
		try
		{
			foreach (AdvanceOrderingDetail item in objOrder.AdvanceOrderDetail)
			{
				string text;
				if (item.Order_Detail_ID == 0)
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
					if (!flag)
					{
						text = "INSERT INTO tblAdvanceOrderDetail (shop_id,order_id,product_Item_ID,unit_price,qty) Values (" + Conversions.ToString(objOrder.ShopID) + "," + Conversions.ToString(objOrder.OrderID) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.Product_Unit_Price) + "," + Conversions.ToString(item.order_Qty) + ") Select Ident_Current('tblAdvanceOderDetail')";
						int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
					}
					else
					{
						int maxID = new DALReports().GetMaxID("tblAdvanceOrderDetail", "order_detail_id", objOrder.ShopID, trans);
						text = "INSERT INTO tblAdvanceOrderDetail (order_detail_id,shop_id,order_id,product_Item_ID,unit_price,qty) Values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objOrder.ShopID) + "," + Conversions.ToString(objOrder.OrderID) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.Product_Unit_Price) + "," + Conversions.ToString(item.order_Qty) + ") Select Ident_Current('tblAdvanceOderDetail')";
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					}
					objOrder.ActivityLog.SQLType = "INSERT";
				}
				else
				{
					text = "Update tblAdvanceOrderDetail set qty=" + Conversions.ToString(item.order_Qty) + ",unit_price=" + Conversions.ToString(item.Product_Unit_Price) + " Where order_detail_id=" + Conversions.ToString(item.Order_Detail_ID) + " And order_id=" + Conversions.ToString(objOrder.OrderID) + " And shop_id=" + Conversions.ToString(objOrder.ShopID);
					string commandText2 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					objOrder.ActivityLog.SQLType = "UPDATE";
				}
				objOrder.ActivityLog.TableName = "tblAdvanceOrderDetail";
				objOrder.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objOrder.ActivityLog, trans);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objOrder.DeletedIDs, string.Empty, TextCompare: true) != 0)
			{
				string text = "Delete from tblAdvanceOrderDetail Where (order_detail_id in ( " + objOrder.DeletedIDs + ")) and order_id = " + Conversions.ToString(objOrder.OrderID) + " And shop_id=" + Conversions.ToString(objOrder.ShopID);
				string commandText3 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				objOrder.ActivityLog.SQLType = "Delete";
				objOrder.ActivityLog.TableName = "tblAdvanceOrderDetail";
				objOrder.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objOrder.ActivityLog, trans);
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

	public static double GetOrderNo()
	{
		try
		{
			string commandText = "Select (ISNULL(Max(order_no), 0) + 1) As NextNo from tblAdvanceOrder";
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

	public bool Add(AdvanceOrdering objOrder)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objOrder, sqlTransaction);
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

	public bool Update(AdvanceOrdering objOrder)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbladvanceorder  set order_date='" + Strings.Format(objOrder.OrderDate, "yyyy/MM/dd hh:mm:ss tt"), "'"), " ,member_id="), Conversions.ToString(objOrder.MemberID)), " "), " ,order_ref_no='"), objOrder.RefNo.Trim().Replace("'", "''")), "' "), " ,due_date= '"), Strings.Format(objOrder.DueDate, "yyyy/MM/dd hh:mm:ss tt")), "' "), " ,order_status="), Interaction.IIf(objOrder.Status, 1, 0)), " "), " ,order_Comment='"), objOrder.Comments.Trim().Replace("'", "''")), "' "), " ,employee_id="), objOrder.employeeID), " "), " where order_id="), objOrder.OrderID), " And shop_id="), objOrder.ShopID), " "));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			UpdateDetail(objOrder, sqlTransaction);
			objOrder.ActivityLog.SQLType = "UPDATE";
			objOrder.ActivityLog.TableName = "tblAdvanceOrder";
			objOrder.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objOrder.ActivityLog, sqlTransaction);
			objOrder.ActivityLog.FormAction = "Update";
			objOrder.ActivityLog.RefType = "Order No.";
			objOrder.ActivityLog.LogRef = Conversions.ToString(objOrder.OrderNo);
			UtilityDAL.BuildActivityLog(objOrder.ActivityLog, sqlTransaction);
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

	public bool Deleted(AdvanceOrdering objOrder)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblAdvanceOrderDetail WHERE order_id=" + Conversions.ToString(objOrder.OrderID) + " And shop_id=" + Conversions.ToString(objOrder.ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objOrder.ActivityLog.SQLType = "DELETE";
			objOrder.ActivityLog.TableName = "tblAdvanceOrderDetail";
			objOrder.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objOrder.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblAdvanceOrder WHERE order_id=" + Conversions.ToString(objOrder.OrderID) + " And shop_id=" + Conversions.ToString(objOrder.ShopID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objOrder.ActivityLog.SQLType = "DELETE";
			objOrder.ActivityLog.TableName = "tblAdvanceOrder";
			objOrder.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objOrder.ActivityLog, sqlTransaction);
			objOrder.ActivityLog.FormAction = "Delete";
			objOrder.ActivityLog.RefType = "Order No.";
			objOrder.ActivityLog.LogRef = Conversions.ToString(objOrder.OrderNo);
			UtilityDAL.BuildActivityLog(objOrder.ActivityLog, sqlTransaction);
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

	public bool IsValidateForDelete(AdvanceOrdering objOrder)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "Select order_Status from tblAdvanceOrder Where order_id=" + Conversions.ToString(objOrder.OrderID) + " And shop_id=" + Conversions.ToString(objOrder.ShopID) + "  And order_status = 1";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Order Status has been closed, Can't be deleted");
				}
			}
			commandText = "Select tblDispatchOrder.order_id from tblDispatchOrder where tblDispatchOrder.order_id=" + Conversions.ToString(objOrder.OrderID) + " And shop_id=" + Conversions.ToString(objOrder.ShopID);
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("This order has been dispatched, so can't be deleted");
				}
			}
			commandText = "Select AdvanceOrder_Id from tblSales where AdvanceOrder_Id=" + Conversions.ToString(objOrder.OrderID) + " And shop_id=" + Conversions.ToString(objOrder.ShopID);
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception("Sale invoice exists against this advance order, so can't be deleted");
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
	}

	public bool IsValidateForDeleteItem(double orderID, int ShopID, double ProductID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "Select order_Status from tblAdvanceOrder Where order_id=" + Conversions.ToString(orderID) + " And shop_id=" + Conversions.ToString(ShopID) + "  And order_status = 1";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Order Status has been closed, Can't be deleted");
				}
			}
			commandText = "Select product_item_id from tblDispatchOrderDetail,tblDispatchOrder where tblDispatchOrder.dispatch_id = tblDispatchOrderDetail.dispatch_id And tblDispatchOrder.shop_id = tblDispatchOrderDetail.shop_id And tblDispatchOrder.order_id=" + Conversions.ToString(orderID) + " And tblDispatchOrder.shop_id=" + Conversions.ToString(ShopID) + " And product_item_id=" + Conversions.ToString(ProductID);
			using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader2.HasRows)
			{
				throw new Exception("Item Exist in dispatch against this Order, can't be deleted");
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

	public DataTable GetDetail(int ShopID, int Product_Item_ID, string strCondition = "")
	{
		try
		{
			string text = "Select TOP 100 PERCENT 0 As OrderDetailID, tblProductItem.Product_Item_ID AS [Product Item ID],";
			text += " CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number  else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS [Product Code], ";
			text = text + "tblDefProducts.item_name AS [Product Name],tblDefSizes.field_name AS Size,tblDefCombinitions.field_name AS Color,tblDefProductPrice.product_price AS [Product Rate],0.00 As [Order Qty],Convert(numeric(18,4),0) As [Total],0 AS [Product Type] FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefLineItems on tblDefProducts.Line_item_id = tblDefLineItems.Line_item_id Where tblProductItem.Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + " AND (tblDefProductPrice.end_date IS NULL) ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code";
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
			string text = "Select 0 As OrderDetailID,tblProductItem.Product_Item_ID AS [Product Item ID],";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS [Product Code],") : (text + " dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code AS [Product Code],"));
			text = text + "tblDefProducts.item_name AS [Product Name],tblDefSizes.field_name AS Size,tblDefCombinitions.field_name AS Color,tblDefProductPrice.product_price AS [Product Rate],1 As [Order Qty],tblDefProductPrice.product_price As [Total],0 AS [Product Type] FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id Where " + strCondition + " AND (tblDefProductPrice.end_date IS NULL) ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code";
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

	public DataTable RetrieveRecord(int orderID, int ShopID)
	{
		try
		{
			string text = "SELECT     TOP 100 PERCENT tblValues.order_detail_id [OrderDetailID],tblDetail.Product_Item_ID [Product Item ID],tblDetail.ProductCode [Product Code],tblDetail.ProductName [Product Name],tblDetail.ProductSize [Size],tblDetail.Combinition [Color],tblValues.unit_price [Product Rate], tblValues.Qty [Order Qty],tblValues.unit_price*tblValues.qty [Total],0 [Product Type] FROM (SELECT .tblProductItem.Product_Item_ID,";
			text += " CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number  else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS ProductCode, ";
			text = text + " dbo.tblDefProducts.item_name AS ProductName, dbo.tblDefSizes.field_name AS ProductSize,dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,dbo.tblDefProductPrice.product_price FROM dbo.tblDefProducts LEFT JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id INNER JOIN tblDefLineItems on tblDefProducts.Line_item_id = tblDefLineItems.Line_item_id LEFT JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail INNER JOIN (SELECT  tblAdvanceOrderDetail.order_detail_id, product_item_id, tblAdvanceOrderDetail.Unit_Price, qty, member_id FROM tblAdvanceOrder,tblAdvanceOrderDetail WHERE (tblAdvanceOrder.order_id = " + Conversions.ToString(orderID) + " And tblAdvanceOrder.shop_id=" + Conversions.ToString(ShopID) + ") AND tblAdvanceOrder.order_id = tblAdvanceOrderDetail.order_id And tblAdvanceOrder.shop_id = tblAdvanceOrderDetail.shop_id) tblValues ON tblDetail.Product_Item_ID = tblValues.product_item_id ORDER BY tblDetail.Combinition";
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
			string selectCommandText = "SELECT '[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name As Shop,tblAdvanceOrder.order_ID AS [Order ID],tblAdvanceOrder.order_date As [Order Date],tblAdvanceOrder.order_no AS [Order No],tblAdvanceOrder.order_ref_no As [Ref No],tblAdvanceOrder.Member_id [Member ID],tblMemberInfo.member_name AS [Member Name],RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblAdvanceOrder.due_Date AS Delivery,SUM(tblAdvanceOrderDetail.qty) AS [Order Qty],SUM(tblAdvanceOrderDetail.qty * tblAdvanceOrderDetail.Unit_Price) AS [Order Value],Case order_Status When 0 Then 'Open' When 1 Then 'Close' End AS [Status],order_comment [Comments],tbladvanceorder.membershopID,tbladvanceorder.employee_id ,tblDefShopEmployees.field_Code AS [SalePersonCode], tblDefShopEmployees.field_name AS [SalePersonName] FROM tblAdvanceOrder Inner JOIN tblMemberInfo ON tblAdvanceOrder.Member_id = tblMemberInfo.member_id and tblAdvanceOrder.membershopID = tblMemberInfo.Shop_ID inner JOIN tblAdvanceOrderDetail ON tblAdvanceOrder.order_id = tblAdvanceOrderDetail.order_id  AND tblAdvanceOrderDetail.shop_id=tblAdvanceOrder.shop_id inner JOIN tblDefShops ON tblAdvanceOrder.shop_id = tblDefShops.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblAdvanceOrder.employee_id = tblDefShopEmployees.shop_employee_id  " + strCondition + " GROUP BY tblAdvanceOrder.order_id, tblAdvanceOrder.order_date, tblAdvanceOrder.order_no, tblAdvanceOrder.order_ref_no, tblAdvanceOrder.member_id, tblMemberInfo.member_name , tblAdvanceOrder.due_Date,tblAdvanceOrder.order_Status , '[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name,tblAdvanceOrder.order_comment,tbladvanceorder.membershopID,tblDefShops.ShopMembershipCode,tblMemberInfo.member_no,tblMemberInfo.card_duplicate_no,tbladvanceorder.employee_id,tblDefShopEmployees.field_Code,tblDefShopEmployees.field_name ORDER BY  '[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name  , tblAdvanceOrder.order_id , tblAdvanceOrder.order_date";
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
}
