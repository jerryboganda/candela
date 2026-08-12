using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class GRNPostingDAL
{
	private StringBuilder strZeroCost;

	private frmProgressBar_Dynamic frmPrgBar;

	public GRNPostingDAL()
	{
		strZeroCost = new StringBuilder();
		frmPrgBar = new frmProgressBar_Dynamic();
	}

	public static DataTable GetAllPostedGRNs(bool CompanyOwned = true)
	{
		string strSql = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) != 0) ? "SELECT GRN_CostPosting_ID [Posting No.], Posting_Timestamp [Transaction Date], UserName [User], Posting_Date [Posting Date] FROM tblGRNPosting where posting_for= 1 order by GRN_CostPosting_ID desc" : ((!CompanyOwned) ? "SELECT GRN_CostPosting_ID [Posting No.], Posting_Timestamp [Transaction Date], UserName [User], Posting_Date [Posting Date] FROM tblGRNPosting where posting_for= 0 order by GRN_CostPosting_ID desc" : "SELECT GRN_CostPosting_ID [Posting No.], Posting_Timestamp [Transaction Date], UserName [User], Posting_Date [Posting Date] FROM tblGRNPosting where posting_for= 1 order by GRN_CostPosting_ID desc"));
		DataTable dataTable = new DataTable();
		return new DALReports().GetDataTable(strSql);
	}

	public static string GetLastPostingDate(bool CompanyOwned = true)
	{
		string strSql = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) != 0) ? "SELECT case when (MIN(invoice_date) is null) then (SELECT config_value [LastPostingDate] from tblRCMSConfiguration where config_name ='BUSINESS_START_DATE') else MIN(invoice_date) end [Invoice Date] from tblSupplierinvoice" : ((!CompanyOwned) ? "SELECT case when (MIN(invoice_date) is null) then (SELECT config_value [LastPostingDate] from tblRCMSConfiguration where config_name ='BUSINESS_START_DATE') else MIN(invoice_date) end [Invoice Date] from tblSupplierinvoice where shop_id not in (select shop_id from tbldefshops where ownership = 2)" : "SELECT case when (MIN(invoice_date) is null) then (SELECT config_value [LastPostingDate] from tblRCMSConfiguration where config_name ='BUSINESS_START_DATE') else MIN(invoice_date) end [Invoice Date] from tblSupplierinvoice where shop_id not in (select shop_id from tbldefshops where ownership = 1)"));
		DataTable dataTable = new DataTable();
		dataTable = new DALReports().GetDataTable(strSql);
		return dataTable.Rows[0][0].ToString();
	}

	public static DataTable GetPostingNumber()
	{
		string strSql = "SELECT ident_current('tblGRNPosting') ";
		DataTable dataTable = new DataTable();
		return new DALReports().GetDataTable(strSql);
	}

	public bool Save(GRNPosting mobjModel)
	{
		checked
		{
			try
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				string text = "False";
				try
				{
					text = global::Utility.Utility.GetSystemConfigurationValue("ManageGRNPostingatShop");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					text = "False";
					ProjectData.ClearProjectError();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
				{
					if (!mobjModel.CompanyOwned)
					{
						string strSql = "Select shop_id from tbldefshops where ownership = 1";
						DataTable dataTable = new DALReports().GetDataTable(strSql, sqlTransaction);
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							int num = dataTable.Rows.Count - 1;
							int num2 = 0;
							while (true)
							{
								int num3 = num2;
								int num4 = num;
								if (num3 <= num4)
								{
									if (!PostGRN(mobjModel, sqlTransaction, Conversions.ToInteger(dataTable.Rows[num2]["shop_id"])))
									{
										return false;
									}
									num2++;
									continue;
								}
								break;
							}
						}
					}
					else if (!PostGRN(mobjModel, sqlTransaction))
					{
						return false;
					}
				}
				else if (!PostGRN(mobjModel, sqlTransaction))
				{
					return false;
				}
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblGRNPosting (Posting_Timestamp, UserName,Posting_Date, Posting_For) Values ( '" + mobjModel.Posting_TimeStamp.ToString("yyyy-MM-dd HH:mm:ss"), "', '"), mobjModel.UserName), "', '"), mobjModel.Posting_Date.ToString("yyyy-MM-dd HH:mm:ss")), " ',"), Interaction.IIf(mobjModel.CompanyOwned, 1, 0)), ") "), " Select Ident_Current('tblGRNPosting')"));
				long num5 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblGRNPosting (GRN_CostPosting_ID, Posting_Timestamp, UserName,Posting_Date, Posting_For) Values (" + Conversions.ToString(num5), ",  '"), mobjModel.Posting_TimeStamp.ToString("yyyy-MM-dd HH:mm:ss")), "', '"), mobjModel.UserName), "', '"), mobjModel.Posting_Date.ToString("yyyy-MM-dd HH:mm:ss")), " ',"), Interaction.IIf(mobjModel.CompanyOwned, 1, 0)), ") "));
				string shopIds = GetShopIds(mobjModel, sqlTransaction);
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "INSERT";
				activityLog.TableName = "tblGRNPosting";
				activityLog.SQL = commandText;
				activityLog.ShopIDList = shopIds;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "True", TextCompare: true) == 0)
				{
					UtilityDAL.BuildSQLLogOnly(activityLog, sqlTransaction);
				}
				else
				{
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
				sqlTransaction.Commit();
				return true;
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

	public bool Delete(GRNPosting mobjModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DataTable dataTable = new DataTable();
			string text = "";
			string text2 = "False";
			try
			{
				text2 = global::Utility.Utility.GetSystemConfigurationValue("ManageGRNPostingatShop");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				text2 = "False";
				ProjectData.ClearProjectError();
			}
			long RecrodAffected;
			ActivityLog activityLog;
			if (DateTime.Compare(mobjModel.Last_Posting_Date, Conversions.ToDate("1900-01-01")) != 0 && mobjModel.CompanyOwned)
			{
				string strSql = "( SELECT t.Product_item_id,t.transaction_date, WeightedAvgCost FROM  (SELECT Product_item_id ,transaction_date, WeightedAvgCost,  ROW_NUMBER() OVER (PARTITION BY Product_item_id ORDER BY transaction_date desc) AS GroupOrder  FROM tblProductionInventory WHERE batch_type='Purchase'  and Product_item_id IS NOT NULL and transaction_date <= '" + mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "') T  WHERE  GroupOrder = 1  and product_item_id in  (SELECT t.Product_item_id FROM  (SELECT Product_item_id ,transaction_date, WeightedAvgCost,  ROW_NUMBER() OVER (PARTITION BY Product_item_id ORDER BY transaction_date desc) AS GroupOrder  FROM tblProductionInventory WHERE batch_type='Purchase' and  transaction_date >= '" + mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and  transaction_date <= '" + mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  and Product_item_id IS NOT NULL) T WHERE  GroupOrder = 1))";
				dataTable = new DALReports().GetDataTable(strSql, sqlTransaction);
				string shopIds = GetShopIds(mobjModel, sqlTransaction);
				foreach (DataRow row in dataTable.Rows)
				{
					strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblProductItem set Avg_Cost_Price=", row["WeightedAvgCost"]), " where Product_Item_ID="), row["Product_item_id"]), ""));
					string commandText = strSql;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
					activityLog = new ActivityLog();
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblproductItem";
					activityLog.SQL = strSql;
					activityLog.ShopIDList = shopIds;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "True", TextCompare: true) == 0)
					{
						UtilityDAL.BuildSQLLogOnly(activityLog, sqlTransaction);
					}
					else
					{
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					}
				}
			}
			string text3 = "DELETE FROM tblGRNPosting WHERE GRN_CostPosting_ID = ' " + Conversions.ToString(mobjModel.GRN_CostPosting_ID) + "'";
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text3, null, ref RecrodAffected));
			string shopIds2 = GetShopIds(mobjModel, sqlTransaction);
			activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tblGRNPosting";
			activityLog.SQL = text3;
			activityLog.ShopIDList = shopIds2;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "True", TextCompare: true) == 0)
			{
				UtilityDAL.BuildSQLLogOnly(activityLog, sqlTransaction);
			}
			else
			{
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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

	private bool PostGRN(GRNPosting mobjModel, SqlTransaction trans, int ShopID = 0)
	{
		string text = "";
		checked
		{
			try
			{
				DateTime last_Posting_Date = mobjModel.Last_Posting_Date;
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				GRNDAL gRNDAL = new GRNDAL();
				double num7 = 0.0;
				double num8 = 0.0;
				if (strZeroCost == null)
				{
					strZeroCost = new StringBuilder();
				}
				string text2 = "False";
				try
				{
					text2 = global::Utility.Utility.GetSystemConfigurationValue("ManageGRNPostingatShop");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					text2 = "False";
					ProjectData.ClearProjectError();
				}
				int num9 = 0;
				text = " Where (tblSupplierInvoice.invoice_no <> 'ClosingInv')  ";
				text += " AND  tblSupplierInvoice.GRNSource <> 'Sales' and tblSupplierInvoice.GRNSource <> 'AutoAssembly' and tblSupplierInvoice.GRNSource <> 'Merging Grns'";
				text = text + " AND  tblSupplierInvoice.invoice_date between '" + mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
				text += " AND tblSupplierInvoice.IsAssembly=0 ";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
				{
					text = ((!mobjModel.CompanyOwned) ? (text + " And tblSupplierInvoice.shop_id =  " + Conversions.ToString(ShopID)) : (text + " And tblSupplierInvoice.shop_id not in (select shop_id from tbldefshops where ownership = 1) "));
				}
				frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRNPosting", 100, "Getting GRNs for " + Strings.Format(last_Posting_Date, "dd-MMM-yyyy hh:mm:ss tt"));
				Application.DoEvents();
				Application.DoEvents();
				frmPrgBar.PB.Value += 5;
				DataTable dataTable = Get_GRN(trans, text);
				frmPrgBar.PB.Value += 5;
				frmPrgBar.PB.Value = 0;
				Application.DoEvents();
				Application.DoEvents();
				if (dataTable.Rows.Count > 0)
				{
					last_Posting_Date = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Invoice Date"]), "yyyy-MM-dd"));
					int num10 = (int)DateAndTime.DateDiff(DateInterval.Day, Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["invoice date"]), "yyyy-MM-dd")), Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataTable.Rows.Count - 1]["invoice date"]), "yyyy-MM-dd")));
					int num11 = 0;
					while (true)
					{
						int num12 = num11;
						int num13 = num10;
						if (num12 > num13)
						{
							break;
						}
						last_Posting_Date = DateAndTime.DateAdd(DateInterval.Day, num9, last_Posting_Date);
						num9 = 1;
						string strSql = "SP_Stock_for_GRNPosting '" + Strings.Format(last_Posting_Date, "yyyy-MM-dd") + "', 'GRN', " + Conversions.ToString(ShopID);
						DataTable dataTable2 = new DALReports().GetDataTable(strSql, trans);
						frmPrgBar.TotalRows = 10;
						frmPrgBar.PB.Maximum = 10;
						frmPrgBar.lblStatus.Text = "Executing SP for Stock for " + Strings.Format(last_Posting_Date, "dd-MMM-yyyy");
						Application.DoEvents();
						Application.DoEvents();
						frmPrgBar.PB.Value += 5;
						UniqueConstraint constraint = new UniqueConstraint("PID", dataTable2.Columns["Product_Item_ID"], isPrimaryKey: true);
						dataTable2.Constraints.Add(constraint);
						frmPrgBar.PB.Value += 5;
						frmPrgBar.PB.Value = 0;
						Application.DoEvents();
						Application.DoEvents();
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Invoice Date] >= '#" + Strings.Format(last_Posting_Date, "yyyy-MM-dd 00:00:00") + "#' and [Invoice Date] <= '#" + Strings.Format(last_Posting_Date, "yyyy-MM-dd 23:59:59") + "#'");
						DataTable dataTable3 = filterDataFromDataTable.ToTable();
						int num14 = dataTable3.Rows.Count - 1;
						int num15 = 0;
						while (true)
						{
							int num16 = num15;
							num13 = num14;
							if (num16 > num13)
							{
								break;
							}
							DataTable dataTable4 = Get_GRNDetail(Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"].ToString()), dataTable3.Rows[num15]["Batch No"].ToString(), trans);
							frmPrgBar.TotalRows = dataTable4.Rows.Count;
							frmPrgBar.PB.Maximum = dataTable4.Rows.Count;
							frmPrgBar.lblStatus.Text = "Updating GRN Cost for " + Strings.Format(last_Posting_Date, "dd-MMM-yyyy");
							string empty = string.Empty;
							int num17 = dataTable4.Rows.Count - 1;
							int num18 = 0;
							while (true)
							{
								int num19 = num18;
								num13 = num17;
								if (num19 > num13)
								{
									break;
								}
								Application.DoEvents();
								Application.DoEvents();
								frmPrgBar.PB.Value++;
								num7 = GetGRNQtySum(Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"].ToString()), Conversions.ToDate(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd hh:mm:ss tt")), Conversions.ToDate(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd 23:59:59")), Conversions.ToInteger(dataTable4.Rows[num18]["Product_Item_ID"]), trans, mobjModel.CompanyOwned);
								num8 = GetSaleQtySum(Conversions.ToDate(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd hh:mm:ss tt")), Conversions.ToDate(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd 23:59:59")), Conversions.ToInteger(dataTable4.Rows[num18]["Product_Item_ID"]), trans, mobjModel.CompanyOwned, Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"].ToString()));
								DataTable dataTable5;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
								{
									if (!mobjModel.CompanyOwned)
									{
										strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT top 1  WeightedAvgCost as Avg_Cost_Price FROM  tblProductionInventory  WHERE  transaction_date < '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd hh:mm:ss tt"), "' and   "), " (transaction_date =  (SELECT     MAX(transaction_date)  FROM   tblProductionInventory AS tblProductionInventory_1     "), " WHERE transaction_date < '"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd hh:mm:ss tt")), "' and batch_type='Purchase' and  Shop_ID = "), Conversions.ToString(ShopID)), " "), " and (Product_Item_ID = "), dataTable4.Rows[num18]["Product_Item_ID"]), ")  and Batch_type = 'Purchase')) "), " and (Product_Item_ID = "), dataTable4.Rows[num18]["Product_Item_ID"]), ") and shop_id =  "), ShopID));
										dataTable5 = new DALReports().GetDataTable(strSql, trans);
										if (dataTable5 != null)
										{
											if (dataTable5.Rows.Count == 0)
											{
												strSql = "Select 0 as Avg_Cost_Price ";
												dataTable5 = new DALReports().GetDataTable(strSql, trans);
											}
										}
										else
										{
											strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = ", dataTable4.Rows[num18]["Product_Item_ID"]), ") "));
											dataTable5 = new DALReports().GetDataTable(strSql, trans);
										}
									}
									else
									{
										strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = ", dataTable4.Rows[num18]["Product_Item_ID"]), ") "));
										dataTable5 = new DALReports().GetDataTable(strSql, trans);
									}
								}
								else
								{
									strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = ", dataTable4.Rows[num18]["Product_Item_ID"]), ") "));
									dataTable5 = new DALReports().GetDataTable(strSql, trans);
								}
								num = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable5.Rows[0]["Avg_Cost_Price"]));
								DataRow dataRow = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["Product_Item_ID"]));
								num2 = ((dataRow == null) ? 0.0 : Conversions.ToDouble(dataRow["AvailableQty"].ToString()));
								num3 = Conversions.ToDouble(dataTable4.Rows[num18]["Total Qty"]);
								Type typeFromHandle = typeof(Math);
								object[] array = new object[2];
								DataRow dataRow2 = dataTable4.Rows[num18];
								string columnName = "Rate";
								array[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
								array[1] = global::Utility.Utility.gintAmountRound;
								object[] array2 = array;
								bool[] array3 = new bool[2] { true, true };
								object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
								if (array3[0])
								{
									dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array2[0]);
								}
								if (array3[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
								}
								num4 = Conversions.ToDouble(value);
								double num20 = Conversions.ToDouble(dataTable4.Rows[num18]["FOC"]);
								num6 = num2 - num3 - num7 + num8;
								double num21 = Conversions.ToDouble(dataTable4.Rows[num18]["Qty/Unit"]);
								if (num6 < 0.0)
								{
									num6 = 0.0;
								}
								num4 /= num21;
								if ((num == 0.0 && Get_ItemCount(Conversions.ToInteger(dataTable4.Rows[num18]["Product_Item_ID"]), trans, mobjModel.CompanyOwned) <= 1) ? true : false)
								{
									num6 = 0.0;
								}
								num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num * num6 + (num3 - num20) * num4, Interaction.IIf(num6 + num3 == 0.0, 1, num6 + num3)));
								empty = string.Empty;
								empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("((((LastWeighteAvgCostOfSKU = " + Conversions.ToString(num), ") * (Old_Qty="), Conversions.ToString(num6)), ")) + ((NewQty="), Conversions.ToString(num3)), " - NewQtyFOC="), Conversions.ToString(num20)), ") * NewRate="), Conversions.ToString(num4)), ")) / "), "IIf(((Old_Qty= "), Conversions.ToString(num6)), " ) + NewQty ="), Conversions.ToString(num3)), ") = 0, 1, (((Old_Qty= "), Conversions.ToString(num6)), " ) + (NewQty= "), Conversions.ToString(num3)), "))))= "), Interaction.IIf(num6 + num3 == 0.0, 1, num6 + num3)), " )"));
								strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("UPDATE    tblProductItem  SET Avg_Cost_Price = " + Conversions.ToString(num5), " WHERE     (Product_Item_ID = "), dataTable4.Rows[num18]["Product_Item_ID"]), ")"));
								long RecrodAffected;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
								{
									if (mobjModel.CompanyOwned)
									{
										string commandText = strSql;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
									}
								}
								else
								{
									string commandText2 = strSql;
									RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
								}
								string shopIds = GetShopIds(mobjModel, trans);
								ActivityLog activityLog = new ActivityLog();
								activityLog.SQLType = "Update";
								activityLog.TableName = "tblProductItem";
								activityLog.SQL = strSql;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "False", TextCompare: true) == 0)
								{
									activityLog.ShopID = 0;
								}
								else if (mobjModel.CompanyOwned)
								{
									activityLog.ShopIDList = shopIds;
								}
								else
								{
									activityLog.ShopID = Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"]);
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "True", TextCompare: true) == 0)
								{
									UtilityDAL.BuildSQLLogOnly(activityLog, trans);
								}
								else
								{
									UtilityDAL.BuildSQLLog(activityLog, trans);
								}
								strSql = "Update tblProductionInventory set WeightedAvgCost = " + Conversions.ToString(num5) + "  ,  Old_Qty = " + Conversions.ToString(num6) + " , Posting_time  = '" + mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ,  Formula = '" + empty.ToString() + "'  ";
								strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strSql + " where  (batch_no = '", dataTable3.Rows[num15]["Batch No"]), "') and (product_item_id = '"), dataTable4.Rows[num18]["Product_Item_ID"]), "') and (shop_id = '"), dataTable3.Rows[num15]["Shop_ID"]), "')"), " AND batch_type = 'Purchase'"));
								string commandText3 = strSql;
								RecrodAffected = 0L;
								Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected));
								activityLog.SQLType = "Update";
								activityLog.TableName = "tblProductionInventory";
								activityLog.ShopID = Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"]);
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLog(activityLog, trans);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "False", TextCompare: true) == 0 && mobjModel.CompanyOwned && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_AutoupdatAssembly_CostPrice"), "True", TextCompare: true) == 0)
								{
									GRNDAL gRNDAL2 = new GRNDAL();
									gRNDAL2.AutoUpdate_AssemblyCost(Conversions.ToInteger(dataTable4.Rows[num18]["Product_Item_ID"]), trans);
								}
								num18++;
							}
							frmPrgBar.PB.Value = 0;
							Application.DoEvents();
							Application.DoEvents();
							num15++;
						}
						num11++;
					}
					frmPrgBar.Dispose();
				}
				frmPrgBar.Dispose();
				return true;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	private bool PostGRN_For_Franchise(GRNPosting mobjModel, SqlTransaction trans, int ShopID)
	{
		string text = "";
		checked
		{
			try
			{
				DateTime last_Posting_Date = mobjModel.Last_Posting_Date;
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				GRNDAL gRNDAL = new GRNDAL();
				double num7 = 0.0;
				double num8 = 0.0;
				if (strZeroCost == null)
				{
					strZeroCost = new StringBuilder();
				}
				int num9 = 0;
				text = " Where (tblSupplierInvoice.invoice_no <> 'ClosingInv')  ";
				text += " AND  tblSupplierInvoice.GRNSource <> 'Sales' and tblSupplierInvoice.GRNSource <> 'AutoAssembly' and tblSupplierInvoice.GRNSource <> 'Merging Grns'";
				text = text + " AND  tblSupplierInvoice.invoice_date between '" + mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "'";
				text += " AND tblSupplierInvoice.IsAssembly=0 ";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
				{
					text = ((!mobjModel.CompanyOwned) ? (text + " And tblSupplierInvoice.shop_id not in (select shop_id from tbldefshops where ownership = 2) ") : (text + " And tblSupplierInvoice.shop_id not in (select shop_id from tbldefshops where ownership = 1) "));
				}
				frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmGRNPosting", 100, "Getting GRNs for " + Strings.Format(last_Posting_Date, "dd-MMM-yyyy hh:mm:ss tt"));
				Application.DoEvents();
				Application.DoEvents();
				frmPrgBar.PB.Value += 5;
				DataTable dataTable = Get_GRN(trans, text);
				frmPrgBar.PB.Value += 5;
				frmPrgBar.PB.Value = 0;
				Application.DoEvents();
				Application.DoEvents();
				if (dataTable.Rows.Count > 0)
				{
					last_Posting_Date = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Invoice Date"]), "yyyy-MM-dd"));
					int num10 = (int)DateAndTime.DateDiff(DateInterval.Day, Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["invoice date"]), "yyyy-MM-dd")), Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[dataTable.Rows.Count - 1]["invoice date"]), "yyyy-MM-dd")));
					int num11 = 0;
					while (true)
					{
						int num12 = num11;
						int num13 = num10;
						if (num12 > num13)
						{
							break;
						}
						last_Posting_Date = DateAndTime.DateAdd(DateInterval.Day, num9, last_Posting_Date);
						num9 = 1;
						string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("SP_Stock_for_GRNPosting '" + Strings.Format(last_Posting_Date, "yyyy-MM-dd"), "', 'GRN', "), Interaction.IIf(mobjModel.CompanyOwned, 1, 2)), ""));
						DataTable dataTable2 = new DALReports().GetDataTable(strSql, trans);
						frmPrgBar.TotalRows = 10;
						frmPrgBar.PB.Maximum = 10;
						frmPrgBar.lblStatus.Text = "Executing SP for Stock for " + Strings.Format(last_Posting_Date, "dd-MMM-yyyy");
						Application.DoEvents();
						Application.DoEvents();
						frmPrgBar.PB.Value += 5;
						UniqueConstraint constraint = new UniqueConstraint("PID", dataTable2.Columns["Product_Item_ID"], isPrimaryKey: true);
						dataTable2.Constraints.Add(constraint);
						frmPrgBar.PB.Value += 5;
						frmPrgBar.PB.Value = 0;
						Application.DoEvents();
						Application.DoEvents();
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Invoice Date] >= '#" + Strings.Format(last_Posting_Date, "yyyy-MM-dd 00:00:00") + "#' and [Invoice Date] <= '#" + Strings.Format(last_Posting_Date, "yyyy-MM-dd 23:59:59") + "#'");
						DataTable dataTable3 = filterDataFromDataTable.ToTable();
						int num14 = dataTable3.Rows.Count - 1;
						int num15 = 0;
						while (true)
						{
							int num16 = num15;
							num13 = num14;
							if (num16 > num13)
							{
								break;
							}
							DataTable dataTable4 = Get_GRNDetail(Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"].ToString()), dataTable3.Rows[num15]["Batch No"].ToString(), trans);
							frmPrgBar.TotalRows = dataTable4.Rows.Count;
							frmPrgBar.PB.Maximum = dataTable4.Rows.Count;
							frmPrgBar.lblStatus.Text = "Updating GRN Cost for " + Strings.Format(last_Posting_Date, "dd-MMM-yyyy");
							string empty = string.Empty;
							int num17 = dataTable4.Rows.Count - 1;
							int num18 = 0;
							while (true)
							{
								int num19 = num18;
								num13 = num17;
								if (num19 > num13)
								{
									break;
								}
								Application.DoEvents();
								Application.DoEvents();
								frmPrgBar.PB.Value++;
								num7 = GetGRNQtySum(Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"].ToString()), Conversions.ToDate(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd hh:mm:ss tt")), Conversions.ToDate(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd 23:59:59")), Conversions.ToInteger(dataTable4.Rows[num18]["Product_Item_ID"]), trans, mobjModel.CompanyOwned);
								num8 = GetSaleQtySum(Conversions.ToDate(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd hh:mm:ss tt")), Conversions.ToDate(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["transaction_date"])).ToString("yyyy-MM-dd 23:59:59")), Conversions.ToInteger(dataTable4.Rows[num18]["Product_Item_ID"]), trans, mobjModel.CompanyOwned, Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"].ToString()));
								strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select Avg_Cost_Price from tblProductITem  WHERE (Product_Item_ID = ", dataTable4.Rows[num18]["Product_Item_ID"]), ") "));
								DataTable dataTable5 = new DALReports().GetDataTable(strSql, trans);
								num = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataTable5.Rows[0]["Avg_Cost_Price"]));
								DataRow dataRow = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(dataTable4.Rows[num18]["Product_Item_ID"]));
								num2 = ((dataRow == null) ? 0.0 : Conversions.ToDouble(dataRow["AvailableQty"].ToString()));
								num3 = Conversions.ToDouble(dataTable4.Rows[num18]["Total Qty"]);
								Type typeFromHandle = typeof(Math);
								object[] array = new object[2];
								DataRow dataRow2 = dataTable4.Rows[num18];
								string columnName = "Rate";
								array[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
								array[1] = global::Utility.Utility.gintAmountRound;
								object[] array2 = array;
								bool[] array3 = new bool[2] { true, true };
								object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
								if (array3[0])
								{
									dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array2[0]);
								}
								if (array3[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
								}
								num4 = Conversions.ToDouble(value);
								double num20 = Conversions.ToDouble(dataTable4.Rows[num18]["FOC"]);
								num6 = num2 - num3 - num7 + num8;
								double num21 = Conversions.ToDouble(dataTable4.Rows[num18]["Qty/Unit"]);
								if (num6 < 0.0)
								{
									num6 = 0.0;
								}
								num4 /= num21;
								if ((num == 0.0 && Get_ItemCount(Conversions.ToInteger(dataTable4.Rows[num18]["Product_Item_ID"]), trans, mobjModel.CompanyOwned) <= 1) ? true : false)
								{
									num6 = 0.0;
								}
								num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(num * num6 + (num3 - num20) * num4, Interaction.IIf(num6 + num3 == 0.0, 1, num6 + num3)));
								empty = string.Empty;
								empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("((((LastWeighteAvgCostOfSKU = " + Conversions.ToString(num), ") * (Old_Qty="), Conversions.ToString(num6)), ")) + ((NewQty="), Conversions.ToString(num3)), " - NewQtyFOC="), Conversions.ToString(num20)), ") * NewRate="), Conversions.ToString(num4)), ")) / "), "IIf(((Old_Qty= "), Conversions.ToString(num6)), " ) + NewQty ="), Conversions.ToString(num3)), ") = 0, 1, (((Old_Qty= "), Conversions.ToString(num6)), " ) + (NewQty= "), Conversions.ToString(num3)), "))))= "), Interaction.IIf(num6 + num3 == 0.0, 1, num6 + num3)), " )"));
								long RecrodAffected;
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
								{
									if (mobjModel.CompanyOwned)
									{
										strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("UPDATE    tblProductItem  SET Avg_Cost_Price = " + Conversions.ToString(num5), " WHERE     (Product_Item_ID = "), dataTable4.Rows[num18]["Product_Item_ID"]), ")"));
										string commandText = strSql;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
									}
								}
								else
								{
									strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("UPDATE    tblProductItem  SET Avg_Cost_Price = " + Conversions.ToString(num5), " WHERE     (Product_Item_ID = "), dataTable4.Rows[num18]["Product_Item_ID"]), ")"));
									string commandText2 = strSql;
									RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
								}
								string shopIds = GetShopIds(mobjModel, trans);
								ActivityLog activityLog = new ActivityLog();
								activityLog.SQLType = "Update";
								activityLog.TableName = "tblProductItem";
								activityLog.SQL = strSql;
								activityLog.ShopIDList = shopIds;
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strSql = "Update tblProductionInventory set WeightedAvgCost = " + Conversions.ToString(num5) + "  ,  Old_Qty = " + Conversions.ToString(num6) + " , Posting_time  = '" + mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' ,  Formula = '" + empty.ToString() + "'  ";
								strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(strSql + " where  (batch_no = '", dataTable3.Rows[num15]["Batch No"]), "') and (product_item_id = '"), dataTable4.Rows[num18]["Product_Item_ID"]), "') and (shop_id = '"), dataTable3.Rows[num15]["Shop_ID"]), "')"), " AND batch_type = 'Purchase'"));
								string commandText3 = strSql;
								RecrodAffected = 0L;
								Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected));
								activityLog.SQLType = "Update";
								activityLog.TableName = "tblProductionInventory";
								activityLog.ShopID = Conversions.ToInteger(dataTable3.Rows[num15]["Shop_ID"]);
								activityLog.SQL = strSql;
								UtilityDAL.BuildSQLLog(activityLog, trans);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_AutoupdatAssembly_CostPrice"), "True", TextCompare: true) == 0)
								{
									GRNDAL gRNDAL2 = new GRNDAL();
									gRNDAL2.AutoUpdate_AssemblyCost(Conversions.ToInteger(dataTable4.Rows[num18]["Product_Item_ID"]), trans);
								}
								num18++;
							}
							frmPrgBar.PB.Value = 0;
							Application.DoEvents();
							Application.DoEvents();
							num15++;
						}
						num11++;
					}
					frmPrgBar.Dispose();
				}
				frmPrgBar.Dispose();
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private static bool GRNPosting(DataTable dt)
	{
		GRNDAL gRNDAL = new GRNDAL();
		checked
		{
			int num = dt.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataTable dataTable = gRNDAL.RetrieveRecord(Conversions.ToInteger(dt.Rows[num2]["Shop_ID"].ToString()), Conversions.ToDouble(dt.Rows[num2]["Batch No"].ToString()));
				num2++;
			}
			bool result = default(bool);
			return result;
		}
	}

	private DataTable Get_GRNDetail(int Shop_ID, string Batch_No, SqlTransaction trans)
	{
		string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" dbo.tblDefProducts.Product_number ", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "", "+ '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code")));
		string strSql = "SELECT     dbo.tblProductionInventory.Product_Item_ID,dbo.tblProductionInventory.transaction_date, dbo.tblDefProducts.product_id,                        " + text + " AS Product,                        dbo.tblDefProducts.item_name AS [Product Name], dbo.tblDefSizes.field_code AS [Size], dbo.tblDefCombinitions.field_name AS Color,                       isNULL(dbo.tblProductionInventory.Purchase_Unit, 'Pcs') AS Unit, dbo.tblDefProductPrice.product_price AS [R Price],                        isNULL(dbo.tblProductionInventory.Purchase_factor, 1) AS [Qty/Unit],                        dbo.tblDefProductPrice.product_price * isNULL(dbo.tblProductionInventory.Purchase_factor, 1) AS [RP Unit],                        dbo.tblProductionInventory.Gross_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0)  AS Rate,                       dbo.tblProductionInventory.Product_distcount AS [Disc%],                        dbo.tblProductionInventory.Product_Discount_amount   AS [Disc Amt],                       dbo.tblProductionInventory.Sale_Tax AS [ST%],                        dbo.tblProductionInventory.Sale_Tax_Amount   AS [ST Amt],                        (dbo.tblProductionInventory.Gross_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) AS [N Rate],                        IsNULL(Total_Expanse_PerUnit, 0 ) as [Other Cost] ,                        ( (dbo.tblProductionInventory.Gross_Unit_Price - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)) + IsNULL(Total_Expanse_PerUnit, 0 ) ) as [Net Cost PU],  1 AS [Order Qty],                        0 AS [Received Qty], 1 AS [Balance Qty], isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) AS [Pack Qty],                        (isNULL(dbo.tblProductionInventory.Purchase_qty, dbo.tblProductionInventory.transfer_quantity) * (isNULL(dbo.tblProductionInventory.Gross_Unit_Price, 0) - isNULL(dbo.tblProductionInventory.Product_Discount_amount, 0) +  isNULL(dbo.tblProductionInventory.Sale_Tax_Amount, 0)))                        AS [Total Amt], dbo.tblProductionInventory.Product_Sampling AS Sampling, dbo.tblProductionInventory.Product_scheme AS Scheme,                        Isnull(dbo.tblProductionInventory.Product_Sampling,0) + Isnull(dbo.tblProductionInventory.Product_scheme,0) AS FOC,                                               isNULL(dbo.tblProductionInventory.transfer_quantity,0) AS [Total Qty],                        tblProductionInventory.Product_Unit_Price  AS [Cost Price],                        dbo.tblProductionInventory.transfer_quantity AS [Unit Qty], dbo.tblProductionInventory.product_batch_no AS [Product Batch No],  Convert(varchar(10), dbo.tblProductionInventory.expiry_date, 103) AS [Expiry Date],  dbo.tblProductionInventory.comments AS Comments, 'Delete' AS [Delete],                        dbo.tblProductionInventory.product_ref_no AS [FOC Qty], dbo.tblDefProducts.Cost_Type AS [Product Cost Type],                        ISNULL(dbo.tblProductionInventory.Tax_At_Retail_Price, 0) AS [Tax At Retail Price], dbo.tblProductionInventory.pro_Weight AS [Count]  FROM         dbo.tblDefSizes INNER JOIN                       dbo.tblDefProducts INNER JOIN                       dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN                       dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id ON                        dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN                       dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID INNER JOIN                       dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  Inner join tblSupplierinvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no  WHERE     (dbo.tblDefProducts.status = 1) AND (dbo.tblProductionInventory.shop_id = '" + Conversions.ToString(Shop_ID) + "') AND (dbo.tblProductionInventory.Batch_No = '" + Batch_No + "') AND                        (dbo.tblDefProductPrice.end_date IS NULL) and tblproductioninventory.Batch_Type = 'Purchase'  and tblSupplierinvoice.GRNSource <> 'Sales' and tblSupplierinvoice.GRNSource <> 'AutoAssembly'  and tblSupplierinvoice.GRNSource <> 'Merging Grns'";
		return new DALReports().GetDataTable(strSql, trans);
	}

	private int Get_ItemCount(int Product_Item_ID, SqlTransaction trans, bool CompanyOwned)
	{
		int result;
		try
		{
			string text = "SELECT     count(Product_item_id)  FROM         dbo.tblProductionInventory Inner join tblSupplierinvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no  WHERE    tblSupplierinvoice.GRNSource <> 'Sales' and tblSupplierinvoice.GRNSource <> 'AutoAssembly' and tblSupplierinvoice.GRNSource <> 'Merging Grns'  and                         (dbo.tblProductionInventory.Product_item_id =" + Conversions.ToString(Product_Item_ID) + ") and tblproductioninventory.Batch_Type = 'Purchase'";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
			{
				text = ((!CompanyOwned) ? (text + " and tblSupplierinvoice.shop_id not in (select shop_id from tbldefshops where ownership = 2)") : (text + " and tblSupplierinvoice.shop_id not in (select shop_id from tbldefshops where ownership = 1)"));
			}
			DataRow dataRow = new DALReports().ReturnDataRow(text, trans);
			result = ((dataRow != null) ? Conversions.ToInteger(dataRow[0]) : 0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 1;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private DataTable Get_GRN(SqlTransaction trans, string strCondition = "", bool ForMasterRecord = false)
	{
		try
		{
			string text;
			SqlDataAdapter sqlDataAdapter;
			if (ForMasterRecord)
			{
				text = " SELECT tblSupplierInvoice.invoice_date AS [Invoice Date] FROM tblSupplierInvoice  " + strCondition + " order by  tblSupplierInvoice.invoice_date";
				sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				return new DALReports().GetDataTable(text, trans);
			}
			text = " SELECT     tblSupplierInvoice.invoice_id, tblSupplierInvoice.invoice_no AS [Invoice No], tblSupplierInvoice.invoice_date AS [Invoice Date], A.Qty AS [Qty],               tblSupplierInvoice.shop_id, tblSupplierInvoice.supplier_id, tblSupplierInvoice.invoice_amount AS [Amount], tblSupplierInvoice.payment_mode,               tblSupplierInvoice.due_date, tblSupplierInvoice.bill_no AS [Bill No], tblSupplierInvoice.bill_date AS [Bill Date], tblSupplierInvoice.batch_no AS [Batch No],               tblSupplierInvoice.adjustment_amount, tblSupplierAccounts.supp_account_id, tblSupplierInvoice.po_id AS [PO ID], tblSupplierInvoice.sales_tax,               tblSupplierInvoice.GRN_Comment,  tblSupplierAccounts.transaction_type               , tblSupplierInvoice.LoadingExp, tblSupplierInvoice.FreightExp, tblSupplierInvoice.OtherExp, IsAssembly  FROM         tblSupplierInvoice Left OUTER JOIN                   (SELECT     tblProductionInventory.shop_id, tblProductionInventory.Batch_No, SUM(transfer_quantity) AS Qty                     From tblProductionInventory Inner join tblSupplierinvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no  where tblProductionInventory.batch_Type  = 'Purchase'  and tblSupplierinvoice.GRNSource <> 'Sales' and tblSupplierinvoice.GRNSource <> 'AutoAssembly' and tblSupplierinvoice.GRNSource <> 'Merging Grns'  GROUP BY tblProductionInventory.shop_id, tblProductionInventory.Batch_No) A ON A.shop_id = tblSupplierInvoice.shop_id AND A.Batch_No = tblSupplierInvoice.batch_no LEFT OUTER JOIN               tblSupplierAccounts ON tblSupplierInvoice.invoice_id = tblSupplierAccounts.transaction_id AND               tblSupplierInvoice.shop_id = tblSupplierAccounts.shop_id AND tblSupplierAccounts.transaction_type = '" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "'  " + strCondition + " order by  tblSupplierInvoice.invoice_date, tblSupplierInvoice.invoice_id";
			sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			return new DALReports().GetDataTable(text, trans);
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

	public double GetGRNQtySum(int Shop_ID, DateTime transDate, DateTime postingDate, int ProductItemId, SqlTransaction trans, bool CompanyOwned)
	{
		try
		{
			string text = " SELECT sum( (ISNULL(tblProductionInventory.Product_Sampling, 0)    + ISNULL(tblProductionInventory.Product_scheme, 0)) / ISNULL(tblProductionInventory.Purchase_factor, 1)    + ISNULL(tblProductionInventory.transfer_quantity,0)) AS [Total Qty]  FROM    tblProductionInventory Inner join tblSupplierinvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no  Where 1=1 and  tblProductionInventory.Product_Item_ID = " + Conversions.ToString(ProductItemId) + " and tblSupplierinvoice.GRNSource <> 'Sales' and tblSupplierinvoice.GRNSource <> 'AutoAssembly' and tblSupplierinvoice.GRNSource <> 'Merging Grns'    and tblProductionInventory.Transaction_date  > '" + Strings.Format(transDate, "yyyy-MM-dd hh:mm:ss tt") + "' and   tblProductionInventory.Transaction_date < '" + Strings.Format(postingDate, "yyyy-MM-dd hh:mm:ss tt") + "' ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
			{
				text = ((!CompanyOwned) ? (text + " and tblProductionInventory.shop_id =" + Conversions.ToString(Shop_ID)) : (text + " and tblProductionInventory.shop_id not in (select shop_id from tbldefshops where ownership = 1)"));
			}
			DataTable dataTable = new DALReports().GetDataTable(text, trans);
			double result = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				result = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0][0].ToString(), "", TextCompare: true) == 0, 0, dataTable.Rows[0][0].ToString()));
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

	public double GetSaleQtySum(DateTime transDate, DateTime postingDate, int ProductItemId, SqlTransaction trans, bool CompanyOwned, int ShopID)
	{
		try
		{
			string text = " SELECT ISNULL(sum(Si.Qty), 0) AS [Total Qty]   FROM         tblSales S INNER JOIN  tblSaleslineitems Si ON S.Sale_id = Si.Sale_Id and S.Shop_Id= Si.Shop_id  Where 1=1 and Si.Product_item_id = " + Conversions.ToString(ProductItemId) + "  and S.Sale_date  > '" + Strings.Format(transDate, "yyyy-MM-dd hh:mm:ss tt") + "' and   S.Sale_date < '" + Strings.Format(postingDate, "yyyy-MM-dd hh:mm:ss tt") + "' ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) == 0)
			{
				text = ((!CompanyOwned) ? (text + " and S.shop_id  = " + Conversions.ToString(ShopID)) : (text + " and S.shop_id not in (select shop_id from tbldefshops where ownership = 1)"));
			}
			DataTable dataTable = new DALReports().GetDataTable(text, trans);
			double result = 0.0;
			if (dataTable.Rows.Count > 0)
			{
				result = Conversions.ToDouble(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0][0].ToString(), "", TextCompare: true) == 0, 0, dataTable.Rows[0][0].ToString()));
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

	public bool MergeGRNAndGRRs(GRNPosting mobjModel)
	{
		try
		{
			MergeGRNs(mobjModel);
			MergeGRRs(mobjModel);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
	}

	public void MergeGRNs(GRNPosting mobjModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		checked
		{
			try
			{
				string empty = string.Empty;
				object objectValue = RuntimeHelpers.GetObjectValue(new object());
				int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID"));
				frmDualProgressBar frmDualProgressBar2 = (frmDualProgressBar)global::Utility.Utility.ShowDualProgressBar_Dynamic("frmGRNPosting", 2, "Initializing....");
				string empty2 = string.Empty;
				sqlConnection.Open();
				if (num > 0)
				{
					empty = " select distinct shop_id  from tblsupplierinvoice  where isAssembly=1 AND  tblSupplierInvoice.invoice_date between '" + mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and supplier_id=" + Conversions.ToString(num) + " and (tblSupplierInvoice.GRNSource = 'AutoAssembly' or tblSupplierInvoice.GRNSource = 'Sales')";
					SqlTransaction sqlTransaction = default(SqlTransaction);
					DataTable dataTable = new DALReports().GetDataTable(empty, sqlTransaction);
					frmDualProgressBar2.PBMain.Maximum += dataTable.Rows.Count;
					frmDualProgressBar2.PBMain.Value++;
					frmDualProgressBar2.lblMain.Text = "Merging....";
					if (dataTable != null)
					{
						int num2 = dataTable.Rows.Count - 1;
						int num3 = 0;
						StreamWriter streamWriter = default(StreamWriter);
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							frmDualProgressBar2.PBMain.Value++;
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" SELECT distinct CONVERT(VARCHAR(10),invoice_date,110) from tblsupplierinvoice  where isAssembly=1 AND  tblSupplierInvoice.invoice_date between '" + mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt"), "' AND '"), mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt")), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTable.Rows[num3][0]), " and (tblSupplierInvoice.GRNSource = 'AutoAssembly' or tblSupplierInvoice.GRNSource = 'Sales') order by CONVERT(VARCHAR(10),invoice_date,110)"));
							DataTable dataTableWithExternalConnection = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
							if (num3 == 0)
							{
								try
								{
									streamWriter = (File.Exists(Application.StartupPath + "\\MergGRNInfo.txt") ? new StreamWriter(Application.StartupPath + "\\MergGRNInfo.txt", append: false) : new StreamWriter(Application.StartupPath + "\\MergGRNInfo.txt"));
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									MessageBox.Show("Create file manually at the following path " + Application.StartupPath + "\\MergGRNInfo.txt");
									ProjectData.ClearProjectError();
								}
							}
							DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select shop_name from tbldefshops where shop_id=", dataTable.Rows[num3][0]), "")));
							empty2 = "**********************************************************\r\n";
							empty2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty2, dataRow[0]), "\r\n"));
							empty2 += "**********************************************************\r\n";
							empty2 += "Invoice Date                       Merged Invoice No                       Type\r\n";
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2.ToString(), "", TextCompare: true) != 0)
							{
								streamWriter.Write(empty2.ToString());
								streamWriter.AutoFlush = true;
							}
							frmDualProgressBar2.PB.Maximum += dataTableWithExternalConnection.Rows.Count;
							int num6 = dataTableWithExternalConnection.Rows.Count - 1;
							int num7 = 0;
							while (true)
							{
								int num8 = num7;
								num5 = num6;
								if (num8 > num5)
								{
									break;
								}
								DateTime dateTime = Conversions.ToDate(dataTableWithExternalConnection.Rows[num7][0]);
								string empty3 = string.Empty;
								string empty4 = string.Empty;
								Application.DoEvents();
								Application.DoEvents();
								frmDualProgressBar2.PB.Value++;
								frmDualProgressBar2.lblStatus.Text = "Merging GRNs of " + dateTime.ToString("yyyy-MM-dd");
								if (dataTableWithExternalConnection.Rows.Count > 1)
								{
									if (num7 == 0)
									{
										empty3 = mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt");
										empty4 = dateTime.ToString("yyyy-MM-dd") + " 23:59:59 PM";
									}
									else if (num7 == dataTableWithExternalConnection.Rows.Count - 1)
									{
										empty3 = dateTime.ToString("yyyy-MM-dd") + " 00:00:00 AM";
										empty4 = mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt");
									}
									else
									{
										empty3 = dateTime.ToString("yyyy-MM-dd") + " 00:00:00 AM";
										empty4 = dateTime.ToString("yyyy-MM-dd") + " 23:59:59 PM";
									}
								}
								else
								{
									empty3 = mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt");
									empty4 = mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt");
								}
								empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select count(*) as cnt from tblsupplierinvoice where  isAssembly=1 AND  tblSupplierInvoice.invoice_date between '" + empty3, "' AND '"), empty4), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTable.Rows[num3][0]), " and (tblSupplierInvoice.GRNSource = 'AutoAssembly' or tblSupplierInvoice.GRNSource = 'Sales')"));
								int num9 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
								if (num9 > 1)
								{
									empty2 += "";
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" select max(invoice_id) as invocie_id  ,'' as invoice_no,Max(invoice_Date) as invoice_date,tblsupplierinvoice.shop_id,sum(invoice_amount) as invoice_amount  ,'Credit' as payment_mode,max(due_date) as 'due_Date','' as bill_no,max(bill_date) as bill_date,max(tblsupplierinvoice.batch_no) as batch_no,sum(adjustment_amount) as adjustment_amount,0 as po_id,0 as sales_tax,'' as GRN_comemnt  ,max(transaction_time) as transaction_time,0 as LoadingExp,0 as FreightExp,0 as OtherExp,1 as isAssembly,1 as 'Exchange_Rate','Merging Grns' as GRNSource,getDate() as GRN_insertion_date  from   tblsupplierinvoice     where  isAssembly=1 And    tblSupplierInvoice.invoice_date between '" + empty3, "' AND '"), empty4), "' and supplier_id="), Conversions.ToString(num)), " and tblsupplierinvoice.shop_id="), dataTable.Rows[num3][0]), "  and (tblSupplierInvoice.GRNSource = 'AutoAssembly' or tblSupplierInvoice.GRNSource = 'Sales') group by tblsupplierInvoice.shop_id"));
									DataTable dataTableWithExternalConnection2 = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select invoice_no from tblsupplierInvoice where batch_no=", dataTableWithExternalConnection2.Rows[0]["batch_no"]), " and shop_id="), dataTable.Rows[num3][0]), ""));
									string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
									empty = " if not exists (select * from sysobjects o where o.xtype in ('U') and o.id = object_ID(N'TempGRNMerging') )  Begin  create table TempGRNMerging (Product_Item_id int null, Transfer_Qty numeric(18,4) null, Production_Inv_ID int null)  End ";
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
									empty = " delete from TempGRNMerging ";
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" Insert into TempGRNMerging  select product_item_id,sum(transfer_quantity) as transfer_quantity   ,max(Production_inventory_id) as Production_inventory_id  from tblproductioninventory inner join    tblsupplierinvoice on tblsupplierInvoice.batch_no=tblproductioninventory.batch_no   and tblsupplierinvoice.shop_id=tblproductioninventory.shop_id    where  isAssembly=1 AND batch_type='Purchase' and tblSupplierInvoice.invoice_date between '" + empty3, "' AND '"), empty4), "'  "), " and supplier_id="), Conversions.ToString(num)), " and tblSupplierInvoice.shop_id="), dataTable.Rows[num3][0]), " "), " and (tblSupplierInvoice.GRNSource = 'AutoAssembly' or tblSupplierInvoice.GRNSource = 'Sales') "), " group by Product_item_id "));
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select GrnMerge.product_item_id, GrnMerge.Transfer_Qty as transfer_quantity, GrnMerge.Production_Inv_ID as Production_inventory_id  ,GrnMerge.Transfer_Qty as transfer_quantity , GrnMerge.Transfer_Qty/(case when isnull(product.pur_con_factor,0)=0 then 1 else product.pur_con_factor end) as Purchase_qty, price.product_price as Price, item.avg_cost_price as Product_Unit_Price  ,case when isnull(product.pur_con_factor,0)=0 then 1 else product.pur_con_factor end as Purchase_factor, item.avg_cost_price as Gross_Unit_Price   ,item.avg_cost_price as WeightedAvgCost, ", Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(" '", dataTableWithExternalConnection2.Rows[0]["invoice_date"]), "' as transaction_date,")), dataTable.Rows[num3][0]), " as shop_id,"), dataTableWithExternalConnection2.Rows[0]["batch_no"]), " as Batch_No,'Purchase' as Batch_type ,0 as Product_discount,0 as Product_Sampling,0 as Sale_Tax_amount,0 as Product_scheme,'' as Purchase_Unit,0 as Sale_Tax,0 as Pro_Weight, 0 as Total_Expanse_PerUnit,1 as Exchange_Rate "), " from TempGRNMerging GrnMerge inner join tbldefproductprice Price on GrnMerge.product_item_id = Price.product_item_id "), " inner join tblproductitem Item on Item.product_item_id = GrnMerge.product_item_id  "), " inner join tbldefproducts product on product.product_id = item.product_id "), " where Price.end_date Is null "));
									DataTable dataTableWithExternalConnection3 = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
									try
									{
										sqlTransaction = sqlConnection.BeginTransaction();
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("delete from tblProductionInventory where batch_no in (select batch_no from tblsupplierinvoice where  isAssembly=1 and (tblSupplierInvoice.GRNSource = 'AutoAssembly' or tblSupplierInvoice.GRNSource = 'Sales') AND  tblSupplierInvoice.invoice_date between '" + empty3, "' AND '"), empty4), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTable.Rows[num3][0]), ") and shop_id="), dataTable.Rows[num3][0]), "  AND batch_type='Purchase'"));
										SqlTransaction trans = sqlTransaction;
										string commandText = empty;
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("delete from tblsupplierinvoice where  isAssembly=1 and (tblSupplierInvoice.GRNSource = 'AutoAssembly' or tblSupplierInvoice.GRNSource = 'Sales') AND  tblSupplierInvoice.invoice_date between '" + empty3, "' AND '"), empty4), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTable.Rows[num3][0]), ""));
										SqlTransaction trans2 = sqlTransaction;
										string commandText2 = empty;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblsupplierinvoice(invoice_id,invoice_No,invoice_date,shop_id,supplier_id,invoice_amount,Payment_mode,due_date,bill_no,bill_date,batch_no,adjustment_amount,transaction_time,isAssembly,Exchange_rate,GRNSource,GRN_insertion_Date)  Values(", dataTableWithExternalConnection2.Rows[0]["invocie_id"]), ",'"), text), "','"), dataTableWithExternalConnection2.Rows[0]["invoice_date"]), "',"), dataTableWithExternalConnection2.Rows[0]["shop_id"]), ","), num), ","), dataTableWithExternalConnection2.Rows[0]["invoice_amount"]), ",'Credit','"), dataTableWithExternalConnection2.Rows[0]["due_date"]), "','"), dataTableWithExternalConnection2.Rows[0]["bill_no"]), "','"), dataTableWithExternalConnection2.Rows[0]["bill_date"]), "',"), dataTableWithExternalConnection2.Rows[0]["batch_no"]), ","), dataTableWithExternalConnection2.Rows[0]["adjustment_amount"]), ",'"), dataTableWithExternalConnection2.Rows[0]["transaction_time"]), "',"), dataTableWithExternalConnection2.Rows[0]["isAssembly"]), ","), dataTableWithExternalConnection2.Rows[0]["Exchange_rate"]), ",'"), dataTableWithExternalConnection2.Rows[0]["GRNSource"]), "',getDate())"));
										SqlTransaction trans3 = sqlTransaction;
										string commandText3 = empty;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
										using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlTransaction.Connection, SqlBulkCopyOptions.Default, sqlTransaction))
										{
											sqlBulkCopy.DestinationTableName = "tblProductionInventory";
											sqlBulkCopy.ColumnMappings.Add("Production_inventory_id", "production_inventory_id");
											sqlBulkCopy.ColumnMappings.Add("product_Item_ID", "Product_Item_ID");
											sqlBulkCopy.ColumnMappings.Add("transaction_date", "transaction_date");
											sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
											sqlBulkCopy.ColumnMappings.Add("transfer_quantity", "transfer_quantity");
											sqlBulkCopy.ColumnMappings.Add("Batch_No", "Batch_No");
											sqlBulkCopy.ColumnMappings.Add("Batch_type", "batch_type");
											sqlBulkCopy.ColumnMappings.Add("Price", "price");
											sqlBulkCopy.ColumnMappings.Add("Product_discount", "Product_distcount");
											sqlBulkCopy.ColumnMappings.Add("Product_Sampling", "Product_Sampling");
											sqlBulkCopy.ColumnMappings.Add("Sale_Tax_amount", "Sale_Tax_Amount");
											sqlBulkCopy.ColumnMappings.Add("Product_scheme", "Product_scheme");
											sqlBulkCopy.ColumnMappings.Add("Purchase_Unit", "Purchase_Unit");
											sqlBulkCopy.ColumnMappings.Add("Purchase_factor", "Purchase_factor");
											sqlBulkCopy.ColumnMappings.Add("Purchase_qty", "Purchase_qty");
											sqlBulkCopy.ColumnMappings.Add("Product_Unit_Price", "Product_Unit_Price");
											sqlBulkCopy.ColumnMappings.Add("Sale_Tax", "Sale_Tax");
											sqlBulkCopy.ColumnMappings.Add("Pro_Weight", "pro_Weight");
											sqlBulkCopy.ColumnMappings.Add("Gross_Unit_Price", "Gross_Unit_Price");
											sqlBulkCopy.ColumnMappings.Add("Total_Expanse_PerUnit", "Total_Expanse_PerUnit");
											sqlBulkCopy.ColumnMappings.Add("WeightedAvgCost", "WeightedAvgCost");
											sqlBulkCopy.ColumnMappings.Add("Exchange_Rate", "Exchange_Rate");
											sqlBulkCopy.WriteToServer(dataTableWithExternalConnection3);
										}
										empty2 = dataTableWithExternalConnection2.Rows[0]["invoice_date"].ToString() + "                       " + text + "    GRN\r\n";
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2.ToString(), "", TextCompare: true) != 0)
										{
											streamWriter.Write(empty2.ToString());
											streamWriter.AutoFlush = true;
										}
										sqlTransaction.Commit();
									}
									catch (Exception ex3)
									{
										ProjectData.SetProjectError(ex3);
										Exception ex4 = ex3;
										sqlTransaction.Rollback();
										ProjectData.ClearProjectError();
									}
								}
								num7++;
							}
							num3++;
						}
						try
						{
							streamWriter.Close();
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							ProjectData.ClearProjectError();
						}
					}
				}
				frmDualProgressBar2.lblStatus.Text = "GRN Merging completed";
				frmDualProgressBar2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public void MergeGRRs(GRNPosting mobjModel)
	{
		checked
		{
			try
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				string empty = string.Empty;
				object objectValue = RuntimeHelpers.GetObjectValue(new object());
				int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID"));
				frmDualProgressBar frmDualProgressBar2 = (frmDualProgressBar)global::Utility.Utility.ShowDualProgressBar_Dynamic("frmGRNPosting", 3, "Initializing....");
				sqlConnection.Open();
				if (num > 0)
				{
					empty = " select distinct shop_id  from tblSuppPurchaseReturn where isAssembly=1 and (tblSuppPurchaseReturn.GRRSource='AutoAssembly' or tblSuppPurchaseReturn.GRRSource='Sales') AND  return_date between '" + mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' AND '" + mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and supplier_id=" + Conversions.ToString(num) + "";
					DataTable dataTableWithExternalConnection = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
					frmDualProgressBar2.PBMain.Maximum += dataTableWithExternalConnection.Rows.Count;
					frmDualProgressBar2.PBMain.Value++;
					frmDualProgressBar2.lblMain.Text = "Merging....";
					if (dataTableWithExternalConnection != null)
					{
						int num2 = dataTableWithExternalConnection.Rows.Count - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							frmDualProgressBar2.PBMain.Value++;
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" SELECT distinct CONVERT(VARCHAR(10),return_Date,110) from tblsuppPurchaseReturn  where isAssembly=1  and (tblSuppPurchaseReturn.GRRSource='AutoAssembly' or tblSuppPurchaseReturn.GRRSource='Sales') AND  return_date between '" + mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt"), "' AND '"), mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt")), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTableWithExternalConnection.Rows[num3][0]), " order by CONVERT(VARCHAR(10),return_Date,110)"));
							using (StreamWriter streamWriter = File.AppendText(Application.StartupPath + "\\MergGRNInfo.txt"))
							{
								DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select shop_name from tbldefshops where shop_id=", dataTableWithExternalConnection.Rows[num3][0]), "")));
								if (num3 == 0)
								{
									streamWriter.WriteLine("");
									streamWriter.WriteLine("");
									streamWriter.WriteLine("");
									streamWriter.WriteLine("**********************************************************");
								}
								streamWriter.WriteLine(RuntimeHelpers.GetObjectValue(dataRow[0]));
								streamWriter.WriteLine("**********************************************************");
								streamWriter.WriteLine("Invoice Date                       Merged Invoice No                       Type");
							}
							DataTable dataTableWithExternalConnection2 = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
							frmDualProgressBar2.PB.Maximum += dataTableWithExternalConnection2.Rows.Count;
							int num6 = dataTableWithExternalConnection2.Rows.Count - 1;
							int num7 = 0;
							while (true)
							{
								int num8 = num7;
								num5 = num6;
								if (num8 > num5)
								{
									break;
								}
								DateTime dateTime = Conversions.ToDate(dataTableWithExternalConnection2.Rows[num7][0]);
								string empty2 = string.Empty;
								string empty3 = string.Empty;
								Application.DoEvents();
								Application.DoEvents();
								frmDualProgressBar2.PB.Value++;
								frmDualProgressBar2.lblStatus.Text = "Merging GRRs of " + dateTime.ToString("yyyy-MM-dd");
								if (dataTableWithExternalConnection2.Rows.Count > 1)
								{
									if (num7 == 0)
									{
										empty2 = mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt");
										empty3 = dateTime.ToString("yyyy-MM-dd") + " 23:59:59 PM";
									}
									else if (num7 == dataTableWithExternalConnection2.Rows.Count - 1)
									{
										empty2 = dateTime.ToString("yyyy-MM-dd") + " 00:00:00 AM";
										empty3 = mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt");
									}
									else
									{
										empty2 = dateTime.ToString("yyyy-MM-dd") + " 00:00:00 AM";
										empty3 = dateTime.ToString("yyyy-MM-dd") + " 23:59:59 PM";
									}
								}
								else
								{
									empty2 = mobjModel.Last_Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt");
									empty3 = mobjModel.Posting_Date.ToString("yyyy-MM-dd hh:mm:ss tt");
								}
								empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("select count(*) as cnt from tblsuppPurchasereturn where  isAssembly=1  and (tblSuppPurchaseReturn.GRRSource='AutoAssembly' or tblSuppPurchaseReturn.GRRSource='Sales') AND  return_date between '" + empty2, "' AND '"), empty3), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTableWithExternalConnection.Rows[num3][0]), ""));
								int num9 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
								if (num9 > 1)
								{
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("  SELECT     MAX(tblsuppPurchasereturn.return_id) AS return_id, '' AS return_no, MAX(tblsuppPurchasereturn.return_date) AS return_date, tblsuppPurchasereturn.shop_id,  MAX(tblsuppPurchasereturn.return_date) AS 'return_date',  MAX(tblsuppPurchasereturn.return_batchNo) AS return_batchNo,  1 AS isAssembly, 'Merging GRRs' AS GRRSource  FROM           tblsuppPurchasereturn  WHERE     (tblsuppPurchasereturn.IsAssembly = 1  and (tblSuppPurchaseReturn.GRRSource='AutoAssembly' or tblSuppPurchaseReturn.GRRSource='Sales'))  AND (tblsuppPurchasereturn.return_Date BETWEEN   '" + empty2, "' AND '"), empty3), "') AND (tblsuppPurchasereturn.supplier_id = "), Conversions.ToString(num)), ") AND (tblsuppPurchasereturn.shop_id = "), dataTableWithExternalConnection.Rows[num3][0]), " ) "), " GROUP BY tblsuppPurchasereturn.shop_id "));
									DataTable dataTableWithExternalConnection3 = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select return_no from tblsuppPurchaseReturn where return_batchno=", dataTableWithExternalConnection3.Rows[0]["return_batchno"]), " and shop_id="), dataTableWithExternalConnection.Rows[num3][0]), ""));
									string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
									empty = " if not exists (select * from sysobjects o where o.xtype in ('U') and o.id = object_ID(N'TempGRNMerging') )  Begin  create table TempGRNMerging (Product_Item_id int null, Transfer_Qty numeric(18,4) null, Production_Inv_ID int null)  End ";
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
									empty = " delete from TempGRNMerging ";
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" Insert into TempGRNMerging  select product_item_id,sum(transfer_quantity) as transfer_quantity   ,max(Production_inventory_id) as Production_inventory_id  from tblproductioninventory inner join    tblsuppPurchasereturn ON tblsuppPurchasereturn.return_batchno = tblProductionInventory.Batch_No AND tblsuppPurchasereturn.shop_id = tblProductionInventory.shop_id   where  isAssembly=1 AND batch_type='Return' and tblsuppPurchasereturn.return_Date between '" + empty2, "' AND '"), empty3), "'  "), " and supplier_id="), Conversions.ToString(num)), " and tblsuppPurchasereturn.shop_id="), dataTableWithExternalConnection.Rows[num3][0]), " "), " and (tblsuppPurchasereturn.GRRSource = 'AutoAssembly' or tblsuppPurchasereturn.GRRSource = 'Sales') "), " group by Product_item_id "));
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select GrnMerge.product_item_id as product_item_id, GrnMerge.Transfer_Qty as transfer_quantity, GrnMerge.Production_Inv_ID as Production_inventory_id  ,GrnMerge.Transfer_Qty , isnull(product.pur_con_factor,1)  as Purchase_qty, price.product_price as price, item.avg_cost_price as Product_Unit_Price  ,1 as Purchase_factor , item.avg_cost_price as Gross_Unit_Price    ,item.avg_cost_price as WeightedAvgCost,  '", dataTableWithExternalConnection3.Rows[0]["return_date"]), "' as transaction_date,"), dataTableWithExternalConnection.Rows[num3][0]), " as shop_id,"), dataTableWithExternalConnection3.Rows[0]["return_batchNo"]), " as Batch_no,'Return' as Batch_type,0 as Product_discount ,0 as Product_Sampling,0 as Sale_Tax_amount,0 as Product_scheme,'' as Purchase_Unit ,0 as Sale_Tax,0 as Pro_Weight ,1 as Exchange_Rate,0 as Total_Expanse_PerUnit "), " from TempGRNMerging GrnMerge inner join tbldefproductprice Price on GrnMerge.product_item_id = Price.product_item_id "), " inner join tblproductitem Item on Item.product_item_id = GrnMerge.product_item_id  "), " inner join tbldefproducts product on product.product_id = item.product_id "), " where Price.end_date is null "));
									DataTable dataTableWithExternalConnection4 = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT     MAX(tblSupplierAccounts.supp_account_id) AS supp_account_id, tblSupplierAccounts.shop_id, tblSupplierAccounts.supplier_id, SUM(tblSupplierAccounts.amount * - 1)  * - 1 AS amount, MAX(tblSupplierAccounts.transaction_id) AS transaction_id, 'Return' AS transaction_type  FROM         tblSupplierAccounts INNER JOIN  tblSuppPurchaseReturn ON tblSupplierAccounts.shop_id = tblSuppPurchaseReturn.shop_id AND   tblSupplierAccounts.transaction_id = tblSuppPurchaseReturn.return_id And tblSupplierAccounts.supplier_id = tblSuppPurchaseReturn.supplier_id  WHERE     (tblsuppPurchasereturn.IsAssembly = 1  and (tblSuppPurchaseReturn.GRRSource='AutoAssembly' or tblSuppPurchaseReturn.GRRSource='Sales'))  AND (tblsuppPurchasereturn.return_date BETWEEN  '" + empty2, "' AND '"), empty3), "') AND (tblsuppPurchasereturn.supplier_id ="), Conversions.ToString(num)), ") AND (tblsuppPurchasereturn.shop_id = "), dataTableWithExternalConnection.Rows[num3][0]), ") "), " and tblsupplierAccounts.transaction_type='Return' "), " group by tblSupplierAccounts.supplier_id,tblsupplierAccounts.shop_id"));
									DataTable dataTableWithExternalConnection5 = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
									try
									{
										SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("delete from tblSupplierAccounts where transaction_id in (select return_batchno from tblsuppPurchasereturn where  isAssembly=1  and (tblSuppPurchaseReturn.GRRSource='AutoAssembly' or tblSuppPurchaseReturn.GRRSource='Sales') AND  tblsuppPurchasereturn.return_date between '" + empty2, "' AND '"), empty3), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTableWithExternalConnection.Rows[num3][0]), ") and shop_id="), dataTableWithExternalConnection.Rows[num3][0]), "  AND transaction_type='Return'"));
										string commandText = empty;
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("delete from tblProductionInventory where batch_no in (select return_batchno from tblsuppPurchasereturn where  isAssembly=1  and (tblSuppPurchaseReturn.GRRSource='AutoAssembly' or tblSuppPurchaseReturn.GRRSource='Sales') AND  tblsuppPurchasereturn.return_date between '" + empty2, "' AND '"), empty3), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTableWithExternalConnection.Rows[num3][0]), ") and shop_id="), dataTableWithExternalConnection.Rows[num3][0]), "  AND batch_type='Return'"));
										string commandText2 = empty;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("delete from tblsuppPurchasereturn where  isAssembly=1  and (tblSuppPurchaseReturn.GRRSource='AutoAssembly' or tblSuppPurchaseReturn.GRRSource='Sales') AND  tblsuppPurchasereturn.return_date between '" + empty2, "' AND '"), empty3), "' and supplier_id="), Conversions.ToString(num)), " and shop_id="), dataTableWithExternalConnection.Rows[num3][0]), ""));
										string commandText3 = empty;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblSupplierAccounts(supp_account_id,shop_id,supplier_id,amount,transaction_id,transaction_type)  Values(", dataTableWithExternalConnection5.Rows[0]["supp_account_id"]), ","), dataTableWithExternalConnection5.Rows[0]["shop_id"]), ","), dataTableWithExternalConnection5.Rows[0]["supplier_id"]), ","), dataTableWithExternalConnection5.Rows[0]["amount"]), ","), dataTableWithExternalConnection5.Rows[0]["transaction_id"]), ",'"), dataTableWithExternalConnection5.Rows[0]["transaction_type"]), "')"));
										string commandText4 = empty;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblsuppPurchasereturn(return_id,shop_id,return_no,return_date,supplier_id,return_batchNo,isAssembly,GRRSource)  Values(", dataTableWithExternalConnection3.Rows[0]["return_id"]), ","), dataTableWithExternalConnection3.Rows[0]["shop_id"]), ",'"), text), "','"), dataTableWithExternalConnection3.Rows[0]["return_date"]), "',"), num), ","), dataTableWithExternalConnection3.Rows[0]["return_batchNo"]), ",1,'Merging GRRs')"));
										string commandText5 = empty;
										RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
										using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlTransaction.Connection, SqlBulkCopyOptions.Default, sqlTransaction))
										{
											sqlBulkCopy.DestinationTableName = "tblProductionInventory";
											sqlBulkCopy.ColumnMappings.Add("Production_inventory_id", "production_inventory_id");
											sqlBulkCopy.ColumnMappings.Add("product_item_id", "Product_Item_ID");
											sqlBulkCopy.ColumnMappings.Add("transaction_date", "transaction_date");
											sqlBulkCopy.ColumnMappings.Add("shop_id", "shop_id");
											sqlBulkCopy.ColumnMappings.Add("transfer_quantity", "transfer_quantity");
											sqlBulkCopy.ColumnMappings.Add("Batch_No", "Batch_No");
											sqlBulkCopy.ColumnMappings.Add("Batch_type", "batch_type");
											sqlBulkCopy.ColumnMappings.Add("price", "price");
											sqlBulkCopy.ColumnMappings.Add("Product_discount", "Product_distcount");
											sqlBulkCopy.ColumnMappings.Add("Product_Sampling", "Product_Sampling");
											sqlBulkCopy.ColumnMappings.Add("Sale_Tax_amount", "Sale_Tax_Amount");
											sqlBulkCopy.ColumnMappings.Add("Product_scheme", "Product_scheme");
											sqlBulkCopy.ColumnMappings.Add("Purchase_Unit", "Purchase_Unit");
											sqlBulkCopy.ColumnMappings.Add("Purchase_factor", "Purchase_factor");
											sqlBulkCopy.ColumnMappings.Add("Purchase_qty", "Purchase_qty");
											sqlBulkCopy.ColumnMappings.Add("Product_Unit_Price", "Product_Unit_Price");
											sqlBulkCopy.ColumnMappings.Add("Sale_Tax", "Sale_Tax");
											sqlBulkCopy.ColumnMappings.Add("Pro_Weight", "pro_Weight");
											sqlBulkCopy.ColumnMappings.Add("Gross_Unit_Price", "Gross_Unit_Price");
											sqlBulkCopy.ColumnMappings.Add("Total_Expanse_PerUnit", "Total_Expanse_PerUnit");
											sqlBulkCopy.ColumnMappings.Add("WeightedAvgCost", "WeightedAvgCost");
											sqlBulkCopy.ColumnMappings.Add("Exchange_Rate", "Exchange_Rate");
											sqlBulkCopy.WriteToServer(dataTableWithExternalConnection4);
										}
										sqlTransaction.Commit();
										using StreamWriter streamWriter2 = File.AppendText(Application.StartupPath + "\\MergGRNInfo.txt");
										streamWriter2.WriteLine(dataTableWithExternalConnection3.Rows[0]["return_date"].ToString() + "                       " + text + "                       Return\r\n");
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										ProjectData.ClearProjectError();
									}
								}
								num7++;
							}
							num3++;
						}
					}
				}
				frmDualProgressBar2.lblStatus.Text = "GRR Merging completed";
				frmDualProgressBar2.Dispose();
				Application.DoEvents();
				Application.DoEvents();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	public string GetShopIds(GRNPosting mobjModel, SqlTransaction trans)
	{
		string text = "";
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("FranchiseCostSeperately"), "True", TextCompare: true) != 0)
		{
			return "0";
		}
		text = ((!mobjModel.CompanyOwned) ? "SELECT STUFF((SELECT ',' + convert(varchar(100),[shop_id]) FROM tbldefshops where ownership =1 FOR XML PATH('')),1,1,'') as [Shop_ID]" : "SELECT STUFF((SELECT ',' + convert(varchar(100),[shop_id]) FROM tbldefshops where ownership =2 FOR XML PATH('')),1,1,'') as [Shop_ID]");
		DataRow dataRow = new DALReports().ReturnDataRow(text, trans);
		if (dataRow != null)
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return "0";
			}
			return dataRow[0].ToString();
		}
		string result = default(string);
		return result;
	}
}
