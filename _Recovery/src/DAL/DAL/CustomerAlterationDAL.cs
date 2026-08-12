using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class CustomerAlterationDAL
{
	private enum EnumACTION
	{
		SAVE,
		UPDATE,
		DELETE
	}

	[DebuggerNonUserCode]
	public CustomerAlterationDAL()
	{
	}

	public void UpdateDeliveryStatus(bool status, int OrderID, int ShopID, SqlTransaction trans)
	{
		try
		{
			object obj = "update tblShopOrderAlteration set Delivered = " + Conversions.ToString(Convert.ToByte(status)) + " Where order_altration_id = " + Conversions.ToString(OrderID) + " and Shop_ID = " + Conversions.ToString(ShopID);
			string commandText = Conversions.ToString(obj);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.TableName = "tblShopOrderAlteration";
			activityLog.SQLType = "Update";
			activityLog.SQL = Conversions.ToString(obj);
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

	public DataTable GetAll(string WhereClause = "")
	{
		try
		{
			string text = "SELECT     tblShopOrderAlteration.order_altration_id, tblDefShops.shop_name [Shop], tblShopOrderAlteration.ref_no [Ref No], tblShopOrderAlteration.order_no [Order No], tblShopOrderAlteration.order_date [Order Date], tblShopOrderAlteration.Try_date [Try Date], tblShopOrderAlteration.delivery_date [Delivery Date], case when(left(customer_name,1)=',') then substring(customer_name,2,len(customer_name)) else customer_name end [Customer], tblShopOrderAlteration.customer_address [Customer Address], tblShopOrderAlteration.customer_contact_no [Customer Contact], tblShopOrderAlteration.total_amount [Total Amount], tblShopOrderAlteration.advance_received [Advance Received], tblShopOrderAlteration.ref_type [Ref Type], tblShopOrderAlteration.status [Status], tblShopOrderAlteration.comments [Technical Detail] , tblShopOrderAlteration.balance_amount [Balance Amount],isnull(tblShopOrderAlteration.total_amount , 0 )- isnull (tblShopOrderAlteration.advance_received, 0) - isnull(tblShopOrderAlteration.balance_amount,0)  as [Remaining Balance],     PaymentMode_forAdvance [Payment Mode for Advance], Credit_Card_id_forAdvance , tblShopOrderAlteration.PaymentMode_forBalance [Payment Mode for Balance], tblShopOrderAlteration.Credit_Card_id_forBalance,clear_at_shop_date, clear_at_shop_comments, time_barred_date, time_barred_comments  ,    Delivered, ISNULL(tblShopOrderAlteration.IsLayWayOrder,0) [Lay Way], Cancel_Amount, Remarks   FROM         tblShopOrderAlteration INNER JOIN    tblDefShops ON tblShopOrderAlteration.shop_id = tblDefShops.shop_id ";
			text += WhereClause;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public DataTable GetDetail(int PKID, int SaleId, int Shopid)
	{
		try
		{
			string selectCommandText = "SELECT isnull(SaleDetail.sale_line_item_id,0) as sale_line_item_id, AlterationDetail.order_altration_detail_id as   order_altration_detail_id,  AlterationDetail.shop_id AS shop_id, AlterationDetail.order_altration_id as  order_altration_id,   AlterationDetail.[Item Name] as [Item Name], AlterationDetail.Qty as [Qty], AlterationDetail.[Unit Price] as [Unit Price],  AlterationDetail.garment as garment, AlterationDetail.fabric  as fabric,AlterationDetail.occasion as occasion,   AlterationDetail.embroidery as embroidery,  AlterationDetail.instructions as [instructions], AlterationDetail.[Total Price] as [Total Price],   case when ( SaleDetail.Product_Item_ID is null or SaleDetail.Product_Item_ID = 0 ) then AlterationDetail.garment else SaleDetail.Product_Item_ID  end AS SaleItemID,SaleDetail.discount_id as  SaleDiscID,AlterationDetail.[Unit Disc] as [Unit Disc],AlterationDetail.[Delete] as [Delete]  FROM (SELECT sale_line_item_id, Product_Item_ID,  shop_id, sale_id, discount_id,product_discount_amount FROM tblSalesLineItems  WHERE (shop_id =" + Conversions.ToString(Shopid) + ") AND   (sale_id =  " + Conversions.ToString(SaleId) + ")) AS SaleDetail RIGHT OUTER JOIN  (SELECT order_altration_detail_id, shop_id, order_altration_id,  item_name AS [Item Name], qty AS Qty,  unit_price AS [Unit Price], case garment when '' then '0' else garment end as  garment, fabric, occasion,embroidery,  instructions, ISNULL(qty, 0) * (ISNULL(unit_price, 0)-ISNULL(unit_disc_amt,0)) AS [Total Price],ISNULL(unit_disc_amt, 0) AS [Unit Disc],'Delete' AS [Delete]  FROM tblShopOrderDetail  WHERE   (order_altration_id = " + Conversions.ToString(PKID) + ") and shop_id=" + Conversions.ToString(Shopid) + ") AS AlterationDetail ON  SaleDetail.Product_Item_ID = AlterationDetail.garment";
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

	public int GetSaleID(int PKID, int Shopid)
	{
		try
		{
			string commandText = "Select Sale_Id from tblsales where  external_ref_type in ('order','Alteration') and external_ref_id='" + Conversions.ToString(Shopid) + "-" + Conversions.ToString(PKID) + "'";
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

	public string GetSaleIDsString(int PKID, int Shopid)
	{
		try
		{
			string text = "";
			text = "Select Sale_Id from tblsales where  external_ref_type in ('order','Alteration') and external_ref_id='" + Conversions.ToString(Shopid) + "-" + Conversions.ToString(PKID) + "'";
			string text2 = default(string);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) != 0) ? (text2 + "," + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["Sale_Id"])))) : Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["Sale_Id"]))));
					}
				}
				else
				{
					text2 = "";
				}
			}
			return text2;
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

	public string GetCustomer(int SaleID, int ShopID)
	{
		string result = "0,0";
		try
		{
			string text = "";
			text = "Select isnull(Member_ID,0) as MemberID , isnull(MemberShopID,0) as MemberShopID from tblsales where  Sale_ID=" + Conversions.ToString(SaleID) + " and Shop_ID = " + Conversions.ToString(ShopID);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(sqlDataReader["MemberID"], ","), sqlDataReader["MemberShopID"]));
					}
				}
				else
				{
					result = "0,0";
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

	public int GetNextRefNo(int ShopID)
	{
		try
		{
			string commandText = "SELECT ISNULL(MAX(ref_no), 0) + 1 AS NewRefNo  FROM  tblShopOrderAlteration WHERE shop_id = " + Conversions.ToString(ShopID) + "";
			int result = default(int);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["NewRefNo"]));
					}
				}
				else
				{
					result = 1;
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

	public int funGetNewAlterationID(int ShopID)
	{
		try
		{
			string commandText = "SELECT     max(order_altration_id) as AlterationID  FROM  tblShopOrderAlteration  WHERE (shop_id = " + Conversions.ToString(ShopID) + ")";
			int result = default(int);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["AlterationID"]));
					}
				}
				else
				{
					result = 1;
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

	public bool CancelOrder(ref CustomerAlteration objAlteration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			text = "Update tblShopOrderAlteration Set Cancel_Amount = " + Conversions.ToString(objAlteration.CancelAmount) + ", Status =  '" + objAlteration.Status + "', Remarks = '" + objAlteration.Remarks + "' WHERE shop_id = " + Conversions.ToString(objAlteration.ShopID) + " AND order_altration_id =  " + Conversions.ToString(objAlteration.OrderAltrationID) + "";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objAlteration.ActivityLog.SQLType = "Update";
			objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			objAlteration.ActivityLog.FormAction = "UPDATE";
			objAlteration.ActivityLog.LogRef = Conversions.ToString(objAlteration.OrderAltrationID);
			objAlteration.ActivityLog.RefType = "Order Alteration ID";
			UtilityDAL.BuildActivityLog(objAlteration.ActivityLog, sqlTransaction);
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

	public bool Add(ref CustomerAlteration objAlteration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			bool flag = false;
			bool flag2 = false;
			try
			{
				flag2 = !objAlteration.BlnIsLayWayOrder;
				flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			int num;
			string text;
			if (!flag)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblShopOrderAlteration  (shop_id, ref_no, order_no, order_date, delivery_date, customer_name, customer_address, customer_contact_no, total_amount, advance_received, ref_type, status, employee_id, comments, PaymentMode_forAdvance, Credit_Card_id_forAdvance , disp_to_ho_date, recv_at_ho_date, send_to_shop_date, recv_at_shop_from_ho_date, Try_Date, IsLayWayOrder )  VALUES     (" + Conversions.ToString(objAlteration.ShopID), ","), Conversions.ToString(objAlteration.RefNo)), ","), Conversions.ToString(objAlteration.OrderNo)), ",'"), Strings.Format(objAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt")), "', '"), Strings.Format(objAlteration.DeliveryDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objAlteration.CustomerName), "',N'"), objAlteration.CustomerAddress), "',N'"), objAlteration.CustomerContactNo), "','"), Conversions.ToString(objAlteration.TotalAmount)), "','"), Conversions.ToString(objAlteration.AdvanceReceived)), "',N'"), objAlteration.RefType), "',N'"), objAlteration.Status), "','"), Conversions.ToString(objAlteration.EmployeeID)), "',N'"), objAlteration.Comments), "','"), objAlteration.PaymentModeforAdvance), "',"), Interaction.IIf(objAlteration.CreditCardIDForAdvance < 0, "NULL", objAlteration.CreditCardIDForAdvance)), ", "), "'"), Strings.Format(objAlteration.DispToHoDate, "dd/MMM/yyyy hh:mm:ss tt")), "','"), Strings.Format(objAlteration.RecvAtHoDate, "dd/MMM/yyyy hh:mm:ss tt")), "','"), Strings.Format(objAlteration.SendToShopDate, "dd/MMM/yyyy hh:mm:ss tt")), "','"), Strings.Format(objAlteration.RecvAtShopFromHoDate, "dd/MMM/yyyy hh:mm:ss tt")), "',"), Interaction.IIf(DateTime.Compare(objAlteration.TryDate, DateAndTime.Now.Date.AddYears(-200)) < 0, "NULL", "'" + Strings.Format(objAlteration.TryDate, "dd/MMM/yyyy hh:mm:ss tt") + "'")), ","), Convert.ToByte(objAlteration.BlnIsLayWayOrder)), ")"), " Select Ident_Current('tblShopOrderAlteration')"));
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			}
			else
			{
				num = new DALReports().GetMaxID("tblShopOrderAlteration", "order_altration_id", objAlteration.ShopID, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblShopOrderAlteration  (order_altration_id , shop_id, ref_no, order_no, order_date, delivery_date, customer_name, customer_address, customer_contact_no, total_amount, advance_received, ref_type, status, employee_id, comments, PaymentMode_forAdvance, Credit_Card_id_forAdvance , disp_to_ho_date, recv_at_ho_date, send_to_shop_date, recv_at_shop_from_ho_date, Try_Date, Delivered, IsLayWayOrder  )  VALUES     (" + Conversions.ToString(num), " ,  "), Conversions.ToString(objAlteration.ShopID)), ","), Conversions.ToString(objAlteration.RefNo)), ","), Conversions.ToString(objAlteration.OrderNo)), ",'"), Strings.Format(objAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt")), "', '"), Strings.Format(objAlteration.DeliveryDate, "dd/MMM/yyyy hh:mm:ss tt")), "',N'"), objAlteration.CustomerName), "',N'"), objAlteration.CustomerAddress), "',N'"), objAlteration.CustomerContactNo), "','"), Conversions.ToString(objAlteration.TotalAmount)), "','"), Conversions.ToString(objAlteration.AdvanceReceived)), "',N'"), objAlteration.RefType), "',N'"), objAlteration.Status), "','"), Conversions.ToString(objAlteration.EmployeeID)), "',N'"), objAlteration.Comments), "','"), objAlteration.PaymentModeforAdvance), "',"), Interaction.IIf(objAlteration.CreditCardIDForAdvance < 0, "NULL", objAlteration.CreditCardIDForAdvance)), ", "), "'"), Strings.Format(objAlteration.DispToHoDate, "dd/MMM/yyyy hh:mm:ss tt")), "','"), Strings.Format(objAlteration.RecvAtHoDate, "dd/MMM/yyyy hh:mm:ss tt")), "','"), Strings.Format(objAlteration.SendToShopDate, "dd/MMM/yyyy hh:mm:ss tt")), "','"), Strings.Format(objAlteration.RecvAtShopFromHoDate, "dd/MMM/yyyy hh:mm:ss tt")), "',"), Interaction.IIf(DateTime.Compare(objAlteration.TryDate, DateAndTime.Now.Date.AddYears(-200)) < 0, "NULL", "'" + Strings.Format(objAlteration.TryDate, "dd/MMM/yyyy hh:mm:ss tt") + "'")), ", "), Convert.ToByte(!flag2)), ","), Convert.ToByte(objAlteration.BlnIsLayWayOrder)), "  ) "));
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			objAlteration.ActivityLog.SQLType = "INSERT";
			objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			foreach (CustomerAlterationDtlItems listofAlteration in objAlteration.ListofAlterations)
			{
				if (!flag)
				{
					text = "INSERT INTO tblShopOrderDetail  (shop_id, order_altration_id, item_name, qty, unit_price,garment,unit_disc_amt)   VALUES     ('" + Conversions.ToString(listofAlteration.ShopID) + "','" + Conversions.ToString(num) + "','" + listofAlteration.ItemName + "','" + Conversions.ToString(listofAlteration.Qty) + "'," + Conversions.ToString(listofAlteration.UnitPrice) + "," + listofAlteration.Garment + "," + Conversions.ToString(listofAlteration.UnitDiscAmt) + ") select ident_current('tblShopOrderDetail')";
					int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
				}
				else
				{
					int maxID = new DALReports().GetMaxID("tblShopOrderDetail", "order_altration_detail_id", listofAlteration.ShopID, sqlTransaction);
					text = "INSERT INTO tblShopOrderDetail  (order_altration_detail_id , shop_id, order_altration_id, item_name, qty, unit_price,garment,unit_disc_amt)   VALUES     (" + Conversions.ToString(maxID) + " ,  '" + Conversions.ToString(listofAlteration.ShopID) + "','" + Conversions.ToString(num) + "','" + listofAlteration.ItemName + "','" + Conversions.ToString(listofAlteration.Qty) + "'," + Conversions.ToString(listofAlteration.UnitPrice) + "," + listofAlteration.Garment + "," + Conversions.ToString(listofAlteration.UnitDiscAmt) + ")";
					string commandText2 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				listofAlteration.ActivityLog.SQLType = "INSERT";
				listofAlteration.ActivityLog.TableName = "tblShopOrderDetail";
				listofAlteration.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(listofAlteration.ActivityLog, sqlTransaction);
			}
			DataTable customDetails = new CustomerAlterationDAL().GetCustomDetails();
			if (customDetails.Rows.Count > 0)
			{
				foreach (CustomOrderDetailsDtItems listoforder in objAlteration.Listoforders)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(listoforder.Text, "", TextCompare: true) != 0)
					{
						text = "Insert into tblCustomFieldsDetail (Shop_ID, Order_ID, CustomFieldID, FieldData)  VALUES (" + Conversions.ToString(listoforder.ShopID) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(listoforder.CustomFieldID) + ", '" + listoforder.Text.Replace("'", "''") + "')";
						string commandText3 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
						listoforder.ActivityLog.SQLType = "INSERT";
						listoforder.ActivityLog.TableName = "tblCustomFieldsDetail";
						listoforder.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(listoforder.ActivityLog, sqlTransaction);
					}
				}
			}
			objAlteration.ActivityLog.FormAction = "Save";
			objAlteration.ActivityLog.LogRef = Conversions.ToString(num);
			objAlteration.ActivityLog.RefType = "Order Alteration ID";
			UtilityDAL.BuildActivityLog(objAlteration.ActivityLog, sqlTransaction);
			objAlteration.OrderAltrationID = num;
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			sqlTransaction.Rollback();
			throw ex6;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool UpdateOnClosing(CustomerAlteration objAlteration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblShopOrderAlteration  SET  comments = N'" + objAlteration.Comments + "' WHERE shop_id = " + Conversions.ToString(objAlteration.ShopID) + " AND order_altration_id =  " + Conversions.ToString(objAlteration.OrderAltrationID) + "";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objAlteration.ActivityLog.SQLType = "UPDATE";
			objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			DataTable existingCustomDetail = GetExistingCustomDetail(objAlteration.ShopID, objAlteration.OrderAltrationID);
			foreach (CustomOrderDetailsDtItems listoforder in objAlteration.Listoforders)
			{
				DataRow[] array = existingCustomDetail.Select("Shop_ID=" + Conversions.ToString(objAlteration.ShopID) + " and Order_ID=" + Conversions.ToString(objAlteration.OrderAltrationID) + " And  CustomFieldId = " + Conversions.ToString(listoforder.CustomFieldID) + " ");
				if (array.Length > 0)
				{
					text = "UPDATE tblCustomFieldsDetail   SET  FieldData ='" + listoforder.Text.Replace("'", "''") + "' WHERE Order_ID = " + Conversions.ToString(objAlteration.OrderAltrationID) + " AND CustomFieldID =  " + Conversions.ToString(listoforder.CustomFieldID) + " AND Shop_ID =  " + Conversions.ToString(listoforder.ShopID) + " ";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					listoforder.ActivityLog.SQLType = "UPDATE";
					listoforder.ActivityLog.TableName = "tblCustomFieldsDetail";
					listoforder.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(listoforder.ActivityLog, sqlTransaction);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(listoforder.Text, "", TextCompare: true) == 0)
					{
						text = "Delete From tblCustomFieldsDetail WHERE Order_ID = " + Conversions.ToString(objAlteration.OrderAltrationID) + " AND CustomFieldID =  " + Conversions.ToString(listoforder.CustomFieldID) + " AND Shop_ID =  " + Conversions.ToString(listoforder.ShopID) + " ";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						listoforder.ActivityLog.SQLType = "Delete";
						listoforder.ActivityLog.TableName = "tblCustomFieldsDetail";
						listoforder.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(listoforder.ActivityLog, sqlTransaction);
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(listoforder.Text, "", TextCompare: true) != 0)
				{
					text = "Insert into tblCustomFieldsDetail (Shop_ID, Order_ID, CustomFieldID, FieldData)  VALUES (" + Conversions.ToString(listoforder.ShopID) + ", " + Conversions.ToString(objAlteration.OrderAltrationID) + ", " + Conversions.ToString(listoforder.CustomFieldID) + ", '" + listoforder.Text.Replace("'", "''") + "')";
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					listoforder.ActivityLog.SQLType = "INSERT";
					listoforder.ActivityLog.TableName = "tblCustomFieldsDetail";
					listoforder.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(listoforder.ActivityLog, sqlTransaction);
				}
			}
			sqlTransaction.Commit();
			return true;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Update(CustomerAlteration objAlteration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblShopOrderAlteration  SET  order_no = " + Conversions.ToString(objAlteration.OrderNo), ", "), " order_date ='"), Strings.Format(objAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), " delivery_date ='"), Strings.Format(objAlteration.DeliveryDate, "dd/MMM/yyyy hh:mm:ss tt")), "', "), " try_date ="), Interaction.IIf(DateTime.Compare(objAlteration.TryDate, DateAndTime.Now.Date.AddYears(-200)) < 0, "NULL", " '" + Strings.Format(objAlteration.TryDate, "dd/MMM/yyyy hh:mm:ss tt") + "'")), ", "), " customer_name =N'"), objAlteration.CustomerName), "', "), " customer_address =N'"), objAlteration.CustomerAddress), "', "), " customer_contact_no =N'"), objAlteration.CustomerContactNo), "', "), " total_amount ="), objAlteration.TotalAmount), ", "), " advance_received ="), objAlteration.AdvanceReceived), ", "), " ref_type = N'"), objAlteration.RefType), "', "), " employee_id ="), objAlteration.EmployeeID), " , "), " comments = N'"), objAlteration.Comments), "',"), " PaymentMode_forAdvance = '"), objAlteration.PaymentModeforAdvance), "', "), " Credit_Card_id_forAdvance = "), Interaction.IIf(objAlteration.CreditCardIDForAdvance < 0, "NULL", objAlteration.CreditCardIDForAdvance)), " "), " WHERE shop_id = "), objAlteration.ShopID), " AND order_altration_id =  "), objAlteration.OrderAltrationID), ""));
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
				objAlteration.ActivityLog.SQLType = "UPDATE";
				objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
				objAlteration.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
				if (objAlteration.ListOfDeletedIDs.Length > 0)
				{
					string[] array = Strings.Split(objAlteration.ListOfDeletedIDs, ",", -1, CompareMethod.Text);
					int num = array.Length - 1;
					int num2 = 1;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						text = "Delete from tblShopOrderDetail  WHERE shop_id = '" + Conversions.ToString(objAlteration.ShopID) + "' AND  order_altration_detail_id=" + array[num2] + " and Order_Altration_id=" + Conversions.ToString(objAlteration.OrderAltrationID) + "";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						objAlteration.ActivityLog.SQLType = "DELETE";
						objAlteration.ActivityLog.TableName = "tblShopOrderDetail";
						objAlteration.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
						num2++;
					}
				}
				foreach (CustomerAlterationDtlItems listofAlteration in objAlteration.ListofAlterations)
				{
					if (listofAlteration.OrderAltrationDtlID > 0)
					{
						text = "UPDATE tblShopOrderDetail  SET  item_name ='" + listofAlteration.ItemName + "' ,  qty = '" + Conversions.ToString(listofAlteration.Qty) + "' ,  unit_price = '" + Conversions.ToString(listofAlteration.UnitPrice) + "' ,  garment= '" + listofAlteration.Garment + "' ,  unit_disc_amt= '" + Conversions.ToString(listofAlteration.UnitDiscAmt) + "'  WHERE shop_id = '" + Conversions.ToString(listofAlteration.ShopID) + "' AND order_altration_detail_id =  '" + Conversions.ToString(listofAlteration.OrderAltrationDtlID) + "' and Order_Altration_id=" + Conversions.ToString(objAlteration.OrderAltrationID) + "";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						listofAlteration.ActivityLog.SQLType = "UPDATE";
						listofAlteration.ActivityLog.TableName = "tblShopOrderDetail";
						listofAlteration.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(listofAlteration.ActivityLog, sqlTransaction);
						continue;
					}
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
						text = "INSERT INTO tblShopOrderDetail  (shop_id, order_altration_id, item_name, qty, unit_price,garment,unit_disc_amt)   VALUES (" + Conversions.ToString(listofAlteration.ShopID) + "," + Conversions.ToString(objAlteration.OrderAltrationID) + ",'" + listofAlteration.ItemName + "'," + Conversions.ToString(listofAlteration.Qty) + "," + Conversions.ToString(listofAlteration.UnitPrice) + "," + listofAlteration.Garment + "," + Conversions.ToString(listofAlteration.UnitDiscAmt) + ") select Ident_Current('tblShopOrderDetail')";
						int num5 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
					}
					else
					{
						int maxID = new DALReports().GetMaxID("tblShopOrderDetail", "order_altration_detail_id", objAlteration.ShopID, sqlTransaction);
						text = "INSERT INTO tblShopOrderDetail  (order_altration_detail_id , shop_id, order_altration_id, item_name, qty, unit_price,garment,unit_disc_amt)   VALUES (" + Conversions.ToString(maxID) + " ,  " + Conversions.ToString(listofAlteration.ShopID) + "," + Conversions.ToString(objAlteration.OrderAltrationID) + ",'" + listofAlteration.ItemName + "'," + Conversions.ToString(listofAlteration.Qty) + "," + Conversions.ToString(listofAlteration.UnitPrice) + "," + listofAlteration.Garment + "," + Conversions.ToString(listofAlteration.UnitDiscAmt) + ")";
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					}
					listofAlteration.ActivityLog.SQLType = "INSERT";
					listofAlteration.ActivityLog.TableName = "tblShopOrderDetail";
					listofAlteration.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(listofAlteration.ActivityLog, sqlTransaction);
				}
				DataTable existingCustomDetail = GetExistingCustomDetail(objAlteration.ShopID, objAlteration.OrderAltrationID);
				foreach (CustomOrderDetailsDtItems listoforder in objAlteration.Listoforders)
				{
					DataRow[] array2 = existingCustomDetail.Select("Shop_ID=" + Conversions.ToString(objAlteration.ShopID) + " and Order_ID=" + Conversions.ToString(objAlteration.OrderAltrationID) + " And  CustomFieldId = " + Conversions.ToString(listoforder.CustomFieldID) + " ");
					if (array2.Length > 0)
					{
						text = "UPDATE tblCustomFieldsDetail   SET  FieldData ='" + listoforder.Text.Replace("'", "''") + "' WHERE Order_ID = " + Conversions.ToString(objAlteration.OrderAltrationID) + " AND CustomFieldID =  " + Conversions.ToString(listoforder.CustomFieldID) + " AND Shop_ID =  " + Conversions.ToString(listoforder.ShopID) + " ";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						listoforder.ActivityLog.SQLType = "UPDATE";
						listoforder.ActivityLog.TableName = "tblCustomFieldsDetail";
						listoforder.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(listoforder.ActivityLog, sqlTransaction);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(listoforder.Text, "", TextCompare: true) == 0)
						{
							text = "Delete From tblCustomFieldsDetail WHERE Order_ID = " + Conversions.ToString(objAlteration.OrderAltrationID) + " AND CustomFieldID =  " + Conversions.ToString(listoforder.CustomFieldID) + " AND Shop_ID =  " + Conversions.ToString(listoforder.ShopID) + " ";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(listoforder.Text, "", TextCompare: true) != 0)
					{
						text = "Insert into tblCustomFieldsDetail (Shop_ID, Order_ID, CustomFieldID, FieldData)  VALUES (" + Conversions.ToString(listoforder.ShopID) + ", " + Conversions.ToString(objAlteration.OrderAltrationID) + ", " + Conversions.ToString(listoforder.CustomFieldID) + ", '" + listoforder.Text.Replace("'", "''") + "')";
						string commandText2 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						listoforder.ActivityLog.SQLType = "INSERT";
						listoforder.ActivityLog.TableName = "tblCustomFieldsDetail";
						listoforder.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(listoforder.ActivityLog, sqlTransaction);
					}
				}
				objAlteration.ActivityLog.FormAction = "UPDATE";
				objAlteration.ActivityLog.LogRef = Conversions.ToString(objAlteration.OrderAltrationID);
				objAlteration.ActivityLog.RefType = "Order Alteration ID";
				UtilityDAL.BuildActivityLog(objAlteration.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				return true;
			}
			catch (SqlException ex3)
			{
				ProjectData.SetProjectError(ex3);
				SqlException ex4 = ex3;
				sqlTransaction.Rollback();
				throw ex4;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				sqlTransaction.Rollback();
				throw ex6;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public bool Delete(CustomerAlteration objAlteration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete From tblShopOrderDetail   WHERE shop_id = '" + Conversions.ToString(objAlteration.ShopID) + "' AND order_altration_id =  '" + Conversions.ToString(objAlteration.OrderAltrationID) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objAlteration.ActivityLog.SQLType = "DELETE";
			objAlteration.ActivityLog.TableName = "tblShopOrderDetail";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			text = "Delete From tblCustomFieldsDetail   WHERE shop_id = '" + Conversions.ToString(objAlteration.ShopID) + "' AND Order_ID =  '" + Conversions.ToString(objAlteration.OrderAltrationID) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objAlteration.ActivityLog.SQLType = "DELETE";
			objAlteration.ActivityLog.TableName = "tblCustomFieldsDetail";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			text = "Delete From tblShopOrderAlteration   WHERE shop_id = '" + Conversions.ToString(objAlteration.ShopID) + "' AND order_altration_id =  '" + Conversions.ToString(objAlteration.OrderAltrationID) + "'";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objAlteration.ActivityLog.SQLType = "DELETE";
			objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			objAlteration.ActivityLog.FormAction = "Delete";
			objAlteration.ActivityLog.LogRef = Conversions.ToString(objAlteration.OrderAltrationID);
			objAlteration.ActivityLog.RefType = "Order Alteration ID";
			UtilityDAL.BuildActivityLog(objAlteration.ActivityLog, sqlTransaction);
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

	public bool UpdateBalance(CustomerAlteration objAlteration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblShopOrderAlteration Set  PaymentMode_forBalance ='" + objAlteration.PaymentModeForBalance + "', Credit_Card_id_forBalance =" + Conversions.ToString(objAlteration.CreditCardIDforBalance) + ", balance_amount =  ISNULL(balance_amount,0) + (" + Conversions.ToString(objAlteration.BalanceAmount) + ") WHERE order_altration_id = " + Conversions.ToString(objAlteration.OrderAltrationID) + " AND shop_id = " + Conversions.ToString(objAlteration.ShopID) + " ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objAlteration.ActivityLog.SQLType = "UPDATE";
			objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			objAlteration.ActivityLog.FormAction = "UPDATE";
			objAlteration.ActivityLog.LogRef = Conversions.ToString(objAlteration.OrderAltrationID);
			objAlteration.ActivityLog.RefType = "Order Alteration ID";
			UtilityDAL.BuildActivityLog(objAlteration.ActivityLog, sqlTransaction);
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

	public bool CloseOrder(CustomerAlteration objAlteration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblShopOrderAlteration Set  Status ='" + objAlteration.Status + "' , clear_at_shop_date =Convert(datetime,'" + Strings.Format(objAlteration.ClearAtShopDate, "dd-MMM-yyyy hh:m tt") + "',108), clear_at_shop_comments=N'" + objAlteration.ClearAtShopComments + "'  WHERE order_altration_id = '" + Conversions.ToString(objAlteration.OrderAltrationID) + "' AND shop_id = " + Conversions.ToString(objAlteration.ShopID) + " ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objAlteration.ActivityLog.SQLType = "UPDATE";
			objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			objAlteration.ActivityLog.FormAction = "UPDATE";
			objAlteration.ActivityLog.LogRef = Conversions.ToString(objAlteration.OrderAltrationID);
			objAlteration.ActivityLog.RefType = "Order Alteration ID";
			UtilityDAL.BuildActivityLog(objAlteration.ActivityLog, sqlTransaction);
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

	public bool CloseOrder(CustomerAlteration objAlteration, bool DeliverStatus)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblShopOrderAlteration Set  Status ='" + objAlteration.Status + "' , clear_at_shop_date =Convert(datetime,'" + Strings.Format(objAlteration.ClearAtShopDate, "dd-MMM-yyyy hh:m tt") + "',108), clear_at_shop_comments=N'" + objAlteration.ClearAtShopComments + "'  WHERE order_altration_id = '" + Conversions.ToString(objAlteration.OrderAltrationID) + "' AND shop_id = " + Conversions.ToString(objAlteration.ShopID) + " ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objAlteration.ActivityLog.SQLType = "UPDATE";
			objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			UpdateDeliveryStatus(DeliverStatus, objAlteration.OrderAltrationID, objAlteration.ShopID, sqlTransaction);
			objAlteration.ActivityLog.FormAction = "UPDATE";
			objAlteration.ActivityLog.LogRef = Conversions.ToString(objAlteration.OrderAltrationID);
			objAlteration.ActivityLog.RefType = "Order Alteration ID";
			UtilityDAL.BuildActivityLog(objAlteration.ActivityLog, sqlTransaction);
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

	public bool TimeBarred(CustomerAlteration objAlteration)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblShopOrderAlteration Set  Status ='" + objAlteration.Status + "', time_barred_date =Convert(datetime,'" + Strings.Format(objAlteration.TimeBarredDate, "dd-MMM-yyyy hh:m tt") + "',108), time_barred_comments =N'" + objAlteration.TimeBarredComments + "'  WHERE order_altration_id = '" + Conversions.ToString(objAlteration.OrderAltrationID) + "' AND shop_id = " + Conversions.ToString(objAlteration.ShopID) + " ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			objAlteration.ActivityLog.SQLType = "UPDATE";
			objAlteration.ActivityLog.TableName = "tblShopOrderAlteration";
			objAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objAlteration.ActivityLog, sqlTransaction);
			objAlteration.ActivityLog.FormAction = "UPDATE";
			UtilityDAL.BuildActivityLog(objAlteration.ActivityLog, sqlTransaction);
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

	private bool funcSaveMemberAccountInfo(ref CustomerAlteration ObjAlteration, int AlterationID, SqlTransaction Trans, string ACTION, string strTransactionEntity = "")
	{
		bool flag = false;
		string empty = string.Empty;
		CommonDAL commonDAL = new CommonDAL();
		string text = "Customer Order";
		try
		{
			text = "Customer " + ObjAlteration.RefType;
			empty = "Advance received for customer " + ObjAlteration.RefType + ",Ref No:" + Conversions.ToString(ObjAlteration.RefNo);
			double num = default(double);
			string commandText;
			if (ObjAlteration.CreditCardIDForAdvance >= 0)
			{
				commandText = "SELECT ISNULL(sc.credit_card_commission,0) as credit_card_commission FROM tblDefCreditCards cc, tblDefShopCreditCards sc  WHERE cc.credit_card_id = sc.credit_card_id AND    sc.credit_card_id = '" + Conversions.ToString(ObjAlteration.CreditCardIDForAdvance) + "' AND sc.shop_id = '" + Conversions.ToString(ObjAlteration.ShopID) + "'";
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["credit_card_commission"]));
						num = Conversion.Val(ObjAlteration.AdvanceReceived) * (num / 100.0);
					}
				}
				else
				{
					num = 0.0;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.SAVE.ToString(), TextCompare: true) == 0)
			{
				DateTime orderDate = ObjAlteration.OrderDate;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.UPDATE.ToString(), TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.DELETE.ToString(), TextCompare: true) == 0))
			{
				DateTime orderDate = ObjAlteration.DBDateForUpdate;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.UPDATE.ToString(), TextCompare: true) == 0)
			{
				if (ObjAlteration.CreditCardIDForAdvance < 0)
				{
					MaintainShopAccountBalanceForCustomerOrders(ObjAlteration, Trans, ObjAlteration.ShopID, "Customer Order", ObjAlteration.AdvanceReceived, AlterationID, IsCustomerOrderDeleting: false, 0L, IsAcRecordDeleting: false, new DateTime(579700800000000000L));
				}
				else if (ObjAlteration.CreditCardIDForAdvance >= 0)
				{
					MaintainShopAccountBalanceForCustomerOrders(ObjAlteration, Trans, ObjAlteration.ShopID, "Credit Card", ObjAlteration.AdvanceReceived, AlterationID, IsCustomerOrderDeleting: false, 0L, IsAcRecordDeleting: false, new DateTime(579700800000000000L));
				}
				goto IL_030e;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.DELETE.ToString(), TextCompare: true) != 0)
			{
				goto IL_030e;
			}
			if (ObjAlteration.CreditCardIDForAdvance < 0)
			{
				MaintainShopAccountBalanceForCustomerOrders(ObjAlteration, Trans, ObjAlteration.ShopID, "Customer Order", ObjAlteration.AdvanceReceived, AlterationID, IsCustomerOrderDeleting: true, 0L, IsAcRecordDeleting: true, ObjAlteration.OrderDate);
				return true;
			}
			if (ObjAlteration.CreditCardIDForAdvance >= 0)
			{
				MaintainShopAccountBalanceForCustomerOrders(ObjAlteration, Trans, ObjAlteration.ShopID, "Credit Card", ObjAlteration.AdvanceReceived, AlterationID, IsCustomerOrderDeleting: true, 0L, IsAcRecordDeleting: true, ObjAlteration.OrderDate);
				return true;
			}
			goto end_IL_0019;
			IL_030e:
			commandText = "select account_id, field_name  from tblDefAccountHeads  where field_name in ('Credit Card','Customer Order')";
			long num2 = default(long);
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					while (sqlDataReader2.Read())
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTransactionEntity, Convert.ToString(RuntimeHelpers.GetObjectValue(sqlDataReader2["field_name"])), TextCompare: true) == 0)
						{
							num2 = checked((long)Math.Round(Convert.ToSingle(RuntimeHelpers.GetObjectValue(sqlDataReader2["Account_id"]))));
						}
					}
				}
			}
			if (ObjAlteration.CreditCardIDForAdvance < 0)
			{
				flag = true;
			}
			else
			{
				flag = false;
			}
			commandText = "select customer_order_id from tblAccountTransactions  where customer_order_id ='" + Conversions.ToString(AlterationID) + "' and shop_id ='" + Conversions.ToString(ObjAlteration.ShopID) + "'";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if ((sqlDataReader3.HasRows && !ObjAlteration.BlnUpdatingBalance) ? true : false)
				{
					if (ObjAlteration.CreditCardIDForAdvance < 0)
					{
						commandText = "update tblAccountTransactions set  shop_id = '" + Conversions.ToString(ObjAlteration.ShopID) + "' , account_id='" + Conversions.ToString(num2) + "' ,  transaction_date='" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  transaction_time='" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  credit_for = '" + text + "',  amount= '" + Conversions.ToString(ObjAlteration.AdvanceReceived) + "',  comments = '" + empty + "'  where customer_order_id='" + Conversions.ToString(ObjAlteration.OrderAltrationID) + "'  and POS_Code ='" + ObjAlteration.POSCode + "' and shop_id = '" + Conversions.ToString(ObjAlteration.ShopID) + "' ";
						SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null);
						ObjAlteration.ActivityLog.SQLType = "UPDATE";
						ObjAlteration.ActivityLog.TableName = "tblAccountTransactions";
						ObjAlteration.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(ObjAlteration.ActivityLog, Trans);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.SAVE.ToString(), TextCompare: true) == 0)
						{
							MaintainShopAccountBalanceForCustomerOrders(ObjAlteration, Trans, ObjAlteration.ShopID, "Customer Order", ObjAlteration.AdvanceReceived, ObjAlteration.OrderAltrationID, IsCustomerOrderDeleting: false, 0L, IsAcRecordDeleting: false, ObjAlteration.OrderDate);
						}
					}
					else if (ObjAlteration.CreditCardIDForAdvance >= 0)
					{
						commandText = "update tblAccountTransactions set  shop_id = '" + Conversions.ToString(ObjAlteration.ShopID) + "' , account_id= '" + Conversions.ToString(num2) + "', transaction_date='" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  transaction_time='" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "',  comments = '" + empty + "',  amount= '" + Conversions.ToString(ObjAlteration.AdvanceReceived) + "',  credit_for = '" + text + "',  cc_commission = '" + Conversions.ToString(Math.Round(num)) + "'  where Customer_Order_id='" + Conversions.ToString(ObjAlteration.OrderAltrationID) + "'  and POS_Code ='" + ObjAlteration.POSCode + "' shop_id = '" + Conversions.ToString(ObjAlteration.ShopID) + "' ";
						SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null);
						ObjAlteration.ActivityLog.SQLType = "UPDATE";
						ObjAlteration.ActivityLog.TableName = "tblAccountTransactions";
						ObjAlteration.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(ObjAlteration.ActivityLog, Trans);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.SAVE.ToString(), TextCompare: true) == 0)
						{
							MaintainShopAccountBalanceForCustomerOrders(ObjAlteration, Trans, ObjAlteration.ShopID, "Credit Card", ObjAlteration.AdvanceReceived, 0L, IsCustomerOrderDeleting: false, 0L, IsAcRecordDeleting: false, ObjAlteration.OrderDate);
						}
					}
					goto IL_0f9a;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.DELETE.ToString(), TextCompare: true) != 0)
				{
					bool flag2 = false;
					try
					{
						flag2 = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					if (ObjAlteration.CreditCardIDForAdvance < 0)
					{
						if (!flag2)
						{
							commandText = "insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, customer_order_id, Comments, transaction_time,credit_for,transaction_entity,entity_id,POS_Code) values ('" + Conversions.ToString(ObjAlteration.ShopID) + "','" + Conversions.ToString(num2) + "','" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "','" + Conversions.ToString(ObjAlteration.AdvanceReceived) + "','" + Conversions.ToString(AlterationID) + "','" + empty + "','" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "','" + text + "','" + text + "'," + Conversions.ToString(AlterationID) + ",'" + ObjAlteration.POSCode + "') select ident_current('tblAccountTransactions')";
							int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null)));
						}
						else
						{
							int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", ObjAlteration.ShopID, Trans);
							commandText = "insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, customer_order_id, Comments, transaction_time,credit_for,transaction_entity,entity_id,POS_Code) values (" + Conversions.ToString(maxID) + " ,  '" + Conversions.ToString(ObjAlteration.ShopID) + "','" + Conversions.ToString(num2) + "','" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "','" + Conversions.ToString(ObjAlteration.AdvanceReceived) + "','" + Conversions.ToString(AlterationID) + "','" + empty + "','" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "','" + text + "','" + text + "'," + Conversions.ToString(AlterationID) + ",'" + ObjAlteration.POSCode + "')";
							string commandText2 = commandText;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText2, null, ref RecrodAffected);
						}
						ObjAlteration.ActivityLog.SQLType = "INSERT";
						ObjAlteration.ActivityLog.TableName = "tblAccountTransactions";
						ObjAlteration.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(ObjAlteration.ActivityLog, Trans);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.SAVE.ToString(), TextCompare: true) == 0)
						{
							MaintainShopAccountBalanceForCustomerOrders(ObjAlteration, Trans, ObjAlteration.ShopID, "Customer Order", ObjAlteration.AdvanceReceived, 0L, IsCustomerOrderDeleting: false, 0L, IsAcRecordDeleting: false, ObjAlteration.OrderDate);
						}
					}
					else if (ObjAlteration.CreditCardIDForAdvance >= 0)
					{
						if (!flag2)
						{
							commandText = "insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, customer_order_id, Comments, cc_commission, credit_for, transaction_time,transaction_entity,entity_id,POS_Code) values ('" + Conversions.ToString(ObjAlteration.ShopID) + "','" + Conversions.ToString(num2) + "','" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "','" + Conversions.ToString(ObjAlteration.AdvanceReceived) + "','" + Conversions.ToString(AlterationID) + "','" + empty + "','" + Conversions.ToString(num) + "','" + text + "','" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "','" + text + "'," + Conversions.ToString(AlterationID) + ",'" + ObjAlteration.POSCode + "') select ident_current('tblAccountTransactions')";
							int num4 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null)));
						}
						else
						{
							int maxID = new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", ObjAlteration.ShopID, Trans);
							commandText = "insert into tblAccountTransactions (account_record_id , shop_id, account_id, transaction_date, amount, customer_order_id, Comments, cc_commission, credit_for, transaction_time,transaction_entity,entity_id,POS_Code) values (" + Conversions.ToString(maxID) + " , '" + Conversions.ToString(ObjAlteration.ShopID) + "','" + Conversions.ToString(num2) + "','" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "','" + Conversions.ToString(ObjAlteration.AdvanceReceived) + "','" + Conversions.ToString(AlterationID) + "','" + empty + "','" + Conversions.ToString(num) + "','" + text + "','" + Strings.Format(ObjAlteration.OrderDate, "dd/MMM/yyyy hh:mm:ss tt") + "','" + text + "'," + Conversions.ToString(AlterationID) + ",'" + ObjAlteration.POSCode + "')";
							string commandText3 = commandText;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText3, null, ref RecrodAffected);
						}
						ObjAlteration.ActivityLog.SQLType = "INSERT";
						ObjAlteration.ActivityLog.TableName = "tblAccountTransactions";
						ObjAlteration.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(ObjAlteration.ActivityLog, Trans);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ACTION, EnumACTION.SAVE.ToString(), TextCompare: true) == 0)
						{
							MaintainShopAccountBalanceForCustomerOrders(ObjAlteration, Trans, ObjAlteration.ShopID, "Credit Card", ObjAlteration.AdvanceReceived, 0L, IsCustomerOrderDeleting: false, 0L, IsAcRecordDeleting: false, ObjAlteration.OrderDate);
						}
					}
					goto IL_0f9a;
				}
			}
			goto end_IL_0019;
			IL_0f9a:
			return true;
			end_IL_0019:;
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

	public void MaintainShopAccountBalanceForCustomerOrders(CustomerAlteration ObjAlteration, SqlTransaction Trans, float ShopID, string ChargeToAccount, double Transaction_Amount, [Optional][DefaultParameterValue(0L)] long CustomerOrderID, [Optional][DefaultParameterValue(false)] bool IsCustomerOrderDeleting, [Optional][DefaultParameterValue(0L)] long AcRecordID, [Optional][DefaultParameterValue(false)] bool IsAcRecordDeleting, [Optional][DateTimeConstant(579700800000000000L)] DateTime Transaction_date)
	{
		bool flag = false;
		try
		{
			string commandText;
			if ((CustomerOrderID > 0) | (AcRecordID > 0))
			{
				int num = default(int);
				double num2 = default(double);
				if (CustomerOrderID > 0)
				{
					commandText = "select account_record_id ,Account_id , amount   from tblAccountTransactions  where shop_id ='" + Conversions.ToString(ShopID) + "' and customer_order_id ='" + Conversions.ToString(CustomerOrderID) + "'";
					using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					if (sqlDataReader.HasRows)
					{
						flag = true;
						while (sqlDataReader.Read())
						{
							num = Conversions.ToInteger(sqlDataReader["account_record_id"]);
							num2 = Conversions.ToDouble(sqlDataReader["amount"]);
						}
					}
				}
				else if (AcRecordID > 0)
				{
					commandText = "select account_record_id ,Account_id , amount   from tblAccountTransactions  where shop_id ='" + Conversions.ToString(ShopID) + "' and account_record_id ='" + Conversions.ToString(AcRecordID) + "'";
					using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					if (sqlDataReader2.HasRows)
					{
						flag = true;
						while (sqlDataReader2.Read())
						{
							num = Conversions.ToInteger(sqlDataReader2["account_record_id"]);
							num2 = Conversions.ToDouble(sqlDataReader2["amount"]);
						}
					}
				}
				if (flag)
				{
					commandText = "Update tblAccountShopBAB set   Accumulative_balance = Accumulative_balance - " + Conversions.ToString(Conversion.Val(num2)) + "  where shop_id ='" + Conversions.ToString(ShopID) + "' and Account_id ='" + Conversions.ToString(num) + "'";
					SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null);
					ObjAlteration.ActivityLog.SQLType = "UPDATE";
					ObjAlteration.ActivityLog.TableName = "tblAccountShopBAB";
					ObjAlteration.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(ObjAlteration.ActivityLog, Trans);
					if (IsCustomerOrderDeleting)
					{
						DeleteTransaction(ObjAlteration, Trans, AcRecordID, ShopID, Transaction_date);
						return;
					}
					if (IsAcRecordDeleting)
					{
						DeleteTransaction(ObjAlteration, Trans, AcRecordID, ShopID, Transaction_date);
						return;
					}
				}
			}
			commandText = "Update tblAccountShopBAB set   Accumulative_balance = Accumulative_balance + " + Conversions.ToString(Conversion.Val(Transaction_Amount)) + "  where shop_id ='" + Conversions.ToString(ShopID) + "' and Account_id ='" + Conversions.ToString(GetAccountID(ChargeToAccount)) + "'";
			SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null);
			ObjAlteration.ActivityLog.SQLType = "UPDATE";
			ObjAlteration.ActivityLog.TableName = "tblAccountShopBAB";
			ObjAlteration.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(ObjAlteration.ActivityLog, Trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private long GetAccountID(string Ac_Name)
	{
		long result = default(long);
		try
		{
			string commandText = "select account_id from tblDefAccountHeads where field_name ='" + Ac_Name + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					result = Conversions.ToLong(sqlDataReader["account_id"]);
				}
			}
			else
			{
				result = 0L;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return result;
	}

	private bool DeleteTransaction(CustomerAlteration ObjAlteration, SqlTransaction Trans, long AcRecordID, float ShopID, [Optional][DateTimeConstant(579069216000000000L)] DateTime Transaction_date)
	{
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift_Type");
			DateTime dateTime = checked((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) != 0) ? Conversions.ToDate(GetLastClosingDate((int)Math.Round(ShopID), DateAndTime.Now.Date, IsSourceDate: false)) : funGetLastClosingDate((int)Math.Round(ShopID), DateAndTime.Now.Date, IsSourceDate: false));
			if (Information.IsDate(dateTime) && DateTime.Compare(dateTime, Transaction_date) >= 0)
			{
				bool flag = false;
				throw new Exception("Action Failed. Transaction date is less than from last closing date.");
			}
			string text = "delete from tblAccountTransactions where Account_record_id ='" + Conversions.ToString(AcRecordID) + "' and  Shop_id ='" + Conversions.ToString(ShopID) + "'";
			SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null);
			ObjAlteration.ActivityLog.SQLType = "DELETE";
			ObjAlteration.ActivityLog.TableName = "tblAccountTransactions";
			ObjAlteration.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjAlteration.ActivityLog, Trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetExistingCustomDetail(int ShopID, int OrderID)
	{
		try
		{
			string strSql = "Select * From tblCustomFieldsDetail Where Shop_ID =" + Conversions.ToString(ShopID) + " AND Order_ID =" + Conversions.ToString(OrderID);
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DateTime funGetLastClosingDate(int ShopID, DateTime SourceDate, bool IsSourceDate)
	{
		DateTime result = default(DateTime);
		try
		{
			string style = "dd-mmm-yyyy H:MM:SS AMPM";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: ((!IsSourceDate || !Information.IsDate(SourceDate)) && 0 == 0) ? (" select max(transaction_time) as Closing_Date from tblDefShopOpenBalance  where shop_id = '" + Conversions.ToString(ShopID) + "' and  closing_balance is not null  GROUP BY shop_id") : ("select transaction_time as closing_date from tblDefShopOpenBalance  where transaction_time <'" + Conversions.ToString(SourceDate) + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "' Order by transaction_time desc"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					result = Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"])), Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM"), RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"])));
				}
			}
			else
			{
				result = Conversions.ToDate(Strings.Format(Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM"), style));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return result;
	}

	public object GetLastClosingDate(int ShopID, DateTime SourceDate, bool IsSourceDate)
	{
		object result = default(object);
		try
		{
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: ((!IsSourceDate || !Information.IsDate(SourceDate)) && 0 == 0) ? (" select max(dated) as Closing_Date from tblDefShopOpenBalance  where shop_id = '" + Conversions.ToString(ShopID) + "' and  closing_balance is not null  GROUP BY shop_id") : ("select dated as closing_date from tblDefShopOpenBalance  where dated <='" + Conversions.ToString(SourceDate.AddDays(-1.0)) + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "' Order by dated desc"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					result = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"])), Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM"), RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"])));
				}
			}
			else
			{
				result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return result;
	}

	public bool IsBalanceActPerformed(int ShopID, int OrderAlterationID)
	{
		double num = 0.0;
		try
		{
			string commandText = " select Isnull(Sum(balance_amount),0) as Balance from tblShopOrderAlteration where order_altration_id=" + Conversions.ToString(OrderAlterationID) + " and shop_id= " + Conversions.ToString(ShopID) + " ";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						num = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["Balance"]));
					}
				}
				else
				{
					num = 0.0;
				}
			}
			if (num > 0.0)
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

	public bool CheckForPhysicalAudit(int ShopID, DateTime OrderDate, DateTime OldDate)
	{
		try
		{
			DateTime result = DateTime.MinValue;
			string commandText = "Select max(Check_Date) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(ShopID) + " AND Status = 'Close'";
			DateTime.TryParse(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null).ToString(), out result);
			if (DateTime.Compare(result, DateTime.MinValue) == 0)
			{
				return true;
			}
			if (DateTime.Compare(OrderDate, result) <= 0)
			{
				return false;
			}
			if (DateTime.Compare(OldDate, result) <= 0)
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

	public DataTable GetAllCustomFields(int RefNo, int ShopID)
	{
		try
		{
			string strSql = "Select tbldefCustomerOrderCustomFields.CustomFieldID , LabelName , LabelGroup , Detail.Order_ID, isnull(Detail.FieldData,'') As FieldData  from tbldefCustomerOrderCustomFields left outer join ( select tblCustomFieldsDetail.FieldData , tblCustomFieldsDetail.Order_ID, CustomFieldID From tblCustomFieldsDetail Where Shop_ID = " + Conversions.ToString(ShopID) + " AND tblCustomFieldsDetail.Order_ID = " + Conversions.ToString(RefNo) + ") Detail on tbldefCustomerOrderCustomFields.CustomFieldID  = Detail.CustomFieldID order by sortOrder";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetCustomDetails()
	{
		try
		{
			string strSql = "Select CustomFieldID, LabelName, LabelGroup, SortOrder from tbldefCustomerOrderCustomFields order by SortOrder  ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetLatestAdvanceOrderTechnicalDetail(int ShopID, int MemberID)
	{
		try
		{
			string strSql = " select top 1 sale_id,shop_id,member_id,isnull(SaleOrderTechnicalDetail ,'') [Technical Detail] from tblSalesAdvanceOrders  where shop_id = " + Conversions.ToString(ShopID) + " and member_id = " + Conversions.ToString(MemberID) + " order by sale_date desc  ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
