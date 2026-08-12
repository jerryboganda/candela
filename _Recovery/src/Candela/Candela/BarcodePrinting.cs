using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Neodynamic.SDK.Barcode;
using Utility;

namespace Candela;

public class BarcodePrinting
{
	private int _count;

	private int rowPrinting;

	public int count
	{
		get
		{
			return _count;
		}
		set
		{
			_count = value;
		}
	}

	public BarcodePrinting()
	{
		_count = 0;
		rowPrinting = 0;
	}

	[DllImport("d:\\lumensoft\\tsclib.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void openport([MarshalAs(UnmanagedType.VBByRefStr)] ref string PrinterName);

	[DllImport("d:\\lumensoft\\tsclib.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void closeport();

	[DllImport("d:\\lumensoft\\tsclib.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void setup([MarshalAs(UnmanagedType.VBByRefStr)] ref string LabelWidth, [MarshalAs(UnmanagedType.VBByRefStr)] ref string LabelHeight, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Speed, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Density, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Sensor, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Vertical, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Offset);

	[DllImport("d:\\lumensoft\\tsclib.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void barcode([MarshalAs(UnmanagedType.VBByRefStr)] ref string X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Y, [MarshalAs(UnmanagedType.VBByRefStr)] ref string CodeType, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Height, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Readable, [MarshalAs(UnmanagedType.VBByRefStr)] ref string rotation, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Narrow, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Wide, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Code);

	[DllImport("d:\\lumensoft\\tsclib.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void printerfont([MarshalAs(UnmanagedType.VBByRefStr)] ref string X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Y, [MarshalAs(UnmanagedType.VBByRefStr)] ref string FontName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string rotation, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Xmul, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Ymul, [MarshalAs(UnmanagedType.VBByRefStr)] ref string Content);

	[DllImport("d:\\lumensoft\\tsclib.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void clearbuffer();

	[DllImport("d:\\lumensoft\\tsclib.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void printlabel([MarshalAs(UnmanagedType.VBByRefStr)] ref string NumberOfSet, [MarshalAs(UnmanagedType.VBByRefStr)] ref string NumberOfCopy);

	[DllImport("d:\\lumensoft\\tsclib.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void windowsfont(int X, int Y, int fontheight, int rotation, int fontstyle, int fontunderline, [MarshalAs(UnmanagedType.VBByRefStr)] ref string FaceName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string TextContent);

	public void PrintBarcode(int TemplateID, bool checkLatestPriting = true)
	{
		try
		{
			string strSql = "SELECT * FROM tblBarcodePrinterTemplate where bpID=" + Conversions.ToString(TemplateID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["bpPrinter"], 0, TextCompare: false))
				{
					TSCBarcodePrinting(dataRow);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["bpPrinter"], 1, TextCompare: false))
				{
					ZebraZPLBarcodePrinting(dataRow);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["bpPrinter"], 2, TextCompare: false))
				{
					ZebraEPLBarcodePrinting(dataRow, checkLatestPriting);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void PrintGenericBarcode(string lstProductItemIds, List<int> arrQty, BarcodeTemplateDesigner mNDBCtemplate, DataTable dtTemplates, PrintPageEventArgs e, DataTable dtGrid, int ShopID = 0, int SupplierID = 0, string GRNDate = null, bool isNested = false)
	{
		checked
		{
			try
			{
				string text = "";
				if (dtGrid.Columns["Product Code"] == null)
				{
					dtGrid.Columns.Add("Product Code");
				}
				if (dtGrid.Columns["Category"] == null)
				{
					dtGrid.Columns.Add("Category");
				}
				if (dtGrid.Columns["Sub Category"] == null)
				{
					dtGrid.Columns.Add("Sub Category");
				}
				if (dtGrid.Columns["PGroup"] == null)
				{
					dtGrid.Columns.Add("PGroup");
				}
				if (dtGrid.Columns["Batch"] == null)
				{
					dtGrid.Columns.Add("Batch");
				}
				if (dtGrid.Columns["Supplier ID"] == null)
				{
					dtGrid.Columns.Add("Supplier ID");
				}
				if (dtGrid.Columns["Discount"] == null)
				{
					dtGrid.Columns.Add("Discount");
				}
				if (dtGrid.Columns["Size"] == null)
				{
					dtGrid.Columns.Add("Size");
				}
				if (dtGrid.Columns["Color"] == null)
				{
					dtGrid.Columns.Add("Color");
				}
				if (dtGrid.Columns["product_price"] == null)
				{
					dtGrid.Columns.Add("product_price");
				}
				if (dtGrid.Columns["Tech Details"] == null)
				{
					dtGrid.Columns.Add("Tech Details");
				}
				if (dtGrid.Columns["Manufacturing"] == null)
				{
					dtGrid.Columns.Add("Manufacturing");
				}
				if (dtGrid.Columns["AlternateSKU"] == null)
				{
					dtGrid.Columns.Add("AlternateSKU");
				}
				if (dtGrid.Columns["PrintDate"] == null)
				{
					dtGrid.Columns.Add("PrintDate");
				}
				if (dtGrid.Columns["VATValue"] == null)
				{
					dtGrid.Columns.Add("VATValue");
				}
				if (dtGrid.Columns[global::Utility.Utility.GetSystemConfigurationValue("Life Type")] == null)
				{
					dtGrid.Columns.Add(global::Utility.Utility.GetSystemConfigurationValue("Life Type"));
				}
				if (dtGrid.Columns[global::Utility.Utility.GetSystemConfigurationValue("Age Group")] == null)
				{
					dtGrid.Columns.Add(global::Utility.Utility.GetSystemConfigurationValue("Age Group"));
				}
				if (dtGrid.Columns[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")] == null)
				{
					dtGrid.Columns.Add(global::Utility.Utility.GetSystemConfigurationValue("Packaging Type"));
				}
				if (dtGrid.Columns["Cal Season"] == null)
				{
					dtGrid.Columns.Add("Cal Season");
				}
				if (dtGrid.Columns["Acquire Type"] == null)
				{
					dtGrid.Columns.Add("Acquire Type");
				}
				if (dtGrid.Columns["Purchase Type"] == null)
				{
					dtGrid.Columns.Add("Purchase Type");
				}
				string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
				string right = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute").ToString();
				string text2 = "";
				string text3 = "";
				DataTable dataTable = default(DataTable);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, right, TextCompare: false) == 0)
				{
					string strSql = "select  AttributeCaption, attributeid  from tblDefAttributes ";
					dataTable = new DALReports().GetDataTable(strSql);
					string text4 = "";
					if (dataTable != null)
					{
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
							short num5 = (short)(dtTemplates.Rows.Count - 1);
							short num6 = 0;
							while (true)
							{
								short num7 = num6;
								short num8 = num5;
								if (num7 > num8)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][0].ToString(), dtTemplates.Rows[num6]["bpLabelField"].ToString(), TextCompare: false) == 0)
								{
									if (dtGrid.Columns[dtTemplates.Rows[num6]["bpLabelField"].ToString()] == null)
									{
										dtGrid.Columns.Add(dtTemplates.Rows[num6]["bpLabelField"].ToString());
										text2 = text2 + "," + dataTable.Rows[num2][1].ToString();
									}
									text3 = text3 + "," + dtTemplates.Rows[num6]["bpLabelField"].ToString();
								}
								num6 = (short)unchecked(num6 + 1);
							}
							num2++;
						}
						text3 = Strings.Mid(text3, 2, Strings.Len(text3));
					}
				}
				DataTable dataTable2;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstProductItemIds, "Manual", TextCompare: false) != 0)
				{
					if (isNested)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendLine(" Select BC.AlternateBarcode_Id as Product_Item_ID, BC.Barcode as [Product Code], P.Technical_details as [Tech Details],PT.Engl_Us [Manufacturing], BC.Unit as [Product Name],  ");
						stringBuilder.AppendLine(" SZ.field_name AS Size, C.field_name AS Color, Case When (ShopPrice.Nested_id is Null) Then Price.Price Else ShopPrice.Price End as [Product Price],  ");
						stringBuilder.AppendLine(" CT.field_name AS Category, SubCT.field_name AS [Sub Category], G.field_name AS PGroup, 0 AS [Batch], " + Conversions.ToString(SupplierID) + " As [Supplier ID], 0 As [Discount], PI.CustomerSKUCode as [Alternate Code], convert(nvarchar(12), getdate(), 103) as [Print Date],  ");
						stringBuilder.AppendLine(" vat_type,VAT,case When VAT_type ='0' or VAT_type ='Percentage' then ((Price.price * VAT) /100) else vat end as VATValue ,cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "],tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "], ");
						stringBuilder.AppendLine(" tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "],tblDefCalendarSeasons.field_name as [Cal Season], cboProductAcquireType.field_name as [Acquire Type] ,cboProductPurchaseType.field_name AS [Purchase Type]  from ");
						stringBuilder.AppendLine(" tbldefproductalternatebarcode BC Inner Join TBlProductItem PI ON PI.Product_item_id = BC.Product_item_id ");
						stringBuilder.AppendLine(" Inner join tblDefProducts P on P.Product_Id = PI.Product_Id ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductManufacturedBy') PT on PT.CboId = P.Manufacture_Type ");
						stringBuilder.AppendLine(" INNER JOIN   tblDefSizes SZ ON PI.Size_ID = SZ.size_id INNER JOIN  tblDefCombinitions C ON PI.Combinition_id = C.combinition_id ");
						stringBuilder.AppendLine(" Left outer join (Select Nested_id, Price from tblDefNestedProductPriceShopBased where shop_id = " + Conversions.ToString(ShopID) + ") ShopPrice on ShopPrice.Nested_id = BC.AlternateBarcode_Id ");
						stringBuilder.AppendLine(" Inner Join (Select AlternateBarcode_Id, Price from tblDefproductAlternateBarcodePrice where End_date is null) Price on Price.AlternateBarcode_Id = BC.AlternateBarcode_Id ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN cboProductLifeType ON P.product_life_type = cboProductLifeType.Product_Life_Type_ID  LEFT OUTER JOIN   tblDefCategory CT ON P.category_id = CT.category_id  ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN  tblDefDefects SubCT ON P.subcategory_id = SubCT.defect_id ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN  tblDefProductGroups G ON P.Product_group_id = G.product_group_id ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN  tblDefAgeGroups  ON P.Age_groups_id = tblDefAgeGroups.age_group_id ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN  tblDefPackagingCodes ON p.Packaging_code_id = tblDefPackagingCodes.Packaging_code_id ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN  tblDefCalendarSeasons ON p.calendar_season_id = tblDefCalendarSeasons.calendar_season_id ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN  cboProductAcquireType ON p.Acquire_type = cboProductAcquireType.Product_acquire_type_id ");
						stringBuilder.AppendLine(" LEFT OUTER JOIN  cboProductPurchaseType ON p.Purchase_type = cboProductPurchaseType.Product_purchase_type_id ");
						stringBuilder.AppendLine(" Where BC.Product_item_id in (" + Strings.Trim(lstProductItemIds).Remove(0, 1) + ") ");
						text = stringBuilder.ToString();
					}
					else
					{
						text = "SELECT     tblProductItem.Product_Item_ID,  case when(tblDefLineItems.IsAssortmentEnabled = 1) then   tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else   tblDefProducts.Product_number end AS [Product Code],  tblDefProducts.Technical_details [Tech Details],PT.Engl_Us [Manufacturing],  tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,  Case when(ShopBasePrice.item_id is null) then tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " else ShopBasePrice.Price End as [Product Price], tblDefCategory.field_name AS Category, tblDefDefects.field_name AS [Sub Category], tblDefProductGroups.field_name AS PGroup,  0 AS [Batch], " + Conversions.ToString(SupplierID) + " As [Supplier ID], 0 As [Discount], tblProductItem.CustomerSKUCode as [Alternate Code], convert(nvarchar(12), getdate(), 103) as [Print Date]  , vat_type,VAT,case When VAT_type ='0' or VAT_type ='Percentage' then ((tblDefProductPrice.product_price * VAT) /100) else vat end as VATValue,cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "],  tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "], tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "] ,  tblDefCalendarSeasons.field_name as [Cal Season], cboProductAcquireType.field_name as [Acquire Type] , cboProductPurchaseType.field_name AS [Purchase Type] FROM tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN    tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID  LEFT OUTER JOIN     tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN      tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN   tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id  LEFT OUTER JOIN  tblDefAgeGroups  ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id  LEFT OUTER JOIN  tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.Packaging_code_id LEFT OUTER JOIN  tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id  LEFT OUTER JOIN  cboProductAcquireType ON tblDefProducts.Acquire_type = cboProductAcquireType.Product_acquire_type_id LEFT OUTER JOIN  cboProductPurchaseType ON tblDefProducts.Purchase_type = cboProductPurchaseType.Product_purchase_type_id  LEFT OUTER JOIN (Select CboID, Engl_Us from cboTableCollection where cbotableName = 'cboProductManufacturedBy') PT on PT.CboId = tblDefProducts.Manufacture_Type  LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(ShopID) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice.Item_id   Where tblDefProductPrice.End_Date is Null  AND tblProductItem.Product_Item_ID in (" + Strings.Trim(lstProductItemIds).Remove(0, 1) + ") ";
					}
					dataTable2 = new DALReports().GetDataTable(text);
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtTemplates, "[bpLabelField]='Price with Tax'");
					if (filterDataFromDataTable.Count > 0)
					{
						string empty = string.Empty;
						bool.TryParse(ShopDAL.GetShopConfigurationValue(ShopID, "isShopBasedVAT"), out var result);
						empty = ShopDAL.GetShopConfigurationValue(ShopID, "PriceIncludesVAT");
						bool result2;
						if (Conversions.ToDouble(empty) != 0.0)
						{
							result2 = Conversions.ToDouble(empty) == 1.0;
						}
						else
						{
							bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out result2);
						}
						if (result2)
						{
							dataTable2.Columns["VATValue"].Expression = " iif([Vat_Type]='Percentage' or [Vat_Type]='0' , [Product Price] - ([Product Price]/ (1 + (Vat / 100))),[Vat])";
						}
						else
						{
							dataTable2.Columns["VATValue"].Expression = "iif([Vat_Type]='Percentage' or [Vat_Type]='0' , [Product Price] * (VAT / 100),[Vat])";
						}
						if (result)
						{
							double.TryParse(ShopDAL.GetShopConfigurationValue(ShopID, "VATPercentage"), out var result3);
							dataTable2.Columns["Vat"].Expression = Conversions.ToString(result3);
							dataTable2.Columns["Vat_Type"].Expression = "'Percentage'";
						}
					}
					DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dtTemplates, "[bpLabelField]='Price without Tax'");
					if (filterDataFromDataTable2.Count > 0)
					{
						string empty2 = string.Empty;
						bool.TryParse(ShopDAL.GetShopConfigurationValue(ShopID, "isShopBasedVAT"), out var result4);
						empty2 = ShopDAL.GetShopConfigurationValue(ShopID, "PriceIncludesVAT");
						bool result5;
						if (Conversions.ToDouble(empty2) != 0.0)
						{
							result5 = Conversions.ToDouble(empty2) == 1.0;
						}
						else
						{
							bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out result5);
						}
						if (result5)
						{
							dataTable2.Columns["VATValue"].Expression = " iif([Vat_Type]='Percentage' or [Vat_Type]='0' , [Product Price] - ([Product Price]/ (1 + (Vat / 100))),[Vat])";
						}
						else
						{
							dataTable2.Columns["VATValue"].Expression = "iif([Vat_Type]='Percentage' or [Vat_Type]='0' , [Product Price] * (VAT / 100),[Vat])";
						}
						if (result4)
						{
							double.TryParse(ShopDAL.GetShopConfigurationValue(ShopID, "VATPercentage"), out var result6);
							dataTable2.Columns["Vat"].Expression = Conversions.ToString(result6);
							dataTable2.Columns["Vat_Type"].Expression = "'Percentage'";
						}
					}
					DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dtTemplates, "[bpLabelField]='Tax'");
					if (filterDataFromDataTable3.Count > 0)
					{
						string empty3 = string.Empty;
						bool.TryParse(ShopDAL.GetShopConfigurationValue(ShopID, "isShopBasedVAT"), out var result7);
						empty3 = ShopDAL.GetShopConfigurationValue(ShopID, "PriceIncludesVAT");
						bool result8;
						if (Conversions.ToDouble(empty3) != 0.0)
						{
							result8 = Conversions.ToDouble(empty3) == 1.0;
						}
						else
						{
							bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out result8);
						}
						if (result8)
						{
							dataTable2.Columns["VATValue"].Expression = " iif([Vat_Type]='Percentage' or [Vat_Type]='0' , [Product Price] - ([Product Price]/ (1 + (Vat / 100))),[Vat])";
						}
						else
						{
							dataTable2.Columns["VATValue"].Expression = "iif([Vat_Type]='Percentage' or [Vat_Type]='0' , [Product Price] * (VAT / 100),[Vat])";
						}
						if (result7)
						{
							double.TryParse(ShopDAL.GetShopConfigurationValue(ShopID, "VATPercentage"), out var result9);
							dataTable2.Columns["Vat"].Expression = Conversions.ToString(result9);
							dataTable2.Columns["Vat_Type"].Expression = "'Percentage'";
						}
					}
					foreach (DataRow row in dtGrid.Rows)
					{
						foreach (DataRow row2 in dataTable2.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["Product_Item_ID"], row2["Product_Item_ID"], TextCompare: false))
							{
								row["Product Code"] = RuntimeHelpers.GetObjectValue(row2["Product Code"]);
								row["Product Name"] = RuntimeHelpers.GetObjectValue(row2["Product Name"]);
								row["Size"] = RuntimeHelpers.GetObjectValue(row2["Size"]);
								row["Color"] = RuntimeHelpers.GetObjectValue(row2["Color"]);
								row["product_price"] = RuntimeHelpers.GetObjectValue(row2["Product Price"]);
								row["Category"] = RuntimeHelpers.GetObjectValue(row2["Category"]);
								row["Sub Category"] = RuntimeHelpers.GetObjectValue(row2["Sub Category"]);
								row["PGroup"] = RuntimeHelpers.GetObjectValue(row2["PGroup"]);
								row["Supplier ID"] = RuntimeHelpers.GetObjectValue(row2["Supplier ID"]);
								row["Tech Details"] = RuntimeHelpers.GetObjectValue(row2["Tech Details"]);
								row["Manufacturing"] = RuntimeHelpers.GetObjectValue(row2["Manufacturing"]);
								row["AlternateSKU"] = RuntimeHelpers.GetObjectValue(row2["Alternate Code"]);
								row["PrintDate"] = RuntimeHelpers.GetObjectValue(row2["Print Date"]);
								row["VATValue"] = RuntimeHelpers.GetObjectValue(row2["VATValue"]);
								row[global::Utility.Utility.GetSystemConfigurationValue("Life Type")] = RuntimeHelpers.GetObjectValue(row2[global::Utility.Utility.GetSystemConfigurationValue("Life Type")]);
								row[global::Utility.Utility.GetSystemConfigurationValue("Age Group")] = RuntimeHelpers.GetObjectValue(row2[global::Utility.Utility.GetSystemConfigurationValue("Age Group")]);
								row[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")] = RuntimeHelpers.GetObjectValue(row2[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")]);
								row["Cal Season"] = row2["Cal Season"].ToString();
								row["Acquire Type"] = row2["Acquire Type"].ToString();
								row["Purchase Type"] = row2["Purchase Type"].ToString();
							}
						}
					}
				}
				else
				{
					dataTable2 = dtGrid;
					foreach (DataRow row3 in dtGrid.Rows)
					{
						foreach (DataRow row4 in dataTable2.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3["Product Code"], row4["Product Code"], TextCompare: false))
							{
								row3["Product Name"] = RuntimeHelpers.GetObjectValue(row4["Product Name"]);
								row3["Size"] = RuntimeHelpers.GetObjectValue(row4["Size"]);
								row3["Color"] = RuntimeHelpers.GetObjectValue(row4["Color"]);
								row3["product_price"] = RuntimeHelpers.GetObjectValue(row4["Product_Price"]);
								row3["Category"] = RuntimeHelpers.GetObjectValue(row4["Category"]);
								row3["Sub Category"] = RuntimeHelpers.GetObjectValue(row4["Sub Category"]);
								row3["PGroup"] = RuntimeHelpers.GetObjectValue(row4["PGroup"]);
								row3["Supplier ID"] = RuntimeHelpers.GetObjectValue(row4["Supplier ID"]);
								row3["AlternateSKU"] = RuntimeHelpers.GetObjectValue(row4["AlternateSKU"]);
								row3["PrintDate"] = RuntimeHelpers.GetObjectValue(row4["PrintDate"]);
								row3["VATValue"] = RuntimeHelpers.GetObjectValue(row4["VATValue"]);
								row3[global::Utility.Utility.GetSystemConfigurationValue("Life Type")] = RuntimeHelpers.GetObjectValue(row4[global::Utility.Utility.GetSystemConfigurationValue("Life Type")]);
								row3[global::Utility.Utility.GetSystemConfigurationValue("Age Group")] = RuntimeHelpers.GetObjectValue(row4[global::Utility.Utility.GetSystemConfigurationValue("Age Group")]);
								row3[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")] = RuntimeHelpers.GetObjectValue(row4[global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")]);
								row3["Cal Season"] = row4["Cal Season"].ToString();
								row3["Acquire Type"] = row4["Acquire Type"].ToString();
								row3["Purchase Type"] = row4["Purchase Type"].ToString();
							}
						}
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, right, TextCompare: false) == 0)
				{
					string text5 = "";
					string text6 = "";
					if (Strings.Len(text2) > 0)
					{
						string text7 = "att.attribute";
						int num9 = dataTable.Rows.Count - 1;
						int num10 = 0;
						while (true)
						{
							int num11 = num10;
							int num4 = num9;
							if (num11 > num4)
							{
								break;
							}
							int num12 = dtGrid.Columns.Count - 1;
							int num13 = 20;
							while (true)
							{
								int num14 = num13;
								num4 = num12;
								if (num14 > num4)
								{
									break;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][0], dtGrid.Columns[num13].Caption, TextCompare: false))
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "1", TextCompare: false))
									{
										text7 = "att.attribute1id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "2", TextCompare: false))
									{
										text7 = "att.attribute2id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "3", TextCompare: false))
									{
										text7 = "att.attribute3id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "4", TextCompare: false))
									{
										text7 = "att.attribute4id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "5", TextCompare: false))
									{
										text7 = "att.attribute5id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "6", TextCompare: false))
									{
										text7 = "att.attribute6id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "7", TextCompare: false))
									{
										text7 = "att.attribute7id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "8", TextCompare: false))
									{
										text7 = "att.attribute8id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "9", TextCompare: false))
									{
										text7 = "att.attribute9id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "10", TextCompare: false))
									{
										text7 = "att.attribute10id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "11", TextCompare: false))
									{
										text7 = "att.attribute11id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "12", TextCompare: false))
									{
										text7 = "att.attribute12id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "13", TextCompare: false))
									{
										text7 = "att.attribute13id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "14", TextCompare: false))
									{
										text7 = "att.attribute14id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "15", TextCompare: false))
									{
										text7 = "att.attribute15id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "16", TextCompare: false))
									{
										text7 = "att.attribute16id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "17", TextCompare: false))
									{
										text7 = "att.attribute17id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "18", TextCompare: false))
									{
										text7 = "att.attribute18id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "19", TextCompare: false))
									{
										text7 = "att.attribute19id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "20", TextCompare: false))
									{
										text7 = "att.attribute20id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "21", TextCompare: false))
									{
										text7 = "att.attribute21id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "22", TextCompare: false))
									{
										text7 = "att.attribute22id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "23", TextCompare: false))
									{
										text7 = "att.attribute23id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "24", TextCompare: false))
									{
										text7 = "att.attribute24id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "25", TextCompare: false))
									{
										text7 = "att.attribute25id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "26", TextCompare: false))
									{
										text7 = "att.attribute26id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "27", TextCompare: false))
									{
										text7 = "att.attribute27id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "28", TextCompare: false))
									{
										text7 = "att.attribute28id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "29", TextCompare: false))
									{
										text7 = "att.attribute29id";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num10][1], "30", TextCompare: false))
									{
										text7 = "att.attribute30id";
									}
									text5 = "select av.attributevalue, da.AttributeCaption, p.Product_Item_ID from tblproductattributevalue av inner join tblProductAttribute att on av.AttributeValueID = ";
									text5 += text7;
									text5 = text5 + " inner join tblProductItem p on p.Product_ID = att.productid inner join tblDefAttributes da on da.AttributeID = av.AttributeID  where p.Product_Item_ID in (" + Strings.Trim(lstProductItemIds).Remove(0, 1) + ") ";
									DataTable dataTable3 = new DALReports().GetDataTable(text5);
									if (dataTable3 != null)
									{
										foreach (DataRow row5 in dtGrid.Rows)
										{
											foreach (DataRow row6 in dataTable3.Rows)
											{
												if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row5["Product_Item_ID"], row6["Product_Item_ID"], TextCompare: false))
												{
													row5[dtGrid.Columns[num13].Caption] = RuntimeHelpers.GetObjectValue(row6["attributevalue"]);
												}
											}
										}
									}
								}
								num13++;
							}
							num10++;
						}
					}
				}
				int num15 = 0;
				int num16 = (int)Math.Round(mNDBCtemplate.Rows * mNDBCtemplate.Columns);
				double num17 = 0.0;
				if (!mNDBCtemplate.PrinterType && !mNDBCtemplate.PrinterType)
				{
					num17 = 0.0;
				}
				BarcodeProfessional barcodeProfessional = new BarcodeProfessional();
				switch (Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpBarType"])))
				{
				case 0:
					barcodeProfessional.Symbology = Symbology.Code39;
					break;
				case 1:
					barcodeProfessional.Symbology = Symbology.Code128;
					break;
				case 2:
					barcodeProfessional.Symbology = Symbology.Ean13;
					break;
				}
				double num18 = default(double);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mNDBCtemplate.Scale, BarcodeUnit.Centimeter.ToString(), TextCompare: false) == 0)
				{
					num18 = 37.7953;
					barcodeProfessional.BarcodeUnit = BarcodeUnit.Centimeter;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mNDBCtemplate.Scale, BarcodeUnit.Inch.ToString(), TextCompare: false) == 0)
				{
					num18 = 96.0;
					barcodeProfessional.BarcodeUnit = BarcodeUnit.Inch;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mNDBCtemplate.Scale, BarcodeUnit.Millimeter.ToString(), TextCompare: false) == 0)
				{
					num18 = 3.7795;
					barcodeProfessional.BarcodeUnit = BarcodeUnit.Millimeter;
				}
				barcodeProfessional.BarWidth = mNDBCtemplate.BarWidth;
				barcodeProfessional.BarHeight = mNDBCtemplate.BarHeight;
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtTemplates.Rows[0]["bpBarReadAble"], "1", TextCompare: false))
				{
					barcodeProfessional.DisplayCode = true;
				}
				else
				{
					barcodeProfessional.DisplayCode = false;
				}
				double num19 = (mNDBCtemplate.SheetLeftMargin + num17) * num18;
				double num20 = mNDBCtemplate.SheetTopMargin * num18;
				double num21 = mNDBCtemplate.LabelWidth * num18;
				double num22 = mNDBCtemplate.LabelHeight * num18;
				double num23 = mNDBCtemplate.HorizontalGap * num18;
				double num24 = mNDBCtemplate.VerticalGap * num18;
				dataTable2.AcceptChanges();
				int num25 = 0;
				foreach (int item in arrQty)
				{
					num25 += item;
				}
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Label_Company_Name");
				Image image = default(Image);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["PrintLogo"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (!File.Exists(ModUtlVariables.gstrReportPath + "\\Print Preview\\BarcodeLogo.Png"))
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLogoNotexists"));
						return;
					}
					image = Image.FromFile(ModUtlVariables.gstrReportPath + "\\Print Preview\\BarcodeLogo.Png");
				}
				double num26 = 0.0;
				if (mNDBCtemplate.Rows <= 5.0)
				{
					num26 = 1.75;
				}
				else if (mNDBCtemplate.Rows <= 8.0)
				{
					num26 = 1.65;
				}
				else if (mNDBCtemplate.Rows <= 10.0)
				{
					num26 = 1.45;
				}
				else if (mNDBCtemplate.Rows <= 15.0)
				{
					num26 = 1.2;
				}
				else if (mNDBCtemplate.Rows > 15.0)
				{
					num26 = 1.0;
				}
				int num27 = num25 - 1;
				int num28 = 0;
				while (true)
				{
					int num29 = num28;
					int num4 = num27;
					if (num29 > num4)
					{
						break;
					}
					int num30 = (int)Math.Round(mNDBCtemplate.Columns - 1.0);
					int num31 = 0;
					while (true)
					{
						int num32 = num31;
						num4 = num30;
						if (num32 > num4)
						{
							break;
						}
						if (count == num25)
						{
							e.HasMorePages = false;
							count = 0;
							rowPrinting = 0;
							return;
						}
						if ((num15 > 0 && unchecked(count % num16) == 0) ? true : false)
						{
							e.HasMorePages = true;
							return;
						}
						if (count == getSumQtyWithRows(arrQty))
						{
							rowPrinting++;
						}
						barcodeProfessional.TextAlignment = Alignment.AboveLeft;
						barcodeProfessional.Code = dtGrid.Rows[rowPrinting]["Product Code"].ToString();
						barcodeProfessional.AddChecksum = false;
						barcodeProfessional.DisplayStartStopChar = false;
						barcodeProfessional.Extended = false;
						barcodeProfessional.AutoSize = true;
						barcodeProfessional.Monochrome = Conversions.ToBoolean("True");
						barcodeProfessional.BackColor = Color.White;
						barcodeProfessional.CodeAlignment = Alignment.BelowLeft;
						double num33 = mNDBCtemplate.SheetLeftMargin + mNDBCtemplate.LabelLeftGap + num17 + mNDBCtemplate.LabelWidth * (double)num31 + mNDBCtemplate.HorizontalGap * (double)num31 + Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpBarX"])) - (double)num31 * 1.8 - 2.5;
						double num34 = mNDBCtemplate.SheetTopMargin - 3.5 + mNDBCtemplate.LabelTopGap + mNDBCtemplate.LabelHeight * (double)num28 + mNDBCtemplate.VerticalGap * (double)num28 + Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["bpBarY"])) - (double)num28 * num26;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["PrintRFID"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							PrintLab.OpenPort(dtTemplates.Rows[0]["bpPrinterPort"].ToString());
							PrintLab.PTK_ClearBuffer();
							PrintLab.PTK_DrawBarcode((int)Math.Round(num33 / 0.125 / 5.0), (int)Math.Round(num34 / 0.125 / 5.0), 0, "1", 2, 3, 80, 'B', dtGrid.Rows[rowPrinting]["Product Code"].ToString());
							PrintLab.PTK_RWRFIDLabel(1, 0, 0, 4, 3, ByteArrayToString(dtGrid.Rows[rowPrinting]["Product Code"].ToString()));
						}
						else
						{
							Graphics graphics = e.Graphics;
							PointF pt = new PointF((float)num33, (float)num34);
							barcodeProfessional.DrawOnCanvas(graphics, pt);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["PrintLogo"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							int num35 = 0;
							int num36 = 0;
							num36 = ((!((double)image.Width > Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["nd_LabelWidth"])) * num18)) ? image.Width : ((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[0]["nd_LabelWidth"])) * num18)));
							num35 = (int)Math.Round(5.0 * num18);
							int x = (int)Math.Round(num19 + num21 * (double)num31 + num23 * (double)num31);
							int y = (int)Math.Round(num20 - 3.5 * num18 + num22 * (double)num28 + num24 * (double)num28 - (double)num28 * 1.5 + 8.0);
							e.Graphics.DrawImage(image, x, y, num36, num35);
						}
						bool flag = false;
						foreach (DataRow row7 in dtTemplates.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row7["bpLabelField"].ToString(), "Discounted Price", TextCompare: false) == 0)
							{
								flag = true;
							}
						}
						foreach (DataRow row8 in dtTemplates.Rows)
						{
							int num37 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFont"])) + 8.25);
							FontStyle style = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["isBold"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0) ? FontStyle.Bold : FontStyle.Regular);
							Font font = new Font(barcodeProfessional.Font.FontFamily, num37, style);
							string text8 = row8["Font"].ToString();
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text8, "", TextCompare: false) != 0)
							{
								Font font2 = new Font(text8, num37, style);
								font = font2;
							}
							else
							{
								Font font3 = new Font(barcodeProfessional.Font.FontFamily, num37, style);
								font = font3;
							}
							string text9 = "";
							double num38 = 0.0;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstProductItemIds, "Manual", TextCompare: false) != 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Discount", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Discounted Price", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Product Price", TextCompare: false) == 0)))
							{
								int productItemID = Conversions.ToInteger(dtGrid.Rows[rowPrinting]["Product_Item_ID"]);
								DateTime saleDateTime = Conversions.ToDate(Strings.Format(DateTime.Now.Date, "dd/MMM/yyyy") + " " + Strings.Format(DateTime.Now, "hh:m tt"));
								double dblItemPrice = Conversions.ToDouble(dtGrid.Rows[rowPrinting]["product_price"]);
								int _DiscountID = 0;
								int QtyofX = 0;
								bool IsBuyXGetYFreeDisc = false;
								int DiscountType = 0;
								num38 = SaleAndReturnDAL.GetSKUDiscountValue(ShopID, productItemID, saleDateTime, dblItemPrice, 0.0, ref _DiscountID, _ApplyCutPieceDiscount: false, IsLoyalityClub: false, 0, ref QtyofX, ref IsBuyXGetYFreeDisc, IsPack: false, 0.0, ref DiscountType);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Company", TextCompare: false) == 0)
							{
								text9 = ((!((double)systemConfigurationValue.Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? systemConfigurationValue : systemConfigurationValue.Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Product Name", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Product Name"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Product Name"].ToString() : dtGrid.Rows[rowPrinting]["Product Name"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Product Code", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Product Code"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Product Code"].ToString() : dtGrid.Rows[rowPrinting]["Product Code"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Size", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Size"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Size"].ToString() : dtGrid.Rows[rowPrinting]["Size"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Product Price", TextCompare: false) == 0)
							{
								string text10 = Strings.FormatNumber(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["product_price"])), global::Utility.Utility.gintAmountRound);
								text9 = ((!((double)text10.Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? text10 : text10.Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Price with Tax", TextCompare: false) == 0)
							{
								bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out var result10);
								string text11 = ((!result10) ? Strings.FormatNumber(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["product_price"])) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["VATValue"])), global::Utility.Utility.gintAmountRound) : Strings.FormatNumber(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["product_price"])), global::Utility.Utility.gintAmountRound));
								text9 = ((!((double)text11.Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? text11 : text11.Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Price without Tax", TextCompare: false) == 0)
							{
								bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out var result11);
								string text12 = ((!result11) ? Strings.FormatNumber(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["product_price"])), global::Utility.Utility.gintAmountRound) : Strings.FormatNumber(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["product_price"])) - Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["VATValue"])), global::Utility.Utility.gintAmountRound));
								text9 = ((!((double)text12.Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? text12 : text12.Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Tax", TextCompare: false) == 0)
							{
								bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT"), out var _);
								string text13 = Strings.FormatNumber(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["VATVALUE"])), global::Utility.Utility.gintAmountRound);
								text9 = ((!((double)text13.Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? text13 : text13.Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Color", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Color"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Color"].ToString() : dtGrid.Rows[rowPrinting]["Color"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Category", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Category"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Category"].ToString() : dtGrid.Rows[rowPrinting]["Category"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Sub Category", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Sub Category"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Sub Category"].ToString() : dtGrid.Rows[rowPrinting]["Sub Category"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Product Group", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["PGroup"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["PGroup"].ToString() : dtGrid.Rows[rowPrinting]["PGroup"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Batch", TextCompare: false) == 0)
							{
								if (dtGrid.Columns.Contains("Product Batch No"))
								{
									text9 = ((!((double)dtGrid.Rows[rowPrinting]["Product Batch No"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Product Batch No"].ToString() : dtGrid.Rows[rowPrinting]["Product Batch No"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Supplier ID", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Supplier ID"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Supplier ID"].ToString() : dtGrid.Rows[rowPrinting]["Supplier ID"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), global::Utility.Utility.GetSystemConfigurationValue("Life Type"), TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Life Type")].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Life Type")].ToString() : dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Life Type")].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), global::Utility.Utility.GetSystemConfigurationValue("Age Group"), TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Age Group")].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Age Group")].ToString() : dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Age Group")].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), global::Utility.Utility.GetSystemConfigurationValue("Packaging Type"), TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")].ToString() : dtGrid.Rows[rowPrinting][global::Utility.Utility.GetSystemConfigurationValue("Packaging Type")].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Cal Season", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Cal Season"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Cal Season"].ToString() : dtGrid.Rows[rowPrinting]["Cal Season"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Acquire Type", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Acquire Type"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Acquire Type"].ToString() : dtGrid.Rows[rowPrinting]["Acquire Type"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Purchase Type", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Purchase Type"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Purchase Type"].ToString() : dtGrid.Rows[rowPrinting]["Purchase Type"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Discount", TextCompare: false) == 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstProductItemIds, "Manual", TextCompare: false) == 0)
								{
									dtGrid.Rows[rowPrinting]["Discount"] = 0;
								}
								else if (double.IsNaN(num38))
								{
									dtGrid.Rows[rowPrinting]["Discount"] = 0;
								}
								else
								{
									dtGrid.Rows[rowPrinting]["Discount"] = num38;
								}
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Discount"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Discount"].ToString() : dtGrid.Rows[rowPrinting]["Discount"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "GRN Date", TextCompare: false) == 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GRNDate, null, TextCompare: false) != 0)
								{
									GRNDate = Strings.Format(Conversions.ToDate(GRNDate), "dd-MMM-yyyy");
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtGrid.Rows[rowPrinting]["ManufacturingDate"].ToString(), "", TextCompare: false) != 0)
								{
									try
									{
										GRNDate = Strings.Format(Conversions.ToDate(dtGrid.Rows[rowPrinting]["ManufacturingDate"].ToString()), "dd-MMM-yyyy");
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										GRNDate = "";
										ProjectData.ClearProjectError();
									}
								}
								else
								{
									GRNDate = "";
								}
								text9 = ((!((double)GRNDate.ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? GRNDate : GRNDate.Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Expiry Date", TextCompare: false) == 0)
							{
								string text14 = ((dtGrid.Columns["Expiry Date"] == null) ? new GRNDAL().GetLastGRNandExpiryDate("ExpDate", Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["Product_Item_ID"])), 0, RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["Product_Item_ID"]))), ShopID) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtGrid.Rows[rowPrinting]["Expiry Date"].ToString(), "", TextCompare: false) == 0) ? new GRNDAL().GetLastGRNandExpiryDate("ExpDate", Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["Product_Item_ID"])), 0, RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["Product_Item_ID"]))), ShopID) : Strings.Format(Conversions.ToDate(dtGrid.Rows[rowPrinting]["Expiry Date"]), "dd-MMM-yyyy")));
								text9 = ((!((double)text14.Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? text14 : text14.Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Technical Detail", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Tech Details"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Tech Details"].ToString() : dtGrid.Rows[rowPrinting]["Tech Details"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Additional Attribute", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Manufacturing", TextCompare: false) == 0))
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["Manufacturing"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["Manufacturing"].ToString() : dtGrid.Rows[rowPrinting]["Manufacturing"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Discounted Price", TextCompare: false) == 0)
							{
								if (double.IsNaN(num38))
								{
									num38 = 0.0;
								}
								string text15 = Strings.FormatNumber(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dtGrid.Rows[rowPrinting]["product_price"])) - num38, global::Utility.Utility.gintAmountRound);
								if ((double)text15.Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))
								{
									if (num38 != 0.0)
									{
										text9 = text15.Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"]))));
									}
								}
								else if (num38 != 0.0)
								{
									text9 = text15;
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Alternate Code", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["AlternateSKU"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["AlternateSKU"].ToString() : dtGrid.Rows[rowPrinting]["AlternateSKU"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Print Date", TextCompare: false) == 0)
							{
								text9 = ((!((double)dtGrid.Rows[rowPrinting]["PrintDate"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting]["PrintDate"].ToString() : dtGrid.Rows[rowPrinting]["PrintDate"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, right, TextCompare: false) == 0)
							{
								string[] array = text3.Split(',');
								string[] array2 = array;
								for (int i = 0; i < array2.Length; i++)
								{
									string text16 = array2[i];
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), text16.ToString(), TextCompare: false) == 0)
									{
										text9 = ((!((double)dtGrid.Rows[rowPrinting][text16].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))) ? dtGrid.Rows[rowPrinting][text16].ToString() : dtGrid.Rows[rowPrinting][text16].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldLength"])))));
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: false) != 0)
										{
											text16 = text16.Trim();
											List<string> list = new List<string>(array);
											list.Remove(text16);
											text3 = string.Join(", ", list);
											break;
										}
									}
								}
							}
							text9 = row8["bpPrefix"].ToString() + text9;
							double num39 = num19 + Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpXPosition"])) * num18 + num21 * (double)num31 + num23 * (double)num31;
							double num40 = num20 - 3.5 * num18 + Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpYPosition"])) * num18 + num22 * (double)num28 + num24 * (double)num28 - (double)num28 * 1.5;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["PrintRFID"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
							{
								PrintLab.PTK_DrawText((int)Math.Round(num39 / 0.125 / 5.0), (int)Math.Round(num40 / 0.125 / 5.0), 0, 3, 1, 1, 'N', text9);
								continue;
							}
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row8["bpLabelField"].ToString(), "Product Price", TextCompare: false) == 0) & flag)
							{
								font = ((num38 == 0.0) ? new Font(barcodeProfessional.Font.FontFamily, num37, style) : new Font(barcodeProfessional.Font.FontFamily, num37, FontStyle.Strikeout));
							}
							Graphics graphics2 = e.Graphics;
							string s = text9;
							Font font4 = font;
							Brush black = Brushes.Black;
							PointF pt = new PointF((float)num39, (float)num40);
							PointF location = pt;
							SizeF size = new SizeF(Convert.ToInt32(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldWidth"])) * num18, 0)), Convert.ToInt32(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row8["bpFieldHeight"])) * num18, 0)));
							RectangleF layoutRectangle = new RectangleF(location, size);
							graphics2.DrawString(s, font4, black, layoutRectangle);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[0]["PrintRFID"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							PrintLab.PTK_PrintLabel(1u, 1u);
							PrintLab.ClosePort();
						}
						count++;
						num15++;
						num31++;
					}
					num28++;
				}
				image?.Dispose();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	public static string ByteArrayToString(string data)
	{
		string s = data.Trim() + "\t\t";
		byte[] bytes = Encoding.Default.GetBytes(s);
		string text = BitConverter.ToString(bytes);
		return text.Replace("-", "");
	}

	private void TSCBarcodePrinting(DataRow dr)
	{
		checked
		{
			try
			{
				bool flag = false;
				string strSql = "SELECT * FROM TmpLabels ORDER BY pk_id";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count <= 0)
				{
					return;
				}
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT * from tblBarcodePrinterTemplateDetail WHERE bpID=", dr["bpID"]));
				DataTable dataTable2 = new DALReports().GetDataTable(strSql);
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
					string PrinterName = Conversions.ToString(dr["bpPrinterPort"]);
					openport(ref PrinterName);
					PrinterName = dr["bpLabelWidth"].ToString();
					string LabelHeight = dr["bpLabelHeight"].ToString();
					string Speed = "3";
					string Density = "10";
					string Sensor = "0";
					string Vertical = "3.04";
					string Offset = "0";
					setup(ref PrinterName, ref LabelHeight, ref Speed, ref Density, ref Sensor, ref Vertical, ref Offset);
					clearbuffer();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Company"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(Strings.FormatNumber(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["prod_Price"])), global::Utility.Utility.gintAmountRound), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
					if (filterDataFromDataTable.Count > 0)
					{
						string X = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
						string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
						if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
						{
							Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
							Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
							Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
							Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
							Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
							printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
					{
						string X = Conversions.ToString(dr["bpBarX"]);
						string Y = Conversions.ToString(dr["bpBarY"]);
						Offset = "39";
						Vertical = Conversions.ToString(dr["bpBarHeight"]);
						Sensor = Conversions.ToString(dr["bpBarReadable"]);
						Density = Conversions.ToString(dr["bpBarRotation"]);
						Speed = Conversions.ToString(dr["bpBarNarrow"]);
						LabelHeight = Conversions.ToString(dr["bpBarWide"]);
						PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
						barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
					{
						string X = Conversions.ToString(dr["bpBarX"]);
						string Y = Conversions.ToString(dr["bpBarY"]);
						Offset = "128";
						Vertical = Conversions.ToString(dr["bpBarHeight"]);
						Sensor = Conversions.ToString(dr["bpBarReadable"]);
						Density = Conversions.ToString(dr["bpBarRotation"]);
						Speed = Conversions.ToString(dr["bpBarNarrow"]);
						LabelHeight = Conversions.ToString(dr["bpBarWide"]);
						PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
						barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
					{
						string X = Conversions.ToString(dr["bpBarX"]);
						string Y = Conversions.ToString(dr["bpBarY"]);
						Offset = "EAN13";
						Vertical = Conversions.ToString(dr["bpBarHeight"]);
						Sensor = Conversions.ToString(dr["bpBarReadable"]);
						Density = Conversions.ToString(dr["bpBarRotation"]);
						Speed = Conversions.ToString(dr["bpBarNarrow"]);
						LabelHeight = Conversions.ToString(dr["bpBarWide"]);
						PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
						barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
					{
						string X = Conversions.ToString(dr["bpBarX"]);
						string Y = Conversions.ToString(dr["bpBarY"]);
						Offset = "EAN8";
						Vertical = Conversions.ToString(dr["bpBarHeight"]);
						Sensor = Conversions.ToString(dr["bpBarReadable"]);
						Density = Conversions.ToString(dr["bpBarRotation"]);
						Speed = Conversions.ToString(dr["bpBarNarrow"]);
						LabelHeight = Conversions.ToString(dr["bpBarWide"]);
						PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
						barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 1, TextCompare: false))
					{
						Offset = "1";
						Vertical = "1";
						printlabel(ref Offset, ref Vertical);
						closeport();
					}
					else
					{
						num2++;
						if (num2 > dataTable.Rows.Count - 1)
						{
							Offset = "1";
							Vertical = "1";
							printlabel(ref Offset, ref Vertical);
							closeport();
							break;
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Company"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(Strings.FormatNumber(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["prod_Price"])), global::Utility.Utility.gintAmountRound), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
						if (filterDataFromDataTable.Count > 0)
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
								Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
								Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
								Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
								Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
								printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(dr["bpBarY"]);
							Offset = "39";
							Vertical = Conversions.ToString(dr["bpBarHeight"]);
							Sensor = Conversions.ToString(dr["bpBarReadable"]);
							Density = Conversions.ToString(dr["bpBarRotation"]);
							Speed = Conversions.ToString(dr["bpBarNarrow"]);
							LabelHeight = Conversions.ToString(dr["bpBarWide"]);
							PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
							barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(dr["bpBarY"]);
							Offset = "128";
							Vertical = Conversions.ToString(dr["bpBarHeight"]);
							Sensor = Conversions.ToString(dr["bpBarReadable"]);
							Density = Conversions.ToString(dr["bpBarRotation"]);
							Speed = Conversions.ToString(dr["bpBarNarrow"]);
							LabelHeight = Conversions.ToString(dr["bpBarWide"]);
							PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
							barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(dr["bpBarY"]);
							Offset = "EAN13";
							Vertical = Conversions.ToString(dr["bpBarHeight"]);
							Sensor = Conversions.ToString(dr["bpBarReadable"]);
							Density = Conversions.ToString(dr["bpBarRotation"]);
							Speed = Conversions.ToString(dr["bpBarNarrow"]);
							LabelHeight = Conversions.ToString(dr["bpBarWide"]);
							PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
							barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
						{
							string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
							string Y = Conversions.ToString(dr["bpBarY"]);
							Offset = "EAN8";
							Vertical = Conversions.ToString(dr["bpBarHeight"]);
							Sensor = Conversions.ToString(dr["bpBarReadable"]);
							Density = Conversions.ToString(dr["bpBarRotation"]);
							Speed = Conversions.ToString(dr["bpBarNarrow"]);
							LabelHeight = Conversions.ToString(dr["bpBarWide"]);
							PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
							barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 2, TextCompare: false))
						{
							Offset = "1";
							Vertical = "1";
							printlabel(ref Offset, ref Vertical);
							closeport();
						}
						else
						{
							num2++;
							if (num2 > dataTable.Rows.Count - 1)
							{
								Offset = "1";
								Vertical = "1";
								printlabel(ref Offset, ref Vertical);
								closeport();
								break;
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Company"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_Price"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
							if (filterDataFromDataTable.Count > 0)
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])));
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									Offset = Conversions.ToString(filterDataFromDataTable[0]["bpFont"]);
									Vertical = Conversions.ToString(filterDataFromDataTable[0]["bpRotation"]);
									Sensor = Conversions.ToString(filterDataFromDataTable[0]["bpFontWidth"]);
									Density = Conversions.ToString(filterDataFromDataTable[0]["bpFontHeight"]);
									Speed = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(filterDataFromDataTable[0]["bpPrefix"], Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpFieldLength"]))))));
									printerfont(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed);
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(dr["bpBarY"]);
								Offset = "39";
								Vertical = Conversions.ToString(dr["bpBarHeight"]);
								Sensor = Conversions.ToString(dr["bpBarReadable"]);
								Density = Conversions.ToString(dr["bpBarRotation"]);
								Speed = Conversions.ToString(dr["bpBarNarrow"]);
								LabelHeight = Conversions.ToString(dr["bpBarWide"]);
								PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
								barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(dr["bpBarY"]);
								Offset = "128";
								Vertical = Conversions.ToString(dr["bpBarHeight"]);
								Sensor = Conversions.ToString(dr["bpBarReadable"]);
								Density = Conversions.ToString(dr["bpBarRotation"]);
								Speed = Conversions.ToString(dr["bpBarNarrow"]);
								LabelHeight = Conversions.ToString(dr["bpBarWide"]);
								PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
								barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(dr["bpBarY"]);
								Offset = "EAN13";
								Vertical = Conversions.ToString(dr["bpBarHeight"]);
								Sensor = Conversions.ToString(dr["bpBarReadable"]);
								Density = Conversions.ToString(dr["bpBarRotation"]);
								Speed = Conversions.ToString(dr["bpBarNarrow"]);
								LabelHeight = Conversions.ToString(dr["bpBarWide"]);
								PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
								barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
							{
								string X = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
								string Y = Conversions.ToString(dr["bpBarY"]);
								Offset = "EAN8";
								Vertical = Conversions.ToString(dr["bpBarHeight"]);
								Sensor = Conversions.ToString(dr["bpBarReadable"]);
								Density = Conversions.ToString(dr["bpBarRotation"]);
								Speed = Conversions.ToString(dr["bpBarNarrow"]);
								LabelHeight = Conversions.ToString(dr["bpBarWide"]);
								PrinterName = Conversions.ToString(dataTable.Rows[num2]["prod_code"]);
								barcode(ref X, ref Y, ref Offset, ref Vertical, ref Sensor, ref Density, ref Speed, ref LabelHeight, ref PrinterName);
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 3, TextCompare: false))
							{
								Offset = "1";
								Vertical = "1";
								printlabel(ref Offset, ref Vertical);
								closeport();
							}
						}
					}
					num2++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void ZebraEPLBarcodePrinting(DataRow dr, bool LatestWayPriniting = true)
	{
		checked
		{
			try
			{
				string strSql = "SELECT * FROM TmpLabels ORDER BY pk_id";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				StringBuilder stringBuilder = default(StringBuilder);
				if (dataTable.Rows.Count > 0)
				{
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT * from tblBarcodePrinterTemplateDetail WHERE bpID=", dr["bpID"]));
					DataTable dataTable2 = new DALReports().GetDataTable(strSql);
					stringBuilder = new StringBuilder();
					string text = Conversions.ToString(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dr["bpLabelHeight"], 8),
						0
					}, null, null, null));
					string text2 = Conversions.ToString(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dr["bpLabelWidth"], 8),
						0
					}, null, null, null));
					int num = dataTable.Rows.Count - 1;
					int num2 = 0;
					string text5 = default(string);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						stringBuilder.AppendLine("N");
						stringBuilder.AppendLine("q" + text2);
						stringBuilder.AppendLine("Q" + text + ",24");
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
						string text3;
						string text4;
						string right;
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Company"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(Strings.FormatNumber(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["prod_price"]), global::Utility.Utility.gintAmountRound), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
							}
						}
						text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])), 0));
						text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarY"])), 0));
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "0", TextCompare: false))
						{
							text5 = "0";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "90", TextCompare: false))
						{
							text5 = "1";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "180", TextCompare: false))
						{
							text5 = "2";
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "270", TextCompare: false))
						{
							text5 = "3";
						}
						right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", dataTable.Rows[num2]["prod_code"]), "\""));
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
						{
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",3,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
						{
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",1,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
						{
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",E30,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
						{
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",E80,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 1, TextCompare: false))
						{
							stringBuilder.AppendLine("P1");
						}
						else
						{
							num2++;
							if (num2 > dataTable.Rows.Count - 1)
							{
								stringBuilder.AppendLine("P1");
								break;
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Company"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(Strings.FormatNumber(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["prod_price"])), global::Utility.Utility.gintAmountRound), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
								}
							}
							text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])), 0));
							text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarY"])), 0));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "0", TextCompare: false))
							{
								text5 = "0";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "90", TextCompare: false))
							{
								text5 = "1";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "180", TextCompare: false))
							{
								text5 = "2";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "270", TextCompare: false))
							{
								text5 = "3";
							}
							right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", dataTable.Rows[num2]["prod_code"]), "\""));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
							{
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",3,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
							{
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",1,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
							{
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",E30,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
							{
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",E80,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 2, TextCompare: false))
							{
								stringBuilder.AppendLine("P1");
							}
							else
							{
								num2++;
								if (num2 > dataTable.Rows.Count - 1)
								{
									stringBuilder.AppendLine("P1");
									break;
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Company"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(Strings.FormatNumber(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["prod_price"])), global::Utility.Utility.gintAmountRound), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])), 0) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpYPosition"])), 0));
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "0";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "1";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "2";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "3";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "\""));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("A" + text3, ","), text4), ","), text5), ","), filterDataFromDataTable[0]["bpFont"].ToString().Trim()), ","), filterDataFromDataTable[0]["bpFontWidth"]), ","), filterDataFromDataTable[0]["bpFontHeight"]), ",N,"), right)));
									}
								}
								text3 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0, 0));
								text4 = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarY"])), 0));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "0", TextCompare: false))
								{
									text5 = "0";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "90", TextCompare: false))
								{
									text5 = "1";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "180", TextCompare: false))
								{
									text5 = "2";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarRotation"], "270", TextCompare: false))
								{
									text5 = "3";
								}
								right = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("\"", dataTable.Rows[num2]["prod_code"]), "\""));
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
								{
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",3,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
								{
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",1,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
								{
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",E30,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
								{
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("B" + text3, ","), text4), ","), text5), ",E80,"), dr["bpBarNarrow"]), ","), dr["bpBarWide"]), ","), dr["bpBarHeight"]), ","), dr["bpBarReadable"]), ","), right)));
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 3, TextCompare: false))
								{
									stringBuilder.AppendLine("P1");
								}
							}
						}
						num2++;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) == 0)
				{
					return;
				}
				if (!LatestWayPriniting)
				{
					StreamWriter streamWriter;
					if (!File.Exists("C:\\Bar.txt"))
					{
						streamWriter = new StreamWriter("C:\\Bar.txt");
					}
					else
					{
						streamWriter = new StreamWriter("C:\\Bar.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.AutoFlush = true;
					streamWriter.Close();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(Conversions.ToString(dr["bpPrinterPort"]), 2), "\\\\", TextCompare: false) == 0)
					{
						if (!File.Exists(Application.StartupPath + "\\runbar.bat"))
						{
							streamWriter = new StreamWriter(Application.StartupPath + "\\runbar.bat");
						}
						else
						{
							streamWriter = new StreamWriter(Application.StartupPath + "\\runbar.bat");
							streamWriter.Write("");
						}
						stringBuilder = new StringBuilder();
						stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("net use LPT4: ", dr["bpPrinterPort"])));
						stringBuilder.AppendLine("Copy C:\\Bar.txt LPT4:");
						stringBuilder.AppendLine("net use LPT4: /Delete");
						streamWriter.Write(stringBuilder.ToString());
						streamWriter.AutoFlush = true;
						streamWriter.Close();
						Interaction.Shell(Application.StartupPath + "\\runbar.bat");
					}
					else
					{
						if (!File.Exists(Application.StartupPath + "\\runbar.bat"))
						{
							streamWriter = new StreamWriter(Application.StartupPath + "\\runbar.bat");
						}
						else
						{
							streamWriter = new StreamWriter(Application.StartupPath + "\\runbar.bat");
							streamWriter.Write("");
						}
						stringBuilder = new StringBuilder();
						stringBuilder.AppendLine("Copy C:\\Bar.txt LPT1");
						streamWriter.Write(stringBuilder.ToString());
						streamWriter.AutoFlush = true;
						streamWriter.Close();
						Interaction.Shell(Application.StartupPath + "\\runbar.bat");
					}
				}
				else
				{
					ZebraEPLPrinting.SendToPrinter(stringBuilder, Conversions.ToString(dr["bpPrinterPort"]));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void ZebraZPLBarcodePrinting(DataRow dr)
	{
		checked
		{
			try
			{
				string strSql = "SELECT * FROM TmpLabels ORDER BY pk_id";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				StringBuilder stringBuilder = default(StringBuilder);
				if (dataTable.Rows.Count > 0)
				{
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT * from tblBarcodePrinterTemplateDetail WHERE bpID=", dr["bpID"]));
					DataTable dataTable2 = new DALReports().GetDataTable(strSql);
					stringBuilder = new StringBuilder();
					string text = Conversions.ToString(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dr["bpLabelHeight"], 203.2), 72),
						2
					}, null, null, null));
					string text2 = Conversions.ToString(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dr["bpLabelWidth"], 203.2), 72),
						2
					}, null, null, null));
					int num = dataTable.Rows.Count - 1;
					int num2 = 0;
					string text5 = default(string);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						stringBuilder.AppendLine("^XA");
						stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^PW", NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
						{
							Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(dr["bpLabelWidth"], 8),
							0
						}, null, null, null))));
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Company"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(Strings.FormatNumber(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["prod_Price"])), global::Utility.Utility.gintAmountRound), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
						if (filterDataFromDataTable.Count > 0)
						{
							string text3 = Conversions.ToString(filterDataFromDataTable[0]["bpXPosition"]);
							string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
							{
								text5 = "N";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
							{
								text5 = "R";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
							{
								text5 = "I";
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
							{
								text5 = "B";
							}
							if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
							{
								stringBuilder.AppendLine("^FO" + text3 + "," + text4);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
						{
							string text3 = Conversions.ToString(dr["bpBarX"]);
							string text4 = Conversions.ToString(dr["bpBarY"]);
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^B3" + text5, ",N,"), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
						{
							string text3 = Conversions.ToString(dr["bpBarX"]);
							string text4 = Conversions.ToString(dr["bpBarY"]);
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^BC" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N,N")));
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
						{
							string text3 = Conversions.ToString(dr["bpBarX"]);
							string text4 = Conversions.ToString(dr["bpBarY"]);
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^BE" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
						{
							string text3 = Conversions.ToString(dr["bpBarX"]);
							string text4 = Conversions.ToString(dr["bpBarY"]);
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^B8" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
							stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 1, TextCompare: false))
						{
							stringBuilder.AppendLine("^XZ");
						}
						else
						{
							num2++;
							if (num2 > dataTable.Rows.Count - 1)
							{
								stringBuilder.AppendLine("^XZ");
								break;
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Company"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(Strings.FormatNumber(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["prod_Price"])), global::Utility.Utility.gintAmountRound), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
							if (filterDataFromDataTable.Count > 0)
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
								{
									text5 = "N";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
								{
									text5 = "R";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
								{
									text5 = "I";
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
								{
									text5 = "B";
								}
								if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
								{
									stringBuilder.AppendLine("^FO" + text3 + "," + text4);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(dr["bpBarY"]);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^B3" + text5, ",N,"), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(dr["bpBarY"]);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^BC" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N,N")));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(dr["bpBarY"]);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^BE" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
							{
								string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])));
								string text4 = Conversions.ToString(dr["bpBarY"]);
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^B8" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
								stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 2, TextCompare: false))
							{
								stringBuilder.AppendLine("^XZ");
							}
							else
							{
								num2++;
								if (num2 > dataTable.Rows.Count - 1)
								{
									stringBuilder.AppendLine("^XZ");
									break;
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Company'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Company"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Name'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_name"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Price'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(Strings.FormatNumber(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["prod_Price"])), global::Utility.Utility.gintAmountRound), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Size'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_size"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Color'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_color"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Category'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Sub Category'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Product Group'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs1"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs2"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs3"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs4"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["prod_atbs5"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Batch'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["batch_no"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Supplier ID'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Supplier_id"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[bpLabelField]='Discount'");
								if (filterDataFromDataTable.Count > 0)
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["bpXPosition"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(filterDataFromDataTable[0]["bpYPosition"]);
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "0", TextCompare: false))
									{
										text5 = "N";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "90", TextCompare: false))
									{
										text5 = "R";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "180", TextCompare: false))
									{
										text5 = "I";
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["bpRotation"], "270", TextCompare: false))
									{
										text5 = "B";
									}
									if (Conversions.ToBoolean(filterDataFromDataTable[0]["bpPrintOnLabel"]))
									{
										stringBuilder.AppendLine("^FO" + text3 + "," + text4);
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^A", filterDataFromDataTable[0]["bpFont"]), text5), ","), filterDataFromDataTable[0]["bpFontHeight"]), ","), filterDataFromDataTable[0]["bpFontWidth"])));
										stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", filterDataFromDataTable[0]["bpPrefix"]), Strings.Left(dataTable.Rows[num2]["Discount"].ToString(), Conversions.ToInteger(filterDataFromDataTable[0]["bpFieldLength"]))), "^FS")));
									}
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 0, TextCompare: false))
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(dr["bpBarY"]);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^B3" + text5, ",N,"), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 1, TextCompare: false))
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(dr["bpBarY"]);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^BC" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N,N")));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 2, TextCompare: false))
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(dr["bpBarY"]);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^BE" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarType"], 3, TextCompare: false))
								{
									string text3 = Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpBarX"])) + Conversion.Val(RuntimeHelpers.GetObjectValue(dr["bpXDistance"])) * 2.0);
									string text4 = Conversions.ToString(dr["bpBarY"]);
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("^FO" + text3, ","), text4), "^BY"), dr["bpBarWide"]), ","), dr["bpBarNarrow"]), ","), dr["bpBarHeight"])));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("^B8" + text5, ","), dr["bpBarHeight"]), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpBarReadable"], 0, TextCompare: false), "N", "Y")), ",N")));
									stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("^FD", dataTable.Rows[num2]["prod_code"]), "^FS")));
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dr["bpColumn"], 3, TextCompare: false))
								{
									stringBuilder.AppendLine("^XZ");
								}
							}
						}
						num2++;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) == 0)
				{
					return;
				}
				StreamWriter streamWriter;
				if (!File.Exists("C:\\Bar.txt"))
				{
					streamWriter = new StreamWriter("C:\\Bar.txt");
				}
				else
				{
					streamWriter = new StreamWriter("C:\\Bar.txt");
					streamWriter.Write("");
				}
				streamWriter.Write(stringBuilder.ToString());
				streamWriter.AutoFlush = true;
				streamWriter.Close();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(Conversions.ToString(dr["bpPrinterPort"]), 2), "\\\\", TextCompare: false) == 0)
				{
					if (!File.Exists(Application.StartupPath + "\\runbar.bat"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\runbar.bat");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\runbar.bat");
						streamWriter.Write("");
					}
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("net use LPT4: ", dr["bpPrinterPort"])));
					stringBuilder.AppendLine("Copy C:\\Bar.txt LPT4:");
					stringBuilder.AppendLine("net use LPT4: /Delete");
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.AutoFlush = true;
					streamWriter.Close();
					Interaction.Shell(Application.StartupPath + "\\runbar.bat");
				}
				else
				{
					if (!File.Exists(Application.StartupPath + "\\runbar.bat"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\runbar.bat");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\runbar.bat");
						streamWriter.Write("");
					}
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("Copy C:\\Bar.txt LPT1");
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.AutoFlush = true;
					streamWriter.Close();
					Interaction.Shell(Application.StartupPath + "\\runbar.bat");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public double getPageSize(BarcodeTemplateDesigner mNDBCtemplate)
	{
		return mNDBCtemplate.SheetLeftMargin * 2.0 + mNDBCtemplate.Columns * mNDBCtemplate.LabelWidth + (mNDBCtemplate.Columns - 1.0) * mNDBCtemplate.HorizontalGap;
	}

	public int getSumQtyWithRows(List<int> arrQty)
	{
		int num = 0;
		int num2 = rowPrinting;
		int num3 = 0;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				num = (int)Math.Round((double)num + Conversion.Val(arrQty[num3].ToString()));
				num3++;
			}
			return num;
		}
	}
}
