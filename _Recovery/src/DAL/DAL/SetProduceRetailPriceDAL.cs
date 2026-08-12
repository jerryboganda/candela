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
public class SetProduceRetailPriceDAL
{
	[DebuggerNonUserCode]
	public SetProduceRetailPriceDAL()
	{
	}

	public bool IsValidateForSave(Area objArea)
	{
		bool result = default(bool);
		return result;
	}

	public bool IsValidateForDelete(Area objArea)
	{
		bool result = default(bool);
		return result;
	}

	public bool IsValidNewPrice(int product_item_id, string Action, DateTime newDate)
	{
		try
		{
			int num = 0;
			int num2;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Action, "Save", TextCompare: true) == 0)
			{
				string commandText = "SELECT COUNT(*) FROM tblDefProductPrice  WHERE product_item_id =" + Conversions.ToString(product_item_id) + " AND Convert(datetime,'" + Strings.Format(newDate, "dd-MMM-yyyy") + "',108)  <= start_date  ";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				commandText = " select count(*) from tblDefProductPrice  WHERE product_item_id =" + Conversions.ToString(product_item_id) + "and end_date IS NULL ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			}
			else
			{
				string commandText = "SELECT COUNT(*) FROM tblDefProductPrice  WHERE product_item_id =" + Conversions.ToString(product_item_id) + " AND Convert(datetime,'" + Strings.Format(newDate, "dd-MMM-yyyy") + "',108)  <= start_date   AND END_DATE IS Not NULL";
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			}
			if (num2 > 0)
			{
				throw new Exception("Start date of new price should be greater than Start Date of old price");
			}
			if (num > 1)
			{
				throw new Exception("Multiple null end dates exists against a Product.");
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

	public bool Add(List<SetProductRetailPrice> objPrice)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmProductRetailPriceChange", objPrice.Count, "Saving Retail Price");
				frmProgressBar_Dynamic2.PB.Maximum = objPrice.Count;
				Application.DoEvents();
				frmProgressBar_Dynamic2.lblStatus.Text = "Saving Retail Price";
				Application.DoEvents();
				string empty = string.Empty;
				foreach (SetProductRetailPrice item in objPrice)
				{
					if (item.Price != 0.0)
					{
						empty = "Update tblDefProductPrice set End_Date = '" + item.StartDate.AddDays(-1.0).ToString("yyyy-MM-dd") + "',syncdate=getdate() where product_item_id = " + Conversions.ToString(item.ProductItemID) + " and end_date is null ";
						string commandText = empty;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						item.ActivityLog.SQLType = "UPDATE";
						item.ActivityLog.TableName = "tblDefProductPrice";
						item.ActivityLog.SQL = empty;
						item.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
						empty = "update tbldefproductprice set end_date = '" + item.StartDate.AddDays(-1.0).ToString("yyyy-mm-dd hh:mm:ss tt") + "' where product_item_id = " + Conversions.ToString(item.ProductItemID) + " and end_date is null and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
						item.ActivityLog.SQLType = "UPDATE";
						item.ActivityLog.TableName = "tblDefProductPrice";
						item.ActivityLog.SQL = empty;
						item.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						empty = "Insert Into tblDefProductPrice(Product_Price , RRP , start_date , product_item_id,SyncDate) values(" + Conversions.ToString(item.Price) + "," + Conversions.ToString(item.RRP) + " , '" + item.StartDate.ToString("yyyy-MM-dd") + "', " + Conversions.ToString(item.ProductItemID) + ",getdate()) select ident_Current('tblDefProductPrice')";
						long num = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
						empty = "Insert Into tblDefProductPrice(Product_Price_ID , Product_Price , RRP , start_date , product_item_id,SyncDate) values(" + Conversions.ToString(num) + ",  " + Conversions.ToString(item.Price) + " , " + Conversions.ToString(item.RRP) + " , '" + item.StartDate.ToString("yyyy-MM-dd") + "' , " + Conversions.ToString(item.ProductItemID) + ",getdate())";
						item.ActivityLog.SQLType = "INSERT";
						item.ActivityLog.TableName = "tblDefProductPrice";
						item.ActivityLog.SQL = empty;
						item.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
						empty = "insert into tbldefproductprice(product_price_id , product_price , start_date , end_date,  product_item_id,candela_client_id) values(" + Conversions.ToString(num) + ",  " + Conversions.ToString(item.Price) + " , '" + item.StartDate.ToString("yyyy-mm-dd hh:mm:ss tt") + "' , null , " + Conversions.ToString(item.ProductItemID) + ", " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
						item.ActivityLog.SQLType = "INSERT";
						item.ActivityLog.TableName = "tblDefProductPrice";
						item.ActivityLog.SQL = empty;
						item.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						empty = " select max(end_date) from tblDefProductPrice  WHERE product_item_id =" + Conversions.ToString(item.ProductItemID) + "";
						string value = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
						empty = " select start_date from tblDefProductPrice  WHERE product_item_id =" + Conversions.ToString(item.ProductItemID) + "and end_date IS NULL ";
						string value2 = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
						DateTime dateTime = Convert.ToDateTime(value2);
						DateTime dateTime2 = Convert.ToDateTime(value);
						int num2 = 0;
						TimeSpan timeSpan = dateTime - dateTime2;
						if ((DateTime.Compare(dateTime2, dateTime) == 0) | (timeSpan.Days > 1))
						{
							throw new Exception("Date can't be same or date diff can't be greater then 1.");
						}
						empty = " select count(*) from tblDefProductPrice  WHERE product_item_id =" + Conversions.ToString(item.ProductItemID) + "and end_date IS NULL ";
						num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
						if (num2 > 1)
						{
							throw new Exception("There is already a null end date");
						}
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
				}
				objPrice[0].ActivityLog.FormAction = "Save";
				objPrice[0].ActivityLog.LogRef = objPrice[0].ProductItemID + "," + objPrice[0].ProductCode.ToString();
				objPrice[0].ActivityLog.RefType = "Product Item ID , Product Code";
				UtilityDAL.BuildActivityLog(objPrice[0].ActivityLog, sqlTransaction);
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
				frmProgressBar_Dynamic2.Dispose();
			}
		}
	}

