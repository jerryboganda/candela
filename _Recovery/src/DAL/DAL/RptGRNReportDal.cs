using System;
using System.Data;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class RptGRNReportDal
{
	[DebuggerNonUserCode]
	public RptGRNReportDal()
	{
	}

	public DataTable GetRecords(RptGrnReport objRpt)
	{
		try
		{
			string text = " WHERE 1=1 and   (invoice_no <> 'ClosingInv')";
			string text2 = default(string);
			if (Convert.ToBoolean(objRpt.ItemWise))
			{
				text2 = "            SELECT     TOP 100 PERCENT dbo.tblSupplierInvoice.invoice_no, dbo.tblProductionInventory.transaction_date,";
				text2 += "                   dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code AS Product,";
				text2 += "                  dbo.tblDefProducts.item_name AS product_name, dbo.tblDefSizes.field_code AS size_code, dbo.tblDefCombinitions.field_name AS comb_name,";
				text2 += "                    dbo.tblProductionInventory.transfer_quantity,";
				text2 += "                   dbo.tblProductionInventory.Product_Unit_Price -ISNULL(dbo.tblProductionInventory.Product_Discount_amount, 0)";
				text2 += "                   + ISNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0) AS Product_Unit_Price, ISNULL(dbo.tblPurchaseOrders.po_ref_no, 0) AS po_ref_no,";
				text2 += "                   ISNULL(dbo.tblPurchaseOrders.po_no, 0) AS po_no, dbo.tblPurchaseOrders.po_date, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name,";
				text2 += "                   dbo.tblDefSuppliers.field_name AS Supplier_Name, dbo.tblSupplierInvoice.batch_no";
				text2 += "          FROM   dbo.tblDefSizes INNER JOIN";
				text2 += "                    dbo.tblDefProducts INNER JOIN";
				text2 += "                    dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN";
				text2 += "                    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.Combinition_id ON";
				text2 += "                    dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN";
				text2 += "                    dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID LEFT OUTER JOIN";
				text2 += "                    dbo.tblDefProductGroups ON dbo.tblDefProducts.Product_group_id = dbo.tblDefProductGroups.product_group_id LEFT OUTER JOIN";
				text2 += "                    dbo.tblDefSuppliers INNER JOIN";
				text2 += "                    dbo.tblPurchaseOrders RIGHT OUTER JOIN";
				text2 += "                   dbo.tblSupplierInvoice ON dbo.tblPurchaseOrders.po_id = dbo.tblSupplierInvoice.po_id ";
				text2 += "                   and dbo.tblPurchaseOrders.Shop_id = dbo.tblSupplierInvoice.Shop_id and dbo.tblPurchaseOrders.UserType = dbo.tblSupplierInvoice.UserType on";
				text2 += "                  dbo.tblDefSuppliers.supplier_id = dbo.tblSupplierInvoice.supplier_id ON";
				text2 += "                 tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND dbo.tblProductionInventory.batch_no = dbo.tblSupplierInvoice.batch_no";
				text2 += "                 inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id And (tblProductionInventory.batch_type = 'Purchase')";
			}
			else
			{
				text2 += " SELECT     TOP 100 PERCENT Product, product_name, SUM(Qty) AS Qty, field_name, Supplier_Name, SUM(Amount) AS Amount, AVG(Product_Unit_Price)";
				text2 += "                  AS Product_Unit_Price";
				text2 += " FROM         (";
				text2 += "    SELECT     TOP 100 PERCENT dbo.tblDefProducts.Product_number AS Product, dbo.tblDefProducts.item_name AS product_name,";
				text2 += "                       SUM(dbo.tblProductionInventory.transfer_quantity) AS Qty, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name, dbo.tblDefSuppliers.field_name AS Supplier_Name,";
				text2 += "                       SUM(dbo.tblProductionInventory.Product_Unit_Price * dbo.tblProductionInventory.transfer_quantity) AS Amount,";
				text2 += "                        AVG(dbo.tblProductionInventory.Product_Unit_Price) AS Product_Unit_Price";
				text2 += "          FROM   dbo.tblDefSizes INNER JOIN";
				text2 += "                    dbo.tblDefProducts INNER JOIN";
				text2 += "                    dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN";
				text2 += "                    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.Combinition_id ON";
				text2 += "                    dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN";
				text2 += "                    dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID LEFT OUTER JOIN";
				text2 += "                    dbo.tblDefProductGroups ON dbo.tblDefProducts.Product_group_id = dbo.tblDefProductGroups.product_group_id LEFT OUTER JOIN";
				text2 += "                    dbo.tblDefSuppliers INNER JOIN";
				text2 += "                    dbo.tblPurchaseOrders RIGHT OUTER JOIN";
				text2 += "                   dbo.tblSupplierInvoice ON dbo.tblPurchaseOrders.po_id = dbo.tblSupplierInvoice.po_id ON";
				text2 += "                  dbo.tblDefSuppliers.supplier_id = dbo.tblSupplierInvoice.supplier_id ON";
				text2 += "                  tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND dbo.tblProductionInventory.batch_no = dbo.tblSupplierInvoice.batch_no";
			}
			if (objRpt.vendorIDs.ToString().Length > 0)
			{
				text = text + " AND dbo.tblDefSuppliers.field_name = '" + Strings.Replace(objRpt.vendorIDs, "'", "''", 1, -1, CompareMethod.Text) + "'  ";
			}
			if (objRpt.ProductCode.ToString().Length != 0)
			{
				text = text + " AND dbo.tblDefProducts.Product_code  =  '" + Strings.Trim(objRpt.ProductCode) + "'";
			}
			if (objRpt.LineItemIDs.ToString().Length > 0)
			{
				text = text + " AND (dbo.tblDefProducts.line_item_id  = '" + objRpt.LineItemIDs + "')  ";
			}
			if (objRpt.ShopIDs.ToString().Length > 0)
			{
				text = text + "and tblProductionInventory.Shop_id in (" + objRpt.ShopIDs + ")";
			}
			if (Convert.ToBoolean(objRpt.ApplyDate))
			{
				text = text + " AND dbo.tblProductionInventory.transaction_date BETWEEN  '" + Strings.Format(objRpt.FromDate, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(objRpt.ToDate, "yyyy-MM-dd") + " 23:59:59' ";
			}
			text += " AND (dbo.tblProductionInventory.transfer_quantity <> 0)";
			if (Convert.ToBoolean(objRpt.ItemWise))
			{
				text2 += text;
				text2 += "  UNION ALL ";
				text2 += "   SELECT     TOP 100 PERCENT tblSuppPurchaseReturn.return_no AS invoice_no, tblProductionInventory.transaction_date,";
				text2 += "                   tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS Product,";
				text2 += "                  tblDefProducts.item_name AS product_name, tblDefSizes.field_code AS size_code, tblDefCombinitions.field_name AS comb_name,";
				text2 += "                  tblProductionInventory.transfer_quantity , tblProductionInventory.Product_Unit_Price - ISNULL(tblProductionInventory.Product_Discount_amount, 0)";
				text2 += "                  + ISNULL(tblProductionInventory.Sale_Tax_Amount, 0) AS Product_Unit_Price, ISNULL(tblPurchaseOrders.po_ref_no, 0) AS po_ref_no,";
				text2 += "                  ISNULL(tblPurchaseOrders.po_no, 0) AS po_no, tblPurchaseOrders.po_date, ISNULL(tblDefProductGroups.field_name, 'None') AS field_name,";
				text2 += "                  tblDefSuppliers.field_name AS Supplier_Name, tblSupplierInvoice.batch_no";
				text2 += "  FROM         tblDefSizes INNER JOIN";
				text2 += "                      tblProductItem INNER JOIN";
				text2 += "                      tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text2 += "                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID INNER JOIN";
				text2 += "                    tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON";
				text2 += "                      tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN";
				text2 += "                    tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id  LEFT OUTER JOIN";
				text2 += "                    tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN";
				text2 += "                   tblSupplierInvoice RIGHT OUTER JOIN";
				text2 += "                   tblSuppPurchaseReturn INNER JOIN";
				text2 += "                tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id ON";
				text2 += "                tblSupplierInvoice.batch_no = tblSuppPurchaseReturn.invoice_id and tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id LEFT OUTER JOIN";
				text2 += "            tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id AND";
				text2 += "           dbo.tblPurchaseOrders.Shop_id = dbo.tblSupplierInvoice.Shop_id and dbo.tblPurchaseOrders.UserType = dbo.tblSupplierInvoice.UserType ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id and";
				text2 += "          tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno";
				text2 += "          inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ";
				text += " AND (tblProductionInventory.batch_type = 'Return')";
				text2 += Strings.Replace(text, "and   (invoice_no <> 'ClosingInv')", "", 1, -1, CompareMethod.Text);
			}
			else
			{
				text2 += text;
				text2 += "   GROUP BY tblDefProducts.Product_number, tblDefProducts.item_name, tblDefProductGroups.field_name, tblDefSuppliers.field_name";
				text2 += " UNION ALL ";
				text2 += " SELECT     TOP 100 PERCENT dbo.tblDefProducts.Product_number AS Product, dbo.tblDefProducts.item_name AS product_name,";
				text2 += "                       SUM(dbo.tblProductionInventory.transfer_quantity) AS Qty, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name, dbo.tblDefSuppliers.field_name AS Supplier_Name,";
				text2 += "                       SUM(dbo.tblProductionInventory.Product_Unit_Price * dbo.tblProductionInventory.transfer_quantity) AS Amount,";
				text2 += "                        AVG(dbo.tblProductionInventory.Product_Unit_Price) AS Product_Unit_Price";
				text2 += "  FROM         tblDefSizes INNER JOIN";
				text2 += "                      tblProductItem INNER JOIN";
				text2 += "                      tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text2 += "                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID INNER JOIN";
				text2 += "                    tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON";
				text2 += "                      tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN";
				text2 += "                    tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id  LEFT OUTER JOIN";
				text2 += "                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN";
				text2 += "                  tblSupplierInvoice RIGHT OUTER JOIN";
				text2 += "                   tblSuppPurchaseReturn INNER JOIN";
				text2 += "                tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id ON";
				text2 += "            tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id LEFT OUTER JOIN";
				text2 += "            tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND";
				text2 += "          tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno";
				text += " AND (tblProductionInventory.batch_type = 'Return')";
				text2 += Strings.Replace(text, "and   (invoice_no <> 'ClosingInv')", "", 1, -1, CompareMethod.Text);
			}
			if (!Convert.ToBoolean(objRpt.ItemWise))
			{
				text2 += "   GROUP BY tblDefProducts.Product_number, tblDefProducts.item_name, tblDefProductGroups.field_name, tblDefSuppliers.field_name";
				text2 += "                      ORDER BY tblDefProducts.Product_number) A ";
				text2 += " GROUP BY Product, product_name, field_name, Supplier_Name";
				text2 += " Having SUM(Qty) <> 0";
			}
			AtsMonthlySalesReportDal atsMonthlySalesReportDal = new AtsMonthlySalesReportDal();
			return atsMonthlySalesReportDal.GetDataTable(text2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
