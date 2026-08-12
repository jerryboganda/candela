using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class PurchaseOrderDAL
{
	private bool DatalogEntery;

	private bool EnablePOApproval;

	public PurchaseOrderDAL()
	{
		DatalogEntery = false;
		EnablePOApproval = false;
		try
		{
			DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			EnablePOApproval = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Approval"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidateForSave(PurchaseOrder objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DateTime dateTime = default(DateTime);
		try
		{
			string commandText = "Select isNull(max(Check_Date), 0) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(objPO.shop_id) + " AND Status = '2'";
			dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
			sqlTransaction.Commit();
			if (DateTime.Compare(dateTime, objPO.po_date) >= 0)
			{
				throw new Exception("Date Can't be less than last closing date");
			}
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

	public bool isValidateForUpdate(PurchaseOrder objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "Select max(Check_Date) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(objPO.shop_id) + " AND Status = '2'";
			DateTime t = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlConnection.BeginTransaction(), CommandType.Text, commandText, null));
			if (DateTime.Compare(t, objPO.po_date) >= 0)
			{
				throw new Exception("Can't delete last closing date");
			}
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

	public bool IsValidateForDelete(PurchaseOrder objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "Select isNull(max(Check_Date), 0) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(objPO.shop_id) + " AND Status = '2'";
			DateTime t = Conversions.ToDate(SQLHelper.ExecuteScaler(sqlConnection.BeginTransaction(), CommandType.Text, commandText, null));
			if (DateTime.Compare(t, objPO.po_date) >= 0)
			{
				throw new Exception("PO date is less than last physical audit date, can't be deleted");
			}
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: DatalogEntery ? ("select status from tblpurchaseorders WHERE po_id = " + Conversions.ToString(objPO.po_id) + " AND Status = 2 and shop_id = " + Conversions.ToString(objPO.shop_id) + "  and UserType = '" + objPO.UserType + "'") : ("select status from tblpurchaseorders WHERE po_id = " + Conversions.ToString(objPO.po_id) + " AND Status = 2"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("PO Status has been closed, Can't be deleted");
				}
			}
			using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(commandText: DatalogEntery ? ("SELECT tblSupplierInvoice.po_id FROM tblPurchaseOrders INNER JOIN tblSupplierInvoice ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id where tblSupplierInvoice.po_id=" + Conversions.ToString(objPO.po_id) + " and  tblSupplierInvoice.shop_id = " + Conversions.ToString(objPO.shop_id) + " and tblSupplierInvoice.UserType = '" + objPO.UserType + "'") : ("SELECT tblSupplierInvoice.po_id FROM tblPurchaseOrders INNER JOIN tblSupplierInvoice ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id where tblSupplierInvoice.po_id=" + Conversions.ToString(objPO.po_id) + " and  tblSupplierInvoice.shop_id = " + Conversions.ToString(objPO.shop_id)), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
			if (sqlDataReader2.HasRows)
			{
				throw new Exception("gstrMsgReceiptsExist");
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

	public bool Add(PurchaseOrder objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objPO, sqlTransaction);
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

	public bool Add(List<PurchaseOrder> objPOs)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			foreach (PurchaseOrder objPO in objPOs)
			{
				text = (DatalogEntery ? (" Select (isNull(max(po_no), 0) + 1) As NextPoNo from tblPurchaseOrders  where shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : "Select (isNull(max(po_no), 0) + 1) As NextPoNo from tblPurchaseOrders ");
				objPO.po_no = Conversions.ToInteger(new DALReports().ReturnDataRow(text, sqlTransaction)[0]);
				Add(objPO, sqlTransaction);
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

	public bool Add(PurchaseOrder objPO, SqlTransaction trans)
	{
		checked
		{
			try
			{
				if (objPO.po_id == 0)
				{
					string text;
					if (!EnablePOApproval)
					{
						if (!DatalogEntery)
						{
							objPO.po_no = (int)Math.Round(GetPONo(objPO.UserType, (short)objPO.shop_id));
							text = "Insert into tblPurchaseOrders    (po_no, po_date,po_inv_level, supplier_id, status, po_type, comments, Delivery_Date , Destination_address,Payment_Terms, po_ref_no, shop_id) Values(" + Conversions.ToString(objPO.po_no) + ", '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "', '" + objPO.po_inv_level + "', " + Conversions.ToString(objPO.supplier_id) + ", N'" + Conversions.ToString(objPO.status) + "', N'" + objPO.po_type + "', N'" + objPO.comments.Trim().Replace("'", "''") + "', '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "', N'" + objPO.Destination_address.Trim().Replace("'", "''") + "', N'" + objPO.Payment_Terms + "', N'" + objPO.po_ref_no.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objPO.shop_id) + "') Select Ident_Current('tblPurchaseOrders')";
							objPO.po_id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
						}
						else
						{
							objPO.po_no = (int)Math.Round(GetPONo(objPO.UserType, (short)objPO.shop_id));
							text = "Select isnull(Max(po_id) ,0) + 1 as MaxID from  tblPurchaseOrders  where Shop_ID = " + Conversions.ToString(objPO.shop_id) + " and UserType = '" + objPO.UserType + "'";
							objPO.po_id = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
							text = "";
							text = "Insert into tblPurchaseOrders    (po_id, po_no, po_date,po_inv_level, supplier_id, status, po_type, comments, Delivery_Date , Destination_address,Payment_Terms, po_ref_no, shop_id, UserType, Exchange_Rate, MRPOID) Values(" + Conversions.ToString(objPO.po_id) + ", " + Conversions.ToString(objPO.po_no) + ", '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "', '" + objPO.po_inv_level + "', " + Conversions.ToString(objPO.supplier_id) + ", N'" + Conversions.ToString(objPO.status) + "', N'" + objPO.po_type + "', N'" + objPO.comments.Trim().Replace("'", "''") + "', '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "', N'" + objPO.Destination_address.Trim().Replace("'", "''") + "', N'" + objPO.Payment_Terms + "', N'" + objPO.po_ref_no.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objPO.shop_id) + "', '" + objPO.UserType + "'," + Conversions.ToString(objPO.ExchanageRate) + ", " + Conversions.ToString(objPO.mrpo_id) + ")";
							string commandText = text;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
						}
					}
					else if (!DatalogEntery)
					{
						objPO.po_no = (int)Math.Round(GetPONo(objPO.UserType, (short)objPO.shop_id));
						text = "Insert into tblPurchaseOrders    (po_no, po_date,po_inv_level, supplier_id, status, po_type, comments, Delivery_Date , Destination_address,Payment_Terms, po_ref_no, shop_id,Po_Status,Made_By) Values(" + Conversions.ToString(objPO.po_no) + ", '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "', '" + objPO.po_inv_level + "', " + Conversions.ToString(objPO.supplier_id) + ", N'" + Conversions.ToString(objPO.status) + "', N'" + objPO.po_type + "', N'" + objPO.comments.Trim().Replace("'", "''") + "', '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "', N'" + objPO.Destination_address.Trim().Replace("'", "''") + "', N'" + objPO.Payment_Terms + "', N'" + objPO.po_ref_no.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objPO.shop_id) + "','Pending', " + Conversions.ToString(objPO.UserId) + ") Select Ident_Current('tblPurchaseOrders')";
						objPO.po_id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
					}
					else
					{
						objPO.po_no = (int)Math.Round(GetPONo(objPO.UserType, (short)objPO.shop_id));
						text = "Select isnull(Max(po_id) ,0) + 1 as MaxID from  tblPurchaseOrders  where Shop_ID = " + Conversions.ToString(objPO.shop_id) + " and UserType = '" + objPO.UserType + "'";
						objPO.po_id = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
						text = "";
						text = "Insert into tblPurchaseOrders    (po_id, po_no, po_date,po_inv_level, supplier_id, status, po_type, comments, Delivery_Date , Destination_address,Payment_Terms, po_ref_no, shop_id, UserType, Exchange_Rate,Po_Status,Made_By,MRPOID) Values(" + Conversions.ToString(objPO.po_id) + ", " + Conversions.ToString(objPO.po_no) + ", '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "', '" + objPO.po_inv_level + "', " + Conversions.ToString(objPO.supplier_id) + ", N'" + Conversions.ToString(objPO.status) + "', N'" + objPO.po_type + "', N'" + objPO.comments.Trim().Replace("'", "''") + "', '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "', N'" + objPO.Destination_address.Trim().Replace("'", "''") + "', N'" + objPO.Payment_Terms + "', N'" + objPO.po_ref_no.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objPO.shop_id) + "', '" + objPO.UserType + "'," + Conversions.ToString(objPO.ExchanageRate) + ",'Pending'," + Conversions.ToString(objPO.UserId) + ", " + Conversions.ToString(objPO.mrpo_id) + ")";
						string commandText2 = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					}
					objPO.ActivityLog.SQLType = "INSERT";
					objPO.ActivityLog.TableName = "tblPurchaseOrders";
					objPO.ActivityLog.SQL = text;
					objPO.ActivityLog.FormAction = "Save";
					objPO.ActivityLog.ShopID = objPO.shop_id;
					objPO.ActivityLog.ShopIDList = Conversions.ToString(objPO.shop_id);
					UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
				}
				AddDetail(objPO, trans);
				objPO.ActivityLog.RefType = "PO No.";
				objPO.ActivityLog.LogRef = Conversions.ToString(objPO.po_no);
				UtilityDAL.BuildActivityLog(objPO.ActivityLog, trans);
				return true;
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
	}

	public bool AddDetail(PurchaseOrder objPO, SqlTransaction trans)
	{
		try
		{
			foreach (PurchaseOrderDetail item in objPO.PurchaseOrderDetail)
			{
				int num = 0;
				string text = null;
				DataRow taxInfo = new SaleAndReturnDAL().GetTaxInfo(item.product_item_id, trans);
				if (taxInfo != null)
				{
					num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[0])), 0, RuntimeHelpers.GetObjectValue(taxInfo[0])));
					text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[1])), string.Empty, RuntimeHelpers.GetObjectValue(taxInfo[1])));
				}
				string text2;
				if (!DatalogEntery)
				{
					text2 = "insert into tblpurchaseorderdetail (po_id,product_item_id,po_qty,original_qty,Product_Unit_Price,Purchase_Unit, Purchase_factor,SaleTax,Net_Unit_Rate,Product_Retail_Price,Supplier_Article_code,shop_id,comments,Tax_At_Retail_Price,SalesTaxPercent)  values(" + Conversions.ToString(objPO.po_id) + "," + Conversions.ToString(item.product_item_id) + ", " + Conversions.ToString(item.po_qty) + " , " + Conversions.ToString(item.po_qty) + " , " + Conversions.ToString(item.Product_Unit_Price) + ",N'" + item.Purchase_Unit.Replace("'", "''") + "'," + Conversions.ToString(item.Purchase_factor) + ", " + Conversions.ToString(item.SaleTax) + "  , " + Conversions.ToString(item.Net_Unit_Rate) + ",  " + Conversions.ToString(item.Product_Retail_Price) + ", N'" + item.Supplier_Article_code + "'," + Conversions.ToString(item.shop_id) + ", N'" + item.Comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(item.TaxAtRetailPrice) + "', " + Conversions.ToString(item.SaleTaxPercent) + " ) Select Ident_Current('tblpurchaseorderdetail')";
					item.po_detail_id = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null))));
				}
				else
				{
					text2 = "Select isnull(Max( po_detail_id) ,0) + 1 as MaxID from  tblpurchaseorderdetail  where Shop_ID = " + Conversions.ToString(objPO.shop_id) + " and UserType = '" + objPO.UserType + "'";
					int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null));
					text2 = "";
					text2 = "insert into tblpurchaseorderdetail (po_detail_id, po_id,product_item_id,po_qty,original_qty,Product_Unit_Price,Purchase_Unit, Purchase_factor,SaleTax,Net_Unit_Rate,Product_Retail_Price,Supplier_Article_code,shop_id, comments, UserType, Exchange_Rate, Product_Sampling, Product_Scheme,TaxCode,TaxCodeID,Total_ST_Amount,Tax_At_Retail_Price, DiscPercent, DiscValue, DiscTotal, SalesTaxPercent,WarehouseInv)  values(" + Conversions.ToString(num2) + ", " + Conversions.ToString(objPO.po_id) + "," + Conversions.ToString(item.product_item_id) + ", " + Conversions.ToString(item.po_qty) + ", " + Conversions.ToString(item.po_qty) + " , " + Conversions.ToString(item.Product_Unit_Price) + ",N'" + item.Purchase_Unit.Replace("'", "''") + "'," + Conversions.ToString(item.Purchase_factor) + ", " + Conversions.ToString(item.SaleTax) + "  , " + Conversions.ToString(item.Net_Unit_Rate) + ", " + Conversions.ToString(item.Product_Retail_Price) + ", N'" + item.Supplier_Article_code + "'," + Conversions.ToString(item.shop_id) + ", N'" + item.Comments.Trim().Replace("'", "''") + "', '" + objPO.UserType + "'," + Conversions.ToString(objPO.ExchanageRate) + "," + Conversions.ToString(item.Sampling) + "," + Conversions.ToString(item.Scheme) + ",'" + text + "'," + Conversions.ToString(num) + "," + Conversions.ToString(item.TotalSaleTax) + ",'" + Conversions.ToString(item.TaxAtRetailPrice) + "', " + Conversions.ToString(item.DiscPerc) + ", " + Conversions.ToString(item.DiscValue) + ", " + Conversions.ToString(item.DiscTotal) + " , " + Conversions.ToString(item.SaleTaxPercent) + ", " + Conversions.ToString(item.WarehouseInv) + ")";
					string commandText = text2;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				}
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblPurchaseOrderDetail";
				item.ActivityLog.ShopID = item.shop_id;
				item.ActivityLog.SQL = text2;
				item.ActivityLog.UserID = objPO.ActivityLog.UserID;
				UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
			}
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

	public bool Update(PurchaseOrder objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = ((!DatalogEntery) ? ("UPDATE tblPurchaseOrders SET    po_date= '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "',    supplier_id= " + Conversions.ToString(objPO.supplier_id) + ",    status=  N'" + Conversions.ToString(objPO.status) + "',   comments= N'" + objPO.comments.Trim().Replace("'", "''") + "',    Delivery_Date= '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "',    Destination_address= N'" + objPO.Destination_address.Trim().Replace("'", "''") + "',    po_ref_no= N'" + objPO.po_ref_no.Trim().Replace("'", "''") + "',    shop_id=" + Conversions.ToString(objPO.shop_id) + "   Where po_id = " + Conversions.ToString(objPO.po_id)) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Reapproval_After_Update").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? ("UPDATE tblPurchaseOrders SET    po_date= '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "',    supplier_id= " + Conversions.ToString(objPO.supplier_id) + ",    status=  N'" + Conversions.ToString(objPO.status) + "',   comments= N'" + objPO.comments.Trim().Replace("'", "''") + "',    Delivery_Date= '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "',    Destination_address= N'" + objPO.Destination_address.Trim().Replace("'", "''") + "',    po_ref_no= N'" + objPO.po_ref_no.Trim().Replace("'", "''") + "',    shop_id=" + Conversions.ToString(objPO.shop_id) + "   Where po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("UPDATE tblPurchaseOrders SET    po_date= '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "',    supplier_id= " + Conversions.ToString(objPO.supplier_id) + ",    status=  N'" + Conversions.ToString(objPO.status) + "',   comments= N'" + objPO.comments.Trim().Replace("'", "''") + "',    Delivery_Date= '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "',    Destination_address= N'" + objPO.Destination_address.Trim().Replace("'", "''") + "',    po_ref_no= N'" + objPO.po_ref_no.Trim().Replace("'", "''") + "',    shop_id=" + Conversions.ToString(objPO.shop_id) + "   ,  Po_Status = 'Pending'    Where po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'")));
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "UPDATE";
			objPO.ActivityLog.TableName = "tblPurchaseOrders";
			objPO.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
			UpdateDetail(sqlTransaction, objPO);
			objPO.ActivityLog.FormAction = "Update";
			objPO.ActivityLog.RefType = "PO No.";
			objPO.ActivityLog.LogRef = Conversions.ToString(objPO.po_no);
			UtilityDAL.BuildActivityLog(objPO.ActivityLog, sqlTransaction);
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

	public bool UpdateDetail(SqlTransaction trans, PurchaseOrder objPO)
	{
		string text = string.Empty;
		try
		{
			string text2;
			long RecrodAffected;
			foreach (PurchaseOrderDetail item in objPO.PurchaseOrderDetail)
			{
				if (item.po_detail_id == 0)
				{
					int num;
					if (!DatalogEntery)
					{
						text2 = "insert into tblpurchaseorderdetail (po_id,product_item_id,po_qty,Product_Unit_Price,Purchase_Unit, Purchase_factor,SaleTax,Net_Unit_Rate,Product_Retail_Price,Supplier_Article_code,shop_id, comments)  values(" + Conversions.ToString(objPO.po_id) + "," + Conversions.ToString(item.product_item_id) + ", " + Conversions.ToString(item.po_qty) + " , " + Conversions.ToString(item.Product_Unit_Price) + ",N'" + item.Purchase_Unit.Replace("'", "''") + "'," + Conversions.ToString(item.Purchase_factor) + ", " + Conversions.ToString(item.SaleTax) + "  , " + Conversions.ToString(item.Net_Unit_Rate) + ", " + Conversions.ToString(item.Product_Retail_Price) + ", N'" + item.Supplier_Article_code + "'," + Conversions.ToString(item.shop_id) + ", N'" + item.Comments.Trim().Replace("'", "''") + "' ) Select Ident_Current('tblpurchaseorderdetail') ";
						num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null));
						objPO.ActivityLog.SQLType = "INSERT";
					}
					else
					{
						num = new DALReports().GetMaxID("tblpurchaseorderdetail", "po_detail_id", objPO.shop_id, trans);
						int num2 = 0;
						string text3 = null;
						DataRow taxInfo = new SaleAndReturnDAL().GetTaxInfo(item.product_item_id, trans);
						if (taxInfo != null)
						{
							num2 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[0])), 0, RuntimeHelpers.GetObjectValue(taxInfo[0])));
							text3 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[1])), string.Empty, RuntimeHelpers.GetObjectValue(taxInfo[1])));
						}
						text2 = "insert into tblpurchaseorderdetail (po_detail_id, po_id,product_item_id,po_qty,Product_Unit_Price,Purchase_Unit, Purchase_factor,SaleTax,Net_Unit_Rate,Product_Retail_Price,Supplier_Article_code,shop_id, comments, UserType, Exchange_Rate, Product_Sampling, Product_Scheme, TaxCode, TaxCodeID,total_st_amount, DiscPercent, DiscValue, DiscTotal,SalesTaxPercent )  values(" + Conversions.ToString(num) + ", " + Conversions.ToString(objPO.po_id) + "," + Conversions.ToString(item.product_item_id) + ", " + Conversions.ToString(item.po_qty) + " , " + Conversions.ToString(item.Product_Unit_Price) + ",N'" + item.Purchase_Unit.Replace("'", "''") + "'," + Conversions.ToString(item.Purchase_factor) + ", " + Conversions.ToString(item.SaleTax) + "  , " + Conversions.ToString(item.Net_Unit_Rate) + ", " + Conversions.ToString(item.Product_Retail_Price) + ", N'" + item.Supplier_Article_code + "'," + Conversions.ToString(item.shop_id) + ", N'" + item.Comments.Trim().Replace("'", "''") + "',  '" + objPO.UserType + "'," + Conversions.ToString(objPO.ExchanageRate) + "," + Conversions.ToString(item.Sampling) + "," + Conversions.ToString(item.Scheme) + ",'" + text3 + "'," + Conversions.ToString(num2) + "," + Conversions.ToString(item.TotalSaleTax) + ", " + Conversions.ToString(item.DiscPerc) + ", " + Conversions.ToString(item.DiscValue) + ", " + Conversions.ToString(item.DiscTotal) + "," + Conversions.ToString(item.SaleTaxPercent) + "  )   ";
						try
						{
							string commandText = text2;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
							objPO.ActivityLog.SQLType = "INSERT";
						}
						catch (SqlException ex)
						{
							ProjectData.SetProjectError(ex);
							SqlException ex2 = ex;
							if (ex2.Number != 2601)
							{
								throw ex2;
							}
							text2 = "select Po_detail_ID from tblPurchaseorderDetail    Where Product_Item_ID = " + Conversions.ToString(item.product_item_id) + " and po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'";
							num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null));
							text2 = "Update tblPurchaseorderDetail Set    po_qty =  " + Conversions.ToString(item.po_qty) + ",    Comments =   N'" + item.Comments.Trim().Replace("'", "''") + "',    Product_Unit_Price =  " + Conversions.ToString(item.Product_Unit_Price) + ",   shop_id  =  " + Conversions.ToString(item.shop_id) + ",   Product_Sampling = " + Conversions.ToString(item.Sampling) + ",   Product_Scheme = " + Conversions.ToString(item.Scheme) + "    , saletax = " + Conversions.ToString(item.SaleTax) + "    , DiscPercent= " + Conversions.ToString(item.DiscPerc) + "    , DiscValue= " + Conversions.ToString(item.DiscValue) + "    , DiscTotal= " + Conversions.ToString(item.DiscTotal) + "    , total_st_amount= " + Conversions.ToString(item.TotalSaleTax) + "    , SalesTaxPercent= " + Conversions.ToString(item.SaleTaxPercent) + "    Where Product_Item_ID = " + Conversions.ToString(item.product_item_id) + " and po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'";
							string commandText2 = text2;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
							objPO.ActivityLog.SQLType = "UPDATE";
							ProjectData.ClearProjectError();
						}
					}
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) != 0) ? (text + "," + Conversions.ToString(num)) : Conversions.ToString(num));
				}
				else
				{
					text2 = (DatalogEntery ? ("Update tblPurchaseorderDetail Set    po_qty =  " + Conversions.ToString(item.po_qty) + ",    Comments =   N'" + item.Comments.Trim().Replace("'", "''") + "',    Product_Unit_Price =  " + Conversions.ToString(item.Product_Unit_Price) + ",   shop_id  =  " + Conversions.ToString(item.shop_id) + ",   Product_Sampling = " + Conversions.ToString(item.Sampling) + ",   Product_Scheme = " + Conversions.ToString(item.Scheme) + "    , saletax = " + Conversions.ToString(item.SaleTax) + "    , DiscPercent= " + Conversions.ToString(item.DiscPerc) + "    , DiscValue= " + Conversions.ToString(item.DiscValue) + "    , DiscTotal= " + Conversions.ToString(item.DiscTotal) + "    , total_st_amount= " + Conversions.ToString(item.TotalSaleTax) + "    , SalesTaxPercent= " + Conversions.ToString(item.SaleTaxPercent) + "    Where po_detail_id = " + Conversions.ToString(item.po_detail_id) + " and po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("Update tblPurchaseorderDetail Set    po_qty =  " + Conversions.ToString(item.po_qty) + ",    Comments =   N'" + item.Comments.Trim().Replace("'", "''") + "',    Product_Unit_Price =  " + Conversions.ToString(item.Product_Unit_Price) + ",   shop_id  =  " + Conversions.ToString(item.shop_id) + "   Where po_detail_id = " + Conversions.ToString(item.po_detail_id) + ""));
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) != 0) ? (text + "," + Conversions.ToString(item.po_detail_id)) : Conversions.ToString(item.po_detail_id));
					string commandText3 = text2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					objPO.ActivityLog.SQLType = "UPDATE";
				}
				objPO.ActivityLog.TableName = "tblPurchaseorderDetail";
				objPO.ActivityLog.SQL = text2;
				UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
			}
			text2 = (DatalogEntery ? ("Delete from tblPurchaseOrderDetail Where  (po_detail_id not in ( " + text + ")) and po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("Delete from tblPurchaseOrderDetail Where  (po_detail_id not in ( " + text + ")) and po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id)));
			string commandText4 = text2;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
			objPO.ActivityLog.SQL = text2;
			objPO.ActivityLog.TableName = "tblPurchaseOrderDetail";
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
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

	public bool Deleted(PurchaseOrder objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = (DatalogEntery ? ("DELETE FROM tblPurchaseOrderDetail  WHERE po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("DELETE FROM tblPurchaseOrderDetail  WHERE po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id)));
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "DELETE";
			objPO.ActivityLog.TableName = "tblPurchaseOrderDetail";
			objPO.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
			text = (DatalogEntery ? ("DELETE FROM tblPurchaseOrders  WHERE po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("DELETE FROM tblPurchaseOrders  WHERE po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id)));
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "DELETE";
			objPO.ActivityLog.TableName = "tblPurchaseOrders";
			objPO.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
			objPO.ActivityLog.FormAction = "Delete";
			objPO.ActivityLog.RefType = "PO No.";
			objPO.ActivityLog.LogRef = Conversions.ToString(objPO.po_no);
			UtilityDAL.BuildActivityLog(objPO.ActivityLog, sqlTransaction);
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
			string text = " SELECT '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name As Shop, tblPurchaseOrders.po_id AS [PO ID], tblPurchaseOrders.po_date As [PO Date], tblPurchaseOrders.po_no AS [PO No], tblPurchaseOrders.po_ref_no As [Ref No], tblPurchaseOrders.supplier_id [Supplier ID],   tblDefSuppliers.field_name AS [Supplier Name], tblPurchaseOrders.Delivery_Date AS Delivery,Convert(Numeric(12,4), SUM(tblPurchaseOrderDetail.po_qty)) + Sum(isnull(tblPurchaseOrderDetail.Product_Sampling,0)) + Sum(isnull(tblPurchaseOrderDetail.Product_Scheme,0)) AS [Order Qty],  Convert(Numeric(18,4), SUM((tblPurchaseOrderDetail.po_qty * tblPurchaseOrderDetail.Product_Unit_Price )+ isnull(tblPurchaseOrderDetail.Total_ST_Amount,0) - isnull(tblPurchaseOrderDetail.DiscTotal,0))) AS [Order Value] , tblPurchaseOrders.po_inv_level As [Inv Level]  , Case Status    When 1 Then 'Open'    When 2 Then 'Close'    End     AS [PO Status], tblPurchaseOrders.Destination_address AS [Address], ' Change PO Status ' AS ChangePOStatus ";
			text = ((!DatalogEntery) ? (text + ", '' as UserType ") : (text + ", tblPurchaseOrders.UserType "));
			text += ",DateAdd(day,convert(int,isnull(PO_Validity_Date,0)),tblPurchaseOrders.po_date) As PO_Validity_Date, isnull(tblPurchaseOrders.Po_Status,'Pending')  as [Aprroval Status]  ";
			text = ((!DatalogEntery) ? (text + "   FROM tblPurchaseOrders LEFT OUTER JOIN  (Select  isnull(config_value,0)AS PO_Validity_Date,shop_id  from tblShopConfiguration where config_name = 'Shop_PO_Validity_Days')  AS ShopConfiguration on ShopConfiguration.shop_id = tblPurchaseOrders.shop_id Left JOIN tblDefSuppliers ON tblPurchaseOrders.supplier_id = tblDefSuppliers.supplier_id Left JOIN tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id Left JOIN     tblDefShops ON tblPurchaseOrders.shop_id = tblDefShops.shop_id    Where   (tblPurchaseOrders.po_type ='" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' or tblPurchaseOrders.po_type ='PurchaseSS') " + strCondition + "   GROUP BY ShopConfiguration.PO_Validity_Date,tblPurchaseOrders.po_id, tblPurchaseOrders.po_date, tblPurchaseOrders.po_no, tblPurchaseOrders.po_ref_no, tblPurchaseOrders.supplier_id, tblDefSuppliers.field_name , tblPurchaseOrders.Delivery_Date, tblPurchaseOrders.po_inv_level, tblPurchaseOrders.Status ,   '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name, tblPurchaseOrders.Destination_address   ,tblPurchaseOrders.Po_Status ") : (text + "   FROM tblPurchaseOrders Left outer join (Select  isnull(config_value,0)AS PO_Validity_Date,shop_id  from tblShopConfiguration where config_name = 'Shop_PO_Validity_Days')  AS ShopConfiguration on ShopConfiguration.shop_id = tblPurchaseOrders.shop_id Left JOIN tblDefSuppliers ON tblPurchaseOrders.supplier_id = tblDefSuppliers.supplier_id Left JOIN tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id and tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType AND  tblPurchaseOrders.shop_id = tblPurchaseOrderDetail.shop_id   Left JOIN     tblDefShops ON tblPurchaseOrders.shop_id = tblDefShops.shop_id    Where   (tblPurchaseOrders.po_type ='" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' or tblPurchaseOrders.po_type ='PurchaseSS') " + strCondition + "   GROUP BY ShopConfiguration.PO_Validity_Date,tblPurchaseOrders.po_id, tblPurchaseOrders.po_date, tblPurchaseOrders.po_no, tblPurchaseOrders.po_ref_no, tblPurchaseOrders.supplier_id, tblDefSuppliers.field_name , tblPurchaseOrders.Delivery_Date, tblPurchaseOrders.po_inv_level, tblPurchaseOrders.Status ,   '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name, tblPurchaseOrders.Destination_address, tblPurchaseOrders.UserType   ,tblPurchaseOrders.Po_Status "));
			text += "  ORDER BY  '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name  , tblPurchaseOrders.po_id desc , tblPurchaseOrders.po_date";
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

	public DataTable GetDetail(int ShopID, int Product_Item_ID, string strLevelType, DateTime FromDate, DateTime Todate, string strCondition = "", string ShopIDs = "", bool Group = false)
	{
		double num = 1.0;
		try
		{
			string strSql = "SELECT case when (isnull(Pur_Con_Factor,1) = 0 ) then 1 else  isnull(Pur_Con_Factor,1) end  as ConFactor  FROM tbldefProducts inner join tblProductItem  on             tbldefProducts.Product_id = tblProductItem.Product_id          where(Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				num = Conversions.ToDouble(dataRow[0]);
			}
			strSql = " SELECT     isNull(SUM(quantity), 0) AS AvailableQty FROM  tblShopProductInventory  WHERE  (shop_id =" + Conversions.ToString(ShopID) + ") AND (Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
			double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)));
			num2 /= num;
			double num3 = Conversions.ToDouble(GetInTransitQty(Product_Item_ID, ShopID));
			strSql = " SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrItems.Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
			double num4 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
			num4 /= num;
			double num5 = default(double);
			double num6 = default(double);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: true) != 0) ? true : false)
			{
				strSql = " SELECT     isNull(SUM(" + strLevelType + "), 0) AS inv_leve  FROM tblDefProductInvLevelNBlock  WHERE  (shop_id = " + Conversions.ToString(ShopID) + ") AND (Product_Item_ID =" + Conversions.ToString(Product_Item_ID) + ") ";
				num5 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
				num5 /= num;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: true) == 0)
			{
				strSql = " SELECT     SUM(tblSalesLineItems.qty / case when isnull(packsize,0)=0 then 1 else packsize end) FROM         tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  Where tblSales.shop_id in (" + ShopIDs + ") and sale_date Between '" + Strings.Format(Conversions.ToDate(Conversions.ToString(FromDate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt") + "' and  '" + Strings.Format(Conversions.ToDate(Conversions.ToString(Todate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt") + "' and  tblSalesLineItems.Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + " ";
				num6 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)))) ? Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null))) : 0.0);
			}
			int num7 = 0;
			strSql = "SELECT  ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1) AS   Gross_Unit_Price FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM tblProductionInventory AS tblProductionInventory_1     WHERE  (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") and Batch_type = 'Purchase') and Shop_ID =" + Conversions.ToString(ShopID) + " )  and (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") and Shop_ID = " + Conversions.ToString(ShopID);
			double num8;
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null))))
			{
				num8 = 0.0;
			}
			else
			{
				num8 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null));
				num8 *= num;
			}
			if (num8 == 0.0)
			{
				num8 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  ORDER BY po_detail_id DESC") : ("SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") AND (Shop_id = " + Conversions.ToString(ShopID) + ")  ORDER BY po_detail_id DESC"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
				if (num8 == 0.0)
				{
					num8 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  ") : ("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
				}
			}
			double num9 = ((num2 >= 0.0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: true) == 0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) : Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) }, null, null, null))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: true) == 0) ? 0.0 : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? (num5 - (num2 + num3 + num4)) : Math.Ceiling(num5 - (num2 + num3 + num4))))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "Sale", TextCompare: true) == 0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) : Conversions.ToDouble(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(num6), 0, num6)) }, null, null, null))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strLevelType, "None", TextCompare: true) == 0) ? 0.0 : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? (num5 - (num3 + num4)) : Math.Ceiling(num5 - (num3 + num4))))));
			if (num9 < 0.0)
			{
				num9 = 0.0;
			}
			int num10 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POQtyRounding").ToString().ToUpper(), "FALSE", TextCompare: true) != 0) ? global::Utility.Utility.gintQtyRound : 0);
			strSql = "SELECT     TOP 100 PERCENT 0 AS [PODetailID],tblProductItem.Product_Item_ID AS [Product Item ID], ";
			strSql = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (strSql + " dbo.tblDefProducts.Product_number AS [Product Code], ") : (strSql + " case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], "));
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Right: (global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2, Left: Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(strSql + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],", "  CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),("), Conversions.ToString(num8)), " * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + "), Conversions.ToString(num8)), ")) As ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num5), ") As [Inv Level], CONVERT( NUMERIC(12,")), "),"), num2), ") As [Shop Inv],  CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num3), ") As [PO Intransit], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num4), ") As [STR Intransit], tblDefProductPrice.product_price * "), global::Utility.Utility.gBaseCurrency), " AS [Product Price], 0.0 as [Margin%],  CONVERT( NUMERIC(20,"), num10), "),"), num9), ") As [Order Qty],CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Amount] , 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price],  CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor End  as [Unit Qty], '' AS Comments,cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code],0 AS [Supplier ID] "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM         tblDefProducts LEFT OUTER JOIN "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN "), "  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), "  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), "   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN "), "  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " WHERE    tblProductItem.Product_Item_ID = "), Product_Item_ID), " AND (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			else
			{
				int gintQtyRound2 = global::Utility.Utility.gintQtyRound;
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Right: (global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2, Left: Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(strSql + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],", "  CONVERT( NUMERIC(12, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ),"), Conversions.ToString(num8)), ") As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal],  "), " CONVERT( NUMERIC(12,"), Conversions.ToString(global::Utility.Utility.gintAmountRound)), "),("), Conversions.ToString(num8)), " * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + "), Conversions.ToString(num8)), ")) As ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num5), ") As [Inv Level], CONVERT( NUMERIC(12,")), "),"), num2), ") As [Shop Inv],  CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num3), ") As [PO Intransit], "), " CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),"), num4), ") As [STR Intransit], tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(20,"), num10), "),"), num9), ")   As [Order Qty], CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CONVERT( NUMERIC(12, "), global::Utility.Utility.gintAmountRound), " ),"), num8), ") As [Amount] , 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, CONVERT( NUMERIC(20,"), num10), "),"), num9), ") as [Total Qty],  0.0 as [Cost Price],  CONVERT( NUMERIC(20,"), Interaction.IIf(num10 == 0, 1, num10)), "),"), num9), ") * CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor End as [Unit Qty], '' AS Comments, cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID]   "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM         tblDefProducts LEFT OUTER JOIN "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN "), "  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), "  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), "   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN "), "  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " WHERE    tblProductItem.Product_Item_ID = "), Product_Item_ID), " AND (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSql, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["FOC"].Expression = "isnull(Sampling,0) + isnull(Scheme,0) ";
			dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0)/iif([Unit Qty]=0,1,isnull([Unit Qty],1))";
			dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
				}
				else
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt - isnull([DiscTotal],0)";
			}
			else
			{
				dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) - isnull([DiscTotal],0))";
			}
			dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			return dataTable;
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable RetrieveRecord(int PO_Id, string UserType, bool group = false, int ShopID = 0)
	{
		try
		{
			string text = " SELECT TOP 100 PERCENT tblValues.po_detail_id [PODetailID], tblDetail.Product_Item_ID [Product Item ID], tblDetail.ProductCode [Product Code], tblDetail.ProductName [Product Name], tblDetail.ProductSize [Size], tblDetail.Combinition [Color],tblValues.PurchaseUnit [Product Unit],      Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) [Unit Rate],    tblValues.SalesTaxPercent as [Sales Tax], tblValues.[DiscPerc], tblValues.[DiscValue], tblValues.[DiscTotal], CONVERT( NUMERIC(12,2),(0 * (isNull(tblValues.SaleTax / 100, 0)) + 0)) As ProductNRate,tblValues.[Inv Level],0 AS [Shop Inv],0 AS [PO Intransit],0 AS [STR Intransit],tblDetail.product_price [Product Price],  0.0 AS [Margin%],  Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.po_qty) [PO Qty],Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.po_qty)*Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) as [Amount], tblValues.Product_Sampling as [Sampling], tblValues.Product_Scheme as [Scheme], 0 as FOC , 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], Comments,tblDetail.Manufaturer,tblDetail.Pur_Con_factor AS [Purchase Factor],tblDetail.Other_Code [Supplier Code], tblValues.supplier_id [Supplier ID] ,tblValues.SaleTax as [ST_Amt], isNull(tblValues.Total_ST_Amount,0) as [Total_ST_Amt],isnull(tblValues.Tax_At_Retail_Price,0) As [Tax_At_Retail_Price]  FROM (SELECT dbo.tblProductItem.Product_Item_ID,  ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS ProductCode , ") : (text + "case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else dbo.tblDefProducts.Product_number end AS ProductCode,  "));
			text = (DatalogEntery ? (text + "                                              dbo.tblDefProducts.item_name AS ProductName, dbo.tblDefSizes.field_name AS ProductSize,                                                dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,              dbo.tblDefProductPrice.product_price,dbo.cboProductGender.field_name as Manufaturer ,CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS Pur_Con_factor                         FROM          dbo.tblDefProducts LEFT JOIN                                               dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN                                               dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN                                               dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id LEFT JOIN                                               dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id LEFT OUTER JOIN                                               dbo.cboProductGender ON dbo.tblDefProducts.Gender = dbo.cboProductGender.Product_Gender_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id                        WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail INNER JOIN                           (SELECT    tblPurchaseOrderDetail.po_detail_id, product_item_id, tblPurchaseOrderDetail.Product_Unit_Price, po_qty, supplier_id, tblPurchaseOrders.po_inv_level AS [Inv Level],              tblPurchaseOrderDetail.SaleTax, tblPurchaseOrderDetail.Net_Unit_Rate, tblPurchaseOrderDetail.Comments, tblPurchaseOrderDetail.product_retail_price, tblPurchaseOrderDetail.Purchase_factor, isnull(tblPurchaseOrderDetail.Product_Sampling,0) as Product_Sampling, isnull(tblPurchaseOrderDetail.Product_Scheme,0) as Product_Scheme,isnull(tblPurchaseOrderDetail.Total_ST_Amount,0) as Total_ST_Amount,isnull(tblPurchaseOrderDetail.Tax_At_Retail_Price,0) As Tax_At_Retail_Price            ,Purchase_Unit [PurchaseUnit],isnull(tblPurchaseOrderDetail.DiscPercent,0) as [DiscPerc], isnull(tblPurchaseOrderDetail.DiscValue,0) as [DiscValue], isnull(tblPurchaseOrderDetail.DiscTotal,0) as [DiscTotal], isnull(tblPurchaseOrderDetail.SalesTaxPercent,0) as SalesTaxPercent              FROM tblPurchaseOrders, tblPurchaseOrderDetail                             WHERE  tblPurchaseOrders.UserType ='" + UserType + "' and (tblPurchaseOrders.po_id = " + Conversions.ToString(PO_Id) + ") and tblPurchaseOrders.Shop_ID = " + Conversions.ToString(ShopID) + " AND tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id and tblPurchaseOrders.shop_id = tblPurchaseOrderDetail.shop_id and tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType) tblValues ON              tblDetail.Product_Item_ID = tblValues.product_item_id  ORDER BY  tblValues.po_detail_id ") : (text + "                                              dbo.tblDefProducts.item_name AS ProductName, dbo.tblDefSizes.field_name AS ProductSize,                                                dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,              dbo.tblDefProductPrice.product_price,dbo.cboProductGender.field_name as Manufaturer ,CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS Pur_Con_factor                        FROM          dbo.tblDefProducts LEFT JOIN                                               dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN                                               dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN                                               dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id LEFT JOIN                                               dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id LEFT OUTER JOIN                                               dbo.cboProductGender ON dbo.tblDefProducts.Gender = dbo.cboProductGender.Product_Gender_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id                        WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail INNER JOIN                           (SELECT    tblPurchaseOrderDetail.po_detail_id, product_item_id, tblPurchaseOrderDetail.Product_Unit_Price, po_qty, supplier_id, tblPurchaseOrders.po_inv_level AS [Inv Level],              tblPurchaseOrderDetail.SaleTax, tblPurchaseOrderDetail.Net_Unit_Rate, tblPurchaseOrderDetail.Comments, tblPurchaseOrderDetail.product_retail_price, tblPurchaseOrderDetail.Purchase_factor,isnull(tblPurchaseOrderDetail.Tax_At_Retail_Price,0) As Tax_At_Retail_Price             ,Purchase_Unit [Purchase Unit]             FROM tblPurchaseOrders, tblPurchaseOrderDetail                             WHERE      (tblPurchaseOrders.po_id = " + Conversions.ToString(PO_Id) + ") AND tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id) tblValues ON              tblDetail.Product_Item_ID = tblValues.product_item_id  ORDER BY  tblDetail.Combinition "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["FOC"].Expression = "isnull(Sampling,0) + isnull(Scheme,0)";
			dataTable.Columns["Total Qty"].Expression = "isnull([PO Qty],0) + (isnull(FOC,0) / isnull([Purchase Factor],1))";
			dataTable.Columns["Unit Qty"].Expression = "isnull([Total Qty],0) * isnull([Purchase Factor],1)";
			dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0) / iif([Unit Qty] = 0, 1, isnull([Unit Qty],1))";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				dataTable.Columns["Amount"].Expression = "(isnull([PO Qty],0) * isnull([Unit Rate],0)) + Total_ST_Amt -  isnull([DiscTotal],0)";
			}
			else
			{
				dataTable.Columns["Amount"].Expression = "(isnull([PO Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0))";
			}
			dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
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

	public object GetInTransitQty(int Product_Item_ID, int Shop_ID = 0)
	{
		double num3 = default(double);
		object result;
		try
		{
			double num = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!DatalogEntery) ? ("SELECT   isnull(SUM(tblPurchaseOrderDetail.po_qty),0) AS OrderQty, tblPurchaseOrders.po_type  FROM         tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id   WHERE     (tblPurchaseOrders.status = '1') And (tblPurchaseOrders.Shop_id = " + Conversions.ToString(Shop_ID) + ")    AND (tblPurchaseOrderDetail.product_item_id = " + Conversions.ToString(Product_Item_ID) + ")    GROUP BY tblPurchaseOrderDetail.product_item_id ,tblPurchaseOrders.po_type") : ("SELECT   isnull(SUM(tblPurchaseOrderDetail.po_qty),0) AS OrderQty  FROM         tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id and tblPurchaseOrders.Shop_ID = tblPurchaseOrderDetail.Shop_ID AND tblPurchaseOrders.UserType=tblPurchaseOrderDetail.UserType  WHERE     (tblPurchaseOrders.status = '1') AND (tblPurchaseOrderDetail.product_item_id = " + Conversions.ToString(Product_Item_ID) + ")   AND (tblPurchaseOrders.shop_id=" + Conversions.ToString(Shop_ID) + ")   GROUP BY tblPurchaseOrderDetail.product_item_id"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
			double num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: DatalogEntery ? ("  SELECT   isnull(SUM(tblProductionInventory.transfer_quantity/isnull(purchase_factor,1)),0) AS ReceivedQty  FROM      tblProductionInventory  WHERE     (Batch_No IN   (SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No     FROM         tblSupplierInvoice INNER JOIN    tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id  and  tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id      INNER JOIN tblPurchaseOrders ON  tblSupplierInvoice.po_id = tblPurchaseOrders.po_id AND tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id      AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shop_ID) + ")   UNION   SELECT     batch_no   FROM         tblSupplierInvoice   INNER JOIN          tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id      AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shop_ID) + ")))  AND (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")   AND shop_id=" + Conversions.ToString(Shop_ID) + "     GROUP BY Product_Item_ID   ") : ("  SELECT   isnull(SUM(tblProductionInventory.transfer_quantity/isnull(purchase_factor,1)),0) AS ReceivedQty  FROM      tblProductionInventory  WHERE     (tblProductionInventory.Batch_No IN ((SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No   FROM         tblSupplierInvoice INNER JOIN  tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id   WHERE     (tblSupplierInvoice.po_id IN  (SELECT     tblPurchaseOrders.po_id   FROM          tblPurchaseOrders   WHERE      (tblPurchaseOrders.status = '1')  AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shop_ID) + ")    ))  UNION   (SELECT     tblSupplierInvoice.batch_no FROM         tblSupplierInvoice   WHERE     (tblSupplierInvoice.po_id IN  (SELECT     tblPurchaseOrders.po_id   FROM          tblPurchaseOrders   WHERE      (tblPurchaseOrders.status = '1')  AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shop_ID) + ")    )))))) AND (tblProductionInventory.Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  GROUP BY tblProductionInventory.Product_Item_ID "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
			num3 = num - num2;
			if (num3 < 0.0)
			{
				num3 = 0.0;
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
			result = num3;
		}
		return result;
	}

	public static double GetPONo(string UserType, short ShopID = 0)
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
		try
		{
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: flag ? (" Select (isNull(max(po_no), 0) + 1) As NextPoNo from tblPurchaseOrders  where shop_id = " + Conversions.ToString((int)ShopID) + " and UserType ='" + UserType + "'") : "Select (isNull(max(po_no), 0) + 1) As NextPoNo from tblPurchaseOrders ", connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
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

	public static double GetTempPONo(string UserType, SqlTransaction trans, short ShopID = 0)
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
		try
		{
			string commandText = (flag ? (" Select (isNull(max(po_no), 0) + 1) As NextPoNo from tblTempPurchaseOrders  where shop_id = " + Conversions.ToString((int)ShopID) + "  and UserType ='" + UserType + "'") : "Select (isNull(max(po_no), 0) + 1) As NextPoNo from tblTempPurchaseOrders ");
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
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

	public bool ChangePOStatus(int PoID, string strStatus, int shopid = 0, string UserType = "Shop")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = (DatalogEntery ? ("update tblPurchaseOrders set status ='" + strStatus + "'  where (po_id = '" + Conversions.ToString(PoID) + "') and shop_id = " + Conversions.ToString(shopid) + " and UserType ='" + UserType + "'") : ("update tblPurchaseOrders set status ='" + strStatus + "'  where (po_id = '" + Conversions.ToString(PoID) + "')"));
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "UPDATE";
			activityLog.SQL = text;
			activityLog.TableName = "tblPurchaseOrders";
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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

	private void UpdatePOMatrixDetail(PurchaseOrder objPO, SqlTransaction trans)
	{
		try
		{
			string text = (DatalogEntery ? ("DELETE FROM tblPurchaseOrderDetail  WHERE po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("DELETE FROM tblPurchaseOrderDetail  WHERE po_id = " + Conversions.ToString(objPO.po_id)));
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "DELETE";
			objPO.ActivityLog.TableName = "tblPurchaseOrderDetail";
			objPO.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
			AddDetail(objPO, trans);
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

	private void Update(PurchaseOrder objPO, SqlTransaction trans)
	{
		try
		{
			string text = (DatalogEntery ? ("UPDATE tblPurchaseOrders SET    po_date= '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "',    supplier_id= " + Conversions.ToString(objPO.supplier_id) + ",    status=  '" + Conversions.ToString(objPO.status) + "',   comments= '" + objPO.comments.Trim().Replace("'", "''") + "',    Delivery_Date= '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "',    Destination_address= '" + objPO.Destination_address.Trim().Replace("'", "''") + "',    po_ref_no= '" + objPO.po_ref_no.Trim().Replace("'", "''") + "',    shop_id=" + Conversions.ToString(objPO.shop_id) + "   Where po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("UPDATE tblPurchaseOrders SET    po_date= '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "',    supplier_id= " + Conversions.ToString(objPO.supplier_id) + ",    status=  '" + Conversions.ToString(objPO.status) + "',   comments= '" + objPO.comments.Trim().Replace("'", "''") + "',    Delivery_Date= '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "',    Destination_address= '" + objPO.Destination_address.Trim().Replace("'", "''") + "',    po_ref_no= '" + objPO.po_ref_no.Trim().Replace("'", "''") + "',    shop_id=" + Conversions.ToString(objPO.shop_id) + "   Where po_id = " + Conversions.ToString(objPO.po_id)));
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			UpdatePOMatrixDetail(objPO, trans);
			objPO.ActivityLog.SQLType = "UPDATE";
			objPO.ActivityLog.TableName = "tblPurcaseOrder";
			objPO.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objPO.ActivityLog, trans);
			objPO.ActivityLog.FormAction = "Update";
			objPO.ActivityLog.RefType = "PO No.";
			objPO.ActivityLog.LogRef = Conversions.ToString(objPO.po_no);
			UtilityDAL.BuildActivityLog(objPO.ActivityLog, trans);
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

	public bool UpdatePoMtrix(PurchaseOrder objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Update(objPO, sqlTransaction);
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

	public void DelteTempTablePOPic(string PSCode, SqlTransaction trans)
	{
		try
		{
			string text = "DELETE FROM tblTempPOPic Where Pos_Code ='" + PSCode + "'";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "DELETE FROM tblTempPO Where Pos_Code ='" + PSCode + "'";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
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

	public void ADDTempPOPic(string strImagesPath, int POID, string POSCode, SqlTransaction trans, int ShopID, string UserType)
	{
		string strSql = ((!DatalogEntery) ? ("SELECT DISTINCT  tblDefProducts.Product_number,  '" + strImagesPath + "'+ tblDefProducts.Product_Thumbnail as Pic FROM         tblProductItem INNER JOIN                   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                  tblPurchaseOrderDetail ON tblProductItem.Product_Item_ID = tblPurchaseOrderDetail.product_item_id Where (tblPurchaseOrderDetail.po_id = " + Conversions.ToString(POID) + " ) ") : ("SELECT DISTINCT  tblDefProducts.Product_number,  '" + strImagesPath + "'+ tblDefProducts.Product_Thumbnail as Pic FROM         tblProductItem INNER JOIN                   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                  tblPurchaseOrderDetail ON tblProductItem.Product_Item_ID = tblPurchaseOrderDetail.product_item_id Where (tblPurchaseOrderDetail.po_id = " + Conversions.ToString(POID) + " ) and tblPurchaseOrderDetail.Shop_ID =" + Conversions.ToString(ShopID) + " and tblPurchaseOrderDetail.UserType ='" + UserType + "'"));
		DataTable dataTable = new DALReports().GetDataTable(strSql);
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		try
		{
			strSql = " INSERT INTO [tblTempPoPic] ([Product_Code] ,[Product_Pic]    ,[Pos_Code])    VALUES( @Code   , @Pic  , @POS )";
			SqlParameter[] array = new SqlParameter[3]
			{
				SQLHelper.CreateParameter("@Code", SqlDbType.NVarChar, null),
				SQLHelper.CreateParameter("@Pic", SqlDbType.Image, null),
				SQLHelper.CreateParameter("@POS", SqlDbType.NVarChar, POSCode)
			};
			foreach (DataRow row in dataTable.Rows)
			{
				array[0].Value = RuntimeHelpers.GetObjectValue(row["Product_Number"]);
				if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Pic"])) && File.Exists(Conversions.ToString(row["Pic"]))) ? true : false)
				{
					array[1].Value = global::Utility.Utility.ConvertImageToBinary(Image.FromFile(Conversions.ToString(row["Pic"])));
				}
				else
				{
					array[1] = null;
					array[1] = SQLHelper.CreateParameter("@Pic", SqlDbType.Image, null);
				}
				string commandText = strSql;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, array, ref RecrodAffected);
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

	public DataTable GetInvforAllShops(string strLevelType, string strSelectedShopIDs, string strMinusShopIDs = "", string Rounding = "U")
	{
		try
		{
			string text;
			string text2;
			string text3;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Rounding, "D", TextCompare: true) == 0)
			{
				text = "Floor(CONVERT(numeric(12,4),";
				text2 = ")";
				text3 = ")";
			}
			else
			{
				text = "";
				text2 = "";
				text3 = "";
			}
			string text4 = "SELECT     Product_Item_ID, SUM(isnull(InvLevels,0)) AS iL, case when (SUM(isnull(Qty,0)) < 0) then 0 else SUM(isnull(Qty,0)) end AS SInv  FROM         (SELECT     ISNULL(SUM(invLevel.inv_leve), 0) AS InvLevels, case when(ISNULL(SUM(sh.quantity), 0) < 0) then 0 else ISNULL(SUM(sh.quantity), 0) end    AS Qty, sh.Product_Item_ID, sh.shop_id, (CASE WHEN (isnull(SUM(invLevel.inv_leve),   0) - isNull(SUM(quantity/ CASE WHEN isnull(pur_con_factor,0) = 0 THEN 1 ELSE pur_con_factor END), 0) <= 0) THEN isnull(SUM(invLevel.inv_leve), 0) ELSE isNull(SUM(quantity/CASE WHEN isnull(pur_con_factor,0) = 0 THEN 1 ELSE pur_con_factor END), 0) END)    + (SUM(isnull(STInTrans.StrQty, 0))) ";
			text4 += " AS ShopInv ";
			text4 = text4 + " FROM          tblShopProductInventory AS sh INNER JOIN   tblProductItem ON sh.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN  (SELECT     CEILING(SUM(ISNULL(" + strLevelType + " , 0)/ CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END)) AS inv_leve, IB.Product_Item_ID, shop_id  FROM          tblDefProductInvLevelNBlock IB  INNER JOIN tblProductItem ON IB.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  GROUP BY IB.Product_Item_ID, shop_id) AS invLevel ON sh.shop_id = invLevel.shop_id AND   sh.Product_Item_ID = invLevel.Product_Item_ID LEFT OUTER JOIN  (SELECT     SUM(ISNULL(tblStrItems.dispatch_quantity, 0) / CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END) AS StrQty, tblStrItems.Product_Item_ID,  tblStrs.receive_shop_id  FROM          tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id   INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE      (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrs.receive_shop_id IN (" + strSelectedShopIDs + "))  GROUP BY tblStrItems.Product_Item_ID,  tblStrs.receive_shop_id) AS STInTrans ON STInTrans.Product_Item_ID = sh.Product_Item_ID and STInTrans.receive_shop_id = sh.shop_id";
			text4 = text4 + "   WHERE      (sh.shop_id IN (" + strSelectedShopIDs + "))   GROUP BY sh.shop_id, sh.Product_Item_ID) AS a  GROUP BY Product_Item_ID ORDER BY Product_Item_ID ";
			if (Strings.Len(strMinusShopIDs) > 0)
			{
				text4 = "Select M.Product_item_id, isnull(M.iL,0) as iL, " + text + "  case when (ISNULL(M.Sinv, 0) < 0) then 0 else ISNULL(M.Sinv, 0) end " + text2 + " + case when (ISNULL(W.WHQty, 0) < 0) then 0 else ISNULL(W.WHQty, 0) end " + text3 + " as SInv from  (SELECT     Product_Item_ID, SUM(InvLevels) AS iL, SUM(ShopInv) AS SInv  FROM         (SELECT     SUM(ISNULL(invLevel.inv_leve, 0)) AS InvLevels, case when(ISNULL(SUM(sh.quantity), 0) < 0) then 0 else ISNULL(SUM(sh.quantity), 0) end    AS Qty, sh.Product_Item_ID, sh.shop_id, (CASE WHEN (isnull(SUM(invLevel.inv_leve), 0) - isNull(SUM(case when(quantity<0) then 0 else quantity end / CASE WHEN isnull(pur_con_factor, 0) = 0 THEN 1 ELSE pur_con_factor END), 0)   <= 0) THEN isnull(SUM(invLevel.inv_leve), 0) ELSE isNull(SUM(case when(quantity<0) then 0 else quantity end / CASE WHEN isnull(pur_con_factor, 0) = 0 THEN 1 ELSE pur_con_factor END), 0)   END) + SUM(ISNULL(STInTrans.StrQty, 0))   AS ShopInv  FROM          tblShopProductInventory AS sh INNER JOIN  tblProductItem ON sh.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN  (SELECT     CEILING(SUM(ISNULL(" + strLevelType + ", 0)/ CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END)) AS inv_leve, IB.Product_Item_ID, shop_id  FROM          tblDefProductInvLevelNBlock IB  INNER JOIN tblProductItem ON IB.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  GROUP BY IB.Product_Item_ID, shop_id) AS invLevel ON sh.shop_id = invLevel.shop_id AND   sh.Product_Item_ID = invLevel.Product_Item_ID LEFT OUTER JOIN  (SELECT     SUM(ISNULL(tblStrItems.dispatch_quantity, 0)/ CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END) AS StrQty, tblStrItems.Product_Item_ID, tblStrs.receive_shop_id  FROM          tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id  INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE      (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrs.receive_shop_id IN (" + strSelectedShopIDs + "))  GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) AS STInTrans ON STInTrans.Product_Item_ID = sh.Product_Item_ID AND   STInTrans.receive_shop_id = sh.shop_id  WHERE      (sh.shop_id IN (" + strSelectedShopIDs + "))  GROUP BY sh.shop_id, sh.Product_Item_ID) AS a  GROUP BY Product_Item_ID) M  left outer join   (SELECT     Wsh.Product_Item_ID, ISNULL(Wsh.quantity, 0) / CASE WHEN pur_con_factor = 0 THEN 1 ELSE pur_con_factor END AS WHQty  FROM          tblShopProductInventory AS Wsh INNER JOIN  tblProductItem ON Wsh.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE      (Wsh.shop_id IN (" + strMinusShopIDs + "))) W on M.Product_Item_ID = W.Product_Item_ID  order by m.Product_Item_ID ";
			}
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(text4);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetStoreInventory(int ShopID)
	{
		try
		{
			string strSql = " SELECT     isNull(SUM(quantity), 0) AS Qty,Product_Item_ID FROM  tblShopProductInventory  WHERE  (shop_id = " + Conversions.ToString(ShopID) + ") Group by Product_Item_ID order by Product_Item_ID ";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetStoreInventorySession(int ShopID, string SessionID)
	{
		try
		{
			string strSql = " SELECT     isNull(SUM(tblShopProductInventory.quantity), 0) AS Qty,Product_Item_ID FROM  tblShopProductInventory  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + SessionID + "  )) and shopid=" + Conversions.ToString(ShopID) + ") s on s.productitemid=tblShopProductInventory.product_item_id\tand\ts.shopid=tblShopProductInventory.shop_id  WHERE  (tblShopProductInventory.shop_id = " + Conversions.ToString(ShopID) + ")  Group by tblShopProductInventory.Product_Item_ID order by tblShopProductInventory.Product_Item_ID ";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetProductInformation(bool Group)
	{
		try
		{
			string text = "SELECT     TOP 100 PERCENT 0 AS [PODetailID], tblProductItem.Product_Item_ID AS [Product Item ID], ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS [Product Code], ") : (text + " dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code AS [Product Code], "));
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				gintQtyRound = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				text = text + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As ProductNRate,  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Inv Level], CONVERT( NUMERIC(12," + Conversions.ToString(gintQtyRound) + "),0) As [Shop Inv], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [PO Intransit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [STR Intransit], tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Order Qty], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As [Amount],0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments, cboProductGender.field_name as Manufaturer,  CASE isnull(tblDefProducts.Pur_Con_factor,0)  WHEN 0 THEN 1  ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor],  ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID]  , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  FROM         tblDefProducts LEFT OUTER JOIN  cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN    tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN   cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  WHERE     (tblDefProductPrice.end_date IS NULL)  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ";
			}
			else
			{
				int gintQtyRound2 = global::Utility.Utility.gintQtyRound;
				gintQtyRound2 = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				text = text + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As ProductNRate,  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Inv Level], CONVERT( NUMERIC(12," + Conversions.ToString(gintQtyRound2) + "),0) As [Shop Inv], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [PO Intransit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [STR Intransit],tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Order Qty], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As [Amount] , 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty],'' AS Comments,  cboProductGender.field_name as Manufaturer, CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor],  ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID]  , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  FROM         tblDefProducts LEFT OUTER JOIN  cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN    tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN   cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  WHERE     (tblDefProductPrice.end_date IS NULL)  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ";
			}
			DataTable dataTable = new DALReports().GetDataTable(text);
			dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
				}
				else
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				ProjectData.ClearProjectError();
			}
			return dataTable;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public DataTable GetProductInformationSession(bool Group, string sessionIds)
	{
		try
		{
			string text = "SELECT     TOP 100 PERCENT 0 AS [PODetailID], tblProductItem.Product_Item_ID AS [Product Item ID], ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS [Product Code], ") : (text + " dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code AS [Product Code], "));
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				gintQtyRound = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				text = text + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), s.cost) As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As ProductNRate,  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Inv Level], CONVERT( NUMERIC(12," + Conversions.ToString(gintQtyRound) + "),0) As [Shop Inv], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [PO Intransit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [STR Intransit], tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Order Qty], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As [Amount] , 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments, cboProductGender.field_name as Manufaturer,  CASE isnull(tblDefProducts.Pur_Con_factor,0)  WHEN 0 THEN 1  ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor],  ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID]  , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  FROM         tblDefProducts LEFT OUTER JOIN  cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN    tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN   cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join (select distinct productitemid, shopid, max(isnull(CostPrice,0)) as Cost from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) group by productitemid, shopid) s  on s.productitemid=tblProductItem.product_item_id WHERE     (tblDefProductPrice.end_date IS NULL)  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ";
			}
			else
			{
				int gintQtyRound2 = global::Utility.Utility.gintQtyRound;
				gintQtyRound2 = ((global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2);
				text = text + "      tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color, ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),s.cost) As [Unit Rate], ISNULL(tblDefProducts.Sale_Tax , 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal],   CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As ProductNRate,  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Inv Level], CONVERT( NUMERIC(12," + Conversions.ToString(gintQtyRound2) + "),0) As [Shop Inv], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [PO Intransit],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [STR Intransit],tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Order Qty], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),0) As [Amount] , 0 as [Sampling] , 0 as [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty] , '' AS Comments,  cboProductGender.field_name as Manufaturer, CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor],  ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code], 0 AS [Supplier ID]  , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  FROM         tblDefProducts LEFT OUTER JOIN  cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN    tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN   cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join (select distinct productitemid, shopid, max(isnull(CostPrice,0)) as Cost from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) group by productitemid, shopid) s  on s.productitemid=tblProductItem.product_item_id WHERE     (tblDefProductPrice.end_date IS NULL)  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ";
			}
			DataTable dataTable = new DALReports().GetDataTable(text);
			dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
				}
				else
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				ProjectData.ClearProjectError();
			}
			return dataTable;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public DataTable GetSTRIntQTY(int ShopID)
	{
		try
		{
			string strSql = " SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty,tblStrItems.product_item_id FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') and  tblStrs.receive_shop_id =  " + Conversions.ToString(ShopID) + " Group by tblStrItems.product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetSTRIntQTYSession(int ShopID, string sessionIds)
	{
		try
		{
			string strSql = " SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty,tblStrItems.product_item_id FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid=" + Conversions.ToString(ShopID) + ") s on s.productitemid=tblStrItems.product_item_id\tand\ts.shopid=tblStrs.receive_shop_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited')  and  tblStrs.receive_shop_id =  " + Conversions.ToString(ShopID) + " Group by tblStrItems.product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetInventoryLevel(string strLevelType, int Shopid)
	{
		try
		{
			string strSql = " SELECT     isNull(SUM(" + strLevelType + "), 0) AS inv_leve,product_item_id  FROM tblDefProductInvLevelNBlock  WHERE  (shop_id = " + Conversions.ToString(Shopid) + ") Group by product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetInventoryLevelSession(string strLevelType, int Shopid, string sessionID)
	{
		try
		{
			string strSql = " SELECT     isNull(SUM(" + strLevelType + "), 0) AS inv_leve,product_item_id  FROM tblDefProductInvLevelNBlock  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionID + "  )) and shopid=" + Conversions.ToString(Shopid) + ") s on s.productitemid=tblDefProductInvLevelNBlock.product_item_id\tand\ts.shopid=tblDefProductInvLevelNBlock.shop_id  WHERE  (shop_id = " + Conversions.ToString(Shopid) + ")  Group by product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetSaleQty(string WhereString, string Shopids, DateTime fromdate, DateTime todate, Day WeekDay, bool IsAvgSale, double IncreaseAvg)
	{
		try
		{
			string strSql;
			if (!IsAvgSale)
			{
				strSql = " SELECT      Sum(tblSalesLineItems.qty),tblDefProductPrice.product_item_id  FROM         tblSalesLineItems INNER JOIN  tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON   tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE " + WhereString + " and (tblDefProducts.status = 1)  And tblSales.shop_id in (" + Shopids + ") and sale_date Between '" + Strings.Format(Conversions.ToDate(Conversions.ToString(fromdate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt") + "' and  '" + Strings.Format(Conversions.ToDate(Conversions.ToString(todate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt") + "'  Group by tblDefProductPrice.product_item_id ";
			}
			else
			{
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT AVG(QTY)", Interaction.IIf(IncreaseAvg != 0.0, " +  (Avg(qty) * " + Conversions.ToString(IncreaseAvg / 100.0) + ")", "")), " , Product_Item_ID FROM ("), " SELECT   Sum(tblSalesLineItems.qty ) as Qty ,tblDefProductPrice.product_item_id , CONVERT(DATETIME, CONVERT(VARCHAR , LEFT(SALE_dATE,11),102),102) AS DATE "), " FROM         tblSalesLineItems INNER JOIN "), " tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN "), " tblDefProducts INNER JOIN "), " tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN "), " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON  "), " tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID "), " WHERE "), WhereString), " and (tblDefProducts.status = 1) "), " And tblSales.shop_id in ("), Shopids), ") and sale_date Between '"), Strings.Format(Conversions.ToDate(Conversions.ToString(fromdate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt")), "' and  '"), Strings.Format(Conversions.ToDate(Conversions.ToString(todate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt")), "' "));
				if (WeekDay != Day.Default)
				{
					strSql = strSql + " and datename(dw, sale_date) =  '" + WeekDay.ToString() + "'";
				}
				strSql += " Group by tblDefProductPrice.product_item_id , CONVERT(DATETIME, CONVERT(VARCHAR , LEFT(SALE_dATE,11),102),102))a   group by Product_Item_ID ";
			}
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetAvgSalesBaseQty(string WhereString, double SaleDays, DateTime todate, double InvDays)
	{
		try
		{
			string strSql = " SELECT      (Sum(tblSalesLineItems.qty)/" + Conversions.ToString(SaleDays) + ") * " + Conversions.ToString(InvDays) + ",tblDefProductPrice.product_item_id  FROM         tblSalesLineItems INNER JOIN  tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id INNER JOIN  tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON   tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE " + WhereString + " and (tblDefProducts.status = 1)  and sale_date Between '" + Strings.Format(Conversions.ToDate(Conversions.ToString(DateTime.Now.Date.AddDays(SaleDays * -1.0)) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt") + "' and  '" + Strings.Format(Conversions.ToDate(Conversions.ToString(todate.Date.AddDays(-1.0)) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt") + "'  Group by tblDefProductPrice.product_item_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetWeightedProductPrice(int ShopId)
	{
		try
		{
			string strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" select distinct tblProductItem.product_item_id,   case when (Cost is not null and Cost <> 0.0) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end when (Cost is null or  Cost  = 0.0) and (POD.Product_Unit_Price is not null) then POD.Product_Unit_Price  when (Cost is null or  Cost  = 0.0 and POD.Product_Unit_Price is null)  then  case when(Pur_Con_factor is null or Pur_Con_Factor = 0 ) then (isnull(tblproductitem.avg_cost_price,0)) else  (isNull(tblProductItem.Avg_Cost_Price, 0) * Pur_Con_Factor) end   End  CostRate from ( \tselect * from( \t\tSELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  \t\tdbo.tblProductionInventory.Product_Item_ID,   \t\tIsnull(dbo.tblProductionInventory.Gross_Unit_Price,0)/Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost \t\tFROM         dbo.tblSupplierInvoice INNER JOIN                      dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND       dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No      inner Join \t((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,    dbo.tblProductionInventory.Product_Item_ID \tFROM         dbo.tblSupplierInvoice INNER JOIN                  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No \tWhere tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and  \ttblProductionInventory.batch_type = 'Purchase' \tGROUP BY dbo.tblProductionInventory.Product_Item_ID) \t) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and   tblProductionInventory.batch_type <> 'Return'  GROUP BY dbo.tblProductionInventory.Product_Item_ID,   dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  Right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  left outer join (select Ps.Product_item_id, Product_Unit_Price from tblpurchaseorderdetail PD  inner join tblpurchaseorders on tblpurchaseorders.PO_ID = PD.PO_ID and tblpurchaseorders.shop_id=pd.shop_id           inner Join  (select product_item_id, max(po.po_date) DD, PO.Shop_id from tblpurchaseorders po inner join tblpurchaseorderdetail pod on po.po_id= pod.po_id  and po.shop_id  = pod.shop_id   where PO.Shop_id = " + Conversions.ToString(ShopId) + " group by product_item_id,PO.Shop_id  ) Ps on PD.product_item_id = ps.product_item_id  and tblpurchaseorders.po_date = ps.dd and tblpurchaseorders.shop_id=ps.shop_id  where tblpurchaseorders.shop_id = " + Conversions.ToString(ShopId) + ") POD on tblproductItem.product_item_id = POD.product_item_id  inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID ") : (" select distinct tblProductItem.product_item_id,   case when (Cost is not null and Cost <> 0.0) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end when (Cost is null or  Cost  = 0.0) and (POD.Product_Unit_Price is not null) then POD.Product_Unit_Price  when (Cost is null or  Cost  = 0.0 and POD.Product_Unit_Price is null)  then  case when(Pur_Con_factor is null or Pur_Con_Factor = 0 ) then (isnull(tblproductitem.avg_cost_price,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + ") else  (isNull(tblProductItem.Avg_Cost_Price, 0) * Pur_Con_Factor * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + ") end   End  CostRate from ( \tselect * from( \t\tSELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  \t\tdbo.tblProductionInventory.Product_Item_ID,   \t\tIsnull(dbo.tblProductionInventory.Gross_Unit_Price,0) /Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost \t\tFROM         dbo.tblSupplierInvoice INNER JOIN                      dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND       dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No      inner Join \t((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,    dbo.tblProductionInventory.Product_Item_ID \tFROM         dbo.tblSupplierInvoice INNER JOIN                  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No \tWhere tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and  \ttblProductionInventory.batch_type = 'Purchase' \tGROUP BY dbo.tblProductionInventory.Product_Item_ID) \t) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and   tblProductionInventory.batch_type <> 'Return'  GROUP BY dbo.tblProductionInventory.Product_Item_ID,   dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  Right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  left outer join (select Ps.Product_item_id, Product_Unit_Price from tblpurchaseorderdetail PD  inner join tblpurchaseorders on tblpurchaseorders.PO_ID = PD.PO_ID and tblpurchaseorders.shop_id=pd.shop_id           inner Join  (select product_item_id, max(po.po_date) DD, PO.Shop_id from tblpurchaseorders po inner join tblpurchaseorderdetail pod on po.po_id= pod.po_id  and po.shop_id  = pod.shop_id   where PO.Shop_id = " + Conversions.ToString(ShopId) + " group by product_item_id,PO.Shop_id  ) Ps on PD.product_item_id = ps.product_item_id  and tblpurchaseorders.po_date = ps.dd and tblpurchaseorders.shop_id=ps.shop_id  where tblpurchaseorders.shop_id = " + Conversions.ToString(ShopId) + ") POD on tblproductItem.product_item_id = POD.product_item_id  inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID "));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetWeightedProductPriceSession(int ShopId, string sessionId)
	{
		try
		{
			string strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" select distinct tblProductItem.product_item_id,   case when (Cost is not null and Cost <> 0.0) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end when (Cost is null or  Cost  = 0.0) and (POD.Product_Unit_Price is not null) then POD.Product_Unit_Price  when (Cost is null or  Cost  = 0.0 and POD.Product_Unit_Price is null)  then  case when(Pur_Con_factor is null or Pur_Con_Factor = 0 ) then (isnull(tblproductitem.avg_cost_price,0)) else  (isNull(tblProductItem.Avg_Cost_Price, 0) * Pur_Con_Factor) end   End  CostRate from ( \tselect * from( \t\tSELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  \t\tdbo.tblProductionInventory.Product_Item_ID,   \t\tIsnull(dbo.tblProductionInventory.Gross_Unit_Price,0)/Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost \t\tFROM         dbo.tblSupplierInvoice INNER JOIN                      dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND       dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tand\ts.shopid=tblProductionInventory.shop_id      inner Join \t((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,    dbo.tblProductionInventory.Product_Item_ID \tFROM         dbo.tblSupplierInvoice INNER JOIN                  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tand\ts.shopid=tblProductionInventory.shop_id \tWhere tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and  \ttblProductionInventory.batch_type = 'Purchase' \tGROUP BY dbo.tblProductionInventory.Product_Item_ID) \t) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and   tblProductionInventory.batch_type <> 'Return'  GROUP BY dbo.tblProductionInventory.Product_Item_ID,   dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  Right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  left outer join (select Ps.Product_item_id, Product_Unit_Price from tblpurchaseorderdetail PD  inner join tblpurchaseorders on tblpurchaseorders.PO_ID = PD.PO_ID and tblpurchaseorders.shop_id=pd.shop_id           inner Join  (select product_item_id, max(po.po_date) DD, PO.Shop_id from tblpurchaseorders po inner join tblpurchaseorderdetail pod on po.po_id= pod.po_id  and po.shop_id  = pod.shop_id  Inner join tblsessiondetail on tblsessiondetail.productitemid=pod.product_item_id   where PO.Shop_id = " + Conversions.ToString(ShopId) + " and sessionid in (" + sessionId + ") group by product_item_id,PO.Shop_id  ) Ps on PD.product_item_id = ps.product_item_id  and tblpurchaseorders.po_date = ps.dd and tblpurchaseorders.shop_id=ps.shop_id  Inner join tblsessiondetail on tblsessiondetail.productitemid=PD.product_item_id   where tblpurchaseorders.shop_id = " + Conversions.ToString(ShopId) + " and sessionid in (" + sessionId + ")) POD on tblproductItem.product_item_id = POD.product_item_id  inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblproductitem.product_item_id") : (" select distinct tblProductItem.product_item_id,   case when (Cost is not null and Cost <> 0.0) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end when (Cost is null or  Cost  = 0.0) and (POD.Product_Unit_Price is not null) then POD.Product_Unit_Price  when (Cost is null or  Cost  = 0.0 and POD.Product_Unit_Price is null)  then  case when(Pur_Con_factor is null or Pur_Con_Factor = 0 ) then (isnull(tblproductitem.avg_cost_price,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + ") else  (isNull(tblProductItem.Avg_Cost_Price, 0) * Pur_Con_Factor * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + ") end   End  CostRate from ( \tselect * from( \t\tSELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  \t\tdbo.tblProductionInventory.Product_Item_ID,   \t\tIsnull(dbo.tblProductionInventory.Gross_Unit_Price,0) /Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost \t\tFROM         dbo.tblSupplierInvoice INNER JOIN                      dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND       dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No   inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tand\ts.shopid=tblProductionInventory.shop_id      inner Join \t((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,    dbo.tblProductionInventory.Product_Item_ID \tFROM         dbo.tblSupplierInvoice INNER JOIN                  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No   inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tand\ts.shopid=tblProductionInventory.shop_id \tWhere tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and  \ttblProductionInventory.batch_type = 'Purchase'  \tGROUP BY dbo.tblProductionInventory.Product_Item_ID) \t) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblSupplierInvoice.shop_id = " + Conversions.ToString(ShopId) + " and   tblProductionInventory.batch_type <> 'Return'   GROUP BY dbo.tblProductionInventory.Product_Item_ID,   dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  Right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  left outer join (select Ps.Product_item_id, Product_Unit_Price from tblpurchaseorderdetail PD  inner join tblpurchaseorders on tblpurchaseorders.PO_ID = PD.PO_ID and tblpurchaseorders.shop_id=pd.shop_id           inner Join  (select product_item_id, max(po.po_date) DD, PO.Shop_id from tblpurchaseorders po inner join tblpurchaseorderdetail pod on po.po_id= pod.po_id  and po.shop_id  = pod.shop_id Inner join tblsessiondetail on tblsessiondetail.productitemid=pod.product_item_id  where PO.Shop_id = " + Conversions.ToString(ShopId) + " and sessionid in (" + sessionId + ") group by product_item_id,PO.Shop_id  ) Ps on PD.product_item_id = ps.product_item_id  and tblpurchaseorders.po_date = ps.dd and tblpurchaseorders.shop_id=ps.shop_id Inner join tblsessiondetail on tblsessiondetail.productitemid=PD.product_item_id   where tblpurchaseorders.shop_id = " + Conversions.ToString(ShopId) + " and sessionid in (" + sessionId + ")) POD on tblproductItem.product_item_id = POD.product_item_id  inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(ShopId) + ") s on s.productitemid=tblproductitem.product_item_id"));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOInterQty(int Shopid)
	{
		try
		{
			string strSql = ((!DatalogEntery) ? (" Select a.OrderQty - isnull(b.ReceivedQty,0) as IntrQty,a.Product_Item_ID  From    (SELECT   isnull(SUM(tblPurchaseOrderDetail.po_qty),0) AS OrderQty , tblPurchaseOrderDetail.Product_Item_ID    FROM         tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id    WHERE     (tblPurchaseOrders.status = '1') And tblPurchaseOrders.Shop_id = " + Conversions.ToString(Shopid) + "    Group by tblPurchaseOrderDetail.Product_Item_ID )  a Left Outer join (    SELECT   isnull(SUM(tblProductionInventory.transfer_quantity),0) AS ReceivedQty,tblProductionInventory.Product_Item_ID  FROM tblProductionInventory    WHERE     (tblProductionInventory.Batch_No IN ((SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No    FROM         tblSupplierInvoice INNER JOIN  tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id    WHERE     (tblSupplierInvoice.po_id IN  (SELECT     tblPurchaseOrders.po_id   FROM          tblPurchaseOrders    WHERE      (tblPurchaseOrders.status = '1') And tblPurchaseOrders.Shop_id = " + Conversions.ToString(Shopid) + " ))  UNION   (SELECT     tblSupplierInvoice.batch_no FROM         tblSupplierInvoice    WHERE     (tblSupplierInvoice.po_id IN  (SELECT     tblPurchaseOrders.po_id   FROM          tblPurchaseOrders    WHERE      (tblPurchaseOrders.status = '1') And  tblPurchaseOrders.Shop_id = " + Conversions.ToString(Shopid) + " ))))))       Group by tblProductionInventory.Product_Item_ID  ) b on a.Product_Item_ID = b.Product_Item_ID ") : (" SELECT     a.OrderQty - isnull(b.ReceivedQty,0)  AS IntrQty, a.product_item_id   FROM         (SELECT     ISNULL(SUM(tblPurchaseOrderDetail.po_qty), 0) AS OrderQty, tblPurchaseOrderDetail.product_item_id      FROM          tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id AND   tblPurchaseOrders.Shop_ID = tblPurchaseOrderDetail.Shop_ID and    tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType  WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")     GROUP BY tblPurchaseOrderDetail.product_item_id) AS a left outer JOIN     (SELECT     ISNULL(SUM(transfer_quantity/isnull(purchase_factor,1)), 0) AS ReceivedQty, Product_Item_ID     FROM          tblProductionInventory      WHERE      (Batch_No IN      (SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No   FROM         tblSupplierInvoice INNER JOIN    tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id and    tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id  INNER JOIN   tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id       AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")      UNION   SELECT     tblSupplierInvoice.batch_no   FROM         tblSupplierInvoice INNER JOIN         tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id AND     tblPurchaseOrders.UserType = tblSupplierInvoice.UserType  WHERE     (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")))      AND shop_id=" + Conversions.ToString(Shopid) + "    GROUP BY Product_Item_ID) AS b ON a.product_item_id = b.Product_Item_ID   "));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOInterQtySession(int Shopid, string sessionId)
	{
		try
		{
			string strSql = ((!DatalogEntery) ? (" Select a.OrderQty - isnull(b.ReceivedQty,0) as IntrQty,a.Product_Item_ID  From    (SELECT   isnull(SUM(tblPurchaseOrderDetail.po_qty),0) AS OrderQty , tblPurchaseOrderDetail.Product_Item_ID    FROM         tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(Shopid) + ") s    on s.productitemid=tblPurchaseOrderDetail.product_item_id\tand\ts.shopid=tblPurchaseOrders.shop_id    WHERE     (tblPurchaseOrders.status = '1') And tblPurchaseOrders.Shop_id = " + Conversions.ToString(Shopid) + "    Group by tblPurchaseOrderDetail.Product_Item_ID )  a Left Outer join (    SELECT   isnull(SUM(tblProductionInventory.transfer_quantity),0) AS ReceivedQty,tblProductionInventory.Product_Item_ID  FROM tblProductionInventory   inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in(" + sessionId + "  )) and shopid=" + Conversions.ToString(Shopid) + ") s     on s.productitemid=tblproductioninventory.product_item_id\tand\ts.shopid=tblproductioninventory.shop_id       WHERE     (tblProductionInventory.Batch_No IN ((SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No    FROM         tblSupplierInvoice INNER JOIN  tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id    WHERE     (tblSupplierInvoice.po_id IN  (SELECT     tblPurchaseOrders.po_id   FROM          tblPurchaseOrders    WHERE      (tblPurchaseOrders.status = '1') And tblPurchaseOrders.Shop_id = " + Conversions.ToString(Shopid) + " ))  UNION   (SELECT     tblSupplierInvoice.batch_no FROM         tblSupplierInvoice    WHERE     (tblSupplierInvoice.po_id IN  (SELECT     tblPurchaseOrders.po_id   FROM          tblPurchaseOrders    WHERE      (tblPurchaseOrders.status = '1') And  tblPurchaseOrders.Shop_id = " + Conversions.ToString(Shopid) + " ))))))       Group by tblProductionInventory.Product_Item_ID  ) b on a.Product_Item_ID = b.Product_Item_ID ") : (" SELECT     a.OrderQty - isnull(b.ReceivedQty,0)  AS IntrQty, a.product_item_id   FROM         (SELECT     ISNULL(SUM(tblPurchaseOrderDetail.po_qty), 0) AS OrderQty, tblPurchaseOrderDetail.product_item_id      FROM          tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id AND   tblPurchaseOrders.Shop_ID = tblPurchaseOrderDetail.Shop_ID and    tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionId + "  )) and shopid=" + Conversions.ToString(Shopid) + ") s    on s.productitemid=tblPurchaseOrderDetail.product_item_id\tand\ts.shopid=tblPurchaseOrders.shop_id   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")    GROUP BY tblPurchaseOrderDetail.product_item_id) AS a left outer JOIN     (SELECT     ISNULL(SUM(transfer_quantity/isnull(purchase_factor,1)), 0) AS ReceivedQty, Product_Item_ID    FROM          tblProductionInventory     inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in(" + sessionId + "  )) and shopid=" + Conversions.ToString(Shopid) + ") s     on s.productitemid=tblproductioninventory.product_item_id\tand\ts.shopid=tblproductioninventory.shop_id       WHERE      (Batch_No IN      (SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No   FROM         tblSupplierInvoice INNER JOIN    tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id and    tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id  INNER JOIN   tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id       AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType   WHERE      (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")      UNION   SELECT     tblSupplierInvoice.batch_no   FROM         tblSupplierInvoice INNER JOIN         tblPurchaseOrders ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id AND tblPurchaseOrders.po_id = tblSupplierInvoice.po_id AND     tblPurchaseOrders.UserType = tblSupplierInvoice.UserType  WHERE     (tblPurchaseOrders.status = '1') AND (tblPurchaseOrders.shop_id = " + Conversions.ToString(Shopid) + ")))      AND shop_id=" + Conversions.ToString(Shopid) + "   GROUP BY Product_Item_ID) AS b ON a.product_item_id = b.Product_Item_ID   "));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static DataTable GetSpecialorderdetail(string strCondition = "", double shopid = 0.0, double orderid = 0.0)
	{
		try
		{
			string selectCommandText = default(string);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "masterSpecialorder", TextCompare: true) == 0)
			{
				selectCommandText = "select CONVERT(DATETIME , order_date) AS order_date,CONVERT(DATETIME , delivery_date) as delivery_date from tblSalesAdvanceOrders WHERE shop_id= " + Conversions.ToString(shopid) + "  AND sale_id =" + Conversions.ToString(orderid);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "detailSpecialorder", TextCompare: true) == 0)
			{
				selectCommandText = "  SELECT    0 AS [PODetailID], tblSalesLineItemsAdvanceOrders.Product_Item_Id AS [Product Item ID], tdp.Product_number + '-' + tds.field_code + '-' + tdc.field_code AS [Product Code],  tdp.item_name AS [Product Name], tds.field_name AS Size, tdc.field_name AS Color, ISNULL(cdt.field_name, N'Pcs') AS [Product Unit], tblSalesLineItemsAdvanceOrders.avg_Cost AS [Unit Rate],  ISNULL(tdp.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], CONVERT(NUMERIC(12, 2), tblSalesLineItemsAdvanceOrders.avg_Cost * ISNULL(tdp.Sale_Tax / 100, 0)  + tblSalesLineItemsAdvanceOrders.avg_Cost) AS ProductNRate,  CONVERT(NUMERIC(12, 1), 0) AS [Inv Level],CONVERT(NUMERIC(12, 1), 0) AS [Shop Inv], CONVERT(NUMERIC(20, 1), 0) AS [PO Intransit], CONVERT(NUMERIC(20, 1), 0) AS [STR Intransit],tblDefProductPrice.product_price AS [Product Price], 0.0 as [Margin%], CONVERT(NUMERIC(12, 1),tblSalesLineItemsAdvanceOrders.qty) AS [Order Qty] ,(tblSalesLineItemsAdvanceOrders.qty*tblSalesLineItemsAdvanceOrders.avg_Cost) As [Amount] ,0 as [Sampling] , 0 as [Scheme] , 0 as FOC,  CONVERT(NUMERIC(12, 1),tblSalesLineItemsAdvanceOrders.qty)  as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments,cboProductGender.field_name AS Manufaturer,  CASE tdp.Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE tdp.Pur_Con_factor END AS [Purchase Factor],   ISNULL(tdp.Other_Code, 0) AS [Supplier Code],0 AS [Supplier ID]  , 0.0 ST_Amt, 0.0 as Total_ST_Amt ,isnull(tdp.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  FROM         tblSalesLineItemsAdvanceOrders INNER JOIN        tblProductItem AS tpi ON tblSalesLineItemsAdvanceOrders.Product_Item_Id = tpi.Product_Item_ID LEFT OUTER JOIN        tblDefProducts AS tdp ON tpi.Product_ID = tdp.product_id LEFT OUTER JOIN        tblDefSizes AS tds ON tpi.Size_ID = tds.size_id LEFT OUTER JOIN        tblDefCombinitions AS tdc ON tpi.Combinition_id = tdc.combinition_id LEFT OUTER JOIN        cboDiscountTypes AS cdt ON tdp.Pur_Con_Unit = cdt.discount_type_id LEFT OUTER JOIN  \t  tblDefProductPrice ON tpi.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN  \t  cboProductGender ON tdp.Gender = cboProductGender.Product_Gender_ID   WHERE     (tblSalesLineItemsAdvanceOrders.shop_id = " + Conversions.ToString(shopid) + ") AND (tblSalesLineItemsAdvanceOrders.sale_id = " + Conversions.ToString(orderid) + ") and tblDefProductPrice.end_date is null ";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "detailSpecialorder", TextCompare: true) == 0)
			{
				dataTable.Columns["Unit Qty"].Expression = "isnull([Total Qty],0) * isnull([Purchase Factor],1)";
				dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0) / iif([Unit Qty] = 0, 1, isnull([Unit Qty],1))";
				dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
				try
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
					{
						dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
					}
					else
					{
						dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
					ProjectData.ClearProjectError();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt -  isnull([DiscTotal],0)";
				}
				else
				{
					dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0) )";
				}
				dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			}
			return dataTable;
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool IsBlockedforPO(int ProductItemID)
	{
		try
		{
			string selectCommandText = "SELECT * FROM tblProductsBlockedforPO WHERE Product_Item_Id IN ( " + Conversions.ToString(ProductItemID) + " )";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("BlockedForPO");
			sqlDataAdapter.Fill(dataTable);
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetTempPO()
	{
		try
		{
			string selectCommandText = (DatalogEntery ? "select  convert(varchar, po_id) +' '+ UserType as poid, po_id, convert(varchar(10), po_no) as po_no, Convert(varchar(11), po_date, 106) AS po_date, supplier_id, shop_id, UserType as [User Type]  from tblTempPurchaseOrders" : "select  po_id  as poid, po_id, convert(varchar(10), po_no) as po_no, Convert(varchar(11), po_date, 106) AS po_date, supplier_id, shop_id, '' as [User Type]  from tblTempPurchaseOrders");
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

	public object GetLineItemCount(string strProducts)
	{
		try
		{
			string selectCommandText = "Select Distinct(line_item_id) AS LineItem from tbldefProducts inner join tblproductitem on tblDefProducts.Product_Id=tblProductItem.Product_ID where tblproductitem.Product_Item_ID in (" + strProducts + ")";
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

	public DataTable GetTempPODetail(int po_id, int shop_id)
	{
		double num = 1.0;
		try
		{
			string text = "SELECT     TOP 100 PERCENT 0 AS [PODetailID],tblProductItem.Product_Item_ID AS [Product Item ID], ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS [Product Code], ") : (text + " case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], "));
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Right: (global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2, Left: Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(text + "    tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],", " tblTempPurchaseOrderDetail.Product_Unit_Price as [Unit Rate],  ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " (tblTempPurchaseOrderDetail.Product_Unit_Price * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + tblTempPurchaseOrderDetail.Product_Unit_Price) as  ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [Inv Level],CONVERT( NUMERIC(12,")), "),0) As [Shop Inv],   CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0)  As [PO Intransit], CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0)   As [STR Intransit], tblDefProductPrice.product_price * "), global::Utility.Utility.gBaseCurrency), " AS [Product Price], 0.0 as [Margin%], tblTempPurchaseOrderDetail.PO_Qty As [Order Qty], tblTempPurchaseOrderDetail.PO_Qty*tblTempPurchaseOrderDetail.Product_Unit_Price As [Amount] , isnull(tblTempPurchaseOrderDetail.Product_Sampling,0) [Sampling] , isnull(tblTempPurchaseOrderDetail.Product_Scheme,0) [Scheme] , 0 as FOC , 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments,cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code],tblTempPurchaseOrders.Supplier_Id AS [Supplier ID], tblTempPurchaseOrderDetail.Product_Item_id "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM tblTempPurchaseOrders Inner Join tblTempPurchaseOrderDetail on tblTempPurchaseOrderDetail.po_id= tblTempPurchaseOrders.po_id AND tblTempPurchaseOrderDetail.shop_id = tblTempPurchaseOrders.shop_id "), " INNER JOIN tblProductItem ON tblTempPurchaseOrderDetail.product_item_id = tblProductItem.Product_Item_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id Inner Join tblDefProducts On tblDefProducts.product_id = tblProductItem.Product_ID LEFT OUTER JOIN "), " cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id Left Outer Join "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id "), " Where tblTempPurchaseOrders.po_id="), po_id), " AND tblTempPurchaseOrders.shop_id="), shop_id), " AND (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			else
			{
				int gintQtyRound2 = global::Utility.Utility.gintQtyRound;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Right: (global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2, Left: Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(text + "    tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit],", " tblTempPurchaseOrderDetail.Product_Unit_Price as [Unit Rate],  ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax],  0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " (tblTempPurchaseOrderDetail.Product_Unit_Price * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + tblTempPurchaseOrderDetail.Product_Unit_Price) as  ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [Inv Level], CONVERT( NUMERIC(12,")), "),0) As [Shop Inv],  CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [PO Intransit], CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0)  As [STR Intransit], tblDefProductPrice.product_price  AS [Product Price], 0.0 as [Margin%], tblTempPurchaseOrderDetail.PO_Qty As [Order Qty], tblTempPurchaseOrderDetail.PO_Qty*tblTempPurchaseOrderDetail.Product_Unit_Price As [Amount] , isnull(tblTempPurchaseOrderDetail.Product_Sampling,0) [Sampling] , isnull(tblTempPurchaseOrderDetail.Product_Scheme,0) [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments,cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code],tblTempPurchaseOrders.Supplier_Id AS [Supplier ID], tblTempPurchaseOrderDetail.Product_Item_id "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM tblTempPurchaseOrders Inner Join tblTempPurchaseOrderDetail on tblTempPurchaseOrderDetail.po_id= tblTempPurchaseOrders.po_id AND tblTempPurchaseOrderDetail.shop_id = tblTempPurchaseOrders.shop_id "), " INNER JOIN tblProductItem ON tblTempPurchaseOrderDetail.product_item_id = tblProductItem.Product_Item_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id Inner Join tblDefProducts On tblDefProducts.product_id = tblProductItem.Product_ID LEFT OUTER JOIN "), " cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id Left Outer Join"), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id "), " Where tblTempPurchaseOrders.po_id="), po_id), " AND tblTempPurchaseOrders.shop_id="), shop_id), " AND (tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["FOC"].Expression = "isnull(Sampling,0) + isnull(Scheme,0) ";
			foreach (DataRow row in dataTable.Rows)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT case when (isnull(Pur_Con_Factor,1) = 0 ) then 1 else  isnull(Pur_Con_Factor,1) end  as ConFactor  FROM tbldefProducts inner join tblProductItem  on             tbldefProducts.Product_id = tblProductItem.Product_id          where(Product_Item_ID = ", row["Product_Item_id"]), ")"));
				DataRow dataRow2 = new DALReports().ReturnDataRow(text);
				if (dataRow2 != null)
				{
					num = Conversions.ToDouble(dataRow2[0]);
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT     isNull(SUM(quantity), 0) AS AvailableQty FROM  tblShopProductInventory  WHERE  (shop_id =" + Conversions.ToString(shop_id), ") AND (Product_Item_ID ="), row["Product_Item_id"]), ") "));
				double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null)));
				num2 /= num;
				row["Shop Inv"] = num2;
				double num3 = Conversions.ToDouble(GetInTransitQty(Conversions.ToInteger(row["Product_Item_id"]), shop_id));
				row["PO Intransit"] = num3;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrItems.Product_Item_ID =", row["Product_Item_id"]), ") "));
				double num4 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
				num4 /= num;
				row["STR Intransit"] = num4;
				row["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Order Qty"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["FOC"], num));
			}
			dataTable.AcceptChanges();
			dataTable.Columns["Unit Qty"].Expression = "isnull([Total Qty],0) * isnull([Purchase Factor],1)";
			dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0)/iif([Unit Qty]=0,1,isnull([Unit Qty],1))";
			dataTable.Columns.Remove("Product_Item_Id");
			dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
				}
				else
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt -  isnull([DiscTotal],0)";
			}
			else
			{
				dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0) )";
			}
			dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			return dataTable;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool DeleteTempPO(string Po_id, int Shop_id)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = (DatalogEntery ? ("DELETE FROM tblTempPurchaseOrderDetail  WHERE po_id in (" + Po_id + ") and shop_id = " + Conversions.ToString(Shop_id) + " and UserType ='HO'") : ("DELETE FROM tblTempPurchaseOrderDetail  WHERE po_id in (" + Po_id + ") and shop_id = " + Conversions.ToString(Shop_id)));
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblTempPurchaseOrderDetail";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = (DatalogEntery ? ("DELETE FROM tblTempPurchaseOrders  WHERE po_id in (" + Po_id + ") and shop_id = " + Conversions.ToString(Shop_id) + " and UserType ='HO'") : ("DELETE FROM tblTempPurchaseOrders  WHERE po_id in (" + Po_id + ") and shop_id = " + Conversions.ToString(Shop_id)));
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblTempPurchaseOrders";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			activityLog.FormAction = "Delete";
			activityLog.RefType = "PO ID.";
			activityLog.LogRef = Po_id;
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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

	public DataTable GetTempPOSDetail(string po_id, int shop_id)
	{
		double num = 1.0;
		try
		{
			string text = "SELECT     TOP 100 PERCENT 0 AS [PODetailID],tblProductItem.Product_Item_ID AS [Product Item ID], ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS [Product Code], ") : (text + " case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], "));
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				int gintQtyRound = global::Utility.Utility.gintQtyRound;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Right: (global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2, Left: Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(text + "    tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color, ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit], ", " tblTempPurchaseOrderDetail.Product_Unit_Price as [Unit Rate],  ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax], 0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " (tblTempPurchaseOrderDetail.Product_Unit_Price * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + tblTempPurchaseOrderDetail.Product_Unit_Price) as  ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [Inv Level],CONVERT( NUMERIC(12,")), "),0) As [Shop Inv],   CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0)  As [PO Intransit], CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0)   As [STR Intransit], tblDefProductPrice.product_price * "), global::Utility.Utility.gBaseCurrency), " AS [Product Price], 0.0 as [Margin%], Sum(tblTempPurchaseOrderDetail.PO_Qty) As [Order Qty], Sum(tblTempPurchaseOrderDetail.PO_Qty*tblTempPurchaseOrderDetail.Product_Unit_Price) As [Amount] , Sum(isnull(tblTempPurchaseOrderDetail.Product_Sampling,0)) [Sampling] , Sum(isnull(tblTempPurchaseOrderDetail.Product_Scheme,0)) [Scheme] , 0 as FOC , 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments,cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code],tblTempPurchaseOrders.Supplier_Id AS [Supplier ID], tblTempPurchaseOrderDetail.Product_Item_id "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM tblTempPurchaseOrders Inner Join tblTempPurchaseOrderDetail on tblTempPurchaseOrderDetail.po_id= tblTempPurchaseOrders.po_id AND tblTempPurchaseOrderDetail.shop_id = tblTempPurchaseOrders.shop_id "), " INNER JOIN tblProductItem ON tblTempPurchaseOrderDetail.product_item_id = tblProductItem.Product_Item_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id Inner Join tblDefProducts On tblDefProducts.product_id = tblProductItem.Product_ID LEFT OUTER JOIN "), " cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id Left Outer Join "), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id "), " Where tblTempPurchaseOrders.po_id in ("), po_id), ") AND tblTempPurchaseOrders.shop_id="), shop_id), " AND (tblDefProductPrice.end_date IS NULL) "), " Group BY tblProductItem.Product_Item_ID,tblDefProducts.Product_number,tbldeflineitems.isassortmentenabled,tblDefSizes.field_code,tblDefCombinitions.field_code "), " ,tblDefProducts.item_name,tblDefSizes.field_name, tblDefCombinitions.field_name,tblTempPurchaseOrderDetail.Product_Unit_Price,tblDefProducts.Sale_Tax,cboDiscountTypes.field_name,tblDefProductPrice.product_price "), " ,cboProductGender.field_name,tblDefProducts.Pur_Con_factor,tblDefProducts.Other_Code,tblTempPurchaseOrders.supplier_id, tblTempPurchaseOrderDetail.product_item_id,isnull(tblDefProducts.Tax_At_Retail_Price,0) "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			else
			{
				int gintQtyRound2 = global::Utility.Utility.gintQtyRound;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Right: (global::Utility.Utility.gintQtyRound >= 2) ? global::Utility.Utility.gintQtyRound : 2, Left: Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(text + "    tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color, ISNULL(cboDiscountTypes.field_name, N'Pcs') AS [Product Unit], ", " tblTempPurchaseOrderDetail.Product_Unit_Price as [Unit Rate],  ISNULL(tblDefProducts.Sale_Tax, 0) AS [Sales Tax],  0.0 As [DiscPerc], 0.0 As [DiscValue], 0.0 As [DiscTotal], "), " (tblTempPurchaseOrderDetail.Product_Unit_Price * (isNull(dbo.tblDefProducts.Sale_Tax / 100, 0)) + tblTempPurchaseOrderDetail.Product_Unit_Price) as  ProductNRate, "), " CONVERT( NUMERIC(12,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [Inv Level], CONVERT( NUMERIC(12,")), "),0) As [Shop Inv],  CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [PO Intransit], CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0)  As [STR Intransit], tblDefProductPrice.product_price  AS [Product Price], 0.0 as [Margin%], Sum(tblTempPurchaseOrderDetail.PO_Qty) As [Order Qty], Sum(tblTempPurchaseOrderDetail.PO_Qty*tblTempPurchaseOrderDetail.Product_Unit_Price) As [Amount] , Sum(isnull(tblTempPurchaseOrderDetail.Product_Sampling,0)) [Sampling] , Sum(isnull(tblTempPurchaseOrderDetail.Product_Scheme,0)) [Scheme] , 0 as FOC, 0.0 as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], '' AS Comments,cboProductGender.field_name as Manufaturer, "), " CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Purchase Factor], "), " ISNULL(tblDefProducts.Other_Code, 0) AS [Supplier Code],tblTempPurchaseOrders.Supplier_Id AS [Supplier ID], tblTempPurchaseOrderDetail.Product_Item_id "), " , 0.0 ST_Amt, 0.0 as Total_ST_Amt,isnull(tblDefProducts.Tax_At_Retail_Price,0) As Tax_At_Retail_Price "), " FROM tblTempPurchaseOrders Inner Join tblTempPurchaseOrderDetail on tblTempPurchaseOrderDetail.po_id= tblTempPurchaseOrders.po_id AND tblTempPurchaseOrderDetail.shop_id = tblTempPurchaseOrders.shop_id "), " INNER JOIN tblProductItem ON tblTempPurchaseOrderDetail.product_item_id = tblProductItem.Product_Item_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id Inner Join tblDefProducts On tblDefProducts.product_id = tblProductItem.Product_ID LEFT OUTER JOIN "), " cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id Left Outer Join"), " cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id "), " Where tblTempPurchaseOrders.po_id in ("), po_id), ") AND tblTempPurchaseOrders.shop_id="), shop_id), " AND (tblDefProductPrice.end_date IS NULL) "), " Group BY tblProductItem.Product_Item_ID,tblDefProducts.Product_number,tbldeflineitems.isassortmentenabled,tblDefSizes.field_code,tblDefCombinitions.field_code "), " ,tblDefProducts.item_name,tblDefSizes.field_name, tblDefCombinitions.field_name,tblTempPurchaseOrderDetail.Product_Unit_Price,tblDefProducts.Sale_Tax,cboDiscountTypes.field_name,tblDefProductPrice.product_price "), " ,cboProductGender.field_name,tblDefProducts.Pur_Con_factor,tblDefProducts.Other_Code,tblTempPurchaseOrders.supplier_id, tblTempPurchaseOrderDetail.product_item_id,tblDefProducts.Tax_At_Retail_Price "), " ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code "));
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["FOC"].Expression = "isnull(Sampling,0) + isnull(Scheme,0) ";
			foreach (DataRow row in dataTable.Rows)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT case when (isnull(Pur_Con_Factor,1) = 0 ) then 1 else  isnull(Pur_Con_Factor,1) end  as ConFactor  FROM tbldefProducts inner join tblProductItem  on             tbldefProducts.Product_id = tblProductItem.Product_id          where(Product_Item_ID = ", row["Product_Item_id"]), ")"));
				DataRow dataRow2 = new DALReports().ReturnDataRow(text);
				if (dataRow2 != null)
				{
					num = Conversions.ToDouble(dataRow2[0]);
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" SELECT     isNull(SUM(quantity), 0) AS AvailableQty FROM  tblShopProductInventory  WHERE  (shop_id =" + Conversions.ToString(shop_id), ") AND (Product_Item_ID ="), row["Product_Item_id"]), ") "));
				double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null)));
				num2 /= num;
				row["Shop Inv"] = num2;
				double num3 = Conversions.ToDouble(GetInTransitQty(Conversions.ToInteger(row["Product_Item_id"]), shop_id));
				row["PO Intransit"] = num3;
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     IsNUll(SUM(tblStrItems.dispatch_quantity), 0) AS Qty FROM         tblStrs INNER JOIN   tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE     (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND (tblStrItems.Product_Item_ID =", row["Product_Item_id"]), ") "));
				double num4 = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
				num4 /= num;
				row["STR Intransit"] = num4;
				row["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Order Qty"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["FOC"], num));
			}
			dataTable.AcceptChanges();
			dataTable.Columns["Unit Qty"].Expression = "isnull([Total Qty],0) * isnull([Purchase Factor],1)";
			dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0)/iif([Unit Qty]=0,1,isnull([Unit Qty],1))";
			dataTable.Columns.Remove("Product_Item_Id");
			dataTable.Columns["ST_Amt"].Expression = "iif([Tax_At_Retail_Price] = 0,([Sales Tax] * ([Unit Rate] - (isnull([DiscTotal],0)/iif([Order Qty]=0,1,isnull([Order Qty],1))))) / 100,(isnull([Product Price],0) * isnull([Purchase factor],1) - ((isnull([Product Price],0) * isnull([Purchase factor],1)) /(1 + ([Sales Tax]/ 100 )))))";
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Total Qty]";
				}
				else
				{
					dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dataTable.Columns["Total_ST_Amt"].Expression = "[ST_Amt] * [Order Qty]";
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) ) + Total_ST_Amt -  isnull([DiscTotal],0)  ";
			}
			else
			{
				dataTable.Columns["Amount"].Expression = "( isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0)  )";
			}
			dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
			return dataTable;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public DataTable GetProductsOfSupplier(int SuppID)
	{
		try
		{
			string strSql = "SELECT     tblProductItem.Product_Item_ID AS [Product Item ID]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblRegionWiseDefltSupp ON tblProductItem.Product_Item_ID = tblRegionWiseDefltSupp.PrdItemID  where tblRegionWiseDefltSupp.supplierID = " + Conversions.ToString(SuppID) + "";
			return new DALReports().GetDataTable(strSql);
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

	public bool UpdatePOLimitBudget(DataTable dt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = "";
		try
		{
			foreach (DataRow row in dt.Rows)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblPObudgetLimit set limit=", row[2]), ", Percentage_alert="), row[3]), " where id="), row[0]), ""));
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "INSERT";
				activityLog.TableName = "tblPObudgetLimit";
				activityLog.ShopID = 0;
				activityLog.SQL = text;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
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
			sqlConnection.Close();
		}
	}

	public bool AddHold(PurchaseOrder objPO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			AddHold(objPO, sqlTransaction);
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

	private bool AddHold(PurchaseOrder objPO, SqlTransaction trans)
	{
		try
		{
			string text = "Delete from  tblPurchaseOrdersHold where Shop_id = " + Conversions.ToString(objPO.shop_id) + " and  POHoldingName = '" + objPO.POHoldingName.ToString() + "' ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "Select isnull(Max(po_id) ,0) + 1 as MaxID from  tblPurchaseOrdersHold  where Shop_ID = " + Conversions.ToString(objPO.shop_id) + " and UserType = '" + objPO.UserType + "'";
			objPO.po_id = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
			text = "";
			text = "Insert into tblPurchaseOrdersHold    ( po_id , po_no, po_date,po_inv_level, supplier_id, status, po_type, comments, Delivery_Date , Destination_address,Payment_Terms, po_ref_no, shop_id, UserType, Exchange_Rate , POHoldingName ) Values( " + Conversions.ToString(objPO.po_id) + " ," + Conversions.ToString(objPO.po_no) + ", '" + Strings.Format(objPO.po_date, "yyyy/MM/dd hh:mm:ss tt") + "', '" + objPO.po_inv_level + "', " + Conversions.ToString(objPO.supplier_id) + ", N'" + Conversions.ToString(objPO.status) + "', N'" + objPO.po_type + "', N'" + objPO.comments.Trim().Replace("'", "''") + "', '" + Strings.Format(objPO.Delivery_Date, "yyyy/MM/dd hh:mm:ss tt") + "', N'" + objPO.Destination_address.Trim().Replace("'", "''") + "', N'" + objPO.Payment_Terms + "', N'" + objPO.po_ref_no.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objPO.shop_id) + "', '" + objPO.UserType + "'," + Conversions.ToString(objPO.ExchanageRate) + " ,'" + objPO.POHoldingName.ToString() + "')";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			objPO.ActivityLog.SQLType = "INSERT";
			objPO.ActivityLog.TableName = "tblPurchaseOrdersHold";
			objPO.ActivityLog.SQL = text;
			objPO.ActivityLog.FormAction = "Save";
			AddDetailHold(objPO, trans);
			objPO.ActivityLog.RefType = "PO No.";
			objPO.ActivityLog.LogRef = Conversions.ToString(objPO.po_no);
			UtilityDAL.BuildActivityLog(objPO.ActivityLog, trans);
			return true;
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

	public bool AddDetailHold(PurchaseOrder objPO, SqlTransaction trans)
	{
		try
		{
			string text = "Delete from  tblpurchaseorderdetailHold where Shop_id = " + Conversions.ToString(objPO.shop_id) + " and  POHoldingName = '" + objPO.POHoldingName.ToString() + "' ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			foreach (PurchaseOrderDetail item in objPO.PurchaseOrderDetail)
			{
				text = "Select isnull(Max( po_detail_id) ,0) + 1 as MaxID from  tblpurchaseorderdetailHold  where Shop_ID = " + Conversions.ToString(objPO.shop_id) + " and UserType = '" + objPO.UserType + "'";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
				text = "";
				text = "insert into tblpurchaseorderdetailHold (po_detail_id,  po_id,product_item_id,po_qty,Product_Unit_Price,Purchase_Unit, Purchase_factor,SaleTax,Net_Unit_Rate,Product_Retail_Price,Supplier_Article_code,shop_id, comments, UserType, Exchange_Rate ,POHoldingName,Product_Sampling,Product_Scheme,Total_ST_Amount,Tax_At_Retail_Price, DiscPercent, DiscValue, DiscTotal,SalesTaxPercent )  values( " + Conversions.ToString(num) + " , " + Conversions.ToString(objPO.po_id) + "," + Conversions.ToString(item.product_item_id) + ", " + Conversions.ToString(item.po_qty) + " , " + Conversions.ToString(item.Product_Unit_Price) + ",N'" + item.Purchase_Unit.Replace("'", "''") + "'," + Conversions.ToString(item.Purchase_factor) + ", " + Conversions.ToString(item.SaleTax) + "  , " + Conversions.ToString(item.Net_Unit_Rate) + ", " + Conversions.ToString(item.Product_Retail_Price) + ", N'" + item.Supplier_Article_code + "'," + Conversions.ToString(item.shop_id) + ", N'" + item.Comments.Trim().Replace("'", "''") + "', '" + objPO.UserType + "'," + Conversions.ToString(objPO.ExchanageRate) + " ,'" + objPO.POHoldingName.ToString() + "','" + Conversions.ToString(item.Sampling) + "','" + Conversions.ToString(item.Scheme) + "'," + Conversions.ToString(item.TotalSaleTax) + ", '" + Conversions.ToString(item.TaxAtRetailPrice) + "', " + Conversions.ToString(item.DiscPerc) + ", " + Conversions.ToString(item.DiscValue) + ", " + Conversions.ToString(item.DiscTotal) + ", " + Conversions.ToString(item.SaleTaxPercent) + ")";
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				item.ActivityLog.SQLType = "INSERT";
				item.ActivityLog.TableName = "tblPurchaseOrderDetailHold";
				item.ActivityLog.ShopID = item.shop_id;
				item.ActivityLog.SQL = text;
			}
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

	public bool DeletedHold(string POHoldingName, int ShopId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblPurchaseOrderDetailHold where POHoldingName =  '" + POHoldingName.ToString() + "'  and shop_id = " + Conversions.ToString(ShopId);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "DELETE FROM tblPurchaseOrdersHold where POHoldingName =   '" + POHoldingName.ToString() + "' and shop_id = " + Conversions.ToString(ShopId);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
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

	public int GetMaxNoOFHoldingRecords(int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int num = 0;
		try
		{
			string text = "";
			text = " Select  isnull(max(convert(int,SubString(POHoldingName,PATINDEX('%[0-9]%',POHoldingName),Len(POHoldingName)))),0) + 1 from tblPurchaseOrdersHold  where shop_id = " + Conversions.ToString(ShopID);
			num = Conversions.ToInteger(new DALReports().ReturnDataRow(text, sqlTransaction)[0]);
			sqlTransaction.Commit();
			return num;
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

	public DataTable GetHoldPO(string strCondition = "")
	{
		try
		{
			string text = " SELECT '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name As Shop, tblPurchaseOrdersHOLD.po_id AS [PO ID], tblPurchaseOrdersHOLD.po_date As [PO Date], tblPurchaseOrdersHOLD.po_no AS [PO No], tblPurchaseOrdersHOLD.po_ref_no As [Ref No], tblPurchaseOrdersHOLD.supplier_id [Supplier ID], tblDefSuppliers.field_name AS [Supplier Name], tblPurchaseOrdersHOLD.Delivery_Date AS Delivery, Convert(Numeric(12,4), SUM(tblPurchaseOrderDetailHOLD.po_qty)) AS [Order Qty], Convert(Numeric(18,4), SUM(tblPurchaseOrderDetailHold.po_qty * tblPurchaseOrderDetailHOLD.Product_Unit_Price)) AS [Order Value] , tblPurchaseOrdersHOLD.po_inv_level As [Inv Level]  , Case Status    When 1 Then 'Open'    When 2 Then 'Close'    End     AS [PO Status], tblPurchaseOrdersHOLD.Destination_address AS [Address], ' Change PO Status ' AS ChangePOStatus ";
			text += ", tblPurchaseOrdersHOLD.UserType";
			text = text + "   FROM tblPurchaseOrdersHOLD Left JOIN tblDefSuppliers ON tblPurchaseOrdersHOLD.supplier_id = tblDefSuppliers.supplier_id Left JOIN tblPurchaseOrderDetailHOLD ON tblPurchaseOrdersHOLD.po_id = tblPurchaseOrderDetailHOLD.po_id and tblPurchaseOrdersHOLD.UserType = tblPurchaseOrderDetailHOLD.UserType AND  tblPurchaseOrdersHOLD.shop_id = tblPurchaseOrderDetailHOLD.shop_id   Left JOIN     tblDefShops ON tblPurchaseOrdersHOLD.shop_id = tblDefShops.shop_id    Where  tblPurchaseOrdersHOLD.po_type ='" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' " + strCondition + "   GROUP BY tblPurchaseOrdersHOLD.po_id, tblPurchaseOrdersHOLD.po_date, tblPurchaseOrdersHOLD.po_no, tblPurchaseOrdersHOLD.po_ref_no, tblPurchaseOrdersHOLD.supplier_id, tblDefSuppliers.field_name , tblPurchaseOrdersHOLD.Delivery_Date, tblPurchaseOrdersHOLD.po_inv_level, tblPurchaseOrdersHOLD.Status ,   '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name, tblPurchaseOrdersHOLD.Destination_address, tblPurchaseOrdersHOLD.UserType ";
			text += "  ORDER BY  '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name  , tblPurchaseOrdersHOLD.po_id desc , tblPurchaseOrdersHOLD.po_date";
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

	public DataTable RetrieveRecordHold(string PO_Id, string UserType, bool group = false, int ShopID = 0)
	{
		try
		{
			string text = " SELECT TOP 100 PERCENT tblValues.po_detail_id [PODetailID], tblDetail.Product_Item_ID [Product Item ID], tblDetail.ProductCode [Product Code], tblDetail.ProductName [Product Name], tblDetail.ProductSize [Size], tblDetail.Combinition [Color], tblValues.[PurchaseUnit] [Product Unit],       Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) [Unit Rate],   tblValues.SalesTaxPercent as [Sales Tax], tblValues.[DiscPerc], tblValues.[DiscValue], tblValues.[DiscTotal], CONVERT( NUMERIC(12,2),(0 * (isNull(tblValues.SaleTax / 100, 0)) + 0)) As ProductNRate,tblValues.[Inv Level], tblValues.ShopInv AS [Shop Inv],0 AS [PO Intransit],0 AS [STR Intransit],tblDetail.product_price [Product Price],  0.0 AS [Margin%],   Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.po_qty) [Order Qty],Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), tblValues.po_qty)*Convert(Numeric(13," + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), tblValues.Product_Unit_Price) as [Amount],isnull(tblValues.Product_Sampling,0) as [Sampling] , isnull(tblValues.Product_Scheme,0) as [Scheme] , isnull(tblValues.Product_Sampling,0)+isnull(tblValues.Product_Scheme,0)  as FOC,((isnull(tblValues.Product_Sampling,0)/tblDetail.Pur_Con_factor)+(isnull(tblValues.Product_Scheme,0)/tblDetail.Pur_Con_factor)+isnull(po_qty,0)) as [Total Qty], 0.0 as [Cost Price], 0.0 as [Unit Qty], Comments,tblDetail.Manufaturer,tblDetail.Pur_Con_factor AS [Purchase Factor],tblDetail.Other_Code [Supplier Code], tblValues.supplier_id [Supplier ID] ,isNull(tblValues.SaleTax,0) as [ST_Amt], isNull(tblValues.Total_ST_Amount,0) as [Total_ST_Amt],isnull(tblValues.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price]  FROM (SELECT dbo.tblProductItem.Product_Item_ID,  ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS ProductCode , ") : (text + "case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else dbo.tblDefProducts.Product_number end AS ProductCode,  "));
			text = text + " dbo.tblDefProducts.item_name AS ProductName, dbo.tblDefSizes.field_name AS ProductSize,   dbo.tblDefCombinitions.field_name AS Combinition, dbo.tblDefProducts.Product_number, dbo.tblDefProducts.Other_Code,   dbo.tblDefProductPrice.product_price,dbo.cboProductGender.field_name as Manufaturer ,CASE isnull(tblDefProducts.Pur_Con_factor,0) WHEN 0 THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS Pur_Con_factor  FROM dbo.tblDefProducts LEFT JOIN  dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID LEFT JOIN  dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id LEFT JOIN  dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id LEFT JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id LEFT OUTER JOIN  dbo.cboProductGender ON dbo.tblDefProducts.Gender = dbo.cboProductGender.Product_Gender_ID inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE (dbo.tblDefProductPrice.end_date IS NULL)) tblDetail INNER JOIN  (SELECT    tblPurchaseOrderDetailHOLD.po_detail_id, tblPurchaseOrderDetailHOLD.product_item_id, tblPurchaseOrderDetailHOLD.Product_Unit_Price, po_qty, supplier_id, case tblPurchaseOrdersHold.po_inv_level  when 'min' then isnull(tblDefProductInvLevelNBlock.min_level, 0)  when 'max' then isnull(tblDefProductInvLevelNBlock.max_level, 0)  when 'opt' then isnull(tblDefProductInvLevelNBlock.opt_level, 0) end AS [Inv Level],  tblPurchaseOrderDetailHOLD.Product_Sampling ,tblPurchaseOrderDetailHOLD.Product_Scheme,tblPurchaseOrderDetailHOLD.SaleTax, tblPurchaseOrderDetailHOLD.Net_Unit_Rate, tblPurchaseOrderDetailHOLD.Comments, tblPurchaseOrderDetailHOLD.product_retail_price, tblPurchaseOrderDetailHOLD.Purchase_factor,tblpurchaseorderdetailHold.Total_ST_Amount,isnull(tblPurchaseOrderDetailHOLD.Tax_At_Retail_Price,0) As Tax_At_Retail_Price  ,Purchase_Unit [PurchaseUnit] , si.quantity as ShopInv,isnull(tblPurchaseOrderDetailHold.DiscPercent,0) as [DiscPerc], isnull(tblPurchaseOrderDetailHold.DiscValue,0) as [DiscValue], isnull(tblPurchaseOrderDetailHold.DiscTotal,0) as [DiscTotal], isnull(tblPurchaseOrderDetailHold.SalesTaxPercent,0)  as SalesTaxPercent FROM tblPurchaseOrdersHold INNER JOIN tblPurchaseOrderDetailHold ON tblPurchaseOrdersHold.po_id = tblPurchaseOrderDetailHold.po_id AND  tblPurchaseOrdersHold.shop_id = tblPurchaseOrderDetailHold.shop_id AND  tblPurchaseOrdersHold.UserType = tblPurchaseOrderDetailHold.UserType left outer join tblDefProductInvLevelNBlock on tblDefProductInvLevelNBlock.Product_item_id = tblPurchaseOrderDetailHold.product_item_id and tblPurchaseOrderDetailHold.shop_id = tblDefProductInvLevelNBlock.shop_ID left outer join tblshopproductinventory si on tblPurchaseOrderDetailHold.shop_id = si.shop_id and tblPurchaseOrderDetailHold.product_item_id= si.product_item_id  WHERE      (tblPurchaseOrdersHold.UserType = '" + UserType + "') AND (tblPurchaseOrdersHold.POHoldingName = '" + PO_Id + "') AND (tblPurchaseOrdersHold.shop_id = " + Conversions.ToString(ShopID) + "))  AS tblValues ON tblDetail.Product_Item_ID = tblValues.product_item_id ORDER BY  tblDetail.Combinition ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns["Unit Qty"].Expression = "isnull([Total Qty],0) * isnull([Purchase Factor],1)";
			dataTable.Columns["Cost Price"].Expression = "isnull(Amount,0) / iif(isnull([Unit Qty],0) = 0, 1, [Unit Qty])";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				dataTable.Columns["Amount"].Expression = "(isnull([Order Qty],0) * isnull([Unit Rate],0)) + Total_ST_Amt -  isnull([DiscTotal],0) ";
			}
			else
			{
				dataTable.Columns["Amount"].Expression = "isnull([Order Qty],0) * isnull([Unit Rate],0) -  isnull([DiscTotal],0)  ";
			}
			dataTable.Columns["Margin%"].Expression = " iif(isnull([Product Price],0) = 0,0, ((isnull([Product Price],0) - (isnull([Cost Price],0))) / isnull([Product Price],0))   * 100)";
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

	public DataTable GetHoldingRecordsInformation(int ShopID)
	{
		try
		{
			string text = "";
			text = " Select PoHoldingName [File Name] , po_date [Creation Time]  , 'Delete' [Delete] from tblPurchaseOrdersHold  where shop_id = " + Conversions.ToString(ShopID) + " and  PoHoldingName like  '%PO%'  order by PO_Date, PoHoldingName";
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

	public bool IsHoldPOExist(string PoHoldingName, int shop_id)
	{
		try
		{
			string selectCommandText = "SELECT * FROM tblPurchaseOrdersHold WHERE PoHoldingName = '" + PoHoldingName + "' and shop_id = " + Conversions.ToString(shop_id);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("IsHoldPOExist");
			sqlDataAdapter.Fill(dataTable);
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
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public int GetCountNoOFHoldingRecords(int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int num = 0;
		try
		{
			string text = "";
			text = " Select Count ( POHoldingName )  As CountPoNo from tblPurchaseOrdersHold  where shop_id = " + Conversions.ToString(ShopID);
			num = Conversions.ToInteger(new DALReports().ReturnDataRow(text, sqlTransaction)[0]);
			sqlTransaction.Commit();
			return num;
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

	public DataTable GetPOs(string WhereClause, string HavingClause)
	{
		try
		{
			string selectCommandText = " Select '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name AS Shop, tblDefSuppliers.field_name [Supplier],tblPurchaseOrders.po_id as [PO ID],po_no as [PO No.],po_date as [PO Date], TblSecurityUser.User_name [Made By],  SUM(tblPurchaseOrderDetail.po_qty) as [Qty], Sum(Product_Unit_Price * Po_Qty) [Value], Convert(bit,0) [Selector], tblPurchaseOrders.shop_id , tblPurchaseOrders.UserType  from tblPurchaseOrders inner join tblPurchaseOrderDetail on tblPurchaseOrderDetail.po_id = tblPurchaseOrders.po_id AND tblPurchaseOrderDetail.shop_id = tblPurchaseOrders.shop_id AND tblPurchaseOrders.UserType = tblPurchaseOrderDetail.UserType  Inner Join tblDefShops on tblPurchaseOrders.shop_id = tblDefShops.Shop_id  Inner join tblDefSuppliers on tblDefSuppliers.supplier_id = tblPurchaseOrders.supplier_id  left outer Join TblSecurityUser on TblSecurityUser.user_id = tblPurchaseOrders.Made_By  Where Po_Status = 'Pending' " + WhereClause + "  GROUP BY tblPurchaseOrders.po_id, tblPurchaseOrders.po_date, tblPurchaseOrders.po_no, tblDefSuppliers.field_name,  tblPurchaseOrders.Delivery_Date, tblPurchaseOrders.po_inv_level, tblPurchaseOrders.status, '[ ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name,  tblPurchaseOrders.Destination_address, tblPurchaseOrders.UserType,TblSecurityUser.User_name,tblPurchaseOrders.shop_id  " + HavingClause + " ORDER BY Shop, [PO ID] DESC, [PO Date], shop_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("POs");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public bool UpdatePOStatus(List<PurchaseOrder> objPOList)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (PurchaseOrder objPO in objPOList)
			{
				string text = (DatalogEntery ? ("UPDATE tblPurchaseOrders SET    Po_Status= 'Approved' ,   Approved_By=" + Conversions.ToString(objPO.ApprovedBy) + ",    Approved_Date= GetDate()    Where po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("UPDATE tblPurchaseOrders SET    Po_Status= 'Approved' ,   Approved_By=" + Conversions.ToString(objPO.ApprovedBy) + ",   Approved_Date= GetDate()   Where po_id = " + Conversions.ToString(objPO.po_id)));
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
				objPO.ActivityLog.SQLType = "UPDATE";
				objPO.ActivityLog.TableName = "tblPurchaseOrders";
				objPO.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
				objPO.ActivityLog.FormAction = "Update";
				objPO.ActivityLog.RefType = "PO No.";
				objPO.ActivityLog.LogRef = Conversions.ToString(objPO.po_no);
				UtilityDAL.BuildActivityLog(objPO.ActivityLog, sqlTransaction);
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

	public bool RejectPO(List<PurchaseOrder> objPOList)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (PurchaseOrder objPO in objPOList)
			{
				string text = (DatalogEntery ? ("UPDATE tblPurchaseOrders SET    Po_Status= 'Rejected' ,   Approved_By=" + Conversions.ToString(objPO.ApprovedBy) + ",    Approved_Date= GetDate()    Where po_id = " + Conversions.ToString(objPO.po_id) + " and shop_id = " + Conversions.ToString(objPO.shop_id) + " and UserType ='" + objPO.UserType + "'") : ("UPDATE tblPurchaseOrders SET    Po_Status= 'Rejected' ,   Approved_By=" + Conversions.ToString(objPO.ApprovedBy) + ",   Approved_Date= GetDate()   Where po_id = " + Conversions.ToString(objPO.po_id)));
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
				objPO.ActivityLog.SQLType = "UPDATE";
				objPO.ActivityLog.TableName = "tblPurchaseOrders";
				objPO.ActivityLog.SQL = text;
				objPO.ActivityLog.ShopID = objPO.shop_id;
				UtilityDAL.BuildSQLLog(objPO.ActivityLog, sqlTransaction);
				objPO.ActivityLog.FormAction = "Update";
				objPO.ActivityLog.RefType = "PO No.";
				objPO.ActivityLog.LogRef = Conversions.ToString(objPO.po_no);
				UtilityDAL.BuildActivityLog(objPO.ActivityLog, sqlTransaction);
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

	public decimal GetPOLimit(int UserID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		decimal num = 0m;
		try
		{
			string text = "";
			text = " Select isnull(PO_Approval_Limit,0) from TblSecurityUser  where User_id = " + Conversions.ToString(UserID);
			num = Conversions.ToDecimal(new DALReports().ReturnDataRow(text, sqlTransaction)[0]);
			sqlTransaction.Commit();
			return num;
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

	public DataTable ApplyVendorCost(DataTable dt)
	{
		checked
		{
			try
			{
				if (dt.Rows.Count <= 0)
				{
					return dt;
				}
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				string strSql = "Select ProductItemID, VendorCost * CASE Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE Pur_Con_factor End VendorCost,   isnull(DiscountPercentage,0) DiscountPercentage, isnull(Discount,0) Discount, isnull(PurchasQty,0) PurchasQty, isnull(FOC,0) FOC from tblVendorCost C inner join tblproductitem p on c.ProductItemID = p.Product_item_id  inner join tbldefproducts pr on p.product_id = pr.product_id ";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					int num4 = dt.Rows.Count - 1;
					int num5 = 0;
					while (true)
					{
						int num6 = num5;
						int num7 = num4;
						if (num6 > num7)
						{
							break;
						}
						DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID = ", dt.Rows[num5]["Product Item ID"])));
						if (array.Length != 0)
						{
							DataRow dataRow = array[0];
							if (dataRow != null)
							{
								dt.Rows[num5]["Unit Rate"] = RuntimeHelpers.GetObjectValue(dataRow["VendorCost"]);
								dt.Rows[num5]["DiscPerc"] = RuntimeHelpers.GetObjectValue(dataRow["DiscountPercentage"]);
								dt.Rows[num5]["DiscValue"] = RuntimeHelpers.GetObjectValue(dataRow["Discount"]);
								if (Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["PurchasQty"])) > 0.0)
								{
									dt.Rows[num5]["Scheme"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Order Qty"], dt.Rows[num5]["Purchase Factor"]), dataRow["PurchasQty"]) }, null, null, null), NewLateBinding.LateGet(null, typeof(Math), "Floor", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Order Qty"], dt.Rows[num5]["Purchase Factor"]), dataRow["PurchasQty"]) }, null, null, null), TextCompare: true), 0, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Order Qty"], dt.Rows[num5]["Purchase Factor"]), dataRow["PurchasQty"])), dataRow["FOC"]);
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dt.Columns["Foc"].Expression, "", TextCompare: true) == 0)
								{
									dt.Rows[num5]["FOC"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dt.Rows[num5]["Scheme"], dt.Rows[num5]["Sampling"]);
								}
								num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dt.Rows[num5]["DiscValue"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Unit Rate"], dt.Rows[num5]["DiscPerc"]), 100)));
								num2 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dt.Rows[num5]["Unit Rate"], num));
								num3 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dt.Rows[num5]["Unit Rate"], num2), dt.Rows[num5]["Order Qty"]));
								dt.Rows[num5]["DiscTotal"] = num3;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dt.Columns["Total Qty"].Expression, "", TextCompare: true) == 0)
								{
									dt.Rows[num5]["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dt.Rows[num5]["Order Qty"], Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dt.Rows[num5]["FOC"], dt.Rows[num5]["Purchase Factor"]));
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dt.Columns["Unit Qty"].Expression, "", TextCompare: true) == 0)
								{
									dt.Rows[num5]["Unit Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dt.Rows[num5]["Total Qty"], dt.Rows[num5]["Purchase Factor"]);
								}
							}
						}
						num5++;
					}
				}
				return dt;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public DataRow GetVendorCostInfo(int ItemID, double OrderQty)
	{
		string strSql = "Select ProductItemID, VendorCost * CASE Pur_Con_factor WHEN 0 THEN 1 WHEN NULL THEN 1 ELSE Pur_Con_factor End VendorCost,  isnull(DiscountPercentage,0) DiscountPercentage, isnull(Discount,0) Discount, isnull(PurchasQty,0) PurchasQty, isnull(FOC,0) FOC from tblVendorCost C inner join tblproductitem p on c.ProductItemID = p.Product_item_id  inner join tbldefproducts pr on p.product_id = pr.product_id  where ProductItemID = " + Conversions.ToString(ItemID);
		DataRow dataRow = new DALReports().ReturnDataRow(strSql);
		if (dataRow != null)
		{
			return dataRow;
		}
		DataRow result = default(DataRow);
		return result;
	}

	public string GetPOStatus(int POID, int shop_id, string UserType)
	{
		try
		{
			string strSql = "SELECT po_status FROM tblPurchaseOrders WHERE po_id = " + Conversions.ToString(POID) + " and shop_id = " + Conversions.ToString(shop_id) + " and UserType = '" + UserType + "'";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return dataRow[0].ToString();
			}
			return string.Empty;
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

	public static void GenerateGRNBarcode(PurchaseOrder mobjModel, int MaxProCode, bool IsBarCodeWithSizeAndColor, double ShopBaseCurrency = 1.0, string ShopCurrency = "Rs")
	{
		DataTable dataTable = new DataTable();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = "DELETE FROM TmpLabels";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				text = (global::Utility.Utility.gblnMultiCurrencyON ? ((!IsBarCodeWithSizeAndColor) ? (" SELECT     (SELECT     config_value      FROM          tblRCMSConfiguration                   WHERE      (config_no = 116)) AS Company,   tblDefProducts.Product_number AS Prod_code,                   tblDefSizes.field_Name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " AS product_price , tblDefCombinitions.field_Name AS Combination,                   PD.PO_Qty, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,                   ISNULL(tblDefDefects.field_name, '') AS Atbs3,      (SELECT     config_value         FROM          tblRCMSConfiguration            WHERE      (config_no = 70)) AS Atbs4,tblDefAgeGroups.field_name as Agegroup,                   tbldefproducts.Other_code As Vendor_Code , ''  as [Atbs6], '' as [Batch No] , Null as [GRN Date], Null as [GRN_Exp_Date],PT.Engl_Us  as [Purchase_type]                    FROM         tblDefProductPrice INNER JOIN         tblDefProducts INNER JOIN       tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN                   tblpurchaseorderdetail PD ON tblProductItem.Product_Item_ID = PD.Product_Item_ID  LEFT OUTER JOIN                   tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN                   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN    tblDefLineItems on   tblDefLineItems.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                   tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id                   Where (tblDefProductPrice.end_date Is Null) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) And (PD.PO_ID In(" + Conversions.ToString(mobjModel.po_id) + ")) AND (PD.shop_id in ( " + Conversions.ToString(mobjModel.shop_id) + ") and pd.usertype = '" + mobjModel.UserType + "') ") : (" SELECT     (SELECT     config_value      FROM          tblRCMSConfiguration                   WHERE      (config_no = 116)) AS Company,   case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS Prod_code,                   tblDefSizes.field_Name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " AS product_price , tblDefCombinitions.field_Name AS Combination,                   PD.po_qty, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,                   ISNULL(tblDefDefects.field_name, '') AS Atbs3,      (SELECT     config_value         FROM          tblRCMSConfiguration            WHERE      (config_no = 70)) AS Atbs4,tblDefAgeGroups.field_name as Agegroup,                   tbldefproducts.Other_code As Vendor_Code , ''  as [Atbs6], '' as [Batch No] ,Null as [GRN Date], null as [GRN_Exp_Date],PT.Engl_Us  as [Purchase_type]                     FROM         tblDefProductPrice INNER JOIN         tblDefProducts INNER JOIN       tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN                   tblpurchaseorderdetail PD ON tblProductItem.Product_Item_ID = PD.Product_Item_ID  LEFT OUTER JOIN                   tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN                   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN    tblDefLineItems on   tblDefLineItems.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                   tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id                   Where (tblDefProductPrice.end_date Is Null) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) And (PD.PO_ID In(" + Conversions.ToString(mobjModel.po_id) + ")) AND (PD.shop_id in ( " + Conversions.ToString(mobjModel.shop_id) + ") and pd.usertype = '" + mobjModel.UserType + "') ")) : ((!IsBarCodeWithSizeAndColor) ? (" SELECT     (SELECT     config_value      FROM          tblRCMSConfiguration                   WHERE      (config_no = 116)) AS Company,tblDefProducts.Product_number  AS Prod_code,                   tblDefSizes.field_Name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price, tblDefCombinitions.field_Name AS Combination,                   pd.po_qty, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,                   ISNULL(tblDefDefects.field_name, '') AS Atbs3,      (SELECT     config_value         FROM          tblRCMSConfiguration            WHERE      (config_no = 70)) AS Atbs4,tblDefAgeGroups.field_name as Agegroup,                   tbldefproducts.Other_code As Vendor_Code , ''  as [Atbs6], '' as [Batch No] , null as [GRN Date], null as [GRN_exp_Date],PT.Engl_Us  as [Purchase_type]                    FROM         tblDefProductPrice INNER JOIN         tblDefProducts INNER JOIN       tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN                   tblpurchaseorderdetail PD ON tblProductItem.Product_Item_ID = pd.Product_Item_ID  LEFT OUTER JOIN                   tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN                   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN    tblDefLineItems on   tblDefLineItems.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                   tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id                   Where (tblDefProductPrice.end_date Is Null) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) And (pd.po_id In(" + Conversions.ToString(mobjModel.po_id) + ")) AND (pd.shop_id in ( " + Conversions.ToString(mobjModel.shop_id) + ") and pd.usertype = '" + mobjModel.UserType + "') ") : (" SELECT     (SELECT     config_value      FROM          tblRCMSConfiguration                   WHERE      (config_no = 116)) AS Company,   case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS Prod_code,                   tblDefSizes.field_Name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price, tblDefCombinitions.field_Name AS Combination,                   PD.po_qty, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,                   ISNULL(tblDefDefects.field_name, '') AS Atbs3,      (SELECT     config_value         FROM          tblRCMSConfiguration            WHERE      (config_no = 70)) AS Atbs4,tblDefAgeGroups.field_name as Agegroup,                   tbldefproducts.Other_code As Vendor_Code , ''  as [Atbs6] , '' as [Batch No]  ,null as [GRN Date],null as [GRN_Exp_Date],PT.Engl_Us  as [Purchase_type]                    FROM         tblDefProductPrice INNER JOIN         tblDefProducts INNER JOIN       tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN                   tblpurchaseorderdetail PD ON tblProductItem.Product_Item_ID = PD.Product_Item_ID  LEFT OUTER JOIN                   tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN                   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN    tblDefLineItems on   tblDefLineItems.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                   tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id                   Where (tblDefProductPrice.end_date Is Null) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) And (PD.po_id In(" + Conversions.ToString(mobjModel.po_id) + ")) AND (pd.shop_id in ( " + Conversions.ToString(mobjModel.shop_id) + ") and pd.usertype = '" + mobjModel.UserType + "') ")));
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				sqlDataAdapter = null;
				if (dataTable.Rows.Count == 0)
				{
					throw new Exception("No data found or products are marked as 'No Barcode Print'");
				}
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					int num5 = Conversions.ToInteger(dataTable.Rows[num2]["po_qty"]);
					int num6 = 1;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Strings.Len(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Prod_code"])) <= MaxProCode)
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["GRN_Exp_Date"].ToString(), "", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price,prod_atbs1,prod_atbs2,prod_atbs3,prod_atbs4,prod_atbs5,prod_atbs6,batch_no,supplier_id,ShopCurrency,Vendor_Code,GRN_NO , GRN_DATE ,GRN_Exp_Date,Purchase_type) VALUES ('" + dataTable.Rows[num2]["Company"].ToString().Replace("'", "''"), "', '"), dataTable.Rows[num2]["Prod_code"]), "', '"), dataTable.Rows[num2]["item_name"].ToString().Replace("'", "''")), "', '"), dataTable.Rows[num2]["Size"].ToString().Replace("'", "''")), "', '"), dataTable.Rows[num2]["Combination"].ToString().Replace("'", "''")), "', "), dataTable.Rows[num2]["product_price"]), ",'"), dataTable.Rows[num2]["Atbs1"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs2"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs3"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs4"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Agegroup"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs6"].ToString().Replace("'", "''")), "','"), mobjModel.po_id), "','"), mobjModel.supplier_id), "', '"), ShopCurrency), "','"), dataTable.Rows[num2]["Vendor_Code"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Batch No"]), "' , '1900-01-01','"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["GRN_Exp_Date"].ToString(), "", TextCompare: true) == 0, string.Empty, DateTime.Parse(Conversions.ToString(dataTable.Rows[num2]["GRN_Exp_Date"])).ToString("yyyy-MM-dd"))), "','"), dataTable.Rows[num2]["Purchase_type"].ToString().Replace("'", "''")), "')")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price,prod_atbs1,prod_atbs2,prod_atbs3,prod_atbs4,prod_atbs5,prod_atbs6,batch_no,supplier_id,ShopCurrency,Vendor_Code,GRN_NO , GRN_DATE ,GRN_Exp_Date,Purchase_type) VALUES ('" + dataTable.Rows[num2]["Company"].ToString().Replace("'", "''"), "', '"), dataTable.Rows[num2]["Prod_code"]), "', '"), dataTable.Rows[num2]["item_name"].ToString().Replace("'", "''")), "', '"), dataTable.Rows[num2]["Size"].ToString().Replace("'", "''")), "', '"), dataTable.Rows[num2]["Combination"].ToString().Replace("'", "''")), "', "), dataTable.Rows[num2]["product_price"]), ",'"), dataTable.Rows[num2]["Atbs1"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs2"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs3"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs4"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Agegroup"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs6"].ToString().Replace("'", "''")), "','"), mobjModel.po_id), "','"), mobjModel.supplier_id), "', '"), ShopCurrency), "','"), dataTable.Rows[num2]["Vendor_Code"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Batch No"]), "' , '1900-01-01','"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["GRN_Exp_Date"].ToString(), "", TextCompare: true) == 0, string.Empty, Strings.Format(dataTable.Rows[num2]["GRN_Exp_Date"].ToString(), "yyyy-MM-dd"))), "','"), dataTable.Rows[num2]["Purchase_type"].ToString().Replace("'", "''")), "')")));
							string commandText2 = text;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						}
						num6++;
					}
					num2++;
				}
				sqlTransaction.Commit();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				throw ex2;
			}
		}
	}
}
