using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class ProductItemDAL
{
	[DebuggerNonUserCode]
	public ProductItemDAL()
	{
	}

	public static double GetProductAvgCostPrice(int product_item_id)
	{
		try
		{
			string commandText = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ")  ";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static double GetProductPriceAgainstSupplier(int product_item_id)
	{
		double result = default(double);
		try
		{
			object obj = "SELECT     MAX(ISNULL(Product_Unit_Price, 0)) AS Product_Unit_Price   FROM         tblProductionInventory WHERE     (Product_Item_ID = " + Conversions.ToString(product_item_id) + ") AND (batch_type IN ('Purchase', 'Return')) GROUP BY production_inventory_id ORDER BY production_inventory_id DESC";
			result = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static double GetCurrentSKUStock(int intShopID, long lngSKUID, SqlTransaction transaction = null)
	{
		try
		{
			string commandText = "SELECT     quantity FROM tblShopProductInventory  WHERE     (shop_id = " + Conversions.ToString(intShopID) + "  AND Product_item_Id = " + Conversions.ToString(lngSKUID) + ")";
			if (transaction == null)
			{
				return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			}
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(transaction, CommandType.Text, commandText, null));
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
	}

	public static double GetSKUPrice(long lngSKUID)
	{
		try
		{
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product Item ID] = " + Conversions.ToString(lngSKUID));
			objDataTable = null;
			if (filterDataFromDataTable.Count > 0)
			{
				return Conversions.ToDouble(filterDataFromDataTable[0][13].ToString());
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
	}

	public static double IsAssemblyProduct(long SKUID)
	{
		try
		{
			string commandText = "Select isnull(basic_designed,1) as isAssembly from tbldefProducts p inner join tblProductItem i on p.Product_Id = i.Product_id where i.Product_Item_ID =" + Conversions.ToString(SKUID);
			byte b = Convert.ToByte(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			if (b == 2)
			{
				return -1.0;
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("ProductItemDAL -> IsAssemblyProduct " + ex2.Message);
		}
	}

	/// <summary>
	///  CR # 7604 This function is written to get current Stock and forumla of the child products against the given master product
	///  CR # 7727 Added ShopId parameter
	///  </summary>
	/// <param name="SKUId"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public static DataTable GetChildProductStock(long SKUId, double QtytoAdd, int ShopID)
	{
		try
		{
			string strSql = "select ass.Quantity  * " + Conversions.ToString(QtytoAdd) + "  as FormulaQty , isnull(pi.quantity,0) as Stock from tbldefProductAssembly ass left outer join( select i.Product_Item_ID , i.quantity from tblshopProductInventory i inner join tbldefProductAssembly a on a.Product_Item_ID_Part  = i.product_Item_ID  where a.Product_Item_ID_assembly =  " + Conversions.ToString(SKUId) + " and shop_id = " + Conversions.ToString(ShopID) + ") Pi  on ass.Product_Item_ID_Part = pi.Product_Item_ID  where Product_Item_ID_Assembly = " + Conversions.ToString(SKUId);
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("ProductItemDAL -> GetChildProductStock " + ex2.Message);
		}
	}

	public static DataTable GetChildProductStock_forSales(long SKUId, double QtytoAdd, int ShopID)
	{
		try
		{
			string text = "";
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Enable_Kitting_Recursion_Sales");
			text = "select ass.Quantity  * " + Conversions.ToString(QtytoAdd) + "  as FormulaQty , isnull(pi.quantity,0) as Stock, p.item_name, p.Product_code from tbldefProductAssembly ass left outer join( select i.Product_Item_ID , isnull(i.quantity,0) as quantity from tblshopProductInventory i inner join tbldefProductAssembly a on a.Product_Item_ID_Part  = i.product_Item_ID  where a.Product_Item_ID_assembly =  " + Conversions.ToString(SKUId) + " and shop_id = " + Conversions.ToString(ShopID) + ") Pi  on ass.Product_Item_ID_Part = pi.Product_Item_ID  inner join tblProductItem pt on pt.product_item_id = ass.Product_Item_ID_Part inner join tbldefproducts p on pt.Product_Id = p.product_id  where Product_Item_ID_Assembly = " + Conversions.ToString(SKUId);
			if (Operators.CompareString(systemConfigurationValue.ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				text += " Union all ";
				text = "select asm.quantity * " + Conversions.ToString(QtytoAdd) + " as FormulaQty , isnull(pi.quantity,0) as Stock, p.item_name, p.Product_code from tbldefProductAssembly asm inner join (select Product_Item_ID, isnull(quantity,0) as quantity from tblshopproductinventory  where shop_id = " + Conversions.ToString(ShopID) + ") pi on pi.product_item_id = asm.Product_Item_ID_Part  inner join tblProductItem pt on pt.product_item_id = asm.Product_Item_ID_Part inner join tbldefproducts p on pt.Product_Id = p.product_id    where Product_Item_ID_Assembly = " + Conversions.ToString(SKUId) + " and Product_Item_ID_Part not in   (select product_item_id_assembly from tbldefProductAssembly )   union all  select asm.quantity * " + Conversions.ToString(QtytoAdd) + " as FormulaQty , isnull(pi.quantity,0) as Stock, p.item_name, p.Product_code  from tbldefProductAssembly asm left outer join (select Product_Item_ID, isnull(quantity,0) as quantity from tblshopproductinventory   where shop_id = " + Conversions.ToString(ShopID) + ") pi on pi.product_item_id = asm.Product_Item_ID_Part    inner join tblProductItem pt on pt.product_item_id = asm.Product_Item_ID_Part inner join tbldefproducts p on pt.Product_Id = p.product_id  where product_item_id_assembly in (  select Product_Item_ID_Part from tbldefProductAssembly asm      where Product_Item_ID_Assembly = " + Conversions.ToString(SKUId) + " and Product_Item_ID_Part  in   (select product_item_id_assembly from tbldefProductAssembly )) ";
			}
			return new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("ProductItemDAL -> GetChildProductStock " + ex2.Message);
		}
	}
}
