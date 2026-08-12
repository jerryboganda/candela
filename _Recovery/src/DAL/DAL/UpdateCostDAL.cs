using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class UpdateCostDAL
{
	[DebuggerNonUserCode]
	public UpdateCostDAL()
	{
	}

	public bool UpdateCost(DateTime fromDate, DateTime toDate, string strlineitem, string Condition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			StringBuilder stringBuilder = new StringBuilder(" ");
			if ((Operators.CompareString(Condition, "Sales", TextCompare: true) == 0) | (Operators.CompareString(Condition, "", TextCompare: true) == 0))
			{
				stringBuilder.Append(" UPDATE sli SET sli.avg_Cost = tpi.Avg_Cost_Price ");
				stringBuilder.Append(" FROM tblSalesLineItems sli INNER JOIN tblsales sl ");
				stringBuilder.Append(" ON sli.sale_id=sl.sale_id AND sli.shop_id=sl.shop_id INNER JOIN tblProductItem tpi ");
				stringBuilder.Append(" ON sli.Product_Item_ID=tpi.Product_Item_ID INNER JOIN tbldefproducts ON tbldefproducts.product_id = tpi.product_id ");
				stringBuilder.Append(" INNER JOIN tbldefproductprice ON tbldefproductprice.product_item_id = tpi.product_item_id ");
				stringBuilder.Append(" INNER JOIN tbldeflineitems ON tbldeflineitems.line_item_id = tbldefproducts.line_item_id ");
				stringBuilder.Append(" INNER JOIN tbldefsizes ON tbldefsizes.size_id = tpi.size_id AND tbldefsizes.line_item_id = tbldeflineitems.line_item_id ");
				stringBuilder.Append(" INNER JOIN tbldefcombinitions ON tbldefcombinitions.combinition_id = tpi.combinition_id ");
				stringBuilder.Append(" AND tbldefcombinitions.line_item_id = tbldeflineitems.line_item_id ");
				stringBuilder.Append(" WHERE " + strlineitem + " AND sl.sale_date >= '" + fromDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
				stringBuilder.Append(" AND sl.sale_date <= '" + toDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
			}
			if ((Operators.CompareString(Condition, "STRs", TextCompare: true) == 0) | (Operators.CompareString(Condition, "", TextCompare: true) == 0))
			{
				stringBuilder.Append(" UPDATE tsi SET tsi.cost_price = tpi.Avg_Cost_Price ");
				stringBuilder.Append(" FROM tblStrItems tsi INNER JOIN tblStrs ts ");
				stringBuilder.Append(" ON tsi.str_id=ts.str_id INNER JOIN tblProductItem tpi ");
				stringBuilder.Append(" ON tsi.Product_Item_ID=tpi.Product_Item_ID INNER JOIN tbldefproducts ON tbldefproducts.product_id = tpi.product_id ");
				stringBuilder.Append(" INNER JOIN tbldefproductprice ON tbldefproductprice.product_item_id = tpi.product_item_id ");
				stringBuilder.Append(" INNER JOIN tbldeflineitems ON tbldeflineitems.line_item_id = tbldefproducts.line_item_id ");
				stringBuilder.Append(" INNER JOIN tbldefsizes ON tbldefsizes.size_id = tpi.size_id AND tbldefsizes.line_item_id = tbldeflineitems.line_item_id ");
				stringBuilder.Append(" INNER JOIN tbldefcombinitions ON tbldefcombinitions.combinition_id = tpi.combinition_id ");
				stringBuilder.Append(" AND tbldefcombinitions.line_item_id = tbldeflineitems.line_item_id ");
				stringBuilder.Append(" WHERE " + strlineitem + " AND ts.issue_date >= '" + fromDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
				stringBuilder.Append(" AND ts.issue_date <= '" + toDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
			}
			string commandText = stringBuilder.ToString();
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}

	public bool UpdateGRNBasedCost(DateTime FromDate, DateTime ToDate, string UpdateScreen)
	{
		double num = 0.0;
		double num2 = 0.0;
		try
		{
			string text = "";
			if (Operators.CompareString(UpdateScreen, "Sales", TextCompare: true) == 0)
			{
			}
			DataTable gRNDetails = GetGRNDetails(FromDate, ToDate);
			bool flag = Operators.CompareString(UpdateScreen, "STR", TextCompare: true) == 0;
			foreach (DataRow row in gRNDetails.Rows)
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				text = "";
				DateTime dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row[1]));
				if (Operators.CompareString(UpdateScreen, "STR", TextCompare: true) == 0)
				{
					text = "             UPDATE tblstritems       ";
					text += "    Set Cost_price = PInv.WeightedAvgCost        ";
					text += "    FROM         tblstritems INNER JOIN          ";
					text += "    tblstrs AS S ON tblstritems.str_id = S.str_id INNER JOIN     ";
					text += "    tblProductionInventory AS PInv ON tblstritems.Product_Item_ID = PInv.Product_Item_ID     ";
					text = text + "    WHERE    ( PInv.batch_type  = 'Purchase' ) and ( pinv.shop_id = " + row[3].ToString() + " ) and   (PInv.Batch_No = '" + row[0].ToString() + "') AND (S.issue_date >= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row[1])).ToString("yyyy-MM-dd 00:00:00") + "')           ";
				}
				else if (Operators.CompareString(UpdateScreen, "Sales", TextCompare: true) == 0)
				{
					text = "   UPDATE tblSalesLineItems     Set avg_Cost = PInv.WeightedAvgCost  , GRNDate = pinv.transaction_date , BatchNo = PInv.Batch_No    FROM         tblSalesLineItems INNER JOIN         tblSales AS S ON tblSalesLineItems.sale_id = S.sale_id AND tblSalesLineItems.shop_id = S.shop_id INNER JOIN       tblProductionInventory AS PInv ON tblSalesLineItems.Product_Item_ID = PInv.Product_Item_ID        WHERE    ( PInv.batch_type  = 'Purchase' ) and ( pinv.shop_id = " + row[3].ToString() + ")   and    (PInv.Batch_No = '" + row[0].ToString() + "') AND (S.sale_date >= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row[1])).ToString("yyyy-MM-dd hh:mm:ss tt") + "') ";
				}
				else if (Operators.CompareString(UpdateScreen, "Physical", TextCompare: true) == 0)
				{
					text = "   UPDATE tblphysicalinventoryitems     Set Cost_price = PInv.WeightedAvgCost       FROM         tblphysicalinventoryitems INNER JOIN         tblphysicalinventorychecks AS P ON tblphysicalinventoryitems.pcheck_id = P.pcheck_id AND tblphysicalinventoryitems.shop_id = P.shop_id INNER JOIN       tblProductionInventory AS PInv ON tblphysicalinventoryitems.Product_Item_ID = PInv.Product_Item_ID        WHERE    ( PInv.batch_type  = 'Purchase' ) and ( pinv.shop_id = " + row[3].ToString() + ") and    (PInv.Batch_No = '" + row[0].ToString() + "') AND (P.check_date >= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row[1])).ToString("yyyy-MM-dd hh:mm:ss tt") + "')     ";
				}
				try
				{
					string commandText = text.ToString();
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into TblLogCost ( FromDate , ToDate , GRNDate , Difference , CurrentDate , IsStr ) Values (  '" + FromDate.ToString("yyyy-MM-dd hh:mm:ss tt"), "' , '"), ToDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' , '"), Interaction.IIf(Operators.CompareString(dateTime.ToString("yyyy-MM-dd hh:mm:ss tt"), FromDate.ToString("yyyy-MM-dd hh:mm:ss tt"), TextCompare: true) < 0, FromDate.ToString("yyyy-MM-dd hh:mm:ss tt"), dateTime.ToString("yyyy-MM-dd hh:mm:ss tt"))), "' , "), num2 - num), " , Getdate() , '"), flag), "' )  "));
					string commandText2 = text.ToString();
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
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
			if (Operators.CompareString(UpdateScreen, "Sales", TextCompare: true) == 0)
			{
			}
			text = "";
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public static double GetSumOfCost(DateTime FromDate, SqlTransaction trans)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder(" ");
			stringBuilder.AppendLine(" SELECT     Sum( isnull(tblSalesLineItems.avg_cost, 0 )) ");
			stringBuilder.AppendLine(" FROM         tblSales INNER JOIN    ");
			stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id     ");
			stringBuilder.AppendLine(" AND tblSales.shop_id = tblSalesLineItems.shop_id      ");
			stringBuilder.AppendLine(" where tblSales.sale_date > = '" + FromDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'");
			DataTable dataTable = new DataTable("SumOFTotalCost");
			dataTable = new DALReports().GetDataTable(stringBuilder.ToString(), trans);
			if (dataTable.Rows.Count > 0)
			{
				return Conversion.Val(dataTable.Rows[0][0].ToString());
			}
			return 0.0;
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

	public static DataTable GetGRNDetails(DateTime FromDate, DateTime ToDate)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder(" ");
			stringBuilder.AppendLine(" SELECT      batch_no , invoice_date , invoice_no, Shop_ID          ");
			stringBuilder.AppendLine(" FROM        tblSupplierInvoice     ");
			stringBuilder.AppendLine(" WHERE      (invoice_date >= '" + FromDate.ToString("yyyy-MM-dd 00:00:00") + "') and Invoice_no <> 'ClosingINV'  AND (invoice_date <= '" + ToDate.ToString("yyyy-MM-dd 23:59:59") + "')");
			stringBuilder.AppendLine(" order by invoice_date");
			DataTable dataTable = new DataTable("GRNDetails");
			return new DALReports().GetDataTable(stringBuilder.ToString());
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

	public string GetMaxGRNDateFromLog(string Condition)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder(" ");
			stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select isnull( GRNDate , '' )  as [GRNDate] from tbllogcost where logid = ( select max(logid )  from tbllogcost where  ", Interaction.IIf(Operators.CompareString(Condition, "STR", TextCompare: true) == 0, " isStr = '1' ", " isStr = '0' ")), "  )  ")));
			DataTable dataTable = new DataTable("GetMaxGRNDateFromLog");
			dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0][0].ToString();
			}
			return "";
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