	public bool Update(List<SetProductRetailPrice> objPrice)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmProductRetailPriceChange", objPrice.Count, "Updating Retail Price");
				frmProgressBar_Dynamic2.PB.Maximum = objPrice.Count;
				Application.DoEvents();
				frmProgressBar_Dynamic2.lblStatus.Text = "Updating Retail Price";
				Application.DoEvents();
				string empty = string.Empty;
				Application.DoEvents();
				Application.DoEvents();
				foreach (SetProductRetailPrice item in objPrice)
				{
					if (item.Price != 0.0)
					{
						empty = "UPDATE tblDefProductPrice SET  product_price  = " + Conversions.ToString(item.Price) + " ,RRP = " + Conversions.ToString(item.RRP) + ",syncdate=getdate() WHERE product_item_id = " + Conversions.ToString(item.ProductItemID) + " AND end_date IS NULL";
						string commandText = empty;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
						item.ActivityLog.SQLType = "UPDATE";
						item.ActivityLog.TableName = "TblDefProductPrice";
						item.ActivityLog.SQL = empty;
						item.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
						empty = "update tbldefproductprice set  product_price  = " + Conversions.ToString(item.Price) + " ,RRP = " + Conversions.ToString(item.RRP) + ",syncdate=getdate() where product_item_id = " + Conversions.ToString(item.ProductItemID) + " and end_date is null and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
						item.ActivityLog.SQLType = "UPDATE";
						item.ActivityLog.TableName = "TblDefProductPrice";
						item.ActivityLog.SQL = empty;
						item.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
				}
				objPrice[0].ActivityLog.FormAction = "Update";
				objPrice[0].ActivityLog.LogRef = objPrice[0].ProductItemID + "," + objPrice[0].ProductCode.ToString();
				objPrice[0].ActivityLog.RefType = "Product Item ID, Product Code";
				UtilityDAL.BuildActivityLog(objPrice[0].ActivityLog, sqlTransaction);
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
				frmProgressBar_Dynamic2.Dispose();
			}
		}
	}
}
