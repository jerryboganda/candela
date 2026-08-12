using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class DispatchAdvanceOrderDAL
{
	[DebuggerNonUserCode]
	public DispatchAdvanceOrderDAL()
	{
	}

	private bool Add(DispatchAdvanceOrder objDispatch, SqlTransaction trans)
	{
		try
		{
			DispatchAdvanceOrder dispatchAdvanceOrder = objDispatch;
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
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDispatchOrder (dispatch_no,dispatch_date,shop_id,member_id,order_id,dispatch_ref_no,dispatch_Comment,dispatch_status,membershopID) Values (" + Conversions.ToString(dispatchAdvanceOrder.DispatchNo), ",'"), Strings.Format(dispatchAdvanceOrder.DispatchDate, "yyyy-MM-dd hh:mm:ss tt")), "',"), Conversions.ToString(dispatchAdvanceOrder.ShopID)), ","), Conversions.ToString(dispatchAdvanceOrder.MemberID)), ","), Conversions.ToString(dispatchAdvanceOrder.orderID)), ",N'"), dispatchAdvanceOrder.RefNo.Trim().Replace("'", "''")), "',N'"), dispatchAdvanceOrder.Comments.Trim().Replace("'", "''")), "',"), Interaction.IIf(dispatchAdvanceOrder.Status, 1, 0)), ","), dispatchAdvanceOrder.MemberShopID), ") Select Ident_Current('tblDispatchOrder')"));
				objDispatch.DispatchID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			}
			else
			{
				objDispatch.DispatchID = new DALReports().GetMaxID("tblDispatchOrder", "dispatch_id", dispatchAdvanceOrder.ShopID, trans);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDispatchOrder (dispatch_id,dispatch_no,dispatch_date,shop_id,member_id,order_id,dispatch_ref_no,dispatch_Comment,dispatch_status,membershopID) Values (" + Conversions.ToString(objDispatch.DispatchID), ","), Conversions.ToString(dispatchAdvanceOrder.DispatchNo)), ",'"), Strings.Format(dispatchAdvanceOrder.DispatchDate, "yyyy-MM-dd hh:mm:ss tt")), "',"), Conversions.ToString(dispatchAdvanceOrder.ShopID)), ","), Conversions.ToString(dispatchAdvanceOrder.MemberID)), ","), Conversions.ToString(dispatchAdvanceOrder.orderID)), ",N'"), dispatchAdvanceOrder.RefNo.Trim().Replace("'", "''")), "',N'"), dispatchAdvanceOrder.Comments.Trim().Replace("'", "''")), "',"), Interaction.IIf(dispatchAdvanceOrder.Status, 1, 0)), ","), dispatchAdvanceOrder.MemberShopID), ") "));
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			dispatchAdvanceOrder = null;
			objDispatch.ActivityLog.SQLType = "INSERT";
			objDispatch.ActivityLog.TableName = "tblDispatchOrder";
			objDispatch.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objDispatch.ActivityLog, trans);
			AddDetail(objDispatch, trans);
			objDispatch.ActivityLog.FormAction = "Save";
			objDispatch.ActivityLog.RefType = "Dispatch No.";
			objDispatch.ActivityLog.LogRef = Conversions.ToString(objDispatch.DispatchNo);
			UtilityDAL.BuildActivityLog(objDispatch.ActivityLog, trans);
			if (objDispatch.orderID != 0)
			{
				ChangeOrderStatus(objDispatch, trans);
			}
			else
			{
				text = "UPDATE tblAdvanceOrder Set order_status = 1 Where shop_id=" + Conversions.ToString(objDispatch.ShopID) + " And member_id=" + Conversions.ToString(objDispatch.MemberID) + " And order_status = 0";
				string commandText2 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				objDispatch.ActivityLog.SQLType = "UPDATE";
				objDispatch.ActivityLog.TableName = "tblAdvanceOrder";
				objDispatch.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objDispatch.ActivityLog, trans);
			}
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

	private bool AddDetail(DispatchAdvanceOrder objDispatch, SqlTransaction trans)
	{
		try
		{
			foreach (DispatchAdvanceOrderDetail item in objDispatch.DispatchAdvanceOrderDetail)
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
					text = "INSERT INTO tblDispatchOrderDetail (shop_id,dispatch_id,product_Item_ID,unit_price,qty) Values (" + Conversions.ToString(objDispatch.ShopID) + "," + Conversions.ToString(objDispatch.DispatchID) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.Price) + "," + Conversions.ToString(item.Qty) + ")";
				}
				else
				{
					int maxID = new DALReports().GetMaxID("tblDispatchOrderDetail", "dispatch_detail_id", objDispatch.ShopID, trans);
					text = "INSERT INTO tblDispatchOrderDetail (dispatch_detail_id,shop_id,dispatch_id,product_Item_ID,unit_price,qty) Values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objDispatch.ShopID) + "," + Conversions.ToString(objDispatch.DispatchID) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.Price) + "," + Conversions.ToString(item.Qty) + ")";
				}
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblDispatchOrderDetail";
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

	private bool UpdateDetail(DispatchAdvanceOrder objDispatch, SqlTransaction trans)
	{
		try
		{
			foreach (DispatchAdvanceOrderDetail item in objDispatch.DispatchAdvanceOrderDetail)
			{
				string text;
				if (item.Dispatch_Detail_ID == 0)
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
						text = "INSERT INTO tblDispatchOrderDetail (shop_id,dispatch_id,product_Item_ID,unit_price,qty) Values (" + Conversions.ToString(objDispatch.ShopID) + "," + Conversions.ToString(objDispatch.DispatchID) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.Price) + "," + Conversions.ToString(item.Qty) + ") Select Ident_Current('tblDispatchOderDetail')";
						int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
					}
					else
					{
						int maxID = new DALReports().GetMaxID("", "", objDispatch.ShopID, trans);
						text = "INSERT INTO tblDispatchOrderDetail (dispatch_detail_Id,shop_id,dispatch_id,product_Item_ID,unit_price,qty) Values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objDispatch.ShopID) + "," + Conversions.ToString(objDispatch.DispatchID) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.Price) + "," + Conversions.ToString(item.Qty) + ")";
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					}
					objDispatch.ActivityLog.SQLType = "INSERT";
				}
				else
				{
					text = "UPDATE tblDispatchOrderDetail Set Qty=" + Conversions.ToString(item.Qty) + ",unit_price=" + Conversions.ToString(item.Price) + " Where dispatch_detail_id=" + Conversions.ToString(item.Dispatch_Detail_ID) + " And dispatch_id=" + Conversions.ToString(objDispatch.DispatchID) + " And shop_id=" + Conversions.ToString(objDispatch.ShopID);
					string commandText2 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					objDispatch.ActivityLog.SQLType = "UPDATE";
				}
				objDispatch.ActivityLog.TableName = "tblDispatchOrderDetail";
				objDispatch.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objDispatch.ActivityLog, trans);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDispatch.DeleteIds, string.Empty, TextCompare: true) != 0)
			{
				string text = "Delete from tblDispatchOrderDetail Where (dispatch_detail_id in ( " + objDispatch.DeleteIds + ")) and dispatch_id = " + Conversions.ToString(objDispatch.DispatchID) + " And shop_id=" + Conversions.ToString(objDispatch.ShopID);
				string commandText3 = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				objDispatch.ActivityLog.SQLType = "Delete";
				objDispatch.ActivityLog.TableName = "tblDispatchOrderDetail";
				objDispatch.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objDispatch.ActivityLog, trans);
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

	public void ChangeOrderStatus(DispatchAdvanceOrder objPost, SqlTransaction trans)
	{
		double num = 0.0;
		double num2 = 0.0;
		string text = Conversions.ToString(0);
		try
		{
			string commandText = "SELECT ISNULL(SUM(Qty),0) FROM tblAdvanceOrderDetail WHERE order_id=" + Conversions.ToString(objPost.orderID) + " And shop_id=" + Conversions.ToString(objPost.ShopID);
			num = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			commandText = "SELECT  ISNULL(SUM(tblDispatchOrderDetail.qty),0) AS Dispatch FROM  tblDispatchOrder INNER JOIN tblDispatchOrderDetail ON tblDispatchOrder.shop_id = tblDispatchOrderDetail.shop_id And tblDispatchOrder.dispatch_id = dbo.tblDispatchOrderDetail.dispatch_id Where tblDispatchOrder.order_id=" + Conversions.ToString(objPost.orderID) + " And tblDispatchOrder.shop_id=" + Conversions.ToString(objPost.ShopID) + " GROUP BY dbo.tblDispatchOrder.order_id";
			num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			if (num2 == num)
			{
				commandText = "UPDATE tblAdvanceOrder Set order_status = 1 Where order_id=" + Conversions.ToString(objPost.orderID) + " And shop_id=" + Conversions.ToString(objPost.ShopID);
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				objPost.ActivityLog.SQLType = "UPDATE";
				objPost.ActivityLog.TableName = "tblAdvanceOrder";
				objPost.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objPost.ActivityLog, trans);
			}
			else
			{
				commandText = "UPDATE tblAdvanceOrder Set order_status = 0 Where order_id=" + Conversions.ToString(objPost.orderID) + " And shop_id=" + Conversions.ToString(objPost.ShopID);
				string commandText3 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				objPost.ActivityLog.SQLType = "UPDATE";
				objPost.ActivityLog.TableName = "tblAdvanceOrder";
				objPost.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objPost.ActivityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable GetResultRow(int Product_Item_ID, int order_ID, int shop_id)
	{
		double num = 1.0;
		double num2 = 0.0;
		try
		{
			if (order_ID != 0)
			{
				num = GetOrderQty(Product_Item_ID, order_ID, shop_id);
				num2 = GetDispatchQty(Product_Item_ID, order_ID, shop_id);
			}
			double num3 = num - num2;
			if (num3 < 0.0)
			{
				num3 = 0.0;
			}
			string selectCommandText = "SELECT  tblDefProductPrice.product_price R_Price FROM  tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " And (tblDefProductPrice.end_date IS NULL)";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			double num4 = default(double);
			if (dataTable.Rows.Count > 0)
			{
				num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num3, dataTable.Rows[0][0]));
			}
			string text = " CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end ";
			selectCommandText = "SELECT 0 DispatchDetailID,dbo.tblProductItem.Product_Item_ID, dbo.tblDefproducts.product_id, " + text + " AS [Product],  dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS [Color],   dbo.tblDefProductPrice.product_price AS [R Price]," + Conversions.ToString(num) + " AS [Order Qty]," + Conversions.ToString(num2) + " AS [Dispatch Qty]," + Conversions.ToString(num3) + " AS [Balance Qty],Convert(Numeric(18, 2), " + Conversions.ToString(num3) + ") AS [Qty],convert( Numeric(18, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num4) + ") AS [Total Amount],'Delete' AS [Delete] FROM dbo.tblProductItem INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN  dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN tblDefLineItems on tblDefProducts.Line_item_id = tblDefLineItems.Line_item_id INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  WHERE dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND dbo.tblDefProducts.status = 1 And (dbo.tblDefProductPrice.end_date IS NULL)";
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable2 = new DataTable();
			sqlDataAdapter.Fill(dataTable2);
			return dataTable2;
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

	private double GetOrderQty(int Product_Item_ID, int order_ID, int shop_id)
	{
		try
		{
			string commandText = "SELECT ISNULL(SUM(Qty),0) FROM tblAdvanceOrderDetail WHERE order_id=" + Conversions.ToString(order_ID) + " And shop_id=" + Conversions.ToString(shop_id) + " And product_item_id=" + Conversions.ToString(Product_Item_ID);
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private double GetDispatchQty(int Product_Item_ID, int order_ID, int shop_id)
	{
		try
		{
			string commandText = "SELECT  ISNULL(SUM(tblDispatchOrderDetail.qty),0) AS Dispatch FROM  tblDispatchOrder INNER JOIN tblDispatchOrderDetail ON tblDispatchOrder.shop_id = tblDispatchOrderDetail.shop_id And tblDispatchOrder.dispatch_id = dbo.tblDispatchOrderDetail.dispatch_id Where tblDispatchOrder.order_id=" + Conversions.ToString(order_ID) + " And tblDispatchOrder.shop_id=" + Conversions.ToString(shop_id) + " And product_item_id=" + Conversions.ToString(Product_Item_ID) + " GROUP BY dbo.tblDispatchOrder.order_id";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static double GetDispatchNo()
	{
		try
		{
			string commandText = "Select (ISNULL(Max(dispatch_no), 0) + 1) As NextNo from tblDispatchOrder";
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

	public bool Add(DispatchAdvanceOrder objDispatch)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			UpdateOrderStatus(objDispatch.orderID, objDispatch.ShopID, sqlTransaction);
			Add(objDispatch, sqlTransaction);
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

	public bool Update(DispatchAdvanceOrder objDispatch)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DispatchAdvanceOrder dispatchAdvanceOrder = objDispatch;
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblDispatchOrder  set dispatch_date='" + Strings.Format(dispatchAdvanceOrder.DispatchDate, "yyyy-MM-dd hh:mm:ss tt"), " ' "), " ,member_id="), Conversions.ToString(dispatchAdvanceOrder.MemberID)), " "), " ,dispatch_ref_no='"), dispatchAdvanceOrder.RefNo.Trim().Replace("'", "''")), "' "), " ,dispatch_comment='"), dispatchAdvanceOrder.Comments.Replace("'", "''")), "' "), " ,dispatch_Status="), Interaction.IIf(dispatchAdvanceOrder.Status, 1, 0)), " "), " ,membershopID="), dispatchAdvanceOrder.MemberShopID), " "), " where dispatch_id="), dispatchAdvanceOrder.DispatchID), " and shop_id="), dispatchAdvanceOrder.ShopID), ""));
			dispatchAdvanceOrder = null;
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			UpdateDetail(objDispatch, sqlTransaction);
			objDispatch.ActivityLog.SQLType = "UPDATE";
			objDispatch.ActivityLog.TableName = "tblDispatchOrder";
			objDispatch.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objDispatch.ActivityLog, sqlTransaction);
			objDispatch.ActivityLog.FormAction = "Update";
			objDispatch.ActivityLog.RefType = "Dispatach No.";
			objDispatch.ActivityLog.LogRef = Conversions.ToString(objDispatch.DispatchNo);
			UtilityDAL.BuildActivityLog(objDispatch.ActivityLog, sqlTransaction);
			if (objDispatch.orderID != 0)
			{
				ChangeOrderStatus(objDispatch, sqlTransaction);
			}
			else
			{
				text = "UPDATE tblAdvanceOrder Set order_status = 1 Where shop_id=" + Conversions.ToString(objDispatch.ShopID) + " And member_id=" + Conversions.ToString(objDispatch.MemberID) + " And order_status = 0";
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				objDispatch.ActivityLog.SQLType = "UPDATE";
				objDispatch.ActivityLog.TableName = "tblAdvanceOrder";
				objDispatch.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objDispatch.ActivityLog, sqlTransaction);
			}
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

	public bool Deleted(DispatchAdvanceOrder objDispatch)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDispatchOrderDetail WHERE dispatch_id=" + Conversions.ToString(objDispatch.DispatchID) + " And shop_id=" + Conversions.ToString(objDispatch.ShopID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objDispatch.ActivityLog.SQLType = "DELETE";
			objDispatch.ActivityLog.TableName = "tblDispatchOrderDetail";
			objDispatch.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objDispatch.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblDispatchOrder WHERE dispatch_id=" + Conversions.ToString(objDispatch.DispatchID) + " And shop_id=" + Conversions.ToString(objDispatch.ShopID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objDispatch.ActivityLog.SQLType = "DELETE";
			objDispatch.ActivityLog.TableName = "tblDispatchOrder";
			objDispatch.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objDispatch.ActivityLog, sqlTransaction);
			objDispatch.ActivityLog.FormAction = "Delete";
			objDispatch.ActivityLog.RefType = "Dispatch No.";
			objDispatch.ActivityLog.LogRef = Conversions.ToString(objDispatch.DispatchID);
			UtilityDAL.BuildActivityLog(objDispatch.ActivityLog, sqlTransaction);
			if (objDispatch.orderID != 0)
			{
				text = "UPDATE tblAdvanceOrder Set order_status = 0 WHERE order_id=" + Conversions.ToString(objDispatch.orderID) + " And shop_id=" + Conversions.ToString(objDispatch.ShopID);
				string commandText3 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			}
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT tblDispatchOrder.shop_id,'[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name As Shop,tblDispatchOrder.dispatch_ID AS [Dispatch ID],tblDispatchOrder.dispatch_date As [Dispatch Date],tblDispatchOrder.dispatch_no AS [Dispatch No],tblDispatchOrder.dispatch_ref_no As [Ref No],tblDispatchOrder.Member_id [Member ID],tblMemberInfo.member_name AS [Member Name],RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Member No],tblDispatchOrder.order_id AS [Order ID],SUM(tblDispatchOrderDetail.qty) AS [Dispatch Qty],SUM(tblDispatchOrderDetail.qty * tblDispatchOrderDetail.Unit_Price) AS [Dispatch Value],Case dispatch_Status When 0 Then 'Open' When 1 Then 'Close' End AS [Status],dispatch_comment,tblmemberinfo.shop_id as [MemberShopID] FROM tblDispatchOrder Left JOIN tblMemberInfo ON tblDispatchOrder.Member_id = tblMemberInfo.member_id and tblDispatchOrder.membershopID= tblMemberInfo.shop_id   Left JOIN tblDispatchOrderDetail ON tblDispatchOrder.dispatch_id = tblDispatchOrderDetail.dispatch_id and tblDispatchOrder.shop_id=tblDispatchOrderDetail.shop_id Left JOIN tblDefShops ON tblDispatchOrder.shop_id = tblDefShops.shop_id  " + strCondition + " GROUP BY tblDispatchOrder.shop_id, tblDispatchOrder.dispatch_id, tblDispatchOrder.dispatch_date, tblDispatchOrder.dispatch_no, tblDispatchOrder.dispatch_ref_no, tblDispatchOrder.member_id, tblMemberInfo.member_name , tblDispatchOrder.order_id,tblDispatchOrder.dispatch_Status ,dispatch_comment, '[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name,tblmemberinfo.shop_id,tblDefShops.ShopMembershipCode,tblMemberInfo.member_no,tblMemberInfo.card_duplicate_no  ORDER BY  '[' + tblDefShops.shop_code + ']' + tblDefShops.shop_name  , tblDispatchOrder.dispatch_id , tblDispatchOrder.dispatch_date";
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

	public DataTable GetOrder()
	{
		try
		{
			string selectCommandText = "Select order_id, convert(varchar(10), order_no) order_no, Convert(varchar(11), order_date, 106) order_date, member_id, shop_id,membershopID  from tblAdvanceOrder Where order_status = 0";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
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

	public int GetOrderSKUs(int shop_id, int member_id, int memberShopID, int order_ID = 0, bool AllOrders = false)
	{
		int result = 1;
		try
		{
			if (!AllOrders & (order_ID == 0))
			{
				return result;
			}
			string text = "Select count(Distinct product_item_id) from tblAdvanceOrderDetail Inner Join tblAdvanceOrder On tblAdvanceOrderDetail.order_id = tblAdvanceOrder.order_id and tblAdvanceOrderDetail.shop_id=tblAdvanceOrder.shop_id Where tblAdvanceOrder.shop_id=" + Conversions.ToString(shop_id) + " And member_id=" + Conversions.ToString(member_id) + " and membershopid=" + Conversions.ToString(memberShopID) + " And order_status = 0";
			if (!AllOrders)
			{
				text = text + " And tblAdvanceOrder.order_id=" + Conversions.ToString(order_ID);
			}
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDetail(int shop_id, int NoOfSKU, int order_ID, string strCondition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		checked
		{
			try
			{
				string selectCommandText = "SELECT distinct Product_item_id FROM tblAdvanceOrderDetail Where order_id=" + Conversions.ToString(order_ID) + " And shop_id=" + Conversions.ToString(shop_id);
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmDispatchAdvanceOrder", NoOfSKU, "Loading Record");
				int num = NoOfSKU - 1;
				int num2 = 0;
				int product_Item_ID = default(int);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (order_ID != 0)
					{
						product_Item_ID = Conversions.ToInteger(dataTable.Rows[num2]["product_item_id"]);
					}
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					dataTable3 = GetResultRow(product_Item_ID, order_ID, shop_id);
					if (dataTable3.Rows.Count == 0)
					{
						frmProgressBar_Dynamic2.Dispose();
						return dataTable3;
					}
					if (dataTable2.Rows.Count == 0)
					{
						dataTable2 = dataTable3.Clone();
					}
					Application.DoEvents();
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable3.Rows[0]["Qty"], 0, TextCompare: true))
					{
						DataRow dataRow = dataTable2.NewRow();
						dataRow.ItemArray = dataTable3.Rows[0].ItemArray;
						dataTable2.Rows.Add(dataRow);
					}
					num2++;
				}
				frmProgressBar_Dynamic2.Dispose();
				return dataTable2;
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
	}

	public DataTable GetDetail(int shop_id, int NoOfSKU, int Member_ID, int Member_Shop_id, bool GetAllOrder, string strCondition = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		checked
		{
			try
			{
				string selectCommandText = "SELECT tblAdvanceOrder.order_id,Product_item_id FROM tblAdvanceOrderDetail,tblAdvanceOrder Where tblAdvanceOrder.order_id = tblAdvanceOrderDetail.order_id And tblAdvanceOrder.shop_id = tblAdvanceOrderDetail.shop_id And member_id=" + Conversions.ToString(Member_ID) + " And tblAdvanceOrder.shop_id=" + Conversions.ToString(shop_id) + " And order_status = 0";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				int num = NoOfSKU - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					dataTable3 = GetResultRow(Conversions.ToInteger(dataTable.Rows[num2]["product_item_id"]), Conversions.ToInteger(dataTable.Rows[num2]["order_id"]), shop_id);
					if (dataTable3.Rows.Count == 0)
					{
						return dataTable3;
					}
					if (dataTable2.Rows.Count == 0)
					{
						dataTable2 = dataTable3.Clone();
					}
					DataRow dataRow = dataTable2.NewRow();
					dataRow.ItemArray = dataTable3.Rows[0].ItemArray;
					dataTable2.Rows.Add(dataRow);
					num2++;
				}
				return dataTable2;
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
	}

	public bool IsValidateForDelete(DispatchAdvanceOrder objDispatch)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		bool result;
		try
		{
			string commandText = "Select dispatch_Status from tblDispatchOrder Where dispatch_id=" + Conversions.ToString(objDispatch.DispatchID) + " And shop_id=" + Conversions.ToString(objDispatch.ShopID) + " And dispatch_status = 1";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Dispatch Status has been closed, Can't be deleted");
				}
			}
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataTable RetrieveRecord(int DispatchID, int ShopID)
	{
		try
		{
			string text = "SELECT     TOP 100 PERCENT tblValues.dispatch_detail_id [DispatchDetailID],tblDetail.Product_Item_ID [Product_Item_ID],tblDetail.product_id,tblDetail.ProductCode [Product Code],tblDetail.ProductName [Product Name],tblDetail.ProductSize [Size],tblDetail.Combinition [Color],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),tblValues.unit_price) [R Price],0 [Order Qty],0 [Dispatch Qty],0 [Balance Qty],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.Qty) [Qty],Convert(Numeric(18," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),tblValues.unit_price*tblValues.qty) [Total],'Delete' [Delete] FROM (SELECT tblProductItem.Product_Item_ID,dbo.tblDefproducts.product_id,";
			text += " CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS ProductCode, ";
			text = text + " dbo.tblDefProducts.item_name AS ProductName, dbo.tblDefSizes.field_name AS ProductSize,dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,dbo.tblDefProductPrice.product_price FROM dbo.tblDefProducts LEFT JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id INNER JOIN tblDefLineItems on tblDefProducts.Line_item_id = tblDefLineItems.Line_item_id LEFT JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail INNER JOIN (SELECT  tblDispatchOrderDetail.dispatch_detail_id, product_item_id, tblDispatchOrderDetail.Unit_Price, qty, member_id FROM tblDispatchOrder,tblDispatchOrderDetail  WHERE tblDispatchOrder.dispatch_id = tblDispatchOrderDetail.dispatch_id And tblDispatchOrder.shop_id = tblDispatchOrderDetail.shop_id And (tblDispatchOrder.dispatch_id=" + Conversions.ToString(DispatchID) + " And tblDispatchOrder.shop_id=" + Conversions.ToString(ShopID) + ")) tblValues ON tblDetail.Product_Item_ID = tblValues.product_item_id ORDER BY tblDetail.Combinition";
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

	public void UpdateOrderStatus(int OrderId, int shop_id, SqlTransaction trans)
	{
		try
		{
			string commandText = "UPDATE tblAdvanceOrder Set order_status = 1 WHERE order_no=" + Conversions.ToString(OrderId) + " And shop_id=" + Conversions.ToString(shop_id);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetResultRow(int shopId, int orderId)
	{
		try
		{
			DataTable result = default(DataTable);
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
