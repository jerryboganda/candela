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
public class HoldProductDAL
{
	[DebuggerNonUserCode]
	public HoldProductDAL()
	{
	}

	public int Save(HoldProductModel objHoldProduct, SqlTransaction trans = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "INSERT INTO [dbo].[tblProductHold] ([CustomerName],[CustomerIdentity],[ReportType],[Shop_id],[Comments],[HoldDate],[EnteredDate],[EnteredBy])  VALUES ( '" + objHoldProduct.CustomerName.Trim().Replace("'", "''") + "', '" + objHoldProduct.CustomerIdentity + "' , '" + Conversions.ToString(objHoldProduct.ReportType) + "',  " + Conversions.ToString(objHoldProduct.shop_id) + ",  '" + objHoldProduct.Comments.Trim().Replace("'", "''") + "', '" + Strings.Format(objHoldProduct.HoldDate, "yyyy/MM/dd hh:mm:ss tt") + "',getdate()," + Conversions.ToString(objHoldProduct.EnteredBy) + " )  Select Ident_Current('tblProductHold')";
			objHoldProduct.HoldId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			commandText = "";
			commandText = "INSERT INTO [dbo].[tblProductHold] ([iden_id],[CustomerName],[CustomerIdentity],[ReportType],[Shop_id],[Comments],[HoldDate],[EnteredDate],[EnteredBy])  VALUES ( " + Conversions.ToString(objHoldProduct.HoldId) + ", '" + objHoldProduct.CustomerName + "', '" + objHoldProduct.CustomerIdentity + "' , '" + Conversions.ToString(objHoldProduct.ReportType) + "',  " + Conversions.ToString(objHoldProduct.shop_id) + ",  '" + objHoldProduct.Comments + "', '" + Strings.Format(objHoldProduct.HoldDate, "yyyy/MM/dd hh:mm:ss tt") + "',getdate()," + Conversions.ToString(objHoldProduct.EnteredBy) + " ) ";
			objHoldProduct.ActivityLog.SQLType = "INSERT";
			objHoldProduct.ActivityLog.TableName = "tblProductHold";
			objHoldProduct.ActivityLog.SQL = commandText;
			objHoldProduct.ActivityLog.ShopID = objHoldProduct.shop_id;
			UtilityDAL.BuildSQLLog(objHoldProduct.ActivityLog, trans);
			objHoldProduct.ActivityLog.FormAction = "Save";
			objHoldProduct.ActivityLog.LogRef = Conversions.ToString(objHoldProduct.HoldId);
			objHoldProduct.ActivityLog.RefType = "Hold Detail id";
			UtilityDAL.BuildActivityLog(objHoldProduct.ActivityLog, trans);
			commandText = "";
			foreach (HoldProductDetailModel item in objHoldProduct.lstHoldDetail)
			{
				commandText = "INSERT INTO tblProductHoldDetail ([Hold_id],[ProductItemId],[Qty])  VALUES ( " + Conversions.ToString(objHoldProduct.HoldId) + ", " + Conversions.ToString(item.Product_Item_ID) + " , " + Conversions.ToString(item.Qty) + " )  Select Ident_Current('tblProductHoldDetail')";
				item.HoldDetailId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblProductHoldDetail ([iden_id],[Hold_id],[ProductItemId],[Qty])  VALUES ( " + Conversions.ToString(item.HoldDetailId) + ", " + Conversions.ToString(objHoldProduct.HoldId) + ", " + Conversions.ToString(item.Product_Item_ID) + " , " + Conversions.ToString(item.Qty) + " ) ";
				objHoldProduct.ActivityLog.SQLType = "INSERT";
				objHoldProduct.ActivityLog.TableName = "tblProductHoldDetail";
				objHoldProduct.ActivityLog.SQL = commandText;
				objHoldProduct.ActivityLog.ShopID = objHoldProduct.shop_id;
				UtilityDAL.BuildSQLLog(objHoldProduct.ActivityLog, trans);
				objHoldProduct.ActivityLog.FormAction = "Save";
				objHoldProduct.ActivityLog.LogRef = Conversions.ToString(item.HoldDetailId);
				objHoldProduct.ActivityLog.RefType = "Hold Detail id";
				UtilityDAL.BuildActivityLog(objHoldProduct.ActivityLog, trans);
			}
			return objHoldProduct.HoldId;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
		}
	}

	public bool Deleted(int HoldId, int ShopId, SqlTransaction trans = null)
	{
		try
		{
			string text = "delete from tblProductHold   WHERE Iden_id = " + Conversions.ToString(HoldId);
			HoldProductModel holdProductModel = new HoldProductModel();
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			holdProductModel.ActivityLog.SQLType = "Delete";
			holdProductModel.ActivityLog.TableName = "tblProductHold";
			holdProductModel.ActivityLog.SQL = text;
			holdProductModel.ActivityLog.ShopID = ShopId;
			UtilityDAL.BuildSQLLog(holdProductModel.ActivityLog, trans);
			holdProductModel.ActivityLog.FormAction = "Delete";
			holdProductModel.ActivityLog.LogRef = Conversions.ToString(holdProductModel.HoldId);
			holdProductModel.ActivityLog.RefType = "Hold Detail id";
			UtilityDAL.BuildActivityLog(holdProductModel.ActivityLog, trans);
			text = "";
			text = "delete from tblProductHolddetail   WHERE Hold_id = " + Conversions.ToString(HoldId);
			holdProductModel.ActivityLog.SQLType = "Delete";
			holdProductModel.ActivityLog.TableName = "tblProductHolddetail";
			holdProductModel.ActivityLog.SQL = text;
			holdProductModel.ActivityLog.ShopID = ShopId;
			UtilityDAL.BuildSQLLog(holdProductModel.ActivityLog, trans);
			holdProductModel.ActivityLog.FormAction = "Delete";
			holdProductModel.ActivityLog.LogRef = Conversions.ToString(holdProductModel.HoldId);
			holdProductModel.ActivityLog.RefType = "Hold Detail id";
			UtilityDAL.BuildActivityLog(holdProductModel.ActivityLog, trans);
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.Number == 547)
			{
				trans.Rollback();
				throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
			}
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
		}
	}

	public DataTable GetDetail(string SKU, int product_item_id, string product_id, string size_code, string color_code, DateTime dtDate, int shop_id, bool isPackQty, decimal Qty = 1m)
	{
		try
		{
			string selectCommandText = "SELECT tblProductItem.product_item_id, tblDefProducts.product_id, '" + SKU + "' as Product_code,tblDefProducts.Product_number,   tblDefProducts.item_name AS Product_name, Convert(Numeric(9, " + Conversions.ToString(global::Utility.Utility.gintAmountRound) + "),1) as Qty, 'Delete' AS [Delete]  FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id   WHERE      tblProductItem.product_item_id = '" + Conversions.ToString(product_item_id) + "' ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable RetrieveRecord(int HoldId)
	{
		try
		{
			string selectCommandText = "SELECT tblProductItem.product_item_id, tblDefProducts.product_id, CASE  WHEN tbldeflineitems.isassortmentenabled = 1 THEN   dbo.tbldefproducts.product_number + '-'+ tbldefsizes.field_code + '-'+ tbldefcombinitions.field_code ELSE dbo.tbldefproducts.product_number END as Product_code,tblDefProducts.Product_number,  tblDefProducts.item_name AS Product_name, tblProductHolddetail.Qty as Qty, 'Delete' AS [Delete]  FROM tblDefProducts INNER JOIN tbldeflineitems ON tbldeflineitems.line_item_id = tblDefProducts.line_item_id  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID   INNER JOIN tbldefsizes ON tblProductItem.size_id = tbldefsizes.size_id  LEFT OUTER JOIN tbldefcombinitions ON tblProductItem.combinition_id = tbldefcombinitions.combinition_id  INNER JOIN tblProductHolddetail on tblProductItem.Product_Item_ID =  tblProductHolddetail.ProductItemId   WHERE      tblProductHolddetail.Hold_id = '" + Conversions.ToString(HoldId) + "' ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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
			string selectCommandText = " select iden_id,CustomerName [Customer Name],CustomerIdentity [Phone #], case when  ReportType = 1 then 'Reserve' else 'Release' end as Status, shop_id , comments, HoldDate [Held Date]  from tblProductHold  " + strCondition + "  Order By iden_id desc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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
