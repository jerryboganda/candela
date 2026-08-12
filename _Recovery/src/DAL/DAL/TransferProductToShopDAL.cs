using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class TransferProductToShopDAL
{
	[DebuggerNonUserCode]
	public TransferProductToShopDAL()
	{
	}

	public double Add(TransferProductToShop objTPS)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			double result = Add(objTPS, sqlTransaction);
			sqlTransaction.Commit();
			return result;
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

	public double Add(TransferProductToShop objTPS, SqlTransaction trans)
	{
		Application.DoEvents();
		Application.DoEvents();
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmTransferProudctToShop", objTPS.ProductItems.Count, "Inserting Product in Shop");
		frmProgressBar_Dynamic2.Show();
		checked
		{
			try
			{
				int shopID = objTPS.ShopID;
				double num2 = default(double);
				foreach (ProductItem productItem in objTPS.ProductItems)
				{
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					string strSql = "Select * from tblShopProductInventory Where shop_ID=" + Conversions.ToString(shopID) + " And Product_Item_ID=" + Conversions.ToString(productItem.ProductItemID);
					DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
					if (dataRow == null)
					{
						bool flag = false;
						try
						{
							flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						if (!flag)
						{
							strSql = "Insert Into tblShopProductInventory (shop_id,quantity,Product_Item_ID,closing_inv) Values (" + Conversions.ToString(shopID) + ",0," + Conversions.ToString(productItem.ProductItemID) + ",0)";
						}
						else
						{
							long num = new DALReports().GetMaxID("tblShopProductInventory", "shop_inventory_id", shopID, trans);
							strSql = "Insert Into tblShopProductInventory (shop_inventory_id , shop_id,quantity,Product_Item_ID,closing_inv) Values (" + Conversions.ToString(num) + " ,  " + Conversions.ToString(shopID) + ",0," + Conversions.ToString(productItem.ProductItemID) + ",0)";
						}
						SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null);
						strSql = "IF NOT EXISTS(SELECT * FROM tblShopProductInventory WHERE Product_Item_Id = " + Conversions.ToString(productItem.ProductItemID) + " AND Shop_Id = " + Conversions.ToString(shopID) + ") BEGIN " + strSql + " END";
						num2++;
						objTPS.ActivityLog.SQLType = "INSERT";
						objTPS.ActivityLog.TableName = "tblShopProductInventory";
						objTPS.ShopID = shopID;
						objTPS.ActivityLog.SQL = strSql;
						UtilityDAL.BuildSQLLog(objTPS.ActivityLog, trans);
					}
				}
				frmProgressBar_Dynamic2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
				objTPS.ActivityLog.FormAction = "Save";
				objTPS.ActivityLog.LogRef = Conversions.ToString(objTPS.ShopID);
				objTPS.ActivityLog.RefType = "Shop ID";
				UtilityDAL.BuildActivityLog(objTPS.ActivityLog, trans);
				return num2;
			}
			catch (SqlException ex3)
			{
				ProjectData.SetProjectError(ex3);
				SqlException ex4 = ex3;
				throw ex4;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
	}

	public double IsValidateForInsert(int ShopID, string Condition)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string strSql = "SELECT tblShopProductInventory.* FROM  tblDefProducts INNER JOIN dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id WHERE dbo.tblShopProductInventory.shop_id = " + Conversions.ToString(ShopID) + " And " + Condition;
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			return dataTable.Rows.Count;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
