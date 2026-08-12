using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class WOStockLevelDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private SqlDataAdapter objDA;

	public WOStockLevelDAL()
	{
		strSQL = string.Empty;
	}

	public DataTable GetWorkOrderStockLevel(int WOID, int ColorID, int ShopID)
	{
		try
		{
			strSQL = " select [material name] as [Material Name], [material code] as [Material Code], sum([work order Qty])  as [Work Order Qty], [Inventory], [Inventory] - sum([work order Qty]) as [Difference], [Status] from  (SELECT  tblDefProducts.item_name as [Material Name],   tblDefProducts.Product_code + '-' + tbldefsizes.field_code + '-' + tbldefcombinitions.field_code as [Material Code],  isnull(tblmmWOMaterialCost.UnitQty, 0) * isnull(qtydtl.qty, 0) as [Work Order Qty],   isnull(tblShopProductInventory.quantity, 0) as [Inventory],  case  when ((isnull(tblShopProductInventory.quantity, 0)) - (isnull(tblmmWOMaterialCost.UnitQty, 0) * isnull(qtydtl.qty, 0))) > 0  then 'Excess'  else 'Short'  end as [Status]  FROM  tblProductItem  INNER JOIN tblmmWOMaterialCost  ON tblProductItem.Product_Item_ID = tblmmWOMaterialCost.ItemId   INNER JOIN tblDefProducts   ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblShopProductInventory   ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID   inner join (select colorID,sum(Quantity) as Qty from tblmmwoqtydetail where workorderid = " + Conversions.ToString(WOID) + " group by colorID) as qtyDtl   on qtydtl.colorID=tblmmWOMaterialCost.ColorId  inner join tbldefcombinitions  on tbldefcombinitions.combinition_id = tblproductitem.combinition_id  inner join tbldefsizes  on tbldefsizes.size_id = tblproductitem.size_id  WHERE     (tblmmWOMaterialCost.WorkOrderId = " + Conversions.ToString(WOID) + ") and (tblshopproductinventory.shop_id = " + Conversions.ToString(ShopID) + ") ";
			if (ColorID > 0)
			{
				strSQL = strSQL + " and (tblmmWOMaterialCost.colorid = " + Conversions.ToString(ColorID) + ")";
			}
			strSQL += " ) as a";
			strSQL += " group by [Material code], [material name], [Inventory], [Status] ";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			objDA.Fill(dataTable);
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
			objDA = null;
		}
	}
}
