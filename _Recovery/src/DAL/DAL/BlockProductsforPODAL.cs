using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class BlockProductsforPODAL
{
	[DebuggerNonUserCode]
	public BlockProductsforPODAL()
	{
	}

	public DataTable GetProductList(string strWhere)
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblProductItem.Product_Item_ID [Product Item ID], dbo.tblProductItem.Product_ID as [Product ID],dbo.tblDefLineItems.field_code AS [Line Item], dbo.tblDefProducts.Product_number as [Product Number],dbo.tblDefProducts.Item_Name as [Product Name],   dbo.tblDefSizes.field_name AS [Size], tblDefCombinitions.field_name AS [Combinition] , getDate() as [Blocked Time],Convert(bit,1) as [Block Product] FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id  INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID  INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id  INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id   WHERE " + strWhere + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ProductList");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetProductListForSale(string strWhere, string Condition = "")
	{
		try
		{
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "frmBlockMenuItemsforSale", TextCompare: true) != 0) ? ("SELECT     '' as Shop,0 as ShopID,dbo.tblProductItem.Product_Item_ID [Product Item ID], dbo.tblProductItem.Product_ID as [Product ID],dbo.tblDefLineItems.field_code AS [Line Item], dbo.tblDefProducts.Product_number as [Product Number],dbo.tblDefProducts.Item_Name as [Product Name],   dbo.tblDefSizes.field_name AS [Size], tblDefCombinitions.field_name AS [Combinition] , getDate() as [Blocked Time],Convert(bit,1) as [Block Product] FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id  INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID  INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id  INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id   WHERE " + strWhere + " ") : ("SELECT tblProductItem.product_item_id, product_code, item_name,  CONVERT(BIT, CASE WHEN ExcludedItems.product_item_id IS NULL THEN 0  ELSE 1 END) AS [Block Product] FROM tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.product_id  LEFT JOIN ( SELECT tblProductItem.product_item_id FROM tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.product_id  INNER JOIN tblBlockPrdctsForSale ON tblProductItem.product_item_id = tblBlockPrdctsForSale.Product_Item_Id WHERE tblBlockPrdctsForSale.shopid = " + strWhere + ") AS ExcludedItems ON tblProductItem.product_item_id = ExcludedItems.product_item_id  UNION SELECT tblProductItem.product_item_id, product_code, item_name, CONVERT(BIT, 1) AS [Block Product]  FROM tblDefProducts  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.product_id INNER JOIN tblBlockPrdctsForSale ON tblProductItem.product_item_id = tblBlockPrdctsForSale.Product_Item_Id  WHERE tblBlockPrdctsForSale.shopid = " + strWhere + " ORDER BY product_item_id"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ProductList");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(ref BlockProductsforPO objModel, string Condition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DALReports dALReports = new DALReports();
		bool flag = false;
		try
		{
			DataTable dataTable;
			try
			{
				string strSql = "select product_item_Id from tblProductsBlockedforPO";
				dataTable = dALReports.GetDataTable(strSql);
				UniqueConstraint constraint = new UniqueConstraint("PID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			DataRow dataRow = default(DataRow);
			foreach (ListOfProducts listOfProduct in objModel.ListOfProducts)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Save", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(listOfProduct.BlockedState.ToString().ToUpper(), "TRUE", TextCompare: true) == 0) ? true : false)
				{
					try
					{
						if (dataTable != null)
						{
							dataRow = dataTable.Rows.Find(listOfProduct.ProductItemID);
							if (dataRow != null)
							{
								objModel.IsBlocked = true;
							}
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						throw ex4;
					}
					if (dataRow == null)
					{
						string strSql = "INSERT INTO tblProductsBlockedforPO (Product_Item_Id,Blocked_Time,User_id) VALUES(" + Conversions.ToString(listOfProduct.ProductItemID) + ", '" + listOfProduct.BlockedTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(listOfProduct.UserID) + ") ";
						string commandText = strSql;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						listOfProduct.ActivitiyLog.SQL = strSql;
						listOfProduct.ActivitiyLog.SQLType = "INSERT";
						listOfProduct.ActivitiyLog.ShopID = -1;
						listOfProduct.ActivitiyLog.TableName = "tblProductsBlockedforPO";
						UtilityDAL.BuildSQLLog(listOfProduct.ActivitiyLog, sqlTransaction);
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(listOfProduct.BlockedState.ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					string strSql = "DELETE FROM tblProductsBlockedforPO WHERE Product_Item_Id = " + Conversions.ToString(listOfProduct.ProductItemID) + " ";
					string commandText2 = strSql;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					listOfProduct.ActivitiyLog.SQL = strSql;
					listOfProduct.ActivitiyLog.SQLType = "INSERT";
					listOfProduct.ActivitiyLog.ShopID = -1;
					listOfProduct.ActivitiyLog.TableName = "tblProductsBlockedforPO";
					UtilityDAL.BuildSQLLog(listOfProduct.ActivitiyLog, sqlTransaction);
				}
			}
			objModel.ActivityLog.FormAction = "INSERT";
			objModel.ActivityLog.LogRef = "";
			objModel.ActivityLog.RefType = "Block_Product_id";
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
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

	public DataTable GetAll()
	{
		try
		{
			string selectCommandText = " SELECT     dbo.tblProductItem.Product_Item_ID [Product Item ID], dbo.tblProductItem.Product_ID as [Product ID],dbo.tblDefLineItems.field_code AS [Line Item], dbo.tblDefProducts.Product_number as [Product Number],dbo.tblDefProducts.Item_Name as [Product Name],   dbo.tblDefSizes.field_name AS [Size], tblDefCombinitions.field_name AS [Combinition] ,tblProductsBlockedforPO.Blocked_Time as [Blocked Time],Convert(bit,0) as [Block Product]  FROM         dbo.tblDefLineItems   INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id   INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   INNER JOIN tblProductsBlockedforPO ON tblProductItem.Product_item_id = tblProductsBlockedforPO.product_item_id  INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id   INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id   INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  AND tblDefProductPrice.end_Date is NULL";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GetAllBlockedProducts");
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

	public bool IsBlocked(DataTable dt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		DALReports dALReports = new DALReports();
		string empty = string.Empty;
		try
		{
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select * from tblProductsBlockedforPO where product_item_id=", dt.Rows[0][0]), ""));
			DataRow dataRow = dALReports.ReturnDataRow(empty);
			if ((dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dt.Rows[0]["Block Product"], true, TextCompare: true)) ? true : false)
			{
				return true;
			}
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

	public bool AddBlockedPrdctsForSale(ref BlockProductsforPO objModel, string Condition = "", string ShopIds = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DALReports dALReports = new DALReports();
		bool flag = false;
		try
		{
			DataTable dataTable;
			try
			{
				string strSql = "select product_item_Id,shopID from tblBlockPrdctsForSale where shopID in (" + ShopIds + ")";
				dataTable = dALReports.GetDataTable(strSql);
				UniqueConstraint constraint = new UniqueConstraint("PID", new DataColumn[2]
				{
					dataTable.Columns["Product_Item_ID"],
					dataTable.Columns["shopID"]
				}, isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			string[] array = ShopIds.Split(',');
			string[] array2 = array;
			DataRow dataRow = default(DataRow);
			for (int i = 0; i < array2.Length; i = checked(i + 1))
			{
				int num = Conversions.ToInteger(array2[i]);
				foreach (ListOfProducts listOfProduct in objModel.ListOfProducts)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Save", TextCompare: true) != 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(listOfProduct.BlockedState.ToString().ToUpper(), "TRUE", TextCompare: true) != 0 || 1 == 0)
					{
						continue;
					}
					try
					{
						if (dataTable != null)
						{
							dataRow = dataTable.Rows.Find(new object[2] { listOfProduct.ProductItemID, num });
							if (dataRow != null)
							{
								objModel.IsBlocked = true;
							}
						}
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						throw ex4;
					}
					if (dataRow == null)
					{
						string strSql = "INSERT INTO tblBlockPrdctsForSale (Product_Item_Id,Blocked_Time,User_id,shopID) VALUES(" + Conversions.ToString(listOfProduct.ProductItemID) + ", '" + listOfProduct.BlockedTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(listOfProduct.UserID) + "," + Conversions.ToString(num) + ") select ident_current('tblBlockPrdctsForSale')";
						int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null));
						strSql = "INSERT INTO tblBlockPrdctsForSale (Block_product_id,Product_Item_Id,Blocked_Time,User_id,shopID) VALUES(" + Conversions.ToString(num2) + "," + Conversions.ToString(listOfProduct.ProductItemID) + ", '" + listOfProduct.BlockedTime.ToString("yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(listOfProduct.UserID) + "," + Conversions.ToString(num) + ") select ident_current('tblBlockPrdctsForSale')";
						listOfProduct.ActivitiyLog.SQL = strSql;
						listOfProduct.ActivitiyLog.SQLType = "INSERT";
						listOfProduct.ActivitiyLog.ShopID = num;
						listOfProduct.ActivitiyLog.TableName = "tblBlockPrdctsForSale";
						UtilityDAL.BuildSQLLog(listOfProduct.ActivitiyLog, sqlTransaction);
					}
				}
			}
			objModel.ActivityLog.FormAction = "INSERT";
			objModel.ActivityLog.LogRef = "";
			objModel.ActivityLog.RefType = "Block_Product_id";
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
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

	public DataTable GetAllBlockProductsForSale(string strWhere, string shopList, string Condition = "")
	{
		try
		{
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "frmBlockMenuItemsforSale", TextCompare: true) != 0) ? ("SELECT     tbldefshops.shop_name as [Shop Name],tbldefshops.shop_id,dbo.tblProductItem.Product_Item_ID [Product Item ID], dbo.tblProductItem.Product_ID as [Product ID],dbo.tblDefLineItems.field_code AS [Line Item], dbo.tblDefProducts.Product_number as [Product Number],dbo.tblDefProducts.Item_Name as [Product Name],   dbo.tblDefSizes.field_name AS [Size], tblDefCombinitions.field_name AS [Combinition] , getDate() as [Blocked Time],Convert(bit,0) as [UnBlock Product] FROM         dbo.tblDefLineItems INNER JOIN  dbo.tblDefProducts ON dbo.tblDefLineItems.line_item_id = dbo.tblDefProducts.line_item_id  INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID  INNER JOIN dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  INNER JOIN  dbo.tblDefCombinitions  ON dbo.tblProductItem.Combinition_id =dbo.tblDefCombinitions.Combinition_id  INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN tblBlockPrdctsForSale ON tblBlockPrdctsForSale.Product_Item_Id = tblProductItem.Product_Item_ID  Inner join tbldefshops on tbldefshops.shop_id=tblBlockPrdctsForSale.shopID  WHERE " + strWhere + " and tblBlockPrdctsForSale.ShopID in (" + shopList + ")") : ("select  DISTINCT tblProductItem.product_item_id,product_code,item_name, Convert(bit,1) as [Block Product] from tblDefProducts inner join  tblProductItem on tblDefProducts.product_id = tblProductItem.product_id inner join tblBlockPrdctsForSale on tblProductItem.product_item_id = tblBlockPrdctsForSale.Product_Item_Id      WHERE tblBlockPrdctsForSale.shopid = " + shopList + " ORDER BY product_item_id"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GetAllBlockedProducts");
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

	public bool UnBlockPrdctsForSale(DataTable dt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		DALReports dALReports = new DALReports();
		bool flag = false;
		try
		{
			ActivityLog activityLog;
			foreach (DataRow row in dt.Rows)
			{
				if (Conversions.ToBoolean(row[10]))
				{
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("DELETE FROM tblBlockPrdctsForSale WHERE Product_Item_Id = ", row[2]), " and shopID="), row[1]), " "));
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
					activityLog = new ActivityLog();
					activityLog.SQL = text;
					activityLog.SQLType = "Delete";
					activityLog.ShopID = Conversions.ToInteger(row[1]);
					activityLog.TableName = "tblBlockPrdctsForSale";
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
			}
			activityLog = new ActivityLog();
			activityLog.FormAction = "INSERT";
			activityLog.LogRef = "";
			activityLog.RefType = "Block_Product_id";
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
}
