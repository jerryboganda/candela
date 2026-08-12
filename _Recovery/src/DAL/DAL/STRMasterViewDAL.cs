using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class STRMasterViewDAL
{
	[DebuggerNonUserCode]
	public STRMasterViewDAL()
	{
	}

	public bool Add(Model.strBeforeGeneration objSTRGen)
	{
		return true;
	}

	/// <summary>
	/// </summary>
	/// <param name="objSetProductStatus"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(SetProductStatus objSetProductStatus)
	{
		return true;
	}

	public bool Deleted(ChangeProductNo objChangeProductNo)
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
			string selectCommandText = "SELECT tblStrMaster.str_master_id [Master STR #], tblStrMaster.str_date [STR Date], CASE WHEN CONVERT(varchar, tblStrMaster.transfer_mode) = '1' THEN 'Many To One' ELSE 'One To Many' END as [Transfer Mode], tblStrMaster.str_name [STR Name], tblDefShops.shop_name [Shop], 'View STR' AS [Click to View STR], tblStrMaster.transfer_mode as Mode FROM tblStrMaster INNER JOIN tblDefShops ON tblStrMaster.src_dest_shop_id = tblDefShops.shop_id ORDER BY tblStrMaster.str_master_id DESC";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable Get_STR_MasterInfo(MasterSTRView objModel)
	{
		try
		{
			string selectCommandText = "SELECT tblStrMaster.str_name, tblDefShops.shop_name, tblStrMaster.str_date, Include_Ordered_Qty FROM tblStrMaster INNER JOIN      tblDefShops ON      tblStrMaster.src_dest_shop_id = tblDefShops.shop_id WHERE (tblStrMaster.str_master_id = " + Conversions.ToString(objModel.Master_STRID) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable Get_STR_ProductInfo(MasterSTRView objModel)
	{
		try
		{
			string selectCommandText = "SELECT   null as sr_no,  tblstritems.str_item_id, tblSTRs.str_master_id, Prd.item_name, Prd.Product_number, [Size].field_code AS Size_Code, [Size].field_name AS [Size], Comb.field_code AS Comb_Code,  Comb.field_name AS Combinition, 0.00 as source_product_balance , tblstritems.Product_Item_ID  ,tblSTRs.str_id  FROM         dbo.tblSTRs tblSTRs INNER JOIN  tblstritems on tblSTRs.str_id =  tblstritems.str_id INNER JOIN  dbo.tblProductItem SKU ON tblstritems.Product_Item_ID = SKU.Product_Item_ID INNER JOIN  dbo.tblDefProducts Prd ON SKU.Product_ID = Prd.product_id INNER JOIN  dbo.tblDefSizes [Size] ON SKU.Size_ID = [Size].size_id INNER JOIN  dbo.tblDefCombinitions Comb ON SKU.Combinition_id = Comb.combinition_id  WHERE     (tblSTRs.str_master_id = " + Conversions.ToString(objModel.Master_STRID) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable Get_STR_ShopInfo(MasterSTRView objModel)
	{
		try
		{
			string selectCommandText = "SELECT  distinct tblSTRs.receive_shop_id as shop_id, Shop.shop_name, Shop.sort_order  FROM  dbo.tblstritems tblstritems INNER JOIN  tblSTRs on tblstritems.str_id= tblSTRs.str_id Inner join  dbo.tblstrmaster STRShop ON tblSTRs.str_master_id = STRShop.str_master_id INNER JOIN  dbo.tblDefShops Shop ON tblSTRs.receive_shop_id = Shop.shop_id   WHERE(tblSTRs.str_master_id = " + Conversions.ToString(objModel.Master_STRID) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable Get_STR_ShopQty(MasterSTRView objModel)
	{
		try
		{
			string selectCommandText = "SELECT  distinct  STRShop.receive_shop_id as shop_id, STRProduct.str_id, 0.0 as shop_balance, STRProduct.str_quantity as Order_Quantity, STRProduct.Product_Item_ID,  STRProduct.receive_quantity FROM  dbo.tblstritems STRProduct INNER JOIN  dbo.tblSTRs STRShop ON STRProduct.str_id = STRShop.str_id INNER JOIN  tblstrmaster ON STRShop.str_master_id= tblstrmaster.str_master_id  WHERE(STRShop.str_master_id = " + Conversions.ToString(objModel.Master_STRID) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable Get_DeliveryMedia(MasterSTRView objModel)
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblDefShops.shop_name [Shop Name], " + global::Utility.Utility.gstrInputLanguage + "  AS [Media], dbo.tblStrMasterShopData.comments Comments    FROM  dbo.tblStrMasterShopData INNER JOIN dbo.tblDefShops ON dbo.tblStrMasterShopData.shop_id = dbo.tblDefShops.shop_id INNER JOIN  dbo.cboTableCollection cbo ON dbo.tblStrMasterShopData.delivery_media = cbo.CboID  WHERE (tblStrMasterShopData.str_master_id =  " + Conversions.ToString(objModel.Master_STRID) + ") AND (cbo.CboTableName = N'cboDeliveryMedia')";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}
}
