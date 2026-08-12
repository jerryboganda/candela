using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class GRNDAL
{
	private IntegrationDAL objIntegration;

	private long m_Voucher_id1;

	private long m_Voucher_id2;

	private string m_Voucher_Code1;

	private string m_Voucher_Code2;

	private bool DatalogEntery;

	private string FormName;

	private bool EnablePOApproval;

	public GRNDAL(bool AutoInsert = false)
	{
		DatalogEntery = false;
		FormName = "";
		EnablePOApproval = false;
		try
		{
			if (!AutoInsert)
			{
				DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
				EnablePOApproval = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Approval"));
			}
			else
			{
				DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery", AutoInsert));
				EnablePOApproval = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Enable_PO_Approval", AutoInsert));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidateForSave(ref SupplierInvoice objSI)
	{
		try
		{
			if (!CommonDAL.SuppOpening(objSI.supplier_id))
			{
				throw new Exception("First define supplier opening balance ");
			}
			if (DateTime.Compare(CommonDAL.LastClosingSupplier(objSI.supplier_id), objSI.invoice_date.Date) >= 0)
			{
				throw new Exception("Invoice date can't be less than or equal to supplier last closing date");
			}
			if (CommonDAL.DuplicateInvNo(objSI.invoice_id, objSI.invoice_no, objSI.supplier_id))
			{
				throw new Exception("Invoice No. can not be duplicated against supplier");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Validate_POS_closing").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				try
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, "Credit", TextCompare: true) != 0)
					{
						CommonDAL commonDAL = new CommonDAL();
						commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(objSI.shop_id), objSI.pos_code, objSI.invoice_date, ValidateShopClosing: true);
						commonDAL = null;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
			}
			if (DateTime.Compare(CommonDAL.LastPhysicalDate(objSI.shop_id).Date, objSI.invoice_date.Date) >= 0)
			{
				objSI.BeforeLastPhyAuditDate = true;
				throw new Exception("Transaction date is less than or equal to the last implemented stock audit, therefore this record can't be saved/updated.");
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

	public bool isValidateForUpdate(SupplierInvoice objSI, string Mode = "")
	{
		try
		{
			try
			{
				if (!CommonDAL.SuppOpening(objSI.supplier_id))
				{
					throw new Exception("First define supplier opening balance ");
				}
				if (DateTime.Compare(CommonDAL.LastClosingSupplier(objSI.supplier_id), objSI.invoice_date.Date) >= 0)
				{
					throw new Exception("Invoice date can't be less than or equal to supplier last closing date");
				}
				if (CommonDAL.DuplicateInvNo(objSI.invoice_id, objSI.invoice_no, objSI.supplier_id))
				{
					throw new Exception("Invoice No. can not be duplicated against supplier");
				}
				DateTime invoice_date = objSI.invoice_date;
				objSI.invoice_date = GetGRNInvoiceDateTime(objSI);
				DateTime dateTime = CommonDAL.LastPhysicalDate(objSI.shop_id);
				if ((DateTime.Compare(dateTime.Date, objSI.invoice_date.Date) >= 0) | (DateTime.Compare(dateTime.Date, invoice_date.Date) >= 0))
				{
					objSI.BeforeLastPhyAuditDate = true;
					throw new Exception("Transaction date is less than or equal to the last implemented stock audit, therefore this record can't be saved/updated.");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Validate_POS_closing").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					CommonDAL commonDAL = new CommonDAL();
					string text = "";
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, "Cash", TextCompare: true) != 0) ? objSI.pos_code : commonDAL.GetPos_ID(objSI.invoice_id, objSI.shop_id));
					bool flag = true;
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Credit", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, "Cash", TextCompare: true) == 0))
					{
						flag = true;
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Cash", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, "Credit", TextCompare: true) == 0))
					{
						flag = true;
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Credit", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, "Credit", TextCompare: true) == 0))
					{
						flag = false;
					}
					else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Cash", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, "Cash", TextCompare: true) == 0))
					{
						flag = true;
					}
					if (flag)
					{
						commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(objSI.shop_id), text, objSI.invoice_date, ValidateShopClosing: true);
					}
					objSI.invoice_date = invoice_date;
					if (flag)
					{
						commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(objSI.shop_id), text, objSI.invoice_date, ValidateShopClosing: true);
					}
					commonDAL = null;
				}
				objSI.invoice_date = invoice_date;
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

	public bool IsValidateForDelete(SupplierInvoice objSI, string Mode = "")
	{
		try
		{
			if (DateTime.Compare(CommonDAL.LastClosingSupplier(objSI.supplier_id), objSI.invoice_date) >= 0)
			{
				throw new Exception("Last closing date can't be greater than invoice date");
			}
			if (CommonDAL.ReturnExist(objSI.supplier_id, objSI.invoice_id, objSI.shop_id))
			{
				throw new Exception("Invoice can not be Deleted because Return is made against invoice");
			}
			try
			{
				objSI.invoice_date = GetGRNInvoiceDateTime(objSI);
				if (DateTime.Compare(CommonDAL.LastPhysicalDate(objSI.shop_id).Date, objSI.invoice_date.Date) >= 0)
				{
					objSI.BeforeLastPhyAuditDate = true;
					throw new Exception("Transaction date is less than or equal to the last implemented stock audit, therefore this record can't be saved/updated.");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Validate_POS_closing").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					CommonDAL commonDAL = new CommonDAL();
					string text = "";
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, "Cash", TextCompare: true) != 0) ? objSI.pos_code : commonDAL.GetPos_ID(objSI.invoice_id, objSI.shop_id));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Credit", TextCompare: true) != 0)
					{
						commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(objSI.shop_id), text, objSI.invoice_date, ValidateShopClosing: true);
					}
					commonDAL = null;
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

	public bool Add(SupplierInvoice objSI)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objSI, sqlTransaction);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToString().ToUpper(), "TRUE", TextCompare: true) == 0 && objSI.dtBatchDetails != null) ? true : false)
			{
				CommonDAL commonDAL = new CommonDAL();
				commonDAL.InsertBatch(sqlTransaction, objSI.dtBatchDetails, "GRN", objSI.shop_id, objSI.batch_no);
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

	public bool Add(SupplierInvoice objSI, SqlTransaction trans)
	{
		bool flag = false;
		FormName = objSI.ActivityLog.Source;
		objSI.CurrentDateTime = CBOCollectionDAL.GetServerDateTime();
		if (objSI.DisableDate)
		{
			objSI.invoice_date = objSI.CurrentDateTime;
		}
		try
		{
			string text = "declare @BatchNo int  select @BatchNo= isNULL(max(batch_no), 0) + 1 from tblSupplierInvoice  WHERE shop_id = " + Conversions.ToString(objSI.shop_id) + "  ";
			if (!DatalogEntery)
			{
				text = "insert into tblSupplierInvoice (invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time, LoadingExp, FreightExp, OtherExp, IsAssembly, GRNSource, GRN_Insertion_Date)  values ('" + objSI.invoice_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(objSI.supplier_id) + "'," + Conversions.ToString(objSI.invoice_amount) + ",'" + objSI.payment_mode.Trim() + "','" + Strings.Format(objSI.due_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + objSI.bill_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.bill_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + Conversions.ToString(objSI.batch_no) + "','" + Conversions.ToString(objSI.adjustment_amount) + "'," + Conversions.ToString(objSI.po_id) + "," + Conversions.ToString(objSI.sales_tax) + ",N'" + objSI.GRN_Comment.Trim().Replace("'", "''") + "' ,'" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objSI.LoadingExp) + ", " + Conversions.ToString(objSI.FreightExp) + ", " + Conversions.ToString(objSI.OtherExp) + ", " + Conversions.ToString(Convert.ToByte(objSI.IsAssembly)) + ", '" + objSI.GRNSource + "', '" + Strings.Format(objSI.CurrentDateTime, "yyyy/MM/dd hh:mm:ss tt") + "') Select Ident_Current('tblSupplierInvoice')";
				objSI.invoice_id = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
			}
			else
			{
				text = text + "declare @InvoiceID int  declare @ReturnValue nvarchar(150)  select @InvoiceID= isNULL(max(Invoice_ID), 0) + 1 from tblSupplierInvoice  WHERE shop_id = " + Conversions.ToString(objSI.shop_id) + "  set @ReturnValue = convert(nvarchar(50),@BatchNo) + ',' + convert(nvarchar(50),@InvoiceID)  ";
				if (!objSI.IsProduction)
				{
					text = text + "insert into tblSupplierInvoice (invoice_id, invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time, LoadingExp, FreightExp, OtherExp, IsAssembly,UserType, Exchange_Rate, GRNSource, GRN_Insertion_Date, UserID, POSCode)  values (@InvoiceID ,   '" + objSI.invoice_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(objSI.supplier_id) + "'," + Conversions.ToString(objSI.invoice_amount) + ",'" + objSI.payment_mode.Trim() + "','" + Strings.Format(objSI.due_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + objSI.bill_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.bill_date, "yyyy/MM/dd hh:mm:ss tt") + "',@BatchNo,'" + Conversions.ToString(objSI.adjustment_amount) + "'," + Conversions.ToString(objSI.po_id) + "," + Conversions.ToString(objSI.sales_tax) + ",N'" + objSI.GRN_Comment.Trim().Replace("'", "''") + "' ,'" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objSI.LoadingExp) + ", " + Conversions.ToString(objSI.FreightExp) + ", " + Conversions.ToString(objSI.OtherExp) + ", " + Conversions.ToString(Convert.ToByte(objSI.IsAssembly)) + ",'" + objSI.UserType + "', " + Conversions.ToString(objSI.ExchangeRate) + ", '" + objSI.GRNSource + "','" + Strings.Format(objSI.CurrentDateTime, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objSI.User.UserID) + ", '" + objSI.User.POSCode + "') Select @ReturnValue";
				}
				else if (objSI.IsProduction)
				{
					text = text + "insert into tblSupplierInvoice (invoice_id, invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time, LoadingExp, FreightExp, OtherExp, IsAssembly,IsProduction,UserType, Exchange_Rate, GRNSource, GRN_Insertion_Date, UserID, POSCode)  values (@InvoiceID ,   '" + objSI.invoice_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(objSI.supplier_id) + "'," + Conversions.ToString(objSI.invoice_amount) + ",'" + objSI.payment_mode.Trim() + "','" + Strings.Format(objSI.due_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + objSI.bill_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.bill_date, "yyyy/MM/dd hh:mm:ss tt") + "',@BatchNo,'" + Conversions.ToString(objSI.adjustment_amount) + "'," + Conversions.ToString(objSI.po_id) + "," + Conversions.ToString(objSI.sales_tax) + ",N'" + objSI.GRN_Comment.Trim().Replace("'", "''") + "' ,'" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objSI.LoadingExp) + ", " + Conversions.ToString(objSI.FreightExp) + ", " + Conversions.ToString(objSI.OtherExp) + ", " + Conversions.ToString(Convert.ToByte(objSI.IsAssembly)) + "," + Conversions.ToString(Convert.ToByte(objSI.IsProduction)) + ",'" + objSI.UserType + "', " + Conversions.ToString(objSI.ExchangeRate) + " , '" + objSI.GRNSource + "','" + Strings.Format(objSI.CurrentDateTime, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objSI.User.UserID) + ", '" + objSI.User.POSCode + "') Select @ReturnValue";
				}
				string text2 = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
				objSI.batch_no = Conversions.ToInteger(text2.Split(',')[0]);
				objSI.invoice_id = Conversions.ToInteger(text2.Split(',')[1]);
				text = "insert into tblSupplierInvoice (invoice_id, invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time, LoadingExp, FreightExp, OtherExp, IsAssembly,UserType, Exchange_Rate, GRNSource, GRN_Insertion_Date,AttachmentName, UserID, POSCode)  values (" + Conversions.ToString(objSI.invoice_id) + " ,   '" + objSI.invoice_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(objSI.supplier_id) + "'," + Conversions.ToString(objSI.invoice_amount) + ",'" + objSI.payment_mode.Trim() + "','" + Strings.Format(objSI.due_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + objSI.bill_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.bill_date, "yyyy/MM/dd hh:mm:ss tt") + "'," + Conversions.ToString(objSI.batch_no) + ",'" + Conversions.ToString(objSI.adjustment_amount) + "'," + Conversions.ToString(objSI.po_id) + "," + Conversions.ToString(objSI.sales_tax) + ",N'" + objSI.GRN_Comment.Trim().Replace("'", "''") + "' ,'" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objSI.LoadingExp) + ", " + Conversions.ToString(objSI.FreightExp) + ", " + Conversions.ToString(objSI.OtherExp) + ", " + Conversions.ToString(Convert.ToByte(objSI.IsAssembly)) + ",'" + objSI.UserType + "', " + Conversions.ToString(objSI.ExchangeRate) + ", '" + objSI.GRNSource + "','" + Strings.Format(objSI.CurrentDateTime, "yyyy/MM/dd hh:mm:ss tt") + "', '" + objSI.AttachmentName + "', " + Conversions.ToString(objSI.User.UserID) + ", '" + objSI.User.POSCode + "') ";
			}
			objSI.ActivityLog.SQLType = "INSERT";
			objSI.ActivityLog.TableName = "tblSupplierInvoice";
			objSI.ActivityLog.SQL = text;
			objSI.ActivityLog.ShopID = objSI.shop_id;
			UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
			SupplierLedger supplierLedger = new SupplierLedger();
			supplierLedger = FillModelSupplierLedger(objSI);
			CommonDAL commonDAL = new CommonDAL(objSI.AutoInsert);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: true) == 0)
			{
				commonDAL.SaveSupplierLedger(supplierLedger, trans);
			}
			AddDetail(objSI, trans);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: true) == 0 && !SaveVendorAccounts(objSI, trans, Conversions.ToInteger(supplierLedger.SupplierAccountID)))
			{
				throw new Exception("Transaction Failed");
			}
			if (objSI.po_id != 0)
			{
				proChangePOStatus(objSI, trans);
			}
			objSI.ActivityLog.FormAction = "Save";
			objSI.ActivityLog.LogRef = Conversions.ToString(objSI.batch_no);
			objSI.ActivityLog.RefType = "Batch No.";
			objSI.ActivityLog.Source = FormName;
			UtilityDAL.BuildActivityLog(objSI.ActivityLog, trans);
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

	private DataTable Make_DataTable_FromList(List<ProductionInventory> lst)
	{
		DataTable dataTable = new DataTable();
		DataColumn column = new DataColumn("Product_Item_ID", typeof(int));
		dataTable.Columns.Add(column);
		foreach (ProductionInventory item in lst)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = item.Product_Item_ID;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private SupplierLedger FillModelSupplierLedger(SupplierInvoice objSI)
	{
		SupplierLedger supplierLedger = new SupplierLedger();
		try
		{
			supplierLedger.Supplier = new Supplier();
			supplierLedger.Supplier.SupplierID = objSI.supplier_id;
			supplierLedger.Shop = new Shop();
			supplierLedger.Shop.ShopID = objSI.shop_id;
			supplierLedger.Amount = objSI.total_amount;
			supplierLedger.TransactionID = objSI.invoice_id;
			supplierLedger.TransactionType = objSI.batch_type;
			supplierLedger.TransactionDate = objSI.invoice_date;
			supplierLedger.ActivityLog = new ActivityLog();
			supplierLedger.ActivityLog.Source = FormName;
			return supplierLedger;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void proChangePOStatus(SupplierInvoice ObjSI, SqlTransaction trans, string Mode = "Save")
	{
		string text = Conversions.ToString(0);
		try
		{
			string strSql;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Save", TextCompare: true) != 0)
			{
				strSql = (DatalogEntery ? ("Select PO_ID from tblPurchaseOrders where PO_No = " + Conversions.ToString(ObjSI.po_id) + " and Shop_ID = " + Conversions.ToString(ObjSI.shop_id) + " and UserType = '" + ObjSI.UserType + "'") : ("Select PO_ID from tblPurchaseOrders where PO_No = " + Conversions.ToString(ObjSI.po_id)));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
				if (dataRow != null)
				{
					ObjSI.po_id = Conversions.ToInteger(dataRow[0]);
				}
			}
			foreach (ProductionInventory item in ObjSI.lstProInventory)
			{
				strSql = (DatalogEntery ? (" SELECT     SUM(tblProductionInventory.Purchase_qty) AS ReceviedQty   FROM         tblProductionInventory  WHERE   product_item_id = " + Conversions.ToString(item.Product_Item_ID) + "  AND  (tblProductionInventory.Batch_no IN ((  SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No   FROM         tblSupplierInvoice  INNER JOIN  tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id  AND tblSuppPurchaseReturn.shop_id = tblSupplierInvoice.shop_id   WHERE     (tblSupplierInvoice.po_id = " + Conversions.ToString(ObjSI.po_id) + " and tblSupplierInvoice.Shop_ID = " + Conversions.ToString(ObjSI.shop_id) + " and tblSupplierInvoice.UserType = '" + ObjSI.UserType + "')UNION (SELECT     tblSupplierInvoice.batch_no  FROM         tblSupplierInvoice WHERE     (tblSupplierInvoice.po_id = " + Conversions.ToString(ObjSI.po_id) + " and tblSupplierInvoice.Shop_ID = " + Conversions.ToString(ObjSI.shop_id) + " and tblSupplierInvoice.UserType = '" + ObjSI.UserType + "'))))) AND  (shop_id=" + Conversions.ToString(ObjSI.shop_id) + ")") : (" SELECT     SUM(tblProductionInventory.Purchase_qty) AS ReceviedQty   FROM         tblProductionInventory  WHERE   product_item_id = " + Conversions.ToString(item.Product_Item_ID) + "  AND  (tblProductionInventory.Batch_no IN ((  SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No   FROM         tblSupplierInvoice  INNER JOIN  tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id  WHERE     (tblSupplierInvoice.po_id = " + Conversions.ToString(ObjSI.po_id) + ")UNION (SELECT     tblSupplierInvoice.batch_no  FROM         tblSupplierInvoice WHERE     (tblSupplierInvoice.po_id = " + Conversions.ToString(ObjSI.po_id) + ")))))"));
				double num = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
				strSql = (DatalogEntery ? (" SELECT  Sum(po_qty) From tblPurchaseOrderDetail WHERE product_item_id = " + Conversions.ToString(item.Product_Item_ID) + "  AND (po_id = " + Conversions.ToString(ObjSI.po_id) + ") And Shop_id = " + Conversions.ToString(ObjSI.shop_id) + " and UserType = '" + ObjSI.UserType + "' ") : (" SELECT  Sum(po_qty) From tblPurchaseOrderDetail WHERE product_item_id = " + Conversions.ToString(item.Product_Item_ID) + "  AND (po_id = " + Conversions.ToString(ObjSI.po_id) + ")  "));
				double num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
				if (num2 > num)
				{
					text = "1";
					break;
				}
			}
			strSql = (DatalogEntery ? ("Select po_id, Shop_id, Product_Item_Id From tblPurchaseOrderDetail where po_id = " + Conversions.ToString(ObjSI.po_id) + " And Shop_id = " + Conversions.ToString(ObjSI.shop_id) + " and UserType = '" + ObjSI.UserType + " '") : ("Select po_id, Shop_id, Product_Item_Id From tblPurchaseOrderDetail where po_id = " + Conversions.ToString(ObjSI.po_id)));
			DALReports dALReports = new DALReports();
			DataTable dataTable = dALReports.GetDataTable(strSql);
			double num3 = 0.0;
			double num4 = 0.0;
			foreach (DataRow row in dataTable.Rows)
			{
				num3 = GetPOOrderQty(Conversions.ToInteger(row["Product_Item_ID"].ToString()), ObjSI.po_id, Conversions.ToInteger(row["Shop_id"].ToString()), trans, ObjSI.UserType);
				num4 = GetPOReceivedQty(Conversions.ToInteger(row["Product_Item_ID"].ToString()), ObjSI.po_id, Conversions.ToInteger(row["Shop_id"].ToString()), trans, ObjSI.UserType);
				if (num3 > num4)
				{
					text = "1";
				}
			}
			if (Conversions.ToDouble(text) == 0.0)
			{
				text = "2";
			}
			strSql = (DatalogEntery ? ("update tblPurchaseOrders set status ='" + text + "'  where (po_id = '" + Conversions.ToString(ObjSI.po_id) + "') And Shop_id = " + Conversions.ToString(ObjSI.shop_id) + " and UserType = '" + ObjSI.UserType + "'") : ("update tblPurchaseOrders set status ='" + text + "'  where (po_id = '" + Conversions.ToString(ObjSI.po_id) + "') And Shop_id = " + Conversions.ToString(ObjSI.shop_id)));
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ObjSI.ActivityLog.SQLType = "UPDATE";
			ObjSI.ActivityLog.TableName = "tblPurchaseOrders";
			ObjSI.ActivityLog.SQL = strSql;
			ObjSI.ActivityLog.ShopID = ObjSI.shop_id;
			UtilityDAL.BuildSQLLog(ObjSI.ActivityLog, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool SaveVendorAccounts(SupplierInvoice objSI, SqlTransaction trans, int TransID)
	{
		bool flag = false;
		try
		{
			flag = ((!objSI.AutoInsert) ? Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery")) : Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery", BackEnd: true)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			DataView filterDataFromDataTable;
			if (objSI.AutoInsert)
			{
				AccountHeadDAL accountHeadDAL = new AccountHeadDAL();
				DataTable all = accountHeadDAL.GetAll();
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(all, "[Account Code] = 'Vendor Purchase'");
			}
			else
			{
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString()], "[Account Code] = 'Vendor Purchase'");
			}
			string text = (flag ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tblAccountTransactions (account_record_id, shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values (" + Conversions.ToString(new DALReports().GetMaxID("tblAccountTransactions", "account_record_id", objSI.shop_id, trans)), " ,  '"), Conversions.ToString(objSI.shop_id)), "','"), filterDataFromDataTable[0]["Account ID"]), "', '"), Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:m:ss tt")), "','"), objSI.total_amount * -1.0), "','Vendor Purchase','"), TransID), "','Payment made to vendor for purchase','Vendor Cash Purchase','"), Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:m:ss tt")), "' ,'"), objSI.pos_code), "') ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblAccountTransactions (shop_id, account_id, transaction_date, amount, Transaction_Entity, Entity_id, Comments,credit_for,transaction_time,pos_code) values ('" + Conversions.ToString(objSI.shop_id), "','"), filterDataFromDataTable[0]["Account ID"]), "', '"), Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:m:ss tt")), "','"), objSI.total_amount * -1.0), "','Vendor Purchase','"), TransID), "','Payment made to vendor for purchase','Vendor Cash Purchase','"), Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:m:ss tt")), "' ,'"), objSI.pos_code), "') ")));
			SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null);
			objSI.ActivityLog.SQLType = "INSERT";
			objSI.ActivityLog.TableName = "tblAccountTransactions";
			objSI.ActivityLog.SQL = text;
			objSI.ActivityLog.ShopID = objSI.shop_id;
			objSI.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
			return UpdateAccShopBAB(objSI, trans);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private bool UpdateAccShopBAB(SupplierInvoice objSI, SqlTransaction trans)
	{
		bool result;
		try
		{
			string text = "Update tblAccountShopBAB set   Accumulative_balance = Accumulative_balance + " + Conversions.ToString(objSI.invoice_amount * -1.0) + "  where shop_id ='" + Conversions.ToString(objSI.shop_id) + "' and Account_id = (select account_id from tblDefAccountHeads where field_name ='Vendor Purchase')";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			objSI.ActivityLog.SQLType = "UPDATE";
			objSI.ActivityLog.TableName = "tblAccountShopBAB";
			objSI.ActivityLog.SQL = text;
			objSI.ActivityLog.ShopID = objSI.shop_id;
			UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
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

	public bool UpdateVendorAccounts(SupplierInvoice objSI, SqlTransaction trans)
	{
		bool result;
		try
		{
			MaintainShopAcc(objSI, trans);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString()], "[Account Code] = 'Vendor Purchase'");
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tblAccountTransactions set  transaction_date= '" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt"), "', "), " amount= '"), Conversions.ToString(objSI.invoice_amount * -1.0)), "', "), " comments = 'Payment made to vendor for purchase',transaction_time='"), Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt")), "', account_id='"), filterDataFromDataTable[0]["Account ID"]), "' "), " where entity_id='"), objSI.Supp_Account_id), "' and  "), " credit_for = 'Vendor Cash Purchase' "), " and shop_id ='"), objSI.shop_id), "'"));
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			objSI.ActivityLog.SQLType = "UPDATE";
			objSI.ActivityLog.TableName = "tblAccountTransactions";
			objSI.ActivityLog.SQL = text;
			objSI.ActivityLog.ShopID = objSI.shop_id;
			UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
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

	public void MaintainShopAcc(SupplierInvoice objSI, SqlTransaction trans, string Mode = "Update")
	{
		try
		{
			string commandText = "select supp_account_id from tblSupplierAccounts where transaction_id = '" + Conversions.ToString(objSI.invoice_id) + "' and transaction_type = '" + objSI.batch_type + "'";
			int num = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)))));
			if (num != 0)
			{
				commandText = "select account_record_id ,Account_id , amount   from tblAccountTransactions  where shop_id ='" + Conversions.ToString(objSI.shop_id) + "' and Entity_id ='" + Conversions.ToString(num) + "' and Transaction_Entity = 'Vendor Purchase'";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count != 0)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblAccountShopBAB set   Accumulative_balance = Accumulative_balance - ", dataTable.Rows[0]["amount"]), " "), " where shop_id ='"), objSI.shop_id), "'"), " and Account_id ='"), dataTable.Rows[0]["Account_id"]), "'"));
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Delete", TextCompare: true) == 0)
					{
						commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblAccountTransactions where Account_record_id ='", dataTable.Rows[0]["account_record_id"]), "'"), " and  Shop_id ='"), objSI.shop_id), "'"));
						string commandText3 = commandText;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
						objSI.ActivityLog.TableName = "tblAccountTransactions";
						objSI.ActivityLog.SQLType = "DELETE";
						objSI.ActivityLog.SQL = commandText;
						objSI.ActivityLog.ShopID = objSI.shop_id;
						objSI.ActivityLog.Source = FormName;
						UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
					}
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Update", TextCompare: true) == 0)
			{
				UpdateAccShopBAB(objSI, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool UpdateDetail(SupplierInvoice objSI, SqlTransaction trans)
	{
		string text = "";
		checked
		{
			try
			{
				DataTable dataTable = default(DataTable);
				frmProgressBar_Dynamic frmProgressBar_Dynamic2;
				string text2 = default(string);
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "False", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "", TextCompare: true) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice"), "True", TextCompare: true) == 0)
				{
					text2 = "Select product_item_id, isnull(sum(quantity),0) as AvailableQty  from tblshopproductinventory group by product_item_id order by product_item_id";
					frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", 10, "Executing SP for Stock");
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value += 5;
					dataTable = new DALReports().GetDataTable(text2, trans);
					UniqueConstraint constraint = new UniqueConstraint("PID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
					dataTable.Constraints.Add(constraint);
					frmProgressBar_Dynamic2.PB.Value += 5;
					frmProgressBar_Dynamic2.Dispose();
					Application.DoEvents();
					Application.DoEvents();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.DeletedIDs, "", TextCompare: true) != 0)
				{
					funReverseShopInventoryEffect(objSI, trans);
				}
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", objSI.lstProInventory.Count, "Updating GRN");
				if ((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0) | global::Utility.Utility.IsNonReplicatedShop(objSI.shop_id))
				{
					string strSql = "select top  1 with ties product_item_id, product_price from tblDefProductPrice where end_date is null  order by row_number() over (partition by product_item_id order by  start_date desc) ";
					DataTable dataTable2 = new DALReports().GetDataTable(strSql, trans);
					UniqueConstraint constraint2 = new UniqueConstraint("ProductItemID", dataTable2.Columns["product_item_id"], isPrimaryKey: true);
					if (dataTable2.Constraints.Contains("ProductItemID"))
					{
						dataTable2.Constraints.Remove("ProductItemID");
					}
					dataTable2.Constraints.Add(constraint2);
				}
				foreach (ProductionInventory item in objSI.lstProInventory)
				{
					ProductionInventory proInv = item;
					if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(proInv.transfer_quantity, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(proInv.product_ref_no, "", TextCompare: true) == 0, 0, Conversion.Val(proInv.product_ref_no))), 0, TextCompare: true))
					{
						continue;
					}
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					text = ((!proInv.expiry_date.HasValue) ? "NULL" : ("'" + proInv.expiry_date.Value.ToString("yyyy-MM-dd") + "'"));
					SetOldValues(ref proInv, trans);
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(proInv.transfer_quantity, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(proInv.product_ref_no, "", TextCompare: true) == 0, 0, Conversion.Val(proInv.product_ref_no))), 0, TextCompare: true))
					{
						text2 = "Select Count(*) from tblProductionInventory  where  (batch_no = '" + Conversions.ToString(proInv.Batch_No) + "') and (product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "') and (shop_id = '" + Conversions.ToString(proInv.shop_id) + "')Delete From tblProductionInventory  where  (batch_no = '" + Conversions.ToString(proInv.Batch_No) + "') and (product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "') and (shop_id = '" + Conversions.ToString(proInv.shop_id) + "') AND Batch_Type ='" + proInv.batch_type.ToString() + "'";
						int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null));
						if (num > 0)
						{
							objSI.ActivityLog.TableName = "tblProductionInventory";
							objSI.ActivityLog.SQLType = "DELETE";
							objSI.ActivityLog.SQL = text2;
							objSI.ActivityLog.Source = FormName;
							UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(proInv.transfer_quantity, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(proInv.product_ref_no, "", TextCompare: true) == 0, 0, Conversion.Val(proInv.product_ref_no))), 0, TextCompare: true))
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "False", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "", TextCompare: true) == 0))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice"), "True", TextCompare: true) == 0)
							{
								double num2 = 0.0;
								double num3 = 0.0;
								double num4 = 0.0;
								double num5 = 0.0;
								text2 = "SELECT     Max(transaction_date) as LatestDate,  WeightedAvgCost as LatestCost FROM  tblProductionInventory  WHERE   Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + " AND (rtrim(ltrim(str(shop_id))) + '-' + rtrim(ltrim(str(Batch_no))) <> '" + Conversions.ToString(objSI.shop_id) + "-" + Conversions.ToString(objSI.batch_no) + "')   AND Batch_Type ='" + proInv.batch_type.ToString() + "' Group by WeightedAvgCost ";
								DateTime dateTime = proInv.transaction_date;
								double weightedAvgCost = 0.0;
								DataTable dataTable3 = new DALReports().GetDataTable(text2, trans);
								if (dataTable3.Rows.Count > 0)
								{
									dateTime = Conversions.ToDate(dataTable3.Rows[0]["LatestDate"]);
									weightedAvgCost = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[0]["LatestCost"]))) ? Conversions.ToDouble(dataTable3.Rows[0]["LatestCost"]) : 0.0);
								}
								dataTable3 = null;
								if (DateTime.Compare(Conversions.ToDate(Strings.Format(dateTime, "yyyy/MM/dd hh:m:ss tt")), Conversions.ToDate(Strings.Format(proInv.transaction_date, "yyyy/MM/dd hh:m:ss tt"))) < 0)
								{
									proInv.AllowUpdateSKUCost = true;
									text2 = "SELECT  WeightedAvgCost, transaction_date  FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM   tblProductionInventory AS tblProductionInventory_1     WHERE batch_type='Purchase' and  (rtrim(ltrim(str(shop_id))) + '-' + rtrim(ltrim(str(Batch_no))) <> '" + Conversions.ToString(objSI.shop_id) + "-" + Conversions.ToString(objSI.batch_no) + "')  AND  (Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + ")  and Batch_type = '" + proInv.batch_type + "'))  and (Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + ") ";
									DataTable dataTable4 = new DALReports().GetDataTable(text2, trans);
									if (dataTable4.Rows.Count > 0)
									{
										num3 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable4.Rows[0]["WeightedAvgCost"]));
									}
									else
									{
										text2 = "Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + ") ";
										DataTable dataTable5 = new DALReports().GetDataTable(text2, trans);
										num3 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable5.Rows[0]["Avg_Cost_Price"]));
									}
									dataTable4 = null;
									DataRow dataRow = dataTable.Rows.Find(proInv.Product_Item_ID);
									if (dataRow != null)
									{
										num2 = Conversions.ToDouble(dataRow["AvailableQty"].ToString());
									}
									num4 = proInv.transfer_quantity;
									num5 = Math.Round(proInv.Product_Unit_Price, 6);
									text2 = "SELECT     transfer_quantity, Product_Unit_Price FROM  tblProductionInventory  WHERE   shop_id = '" + Conversions.ToString(objSI.shop_id) + "' AND Batch_no  = '" + Conversions.ToString(objSI.batch_no) + "'   And Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + "  AND batch_type = '" + objSI.batch_type.ToString() + "'";
									double num6 = 0.0;
									double num7 = 0.0;
									DataTable dataTable6 = new DALReports().GetDataTable(text2, trans);
									if (dataTable6.Rows.Count > 0)
									{
										num6 = Conversions.ToDouble(dataTable6.Rows[0]["transfer_quantity"]);
										num7 = Conversions.ToDouble(dataTable6.Rows[0]["Product_Unit_Price"]);
									}
									dataTable6 = null;
									proInv.WeightedAvgCost = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num3 * (num2 - num6) + num4 * num5, Interaction.IIf(num2 - num6 + num4 == 0.0, 1, num2 - num6 + num4)));
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(proInv.WeightedAvgCost.ToString(), "NaN", TextCompare: true) == 0)
									{
										proInv.WeightedAvgCost = 0.0;
									}
								}
								else if (DateTime.Compare(Conversions.ToDate(Strings.Format(dateTime, "yyyy/MM/dd hh:m:ss tt")), Conversions.ToDate(Strings.Format(proInv.transaction_date, "yyyy/MM/dd hh:m:ss tt"))) > 0)
								{
									proInv.AllowUpdateSKUCost = false;
									proInv.WeightedAvgCost = weightedAvgCost;
								}
								else if (DateTime.Compare(Conversions.ToDate(Strings.Format(dateTime, "yyyy/MM/dd hh:m:ss tt")), Conversions.ToDate(Strings.Format(proInv.transaction_date, "yyyy/MM/dd hh:m:ss tt"))) == 0)
								{
									proInv.AllowUpdateSKUCost = true;
									text2 = "SELECT  WeightedAvgCost, transaction_date  FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM   tblProductionInventory AS tblProductionInventory_1     WHERE  batch_type='Purchase' and (rtrim(ltrim(str(shop_id))) + '-' + rtrim(ltrim(str(Batch_no))) <> '" + Conversions.ToString(objSI.shop_id) + "-" + Conversions.ToString(objSI.batch_no) + "')  AND  (Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + ")  and Batch_type = '" + proInv.batch_type + "'))  and (Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + ") ";
									DataTable dataTable7 = new DALReports().GetDataTable(text2, trans);
									if (dataTable7.Rows.Count > 0)
									{
										num3 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable7.Rows[0]["WeightedAvgCost"]));
									}
									else
									{
										text2 = "Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + ") ";
										DataTable dataTable8 = new DALReports().GetDataTable(text2, trans);
										num3 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable8.Rows[0]["Avg_Cost_Price"]));
									}
									text2 = "SELECT     Transaction_Date FROM  tblProductionInventory  WHERE  batch_type='" + objSI.batch_type.ToString() + "' and shop_id = '" + Conversions.ToString(objSI.shop_id) + "' AND Batch_no  = '" + Conversions.ToString(objSI.batch_no) + "'   And Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + " ";
									DataTable dataTable9 = new DALReports().GetDataTable(text2, trans);
									DateTime transaction_date = proInv.transaction_date;
									if (dataTable9.Rows.Count > 0)
									{
										transaction_date = Conversions.ToDate(dataTable9.Rows[0]["Transaction_Date"]);
									}
									dataTable9 = null;
									DataRow dataRow2 = dataTable.Rows.Find(proInv.Product_Item_ID);
									if (dataRow2 != null)
									{
										num2 = Conversions.ToDouble(dataRow2["AvailableQty"].ToString());
									}
									num4 = proInv.transfer_quantity;
									num5 = Math.Round(proInv.Product_Unit_Price, 6);
									text2 = "SELECT     transfer_quantity, Product_Unit_Price FROM  tblProductionInventory  WHERE   shop_id = '" + Conversions.ToString(objSI.shop_id) + "' AND Batch_no  = '" + Conversions.ToString(objSI.batch_no) + "'   And Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + "  AND batch_type = '" + objSI.batch_type.ToString() + "'";
									double num8 = 0.0;
									double num9 = 0.0;
									DataTable dataTable10 = new DALReports().GetDataTable(text2, trans);
									if (dataTable10.Rows.Count > 0)
									{
										num8 = Conversions.ToDouble(dataTable10.Rows[0]["transfer_quantity"]);
										num9 = Conversions.ToDouble(dataTable10.Rows[0]["Product_Unit_Price"]);
									}
									dataTable10 = null;
									proInv.WeightedAvgCost = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num3 * (num2 - num8) + num4 * num5, Interaction.IIf(num2 - num8 + num4 == 0.0, 1, num2 - num8 + num4)));
									if (proInv.WeightedAvgCost == 0.0)
									{
										text2 = "Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + ") ";
										DataTable dataTable11 = new DALReports().GetDataTable(text2, trans);
										num3 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable11.Rows[0]["Avg_Cost_Price"]));
										proInv.WeightedAvgCost = num3;
									}
									else
									{
										proInv.WeightedAvgCost = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num3 * (num2 - num8) + num4 * num5, Interaction.IIf(num2 - num8 + num4 == 0.0, 1, num2 - num8 + num4)));
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(proInv.WeightedAvgCost.ToString(), "NaN", TextCompare: true) == 0)
									{
										proInv.WeightedAvgCost = 0.0;
									}
								}
							}
							else
							{
								proInv.AllowUpdateSKUCost = false;
								text2 = "Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(proInv.Product_Item_ID) + ") ";
								proInv.WeightedAvgCost = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
							}
						}
						else
						{
							proInv.AllowUpdateSKUCost = false;
							proInv.WeightedAvgCost = proInv.Product_Unit_Price;
						}
						int num10 = 0;
						string text3 = string.Empty;
						DataRow dataRow3 = ((objSI.po_id <= 0) ? new SaleAndReturnDAL().GetTaxInfo(proInv.Product_Item_ID, trans) : GetTaxInfo(proInv.Product_Item_ID, objSI.po_id, objSI.shop_id, objSI.UserType, trans));
						if (dataRow3 != null)
						{
							text3 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), string.Empty, RuntimeHelpers.GetObjectValue(dataRow3[1])));
							num10 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[0])), 0, RuntimeHelpers.GetObjectValue(dataRow3[0])));
						}
						text2 = "Update tblProductionInventory set transaction_date = '" + Strings.Format(proInv.transaction_date, "yyyy/MM/dd hh:m:ss tt") + "' , shop_id = '" + Conversions.ToString(proInv.shop_id) + "', product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "',  transfer_quantity = '" + Conversions.ToString(proInv.transfer_quantity) + "', comments ='" + proInv.comments.Trim().Replace("'", "''") + "', Gross_Unit_Price = " + Conversions.ToString(Math.Round(proInv.Gross_Unit_Price, 6)) + ",product_ref_no= '" + proInv.product_ref_no + "',expiry_date=" + text + ",Product_distcount=" + Conversions.ToString(proInv.Product_distcount) + ",product_sampling = " + Conversions.ToString(proInv.Product_Sampling) + ",product_Scheme=" + Conversions.ToString(proInv.Product_scheme) + ",product_batch_no='" + proInv.product_batch_no.Replace("'", "''") + "' ,  Purchase_qty='" + Conversions.ToString(proInv.Purchase_qty) + "',Sale_Tax=" + Conversions.ToString(proInv.Sale_Tax) + ", Product_Discount_amount  =" + Conversions.ToString(Math.Round(proInv.Product_Discount_amount, 6)) + " ,Sale_Tax_Amount =" + Conversions.ToString(Math.Round(proInv.Sale_Tax_Amount, 6)) + " ,price=" + Conversions.ToString(proInv.price) + ",pro_Weight =" + Conversions.ToString(proInv.pro_Weight) + ", product_unit_price =" + Conversions.ToString(Math.Round(proInv.Product_Unit_Price, 6)) + ", Purchase_factor = " + Conversions.ToString(proInv.Purchase_factor) + ", TaxCode = '" + text3 + "' ,  TaxCodeId = " + Conversions.ToString(num10);
						text2 = text2 + " , WeightedAvgCost = " + Conversions.ToString(proInv.WeightedAvgCost);
						text2 = text2 + " where  (batch_no = '" + Conversions.ToString(proInv.Batch_No) + "') and (product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "') and (shop_id = '" + Conversions.ToString(proInv.shop_id) + "') AND batch_type = '" + objSI.batch_type.ToString() + "'";
						string commandText = text2;
						long RecrodAffected = 0L;
						if (unchecked(0 - (SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected) ? 1 : 0)) == 0)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(proInv.transfer_quantity, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(proInv.product_ref_no, "", TextCompare: true) == 0, 0, Conversion.Val(proInv.product_ref_no))), 0, TextCompare: true))
							{
								if (!DatalogEntery)
								{
									text2 = "insert into tblProductionInventory (transaction_date,                shop_id,                     product_item_id,                        transfer_quantity,                  comments ,                          batch_no,                           batch_type,                     Gross_Unit_Price, product_ref_no,     expiry_date,                            Product_distcount,                      product_Sampling,                   Product_Scheme,                         product_batch_no,                       Purchase_qty,                       Purchase_Unit,                      Purchase_factor,                       sale_tax,                     Product_Discount_amount ,               Sale_Tax_Amount,                    Tax_At_Retail_Price,                        price ,             pro_Weight , Product_Unit_Price, WeightedAvgCost, TaxCode, TaxCodeId )  values (                '" + Strings.Format(proInv.transaction_date, "yyyy/MM/dd hh:m:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(proInv.Product_Item_ID) + "','" + Conversions.ToString(proInv.transfer_quantity) + "',N'" + proInv.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(proInv.Batch_No) + "',N'" + proInv.batch_type + "'," + Conversions.ToString(Math.Round(proInv.Gross_Unit_Price, 6)) + ",N'" + proInv.product_ref_no + "'," + text + "," + Conversions.ToString(proInv.Product_distcount) + "," + Conversions.ToString(proInv.Product_Sampling) + "," + Conversions.ToString(proInv.Product_scheme) + ",N'" + proInv.product_batch_no.Replace("'", "''") + "','" + Conversions.ToString(proInv.Purchase_qty) + "','" + proInv.Purchase_Unit.Trim().Replace("'", "''") + "','" + Conversions.ToString(proInv.Purchase_factor) + "'," + Conversions.ToString(proInv.Sale_Tax) + "," + Conversions.ToString(Math.Round(proInv.Product_Discount_amount, 6)) + "," + Conversions.ToString(Math.Round(proInv.Sale_Tax_Amount, 6)) + " ,'" + Conversions.ToString(proInv.Tax_At_Retail_Price) + "'," + Conversions.ToString(proInv.price) + "," + Conversions.ToString(proInv.pro_Weight) + "," + Conversions.ToString(Math.Round(proInv.Product_Unit_Price, 6)) + ", " + Conversions.ToString(proInv.WeightedAvgCost) + ", '" + text3 + "', " + Conversions.ToString(num10) + " ) Select Ident_Current('tblProductionInventory')";
								}
								else
								{
									long num11 = new DALReports().GetMaxID("tblProductionInventory", "production_inventory_id", proInv.shop_id, trans);
									text2 = "insert into tblProductionInventory (production_inventory_id, transaction_date,                shop_id,                     product_item_id,                        transfer_quantity,                  comments ,                          batch_no,                           batch_type,                     Gross_Unit_Price, product_ref_no,     expiry_date,                            Product_distcount,                      product_Sampling,                   Product_Scheme,                         product_batch_no,                       Purchase_qty,                       Purchase_Unit,                      Purchase_factor,                       sale_tax,                     Product_Discount_amount ,               Sale_Tax_Amount,                    Tax_At_Retail_Price,                        price ,             pro_Weight , Product_Unit_Price, WeightedAvgCost, Exchange_Rate, TaxCode, TaxCodeId )  values (" + Conversions.ToString(num11) + ", '" + Strings.Format(proInv.transaction_date, "yyyy/MM/dd hh:m:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(proInv.Product_Item_ID) + "','" + Conversions.ToString(proInv.transfer_quantity) + "',N'" + proInv.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(proInv.Batch_No) + "',N'" + proInv.batch_type + "'," + Conversions.ToString(Math.Round(proInv.Gross_Unit_Price, 6)) + ",N'" + proInv.product_ref_no + "'," + text + "," + Conversions.ToString(proInv.Product_distcount) + "," + Conversions.ToString(proInv.Product_Sampling) + "," + Conversions.ToString(proInv.Product_scheme) + ",N'" + proInv.product_batch_no.Replace("'", "''") + "','" + Conversions.ToString(proInv.Purchase_qty) + "','" + proInv.Purchase_Unit.Trim().Replace("'", "''") + "','" + Conversions.ToString(proInv.Purchase_factor) + "'," + Conversions.ToString(proInv.Sale_Tax) + "," + Conversions.ToString(Math.Round(proInv.Product_Discount_amount, 6)) + "," + Conversions.ToString(Math.Round(proInv.Sale_Tax_Amount, 6)) + " ,'" + Conversions.ToString(proInv.Tax_At_Retail_Price) + "'," + Conversions.ToString(proInv.price) + "," + Conversions.ToString(proInv.pro_Weight) + "," + Conversions.ToString(Math.Round(proInv.Product_Unit_Price, 6)) + ", " + Conversions.ToString(proInv.WeightedAvgCost) + ", " + Conversions.ToString(proInv.ExchangeRate) + " , '" + text3 + "'," + Conversions.ToString(num10) + " )";
								}
								string commandText2 = text2;
								RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
								proInv.ActivityLog.SQLType = "INSERT";
							}
						}
						else
						{
							proInv.ActivityLog.SQLType = "UPDATE";
						}
					}
					else
					{
						proInv.ActivityLog.SQLType = "UPDATE";
					}
					proInv.ActivityLog.TableName = "tblProductionInventory";
					proInv.ActivityLog.SQL = text2;
					proInv.ActivityLog.ShopID = proInv.shop_id;
					proInv.ActivityLog.Source = FormName;
					proInv.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLog(proInv.ActivityLog, trans);
					if (!CommonDAL.SaveShopProductionInventory(proInv, trans, objSI.BeforeLastPhyAuditDate, "", null, FormName))
					{
						throw new Exception("Can't Update Shop Inventory, Transaction Failed");
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					AddRFIDs(objSI, trans);
				}
				if ((((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0) | global::Utility.Utility.IsNonReplicatedShop(objSI.shop_id) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "True".ToUpper(), TextCompare: true) == 0)) & Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price"))) && objSI.UpdateR_Price != null && objSI.UpdateR_Price.Count != 0)
				{
					int num12 = 0;
					int num13 = objSI.UpdateR_Price.Count - 1;
					num12 = 0;
					while (true)
					{
						int num14 = num12;
						int num15 = num13;
						if (num14 > num15)
						{
							break;
						}
						string key = objSI.UpdateR_Price.GetKey(num12);
						double retail_Price = Conversions.ToDouble(objSI.UpdateR_Price[key]);
						Update_Retail_Price(objSI, Conversions.ToInteger(key), retail_Price, trans);
						num12++;
					}
				}
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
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
	}

	private bool funReverseShopInventoryEffect(SupplierInvoice objSI, SqlTransaction trans)
	{
		checked
		{
			bool result;
			try
			{
				string strSql;
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "False", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting"), "", TextCompare: true) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice"), "True", TextCompare: true) == 0)
				{
					strSql = "Select product_item_id, isnull(sum(quantity),0) as AvailableQty  from tblshopproductinventory group by product_item_id order by product_item_id";
					DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
					UniqueConstraint constraint = new UniqueConstraint("PID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
					dataTable.Constraints.Add(constraint);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.DeletedIDs, "", TextCompare: true) != 0)
					{
						string[] array = objSI.DeletedIDs.Split(',');
						long num = 0L;
						long num2 = array.Length - 1;
						long num3 = num;
						while (true)
						{
							long num4 = num3;
							long num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							double num6 = 0.0;
							double num7 = 0.0;
							double num8 = 0.0;
							double num9 = 0.0;
							objSI.ProInv.AllowUpdateSKUCost = true;
							strSql = "SELECT     WeightedAvgCost, transaction_date  FROM  tblProductionInventory  WHERE   (shop_id = '" + Conversions.ToString(objSI.shop_id) + "' AND Batch_no = '" + Conversions.ToString(objSI.batch_no) + "')  And (Product_Item_ID = " + array[(int)num3] + ")  and Batch_type = '" + objSI.batch_type + "'";
							DataTable dataTable2 = new DALReports().GetDataTable(strSql, trans);
							DateTime dateTime = ((dataTable2.Rows.Count <= 0) ? Conversions.ToDate(Strings.Format(objSI.ProInv.transaction_date, "yyyy/MM/dd hh:m:ss tt")) : Conversions.ToDate(Strings.Format(Conversions.ToDate(dataTable2.Rows[0]["transaction_date"].ToString()), "yyyy/MM/dd hh:m:ss tt")));
							strSql = "SELECT     WeightedAvgCost, transaction_date  FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM   tblProductionInventory AS tblProductionInventory_1     WHERE   (rtrim(ltrim(str(shop_id))) + '-' + rtrim(ltrim(str(Batch_no))) <> '" + Conversions.ToString(objSI.shop_id) + "-" + Conversions.ToString(objSI.batch_no) + "') AND  (Product_Item_ID = " + array[(int)num3] + ")  and Batch_type = '" + objSI.batch_type + "'))  and (Product_Item_ID = " + array[(int)num3] + ") ";
							dataTable2 = new DALReports().GetDataTable(strSql, trans);
							if (dataTable2.Rows.Count > 0)
							{
								if (DateTime.Compare(Conversions.ToDate(Strings.Format(Conversions.ToDate(dataTable2.Rows[0]["transaction_date"].ToString()), "yyyy/MM/dd hh:m:ss tt")), Conversions.ToDate(Strings.Format(dateTime, "yyyy/MM/dd hh:m:ss tt"))) >= 0)
								{
									num7 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable2.Rows[0]["WeightedAvgCost"]));
									objSI.ProInv.AllowUpdateSKUCost = false;
								}
								else
								{
									num7 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable2.Rows[0]["WeightedAvgCost"]));
									objSI.ProInv.AllowUpdateSKUCost = true;
									DataRow dataRow = dataTable.Rows.Find(array[(int)num3]);
									if (dataRow != null)
									{
										num6 = Conversions.ToDouble(dataRow["AvailableQty"].ToString());
									}
									strSql = "SELECT     transfer_quantity, Product_Unit_Price FROM  tblProductionInventory  WHERE   shop_id = '" + Conversions.ToString(objSI.shop_id) + "' AND Batch_no  = '" + Conversions.ToString(objSI.batch_no) + "'   And Product_Item_ID = " + array[(int)num3] + "  AND batch_type = '" + objSI.batch_type.ToString() + "'";
									double num10 = 0.0;
									double num11 = 0.0;
									DataTable dataTable3 = new DALReports().GetDataTable(strSql, trans);
									if (dataTable3.Rows.Count > 0)
									{
										num10 = Conversions.ToDouble(dataTable3.Rows[0]["transfer_quantity"]);
										num11 = Conversions.ToDouble(dataTable3.Rows[0]["Product_Unit_Price"]);
									}
									dataTable3 = null;
									if (num7 <= 0.0)
									{
										strSql = "Select Avg_Cost_Price from tblproductitem where Product_Item_ID = " + array[(int)num3];
										DataTable dataTable4 = new DALReports().GetDataTable(strSql, trans);
										if (dataTable4.Rows.Count > 0)
										{
											num7 = Conversions.ToDouble(dataTable4.Rows[0]["Avg_Cost_Price"]);
										}
									}
									objSI.ProInv.WeightedAvgCost = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num7 * (num6 - num10) + num8 * num9, Interaction.IIf(num6 - num10 + num8 == 0.0, 1, num6 - num10 + num8)));
									if (objSI.ProInv.WeightedAvgCost == 0.0)
									{
										strSql = "Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + array[(int)num3] + ") ";
										DataTable dataTable5 = new DALReports().GetDataTable(strSql, trans);
										num7 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable5.Rows[0]["Avg_Cost_Price"]));
										objSI.ProInv.WeightedAvgCost = num7;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.ProInv.WeightedAvgCost.ToString(), "NaN", TextCompare: true) == 0)
									{
										objSI.ProInv.WeightedAvgCost = 0.0;
									}
								}
							}
							else
							{
								objSI.ProInv.AllowUpdateSKUCost = true;
								strSql = "Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + array[(int)num3] + ") ";
								DataTable dataTable6 = new DALReports().GetDataTable(strSql, trans);
								num7 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable6.Rows[0]["Avg_Cost_Price"]));
								DataRow dataRow2 = dataTable.Rows.Find(array[(int)num3]);
								if (dataRow2 != null)
								{
									num6 = Conversions.ToDouble(dataRow2["AvailableQty"].ToString());
								}
								strSql = "SELECT     transfer_quantity, Product_Unit_Price FROM  tblProductionInventory  WHERE   shop_id = '" + Conversions.ToString(objSI.shop_id) + "' AND Batch_no  = '" + Conversions.ToString(objSI.batch_no) + "'   And Product_Item_ID = " + array[(int)num3] + "  AND batch_type = '" + objSI.batch_type.ToString() + "'";
								double num12 = 0.0;
								double num13 = 0.0;
								DataTable dataTable7 = new DALReports().GetDataTable(strSql, trans);
								if (dataTable7.Rows.Count > 0)
								{
									num12 = Conversions.ToDouble(dataTable7.Rows[0]["transfer_quantity"]);
									num13 = Conversions.ToDouble(dataTable7.Rows[0]["Product_Unit_Price"]);
								}
								dataTable7 = null;
								num8 = num12;
								num9 = num13;
								if (num7 <= 0.0)
								{
									strSql = "Select Avg_Cost_Price from tblproductitem where Product_Item_ID = " + array[(int)num3];
									DataTable dataTable8 = new DALReports().GetDataTable(strSql, trans);
									if (dataTable8.Rows.Count > 0)
									{
										num7 = Conversions.ToDouble(dataTable8.Rows[0]["Avg_Cost_Price"]);
									}
								}
								objSI.ProInv.WeightedAvgCost = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num7 * (num6 - num12) + num8 * num9, Interaction.IIf(num6 - num12 + num8 == 0.0, 1, num6 - num12 + num8)));
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.ProInv.WeightedAvgCost.ToString(), "NaN", TextCompare: true) == 0)
								{
									objSI.ProInv.WeightedAvgCost = 0.0;
								}
							}
							dataTable2 = null;
							long num14 = objSI.ProInv.Product_Item_ID;
							objSI.ProInv.Product_Item_ID = Conversions.ToInteger(array[(int)num3]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice"), "False", TextCompare: true) != 0)
							{
								CommonDAL.UpdateCostPrice(objSI.ProInv, trans);
							}
							objSI.ProInv.Product_Item_ID = (int)num14;
							num3++;
						}
					}
				}
				long RecrodAffected;
				if (!objSI.BeforeLastPhyAuditDate)
				{
					strSql = "SELECT * FROM tblShopProductInventory, tblProductionInventory WHERE (tblProductionInventory.Batch_No = " + Conversions.ToString(objSI.batch_no) + " AND (tblShopProductInventory.shop_id = tblProductionInventory.shop_id) AND (tblProductionInventory.batch_type = '" + objSI.batch_type + "' AND tblShopProductInventory.Product_Item_ID = tblProductionInventory.Product_Item_ID) And (tblProductionInventory.Product_Item_ID  in ( " + objSI.DeletedIDs + ")))";
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSql, SQLHelper.CON_STR);
					DataTable dataTable9 = new DataTable();
					sqlDataAdapter.Fill(dataTable9);
					foreach (DataRow row in dataTable9.Rows)
					{
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblShopProductInventory Set tblShopProductInventory.quantity =  tblShopProductInventory.quantity - ", row["transfer_quantity"]), " WHERE tblShopProductInventory.shop_id = "), row["shop_id"]), " AND tblShopProductInventory.Product_Item_ID = "), row["Product_Item_ID"]));
						string commandText = strSql;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					}
					objSI.ActivityLog.SQL = strSql;
					objSI.ActivityLog.SQLType = "UPDATE";
					objSI.ActivityLog.TableName = "tblShopProductInventory";
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				}
				strSql = "Delete from tblProductionInventory where (shop_id = '" + Conversions.ToString(objSI.shop_id) + "') and (batch_no = '" + Conversions.ToString(objSI.batch_no) + "') and (Product_Item_ID  in (" + objSI.DeletedIDs + ")) AND (dbo.tblProductionInventory.batch_type = '" + objSI.batch_type + "')";
				string commandText2 = strSql;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				objSI.ActivityLog.SQL = strSql;
				objSI.ActivityLog.SQLType = "DELETE";
				objSI.ActivityLog.TableName = "tblProductionInventory";
				UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Enable_Serialized_Inventory").ToUpper()))
				{
					strSql = "Delete from tblSerializedInventory where ShopID = " + Conversions.ToString(objSI.shop_id) + " and BatchNo = " + Conversions.ToString(objSI.batch_no) + " and ProductItemID in (" + objSI.DeletedIDs + ")";
					string commandText3 = strSql;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.TableName = "tblSerializedInventory";
					objSI.ActivityLog.SQL = strSql;
					objSI.ActivityLog.ShopID = objSI.shop_id;
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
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
	}

	public bool AutoUpdate_AssemblyCost(int Product_Item_Id, SqlTransaction trans, bool CheckChange = false)
	{
		string text = "";
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				text = "Select Product_Item_ID_Part from tblDefProductAssembly where Product_Item_ID_Part = " + Conversions.ToString(Product_Item_Id) + " ";
				DALReports dALReports = new DALReports();
				DataRow dataRow = dALReports.ReturnDataRow(text, trans);
				text = "";
				if (dataRow != null)
				{
					text = "Select Product_Item_ID_Assembly from tblDefProductAssembly where Product_Item_ID_Part = " + Conversions.ToString(Product_Item_Id) + " ";
					DataTable dataTable2 = dALReports.GetDataTable(text, trans);
					text = "";
					int num = dataTable2.Rows.Count - 1;
					int num2 = 0;
					double num8 = default(double);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						text = "Select PA.Product_Item_ID_Part, PA.Quantity, PItem.Avg_Cost_Price from tblDefProductAssembly PA  Inner join tblProductItem PItem on PA.Product_Item_ID_Part = PItem.Product_Item_ID  where PA.Product_Item_ID_Assembly = " + dataTable2.Rows[num2]["Product_Item_ID_Assembly"].ToString() + " ";
						dataTable = dALReports.GetDataTable(text, trans);
						int num5 = dataTable.Rows.Count - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							num8 += Conversions.ToDouble(dataTable.Rows[num6]["Avg_Cost_Price"].ToString()) * Conversions.ToDouble(dataTable.Rows[num6]["Quantity"].ToString());
							num6++;
						}
						text = "";
						text = "Update tblProductItem Set Avg_Cost_Price = " + Conversions.ToString(num8) + " Where Product_Item_ID = " + dataTable2.Rows[num2]["Product_Item_ID_Assembly"].ToString() + "";
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
						ActivityLog activityLog = new ActivityLog();
						activityLog.SQLType = "Update";
						activityLog.TableName = "tblProductItem";
						activityLog.SQL = text;
						activityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLog(activityLog, trans);
						text = "update tblproductitem set avg_cost_price = " + Conversions.ToString(num8) + " where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and product_item_id = " + dataTable2.Rows[num2]["Product_Item_ID_Assembly"].ToString() + "";
						activityLog.SQLType = "Update";
						activityLog.TableName = "tblProductItem";
						activityLog.SQL = text;
						activityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
						num8 = 0.0;
						AutoUpdate_AssemblyCost(Conversions.ToInteger(dataTable2.Rows[num2]["Product_Item_ID_Assembly"]), trans);
						num2++;
					}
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
			}
			bool result = default(bool);
			return result;
		}
	}

	public bool AddDetail(SupplierInvoice objSI, SqlTransaction trans)
	{
		string text = "NULL";
		checked
		{
			try
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				if (!objSI.AutoInsert)
				{
					empty = global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting");
					empty2 = global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice");
					empty3 = global::Utility.Utility.GetSystemConfigurationValue("Version");
				}
				else
				{
					empty = global::Utility.Utility.GetSystemConfigurationValue("AllowGRNPosting", BackEnd: true);
					empty2 = global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice", BackEnd: true);
					empty3 = global::Utility.Utility.GetSystemConfigurationValue("Version", BackEnd: true);
				}
				DataTable dataTable = default(DataTable);
				frmProgressBar_Dynamic frmProgressBar_Dynamic2;
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "False", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "", TextCompare: true) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "True", TextCompare: true) == 0)
				{
					string strSql = "Select product_item_id, isnull(sum(quantity),0) as AvailableQty  from tblshopproductinventory group by product_item_id order by product_item_id";
					frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", 10, "Executing SP for Stock");
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value += 5;
					dataTable = new DALReports().GetDataTable(strSql, trans);
					UniqueConstraint constraint = new UniqueConstraint("PID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
					dataTable.Constraints.Add(constraint);
					frmProgressBar_Dynamic2.PB.Value += 5;
					frmProgressBar_Dynamic2.Dispose();
					Application.DoEvents();
					Application.DoEvents();
				}
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", objSI.lstProInventory.Count, "Saving GRN");
				bool flag = false;
				flag = (objSI.AutoInsert ? global::Utility.Utility.IsNonReplicatedShop(objSI.shop_id, backend: true) : global::Utility.Utility.IsNonReplicatedShop(objSI.shop_id));
				DataTable dataTable2 = default(DataTable);
				if ((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(empty3, "f")) == 1.0) | flag | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "True".ToUpper(), TextCompare: true) == 0))
				{
					string strSql2 = "select top 1 with ties product_item_id, product_price as Price from tblDefProductPrice where end_date is null  order by row_number() over (partition by product_item_id order by start_date desc) ";
					dataTable2 = new DALReports().GetDataTable(strSql2, trans);
					UniqueConstraint constraint2 = new UniqueConstraint("ProductItemID", dataTable2.Columns["product_item_id"], isPrimaryKey: true);
					if (dataTable2.Constraints.Contains("ProductItemID"))
					{
						dataTable2.Constraints.Remove("ProductItemID");
					}
					dataTable2.Constraints.Add(constraint2);
				}
				foreach (ProductionInventory item in objSI.lstProInventory)
				{
					if (objSI.DisableDate)
					{
						item.transaction_date = objSI.CurrentDateTime;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(item.transfer_quantity, Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.product_ref_no, "", TextCompare: true) == 0, 0, Conversion.Val(item.product_ref_no))), 0, TextCompare: true))
					{
						Application.DoEvents();
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						text = ((!item.expiry_date.HasValue) ? "NULL" : ("'" + item.expiry_date.Value.ToString("yyyy-MM-dd") + "'"));
						string strSql;
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "False", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "", TextCompare: true) == 0))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "True", TextCompare: true) == 0)
							{
								num = 0.0;
								num2 = 0.0;
								item.AllowUpdateSKUCost = true;
								strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     Avg_Cost_Price as WeightedAvgCost, transaction_date  FROM  tblProductionInventory inner join tblProductITem  on tblProductionInventory.Product_item_id = tblProductITem.Product_item_id  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM   tblProductionInventory AS tblProductionInventory_1     WHERE  (Product_Item_ID = " + Conversions.ToString(item.Product_Item_ID) + ") and Batch_type = '" + item.batch_type + "'))  and (tblProductionInventory.Product_Item_ID = " + Conversions.ToString(item.Product_Item_ID) + ") ") : ("SELECT     Avg_Cost_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as WeightedAvgCost, transaction_date  FROM  tblProductionInventory inner join tblProductITem  on tblProductionInventory.Product_item_id = tblProductITem.Product_item_id  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM   tblProductionInventory AS tblProductionInventory_1     WHERE  (Product_Item_ID = " + Conversions.ToString(item.Product_Item_ID) + ") and Batch_type = '" + item.batch_type + "') and shop_id = " + Conversions.ToString(item.shop_id) + ")  and (tblProductionInventory.Product_Item_ID = " + Conversions.ToString(item.Product_Item_ID) + ") "));
								DataTable dataTable3 = new DALReports().GetDataTable(strSql, trans);
								if (dataTable3.Rows.Count > 0)
								{
									if (DateTime.Compare(Conversions.ToDate(Strings.Format(Conversions.ToDate(dataTable3.Rows[0]["transaction_date"].ToString()), "yyyy/MM/dd hh:m:ss tt")), Conversions.ToDate(Strings.Format(item.transaction_date, "yyyy/MM/dd hh:m:ss tt"))) >= 0)
									{
										num2 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable3.Rows[0]["WeightedAvgCost"]));
										item.WeightedAvgCost = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable3.Rows[0]["WeightedAvgCost"]));
										item.AllowUpdateSKUCost = false;
									}
									else
									{
										num2 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable3.Rows[0]["WeightedAvgCost"]));
										item.AllowUpdateSKUCost = true;
										DataRow dataRow = dataTable.Rows.Find(item.Product_Item_ID);
										if (dataRow != null)
										{
											num = Conversions.ToDouble(dataRow["AvailableQty"].ToString());
										}
										num3 = item.transfer_quantity;
										num4 = Math.Round(item.Product_Unit_Price, 6);
										item.WeightedAvgCost = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num * num2 + num3 * num4, Interaction.IIf(Conversion.Val(num + num3) == 0.0, 1, num + num3)));
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.WeightedAvgCost.ToString(), "NaN", TextCompare: true) == 0)
										{
											item.WeightedAvgCost = 0.0;
										}
									}
								}
								else
								{
									strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(item.Product_Item_ID) + ") ") : ("Select Avg_Cost_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(item.Product_Item_ID) + ") "));
									DataTable dataTable4 = new DALReports().GetDataTable(strSql, trans);
									if (dataTable4.Rows.Count > 0)
									{
										num2 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable4.Rows[0]["Avg_Cost_Price"]));
										item.AllowUpdateSKUCost = true;
									}
									DataRow dataRow2 = dataTable.Rows.Find(item.Product_Item_ID);
									if (dataRow2 != null)
									{
										num = Conversions.ToDouble(dataRow2["AvailableQty"].ToString());
									}
									num3 = item.transfer_quantity;
									num4 = Math.Round(item.Product_Unit_Price, 6);
									item.WeightedAvgCost = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num * num2 + num3 * num4, Interaction.IIf(Conversion.Val(num + num3) == 0.0, 1, num + num3)));
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.WeightedAvgCost.ToString(), "NaN", TextCompare: true) == 0)
									{
										item.WeightedAvgCost = 0.0;
									}
								}
								dataTable3 = null;
							}
							else
							{
								item.AllowUpdateSKUCost = false;
								strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(item.Product_Item_ID) + ") ") : ("Select Avg_Cost_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " from tblProductITem  WHERE (Product_Item_ID = " + Conversions.ToString(item.Product_Item_ID) + ") "));
								item.WeightedAvgCost = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
							}
						}
						else
						{
							item.AllowUpdateSKUCost = false;
							item.WeightedAvgCost = item.Product_Unit_Price;
						}
						int num5 = 0;
						string text2 = string.Empty;
						DataRow dataRow3 = ((objSI.po_id <= 0) ? new SaleAndReturnDAL().GetTaxInfo(item.Product_Item_ID, trans) : GetTaxInfo(item.Product_Item_ID, objSI.po_id, objSI.shop_id, objSI.UserType, trans));
						if (dataRow3 != null)
						{
							text2 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[1])), string.Empty, RuntimeHelpers.GetObjectValue(dataRow3[1])));
							num5 = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow3[0])), 0, RuntimeHelpers.GetObjectValue(dataRow3[0])));
						}
						if (!DatalogEntery)
						{
							if (item.product_batch_no == null)
							{
								item.product_batch_no = "";
							}
							strSql = "insert into tblProductionInventory (transaction_date,                shop_id,                     product_item_id,                        transfer_quantity,                  comments ,                          batch_no,                           batch_type,                     Gross_Unit_Price, product_ref_no,     expiry_date,                            Product_distcount,                      product_Sampling,                   Product_Scheme,                         product_batch_no,                       Purchase_qty,                       Purchase_Unit,                      Purchase_factor,                       sale_tax,                     Product_Discount_amount ,               Sale_Tax_Amount,                    Tax_At_Retail_Price,                        price ,             pro_Weight , Product_Unit_Price, WeightedAvgCost , TaxCode, TaxCodeId)  values (                '" + Strings.Format(item.transaction_date, "yyyy/MM/dd hh:m:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(item.Product_Item_ID) + "','" + Conversions.ToString(item.transfer_quantity) + "',N'" + item.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(objSI.batch_no) + "',N'" + item.batch_type + "'," + Conversions.ToString(Math.Round(item.Gross_Unit_Price, 6)) + ",N'" + item.product_ref_no + "'," + text + "," + Conversions.ToString(item.Product_distcount) + "," + Conversions.ToString(item.Product_Sampling) + "," + Conversions.ToString(item.Product_scheme) + ",N'" + item.product_batch_no.Replace("'", "''") + "','" + Conversions.ToString(item.Purchase_qty) + "','" + item.Purchase_Unit.Trim().Replace("'", "''") + "','" + Conversions.ToString(item.Purchase_factor) + "'," + Conversions.ToString(item.Sale_Tax) + "," + Conversions.ToString(Math.Round(item.Product_Discount_amount, 6)) + "," + Conversions.ToString(Math.Round(item.Sale_Tax_Amount, 6)) + " ,'" + Conversions.ToString(item.Tax_At_Retail_Price) + "'," + Conversions.ToString(item.price) + "," + Conversions.ToString(item.pro_Weight) + "," + Conversions.ToString(Math.Round(item.Product_Unit_Price, 6)) + " , " + Conversions.ToString(item.WeightedAvgCost) + " , '" + text2 + "' , " + Conversions.ToString(num5) + "  ) Select Ident_Current('tblProductionInventory')";
							long num6 = Conversions.ToLong(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
						}
						else
						{
							long num7 = new DALReports().GetMaxID("tblProductionInventory", "production_inventory_id", objSI.shop_id, trans);
							if (item.product_batch_no == null)
							{
								item.product_batch_no = "";
							}
							strSql = "insert into tblProductionInventory (production_inventory_id,  transaction_date,                shop_id,                     product_item_id,                        transfer_quantity,                  comments ,                          batch_no,                           batch_type,                     Gross_Unit_Price, product_ref_no,     expiry_date,                            Product_distcount,                      product_Sampling,                   Product_Scheme,                         product_batch_no,                       Purchase_qty,                       Purchase_Unit,                      Purchase_factor,                       sale_tax,                     Product_Discount_amount ,               Sale_Tax_Amount,                    Tax_At_Retail_Price,                        price ,             pro_Weight , Product_Unit_Price, WeightedAvgCost, Exchange_Rate , TaxCode, TaxCodeId )  values (" + Conversions.ToString(num7) + " , '" + Strings.Format(item.transaction_date, "yyyy/MM/dd hh:m:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(item.Product_Item_ID) + "','" + Conversions.ToString(item.transfer_quantity) + "',N'" + item.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(objSI.batch_no) + "',N'" + item.batch_type + "'," + Conversions.ToString(Math.Round(item.Gross_Unit_Price, 6)) + ",N'" + item.product_ref_no + "'," + text + "," + Conversions.ToString(item.Product_distcount) + "," + Conversions.ToString(item.Product_Sampling) + "," + Conversions.ToString(item.Product_scheme) + ",N'" + item.product_batch_no.Replace("'", "''") + "','" + Conversions.ToString(item.Purchase_qty) + "','" + item.Purchase_Unit.Trim().Replace("'", "''") + "','" + Conversions.ToString(item.Purchase_factor) + "'," + Conversions.ToString(item.Sale_Tax) + "," + Conversions.ToString(Math.Round(item.Product_Discount_amount, 6)) + "," + Conversions.ToString(Math.Round(item.Sale_Tax_Amount, 6)) + " ,'" + Conversions.ToString(item.Tax_At_Retail_Price) + "'," + Conversions.ToString(item.price) + "," + Conversions.ToString(item.pro_Weight) + "," + Conversions.ToString(Math.Round(item.Product_Unit_Price, 6)) + " , " + Conversions.ToString(item.WeightedAvgCost) + ", " + Conversions.ToString(item.ExchangeRate) + " , '" + text2 + "' , " + Conversions.ToString(num5) + "  )";
							string commandText = strSql;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
						}
						item.ActivityLog.SQLType = "INSERT";
						item.ActivityLog.TableName = "tblProductionInventory";
						item.ActivityLog.SQL = strSql;
						item.ActivityLog.ShopID = item.shop_id;
						item.ActivityLog.Source = FormName;
						item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "True", TextCompare: true) == 0 && global::Utility.Utility.gblnMultiCurrencyON) ? true : false)
						{
							item.WeightedAvgCost = item.Product_Unit_Price * item.ExchangeRate;
						}
						if (!CommonDAL.SaveShopProductionInventory(item, trans, objSI.BeforeLastPhyAuditDate, "", null, FormName, objSI.AutoInsert))
						{
							throw new Exception("Can't Update Shop Inventory, Transaction Failed");
						}
					}
					bool flag2 = false;
					flag2 = ((!objSI.AutoInsert) ? Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price")) : Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Is_Editable_Price", BackEnd: true)));
					if (((Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(empty3, "f")) == 1.0) | flag | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "True".ToUpper(), TextCompare: true) == 0)) & flag2)
					{
						DataRow dataRow4 = dataTable2.Rows.Find(item.Product_Item_ID);
						if (dataRow4 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow4["Price"], item.price, TextCompare: true))
						{
							Update_Retail_Price(objSI, item.Product_Item_ID, item.price, trans);
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: true) == 0 && objSI.dtRFIDs != null && objSI.dtRFIDs.Rows.Count > 0)
				{
					AddRFIDs(objSI, trans);
				}
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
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
	}

	public bool Update(SupplierInvoice objSI, string strPreviousMode = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Update(objSI, sqlTransaction, strPreviousMode);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				string text = string.Empty;
				if (objSI.dtBatchDetails != null && objSI.dtBatchDetails.Rows.Count > 0)
				{
					string[] columns = new string[1] { "ProductItemId" };
					DataTable distinctIDs = GetDistinctIDs(objSI.dtBatchDetails, columns);
					foreach (DataRow row in distinctIDs.Rows)
					{
						text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", row["ProductItemId"])) : Conversions.ToString(row["ProductItemId"]));
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.DeletedIDs, string.Empty, TextCompare: true) != 0)
				{
					text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) == 0) ? objSI.DeletedIDs : (text + "," + objSI.DeletedIDs));
				}
				if (text.Length > 0)
				{
					DeletebatchDetail(sqlTransaction, objSI, text);
				}
				if (objSI.dtBatchDetails != null && objSI.dtBatchDetails.Rows.Count > 0)
				{
					CommonDAL commonDAL = new CommonDAL();
					commonDAL.InsertBatch(sqlTransaction, objSI.dtBatchDetails, global::Utility.Utility.EnumBatchType.GRN.ToString(), objSI.shop_id, objSI.batch_no);
				}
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

	public bool Update(SupplierInvoice objSI, SqlTransaction trans, string strPreviousMode = "")
	{
		bool flag = false;
		objSI.CurrentDateTime = CBOCollectionDAL.GetServerDateTime();
		FormName = objSI.ActivityLog.Source;
		try
		{
			UpdateDetail(objSI, trans);
			string text = " update tblSupplierInvoice set invoice_no ='" + objSI.invoice_no.Trim().Replace("'", "''") + "', invoice_date  = '" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "', invoice_amount = " + Conversions.ToString(objSI.invoice_amount) + ", Supplier_id= " + Conversions.ToString(objSI.supplier_id) + "  , due_date = '" + Strings.Format(objSI.due_date, "yyyy/MM/dd hh:mm:ss tt") + "', bill_no = '" + objSI.bill_no.Trim().Replace("'", "''") + "', bill_date = '" + Strings.Format(objSI.bill_date, "yyyy/MM/dd hh:mm:ss tt") + "', batch_no = '" + Conversions.ToString(objSI.batch_no) + "', adjustment_amount ='" + Conversions.ToString(objSI.adjustment_amount) + "',sales_tax =" + Conversions.ToString(objSI.sales_tax) + " ,   GRN_Comment=   N'" + objSI.GRN_Comment.Trim().Replace("'", "''") + "',transaction_time='" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "' , LoadingExp = " + Conversions.ToString(objSI.LoadingExp) + " , FreightExp =  " + Conversions.ToString(objSI.FreightExp) + " , OtherExp = " + Conversions.ToString(objSI.OtherExp) + " , payment_mode = '" + objSI.payment_mode.Trim() + "' , GRN_LastUpdation_Date = '" + Strings.Format(objSI.CurrentDateTime, "yyyy/MM/dd hh:mm:ss tt") + "',AttachmentName='" + objSI.AttachmentName + "'  , UserID = " + Conversions.ToString(objSI.User.UserID) + ", POSCode = '" + objSI.User.POSCode + "' where (invoice_id = '" + Conversions.ToString(objSI.invoice_id) + "') and (shop_id =  '" + Conversions.ToString(objSI.shop_id) + "')";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			objSI.ActivityLog.SQLType = "Update";
			objSI.ActivityLog.TableName = "tblSupplierInvoice";
			objSI.ActivityLog.SQL = text;
			objSI.ActivityLog.ShopID = objSI.shop_id;
			objSI.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
			text = "select * from tblSupplierAccounts where transaction_id = '" + Conversions.ToString(objSI.invoice_id) + "' and transaction_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' and shop_id=" + Conversions.ToString(objSI.shop_id) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(text, trans);
			SupplierLedger supplierLedger = new SupplierLedger();
			supplierLedger = FillModelSupplierLedger(objSI);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: true) == 0)
			{
				if (dataRow != null)
				{
					new CommonDAL().UpdateSupplierLedger(supplierLedger, trans, FormName);
				}
				else
				{
					new CommonDAL().SaveSupplierLedger(supplierLedger, trans);
					objSI.Supp_Account_id = Conversions.ToInteger(supplierLedger.SupplierAccountID);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Credit.ToString(), TextCompare: true) == 0 && dataRow != null)
			{
				new CommonDAL().DeleteSupplierLedger(objSI.invoice_id, global::Utility.Utility.EnumTransactionType.Purchase.ToString(), supplierLedger.Shop.ShopID, trans, FormName);
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetAccountHeadList.ToString()], "[Account Code] = 'Vendor Purchase'");
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" Delete From tblAccountTransactions Where Shop_ID = " + Conversions.ToString(objSI.shop_id), " And account_id = "), filterDataFromDataTable[0]["Account ID"]), " AND Transaction_Entity = 'Vendor Purchase' AND Entity_id = "), objSI.Supp_Account_id), ""));
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			objSI.ActivityLog.SQL = text;
			objSI.ActivityLog.SQLType = "DELETE";
			objSI.ActivityLog.TableName = "tblAccountTransactions";
			objSI.ActivityLog.ShopID = objSI.shop_id;
			objSI.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: true) == 0 && !SaveVendorAccounts(objSI, trans, objSI.Supp_Account_id))
			{
				throw new Exception("Transaction Failed");
			}
			CustomerANDVendorAccounts customerANDVendorAccounts = new CustomerANDVendorAccounts();
			int num = 0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: true) == 0)
			{
				text = "select * from tblSupplierAccounts where transaction_id = '" + Conversions.ToString(objSI.invoice_id) + "' and transaction_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' and shop_id=" + Conversions.ToString(objSI.shop_id) + "";
				dataRow = new DALReports().ReturnDataRow(text, trans);
				num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["supp_account_id"])), 0, RuntimeHelpers.GetObjectValue(dataRow["supp_account_id"])));
				customerANDVendorAccounts.EntityTransactionID = num;
				customerANDVendorAccounts.Shop = new Shop();
				customerANDVendorAccounts.Shop.ShopID = objSI.shop_id;
				customerANDVendorAccounts.NetTotal = objSI.total_amount * -1.0;
				customerANDVendorAccounts.TransactionDate = objSI.invoice_date;
				customerANDVendorAccounts.TransactionComments = "Payment made from vendor for purchase";
				customerANDVendorAccounts.Action = 2;
				customerANDVendorAccounts.TransactionEntity = "Vendor Purchase";
				customerANDVendorAccounts.ActivityLog = objSI.ActivityLog;
				customerANDVendorAccounts.ActivityLog.Source = FormName;
				customerANDVendorAccounts.User = objSI.User;
				if (dataRow != null)
				{
					new CommonDAL().SaveCustomerAndVendorAccounts(customerANDVendorAccounts, trans, isBankCheque: false);
				}
				else
				{
					customerANDVendorAccounts.Action = 3;
					new CommonDAL().SaveCustomerAndVendorAccounts(customerANDVendorAccounts, trans, isBankCheque: false);
				}
			}
			else
			{
				customerANDVendorAccounts.EntityTransactionID = objSI.Supp_Account_id;
				customerANDVendorAccounts.Shop = new Shop();
				customerANDVendorAccounts.Shop.ShopID = objSI.shop_id;
				customerANDVendorAccounts.NetTotal = objSI.total_amount * -1.0;
				customerANDVendorAccounts.TransactionDate = objSI.invoice_date;
				customerANDVendorAccounts.TransactionComments = "Payment made to vendor.";
				customerANDVendorAccounts.Action = 3;
				customerANDVendorAccounts.TransactionEntity = "Vendor Purchase";
				customerANDVendorAccounts.ActivityLog = objSI.ActivityLog;
				customerANDVendorAccounts.User = objSI.User;
				new CommonDAL().SaveCustomerAndVendorAccounts(customerANDVendorAccounts, trans, isBankCheque: false);
			}
			if (objSI.po_id != 0)
			{
				proChangePOStatus(objSI, trans, "Update");
			}
			objSI.ActivityLog.FormAction = "UPDATE";
			objSI.ActivityLog.LogRef = Conversions.ToString(objSI.batch_no);
			objSI.ActivityLog.RefType = "Batch No.";
			objSI.ActivityLog.Source = FormName;
			UtilityDAL.BuildActivityLog(objSI.ActivityLog, trans);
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
		finally
		{
		}
	}

	public bool Deleted(SupplierInvoice objSI)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Deleted(objSI, sqlTransaction);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ManageBatch").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				DeletebatchDetails(sqlTransaction, objSI);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				DeleteRFIDs(objSI, sqlTransaction);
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

	public bool Deleted(SupplierInvoice objSI, SqlTransaction trans)
	{
		try
		{
			FormName = objSI.ActivityLog.Source;
			MaintainShopAcc(objSI, trans, "Delete");
			CommonDAL commonDAL = new CommonDAL();
			commonDAL.DeleteSupplierLedger(objSI.invoice_id, global::Utility.Utility.EnumTransactionType.Purchase.ToString(), objSI.shop_id, trans, FormName);
			AddHistory(objSI, trans);
			DeleteDetail(objSI, trans);
			if (objSI.po_id != 0)
			{
				proChangePOStatus(objSI, trans, "Delete");
			}
			string text = "Delete from tblSupplierInvoice where (invoice_id = '" + Conversions.ToString(objSI.invoice_id) + "') and (shop_id= '" + Conversions.ToString(objSI.shop_id) + "')";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			objSI.ActivityLog.SQLType = "DELETE";
			objSI.ActivityLog.TableName = "tblSupplierInvoice";
			objSI.ActivityLog.SQL = text;
			objSI.ActivityLog.ShopID = objSI.shop_id;
			objSI.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
			text = " Delete From tblAccountTransactions Where Shop_ID = " + Conversions.ToString(objSI.shop_id) + " AND Transaction_Entity = 'Vendor Purchase' AND Pos_Code = '" + objSI.pos_code + "' AND Entity_id = " + Conversions.ToString(objSI.Supp_Account_id) + "";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			objSI.ActivityLog.SQLType = "DELETE";
			objSI.ActivityLog.TableName = "tblAccountTransactions";
			objSI.ActivityLog.SQL = text;
			objSI.ActivityLog.ShopID = objSI.shop_id;
			objSI.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Serialized_Inventory").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				text = "Delete from tblSerializedInventory where ShopID = " + Conversions.ToString(objSI.shop_id) + " and BatchNo = " + Conversions.ToString(objSI.batch_no);
				string commandText3 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				objSI.ActivityLog.SQLType = "DELETE";
				objSI.ActivityLog.TableName = "tblSerializedInventory";
				objSI.ActivityLog.SQL = text;
				objSI.ActivityLog.ShopID = objSI.shop_id;
				objSI.ActivityLog.Source = FormName;
				UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
			}
			objSI.ActivityLog.FormAction = "Delete";
			objSI.ActivityLog.LogRef = Conversions.ToString(objSI.batch_no);
			objSI.ActivityLog.RefType = "Batch No.";
			objSI.ActivityLog.Source = FormName;
			UtilityDAL.BuildActivityLog(objSI.ActivityLog, trans);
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
		finally
		{
		}
	}

	public bool DeleteDetail(SupplierInvoice objSI, SqlTransaction trans)
	{
		checked
		{
			try
			{
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", objSI.lstProInventory.Count, "Deleting GRN");
				foreach (ProductionInventory item in objSI.lstProInventory)
				{
					ProductionInventory proInv = item;
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(proInv.comments, "Production Backend Purchase Return", TextCompare: true) != 0)
					{
						SetOldValues(ref proInv, trans);
					}
					if (!CommonDAL.SaveShopProductionInventory(proInv, trans, objSI.BeforeLastPhyAuditDate, "Delete", null, FormName))
					{
						throw new Exception("Can't Update Shop Inventory, Transaction Failed");
					}
				}
				string text = "Delete from tblProductionInventory  where  (batch_no = '" + Conversions.ToString(objSI.batch_no) + "') and (shop_id = '" + Conversions.ToString(objSI.shop_id) + "') and (batch_type = '" + objSI.batch_type + "')";
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
				objSI.ActivityLog.SQLType = "Delete";
				objSI.ActivityLog.TableName = "tblProductionInventory";
				objSI.ActivityLog.SQL = text;
				objSI.ActivityLog.ShopID = objSI.shop_id;
				objSI.ActivityLog.Source = FormName;
				objSI.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
				UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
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
	}

	public object SetOldValues(ref ProductionInventory proInv, SqlTransaction trans = null)
	{
		try
		{
			string strSql = "Select isnull(transfer_quantity, 0)transfer_quantity, isnull(product_ref_no, 0)product_ref_no from tblProductionInventory   where  (batch_no = '" + Conversions.ToString(proInv.Batch_No) + "') and (product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "') and (shop_id = '" + Conversions.ToString(proInv.shop_id) + "')  and (batch_type = '" + proInv.batch_type + "') ";
			DataTable dataTable = new DataTable();
			DALReports dALReports = new DALReports();
			dataTable = dALReports.GetDataTable(strSql, trans);
			proInv.Old_transfer_quantity = Conversions.ToDouble(dataTable.Rows[0]["transfer_quantity"]);
			proInv.Old_product_ref_no = Conversions.ToString(dataTable.Rows[0]["product_ref_no"]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = ((!DatalogEntery) ? (" SELECT     tblSupplierInvoice.invoice_id, tblSupplierInvoice.invoice_no AS [Invoice No], tblSupplierInvoice.invoice_date AS [Invoice Date], A.Qty AS [Qty],             tblSupplierInvoice.shop_id, tblSupplierInvoice.supplier_id,tblSupplierInvoice.invoice_amount AS [Gross Amount], IsNULL(tblSupplierInvoice.invoice_amount,0)+IsNULL(tblSupplierInvoice.LoadingExp,0)+ IsNULL(tblSupplierInvoice.FreightExp,0)+ IsNULL(tblSupplierInvoice.OtherExp,0)+IsNULL(tblSupplierInvoice.sales_tax,0)+IsNULL(tblSupplierInvoice.adjustment_amount,0) AS [Net Amount], tblSupplierInvoice.payment_mode,             tblSupplierInvoice.due_date, tblSupplierInvoice.bill_no AS [Bill No], tblSupplierInvoice.bill_date AS [Bill Date], tblSupplierInvoice.batch_no AS [Batch No],             tblSupplierInvoice.adjustment_amount, tblSupplierAccounts.supp_account_id, tblSupplierInvoice.po_id AS [PO ID], tblSupplierInvoice.sales_tax,             tblSupplierInvoice.GRN_Comment, tblPurchaseOrders.po_no AS [PO], tblSupplierAccounts.transaction_type             , tblSupplierInvoice.LoadingExp, tblSupplierInvoice.FreightExp, tblSupplierInvoice.OtherExp, IsAssembly,IsProduction, tblDefSuppliers.field_name AS SupplierName,'Show Voucher' as [Show Voucher],GRN_Insertion_Date,GRN_LastUpdation_Date,isnull(tblSupplierInvoice.AttachmentName,'') AttachmentName  FROM       tblSupplierInvoice             INNER JOIN tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id             Left OUTER JOIN             (SELECT     shop_id, Batch_No, SUM(transfer_quantity) AS Qty             From tblProductionInventory where batch_Type  = 'Purchase'       GROUP BY shop_id, Batch_No) A ON A.shop_id = tblSupplierInvoice.shop_id AND A.Batch_No = tblSupplierInvoice.batch_no LEFT OUTER JOIN             tblSupplierAccounts ON tblSupplierInvoice.invoice_id = tblSupplierAccounts.transaction_id AND             tblSupplierInvoice.shop_id = tblSupplierAccounts.shop_id AND tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' LEFT OUTER JOIN             tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id   " + strCondition + " order by invoice_id desc") : (" SELECT     tblSupplierInvoice.invoice_id, tblSupplierInvoice.invoice_no AS [Invoice No], tblSupplierInvoice.invoice_date AS [Invoice Date], A.Qty AS [Qty],             tblSupplierInvoice.shop_id, tblSupplierInvoice.supplier_id, tblSupplierInvoice.invoice_amount AS [Gross Amount],IsNULL(tblSupplierInvoice.invoice_amount,0)+IsNULL(tblSupplierInvoice.LoadingExp,0)+ IsNULL(tblSupplierInvoice.FreightExp,0)+ IsNULL(tblSupplierInvoice.OtherExp,0)+IsNULL(tblSupplierInvoice.sales_tax,0)+IsNULL(tblSupplierInvoice.adjustment_amount,0) AS [Net Amount], tblSupplierInvoice.payment_mode,             tblSupplierInvoice.due_date, tblSupplierInvoice.bill_no AS [Bill No], tblSupplierInvoice.bill_date AS [Bill Date], tblSupplierInvoice.batch_no AS [Batch No],             tblSupplierInvoice.adjustment_amount, tblSupplierAccounts.supp_account_id, tblSupplierInvoice.po_id AS [PO ID], tblSupplierInvoice.sales_tax,             tblSupplierInvoice.GRN_Comment, tblPurchaseOrders.po_no AS [PO], tblSupplierAccounts.transaction_type             , tblSupplierInvoice.LoadingExp, tblSupplierInvoice.FreightExp, tblSupplierInvoice.OtherExp, IsAssembly,IsProduction, tblDefSuppliers.field_name AS SupplierName,'Show Voucher' as [Show Voucher] , isnull(tblSupplierInvoice.UserType,'') as UserType,GRN_Insertion_Date,GRN_LastUpdation_Date,isnull(tblSupplierInvoice.AttachmentName,'') AttachmentName FROM       tblSupplierInvoice             INNER JOIN tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id             Left OUTER JOIN             (SELECT     shop_id, Batch_No, SUM(transfer_quantity) AS Qty             From tblProductionInventory where batch_Type  = 'Purchase'       GROUP BY shop_id, Batch_No) A ON A.shop_id = tblSupplierInvoice.shop_id AND A.Batch_No = tblSupplierInvoice.batch_no LEFT OUTER JOIN             tblSupplierAccounts ON tblSupplierInvoice.invoice_id = tblSupplierAccounts.transaction_id AND             tblSupplierInvoice.shop_id = tblSupplierAccounts.shop_id AND tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' LEFT OUTER JOIN             tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id and tblSupplierInvoice.Shop_id = tblPurchaseOrders.Shop_id and tblSupplierInvoice.UserType = tblPurchaseOrders.UserType  " + strCondition + " order by invoice_id desc "));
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

	public int GetNoOfSKUs(int shop_id, int supplier_id, int PO_ID = 0, string UserType = "")
	{
		int result = 1;
		try
		{
			if (PO_ID == 0)
			{
				return result;
			}
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(commandText: DatalogEntery ? ("SELECT count(product_item_id) FROM tblPurchaseOrderDetail Inner Join tblPurchaseOrders On tblPurchaseOrderDetail.po_id = tblPurchaseOrders.po_id and tblPurchaseOrderDetail.Shop_id = tblPurchaseOrders.Shop_id and tblPurchaseOrderDetail.UserType = tblPurchaseOrders.UserType Where tblPurchaseOrders.po_id = " + Conversions.ToString(PO_ID) + " and tblPurchaseOrders.shop_id = " + Conversions.ToString(shop_id) + " and tblPurchaseOrders.UserType = '" + UserType + "' and Supplier_id = " + Conversions.ToString(supplier_id) + " and status = 1") : ("SELECT count(product_item_id) FROM tblPurchaseOrderDetail Inner Join tblPurchaseOrders On tblPurchaseOrderDetail.po_id = tblPurchaseOrders.po_id Where tblPurchaseOrders.po_id = " + Conversions.ToString(PO_ID) + " and tblPurchaseOrders.shop_id = " + Conversions.ToString(shop_id) + " and Supplier_id = " + Conversions.ToString(supplier_id) + " and status = 1"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int GetLineItem(SqlTransaction trans, int ProdItemID)
	{
		int num = 1;
		try
		{
			string commandText = "SELECT Line_Item_ID  FROM tblDefPRODUCTS where  PRODUCT_ID=  (select PRODUCT_ID from tblproductitem where product_item_Id=" + Conversions.ToString(ProdItemID) + ") ";
			ProdItemID = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			return ProdItemID;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDetail(int Product_Item_ID, DateTime dtDate, int No_Of_Sku, int shop_id, int PO_ID = 0, string strCondition = "", string UserType = "", bool poBasedGrn = false, bool chkMaintainGridData = false)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		checked
		{
			try
			{
				string selectCommandText = ((!DatalogEntery) ? ("SELECT product_item_id FROM tblPurchaseOrderDetail Where po_id = " + Conversions.ToString(PO_ID) + " and Shop_ID = " + Conversions.ToString(shop_id) + "  ") : ("SELECT product_item_id FROM tblPurchaseOrderDetail Where po_id = " + Conversions.ToString(PO_ID) + " and Shop_ID = " + Conversions.ToString(shop_id) + " and UserType = '" + UserType + "' "));
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				int num = No_Of_Sku - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if ((PO_ID != 0 && !chkMaintainGridData) ? true : false)
					{
						Product_Item_ID = Conversions.ToInteger(dataTable.Rows[num2]["product_item_id"]);
					}
					dataTable3 = GetResultRow(Product_Item_ID, dtDate, PO_ID, shop_id, "GRN", UserType, poBasedGrn);
					if (dataTable2.Rows.Count == 0)
					{
						dataTable2 = dataTable3.Clone();
					}
					if (dataTable3.Rows.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Interaction.IIf(PO_ID > 0, Conversions.ToDouble(dataTable3.Rows[0]["Balance Qty"].ToString()), Conversions.ToDouble(dataTable3.Rows[0]["Pack Qty"].ToString())), 0.0, TextCompare: true))
					{
						DataRow dataRow = dataTable2.NewRow();
						dataRow.ItemArray = dataTable3.Rows[0].ItemArray;
						dataTable2.Rows.Add(dataRow);
					}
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

	/// <summary>
	/// </summary>
	/// <param name="Product_Item_ID"></param>
	/// <param name="dtDate"></param>
	/// <param name="No_Of_Sku"></param>
	/// <param name="shop_id"></param>
	/// <param name="PO_ID"></param>
	/// <param name="strCondition"></param>
	/// <param name="UserType"></param>
	/// <param name="poBasedGrn">If PoBasedGRN enabled and Product code scanning is allowed then true</param>
	/// <returns></returns>
	/// <remarks>new parameter added by Hafiz Ahsan agaisnt 6423</remarks>
	public DataTable GetDetail(int LineItemID, int Product_Item_ID, DateTime dtDate, int No_Of_Sku, int shop_id, int PO_ID = 0, string strCondition = "", double Qty = 0.0, string UserType = "", bool poBasedGrn = false)
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable("mytable");
		DataTable dataTable3 = new DataTable();
		string columnName = "";
		bool flag = false;
		checked
		{
			try
			{
				string selectCommandText = ((!DatalogEntery) ? ("SELECT product_item_id FROM tblPurchaseOrderDetail Where po_id = " + Conversions.ToString(PO_ID) + " and Shop_ID = " + Conversions.ToString(shop_id) + "  ") : ("SELECT product_item_id FROM tblPurchaseOrderDetail Where po_id = " + Conversions.ToString(PO_ID) + " and Shop_ID = " + Conversions.ToString(shop_id) + " and UserType = '" + UserType + "' "));
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				int num = No_Of_Sku - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (PO_ID != 0)
					{
						Product_Item_ID = Conversions.ToInteger(dataTable.Rows[num2]["product_item_id"]);
					}
					dataTable3 = GetResultRow(Product_Item_ID, dtDate, PO_ID, shop_id, "Matrix", UserType, poBasedGrn);
					if (PO_ID != 0 && dataTable3.Rows.Count != 0)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID] = ", dataTable3.Rows[0]["product_id"])));
						if (filterDataFromDataTable.Count != 0)
						{
							LineItemID = Conversions.ToInteger(filterDataFromDataTable[0][0]);
						}
					}
					selectCommandText = "SELECT size_id, field_Code as size, line_item_id  From tblDefSizes  Where (line_item_id in (" + Conversions.ToString(LineItemID) + "))  Order By tblDefSizes.sort_order,  tblDefSizes.field_code asc";
					DataTable dataTable4 = new DALReports().GetDataTable(selectCommandText);
					foreach (DataRow row in dataTable4.Rows)
					{
						if (dataTable3.Rows.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable3.Rows[0]["Size"], row["Size"], TextCompare: true))
						{
							columnName = Conversions.ToString(row["Size"]);
						}
						DataColumn dataColumn = new DataColumn(Conversions.ToString(row["Size"]), typeof(double));
						if (!dataTable3.Columns.Contains(dataColumn.ColumnName))
						{
							dataTable3.Columns.Add(dataColumn);
						}
					}
					dataTable3.Columns.Add("Total Quantity", typeof(double));
					dataTable3.Columns.Add("Total Amount", typeof(double), "isnull([Total Quantity],0) * isnull([Rate],0)");
					if (dataTable2.Rows.Count == 0)
					{
						dataTable2 = dataTable3.Clone();
					}
					if (dataTable3.Rows.Count != 0)
					{
						if (PO_ID == 0)
						{
							dataTable3.Rows[0][columnName] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Qty > 0.0, Qty, 1));
							dataTable3.Rows[0]["Total Quantity"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Qty > 0.0, Qty, 1));
							flag = true;
						}
						else if (dataTable2.Rows.Count != 0)
						{
							dataTable2.PrimaryKey = new DataColumn[2]
							{
								dataTable2.Columns["Product"],
								dataTable2.Columns["Color"]
							};
							string[] keys = new string[2]
							{
								Conversions.ToString(dataTable3.Rows[0]["Product"]),
								Conversions.ToString(dataTable3.Rows[0]["Color"])
							};
							flag = false;
							DataRow dataRow2 = dataTable2.Rows.Find(keys);
							if (dataRow2 != null)
							{
								dataRow2[columnName] = RuntimeHelpers.GetObjectValue(dataTable3.Rows[0]["Balance Qty"]);
								dataRow2["Total Quantity"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Total Quantity"], dataTable3.Rows[0]["Balance Qty"]);
								dataRow2["Balance Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Balance Qty"], dataTable3.Rows[0]["Balance Qty"]);
								dataRow2["Order Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Order Qty"], dataTable3.Rows[0]["Order Qty"]);
								dataRow2["Received Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Received Qty"], dataTable3.Rows[0]["Received Qty"]);
								flag = true;
								goto IL_0645;
							}
						}
						if (!flag)
						{
							dataTable3.Rows[0][columnName] = RuntimeHelpers.GetObjectValue(dataTable3.Rows[0]["Balance Qty"]);
							dataTable3.Rows[0]["Total Quantity"] = RuntimeHelpers.GetObjectValue(dataTable3.Rows[0]["Balance Qty"]);
						}
						DataRow dataRow3 = dataTable2.NewRow();
						dataRow3.ItemArray = dataTable3.Rows[0].ItemArray;
						dataTable2.Rows.Add(dataRow3);
					}
					goto IL_0645;
					IL_0645:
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

	public DataTable GetResultRow(DataTable dtProduct, DateTime dtDate, string CallingFrom = "GRN", int POID = 0, int ShopID = 0)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(DateTime);
				if (!dtProduct.Columns.Contains("Transaction_Date"))
				{
					dataColumn.ColumnName = "Transaction_Date";
					dtProduct.Columns.Add(dataColumn);
				}
				dtProduct.Columns["Product_Item_ID"].SetOrdinal(1);
				dtProduct.Columns["Transaction_date"].SetOrdinal(0);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(int);
				if (!dtProduct.Columns.Contains("product_item_id"))
				{
					dataColumn2.ColumnName = "product_item_id";
					dtProduct.Columns.Add(dataColumn2);
				}
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(int);
				if (!dtProduct.Columns.Contains("product_id"))
				{
					dataColumn3.ColumnName = "product_id";
					dtProduct.Columns.Add(dataColumn3);
				}
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Product"))
				{
					dataColumn4.ColumnName = "Product";
					dtProduct.Columns.Add(dataColumn4);
				}
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Product Name"))
				{
					dataColumn5.ColumnName = "Product Name";
					dtProduct.Columns.Add(dataColumn5);
				}
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Size"))
				{
					dataColumn6.ColumnName = "Size";
					dtProduct.Columns.Add(dataColumn6);
				}
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Color"))
				{
					dataColumn7.ColumnName = "Color";
					dtProduct.Columns.Add(dataColumn7);
				}
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Unit"))
				{
					dataColumn8.ColumnName = "Unit";
					dtProduct.Columns.Add(dataColumn8);
				}
				DataColumn dataColumn9 = new DataColumn();
				dataColumn9.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("R Price"))
				{
					dataColumn9.ColumnName = "R Price";
					dtProduct.Columns.Add(dataColumn9);
				}
				DataColumn dataColumn10 = new DataColumn();
				dataColumn10.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Qty/Unit"))
				{
					dataColumn10.ColumnName = "Qty/Unit";
					dtProduct.Columns.Add(dataColumn10);
				}
				DataColumn dataColumn11 = new DataColumn();
				dataColumn11.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("RP Unit"))
				{
					dataColumn11.ColumnName = "RP Unit";
					dtProduct.Columns.Add(dataColumn11);
				}
				DataColumn dataColumn12 = new DataColumn();
				dataColumn12.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Rate"))
				{
					dataColumn12.ColumnName = "Rate";
					dtProduct.Columns.Add(dataColumn12);
				}
				DataColumn dataColumn13 = new DataColumn();
				dataColumn13.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Margin"))
				{
					dataColumn13.ColumnName = "Margin";
					dtProduct.Columns.Add(dataColumn13);
				}
				DataColumn dataColumn14 = new DataColumn();
				dataColumn14.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Margin%"))
				{
					dataColumn14.ColumnName = "Margin%";
					dtProduct.Columns.Add(dataColumn14);
				}
				DataColumn dataColumn15 = new DataColumn();
				dataColumn15.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Disc%"))
				{
					dataColumn15.ColumnName = "Disc%";
					dtProduct.Columns.Add(dataColumn15);
				}
				DataColumn dataColumn16 = new DataColumn();
				dataColumn16.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Disc Amt"))
				{
					dataColumn16.ColumnName = "Disc Amt";
					dtProduct.Columns.Add(dataColumn16);
				}
				DataColumn dataColumn17 = new DataColumn();
				dataColumn17.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Total Disc Amt"))
				{
					dataColumn17.ColumnName = "Total Disc Amt";
					dtProduct.Columns.Add(dataColumn17);
				}
				DataColumn dataColumn18 = new DataColumn();
				dataColumn18.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("ST%"))
				{
					dataColumn18.ColumnName = "ST%";
					dtProduct.Columns.Add(dataColumn18);
				}
				DataColumn dataColumn19 = new DataColumn();
				dataColumn19.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("ST Amt"))
				{
					dataColumn19.ColumnName = "ST Amt";
					dtProduct.Columns.Add(dataColumn19);
				}
				DataColumn dataColumn20 = new DataColumn();
				dataColumn20.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Total ST Amt"))
				{
					dataColumn20.ColumnName = "Total ST Amt";
					dtProduct.Columns.Add(dataColumn20);
				}
				DataColumn dataColumn21 = new DataColumn();
				dataColumn21.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("N Rate"))
				{
					dataColumn21.ColumnName = "N Rate";
					dtProduct.Columns.Add(dataColumn21);
				}
				DataColumn dataColumn22 = new DataColumn();
				dataColumn22.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Other Cost"))
				{
					dataColumn22.ColumnName = "Other Cost";
					dtProduct.Columns.Add(dataColumn22);
				}
				DataColumn dataColumn23 = new DataColumn();
				dataColumn23.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Net Cost PU"))
				{
					dataColumn23.ColumnName = "Net Cost PU";
					dtProduct.Columns.Add(dataColumn23);
				}
				DataColumn dataColumn24 = new DataColumn();
				dataColumn24.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Order Qty"))
				{
					dataColumn24.ColumnName = "Order Qty";
					dtProduct.Columns.Add(dataColumn24);
				}
				DataColumn dataColumn25 = new DataColumn();
				dataColumn25.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Received Qty"))
				{
					dataColumn25.ColumnName = "Received Qty";
					dtProduct.Columns.Add(dataColumn25);
				}
				DataColumn dataColumn26 = new DataColumn();
				dataColumn26.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Balance Qty"))
				{
					dataColumn26.ColumnName = "Balance Qty";
					dtProduct.Columns.Add(dataColumn26);
				}
				DataColumn dataColumn27 = new DataColumn();
				dataColumn27.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Pack Qty"))
				{
					dataColumn27.ColumnName = "Pack Qty";
					dtProduct.Columns.Add(dataColumn27);
				}
				DataColumn dataColumn28 = new DataColumn();
				dataColumn28.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Total Amt"))
				{
					dataColumn28.ColumnName = "Total Amt";
					dtProduct.Columns.Add(dataColumn28);
				}
				DataColumn dataColumn29 = new DataColumn();
				dataColumn29.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Sampling"))
				{
					dataColumn29.ColumnName = "Sampling";
					dtProduct.Columns.Add(dataColumn29);
				}
				DataColumn dataColumn30 = new DataColumn();
				dataColumn30.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Scheme"))
				{
					dataColumn30.ColumnName = "Scheme";
					dtProduct.Columns.Add(dataColumn30);
				}
				DataColumn dataColumn31 = new DataColumn();
				dataColumn31.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("FOC"))
				{
					dataColumn31.ColumnName = "FOC";
					dtProduct.Columns.Add(dataColumn31);
				}
				DataColumn dataColumn32 = new DataColumn();
				dataColumn32.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Total Qty"))
				{
					dataColumn32.ColumnName = "Total Qty";
					dtProduct.Columns.Add(dataColumn32);
				}
				DataColumn dataColumn33 = new DataColumn();
				dataColumn33.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Cost Price"))
				{
					dataColumn33.ColumnName = "Cost Price";
					dtProduct.Columns.Add(dataColumn33);
				}
				DataColumn dataColumn34 = new DataColumn();
				dataColumn34.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Unit Qty"))
				{
					dataColumn34.ColumnName = "Unit Qty";
					dtProduct.Columns.Add(dataColumn34);
				}
				DataColumn dataColumn35 = new DataColumn();
				dataColumn35.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Product Batch No"))
				{
					dataColumn35.ColumnName = "Product Batch No";
					dtProduct.Columns.Add(dataColumn35);
				}
				DataColumn dataColumn36 = new DataColumn();
				dataColumn36.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Expiry Date"))
				{
					dataColumn36.ColumnName = "Expiry Date";
					dtProduct.Columns.Add(dataColumn36);
				}
				DataColumn dataColumn37 = new DataColumn();
				dataColumn37.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Batch Detail"))
				{
					dataColumn37.ColumnName = "Batch Detail";
					dtProduct.Columns.Add(dataColumn37);
				}
				DataColumn dataColumn38 = new DataColumn();
				dataColumn38.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("RFID Detail"))
				{
					dataColumn38.ColumnName = "RFID Detail";
					dtProduct.Columns.Add(dataColumn38);
				}
				DataColumn dataColumn39 = new DataColumn();
				dataColumn39.DataType = typeof(bool);
				if (!dtProduct.Columns.Contains("IsRFIDProduct"))
				{
					dataColumn39.ColumnName = "IsRFIDProduct";
					dtProduct.Columns.Add(dataColumn39);
				}
				DataColumn dataColumn40 = new DataColumn();
				dataColumn40.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Comments"))
				{
					dataColumn40.ColumnName = "Comments";
					dtProduct.Columns.Add(dataColumn40);
				}
				DataColumn dataColumn41 = new DataColumn();
				dataColumn41.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Delete"))
				{
					dataColumn41.ColumnName = "Delete";
					dtProduct.Columns.Add(dataColumn41);
				}
				DataColumn dataColumn42 = new DataColumn();
				dataColumn42.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("FOC Qty"))
				{
					dataColumn42.ColumnName = "FOC Qty";
					dtProduct.Columns.Add(dataColumn42);
				}
				DataColumn dataColumn43 = new DataColumn();
				dataColumn43.DataType = typeof(int);
				if (!dtProduct.Columns.Contains("Product Cost Type"))
				{
					dataColumn43.ColumnName = "Product Cost Type";
					dtProduct.Columns.Add(dataColumn43);
				}
				DataColumn dataColumn44 = new DataColumn();
				dataColumn44.DataType = typeof(bool);
				if (!dtProduct.Columns.Contains("Tax At Retail Price"))
				{
					dataColumn44.ColumnName = "Tax At Retail Price";
					dtProduct.Columns.Add(dataColumn44);
				}
				DataColumn dataColumn45 = new DataColumn();
				dataColumn45.DataType = typeof(int);
				if (!dtProduct.Columns.Contains("Count"))
				{
					dataColumn45.ColumnName = "Count";
					dtProduct.Columns.Add(dataColumn45);
				}
				if (dtDate.Hour <= 0)
				{
					dtDate = Conversions.ToDate(Conversions.ToString(dtDate) + " " + CBOCollectionDAL.GetServerDateTime().ToShortTimeString());
				}
				string strSql = (global::Utility.Utility.gblnMultiCurrencyON ? ((POID <= 0) ? ("select distinct tblProductItem.product_item_id,isnull([Other Cost],0) as [Other Cost] , isnull([Net Cost PU],0) as [Net Cost PU], isnull(case when (Cost is not null and Cost <> 0.00000000) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end else (isNull(tblProductItem.Avg_Cost_Price, 0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end)  End,0) Rate from (  select * from(  SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  tblProductionInventory.Total_Expanse_PerUnit as [Other Cost],tblProductionInventory.Product_Unit_Price as [Net Cost PU], dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.Gross_Unit_Price,0)/Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost  FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <='" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate=DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  Where tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <='" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'GROUP BY dbo.tblProductionInventory.Product_Item_ID, tblProductionInventory.Total_Expanse_PerUnit, tblProductionInventory.Product_Unit_Price,  dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  inner join tbldefproducts on tblproductItem.Product_ID = tbldefproducts.product_id Order by tblProductItem.Product_Item_ID") : ("select p.product_item_id, 0 as [Other cost], 0 as [Net Cost PU], p.Product_Unit_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as Rate from tblPurchaseOrderDetail p  where shop_id = " + Conversions.ToString(ShopID) + " and po_id = " + Conversions.ToString(POID) + " ")) : ((POID <= 0) ? ("select distinct tblProductItem.product_item_id,isnull([Other Cost],0) as [Other Cost] , isnull([Net Cost PU],0) as [Net Cost PU], isnull(case when (Cost is not null and Cost <> 0.00000000) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end else (isNull(tblProductItem.Avg_Cost_Price, 0) * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end)  End,0) Rate from (  select * from(  SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  tblProductionInventory.Total_Expanse_PerUnit as [Other Cost],tblProductionInventory.Product_Unit_Price as [Net Cost PU], dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.Gross_Unit_Price,0)/Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost  FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <='" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date) Where tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <='" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'GROUP BY dbo.tblProductionInventory.Product_Item_ID, tblProductionInventory.Total_Expanse_PerUnit, tblProductionInventory.Product_Unit_Price,  dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  inner join tbldefproducts on tblproductItem.Product_ID = tbldefproducts.product_id Order by tblProductItem.Product_Item_ID") : ("select p.product_item_id, 0 as [Other cost], 0 as [Net Cost PU], p.Product_Unit_Price as Rate from tblPurchaseOrderDetail p  where shop_id = " + Conversions.ToString(ShopID) + " and po_id = " + Conversions.ToString(POID) + " ")));
				DataTable dataTable = new DataTable();
				dataTable = new DALReports().GetDataTable(strSql);
				strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     tblProductItem.product_item_id,  Case when( tblDefProducts.Pur_Con_factor IS NULL or tblDefProducts.Pur_Con_factor=0) then 1 else tblDefProducts.Pur_Con_factor end AS [Qty/Unit], dbo.tblDefProductPrice.product_price AS [R Price],                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS [ST%],                           dbo.tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], tblDefProducts.Cost_Type as [Product Cost Type], tblDefProducts.Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)") : ("SELECT     tblProductItem.product_item_id,  Case when( tblDefProducts.Pur_Con_factor IS NULL or tblDefProducts.Pur_Con_factor=0) then 1 else tblDefProducts.Pur_Con_factor end AS [Qty/Unit], dbo.tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [R Price],                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS [ST%],                           dbo.tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], tblDefProducts.Cost_Type as [Product Cost Type], tblDefProducts.Average_Cost * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)"));
				DataTable dataTable2 = new DataTable();
				dataTable2 = new DALReports().GetDataTable(strSql);
				DateTime dateTime = default(DateTime);
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(str1: (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: true) != 0) ? " dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code " : " dbo.tblDefProducts.Product_number ", str0: string.Concat(" SELECT '" + Conversions.ToString(dateTime), "' AS Transaction_Date, dbo.tblProductItem.Product_Item_ID, dbo.tblDefproducts.product_id, ")), " AS [Product],"), "   dbo.tblDefProducts.item_name AS [Product Name], "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CallingFrom, "GRN", TextCompare: true) == 0, "dbo.tblDefSizes.field_name", "dbo.tblDefSizes.field_code")), "  AS [Size], dbo.tblDefCombinitions.field_name AS [Color],  "), "   ISNULL(dbo.cboDiscountTypes.field_name, 'Pcs') AS Unit,  "), "    Convert(Numeric(12, "), global::Utility.Utility.gintQtyRound), "), 0) AS Sampling, Convert(Numeric(12, "), global::Utility.Utility.gintQtyRound), "), 0) AS Scheme,  "), "     '' AS [Product Batch No], CONVERT(DATETIME, Null) AS [Expiry Date], 'Batch Detail' AS [Batch Detail],'RFID Detail' AS [RFID Detail],isnull(dbo.tblDefproducts.RFIDProduct,0) AS [isRFIDProduct],'' AS Comments, 'Delete' AS [Delete], "), "   0 AS [FOC Qty], "), "    0 AS [Count] "), "   FROM dbo.tblProductItem INNER JOIN "), "   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN "), "   dbo.cboDiscountTypes ON dbo.tblDefProducts.Pur_Con_Unit = dbo.cboDiscountTypes.discount_type_id INNER JOIN "), "   dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN "), "   dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN "), "   dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id "), "   WHERE   dbo.tblDefProducts.status = 1 AND "), " ('"), dtDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('"), dtDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)"));
				DataTable dataTable3 = new DataTable();
				dataTable3 = new DALReports().GetDataTable(strSql);
				dataTable2?.Constraints.Add("Price", dataTable2.Columns["Product_Item_ID"], primaryKey: true);
				dataTable3?.Constraints.Add("Detail", dataTable3.Columns["Product_Item_ID"], primaryKey: true);
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", dtProduct.Rows.Count, "Gathering Product Details..");
				Application.DoEvents();
				Application.DoEvents();
				foreach (DataRow row in dtProduct.Rows)
				{
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Processing  " + Conversions.ToString(frmProgressBar_Dynamic2.PB.Value) + " Records of " + Conversions.ToString(dtProduct.Rows.Count);
					DataRow dataRow2;
					if (dataTable != null)
					{
						DataRow[] array = dataTable.Select("product_item_id =" + row["product_item_id"].ToString());
						dataRow2 = array[0];
						if (dataRow2 != null)
						{
							row["Rate"] = RuntimeHelpers.GetObjectValue(dataRow2["Rate"]);
							row["Other Cost"] = RuntimeHelpers.GetObjectValue(dataRow2["Other Cost"]);
							row["Net Cost PU"] = RuntimeHelpers.GetObjectValue(dataRow2["Net Cost PU"]);
						}
					}
					if (dataTable3 != null)
					{
						dataRow2 = dataTable3.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
						if (dataRow2 != null)
						{
							row["Transaction_Date"] = RuntimeHelpers.GetObjectValue(dataRow2["Transaction_Date"]);
							row["product_id"] = RuntimeHelpers.GetObjectValue(dataRow2["product_id"]);
							row["Product"] = RuntimeHelpers.GetObjectValue(dataRow2["Product"]);
							row["Product Name"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Name"]);
							row["Size"] = RuntimeHelpers.GetObjectValue(dataRow2["Size"]);
							row["Color"] = RuntimeHelpers.GetObjectValue(dataRow2["Color"]);
							row["Unit"] = RuntimeHelpers.GetObjectValue(dataRow2["Unit"]);
							row["Sampling"] = RuntimeHelpers.GetObjectValue(dataRow2["Sampling"]);
							row["Scheme"] = RuntimeHelpers.GetObjectValue(dataRow2["Scheme"]);
							row["Product Batch No"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Batch No"]);
							row["Expiry Date"] = RuntimeHelpers.GetObjectValue(dataRow2["Expiry Date"]);
							row["Batch Detail"] = RuntimeHelpers.GetObjectValue(dataRow2["Batch Detail"]);
							row["RFID Detail"] = RuntimeHelpers.GetObjectValue(dataRow2["RFID Detail"]);
							row["isRFIDProduct"] = RuntimeHelpers.GetObjectValue(dataRow2["isRFIDProduct"]);
							row["Comments"] = RuntimeHelpers.GetObjectValue(dataRow2["Comments"]);
							row["Delete"] = RuntimeHelpers.GetObjectValue(dataRow2["Delete"]);
							row["FOC Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["FOC Qty"]);
							row["Count"] = RuntimeHelpers.GetObjectValue(dataRow2["Count"]);
						}
					}
					row["Order Qty"] = 1;
					row["Received Qty"] = 0;
					if (dtProduct.Columns.Contains("Quantity"))
					{
						row["Pack Qty"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
					}
					else
					{
						row["Pack Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["Order Qty"], row["Received Qty"]);
					}
					row["Balance Qty"] = RuntimeHelpers.GetObjectValue(row["Pack Qty"]);
					row["FOC"] = 0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row["Pack Qty"], 0, TextCompare: true))
					{
						row["Pack Qty"] = 0;
					}
					if (dataTable2 == null)
					{
						continue;
					}
					dataRow2 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
					if (dataRow2 != null)
					{
						if ((Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Qty/Unit"])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow2["Qty/Unit"], 0, TextCompare: true)) ? true : false)
						{
							dataRow2["Qty/Unit"] = 1;
						}
						row["Unit Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Pack Qty"], dataRow2["Qty/Unit"]);
						row["RP Unit"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2["R Price"], dataRow2["Qty/Unit"]);
						row["Disc%"] = 0;
						row["Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Rate"], row["Disc%"]), 100);
						row["Total Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Disc Amt"], row["Pack Qty"]);
						row["N Rate"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["Rate"], row["Disc Amt"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Tax At Retail Price"])), 0, RuntimeHelpers.GetObjectValue(dataRow2["Tax At Retail Price"])), true, TextCompare: true))
						{
							row["ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["RP Unit"], row["Disc Amt"]), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["RP Unit"], row["Disc Amt"]), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2["ST%"], 100))));
						}
						else
						{
							row["ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["N Rate"], dataRow2["ST%"]), 100);
						}
						row["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["ST Amt"], row["Pack Qty"]);
						row["N Rate"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["N Rate"], row["ST Amt"]);
						row["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Pack Qty"], row["FOC"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row["Total Qty"], 0, TextCompare: true))
						{
							row["Cost Price"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["N Rate"], dataRow2["Qty/Unit"]), row["Pack Qty"]), row["Total Qty"]);
						}
						else
						{
							row["Cost Price"] = 0;
						}
						row["Total Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Pack Qty"], row["N Rate"]);
						row["Qty/Unit"] = RuntimeHelpers.GetObjectValue(dataRow2["Qty/Unit"]);
						row["R Price"] = RuntimeHelpers.GetObjectValue(dataRow2["R Price"]);
						row["ST%"] = RuntimeHelpers.GetObjectValue(dataRow2["ST%"]);
						row["Tax At Retail Price"] = RuntimeHelpers.GetObjectValue(dataRow2["Tax At Retail Price"]);
						row["Product Cost Type"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Cost Type"]);
						row["Margin"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["RP Unit"], row["Cost Price"]);
						row["Margin%"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["Margin"], Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["RP Unit"], 0, TextCompare: true), 1, RuntimeHelpers.GetObjectValue(row["RP Unit"]))), 100);
					}
				}
				if (dtProduct.Columns.Contains("Quantity"))
				{
					dtProduct.Columns.Remove("Quantity");
				}
				return dtProduct;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				frmProgressBar_Dynamic2?.Dispose();
			}
		}
	}

	public DataTable GetResultRowBySession(DataTable dtProduct, DateTime dtDate, string sessionIds, int shopId, string CallingFrom = "GRN", int POID = 0)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(DateTime);
				if (!dtProduct.Columns.Contains("Transaction_Date"))
				{
					dataColumn.ColumnName = "Transaction_Date";
					dtProduct.Columns.Add(dataColumn);
				}
				dtProduct.Columns["Product_Item_ID"].SetOrdinal(1);
				dtProduct.Columns["Transaction_date"].SetOrdinal(0);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(int);
				if (!dtProduct.Columns.Contains("product_item_id"))
				{
					dataColumn2.ColumnName = "product_item_id";
					dtProduct.Columns.Add(dataColumn2);
				}
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(int);
				if (!dtProduct.Columns.Contains("product_id"))
				{
					dataColumn3.ColumnName = "product_id";
					dtProduct.Columns.Add(dataColumn3);
				}
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Product"))
				{
					dataColumn4.ColumnName = "Product";
					dtProduct.Columns.Add(dataColumn4);
				}
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Product Name"))
				{
					dataColumn5.ColumnName = "Product Name";
					dtProduct.Columns.Add(dataColumn5);
				}
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Size"))
				{
					dataColumn6.ColumnName = "Size";
					dtProduct.Columns.Add(dataColumn6);
				}
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Color"))
				{
					dataColumn7.ColumnName = "Color";
					dtProduct.Columns.Add(dataColumn7);
				}
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Unit"))
				{
					dataColumn8.ColumnName = "Unit";
					dtProduct.Columns.Add(dataColumn8);
				}
				DataColumn dataColumn9 = new DataColumn();
				dataColumn9.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("R Price"))
				{
					dataColumn9.ColumnName = "R Price";
					dtProduct.Columns.Add(dataColumn9);
				}
				DataColumn dataColumn10 = new DataColumn();
				dataColumn10.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Qty/Unit"))
				{
					dataColumn10.ColumnName = "Qty/Unit";
					dtProduct.Columns.Add(dataColumn10);
				}
				DataColumn dataColumn11 = new DataColumn();
				dataColumn11.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("RP Unit"))
				{
					dataColumn11.ColumnName = "RP Unit";
					dtProduct.Columns.Add(dataColumn11);
				}
				DataColumn dataColumn12 = new DataColumn();
				dataColumn12.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Rate"))
				{
					dataColumn12.ColumnName = "Rate";
					dtProduct.Columns.Add(dataColumn12);
				}
				DataColumn dataColumn13 = new DataColumn();
				dataColumn13.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Margin"))
				{
					dataColumn13.ColumnName = "Margin";
					dtProduct.Columns.Add(dataColumn13);
				}
				DataColumn dataColumn14 = new DataColumn();
				dataColumn14.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Margin%"))
				{
					dataColumn14.ColumnName = "Margin%";
					dtProduct.Columns.Add(dataColumn14);
				}
				DataColumn dataColumn15 = new DataColumn();
				dataColumn15.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Disc%"))
				{
					dataColumn15.ColumnName = "Disc%";
					dtProduct.Columns.Add(dataColumn15);
				}
				DataColumn dataColumn16 = new DataColumn();
				dataColumn16.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Disc Amt"))
				{
					dataColumn16.ColumnName = "Disc Amt";
					dtProduct.Columns.Add(dataColumn16);
				}
				DataColumn dataColumn17 = new DataColumn();
				dataColumn17.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Total Disc Amt"))
				{
					dataColumn17.ColumnName = "Total Disc Amt";
					dtProduct.Columns.Add(dataColumn17);
				}
				DataColumn dataColumn18 = new DataColumn();
				dataColumn18.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("ST%"))
				{
					dataColumn18.ColumnName = "ST%";
					dtProduct.Columns.Add(dataColumn18);
				}
				DataColumn dataColumn19 = new DataColumn();
				dataColumn19.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("ST Amt"))
				{
					dataColumn19.ColumnName = "ST Amt";
					dtProduct.Columns.Add(dataColumn19);
				}
				DataColumn dataColumn20 = new DataColumn();
				dataColumn20.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Total ST Amt"))
				{
					dataColumn20.ColumnName = "Total ST Amt";
					dtProduct.Columns.Add(dataColumn20);
				}
				DataColumn dataColumn21 = new DataColumn();
				dataColumn21.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("N Rate"))
				{
					dataColumn21.ColumnName = "N Rate";
					dtProduct.Columns.Add(dataColumn21);
				}
				DataColumn dataColumn22 = new DataColumn();
				dataColumn22.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Other Cost"))
				{
					dataColumn22.ColumnName = "Other Cost";
					dtProduct.Columns.Add(dataColumn22);
				}
				DataColumn dataColumn23 = new DataColumn();
				dataColumn23.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Net Cost PU"))
				{
					dataColumn23.ColumnName = "Net Cost PU";
					dtProduct.Columns.Add(dataColumn23);
				}
				DataColumn dataColumn24 = new DataColumn();
				dataColumn24.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Order Qty"))
				{
					dataColumn24.ColumnName = "Order Qty";
					dtProduct.Columns.Add(dataColumn24);
				}
				DataColumn dataColumn25 = new DataColumn();
				dataColumn25.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Received Qty"))
				{
					dataColumn25.ColumnName = "Received Qty";
					dtProduct.Columns.Add(dataColumn25);
				}
				DataColumn dataColumn26 = new DataColumn();
				dataColumn26.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Balance Qty"))
				{
					dataColumn26.ColumnName = "Balance Qty";
					dtProduct.Columns.Add(dataColumn26);
				}
				DataColumn dataColumn27 = new DataColumn();
				dataColumn27.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Pack Qty"))
				{
					dataColumn27.ColumnName = "Pack Qty";
					dtProduct.Columns.Add(dataColumn27);
				}
				DataColumn dataColumn28 = new DataColumn();
				dataColumn28.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Total Amt"))
				{
					dataColumn28.ColumnName = "Total Amt";
					dtProduct.Columns.Add(dataColumn28);
				}
				DataColumn dataColumn29 = new DataColumn();
				dataColumn29.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Sampling"))
				{
					dataColumn29.ColumnName = "Sampling";
					dtProduct.Columns.Add(dataColumn29);
				}
				DataColumn dataColumn30 = new DataColumn();
				dataColumn30.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Scheme"))
				{
					dataColumn30.ColumnName = "Scheme";
					dtProduct.Columns.Add(dataColumn30);
				}
				DataColumn dataColumn31 = new DataColumn();
				dataColumn31.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("FOC"))
				{
					dataColumn31.ColumnName = "FOC";
					dtProduct.Columns.Add(dataColumn31);
				}
				DataColumn dataColumn32 = new DataColumn();
				dataColumn32.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Total Qty"))
				{
					dataColumn32.ColumnName = "Total Qty";
					dtProduct.Columns.Add(dataColumn32);
				}
				DataColumn dataColumn33 = new DataColumn();
				dataColumn33.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Cost Price"))
				{
					dataColumn33.ColumnName = "Cost Price";
					dtProduct.Columns.Add(dataColumn33);
				}
				DataColumn dataColumn34 = new DataColumn();
				dataColumn34.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("Unit Qty"))
				{
					dataColumn34.ColumnName = "Unit Qty";
					dtProduct.Columns.Add(dataColumn34);
				}
				DataColumn dataColumn35 = new DataColumn();
				dataColumn35.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Product Batch No"))
				{
					dataColumn35.ColumnName = "Product Batch No";
					dtProduct.Columns.Add(dataColumn35);
				}
				DataColumn dataColumn36 = new DataColumn();
				dataColumn36.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Expiry Date"))
				{
					dataColumn36.ColumnName = "Expiry Date";
					dtProduct.Columns.Add(dataColumn36);
				}
				DataColumn dataColumn37 = new DataColumn();
				dataColumn37.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Batch Detail"))
				{
					dataColumn37.ColumnName = "Batch Detail";
					dtProduct.Columns.Add(dataColumn37);
				}
				DataColumn dataColumn38 = new DataColumn();
				dataColumn38.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("RFID Detail"))
				{
					dataColumn38.ColumnName = "RFID Detail";
					dtProduct.Columns.Add(dataColumn38);
				}
				DataColumn dataColumn39 = new DataColumn();
				dataColumn39.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("IsRFIDProduct"))
				{
					dataColumn39.ColumnName = "IsRFIDProduct";
					dtProduct.Columns.Add(dataColumn39);
				}
				DataColumn dataColumn40 = new DataColumn();
				dataColumn40.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Comments"))
				{
					dataColumn40.ColumnName = "Comments";
					dtProduct.Columns.Add(dataColumn40);
				}
				DataColumn dataColumn41 = new DataColumn();
				dataColumn41.DataType = typeof(string);
				if (!dtProduct.Columns.Contains("Delete"))
				{
					dataColumn41.ColumnName = "Delete";
					dtProduct.Columns.Add(dataColumn41);
				}
				DataColumn dataColumn42 = new DataColumn();
				dataColumn42.DataType = typeof(double);
				if (!dtProduct.Columns.Contains("FOC Qty"))
				{
					dataColumn42.ColumnName = "FOC Qty";
					dtProduct.Columns.Add(dataColumn42);
				}
				DataColumn dataColumn43 = new DataColumn();
				dataColumn43.DataType = typeof(int);
				if (!dtProduct.Columns.Contains("Product Cost Type"))
				{
					dataColumn43.ColumnName = "Product Cost Type";
					dtProduct.Columns.Add(dataColumn43);
				}
				DataColumn dataColumn44 = new DataColumn();
				dataColumn44.DataType = typeof(bool);
				if (!dtProduct.Columns.Contains("Tax At Retail Price"))
				{
					dataColumn44.ColumnName = "Tax At Retail Price";
					dtProduct.Columns.Add(dataColumn44);
				}
				DataColumn dataColumn45 = new DataColumn();
				dataColumn45.DataType = typeof(int);
				if (!dtProduct.Columns.Contains("Count"))
				{
					dataColumn45.ColumnName = "Count";
					dtProduct.Columns.Add(dataColumn45);
				}
				if (dtDate.Hour <= 0)
				{
					dtDate = Conversions.ToDate(Conversions.ToString(dtDate) + " " + CBOCollectionDAL.GetServerDateTime().ToShortTimeString());
				}
				string strSql = (global::Utility.Utility.gblnMultiCurrencyON ? ((POID <= 0) ? ("select distinct tblProductItem.product_item_id,isnull([Other Cost],0) as [Other Cost] , isnull([Net Cost PU],0) as [Net Cost PU], isnull(case when (Cost is not null and Cost <> 0.00000000) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end   else (isNull(tblProductItem.Avg_Cost_Price, 0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end)  End,0) Rate from (  select * from(  SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  tblProductionInventory.Total_Expanse_PerUnit as [Other Cost],tblProductionInventory.Product_Unit_Price as [Net Cost PU], dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.Gross_Unit_Price,0)/Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost  FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid= " + Conversions.ToString(shopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\t Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <='" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate=DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)   inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid= " + Conversions.ToString(shopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\t Where tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <='" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'GROUP BY dbo.tblProductionInventory.Product_Item_ID, tblProductionInventory.Total_Expanse_PerUnit, tblProductionInventory.Product_Unit_Price,  dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  inner join tbldefproducts on tblproductItem.Product_ID = tbldefproducts.product_id inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid= " + Conversions.ToString(shopId) + ") s on s.productitemid=tblProductItem.product_item_id  Order by tblProductItem.Product_Item_ID") : ("select p.product_item_id, 0 as [Other cost], 0 as [Net Cost PU], p.Product_Unit_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as Rate from tblPurchaseOrderDetail p  inner join tblsessiondetail s on p.product_item_id = s.ProductItemID  where shop_id = " + Conversions.ToString(shopId) + " and po_id = " + Conversions.ToString(POID) + " and s.SessionID in (" + sessionIds + ")")) : ((POID <= 0) ? ("select distinct tblProductItem.product_item_id,isnull([Other Cost],0) as [Other Cost] , isnull([Net Cost PU],0) as [Net Cost PU], isnull(case when (Cost is not null and Cost <> 0.00000000) then Cost * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end   else (isNull(tblProductItem.Avg_Cost_Price, 0) * case when Isnull(Pur_Con_Factor,0) < 1 then 1 else Pur_Con_Factor end)  End,0) Rate from (  select * from(  SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  tblProductionInventory.Total_Expanse_PerUnit as [Other Cost],tblProductionInventory.Product_Unit_Price as [Net Cost PU], dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.Gross_Unit_Price,0)/Isnull(dbo.tblProductionInventory.Purchase_factor,0) as Cost  FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid= " + Conversions.ToString(shopId) + ") s on s.productitemid=tblProductionInventory.product_item_id  Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <='" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid= " + Conversions.ToString(shopId) + ") s on s.productitemid=tblProductionInventory.product_item_id\tWhere tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <='" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'GROUP BY dbo.tblProductionInventory.Product_Item_ID, tblProductionInventory.Total_Expanse_PerUnit, tblProductionInventory.Product_Unit_Price,  dbo.tblProductionInventory.Gross_Unit_Price,Isnull(dbo.tblProductionInventory.Purchase_factor,0)) as CostQuery ) as CalculatedCostPrice  right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  inner join tbldefproducts on tblproductItem.Product_ID = tbldefproducts.product_id inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid= " + Conversions.ToString(shopId) + ") s on s.productitemid=tblProductItem.product_item_id  Order by tblProductItem.Product_Item_ID") : ("select p.product_item_id, 0 as [Other cost], 0 as [Net Cost PU], p.Product_Unit_Price as Rate from tblPurchaseOrderDetail p  inner join tblsessiondetail s on p.product_item_id = s.ProductItemID  where shop_id = " + Conversions.ToString(shopId) + " and po_id = " + Conversions.ToString(POID) + " and s.SessionID in (" + sessionIds + ")")));
				DataTable dataTable = new DataTable();
				dataTable = new DALReports().GetDataTable(strSql);
				strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     tblProductItem.product_item_id,  Case when( tblDefProducts.Pur_Con_factor IS NULL or tblDefProducts.Pur_Con_factor=0) then 1 else tblDefProducts.Pur_Con_factor end AS [Qty/Unit], dbo.tblDefProductPrice.product_price AS [R Price],                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS [ST%],                           dbo.tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], tblDefProducts.Cost_Type as [Product Cost Type], tblDefProducts.Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid= " + Conversions.ToString(shopId) + ") s on s.productitemid=tblProductItem.product_item_id    WHERE                 dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)") : ("SELECT     tblProductItem.product_item_id,  Case when( tblDefProducts.Pur_Con_factor IS NULL or tblDefProducts.Pur_Con_factor=0) then 1 else tblDefProducts.Pur_Con_factor end AS [Qty/Unit], dbo.tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [R Price],                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS [ST%],                           dbo.tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], tblDefProducts.Cost_Type as [Product Cost Type], tblDefProducts.Average_Cost * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( " + sessionIds + "  )) and shopid= " + Conversions.ToString(shopId) + ") s on s.productitemid=tblProductItem.product_item_id    WHERE                 dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)"));
				DataTable dataTable2 = new DataTable();
				dataTable2 = new DALReports().GetDataTable(strSql);
				DateTime dateTime = default(DateTime);
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(str1: (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: true) != 0) ? " dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code " : " dbo.tblDefProducts.Product_number ", str0: string.Concat(" SELECT '" + Conversions.ToString(dateTime), "' AS Transaction_Date, dbo.tblProductItem.Product_Item_ID, dbo.tblDefproducts.product_id, ")), " AS [Product],"), "   dbo.tblDefProducts.item_name AS [Product Name], "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CallingFrom, "GRN", TextCompare: true) == 0, "dbo.tblDefSizes.field_name", "dbo.tblDefSizes.field_code")), " AS [Size], dbo.tblDefCombinitions.field_name AS [Color],  "), "   ISNULL(dbo.cboDiscountTypes.field_name, 'Pcs') AS Unit,  "), "    Convert(Numeric(12, "), global::Utility.Utility.gintQtyRound), "), 0) AS Sampling, Convert(Numeric(12, "), global::Utility.Utility.gintQtyRound), "), 0) AS Scheme,  "), "     '' AS [Product Batch No], CONVERT(DATETIME, Null) AS [Expiry Date], 'Batch Detail' AS [Batch Detail],'RFID Detail' AS [RFID Detail],isnull(dbo.tblDefproducts.RFIDProduct,0) AS [isRFIDProduct],'' AS Comments, 'Delete' AS [Delete], "), "   0 AS [FOC Qty], "), "    0 AS [Count] "), "   FROM dbo.tblProductItem INNER JOIN "), "   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN "), "   dbo.cboDiscountTypes ON dbo.tblDefProducts.Pur_Con_Unit = dbo.cboDiscountTypes.discount_type_id INNER JOIN "), "   dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN "), "   dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN "), "   dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id "), " inner join (select distinct productitemid, shopid from tblsessiondetail where   (sessionid in( "), sessionIds), "  )) and shopid= "), shopId), ") s on s.productitemid=tblProductItem.product_item_id "), "   WHERE   dbo.tblDefProducts.status = 1 AND "), " ('"), dtDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('"), dtDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)"));
				DataTable dataTable3 = new DataTable();
				dataTable3 = new DALReports().GetDataTable(strSql);
				dataTable2?.Constraints.Add("Price", dataTable2.Columns["Product_Item_ID"], primaryKey: true);
				dataTable3?.Constraints.Add("Detail", dataTable3.Columns["Product_Item_ID"], primaryKey: true);
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRN", dtProduct.Rows.Count, "Gathering Product Details..");
				Application.DoEvents();
				Application.DoEvents();
				foreach (DataRow row in dtProduct.Rows)
				{
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Processing  " + Conversions.ToString(frmProgressBar_Dynamic2.PB.Value) + " Records of " + Conversions.ToString(dtProduct.Rows.Count);
					DataRow dataRow2;
					if (dataTable != null)
					{
						DataRow[] array = dataTable.Select("product_item_id =" + row["product_item_id"].ToString());
						dataRow2 = array[0];
						if (dataRow2 != null)
						{
							row["Rate"] = RuntimeHelpers.GetObjectValue(dataRow2["Rate"]);
							row["Other Cost"] = RuntimeHelpers.GetObjectValue(dataRow2["Other Cost"]);
							row["Net Cost PU"] = RuntimeHelpers.GetObjectValue(dataRow2["Net Cost PU"]);
						}
					}
					if (dataTable3 != null)
					{
						dataRow2 = dataTable3.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
						if (dataRow2 != null)
						{
							row["Transaction_Date"] = RuntimeHelpers.GetObjectValue(dataRow2["Transaction_Date"]);
							row["product_id"] = RuntimeHelpers.GetObjectValue(dataRow2["product_id"]);
							row["Product"] = RuntimeHelpers.GetObjectValue(dataRow2["Product"]);
							row["Product Name"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Name"]);
							row["Size"] = RuntimeHelpers.GetObjectValue(dataRow2["Size"]);
							row["Color"] = RuntimeHelpers.GetObjectValue(dataRow2["Color"]);
							row["Unit"] = RuntimeHelpers.GetObjectValue(dataRow2["Unit"]);
							row["Sampling"] = RuntimeHelpers.GetObjectValue(dataRow2["Sampling"]);
							row["Scheme"] = RuntimeHelpers.GetObjectValue(dataRow2["Scheme"]);
							row["Product Batch No"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Batch No"]);
							row["Expiry Date"] = RuntimeHelpers.GetObjectValue(dataRow2["Expiry Date"]);
							row["Batch Detail"] = RuntimeHelpers.GetObjectValue(dataRow2["Batch Detail"]);
							row["RFID Detail"] = RuntimeHelpers.GetObjectValue(dataRow2["RFID Detail"]);
							row["isRFIDProduct"] = RuntimeHelpers.GetObjectValue(dataRow2["isRFIDProduct"]);
							row["Comments"] = RuntimeHelpers.GetObjectValue(dataRow2["Comments"]);
							row["Delete"] = RuntimeHelpers.GetObjectValue(dataRow2["Delete"]);
							row["FOC Qty"] = RuntimeHelpers.GetObjectValue(dataRow2["FOC Qty"]);
							row["Count"] = RuntimeHelpers.GetObjectValue(dataRow2["Count"]);
						}
					}
					row["Order Qty"] = 1;
					row["Received Qty"] = 0;
					if (dtProduct.Columns.Contains("Quantity"))
					{
						row["Pack Qty"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
					}
					else
					{
						row["Pack Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["Order Qty"], row["Received Qty"]);
					}
					row["Balance Qty"] = RuntimeHelpers.GetObjectValue(row["Pack Qty"]);
					row["FOC"] = 0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row["Pack Qty"], 0, TextCompare: true))
					{
						row["Pack Qty"] = 0;
					}
					if (dataTable2 == null)
					{
						continue;
					}
					dataRow2 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
					if (dataRow2 != null)
					{
						if ((Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Qty/Unit"])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow2["Qty/Unit"], 0, TextCompare: true)) ? true : false)
						{
							dataRow2["Qty/Unit"] = 1;
						}
						row["Unit Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Pack Qty"], dataRow2["Qty/Unit"]);
						row["RP Unit"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2["R Price"], dataRow2["Qty/Unit"]);
						row["Disc%"] = 0;
						row["Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Rate"], row["Disc%"]), 100);
						row["Total Disc Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Disc Amt"], row["Pack Qty"]);
						row["N Rate"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["Rate"], row["Disc Amt"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow2["Tax At Retail Price"])), 0, RuntimeHelpers.GetObjectValue(dataRow2["Tax At Retail Price"])), true, TextCompare: true))
						{
							row["ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["RP Unit"], row["Disc Amt"]), Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["RP Unit"], row["Disc Amt"]), Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataRow2["ST%"], 100))));
						}
						else
						{
							row["ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["N Rate"], dataRow2["ST%"]), 100);
						}
						row["Total ST Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["ST Amt"], row["Pack Qty"]);
						row["N Rate"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["N Rate"], row["ST Amt"]);
						row["Total Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row["Pack Qty"], row["FOC"]);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row["Total Qty"], 0, TextCompare: true))
						{
							row["Cost Price"] = Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["N Rate"], dataRow2["Qty/Unit"]), row["Pack Qty"]), row["Total Qty"]);
						}
						else
						{
							row["Cost Price"] = 0;
						}
						row["Total Amt"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Pack Qty"], row["N Rate"]);
						row["Qty/Unit"] = RuntimeHelpers.GetObjectValue(dataRow2["Qty/Unit"]);
						row["R Price"] = RuntimeHelpers.GetObjectValue(dataRow2["R Price"]);
						row["ST%"] = RuntimeHelpers.GetObjectValue(dataRow2["ST%"]);
						row["Tax At Retail Price"] = RuntimeHelpers.GetObjectValue(dataRow2["Tax At Retail Price"]);
						row["Product Cost Type"] = RuntimeHelpers.GetObjectValue(dataRow2["Product Cost Type"]);
						row["Margin"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(row["RP Unit"], row["Cost Price"]);
						row["Margin%"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row["Margin"], Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["RP Unit"], 0, TextCompare: true), 1, RuntimeHelpers.GetObjectValue(row["RP Unit"]))), 100);
					}
				}
				if (dtProduct.Columns.Contains("Quantity"))
				{
					dtProduct.Columns.Remove("Quantity");
				}
				return dtProduct;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				frmProgressBar_Dynamic2?.Dispose();
			}
		}
	}

	public DataTable GetResultRow(int Product_Item_ID, DateTime dtDate, int PO_ID, int shop_id, string CallingForm = "GRN", string UserType = "", bool poBasedGrn = false)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		try
		{
			double num13 = default(double);
			string commandText;
			if (PO_ID != 0)
			{
				if (DatalogEntery)
				{
					num = GetPOOrderQty(Product_Item_ID, PO_ID, shop_id, null, UserType);
					num2 = GetPOReceivedQty(Product_Item_ID, PO_ID, shop_id, null, UserType);
					DataRow pORateAndOtherValues = GetPORateAndOtherValues(Product_Item_ID, PO_ID, shop_id, UserType);
					if (pORateAndOtherValues != null)
					{
						num5 = Conversions.ToDouble(pORateAndOtherValues["Rate"]);
						num8 = Conversions.ToDouble(pORateAndOtherValues["Sampling"]);
						num9 = Conversions.ToDouble(pORateAndOtherValues["Scheme"]);
						num10 = Conversions.ToDouble(pORateAndOtherValues["DiscTotal"]);
					}
					num4 = num8 + num9;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) == 0)
					{
						DataRow pOSalesTaxInfo = GetPOSalesTaxInfo(Product_Item_ID, PO_ID, shop_id, UserType);
						if (pOSalesTaxInfo != null)
						{
							num11 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(pOSalesTaxInfo[0])), 0, RuntimeHelpers.GetObjectValue(pOSalesTaxInfo[0])));
							num13 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(pOSalesTaxInfo[1])), 0, RuntimeHelpers.GetObjectValue(pOSalesTaxInfo[1])));
							num12 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(pOSalesTaxInfo[2])), 0, RuntimeHelpers.GetObjectValue(pOSalesTaxInfo[2])));
						}
					}
				}
				else
				{
					num = GetPOOrderQty(Product_Item_ID, PO_ID);
					num2 = GetPOReceivedQty(Product_Item_ID, PO_ID, shop_id);
					num5 = GetPORate(Product_Item_ID, PO_ID, shop_id);
				}
			}
			else
			{
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					DataTable dataTable = new DataTable();
					dataTable = new DALReports().GetDataTable("select * from tblProductionInventory where shop_id = " + Conversions.ToString(shop_id) + " and Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + " ");
					commandText = ((dataTable.Rows.Count != 0) ? ("SELECT   top 1   ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1) AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) as [Other Cost] ,ISNULL( Product_Unit_Price ,0) as [Net Cost PU]   FROM         tblProductionInventory   WHERE     production_inventory_id = ( select top 1 production_inventory_id   FROM         tblProductionInventory  p Inner join tblsupplierinvoice s on p.batch_no = s.batch_no  and p.shop_id = s.shop_id   WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "') and p.shop_id = " + Conversions.ToString(shop_id) + ")  order by invoice_date desc ) and shop_id = " + Conversions.ToString(shop_id) + " AND Product_Item_ID = " + Conversions.ToString(Product_Item_ID)) : ("SELECT  top 1    ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as [Other Cost] ,ISNULL( Product_Unit_Price ,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as [Net Cost PU]   FROM         tblProductionInventory   WHERE     production_inventory_id = (  select top 1 production_inventory_id   FROM         tblProductionInventory  p Inner join tblsupplierinvoice s on p.batch_no = s.batch_no  and p.shop_id = s.shop_id  WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "')) and p.shop_id = " + Conversions.ToString(shop_id) + "  order by invoice_date desc  ) AND Product_Item_ID = " + Conversions.ToString(Product_Item_ID)));
				}
				else
				{
					commandText = "SELECT top 1   ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1)  AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) as [Other Cost] ,ISNULL( Product_Unit_Price ,0) as [Net Cost PU]   FROM         tblProductionInventory   WHERE     production_inventory_id = (                                         SELECT   top 1 production_inventory_id   FROM         tblProductionInventory  p Inner join tblsupplierinvoice s on p.batch_no = s.batch_no  and p.shop_id = s.shop_id   WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "'))  order by invoice_date desc ) AND Product_Item_ID = " + Conversions.ToString(Product_Item_ID);
				}
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader != null)
				{
					if (sqlDataReader.HasRows)
					{
						sqlDataReader.Read();
						num5 = Conversions.ToDouble(sqlDataReader["Gross_Unit_Price"]);
						num6 = Conversions.ToDouble(sqlDataReader["Other Cost"]);
						num7 = Conversions.ToDouble(sqlDataReader["Net Cost PU"]);
					}
					else
					{
						num5 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     Isnull(Avg_Cost_Price,0) as Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  ") : ("SELECT     Isnull(Avg_Cost_Price,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ")  "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
						num6 = 0.0;
						num7 = 0.0;
					}
				}
				else
				{
					num5 = 0.0;
					num6 = 0.0;
					num7 = 0.0;
				}
			}
			double num14 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Interaction.IIf((PO_ID == 0 && num == 0.0) ? true : false, 1, num), num2));
			double num15 = Conversions.ToDouble(Interaction.IIf((PO_ID == 0 && num == 0.0) ? true : false, 0, num14));
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOBasedGRN"), "True", TextCompare: true) == 0 && poBasedGrn) ? true : false)
			{
				num14 = 0.0;
			}
			if (num14 < 0.0)
			{
				num14 = 0.0;
			}
			commandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT   convert(numeric(18,4),  dbo.tblDefProducts.Pur_Con_factor) AS QtyPerUnit, dbo.tblDefProductPrice.product_price AS R_Price,                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS STPercent,                           dbo.tblDefProducts.Tax_At_Retail_Price AS Tax_At_Retail_Price, tblDefProducts.Cost_Type, tblDefProducts.Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy/MM/dd") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy/MM/dd") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)") : ("SELECT     dbo.tblDefProducts.Pur_Con_factor AS QtyPerUnit, dbo.tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS R_Price,                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS STPercent,                           dbo.tblDefProducts.Tax_At_Retail_Price AS Tax_At_Retail_Price, tblDefProducts.Cost_Type, tblDefProducts.Average_Cost * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy/MM/dd") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy/MM/dd") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)"));
			DataTable dataTable2 = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable2);
			double num16 = default(double);
			double num17 = default(double);
			double num18 = default(double);
			double num19 = default(double);
			double num21 = default(double);
			double num22 = default(double);
			double num23 = default(double);
			double num24 = default(double);
			if (dataTable2.Rows.Count > 0)
			{
				num16 = (((Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["QtyPerUnit"])) || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable2.Rows[0]["QtyPerUnit"], 0, TextCompare: true)) && 0 == 0) ? 1.0 : Conversions.ToDouble(dataTable2.Rows[0]["QtyPerUnit"]));
				num17 = num14 * num16 + num4;
				num18 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[0]["R_Price"], num16));
				num19 = 0.0;
				double num20 = num5 * num19 / 100.0;
				if (PO_ID != 0)
				{
					if (num != 0.0)
					{
						num20 = num10 / num;
					}
					num21 = num20;
					num19 = ((!(num5 <= 0.0)) ? (num20 * 100.0 / Math.Abs(num5)) : 0.0);
				}
				if (PO_ID == 0)
				{
					num5 *= num16;
				}
				num22 = num5 - num20;
				if ((PO_ID <= 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) != 0 || !(num13 > 0.0)) ? true : false)
				{
					num13 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Tax_At_Retail_Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Tax_At_Retail_Price"])), true, TextCompare: true)) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num22, dataTable2.Rows[0]["STPercent"]), 100)) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num18 - num20, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num18 - num20, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[0]["STPercent"], 100))))));
				}
				num22 += num13;
				num23 = num14 + num4 / num16;
				if (num23 > 0.0)
				{
					num3 = num22 / num16 * num14 / num23;
				}
				num24 = num12 + num5 * num14;
				num24 -= num21 * num14;
			}
			string text = ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CallingForm, "Matrix", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: true) == 0))) ? " case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end " : " dbo.tblDefProducts.Product_number ");
			DateTime dateTime = default(DateTime);
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(" SELECT '" + Conversions.ToString(dateTime), "' AS Transaction_Date, dbo.tblProductItem.Product_Item_ID, dbo.tblDefproducts.product_id, "), text), " AS [Product], "), "   dbo.tblDefProducts.item_name AS [Product Name], "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CallingForm, "GRN", TextCompare: true) == 0, "dbo.tblDefSizes.field_name", "dbo.tblDefSizes.field_code")), " AS [Size], dbo.tblDefCombinitions.field_name AS [Color],  "));
				commandText = (((PO_ID <= 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) != 0 || !(num13 > 0.0)) && 0 == 0) ? (commandText + "   ISNULL(dbo.cboDiscountTypes.field_name, 'Pcs') AS Unit, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), dbo.tblDefProductPrice.product_price) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [R Price], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num16) + ") AS [Qty/Unit], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num18) + ") AS [RP Unit], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num5) + ") AS Rate,(( Cast(" + Conversions.ToString(num18) + " as Float ))- Cast(" + Conversions.ToString(num3) + " * case when Pur_Con_factor is null or Pur_Con_factor = 0 then 1 else ISNULL(tblDefProducts.Pur_Con_factor, 1) end as Float )) As [Margin],((( Cast( " + Conversions.ToString(num18) + " as Float ))- Cast(" + Conversions.ToString(num3) + " * case when Pur_Con_factor is null or Pur_Con_factor = 0 then 1 else ISNULL(tblDefProducts.Pur_Con_factor, 1) end as Float ))/ case when " + Conversions.ToString(num18) + "=0 then 1 else Cast(" + Conversions.ToString(num18) + " as Float ) end) *100 as [Margin%], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num19) + " ) AS [Disc%], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num21) + ") AS [Disc Amt],Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num21 * num14) + ") AS [Total Disc Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), ISNULL(dbo.tblDefProducts.Sale_Tax, 0)) AS [ST%], Convert(Numeric(12, 4), " + Conversions.ToString(num13) + ") AS [ST Amt],Convert(Numeric(12, 4), " + Conversions.ToString(num13 * num14) + ") AS [Total ST Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num22) + ") AS [N Rate], ") : (commandText + "   ISNULL(dbo.cboDiscountTypes.field_name, 'Pcs') AS Unit, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), dbo.tblDefProductPrice.product_price) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [R Price], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num16) + ") AS [Qty/Unit], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num18) + ") AS [RP Unit], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num5) + ") AS Rate,(( Cast(" + Conversions.ToString(num18) + " as Float ))- Cast(" + Conversions.ToString(num3) + " * case when Pur_Con_factor is null or Pur_Con_factor = 0 then 1 else ISNULL(tblDefProducts.Pur_Con_factor, 1) end as Float )) As [Margin],((( Cast( " + Conversions.ToString(num18) + " as Float ))- Cast(" + Conversions.ToString(num3) + " * case when Pur_Con_factor is null or Pur_Con_factor = 0 then 1 else ISNULL(tblDefProducts.Pur_Con_factor, 1) end as Float ))/ case when " + Conversions.ToString(num18) + "=0 then 1 else Cast(" + Conversions.ToString(num18) + " as Float ) end) *100 as [Margin%], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num19) + " ) AS [Disc%], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num21) + ") AS [Disc Amt],Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num21 * num14) + ") AS [Total Disc Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num11) + ") AS [ST%], Convert(Numeric(12, 4), " + Conversions.ToString(num13) + ") AS [ST Amt],Convert(Numeric(12, 4), " + Conversions.ToString(num12) + ") AS [Total ST Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num22) + ") AS [N Rate], "));
				commandText = commandText + "   " + Conversions.ToString(num6) + " as [Other Cost], " + Conversions.ToString(num7) + " as [Net Cost PU],    " + Conversions.ToString(num) + " AS [Order Qty], " + Conversions.ToString(num2) + " AS [Received Qty], " + Conversions.ToString(num15) + " AS [Balance Qty], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num14) + ") AS [Pack Qty], convert(Numeric(20, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num24) + ") AS [Total Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(num8) + ") AS Sampling, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(num9) + ") AS Scheme,     Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num4) + ") AS FOC, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num23) + ") AS [Total Qty], Convert(Numeric(18, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num3) + ") AS [Cost Price], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num17) + ") AS [Unit Qty], '' AS [Product Batch No], CONVERT(DATETIME, Null) AS [Expiry Date], 'Batch Detail' AS [Batch Detail],'RFID Detail' AS [RFID Detail],isnull(dbo.tblDefproducts.RFIDProduct,0) AS [isRFIDProduct],'' AS Comments, 'Delete' AS [Delete],    0 AS [FOC Qty],    tblDefProducts.Cost_Type AS [Product Cost Type], tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], 0 AS [Count]    FROM dbo.tblProductItem INNER JOIN    dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN    dbo.cboDiscountTypes ON dbo.tblDefProducts.Pur_Con_Unit = dbo.cboDiscountTypes.discount_type_id INNER JOIN    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN    dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN    dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id    WHERE dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy/MM/dd") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy/MM/dd") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)";
			}
			else
			{
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(" SELECT '" + Conversions.ToString(dateTime), "' AS Transaction_Date, dbo.tblProductItem.Product_Item_ID, dbo.tblDefproducts.product_id, "), text), " AS [Product], "), "   dbo.tblDefProducts.item_name AS [Product Name], "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CallingForm, "GRN", TextCompare: true) == 0, "dbo.tblDefSizes.field_name", "dbo.tblDefSizes.field_code")), " AS [Size], dbo.tblDefCombinitions.field_name AS [Color],  "));
				commandText = (((PO_ID <= 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePOSaleTax").ToUpper(), "TRUE", TextCompare: true) != 0 || !(num13 > 0.0)) && 0 == 0) ? (commandText + "   ISNULL(dbo.cboDiscountTypes.field_name, 'Pcs') AS Unit, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), dbo.tblDefProductPrice.product_price) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [R Price], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num16) + ") AS [Qty/Unit], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num18) + ") AS [RP Unit], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num5) + ") AS Rate,(( Cast(" + Conversions.ToString(num18) + " as Float ))- Cast(" + Conversions.ToString(num3) + " * case when Pur_Con_factor is null or Pur_Con_factor = 0 then 1 else ISNULL(tblDefProducts.Pur_Con_factor, 1) end as Float )) As [Margin],((( Cast( " + Conversions.ToString(num18) + " as Float ))- Cast(" + Conversions.ToString(num3) + " * case when Pur_Con_factor is null or Pur_Con_factor = 0 then 1 else ISNULL(tblDefProducts.Pur_Con_factor, 1) end as Float ))/ case when " + Conversions.ToString(num18) + "=0 then 1 else Cast(" + Conversions.ToString(num18) + " as Float ) end) *100 as [Margin%], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num19) + " ) AS [Disc%], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num21) + ") AS [Disc Amt],Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num21 * num14) + ") AS [Total Disc Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), ISNULL(dbo.tblDefProducts.Sale_Tax, 0)) AS [ST%], Convert(Numeric(12, 4), " + Conversions.ToString(num13) + ") AS [ST Amt],Convert(Numeric(12, 4), " + Conversions.ToString(num13 * num14) + ") AS [Total ST Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num22) + ") AS [N Rate], ") : (commandText + "   ISNULL(dbo.cboDiscountTypes.field_name, 'Pcs') AS Unit, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), dbo.tblDefProductPrice.product_price)\t* " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [R Price], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),  " + Conversions.ToString(num16) + ") AS [Qty/Unit], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num18) + ") AS [RP Unit], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num5) + ") AS Rate,(( Cast(" + Conversions.ToString(num18) + " as Float ))- Cast(" + Conversions.ToString(num3) + " * case when Pur_Con_factor is null or Pur_Con_factor = 0 then 1 else ISNULL(tblDefProducts.Pur_Con_factor, 1) end as Float )) As [Margin],((( Cast( " + Conversions.ToString(num18) + " as Float ))- Cast(" + Conversions.ToString(num3) + " * case when Pur_Con_factor is null or Pur_Con_factor = 0 then 1 else ISNULL(tblDefProducts.Pur_Con_factor, 1) end as Float ))/ case when " + Conversions.ToString(num18) + "=0 then 1 else Cast(" + Conversions.ToString(num18) + " as Float ) end) *100 as [Margin%], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num19) + " ) AS [Disc%], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num21) + ") AS [Disc Amt],Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num21 * num14) + ") AS [Total Disc Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num11) + ") AS [ST%], Convert(Numeric(12, 4), " + Conversions.ToString(num13) + ") AS [ST Amt],Convert(Numeric(12, 4), " + Conversions.ToString(num12) + ") AS [Total ST Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num22) + ") AS [N Rate], "));
				commandText = commandText + "   " + Conversions.ToString(num6) + " as [Other Cost], " + Conversions.ToString(num7) + " as [Net Cost PU],    " + Conversions.ToString(num) + " AS [Order Qty], " + Conversions.ToString(num2) + " AS [Received Qty], " + Conversions.ToString(num15) + " AS [Balance Qty], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num14) + ") AS [Pack Qty], convert(Numeric(20, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num24) + ") AS [Total Amt], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(num8) + ") AS Sampling, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(num9) + ") AS Scheme,     Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num4) + ") AS FOC, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num23) + ") AS [Total Qty], Convert(Numeric(18, 6), " + Conversions.ToString(num3) + ") AS [Cost Price], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "), " + Conversions.ToString(num17) + ") AS [Unit Qty], '' AS [Product Batch No], CONVERT(DATETIME, Null) AS [Expiry Date], 'Batch Detail' AS [Batch Detail], 'RFID Detail' AS [RFID Detail],isnull(dbo.tblDefproducts.RFIDProduct,0) AS [isRFIDProduct], '' AS Comments, 'Delete' AS [Delete],    0 AS [FOC Qty],    tblDefProducts.Cost_Type AS [Product Cost Type], tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], 0 AS [Count]    FROM dbo.tblProductItem INNER JOIN    dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN    dbo.cboDiscountTypes ON dbo.tblDefProducts.Pur_Con_Unit = dbo.cboDiscountTypes.discount_type_id INNER JOIN    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN    dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN    dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id    WHERE dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy/MM/dd") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy/MM/dd") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)";
			}
			sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			DataTable dataTable3 = new DataTable();
			sqlDataAdapter.Fill(dataTable3);
			return dataTable3;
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

	public double GetPORate(int Product_Item_ID, int PO_ID, int shop_id, string UserType = "")
	{
		try
		{
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: DatalogEntery ? ("SELECT Product_Unit_Price AS Rate FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " and Shop_ID = " + Conversions.ToString(shop_id) + "and UserType = '" + UserType + "'") : ("SELECT Product_Unit_Price AS Rate FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + ""), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetPOOrderQty(int Product_Item_ID, int PO_ID, int shop_id = 0, SqlTransaction trans = null, string UserType = "")
	{
		try
		{
			string strSql = ((!DatalogEntery) ? ("SELECT isnull(SUM(po_qty), 0) FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " ") : ("SELECT isnull(SUM(po_qty), 0) FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " and Shop_Id = " + Conversions.ToString(shop_id) + " and UserType = '" + UserType + "'"));
			DALReports dALReports = new DALReports();
			return Conversions.ToDouble(dALReports.ReturnDataRow(strSql, trans)[0]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetPOReceivedQty(int Product_Item_ID, int PO_ID, int shop_id, SqlTransaction trans = null, string UserType = "")
	{
		try
		{
			string strSql = ((!DatalogEntery) ? (" SELECT ISNULL(SUM(Purchase_qty), 0) AS ReceivedQty  FROM dbo.tblProductionInventory  WHERE Batch_No IN ((SELECT     dbo.tblSuppPurchaseReturn.return_batchno AS Batch_No  FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblSuppPurchaseReturn ON dbo.tblSupplierInvoice.invoice_id = dbo.tblSuppPurchaseReturn.invoice_id  WHERE (dbo.tblSupplierInvoice.po_id = " + Conversions.ToString(PO_ID) + ") AND (tblProductionInventory.Shop_id = " + Conversions.ToString(shop_id) + "))     UNION  (SELECT batch_no  FROM dbo.tblSupplierInvoice  WHERE (po_id = " + Conversions.ToString(PO_ID) + "))) AND (Product_Item_ID IN (" + Conversions.ToString(Product_Item_ID) + ") AND (Shop_id=" + Conversions.ToString(shop_id) + "))  ") : (" SELECT ISNULL(SUM(Purchase_qty), 0) AS ReceivedQty  FROM dbo.tblProductionInventory  WHERE Batch_No IN ((SELECT     dbo.tblSuppPurchaseReturn.return_batchno AS Batch_No  FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblSuppPurchaseReturn ON dbo.tblSupplierInvoice.invoice_id = dbo.tblSuppPurchaseReturn.invoice_id  WHERE (dbo.tblSupplierInvoice.po_id = " + Conversions.ToString(PO_ID) + ") AND (tblSupplierInvoice.Shop_id = " + Conversions.ToString(shop_id) + ") AND dbo.tblSupplierInvoice.UserType = '" + UserType + "')   UNION  (SELECT tblSupplierInvoice.batch_no  FROM dbo.tblSupplierInvoice INNER JOIN tblProductionInventory ON tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No AND  tblSupplierInvoice.shop_id = tblProductionInventory.shop_id WHERE (po_id = " + Conversions.ToString(PO_ID) + ") AND (Product_Item_ID IN (" + Conversions.ToString(Product_Item_ID) + ") AND (tblSupplierInvoice.Shop_id=" + Conversions.ToString(shop_id) + ") AND dbo.tblSupplierInvoice.UserType = '" + UserType + "' and tblProductionInventory.batch_type = 'Purchase') ))  and  Product_Item_ID IN (" + Conversions.ToString(Product_Item_ID) + ") AND (Shop_id=" + Conversions.ToString(shop_id) + ") "));
			DALReports dALReports = new DALReports();
			return Conversions.ToDouble(dALReports.ReturnDataRow(strSql, trans)[0].ToString());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetRecord(int ShopID, double BatchNo, SqlTransaction Trans)
	{
		double result = default(double);
		try
		{
			string text = "";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? ("select sum(isnull(sale_tax_amount ,0)* (((isnull(Product_sampling,0)+isnull(Product_scheme,0))/isnull(purchase_factor,0) )+(ISNULL(Purchase_qty, transfer_quantity)))   +((ISNULL(Gross_Unit_Price, 0) - ISNULL(Product_Discount_amount, 0)) * ISNULL(Purchase_qty, transfer_quantity)))  FROM tblProductionInventory  WHERE        dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(ShopID) + "'  AND dbo.tblProductionInventory.Batch_No = '" + Conversions.ToString(BatchNo) + "'  AND  tblproductioninventory.Batch_Type = 'Purchase' ") : ("select sum(isnull(sale_tax_amount ,0)* ISNULL(Purchase_qty, transfer_quantity)   +((ISNULL(Gross_Unit_Price, 0) - ISNULL(Product_Discount_amount, 0)) * ISNULL(Purchase_qty, transfer_quantity)))  FROM tblProductionInventory  WHERE        dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(ShopID) + "'  AND dbo.tblProductionInventory.Batch_No = '" + Conversions.ToString(BatchNo) + "'  AND  tblproductioninventory.Batch_Type = 'Purchase' "));
			result = Conversions.ToDouble(SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataTable RetrieveRecord(int ShopID, double BatchNo, bool blnMatrix = false)
	{
		try
		{
			string text = ((!(blnMatrix | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: true) == 0))) ? " case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end " : " dbo.tblDefProducts.Product_number ");
			string text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("SELECT     dbo.tblProductionInventory.transaction_date, dbo.tblProductionInventory.Product_Item_ID, dbo.tblDefProducts.product_id,                        " + text, " AS Product,  "), "                      dbo.tblDefProducts.item_name AS [Product Name], "), Interaction.IIf(!blnMatrix, "dbo.tblDefSizes.field_name", "dbo.tblDefSizes.field_code")), " AS [Size], dbo.tblDefCombinitions.field_name AS Color, "), "                      isNULL(dbo.tblProductionInventory.Purchase_Unit, 'Pcs') AS Unit, dbo.tblProductionInventory.price AS [R Price],  "), "                      isNULL(dbo.tblProductionInventory.Purchase_factor, 1) AS [Qty/Unit],  "), "                      dbo.tblProductionInventory.price * isNULL(dbo.tblProductionInventory.Purchase_factor, 1) AS [RP Unit],  "), "                      dbo.tblProductionInventory.Gross_Unit_Price  AS Rate, "), "                      ((dbo.tblProductionInventory.price * isNULL(dbo.tblProductionInventory.Purchase_factor, 1)) - ((tblProductionInventory.product_Unit_Price * ISNULL(tblProductionInventory.Purchase_factor, 1))) ) as Margin ,"), "                      ((dbo.tblProductionInventory.price * isNULL(dbo.tblProductionInventory.Purchase_factor, 1)) - ((tblProductionInventory.product_Unit_Price * ISNULL(tblProductionInventory.Purchase_factor, 1))) )/ case when isnull(dbo.tblProductionInventory.price,0) = 0 then 1 else (dbo.tblProductionInventory.price * isNULL(dbo.tblProductionInventory.Purchase_factor, 1)) end * 100 as [Margin%],  "), "                      dbo.tblProductionInventory.Product_distcount AS [Disc%],  "), "                      dbo.tblProductionInventory.Product_Discount_amount   AS [Disc Amt], "), "                      dbo.tblProductionInventory.Product_Discount_amount * isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) as [Total Disc Amt],  "), "                      dbo.tblProductionInventory.Sale_Tax AS [ST%],  "), "                      dbo.tblProductionInventory.Sale_Tax_Amount   AS [ST Amt],  "));
			text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? (text2 + "                      dbo.tblProductionInventory.Sale_Tax_Amount * ((isNull(dbo.tblProductionInventory.Product_Sampling, 0) + isNULL(dbo.tblProductionInventory.Product_scheme, 0))/ (isNULL(dbo.tblProductionInventory.Purchase_factor, 1)) + isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity)) as [Total ST Amt], ") : (text2 + "                      dbo.tblProductionInventory.Sale_Tax_Amount * isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) as [Total ST Amt], "));
			text2 += "                      (dbo.tblProductionInventory.Gross_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [N Rate],                        IsNULL(Total_Expanse_PerUnit, 0 ) as [Other Cost] ,                        ( (dbo.tblProductionInventory.Gross_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) + IsNULL(Total_Expanse_PerUnit, 0 ) ) as [Net Cost PU],  1 AS [Order Qty],                        0 AS [Received Qty], 1 AS [Balance Qty], isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) AS [Pack Qty],  ";
			text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? (text2 + "                      dbo.tblProductionInventory.Sale_Tax_Amount * ((isNull(dbo.tblProductionInventory.Product_Sampling, 0) + isNULL(dbo.tblProductionInventory.Product_scheme, 0))/ (isNULL(dbo.tblProductionInventory.Purchase_factor, 1)) + isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity)) + (isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) * (isNULL(dbo.tblProductionInventory.Gross_Unit_Price, 0) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0)))  AS [Total Amt] ") : (text2 + "                      dbo.tblProductionInventory.Sale_Tax_Amount * (isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity)) + (isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) * (isNULL(dbo.tblProductionInventory.Gross_Unit_Price, 0) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0)))  AS [Total Amt] "));
			text2 = text2 + "                     , dbo.tblProductionInventory.Product_Sampling AS Sampling, dbo.tblProductionInventory.Product_scheme AS Scheme,                        dbo.tblProductionInventory.Product_Sampling + dbo.tblProductionInventory.Product_scheme AS FOC,                        (isNull(dbo.tblProductionInventory.Product_Sampling, 0) + isNULL(dbo.tblProductionInventory.Product_scheme, 0))                        / (isNULL(dbo.tblProductionInventory.Purchase_factor, 1)) + isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) AS [Total Qty],                        tblProductionInventory.Product_Unit_Price  AS [Cost Price],                        dbo.tblProductionInventory.transfer_quantity AS [Unit Qty], dbo.tblProductionInventory.product_batch_no AS [Product Batch No],  convert(datetime, left(tblProductionInventory.expiry_date,11)) AS [Expiry Date], 'Batch Detail' AS [Batch Detail],'RFID Detail' AS [RFID Detail],isnull(dbo.tblDefproducts.RFIDProduct,0) AS [isRFIDProduct], dbo.tblProductionInventory.comments AS Comments, 'Delete' AS [Delete],                        dbo.tblProductionInventory.product_ref_no AS [FOC Qty], dbo.tblDefProducts.Cost_Type AS [Product Cost Type],                        ISNULL(dbo.tblProductionInventory.Tax_At_Retail_Price, 0) AS [Tax At Retail Price], dbo.tblProductionInventory.pro_Weight AS [Count]  FROM         dbo.tblDefSizes INNER JOIN                       dbo.tblDefProducts INNER JOIN                       dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN                       dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id ON                        dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN                       dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id  WHERE             (dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(ShopID) + "') AND (dbo.tblProductionInventory.Batch_No = '" + Conversions.ToString(BatchNo) + "') AND                        tblproductioninventory.Batch_Type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' ORDER By tblProductionInventory.production_inventory_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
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

	public static void proPurchasePrint(SupplierInvoice objSI, int intShowPrice, string POS_code)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string[] array = new string[16];
		double[] array2 = new double[16];
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string text7 = "";
		string right = "";
		checked
		{
			try
			{
				string commandText = "select Count(*) from dbo.sysobjects where id = object_id(N'[dbo].[tblTempPurchase]') and OBJECTPROPERTY(id, N'IsUserTable') = 1";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				long RecrodAffected;
				if (num != 1)
				{
					commandText = " CREATE TABLE [dbo].[tblTempPurchase] ( [GRN_Number] [nvarchar] (50)   NULL , [GRN_date] [datetime] NULL , [PO_date] [datetime] NULL , [Supplier_Name] [nvarchar] (50)   NULL , [Supplier_Code] [nvarchar] (50)   NULL , [Supplier_NTN] [nvarchar] (50)   NULL , [Supplier_address] [nvarchar] (250)   NULL , [Contact_Person] [nvarchar] (100)   NULL , [Contact_No] [nvarchar] (100)   NULL , [Article_Code] [nvarchar] (250)   NULL , [Article_BP] [numeric](18, 4) NULL , [Color_Name] [nvarchar] (50)   NULL , [s1_Name] [nvarchar] (50)   NULL , [S1] [numeric](18, 4) NULL , [S2_Name] [nvarchar] (50)   NULL , [S2] [numeric](18, 4) NULL , [S3_Name] [nvarchar] (50)   NULL , [S3] [numeric](18, 4) NULL , [S4_Name] [nvarchar] (50)   NULL , [S4] [numeric](18, 4) NULL , [S5_Name] [nvarchar] (50)   NULL , [S5] [numeric](18, 4) NULL , [S6_Name] [nvarchar] (50)   NULL , [S6] [numeric](18, 4) NULL , [S7_Name] [nvarchar] (50)   NULL , [S7] [numeric](18, 4) NULL , [S8_Name] [nvarchar] (50)   NULL , [S8] [numeric](18, 4) NULL , [S9_Name] [nvarchar] (50)   NULL , [S9] [numeric](18, 4) NULL , [S10_Name] [nvarchar] (50)   NULL , [S10] [numeric](18, 4) NULL , [S11_Name] [nvarchar] (50)   NULL , [S11] [numeric](18, 4) NULL , [S12_Name] [nvarchar] (50)   NULL , [S12] [numeric](18, 4) NULL , [S13_Name] [nvarchar] (50)   NULL , [S13] [numeric](18, 4) NULL , [S14_Name] [nvarchar] (50)   NULL , [S14] [numeric](18, 4) NULL , [S15_Name] [nvarchar] (50)   NULL , [S15] [numeric](18, 4) NULL , [QtyTotal] [numeric](18, 4) NULL , [Supplier_Article] [nvarchar] (50)   NULL , [Product_Retail_Price] [numeric](10, 2) NULL , [IsShowPrice] [bit] NULL , [po_ref_no] [nvarchar] (50)   NULL , [Pos_Code] [nvarchar] (50)   NULL , [po_no] [nvarchar] (50)   NULL ,[GRN_Comment] [nvarchar] (250)   NULL , [GRN_Batch] [nvarchar] (50)  NULL, [Product_Discount] [numeric](10, 4) NULL , [Product_Sales_Tax] [numeric](10, 4) NULL,  [Pack_qty] [numeric](10,4) NULL,  [Gross_unit_price] [numeric](10,4) NULL,  [Due_date] [DateTime] NULL,  [LoadingExp] [numeric](10,4) NULL,  [FreightExp] [numeric](10,4) NULL,  [OtherExp] [numeric](10,4) NULL,  [sales_tax] [numeric](10,4) NULL  ) ON [PRIMARY]";
					string commandText2 = commandText;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				commandText = "SELECT     field_name, field_code, phone1, mobile, address, Contact_Person, Supplier_NTN,Supplier_city  FROM         tblDefSuppliers WHERE     (supplier_id = " + Conversions.ToString(objSI.supplier_id) + "     )";
				DataTable dataTable = new DataTable();
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				sqlDataAdapter = null;
				if (dataTable.Rows.Count != 0)
				{
					text = dataTable.Rows[0]["field_code"].ToString();
					text2 = dataTable.Rows[0]["field_name"].ToString();
					text6 = dataTable.Rows[0]["phone1"].ToString() + " - " + dataTable.Rows[0]["mobile"].ToString();
					text3 = dataTable.Rows[0]["address"].ToString();
					text4 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Supplier_NTN"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Supplier_NTN"])));
					text5 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Contact_Person"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Contact_Person"])));
					text7 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Supplier_city"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Supplier_city"])));
				}
				int num2 = 0;
				int num3;
				int num4;
				do
				{
					array[num2] = "Null";
					array2[num2] = 0.0;
					num2++;
					num3 = num2;
					num4 = 14;
				}
				while (num3 <= num4);
				commandText = " SELECT DISTINCT tblDefSizes.field_Code, tblDefSizes.field_Name  FROM         tblDefSizes INNER JOIN                   tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID   WHERE      (tblProductionInventory.shop_id = '" + Conversions.ToString(objSI.shop_id) + "') AND (tblProductionInventory.Batch_No = '" + Conversions.ToString(objSI.batch_no) + "') AND (tblProductionInventory.Batch_Type = '" + objSI.batch_type + "') ORDER BY tblDefSizes.field_Code";
				DataTable dataTable2 = new DataTable();
				sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable2);
				sqlDataAdapter = null;
				if (dataTable2.Rows.Count != 0)
				{
					if (dataTable2.Rows.Count > 15)
					{
						Interaction.MsgBox("Invalid Sizes Count  ! Sizes count should be less than 15", MsgBoxStyle.Information);
						return;
					}
					int num5 = dataTable2.Rows.Count - 1;
					num2 = 0;
					while (true)
					{
						int num6 = num2;
						num4 = num5;
						if (num6 > num4)
						{
							break;
						}
						array[num2] = Conversions.ToString(dataTable2.Rows[num2][0]);
						num2++;
					}
				}
				commandText = "truncate table tblTempPurchase";
				string commandText3 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				bool flag = false;
				flag = global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString().Trim()
					.Length > 0 && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString());
				global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery").ToString();
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     tblSupplierInvoice.invoice_no, tblProductionInventory.transaction_date, tblDefProducts.Product_number AS Product,                   '[ ' + tblDefProducts.Product_number + ' ] ' + tblDefProducts.item_name AS product_name, tblDefSizes.field_Code AS size_code, tblDefCombinitions.field_name AS comb_name,                   tblProductionInventory.transfer_quantity, ( tblProductionInventory.Gross_Unit_Price -  IsNULL(tblProductionInventory.Product_Discount_amount, 0)    + IsNULL(tblProductionInventory.Sale_Tax_Amount, 0) ) AS Gross_Unit_Price,                   IsNULL(tblDefProductPrice.product_price,0) AS ProductPrice, IsNULL(tblPurchaseOrders.po_ref_no,0) As po_ref_no, IsNULL(tblPurchaseOrders.po_no,0) As po_no, isnull(tblPurchaseOrders.po_date,getdate()) as po_date,                   IsNULL(tblDefProducts.Other_Code,0) as Other_Code,IsNULL(tblProductionInventory.Product_Discount_amount, 0) as Discount, IsNULL(tblProductionInventory.Sale_Tax_Amount, 0) as SalesTax,tblproductioninventory.Purchase_qty,tblproductioninventory.Gross_unit_Price as [Unit_Price],tblsupplierinvoice.due_date, IsNULL(tblSupplierInvoice.loadingExp,0) as loadingExp,IsNULL(tblSupplierInvoice.freightExp,0) as freightExp,IsNULL(tblSupplierInvoice.OtherExp,0) as OtherExp,IsNULL(tblSupplierInvoice.sales_tax,0) as sales_tax, tblDefLineItems.IsAssortmentEnabled FROM         tblPurchaseOrders FULL OUTER JOIN                       tblSupplierInvoice ON tblPurchaseOrders.shop_id = tblSupplierInvoice.shop_id ", Interaction.IIf(flag, " AND tblPurchaseOrders.UserType = tblSupplierInvoice.UserType", "")), " AND  "), "                      tblPurchaseOrders.po_id = tblSupplierInvoice.po_id RIGHT OUTER JOIN  "), "                      tblDefSizes INNER JOIN  "), "                      tblDefProducts INNER JOIN  "), "                      tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  "), "                      tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN  "), "                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID LEFT OUTER JOIN  "), "                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN  "), "                      tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id ON tblSupplierInvoice.shop_id = tblProductionInventory.shop_id AND  "), "            tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No INNER JOIN tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id"), "  WHERE      (tblProductionInventory.shop_id = '"), objSI.shop_id), "') AND (tblProductionInventory.Batch_No = '"), objSI.batch_no), "') AND"), "                  (tblDefProductPrice.end_date IS NULL)and tblProductionInventory.batch_Type = 'Purchase' and invoice_no <> 'ClosingInv' "), "  ORDER BY production_inventory_id"));
				sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
				DataTable dataTable3 = new DataTable();
				sqlDataAdapter.Fill(dataTable3);
				sqlDataAdapter = null;
				if (dataTable3.Rows.Count == 0)
				{
					return;
				}
				int length = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")));
				string right2 = Strings.Left(Conversions.ToString(dataTable3.Rows[0]["Product"]), length);
				string right3 = Conversions.ToString(dataTable3.Rows[0]["comb_name"]);
				double num7 = 0.0;
				bool flag2 = false;
				string text8 = "'yyyy/mm/dd'";
				long num8 = 0L;
				long num9 = dataTable3.Rows.Count - 1;
				long num10 = num8;
				double num13 = default(double);
				while (true)
				{
					long num11 = num10;
					long num12 = num9;
					if (num11 > num12)
					{
						break;
					}
					flag2 = false;
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(Conversions.ToString(dataTable3.Rows[(int)num10]["Product"]), length), right2, TextCompare: true) == 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable3.Rows[(int)num10]["comb_name"], right3, TextCompare: true)), dataTable3.Rows[(int)num10]["IsAssortmentEnabled"])))
					{
						right2 = Strings.Left(Conversions.ToString(dataTable3.Rows[(int)num10]["Product"]), length);
						right3 = Conversions.ToString(dataTable3.Rows[(int)num10]["comb_name"]);
						num13 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Gross_Unit_Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Gross_Unit_Price"])));
						num2 = 0;
						int num14;
						do
						{
							if (Strings.Len(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["size_code"])) >= 3)
							{
								right = Conversions.ToString(dataTable3.Rows[(int)num10]["size_code"]);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(array[num2]), right, TextCompare: true) == 0)
							{
								array2[num2] = Conversions.ToDouble(dataTable3.Rows[(int)num10]["Purchase_qty"]);
								break;
							}
							num2++;
							num14 = num2;
							num4 = 14;
						}
						while (num14 <= num4);
						num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Purchase_qty"]));
					}
					else
					{
						if (Conversions.ToBoolean(dataTable3.Rows[(int)num10]["IsAssortmentEnabled"]))
						{
							right2 = Strings.Left(Conversions.ToString(dataTable3.Rows[(int)(num10 - 1)]["Product"]), length);
							right3 = Conversions.ToString(dataTable3.Rows[(int)(num10 - 1)]["comb_name"]);
						}
						else
						{
							right2 = Strings.Left(Conversions.ToString(dataTable3.Rows[(int)num10]["Product"]), length);
							right3 = Conversions.ToString(dataTable3.Rows[(int)num10]["comb_name"]);
							num13 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Gross_Unit_Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Gross_Unit_Price"])));
							num2 = 0;
							int num15;
							do
							{
								if (Strings.Len(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["size_code"])) >= 3)
								{
									right = Conversions.ToString(dataTable3.Rows[(int)num10]["size_code"]);
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(array[num2]), right, TextCompare: true) == 0)
								{
									array2[num2] = Conversions.ToDouble(dataTable3.Rows[(int)num10]["Purchase_qty"]);
									break;
								}
								num2++;
								num15 = num2;
								num4 = 14;
							}
							while (num15 <= num4);
							num7 = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Purchase_qty"]));
						}
						commandText = ((!Conversions.ToBoolean(dataTable3.Rows[(int)num10]["IsAssortmentEnabled"])) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblTempPurchase              (grn_Number, PO_date, grn_date,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Article_Code,              Color_Name,  Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,             S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,Pos_code,Po_No,GRN_Comment,GRN_Batch, Product_Discount, Product_Sales_Tax,Pack_qty,Gross_unit_price,due_date,LoadingExp,FreightExp,OtherExp,sales_tax) VALUES     ('", dataTable3.Rows[(int)num10]["invoice_no"]), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["po_date"]), "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["transaction_date"]), "yyyy-MM-dd hh:mm:ss tt")), "' "), " ,'"), text.Replace("'", "''")), "' , '"), text2.Replace("'", "''")), "', '"), text4.Replace("'", "''")), "', '"), text5.Replace("'", "''")), "', '"), text3.Replace("'", "''")), "','"), text6.Replace("'", "''")), "'"), " ,N'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["product_name"])), "", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(dataTable3.Rows[(int)num10]["product_name"], null, "Replace", new object[2] { "'", "''" }, null, null, null)))), "','"), right3), "',"), num13), ",'"), array[0]), "',"), array2[0]), ",'"), array[1]), "',"), array2[1]), ",'"), array[2]), "'"), " ,"), array2[2]), ",'"), array[3]), "',"), array2[3]), ","), " '"), array[4]), "',"), array2[4]), ",'"), array[5]), "',"), array2[5]), ",'"), array[6]), "',"), array2[6]), ",'"), array[7]), "',"), array2[7]), ",'"), array[8]), "',"), array2[8]), ","), " '"), array[9]), "',"), array2[9]), ",'"), array[10]), "',"), array2[10]), ",'"), array[11]), "',"), array2[11]), ",'"), array[12]), "',"), array2[12]), ",'"), array[13]), "',"), array2[13]), ","), " '"), array[14]), "',"), array2[14]), ","), num7), " , '"), dataTable3.Rows[(int)num10]["other_code"]), "',"), Interaction.IIf(intShowPrice != 0, RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["ProductPrice"]), "null")), ","), intShowPrice), ", '"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["po_ref_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["po_ref_no"]))), "','"), POS_code), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["po_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["po_no"]))), "','"), objSI.GRN_Comment.Trim().Replace("'", "''")), "',"), objSI.batch_no), ","), dataTable3.Rows[(int)num10]["Discount"]), ", "), dataTable3.Rows[(int)num10]["SalesTax"]), ",'"), dataTable3.Rows[(int)num10]["Purchase_qty"]), "',"), dataTable3.Rows[(int)num10]["unit_price"]), ",'"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["due_date"]), "yyyy-MM-dd hh:mm:ss tt")), "',"), dataTable3.Rows[(int)num10]["LoadingExp"]), ","), dataTable3.Rows[(int)num10]["FreightExp"]), ","), dataTable3.Rows[(int)num10]["OtherExp"]), ","), dataTable3.Rows[(int)num10]["sales_tax"]), " )")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblTempPurchase              (grn_Number, PO_date, grn_date,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Article_Code,              Color_Name,  Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,             S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,Pos_code,Po_No,GRN_Comment,GRN_Batch, Product_Discount, Product_Sales_Tax,Pack_qty,Gross_unit_price,due_date,LoadingExp,FreightExp,OtherExp,sales_tax) VALUES     ('", dataTable3.Rows[(int)(num10 - 1)]["invoice_no"]), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_date"]), "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["transaction_date"]), "yyyy-MM-dd hh:mm:ss tt")), "' "), " ,'"), text.Replace("'", "''")), "' , '"), text2.Replace("'", "''")), "', '"), text4.Replace("'", "''")), "', '"), text5.Replace("'", "''")), "', '"), text3.Replace("'", "''")), "','"), text6.Replace("'", "''")), "'"), " ,N'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["product_name"])), "", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(dataTable3.Rows[(int)(num10 - 1)]["product_name"], null, "Replace", new object[2] { "'", "''" }, null, null, null)))), "','"), right3), "',"), num13), ",'"), array[0]), "',"), array2[0]), ",'"), array[1]), "',"), array2[1]), ",'"), array[2]), "'"), " ,"), array2[2]), ",'"), array[3]), "',"), array2[3]), ","), " '"), array[4]), "',"), array2[4]), ",'"), array[5]), "',"), array2[5]), ",'"), array[6]), "',"), array2[6]), ",'"), array[7]), "',"), array2[7]), ",'"), array[8]), "',"), array2[8]), ","), " '"), array[9]), "',"), array2[9]), ",'"), array[10]), "',"), array2[10]), ",'"), array[11]), "',"), array2[11]), ",'"), array[12]), "',"), array2[12]), ",'"), array[13]), "',"), array2[13]), ","), " '"), array[14]), "',"), array2[14]), ","), num7), " , '"), dataTable3.Rows[(int)(num10 - 1)]["other_code"]), "',"), Interaction.IIf(intShowPrice != 0, RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["ProductPrice"]), "null")), ","), intShowPrice), ", '"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_ref_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_ref_no"]))), "','"), POS_code), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_no"]))), "','"), objSI.GRN_Comment.Trim().Replace("'", "''")), "',"), objSI.batch_no), ","), dataTable3.Rows[(int)(num10 - 1)]["Discount"]), ", "), dataTable3.Rows[(int)(num10 - 1)]["SalesTax"]), ",'"), dataTable3.Rows[(int)(num10 - 1)]["Purchase_qty"]), "',"), dataTable3.Rows[(int)(num10 - 1)]["unit_price"]), ",'"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["due_date"]), "yyyy-MM-dd hh:mm:ss tt")), "',"), dataTable3.Rows[(int)(num10 - 1)]["LoadingExp"]), ","), dataTable3.Rows[(int)(num10 - 1)]["FreightExp"]), ","), dataTable3.Rows[(int)(num10 - 1)]["OtherExp"]), ","), dataTable3.Rows[(int)(num10 - 1)]["sales_tax"]), " )")));
						string commandText4 = commandText;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
						right2 = Strings.Left(Conversions.ToString(dataTable3.Rows[(int)num10]["Product"]), length);
						right3 = Conversions.ToString(dataTable3.Rows[(int)num10]["comb_name"]);
						num13 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Gross_Unit_Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Gross_Unit_Price"])));
						num7 = 0.0;
						num2 = 0;
						int num16;
						do
						{
							array2[num2] = 0.0;
							num2++;
							num16 = num2;
							num4 = 14;
						}
						while (num16 <= num4);
						num2 = 0;
						int num17;
						do
						{
							if (Strings.Len(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["size_code"])) >= 3)
							{
								right = Conversions.ToString(dataTable3.Rows[(int)num10]["size_code"]);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(array[num2]), right, TextCompare: true) == 0)
							{
								array2[num2] = Conversions.ToDouble(dataTable3.Rows[(int)num10]["Purchase_qty"]);
								break;
							}
							num2++;
							num17 = num2;
							num4 = 14;
						}
						while (num17 <= num4);
						num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Purchase_qty"]));
					}
					num10++;
				}
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(!flag2, dataTable3.Rows[(int)(num10 - 1)]["IsAssortmentEnabled"])))
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblTempPurchase              (grn_Number, PO_date, grn_date,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Article_Code,              Color_Name,  Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,             S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,Pos_code,Po_No,GRN_Comment,GRN_Batch, Product_Discount, Product_Sales_Tax,Pack_qty,Gross_unit_price,due_date,LoadingExp,FreightExp,OtherExp,sales_tax) VALUES     ('", dataTable3.Rows[(int)(num10 - 1)]["invoice_no"]), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_date"]), "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["transaction_date"]), "yyyy-MM-dd hh:mm:ss tt")), "' "), " ,'"), text.Replace("'", "''")), "' , '"), text2.Replace("'", "''")), "', '"), text4.Replace("'", "''")), "', '"), text5.Replace("'", "''")), "', '"), text3.Replace("'", "''")), "','"), text6.Replace("'", "''")), "'"), " ,N'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["product_name"])), "", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(dataTable3.Rows[(int)(num10 - 1)]["product_name"], null, "Replace", new object[2] { "'", "''" }, null, null, null)))), "','"), right3), "',"), num13), ",'"), array[0]), "',"), array2[0]), ",'"), array[1]), "',"), array2[1]), ",'"), array[2]), "'"), " ,"), array2[2]), ",'"), array[3]), "',"), array2[3]), ","), " '"), array[4]), "',"), array2[4]), ",'"), array[5]), "',"), array2[5]), ",'"), array[6]), "',"), array2[6]), ",'"), array[7]), "',"), array2[7]), ",'"), array[8]), "',"), array2[8]), ","), " '"), array[9]), "',"), array2[9]), ",'"), array[10]), "',"), array2[10]), ",'"), array[11]), "',"), array2[11]), ",'"), array[12]), "',"), array2[12]), ",'"), array[13]), "',"), array2[13]), ","), " '"), array[14]), "',"), array2[14]), ","), num7), " , '"), dataTable3.Rows[(int)(num10 - 1)]["other_code"]), "',"), Interaction.IIf(intShowPrice != 0, RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["ProductPrice"]), "null")), ","), intShowPrice), ", '"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_ref_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_ref_no"]))), "','"), POS_code), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_no"]))), "','"), objSI.GRN_Comment.Trim().Replace("'", "''")), "',"), objSI.batch_no), ","), dataTable3.Rows[(int)(num10 - 1)]["Discount"]), ", "), dataTable3.Rows[(int)(num10 - 1)]["SalesTax"]), ", '"), dataTable3.Rows[(int)(num10 - 1)]["Purchase_qty"]), "', "), dataTable3.Rows[(int)(num10 - 1)]["Unit_price"]), ",'"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["due_date"]), "yyyy-MM-dd hh:mm:ss tt")), "',"), dataTable3.Rows[(int)(num10 - 1)]["LoadingExp"]), ","), dataTable3.Rows[(int)(num10 - 1)]["FreightExp"]), ","), dataTable3.Rows[(int)(num10 - 1)]["OtherExp"]), ","), dataTable3.Rows[(int)(num10 - 1)]["sales_tax"]), ")"));
					string commandText5 = commandText;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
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
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public static void GenerateGRNBarcode(SupplierInvoice mobjModel, int MaxProCode, bool IsBarCodeWithSizeAndColor, double ShopBaseCurrency = 1.0, string ShopCurrency = "Rs")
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
				text = (global::Utility.Utility.gblnMultiCurrencyON ? ((!IsBarCodeWithSizeAndColor) ? (" SELECT     (SELECT     config_value      FROM          tblRCMSConfiguration                   WHERE      (config_no = 116)) AS Company,   tblDefProducts.Product_number AS Prod_code,                   tblDefSizes.field_Name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " AS product_price , tblDefCombinitions.field_Name AS Combination,                   tblProductionInventory.transfer_quantity, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,                   ISNULL(tblDefDefects.field_name, '') AS Atbs3,      (SELECT     config_value         FROM          tblRCMSConfiguration            WHERE      (config_no = 70)) AS Atbs4,tblDefAgeGroups.field_name as Agegroup,                   tbldefproducts.Other_code As Vendor_Code , isnull (tblProductionInventory.product_batch_no, '')  as [Atbs6],isnull(tblproductioninventory.batch_no,0) as [Batch No] ,tblproductioninventory.transaction_date as [GRN Date],tblProductioninventory.expiry_date as [GRN_Exp_Date],PT.Engl_Us  as [Purchase_type]                    FROM         tblDefProductPrice INNER JOIN         tblDefProducts INNER JOIN       tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN                   tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID  LEFT OUTER JOIN                   tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN                   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN    tblDefLineItems on   tblDefLineItems.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                   tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id                   Where (tblDefProductPrice.end_date Is Null) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) And (tblProductionInventory.Batch_No In(" + Conversions.ToString(mobjModel.batch_no) + ")) AND (tblProductionInventory.shop_id in ( " + Conversions.ToString(mobjModel.shop_id) + ")) ") : (" SELECT     (SELECT     config_value      FROM          tblRCMSConfiguration                   WHERE      (config_no = 116)) AS Company,   case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS Prod_code,                   tblDefSizes.field_Name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " AS product_price , tblDefCombinitions.field_Name AS Combination,                   tblProductionInventory.transfer_quantity, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,                   ISNULL(tblDefDefects.field_name, '') AS Atbs3,      (SELECT     config_value         FROM          tblRCMSConfiguration            WHERE      (config_no = 70)) AS Atbs4,tblDefAgeGroups.field_name as Agegroup,                   tbldefproducts.Other_code As Vendor_Code , isnull (tblProductionInventory.product_batch_no, '')  as [Atbs6],isnull(tblproductioninventory.batch_no,0) as [Batch No] ,tblproductioninventory.transaction_date as [GRN Date],tblproductioninventory.expiry_date as [GRN_Exp_Date],PT.Engl_Us  as [Purchase_type]                     FROM         tblDefProductPrice INNER JOIN         tblDefProducts INNER JOIN       tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN                   tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID  LEFT OUTER JOIN                   tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN                   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN    tblDefLineItems on   tblDefLineItems.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                   tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id                   Where (tblDefProductPrice.end_date Is Null) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) And (tblProductionInventory.Batch_No In(" + Conversions.ToString(mobjModel.batch_no) + ")) AND (tblProductionInventory.shop_id in ( " + Conversions.ToString(mobjModel.shop_id) + ")) ")) : ((!IsBarCodeWithSizeAndColor) ? (" SELECT     (SELECT     config_value      FROM          tblRCMSConfiguration                   WHERE      (config_no = 116)) AS Company,tblDefProducts.Product_number  AS Prod_code,                   tblDefSizes.field_Name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price, tblDefCombinitions.field_Name AS Combination,                   tblProductionInventory.transfer_quantity, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,                   ISNULL(tblDefDefects.field_name, '') AS Atbs3,      (SELECT     config_value         FROM          tblRCMSConfiguration            WHERE      (config_no = 70)) AS Atbs4,tblDefAgeGroups.field_name as Agegroup,                   tbldefproducts.Other_code As Vendor_Code , isnull (tblProductionInventory.product_batch_no, '')  as [Atbs6],isnull(tblproductioninventory.batch_no,0) as [Batch No] ,tblproductioninventory.transaction_date as [GRN Date],tblproductioninventory.expiry_date as [GRN_exp_Date],PT.Engl_Us  as [Purchase_type]                    FROM         tblDefProductPrice INNER JOIN         tblDefProducts INNER JOIN       tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN                   tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID  LEFT OUTER JOIN                   tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN                   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN    tblDefLineItems on   tblDefLineItems.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                   tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id                   Where (tblDefProductPrice.end_date Is Null) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) And (tblProductionInventory.Batch_No In(" + Conversions.ToString(mobjModel.batch_no) + ")) AND (tblProductionInventory.shop_id in ( " + Conversions.ToString(mobjModel.shop_id) + ")) ") : (" SELECT     (SELECT     config_value      FROM          tblRCMSConfiguration                   WHERE      (config_no = 116)) AS Company,   case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS Prod_code,                   tblDefSizes.field_Name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price, tblDefCombinitions.field_Name AS Combination,                   tblProductionInventory.transfer_quantity, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,                   ISNULL(tblDefDefects.field_name, '') AS Atbs3,      (SELECT     config_value         FROM          tblRCMSConfiguration            WHERE      (config_no = 70)) AS Atbs4,tblDefAgeGroups.field_name as Agegroup,                   tbldefproducts.Other_code As Vendor_Code , isnull (tblProductionInventory.product_batch_no, '')  as [Atbs6] ,isnull(tblproductioninventory.batch_no,0) as [Batch No]  ,tblproductioninventory.transaction_date as [GRN Date],tblproductioninventory.expiry_date as [GRN_Exp_Date],PT.Engl_Us  as [Purchase_type]                    FROM         tblDefProductPrice INNER JOIN         tblDefProducts INNER JOIN       tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                   tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                   tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN                   tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID  LEFT OUTER JOIN                   tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN                   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN    tblDefLineItems on   tblDefLineItems.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                   tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id                   Where (tblDefProductPrice.end_date Is Null) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) And (tblProductionInventory.Batch_No In(" + Conversions.ToString(mobjModel.batch_no) + ")) AND (tblProductionInventory.shop_id in ( " + Conversions.ToString(mobjModel.shop_id) + ")) ")));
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
					int num5 = Conversions.ToInteger(dataTable.Rows[num2]["transfer_quantity"]);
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
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["GRN_Exp_Date"].ToString(), "", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price,prod_atbs1,prod_atbs2,prod_atbs3,prod_atbs4,prod_atbs5,prod_atbs6,batch_no,supplier_id,ShopCurrency,Vendor_Code,GRN_NO , GRN_DATE ,GRN_Exp_Date,Purchase_type) VALUES ('" + dataTable.Rows[num2]["Company"].ToString().Replace("'", "''"), "', '"), dataTable.Rows[num2]["Prod_code"]), "', '"), dataTable.Rows[num2]["item_name"].ToString().Replace("'", "''")), "', '"), dataTable.Rows[num2]["Size"].ToString().Replace("'", "''")), "', '"), dataTable.Rows[num2]["Combination"].ToString().Replace("'", "''")), "', "), dataTable.Rows[num2]["product_price"]), ",'"), dataTable.Rows[num2]["Atbs1"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs2"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs3"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs4"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Agegroup"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs6"].ToString().Replace("'", "''")), "','"), mobjModel.batch_no), "','"), mobjModel.supplier_id), "', '"), ShopCurrency), "','"), dataTable.Rows[num2]["Vendor_Code"].ToString().Replace("'", "''")), "',"), dataTable.Rows[num2]["Batch No"]), " , '"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["GRN Date"]), "yyyy-MM-dd hh:mm:ss tt")), "','"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["GRN_Exp_Date"].ToString(), "", TextCompare: true) == 0, string.Empty, DateTime.Parse(Conversions.ToString(dataTable.Rows[num2]["GRN_Exp_Date"])).ToString("yyyy-MM-dd"))), "','"), dataTable.Rows[num2]["Purchase_type"].ToString().Replace("'", "''")), "')")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price,prod_atbs1,prod_atbs2,prod_atbs3,prod_atbs4,prod_atbs5,prod_atbs6,batch_no,supplier_id,ShopCurrency,Vendor_Code,GRN_NO , GRN_DATE ,GRN_Exp_Date,Purchase_type) VALUES ('" + dataTable.Rows[num2]["Company"].ToString().Replace("'", "''"), "', '"), dataTable.Rows[num2]["Prod_code"]), "', '"), dataTable.Rows[num2]["item_name"].ToString().Replace("'", "''")), "', '"), dataTable.Rows[num2]["Size"].ToString().Replace("'", "''")), "', '"), dataTable.Rows[num2]["Combination"].ToString().Replace("'", "''")), "', "), dataTable.Rows[num2]["product_price"]), ",'"), dataTable.Rows[num2]["Atbs1"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs2"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs3"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs4"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Agegroup"].ToString().Replace("'", "''")), "','"), dataTable.Rows[num2]["Atbs6"].ToString().Replace("'", "''")), "','"), mobjModel.batch_no), "','"), mobjModel.supplier_id), "', '"), ShopCurrency), "','"), dataTable.Rows[num2]["Vendor_Code"].ToString().Replace("'", "''")), "',"), dataTable.Rows[num2]["Batch No"]), " , '"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["GRN Date"]), "yyyy-MM-dd hh:mm:ss tt")), "','"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["GRN_Exp_Date"].ToString(), "", TextCompare: true) == 0, string.Empty, Strings.Format(dataTable.Rows[num2]["GRN_Exp_Date"].ToString(), "yyyy-MM-dd"))), "','"), dataTable.Rows[num2]["Purchase_type"].ToString().Replace("'", "''")), "')")));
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

	public DataTable GetPO()
	{
		try
		{
			string selectCommandText = ((!EnablePOApproval) ? (DatalogEntery ? ("select  convert(varchar, po_id) +' '+ UserType as poid, po_id, convert(varchar(10), po_no) as po_no, Convert(varchar(11), po_date, 106) AS po_date, supplier_id, shop_id, UserType as [User Type]  from tblPurchaseOrders Where status = 1 and po_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "'") : ("select  po_id  as poid, po_id, convert(varchar(10), po_no) as po_no, Convert(varchar(11), po_date, 106) AS po_date, supplier_id, shop_id, '' as [User Type]  from tblPurchaseOrders Where status = 1 and po_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "'")) : (DatalogEntery ? ("select  convert(varchar, po_id) +' '+ UserType as poid, po_id, convert(varchar(10), po_no) as po_no, Convert(varchar(11), po_date, 106) AS po_date, supplier_id, shop_id, UserType as [User Type]  from tblPurchaseOrders Where status = 1 and po_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' and Po_Status = 'Approved'") : ("select  po_id  as poid, po_id, convert(varchar(10), po_no) as po_no, Convert(varchar(11), po_date, 106) AS po_date, supplier_id, shop_id, '' as [User Type]  from tblPurchaseOrders Where status = 1 and po_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' and Po_Status = 'Approved'")));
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

	public void Update_Retail_Price(SupplierInvoice objSI, int Product_Item_Id, double Retail_Price, SqlTransaction Trans)
	{
		try
		{
			string strSql;
			long RecrodAffected;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "True".ToUpper(), TextCompare: true) == 0)
			{
				strSql = "Select Item_id from tblDefProductPriceShopBased where item_id=" + Conversions.ToString(Product_Item_Id) + " and shop_id = " + Conversions.ToString(objSI.shop_id);
				DataRow dataRow = new DALReports().ReturnDataRow(strSql, Trans);
				if (dataRow != null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: true))
					{
						strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("update tblDefProductPriceShopBased set price=" + Conversions.ToString(Retail_Price) + " where item_id=" + Conversions.ToString(Product_Item_Id) + " and shop_id = " + Conversions.ToString(objSI.shop_id)) : ("update tblDefProductPriceShopBased set price=" + Conversions.ToString(Retail_Price * objSI.ExchangeRate) + "  where item_id=" + Conversions.ToString(Product_Item_Id) + " and shop_id = " + Conversions.ToString(objSI.shop_id)));
						string commandText = strSql;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText, null, ref RecrodAffected);
						objSI.ActivityLog.SQLType = "UPDATE";
						objSI.ActivityLog.TableName = "tblDefProductPriceShopBased";
						objSI.ActivityLog.SQL = strSql;
						objSI.ActivityLog.ShopID = objSI.shop_id;
						UtilityDAL.BuildSQLLog(objSI.ActivityLog, Trans);
					}
				}
				else
				{
					strSql = "INSERT INTO tblDefProductPriceShopBased(Shop_id,Item_Id,Price,Last_Updated)  values(" + Conversions.ToString(objSI.shop_id) + "," + Conversions.ToString(Product_Item_Id) + "," + Conversions.ToString(Retail_Price) + ",GetDate())";
					strSql += "  Select Ident_Current('tblDefProductPriceShopBased')";
					int num = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(Trans, CommandType.Text, strSql, null))));
					objSI.ActivityLog.SQLType = "Insert";
					objSI.ActivityLog.TableName = "tblDefProductPriceShopBased";
					objSI.ActivityLog.SQL = strSql;
					objSI.ActivityLog.ShopID = objSI.shop_id;
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, Trans);
				}
			}
			strSql = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("update tblDefProductPrice set product_price=" + Conversions.ToString(Retail_Price) + ",syncdate=getdate() where product_item_id=" + Conversions.ToString(Product_Item_Id) + " and end_date is NULL") : ("update tblDefProductPrice set product_price=" + Conversions.ToString(Retail_Price * objSI.ExchangeRate) + ",syncdate=getdate() where product_item_id=" + Conversions.ToString(Product_Item_Id) + " and end_date is NULL"));
			string commandText2 = strSql;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			objSI.ActivityLog.SQLType = "UPDATE";
			objSI.ActivityLog.TableName = "tblDefProductPrice";
			objSI.ActivityLog.SQL = strSql;
			objSI.ActivityLog.ShopID = 0;
			if (global::Utility.Utility.IsNonReplicatedShop(objSI.shop_id))
			{
				UtilityDAL.BuildSQLLog(objSI.ActivityLog, Trans);
			}
			else
			{
				UtilityDAL.BuildSQLLogOnly(objSI.ActivityLog, Trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetGRNHistory(string strcondition = "", string condition = "")
	{
		try
		{
			string empty = string.Empty;
			empty = "SELECT     dbo.tblSupplierInvoiceHistory.id, dbo.tblSupplierInvoiceHistory.invoice_id,  dbo.tblSupplierInvoiceHistory.invoice_no,dbo.tblSupplierInvoiceHistory.invoice_date ,A.Qty,dbo.tblSupplierInvoiceHistory.invoice_amount,dbo.tblSupplierInvoiceHistory.bill_no,dbo.tblSupplierInvoiceHistory.bill_date, dbo.tblSupplierInvoiceHistory.batch_no,dbo.tblSupplierInvoiceHistory.po_id,dbo.tblDefSuppliers.field_name,    dbo.tblSupplierInvoiceHistory.due_date,  dbo.tblSupplierInvoiceHistory.payment_mode, dbo.tblSupplierInvoiceHistory.GRN_Comment,   dbo.tblSupplierInvoiceHistory.LoadingExp, dbo.tblSupplierInvoiceHistory.FreightExp,  dbo.tblSupplierInvoiceHistory.OtherExp, dbo.tblSupplierInvoiceHistory.adjustment_amount, dbo.tblSupplierInvoiceHistory.sales_tax,   dbo.tblSupplierInvoiceHistory.supplier_id,dbo.tblSupplierInvoiceHistory.Action ,dbo.tblSupplierInvoiceHistory.Action_date,dbo.tblSupplierInvoiceHistory.shop_id , tblPurchaseOrders.po_no as [PO] , tblDefShops.shop_name as [Shop Name] FROM         dbo.tblSupplierInvoiceHistory INNER JOIN   dbo.tblDefSuppliers ON dbo.tblSupplierInvoiceHistory.supplier_id = dbo.tblDefSuppliers.supplier_id INNER JOIN tblDefShops ON tblSupplierInvoiceHistory.shop_id = tblDefShops.shop_id  LEFT OUTER JOIN  tblPurchaseOrders ON  tblSupplierInvoiceHistory.shop_id = tblPurchaseOrders.shop_id AND tblSupplierInvoiceHistory.po_id = tblPurchaseOrders.po_id Left OUTER JOIN (SELECT     id,shop_id, Batch_No, SUM(transfer_quantity) AS Qty  From tblProductionInventoryHistory where batch_Type  = 'Purchase'       GROUP BY id,shop_id, Batch_No) A ON A.shop_id = tblSupplierInvoiceHistory.shop_id AND A.Batch_No = tblSupplierInvoiceHistory.batch_no AND A.id = tblSupplierInvoiceHistory.id  ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strcondition, string.Empty, TextCompare: true) != 0)
			{
				empty = empty + strcondition + "order By dbo.tblSupplierInvoiceHistory.Action_date desc";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetGRNDetailHistory(string strcondition = "", string condition = "", string CallingFrom = "GRN")
	{
		try
		{
			string empty = string.Empty;
			empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: true) != 0) ? "SELECT     TOP (100) PERCENT dbo.tblProductionInventoryHistory.id, dbo.tblProductionInventoryHistory.transaction_date, dbo.tblProductionInventoryHistory.Product_Item_ID, dbo.tblDefProducts.product_id,  case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else dbo.tblDefProducts.Product_number end AS Product, " : "SELECT     TOP (100) PERCENT dbo.tblProductionInventoryHistory.id, dbo.tblProductionInventoryHistory.transaction_date, dbo.tblProductionInventoryHistory.Product_Item_ID, dbo.tblDefProducts.product_id, dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code AS Product, ");
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty + "dbo.tblDefProducts.item_name AS [Product Name], ", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CallingFrom, "GRN", TextCompare: true) == 0, "dbo.tblDefSizes.field_name", "dbo.tblDefSizes.field_code")), " AS Size, dbo.tblDefCombinitions.field_name AS Color, "), "ISNULL(dbo.tblProductionInventoryHistory.Purchase_Unit, 'Pcs') AS Unit, dbo.tblProductionInventoryHistory.price AS [R Price], "), "ISNULL(dbo.tblProductionInventoryHistory.Purchase_factor, 1) AS [Qty/Unit], "), "dbo.tblProductionInventoryHistory.price * ISNULL(dbo.tblProductionInventoryHistory.Purchase_factor, 1) AS [RP Unit], "), "dbo.tblProductionInventoryHistory.Gross_Unit_Price AS Rate, dbo.tblProductionInventoryHistory.Product_distcount AS [Disc%], "), "dbo.tblProductionInventoryHistory.Product_Discount_amount AS [Disc Amt], dbo.tblProductionInventoryHistory.Sale_Tax AS [ST%], "), "dbo.tblProductionInventoryHistory.Sale_Tax_Amount AS [ST Amt], "), "dbo.tblProductionInventoryHistory.Gross_Unit_Price-ISNULL(dbo.tblProductionInventoryHistory.Product_Discount_amount, 0) "), "+ ISNULL(dbo.tblProductionInventoryHistory.Sale_Tax_Amount, 0) AS [N Rate], ISNULL(dbo.tblProductionInventoryHistory.Total_Expanse_PerUnit, 0) "), "AS [Other Cost], dbo.tblProductionInventoryHistory.Gross_Unit_Price - ISNULL(dbo.tblProductionInventoryHistory.Product_Discount_amount, 0) "), "+ ISNULL(dbo.tblProductionInventoryHistory.Sale_Tax_Amount, 0) + ISNULL(dbo.tblProductionInventoryHistory.Total_Expanse_PerUnit, 0) "), "AS [Net Cost PU], 1 AS [Order Qty], 0 AS [Received Qty], 1 AS [Balance Qty], ISNULL(dbo.tblProductionInventoryHistory.Purchase_qty, "), "dbo.tblProductionInventoryHistory.transfer_quantity) AS [Pack Qty], ISNULL(dbo.tblProductionInventoryHistory.Purchase_qty, "), "dbo.tblProductionInventoryHistory.transfer_quantity) * (ISNULL(dbo.tblProductionInventoryHistory.Gross_Unit_Price, 0) "), "- ISNULL(dbo.tblProductionInventoryHistory.Product_Discount_amount, 0) + ISNULL(dbo.tblProductionInventoryHistory.Sale_Tax_Amount, 0)) "), "AS [Total Amt], dbo.tblProductionInventoryHistory.Product_Sampling AS Sampling, dbo.tblProductionInventoryHistory.Product_scheme AS Scheme, "), "dbo.tblProductionInventoryHistory.Product_Sampling + dbo.tblProductionInventoryHistory.Product_scheme AS FOC, "), "(ISNULL(dbo.tblProductionInventoryHistory.Product_Sampling, 0) + ISNULL(dbo.tblProductionInventoryHistory.Product_scheme, 0)) "), "/ ISNULL(dbo.tblProductionInventoryHistory.Purchase_factor, 1) + ISNULL(dbo.tblProductionInventoryHistory.Purchase_qty, "), "dbo.tblProductionInventoryHistory.transfer_quantity) AS [Total Qty], dbo.tblProductionInventoryHistory.Product_Unit_Price AS [Cost Price], "), "dbo.tblProductionInventoryHistory.transfer_quantity AS [Unit Qty], dbo.tblProductionInventoryHistory.product_batch_no AS [Product Batch No], "), "CONVERT(varchar(10), dbo.tblProductionInventoryHistory.expiry_date, 103) AS [Expiry Date], "), "dbo.tblProductionInventoryHistory.comments AS Comments, 'Delete' AS [Delete], dbo.tblProductionInventoryHistory.product_ref_no AS [FOC Qty], "), "dbo.tblDefProducts.Cost_Type AS [Product Cost Type], ISNULL(dbo.tblProductionInventoryHistory.Tax_At_Retail_Price, 0) AS [Tax At Retail Price], "), "dbo.tblProductionInventoryHistory.pro_Weight AS Count "), "FROM         dbo.tblDefSizes INNER JOIN "), "dbo.tblDefProducts INNER JOIN "), "dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN "), "dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id ON  "), "dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN "), "dbo.tblProductionInventoryHistory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventoryHistory.Product_Item_ID "), " inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strcondition, string.Empty, TextCompare: true) != 0)
			{
				empty = empty + strcondition + " ORDER BY dbo.tblProductionInventoryHistory.id ";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public string GetVoucherCode(int Shop_id, string batch_no, string strcondition = "", string condition = "")
	{
		try
		{
			string empty = string.Empty;
			empty = "select voucher_code1,voucher_code2 from tblsupplierinvoice where Shop_id = " + Conversions.ToString(Shop_id) + " and batch_no='" + batch_no + "'";
			if (strcondition.Trim().Length > 0)
			{
				empty += strcondition;
			}
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			string empty2 = string.Empty;
			if (dataRow == null)
			{
				return null;
			}
			return "'" + dataRow[0].ToString() + "','" + dataRow[1].ToString() + "'";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetVoucherDetail(string strVoucherCodes, string strcondition = "", string condition = "")
	{
		try
		{
			string empty = string.Empty;
			empty = "select v.voucher_date as [Voucher Date], v.voucher_code as [Voucher Code] ,sum(debit_amount) as [Debit Amount],sum(credit_amount) as [Credit Amount] from tblglvoucher v inner join tblglvoucherdetail vd on v.voucher_id = vd.voucher_id  where v.voucher_code in (" + strVoucherCodes + ") group by v.voucher_date,v.voucher_code";
			SqlDataAdapter instance = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			object obj = new DataTable();
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(obj) };
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance, null, "Fill", array, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				obj = RuntimeHelpers.GetObjectValue(array[0]);
			}
			return (DataTable)obj;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidPo(int Po_id, int Shop_id, int supplier_id, string userType)
	{
		try
		{
			string strSql = "SELECT     isnull(sum(tblProductionInventory.Purchase_qty),0) as Qty FROM         tblSupplierInvoice INNER JOIN  tblProductionInventory ON tblSupplierInvoice.shop_id = tblProductionInventory.shop_id AND  tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No  WHERE     (tblSupplierInvoice.po_id = " + Conversions.ToString(Po_id) + " and tblSupplierInvoice.Shop_ID = " + Conversions.ToString(Shop_id) + " and UserType = '" + userType + "' and supplier_id= " + Conversions.ToString(supplier_id) + ")";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			strSql = "SELECT     isnull(sum(tblPurchaseOrderDetail.po_qty),0) as Qty FROM         tblPurchaseOrders INNER JOIN  tblPurchaseOrderDetail ON tblPurchaseOrders.po_id = tblPurchaseOrderDetail.po_id AND tblPurchaseOrders.shop_id = tblPurchaseOrderDetail.shop_id  WHERE     (     tblPurchaseOrders.supplier_id=" + Conversions.ToString(supplier_id) + " and tblPurchaseOrders.shop_id=" + Conversions.ToString(Shop_id) + " and tblPurchaseOrders.UserType = '" + userType + "' and tblPurchaseOrders.po_id=" + Conversions.ToString(Po_id) + ")";
			DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["Qty"], dataRow2["Qty"], TextCompare: true))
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

	public string GetLastGRNandExpiryDate(string Operation, int ProductItemId, int ShopId = 0)
	{
		try
		{
			string text2;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Operation, "GRNDate", TextCompare: true) == 0)
			{
				string text = "select Max(S.Invoice_Date) as GRNDate from tblsupplierinvoice S inner join tblProductionInventory P on S.Batch_no = P.Batch_no And S.Shop_id = P.SHop_id WHere P.Batch_type = 'Purchase' AND P.Product_Item_Id = " + Conversions.ToString(ProductItemId) + " And  isnull(S.isAssembly,0) = 0 ";
				if (ShopId > 0)
				{
					text = text + " And S.Shop_Id = " + Conversions.ToString(ShopId) + "  ";
				}
				text2 = SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null).ToString();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) != 0)
				{
					text2 = Strings.Format(Conversions.ToDate(text2), "dd-MMM-yyyy");
				}
			}
			else
			{
				string text = "select Max(P.Expiry_Date) as ExpiryDate from tblsupplierinvoice S inner join tblProductionInventory P on S.Batch_no = P.Batch_no And S.Shop_id = P.SHop_id WHere P.Batch_type = 'Purchase' AND P.Product_Item_Id = " + Conversions.ToString(ProductItemId) + " AND  isnull(S.isAssembly,0) = 0 ";
				if (ShopId > 0)
				{
					text = text + " And S.Shop_Id = " + Conversions.ToString(ShopId) + "  ";
				}
				text2 = SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null).ToString();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) != 0)
				{
					text2 = Strings.Format(Conversions.ToDate(text2), "dd-MMM-yyyy");
				}
			}
			return text2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funNewGLEntry(SupplierInvoice objSI, SqlTransaction trans)
	{
		try
		{
			objIntegration = new IntegrationDAL();
			if (Conversion.Val(objSI.invoice_amount) == 0.0)
			{
				return true;
			}
			objIntegration.strVType = "PV";
			objIntegration.ShopId = objSI.shop_id;
			objIntegration.VoucherDate = objSI.invoice_date;
			objIntegration.DueDate = objSI.due_date;
			objIntegration.Comments = "Purchase from Vendor";
			objIntegration.Mode = "Save";
			objIntegration.DetailMode = "Save";
			if (!objIntegration.funSaveVoucherMaster(trans))
			{
				return false;
			}
			m_Voucher_Code1 = objIntegration.Voucher_Code;
			if (!funDetailInsertion(objSI, trans))
			{
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: true) == 0)
			{
				int num = Conversions.ToInteger(objIntegration.funGetShopConfigValue("gl_acc_cash_in_hand"));
				if (num <= 0)
				{
					Interaction.MsgBox("GL Shop Cash in Hand Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				int num2 = objIntegration.funGetSupplierID(trans, objSI.supplier_id);
				if (num2 <= 0)
				{
					Interaction.MsgBox("GL Supplier Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				objIntegration.strVType = "CPV";
				objIntegration.VoucherDate = objSI.invoice_date;
				objIntegration.DueDate = objSI.due_date;
				objIntegration.Mode = "Save";
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = "Paid to Vendor, Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				else
				{
					objIntegration.Comments = "Paid to Vendor";
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
				}
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
				}
				objIntegration.master_dtlCode = num;
				if (!objIntegration.funSaveVoucherMaster(trans))
				{
					return false;
				}
				m_Voucher_Code2 = objIntegration.Voucher_Code;
				objIntegration.dtlCode = Conversions.ToString(num);
				objIntegration.dr_Amount = 0.0;
				objIntegration.cr_Amount = objSI.total_amount;
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = "Paid to Vendor, Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				else
				{
					objIntegration.Comments = "Paid to Vendor";
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
				}
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
				}
				objIntegration.Mode = "Save";
				if (!objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
				objIntegration.dtlCode = Conversions.ToString(num2);
				objIntegration.dr_Amount = objSI.total_amount;
				objIntegration.cr_Amount = 0.0;
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = "Paid to Vendor, Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				else
				{
					objIntegration.Comments = "Paid to Vendor";
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
				}
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
				}
				objIntegration.Mode = "Save";
				if (!objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			ActivityLog activityLog = new ActivityLog();
			if (global::Utility.Utility.gblnDataLogEntry)
			{
				string mode = objIntegration.Mode;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Save", TextCompare: true) == 0)
				{
					objIntegration.strCompleteVoucher = objIntegration.strVoucherMaster + objIntegration.strEachVoucherDetail;
					activityLog.TableName = "tblGlVoucher";
					activityLog.SQL = objIntegration.strCompleteVoucher;
					activityLog.ShopID = objSI.shop_id;
					activityLog.SQLType = "INSERT";
					UtilityDAL.BuildSQLLog(activityLog, trans);
					objIntegration.strVoucherMaster = "";
					objIntegration.strEachVoucherDetail = "";
					objIntegration.strCompleteVoucher = "";
				}
			}
			if (!objIntegration.Update_SuppInv(m_Voucher_Code1, m_Voucher_Code2, objSI.shop_id, trans, objSI.invoice_id))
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

	private bool funUpdateGLEntry(SupplierInvoice objSI, SqlTransaction trans, string strPreviousMode = "")
	{
		checked
		{
			try
			{
				objIntegration = new IntegrationDAL();
				proSetVoucherIDs(trans, objSI.invoice_id, objSI.shop_id);
				if (m_Voucher_Code1.Length == 0)
				{
					return true;
				}
				if (!ValidateFYear(trans, Conversions.ToString(m_Voucher_id1), Conversions.ToString(m_Voucher_id2), objSI.shop_id, m_Voucher_Code1, m_Voucher_Code2))
				{
					return false;
				}
				objIntegration.voucher_id = (int)m_Voucher_id1;
				objIntegration.Voucher_Code = m_Voucher_Code1;
				objIntegration.strVType = "PV";
				objIntegration.ShopId = objSI.shop_id;
				objIntegration.GLShopCode = objIntegration.funGetShopConfigValue("gl_shop_code");
				objIntegration.VoucherDate = objSI.invoice_date;
				objIntegration.DueDate = objSI.due_date;
				objIntegration.Comments = "Purchase from Vendor";
				objIntegration.Mode = "Update";
				objIntegration.DetailMode = "Update";
				if (!objIntegration.funSaveVoucherMaster(trans))
				{
					return false;
				}
				if (objIntegration.GL_LocID == 0 && !objIntegration.proSetGLVariables(trans))
				{
					return false;
				}
				string text = "Delete from tblGLVoucherDetail Where shop_id=" + Conversions.ToString(objSI.shop_id) + " and voucher_id in (select voucher_Id from tblglvoucher where voucher_code = '" + m_Voucher_Code1 + "' AND location_id = " + Conversions.ToString(objIntegration.GL_LocID) + ")";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				objSI.ActivityLog.SQL = text;
				objSI.ActivityLog.SQLType = "DELETE";
				objSI.ActivityLog.ShopID = objSI.shop_id;
				objSI.ActivityLog.TableName = "tblGLVoucherDetail";
				objSI.ActivityLog.Source = FormName;
				UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPreviousMode, "Cash", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Credit.ToString(), TextCompare: true) == 0) ? true : false)
				{
					text = "Delete From tblGlVoucher Where shop_id=" + Conversions.ToString(objSI.shop_id) + " and  voucher_code = '" + m_Voucher_Code2 + "' AND location_id = " + Conversions.ToString(objIntegration.GL_LocID);
					string commandText2 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					objSI.ActivityLog.SQL = text;
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.TableName = "tblGlVoucher";
					objSI.ActivityLog.ShopID = objSI.shop_id;
					objSI.ActivityLog.Source = FormName;
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
					text = "Delete from tblGLVoucherDetail Where shop_id=" + Conversions.ToString(objSI.shop_id) + "  and voucher_id in (select voucher_Id from tblglvoucher where voucher_code = '" + m_Voucher_Code2 + "' AND location_id = " + Conversions.ToString(objIntegration.GL_LocID) + ")";
					string commandText3 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					m_Voucher_id2 = 0L;
					objSI.ActivityLog.SQL = text;
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.ShopID = objSI.shop_id;
					objSI.ActivityLog.TableName = "tblGLVoucherDetail";
					objSI.ActivityLog.Source = FormName;
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				}
				if (!funDetailInsertion(objSI, trans, m_Voucher_Code1))
				{
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSI.payment_mode, global::Utility.Utility.EnumSaleTransactionType.Cash.ToString(), TextCompare: true) == 0)
				{
					int num = Conversions.ToInteger(objIntegration.funGetShopConfigValue("gl_acc_cash_in_hand"));
					int num2 = objIntegration.funGetSupplierID(trans, objSI.supplier_id);
					objIntegration.strVType = "CPV";
					objIntegration.VoucherDate = objSI.invoice_date;
					objIntegration.DueDate = objSI.due_date;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPreviousMode, "Credit", TextCompare: true) == 0)
					{
						objIntegration.Mode = "Save";
					}
					else
					{
						objIntegration.Mode = "Update";
						objIntegration.voucher_id = (int)m_Voucher_id2;
						objIntegration.Voucher_Code = m_Voucher_Code2;
					}
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = "Paid to Vendor, Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					else
					{
						objIntegration.Comments = "Paid to Vendor";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					objIntegration.master_dtlCode = num;
					bool flag = objIntegration.funSaveVoucherMaster(trans);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objIntegration.Mode, "Save", TextCompare: true) == 0)
					{
						objSI.ActivityLog.SQL = objIntegration.strVoucherMaster.ToString();
						objSI.ActivityLog.SQLType = "INSERT";
						objSI.ActivityLog.ShopID = objSI.shop_id;
						objSI.ActivityLog.TableName = "tblGLVoucher";
						UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
					}
					if (!flag)
					{
						return false;
					}
					m_Voucher_id2 = objIntegration.voucher_id;
					m_Voucher_Code2 = objIntegration.Voucher_Code;
					objIntegration.dtlCode = Conversions.ToString(num);
					objIntegration.dr_Amount = 0.0;
					objIntegration.cr_Amount = objSI.total_amount;
					objIntegration.Mode = "Save";
					text = "Delete from tblGLVoucherDetail Where shop_id=" + Conversions.ToString(objSI.shop_id) + " and voucher_id in (select voucher_Id from tblglvoucher where voucher_code = '" + m_Voucher_Code2 + "' AND location_id = " + Conversions.ToString(objIntegration.GL_LocID) + ")";
					string commandText4 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
					objSI.ActivityLog.SQL = text;
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.ShopID = objSI.shop_id;
					objSI.ActivityLog.TableName = "tblGLVoucherDetail";
					objSI.ActivityLog.Source = FormName;
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
					objIntegration.Voucher_Code = m_Voucher_Code2;
					if (!objIntegration.funSaveVoucherDetail(trans, m_Voucher_Code2))
					{
						return false;
					}
					objIntegration.dtlCode = Conversions.ToString(num2);
					objIntegration.dr_Amount = objSI.total_amount;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Mode = "Save";
					if (!objIntegration.funSaveVoucherDetail(trans, m_Voucher_Code2))
					{
						return false;
					}
				}
				if (!objIntegration.Update_SuppInv(m_Voucher_Code1, m_Voucher_Code2, objSI.shop_id, trans, objSI.invoice_id))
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
	}

	private void proSetVoucherIDs(SqlTransaction trans, int invoice_id, int shop_id)
	{
		SqlCommand sqlCommand = new SqlCommand();
		try
		{
			string commandText = "Select isnull(voucher_Code1,'') as voucher_Code1 , isnull(voucher_Code2,'') as voucher_Code2 from tblSupplierInvoice where invoice_id=" + Conversions.ToString(invoice_id) + " and shop_id=" + Conversions.ToString(shop_id) + "";
			DataTable dataTable = new DataTable();
			sqlCommand.CommandText = commandText;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count != 0)
			{
				m_Voucher_Code1 = Conversions.ToString(dataTable.Rows[0]["voucher_Code1"]);
				m_Voucher_Code2 = Conversions.ToString(dataTable.Rows[0]["voucher_Code2"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool IsVoucherExists(SqlTransaction trans, int invoice_id, int shop_id)
	{
		SqlCommand sqlCommand = new SqlCommand();
		try
		{
			string commandText = "Select isnull(voucher_Code1,'') as voucher_Code1 , isnull(voucher_Code2,'') as voucher_Code2 from tblSupplierInvoice where invoice_id=" + Conversions.ToString(invoice_id) + " and shop_id=" + Conversions.ToString(shop_id) + "";
			DataTable dataTable = new DataTable();
			sqlCommand.CommandText = commandText;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count != 0)
			{
				m_Voucher_Code1 = Conversions.ToString(dataTable.Rows[0]["voucher_Code1"]);
				m_Voucher_Code2 = Conversions.ToString(dataTable.Rows[0]["voucher_Code2"]);
			}
			if ((m_Voucher_Code1.ToString().Length == 0 && m_Voucher_Code2.ToString().Length == 0) ? true : false)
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

	private bool funDetailInsertion(SupplierInvoice objSI, SqlTransaction trans, string VCode = "")
	{
		int num = 0;
		string text = string.Empty;
		double num2 = 0.0;
		double num3 = 0.0;
		checked
		{
			try
			{
				int num4 = objIntegration.funGetSupplierID(trans, objSI.supplier_id);
				int num5 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_deducted"));
				int num6 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_loading_expense"));
				int num7 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_freight_expense"));
				int num8 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_other_expense"));
				int num9 = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account")));
				if (num4 <= 0)
				{
					Interaction.MsgBox("GL Supplier Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				objIntegration.dtlCode = Conversions.ToString(num4);
				objIntegration.dr_Amount = 0.0;
				objIntegration.cr_Amount = objSI.total_amount;
				objIntegration.Comments = "GRN Entry";
				if (objSI.GRN_Comment.Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
				}
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
				}
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
				}
				objIntegration.Mode = "Save";
				num3 += objIntegration.cr_Amount;
				if (!objIntegration.funSaveVoucherDetail(trans, VCode))
				{
					return false;
				}
				double num11;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "False", TextCompare: true) == 0)
				{
					if (num9 <= 0)
					{
						Interaction.MsgBox("GL Stock Value Account is invalid", MsgBoxStyle.Information);
						return false;
					}
					double num10 = objIntegration.funGetStockValue(trans, objSI.batch_no) + Conversion.Val(objSI.adjustment_amount);
					objIntegration.dtlCode = Conversions.ToString(num9);
					objIntegration.dr_Amount = objSI.total_amount - Conversion.Val(objSI.sales_tax);
					num11 = objIntegration.funGetSalesTax(trans, objSI.batch_no) + Conversion.Val(objSI.sales_tax);
					if (objSI.FreightExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.FreightExp;
					}
					if (objSI.LoadingExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.LoadingExp;
					}
					if (objSI.OtherExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.OtherExp;
					}
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "GRN Entry";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					if (!objIntegration.funSaveVoucherDetail(trans, VCode))
					{
						return false;
					}
				}
				else
				{
					int num12 = 0;
					int num13 = 0;
					num = 0;
					foreach (ProductionInventory item in objSI.lstProInventory)
					{
						num12 = GetLineItem(trans, item.Product_Item_ID);
						if (Conversion.Val(LItemMapping(trans, num12)) <= 0.0)
						{
							Interaction.MsgBox("Line Item '" + GetLItemName(trans, num12) + "' is not mapped", MsgBoxStyle.Information);
							return false;
						}
						text = text + "," + Conversions.ToString(num12);
					}
					text = Strings.Right(text, Strings.Len(text) - 1);
					string[] array = Strings.Split(text, ",", -1, CompareMethod.Text);
					ArrayList arrayList = new ArrayList();
					int num14 = array.Length - 1;
					int num15 = 0;
					while (true)
					{
						int num16 = num15;
						int num17 = num14;
						if (num16 > num17)
						{
							break;
						}
						if (!arrayList.Contains(array[num15].Trim()))
						{
							arrayList.Add(array[num15].Trim());
						}
						num15++;
					}
					string[] array2 = new string[arrayList.Count - 1 + 1];
					arrayList.CopyTo(array2);
					int num18 = array2.Length - 1;
					num15 = 0;
					while (true)
					{
						int num19 = num15;
						int num17 = num18;
						if (num19 > num17)
						{
							break;
						}
						num13 = Conversions.ToInteger(array2[num15]);
						double num20 = 0.0;
						foreach (ProductionInventory item2 in objSI.lstProInventory)
						{
							num12 = GetLineItem(trans, item2.Product_Item_ID);
							if (num12 == num13)
							{
								if (item2.quantity_perunit == 0.0)
								{
									item2.quantity_perunit = 1.0;
								}
								num20 += item2.Total_Amount;
							}
							objIntegration.dtlCode = Conversions.ToString(Conversion.Val(LItemMapping(trans, num13)));
							objIntegration.dr_Amount = num20;
							objIntegration.cr_Amount = 0.0;
							objIntegration.Comments = "GRN Entry";
							if (objSI.bill_no.Trim().Length > 0)
							{
								objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
							}
							if (objSI.batch_no.ToString().Trim().Length > 0)
							{
								objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
							}
							if (objSI.invoice_no.ToString().Trim().Length > 0)
							{
								objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
							}
							if (objSI.GRN_Comment.Trim().Length > 0)
							{
								objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
							}
							objIntegration.Mode = "Save";
						}
						if (num15 == 0)
						{
							objIntegration.dr_Amount = num20 + objSI.adjustment_amount;
						}
						else
						{
							objIntegration.dr_Amount = num20;
						}
						num2 += objIntegration.dr_Amount;
						if (!objIntegration.funSaveVoucherDetail(trans, VCode))
						{
							return false;
						}
						num15++;
					}
				}
				num11 = Conversion.Val(objSI.sales_tax);
				if (num11 > 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num5);
					objIntegration.dr_Amount = num11;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Sale Tax against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num2 += objIntegration.dr_Amount;
					if (!objIntegration.funSaveVoucherDetail(trans, VCode))
					{
						return false;
					}
				}
				if (objSI.LoadingExp != 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num6);
					objIntegration.dr_Amount = objSI.LoadingExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Loading Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num2 += objIntegration.dr_Amount;
					if (!objIntegration.funSaveVoucherDetail(trans, VCode))
					{
						return false;
					}
				}
				if (objSI.FreightExp != 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num7);
					objIntegration.dr_Amount = objSI.FreightExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Freight Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num2 += objIntegration.dr_Amount;
					if (!objIntegration.funSaveVoucherDetail(trans, VCode))
					{
						return false;
					}
				}
				if (objSI.OtherExp != 0.0)
				{
					objIntegration.dtlCode = Conversions.ToString(num8);
					objIntegration.dr_Amount = objSI.OtherExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Other Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num2 += objIntegration.dr_Amount;
					if (!objIntegration.funSaveVoucherDetail(trans, VCode))
					{
						return false;
					}
				}
				num2 = ((!(Conversion.Val(objSI.sales_tax) > 0.0)) ? objSI.total_amount : (objSI.total_amount - Conversion.Val(objSI.sales_tax) + objSI.FreightExp + objSI.LoadingExp + objSI.OtherExp));
				if ((objSI.total_amount == num3 && num2 != num3) ? true : false)
				{
					num2 = objSI.total_amount;
				}
				if (Math.Round(num2, 1) != Math.Round(num3, 1))
				{
					bool flag = false;
					throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason, Please try again");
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
	}

	private bool funDetailUpdation(SupplierInvoice objSI, SqlTransaction trans)
	{
		string text = "";
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		string text2 = string.Empty;
		checked
		{
			try
			{
				int num = objIntegration.funGetSupplierID(trans, objSI.supplier_id);
				int num2 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_deducted"));
				int num3 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_loading_expense"));
				int num4 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_freight_expense"));
				int num5 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_other_expense"));
				int num6 = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account"));
				objIntegration.dtlCode = Conversions.ToString(num);
				objIntegration.dr_Amount = 0.0;
				objIntegration.cr_Amount = objSI.total_amount;
				objIntegration.Comments = "GRN Entry";
				if (objSI.bill_no.Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
				}
				if (objSI.batch_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
				}
				if (objSI.invoice_no.ToString().Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
				}
				if (objSI.GRN_Comment.Trim().Length > 0)
				{
					objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
				}
				objIntegration.Mode = "Update";
				if (!objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
				double num8;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "False", TextCompare: true) == 0)
				{
					double num7 = objIntegration.funGetStockValue(trans, objSI.batch_no) + objSI.adjustment_amount;
					objIntegration.dtlCode = Conversions.ToString(num6);
					objIntegration.dr_Amount = objSI.total_amount;
					num8 = Conversion.Val(objSI.sales_tax);
					if (num8 > 0.0)
					{
						objIntegration.dr_Amount -= num8;
					}
					if (objSI.FreightExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.FreightExp;
					}
					if (objSI.LoadingExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.LoadingExp;
					}
					if (objSI.OtherExp != 0.0)
					{
						objIntegration.dr_Amount -= objSI.OtherExp;
					}
					objIntegration.cr_Amount = 0.0;
					objIntegration.Mode = "Update";
					objIntegration.Comments = "GRN Entry";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					if (!objIntegration.funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					foreach (ProductionInventory item in objSI.lstProInventory)
					{
						int lineItem = GetLineItem(trans, item.Product_Item_ID);
						if (Conversion.Val(LItemMapping(trans, lineItem)) <= 0.0)
						{
							Interaction.MsgBox("Line Item '" + GetLItemName(trans, lineItem) + "' is not mapped", MsgBoxStyle.Information);
							return false;
						}
						text2 = text2 + "," + Conversions.ToString(lineItem);
					}
					text2 = Strings.Right(text2, Strings.Len(text2) - 1);
					string[] array = Strings.Split(text2, ",", -1, CompareMethod.Text);
					ArrayList arrayList = new ArrayList();
					int num9 = array.Length - 1;
					int num10 = 0;
					while (true)
					{
						int num11 = num10;
						int num12 = num9;
						if (num11 > num12)
						{
							break;
						}
						if (!arrayList.Contains(array[num10].Trim()))
						{
							arrayList.Add(array[num10].Trim());
						}
						num10++;
					}
					string[] array2 = new string[arrayList.Count - 1 + 1];
					arrayList.CopyTo(array2);
					int num13 = array2.Length - 1;
					num10 = 0;
					string commandText;
					while (true)
					{
						int num14 = num10;
						int num12 = num13;
						if (num14 > num12)
						{
							break;
						}
						int num15 = Conversions.ToInteger(array2[num10]);
						double num16 = 0.0;
						foreach (ProductionInventory item2 in objSI.lstProInventory)
						{
							int lineItem = GetLineItem(trans, item2.Product_Item_ID);
							if (item2.quantity_perunit == 0.0)
							{
								item2.quantity_perunit = 1.0;
							}
							if (lineItem == num15)
							{
								num16 += item2.Total_Amount;
							}
						}
						objIntegration.dtlCode = Conversions.ToString(Conversion.Val(LItemMapping(trans, num15)));
						if (num10 == 0)
						{
							objIntegration.dr_Amount = num16 + objSI.adjustment_amount;
						}
						else
						{
							objIntegration.dr_Amount = num16;
						}
						objIntegration.cr_Amount = 0.0;
						objIntegration.Comments = "GRN Entry";
						if (objSI.bill_no.Trim().Length > 0)
						{
							objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
						}
						if (objSI.batch_no.ToString().Trim().Length > 0)
						{
							objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
						}
						if (objSI.invoice_no.ToString().Trim().Length > 0)
						{
							objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
						}
						if (objSI.GRN_Comment.Trim().Length > 0)
						{
							objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
						}
						objIntegration.Mode = "Save";
						dataTable = new DataTable();
						commandText = "select * from TblGlVoucherDetail  where  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + objIntegration.dtlCode + "";
						sqlCommand.CommandText = commandText;
						sqlCommand.Connection = trans.Connection;
						sqlCommand.Transaction = trans;
						SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
						sqlDataAdapter.Fill(dataTable);
						if (dataTable.Rows.Count == 0)
						{
							objIntegration.Mode = "Save";
						}
						else
						{
							objIntegration.Mode = "Update";
						}
						if (!objIntegration.funSaveVoucherDetail(trans))
						{
							return false;
						}
						text = text + "," + objIntegration.dtlCode;
						num10++;
					}
					text = Strings.Right(text, Strings.Len(text) - 1);
					text = text + "," + Conversions.ToString(num4) + "," + Conversions.ToString(num3) + "," + Conversions.ToString(num5) + "," + Conversions.ToString(num2) + "," + Conversions.ToString(num6) + "," + Conversions.ToString(num);
					commandText = "Delete from tblGLVoucherDetail Where  shop_id=" + Conversions.ToString(objSI.shop_id) + " and  voucher_id = " + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id not in (" + text + ")";
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					objSI.ActivityLog.TableName = "tblGLVoucherDetail";
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.ShopID = objSI.shop_id;
					objSI.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				}
				num8 = objSI.sales_tax;
				if (num8 > 0.0)
				{
					dataTable = new DataTable();
					string commandText = "select * from TblGlVoucherDetail  where  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_deducted") + "";
					sqlCommand.CommandText = commandText;
					sqlCommand.Connection = trans.Connection;
					sqlCommand.Transaction = trans;
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
					sqlDataAdapter.Fill(dataTable);
					if (dataTable.Rows.Count == 0)
					{
						objIntegration.Mode = "Save";
					}
					else
					{
						objIntegration.Mode = "Update";
					}
					objIntegration.dtlCode = Conversions.ToString(num2);
					objIntegration.dr_Amount = num8;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Sale Tax against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					if (!objIntegration.funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					string commandText = "Delete from TblGlVoucherDetail  where  shop_id=" + Conversions.ToString(objSI.shop_id) + " and  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + Conversions.ToString(num2) + "";
					string commandText3 = commandText;
					long RecrodAffected = 0L;
					bool flag = SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					objSI.ActivityLog.SQL = commandText;
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.ShopID = objSI.shop_id;
					objSI.ActivityLog.TableName = "TblGlVoucherDetail";
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				}
				if (objSI.LoadingExp != 0.0)
				{
					dataTable = new DataTable();
					string commandText = "select * from TblGlVoucherDetail  where  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + global::Utility.Utility.GetSystemConfigurationValue("gl_acc_loading_expense") + "";
					sqlCommand.CommandText = commandText;
					sqlCommand.Connection = trans.Connection;
					sqlCommand.Transaction = trans;
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
					sqlDataAdapter.Fill(dataTable);
					if (dataTable.Rows.Count == 0)
					{
						objIntegration.Mode = "Save";
					}
					else
					{
						objIntegration.Mode = "Update";
					}
					objIntegration.dtlCode = Conversions.ToString(num3);
					objIntegration.dr_Amount = objSI.LoadingExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Loading Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					if (!objIntegration.funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					string commandText = "Delete from TblGlVoucherDetail  where  shop_id=" + Conversions.ToString(objSI.shop_id) + " and  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + Conversions.ToString(num3) + "";
					string commandText4 = commandText;
					long RecrodAffected = 0L;
					bool flag = SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
					objSI.ActivityLog.SQL = commandText;
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.ShopID = objSI.shop_id;
					objSI.ActivityLog.TableName = "TblGlVoucherDetail";
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				}
				if (objSI.FreightExp != 0.0)
				{
					dataTable = new DataTable();
					string commandText = "select * from TblGlVoucherDetail  where  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + global::Utility.Utility.GetSystemConfigurationValue("gl_acc_freight_expense") + "";
					sqlCommand.CommandText = commandText;
					sqlCommand.Connection = trans.Connection;
					sqlCommand.Transaction = trans;
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
					sqlDataAdapter.Fill(dataTable);
					if (dataTable.Rows.Count == 0)
					{
						objIntegration.Mode = "Save";
					}
					else
					{
						objIntegration.Mode = "Update";
					}
					objIntegration.dtlCode = Conversions.ToString(num4);
					objIntegration.dr_Amount = objSI.FreightExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Freight Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					if (!objIntegration.funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					string commandText = "Delete from TblGlVoucherDetail  where  shop_id=" + Conversions.ToString(objSI.shop_id) + " and  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + Conversions.ToString(num4) + "";
					string commandText5 = commandText;
					long RecrodAffected = 0L;
					bool flag = SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected);
					objSI.ActivityLog.SQL = commandText;
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.ShopID = objSI.shop_id;
					objSI.ActivityLog.TableName = "TblGlVoucherDetail";
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
				}
				if (objSI.OtherExp != 0.0)
				{
					dataTable = new DataTable();
					string commandText = "select * from TblGlVoucherDetail  where  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + global::Utility.Utility.GetSystemConfigurationValue("gl_acc_other_expense") + "";
					sqlCommand.CommandText = commandText;
					sqlCommand.Connection = trans.Connection;
					sqlCommand.Transaction = trans;
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
					sqlDataAdapter.Fill(dataTable);
					if (dataTable.Rows.Count == 0)
					{
						objIntegration.Mode = "Save";
					}
					else
					{
						objIntegration.Mode = "Update";
					}
					objIntegration.dtlCode = Conversions.ToString(num5);
					objIntegration.dr_Amount = objSI.OtherExp;
					objIntegration.cr_Amount = 0.0;
					objIntegration.Comments = "Other Expense against GRN";
					if (objSI.bill_no.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Bill No:" + objSI.bill_no.Trim().Replace("'", "''") + "";
					}
					if (objSI.batch_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Batch No:" + objSI.batch_no;
					}
					if (objSI.invoice_no.ToString().Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + ", Invoice No:" + objSI.invoice_no.ToString();
					}
					if (objSI.GRN_Comment.Trim().Length > 0)
					{
						objIntegration.Comments = objIntegration.Comments + "," + objSI.GRN_Comment.Trim().Replace("'", "''");
					}
					if (!objIntegration.funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					string commandText = "Delete from TblGlVoucherDetail  where  shop_id=" + Conversions.ToString(objSI.shop_id) + " and  voucher_id=" + Conversions.ToString(m_Voucher_id1) + " and coa_detail_id =" + Conversions.ToString(num5) + "";
					string commandText6 = commandText;
					long RecrodAffected = 0L;
					bool flag = SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText6, null, ref RecrodAffected);
					objSI.ActivityLog.SQL = commandText;
					objSI.ActivityLog.SQLType = "DELETE";
					objSI.ActivityLog.ShopID = objSI.shop_id;
					objSI.ActivityLog.TableName = "TblGlVoucherDetail";
					UtilityDAL.BuildSQLLog(objSI.ActivityLog, trans);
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
	}

	private bool funDelGLEntry(SqlTransaction trans, int invoice_id, int shop_id)
	{
		try
		{
			objIntegration = new IntegrationDAL();
			proSetVoucherIDs(trans, invoice_id, shop_id);
			if (m_Voucher_Code1.ToString().Trim().Length == 0)
			{
				return true;
			}
			objIntegration.Voucher_Code = m_Voucher_Code1;
			objIntegration.ShopId = shop_id;
			string vID_List = m_Voucher_Code1 + "," + m_Voucher_Code2;
			if (!objIntegration.funDelDetailEntry(trans, vID_List))
			{
				return false;
			}
			if (!objIntegration.funDelMasterEntry(trans, vID_List))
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

	public object GetLineItemCount(string strProducts)
	{
		try
		{
			string selectCommandText = "Select Distinct(line_item_id) AS LineItem from tbldefProducts where product_id in (" + strProducts + ")";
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

	private DateTime GetGRNInvoiceDateTime(SupplierInvoice objSI)
	{
		try
		{
			string commandText = "Select tblSupplierInvoice.invoice_date AS [Invoice Date]  FROM tblSupplierInvoice  WHERE tblSupplierInvoice.invoice_id = " + Conversions.ToString(objSI.invoice_id) + " AND tblSupplierInvoice.shop_id = " + Conversions.ToString(objSI.shop_id);
			return Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsPosting_Exists(int Shop_ID, int Batch_No, [Optional][DefaultParameterValue(false)] bool ForSave, [Optional][DateTimeConstant(0L)] DateTime dtp)
	{
		bool result;
		try
		{
			if (DateTime.Compare(dtp, DateTime.MinValue) != 0)
			{
				DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
				if (!dtp.ToString().Contains(":"))
				{
					dtp = Conversions.ToDate(Conversions.ToString(dtp) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
				}
				else if ((dtp.Hour == 0) & (dtp.Minute == 0))
				{
					dtp = Conversions.ToDate(Conversions.ToString(dtp) + " " + Strings.Format(serverDateTime, "hh:mm:ss tt"));
				}
			}
			int num = 1;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
			{
				string strSql = "Select case when (ownership = 2) then 1 else 0 end as ownership from tbldefshops where shop_id = " + Conversions.ToString(Shop_ID);
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null)
				{
					num = Conversions.ToInteger(dataRow[0].ToString());
				}
			}
			if (!ForSave)
			{
				string strSql2 = "Select distinct invoice_date from tblSupplierInvoice SI Inner join tblProductionInventory PI on  SI.Shop_ID = PI.Shop_ID and SI.Batch_No = PI.Batch_No  Where SI.Shop_ID = " + Conversions.ToString(Shop_ID) + " and SI.Batch_no= " + Conversions.ToString(Batch_No) + " and PI.Batch_Type = 'Purchase' and SI.invoice_no <> 'ClosingInv' ";
				DataRow dataRow2 = new DALReports().ReturnDataRow(strSql2);
				strSql2 = "Select Posting_Date from tblGRNPosting Where Posting_For = " + Conversions.ToString(num) + " and  '" + Strings.Format(Conversions.ToDate(dataRow2[0].ToString()), "yyyy-MM-dd hh:mm:ss tt") + "' < =   Posting_date ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSql2, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				result = dataTable.Rows.Count > 0;
			}
			else
			{
				string strSql2 = "Select Posting_Date from tblGRNPosting Where Posting_For = " + Conversions.ToString(num) + " and '" + Strings.Format(dtp, "yyyy-MM-dd hh:mm:ss tt") + "' < =  Posting_date ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSql2, SQLHelper.CON_STR);
				DataTable dataTable2 = new DataTable();
				sqlDataAdapter.Fill(dataTable2);
				result = dataTable2.Rows.Count > 0;
			}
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

	public int LItemMapping(SqlTransaction trans, int LItem)
	{
		int result = default(int);
		try
		{
			string commandText = "select gl_acc_LineItem from tblDefLineItems where Line_Item_id=" + Conversions.ToString(LItem) + "";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			result = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)), 0, RuntimeHelpers.GetObjectValue(objectValue)));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string GetLItemName(SqlTransaction trans, int LItem)
	{
		string result = default(string);
		try
		{
			string commandText = "select field_name from tblDefLineItems where Line_Item_id=" + Conversions.ToString(LItem) + "";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			result = text;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool ValidateFYear(SqlTransaction trans, string VoucherId1, string VoucherId2, int ShopId, string VCode1, string VCode2)
	{
		bool result;
		try
		{
			string selectCommandText = "select location_id, location_code from tblGlDefLocation where location_id=" + global::Utility.Utility.GetSystemConfigurationValue("gl_location_code") + "";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			string text = default(string);
			if (dataTable.Rows.Count != 0)
			{
				text = Conversions.ToString(dataTable.Rows[0]["location_id"]);
			}
			selectCommandText = "select status from tblGlDefFinancialYearstatus where financial_year_id = (select finiancial_year_id from tblGlVoucher where voucher_code='" + VCode1 + "' and Shop_id=" + Conversions.ToString(ShopId) + ") and location_id=" + text + "";
			string left = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, selectCommandText, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Closed", TextCompare: true) == 0)
			{
				Interaction.MsgBox("This voucher belongs to a closed GL financial year", MsgBoxStyle.Critical);
				result = false;
			}
			else
			{
				bool flag = true;
				selectCommandText = "select status from tblGlDefFinancialYearstatus where financial_year_id = (select finiancial_year_id from tblGlVoucher where voucher_code='" + VCode2 + "' and Shop_id=" + Conversions.ToString(ShopId) + ") and location_id=" + text + "";
				left = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, selectCommandText, null));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Closed", TextCompare: true) == 0)
				{
					Interaction.MsgBox("This voucher belongs to a closed GL financial year", MsgBoxStyle.Critical);
					result = false;
				}
				else
				{
					flag = true;
					objIntegration = new IntegrationDAL();
					if (flag)
					{
						objIntegration.FYearOpen = true;
					}
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void AddHistory(SupplierInvoice objSI, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "insert into tblSupplierInvoiceHistory (invoice_id,invoice_date  ,shop_id,supplier_id,invoice_amount,payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount,po_id  ,sales_tax,GRN_Comment,transaction_time,LoadingExp,FreightExp,OtherExp,IsAssembly,location_id  ,voucher_id1,voucher_id2,UserType,Action,Action_date,invoice_no, UserID, POSCode)  select invoice_id, invoice_date ,shop_id,supplier_id,invoice_amount,payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount,po_id  ,sales_tax,GRN_Comment,transaction_time,LoadingExp,FreightExp,OtherExp,IsAssembly,location_id  ,voucher_id1,voucher_id2,UserType,'delete',Getdate(),invoice_no, UserID, POSCode from tblSupplierInvoice where invoice_id = '" + Conversions.ToString(objSI.invoice_id) + "' and shop_id= '" + Conversions.ToString(objSI.shop_id) + "' Select ident_current('tblsupplierinvoicehistory')";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
			empty = " insert into tblProductionInventoryHistory(id,production_inventory_id,transaction_date,shop_id,  transfer_quantity,comments,Batch_No,Product_Item_ID, batch_type,price,Product_distcount,Product_Sampling,  Product_scheme, Purchase_Unit, Purchase_factor, Purchase_qty,  Product_Unit_Price, expiry_date, product_ref_no, product_batch_no,  Tax_At_Retail_Price, Product_Discount_amount, Sale_Tax_Amount,  Sale_Tax,pro_Weight,Gross_Unit_Price,total_Expanse_PerUnit,WeightedAvgCost,Action,Action_date )  Select " + Conversions.ToString(num) + ",production_inventory_id,transaction_date,shop_id,  transfer_quantity,comments,Batch_No,Product_Item_ID,  batch_type, price, Product_distcount, Product_Sampling,  Product_scheme, Purchase_Unit, Purchase_factor, Purchase_qty,  Product_Unit_Price, expiry_date, product_ref_no, product_batch_no,  Tax_At_Retail_Price, Product_Discount_amount, Sale_Tax_Amount,  Sale_Tax,pro_Weight,Gross_Unit_Price,total_Expanse_PerUnit,WeightedAvgCost,'Update',getdate()  from tblproductioninventory where Batch_no = '" + Conversions.ToString(objSI.batch_no) + "' and shop_id= '" + Conversions.ToString(objSI.shop_id) + "'";
			string commandText = empty;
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

	public DataRow FetchVoucherReference(int Shop_ID, int Invoice_Id)
	{
		try
		{
			string strSql = "SELECT ISNULL(VOUCHER_ID1,0) as VOUCHER_ID,ISNULL(VOUCHER_CODE1,'') as VOUCHER_CODE FROM TBLSUPPLIERINVOICE where invoice_id=" + Conversions.ToString(Invoice_Id) + " and shop_id=" + Conversions.ToString(Shop_ID) + "";
			return new DALReports().ReturnDataRow(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool AddHold(SupplierInvoice objSI)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			AddHold(objSI, sqlTransaction);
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

	public bool AddHold(SupplierInvoice objSI, SqlTransaction trans)
	{
		bool flag = false;
		try
		{
			string text = "Delete from  tblSupplierInvoiceHold where Shop_id = " + Conversions.ToString(objSI.shop_id) + " and  GRNHoldingName = '" + objSI.GRNHoldingName.ToString() + "' ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "declare @BatchNo int  select @BatchNo= isNULL(max(batch_no), 0) + 1 from tblSupplierInvoice  WHERE shop_id = " + Conversions.ToString(objSI.shop_id) + "  ";
			text = text + "declare @InvoiceID int  declare @ReturnValue nvarchar(150)  select @InvoiceID= isNULL(max(Invoice_ID), 0) + 1 from tblSupplierInvoiceHold  WHERE shop_id = " + Conversions.ToString(objSI.shop_id) + "  set @ReturnValue = convert(nvarchar(50),@BatchNo) + ',' + convert(nvarchar(50),@InvoiceID)  ";
			text = text + "insert into tblSupplierInvoiceHold (invoice_id, invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,po_id,sales_tax,GRN_Comment,transaction_time, LoadingExp, FreightExp, OtherExp, IsAssembly,UserType, Exchange_Rate , GRNHoldingName )  values (@InvoiceID ,   '" + objSI.invoice_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(objSI.supplier_id) + "'," + Conversions.ToString(objSI.invoice_amount) + ",'" + objSI.payment_mode.Trim() + "','" + Strings.Format(objSI.due_date, "yyyy/MM/dd hh:mm:ss tt") + "','" + objSI.bill_no.Trim().Replace("'", "''") + "','" + Strings.Format(objSI.bill_date, "yyyy/MM/dd hh:mm:ss tt") + "',@BatchNo,'" + Conversions.ToString(objSI.adjustment_amount) + "'," + Conversions.ToString(objSI.po_id) + "," + Conversions.ToString(objSI.sales_tax) + ",N'" + objSI.GRN_Comment.Trim().Replace("'", "''") + "' ,'" + Strings.Format(objSI.invoice_date, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objSI.LoadingExp) + ", " + Conversions.ToString(objSI.FreightExp) + ", " + Conversions.ToString(objSI.OtherExp) + ", " + Conversions.ToString(Convert.ToByte(objSI.IsAssembly)) + ",'" + objSI.UserType + "', " + Conversions.ToString(objSI.ExchangeRate) + " ,'" + objSI.GRNHoldingName.ToString() + "'  ) Select @ReturnValue";
			string text2 = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
			objSI.batch_no = Conversions.ToInteger(text2.Split(',')[0]);
			objSI.invoice_id = Conversions.ToInteger(text2.Split(',')[1]);
			AddDetailHold(objSI, trans);
			objSI.ActivityLog.FormAction = "Save";
			objSI.ActivityLog.LogRef = Conversions.ToString(objSI.batch_no);
			objSI.ActivityLog.RefType = "Batch No.";
			UtilityDAL.BuildActivityLog(objSI.ActivityLog, trans);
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

	public bool AddDetailHold(SupplierInvoice objSI, SqlTransaction trans)
	{
		string text = "NULL";
		try
		{
			string text2 = "Delete from  tblProductionInventoryHold where Shop_id = " + Conversions.ToString(objSI.shop_id) + " and  GRNHoldingName = '" + objSI.GRNHoldingName.ToString() + "' ";
			string commandText = text2;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			foreach (ProductionInventory item in objSI.lstProInventory)
			{
				long num = new DALReports().GetMaxID("tblProductionInventoryHold", "production_inventory_id", objSI.shop_id, trans);
				text = ((!item.expiry_date.HasValue) ? "NULL" : ("'" + item.expiry_date.Value.ToString("yyyy-MM-dd") + "'"));
				text2 = "insert into tblProductionInventoryHold (production_inventory_id,  transaction_date,                shop_id,                     product_item_id,                        transfer_quantity,                  comments ,                          batch_no,                           batch_type,                     Gross_Unit_Price, product_ref_no,     expiry_date,                            Product_distcount,                      product_Sampling,                   Product_Scheme,                         product_batch_no,                       Purchase_qty,                       Purchase_Unit,                      Purchase_factor,                       sale_tax,                     Product_Discount_amount ,               Sale_Tax_Amount,                    Tax_At_Retail_Price,                        price ,             pro_Weight , Product_Unit_Price, WeightedAvgCost, Exchange_Rate ,GRNHoldingName  )  values (" + Conversions.ToString(num) + " , '" + Strings.Format(item.transaction_date, "yyyy/MM/dd hh:m:ss tt") + "','" + Conversions.ToString(objSI.shop_id) + "','" + Conversions.ToString(item.Product_Item_ID) + "','" + Conversions.ToString(item.transfer_quantity) + "',N'" + item.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(objSI.batch_no) + "',N'" + item.batch_type + "'," + Conversions.ToString(Math.Round(item.Gross_Unit_Price, global::Utility.Utility.gintAmountRound)) + ",N'" + item.product_ref_no + "', " + text + " ," + Conversions.ToString(item.Product_distcount) + "," + Conversions.ToString(item.Product_Sampling) + "," + Conversions.ToString(item.Product_scheme) + ",N'" + item.product_batch_no.Replace("'", "''") + "','" + Conversions.ToString(item.Purchase_qty) + "','" + item.Purchase_Unit.Replace("'", "''") + "','" + Conversions.ToString(item.Purchase_factor) + "'," + Conversions.ToString(item.Sale_Tax) + "," + Conversions.ToString(Math.Round(item.Product_Discount_amount, global::Utility.Utility.gintAmountRound)) + "," + Conversions.ToString(Math.Round(item.Sale_Tax_Amount, global::Utility.Utility.gintAmountRound)) + " ,'" + Conversions.ToString(item.Tax_At_Retail_Price) + "'," + Conversions.ToString(item.price) + "," + Conversions.ToString(item.pro_Weight) + "," + Conversions.ToString(Math.Round(item.Product_Unit_Price, global::Utility.Utility.gintAmountRound)) + " , " + Conversions.ToString(item.WeightedAvgCost) + ", " + Conversions.ToString(item.ExchangeRate) + " , '" + objSI.GRNHoldingName.ToString() + "' )";
				string commandText2 = text2;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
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

	public DataTable GetHoldingRecordsInformation(int ShopID)
	{
		try
		{
			string text = "";
			text = " Select GRNHoldingName [File Name] , Invoice_date [Creation Time]  , 'Delete' [Delete] from tblSupplierInvoiceHold  where shop_id = " + Conversions.ToString(ShopID) + " and  GRNHoldingName like  '%GRN%' ";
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

	public bool IsHoldGRNExist(string GRNHoldingName, int shop_id)
	{
		try
		{
			string selectCommandText = "SELECT * FROM tblSupplierInvoiceHold WHERE GRNHoldingName = '" + GRNHoldingName + "' and shop_id = " + Conversions.ToString(shop_id);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("IsHoldGRNExist");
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

	public bool DeletedHold(string GRNHoldingName, int ShopId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblProductionInventoryHold where GRNHoldingName =  '" + GRNHoldingName.ToString() + "'  and shop_id = " + Conversions.ToString(ShopId);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "DELETE FROM tblSupplierInvoiceHold where GRNHoldingName =   '" + GRNHoldingName.ToString() + "' and shop_id = " + Conversions.ToString(ShopId);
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
			text = " Select  isnull(max(convert(int,SubString(GRNHoldingName,PATINDEX('%[0-9]%',GRNHoldingName),Len(GRNHoldingName)))),0) + 1 from tblSupplierInvoiceHold  where shop_id = " + Conversions.ToString(ShopID);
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

	public DataTable GetAllHold(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT     tblSupplierInvoicehold.invoice_id, tblSupplierInvoicehold.invoice_no AS [Invoice No], tblSupplierInvoicehold.invoice_date AS [Invoice Date], A.Qty AS [Qty],             tblSupplierInvoicehold.shop_id, tblSupplierInvoicehold.supplier_id, tblSupplierInvoicehold.invoice_amount AS [Amount],IsNULL(tblSupplierInvoicehold.invoice_amount,0)+IsNULL(tblSupplierInvoicehold.LoadingExp,0)+ IsNULL(tblSupplierInvoicehold.FreightExp,0)+ IsNULL(tblSupplierInvoicehold.OtherExp,0)+IsNULL(tblSupplierInvoicehold.sales_tax,0)+IsNULL(tblSupplierInvoicehold.adjustment_amount,0) AS [Net Amount], tblSupplierInvoicehold.payment_mode,             tblSupplierInvoicehold.due_date, tblSupplierInvoicehold.bill_no AS [Bill No], tblSupplierInvoicehold.bill_date AS [Bill Date], tblSupplierInvoicehold.batch_no AS [Batch No],             tblSupplierInvoicehold.adjustment_amount, tblSupplierAccounts.supp_account_id, tblSupplierInvoicehold.po_id AS [PO ID], tblSupplierInvoicehold.sales_tax,             tblSupplierInvoicehold.GRN_Comment, tblPurchaseOrders.po_no AS [PO], tblSupplierAccounts.transaction_type             , tblSupplierInvoicehold.LoadingExp, tblSupplierInvoicehold.FreightExp, tblSupplierInvoicehold.OtherExp, IsAssembly, 0 as  IsProduction, tblDefSuppliers.field_name AS SupplierName,'Show Voucher' as [Show Voucher], isnull(tblSupplierInvoicehold.UserType,'') as UserType  FROM       tblSupplierInvoicehold             INNER JOIN tblDefSuppliers ON tblSupplierInvoicehold.supplier_id = tblDefSuppliers.supplier_id             Left OUTER JOIN             (SELECT     shop_id, Batch_No, SUM(transfer_quantity) AS Qty             From tblProductionInventory where batch_Type  = 'Purchase'       GROUP BY shop_id, Batch_No) A ON A.shop_id = tblSupplierInvoicehold.shop_id AND A.Batch_No = tblSupplierInvoicehold.batch_no LEFT OUTER JOIN             tblSupplierAccounts ON tblSupplierInvoicehold.invoice_id = tblSupplierAccounts.transaction_id AND             tblSupplierInvoicehold.shop_id = tblSupplierAccounts.shop_id AND tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' LEFT OUTER JOIN             tblPurchaseOrders ON tblSupplierInvoicehold.po_id = tblPurchaseOrders.po_id and tblSupplierInvoicehold.Shop_id = tblPurchaseOrders.Shop_id and tblSupplierInvoicehold.UserType = tblPurchaseOrders.UserType  " + strCondition + " order by invoice_id desc ";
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

	public DataTable RetrieveRecordHold(int ShopID, string GRNHoldingName, bool blnMatrix = false, string CallingFrom = "GRN")
	{
		try
		{
			string text = ((!(blnMatrix | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: true) == 0))) ? " case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end " : " dbo.tblDefProducts.Product_number ");
			string text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("SELECT     dbo.tblProductionInventoryHold.transaction_date, dbo.tblProductionInventoryHold.Product_Item_ID, dbo.tblDefProducts.product_id,                        " + text, " AS Product,  "), "                      dbo.tblDefProducts.item_name AS [Product Name], "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CallingFrom, "GRN", TextCompare: true) == 0, "dbo.tblDefSizes.field_name", "dbo.tblDefSizes.field_code")), " AS [Size], dbo.tblDefCombinitions.field_name AS Color, "), "                      isNULL(dbo.tblProductionInventoryHold.Purchase_Unit, 'Pcs') AS Unit, dbo.tblProductionInventoryHold.price AS [R Price],  "), "                      isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1) AS [Qty/Unit],  "), "                      dbo.tblProductionInventoryHold.price * isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1) AS [RP Unit],  "), "                      dbo.tblProductionInventoryHold.Gross_Unit_Price  AS Rate, "), "                      (dbo.tblProductionInventoryHold.price * isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1))- ((tblProductionInventoryHold.product_Unit_Price * ISNULL(tblProductionInventoryHold.Purchase_factor, 1)))  as [Margin] ,  "), "                       (((dbo.tblProductionInventoryHold.price * isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1))- ((tblProductionInventoryHold.product_Unit_Price * ISNULL(tblProductionInventoryHold.Purchase_factor, 1))) ) /case when isnull(dbo.tblProductionInventoryHold.price,0) * isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1)=0 then 1 else isnull(dbo.tblProductionInventoryHold.price,0) * isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1) end )* 100 as [Margin%], "), "                      dbo.tblProductionInventoryHold.Product_distcount AS [Disc%],  "), "                      dbo.tblProductionInventoryHold.Product_Discount_amount   AS [Disc Amt], "), "                      dbo.tblProductionInventoryHold.Product_Discount_amount * isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity) as [Total Disc Amt], "), "                      dbo.tblProductionInventoryHold.Sale_Tax AS [ST%],  "), "                      dbo.tblProductionInventoryHold.Sale_Tax_Amount   AS [ST Amt],  "));
			text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? (text2 + "                      dbo.tblProductionInventoryHold.Sale_Tax_Amount * ((isNull(dbo.tblProductionInventoryHold.Product_Sampling, 0) + isNULL(dbo.tblProductionInventoryHold.Product_scheme, 0))/ (isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1)) + isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity)) as [Total ST Amt], ") : (text2 + "                      dbo.tblProductionInventoryHold.Sale_Tax_Amount *  isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity) as [Total ST Amt], "));
			text2 += "                      (dbo.tblProductionInventoryHold.Gross_Unit_Price - isNULL(dbo.tblProductionInventoryHold.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventoryHold.Sale_Tax_Amount, 0)) AS [N Rate],                        IsNULL(Total_Expanse_PerUnit, 0 ) as [Other Cost] ,                        ( (dbo.tblProductionInventoryHold.Gross_Unit_Price - isNULL(dbo.tblProductionInventoryHold.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventoryHold.Sale_Tax_Amount, 0)) + IsNULL(Total_Expanse_PerUnit, 0 ) ) as [Net Cost PU],  1 AS [Order Qty],                        0 AS [Received Qty], 1 AS [Balance Qty], isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity) AS [Pack Qty],  ";
			text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? (text2 + "                      dbo.tblProductionInventoryHold.Sale_Tax_Amount * ((isNull(dbo.tblProductionInventoryHold.Product_Sampling, 0) + isNULL(dbo.tblProductionInventoryHold.Product_scheme, 0))/ (isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1)) + isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity)) + (isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity) * (isNULL(dbo.tblProductionInventoryHold.Gross_Unit_Price, 0) - isNULL(dbo.tblProductionInventoryHold.Product_Discount_amount, 0))) AS [Total Amt] ") : (text2 + "                      dbo.tblProductionInventoryHold.Sale_Tax_Amount * (isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity)) + (isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity) * (isNULL(dbo.tblProductionInventoryHold.Gross_Unit_Price, 0) - isNULL(dbo.tblProductionInventoryHold.Product_Discount_amount, 0))) AS [Total Amt] "));
			text2 = text2 + "                      , dbo.tblProductionInventoryHold.Product_Sampling AS Sampling, dbo.tblProductionInventoryHold.Product_scheme AS Scheme,                        dbo.tblProductionInventoryHold.Product_Sampling + dbo.tblProductionInventoryHold.Product_scheme AS FOC,                        (isNull(dbo.tblProductionInventoryHold.Product_Sampling, 0) + isNULL(dbo.tblProductionInventoryHold.Product_scheme, 0))                        / (isNULL(dbo.tblProductionInventoryHold.Purchase_factor, 1)) + isNULL(dbo.tblProductionInventoryHold.Purchase_qty, dbo.tblProductionInventoryHold.transfer_quantity) AS [Total Qty],                        tblProductionInventoryHold.Product_Unit_Price  AS [Cost Price],                        dbo.tblProductionInventoryHold.transfer_quantity AS [Unit Qty], dbo.tblProductionInventoryHold.product_batch_no AS [Product Batch No],  convert(datetime, left(tblProductionInventoryHold.expiry_date,11)) AS [Expiry Date],'Batch Detail' AS [Batch Detail],'RFID Detail' AS [RFID Detail],isnull(dbo.tblDefproducts.RFIDProduct,0) AS [isRFIDProduct],  dbo.tblProductionInventoryHold.comments AS Comments, 'Delete' AS [Delete],                        dbo.tblProductionInventoryHold.product_ref_no AS [FOC Qty], dbo.tblDefProducts.Cost_Type AS [Product Cost Type],                        ISNULL(dbo.tblProductionInventoryHold.Tax_At_Retail_Price, 0) AS [Tax At Retail Price], dbo.tblProductionInventoryHold.pro_Weight AS [Count]  FROM         dbo.tblDefSizes INNER JOIN                       dbo.tblDefProducts INNER JOIN                       dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN                       dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id ON                        dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN                       dbo.tblProductionInventoryHold ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventoryHold.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id  WHERE             (dbo.tblProductionInventoryHold.shop_id = '" + Conversions.ToString(ShopID) + "') AND (dbo.tblProductionInventoryHold.GRNHoldingName = '" + GRNHoldingName + "') AND                        tblProductionInventoryHold.Batch_Type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' ORDER By tblProductionInventoryHold.production_inventory_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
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

	public int GetCountNoOFHoldingRecords(int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int num = 0;
		try
		{
			string text = "";
			text = " Select count (GRNHoldingName)  As CountRecord from tblSupplierInvoiceHold  where shop_id = " + Conversions.ToString(ShopID);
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

	public bool GetTaxType(string ProductCode)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string text = "";
			text = " select isnull(Tax_At_Retail_Price,0) as Tax_At_Retail_Price from tbldefproducts where Product_code= '" + ProductCode + "'";
			bool result = false;
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow != null)
			{
				result = Conversions.ToBoolean(dataRow[0]);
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
			sqlConnection.Close();
		}
	}

	public void AddSerializedInventory(List<SerializedInventory> objSrInvs, string strDeletedRecords, int ShopID, int BatchNo, int UserID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = string.Empty;
		try
		{
			string empty = string.Empty;
			foreach (SerializedInventory objSrInv in objSrInvs)
			{
				text = objSrInv.SerialNumber;
				empty = "Select isnull(Max(SerializedItemID),0) + 1 as MaxID from tblSerializedInventory where ShopID = " + Conversions.ToString(objSrInv.ShopID);
				DataRow dataRow = new DALReports().ReturnDataRow(empty, sqlTransaction);
				if (dataRow != null)
				{
					objSrInv.SerializedItemID = Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0]));
					empty = "INSERT INTO [tblSerializedInventory]([SerializedItemID],[ProductItemID],[SerialNumber],[BatchNo],[ShopID],[Stock]) VALUES(" + Conversions.ToString(objSrInv.SerializedItemID) + "," + Conversions.ToString(objSrInv.ProductItemID) + ",'" + objSrInv.SerialNumber.Replace("'", "''") + "','" + objSrInv.BatchNo.Replace("'", "''") + "'," + Conversions.ToString(objSrInv.ShopID) + "," + Conversions.ToString((int)objSrInv.Stock) + ")";
					string commandText = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					objSrInv.ActivityLog.ShopID = objSrInv.ShopID;
					objSrInv.ActivityLog.SQL = empty;
					objSrInv.ActivityLog.SQLType = "Insert";
					objSrInv.ActivityLog.TableName = "tblSerializedInventory";
					UtilityDAL.BuildSQLLog(objSrInv.ActivityLog, sqlTransaction);
					continue;
				}
				throw new Exception("Error occured while retrieving new tblSerializedInventory");
			}
			if (strDeletedRecords.Length > 0)
			{
				empty = "Delete from tblSerializedInventory where ShopID = " + Conversions.ToString(ShopID) + " and BatchNo = " + Conversions.ToString(BatchNo) + " and SerializedItemID in (" + strDeletedRecords + ") ";
				string commandText2 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				ActivityLog activityLog = new ActivityLog();
				activityLog.ShopID = ShopID;
				activityLog.SQL = empty;
				activityLog.SQLType = "Delete";
				activityLog.TableName = "tblSerializedInventory";
				activityLog.UserID = UserID;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			if (ex2.Number == 2627)
			{
				string strSql = "select top 1 BatchNO from tblSerializedInventory where SerialNumber = '" + text.Replace("'", "''") + "' ";
				DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
				if (dataRow2 != null)
				{
					throw new Exception("Serial No: " + text + " already exists against Batch No: " + dataRow2[0].ToString());
				}
			}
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

	/// <summary>
	///  CR # 6436 this function will be used to Get Serialized Inventory saved in database against spedific Product in GRN 
	///  </summary>
	/// <param name="ShopID"></param>
	/// <param name="BatchNO"></param>
	/// <param name="ProductItemID"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetSerializedInventory(int ShopID, int BatchNO, int ProductItemID)
	{
		try
		{
			string strSql = "Select serializedItemID , SerialNumber [Serial Number] , 'Delete'  [Delete] from tblserializedInventory where ShopID = " + Conversions.ToString(ShopID) + " and BatchNO = " + Conversions.ToString(BatchNO) + " and ProductItemID = " + Conversions.ToString(ProductItemID);
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			UniqueConstraint constraint = new UniqueConstraint("Serial", dataTable.Columns[1], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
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
	}

	public bool getSupplierLastPaymentMode(int supplierID, int Shopid)
	{
		try
		{
			string strSql = "select  Payment_mode   from tblsupplierINvoice where  invoice_id = (select max(invoice_id) from tblsupplierINvoice where    supplier_id = " + Conversions.ToString(supplierID) + " and shop_id=" + Conversions.ToString(Shopid) + ") and shop_id=" + Conversions.ToString(Shopid) + " ";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow[0].ToString().Trim(), "Cash", TextCompare: true) == 0)
				{
					return true;
				}
				return false;
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("PaymentMode");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: true) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Cash", TextCompare: true) == 0)
				{
					return true;
				}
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

	public bool IsPrdExistInPo(int prd_item_id, int poId, int ShopId)
	{
		try
		{
			string strSql = "select Count(Product_item_id) from tblpurchaseOrderDetail where PO_id=" + Conversions.ToString(poId) + " and product_item_id=" + Conversions.ToString(prd_item_id) + " and shop_id=" + Conversions.ToString(ShopId) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: true))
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

	public int POPrdQty(int prd_item_id, int POId, int shopID)
	{
		try
		{
			string strSql = "select isnull(po_qty ,0) as po_qty from tblpurchaseOrderDetail where PO_id=" + Conversions.ToString(POId) + " and product_item_id=" + Conversions.ToString(prd_item_id) + " and shop_id=" + Conversions.ToString(shopID) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return Conversions.ToInteger(dataRow[0]);
			}
			return 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetProductSKUs(int ProductID, int CombinitionId, string strcondition = "")
	{
		try
		{
			string strSql = "select tbldefsizes.field_code from tblproductitem  inner join tbldefsizes on tbldefsizes.size_id=tblproductitem.size_id  where product_id = '" + Conversions.ToString(ProductID) + "' And combinition_id = '" + Conversions.ToString(CombinitionId) + "' ";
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

	public int GetComnitionId(int productitemid)
	{
		try
		{
			string strSql = "select combinition_id from tblproductitem where product_item_id=" + Conversions.ToString(productitemid) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return Conversions.ToInteger(dataRow[0]);
			}
			return 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsGRNEditingAllow(bool IsGRN, int BatchNo, int ShopId)
	{
		string text = "";
		try
		{
			text = "select top 1 LEFT(CONVERT(varchar, purchase_Date, 120), 10) as  LastVPosted from  tblPurchaseVoucherPosted order by Purchase_date asc";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
			{
				DateTime t = default(DateTime);
				while (sqlDataReader.Read())
				{
					if (sqlDataReader["LastVPosted"] != null)
					{
						t = Conversions.ToDate(sqlDataReader["LastVPosted"]);
						continue;
					}
					return true;
				}
				DateTime t2;
				if (IsGRN)
				{
					text = "select LEFT(CONVERT(varchar, Invoice_Date, 120), 10)  as Invoice_Date from tblsupplierinvoice where batch_no='" + Conversions.ToString(BatchNo) + "' and shop_id='" + Conversions.ToString(ShopId) + "'";
					t2 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
				}
				else
				{
					text = "select  LEFT(CONVERT(varchar, return_date, 120), 10) as Invoice_Date from tblSuppPurchaseReturn where return_batchno='" + Conversions.ToString(BatchNo) + "' and shop_id='" + Conversions.ToString(ShopId) + "'";
					t2 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
				}
				if (DateTime.Compare(t2, t) < 0)
				{
					return false;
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
			text = null;
		}
	}

	public int GetPOIdAgainstPONo(int PONo, int shopID)
	{
		try
		{
			string strSql = "select po_id from tblpurchaseorders where po_no=" + Conversions.ToString(PONo) + " and shop_id=" + Conversions.ToString(shopID) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return Conversions.ToInteger(dataRow[0]);
			}
			return 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetPOSampling(int Product_Item_ID, int PO_ID, int shop_id = 0, string UserType = "")
	{
		try
		{
			string strSql = ((!DatalogEntery) ? ("SELECT isnull(Product_Sampling, 0) FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " ") : ("SELECT isnull(Product_Sampling, 0) FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " and Shop_Id = " + Conversions.ToString(shop_id) + " and UserType = '" + UserType + "'"));
			DALReports dALReports = new DALReports();
			return Conversions.ToDouble(dALReports.ReturnDataRow(strSql)[0]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetPOScheme(int Product_Item_ID, int PO_ID, int shop_id = 0, string UserType = "")
	{
		try
		{
			string strSql = ((!DatalogEntery) ? ("SELECT isnull(Product_Scheme, 0) FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " ") : ("SELECT isnull(Product_Scheme, 0) FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " and Shop_Id = " + Conversions.ToString(shop_id) + " and UserType = '" + UserType + "'"));
			DALReports dALReports = new DALReports();
			return Conversions.ToDouble(dALReports.ReturnDataRow(strSql)[0]);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataRow GetTaxInfo(int Product_item_id, int POID, int ShopID, string UserType, SqlTransaction trans)
	{
		try
		{
			DataRow dataRow = null;
			string empty = string.Empty;
			empty = "select TaxCodeID,TaxCode from tblPurchaseOrderDetail  where Product_item_id=" + Conversions.ToString(Product_item_id) + " AND po_id=" + Conversions.ToString(POID) + " AND shop_id=" + Conversions.ToString(ShopID) + " AND UserType='" + UserType + "'";
			return new DALReports().ReturnDataRow(empty, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDistinctIDs(DataTable dt, string[] columns)
	{
		try
		{
			DataTable dataTable = new DataTable();
			return dt.DefaultView.ToTable(distinct: true, columns);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object DeletebatchDetail(SqlTransaction trans, SupplierInvoice objSI, string Str)
	{
		try
		{
			string empty = string.Empty;
			empty = "Delete from tblBatchDetail where ShopID = " + Conversions.ToString(objSI.shop_id) + " and TransactionRefNo = '" + Conversions.ToString(objSI.batch_no) + "' and TransactionType ='" + global::Utility.Utility.EnumBatchType.GRN.ToString() + "' and ProductItemId in (" + Str + ") ";
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object DeletebatchDetails(SqlTransaction trans, SupplierInvoice ObjSi)
	{
		try
		{
			string empty = string.Empty;
			empty = "Delete from tblBatchDetail where ShopID = " + Conversions.ToString(ObjSi.shop_id) + " and TransactionRefNo = '" + Conversions.ToString(ObjSi.batch_no) + "' and TransactionType = '" + global::Utility.Utility.EnumBatchType.GRN.ToString() + "'";
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataRow GetPOSalesTaxInfo(int Product_Item_ID, int PO_ID, int shop_id = 0, string UserType = "")
	{
		try
		{
			string strSql = "SELECT  SalesTaxPercent as ST_Percent, isnull(SaleTax,0) as ST_Amount , isnull(Total_ST_Amount,0) as Total_ST_Amount FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " and Shop_Id = " + Conversions.ToString(shop_id) + " and UserType = '" + UserType + "'";
			DALReports dALReports = new DALReports();
			return dALReports.ReturnDataRow(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool AddRFIDs(SupplierInvoice ObjSi, SqlTransaction trans)
	{
		try
		{
			if (ObjSi.dtRFIDs == null)
			{
				return true;
			}
			string text = "";
			foreach (DataRow row in ObjSi.dtRFIDs.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Status"].ToString().ToUpper(), "DELETE", TextCompare: true) == 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" Delete from tblGRNRFID where GRNId = " + ObjSi.invoice_no, " and ShopId = "), Conversions.ToString(ObjSi.shop_id)), " and productitemid = "), row["ProductItemID"]), " "));
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					ObjSi.ActivityLog.SQLType = "DELETE";
					ObjSi.ActivityLog.TableName = "tblGRNRFID";
					ObjSi.ActivityLog.SQL = text;
					ObjSi.ActivityLog.ShopID = ObjSi.shop_id;
					UtilityDAL.BuildSQLLog(ObjSi.ActivityLog, trans);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblproductrfid set shopId = 0, documentId = 0,documentRef = '', documentShopId = 0 where rfid = '", row["RFID"]), "' "));
					string commandText2 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					ObjSi.ActivityLog.SQLType = "Update";
					ObjSi.ActivityLog.TableName = "tblproductrfid";
					ObjSi.ActivityLog.SQL = text;
					ObjSi.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(ObjSi.ActivityLog, trans);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Status"].ToString().ToUpper(), "NEW", TextCompare: true) == 0)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO tblGRNRFID (RFID, ProductItemId,TransactionDate,GRNId,ShopId)  VALUES (  '", row["RFID"]), "', "), row["ProductItemID"]), ", '"), Strings.Format(ObjSi.bill_date, "yyyy/MM/dd hh:mm:ss tt")), "', "), ObjSi.invoice_no), ", "), ObjSi.shop_id), " )"));
					string commandText3 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
					ObjSi.ActivityLog.SQLType = "INSERT";
					ObjSi.ActivityLog.TableName = "tblGRNRFID";
					ObjSi.ActivityLog.SQL = text;
					ObjSi.ActivityLog.ShopID = ObjSi.shop_id;
					UtilityDAL.BuildSQLLog(ObjSi.ActivityLog, trans);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tblproductrfid set shopId = " + Conversions.ToString(ObjSi.shop_id), ", documentId = "), ObjSi.invoice_no), " ,documentRef = 'GRN', documentShopId = "), Conversions.ToString(ObjSi.shop_id)), " where rfid = '"), row["RFID"]), "' "));
					string commandText4 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
					ObjSi.ActivityLog.SQLType = "Update";
					ObjSi.ActivityLog.TableName = "tblproductrfid";
					ObjSi.ActivityLog.SQL = text;
					ObjSi.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(ObjSi.ActivityLog, trans);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	private bool DeleteRFIDs(SupplierInvoice ObjSi, SqlTransaction trans)
	{
		try
		{
			string text = "";
			text = " delete from tblGRNRFID where GRNId = " + ObjSi.invoice_no + " and shopId = " + Conversions.ToString(ObjSi.shop_id) + " ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			ObjSi.ActivityLog.SQLType = "DELETE";
			ObjSi.ActivityLog.TableName = "tblGRNRFID";
			ObjSi.ActivityLog.SQL = text;
			ObjSi.ActivityLog.ShopID = ObjSi.shop_id;
			UtilityDAL.BuildSQLLog(ObjSi.ActivityLog, trans);
			text = "update tblproductrfid set shopId = 0, documentId = 0,documentRef = '', documentShopId = 0 where shopid = " + Conversions.ToString(ObjSi.shop_id) + " and documentId = " + ObjSi.invoice_no + " and documentRef = 'GRN' ";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			ObjSi.ActivityLog.SQLType = "Update";
			ObjSi.ActivityLog.TableName = "tblproductrfid";
			ObjSi.ActivityLog.SQL = text;
			ObjSi.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(ObjSi.ActivityLog, trans);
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

	public DataTable GetGRNRFIDs(int GRNID, int shopId)
	{
		try
		{
			string text = "";
			text = "select G.RFID, G.ProductItemID, case when l.isassortmentenabled=1 then p.product_code + '-' + s.field_code + '-' + c.field_code else p.product_code end as [Product Code], P.Item_Name as [Product Name], 'Update' as [Status] from tblgrnrfid G inner join tblproductItem PI on PI.Product_Item_Id = G.ProductItemId  inner join tbldefproducts P on P.Product_Id = PI.Product_ID inner join tbldeflineitems L on L.line_item_id = P.Line_item_id  inner join tbldefsizes s on s.size_id = pi.size_id inner join tbldefcombinitions c on c.combinition_id = pi.combinition_id  where GRNID = " + Conversions.ToString(GRNID) + " and shopId = " + Conversions.ToString(shopId) + " ";
			return new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsRFIDShop(int ShopId)
	{
		try
		{
			string commandText = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id = " + Conversions.ToString(ShopId) + "";
			return Convert.ToBoolean(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return false;
	}

	public DataRow GetPORateAndOtherValues(int Product_Item_ID, int PO_ID, int shop_id = 0, string UserType = "")
	{
		try
		{
			string strSql = ((!DatalogEntery) ? ("SELECT isnull(Product_Sampling, 0) FROM tblPurchaseOrderDetail WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " ") : ("SELECT isnull(Product_Sampling, 0) as Sampling, isnull(Product_Scheme, 0) as Scheme, Product_Unit_Price AS Rate, isnull(DiscTotal,0) as DiscTotal FROM tblPurchaseOrderDetail  WHERE po_id = " + Conversions.ToString(PO_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " and Shop_Id = " + Conversions.ToString(shop_id) + " and UserType = '" + UserType + "'"));
			DALReports dALReports = new DALReports();
			return dALReports.ReturnDataRow(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPOItemID(int PO_ID, int shop_id = 0, string UserType = "")
	{
		try
		{
			string text = "select pd.product_item_id from tblPurchaseOrders po inner join tblPurchaseOrderDetail pd ON po.po_id = pd.po_id AND po.shop_id = pd.shop_id AND po.UserType = pd.UserType ";
			text += " left outer join (select product_item_id, SUM(ISNULL(B.transfer_quantity, 0)) AS ReceivedQty from tblProductionInventory AS B  INNER JOIN tblSupplierInvoice AS D ON B.shop_id = D.shop_id AND B.Batch_No = D.batch_no ";
			text = text + " where D.po_id = " + Conversions.ToString(PO_ID) + " and d.shop_id = " + Conversions.ToString(shop_id) + " and d.usertype = '" + UserType + "' ";
			text += "  group by product_item_id ) grn on pd.product_item_id = grn.product_item_id ";
			text = text + "where pd.shop_id = " + Conversions.ToString(shop_id) + " and pd.po_id = " + Conversions.ToString(PO_ID) + " and pd.po_qty - isnull(grn.ReceivedQty,0) > 0 and pd.usertype = '" + UserType + "' ";
			DALReports dALReports = new DALReports();
			return dALReports.GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetShopCode(int ShopId)
	{
		try
		{
			string commandText = "Select isnull(shop_code,0) ShopCode from tblDefShops where shop_id = " + Conversions.ToString(ShopId) + "";
			return Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsPrdExistInPo_ForSession(int poId, int ShopId, string UserType = "", int prd_item_id = 0)
	{
		try
		{
			string text = "select pd.product_item_id, pd.po_qty - isnull(grn.ReceivedQty,0) as PendingQty from tblPurchaseOrders po inner join tblPurchaseOrderDetail pd ON po.po_id = pd.po_id AND po.shop_id = pd.shop_id AND po.UserType = pd.UserType ";
			text += "left outer join (select product_item_id, SUM(ISNULL(B.transfer_quantity, 0)) AS ReceivedQty from tblProductionInventory AS B  INNER JOIN tblSupplierInvoice AS D ON B.shop_id = D.shop_id AND B.Batch_No = D.batch_no ";
			text = text + "where D.po_id = " + Conversions.ToString(poId) + " and d.shop_id = " + Conversions.ToString(ShopId) + " and d.usertype = '" + UserType + "' ";
			if (prd_item_id > 0)
			{
				text = text + "and product_item_id = " + Conversions.ToString(prd_item_id) + " ";
			}
			text += "  group by product_item_id ) grn on pd.product_item_id = grn.product_item_id ";
			text = text + "where pd.shop_id = " + Conversions.ToString(ShopId) + " and pd.po_id = " + Conversions.ToString(poId) + " and pd.po_qty - isnull(grn.ReceivedQty,0) > 0 and pd.usertype = '" + UserType + "' ";
			if (prd_item_id > 0)
			{
				text = text + " and pd.product_item_id = " + Conversions.ToString(prd_item_id) + " ";
			}
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: true))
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

	public object UpdateAttachmentName(string AttachmentName, int invoice_id, int shopid)
	{
		try
		{
			string text = "";
			text = "update tblSupplierInvoice set AttachmentName ='" + AttachmentName + "' where shop_id=" + Conversions.ToString(shopid) + " and invoice_id=" + Conversions.ToString(invoice_id);
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
			object result = default(object);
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
