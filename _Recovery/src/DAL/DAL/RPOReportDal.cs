using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class RPOReportDal
{
	[DebuggerNonUserCode]
	public RPOReportDal()
	{
	}

	public DataTable DisplayReport(string strCondition)
	{
		try
		{
			string text = "";
			text = "SELECT \r\n    m.MRPOID, \r\n    m.transactiondate AS [MRPO Date], \r\n    sh.shop_name AS [Shop Name], \r\n    tbldefproducts.Product_code AS [Product Code], \r\n    tbldefproducts.item_name AS [Product Name], \r\n    r.rpostatus AS [RPO Status], \r\n    SUM(ISNULL(rd.po_qty, 0)) AS [System Generated Qty], \r\n    CONVERT(NUMERIC(18, 4), SUM((rd.po_qty * rd.Product_Unit_Price) + ISNULL(rd.Total_ST_Amount, 0) - ISNULL(rd.DiscTotal, 0))) AS [System Generated Value], \r\n    SUM(ISNULL(shop_qty, 0)) AS [Shop Qty], \r\n    CONVERT(NUMERIC(18, 4), SUM((rd.shop_qty * rd.Product_Unit_Price) + ISNULL(rd.Total_ST_Amount, 0) - ISNULL(rd.DiscTotal, 0))) AS [Shop Qty Value], \r\n    SUM(ISNULL(rd.final_qty, 0)) AS [Final Qty], \r\n    CONVERT(NUMERIC(18, 4), SUM((rd.Final_qty * rd.Product_Unit_Price) + ISNULL(rd.Total_ST_Amount, 0) - ISNULL(rd.DiscTotal, 0))) AS [Final Qty Value], \r\n    SUM(ISNULL(str.DispatchedQty, 0)) AS [Dispatched Qty], \r\n    CONVERT(NUMERIC(18, 4), SUM((ISNULL(str.str_quantity, 0) * ISNULL(str.cost_price, 0)))) AS [Dispatch Qty Value] \r\nFROM tblMRPO m \r\nINNER JOIN tblRPO r ON m.MRPOID = r.MRPOID \r\nINNER JOIN tblRPODetail rd ON rd.RPOID = r.RPOID AND r.RPOShopID = rd.shop_id \r\nINNER JOIN tblProductItem p ON rd.Product_item_id = p.Product_Item_ID \r\nINNER JOIN tbldefproducts ON tbldefproducts.product_id = p.Product_ID \r\nINNER JOIN tbldefshops sh ON sh.shop_id = rd.shop_id \r\nINNER JOIN tblDefProductPrice ON tblDefProductPrice.Product_Item_ID = p.Product_Item_ID \r\nLEFT OUTER JOIN ( \r\n    SELECT \r\n        m.MRPOID, \r\n        si.Product_item_id, \r\n        str.receive_shop_id, \r\n        CONVERT(NUMERIC(16, 4), ROUND(SUM(si.str_quantity / CASE WHEN (ISNULL(tbldefproducts.pur_con_factor, 0) = 0) THEN 1 ELSE tbldefproducts.Pur_Con_factor END), 2)) AS DispatchedQty, \r\n        si.str_quantity, \r\n        si.cost_price \r\n    FROM tblstrs str \r\n    INNER JOIN tblstritems si ON str.str_id = si.str_id \r\n    INNER JOIN tblMRPO m ON str.MRPOID = m.MRPOID \r\n    INNER JOIN tblProductItem p ON p.Product_Item_ID = si.Product_Item_ID \r\n    INNER JOIN tbldefproducts ON tbldefproducts.product_id = p.Product_ID \r\n    GROUP BY m.MRPOID, si.Product_item_id, str.receive_shop_id, si.cost_price, si.str_quantity \r\n) str ON str.MRPOID = m.MRPOID AND str.Product_Item_ID = rd.Product_item_id AND str.receive_shop_id = rd.shop_id \r\nWHERE " + strCondition + "\r\nGROUP BY m.MRPOID, tbldefproducts.Product_code, tbldefproducts.item_name, sh.shop_name, m.Transactiondate, r.rpostatus \r\nORDER BY sh.shop_name";
			DataTable dataTable = new DataTable();
			return new DALReports().GetDataTable(text);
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
}
