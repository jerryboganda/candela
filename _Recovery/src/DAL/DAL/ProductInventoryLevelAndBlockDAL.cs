using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ProductInventoryLevelAndBlockDAL
{
	[DebuggerNonUserCode]
	public ProductInventoryLevelAndBlockDAL()
	{
	}

	public bool IsValidateForSave(ProductInventoryLevelAndBlock objProductInventoryLevelAndBlock)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <param name="objProductInventoryLevelAndBlock"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(ProductInventoryLevelAndBlock objProductInventoryLevelAndBlock)
	{
		bool result = default(bool);
		return result;
	}

	public DataTable MakeSpreadSheet(DataTable objDt, int LineItemId)
	{
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy(), "[Line Item Id]=" + Conversions.ToString(LineItemId));
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "Shop";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "Product Code";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "Product Name";
				dataTable.Columns.Add(dataColumn);
				dataColumn = new DataColumn();
				dataColumn.DataType = typeof(string);
				dataColumn.ColumnName = "Color";
				dataTable.Columns.Add(dataColumn);
				foreach (DataRowView item in filterDataFromDataTable)
				{
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = item[3].ToString() + "-Min";
					dataTable.Columns.Add(dataColumn);
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = item[3].ToString() + "-Opt";
					dataTable.Columns.Add(dataColumn);
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = item[3].ToString() + "-Max";
					dataTable.Columns.Add(dataColumn);
					dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = item[3].ToString() + "-ROP";
					dataTable.Columns.Add(dataColumn);
				}
				int num = objDt.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string left = Conversions.ToString(objDt.Rows[num2]["Shop"]);
					string left2 = Conversions.ToString(objDt.Rows[num2]["Product_Code"]);
					string left3 = Conversions.ToString(objDt.Rows[num2]["Item_Name"]);
					string left4 = Conversions.ToString(objDt.Rows[num2]["ColorName"]);
					if (num2 == 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = RuntimeHelpers.GetObjectValue(objDt.Rows[num2]["Shop"]);
						dataRow[1] = RuntimeHelpers.GetObjectValue(objDt.Rows[num2]["Product_Code"]);
						dataRow[2] = RuntimeHelpers.GetObjectValue(objDt.Rows[num2]["Item_Name"]);
						dataRow[3] = RuntimeHelpers.GetObjectValue(objDt.Rows[num2]["ColorName"]);
						dataTable.Rows.InsertAt(dataRow, 0);
					}
					if (num2 > 0 && Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left, dataTable.Rows[0][0], TextCompare: true)), Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left2, dataTable.Rows[0][1], TextCompare: true))), Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left3, dataTable.Rows[0][2], TextCompare: true))), Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(left4, dataTable.Rows[0][3], TextCompare: true)))))
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = RuntimeHelpers.GetObjectValue(objDt.Rows[num2]["Shop"]);
						dataRow[1] = RuntimeHelpers.GetObjectValue(objDt.Rows[num2]["Product_Code"]);
						dataRow[2] = RuntimeHelpers.GetObjectValue(objDt.Rows[num2]["Item_Name"]);
						dataRow[3] = RuntimeHelpers.GetObjectValue(objDt.Rows[num2]["ColorName"]);
						dataTable.Rows.InsertAt(dataRow, 0);
					}
					int num5 = dataTable.Columns.Count - 1;
					int num6 = 4;
					while (true)
					{
						int num7 = num6;
						num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (Conversion.Val(dataTable.Rows[0][num6].ToString()) == 0.0)
						{
							dataTable.Rows[0][num6] = 0;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(objDt.Rows[num2]["SizeName"], "-Min"), dataTable.Columns[num6].ColumnName, TextCompare: true))
						{
							dataTable.Rows[0][num6] = Conversion.Val(dataTable.Rows[0][num6].ToString()) + Conversion.Val(objDt.Rows[num2]["Min"].ToString());
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(objDt.Rows[num2]["SizeName"], "-Opt"), dataTable.Columns[num6].ColumnName, TextCompare: true))
						{
							dataTable.Rows[0][num6] = Conversion.Val(dataTable.Rows[0][num6].ToString()) + Conversion.Val(objDt.Rows[num2]["Opt"].ToString());
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(objDt.Rows[num2]["SizeName"], "-Max"), dataTable.Columns[num6].ColumnName, TextCompare: true))
						{
							dataTable.Rows[0][num6] = Conversion.Val(dataTable.Rows[0][num6].ToString()) + Conversion.Val(objDt.Rows[num2]["Max"].ToString());
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(objDt.Rows[num2]["SizeName"], "-ROP"), dataTable.Columns[num6].ColumnName, TextCompare: true))
						{
							dataTable.Rows[0][num6] = Conversion.Val(dataTable.Rows[0][num6].ToString()) + Conversion.Val(objDt.Rows[num2]["ReorderPoint"].ToString());
						}
						num6++;
					}
					num2++;
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool Add(List<ProductInventoryLevelAndBlock> objLists)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			int num = 0;
			foreach (ProductInventoryLevelAndBlock objList in objLists)
			{
				num = checked(num + 1);
				string text = "0";
				bool result = false;
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"), out result);
				string text2;
				long RecrodAffected;
				if (!result)
				{
					text2 = "INSERT INTO tblDefProductInvLevelNBlock (shop_id, min_level, opt_level, max_level, Reorder_Point, product_item_id)  select tblDefShops.shop_id," + Conversions.ToString(Conversion.Val(objList.Min)) + "," + Conversions.ToString(Conversion.Val(objList.Opt)) + "," + Conversions.ToString(Conversion.Val(objList.Max)) + "," + Conversions.ToString(Conversion.Val(objList.Reorderpoint)) + " ,tblproductitem.product_item_id from tbldefshops, tblproductitem where Product_Item_ID not in ( select product_item_id from  tblDefProductInvLevelNBlock  where  product_item_id in (select product_item_id from tblProductItem where Product_ID in(" + objList.strProducts + ") and Size_ID in (" + objList.strSizes + ") and Combinition_id in (" + objList.strCombinations + ")) and  shop_id in(" + Conversions.ToString(objList.ShopID) + ")) and Product_ID in(" + objList.strProducts + ") and Size_ID in (" + objList.strSizes + ") and Combinition_id in (" + objList.strCombinations + ") and tbldefshops.shop_id in (" + Conversions.ToString(objList.ShopID) + ")";
					string commandText = text2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					objList.ActivityLog.SQLType = "INSERT";
					objList.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
					objList.ActivityLog.SQL = text2;
					UtilityDAL.BuildSQLLog(objList.ActivityLog, sqlTransaction);
				}
				else
				{
					text2 = "SELECT " + Conversions.ToString(objList.ShopID) + " AS shop_id, " + Conversions.ToString(Conversion.Val(objList.Min)) + " AS min_level, " + Conversions.ToString(Conversion.Val(objList.Opt)) + " AS opt_level, " + Conversions.ToString(Conversion.Val(objList.Max)) + " AS max_level, " + Conversions.ToString(Conversion.Val(objList.Reorderpoint)) + " AS ReOrder_Point, Product_Item_ID  FROM tblProductItem WHERE (Product_ID IN (" + objList.strProducts + ")) AND (Size_ID IN (" + objList.strSizes + ")) AND (Combinition_id IN (" + objList.strCombinations + ")) ";
					text2 = "SELECT " + Conversions.ToString(objList.ShopID) + " AS shop_id, " + Conversions.ToString(Conversion.Val(objList.Min)) + " AS min_level, " + Conversions.ToString(Conversion.Val(objList.Opt)) + " AS opt_level, " + Conversions.ToString(Conversion.Val(objList.Max)) + " AS max_level, " + Conversions.ToString(Conversion.Val(objList.Reorderpoint)) + " AS ReOrder_Point, Product_Item_ID  FROM tblProductItem WHERE (Product_ID IN (" + objList.strProducts + "))";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: true) == 0)
					{
						text2 = text2 + " AND (Size_ID IN (" + objList.strSizes + ")) AND (Combinition_id IN (" + objList.strCombinations + "))  ";
					}
					DataTable dataTable = new DALReports().GetDataTable(text2, sqlTransaction);
					text2 = "SELECT shop_id, min_level, opt_level, max_level, ReOrder_Point, Product_Item_ID  FROM tblDefProductInvLevelNBlock WHERE (shop_id IN (" + Conversions.ToString(objList.ShopID) + "))";
					DataTable dataTable2 = new DALReports().GetDataTable(text2, sqlTransaction);
					DataTable dataTable3 = dataTable.Copy();
					string text3 = "";
					string text4 = "";
					string text5 = "";
					foreach (DataRow row2 in dataTable2.Rows)
					{
						DataRow[] array = dataTable3.Select("Product_Item_ID = " + row2["Product_Item_ID"].ToString());
						DataRow[] array2 = array;
						foreach (DataRow row in array2)
						{
							text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "0", TextCompare: true) != 0) ? (text + ", " + row2["Product_Item_ID"].ToString()) : row2["Product_Item_ID"].ToString());
							text4 = "Declare @i int   select @i = isnull(max(product_inventory_id),0) +1 from tblDefProductInvLevelNBlock INSERT INTO tblDefProductInvLevelNBlock  (product_inventory_id, shop_id,MIN_level,opt_level,max_level,Product_item_id,reOrder_point)   VALUES   (@i, '" + array[0]["Shop_ID"].ToString() + "','" + Conversions.ToString(Conversion.Val(array[0]["Min_level"].ToString())) + "','" + array[0]["Opt_level"].ToString() + "','" + array[0]["Max_Level"].ToString() + "','" + array[0]["Product_Item_id"].ToString() + "','" + array[0]["Reorder_point"].ToString() + "') ";
							text5 = "update tblDefProductInvLevelNBlock set min_level=" + Conversions.ToString(Conversion.Val(array[0]["Min_level"].ToString())) + ", opt_level=" + array[0]["Opt_level"].ToString() + ", max_level=" + array[0]["Max_Level"].ToString() + ", Reorder_Point = " + array[0]["Reorder_point"].ToString() + "";
							text5 = text5 + " where  product_item_id =" + array[0]["Product_Item_id"].ToString() + " and  shop_id = " + array[0]["Shop_ID"].ToString() + "";
							text3 = "if exists (SELECT * FROM tblDefProductInvLevelNBlock tpi WHERE tpi.shop_id ='" + array[0]["Shop_ID"].ToString() + "' AND tpi.Product_Item_ID='" + array[0]["Product_Item_id"].ToString() + "') Begin " + text5 + " End else Begin  " + text4 + " End ";
							objList.ActivityLog.SQLType = "UPDATE";
							objList.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
							objList.ActivityLog.SQL = text3;
							objList.ActivityLog.ShopID = objList.ShopID;
							UtilityDAL.BuildSQLLog(objList.ActivityLog, sqlTransaction);
							dataTable3.Rows.Remove(row);
						}
					}
					SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
					sqlBulkCopy.BatchSize = 1;
					sqlBulkCopy.BulkCopyTimeout = 90000;
					sqlBulkCopy.DestinationTableName = "tblDefProductInvLevelNBlock";
					sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
					sqlBulkCopy.ColumnMappings.Add("min_level", "min_level");
					sqlBulkCopy.ColumnMappings.Add("opt_level", "opt_level");
					sqlBulkCopy.ColumnMappings.Add("max_level", "max_level");
					sqlBulkCopy.ColumnMappings.Add("ReOrder_Point", "ReOrder_Point");
					sqlBulkCopy.ColumnMappings.Add("product_item_id", "Product_Item_ID");
					sqlBulkCopy.WriteToServer(dataTable3);
				}
				if (num == objLists.Count)
				{
					objList.ActivityLog.FormAction = "Save";
					UtilityDAL.BuildActivityLog(objList.ActivityLog, sqlTransaction);
				}
				text2 = "update tblDefProductInvLevelNBlock set min_level=" + Conversions.ToString(Conversion.Val(objList.Min)) + ", opt_level=" + Conversions.ToString(Conversion.Val(objList.Opt)) + ", max_level=" + Conversions.ToString(Conversion.Val(objList.Max)) + ", Reorder_Point = " + Conversions.ToString(Conversion.Val(objList.Reorderpoint)) + "";
				text2 = text2 + " where  product_item_id in (" + text + ") and  shop_id in(" + Conversions.ToString(objList.ShopID) + ")";
				string commandText2 = text2;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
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
	/// <param name="objLists"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(List<ProductInventoryLevelAndBlock> objLists)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmProductInventoryLevelAndBlock", objLists.Count, "Updating Modified Rows");
				int num = 0;
				foreach (ProductInventoryLevelAndBlock objList in objLists)
				{
					num++;
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					string text;
					long RecrodAffected;
					if (objList.ProductInventoryId == 0)
					{
						text = "insert into tblDefProductInvLevelNBlock(Shop_id,min_level,opt_level,max_level,Product_item_id,Reorder_point)  Values(" + Conversions.ToString(objList.ShopID) + "," + objList.Min + "," + Conversions.ToString(objList.Opt) + "," + objList.Max + "," + Conversions.ToString(objList.Product_Item_id) + "," + Conversions.ToString(objList.Reorderpoint) + ")";
						string commandText = text;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
						continue;
					}
					text = " update tblDefProductInvLevelNBlock set min_level=" + Conversions.ToString(Conversion.Val(objList.Min)) + ", opt_level=" + Conversions.ToString(Conversion.Val(objList.Opt)) + ", max_level=" + Conversions.ToString(Conversion.Val(objList.Max)) + " , Reorder_point = " + Conversions.ToString(Conversion.Val(objList.Reorderpoint)) + "";
					text = text + " where  product_inventory_id = '" + Conversions.ToString(objList.ProductInventoryId) + "'";
					string commandText2 = text;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
					objList.ActivityLog.SQLType = "Update";
					objList.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
					string text2 = "Declare @i int   select @i = isnull(max(product_inventory_id),0) +1 from tblDefProductInvLevelNBlock INSERT INTO tblDefProductInvLevelNBlock  (product_inventory_id, shop_id,MIN_level,opt_level,max_level,block_status,block_date,block_comments,Product_item_id,reOrder_point)   VALUES   (@i, '" + Conversions.ToString(objList.ShopID) + "','" + Conversions.ToString(Conversion.Val(objList.Min)) + "','" + Conversions.ToString(objList.Opt) + "','" + objList.Max + "',NULL,NULL,NULL,'" + Conversions.ToString(objList.Product_Item_id) + "','" + Conversions.ToString(objList.Reorderpoint) + "') ";
					string sQL = "if exists (SELECT * FROM tblDefProductInvLevelNBlock tpi WHERE tpi.shop_id ='" + Conversions.ToString(objList.ShopID) + "' AND tpi.Product_Item_ID='" + Conversions.ToString(objList.Product_Item_id) + "') Begin " + text + " End else Begin  " + text2 + " End ";
					objList.ActivityLog.SQL = sQL;
					objList.ActivityLog.ShopID = objList.ShopID;
					UtilityDAL.BuildSQLLog(objList.ActivityLog, sqlTransaction);
				}
				sqlTransaction.Commit();
				Application.DoEvents();
				Application.DoEvents();
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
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

	public bool Deleted(ProductInventoryLevelAndBlock objProductInventoryLevelAndBlock)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetRecords(string Sql)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = Sql;
			sqlCommand.Connection = connection;
			sqlCommand.CommandTimeout = 500;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			DataTable dataTable = new DataTable("GetRecords");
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

	public bool AddReorderNew(List<ProductInventoryLevelAndBlock> objLists, DataTable dt = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmAutoReorderLevel", objLists.Count, "Updating Modified Rows");
		checked
		{
			try
			{
				string strSql = "select POS_code from tblcomputerlist where computer_Name = '" + Environment.MachineName + "'";
				DataRow dataRow = new DALReports().ReturnDataRow(strSql, sqlTransaction);
				string text = default(string);
				if (dataRow != null)
				{
					text = dataRow[0].ToString();
				}
				int num = Conversions.ToInteger(objLists[0].DesnShopID.ToString());
				strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[tblTempInvLevel]') and OBJECTPROPERTY(id, N'IsUserTable') = 1 ";
				DataRow dataRow2 = new DALReports().ReturnDataRow(strSql, sqlTransaction);
				long RecrodAffected;
				if (dataRow2 == null)
				{
					strSql = "    CREATE TABLE [dbo].[tblTempInvLevel] (";
					strSql += "    [Product_Item_ID] [Int] NULL ,";
					strSql += "    [Shop_ID] [Int] NULL ,";
					strSql += "     [POS_Code] [nvarchar] (50) NULL ,";
					strSql += "    ) ON [PRIMARY]";
					Convert.ToInt16(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)));
				}
				else
				{
					strSql = "DELETE FROM tblTempInvLevel where shop_id = " + objLists[0].DesnShopID + " and pos_Code = '" + text + "' ";
					string commandText = strSql;
					RecrodAffected = 0L;
					Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				}
				DataTable dataTable = dt.Clone();
				int num2 = dataTable.Columns.Count - 1;
				while (true)
				{
					int num3 = num2;
					int num4 = 0;
					if (num3 < num4)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(dataTable.Columns[num2].Caption), "PRODUCT_ITEM_ID", TextCompare: true) != 0)
					{
						dataTable.Columns.RemoveAt(num2);
					}
					num2 += -1;
				}
				DataColumn column = new DataColumn("Shop_Id", typeof(int));
				DataColumn column2 = new DataColumn("POS_Code", typeof(string));
				dataTable.Columns.Add(column);
				dataTable.Columns.Add(column2);
				dataTable.Merge(dt, preserveChanges: false, MissingSchemaAction.Ignore);
				dataTable.Columns[1].Expression = objLists[0].DesnShopID.ToString();
				dataTable.Columns[2].Expression = "'" + text + "'";
				SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlTransaction.Connection, SqlBulkCopyOptions.Default, sqlTransaction);
				sqlBulkCopy.ColumnMappings.Add("Product_Item_ID", 0);
				sqlBulkCopy.ColumnMappings.Add("Shop_Id", 1);
				sqlBulkCopy.ColumnMappings.Add("Pos_Code", 2);
				sqlBulkCopy.DestinationTableName = "tblTempInvLevel";
				sqlBulkCopy.BulkCopyTimeout = 90000;
				sqlBulkCopy.WriteToServer(dataTable);
				strSql = "delete B from tblDefProductInvLevelNBlock B inner join tblTempInvLevel T on b.Product_Item_ID = t.Product_Item_ID and b.shop_id = t.shop_id where T.Pos_Code ='" + text + "'";
				string commandText2 = strSql;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				strSql = "DELETE FROM tblTempInvLevel where shop_id = " + objLists[0].DesnShopID + " and pos_Code = '" + text + "'  ";
				string commandText3 = strSql;
				RecrodAffected = 0L;
				Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
				if (!dt.Columns.Contains("Shop_ID"))
				{
					dt.Columns.Add(new DataColumn
					{
						ColumnName = "Shop_ID",
						DataType = typeof(int),
						Expression = objLists[0].DesnShopID.ToString()
					});
				}
				SqlBulkCopy sqlBulkCopy2 = new SqlBulkCopy(sqlTransaction.Connection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
				sqlBulkCopy2.ColumnMappings.Add("product_item_id", "Product_Item_ID");
				sqlBulkCopy2.ColumnMappings.Add("Shop_ID", "shop_id");
				sqlBulkCopy2.ColumnMappings.Add("New_Min", "min_level");
				sqlBulkCopy2.ColumnMappings.Add("New_Opt", "opt_level");
				sqlBulkCopy2.ColumnMappings.Add("New_Max", "max_level");
				sqlBulkCopy2.DestinationTableName = "tblDefProductInvLevelNBlock";
				sqlBulkCopy2.BulkCopyTimeout = 90000;
				sqlBulkCopy2.BatchSize = 1;
				sqlBulkCopy2.WriteToServer(dt);
				int num5 = 0;
				sqlTransaction.Commit();
				Application.DoEvents();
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
				Application.DoEvents();
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
			}
		}
	}

	public bool AddReorder(List<ProductInventoryLevelAndBlock> objLists)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmAutoReorderLevel", objLists.Count, "Updating Modified Rows");
		checked
		{
			try
			{
				int num = 0;
				foreach (ProductInventoryLevelAndBlock objList in objLists)
				{
					num++;
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					bool result = false;
					bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"), out result);
					string commandText = "if exists (SELECT * FROM tblDefProductInvLevelNBlock tpi WHERE tpi.shop_id ='" + Conversions.ToString(objList.DesnShopID) + "' AND tpi.Product_Item_ID='" + Conversions.ToString(objList.Product_Item_id) + "') SELECT 1 else select 0";
					bool flag = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null))) != 0;
					if (flag)
					{
						commandText = " Update tblDefProductInvLevelNBlock         SET min_level = '" + Conversions.ToString(Conversion.Val(objList.Min)) + "',opt_level ='" + Conversions.ToString(objList.Opt) + "',max_level = '" + objList.Max + "'       WHERE(Product_Item_ID =  '" + Conversions.ToString(objList.Product_Item_id) + "' and  shop_id = '" + Conversions.ToString(objList.DesnShopID) + "' )";
						string commandText2 = commandText;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
						objList.ActivityLog.SQL = commandText;
						objList.ActivityLog.SQLType = "UPDATE";
					}
					else
					{
						commandText = " INSERT INTO tblDefProductInvLevelNBlock  (shop_id,MIN_level,opt_level,max_level,block_status,block_date,block_comments,Product_item_id,reOrder_point)   VALUES   ('" + Conversions.ToString(objList.DesnShopID) + "','" + Conversions.ToString(Conversion.Val(objList.Min)) + "','" + Conversions.ToString(objList.Opt) + "','" + objList.Max + "',NULL,NULL,NULL,'" + Conversions.ToString(objList.Product_Item_id) + "','" + Conversions.ToString(objList.Reorderpoint) + "')  Select Ident_Current('TblDefShops')";
						string commandText3 = commandText;
						long RecrodAffected = 0L;
						int num2 = Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
						commandText = " INSERT INTO tblDefProductInvLevelNBlock  (product_inventory_id,shop_id,MIN_level,opt_level,max_level,block_status,block_date,block_comments,Product_item_id,reOrder_point)   VALUES   ('" + Conversions.ToString(num2) + "','" + Conversions.ToString(objList.DesnShopID) + "','" + Conversions.ToString(Conversion.Val(objList.Min)) + "','" + Conversions.ToString(objList.Opt) + "','" + objList.Max + "',NULL,NULL,NULL,'" + Conversions.ToString(objList.Product_Item_id) + "','" + Conversions.ToString(objList.Reorderpoint) + "') ";
						objList.ActivityLog.SQL = commandText;
						objList.ActivityLog.SQLType = "INSERT";
					}
					objList.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
					objList.ActivityLog.ShopID = objList.DesnShopID;
					if (flag)
					{
						string text = "Declare @i int   select @i = isnull(max(product_inventory_id),0) +1 from tblDefProductInvLevelNBlock INSERT INTO tblDefProductInvLevelNBlock  (product_inventory_id, shop_id,MIN_level,opt_level,max_level,block_status,block_date,block_comments,Product_item_id,reOrder_point)   VALUES   (@i, '" + Conversions.ToString(objList.DesnShopID) + "','" + Conversions.ToString(Conversion.Val(objList.Min)) + "','" + Conversions.ToString(objList.Opt) + "','" + objList.Max + "',NULL,NULL,NULL,'" + Conversions.ToString(objList.Product_Item_id) + "','" + Conversions.ToString(objList.Reorderpoint) + "') ";
						string sQL = "if exists (SELECT * FROM tblDefProductInvLevelNBlock tpi WHERE tpi.shop_id ='" + Conversions.ToString(objList.DesnShopID) + "' AND tpi.Product_Item_ID='" + Conversions.ToString(objList.Product_Item_id) + "') Begin " + commandText + " End else Begin  " + text + " End ";
						objList.ActivityLog.SQL = sQL;
						UtilityDAL.BuildSQLLog(objList.ActivityLog, sqlTransaction);
					}
					if (num == objLists.Count)
					{
						objList.ActivityLog.FormAction = "Save";
						UtilityDAL.BuildActivityLog(objList.ActivityLog, sqlTransaction);
					}
				}
				sqlTransaction.Commit();
				Application.DoEvents();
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
				Application.DoEvents();
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
			}
		}
	}

	public bool AddProdInvLevelLog(DefProductInventoryLevelLog ObjModelLog)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result;
		try
		{
			string text = "";
			text = "insert into tblDefProductInvLevelLog(sqlStatement,fromDate,toDate,sourceShopInfo,destinationShopInfo,noOfDays,filterType,CopyMinToMax,USerId) values ('" + ObjModelLog.SqlStatement.Replace("'", "''") + "', '" + ObjModelLog.FromDate.ToString("yyyy-MM-dd") + "', '" + ObjModelLog.ToDate.ToString("yyyy-MM-dd") + "', '" + ObjModelLog.SourceShopInfo.Replace("'", "''") + "', '" + ObjModelLog.DestinationShopInfo.Replace("'", "''") + "', '" + ObjModelLog.NoOfDays + "', '" + ObjModelLog.FilterType + "','" + ObjModelLog.CopyMinToMax + "', " + Conversions.ToString(ObjModelLog.UserId) + ")";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
			sqlTransaction.Commit();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
		return result;
	}

	public bool Save(DataTable dt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		ActivityLog activityLog = new ActivityLog();
		try
		{
			DataView dataView = new DataView(dt);
			DataTable dataTable = dataView.ToTable("Selected", false, "shop_id");
			string text = "";
			foreach (DataRow row in dataTable.Rows)
			{
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", row["shop_id"])) : Conversions.ToString(row["shop_id"]));
			}
			string strSql = "SELECT shop_id, min_level, opt_level, max_level, ReOrder_Point, Product_Item_ID  FROM tblDefProductInvLevelNBlock WHERE (shop_id IN (" + text + "))";
			DataTable dataTable2 = new DALReports().GetDataTable(strSql, sqlTransaction);
			object obj = dt.Copy();
			string text2 = "";
			string text3 = "";
			string text4 = "";
			bool[] array4;
			foreach (DataRow row2 in dataTable2.Rows)
			{
				DataRow[] array = (DataRow[])NewLateBinding.LateGet(obj, null, "Select", new object[1] { "Product_Item_ID = " + row2["Product_Item_ID"].ToString() + "And shop_id = " + row2["shop_id"].ToString() }, null, null, null);
				DataRow[] array2 = array;
				for (int i = 0; i < array2.Length; i = checked(i + 1))
				{
					DataRow dataRow3 = array2[i];
					text3 = "Declare @i int   select @i = isnull(max(product_inventory_id),0) +1 from tblDefProductInvLevelNBlock INSERT INTO tblDefProductInvLevelNBlock  (product_inventory_id, shop_id,MIN_level,opt_level,max_level,Product_item_id,reOrder_point)   VALUES   (@i, '" + array[0]["Shop_ID"].ToString() + "','" + Conversions.ToString(Conversion.Val(array[0]["Min_level"].ToString())) + "','" + array[0]["Opt_level"].ToString() + "','" + array[0]["Max_Level"].ToString() + "','" + array[0]["Product_Item_id"].ToString() + "','" + array[0]["Reorder_point"].ToString() + "') ";
					text4 = "update tblDefProductInvLevelNBlock set min_level=" + Conversions.ToString(Conversion.Val(array[0]["Min_level"].ToString())) + ", opt_level=" + array[0]["Opt_level"].ToString() + ", max_level=" + array[0]["Max_Level"].ToString() + ", Reorder_Point = " + array[0]["Reorder_point"].ToString() + "";
					text4 = text4 + " where  product_item_id =" + array[0]["Product_Item_id"].ToString() + " and  shop_id = " + array[0]["Shop_ID"].ToString() + "";
					text2 = "if exists (SELECT * FROM tblDefProductInvLevelNBlock tpi WHERE tpi.shop_id ='" + array[0]["Shop_ID"].ToString() + "' AND tpi.Product_Item_ID='" + array[0]["Product_Item_id"].ToString() + "') Begin " + text4 + " End else Begin  " + text3 + " End ";
					string commandText = text2;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					activityLog.SQLType = "UPDATE";
					activityLog.TableName = "tblDefProductInvLevelNBlock";
					activityLog.SQL = text2;
					activityLog.ShopID = Conversions.ToInteger(array[0]["Shop_ID"].ToString());
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					object instance = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
					object[] array3 = new object[1] { dataRow3 };
					object[] arguments = array3;
					array4 = new bool[1] { true };
					NewLateBinding.LateCall(instance, null, "Remove", arguments, null, null, array4, IgnoreReturn: true);
					if (array4[0])
					{
						dataRow3 = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(DataRow));
					}
				}
			}
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
			sqlBulkCopy.BatchSize = 1;
			sqlBulkCopy.BulkCopyTimeout = 90000;
			sqlBulkCopy.DestinationTableName = "tblDefProductInvLevelNBlock";
			sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
			sqlBulkCopy.ColumnMappings.Add("min_level", "min_level");
			sqlBulkCopy.ColumnMappings.Add("opt_level", "opt_level");
			sqlBulkCopy.ColumnMappings.Add("max_level", "max_level");
			sqlBulkCopy.ColumnMappings.Add("ReOrder_Point", "ReOrder_Point");
			sqlBulkCopy.ColumnMappings.Add("product_item_id", "Product_Item_ID");
			object[] array5 = new object[1] { RuntimeHelpers.GetObjectValue(obj) };
			object[] arguments2 = array5;
			array4 = new bool[1] { true };
			NewLateBinding.LateCall(sqlBulkCopy, null, "WriteToServer", arguments2, null, null, array4, IgnoreReturn: true);
			if (array4[0])
			{
				obj = RuntimeHelpers.GetObjectValue(array5[0]);
			}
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
