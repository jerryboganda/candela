using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class PurchaseReturnDAL
{
	private bool DatalogEntery;

	private string FormName;

	private long m_Voucher_id;

	private string m_Voucher_code;

	private IntegrationDAL objIntegration;

	public PurchaseReturnDAL(bool Auto = false)
	{
		DatalogEntery = false;
		FormName = "";
		objIntegration = new IntegrationDAL();
		try
		{
			if (!Auto)
			{
				DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			else
			{
				DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery", BackEnd: true));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidateForSave(ref SuppPurchaseReturn objPR)
	{
		try
		{
			if (!CommonDAL.SuppOpening(objPR.supplier_id))
			{
				throw new Exception("First define supplier opening balance ");
			}
			if (DateTime.Compare(CommonDAL.LastClosingSupplier(objPR.supplier_id), objPR.return_date.Date) >= 0)
			{
				throw new Exception("Supplier Last closing date can't be greater than return date");
			}
			if (DateTime.Compare(CommonDAL.LastClosingShop(objPR.shop_id), objPR.return_date) >= 0)
			{
				throw new Exception("Shop Last closing date can't be greater than invoice date");
			}
			if (funDuplicateReturnNo(objPR.return_id, objPR.return_no, objPR.supplier_id, objPR.shop_id))
			{
				throw new Exception("Return No. can not be duplicated against supplier");
			}
			DateTime t = CommonDAL.LastPhysicalDate(objPR.shop_id);
			if (DateTime.Compare(t, objPR.return_date) >= 0)
			{
				objPR.BeforeLastPhyAuditDate = true;
				throw new Exception("Transaction date is less than or equal to the last implemented stock audit, therefore this record can't be saved/updated.");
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

	public bool isValidateForUpdate(SuppPurchaseReturn objPR)
	{
		try
		{
			DateTime return_date = objPR.return_date;
			if (!CommonDAL.SuppOpening(objPR.supplier_id))
			{
				throw new Exception("First define supplier opening balance ");
			}
			if (DateTime.Compare(CommonDAL.LastClosingSupplier(objPR.supplier_id), objPR.return_date.Date) >= 0)
			{
				throw new Exception("Supplier Last closing date can't be greater than return date");
			}
			if (DateTime.Compare(CommonDAL.LastClosingShop(objPR.shop_id), objPR.return_date) >= 0)
			{
				throw new Exception("Shop Last closing date can't be greater than invoice date");
			}
			if (funDuplicateReturnNo(objPR.return_id, objPR.return_no, objPR.supplier_id, objPR.shop_id))
			{
				throw new Exception("Return No. can not be duplicated against supplier");
			}
			objPR.return_date = GetReturnInvoiceDateTime(objPR);
			DateTime dateTime = CommonDAL.LastPhysicalDate(objPR.shop_id);
			if ((DateTime.Compare(dateTime.Date, objPR.return_date.Date) >= 0) | (DateTime.Compare(dateTime.Date, return_date.Date) >= 0))
			{
				objPR.BeforeLastPhyAuditDate = true;
				throw new Exception("Transaction date is less than or equal to the last implemented stock audit, therefore this record can't be saved/updated.");
			}
			objPR.return_date = return_date;
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidateForDelete(SuppPurchaseReturn objPR)
	{
		try
		{
			if (DateTime.Compare(CommonDAL.LastClosingSupplier(objPR.supplier_id), objPR.return_date) >= 0)
			{
				throw new Exception("Last closing date can't be greater than return date");
			}
			try
			{
				DateTime return_date = objPR.return_date;
				objPR.return_date = GetReturnInvoiceDateTime(objPR);
				if (DateTime.Compare(CommonDAL.LastPhysicalDate(objPR.shop_id).Date, objPR.return_date.Date) >= 0)
				{
					objPR.BeforeLastPhyAuditDate = true;
					throw new Exception("Transaction date is less than or equal to the last implemented stock audit, therefore this record can't be saved/updated.");
				}
				objPR.return_date = return_date;
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private bool funDuplicateReturnNo(double ReturnID, string ReturnNo, int SupplierID, int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		bool result = default(bool);
		try
		{
			string commandText = "SELECT return_id from tblSuppPurchaseReturn Where (return_id <> '" + Conversions.ToString(ReturnID) + "') And (return_no=N'" + ReturnNo + "') And (Supplier_id=" + Conversions.ToString(SupplierID) + ") And (Shop_id= " + Conversions.ToString(ShopID) + ")";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					result = true;
					return result;
				}
			}
			result = false;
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

	public bool Add(SuppPurchaseReturn objPR)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objPR, sqlTransaction);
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

	public bool Add(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		bool flag = false;
		FormName = objPR.ActivityLog.Source;
		try
		{
			string text = "declare @BatchNo int  select @BatchNo= isNULL(max(return_batchno), 0) + 1 from tblSuppPurchaseReturn  WHERE shop_id = " + Conversions.ToString(objPR.shop_id) + "  ";
			if (!DatalogEntery)
			{
				text = "insert into tblSuppPurchaseReturn (shop_id, return_no, return_date,  supplier_id, invoice_id, return_batchno, comments, IsAssembly, GRRSource, UserID, POSCode)  values ('" + Conversions.ToString(objPR.shop_id) + "',N'" + objPR.return_no.Trim().Replace("'", "''") + "','" + Strings.Format(objPR.return_date, "yyyy/MM/dd hh:m:ss tt") + "','" + Conversions.ToString(objPR.supplier_id) + "'," + objPR.invoice_id + ",'" + Conversions.ToString(objPR.return_batchno) + "',N'" + objPR.comments.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objPR.IsAssembly)) + ", '" + objPR.GRRSource + "', '" + Conversions.ToString(objPR.User.UserID) + "', '" + objPR.User.POSCode + "'); ) Select Ident_Current('tblSuppPurchaseReturn')";
				objPR.return_id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			}
			else
			{
				objPR.return_id = new DALReports().GetMaxID("tblSuppPurchaseReturn", "return_id", objPR.shop_id, trans);
				text = text + " insert into tblSuppPurchaseReturn (return_id , shop_id, return_no, return_date,  supplier_id, invoice_id, return_batchno, comments, IsAssembly,GRRSource, UserID, POSCode)  values (" + Conversions.ToString(objPR.return_id) + " ,  " + Conversions.ToString(objPR.shop_id) + ",N'" + objPR.return_no.Trim().Replace("'", "''") + "','" + Strings.Format(objPR.return_date, "yyyy/MM/dd hh:m:ss tt") + "'," + Conversions.ToString(objPR.supplier_id) + "," + objPR.invoice_id + ",@BatchNo,N'" + objPR.comments.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objPR.IsAssembly)) + ", '" + objPR.GRRSource + "', " + Conversions.ToString(objPR.User.UserID) + ", '" + objPR.User.POSCode + "') select @BatchNo";
				objPR.return_batchno = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
				text = " insert into tblSuppPurchaseReturn (return_id , shop_id, return_no, return_date,  supplier_id, invoice_id, return_batchno, comments, IsAssembly,GRRSource, UserID, POSCode)  values (" + Conversions.ToString(objPR.return_id) + " ,  " + Conversions.ToString(objPR.shop_id) + ",N'" + objPR.return_no.Trim().Replace("'", "''") + "','" + Strings.Format(objPR.return_date, "yyyy/MM/dd hh:m:ss tt") + "'," + Conversions.ToString(objPR.supplier_id) + "," + objPR.invoice_id + "," + Conversions.ToString(objPR.return_batchno) + ",N'" + objPR.comments.Trim().Replace("'", "''") + "', " + Conversions.ToString(Convert.ToByte(objPR.IsAssembly)) + ", '" + objPR.GRRSource + "', " + Conversions.ToString(objPR.User.UserID) + ", '" + objPR.User.POSCode + "') ";
			}
			objPR.ActivityLog.SQLType = "INSERT";
			objPR.ActivityLog.TableName = "tblSuppPurchaseReturn";
			objPR.ActivityLog.SQL = text;
			objPR.ActivityLog.ShopID = objPR.shop_id;
			UtilityDAL.BuildSQLLog(objPR.ActivityLog, trans);
			SupplierLedger supplierLedger = new SupplierLedger();
			supplierLedger = FillModelSupplierLedger(objPR);
			CommonDAL commonDAL = new CommonDAL(objPR.AutoInsert);
			commonDAL.SaveSupplierLedger(supplierLedger, trans);
			AddDetail(objPR, trans);
			objPR.ActivityLog.FormAction = "Save";
			objPR.ActivityLog.LogRef = Conversions.ToString(objPR.return_batchno);
			objPR.ActivityLog.RefType = "Batch No.";
			objPR.ActivityLog.Source = FormName;
			UtilityDAL.BuildActivityLog(objPR.ActivityLog, trans);
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
	}

	private SupplierLedger FillModelSupplierLedger(SuppPurchaseReturn objPR)
	{
		SupplierLedger supplierLedger = new SupplierLedger();
		try
		{
			supplierLedger.Supplier = new Supplier();
			supplierLedger.Supplier.SupplierID = objPR.supplier_id;
			supplierLedger.Shop = new Shop();
			supplierLedger.Shop.ShopID = objPR.shop_id;
			supplierLedger.Amount = objPR.return_amount;
			supplierLedger.TransactionID = objPR.return_id;
			supplierLedger.TransactionType = objPR.batch_type;
			supplierLedger.TransactionDate = objPR.return_date;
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

	public bool UpdateDetail(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		string text = "";
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objPR.DeletedIDs, "", TextCompare: true) != 0)
			{
				funReverseShopInventoryEffect(objPR, trans);
			}
			foreach (ProductionInventory item in objPR.lstProInventory)
			{
				ProductionInventory proInv = item;
				text = ((!proInv.expiry_date.HasValue) ? "NULL" : ("'" + Conversions.ToString((DateTime)proInv.expiry_date) + "'"));
				int num = 0;
				string text2 = string.Empty;
				DataRow taxInfo = new SaleAndReturnDAL().GetTaxInfo(proInv.Product_Item_ID, trans);
				if (taxInfo != null)
				{
					text2 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[1])), string.Empty, RuntimeHelpers.GetObjectValue(taxInfo[1])));
					num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[0])), 0, RuntimeHelpers.GetObjectValue(taxInfo[0])));
				}
				SetOldValues(ref proInv, trans);
				string text3 = "Select Count(*) from tblProductionInventory  where  (batch_no = '" + Conversions.ToString(proInv.Batch_No) + "') and (product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "') and (shop_id = '" + Conversions.ToString(proInv.shop_id) + "')   AND batch_type = '" + objPR.batch_type.ToString() + "'  Update tblProductionInventory set transaction_date = '" + proInv.transaction_date.ToString("yyyy/MM/dd hh:m:ss tt") + "' , shop_id = '" + Conversions.ToString(proInv.shop_id) + "', product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "',  transfer_quantity = '" + Conversions.ToString(proInv.transfer_quantity) + "', comments ='" + proInv.comments.Trim().Replace("'", "''") + "', Product_Unit_Price = " + Conversions.ToString(proInv.Product_Unit_Price) + ",price=" + Conversions.ToString(proInv.price) + ",pro_weight=" + Conversions.ToString(checked(proInv.pro_Weight * -1)) + ",purchase_qty =" + Conversions.ToString(proInv.Purchase_qty) + ", Gross_Unit_Price = " + Conversions.ToString(proInv.Gross_Unit_Price) + ", Product_distcount = " + Conversions.ToString(proInv.Product_distcount) + ", Sale_tax = " + Conversions.ToString(proInv.Sale_Tax) + ", Product_Discount_amount = " + Conversions.ToString(proInv.Product_Discount_amount) + ", Sale_Tax_Amount = " + Conversions.ToString(proInv.Sale_Tax_Amount) + ", TaxCode = '" + text2 + "' , TaxCodeId = " + Conversions.ToString(num) + " where  (batch_no = '" + Conversions.ToString(proInv.Batch_No) + "') and (product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "') and (shop_id = '" + Conversions.ToString(proInv.shop_id) + "')   AND batch_type = '" + objPR.batch_type.ToString() + "'";
				if (Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text3, null)) == 0)
				{
					text3 = (DatalogEntery ? ("insert into tblProductionInventory (Production_inventory_id, transaction_date, shop_id, product_item_id,  transfer_quantity, comments , batch_no, batch_type, Product_Unit_Price,product_ref_no,expiry_date,Product_distcount,product_sampling,product_Scheme,product_batch_no, Purchase_qty, Purchase_Unit, Purchase_factor,Sale_tax,Product_Discount_amount ,Sale_Tax_Amount,Tax_At_Retail_Price,price,pro_Weight,Gross_Unit_Price, TaxCode, TaxCodeId)  values (" + Conversions.ToString(new DALReports().GetMaxID("tblProductionInventory", "Production_inventory_id", proInv.shop_id, trans)) + " ,   '" + proInv.transaction_date.ToString("yyyy/MM/dd hh:m:ss tt") + "','" + Conversions.ToString(proInv.shop_id) + "','" + Conversions.ToString(proInv.Product_Item_ID) + "','" + Conversions.ToString(proInv.transfer_quantity) + "',N'" + proInv.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(proInv.Batch_No) + "',N'" + proInv.batch_type + "'," + Conversions.ToString(proInv.Product_Unit_Price) + ",N'" + proInv.product_ref_no + "'," + text + "," + Conversions.ToString(proInv.Product_distcount) + "," + Conversions.ToString(proInv.Product_Sampling) + "," + Conversions.ToString(proInv.Product_scheme) + ",'" + Conversions.ToString(proInv.Batch_No) + "','" + Conversions.ToString(proInv.Purchase_qty) + "',N'" + proInv.Purchase_Unit + "','" + Conversions.ToString(proInv.Purchase_factor) + "'," + Conversions.ToString(proInv.Sale_Tax) + "," + Conversions.ToString(proInv.Product_Discount_amount) + "," + Conversions.ToString(proInv.Sale_Tax_Amount) + "  ," + Conversions.ToString(proInv.Tax_At_Retail_Price) + "," + Conversions.ToString(proInv.price) + "," + Conversions.ToString(proInv.pro_Weight) + ", " + Conversions.ToString(proInv.Gross_Unit_Price) + " , '" + text2 + "' , " + Conversions.ToString(num) + " ) ") : ("insert into tblProductionInventory (transaction_date, shop_id, product_item_id,  transfer_quantity, comments , batch_no, batch_type, Product_Unit_Price,product_ref_no,expiry_date,Product_distcount,product_sampling,product_Scheme,product_batch_no, Purchase_qty, Purchase_Unit, Purchase_factor,Sale_tax,Product_Discount_amount ,Sale_Tax_Amount,Tax_At_Retail_Price,price,pro_Weight,Gross_Unit_Price,  TaxCode, TaxCodeId)  values ('" + Conversions.ToString(proInv.transaction_date) + "','" + Conversions.ToString(proInv.shop_id) + "','" + Conversions.ToString(proInv.Product_Item_ID) + "','" + Conversions.ToString(proInv.transfer_quantity) + "',N'" + proInv.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(proInv.Batch_No) + "',N'" + proInv.batch_type + "'," + Conversions.ToString(proInv.Product_Unit_Price) + ",N'" + proInv.product_ref_no + "'," + text + "," + Conversions.ToString(proInv.Product_distcount) + "," + Conversions.ToString(proInv.Product_Sampling) + "," + Conversions.ToString(proInv.Product_scheme) + ",'" + Conversions.ToString(proInv.Batch_No) + "','" + Conversions.ToString(proInv.Purchase_qty) + "',N'" + proInv.Purchase_Unit + "','" + Conversions.ToString(proInv.Purchase_factor) + "'," + Conversions.ToString(proInv.Sale_Tax) + "," + Conversions.ToString(proInv.Product_Discount_amount) + "," + Conversions.ToString(proInv.Sale_Tax_Amount) + "  ," + Conversions.ToString(proInv.Tax_At_Retail_Price) + "," + Conversions.ToString(proInv.price) + "," + Conversions.ToString(proInv.pro_Weight) + ", " + Conversions.ToString(proInv.Gross_Unit_Price) + " , '" + text2 + "' , " + Conversions.ToString(num) + " ) "));
					string commandText = text3;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					proInv.ActivityLog.SQLType = "INSERT";
				}
				else
				{
					proInv.ActivityLog.SQLType = "UPDATE";
				}
				proInv.ActivityLog.TableName = "tblProductionInventory";
				proInv.ActivityLog.SQL = text3;
				proInv.ActivityLog.ShopID = proInv.shop_id;
				proInv.ActivityLog.Source = FormName;
				proInv.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
				UtilityDAL.BuildSQLLog(proInv.ActivityLog, trans);
				if (!CommonDAL.SaveShopProductionInventory(proInv, trans, objPR.BeforeLastPhyAuditDate, "", null, FormName))
				{
					throw new Exception("Can't Update Shop Inventory, Transaction Failed");
				}
			}
			AddBatchDetails(objPR, trans, "Update");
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

	private bool funReverseShopInventoryEffect(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		bool result;
		try
		{
			string text = "UPDATE tblShopProductInventory Set tblShopProductInventory.quantity = tblShopProductInventory.quantity - tblProductionInventory.transfer_quantity From tblShopProductInventory, tblProductionInventory WHERE (tblProductionInventory.Batch_No = " + Conversions.ToString(objPR.return_batchno) + ") AND (tblShopProductInventory.shop_id = tblProductionInventory.shop_id) AND (dbo.tblProductionInventory.batch_type = '" + objPR.batch_type + "') AND   (tblShopProductInventory.Product_Item_ID = tblProductionInventory.Product_Item_ID)  and (tblProductionInventory.Product_Item_ID  in (" + objPR.DeletedIDs + "))";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			objPR.ActivityLog.TableName = "tblShopProductInventory";
			objPR.ActivityLog.SQLType = "UPDATE";
			objPR.ActivityLog.ShopID = objPR.shop_id;
			objPR.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objPR.ActivityLog, trans);
			text = "Delete from tblProductionInventory where (shop_id = '" + Conversions.ToString(objPR.shop_id) + "') and (batch_no = '" + Conversions.ToString(objPR.return_batchno) + "') and (Product_Item_ID  in (" + objPR.DeletedIDs + ")) AND (dbo.tblProductionInventory.batch_type = '" + objPR.batch_type + "')";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			objPR.ActivityLog.TableName = "tblShopProductInventory";
			objPR.ActivityLog.SQLType = "DELETE";
			objPR.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objPR.ActivityLog, trans);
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

	public bool AddDetail(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		try
		{
			foreach (ProductionInventory item in objPR.lstProInventory)
			{
				if (item.transfer_quantity != 0.0)
				{
					int num = 0;
					string text = string.Empty;
					DataRow taxInfo = new SaleAndReturnDAL().GetTaxInfo(item.Product_Item_ID, trans);
					if (taxInfo != null)
					{
						text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[1])), string.Empty, RuntimeHelpers.GetObjectValue(taxInfo[1])));
						num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(taxInfo[0])), 0, RuntimeHelpers.GetObjectValue(taxInfo[0])));
					}
					string text2 = checked(DatalogEntery ? ("insert into tblProductionInventory (Production_inventory_id, transaction_date, shop_id, product_item_id,  transfer_quantity, comments , batch_no, batch_type,Product_Unit_Price, Purchase_factor,price,pro_Weight, Exchange_Rate , Gross_Unit_Price, Product_distcount, Product_Discount_amount, Sale_Tax, Sale_Tax_Amount , Purchase_qty , Purchase_unit , Tax_At_Retail_Price, TaxCode, TaxCodeId )  values (" + Conversions.ToString(new DALReports().GetMaxID("tblProductionInventory", "Production_inventory_id", item.shop_id, trans)) + " ,  '" + Strings.Format(item.transaction_date, "yyyy/MM/dd hh:m:ss tt") + "'," + Conversions.ToString(objPR.shop_id) + "," + Conversions.ToString(item.Product_Item_ID) + "," + Conversions.ToString(item.transfer_quantity) + ",N'" + item.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(objPR.return_batchno) + "',N'" + item.batch_type + "'," + Conversions.ToString(item.Product_Unit_Price) + "," + Conversions.ToString(item.Purchase_factor) + "," + Conversions.ToString(item.price) + "," + Conversions.ToString(item.pro_Weight * -1) + ", " + Conversions.ToString(item.ExchangeRate) + ", " + Conversions.ToString(item.Gross_Unit_Price) + ", " + Conversions.ToString(item.Product_distcount) + ", " + Conversions.ToString(item.Product_Discount_amount) + ", " + Conversions.ToString(item.Sale_Tax) + ", " + Conversions.ToString(item.Sale_Tax_Amount) + " , " + Conversions.ToString(item.Purchase_qty) + " , '" + item.Purchase_Unit + "' ," + Conversions.ToString(item.Tax_At_Retail_Price) + " , '" + text + "' , " + Conversions.ToString(num) + " )") : ("insert into tblProductionInventory (transaction_date, shop_id, product_item_id,  transfer_quantity, comments , batch_no, batch_type,Product_Unit_Price, Purchase_factor,price,pro_Weight,Gross_Unit_Price, TaxCode, TaxCodeId)  values ('" + Strings.Format(item.transaction_date, "yyyy/MM/dd hh:m:ss tt") + "','" + Conversions.ToString(objPR.shop_id) + "','" + Conversions.ToString(item.Product_Item_ID) + "','" + Conversions.ToString(item.transfer_quantity) + "',N'" + item.comments.Trim().Replace("'", "''") + "','" + Conversions.ToString(item.Batch_No) + "',N'" + item.batch_type + "'," + Conversions.ToString(item.Product_Unit_Price) + "," + Conversions.ToString(item.Purchase_factor) + "," + Conversions.ToString(item.price) + "," + Conversions.ToString(item.pro_Weight * -1) + "," + Conversions.ToString(item.Product_Unit_Price) + ", '" + text + "' , " + Conversions.ToString(num) + " )"));
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text2, null, ref RecrodAffected);
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblProductionInventory";
					item.ActivityLog.ShopID = item.shop_id;
					item.ActivityLog.SQL = text2;
					item.ActivityLog.Source = FormName;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
					if (!CommonDAL.SaveShopProductionInventory(item, trans, objPR.BeforeLastPhyAuditDate, "", null, FormName, objPR.AutoInsert))
					{
						throw new Exception("Can't Update Shop Inventory, Transaction Failed");
					}
				}
			}
			AddBatchDetails(objPR, trans, "Add");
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

	private bool AddBatchDetails(SuppPurchaseReturn objPR, SqlTransaction trans, string mode)
	{
		bool flag = false;
		try
		{
			CommonDAL commonDAL = new CommonDAL();
			if ((objPR.dtBatchDetails != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Delete", TextCompare: true) != 0) ? true : false)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Add", TextCompare: true) == 0)
				{
					commonDAL.InsertBatch(trans, objPR.dtBatchDetails, "GRR", objPR.shop_id, objPR.return_batchno);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Update", TextCompare: true) == 0)
				{
					commonDAL.DeleteBatch(trans, "GRR", objPR.shop_id, objPR.return_batchno);
					commonDAL.InsertBatch(trans, objPR.dtBatchDetails, "GRR", objPR.shop_id, objPR.return_batchno);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Delete", TextCompare: true) == 0)
			{
				commonDAL.DeleteBatch(trans, "GRR", objPR.shop_id, objPR.return_batchno);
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

	public bool Update(SuppPurchaseReturn objPR)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool flag = false;
		FormName = objPR.ActivityLog.Source;
		try
		{
			string text = "update tblSuppPurchaseReturn  set return_no  = N'" + objPR.return_no.Trim().Replace("'", "''") + "', return_date = '" + Strings.Format(objPR.return_date, "yyyy/MM/dd hh:m:ss tt") + "',supplier_id=" + Conversions.ToString(objPR.supplier_id) + " , return_batchno = '" + Conversions.ToString(objPR.return_batchno) + "' , comments = N'" + objPR.comments.Trim().Replace("'", "''") + "',UserID=" + Conversions.ToString(objPR.User.UserID) + ",POSCode = '" + objPR.User.POSCode + "'  where (return_id = '" + Conversions.ToString(objPR.return_id) + "') and shop_id = " + Conversions.ToString(objPR.shop_id);
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objPR.ActivityLog.SQLType = "Update";
			objPR.ActivityLog.TableName = "tblSuppPurchaseReturn";
			objPR.ActivityLog.ShopID = objPR.shop_id;
			objPR.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objPR.ActivityLog, sqlTransaction);
			UpdateDetail(objPR, sqlTransaction);
			double record = GetRecord(objPR.shop_id, objPR.return_batchno, sqlTransaction);
			objPR.return_amount = record * -1.0;
			SupplierLedger supplierLedger = new SupplierLedger();
			supplierLedger = FillModelSupplierLedger(objPR);
			CommonDAL commonDAL = new CommonDAL();
			commonDAL.UpdateSupplierLedger(supplierLedger, sqlTransaction, FormName);
			objPR.ActivityLog.Source = FormName;
			objPR.ActivityLog.FormAction = "Update";
			objPR.ActivityLog.LogRef = Conversions.ToString(objPR.return_batchno);
			objPR.ActivityLog.RefType = "Batch No.";
			objPR.ActivityLog.Source = FormName;
			objPR.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildActivityLog(objPR.ActivityLog, sqlTransaction);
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

	public bool Deleted(SuppPurchaseReturn objPR)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Deleted(objPR, sqlTransaction);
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

	public bool Deleted(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		try
		{
			FormName = objPR.ActivityLog.Source;
			DeleteDetail(objPR, trans);
			CommonDAL commonDAL = new CommonDAL();
			commonDAL.DeleteSupplierLedger(objPR.return_id, global::Utility.Utility.EnumTransactionType.Return.ToString(), objPR.shop_id, trans, FormName);
			string text = "Delete from tblSuppPurchaseReturn where (return_id = '" + Conversions.ToString(objPR.return_id) + "') and (shop_id= '" + Conversions.ToString(objPR.shop_id) + "')";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			objPR.ActivityLog.SQLType = "DELETE";
			objPR.ActivityLog.TableName = "tblSuppPurchaseReturn";
			objPR.ActivityLog.ShopID = objPR.shop_id;
			objPR.ActivityLog.SQL = text;
			objPR.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objPR.ActivityLog, trans);
			objPR.ActivityLog.FormAction = "Delete";
			objPR.ActivityLog.LogRef = Conversions.ToString(objPR.return_batchno);
			objPR.ActivityLog.RefType = "Batch No.";
			objPR.ActivityLog.Source = FormName;
			UtilityDAL.BuildActivityLog(objPR.ActivityLog, trans);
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

	public bool DeleteDetail(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		try
		{
			DataTable dataTable = default(DataTable);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice"), "True", TextCompare: true) == 0)
			{
				string strSql = "Select product_item_id, sum(Closing_Inv) as AvailableQty  from tblshopproductinventory group by product_item_id order by product_item_id";
				dataTable = new DALReports().GetDataTable(strSql, trans);
				UniqueConstraint constraint = new UniqueConstraint("PID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
			}
			foreach (ProductionInventory item in objPR.lstProInventory)
			{
				ProductionInventory proInv = item;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(proInv.comments, "Production Backend Purchase Return", TextCompare: true) != 0)
				{
					SetOldValues(ref proInv, trans);
				}
				if (!CommonDAL.SaveShopProductionInventory(proInv, trans, objPR.BeforeLastPhyAuditDate, "Delete", dataTable, FormName))
				{
					throw new Exception("Can't Update Shop Inventory, Transaction Failed");
				}
			}
			string text = "Delete from tblProductionInventory  where  (batch_no = '" + Conversions.ToString(objPR.return_batchno) + "') and (shop_id = '" + Conversions.ToString(objPR.shop_id) + "') and (batch_type = '" + objPR.batch_type + "')";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			objPR.ActivityLog.SQLType = "Delete";
			objPR.ActivityLog.TableName = "tblProductionInventory";
			objPR.ActivityLog.SQL = text;
			objPR.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objPR.ActivityLog, trans);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowUpdateAvgCostPrice"), "False", TextCompare: true) != 0)
			{
				foreach (ProductionInventory item2 in objPR.lstProInventory)
				{
					CommonDAL.UpdateCostPrice(item2, trans, FormName);
				}
			}
			AddBatchDetails(objPR, trans, "Delete");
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" SELECT     tblSuppPurchaseReturn.return_id, tblSuppPurchaseReturn.return_no AS [Return No], tblSuppPurchaseReturn.return_date AS [Return Date],  RetQty.ReturnQty, tblSupplierAccounts.amount AS [Return Amount], tblSuppPurchaseReturn.invoice_id, tblSuppPurchaseReturn.return_batchno AS [Ret. Batch No],  tblSupplierInvoice.invoice_no AS [Invoice No], tblSupplierInvoice.invoice_date AS [Invoice Date], tblSupplierInvoice.batch_no,  tblSupplierInvoice.invoice_amount + tblSupplierInvoice.adjustment_amount AS [Invoice Amount], tblSuppPurchaseReturn.supplier_id,   tblSuppPurchaseReturn.comments, tblSuppPurchaseReturn.IsAssembly, tblDefSuppliers.field_name AS SupplierName ,'Show Voucher' as [Show Voucher],tblSuppPurchaseReturn.shop_id   FROM         tblDefSuppliers INNER JOIN  tblSuppPurchaseReturn INNER JOIN  tblSupplierAccounts ON tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id AND   tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id ON tblDefSuppliers.supplier_id = tblSuppPurchaseReturn.supplier_id LEFT OUTER JOIN  tblSupplierInvoice ON tblSuppPurchaseReturn.invoice_id = tblSupplierInvoice.invoice_id and  tblSuppPurchaseReturn.shop_id = tblSupplierInvoice.shop_id LEFT OUTER JOIN (SELECT shop_ID, batch_no, SUM(transfer_quantity) AS ReturnQty FROM tblProductionInventory WHERE batch_type= 'Return' GROUP BY shop_ID, batch_no) RetQty ON tblSuppPurchaseReturn.return_batchno = RetQty.batch_no AND tblSuppPurchaseReturn.shop_id = RetQty.shop_id " + strCondition + " order by return_no desc ") : (" SELECT     tblSuppPurchaseReturn.return_id, tblSuppPurchaseReturn.return_no AS [Return No], tblSuppPurchaseReturn.return_date AS [Return Date],  RetQty.ReturnQty, tblSupplierAccounts.amount AS [Return Amount], tblSuppPurchaseReturn.invoice_id, tblSuppPurchaseReturn.return_batchno AS [Ret. Batch No],  tblSupplierInvoice.invoice_no AS [Invoice No], tblSupplierInvoice.invoice_date AS [Invoice Date], tblSupplierInvoice.batch_no,  tblSupplierInvoice.invoice_amount + tblSupplierInvoice.adjustment_amount AS [Invoice Amount], tblSuppPurchaseReturn.supplier_id,  tblSuppPurchaseReturn.comments, tblSuppPurchaseReturn.IsAssembly, tblDefSuppliers.field_name AS SupplierName,'Show Voucher' as [Show Voucher],tblSuppPurchaseReturn.shop_id    FROM         tblDefSuppliers INNER JOIN  tblSuppPurchaseReturn INNER JOIN  tblSupplierAccounts ON tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id AND   tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id ON tblDefSuppliers.supplier_id = tblSuppPurchaseReturn.supplier_id LEFT OUTER JOIN  tblSupplierInvoice ON tblSuppPurchaseReturn.invoice_id = tblSupplierInvoice.invoice_id and  tblSuppPurchaseReturn.shop_id = tblSupplierInvoice.shop_id LEFT OUTER JOIN (SELECT shop_ID, batch_no, SUM(transfer_quantity) AS ReturnQty FROM tblProductionInventory WHERE batch_type= 'Return' GROUP BY shop_ID, batch_no) RetQty ON tblSuppPurchaseReturn.return_batchno = RetQty.batch_no AND tblSuppPurchaseReturn.shop_id = RetQty.shop_id " + strCondition + " order by return_no desc "));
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

	public DataTable GetDetail(string BatchNo, int shop_id)
	{
		try
		{
			string selectCommandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT   dbo.tblProductionInventory.transaction_date, dbo.tblProductionInventory.Product_Item_ID, dbo.tblProductItem.product_id AS Product_Id,                       dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + tbldefCombinitions.field_code AS Product,                        dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size],                        dbo.tbldefCombinitions.field_name AS [Color], dbo.tblproductioninventory.price AS RPrice, dbo.tblProductionInventory.Gross_Unit_Price AS [Rate], dbo.tblProductionInventory.Purchase_qty AS [Return Qty],             (  isNULL(dbo.tblProductionInventory.Purchase_qty, 0 ) * ( isNULL(dbo.tblProductionInventory.Gross_Unit_Price, 0) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0))) AS [Return Amount],            dbo.tblDefSizes.size_id AS Size_ID, dbo.tbldefCombinitions.combinition_id AS [Color ID], isNULL(dbo.tblProductionInventory.Purchase_qty, 0 ) * isNULL(dbo.tblProductionInventory.Purchase_factor, 0 )  as [Unit Qty] ,                       dbo.tblProductionInventory.Comments, dbo.tblDefProducts.Product_number, dbo.tblDefSizes.field_code As [Size Code], dbo.tbldefCombinitions.field_code AS [Color Code], dbo.tblDefProducts.Cost_Type AS CostType, 0 AS IsUserDefine,                       dbo.tblProductionInventory.pro_Weight, 'Delete' AS [Delete],             dbo.tblProductionInventory.product_batch_no, dbo.tblProductionInventory.expiry_date,                       dbo.tblProductionInventory.product_ref_no, dbo.tblProductionInventory.Product_distcount AS Discount,                        dbo.tblProductionInventory.Product_Sampling, dbo.tblProductionInventory.Product_scheme, dbo.tblProductionInventory.Purchase_factor AS Factor,                        dbo.tblProductionInventory.Purchase_Unit AS Unit, dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.Sale_Tax,              dbo.tblProductionInventory.Product_Discount_amount, dbo.tblProductionInventory.Sale_Tax_Amount,                       ISNULL(dbo.tblProductionInventory.Tax_At_Retail_Price, 0) AS Tax_At_Retail_Price                , (dbo.tblProductionInventory.Gross_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [N Rate] FROM         dbo.tblDefSizes INNER JOIN                       dbo.tblDefProducts INNER JOIN                       dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN                       dbo.tbldefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tbldefCombinitions.combinition_id ON                        dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN                       dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID INNER JOIN                       dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  WHERE     (dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(shop_id) + "') AND (dbo.tblProductionInventory.Batch_No = '" + BatchNo + "') AND   (dbo.tblProductionInventory.batch_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "') AND  (dbo.tblDefProductPrice.end_date IS NULL) ") : ("SELECT   dbo.tblProductionInventory.transaction_date, dbo.tblProductionInventory.Product_Item_ID, dbo.tblProductItem.product_id AS Product_Id,                       dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + tbldefCombinitions.field_code AS Product,                        dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size],                        dbo.tbldefCombinitions.field_name AS [Color], dbo.tblproductioninventory.price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS RPrice, dbo.tblProductionInventory.Gross_Unit_Price AS [Rate], dbo.tblProductionInventory.Purchase_qty AS [Return Qty],             (  isNULL(dbo.tblProductionInventory.Purchase_qty, 0 ) * ( isNULL(dbo.tblProductionInventory.Gross_Unit_Price, 0) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0))) AS [Return Amount],            dbo.tblDefSizes.size_id AS Size_ID, dbo.tbldefCombinitions.combinition_id AS [Color ID], isNULL(dbo.tblProductionInventory.Purchase_qty, 0 ) * isNULL(dbo.tblProductionInventory.Purchase_factor, 0 )  as [Unit Qty] ,                      dbo.tblProductionInventory.Comments, dbo.tblDefProducts.Product_number, dbo.tblDefSizes.field_code As [Size Code], dbo.tbldefCombinitions.field_code AS [Color Code], dbo.tblDefProducts.Cost_Type AS CostType, 0 AS IsUserDefine,                       dbo.tblProductionInventory.pro_Weight, 'Delete' AS [Delete],             dbo.tblProductionInventory.product_batch_no, dbo.tblProductionInventory.expiry_date,                       dbo.tblProductionInventory.product_ref_no, dbo.tblProductionInventory.Product_distcount AS Discount,                        dbo.tblProductionInventory.Product_Sampling, dbo.tblProductionInventory.Product_scheme, dbo.tblProductionInventory.Purchase_factor AS Factor,                        dbo.tblProductionInventory.Purchase_Unit AS Unit, dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.Sale_Tax,              dbo.tblProductionInventory.Product_Discount_amount, dbo.tblProductionInventory.Sale_Tax_Amount,                       ISNULL(dbo.tblProductionInventory.Tax_At_Retail_Price, 0) AS Tax_At_Retail_Price                , (dbo.tblProductionInventory.Gross_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [N Rate] FROM         dbo.tblDefSizes INNER JOIN                       dbo.tblDefProducts INNER JOIN                       dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN                       dbo.tbldefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tbldefCombinitions.combinition_id ON                        dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN                       dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID INNER JOIN                       dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  WHERE      (dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(shop_id) + "') AND (dbo.tblProductionInventory.Batch_No = '" + BatchNo + "') AND   (dbo.tblProductionInventory.batch_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "') AND  (dbo.tblDefProductPrice.end_date IS NULL) "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns.Add("BatchDetails", typeof(bool)).SetOrdinal(checked(dataTable.Columns.IndexOf("pro_weight") + 1));
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDetail(DataTable dtDetail, DateTime dtDate, int shop_id, bool isPackQty)
	{
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmPurchaseReturn", dtDetail.Rows.Count, "Gathering Product Weighted Price..");
			DataTable dataTable = default(DataTable);
			foreach (DataRow row in dtDetail.Rows)
			{
				DataTable detail = GetDetail(row["Productcode"].ToString(), checked((int)Math.Round(Conversion.Val(row["product_item_id"].ToString()))), row["product_id"].ToString(), row["size_code"].ToString(), row["Combinition_code"].ToString(), dtDate, shop_id, isPackQty, 0, "", new decimal(Conversion.Val(row["Quantity"].ToString())));
				if (dataTable == null)
				{
					dataTable = detail.Copy();
				}
				else
				{
					dataTable.ImportRow(detail.Rows[0]);
				}
			}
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
			frmProgressBar_Dynamic2.Dispose();
		}
	}

	public object GetSKUInformation(int ProductItemId)
	{
		try
		{
			string selectCommandText = "Select p.Product_id , product_code, (pit.product_item_id) as product_item_id, s.field_code as size_code, c.field_code as combination_code  from tblproductitem pit inner join tbldefproducts p on p.Product_id = pit.Product_id  inner join tbldefsizes s on s.size_id = pit.size_id inner join tblDefCombinitions c on c.combinition_id = pit.combinition_id  where product_item_id = " + Conversions.ToString(ProductItemId);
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

	public DataTable GetDetail(string SKU, int product_item_id, string product_id, string size_code, string color_code, DateTime dtDate, int shop_id, bool isPackQty, int invoice_no = 0, string strCondition = "", decimal Qty = 1m)
	{
		double num = 0.0;
		double num2 = 1.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		bool flag = false;
		double num8 = 0.0;
		double num9 = 0.0;
		try
		{
			string commandText;
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				DataTable dataTable = new DataTable();
				dataTable = new DALReports().GetDataTable("select * from tblProductionInventory where shop_id = " + Conversions.ToString(shop_id) + " and Product_Item_ID = " + Conversions.ToString(product_item_id) + " ");
				commandText = ((dataTable.Rows.Count != 0) ? ("SELECT   top 1   ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1) AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) as [Other Cost] ,ISNULL( Product_Unit_Price ,0) as [Net Cost PU],   ISNULL(Product_Discount_amount, 0)/ ISNULL(Purchase_factor, 1) AS Product_Discount_amount, ISNULL(Sale_tax_amount,0)/ ISNULL(Purchase_factor, 1) As Sale_tax_amount  FROM         tblProductionInventory   WHERE     production_inventory_id = ( select top 1 production_inventory_id   FROM         tblProductionInventory  p Inner join tblsupplierinvoice s on p.batch_no = s.batch_no  and p.shop_id = s.shop_id   WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "') )  order by invoice_date desc )   AND Product_Item_ID = " + Conversions.ToString(product_item_id)) : ("SELECT  top 1  ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as [Other Cost] ,ISNULL( Product_Unit_Price ,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as [Net Cost PU],   ISNULL(Product_Discount_amount, 0)/ ISNULL(Purchase_factor, 1 ) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  AS Product_Discount_amount, ISNULL(Sale_tax_amount,0)/ ISNULL(Purchase_factor, 1) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  As Sale_tax_amount  FROM         tblProductionInventory   WHERE     production_inventory_id = (  select top 1 production_inventory_id   FROM         tblProductionInventory  p Inner join tblsupplierinvoice s on p.batch_no = s.batch_no  and p.shop_id = s.shop_id  WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "'))   order by invoice_date desc  ) AND Product_Item_ID = " + Conversions.ToString(product_item_id)));
			}
			else
			{
				commandText = "SELECT top 1   ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1)  AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) as [Other Cost] ,ISNULL( Product_Unit_Price ,0) as [Net Cost PU],   ISNULL(Product_Discount_amount, 0)/ ISNULL(Purchase_factor, 1) AS Product_Discount_amount, ISNULL(Sale_tax_amount,0)/ ISNULL(Purchase_factor, 1) As Sale_tax_amount  FROM         tblProductionInventory   WHERE     production_inventory_id = (                                         SELECT   top 1 production_inventory_id   FROM         tblProductionInventory  p Inner join tblsupplierinvoice s on p.batch_no = s.batch_no  and p.shop_id = s.shop_id   WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "'))  order by invoice_date desc ) AND Product_Item_ID = " + Conversions.ToString(product_item_id);
			}
			double num10;
			double num11;
			double num12;
			double num13;
			double num14;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					num6 = Conversions.ToDouble(sqlDataReader["Gross_Unit_Price"]);
					num8 = Conversions.ToDouble(sqlDataReader["Other Cost"]);
					num9 = Conversions.ToDouble(sqlDataReader["Net Cost PU"]);
					num10 = Conversions.ToDouble(sqlDataReader["Product_Discount_amount"]);
					num11 = Conversions.ToDouble(sqlDataReader["Sale_tax_amount"]);
					num12 = num10 / num6 * 100.0;
					if (double.IsNaN(num12) | double.IsInfinity(num12))
					{
						num12 = 0.0;
					}
					num13 = num11 / (num6 - num10) * 100.0;
					if (double.IsNaN(num13) | double.IsInfinity(num13))
					{
						num13 = 0.0;
					}
					num14 = num6 - num10 + num11;
				}
				else
				{
					num6 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     Isnull(Avg_Cost_Price,0) as Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ")  ") : ("SELECT     Isnull(Avg_Cost_Price,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ")  "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
					num8 = 0.0;
					num9 = 0.0;
					num10 = 0.0;
					num11 = 0.0;
					num12 = 0.0;
					num13 = 0.0;
					num14 = num6 - num10 + num11;
				}
			}
			double num15 = num2 - num3;
			double num16 = num15;
			if (num15 < 0.0)
			{
				num15 = 0.0;
			}
			commandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     dbo.tblDefProducts.Pur_Con_factor AS QtyPerUnit, dbo.tblDefProductPrice.product_price AS R_Price,                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS STPercent,                           dbo.tblDefProducts.Tax_At_Retail_Price AS Tax_At_Retail_Price, tblDefProducts.Cost_Type, tblDefProducts.Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(product_item_id) + " AND dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy/MM/dd") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy/MM/dd") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)") : ("SELECT     dbo.tblDefProducts.Pur_Con_factor AS QtyPerUnit, dbo.tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS R_Price,                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS STPercent,                           dbo.tblDefProducts.Tax_At_Retail_Price AS Tax_At_Retail_Price, tblDefProducts.Cost_Type, tblDefProducts.Average_Cost * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(product_item_id) + " AND dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy/MM/dd") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy/MM/dd") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)"));
			DataTable dataTable2 = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable2);
			double num17 = default(double);
			double num18 = default(double);
			if (dataTable2.Rows.Count > 0)
			{
				num17 = (((Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["QtyPerUnit"])) || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable2.Rows[0]["QtyPerUnit"], 0, TextCompare: true)) && 0 == 0) ? 1.0 : Conversions.ToDouble(dataTable2.Rows[0]["QtyPerUnit"]));
				if (!isPackQty)
				{
					num17 = 1.0;
				}
				num18 = num15 * num17;
				double num19 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[0]["R_Price"], num17));
				double num20 = 0.0;
				double num21 = num6 * num20 / 100.0;
				num6 *= num17;
				num10 *= num17;
				num11 *= num17;
				double num22;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Tax_At_Retail_Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Tax_At_Retail_Price"])), true, TextCompare: true))
				{
					num22 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num19 - num21, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num19 - num21, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[0]["STPercent"], 100)))));
					double num23 = num19 - num21;
					num13 = num23 * 100.0 / (num23 - num11) - 100.0;
					flag = true;
				}
				else
				{
					num22 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num14, dataTable2.Rows[0]["STPercent"]), 100));
				}
				num7 = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["STPercent"]));
				if (num11 == 0.0)
				{
					num11 = num22;
					num13 = num7;
				}
				num14 = num6 - num10 + num11;
				double num24 = num15 + num5;
				if (num24 > 0.0)
				{
					num4 = num14 / num17 * num15 / num24;
				}
				double num25 = num15 * num14;
			}
			commandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" SELECT     TOP 100 PERCENT GetDate() AS transaction_date, y.product_item_id AS [Product_Item_Id], y.product_id AS [Product_Id], '" + SKU + "' as Product, y.product_name [Product Name], y.field_code AS [Size], z.field_name AS [Color], y.product_price AS [RPrice], Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num6) + ") AS Rate,  Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(Qty) + ") AS [Return Qty],  Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num14 * Convert.ToDouble(Qty)) + ") AS [Return Amount], y.Size_ID AS [Size_ID], z.combinition_id AS [Color_ID], Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num17 * Convert.ToDouble(Qty)) + " ) as [Unit Qty]   ,'' AS Comments ,y.Product_number AS [Product Number], y.field_code AS [Size Code],   z.field_code AS [Color Code], y.CostType AS [Cost Type], y.IsUserDefine, 0 AS pro_weight , 'Delete' AS [Delete],  '' AS product_batch_no, '2050-12-12' AS expiry_date,  '' AS product_ref_no, Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num12) + ") AS Discount,   0 AS Product_Sampling, 0 AS Product_scheme, " + Conversions.ToString(num17) + " AS Factor,   '' AS Unit, 0 AS Purchase_qty, Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num13) + " ) AS Sale_Tax,  Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num10) + " ) AS Product_Discount_amount, Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num11) + ") AS Sale_Tax_Amount,  '" + Conversions.ToString(flag) + "' AS Tax_At_Retail_Price ,Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num14) + ") AS [N Rate]  FROM         (SELECT     tblDefProducts.status, Cost_type AS CostType, IsUserDefine, tblProductItem.product_item_id, tblDefProducts.product_id, tblDefProducts.Product_number,                  tblProductItem.Size_ID, tblDefSizes.field_name, tblDefSizes.field_code, tblDefCombinitions.field_code AS color_code,  tblProductItem.Combinition_ID, tblDefProductPrice.product_price,             tblDefProductPrice.end_date, tblDefProductPrice.start_date,  tblDefProducts.item_name AS product_name   FROM          tblDefProducts INNER JOIN                 tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                 tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN                 tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                 tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id   WHERE      tblDefProducts.product_id = '" + product_id + "' ) y INNER JOIN   (SELECT     combinition_id, field_code, field_name   FROM         dbo.tblDefCombinitions WHERE     (combinition_id IN (SELECT DISTINCT combinition_id  FROM tblProductItem   WHERE      product_id = " + product_id + "))) z ON y.color_code = z.field_code   WHERE     (y.field_code = '" + size_code + "') AND (z.field_code = '" + color_code + "') And    ((convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) <= End_date and end_date is not null)      OR (convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and End_Date is null)) And y.status=1 ORDER BY y.end_date DESC ") : (" SELECT     TOP 100 PERCENT GetDate() AS transaction_date, y.product_item_id AS [Product_Item_Id], y.product_id AS [Product_Id], '" + SKU + "' as Product, y.product_name [Product Name], y.field_code AS [Size], z.field_name AS [Color], y.product_price AS [RPrice], Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num6) + ") AS Rate, Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(Qty) + ") AS [Return Qty],  Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num14 * Convert.ToDouble(Qty)) + ") AS [Return Amount], y.Size_ID AS [Size_ID], z.combinition_id AS [Color_ID],Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(num17 * Convert.ToDouble(Qty)) + " ) as [Unit Qty]   , '' AS Comments ,y.Product_number AS [Product Number], y.field_code AS [Size Code],   z.field_code AS [Color Code], y.CostType AS [Cost Type], y.IsUserDefine, 0 AS pro_weight , 'Delete' AS [Delete],  '' AS product_batch_no, '2050-12-12' AS expiry_date,  '' AS product_ref_no, Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num12) + ") AS Discount,   0 AS Product_Sampling, 0 AS Product_scheme, " + Conversions.ToString(num17) + " AS Factor,   " + Conversions.ToString(num18) + " AS Unit, 0 AS Purchase_qty, Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num13) + ") AS Sale_Tax,  Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num10) + ") AS Product_Discount_amount, Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num11) + ") AS Sale_Tax_Amount,  '" + Conversions.ToString(flag) + "' AS Tax_At_Retail_Price ,Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num14) + ") AS [N Rate]  FROM         (SELECT     tblDefProducts.status, Cost_type AS CostType, IsUserDefine, tblProductItem.product_item_id, tblDefProducts.product_id, tblDefProducts.Product_number,                  tblProductItem.Size_ID, tblDefSizes.field_name, tblDefSizes.field_code, tblDefCombinitions.field_code AS color_code,  tblProductItem.Combinition_ID, tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " product_price,             tblDefProductPrice.end_date, tblDefProductPrice.start_date,  tblDefProducts.item_name AS product_name   FROM          tblDefProducts INNER JOIN                 tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                 tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN                 tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                 tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id   WHERE      tblDefProducts.product_id = '" + product_id + "' ) y INNER JOIN   (SELECT     combinition_id, field_code, field_name   FROM         dbo.tblDefCombinitions WHERE     (combinition_id IN (SELECT DISTINCT combinition_id  FROM tblProductItem   WHERE      product_id = " + product_id + "))) z ON y.color_code = z.field_code   WHERE     (y.field_code = '" + size_code + "') AND (z.field_code = '" + color_code + "') And    ((convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) <= End_date and end_date is not null)      OR (convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and End_Date is null)) And y.status=1 ORDER BY y.end_date DESC "));
			sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			DataTable dataTable3 = new DataTable();
			sqlDataAdapter.Fill(dataTable3);
			dataTable3.Columns.Add("BatchDetails", typeof(bool)).SetOrdinal(checked(dataTable3.Columns.IndexOf("pro_weight") + 1));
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

	public double GetRecord(int ShopID, double BatchNo, SqlTransaction Trans)
	{
		double result = default(double);
		try
		{
			string commandText = " Select SUM(abs (case when(dbo.tblProductionInventory.Purchase_qty is null or  dbo.tblProductionInventory.Purchase_qty = 0)  then convert(numeric(12, 4), dbo.tblProductionInventory.transfer_quantity  / case when( dbo.tblproductioninventory.Purchase_factor is null   or dbo.tblproductioninventory.Purchase_factor = 0) then 1   else dbo.tblproductioninventory.Purchase_factor end)  else  convert(numeric(12, 4), dbo.tblProductionInventory.transfer_quantity /  case when( dbo.tblproductioninventory.Purchase_factor is null  or dbo.tblproductioninventory.Purchase_factor = 0) then 1  else dbo.tblproductioninventory.Purchase_factor end) end)   * (isNULL(dbo.tblProductionInventory.Gross_Unit_Price,  dbo.tblProductionInventory.product_unit_price) -  isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)))  from tblProductionInventory  WHERE (dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(ShopID) + "')  AND (dbo.tblProductionInventory.Batch_No = '" + Conversions.ToString(BatchNo) + "') AND  (dbo.tblProductionInventory.batch_type = '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "')";
			result = Conversions.ToDouble(SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null));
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

	public DataTable RetrieveRecord(int ShopID, double BatchNo, DateTime dtDate)
	{
		try
		{
			string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: true) != 0) ? " case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else dbo.tblDefProducts.Product_number end " : " dbo.tblDefProducts.Product_number ");
			string selectCommandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     dbo.tblProductionInventory.transaction_date, dbo.tblProductionInventory.Product_Item_ID, dbo.tblProductItem.Product_ID,  " + text + " AS Product,   dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS Color,   dbo.tblproductioninventory.price AS RPrice, isnull (dbo.tblProductionInventory.Gross_Unit_Price , dbo.tblProductionInventory.product_unit_price) AS Rate,    ABS( case when ( dbo.tblProductionInventory.Purchase_qty is null or dbo.tblProductionInventory.Purchase_qty = 0 ) then    convert(numeric(12, 4),dbo.tblProductionInventory.transfer_quantity / case when( dbo.tblproductioninventory.Purchase_factor is null  or dbo.tblproductioninventory.Purchase_factor = 0) then 1  else dbo.tblproductioninventory.Purchase_factor end) else dbo.tblProductionInventory.Purchase_qty end  ) AS [Return Qty],   abs (case when(dbo.tblProductionInventory.Purchase_qty is null or dbo.tblProductionInventory.Purchase_qty = 0)  then convert(numeric(12, 4), dbo.tblProductionInventory.transfer_quantity / case when( dbo.tblproductioninventory.Purchase_factor is null  or dbo.tblproductioninventory.Purchase_factor = 0) then 1  else dbo.tblproductioninventory.Purchase_factor end)  else convert(numeric(12, 4), dbo.tblProductionInventory.transfer_quantity / case when( dbo.tblproductioninventory.Purchase_factor is null  or dbo.tblproductioninventory.Purchase_factor = 0) then 1  else dbo.tblproductioninventory.Purchase_factor end) end)   * (isNULL(dbo.tblProductionInventory.Gross_Unit_Price, dbo.tblProductionInventory.product_unit_price) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [Return Amount], dbo.tblDefSizes.size_id AS Size_ID,   dbo.tblDefCombinitions.combinition_id AS Color_ID, abs (isNULL ( dbo.tblProductionInventory.transfer_quantity, 0))    as  [Unit Qty]  ,  dbo.tblProductionInventory.Comments, dbo.tblDefProducts.Product_number AS [Product Number],   dbo.tblDefSizes.field_code AS [Size Code], dbo.tblDefCombinitions.field_code AS [Color Code], dbo.tblDefProducts.Cost_Type AS CostType,   0 AS IsUserDefine, ABS(ISNULL(dbo.tblProductionInventory.pro_Weight, 0)) AS pro_Weight, 'Batch Detail' as [Batch Detail], 'Delete' AS [Delete],   dbo.tblProductionInventory.product_batch_no, dbo.tblProductionInventory.expiry_date, dbo.tblProductionInventory.product_ref_no,  dbo.tblProductionInventory.Product_distcount AS Discount, dbo.tblProductionInventory.Product_Sampling, dbo.tblProductionInventory.Product_scheme,   dbo.tblProductionInventory.Purchase_factor AS Factor, dbo.tblProductionInventory.Purchase_Unit AS Unit, dbo.tblProductionInventory.Purchase_qty,   dbo.tblProductionInventory.Sale_Tax, dbo.tblProductionInventory.Product_Discount_amount, dbo.tblProductionInventory.Sale_Tax_Amount,  ISNULL(dbo.tblProductionInventory.Tax_At_Retail_Price, 0) AS Tax_At_Retail_Price  , (isnull (dbo.tblProductionInventory.Gross_Unit_Price , isnull(dbo.tblProductionInventory.product_unit_price,0)) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [N Rate] FROM         dbo.tblDefSizes INNER JOIN  dbo.tblDefProducts INNER JOIN  dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN  dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id ON   dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN  dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE (dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(ShopID) + "') AND (dbo.tblProductionInventory.Batch_No = '" + Conversions.ToString(BatchNo) + "') AND   (dbo.tblProductionInventory.batch_type = '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "') And    ((convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) <= End_date and end_date is not null)      OR (convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and End_Date is null )) ") : ("SELECT     dbo.tblProductionInventory.transaction_date, dbo.tblProductionInventory.Product_Item_ID, dbo.tblProductItem.Product_ID,  " + text + " AS Product,   dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS Color,   dbo.tblproductioninventory.price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS RPrice, dbo.tblProductionInventory.Gross_Unit_Price AS Rate,    ABS( case when ( dbo.tblProductionInventory.Purchase_qty is null or  dbo.tblProductionInventory.Purchase_qty = 0 ) then  Convert(numeric(12, 4), dbo.tblProductionInventory.transfer_quantity / case when( dbo.tblproductioninventory.Purchase_factor is null  or dbo.tblproductioninventory.Purchase_factor = 0) then 1  else dbo.tblproductioninventory.Purchase_factor end)  else dbo.tblProductionInventory.Purchase_qty end  ) AS [Return Qty],   abs (case when(dbo.tblProductionInventory.Purchase_qty is null or  dbo.tblProductionInventory.Purchase_qty = 0)  then convert(numeric(12, 4), dbo.tblProductionInventory.transfer_quantity / case when( dbo.tblproductioninventory.Purchase_factor is null  or dbo.tblproductioninventory.Purchase_factor = 0) then 1  else dbo.tblproductioninventory.Purchase_factor end) else convert(numeric(12, 4), dbo.tblProductionInventory.transfer_quantity / case when( dbo.tblproductioninventory.Purchase_factor is null  or dbo.tblproductioninventory.Purchase_factor = 0) then 1  else dbo.tblproductioninventory.Purchase_factor end) end)   * (isNULL(dbo.tblProductionInventory.Gross_Unit_Price, 0) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [Return Amount], dbo.tblDefSizes.size_id AS Size_ID,   dbo.tblDefCombinitions.combinition_id AS Color_ID, abs(isNULL(dbo.tblProductionInventory.transfer_quantity,0 )) as  [Unit Qty] , dbo.tblProductionInventory.Comments, dbo.tblDefProducts.Product_number AS [Product Number],   dbo.tblDefSizes.field_code AS [Size Code], dbo.tblDefCombinitions.field_code AS [Color Code], dbo.tblDefProducts.Cost_Type AS CostType,   0 AS IsUserDefine, ABS(ISNULL(dbo.tblProductionInventory.pro_Weight, 0)) AS pro_Weight,'Batch Detail' as [Batch Detail], 'Delete' AS [Delete],   dbo.tblProductionInventory.product_batch_no, dbo.tblProductionInventory.expiry_date, dbo.tblProductionInventory.product_ref_no,  dbo.tblProductionInventory.Product_distcount AS Discount, dbo.tblProductionInventory.Product_Sampling, dbo.tblProductionInventory.Product_scheme,   dbo.tblProductionInventory.Purchase_factor AS Factor, dbo.tblProductionInventory.Purchase_Unit AS Unit, dbo.tblProductionInventory.Purchase_qty,   dbo.tblProductionInventory.Sale_Tax, dbo.tblProductionInventory.Product_Discount_amount, dbo.tblProductionInventory.Sale_Tax_Amount,  ISNULL(dbo.tblProductionInventory.Tax_At_Retail_Price, 0) AS Tax_At_Retail_Price  , (isnull (dbo.tblProductionInventory.Gross_Unit_Price , isnull(dbo.tblProductionInventory.product_unit_price,0)) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [N Rate] FROM         dbo.tblDefSizes INNER JOIN  dbo.tblDefProducts INNER JOIN  dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN  dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id ON   dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN  dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE (dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(ShopID) + "') AND (dbo.tblProductionInventory.Batch_No = '" + Conversions.ToString(BatchNo) + "') AND   (dbo.tblProductionInventory.batch_type = '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "') And    ((convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) <= End_date and end_date is not null)      OR (convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and End_Date is null )) "));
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

	public DataTable RetrieveRecord_Matrix(int ShopID, double BatchNo, bool blnMatrix = false)
	{
		try
		{
			string text = ((!blnMatrix) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" dbo.tblDefProducts.Product_number ", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "", "+ '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code"))) : " dbo.tblDefProducts.Product_number ");
			string selectCommandText = "SELECT     dbo.tblProductionInventory.transaction_date, dbo.tblProductionInventory.Product_Item_ID, dbo.tblDefProducts.product_id,                        " + text + " AS Product,                        dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS Color,                       isNULL(dbo.tblProductionInventory.Purchase_Unit, 'Pcs') AS Unit, dbo.tblproductioninventory.price AS [R Price],                        isNULL(dbo.tblProductionInventory.Purchase_factor, 1) AS [Qty/Unit],                        dbo.tblproductioninventory.price * isNULL(dbo.tblProductionInventory.Purchase_factor, 1) AS [RP Unit],                        dbo.tblProductionInventory.Product_Unit_Price  AS Rate,                       dbo.tblProductionInventory.Product_distcount AS [Disc%],                        dbo.tblProductionInventory.Product_Discount_amount   AS [Disc Amt],                       dbo.tblProductionInventory.Sale_Tax AS [ST%],                        dbo.tblProductionInventory.Sale_Tax_Amount   AS [ST Amt],                        (dbo.tblProductionInventory.Product_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [N Rate],                        IsNULL(Total_Expanse_PerUnit, 0 ) as [Other Cost] ,                        ( (dbo.tblProductionInventory.Gross_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) + IsNULL(Total_Expanse_PerUnit, 0 ) ) as [Net Cost PU],  1 AS [Order Qty],                        0 AS [Received Qty], 1 AS [Balance Qty], ABS(case when (tblProductionInventory.Purchase_qty is null or tblProductionInventory.Purchase_qty = 0) then  tblProductionInventory.transfer_quantity else tblProductionInventory.Purchase_qty end) AS [Pack Qty],                        (isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) * (isNULL(dbo.tblProductionInventory.Product_Unit_Price, 0) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)))                        AS [Total Amt], dbo.tblProductionInventory.Product_Sampling AS Sampling, dbo.tblProductionInventory.Product_scheme AS Scheme,                        dbo.tblProductionInventory.Product_Sampling + dbo.tblProductionInventory.Product_scheme AS FOC,                                                 (isNULL(dbo.tblProductionInventory.Purchase_factor, 1)) + isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) AS [Total Qty],                        tblProductionInventory.Product_Unit_Price  AS [Cost Price],                        dbo.tblProductionInventory.transfer_quantity AS [Unit Qty], dbo.tblProductionInventory.product_batch_no AS [Product Batch No],  Convert(varchar(10), dbo.tblProductionInventory.expiry_date, 103) AS [Expiry Date],  dbo.tblProductionInventory.comments AS Comments, 'Delete' AS [Delete],                        dbo.tblProductionInventory.product_ref_no AS [FOC Qty], dbo.tblDefProducts.Cost_Type AS [Product Cost Type],                        ISNULL(dbo.tblProductionInventory.Tax_At_Retail_Price, 0) AS [Tax At Retail Price], dbo.tblProductionInventory.pro_Weight AS [Count]  FROM         dbo.tblDefSizes INNER JOIN                       dbo.tblDefProducts INNER JOIN                       dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN                       dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id ON                        dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN                       dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID INNER JOIN                       dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  WHERE       (dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(ShopID) + "') AND (dbo.tblProductionInventory.Batch_No = '" + Conversions.ToString(BatchNo) + "') AND                        (dbo.tblDefProductPrice.end_date IS NULL) and tblproductioninventory.Batch_Type = '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "'";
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

	public static DataTable GetInvoiceDetail(string InvoiceNo, int SupplierID, int shopid)
	{
		DataTable dataTable = new DataTable();
		try
		{
			string selectCommandText = "select invoice_id, invoice_no, invoice_amount ,invoice_date, batch_no,adjustment_amount from tblSupplierInvoice where invoice_no='" + InvoiceNo.Replace("'", "''") + "' and  (supplier_id= '" + Conversions.ToString(SupplierID) + " ') and  (shop_id= '" + Conversions.ToString(shopid) + " ') ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable2 = new DataTable();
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

	public DataTable GetInvoices(int Supplier_ID, int ShopID, string Type = "")
	{
		try
		{
			string selectCommandText;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Type, "", TextCompare: true) == 0)
			{
				string left = string.Concat(string.Concat(string.Concat(" select invoice_id, invoice_no, invoice_amount,invoice_date,adjustment_amount from tblSupplierInvoice  where supplier_id = '" + Conversions.ToString(Supplier_ID), "' and shop_id = '"), Conversions.ToString(ShopID)), "' AND (invoice_date > CONVERT(DATETIME, '");
				object instance = CommonDAL.LastClosingSupplier(Supplier_ID);
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrInsertionDateFormat) };
				object[] arguments = array;
				bool[] array2 = new bool[1] { true };
				object right = NewLateBinding.LateGet(instance, null, "ToString", arguments, null, null, array2);
				if (array2[0])
				{
					global::Utility.Utility.gstrInsertionDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
				}
				selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left, right), "', 102)) "));
			}
			else
			{
				string left2 = string.Concat(string.Concat(string.Concat("select S.invoice_id, S.invoice_no, S.invoice_amount, S.invoice_date, S.adjustment_amount from tblSupplierInvoice S  Inner join (SELECT COUNT(Distinct Products.line_item_id) AS LineItemID, Supp_Inv.invoice_id  FROM tblProductionInventory AS Production INNER JOIN  tblProductItem AS Prd_Item ON Production.Product_Item_ID = Prd_Item.Product_Item_ID INNER JOIN  tblDefProducts AS Products ON Prd_Item.Product_ID = Products.product_id INNER JOIN  tblSupplierInvoice AS Supp_Inv ON Production.shop_id = Supp_Inv.shop_id AND Production.Batch_No = Supp_Inv.batch_no  Where production.batch_type= 'Purchase' and Supp_Inv.Supplier_id = '" + Conversions.ToString(Supplier_ID), "' and Supp_Inv.shop_id = '"), Conversions.ToString(ShopID)), "' AND (Supp_Inv.invoice_date > CONVERT(DATETIME, '");
				object instance2 = CommonDAL.LastClosingSupplier(Supplier_ID);
				object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrInsertionDateFormat) };
				bool[] array4 = new bool[1] { true };
				object right2 = NewLateBinding.LateGet(instance2, null, "ToString", array3, null, null, array4);
				if (array4[0])
				{
					global::Utility.Utility.gstrInsertionDateFormat = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				object left3 = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left2, right2), "', 102)) "), " GROUP BY  Supp_Inv.invoice_id having COUNT(Distinct Products.line_item_id) = 1) LineItemCount on S.Invoice_ID = LineItemCount.invoice_id "), " where s.invoice_no <> 'ClosingInv' and S.supplier_id = '"), Supplier_ID), "' and S.shop_id = '"), ShopID), "' AND (s.invoice_date > CONVERT(DATETIME, '");
				object instance3 = CommonDAL.LastClosingSupplier(Supplier_ID);
				object[] array5 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrInsertionDateFormat) };
				object[] arguments2 = array5;
				bool[] array2 = new bool[1] { true };
				object right3 = NewLateBinding.LateGet(instance3, null, "ToString", arguments2, null, null, array2);
				if (array2[0])
				{
					global::Utility.Utility.gstrInsertionDateFormat = RuntimeHelpers.GetObjectValue(array5[0]);
				}
				selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left3, right3), "', 102)) "));
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString());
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

	private bool funNewGLEntryReturn(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		bool result = default(bool);
		try
		{
			objIntegration = new IntegrationDAL();
			if (objPR.return_amount == 0.0)
			{
				result = true;
				return result;
			}
			objIntegration.strVType = "PV";
			objIntegration.ShopId = objPR.shop_id;
			objIntegration.GLShopCode = objIntegration.funGetShopConfigValue("gl_shop_code");
			objIntegration.VoucherDate = objPR.return_date;
			objIntegration.DueDate = objPR.return_date;
			objIntegration.Mode = "Save";
			objIntegration.Comments = "Purchase Return No: " + objPR.return_no.Replace("'", "''") + ", Description: " + objPR.comments;
			if (!objIntegration.funSaveVoucherMaster(trans))
			{
				result = false;
				return result;
			}
			if (!funDetailInsertionReturn(objPR, trans))
			{
				result = false;
				return result;
			}
			ActivityLog activityLog = new ActivityLog();
			objIntegration.strCompleteVoucher = objIntegration.strVoucherMaster + objIntegration.strEachVoucherDetail;
			activityLog.TableName = "tblGlVoucher";
			activityLog.SQL = objIntegration.strCompleteVoucher;
			activityLog.ShopID = objPR.shop_id;
			activityLog.SQLType = "INSERT";
			activityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(activityLog, trans);
			objIntegration.strVoucherMaster = "";
			objIntegration.strEachVoucherDetail = "";
			objIntegration.strCompleteVoucher = "";
			if (!objIntegration.Update_SuppPurRet(trans, objPR.return_id, FormName))
			{
				result = false;
				return result;
			}
			result = true;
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

	private bool funDetailInsertionReturn(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		int num = 0;
		string text = string.Empty;
		double num2 = 0.0;
		double num3 = 0.0;
		checked
		{
			try
			{
				int num4 = objIntegration.funGetSupplierID(trans, objPR.supplier_id);
				int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account"), out var result);
				if (num4 <= 0)
				{
					Interaction.MsgBox("GL Supplier Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				objIntegration.dtlCode = Conversions.ToString(num4);
				objIntegration.dr_Amount = Math.Abs(objPR.return_amount);
				objIntegration.cr_Amount = 0.0;
				if (objPR.comments.Trim().Length > 0)
				{
					objIntegration.Comments = objPR.comments.Trim().Replace("'", "''") + ",PR#: " + objPR.return_no.Replace("'", "''");
				}
				else
				{
					objIntegration.Comments = "PR#:" + objPR.return_no.Replace("'", "''");
				}
				objIntegration.Mode = "Save";
				num2 += objIntegration.dr_Amount;
				if (!objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "False", TextCompare: true) == 0)
				{
					double num5 = objIntegration.funGetStockValue(trans, objPR.return_batchno);
					objIntegration.dtlCode = Conversions.ToString(result);
					objIntegration.dr_Amount = 0.0;
					objIntegration.cr_Amount = Math.Abs(objPR.return_amount);
					if (objPR.comments.Trim().Length > 0)
					{
						objIntegration.Comments = objPR.comments.Trim().Replace("'", "''") + ",PR#: " + objPR.return_no.Replace("'", "''");
					}
					else
					{
						objIntegration.Comments = "PR#:" + objPR.return_no.Replace("'", "''");
					}
					objIntegration.Mode = "Save";
					num3 += objIntegration.cr_Amount;
					if (!objIntegration.funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					int num6 = 0;
					int num7 = 0;
					num = 0;
					foreach (ProductionInventory item in objPR.lstProInventory)
					{
						num6 = GetLineItem(trans, item.Product_Item_ID);
						text = text + "," + Conversions.ToString(num6);
					}
					text = Strings.Right(text, Strings.Len(text) - 1);
					string[] array = Strings.Split(text, ",", -1, CompareMethod.Text);
					ArrayList arrayList = new ArrayList();
					int num8 = array.Length - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num11 = num8;
						if (num10 > num11)
						{
							break;
						}
						if (!arrayList.Contains(array[num9].Trim()))
						{
							arrayList.Add(array[num9].Trim());
						}
						num9++;
					}
					string[] array2 = new string[arrayList.Count - 1 + 1];
					arrayList.CopyTo(array2);
					int num12 = array2.Length - 1;
					num9 = 0;
					while (true)
					{
						int num13 = num9;
						int num11 = num12;
						if (num13 > num11)
						{
							break;
						}
						num7 = Conversions.ToInteger(array2[num9]);
						double num14 = 0.0;
						foreach (ProductionInventory item2 in objPR.lstProInventory)
						{
							num6 = GetLineItem(trans, item2.Product_Item_ID);
							if (num6 == num7)
							{
								num14 += item2.Purchase_qty * item2.Product_Unit_Price;
							}
							objIntegration.dtlCode = Conversions.ToString(Conversion.Val(LItemMapping(trans, num7)));
							objIntegration.dr_Amount = 0.0;
							objIntegration.cr_Amount = Math.Abs(num14);
							if (objPR.comments.Trim().Length > 0)
							{
								objIntegration.Comments = objPR.comments.Trim().Replace("'", "''") + ",PR#: " + objPR.return_no.Replace("'", "''");
							}
							else
							{
								objIntegration.Comments = "PR#:" + objPR.return_no.Replace("'", "''");
							}
							objIntegration.Mode = "Save";
						}
						num3 += objIntegration.cr_Amount;
						if (!objIntegration.funSaveVoucherDetail(trans))
						{
							return false;
						}
						num9++;
					}
				}
				if (Math.Round(num2, global::Utility.Utility.gintAmountRound) != Math.Round(num3, global::Utility.Utility.gintAmountRound))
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

	private bool funUpdateGLEntryReturn(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		try
		{
			objIntegration = new IntegrationDAL();
			proSetVoucherIDs(trans, objPR.return_id, objPR.shop_id);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(m_Voucher_code, "", TextCompare: true) == 0)
			{
				funNewGLEntryReturn(objPR, trans);
				return true;
			}
			objIntegration.Voucher_Code = m_Voucher_code;
			objIntegration.strVType = "PV";
			objIntegration.ShopId = objPR.shop_id;
			objIntegration.GLShopCode = objIntegration.funGetShopConfigValue("gl_shop_code");
			objIntegration.VoucherDate = objPR.return_date;
			objIntegration.DueDate = objPR.return_date;
			objIntegration.Mode = "Update";
			if (!objIntegration.funSaveVoucherMaster(trans))
			{
				return false;
			}
			string text = "";
			text = "Delete from tblGLVoucherDetail Where shop_id=" + Conversions.ToString(objPR.shop_id) + "  and voucher_id in (select voucher_Id from tblglvoucher where voucher_code = '" + m_Voucher_code + "' AND location_id = " + Conversions.ToString(objIntegration.GL_LocID) + ")";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			objPR.ActivityLog.SQL = text;
			objPR.ActivityLog.SQLType = "DELETE";
			objPR.ActivityLog.ShopID = objPR.shop_id;
			objPR.ActivityLog.TableName = "tblGLVoucherDetail";
			objPR.ActivityLog.Source = FormName;
			UtilityDAL.BuildSQLLog(objPR.ActivityLog, trans);
			objIntegration.DetailMode = "Update";
			objIntegration.Voucher_Code = m_Voucher_code;
			if (!funDetailInsertionReturn(objPR, trans))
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

	private void proSetVoucherIDs(SqlTransaction trans, int return_id, int shop_id)
	{
		try
		{
			string commandText = "Select voucher_code as voucher_code  from tblSuppPurchaseReturn where return_id=" + Conversions.ToString(return_id) + " and shop_id=" + Conversions.ToString(shop_id) + "";
			m_Voucher_code = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funDetailUpdationReturn(SuppPurchaseReturn objPR, SqlTransaction trans)
	{
		string text = "";
		DataTable dataTable = new DataTable();
		SqlCommand sqlCommand = new SqlCommand();
		string text2 = string.Empty;
		double num = 0.0;
		double num2 = 0.0;
		checked
		{
			try
			{
				int num3 = objIntegration.funGetSupplierID(trans, objPR.supplier_id);
				int.TryParse(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account"), out var result);
				objIntegration.dtlCode = Conversions.ToString(num3);
				objIntegration.dr_Amount = Math.Abs(objPR.return_amount);
				objIntegration.cr_Amount = 0.0;
				num = objIntegration.dr_Amount;
				if (objPR.comments.Trim().Length > 0)
				{
					objIntegration.Comments = objPR.comments + ",PR#: " + objPR.return_no.Replace("'", "''");
				}
				else
				{
					objIntegration.Comments = "PR#: " + objPR.return_no.Replace("'", "''");
				}
				objIntegration.Mode = "Update";
				if (!objIntegration.funSaveVoucherDetail(trans))
				{
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "False", TextCompare: true) == 0)
				{
					double num4 = objIntegration.funGetStockValue(trans, objPR.return_batchno);
					objIntegration.dtlCode = Conversions.ToString(result);
					objIntegration.dr_Amount = 0.0;
					objIntegration.cr_Amount = Math.Abs(objPR.return_amount);
					if (objPR.comments.Trim().Length > 0)
					{
						objIntegration.Comments = objPR.comments + ",PR#: " + objPR.return_no.Replace("'", "''");
					}
					else
					{
						objIntegration.Comments = "PR#: " + objPR.return_no.Replace("'", "''");
					}
					objIntegration.Mode = "Update";
					num2 = objIntegration.cr_Amount;
					if (Math.Round(num, global::Utility.Utility.gintAmountRound) != Math.Round(num2, global::Utility.Utility.gintAmountRound))
					{
						bool flag = false;
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason, Please try again");
					}
					if (!objIntegration.funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					foreach (ProductionInventory item in objPR.lstProInventory)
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
					int num5 = array.Length - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num8 = num5;
						if (num7 > num8)
						{
							break;
						}
						if (!arrayList.Contains(array[num6].Trim()))
						{
							arrayList.Add(array[num6].Trim());
						}
						num6++;
					}
					string[] array2 = new string[arrayList.Count - 1 + 1];
					arrayList.CopyTo(array2);
					int num9 = array2.Length - 1;
					num6 = 0;
					string commandText;
					while (true)
					{
						int num10 = num6;
						int num8 = num9;
						if (num10 > num8)
						{
							break;
						}
						int num11 = Conversions.ToInteger(array2[num6]);
						double num12 = 0.0;
						foreach (ProductionInventory item2 in objPR.lstProInventory)
						{
							int lineItem = GetLineItem(trans, item2.Product_Item_ID);
							if (lineItem == num11)
							{
								num12 += item2.transfer_quantity * item2.Product_Unit_Price;
							}
						}
						objIntegration.dtlCode = Conversions.ToString(Conversion.Val(LItemMapping(trans, num11)));
						objIntegration.dr_Amount = 0.0;
						objIntegration.cr_Amount = Math.Abs(num12);
						num2 += objIntegration.cr_Amount;
						if (objPR.comments.Trim().Length > 0)
						{
							objIntegration.Comments = objPR.comments + ",PR#: " + objPR.return_no.Replace("'", "''");
						}
						else
						{
							objIntegration.Comments = "PR#: " + objPR.return_no.Replace("'", "''");
						}
						objIntegration.Mode = "Save";
						dataTable = new DataTable();
						commandText = "select * from TblGlVoucherDetail  where  voucher_code=" + m_Voucher_code + " and coa_detail_id =" + objIntegration.dtlCode + "";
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
						num6++;
					}
					if (Math.Round(num, global::Utility.Utility.gintAmountRound) != Math.Round(num2, global::Utility.Utility.gintAmountRound))
					{
						bool flag = false;
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason, Please try again");
					}
					text = Strings.Right(text, Strings.Len(text) - 1);
					text = text + "," + Conversions.ToString(result) + "," + Conversions.ToString(num3);
					commandText = "Delete from tblGLVoucherDetail Where voucher_code = " + m_Voucher_code + " and coa_detail_id not in (" + text + ")";
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					ActivityLog activityLog = new ActivityLog();
					activityLog.TableName = "tblGLVoucherDetail";
					activityLog.SQLType = "DELETE";
					activityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(activityLog, trans);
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

	private bool funDelGLEntryReturn(int return_id, int shop_id, SqlTransaction trans)
	{
		try
		{
			objIntegration = new IntegrationDAL();
			proSetVoucherIDs(trans, return_id, shop_id);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(m_Voucher_code, "", TextCompare: true) == 0)
			{
				return true;
			}
			objIntegration.Voucher_Code = m_Voucher_code;
			objIntegration.ShopId = shop_id;
			if (!objIntegration.funDelDetailEntry(trans, m_Voucher_code))
			{
				return false;
			}
			if (!objIntegration.funDelMasterEntry(trans, m_Voucher_code))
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

	private void SetOldValues(ref ProductionInventory proInv, SqlTransaction trans = null)
	{
		try
		{
			string strSql = "Select isnull(transfer_quantity, 0)  transfer_quantity, isnull(product_ref_no, 0)product_ref_no from tblProductionInventory   where  (batch_no = '" + Conversions.ToString(proInv.Batch_No) + "') and (product_item_id = '" + Conversions.ToString(proInv.Product_Item_ID) + "') and (shop_id = '" + Conversions.ToString(proInv.shop_id) + "')   AND (dbo.tblProductionInventory.batch_type = '" + proInv.batch_type + "') ";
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
	}

	private DateTime GetReturnInvoiceDateTime(SuppPurchaseReturn objPR)
	{
		try
		{
			string commandText = "Select tblSuppPurchaseReturn.return_date AS [Return Date]  FROM tblSuppPurchaseReturn  WHERE tblSuppPurchaseReturn.return_id = " + Conversions.ToString(objPR.return_id) + " AND tblSuppPurchaseReturn.shop_id = " + Conversions.ToString(objPR.shop_id);
			return Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDetailForMatrix(int LineItemID, int Product_Item_ID, DateTime dtDate, int No_Of_Sku, int shop_id, int InvID = 0, string strCondition = "", double Qty = 0.0)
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
				string selectCommandText = "SELECT     dbo.tblProductionInventory.Product_Item_ID FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No Where dbo.tblSupplierInvoice.invoice_id = " + Conversions.ToString(InvID) + " and tblProductionInventory.batch_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "' and tblSupplierInvoice.shop_id = " + Conversions.ToString(shop_id);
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
					if (InvID != 0)
					{
						Product_Item_ID = Conversions.ToInteger(dataTable.Rows[num2]["product_item_id"]);
					}
					dataTable3 = GetResultRow(Product_Item_ID, dtDate, InvID, shop_id, "Matrix");
					if (InvID != 0)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product ID] = ", dataTable3.Rows[0]["product_id"])));
						if ((filterDataFromDataTable.Count != 0) | (filterDataFromDataTable != null))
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
					dataTable3.Columns.Add("Total Amount", typeof(double));
					if (dataTable3.Rows.Count == 0)
					{
						return dataTable3;
					}
					if (InvID == 0)
					{
						dataTable3.Rows[0][columnName] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Qty > 0.0, Qty, 1));
						dataTable3.Rows[0]["Total Quantity"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Qty > 0.0, Qty, 1));
						dataTable3.Rows[0]["Total Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable3.Rows[0]["Rate"], dataTable3.Rows[0]["Total Quantity"]);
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
							dataRow2["Total Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataRow2["Rate"], dataRow2["Total Quantity"]);
							dataRow2["Balance Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Balance Qty"], dataTable3.Rows[0]["Balance Qty"]);
							dataRow2["Order Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Order Qty"], dataTable3.Rows[0]["Order Qty"]);
							dataRow2["Received Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2["Received Qty"], dataTable3.Rows[0]["Received Qty"]);
							flag = true;
							goto IL_069b;
						}
					}
					if (!flag)
					{
						dataTable3.Rows[0][columnName] = RuntimeHelpers.GetObjectValue(dataTable3.Rows[0]["Balance Qty"]);
						dataTable3.Rows[0]["Total Quantity"] = RuntimeHelpers.GetObjectValue(dataTable3.Rows[0]["Balance Qty"]);
						dataTable3.Rows[0]["Total Amount"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable3.Rows[0]["Rate"], dataTable3.Rows[0]["Total Quantity"]);
					}
					if (dataTable2.Rows.Count == 0)
					{
						dataTable2 = dataTable3.Clone();
					}
					DataRow dataRow3 = dataTable2.NewRow();
					dataRow3.ItemArray = dataTable3.Rows[0].ItemArray;
					dataTable2.Rows.Add(dataRow3);
					goto IL_069b;
					IL_069b:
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

	public double GetGRNMatrixOrderQty(int Product_Item_ID, int Inv_ID)
	{
		try
		{
			string commandText = "SELECT isnull(SUM( dbo.tblProductionInventory.Purchase_qty), 0) From dbo.tblProductionInventory INNER JOIN dbo.tblSupplierInvoice ON dbo.tblProductionInventory.shop_id = dbo.tblSupplierInvoice.shop_id AND dbo.tblProductionInventory.Batch_No = dbo.tblSupplierInvoice.batch_no WHERE dbo.tblSupplierInvoice.invoice_id = " + Conversions.ToString(Inv_ID) + " and dbo.tblProductionInventory.Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + " and dbo.tblProductionInventory.batch_type= 'Purchase'";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetPOReceivedQty(int Product_Item_ID, int INV_ID, int shop_id)
	{
		try
		{
			string commandText = "SELECT     ISNULL(SUM(transfer_quantity), 0) AS ReceivedQty FROM         dbo.tblProductionInventory  WHERE Batch_No IN ((SELECT     dbo.tblSuppPurchaseReturn.return_batchno AS Batch_No FROM         dbo.tblSupplierInvoice INNER JOIN                       dbo.tblSuppPurchaseReturn ON dbo.tblSupplierInvoice.invoice_id = dbo.tblSuppPurchaseReturn.invoice_id WHERE     (dbo.tblSupplierInvoice.invoice_id = " + Conversions.ToString(INV_ID) + ") AND (tblSuppPurchaseReturn.Shop_id = " + Conversions.ToString(shop_id) + ") )  UNION   (SELECT     Return_batchno FROM         dbo.tblSuppPurchaseReturn WHERE     (invoice_id = " + Conversions.ToString(INV_ID) + "))) AND (Product_Item_ID IN (" + Conversions.ToString(Product_Item_ID) + ") AND (Shop_id=" + Conversions.ToString(shop_id) + "))  ";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetGRNMatrixRate(int Product_Item_ID, int Inv_ID, int shop_id)
	{
		try
		{
			string commandText = "SELECT dbo.tblProductionInventory.Product_Unit_Price AS Rate FROM dbo.tblProductionInventory INNER JOIN  dbo.tblSupplierInvoice ON dbo.tblProductionInventory.shop_id = dbo.tblSupplierInvoice.shop_id AND  dbo.tblProductionInventory.Batch_No = dbo.tblSupplierInvoice.batch_no WHERE dbo.tblSupplierInvoice.invoice_id = " + Conversions.ToString(Inv_ID) + " and product_item_id = " + Conversions.ToString(Product_Item_ID) + " and dbo.tblProductionInventory.batch_type = 'Purchase'";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetResultRow(int Product_Item_ID, DateTime dtDate, int Inv_ID, int shop_id, string CallingForm = "GRN")
	{
		double num = 1.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		try
		{
			string commandText;
			if (Inv_ID != 0)
			{
				num = GetGRNMatrixOrderQty(Product_Item_ID, Inv_ID);
				num2 = GetPOReceivedQty(Product_Item_ID, Inv_ID, shop_id);
				num2 = 0.0;
				num5 = GetGRNMatrixRate(Product_Item_ID, Inv_ID, shop_id);
			}
			else
			{
				commandText = "SELECT    ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1)  AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) as [Other Cost] ,ISNULL( Product_Unit_Price ,0) as [Net Cost PU]   FROM         tblProductionInventory   WHERE     production_inventory_id = (                                         SELECT    MAX(production_inventory_id)  FROM         tblProductionInventory  WHERE     (Product_Item_ID = " + Conversions.ToString(Product_Item_ID) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "', '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "'))                                      )";
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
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
			double num8 = num - num2;
			double num9 = num8;
			if (num8 < 0.0)
			{
				num8 = 0.0;
			}
			commandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     dbo.tblDefProducts.Pur_Con_factor AS QtyPerUnit, dbo.tblDefProductPrice.product_price AS R_Price,                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS STPercent,                           dbo.tblDefProducts.Tax_At_Retail_Price AS Tax_At_Retail_Price, tblDefProducts.Cost_Type, tblDefProducts.Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND (('" + dtDate.ToString("yyyy/MM/dd") + "' BETWEEN dbo.tblDefProductPrice.start_date AND dbo.tblDefProductPrice.end_date) OR                          (dbo.tblDefProductPrice.end_date IS NULL))") : ("SELECT     dbo.tblDefProducts.Pur_Con_factor AS QtyPerUnit, dbo.tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS R_Price,                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS STPercent,                           dbo.tblDefProducts.Tax_At_Retail_Price AS Tax_At_Retail_Price, tblDefProducts.Cost_Type, tblDefProducts.Average_Cost * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND (('" + dtDate.ToString("yyyy/MM/dd") + "' BETWEEN dbo.tblDefProductPrice.start_date AND dbo.tblDefProductPrice.end_date) OR                          (dbo.tblDefProductPrice.end_date IS NULL))"));
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			double num10 = default(double);
			double num11 = default(double);
			double num12 = default(double);
			double num13 = default(double);
			double num16 = default(double);
			double num15 = default(double);
			double num17 = default(double);
			double num18 = default(double);
			if (dataTable.Rows.Count > 0)
			{
				num10 = (((Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["QtyPerUnit"])) || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable.Rows[0]["QtyPerUnit"], 0, TextCompare: true)) && 0 == 0) ? 1.0 : Conversions.ToDouble(dataTable.Rows[0]["QtyPerUnit"]));
				num11 = num8 * num10;
				num12 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable.Rows[0]["R_Price"], num10));
				num13 = 0.0;
				double num14 = num5 * num13 / 100.0;
				num15 = num5 - num14;
				num16 = ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Tax_At_Retail_Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Tax_At_Retail_Price"])), true, TextCompare: true)) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num15, dataTable.Rows[0]["STPercent"]), 100)) : Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num12 - num14, dataTable.Rows[0]["STPercent"]), 100)));
				num15 += num16;
				num17 = num8 + num4;
				if (num17 > 0.0)
				{
					num3 = num15 * num8 / num17;
				}
				num18 = num8 * num15;
			}
			string text = ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(CallingForm, "Matrix", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: true) == 0))) ? " dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code " : " dbo.tblDefProducts.Product_number ");
			DateTime dateTime = default(DateTime);
			double num19 = default(double);
			commandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     '" + Conversions.ToString(dateTime) + "' AS Transaction_Date, dbo.tblProductItem.Product_Item_ID, dbo.tblDefproducts.product_id, " + text + " AS [Product],                       dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS [Color],                        ISNULL(dbo.cboDiscountTypes.field_name, 'Pcs') AS Unit, dbo.tblDefProductPrice.product_price AS [R Price], " + Conversions.ToString(num10) + " AS [Qty/Unit], " + Conversions.ToString(num12) + " AS [RP Unit], Convert(Numeric(9, 2), " + Conversions.ToString(num5) + ") AS Rate, Convert(Numeric(9, 2), " + Conversions.ToString(num13) + " ) AS [Disc%], Convert(Numeric(9, 2), " + Conversions.ToString(num19) + ")AS [Disc Amt], Convert(Numeric(9, 2), ISNULL(dbo.tblDefProducts.Sale_Tax, 0)) AS [ST%], Convert(Numeric(9, 2), " + Conversions.ToString(num16) + ") AS [ST Amt], Convert(Numeric(9, 2), " + Conversions.ToString(num15) + ") AS [N Rate],                       " + Conversions.ToString(num6) + " as [Other Cost], " + Conversions.ToString(num7) + " as [Net Cost PU],                       " + Conversions.ToString(num) + " AS [Order Qty], " + Conversions.ToString(num2) + " AS [Received Qty], " + Conversions.ToString(num9) + " AS [Balance Qty], Convert(Numeric(9, 2), " + Conversions.ToString(num8) + ") AS [Pack Qty], convert( Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num18) + ") AS [Total Amt], Convert(Numeric(9, 2), 0) AS Sampling, Convert(Numeric(9, 2), 0) AS Scheme,              Convert(Numeric(9, 2), " + Conversions.ToString(num4) + ") AS FOC, Convert(Numeric(9, 2), " + Conversions.ToString(num17) + ") AS [Total Qty], Convert(Numeric(9, 2), " + Conversions.ToString(num3) + ") AS [Cost Price], Convert(Numeric(9, 2), " + Conversions.ToString(num11) + ") AS [Unit Qty], '' AS [Product Batch No], '' AS [Expiry Date], '' AS Comments, 'Delete' AS [Delete],             0 AS [FOC Qty],                       tblDefProducts.Cost_Type AS [Product Cost Type], tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], 0 AS [Count]   FROM         dbo.tblProductItem INNER JOIN                       dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                       dbo.cboDiscountTypes ON dbo.tblDefProducts.Pur_Con_Unit = dbo.cboDiscountTypes.discount_type_id INNER JOIN                       dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                       dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                       dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id   WHERE               dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND (('" + dtDate.ToString("yyyy/MM/dd") + "' BETWEEN dbo.tblDefProductPrice.start_date AND dbo.tblDefProductPrice.end_date) OR                       (dbo.tblDefProductPrice.end_date IS NULL))") : ("SELECT     '" + Conversions.ToString(dateTime) + "' AS Transaction_Date, dbo.tblProductItem.Product_Item_ID, dbo.tblDefproducts.product_id, " + text + " AS [Product],                       dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS [Color],                        ISNULL(dbo.cboDiscountTypes.field_name, 'Pcs') AS Unit, dbo.tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [R Price], " + Conversions.ToString(num10) + " AS [Qty/Unit], " + Conversions.ToString(num12) + " AS [RP Unit], Convert(Numeric(9, 2), " + Conversions.ToString(num5) + ") AS Rate, Convert(Numeric(9, 2), " + Conversions.ToString(num13) + " ) AS [Disc%], Convert(Numeric(9, 2), " + Conversions.ToString(num19) + ")AS [Disc Amt], Convert(Numeric(9, 2), ISNULL(dbo.tblDefProducts.Sale_Tax, 0)) AS [ST%], Convert(Numeric(9, 2), " + Conversions.ToString(num16) + ") AS [ST Amt], Convert(Numeric(9, 2), " + Conversions.ToString(num15) + ") AS [N Rate],                       " + Conversions.ToString(num6) + " as [Other Cost], " + Conversions.ToString(num7) + " as [Net Cost PU],                       " + Conversions.ToString(num) + " AS [Order Qty], " + Conversions.ToString(num2) + " AS [Received Qty], " + Conversions.ToString(num9) + " AS [Balance Qty], Convert(Numeric(9, 2), " + Conversions.ToString(num8) + ") AS [Pack Qty], convert( Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num18) + ") AS [Total Amt], Convert(Numeric(9, 2), 0) AS Sampling, Convert(Numeric(9, 2), 0) AS Scheme,              Convert(Numeric(9, 2), " + Conversions.ToString(num4) + ") AS FOC, Convert(Numeric(9, 2), " + Conversions.ToString(num17) + ") AS [Total Qty], Convert(Numeric(9, 2), " + Conversions.ToString(num3) + ") AS [Cost Price], Convert(Numeric(9, 2), " + Conversions.ToString(num11) + ") AS [Unit Qty], '' AS [Product Batch No], '' AS [Expiry Date], '' AS Comments, 'Delete' AS [Delete],             0 AS [FOC Qty],                       tblDefProducts.Cost_Type AS [Product Cost Type], tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], 0 AS [Count]   FROM         dbo.tblProductItem INNER JOIN                       dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                       dbo.cboDiscountTypes ON dbo.tblDefProducts.Pur_Con_Unit = dbo.cboDiscountTypes.discount_type_id INNER JOIN                       dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                       dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                       dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id   WHERE               dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(Product_Item_ID) + " AND (('" + dtDate.ToString("yyyy/MM/dd") + "' BETWEEN dbo.tblDefProductPrice.start_date AND dbo.tblDefProductPrice.end_date) OR                       (dbo.tblDefProductPrice.end_date IS NULL))"));
			sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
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

	public int GetNoOfSKUs(int shop_id, int supplier_id, int PO_ID = 0, string batchNo = "")
	{
		int result = 1;
		try
		{
			if (PO_ID == 0)
			{
				return result;
			}
			string commandText = "SELECT COUNT(Product_Item_ID) FROM tblProductionInventory WHERE  (shop_id = " + Conversions.ToString(shop_id) + ") AND (Batch_No = '" + batchNo + "') AND (batch_type = N'Purchase')";
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static void proPurchasePrint(SuppPurchaseReturn objSI, int intShowPrice, string POS_code)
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
				string commandText = "select Count(*) from dbo.sysobjects where id = object_id(N'[dbo].[tblTempReturnMatrix]') and OBJECTPROPERTY(id, N'IsUserTable') = 1";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				long RecrodAffected;
				if (num != 1)
				{
					commandText = " CREATE TABLE [dbo].[tblTempReturnMatrix] ( [GRN_Number] [nvarchar] (50)   NULL , [GRN_date] [datetime] NULL , [PO_date] [datetime] NULL , [Supplier_Name] [nvarchar] (50)   NULL , [Supplier_Code] [nvarchar] (50)   NULL , [Supplier_NTN] [nvarchar] (50)   NULL , [Supplier_address] [nvarchar] (250)   NULL , [Contact_Person] [nvarchar] (100)   NULL , [Contact_No] [nvarchar] (100)   NULL , [Article_Code] [nvarchar] (100)   NULL , [Article_BP] [numeric](18, 4) NULL , [Color_Name] [nvarchar] (50)   NULL , [s1_Name] [nvarchar] (50)   NULL , [S1] [numeric](18, 4) NULL , [S2_Name] [nvarchar] (50)   NULL , [S2] [numeric](18, 4) NULL , [S3_Name] [nvarchar] (50)   NULL , [S3] [numeric](18, 4) NULL , [S4_Name] [nvarchar] (50)   NULL , [S4] [numeric](18, 4) NULL , [S5_Name] [nvarchar] (50)   NULL , [S5] [numeric](18, 4) NULL , [S6_Name] [nvarchar] (50)   NULL , [S6] [numeric](18, 4) NULL , [S7_Name] [nvarchar] (50)   NULL , [S7] [numeric](18, 4) NULL , [S8_Name] [nvarchar] (50)   NULL , [S8] [numeric](18, 4) NULL , [S9_Name] [nvarchar] (50)   NULL , [S9] [numeric](18, 4) NULL , [S10_Name] [nvarchar] (50)   NULL , [S10] [numeric](18, 4) NULL , [S11_Name] [nvarchar] (50)   NULL , [S11] [numeric](18, 4) NULL , [S12_Name] [nvarchar] (50)   NULL , [S12] [numeric](18, 4) NULL , [S13_Name] [nvarchar] (50)   NULL , [S13] [numeric](18, 4) NULL , [S14_Name] [nvarchar] (50)   NULL , [S14] [numeric](18, 4) NULL , [S15_Name] [nvarchar] (50)   NULL , [S15] [numeric](18, 4) NULL , [QtyTotal] [numeric](18, 4) NULL , [Supplier_Article] [nvarchar] (50)   NULL , [Product_Retail_Price] [numeric](10, 4) NULL , [IsShowPrice] [bit] NULL , [po_ref_no] [nvarchar] (50)   NULL , [Pos_Code] [nvarchar] (50)   NULL , [po_no] [nvarchar] (50)   NULL ,[GRN_Comment] [nvarchar] (250)   NULL , [GRN_Batch] [nvarchar] (50)  NULL, [Product_Discount] [numeric](10, 4) NULL , [Product_Sales_Tax] [numeric](10, 4) NULL      ) ON [PRIMARY]";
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
					text = Conversions.ToString(dataTable.Rows[0]["field_code"]);
					text2 = Conversions.ToString(dataTable.Rows[0]["field_name"]);
					text6 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["phone1"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["phone1"]))) + " - " + Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["mobile"])), " ", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["mobile"])));
					text3 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["address"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["address"])));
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
				commandText = " SELECT DISTINCT tblDefSizes.field_Code, tblDefSizes.field_Name  FROM         tblDefSizes INNER JOIN                   tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID   WHERE      (tblProductionInventory.shop_id = '" + Conversions.ToString(objSI.shop_id) + "') AND (tblProductionInventory.Batch_No = '" + Conversions.ToString(objSI.return_batchno) + "') AND (tblProductionInventory.Batch_Type = '" + objSI.batch_type + "')  ORDER BY tblDefSizes.field_Code";
				DataTable dataTable2 = new DataTable();
				sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable2);
				sqlDataAdapter = null;
				if (dataTable2.Rows.Count != 0)
				{
					if (dataTable2.Rows.Count > 12)
					{
						Interaction.MsgBox("Invalid Sizes Count  ! Sizes count should be less than 12", MsgBoxStyle.Information);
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
				commandText = "DELETE FROM tblTempReturnMatrix Where Pos_Code ='" + POS_code + "'";
				string commandText3 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				commandText = " SELECT     tblSuppPurchaseReturn.Return_No invoice_no, tblProductionInventory.transaction_date, tblDefProducts.Product_number AS Product,                   '[ ' + tblDefProducts.Product_number + ' ] ' + tblDefProducts.item_name AS product_name, tblDefSizes.field_Code AS size_code, tblDefCombinitions.field_name AS comb_name,                   Abs(tblProductionInventory.transfer_quantity) as transfer_quantity, tblProductionInventory.Product_Unit_Price AS Gross_Unit_Price,                   IsNULL(tblproductioninventory.price,0) AS ProductPrice, IsNULL(tblSupplierInvoice.batch_no,0) As po_ref_no, IsNULL(tblSupplierInvoice.Invoice_no,0) As po_no, tblSupplierInvoice.Invoice_date po_date,                   IsNULL(tblDefProducts.Other_Code,0) as Other_Code,IsNULL(tblProductionInventory.Product_Discount_amount, 0) as Discount, IsNULL(tblProductionInventory.Sale_Tax_Amount, 0) as SalesTax    FROM           tblDefSizes INNER JOIN                  tblDefProducts INNER JOIN                  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON                  tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN                  tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID LEFT OUTER JOIN                  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN                   tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id  LEFT OUTER JOIN                 tblSuppPurchaseReturn ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND tblProductionInventory.Batch_No = tblSuppPurchaseReturn.Return_batchno FULL OUTER JOIN                    tblSupplierInvoice ON tblSuppPurchaseReturn.invoice_id = tblSupplierInvoice.invoice_id and          tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id   WHERE  (tblProductionInventory.shop_id = '" + Conversions.ToString(objSI.shop_id) + "') AND (tblProductionInventory.Batch_No = '" + Conversions.ToString(objSI.return_batchno) + "') AND                  (tblDefProductPrice.end_date IS NULL)and tblProductionInventory.batch_Type = 'Return'  AND tblSuppPurchaseReturn.return_id = " + Conversions.ToString(objSI.return_id) + "  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_name, tblDefSizes.field_name";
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
				bool flag = false;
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
					flag = false;
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(Conversions.ToString(dataTable3.Rows[(int)num10]["Product"]), length), right2, TextCompare: true) == 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable3.Rows[(int)num10]["comb_name"], right3, TextCompare: true))))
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
								array2[num2] = Conversions.ToDouble(dataTable3.Rows[(int)num10]["transfer_quantity"]);
								break;
							}
							num2++;
							num14 = num2;
							num4 = 14;
						}
						while (num14 <= num4);
						num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["transfer_quantity"]));
					}
					else
					{
						right2 = Strings.Left(Conversions.ToString(dataTable3.Rows[(int)(num10 - 1)]["Product"]), length);
						right3 = Conversions.ToString(dataTable3.Rows[(int)(num10 - 1)]["comb_name"]);
						commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblTempReturnMatrix              (grn_Number, PO_date, grn_date,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Article_Code,              Color_Name,  Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,             S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,Pos_code,Po_No,GRN_Comment,GRN_Batch, Product_Discount, Product_Sales_Tax) VALUES     ('", dataTable3.Rows[(int)(num10 - 1)]["invoice_no"]), "','"), dataTable3.Rows[(int)(num10 - 1)]["po_date"]), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["transaction_date"]), "yyyy-MM-dd")), "' "), " ,'"), text.Replace("'", "''")), "' , '"), text2.Replace("'", "''")), "', '"), text4.Replace("'", "''")), "', '"), text5.Replace("'", "''")), "', '"), text3.Replace("'", "''")), "','"), text6.Replace("'", "''")), "'"), " ,'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["product_name"])), "", dataTable3.Rows[(int)(num10 - 1)]["product_name"].ToString().Replace("'", "''"))), "','"), right3), "',"), num13), ",'"), array[0]), "',"), array2[0]), ",'"), array[1]), "',"), array2[1]), ",'"), array[2]), "'"), " ,"), array2[2]), ",'"), array[3]), "',"), array2[3]), ","), " '"), array[4]), "',"), array2[4]), ",'"), array[5]), "',"), array2[5]), ",'"), array[6]), "',"), array2[6]), ",'"), array[7]), "',"), array2[7]), ",'"), array[8]), "',"), array2[8]), ","), " '"), array[9]), "',"), array2[9]), ",'"), array[10]), "',"), array2[10]), ","), array[11]), ","), array2[11]), ",'"), array[12]), "',"), array2[12]), ",'"), array[13]), "',"), array2[13]), ","), " '"), array[14]), "',"), array2[14]), ","), num7), " , '"), dataTable3.Rows[(int)(num10 - 1)]["other_code"]), "',"), dataTable3.Rows[(int)(num10 - 1)]["ProductPrice"]), ","), intShowPrice), ", '"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_ref_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_ref_no"]))), "','"), POS_code), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_no"]))), "','"), objSI.comments.Trim().Replace("'", "''")), "',"), objSI.return_batchno), ","), dataTable3.Rows[(int)(num10 - 1)]["Discount"]), ", "), dataTable3.Rows[(int)(num10 - 1)]["SalesTax"]), " )"));
						string commandText4 = commandText;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
						right2 = Strings.Left(Conversions.ToString(dataTable3.Rows[(int)num10]["Product"]), length);
						right3 = Conversions.ToString(dataTable3.Rows[(int)num10]["comb_name"]);
						num13 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Gross_Unit_Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["Gross_Unit_Price"])));
						num7 = 0.0;
						num2 = 0;
						int num15;
						do
						{
							array2[num2] = 0.0;
							num2++;
							num15 = num2;
							num4 = 14;
						}
						while (num15 <= num4);
						num2 = 0;
						int num16;
						do
						{
							if (Strings.Len(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["size_code"])) >= 3)
							{
								right = Conversions.ToString(dataTable3.Rows[(int)num10]["size_code"]);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(array[num2]), right, TextCompare: true) == 0)
							{
								array2[num2] = Conversions.ToDouble(dataTable3.Rows[(int)num10]["transfer_quantity"]);
								break;
							}
							num2++;
							num16 = num2;
							num4 = 14;
						}
						while (num16 <= num4);
						num7 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)num10]["transfer_quantity"]));
					}
					num10++;
				}
				if (!flag)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblTempReturnMatrix              (grn_Number, PO_date, grn_date,Supplier_Code, Supplier_Name, Supplier_NTN, Contact_Person, Supplier_address,Contact_No, Article_Code,              Color_Name,  Article_BP, s1_Name, S1, S2_Name, S2, S3_Name, S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name,             S8, S9_Name, S9, S10_Name, S10, S11_Name, S11, S12_Name, S12, S13_Name, S13, S14_Name, S14, S15_Name ,S15 , QtyTotal,Supplier_Article,Product_Retail_Price,IsShowPrice,po_ref_no,Pos_code,Po_No,GRN_Comment,GRN_Batch, Product_Discount, Product_Sales_Tax) VALUES     ('", dataTable3.Rows[(int)(num10 - 1)]["invoice_no"]), "','"), dataTable3.Rows[(int)(num10 - 1)]["po_date"]), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["transaction_date"]), "yyyy-MM-dd")), "' "), " ,'"), text.Replace("'", "''")), "' , '"), text2.Replace("'", "''")), "', '"), text4.Replace("'", "''")), "', '"), text5.Replace("'", "''")), "', '"), text3.Replace("'", "''")), "','"), text6.Replace("'", "''")), "'"), " ,'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["product_name"])), "", dataTable3.Rows[(int)(num10 - 1)]["product_name"].ToString().Replace("'", "''"))), "','"), right3), "',"), num13), ",'"), array[0]), "',"), array2[0]), ",'"), array[1]), "',"), array2[1]), ",'"), array[2]), "'"), " ,"), array2[2]), ",'"), array[3]), "',"), array2[3]), ","), " '"), array[4]), "',"), array2[4]), ",'"), array[5]), "',"), array2[5]), ",'"), array[6]), "',"), array2[6]), ",'"), array[7]), "',"), array2[7]), ",'"), array[8]), "',"), array2[8]), ","), " '"), array[9]), "',"), array2[9]), ",'"), array[10]), "',"), array2[10]), ","), array[11]), ","), array2[11]), ",'"), array[12]), "',"), array2[12]), ",'"), array[13]), "',"), array2[13]), ","), " '"), array[14]), "',"), array2[14]), ","), num7), " , '"), dataTable3.Rows[(int)(num10 - 1)]["other_code"]), "',"), dataTable3.Rows[(int)(num10 - 1)]["ProductPrice"]), ","), intShowPrice), ", '"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_ref_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_ref_no"]))), "','"), POS_code), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_no"])), "", RuntimeHelpers.GetObjectValue(dataTable3.Rows[(int)(num10 - 1)]["po_no"]))), "','"), objSI.comments.Trim().Replace("'", "''")), "',"), objSI.return_batchno), ","), dataTable3.Rows[(int)(num10 - 1)]["Discount"]), ", "), dataTable3.Rows[(int)(num10 - 1)]["SalesTax"]), " )"));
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

	public string GetVoucherCode(int Shop_Id, string return_batchno, string strcondition = "")
	{
		string empty = string.Empty;
		try
		{
			string text = "select voucher_code from tblsupppurchasereturn where Shop_id = " + Conversions.ToString(Shop_Id) + " and return_batchno='" + return_batchno + "'";
			text += strcondition;
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow == null)
			{
				return null;
			}
			return "'" + dataRow[0].ToString() + "'";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
