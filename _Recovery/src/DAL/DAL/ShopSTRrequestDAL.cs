using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ShopSTRrequestDAL
{
	[DebuggerNonUserCode]
	public ShopSTRrequestDAL()
	{
	}

	public double GetShopProductQty(ShopSTRrequest objModel)
	{
		try
		{
			string selectCommandText = "Select Quantity from tblShopProductInventory WHERE Shop_ID =  " + Conversions.ToString(objModel.Str_Shop_ID) + " AND Product_Item_ID = " + Conversions.ToString(objModel.Product_Item_id);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return Conversions.ToDouble(Interaction.IIf(!(Information.IsDBNull(dataTable.Rows[0]["Quantity"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["Quantity"].ToString(), "", TextCompare: true) == 0)), dataTable.Rows[0]["Quantity"].ToString(), 0));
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

	public bool Add(DataTable dt, ShopSTRrequest objmodel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string empty = string.Empty;
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			empty = "select isnull(max(str_id),0) as str_id from tblSTRrequest";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
			objmodel.StrID = checked(num + 1);
			empty = "insert into tblSTRrequest(str_id,Str_shop_ID,IsDispatch,IsReceive,src_Shop_ID,Des_Shop_ID,shop_Str_Status,HO_Str_Status,Str_Date,STR_NO,STR_req_comments, AutoSTR)  Values(" + Conversions.ToString(objmodel.StrID) + "," + Conversions.ToString(objmodel.Str_Shop_ID) + ",'" + Conversions.ToString(objmodel.is_Dispatch) + "','" + Conversions.ToString(objmodel.is_receive) + "'," + Conversions.ToString(objmodel.FromShopID) + "," + Conversions.ToString(objmodel.toShopID) + ",'" + Conversions.ToString(objmodel.Shop_STR_Status) + "',0,'" + Strings.Format(objmodel.STR_Date, "yyyy/MM/dd hh:mm:ss tt") + "'," + Conversions.ToString(objmodel.STr_Req_NO) + ",'" + objmodel.STr_Req_Comments + "', '" + Conversions.ToString(objmodel.AutoStr) + "') ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			objmodel.ActivityLog.SQLType = "INSERT";
			objmodel.ActivityLog.TableName = "tblSTRrequest";
			objmodel.ActivityLog.SQL = empty;
			objmodel.ActivityLog.ShopID = objmodel.Str_Shop_ID;
			objmodel.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(objmodel.ActivityLog, sqlTransaction);
			objmodel.ActivityLog.FormAction = "Save";
			objmodel.ActivityLog.LogRef = Conversions.ToString(objmodel.StrID);
			objmodel.ActivityLog.RefType = "STR ID";
			UtilityDAL.BuildActivityLog(objmodel.ActivityLog, sqlTransaction);
			if (AddDetail(dt, sqlTransaction, objmodel))
			{
				sqlTransaction.Commit();
				return true;
			}
			sqlTransaction.Rollback();
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool AddDetail(DataTable dt, SqlTransaction trans, ShopSTRrequest objmodel)
	{
		int lErl = 7;
		try
		{
			string empty = string.Empty;
			foreach (DataRow row in dt.Rows)
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblSTRrequestDetail(Str_ID,Product_item_ID,Qty,Str_Shop_ID)  Values(" + Conversions.ToString(objmodel.StrID), ",'"), row["PrdItemID"]), "',"), row[7]), ","), objmodel.Str_Shop_ID), ") "));
				SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null);
				objmodel.ActivityLog.SQLType = "INSERT";
				objmodel.ActivityLog.TableName = "tblSTRrequestDetail";
				objmodel.ActivityLog.SQL = empty;
				objmodel.ActivityLog.ShopID = objmodel.Str_Shop_ID;
				UtilityDAL.BuildSQLLog(objmodel.ActivityLog, trans);
			}
			objmodel.ActivityLog.FormAction = "Save";
			objmodel.ActivityLog.LogRef = Conversions.ToString(objmodel.StrID);
			objmodel.ActivityLog.RefType = "STR ID";
			UtilityDAL.BuildActivityLog(objmodel.ActivityLog, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex, lErl);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public DataTable GetShopsList(string strCondition = "")
	{
		try
		{
			string selectCommandText = "Select shop_id as [Shop ID],shop_name as [Shop Name] from tbldefshops where closing_date is null and shop_id <> " + strCondition + "";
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "SELECT     dbo.tblSTRrequest.STR_ID, tblDefShops_1.shop_name AS [From Shop], dbo.tblDefShops.shop_name AS [To Shop], dbo.tblSTRrequest.IsDispatch, dbo.tblSTRrequest.IsReceive, case when tblSTRrequest.shop_STR_Status=0 then 'Open' when tblSTRrequest.shop_STR_Status=1 then 'Close' end as 'Shop Status', dbo.tblSTRrequest.STR_Date, tblSTRrequest.src_Shop_ID, tblSTRrequest.Des_Shop_ID, tblSTRrequest.Str_shop_ID,dbo.tblDefShops.shop_code AS [To Shop Code],tblstrrequest.str_no As [STR No],tblstrrequest.STR_req_comments as [comments],tblstrrequest.AutoSTR as [IsAutoSTR] FROM         dbo.tblSTRrequest INNER JOIN dbo.tblDefShops AS tblDefShops_1 ON dbo.tblSTRrequest.src_Shop_ID = tblDefShops_1.shop_id INNER JOIN dbo.tblDefShops ON dbo.tblSTRrequest.Des_Shop_ID = dbo.tblDefShops.shop_id where 1=1 ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, string.Empty, TextCompare: true) != 0)
			{
				text += strCondition;
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public DataTable GetDetailProducts(int strID, int Str_Shop_ID, string To_Shop_Code = "")
	{
		try
		{
			string selectCommandText = "SELECT     NULL AS [sr no], '' AS product_pic, tblDefProducts.Product_code AS PrdCode,  tblDefProducts.item_name AS PrdName,tblSTRrequestDetail.Product_Item_ID AS PrdItemID,  tblDefSizes.field_code AS sizecode,tblDefSizes.field_name AS sizename,  tblProductItem.Size_ID AS sizeid,tblProductItem.Combinition_id AS colorid,  tblDefCombinitions.field_code AS colorcode, tblDefCombinitions.field_name AS colorname,  CONVERT(money, 0) AS [Source Qty],tblSTRrequestDetail.Qty AS [" + To_Shop_Code + "], \tnull  AS [" + To_Shop_Code + "-Prev Bal],tblSTRrequestDetail.Qty AS [Total Order Qty], CONVERT(money, 0) AS [Src.Bal Qty], tblSTRrequest.STR_ID,   tblSTRrequest.Str_shop_ID, tblSTRrequestDetail.Qty AS [STR Qty],   tblSTRrequest.src_Shop_ID AS [From Shop ID], tblSTRrequest.Des_Shop_ID AS [To Shop ID]  FROM         tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblSTRrequest INNER JOIN  tblSTRrequestDetail ON tblSTRrequest.STR_ID = tblSTRrequestDetail.Str_ID AND tblSTRrequest.Str_shop_ID = tblSTRrequestDetail.Str_Shop_ID ON  tblProductItem.Product_Item_ID = tblSTRrequestDetail.Product_item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE     (tblSTRrequest.STR_ID = " + Conversions.ToString(strID) + " ) AND (tblSTRrequest.Str_shop_ID = " + Conversions.ToString(Str_Shop_ID) + ") ";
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

	public DataTable GetAllRecords(string strCondition = "")
	{
		try
		{
			string text = "SELECT     tblDefShops_2.shop_name AS [Request From Shop], tblSTRrequest.STR_ID, tblDefShops_1.shop_name AS [Dispatch Shop],  tblDefShops.shop_name AS [To Shop], tblSTRrequest.IsDispatch, tblSTRrequest.IsReceive, tblSTRrequest.STR_Date, tblSTRrequest.src_Shop_ID,  tblSTRrequest.Des_Shop_ID, tblSTRrequest.Str_shop_ID, tblDefShops.shop_code AS [To Shop Code],a.qty as [Qty],  CASE WHEN tblSTRrequest.HO_STR_Status = 0 THEN 'Open' WHEN tblSTRrequest.HO_STR_Status = 1 THEN 'Close' END AS HO_STR_Status,STR_NO as [STR req no]  ,tblSTRrequest.STR_req_comments as Comments FROM         tblSTRrequest INNER JOIN tblDefShops AS tblDefShops_1 ON tblSTRrequest.src_Shop_ID = tblDefShops_1.shop_id INNER JOIN tblDefShops ON tblSTRrequest.Des_Shop_ID = tblDefShops.shop_id INNER JOIN  tblDefShops AS tblDefShops_2 ON tblSTRrequest.Str_shop_ID = tblDefShops_2.shop_id inner join  (SELECT     tblSTRrequest.STR_ID, tblSTRrequest.Str_shop_ID, SUM(tblSTRrequestDetail.Qty) AS Qty FROM         tblSTRrequest INNER JOIN tblSTRrequestDetail ON tblSTRrequest.STR_ID = tblSTRrequestDetail.Str_ID AND tblSTRrequest.Str_shop_ID = tblSTRrequestDetail.Str_Shop_ID";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, string.Empty, TextCompare: true) != 0)
			{
				text += strCondition;
			}
			text += "  Group by tblSTRrequest.Str_shop_ID,tblSTRrequest.STR_ID)as a on tblSTRrequest.str_id=a.str_id and tblSTRrequest.Str_shop_ID=a.Str_shop_ID Where (1=1) ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, string.Empty, TextCompare: true) != 0)
			{
				text += strCondition;
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public DataTable GetProducts(int strID, int Str_Shop_ID)
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblstrRequest.str_id,dbo.tblSTRRequest.Str_Shop_id,dbo.tblDefProducts.Product_code,dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_name AS Size, dbo.tblDefCombinitions.field_name AS Color,case when  tblShopProductInventory.quantity is null then 0 when tblShopProductInventory.quantity is not  Null then tblShopProductInventory.quantity end as 'Quantity'  ,  dbo.tblSTRrequestDetail.Qty AS [STR Qty],ROUND(CASE WHEN tblDefProducts.Pur_Con_factor > 0 THEN CAST(tblSTRrequestDetail.Qty / tblDefProducts.Pur_Con_factor AS decimal(18, 4))  ELSE tblSTRrequestDetail.Qty END, 4) AS STRQty_inPacks, tblDefProducts.Pur_Con_factor,tblSTRrequestDetail.Product_item_ID,tblSTRrequest.src_Shop_ID AS [From Shop ID], tblSTRrequest.Des_Shop_ID AS [To Shop ID] FROM         dbo.tblProductItem INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN dbo.tblSTRrequest INNER JOIN dbo.tblSTRrequestDetail ON dbo.tblSTRrequest.STR_ID = dbo.tblSTRrequestDetail.Str_ID AND  dbo.tblSTRrequest.Str_shop_ID = dbo.tblSTRrequestDetail.Str_Shop_ID ON dbo.tblProductItem.Product_Item_ID = dbo.tblSTRrequestDetail.Product_item_ID INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id LEFT OUTER JOIN tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID AND tblSTRrequest.Str_shop_ID = tblShopProductInventory.shop_id where dbo.tblstrRequest.str_id=" + Conversions.ToString(strID) + " AND dbo.tblSTRRequest.Str_Shop_id=" + Conversions.ToString(Str_Shop_ID) + "";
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

	public bool UpdateHOStatus(bool Condition, int str_id, int Shop_id)
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			string commandText = "Update tblStrRequest set HO_STR_Status='" + Conversions.ToString(Condition) + "' where str_id=" + Conversions.ToString(str_id) + " AND Str_shop_ID=" + Conversions.ToString(Shop_id) + "";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public bool UpdateShopStatus(bool Condition, int str_id, int Shop_id)
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			string text = "Update tblStrRequest set Shop_STR_Status='" + Conversions.ToString(Condition) + "' where str_id=" + Conversions.ToString(str_id) + " AND Str_shop_ID=" + Conversions.ToString(Shop_id) + "";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblSTRrequest";
			activityLog.SQL = text;
			activityLog.ShopID = Shop_id;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public int GetMaxStrReqNo()
	{
		try
		{
			int num = 0;
			string empty = string.Empty;
			empty = "select isnull(max(str_no),0)+1 as STR_no from tblstrrequest";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetProductInformation(bool Group)
	{
		try
		{
			string text = "SELECT     TOP 100 PERCENT '' AS [str id], '' as str_shop_id,  ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) != 0) ? (text + " dbo.tblDefProducts.Product_number AS [prdcode], ") : (text + " case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [prdcode], "));
			text = text + "      tblDefProducts.item_name AS [prdname], tblDefSizes.field_name AS [SizeName], tblDefCombinitions.field_name AS [ColorName],    CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),0) As [Shop Qty], CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),1) As [Str Qty],  CONVERT( NUMERIC(12," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),1) /  CASE isnull(tblDefProducts.Pur_Con_factor,0)  WHEN 0 THEN 1  ELSE tblDefProducts.Pur_Con_factor END As [Str Pack Qty],  CASE isnull(tblDefProducts.Pur_Con_factor,0)  WHEN 0 THEN 1  ELSE tblDefProducts.Pur_Con_factor END AS [Conv. Factor], tblProductItem.Product_Item_ID AS [prditemid],  '' AS [from shop id], '' AS [to shop id]  FROM         tblDefProducts inner join tbldeflineitems on tblDefProducts.line_item_id = tbldeflineitems.line_item_id  LEFT OUTER JOIN  cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id INNER JOIN   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN    tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN   cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID  WHERE     (tblDefProductPrice.end_date IS NULL)  ORDER BY tblDefProducts.Product_number, tblDefCombinitions.field_code, tblDefSizes.field_code ";
			return new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
