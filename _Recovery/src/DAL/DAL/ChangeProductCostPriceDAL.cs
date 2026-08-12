using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ChangeProductCostPriceDAL
{
	[DebuggerNonUserCode]
	public ChangeProductCostPriceDAL()
	{
	}

	public bool IsValidateForSave(Area objArea)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <param name="objArea"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(Area objArea)
	{
		bool result = default(bool);
		return result;
	}

	public bool Add(Area objArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			objArea.CityAreaID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objArea.ActivityLog.SQLType = "INSERT";
			objArea.ActivityLog.TableName = "TblDefCities";
			objArea.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objArea.ActivityLog, sqlTransaction);
			objArea.ActivityLog.FormAction = "Save";
			UtilityDAL.BuildActivityLog(objArea.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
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

	public bool Update(List<ProductItem> lstProductItems)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				Application.DoEvents();
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmChangeProductCostPrice", lstProductItems.Count, "Updating Cost Price");
				Application.DoEvents();
				frmProgressBar_Dynamic2.Show();
				foreach (ProductItem lstProductItem in lstProductItems)
				{
					string text = "UPDATE tblProductItem SET Avg_Cost_Price = " + Conversions.ToString(lstProductItem.AvgCostPrice) + " WHERE Product_Item_ID = " + Conversions.ToString(lstProductItem.ProductItemID);
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
					lstProductItem.ActivityLog.SQLType = "UPDATE";
					lstProductItem.ActivityLog.TableName = "tblProductItem";
					lstProductItem.ActivityLog.SQL = text;
					lstProductItem.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(lstProductItem.ActivityLog, sqlTransaction);
					lstProductItem.ActivityLog.FormAction = "Update";
					lstProductItem.ActivityLog.LogRef = lstProductItem.ProductItemID + "," + lstProductItem.ProductCode.ToString();
					lstProductItem.ActivityLog.RefType = "Product Item ID, Product Code";
					UtilityDAL.BuildActivityLog(lstProductItem.ActivityLog, sqlTransaction);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
				}
				DataTable dataTable = Make_DataTable_FromList(lstProductItems);
				foreach (DataRow row in dataTable.Rows)
				{
					new GRNDAL().AutoUpdate_AssemblyCost(Conversions.ToInteger(row["Product_Item_ID"]), sqlTransaction);
				}
				sqlTransaction.Commit();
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
				frmProgressBar_Dynamic2.Close();
			}
		}
	}

	private DataTable Make_DataTable_FromList(List<ProductItem> lst)
	{
		DataTable dataTable = new DataTable();
		DataColumn column = new DataColumn("Product_Item_ID", typeof(int));
		dataTable.Columns.Add(column);
		foreach (ProductItem item in lst)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = item.ProductItemID;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	/// <summary>
	/// </summary>
	/// <param name="objArea"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Deleted(Area objArea)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "" + Conversions.ToString(objArea.CityAreaID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objArea.ActivityLog.SQLType = "DELETE";
			objArea.ActivityLog.TableName = "TblDefCityAreas";
			objArea.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objArea.ActivityLog, sqlTransaction);
			objArea.ActivityLog.FormAction = "Delete";
			UtilityDAL.BuildActivityLog(objArea.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString());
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

	public DataTable GenerateReport(string strSelectedLineItemIds, string strSelectedProductIds)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSelectedProductIds, "", TextCompare: true) == 0) ? ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     tblProductItem.Product_Item_ID,  CASE WHEN isnull(tblDefLineItems.IsAssortmentEnabled,0)=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  ELSE tblDefProducts.Product_number END  AS Product,  tblDefProducts.item_name AS Name, tblDefSizes.field_name AS Sizes, tblDefCombinitions.field_name AS Color, Isnull(tblDefProductPrice.product_price,0) as RPrice,ISNULL(tblProductItem.Avg_Cost_Price,  0) AS CPrice FROM tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id=tblDefProducts.line_item_id  WHERE     (tblDefProducts.Cost_Type = 1 OR tblDefProducts.Cost_Type IS NULL) ", Interaction.IIf(strSelectedProductIds.Length > 0, " " + strSelectedLineItemIds, "")), " AND (tblDefProducts.status = 1) "), " And (dbo.tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_code, tblDefCombinitions.sort_order, Color DESC")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     tblProductItem.Product_Item_ID, tblDefProducts.Product_code AS Product, tblDefProducts.item_name AS Name, tblDefSizes.field_name AS Sizes,  tblDefCombinitions.field_name AS Color,isnull(tblDefProductPrice.product_price,0) as RPrice, ISNULL(tblProductItem.Avg_Cost_Price, 0) AS CPrice  FROM tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  WHERE (tblDefProducts.Cost_Type = 1 OR tblDefProducts.Cost_Type IS NULL) ", Interaction.IIf(strSelectedProductIds.Length > 0, " " + strSelectedLineItemIds, "")), " AND (tblDefProducts.status = 1) "), " And (dbo.tblDefProductPrice.end_date IS  NULL) "), " ORDER BY Product, tblDefCombinitions.sort_order, Color DESC"))) : ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     tblProductItem.Product_Item_ID,  CASE WHEN isnull(tblDefLineItems.IsAssortmentEnabled,0)=1 then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  ELSE tblDefProducts.Product_number END  AS Product,  tblDefProducts.item_name AS Name, tblDefSizes.field_name AS Sizes, tblDefCombinitions.field_name AS Color,isnull(tblDefProductPrice.product_price,0) as RPrice, ISNULL(tblProductItem.Avg_Cost_Price,  0) AS CPrice FROM         tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id=tblDefProducts.line_item_id  WHERE     (tblDefProducts.Cost_Type = 1 OR tblDefProducts.Cost_Type IS NULL) AND (tblDefProducts.status = 1) ", Interaction.IIf(strSelectedProductIds.Length > 0, " " + strSelectedLineItemIds, "")), ""), " And (dbo.tblDefProductPrice.end_date IS  NULL) "), " ORDER BY tblDefProducts.Product_code, tblDefCombinitions.sort_order, Color DESC")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT tblProductItem.Product_Item_ID, tblDefProducts.Product_code AS Product, tblDefProducts.item_name AS Name, tblDefSizes.field_name AS Sizes,  tblDefCombinitions.field_name AS Color,Isnull(tblDefProductPrice.product_price,0) as RPrice, ISNULL(tblProductItem.Avg_Cost_Price, 0) AS CPrice FROM         tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  WHERE     (tblDefProducts.Cost_Type = 1 OR tblDefProducts.Cost_Type IS NULL) AND (tblDefProducts.status = 1) ", Interaction.IIf(strSelectedProductIds.Length > 0, " " + strSelectedLineItemIds, "")), ""), " And (dbo.tblDefProductPrice.end_date IS  NULL) "), " ORDER BY Product, tblDefCombinitions.sort_order, Color DESC"))));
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

	public DataTable GenerateReportForVendorCost(string strSelectedLineItemIds, string strSelectedProductIds)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strSelectedProductIds, "", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     tblProductItem.Product_Item_ID,  CASE WHEN isnull(tblDefLineItems.IsAssortmentEnabled,0)=1 then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  ELSE tblDefProducts.Product_number END  AS Product,  tblDefProducts.item_name AS Name, tblDefSizes.field_name AS Sizes, tblDefCombinitions.field_name AS Color,isnull(tblDefProductPrice.product_price,0) as RPrice, ISNULL(tblProductItem.Avg_Cost_Price,  0) AS CPrice ,isnull(tblVendorCost.VendorCost,0) As VendorCost, isnull(tblVendorCost.DiscountPercentage,0) As DiscountPercentage, isnull(tblVendorCost.Discount,0) As Discount,isnull(tblVendorCost.PurchasQty,0) As PurchasQty,isnull(tblVendorCost.FOC,0) As FOC, 0.0 As NetCost,case when isnull(tblVendorCost.ProductItemId,0) = 0 then 0 else 1 End as IsExists  FROM         tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id=tblDefProducts.line_item_id  left outer join tblVendorCost on tblProductItem.Product_Item_ID = tblVendorCost.ProductItemId  WHERE     (tblDefProducts.Cost_Type = 1 OR tblDefProducts.Cost_Type IS NULL) AND (tblDefProducts.status = 1) ", Interaction.IIf(strSelectedProductIds.Length > 0, " " + strSelectedLineItemIds, "")), ""), " And (dbo.tblDefProductPrice.end_date IS  NULL) "), " ORDER BY tblDefProducts.Product_code, tblDefCombinitions.sort_order, Color DESC")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     tblProductItem.Product_Item_ID,  CASE WHEN isnull(tblDefLineItems.IsAssortmentEnabled,0)=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  ELSE tblDefProducts.Product_number END  AS Product,  tblDefProducts.item_name AS Name, tblDefSizes.field_name AS Sizes, tblDefCombinitions.field_name AS Color, Isnull(tblDefProductPrice.product_price,0) as RPrice,ISNULL(tblProductItem.Avg_Cost_Price,  0) AS CPrice ,isnull(tblVendorCost.VendorCost,0) As VendorCost, isnull(tblVendorCost.DiscountPercentage,0) As DiscountPercentage, isnull(tblVendorCost.Discount,0) As Discount,isnull(tblVendorCost.PurchasQty,0) As PurchasQty,isnull(tblVendorCost.FOC,0) As FOC, 0.0 As NetCost,case when isnull(tblVendorCost.ProductItemId,0) = 0 then 0 else 1 End as IsExists  FROM tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id=tblDefProducts.line_item_id  left outer join tblVendorCost on tblProductItem.Product_Item_ID = tblVendorCost.ProductItemId  WHERE     (tblDefProducts.Cost_Type = 1 OR tblDefProducts.Cost_Type IS NULL) ", Interaction.IIf(strSelectedProductIds.Length > 0, " " + strSelectedLineItemIds, "")), " AND (tblDefProducts.status = 1) "), " And (dbo.tblDefProductPrice.end_date IS NULL) "), " ORDER BY tblDefProducts.Product_code, tblDefCombinitions.sort_order, Color DESC")));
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

	public bool SaveVendorCost(DataTable dt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		ActivityLog activityLog = new ActivityLog();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (DataRow row in dt.Rows)
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row["IsExists"], 0, TextCompare: true))
				{
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["VendorCost"], 0, TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DiscountPercentage"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DiscountPercentage"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Discount"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["PurchasQty"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["FOC"], 0, TextCompare: true)))))
					{
						string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tblVendorCost(ProductItemId,VendorCost,DiscountPercentage,Discount,PurchasQty,FOC) values(", row["Product_Item_ID"]), ","), row["VendorCost"]), ","), row["DiscountPercentage"]), ", "), row["Discount"]), ","), row["PurchasQty"]), ","), row["FOC"]), ") "));
						string commandText = text;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						activityLog.SQLType = "Save";
						activityLog.TableName = "tblVendorCost";
						activityLog.SQL = text;
						activityLog.ShopID = 0;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					}
				}
				else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["VendorCost"], 0, TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DiscountPercentage"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["DiscountPercentage"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["Discount"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["PurchasQty"], 0, TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row["FOC"], 0, TextCompare: true))))
				{
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Delete from tblVendorCost where ProductItemId = ", row["Product_Item_ID"]), ""));
					string commandText2 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					activityLog.SQLType = "Delete";
					activityLog.TableName = "tblVendorCost";
					activityLog.SQL = text;
					activityLog.ShopID = 0;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
				else
				{
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblVendorCost set VendorCost = ", row["VendorCost"]), ", DiscountPercentage = "), row["DiscountPercentage"]), ", Discount = "), row["Discount"]), " , PurchasQty = "), row["PurchasQty"]), ", FOC = "), row["FOC"]), " where ProductItemId = "), row["Product_Item_ID"]), " "));
					string commandText3 = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					activityLog.SQLType = "update";
					activityLog.TableName = "tblVendorCost";
					activityLog.SQL = text;
					activityLog.ShopID = 0;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
			}
			activityLog.FormAction = "Save";
			activityLog.RefType = "Product Item Id";
			UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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
		finally
		{
			sqlConnection.Close();
		}
	}

	public DataTable GetLineItems()
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "SELECT Line_Item_ID, '(' + product_code + ')   ' + Field_Name as Field_Name  FROM tblDefLineItems ORDER BY Sort_Order, Field_Name";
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

	public DataTable GetProducts(string strLineItemIds)
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "SELECT DISTINCT tblDefProducts.product_id ,  '(' + tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name AS Product_number  FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id WHERE (tblDefProducts.status=1 AND tblDefLineItems.line_item_id IN (" + strLineItemIds + "))  AND   (Cost_Type = 1) AND  (tblDefProducts.Status =1)   ORDER BY '(' + tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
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

	public DataRow GetLatestGRNCost(int productItemID)
	{
		try
		{
			string empty = string.Empty;
			empty = "SELECT     product_item_id, Cost AS Rate  FROM          (SELECT     max(CONVERT(datetime, LEFT(dbo.tblSupplierInvoice.invoice_date, 11))) GRNDate,   dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.product_unit_price, 0) * case when isnull(purchase_factor,0) = 0 then 1 else purchase_factor end  AS Cost  FROM          dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No INNER JOIN  ((SELECT     max(dbo.tblSupplierInvoice.invoice_id) InvID, dbo.tblProductionInventory.Product_Item_ID  FROM         dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND   dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No  WHERE(Convert(DateTime, Left(dbo.tblSupplierInvoice.invoice_date, 11)) <= getdate() and tblproductioninventory.batch_type='Purchase' And tblproductioninventory.Product_item_id=" + Conversions.ToString(productItemID) + " )  GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv ON  LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID And  latestinv.InvID = dbo.tblSupplierInvoice.invoice_id  WHERE(Convert(DateTime, Left(dbo.tblSupplierInvoice.invoice_date, 11)) <= getdate() and tblproductioninventory.batch_type='Purchase' And tblproductioninventory.Product_item_id=" + Conversions.ToString(productItemID) + " )  GROUP BY dbo.tblSupplierInvoice.invoice_id, dbo.tblProductionInventory.Product_Item_ID, dbo.tblProductionInventory.product_unit_price, purchase_factor) CostQuery";
			return new DALReports().ReturnDataRow(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	protected virtual void Finalize()
	{
	}
}
