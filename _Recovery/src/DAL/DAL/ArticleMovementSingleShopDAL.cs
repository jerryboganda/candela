using System;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class ArticleMovementSingleShopDAL
{
	private DataTable ObjResult;

	public ArticleMovementSingleShopDAL()
	{
		ObjResult = new DataTable();
	}

	private string getProductInformation(DateTime dtFromDate, DateTime dtToDate, string strCriteria)
	{
		string text = " SELECT tblProductItem.Product_Item_ID, tblDefProducts.Product_number,  IsNull ( tblDefProductGroups.field_name, 'None') AS PGroup, IsNull (tblDefCategory.field_name, 'None') AS Category, IsNull ( tblDefDefects.field_name, 'None' ) AS SubCat,  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblDefProducts.item_name AS prodname, tblDefSizes.field_code, tblDefCombinitions.field_name AS combname, 0 AS quantity, 0 AS Amount, 0 AS bAmount, ISNULL(Price.product_price, 0) AS product_price, isnull(Production.Rate, 0) AS Avg_Cost_Price  FROM   tblProductItem INNER JOIN tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  LEFT OUTER JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id  LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id  LEFT OUTER JOIN (SELECT ROUND(ISNULL(SUM(transfer_quantity * Product_Unit_Price) / (CASE WHEN SUM(transfer_quantity) = 0 THEN 1 ELSE SUM(transfer_quantity) END), 0), 2) AS Rate, Product_Item_ID  FROM dbo.tblProductionInventory WHERE (transaction_date <= '" + Strings.Format(dtToDate, "yyyy-MM-dd") + "') GROUP BY Product_Item_ID) Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID  LEFT OUTER JOIN (SELECT     product_item_id, product_price FROM dbo.tblDefProductPrice WHERE (product_price_id IN  (SELECT MAX(product_price_id) AS PriceID FROM dbo.tblDefProductPrice AS tblDefProductPrice_1  WHERE (CONVERT(datetime, CONVERT(varchar, LEFT(start_date, 11), 102), 102) <= '" + Strings.Format(dtToDate, "yyyy-MM-dd") + "')  GROUP BY product_item_id))) AS Price ON dbo.tblProductItem.Product_Item_ID = Price.product_item_id  WHERE 1 = 1 AND " + strCriteria.Replace("AND tblDefProductPrice.end_date Is Null", "") + " AND (tblDefProducts.status = 1)   ";
		string text2 = " SELECT dbo.tblProductItem.Product_Item_ID, SUM(ISNULL(Production.Rate, 0)) AS Rate  FROM dbo.tblProductItem LEFT OUTER JOIN  (SELECT  dbo.tblProductionInventory.Product_Item_ID, dbo.tblSupplierInvoice.shop_id,Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Rate  FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No inner join ((SELECT max(dbo.tblSupplierInvoice.invoice_id) InvID,  dbo.tblProductionInventory.Product_Item_ID FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No Where convert(datetime , left(dbo.tblSupplierInvoice.invoice_date , 11)) <= '" + Strings.Format(dtToDate, "yyyy-MM-dd") + "'  and tblProductionInventory.batch_type = 'Purchase' GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvID=dbo.tblSupplierInvoice.invoice_id  Where convert(datetime , left(dbo.tblSupplierInvoice.invoice_date , 11)) <= '" + Strings.Format(dtToDate.Date, "yyyy-MM-dd") + "' and tblProductionInventory.batch_type = 'Purchase'            ) Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID   GROUP BY dbo.tblProductItem.Product_Item_ID ";
		string text3 = " SELECT dbo.tblProductItem.Product_Item_ID, SUM(ISNULL(Production.Rate, 0)) AS OpRate  FROM dbo.tblProductItem LEFT OUTER JOIN   (SELECT dbo.tblProductionInventory.Product_Item_ID, dbo.tblSupplierInvoice.shop_id,Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Rate  FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No inner join ((SELECT max(dbo.tblSupplierInvoice.invoice_id) InvID,  dbo.tblProductionInventory.Product_Item_ID FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No Where convert(datetime , left(dbo.tblSupplierInvoice.invoice_date , 11)) < '" + Strings.Format(dtFromDate, "yyyy-MM-dd") + "'  GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvID=dbo.tblSupplierInvoice.invoice_id  Where convert(datetime , left(dbo.tblSupplierInvoice.invoice_date , 11)) < '" + Strings.Format(dtFromDate, "yyyy-MM-dd") + "' and tblProductionInventory.batch_type = 'Purchase'          ) Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID  GROUP BY dbo.tblProductItem.Product_Item_ID ";
		return " Select ProductInformation.*, CostPrice.Rate, OpCost.OpRate From ( " + text + ") ProductInformation  left outer join (" + text2 + ") CostPrice on ProductInformation.Product_Item_ID = CostPrice.Product_Item_ID  left outer join (" + text3 + ") OpCost on ProductInformation.Product_Item_ID = OpCost.Product_Item_ID ";
	}

	private string funGetStockMovement(string strShopId, DateTime dtStartDate, DateTime dtEndDate)
	{
		return " SELECT dbo.tblShopProductInventory.Product_Item_ID, SUM(ISNULL(Phy.PhysicalQty, 0)) AS Phy,  SUM(ISNULL(Production.Production, 0)) AS Production, SUM(ISNULL(ProductionOut.Productionout, 0)) AS ProductionOut,  SUM(ISNULL(SI.STockIn, 0)) AS SI, SUM(ISNULL(SO.STockOut, 0)) AS SO, SUM(ISNULL(S.Sales, 0)) AS Sales, SUM(ISNULL(R.SaleReturns, 0)) AS Retn,  SUM(ISNULL(PHY.PhyAmt,0)) AS PhyAmt, SUM(ISNULL(Production.ProductionAmt, 0)) AS productionAmt, SUM(ISNULL(ProductionOut.ProductionOutAmt, 0))  AS productionOutAmt, SUM(ISNULL(SI.STockInAmt, 0)) AS SIAmt, SUM(ISNULL(SO.StockOutAmt, 0)) AS SOAmt, SUM(ISNULL(S.SalesAmt, 0)) AS SalesAmt,  SUM(ISNULL(R.ReturnAmt, 0)) AS ReturnAmt, SUM(ISNULL(PHY.PhybAmt,0)) AS PhyBAmt, SUM(ISNULL(Production.ProductionbAmt, 0)) AS ProductionBAmt, SUM(ISNULL(ProductionOut.ProductionOutbAmt, 0)) AS ProductionOutBAmt, SUM(ISNULL(SI.STockInbAmt, 0)) AS SIbAmt,  SUM(ISNULL(SO.StockOutbAmt, 0)) AS SObAmrt, SUM(ISNULL(S.SalesbAmt, 0)) AS SalesbAmt, SUM(ISNULL(R.returnbAmt, 0)) AS ReturnbAmt FROM tblShopProductInventory LEFT OUTER JOIN  (SELECT dbo.tblPhysicalInventoryItems.shop_id, tblPhysicalInventoryItems.Product_Item_ID, SUM(dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) AS PhysicalQty, SUM((dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * dbo.tblPhysicalInventoryItems.Product_price) AS PhyAmt, SUM((dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * dbo.tblPhysicalInventoryItems.cost_price ) AS PhybAmt  FROM dbo.tblPhysicalInventoryItems  INNER JOIN dbo.tblPhysicalInventoryChecks ON dbo.tblPhysicalInventoryItems.pcheck_id = dbo.tblPhysicalInventoryChecks.pcheck_id AND dbo.tblPhysicalInventoryItems.shop_id = dbo.tblPhysicalInventoryChecks.shop_id  WHERE (convert(datetime, convert(varchar, left( tblPhysicalInventoryChecks.check_date,11),102),102) BETWEEN  '" + Strings.Format(dtStartDate, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtEndDate, "yyyy-MM-dd") + "') AND (dbo.tblPhysicalInventoryChecks.shop_id In (" + strShopId + ")) and ( tblPhysicalInventoryChecks.Status = 'Close')  GROUP BY tblPhysicalInventoryItems.Product_Item_ID, dbo.tblPhysicalInventoryItems.shop_id) PHY ON tblShopProductInventory.product_item_id = PHY.product_item_id AND tblShopProductInventory.shop_id = PHY.Shop_ID LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn ,   SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS STockInAmt,  SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.cost_price, 0)) As STockInbAmt FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN CONVERT (DATETIME , '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + dtEndDate.ToString("yyyy-MM-dd") + " 00:00:00' , 102)) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id In (" + strShopId + "))) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(dbo.tblStrItems.Net_Dispatch_qty), 0) AS StockOut  , (SUM(ISNULL(dbo.tblStrItems.Net_Dispatch_qty, 0) * ISNULL(dbo.tblStrItems.product_price, 0))) AS StockOutAmt, (SUM(ISNULL(dbo.tblStrItems.Net_Dispatch_qty, 0) * ISNULL(dbo.tblStrItems.cost_price, 0))) AS StockOutbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id   WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT (DATETIME , '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + dtEndDate.ToString("yyyy-MM-dd") + " 00:00:00' , 102)) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id In (" + strShopId + "))) SO  ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID  LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID, tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales ,SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) AS SalesAmt ,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) AS SalesbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN CONVERT(DATETIME, '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00', 102) AND CONVERT(DATETIME, '" + dtEndDate.ToString("yyyy-MM-dd") + " 00:00:00', 102) and  (tblSalesLineItems.qty> 0)) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID  HAVING (tblSales.shop_id In (" + strShopId + "))) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns , SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price)*-1 AS ReturnAmt, SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost)   *-1  AS returnbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN  CONVERT(DATETIME, '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00', 102) AND CONVERT(DATETIME, '" + dtEndDate.ToString("yyyy-MM-dd") + " 00:00:00', 102) AND (tblSalesLineItems.qty< 0)) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id In (" + strShopId + "))) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production , SUM(transfer_quantity * price) AS ProductionAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionbAmt FROM  tblProductionInventory WHERE (transfer_quantity > 0) and (convert(datetime, convert(varchar, left( transaction_date,11),102),102) BETWEEN CONVERT (DATETIME , '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + dtEndDate.ToString("yyyy-MM-dd") + " 00:00:00' , 102)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id In (" + strShopId + "))) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID LEFT OUTER JOIN  (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Productionout , SUM(transfer_quantity * price) AS ProductionOutAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionOutbAmt FROM  tblProductionInventory WHERE ( transfer_quantity < 0 ) and  (convert(datetime, convert(varchar, left( transaction_date,11),102),102) BETWEEN CONVERT (DATETIME , '" + dtStartDate.ToString("yyyy-MM-dd") + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + dtEndDate.ToString("yyyy-MM-dd") + " 00:00:00' , 102)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id In (" + strShopId + "))) ProductionOut ON tblShopProductInventory.shop_id = ProductionOut.ShopID AND tblShopProductInventory.Product_Item_ID = ProductionOut.Product_Item_ID  WHERE tblShopProductInventory.shop_id In (" + strShopId + ")  Group By tblShopProductInventory.Product_Item_ID ";
	}

	private DataTable GetStockOpening(DateTime dtFromDate, string strShopID, int ShopCount)
	{
		string strSql = "Exec SP_Get_ItemClosingBalance_MultipleShops '" + Strings.Format(DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate), "yyyy-MM-dd") + "', '" + strShopID + "'," + Conversions.ToString(ShopCount) + ", 'ALL' ";
		DALReports dALReports = new DALReports();
		DataTable dataTable = new DataTable();
		return dALReports.GetDataTable(strSql);
	}

	public DataTable getRecords(int TemplateID)
	{
		string strSql = " Select From_Date, To_Date, Date_Type_Range_Flag_From,Date_type_range_flag_to, Relative_Days_From, Relative_Days_To,  Advance_Query, Shops  From tblReportTemplateMain Where TEMPLATE_MAIN_ID = " + Conversions.ToString(TemplateID);
		DALReports dALReports = new DALReports();
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		bool flag = Conversions.ToBoolean(dataRow["Date_Type_Range_Flag_From"]);
		bool flag2 = Conversions.ToBoolean(dataRow["Date_type_range_flag_to"]);
		DateTime dtFromDate;
		DateTime dtToDate;
		if ((!flag2 && !flag) ? true : false)
		{
			dtFromDate = Conversions.ToDate(dataRow["From_Date"]);
			dtToDate = Conversions.ToDate(dataRow["To_Date"]);
		}
		else if ((flag && !flag2) ? true : false)
		{
			int num = Conversions.ToInteger(dataRow["Relative_days_from"]);
			DateTime dateTime = CBOCollectionDAL.GetServerDateTime().AddDays(num);
			dtFromDate = dateTime;
			dtToDate = Conversions.ToDate(dataRow["To_Date"]);
		}
		else if ((!flag && flag2) ? true : false)
		{
			int num2 = Conversions.ToInteger(dataRow["relative_days_to"]);
			DateTime dateTime2 = CBOCollectionDAL.GetServerDateTime().AddDays(num2);
			dtFromDate = Conversions.ToDate(dataRow["From_Date"]);
			dtToDate = dateTime2;
		}
		else
		{
			int num3 = Conversions.ToInteger(dataRow["Relative_days_from"]);
			DateTime dateTime3 = CBOCollectionDAL.GetServerDateTime().AddDays(num3);
			int num4 = Conversions.ToInteger(dataRow["relative_days_to"]);
			DateTime dateTime4 = CBOCollectionDAL.GetServerDateTime().AddDays(num4);
			dtFromDate = dateTime3;
			dtToDate = dateTime4;
		}
		int shopCount;
		if (dataRow["Shops"].ToString().IndexOf(",") > 0)
		{
			string[] array = Strings.Split(Conversions.ToString(dataRow["Shops"]), ",", -1, CompareMethod.Text);
			shopCount = Information.UBound(array);
		}
		else
		{
			shopCount = 1;
		}
		return ShowResult(dtFromDate, dataRow["Shops"].ToString(), shopCount, dtToDate, dataRow["Advance_Query"].ToString());
	}

	private DataTable ShowResult(DateTime dtFromDate, string strShopID, int ShopCount, DateTime dtToDate, string strCriteria)
	{
		DataSet dataSet = new DataSet();
		DataTable stockOpening = GetStockOpening(dtFromDate, strShopID, ShopCount);
		dataSet.Tables.Add(stockOpening);
		string text = "";
		text = " SELECT TOP 100 PERCENT ProductActicle.Product_Item_ID,  ProductActicle.PGroup, ProductActicle.Category ProductCategory, ProductActicle.SubCat ProductSubCat,  ProductActicle.Product_number, ProductActicle.ProductCode, ProductActicle.prodname,  ProductActicle.field_code AS [Size], ProductActicle.combname,  ProductActicle.product_price, ProductActicle.Avg_Cost_Price , TransStock.SI, TransStock.SIAmt,  TransStock.SIbAmt, TransStock.SO, TransStock.SOAmt, TransStock.SObAmrt, TransStock.Sales, TransStock.SalesAmt, TransStock.SalesbAmt, TransStock.Retn, TransStock.ReturnAmt, TransStock.ReturnbAmt,  TransStock.Sales - TransStock.Retn AS NetS, TransStock.SalesAmt - TransStock.ReturnAmt AS NetSA, TransStock.SalesbAmt - TransStock.ReturnbAmt AS NetSBA, TransStock.Production, TransStock.productionAmt,  TransStock.ProductionBAmt, TransStock.ProductionOut, TransStock.productionOutAmt, TransStock.ProductionOutBAmt, TransStock.Phy , TransStock.PhyAmt, TransStock.PhyBAmt,0 as ChangePrice,0 as ChangeCost, convert(money,0) as A, convert(money,0) as B, convert(money,0) as C, convert(money,0) as OpeningAmt, convert(money,0) as OpeningBAmt, convert(money,0) as ClosingStock, ProductActicle.Rate as OPRate,ProductActicle.OpRate as OpRate1  FROM dbo.tblProductItem INNER JOIN ( " + getProductInformation(dtFromDate, dtToDate, strCriteria) + ") ProductActicle ON dbo.tblProductItem.Product_Item_ID = ProductActicle.Product_Item_ID  LEFT OUTER JOIN  ( " + funGetStockMovement(strShopID, dtFromDate, dtToDate) + ") TransStock ON dbo.tblProductItem.Product_Item_ID = TransStock.Product_Item_ID   ORDER BY ProductActicle.Product_Item_ID, ProductActicle.Product_number, ProductActicle.ProductCode, ProductActicle.field_code, ProductActicle.combname ";
		DALReports dALReports = new DALReports();
		ObjResult = dALReports.GetDataTable(text);
		dataSet.Tables.Add(ObjResult);
		DataRelation relation = new DataRelation("MyRelation", ObjResult.Columns["Product_Item_ID"], stockOpening.Columns["Product_Item_ID"], createConstraints: false);
		dataSet.Relations.Add(relation);
		checked
		{
			int num = ObjResult.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataRow[] childRows = ObjResult.Rows[num2].GetChildRows("MyRelation");
				double num5;
				if (childRows.Length > 0)
				{
					num5 = 0.0;
					DataRow[] array = childRows;
					foreach (DataRow dataRow in array)
					{
						num5 = Conversions.ToDouble(Operators.AddObject(num5, dataRow["ClosingQty"]));
					}
				}
				else
				{
					num5 = 0.0;
				}
				ObjResult.Rows[num2]["ClosingStock"] = num5;
				ObjResult.Rows[num2]["OpeningAmt"] = Operators.MultiplyObject(num5, ObjResult.Rows[num2]["product_price"]);
				ObjResult.Rows[num2]["OpeningBAmt"] = Operators.MultiplyObject(num5, ObjResult.Rows[num2]["OpRate"]);
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SI"])))
				{
					ObjResult.Rows[num2]["SI"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["Retn"])))
				{
					ObjResult.Rows[num2]["Retn"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["Production"])))
				{
					ObjResult.Rows[num2]["Production"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["Phy"])))
				{
					ObjResult.Rows[num2]["Phy"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SO"])))
				{
					ObjResult.Rows[num2]["SO"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["Sales"])))
				{
					ObjResult.Rows[num2]["Sales"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ProductionOut"])))
				{
					ObjResult.Rows[num2]["ProductionOut"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["NetS"])))
				{
					ObjResult.Rows[num2]["NetS"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["OpeningAmt"])))
				{
					ObjResult.Rows[num2]["OpeningAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SIAmt"])))
				{
					ObjResult.Rows[num2]["SIAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ReturnAmt"])))
				{
					ObjResult.Rows[num2]["ReturnAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["productionAmt"])))
				{
					ObjResult.Rows[num2]["productionAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["PhyAmt"])))
				{
					ObjResult.Rows[num2]["PhyAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SOAmt"])))
				{
					ObjResult.Rows[num2]["SOAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SalesAmt"])))
				{
					ObjResult.Rows[num2]["SalesAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["productionOutAmt"])))
				{
					ObjResult.Rows[num2]["productionOutAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["NetSA"])))
				{
					ObjResult.Rows[num2]["NetSA"] = 0;
				}
				ObjResult.Rows[num2]["A"] = Operators.AddObject(Operators.SubtractObject(Operators.SubtractObject(Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(ObjResult.Rows[num2]["ClosingStock"], ObjResult.Rows[num2]["SI"]), ObjResult.Rows[num2]["Retn"]), ObjResult.Rows[num2]["Production"]), ObjResult.Rows[num2]["Phy"]), ObjResult.Rows[num2]["SO"]), ObjResult.Rows[num2]["Sales"]), ObjResult.Rows[num2]["ProductionOut"]);
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["OpeningBAmt"])))
				{
					ObjResult.Rows[num2]["OpeningBAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SIbAmt"])))
				{
					ObjResult.Rows[num2]["SIbAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ReturnbAmt"])))
				{
					ObjResult.Rows[num2]["ReturnbAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ProductionBAmt"])))
				{
					ObjResult.Rows[num2]["ProductionBAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["PhyBAmt"])))
				{
					ObjResult.Rows[num2]["PhyBAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SObAmrt"])))
				{
					ObjResult.Rows[num2]["SObAmrt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["SalesbAmt"])))
				{
					ObjResult.Rows[num2]["SalesbAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["ProductionOutBAmt"])))
				{
					ObjResult.Rows[num2]["ProductionOutBAmt"] = 0;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(ObjResult.Rows[num2]["NetSBA"])))
				{
					ObjResult.Rows[num2]["NetSBA"] = 0;
				}
				double num6 = Conversions.ToDouble(Operators.AddObject(Operators.SubtractObject(Operators.SubtractObject(Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(ObjResult.Rows[num2]["OpeningAmt"], ObjResult.Rows[num2]["SIAmt"]), ObjResult.Rows[num2]["ReturnAmt"]), ObjResult.Rows[num2]["productionAmt"]), ObjResult.Rows[num2]["PhyAmt"]), ObjResult.Rows[num2]["SOAmt"]), ObjResult.Rows[num2]["SalesAmt"]), ObjResult.Rows[num2]["productionOutAmt"]));
				double num7 = Conversions.ToDouble(Operators.AddObject(Operators.SubtractObject(Operators.SubtractObject(Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(ObjResult.Rows[num2]["OpeningBAmt"], ObjResult.Rows[num2]["SIbAmt"]), ObjResult.Rows[num2]["ReturnbAmt"]), ObjResult.Rows[num2]["ProductionBAmt"]), ObjResult.Rows[num2]["PhyBAmt"]), ObjResult.Rows[num2]["SObAmrt"]), ObjResult.Rows[num2]["SalesbAmt"]), ObjResult.Rows[num2]["ProductionOutBAmt"]));
				if (Operators.ConditionalCompareObjectNotEqual(ObjResult.Rows[num2]["A"], 0, TextCompare: true))
				{
					ObjResult.Rows[num2]["B"] = Operators.MultiplyObject(ObjResult.Rows[num2]["A"], ObjResult.Rows[num2]["Product_Price"]);
					ObjResult.Rows[num2]["C"] = Operators.MultiplyObject(ObjResult.Rows[num2]["A"], ObjResult.Rows[num2]["OpRate"]);
				}
				else
				{
					ObjResult.Rows[num2]["B"] = 0;
					ObjResult.Rows[num2]["C"] = 0;
				}
				ObjResult.Rows[num2]["ChangePrice"] = Operators.SubtractObject(ObjResult.Rows[num2]["B"], num6);
				ObjResult.Rows[num2]["ChangeCost"] = Operators.SubtractObject(ObjResult.Rows[num2]["C"], num7);
				num2++;
			}
			ObjResult.Columns.Remove("PGroup");
			ObjResult.Columns.Remove("ProductCategory");
			ObjResult.Columns.Remove("ProductSubCat");
			ObjResult.Columns.Remove("Product_number");
			ObjResult.Columns.Remove("OPRate");
			ObjResult.Columns.Remove("OPRate1");
			ObjResult.Columns["ProductCode"].Caption = "Product Code";
			ObjResult.Columns["prodname"].Caption = "Product Name";
			ObjResult.Columns["combname"].Caption = "Color";
			ObjResult.Columns["product_price"].Caption = "Price";
			ObjResult.Columns["Avg_Cost_Price"].Caption = "Cost Price";
			ObjResult.Columns["SI"].Caption = "Stock In";
			ObjResult.Columns["SIAmt"].Caption = "Stock In Value";
			ObjResult.Columns["SIbAmt"].Caption = "Stock In Cost Value";
			ObjResult.Columns["SO"].Caption = "Stock Out";
			ObjResult.Columns["SOAmt"].Caption = "Stock Out Value";
			ObjResult.Columns["SObAmrt"].Caption = "Stock Out Cost Value";
			ObjResult.Columns["Sales"].Caption = "Sales";
			ObjResult.Columns["SalesAmt"].Caption = "Sales Value";
			ObjResult.Columns["SalesbAmt"].Caption = "Sales Cost Value";
			ObjResult.Columns["Retn"].Caption = "Sales Return";
			ObjResult.Columns["ReturnAmt"].Caption = "Sales Return Value";
			ObjResult.Columns["ReturnbAmt"].Caption = "Sales Return Cost Value";
			ObjResult.Columns["NetS"].Caption = "Net Sales";
			ObjResult.Columns["NetSA"].Caption = "Net Sales Value";
			ObjResult.Columns["NetSBA"].Caption = "Net Sales Cost Value";
			ObjResult.Columns["Production"].Caption = "Purchase In";
			ObjResult.Columns["productionAmt"].Caption = "Purchase In Value";
			ObjResult.Columns["ProductionBAmt"].Caption = "Purchase In Cost Value";
			ObjResult.Columns["ProductionOut"].Caption = "Purchase Out";
			ObjResult.Columns["productionOutAmt"].Caption = "Purchase Out Value";
			ObjResult.Columns["ProductionOutBAmt"].Caption = "Purchase Out Cost Value";
			ObjResult.Columns["Phy"].Caption = "Physical";
			ObjResult.Columns["PhyAmt"].Caption = "Physical Value";
			ObjResult.Columns["PhyBAmt"].Caption = "Physical Cost Value";
			ObjResult.Columns["ChangePrice"].Caption = "Retail Price Change";
			ObjResult.Columns["ChangeCost"].Caption = "Cost Price Change";
			ObjResult.Columns["A"].Caption = "Closing";
			ObjResult.Columns["B"].Caption = "Closing Value";
			ObjResult.Columns["C"].Caption = "Closing Cost Value";
			ObjResult.Columns["OpeningAmt"].Caption = "Opening Value";
			ObjResult.Columns["OpeningBAmt"].Caption = "Opening Cost Value";
			ObjResult.Columns["ClosingStock"].Caption = "Opening";
			return ObjResult;
		}
	}
}
