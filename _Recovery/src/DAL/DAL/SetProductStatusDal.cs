using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SetProductStatusDal
{
	[DebuggerNonUserCode]
	public SetProductStatusDal()
	{
	}

	/// <summary>
	/// </summary>
	/// <param name="objSetProductStatus"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(SetProductStatus objSetProductStatus)
	{
		SqlConnection selectConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			string[] array = objSetProductStatus.ProductList.Split(',');
			foreach (string text in array)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					string selectCommandText = "SELECT     SUM(tblShopProductInventory.quantity) AS Qty, SUM(tblShopProductInventory.closing_inv) AS CQty FROM         tblShopProductInventory INNER JOIN  tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tbldefshops ON tblShopProductInventory.Shop_ID = tbldefshops.Shop_ID  Where (tblProductItem.Product_ID =" + text + ") And (tbldefshops.closing_date IS NULL OR tbldefshops.closing_date = '')  GROUP BY tblProductItem.Product_ID ";
					DataTable dataTable = new DataTable();
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
					sqlDataAdapter = new SqlDataAdapter(selectCommandText, selectConnection);
					sqlDataAdapter.Fill(dataTable);
					if (dataTable.Rows.Count > 0 && Conversion.Val(dataTable.Rows[0][0].ToString()) != 0.0)
					{
						return false;
					}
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

	public bool IsValidateForDelete(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <param name="objChangeProductNo"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Add(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	public bool Update(SetProductStatus objSetProductStatus)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string[] array = objSetProductStatus.ProductList.Split(',');
			foreach (string text in array)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					string text2 = "update tblDefProducts set status= " + Conversions.ToString(objSetProductStatus.Status) + " where product_id = " + text;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text2, null, ref RecrodAffected));
					objSetProductStatus.ActivityLog.SQLType = "UPDATE";
					objSetProductStatus.ActivityLog.TableName = "TblDefProducts";
					objSetProductStatus.ActivityLog.SQL = text2;
					UtilityDAL.BuildSQLLog(objSetProductStatus.ActivityLog, sqlTransaction);
					objSetProductStatus.ActivityLog.FormAction = "Update";
					objSetProductStatus.ActivityLog.RefType = "Product Id";
					objSetProductStatus.ActivityLog.LogRef = text;
					UtilityDAL.BuildActivityLog(objSetProductStatus.ActivityLog, sqlTransaction);
				}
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

	public DataTable GetAll(string Viewoption, string strCondition = "")
	{
		string text = "";
		List<string> arrProductIDs = new List<string>();
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				string selectCommandText = " SELECT Distinct tblDefProducts.product_id as [Product Id], '' as [Sr No], tblDefProducts.Product_number as [Product Code], tblDefProducts.item_name as [Product Name],  CASE tblDefProducts.status WHEN '0' THEN 'Deactive' ELSE 'Active' END as [Status], convert (bit, 0) as [Active/Deactive]   FROM tblDefLineItems INNER JOIN tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id  INNER JOIN  dbo.tblProductItem ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id " + strCondition;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				DataTable dtProducts = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
				sqlDataAdapter.Fill(dtProducts);
				UniqueConstraint constraint = new UniqueConstraint("UK", dtProducts.Columns[0], isPrimaryKey: true);
				if (dtProducts.Constraints.Count == 0)
				{
					dtProducts.Constraints.Add(constraint);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Viewoption, "Active", TextCompare: true) == 0)
				{
					int num = dtProducts.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						selectCommandText = "";
						selectCommandText = " select sum(qty) from ( ";
						selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(selectCommandText + "SELECT SUM(tblShopProductInventory.quantity) AS Qty", " FROM  tblShopProductInventory INNER JOIN  tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tbldefshops ON tblShopProductInventory.Shop_ID = tbldefshops.Shop_ID "), " where (tblProductItem.Product_ID = "), dtProducts.Rows[num2][0]), ") AND (tbldefshops.closing_date IS NULL OR tbldefshops.closing_date = '' )"), " GROUP BY tblProductItem.Product_ID "));
						selectCommandText += " union all ";
						selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(selectCommandText + " SELECT        isnull(SUM(tblStrItems.str_quantity),0) AS Qty FROM tblStrs INNER JOIN ", " tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN "), " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id "), " WHERE        (tblStrs.str_status <> 'Close') AND (tblStrs.dispatch_status IN ('Awaited', 'Dispatched')) AND (tblStrs.receive_status <> 'Received') "), " and tbldefproducts.product_id = "), dtProducts.Rows[num2][0]), ") a"));
						DataTable dataTable2 = new DataTable();
						sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
						sqlDataAdapter.Fill(dataTable2);
						if (dataTable2.Rows.Count > 0 && Conversion.Val(dataTable2.Rows[0][0].ToString()) != 0.0)
						{
							arrProductIDs.Add(Conversions.ToString(dtProducts.Rows[num2][0]));
						}
						num2++;
					}
					RemoveProduct(ref arrProductIDs, ref dtProducts);
				}
				return dtProducts;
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

	public void RemoveProduct(ref List<string> arrProductIDs, ref DataTable dtProducts)
	{
		checked
		{
			try
			{
				if (arrProductIDs.Count <= 0)
				{
					return;
				}
				int num = arrProductIDs.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if ((dtProducts.Rows.Count > 0) & (arrProductIDs.Count > 0))
					{
						DataRow dataRow = dtProducts.Rows.Find(arrProductIDs[num2]);
						if (dataRow != null)
						{
							dtProducts.Rows.Remove(dataRow);
							arrProductIDs.RemoveAt(num2);
							if (arrProductIDs.Count > 0)
							{
								RemoveProduct(ref arrProductIDs, ref dtProducts);
							}
						}
					}
					num2++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}
}
