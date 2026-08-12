using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class STROneToManyDAL
{
	[DebuggerNonUserCode]
	public STROneToManyDAL()
	{
	}

	public bool Add(STROneToOne objStr1to1)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Update(SetProductStatus objSetProductStatus)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="objChangeProductNo"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT DISTINCT  template_name From tblDefShopPriorityTemplate ORDER BY template_name  ";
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

	public DataTable GetShop_ShopPriority(int UserType, int UserID, int DestinationShopID, string PriorityTemplate)
	{
		try
		{
			string selectCommandText = (((UserType == 1) | (UserType == 2)) ? ("SELECT '(' + tblDefShops.Shop_Code + ') ' +  tblDefShops.shop_name as Shop, tblDefShops.shop_id as [shop id], tblDefShops.Shop_Code [Shop Code] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id WHERE (tblDefShopPriorityTemplate.template_name = '" + PriorityTemplate + "') AND tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')   and tblDefShops.Shop_ID <> " + Conversions.ToString(DestinationShopID) + " ORDER BY tblDefShopPriorityTemplate.shop_priority, tblDefShops.shop_code") : ((UserType != 3) ? ("SELECT '(' + tblDefShops.Shop_Code + ') ' +  tblDefShops.shop_name as Shop, tblDefShops.shop_id as [shop id], tblDefShops.shop_code [Shop Code] FROM tblDefShops INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id WHERE (tblDefShopPriorityTemplate.template_name = '" + PriorityTemplate + "') AND tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')   and tblDefShops.Shop_ID <> " + Conversions.ToString(DestinationShopID) + " ORDER BY tblDefShopPriorityTemplate.shop_priority, tblDefShops.shop_code") : ("   SELECT     '(' + tblDefShops.shop_code + ') ' + tblDefShops.shop_name AS Shop, tblDefShops.shop_id as  [shop id], tblDefShops.shop_code [Shop Code]  FROM         tblDefShops INNER JOIN   tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN   tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id INNER JOIN   tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id   WHERE     (tblDefShopPriorityTemplate.template_name = 'ahsan') AND (tblDefShopGroups.field_name IN ('Sales Shop', 'Packing Shop')) AND                       (tblDefShops.shop_id <> '" + Conversions.ToString(DestinationShopID) + "') AND (tblSecurityGroupShops.Group_Id =                           (SELECT     TblSecurityUser.group_id                             From TblSecurityUser                             WHERE      User_id = '" + Conversions.ToString(UserID) + "'))  ORDER BY tblDefShopPriorityTemplate.shop_priority, tblDefShops.shop_code")));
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

	public DataTable GetGRN_WithMRPO(int SupplierID, int ShopID, string UserType)
	{
		string text = "";
		try
		{
			text = "select si.po_id,convert(nvarchar(50), si.batch_no) as batch_no, MR.MRPOID from tblSupplierInvoice si  inner join tblPurchaseOrders po on si.shop_id =  po.shop_id and si.po_id =  po.po_id  and si.UserType = po.UserType inner join tblMRPO MR on mr.MRPOID = po.MRPOID  where si.supplier_id = " + Conversions.ToString(SupplierID) + " and si.shop_id = " + Conversions.ToString(ShopID) + " and si.UserType = '" + UserType + "' and isnull(si.STRMasterID,0) = 0 ";
			DataTable dataTable = new DALReports().GetDataTable(text);
			if (dataTable != null)
			{
				return dataTable;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
