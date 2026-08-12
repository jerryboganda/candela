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
public class DaySummaryReportDAL
{
	[DebuggerNonUserCode]
	public DaySummaryReportDAL()
	{
	}

	public bool IsValidateForDelete(Product objProduct)
	{
		try
		{
			string commandText = "";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductionInventory)");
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

	public bool Add(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		bool result = default(bool);
		return result;
	}

	public bool Update(Size objSize)
	{
		bool result = default(bool);
		return result;
	}

	public bool Deleted(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		DataTable result = default(DataTable);
		return result;
	}

	public DataTable FillSearchCriteria(int intShopId)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable DisplaySearch(int intShopId, DateTime dtStartDate, DateTime dtEndDate)
	{
		try
		{
			DataTable dataTable = new DataTable("SearchResult");
			DataTable dataTable2 = new DataTable("StockIn");
			DataTable dataTable3 = new DataTable("StockOut");
			DataTable dataTable4 = new DataTable("SalesAndReturn");
			DataTable dataTable5 = new DataTable("ProductionInOut");
			DataColumn column = new DataColumn("StockInQty", typeof(double));
			DataColumn column2 = new DataColumn("StockInAmt", typeof(double));
			DataColumn column3 = new DataColumn("StockOutQty", typeof(double));
			DataColumn column4 = new DataColumn("StockOutAmt", typeof(double));
			DataColumn column5 = new DataColumn("SaleQty", typeof(double));
			DataColumn column6 = new DataColumn("SaleAmt", typeof(double));
			DataColumn column7 = new DataColumn("ReturnQty", typeof(double));
			DataColumn column8 = new DataColumn("ReturnAmt", typeof(double));
			DataColumn column9 = new DataColumn("Discount", typeof(double));
			DataColumn column10 = new DataColumn("ProdInQty", typeof(double));
			DataColumn column11 = new DataColumn("ProdInAmt", typeof(double));
			DataColumn column12 = new DataColumn("ProdOutQty", typeof(double));
			DataColumn column13 = new DataColumn("ProdOutAmt", typeof(double));
			DataColumn column14 = new DataColumn("NetSales", typeof(double));
			DataColumn column15 = new DataColumn("NetSalesAmt", typeof(double));
			string selectCommandText = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? ("SELECT tblProductItem.Product_Item_ID,tblDefProducts.Product_number ,tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode,  tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS [Size], tblDefCombinitions.field_name AS [Combination], 0 As quantity ,  SUM(0 * tblDefProductPrice.product_price) AS Amount,tblDefProductPrice.product_price  FROM tblShopProductInventory INNER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE (tblShopProductInventory.shop_id In(  " + Conversions.ToString(intShopId) + ") ) AND (tblDefProductPrice.end_date IS NULL)   GROUP BY tblProductItem.Product_Item_ID, tblDefProducts.Product_number, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code, tblDefProducts.item_name,      tblDefSizes.field_name, tblDefCombinitions.field_name, tblDefProductPrice.product_price, tblDefCombinitions.field_code ") : ("SELECT tblProductItem.Product_Item_ID ,tblDefProducts.Product_number ,tblDefProducts.Product_number  AS ProductCode, tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS [Size], tblDefCombinitions.field_name AS [Combination], 0 as quantity , SUM(0* tblDefProductPrice.product_price) AS Amount, tblDefProductPrice.product_price FROM tblShopProductInventory INNER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE  (tblShopProductInventory.shop_id In(  " + Conversions.ToString(intShopId) + ") ) AND (tblDefProductPrice.end_date IS NULL)  GROUP BY tblProductItem.Product_Item_ID, tblDefProducts.Product_number,  tblDefProducts.item_name,      tblDefSizes.field_name, tblDefCombinitions.field_name, tblDefProductPrice.product_price, tblDefCombinitions.field_code "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			dataTable.Columns.Add(column);
			dataTable.Columns.Add(column2);
			dataTable.Columns.Add(column3);
			dataTable.Columns.Add(column4);
			dataTable.Columns.Add(column5);
			dataTable.Columns.Add(column6);
			dataTable.Columns.Add(column7);
			dataTable.Columns.Add(column8);
			dataTable.Columns.Add(column9);
			dataTable.Columns.Add(column10);
			dataTable.Columns.Add(column11);
			dataTable.Columns.Add(column12);
			dataTable.Columns.Add(column13);
			dataTable.Columns.Add(column14);
			dataTable.Columns.Add(column15);
			dataTable2 = GetStockIn(intShopId, dtStartDate, dtEndDate);
			dataTable3 = GetStockOut(intShopId, dtStartDate, dtEndDate);
			dataTable4 = GetSalesAndSalesReturn(intShopId, dtStartDate, dtEndDate);
			dataTable5 = GetProductionInAndOut(intShopId, dtStartDate, dtEndDate);
			dataTable2.TableName = "StockIn";
			dataTable3.TableName = "StockOut";
			dataTable4.TableName = "SalesAndReturn";
			dataTable5.TableName = "ProductionInOut";
			foreach (DataRow row in dataTable.Rows)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "Product_Item_ID = " + Conversions.ToString(Conversions.ToInteger(row["Product_Item_ID"])));
				DataTable dataTable6 = new DataTable("TempTable");
				dataTable6 = filterDataFromDataTable.ToTable();
				if (dataTable6.Rows.Count > 0)
				{
					row["StockInQty"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["StockInQty"]);
					row["StockInAmt"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["TotalAmount"]);
				}
				else
				{
					row["StockInQty"] = 0;
					row["StockInAmt"] = 0;
				}
				filterDataFromDataTable = null;
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable3, "Product_Item_ID = " + Conversions.ToString(Conversions.ToInteger(row["Product_Item_ID"])));
				dataTable6 = filterDataFromDataTable.ToTable();
				if (dataTable6.Rows.Count > 0)
				{
					row["StockOutQty"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["STockOutqty"]);
					row["StockOutAmt"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["TotalAmount"]);
				}
				else
				{
					row["StockOutQty"] = 0;
					row["StockOutAmt"] = 0;
				}
				filterDataFromDataTable = null;
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable4, "Product_Item_ID = " + Conversions.ToString(Conversions.ToInteger(row["Product_Item_ID"])));
				dataTable6 = filterDataFromDataTable.ToTable();
				if (dataTable6.Rows.Count > 0)
				{
					row["SaleQty"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["TotalSalesQty"]);
					row["SaleAmt"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["TotalSalesAmount"]);
					row["ReturnQty"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["ReturnQty"]);
					row["ReturnAmt"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["ReturnAmount"]);
					row["Discount"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["Discount"]);
				}
				else
				{
					row["SaleQty"] = 0;
					row["SaleAmt"] = 0;
					row["ReturnQty"] = 0;
					row["ReturnAmt"] = 0;
					row["Discount"] = 0;
				}
				filterDataFromDataTable = null;
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable5, "Product_Item_ID = " + Conversions.ToString(Conversions.ToInteger(row["Product_Item_ID"])));
				dataTable6 = filterDataFromDataTable.ToTable();
				if (dataTable6.Rows.Count > 0)
				{
					row["ProdInQty"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["SIQty"]);
					row["ProdInAmt"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["SIAmt"]);
					row["ProdOutQty"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["SOQty"]);
					row["ProdOutAmt"] = RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["SOAmt"]);
				}
				else
				{
					row["ProdInQty"] = 0;
					row["ProdInAmt"] = 0;
					row["ProdOutQty"] = 0;
					row["ProdOutAmt"] = 0;
				}
				object left = row["SaleQty"];
				Type typeFromHandle = typeof(Math);
				object[] array = new object[1];
				object[] array2 = array;
				DataRow dataRow2 = row;
				DataRow dataRow3 = dataRow2;
				string columnName = "ReturnQty";
				array2[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
				object[] array3 = array;
				object[] arguments = array3;
				bool[] array4 = new bool[1] { true };
				object right = NewLateBinding.LateGet(null, typeFromHandle, "Abs", arguments, null, null, array4);
				if (array4[0])
				{
					dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				row["NetSales"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(left, right);
				object left2 = row["SaleAmt"];
				Type typeFromHandle2 = typeof(Math);
				array3 = new object[1];
				object[] array5 = array3;
				dataRow2 = row;
				DataRow dataRow4 = dataRow2;
				columnName = "ReturnAmt";
				array5[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
				array = array3;
				object[] arguments2 = array;
				array4 = new bool[1] { true };
				object right2 = NewLateBinding.LateGet(null, typeFromHandle2, "Abs", arguments2, null, null, array4);
				if (array4[0])
				{
					dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
				}
				row["NetSalesAmt"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(left2, right2);
			}
			dataTable.AcceptChanges();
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

	public DataTable GetStockIn(int intShopId, DateTime dtStartDate, DateTime dtEndDate)
	{
		try
		{
			string selectCommandText = "SELECT tblStrItems.Product_Item_ID, SUM(isnull(tblStrItems.receive_quantity,0)) AS StockInQty, SUM(isnull(tblStrItems.receive_quantity * tblDefProductPrice.product_price,0)) AS TotalAmount FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE  (tblStrs.receive_shop_id = " + Conversions.ToString(intShopId) + ") AND (tblStrs.receive_status = 'Received') AND (tblStrs.receive_date between  '" + Conversions.ToString(dtStartDate) + "' and '" + Conversions.ToString(dtEndDate) + "' )  AND (tblDefProductPrice.end_date IS NULL)  GROUP BY tblStrItems.Product_Item_ID ORDER BY  tblStrItems.Product_Item_ID";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable GetStockOut(int intShopId, DateTime dtStartDate, DateTime dtEndDate)
	{
		try
		{
			string selectCommandText = "SELECT tblStrItems.Product_Item_ID, SUM(ISNULL(tblStrItems.dispatch_quantity, 0)) - SUM(ISNULL(ChildStrs.ChildStrQty, 0)) AS STockOutqty, SUM((IsNull(tblStrItems.dispatch_quantity, 0) - IsNull(ChildStrs.ChildStrQty, 0)) * isnull(tblDefProductPrice.Product_Price,0)) As TotalAmount FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductitem.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Updated') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_shop_id = " + Conversions.ToString(intShopId) + ")  AND Convert(datetime, tblStrs.dispatch_date, 108) BETWEEN Convert(datetime, '" + Strings.Format(dtStartDate, "dd-MMM-yyyy hh:mm tt") + "',108) AND Convert(datetime, '" + Strings.Format(dtEndDate, "dd-MMM-yyyy hh:mm tt") + "',108) AND (tblDefProductPrice.end_date IS NULL) GROUP BY tblStrItems.Product_Item_ID ORDER BY tblStrItems.Product_Item_ID";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable GetSalesAndSalesReturn(int intShopId, DateTime dtStartDate, DateTime dtEndDate)
	{
		try
		{
			string selectCommandText = "SELECT test.Product_Item_ID, (SUM(test.salesqty)+SUM(isnull(test.returnqty,0))) AS TotalSalesQty, (SUM(test.salesamount)+SUM(isnull(test.returnamount,0))) AS TotalSalesAmount, isnull(SUM(test.returnqty),0) AS ReturnQty, isnull(SUM(test.returnamount),0) AS ReturnAmount, (sum(test.Discount)+sum(test.Mem_Discount)+sum(test.mark_discount)-sum(test.adjustment_amount)) as Discount  From (SELECT tblProductItem.Product_item_ID, abs(tblSalesLineItems.qty) AS SalesQty, (tblSalesLineItems.Unit_price * abs(tblSalesLineItems.qty)) AS SalesAmount, CASE WHEN tblsaleslineitems.qty < 0 THEN isnull(tblsaleslineitems.qty,0) END AS ReturnQty, CASE WHEN tblsaleslineitems.qty < 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.unit_price) END AS ReturnAmount, isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0) as Discount, isnull(tblsaleslineitems.mem_discount_amount,0)* isnull(tblsaleslineitems.qty,0) as Mem_Discount, (isnull(tblsales.Mark_Discount,0)* ((tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty),0))/(SELECT CASE WHEN SUM(unit_price * abs(qty))=0 THEN 1 ELSE SUM(unit_price * abs(qty)) END FROM tblsaleslineitems WHERE sale_id = tblsales.sale_id AND shop_id = tblsales.shop_id))) AS mark_discount, (isnull(tblsales.adjustment_amount,0)* ((tblSalesLineItems.Unit_price * isnull(abs(tblSalesLineItems.qty),0))/(SELECT CASE WHEN SUM(unit_price * abs(qty))=0 THEN 1 ELSE SUM(unit_price * abs(qty)) END FROM tblsaleslineitems WHERE sale_id = tblsales.sale_id AND shop_id = tblsales.shop_id))) AS adjustment_amount, tblSales.Sale_date FROM tblSalesLineItems INNER JOIN  tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.product_item_id = tblProductItem.product_item_id  INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID WHERE (tblSales.shop_id = " + Conversions.ToString(intShopId) + ") AND LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(dtStartDate, "yyyy-MM-dd") + "' AND  '" + Strings.Format(dtEndDate, "yyyy-MM-dd") + "' )as test group by test.Product_Item_ID order by test.Product_Item_ID";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable GetProductionInAndOut(int intShopId, DateTime dtStartDate, DateTime dtEndDate)
	{
		try
		{
			string selectCommandText = "SELECT Production.Product_Item_ID, sum(isnull(Production.StockOut,0)) as SOQty, sum(isnull(Production.stockoutAmount,0)) as SOAmt, sum(isnull(Production.stockin,0)) as SIQty, sum(isnull(Production.stockinamount,0)) as SIAmt From  (select tblProductItem.Product_Item_ID, CASE WHEN tblProductionInventory.transfer_quantity < 0 THEN abs(isnull(tblProductionInventory.transfer_quantity,0)) END AS StockOut, CASE WHEN tblProductionInventory.transfer_quantity < 0 THEN abs(isnull(tblProductionInventory.transfer_quantity * tblDefProductPrice.product_price,0)) END AS StockOutAmount, CASE WHEN tblProductionInventory.transfer_quantity > 0 THEN isnull(tblProductionInventory.transfer_quantity,0) END AS StockIn, CASE WHEN tblProductionInventory.transfer_quantity > 0 THEN isnull(tblProductionInventory.transfer_quantity * tblDefProductPrice.product_price,0) END AS StockInAmount FROM tblProductItem INNER JOIN tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID WHERE LEFT(CONVERT(varchar, tblProductionInventory.transaction_date, 120), 10) between '" + Strings.Format(dtStartDate, "yyyy-MM-dd") + "' and '" + Strings.Format(dtEndDate, "yyyy-MM-dd") + "' AND (tblProductionInventory.shop_id =" + Conversions.ToString(intShopId) + ")  AND (tblDefProductPrice.end_date IS NULL) ) as Production GROUP BY Product_Item_ID ORDER BY Product_Item_ID";
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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
}
