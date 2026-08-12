using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class PhysicalAuditSearchDAL
{
	[DebuggerNonUserCode]
	public PhysicalAuditSearchDAL()
	{
	}

	public bool IsValidateForDelete(Product objProduct)
	{
		try
		{
			string commandText = "";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductionInventory)");
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		bool result = default(bool);
		return result;
	}

	public bool Update(Size objSize)
	{
		bool result = default(bool);
		return result;
	}

	public bool Deleted(PhysicalInventoryChecks objPhysicalInventoryChecks)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		DataTable result = default(DataTable);
		return result;
	}

	public DataTable FillSearchCriteria(int intShopId)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "SELECT pcheck_id, check_date AS [Audit Date], status AS Status  FROM tblPhysicalInventoryChecks  Where shop_id = " + Conversions.ToString(intShopId);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public DataTable DisplaySearch(PhysicalInventoryChecks objPhy, string strProductStatus)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string text = "SELECT tblproductItem.product_item_id,tblPhysicalInventoryChecks.check_date , ";
			text = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? (text + "tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS Product,  tblDefProducts.Item_Name AS [Product Name], tblDefSizes.field_name as Size,  tblDefCombinitions.field_name as Color,") : (text + "tblDefProducts.Product_number AS Product, tblDefProducts.Item_Name AS [Product Name], tblDefSizes.field_name as Size,  tblDefCombinitions.field_name as Color, "));
			text = text + "  tblPhysicalInventoryItems.System_Quantity AS [System Qty], ISNULL(tblPhysicalInventoryItems.Product_price, 0) as Price, ISNULL(tblPhysicalInventoryItems.Product_price, 0)  * tblPhysicalInventoryItems.System_Quantity AS SystemRval, ISNULL(tblPhysicalInventoryItems.cost_price, 0)  * tblPhysicalInventoryItems.System_Quantity AS SystemCval, tblPhysicalInventoryItems.Physical_Quantity AS [Physical Qty],  ISNULL(tblPhysicalInventoryItems.Product_price, 0) * tblPhysicalInventoryItems.Physical_Quantity AS PhysicalRVal,  ISNULL(tblPhysicalInventoryItems.cost_price, 0) * tblPhysicalInventoryItems.Physical_Quantity AS PhysicalCVal,  tblPhysicalInventoryItems.Physical_Quantity - tblPhysicalInventoryItems.System_Quantity AS Diff, ISNULL(tblPhysicalInventoryItems.Product_price, 0)  * (tblPhysicalInventoryItems.Physical_Quantity - tblPhysicalInventoryItems.System_Quantity) AS DiffRVal,  ISNULL(tblPhysicalInventoryItems.cost_price, 0) * (tblPhysicalInventoryItems.Physical_Quantity - tblPhysicalInventoryItems.System_Quantity)  AS DiffCVal, tblPhysicalInventoryItems.charged_to AS 'Charge To', tblPhysicalInventoryItems.Comments,  tblPhysicalInventoryItems.Display_Item AS Display, tblPhysicalInventoryChecks.Status, convert(bit,0) as IsDiscounted  FROM tblDefCombinitions INNER JOIN  tblProductItem INNER JOIN  tblDefSizes ON    tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProducts ON   tblProductItem.Product_ID = tblDefProducts.product_id ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN  tblPhysicalInventoryChecks INNER JOIN  tblPhysicalInventoryItems ON   tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id  AND  tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id  ON  tblProductItem.Product_Item_ID = tblPhysicalInventoryItems.Product_Item_ID  WHERE tblPhysicalInventoryChecks.shop_id = " + Conversions.ToString(objPhy.ShopID) + " AND   (tblPhysicalInventoryChecks.pcheck_id = " + Conversions.ToString(objPhy.PCheckID) + ") ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strProductStatus, "Physical Audit Items", TextCompare: true) == 0)
			{
				text += " AND tblPhysicalInventoryItems.Display_Item = 1 ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strProductStatus, "Other", TextCompare: true) == 0)
			{
				text += " AND tblPhysicalInventoryItems.Display_Item = 0 ";
			}
			text += " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number,  tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public DataTable DisplaySearchDiscountedPrice(PhysicalInventoryChecks objPhy, string strProductStatus)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string commandText = "Exec spDiscountedPrices '" + Strings.Format(objPhy.CheckDate, "yyyy-MM-dd") + "', " + Conversions.ToString(objPhy.ShopID);
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			commandText = "SELECT tblproductItem.product_item_id,tblPhysicalInventoryChecks.check_date, ";
			commandText = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? (commandText + "tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS Product,  tblDefProducts.Item_Name AS [Product Name], tblDefSizes.field_name as Size,  tblDefCombinitions.field_name as Color,") : (commandText + "tblDefProducts.Product_number AS Product, tblDefProducts.Item_Name AS [Product Name], tblDefSizes.field_name as Size,  tblDefCombinitions.field_name as Color, "));
			commandText = commandText + "  tblPhysicalInventoryItems.System_Quantity AS [System Qty], ISNULL(DP.DiscountedPrice, tblPhysicalInventoryItems.Product_price) as Price, ISNULL(DP.DiscountedPrice, tblPhysicalInventoryItems.Product_price)   * tblPhysicalInventoryItems.System_Quantity AS SystemRval, ISNULL(tblPhysicalInventoryItems.cost_price, 0)  * tblPhysicalInventoryItems.System_Quantity AS SystemCval, tblPhysicalInventoryItems.Physical_Quantity AS [Physical Qty],  ISNULL(DP.DiscountedPrice, tblPhysicalInventoryItems.Product_price) * tblPhysicalInventoryItems.Physical_Quantity AS PhysicalRVal,  ISNULL(tblPhysicalInventoryItems.cost_price, 0) * tblPhysicalInventoryItems.Physical_Quantity AS PhysicalCVal,  tblPhysicalInventoryItems.Physical_Quantity - tblPhysicalInventoryItems.System_Quantity AS Diff, ISNULL(DP.DiscountedPrice, tblPhysicalInventoryItems.Product_price)   * (tblPhysicalInventoryItems.Physical_Quantity - tblPhysicalInventoryItems.System_Quantity) AS DiffRVal,  ISNULL(tblPhysicalInventoryItems.cost_price, 0) * (tblPhysicalInventoryItems.Physical_Quantity - tblPhysicalInventoryItems.System_Quantity)  AS DiffCVal, tblPhysicalInventoryItems.charged_to AS 'Charge To', tblPhysicalInventoryItems.Comments,  tblPhysicalInventoryItems.Display_Item AS Display, tblPhysicalInventoryChecks.Status, Case when (Dp.Productitemid is null) then convert(bit ,0) else convert(bit ,1) end as IsDiscounted  FROM tblDefCombinitions INNER JOIN  tblProductItem INNER JOIN  tblDefSizes ON    tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProducts ON   tblProductItem.Product_ID = tblDefProducts.product_id ON  tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN  tblPhysicalInventoryChecks INNER JOIN  tblPhysicalInventoryItems ON   tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id  AND  tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id  ON  tblProductItem.Product_Item_ID = tblPhysicalInventoryItems.Product_Item_ID  Left outer join tblDiscountedPrice Dp on tblPhysicalInventoryItems.product_item_id = Dp.productitemid and Dp.shopid =  tblPhysicalInventoryItems.shop_id  WHERE tblPhysicalInventoryChecks.shop_id = " + Conversions.ToString(objPhy.ShopID) + " AND   (tblPhysicalInventoryChecks.pcheck_id = " + Conversions.ToString(objPhy.PCheckID) + ") ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strProductStatus, "Physical Audit Items", TextCompare: true) == 0)
			{
				commandText += " AND tblPhysicalInventoryItems.Display_Item = 1 ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strProductStatus, "Other", TextCompare: true) == 0)
			{
				commandText += " AND tblPhysicalInventoryItems.Display_Item = 0 ";
			}
			commandText += " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number,  tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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
