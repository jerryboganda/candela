using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class STRProcessDAL
{
	private enum EnumUpdateMode
	{
		DispatchReceipt,
		Adjustment
	}
	private enum StrAction
	{
		Dispatch,
		Receive,
		AdjustmentDispatch,
		Adjustment
	}

	private int _QtyBefore;

	private bool blnChargeWastage;

	private bool blnAllowSaving;

	[DebuggerNonUserCode]
	public STRProcessDAL()
	{
	}

	public bool IsValidateForSave(Customer ObjCustomer)
	{
		bool result = default(bool);
		return result;
	}

	public bool IsValidateForDelete(EmployeeType objEmployeeType)
	{
		bool result = default(bool);
		return result;
	}

	public DataTable GetAll(string SQL = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlCommand sqlCommand = new SqlCommand(SQL);
		try
		{
			sqlCommand.CommandTimeout = 300;
			sqlCommand.Connection = sqlConnection;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Dispose();
		}
	}

	public DataTable GetAllAdjustment(string SQL = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlCommand sqlCommand = new SqlCommand(SQL);
		try
		{
			sqlCommand.CommandTimeout = 300;
			sqlCommand.Connection = sqlConnection;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Dispose();
		}
	}

	public DataTable GetDeliveryMedia(string SQL = "")
	{
		try
		{
			string selectCommandText = "SELECT field_name, Delivery_Media_ID From cboDeliveryMedia ORDER BY sort_order, field_name";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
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

	public object UpdateComments(STRProcess objSTRProcess)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblStrs Set  Comments = '" + objSTRProcess.StrComments.ToString() + "' WHERE STR_ID = " + objSTRProcess.STRID;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objSTRProcess.ActivityLog.SQLType = "UPDATE";
			objSTRProcess.ActivityLog.TableName = "tblStrs";
			objSTRProcess.ActivityLog.SQL = text;
			objSTRProcess.ActivityLog.UserID = objSTRProcess.CurrentUserID;
			objSTRProcess.ActivityLog.ShopIDList = objSTRProcess.DispatchShopId + "," + objSTRProcess.ReceiveShopId;
			UtilityDAL.BuildSQLLog(objSTRProcess.ActivityLog, sqlTransaction);
			objSTRProcess.ActivityLog.FormAction = "UPDATE";
			objSTRProcess.ActivityLog.LogRef = objSTRProcess.STRID;
			objSTRProcess.ActivityLog.RefType = "STR_ID";
			UtilityDAL.BuildActivityLog(objSTRProcess.ActivityLog, sqlTransaction);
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

	public object UpdateDates(STRProcess objSTRProcess)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " Update tblStrs Set  tblStrs.dispatch_date= '" + objSTRProcess.DispatchedDate.ToString("yyyy-MM-dd") + "', tblStrs.receive_date= '" + objSTRProcess.ReceiveDate.ToString("yyyy-MM-dd") + "' WHERE STR_ID = " + objSTRProcess.STRID;
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objSTRProcess.ActivityLog.SQLType = "UPDATE";
			objSTRProcess.ActivityLog.TableName = "tblStrs";
			objSTRProcess.ActivityLog.SQL = text;
			objSTRProcess.ActivityLog.ShopIDList = objSTRProcess.DispatchShopId + "," + objSTRProcess.ReceiveShopId;
			UtilityDAL.BuildSQLLog(objSTRProcess.ActivityLog, sqlTransaction);
			objSTRProcess.ActivityLog.FormAction = "UPDATE";
			UtilityDAL.BuildActivityLog(objSTRProcess.ActivityLog, sqlTransaction);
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

	public DataTable GetSTRChainList(STRProcess ObjSTRProcess)
	{
		try
		{
			string selectCommandText = " SELECT  tblStrs.str_Number as [STR Number],tblStrChain.next_str_id as [Next Str ID] FROM tblStrs INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id  WHERE tblStrChain.str_id = " + ObjSTRProcess.STRID + " ORDER BY tblStrChain.str_chain_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ChainSTR");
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

	public DataTable GetStatusList(string strWhereClause)
	{
		try
		{
			string text = "SELECT field_name, STRStatus_id From cboSTRStatus ";
			text += strWhereClause;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("StatusList");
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

	public bool CancelSTR(STRProcess ObjModal)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			text = " Update tblStrItems Set  Dispatch_Quantity = 0,  Receive_Quantity = 0  WHERE Str_ID = " + ObjModal.STRID;
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			ObjModal.ActivityLog.SQLType = "Update";
			ObjModal.ActivityLog.TableName = "tblStrItems";
			ObjModal.ActivityLog.ShopIDList = ObjModal.DispatchShopId + "," + ObjModal.ReceiveShopId;
			ObjModal.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjModal.ActivityLog, sqlTransaction);
			UtilityDAL.BuildActivityLog(ObjModal.ActivityLog, sqlTransaction);
			text = " Update tblSTRs SET  STR_Status = 'Close',  Dispatch_Date = '" + Strings.Format(ObjModal.DispatchedDate, "yyyy-MM-dd") + "',  Dispatch_Status = 'Dispatched',  Receive_Date = '" + Strings.Format(ObjModal.DispatchedDate, "yyyy-MM-dd") + "',  Receive_Status = 'Received',  Comments = 'Canceled STR' WHERE STR_ID = " + ObjModal.STRID;
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			ObjModal.ActivityLog.SQLType = "Update";
			ObjModal.ActivityLog.TableName = "tblStrs";
			ObjModal.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjModal.ActivityLog, sqlTransaction);
			UtilityDAL.BuildActivityLog(ObjModal.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			bool result = default(bool);
			return result;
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
			sqlConnection.Dispose();
		}
	}

	public bool DispatchUpdate(List<STRProcess> MObjModal, string strSTR_Status, int shopID, DateTime dtCheckDate, DataView ObjDataView = null, SqlTransaction trans = null)
	{
		SqlConnection sqlConnection;
		bool flag;
		if (trans == null)
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			trans = sqlConnection.BeginTransaction();
			flag = false;
		}
		else
		{
			sqlConnection = trans.Connection;
			flag = true;
		}
		bool flag2 = false;
		try
		{
			flag2 = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag2 = false;
			ProjectData.ClearProjectError();
		}
		int num = 0;
		string text = "";
		double num2 = 0.0;
		double num3 = 0.0;
		string text2 = "Close";
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		byte b = 0;
		byte b2 = 0;
		try
		{
			if ((Conversions.ToDouble(MObjModal[0].DispatchShopId) == 0.0) | (Conversions.ToDouble(MObjModal[0].ReceiveShopId) == 0.0))
			{
				throw new Exception("Shop Ids not set in STRPrcessDAL.DispatchUpdate");
			}
			string text3 = "Select isreplecatedshop from tbldefshops where shop_id = " + MObjModal[0].DispatchShopId + "";
			DataTable dataTable = new DALReports().GetDataTable(text3.ToString(), trans);
			b2 = Convert.ToByte(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["IsReplecatedShop"]));
			text3 = "Select isreplecatedshop from tbldefshops where shop_id = " + MObjModal[0].ReceiveShopId + "";
			DataTable dataTable2 = new DALReports().GetDataTable(text3.ToString(), trans);
			b = Convert.ToByte(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["IsReplecatedShop"]));
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw new Exception(" setting shops types in  STRPrcessDAL.DispatchUpdate");
		}
		checked
		{
			bool result = default(bool);
			try
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Dispatch", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Receive", TextCompare: true) == 0))
				{
					CheckAlowingOfTransactionConcernsToPhysicalAuditDate(shopID, dtCheckDate, trans);
				}
				else
				{
					blnAllowSaving = true;
				}
				if (!blnAllowSaving)
				{
					result = false;
					return result;
				}
				long num4 = 0L;
				try
				{
					if (flag2)
					{
						string strSql = " Select isnull(Max(str_item_Id),0) + 1  from tblstrItems where str_ID =" + MObjModal[0].StrMasterID;
						DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
						if (dataRow != null)
						{
							num4 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0]));
						}
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ProjectData.ClearProjectError();
				}
				double num5 = default(double);
				foreach (STRProcess item in MObjModal)
				{
					item.DispatchQty = Math.Round(item.DispatchQty, global::Utility.Utility.gintQtyRound, MidpointRounding.AwayFromZero);
					item.ReceiveQty = Math.Round(item.ReceiveQty, global::Utility.Utility.gintQtyRound, MidpointRounding.AwayFromZero);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Dispatch", TextCompare: true) == 0)
					{
						if (num == 0)
						{
							text = item.StrMasterID;
							string strSql = "Update tblSTRs SET  dispatch_date = '" + item.DispatchedDate.ToString("yyyy-MM-dd") + "',  dispatch_user_ID = '" + Conversions.ToString(item.CurrentUserID) + "',  dispatch_status = '" + item.DispatchStatus + "',  dispatch_delivery_media = (SELECT Delivery_Media_ID FROM cboDeliveryMedia WHERE (field_name = '" + item.DeliveryMode + "')),  Ref_No = '" + item.RefNumber + "',  Dispatch_Time = '" + item.DispatchedDate.ToString("yyyy-MM-dd") + " " + CBOCollectionDAL.GetServerDateTime().ToString("hh:mm:ss tt") + "'  WHERE Str_ID = " + item.StrMasterID;
							SqlTransaction trans2 = trans;
							string commandText = strSql;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText, null, ref RecrodAffected);
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblStrs";
							item.ActivityLog.SQL = strSql;
							item.ActivityLog.UserID = item.CurrentUserID;
							item.ActivityLog.ShopID = shopID;
							MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Dispatch, trans);
							item.ActivityLog.FormAction = "Update";
							item.ActivityLog.LogRef = item.StrMasterID;
							item.ActivityLog.RefType = "Str_ID";
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							if (b2 == 1)
							{
								strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
								strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'Update', 'tblSTRS', '" + strSql + "', " + Conversions.ToString(item.CurrentUserID) + ", " + item.ReceiveShopId + ")";
								item.ActivityLog.SQLType = "Insert";
								item.ActivityLog.TableName = "tblDataLogTemp";
								item.ActivityLog.UserID = item.CurrentUserID;
								item.ActivityLog.ShopID = shopID;
								item.ActivityLog.SQL = strSql;
								MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Dispatch, trans);
							}
							num++;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.DispatchStatus, "In Process", TextCompare: true) == 0)
							{
								flag6 = true;
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.STRID, "0", TextCompare: true) != 0)
						{
							string strSql = " UPDATE tblStrItems SET carton_no = '" + item.CartoonNumber + "', dispatch_quantity = " + Conversions.ToString(item.DispatchQty) + ", Net_Dispatch_qty = " + Conversions.ToString(item.DispatchQty) + " WHERE Str_ID = " + text + " AND  str_item_id = " + item.STRID;
							SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblStrItems";
							item.ActivityLog.SQL = strSql;
							item.ActivityLog.UserID = item.CurrentUserID;
							item.ActivityLog.ShopID = shopID;
							MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Dispatch, trans);
							item.ActivityLog.FormAction = "Update";
							item.ActivityLog.LogRef = item.STRID;
							item.ActivityLog.RefType = "str_item_id";
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							if (b2 == 1)
							{
								strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
								strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'Update', 'tblSTRItems', '" + strSql + "', " + Conversions.ToString(item.CurrentUserID) + ", " + item.ReceiveShopId + ")";
								item.ActivityLog.SQLType = "Insert";
								item.ActivityLog.TableName = "tblDataLogTemp";
								item.ActivityLog.UserID = item.CurrentUserID;
								item.ActivityLog.ShopID = shopID;
								item.ActivityLog.SQL = strSql;
								MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Dispatch, trans);
							}
						}
						else
						{
							string strSql = "SELECT Prod_Item.Avg_Cost_Price, Prod_Item.Product_Item_ID, Prod_Price.end_date  FROM  dbo.tblProductItem Prod_Item INNER JOIN dbo.tblDefProductPrice Prod_Price ON Prod_Item.Product_Item_ID = Prod_Price.product_item_id  Where (Prod_Item.product_item_id = " + item.ProductItemId + ") and ( '" + Strings.Format(item.DispatchedDate, "dd-MMM-yy") + "' BETWEEN Prod_Price.Start_date And Prod_Price.end_date) ";
							DataRow dataRow2 = new DALReports().ReturnDataRow(strSql, trans);
							if (dataRow2 != null)
							{
								num5 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow2["Avg_Cost_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow2["Avg_Cost_Price"].ToString(), "", TextCompare: true) == 0), 0, dataRow2["Avg_Cost_Price"].ToString()));
							}
							else
							{
								strSql = " SELECT Prod_Item.Avg_Cost_Price, Prod_Price.product_price, Prod_Item.Product_Item_ID, Prod_Price.end_date  FROM  dbo.tblProductItem Prod_Item INNER JOIN dbo.tblDefProductPrice Prod_Price ON Prod_Item.Product_Item_ID = Prod_Price.product_item_id  Where (Prod_Item.product_item_id = " + item.ProductItemId + ") and ( '" + Strings.Format(item.DispatchedDate, "dd-MMM-yy") + "' BETWEEN Prod_Price.Start_date And Prod_Price.end_date or Prod_Price.end_date is null) ";
								dataRow2 = new DALReports().ReturnDataRow(strSql, trans);
								if (dataRow2 != null)
								{
									num5 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow2["Avg_Cost_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow2["Avg_Cost_Price"].ToString(), "", TextCompare: true) == 0), 0, dataRow2["Avg_Cost_Price"].ToString()));
								}
							}
							if (!flag2)
							{
								strSql = " Insert INTO tblStrItems (Str_ID, carton_no, Product_Item_id, str_quantity,  dispatch_quantity, receive_quantity, Dispatch_Shop_ID , Receive_Shop_ID,Net_Dispatch_qty, product_price, cost_price) VALUES ('" + text + "', '" + item.CartoonNumber + "', " + item.ProductItemId + ", NULL, " + Conversions.ToString(item.DispatchQty) + ", 0, " + item.DispatchShopId + ", " + item.ReceiveShopId + ", " + Conversions.ToString(item.DispatchQty) + " , " + Conversions.ToString(item.ProductPrice) + " , " + Conversions.ToString(num5) + " ) Select Ident_Current('tblStrItems') ";
								item.STRID = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
							}
							else
							{
								strSql = " Insert INTO tblStrItems (Str_Item_Id, Str_ID, carton_no, Product_Item_id, str_quantity,  dispatch_quantity, receive_quantity, Dispatch_Shop_ID , Receive_Shop_ID,Net_Dispatch_qty, product_price, cost_price,sourceshop_exch_rate,destinationshop_exch_rate) VALUES ( " + Conversions.ToString(num4) + ",'" + text + "', '" + item.CartoonNumber + "', " + item.ProductItemId + ", NULL, " + Conversions.ToString(item.DispatchQty) + ", 0, " + item.DispatchShopId + ", " + item.ReceiveShopId + ", " + Conversions.ToString(item.DispatchQty) + " , " + Conversions.ToString(item.ProductPrice) + " , " + Conversions.ToString(num5) + ", " + Conversions.ToString(item.SourceShopExchRate) + ", " + Conversions.ToString(item.DestShopExchRate) + " )";
								SqlTransaction trans3 = trans;
								string commandText2 = strSql;
								long RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText2, null, ref RecrodAffected);
								num4++;
							}
							item.ActivityLog.SQLType = "Insert";
							item.ActivityLog.TableName = "tblStrItems";
							item.ActivityLog.SQL = strSql;
							item.ActivityLog.UserID = item.CurrentUserID;
							item.ActivityLog.ShopID = shopID;
							MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Dispatch, trans);
							item.ActivityLog.FormAction = "Insert";
							item.ActivityLog.LogRef = Conversions.ToString(Interaction.IIf(num4 != 0, num4, item.STRID));
							item.ActivityLog.RefType = "Str_Item_ID";
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							if (b2 == 1)
							{
								strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
								strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'INSERT', 'tblSTRItems', '" + strSql + "', " + Conversions.ToString(item.CurrentUserID) + ", " + item.ReceiveShopId + ")";
								item.ActivityLog.SQLType = "Insert";
								item.ActivityLog.TableName = "tblDataLogTemp";
								item.ActivityLog.UserID = item.CurrentUserID;
								item.ActivityLog.ShopID = shopID;
								item.ActivityLog.SQL = strSql;
								MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Dispatch, trans);
							}
						}
						if (!flag6)
						{
							if (!blnChargeWastage)
							{
								string strSql = " Select shop_inventory_id from tblShopProductInventory  WHERE shop_id = " + item.DispatchShopId + " AND product_Item_id = " + item.ProductItemId;
								DataRow dataRow3 = new DALReports().ReturnDataRow(strSql, trans);
								if (dataRow3 != null)
								{
									int num6 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow3["shop_inventory_id"]));
									strSql = " Update tblShopProductInventory SET  quantity = quantity - " + Conversions.ToString(item.DispatchQty) + " WHERE shop_inventory_id = " + Conversions.ToString(num6) + " AND shop_id = " + item.DispatchShopId;
									SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
									item.ActivityLog.SQLType = "Update";
									item.ActivityLog.TableName = "tblShopProductInventory";
									item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
									item.ActivityLog.SQL = strSql;
									UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
								}
								else
								{
									if (!flag2)
									{
										strSql = " Insert Into tblShopProductInventory (shop_id, product_Item_id, quantity) VALUES (" + item.DispatchShopId + ", " + item.ProductItemId + ", " + Conversions.ToString(item.DispatchQty * -1.0) + ") Select Ident_Current('tblShopProductInventory') ";
										item.PhysicalInvWastagID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
									}
									else
									{
										item.PhysicalInvWastagID = new DALReports().GetMaxID("tblShopProductInventory", "shop_inventory_id", Conversions.ToInteger(item.DispatchShopId), trans);
										strSql = " Insert Into tblShopProductInventory (shop_inventory_id,shop_id, product_Item_id, quantity) VALUES (" + Conversions.ToString(item.PhysicalInvWastagID) + " , " + item.DispatchShopId + ", " + item.ProductItemId + ", " + Conversions.ToString(item.DispatchQty * -1.0) + ")  ";
										SqlTransaction trans4 = trans;
										string commandText3 = strSql;
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText3, null, ref RecrodAffected);
										strSql = "IF NOT EXISTS(SELECT * FROM tblShopProductInventory WHERE Product_Item_Id = " + item.ProductItemId + " AND Shop_Id = " + item.DispatchShopId + ") BEGIN " + strSql + " END";
									}
									item.ActivityLog.SQLType = "Insert";
									item.ActivityLog.TableName = "tblShopProductInventory";
									item.ActivityLog.SQL = strSql;
									item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
									UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
								}
							}
							else
							{
								string strSql = " Select wastage_id from tblShopWastage  WHERE shop_id = " + item.DispatchShopId + " AND product_Item_id = " + item.ProductItemId;
								DataRow dataRow4 = new DALReports().ReturnDataRow(strSql, trans);
								if (dataRow4 != null)
								{
									int num7 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow4["wastage_id"]));
									strSql = " Update tblShopWastage SET  quantity = quantity - " + Conversions.ToString(item.DispatchQty) + " WHERE wastage_id = " + Conversions.ToString(proPhysicalInvWastageID(trans)) + " AND shop_id = " + item.DispatchShopId + " AND product_item_id = " + item.ProductItemId;
									SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
									item.ActivityLog.SQLType = "Update";
									item.ActivityLog.TableName = "tblShopWastage";
									item.ActivityLog.SQL = strSql;
									item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
									UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
								}
								else
								{
									strSql = " Insert Into tblShopWastage (shop_id, wastage_id, product_Item_id, qty) VALUES (" + item.DispatchShopId + ", " + Conversions.ToString(proPhysicalInvWastageID(trans)) + "," + item.ProductItemId + ", " + Conversions.ToString(item.DispatchQty * -1.0) + ")";
									SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
									item.ActivityLog.SQLType = "Insert";
									item.ActivityLog.TableName = "tblShopWastage";
									item.ActivityLog.SQL = strSql;
									item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
									UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
								}
								InsertWastageDetails(item, trans);
							}
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Receive", TextCompare: true) == 0)
					{
						if (num == 0)
						{
							text = item.StrMasterID;
							string strSql = "Update tblSTRs SET  receive_date = '" + item.ReceiveDate.ToString("yyyy-MM-dd") + "',  receive_user_ID = '" + Conversions.ToString(item.CurrentUserID) + "',  receive_status = '" + item.ReceiptStatus + "',  Receive_Time = '" + item.ReceiveDate.ToString("yyyy-MM-dd") + " " + CBOCollectionDAL.GetServerDateTime().ToString("hh:mm:ss tt") + "'  WHERE Str_ID = " + item.StrMasterID;
							SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblStrs";
							item.ActivityLog.SQL = strSql;
							item.ActivityLog.ShopID = shopID;
							MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Receive, trans);
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							if (b == 1)
							{
								strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
								strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'Update', 'tblSTRS', '" + strSql + "', " + Conversions.ToString(item.CurrentUserID) + ", " + item.DispatchShopId + ")";
								item.ActivityLog.SQLType = "Insert";
								item.ActivityLog.TableName = "tblDataLogTemp";
								item.ActivityLog.UserID = item.CurrentUserID;
								item.ActivityLog.ShopID = shopID;
								item.ActivityLog.SQL = strSql;
								MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Receive, trans);
							}
							num++;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.ReceiptStatus, "In Process", TextCompare: true) == 0)
							{
								flag6 = true;
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.STRID, "0", TextCompare: true) != 0)
						{
							string strSql = " UPDATE tblStrItems SET  receive_quantity = " + Conversions.ToString(item.ReceiveQty) + " WHERE Str_ID = " + text + " AND  str_item_id = " + item.STRID;
							SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblStrItems";
							item.ActivityLog.ShopID = shopID;
							item.ActivityLog.SQL = strSql;
							MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Receive, trans);
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							if (b == 1)
							{
								strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
								strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'Update', 'tblSTRItems', '" + strSql + "', " + Conversions.ToString(item.CurrentUserID) + ", " + item.DispatchShopId + ")";
								item.ActivityLog.SQLType = "Insert";
								item.ActivityLog.TableName = "tblDataLogTemp";
								item.ActivityLog.UserID = item.CurrentUserID;
								item.ActivityLog.ShopID = shopID;
								item.ActivityLog.SQL = strSql;
								MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Receive, trans);
							}
						}
						else
						{
							string strSql;
							if (!flag2)
							{
								strSql = " Insert INTO tblStrItems (Str_ID, carton_no, Product_Item_id, str_quantity,  dispatch_quantity, receive_quantity, Dispatch_Shop_ID , Receive_Shop_ID,Net_Dispatch_qty, product_price) VALUES ('" + text + "', '" + item.CartoonNumber + "', " + item.ProductItemId + ", NULL, NULL, " + Conversions.ToString(item.ReceiveQty) + ", " + item.DispatchShopId + ", " + item.ReceiveShopId + ", 0, " + Conversions.ToString(item.ProductPrice) + " ) Select Ident_Current('tblStrItems')";
								item.STRID = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
							}
							else
							{
								strSql = " Insert INTO tblStrItems (Str_Item_Id,Str_ID, carton_no, Product_Item_id, str_quantity,  dispatch_quantity, receive_quantity, Dispatch_Shop_ID , Receive_Shop_ID,Net_Dispatch_qty, product_price) VALUES ( " + Conversions.ToString(num4) + ", '" + text + "', '" + item.CartoonNumber + "', " + item.ProductItemId + ", NULL, NULL, " + Conversions.ToString(item.ReceiveQty) + ", " + item.DispatchShopId + ", " + item.ReceiveShopId + ", 0, " + Conversions.ToString(item.ProductPrice) + " )";
								SqlTransaction trans5 = trans;
								string commandText4 = strSql;
								long RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(trans5, CommandType.Text, commandText4, null, ref RecrodAffected);
								item.STRID = Conversions.ToString(num4);
								num4++;
							}
							item.ActivityLog.SQLType = "Insert";
							item.ActivityLog.TableName = "tblStrItems";
							item.ActivityLog.SQL = strSql;
							item.ActivityLog.ShopID = shopID;
							MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Receive, trans);
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							if (b == 1)
							{
								strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
								strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'INSERT', 'tblStrItems', '" + strSql + "', " + Conversions.ToString(item.CurrentUserID) + ", " + item.DispatchShopId + ")";
								item.ActivityLog.SQLType = "Insert";
								item.ActivityLog.TableName = "tblDataLogTemp";
								item.ActivityLog.UserID = item.CurrentUserID;
								item.ActivityLog.SQL = strSql;
								item.ActivityLog.ShopID = shopID;
								MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Receive, trans);
							}
						}
						if (!flag6)
						{
							if (!blnChargeWastage)
							{
								string strSql = " Select shop_inventory_id from tblShopProductInventory  WHERE shop_id = " + item.ReceiveShopId + " AND product_Item_id = " + item.ProductItemId;
								DataRow dataRow5 = new DALReports().ReturnDataRow(strSql, trans);
								if (dataRow5 != null)
								{
									int num8 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow5["shop_inventory_id"]));
									strSql = " Update tblShopProductInventory SET  quantity = quantity + " + Conversions.ToString(item.ReceiveQty) + " WHERE shop_inventory_id = " + Conversions.ToString(num8) + " AND shop_id = " + item.ReceiveShopId;
									SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
									item.ActivityLog.SQLType = "Update";
									item.ActivityLog.TableName = "tblShopProductInventory";
									item.ActivityLog.SQL = strSql;
									item.ActivityLog.ShopID = Conversions.ToInteger(item.ReceiveShopId);
									UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
								}
								else
								{
									if (!flag2)
									{
										strSql = " Insert Into tblShopProductInventory (shop_id, product_Item_id, quantity) VALUES (" + item.ReceiveShopId + ", " + item.ProductItemId + ", " + Conversions.ToString(item.ReceiveQty) + ") Select Ident_Current('tblShopProductInventory')";
										item.PhysicalInvWastagID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
									}
									else
									{
										item.PhysicalInvWastagID = new DALReports().GetMaxID("tblShopProductInventory", "shop_inventory_id", Conversions.ToInteger(item.ReceiveShopId), trans);
										strSql = " Insert Into tblShopProductInventory (shop_inventory_id,shop_id, product_Item_id, quantity) VALUES (" + Conversions.ToString(item.PhysicalInvWastagID) + " , " + item.ReceiveShopId + ", " + item.ProductItemId + ", " + Conversions.ToString(item.ReceiveQty) + ")  ";
										SqlTransaction trans6 = trans;
										string commandText5 = strSql;
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans6, CommandType.Text, commandText5, null, ref RecrodAffected);
										strSql = "IF NOT EXISTS(SELECT * FROM tblShopProductInventory WHERE Product_Item_Id = " + item.ProductItemId + " AND Shop_Id = " + item.ReceiveShopId + ") BEGIN " + strSql + " END";
									}
									item.ActivityLog.SQLType = "Insert";
									item.ActivityLog.TableName = "tblShopProductInventory";
									item.ActivityLog.SQL = strSql;
									item.ActivityLog.ShopID = Conversions.ToInteger(item.ReceiveShopId);
									UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
								}
								InsertWastageDetails(item, trans);
								if (item.DispatchQty != item.ReceiveQty)
								{
									strSql = (flag2 ? (" Insert Into tblStrItemAdjustment (str_item_id, Dispatch_Shop_ID , Receive_Shop_ID, str_id) VALUES (" + item.STRID + "," + item.DispatchShopId + "," + item.ReceiveShopId + ", " + text + ")  ") : (" Insert Into tblStrItemAdjustment (str_item_id, Dispatch_Shop_ID , Receive_Shop_ID) VALUES (" + item.STRID + "," + item.DispatchShopId + "," + item.ReceiveShopId + ")  "));
									SqlTransaction trans7 = trans;
									string commandText6 = strSql;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(trans7, CommandType.Text, commandText6, null, ref RecrodAffected);
									item.ActivityLog.SQLType = "Insert";
									item.ActivityLog.TableName = "tblStrItemAdjustment";
									item.ActivityLog.SQL = strSql;
									item.ActivityLog.ShopID = shopID;
									MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Receive, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
									text2 = "Adjustment";
									if (b == 1)
									{
										strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
										strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'INSERT', 'tblStrItemAdjustment', '" + strSql + "', " + Conversions.ToString(item.CurrentUserID) + ", " + item.DispatchShopId + ")";
										item.ActivityLog.SQLType = "Insert";
										item.ActivityLog.TableName = "tblDataLogTemp";
										item.ActivityLog.UserID = item.CurrentUserID;
										item.ActivityLog.ShopID = shopID;
										item.ActivityLog.SQL = strSql;
										MakeDataLog(Conversions.ToShort(item.ReceiveShopId), b, Conversions.ToShort(item.DispatchShopId), b2, item.ActivityLog, StrAction.Receive, trans);
									}
								}
							}
							else
							{
								string strSql = " Select wastage_id from tblShopWastage  WHERE shop_id = " + item.ReceiveShopId + " AND product_Item_id = " + item.ProductItemId;
								DataRow dataRow6 = new DALReports().ReturnDataRow(strSql, trans);
								if (dataRow6 != null)
								{
									int num9 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow6["wastage_id"]));
									strSql = " Update tblShopWastage SET  qty = case when qty is null then 0 else qty + (" + Conversions.ToString(item.DispatchQty) + ") end quantity +  WHERE wastage_id = " + Conversions.ToString(proPhysicalInvWastageID(trans)) + " AND shop_id = " + item.ReceiveShopId + " AND product_item_id = " + item.ProductItemId;
									SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
									item.ActivityLog.SQLType = "Update";
									item.ActivityLog.TableName = "tblShopWastage";
									item.ActivityLog.SQL = strSql;
									item.ActivityLog.ShopID = Conversions.ToInteger(item.ReceiveShopId);
									UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
								}
								else
								{
									strSql = " Insert Into tblShopWastage (shop_id, wastage_id, product_Item_id, qty) VALUES (" + item.ReceiveShopId + ", " + Conversions.ToString(proPhysicalInvWastageID(trans)) + "," + item.ProductItemId + ", " + Conversions.ToString(item.ReceiveQty) + ")";
									SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
									item.ActivityLog.SQLType = "Insert";
									item.ActivityLog.TableName = "tblShopWastage";
									item.ActivityLog.ShopID = Conversions.ToInteger(item.ReceiveShopId);
									item.ActivityLog.SQL = strSql;
									UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
									UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
								}
								InsertWastageDetails(item, trans);
							}
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Adjustment", TextCompare: true) == 0)
					{
						text = item.StrMasterID;
						string strSql = "Update tblStrItemAdjustment SET  str_swapped = " + Conversions.ToString(item.dblSwapped) + ", str_loss = " + Conversions.ToString(item.dblLoss) + ", str_access = " + Conversions.ToString(item.dblAdjustment) + ", str_new = " + Conversions.ToString(item.dblNewSTRQty) + ", str_total = " + Conversions.ToString(item.dblTotalSTRQty) + ", str_Shop_Adj = " + Conversions.ToString(item.dblSTRShopAdjustment) + " WHERE str_item_adj_id = " + Conversions.ToString(item.STRItemAdjustmentID) + " AND str_item_id = " + item.STRID + " AND Dispatch_Shop_ID = " + item.DispatchShopId + " AND Receive_Shop_ID = " + item.ReceiveShopId;
						SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
						strSql = "Update tblStrItemAdjustment SET  str_swapped = " + Conversions.ToString(item.dblSwapped) + ", str_loss = " + Conversions.ToString(item.dblLoss) + ", str_access = " + Conversions.ToString(item.dblAdjustment) + ", str_new = " + Conversions.ToString(item.dblNewSTRQty) + ", str_total = " + Conversions.ToString(item.dblTotalSTRQty) + ", str_Shop_Adj = " + Conversions.ToString(item.dblSTRShopAdjustment) + " WHERE str_id = " + item.StrMasterID + " AND str_item_id = " + item.STRID + " AND Dispatch_Shop_ID = " + item.DispatchShopId + " AND Receive_Shop_ID = " + item.ReceiveShopId;
						item.ActivityLog.SQLType = "Update";
						item.ActivityLog.TableName = "tblStrItemAdjustment";
						item.ActivityLog.SQL = strSql;
						item.ActivityLog.ShopID = shopID;
						item.ActivityLog.ShopIDList = item.DispatchShopId + "," + item.ReceiveShopId;
						UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
						UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
						if (item.dblSTRShopAdjustment != 0.0)
						{
							flag3 = true;
						}
						if (item.dblTotalSTRQty > 0.0)
						{
							flag4 = true;
						}
						if (item.dblLoss > 0.0)
						{
							strSql = " Select wastage_id from tblShopWastage  WHERE shop_id = " + item.DispatchShopId + " AND product_Item_id = " + item.ProductItemId;
							DataRow dataRow7 = new DALReports().ReturnDataRow(strSql, trans);
							if (dataRow7 != null)
							{
								int num10 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow7["wastage_id"]));
								strSql = " Update tblShopWastage SET  qty = qty + case when qty is null then 0 else qty + (" + Conversions.ToString(item.dblLoss) + ") end   WHERE wastage_id = " + Conversions.ToString(proPhysicalInvWastageID(trans)) + " AND shop_id = " + item.DispatchShopId + " AND product_item_id = " + item.ProductItemId;
								SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
								item.ActivityLog.SQLType = "Update";
								item.ActivityLog.TableName = "tblShopWastage";
								item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
								item.ActivityLog.SQL = strSql;
								UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
								UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							}
							else
							{
								strSql = " Insert Into tblShopWastage (shop_id, wastage_id, product_Item_id, qty) VALUES (" + item.DispatchShopId + ", " + Conversions.ToString(proPhysicalInvWastageID(trans)) + "," + item.ProductItemId + ", " + Conversions.ToString(item.dblLoss) + ")";
								SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
								item.ActivityLog.SQLType = "Insert";
								item.ActivityLog.TableName = "tblShopWastage";
								item.ActivityLog.SQL = strSql;
								item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
								UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
								UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							}
							InsertWastageDetails(item, trans);
						}
						strSql = " Update tblStrItems Set tblStrItems.Net_Dispatch_qty = tblStrItems.Net_Dispatch_qty + " + Conversions.ToString(item.dblAdjustment) + "  FROM  tblStrItems WHERE  tblStrItems.str_item_id = " + item.STRID + " AND tblStrItems.Dispatch_Shop_ID = " + item.DispatchShopId + " AND tblStrItems.Receive_Shop_ID = " + item.ReceiveShopId + " ";
						strSql = strSql + " and str_id = " + text;
						SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
						item.ActivityLog.SQLType = "Update";
						item.ActivityLog.TableName = "tblStrItems";
						item.ActivityLog.SQL = strSql;
						item.ActivityLog.ShopIDList = item.DispatchShopId + "," + item.ReceiveShopId;
						UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
						UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Adjustment-Dispatch", TextCompare: true) != 0)
					{
						continue;
					}
					text = item.StrMasterID;
					if (!blnChargeWastage)
					{
						string strSql = " Select shop_inventory_id from tblShopProductInventory  WHERE shop_id = " + item.DispatchShopId + " AND product_Item_id = " + item.ProductItemId;
						DataRow dataRow8 = new DALReports().ReturnDataRow(strSql, trans);
						if (dataRow8 != null)
						{
							int num11 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow8["shop_inventory_id"]));
							strSql = " Update tblShopProductInventory SET  quantity = quantity + " + Conversions.ToString(item.DispatchQty) + " WHERE shop_inventory_id = " + Conversions.ToString(num11) + " AND shop_id = " + item.DispatchShopId;
							SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblShopProductInventory";
							item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
							item.ActivityLog.SQL = strSql;
							UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
							continue;
						}
						if (!flag2)
						{
							strSql = " Insert Into tblShopProductInventory (shop_id, product_Item_id, quantity) VALUES (" + item.DispatchShopId + ", " + item.ProductItemId + ", " + Conversions.ToString(item.DispatchQty * -1.0) + ")Select Ident_Current('tblShopProductInventory') ";
							item.PhysicalInvWastagID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
						}
						else
						{
							item.PhysicalInvWastagID = new DALReports().GetMaxID("tblShopProductInventory", "shop_inventory_id", Conversions.ToInteger(item.DispatchShopId), trans);
							strSql = " Insert Into tblShopProductInventory (shop_inventory_id,shop_id, product_Item_id, quantity) VALUES (" + Conversions.ToString(item.PhysicalInvWastagID) + " ," + item.DispatchShopId + ", " + item.ProductItemId + ", " + Conversions.ToString(item.DispatchQty * -1.0) + ") ";
							SqlTransaction trans8 = trans;
							string commandText7 = strSql;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans8, CommandType.Text, commandText7, null, ref RecrodAffected);
							strSql = "IF NOT EXISTS(SELECT * FROM tblShopProductInventory WHERE Product_Item_Id = " + item.ProductItemId + " AND Shop_Id = " + item.DispatchShopId + ") BEGIN " + strSql + " END";
						}
						item.ActivityLog.SQLType = "Insert";
						item.ActivityLog.TableName = "tblShopProductInventory";
						item.ActivityLog.SQL = strSql;
						item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
						UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
						UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
					}
					else
					{
						string strSql = " Select wastage_id from tblShopWastage  WHERE shop_id = " + item.DispatchShopId + " AND product_Item_id = " + item.ProductItemId;
						DataRow dataRow9 = new DALReports().ReturnDataRow(strSql, trans);
						if (dataRow9 != null)
						{
							int num12 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow9["wastage_id"]));
							strSql = " Update tblShopWastage SET  quantity = quantity - " + Conversions.ToString(item.DispatchQty) + " WHERE wastage_id = " + Conversions.ToString(proPhysicalInvWastageID(trans)) + " AND shop_id = " + item.DispatchShopId + " AND product_item_id = " + item.ProductItemId;
							SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblShopWastage";
							item.ActivityLog.SQL = strSql;
							item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
							UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
						}
						else
						{
							strSql = " Insert Into tblShopWastage (shop_id, wastage_id, product_Item_id, qty) VALUES (" + item.DispatchShopId + ", " + Conversions.ToString(proPhysicalInvWastageID(trans)) + "," + item.ProductItemId + ", " + Conversions.ToString(item.DispatchQty * -1.0) + ")";
							SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
							item.ActivityLog.SQLType = "Insert";
							item.ActivityLog.TableName = "tblShopWastage";
							item.ActivityLog.SQL = strSql;
							item.ActivityLog.ShopID = Conversions.ToInteger(item.DispatchShopId);
							UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
							UtilityDAL.BuildActivityLog(item.ActivityLog, trans);
						}
						InsertWastageDetails(item, trans);
					}
				}
				if (!flag6 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Receive", TextCompare: true) == 0)
				{
					string strSql = " Update tblSTRs SET  STR_Status = '" + text2 + "' WHERE Str_ID = " + text;
					SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
					STRProcess sTRProcess = new STRProcess();
					sTRProcess.ActivityLog.SQLType = "Update";
					sTRProcess.ActivityLog.TableName = "tblSTRs";
					sTRProcess.ActivityLog.SQL = strSql;
					sTRProcess.ActivityLog.ShopID = Conversions.ToInteger(MObjModal[0].ReceiveShopId);
					sTRProcess.DispatchShopId = MObjModal[0].DispatchShopId;
					sTRProcess.ReceiveShopId = MObjModal[0].ReceiveShopId;
					MakeDataLog(Conversions.ToShort(sTRProcess.ReceiveShopId), b, Conversions.ToShort(sTRProcess.DispatchShopId), b2, sTRProcess.ActivityLog, StrAction.Receive, trans);
					UtilityDAL.BuildActivityLog(sTRProcess.ActivityLog, trans);
					if (b == 1)
					{
						strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
						strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'Update', 'tblSTRs', '" + strSql + "', " + Conversions.ToString(sTRProcess.CurrentUserID) + ", " + MObjModal[0].DispatchShopId + ")";
						sTRProcess.ActivityLog.SQLType = "Insert";
						sTRProcess.ActivityLog.TableName = "tblDataLogTemp";
						sTRProcess.ActivityLog.UserID = sTRProcess.CurrentUserID;
						sTRProcess.ActivityLog.ShopID = Conversions.ToInteger(MObjModal[0].ReceiveShopId);
						sTRProcess.ActivityLog.SQL = strSql;
						MakeDataLog(Conversions.ToShort(sTRProcess.ReceiveShopId), b, Conversions.ToShort(sTRProcess.DispatchShopId), b2, sTRProcess.ActivityLog, StrAction.Receive, trans);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Adjustment-Dispatch", TextCompare: true) == 0)
				{
					string strSql = "Update tblSTRs SET str_status = 'Close' , Dispatch_Status = 'Inventory Adjusted' WHERE str_id = " + text;
					SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
					STRProcess sTRProcess2 = new STRProcess();
					sTRProcess2.ActivityLog.SQLType = "Update";
					sTRProcess2.ActivityLog.TableName = "tblSTRs";
					sTRProcess2.ActivityLog.SQL = strSql;
					sTRProcess2.ActivityLog.ShopID = Conversions.ToInteger(MObjModal[0].DispatchShopId);
					sTRProcess2.DispatchShopId = MObjModal[0].DispatchShopId;
					sTRProcess2.ReceiveShopId = MObjModal[0].ReceiveShopId;
					MakeDataLog(Conversions.ToShort(sTRProcess2.ReceiveShopId), b, Conversions.ToShort(sTRProcess2.DispatchShopId), b2, sTRProcess2.ActivityLog, StrAction.Dispatch, trans);
					UtilityDAL.BuildActivityLog(sTRProcess2.ActivityLog, trans);
					if (b2 == 1)
					{
						strSql = Strings.Replace(strSql, "'", "''", 1, -1, CompareMethod.Text);
						strSql = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'Update', 'tblSTRs', '" + strSql + "', " + Conversions.ToString(sTRProcess2.CurrentUserID) + ", " + MObjModal[0].ReceiveShopId + ")";
						sTRProcess2.ActivityLog.SQLType = "Insert";
						sTRProcess2.ActivityLog.TableName = "tblDataLogTemp";
						sTRProcess2.ActivityLog.UserID = sTRProcess2.CurrentUserID;
						sTRProcess2.ActivityLog.SQL = strSql;
						sTRProcess2.ActivityLog.ShopID = Conversions.ToInteger(MObjModal[0].DispatchShopId);
						MakeDataLog(Conversions.ToShort(sTRProcess2.ReceiveShopId), b, Conversions.ToShort(sTRProcess2.DispatchShopId), b2, sTRProcess2.ActivityLog, StrAction.Dispatch, trans);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSTR_Status, "Adjustment", TextCompare: true) == 0)
				{
					string strSql = ((!flag3) ? ("Update tblSTRs SET str_status = 'Close',  dispatch_status = 'Inventory Adjusted' WHERE str_id = " + text) : ("Update tblSTRs SET str_status = 'Inventory Update',  dispatch_status = 'Inventory Update' WHERE str_id = " + text));
					SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
					STRProcess sTRProcess3 = new STRProcess();
					sTRProcess3.ActivityLog.SQLType = "Update";
					sTRProcess3.ActivityLog.TableName = "tblSTRs";
					sTRProcess3.ActivityLog.SQL = strSql;
					sTRProcess3.ActivityLog.ShopIDList = MObjModal[0].DispatchShopId + "," + MObjModal[0].ReceiveShopId;
					UtilityDAL.BuildSQLLog(sTRProcess3.ActivityLog, trans);
					UtilityDAL.BuildActivityLog(sTRProcess3.ActivityLog, trans);
					if (flag4)
					{
						InsertStrChain(ObjDataView, trans);
					}
					if (!flag5)
					{
					}
				}
				if (!flag)
				{
					trans.Commit();
				}
			}
			catch (SqlException ex7)
			{
				ProjectData.SetProjectError(ex7);
				SqlException ex8 = ex7;
				if (!flag)
				{
					trans.Rollback();
				}
				throw ex8;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				if (!flag)
				{
					trans.Rollback();
				}
				throw ex10;
			}
			finally
			{
				if (!flag)
				{
					if (sqlConnection.State == ConnectionState.Open)
					{
						sqlConnection.Close();
					}
					sqlConnection.Dispose();
				}
			}
			return result;
		}
	}

	private void InsertWastageDetails(STRProcess MObjModal, SqlTransaction Trans)
	{
		try
		{
			string text = "Insert Into tblShopWastageDetails (Shop_ID, wastage_id, Product_Item_ID, Dated, Qty, Comments) VALUES (" + MObjModal.DispatchShopId + ", " + Conversions.ToString(proPhysicalInvWastageID(Trans)) + ", " + MObjModal.ProductItemId + ", '" + DateAndTime.Now.ToString("yyyy-MM-dd") + "', " + Conversions.ToString(MObjModal.DispatchQty) + ", '" + MObjModal.Comments + "')";
			SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null);
			MObjModal.ActivityLog.SQLType = "Insert";
			MObjModal.ActivityLog.TableName = "tblShopWastageDetails";
			MObjModal.ActivityLog.SQL = text;
			MObjModal.ActivityLog.ShopID = Conversions.ToInteger(MObjModal.DispatchShopId);
			UtilityDAL.BuildSQLLog(MObjModal.ActivityLog, Trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int proPhysicalInvWastageID(SqlTransaction trans)
	{
		try
		{
			int result = 0;
			string text = "select wastage_id from tblDefWastages where field_name ='STR Wastage'";
			using (SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null))
			{
				DataRow dataRow = new DALReports().ReturnDataRow(text, trans);
				if (dataRow != null)
				{
					result = Conversions.ToInteger(dataRow["wastage_id"]);
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void CheckAlowingOfTransactionConcernsToPhysicalAuditDate(int ShopID, DateTime CheckDate, SqlTransaction trans)
	{
		bool flag = false;
		try
		{
			blnChargeWastage = false;
			blnAllowSaving = true;
			string strSql = "Select max(Check_Date) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(ShopID) + " AND Status = 'Close'";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
			DateTime t = default(DateTime);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Check_Date"])))
				{
					flag = false;
				}
				else
				{
					t = Conversions.ToDate(dataRow["Check_Date"]);
					flag = true;
				}
			}
			if (flag)
			{
				if (DateTime.Compare(CheckDate, t) <= 0)
				{
					strSql = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'AllowTransBeforePhysical')";
					DataRow dataRow2 = new DALReports().ReturnDataRow(strSql, trans);
					if (dataRow2 == null || !Conversions.ToBoolean(dataRow2["config_value"]))
					{
						throw new Exception("Transaction before the Physical Audit date is not allowed");
					}
					blnChargeWastage = true;
					blnAllowSaving = true;
				}
				else
				{
					blnChargeWastage = false;
					blnAllowSaving = true;
				}
			}
			else
			{
				blnChargeWastage = false;
				blnAllowSaving = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsStatusChanged(STRProcess mObjModal)
	{
		try
		{
			string commandText = " SELECT str_id, str_master_id, str_number, str_status, dispatch_status, receive_status  From tblStrs WHERE (str_id = " + mObjModal.STRID + ") AND (str_status = '" + mObjModal.STRStatus + "') AND (dispatch_status = '" + mObjModal.DispatchStatus + "') AND (receive_status = '" + mObjModal.ReceiptStatus + "') ";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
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

	public bool AllowNewItemInDispatch(STRProcess mObjModal, bool Shop_Misc_Config)
	{
		try
		{
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: (!Shop_Misc_Config) ? ("SELECT new_item_in_str_dispatch From tblDefShops WHERE (shop_id = " + mObjModal.DispatchShopId + ")") : ("SELECT config_value FROM tblShopConfiguration WHERE (config_name = 'new_item_in_str_dispatch') AND (shop_id = " + mObjModal.DispatchShopId + ")"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (sqlDataReader.HasRows)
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

	private void MakeDataLog(short ReceiveShopID, byte RType, short DispatchShopID, byte DType, ActivityLog log, StrAction Action, SqlTransaction trans)
	{
		try
		{
			if ((DType == 0 && RType == 0) ? true : false)
			{
				switch (Action)
				{
				}
				log.ShopIDList = Conversions.ToString((int)DispatchShopID);
				UtilityDAL.BuildSQLLog(log, trans);
			}
			else if ((DType == 0 && RType == 1) ? true : false)
			{
				switch (Action)
				{
				case StrAction.Dispatch:
					log.ShopIDList = Conversions.ToString((int)ReceiveShopID);
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.Receive:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.AdjustmentDispatch:
					log.ShopIDList = Conversions.ToString((int)ReceiveShopID);
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.Adjustment:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				}
			}
			else if ((DType == 1 && RType == 0) ? true : false)
			{
				switch (Action)
				{
				case StrAction.Dispatch:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.Receive:
					log.ShopIDList = Conversions.ToString((int)DispatchShopID);
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.AdjustmentDispatch:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.Adjustment:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				}
			}
			else if ((DType == 1 && RType == 1) ? true : false)
			{
				switch (Action)
				{
				case StrAction.Dispatch:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.Receive:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.AdjustmentDispatch:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				case StrAction.Adjustment:
					UtilityDAL.BuildSQLLog(log, trans);
					break;
				}
			}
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

	public DataTable FillAdjusmentGrid(STRProcess MObjModal)
	{
		bool result = false;
		bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"), out result);
		try
		{
			string selectCommandText;
			if (MObjModal.BlnProductCodeOnly)
			{
				selectCommandText = (result ? (" SELECT tblStrItemAdjustment.str_item_adj_id, tblStrItemAdjustment.str_item_id, tblStrItems.Product_Item_ID, tblDefProducts.Product_number AS Product,  tblDefProducts.item_name AS ProductName, tblStrItems.dispatch_quantity, tblStrItems.receive_quantity, tblStrItemAdjustment.str_swapped,  tblStrItemAdjustment.str_loss, tblStrItemAdjustment.str_access, tblStrItemAdjustment.str_new, tblStrItemAdjustment.str_total, 0.0 AS AdjustedQty,  tblStrItemAdjustment.str_Shop_Adj AS ShopAdj FROM tblStrItemAdjustment INNER JOIN  tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND  tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND  tblStrItemAdjustment.Receive_Shop_ID = tblStrItems.Receive_Shop_ID AND  tblStrItems.str_id = tblStrItemAdjustment.str_id INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE(tblStrItems.str_id = " + MObjModal.STRID + ") ORDER BY tblDefProducts.Product_number ") : (" SELECT tblStrItemAdjustment.str_item_adj_id, tblStrItemAdjustment.str_item_id, tblStrItems.Product_Item_ID, tblDefProducts.Product_number AS Product,  tblDefProducts.item_name AS ProductName, tblStrItems.dispatch_quantity, tblStrItems.receive_quantity, tblStrItemAdjustment.str_swapped,  tblStrItemAdjustment.str_loss, tblStrItemAdjustment.str_access, tblStrItemAdjustment.str_new, tblStrItemAdjustment.str_total, 0.0 AS AdjustedQty,  tblStrItemAdjustment.str_Shop_Adj AS ShopAdj FROM tblStrItemAdjustment INNER JOIN  tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND  tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND  tblStrItemAdjustment.Receive_Shop_ID = tblStrItems.Receive_Shop_ID INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE(tblStrItems.str_id = " + MObjModal.STRID + ") ORDER BY tblDefProducts.Product_number "));
			}
			else if (!result)
			{
				selectCommandText = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Code_Only"))) ? " SELECT tblStrItemAdjustment.str_item_adj_id, tblStrItemAdjustment.str_item_id, tblStrItems.Product_Item_ID,  case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS Product, " : " SELECT tblStrItemAdjustment.str_item_adj_id, tblStrItemAdjustment.str_item_id, tblStrItems.Product_Item_ID,  tblDefProducts.Product_number AS Product, ");
				selectCommandText = selectCommandText + " tblDefProducts.item_name AS ProductName, tblStrItems.dispatch_quantity, tblStrItems.receive_quantity, tblStrItemAdjustment.str_swapped,  tblStrItemAdjustment.str_loss, tblStrItemAdjustment.str_access, tblStrItemAdjustment.str_new, tblStrItemAdjustment.str_total, 0.0 AS AdjustedQty,  tblStrItemAdjustment.str_Shop_Adj AS ShopAdj  FROM tblStrItemAdjustment INNER JOIN  tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND  tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND  tblStrItemAdjustment.Receive_Shop_ID = tblStrItems.Receive_Shop_ID INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE(tblStrItems.str_id = " + MObjModal.STRID + ") ";
			}
			else
			{
				selectCommandText = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Code_Only"))) ? " SELECT tblStrItemAdjustment.str_item_adj_id, tblStrItemAdjustment.str_item_id, tblStrItems.Product_Item_ID,  case when tbldeflineitems.isassortmentenabled= 1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS Product, " : " SELECT tblStrItemAdjustment.str_item_adj_id, tblStrItemAdjustment.str_item_id, tblStrItems.Product_Item_ID,  tblDefProducts.Product_number AS Product, ");
				selectCommandText = selectCommandText + " tblDefProducts.item_name AS ProductName, tblStrItems.dispatch_quantity, tblStrItems.receive_quantity, tblStrItemAdjustment.str_swapped,  tblStrItemAdjustment.str_loss, tblStrItemAdjustment.str_access, tblStrItemAdjustment.str_new, tblStrItemAdjustment.str_total, 0.0 AS AdjustedQty,  tblStrItemAdjustment.str_Shop_Adj AS ShopAdj  FROM tblStrItemAdjustment INNER JOIN  tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND  tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND  tblStrItemAdjustment.Receive_Shop_ID = tblStrItems.Receive_Shop_ID AND  tblStrItems.str_id = tblStrItemAdjustment.str_id INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE(tblStrItems.str_id = " + MObjModal.STRID + ") ";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDispatchReceiptData(STRProcess MObjModal)
	{
		try
		{
			string selectCommandText = ((MObjModal.BlnIsHOAccount | MObjModal.BlnIsDispatch) ? (MObjModal.BlnProductCodeOnly ? (" SELECT tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_number AS Product, tblDefProducts.item_name AS Product_Name, 0 AS Existing_Qty, tblStrItems.str_quantity, tblStrItems.carton_no, tblStrItems.dispatch_quantity,  ROUND(tblStrItems.dispatch_quantity * tblStrItems.product_price, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ") AS Dispatched_Value, tblStrItems.receive_quantity,  ROUND(tblStrItems.receive_quantity * tblStrItems.product_price, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ") AS Received_Value, tblStrItems.str_item_id, tblStrItems.product_price AS Descr  FROM tblStrItems INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE(tblStrItems.str_id = " + MObjModal.STRID + ")  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order,  tblDefSizes.field_code ") : (" SELECT tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.item_name AS Product_Name, 0 AS Existing_Qty, tblStrItems.str_quantity,  tblStrItems.carton_no, tblStrItems.dispatch_quantity, ROUND(tblStrItems.dispatch_quantity * tblStrItems.product_price, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ") AS Dispatched_Value,  tblStrItems.receive_quantity, ROUND(tblStrItems.receive_quantity * tblStrItems.product_price, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ") AS Received_Value, tblStrItems.str_item_id,  tblStrItems.product_price AS Descr FROM tblStrItems INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (tblStrItems.str_id = " + MObjModal.STRID + ") ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order,  tblDefSizes.field_code ")) : (MObjModal.BlnProductCodeOnly ? (" SELECT tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_number AS Product, tblDefProducts.item_name AS Product_Name,  0 AS Existing_Qty, tblStrItems.str_quantity, tblStrItems.carton_no, tblStrItems.dispatch_quantity,  ROUND(tblStrItems.dispatch_quantity * tblStrItems.product_price, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ") AS Dispatched_Value, tblStrItems.receive_quantity,  ROUND(tblStrItems.receive_quantity * tblStrItems.product_price, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ") AS Received_Value, tblStrItems.str_item_id, tblStrItems.product_price AS Descr  FROM tblStrItems INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE(tblStrItems.str_id = " + MObjModal.STRID + ")  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order,  tblDefCombinitions.field_code ") : (" SELECT tblDefProducts.line_item_id, tblProductItem.Product_Item_ID,case when tbldeflineitems.isassortmentenabled=1 then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS Product, tblDefProducts.item_name AS Product_Name, 0 AS Existing_Qty, tblStrItems.str_quantity,  tblStrItems.carton_no, tblStrItems.dispatch_quantity, ROUND(tblStrItems.dispatch_quantity * tblStrItems.product_price, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + " ) AS Dispatched_Value,  tblStrItems.receive_quantity, ROUND(tblStrItems.receive_quantity * tblStrItems.product_price, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ") AS Received_Value, tblStrItems.str_item_id,   tblStrItems.product_price AS Descr FROM tblStrItems INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE(tblStrItems.str_id = " + MObjModal.STRID + ") ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.field_code,  tblDefCombinitions.sort_order ")));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void InsertStrChain(DataView ObjDataTable, SqlTransaction trans)
	{
		string text = "";
		string value = "";
		string text2 = "";
		short recordIndex = 0;
		string left = "";
		STRProcess sTRProcess = new STRProcess();
		int num = 0;
		int num2 = 0;
		bool flag = false;
		long num3 = 0L;
		try
		{
			flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select isnull(Max(str_item_Id),0) + 1  from tblstrItems where str_ID =", ObjDataTable[recordIndex]["StrMasterID"]));
			DataRow dataRow = new DALReports().ReturnDataRow(text, trans);
			if (dataRow != null)
			{
				num3 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0]));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag = false;
			ProjectData.ClearProjectError();
		}
		checked
		{
			try
			{
				short num4 = (short)(ObjDataTable.Count - 1);
				recordIndex = 0;
				int num7 = default(int);
				while (true)
				{
					short num5 = recordIndex;
					short num6 = num4;
					if (num5 > num6)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(left, ObjDataTable[recordIndex]["ReceiveShopId"], TextCompare: true))
					{
						left = ObjDataTable[recordIndex]["ReceiveShopId"].ToString();
						text = "Select max(str_Number) as str_Number From TBLSTRS";
						DALReports dALReports = new DALReports();
						DataRow dataRow2 = dALReports.ReturnDataRow(text, trans);
						if (dataRow2 != null)
						{
							value = Conversions.ToString(dataRow2["str_Number"]);
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT dispatch_user_id FROM tblStrs WHERE str_id = ", ObjDataTable[recordIndex]["StrMasterID"]));
						DataRow dataRow3 = dALReports.ReturnDataRow(text, trans);
						if (dataRow3 != null)
						{
							ObjDataTable[recordIndex]["DispatchUserID"] = RuntimeHelpers.GetObjectValue(dataRow2["str_Number"]);
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT Delivery_Media_ID From cboDeliveryMedia Where field_name = '", ObjDataTable[recordIndex]["DeliveryMode"]), "'"));
						DataRow dataRow4 = dALReports.ReturnDataRow(text, trans);
						if (dataRow4 != null)
						{
							num7 = Conversions.ToInteger(dataRow4["Delivery_Media_ID"]);
						}
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" Insert Into tblStrs (str_number, str_status, issue_user_id, issue_date, str_mode, Dispatch_Date, dispatch_shop_id, Dispatch_User_ID, dispatch_status, receive_shop_id, receive_status, delivery_media, str_master_id) VALUES (" + Conversions.ToString(Conversions.ToDouble(value) + 1.0), ", 'Open',"), ObjDataTable[recordIndex]["CurrentUserID"]), ",'"), Conversions.ToDate(ObjDataTable[recordIndex]["IssueDate"]).ToString("yyyy-MM-dd")), "','Wait', "), "'"), Strings.Format(Conversions.ToDate(ObjDataTable[recordIndex]["DispatchedDate"].ToString()), "yyyy-MM-dd")), "', "), ObjDataTable[recordIndex]["DispatchShopId"]), ","), ObjDataTable[recordIndex]["DispatchUserID"]), ", 'Dispatched',"), ObjDataTable[recordIndex]["ReceiveShopId"]), ",'Awaited',"), num7), ", "), ObjDataTable[recordIndex]["StrMasterID"]), ") Select Ident_current('tblStrs') "));
						text2 = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Insert Into tblStrs (str_id, str_number, str_status, issue_user_id, issue_date, str_mode, Dispatch_Date, dispatch_shop_id, Dispatch_User_ID, dispatch_status, receive_shop_id, receive_status, delivery_media, str_master_id) VALUES (" + text2, ","), Conversions.ToString(Conversions.ToDouble(value) + 1.0)), ", 'Open',"), ObjDataTable[recordIndex]["CurrentUserID"]), ",'"), Conversions.ToDate(ObjDataTable[recordIndex]["IssueDate"]).ToString("yyyy-MM-dd")), "','Wait', "), "'"), Strings.Format(Conversions.ToDate(ObjDataTable[recordIndex]["DispatchedDate"].ToString()), "yyyy-MM-dd")), "', "), ObjDataTable[recordIndex]["DispatchShopId"]), ","), ObjDataTable[recordIndex]["DispatchUserID"]), ", 'Dispatched',"), ObjDataTable[recordIndex]["ReceiveShopId"]), ",'Awaited',"), num7), ", "), ObjDataTable[recordIndex]["StrMasterID"]), ")"));
						sTRProcess.ActivityLog.SQLType = "Insert";
						sTRProcess.ActivityLog.TableName = "tblSTRs";
						sTRProcess.ActivityLog.SQL = text;
						sTRProcess.ActivityLog.ShopIDList = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ObjDataTable[recordIndex]["DispatchShopId"], ","), ObjDataTable[recordIndex]["ReceiveShopId"]));
						UtilityDAL.BuildSQLLog(sTRProcess.ActivityLog, trans);
						UtilityDAL.BuildActivityLog(sTRProcess.ActivityLog, trans);
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Insert Into tblStrChain (Str_ID, next_str_id) VALUES (", ObjDataTable[recordIndex]["StrMasterID"]), ", "), text2), ")"));
						SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null);
						sTRProcess.ActivityLog.SQLType = "Insert";
						sTRProcess.ActivityLog.TableName = "tblStrChain";
						sTRProcess.ActivityLog.SQL = text;
						sTRProcess.ActivityLog.ShopIDList = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ObjDataTable[recordIndex]["DispatchShopId"], ","), ObjDataTable[recordIndex]["ReceiveShopId"]));
						UtilityDAL.BuildSQLLog(sTRProcess.ActivityLog, trans);
						UtilityDAL.BuildActivityLog(sTRProcess.ActivityLog, trans);
					}
					if (!flag)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert INTO tblStrItems (Str_ID, Product_Item_id, str_quantity, Dispatch_Quantity, Dispatch_Shop_ID, Receive_Shop_ID, Net_Dispatch_qty) VALUES (" + text2, ","), ObjDataTable[recordIndex]["ProductItemId"]), ","), ObjDataTable[recordIndex]["DispatchQty"]), ","), ObjDataTable[recordIndex]["DispatchQty"]), ","), ObjDataTable[recordIndex]["DispatchShopId"]), ","), ObjDataTable[recordIndex]["ReceiveShopId"]), ",0)"));
						SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null);
					}
					else
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert INTO tblStrItems (str_item_id, Str_ID, Product_Item_id, str_quantity, Dispatch_Quantity, Dispatch_Shop_ID, Receive_Shop_ID, Net_Dispatch_qty) VALUES (" + Conversions.ToString(num3), ","), text2), ","), ObjDataTable[recordIndex]["ProductItemId"]), ","), ObjDataTable[recordIndex]["DispatchQty"]), ","), ObjDataTable[recordIndex]["DispatchQty"]), ","), ObjDataTable[recordIndex]["DispatchShopId"]), ","), ObjDataTable[recordIndex]["ReceiveShopId"]), ",0)"));
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
						num3++;
					}
					sTRProcess.ActivityLog.SQLType = "Insert";
					sTRProcess.ActivityLog.TableName = "tblStrItems";
					sTRProcess.ActivityLog.SQL = text;
					sTRProcess.ActivityLog.ShopIDList = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ObjDataTable[recordIndex]["DispatchShopId"], ","), ObjDataTable[recordIndex]["ReceiveShopId"]));
					UtilityDAL.BuildSQLLog(sTRProcess.ActivityLog, trans);
					UtilityDAL.BuildActivityLog(sTRProcess.ActivityLog, trans);
					text = "Update tblStrItems SET tblStrItems.product_price = tblDefProductPrice.product_price, tblStrItems.cost_price = ISNULL(tblProductItem.[Avg_Cost_Price ], 0)  FROM tblStrItems INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  Where (tblStrItems.str_id = " + text2 + ") And (tblDefProductPrice.end_date Is Null) ";
					SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null);
					sTRProcess.ActivityLog.SQLType = "Update";
					sTRProcess.ActivityLog.TableName = "tblStrItems";
					sTRProcess.ActivityLog.SQL = text;
					sTRProcess.ActivityLog.ShopIDList = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ObjDataTable[recordIndex]["DispatchShopId"], ","), ObjDataTable[recordIndex]["ReceiveShopId"]));
					UtilityDAL.BuildSQLLog(sTRProcess.ActivityLog, trans);
					UtilityDAL.BuildActivityLog(sTRProcess.ActivityLog, trans);
					num = Conversions.ToInteger(ObjDataTable[recordIndex]["DispatchShopId"]);
					num2 = Conversions.ToInteger(ObjDataTable[recordIndex]["ReceiveShopId"]);
					recordIndex = (short)unchecked(recordIndex + 1);
				}
			}
			catch (SqlException ex3)
			{
				ProjectData.SetProjectError(ex3);
				SqlException ex4 = ex3;
				throw ex4;
			}
		}
	}

	public bool CheckNewSTRsAllowedInAdjustment(int intSTR)
	{
		string text = "";
		int num = 0;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction trans = sqlConnection.BeginTransaction();
		if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("AllowNewSTRInAdjustment")))
		{
			text = " SELECT COUNT(str_chain_id) AS Record_Count From tblStrChain WHERE (next_str_id = " + Conversions.ToString(intSTR) + ") ";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(text, trans);
			if (dataRow != null)
			{
				num = Conversions.ToInteger(dataRow["Record_Count"]);
			}
			if (num >= 1)
			{
				return false;
			}
		}
		return true;
	}
}
