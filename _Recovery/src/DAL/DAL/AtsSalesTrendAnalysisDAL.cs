using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class AtsSalesTrendAnalysisDAL
{
	[DebuggerNonUserCode]
	public AtsSalesTrendAnalysisDAL()
	{
	}

	public DataTable GenerateReport(string strCriteria, string strCurrYear, string strLastYear, string strSecondLastYear)
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataColumn column = new DataColumn("Year");
			DataColumn column2 = new DataColumn("Jan", typeof(double));
			DataColumn column3 = new DataColumn("Feb", typeof(double));
			DataColumn column4 = new DataColumn("Mar", typeof(double));
			DataColumn column5 = new DataColumn("Apr", typeof(double));
			DataColumn column6 = new DataColumn("May", typeof(double));
			DataColumn column7 = new DataColumn("Jun", typeof(double));
			DataColumn column8 = new DataColumn("Jul", typeof(double));
			DataColumn column9 = new DataColumn("Aug", typeof(double));
			DataColumn column10 = new DataColumn("Sep", typeof(double));
			DataColumn column11 = new DataColumn("Oct", typeof(double));
			DataColumn column12 = new DataColumn("Nov", typeof(double));
			DataColumn column13 = new DataColumn("Dec", typeof(double));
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
			if (Operators.CompareString(strCurrYear, "", TextCompare: true) != 0)
			{
				string text = "SELECT  '" + strCurrYear + "' as [Year],  convert(numeric(18,4),Isnull([Jan],0)) as [Jan] , Isnull([Feb],0) [Feb], Isnull([Mar],0) [Mar], Isnull([Apr],0) [Apr], Isnull([May],0) [May], Isnull([Jun],0) [Jun], Isnull([Jul],0) [Jul], Isnull([Aug],0) [Aug], Isnull([Sep],0) [Sep], Isnull([Oct],0) [Oct], Isnull([Nov],0) [Nov], Isnull([Dec],0) [Dec] FROM         (SELECT CONVERT(varchar(3), datename(month, DATEADD(MONTH, DATEDIFF(month, 0, sale_date), 0))) Sale_Date, sum((ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)) -  (ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) +   CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0) THEN isnull(tblsaleslineitems.mem_discount_amount,  0) ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0) +  ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0) ) -  CASE WHEN (isnull(tblSales.showtagprice, 0) = 0) then 0   Else  (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) end ) as SalesAmt  FROM         tblDefProducts INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id AND tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN  tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ";
				if (strCriteria.Trim().Length > 0)
				{
					text = text + " AND " + strCriteria;
				}
				text = text + "AND DatePart(year,tblSales.Sale_date) = " + strCurrYear + " ";
				text += " GROUP BY CONVERT(varchar(3), datename(month, DATEADD(MONTH, DATEDIFF(month, 0, sale_date), 0))))   x PIVOT (sum(SalesAmt) FOR sale_date IN ([Jan],  [Feb], [Mar], [Apr], [May], [Jun], [Jul], [Aug], [Sep], [Oct], [Nov], [Dec])) p ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				DataRow dataRow = new DALReports().ReturnDataRow(text);
				if (dataRow == null)
				{
					AddDataRow(dataTable, strCurrYear);
				}
				else
				{
					dataTable.ImportRow(dataRow);
				}
			}
			if (Operators.CompareString(strLastYear, "", TextCompare: true) != 0)
			{
				string text = "SELECT  '" + strLastYear + "' as [Year],  convert(numeric(18,4),Isnull([Jan],0)) as [Jan] , Isnull([Feb],0) [Feb], Isnull([Mar],0) [Mar], Isnull([Apr],0) [Apr], Isnull([May],0) [May], Isnull([Jun],0) [Jun], Isnull([Jul],0) [Jul], Isnull([Aug],0) [Aug], Isnull([Sep],0) [Sep], Isnull([Oct],0) [Oct], Isnull([Nov],0) [Nov], Isnull([Dec],0) [Dec] FROM         (SELECT CONVERT(varchar(3), datename(month, DATEADD(MONTH, DATEDIFF(month, 0, sale_date), 0))) Sale_Date, sum((ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)) -  (ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) +   CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0) THEN isnull(tblsaleslineitems.mem_discount_amount,  0) ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0) +  ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)    )+ (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) as SalesAmt  FROM         tblDefProducts INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id AND tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN  tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ";
				if (strCriteria.Trim().Length > 0)
				{
					text = text + " AND " + strCriteria;
				}
				text = text + "AND DatePart(year,tblSales.Sale_date) = " + strLastYear + " ";
				text += " GROUP BY CONVERT(varchar(3), datename(month, DATEADD(MONTH, DATEDIFF(month, 0, sale_date), 0))))   x PIVOT (sum(SalesAmt) FOR sale_date IN ([Jan],  [Feb], [Mar], [Apr], [May], [Jun], [Jul], [Aug], [Sep], [Oct], [Nov], [Dec])) p ";
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2 = new DALReports().ReturnDataRow(text);
				if (dataRow2 == null)
				{
					AddDataRow(dataTable, strLastYear);
				}
				else
				{
					dataTable.ImportRow(dataRow2);
				}
			}
			if (Operators.CompareString(strSecondLastYear, "", TextCompare: true) != 0)
			{
				string text = "SELECT  '" + strSecondLastYear + "' as [Year],  convert(numeric(18,4),Isnull([Jan],0)) as [Jan] , Isnull([Feb],0) [Feb], Isnull([Mar],0) [Mar], Isnull([Apr],0) [Apr], Isnull([May],0) [May], Isnull([Jun],0) [Jun], Isnull([Jul],0) [Jul], Isnull([Aug],0) [Aug], Isnull([Sep],0) [Sep], Isnull([Oct],0) [Oct], Isnull([Nov],0) [Nov], Isnull([Dec],0) [Dec] FROM         (SELECT CONVERT(varchar(3), datename(month, DATEADD(MONTH, DATEDIFF(month, 0, sale_date), 0))) Sale_Date, sum((ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)) -  (ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) +   CASE WHEN (isnull(tblsaleslineitems.CustomerDiscount, 0) = 0) THEN isnull(tblsaleslineitems.mem_discount_amount,  0) ELSE isnull(tblsaleslineitems.CustomerDiscount, 0) END * ISNULL(tblSalesLineItems.qty, 0) +  ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)    )+ (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) as SalesAmt  FROM         tblDefProducts INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id AND tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN  tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ";
				if (strCriteria.Trim().Length > 0)
				{
					text = text + " AND " + strCriteria;
				}
				text = text + "AND DatePart(year,tblSales.Sale_date) = " + strSecondLastYear + " ";
				text += " GROUP BY CONVERT(varchar(3), datename(month, DATEADD(MONTH, DATEDIFF(month, 0, sale_date), 0))))   x PIVOT (sum(SalesAmt) FOR sale_date IN ([Jan],  [Feb], [Mar], [Apr], [May], [Jun], [Jul], [Aug], [Sep], [Oct], [Nov], [Dec])) p ";
				DataRow dataRow3 = new DALReports().ReturnDataRow(text);
				if (dataRow3 == null)
				{
					AddDataRow(dataTable, strSecondLastYear);
				}
				else
				{
					dataTable.ImportRow(dataRow3);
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

	private void AddDataRow(DataTable dtReport, string strYear)
	{
		DataRow dataRow = dtReport.NewRow();
		dataRow["Year"] = strYear;
		dataRow["Jan"] = 0;
		dataRow["Feb"] = 0;
		dataRow["Mar"] = 0;
		dataRow["Apr"] = 0;
		dataRow["May"] = 0;
		dataRow["Jun"] = 0;
		dataRow["Jul"] = 0;
		dataRow["Aug"] = 0;
		dataRow["Sep"] = 0;
		dataRow["Oct"] = 0;
		dataRow["Nov"] = 0;
		dataRow["Dec"] = 0;
		dtReport.Rows.Add(dataRow);
	}

	public static void GenerateGraphicalReport(DataTable dtResults)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete from tblTempSalesTrendAnalysis";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			foreach (DataRow row in dtResults.Rows)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Jan',"), row["Jan"]), ")"));
				string commandText2 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Feb',"), row["Feb"]), ")"));
				string commandText3 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Mar',"), row["Mar"]), ")"));
				string commandText4 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Apr',"), row["Apr"]), ")"));
				string commandText5 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','May',"), row["May"]), ")"));
				string commandText6 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Jun',"), row["Jun"]), ")"));
				string commandText7 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Jul',"), row["Jul"]), ")"));
				string commandText8 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Aug',"), row["Aug"]), ")"));
				string commandText9 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Sep',"), row["Sep"]), ")"));
				string commandText10 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Oct',"), row["Oct"]), ")"));
				string commandText11 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Nov',"), row["Nov"]), ")"));
				string commandText12 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText12, null, ref RecrodAffected));
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("Insert into tblTempSalesTrendAnalysis(mYear, mMonth, Rev) VALUES('", row["Year"]), "','Dec',"), row["Dec"]), ")"));
				string commandText13 = text;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText13, null, ref RecrodAffected));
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
