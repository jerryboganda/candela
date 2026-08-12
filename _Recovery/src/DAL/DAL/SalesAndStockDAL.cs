using System;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class SalesAndStockDAL
{
	[DebuggerNonUserCode]
	public SalesAndStockDAL()
	{
	}

	public DataTable getRecords(int TemplateID)
	{
		string strSql = " Select From_Date, To_Date, Date_Type_Range_Flag_From, Date_type_range_flag_to, Relative_Days_From, Relative_Days_To,  Advance_Query, Shops, Line_Item From tblReportTemplateMain Where TEMPLATE_MAIN_ID = " + Conversions.ToString(TemplateID);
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
		if (dataRow["Shops"].ToString().IndexOf(",") > 0)
		{
			string[] array = Strings.Split(Conversions.ToString(dataRow["Shops"]), ",", -1, CompareMethod.Text);
			int num5 = Information.UBound(array);
		}
		else
		{
			int num5 = 1;
		}
		strSql = " Select Key_Values From tblReportTemplateDetail Where Key_Name = 'cmbViewOption'";
		DataRow dataRow2 = dALReports.ReturnDataRow(strSql);
		strSql = " Select Key_Values From tblReportTemplateDetail Where Key_Name = 'chkClosingValue'";
		DataRow dataRow3 = dALReports.ReturnDataRow(strSql);
		strSql = " Select Key_Values From tblReportTemplateDetail Where Key_Name = 'chkIncludeInTransit'";
		DataRow dataRow4 = dALReports.ReturnDataRow(strSql);
		strSql = " Select Key_Values From tblReportTemplateDetail Where Key_Name = 'cmbView'";
		DataRow dataRow5 = dALReports.ReturnDataRow(strSql);
		ShowRecords(dtFromDate, dtToDate, Conversions.ToString(dataRow["Line_Item"]), Conversions.ToString(dataRow["Shops"]), blnProductCode: true, dataRow["Advance_Query"].ToString(), dataRow2[0].ToString(), Conversions.ToBoolean(dataRow3[0].ToString()), Conversions.ToBoolean(dataRow4[0]), dataRow5[0].ToString());
		DataTable result = default(DataTable);
		return result;
	}

	public DataTable ShowRecords(DateTime dtFromDate, DateTime dtToDate, string strLineItems, string strShops, bool blnProductCode, string strCriteria, string strViewOption, bool blnClosing, bool blnInTransist, string strView)
	{
		string text = ((blnProductCode != Conversions.ToBoolean("TRUE")) ? "Select Product_number + '-' + [Size] + '-' + Comb AS Code, " : "SELECT  Product_number AS Code, ");
		text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + "  item_name [Item Name], Comb,   [Size], ", " (sum(Sales)  ) as Sales,  (sum(SaleValue)) as SaleValue, Price, Shop_Name, Shop_ID, Product_Item_ID  "), " FROM (SELECT dbo.tblDefProducts.Product_number, dbo.tblDefProducts.item_name,   "), " dbo.tblDefSizes.field_code AS Size, dbo.tblDefCombinitions.field_code AS Comb, dbo.tblDefProducts.item_name AS [Product Name],    "), " ISNULL(S.Sales, 0) AS Sales, S.SaleValue, S.Shop_ID, S.Shop_Code as Shop_Name,tblDefProductPrice.Product_Price as Price,tblProductItem.Product_Item_ID  "), " FROM dbo.tblDefProducts INNER JOIN   dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN  "), " dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN  "), " dbo.tblDefLineItems ON dbo.tblDefProducts.line_item_id = dbo.tblDefLineItems.line_item_id INNER JOIN  "), " dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN "), " dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id "), " left outer JOIN  (SELECT Shop_code, Shop_ID,    shop_name, Product_Item_ID, (ISNULL(SalesQty, 0)) AS Sales, (ISNULL(SalesAmount, 0)) - ((Discount) +  "), " (Mem_Discount) + (mark_discount) - (adjustment_amount)) AS SaleValue "), " FROM (SELECT tblDefShops.Shop_ID, '[' + tblDefShops.shop_code + ']   ' + tblDefShops.Shop_Name as Shop_Name,tblDefShops.shop_code, dbo.tblSalesLineItems.Product_Item_ID, ISNULL(dbo.tblSalesLineItems.qty, 0) AS SalesQty,  "), " dbo.tblSalesLineItems.qty * dbo.tblSalesLineItems.Unit_price AS SalesAmount, ISNULL(dbo.tblSalesLineItems.product_discount_amount, 0)  "), " * ISNULL(dbo.tblSalesLineItems.qty, 0) AS Discount, ISNULL(dbo.tblSalesLineItems.mem_discount_amount, 0)  "), " * ISNULL(dbo.tblSalesLineItems.qty, 0) AS Mem_Discount, ISNULL(dbo.tblSalesLineItems.product_mkt_Discount, 0) AS mark_discount,  "), " ISNULL(dbo.tblSalesLineItems.product_adj_Discount, 0) AS adjustment_amount "), " FROM dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND  "), " dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id INNER JOIN "), " dbo.tblProductItem ON dbo.tblSalesLineItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN "), " dbo.tblDefProducts ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN "), " dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id inner join tbldefshops on tblsales.shop_id = tbldefshops.shop_id "), " WHERE (LEFT(CONVERT(varchar, dbo.tblSales.sale_date, 120), 10) between '"), dtFromDate.ToString("yyyy-MM-dd")), "' AND '"), dtToDate.ToString("yyyy-MM-dd")), "') "), " "), Interaction.IIf(Operators.CompareString(strShops, "", TextCompare: true) == 0, "", "  AND tblSales.shop_id IN (" + strShops + ") ")), " And (dbo.tblDefProducts.line_item_id IN ("), strLineItems), ")) AND (dbo.tblDefProductPrice.end_date IS NULL)) ProductSales) S ON   "), " dbo.tblProductItem.Product_Item_ID = S.Product_Item_ID "));
		text += $"Where {strCriteria} ";
		text += " and tblDefProductPrice.End_DAte is null ";
		text += " ) summary ";
		text += " GROUP BY Product_number, item_name, [Size], comb,  Price, Shop_Name, shop_id, Product_Item_ID ";
		if (Operators.CompareString(strViewOption, "Color", TextCompare: true) == 0)
		{
			text += " Order by Comb, Product_Item_ID, Shop_ID ";
		}
		else if (Operators.CompareString(strViewOption, "Don't Sum", TextCompare: true) == 0)
		{
			text += " Order by Product_Item_ID, Shop_ID ";
		}
		else if (Operators.CompareString(strViewOption, "Product No.", TextCompare: true) == 0)
		{
			text += " Order by Product_number, Product_Item_ID, Shop_ID ";
		}
		else if (Operators.CompareString(strViewOption, "Size", TextCompare: true) == 0)
		{
			text += " Order by [Size],Product_Item_ID, Shop_ID ";
		}
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DALReports dALReports = new DALReports();
		dataTable = dALReports.GetDataTable(text);
		DataSet dataSet = new DataSet();
		dataSet.Tables.Add(dataTable);
		string[] array = Strings.Split(strShops, ",", -1, CompareMethod.Text);
		checked
		{
			if (dataTable.Rows.Count > 0)
			{
				if (blnClosing)
				{
					text = " Exec SP_Get_ItemClosingBalance_MultipleShops '" + Strings.Format(dtToDate, "yyyy-MM-dd") + "', '" + strShops + "'," + Conversions.ToString(Information.UBound(array) + 1) + ", '" + strViewOption + "'";
					dataTable2 = dALReports.GetDataTable(text);
					if (blnInTransist)
					{
						dataTable2 = Include_InTransit(dataTable2, dtToDate, dtFromDate, strShops);
					}
					dataSet.Tables.Add(dataTable2);
					DataRelation relation = new DataRelation("MyRelation", dataTable.Columns["Product_Item_ID"], dataTable2.Columns["Product_Item_ID"], createConstraints: false);
					dataSet.Relations.Add(relation);
				}
				int num = Information.UBound(array) - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					if (!dataTable.Columns.Contains(array[num2].ToString() + "-Qty"))
					{
						dataColumn.ColumnName = array[num2].ToString() + "-Qty";
						dataTable.Columns.Add(dataColumn);
					}
					if (!dataTable.Columns.Contains(array[num2].ToString() + "-Val"))
					{
						dataColumn2.ColumnName = array[num2].ToString() + "-Val";
						dataTable.Columns.Add(dataColumn2);
					}
					if (blnClosing)
					{
						DataColumn dataColumn3 = new DataColumn();
						dataColumn3.DataType = typeof(double);
						DataColumn dataColumn4 = new DataColumn();
						dataColumn4.DataType = typeof(double);
						if (!dataTable.Columns.Contains(array[num2].ToString() + "-ST Qty"))
						{
							dataColumn3.ColumnName = array[num2].ToString() + "-ST Qty";
							dataTable.Columns.Add(dataColumn3);
						}
						if (!dataTable.Columns.Contains(array[num2].ToString() + "-ST Val"))
						{
							dataColumn4.ColumnName = array[num2].ToString() + "-ST Val";
							dataTable.Columns.Add(dataColumn4);
						}
					}
					num2++;
				}
				string text2 = "";
				string left = "";
				string left2 = "";
				string left3 = "";
				string left4 = "";
				DataColumn dataColumn5 = new DataColumn();
				DataColumn dataColumn6 = new DataColumn();
				DataColumn dataColumn7 = new DataColumn();
				DataColumn dataColumn8 = new DataColumn();
				dataColumn5.DataType = typeof(double);
				dataColumn6.DataType = typeof(double);
				dataColumn7.DataType = typeof(double);
				dataColumn8.DataType = typeof(double);
				dataColumn5.ColumnName = "Total Sales Value";
				dataColumn6.ColumnName = "Total Sales Qty";
				if (!dataTable.Columns.Contains("Total Sales Qty"))
				{
					dataTable.Columns.Add(dataColumn6);
				}
				if (!dataTable.Columns.Contains("Total Sales Value"))
				{
					dataTable.Columns.Add(dataColumn5);
				}
				if (blnClosing)
				{
					dataColumn7.ColumnName = "Total Stock Value";
					dataColumn8.ColumnName = "Total Stock Qty";
					if (!dataTable.Columns.Contains("Total Stock Qty"))
					{
						dataTable.Columns.Add(dataColumn8);
					}
					if (!dataTable.Columns.Contains("Total Stock Value"))
					{
						dataTable.Columns.Add(dataColumn7);
					}
				}
				DataTable dataTable3 = new DataTable();
				int num5 = ((!blnClosing) ? 3 : 5);
				int num6 = ((Operators.CompareString(strViewOption, "Don't Sum", TextCompare: true) != 0) ? (dataTable.Columns.IndexOf("Product_Item_ID") + 1) : (dataTable.Columns.IndexOf("Product_Item_ID") + 1));
				int num7 = dataTable.Rows.Count - 1;
				num2 = 0;
				double num9 = default(double);
				double num10 = default(double);
				double num11 = default(double);
				double num12 = default(double);
				while (true)
				{
					int num8 = num2;
					int num4 = num7;
					if (num8 > num4)
					{
						break;
					}
					if ((Operators.CompareString(left, dataTable.Rows[num2]["Code"].ToString(), TextCompare: true) == 0) & (Operators.CompareString(left2, dataTable.Rows[num2]["Comb"].ToString(), TextCompare: true) == 0) & (Operators.CompareString(left3, dataTable.Rows[num2]["Size"].ToString(), TextCompare: true) == 0))
					{
						if (Operators.CompareString(left4, dataTable.Rows[num2]["Shop_Name"].ToString(), TextCompare: true) != 0)
						{
							num9 = 0.0;
							num10 = 0.0;
						}
					}
					else
					{
						text2 = Conversions.ToString(num2);
						left = dataTable.Rows[num2]["Code"].ToString();
						left2 = dataTable.Rows[num2]["Comb"].ToString();
						left3 = dataTable.Rows[num2]["Size"].ToString();
						left4 = dataTable.Rows[num2]["Shop_Name"].ToString();
						num11 = 0.0;
						num12 = 0.0;
						num9 = 0.0;
						num10 = 0.0;
					}
					int num13 = dataTable.Columns.Count - num5;
					int num14 = num6;
					while (true)
					{
						int num15 = num14;
						num4 = num13;
						if (num15 > num4)
						{
							break;
						}
						if (Operators.CompareString(dataTable.Rows[num2]["Shop_Name"].ToString(), Strings.Mid(dataTable.Columns[num14].ColumnName, 1, Strings.Len(dataTable.Columns[num14].ColumnName) - 4), TextCompare: true) == 0)
						{
							if (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 3), "Qty", TextCompare: true) == 0)
							{
								dataTable.Rows[Conversions.ToInteger(text2)][num14] = dataTable.Rows[num2]["Sales"].ToString();
								num12 += Conversions.ToDouble(dataTable.Rows[num2]["Sales"].ToString());
							}
							else if (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 3), "Val", TextCompare: true) == 0)
							{
								dataTable.Rows[Conversions.ToInteger(text2)][num14] = dataTable.Rows[num2]["SaleValue"].ToString();
								num11 += Conversions.ToDouble(dataTable.Rows[num2]["SaleValue"].ToString());
							}
						}
						if (blnClosing && ((Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 6), "ST Qty", TextCompare: true) == 0) | (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 6), "ST Val", TextCompare: true) == 0)))
						{
							DataRow[] array2 = dataTable2.Select(Conversions.ToString(Operators.ConcatenateObject("Product_Item_ID =", dataTable.Rows[num2]["Product_Item_ID"])));
							if (array2.Length != 0)
							{
								DataRow[] array3 = array2;
								foreach (DataRow dataRow in array3)
								{
									if (Operators.CompareString(dataRow["Shop_Name"].ToString(), Strings.Mid(dataTable.Columns[num14].ColumnName, 1, Strings.Len(dataTable.Columns[num14].ColumnName) - 7), TextCompare: true) == 0)
									{
										if (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 6), "ST Qty", TextCompare: true) == 0)
										{
											dataTable.Rows[Conversions.ToInteger(text2)][num14] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])));
											num10 = Conversions.ToDouble(Operators.AddObject(num10, Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])), 0, RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"]))));
										}
										else if (Operators.CompareString(Strings.Right(dataTable.Columns[num14].ColumnName, 6), "ST Val", TextCompare: true) == 0)
										{
											dataTable.Rows[Conversions.ToInteger(text2)][num14] = Conversions.ToDouble(dataRow["ClosingQty"].ToString()) * Conversions.ToDouble(dataTable.Rows[num2]["Price"].ToString());
											num9 += Conversions.ToDouble(dataRow["ClosingQty"].ToString()) * Conversions.ToDouble(dataTable.Rows[num2]["Price"].ToString());
										}
									}
								}
							}
						}
						num14++;
					}
					dataTable.Rows[(int)Math.Round(Conversion.Val(text2 + ""))]["Total Sales Value"] = num11;
					dataTable.Rows[(int)Math.Round(Conversion.Val(text2 + ""))]["Total Sales Qty"] = num12;
					if (blnClosing)
					{
						dataTable.Rows[(int)Math.Round(Conversion.Val(text2 + ""))]["Total Stock Value"] = num9;
						dataTable.Rows[(int)Math.Round(Conversion.Val(text2 + ""))]["Total Stock Qty"] = num10;
					}
					num2++;
				}
				dataTable.Columns.Remove("Shop_ID");
				dataTable.Columns.Remove("Sales");
				dataTable.Columns.Remove("SaleValue");
				dataTable.Columns.Remove("Shop_Name");
				if (Operators.CompareString(strViewOption, "Don't Sum", TextCompare: true) != 0)
				{
					dataTable.Columns.Remove("Price");
				}
				if (Operators.CompareString(strViewOption, "Color", TextCompare: true) == 0)
				{
					dataTable.Columns.Remove("Code");
					dataTable.Columns.Remove("Size");
					dataTable.Columns.Remove("Item Name");
				}
				else if (Operators.CompareString(strViewOption, "Size", TextCompare: true) == 0)
				{
					dataTable.Columns.Remove("Code");
					dataTable.Columns.Remove("Comb");
					dataTable.Columns.Remove("Item Name");
				}
				else if (Operators.CompareString(strViewOption, "Product No.", TextCompare: true) == 0)
				{
					dataTable.Columns.Remove("Size");
					dataTable.Columns.Remove("Comb");
				}
				double num16 = 0.0;
				double num17 = 0.0;
				DataTable dataTable4 = new DataTable();
				dataTable4 = dataTable.Clone();
				bool flag = false;
				DataTable dataTable5 = new DataTable();
				dataTable5 = dataTable.Copy();
				if (Operators.CompareString(strViewOption, "Don't Sum", TextCompare: true) == 0)
				{
					dataTable4 = SumOn(dataTable5, "All");
				}
				else if (Operators.CompareString(strViewOption, "Color", TextCompare: true) == 0)
				{
					dataTable4 = SumOn(dataTable5, "Comb");
				}
				else if (Operators.CompareString(strViewOption, "Size", TextCompare: true) == 0)
				{
					dataTable4 = SumOn(dataTable5, "Size");
				}
				else if (Operators.CompareString(strViewOption, "Product No.", TextCompare: true) == 0)
				{
					dataTable4 = SumOn(dataTable5, "Code");
				}
				if (Operators.CompareString(strView, "Delete Empty Rows", TextCompare: true) == 0)
				{
					dataTable4 = ReportViewOption(dataTable4, 0, blnClosing, strViewOption);
				}
				else if (Operators.CompareString(strView, "Show Empty Rows", TextCompare: true) == 0)
				{
					dataTable4 = ReportViewOption(dataTable4, 1, blnClosing, strViewOption);
				}
				return dataTable4;
			}
			DataTable result = default(DataTable);
			return result;
		}
	}

	private DataTable ReportViewOption(DataTable objDt, int intShow, bool blnClosing, string strViewOption)
	{
		string text = "";
		DataTable dataTable = new DataTable();
		dataTable = objDt.Clone();
		checked
		{
			int num = ((!blnClosing) ? (objDt.Columns.Count - 2) : (objDt.Columns.Count - 4));
			int num2 = ((Operators.CompareString(strViewOption, "Don't Sum", TextCompare: true) != 0) ? (objDt.Columns.IndexOf("Product_Item_ID") + 1) : (objDt.Columns.IndexOf("Product_Item_ID") + 1));
			bool flag = false;
			int num3 = objDt.Rows.Count - 1;
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (blnClosing)
				{
					if (intShow == 0)
					{
						int num7 = num;
						int num8 = num2;
						while (true)
						{
							int num9 = num8;
							num6 = num7;
							if (num9 > num6)
							{
								break;
							}
							if (Conversion.Val(Operators.ConcatenateObject(objDt.Rows[num4][num8], "")) != 0.0)
							{
								flag = true;
								break;
							}
							flag = false;
							num8++;
						}
						if (flag)
						{
							DataRow dataRow = dataTable.NewRow();
							dataTable.Rows.Add(objDt.Rows[num4].ItemArray);
						}
					}
					else
					{
						int num10 = num;
						int num11 = num2;
						while (true)
						{
							int num12 = num11;
							num6 = num10;
							if (num12 > num6)
							{
								break;
							}
							if (Conversion.Val(Operators.ConcatenateObject(objDt.Rows[num4][num11], "")) != 0.0)
							{
								flag = true;
								break;
							}
							flag = false;
							num11++;
						}
						if (!flag)
						{
							DataRow dataRow = dataTable.NewRow();
							dataTable.Rows.Add(objDt.Rows[num4].ItemArray);
						}
					}
				}
				else if (intShow == 0)
				{
					int num13 = num;
					int num14 = num2;
					while (true)
					{
						int num15 = num14;
						num6 = num13;
						if (num15 > num6)
						{
							break;
						}
						if (Conversion.Val(Operators.ConcatenateObject(objDt.Rows[num4][num14], "")) != 0.0)
						{
							flag = true;
							break;
						}
						flag = false;
						num14++;
					}
					if (flag)
					{
						DataRow dataRow = dataTable.NewRow();
						dataTable.Rows.Add(objDt.Rows[num4].ItemArray);
					}
				}
				else
				{
					int num16 = num;
					int num17 = num2;
					while (true)
					{
						int num18 = num17;
						num6 = num16;
						if (num18 > num6)
						{
							break;
						}
						if (Conversion.Val(Operators.ConcatenateObject(objDt.Rows[num4][num17], "")) != 0.0)
						{
							flag = true;
							break;
						}
						flag = false;
						num17++;
					}
					if (!flag)
					{
						DataRow dataRow = dataTable.NewRow();
						dataTable.Rows.Add(objDt.Rows[num4].ItemArray);
					}
				}
				num4++;
			}
			return dataTable;
		}
	}

	private DataTable SumOn(DataTable objDt, string ViewOption)
	{
		DataTable dataTable = new DataTable();
		string left = "";
		string value = "";
		dataTable = objDt.Clone();
		checked
		{
			if (Operators.CompareString(ViewOption, "All", TextCompare: true) != 0)
			{
				int num = objDt.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.NotObject(Operators.CompareObjectEqual(left, objDt.Rows[num2][ViewOption], TextCompare: true))))
					{
						DataRow dataRow = dataTable.NewRow();
						dataTable.Rows.Add(objDt.Rows[num2].ItemArray);
						left = Conversions.ToString(objDt.Rows[num2][ViewOption]);
						value = ((num2 != 0) ? Conversions.ToString(Conversions.ToDouble(value) + 1.0) : Conversions.ToString(num2));
					}
					else
					{
						int num5 = objDt.Columns.IndexOf("Product_Item_ID") + 1;
						int num6 = objDt.Columns.Count - 1;
						int num7 = num5;
						while (true)
						{
							int num8 = num7;
							num4 = num6;
							if (num8 > num4)
							{
								break;
							}
							dataTable.Rows[Conversions.ToInteger(value)][num7] = Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[Conversions.ToInteger(value)][num7])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[Conversions.ToInteger(value)][num7])), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objDt.Rows[num2][num7])), 0, RuntimeHelpers.GetObjectValue(objDt.Rows[num2][num7])));
							num7++;
						}
						left = Conversions.ToString(objDt.Rows[num2][ViewOption]);
					}
					num2++;
				}
			}
			else
			{
				dataTable = objDt.Copy();
			}
			return dataTable;
		}
	}

	private DataTable Include_InTransit(DataTable ObjDataTableClosing, DateTime dtToDate, DateTime dtFromDate, string strShopsID)
	{
		string text = "";
		text = "SELECT  InTransit.Product_item_id,   tblDefProducts.product_id, tblDefProducts.Product_number,  InTransit.InTran_Qty, InTransit.InTran_Qty * product_price InTrans_Value, tbldefshops.shop_code,  InTransit.Shop_ID, tbldefsizes.field_code size, tbldefcombinitions.field_code comb  FROM tblDefProducts INNER JOIN tblDefCombinitions INNER JOIN  tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ON tblDefProducts.product_id = tblProductItem.Product_ID  right outer join (SELECT tblStrs.receive_shop_id AS Shop_ID, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS InTran_Qty   FROM tblStrItems INNER JOIN tblStrs ON  tblStrItems.str_id = tblStrs.str_id   WHERE (tblStrs.receive_shop_id In (" + strShopsID + ")) and (tblStrs.dispatch_status = 'Dispatched') AND   (tblStrs.receive_status = 'Awaited') AND (tblStrs.dispatch_date BETWEEN '" + dtFromDate.ToString("yyyy-MM-dd") + "'  AND '" + dtToDate.ToString("yyyy-MM-dd") + "')  GROUP BY tblStrs.receive_shop_id, tblStrItems.Product_Item_ID) InTransit  on tblProductItem.product_item_id = InTransit.Product_item_id right outer join tbldefshops on  Intransit.shop_id = tbldefshops.shop_id inner join  (SELECT product_price, start_date, end_date, product_item_id  FROM tblDefProductPrice   WHERE (start_date <= '" + dtToDate.ToString("yyyy-MM-dd") + "') AND (end_date >=    '" + dtToDate.ToString("yyyy-MM-dd") + "') OR end_date IS NULL)  Price  on InTransit.product_item_id = price.product_item_id  where InTransit.product_item_id is not null ";
		DataTable dataTable = new DALReports().GetDataTable(text);
		DataColumn[] columns = new DataColumn[2]
		{
			ObjDataTableClosing.Columns["Product_Item_ID"],
			ObjDataTableClosing.Columns["ShopID"]
		};
		ObjDataTableClosing.Constraints.Add("PK", columns, primaryKey: true);
		checked
		{
			if (dataTable.Rows.Count > 0)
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
					string[] keys = new string[2]
					{
						Conversions.ToString(dataTable.Rows[num2]["Product_Item_ID"]),
						Conversions.ToString(dataTable.Rows[num2]["Shop_ID"])
					};
					DataRow dataRow = ObjDataTableClosing.Rows.Find(keys);
					if (dataRow == null)
					{
						DataRow dataRow2 = ObjDataTableClosing.NewRow();
						dataRow2["Comb"] = dataTable.Rows[num2]["comb"].ToString();
						dataRow2["size"] = dataTable.Rows[num2]["size"].ToString();
						dataRow2["Product_id"] = dataTable.Rows[num2]["Product_id"].ToString();
						dataRow2["Product_item_id"] = dataTable.Rows[num2]["Product_item_id"].ToString();
						dataRow2["Product_number"] = dataTable.Rows[num2]["Product_number"].ToString();
						dataRow2["ClosingQty"] = dataTable.Rows[num2]["InTran_Qty"].ToString();
						dataRow2["ClosingValue"] = dataTable.Rows[num2]["InTrans_Value"].ToString();
						dataRow2["ShopID"] = dataTable.Rows[num2]["Shop_ID"].ToString();
						dataRow2["Shop_Name"] = dataTable.Rows[num2]["shop_code"].ToString();
						ObjDataTableClosing.Rows.Add(dataRow2);
					}
					else
					{
						double num5 = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingQty"])) ? 0.0 : ((Operators.CompareString(dataRow["ClosingQty"].ToString(), "", TextCompare: true) != 0) ? Conversions.ToDouble(dataRow["ClosingQty"]) : 0.0)));
						double num6 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["InTran_Qty"])) ? 0.0 : ((Operators.CompareString(dataTable.Rows[num2]["InTran_Qty"].ToString(), "", TextCompare: true) != 0) ? Conversions.ToDouble(dataTable.Rows[num2]["InTran_Qty"]) : 0.0));
						double num7 = ((dataRow == null) ? 0.0 : (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["ClosingValue"])) ? 0.0 : ((Operators.CompareString(dataRow["ClosingValue"].ToString(), "", TextCompare: true) != 0) ? Conversions.ToDouble(dataRow["ClosingValue"]) : 0.0)));
						double num8 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["InTrans_Value"])) ? 0.0 : ((Operators.CompareString(dataTable.Rows[num2]["InTrans_Value"].ToString(), "", TextCompare: true) != 0) ? Conversions.ToDouble(dataTable.Rows[num2]["InTrans_Value"]) : 0.0));
						dataRow["ClosingQty"] = num5 + num6;
						dataRow["ClosingValue"] = num7 + num8;
					}
					num2++;
				}
			}
			ObjDataTableClosing.AcceptChanges();
			return ObjDataTableClosing;
		}
	}
}
