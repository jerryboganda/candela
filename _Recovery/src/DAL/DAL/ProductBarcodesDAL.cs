using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ProductBarcodesDAL
{
	private double ShopBaseCurrency;

	public ProductBarcodesDAL()
	{
		ShopBaseCurrency = 1.0;
	}

	public DataTable GetProductsByLineItemIds(string strLineItemIds)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		try
		{
			string selectCommandText = "SELECT DISTINCT '(' + tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name AS Product_number, tblDefProducts.product_id  FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id WHERE (tblDefProducts.status=1 and tblDefLineItems.line_item_id in (" + strLineItemIds + ")) ORDER BY '(' + tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
			DataTable dataTable = new DataTable();
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable GetSizesByLineItemIds(string strLineItemIds)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		try
		{
			string selectCommandText = "SELECT '(' + tblDefLineItems.product_code + ')  ' + '(' + tblDefSizes.field_code + ') ' + tblDefSizes.field_name AS Sizes,  tblDefSizes.size_id FROM tblDefSizes  INNER JOIN tblDefLineItems ON tblDefSizes.line_item_id = tblDefLineItems.line_item_id  WHERE     (tblDefLineItems.line_item_id IN (" + strLineItemIds + ")) ORDER BY tblDefLineItems.sort_order , tblDefSizes.sort_order";
			DataTable dataTable = new DataTable();
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable GetCombinationsByLineItemIds(string strLineItemIds)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		try
		{
			string selectCommandText = "SELECT '(' + tblDefLineItems.product_code + ')   ' + '(' + tblDefCombinitions.field_code + ')   ' + tblDefCombinitions.field_name AS Comb,  tblDefCombinitions.combinition_id  FROM tblDefCombinitions  INNER JOIN tblDefLineItems ON tblDefCombinitions.line_item_id = tblDefLineItems.line_item_id  WHERE (tblDefCombinitions.line_item_id in (" + strLineItemIds + "))  ORDER BY tblDefLineItems.sort_order, tblDefCombinitions.sort_order, tblDefCombinitions.field_name";
			DataTable dataTable = new DataTable();
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable GetCombinationsByProductIds(string strProductIds)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		try
		{
			string selectCommandText = "SELECT DISTINCT '(' + tblDefLineItems.product_code + ')' + '(' + tblDefCombinitions.field_code + ')' + tblDefCombinitions.field_name AS Comb,  tblDefCombinitions.combinition_id, tblDefCombinitions.sort_order  FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.Product_id = tblProductItem.Product_id  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id WHERE tblDefProducts.product_id IN (" + strProductIds + ") ORDER BY tblDefCombinitions.sort_order, '(' + tblDefLineItems.product_code + ')' + '(' + tblDefCombinitions.field_code + ')' + tblDefCombinitions.field_name";
			DataTable dataTable = new DataTable();
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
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

	public DataTable GenerateReport(string strLineItemIds, string strProductIds, string strSizeIds, string strCombinationIds, string strStandardCombinationIds, int intShopId, bool Discounted_Price = false, bool Previous_Price = false, double ShopBaseCurrency = 1.0, int ShopID = 0)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		checked
		{
			try
			{
				int num = ((!global::Utility.Utility.gblnMultiCurrencyON) ? intShopId : ShopID);
				string selectCommandText = ((intShopId == 0) ? ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT     tblProductItem.Product_Item_ID, case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],           tblDefSizes.field_Name [Size], tblDefCombinitions.field_Name AS Colour, 0 AS Qty, Case when (ShopBasePrice.item_id is null) Then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency), " Else ShopBasePrice.Price End as product_price, tblDefProducts.Product_number,"), "           isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,"), "                   (SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,  "), "    isnull (tblDefPackagingCodes.Field_name, '')  AS Atbs5 ,       isnull (tblDefCalendarSeasons.Field_name, '') AS Atbs6, 'Delete' as [Delete],  "), "    tbldefproducts.Other_code As Vendor_Code,PT.Engl_Us as [Purchase_type]"), "             FROM         tblProductItem INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN"), "                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN"), "                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN"), "                     tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN"), "                     tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id "), "    LEFT OUTER JOIN tblDefPackagingCodes on tblDefPackagingCodes.packaging_code_id = tblDefProducts.packaging_code_id   "), "    LEFT OUTER JOIN tblDefCalendarSeasons on tblDefCalendarSeasons.calendar_season_id = tblDefProducts.calendar_season_id  "), "       LEFT OUTER JOIN         tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId  LEFT OUTER JOIN              tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id"), " LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= "), Conversions.ToString(ShopID)), " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id "), "  WHERE tblProductItem.Product_ID IN ("), strProductIds), ") AND tblProductItem.Size_ID IN ("), strSizeIds), ") AND (tblDefProductPrice.end_date IS NULL)"), " "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCombinationIds, "", TextCompare: true) == 0, "", " AND (tblProductItem.Combinition_ID IN (" + strCombinationIds + "))")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strStandardCombinationIds, "", TextCompare: true) == 0, "", " AND tblDefProductCombinitions.Combinition_ID IN (" + strStandardCombinationIds + ")")), ""), "  AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)"), "  ORDER BY  tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code")) : ("SELECT     tblProductItem.Product_Item_ID, case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],           tblDefSizes.field_Name [Size], tblDefCombinitions.field_Name AS Colour, 0 AS Qty, Case when (ShopBasePrice.item_id is null) Then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " Else ShopBasePrice.Price End as product_price, tblDefProducts.Product_number,           isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,                   (SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,      isnull (tblDefPackagingCodes.Field_name, '')  AS Atbs5 ,       isnull (tblDefCalendarSeasons.Field_name, '') AS Atbs6, 'Delete' as [Delete],      tbldefproducts.Other_code As Vendor_Code,PT.Engl_Us as [Purchase_type]             FROM         tblProductItem INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                     tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN                     tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id     LEFT OUTER JOIN tblDefPackagingCodes on tblDefPackagingCodes.packaging_code_id = tblDefProducts.packaging_code_id       LEFT OUTER JOIN tblDefCalendarSeasons on tblDefCalendarSeasons.calendar_season_id = tblDefProducts.calendar_season_id         LEFT OUTER JOIN         tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId  LEFT OUTER JOIN              tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(ShopID) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id   WHERE tblProductItem.Product_ID IN (" + strProductIds + ") AND (tblDefProductPrice.end_date IS NULL)  AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)  ORDER BY  tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code")) : (Discounted_Price ? ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT     tblProductItem.Product_Item_ID, case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],           tblDefSizes.field_Name [Size], tblDefCombinitions.field_Name AS Colour, 0 AS Qty, Case when (ShopBasePrice.Item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency), " else ShopBasePrice.Price End as product_price, tblDefProducts.Product_number,"), "           isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,"), "                   (SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,  "), "  isnull (tblDefPackagingCodes.Field_name, '')  AS Atbs5 ,       isnull (tblDefCalendarSeasons.Field_name, '') AS Atbs6, 'Delete' as [Delete],  "), "    tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]"), "             FROM         tblProductItem INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN"), "                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN"), "                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN"), "                     tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN"), "                     tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id "), " LEFT OUTER JOIN tblDefPackagingCodes on tblDefPackagingCodes.packaging_code_id = tblDefProducts.packaging_code_id LEFT OUTER JOIN tblDefCalendarSeasons on tblDefCalendarSeasons.calendar_season_id = tblDefProducts.calendar_season_id "), " LEFT OUTER JOIN         tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN"), "                    tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id"), " LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= "), Conversions.ToString(ShopID)), " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id "), "  WHERE tblProductItem.Product_ID IN ("), strProductIds), ") AND tblProductItem.Size_ID IN ("), strSizeIds), ") AND (tblDefProductPrice.end_date IS NULL)"), " "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCombinationIds, "", TextCompare: true) == 0, "", " AND (tblProductItem.Combinition_ID IN (" + strCombinationIds + "))")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strStandardCombinationIds, "", TextCompare: true) == 0, "", " AND tblDefProductCombinitions.Combinition_ID IN (" + strStandardCombinationIds + ")")), ""), "  AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)"), "  ORDER BY  tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code")) : ("SELECT     tblProductItem.Product_Item_ID, case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],           tblDefSizes.field_Name [Size], tblDefCombinitions.field_Name AS Colour, 0 AS Qty, Case when (ShopBasePrice.Item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " else ShopBasePrice.Price End as product_price, tblDefProducts.Product_number,           isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,                   (SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,    isnull (tblDefPackagingCodes.Field_name, '')  AS Atbs5 ,       isnull (tblDefCalendarSeasons.Field_name, '') AS Atbs6, 'Delete' as [Delete],      tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]             FROM         tblProductItem INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                     tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN                     tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id  LEFT OUTER JOIN tblDefPackagingCodes on tblDefPackagingCodes.packaging_code_id = tblDefProducts.packaging_code_id LEFT OUTER JOIN tblDefCalendarSeasons on tblDefCalendarSeasons.calendar_season_id = tblDefProducts.calendar_season_id  LEFT OUTER JOIN         tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN                    tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(ShopID) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id   WHERE tblProductItem.Product_ID IN (" + strProductIds + ") AND (tblDefProductPrice.end_date IS NULL)  AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)  ORDER BY  tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code")) : ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" SELECT     tblProductItem.Product_Item_ID, case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],   tblDefSizes.field_Name [Size], tblDefCombinitions.field_Name AS Colour, isnull(tblShopProductInventory.quantity,0) AS Qty,Case when(ShopBasePrice.item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency), " else ShopBasePrice.Price End as product_price,"), "        tblDefProducts.Product_number, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,(SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,  "), "     isnull (tblDefPackagingCodes.Field_name, '')  AS Atbs5 ,       isnull (tblDefCalendarSeasons.Field_name, '') AS Atbs6, 'Delete' as [Delete],   "), "    tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]"), "  FROM         tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN "), "                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN    tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN"), "                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN"), "                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), "                      LEFT OUTER JOIN"), "                      tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND     tblDefLineItems.line_item_id = tblDefCategory.line_item_id "), "   LEFT OUTER JOIN tblDefPackagingCodes on tblDefPackagingCodes.packaging_code_id = tblDefProducts.packaging_code_id LEFT OUTER JOIN tblDefCalendarSeasons on tblDefCalendarSeasons.calendar_season_id = tblDefProducts.calendar_season_id   "), "                     LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN"), "                      tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id"), " LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= "), Conversions.ToString(num)), " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id "), " Left outer JOIN (Select Product_Item_ID,tblShopProductInventory.quantity from tblShopProductInventory where (tblShopProductInventory.shop_id = "), Conversions.ToString(intShopId)), ") AND (tblShopProductInventory.quantity > 0)) "), " tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID "), "  WHERE tblProductItem.Product_ID IN ("), strProductIds), ") AND tblProductItem.Size_ID IN ("), strSizeIds), ") AND (tblDefProductPrice.end_date IS NULL)"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCombinationIds, "", TextCompare: true) == 0, "", " AND (tblProductItem.Combinition_ID IN (" + strCombinationIds + "))")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strStandardCombinationIds, "", TextCompare: true) == 0, "", " AND tblDefCombinitions.Combinition_ID IN (" + strStandardCombinationIds + ")")), ""), " AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) "), " ORDER BY tblDefProducts.Product_number, tblDefProducts.sort_order, tblDefSizes.field_code, tblDefSizes.sort_order, tblDefCombinitions.field_code, tblDefCombinitions.sort_order")) : (" SELECT     tblProductItem.Product_Item_ID, case when(tblDefLineItems.IsAssortmentEnabled = 1) then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],   tblDefSizes.field_Name [Size], tblDefCombinitions.field_Name AS Colour, Isnull(tblShopProductInventory.quantity,0) AS Qty,Case when(ShopBasePrice.item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " else ShopBasePrice.Price End as product_price,        tblDefProducts.Product_number, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,(SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,       isnull (tblDefPackagingCodes.Field_name, '')  AS Atbs5 ,       isnull (tblDefCalendarSeasons.Field_name, '') AS Atbs6, 'Delete' as [Delete],       tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]  FROM         tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                       tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN    tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id                       LEFT OUTER JOIN                      tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND     tblDefLineItems.line_item_id = tblDefCategory.line_item_id    LEFT OUTER JOIN tblDefPackagingCodes on tblDefPackagingCodes.packaging_code_id = tblDefProducts.packaging_code_id LEFT OUTER JOIN tblDefCalendarSeasons on tblDefCalendarSeasons.calendar_season_id = tblDefProducts.calendar_season_id                        LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN                      tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(num) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  Left outer JOIN (Select Product_Item_ID,tblShopProductInventory.quantity from tblShopProductInventory where (tblShopProductInventory.shop_id = " + Conversions.ToString(intShopId) + ") AND (tblShopProductInventory.quantity > 0))  tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID   WHERE tblProductItem.Product_ID IN (" + strProductIds + ") AND (tblDefProductPrice.end_date IS NULL) AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)  ORDER BY tblDefProducts.Product_number, tblDefProducts.sort_order, tblDefSizes.field_code, tblDefSizes.sort_order, tblDefCombinitions.field_code, tblDefCombinitions.sort_order"))));
				decimal num2 = 0m;
				DataTable dataTable = new DataTable();
				sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = "Discount";
				dataColumn.DataType = typeof(double);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.ColumnName = "PrePrice";
				dataColumn2.DataType = typeof(double);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.ColumnName = "ManufacturingDate";
				dataColumn3.DataType = typeof(DateTime);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.ColumnName = "Expiry Date";
				dataColumn4.DataType = typeof(DateTime);
				dataTable.Columns.Add(dataColumn);
				dataTable.Columns.Add(dataColumn2);
				dataTable.Columns.Add(dataColumn3);
				dataTable.Columns.Add(dataColumn4);
				dataTable.Columns["ManufacturingDate"].SetOrdinal(dataTable.Columns["Atbs6"].Ordinal + 1);
				dataTable.Columns["Expiry Date"].SetOrdinal(dataTable.Columns["Atbs6"].Ordinal + 2);
				if (Discounted_Price)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2];
						object left = row["product_price"];
						int productItemID = Conversions.ToInteger(row["Product_Item_ID"]);
						DateTime saleDateTime = Conversions.ToDate(Strings.Format(DateTime.Now.Date, "dd/MMM/yyyy") + " " + Strings.Format(DateTime.Now, "hh:m tt"));
						double dblItemPrice = Conversions.ToDouble(row["product_price"]);
						int _DiscountID = 0;
						int QtyofX = 0;
						bool IsBuyXGetYFreeDisc = false;
						int DiscountType = 0;
						array[0] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(left, SaleAndReturnDAL.GetSKUDiscountValue(intShopId, productItemID, saleDateTime, dblItemPrice, 0.0, ref _DiscountID, _ApplyCutPieceDiscount: false, IsLoyalityClub: false, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, 0.0, ref DiscountType));
						array[1] = global::Utility.Utility.gintAmountRound;
						object[] array2 = array;
						bool[] array3 = new bool[2] { false, true };
						object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
						if (array3[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
						}
						row["Discount"] = RuntimeHelpers.GetObjectValue(obj);
					}
				}
				if (Previous_Price)
				{
					selectCommandText = ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("  Select tblProductItem.Product_Item_ID, tblDefProductPrice.product_price FROM         tblDefProductPrice INNER JOIN  (SELECT     MAX(end_date) AS end_date, product_item_id    FROM          tblDefProductPrice  WHERE(end_date Is Not NULL)             GROUP BY product_item_id) AS Pricee ON tblDefProductPrice.product_item_id = Pricee.product_item_id AND    tblDefProductPrice.end_date = Pricee.end_date INNER JOIN   tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID           and tblProductItem.Product_ID IN (" + strProductIds + ") ") : ("  Select tblProductItem.Product_Item_ID, tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " product_price FROM         tblDefProductPrice INNER JOIN  (SELECT     MAX(end_date) AS end_date, product_item_id    FROM          tblDefProductPrice  WHERE(end_date Is Not NULL)             GROUP BY product_item_id) AS Pricee ON tblDefProductPrice.product_item_id = Pricee.product_item_id AND    tblDefProductPrice.end_date = Pricee.end_date INNER JOIN   tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID           and tblProductItem.Product_ID IN (" + strProductIds + ") "));
					DataTable dataTable2 = new DALReports().GetDataTable(selectCommandText);
					dataTable2?.Constraints.Add("Product_Item_ID", dataTable2.Columns["Product_Item_ID"], primaryKey: true);
					if (dataTable2 != null)
					{
						foreach (DataRow row2 in dataTable.Rows)
						{
							DataRow dataRow3 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row2["Product_Item_ID"]));
							if (dataRow3 != null)
							{
								row2["PrePrice"] = RuntimeHelpers.GetObjectValue(dataRow3[1]);
							}
						}
					}
				}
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

	public DataTable GenerateReportNestedBarcode(string ProductItemId, int ShopID = 0)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		try
		{
			empty = " select BC.AlternateBarcode_Id as product_item_id, BC.Barcode as [Product Code], BC.Unit as [Product Name],'' as [Size], '' as [Colour], BC.Qty, Case when (ShopBasePrice.item_id is null) Then BCP.Price  Else ShopBasePrice.Price End as   [Product_Price], BC.Barcode as [Product_number], '' as Atbs1, '' as Atbs2, '' as Atbs3,'' as Atbs4, '' as Atbs5, '' as Atbs6, '' as ManufacturingDate, '' as [Expiry Date], 'Delete' as [Delete], '' as   Vendor_code, '' as Purchase_Type, 0 as Discount, 0 as  PrePrice  from tbldefProductAlternateBarcode BC Inner Join  tblProductItem PI on PI.Product_Item_Id = BC.Product_Item_Id Inner join   ( Select Max(AlternateBarcodePrice_ID) as ID, AlternateBarcode_ID, Price from tblDefproductAlternateBarcodePrice Where(Convert(varchar, start_date, 111) <=   GETDATE() and End_date is null) Group By AlternateBarcode_ID, Price ) BCP ON BC.AlternateBarcode_Id = BCP.AlternateBarcode_Id  LEFT OUTER JOIN (select Item_id, price,Nested_ID from tblDefNestedProductPriceShopBased where Shop_id= " + Conversions.ToString(ShopID) + " ) ShopBasePrice on  BC.AlternateBarcode_ID = ShopBasePrice.Nested_ID   Where PI.Product_Id in (" + ProductItemId + ")  ";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static void FillBarcodeData(DataTable dt, ProductBarcode objProductBarcode, bool isdiscountenable = false, bool PreviosPriceCheck = false, string ShopCurrency = "Rs")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				if (objProductBarcode.WithSizeColor)
				{
					objProductBarcode.MaxProductCode = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) + 8;
				}
				else
				{
					objProductBarcode.MaxProductCode = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
				}
				string text = "DELETE FROM TmpLabels";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				DataView defaultView = dt.DefaultView;
				defaultView.Sort = "[Product Code] ASC";
				dt = defaultView.ToTable();
				int num = dt.Rows.Count - 1;
				int num2 = 0;
				string expiryDate = default(string);
				string expiryDate2 = default(string);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow dataRow = dt.Rows[num2];
					int num5 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Qty"])) ? 1 : Convert.ToInt16(RuntimeHelpers.GetObjectValue(dataRow["Qty"])));
					int num6 = num5;
					int num7 = 1;
					while (true)
					{
						int num8 = num7;
						num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						if (dataRow["Product Code"].ToString().Length <= objProductBarcode.MaxProductCode)
						{
							string productCode = Convert.ToString(dataRow["Product Code"].ToString().Replace("'", "''"));
							string combinition = Convert.ToString(dataRow["Colour"].ToString().Replace("'", "''"));
							string size = Convert.ToString(dataRow["Size"].ToString().Replace("'", "''"));
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProductBarcode.BarcodeName, "40/Sheet with GRN Expiry Date", TextCompare: true) == 0)
							{
								expiryDate = new ProductBarcodesDAL().GetExpiryDate(sqlTransaction, productCode, combinition, size);
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProductBarcode.BarcodeName, "Zebra Labels", TextCompare: true) == 0)
							{
								expiryDate2 = new ProductBarcodesDAL().GetExpiryDate(sqlTransaction, productCode, combinition, size, "Zebra Labels");
							}
							text = (isdiscountenable ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price, prod_atbs1, prod_atbs2, prod_atbs3, prod_atbs4, prod_atbs5, prod_atbs6,discount,ShopCurrency,Vendor_Code,GRN_Date,GRN_Exp_Date,Purchase_type) VALUES ('" + global::Utility.Utility.GetSystemConfigurationValue("Label_Company_Name").ToString().Replace("'", "''"), "', '"), dataRow["Product Code"].ToString().Replace("'", "''")), "', '"), dataRow["Product Name"].ToString().Replace("'", "''")), "', '"), dataRow["Size"].ToString().Replace("'", "''")), "', '"), dataRow["Colour"].ToString().Replace("'", "''")), "', "), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["product_price"])), 0.0, RuntimeHelpers.GetObjectValue(dataRow["product_price"]))), ",'"), dataRow["Atbs1"].ToString().Replace("'", "''")), "','"), dataRow["Atbs2"].ToString().Replace("'", "''")), "','"), dataRow["Atbs3"].ToString().Replace("'", "''")), "','"), dataRow["Atbs4"].ToString().Replace("'", "''")), "', '"), dataRow["Atbs5"].ToString().Replace("'", "''")), "', '"), dataRow["Atbs6"].ToString().Replace("'", "''")), "',"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["Discount"])), 0.0, RuntimeHelpers.GetObjectValue(dataRow["Discount"]))), ", '"), ShopCurrency), "', '"), dataRow["Vendor_Code"].ToString().Replace("'", "''")), "',"), Interaction.IIf(expiryDate2 == null, "Null", " '" + expiryDate2 + "'")), ","), Interaction.IIf(expiryDate == null, "Null", " '" + expiryDate + "'")), " ,'"), dataRow["Purchase_type"].ToString().Replace("'", "''")), "')")) : ((!PreviosPriceCheck) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price, prod_atbs1, prod_atbs2, prod_atbs3, prod_atbs4, prod_atbs5, prod_atbs6,ShopCurrency,Vendor_Code,GRN_Date,GRN_Exp_Date,Purchase_type) VALUES ('" + global::Utility.Utility.GetSystemConfigurationValue("Label_Company_Name").ToString().Replace("'", "''"), "', '"), dataRow["Product Code"].ToString().Replace("'", "''")), "', '"), dataRow["Product Name"].ToString().Replace("'", "''")), "', '"), dataRow["Size"].ToString().Replace("'", "''")), "', '"), dataRow["Colour"].ToString().Replace("'", "''")), "', "), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["product_price"])), 0.0, RuntimeHelpers.GetObjectValue(dataRow["product_price"]))), ",'"), dataRow["Atbs1"].ToString().Replace("'", "''")), "','"), dataRow["Atbs2"].ToString().Replace("'", "''")), "','"), dataRow["Atbs3"].ToString().Replace("'", "''")), "','"), dataRow["Atbs4"].ToString().Replace("'", "''")), "', '"), dataRow["Atbs5"].ToString().Replace("'", "''")), "', '"), dataRow["Atbs6"].ToString().Replace("'", "''")), "','"), ShopCurrency), "','"), dataRow["Vendor_Code"].ToString().Replace("'", "''")), "',"), Interaction.IIf(expiryDate2 == null, "Null", " '" + expiryDate2 + "'")), ","), Interaction.IIf(expiryDate == null, "Null", " '" + expiryDate + "'")), ",'"), dataRow["Purchase_type"].ToString().Replace("'", "''")), "')")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price, prod_atbs1, prod_atbs2, prod_atbs3, prod_atbs4, prod_atbs5, prod_atbs6,Previos_Price,ShopCurrency,Vendor_Code,GRN_Date,GRN_Exp_Date,Purchase_type) VALUES ('" + global::Utility.Utility.GetSystemConfigurationValue("Label_Company_Name").ToString().Replace("'", "''"), "', '"), dataRow["Product Code"].ToString().Replace("'", "''")), "', '"), dataRow["Product Name"].ToString().Replace("'", "''")), "', '"), dataRow["Size"].ToString().Replace("'", "''")), "', '"), dataRow["Colour"].ToString().Replace("'", "''")), "', "), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["product_price"])), 0.0, RuntimeHelpers.GetObjectValue(dataRow["product_price"]))), ",'"), dataRow["Atbs1"].ToString().Replace("'", "''")), "','"), dataRow["Atbs2"].ToString().Replace("'", "''")), "','"), dataRow["Atbs3"].ToString().Replace("'", "''")), "','"), dataRow["Atbs4"].ToString().Replace("'", "''")), "', '"), dataRow["Atbs5"].ToString().Replace("'", "''")), "', '"), dataRow["Atbs6"].ToString().Replace("'", "''")), "', "), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["PrePrice"])), 0.0, RuntimeHelpers.GetObjectValue(dataRow["PrePrice"]))), ",' "), ShopCurrency), "', '"), dataRow["Vendor_Code"].ToString().Replace("'", "''")), "',"), Interaction.IIf(expiryDate2 == null, "Null", " '" + expiryDate2 + "'")), ","), Interaction.IIf(expiryDate == null, "Null", " '" + expiryDate + "'")), ",'"), dataRow["Purchase_type"].ToString().Replace("'", "''")), "')"))));
							Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
						}
						num7++;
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

	public DataTable GetProductList(int intShopId, string strWhere, bool Discounted_Price = false, bool Previous_Price = false)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		checked
		{
			try
			{
				string selectCommandText = ((intShopId == 0) ? (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")) ? ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     tblProductItem.Product_Item_ID,  tblDefProducts.Product_number  AS [Product Code], tblDefProducts.item_name [Product Name],           tblDefSizes.field_name [Size], tblDefCombinitions.field_name AS Colour, 0 AS Qty, tblDefProductPrice.product_price, tblDefProducts.Product_number,           isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnUll(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,                   (SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,''AS Atbs5,''AS Atbs6,'Delete' AS [Delete],  tbldefproducts.other_code AS Vendor_Code,PT.Engl_Us as [Purchase_type]              FROM         tblProductItem INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                     tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN                     tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN         tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                    tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id    AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)   " + strWhere + "  ORDER BY  tblDefProducts.Product_number, tblDefProducts.sort_order, tblDefSizes.field_code, tblDefSizes.sort_order, tblDefCombinitions.field_code, tblDefCombinitions.sort_order") : ("SELECT     tblProductItem.Product_Item_ID,  tblDefProducts.Product_number  AS [Product Code], tblDefProducts.item_name [Product Name],           tblDefSizes.field_name [Size], tblDefCombinitions.field_name AS Colour, 0 AS Qty,Case when(ShopBasePrice.item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " else ShopBasePrice.Price End as product_price, tblDefProducts.Product_number,           isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnUll(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,                   (SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,''AS Atbs5,''AS Atbs6,'Delete' AS [Delete],  tbldefproducts.other_code AS Vendor_Code,PT.Engl_Us  as [Purchase_type]             FROM         tblProductItem INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                     tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN                     tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN         tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                    tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id   LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(intShopId) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id   AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)   " + strWhere + "  ORDER BY  tblDefProducts.Product_number, tblDefProducts.sort_order, tblDefSizes.field_code, tblDefSizes.sort_order, tblDefCombinitions.field_code, tblDefCombinitions.sort_order")) : ((!global::Utility.Utility.gblnMultiCurrencyON) ? ("SELECT     tblProductItem.Product_Item_ID,  case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],           tblDefSizes.field_name [Size], tblDefCombinitions.field_name AS Colour, 0 AS Qty, tblDefProductPrice.product_price, tblDefProducts.Product_number,           isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,                   (SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,''AS Atbs5,''AS Atbs6,'Delete' AS [Delete],  tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]             FROM         tblProductItem INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                     tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN                     tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN         tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                    tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id   AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)  " + strWhere + "  ORDER BY  tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code") : ("SELECT     tblProductItem.Product_Item_ID,  case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],           tblDefSizes.field_name [Size], tblDefCombinitions.field_name AS Colour, 0 AS Qty,Case when(ShopBasePrice.item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " else ShopBasePrice.Price End as product_price, tblDefProducts.Product_number,           isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,                   (SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,''AS Atbs5,''AS Atbs6,'Delete' AS [Delete],  tbldefproducts.other_code AS Vendor_Code,PT.Engl_Us as [Purchase_type]              FROM         tblProductItem INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN     tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                     tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id LEFT OUTER JOIN                     tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN         tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                    tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id   LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(intShopId) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id   AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)  " + strWhere + "  ORDER BY  tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code"))) : (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")) ? ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" SELECT     tblProductItem.Product_Item_ID, tblDefProducts.Product_number AS [Product Code], tblDefProducts.item_name [Product Name],   tblDefSizes.field_name [Size], tblDefCombinitions.field_name AS Colour, tblShopProductInventory.quantity AS Qty, tblDefProductPrice.product_price,        tblDefProducts.Product_number, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,(SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,''AS Atbs5,''AS Atbs6,'Delete' AS [Delete],  tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]  FROM         tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN    tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN                      tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN                      tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND     tblDefLineItems.line_item_id = tblDefCategory.line_item_id LEFT OUTER JOIN                      tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                      tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id " + strWhere + "  AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) AND (tblShopProductInventory.shop_id = " + Conversions.ToString(intShopId) + ") AND (tblShopProductInventory.quantity > 0) ORDER BY tblDefProducts.Product_number, tblDefProducts.sort_order, tblDefSizes.field_code, tblDefSizes.sort_order, tblDefCombinitions.field_code, tblDefCombinitions.sort_order") : (" SELECT     tblProductItem.Product_Item_ID, tblDefProducts.Product_number AS [Product Code], tblDefProducts.item_name [Product Name],   tblDefSizes.field_name [Size], tblDefCombinitions.field_name AS Colour, isnull(tblShopProductInventory.quantity,0) AS Qty,Case when(ShopBasePrice.item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " Else ShopBasePrice.Price End As product_price,        tblDefProducts.Product_number, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,(SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,''AS Atbs5,''AS Atbs6,'Delete' AS [Delete],  tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]  FROM         tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                      tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN    tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id                        LEFT OUTER JOIN                      tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND     tblDefLineItems.line_item_id = tblDefCategory.line_item_id LEFT OUTER JOIN                      tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                      tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(intShopId) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  Left outer JOIN (Select Product_Item_ID,tblShopProductInventory.quantity from tblShopProductInventory where (tblShopProductInventory.shop_id = " + Conversions.ToString(intShopId) + ") AND (tblShopProductInventory.quantity > 0))  tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID  " + strWhere + "  AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)  ORDER BY tblDefProducts.Product_number, tblDefProducts.sort_order, tblDefSizes.field_code, tblDefSizes.sort_order, tblDefCombinitions.field_code, tblDefCombinitions.sort_order")) : ((!global::Utility.Utility.gblnMultiCurrencyON) ? (" SELECT     tblProductItem.Product_Item_ID, case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],   tblDefSizes.field_name [Size], tblDefCombinitions.field_name AS Colour, tblShopProductInventory.quantity AS Qty, tblDefProductPrice.product_price,        tblDefProducts.Product_number, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,(SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,''AS Atbs5,''AS Atbs6,'Delete' AS [Delete],  tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]   FROM         tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                       tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN    tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN                      tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN                      tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND     tblDefLineItems.line_item_id = tblDefCategory.line_item_id LEFT OUTER JOIN                      tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN                      tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id " + strWhere + "  AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0) AND (tblShopProductInventory.shop_id = " + Conversions.ToString(intShopId) + ") AND (tblShopProductInventory.quantity > 0) ORDER BY tblDefProducts.Product_number, tblDefProducts.sort_order, tblDefSizes.field_code, tblDefSizes.sort_order, tblDefCombinitions.field_code, tblDefCombinitions.sort_order") : (" SELECT     tblProductItem.Product_Item_ID, case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], tblDefProducts.item_name [Product Name],   tblDefSizes.field_name [Size], tblDefCombinitions.field_name AS Colour, isnull(tblShopProductInventory.quantity,0) AS Qty,Case when(ShopBasePrice.item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(ShopBaseCurrency) + " Else ShopBasePrice.Price End As product_price,        tblDefProducts.Product_number, isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, '') AS Atbs3,(SELECT     config_value        FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,''AS Atbs5,''AS Atbs6,'Delete' AS [Delete],  tbldefproducts.other_Code as Vendor_Code,PT.Engl_Us as [Purchase_type]  FROM         tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN                       tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN    tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN                      tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN                      tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id                        LEFT OUTER JOIN                      tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND     tblDefLineItems.line_item_id = tblDefCategory.line_item_id LEFT OUTER JOIN                      tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductPurchaseType') PT on tblDefProducts.Purchase_Type  = PT.CboId LEFT OUTER JOIN                      tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(intShopId) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  Left outer JOIN (Select Product_Item_ID,tblShopProductInventory.quantity from tblShopProductInventory where (tblShopProductInventory.shop_id = " + Conversions.ToString(intShopId) + ") AND (tblShopProductInventory.quantity > 0))  tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID  " + strWhere + "  AND (tblDefProducts.status = 1) AND (ISNULL(tblDefProducts.Barcode_Print, 0) = 0)  ORDER BY tblDefProducts.Product_number, tblDefProducts.sort_order, tblDefSizes.field_code, tblDefSizes.sort_order, tblDefCombinitions.field_code, tblDefCombinitions.sort_order"))));
				decimal num = 0m;
				DataTable dataTable = new DataTable();
				sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				DataColumn dataColumn = new DataColumn();
				dataColumn.ColumnName = "Discount";
				dataColumn.DataType = typeof(double);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.ColumnName = "PrePrice";
				dataColumn2.DataType = typeof(double);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.ColumnName = "ManufacturingDate";
				dataColumn3.DataType = typeof(DateTime);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.ColumnName = "Expiry Date";
				dataColumn4.DataType = typeof(DateTime);
				dataTable.Columns.Add(dataColumn);
				dataTable.Columns.Add(dataColumn2);
				dataTable.Columns.Add(dataColumn3);
				dataTable.Columns.Add(dataColumn4);
				dataTable.Columns["ManufacturingDate"].SetOrdinal(dataTable.Columns["Atbs6"].Ordinal + 1);
				dataTable.Columns["Expiry Date"].SetOrdinal(dataTable.Columns["Atbs6"].Ordinal + 2);
				if (Discounted_Price)
				{
					foreach (DataRow row in dataTable.Rows)
					{
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2];
						object left = row["product_price"];
						int productItemID = Conversions.ToInteger(row["Product_Item_ID"]);
						DateTime saleDateTime = Conversions.ToDate(Strings.Format(DateTime.Now.Date, "dd/MMM/yyyy") + " " + Strings.Format(DateTime.Now, "hh:m tt"));
						double dblItemPrice = Conversions.ToDouble(row["product_price"]);
						int _DiscountID = 0;
						int QtyofX = 0;
						bool IsBuyXGetYFreeDisc = false;
						int DiscountType = 0;
						array[0] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(left, SaleAndReturnDAL.GetSKUDiscountValue(intShopId, productItemID, saleDateTime, dblItemPrice, 0.0, ref _DiscountID, _ApplyCutPieceDiscount: false, IsLoyalityClub: false, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, 0.0, ref DiscountType));
						array[1] = global::Utility.Utility.gintAmountRound;
						object[] array2 = array;
						bool[] array3 = new bool[2] { false, true };
						object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
						if (array3[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
						}
						row["Discount"] = RuntimeHelpers.GetObjectValue(obj);
					}
				}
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

	public double GetShopBaseCurrency(int Shop_ID)
	{
		string empty = string.Empty;
		double result = 1.0;
		DataTable dataTable = new DataTable();
		try
		{
			empty = "select tblCurrencyRates.Base_to_Currency from tblCurrencyRates  inner join tblShopConfiguration on tblCurrencyRates.Currency_ID = tblShopConfiguration.Config_Value   where tblCurrencyRates.End_Date is null and tblShopConfiguration.Config_name = 'Shop_Default_Currency'  and shop_id = " + Conversions.ToString(Shop_ID) + " ";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = Conversions.ToDouble(dataTable.Rows[0][0]);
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

	public string GetExpiryDate(SqlTransaction trans, string ProductCode, string Combinition, string Size, string Condition = "")
	{
		string empty = string.Empty;
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: true) == 0)
			{
				empty = "select pp.expiry_date from tbldefproducts as p inner join tblproductitem i on p.product_id = i.product_id  inner join tblproductioninventory as pp on pp.product_item_id=i.product_item_id  inner join tbldefsizes as s on i.Size_Id=s.Size_Id inner join tbldefCombinitions as C on c.Combinition_Id=i.Combinition_Id where p.Product_code='" + ProductCode + "' and c.field_name='" + Combinition + "  ' and s.field_name='" + Size + "'  and pp.production_inventory_id =(select max(production_inventory_id) from  tblProductionInventory where tblProductionInventory.Product_Item_Id=i.product_item_id)";
				return Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Zebra Labels", TextCompare: true) == 0)
			{
				empty = "select pp.transaction_date from tbldefproducts as p inner join tblproductitem i on p.product_id = i.product_id  inner join tblproductioninventory as pp on pp.product_item_id=i.product_item_id  inner join tbldefsizes as s on i.Size_Id=s.Size_Id inner join tbldefCombinitions as C on c.Combinition_Id=i.Combinition_Id where p.Product_code='" + ProductCode + "' and c.field_name='" + Combinition + "  ' and s.field_name='" + Size + "'  and pp.production_inventory_id =(select max(production_inventory_id) from  tblProductionInventory where tblProductionInventory.Product_Item_Id=i.product_item_id)";
				return Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
			}
			string result = default(string);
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
