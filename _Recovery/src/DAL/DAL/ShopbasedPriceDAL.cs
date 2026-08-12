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
public class ShopbasedPriceDAL
{
	[DebuggerNonUserCode]
	public ShopbasedPriceDAL()
	{
	}

	private bool AlreadyExist(int ShopId, int ItemId)
	{
		try
		{
			string empty = string.Empty;
			empty = "Select * from tblDefProductPriceShopBased where  Shop_id=" + Conversions.ToString(ShopId) + " and Item_Id=" + Conversions.ToString(ItemId) + "";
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

	public bool AddNested(List<ShopBasedNestedProductPrice> objShopBasedPrices)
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
				foreach (ShopBasedNestedProductPrice objShopBasedPrice in objShopBasedPrices)
				{
					list.Add(objShopBasedPrice.ShopID);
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
				empty = "Select * from tblDefNestedProductPriceShopBased where Shop_id in (" + text + ") ";
				DataTable dataTable = new DALReports().GetDataTable(empty, sqlTransaction);
				foreach (ShopBasedNestedProductPrice objShopBasedPrice2 in objShopBasedPrices)
				{
					DataRow[] array = dataTable.Select("[Item_id] = " + Conversions.ToString(objShopBasedPrice2.ProductItemID) + " and [Shop_id] = " + Conversions.ToString(objShopBasedPrice2.ShopID) + " and Nested_ID = " + Conversions.ToString(objShopBasedPrice2.NestedItemID));
					if (array.Length != 0)
					{
						if (objShopBasedPrice2.Price > 0.0)
						{
							empty = "Update tblDefNestedProductPriceShopBased SET Price=" + Conversions.ToString(objShopBasedPrice2.Price) + ",Last_Updated=getdate()  WHERE Shop_id=" + Conversions.ToString(objShopBasedPrice2.ShopID) + " and Item_Id=" + Conversions.ToString(objShopBasedPrice2.ProductItemID) + " and Nested_ID = " + Conversions.ToString(objShopBasedPrice2.NestedItemID);
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							objShopBasedPrice2.ActivityLog.SQLType = "UPDATE";
							objShopBasedPrice2.ActivityLog.TableName = "tblDefNestedProductPriceShopBased";
							objShopBasedPrice2.ActivityLog.SQL = empty;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) == 0)
							{
								objShopBasedPrice2.ActivityLog.ShopID = -1;
							}
							else
							{
								objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
							}
							UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
							objShopBasedPrice2.ActivityLog.FormAction = "Update";
							objShopBasedPrice2.ActivityLog.LogRef = Conversions.ToString(objShopBasedPrice2.NestedItemID) + "-" + Conversions.ToString(objShopBasedPrice2.ShopID);
							objShopBasedPrice2.ActivityLog.RefType = "Nested ID-Shop ID";
							UtilityDAL.BuildActivityLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
						}
						else
						{
							empty = "Delete from tblDefNestedProductPriceShopBased   WHERE Shop_id=" + Conversions.ToString(objShopBasedPrice2.ShopID) + " and Item_Id=" + Conversions.ToString(objShopBasedPrice2.ProductItemID) + " and Nested_ID = " + Conversions.ToString(objShopBasedPrice2.NestedItemID);
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							objShopBasedPrice2.ActivityLog.SQLType = "DELETE";
							objShopBasedPrice2.ActivityLog.TableName = "tblDefNestedProductPriceShopBased";
							objShopBasedPrice2.ActivityLog.SQL = empty;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) == 0)
							{
								objShopBasedPrice2.ActivityLog.ShopID = -1;
							}
							else
							{
								objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
							}
							UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
							objShopBasedPrice2.ActivityLog.FormAction = "Delete";
							objShopBasedPrice2.ActivityLog.LogRef = Conversions.ToString(objShopBasedPrice2.NestedItemID) + "-" + Conversions.ToString(objShopBasedPrice2.ShopID);
							objShopBasedPrice2.ActivityLog.RefType = "Nested ID-Shop ID";
							UtilityDAL.BuildActivityLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
						}
					}
					else if (objShopBasedPrice2.Price > 0.0)
					{
						empty = "INSERT INTO tblDefNestedProductPriceShopBased(Shop_id,Item_Id,Price,Last_Updated, Nested_ID)  values(" + Conversions.ToString(objShopBasedPrice2.ShopID) + "," + Conversions.ToString(objShopBasedPrice2.ProductItemID) + "," + Conversions.ToString(objShopBasedPrice2.Price) + ",GetDate(), " + Conversions.ToString(objShopBasedPrice2.NestedItemID) + " )";
						empty += "  Select Ident_Current('tblDefNestedProductPriceShopBased')";
						int num5 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
						empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) != 0) ? ("INSERT INTO tblDefNestedProductPriceShopBased(Shop_id,Item_Id,Price,Last_Updated, Nested_ID)  values(" + Conversions.ToString(objShopBasedPrice2.ShopID) + "," + Conversions.ToString(objShopBasedPrice2.ProductItemID) + "," + Conversions.ToString(objShopBasedPrice2.Price) + ",GetDate(), " + Conversions.ToString(objShopBasedPrice2.NestedItemID) + " )") : ("INSERT INTO tblDefNestedProductPriceShopBased(Shop_product_price_id,Shop_id,Item_Id,Price,Last_Updated, Nested_ID)  values(" + Conversions.ToString(num5) + "," + Conversions.ToString(objShopBasedPrice2.ShopID) + "," + Conversions.ToString(objShopBasedPrice2.ProductItemID) + "," + Conversions.ToString(objShopBasedPrice2.Price) + ",GetDate(), " + Conversions.ToString(objShopBasedPrice2.NestedItemID) + " )"));
						objShopBasedPrice2.ActivityLog.SQLType = "INSERT";
						objShopBasedPrice2.ActivityLog.TableName = "tblDefNestedProductPriceShopBased";
						objShopBasedPrice2.ActivityLog.SQL = empty;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) == 0)
						{
							objShopBasedPrice2.ActivityLog.ShopID = -1;
						}
						else
						{
							objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
						}
						UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
						objShopBasedPrice2.ActivityLog.FormAction = "Insert";
						objShopBasedPrice2.ActivityLog.LogRef = Conversions.ToString(num5);
						objShopBasedPrice2.ActivityLog.RefType = "Shop Product Price ID";
						UtilityDAL.BuildActivityLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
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

	public bool Add(List<ShopBasedProductPrice> objShopBasedPrices, string DeletedPIDs, string SelectedShopIDs)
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
				foreach (ShopBasedProductPrice objShopBasedPrice in objShopBasedPrices)
				{
					list.Add(objShopBasedPrice.ShopID);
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
				empty = "Select * from tblDefProductPriceShopBased where Shop_id in (" + text + ") ";
				DataTable dataTable = new DALReports().GetDataTable(empty, sqlTransaction);
				foreach (ShopBasedProductPrice objShopBasedPrice2 in objShopBasedPrices)
				{
					DataRow[] array = dataTable.Select("[Item_id] = " + Conversions.ToString(objShopBasedPrice2.SKUItemID) + " and [Shop_id] = " + Conversions.ToString(objShopBasedPrice2.ShopID));
					if (array.Length != 0)
					{
						if (objShopBasedPrice2.Price > 0.0)
						{
							empty = "Update tblDefProductPriceShopBased SET Price=" + Conversions.ToString(objShopBasedPrice2.Price) + ",Last_Updated=getdate()  WHERE Shop_id=" + Conversions.ToString(objShopBasedPrice2.ShopID) + " and Item_Id=" + Conversions.ToString(objShopBasedPrice2.SKUItemID) + "";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "TRUE", TextCompare: true) == 0)
							{
								string commandText = "update tblDefProductPrice set product_price = " + Conversions.ToString(objShopBasedPrice2.Price) + "  where product_item_id = " + Conversions.ToString(objShopBasedPrice2.SKUItemID) + " and end_date is null";
								SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
							}
							objShopBasedPrice2.ActivityLog.SQLType = "UPDATE";
							objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPriceShopBased";
							objShopBasedPrice2.ActivityLog.SQL = empty;
							objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
							UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopPricesManagedByHO").ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gobjUserGroup, "1", TextCompare: true) == 0) ? true : false)
							{
								string sQL = "update tblDefProductPrice set product_price = " + Conversions.ToString(objShopBasedPrice2.Price) + "  where product_item_id = " + Conversions.ToString(objShopBasedPrice2.SKUItemID) + " and end_date is null";
								objShopBasedPrice2.ActivityLog.SQLType = "UPDATE";
								objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPrice";
								objShopBasedPrice2.ActivityLog.SQL = sQL;
								objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
								UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction, BuildDataLogOnly: true);
							}
							empty = "update tbldefproductpriceshopbased set price=" + Conversions.ToString(objShopBasedPrice2.Price) + ",last_updated=Now()  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and shop_id=" + Conversions.ToString(objShopBasedPrice2.ShopID) + " and item_id=" + Conversions.ToString(objShopBasedPrice2.SKUItemID) + "";
							objShopBasedPrice2.ActivityLog.SQLType = "UPDATE";
							objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPriceShopBased";
							objShopBasedPrice2.ActivityLog.SQL = empty;
							objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) == 0)
							{
								UtilityDAL.BuildSQLLogForWebstore(objShopBasedPrice2.ActivityLog, sqlTransaction);
							}
							objShopBasedPrice2.ActivityLog.FormAction = "Update";
							objShopBasedPrice2.ActivityLog.LogRef = Conversions.ToString(objShopBasedPrice2.SKUItemID) + "-" + Conversions.ToString(objShopBasedPrice2.ShopID);
							objShopBasedPrice2.ActivityLog.RefType = "Item ID-Shop ID";
							UtilityDAL.BuildActivityLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
							continue;
						}
						empty = "Delete from tblDefProductPriceShopBased   WHERE Shop_id=" + Conversions.ToString(objShopBasedPrice2.ShopID) + " and Item_Id=" + Conversions.ToString(objShopBasedPrice2.SKUItemID) + "";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
						objShopBasedPrice2.ActivityLog.SQLType = "DELETE";
						objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPriceShopBased";
						objShopBasedPrice2.ActivityLog.SQL = empty;
						objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
						UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopPricesManagedByHO").ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gobjUserGroup, "1", TextCompare: true) == 0) ? true : false)
						{
							string strSql = "Select product_price from tblDefProductPrice where product_item_id = " + Conversions.ToString(objShopBasedPrice2.SKUItemID) + " and end_date is null ";
							DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
							if (dataRow != null)
							{
								string sQL2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefProductPrice set product_price = ", dataRow[0]), " "), " where product_item_id = "), objShopBasedPrice2.SKUItemID), " and end_date is null"));
								objShopBasedPrice2.ActivityLog.SQLType = "UPDATE";
								objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPrice";
								objShopBasedPrice2.ActivityLog.SQL = sQL2;
								objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
								UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction, BuildDataLogOnly: true);
							}
						}
						empty = "delete from tbldefproductpriceshopbased   where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and shop_id=" + Conversions.ToString(objShopBasedPrice2.ShopID) + " and item_id=" + Conversions.ToString(objShopBasedPrice2.SKUItemID) + "";
						objShopBasedPrice2.ActivityLog.SQLType = "DELETE";
						objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPriceShopBased";
						objShopBasedPrice2.ActivityLog.SQL = empty;
						objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) == 0)
						{
							UtilityDAL.BuildSQLLogForWebstore(objShopBasedPrice2.ActivityLog, sqlTransaction);
						}
						objShopBasedPrice2.ActivityLog.FormAction = "Delete";
						objShopBasedPrice2.ActivityLog.LogRef = Conversions.ToString(objShopBasedPrice2.SKUItemID) + "-" + Conversions.ToString(objShopBasedPrice2.ShopID);
						objShopBasedPrice2.ActivityLog.RefType = "Item ID-Shop ID";
						UtilityDAL.BuildActivityLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
					}
					else if (objShopBasedPrice2.Price > 0.0)
					{
						empty = "INSERT INTO tblDefProductPriceShopBased(Shop_id,Item_Id,Price,Last_Updated)  values(" + Conversions.ToString(objShopBasedPrice2.ShopID) + "," + Conversions.ToString(objShopBasedPrice2.SKUItemID) + "," + Conversions.ToString(objShopBasedPrice2.Price) + ",GetDate())";
						empty += "  Select Ident_Current('tblDefProductPriceShopBased')";
						int num5 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) == 0)
						{
							empty = "INSERT INTO tblDefProductPriceShopBased(Shop_product_price_id,Shop_id,Item_Id,Price,Last_Updated)  values(" + Conversions.ToString(num5) + "," + Conversions.ToString(objShopBasedPrice2.ShopID) + "," + Conversions.ToString(objShopBasedPrice2.SKUItemID) + "," + Conversions.ToString(objShopBasedPrice2.Price) + ",GetDate())";
						}
						else
						{
							empty = "INSERT INTO tblDefProductPriceShopBased(Shop_id,Item_Id,Price,Last_Updated)  values(" + Conversions.ToString(objShopBasedPrice2.ShopID) + "," + Conversions.ToString(objShopBasedPrice2.SKUItemID) + "," + Conversions.ToString(objShopBasedPrice2.Price) + ",GetDate())";
							string commandText2 = "update tblDefProductPrice set product_price = " + Conversions.ToString(objShopBasedPrice2.Price) + "  where product_item_id = " + Conversions.ToString(objShopBasedPrice2.SKUItemID) + " and end_date is null";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText2, null);
						}
						objShopBasedPrice2.ActivityLog.SQLType = "INSERT";
						objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPriceShopBased";
						objShopBasedPrice2.ActivityLog.SQL = empty;
						objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
						UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopPricesManagedByHO").ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gobjUserGroup, "1", TextCompare: true) == 0) ? true : false)
						{
							string sQL3 = "update tblDefProductPrice set product_price = " + Conversions.ToString(objShopBasedPrice2.Price) + "  where product_item_id = " + Conversions.ToString(objShopBasedPrice2.SKUItemID) + " and end_date is null";
							objShopBasedPrice2.ActivityLog.SQLType = "UPDATE";
							objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPrice";
							objShopBasedPrice2.ActivityLog.SQL = sQL3;
							objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
							UtilityDAL.BuildSQLLog(objShopBasedPrice2.ActivityLog, sqlTransaction, BuildDataLogOnly: true);
						}
						objShopBasedPrice2.ActivityLog.FormAction = "Insert";
						objShopBasedPrice2.ActivityLog.LogRef = Conversions.ToString(num5);
						objShopBasedPrice2.ActivityLog.RefType = "Shop Product Price ID";
						UtilityDAL.BuildActivityLog(objShopBasedPrice2.ActivityLog, sqlTransaction);
						empty = "insert into tbldefproductpriceshopbased(shop_product_price_id,shop_id,item_id,price,last_updated,candela_client_id)  values(" + Conversions.ToString(num5) + "," + Conversions.ToString(objShopBasedPrice2.ShopID) + "," + Conversions.ToString(objShopBasedPrice2.SKUItemID) + "," + Conversions.ToString(objShopBasedPrice2.Price) + ",Now()," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
						objShopBasedPrice2.ActivityLog.SQLType = "INSERT";
						objShopBasedPrice2.ActivityLog.TableName = "tblDefProductPriceShopBased";
						objShopBasedPrice2.ActivityLog.SQL = empty;
						objShopBasedPrice2.ActivityLog.ShopID = objShopBasedPrice2.ShopID;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) == 0)
						{
							UtilityDAL.BuildSQLLogForWebstore(objShopBasedPrice2.ActivityLog, sqlTransaction);
						}
					}
				}
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DeletedPIDs, "", TextCompare: true) == 0) | (DeletedPIDs == null)))
				{
					ShopBasedProductPrice shopBasedProductPrice = new ShopBasedProductPrice();
					string[] array2 = DeletedPIDs.Split(',');
					string[] array3 = SelectedShopIDs.Split(',');
					int num6 = array2.Count() - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						int num9 = array3.Count() - 1;
						int num10 = 0;
						while (true)
						{
							int num11 = num10;
							num4 = num9;
							if (num11 > num4)
							{
								break;
							}
							empty = "Delete from tblDefProductPriceShopBased where Shop_id =" + array3[num10] + " and item_id =" + array2[num7] + "";
							SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
							shopBasedProductPrice.ActivityLog.SQLType = "Delete";
							shopBasedProductPrice.ActivityLog.TableName = "tblDefProductPriceShopBased";
							shopBasedProductPrice.ActivityLog.SQL = empty;
							shopBasedProductPrice.ActivityLog.ShopID = Conversions.ToInteger(array3[num10]);
							UtilityDAL.BuildSQLLog(shopBasedProductPrice.ActivityLog, sqlTransaction);
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopPricesManagedByHO").ToUpper(), "TRUE", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.gobjUserGroup, "1", TextCompare: true) == 0) ? true : false)
							{
								string strSql2 = "Select product_price from tblDefProductPrice where product_item_id = " + array2[num7] + " and end_date is null ";
								DataRow dataRow2 = new DALReports().ReturnDataRow(strSql2, sqlTransaction);
								if (dataRow2 != null)
								{
									string sQL4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblDefProductPrice set product_price = ", dataRow2[0]), " "), " where product_item_id = "), array2[num7]), " and end_date is null"));
									shopBasedProductPrice.ActivityLog.SQLType = "UPDATE";
									shopBasedProductPrice.ActivityLog.TableName = "tblDefProductPrice";
									shopBasedProductPrice.ActivityLog.SQL = sQL4;
									shopBasedProductPrice.ActivityLog.ShopID = Conversions.ToInteger(array3[num10]);
									UtilityDAL.BuildSQLLog(shopBasedProductPrice.ActivityLog, sqlTransaction, BuildDataLogOnly: true);
								}
							}
							empty = "delete from tbldefproductpriceshopbased   where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and shop_id=" + array3[num10] + " and item_id=" + array2[num7] + "";
							shopBasedProductPrice.ActivityLog.SQLType = "DELETE";
							shopBasedProductPrice.ActivityLog.TableName = "tblDefProductPriceShopBased";
							shopBasedProductPrice.ActivityLog.SQL = empty;
							shopBasedProductPrice.ActivityLog.ShopID = Conversions.ToInteger(array3[num10]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePriceAtShop").ToUpper(), "False".ToUpper(), TextCompare: true) == 0)
							{
								UtilityDAL.BuildSQLLogForWebstore(shopBasedProductPrice.ActivityLog, sqlTransaction);
							}
							shopBasedProductPrice.ActivityLog.FormAction = "Delete";
							shopBasedProductPrice.ActivityLog.LogRef = array2[num7] + "-" + array3[num10];
							shopBasedProductPrice.ActivityLog.RefType = "Item ID-Shop ID";
							UtilityDAL.BuildActivityLog(shopBasedProductPrice.ActivityLog, sqlTransaction);
							num10++;
						}
						num7++;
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

	public DataTable GetShopProductPriceData(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT dbo.tblDefProductPriceShopBased.Shop_product_price_id [Shop product price ID], dbo.tblDefProductPriceShopBased.Shop_id [Shop ID], dbo.tblDefProductPriceShopBased.Item_id [Item ID],  dbo.tblDefProductPriceShopBased.Price [Price], dbo.tblDefProductPriceShopBased.Last_updated [Last Udpated],dbo.tblDefProducts.item_name [Product Name]  FROM  dbo.tblProductItem INNER JOIN  dbo.tblDefProductPriceShopBased ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPriceShopBased.Item_id INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id where 1=0";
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
			dataTable.Columns.Add("Shop Product Price ID", typeof(int));
			dataTable.Columns.Add("Shop ID", typeof(int));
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

	public DataTable GetProducts(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT tblDefProductPriceShopBased.Shop_product_price_id AS [Shop Product Price ID], tblDefProductPriceShopBased.Shop_id AS [Shop ID],  tblDefProductPriceShopBased.Item_id AS [Item ID], '' AS [Product Code], tblDefProducts.item_name AS [Product Name], tblProductItem.avg_cost_price as Cost,  tblDefProductPrice.product_price as RPrice,tblDefProductPriceShopBased.Price, tblDefProductPriceShopBased.Last_updated AS [Last update]  FROM  tblProductItem INNER JOIN  tblDefProductPriceShopBased ON tblProductItem.Product_Item_ID = tblDefProductPriceShopBased.Item_id INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  WHERE(1 = 0)";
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

	public DataTable LoadSelectedProducts(string strCondition = "")
	{
		try
		{
			string text = "SELECT     TOP (100) PERCENT dbo.tblProductItem.Product_Item_ID AS [Item ID],   ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? (text + " CASE WHEN dbo.tblDefLineItems.IsAssortmentEnabled = 1 THEN dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code ELSE dbo.tblDefProducts.Product_number END AS [Product Code],  ") : (text + "dbo.tblDefProducts.Product_number AS [Product Code],"));
			text = text + "dbo.tblDefProducts.item_name AS [Product Name], tblProductItem.avg_cost_price as Cost, IsNull(Product_Price, 0) as RPrice , getdate() as [Last update] FROM dbo.tblProductItem  INNER JOIN   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN  dbo.tblDefLineItems ON dbo.tblDefLineItems.Line_Item_ID = dbo.tblDefProducts.Line_Item_ID  INNER JOIN dbo.tblDefSizes  ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  INNER JOIN dbo.tblDefCombinitions ON   dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id  INNER JOIN dbo.tblDefProductPrice  ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  WHERE     (dbo.tblDefProducts.status = 1)  and " + strCondition + " order by [Item ID]";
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

	public DataTable LoadExistingArticlesPrices(string strCondition = "")
	{
		try
		{
			string text = " SELECT tblDefProductPriceShopBased.Shop_product_price_id AS [Shop Product Price ID],  tblDefProductPriceShopBased.Shop_id AS [Shop ID], tblProductItem.Product_Item_ID AS [Item ID], ";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToString().ToUpper(), "TRUE", TextCompare: true) != 0) ? (text + " CASE WHEN tblDefLineItems.IsAssortmentEnabled = 1 THEN tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_number END AS [Product Code],  ") : (text + " tblDefProducts.Product_number AS [Product Code],  "));
			text = text + " tblDefProducts.item_name AS [Product Name], tblProductItem.avg_cost_price as Cost, tblDefProductPriceTemp.product_price as [Retail Price],tblDefProductPriceShopBased.Price, tblDefProductPriceShopBased.Last_updated AS [Last update],   tblDefShops.shop_code AS [Shop Code]  FROM tblDefShops INNER JOIN  tblDefProductPriceShopBased ON tblDefShops.shop_id = tblDefProductPriceShopBased.Shop_id INNER JOIN  tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID  INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ON  tblDefProductPriceShopBased.Item_id = tblProductItem.Product_Item_ID INNER JOIN  (SELECT tblDefProductPrice.product_price_id, tblDefProductPrice.product_price, tblDefProductPrice.start_date, tblDefProductPrice.end_date,  tblDefProductPrice.readonly, tblDefProductPrice.product_item_id FROM (SELECT product_item_id, MAX(product_price_id) AS Product_Price_ID  FROM tblDefProductPrice WHERE (CONVERT(varchar, start_date, 111) <= GETDATE()) GROUP BY product_item_id) AS Price INNER JOIN  tblDefProductPrice ON Price.Product_Price_ID = tblDefProductPrice.product_price_id) AS tblDefProductPriceTemp ON tblProductItem.Product_Item_ID = tblDefProductPriceTemp.product_item_id  " + strCondition + "  ORDER BY [Item ID], [Shop ID]";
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

	public DataTable LoadExistingArticlesPricesNested(string strCondition = "")
	{
		try
		{
			string text = " SELECT tblDefNestedProductPriceShopBased.Shop_product_price_id AS [Shop Product Price ID],  tblDefNestedProductPriceShopBased.Shop_id AS [Shop ID], tblProductItem.Product_Item_ID AS [Item ID], tblDefNestedProductPriceShopBased.Nested_ID as [Nested ID],   ";
			text += "  CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Parent Product Code], ";
			text = text + " tblDefProducts.item_name AS [Parent Product Name], tbldefProductAlternateBarcode.barcode [Nested Code] ,  isnull(tbldefProductAlternateBarcode.Unit,'') as [Nested Name], tblDefProductPriceTemp.price as [NestedRetail Price],   tbldefProductAlternateBarcode.Qty as [Pack Size],  tblDefNestedProductPriceShopBased.Price, tblDefNestedProductPriceShopBased.Last_updated AS [Last update],   tblDefShops.shop_code AS [Shop Code]  FROM tblDefShops INNER JOIN  tblDefNestedProductPriceShopBased ON tblDefShops.shop_id = tblDefNestedProductPriceShopBased.Shop_id INNER JOIN  tblProductItem INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tbldefProductAlternateBarcode on tbldefProductAlternateBarcode.Product_Item_ID = tblProductItem.Product_Item_ID Inner Join tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID  INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ON  tblDefNestedProductPriceShopBased.Item_id = tblProductItem.Product_Item_ID AND tblDefNestedProductPriceShopBased.Nested_ID = tbldefProductAlternateBarcode.AlternateBarcode_ID AND  tblDefNestedProductPriceShopBased.Item_id = tbldefProductAlternateBarcode.Product_item_id INNER JOIN  (SELECT tblDefproductAlternateBarcodePrice.alternatebarcodeprice_id, tblDefproductAlternateBarcodePrice.price, tblDefproductAlternateBarcodePrice.start_date, tblDefproductAlternateBarcodePrice.end_date,  tblDefproductAlternateBarcodePrice.alternatebarcode_ID FROM (SELECT alternatebarcode_ID, MAX(alternatebarcodeprice_id) AS Product_Price_ID  FROM tblDefproductAlternateBarcodePrice WHERE (CONVERT(varchar, start_date, 111) <= GETDATE()) GROUP BY alternatebarcode_ID) AS Price INNER JOIN  tblDefproductAlternateBarcodePrice ON Price.Product_Price_ID = tblDefproductAlternateBarcodePrice.alternatebarcodeprice_id) AS tblDefProductPriceTemp ON tbldefProductAlternateBarcode.alternatebarcode_ID = tblDefProductPriceTemp.alternatebarcode_ID  " + strCondition + "  ORDER BY [Nested ID],[Item ID], [Shop ID] ";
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

	public DataTable LoadShopsbasedPrices(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblDefProductPriceShopBased.Shop_id [Shop ID], dbo.tblDefProductPriceShopBased.Price [Price],  dbo.tblDefProductPriceShopBased.Item_id [Item ID], dbo.tblDefShops.shop_code [Shop Code]  FROM         dbo.tblDefProductPriceShopBased INNER JOIN  dbo.tblDefShops ON dbo.tblDefProductPriceShopBased.Shop_id = dbo.tblDefShops.shop_id " + strCondition + "  ORDER BY [Item ID], [Shop ID]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ShopPrices");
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

	public DataTable LoadShopsbasedPricesNested(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblDefNestedProductPriceShopBased.Shop_id [Shop ID], dbo.tblDefNestedProductPriceShopBased.Price [Price],  dbo.tblDefNestedProductPriceShopBased.Item_id [Item ID], dbo.tblDefShops.shop_code [Shop Code], Nested_ID [Nested ID]  FROM         dbo.tblDefNestedProductPriceShopBased INNER JOIN  dbo.tblDefShops ON dbo.tblDefNestedProductPriceShopBased.Shop_id = dbo.tblDefShops.shop_id " + strCondition + "  ORDER BY [Item ID], [Shop ID]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ShopPrices");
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

	public double GetProductRetailPrice(string ItemId)
	{
		string empty = string.Empty;
		try
		{
			double result = 0.0;
			empty = " Select IsNull(Product_Price, 0) as RPrice From ( Select Product_Item_Id, Max(Product_Price_ID) Product_Price_ID From tblDefProductPrice  Where(Convert(varchar, tblDefProductPrice.start_date, 111) <= GETDATE())  Group By Product_Item_ID) Price, tblDefProductPrice  Where Price.Product_Price_ID = tblDefProductPrice.Product_Price_ID  AND tblDefProductPrice.Product_Item_Id = " + ItemId;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					result = Conversions.ToDouble(sqlDataReader["RPrice"]);
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetProductRetailPriceNested(string ItemId)
	{
		string empty = string.Empty;
		try
		{
			double result = 0.0;
			empty = " Select IsNull(Product_Price, 0) as RPrice From ( Select Product_Item_Id, Max(Product_Price_ID) Product_Price_ID From tblDefProductPrice  Where(Convert(varchar, tblDefProductPrice.start_date, 111) <= GETDATE())  Group By Product_Item_ID) Price, tblDefProductPrice  Where Price.Product_Price_ID = tblDefProductPrice.Product_Price_ID  AND tblDefProductPrice.Product_Item_Id = " + ItemId;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					result = Conversions.ToDouble(sqlDataReader["RPrice"]);
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetShopsExchangeRate(string Shop_ID)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		try
		{
			empty = "select tblCurrencyRates.Exchange_Rate,tblCurrencyRates.base_To_Currency from tblCurrencyRates  inner join tblShopConfiguration on tblCurrencyRates.Currency_ID = tblShopConfiguration.Config_Value   where tblCurrencyRates.End_Date is null and tblShopConfiguration.Config_name = 'Shop_Default_Currency'  and shop_id IN( " + Shop_ID + " )";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
