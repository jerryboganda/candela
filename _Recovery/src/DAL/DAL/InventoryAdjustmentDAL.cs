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
public class InventoryAdjustmentDAL
{
	[DebuggerNonUserCode]
	public InventoryAdjustmentDAL()
	{
	}

	public static double GetNextAdjustmentNo(double ShopID, SqlTransaction trans = null)
	{
		try
		{
			if (trans == null)
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			}
			else
			{
				SqlConnection sqlConnection = trans.Connection;
			}
			string text = "select distinct isNULL(max(PKID), 0) + 1 from adjustmentmaster  WHERE ShopID = " + Conversions.ToString(ShopID) + "";
			Type typeFromHandle = typeof(SQLHelper);
			object[] array = new object[4]
			{
				RuntimeHelpers.GetObjectValue(Interaction.IIf(trans == null, SQLHelper.CON_STR, trans)),
				CommandType.Text,
				text,
				null
			};
			bool[] array2 = new bool[4] { false, false, true, false };
			object value = NewLateBinding.LateGet(null, typeFromHandle, "ExecuteScaler", array, null, null, array2);
			if (array2[2])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[2]), typeof(string));
			}
			return Conversions.ToDouble(value);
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

	public int Save(InventoryAdjustmentModel objInventoryAdj, SqlTransaction trans = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "INSERT INTO AdjustmentMaster ( SupplierID, ShopID, Comments, TransactionDate )  VALUES ( " + Conversions.ToString(objInventoryAdj.supplier_id) + ", " + Conversions.ToString(objInventoryAdj.shop_id) + " , N'" + objInventoryAdj.comments.Trim().Replace("'", "''") + "', '" + Strings.Format(objInventoryAdj.Adjustment_date, "yyyy/MM/dd hh:mm:ss tt") + "' )  Select Ident_Current('AdjustmentMaster')";
			objInventoryAdj.AdjID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			commandText = "";
			foreach (InventoryAdjustmentDetailModel item in objInventoryAdj.lstProInventory)
			{
				if (item.transfer_quantity != 0.0)
				{
					commandText = "INSERT INTO AdjustmentDetail ( AdjustmentID, ShopID, Qty, Purchase_Factor, Product_Item_ID, Retail_Price, Cost_Price )  VALUES ( " + Conversions.ToString(objInventoryAdj.AdjID) + ", " + Conversions.ToString(objInventoryAdj.shop_id) + " , " + Conversions.ToString(item.transfer_quantity) + "  , " + Conversions.ToString(item.Purchase_factor) + " , " + Conversions.ToString(item.Product_Item_ID) + " , " + Conversions.ToString(item.price) + " , " + Conversions.ToString(item.Product_Unit_Price) + " ) ";
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
			}
			return objInventoryAdj.AdjID;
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
		finally
		{
		}
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "Select PKID as [Adjustment ID],TransactionDate as [Adjustment Date],adjustmentmaster.Comments,tblDefSuppliers.field_name as [Supplier Name] ,tblDefSuppliers.supplier_id, detail.Quantity [Total Qty], detail.Amount [Total Amount]   FROM adjustmentmaster inner join tblDefSuppliers on adjustmentmaster.SupplierID=tblDefSuppliers.supplier_id  inner join (select sum(qty) as Quantity, sum((qty * cost_price)/case when Purchase_Factor is null or Purchase_Factor = 0 then 1 else Purchase_Factor end) as Amount, adjustmentid, shopid from adjustmentdetail  group by adjustmentid, shopid) Detail on Detail.adjustmentid = adjustmentmaster.PKID and detail.shopid = adjustmentmaster.ShopID " + strCondition + "  Order By adjustmentmaster.PKID desc";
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

	public DataTable GetDataForDelete(int ShopID, double AdjID)
	{
		try
		{
			string selectCommandText = "select invoice_id as ID,invoice_date as TranDate,batch_no as BatchNo,supplier_id as SupplierID,'GRN' as DataSource from tblsupplierinvoice  where GRNSource='" + Conversions.ToString(AdjID) + "' and shop_id='" + Conversions.ToString(ShopID) + "' Union All select return_id as ID,return_date as TranDate,return_batchno as BatchNo,supplier_id as SupplierID,'GRR' as DataSource from tblSuppPurchaseReturn where GRRSource='" + Conversions.ToString(AdjID) + "' and shop_id='" + Conversions.ToString(ShopID) + "'";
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

	public DataTable RetrieveRecord(int ShopID, double AdjID, DateTime dtDate)
	{
		try
		{
			string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: true) != 0) ? " case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else dbo.tblDefProducts.Product_number end " : " dbo.tblDefProducts.Product_number ");
			string selectCommandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     AdjustmentMaster.TransactionDate, AdjustmentDetail.product_item_id As [Product_Item_Id], tblproductitem.product_id AS [Product_Id],  " + text + " AS Product,   dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS Color,   AdjustmentDetail.Retail_Price AS RPrice, AdjustmentDetail.Cost_Price AS [Cost Price], isNull(tblShopProductInventory.quantity, 0)  as ShopInv, Convert(numeric(12, 4), dbo.AdjustmentDetail.Qty / case when( dbo.AdjustmentDetail.Purchase_Factor is null  or dbo.AdjustmentDetail.Purchase_Factor = 0) then 1  else dbo.AdjustmentDetail.Purchase_Factor end)  AS [Return Qty],   ( CONVERT(NUMERIC(12, 4), AdjustmentDetail.Qty / CASE WHEN  ( AdjustmentDetail.Purchase_Factor IS NULL OR AdjustmentDetail.Purchase_Factor = 0 ) THEN 1 ELSE AdjustmentDetail.Purchase_Factor END)  * ( dbo.AdjustmentDetail.Cost_Price)) AS [Return Amount], dbo.tblDefSizes.size_id AS Size_ID,   dbo.tblDefCombinitions.combinition_id AS Color_ID, isNULL(AdjustmentDetail.Qty,0 ) as  [Unit Qty] , '' AS Comments, dbo.tblDefProducts.Product_number AS [Product Number],   dbo.tblDefSizes.field_code AS [Size Code], dbo.tblDefCombinitions.field_code AS [Color Code], dbo.tblDefProducts.Cost_Type AS CostType,   0 AS IsUserDefine, 0 As pro_Weight,'' as [Batch Detail], 'Delete' AS [Delete],   '' As product_batch_no, '' As expiry_date, '' As product_ref_no,  0 AS Discount, 0 As Product_Sampling, 0 As Product_scheme,   AdjustmentDetail.Purchase_Factor AS Factor, '' AS Unit,Abs(CONVERT( NUMERIC(12, 4), dbo.AdjustmentDetail.Qty / CASE WHEN( dbo.AdjustmentDetail.Purchase_Factor IS NULL OR dbo.AdjustmentDetail.Purchase_Factor = 0 ) THEN 1 ELSE dbo.AdjustmentDetail.Purchase_Factor END )) As Purchase_qty,   0 As Sale_Tax, 0 As Product_Discount_amount, 0 As Sale_Tax_Amount,  ISNULL(Tax_At_Retail_Price, 0) AS Tax_At_Retail_Price  ,isnull(dbo.AdjustmentDetail.Cost_Price,0) AS [N Rate] FROM  tbldefproducts INNER JOIN tblproductitem ON tbldefproducts.product_id = tblproductitem.product_id and tbldefproducts.status = 1 INNER JOIN   tbldeflineitems ON tbldeflineitems.line_item_id = tbldefproducts.line_item_id INNER JOIN tbldefproductprice ON tblproductitem.product_item_id =  tbldefproductprice.product_item_id and tbldefproductprice.end_date IS NULL INNER JOIN tbldefsizes ON tblproductitem.size_id = tbldefsizes.size_id   LEFT OUTER JOIN tbldefcombinitions ON tblproductitem.combinition_id = tbldefcombinitions.combinition_id INNER JOIN dbo.AdjustmentDetail ON    dbo.tblproductitem.product_item_id = dbo.AdjustmentDetail.product_item_id INNER JOIN dbo.adjustmentmaster ON dbo.AdjustmentDetail.AdjustmentID = dbo.adjustmentmaster.PKID and  adjustmentmaster.ShopID = '" + Conversions.ToString(ShopID) + "' AND (dbo.adjustmentmaster.PKID = '" + Conversions.ToString(AdjID) + "' ) LEFT OUTER JOIN tblShopProductInventory ON tblShopProductInventory.shop_id=adjustmentmaster.ShopID and tblShopProductInventory.Product_Item_ID=AdjustmentDetail.product_item_id ") : ("SELECT     AdjustmentMaster.TransactionDate, AdjustmentDetail.product_item_id As [Product_Item_Id], tblproductitem.product_id AS [Product_Id],  " + text + " AS Product,   dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS Color,   AdjustmentDetail.Retail_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS RPrice, AdjustmentDetail.Cost_Price AS [Cost Price],isNull(tblShopProductInventory.quantity, 0)  as ShopInv, Convert(numeric(12, 4), dbo.AdjustmentDetail.Qty / case when( dbo.AdjustmentDetail.Purchase_Factor is null  or dbo.AdjustmentDetail.Purchase_Factor = 0) then 1  else dbo.AdjustmentDetail.Purchase_Factor end)  AS [Return Qty],   ( CONVERT(NUMERIC(12, 4), AdjustmentDetail.Qty / CASE WHEN  ( AdjustmentDetail.Purchase_Factor IS NULL OR AdjustmentDetail.Purchase_Factor = 0 ) THEN 1 ELSE AdjustmentDetail.Purchase_Factor END)  * ( dbo.AdjustmentDetail.Cost_Price)) AS [Return Amount], dbo.tblDefSizes.size_id AS Size_ID,   dbo.tblDefCombinitions.combinition_id AS Color_ID, isNULL(AdjustmentDetail.Qty,0 ) as  [Unit Qty] , '' AS Comments, dbo.tblDefProducts.Product_number AS [Product Number],   dbo.tblDefSizes.field_code AS [Size Code], dbo.tblDefCombinitions.field_code AS [Color Code], dbo.tblDefProducts.Cost_Type AS CostType,   0 AS IsUserDefine, 0 As pro_Weight,'' as [Batch Detail], 'Delete' AS [Delete],   '' As product_batch_no, '' As expiry_date, '' As product_ref_no,  0 AS Discount, 0 As Product_Sampling, 0 As Product_scheme,   AdjustmentDetail.Purchase_Factor AS Factor, '' AS Unit,Abs(CONVERT( NUMERIC(12, 4), dbo.AdjustmentDetail.Qty / CASE WHEN( dbo.AdjustmentDetail.Purchase_Factor IS NULL OR dbo.AdjustmentDetail.Purchase_Factor = 0 ) THEN 1 ELSE dbo.AdjustmentDetail.Purchase_Factor END )) As Purchase_qty,   0 As Sale_Tax, 0 As Product_Discount_amount, 0 As Sale_Tax_Amount,  ISNULL(Tax_At_Retail_Price, 0) AS Tax_At_Retail_Price  ,isnull(dbo.AdjustmentDetail.Cost_Price,0) AS [N Rate] FROM  tbldefproducts INNER JOIN tblproductitem ON tbldefproducts.product_id = tblproductitem.product_id and tbldefproducts.status = 1 INNER JOIN   tbldeflineitems ON tbldeflineitems.line_item_id = tbldefproducts.line_item_id INNER JOIN tbldefproductprice ON tblproductitem.product_item_id =  tbldefproductprice.product_item_id and tbldefproductprice.end_date IS NULL INNER JOIN tbldefsizes ON tblproductitem.size_id = tbldefsizes.size_id   LEFT OUTER JOIN tbldefcombinitions ON tblproductitem.combinition_id = tbldefcombinitions.combinition_id INNER JOIN dbo.AdjustmentDetail ON    dbo.tblproductitem.product_item_id = dbo.AdjustmentDetail.product_item_id INNER JOIN dbo.adjustmentmaster ON dbo.AdjustmentDetail.AdjustmentID = dbo.adjustmentmaster.PKID and  adjustmentmaster.ShopID = '" + Conversions.ToString(ShopID) + "' AND (dbo.adjustmentmaster.PKID = '" + Conversions.ToString(AdjID) + "') LEFT OUTER JOIN tblShopProductInventory ON tblShopProductInventory.shop_id=adjustmentmaster.ShopID and tblShopProductInventory.Product_Item_ID=AdjustmentDetail.product_item_id "));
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

	public bool IsGRNEditingAllow(bool IsGRN, int AdjID, int ShopId)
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
					text = "select LEFT(CONVERT(varchar, Invoice_Date, 120), 10)  as Invoice_Date from tblsupplierinvoice where GRNSource='" + Conversions.ToString(AdjID) + "' and shop_id='" + Conversions.ToString(ShopId) + "'";
					t2 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
				}
				else
				{
					text = "select  LEFT(CONVERT(varchar, return_date, 120), 10) as Invoice_Date from tblSuppPurchaseReturn where GRRSource='" + Conversions.ToString(AdjID) + "' and shop_id='" + Conversions.ToString(ShopId) + "'";
					t2 = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
				}
				if (DateTime.Compare(t2.Date, Conversions.ToDate("#12:00:00 AM#")) == 0)
				{
					return true;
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

	private DateTime GetReturnInvoiceDateTime(int AdjID, SuppPurchaseReturn objPR)
	{
		try
		{
			string commandText = "select top 1 LEFT(CONVERT(varchar, transaction_date, 120), 10)  as transaction_date from tblProductionInventory where isnull(AdjID,0)='" + Conversions.ToString(AdjID) + "' and shop_id='" + Conversions.ToString(objPR.shop_id) + "'";
			return Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Deleted(InventoryAdjustmentModel objInventoryAdj, SqlTransaction trans = null)
	{
		try
		{
			string text = "DELETE FROM AdjustmentDetail  WHERE AdjustmentID = " + Conversions.ToString(objInventoryAdj.AdjID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			text = "";
			text = "DELETE FROM adjustmentmaster  WHERE PKID = " + Conversions.ToString(objInventoryAdj.AdjID);
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.Number == 547)
			{
				trans.Rollback();
				throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
			}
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
		finally
		{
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
				throw new Exception("Transaction date can't be less than or equal to supplier last closing date");
			}
			if (CommonDAL.DuplicateInvNo(objSI.invoice_id, objSI.invoice_no, objSI.supplier_id))
			{
				throw new Exception("Invoice No. cannot be duplicated against supplier");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Validate_POS_closing").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				try
				{
					CommonDAL commonDAL = new CommonDAL();
					commonDAL.checkTransactionAllowedOrNot(Conversions.ToString(objSI.shop_id), objSI.pos_code, objSI.invoice_date);
					commonDAL = null;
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
				throw new Exception("Shop Last closing date can't be greater than Transaction date");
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

	public DataTable GetDetail(string SKU, int product_item_id, string product_id, string size_code, string color_code, DateTime dtDate, int shop_id, bool isPackQty, decimal Qty = 1m)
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
		double num10 = 1.0;
		try
		{
			string commandText;
			if (global::Utility.Utility.gblnMultiCurrencyON)
			{
				DataTable dataTable = new DataTable();
				dataTable = new DALReports().GetDataTable("select * from tblProductionInventory where shop_id = " + Conversions.ToString(shop_id) + " and Product_Item_ID = " + Conversions.ToString(product_item_id) + " ");
				commandText = ((dataTable.Rows.Count != 0) ? ("SELECT    ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1) AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) as [Other Cost] ,ISNULL( Product_Unit_Price ,0) as [Net Cost PU],   ISNULL(Product_Discount_amount, 0)/ ISNULL(Purchase_factor, 1) AS Product_Discount_amount, ISNULL(Sale_tax_amount,0)/ ISNULL(Purchase_factor, 1) As Sale_tax_amount  FROM         tblProductionInventory   WHERE     production_inventory_id = ( SELECT    MAX(production_inventory_id)  FROM         tblProductionInventory  WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "') and shop_id = " + Conversions.ToString(shop_id) + ") ) and shop_id = " + Conversions.ToString(shop_id) + " ") : ("SELECT    ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as [Other Cost] ,ISNULL( Product_Unit_Price ,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as [Net Cost PU],   ISNULL(Product_Discount_amount, 0)/ ISNULL(Purchase_factor, 1 ) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  AS Product_Discount_amount, ISNULL(Sale_tax_amount,0)/ ISNULL(Purchase_factor, 1) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  As Sale_tax_amount  FROM         tblProductionInventory   WHERE     production_inventory_id = (                                         SELECT    MAX(production_inventory_id)  FROM         tblProductionInventory  WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "')) and shop_id = " + Conversions.ToString(shop_id) + "                                      )"));
			}
			else
			{
				commandText = "SELECT    ISNULL(Gross_Unit_Price, 0) / ISNULL(Purchase_factor, 1)  AS Gross_Unit_Price , ISNULL(Total_Expanse_PerUnit,0) as [Other Cost] ,ISNULL( Product_Unit_Price ,0) as [Net Cost PU],   ISNULL(Product_Discount_amount, 0)/ ISNULL(Purchase_factor, 1) AS Product_Discount_amount, ISNULL(Sale_tax_amount,0)/ ISNULL(Purchase_factor, 1) As Sale_tax_amount  FROM         tblProductionInventory   WHERE     production_inventory_id = (                                         SELECT    MAX(production_inventory_id)  FROM         tblProductionInventory  WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ") AND (batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "'))                                      ) AND Product_Item_ID = " + Conversions.ToString(product_item_id);
			}
			double num11;
			double num12;
			double num13;
			double num14;
			double num15;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					num6 = Conversions.ToDouble(sqlDataReader["Gross_Unit_Price"]);
					num8 = Conversions.ToDouble(sqlDataReader["Other Cost"]);
					num9 = Conversions.ToDouble(sqlDataReader["Net Cost PU"]);
					num11 = Conversions.ToDouble(sqlDataReader["Product_Discount_amount"]);
					num12 = Conversions.ToDouble(sqlDataReader["Sale_tax_amount"]);
					num13 = num11 / num6 * 100.0;
					if (double.IsNaN(num13) | double.IsInfinity(num13))
					{
						num13 = 0.0;
					}
					num14 = num12 / (num6 - num11) * 100.0;
					if (double.IsNaN(num14) | double.IsInfinity(num14))
					{
						num14 = 0.0;
					}
					num15 = num6 - num11 + num12;
				}
				else
				{
					num6 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     Isnull(Avg_Cost_Price,0) as Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ")  ") : ("SELECT     Isnull(Avg_Cost_Price,0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " as Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ")  "), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
					num8 = 0.0;
					num9 = 0.0;
					num11 = 0.0;
					num12 = 0.0;
					num13 = 0.0;
					num14 = 0.0;
					num15 = num6 - num11 + num12;
				}
			}
			double num16 = num2 - num3;
			double num17 = num16;
			if (num16 < 0.0)
			{
				num16 = 0.0;
			}
			commandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     dbo.tblDefProducts.Pur_Con_factor AS QtyPerUnit, dbo.tblDefProductPrice.product_price AS R_Price,                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS STPercent,                           dbo.tblDefProducts.Tax_At_Retail_Price AS Tax_At_Retail_Price, tblDefProducts.Cost_Type, tblDefProducts.Average_Cost    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(product_item_id) + " AND dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy/MM/dd") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy/MM/dd") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)") : ("SELECT     dbo.tblDefProducts.Pur_Con_factor AS QtyPerUnit, dbo.tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS R_Price,                          ISNULL(dbo.tblDefProducts.Sale_Tax, 0) AS STPercent,                           dbo.tblDefProducts.Tax_At_Retail_Price AS Tax_At_Retail_Price, tblDefProducts.Cost_Type, tblDefProducts.Average_Cost * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "    FROM         dbo.tblProductItem INNER JOIN                          dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id LEFT OUTER JOIN                          dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN                          dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN                          dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id    WHERE                 dbo.tblProductItem.Product_Item_Id = " + Conversions.ToString(product_item_id) + " AND dbo.tblDefProducts.status = 1 AND  ('" + dtDate.ToString("yyyy/MM/dd") + "'  >= CONVERT(DATETIME, tblDefProductPrice.start_date, 102)) AND ('" + dtDate.ToString("yyyy/MM/dd") + "' <= CONVERT(DATETIME, tblDefProductPrice.end_date, 102) OR  end_date IS NULL)"));
			DataTable dataTable2 = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable2);
			double num18 = default(double);
			double num19 = default(double);
			if (dataTable2.Rows.Count > 0)
			{
				num18 = (((Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["QtyPerUnit"])) || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataTable2.Rows[0]["QtyPerUnit"], 0, TextCompare: true)) && 0 == 0) ? 1.0 : Conversions.ToDouble(dataTable2.Rows[0]["QtyPerUnit"]));
				if (!isPackQty)
				{
					num18 = 1.0;
				}
				num19 = num16 * num18;
				double num20 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dataTable2.Rows[0]["R_Price"], num18));
				double num21 = 0.0;
				double num22 = num6 * num21 / 100.0;
				num6 *= num18;
				num11 *= num18;
				num12 *= num18;
				double num23;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Tax_At_Retail_Price"])), 0, RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["Tax_At_Retail_Price"])), true, TextCompare: true))
				{
					num23 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num20 - num22, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num20 - num22, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(1, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable2.Rows[0]["STPercent"], 100)))));
					double num24 = num20 - num22;
					num14 = num24 * 100.0 / (num24 - num12) - 100.0;
					flag = true;
				}
				else
				{
					num23 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num15, dataTable2.Rows[0]["STPercent"]), 100));
				}
				num7 = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["STPercent"]));
				if (num12 == 0.0)
				{
					num12 = num23;
					num14 = num7;
				}
				num15 = num6 - num11 + num12;
				double num25 = num16 + num5;
				if (num25 > 0.0)
				{
					num4 = num15 / num18 * num16 / num25;
				}
				double num26 = num16 * num15;
			}
			commandText = "SELECT case when (isnull(Pur_Con_Factor,1) = 0 ) then 1 else  isnull(Pur_Con_Factor,1) end  as ConFactor  FROM tbldefProducts inner join tblProductItem  on             tbldefProducts.Product_id = tblProductItem.Product_id          where(Product_Item_ID = " + Conversions.ToString(product_item_id) + ")";
			DataRow dataRow = new DALReports().ReturnDataRow(commandText);
			if (dataRow != null)
			{
				num10 = Conversions.ToDouble(dataRow[0]);
			}
			commandText = " SELECT     isNull(SUM(quantity), 0) AS AvailableQty FROM  tblShopProductInventory  WHERE  (shop_id =" + Conversions.ToString(shop_id) + ") AND (Product_Item_ID =" + Conversions.ToString(product_item_id) + ") ";
			double num27 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			num27 = num27;
			commandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" Declare @StoreInv numeric(18,4) set @StoreInv=" + Conversions.ToString(num27) + "  SELECT     TOP 100 PERCENT GetDate() AS transaction_date, y.product_item_id AS [Product_Item_Id], y.product_id AS [Product_Id], '" + SKU + "' as Product, y.product_name [Product Name], y.field_code AS [Size], z.field_name AS [Color], y.product_price AS [RPrice], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num6) + ") AS [Cost Price],@StoreInv as ShopInv,  Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(Qty) + ") AS [Return Qty],  Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num15 * Convert.ToDouble(Qty)) + ") AS [Return Amount], y.Size_ID AS [Size_ID], z.combinition_id AS [Color_ID], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num18 * Convert.ToDouble(Qty)) + " ) as [Unit Qty]   ,'' AS Comments ,y.Product_number AS [Product Number], y.field_code AS [Size Code],   z.field_code AS [Color Code], y.CostType AS [Cost Type], y.IsUserDefine, 0 AS pro_weight , 'Delete' AS [Delete],  '' AS product_batch_no, '' AS expiry_date,  '' AS product_ref_no, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num13) + ") AS Discount,   0 AS Product_Sampling, 0 AS Product_scheme, " + Conversions.ToString(num18) + " AS Factor,   '' AS Unit, 0 AS Purchase_qty, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num14) + " ) AS Sale_Tax,  Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "), " + Conversions.ToString(num11) + " ) AS Product_Discount_amount, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num12) + ") AS Sale_Tax_Amount,  '" + Conversions.ToString(flag) + "' AS Tax_At_Retail_Price ,Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num15) + ") AS [N Rate]  FROM         (SELECT     tblDefProducts.status, Cost_type AS CostType, IsUserDefine, tblProductItem.product_item_id, tblDefProducts.product_id, tblDefProducts.Product_number,                  tblProductItem.Size_ID, tblDefSizes.field_name, tblDefSizes.field_code, tblDefCombinitions.field_code AS color_code,  tblProductItem.Combinition_ID, tblDefProductPrice.product_price,             tblDefProductPrice.end_date, tblDefProductPrice.start_date,  tblDefProducts.item_name AS product_name   FROM          tblDefProducts INNER JOIN                 tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                 tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN                 tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                 tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id   WHERE      tblDefProducts.product_id = '" + product_id + "' ) y INNER JOIN   (SELECT     combinition_id, field_code, field_name   FROM         dbo.tblDefCombinitions WHERE     (combinition_id IN (SELECT DISTINCT combinition_id  FROM tblProductItem   WHERE      product_id = " + product_id + "))) z ON y.color_code = z.field_code   WHERE     (y.field_code = '" + size_code + "') AND (z.field_code = '" + color_code + "') And    ((convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) <= End_date and end_date is not null)      OR (convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and End_Date is null)) And y.status=1 ORDER BY y.end_date DESC ") : ("Declare @StoreInv numeric(18,4) set @StoreInv=" + Conversions.ToString(num27) + " SELECT     TOP 100 PERCENT GetDate() AS transaction_date, y.product_item_id AS [Product_Item_Id], y.product_id AS [Product_Id], '" + SKU + "' as Product, y.product_name [Product Name], y.field_code AS [Size], z.field_name AS [Color], y.product_price AS [RPrice], Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num6) + ") AS [Cost Price],@StoreInv as ShopInv, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(Qty) + ") AS [Return Qty],  Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num15 * Convert.ToDouble(Qty)) + ") AS [Return Amount], y.Size_ID AS [Size_ID], z.combinition_id AS [Color_ID],Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")," + Conversions.ToString(num18 * Convert.ToDouble(Qty)) + " ) as [Unit Qty]   , '' AS Comments ,y.Product_number AS [Product Number], y.field_code AS [Size Code],   z.field_code AS [Color Code], y.CostType AS [Cost Type], y.IsUserDefine, 0 AS pro_weight , 'Delete' AS [Delete],  '' AS product_batch_no, '' AS expiry_date,  '' AS product_ref_no, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num13) + ") AS Discount,   0 AS Product_Sampling, 0 AS Product_scheme, " + Conversions.ToString(num18) + " AS Factor,   " + Conversions.ToString(num19) + " AS Unit, 0 AS Purchase_qty, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num14) + ") AS Sale_Tax,  Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num11) + ") AS Product_Discount_amount, Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num12) + ") AS Sale_Tax_Amount,  '" + Conversions.ToString(flag) + "' AS Tax_At_Retail_Price ,Convert(Numeric(12, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + ")," + Conversions.ToString(num15) + ") AS [N Rate]  FROM         (SELECT     tblDefProducts.status, Cost_type AS CostType, IsUserDefine, tblProductItem.product_item_id, tblDefProducts.product_id, tblDefProducts.Product_number,                  tblProductItem.Size_ID, tblDefSizes.field_name, tblDefSizes.field_code, tblDefCombinitions.field_code AS color_code,  tblProductItem.Combinition_ID, tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " product_price,             tblDefProductPrice.end_date, tblDefProductPrice.start_date,  tblDefProducts.item_name AS product_name   FROM          tblDefProducts INNER JOIN                 tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN                 tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN                 tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN                 tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id   WHERE      tblDefProducts.product_id = '" + product_id + "' ) y INNER JOIN   (SELECT     combinition_id, field_code, field_name   FROM         dbo.tblDefCombinitions WHERE     (combinition_id IN (SELECT DISTINCT combinition_id  FROM tblProductItem   WHERE      product_id = " + product_id + "))) z ON y.color_code = z.field_code   WHERE     (y.field_code = '" + size_code + "') AND (z.field_code = '" + color_code + "') And    ((convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) <= End_date and end_date is not null)      OR (convert(datetime,'" + dtDate.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and End_Date is null)) And y.status=1 ORDER BY y.end_date DESC "));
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
}
