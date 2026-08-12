using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class BlockProductsDAL
{
	[DebuggerNonUserCode]
	public BlockProductsDAL()
	{
	}

	/// <summary>
	/// </summary>
	/// <param name="objSetProductStatus"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForSave(SetProductStatus objSetProductStatus)
	{
		bool result = default(bool);
		return result;
	}

	public bool IsValidateForDelete(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	public bool Add(BlockProducts objBlockProducts)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string empty = string.Empty;
				string text = "0";
				if (objBlockProducts.IsBlocked)
				{
					empty = "SELECT  Product_Item_ID  FROM tblProductItem WHERE (Product_ID IN (" + objBlockProducts.strProducts + "))";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) == 0)
					{
						empty = empty + " AND (Size_ID IN (" + objBlockProducts.strSizes + ")) AND (Combinition_id IN (" + objBlockProducts.strCombinations + "))  ";
					}
					DataTable dataTable = new DALReports().GetDataTable(empty, sqlTransaction);
					foreach (Shop shop in objBlockProducts.Shops)
					{
						int num = dataTable.Rows.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert Into tblProductsBlocked (Shop_ID, Product_Item_ID) VALUES (" + Conversions.ToString(shop.ShopID), ", "), dataTable.Rows[num2]["Product_Item_ID"]), ")"));
							try
							{
								string commandText = empty;
								long RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
							}
							catch (SqlException ex)
							{
								ProjectData.SetProjectError(ex);
								SqlException ex2 = ex;
								if (ex2.Number == 2627)
								{
									ProjectData.ClearProjectError();
									goto IL_01d7;
								}
								throw ex2;
							}
							objBlockProducts.ActivityLog.SQLType = "INSERT";
							objBlockProducts.ActivityLog.TableName = "tblProductsBlocked";
							objBlockProducts.ActivityLog.SQL = empty;
							UtilityDAL.BuildSQLLog(objBlockProducts.ActivityLog, sqlTransaction);
							goto IL_01d7;
							IL_01d7:
							num2++;
						}
					}
					objBlockProducts.ActivityLog.FormAction = "Save";
					UtilityDAL.BuildActivityLog(objBlockProducts.ActivityLog, sqlTransaction);
				}
				else
				{
					empty = "Delete from tblProductsBlocked  WHERE Product_Item_ID IN (Select Product_Item_ID from tblproductitem where  product_id in ( " + objBlockProducts.strProducts + ") ";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) == 0)
					{
						empty = empty + " AND (Size_ID IN (" + objBlockProducts.strSizes + ")) AND (Combinition_id IN (" + objBlockProducts.strCombinations + "))  ";
					}
					empty = empty + ") AND Shop_ID IN (" + objBlockProducts.CommasSeparatedShops + ") ";
					string commandText2 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					objBlockProducts.ActivityLog.SQLType = "DELETE";
					objBlockProducts.ActivityLog.TableName = "tblProductsBlocked";
					objBlockProducts.ActivityLog.SQL = empty;
					UtilityDAL.BuildSQLLog(objBlockProducts.ActivityLog, sqlTransaction);
					objBlockProducts.ActivityLog.FormAction = "Delete";
					UtilityDAL.BuildActivityLog(objBlockProducts.ActivityLog, sqlTransaction);
				}
				sqlTransaction.Commit();
				return true;
			}
			catch (SqlException ex3)
			{
				ProjectData.SetProjectError(ex3);
				SqlException ex4 = ex3;
				sqlTransaction.Rollback();
				throw ex4;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				sqlTransaction.Rollback();
				throw ex6;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="objSetProductStatus"></param>
	/// <returns></returns>
	/// <remarks></remarks>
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
				}
			}
			objSetProductStatus.ActivityLog.FormAction = "Update";
			UtilityDAL.BuildActivityLog(objSetProductStatus.ActivityLog, sqlTransaction);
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
			string selectCommandText = " SELECT tblDefProducts.product_id as [Product Id], '' as [Sr No], tblDefProducts.Product_number as [Product Code], tblDefProducts.item_name as [Product Name],  CASE tblDefProducts.status WHEN '0' THEN 'In-Active' ELSE 'Active' END as [Status], convert (bit, 0) as [Active DeActive]   FROM tblDefLineItems INNER JOIN tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id " + strCondition;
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
