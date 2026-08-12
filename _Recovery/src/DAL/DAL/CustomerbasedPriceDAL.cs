using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class CustomerbasedPriceDAL
{
	[DebuggerNonUserCode]
	public CustomerbasedPriceDAL()
	{
	}

	private bool AlreadyExist(int CustomerId, int ItemId)
	{
		try
		{
			string empty = string.Empty;
			empty = "Select * from tblDefProductPriceCustomerBased where  Customer_id=" + Conversions.ToString(CustomerId) + " and Item_Id=" + Conversions.ToString(ItemId) + "";
			int num;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null))
			{
				num = 0;
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					num = checked(num + 1);
				}
			}
			if (num > 0)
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
	}

	public bool Add(List<CustomerBasedProductPrice> objCustomerBasedPrices, string DeletedPIDs, string SelectedCustomerTypeIDs)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string empty = string.Empty;
				foreach (CustomerBasedProductPrice objCustomerBasedPrice in objCustomerBasedPrices)
				{
					empty = "Select * from tblDefProductPriceCustomerBased where  Customer_id=" + Conversions.ToString(objCustomerBasedPrice.CustomerID) + " and Item_Id=" + Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "";
					DataTable dataTable = new DALReports().GetDataTable(empty, sqlTransaction);
					if (dataTable.Rows.Count > 0)
					{
						if (objCustomerBasedPrice.Price > 0.0)
						{
							empty = "Update tblDefProductPriceCustomerBased  SET Price=" + Conversions.ToString(objCustomerBasedPrice.Price) + ",Last_Updated=getdate()  WHERE Customer_id=" + Conversions.ToString(objCustomerBasedPrice.CustomerID) + " and Item_Id=" + Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							objCustomerBasedPrice.ActivityLog.SQLType = "UPDATE";
							objCustomerBasedPrice.ActivityLog.TableName = "tblDefProductPriceCustomerBased";
							objCustomerBasedPrice.ActivityLog.SQL = empty;
							UtilityDAL.BuildSQLLog(objCustomerBasedPrice.ActivityLog, sqlTransaction);
							empty = "update tbldefproductpricecustomerbased  set price=" + Conversions.ToString(objCustomerBasedPrice.Price) + ",last_updated=Now()  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and customer_id=" + Conversions.ToString(objCustomerBasedPrice.CustomerID) + " and item_id=" + Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "";
							objCustomerBasedPrice.ActivityLog.SQLType = "UPDATE";
							objCustomerBasedPrice.ActivityLog.TableName = "tblDefProductPriceCustomerBased";
							objCustomerBasedPrice.ActivityLog.SQL = empty;
							UtilityDAL.BuildSQLLogForWebstore(objCustomerBasedPrice.ActivityLog, sqlTransaction);
							objCustomerBasedPrice.ActivityLog.FormAction = "Update";
							objCustomerBasedPrice.ActivityLog.LogRef = Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "-" + Conversions.ToString(objCustomerBasedPrice.CustomerID);
							objCustomerBasedPrice.ActivityLog.RefType = "Item ID-Customer ID";
							UtilityDAL.BuildActivityLog(objCustomerBasedPrice.ActivityLog, sqlTransaction);
						}
						else
						{
							empty = "Delete from tblDefProductPriceCustomerBased  WHERE Customer_id=" + Conversions.ToString(objCustomerBasedPrice.CustomerID) + " and Item_Id=" + Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							objCustomerBasedPrice.ActivityLog.SQLType = "DELETE";
							objCustomerBasedPrice.ActivityLog.TableName = "tblDefProductPriceCustomerBased";
							objCustomerBasedPrice.ActivityLog.SQL = empty;
							UtilityDAL.BuildSQLLog(objCustomerBasedPrice.ActivityLog, sqlTransaction);
							empty = "delete from tbldefproductpricecustomerbased  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and customer_id=" + Conversions.ToString(objCustomerBasedPrice.CustomerID) + " and item_id=" + Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "";
							objCustomerBasedPrice.ActivityLog.SQLType = "DELETE";
							objCustomerBasedPrice.ActivityLog.TableName = "tblDefProductPriceCustomerBased";
							objCustomerBasedPrice.ActivityLog.SQL = empty;
							UtilityDAL.BuildSQLLogForWebstore(objCustomerBasedPrice.ActivityLog, sqlTransaction);
							objCustomerBasedPrice.ActivityLog.FormAction = "DELETE";
							objCustomerBasedPrice.ActivityLog.LogRef = Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "-" + Conversions.ToString(objCustomerBasedPrice.CustomerID);
							objCustomerBasedPrice.ActivityLog.RefType = "Item ID-Customer ID";
							UtilityDAL.BuildActivityLog(objCustomerBasedPrice.ActivityLog, sqlTransaction);
						}
					}
					else if (objCustomerBasedPrice.Price > 0.0)
					{
						empty = "INSERT INTO tblDefProductPriceCustomerBased(Customer_id,Item_Id,Price,Last_Updated)  values(" + Conversions.ToString(objCustomerBasedPrice.CustomerID) + "," + Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "," + Conversions.ToString(objCustomerBasedPrice.Price) + ",GetDate())";
						empty += "  Select @@Identity";
						int num = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
						empty = "INSERT INTO tblDefProductPriceCustomerBased(customer_product_price_id,Customer_id,Item_Id,Price,Last_Updated)  values(" + Conversions.ToString(num) + "," + Conversions.ToString(objCustomerBasedPrice.CustomerID) + "," + Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "," + Conversions.ToString(objCustomerBasedPrice.Price) + ",GetDate())";
						objCustomerBasedPrice.ActivityLog.SQLType = "INSERT";
						objCustomerBasedPrice.ActivityLog.TableName = "tblDefProductPriceCustomerBased";
						objCustomerBasedPrice.ActivityLog.SQL = empty;
						UtilityDAL.BuildSQLLog(objCustomerBasedPrice.ActivityLog, sqlTransaction);
						empty = "insert into tbldefproductpricecustomerbased(customer_product_price_id,customer_id,item_id,price,last_updated,candela_client_id)  values(" + Conversions.ToString(num) + "," + Conversions.ToString(objCustomerBasedPrice.CustomerID) + "," + Conversions.ToString(objCustomerBasedPrice.SKUItemID) + "," + Conversions.ToString(objCustomerBasedPrice.Price) + ",Now()," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
						objCustomerBasedPrice.ActivityLog.SQLType = "INSERT";
						objCustomerBasedPrice.ActivityLog.TableName = "tblDefProductPriceCustomerBased";
						objCustomerBasedPrice.ActivityLog.SQL = empty;
						UtilityDAL.BuildSQLLogForWebstore(objCustomerBasedPrice.ActivityLog, sqlTransaction);
						objCustomerBasedPrice.ActivityLog.FormAction = "INSERT";
						objCustomerBasedPrice.ActivityLog.LogRef = Conversions.ToString(num);
						objCustomerBasedPrice.ActivityLog.RefType = "Customer Product Price ID";
						UtilityDAL.BuildActivityLog(objCustomerBasedPrice.ActivityLog, sqlTransaction);
					}
				}
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DeletedPIDs, "", TextCompare: true) == 0) | (DeletedPIDs == null)))
				{
					CustomerBasedProductPrice customerBasedProductPrice = new CustomerBasedProductPrice();
					string[] array = DeletedPIDs.Split(',');
					string[] array2 = SelectedCustomerTypeIDs.Split(',');
					int num2 = array.Count() - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						int num6 = array2.Count() - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							num5 = num6;
							if (num8 > num5)
							{
								break;
							}
							empty = "Delete from tblDefProductPriceCustomerBased where Customer_Id =" + array2[num7] + " and item_id =" + array[num3] + "";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							customerBasedProductPrice.ActivityLog.SQLType = "Delete";
							customerBasedProductPrice.ActivityLog.TableName = "tblDefProductPriceCustomerBased";
							customerBasedProductPrice.ActivityLog.SQL = empty;
							customerBasedProductPrice.ActivityLog.ShopID = Conversions.ToInteger(array2[num7]);
							UtilityDAL.BuildSQLLog(customerBasedProductPrice.ActivityLog, sqlTransaction);
							empty = "delete from tblDefProductPriceCustomerBased   where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and Customer_Id=" + array2[num7] + " and item_id=" + array[num3] + "";
							customerBasedProductPrice.ActivityLog.SQLType = "DELETE";
							customerBasedProductPrice.ActivityLog.TableName = "tblDefProductPriceCustomerBased";
							customerBasedProductPrice.ActivityLog.SQL = empty;
							customerBasedProductPrice.ActivityLog.ShopID = Conversions.ToInteger(array2[num7]);
							UtilityDAL.BuildSQLLogForWebstore(customerBasedProductPrice.ActivityLog, sqlTransaction);
							customerBasedProductPrice.ActivityLog.FormAction = "Delete";
							customerBasedProductPrice.ActivityLog.LogRef = array[num3] + "-" + array2[num7];
							customerBasedProductPrice.ActivityLog.RefType = "Item ID-Customer ID";
							UtilityDAL.BuildActivityLog(customerBasedProductPrice.ActivityLog, sqlTransaction);
							num7++;
						}
						num3++;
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
	}

	public DataTable GetCustomerProductPriceData(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT dbo.tblDefProductPriceCustomerBased.customer_product_price_id [Customer product price ID], dbo.tblDefProductPriceCustomerBased.Customer_id [Customer ID],  dbo.tblDefProductPriceCustomerBased.Item_id [Item ID], dbo.tblDefProductPriceCustomerBased.Price [Price],  dbo.tblDefProductPriceCustomerBased.Last_updated [Last Updated],dbo.tblDefProducts.item_name [Product Name],tblProductItem.avg_cost_price as Cost  FROM  dbo.tblProductItem INNER JOIN dbo.tblDefProductPriceCustomerBased ON  dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPriceCustomerBased.Item_id INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id where 1=0";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("Products");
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

	public DataTable GetProducts(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     tblDefProductPriceCustomerBased.customer_product_price_id AS [Customer Product Price ID],   tblDefProductPriceCustomerBased.customer_id AS [Customer ID], tblDefProductPriceCustomerBased.Item_id AS [Item ID], '' AS [Product Code],  tblDefProducts.item_name AS [Product Name],tblProductItem.avg_cost_price as Cost, isnull(tblDefProductPrice.product_price,0) as RPrice,tblDefProductPriceCustomerBased.Price,  tblDefProductPriceCustomerBased.Last_updated AS [Last update]  FROM         tblProductItem INNER JOIN  tblDefProductPriceCustomerBased ON tblProductItem.Product_Item_ID = tblDefProductPriceCustomerBased.Item_id INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE (1 = 0)";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("Products");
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

	public DataTable GetNestedProducts(string strCondition = "")
	{
		try
		{
			DataTable dataTable = new DataTable("NestedPrices");
			dataTable.Columns.Add("Customer Product Price ID", typeof(int));
			dataTable.Columns.Add("Customer ID", typeof(int));
			dataTable.Columns.Add("Item ID", typeof(int));
			dataTable.Columns.Add("Nested ID", typeof(int));
			dataTable.Columns.Add("Parent Product Code", typeof(string));
			dataTable.Columns.Add("Parent Product Name", typeof(string));
			dataTable.Columns.Add("Nested P.Code", typeof(string));
			dataTable.Columns.Add("Nested P.Name", typeof(string));
			dataTable.Columns.Add("Nested RPrice", typeof(double));
			dataTable.Columns.Add("Conv. Factor", typeof(double));
			dataTable.Columns.Add("Price", typeof(double));
			dataTable.Columns.Add("Last update", typeof(DateTime));
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable LoadExistingNestedArticlesPrices(string strCondition = "")
	{
		try
		{
			string text = " SELECT tblDefNestedProductPriceCustomerBased.customer_product_price_id AS [Customer Product Price ID],  tblDefNestedProductPriceCustomerBased.customer_id AS [Customer ID], tblProductItem.Product_Item_ID AS [Item ID], tblDefNestedProductPriceCustomerBased.Nested_ID as [Nested ID],   ";
			text += "  CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Parent Product Code], ";
			text = text + " tblDefProducts.item_name AS [Parent Product Name], tbldefProductAlternateBarcode.barcode [Nested Code] ,  isnull(tbldefProductAlternateBarcode.Unit,'') as [Nested Name], tblDefProductPriceTemp.price as [NestedRetail Price],   tbldefProductAlternateBarcode.Qty as [Pack Size],  tblDefNestedProductPriceCustomerBased.Price, tblDefNestedProductPriceCustomerBased.Last_updated AS [Last update]    FROM   tblDefNestedProductPriceCustomerBased  INNER JOIN  tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tbldefProductAlternateBarcode on tbldefProductAlternateBarcode.Product_Item_ID = tblProductItem.Product_Item_ID Inner Join tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID  INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ON  tblDefNestedProductPriceCustomerBased.Item_id = tblProductItem.Product_Item_ID AND tblDefNestedProductPriceCustomerBased.Nested_ID = tbldefProductAlternateBarcode.AlternateBarcode_ID AND  tblDefNestedProductPriceCustomerBased.Item_id = tbldefProductAlternateBarcode.Product_item_id INNER JOIN  (SELECT tblDefproductAlternateBarcodePrice.alternatebarcodeprice_id, tblDefproductAlternateBarcodePrice.price, tblDefproductAlternateBarcodePrice.start_date, tblDefproductAlternateBarcodePrice.end_date,  tblDefproductAlternateBarcodePrice.alternatebarcode_ID FROM (SELECT alternatebarcode_ID, MAX(alternatebarcodeprice_id) AS Product_Price_ID  FROM tblDefproductAlternateBarcodePrice WHERE (CONVERT(varchar, start_date, 111) <= GETDATE()) GROUP BY alternatebarcode_ID) AS Price INNER JOIN  tblDefproductAlternateBarcodePrice ON Price.Product_Price_ID = tblDefproductAlternateBarcodePrice.alternatebarcodeprice_id) AS tblDefProductPriceTemp ON tbldefProductAlternateBarcode.alternatebarcode_ID = tblDefProductPriceTemp.alternatebarcode_ID  " + strCondition + "  ORDER BY [Nested ID],[Item ID], [Customer ID] ";
			DataTable dataTable = new DataTable("ExistingArticlesPrices");
			return new DALReports().GetDataTable(text);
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

	public DataTable LoadCustomerbasedPricesNested(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblDefNestedProductPriceCustomerBased.customer_id [Customer ID], dbo.tblDefNestedProductPriceCustomerBased.Price [Price],  dbo.tblDefNestedProductPriceCustomerBased.Item_id [Item ID],tblDefMemberTypes.field_Name AS [Member Code], Nested_ID [Nested ID]  FROM         dbo.tblDefNestedProductPriceCustomerBased INNER JOIN  tblDefMemberTypes ON dbo.tblDefNestedProductPriceCustomerBased.customer_id = tblDefMemberTypes.member_type_id " + strCondition + "  ORDER BY [Item ID], [Customer ID]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CustomerPrices");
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

	public DataTable LoadSelectedProductsNested(string strCondition = "")
	{
		try
		{
			string text = "SELECT     TOP (100) PERCENT dbo.tblProductItem.Product_Item_ID AS [Item ID],    tbldefProductAlternateBarcode.AlternateBarcode_ID as [Nested ID] ,";
			text += "  CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Parent Product Code], ";
			text = text + "dbo.tblDefProducts.item_name AS [Parent Product Name],   tbldefProductAlternateBarcode.Barcode AS [Nested Code], ISNULL(tbldefProductAlternateBarcode.Unit, '') AS [Nested Name],  ISNULL(Price, 0) AS [NestedRetail Price], tbldefProductAlternateBarcode.Qty AS [Pack Size], GETDATE() AS [Last update] FROM dbo.tblProductItem  INNER JOIN   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefSizes  ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  INNER JOIN dbo.tblDefCombinitions ON   dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id  INNER JOIN tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN dbo.tbldefProductAlternateBarcode  ON dbo.tblProductItem.Product_Item_ID = dbo.tbldefProductAlternateBarcode.product_item_id   Inner join tblDefproductAlternateBarcodePrice on tblDefproductAlternateBarcodePrice.AlternateBarcode_ID =  tbldefProductAlternateBarcode.AlternateBarcode_ID WHERE     (dbo.tblDefProducts.status = 1)  and " + strCondition + " order by [Item ID]";
			DataTable dataTable = new DataTable("SelectedProducts");
			return new DALReports().GetDataTable(text);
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

	public DataTable LoadSelectedProducts(string strCondition = "", string strConditionQuery1 = "", string strSelectQuery1 = "", string strSelectQuery2 = "")
	{
		try
		{
			string text = "SELECT     TOP (100) PERCENT dbo.tblProductItem.Product_Item_ID AS [Item ID],   ";
			text += " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code] , ";
			text = text + "dbo.tblDefProducts.item_name AS [Product Name], tblProductItem.avg_cost_price as Cost, IsNull(Product_Price, 0) as RPrice , getdate() as [Last update] FROM dbo.tblProductItem  INNER JOIN   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefSizes  ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  INNER JOIN dbo.tblDefCombinitions ON   dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id  INNER JOIN dbo.tblDefProductPrice  ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id   INNER JOIN  tbldeflineitems ON  tbldeflineitems.line_item_id = tblDefProducts.line_item_id WHERE     (dbo.tblDefProducts.status = 1)  and " + strCondition + " order by [Item ID]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SelectedProducts");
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

	public DataTable LoadExistingArticlesPrices(string strCondition = "")
	{
		try
		{
			string text = "SELECT     TOP (100) PERCENT tblDefProductPriceCustomerBased.customer_product_price_id AS [Customer Product Price ID],  tblDefProductPriceCustomerBased.customer_id AS [Customer ID], tblProductItem.Product_Item_ID AS [Item ID], ";
			text += " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code] , ";
			text = text + " tblDefProducts.item_name AS [Product Name], tblProductItem.avg_cost_price as Cost, Isnull(tblDefProductPrice.product_price,0) as RPrice,tblDefProductPriceCustomerBased.Price,  tblDefProductPriceCustomerBased.Last_updated AS [Last update], tblDefMemberTypes.field_name AS [Customer Code]   FROM         tblDefMemberTypes INNER JOIN  tblDefProductPriceCustomerBased ON tblDefMemberTypes.member_type_id = tblDefProductPriceCustomerBased.customer_id INNER JOIN  tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ON  tblDefProductPriceCustomerBased.Item_id = tblProductItem.Product_Item_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN  tbldeflineitems ON  tbldeflineitems.line_item_id = tblDefProducts.line_item_id  " + strCondition + "  ORDER BY [Item ID], [Customer ID]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ExistingArticlesPrices");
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

	public DataTable LoadCustomerbasedPrices(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     TOP (100) PERCENT dbo.tblDefProductPriceCustomerBased.customer_id AS [Customer ID], dbo.tblDefProductPriceCustomerBased.Price,  dbo.tblDefProductPriceCustomerBased.Item_id AS [Item ID], dbo.tblDefMemberTypes.field_Name AS [Member Code] FROM         dbo.tblDefProductPriceCustomerBased INNER JOIN dbo.tblDefMemberTypes ON dbo.tblDefProductPriceCustomerBased.customer_id = dbo.tblDefMemberTypes.member_type_id  " + strCondition + " ORDER BY [Item ID], [Customer ID]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CustomerPrices");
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

	public DataTable GetCustomerList(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     tblMemberInfo.member_id AS [Customer ID], tblMemberInfo.shop_id AS [Shop ID],RIGHT('000' + tblDefShops.ShopMembershipCode ,3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2),  tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_name AS [Customer Name], RIGHT('000' + tblDefShops.ShopMembershipCode ,3) + '-' + RIGHT('000000' + CONVERT(varchar(6),   tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' +   RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) +'('+ tblMemberInfo.member_name +  ')' AS [Display Name] ,tblMemberInfo.Member_Security_Code AS [Customer Security Code], credit_limit as [Credit Limit],  allow_credit as [Allow Credit],  tblDefMemberTypes.discount_percentage as [Discount Percentage], tblMemberInfo.phone_Mobile [Phone Mobile]  FROM         tblMemberInfo INNER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id   ORDER BY [Customer Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CustomerList");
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

	public bool AddNested(List<CustomerBasedNestedProductPrice> objCustomerBasedPrices)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string empty = string.Empty;
				List<int> list = new List<int>();
				foreach (CustomerBasedNestedProductPrice objCustomerBasedPrice in objCustomerBasedPrices)
				{
					list.Add(objCustomerBasedPrice.CustomerID);
				}
				List<int> list2 = list.Distinct().ToList();
				string text = "0";
				int num = list2.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					text = text + "," + Conversions.ToString(list2[num2]);
					num2++;
				}
				empty = "Select * from tblDefNestedProductPriceCustomerBased where Customer_id in (" + text + ")";
				DataTable dataTable = new DALReports().GetDataTable(empty, sqlTransaction);
				foreach (CustomerBasedNestedProductPrice objCustomerBasedPrice2 in objCustomerBasedPrices)
				{
					DataRow[] array = dataTable.Select("[Item_id] = " + Conversions.ToString(objCustomerBasedPrice2.ProductItemID) + " and [customer_id] = " + Conversions.ToString(objCustomerBasedPrice2.CustomerID) + " and Nested_ID = " + Conversions.ToString(objCustomerBasedPrice2.NestedItemID));
					if (array.Length != 0)
					{
						if (objCustomerBasedPrice2.Price > 0.0)
						{
							empty = "Update tblDefNestedProductPriceCustomerBased SET Price=" + Conversions.ToString(objCustomerBasedPrice2.Price) + ",Last_Updated=getdate()  WHERE customer_id=" + Conversions.ToString(objCustomerBasedPrice2.CustomerID) + " and Item_Id=" + Conversions.ToString(objCustomerBasedPrice2.ProductItemID) + " and Nested_ID = " + Conversions.ToString(objCustomerBasedPrice2.NestedItemID);
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							objCustomerBasedPrice2.ActivityLog.SQLType = "UPDATE";
							objCustomerBasedPrice2.ActivityLog.TableName = "tblDefNestedProductPriceCustomerBased";
							objCustomerBasedPrice2.ActivityLog.SQL = empty;
							objCustomerBasedPrice2.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objCustomerBasedPrice2.ActivityLog, sqlTransaction);
							objCustomerBasedPrice2.ActivityLog.FormAction = "Update";
							objCustomerBasedPrice2.ActivityLog.LogRef = Conversions.ToString(objCustomerBasedPrice2.NestedItemID) + "-" + Conversions.ToString(objCustomerBasedPrice2.CustomerID);
							objCustomerBasedPrice2.ActivityLog.RefType = "Nested ID-Customer ID";
							UtilityDAL.BuildActivityLog(objCustomerBasedPrice2.ActivityLog, sqlTransaction);
						}
						else
						{
							empty = "Delete from tblDefNestedProductPriceCustomerBased   WHERE customer_id=" + Conversions.ToString(objCustomerBasedPrice2.CustomerID) + " and Item_Id=" + Conversions.ToString(objCustomerBasedPrice2.ProductItemID) + " and Nested_ID = " + Conversions.ToString(objCustomerBasedPrice2.NestedItemID);
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							objCustomerBasedPrice2.ActivityLog.SQLType = "DELETE";
							objCustomerBasedPrice2.ActivityLog.TableName = "tblDefNestedProductPriceCustomerBased";
							objCustomerBasedPrice2.ActivityLog.SQL = empty;
							objCustomerBasedPrice2.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objCustomerBasedPrice2.ActivityLog, sqlTransaction);
							objCustomerBasedPrice2.ActivityLog.FormAction = "Delete";
							objCustomerBasedPrice2.ActivityLog.LogRef = Conversions.ToString(objCustomerBasedPrice2.NestedItemID) + "-" + Conversions.ToString(objCustomerBasedPrice2.CustomerID);
							objCustomerBasedPrice2.ActivityLog.RefType = "Nested ID-Customer ID";
							UtilityDAL.BuildActivityLog(objCustomerBasedPrice2.ActivityLog, sqlTransaction);
						}
					}
					else if (objCustomerBasedPrice2.Price > 0.0)
					{
						empty = "INSERT INTO tblDefNestedProductPriceCustomerBased(customer_id,Item_Id,Price,Last_Updated, Nested_ID)  values(" + Conversions.ToString(objCustomerBasedPrice2.CustomerID) + "," + Conversions.ToString(objCustomerBasedPrice2.ProductItemID) + "," + Conversions.ToString(objCustomerBasedPrice2.Price) + ",GetDate(), " + Conversions.ToString(objCustomerBasedPrice2.NestedItemID) + ")";
						empty += "  Select Ident_Current('tblDefNestedProductPriceCustomerBased')";
						int num5 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
						empty = "INSERT INTO tblDefNestedProductPriceCustomerBased(Customer_product_price_id,customer_id,Item_Id,Price,Last_Updated, Nested_ID)  values(" + Conversions.ToString(num5) + "," + Conversions.ToString(objCustomerBasedPrice2.CustomerID) + "," + Conversions.ToString(objCustomerBasedPrice2.ProductItemID) + "," + Conversions.ToString(objCustomerBasedPrice2.Price) + ",GetDate(), " + Conversions.ToString(objCustomerBasedPrice2.NestedItemID) + ")";
						objCustomerBasedPrice2.ActivityLog.SQLType = "INSERT";
						objCustomerBasedPrice2.ActivityLog.TableName = "tblDefNestedProductPriceCustomerBased";
						objCustomerBasedPrice2.ActivityLog.SQL = empty;
						objCustomerBasedPrice2.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objCustomerBasedPrice2.ActivityLog, sqlTransaction);
						objCustomerBasedPrice2.ActivityLog.FormAction = "Insert";
						objCustomerBasedPrice2.ActivityLog.LogRef = Conversions.ToString(num5);
						objCustomerBasedPrice2.ActivityLog.RefType = "Customer Product Price ID";
						UtilityDAL.BuildActivityLog(objCustomerBasedPrice2.ActivityLog, sqlTransaction);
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
	}
}
